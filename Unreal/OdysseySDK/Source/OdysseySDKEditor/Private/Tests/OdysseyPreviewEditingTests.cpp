// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "Misc/AutomationTest.h"
#include "OdysseyLightingPresets.h"
#include "OdysseyFaceEnvironment.h"
#include "OdysseyFacePoseLibrary.h"
#include "PreviewScene.h"
#include "Misc/Paths.h"
#include "Misc/FileHelper.h"
#include "HAL/FileManager.h"
#include "Components/SkyLightComponent.h"

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyAmbientSourceTest,"Odyssey.LipSync.AmbientSource",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseyAmbientSourceTest::RunTest(const FString&)
{
    FPreviewScene Scene(FPreviewScene::ConstructionValues().SetCreatePhysicsScene(false));
    TestTrue(TEXT("Manual ambient light receives a real cubemap"),FOdysseyFaceEnvironment::PrepareAmbient(Scene));
    const auto* Source=Scene.SkyLight->Cubemap.Get();
    TestTrue(TEXT("Repeated updates retain the existing light source"),FOdysseyFaceEnvironment::PrepareAmbient(Scene)&&Scene.SkyLight->Cubemap.Get()==Source);
    Scene.SetSkyBrightness(.3f);TestEqual(TEXT("Ambient brightness reaches skylight"),Scene.SkyLight->Intensity,.3f);
    Scene.SetSkyBrightness(0);TestEqual(TEXT("Ambient can still be turned off"),Scene.SkyLight->Intensity,0.f);
    return true;
}

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyRegionalLoopsTest,"Odyssey.LipSync.RegionalLoops",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseyRegionalLoopsTest::RunTest(const FString&)
{
    const FName Eye(TEXT("CTRL_expressions_eyeLookLeftL")),Brow(TEXT("CTRL_expressions_browDownL")),Lid(TEXT("CTRL_expressions_eyeBlinkL")),Ear(TEXT("CTRL_expressions_earUpL")),Jaw(TEXT("CTRL_expressions_jawOpen"));
    FOdysseyFacePoseLibrary Pose(TSet<FName>{Eye,Brow,Lid,Ear,Jaw});Pose.DefaultBlinks=false;Pose.AutoHeadMotion=false;
    const FString Idle=TEXT("/MetaHumanCharacter/Optional/Animation/TemplateAnimations/Technical_Loops/Idle/mhc_mh001_fmn_f_idle.mhc_mh001_fmn_f_idle");
    FOdysseyFacePoseEntry Entry;Entry.Kind=TEXT("AnimSequence");Entry.Path=Idle;Entry.Label=TEXT("Idle eyes");Entry.Region=TEXT("Eyes");
    TestTrue(TEXT("Load regional curves from a real installed animation"),Pose.Select(Entry,0));
    for(const auto& Pair:Pose.Regions.FindChecked(TEXT("Eyes")).Curves)TestTrue(TEXT("Native selection excludes other facial regions"),FOdysseyFacePoseLibrary::MatchesRegion(TEXT("Eyes"),Pair.Key));
    TestTrue(TEXT("Regional selection leaves main expression intact"),Pose.Curves.IsEmpty());
    for(const auto& Pair:TMap<FString,FName>{{TEXT("Eyes"),Eye},{TEXT("Eyebrows"),Brow},{TEXT("Eyelids"),Lid},{TEXT("Ears"),Ear}})
    {auto& Layer=Pose.Regions.FindChecked(Pair.Key);Layer.Curves.Empty();Layer.Curves.FindOrAdd(Pair.Value).AddKey(0,.8f);Layer.Duration=2;Layer.Weight=.5f;}
    Pose.UpdateDuration();Pose.Playing=false;
    TMap<FName,float> Values{{Eye,.2f},{Brow,.2f},{Lid,.2f},{Ear,.2f},{Jaw,.37f}};Pose.Blend(Values,0,100);
    for(FName Name:{Eye,Brow,Lid,Ear})TestTrue(TEXT("Four regions compose independently"),FMath::IsNearlyEqual(Values[Name],.5f));
    TestEqual(TEXT("Regional loops preserve dialogue exactly"),Values[Jaw],.37f);
    Pose.ClearRegion(TEXT("Eyes"));TestTrue(TEXT("Clear only requested region"),Pose.Regions[TEXT("Eyes")].Curves.IsEmpty()&&!Pose.Regions[TEXT("Eyebrows")].Curves.IsEmpty());
    Pose.ClearHead();TestTrue(TEXT("Clearing head retains regional transport"),Pose.Active&&Pose.Duration==2);
    Pose.SetFollowSpeech(true,1,100);TestEqual(TEXT("Regions follow speech clock immediately"),Pose.EvaluateTime(.3,101),.3);
    Pose.Clear();TestTrue(TEXT("Clear audition removes all regions"),Pose.Regions[TEXT("Ears")].Curves.IsEmpty()&&!Pose.Active);
    TestFalse(TEXT("Eye gaze excluded from eyelids"),FOdysseyFacePoseLibrary::MatchesRegion(TEXT("Eyelids"),Eye));
    TestFalse(TEXT("Mouth excluded from every region"),FOdysseyFacePoseLibrary::MatchesRegion(TEXT("Ears"),Jaw));
    Pose.Refresh();
    for(const TCHAR* Region:{TEXT("Eyes"),TEXT("Eyebrows"),TEXT("Eyelids"),TEXT("Ears")})
    {
        auto* Group=Pose.Standard.FindByPredicate([&](const auto& Item){return Item->Region==Region&&Item->Kind==TEXT("RegionGroup");});
        if(!TestNotNull(TEXT("Regional group present"),Group))continue;
        Pose.Expand(**Group);int32 Count=0;for(const auto& Child:(*Group)->Children)if(!Child->Path.IsEmpty())++Count;
        AddInfo(FString::Printf(TEXT("%s: %d installed regional loops"),Region,Count));
    }
    return true;
}

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyNativeBlinksTest,"Odyssey.LipSync.NativeBlinks",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseyNativeBlinksTest::RunTest(const FString&)
{
    const FName Left(TEXT("CTRL_expressions_eyeBlinkL")),Right(TEXT("CTRL_expressions_eyeBlinkR")),Wide(TEXT("CTRL_expressions_eyeWidenL")),Jaw(TEXT("CTRL_expressions_jawOpen"));
    FOdysseyFacePoseLibrary Pose(TSet<FName>{Left,Right,Wide,Jaw});
    if(!TestTrue(TEXT("Installed default blink animation loads"),Pose.LoadDefaultBlinks()))return false;
    float Peak=-1;
    for(const auto& Key:Pose.DefaultBlinkCurves.FindChecked(Left).GetConstRefOfKeys())if(Key.Value>=.999f){Peak=Key.Time;break;}
    if(!TestTrue(TEXT("Native idle contains a complete blink"),Peak>=0))return false;
    auto Input=[&]{return TMap<FName,float>{{Left,0},{Right,0},{Wide,.8f},{Jaw,.37f}};};
    auto Values=Input();Pose.Blend(Values,0,Pose.BlinkStartWall+Peak);
    TestTrue(TEXT("No selected loop still blinks automatically"),Values[Left]>.99f&&Values[Right]>.99f);
    TestTrue(TEXT("Full blink overrides eye widening"),Values[Wide]<.01f);
    TestEqual(TEXT("Idle blink does not affect dialogue jaw"),Values[Jaw],.37f);
    Pose.Active=true;Values=Input();Pose.Blend(Values,0,Pose.BlinkStartWall+Peak);
    TestTrue(TEXT("Static facial poses still blink automatically"),Values[Left]>.99f);Pose.Active=false;
    Pose.DefaultBlinks=false;Values=Input();Pose.Blend(Values,0,Pose.BlinkStartWall+Peak);
    TestEqual(TEXT("Automatic blinking can be disabled"),Values[Left],0.f);Pose.DefaultBlinks=true;

    FOdysseyFacePoseEntry Entry;Entry.Kind=TEXT("AnimSequence");Entry.Label=TEXT("FearB loop");
    Entry.Path=TEXT("/MetaHumanCharacter/Optional/Animation/TemplateAnimations/Expression_Loops/FearB/mhc_mh002_fmn_f_facialloop_fear_m_s001.mhc_mh002_fmn_f_facialloop_fear_m_s001");
    Pose.AutoHeadMotion=false;
    if(!TestTrue(TEXT("Real FearB preset loads"),Pose.Select(Entry,0)))return false;
    TestFalse(TEXT("FearB has no closing blink keys"),Pose.AnimatedBlinks.Contains(Left));
    Pose.Intensity=.2f;Pose.Seek(Peak,0,100);Pose.Playing=false;
    Values=Input();Pose.Blend(Values,0,101);
    TestTrue(TEXT("Default native blink survives a wide-eyed preset at low weight"),Values[Left]>.99f);
    auto Held=Input();Pose.Blend(Held,0,110);TestEqual(TEXT("Pause holds the blink phase"),Held[Left],Values[Left]);
    Pose.SetFollowSpeech(true,0,110);Values=Input();Pose.Blend(Values,Peak,111);
    TestTrue(TEXT("Follow speech seeks blink immediately"),Values[Left]>.99f);
    Values=Input();Pose.Blend(Values,0,111);TestTrue(TEXT("Backward seek reopens eyes"),Values[Left]<.01f);

    Entry.Path=TEXT("/MetaHumanCharacter/Optional/Animation/TemplateAnimations/Technical_Loops/Idle/mhc_mh001_fmn_f_idle.mhc_mh001_fmn_f_idle");Entry.Label=TEXT("Native idle");
    if(!TestTrue(TEXT("Select native idle as expression"),Pose.Select(Entry,0)))return false;
    TestTrue(TEXT("Selected clip owns its existing blink keys"),Pose.AnimatedBlinks.Contains(Left));
    Pose.FollowSpeech=false;Pose.Seek(Peak,0,100);Pose.Playing=false;Pose.BlendMode=EOdysseyFaceBlendMode::Multiply;
    Values=Input();Pose.Blend(Values,0,100);TestTrue(TEXT("Existing blink survives multiply over zero desktop blink"),Values[Left]>.99f);
    Pose.Seek(0,0,100);Values=Input();Values[Left]=1;Pose.Blend(Values,0,100);
    TestEqual(TEXT("Manual left blink remains complete"),Values[Left],1.f);TestTrue(TEXT("Manual unilateral blink does not close other eye"),Values[Right]<.01f);
    Pose.Clear();TestTrue(TEXT("Clearing expression retains default blink source"),Pose.DefaultBlinkDuration>0);TestTrue(TEXT("Clearing removes selected blink ownership"),Pose.AnimatedBlinks.IsEmpty());
    AddInfo(FString::Printf(TEXT("Native idle blink peak at %.4f s; duration %.3f s"),Peak,Pose.DefaultBlinkDuration));
    return true;
}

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
