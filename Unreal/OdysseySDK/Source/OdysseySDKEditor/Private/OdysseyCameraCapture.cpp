// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "OdysseyCameraCapture.h"
#include "ILiveLinkClient.h"
#include "Features/IModularFeatures.h"
#include "Roles/LiveLinkBasicRole.h"

namespace { ILiveLinkClient* Client(){return IModularFeatures::Get().IsModularFeatureAvailable(ILiveLinkClient::ModularFeatureName)?&IModularFeatures::Get().GetModularFeature<ILiveLinkClient>(ILiveLinkClient::ModularFeatureName):nullptr;} }
FString FOdysseyCameraCapture::Region(FName Control)
{
    const FString Name=Control.ToString();
    if(Name.StartsWith(TEXT("CTRL_expressions_eyeLook")))return TEXT("Eyes");
    if(Name.StartsWith(TEXT("CTRL_expressions_eyeCheek"))||Name.StartsWith(TEXT("CTRL_expressions_cheek")))return TEXT("Cheeks");
    if(Name.StartsWith(TEXT("CTRL_expressions_eye")))return TEXT("Eyelids");
    if(Name.StartsWith(TEXT("CTRL_expressions_brow")))return TEXT("Brows");
    if(Name.StartsWith(TEXT("CTRL_expressions_nose")))return TEXT("Nose");
    if(Name.StartsWith(TEXT("CTRL_expressions_mouth")))return TEXT("Mouth");
    if(Name.StartsWith(TEXT("CTRL_expressions_jaw")))return TEXT("Jaw");
    if(Name.StartsWith(TEXT("CTRL_expressions_ear")))return TEXT("Ears");
    if(Name.StartsWith(TEXT("CTRL_expressions_tongue")))return TEXT("Tongue");
    return TEXT("Other face");
}
TArray<FName> FOdysseyCameraCapture::Subjects()
{
    TArray<FName> Names;if(auto* C=Client())for(const auto& Key:C->GetSubjectsSupportingRole(ULiveLinkBasicRole::StaticClass(),false,true))Names.AddUnique(Key.SubjectName.Name);
    Names.Sort(FNameLexicalLess());return Names;
}
bool FOdysseyCameraCapture::Extract(const FLiveLinkBaseStaticData& Static,const FLiveLinkBaseFrameData& Frame,const TSet<FName>& Supported,TMap<FName,float>& Out)
{
    Out.Empty();if(Static.PropertyNames.Num()!=Frame.PropertyValues.Num())return false;
    const int32 Version=Static.PropertyNames.IndexOfByKey(FName(TEXT("MHFDSVersion")));
    if(Version==INDEX_NONE||Frame.PropertyValues[Version]!=1)return false;
    for(int32 I=0;I<Static.PropertyNames.Num();++I)
    {
        const FName Name=Static.PropertyNames[I];if(!Name.ToString().StartsWith(TEXT("CTRL_expressions_"))||!Supported.Contains(Name))continue;
        const float V=Frame.PropertyValues[I];if(!FMath::IsFinite(V)){Out.Empty();return false;}
        Out.Add(Name,FMath::Clamp(V,0.f,1.f));
    }
    return !Out.IsEmpty();
}
void FOdysseyCameraCapture::Poll(const TSet<FName>& Supported)
{
    Ready=false;Values.Empty();
    if(!Enabled){Status=TEXT("Camera contribution off. Manage the device in Live Link.");return;}
    auto* C=Client();if(!C||Subject.IsNone()){Status=TEXT("Select a MetaHuman Video subject from Live Link.");return;}
    FLiveLinkSubjectFrameData Frame;
    if(!C->IsSubjectValid(FLiveLinkSubjectName(Subject))||!C->EvaluateFrame_AnyThread(FLiveLinkSubjectName(Subject),ULiveLinkBasicRole::StaticClass(),Frame)){Status=TEXT("Waiting for camera tracking. Check the source in Live Link.");return;}
    const auto* Static=Frame.StaticData.Cast<FLiveLinkBaseStaticData>();const auto* Data=Frame.FrameData.Cast<FLiveLinkBaseFrameData>();
    const double Age=Data?FPlatformTime::Seconds()-Data->WorldTime.GetOffsettedTime():1;
    if(!Static||!Data||!FMath::IsFinite(Age)||Age>.5||Age<-.5||!Extract(*Static,*Data,Supported,Values)){Status=TEXT("No fresh MetaHuman facial data. Use a MetaHuman Video source (FDS), not an ARKit-only source.");return;}
    Ready=true;Status=FString::Printf(TEXT("Live: %s (%d facial controls)"),*Subject.ToString(),Values.Num());
}
TMap<FName,float> FOdysseyCameraCapture::SelectedValues() const
{
    TMap<FName,float> Result;if(Enabled&&Ready)for(const auto& Pair:Values)if(Regions.Contains(Region(Pair.Key)))Result.Add(Pair.Key,Pair.Value);return Result;
}
void FOdysseyCameraCapture::Apply(TMap<FName,float>& Controls) const
{
    for(const auto& Pair:SelectedValues())Controls.FindOrAdd(Pair.Key)=FMath::Lerp(Controls.FindRef(Pair.Key),Pair.Value,FMath::Clamp(Blend,0.f,1.f));
}
