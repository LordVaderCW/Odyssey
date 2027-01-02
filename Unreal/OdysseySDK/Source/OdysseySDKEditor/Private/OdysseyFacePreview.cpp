// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "OdysseyFacePreview.h"
#include "OdysseyFaceAppearance.h"
#include "OdysseyDNAAssets.h"
#include "OdysseyDNAProject.h"
#include "OdysseyFacialAnimationImport.h"
#include "DesktopPlatformModule.h"
#include "IDesktopPlatform.h"
#include "FileHelpers.h"
#include "OdysseyDNAAnimationGraph.h"
#include "Animation/AnimBlueprint.h"
#include "OdysseyCinematicCamera.h"
#include "SOdysseyCameraGuides.h"
#include "SOdysseyIncomingCurve.h"
#include "SOdysseyToolboxWorkspace.h"
#include "OdysseyDNAWorkbench.h"
#include "Widgets/Input/SComboButton.h"
#include "OdysseyCameraCapture.h"
#include "OdysseyLiveTimeline.h"
#include "OdysseyWebcamSource.h"
#include "Misc/CommandLine.h"
#include "Misc/Parse.h"
#include "OdysseyVideoPerformance.h"
#include "Animation/AnimSequence.h"
#include "Widgets/Layout/SWrapBox.h"
#include "Widgets/Layout/SUniformWrapPanel.h"
#include "Widgets/Layout/SWidgetSwitcher.h"
#include "Framework/MultiBox/MultiBoxBuilder.h"
#include "PropertyCustomizationHelpers.h"
#include "AssetRegistry/AssetData.h"
#include "Framework/Docking/TabManager.h"
#include "Widgets/SNullWidget.h"
#include "SOdysseyFaceAppearance.h"
#include "SOdysseyFaceDetails.h"
#include "SOdysseyCharacterWardrobe.h"
#include "Components/PoseableMeshComponent.h"
#include "Widgets/Input/SComboBox.h"
#include "Widgets/Layout/SSeparator.h"
#include "OdysseyFaceAnimInstance.h"
#include "OdysseyFaceDriver.h"
#include "OdysseyFaceFrame.h"
#include "OdysseyFaceFeedback.h"
#include "OdysseyLiveFrames.h"
#include "OdysseyFaceRecorder.h"
#include "Widgets/Input/SEditableTextBox.h"
#include "Async/Async.h"
#include "SOdysseySpeechBlend.h"
#include "OdysseyFaceSceneSettings.h"
#include "OdysseyFaceEnvironment.h"
#include "OdysseyLightingPresets.h"
#include "HAL/PlatformMemory.h"
#include "RHI.h"
#include "Components/DirectionalLightComponent.h"
#include "SceneView.h"
#include "Components/SkyLightComponent.h"
#include "OdysseyFaceCamera.h"
#include "OdysseyFaceInspection.h"
#include "OdysseyFacePlaybackPolicy.h"
#include "OdysseyFacePoseLibrary.h"
#include "SOdysseyFacePoseBrowser.h"
#include "SOdysseyFacePoseTransport.h"
#include "OdysseyDNAIcons.h"
#include "Misc/App.h"
#include "SOdysseyFaceInspection.h"
#include "ImageUtils.h"
#include "SEditorViewport.h"
#include "EditorViewportClient.h"
#include "InputKeyEventArgs.h"
#include "PreviewScene.h"
#include "Components/SkeletalMeshComponent.h"
#include "Engine/SkeletalMesh.h"
#include "Rendering/SkeletalMeshRenderData.h"
#include "Rendering/SkeletalMeshLODRenderData.h"
#include "UObject/UObjectIterator.h"
#include "DNAAsset.h"
#include "DNAReader.h"
#include "DNAUtils.h"
#include "Misc/FileHelper.h"
#include "Misc/Paths.h"
#include "HAL/FileManager.h"
#include "Serialization/JsonSerializer.h"
#include "UObject/StrongObjectPtr.h"
#include "Framework/Application/SlateApplication.h"
#include "Rendering/SlateRenderer.h"
#include "Containers/Ticker.h"
#include "Widgets/SWindow.h"
#include "Widgets/Docking/SDockTab.h"
#include "Widgets/Layout/SBorder.h"
#include "Widgets/Layout/SSplitter.h"
#include "Widgets/Text/STextBlock.h"
#include "Widgets/Input/SButton.h"
#include "Widgets/Input/SCheckBox.h"
#include "Widgets/SOverlay.h"
#include "Widgets/Input/SSpinBox.h"
#include "Widgets/Layout/SBox.h"
#include "Widgets/Layout/SScrollBox.h"
#include "Widgets/Layout/SExpandableArea.h"
#include "Widgets/Input/SEditableTextBox.h"

namespace
{
    class SDualFacePreview;
    TWeakPtr<SDualFacePreview> ActiveDNAView;
    /** Evaluates the head once; the inspection component follows this pose. */
    class FFaceScene
    {
    public:
        FPreviewScene Scene{FPreviewScene::ConstructionValues().SetCreatePhysicsScene(false)};
        TStrongObjectPtr<USkeletalMesh> Mesh;
        TSharedPtr<FOdysseyFaceAppearance> Appearance;
        FVector DimensionPivot=FVector::ZeroVector;
        FQuat HeadReferenceRotation=FQuat::Identity;
        bool Rigged=false;
        bool SpeechReady=false;
        TUniquePtr<FOdysseyFaceDriver> Driver;
        USkeletalMeshComponent* Face = nullptr;
        USkeletalMeshComponent* ShadedFace = nullptr;
        FString Status, AssetPath;
        TSet<FName> SupportedControls;
        FOdysseyFaceCamera SpeechCamera;
        explicit FFaceScene(TSharedRef<FOdysseyFaceAppearance> InAppearance) : Appearance(InAppearance), AssetPath(InAppearance->HeadPath)
        {
            if(!Appearance->Head.IsValid() && !Appearance->Load()) { Status=Appearance->Status; return; }
            Mesh.Reset(Appearance->Head.Get()); Rigged=Appearance->HasRig();
            HeadReferenceRotation=FOdysseyHeadMotion::HeadReferenceRotation(Mesh->GetRefSkeleton());
            Face = NewObject<USkeletalMeshComponent>(); Face->SetSkeletalMesh(Mesh.Get());
            Face->SetDisablePostProcessBlueprint(true); // Our native graph evaluates RigLogic once.
            Scene.AddComponent(Face, FTransform::Identity);
            Driver=MakeUnique<FOdysseyFaceDriver>();SpeechReady=Driver->Initialize(Face,Scene,Rigged);SupportedControls=Driver->Supported;
            Face->SetUpdateAnimationInEditor(true); Face->SetForcedLOD(1);
            Face->VisibilityBasedAnimTickOption=EVisibilityBasedAnimTickOption::AlwaysTickPoseAndRefreshBones;
            Apply({});
            Face->RefreshBoneTransforms(); Face->UpdateBounds(); DimensionPivot=Face->Bounds.Origin;
            Appearance->ApplyDimensions(Face,DimensionPivot);
            ShadedFace=NewObject<USkeletalMeshComponent>();ShadedFace->SetSkeletalMesh(Mesh.Get());
            ShadedFace->SetDisablePostProcessBlueprint(true);ShadedFace->bIgnoreLeaderPoseComponentLOD=true;
            ShadedFace->SetLeaderPoseComponent(Face,false,false);Scene.AddComponent(ShadedFace,FTransform::Identity);
            Face->SetVisibility(false,false);Face->SetCastShadow(false);
            Face->RecalcRequiredBones(0);Apply({});
            Appearance->SyncGrooms(Scene,ShadedFace);
            SpeechCamera.Initialize(Face,&Driver->Eyelids); Status=Appearance->Status;
        }
        ~FFaceScene() { Appearance->DetachHair(&Scene);Driver.Reset(); if(ShadedFace){ShadedFace->SetLeaderPoseComponent(nullptr);Scene.RemoveComponent(ShadedFace);} if (Face) Scene.RemoveComponent(Face); }
        void Apply(const TMap<FName,float>& Curves,const TMap<FName,FOdysseyHeadMotionDelta>& Motion={},float Weight=0)
        {
            if (!Face) return;
            auto* Instance=Cast<UOdysseyFaceAnimInstance>(Face->GetAnimInstance());
            if (!Instance) return;
            Instance->Controls=Curves;
            Driver->Update(Curves);
            Instance->HeadMotion=Motion;Instance->HeadMotionWeight=Weight;
            Face->TickAnimation(1.f/60.f,false); Face->RefreshBoneTransforms();
            Face->MarkRenderDynamicDataDirty();SyncShaded();
        }
        void SyncShaded()
        {
            if(!Face||!ShadedFace)return;
            ShadedFace->SetWorldTransform(Face->GetComponentTransform());
            ShadedFace->ActiveMorphTargets=Face->ActiveMorphTargets;ShadedFace->MorphTargetWeights=Face->MorphTargetWeights;
            ShadedFace->UpdateBounds();ShadedFace->UpdateFollowerComponent();ShadedFace->MarkRenderDynamicDataDirty();
        }
    };

    class FFaceViewportClient : public FEditorViewportClient
    {
    public:
        float Background=.02f;
        double FPS=0,SampleStart=0;int32 Draws=0;uint64 TotalDraws=0;
        virtual void Draw(FViewport* InViewport,FCanvas* Canvas) override
        {
            const double Now=FPlatformTime::Seconds();if(SampleStart==0)SampleStart=Now;
            ++TotalDraws;++Draws;if(Now-SampleStart>=.5){FPS=Draws/(Now-SampleStart);Draws=0;SampleStart=Now;}
            FEditorViewportClient::Draw(InViewport,Canvas);
        }
        TWeakPtr<FOdysseyFaceInspection> Inspector;
        FIntPoint Pointer=FIntPoint::ZeroValue;
        bool PointerInside=false;
        double LastPick=0;
        FSimpleDelegate CameraInteraction;
        virtual bool InputKey(const FInputKeyEventArgs& Args) override
        {
            if(Args.Event==IE_Pressed&&(Args.Key==EKeys::LeftMouseButton||Args.Key==EKeys::MiddleMouseButton||Args.Key==EKeys::RightMouseButton||Args.Key==EKeys::MouseScrollUp||Args.Key==EKeys::MouseScrollDown))CameraInteraction.ExecuteIfBound();
            return FEditorViewportClient::InputKey(Args);
        }
        void PickAt(int32 X,int32 Y)
        {
            auto Model=Inspector.Pin();if(!Model||!Viewport)return;
            FSceneViewFamilyContext Family(FSceneViewFamily::ConstructionValues(Viewport,GetScene(),EngineShowFlags).SetRealtimeUpdate(true));
            FSceneView* View=CalcSceneView(&Family);
            const FViewportCursorLocation Cursor(View,this,X,Y);
            Model->Pick(Cursor.GetOrigin(),Cursor.GetDirection());Invalidate();
        }
        virtual void MouseMove(FViewport* InViewport,int32 X,int32 Y) override
        {FEditorViewportClient::MouseMove(InViewport,X,Y);Pointer=FIntPoint(X,Y);PointerInside=true;}
        virtual void MouseLeave(FViewport* InViewport) override
        {PointerInside=false;if(auto Model=Inspector.Pin())Model->SetHover(INDEX_NONE);FEditorViewportClient::MouseLeave(InViewport);}
        virtual void Tick(float DeltaSeconds) override
        {
            FEditorViewportClient::Tick(DeltaSeconds);
            const double Now=FPlatformTime::Seconds();
            if(PointerInside&&Now-LastPick>.05){LastPick=Now;PickAt(Pointer.X,Pointer.Y);}
        }
        FFaceViewportClient(FPreviewScene* Scene,const TSharedRef<SEditorViewport>& Viewport)
            : FEditorViewportClient(nullptr,Scene,Viewport) {}
        virtual FLinearColor GetBackgroundColor() const override
        { return FLinearColor(Background,Background,Background); }
    };

    class SFaceViewport : public SEditorViewport
    {
    public:
        SLATE_BEGIN_ARGS(SFaceViewport) {} SLATE_END_ARGS()
        TSharedPtr<FFaceScene> Model;
        TSharedPtr<FOdysseyFaceInspection> InspectionOwner; // Keep the preview scene alive until its viewport client is destroyed.
        TSharedPtr<FFaceViewportClient> Camera;
        bool Wire = false;
        FString ActiveShot;
        bool CinematicBars=false;
        FPreviewScene* RenderScene=nullptr;
        void Construct(const FArguments&, TSharedRef<FFaceScene> InModel, bool InWire,FPreviewScene* InScene,TSharedPtr<FOdysseyFaceInspection> InInspection)
        { Model=InModel; Wire=InWire;RenderScene=InScene;InspectionOwner=InInspection; SEditorViewport::Construct(SEditorViewport::FArguments()); }
        void SpeechCloseUp()
        {
            ActiveShot.Reset();
            if(Model->SpeechCamera.FaceHeight<=0){ResetCamera(-55);return;}
            const auto Size=Camera->Viewport?Camera->Viewport->GetSizeXY():FIntPoint(1,1);
            const double RawAspect=Size.Y>0?static_cast<double>(Size.X)/Size.Y:1.0;
            const double Aspect=CinematicBars?FMath::Max(2.39,RawAspect):RawAspect;
            const FVector Target=Model->SpeechCamera.Target;
            const FVector Location=Model->SpeechCamera.Location(Camera->ViewFOV,Aspect);
            Camera->SetViewLocation(Location);Camera->SetLookAtLocation(Target);
            Camera->SetViewRotation((Target-Location).Rotation());Invalidate();
        }
        void CinematicCamera(const OdysseyCinematicCamera::FPreset& Preset)
        {
            if(!Model->Face)return;const auto Size=Camera->Viewport?Camera->Viewport->GetSizeXY():FIntPoint(1,1);
            FBox Bounds=Model->Face->Bounds.GetBox();
            if(Model->SpeechCamera.FaceHeight>0)Bounds=Model->SpeechCamera.PortraitBounds;
            auto Framing=Preset;
            ActiveShot=Preset.Name;
            // Use the neutral rig so the orbit point stays still as the character talks.
            const auto& Landmarks=Model->SpeechCamera;
            if(Landmarks.FaceHeight>0&&Preset.Focus!=OdysseyCinematicCamera::EFocus::Portrait)
            {
                const FVector Center=Preset.Focus==OdysseyCinematicCamera::EFocus::Eyes
                    ?Landmarks.EyeCenter:Landmarks.MouthCenter;
                Bounds=Bounds.ShiftBy(Center-Bounds.GetCenter());
                Framing.TargetZ=0;
            }
            const double Aspect=Size.Y>0?double(Size.X)/Size.Y:1;
            const auto Shot=OdysseyCinematicCamera::Solve(Framing,Bounds,CinematicBars?FMath::Max(2.39,Aspect):Aspect);
            Camera->ViewFOV=Camera->FOVAngle=Shot.FOV;Camera->SetViewLocation(Shot.Location);Camera->SetLookAtLocation(Shot.Target);Camera->SetViewRotation(Shot.Rotation);Invalidate();
        }
        void ResetCamera(float Angle=0)
        {
            ActiveShot.Reset();
            FVector Center=Model->Face ? Model->Face->Bounds.Origin : FVector::ZeroVector;
            const float Radius=Model->Face ? Model->Face->Bounds.SphereRadius : 40.f;
            const FVector Location=Center+FVector(0, FMath::Max(60.f,Radius*2.3f), 0).RotateAngleAxis(Angle,FVector::UpVector);
            Camera->SetViewLocation(Location); Camera->SetLookAtLocation(Center);
            Camera->SetViewRotation((Center-Location).Rotation());
            if(Model->Face)Camera->FocusViewportOnBox(Model->Face->Bounds.GetBox(),true);
            Invalidate();
        }
    protected:
        virtual TSharedRef<FEditorViewportClient> MakeEditorViewportClient() override
        {
            Camera=MakeShared<FFaceViewportClient>(RenderScene,SharedThis(this));
            Camera->Inspector=InspectionOwner;
            Camera->ViewFOV=35.f;Camera->FOVAngle=35.f;
            Camera->SetViewMode(Wire ? VMI_Wireframe : VMI_Lit);
            if(!Wire)Camera->SetGameView(true);
            Camera->EngineShowFlags.SetGrid(false); Camera->EngineShowFlags.SetSelectionOutline(false);
            Camera->EngineShowFlags.SetEyeAdaptation(false);
            // Animation inspection needs current-frame detail, independent of a
            // lighting preset's cinematic effects or the project's TSR default.
            Camera->EngineShowFlags.SetMotionBlur(false);
            Camera->EngineShowFlags.SetDepthOfField(false);
            Camera->EngineShowFlags.SetTemporalAA(false); // Unreal falls back to spatial FXAA.
            Camera->SetPreviewScreenPercentage(100);
            Camera->SetPreviewingScreenPercentage(true);
            Camera->OverrideNearClipPlane(.1f);Camera->SetCameraSpeedSetting(1);Camera->bSetListenerPosition=false; Camera->SetRealtime(true); ResetCamera(); return Camera.ToSharedRef();
        }
    };

    class SDualFacePreview : public SCompoundWidget
    {
    public:
        SLATE_BEGIN_ARGS(SDualFacePreview) {}
            SLATE_ARGUMENT(TSharedPtr<SDockTab>,OwnerTab)
            SLATE_ARGUMENT(TSharedPtr<FOdysseyDNAProject>,Project)
            SLATE_ARGUMENT(FString,DocumentPath)
        SLATE_END_ARGS()
        FOdysseyFacePlaybackPolicy PlaybackPolicy;
        uint64 PreviewTicks=0;
        TSharedPtr<FFaceScene> Model;
        TSharedPtr<SFaceViewport> Shaded, Wire;
        TSharedPtr<FOdysseyFaceInspection> Inspector;
        TUniquePtr<FOdysseyCharacterAssembly> CharacterAssembly;
        TSharedPtr<SOdysseyCharacterWardrobe> WardrobeWidget;
        bool ApplyingParts=false,PartsReady=true;
        TSharedPtr<SOdysseyFaceInspection> InspectionControls;
        TSharedPtr<FOdysseyFacePoseLibrary> PoseLibrary;
        TSharedPtr<SOdysseyFacePoseBrowser> PoseBrowser,LoopBrowser;
        TSharedPtr<FOdysseyFacePoseLibrary> AnimationPlayback;
        FString AnimationPath,AnimationStatus,LoopName;
        bool PreviewAnimation=false;
        TSharedPtr<FOdysseyDNAAnimationGraph> AnimationGraph=MakeShared<FOdysseyDNAAnimationGraph>();
        TMap<FName,float> SpeechControls;
        TMap<FName,float> ReturnedControls;
        TSharedPtr<FOdysseyFaceRecorder> Recorder=MakeShared<FOdysseyFaceRecorder>();
        FString RecordingName;
        FString FeedbackStream=FGuid::NewGuid().ToString(EGuidFormats::Digits);
        int64 FeedbackSequence=0;
        uint64 FeedbackBusyTicks=0;
        FOdysseyLiveFrames LiveFrames;
        double LastFeedbackFile=0;
        TFuture<bool> StatusWrite;
        TFuture<bool> FeedbackWrite;
        FOdysseyFaceFrame SpeechFrame;
        TSharedPtr<FOdysseySpeechBlend> SpeechBlend=MakeShared<FOdysseySpeechBlend>();
        FString AppliedHair;
        FString Subtitle;
        bool ShowSubtitles=true;double SubtitleRevision=0;
        bool ReloadQueued=false;
        TWeakPtr<SBox> ContentHost;
        void ApplyPose()
        {
            if(!Model.IsValid()||!Model->Face||!PoseLibrary.IsValid())return;
            auto Controls=SpeechControls;SpeechBlend->Apply(SpeechFrame,Controls);PoseLibrary->Incoming.Apply(Controls);
            PoseLibrary->DefaultBlinks=Model->Appearance->DefaultBlinks;
            auto Head=PoseLibrary->BlendPreview(Controls,PreviewAnimation?AnimationPlayback.Get():nullptr,Position);
            auto IncomingHead=SpeechFrame.Curves;PoseLibrary->Incoming.Apply(IncomingHead);
            const auto AuthoredHead=FOdysseyHeadMotion::FromControls(PreviewAnimation?TMap<FName,float>():IncomingHead,Model->HeadReferenceRotation);auto& Combined=Head.FindOrAdd(TEXT("head"));Combined.Rotation=(Combined.Rotation*AuthoredHead.Rotation).GetNormalized();Combined.Translation+=AuthoredHead.Translation;
            CameraCapture.Apply(Controls);
            CameraCapture.ApplyHead(Head,Model->Mesh->GetRefSkeleton());
            if(AnimationGraph->Enabled)
            {
                const auto OriginalControls=Controls;const auto OriginalHead=Head;
                FOdysseyDNAInputs Inputs;Inputs.Seconds=PreviewAnimation&&AnimationPlayback?AnimationPlayback->PoseTime:SpeechFrame.Active?Position:PoseLibrary->PoseTime;
                Inputs.Character=SpeechFrame.Character;Inputs.HasSeparatedDirections=SpeechFrame.HasLayers;
                const auto& Ref=Model->Mesh->GetRefSkeleton();
                // Graph evaluation has one recording clock. Do not advance temporal filters
                // or idle blinks by wall time when seeking or evaluating the same frame twice.
                auto TimedLayers=*PoseLibrary;TimedLayers.Playing=false;TimedLayers.BlinkStartWall=0;
                // BlendPreview advanced the layer clock once. Freeze that exact
                // sample for graph branches, including independent and paused loops.
                TimedLayers.Seek(PoseLibrary->PoseTime,Inputs.Seconds,Inputs.Seconds);
                Controls=SpeechControls;SpeechBlend->Apply(SpeechFrame,Controls);PoseLibrary->Incoming.Apply(Controls);
                if(PreviewAnimation&&AnimationPlayback){auto TimedClip=*AnimationPlayback;TimedClip.Playing=false;TimedClip.Seek(Inputs.Seconds,Inputs.Seconds,Inputs.Seconds);Head=TimedLayers.BlendPreview(Controls,&TimedClip,Inputs.Seconds,Inputs.Seconds);}
                else {Head=TimedLayers.BlendPreview(Controls,nullptr,Inputs.Seconds,Inputs.Seconds);auto& H=Head.FindOrAdd(TEXT("head"));H.Rotation=(H.Rotation*AuthoredHead.Rotation).GetNormalized();H.Translation+=AuthoredHead.Translation;}
                CameraCapture.Apply(Controls);CameraCapture.ApplyHead(Head,Ref);
                auto Pack=[&](const TMap<FName,float>& Curves,const TMap<FName,FOdysseyHeadMotionDelta>& Bones)
                {
                    FOdysseyDNAPerformance P;P.Curves=Curves;
                    for(const auto& Pair:Bones){int32 I=Ref.FindBoneIndex(Pair.Key);if(I!=INDEX_NONE){const auto& R=Ref.GetRefBonePose()[I];P.BoneDeltas.Add(Pair.Key,FTransform(Pair.Value.Rotation,R.GetRotation().RotateVector(Pair.Value.Translation)*R.GetTranslation().Length()));}}
                    return P;
                };
                auto Raw=[&](const TMap<FName,float>& Curves)
                {TMap<FName,FOdysseyHeadMotionDelta> H;H.Add(TEXT("head"),FOdysseyHeadMotion::FromControls(Curves,Model->HeadReferenceRotation));return Pack(Curves,H);};
                Inputs.DirectionCue=SpeechFrame.DirectionCue;
                if(Inputs.DirectionCue.Valid){Inputs.DirectionCue.From=Raw(SpeechFrame.DirectionCue.From.Curves);Inputs.DirectionCue.Pose=Raw(SpeechFrame.DirectionCue.Pose.Curves);}
                Inputs.Sources.Add(EOdysseyDNASource::CurrentPerformance,Pack(Controls,Head));
                Inputs.Sources.Add(EOdysseyDNASource::LipSync,Raw(SpeechFrame.Curves));
                if(SpeechFrame.HasLayers){Inputs.Sources.Add(EOdysseyDNASource::Speech,Raw(SpeechFrame.Speech));Inputs.Sources.Add(EOdysseyDNASource::Directions,Raw(SpeechFrame.Directions));}
                auto Layers=TimedLayers;
                TMap<FName,float> LayerValues;Layers.Blend(LayerValues,Inputs.Seconds,Inputs.Seconds);
                Inputs.Sources.Add(EOdysseyDNASource::PosesAndLoops,Pack(LayerValues,Layers.EvaluateHead()));
                if(AnimationPlayback){auto Clip=*AnimationPlayback;Clip.Playing=false;Clip.AnchorPoseTime=AnimationPlayback->PoseTime;TMap<FName,float> Values;Clip.Blend(Values,Inputs.Seconds,Inputs.Seconds);Inputs.Sources.Add(EOdysseyDNASource::RecordedAnimation,Pack(Values,Clip.EvaluateHead()));}
                auto Camera=CameraCapture;Camera.Blend=1;TMap<FName,FOdysseyHeadMotionDelta> CameraHead;Camera.ApplyHead(CameraHead,Ref,1);
                Inputs.Sources.Add(EOdysseyDNASource::Camera,Pack(Camera.SelectedValues(),CameraHead));
                FOdysseyDNAPerformance Result;
                if(AnimationGraph->Evaluate(Model->Mesh.Get(),Inputs,Result,&SpeechFrame))
                {
                    Controls=MoveTemp(Result.Curves);Head.Empty();
                    for(const auto& Pair:Result.BoneDeltas){int32 I=Ref.FindBoneIndex(Pair.Key);if(I==INDEX_NONE)continue;const auto& R=Ref.GetRefBonePose()[I];auto& D=Head.Add(Pair.Key);D.Rotation=Pair.Value.GetRotation();D.Translation=R.GetRotation().UnrotateVector(Pair.Value.GetTranslation())/FMath::Max(R.GetTranslation().Length(),SMALL_NUMBER);}
                }
                else {Controls=OriginalControls;Head=OriginalHead;}
            }
            Model->Apply(Controls,Head,1);
            if(ViewLayout!=1)Inspector->Synchronize(Model->Face);
            ReturnedControls=Controls;
            // Publish neutral values too, so ending a pose cannot leave a captured control held.
            for(const FName Name:Model->SupportedControls)if(!ReturnedControls.Contains(Name))ReturnedControls.Add(Name,0.f);
            if(CharacterAssembly)CharacterAssembly->Synchronize(Settings.ShadedLOD,Inspector->Settings.LOD);
            if(Shaded.IsValid())Shaded->Invalidate();if(Wire.IsValid())Wire->Invalidate();
        }
        FString FrameFile, Session, Status, SceneStatus;
        FString ProjectFile,ProjectStatus,ProjectSourceAudio,ProjectSourceCurves;
        bool SaveProject(const FString& File)
        {
            if(ReloadQueued||ApplyingParts||Model->Appearance->Rigging()||Recorder->Recording||CameraRecorder.Recording)
            {ProjectStatus=TEXT("Finish recording or character updates before saving.");return false;}
            FOdysseyDNAProject Project;Project.Name=FPaths::GetBaseFilename(File);
            if(!AnimationGraph->Path.IsEmpty())
            {
                auto* Graph=LoadObject<UAnimBlueprint>(nullptr,*AnimationGraph->Path);
                if(!Graph||!UEditorLoadingAndSavingUtils::SavePackages({Graph->GetOutermost()},true))
                {ProjectStatus=TEXT("Could not save the selected animation graph.");return false;}
            }
            Project.Appearance=Model->Appearance->ToJson();
            // Native sculpt state is a saved Unreal dependency, never an unsaved transient object.
            if(Model->Appearance->IsNativeCharacter())
            {
                auto* Character=OdysseyDNAAssets::SaveCharacter(Project.Name,*Model->Appearance,ProjectStatus);
                if(!Character)return false;CharacterPath=Character->GetPathName();Project.Appearance=Character->Appearance;
            }
            Project.CharacterAsset=CharacterPath;Project.UnrealProject=FPaths::ConvertRelativePathToFull(FPaths::GetProjectFilePath());
            Project.SourceAudio=ProjectSourceAudio;Project.SourceCurves=ProjectSourceCurves;
            Project.Scene=Settings.ToJson();Project.Inspection=Inspector->Settings.ToJson();Project.LightingPreset=SelectedLighting;
            Project.Expression->Capture(*PoseLibrary,*SpeechBlend,Model->Appearance->DefaultBlinks);
            Project.Expression->AnimationGraphPath=AnimationGraph->Path;Project.Expression->AnimationGraphEnabled=AnimationGraph->Enabled;Project.Expression->AnimationGraphParameters=AnimationGraph->Parameters;
            FOdysseyFacePoseLibrary Empty(Model->SupportedControls);
            Project.Recording->Capture(AnimationPlayback?*AnimationPlayback:Empty,*SpeechBlend,false);
            Project.AnimationPath=AnimationPath;Project.PreviewAnimation=PreviewAnimation;Project.ShowSubtitles=ShowSubtitles;
            Project.Position=Position;Project.ExpressionTime=PoseLibrary->PoseTime;Project.RecordingTime=AnimationPlayback?AnimationPlayback->PoseTime:0;
            Project.Workspace->SetNumberField(TEXT("ViewLayout"),ViewLayout);Project.Workspace->SetBoolField(TEXT("LinkCameras"),LinkCameras);
            auto Controls=MakeShared<FJsonObject>();for(const auto& Pair:SpeechControls)Controls->SetNumberField(Pair.Key.ToString(),Pair.Value);
            Project.Workspace->SetObjectField(TEXT("SpeechControls"),Controls);Project.Workspace->SetStringField(TEXT("Subtitle"),Subtitle);
            for(bool Right:{false,true})
            {
                auto Camera=(Right?Wire:Shaded)->Camera;const FString Prefix=Right?TEXT("Inspection"):TEXT("Shaded");
                Project.Workspace->SetStringField(Prefix+TEXT("Location"),Camera->GetViewLocation().ToString());
                Project.Workspace->SetStringField(Prefix+TEXT("Rotation"),Camera->GetViewRotation().ToString());
                Project.Workspace->SetStringField(Prefix+TEXT("Target"),Camera->GetLookAtLocation().ToString());
            }
            if(!Project.Save(File,ProjectStatus))return false;ProjectFile=FPaths::ConvertRelativePathToFull(File);
            if(auto Tab=OwnerTab.Pin())Tab->SetLabel(FText::FromString(Project.Name+TEXT(" — OdysseyDNA")));return true;
        }
        bool OpenProject(const FString& File)
        {
            if(ReloadQueued||ApplyingParts||Recorder->Recording||CameraRecorder.Recording){ProjectStatus=TEXT("Finish recording or character updates before opening a project.");return false;}
            TSharedPtr<FOdysseyDNAProject> Project;if(!FOdysseyDNAProject::Load(File,Project,ProjectStatus))return false;
            auto Graph=MakeShared<FOdysseyDNAAnimationGraph>();
            if(!Graph->Select(Project->Expression->AnimationGraphPath)){ProjectStatus=Graph->Status;return false;}
            auto Look=MakeShared<FOdysseyFaceAppearance>(TEXT(""));
            if(!Look->ApplyJson(Project->Appearance)||!Look->Load()){ProjectStatus=Look->Status;return false;}
            ReloadAppearance(Look,Project,FPaths::ConvertRelativePathToFull(File));return true;
        }
        void ProjectDialog(bool SaveAs)
        {
            auto* Desktop=FDesktopPlatformModule::Get();if(!Desktop)return;TArray<FString> Files;
            const void* Parent=FSlateApplication::Get().FindBestParentWindowHandleForDialogs(AsShared());
            const FString Folder=ProjectFile.IsEmpty()?FPaths::ProjectDir():FPaths::GetPath(ProjectFile);
            const bool Chosen=SaveAs?Desktop->SaveFileDialog(Parent,TEXT("Save OdysseyDNA character project"),Folder,ProjectFile.IsEmpty()?TEXT("Character.odna"):FPaths::GetCleanFilename(ProjectFile),TEXT("OdysseyDNA project (*.odna)|*.odna"),0,Files)
                :Desktop->OpenFileDialog(Parent,TEXT("Open OdysseyDNA character project"),Folder,TEXT(""),TEXT("OdysseyDNA project (*.odna)|*.odna"),0,Files);
            if(Chosen&&Files.Num()){FString File=Files[0];if(SaveAs){if(!File.EndsWith(TEXT(".odna"),ESearchCase::IgnoreCase))File+=TEXT(".odna");SaveProject(File);}else OpenProject(File);}
        }
        double LastSequence=-1, LastFrame=0, LastStatus=0, Position=0;
        bool LinkCameras=false,InitialCameraFit=false;
        FOdysseyFaceSceneSettings Settings;
        FOdysseyFaceEnvironment Environment;
        FString AppliedEnvironment;bool AppliedBackground=false;
        FString ProfileName,ProfilePath,ProfileStatus,CharacterName,CharacterPath,CharacterStatus;
        TSharedPtr<SWidget> ShadedPanel,WirePanel;
        TSharedPtr<SBox> ToolboxHost,ViewsHost;
        TSharedPtr<SOdysseyToolboxWorkspace> Toolboxes;
        TArray<TSharedRef<SWidget>> ToolboxBodies;
        TWeakPtr<SDockTab> OwnerTab;
        bool ToolboxExpanded=true;
        bool HiddenTools[SOdysseyToolboxWorkspace::Viewports]={false,false,true,false,false};
        double ViewAspects[2]={0,0};
        int32 ViewLayout=1; // split, shaded, inspection
        ~SDualFacePreview()
        {
            if(Toolboxes){ToolboxHost->SetContent(SNullWidget::NullWidget);Toolboxes.Reset();}
        }
        void OpenToolbox(int32 Index)
        {
            if(Index<SOdysseyToolboxWorkspace::Viewports)ToolboxExpanded=true;if(Toolboxes)Toolboxes->Open(Index);
        }
        void SetToolboxExpanded(bool Expanded)
        {
            if(!Toolboxes||ToolboxExpanded==Expanded)return;
            ToolboxExpanded=Expanded;
            for(int32 I=0;I<SOdysseyToolboxWorkspace::Viewports;++I)
            {
                if(!Expanded){HiddenTools[I]=Toolboxes->IsOpen(I);Toolboxes->Close(I);}
                else if(HiddenTools[I])Toolboxes->Open(I);
            }
        }
        void AdoptToolboxes(const TSharedRef<SDualFacePreview>& Previous)
        {
            // Keep existing floating windows and docking positions; only replace their controls
            // after the new character has loaded successfully.
            Previous->ToolboxHost->SetContent(SNullWidget::NullWidget);
            Toolboxes=MoveTemp(Previous->Toolboxes);
            if(Toolboxes){Toolboxes->SetBodies(ToolboxBodies);ToolboxHost->SetContent(Toolboxes.ToSharedRef());}
        }
        TSharedRef<SWidget> ToolboxButtons()
        {
            auto Buttons=SNew(SHorizontalBox);
            const FName Icons[]={TEXT("CharacterDesign"),TEXT("LightingCamera"),TEXT("AnimationSuite"),TEXT("ExpressionControl"),TEXT("BlueprintGraph")};
            static_assert(UE_ARRAY_COUNT(Icons)==SOdysseyToolboxWorkspace::Takes);
            for(int32 I=0;I<UE_ARRAY_COUNT(Icons);++I)Buttons->AddSlot().AutoWidth().Padding(0,0,4,0)
                [SNew(SButton).ContentPadding(2).NormalPaddingOverride(FMargin(0)).PressedPaddingOverride(FMargin(0))
                .ButtonColorAndOpacity_Lambda([this,I]{return OdysseyDNAIcons::StateColor(Toolboxes&&Toolboxes->IsOpen(I));})
                .ToolTipText(FText::FromString(FString(TEXT("Open / focus "))+SOdysseyToolboxWorkspace::Label(I)+TEXT(". Drag its tab to float or dock the toolbox.")))
                .OnClicked_Lambda([this,I]{OpenToolbox(I);return FReply::Handled();})[OdysseyDNAIcons::Content(Icons[I])]];
            return Buttons;
        }
        using Workspace=SOdysseyToolboxWorkspace;
        bool ShowStats=true;
        int32 ReturnCount=0;
        bool HasMotionReturn=false;
        double ReturnTime=-1;
        bool Returning() const
        {
            return ReturnTime>=0&&FPlatformTime::Seconds()-ReturnTime<.25;
        }
        void FocusGroup(int32 Index,const FString& Group)
        {
            OpenToolbox(Index);
            if(auto Area=SidebarGroups.Find(Group))
            {
                (*Area)->SetExpanded(true);
                if(auto Scroll=ToolScroll.Find(Index))(*Scroll)->ScrollDescendantIntoView(*Area,true,EDescendantScrollDestination::TopOrLeft);
            }
        }
        TSharedRef<SWidget> Shortcut(const TCHAR* Title,const TCHAR* Hint,int32 Index,FString Group=FString())
        {
            return SNew(SButton).Text(FText::FromString(Title)).ToolTipText(FText::FromString(Hint))
                .HAlign(HAlign_Center).ContentPadding(FMargin(8,4))
                .OnClicked_Lambda([this,Index,Group]{FocusGroup(Index,Group);return FReply::Handled();});
        }
        void ResetWorkspace()
        {
            if(!Toolboxes)return;
            ToolboxExpanded=true;
            SetViewLayout(Toolboxes->IsClassic()?0:1);
            Toolboxes->ResetLayout();
        }
        TSharedRef<SWidget> ProjectMenu()
        {
            FMenuBuilder Menu(true,nullptr);
            auto Item=[&](const TCHAR* Title,const TCHAR* Hint,FExecuteAction Action)
            {
                Menu.AddMenuEntry(FText::FromString(Title),FText::FromString(Hint),FSlateIcon(),FUIAction(Action));
            };
            Menu.BeginSection("Project",FText::FromString(TEXT("Character project")));
            Item(TEXT("Open..."),TEXT("Open an OdysseyDNA project."),FExecuteAction::CreateSP(this,&SDualFacePreview::ProjectDialog,false));
            Item(TEXT("Save"),TEXT("Save the current project."),FExecuteAction::CreateSPLambda(this,[this]{if(ProjectFile.IsEmpty())ProjectDialog(true);else SaveProject(ProjectFile);}));
            Item(TEXT("Save as..."),TEXT("Save a new copy."),FExecuteAction::CreateSP(this,&SDualFacePreview::ProjectDialog,true));
            Menu.EndSection();
            Menu.BeginSection("Panels",FText::FromString(TEXT("Open or focus panel")));
            for(int32 I:{Workspace::Animation,Workspace::Takes,Workspace::GraphManager,Workspace::Tools,Workspace::Character,Workspace::Lighting,Workspace::Expression,Workspace::Viewports})
                Item(Workspace::Label(I),TEXT("Drag the tab to float or dock it."),FExecuteAction::CreateSP(this,&SDualFacePreview::OpenToolbox,I));
            Menu.EndSection();
            Menu.BeginSection("Layout",FText::FromString(TEXT("Workspace")));
            Item(Toolboxes&&Toolboxes->IsClassic()?TEXT("Use performance layout"):TEXT("Use previous layout"),
                TEXT("Switch between two independently saved docking layouts."),
                FExecuteAction::CreateSPLambda(this,[this]{if(Toolboxes){ToolboxExpanded=true;Toolboxes->SwitchLayout();}}));
            Item(TEXT("Reset current layout"),TEXT("Restore this layout's default tabs and view."),FExecuteAction::CreateSP(this,&SDualFacePreview::ResetWorkspace));
            Menu.EndSection();
            return Menu.MakeWidget();
        }
        TSharedRef<SWidget> WorkspaceHeader()
        {
            using namespace OdysseyDNAWorkbench;
            return Panel(SNew(SHorizontalBox)
                +SHorizontalBox::Slot().AutoWidth().VAlign(VAlign_Center).Padding(0,0,12,0)[OdysseyDNAIcons::DnaLogo(44.f)]
                +SHorizontalBox::Slot().AutoWidth().VAlign(VAlign_Center).Padding(0,0,10,0)[SNew(SButton).ContentPadding(2)
                    .ToolTipText_Lambda([this]{return FText::FromString(ToolboxExpanded?TEXT("Hide panels"):TEXT("Restore panels"));})
                    .OnClicked_Lambda([this]{SetToolboxExpanded(!ToolboxExpanded);return FReply::Handled();})
                    [OdysseyDNAIcons::ExpandCollapse(TAttribute<bool>::CreateLambda([this]{return ToolboxExpanded;}))]]
                +SHorizontalBox::Slot().AutoWidth().VAlign(VAlign_Center)[ToolboxButtons()]
                +SHorizontalBox::Slot().AutoWidth().VAlign(VAlign_Center).Padding(0,0,14,0)[SNew(SButton).ContentPadding(2)
                    .NormalPaddingOverride(FMargin(0)).PressedPaddingOverride(FMargin(0))
                    .ToolTipText(FText::FromString(TEXT("Reset the current workspace layout.")))
                    .OnClicked_Lambda([this]{ResetWorkspace();return FReply::Handled();})[OdysseyDNAIcons::Content(TEXT("Split"))]]
                +SHorizontalBox::Slot().AutoWidth().VAlign(VAlign_Center)[SNew(SBox).MaxDesiredWidth(190)[SNew(STextBlock)
                    .Font(FCoreStyle::GetDefaultFontStyle("Bold",11)).OverflowPolicy(ETextOverflowPolicy::Ellipsis)
                    .ToolTipText_Lambda([this]{return FText::FromString(ProjectFile);})
                    .Text_Lambda([this]{return FText::FromString(!ProjectFile.IsEmpty()?FPaths::GetBaseFilename(ProjectFile):
                        !SpeechFrame.Character.IsEmpty()?SpeechFrame.Character:FString(TEXT("Untitled")));})]]
                +SHorizontalBox::Slot().AutoWidth().VAlign(VAlign_Center).Padding(15,0)[SNew(STextBlock)
                    .ColorAndOpacity_Lambda([this]{return FSlateColor(LipSyncStreamingActive()?Accent:Muted);})
                    .Text_Lambda([this]{return FText::FromString(PreviewAnimation?TEXT("Saved take"):LipSyncStreamingActive()?TEXT("LipSync linked"):TEXT("LipSync idle"));})]
                +SHorizontalBox::Slot().AutoWidth().VAlign(VAlign_Center)[SNew(STextBlock)
                    .ToolTipText_Lambda([this]{return FText::FromString(Model->Driver->Status);})
                    .Text_Lambda([this]{return FText::FromString(!Model->SpeechReady?TEXT("Rig unavailable"):Model->Driver->Mapped?TEXT("Mapped joints"):TEXT("Native DNA"));})]
                +SHorizontalBox::Slot().FillWidth(1).Padding(12,0).VAlign(VAlign_Center)[SNew(STextBlock).ColorAndOpacity(Muted)
                    .OverflowPolicy(ETextOverflowPolicy::Ellipsis).ToolTipText_Lambda([this]{return FText::FromString(ProjectStatus);})
                    .Text_Lambda([this]{return FText::FromString(ProjectStatus.StartsWith(TEXT("Loaded "))?FString():ProjectStatus);})]
                +SHorizontalBox::Slot().AutoWidth().VAlign(VAlign_Center).Padding(0,0,8,0)[SNew(SBox).MaxDesiredWidth(160)[SNew(STextBlock)
                    .ColorAndOpacity(Muted).OverflowPolicy(ETextOverflowPolicy::Ellipsis)
                    .ToolTipText_Lambda([this]{return FText::FromString(AnimationGraph->Status);})
                    .Text_Lambda([this]{return FText::FromString(!AnimationGraph->Enabled?FString(TEXT("Graph off")):
                        AnimationGraph->Path.IsEmpty()?FString(TEXT("No graph")):FSoftObjectPath(AnimationGraph->Path).GetAssetName());})]]
                +SHorizontalBox::Slot().AutoWidth()[Shortcut(TEXT("Graph"),TEXT("Manage the animation Blueprint."),Workspace::GraphManager)]
                +SHorizontalBox::Slot().AutoWidth().Padding(6,0,0,0)[SNew(SComboButton).ContentPadding(FMargin(8,3))
                    .OnGetMenuContent(this,&SDualFacePreview::ProjectMenu)
                    .ButtonContent()[SNew(STextBlock).Text(FText::FromString(TEXT("Project & layout")))]] ,FMargin(10,5));
        }
        TSharedRef<SWidget> ViewToolbar()
        {
            using namespace OdysseyDNAWorkbench;
            return Panel(SNew(SHorizontalBox)
                +SHorizontalBox::Slot().FillWidth(1).VAlign(VAlign_Center)[SNew(STextBlock).ColorAndOpacity(Muted)
                    .Font(FCoreStyle::GetDefaultFontStyle("Bold",9)).OverflowPolicy(ETextOverflowPolicy::Ellipsis)
                    .Text_Lambda([this]{
                        const FString View=ViewLayout==0?FString::Printf(TEXT("SHADED   LOD %d     /     INSPECTION   LOD %d"),Settings.ShadedLOD,Inspector->Settings.LOD):
                            ViewLayout==1?FString::Printf(TEXT("SHADED   LOD %d"),Settings.ShadedLOD):FString::Printf(TEXT("INSPECTION   LOD %d"),Inspector->Settings.LOD);
                        return FText::FromString(FString::Printf(TEXT("%s      %d fps target"),*View,Settings.TargetFPS));})]
                +SHorizontalBox::Slot().AutoWidth().VAlign(VAlign_Center).Padding(4,0)[SNew(SButton)
                    .Text(FText::FromString(TEXT("Stats"))).ToolTipText(FText::FromString(TEXT("Show frame rate, memory and GPU details.")))
                    .ButtonColorAndOpacity_Lambda([this]{return OdysseyDNAIcons::StateColor(ShowStats);})
                    .OnClicked_Lambda([this]{ShowStats=!ShowStats;return FReply::Handled();})]
                +SHorizontalBox::Slot().AutoWidth().VAlign(VAlign_Center)[Shortcut(TEXT("Camera"),TEXT("Choose framing and camera guides."),Workspace::Lighting,TEXT("Camera Control"))]
                +SHorizontalBox::Slot().AutoWidth().VAlign(VAlign_Center).Padding(4,0)[Shortcut(TEXT("Inspect"),TEXT("Edit mesh detail, bones and weights."),Workspace::Lighting,TEXT("LOD Manager"))]
                ,FMargin(8,3));
        }
        TSharedRef<SWidget> SourceMenu()
        {
            FMenuBuilder Menu(true,nullptr);
            Menu.AddMenuEntry(FText::FromString(TEXT("LipSync")),FText::FromString(TEXT("Use incoming desktop speech.")),FSlateIcon(),
                FUIAction(FExecuteAction::CreateSP(this,&SDualFacePreview::ResumeLipSyncStream)));
            Menu.AddMenuEntry(FText::FromString(TEXT("Saved take...")),FText::FromString(TEXT("Choose and play an animation sequence.")),FSlateIcon(),
                FUIAction(FExecuteAction::CreateSPLambda(this,[this]{FocusGroup(Workspace::Takes,TEXT("Play animation"));})));
            return Menu.MakeWidget();
        }
        TSharedRef<SWidget> PerformanceControls()
        {
            using namespace OdysseyDNAWorkbench;
            return SNew(SVerticalBox)
                +SVerticalBox::Slot().AutoHeight().Padding(0,0,0,2)[Section(TEXT("PLAYBACK"),SNew(SVerticalBox)
                    +SVerticalBox::Slot().AutoHeight().Padding(0,0,0,4)[Row(TEXT("Source"),SNew(SComboButton)
                        .OnGetMenuContent(this,&SDualFacePreview::SourceMenu)
                        .ButtonContent()[SNew(SBox).WidthOverride(98)[SNew(STextBlock)
                            .Text_Lambda([this]{return FText::FromString(PreviewAnimation?TEXT("Saved take"):TEXT("LipSync"));})]])]
                    +SVerticalBox::Slot().AutoHeight()[PoseBrowser->PlaybackControls(TAttribute<FText>::CreateLambda([this]{
                        return FText::FromString(PreviewAnimation?TEXT("Follow take"):TEXT("Follow LipSync"));}))])]
                +SVerticalBox::Slot().AutoHeight().Padding(0,0,0,2)[Section(TEXT("MOTION"),PoseBrowser->MotionControls(
                    FOnClicked::CreateLambda([this]{FocusGroup(Workspace::Animation,TEXT("Loops"));return FReply::Handled();})))]
                +SVerticalBox::Slot().AutoHeight().Padding(0,0,0,3)[Section(TEXT("RETURN TO LIPSYNC"),SNew(SVerticalBox)
                    +SVerticalBox::Slot().AutoHeight()[Row(TEXT("Face"),SNew(STextBlock)
                        .ColorAndOpacity_Lambda([this]{return FSlateColor(Returning()?Accent:Muted);})
                        .Text_Lambda([this]{return FText::FromString(Returning()?FString::Printf(TEXT("%d controls"),ReturnCount):FString(TEXT("Waiting")));}))]
                    +SVerticalBox::Slot().AutoHeight()[Row(TEXT("Head & neck"),SNew(STextBlock)
                        .ColorAndOpacity_Lambda([this]{return FSlateColor(Returning()&&HasMotionReturn?Accent:Muted);})
                        .Text_Lambda([this]{return FText::FromString(!Returning()?TEXT("Waiting"):HasMotionReturn?TEXT("Sending"):SpeechFrame.ReturnMotion?TEXT("Rig unavailable"):TEXT("Not requested"));}))]
                    +SVerticalBox::Slot().AutoHeight().Padding(0,4,0,0)[SidebarGroup(TEXT("Inspect return"),SNew(STextBlock)
                        .AutoWrapText(true).Text_Lambda([this]{
                            if(!Returning())return FText::FromString(TEXT("Connect LipSync and start a preview to see outgoing data."));
                            return FText::FromString(FString::Printf(TEXT("%s  |  Frame %.0f  |  %.3f s\n%s"),
                                LiveFrames.Active()?TEXT("Shared memory"):TEXT("File"),LastSequence,Position,
                                HasMotionReturn?TEXT("neck_01, neck_02, head"):TEXT("Face only")));}))])];
        }
        void SetViewLayout(int32 Value)
        {
            if(Value<0||Value>2||!ViewsHost||!ShadedPanel||!WirePanel)return;
            if(ViewLayout==1&&Value!=1&&Model.IsValid()&&Model->Face)Inspector->Synchronize(Model->Face);
            ViewLayout=Value;ViewsHost->SetContent(SNullWidget::NullWidget);
            if(Value==0)ViewsHost->SetContent(SNew(SSplitter)+SSplitter::Slot().Value(.5f)[ShadedPanel.ToSharedRef()]+SSplitter::Slot().Value(.5f)[WirePanel.ToSharedRef()]);
            else ViewsHost->SetContent((Value==1?ShadedPanel:WirePanel).ToSharedRef());
            Shaded->Invalidate();Wire->Invalidate();
        }
        TSharedRef<SWidget> ViewButtons()
        {
            return SNew(SBorder).Padding(2).BorderBackgroundColor(FLinearColor(0,0,0,.7f))[SNew(SHorizontalBox)
                +SHorizontalBox::Slot().AutoWidth()[SNew(SButton).ContentPadding(2).NormalPaddingOverride(FMargin(0)).PressedPaddingOverride(FMargin(0)).ButtonColorAndOpacity_Lambda([this]{return OdysseyDNAIcons::StateColor(ViewLayout==0);}).ToolTipText(FText::FromString(TEXT("Show shaded and inspection viewports side by side."))).OnClicked_Lambda([this]{SetViewLayout(0);return FReply::Handled();})[OdysseyDNAIcons::Content(TEXT("Split"))]]
                +SHorizontalBox::Slot().AutoWidth()[SNew(SButton).ContentPadding(2).NormalPaddingOverride(FMargin(0)).PressedPaddingOverride(FMargin(0)).ButtonColorAndOpacity_Lambda([this]{return OdysseyDNAIcons::StateColor(ViewLayout==1);}).ToolTipText(FText::FromString(TEXT("Expand the shaded viewport."))).OnClicked_Lambda([this]{SetViewLayout(1);return FReply::Handled();})[OdysseyDNAIcons::Content(TEXT("Shaded"))]]
                +SHorizontalBox::Slot().AutoWidth()[SNew(SButton).ContentPadding(2).NormalPaddingOverride(FMargin(0)).PressedPaddingOverride(FMargin(0)).ButtonColorAndOpacity_Lambda([this]{return OdysseyDNAIcons::StateColor(ViewLayout==2);}).ToolTipText(FText::FromString(TEXT("Expand the mesh inspection viewport."))).OnClicked_Lambda([this]{SetViewLayout(2);return FReply::Handled();})[OdysseyDNAIcons::Content(TEXT("Mesh"))]]];
        }
        bool ApplyExpressionAsset(const FString& Path)
        {
            auto* Asset=LoadObject<UOdysseyDNAExpressionProfile>(nullptr,*Path);
            if(!Asset){ProfileStatus=TEXT("Select a valid expression profile asset.");return false;}
            auto CandidateGraph=MakeShared<FOdysseyDNAAnimationGraph>();
            if(!CandidateGraph->Select(Asset->AnimationGraphPath)){ProfileStatus=CandidateGraph->Status;return false;}
            if(!Asset->Apply(*PoseLibrary,*SpeechBlend,Position,ProfileStatus))return false;
            AnimationGraph->Select(Asset->AnimationGraphPath);AnimationGraph->Enabled=Asset->AnimationGraphEnabled;
            AnimationGraph->Parameters=Asset->AnimationGraphParameters;
            BlendName.Empty();BlendPath.Empty();BlendStatus.Empty();CurveName.Empty();CurvePath.Empty();CurveStatus.Empty();IncomingName.Empty();IncomingPath.Empty();IncomingStatus.Empty();
            ProfilePath=Path;ProfileName=Asset->ProfileName;Model->Appearance->DefaultBlinks=Asset->DefaultBlinks;ApplyPose();return true;
        }
        void SaveExpressionAsset()
        {
            if(auto* Asset=OdysseyDNAAssets::SaveExpression(ProfileName,*PoseLibrary,*SpeechBlend,Model->Appearance->DefaultBlinks,ProfileStatus,ProfilePath,AnimationGraph->Path,AnimationGraph->Enabled,AnimationGraph->Parameters))ProfilePath=Asset->GetPathName();
        }
        void SaveCharacterAsset()
        {
            if(auto* Asset=OdysseyDNAAssets::SaveCharacter(CharacterName,*Model->Appearance,CharacterStatus))CharacterPath=Asset->GetPathName();
        }
        bool ApplyCharacterAsset(const FString& Path)
        {
            if(ReloadQueued||ApplyingParts)return false;
            auto* Asset=LoadObject<UOdysseyDNACharacter>(nullptr,*Path);
            if(!Asset||Asset->Version!=1){CharacterStatus=TEXT("Select a valid OdysseyDNA character asset.");return false;}
            auto Next=MakeShared<FOdysseyFaceAppearance>(TEXT(""));
            if(!Next->ApplyJson(Asset->Appearance)||!Next->Load()){CharacterStatus=Next->Status.IsEmpty()?TEXT("Invalid character appearance."):Next->Status;return false;}
            CharacterName=Asset->CharacterName;CharacterPath=Path;CharacterStatus=TEXT("Loaded ")+CharacterName;ReloadAppearance(Next);return true;
        }
        TSharedRef<SWidget> CharacterAssetControls()
        {
            return SNew(SVerticalBox)
                +SVerticalBox::Slot().AutoHeight().Padding(3)[SNew(SEditableTextBox).HintText(FText::FromString(TEXT("Character name (required)")))
                    .Text_Lambda([this]{return FText::FromString(CharacterName);}).OnTextChanged_Lambda([this](const FText& Value){CharacterName=Value.ToString();})]
                +SVerticalBox::Slot().AutoHeight().Padding(3)[SNew(SButton).Text(FText::FromString(TEXT("Save custom character asset")))
                    .IsEnabled_Lambda([this]{FString Error;return !ReloadQueued&&!ApplyingParts&&OdysseyDNAAssets::ValidName(CharacterName,Error);})
                    .OnClicked_Lambda([this]{SaveCharacterAsset();return FReply::Handled();})]
                +SVerticalBox::Slot().AutoHeight().Padding(3)[SNew(SObjectPropertyEntryBox).AllowedClass(UOdysseyDNACharacter::StaticClass())
                    .ObjectPath_Lambda([this]{return CharacterPath;}).OnObjectChanged_Lambda([this](const FAssetData& Asset){CharacterPath=Asset.IsValid()?Asset.GetObjectPathString():FString();})]
                +SVerticalBox::Slot().AutoHeight().Padding(3)[SNew(SButton).Text(FText::FromString(TEXT("Load custom character")))
                    .IsEnabled_Lambda([this]{return !ReloadQueued&&!ApplyingParts&&!CharacterPath.IsEmpty();})
                    .OnClicked_Lambda([this]{ApplyCharacterAsset(CharacterPath);return FReply::Handled();})]
                +SVerticalBox::Slot().AutoHeight().Padding(3)[SNew(STextBlock).AutoWrapText(true).Text_Lambda([this]{const FString& Message=CharacterStatus;return FText::FromString(Message.IsEmpty()?(TEXT("Saved in Content / OdysseyDNA / Characters. Expression profiles stay independent.")):Message);})];
        }
        FOdysseyCameraCapture CameraCapture;
        FOdysseyLiveTimeline LiveTimeline;
        FOdysseyLiveMeasurement LiveMeasurement;
        bool SmoothLiveMotion=true;
        bool FollowCapturedHead=true;
        void UpdateNeckMode()
        {
            const FName Name=CameraCapture.Subject;
            CameraCapture.DriveNeck=FollowCapturedHead&&!Name.IsNone()&&
                (Name==DesktopPerformance->Subject||Name==Webcam->Subject||Name==VideoPerformance->Subject);
        }
        int32 LiveResolution=100;
        double LiveResolutionCheck=0;
        void UpdateLiveResolution(bool Active,double Now)
        {
            // Reserve GPU time for the solver only when the shaded preview falls behind.
            // This leaves the camera feed, character LOD, recorded controls and project untouched.
            const bool Adaptive=Active&&SmoothLiveMotion&&ViewLayout!=2&&Settings.TargetFPS==60;
            int32 Percent=LiveResolution;
            if(!Adaptive){Percent=100;LiveResolutionCheck=0;}
            else if(!LiveResolutionCheck)LiveResolutionCheck=Now+1.;
            else if(Now>=LiveResolutionCheck)
            {
                LiveResolutionCheck=Now+1.;
                const double Rate=Shaded->Camera->FPS;
                if(Rate>0&&Rate<58)Percent=FMath::Max(65,Percent-10);
            }
            if(Percent!=LiveResolution)
            {
                LiveResolution=Percent;
                Shaded->Camera->SetPreviewScreenPercentage(Percent);
                if(MeasureLive)UE_LOG(LogTemp,Display,TEXT("Odyssey live shaded resolution %d%%"),Percent);
            }
        }
        const bool MeasureLive=FParse::Param(FCommandLine::Get(),TEXT("OdysseyCaptureTest"));
        TSharedPtr<FOdysseyWebcamSource> Webcam=MakeShared<FOdysseyWebcamSource>();
        TSharedPtr<FOdysseyVideoPerformance> VideoPerformance=MakeShared<FOdysseyVideoPerformance>();
        TSharedPtr<FOdysseyVideoPerformance> DesktopPerformance=MakeShared<FOdysseyVideoPerformance>();
        void WebcamStarted(FName Name){CameraCapture.Subject=Name;UpdateNeckMode();CameraCapture.Enabled=true;RefreshCameraSubjects();CameraCapture.Poll(Model->SupportedControls);ApplyPose();}
        void WebcamStopped(FName Name){if(CameraCapture.Subject==Name){LiveTimeline={};LiveMeasurement.Finish();if(VideoTakeArmed)CameraRecorder.Status=TEXT("Video stopped before usable selected tracking; no new take was recorded.");VideoTakeArmed=false;if(CameraRecorder.Recording)CameraRecorder.Stop();CameraCapture.Enabled=false;CameraCapture.Poll(Model->SupportedControls);ApplyPose();}}
        FOdysseyFaceRecorder CameraRecorder;
        bool VideoTakeArmed=false;
        bool CameraRecordingRotation=false,CameraRecordingPosition=false;
        FString CameraTakeName;
        TArray<TSharedPtr<FName>> CameraSubjects;
        TSharedPtr<SComboBox<TSharedPtr<FName>>> CameraSubjectPicker;
        void RefreshCameraSubjects()
        {
            CameraSubjects.Empty();for(FName Name:FOdysseyCameraCapture::Subjects())CameraSubjects.Add(MakeShared<FName>(Name));
            if(CameraSubjectPicker)CameraSubjectPicker->RefreshOptions();
        }
        TSharedRef<SWidget> CameraCaptureControls()
        {
            RefreshCameraSubjects();auto Box=SNew(SVerticalBox);
            Box->AddSlot().AutoHeight().Padding(3)[SNew(SOdysseyWebcamControls).Source(Webcam).CanConfigure_Lambda([this]{return !CameraRecorder.Recording&&!VideoTakeArmed;})
                .OnStarted([this](FName Name){WebcamStarted(Name);}).OnStopped([this](FName Name){WebcamStopped(Name);})];
            Box->AddSlot().AutoHeight().HAlign(HAlign_Left).Padding(3)[SNew(SButton).ToolTipText(FText::FromString(TEXT("Configure LiveLink"))).OnClicked_Lambda([]{FModuleManager::Get().LoadModule(TEXT("LiveLinkEditor"));FGlobalTabmanager::Get()->TryInvokeTab(FName(TEXT("LiveLink")));return FReply::Handled();})[OdysseyDNAIcons::Content(TEXT("CameraSettings"))]];
            Box->AddSlot().AutoHeight().Padding(3)[SAssignNew(CameraSubjectPicker,SComboBox<TSharedPtr<FName>>).OptionsSource(&CameraSubjects).IsEnabled_Lambda([this]{return !CameraRecorder.Recording&&!VideoTakeArmed;})
                .OnComboBoxOpening_Lambda([this]{RefreshCameraSubjects();})
                .OnGenerateWidget_Lambda([](TSharedPtr<FName> Name){return SNew(STextBlock).Text(FText::FromName(*Name));})
                .OnSelectionChanged_Lambda([this](TSharedPtr<FName> Name,ESelectInfo::Type){if(Name){CameraCapture.Subject=*Name;UpdateNeckMode();CameraCapture.Poll(Model->SupportedControls);ApplyPose();}})
                [SNew(STextBlock).Text_Lambda([this]{return CameraCapture.Subject.IsNone()?FText::FromString(TEXT("Select camera subject")):FText::FromName(CameraCapture.Subject);})]];
            Box->AddSlot().AutoHeight().Padding(3)[SNew(STextBlock).AutoWrapText(true).Text_Lambda([this]{return FText::FromString(CameraCapture.Status);})];
            return Box;
        }
        TSharedRef<SWidget> CameraBlendingControls()
        {
            using namespace OdysseyDNAWorkbench;
            auto Box=SNew(SVerticalBox);
            Box->AddSlot().AutoHeight()[Toggle(TEXT("Use camera performance"),TEXT("Mix the selected capture source into the face."),
                TAttribute<bool>::CreateLambda([this]{return CameraCapture.Enabled;}),
                FOnCheckStateChanged::CreateLambda([this](ECheckBoxState State){
                    CameraCapture.Enabled=State==ECheckBoxState::Checked;
                    if(!CameraCapture.Enabled)
                    {
                        VideoTakeArmed=false;
                        if(CameraRecorder.Recording)CameraRecorder.Stop();
                    }
                    CameraCapture.Poll(Model->SupportedControls);
                    ApplyPose();
                }))];
            Box->AddSlot().AutoHeight()[Toggle(TEXT("Smooth live motion"),TEXT("Blend live poses with a 67 ms buffer. Reduce preview resolution if needed for 60 fps."),
                TAttribute<bool>::CreateLambda([this]{return SmoothLiveMotion;}),
                FOnCheckStateChanged::CreateLambda([this](ECheckBoxState State){SmoothLiveMotion=State==ECheckBoxState::Checked;}))];
            Box->AddSlot().AutoHeight()[Toggle(TEXT("Neck follows head"),TEXT("Move both neck joints with the captured head. Turn off to keep a separate neck animation."),
                TAttribute<bool>::CreateLambda([this]{return FollowCapturedHead;}),
                FOnCheckStateChanged::CreateLambda([this](ECheckBoxState State){
                    if(!CameraRecorder.Recording){FollowCapturedHead=State==ECheckBoxState::Checked;UpdateNeckMode();ApplyPose();}
                }))];
            Box->AddSlot().AutoHeight()[Adjust(TEXT("Camera mix"),TEXT("Scale the camera contribution."),0,1,.05f,
                TAttribute<float>::CreateLambda([this]{return CameraCapture.Blend;}),
                FOnFloatValueChanged::CreateLambda([this](float V){CameraCapture.Blend=V;ApplyPose();}))];
            const auto Regions=FOdysseyCameraCapture::RegionNames();
            for(int32 Index=0;Index<Regions.Num();Index+=2)
            {
                auto Pair=SNew(SHorizontalBox);
                for(int32 I=Index;I<Index+2&&Regions.IsValidIndex(I);++I)
                {
                    const FString Region=Regions[I];
                    Pair->AddSlot().FillWidth(1).Padding(0,2)[SNew(SCheckBox)
                        .IsEnabled_Lambda([this]{return !CameraRecorder.Recording&&!VideoTakeArmed;})
                        .IsChecked_Lambda([this,Region]{return CameraCapture.Regions.Contains(Region)?ECheckBoxState::Checked:ECheckBoxState::Unchecked;})
                        .OnCheckStateChanged_Lambda([this,Region](ECheckBoxState State){
                            if(State==ECheckBoxState::Checked)CameraCapture.Regions.Add(Region);
                            else CameraCapture.Regions.Remove(Region);
                            ApplyPose();
                        })[SNew(STextBlock).AutoWrapText(true).Text(FText::FromString(Region))]];
                }
                Box->AddSlot().AutoHeight()[Pair];
            }
            return Box;
        }
        TSharedRef<SWidget> CameraRecordingControls()
        {
            auto Box=SNew(SVerticalBox);
            Box->AddSlot().AutoHeight().Padding(3)[SNew(SEditableTextBox).HintText(FText::FromString(TEXT("Emotion / expression take name"))).Text_Lambda([this]{return FText::FromString(CameraTakeName);}).OnTextChanged_Lambda([this](const FText& T){CameraTakeName=T.ToString();})];
            auto Actions=SNew(SHorizontalBox);
            Actions->AddSlot().AutoWidth().Padding(2)[SNew(SButton).ToolTipText(FText::FromString(TEXT("Record video scene from in point")))
                .IsEnabled_Lambda([this]{return !CameraRecorder.Recording&&!VideoTakeArmed&&!VideoPerformance->PreviewLoading()&&VideoPerformance->Info.Duration>0&&VideoPerformance->Config.Kind==EOdysseyVideoInput::File&&Model->Mesh!=nullptr&&!CameraCapture.Regions.IsEmpty();})
                .OnClicked_Lambda([this]{const FName Prior=VideoPerformance->Subject;VideoPerformance->Stop();WebcamStopped(Prior);if(VideoPerformance->Start()){WebcamStarted(VideoPerformance->Subject);VideoTakeArmed=true;CameraRecorder.Status=TEXT("Waiting for the first tracked frame in the video scene...");}return FReply::Handled();})[OdysseyDNAIcons::Content(TEXT("RecordScene"))]];
            Actions->AddSlot().AutoWidth().Padding(2)[SNew(SButton).ToolTipText(FText::FromString(TEXT("Record expression loop"))).IsEnabled_Lambda([this]{return !CameraRecorder.Recording&&!VideoTakeArmed&&CameraCapture.Ready&&(!CameraCapture.SelectedValues().IsEmpty()||CameraCapture.HasHeadRotation()||CameraCapture.HasHeadPosition())&&Model->Mesh!=nullptr;})
                .OnClicked_Lambda([this]{CameraRecordingRotation=CameraCapture.HasHeadRotation();CameraRecordingPosition=CameraCapture.HasHeadPosition();CameraRecorder.Start(Model->Mesh->GetSkeleton(),Model->AssetPath);return FReply::Handled();})[OdysseyDNAIcons::Content(TEXT("Record"))]];
            Actions->AddSlot().AutoWidth().Padding(2)[SNew(SButton).ToolTipText(FText::FromString(TEXT("Stop expression recording"))).IsEnabled_Lambda([this]{return CameraRecorder.Recording||VideoTakeArmed;}).OnClicked_Lambda([this]{VideoTakeArmed=false;CameraRecorder.Stop();return FReply::Handled();})[OdysseyDNAIcons::Content(TEXT("Stop"))]];
            Actions->AddSlot().AutoWidth().Padding(2)[SNew(SButton).ToolTipText(FText::FromString(TEXT("Save emotion / expression take"))).IsEnabled_Lambda([this]{return !CameraRecorder.Recording&&!VideoTakeArmed&&CameraRecorder.Samples()>1&&!CameraTakeName.TrimStartAndEnd().IsEmpty();})
                .OnClicked_Lambda([this]{if(auto* Asset=CameraRecorder.Save(CameraTakeName)){AnimationPath=Asset->GetPathName();LoopBrowser->Refresh();}return FReply::Handled();})[OdysseyDNAIcons::Content(TEXT("SaveTake"))]];
            Box->AddSlot().AutoHeight()[Actions];
            Box->AddSlot().AutoHeight().Padding(3)[SNew(STextBlock).AutoWrapText(true).Text_Lambda([this]{return FText::FromString(CameraRecorder.Recording?FString::Printf(TEXT("Recording %.1f s"),CameraRecorder.Duration()):CameraRecorder.Status);})];
            return Box;
        }
        TMap<FString,bool> GroupExpanded;
        TSharedRef<SWidget> BlueprintGraphControls()
        {
            return SNew(SVerticalBox)
                +SVerticalBox::Slot().AutoHeight()[AnimationGraph->Controls([this]{return Model->Mesh.Get();},FSimpleDelegate::CreateSP(this,&SDualFacePreview::ApplyPose))]
                +SVerticalBox::Slot().AutoHeight().Padding(2)[SNew(SButton).Text(FText::FromString(TEXT("Bake selected recording (30 fps)"))).IsEnabled_Lambda([this]{return AnimationGraph->Enabled&&AnimationPlayback.IsValid();}).OnClicked_Lambda([this]{if(AnimationPlayback)AnimationGraph->BakeRecording(Model->Mesh.Get(),SpeechFrame.Character,*AnimationPlayback,*PoseLibrary,AnimationGraph->Name+TEXT("_Baked"));return FReply::Handled();})];
        }
        TSharedRef<SWidget> CombinedRecordingControls()
        {
            return SNew(SVerticalBox)
                +SVerticalBox::Slot().AutoHeight().Padding(3)[SNew(SEditableTextBox).HintText(FText::FromString(TEXT("Animation name"))).Text_Lambda([this]{return FText::FromString(RecordingName);}).OnTextChanged_Lambda([this](const FText& Text){RecordingName=Text.ToString();})]
                +SVerticalBox::Slot().AutoHeight().Padding(3)[SNew(SHorizontalBox)
                    +SHorizontalBox::Slot().AutoWidth()[SNew(SButton).ToolTipText(FText::FromString(TEXT("Record Animation"))).IsEnabled_Lambda([this]{return !Recorder->Recording&&Model->Face!=nullptr;}).OnClicked_Lambda([this]{Recorder->Start(Model->Mesh->GetSkeleton(),Model->AssetPath);return FReply::Handled();})[OdysseyDNAIcons::Content(TEXT("Record"))]]
                    +SHorizontalBox::Slot().AutoWidth().Padding(3,0)[SNew(SButton).ToolTipText(FText::FromString(TEXT("Stop Recording"))).IsEnabled_Lambda([this]{return Recorder->Recording;}).OnClicked_Lambda([this]{Recorder->Stop();return FReply::Handled();})[OdysseyDNAIcons::Content(TEXT("Stop"))]]
                    +SHorizontalBox::Slot().AutoWidth()[SNew(SButton).ToolTipText(FText::FromString(TEXT("Save Animation Sequence"))).IsEnabled_Lambda([this]{return !Recorder->Recording&&Recorder->Samples()>1&&!RecordingName.TrimStartAndEnd().IsEmpty();}).OnClicked_Lambda([this]{if(auto* Asset=Recorder->Save(RecordingName)){AnimationPath=Asset->GetPathName();LoopBrowser->Refresh();}return FReply::Handled();})[OdysseyDNAIcons::Content(TEXT("SaveTake"))]]]
                +SVerticalBox::Slot().AutoHeight().Padding(3)[SNew(STextBlock).AutoWrapText(true).Text_Lambda([this]{return FText::FromString(Recorder->Recording?FString::Printf(TEXT("Recording %.1f s"),Recorder->Duration()):Recorder->Status);})];
        }
        TSharedRef<SWidget> RecordingControls(){return SNew(SVerticalBox)
            +SVerticalBox::Slot().AutoHeight()[SidebarGroup(TEXT("Combined Animation"),CombinedRecordingControls(),true)]
            +SVerticalBox::Slot().AutoHeight()[SidebarGroup(TEXT("Motion Capture Takes"),CameraRecordingControls())];}
        FString IncomingName,IncomingPath,IncomingStatus;
        TArray<TSharedPtr<FString>> TuningRegions;
        int32 TuningIndex=0;
        TSharedRef<SWidget> IncomingControls()
        {
            using namespace OdysseyDNAWorkbench;
            auto Box=SNew(SVerticalBox);
            Box->AddSlot().AutoHeight().Padding(0,0,0,5)[ProfileRows(UOdysseyDNAIncomingProfile::StaticClass(),
                IncomingName,IncomingPath,IncomingStatus,TEXT("Tuning profile name"),
                FOnClicked::CreateLambda([this]{
                    if(auto* Asset=OdysseyDNAAssets::SaveIncoming(IncomingName,*PoseLibrary,IncomingStatus,IncomingPath))
                        IncomingPath=Asset->GetPathName();
                    return FReply::Handled();
                }),
                FOnClicked::CreateLambda([this]{
                    if(auto* Asset=LoadObject<UOdysseyDNAIncomingProfile>(nullptr,*IncomingPath))
                    {
                        if(Asset->Apply(*PoseLibrary,IncomingStatus)){IncomingName=Asset->ProfileName;ApplyPose();}
                    }
                    else IncomingStatus=TEXT("Tuning profile could not be loaded.");
                    return FReply::Handled();
                }))];
            Box->AddSlot().AutoHeight()[Toggle(TEXT("Enable tuning"),TEXT("Adjust incoming motion without changing LipSync keys. Linked sides stay matched."),
                TAttribute<bool>::CreateLambda([this]{return PoseLibrary->Incoming.Enabled;}),
                FOnCheckStateChanged::CreateLambda([this](ECheckBoxState V){PoseLibrary->Incoming.Enabled=V==ECheckBoxState::Checked;ApplyPose();}))];
            Box->AddSlot().AutoHeight()[Adjust(TEXT("Tuning blend"),TEXT("Mix the tuned motion with the original."),0,1,.05f,
                TAttribute<float>::CreateLambda([this]{return PoseLibrary->Incoming.Blend;}),
                FOnFloatValueChanged::CreateLambda([this](float V){PoseLibrary->Incoming.Blend=V;ApplyPose();}))];

            // Keep each curve's settings and editor while only painting the selected region.
            auto Graphs=SNew(SWidgetSwitcher).WidgetIndex_Lambda([this]{return TuningIndex;});
            for(const auto& Region:FOdysseyIncomingTuning::Names())
            {
                TuningRegions.Add(MakeShared<FString>(Region));
                Graphs->AddSlot()[SNew(SOdysseyIncomingCurve,&PoseLibrary->Incoming,Region,FSimpleDelegate::CreateSP(this,&SDualFacePreview::ApplyPose))];
            }
            Box->AddSlot().AutoHeight().Padding(0,6,0,3)[Field(TEXT("Region"),
                SNew(SComboBox<TSharedPtr<FString>>).OptionsSource(&TuningRegions).InitiallySelectedItem(TuningRegions[TuningIndex])
                    .OnGenerateWidget_Lambda([](TSharedPtr<FString> Item){return SNew(STextBlock).Text(FText::FromString(*Item));})
                    .OnSelectionChanged_Lambda([this](TSharedPtr<FString> Item,ESelectInfo::Type){
                        const int32 Index=TuningRegions.IndexOfByKey(Item);
                        if(Index!=INDEX_NONE)TuningIndex=Index;
                    })
                    [SNew(STextBlock).Text_Lambda([this]{return FText::FromString(*TuningRegions[TuningIndex]);})])];
            for(bool Response:{false,true})
            {
                Box->AddSlot().AutoHeight()[Adjust(Response?TEXT("Response"):TEXT("Strength"),
                    Response?TEXT("Shape how this region reacts to small inputs."):TEXT("Scale movement in this region."),
                    Response?.25f:0.f,Response?4.f:2.f,.05f,
                    TAttribute<float>::CreateLambda([this,Response]{
                        const auto& R=PoseLibrary->Incoming.Regions.FindChecked(*TuningRegions[TuningIndex]);
                        return Response?R.Response:R.Strength;
                    }),
                    FOnFloatValueChanged::CreateLambda([this,Response](float V){
                        auto& R=PoseLibrary->Incoming.Regions.FindChecked(*TuningRegions[TuningIndex]);
                        (Response?R.Response:R.Strength)=V;
                        ApplyPose();
                    }))];
            }
            Box->AddSlot().AutoHeight()[Graphs];
            Box->AddSlot().AutoHeight().Padding(0,4)[SNew(SButton).HAlign(HAlign_Center).Text(FText::FromString(TEXT("Reset all tuning")))
                .ToolTipText(FText::FromString(TEXT("Restore defaults for every region.")))
                .OnClicked_Lambda([this]{PoseLibrary->Incoming=FOdysseyIncomingTuning();IncomingName.Empty();IncomingPath.Empty();IncomingStatus.Empty();ApplyPose();return FReply::Handled();})];
            return Box;
        }
        void SaveLoop()
        {
            if(PoseLibrary->Duration<=0||PoseLibrary->Duration>300){AnimationStatus=TEXT("Select a loop no longer than five minutes before saving.");return;}
            auto Sample=*PoseLibrary;Sample.PoseCurves.Empty();Sample.PoseName.Empty();Sample.DefaultBlinks=false;Sample.ProtectSpeech=false;Sample.FollowSpeech=false;Sample.Playing=false;Sample.Loop=false;
            FOdysseyFaceRecorder Take;if(!Take.Start(Model->Mesh->GetSkeleton(),Model->AssetPath)){AnimationStatus=Take.Status;return;}
            const int32 Frames=FMath::CeilToInt(Sample.Duration*30);
            const auto& Ref=Model->Mesh->GetRefSkeleton();
            for(int32 I=0;I<=Frames;++I)
            {
                const double Time=I/30.;Sample.Seek(Time,0);TMap<FName,float> Values;for(FName Name:Model->SupportedControls)Values.Add(Name,0);
                Sample.Blend(Values,0);const auto Motion=Sample.EvaluateHead();TMap<FName,FTransform> Bones;
                for(int32 Bone=0;Bone<Ref.GetNum();++Bone)if(FOdysseyHeadMotion::IsHeadBone(Ref.GetBoneName(Bone)))
                {const auto& Base=Ref.GetRefBonePose()[Bone];const auto* Delta=Motion.Find(Ref.GetBoneName(Bone));Bones.Add(Ref.GetBoneName(Bone),Delta?FOdysseyHeadMotion::Apply(Base,Base,*Delta,Sample.HeadWeight):Base);}
                Take.Append(Time,Model->AssetPath,Values,Bones);
            }
            if(Take.Samples()!=Frames+1){AnimationStatus=TEXT("Loop exceeds the recording key limit; shorten it before saving.");return;}
            Take.Stop();if(auto* Asset=Take.Save(LoopName)){AnimationPath=Asset->GetPathName();LoopBrowser->Refresh();}AnimationStatus=Take.Status;
        }
        TSharedRef<SWidget> LoopSaveControls()
        {
            return SNew(SVerticalBox)
                +SVerticalBox::Slot().AutoHeight().Padding(2)[SNew(SEditableTextBox).HintText(FText::FromString(TEXT("Custom loop name"))).OnTextChanged_Lambda([this](const FText& T){LoopName=T.ToString();})]
                +SVerticalBox::Slot().AutoHeight().Padding(2)[SNew(SButton).Text(FText::FromString(TEXT("Save current as custom loop"))).IsEnabled_Lambda([this]{return PoseLibrary->Duration>0&&PoseLibrary->Duration<=300&&!LoopName.TrimStartAndEnd().IsEmpty();}).OnClicked_Lambda([this]{SaveLoop();return FReply::Handled();})];
        }
        bool LoadAnimation()
        {
            auto Next=MakeShared<FOdysseyFacePoseLibrary>(Model->SupportedControls);
            FOdysseyFacePoseEntry Entry;Entry.Path=AnimationPath;Entry.Label=FSoftObjectPath(AnimationPath).GetAssetName();Entry.Kind=TEXT("AnimSequence");
            Next->DefaultBlinks=false;Next->ProtectSpeech=false;Next->AutoHeadMotion=false;Next->Loop=false;
            if(!Next->Select(Entry,Position)){AnimationStatus=Next->Status;return false;}
            // Recorded head/neck tracks live in the same asset as its facial curves.
            Next->HeadMotion.Load(AnimationPath,Entry.Label);Next->UpdateDuration();
            AnimationPlayback=Next;PreviewAnimation=true;AnimationStatus=TEXT("Playing ")+Entry.Label;ApplyPose();return true;
        }
        TSharedRef<SWidget> AnimationControls()
        {
            return SNew(SVerticalBox)
                +SVerticalBox::Slot().AutoHeight().Padding(2)[SNew(SObjectPropertyEntryBox).AllowedClass(UAnimSequence::StaticClass()).ObjectPath_Lambda([this]{return AnimationPath;}).OnObjectChanged_Lambda([this](const FAssetData& A){AnimationPath=A.IsValid()?A.GetObjectPathString():FString();})]
                +SVerticalBox::Slot().AutoHeight().Padding(2)[SNew(SHorizontalBox)
                    +SHorizontalBox::Slot().Padding(2)[SNew(SButton).Text(FText::FromString(TEXT("Play"))).IsEnabled_Lambda([this]{return !AnimationPath.IsEmpty();}).OnClicked_Lambda([this]{LoadAnimation();return FReply::Handled();})]
                    +SHorizontalBox::Slot().Padding(2)[SNew(SButton).Text_Lambda([this]{return FText::FromString(AnimationPlayback&&AnimationPlayback->Playing?TEXT("Pause"):TEXT("Resume"));}).IsEnabled_Lambda([this]{return PreviewAnimation&&AnimationPlayback.IsValid();}).OnClicked_Lambda([this]{AnimationPlayback->SetPlaying(!AnimationPlayback->Playing,Position);return FReply::Handled();})]
                    +SHorizontalBox::Slot().Padding(2)[SNew(SButton).Text(FText::FromString(TEXT("Stop"))).OnClicked_Lambda([this]{PreviewAnimation=false;AnimationPlayback.Reset();AnimationStatus=TEXT("Desktop preview restored.");ApplyPose();return FReply::Handled();})]]
                +SVerticalBox::Slot().AutoHeight().Padding(2)[SNew(SSpinBox<double>).MinValue(0).MaxValue_Lambda([this]{return AnimationPlayback?AnimationPlayback->Duration:0.;}).Value_Lambda([this]{return AnimationPlayback?AnimationPlayback->PoseTime:0.;}).IsEnabled_Lambda([this]{return PreviewAnimation&&AnimationPlayback.IsValid();}).OnValueChanged_Lambda([this](double V){if(AnimationPlayback){AnimationPlayback->Seek(V,Position);ApplyPose();}})]
                +SVerticalBox::Slot().AutoHeight().Padding(2)[SNew(STextBlock).AutoWrapText(true).Text_Lambda([this]{return FText::FromString(AnimationStatus.IsEmpty()?TEXT("Choose a sequence and press Play. Stop returns to LipSync."):AnimationStatus);})];
        }
        FString BlendName,BlendPath,BlendStatus,CurveName,CurvePath,CurveStatus;
        TSharedRef<SWidget> ProfileRows(UClass* Type,FString& Name,FString& Path,FString& Message,
            const TCHAR* Hint,FOnClicked Save,FOnClicked Apply,bool FullProfile=false)
        {
            using namespace OdysseyDNAWorkbench;
            return SNew(SVerticalBox)
                +SVerticalBox::Slot().AutoHeight()[ActionRow(
                    SNew(SObjectPropertyEntryBox).AllowedClass(Type)
                        .ObjectPath_Lambda([&Path]{return Path;})
                        .OnObjectChanged_Lambda([&Path](const FAssetData& Asset){Path=Asset.IsValid()?Asset.GetObjectPathString():FString();}),
                    SNew(SButton).HAlign(HAlign_Center).Text(FText::FromString(TEXT("Apply"))).OnClicked(Apply)
                        .ToolTipText(FText::FromString(TEXT("Load the selected profile into this preview.")))
                        .IsEnabled_Lambda([this,&Path,FullProfile]{return !Path.IsEmpty()&&(!FullProfile||(!ReloadQueued&&!ApplyingParts));}))]
                +SVerticalBox::Slot().AutoHeight().Padding(0,4,0,0)[ActionRow(
                    SNew(SEditableTextBox).HintText(FText::FromString(Hint))
                        .Text_Lambda([&Name]{return FText::FromString(Name);})
                        .OnTextChanged_Lambda([&Name](const FText& Value){Name=Value.ToString();}),
                    SNew(SButton).HAlign(HAlign_Center).Text(FText::FromString(TEXT("Save"))).OnClicked(Save)
                        .ToolTipText_Lambda([&Name]{
                            FString Error;
                            return FText::FromString(OdysseyDNAAssets::ValidName(Name,Error)?FString(TEXT("Save or update this named profile.")):Error);
                        })
                        .IsEnabled_Lambda([this,&Name,FullProfile]{
                            FString Error;
                            return (!FullProfile||(!ReloadQueued&&!ApplyingParts))&&OdysseyDNAAssets::ValidName(Name,Error);
                        }))]
                +SVerticalBox::Slot().AutoHeight()[SNew(STextBlock).AutoWrapText(true).ColorAndOpacity(Muted)
                    .Visibility_Lambda([&Message]{return Message.IsEmpty()?EVisibility::Collapsed:EVisibility::Visible;})
                    .Text_Lambda([&Message]{return FText::FromString(Message);})];
        }
        TSharedRef<SWidget> ExpressionProfile()
        {
            return SNew(SVerticalBox)
                +SVerticalBox::Slot().AutoHeight()[ProfileRows(UOdysseyDNAExpressionProfile::StaticClass(),ProfileName,ProfilePath,ProfileStatus,
                    TEXT("Expression profile name"),FOnClicked::CreateLambda([this]{SaveExpressionAsset();return FReply::Handled();}),
                    FOnClicked::CreateLambda([this]{ApplyExpressionAsset(ProfilePath);return FReply::Handled();}),true)]
                +SVerticalBox::Slot().AutoHeight().Padding(0,5,0,0)[SNew(STextBlock).ColorAndOpacity(OdysseyDNAWorkbench::Muted)
                    .AutoWrapText(true).Text(FText::FromString(TEXT("Apply the full profile before overriding blends, curves or tuning.")))];
        }
        TSharedRef<SWidget> SettingsProfileControls(bool Curves)
        {
            return ProfileRows(Curves?UOdysseyDNACurveProfile::StaticClass():UOdysseyDNABlendProfile::StaticClass(),
                Curves?CurveName:BlendName,Curves?CurvePath:BlendPath,Curves?CurveStatus:BlendStatus,
                Curves?TEXT("Curve profile name"):TEXT("Blend profile name"),
                FOnClicked::CreateLambda([this,Curves]{
                    if(Curves)
                    {
                        if(auto* Asset=OdysseyDNAAssets::SaveCurves(CurveName,*PoseLibrary,*SpeechBlend,CurveStatus,CurvePath))
                            CurvePath=Asset->GetPathName();
                    }
                    else if(auto* Asset=OdysseyDNAAssets::SaveBlend(BlendName,*PoseLibrary,*SpeechBlend,BlendStatus,BlendPath))
                        BlendPath=Asset->GetPathName();
                    return FReply::Handled();
                }),
                FOnClicked::CreateLambda([this,Curves]{
                    bool Applied=false;
                    if(Curves)
                    {
                        if(auto* Asset=LoadObject<UOdysseyDNACurveProfile>(nullptr,*CurvePath))
                        {
                            Applied=Asset->Apply(*PoseLibrary,*SpeechBlend,CurveStatus);
                            if(Applied)CurveName=Asset->ProfileName;
                        }
                        else CurveStatus=TEXT("Curve profile could not be loaded.");
                    }
                    else if(auto* Asset=LoadObject<UOdysseyDNABlendProfile>(nullptr,*BlendPath))
                    {
                        Applied=Asset->Apply(*PoseLibrary,*SpeechBlend,BlendStatus);
                        if(Applied)BlendName=Asset->ProfileName;
                    }
                    else BlendStatus=TEXT("Blending profile could not be loaded.");
                    if(Applied)ApplyPose();
                    return FReply::Handled();
                }));
        }
        TMap<FString,TSharedPtr<SExpandableArea>> SidebarGroups;
        TSharedPtr<SOdysseySpeechBlend> SpeechControlsWidget;
        TArray<TSharedPtr<FString>> Environments;
        FOdysseyLightingPresets LightingPresets;
        FString CustomLightingName,SelectedLighting;
        TSharedPtr<SComboBox<TSharedPtr<FString>>> EnvironmentList;
        FString LightingPresetsPath() const {return FString(FPlatformProcess::UserSettingsDir())/TEXT("OdysseyLipSync/Lighting/Presets.json");}
        void RefreshEnvironments()
        {
            Environments.Empty();
            for(const TCHAR* Name:{TEXT("Manual"),TEXT("Studio"),TEXT("Split"),TEXT("Fireside"),TEXT("Moonlight"),TEXT("Tungsten"),TEXT("Portrait"),TEXT("RedLantern"),TEXT("TextureBooth")})Environments.Add(MakeShared<FString>(Name));
            TArray<FString> Names;LightingPresets.Items.GetKeys(Names);Names.Sort();
            for(const FString& Name:Names)Environments.Add(MakeShared<FString>(TEXT("Custom: ")+Name));
            if(EnvironmentList)EnvironmentList->RefreshOptions();
        }
        bool SelectEnvironment(const FString& Name)
        {
            auto Next=Settings;
            if(Name.StartsWith(TEXT("Custom: ")))
            {const auto* Saved=LightingPresets.Items.Find(Name.Mid(8));if(!Saved)return false;FOdysseyLightingPresets::CopyLighting(*Saved,Next);}
            else
            {if(!Next.ApplyJson(FString::Printf(TEXT("{\"Environment\":\"%s\"}"),*Name))||!Environment.Select(Model->Scene,Next))return false;}
            Settings=Next;SelectedLighting=Name;ApplyScene();return true;
        }
        FReply SaveLightingPreset()
        {
            if(LightingPresets.Save(LightingPresetsPath(),CustomLightingName,Settings))
            {SelectedLighting=TEXT("Custom: ")+CustomLightingName.TrimStartAndEnd();RefreshEnvironments();SceneStatus=TEXT("Custom lighting preset saved");}
            else SceneStatus=TEXT("Enter a name (1-64 characters). Check the lighting preset folder is writable.");
            return FReply::Handled();
        }
        uint64 ProcessBytes=0;
        bool LipSyncStreamingActive() const
        {return OdysseyLipSyncStream::IsActive(SpeechFrame,LastFrame,FPlatformTime::Seconds(),PreviewAnimation);}
        void ResumeLipSyncStream()
        {
            if(AnimationPlayback)AnimationPlayback->SetPlaying(false,Position);
            PreviewAnimation=false;AnimationStatus=TEXT("LipSync streaming selected.");ApplyPose();
        }
        TSharedRef<SWidget> Diagnostics(bool Right)
        {
            return SNew(SBorder).Padding(6).BorderImage(FCoreStyle::Get().GetBrush(TEXT("WhiteBrush"))).BorderBackgroundColor(FLinearColor(0,0,0,.75f)).Visibility_Lambda([this]{return ShowStats?EVisibility::HitTestInvisible:EVisibility::Collapsed;})
                [SNew(SVerticalBox)
                +SVerticalBox::Slot().AutoHeight()[SNew(STextBlock).ColorAndOpacity(FLinearColor::White).Font(FCoreStyle::GetDefaultFontStyle("Regular",9)).Text_Lambda([this,Right]{
                    auto View=Right?Wire:Shaded;
                    return FText::FromString(FString::Printf(TEXT("LOD %d | %.1f FPS (target %d)\nUnreal process RAM %.0f MB\nGPU: %s"),Right?Inspector->Settings.LOD:Settings.ShadedLOD,View.IsValid()?View->Camera->FPS:0.,Settings.TargetFPS,ProcessBytes/1048576.,*GRHIAdapterName));})]
                +SVerticalBox::Slot().AutoHeight()[SNew(STextBlock).Font(FCoreStyle::GetDefaultFontStyle("Regular",9))
                    .Text_Lambda([this]{return FText::FromString(LipSyncStreamingActive()?TEXT("LipSync Streaming: Active"):TEXT("LipSync Streaming: Inactive"));})
                    .ColorAndOpacity_Lambda([this]{return FSlateColor(LipSyncStreamingActive()?FLinearColor(.15f,1.f,.25f):FLinearColor(1.f,.15f,.15f));})]];
        }
        FString SceneSettingsPath() const {return FPaths::ProjectSavedDir()/TEXT("Config/OdysseyFacePreview.json");}
        FString AppearanceSettingsPath() const {return FPaths::ProjectSavedDir()/TEXT("Config/OdysseyFaceAppearance.json");}
        FString InspectionSettingsPath() const {return FPaths::ProjectSavedDir()/TEXT("Config/OdysseyFaceInspection.json");}
        FString SpeechSettingsPath() const {return FPaths::ProjectSavedDir()/TEXT("Config/OdysseySpeechBlend.json");}
        void SaveSpeechBlend()
        {
            const FString Target=SpeechSettingsPath(),Temporary=Target+TEXT(".tmp");
            IFileManager::Get().MakeDirectory(*FPaths::GetPath(Target),true);
            SceneStatus=FFileHelper::SaveStringToFile(SpeechBlend->ToJson(),*Temporary)&&IFileManager::Get().Move(*Target,*Temporary,true,true)?TEXT("Speech blending saved"):TEXT("Could not save speech blending");
        }
        void ApplyInspection()
        {
            if(!Wire.IsValid())return;
            Wire->Camera->SetViewMode(Inspector->Settings.Mode==TEXT("Wireframe")?VMI_Wireframe:(Inspector->Settings.Mode==TEXT("Bone weights")||Inspector->Settings.Mode==TEXT("Anatomy wire"))?VMI_Unlit:VMI_Lit);
            Wire->Camera->EngineShowFlags.SetMeshEdges(Inspector->Settings.Mode==TEXT("Solid + wire"));
            Inspector->Synchronize(Model->Face);Wire->Invalidate();
            if(CharacterAssembly)CharacterAssembly->Synchronize(Settings.ShadedLOD,Inspector->Settings.LOD);
        }
        void ApplyScene()
        {
            if(!Shaded.IsValid() || !Wire.IsValid())return;
            PlaybackPolicy.SetFrameRate(Settings.TargetFPS);
            if(CharacterAssembly)CharacterAssembly->Synchronize(Settings.ShadedLOD,Inspector->Settings.LOD);
            if(Model->ShadedFace){Settings.ShadedLOD=FMath::Clamp(Settings.ShadedLOD,0,Model->Mesh->GetLODNum()-1);Model->ShadedFace->SetForcedLOD(Settings.ShadedLOD+1);Model->ShadedFace->UpdateLODStatus();Model->SyncShaded();}
            if(AppliedEnvironment!=Settings.Environment||AppliedBackground!=Settings.EnvironmentBackground)
            {
                if(Environment.Apply(Model->Scene,Settings.Environment,Settings.EnvironmentBackground)){AppliedEnvironment=Settings.Environment;AppliedBackground=Settings.EnvironmentBackground;}
                else {SceneStatus=TEXT("Could not load the installed lighting environment");Settings.Environment=AppliedEnvironment.IsEmpty()?TEXT("Manual"):AppliedEnvironment;}
            }
            const bool Manual=Settings.Environment==TEXT("Manual");
            FOdysseyFaceEnvironment::PrepareAmbient(Model->Scene);
            if(!Manual&&!Settings.EnvironmentValues)
            {const float Exposure=Settings.Exposure,Clear=Settings.Background;Environment.Select(Model->Scene,Settings);Settings.Exposure=Exposure;Settings.Background=Clear;}
            Model->Scene.DirectionalLight->SetVisibility(Manual);Model->Scene.SkyLight->SetVisibility(Manual||!Environment.HasSky());
            Environment.Update(Settings);
            Model->Scene.SetLightBrightness(Settings.KeyLight);Model->Scene.SetSkyBrightness(Settings.Ambient);
            Model->Scene.SetLightDirection(FRotator(Settings.LightPitch,Settings.LightYaw,0));
            Inspector->Scene.SetLightBrightness(3.14f);Inspector->Scene.SetSkyBrightness(.8f);
            Inspector->Scene.SetLightDirection(FRotator(Settings.LightPitch,Settings.LightYaw,0));
            for(auto Viewport:{Shaded,Wire})
            {
                Viewport->CinematicBars=Settings.CinematicBars;
                Viewport->Camera->Background=Settings.Background;
                Viewport->Camera->ExposureSettings.bFixed=true;Viewport->Camera->ExposureSettings.FixedEV100=Settings.Exposure;
                Viewport->Camera->ViewFOV=Settings.FieldOfView;Viewport->Camera->FOVAngle=Settings.FieldOfView;Viewport->Invalidate();
            }
        }
        void SetAngle(float Angle,bool Both=false)
        {Settings.CameraPreset=TEXT("Full head");Settings.ViewAngle=Angle;Shaded->ResetCamera(Angle);if(LinkCameras||Both)Wire->ResetCamera(Angle);}
        void SpeechCloseUp(bool RightOnly=false)
        {
            if(RightOnly){UnlinkRight();Wire->SpeechCloseUp();return;}
            Settings.CameraPreset=TEXT("Speech");
            Shaded->SpeechCloseUp();Wire->SpeechCloseUp();
        }
        void CinematicCamera(const FString& Name,bool Both=false){if(const auto* Preset=OdysseyCinematicCamera::Find(Name)){Settings.CameraPreset=Name;Settings.ViewAngle=Preset->Yaw;Shaded->CinematicCamera(*Preset);Settings.FieldOfView=Shaded->Camera->ViewFOV;if(LinkCameras||Both)Wire->CinematicCamera(*Preset);}}
        void RestoreCameraPreset()
        {ViewAspects[0]=ViewAspects[1]=0;if(OdysseyCinematicCamera::Find(Settings.CameraPreset))CinematicCamera(Settings.CameraPreset,true);else if(Settings.CameraPreset==TEXT("Speech"))SpeechCloseUp();else SetAngle(Settings.ViewAngle,true);}
        void FitStartupCameras()
        {
            // Opening the viewer starts with two complementary, independent shots.
            ViewAspects[0]=ViewAspects[1]=0;LinkCameras=false;
            CinematicCamera(TEXT("Portrait close-up · 65 mm"));
            Wire->SpeechCloseUp();
        }
        void UnlinkRight(){LinkCameras=false;}
        void RightAngle(float Angle){UnlinkRight();Wire->ResetCamera(Angle);}
        void FitRight()
        {UnlinkRight();Wire->ActiveShot.Reset();if(Model->Face)Wire->Camera->FocusViewportOnBox(Model->Face->Bounds.GetBox(),true);Wire->Invalidate();}
        bool CameraCommand(const FString& Action)
        {
            if(const auto* Preset=OdysseyCinematicCamera::Find(Action))
            {
                if(ViewLayout==2&&!LinkCameras)Wire->CinematicCamera(*Preset);
                else CinematicCamera(Action);
            }
            else if(Action==TEXT("Speech"))SpeechCloseUp();
            else if(Action==TEXT("RightSpeech"))SpeechCloseUp(true);
            else if(Action==TEXT("RightFront"))RightAngle(0);
            else if(Action==TEXT("RightThreeQuarter"))RightAngle(35);
            else if(Action==TEXT("RightProfile"))RightAngle(90);
            else if(Action==TEXT("RightFit"))FitRight();
            else if(Action==TEXT("Character"))FrameCharacter();
            else if(Action==TEXT("Link"))LinkCameras=true;
            else if(Action==TEXT("Unlink"))UnlinkRight();
            else return false;
            return true;
        }
        TSharedRef<SWidget> RightCameraControls()
        {
            return SNew(SVerticalBox)
                +SVerticalBox::Slot().AutoHeight()[OdysseyDNAWorkbench::Field(TEXT("Inspect only"),SNew(SHorizontalBox)
                    +SHorizontalBox::Slot().Padding(1,0)[SNew(SButton).HAlign(HAlign_Center).Text(FText::FromString(TEXT("Speech")))
                        .ToolTipText(FText::FromString(TEXT("Unlink and frame the mouth in the inspection view.")))
                        .OnClicked_Lambda([this]{SpeechCloseUp(true);return FReply::Handled();})]
                    +SHorizontalBox::Slot().Padding(1,0)[SNew(SButton).HAlign(HAlign_Center).Text(FText::FromString(TEXT("Fit mesh")))
                        .ToolTipText(FText::FromString(TEXT("Unlink and fit the inspection mesh.")))
                        .OnClicked_Lambda([this]{FitRight();return FReply::Handled();})])]
                +SVerticalBox::Slot().AutoHeight().Padding(0,4,0,0)[SNew(STextBlock).ColorAndOpacity(OdysseyDNAWorkbench::Muted)
                    .AutoWrapText(true).Text(FText::FromString(TEXT("Alt + left drag to orbit, Alt + middle drag to pan, wheel to zoom.")))];
        }
        FReply SaveScene()
        {
            const FString Target=SceneSettingsPath(),Temporary=Target+TEXT(".tmp");
            IFileManager::Get().MakeDirectory(*FPaths::GetPath(Target),true);
            const FString InspectionTarget=InspectionSettingsPath(),InspectionTemp=InspectionTarget+TEXT(".tmp");
            const bool Saved=FFileHelper::SaveStringToFile(Settings.ToJson(),*Temporary) && IFileManager::Get().Move(*Target,*Temporary,true,true)
                && FFileHelper::SaveStringToFile(Inspector->Settings.ToJson(),*InspectionTemp) && IFileManager::Get().Move(*InspectionTarget,*InspectionTemp,true,true)
                && FFileHelper::SaveStringToFile(Model->Appearance->ToJson(),*AppearanceSettingsPath());
            SceneStatus=Saved?TEXT("Scene setup saved"):TEXT("Could not save scene setup");return FReply::Handled();
        }
        TSharedRef<SWidget> Number(const TCHAR* Label,float FOdysseyFaceSceneSettings::*Member,float Min,float Max,const TCHAR* Hint)
        {
            return OdysseyDNAWorkbench::Adjust(Label,Hint,Min,Max,.1f,
                TAttribute<float>::CreateLambda([this,Member]{return Settings.*Member;}),
                FOnFloatValueChanged::CreateLambda([this,Member](float Value){Settings.*Member=Value;ApplyScene();}));
        }
        TSharedRef<SWidget> SceneControls()
        {
            using namespace OdysseyDNAWorkbench;
            FString SavedLighting;
            if(IFileManager::Get().FileSize(*LightingPresetsPath())<=262144&&FFileHelper::LoadFileToString(SavedLighting,*LightingPresetsPath()))
                LightingPresets.Parse(SavedLighting);
            RefreshEnvironments();
            auto EnvironmentPicker=SAssignNew(EnvironmentList,SComboBox<TSharedPtr<FString>>).OptionsSource(&Environments)
                .ToolTipText(FText::FromString(TEXT("Choose a studio environment or saved preset.")))
                .OnGenerateWidget_Lambda([](TSharedPtr<FString> Item){return SNew(STextBlock).Text(FText::FromString(*Item));})
                .OnSelectionChanged_Lambda([this](TSharedPtr<FString> Item,ESelectInfo::Type){
                    if(Item&&!SelectEnvironment(*Item))SceneStatus=TEXT("Could not load lighting preset");
                })
                [SNew(STextBlock).OverflowPolicy(ETextOverflowPolicy::Ellipsis)
                    .Text_Lambda([this]{return FText::FromString(SelectedLighting.IsEmpty()?Settings.Environment:SelectedLighting);})];
            return SNew(SVerticalBox)
                +SVerticalBox::Slot().AutoHeight()[Field(TEXT("Environment"),EnvironmentPicker)]
                +SVerticalBox::Slot().AutoHeight().Padding(0,2)[Toggle(TEXT("Show environment"),TEXT("Show the environment behind the character."),
                    TAttribute<bool>::CreateLambda([this]{return Settings.EnvironmentBackground;}),
                    FOnCheckStateChanged::CreateLambda([this](ECheckBoxState V){Settings.EnvironmentBackground=V==ECheckBoxState::Checked;ApplyScene();}))]
                +SVerticalBox::Slot().AutoHeight()[Number(TEXT("Exposure EV"),&FOdysseyFaceSceneSettings::Exposure,-6,12,TEXT("Higher values darken the shaded view."))]
                +SVerticalBox::Slot().AutoHeight()[Number(TEXT("Key light"),&FOdysseyFaceSceneSettings::KeyLight,0,1000000,TEXT("Adjust the main light in its native units."))]
                +SVerticalBox::Slot().AutoHeight()[Number(TEXT("Ambient light"),&FOdysseyFaceSceneSettings::Ambient,0,10000,TEXT("Adjust skylight brightness."))]
                +SVerticalBox::Slot().AutoHeight()[Number(TEXT("Background"),&FOdysseyFaceSceneSettings::Background,0,1,TEXT("Set the plain background brightness in both views."))]
                +SVerticalBox::Slot().AutoHeight()[Number(TEXT("Light yaw"),&FOdysseyFaceSceneSettings::LightYaw,-180,180,TEXT("Rotate the light horizontally."))]
                +SVerticalBox::Slot().AutoHeight()[Number(TEXT("Light elevation"),&FOdysseyFaceSceneSettings::LightPitch,-90,90,TEXT("Raise or lower the light angle."))]
                +SVerticalBox::Slot().AutoHeight().Padding(0,2,0,6)[SNew(STextBlock).ColorAndOpacity(Muted)
                    .AutoWrapText(true).Text_Lambda([this]{return FText::FromString(Environment.KeyDescription());})]
                +SVerticalBox::Slot().AutoHeight()[ActionRow(
                    SNew(SEditableTextBox).HintText(FText::FromString(TEXT("Custom lighting preset name")))
                        .OnTextChanged_Lambda([this](const FText& Text){CustomLightingName=Text.ToString();}),
                    SNew(SButton).Text(FText::FromString(TEXT("Save"))).HAlign(HAlign_Center)
                        .ToolTipText(FText::FromString(TEXT("Save just the lighting as a preset.")))
                        .OnClicked(this,&SDualFacePreview::SaveLightingPreset))]
                +SVerticalBox::Slot().AutoHeight().Padding(0,5,0,0)[SNew(SHorizontalBox)
                    +SHorizontalBox::Slot().Padding(0,0,3,0)[SNew(SButton).HAlign(HAlign_Center).Text(FText::FromString(TEXT("Reset lighting")))
                        .ToolTipText(FText::FromString(TEXT("Restore the base environment lights.")))
                        .OnClicked_Lambda([this]{SelectEnvironment(Settings.Environment);return FReply::Handled();})]
                    +SHorizontalBox::Slot().Padding(3,0,0,0)[SNew(SButton).HAlign(HAlign_Center).Text(FText::FromString(TEXT("Save setup")))
                        .ToolTipText(FText::FromString(TEXT("Save scene, inspection and appearance settings.")))
                        .OnClicked(this,&SDualFacePreview::SaveScene)]];
        }
        void ReloadAppearance(TSharedRef<FOdysseyFaceAppearance> Appearance,TSharedPtr<FOdysseyDNAProject> Project=nullptr,FString DocumentPath=FString())
        {
            if(ReloadQueued)return;
            const TWeakPtr<SBox> Host=ContentHost;
            const TSharedRef<SDualFacePreview> Previous=SharedThis(this);
            const FString Stream=FrameFile;
            ReloadQueued=true;
            // Do not destroy viewport textures during the Slate tick that submitted them.
            // Retain the old view through a subsequent frame and flush its render commands.
            FTSTicker::GetCoreTicker().AddTicker(FTickerDelegate::CreateLambda([Host,Previous,Stream,Appearance,Project,DocumentPath](float)
            {
                if(FSlateApplication::IsInitialized()) if(auto Owner=Host.Pin())
                {
                    FSlateApplication::Get().DismissAllMenus();
                    FSlateApplication::Get().GetRenderer()->FlushCommands();
                    auto Next=SNew(SDualFacePreview,Stream,Appearance->HeadPath,Appearance,Owner,Previous).Project(Project).DocumentPath(DocumentPath);
                    if(!Next->Model->SpeechReady||!Next->PartsReady)
                    {
                        Previous->ReloadQueued=false;
                        Previous->ProjectStatus=TEXT("Project could not be displayed; previous workspace retained.");
                        Previous->Model->Appearance->Status=!Next->PartsReady?Next->CharacterAssembly->Status:Next->Model->Driver.IsValid()?Next->Model->Driver->Status:Next->Model->Status;
                        return false;
                    }
                    Next->AdoptToolboxes(Previous);
                    Owner->SetContent(Next);
                    ActiveDNAView=Next;
                    if(Project)if(auto Tab=Next->OwnerTab.Pin())Tab->SetLabel(FText::FromString(Project->Name+TEXT(" — OdysseyDNA")));
                    FTSTicker::GetCoreTicker().AddTicker(FTickerDelegate::CreateLambda([Previous](float)
                    {
                        if(FSlateApplication::IsInitialized())FSlateApplication::Get().GetRenderer()->FlushCommands();
                        return false;
                    }),.25f);
                }
                return false;
            }));
        }
        void ChangeHead(const FString& Path)
        {
            if(Path==Model->Appearance->HeadPath||ApplyingParts||ReloadQueued)return;
            TGuardValue<bool> Guard(ApplyingParts,true);
            auto Appearance=MakeShared<FOdysseyFaceAppearance>(Path);
            Appearance->ApplyJson(Model->Appearance->ToJson());Appearance->HeadPath=Path;
            if(!Appearance->Load()){Model->Appearance->Status=Appearance->Status;return;}
            ReloadAppearance(Appearance);
        }
        void ApplyAppearance()
        {
            if(!Model->Face)return;
            auto Appearance=Model->Appearance;
            Appearance->ApplyDimensions(Model->Face,Model->DimensionPivot);
            Appearance->SyncGrooms(Model->Scene,Model->ShadedFace);AppliedHair=Appearance->HairPath;
            Model->Face->MarkRenderStateDirty();if(Model->ShadedFace)Model->ShadedFace->MarkRenderStateDirty();Model->SpeechCamera.Initialize(Model->Face,&Model->Driver->Eyelids);
            Model->SyncShaded();Inspector->Synchronize(Model->Face);Shaded->Invalidate();Wire->Invalidate();
            if(CharacterAssembly)CharacterAssembly->Synchronize(Settings.ShadedLOD,Inspector->Settings.LOD);
            ApplyPose();
        }
        void FrameCharacter()
        {
            if(!CharacterAssembly)return;
            Shaded->ActiveShot.Reset();Wire->ActiveShot.Reset();
            CharacterAssembly->Synchronize(Settings.ShadedLOD,Inspector->Settings.LOD);
            for(bool Right:{false,true})
            {
                auto Camera=(Right?Wire:Shaded)->Camera;const FBox Box=CharacterAssembly->Bounds(Right);const FVector Extent=Box.GetExtent();
                const FRotationMatrix Basis(Camera->GetViewRotation());
                auto Radius=[&](EAxis::Type Axis){const FVector Direction=Basis.GetScaledAxis(Axis).GetAbs();return FVector::DotProduct(Direction,Extent);};
                const FIntPoint Size=Camera->Viewport?Camera->Viewport->GetSizeXY():FIntPoint(600,800);
                const double Aspect=Size.Y>0?double(Size.X)/Size.Y:.75;
                const double Distance=1.08*FMath::Max(Radius(EAxis::Y),Radius(EAxis::Z)*Aspect)/FMath::Tan(FMath::DegreesToRadians(Camera->ViewFOV*.5))+Radius(EAxis::X);
                Camera->SetViewLocation(Box.GetCenter()-Basis.GetScaledAxis(EAxis::X)*Distance);Camera->SetLookAtLocation(Box.GetCenter());
            }
            Shaded->Invalidate();Wire->Invalidate();
        }
        bool ApplyParts(const FOdysseyCharacterParts& Parts)
        {
            if(ApplyingParts||ReloadQueued)return false;
            TGuardValue<bool> Guard(ApplyingParts,true);
            if(Model->Appearance->NeedsBodyRebuild(Parts))
            {
                auto Next=MakeShared<FOdysseyFaceAppearance>(Model->Appearance->HeadPath);Next->ApplyJson(Model->Appearance->ToJson());Next->Parts=Parts;
                if(!Next->Load()){Model->Appearance->Status=Next->Status;return false;}
                ReloadAppearance(Next);return true;
            }
            if(!CharacterAssembly->SetClothing(Parts.Clothing)){Model->Appearance->Status=CharacterAssembly->Status;return false;}
            if(Parts.BodySkin!=Model->Appearance->Parts.BodySkin&&!Model->Appearance->SetBodySkin(Parts.BodySkin))return false;
            Model->Appearance->Parts=Parts;CharacterAssembly->SetBodyVisible(Parts.ShowBody);Model->Appearance->Status=CharacterAssembly->Status;ApplyPose();return true;
        }
        TSharedRef<SWidget> AppearanceControls()
        {
            return SNew(SOdysseyFaceAppearance,Model->Appearance.ToSharedRef(),TFunction<void(const FString&)>([this](const FString& Path){ChangeHead(Path);}),FSimpleDelegate::CreateSP(this,&SDualFacePreview::ApplyAppearance));
        }
        /** Independent dropdowns inside the resizable sidebar regions. */
        TSharedRef<SWidget> SidebarGroup(const TCHAR* Label,TSharedRef<SWidget> Body,bool Expanded=false,const TCHAR* Heading=nullptr)
        {
            const FString Name(Label);
            if(const bool* Saved=GroupExpanded.Find(Name))Expanded=*Saved;
            GroupExpanded.Add(Name,Expanded);
            auto Title=SNew(STextBlock).Text(FText::FromString(Heading?Heading:Label));
            if(Heading)
            {
                Title->SetFont(FCoreStyle::GetDefaultFontStyle("Bold",9));
                Title->SetColorAndOpacity(OdysseyDNAWorkbench::Muted);
            }
            auto Group=SNew(SExpandableArea).InitiallyCollapsed(!Expanded)
                .BorderImage(FCoreStyle::Get().GetBrush(Heading?TEXT("WhiteBrush"):TEXT("ExpandableArea.Border")))
                .BorderBackgroundColor(Heading?OdysseyDNAWorkbench::Surface:FLinearColor::White)
                .Padding(Heading?FMargin(9,2,9,8):FMargin(6)).HeaderPadding(Heading?FMargin(7,6):FMargin(4,6))
                .OnAreaExpansionChanged_Lambda([this,Name](bool Value){GroupExpanded.Add(Name,Value);})
                .HeaderContent()[Title]
                .BodyContent()[Body];
            SidebarGroups.Add(Name,Group);
            if(Heading)return SNew(SBox).Padding(0,0,0,2)[Group];
            return Group;
        }
        TMap<int32,TSharedPtr<SScrollBox>> ToolScroll;
        TSharedRef<SWidget> ToolboxContent(int32 Index,TSharedRef<SWidget> Body)
        {
            auto Content=SNew(SScrollBox)+SScrollBox::Slot().AutoSize()[Body];
            ToolScroll.Add(Index,Content);
            return SNew(SBorder).Padding(Index==Workspace::Character?6:3).Clipping(EWidgetClipping::ClipToBounds)[Content];
        }
        TSharedRef<SWidget> CameraPresets()
        {
            // Wrap pairs together so matching left and right angles stay side by side.
            auto Grid=SNew(SUniformWrapPanel).MinDesiredSlotWidth(122).MinDesiredSlotHeight(22)
                .HAlign(HAlign_Fill).EvenRowDistribution(true);
            auto Details=SNew(SHorizontalBox);
            TSharedPtr<SHorizontalBox> Pair;
            for(const auto& Preset:OdysseyCinematicCamera::Presets())
            {
                const FString Name=Preset.Name;
                const bool Mouth=Preset.Focus==OdysseyCinematicCamera::EFocus::Mouth;
                if(!Mouth&&(!Pair||Pair->NumSlots()==2))
                {
                    Pair=SNew(SHorizontalBox);
                    Grid->AddSlot()[Pair.ToSharedRef()];
                }
                auto& Row=Mouth?Details.Get():*Pair;
                Row.AddSlot().FillWidth(1).Padding(1)[SNew(SButton).HAlign(HAlign_Center).VAlign(VAlign_Center)
                    .ContentPadding(FMargin(2,2)).NormalPaddingOverride(FMargin(0)).PressedPaddingOverride(FMargin(0))
                    .ToolTipText(FText::FromString(Name))
                    .ButtonColorAndOpacity_Lambda([this,Name]{
                        const auto& View=ViewLayout==2&&!LinkCameras?Wire:Shaded;
                        return FSlateColor(View.IsValid()&&View->ActiveShot==Name?
                            FLinearColor(.12f,1.6f,1.15f):FLinearColor(.76f,.84f,.9f));
                    })
                    .OnClicked_Lambda([this,Name]{CameraCommand(Name);return FReply::Handled();})
                    [SNew(STextBlock).Font(FCoreStyle::GetDefaultFontStyle("Regular",9))
                        .Text(FText::FromString(Preset.Button))]];
            }
            return SNew(SVerticalBox)
                +SVerticalBox::Slot().AutoHeight().Padding(1,0,1,2)[OdysseyDNAWorkbench::Row(TEXT("Shots"),
                    SNew(STextBlock).ColorAndOpacity(OdysseyDNAWorkbench::Muted)
                    .Text_Lambda([this]{return FText::FromString(LinkCameras?TEXT("Linked views"):
                        ViewLayout==2?TEXT("Inspection"):TEXT("Shaded"));}))]
                +SVerticalBox::Slot().AutoHeight()[Grid]
                +SVerticalBox::Slot().AutoHeight()[Details];
        }
        TSharedRef<SWidget> CameraAngles(bool Inspection)
        {
            auto Buttons=SNew(SHorizontalBox);
            for(float Angle:{0.f,35.f,90.f})
            {
                Buttons->AddSlot().FillWidth(1).Padding(1,0)[SNew(SButton).HAlign(HAlign_Center).ContentPadding(FMargin(3,3))
                    .Text(FText::FromString(Angle==0?TEXT("Front"):Angle==35?TEXT("3/4"):TEXT("Profile")))
                    .ToolTipText(FText::FromString(Inspection?TEXT("Turn only the inspection camera and unlink it."):TEXT("Turn the shaded camera and any linked view.")))
                    .OnClicked_Lambda([this,Inspection,Angle]{if(Inspection)RightAngle(Angle);else SetAngle(Angle);return FReply::Handled();})];
            }
            return OdysseyDNAWorkbench::Field(Inspection?TEXT("Inspection"):TEXT("Shaded"),Buttons);
        }
        TSharedRef<SWidget> CameraControls()
        {
            using namespace OdysseyDNAWorkbench;
            return SNew(SVerticalBox)
                +SVerticalBox::Slot().AutoHeight().Padding(0,0,0,4)[CameraPresets()]
                +SVerticalBox::Slot().AutoHeight()[Number(TEXT("Field of view"),&FOdysseyFaceSceneSettings::FieldOfView,15,90,TEXT("Set the lens angle in both views."))]
                +SVerticalBox::Slot().AutoHeight().Padding(0,3)[CameraAngles(false)]
                +SVerticalBox::Slot().AutoHeight()[CameraAngles(true)]
                +SVerticalBox::Slot().AutoHeight().Padding(0,3)[SNew(SHorizontalBox)
                    +SHorizontalBox::Slot().Padding(0,0,3,0)[SNew(SButton).HAlign(HAlign_Center).Text(FText::FromString(TEXT("Speech close-up")))
                        .ToolTipText(FText::FromString(TEXT("Frame the mouth in both views.")))
                        .OnClicked_Lambda([this]{SpeechCloseUp();return FReply::Handled();})]
                    +SHorizontalBox::Slot().Padding(3,0,0,0)[SNew(SButton).HAlign(HAlign_Center).Text(FText::FromString(TEXT("Fit character")))
                        .ToolTipText(FText::FromString(TEXT("Frame the character.")))
                        .OnClicked_Lambda([this]{FrameCharacter();return FReply::Handled();})]]
                +SVerticalBox::Slot().AutoHeight()[Toggle(TEXT("Link cameras"),TEXT("Move both views together. Moving the inspection camera unlinks them."),
                    TAttribute<bool>::CreateLambda([this]{return LinkCameras;}),
                    FOnCheckStateChanged::CreateLambda([this](ECheckBoxState V){LinkCameras=V==ECheckBoxState::Checked;}))]
                +SVerticalBox::Slot().AutoHeight()[Toggle(TEXT("Cinematic bars (2.39:1)"),TEXT("Show widescreen framing."),
                    TAttribute<bool>::CreateLambda([this]{return Settings.CinematicBars;}),
                    FOnCheckStateChanged::CreateLambda([this](ECheckBoxState V){Settings.CinematicBars=V==ECheckBoxState::Checked;ApplyScene();RestoreCameraPreset();}))]
                +SVerticalBox::Slot().AutoHeight()[Toggle(TEXT("Safe guides and thirds"),TEXT("Show the 90% and 80% safe areas and rule of thirds."),
                    TAttribute<bool>::CreateLambda([this]{return Settings.SafeGrids;}),
                    FOnCheckStateChanged::CreateLambda([this](ECheckBoxState V){Settings.SafeGrids=V==ECheckBoxState::Checked;}))]
                +SVerticalBox::Slot().AutoHeight()[Toggle(TEXT("Limit to 30 fps"),TEXT("Reduce GPU load. Turn off to target 60 fps."),
                    TAttribute<bool>::CreateLambda([this]{return Settings.TargetFPS==30;}),
                    FOnCheckStateChanged::CreateLambda([this](ECheckBoxState V){Settings.TargetFPS=V==ECheckBoxState::Checked?30:60;ApplyScene();}))]
                +SVerticalBox::Slot().AutoHeight().Padding(0,4,0,0)[RightCameraControls()];
        }
        TSharedRef<SWidget> MeshLODs()
        {
            return SNew(SVerticalBox)
                +SVerticalBox::Slot().AutoHeight().Padding(4)[SNew(SHorizontalBox)
                    +SHorizontalBox::Slot().FillWidth(1)[SNew(STextBlock).Text(FText::FromString(TEXT("Shaded mesh LOD")))]
                    +SHorizontalBox::Slot().AutoWidth()[SNew(SBox).WidthOverride(90)[SNew(SSpinBox<int32>).MinValue(0).MaxValue_Lambda([this]{return Model->Mesh.IsValid()?Model->Mesh->GetLODNum()-1:0;}).Value_Lambda([this]{return Settings.ShadedLOD;}).OnValueChanged_Lambda([this](int32 Value){Settings.ShadedLOD=Value;ApplyScene();})]]]
                +SVerticalBox::Slot().AutoHeight().Padding(4)[SNew(STextBlock).Text(FText::FromString(TEXT("Right inspection mesh")))]
                +SVerticalBox::Slot().AutoHeight()[InspectionControls->LODControls()];
        }
        TArray<TSharedRef<SWidget>> BuildToolboxBodies()
        {
            SAssignNew(PoseBrowser,SOdysseyFacePoseBrowser,PoseLibrary.ToSharedRef(),TFunction<double()>([this]{return PreviewAnimation&&AnimationPlayback?AnimationPlayback->PoseTime:Position;}),FSimpleDelegate::CreateSP(this,&SDualFacePreview::ApplyPose));
            SAssignNew(LoopBrowser,SOdysseyFacePoseBrowser,PoseLibrary.ToSharedRef(),TFunction<double()>([this]{return PreviewAnimation&&AnimationPlayback?AnimationPlayback->PoseTime:Position;}),FSimpleDelegate::CreateSP(this,&SDualFacePreview::ApplyPose)).Loops(true);
            SAssignNew(SpeechControlsWidget,SOdysseySpeechBlend,SpeechBlend.ToSharedRef(),FSimpleDelegate::CreateSP(this,&SDualFacePreview::ApplyPose),FSimpleDelegate::CreateSP(this,&SDualFacePreview::SaveSpeechBlend));
            SAssignNew(InspectionControls,SOdysseyFaceInspection,Inspector.ToSharedRef(),FSimpleDelegate::CreateSP(this,&SDualFacePreview::ApplyInspection));
            SAssignNew(WardrobeWidget,SOdysseyCharacterWardrobe,Model->Appearance.ToSharedRef(),TFunction<bool(const FOdysseyCharacterParts&)>([this](const FOdysseyCharacterParts& Parts){return ApplyParts(Parts);}),FSimpleDelegate::CreateSP(this,&SDualFacePreview::FrameCharacter),FSimpleDelegate::CreateLambda([this]{SaveScene();}));
            TArray<TSharedRef<SWidget>> Bodies={
                SNew(SVerticalBox)
                    +SVerticalBox::Slot().AutoHeight()[SidebarGroup(TEXT("Custom characters"),CharacterAssetControls())]
                    +SVerticalBox::Slot().AutoHeight()[SidebarGroup(TEXT("Face models / head / hair / skin"),AppearanceControls(),true)]
                    +SVerticalBox::Slot().AutoHeight()[SidebarGroup(TEXT("Eyes"),SOdysseyFaceAppearance::MaterialControls(Model->Appearance.ToSharedRef(),false,FSimpleDelegate::CreateSP(this,&SDualFacePreview::ApplyAppearance),FSimpleDelegate::CreateLambda([this]{SaveScene();})))]
                    +SVerticalBox::Slot().AutoHeight()[SidebarGroup(TEXT("Skin appearance"),SOdysseyFaceAppearance::MaterialControls(Model->Appearance.ToSharedRef(),true,FSimpleDelegate::CreateSP(this,&SDualFacePreview::ApplyAppearance),FSimpleDelegate::CreateLambda([this]{SaveScene();})))]
                    +SVerticalBox::Slot().AutoHeight()[SidebarGroup(TEXT("Facial grooms"),SNew(SOdysseyFaceDetails,Model->Appearance.ToSharedRef(),false,FSimpleDelegate::CreateSP(this,&SDualFacePreview::ApplyAppearance),FSimpleDelegate::CreateLambda([this]{SaveScene();})))]
                    +SVerticalBox::Slot().AutoHeight()[SidebarGroup(TEXT("Scars / tattoos"),SNew(SOdysseyFaceDetails,Model->Appearance.ToSharedRef(),true,FSimpleDelegate::CreateSP(this,&SDualFacePreview::ApplyAppearance),FSimpleDelegate::CreateLambda([this]{SaveScene();})))]
                    +SVerticalBox::Slot().AutoHeight()[SidebarGroup(TEXT("Body models"),WardrobeWidget->BodyControls())]
                    +SVerticalBox::Slot().AutoHeight()[SidebarGroup(TEXT("Clothing"),WardrobeWidget.ToSharedRef())]
                    +SVerticalBox::Slot().AutoHeight().Padding(4)[SNew(SHorizontalBox)
                        +SHorizontalBox::Slot().AutoWidth()[SNew(SButton).ContentPadding(FMargin(8,3))
                        .Text(FText::FromString(TEXT("Generate")))
                        .IsEnabled_Lambda([this]{return Model->Appearance->CanRequestRig();})
                        .ToolTipText(FText::FromString(TEXT("Generates this MetaHuman Character's facial DNA, RigLogic and corrective shapes through Epic's rigging service. Requires Epic sign-in and sends the character geometry to Epic. Imported skeletal meshes must already contain compatible DNA.")))
                        .OnClicked_Lambda([this]{Model->Appearance->RequestRig();return FReply::Handled();})]
                        +SHorizontalBox::Slot().FillWidth(1).VAlign(VAlign_Center).Padding(6,0)[SNew(STextBlock).AutoWrapText(true).Text(FText::FromString(TEXT("- Generate Facial DNA Rig (Epic Service)")))]]
                    +SVerticalBox::Slot().AutoHeight().Padding(4,0,4,4)[SNew(STextBlock).AutoWrapText(true)
                        .Text_Lambda([this]{return FText::FromString(Model->Appearance->Rigging()?Model->Appearance->Status:Model->Appearance->HasRig()?TEXT("Character-specific facial corrections available."):Model->Appearance->CanRequestRig()?TEXT("Epic service: sign-in may be required."):TEXT("Select a MetaHuman Character preset to generate facial DNA."));})],
                SNew(SVerticalBox)
                    +SVerticalBox::Slot().AutoHeight()[SidebarGroup(TEXT("Scene Lighting"),SceneControls(),true,TEXT("LIGHTING"))]
                    +SVerticalBox::Slot().AutoHeight()[SidebarGroup(TEXT("Camera Control"),CameraControls(),true,TEXT("CAMERA"))]
                    +SVerticalBox::Slot().AutoHeight().Padding(6,4)[SNew(STextBlock).ColorAndOpacity(OdysseyDNAWorkbench::Muted)
                        .AutoWrapText(true).Text_Lambda([this]{return FText::FromString(Status+(SceneStatus.IsEmpty()?TEXT(""):TEXT(" | ")+SceneStatus));})],
                SNew(SVerticalBox)
                    +SVerticalBox::Slot().AutoHeight()[PerformanceControls()]
                    +SVerticalBox::Slot().AutoHeight()[SidebarGroup(TEXT("Poses"),SNew(SVerticalBox)
                        +SVerticalBox::Slot().AutoHeight()[SNew(SBox).HeightOverride(220)[PoseBrowser.ToSharedRef()]]
                        +SVerticalBox::Slot().AutoHeight()[PoseBrowser->SelectionControls()])]
                    +SVerticalBox::Slot().AutoHeight()[SidebarGroup(TEXT("Loops"),SNew(SVerticalBox)
                        +SVerticalBox::Slot().AutoHeight()[SNew(SBox).HeightOverride(220)[LoopBrowser.ToSharedRef()]]
                        +SVerticalBox::Slot().AutoHeight()[LoopBrowser->SelectionControls()]
                        +SVerticalBox::Slot().AutoHeight()[LoopSaveControls()])]
                    +SVerticalBox::Slot().AutoHeight().Padding(2)[Shortcut(TEXT("Expression layers"),TEXT("Adjust layers and expressions."),Workspace::Expression,TEXT("Layer weights and expressions"))]
                    +SVerticalBox::Slot().AutoHeight().Padding(2)[Shortcut(TEXT("Advanced tuning"),TEXT("Adjust incoming speech, blends and curves."),Workspace::Expression,TEXT("Incoming LipSync tuning"))],
                SNew(SVerticalBox)
                    +SVerticalBox::Slot().AutoHeight()[SidebarGroup(TEXT("Expression profiles"),ExpressionProfile(),true,TEXT("EXPRESSION PROFILE"))]
                    +SVerticalBox::Slot().AutoHeight()[SidebarGroup(TEXT("Incoming LipSync tuning"),IncomingControls(),false,TEXT("LIPSYNC TUNING"))]
                    +SVerticalBox::Slot().AutoHeight()[SidebarGroup(TEXT("Layer weights and expressions"),PoseBrowser->EditingControls(),true,TEXT("EXPRESSION LAYERS"))]
                    +SVerticalBox::Slot().AutoHeight()[SidebarGroup(TEXT("Blends"),SNew(SVerticalBox)
                        +SVerticalBox::Slot().AutoHeight()[SettingsProfileControls(false)]
                        +SVerticalBox::Slot().AutoHeight()[SidebarGroup(TEXT("Camera Control Blending"),CameraBlendingControls())]
                        +SVerticalBox::Slot().AutoHeight()[SidebarGroup(TEXT("Eyes / eyebrows / eyelids / ears"),PoseBrowser->RegionalBlendingControls())]
                        +SVerticalBox::Slot().AutoHeight()[SidebarGroup(TEXT("Layer blending"),PoseBrowser->BlendingControls(),true)]
                        +SVerticalBox::Slot().AutoHeight()[SidebarGroup(TEXT("Speech blending"),SpeechControlsWidget->BlendingControls())],true,TEXT("BLENDS"))]
                    +SVerticalBox::Slot().AutoHeight()[SidebarGroup(TEXT("Curves"),SNew(SVerticalBox)
                        +SVerticalBox::Slot().AutoHeight()[SettingsProfileControls(true)]
                        +SVerticalBox::Slot().AutoHeight()[SidebarGroup(TEXT("Speech transition curves"),SpeechControlsWidget.ToSharedRef(),true)]
                        +SVerticalBox::Slot().AutoHeight()[SidebarGroup(TEXT("Expression keyframe interpolation"),PoseBrowser->CurveControls())],false,TEXT("CURVES"))],
                SNew(SVerticalBox)
                    +SVerticalBox::Slot().AutoHeight()[SidebarGroup(TEXT("Mesh LODs"),MeshLODs(),true)]
                    +SVerticalBox::Slot().AutoHeight()[SidebarGroup(TEXT("Bone maps / weights"),InspectionControls.ToSharedRef())]};
            Bodies[1]=SNew(SVerticalBox)
                +SVerticalBox::Slot().AutoHeight()[Bodies[1]]
                +SVerticalBox::Slot().AutoHeight()[SidebarGroup(TEXT("LOD Manager"),Bodies[4],false,TEXT("INSPECTION   /   MESH AND BONES"))];
            using namespace OdysseyDNAWorkbench;
            auto GraphManager=Section(TEXT("ANIMATION BLUEPRINT"),BlueprintGraphControls());
            auto Takes=SNew(SVerticalBox)
                    +SVerticalBox::Slot().AutoHeight()[Section(TEXT("TAKES"),Shortcut(TEXT("Capture sources"),TEXT("Set up camera, display or video input."),Workspace::Tools,TEXT("MetaHuman Motion Capture")))]
                    +SVerticalBox::Slot().AutoHeight()[SidebarGroup(TEXT("Record animation"),RecordingControls(),true)]
                    +SVerticalBox::Slot().AutoHeight()[SidebarGroup(TEXT("Play animation"),AnimationControls(),true)];
            auto Tools=SNew(SVerticalBox)
                +SVerticalBox::Slot().AutoHeight()[Section(TEXT("PANELS"),SNew(SVerticalBox)
                    +SVerticalBox::Slot().AutoHeight().Padding(0,2)[Shortcut(TEXT("Character Design"),TEXT("Edit character appearance and wardrobe."),Workspace::Character)]
                    +SVerticalBox::Slot().AutoHeight().Padding(0,2)[Shortcut(TEXT("Lighting & Camera Control"),TEXT("Adjust lighting and framing."),Workspace::Lighting)]
                    +SVerticalBox::Slot().AutoHeight().Padding(0,2)[Shortcut(TEXT("Expression Control"),TEXT("Edit expressions, blends and curves."),Workspace::Expression)]
                    +SVerticalBox::Slot().AutoHeight().Padding(0,2)[Shortcut(TEXT("Viewports"),TEXT("Show the character viewports."),Workspace::Viewports)])]
                    +SVerticalBox::Slot().AutoHeight()[SidebarGroup(TEXT("MetaHuman Motion Capture"),CameraCaptureControls())]
                    +SVerticalBox::Slot().AutoHeight()[SNew(SOdysseyVideoPerformanceControls).Source(DesktopPerformance).InputKind(EOdysseyVideoInput::Display).CanConfigure_Lambda([this]{return !CameraRecorder.Recording&&!VideoTakeArmed;})
                        .OnStarted([this](FName Name){WebcamStarted(Name);}).OnStopped([this](FName Name){WebcamStopped(Name);})]
                    +SVerticalBox::Slot().AutoHeight()[SNew(SOdysseyVideoPerformanceControls).Source(VideoPerformance).InputKind(EOdysseyVideoInput::File).CanConfigure_Lambda([this]{return !CameraRecorder.Recording&&!VideoTakeArmed;})
                        .OnStarted([this](FName Name){WebcamStarted(Name);}).OnStopped([this](FName Name){WebcamStopped(Name);})];
            return {ToolboxContent(Workspace::Character,Bodies[0]),ToolboxContent(Workspace::Lighting,Bodies[1]),
                ToolboxContent(Workspace::Animation,Bodies[2]),ToolboxContent(Workspace::Expression,Bodies[3]),
                ToolboxContent(Workspace::GraphManager,GraphManager),ToolboxContent(Workspace::Takes,Takes),ToolboxContent(Workspace::Tools,Tools)};
        }
        void Construct(const FArguments& Args, const FString& InFrameFile, const FString& MeshPath,TSharedPtr<FOdysseyFaceAppearance> Appearance=nullptr,TSharedPtr<SBox> Host=nullptr,TSharedPtr<SDualFacePreview> Previous=nullptr)
        {
            const auto Project=Args._Project;const FString DocumentPath=Args._DocumentPath;
            ContentHost=Host;
            OwnerTab=Previous.IsValid()?Previous->OwnerTab:TWeakPtr<SDockTab>(Args._OwnerTab);
            if(Previous.IsValid())
            {
                ProjectFile=Previous->ProjectFile;ProjectStatus=Previous->ProjectStatus;
                ProjectSourceAudio=Previous->ProjectSourceAudio;ProjectSourceCurves=Previous->ProjectSourceCurves;
                AnimationPlayback=Previous->AnimationPlayback;PreviewAnimation=Previous->PreviewAnimation;
                Webcam=Previous->Webcam;VideoPerformance=Previous->VideoPerformance;DesktopPerformance=Previous->DesktopPerformance;CameraCapture=Previous->CameraCapture;
                IncomingName=Previous->IncomingName;IncomingPath=Previous->IncomingPath;IncomingStatus=Previous->IncomingStatus;AnimationPath=Previous->AnimationPath;
                BlendName=Previous->BlendName;BlendPath=Previous->BlendPath;BlendStatus=Previous->BlendStatus;CurveName=Previous->CurveName;CurvePath=Previous->CurvePath;CurveStatus=Previous->CurveStatus;ProfileName=Previous->ProfileName;ProfilePath=Previous->ProfilePath;ProfileStatus=Previous->ProfileStatus;
                CharacterName=Previous->CharacterName;CharacterPath=Previous->CharacterPath;CharacterStatus=Previous->CharacterStatus;
                TuningIndex=Previous->TuningIndex;ShowStats=Previous->ShowStats;ViewLayout=Previous->ViewLayout;ToolboxExpanded=Previous->ToolboxExpanded;
                for(int32 I=0;I<SOdysseyToolboxWorkspace::Viewports;++I)HiddenTools[I]=Previous->HiddenTools[I];
                AnimationGraph->Select(Previous->AnimationGraph->Path);AnimationGraph->Enabled=Previous->AnimationGraph->Enabled;
                AnimationGraph->Parameters=Previous->AnimationGraph->Parameters;
            }
            if(!Appearance.IsValid())
            {
                Appearance=MakeShared<FOdysseyFaceAppearance>(MeshPath);
                FString SavedAppearance;
                if(MeshPath==TEXT("/MetaHumanCharacter/Face/SKM_Face.SKM_Face") && IFileManager::Get().FileSize(*AppearanceSettingsPath())<=65536 && FFileHelper::LoadFileToString(SavedAppearance,*AppearanceSettingsPath()))Appearance->ApplyJson(SavedAppearance);
            }
            FrameFile=InFrameFile.IsEmpty()?FPaths::ProjectSavedDir()/TEXT("OdysseyPreview/frame.json"):InFrameFile;
            IFileManager::Get().MakeDirectory(*FPaths::GetPath(FrameFile),true);
            Model=MakeShared<FFaceScene>(Appearance.ToSharedRef()); Status=Model->Status;
            AppliedHair=Appearance->HairPath;
            Inspector=MakeShared<FOdysseyFaceInspection>(Model->Face);
            PoseLibrary=MakeShared<FOdysseyFacePoseLibrary>(Model->SupportedControls);
            if(!Previous.IsValid())PoseLibrary->LoadDefaultBlinks();
            FString SavedInspection;FOdysseyFaceInspectionSettings InspectionSettings;
            if(IFileManager::Get().FileSize(*InspectionSettingsPath())<=4096 && FFileHelper::LoadFileToString(SavedInspection,*InspectionSettingsPath()) && InspectionSettings.ApplyJson(SavedInspection))Inspector->Apply(InspectionSettings);
            FString SavedSettings;
            FString SavedSpeech;
            if(IFileManager::Get().FileSize(*SpeechSettingsPath())<=4096&&FFileHelper::LoadFileToString(SavedSpeech,*SpeechSettingsPath()))SpeechBlend->ApplyJson(SavedSpeech);
            if(IFileManager::Get().FileSize(*SceneSettingsPath())<=4096 && FFileHelper::LoadFileToString(SavedSettings,*SceneSettingsPath()))Settings.ApplyJson(SavedSettings);
            if(Previous.IsValid()&&Model->SpeechReady)
            {
                Settings=Previous->Settings;SelectedLighting=Previous->SelectedLighting;SpeechBlend=Previous->SpeechBlend;GroupExpanded=Previous->GroupExpanded;
                PoseLibrary=Previous->PoseLibrary;PoseLibrary->Supported=Model->SupportedControls;
                SpeechFrame=Previous->SpeechFrame;
                for(const auto& Pair:SpeechFrame.Curves)if(Model->SupportedControls.Contains(Pair.Key))SpeechControls.Add(Pair);
                Subtitle=Previous->Subtitle;ShowSubtitles=Previous->ShowSubtitles;SubtitleRevision=Previous->SubtitleRevision;Recorder=Previous->Recorder;RecordingName=Previous->RecordingName;
                Session=Previous->Session;Position=Previous->Position;LastSequence=Previous->LastSequence;LastFrame=Previous->LastFrame;
                LinkCameras=Previous->LinkCameras;Inspector->Apply(Previous->Inspector->Settings);
            }
            if(Project)
            {
                ProjectFile=DocumentPath;ProjectStatus=TEXT("Loaded ")+Project->Name;CharacterName=Project->Name;CharacterPath=Project->CharacterAsset;
                ProjectSourceAudio=Project->SourceAudio;ProjectSourceCurves=Project->SourceCurves;
                Position=Project->Position;Settings.ApplyJson(Project->Scene);SelectedLighting=Project->LightingPreset;
                FOdysseyFaceInspectionSettings Inspect;Inspect.ApplyJson(Project->Inspection);Inspector->Apply(Inspect);
                PoseLibrary=MakeShared<FOdysseyFacePoseLibrary>(Model->SupportedControls);SpeechBlend=MakeShared<FOdysseySpeechBlend>();
                Project->Expression->Apply(*PoseLibrary,*SpeechBlend,Position,ProjectStatus);PoseLibrary->Seek(Project->ExpressionTime,Position);PoseLibrary->SetPlaying(false,Position);
                AnimationGraph=MakeShared<FOdysseyDNAAnimationGraph>();AnimationGraph->Select(Project->Expression->AnimationGraphPath);
                AnimationGraph->Enabled=Project->Expression->AnimationGraphEnabled;AnimationGraph->Parameters=Project->Expression->AnimationGraphParameters;
                AnimationPlayback=MakeShared<FOdysseyFacePoseLibrary>(Model->SupportedControls);FOdysseySpeechBlend ClipSpeech;
                Project->Recording->Apply(*AnimationPlayback,ClipSpeech,Position,ProjectStatus);AnimationPlayback->Seek(Project->RecordingTime,Position);AnimationPlayback->SetPlaying(false,Position);
                AnimationPath=Project->AnimationPath;PreviewAnimation=Project->PreviewAnimation;ShowSubtitles=Project->ShowSubtitles;
                Model->Appearance->DefaultBlinks=Project->Expression->DefaultBlinks;PoseLibrary->LoadDefaultBlinks();
                // A document resumes paused. Live input starts again only when a sender produces a new frame.
                SpeechFrame=FOdysseyFaceFrame();SpeechControls.Empty();Subtitle.Empty();
                const TSharedPtr<FJsonObject>* Controls=nullptr;
                if(Project->Workspace->TryGetObjectField(TEXT("SpeechControls"),Controls))for(const auto& Pair:(*Controls)->Values)
                {double Value;if(Pair.Value->TryGetNumber(Value)&&FMath::IsFinite(Value)&&Model->SupportedControls.Contains(FName(*Pair.Key)))SpeechControls.Add(FName(*Pair.Key),FMath::Clamp(float(Value),0.f,1.f));}
                SpeechFrame.Curves=SpeechControls;Project->Workspace->TryGetStringField(TEXT("Subtitle"),Subtitle);
                double Layout=0;if(Project->Workspace->TryGetNumberField(TEXT("ViewLayout"),Layout)&&Layout>=0&&Layout<=2)ViewLayout=int32(Layout);
                Project->Workspace->TryGetBoolField(TEXT("LinkCameras"),LinkCameras);
                ProjectStatus=TEXT("Loaded ")+Project->Name;AnimationStatus=TEXT("Project animation restored (paused)");
            }
            CharacterAssembly=MakeUnique<FOdysseyCharacterAssembly>(Model->Scene,Inspector->Scene,Model->Face);
            CharacterAssembly->ClothingFitBody=[Appearance]{return Appearance->ClothingFitBody();};
            PartsReady=CharacterAssembly->SetBody(Appearance->Body.Get())&&CharacterAssembly->SetClothing(Appearance->Parts.Clothing);
            CharacterAssembly->SetBodyVisible(Appearance->Parts.ShowBody);
            CharacterAssembly->Synchronize(Settings.ShadedLOD,Inspector->Settings.LOD);
            ToolboxBodies=BuildToolboxBodies();
            ShadedPanel=SNew(SVerticalBox)
                        +SVerticalBox::Slot().AutoHeight()[SNew(STextBlock).Text_Lambda([this]{return FText::FromString(Model->Appearance->Parts.ShowBody?TEXT("SHADED CHARACTER"):TEXT("SHADED HEAD"));})]
                        +SVerticalBox::Slot().FillHeight(1)[SNew(SOverlay)
                            +SOverlay::Slot()[SAssignNew(Shaded,SFaceViewport,Model.ToSharedRef(),false,&Model->Scene,TSharedPtr<FOdysseyFaceInspection>())]
                            +SOverlay::Slot()[SNew(SOdysseyCameraGuides).Bars_Lambda([this]{return Settings.CinematicBars;}).Grids_Lambda([this]{return Settings.SafeGrids;})]
                            +SOverlay::Slot().HAlign(HAlign_Left).VAlign(VAlign_Top).Padding(8)[Diagnostics(false)]
                            +SOverlay::Slot().HAlign(HAlign_Fill).VAlign(VAlign_Bottom).Padding(16,12,16,32)[SNew(SBorder).Padding(10).BorderBackgroundColor(FLinearColor(0,0,0,.8f))
                                .Visibility_Lambda([this]{return ShowSubtitles&&!Subtitle.IsEmpty()?EVisibility::HitTestInvisible:EVisibility::Collapsed;})
                                [SNew(STextBlock).Text_Lambda([this]{return FText::FromString(Subtitle);}).AutoWrapText(true).Justification(ETextJustify::Center).ColorAndOpacity(FLinearColor::White).Font(FCoreStyle::GetDefaultFontStyle("Regular",16))]]];
            WirePanel=SNew(SVerticalBox)
                        +SVerticalBox::Slot().AutoHeight()[SNew(STextBlock).Text(FText::FromString(TEXT("MESH / BONE WEIGHT INSPECTION")))]
                        +SVerticalBox::Slot().FillHeight(1)[SNew(SOverlay)+SOverlay::Slot()[SAssignNew(Wire,SFaceViewport,Model.ToSharedRef(),true,&Inspector->Scene,Inspector)]
                            +SOverlay::Slot()[SNew(SOdysseyCameraGuides).Bars_Lambda([this]{return Settings.CinematicBars;}).Grids_Lambda([this]{return Settings.SafeGrids;})]
                            +SOverlay::Slot().HAlign(HAlign_Left).VAlign(VAlign_Top).Padding(8)[Diagnostics(true)]];
            ToolboxBodies.Add(SNew(SVerticalBox)
                +SVerticalBox::Slot().AutoHeight()[ViewToolbar()]
                +SVerticalBox::Slot().FillHeight(1)[SNew(SOverlay)
                    +SOverlay::Slot()[SAssignNew(ViewsHost,SBox)]
                    +SOverlay::Slot().HAlign(HAlign_Right).VAlign(VAlign_Bottom).Padding(6)[ViewButtons()]]);
            SetViewLayout(ViewLayout);
            ChildSlot[SNew(SVerticalBox)
                +SVerticalBox::Slot().AutoHeight()[WorkspaceHeader()]
                +SVerticalBox::Slot().FillHeight(1)[SAssignNew(ToolboxHost,SBox)]
                +SVerticalBox::Slot().AutoHeight()[OdysseyDNAWorkbench::Panel(SNew(SHorizontalBox)
                    +SHorizontalBox::Slot().FillWidth(1).VAlign(VAlign_Center)[SNew(SVerticalBox)
                    +SVerticalBox::Slot().AutoHeight().Padding(8,0)[SNew(SHorizontalBox)
                        +SHorizontalBox::Slot().FillWidth(1)[SNew(STextBlock).ColorAndOpacity(OdysseyDNAWorkbench::Accent)
                            .OverflowPolicy(ETextOverflowPolicy::Ellipsis)
                            .Text_Lambda([this]{
                                const FString Mode=PoseLibrary->FollowSpeech?(PreviewAnimation?TEXT("Following take"):TEXT("Following LipSync")):TEXT("Independent");
                                const FString Layer=PoseLibrary->ActiveName.IsEmpty()?PoseLibrary->HeadMotion.Name:PoseLibrary->ActiveName;
                                return FText::FromString(Mode+TEXT("    /    ")+(Layer.IsEmpty()?TEXT("No layer"):Layer));})]
                        +SHorizontalBox::Slot().AutoWidth()[SNew(STextBlock).ColorAndOpacity(OdysseyDNAWorkbench::Muted)
                            .Text_Lambda([this]{return FText::FromString(FString::Printf(TEXT("%s    %s  %.3f s"),
                                PoseLibrary->ProtectSpeech?TEXT("Speech protected"):TEXT("Speech unlocked"),
                                PreviewAnimation&&AnimationPlayback?TEXT("Take"):TEXT("LipSync"),PreviewAnimation&&AnimationPlayback?AnimationPlayback->PoseTime:Position));})]]
                    +SVerticalBox::Slot().AutoHeight()[SNew(SOdysseyFacePoseTransport,PoseLibrary.ToSharedRef(),TFunction<double()>([this]{return PreviewAnimation&&AnimationPlayback?AnimationPlayback->PoseTime:Position;}),FSimpleDelegate::CreateSP(this,&SDualFacePreview::ApplyPose))
                    .ShowSubtitles_Lambda([this]{return ShowSubtitles;}).OnToggleSubtitles_Lambda([this]{ShowSubtitles=!ShowSubtitles;const auto Date=FDateTime::UtcNow();SubtitleRevision=FMath::Max(SubtitleRevision+1,double(Date.ToUnixTimestamp())*1000+Date.GetMillisecond());})]]
                    +SHorizontalBox::Slot().AutoWidth().VAlign(VAlign_Center)[SNew(SButton).ContentPadding(FMargin(12,7))
                        .ButtonColorAndOpacity(FLinearColor(.03f,.43f,.32f))
                        .ToolTipText(FText::FromString(TEXT("Open recording and playback controls.")))
                        .Text_Lambda([this]{return FText::FromString(Recorder->Recording||CameraRecorder.Recording?TEXT("Recording..."):TEXT("Record & review"));})
                        .OnClicked_Lambda([this]{OpenToolbox(Workspace::Takes);return FReply::Handled();})],FMargin(5,4))]];
            if(!Previous.IsValid())if(auto Owner=OwnerTab.Pin())
            {
                SAssignNew(Toolboxes,SOdysseyToolboxWorkspace,Owner.ToSharedRef(),ToolboxBodies);
                ToolboxHost->SetContent(Toolboxes.ToSharedRef());
            }
            Shaded->Camera->CameraInteraction=FSimpleDelegate::CreateSPLambda(this,[this]{Shaded->ActiveShot.Reset();});
            Wire->Camera->CameraInteraction=FSimpleDelegate::CreateSPLambda(this,[this]{UnlinkRight();Wire->ActiveShot.Reset();});
            ApplyScene();ApplyInspection();
            if(Previous.IsValid())RestoreCameraPreset();else FitStartupCameras();
            if(Previous.IsValid())
            {
                if(Previous->WardrobeWidget.IsValid())WardrobeWidget->RestoreCategories(Previous->WardrobeWidget->ExpandedCategories);
                for(bool Right:{false,true})
                {
                    auto From=Right?Previous->Wire:Previous->Shaded;auto To=Right?Wire:Shaded;
                    To->Camera->SetViewLocation(From->Camera->GetViewLocation());To->Camera->SetViewRotation(From->Camera->GetViewRotation());To->Camera->SetLookAtLocation(From->Camera->GetLookAtLocation());
                }
                InitialCameraFit=true;ApplyPose();
            }
            if(Appearance->Parts.ShowBody&&Previous.IsValid()&&(!Previous->Model->Appearance->Parts.ShowBody||Previous->Model->Appearance->Parts.Body!=Appearance->Parts.Body))FrameCharacter();
            if(Project)
            {
                for(bool Right:{false,true})
                {
                    auto Camera=(Right?Wire:Shaded)->Camera;const FString Prefix=Right?TEXT("Inspection"):TEXT("Shaded");FString Value;FVector Vector;FRotator Rotation;
                    if(Project->Workspace->TryGetStringField(Prefix+TEXT("Location"),Value)&&Vector.InitFromString(Value)&&!Vector.ContainsNaN())Camera->SetViewLocation(Vector);
                    if(Project->Workspace->TryGetStringField(Prefix+TEXT("Rotation"),Value)&&Rotation.InitFromString(Value)&&!Rotation.ContainsNaN())Camera->SetViewRotation(Rotation);
                    if(Project->Workspace->TryGetStringField(Prefix+TEXT("Target"),Value)&&Vector.InitFromString(Value)&&!Vector.ContainsNaN())Camera->SetLookAtLocation(Vector);
                }
                InitialCameraFit=true;ApplyPose();
            }
            RegisterActiveTimer(1.f/60.f,FWidgetActiveTimerDelegate::CreateLambda([](double,float){return EActiveTimerReturnType::Continue;}));
        }
        virtual void Tick(const FGeometry& Geometry,double Now,float Delta) override
        {
            SCompoundWidget::Tick(Geometry,Now,Delta);++PreviewTicks;
            if(ReloadQueued||ApplyingParts)return;
            Model->Appearance->Tick(Delta);
            if(!Model->Rigged && Model->Appearance->HasRig() && !Model->Appearance->Rigging())
            { if(Model->Appearance->RefreshHead())ReloadAppearance(Model->Appearance.ToSharedRef());return; }
            if(!InitialCameraFit && Shaded->Camera->Viewport && Shaded->Camera->Viewport->GetSizeXY().Y>0)
            {InitialCameraFit=true;FitStartupCameras();}
            // Unreal keeps horizontal FOV when a viewport grows. Preserve the
            // vertical framing around the existing orbit target across layouts.
            for(int32 I=0;I<2;++I)
            {
                if((Toolboxes&&!Toolboxes->IsOpen(SOdysseyToolboxWorkspace::Viewports))||(ViewLayout==1&&I==1)||(ViewLayout==2&&I==0))continue;
                auto Camera=(I==0?Shaded:Wire)->Camera;
                const FIntPoint Size=Camera->Viewport?Camera->Viewport->GetSizeXY():FIntPoint::ZeroValue;
                if(Size.X<=0||Size.Y<=0)continue;
                const double Aspect=Settings.CinematicBars?FMath::Max(2.39,double(Size.X)/Size.Y):double(Size.X)/Size.Y;
                if(ViewAspects[I]>0&&!FMath::IsNearlyEqual(Aspect,ViewAspects[I],.0001))
                {
                    const FVector Target=Camera->GetLookAtLocation();
                    Camera->SetViewLocation(Target+(Camera->GetViewLocation()-Target)*(Aspect/ViewAspects[I]));
                }
                ViewAspects[I]=Aspect;
            }
            if(LinkCameras && Shaded->Camera.IsValid() && Wire->Camera.IsValid())
            {
                const FVector Target=Shaded->Camera->GetLookAtLocation();
                const double Ratio=ViewAspects[0]>0&&ViewAspects[1]>0?ViewAspects[1]/ViewAspects[0]:1;
                if(Wire->ActiveShot!=Shaded->ActiveShot)Wire->ActiveShot=Shaded->ActiveShot;
                Wire->Camera->ViewFOV=Wire->Camera->FOVAngle=Shaded->Camera->ViewFOV;
                Wire->Camera->SetViewLocation(Target+(Shaded->Camera->GetViewLocation()-Target)*Ratio);
                Wire->Camera->SetViewRotation(Shaded->Camera->GetViewRotation());
                Wire->Camera->SetLookAtLocation(Shaded->Camera->GetLookAtLocation());
            }
            // The playback policy already caps the editor to TargetFPS. A second
            // wall-clock gate drops otherwise renderable frames during slider drags.
            // FPreviewScene does not tick captures itself. Populate the manual
            // skylight and process dirty captures from native lighting presets.
            Model->Scene.UpdateCaptureContents();
            const FString LayoutCommand=FrameFile+TEXT(".layout.json");
            if(IFileManager::Get().FileExists(*LayoutCommand))
            {
                FString Json,Section,Group;TSharedPtr<FJsonObject> Root;
                if(IFileManager::Get().FileSize(*LayoutCommand)<=1024&&FFileHelper::LoadFileToString(Json,*LayoutCommand)&&FJsonSerializer::Deserialize(TJsonReaderFactory<>::Create(Json),Root)&&Root.IsValid()&&Root->TryGetStringField(TEXT("Section"),Section))
                {
                    const TArray<FString> Names={TEXT("Character"),TEXT("Lighting"),TEXT("Animation"),TEXT("Expression"),TEXT("Mesh")};
                    if(Section==TEXT("Blends")||Section==TEXT("Curves")){Group=Section;Root->SetStringField(TEXT("Group"),Group);Section=TEXT("Expression");}
                    Root->TryGetStringField(TEXT("Group"),Group);
                    int32 Selected=Names.IndexOfByKey(Section);
                    if(Section==TEXT("Performance"))Selected=Workspace::Animation;
                    if(Section==TEXT("Graph")||Group==TEXT("Animation graph")){OpenToolbox(Workspace::GraphManager);Selected=INDEX_NONE;}
                    if(Section==TEXT("Tools")||Group==TEXT("MetaHuman Motion Capture"))Selected=Workspace::Tools;
                    if(Section==TEXT("Takes")||Group==TEXT("Record animation")||Group==TEXT("Play animation")||
                        Group==TEXT("Combined Animation")||Group==TEXT("Motion Capture Takes"))Selected=Workspace::Takes;
                    if(Selected!=INDEX_NONE)
                    {
                        const int32 PanelIndex=Selected==4?int32(Workspace::Lighting):Selected;
                        bool Reveal=true;Root->TryGetBoolField(TEXT("Expanded"),Reveal);
                        if(Reveal&&SidebarGroups.Contains(Group)&&(PanelIndex==Workspace::Lighting||PanelIndex==Workspace::Expression))
                        {
                            if(Group==TEXT("Speech transition curves")||Group==TEXT("Expression keyframe interpolation"))
                                SidebarGroups.FindChecked(TEXT("Curves"))->SetExpanded(true);
                            if(Group==TEXT("Camera Control Blending")||Group==TEXT("Eyes / eyebrows / eyelids / ears")||
                                Group==TEXT("Layer blending")||Group==TEXT("Speech blending"))
                                SidebarGroups.FindChecked(TEXT("Blends"))->SetExpanded(true);
                            FocusGroup(PanelIndex,Group);
                        }
                        else OpenToolbox(PanelIndex);
                    }
                    if(Selected==4)if(auto Area=SidebarGroups.Find(TEXT("LOD Manager")))(*Area)->SetExpanded(true);
                    bool Expanded=true;
                    Root->TryGetBoolField(TEXT("Expanded"),Expanded);
                    if(Root->TryGetStringField(TEXT("Group"),Group))
                        if(auto Area=SidebarGroups.Find(Group))(*Area)->SetExpanded(Expanded);
                }
                IFileManager::Get().Delete(*LayoutCommand);
            }
            const FString DNACommand=FrameFile+TEXT(".dna.json");
            if(IFileManager::Get().FileExists(*DNACommand))
            {
                FString Json,Action,Path,Name;TSharedPtr<FJsonObject> Root;
                const bool Valid=IFileManager::Get().FileSize(*DNACommand)<=4096&&FFileHelper::LoadFileToString(Json,*DNACommand)&&FJsonSerializer::Deserialize(TJsonReaderFactory<>::Create(Json),Root)&&Root.IsValid()&&Root->TryGetStringField(TEXT("Action"),Action);
                IFileManager::Get().Delete(*DNACommand);
                if(Valid)
                {
                    Root->TryGetStringField(TEXT("Path"),Path);Root->TryGetStringField(TEXT("Name"),Name);
                    if(Action==TEXT("inspectAssembly"))
                    {
                        auto Report=MakeShared<FJsonObject>();
                        for(TObjectIterator<USkinnedMeshComponent> It;It;++It)
                        {
                            if(It->GetWorld()!=Model->Scene.GetWorld()&&It->GetWorld()!=Inspector->Scene.GetWorld())continue;
                            auto* Mesh=Cast<USkeletalMesh>(It->GetSkinnedAsset());if(!Mesh||!Mesh->GetResourceForRendering()||Mesh->GetResourceForRendering()->LODRenderData.IsEmpty())continue;
                            auto Entry=MakeShared<FJsonObject>();Entry->SetStringField(TEXT("Asset"),Mesh->GetPathName());Entry->SetBoolField(TEXT("Visible"),It->IsVisible());
                            Entry->SetStringField(TEXT("Transform"),It->GetComponentTransform().ToString());Entry->SetStringField(TEXT("Bounds"),Mesh->GetBounds().ToString());
                            for(const TCHAR* Bone:{TEXT("spine_04"),TEXT("neck_01"),TEXT("head"),TEXT("FACIAL_C_Jaw")})Entry->SetStringField(Bone,It->GetBoneLocation(Bone).ToString());
                            const auto& LOD=Mesh->GetResourceForRendering()->LODRenderData[0];auto* Weights=It->GetSkinWeightBuffer(0);FBox Vertices(ForceInit);
                            if(Weights)for(uint32 I=0;I<LOD.GetNumVertices();++I)Vertices+=It->GetComponentTransform().TransformPosition(FVector(USkinnedMeshComponent::GetSkinnedVertexPosition(*It,I,LOD,*Weights)));
                            Entry->SetStringField(TEXT("SkinnedBounds"),Vertices.ToString());Report->SetObjectField(It->GetName(),Entry);
                        }
                        FString Text;FJsonSerializer::Serialize(Report,TJsonWriterFactory<>::Create(&Text));FFileHelper::SaveStringToFile(Text,*(FrameFile+TEXT(".assembly.json")));
                    }
                    else if(Action==TEXT("saveProject"))SaveProject(Path);
                    else if(Action==TEXT("openProject")){if(OpenProject(Path))return;}
                    else if(Action==TEXT("importAnimation"))
                    {
                        FString Destination,Audio;Root->TryGetStringField(TEXT("Destination"),Destination);Root->TryGetStringField(TEXT("Audio"),Audio);
                        if(Destination.IsEmpty())Destination=TEXT("/Game/OdysseyDNA/Imported");
                        if(OdysseyFacialAnimationImport::Import(Path,Model->Mesh->GetSkeleton(),Destination,Audio,AnimationStatus,&AnimationPath))
                        {ProjectSourceAudio=Audio;ProjectSourceCurves=Path;LoadAnimation();}
                    }
                    else if(Action==TEXT("saveExpression")){ProfileName=Name;SaveExpressionAsset();}
                    else if(Action==TEXT("applyExpression"))ApplyExpressionAsset(Path);
                    else if(Action==TEXT("playAnimation")){AnimationPath=Path;LoadAnimation();}
                    else if(Action==TEXT("stopAnimation")){PreviewAnimation=false;AnimationPlayback.Reset();AnimationStatus=TEXT("Desktop preview restored.");ApplyPose();}
                    else if(Action==TEXT("saveLoop")){LoopName=Name;SaveLoop();}
                    else if(Action==TEXT("createAnimationGraph")){if(auto* BP=FOdysseyDNAAnimationGraph::Create(Model->Mesh.Get(),Name,AnimationGraph->Status)){AnimationGraph->Select(BP->GetPathName());AnimationGraph->Enabled=true;ApplyPose();}}
                    else if(Action==TEXT("selectAnimationGraph")){if(AnimationGraph->Select(Path)){AnimationGraph->Enabled=true;ApplyPose();}}
                    else if(Action==TEXT("openAnimationGraph"))AnimationGraph->OpenEditor();
                    else if(Action==TEXT("bypassAnimationGraph")){AnimationGraph->Enabled=false;ApplyPose();}
                    else if(Action==TEXT("graphParameter")){double V=0;if(!Name.IsEmpty()&&Name.Len()<=128&&Root->TryGetNumberField(TEXT("Value"),V)&&FMath::IsFinite(V)&&V>=0&&V<=4){AnimationGraph->Parameters.Add(FName(*Name),V);ApplyPose();}}
                    else if(Action==TEXT("bakeAnimationGraph")&&AnimationPlayback)AnimationGraph->BakeRecording(Model->Mesh.Get(),SpeechFrame.Character,*AnimationPlayback,*PoseLibrary,Name);
                    else if(Action==TEXT("webcamRefresh")&&!CameraRecorder.Recording&&!VideoTakeArmed)Webcam->RefreshDevices();
                    else if(Action==TEXT("webcamSelect")&&!CameraRecorder.Recording&&!VideoTakeArmed){for(const auto& Device:Webcam->Devices)if(Device->Name==Name){Webcam->SelectDevice(Device);break;}}
                    else if(Action==TEXT("testWebcamProfile")&&MeasureLive&&!Webcam->Running()&&!CameraRecorder.Recording)
                    {
                        for(const auto& Profile:Webcam->Profiles)
                            if(Profile->Label.StartsWith(Name+TEXT("  /"))){Webcam->SelectProfile(Profile);break;}
                    }
                    else if(Action==TEXT("webcamFormat")&&!CameraRecorder.Recording&&!VideoTakeArmed&&!Webcam->Running()&&!Webcam->Probing){double Track=0,Format=0;if(Root->TryGetNumberField(TEXT("Track"),Track)&&Root->TryGetNumberField(TEXT("Format"),Format))for(const auto& Option:Webcam->Formats)if(Option->Track==Track&&Option->Format==Format){Webcam->Format=Option;break;}}
                    else if(Action==TEXT("webcamStart")&&!CameraRecorder.Recording&&!VideoTakeArmed){if(Webcam->Start())WebcamStarted(Webcam->Subject);}
                    else if(Action==TEXT("webcamStop")){FName Subject=Webcam->Subject;Webcam->Stop();WebcamStopped(Subject);}
                    else if(FParse::Param(FCommandLine::Get(),TEXT("OdysseyCaptureTest"))&&!CameraRecorder.Recording&&!VideoTakeArmed
                        &&(Action.StartsWith(TEXT("testDesktop"))||Action.StartsWith(TEXT("testVideo"))))
                    {
                        const bool Desktop=Action.StartsWith(TEXT("testDesktop"));
                        auto Input=Desktop?DesktopPerformance:VideoPerformance;
                        if(Action==TEXT("testVideoMute"))Input->SetAudioEnabled(false);
                        else if(Action==TEXT("testVideoUnmute"))Input->SetAudioEnabled(true);
                        else if(Action.EndsWith(TEXT("Stop")))
                        {
                            const FName Prior=Input->Subject;
                            Input->Stop();WebcamStopped(Prior);
                        }
                        else if(!Input->Running())
                        {
                            if(Action==TEXT("testDesktopSelect"))
                            {
                                for(const auto& Display:FOdysseyVideoInput::Displays())if(Display->Device==Name)
                                {
                                    Input->Config.DisplayDevice=Name;Input->PrepareSolver();break;
                                }
                            }
                            else if(Action==TEXT("testVideoOpen"))Input->OpenFile(Name);
                            else if(Action==TEXT("testDesktopStart")||Action==TEXT("testVideoStart"))
                            {
                                if(!Desktop)
                                {
                                    Root->TryGetNumberField(TEXT("In"),Input->Config.InSeconds);
                                    Root->TryGetNumberField(TEXT("Out"),Input->Config.OutSeconds);
                                }
                                if(Input->Start())WebcamStarted(Input->Subject);
                            }
                        }
                    }
                    else if(Action==TEXT("webcamCalibrate"))Webcam->CalibrateHead();
                    else if(Action==TEXT("saveCharacter")){CharacterName=Name;SaveCharacterAsset();}
                    else if(Action==TEXT("applyCharacter")){if(ApplyCharacterAsset(Path))return;}
                    else if(Action==TEXT("openToolbox")||Action==TEXT("closeToolbox"))
                    {
                        for(int32 I=0;I<SOdysseyToolboxWorkspace::Count;++I)if(Name==Workspace::Label(I)||Name==Workspace::LegacyLabel(I))
                        {if(Action==TEXT("openToolbox"))OpenToolbox(I);else if(Toolboxes)Toolboxes->Close(I);}
                    }
                    else if(Action==TEXT("resetToolboxes"))ResetWorkspace();
                    else if(Action==TEXT("toggleStats"))ShowStats=!ShowStats;
                    else if(Action==TEXT("collapseToolbox"))SetToolboxExpanded(false);
                    else if(Action==TEXT("expandToolbox"))SetToolboxExpanded(true);
                    else if(Action==TEXT("split"))SetViewLayout(0);
                    else if(Action==TEXT("shaded"))SetViewLayout(1);
                    else if(Action==TEXT("mesh"))SetViewLayout(2);
                }
            }
            const FString IncomingCommand=FrameFile+TEXT(".incoming.json");
            if(IFileManager::Get().FileExists(*IncomingCommand))
            {
                FString Patch;if(IFileManager::Get().FileSize(*IncomingCommand)<=16384&&FFileHelper::LoadFileToString(Patch,*IncomingCommand)&&PoseLibrary->Incoming.ApplyJson(Patch)){IncomingStatus.Empty();ApplyPose();}else IncomingStatus=TEXT("Invalid incoming tuning patch.");
                IFileManager::Get().Delete(*IncomingCommand);
            }
            const FString SpeechCommand=FrameFile+TEXT(".speech.json");
            if(IFileManager::Get().FileExists(*SpeechCommand))
            {
                FString Patch;
                if(IFileManager::Get().FileSize(*SpeechCommand)<=4096&&FFileHelper::LoadFileToString(Patch,*SpeechCommand)&&SpeechBlend->ApplyJson(Patch)){SceneStatus.Empty();ApplyPose();}
                else SceneStatus=TEXT("Rejected speech blending settings");
                IFileManager::Get().Delete(*SpeechCommand);
            }
            const FString CameraFile=FrameFile+TEXT(".camera.json");
            if(IFileManager::Get().FileExists(*CameraFile))
            {
                FString Json,Action;TSharedPtr<FJsonObject> Root;
                if(IFileManager::Get().FileSize(*CameraFile)>1024||!FFileHelper::LoadFileToString(Json,*CameraFile)||!FJsonSerializer::Deserialize(TJsonReaderFactory<>::Create(Json),Root)||!Root.IsValid()||!Root->TryGetStringField(TEXT("Action"),Action)||!CameraCommand(Action))SceneStatus=TEXT("Rejected camera command");
                IFileManager::Get().Delete(*CameraFile);
            }
            const FString InspectionCommand=FrameFile+TEXT(".inspection.json");
            if(IFileManager::Get().FileExists(*InspectionCommand))
            {
                FString Patch;auto Next=Inspector->Settings;
                if(IFileManager::Get().FileSize(*InspectionCommand)<=4096 && FFileHelper::LoadFileToString(Patch,*InspectionCommand) && Next.ApplyJson(Patch) && Inspector->Apply(Next)){SceneStatus.Empty();ApplyInspection();}
                else SceneStatus=TEXT("Rejected invalid inspection settings");
                IFileManager::Get().Delete(*InspectionCommand);
            }
            const FString AppearanceCommand=FrameFile+TEXT(".appearance.json");
            if(IFileManager::Get().FileExists(*AppearanceCommand))
            {
                FString Patch;FOdysseyFaceAppearance Candidate(Model->Appearance->HeadPath);Candidate.ApplyJson(Model->Appearance->ToJson());
                const bool Valid=IFileManager::Get().FileSize(*AppearanceCommand)<=65536 && FFileHelper::LoadFileToString(Patch,*AppearanceCommand) && Candidate.ApplyJson(Patch);
                IFileManager::Get().Delete(*AppearanceCommand);
                if(Valid)
                {
                    if(Candidate.HeadPath!=Model->Appearance->HeadPath||Model->Appearance->NeedsBodyRebuild(Candidate.Parts))
                    {
                        TGuardValue<bool> Guard(ApplyingParts,true);auto Next=MakeShared<FOdysseyFaceAppearance>(Candidate.HeadPath);Next->ApplyJson(Candidate.ToJson());
                        if(Next->Load())ReloadAppearance(Next);else Model->Appearance->Status=Next->Status;return;
                    }
                    if(!ApplyParts(Candidate.Parts))return;
                    if(Candidate.SkinPath!=Model->Appearance->SkinPath)Model->Appearance->SetSkin(Candidate.SkinPath);
                    Model->Appearance->Details=Candidate.Details;Model->Appearance->DefaultBlinks=Candidate.DefaultBlinks;Model->Appearance->MaterialScalars=Candidate.MaterialScalars;Model->Appearance->MaterialColors=Candidate.MaterialColors;Model->Appearance->ApplyMaterialOverrides();
                    Model->Appearance->Dimensions=Candidate.Dimensions;Model->Appearance->HairPath=Candidate.HairPath;ApplyAppearance();
                }
                else Model->Appearance->Status=TEXT("Invalid appearance settings; preview unchanged.");
            }
            const FString LightingCommand=FrameFile+TEXT(".lighting.json");
            if(IFileManager::Get().FileExists(*LightingCommand))
            {
                FString Json,Action,Name;TSharedPtr<FJsonObject> Root;
                if(IFileManager::Get().FileSize(*LightingCommand)<=1024&&FFileHelper::LoadFileToString(Json,*LightingCommand)&&FJsonSerializer::Deserialize(TJsonReaderFactory<>::Create(Json),Root)&&Root.IsValid()&&Root->TryGetStringField(TEXT("Action"),Action)&&Root->TryGetStringField(TEXT("Name"),Name))
                {if(Action==TEXT("select"))SelectEnvironment(Name);else if(Action==TEXT("save")){CustomLightingName=Name;SaveLightingPreset();}}
                IFileManager::Get().Delete(*LightingCommand);
            }
            const FString SceneCommand=FrameFile+TEXT(".scene.json");
            if(IFileManager::Get().FileExists(*SceneCommand))
            {
                FString Patch;const float PriorAngle=Settings.ViewAngle;const FString PriorPreset=Settings.CameraPreset;const bool PriorBars=Settings.CinematicBars;auto NextScene=Settings;
                if(IFileManager::Get().FileSize(*SceneCommand)<=4096 && FFileHelper::LoadFileToString(Patch,*SceneCommand) && NextScene.ApplyJson(Patch))
                {SceneStatus.Empty();if(NextScene.Environment!=Settings.Environment){SelectEnvironment(NextScene.Environment);Settings.ApplyJson(Patch);}else Settings=NextScene;ApplyScene();if(Settings.CameraPreset!=PriorPreset||Settings.CinematicBars!=PriorBars)RestoreCameraPreset();else if(Settings.ViewAngle!=PriorAngle)SetAngle(Settings.ViewAngle);}
                else SceneStatus=TEXT("Rejected invalid scene settings");
                IFileManager::Get().Delete(*SceneCommand);
            }
            if(!Model->Face) Status=Model->Status;
            FString Json;bool FrameChanged=false;
            const bool FromMemory=LiveFrames.Read(Json);
            if(Model->Face && (FromMemory||((!LiveFrames.Active()||Now-LastFrame>.25)&&
                IFileManager::Get().FileSize(*FrameFile)<=262144&&FFileHelper::LoadFileToString(Json,*FrameFile))))
            {
                FOdysseyFaceFrame Frame;
                if(FOdysseyFaceFrame::Parse(Json,Frame)&&(!FromMemory||Frame.Session==Session))
                {
                    const bool ResumeStream=OdysseyLipSyncStream::ShouldResume(Frame,Session,SpeechFrame.Seconds);
                    if(Frame.Session!=Session) {Session=Frame.Session;LastSequence=-1;SubtitleRevision=0;}
                    if(!FromMemory){
                        if(Frame.SharedFrames)LiveFrames.Connect(Frame.Session);
                        else LiveFrames.Reset();
                    }
                    if(Frame.Sequence>LastSequence)
                    {
                        TMap<FName,float> Controls;int32 Unknown=0;
                        for(const auto& Pair:Frame.Curves)
                            if(Model->SupportedControls.Contains(Pair.Key))Controls.Add(Pair);else if(!Pair.Key.ToString().StartsWith(TEXT("ODYSSEY_head_")))++Unknown;
                        if(Frame.HasSubtitleState&&Frame.SubtitleRevision>=SubtitleRevision){ShowSubtitles=Frame.ShowSubtitles;SubtitleRevision=Frame.SubtitleRevision;}
                        SpeechControls=MoveTemp(Controls);Subtitle=Frame.Subtitle;Position=Frame.Seconds;FrameChanged=true;LastSequence=Frame.Sequence;LastFrame=Now;
                        SpeechFrame=MoveTemp(Frame);
                        if(ResumeStream&&PreviewAnimation)ResumeLipSyncStream();
                        Status=FString::Printf(TEXT("%s | %.3f s | %d controls | %d unsupported"),Frame.Active?TEXT("Connected"):TEXT("Desktop disconnected"),Position,SpeechControls.Num(),Unknown);
                        Shaded->Invalidate();Wire->Invalidate();
                    }
                }
                else Status=TEXT("Rejected malformed frame; holding previous pose.");
            }
            // Camera polling below must come before rig evaluation. Evaluate the
            // combined layers only once when both streams update on this tick.
            const bool LayersChanged=FrameChanged||PreviewAnimation||PoseLibrary->Active||
                (Model->Appearance->DefaultBlinks&&PoseLibrary->DefaultBlinkDuration>0);
            const FString PoseCommand=FrameFile+TEXT(".pose.json");
            if(IFileManager::Get().FileExists(*PoseCommand))
            {
                FString Patch;TSharedPtr<FJsonObject> Root;FString Action,Path,Name;
                if(IFileManager::Get().FileSize(*PoseCommand)<=4096 && FFileHelper::LoadFileToString(Patch,*PoseCommand)
                    && FJsonSerializer::Deserialize(TJsonReaderFactory<>::Create(Patch),Root)&&Root.IsValid()&&Root->TryGetStringField(TEXT("Action"),Action))
                {
                    double SeekSeconds=0,Weight=0;bool Flag=false;FString Mode,Region;Root->TryGetStringField(TEXT("Region"),Region);
                    if(Action==TEXT("blend")&&Root->TryGetStringField(TEXT("Mode"),Mode))
                    {
                        if(Mode==TEXT("Blend"))PoseLibrary->BlendMode=EOdysseyFaceBlendMode::Blend;
                        else if(Mode==TEXT("Add"))PoseLibrary->BlendMode=EOdysseyFaceBlendMode::Add;
                        else if(Mode==TEXT("Multiply"))PoseLibrary->BlendMode=EOdysseyFaceBlendMode::Multiply;
                    }
                    else if(Action==TEXT("weight")&&Root->TryGetNumberField(TEXT("Value"),Weight)&&FMath::IsFinite(Weight)&&Weight>=0&&Weight<=1)PoseLibrary->Intensity=static_cast<float>(Weight);
                    else if(Action==TEXT("headWeight")&&Root->TryGetNumberField(TEXT("Value"),Weight)&&FMath::IsFinite(Weight)&&Weight>=0&&Weight<=1){PoseLibrary->HeadWeight=static_cast<float>(Weight);ApplyPose();}
                    else if(Action==TEXT("headEnabled")&&Root->TryGetBoolField(TEXT("Enabled"),Flag)){PoseLibrary->HeadEnabled=Flag;ApplyPose();}
                    else if(Action==TEXT("autoHead")&&Root->TryGetBoolField(TEXT("Enabled"),Flag))PoseLibrary->AutoHeadMotion=Flag;
                    else if(Action==TEXT("clearPose")){PoseLibrary->ClearPose();ApplyPose();}
                    else if(Action==TEXT("clearLoops")){PoseLibrary->ClearLoops();ApplyPose();}
                    else if(Action==TEXT("clearHead")){PoseLibrary->ClearHead();ApplyPose();}
                    else if(Action==TEXT("clearRegion")&&PoseLibrary->Regions.Contains(Region)){PoseLibrary->ClearRegion(Region);ApplyPose();}
                    else if(Action==TEXT("regionWeight")&&PoseLibrary->Regions.Contains(Region)&&Root->TryGetNumberField(TEXT("Value"),Weight)&&FMath::IsFinite(Weight)&&Weight>=0&&Weight<=1){PoseLibrary->Regions.FindChecked(Region).Weight=Weight;ApplyPose();}
                    else if(Action==TEXT("protection")&&Root->TryGetNumberField(TEXT("Value"),Weight)&&FMath::IsFinite(Weight)&&Weight>=0&&Weight<=1){PoseLibrary->SpeechProtection=Weight;ApplyPose();}
                    else if(Action==TEXT("play"))PoseLibrary->SetPlaying(true,Position);
                    else if(Action==TEXT("pause"))PoseLibrary->SetPlaying(false,Position);
                    else if(Action==TEXT("stop")){PoseLibrary->SetPlaying(false,Position);PoseLibrary->Seek(0,Position);}
                    else if(Action==TEXT("restart")){PoseLibrary->Seek(0,Position);PoseLibrary->SetPlaying(true,Position);}
                    else if(Action==TEXT("seek")&&Root->TryGetNumberField(TEXT("Seconds"),SeekSeconds))PoseLibrary->Seek(SeekSeconds,Position);
                    else if(Action==TEXT("follow")&&Root->TryGetBoolField(TEXT("Enabled"),Flag))PoseLibrary->SetFollowSpeech(Flag,Position);
                    else if(Action==TEXT("loop")&&Root->TryGetBoolField(TEXT("Enabled"),Flag))PoseLibrary->SetLoop(Flag,Position);
                    else if(Action==TEXT("clear")){PoseLibrary->Clear();ApplyPose();}
                    else if(Action==TEXT("refresh"))PoseBrowser->Refresh();
                    else if((Action==TEXT("select")||Action==TEXT("selectHead"))&&Root->TryGetStringField(TEXT("Path"),Path))
                    {
                        if(!Region.IsEmpty())for(auto Entry:PoseLibrary->Standard)if(Entry->Kind==TEXT("RegionGroup")&&Entry->Region==Region)PoseLibrary->Expand(*Entry);
                        TFunction<bool(const TArray<TSharedPtr<FOdysseyFacePoseEntry>>&)> Find;
                        Find=[&](const TArray<TSharedPtr<FOdysseyFacePoseEntry>>& Entries)
                        {for(auto Entry:Entries){if(Entry->Path==Path&&Entry->Region==Region&&(Action!=TEXT("selectHead")||Entry->Kind==TEXT("HeadMotion"))){if(PoseLibrary->Select(*Entry,Position))ApplyPose();return true;}if(Find(Entry->Children))return true;}return false;};
                        if(!Find(PoseLibrary->Standard)&&!Find(PoseLibrary->Packs)&&!Find(PoseLibrary->Custom))PoseLibrary->Status=TEXT("Pose asset is not in the discovered library.");
                    }
                    else if(Action==TEXT("save")&&Root->TryGetStringField(TEXT("Name"),Name)){if(PoseLibrary->SaveCurrent(Name,PoseLibrary->LastEvaluated))PoseBrowser->Refresh();}
                }
                IFileManager::Get().Delete(*PoseCommand);
            }
            const FString HoverCommand=FrameFile+TEXT(".hover.json");
            if(IFileManager::Get().FileExists(*HoverCommand))
            {
                FString Patch;TSharedPtr<FJsonObject> Root;double X=0,Y=0;bool Leave=false;
                if(IFileManager::Get().FileSize(*HoverCommand)<=1024 && FFileHelper::LoadFileToString(Patch,*HoverCommand)
                    && FJsonSerializer::Deserialize(TJsonReaderFactory<>::Create(Patch),Root)&&Root.IsValid())
                {
                    if(Root->TryGetBoolField(TEXT("Leave"),Leave)&&Leave){Wire->Camera->PointerInside=false;Inspector->SetHover(INDEX_NONE);}
                    else if(Root->TryGetNumberField(TEXT("X"),X)&&Root->TryGetNumberField(TEXT("Y"),Y)&&FMath::IsFinite(X)&&FMath::IsFinite(Y)&&X>=0&&X<1&&Y>=0&&Y<1&&Wire->Camera->Viewport)
                    {
                        const auto Size=Wire->Camera->Viewport->GetSizeXY();
                        Wire->Camera->Pointer=FIntPoint(static_cast<int32>(X*Size.X),static_cast<int32>(Y*Size.Y));
                        Wire->Camera->PointerInside=true;Wire->Camera->PickAt(Wire->Camera->Pointer.X,Wire->Camera->Pointer.Y);
                    }
                }
                IFileManager::Get().Delete(*HoverCommand);
            }
            if(IFileManager::Get().FileExists(*(FrameFile+TEXT(".capture"))))
            {
                FString CaptureTarget;if(IFileManager::Get().FileSize(*(FrameFile+TEXT(".capture")))<=128)FFileHelper::LoadFileToString(CaptureTarget,*(FrameFile+TEXT(".capture")));
                IFileManager::Get().Delete(*(FrameFile+TEXT(".capture")));
                auto Window=FSlateApplication::Get().FindWidgetWindow(AsShared());
                if(CaptureTarget.TrimStartAndEnd()==TEXT("AnimationGraph"))
                {
                    Window=AnimationGraph->EditorWindow();
                }
                TArray<FColor> Pixels;FIntVector Size(0,0,0);
                if(Window.IsValid() && FSlateApplication::Get().TakeScreenshot(Window.ToSharedRef(),Pixels,Size) && Size.X>0 && Size.Y>0)
                {
                    TArray64<uint8> Png;FImageUtils::PNGCompressImageArray(Size.X,Size.Y,Pixels,Png);
                    FFileHelper::SaveArrayToFile(Png,*(FrameFile+TEXT(".png")));
                }
            }
            const FName PreviousWebcam=Webcam->Subject;
            Webcam->Tick();
            if(!PreviousWebcam.IsNone()&&!Webcam->Running())WebcamStopped(PreviousWebcam);
            const FName DesktopSubject=DesktopPerformance->Subject;DesktopPerformance->Tick();
            if(!DesktopSubject.IsNone()&&!DesktopPerformance->Running())WebcamStopped(DesktopSubject);
            const FName VideoSubject=VideoPerformance->Subject;VideoPerformance->Tick();
            if(!VideoSubject.IsNone()&&!VideoPerformance->Running())WebcamStopped(VideoSubject);
            UpdateNeckMode();
            const bool WasCameraReady=CameraCapture.Ready;CameraCapture.Poll(Model->SupportedControls);
            const bool IsDesktop=CameraCapture.Enabled&&!DesktopPerformance->Subject.IsNone()&&CameraCapture.Subject==DesktopPerformance->Subject;
            const bool IsWebcam=CameraCapture.Enabled&&!Webcam->Subject.IsNone()&&CameraCapture.Subject==Webcam->Subject;
            if((IsDesktop&&!DesktopPerformance->Tracking())||(IsWebcam&&!Webcam->Tracking()))
            {
                CameraCapture.Ready=false;CameraCapture.Values.Reset();CameraCapture.Head={};
                CameraCapture.Status=IsDesktop?DesktopPerformance->LiveStatus():Webcam->LiveStatus();
            }
            const double LiveNow=FPlatformTime::Seconds();
            UpdateLiveResolution(IsDesktop||IsWebcam,LiveNow);
            if((IsDesktop||IsWebcam)&&SmoothLiveMotion)LiveTimeline.Update(CameraCapture,LiveNow);
            else if(!LiveTimeline.Subject.IsNone())LiveTimeline={};
            if(MeasureLive)
            {
                if(IsDesktop||IsWebcam)LiveMeasurement.Add(LiveNow,Shaded->Camera->TotalDraws,CameraCapture);
                else LiveMeasurement.Finish();
            }
            if(VideoPerformance->Config.AudioClock)VideoPerformance->Synchronize(CameraCapture,Shaded->Camera->TotalDraws);
            else if(!VideoPerformance->Subject.IsNone()&&CameraCapture.Subject==VideoPerformance->Subject&&!VideoPerformance->Tracking())
            {CameraCapture.Ready=false;CameraCapture.Values.Empty();CameraCapture.Head=FOdysseyCameraHeadPose();CameraCapture.Status=VideoPerformance->LiveStatus();}
            if(VideoTakeArmed&&CameraCapture.Subject==VideoPerformance->Subject&&CameraCapture.Ready
                &&(!CameraCapture.SelectedValues().IsEmpty()||CameraCapture.HasHeadRotation()||CameraCapture.HasHeadPosition()))
            {
                VideoTakeArmed=false;CameraRecordingRotation=CameraCapture.HasHeadRotation();CameraRecordingPosition=CameraCapture.HasHeadPosition();
                CameraRecorder.Start(Model->Mesh->GetSkeleton(),Model->AssetPath);
            }
            if(CameraCapture.Ready||WasCameraReady||LayersChanged||AnimationGraph->Enabled)ApplyPose();
            if(CameraRecorder.Recording){
                if(!CameraCapture.Ready||(CameraRecordingRotation&&!CameraCapture.HasHeadRotation())||(CameraRecordingPosition&&!CameraCapture.HasHeadPosition())){CameraRecorder.Stop();CameraRecorder.Status=TEXT("Camera face or head tracking stopped; partial take retained.");}
                else CameraRecorder.Append(CameraCapture.Subject==VideoPerformance->Subject?CameraCapture.SampleSeconds:FPlatformTime::Seconds(),Model->AssetPath,CameraCapture.SelectedValues(),CameraCapture.SelectedHead(Model->Mesh->GetRefSkeleton()));
            }
            if(Recorder->Recording&&Model->Face)
            {
                TMap<FName,FTransform> Head;const auto& Bones=Model->Face->GetBoneSpaceTransforms();const auto& Reference=Model->Mesh->GetRefSkeleton();
                for(int32 Bone=0;Bone<Reference.GetNum()&&Bone<Bones.Num();++Bone)if(FOdysseyHeadMotion::IsHeadBone(Reference.GetBoneName(Bone)))Head.Add(Reference.GetBoneName(Bone),Bones[Bone]);
                Recorder->Append(Now,Model->AssetPath,ReturnedControls,Head);
            }
            if(LastFrame>0 && Now-LastFrame>2) {Status=TEXT("Desktop stream paused or disconnected; holding last received pose.");Subtitle.Empty();}
            // The preview already runs at the selected 30/60 Hz. A second
            // wall-clock gate drops alternating ticks under ordinary jitter.
            const bool CanReturn=!FrameFile.IsEmpty()&&!Session.IsEmpty()&&
                (PreviewAnimation||(SpeechFrame.Active&&Now-LastFrame<=.25));
            if(CanReturn&&!LiveFrames.Active()&&FeedbackWrite.IsValid()&&!FeedbackWrite.IsReady())++FeedbackBusyTicks;
            else if(CanReturn)
            {
                TSharedPtr<FJsonObject> Motion;
                if(SpeechFrame.ReturnMotion&&Model->Face)
                    Motion=FOdysseyFaceFeedback::Motion(Model->Mesh->GetRefSkeleton(),Model->Face->GetBoneSpaceTransforms());
                const FString FeedbackJson=FOdysseyFaceFeedback::Write(Session,FeedbackStream,++FeedbackSequence,Now,Position,Model->AssetPath,PoseLibrary->ActiveName,ReturnedControls,ShowSubtitles,SubtitleRevision,LastSequence,Motion,&ReturnCount);
                if(!FeedbackJson.IsEmpty())
                {
                    ReturnTime=Now;
                    HasMotionReturn=Motion.IsValid();
                    LiveFrames.Publish(FeedbackJson);
                    if((!LiveFrames.Active()||Now-LastFeedbackFile>=1.)&&(!FeedbackWrite.IsValid()||FeedbackWrite.IsReady()))
                    {
                        LastFeedbackFile=Now;
                        const FString Target=FrameFile+TEXT(".feedback.json");
                        FeedbackWrite=Async(EAsyncExecution::ThreadPool,[Target,FeedbackJson](){
                            const FString Temporary=Target+TEXT(".tmp");
                            return FFileHelper::SaveStringToFile(FeedbackJson,*Temporary,FFileHelper::EEncodingOptions::ForceUTF8WithoutBOM)
                                &&IFileManager::Get().Move(*Target,*Temporary,true,true,false,true);
                        });
                    }
                }
            }
            if(Now-LastStatus>1 && !FrameFile.IsEmpty()&&(!StatusWrite.IsValid()||StatusWrite.IsReady()))
            {
                LastStatus=Now;ProcessBytes=FPlatformMemory::GetStats().UsedPhysical;
                auto Reply=MakeShared<FJsonObject>(); Reply->SetStringField(TEXT("Status"),Status);Reply->SetNumberField(TEXT("Sequence"),LastSequence);Reply->SetNumberField(TEXT("Seconds"),Position);
                Reply->SetBoolField(TEXT("LipSyncStreamingActive"),LipSyncStreamingActive());
                Reply->SetBoolField(TEXT("UnrealHasFocus"),FApp::HasFocus());Reply->SetNumberField(TEXT("PreviewTicks"),static_cast<double>(PreviewTicks));
                Reply->SetBoolField(TEXT("SharedFrames"),LiveFrames.Active());
                Reply->SetNumberField(TEXT("FeedbackSequence"),static_cast<double>(FeedbackSequence));
                Reply->SetNumberField(TEXT("SampleTime"),Now);
                Reply->SetNumberField(TEXT("FeedbackBusyTicks"),static_cast<double>(FeedbackBusyTicks));
                Reply->SetNumberField(TEXT("ShadedDraws"),static_cast<double>(Shaded->Camera->TotalDraws));
                Reply->SetStringField(TEXT("Subtitle"),Subtitle); Reply->SetBoolField(TEXT("ShowSubtitles"),ShowSubtitles);
                Reply->SetBoolField(TEXT("BodyEnabled"),CharacterAssembly->IsBodyVisible());Reply->SetBoolField(TEXT("BodyPrepared"),CharacterAssembly->Body()!=nullptr);Reply->SetStringField(TEXT("BodyCache"),Model->Appearance->BodyCachePath);Reply->SetBoolField(TEXT("BodyCacheHit"),Model->Appearance->BodyCacheHit);Reply->SetStringField(TEXT("BodyCacheStatus"),Model->Appearance->BodyCacheStatus);Reply->SetNumberField(TEXT("CharacterInstance"),Model->Face->GetUniqueID());Reply->SetNumberField(TEXT("ClothingCount"),CharacterAssembly->ClothingCount());Reply->SetStringField(TEXT("AssemblyStatus"),CharacterAssembly->Status);
                if(CharacterAssembly->Body())Reply->SetNumberField(TEXT("NeckJointError"),FVector::Distance(CharacterAssembly->Body()->GetBoneLocation(TEXT("neck_01")),Model->Face->GetBoneLocation(TEXT("neck_01"))));
                Reply->SetStringField(TEXT("Mesh"),Model->AssetPath); Reply->SetBoolField(TEXT("Rigged"),Model->Rigged); Reply->SetBoolField(TEXT("HairReady"),Model->Appearance->HairReady()); Reply->SetBoolField(TEXT("GroomsReady"),Model->Appearance->GroomsReady()); Reply->SetNumberField(TEXT("GroomCount"),Model->Appearance->GroomCount()); Reply->SetBoolField(TEXT("ReadyForPlayback"),Model->SpeechReady && (Model->Appearance->HairPath.IsEmpty() || Model->Appearance->HairReady())); Reply->SetBoolField(TEXT("MappedSpeech"),Model->Driver->Mapped); Reply->SetNumberField(TEXT("MappedBones"),Model->Driver->MappedBones); Reply->SetStringField(TEXT("SpeechDriver"),Model->Driver->Status); Reply->SetStringField(TEXT("Appearance"),Model->Appearance->ToJson()); Reply->SetStringField(TEXT("AppearanceStatus"),Model->Appearance->Status); Reply->SetNumberField(TEXT("Bones"),Model->Face ? Model->Face->GetNumBones() : 0);
                Reply->SetStringField(TEXT("ProjectFile"),ProjectFile);Reply->SetStringField(TEXT("ProjectStatus"),ProjectStatus);
                Reply->SetStringField(TEXT("AnimationPath"),AnimationPath);Reply->SetNumberField(TEXT("ProjectCurveCount"),AnimationPlayback?AnimationPlayback->Curves.Num():0);
                Reply->SetStringField(TEXT("SceneSettings"),Settings.ToJson());Reply->SetStringField(TEXT("LightingPreset"),SelectedLighting);Reply->SetStringField(TEXT("LightingStatus"),SceneStatus);Reply->SetStringField(TEXT("KeyLight"),Environment.KeyDescription());Reply->SetNumberField(TEXT("ActualKeyIntensity"),Environment.KeyIntensity());
                Reply->SetBoolField(TEXT("AmbientSourceReady"),Model->Scene.SkyLight&&Model->Scene.SkyLight->Cubemap!=nullptr);
                Reply->SetNumberField(TEXT("SpeechProtection"),PoseLibrary->SpeechProtection);Reply->SetBoolField(TEXT("ProtectSpeech"),PoseLibrary->ProtectSpeech);
                Reply->SetNumberField(TEXT("ShadedLOD"),Settings.ShadedLOD);Reply->SetNumberField(TEXT("ShadedFPS"),Shaded->Camera->FPS);Reply->SetNumberField(TEXT("InspectionFPS"),Wire->Camera->FPS);Reply->SetNumberField(TEXT("ProcessMemoryBytes"),static_cast<double>(ProcessBytes));Reply->SetStringField(TEXT("GPU"),GRHIAdapterName);Reply->SetStringField(TEXT("Environment"),Environment.Active);
                Reply->SetStringField(TEXT("SpeechBlend"),SpeechBlend->ToJson());Reply->SetBoolField(TEXT("SpeechTransitionAvailable"),SpeechFrame.Transition.Valid);
                Reply->SetStringField(TEXT("InspectionSettings"),Inspector->Settings.ToJson());
                auto RegionalStatus=MakeShared<FJsonObject>();
                for(const auto& Pair:PoseLibrary->Regions){auto Layer=MakeShared<FJsonObject>();Layer->SetStringField(TEXT("Name"),Pair.Value.Name);Layer->SetStringField(TEXT("Path"),Pair.Value.Path);Layer->SetNumberField(TEXT("Weight"),Pair.Value.Weight);Layer->SetNumberField(TEXT("Duration"),Pair.Value.Duration);RegionalStatus->SetObjectField(Pair.Key,Layer);}
                Reply->SetObjectField(TEXT("RegionLoops"),RegionalStatus);
                Reply->SetStringField(TEXT("Pose"),PoseLibrary->Status);Reply->SetStringField(TEXT("PoseName"),PoseLibrary->ActiveName);Reply->SetNumberField(TEXT("PoseTime"),PoseLibrary->PoseTime);
                Reply->SetBoolField(TEXT("DefaultBlinks"),Model->Appearance->DefaultBlinks);Reply->SetNumberField(TEXT("BlinkL"),PoseLibrary->LastEvaluated.FindRef(TEXT("CTRL_expressions_eyeBlinkL")));Reply->SetNumberField(TEXT("BlinkR"),PoseLibrary->LastEvaluated.FindRef(TEXT("CTRL_expressions_eyeBlinkR")));
                Reply->SetBoolField(TEXT("EyelidContactGuard"),Model->Driver->Eyelids.Available(0)&&Model->Driver->Eyelids.Available(1));
                Reply->SetBoolField(TEXT("EyePivotFit"),Model->Driver->Eyelids.HasPivotFit(0)&&Model->Driver->Eyelids.HasPivotFit(1));
                Reply->SetStringField(TEXT("EyePivotOffsetL"),Model->Driver->Eyelids.PivotOffset(0).ToString());Reply->SetStringField(TEXT("EyePivotOffsetR"),Model->Driver->Eyelids.PivotOffset(1).ToString());
                Reply->SetNumberField(TEXT("EyelidMotionL"),Model->Driver->EyelidBlend.X);Reply->SetNumberField(TEXT("EyelidMotionR"),Model->Driver->EyelidBlend.Y);
                Reply->SetStringField(TEXT("ExpressionProfile"),ProfilePath);Reply->SetStringField(TEXT("ExpressionProfileStatus"),ProfileStatus);
                Reply->SetStringField(TEXT("CustomCharacter"),CharacterPath);Reply->SetStringField(TEXT("CustomCharacterStatus"),CharacterStatus);
                Reply->SetBoolField(TEXT("AnimationPreview"),PreviewAnimation);Reply->SetStringField(TEXT("AnimationStatus"),AnimationStatus);Reply->SetStringField(TEXT("IncomingTuning"),PoseLibrary->Incoming.ToJson());
                auto ToolboxState=MakeShared<FJsonObject>();bool FloatingToolbox=false;
                if(Toolboxes)for(int32 I=0;I<SOdysseyToolboxWorkspace::Count;++I)
                {ToolboxState->SetBoolField(Workspace::Label(I),Toolboxes->IsOpen(I));ToolboxState->SetBoolField(Workspace::LegacyLabel(I),Toolboxes->IsOpen(I));FloatingToolbox|=Toolboxes->IsFloating(I);}
                Reply->SetObjectField(TEXT("Toolboxes"),ToolboxState);
                Reply->SetStringField(TEXT("AnimationGraph"),AnimationGraph->Path);Reply->SetBoolField(TEXT("AnimationGraphEnabled"),AnimationGraph->Enabled);Reply->SetStringField(TEXT("AnimationGraphStatus"),AnimationGraph->Status);
                Reply->SetBoolField(TEXT("WebcamRunning"),Webcam->Running());Reply->SetBoolField(TEXT("WebcamProbing"),Webcam->Probing);Reply->SetStringField(TEXT("WebcamStatus"),Webcam->LiveStatus());
                Reply->SetStringField(TEXT("WebcamSubject"),Webcam->Subject.ToString());Reply->SetBoolField(TEXT("CameraTrackingReady"),CameraCapture.Ready);
                Reply->SetBoolField(TEXT("DesktopCaptureRunning"),DesktopPerformance->Running());Reply->SetStringField(TEXT("DesktopCaptureStatus"),DesktopPerformance->LiveStatus());
                Reply->SetBoolField(TEXT("VideoRunning"),VideoPerformance->Running());Reply->SetBoolField(TEXT("VideoTrackingReady"),VideoPerformance->Tracking());
                Reply->SetStringField(TEXT("VideoStatus"),VideoPerformance->LiveStatus());Reply->SetStringField(TEXT("VideoSubject"),VideoPerformance->Subject.ToString());
                Reply->SetBoolField(TEXT("VideoHasAudio"),VideoPerformance->Info.HasAudio);
                Reply->SetBoolField(TEXT("VideoAudioEnabled"),VideoPerformance->PlayAudio);
                Reply->SetBoolField(TEXT("VideoAudioPlaying"),VideoPerformance->AudioPlaying());
                Reply->SetNumberField(TEXT("VideoAudioSeconds"),VideoPerformance->AudioSeconds());
                Reply->SetNumberField(TEXT("VideoPosition"),VideoPerformance->Position());Reply->SetBoolField(TEXT("VideoTakeArmed"),VideoTakeArmed);
                Reply->SetStringField(TEXT("CameraStatus"),CameraCapture.Status);Reply->SetBoolField(TEXT("CameraHeadRotationReady"),CameraCapture.Head.RotationValid);Reply->SetBoolField(TEXT("CameraHeadPositionReady"),CameraCapture.Head.PositionValid);
                TArray<TSharedPtr<FJsonValue>> Devices,Formats;
                for(const auto& Device:Webcam->Devices)Devices.Add(MakeShared<FJsonValueString>(Device->Name));
                for(const auto& Format:Webcam->Formats){auto Item=MakeShared<FJsonObject>();Item->SetNumberField(TEXT("Track"),Format->Track);Item->SetNumberField(TEXT("Format"),Format->Format);Item->SetStringField(TEXT("Label"),Format->Label());Formats.Add(MakeShared<FJsonValueObject>(Item));}
                Reply->SetArrayField(TEXT("WebcamDevices"),Devices);Reply->SetArrayField(TEXT("WebcamFormats"),Formats);
                Reply->SetBoolField(TEXT("ToolboxDetached"),FloatingToolbox);Reply->SetBoolField(TEXT("ToolboxExpanded"),ToolboxExpanded);Reply->SetNumberField(TEXT("ViewLayout"),ViewLayout);
                Reply->SetStringField(TEXT("PoseBlendMode"),PoseLibrary->BlendMode==EOdysseyFaceBlendMode::Add?TEXT("Add"):PoseLibrary->BlendMode==EOdysseyFaceBlendMode::Multiply?TEXT("Multiply"):TEXT("Blend"));Reply->SetNumberField(TEXT("PoseWeight"),PoseLibrary->Intensity);
                Reply->SetNumberField(TEXT("PoseDuration"),PoseLibrary->Duration);Reply->SetBoolField(TEXT("PosePlaying"),PoseLibrary->Playing);Reply->SetBoolField(TEXT("PoseFollowSpeech"),PoseLibrary->FollowSpeech);
                Reply->SetStringField(TEXT("HeadMotion"),PoseLibrary->HeadMotion.Name);Reply->SetStringField(TEXT("HeadMotionPath"),PoseLibrary->HeadMotion.Path);
                Reply->SetNumberField(TEXT("HeadMotionTracks"),PoseLibrary->HeadMotion.Reference.Num());Reply->SetNumberField(TEXT("HeadMotionWeight"),PoseLibrary->HeadWeight);
                Reply->SetBoolField(TEXT("HeadMotionEnabled"),PoseLibrary->HeadEnabled);Reply->SetBoolField(TEXT("DockableTab"),ContentHost.IsValid());
                if(Model->Face)
                {
                    const int32 HeadIndex=Model->Face->GetBoneIndex(TEXT("head"));
                    if(HeadIndex!=INDEX_NONE)Reply->SetStringField(TEXT("HeadRotation"),Model->Face->GetBoneTransform(HeadIndex).Rotator().ToString());
                }
                Reply->SetStringField(TEXT("Inspection"),Inspector->Description());
                Reply->SetNumberField(TEXT("InspectionTriangles"),Inspector->TriangleCount(Inspector->Settings.LOD));
                Reply->SetBoolField(TEXT("LinkedCameras"),LinkCameras);
                Reply->SetStringField(TEXT("ShadedCamera"),Shaded->Camera->GetViewLocation().ToString()+TEXT(" | ")+Shaded->Camera->GetViewRotation().ToString());
                Reply->SetStringField(TEXT("InspectionCamera"),Wire->Camera->GetViewLocation().ToString()+TEXT(" | ")+Wire->Camera->GetViewRotation().ToString());
                Reply->SetStringField(TEXT("HoverRegion"),FOdysseyFaceRegions::Name(static_cast<EOdysseyFaceRegion>(Inspector->HoverRegion)));
                if(Model->Face)Reply->SetStringField(TEXT("Jaw"),Model->Face->GetBoneLocation(TEXT("FACIAL_C_Jaw")).ToString());
                FString Text;FJsonSerializer::Serialize(Reply,TJsonWriterFactory<>::Create(&Text));
                const FString Target=FrameFile+TEXT(".status.json"),Temporary=Target+TEXT(".tmp");
                StatusWrite=Async(EAsyncExecution::ThreadPool,[Text,Temporary,Target](){
                    return FFileHelper::SaveStringToFile(Text,*Temporary)&&IFileManager::Get().Move(*Target,*Temporary,true,true,false,true);
                });
            }
        }
    };
}
TSharedRef<SDockTab> CreateOdysseyFacePreviewTab(const FString& FrameFile,const FString& MeshPath)
{
    auto Host=SNew(SBox);
    auto Tab=SNew(SDockTab).TabRole(ETabRole::NomadTab).Label(FText::FromString(TEXT("OdysseyDNA")))[Host];
    auto View=SNew(SDualFacePreview,FrameFile,MeshPath,nullptr,Host).OwnerTab(Tab);Host->SetContent(View);ActiveDNAView=View;
    return Tab;
}
bool OpenOdysseyDNAProject(const FString& ProjectFile)
{
    auto View=ActiveDNAView.Pin();return View&&View->OpenProject(ProjectFile);
}
void ResumeOdysseyLipSyncStream()
{
    if(auto View=ActiveDNAView.Pin())View->ResumeLipSyncStream();
}
