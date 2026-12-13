// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "OdysseyFacePreview.h"
#include "OdysseyFaceAnimInstance.h"
#include "OdysseyFaceFrame.h"
#include "OdysseyFaceSceneSettings.h"
#include "ImageUtils.h"
#include "SEditorViewport.h"
#include "EditorViewportClient.h"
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
#include "Widgets/SWindow.h"
#include "Widgets/Layout/SBorder.h"
#include "Widgets/Layout/SSplitter.h"
#include "Widgets/Text/STextBlock.h"
#include "Widgets/Input/SButton.h"
#include "Widgets/Input/SSpinBox.h"
#include "Widgets/Layout/SBox.h"

namespace
{
    /** Both viewports reference this single evaluated mesh, so their topology cannot drift. */
    class FFaceScene
    {
    public:
        FPreviewScene Scene{FPreviewScene::ConstructionValues().SetCreatePhysicsScene(false)};
        TStrongObjectPtr<USkeletalMesh> Mesh;
        USkeletalMeshComponent* Face = nullptr;
        FString Status, AssetPath;
        TSet<FName> SupportedControls;
        explicit FFaceScene(const FString& Path) : AssetPath(Path)
        {
            auto* Source = LoadObject<USkeletalMesh>(nullptr, *Path);
            if (!Source) { Status = TEXT("Cannot load skeletal mesh: ") + Path; return; }
            Mesh.Reset(DuplicateObject<USkeletalMesh>(Source, GetTransientPackage()));
            auto* DNA = Cast<UDNAAsset>(Mesh->GetAssetUserDataOfClass(UDNAAsset::StaticClass()));
            if (!DNA && Path == TEXT("/MetaHumanCharacter/Face/SKM_Face.SKM_Face"))
            {
                DNA = GetDNAAssetFromFile(FPaths::EnginePluginsDir()/TEXT("MetaHuman/MetaHumanCharacter/Content/Face/IdentityTemplate/SKM_Face.dna"), Mesh.Get());
                if (DNA) Mesh->AddAssetUserData(DNA);
            }
            if (!DNA || !DNA->GetBehaviorReader().IsValid()) { Status = TEXT("The selected head has no usable embedded MetaHuman DNA. Export a rigged face mesh first."); return; }
            const auto Reader = DNA->GetBehaviorReader();
            for (uint16 I=0; I<Reader->GetRawControlCount(); ++I)
                SupportedControls.Add(FName(*Reader->GetRawControlName(I).Replace(TEXT("."), TEXT("_"))));
            Face = NewObject<USkeletalMeshComponent>(); Face->SetSkeletalMesh(Mesh.Get());
            Face->SetDisablePostProcessBlueprint(true); // Our native graph evaluates RigLogic once.
            Scene.AddComponent(Face, FTransform::Identity);
            Face->SetAnimInstanceClass(UOdysseyFaceAnimInstance::StaticClass());
            Face->SetUpdateAnimationInEditor(true); Face->SetForcedLOD(1);
            Face->VisibilityBasedAnimTickOption=EVisibilityBasedAnimTickOption::AlwaysTickPoseAndRefreshBones;
            Apply({});
            Status=TEXT("Ready: native RigLogic, LOD 0. Waiting for desktop curves.");
        }
        ~FFaceScene() { if (Face) Scene.RemoveComponent(Face); }
        void Apply(const TMap<FName,float>& Curves)
        {
            if (!Face) return;
            auto* Instance=Cast<UOdysseyFaceAnimInstance>(Face->GetAnimInstance());
            if (!Instance) return;
            Instance->Controls=Curves;
            Face->TickAnimation(1.f/60.f,false); Face->RefreshBoneTransforms();
            Face->MarkRenderDynamicDataDirty();
        }
    };

    class FFaceViewportClient : public FEditorViewportClient
    {
    public:
        float Background=.02f;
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
        TSharedPtr<FFaceViewportClient> Camera;
        bool Wire = false;
        void Construct(const FArguments&, TSharedRef<FFaceScene> InModel, bool InWire)
        { Model=InModel; Wire=InWire; SEditorViewport::Construct(SEditorViewport::FArguments()); }
        void ResetCamera(float Angle=0)
        {
            FVector Center=Model->Face ? Model->Face->Bounds.Origin : FVector::ZeroVector;
            const float Radius=Model->Face ? Model->Face->Bounds.SphereRadius : 40.f;
            const FVector Location=Center+FVector(0, FMath::Max(60.f,Radius*2.3f), 0).RotateAngleAxis(Angle,FVector::UpVector);
            Camera->SetViewLocation(Location); Camera->SetLookAtLocation(Center);
            Camera->SetViewRotation((Center-Location).Rotation()); Invalidate();
        }
    protected:
        virtual TSharedRef<FEditorViewportClient> MakeEditorViewportClient() override
        {
            Camera=MakeShared<FFaceViewportClient>(&Model->Scene,SharedThis(this));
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
        TSharedPtr<FFaceScene> Model;
        TSharedPtr<SFaceViewport> Shaded, Wire;
        FString FrameFile, Session, Status;
        double LastSequence=-1, LastFrame=0, LastPoll=0, LastStatus=0, Position=0;
        bool LinkCameras=true;
        FOdysseyFaceSceneSettings Settings;
        FString SceneSettingsPath() const {return FPaths::ProjectSavedDir()/TEXT("Config/OdysseyFacePreview.json");}
        void ApplyScene()
        {
            Model->Scene.SetLightBrightness(Settings.KeyLight);Model->Scene.SetSkyBrightness(Settings.Ambient);
            Model->Scene.SetLightDirection(FRotator(Settings.LightPitch,Settings.LightYaw,0));
            for(auto Viewport:{Shaded,Wire})
            {
                Viewport->Camera->Background=Settings.Background;
                Viewport->Camera->ExposureSettings.bFixed=true;Viewport->Camera->ExposureSettings.FixedEV100=Settings.Exposure;
                Viewport->Camera->ViewFOV=Settings.FieldOfView;Viewport->Camera->FOVAngle=Settings.FieldOfView;Viewport->Invalidate();
            }
        }
        void SetAngle(float Angle)
        {Settings.ViewAngle=Angle;Shaded->ResetCamera(Angle);Wire->ResetCamera(Angle);}
        TSharedRef<SWidget> Number(const TCHAR* Label,float FOdysseyFaceSceneSettings::*Member,float Min,float Max,const TCHAR* Hint)
        {
            return SNew(SHorizontalBox)
                +SHorizontalBox::Slot().FillWidth(1).VAlign(VAlign_Center).Padding(6,0)[SNew(STextBlock).Text(FText::FromString(Label)).ToolTipText(FText::FromString(Hint))]
                +SHorizontalBox::Slot().AutoWidth().Padding(4)[SNew(SBox).WidthOverride(90)[SNew(SSpinBox<float>)
                    .MinValue(Min).MaxValue(Max).MinSliderValue(Min).MaxSliderValue(Max).Delta(.1f)
                    .Value_Lambda([this,Member]{return Settings.*Member;})
                    .OnValueChanged_Lambda([this,Member](float Value){Settings.*Member=Value;ApplyScene();})]];
        }
        TSharedRef<SWidget> SceneControls()
        {
            return SNew(SVerticalBox)
                +SVerticalBox::Slot().AutoHeight()[SNew(SHorizontalBox)
                    +SHorizontalBox::Slot()[Number(TEXT("Exposure EV"),&FOdysseyFaceSceneSettings::Exposure,-6,12,TEXT("Higher EV darkens the shaded view; exposure remains fixed during playback."))]
                    +SHorizontalBox::Slot()[Number(TEXT("Key light"),&FOdysseyFaceSceneSettings::KeyLight,0,20,TEXT("Directional light brightness."))]
                    +SHorizontalBox::Slot()[Number(TEXT("Ambient light"),&FOdysseyFaceSceneSettings::Ambient,0,5,TEXT("Ambient skylight brightness."))]
                    +SHorizontalBox::Slot()[Number(TEXT("Background"),&FOdysseyFaceSceneSettings::Background,0,1,TEXT("Linear background brightness in both viewports."))]]
                +SVerticalBox::Slot().AutoHeight()[SNew(SHorizontalBox)
                    +SHorizontalBox::Slot()[Number(TEXT("Light yaw"),&FOdysseyFaceSceneSettings::LightYaw,-180,180,TEXT("Rotate the key light horizontally, in degrees."))]
                    +SHorizontalBox::Slot()[Number(TEXT("Light elevation"),&FOdysseyFaceSceneSettings::LightPitch,-90,90,TEXT("Key light pitch, in degrees."))]
                    +SHorizontalBox::Slot()[Number(TEXT("Field of view"),&FOdysseyFaceSceneSettings::FieldOfView,15,90,TEXT("Lens angle for both cameras, in degrees."))]
                    +SHorizontalBox::Slot().VAlign(VAlign_Center).Padding(6)[SNew(SHorizontalBox)
                        +SHorizontalBox::Slot()[SNew(SButton).Text(FText::FromString(TEXT("Reset scene"))).OnClicked_Lambda([this]{Settings=FOdysseyFaceSceneSettings();ApplyScene();SetAngle(0);return FReply::Handled();})]
                        +SHorizontalBox::Slot()[SNew(SButton).Text(FText::FromString(TEXT("Save setup"))).OnClicked_Lambda([this]{IFileManager::Get().MakeDirectory(*FPaths::GetPath(SceneSettingsPath()),true);FFileHelper::SaveStringToFile(Settings.ToJson(),*SceneSettingsPath());return FReply::Handled();})]]];
        }
        void Construct(const FArguments&, const FString& InFrameFile, const FString& MeshPath)
        {
            FrameFile=InFrameFile; Model=MakeShared<FFaceScene>(MeshPath); Status=Model->Status;
            FString SavedSettings;
            if(IFileManager::Get().FileSize(*SceneSettingsPath())<=4096 && FFileHelper::LoadFileToString(SavedSettings,*SceneSettingsPath()))Settings.ApplyJson(SavedSettings);
            ChildSlot[SNew(SVerticalBox)
                +SVerticalBox::Slot().AutoHeight().Padding(8)[SNew(STextBlock).Text(FText::FromString(TEXT("MetaHuman head • native RigLogic deformation • shaded / topology • LOD 0")))]
                +SVerticalBox::Slot().AutoHeight().Padding(4)[SceneControls()]
                +SVerticalBox::Slot().FillHeight(1)[SNew(SSplitter)
                    +SSplitter::Slot()[SNew(SVerticalBox)
                        +SVerticalBox::Slot().AutoHeight()[SNew(STextBlock).Text(FText::FromString(TEXT("SHADED HEAD")))]
                        +SVerticalBox::Slot().FillHeight(1)[SAssignNew(Shaded,SFaceViewport,Model.ToSharedRef(),false)]]
                    +SSplitter::Slot()[SNew(SVerticalBox)
                        +SVerticalBox::Slot().AutoHeight()[SNew(STextBlock).Text(FText::FromString(TEXT("DEFORMED TOPOLOGY")))]
                        +SVerticalBox::Slot().FillHeight(1)[SAssignNew(Wire,SFaceViewport,Model.ToSharedRef(),true)]]]
                +SVerticalBox::Slot().AutoHeight().Padding(8)[SNew(SHorizontalBox)
                    +SHorizontalBox::Slot().AutoWidth()[SNew(SButton).Text(FText::FromString(TEXT("Front"))).OnClicked_Lambda([this]{SetAngle(0);return FReply::Handled();})]
                    +SHorizontalBox::Slot().AutoWidth()[SNew(SButton).Text(FText::FromString(TEXT("3/4"))).OnClicked_Lambda([this]{SetAngle(35);return FReply::Handled();})]
                    +SHorizontalBox::Slot().AutoWidth()[SNew(SButton).Text(FText::FromString(TEXT("Profile"))).OnClicked_Lambda([this]{SetAngle(90);return FReply::Handled();})]
                    +SHorizontalBox::Slot().AutoWidth().Padding(8,0)[SNew(SButton).Text_Lambda([this]{return FText::FromString(LinkCameras ? TEXT("Linked cameras: on") : TEXT("Linked cameras: off"));}).OnClicked_Lambda([this]{LinkCameras=!LinkCameras;return FReply::Handled();})]
                    +SHorizontalBox::Slot().FillWidth(1).Padding(8,0)[SNew(STextBlock).Text_Lambda([this]{return FText::FromString(Status);})]]];
            ApplyScene();SetAngle(Settings.ViewAngle);
        }
        virtual void Tick(const FGeometry& Geometry,double Now,float Delta) override
        {
            SCompoundWidget::Tick(Geometry,Now,Delta);
            if(LinkCameras && Shaded->Camera.IsValid() && Wire->Camera.IsValid())
            {
                Wire->Camera->SetViewLocation(Shaded->Camera->GetViewLocation());
                Wire->Camera->SetViewRotation(Shaded->Camera->GetViewRotation());
            }
            if(Now-LastPoll<.02) return; LastPoll=Now;
            const FString SceneCommand=FrameFile+TEXT(".scene.json");
            if(IFileManager::Get().FileExists(*SceneCommand))
            {
                FString Patch;const float PriorAngle=Settings.ViewAngle;
                if(IFileManager::Get().FileSize(*SceneCommand)<=4096 && FFileHelper::LoadFileToString(Patch,*SceneCommand) && Settings.ApplyJson(Patch))
                {ApplyScene();if(Settings.ViewAngle!=PriorAngle)SetAngle(Settings.ViewAngle);}
                IFileManager::Get().Delete(*SceneCommand);
            }
            if(!Model->Face) Status=Model->Status;
            FString Json;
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
                        Model->Apply(Controls);Position=Frame.Seconds;LastSequence=Frame.Sequence;LastFrame=Now;
                        Status=FString::Printf(TEXT("%s | %.3f s | %d controls | %d unsupported"),Frame.Active?TEXT("Connected"):TEXT("Desktop disconnected"),Position,Controls.Num(),Unknown);
                        Shaded->Invalidate();Wire->Invalidate();
                    }
                }
                else Status=TEXT("Rejected malformed frame; holding previous pose.");
            }
            if(IFileManager::Get().FileExists(*(FrameFile+TEXT(".capture"))))
            {
                IFileManager::Get().Delete(*(FrameFile+TEXT(".capture")));
                auto Window=FSlateApplication::Get().FindWidgetWindow(AsShared());
                TArray<FColor> Pixels;FIntVector Size;
                if(Window.IsValid() && FSlateApplication::Get().TakeScreenshot(Window.ToSharedRef(),Pixels,Size))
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
                Reply->SetStringField(TEXT("Mesh"),Model->AssetPath); Reply->SetNumberField(TEXT("Bones"),Model->Face ? Model->Face->GetNumBones() : 0);
                Reply->SetStringField(TEXT("SceneSettings"),Settings.ToJson());
                if(Model->Face)Reply->SetStringField(TEXT("Jaw"),Model->Face->GetBoneLocation(TEXT("FACIAL_C_Jaw")).ToString());
                FString Text;FJsonSerializer::Serialize(Reply,TJsonWriterFactory<>::Create(&Text));
                const FString Target=FrameFile+TEXT(".status.json"),Temporary=Target+TEXT(".tmp");
                if(FFileHelper::SaveStringToFile(Text,*Temporary))IFileManager::Get().Move(*Target,*Temporary,true,true);
            }
        }
    };
}
TSharedRef<SWindow> OpenOdysseyFacePreview(const FString& FrameFile,const FString& MeshPath)
{
    auto Window=SNew(SWindow).Title(FText::FromString(TEXT("OdysseyLipSync — MetaHuman shaded / topology preview"))).ClientSize(FVector2D(1280,720));
    Window->SetContent(SNew(SDualFacePreview,FrameFile,MeshPath));
    FSlateApplication::Get().AddWindow(Window); return Window;
}
