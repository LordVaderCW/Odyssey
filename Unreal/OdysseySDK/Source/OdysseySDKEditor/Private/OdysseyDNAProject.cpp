// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "OdysseyDNAProject.h"
#include "OdysseyFaceAppearance.h"
#include "OdysseyFacePoseLibrary.h"
#include "OdysseyFaceSceneSettings.h"
#include "OdysseyFaceInspection.h"
#include "JsonObjectConverter.h"
#include "Serialization/JsonSerializer.h"
#include "Misc/FileHelper.h"
#include "Misc/Paths.h"
#include "HAL/FileManager.h"

FOdysseyDNAProject::FOdysseyDNAProject()
    :Expression(NewObject<UOdysseyDNAExpressionProfile>()),Recording(NewObject<UOdysseyDNAExpressionProfile>()),Workspace(MakeShared<FJsonObject>()) {}

bool FOdysseyDNAProject::Validate(FString& Error) const
{
    FOdysseyFaceAppearance Look(TEXT(""));FOdysseyFaceSceneSettings Stage;FOdysseyFaceInspectionSettings Inspect;
    if(!OdysseyDNAAssets::ValidName(Name,Error)||!Look.ApplyJson(Appearance)||!Stage.ApplyJson(Scene)||!Inspect.ApplyJson(Inspection)
        ||!FMath::IsFinite(Position)||Position<0||!FMath::IsFinite(ExpressionTime)||ExpressionTime<0||!FMath::IsFinite(RecordingTime)||RecordingTime<0)
    {Error=TEXT("Invalid DNA project settings; current workspace is unchanged.");return false;}
    FOdysseyFacePoseLibrary Poses({}),Clip({});FOdysseySpeechBlend Speech;
    if(!Expression->Apply(Poses,Speech,Position,Error)||!Recording->Apply(Clip,Speech,Position,Error))return false;
    if(Expression->AnimationGraphParameters.Num()>256){Error=TEXT("Too many graph parameters.");return false;}
    for(const auto& Pair:Expression->AnimationGraphParameters)if(!FMath::IsFinite(Pair.Value)){Error=TEXT("Invalid graph parameter.");return false;}
    return true;
}
bool FOdysseyDNAProject::Save(const FString& File,FString& Error) const
{
    if(!File.EndsWith(TEXT(".odna"),ESearchCase::IgnoreCase)){Error=TEXT("Choose an .odna project filename.");return false;}
    if(!Validate(Error))return false;
    auto Root=MakeShared<FJsonObject>();Root->SetStringField(TEXT("Format"),TEXT("OdysseyDNA"));Root->SetNumberField(TEXT("Version"),1);
    Root->SetStringField(TEXT("Name"),Name);Root->SetStringField(TEXT("UnrealProject"),UnrealProject);
    const FString Folder=FPaths::GetPath(FPaths::ConvertRelativePathToFull(File))+TEXT("/");
    FString Audio=SourceAudio,Curves=SourceCurves;
    if(!Audio.IsEmpty())FPaths::MakePathRelativeTo(Audio,*Folder);if(!Curves.IsEmpty())FPaths::MakePathRelativeTo(Curves,*Folder);
    Root->SetStringField(TEXT("SourceAudio"),Audio);Root->SetStringField(TEXT("SourceCurves"),Curves);
    Root->SetStringField(TEXT("Appearance"),Appearance);Root->SetStringField(TEXT("Scene"),Scene);Root->SetStringField(TEXT("Inspection"),Inspection);
    Root->SetStringField(TEXT("CharacterAsset"),CharacterAsset);Root->SetStringField(TEXT("AnimationPath"),AnimationPath);Root->SetStringField(TEXT("LightingPreset"),LightingPreset);
    Root->SetNumberField(TEXT("Position"),Position);Root->SetNumberField(TEXT("ExpressionTime"),ExpressionTime);Root->SetNumberField(TEXT("RecordingTime"),RecordingTime);
    Root->SetBoolField(TEXT("PreviewAnimation"),PreviewAnimation);Root->SetBoolField(TEXT("ShowSubtitles"),ShowSubtitles);
    auto Layers=MakeShared<FJsonObject>();auto Clip=MakeShared<FJsonObject>();
    if(!FJsonObjectConverter::UStructToJsonObject(UOdysseyDNAExpressionProfile::StaticClass(),Expression.Get(),Layers,0,0)
        ||!FJsonObjectConverter::UStructToJsonObject(UOdysseyDNAExpressionProfile::StaticClass(),Recording.Get(),Clip,0,0))
    {Error=TEXT("Could not serialize DNA curves.");return false;}
    Root->SetObjectField(TEXT("Expression"),Layers);Root->SetObjectField(TEXT("Recording"),Clip);Root->SetObjectField(TEXT("Workspace"),Workspace.ToSharedRef());
    FString Text;FJsonSerializer::Serialize(Root,TJsonWriterFactory<TCHAR,TCondensedJsonPrintPolicy<TCHAR>>::Create(&Text));
    const FString Path=FPaths::ConvertRelativePathToFull(File),Temp=Path+TEXT(".")+FGuid::NewGuid().ToString(EGuidFormats::Digits)+TEXT(".tmp");
    if(Text.Len()>64*1024*1024||!IFileManager::Get().MakeDirectory(*FPaths::GetPath(Path),true)
        ||!FFileHelper::SaveStringToFile(Text,*Temp,FFileHelper::EEncodingOptions::ForceUTF8WithoutBOM)
        ||!IFileManager::Get().Move(*Path,*Temp,true,true,false,true))
    {IFileManager::Get().Delete(*Temp);Error=TEXT("Could not save DNA project. Check the folder and available space.");return false;}
    Error=TEXT("Saved ")+Path;return true;
}
bool FOdysseyDNAProject::Load(const FString& File,TSharedPtr<FOdysseyDNAProject>& Out,FString& Error)
{
    FString Text,Format;TSharedPtr<FJsonObject> Root;double Version=0;
    const int64 Size=IFileManager::Get().FileSize(*File);
    if(Size<0||Size>128*1024*1024||!FFileHelper::LoadFileToString(Text,*File)||!FJsonSerializer::Deserialize(TJsonReaderFactory<>::Create(Text),Root)||!Root.IsValid()
        ||!Root->TryGetStringField(TEXT("Format"),Format)||Format!=TEXT("OdysseyDNA")||!Root->TryGetNumberField(TEXT("Version"),Version)||Version!=1)
    {Error=TEXT("Not a supported OdysseyDNA project (expected version 1).");return false;}
    auto Next=MakeShared<FOdysseyDNAProject>();const TSharedPtr<FJsonObject>* Layers=nullptr,*Clip=nullptr;
    if(!Root->TryGetStringField(TEXT("Name"),Next->Name)||!Root->TryGetStringField(TEXT("Appearance"),Next->Appearance)
        ||!Root->TryGetStringField(TEXT("Scene"),Next->Scene)||!Root->TryGetStringField(TEXT("Inspection"),Next->Inspection)
        ||!Root->TryGetObjectField(TEXT("Expression"),Layers)||!Root->TryGetObjectField(TEXT("Recording"),Clip)
        ||!FJsonObjectConverter::JsonObjectToUStruct(Layers->ToSharedRef(),UOdysseyDNAExpressionProfile::StaticClass(),Next->Expression.Get(),0,0)
        ||!FJsonObjectConverter::JsonObjectToUStruct(Clip->ToSharedRef(),UOdysseyDNAExpressionProfile::StaticClass(),Next->Recording.Get(),0,0))
    {Error=TEXT("DNA project is missing valid character or curve data.");return false;}
    Root->TryGetStringField(TEXT("UnrealProject"),Next->UnrealProject);Root->TryGetStringField(TEXT("CharacterAsset"),Next->CharacterAsset);
    Root->TryGetStringField(TEXT("SourceAudio"),Next->SourceAudio);Root->TryGetStringField(TEXT("SourceCurves"),Next->SourceCurves);
    const FString Folder=FPaths::GetPath(FPaths::ConvertRelativePathToFull(File));
    if(!Next->SourceAudio.IsEmpty())Next->SourceAudio=FPaths::ConvertRelativePathToFull(Folder,Next->SourceAudio);
    if(!Next->SourceCurves.IsEmpty())Next->SourceCurves=FPaths::ConvertRelativePathToFull(Folder,Next->SourceCurves);
    Root->TryGetStringField(TEXT("AnimationPath"),Next->AnimationPath);Root->TryGetStringField(TEXT("LightingPreset"),Next->LightingPreset);
    Root->TryGetNumberField(TEXT("Position"),Next->Position);Root->TryGetNumberField(TEXT("ExpressionTime"),Next->ExpressionTime);Root->TryGetNumberField(TEXT("RecordingTime"),Next->RecordingTime);
    Root->TryGetBoolField(TEXT("PreviewAnimation"),Next->PreviewAnimation);Root->TryGetBoolField(TEXT("ShowSubtitles"),Next->ShowSubtitles);
    const TSharedPtr<FJsonObject>* Work=nullptr;if(Root->TryGetObjectField(TEXT("Workspace"),Work))Next->Workspace=*Work;
    if(!Next->Validate(Error))return false;Out=Next;Error=TEXT("Loaded ")+Next->Name;return true;
}
