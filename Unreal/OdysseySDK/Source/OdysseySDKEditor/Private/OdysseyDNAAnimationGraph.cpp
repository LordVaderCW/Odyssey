// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "OdysseyDNAAnimationGraph.h"
#include "OdysseyFacePoseLibrary.h"
#include "OdysseyFaceRecorder.h"
#include "OdysseyDNAAssets.h"
#include "OdysseyFaceFrame.h"
#include "AnimGraphNode_OdysseyDNA.h"
#include "AnimGraphNode_Root.h"
#include "Animation/AnimBlueprint.h"
#include "Animation/AnimBlueprintGeneratedClass.h"
#include "Kismet2/KismetEditorUtilities.h"
#include "Kismet2/BlueprintEditorUtils.h"
#include "AnimationGraphSchema.h"
#include "Engine/SkeletalMesh.h"
#include "Components/SkeletalMeshComponent.h"
#include "PreviewScene.h"
#include "Editor.h"
#include "Subsystems/AssetEditorSubsystem.h"
#include "Toolkits/AssetEditorToolkit.h"
#include "Toolkits/IToolkitHost.h"
#include "BlueprintEditor.h"
#include "Framework/Application/SlateApplication.h"
#include "AssetToolsModule.h"
#include "IAssetTools.h"
#include "AssetRegistry/AssetRegistryModule.h"
#include "ObjectTools.h"
#include "Misc/PackageName.h"
#include "UObject/SavePackage.h"
#include "HAL/FileManager.h"
#include "PropertyCustomizationHelpers.h"
#include "Widgets/Input/SButton.h"
#include "Widgets/Input/SCheckBox.h"
#include "Widgets/Input/SEditableTextBox.h"
#include "Widgets/Input/SSpinBox.h"
#include "Widgets/Text/STextBlock.h"
#include "Widgets/SBoxPanel.h"

struct FOdysseyDNAProfileCache
{
    TStrongObjectPtr<UOdysseyDNAExpressionProfile> Asset;
    FOdysseyFacePoseLibrary Poses;
    FOdysseySpeechBlend Speech;
    FOdysseyDNAProfileCache(UOdysseyDNAExpressionProfile* Value,const TSet<FName>& Controls):Asset(Value),Poses(Controls){}
};
FOdysseyDNAAnimationGraph::FOdysseyDNAAnimationGraph()
{
    ModifiedHandle=FCoreUObjectDelegates::OnObjectModified.AddLambda([this](UObject* Object){if(Object&&Object->IsA<UOdysseyDNAExpressionProfile>())Profiles.Remove(Object->GetPathName());});
    PropertyHandle=FCoreUObjectDelegates::OnObjectPropertyChanged.AddLambda([this](UObject* Object,FPropertyChangedEvent&){if(Object&&Object->IsA<UOdysseyDNAExpressionProfile>())Profiles.Remove(Object->GetPathName());});
}
FOdysseyDNAAnimationGraph::~FOdysseyDNAAnimationGraph(){FCoreUObjectDelegates::OnObjectModified.Remove(ModifiedHandle);FCoreUObjectDelegates::OnObjectPropertyChanged.Remove(PropertyHandle);if(Scene&&Component)Scene->RemoveComponent(Component);}
bool FOdysseyDNAAnimationGraph::PrepareProfiles(USkeletalMesh* Mesh,FOdysseyDNAInputs& Inputs,const FOdysseyFaceFrame* Speech)
{
    TArray<UEdGraph*> Graphs;Blueprint->GetAllGraphs(Graphs);
    for(UEdGraph* Graph:Graphs)for(UEdGraphNode* GraphNode:Graph->Nodes)
    {
        auto* Node=Cast<UAnimGraphNode_OdysseyDNA>(GraphNode);if(!Node||Node->Node.Operation!=EOdysseyDNAOperation::Profile||!Node->Node.Enabled)continue;
        const auto& Settings=Node->Node;const auto Key=FOdysseyDNAEvaluation::ProfileKey(Settings.ExpressionProfile,Settings.Source);
        if(Inputs.ProfileSources.Contains(Key))continue;
        const FString ProfilePath=Settings.ExpressionProfile.ToString();auto Cached=Profiles.FindRef(ProfilePath);
        if(!Cached)
        {
            auto* Asset=Cast<UOdysseyDNAExpressionProfile>(Settings.ExpressionProfile.TryLoad());
            if(!Asset){Status=TEXT("Graph expression profile is missing. Existing pipeline retained.");return false;}
            TSet<FName> Controls;
            for(const auto& Pair:Asset->Expression.Curves)Controls.Add(Pair.Key);
            for(const auto& Pair:Asset->Pose.Curves)Controls.Add(Pair.Key);
            for(const auto& Region:Asset->Regions)for(const auto& Pair:Region.Value.Curves)Controls.Add(Pair.Key);
            for(const auto& Source:Inputs.Sources)for(const auto& Pair:Source.Value.Curves)Controls.Add(Pair.Key);
            Cached=MakeShared<FOdysseyDNAProfileCache>(Asset,Controls);
            if(!Asset->Apply(Cached->Poses,Cached->Speech,Inputs.Seconds,Status))return false;
            if(Cached->Poses.DefaultBlinks)Cached->Poses.LoadDefaultBlinks();
            Profiles.Add(ProfilePath,Cached);
        }
        auto Poses=Cached->Poses;Poses.Playing=false;Poses.BlinkStartWall=0;
        Poses.Seek(Poses.Loop&&Poses.Duration>0?FMath::Fmod(Inputs.Seconds,Poses.Duration):Inputs.Seconds,Inputs.Seconds,Inputs.Seconds);
        FOdysseyDNAPerformance Result;if(const auto* Source=Inputs.Sources.Find(Settings.Source))Result=*Source;
        if(Speech&&(Settings.Source==EOdysseyDNASource::LipSync||Settings.Source==EOdysseyDNASource::Speech))Cached->Speech.Apply(*Speech,Result.Curves);
        Poses.Incoming.Apply(Result.Curves);
        const auto& Ref=Mesh->GetRefSkeleton();const int32 Head=Ref.FindBoneIndex(TEXT("head"));
        if(Head!=INDEX_NONE&&(Settings.Source==EOdysseyDNASource::LipSync||Settings.Source==EOdysseyDNASource::Speech||Settings.Source==EOdysseyDNASource::Directions))
        {
            FQuat Rotation=FQuat::Identity;for(int32 I=Head;I!=INDEX_NONE;I=Ref.GetParentIndex(I))Rotation=Ref.GetRefBonePose()[I].GetRotation()*Rotation;
            const auto Delta=FOdysseyHeadMotion::FromControls(Result.Curves,Rotation);const auto& R=Ref.GetRefBonePose()[Head];
            Result.BoneDeltas.Add(TEXT("head"),FTransform(Delta.Rotation,R.GetRotation().RotateVector(Delta.Translation)*R.GetTranslation().Length()));
        }
        Poses.Blend(Result.Curves,Inputs.Seconds,Inputs.Seconds);
        if(Poses.HeadEnabled)
        {
            FOdysseyDNAPerformance HeadLayer;
            for(const auto& Pair:Poses.EvaluateHead()){const int32 I=Ref.FindBoneIndex(Pair.Key);if(I!=INDEX_NONE){const auto& R=Ref.GetRefBonePose()[I];HeadLayer.BoneDeltas.Add(Pair.Key,FTransform(Pair.Value.Rotation,R.GetRotation().RotateVector(Pair.Value.Translation)*R.GetTranslation().Length()));}}
            Result=FOdysseyDNAEvaluation::Mix(Result,HeadLayer,Poses.HeadWeight,EOdysseyDNAMix::Blend,false);
        }
        FOdysseyDNAEvaluation::Sanitize(Result);Inputs.ProfileSources.Add(Key,MoveTemp(Result));
    }
    return true;
}
bool FOdysseyDNAAnimationGraph::Select(const FString& AssetPath)
{
    if(AssetPath.IsEmpty()){Blueprint.Reset();Path.Empty();Enabled=false;Status=TEXT("Graph cleared; existing animation pipeline active.");return true;}
    auto* Next=LoadObject<UAnimBlueprint>(nullptr,*AssetPath);
    if(!Next||!Next->ParentClass||!Next->ParentClass->IsChildOf(UOdysseyDNAAnimationInstance::StaticClass())){Status=TEXT("Select an Animation Blueprint derived from OdysseyDNAAnimationInstance.");return false;}
    Blueprint.Reset(Next);Path=Next->GetPathName();Status=TEXT("Graph selected. Compile changes in the Blueprint editor.");return true;
}
void FOdysseyDNAAnimationGraph::OpenEditor()
{
    if(!Blueprint.IsValid()||!GEditor)return;
    GEditor->GetEditorSubsystem<UAssetEditorSubsystem>()->OpenEditorForAsset(Blueprint.Get());
    if(auto* AssetEditor=GEditor->GetEditorSubsystem<UAssetEditorSubsystem>()->FindEditorForAsset(Blueprint.Get(),false))
        for(UEdGraph* Graph:Blueprint->FunctionGraphs)if(Graph->GetFName()==TEXT("AnimGraph"))
        {
            if(auto GraphEditor=static_cast<FBlueprintEditor*>(AssetEditor)->OpenGraphAndBringToFront(Graph))
            {
                GraphEditor->NotifyGraphChanged();GraphEditor->ZoomToFit(false);
            }
            break;
        }
    if(Component&&Component->GetAnimInstance())Blueprint->SetObjectBeingDebugged(Component->GetAnimInstance());
}
TSharedPtr<SWindow> FOdysseyDNAAnimationGraph::EditorWindow() const
{
    if(Blueprint.IsValid()&&GEditor)if(auto* Editor=GEditor->GetEditorSubsystem<UAssetEditorSubsystem>()->FindEditorForAsset(Blueprint.Get(),false))
        return FSlateApplication::Get().FindWidgetWindow(static_cast<FAssetEditorToolkit*>(Editor)->GetToolkitHost()->GetParentWidget());
    return nullptr;
}
bool FOdysseyDNAAnimationGraph::Evaluate(USkeletalMesh* Mesh,const FOdysseyDNAInputs& Inputs,FOdysseyDNAPerformance& Output,const FOdysseyFaceFrame* Speech)
{
    if(!Enabled)return false;
    if(!Blueprint.IsValid()||Blueprint->Status==BS_Error||!Blueprint->GeneratedClass||!Mesh||Blueprint->TargetSkeleton!=Mesh->GetSkeleton())
    {Status=TEXT("Graph unavailable, has compile errors, or uses a different skeleton. Existing pipeline retained.");return false;}
    if(!Scene)
    {
        Scene=MakeUnique<FPreviewScene>(FPreviewScene::ConstructionValues().SetCreatePhysicsScene(false));
        Component=NewObject<USkeletalMeshComponent>();Component->SetDisablePostProcessBlueprint(true);Component->SetVisibility(false);
        Component->VisibilityBasedAnimTickOption=EVisibilityBasedAnimTickOption::AlwaysTickPoseAndRefreshBones;
        Component->SetComponentTickEnabled(false);Component->SetForcedLOD(1);Scene->AddComponent(Component,FTransform::Identity);
    }
    if(Component->GetSkeletalMeshAsset()!=Mesh)Component->SetSkeletalMesh(Mesh);
    if(Component->GetAnimClass()!=Blueprint->GeneratedClass)Component->SetAnimInstanceClass(Blueprint->GeneratedClass);
    auto* Instance=Cast<UOdysseyDNAAnimationInstance>(Component->GetAnimInstance());if(!Instance){Status=TEXT("Could not initialise graph. Existing pipeline retained.");return false;}
    Instance->bUseMultiThreadedAnimationUpdate=false;auto Snapshot=Inputs;if(!PrepareProfiles(Mesh,Snapshot,Speech))return false;for(const auto& Pair:Parameters)Snapshot.Parameters.Add(Pair);Instance->SetPerformanceInputs(Snapshot);
    Component->TickAnimation(0.f,false);Component->RefreshBoneTransforms();
    FOdysseyDNAPerformance Result;Instance->AppendAnimationCurveList(EAnimCurveType::AttributeCurve,Result.Curves);
    const auto& Ref=Mesh->GetRefSkeleton();const auto& Pose=Component->GetBoneSpaceTransforms();
    for(int32 I=0;I<Ref.GetNum()&&I<Pose.Num();++I)if(FOdysseyDNAEvaluation::IsHeadBone(Ref.GetBoneName(I)))
    {
        const auto& R=Ref.GetRefBonePose()[I];Result.BoneDeltas.Add(Ref.GetBoneName(I),FTransform((R.GetRotation().Inverse()*Pose[I].GetRotation()).GetNormalized(),Pose[I].GetTranslation()-R.GetTranslation()));
    }
    FOdysseyDNAEvaluation::Sanitize(Result);LastOutput=Result;LastSeconds=Inputs.Seconds;Output=MoveTemp(Result);
    Status=Inputs.HasSeparatedDirections?TEXT("Graph active. Speech and directions are separate sources."):TEXT("Graph active. Legacy input: LipSync includes baked directions; separate Speech / Directions unavailable.");return true;
}
UAnimBlueprint* FOdysseyDNAAnimationGraph::Create(USkeletalMesh* Mesh,const FString& Name,FString& Error,bool Save)
{
    if(!Mesh||!Mesh->GetSkeleton()){Error=TEXT("Load a character before creating its animation graph.");return nullptr;}
    FString PackageName,AssetName;
    FModuleManager::LoadModuleChecked<FAssetToolsModule>(TEXT("AssetTools")).Get().CreateUniqueAssetName(TEXT("/Game/Odyssey/AnimationGraphs/")+ObjectTools::SanitizeObjectName(Name.IsEmpty()?TEXT("DNA_Performance"):Name),TEXT(""),PackageName,AssetName);
    UObject* Outer=Save?CreatePackage(*PackageName):GetTransientPackage();
    auto* BP=Cast<UAnimBlueprint>(FKismetEditorUtilities::CreateBlueprint(UOdysseyDNAAnimationInstance::StaticClass(),Outer,*AssetName,BPTYPE_Normal,UAnimBlueprint::StaticClass(),UAnimBlueprintGeneratedClass::StaticClass()));
    if(!BP){Error=TEXT("Could not create Animation Blueprint.");return nullptr;}
    BP->TargetSkeleton=Mesh->GetSkeleton();BP->SetPreviewMesh(Mesh);
    UEdGraph* Graph=nullptr;for(UEdGraph* G:BP->FunctionGraphs)if(G->GetFName()==TEXT("AnimGraph")){Graph=G;break;}
    if(!Graph){Error=TEXT("Animation graph was not created.");return nullptr;}
    UAnimGraphNode_Root* Root=nullptr;for(UEdGraphNode* N:Graph->Nodes)if(auto* R=Cast<UAnimGraphNode_Root>(N))Root=R;
    if(!Root){Error=TEXT("Animation output was not created.");return nullptr;}
    auto Add=[&](UClass* Class,int32 X)->UAnimGraphNode_OdysseyDNA*
    {
        auto* Node=NewObject<UAnimGraphNode_OdysseyDNA>(Graph,Class,NAME_None,RF_Transactional);Graph->AddNode(Node,false,false);Node->CreateNewGuid();Node->PostPlacedNewNode();Node->AllocateDefaultPins();Node->NodePosX=X;Node->NodePosY=0;return Node;
    };
    auto* Source=Add(UAnimGraphNode_OdysseyDNASource::StaticClass(),-750);
    auto* Strength=Add(UAnimGraphNode_OdysseyDNAStrength::StaticClass(),-500);
    Strength->Node.StrengthParameter=TEXT("ExpressionStrength");
    auto* Output=Add(UAnimGraphNode_OdysseyDNAOutput::StaticClass(),-250);Root->NodePosX=100;
    auto Connect=[&](UEdGraphNode* From,UEdGraphNode* To,FName Input)
    {UEdGraphPin* Out=nullptr;for(auto* P:From->Pins)if(P->Direction==EGPD_Output){Out=P;break;}return Out&&Graph->GetSchema()->TryCreateConnection(Out,To->FindPin(Input));};
    if(!Connect(Source,Strength,TEXT("Base"))||!Connect(Strength,Output,TEXT("Base"))||!Connect(Output,Root,TEXT("Result"))){Error=TEXT("Could not connect default animation graph.");return nullptr;}
    FBlueprintEditorUtils::MarkBlueprintAsStructurallyModified(BP);FKismetEditorUtilities::CompileBlueprint(BP);
    if(BP->Status==BS_Error){Error=TEXT("Default graph compilation failed.");return nullptr;}
    BP->LastEditedDocuments.Add(FEditedDocumentInfo(Graph,FVector2D(-850,-100),.5f));
    if(Save)
    {
        auto* Package=BP->GetOutermost();const FString File=FPackageName::LongPackageNameToFilename(PackageName,FPackageName::GetAssetPackageExtension());IFileManager::Get().MakeDirectory(*FPaths::GetPath(File),true);
        BP->SetFlags(RF_Public|RF_Standalone);FSavePackageArgs Args;Args.TopLevelFlags=RF_Public|RF_Standalone;
        if(!UPackage::SavePackage(Package,BP,*File,Args)){Error=TEXT("Could not save Animation Blueprint.");return nullptr;}
        FAssetRegistryModule::AssetCreated(BP);Package->SetDirtyFlag(false);
    }
    Error=TEXT("Created ")+BP->GetPathName();return BP;
}
bool FOdysseyDNAAnimationGraph::BakeRecording(USkeletalMesh* Mesh,const FString& Character,const FOdysseyFacePoseLibrary& Recording,const FOdysseyFacePoseLibrary& Layers,const FString& AssetName)
{
    if(!Enabled||!Blueprint.IsValid()||!Mesh||Recording.Duration<1.0/60.0||Recording.Duration>300){Status=TEXT("Enable a graph and select a recorded animation between one frame and five minutes.");return false;}
    for(UEdGraph* G:Blueprint->FunctionGraphs)for(UEdGraphNode* N:G->Nodes)if(auto* Node=Cast<UAnimGraphNode_OdysseyDNA>(N);Node&&Node->Node.Operation==EOdysseyDNAOperation::ScreenplayDirection){Status=TEXT("Structured screenplay cues arrive with LipSync. Record their evaluated output during playback.");return false;}
    for(UEdGraph* G:Blueprint->FunctionGraphs)for(UEdGraphNode* N:G->Nodes)if(auto* Source=Cast<UAnimGraphNode_OdysseyDNA>(N);Source&&(Source->Node.Operation==EOdysseyDNAOperation::Source||Source->Node.Operation==EOdysseyDNAOperation::Profile))
        if(Source->Node.Source==EOdysseyDNASource::LipSync||Source->Node.Source==EOdysseyDNASource::Speech||Source->Node.Source==EOdysseyDNASource::Directions||Source->Node.Source==EOdysseyDNASource::Camera)
        {Status=TEXT("This graph uses live inputs. Use Record animation while playing them; offline baking requires Current Performance, Recorded Animation, or Poses and Loops sources.");return false;}
    FOdysseyFaceRecorder Recorder;Recorder.FramesPerSecond=30;if(!Recorder.Start(Mesh->GetSkeleton(),Mesh->GetPathName())){Status=Recorder.Status;return false;}
    const auto& Ref=Mesh->GetRefSkeleton();
    auto Pack=[&](const TMap<FName,float>& Curves,const TMap<FName,FOdysseyHeadMotionDelta>& Bones)
    {FOdysseyDNAPerformance P;P.Curves=Curves;for(const auto& Pair:Bones){int32 I=Ref.FindBoneIndex(Pair.Key);if(I!=INDEX_NONE){const auto& R=Ref.GetRefBonePose()[I];P.BoneDeltas.Add(Pair.Key,FTransform(Pair.Value.Rotation,R.GetRotation().RotateVector(Pair.Value.Translation)*R.GetTranslation().Length()));}}return P;};
    auto Clip=Recording;auto Overlay=Layers;Clip.Playing=false;Overlay.Playing=false;Overlay.BlinkStartWall=0;
    const int32 Last=FMath::CeilToInt(Recording.Duration*30);
    for(int32 I=0;I<=Last;++I)
    {
        const double Time=Recording.Duration*double(I)/Last;
        Clip.Seek(Time,Time,Time);Overlay.Seek(Overlay.Loop&&Overlay.Duration>0?FMath::Fmod(Time,Overlay.Duration):Time,Time,Time);
        TMap<FName,float> Base,LayerValues;Clip.Blend(Base,Time,Time);Overlay.Blend(LayerValues,Time,Time);
        auto Combined=Base;auto Head=Overlay.BlendPreview(Combined,&Clip,Time,Time);
        FOdysseyDNAInputs Inputs;Inputs.Seconds=Time;Inputs.Character=Character;
        Inputs.Sources.Add(EOdysseyDNASource::CurrentPerformance,Pack(Combined,Head));Inputs.Sources.Add(EOdysseyDNASource::RecordedAnimation,Pack(Base,Clip.EvaluateHead()));Inputs.Sources.Add(EOdysseyDNASource::PosesAndLoops,Pack(LayerValues,Overlay.EvaluateHead()));
        FOdysseyDNAPerformance Result;if(!Evaluate(Mesh,Inputs,Result))return false;
        TMap<FName,FTransform> Bones;for(const auto& Pair:Result.BoneDeltas){int32 Index=Ref.FindBoneIndex(Pair.Key);if(Index==INDEX_NONE)continue;auto Value=Ref.GetRefBonePose()[Index];Value.SetRotation((Value.GetRotation()*Pair.Value.GetRotation()).GetNormalized());Value.AddToTranslation(Pair.Value.GetTranslation());Bones.Add(Pair.Key,Value);}
        Recorder.Append(Time,Mesh->GetPathName(),Result.Curves,Bones);if(!Recorder.Recording){Status=Recorder.Status;return false;}
    }
    Recorder.Stop();auto* Asset=Recorder.Save(AssetName);Status=Recorder.Status;if(Asset)LastBakedPath=Asset->GetPathName();return Asset!=nullptr;
}
TSharedRef<SWidget> FOdysseyDNAAnimationGraph::Controls(TFunction<USkeletalMesh*()> Mesh,FSimpleDelegate Changed)
{
    return SNew(SVerticalBox)
        +SVerticalBox::Slot().AutoHeight().Padding(2)[SNew(SCheckBox).IsChecked_Lambda([this]{return Enabled?ECheckBoxState::Checked:ECheckBoxState::Unchecked;}).OnCheckStateChanged_Lambda([this,Changed](ECheckBoxState V){Enabled=V==ECheckBoxState::Checked;Changed.ExecuteIfBound();})[SNew(STextBlock).Text(FText::FromString(TEXT("Enable animation graph")))]]
        +SVerticalBox::Slot().AutoHeight().Padding(2)[SNew(SObjectPropertyEntryBox).AllowedClass(UAnimBlueprint::StaticClass()).ObjectPath_Lambda([this]{return Path;}).OnObjectChanged_Lambda([this,Changed](const FAssetData& A){if(Select(A.IsValid()?A.GetObjectPathString():FString()))Changed.ExecuteIfBound();})]
        +SVerticalBox::Slot().AutoHeight().Padding(2)[SNew(SEditableTextBox).Text_Lambda([this]{return FText::FromString(Name);}).HintText(FText::FromString(TEXT("New animation graph name"))).OnTextChanged_Lambda([this](const FText& T){Name=T.ToString();})]
        +SVerticalBox::Slot().AutoHeight().Padding(2)[SNew(SHorizontalBox)
            +SHorizontalBox::Slot().FillWidth(1).Padding(0,0,2,0)[SNew(SButton).Text(FText::FromString(TEXT("Create graph"))).OnClicked_Lambda([this,Mesh,Changed]{if(auto* BP=Create(Mesh(),Name,Status)){Select(BP->GetPathName());Enabled=true;Changed.ExecuteIfBound();OpenEditor();}return FReply::Handled();})]
            +SHorizontalBox::Slot().FillWidth(1)[SNew(SButton).Text(FText::FromString(TEXT("Open graph"))).IsEnabled_Lambda([this]{return Blueprint.IsValid();}).OnClicked_Lambda([this]{OpenEditor();return FReply::Handled();})]]
        +SVerticalBox::Slot().AutoHeight().Padding(2)[SNew(STextBlock).Text(FText::FromString(TEXT("Scene parameter override")))]
        +SVerticalBox::Slot().AutoHeight().Padding(2)[SNew(SEditableTextBox).Text_Lambda([this]{return FText::FromString(ParameterName);}).OnTextChanged_Lambda([this](const FText& T){ParameterName=T.ToString();})]
        +SVerticalBox::Slot().AutoHeight().Padding(2)[SNew(SSpinBox<float>).MinValue(0).MaxValue(4).Value_Lambda([this]{const float* V=Parameters.Find(FName(*ParameterName.TrimStartAndEnd()));return V?*V:ParameterValue;}).OnValueChanged_Lambda([this,Changed](float V){if(FMath::IsFinite(V)&&!ParameterName.TrimStartAndEnd().IsEmpty()){ParameterValue=V;Parameters.Add(FName(*ParameterName.TrimStartAndEnd()),V);Changed.ExecuteIfBound();}})]
        +SVerticalBox::Slot().AutoHeight().Padding(2)[SNew(SButton).Text(FText::FromString(TEXT("Clear parameter override"))).OnClicked_Lambda([this,Changed]{Parameters.Remove(FName(*ParameterName.TrimStartAndEnd()));Changed.ExecuteIfBound();return FReply::Handled();})]
        +SVerticalBox::Slot().AutoHeight().Padding(2)[SNew(SEditableTextBox).Text_Lambda([this]{return FText::FromString(WatchControl);}).HintText(FText::FromString(TEXT("Curve to inspect"))).OnTextChanged_Lambda([this](const FText& T){WatchControl=T.ToString();})]
        +SVerticalBox::Slot().AutoHeight().Padding(2)[SNew(STextBlock).Text_Lambda([this]{return FText::FromString(FString::Printf(TEXT("%.3f s  |  %.3f  |  %d curves"),LastSeconds,LastOutput.Curves.FindRef(FName(*WatchControl)),LastOutput.Curves.Num()));})]
        +SVerticalBox::Slot().AutoHeight().Padding(2)[SNew(STextBlock).AutoWrapText(true).Text_Lambda([this]{return FText::FromString(Status);})];
}
