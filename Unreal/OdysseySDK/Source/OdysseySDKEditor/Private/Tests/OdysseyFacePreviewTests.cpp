// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#if WITH_DEV_AUTOMATION_TESTS
#include "Misc/AutomationTest.h"
#include "OdysseyFaceAnimInstance.h"
#include "OdysseyFaceFrame.h"
#include "OdysseySpeechBlend.h"
#include "OdysseyFaceSceneSettings.h"
#include "SOdysseyFaceAppearance.h"
#include "OdysseyFaceAppearance.h"
#include "Slate/DeferredCleanupSlateBrush.h"
#include "OdysseyFaceCamera.h"
#include "OdysseyFaceInspection.h"
#include "OdysseyFacePlaybackPolicy.h"
#include "Application/ThrottleManager.h"
#include "OdysseyFacePoseLibrary.h"
#include "HAL/FileManager.h"
#include "Editor/EditorPerformanceSettings.h"
#include "Animation/DebugSkelMeshComponent.h"
#include "Components/SkeletalMeshComponent.h"
#include "Engine/SkeletalMesh.h"
#include "PreviewScene.h"
#include "DNAAsset.h"
#include "DNAReader.h"
#include "DNAUtils.h"
#include "Misc/Paths.h"
#include "UObject/StrongObjectPtr.h"

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyFaceInspectionSettingsTest, "Odyssey.LipSync.InspectionSettings", EAutomationTestFlags::EditorContext | EAutomationTestFlags::EngineFilter)
bool FOdysseyFaceInspectionSettingsTest::RunTest(const FString&)
{
    FOdysseyFaceInspectionSettings Settings;
    TestTrue(TEXT("Inspection setup round trip"),Settings.ApplyJson(Settings.ToJson()));
    TestTrue(TEXT("Colour and display patch"),Settings.ApplyJson(TEXT("{\"Mode\":\"Bone weights\",\"WireColor\":[0.25,0.5,1],\"LOD\":1}")));
    TestEqual(TEXT("Colour applied"),Settings.WireColor.R,.25f);
    const FString Before=Settings.ToJson();
    TestFalse(TEXT("Invalid colour rejected"),Settings.ApplyJson(TEXT("{\"Mode\":\"Solid\",\"MeshColor\":[0,2,0]}")));
    TestEqual(TEXT("Invalid patch does not partially apply"),Settings.ToJson(),Before);
    TestFalse(TEXT("Fractional LOD rejected"),Settings.ApplyJson(TEXT("{\"LOD\":0.5}")));
    TestFalse(TEXT("Unknown mode rejected"),Settings.ApplyJson(TEXT("{\"Mode\":\"Sculpt\"}")));
    TestFalse(TEXT("Unknown field rejected"),Settings.ApplyJson(TEXT("{\"BoneWeight\":1}")));
    return true;
}

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyFaceSceneSettingsTest, "Odyssey.LipSync.SceneSettings", EAutomationTestFlags::EditorContext | EAutomationTestFlags::EngineFilter)
bool FOdysseyFaceSceneSettingsTest::RunTest(const FString&)
{
    FOdysseyFaceSceneSettings Settings;
    TestEqual(TEXT("Default render target"),Settings.TargetFPS,60);
    TestTrue(TEXT("Independent LOD, lighting and fallback patch"),Settings.ApplyJson(TEXT("{\"ShadedLOD\":3,\"TargetFPS\":30,\"Environment\":\"Portrait\",\"EnvironmentBackground\":false}")));
    FOdysseyFaceSceneSettings Reloaded;TestTrue(TEXT("New settings round trip"),Reloaded.ApplyJson(Settings.ToJson()));
    TestEqual(TEXT("Shaded LOD saved"),Reloaded.ShadedLOD,3);TestEqual(TEXT("Fallback saved"),Reloaded.TargetFPS,30);
    TestEqual(TEXT("Environment saved"),Reloaded.Environment,FString(TEXT("Portrait")));TestFalse(TEXT("Background saved"),Reloaded.EnvironmentBackground);
    const FString Valid=Settings.ToJson();
    TestFalse(TEXT("Fractional shaded LOD rejected"),Settings.ApplyJson(TEXT("{\"ShadedLOD\":1.5}")));
    TestFalse(TEXT("Unsupported target rejected"),Settings.ApplyJson(TEXT("{\"TargetFPS\":0}")));
    TestFalse(TEXT("Unknown environment rejected"),Settings.ApplyJson(TEXT("{\"Environment\":\"Missing\"}")));
    TestEqual(TEXT("Invalid patches preserve state"),Settings.ToJson(),Valid);
    TestTrue(TEXT("Scene setup round trip"),Settings.ApplyJson(Settings.ToJson()));
    TestTrue(TEXT("Brightness and camera patch"),Settings.ApplyJson(TEXT("{\"Exposure\":4,\"KeyLight\":2,\"ViewAngle\":35}")));
    TestTrue(TEXT("Speech preset loads"),Settings.ApplyJson(TEXT("{\"CameraPreset\":\"Speech\"}")));
    TestFalse(TEXT("Unknown preset rejected"),Settings.ApplyJson(TEXT("{\"Exposure\":1,\"CameraPreset\":\"Bad\"}")));
    TestEqual(TEXT("Preset validation preserves other fields"),Settings.Exposure,4.f);
    TestEqual(TEXT("Exposure applied"),Settings.Exposure,4.f);
    TestEqual(TEXT("Camera preset applied"),Settings.ViewAngle,35.f);
    TestFalse(TEXT("Invalid field is rejected"),Settings.ApplyJson(TEXT("{\"Exposure\":2,\"FieldOfView\":0}")));
    TestEqual(TEXT("Rejected patch is atomic"),Settings.Exposure,4.f);
    TestFalse(TEXT("Unknown control is rejected"),Settings.ApplyJson(TEXT("{\"jawOpen\":1}")));
    TestFalse(TEXT("String is not a numeric scene control"),Settings.ApplyJson(TEXT("{\"Exposure\":\"2\"}")));
    TestFalse(TEXT("Oversized patch"),Settings.ApplyJson(FString::ChrN(4097,TCHAR('x'))));
    return true;
}

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyFaceFrameTest, "Odyssey.LipSync.FrameProtocol", EAutomationTestFlags::EditorContext | EAutomationTestFlags::EngineFilter)
bool FOdysseyFaceFrameTest::RunTest(const FString&)
{
    const FString Json=TEXT("{\"Format\":\"odyssey.face-frame\",\"Version\":1,\"Session\":\"123456781234123412341234567890ab\",\"Sequence\":1,\"Seconds\":2.25,\"Active\":true,\"Curves\":{\"CTRL_expressions_jawOpen\":0.7}}");
    FOdysseyFaceFrame Frame;
    TestTrue(TEXT("Typed frame"),FOdysseyFaceFrame::Parse(Json,Frame));
    TestEqual(TEXT("Double seconds"),Frame.Seconds,2.25);
    const FString Layered=Json.Replace(TEXT("\"Active\":true"),TEXT("\"Active\":true,\"Character\":\"VITIATE\",\"Layers\":{\"Speech\":{\"CTRL_expressions_jawOpen\":0.7},\"Directions\":{\"CTRL_expressions_eyeLookDownL\":0.4}}"));
    TestTrue(TEXT("Separate graph source layers accepted"),FOdysseyFaceFrame::Parse(Layered,Frame));
    TestTrue(TEXT("Layer availability explicit"),Frame.HasLayers);TestEqual(TEXT("Character routing metadata"),Frame.Character,FString(TEXT("VITIATE")));
    TestEqual(TEXT("Generated direction strength retained"),Frame.Directions.FindRef(TEXT("CTRL_expressions_eyeLookDownL")),.4f);
    TestFalse(TEXT("Invalid direction layer rejected atomically"),FOdysseyFaceFrame::Parse(Layered.Replace(TEXT(":0.4"),TEXT(":4.0")),Frame));
    TestEqual(TEXT("Rejected layer preserves prior data"),Frame.Directions.FindRef(TEXT("CTRL_expressions_eyeLookDownL")),.4f);
    const FString Cue=Layered.Replace(TEXT("\"Active\":true"),TEXT("\"Active\":true,\"DirectionCue\":{\"Character\":\"VITIATE\",\"DialogueId\":\"line-1\",\"Start\":1,\"A\":0.8,\"B\":2,\"C\":1.2,\"Controls\":{\"eye\":\"EYES EYE LOOK BOTH DOWN\"},\"From\":{},\"Pose\":{\"CTRL_expressions_eyeLookDownL\":0.6}}"));
    TestTrue(TEXT("Original direction cue accepted"),FOdysseyFaceFrame::Parse(Cue,Frame));
    TestTrue(TEXT("Direction cue availability explicit"),Frame.DirectionCue.Valid);
    TestEqual(TEXT("Transition seconds retained"),Frame.DirectionCue.Transition,.8);
    TestEqual(TEXT("Unenveloped direction target retained"),Frame.DirectionCue.Pose.Curves.FindRef(TEXT("CTRL_expressions_eyeLookDownL")),.6f);
    TestFalse(TEXT("Negative cue duration rejected"),FOdysseyFaceFrame::Parse(Cue.Replace(TEXT("\"A\":0.8"),TEXT("\"A\":-1")),Frame));
    TestEqual(TEXT("Rejected cue preserves prior snapshot"),Frame.DirectionCue.Transition,.8);
    TestTrue(TEXT("Legacy frame still accepted"),FOdysseyFaceFrame::Parse(Json,Frame));TestFalse(TEXT("Legacy frame clears stale layers"),Frame.HasLayers);TestTrue(TEXT("Legacy frame clears stale directions"),Frame.Directions.IsEmpty());
    TestFalse(TEXT("Legacy frame clears stale cue"),Frame.DirectionCue.Valid);
    const FString SubtitleState=Json.Replace(TEXT("\"Active\":true"),TEXT("\"Active\":true,\"ShowSubtitles\":false,\"SubtitleRevision\":123456"));
    TestTrue(TEXT("Subtitle state accepted"),FOdysseyFaceFrame::Parse(SubtitleState,Frame));
    TestTrue(TEXT("Subtitle state is explicit"),Frame.HasSubtitleState);TestFalse(TEXT("Subtitle visibility off"),Frame.ShowSubtitles);TestEqual(TEXT("Subtitle revision retained"),Frame.SubtitleRevision,123456.);
    TestFalse(TEXT("Invalid subtitle revision rejected"),FOdysseyFaceFrame::Parse(SubtitleState.Replace(TEXT(":123456"),TEXT(":-1")),Frame));
    TestTrue(TEXT("Authored head layer accepted"),FOdysseyFaceFrame::Parse(Json.Replace(TEXT("CTRL_expressions_jawOpen"),TEXT("ODYSSEY_head_HeadDirection_Lookleft")),Frame));
    TestFalse(TEXT("Unknown head control rejected"),FOdysseyFaceFrame::Parse(Json.Replace(TEXT("CTRL_expressions_jawOpen"),TEXT("ODYSSEY_head_unknown")),Frame));

    TestTrue(TEXT("Optional caption"),FOdysseyFaceFrame::Parse(Json.Replace(TEXT("\"Active\":true"),TEXT("\"Subtitle\":\"MEETRA: I was wrong.\",\"Active\":true")),Frame));
    TestEqual(TEXT("Caption retains speaker and dialogue"),Frame.Subtitle,FString(TEXT("MEETRA: I was wrong.")));
    TestFalse(TEXT("Non-text subtitle rejected"),FOdysseyFaceFrame::Parse(Json.Replace(TEXT("\"Active\":true"),TEXT("\"Subtitle\":42,\"Active\":true")),Frame));
    TestTrue(TEXT("Old sender clears caption"),FOdysseyFaceFrame::Parse(Json,Frame));TestTrue(TEXT("No stale subtitle"),Frame.Subtitle.IsEmpty());
    TestEqual(TEXT("Named jaw value"),Frame.Curves.FindRef(TEXT("CTRL_expressions_jawOpen")),.7f);
    TestFalse(TEXT("Missing envelope"),FOdysseyFaceFrame::Parse(TEXT("{}"),Frame));
    TestFalse(TEXT("Unsupported version"),FOdysseyFaceFrame::Parse(Json.Replace(TEXT("\"Version\":1"),TEXT("\"Version\":2")),Frame));
    TestFalse(TEXT("Out-of-range control"),FOdysseyFaceFrame::Parse(Json.Replace(TEXT(":0.7"),TEXT(":1.7")),Frame));
    TestFalse(TEXT("Negative time"),FOdysseyFaceFrame::Parse(Json.Replace(TEXT(":2.25"),TEXT(":-2.25")),Frame));
    TestFalse(TEXT("Invalid session"),FOdysseyFaceFrame::Parse(Json.Replace(TEXT("123456781234123412341234567890ab"),TEXT("bad")),Frame));
    TestFalse(TEXT("Unbounded input"),FOdysseyFaceFrame::Parse(FString::ChrN(262145,TCHAR('x')),Frame));
    TestEqual(TEXT("Invalid frames preserve previous snapshot"),Frame.Seconds,2.25);
    return true;
}

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyFaceRigTest, "Odyssey.LipSync.MetaHumanDeformation", EAutomationTestFlags::EditorContext | EAutomationTestFlags::EngineFilter)
bool FOdysseyFaceRigTest::RunTest(const FString&)
{
    auto* Source = LoadObject<USkeletalMesh>(nullptr, TEXT("/MetaHumanCharacter/Face/SKM_Face.SKM_Face"));
    if (!TestNotNull(TEXT("Installed MetaHuman head"), Source)) return false;
    TStrongObjectPtr<USkeletalMesh> Mesh(DuplicateObject<USkeletalMesh>(Source, GetTransientPackage()));
    auto* DNA = Cast<UDNAAsset>(Mesh->GetAssetUserDataOfClass(UDNAAsset::StaticClass()));
    if (!DNA)
    {
        DNA = GetDNAAssetFromFile(FPaths::EnginePluginsDir()/TEXT("MetaHuman/MetaHumanCharacter/Content/Face/IdentityTemplate/SKM_Face.dna"), Mesh.Get());
        if (DNA) Mesh->AddAssetUserData(DNA);
    }
    if (!TestNotNull(TEXT("Character DNA"), DNA)) return false;
    auto Reader = DNA->GetBehaviorReader();
    if (!TestTrue(TEXT("DNA behavior reader"), Reader.IsValid())) return false;
    AddInfo(FString::Printf(TEXT("DNA: %u joints, %u raw controls, %u joint groups"), Reader->GetJointCount(), Reader->GetRawControlCount(), Reader->GetJointGroupCount()));
    FPreviewScene Scene(FPreviewScene::ConstructionValues().SetCreatePhysicsScene(false));
    auto* Face = NewObject<USkeletalMeshComponent>();
    Face->SetSkeletalMesh(Mesh.Get()); Face->SetDisablePostProcessBlueprint(true);
    Scene.AddComponent(Face, FTransform::Identity);
    Face->SetAnimInstanceClass(UOdysseyFaceAnimInstance::StaticClass());
    Face->SetUpdateAnimationInEditor(true); Face->SetForcedLOD(1);
    Face->TickAnimation(1.f/30.f, false); Face->RefreshBoneTransforms();
    const int32 Jaw = Face->GetBoneIndex(TEXT("FACIAL_C_Jaw"));
    if (!TestTrue(TEXT("Jaw bone exists"), Jaw != INDEX_NONE)) return false;
    const FTransform Neutral = Face->GetBoneTransform(Jaw);
    FOdysseyFaceCamera SpeechCamera;
    TestFalse(TEXT("Missing face has safe framing fallback"),SpeechCamera.Initialize(nullptr));
    TestTrue(TEXT("Installed template supplies speech landmarks"),SpeechCamera.Initialize(Face));
    TestTrue(TEXT("Speech height is facial, not a root grouping bone"),SpeechCamera.FaceHeight>5&&SpeechCamera.FaceHeight<20);
    TestTrue(TEXT("Speech angle shows nose toward viewer left"),SpeechCamera.Location(45,1).X>SpeechCamera.Target.X);
    TestTrue(TEXT("Speech framing finite"),!SpeechCamera.Location(45,1).ContainsNaN());
    TestTrue(TEXT("Wide viewport increases distance to retain jaw"),(SpeechCamera.Location(45,2)-SpeechCamera.Target).Size()>(SpeechCamera.Location(45,1)-SpeechCamera.Target).Size());
    AddInfo(FString::Printf(TEXT("Speech target: %s; eye-chin height: %.3f"),*SpeechCamera.Target.ToString(),SpeechCamera.FaceHeight));
    FOdysseyFaceInspection Inspector(Face);
    if(!TestNotNull(TEXT("Independent inspection component"),Inspector.Face))return false;
    auto* OriginalMaterial=Face->GetMaterial(0);
    TestEqual(TEXT("Anatomical labels cover actual mesh"),Inspector.Regions.Labels.Num(),static_cast<int32>(Inspector.Weights.Vertices));
    for(auto Region:{EOdysseyFaceRegion::LeftEye,EOdysseyFaceRegion::RightEye,EOdysseyFaceRegion::LeftLid,EOdysseyFaceRegion::RightLid,EOdysseyFaceRegion::UpperLip})
    {
        int32 Count=0;for(auto Label:Inspector.Regions.Labels)if(Label==Region)++Count;
        AddInfo(FString::Printf(TEXT("Region %s: %d vertices"),*FOdysseyFaceRegions::Name(Region),Count));
        TestTrue(TEXT("Installed head has expected anatomical region"),Count>0);
    }
    const auto NeutralPositions=Inspector.Regions.Positions;
    TestTrue(TEXT("Initial inspection follows shaded pose"),Neutral.Equals(Inspector.Face->GetBoneTransform(Jaw),1.e-4));
    auto Display=Inspector.Settings;Display.Mode=TEXT("Bone weights");
    TestTrue(TEXT("Bone weight mode applies"),Inspector.Apply(Display));
    TestTrue(TEXT("Actual skin buffer is readable"),Inspector.Weights.Available);
    TestTrue(TEXT("Vertex weights are normalized"),Inspector.Weights.Maximum>=0 && Inspector.Weights.Maximum<=1.0001f);
    TestTrue(TEXT("Inspection leaves shaded material unchanged"),OriginalMaterial==Face->GetMaterial(0));
    bool FoundWeightedBone=false;
    for(int32 Bone=0;Bone<Face->GetNumBones()&&!FoundWeightedBone;++Bone)
    {
        const auto Stats=FOdysseyFaceInspection::ReadWeights(Face,0,Bone);
        if(Stats.Influenced>0)
        {
            FoundWeightedBone=true;
            AddInfo(FString::Printf(TEXT("Direct weights: %s, %u/%u vertices, maximum %.3f"),*Face->GetBoneName(Bone).ToString(),Stats.Influenced,Stats.Vertices,Stats.Maximum));
            TestTrue(TEXT("Influenced count bounded by vertex count"),Stats.Influenced<=Stats.Vertices);
        }
    }
    TestTrue(TEXT("Installed head contains direct bone weights"),FoundWeightedBone);
    Display.Bone=TEXT("not_a_bone");
    TestFalse(TEXT("Missing bone rejected"),Inspector.Apply(Display));
    TestEqual(TEXT("Invalid bone does not change display state"),Inspector.Settings.Bone,FString(TEXT("FACIAL_C_Jaw")));
    Display=Inspector.Settings;Display.LOD=Inspector.LODCount();
    TestFalse(TEXT("Missing LOD rejected"),Inspector.Apply(Display));
    auto* Instance = CastChecked<UOdysseyFaceAnimInstance>(Face->GetAnimInstance());
    Instance->Controls.Add(TEXT("CTRL_expressions_jawOpen"), 0.8f);
    Face->TickAnimation(1.f/30.f, false); Face->RefreshBoneTransforms();
    const FTransform Open = Face->GetBoneTransform(Jaw);
    Inspector.Synchronize(Face);
    Inspector.Regions.UpdatePose(Inspector.Face);
    bool Moved=false;for(int32 I=0;I<NeutralPositions.Num();++I)if(!NeutralPositions[I].Equals(Inspector.Regions.Positions[I],.001f)){Moved=true;break;}
    TestTrue(TEXT("Pick geometry follows RigLogic deformation"),Moved);
    TestTrue(TEXT("Animated bone-weight view follows exact leader jaw transform"),Open.Equals(Inspector.Face->GetBoneTransform(Jaw),1.e-4));
    TestEqual(TEXT("Corrective morph count follows leader"),Inspector.Face->MorphTargetWeights.Num(),Face->MorphTargetWeights.Num());
    TestTrue(TEXT("Corrective morph values follow leader"),Inspector.Face->MorphTargetWeights==Face->MorphTargetWeights);
    Display=Inspector.Settings;Display.Mode=TEXT("Solid");Display.MeshColor=FLinearColor::Green;
    TestTrue(TEXT("Leaving weight mode restores independent solid material"),Inspector.Apply(Display));
    TestFalse(TEXT("Weight overlay disabled in solid mode"),Inspector.Face->bDrawBoneInfluences);
    TestTrue(TEXT("Colour change leaves shaded material unchanged"),OriginalMaterial==Face->GetMaterial(0));
    FBox3f FullDetailBounds(ForceInit);for(const auto& Point:Inspector.Regions.Positions)FullDetailBounds+=Point;
    const FBox3f AllowedBounds=FullDetailBounds.ExpandBy(2.f);
    Display.Mode=TEXT("Anatomy wire");uint32 PreviousTriangles=MAX_uint32;
    for(int32 LOD=0;LOD<Inspector.LODCount();++LOD)
    {
        Display.LOD=LOD;
        TestTrue(TEXT("Available inspection LOD accepted"),Inspector.Apply(Display));
        Inspector.Synchronize(Face);Inspector.Regions.UpdatePose(Inspector.Face);
        bool Inside=true;
        for(const auto& Point:Inspector.Regions.Positions)if(Point.ContainsNaN()||!AllowedBounds.IsInsideOrOn(Point)){Inside=false;break;}
        TestTrue(FString::Printf(TEXT("LOD %d deformation remains inside facial bounds (no origin spikes)"),LOD),Inside);
        const uint32 Triangles=Inspector.TriangleCount(LOD);
        TestTrue(TEXT("Each detail level reduces visible triangles"),Triangles>0&&Triangles<PreviousTriangles);
        TestEqual(TEXT("Triangle count agrees with pick geometry"),Triangles,static_cast<uint32>(Inspector.Regions.Indices.Num()/3));
        PreviousTriangles=Triangles;
        AddInfo(Inspector.DetailLabel(LOD));
        TestEqual(TEXT("Rendered inspection LOD matches selection"),Inspector.Face->GetPredictedLODLevel(),LOD);
        TestEqual(TEXT("Shaded head keeps full-detail LOD"),Face->GetPredictedLODLevel(),0);
    }
    AddInfo(FString::Printf(TEXT("Jaw neutral: %s; open: %s"), *Neutral.ToString(), *Open.ToString()));
    TestFalse(TEXT("RigLogic deforms jaw from raw voice control"), Neutral.Equals(Open, 1.e-4));
    Instance->Controls.Empty();Face->TickAnimation(1.f/30.f,false);Face->RefreshBoneTransforms();
    TestTrue(TEXT("Clearing controls restores neutral"),Neutral.Equals(Face->GetBoneTransform(Jaw),1.e-4));
    FOdysseyHeadMotion HeadMotion;
    if(TestTrue(TEXT("Head layer loads installed motion"),HeadMotion.Load(TEXT("/MetaHumanCharacter/Optional/Animation/TemplateAnimations/Expression_Loops/SadA/mhc_mh002_fmn_b_facialloop_sad_f_s001.mhc_mh002_fmn_b_facialloop_sad_f_s001"),TEXT("SadA"))))
    {
        Instance->Controls.Add(TEXT("CTRL_expressions_jawOpen"),.8f);
        Face->TickAnimation(1.f/30.f,false);Face->RefreshBoneTransforms();
        const int32 HeadIndex=Face->GetBoneIndex(TEXT("head"));
        const FTransform StillHead=Face->GetBoneTransform(HeadIndex);
        const FTransform SpeakingJaw=Face->GetBoneSpaceTransforms()[Jaw];
        Instance->HeadMotion=HeadMotion.Evaluate(2);Instance->HeadMotionWeight=1;
        Face->TickAnimation(1.f/30.f,false);Face->RefreshBoneTransforms();Inspector.Synchronize(Face);
        TestFalse(TEXT("Skeletal head motion reaches actual rendered head"),Face->GetBoneTransform(HeadIndex).Equals(StillHead,1.e-4));
        TestTrue(TEXT("Head layer preserves RigLogic jaw articulation"),Face->GetBoneSpaceTransforms()[Jaw].Equals(SpeakingJaw,1.e-4));
        TestTrue(TEXT("Topology shares shaded head motion"),Face->GetBoneTransform(HeadIndex).Equals(Inspector.Face->GetBoneTransform(HeadIndex),1.e-4));
        Instance->HeadMotionWeight=0;Face->TickAnimation(1.f/30.f,false);Face->RefreshBoneTransforms();
        TestTrue(TEXT("Zero head weight restores speech-only head"),Face->GetBoneTransform(HeadIndex).Equals(StillHead,1.e-4));
    }
    TMap<int32,FTransform> UpperLipBefore;
    for(int32 I=0;I<Face->GetNumBones();++I)if(Face->GetBoneName(I).ToString().Contains(TEXT("LipUpper")))UpperLipBefore.Add(I,Face->GetBoneTransform(I));
    TestTrue(TEXT("Upper lip bones found"),UpperLipBefore.Num()>0);
    Instance->Controls.Add(TEXT("CTRL_expressions_mouthUpperLipTowardsTeethL"),.7f);
    Instance->Controls.Add(TEXT("CTRL_expressions_mouthUpperLipTowardsTeethR"),.7f);
    Face->TickAnimation(1.f/30.f,false);Face->RefreshBoneTransforms();
    bool UpperLipMoved=false;for(const auto& Pair:UpperLipBefore)if(!Pair.Value.Equals(Face->GetBoneTransform(Pair.Key),1.e-5)){UpperLipMoved=true;break;}
    TestTrue(TEXT("Installed DNA responds to upper-lip lowering controls"),UpperLipMoved);
    Scene.RemoveComponent(Face);
    return true;
}
IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyFaceRegionsTest, "Odyssey.LipSync.FaceRegions", EAutomationTestFlags::EditorContext | EAutomationTestFlags::EngineFilter)
bool FOdysseyFaceRegionsTest::RunTest(const FString&)
{
    TestTrue(TEXT("Lid takes precedence over eye name"),FOdysseyFaceRegions::ClassifyBone(TEXT("FACIAL_L_EyelidUpperA"))==EOdysseyFaceRegion::LeftLid);
    TestTrue(TEXT("Eye white"),FOdysseyFaceRegions::Color(EOdysseyFaceRegion::RightEye)==FLinearColor::White);
    TestTrue(TEXT("Eyelid red"),FOdysseyFaceRegions::Color(EOdysseyFaceRegion::LeftLid).R==1.f);
    for(int32 I=0;I<static_cast<int32>(EOdysseyFaceRegion::Count);++I)
        TestFalse(TEXT("No anatomical group uses hover yellow"),FOdysseyFaceRegions::Color(static_cast<EOdysseyFaceRegion>(I)).Equals(FLinearColor(1,1,0),.1f));
    FOdysseyFaceRegions Mesh;
    Mesh.Positions={FVector3f(-1,-1,0),FVector3f(1,-1,0),FVector3f(0,1,0),FVector3f(-1,-1,1),FVector3f(1,-1,1),FVector3f(0,1,1)};
    Mesh.Labels={EOdysseyFaceRegion::LeftEye,EOdysseyFaceRegion::LeftEye,EOdysseyFaceRegion::LeftEye,EOdysseyFaceRegion::LeftLid,EOdysseyFaceRegion::LeftLid,EOdysseyFaceRegion::LeftLid};
    Mesh.Indices={0,1,2,3,4,5};
    TestEqual(TEXT("Nearest surface wins regardless of triangle order"),Mesh.Pick(FVector(0,0,2),FVector(0,0,-1)),static_cast<int32>(EOdysseyFaceRegion::LeftLid));
    TestEqual(TEXT("Background clears highlight"),Mesh.Pick(FVector(5,0,2),FVector(0,0,-1)),INDEX_NONE);
    TestEqual(TEXT("Triangles behind ray ignored"),Mesh.Pick(FVector(0,0,2),FVector(0,0,1)),INDEX_NONE);
    const auto Colors=Mesh.VertexColors();
    TestEqual(TEXT("Encoded region ID"),static_cast<int32>(Colors[3].A),static_cast<int32>(EOdysseyFaceRegion::LeftLid)+1);
    return true;
}
IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyBackgroundPreviewTest, "Odyssey.LipSync.BackgroundPlayback", EAutomationTestFlags::EditorContext | EAutomationTestFlags::EngineFilter)
bool FOdysseyBackgroundPreviewTest::RunTest(const FString&)
{
    auto* Settings=GetMutableDefault<UEditorPerformanceSettings>();
    const bool Original=Settings->bThrottleCPUWhenNotForeground;
    Settings->bThrottleCPUWhenNotForeground=true;
    {
        FOdysseyFacePlaybackPolicy First;
        TestFalse(TEXT("Unfocused preview keeps realtime rendering"),Settings->bThrottleCPUWhenNotForeground);
        {FOdysseyFacePlaybackPolicy Second;}
        TestFalse(TEXT("Closing another preview retains background playback"),Settings->bThrottleCPUWhenNotForeground);
    }
    TestTrue(TEXT("Last preview restores previous editor preference"),Settings->bThrottleCPUWhenNotForeground);
    Settings->bThrottleCPUWhenNotForeground=Original;
    return true;
}
IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyInteractionPlaybackTest, "Odyssey.LipSync.InteractionPlayback", EAutomationTestFlags::EditorContext | EAutomationTestFlags::EngineFilter)
bool FOdysseyInteractionPlaybackTest::RunTest(const FString&)
{
    auto& Throttle=FSlateThrottleManager::Get();
    // This is the same request Slate holds from handled mouse-down until release.
    auto MouseHold=Throttle.EnterResponsiveMode();
    const bool Before=Throttle.IsAllowingExpensiveTasks();
    TestFalse(TEXT("Mouse hold reproduces suppressed viewport updates without preview"),Before);
    {
        FOdysseyFacePlaybackPolicy First;
        TestTrue(TEXT("Held controls allow viewport animation"),Throttle.IsAllowingExpensiveTasks());
        {
            FOdysseyFacePlaybackPolicy Replacement;
            auto Popup=Throttle.EnterResponsiveMode();
            TestTrue(TEXT("Nested popup throttling cannot freeze playback"),Throttle.IsAllowingExpensiveTasks());
            Throttle.LeaveResponsiveMode(Popup);
        }
        TestTrue(TEXT("Head replacement or closing another preview retains exemption"),Throttle.IsAllowingExpensiveTasks());
    }
    TestEqual(TEXT("Closing final preview restores existing mouse-hold throttle"),Throttle.IsAllowingExpensiveTasks(),Before);
    Throttle.DisableThrottle(true); // An unrelated editor tool owns this exemption.
    {FOdysseyFacePlaybackPolicy Reopened;}
    TestTrue(TEXT("Closing preview preserves another tool's exemption"),Throttle.IsAllowingExpensiveTasks());
    Throttle.DisableThrottle(false);
    TestEqual(TEXT("Repeated preview lifetimes do not leak an exemption"),Throttle.IsAllowingExpensiveTasks(),Before);
    Throttle.LeaveResponsiveMode(MouseHold);
    TestTrue(TEXT("Mouse release resumes normal editor work"),Throttle.IsAllowingExpensiveTasks());
    return true;
}
IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyFaceBlendTest, "Odyssey.LipSync.ExpressionComposition", EAutomationTestFlags::EditorContext | EAutomationTestFlags::EngineFilter)
bool FOdysseyFaceBlendTest::RunTest(const FString&)
{
    for(auto Mode:{EOdysseyFaceBlendMode::Blend,EOdysseyFaceBlendMode::Add,EOdysseyFaceBlendMode::Multiply})
        TestEqual(TEXT("Zero weight preserves speech"),FOdysseyFacePoseLibrary::Compose(.4f,.8f,0,Mode),.4f);
    TestTrue(TEXT("Weighted blend"),FMath::IsNearlyEqual(FOdysseyFacePoseLibrary::Compose(.4f,.8f,.5f,EOdysseyFaceBlendMode::Blend),.6f));
    TestTrue(TEXT("Weighted add"),FMath::IsNearlyEqual(FOdysseyFacePoseLibrary::Compose(.4f,.8f,.5f,EOdysseyFaceBlendMode::Add),.8f));
    TestTrue(TEXT("Weighted multiply"),FMath::IsNearlyEqual(FOdysseyFacePoseLibrary::Compose(.4f,.8f,.5f,EOdysseyFaceBlendMode::Multiply),.36f,1.e-6f));
    TestEqual(TEXT("Add clamps DNA range"),FOdysseyFacePoseLibrary::Compose(.9f,.8f,1,EOdysseyFaceBlendMode::Add),1.f);
    const FName Brow(TEXT("CTRL_expressions_browDownL")),Jaw(TEXT("CTRL_expressions_jawOpen"));
    FOdysseyFacePoseLibrary Model(TSet<FName>{Brow,Jaw});Model.Active=true;Model.Intensity=.5f;
    Model.Curves.FindOrAdd(Brow).AddKey(0,.8f);Model.Curves.FindOrAdd(Jaw).AddKey(0,.8f);
    for(auto Mode:{EOdysseyFaceBlendMode::Blend,EOdysseyFaceBlendMode::Add,EOdysseyFaceBlendMode::Multiply})
    {
        Model.BlendMode=Mode;TMap<FName,float> Speech{{Brow,.4f},{Jaw,.7f}};Model.Blend(Speech,0);
        TestEqual(TEXT("All modes protect incoming jaw"),Speech.FindRef(Jaw),.7f);
        TestTrue(TEXT("Selected composition reaches brows"),FMath::IsNearlyEqual(Speech.FindRef(Brow),FOdysseyFacePoseLibrary::Compose(.4f,.8f,.5f,Mode)));
    }
    return true;
}
IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyFaceTransportTest, "Odyssey.LipSync.ExpressionTransport", EAutomationTestFlags::EditorContext | EAutomationTestFlags::EngineFilter)
bool FOdysseyFaceTransportTest::RunTest(const FString&)
{
    FOdysseyFacePoseLibrary Model(TSet<FName>{});Model.Active=true;Model.Duration=10;
    Model.Seek(2,100,200);Model.SetPlaying(true,100,200);
    TestEqual(TEXT("Independent expression advances while speech stays still"),Model.EvaluateTime(100,203),5.);
    Model.SetPlaying(false,100,203);
    TestEqual(TEXT("Paused expression holds while speech advances"),Model.EvaluateTime(106,209),5.);
    Model.Seek(7.25,106,209);
    TestEqual(TEXT("Scrub positions exactly"),Model.EvaluateTime(106,209),7.25);
    Model.SetPlaying(true,106,209);
    TestEqual(TEXT("Loop wraps"),Model.EvaluateTime(106,213),1.25);
    Model.SetFollowSpeech(true,106,213);
    TestEqual(TEXT("Follow speech immediately uses current audio phase"),Model.EvaluateTime(106,220),6.);
    TestEqual(TEXT("Follow speech advances with audio"),Model.EvaluateTime(108,221),8.);
    TestEqual(TEXT("Audio restart has no anchor catch-up delay"),Model.EvaluateTime(.2,221.1),.2);
    TestEqual(TEXT("Audio seek follows immediately"),Model.EvaluateTime(43,221.2),3.);
    Model.SetPlaying(false,43,221.2);
    Model.SetFollowSpeech(true,25.5,221.3);
    TestTrue(TEXT("Enabling follow automatically starts an active layer"),Model.Playing);
    TestEqual(TEXT("Enabling follow on paused layer synchronizes immediately"),Model.PoseTime,5.5);
    Model.SetLoop(false,108,221);
    TestEqual(TEXT("Non-looping follow holds end while audio is beyond clip"),Model.EvaluateTime(120,222),10.);
    TestTrue(TEXT("Follow remains armed for audio restart"),Model.Playing);
    TestEqual(TEXT("Non-looping follow resumes on backward audio seek"),Model.EvaluateTime(.5,223),.5);
    Model.SetFollowSpeech(false,.5,223);
    TestEqual(TEXT("Leaving follow preserves current pose"),Model.EvaluateTime(.5,223),.5);
    TestEqual(TEXT("Independent non-looping animation stops at end"),Model.EvaluateTime(.5,240),10.);
    TestFalse(TEXT("End pauses transport"),Model.Playing);
    Model.SetPlaying(true,120,222);
    TestEqual(TEXT("Play from end restarts"),Model.EvaluateTime(120,222),0.);
    Model.Seek(-5,120,222);TestEqual(TEXT("Negative seek clamps"),Model.PoseTime,0.);
    Model.Clear();TestFalse(TEXT("Clear stops transport"),Model.Playing);
    return true;
}
IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyFacePoseLibraryTest, "Odyssey.LipSync.PoseLibrary", EAutomationTestFlags::EditorContext | EAutomationTestFlags::EngineFilter)
bool FOdysseyFacePoseLibraryTest::RunTest(const FString&)
{
    const FName Brow(TEXT("CTRL_expressions_browDownL")),Jaw(TEXT("CTRL_expressions_jawOpen"));
    TMap<FName,float> Pose{{Brow,.75f},{Jaw,.8f}},Decoded;
    FString Name;
    TestTrue(TEXT("Custom pose round trip"),FOdysseyFacePoseLibrary::ParseCustom(FOdysseyFacePoseLibrary::WriteCustom(TEXT("Determined"),Pose),Name,Decoded));
    TestEqual(TEXT("Custom pose name"),Name,FString(TEXT("Determined")));
    TestEqual(TEXT("Custom brow value"),Decoded.FindRef(Brow),.75f);
    const FString Before=Name;
    TestFalse(TEXT("Malformed custom controls rejected"),FOdysseyFacePoseLibrary::ParseCustom(TEXT("{\"Format\":\"odyssey.face-pose\",\"Version\":1,\"Name\":\"Bad\",\"Controls\":{\"CTRL_expressions_jawOpen\":2}}"),Name,Decoded));
    TestEqual(TEXT("Malformed pose preserves previous output"),Name,Before);
    TestTrue(TEXT("Brows are safe during speech"),FOdysseyFacePoseLibrary::IsSpeechSafe(Brow));
    TestFalse(TEXT("Jaw protected from expression override"),FOdysseyFacePoseLibrary::IsSpeechSafe(Jaw));
    FOdysseyFacePoseLibrary Library(TSet<FName>{Brow,Jaw},FPaths::ProjectSavedDir()/TEXT("Automation/OdysseyPoses")/FGuid::NewGuid().ToString(EGuidFormats::Digits));
    Library.Active=true;Library.Intensity=.5f;Library.Curves.FindOrAdd(Brow).AddKey(0,1);Library.Curves.FindOrAdd(Jaw).AddKey(0,0);
    TMap<FName,float> Controls{{Brow,0},{Jaw,.7f}};Library.Blend(Controls,0);
    TestEqual(TEXT("Pose intensity blends upper face"),Controls.FindRef(Brow),.5f);
    TestEqual(TEXT("Speech jaw retained"),Controls.FindRef(Jaw),.7f);
    Library.ProtectSpeech=false;Library.Blend(Controls,0);TestEqual(TEXT("Explicit full face audition can blend jaw"),Controls.FindRef(Jaw),.35f);
    Library.Clear();TestFalse(TEXT("Clear disables audition"),Library.Active);
    Library.ProtectSpeech=true;
    TestTrue(TEXT("Custom pose saved atomically"),Library.SaveCurrent(TEXT("Automation brow pose"),Pose));
    TestEqual(TEXT("Saved custom pose discovered"),Library.Custom.Num(),1);
    if(Library.Custom.Num()==1)
    {
        TestTrue(TEXT("Saved pose loads through library selection"),Library.Select(*Library.Custom[0],0));
        TestFalse(TEXT("Protected custom pose excludes jaw"),Library.PoseCurves.Contains(Jaw));
        IFileManager::Get().Delete(*Library.Custom[0]->Path);
    }
    IFileManager::Get().DeleteDirectory(*Library.CustomDirectory,false,false);
    FOdysseyFacePoseEntry Entry;Entry.Label=TEXT("Installed happy pose");Entry.Kind=TEXT("AnimSequence");Entry.Path=TEXT("/MetaHumanCharacter/Optional/Animation/TemplateAnimations/Facial_Poses/Happy/mhc_mh002_fmn_f_gpf_happy_s001.mhc_mh002_fmn_f_gpf_happy_s001");
    TestTrue(TEXT("Installed MetaHuman pose has matching actual animation curves"),Library.Select(Entry,0));
    TestTrue(TEXT("Installed facial pose is held independently of loop transport"),Library.Duration==0&&!Library.PoseCurves.IsEmpty());
    AddInfo(FString::Printf(TEXT("Installed pose: %d supported curves, %.3f seconds"),Library.PoseCurves.Num(),Library.Duration));
    return true;
}
IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseySpeechBlendTest,"Odyssey.LipSync.SpeechTransitionBlend",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseySpeechBlendTest::RunTest(const FString&)
{
    FOdysseySpeechBlend Blend;FOdysseyFaceFrame Frame;Frame.Seconds=1;
    auto& B=Frame.Transition;B.Valid=true;B.Start=.8;B.Boundary=1;B.End=1.2;
    const FName Jaw(TEXT("CTRL_expressions_jawOpen")),Seal(TEXT("CTRL_expressions_mouthLipsTogetherUL")),Eye(TEXT("CTRL_expressions_eyeBlinkL"));
    B.From.Add(Jaw,0);B.To.Add(Jaw,1);B.From.Add(Eye,0);B.To.Add(Eye,1);
    Frame.Curves.Add(Jaw,.8f);Frame.Curves.Add(Seal,0);Frame.Curves.Add(Eye,.8f);
    auto Pose=Frame.Curves;Blend.Apply(Frame,Pose);TestTrue(TEXT("Boundary shape affects speech"),FMath::IsNearlyEqual(Pose[Jaw],.65f));TestEqual(TEXT("Eyes excluded"),Pose[Eye],.8f);
    auto Repeat=Frame.Curves;Blend.Apply(Frame,Repeat);TestEqual(TEXT("No playback history or seek dependence"),Repeat[Jaw],Pose[Jaw]);
    Frame.LivePreview=true;Pose=Frame.Curves;Blend.Apply(Frame,Pose);TestEqual(TEXT("Live slider values bypass speech smoothing"),Pose[Jaw],.8f);Frame.LivePreview=false;
    Blend.Enabled=false;Pose=Frame.Curves;Blend.Apply(Frame,Pose);TestEqual(TEXT("Bypass exact"),Pose[Jaw],.8f);Blend.Enabled=true;
    Frame.Curves[Seal]=1;Frame.Curves[Jaw]=0;Pose=Frame.Curves;Blend.Apply(Frame,Pose);TestEqual(TEXT("Bilabial contact holds"),Pose[Jaw],0.f);TestEqual(TEXT("Seal unchanged"),Pose[Seal],1.f);
    Frame.Curves[Seal]=0;Frame.Curves[Jaw]=.8f;B.From.Remove(Jaw);Pose=Frame.Curves;Blend.Apply(Frame,Pose);TestEqual(TEXT("Authored control omitted from context stays exact"),Pose[Jaw],.8f);B.From.Add(Jaw,0);
    B.Valid=false;Pose=Frame.Curves;Blend.Apply(Frame,Pose);TestEqual(TEXT("Silence/old sender bypass"),Pose[Jaw],.8f);B.Valid=true;
    Frame.Seconds=1.06;Pose=Frame.Curves;Blend.Apply(Frame,Pose);TestEqual(TEXT("Outside phoneme window unchanged"),Pose[Jaw],.8f);
    B.Word=true;Blend.WordMs=200;Pose=Frame.Curves;Blend.Apply(Frame,Pose);TestTrue(TEXT("Independent word window active"),!FMath::IsNearlyEqual(Pose[Jaw],.8f));
    Frame.Seconds=1.1;Pose=Frame.Curves;Blend.Apply(Frame,Pose);TestTrue(TEXT("Window edge continuous"),FMath::IsNearlyEqual(Pose[Jaw],.8f));
    TestTrue(TEXT("Settings round trip"),Blend.ApplyJson(Blend.ToJson()));
    const FString Previous=Blend.ToJson();TestFalse(TEXT("Invalid settings atomic"),Blend.ApplyJson(TEXT("{\"Strength\":0.2,\"WordMs\":999}")));TestEqual(TEXT("Failed patch preserves settings"),Blend.ToJson(),Previous);
    TestFalse(TEXT("Unknown setting rejected"),Blend.ApplyJson(TEXT("{\"Bogus\":0}")));
    Blend.Shape=TEXT("Linear");TestEqual(TEXT("Linear easing"),Blend.Ease(.25f),.25f);Blend.Shape=TEXT("SmoothStep");TestTrue(TEXT("Cubic easing"),Blend.Ease(.25f)<.25f);Blend.Shape=TEXT("SmootherStep");TestTrue(TEXT("Quintic easing"),Blend.Ease(.25f)<.15f);
    const FString Json=TEXT("{\"Format\":\"odyssey.face-frame\",\"Version\":1,\"Session\":\"123456781234123412341234567890ab\",\"Sequence\":1,\"Seconds\":1,\"Active\":true,\"Curves\":{},\"Transition\":{\"Start\":0.8,\"Boundary\":1,\"End\":1.2,\"Word\":true,\"From\":{\"CTRL_expressions_jawOpen\":0},\"To\":{\"CTRL_expressions_jawOpen\":1}}}");
    TestTrue(TEXT("Optional transition parses"),FOdysseyFaceFrame::Parse(Json,Frame));TestTrue(TEXT("Transition marked available"),Frame.Transition.Valid);
    TestFalse(TEXT("Old senders default to ordinary playback"),Frame.LivePreview);
    TestTrue(TEXT("Live slider flag parses"),FOdysseyFaceFrame::Parse(Json.Replace(TEXT("\"Active\":true"),TEXT("\"Active\":true,\"LivePreview\":true")),Frame));TestTrue(TEXT("Live slider flag retained"),Frame.LivePreview);
    TestFalse(TEXT("Malformed live flag rejected"),FOdysseyFaceFrame::Parse(Json.Replace(TEXT("\"Active\":true"),TEXT("\"Active\":true,\"LivePreview\":1")),Frame));
    TestFalse(TEXT("Reversed boundary rejected"),FOdysseyFaceFrame::Parse(Json.Replace(TEXT("\"Boundary\":1"),TEXT("\"Boundary\":2")),Frame));
    TestFalse(TEXT("Invalid endpoint value rejected"),FOdysseyFaceFrame::Parse(Json.Replace(TEXT("jawOpen\":1"),TEXT("jawOpen\":3")),Frame));
    return true;
}
#endif

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyAppearanceThumbnailTest, "Odyssey.LipSync.AppearanceThumbnails", EAutomationTestFlags::EditorContext | EAutomationTestFlags::EngineFilter)
bool FOdysseyAppearanceThumbnailTest::RunTest(const FString&)
{
    TestTrue(TEXT("No-hair thumbnail"),SOdysseyFaceAppearance::LoadThumbnail(TEXT("")).IsValid());
    for(bool Hair:{false,true})
    {
        const auto Assets=FOdysseyFaceAppearance::Discover(Hair);
        TestTrue(TEXT("Installed presets discovered"),Assets.Num()>0);
        for(const FString& Asset:Assets)TestTrue(*Asset,SOdysseyFaceAppearance::LoadThumbnail(Asset).IsValid());
    }
    return true;
}
