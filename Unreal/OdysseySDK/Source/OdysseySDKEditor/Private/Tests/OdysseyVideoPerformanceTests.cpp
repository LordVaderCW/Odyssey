// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "Misc/AutomationTest.h"
#include "Misc/FileHelper.h"
#include "Misc/Paths.h"
#include "HAL/FileManager.h"
#include "../OdysseyVideoInput.h"
#include "../OdysseyVideoPerformance.h"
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
    return true;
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
