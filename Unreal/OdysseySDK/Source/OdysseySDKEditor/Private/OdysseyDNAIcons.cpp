// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "OdysseyDNAIcons.h"
#include "Interfaces/IPluginManager.h"
#include "Styling/SlateStyle.h"
#include "Styling/SlateStyleRegistry.h"
#include "Brushes/SlateImageBrush.h"
#include "Brushes/SlateRoundedBoxBrush.h"
#include "Widgets/Layout/SBorder.h"

#include "Widgets/Images/SImage.h"
#include "Widgets/Layout/SBox.h"
#include "Engine/Texture2D.h"
#include "ImageUtils.h"
#include "ImageCore.h"
#include "TextureResource.h"
#include "UObject/StrongObjectPtr.h"

namespace OdysseyDNAIcons
{
    static TSharedPtr<FSlateStyleSet> Style;
    static TArray<TStrongObjectPtr<UTexture2D>> Textures;
    void Initialize()
    {
        if(Style)return;
        Style=MakeShared<FSlateStyleSet>(TEXT("OdysseyDNAIcons"));
        Style->SetContentRoot(IPluginManager::Get().FindPlugin(TEXT("OdysseySDK"))->GetBaseDir()/TEXT("Resources/OdysseyDNA"));
        const FString Resources=IPluginManager::Get().FindPlugin(TEXT("OdysseySDK"))->GetBaseDir()/TEXT("Resources");
        Style->Set(TEXT("BrandIcon"),new FSlateImageBrush(Resources/TEXT("Branding/OdysseyIcon64.png"),FVector2D(20,20)));
        Style->Set(TEXT("DNAIcon"),new FSlateImageBrush(Resources/TEXT("Branding/OdysseyDNAIcon64.png"),FVector2D(20,20)));
        Style->Set(TEXT("DNALogo"),new FSlateImageBrush(Resources/TEXT("Branding/OdysseyDNALogo.png"),FVector2D(1080,256)));
        Style->Set(TEXT("SDKLogo"),new FSlateImageBrush(Resources/TEXT("Branding/OdysseySDKLogo.png"),FVector2D(985,193)));
        Style->Set(TEXT("LipSyncLogo"),new FSlateImageBrush(Resources/TEXT("Branding/OdysseyLipSyncLogo.png"),FVector2D(1254,256)));
        TMap<FString,FImage> Sheets;
        auto Add=[&Sheets](const TCHAR* Name,const TCHAR* Sheet,float W,float H,float L,float T,float R,float B)
        {
            const FString Path=Style->RootToContentDir(Sheet,TEXT(".png"));
            FImage* Source=Sheets.Find(Path);
            if(!Source)
            {
                FImage Loaded;
                if(FImageUtils::LoadImage(*Path,Loaded))
                {
                    FImage Converted;Loaded.CopyTo(Converted,ERawImageFormat::BGRA8,EGammaSpace::sRGB);
                    Source=&Sheets.Add(Path,MoveTemp(Converted));
                }
            }
            if(!Source||Source->SizeX!=int32(W)||Source->SizeY!=int32(H))
            {
                UE_LOG(LogTemp,Warning,TEXT("OdysseyDNA icon sheet unavailable or unexpected size: %s"),*Path);
                const float Scale=20.f/FMath::Max(R-L,B-T);
                auto* Brush=new FSlateImageBrush(Path,FVector2D((R-L)*Scale,(B-T)*Scale));
                Brush->SetUVRegion(FBox2f(FVector2f(L/W,T/H),FVector2f(R/W,B/H)));
                Style->Set(Name,Brush);return;
            }

            // Isolate and pad each icon so mip filtering never samples a neighbouring
            // sprite. Preserve aspect ratio inside the square 20 px display area.
            const int32 Width=int32(R-L),Height=int32(B-T),Side=FMath::Max(Width,Height);
            FImage Icon(Side,Side,ERawImageFormat::BGRA8,EGammaSpace::sRGB);
            FMemory::Memzero(Icon.RawData.GetData(),Icon.RawData.Num());
            for(int32 Y=0;Y<Height;++Y)
                FMemory::Memcpy(Icon.GetPixelPointer((Side-Width)/2,(Side-Height)/2+Y),Source->GetPixelPointer(int32(L),int32(T)+Y),Width*sizeof(FColor));

            UTexture2D* Texture=UTexture2D::CreateTransient(128,128,PF_B8G8R8A8);
            check(Texture);
            Texture->SRGB=true;Texture->NeverStream=true;Texture->LODGroup=TEXTUREGROUP_UI;
            Texture->Filter=TF_Trilinear;Texture->AddressX=TA_Clamp;Texture->AddressY=TA_Clamp;
            Texture->MipGenSettings=TMGS_LeaveExistingMips;
            // A plain PNG Slate brush has no mip chain. Bilinear sampling alone
            // aliases when hundreds of source pixels collapse into one UI pixel.
            // Build gamma-correct, alpha-weighted mip levels from the original;
            // trilinear sampling selects the appropriate level at any DPI scale.
            int32 Level=0;
            for(int32 Size=128;Size>0;Size/=2,++Level)
            {
                FImage Filtered(Size,Size,ERawImageFormat::BGRA8,EGammaSpace::sRGB);
                FImageCore::ResizeImage(Icon,Filtered,FImageCore::EResizeImageFilter::CubicMitchell|FImageCore::EResizeImageFilter::Flag_AlphaWeighted);
                if(Level>0)Texture->GetPlatformData()->Mips.Add(new FTexture2DMipMap(Size,Size,1));
                auto& Mip=Texture->GetPlatformData()->Mips[Level];
                Mip.BulkData.Lock(LOCK_READ_WRITE);
                FMemory::Memcpy(Mip.BulkData.Realloc(Filtered.RawData.Num()),Filtered.RawData.GetData(),Filtered.RawData.Num());
                Mip.BulkData.Unlock();
            }
            Texture->UpdateResource();
            Textures.Emplace(Texture);
            Style->Set(Name,new FSlateImageBrush(Texture,FVector2D(20,20)));
        };
        Add(TEXT("Toolbox"),TEXT("ViewportControls"),2172,724,44,207,466,530);
        Add(TEXT("Undock"),TEXT("Viewport/Undock"),256,256,0,0,256,256);
        Add(TEXT("Split"),TEXT("Viewport/SplitViewport"),256,256,0,0,256,256);
        Add(TEXT("Shaded"),TEXT("Viewport/ShadedViewport"),256,256,0,0,256,256);
        Add(TEXT("Mesh"),TEXT("Viewport/MeshViewport"),256,256,0,0,256,256);
        for(const TCHAR* Name:{TEXT("Dock"),TEXT("Collapse"),TEXT("Expand")})
            Add(Name,*(FString(TEXT("Viewport/"))+Name),256,256,0,0,256,256);
        Add(TEXT("Loop"),TEXT("MediaControls"),2172,724,39,149,542,588);
        Add(TEXT("Play"),TEXT("MediaControls"),2172,724,575,149,1073,588);
        Add(TEXT("Pause"),TEXT("MediaControls"),2172,724,1099,149,1601,589);
        Add(TEXT("Stop"),TEXT("MediaControls"),2172,724,1632,149,2136,589);
        Add(TEXT("CC"),TEXT("Subtitles"),1312,1199,171,252,1135,1001);
        for(const TCHAR* Name:{TEXT("CharacterDesign"),TEXT("LightingCamera"),TEXT("AnimationSuite"),TEXT("ExpressionControl"),TEXT("BlueprintGraph")})
            Style->Set(Name,new FSlateVectorImageBrush(Style->RootToContentDir(FString(TEXT("Toolboxes/"))+Name,TEXT(".svg")),FVector2D(20,20)));
        for(const TCHAR* Name:{TEXT("CameraStart"),TEXT("CameraStop"),TEXT("CameraReference"),TEXT("CameraSettings"),TEXT("Refresh"),TEXT("Record"),TEXT("RecordScene"),TEXT("SaveTake"),TEXT("ResetHead"),TEXT("ClearLayers"),TEXT("OpenVideo")})
            Style->Set(Name,new FSlateVectorImageBrush(Style->RootToContentDir(FString(TEXT("MotionCapture/"))+Name,TEXT(".svg")),FVector2D(20,20)));
        FSlateStyleRegistry::RegisterSlateStyle(*Style);
    }
    void Shutdown()
    {
        if(Style){FSlateStyleRegistry::UnRegisterSlateStyle(*Style);Style.Reset();}
        Textures.Empty();
    }
    TSharedRef<SWidget> Content(const FName& Name)
    {
        return SNew(SBox).WidthOverride(20).HeightOverride(20).HAlign(HAlign_Center).VAlign(VAlign_Center)
            [SNew(SImage).Image(Style->GetBrush(Name))];
    }
    TSharedRef<SWidget> ExpandCollapse(TAttribute<bool> Expanded)
    {
        return SNew(SBox).WidthOverride(20).HeightOverride(20)
            [SNew(SImage).Image_Lambda([Expanded]{return Style->GetBrush(Expanded.Get()?TEXT("Collapse"):TEXT("Expand"));})];
    }
    FSlateColor StateColor(bool Active)
    {
        return FSlateColor(Active?FLinearColor(.06f,.32f,.65f):FLinearColor(.18f,.18f,.18f));
    }
    // Both original wordmarks use navy lettering on transparent pixels.
    static TSharedRef<SWidget> Wordmark(const TCHAR* Brush,const TCHAR* Hint,float Width,float Height)
    {
        static const FSlateRoundedBoxBrush Background(FLinearColor(.88f,.93f,.96f),5.f);
        return SNew(SBorder).BorderImage(&Background).Padding(FMargin(4,0))
            [SNew(SBox).WidthOverride(Width).HeightOverride(Height)
                [SNew(SImage).Image(Style->GetBrush(Brush)).ToolTipText(FText::FromString(Hint))]];
    }
    TSharedRef<SWidget> DnaLogo(float Height)
    {
        return Wordmark(TEXT("DNALogo"),TEXT("Odyssey DNA"),Height*1080.f/256.f,Height);
    }
    TSharedRef<SWidget> SdkLogo(float Height)
    {
        return Wordmark(TEXT("SDKLogo"),TEXT("Odyssey SDK"),Height*985.f/193.f,Height);
    }
}
