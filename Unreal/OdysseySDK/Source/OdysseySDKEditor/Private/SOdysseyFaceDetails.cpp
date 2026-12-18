// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "SOdysseyFaceDetails.h"
#include "SOdysseyFaceAppearance.h"
#include "OdysseyFaceAppearance.h"
#include "Widgets/Input/SComboBox.h"
#include "Widgets/Input/SCheckBox.h"
#include "Widgets/Input/SSpinBox.h"
#include "Widgets/Input/SButton.h"
#include "Widgets/Layout/SBox.h"
#include "Widgets/Layout/SExpandableArea.h"
#include "Widgets/Text/STextBlock.h"
#include "Widgets/Images/SImage.h"
#include "Widgets/Colors/SColorPicker.h"
#include "Widgets/Colors/SColorBlock.h"
#include "Widgets/SBoxPanel.h"
#include "Slate/DeferredCleanupSlateBrush.h"
#include "Misc/PackageName.h"
#include "PropertyCustomizationHelpers.h"
#include "AssetRegistry/AssetData.h"
#include "Engine/Texture2D.h"
#include "GroomBindingAsset.h"
namespace
{
    FString Label(const FString& Path){return Path.IsEmpty()?TEXT("None"):FPackageName::ObjectPathToObjectName(Path).Replace(TEXT("_Binding"),TEXT("")).Replace(TEXT("_"),TEXT(" "));}
    TSharedRef<SWidget> ColorControl(const TCHAR* Label,TFunction<FLinearColor()> Get,TFunction<void(FLinearColor)> Set)
    {
        return SNew(SButton).OnClicked_Lambda([Get,Set]
        {FColorPickerArgs Args;Args.bUseAlpha=false;Args.bClampValue=true;Args.InitialColor=Get();Args.OnColorCommitted=FOnLinearColorValueChanged::CreateLambda(Set);Args.OnColorPickerCancelled=FOnColorPickerCancelled::CreateLambda(Set);OpenColorPicker(Args);return FReply::Handled();})
        [SNew(SHorizontalBox)+SHorizontalBox::Slot().AutoWidth().Padding(4)[SNew(SColorBlock).Size(FVector2D(28,16)).Color_Lambda([Get]{return Get();})]
            +SHorizontalBox::Slot().FillWidth(1).VAlign(VAlign_Center)[SNew(STextBlock).Text(FText::FromString(Label))]];
    }
    TSharedRef<SWidget> Slider(const TCHAR* Label,TFunction<float()> Get,TFunction<void(float)> Set)
    {return SNew(SHorizontalBox)+SHorizontalBox::Slot().FillWidth(1).VAlign(VAlign_Center)[SNew(STextBlock).Text(FText::FromString(Label))]
        +SHorizontalBox::Slot().FillWidth(.7f)[SNew(SSpinBox<float>).MinValue(0).MaxValue(1).Delta(.01f).Value_Lambda([Get]{return Get();}).OnValueChanged_Lambda([Set](float Value){Set(Value);})];}
}
TSharedRef<SWidget> SOdysseyFaceDetails::GroomRow(const FString& Path)
{
    if(!Thumbnails.Contains(Path))Thumbnails.Add(Path,SOdysseyFaceAppearance::LoadThumbnail(Path));auto Brush=Thumbnails.FindRef(Path);
    return SNew(SBox).HeightOverride(40)[SNew(SHorizontalBox)
        +SHorizontalBox::Slot().AutoWidth().VAlign(VAlign_Center).Padding(2,0,8,0)[SNew(SBox).WidthOverride(36).HeightOverride(36)[SNew(SImage).Image(Brush.IsValid()?Brush->GetSlateBrush():nullptr)]]
        +SHorizontalBox::Slot().FillWidth(1).VAlign(VAlign_Center)[SNew(STextBlock).Text(FText::FromString(Label(Path)))]];
}
void SOdysseyFaceDetails::Construct(const FArguments&,TSharedRef<FOdysseyFaceAppearance> Model,bool Skin,FSimpleDelegate Changed,FSimpleDelegate Save)
{
    auto Layout=SNew(SVerticalBox);
    for(int32 I=0;I<(Skin?2:6);++I)
    {
        auto Group=SNew(SVerticalBox);
        if(Skin)
        {
            Group->AddSlot().AutoHeight().Padding(4)[SNew(STextBlock).AutoWrapText(true).Text(FText::FromString(TEXT("Choose a white-on-black mask painted on this face's UV layout. Use a mask texture with sRGB off. Colour and roughness follow the animated skin; these surface marks do not change facial geometry.")))];
            Group->AddSlot().AutoHeight().Padding(4)[SNew(SObjectPropertyEntryBox).AllowedClass(UTexture2D::StaticClass()).AllowClear(true)
                .ObjectPath_Lambda([Model,I]{return Model->Details.Skin[I].Mask;})
                .OnObjectChanged_Lambda([Model,I,Changed](const FAssetData& Asset){Model->Details.Skin[I].Mask=Asset.IsValid()?Asset.GetObjectPathString():FString();Model->ApplyMaterialOverrides();Changed.ExecuteIfBound();})];
            Group->AddSlot().AutoHeight().Padding(4)[ColorControl(TEXT("Colour"),[Model,I]{return Model->Details.Skin[I].Color;},[Model,I,Changed](FLinearColor Value){Model->Details.Skin[I].Color=Value.GetClamped();Model->ApplyMaterialOverrides();Changed.ExecuteIfBound();})];
            Group->AddSlot().AutoHeight().Padding(4)[Slider(TEXT("Strength"),[Model,I]{return Model->Details.Skin[I].Strength;},[Model,I,Changed](float Value){Model->Details.Skin[I].Strength=Value;Model->ApplyMaterialOverrides();Changed.ExecuteIfBound();})];
            Group->AddSlot().AutoHeight().Padding(4)[Slider(TEXT("Roughness"),[Model,I]{return Model->Details.Skin[I].Roughness;},[Model,I,Changed](float Value){Model->Details.Skin[I].Roughness=Value;Model->ApplyMaterialOverrides();Changed.ExecuteIfBound();})];
            Group->AddSlot().AutoHeight().Padding(4)[SNew(SButton).Text(FText::FromString(TEXT("Clear mask"))).OnClicked_Lambda([Model,I,Changed]{Model->Details.Skin[I].Mask.Empty();Model->ApplyMaterialOverrides();Changed.ExecuteIfBound();return FReply::Handled();})];
        }
        else
        {
            if(I>0)
            {
                Options[I].Add(MakeShared<FString>());for(const auto& Path:FOdysseyFaceDetails::Discover(I))Options[I].Add(MakeShared<FString>(Path));
                static const FComboBoxStyle ThumbnailStyle=FComboBoxStyle(FCoreStyle::Get().GetWidgetStyle<FComboBoxStyle>(TEXT("ComboBox"))).SetMenuRowPadding(FMargin(0));
                Group->AddSlot().AutoHeight().Padding(4)[SNew(SComboBox<TSharedPtr<FString>>).ComboBoxStyle(&ThumbnailStyle).ContentPadding(FMargin(0)).OptionsSource(&Options[I]).MaxListHeight(400)
                    .OnGenerateWidget_Lambda([this](TSharedPtr<FString> Value){return GroomRow(*Value);})
                    .OnSelectionChanged_Lambda([Model,I,Changed](TSharedPtr<FString> Value,ESelectInfo::Type){if(Value){Model->Details.Grooms[I].Asset=*Value;Changed.ExecuteIfBound();}})
                    [SNew(STextBlock).Text_Lambda([Model,I]{return FText::FromString(Label(Model->Details.Grooms[I].Asset));})]];
                Group->AddSlot().AutoHeight().Padding(4)[SNew(STextBlock).Text(FText::FromString(TEXT("Custom groom binding")))];
                Group->AddSlot().AutoHeight().Padding(4)[SNew(SObjectPropertyEntryBox).AllowedClass(UGroomBindingAsset::StaticClass()).AllowClear(true)
                    .ToolTipText(FText::FromString(TEXT("Choose a compatible groom binding with a source head. Odyssey fits a private copy to the current face.")))
                    .ObjectPath_Lambda([Model,I]{return Model->Details.Grooms[I].Asset;})
                    .OnObjectChanged_Lambda([Model,I,Changed](const FAssetData& Asset){Model->Details.Grooms[I].Asset=Asset.IsValid()?Asset.GetObjectPathString():FString();Changed.ExecuteIfBound();})];
            }
            Group->AddSlot().AutoHeight().Padding(4)[SNew(SCheckBox).IsEnabled_Lambda([Model,I]{return !(I==0?Model->HairPath:Model->Details.Grooms[I].Asset).IsEmpty();})
                .IsChecked_Lambda([Model,I]{return Model->Details.Grooms[I].OverrideColor?ECheckBoxState::Checked:ECheckBoxState::Unchecked;})
                .OnCheckStateChanged_Lambda([Model,I,Changed](ECheckBoxState State){Model->Details.Grooms[I].OverrideColor=State==ECheckBoxState::Checked;Changed.ExecuteIfBound();})
                [SNew(STextBlock).Text(FText::FromString(TEXT("Custom colour")))]];
            auto Colours=SNew(SVerticalBox).IsEnabled_Lambda([Model,I]{return Model->Details.Grooms[I].OverrideColor&&!(I==0?Model->HairPath:Model->Details.Grooms[I].Asset).IsEmpty();});
            Colours->AddSlot().AutoHeight().Padding(4)[ColorControl(TEXT("Dye colour"),[Model,I]{return Model->Details.Grooms[I].Color;},[Model,I,Changed](FLinearColor Value){Model->Details.Grooms[I].Color=Value.GetClamped();Changed.ExecuteIfBound();})];
            Colours->AddSlot().AutoHeight().Padding(4)[Slider(TEXT("Melanin / darkness"),[Model,I]{return Model->Details.Grooms[I].Melanin;},[Model,I,Changed](float V){Model->Details.Grooms[I].Melanin=V;Changed.ExecuteIfBound();})];
            Colours->AddSlot().AutoHeight().Padding(4)[Slider(TEXT("Redness"),[Model,I]{return Model->Details.Grooms[I].Redness;},[Model,I,Changed](float V){Model->Details.Grooms[I].Redness=V;Changed.ExecuteIfBound();})];
            Colours->AddSlot().AutoHeight().Padding(4)[Slider(TEXT("Roughness"),[Model,I]{return Model->Details.Grooms[I].Roughness;},[Model,I,Changed](float V){Model->Details.Grooms[I].Roughness=V;Changed.ExecuteIfBound();})];
            Group->AddSlot().AutoHeight()[Colours];
        }
        Layout->AddSlot().AutoHeight().Padding(0,2)[SNew(SExpandableArea).InitiallyCollapsed(true).HeaderContent()[SNew(STextBlock).Text(FText::FromString(Skin?FOdysseyFaceDetails::SkinKey(I):FOdysseyFaceDetails::GroomLabel(I)))].BodyContent()[Group]];
    }
    Layout->AddSlot().AutoHeight().Padding(4)[SNew(STextBlock).AutoWrapText(true).Text_Lambda([Model]{return FText::FromString(Model->Status);})];
    Layout->AddSlot().AutoHeight().Padding(4)[SNew(SButton).Text(FText::FromString(TEXT("Save appearance"))).OnClicked_Lambda([Save]{Save.ExecuteIfBound();return FReply::Handled();})];
    ChildSlot[Layout];
}
