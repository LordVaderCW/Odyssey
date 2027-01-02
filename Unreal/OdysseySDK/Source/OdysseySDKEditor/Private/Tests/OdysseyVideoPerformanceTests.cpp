// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "Misc/AutomationTest.h"
#include "Misc/FileHelper.h"
#include "Misc/Paths.h"
#include "HAL/FileManager.h"
#include "../OdysseyVideoInput.h"
#include "../OdysseyVideoPerformance.h"
#include "../OdysseyVideoTimeline.h"
#include "../OdysseyVideoCodec.h"
#include "HAL/PlatformProcess.h"
#include "Widgets/Input/SCheckBox.h"
#include <limits>

namespace OdysseyVideoTests
{
    // Original synthetic video: six 128x128 BGRA gradients in an uncompressed AVI.
    // Exercises the Windows decoder without a network, camera, monitor capture, or licensed footage.
    TArray<uint8> Fixture()
    {
        TArray<uint8> Bytes;
        auto U32=[&](uint32 V){for(int I=0;I<4;++I)Bytes.Add(uint8(V>>(8*I)));};
        auto U16=[&](uint16 V){Bytes.Add(uint8(V));Bytes.Add(uint8(V>>8));};
        auto Tag=[&](const char* V){for(int I=0;I<4;++I)Bytes.Add(uint8(V[I]));};
        auto Begin=[&](const char* V){Tag(V);const int Offset=Bytes.Num();U32(0);return Offset;};
        auto End=[&](int Offset){const uint32 Size=Bytes.Num()-Offset-4;for(int I=0;I<4;++I)Bytes[Offset+I]=uint8(Size>>(8*I));};
        const int Riff=Begin("RIFF");Tag("AVI ");const int Header=Begin("LIST");Tag("hdrl");
        Tag("avih");U32(56);U32(100000);U32(655360);U32(0);U32(0x10);U32(6);U32(0);U32(1);U32(65536);U32(128);U32(128);
        for(int I=0;I<4;++I)U32(0);
        const int Stream=Begin("LIST");Tag("strl");Tag("strh");U32(56);Tag("vids");Tag("DIB ");U32(0);U32(0);U32(0);
        U32(1);U32(10);U32(0);U32(6);U32(65536);U32(0xffffffff);U32(0);U16(0);U16(0);U16(128);U16(128);
        Tag("strf");U32(40);U32(40);U32(128);U32(128);U16(1);U16(32);U32(0);U32(65536);U32(0);U32(0);U32(0);U32(0);
        End(Stream);End(Header);
        const int Movie=Begin("LIST");Tag("movi");
        for(int Frame=0;Frame<6;++Frame)
        {
            Tag("00db");U32(65536);
            for(int Y=127;Y>=0;--Y)for(int X=0;X<128;++X){Bytes.Add(17+Frame);Bytes.Add(Y);Bytes.Add(X);Bytes.Add(0);}
        }
        End(Movie);Tag("idx1");U32(6*16);
        for(int Frame=0;Frame<6;++Frame){Tag("00db");U32(0x10);U32(4+Frame*(65536+8));U32(65536);}
        End(Riff);return Bytes;
    }
}

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyVideoPolicyTest,"Odyssey.DNA.VideoPerformance.Policy",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseyVideoPolicyTest::RunTest(const FString&)
{
    FOdysseyVideoInputConfig Config;FString Error;FIntRect Crop;
    TestFalse(TEXT("Display must be explicitly selected"),Config.Validate(Error));
    TestTrue(TEXT("Full display crop"),Config.CropPixels({1920,1080},Crop));
    TestEqual(TEXT("Crop retains source dimensions"),Crop.Size(),FIntPoint(1920,1080));
    TestEqual(TEXT("4K input bounded to 1280x720"),Config.OutputSize({3840,2160}),FIntPoint(1280,720));
    TestEqual(TEXT("Portrait aspect preserved"),Config.OutputSize({1080,1920}),FIntPoint(720,1280));
    Config.Crop=FBox2D(FVector2D(.25,.25),FVector2D(.75,.75));
    TestTrue(TEXT("Normalized performer crop"),Config.CropPixels({1920,1080},Crop));
    TestEqual(TEXT("Crop origin"),Crop.Min,FIntPoint(480,270));
    Config.Crop.Min.X=.8;TestFalse(TEXT("Inverted crop rejected"),Config.CropPixels({1920,1080},Crop));
    Config.Crop.Min.X=std::numeric_limits<double>::quiet_NaN();TestFalse(TEXT("NaN rejected before integer conversion"),Config.CropPixels({1920,1080},Crop));
    Config=FOdysseyVideoInputConfig();Config.InSeconds=5;Config.OutSeconds=4;TestFalse(TEXT("Inverted scene rejected"),Config.Validate(Error));
    Config.InSeconds=std::numeric_limits<double>::infinity();TestFalse(TEXT("Infinite scene rejected"),Config.Validate(Error));
    Config=FOdysseyVideoInputConfig();Config.Kind=EOdysseyVideoInput::File;Config.File=TEXT("https://example.invalid/video.mp4");
    TestFalse(TEXT("Network sources are not fetched"),Config.Validate(Error));
    FOdysseyVideoPerformance Source;
    TestFalse(TEXT("Construction never starts capture"),Source.Running());TestFalse(TEXT("Stopped source cannot track"),Source.Tracking());
    TestFalse(TEXT("Incomplete source cannot start"),Source.Start());
    Source.Stop();Source.Stop();TestFalse(TEXT("Repeated stop is safe"),Source.SourceId().IsValid());
    Source.InputEnabled=false;TestFalse(TEXT("Disabled display cannot start"),Source.Start());
    return true;
}

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyVideoTimecodeTest,"Odyssey.DNA.VideoPerformance.SMPTE",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseyVideoTimecodeTest::RunTest(const FString&)
{
    double Seconds=0;
    TestEqual(TEXT("25 fps frame labels"),OdysseyVideoTimecode::Format(12.48,FFrameRate(25,1)),FString(TEXT("00:00:12:12")));
    TestTrue(TEXT("Parse exact frame"),OdysseyVideoTimecode::Parse(TEXT("00:00:12:12"),FFrameRate(25,1),Seconds));
    TestEqual(TEXT("Exact frame time"),Seconds,12.48,1.e-8);
    TestFalse(TEXT("Frame beyond rate rejected"),OdysseyVideoTimecode::Parse(TEXT("00:00:12:25"),FFrameRate(25,1),Seconds));
    TestFalse(TEXT("Invalid minutes rejected"),OdysseyVideoTimecode::Parse(TEXT("00:60:00:00"),FFrameRate(30,1),Seconds));
    TestFalse(TEXT("Missing fields rejected"),OdysseyVideoTimecode::Parse(TEXT("12:00"),FFrameRate(30,1),Seconds));
    TestFalse(TEXT("Invalid drop label rejected"),OdysseyVideoTimecode::Parse(TEXT("00:01:00;00"),FFrameRate(30000,1001),Seconds));
    for(FFrameRate Rate:{FFrameRate(24,1),FFrameRate(25,1),FFrameRate(30,1),FFrameRate(30000,1001),FFrameRate(60000,1001)})
        for(int32 Frame:{0,1,1799,1800,17982,35964,108000})
        {
            const double Expected=Frame/Rate.AsDecimal();const FString Text=OdysseyVideoTimecode::Format(Expected,Rate);
            TestTrue(TEXT("Parse generated timecode ")+Text,OdysseyVideoTimecode::Parse(Text,Rate,Seconds));
            TestEqual(TEXT("Timecode round trip ")+Text,Seconds,Expected,1.e-7);
        }
    return true;
}

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyCaptureSelectionTest,"Odyssey.DNA.VideoPerformance.SourceControls",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseyCaptureSelectionTest::RunTest(const FString&)
{
    auto Desktop=MakeShared<FOdysseyVideoPerformance>(),Video=MakeShared<FOdysseyVideoPerformance>();
    auto DesktopControls=SNew(SOdysseyVideoPerformanceControls).Source(Desktop).InputKind(EOdysseyVideoInput::Display).CanConfigure(true);
    auto VideoControls=SNew(SOdysseyVideoPerformanceControls).Source(Video).InputKind(EOdysseyVideoInput::File).CanConfigure(true);
    TFunction<TSharedPtr<SCheckBox>(TSharedRef<SWidget>)> FindCheckBox;
    FindCheckBox=[&](TSharedRef<SWidget> Widget)->TSharedPtr<SCheckBox>
    {
        if(Widget->GetType()==FName(TEXT("SCheckBox")))return StaticCastSharedRef<SCheckBox>(Widget);
        auto* Children=Widget->GetChildren();for(int32 I=0;I<Children->Num();++I)if(auto Match=FindCheckBox(Children->GetChildAt(I)))return Match;
        return nullptr;
    };
    auto SelectedDisplay=FindCheckBox(DesktopControls);
    if(!TestTrue(TEXT("Desktop selector exists"),SelectedDisplay.IsValid()))return false;
    TestTrue(TEXT("Selected display starts enabled"),SelectedDisplay->IsChecked());
    SelectedDisplay->ToggleCheckedState();TestFalse(TEXT("Selected Display can be unchecked"),SelectedDisplay->IsChecked());
    TestFalse(TEXT("Unchecked display disables its source"),Desktop->InputEnabled);
    TestTrue(TEXT("Desktop toggle leaves video independent"),Video->InputEnabled&&Video->Config.Kind==EOdysseyVideoInput::File);
    SelectedDisplay->ToggleCheckedState();TestTrue(TEXT("Selected Display can be checked again"),SelectedDisplay->IsChecked());
    TestFalse(TEXT("Toggling does not start capture"),Desktop->Running());return true;
}

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyVideoFormatsTest,"Odyssey.DNA.VideoPerformance.FormatsAndPreview",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseyVideoFormatsTest::RunTest(const FString&)
{
    if(!TestTrue(TEXT("Bundled or installed video runtime available"),OdysseyVideoCodec::Available()))return false;
    const FString Directory=FPaths::ConvertRelativePathToFull(FPaths::ProjectSavedDir()/TEXT("OdysseyVideoTests"));IFileManager::Get().MakeDirectory(*Directory,true);
    const FString Base=Directory/FGuid::NewGuid().ToString(EGuidFormats::Digits),AVI=Base+TEXT(".avi");
    if(!TestTrue(TEXT("Write original video fixture"),FFileHelper::SaveArrayToFile(OdysseyVideoTests::Fixture(),*AVI)))return false;
    for(const TCHAR* Extension:{TEXT("avi"),TEXT("mp4"),TEXT("mkv"),TEXT("flv")})
    {
        const FString File=Base+FString(TEXT("."))+Extension;
        if(File!=AVI)
        {
            const TCHAR* Codec=FCString::Strcmp(Extension,TEXT("mp4"))==0?TEXT("mpeg4"):FCString::Strcmp(Extension,TEXT("mkv"))==0?TEXT("ffv1"):TEXT("flv");
            int32 Code=-1;FString Out,Err;
            FPlatformProcess::ExecProcess(*OdysseyVideoCodec::Tool(TEXT("ffmpeg")),*FString::Printf(TEXT("-nostdin -v error -y -i \"%s\" -an -c:v %s -pix_fmt yuv420p \"%s\""),*AVI,Codec,*File),&Code,&Out,&Err);
            if(!TestEqual(FString(TEXT("Encode original fixture "))+Extension+TEXT(": ")+Err,Code,0))continue;
        }
        FOdysseyVideoInputConfig Config;Config.Kind=EOdysseyVideoInput::File;Config.File=File;Config.InSeconds=.1;Config.OutSeconds=.4;
        Config.Crop=FBox2D(FVector2D(.25,.25),FVector2D(.75,.75));FString Error;FOdysseyVideoInfo Info;
        TestTrue(FString(TEXT("Probe "))+Extension+Error,FOdysseyVideoInput::Probe(File,Info,Error,[]{return false;}));
        TestEqual(TEXT("Source frame rate"),Info.Rate.AsDecimal(),10.,1.e-7);
        int32 Count=0;
        TestTrue(FString(TEXT("Decode scene "))+Extension,FOdysseyVideoInput::Run(Config,[]{return false;},[&](FOdysseyVideoInputFrame&& Frame)
        {
            TestEqual(TEXT("Scene frame timestamp"),Frame.SourceSeconds,.1+Count*.1,1.e-7);++Count;
            TestEqual(TEXT("Cropped frame"),Frame.Size,FIntPoint(64,64));TestEqual(TEXT("Preview alpha"),Frame.BGRA[3],uint8(255));
            TestEqual(TEXT("Live Link frame rate retained"),Frame.Rate.AsDecimal(),10.,1.e-7);
        },Error));
        TestEqual(FString(TEXT("Three selected frames "))+Extension+TEXT(": ")+Error,Count,3);
        {
            FOdysseyVideoPerformance Preview;Preview.Config.Kind=EOdysseyVideoInput::File;Preview.OpenFile(File);
            auto Wait=[&]{const double Until=FPlatformTime::Seconds()+30;while(Preview.PreviewLoading()&&FPlatformTime::Seconds()<Until){Preview.Tick();FPlatformProcess::Sleep(.01f);}};
            Wait();TestFalse(TEXT("Preview completed"),Preview.PreviewLoading());TestFalse(TEXT("Preview never starts face capture"),Preview.Running());
            TestTrue(TEXT("Preview has a texture: ")+Preview.Status,Preview.PreviewBrush.GetResourceObject()!=nullptr);
            Preview.SeekPreview(.1);Preview.SeekPreview(.3);Wait();TestEqual(TEXT("Latest seek wins"),Preview.Position(),.3,1.e-7);
            Preview.SeekPreview(.2);Preview.Stop();TestFalse(TEXT("Stop cancels pending preview"),Preview.PreviewLoading());
        }
        if(File!=AVI)
        {
            // Stop is nonblocking on the game thread; let the cancelled worker release its decoder.
            const double Until=FPlatformTime::Seconds()+5;bool Removed=false;
            do{Removed=IFileManager::Get().Delete(*File,true,true,true);if(!Removed)FPlatformProcess::Sleep(.01f);}while(!Removed&&FPlatformTime::Seconds()<Until);
            TestTrue(TEXT("Cancelled preview releases file ")+File,Removed);
        }
    }
    IFileManager::Get().Delete(*AVI,true,true);return true;
}

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyVideoDecodeTest,"Odyssey.DNA.VideoPerformance.LocalVideo",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseyVideoDecodeTest::RunTest(const FString&)
{
    const FString Directory=FPaths::ProjectSavedDir()/TEXT("OdysseyVideoTests");IFileManager::Get().MakeDirectory(*Directory,true);
    const FString File=FPaths::ConvertRelativePathToFull(Directory/(FGuid::NewGuid().ToString(EGuidFormats::Digits)+TEXT(".avi")));
    if(!TestTrue(TEXT("Write synthetic AVI"),FFileHelper::SaveArrayToFile(OdysseyVideoTests::Fixture(),*File)))return false;
    FOdysseyVideoInputConfig Config;Config.Kind=EOdysseyVideoInput::File;Config.File=File;Config.InSeconds=.1;Config.OutSeconds=.4;
    Config.Crop=FBox2D(FVector2D(.25,.25),FVector2D(.75,.75));
    FString Error;TArray<double> Times;
    const bool Decoded=FOdysseyVideoInput::Run(Config,[]{return false;},[&](FOdysseyVideoInputFrame&& Frame)
    {
        Times.Add(Frame.SourceSeconds);TestEqual(TEXT("Decoded crop size"),Frame.Size,FIntPoint(64,64));
        TestEqual(TEXT("Owned BGRA byte count"),Frame.BGRA.Num(),64*64*4);
        TestEqual(TEXT("RGB32 bottom-up rows normalized to top-down"),Frame.BGRA[1],uint8(32));
        TestEqual(TEXT("Horizontal crop applied"),Frame.BGRA[2],uint8(32));TestEqual(TEXT("Opaque alpha"),Frame.BGRA[3],uint8(255));
        TestEqual(TEXT("Selected scene includes the intended numbered frames"),Frame.BGRA[0],uint8(17+Times.Num()));
    },Error);
    TestTrue(TEXT("Decode local scene: ")+Error,Decoded);TestEqual(TEXT("Scene includes in and excludes out"),Times.Num(),3);
    if(Times.Num()==3){TestEqual(TEXT("Source timestamp preserved"),Times[0],.1,1.e-8);TestEqual(TEXT("Last scene frame"),Times[2],.3,1.e-8);}
    bool Cancel=false;int Frames=0;
    TestTrue(TEXT("Cancellation releases reader"),FOdysseyVideoInput::Run(Config,[&]{return Cancel;},[&](FOdysseyVideoInputFrame&&){++Frames;Cancel=true;},Error));
    TestEqual(TEXT("No frames after cancellation"),Frames,1);
    Config.InSeconds=10;Config.OutSeconds=11;
    TestFalse(TEXT("Empty scene fails visibly"),FOdysseyVideoInput::Run(Config,[]{return false;},[](FOdysseyVideoInputFrame&&){},Error));
    TestTrue(TEXT("Decoder releases file handles"),IFileManager::Get().Delete(*File,true,true));
    return true;
}

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyAudioPoseTest,"Odyssey.DNA.VideoPerformance.AudioPose",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseyAudioPoseTest::RunTest(const FString&)
{
    FOdysseyVideoTimeline Timeline;
    FOdysseyCameraCapture Input,Output;
    const FName Jaw(TEXT("CTRL_expressions_jawOpen"));
    Input.Ready=true;Input.Head.RotationValid=true;Input.Head.PositionValid=true;
    Input.SampleSeconds=5.;Input.Values.Add(Jaw,0.f);
    Timeline.Push(Input);Timeline.Push(Input);
    TestEqual(TEXT("Repeated Live Link samples are ignored"),Timeline.Poses.Num(),1);
    Input.SampleSeconds+=1./30;Input.Values[Jaw]=1.f;
    Input.Head.Rotation=FQuat(FVector::UpVector,PI/3);
    Input.Head.Translation=FVector(0,2,0);
    Timeline.Push(Input);
    TestFalse(TEXT("No pre-roll pose before the in point"),Timeline.Sample(4.95,Output));
    TestTrue(TEXT("Scene-relative half frame"),Timeline.Sample(5.+1./60,Output));
    TestEqual(TEXT("Jaw interpolation"),Output.Values.FindRef(Jaw),.5f,.0001f);
    TestEqual(TEXT("Head translation"),Output.Head.Translation.Y,1.,.0001);
    TestEqual(TEXT("Shortest arc rotation"),Output.Head.Rotation.GetAngle(),double(PI)/6,.0001);
    Input.SampleSeconds=6.;Timeline.Push(Input);
    TestFalse(TEXT("Never blend across a tracking dropout"),Timeline.Sample(5.5,Output));
    FOdysseyVideoClock Clock;
    double Previous=0,MaxError=0;
    for(int32 I=0;I<600;++I)
    {
        const double Seconds=I/60.;
        const double Mixed=FMath::RoundToDouble(Seconds*48000/1024)*1024/48000;
        const double Current=Clock.Update(123.+Seconds,Mixed);
        MaxError=FMath::Max(MaxError,FMath::Abs(Current-Mixed));
        if(I>0&&Current<=Previous){AddError(TEXT("Playback repeated or reversed"));break;}
        Previous=Current;
    }
    TestTrue(TEXT("Within one display frame of mixer blocks"),MaxError<1./60.);
    return true;
}
