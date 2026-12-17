// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "Misc/AutomationTest.h"
#include "OdysseyLightingPresets.h"
#include "OdysseyFaceEnvironment.h"
#include "OdysseyFacePoseLibrary.h"
#include "PreviewScene.h"
#include "Misc/Paths.h"
#include "Misc/FileHelper.h"
#include "HAL/FileManager.h"

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyPreviewEditingTest,"Odyssey.LipSync.PreviewEditing",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseyPreviewEditingTest::RunTest(const FString&)
{
    FOdysseySpeechBlend Blend;
    for(const TCHAR* Shape:{TEXT("Linear"),TEXT("SmoothStep"),TEXT("SmootherStep"),TEXT("Ease"),TEXT("Ease In"),TEXT("Ease Out"),TEXT("Ease In Out"),TEXT("Bezier"),TEXT("Step")})
    {
        Blend.Shape=Shape;TestTrue(TEXT("Valid interpolation"),Blend.ApplyJson(Blend.ToJson()));
        TestEqual(TEXT("Start endpoint"),Blend.Ease(0),0.f);TestEqual(TEXT("End endpoint"),Blend.Ease(1),1.f);
        float Previous=0;for(int32 I=0;I<=100;++I){const float V=Blend.Ease(I/100.f);TestTrue(TEXT("Monotonic bounded interpolation"),V>=Previous-1.e-5f&&V<=1);Previous=V;}
    }
    Blend.Shape=TEXT("Bezier");Blend.BezierX1=Blend.BezierY1=.2f;Blend.BezierX2=Blend.BezierY2=.8f;
    TestTrue(TEXT("Bezier time inversion produces diagonal"),FMath::IsNearlyEqual(Blend.Ease(.37f),.37f,1.e-5f));
    const FString Before=Blend.ToJson();TestFalse(TEXT("Invalid Bezier rejected"),Blend.ApplyJson(TEXT("{\"BezierX1\":2}")));TestEqual(TEXT("Rejected patch atomic"),Blend.ToJson(),Before);
    Blend.Shape=TEXT("Linear");Blend.PhonemeMs=80;Blend.WordMs=200;Blend.Strength=.6f;
    TestTrue(TEXT("Graph uses phoneme duration"),FMath::IsNearlyEqual(Blend.GraphValue(20,0),.75f));
    TestTrue(TEXT("Graph uses word duration"),FMath::IsNearlyEqual(Blend.GraphValue(20,1),.6f));
    TestTrue(TEXT("Graph uses blend strength"),FMath::IsNearlyEqual(Blend.GraphValue(0,2),.6f));
    Blend.Enabled=false;TestEqual(TEXT("Bypassed strength graph"),Blend.GraphValue(0,2),0.f);

    const FName Jaw(TEXT("CTRL_expressions_jawOpen")),Eye(TEXT("CTRL_expressions_eyeBlinkL"));
    FOdysseyFacePoseLibrary Pose(TSet<FName>{Jaw,Eye});Pose.Active=true;Pose.Intensity=.5f;
    Pose.Curves.FindOrAdd(Jaw).AddKey(0,1);Pose.Curves.FindOrAdd(Eye).AddKey(0,1);
    for(float Protection:{0.f,.5f,1.f})
    {
        Pose.SpeechProtection=Protection;TMap<FName,float> Values;Values.Add(Jaw,.2f);Values.Add(Eye,.2f);Pose.Blend(Values,0);
        TestTrue(TEXT("Speech strength scales expression contribution"),FMath::IsNearlyEqual(Values[Jaw],.2f+.4f*(1-Protection)));
        TestTrue(TEXT("Eye expression unaffected by protection"),FMath::IsNearlyEqual(Values[Eye],.6f));
    }
    Pose.ProtectSpeech=false;Pose.SpeechProtection=1;TMap<FName,float> Values;Values.Add(Jaw,.2f);Pose.Blend(Values,0);TestTrue(TEXT("Checkbox bypass"),FMath::IsNearlyEqual(Values[Jaw],.6f));
    FRichCurve Keys;Keys.AddKey(0,0);Keys.AddKey(2,1);Pose.OriginalInterpolation=false;
    Pose.KeyInterpolation.Shape=TEXT("Ease In");TestTrue(TEXT("Actual expression key interpolation"),FMath::IsNearlyEqual(Pose.EvaluateCurve(Keys,1),.25f));
    Pose.KeyInterpolation.Shape=TEXT("Step");TestEqual(TEXT("Step holds previous key"),Pose.EvaluateCurve(Keys,1.9f),0.f);TestEqual(TEXT("Key value retained"),Pose.EvaluateCurve(Keys,2),1.f);

    FOdysseyLightingPresets Presets;FOdysseyFaceSceneSettings Lighting;Lighting.Environment=TEXT("RedLantern");Lighting.KeyLight=1234;Lighting.Ambient=2;Lighting.Exposure=1;
    Lighting.ShadedLOD=7;Lighting.FieldOfView=80;Presets.Items.Add(TEXT("Warm test"),Lighting);
    FOdysseyLightingPresets Reload;TestTrue(TEXT("Lighting JSON round trip"),Reload.Parse(Presets.ToJson()));
    FOdysseyFaceSceneSettings Target;Target.ShadedLOD=2;Target.FieldOfView=40;Target.TargetFPS=60;
    FOdysseyLightingPresets::CopyLighting(Reload.Items[TEXT("Warm test")],Target);
    TestEqual(TEXT("Native light intensity preserved"),Target.KeyLight,1234.f);TestEqual(TEXT("Preset base retained"),Target.Environment,FString(TEXT("RedLantern")));
    TestEqual(TEXT("Camera unaffected"),Target.FieldOfView,40.f);TestEqual(TEXT("LOD unaffected"),Target.ShadedLOD,2);TestEqual(TEXT("Frame rate unaffected"),Target.TargetFPS,60);
    TestFalse(TEXT("Unknown environment rejected"),Reload.Parse(TEXT("{\"Bad\":{\"Environment\":\"Unknown\"}}")));
    TestTrue(TEXT("Invalid load preserves library"),Reload.Items.Contains(TEXT("Warm test")));
    const FString Path=FPaths::ProjectSavedDir()/TEXT("Automation/OdysseyLightingTest.json");
    TestTrue(TEXT("Save lighting file"),Presets.Save(Path,TEXT("Second"),Target));FString Saved;FFileHelper::LoadFileToString(Saved,*Path);TestTrue(TEXT("Reload saved presets"),Reload.Parse(Saved));TestEqual(TEXT("Both named presets retained"),Reload.Items.Num(),2);
    IFileManager::Get().Delete(*Path);return true;
}

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyLightingEnvironmentTest,"Odyssey.LipSync.LightingEnvironment",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseyLightingEnvironmentTest::RunTest(const FString&)
{
    FPreviewScene Scene(FPreviewScene::ConstructionValues().SetCreatePhysicsScene(false));FOdysseyFaceEnvironment Environment;
    for(const TCHAR* Name:{TEXT("Studio"),TEXT("RedLantern"),TEXT("Moonlight")})
    {
        FOdysseyFaceSceneSettings Settings;Settings.Environment=Name;Settings.KeyLight=999999;
        TestTrue(TEXT("Installed environment loads"),Environment.Select(Scene,Settings));
        TestTrue(TEXT("Preset actual light replaces stale controls"),Settings.KeyLight>0&&Settings.KeyLight!=999999);
        const auto Original=Settings;Settings.KeyLight*=.5f;Settings.LightYaw=12;Environment.Update(Settings);
        TestTrue(TEXT("Edits change the actual light component"),FMath::IsNearlyEqual(Environment.KeyIntensity(),Settings.KeyLight));
        TestTrue(TEXT("Reselect resets factory preset"),Environment.Select(Scene,Settings));TestEqual(TEXT("Original light intensity restored to controls"),Settings.KeyLight,Original.KeyLight);
        Environment.Update(Settings);
    }
    return true;
}
