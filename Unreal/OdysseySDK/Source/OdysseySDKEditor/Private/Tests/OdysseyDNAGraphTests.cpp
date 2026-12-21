// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "Misc/AutomationTest.h"
#include "../OdysseyDNAAnimationGraph.h"
#include "AnimGraphNode_OdysseyDNA.h"
#include "../OdysseyFaceFrame.h"
#include "../OdysseyFacePoseLibrary.h"
#include "../OdysseyDNAAssets.h"
#include "OdysseyDNABlueprintLibrary.h"
#include "Misc/Guid.h"
#include "Animation/AnimBlueprint.h"
#include "Animation/AnimSequence.h"
#include "Animation/AnimData/IAnimationDataModel.h"
#include "Engine/SkeletalMesh.h"
#include "Kismet2/KismetEditorUtilities.h"
#include "UObject/StrongObjectPtr.h"

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyDNAGraphMathTest,"Odyssey.DNA.AnimationGraphMath",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseyDNAGraphMathTest::RunTest(const FString&)
{
    const FName Jaw(TEXT("CTRL_expressions_jawOpen")),Eye(TEXT("CTRL_expressions_eyeLookRightL"));
    FOdysseyDNAPerformance Speech,Camera;Speech.Curves.Add(Jaw,.8f);Speech.Curves.Add(Eye,.1f);Camera.Curves.Add(Jaw,.1f);Camera.Curves.Add(Eye,.9f);
    auto Mixed=FOdysseyDNAEvaluation::Mix(Speech,Camera,.5f,EOdysseyDNAMix::Blend,true);
    TestEqual(TEXT("Speech protection preserves jaw"),Mixed.Curves.FindRef(Jaw),.8f);
    TestTrue(TEXT("Camera eyes blend over speech"),FMath::IsNearlyEqual(Mixed.Curves.FindRef(Eye),.5f,1.e-6f));
    Camera.BoneDeltas.Add(TEXT("head"),FTransform(FRotator(0,30,0),FVector(1,0,0)));
    const auto Eyes=FOdysseyDNAEvaluation::Mask(Camera,EOdysseyDNARegion::Eyes,NAME_None);
    TestFalse(TEXT("Eyes mask excludes mouth"),Eyes.Curves.Contains(Jaw));TestTrue(TEXT("Eyes mask excludes head"),Eyes.BoneDeltas.IsEmpty());
    TestTrue(TEXT("Friendly control includes positive axis"),FOdysseyDNAEvaluation::Matches(Eye,EOdysseyDNARegion::SelectedControl,TEXT("Eyes / Gaze left / right (left)")));
    TestTrue(TEXT("Friendly control includes negative axis"),FOdysseyDNAEvaluation::Matches(TEXT("CTRL_expressions_eyeLookLeftL"),EOdysseyDNARegion::SelectedControl,TEXT("Eyes / Gaze left / right (left)")));
    TestFalse(TEXT("Friendly control retains independent other eye"),FOdysseyDNAEvaluation::Matches(TEXT("CTRL_expressions_eyeLookRightR"),EOdysseyDNARegion::SelectedControl,TEXT("Eyes / Gaze left / right (left)")));
    TestEqual(TEXT("A midpoint eased"),FOdysseyDNAEvaluation::Envelope(.5,0,1,2,1),.5);
    TestEqual(TEXT("B hold"),FOdysseyDNAEvaluation::Envelope(2,0,1,2,1),1.);
    TestEqual(TEXT("C release"),FOdysseyDNAEvaluation::Envelope(3.5,0,1,2,1),.5);
    TestEqual(TEXT("End neutral"),FOdysseyDNAEvaluation::Envelope(4,0,1,2,1),0.);
    TestEqual(TEXT("Backward scrub repeats"),FOdysseyDNAEvaluation::Envelope(.5,0,1,2,1),.5);
    TestEqual(TEXT("Loop phase uses seconds"),FOdysseyDNAEvaluation::Envelope(4.5,0,1,2,1,true),.5);
    TestEqual(TEXT("Invalid duration neutral"),FOdysseyDNAEvaluation::Envelope(1,0,-1,2,1),0.);
    TestEqual(TEXT("Before offset neutral"),FOdysseyDNAEvaluation::Envelope(1,2,1,2,1),0.);
    TestTrue(TEXT("Target helper understands MetaHuman forward axis"),UOdysseyDNABlueprintLibrary::DirectionToTarget(FVector::ZeroVector,FVector(0,10,0),FTransform::Identity).Equals(FVector::ForwardVector,.001));
    return true;
}

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyDNAGraphIntegrationTest,"Odyssey.DNA.AnimationBlueprintEvaluation",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseyDNAGraphIntegrationTest::RunTest(const FString&)
{
    TStrongObjectPtr<USkeletalMesh> Mesh(LoadObject<USkeletalMesh>(nullptr,TEXT("/MetaHumanCharacter/Face/SKM_Face.SKM_Face")));
    if(!TestTrue(TEXT("Installed face mesh available"),Mesh.IsValid()))return false;
    FString Error;TStrongObjectPtr<UAnimBlueprint> BP(FOdysseyDNAAnimationGraph::Create(Mesh.Get(),TEXT("DNA_GraphRegression"),Error,false));
    if(!TestTrue(*Error,BP.IsValid()))return false;
    auto Host=MakeShared<FOdysseyDNAAnimationGraph>();if(!TestTrue(TEXT("Select compiled Blueprint"),Host->Select(BP->GetPathName())))return false;
    Host->Enabled=true;FOdysseyDNAInputs Inputs;Inputs.Seconds=1.5;Inputs.Character=TEXT("VITIATE");
    const FName Jaw(TEXT("CTRL_expressions_jawOpen"));auto& Frame=Inputs.Sources.Add(EOdysseyDNASource::CurrentPerformance);Frame.Curves.Add(Jaw,.8f);
    Frame.BoneDeltas.Add(TEXT("head"),FTransform(FRotator(0,12,0),FVector(.2,.1,0)));
    FOdysseyDNAPerformance Output;
    if(!TestTrue(*Host->Status,Host->Evaluate(Mesh.Get(),Inputs,Output)))return false;
    TestTrue(TEXT("Default graph preserves current facial performance"),FMath::IsNearlyEqual(Output.Curves.FindRef(Jaw),.8f,.001f));
    TestTrue(TEXT("Default graph preserves head delta"),Output.BoneDeltas.Contains(TEXT("head"))&&Output.BoneDeltas[TEXT("head")].Equals(Frame.BoneDeltas[TEXT("head")],.001f));
    for(UEdGraph* G:BP->FunctionGraphs)for(UEdGraphNode* N:G->Nodes)if(auto* Strength=Cast<UAnimGraphNode_OdysseyDNAStrength>(N))
    {Strength->Node.Strength=.5f;if(auto* Pin=Strength->FindPin(TEXT("Strength")))Pin->DefaultValue=TEXT("0.5");}
    FKismetEditorUtilities::CompileBlueprint(BP.Get());
    TestTrue(TEXT("Edited graph evaluates after recompilation"),Host->Evaluate(Mesh.Get(),Inputs,Output));
    TestTrue(TEXT("Edited strength reaches evaluated face curve"),FMath::IsNearlyEqual(Output.Curves.FindRef(Jaw),.4f,.001f));
    Inputs.Seconds=5;Host->Evaluate(Mesh.Get(),Inputs,Output);Inputs.Seconds=1.5;Host->Evaluate(Mesh.Get(),Inputs,Output);
    TestTrue(TEXT("Backward seek retains deterministic value"),FMath::IsNearlyEqual(Output.Curves.FindRef(Jaw),.4f,.001f));
    Host->Parameters.Add(TEXT("ExpressionStrength"),.25f);Host->Evaluate(Mesh.Get(),Inputs,Output);
    TestTrue(TEXT("Scene parameter overrides graph default"),FMath::IsNearlyEqual(Output.Curves.FindRef(Jaw),.2f,.001f));Host->Parameters.Empty();
    FOdysseyFacePoseLibrary Clip(TSet<FName>{Jaw}),Layers(TSet<FName>{Jaw});
    Clip.Active=true;Clip.DefaultBlinks=false;Clip.ProtectSpeech=false;Clip.Playing=false;Clip.ExpressionDuration=Clip.Duration=1;
    Clip.Curves.FindOrAdd(Jaw).AddKey(0,.8f);Clip.Curves.FindChecked(Jaw).AddKey(1,.8f);Layers.DefaultBlinks=false;
    TestTrue(TEXT("Graph output bakes selected recording"),Host->BakeRecording(Mesh.Get(),TEXT("VITIATE"),Clip,Layers,TEXT("DNA_GraphTest_")+FGuid::NewGuid().ToString(EGuidFormats::Digits)));
    if(auto* Baked=LoadObject<UAnimSequence>(nullptr,*Host->LastBakedPath))TestEqual(TEXT("Baked asset uses selected 30 fps"),Baked->GetDataModel()->GetFrameRate().Numerator,30);else AddError(TEXT("Baked animation is not loadable"));
    for(UEdGraph* G:BP->FunctionGraphs)for(UEdGraphNode* N:G->Nodes)if(auto* Source=Cast<UAnimGraphNode_OdysseyDNASource>(N))Source->Node.Operation=EOdysseyDNAOperation::ScreenplayDirection;
    FKismetEditorUtilities::CompileBlueprint(BP.Get());
    Inputs.DirectionCue.Valid=true;Inputs.DirectionCue.Start=0;Inputs.DirectionCue.Transition=1;Inputs.DirectionCue.Hold=2;Inputs.DirectionCue.Release=1;Inputs.DirectionCue.Pose.Curves.Add(Jaw,.8f);Inputs.DirectionCue.From.Curves.Add(Jaw,0);
    Inputs.Seconds=.5;Host->Evaluate(Mesh.Get(),Inputs,Output);TestTrue(TEXT("Structured screenplay A evaluates before graph strength"),FMath::IsNearlyEqual(Output.Curves.FindRef(Jaw),.2f,.001f));
    Inputs.Seconds=3.5;Host->Evaluate(Mesh.Get(),Inputs,Output);TestTrue(TEXT("Structured screenplay C releases"),FMath::IsNearlyEqual(Output.Curves.FindRef(Jaw),.2f,.001f));
    Inputs.Seconds=5;Host->Evaluate(Mesh.Get(),Inputs,Output);TestTrue(TEXT("Structured screenplay returns to neutral"),FMath::IsNearlyZero(Output.Curves.FindRef(Jaw),.001f));
    Inputs.Seconds=.5;Host->Evaluate(Mesh.Get(),Inputs,Output);TestTrue(TEXT("Structured screenplay rewinds deterministically"),FMath::IsNearlyEqual(Output.Curves.FindRef(Jaw),.2f,.001f));
    Inputs.Character=TEXT("OTHER");Inputs.DirectionCue.Character=TEXT("VITIATE");Host->Evaluate(Mesh.Get(),Inputs,Output);
    TestTrue(TEXT("Different character cannot receive cue"),FMath::IsNearlyZero(Output.Curves.FindRef(Jaw),.001f));
    for(UEdGraph* G:BP->FunctionGraphs)for(UEdGraphNode* N:G->Nodes)if(auto* Source=Cast<UAnimGraphNode_OdysseyDNASource>(N))
    {Source->Node.Operation=EOdysseyDNAOperation::Gaze;Source->Node.Horizontal=.4f;Source->Node.Vertical=-.2f;if(auto* P=Source->FindPin(TEXT("Horizontal")))P->DefaultValue=TEXT("0.4");if(auto* P=Source->FindPin(TEXT("Vertical")))P->DefaultValue=TEXT("-0.2");}
    FKismetEditorUtilities::CompileBlueprint(BP.Get());Host->Evaluate(Mesh.Get(),Inputs,Output);
    TestTrue(TEXT("Gaze drives both eyes equally through strength"),FMath::IsNearlyEqual(Output.Curves.FindRef(TEXT("CTRL_expressions_eyeLookRightL")),.2f,.001f)&&FMath::IsNearlyEqual(Output.Curves.FindRef(TEXT("CTRL_expressions_eyeLookRightR")),.2f,.001f));
    TestTrue(TEXT("Gaze clears opposing direction"),FMath::IsNearlyZero(Output.Curves.FindRef(TEXT("CTRL_expressions_eyeLookLeftL")),.001f));
    for(UEdGraph* G:BP->FunctionGraphs)for(UEdGraphNode* N:G->Nodes)if(auto* Source=Cast<UAnimGraphNode_OdysseyDNASource>(N))
    {Source->Node.Operation=EOdysseyDNAOperation::LookAt;Source->Node.TargetDirection=FRotator(0,30,0).Vector();Source->Node.HeadStrength=1;if(auto* P=Source->FindPin(TEXT("TargetDirection")))P->DefaultValue=TEXT("0.8660254,0.5,0");}
    FKismetEditorUtilities::CompileBlueprint(BP.Get());Host->Evaluate(Mesh.Get(),Inputs,Output);
    TestTrue(TEXT("Target tracking turns head"),Output.BoneDeltas.Contains(TEXT("head"))&&!Output.BoneDeltas[TEXT("head")].GetRotation().IsIdentity(.001));
    TestTrue(TEXT("Target tracking does not double the head angle in eyes"),FMath::IsNearlyZero(Output.Curves.FindRef(TEXT("CTRL_expressions_eyeLookRightL")),.001f));
    TStrongObjectPtr<UOdysseyDNAExpressionProfile> Profile(NewObject<UOdysseyDNAExpressionProfile>());
    FOdysseyFacePoseLibrary ProfileLayers(TSet<FName>{Jaw});FOdysseySpeechBlend Speech;ProfileLayers.DefaultBlinks=false;ProfileLayers.Incoming.Regions[TEXT("Jaw")].Strength=.25f;
    Profile->Capture(ProfileLayers,Speech,false);
    for(UEdGraph* G:BP->FunctionGraphs)for(UEdGraphNode* N:G->Nodes)if(auto* Source=Cast<UAnimGraphNode_OdysseyDNASource>(N))
    {Source->Node.Operation=EOdysseyDNAOperation::Profile;Source->Node.ExpressionProfile=FSoftObjectPath(Profile.Get());Source->Node.Source=EOdysseyDNASource::CurrentPerformance;}
    FKismetEditorUtilities::CompileBlueprint(BP.Get());
    TestTrue(TEXT("Existing expression profile can be a graph input"),Host->Evaluate(Mesh.Get(),Inputs,Output));
    TestTrue(TEXT("Profile incoming tuning precedes graph strength"),FMath::IsNearlyEqual(Output.Curves.FindRef(Jaw),.1f,.001f));
    Profile->Modify();ProfileLayers.Incoming.Regions[TEXT("Jaw")].Strength=.5f;Profile->Capture(ProfileLayers,Speech,false);
    Host->Evaluate(Mesh.Get(),Inputs,Output);TestTrue(TEXT("Editing a profile invalidates its cached evaluation"),FMath::IsNearlyEqual(Output.Curves.FindRef(Jaw),.2f,.001f));
    Host->Enabled=false;TestFalse(TEXT("Bypass retains caller's existing pipeline"),Host->Evaluate(Mesh.Get(),Inputs,Output));
    return true;
}
