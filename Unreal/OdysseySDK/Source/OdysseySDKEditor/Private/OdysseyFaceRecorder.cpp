#include "OdysseyFaceRecorder.h"
#include "Animation/AnimSequence.h"
#include "Animation/Skeleton.h"
#include "Engine/SkeletalMesh.h"
#include "Animation/AnimData/IAnimationDataController.h"
#include "Animation/AnimData/CurveIdentifier.h"
#include "AssetToolsModule.h"
#include "IAssetTools.h"
#include "AssetRegistry/AssetRegistryModule.h"
#include "ObjectTools.h"
#include "Misc/PackageName.h"
#include "Misc/Paths.h"
#include "HAL/FileManager.h"
#include "UObject/Package.h"
#include "UObject/SavePackage.h"
bool FOdysseyFaceRecorder::Start(USkeleton* Skeleton,const FString& InCharacter)
{
    if(!Skeleton||Skeleton->GetReferenceSkeleton().GetNum()==0){Status=TEXT("Load a character with a face skeleton before recording.");return false;}
    Target.Reset(Skeleton);Character=InCharacter;Times.Empty();Curves.Empty();Bones.Empty();Keys=0;Recording=true;Status=TEXT("Recording evaluated facial animation…");return true;
}
void FOdysseyFaceRecorder::Append(double Seconds,const FString& InCharacter,const TMap<FName,float>& Controls,const TMap<FName,FTransform>& Head)
{
    if(!Recording||!FMath::IsFinite(Seconds))return;
    if(Character!=InCharacter){Stop();Status=TEXT("Character changed; stopped and retained the take.");return;}
    if(!Times.IsEmpty()&&Seconds-Last<1.0/60.0)return;
    if(!Times.IsEmpty()&&Seconds-Last>.25){Stop();Status=TEXT("Recording stopped after a preview stall; partial take retained.");return;}
    if(Keys+2*Controls.Num()+Curves.Num()+10*FMath::Max(Head.Num(),Bones.Num())>2000000||(!Times.IsEmpty()&&Seconds-Origin>300)){Stop();Status=TEXT("Capture reached its five-minute / 2,000,000-key limit.");return;}
    if(Times.IsEmpty()){Origin=Seconds;for(const auto& Pair:Head)Bones.Add(Pair.Key);}
    Last=Seconds;const float Time=Seconds-Origin;Times.Add(Time);
    for(auto& Pair:Curves)if(!Controls.Contains(Pair.Key)){const auto Key=Pair.Value.AddKey(Time,0.f);Pair.Value.SetKeyInterpMode(Key,RCIM_Linear);++Keys;}
    for(const auto& Pair:Controls)
    {
        if(!Pair.Key.ToString().StartsWith(TEXT("CTRL_expressions_"))||!FMath::IsFinite(Pair.Value))continue;
        auto& Curve=Curves.FindOrAdd(Pair.Key);if(Curve.GetNumKeys()==0&&Time>0)Curve.AddKey(0,0);
        const auto Key=Curve.AddKey(Time,Pair.Value);Curve.SetKeyInterpMode(Key,RCIM_Linear);++Keys;
    }
    for(auto& Pair:Bones){const auto* Pose=Head.Find(Pair.Key);Pair.Value.Add(Pose?*Pose:Pair.Value.IsEmpty()?FTransform::Identity:Pair.Value.Last());Keys+=10;}
}
void FOdysseyFaceRecorder::Stop(){Recording=false;Status=Times.Num()>1?TEXT("Take ready. Name and save it as an Animation Sequence."):TEXT("Record at least two samples before saving.");}
bool FOdysseyFaceRecorder::Populate(UAnimSequence* Sequence,FString& Error) const
{
    if(!Sequence||!Target.IsValid()||Times.Num()<2||(Curves.IsEmpty()&&Bones.IsEmpty())){Error=TEXT("The take has no usable facial or head animation.");return false;}
    Sequence->SetSkeleton(Target.Get());
    // MetaHumans share a skeleton asset while retaining character-specific neutral bone poses.
    // Preserve the pose these absolute tracks were captured against for later retargeting.
    if(auto* Mesh=LoadObject<USkeletalMesh>(nullptr,*Character);Mesh&&Mesh->GetSkeleton()==Target.Get()&&!Mesh->HasAnyFlags(RF_Transient))
    {
        Sequence->SetRetargetSourceAsset(Mesh);Sequence->UpdateRetargetSourceAssetData();
    }
    auto& Controller=Sequence->GetController();Controller.InitializeModel();Controller.OpenBracket(FText::FromString(TEXT("Recorded OdysseyDNA performance")),false);
    const int32 Fps=FramesPerSecond==30?30:60;const int32 Frames=FMath::Max(1,FMath::CeilToInt(Times.Last()*Fps));Controller.SetFrameRate(FFrameRate(Fps,1),false);Controller.SetNumberOfFrames(FFrameNumber(Frames),false);
    bool Good=true;
    for(const auto& Pair:Curves)
    {
        const FAnimationCurveIdentifier Id(Pair.Key,ERawCurveTrackTypes::RCT_Float);TArray<FRichCurveKey> Sampled;Sampled.Reserve(Frames+1);
        for(int32 I=0;I<=Frames;++I){FRichCurveKey Key(float(I)/Fps,Pair.Value.Eval(float(I)/Fps));Key.InterpMode=RCIM_Linear;Sampled.Add(Key);}
        Good=Controller.AddCurve(Id,AACF_DefaultCurve,false)&&Controller.SetCurveKeys(Id,Sampled,false)&&Good;
    }
    for(const auto& Pair:Bones)
    {
        TArray<FVector3f> Positions,Scales;TArray<FQuat4f> Rotations;int32 Sample=0;
        for(int32 I=0;I<=Frames;++I)
        {
            const double Time=double(I)/Fps;while(Sample+1<Times.Num()-1&&Times[Sample+1]<Time)++Sample;
            const int32 Next=FMath::Min(Sample+1,Times.Num()-1);const float Alpha=Next==Sample?0:FMath::Clamp((Time-Times[Sample])/(Times[Next]-Times[Sample]),0.0,1.0);
            FTransform Transform;Transform.Blend(Pair.Value[Sample],Pair.Value[Next],Alpha);Positions.Add(FVector3f(Transform.GetTranslation()));Rotations.Add(FQuat4f(Transform.GetRotation()));Scales.Add(FVector3f(Transform.GetScale3D()));
        }
        Good=Controller.AddBoneCurve(Pair.Key,false)&&Controller.SetBoneTrackKeys(Pair.Key,Positions,Rotations,Scales,false)&&Good;
    }
    Controller.NotifyPopulated();Controller.CloseBracket(false);if(!Good){Error=TEXT("Unreal rejected a recorded track.");return false;}Sequence->PostEditChange();Sequence->WaitOnExistingCompression();return true;
}
UAnimSequence* FOdysseyFaceRecorder::Save(const FString& Name)
{
    if(Recording){Status=TEXT("Stop recording before saving.");return nullptr;}
    FString Clean=ObjectTools::SanitizeObjectName(Name.TrimStartAndEnd());if(Clean.IsEmpty()){Status=TEXT("Enter an animation name.");return nullptr;}
    if(!Target.IsValid()||Times.Num()<2||(Curves.IsEmpty()&&Bones.IsEmpty())){Status=TEXT("The take has no usable facial or head animation.");return nullptr;}
    FString PackageName,AssetName;FModuleManager::LoadModuleChecked<FAssetToolsModule>(TEXT("AssetTools")).Get().CreateUniqueAssetName(TEXT("/Game/Odyssey/Animations/")+Clean,TEXT(""),PackageName,AssetName);
    auto* Asset=NewObject<UAnimSequence>(CreatePackage(*PackageName),*AssetName,RF_Public|RF_Standalone);
    if(!Populate(Asset,Status)){Asset->ClearFlags(RF_Public|RF_Standalone);return nullptr;}
    const FString File=FPackageName::LongPackageNameToFilename(PackageName,FPackageName::GetAssetPackageExtension());IFileManager::Get().MakeDirectory(*FPaths::GetPath(File),true);
    FSavePackageArgs Args;Args.TopLevelFlags=RF_Public|RF_Standalone;Args.SaveFlags=SAVE_NoError;
    if(!UPackage::SavePackage(Asset->GetOutermost(),Asset,*File,Args)){Status=TEXT("Could not save animation; the recorded take is retained.");Asset->ClearFlags(RF_Public|RF_Standalone);return nullptr;}
    FAssetRegistryModule::AssetCreated(Asset);Asset->GetOutermost()->SetDirtyFlag(false);Status=TEXT("Saved ")+Asset->GetPathName()+TEXT(". Add to a compatible MetaHuman face in Sequencer; keep its RigLogic graph enabled.");return Asset;
}
