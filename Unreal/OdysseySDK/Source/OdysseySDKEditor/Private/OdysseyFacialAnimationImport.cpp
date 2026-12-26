// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "OdysseyFacialAnimationImport.h"
#include "OdysseyHeadMotion.h"
#include "Animation/AnimSequence.h"
#include "Animation/Skeleton.h"
#include "Animation/AnimData/IAnimationDataController.h"
#include "Animation/AnimData/CurveIdentifier.h"
#include "Animation/AnimData/IAnimationDataModel.h"
#include "Engine/CurveTable.h"
#include "Engine/SkeletalMesh.h"
#include "Serialization/Csv/CsvParser.h"
#include "Misc/FileHelper.h"
#include "Misc/Paths.h"
#include "Misc/PackageName.h"
#include "Misc/MessageDialog.h"
#include "HAL/FileManager.h"
#include "UObject/Package.h"
#include "UObject/SavePackage.h"
#include "UObject/StrongObjectPtr.h"
#include "AssetRegistry/AssetRegistryModule.h"
#include "AssetToolsModule.h"
#include "AssetImportTask.h"
#include "IAssetTools.h"
#include "ContentBrowserModule.h"
#include "IContentBrowserSingleton.h"
#include "DesktopPlatformModule.h"
#include "IDesktopPlatform.h"
#include "Framework/Application/SlateApplication.h"
#include "ObjectTools.h"

namespace
{
    bool ValidateCsv(const FString& Csv, TArray<float>& Times, FString& Error)
    {
        if(Csv.Len()>32000000) { Error=TEXT("CSV exceeds 32 MB."); return false; }
        const FCsvParser Parser(Csv); const auto& Rows=Parser.GetRows();
        if(Rows.Num()<2 || Rows.Num()>257 || Rows[0].Num()<3 || FString(Rows[0][0])!=TEXT("Name") || int64(Rows.Num()-1)*(Rows[0].Num()-1)>2000000)
        { Error=TEXT("Expected Unreal CurveTable CSV: Name,0,seconds... followed by control rows."); return false; }
        for(int32 Col=1;Col<Rows[0].Num();++Col)
        {
            float Time;
            if(!LexTryParseString(Time,Rows[0][Col]) || !FMath::IsFinite(Time) || Time<0 || Time>86400 || (Times.Num() && Time<=Times.Last()))
            { Error=TEXT("Times must be finite, strictly increasing seconds."); return false; }
            Times.Add(Time);
        }
        if(Times[0]!=0) { Error=TEXT("The first sample must be at zero seconds."); return false; }
        TSet<FName> Names;
        for(int32 Row=1;Row<Rows.Num();++Row)
        {
            if(Rows[Row].Num()!=Rows[0].Num()) { Error=TEXT("Inconsistent CSV row width."); return false; }
            FString Name=Rows[Row][0];
            if(Rows[Row].Num()!=Rows[0].Num() || (!Name.StartsWith(TEXT("CTRL_expressions_"))&&!FOdysseyHeadMotion::IsControl(Name)) || Names.Contains(FName(*Name)))
            { Error=TEXT("Each unique MetaHuman CTRL_expressions_ control needs one value per time column."); return false; }
            for(TCHAR Char:Name) if(!FChar::IsAlnum(Char) && Char!=TEXT('_')) { Error=TEXT("Invalid control name."); return false; }
            Names.Add(FName(*Name));
            for(int32 Col=1;Col<Rows[Row].Num();++Col)
            {
                float Value;
                if(!LexTryParseString(Value,Rows[Row][Col]) || !FMath::IsFinite(Value) || Value<0 || Value>1) { Error=TEXT("Control values must be finite and between zero and one."); return false; }
            }
        }
        return true;
    }
    bool SaveAsset(UObject* Asset)
    {
        FSavePackageArgs Args; Args.TopLevelFlags=RF_Public|RF_Standalone; Args.SaveFlags=SAVE_NoError;
        Asset->MarkPackageDirty();
        const FString Filename=FPackageName::LongPackageNameToFilename(Asset->GetOutermost()->GetName(),FPackageName::GetAssetPackageExtension());
        IFileManager::Get().MakeDirectory(*FPaths::GetPath(Filename),true);
        return UPackage::SavePackage(Asset->GetOutermost(),Asset,*Filename,Args);
    }
}
bool OdysseyFacialAnimationImport::Populate(UAnimSequence* Sequence,USkeleton* Skeleton,const FString& Csv,FString& Error)
{
    if(!Sequence || !Skeleton || Skeleton->GetReferenceSkeleton().GetNum()==0) { Error=TEXT("A valid face skeleton with bones is required."); return false; }
    TArray<float> Times; if(!ValidateCsv(Csv,Times,Error)) return false;
    int32 Fps=0;
    for(int32 Candidate:{24,25,30,48,50,60,120}) if(FMath::IsNearlyEqual(Times[1],1.f/Candidate,.00001f)) { Fps=Candidate; break; }
    if(Fps==0) { Error=TEXT("Unsupported sample rate; export at 24, 25, 30, 48, 50, 60 or 120 FPS."); return false; }
    for(int32 Index=1;Index<Times.Num()-1;++Index) if(!FMath::IsNearlyEqual(Times[Index],float(Index)/Fps,.0001f)) { Error=TEXT("Samples must be evenly spaced except the final partial frame."); return false; }
    if(Times.Last()>float(Times.Num()-1)/Fps+.0001f) { Error=TEXT("Invalid final sample interval."); return false; }
    TStrongObjectPtr<UCurveTable> Table(NewObject<UCurveTable>());
    const auto Problems=Table->CreateTableFromCSVString(Csv,RCIM_Linear);
    if(Problems.Num()) { Error=FString::Join(Problems,TEXT("; ")); return false; }
    bool HasHead=false;for(const auto& Pair:Table->GetSimpleCurveRowMap())HasHead|=FOdysseyHeadMotion::IsControl(Pair.Key.ToString());
    const int32 HeadIndex=Skeleton->GetReferenceSkeleton().FindBoneIndex(TEXT("head"));
    if(HasHead&&HeadIndex==INDEX_NONE){Error=TEXT("Authored head motion requires a head bone.");return false;}
    Sequence->SetSkeleton(Skeleton);
    auto& Controller=Sequence->GetController(); Controller.InitializeModel(); Controller.OpenBracket(FText::FromString(TEXT("Import facial controls")),false);
    Controller.SetFrameRate(FFrameRate(Fps,1),false); Controller.SetNumberOfFrames(FFrameNumber(Times.Num()-1),false);
    for(const auto& Pair:Table->GetSimpleCurveRowMap())
    {
        const FAnimationCurveIdentifier Id(Pair.Key,ERawCurveTrackTypes::RCT_Float);
        TArray<FRichCurveKey> Keys; Keys.Reserve(Times.Num());
        for(float Time:Times) { FRichCurveKey Key(Time,Pair.Value->Eval(Time)); Key.InterpMode=RCIM_Linear; Keys.Add(Key); }
        if(!Controller.AddCurve(Id,AACF_DefaultCurve,false) || !Controller.SetCurveKeys(Id,Keys,false))
        { Controller.CloseBracket(false); Error=TEXT("Unreal rejected a facial curve."); return false; }
    }
    if(HasHead){
        const FTransform Ref=Skeleton->GetReferenceSkeleton().GetRefBonePose()[HeadIndex];TArray<FVector3f> Positions,Scales;TArray<FQuat4f> Rotations;
        const FQuat HeadReferenceRotation=FOdysseyHeadMotion::HeadReferenceRotation(Skeleton->GetReferenceSkeleton());
        for(float Time:Times)
        {
            TMap<FName,float> Values;
            for(const auto& Pair:Table->GetSimpleCurveRowMap())
                if(FOdysseyHeadMotion::IsControl(Pair.Key.ToString()))Values.Add(Pair.Key,Pair.Value->Eval(Time));
            const auto Pose=FOdysseyHeadMotion::Apply(Ref,Ref,FOdysseyHeadMotion::FromControls(Values,HeadReferenceRotation),1);
            Positions.Add(FVector3f(Pose.GetTranslation()));Scales.Add(FVector3f(Pose.GetScale3D()));Rotations.Add(FQuat4f(Pose.GetRotation()));
        }
        if(!Controller.AddBoneCurve(TEXT("head"),false)||!Controller.SetBoneTrackKeys(TEXT("head"),Positions,Rotations,Scales,false)){Controller.CloseBracket(false);Error=TEXT("Unable to import head track.");return false;}
    }
    Controller.NotifyPopulated(); Controller.CloseBracket(false); Sequence->PostEditChange(); Sequence->WaitOnExistingCompression(); return true;
}
bool OdysseyFacialAnimationImport::Import(const FString& CsvFile,USkeleton* Skeleton,const FString& Destination,const FString& AudioFile,FString& Result,FString* AnimationPath)
{
    if(!Destination.StartsWith(TEXT("/Game/")) || !FPackageName::IsValidLongPackageName(Destination/TEXT("Check"))) { Result=TEXT("Choose a /Game content folder."); return false; }
    if(IFileManager::Get().FileSize(*CsvFile)>32000000) { Result=TEXT("CSV exceeds 32 MB."); return false; }
    FString Csv; if(!FFileHelper::LoadFileToString(Csv,*CsvFile)) { Result=TEXT("Cannot read curve CSV."); return false; }
    TStrongObjectPtr<UAnimSequence> Probe(NewObject<UAnimSequence>()); if(!Populate(Probe.Get(),Skeleton,Csv,Result)) return false;
    auto& Tools=FModuleManager::LoadModuleChecked<FAssetToolsModule>(TEXT("AssetTools")).Get();
    FString PackageName,Name; Tools.CreateUniqueAssetName(Destination/TEXT("Speech"),TEXT(""),PackageName,Name);
    auto* Sequence=DuplicateObject<UAnimSequence>(Probe.Get(),CreatePackage(*PackageName),*Name); Sequence->SetFlags(RF_Public|RF_Standalone); FAssetRegistryModule::AssetCreated(Sequence);
    if(!SaveAsset(Sequence)) { Result=TEXT("Could not save animation asset."); return false; }
    FString TablePackage,TableName; Tools.CreateUniqueAssetName(PackageName,TEXT("_Curves"),TablePackage,TableName);
    auto* Table=NewObject<UCurveTable>(CreatePackage(*TablePackage),*TableName,RF_Public|RF_Standalone); Table->CreateTableFromCSVString(Csv,RCIM_Linear); FAssetRegistryModule::AssetCreated(Table);
    if(!SaveAsset(Table)) { Result=TEXT("Animation saved, but CurveTable save failed."); return false; }
    if(!AudioFile.IsEmpty())
    {
        if(!IFileManager::Get().FileExists(*AudioFile)) { Result=TEXT("Animation and curves saved, but matching WAV was not found."); return false; }
        auto* Task=NewObject<UAssetImportTask>(); Task->Filename=AudioFile; Task->DestinationPath=Destination; Task->DestinationName=Name+TEXT("_Audio"); Task->bAutomated=true; Task->bReplaceExisting=false; Task->bSave=true;
        Tools.ImportAssetTasks({Task}); if(Task->GetObjects().IsEmpty()) { Result=TEXT("Animation saved, but WAV import failed; see Output Log."); return false; }
    }
    if(AnimationPath)*AnimationPath=Sequence->GetPathName();
    Result=TEXT("Created native animation and CurveTable in ")+Destination+TEXT(". Evaluate the animation curves through the character's RigLogic facial graph."); return true;
}
void OdysseyFacialAnimationImport::ShowDialog()
{
    TArray<FAssetData> Selected; FModuleManager::LoadModuleChecked<FContentBrowserModule>(TEXT("ContentBrowser")).Get().GetSelectedAssets(Selected);
    USkeleton* Skeleton=nullptr;
    for(const auto& Asset:Selected) { if(auto* Mesh=Cast<USkeletalMesh>(Asset.GetAsset())) Skeleton=Mesh->GetSkeleton(); else if(auto* Value=Cast<USkeleton>(Asset.GetAsset())) Skeleton=Value; if(Skeleton) break; }
    if(!Skeleton) { FMessageDialog::Open(EAppMsgType::Ok,FText::FromString(TEXT("Select the target MetaHuman face skeletal mesh or its skeleton in the Content Browser first."))); return; }
    auto* Desktop=FDesktopPlatformModule::Get(); if(!Desktop) return; TArray<FString> Files;
    if(!Desktop->OpenFileDialog(FSlateApplication::Get().FindBestParentWindowHandleForDialogs(nullptr),TEXT("Import facial animation"),TEXT(""),TEXT(""),TEXT("CurveTable CSV (*.csv)|*.csv"),0,Files) || Files.IsEmpty()) return;
    FString Audio=FPaths::ChangeExtension(Files[0],TEXT("wav")); if(!FPaths::FileExists(Audio)) Audio=FPaths::GetPath(Files[0])/TEXT("unreal-audio.wav"); if(!FPaths::FileExists(Audio)) Audio.Empty();
    FString Result; Import(Files[0],Skeleton,TEXT("/Game/OdysseyLipSync")/ObjectTools::SanitizeObjectName(FPaths::GetBaseFilename(Files[0])),Audio,Result);
    FMessageDialog::Open(EAppMsgType::Ok,FText::FromString(Result));
}
