// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "OdysseyFacePoseLibrary.h"
#include "AssetRegistry/AssetRegistryModule.h"
#include "Animation/AnimSequence.h"
#include "Animation/PoseAsset.h"
#include "Animation/AnimData/IAnimationDataModel.h"
#include "Tools/ControlRigPose.h"
#include "Misc/FileHelper.h"
#include "Misc/Paths.h"
#include "Misc/PackageName.h"
#include "HAL/FileManager.h"
#include "Serialization/JsonSerializer.h"

FOdysseyFacePoseLibrary::FOdysseyFacePoseLibrary(const TSet<FName>& InSupported,const FString& Directory):Supported(InSupported)
{
    CustomDirectory=Directory.IsEmpty()?FPaths::Combine(FPlatformProcess::UserSettingsDir(),TEXT("OdysseyLipSync/Poses")):Directory;
}
bool FOdysseyFacePoseLibrary::IsSpeechSafe(FName Control)
{
    const FString Name=Control.ToString();
    return Name.StartsWith(TEXT("CTRL_expressions_brow"),ESearchCase::IgnoreCase)||Name.StartsWith(TEXT("CTRL_expressions_eye"),ESearchCase::IgnoreCase)||Name.StartsWith(TEXT("CTRL_expressions_ear"),ESearchCase::IgnoreCase);
}
void FOdysseyFacePoseLibrary::Refresh(const FString& Filter)
{
    Standard.Empty();Packs.Empty();Custom.Empty();
    auto& Registry=FModuleManager::LoadModuleChecked<FAssetRegistryModule>(TEXT("AssetRegistry")).Get();
    FARFilter Query;Query.ClassPaths={UAnimSequence::StaticClass()->GetClassPathName(),UPoseAsset::StaticClass()->GetClassPathName(),UControlRigPoseAsset::StaticClass()->GetClassPathName()};Query.bRecursiveClasses=true;
    TArray<FAssetData> Assets;Registry.GetAssets(Query,Assets);
    Assets.Sort([](const FAssetData& A,const FAssetData& B){return A.PackageName.LexicalLess(B.PackageName);});
    for(const auto& Asset:Assets)
    {
        const FString Path=Asset.GetSoftObjectPath().ToString();
        if(!Filter.IsEmpty()&&!Path.Contains(Filter))continue;
        const bool BuiltIn=Path.StartsWith(TEXT("/MetaHuman"));
        const bool HeadClip=Asset.AssetClassPath==UAnimSequence::StaticClass()->GetClassPathName()&&Path.Contains(TEXT("_fmn_b_"))&&(Path.Contains(TEXT("Expression_Loops"))||Path.Contains(TEXT("/Idle/")));
        if(BuiltIn&&(!Path.Contains(TEXT("TemplateAnimations"))||(!Asset.AssetName.ToString().Contains(TEXT("_fmn_f_"))&&!HeadClip)))continue;
        if(!BuiltIn&&Path.StartsWith(TEXT("/Engine/")))continue;
        auto& Roots=BuiltIn?Standard:Packs;
        FString Folder=Asset.PackagePath.ToString();
        const FString Subfolder=FPaths::GetCleanFilename(Folder);
        if(BuiltIn)Folder=Path.Contains(TEXT("Facial_Poses"))?TEXT("Facial poses"):Path.Contains(TEXT("Expression_Loops"))?TEXT("Expression loops"):TEXT("Idle loops");
        if(HeadClip)Folder=TEXT("Head motion loops");
        TSharedPtr<FOdysseyFacePoseEntry> Group;
        for(auto Item:Roots)if(Item->Label==Folder){Group=Item;break;}
        if(!Group){Group=MakeShared<FOdysseyFacePoseEntry>();Group->Label=Folder;Roots.Add(Group);}
        auto Entry=MakeShared<FOdysseyFacePoseEntry>();Entry->Label=Asset.AssetName.ToString();Entry->Path=Path;Entry->Kind=Asset.AssetClassPath.GetAssetName().ToString();
        if(HeadClip)Entry->Kind=TEXT("HeadMotion");
        if(BuiltIn)Entry->Label=Folder==TEXT("Idle loops")?TEXT("Neutral facial idle"):Subfolder+(Folder==TEXT("Facial poses")?TEXT(" pose"):TEXT(" loop"));
        if(HeadClip)Entry->Label=Subfolder+TEXT(" head motion");
        Group->Children.Add(Entry);
        if(!BuiltIn&&!HeadClip&&Asset.AssetClassPath==UAnimSequence::StaticClass()->GetClassPathName())
        {
            // Packs need no filename convention: the loader validates the named skeletal tracks.
            auto HeadEntry=MakeShared<FOdysseyFacePoseEntry>();HeadEntry->Label=Entry->Label+TEXT(" — head / neck");HeadEntry->Path=Path;HeadEntry->Kind=TEXT("HeadMotion");Group->Children.Add(HeadEntry);
        }
    }
    Standard.Sort([](const TSharedPtr<FOdysseyFacePoseEntry>& A,const TSharedPtr<FOdysseyFacePoseEntry>& B)
    {auto Order=[](const FString& Label){return Label==TEXT("Idle loops")?0:Label==TEXT("Facial poses")?1:Label==TEXT("Expression loops")?2:3;};return Order(A->Label)<Order(B->Label);});
    TArray<FString> Files;IFileManager::Get().FindFiles(Files,*(CustomDirectory/TEXT("*.opose.json")),true,false);Files.Sort();
    for(const auto& File:Files)
    {
        const FString Path=CustomDirectory/File;FString Json,Name;TMap<FName,float> Controls;
        if(IFileManager::Get().FileSize(*Path)>65536||!FFileHelper::LoadFileToString(Json,*Path)||!ParseCustom(Json,Name,Controls))continue;
        if(!Filter.IsEmpty()&&!Name.Contains(Filter))continue;
        auto Entry=MakeShared<FOdysseyFacePoseEntry>();Entry->Label=Name;Entry->Path=Path;Entry->Kind=TEXT("Custom");Custom.Add(Entry);
    }
}
bool FOdysseyFacePoseLibrary::Select(const FOdysseyFacePoseEntry& Entry,double Seconds)
{
    if(Entry.Path.IsEmpty())return false;
    if(Entry.Kind==TEXT("HeadMotion"))return SelectHead(Entry,Seconds);
    if(Entry.Kind==TEXT("PoseAsset")&&Entry.PoseIndex==INDEX_NONE){Status=TEXT("Expand this asset and choose a named pose.");return false;}
    TMap<FName,FRichCurve> Next;float NextDuration=0;
    auto Constant=[&](FName Name,float Value){if(Supported.Contains(Name)&&FMath::IsFinite(Value))Next.FindOrAdd(Name).AddKey(0,FMath::Clamp(Value,0.f,1.f));};
    if(Entry.Kind==TEXT("Custom"))
    {
        FString Json,Name;TMap<FName,float> Values;
        if(IFileManager::Get().FileSize(*Entry.Path)>65536||!FFileHelper::LoadFileToString(Json,*Entry.Path)||!ParseCustom(Json,Name,Values)){Status=TEXT("Malformed custom pose; current audition retained.");return false;}
        for(const auto& Pair:Values)Constant(Pair.Key,Pair.Value);
    }
    else
    {
        UObject* Asset=FSoftObjectPath(Entry.Path).TryLoad();
        if(auto* Sequence=Cast<UAnimSequence>(Asset))
        {
            if(const auto* Model=Sequence->GetDataModel())for(const auto& Curve:Model->GetFloatCurves())if(Supported.Contains(Curve.GetName()))Next.Add(Curve.GetName(),Curve.FloatCurve);
            NextDuration=Sequence->GetPlayLength();
        }
        else if(auto* Pose=Cast<UPoseAsset>(Asset))
        {
            const auto Names=Pose->GetCurveFNames();const auto Values=Pose->GetCurveValues(FMath::Max(0,Entry.PoseIndex));
            for(int32 I=0;I<Names.Num()&&I<Values.Num();++I)Constant(Names[I],Values[I]);
        }
        else if(auto* RigPose=Cast<UControlRigPoseAsset>(Asset))
            for(const auto& Control:RigPose->Pose.CopyOfControls)if(Control.ControlType==ERigControlType::Float)Constant(Control.Name,Control.Value.Get<float>());
    }
    if(Next.IsEmpty()){Status=TEXT("No matching DNA expression curves. GUI/bone-only assets require rig conversion.");return false;}
    if(AutoHeadMotion)
    {
        HeadMotion.Clear();
        const FString Companion=Entry.Path.Replace(TEXT("_fmn_f_"),TEXT("_fmn_b_"));
        if(Companion!=Entry.Path&&NextDuration>0&&FPackageName::DoesPackageExist(FSoftObjectPath(Companion).GetLongPackageName()))HeadMotion.Load(Companion,Entry.Label+TEXT(" head motion"));
    }
    Curves=MoveTemp(Next);ExpressionDuration=NextDuration;Duration=FMath::Max(ExpressionDuration,HeadMotion.Duration);StartSeconds=Seconds;StartWall=FPlatformTime::Seconds();PoseTime=0;AnchorPoseTime=0;Playing=Duration>0;ActiveName=Entry.Label;Active=true;
    Status=FString::Printf(TEXT("Audition: %s (%d controls)"),*ActiveName,Curves.Num());return true;
}
void FOdysseyFacePoseLibrary::Clear(){Active=false;Playing=false;PoseTime=0;Duration=0;ExpressionDuration=0;AnchorPoseTime=0;Curves.Empty();HeadMotion.Clear();ActiveName.Empty();Status=TEXT("Playing desktop speech and expression curves.");}
void FOdysseyFacePoseLibrary::ClearHead(){HeadMotion.Clear();Duration=ExpressionDuration;if(Curves.IsEmpty()){Active=false;Playing=false;}PoseTime=FMath::Min(PoseTime,Duration);AnchorPoseTime=FMath::Min(AnchorPoseTime,Duration);}
bool FOdysseyFacePoseLibrary::SelectHead(const FOdysseyFacePoseEntry& Entry,double Seconds)
{
    if(!HeadMotion.Load(Entry.Path,Entry.Label)){Status=HeadMotion.Status;return false;}
    AutoHeadMotion=false;HeadEnabled=true;Duration=FMath::Max(ExpressionDuration,HeadMotion.Duration);
    Seek(0,Seconds);Playing=true;Active=true;Status=TEXT("Head motion: ")+HeadMotion.Status;return true;
}
TMap<FName,FOdysseyHeadMotionDelta> FOdysseyFacePoseLibrary::EvaluateHead() const
{
    if(!HeadEnabled||!HeadMotion.Sequence.IsValid())return {};
    const double Time=Loop&&HeadMotion.Duration>0?FMath::Fmod(PoseTime,HeadMotion.Duration):FMath::Min(PoseTime,HeadMotion.Duration);
    return HeadMotion.Evaluate(Time);
}
double FOdysseyFacePoseLibrary::EvaluateTime(double Seconds,double WallSeconds)
{
    if(WallSeconds<0)WallSeconds=FPlatformTime::Seconds();
    double Time=AnchorPoseTime;
    // Follow the audio position directly. A relative start anchor goes negative
    // after audio restarts/seeks backwards, freezing the pose until it catches up.
    if(Playing)Time=FollowSpeech?Seconds:Time+WallSeconds-StartWall;
    Time=FMath::Max(0.,Time);
    if(Playing&&Loop&&Duration>0)Time=FMath::Fmod(Time,Duration);
    else Time=FMath::Min(Time,Duration);
    if(Playing&&!FollowSpeech&&!Loop&&Time>=Duration){Playing=false;AnchorPoseTime=Duration;}
    PoseTime=Time;return Time;
}
void FOdysseyFacePoseLibrary::Seek(double Time,double Seconds,double WallSeconds)
{
    if(!FMath::IsFinite(Time)||!FMath::IsFinite(Seconds))return;
    if(WallSeconds<0)WallSeconds=FPlatformTime::Seconds();
    AnchorPoseTime=FMath::Clamp(Time,0.,Duration);PoseTime=AnchorPoseTime;
    StartSeconds=Seconds;StartWall=WallSeconds;
}
void FOdysseyFacePoseLibrary::SetPlaying(bool Value,double Seconds,double WallSeconds)
{
    if(WallSeconds<0)WallSeconds=FPlatformTime::Seconds();
    const double Time=EvaluateTime(Seconds,WallSeconds);
    Seek(Value&&Time>=Duration?0:Time,Seconds,WallSeconds);
    Playing=Value&&Active&&Duration>0;
}
void FOdysseyFacePoseLibrary::SetFollowSpeech(bool Value,double Seconds,double WallSeconds)
{
    if(WallSeconds<0)WallSeconds=FPlatformTime::Seconds();
    const double Time=EvaluateTime(Seconds,WallSeconds);
    FollowSpeech=Value;Seek(Time,Seconds,WallSeconds);
    if(Value){Playing=Active&&Duration>0;EvaluateTime(Seconds,WallSeconds);}
}
void FOdysseyFacePoseLibrary::SetLoop(bool Value,double Seconds,double WallSeconds)
{
    if(WallSeconds<0)WallSeconds=FPlatformTime::Seconds();
    const double Time=EvaluateTime(Seconds,WallSeconds);
    Loop=Value;Seek(Time,Seconds,WallSeconds);
}
float FOdysseyFacePoseLibrary::Compose(float Base,float Layer,float Weight,EOdysseyFaceBlendMode Mode)
{
    if(!FMath::IsFinite(Base))Base=0;
    Base=FMath::Clamp(Base,0.f,1.f);
    if(!FMath::IsFinite(Layer)||!FMath::IsFinite(Weight))return Base;
    Layer=FMath::Clamp(Layer,0.f,1.f);Weight=FMath::Clamp(Weight,0.f,1.f);
    float Result=Base;
    switch(Mode)
    {
    case EOdysseyFaceBlendMode::Blend:Result=FMath::Lerp(Base,Layer,Weight);break;
    case EOdysseyFaceBlendMode::Add:Result=Base+Layer*Weight;break;
    case EOdysseyFaceBlendMode::Multiply:Result=Base*FMath::Lerp(1.f,Layer,Weight);break;
    }
    return FMath::Clamp(Result,0.f,1.f);
}
float FOdysseyFacePoseLibrary::EvaluateCurve(const FRichCurve& Curve,float Time) const
{
    const auto& Keys=Curve.GetConstRefOfKeys();
    if(OriginalInterpolation||Keys.Num()<2||Time<=Keys[0].Time||Time>=Keys.Last().Time)return Curve.Eval(Time);
    int32 Low=0,High=Keys.Num()-1;
    while(High-Low>1){const int32 Mid=(Low+High)/2;if(Keys[Mid].Time<=Time)Low=Mid;else High=Mid;}
    const float Span=Keys[High].Time-Keys[Low].Time;if(Span<=0)return Keys[High].Value;
    const float T=(Time-Keys[Low].Time)/Span;
    if(KeyInterpolation.Shape==TEXT("Step"))return Keys[Low].Value;
    return FMath::Lerp(Keys[Low].Value,Keys[High].Value,KeyInterpolation.Ease(T));
}
void FOdysseyFacePoseLibrary::Blend(TMap<FName,float>& Controls,double Seconds)
{
    if(Active)
    {
        const double Clock=EvaluateTime(Seconds);
        const float Time=static_cast<float>(Loop&&ExpressionDuration>0?FMath::Fmod(Clock,ExpressionDuration):Clock);
        for(const auto& Pair:Curves)
        {
            const float Weight=Intensity*(ProtectSpeech&&!IsSpeechSafe(Pair.Key)?1-FMath::Clamp(SpeechProtection,0.f,1.f):1.f);
            if(Weight<=0)continue;
            const float Value=EvaluateCurve(Pair.Value,Time);if(!FMath::IsFinite(Value))continue;
            Controls.Add(Pair.Key,Compose(Controls.FindRef(Pair.Key),Value,Weight,BlendMode));
        }
    }
    LastEvaluated=Controls;
}
bool FOdysseyFacePoseLibrary::ParseCustom(const FString& Json,FString& Name,TMap<FName,float>& Controls)
{
    if(Json.Len()>65536)return false;
    TSharedPtr<FJsonObject> Root;FString Format,NextName;double Version;const TSharedPtr<FJsonObject>* Values=nullptr;
    if(!FJsonSerializer::Deserialize(TJsonReaderFactory<>::Create(Json),Root)||!Root.IsValid()||!Root->TryGetStringField(TEXT("Format"),Format)||Format!=TEXT("odyssey.face-pose")||!Root->HasTypedField<EJson::Number>(TEXT("Version"))||!Root->TryGetNumberField(TEXT("Version"),Version)||Version!=1||!Root->TryGetStringField(TEXT("Name"),NextName)||NextName.TrimStartAndEnd().IsEmpty()||NextName.Len()>128||!Root->TryGetObjectField(TEXT("Controls"),Values)||!Values||!Values->IsValid()||(*Values)->Values.Num()>512||(*Values)->Values.IsEmpty())return false;
    TMap<FName,float> Next;
    for(const auto& Pair:(*Values)->Values)
    {
        double Value;
        if(!Pair.Key.StartsWith(TEXT("CTRL_expressions_"))||Pair.Key.Len()>128||Pair.Value->Type!=EJson::Number||!Pair.Value->TryGetNumber(Value)||!FMath::IsFinite(Value)||Value<0||Value>1)return false;
        Next.Add(FName(*Pair.Key),static_cast<float>(Value));
    }
    Name=NextName;Controls=MoveTemp(Next);return true;
}
FString FOdysseyFacePoseLibrary::WriteCustom(const FString& Name,const TMap<FName,float>& Controls)
{
    auto Root=MakeShared<FJsonObject>();Root->SetStringField(TEXT("Format"),TEXT("odyssey.face-pose"));Root->SetNumberField(TEXT("Version"),1);Root->SetStringField(TEXT("Name"),Name);
    auto Values=MakeShared<FJsonObject>();for(const auto& Pair:Controls)Values->SetNumberField(Pair.Key.ToString(),Pair.Value);Root->SetObjectField(TEXT("Controls"),Values);
    FString Json;FJsonSerializer::Serialize(Root,TJsonWriterFactory<>::Create(&Json));return Json;
}
bool FOdysseyFacePoseLibrary::SaveCurrent(const FString& Name,const TMap<FName,float>& Controls)
{
    TMap<FName,float> Values;for(const auto& Pair:Controls)if(Supported.Contains(Pair.Key)&&(!ProtectSpeech||SpeechProtection<1.f||IsSpeechSafe(Pair.Key)))Values.Add(Pair);
    const FString Json=WriteCustom(Name.TrimStartAndEnd(),Values);FString CheckName;TMap<FName,float> Check;
    if(!ParseCustom(Json,CheckName,Check)){Status=TEXT("Enter a name and preview a valid facial pose before saving.");return false;}
    IFileManager::Get().MakeDirectory(*CustomDirectory,true);
    const FString Path=CustomDirectory/(FGuid::NewGuid().ToString(EGuidFormats::Digits)+TEXT(".opose.json"));
    if(!FFileHelper::SaveStringToFile(Json,*(Path+TEXT(".tmp")))||!IFileManager::Get().Move(*Path,*(Path+TEXT(".tmp")),false,true)){Status=TEXT("Could not save custom pose.");return false;}
    Status=TEXT("Saved custom pose: ")+CheckName;Refresh();return true;
}

void FOdysseyFacePoseLibrary::Expand(FOdysseyFacePoseEntry& Entry)
{
    if(Entry.Kind!=TEXT("PoseAsset")||Entry.PoseIndex!=INDEX_NONE||!Entry.Children.IsEmpty())return;
    auto* Asset=Cast<UPoseAsset>(FSoftObjectPath(Entry.Path).TryLoad());if(!Asset)return;
    const auto& Names=Asset->GetPoseFNames();
    for(int32 I=0;I<Names.Num();++I)
    {auto Child=MakeShared<FOdysseyFacePoseEntry>();Child->Label=Names[I].ToString();Child->Path=Entry.Path;Child->Kind=Entry.Kind;Child->PoseIndex=I;Entry.Children.Add(Child);}
}
