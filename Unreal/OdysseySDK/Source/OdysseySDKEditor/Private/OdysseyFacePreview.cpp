// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "OdysseyFacePreview.h"
#include "OdysseyFaceAppearance.h"
#include "SOdysseyFaceAppearance.h"
#include "Widgets/Input/SComboBox.h"
#include "Widgets/Layout/SSeparator.h"
#include "OdysseyFaceAnimInstance.h"
#include "OdysseyFaceFrame.h"
#include "OdysseyFaceSceneSettings.h"
#include "OdysseyFaceCamera.h"
#include "OdysseyFaceInspection.h"
#include "OdysseyFacePlaybackPolicy.h"
#include "OdysseyFacePoseLibrary.h"
#include "SOdysseyFacePoseBrowser.h"
#include "SOdysseyFacePoseTransport.h"
#include "Misc/App.h"
#include "SOdysseyFaceInspection.h"
#include "ImageUtils.h"
#include "SEditorViewport.h"
#include "EditorViewportClient.h"
#include "InputKeyEventArgs.h"
#include "PreviewScene.h"
#include "Components/SkeletalMeshComponent.h"
#include "Engine/SkeletalMesh.h"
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
#include "Widgets/Input/SSpinBox.h"
#include "Widgets/Layout/SBox.h"
#include "Widgets/Layout/SScrollBox.h"
#include "Widgets/Layout/SExpandableArea.h"

namespace
{
    /** Evaluates the head once; the inspection component follows this pose. */
    class FFaceScene
    {
    public:
        FPreviewScene Scene{FPreviewScene::ConstructionValues().SetCreatePhysicsScene(false)};
        TStrongObjectPtr<USkeletalMesh> Mesh;
        TSharedPtr<FOdysseyFaceAppearance> Appearance;
        FVector DimensionPivot=FVector::ZeroVector;
        bool Rigged=false;
        USkeletalMeshComponent* Face = nullptr;
        FString Status, AssetPath;
        TSet<FName> SupportedControls;
        FOdysseyFaceCamera SpeechCamera;
        explicit FFaceScene(TSharedRef<FOdysseyFaceAppearance> InAppearance) : Appearance(InAppearance), AssetPath(InAppearance->HeadPath)
        {
            if(!Appearance->Head.IsValid() && !Appearance->Load()) { Status=Appearance->Status; return; }
            Mesh.Reset(Appearance->Head.Get()); Rigged=Appearance->HasRig();
            if(Rigged)
            {
                auto* DNA=Cast<UDNAAsset>(Mesh->GetAssetUserDataOfClass(UDNAAsset::StaticClass()));
                const auto Reader=DNA->GetBehaviorReader();
                for(uint16 I=0;I<Reader->GetRawControlCount();++I) SupportedControls.Add(FName(*Reader->GetRawControlName(I).Replace(TEXT("."),TEXT("_"))));
            }
            Face = NewObject<USkeletalMeshComponent>(); Face->SetSkeletalMesh(Mesh.Get());
            Face->SetDisablePostProcessBlueprint(true); // Our native graph evaluates RigLogic once.
            Scene.AddComponent(Face, FTransform::Identity);
            if(Rigged) Face->SetAnimInstanceClass(UOdysseyFaceAnimInstance::StaticClass());
            Face->SetUpdateAnimationInEditor(true); Face->SetForcedLOD(1);
            Face->VisibilityBasedAnimTickOption=EVisibilityBasedAnimTickOption::AlwaysTickPoseAndRefreshBones;
            Apply({});
            Face->RefreshBoneTransforms(); Face->UpdateBounds(); DimensionPivot=Face->Bounds.Origin;
            Appearance->ApplyDimensions(Face,DimensionPivot);
            if(!Appearance->HairPath.IsEmpty()) Appearance->SetHair(Scene,Face,Appearance->HairPath);
            SpeechCamera.Initialize(Face); Status=Appearance->Status;
        }
        ~FFaceScene() { Appearance->DetachHair(&Scene); if (Face) Scene.RemoveComponent(Face); }
        void Apply(const TMap<FName,float>& Curves,const TMap<FName,FOdysseyHeadMotionDelta>& Motion={},float Weight=0)
        {
            if (!Face) return;
            auto* Instance=Cast<UOdysseyFaceAnimInstance>(Face->GetAnimInstance());
            if (!Instance) return;
            Instance->Controls=Curves;
            Instance->HeadMotion=Motion;Instance->HeadMotionWeight=Weight;
            Face->TickAnimation(1.f/60.f,false); Face->RefreshBoneTransforms();
            Face->MarkRenderDynamicDataDirty();
        }
    };

    class FFaceViewportClient : public FEditorViewportClient
    {
    public:
        float Background=.02f;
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
        FPreviewScene* RenderScene=nullptr;
        void Construct(const FArguments&, TSharedRef<FFaceScene> InModel, bool InWire,FPreviewScene* InScene,TSharedPtr<FOdysseyFaceInspection> InInspection)
        { Model=InModel; Wire=InWire;RenderScene=InScene;InspectionOwner=InInspection; SEditorViewport::Construct(SEditorViewport::FArguments()); }
        void SpeechCloseUp()
        {
            if(Model->SpeechCamera.FaceHeight<=0){ResetCamera(-55);return;}
            const auto Size=Camera->Viewport?Camera->Viewport->GetSizeXY():FIntPoint(1,1);
            const double Aspect=Size.Y>0?static_cast<double>(Size.X)/Size.Y:1.0;
            const FVector Target=Model->SpeechCamera.Target;
            const FVector Location=Model->SpeechCamera.Location(Camera->ViewFOV,Aspect);
            Camera->SetViewLocation(Location);Camera->SetLookAtLocation(Target);
            Camera->SetViewRotation((Target-Location).Rotation());Invalidate();
        }
        void ResetCamera(float Angle=0)
        {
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
            Camera->EngineShowFlags.SetGrid(false); Camera->EngineShowFlags.SetSelectionOutline(false);
            Camera->EngineShowFlags.SetEyeAdaptation(false);
            Camera->OverrideNearClipPlane(.1f);Camera->SetCameraSpeedSetting(1);Camera->bSetListenerPosition=false; Camera->SetRealtime(true); ResetCamera(); return Camera.ToSharedRef();
        }
    };

    class SDualFacePreview : public SCompoundWidget
    {
    public:
        SLATE_BEGIN_ARGS(SDualFacePreview) {} SLATE_END_ARGS()
        FOdysseyFacePlaybackPolicy PlaybackPolicy;
        uint64 PreviewTicks=0;
        TSharedPtr<FFaceScene> Model;
        TSharedPtr<SFaceViewport> Shaded, Wire;
        TSharedPtr<FOdysseyFaceInspection> Inspector;
        TSharedPtr<SOdysseyFaceInspection> InspectionControls;
        TSharedPtr<SVerticalBox> RightControls;
        TSharedPtr<FOdysseyFacePoseLibrary> PoseLibrary;
        TSharedPtr<SOdysseyFacePoseBrowser> PoseBrowser;
        TMap<FName,float> SpeechControls;
        FString AppliedHair;
        bool ReloadQueued=false;
        TWeakPtr<SBox> ContentHost;
        void ApplyPose()
        {
            if(!Model.IsValid()||!Model->Face||!PoseLibrary.IsValid())return;
            auto Controls=SpeechControls;PoseLibrary->Blend(Controls,Position);
            Model->Apply(Controls,PoseLibrary->EvaluateHead(),PoseLibrary->HeadEnabled?PoseLibrary->HeadWeight:0);Inspector->Synchronize(Model->Face);
            if(Shaded.IsValid())Shaded->Invalidate();if(Wire.IsValid())Wire->Invalidate();
        }
        FString FrameFile, Session, Status, SceneStatus;
        double LastSequence=-1, LastFrame=0, LastPoll=0, LastStatus=0, Position=0;
        bool LinkCameras=false,InitialCameraFit=false;
        FOdysseyFaceSceneSettings Settings;
        FString SceneSettingsPath() const {return FPaths::ProjectSavedDir()/TEXT("Config/OdysseyFacePreview.json");}
        FString AppearanceSettingsPath() const {return FPaths::ProjectSavedDir()/TEXT("Config/OdysseyFaceAppearance.json");}
        FString InspectionSettingsPath() const {return FPaths::ProjectSavedDir()/TEXT("Config/OdysseyFaceInspection.json");}
        void ApplyInspection()
        {
            if(!Wire.IsValid())return;
            Wire->Camera->SetViewMode(Inspector->Settings.Mode==TEXT("Wireframe")?VMI_Wireframe:(Inspector->Settings.Mode==TEXT("Bone weights")||Inspector->Settings.Mode==TEXT("Anatomy wire"))?VMI_Unlit:VMI_Lit);
            Wire->Camera->EngineShowFlags.SetMeshEdges(Inspector->Settings.Mode==TEXT("Solid + wire"));
            Inspector->Synchronize(Model->Face);Wire->Invalidate();
        }
        void ApplyScene()
        {
            if(!Shaded.IsValid() || !Wire.IsValid())return;
            Model->Scene.SetLightBrightness(Settings.KeyLight);Model->Scene.SetSkyBrightness(Settings.Ambient);
            Model->Scene.SetLightDirection(FRotator(Settings.LightPitch,Settings.LightYaw,0));
            Inspector->Scene.SetLightBrightness(Settings.KeyLight);Inspector->Scene.SetSkyBrightness(Settings.Ambient);
            Inspector->Scene.SetLightDirection(FRotator(Settings.LightPitch,Settings.LightYaw,0));
            for(auto Viewport:{Shaded,Wire})
            {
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
        void RestoreCameraPreset()
        {if(Settings.CameraPreset==TEXT("Speech"))SpeechCloseUp();else SetAngle(Settings.ViewAngle,true);}
        void UnlinkRight(){LinkCameras=false;}
        void RightAngle(float Angle){UnlinkRight();Wire->ResetCamera(Angle);}
        void FitRight()
        {UnlinkRight();if(Model->Face)Wire->Camera->FocusViewportOnBox(Model->Face->Bounds.GetBox(),true);Wire->Invalidate();}
        bool CameraCommand(const FString& Action)
        {
            if(Action==TEXT("Speech"))SpeechCloseUp();
            else if(Action==TEXT("RightSpeech"))SpeechCloseUp(true);
            else if(Action==TEXT("RightFront"))RightAngle(0);
            else if(Action==TEXT("RightThreeQuarter"))RightAngle(35);
            else if(Action==TEXT("RightProfile"))RightAngle(90);
            else if(Action==TEXT("RightFit"))FitRight();
            else if(Action==TEXT("Link"))LinkCameras=true;
            else if(Action==TEXT("Unlink"))UnlinkRight();
            else return false;
            return true;
        }
        TSharedRef<SWidget> RightCameraControls()
        {
            return SNew(SVerticalBox)
                +SVerticalBox::Slot().AutoHeight()[SNew(SHorizontalBox)
                    +SHorizontalBox::Slot().AutoWidth().Padding(4,2)[SNew(SButton).Text(FText::FromString(TEXT("Right: front"))).OnClicked_Lambda([this]{RightAngle(0);return FReply::Handled();})]
                    +SHorizontalBox::Slot().AutoWidth().Padding(2)[SNew(SButton).Text(FText::FromString(TEXT("3/4"))).OnClicked_Lambda([this]{RightAngle(35);return FReply::Handled();})]
                    +SHorizontalBox::Slot().AutoWidth().Padding(2)[SNew(SButton).Text(FText::FromString(TEXT("Profile"))).OnClicked_Lambda([this]{RightAngle(90);return FReply::Handled();})]
                ]
                +SVerticalBox::Slot().AutoHeight()[SNew(SHorizontalBox)
                    +SHorizontalBox::Slot().AutoWidth().Padding(4,2)[SNew(SButton).Text(FText::FromString(TEXT("Speech"))).OnClicked_Lambda([this]{SpeechCloseUp(true);return FReply::Handled();})]
                    +SHorizontalBox::Slot().AutoWidth().Padding(2)[SNew(SButton).Text(FText::FromString(TEXT("Fit mesh"))).OnClicked_Lambda([this]{FitRight();return FReply::Handled();})]]
                +SVerticalBox::Slot().AutoHeight().Padding(6,2)[SNew(STextBlock).AutoWrapText(true).Text(FText::FromString(TEXT("Alt + left drag: orbit | Alt + middle drag: pan | wheel: zoom. Moving here unlinks cameras.")))];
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
            return SNew(SHorizontalBox)
                +SHorizontalBox::Slot().FillWidth(1).VAlign(VAlign_Center).Padding(6,0)[SNew(STextBlock).Text(FText::FromString(Label)).ToolTipText(FText::FromString(Hint))]
                +SHorizontalBox::Slot().AutoWidth().Padding(4)[SNew(SBox).WidthOverride(90)[SNew(SSpinBox<float>)
                    .MinValue(Min).MaxValue(Max).MinSliderValue(Min).MaxSliderValue(Max).Delta(.1f)
                    .MinFractionalDigits(0).MaxFractionalDigits(2)
                    .Value_Lambda([this,Member]{return Settings.*Member;})
                    .OnValueChanged_Lambda([this,Member](float Value){Settings.*Member=Value;ApplyScene();})]];
        }
        TSharedRef<SWidget> SceneControls()
        {
            return SNew(SVerticalBox)
                +SVerticalBox::Slot().AutoHeight()[Number(TEXT("Exposure EV"),&FOdysseyFaceSceneSettings::Exposure,-6,12,TEXT("Higher EV darkens the shaded view."))]
                +SVerticalBox::Slot().AutoHeight()[Number(TEXT("Key light"),&FOdysseyFaceSceneSettings::KeyLight,0,20,TEXT("Directional light brightness."))]
                +SVerticalBox::Slot().AutoHeight()[Number(TEXT("Ambient light"),&FOdysseyFaceSceneSettings::Ambient,0,5,TEXT("Ambient skylight brightness."))]
                +SVerticalBox::Slot().AutoHeight()[Number(TEXT("Background"),&FOdysseyFaceSceneSettings::Background,0,1,TEXT("Background brightness in both viewports."))]
                +SVerticalBox::Slot().AutoHeight()[Number(TEXT("Light yaw"),&FOdysseyFaceSceneSettings::LightYaw,-180,180,TEXT("Horizontal light angle."))]
                +SVerticalBox::Slot().AutoHeight()[Number(TEXT("Light elevation"),&FOdysseyFaceSceneSettings::LightPitch,-90,90,TEXT("Vertical light angle."))]
                +SVerticalBox::Slot().AutoHeight()[Number(TEXT("Field of view"),&FOdysseyFaceSceneSettings::FieldOfView,15,90,TEXT("Lens angle for both cameras."))]
                +SVerticalBox::Slot().AutoHeight().Padding(4)[SNew(SHorizontalBox)
                    +SHorizontalBox::Slot()[SNew(SButton).Text(FText::FromString(TEXT("Reset scene"))).OnClicked_Lambda([this]{Settings=FOdysseyFaceSceneSettings();ApplyScene();RestoreCameraPreset();return FReply::Handled();})]
                    +SHorizontalBox::Slot()[SNew(SButton).Text(FText::FromString(TEXT("Save setup"))).OnClicked_Lambda([this]{return SaveScene();})]];
        }
        void ReloadAppearance(TSharedRef<FOdysseyFaceAppearance> Appearance)
        {
            if(ReloadQueued)return;
            const TWeakPtr<SBox> Host=ContentHost;
            const TSharedRef<SDualFacePreview> Previous=SharedThis(this);
            const FString Stream=FrameFile;
            ReloadQueued=true;
            // Do not destroy viewport textures during the Slate tick that submitted them.
            // Retain the old view through a subsequent frame and flush its render commands.
            FTSTicker::GetCoreTicker().AddTicker(FTickerDelegate::CreateLambda([Host,Previous,Stream,Appearance](float)
            {
                if(FSlateApplication::IsInitialized()) if(auto Owner=Host.Pin())
                {
                    FSlateApplication::Get().DismissAllMenus();
                    FSlateApplication::Get().GetRenderer()->FlushCommands();
                    Owner->SetContent(SNew(SDualFacePreview,Stream,Appearance->HeadPath,Appearance,Owner));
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
            if(Path==Model->Appearance->HeadPath)return;
            auto Appearance=MakeShared<FOdysseyFaceAppearance>(Path);
            Appearance->Dimensions=Model->Appearance->Dimensions; Appearance->HairPath=Model->Appearance->HairPath;
            if(!Appearance->Load()){Model->Appearance->Status=Appearance->Status;return;}
            ReloadAppearance(Appearance);
        }
        void ApplyAppearance()
        {
            if(!Model->Face)return;
            auto Appearance=Model->Appearance;
            Appearance->ApplyDimensions(Model->Face,Model->DimensionPivot);
            if(AppliedHair!=Appearance->HairPath && Appearance->SetHair(Model->Scene,Model->Face,Appearance->HairPath))AppliedHair=Appearance->HairPath;
            Model->Face->MarkRenderStateDirty();Model->SpeechCamera.Initialize(Model->Face);
            Inspector->Synchronize(Model->Face);Shaded->Invalidate();Wire->Invalidate();
        }
        TSharedRef<SWidget> AppearanceControls()
        {
            return SNew(SOdysseyFaceAppearance,Model->Appearance.ToSharedRef(),TFunction<void(const FString&)>([this](const FString& Path){ChangeHead(Path);}),FSimpleDelegate::CreateSP(this,&SDualFacePreview::ApplyAppearance));
        }
        TSharedRef<SWidget> Sidebar()
        {
            return SNew(SSplitter).Orientation(Orient_Vertical)
                +SSplitter::Slot().Value(.4f).MinSize(80)[SNew(SScrollBox)
                    +SScrollBox::Slot()[SNew(SExpandableArea).InitiallyCollapsed(false)
                        .HeaderContent()[SNew(STextBlock).Text(FText::FromString(TEXT("HEAD / HAIR / SKIN")))]
                        .BodyContent()[AppearanceControls()]]
                    +SScrollBox::Slot()[SNew(SExpandableArea).InitiallyCollapsed(false)
                        .HeaderContent()[SNew(STextBlock).Text(FText::FromString(TEXT("SCENE / LIGHTING")))]
                        .BodyContent()[SceneControls()]]
                    +SScrollBox::Slot()[SNew(SExpandableArea).InitiallyCollapsed(true)
                        .HeaderContent()[SNew(STextBlock).Text(FText::FromString(TEXT("RIGHT CAMERA / MESH")))]
                        .BodyContent()[SAssignNew(RightControls,SVerticalBox)
                            +SVerticalBox::Slot().AutoHeight()[RightCameraControls()]
                            +SVerticalBox::Slot().AutoHeight()[SAssignNew(InspectionControls,SOdysseyFaceInspection,Inspector.ToSharedRef(),FSimpleDelegate::CreateSP(this,&SDualFacePreview::ApplyInspection))]]]]
                +SSplitter::Slot().Value(.6f).MinSize(250)[SAssignNew(PoseBrowser,SOdysseyFacePoseBrowser,PoseLibrary.ToSharedRef(),TFunction<double()>([this]{return Position;}),FSimpleDelegate::CreateSP(this,&SDualFacePreview::ApplyPose))];
        }
        void Construct(const FArguments&, const FString& InFrameFile, const FString& MeshPath,TSharedPtr<FOdysseyFaceAppearance> Appearance=nullptr,TSharedPtr<SBox> Host=nullptr)
        {
            ContentHost=Host;
            if(!Appearance.IsValid())
            {
                Appearance=MakeShared<FOdysseyFaceAppearance>(MeshPath);
                FString SavedAppearance;
                if(MeshPath==TEXT("/MetaHumanCharacter/Face/SKM_Face.SKM_Face") && IFileManager::Get().FileSize(*AppearanceSettingsPath())<=16384 && FFileHelper::LoadFileToString(SavedAppearance,*AppearanceSettingsPath()))Appearance->ApplyJson(SavedAppearance);
            }
            FrameFile=InFrameFile.IsEmpty()?FPaths::ProjectSavedDir()/TEXT("OdysseyPreview/frame.json"):InFrameFile;
            IFileManager::Get().MakeDirectory(*FPaths::GetPath(FrameFile),true);
            Model=MakeShared<FFaceScene>(Appearance.ToSharedRef()); Status=Model->Status;
            AppliedHair=Appearance->HairPath;
            Inspector=MakeShared<FOdysseyFaceInspection>(Model->Face);
            PoseLibrary=MakeShared<FOdysseyFacePoseLibrary>(Model->SupportedControls);
            FString SavedInspection;FOdysseyFaceInspectionSettings InspectionSettings;
            if(IFileManager::Get().FileSize(*InspectionSettingsPath())<=4096 && FFileHelper::LoadFileToString(SavedInspection,*InspectionSettingsPath()) && InspectionSettings.ApplyJson(SavedInspection))Inspector->Apply(InspectionSettings);
            FString SavedSettings;
            if(IFileManager::Get().FileSize(*SceneSettingsPath())<=4096 && FFileHelper::LoadFileToString(SavedSettings,*SceneSettingsPath()))Settings.ApplyJson(SavedSettings);
            ChildSlot[SNew(SVerticalBox)
                +SVerticalBox::Slot().AutoHeight().Padding(8)[SNew(STextBlock).Text(FText::FromString(Model->Rigged?TEXT("MetaHuman head • native RigLogic deformation • shaded head / mesh inspection"):TEXT("MetaHuman appearance preview • facial rig required for speech")))]
                +SVerticalBox::Slot().FillHeight(1)[SNew(SSplitter)
                    +SSplitter::Slot().Value(.22f).MinSize(300)[Sidebar()]
                    +SSplitter::Slot().Value(.4f)[SNew(SVerticalBox)
                        +SVerticalBox::Slot().AutoHeight()[SNew(STextBlock).Text(FText::FromString(TEXT("SHADED HEAD")))]
                        +SVerticalBox::Slot().FillHeight(1)[SAssignNew(Shaded,SFaceViewport,Model.ToSharedRef(),false,&Model->Scene,TSharedPtr<FOdysseyFaceInspection>())]]
                    +SSplitter::Slot().Value(.4f)[SNew(SVerticalBox)
                        +SVerticalBox::Slot().AutoHeight()[SNew(STextBlock).Text(FText::FromString(TEXT("MESH / BONE WEIGHT INSPECTION")))]
                        +SVerticalBox::Slot().FillHeight(1)[SAssignNew(Wire,SFaceViewport,Model.ToSharedRef(),true,&Inspector->Scene,Inspector)]]]
                +SVerticalBox::Slot().AutoHeight()[SNew(SOdysseyFacePoseTransport,PoseLibrary.ToSharedRef(),TFunction<double()>([this]{return Position;}),FSimpleDelegate::CreateSP(this,&SDualFacePreview::ApplyPose))]
                +SVerticalBox::Slot().AutoHeight().Padding(8)[SNew(SHorizontalBox)
                    +SHorizontalBox::Slot().AutoWidth().Padding(0,0,8,0)[SNew(SButton).Text(FText::FromString(TEXT("Speech close-up"))).ToolTipText(FText::FromString(TEXT("Frame both viewports for mouth and jaw inspection. Cameras remain independently navigable."))).OnClicked_Lambda([this]{SpeechCloseUp();return FReply::Handled();})]
                    +SHorizontalBox::Slot().AutoWidth()[SNew(SButton).Text(FText::FromString(TEXT("Shaded: front"))).OnClicked_Lambda([this]{SetAngle(0);return FReply::Handled();})]
                    +SHorizontalBox::Slot().AutoWidth()[SNew(SButton).Text(FText::FromString(TEXT("3/4"))).OnClicked_Lambda([this]{SetAngle(35);return FReply::Handled();})]
                    +SHorizontalBox::Slot().AutoWidth()[SNew(SButton).Text(FText::FromString(TEXT("Profile"))).OnClicked_Lambda([this]{SetAngle(90);return FReply::Handled();})]
                    +SHorizontalBox::Slot().AutoWidth().Padding(8,0)[SNew(SButton).Text_Lambda([this]{return FText::FromString(LinkCameras ? TEXT("Linked cameras: on") : TEXT("Linked cameras: off"));}).OnClicked_Lambda([this]{LinkCameras=!LinkCameras;return FReply::Handled();})]
                    +SHorizontalBox::Slot().FillWidth(1).Padding(8,0)[SNew(STextBlock).Text_Lambda([this]{return FText::FromString(Status+(SceneStatus.IsEmpty()?TEXT(""):TEXT(" | ")+SceneStatus));})]]];
            Wire->Camera->CameraInteraction=FSimpleDelegate::CreateSP(this,&SDualFacePreview::UnlinkRight);
            ApplyScene();ApplyInspection();RestoreCameraPreset();
            RegisterActiveTimer(1.f/60.f,FWidgetActiveTimerDelegate::CreateLambda([](double,float){return EActiveTimerReturnType::Continue;}));
        }
        virtual void Tick(const FGeometry& Geometry,double Now,float Delta) override
        {
            SCompoundWidget::Tick(Geometry,Now,Delta);++PreviewTicks;
            if(ReloadQueued)return;
            Model->Appearance->Tick(Delta);
            if(!Model->Rigged && Model->Appearance->HasRig() && !Model->Appearance->Rigging())
            { if(Model->Appearance->RefreshHead())ReloadAppearance(Model->Appearance.ToSharedRef());return; }
            if(!InitialCameraFit && Shaded->Camera->Viewport && Shaded->Camera->Viewport->GetSizeXY().Y>0)
            {InitialCameraFit=true;RestoreCameraPreset();}
            if(LinkCameras && Shaded->Camera.IsValid() && Wire->Camera.IsValid())
            {
                Wire->Camera->SetViewLocation(Shaded->Camera->GetViewLocation());
                Wire->Camera->SetViewRotation(Shaded->Camera->GetViewRotation());
                Wire->Camera->SetLookAtLocation(Shaded->Camera->GetLookAtLocation());
            }
            if(Now-LastPoll<.02) return; LastPoll=Now;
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
                FString Patch;FOdysseyFaceAppearance Candidate(Model->Appearance->HeadPath);Candidate.HairPath=Model->Appearance->HairPath;Candidate.SkinPath=Model->Appearance->SkinPath;Candidate.Dimensions=Model->Appearance->Dimensions;
                const bool Valid=IFileManager::Get().FileSize(*AppearanceCommand)<=16384 && FFileHelper::LoadFileToString(Patch,*AppearanceCommand) && Candidate.ApplyJson(Patch);
                IFileManager::Get().Delete(*AppearanceCommand);
                if(Valid)
                {
                    if(Candidate.HeadPath!=Model->Appearance->HeadPath){ChangeHead(Candidate.HeadPath);return;}
                    if(Candidate.SkinPath!=Model->Appearance->SkinPath)Model->Appearance->SetSkin(Candidate.SkinPath);
                    Model->Appearance->Dimensions=Candidate.Dimensions;Model->Appearance->HairPath=Candidate.HairPath;ApplyAppearance();
                }
                else Model->Appearance->Status=TEXT("Invalid appearance settings; preview unchanged.");
            }
            const FString SceneCommand=FrameFile+TEXT(".scene.json");
            if(IFileManager::Get().FileExists(*SceneCommand))
            {
                FString Patch;const float PriorAngle=Settings.ViewAngle;const FString PriorPreset=Settings.CameraPreset;
                if(IFileManager::Get().FileSize(*SceneCommand)<=4096 && FFileHelper::LoadFileToString(Patch,*SceneCommand) && Settings.ApplyJson(Patch))
                {SceneStatus.Empty();ApplyScene();if(Settings.CameraPreset!=PriorPreset)RestoreCameraPreset();else if(Settings.ViewAngle!=PriorAngle)SetAngle(Settings.ViewAngle);}
                else SceneStatus=TEXT("Rejected invalid scene settings");
                IFileManager::Get().Delete(*SceneCommand);
            }
            if(!Model->Face) Status=Model->Status;
            FString Json;bool FrameChanged=false;
            if(Model->Face && IFileManager::Get().FileSize(*FrameFile)<=65536 && FFileHelper::LoadFileToString(Json,*FrameFile))
            {
                FOdysseyFaceFrame Frame;
                if(FOdysseyFaceFrame::Parse(Json,Frame))
                {
                    if(Frame.Session!=Session) {Session=Frame.Session;LastSequence=-1;}
                    if(Frame.Sequence>LastSequence)
                    {
                        TMap<FName,float> Controls;int32 Unknown=0;
                        for(const auto& Pair:Frame.Curves)
                            if(Model->SupportedControls.Contains(Pair.Key))Controls.Add(Pair);else ++Unknown;
                        SpeechControls=MoveTemp(Controls);Position=Frame.Seconds;FrameChanged=true;LastSequence=Frame.Sequence;LastFrame=Now;
                        Status=FString::Printf(TEXT("%s | %.3f s | %d controls | %d unsupported"),Frame.Active?TEXT("Connected"):TEXT("Desktop disconnected"),Position,SpeechControls.Num(),Unknown);
                        Shaded->Invalidate();Wire->Invalidate();
                    }
                }
                else Status=TEXT("Rejected malformed frame; holding previous pose.");
            }
            if(FrameChanged||PoseLibrary->Active)ApplyPose();
            const FString PoseCommand=FrameFile+TEXT(".pose.json");
            if(IFileManager::Get().FileExists(*PoseCommand))
            {
                FString Patch;TSharedPtr<FJsonObject> Root;FString Action,Path,Name;
                if(IFileManager::Get().FileSize(*PoseCommand)<=4096 && FFileHelper::LoadFileToString(Patch,*PoseCommand)
                    && FJsonSerializer::Deserialize(TJsonReaderFactory<>::Create(Patch),Root)&&Root.IsValid()&&Root->TryGetStringField(TEXT("Action"),Action))
                {
                    double SeekSeconds=0,Weight=0;bool Flag=false;FString Mode;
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
                    else if(Action==TEXT("clearHead")){PoseLibrary->ClearHead();ApplyPose();}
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
                        TFunction<bool(const TArray<TSharedPtr<FOdysseyFacePoseEntry>>&)> Find;
                        Find=[&](const TArray<TSharedPtr<FOdysseyFacePoseEntry>>& Entries)
                        {for(auto Entry:Entries){if(Entry->Path==Path&&(Action!=TEXT("selectHead")||Entry->Kind==TEXT("HeadMotion"))){if(PoseLibrary->Select(*Entry,Position))ApplyPose();return true;}if(Find(Entry->Children))return true;}return false;};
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
                IFileManager::Get().Delete(*(FrameFile+TEXT(".capture")));
                auto Window=FSlateApplication::Get().FindWidgetWindow(AsShared());
                TArray<FColor> Pixels;FIntVector Size(0,0,0);
                if(Window.IsValid() && FSlateApplication::Get().TakeScreenshot(Window.ToSharedRef(),Pixels,Size) && Size.X>0 && Size.Y>0)
                {
                    TArray64<uint8> Png;FImageUtils::PNGCompressImageArray(Size.X,Size.Y,Pixels,Png);
                    FFileHelper::SaveArrayToFile(Png,*(FrameFile+TEXT(".png")));
                }
            }
            if(LastFrame>0 && Now-LastFrame>2) Status=TEXT("Desktop stream paused or disconnected; holding last received pose.");
            if(Now-LastStatus>1 && !FrameFile.IsEmpty())
            {
                LastStatus=Now;
                auto Reply=MakeShared<FJsonObject>(); Reply->SetStringField(TEXT("Status"),Status);Reply->SetNumberField(TEXT("Sequence"),LastSequence);Reply->SetNumberField(TEXT("Seconds"),Position);
                Reply->SetBoolField(TEXT("UnrealHasFocus"),FApp::HasFocus());Reply->SetNumberField(TEXT("PreviewTicks"),static_cast<double>(PreviewTicks));
                Reply->SetStringField(TEXT("Mesh"),Model->AssetPath); Reply->SetBoolField(TEXT("Rigged"),Model->Rigged); Reply->SetBoolField(TEXT("HairReady"),Model->Appearance->HairReady()); Reply->SetBoolField(TEXT("ReadyForPlayback"),Model->Rigged && (Model->Appearance->HairPath.IsEmpty() || Model->Appearance->HairReady())); Reply->SetStringField(TEXT("Appearance"),Model->Appearance->ToJson()); Reply->SetStringField(TEXT("AppearanceStatus"),Model->Appearance->Status); Reply->SetNumberField(TEXT("Bones"),Model->Face ? Model->Face->GetNumBones() : 0);
                Reply->SetStringField(TEXT("SceneSettings"),Settings.ToJson());
                Reply->SetStringField(TEXT("InspectionSettings"),Inspector->Settings.ToJson());
                Reply->SetStringField(TEXT("Pose"),PoseLibrary->Status);Reply->SetStringField(TEXT("PoseName"),PoseLibrary->ActiveName);Reply->SetNumberField(TEXT("PoseTime"),PoseLibrary->PoseTime);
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
                if(FFileHelper::SaveStringToFile(Text,*Temporary))IFileManager::Get().Move(*Target,*Temporary,true,true,false,true);
            }
        }
    };
}
TSharedRef<SDockTab> CreateOdysseyFacePreviewTab(const FString& FrameFile,const FString& MeshPath)
{
    auto Host=SNew(SBox);
    auto Tab=SNew(SDockTab).TabRole(ETabRole::NomadTab).Label(FText::FromString(TEXT("Odyssey MetaHuman Preview")))[Host];
    Host->SetContent(SNew(SDualFacePreview,FrameFile,MeshPath,nullptr,Host));
    return Tab;
}
