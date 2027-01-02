#pragma once
#include "CoreMinimal.h"
#include "ReferenceSkeleton.h"
#include "Policies/CondensedJsonPrintPolicy.h"
#include "Dom/JsonObject.h"
#include "Serialization/JsonSerializer.h"
#include "Interfaces/IPluginManager.h"
/** Final expression controls after speech, content packs and regional-loop composition, before RigLogic. */
struct FOdysseyFaceFeedback
{
    // Rotation (XYZW) and translation in bone lengths, expressed in neutral
    // mesh axes. Exclude all root, actor and camera motion.
    static TSharedPtr<FJsonObject> Motion(const FReferenceSkeleton& Ref,const TArray<FTransform>& Local)
    {
        auto Result=MakeShared<FJsonObject>();
        auto Row=[&](const TCHAR* Name,std::initializer_list<double> Components)
        {
            TArray<TSharedPtr<FJsonValue>> Values;
            for(double V:Components)Values.Add(MakeShared<FJsonValueNumber>(V));
            Result->SetArrayField(Name,MoveTemp(Values));
        };
        const auto& Bind=Ref.GetRefBonePose();
        FTransform Neutral=FTransform::Identity,Pose=FTransform::Identity;
        int32 Previous=INDEX_NONE;
        for(const TCHAR* Name:{TEXT("neck_01"),TEXT("neck_02"),TEXT("head")})
        {
            const int32 I=Ref.FindBoneIndex(FName(Name));
            if(!Local.IsValidIndex(I)||!Bind.IsValidIndex(I)||Local[I].ContainsNaN())return nullptr;
            if(Previous==INDEX_NONE)
            {
                for(int32 P=Ref.GetParentIndex(I);P!=INDEX_NONE;P=Ref.GetParentIndex(P))Neutral=Neutral*Bind[P];
                Pose=Neutral;
            }
            else if(Ref.GetParentIndex(I)!=Previous)return nullptr;
            Previous=I;
            const double Length=Bind[I].GetTranslation().Length();
            if(Length<UE_SMALL_NUMBER)return nullptr;
            const FQuat Parent=Neutral.GetRotation();
            const FQuat Q=(Parent*Local[I].GetRotation()*Bind[I].GetRotation().Inverse()*Parent.Inverse()).GetNormalized();
            const FVector T=Parent.RotateVector(Local[I].GetTranslation()-Bind[I].GetTranslation())/Length;
            Row(Name,{Q.X,Q.Y,Q.Z,Q.W,T.X,T.Y,T.Z});
            Neutral=Bind[I]*Neutral;
            Pose=Local[I]*Pose;
        }
        // Rigid fallback for schematic and six-axis rigs.
        const FQuat Basis=FRotator(0,90,0).Quaternion();
        const FRotator R=(Basis.Inverse()*Pose.GetRotation()*Neutral.GetRotation().Inverse()*Basis).Rotator();
        const FVector T=(Pose.GetTranslation()-Neutral.GetTranslation())/Bind[Previous].GetTranslation().Length();
        Row(TEXT("Projected"),{-R.Yaw/45.,-R.Pitch/30.,R.Roll/25.,T.X/.2,T.Z/.2,T.Y/.2});
        return Result;
    }

    static FString Write(const FString& Session,const FString& Stream,int64 Sequence,double EngineSeconds,double PlaybackSeconds,
        const FString& Character,const FString& Pose,const TMap<FName,float>& Controls,bool ShowSubtitles=true,double SubtitleRevision=0, double SourceSequence=-1, TSharedPtr<FJsonObject> Head=nullptr,int32* CurveCount=nullptr)
    {
        if(Session.IsEmpty()||Controls.IsEmpty()||Controls.Num()>512)return FString();
        auto Root=MakeShared<FJsonObject>();Root->SetStringField(TEXT("Format"),TEXT("odyssey.face-feedback"));Root->SetNumberField(TEXT("Version"),1);
        Root->SetStringField(TEXT("Session"),Session);Root->SetStringField(TEXT("Stream"),Stream);Root->SetNumberField(TEXT("Sequence"),Sequence);
        Root->SetNumberField(TEXT("EngineSeconds"),EngineSeconds);Root->SetNumberField(TEXT("PlaybackSeconds"),PlaybackSeconds);
        Root->SetStringField(TEXT("Character"),Character);Root->SetStringField(TEXT("Pose"),Pose);auto Values=MakeShared<FJsonObject>();
        if(SourceSequence>=0)Root->SetNumberField(TEXT("SourceSequence"),SourceSequence);
        if(Head.IsValid())Root->SetObjectField(TEXT("Motion"),Head);
        Root->SetBoolField(TEXT("ShowSubtitles"),ShowSubtitles);Root->SetNumberField(TEXT("SubtitleRevision"),SubtitleRevision);
        const auto Plugin=IPluginManager::Get().FindPlugin(TEXT("OdysseySDK"));if(Plugin.IsValid())Root->SetStringField(TEXT("PluginVersion"),Plugin->GetDescriptor().VersionName);
        for(const auto& Pair:Controls)if(Pair.Key.ToString().StartsWith(TEXT("CTRL_expressions_"))&&FMath::IsFinite(Pair.Value))Values->SetNumberField(Pair.Key.ToString(),Pair.Value);
        if(CurveCount)*CurveCount=Values->Values.Num();
        Root->SetObjectField(TEXT("Curves"),Values);FString Json;FJsonSerializer::Serialize(Root,TJsonWriterFactory<TCHAR,TCondensedJsonPrintPolicy<TCHAR>>::Create(&Json));
        return FTCHARToUTF8(*Json).Length()<=65536?Json:FString();
    }
};
