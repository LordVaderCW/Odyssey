// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "SOdysseyFaceAppearance.h"
#include "OdysseyFaceAppearance.h"
#include "Widgets/Input/SComboBox.h"
#include "Widgets/Input/SSpinBox.h"
#include "Widgets/Input/SButton.h"
#include "Widgets/Input/SCheckBox.h"
#include "Widgets/Colors/SColorPicker.h"
#include "Widgets/Colors/SColorBlock.h"
#include "Widgets/Text/STextBlock.h"
#include "Widgets/SBoxPanel.h"
#include "Misc/PackageName.h"
#include "ContentBrowserModule.h"
#include "IContentBrowserSingleton.h"
#include "Modules/ModuleManager.h"
#include "Engine/SkeletalMesh.h"
#include "MetaHumanCharacter.h"
#include "MetaHumanWardrobeItem.h"
#include "Engine/Texture2D.h"
#include "ImageCoreUtils.h"
#include "ObjectTools.h"
#include "Slate/DeferredCleanupSlateBrush.h"
#include "Widgets/Images/SImage.h"

TSharedRef<SWidget> SOdysseyFaceAppearance::MaterialControls(TSharedRef<FOdysseyFaceAppearance> Model,bool Skin,FSimpleDelegate Changed,FSimpleDelegate Save)
{
    auto Layout=SNew(SVerticalBox);
    if(!Skin)Layout->AddSlot().AutoHeight().Padding(4)[SNew(SCheckBox)
        .IsChecked_Lambda([Model]{return Model->DefaultBlinks?ECheckBoxState::Checked:ECheckBoxState::Unchecked;})
        .OnCheckStateChanged_Lambda([Model,Changed](ECheckBoxState State){Model->DefaultBlinks=State==ECheckBoxState::Checked;Changed.ExecuteIfBound();})
        .ToolTipText(FText::FromString(TEXT("Play the installed MetaHuman idle blinks automatically. Animated presets retain their own blink timing; manual blinks stay intact. Disable to inspect a fixed expression.")))
        [SNew(STextBlock).Text(FText::FromString(TEXT("Automatic preset blinks")))]];
    Layout->AddSlot().AutoHeight().Padding(4)[SNew(STextBlock).AutoWrapText(true).Text(FText::FromString(Skin?TEXT("Adjust compatible face and body skin materials."):TEXT("Adjust both eyes. Unsupported controls are disabled for the selected model.")))];
    for(const auto& Parameter:FOdysseyFaceAppearance::MaterialParameters())if(Parameter.Skin==Skin)
    {
        if(Parameter.Color)
        {
            Layout->AddSlot().AutoHeight().Padding(4,2)[SNew(SButton).IsEnabled_Lambda([Model,Parameter]{return Model->SupportsMaterialParameter(Parameter);})
                .OnClicked_Lambda([Model,Parameter,Changed]
                {
                    FColorPickerArgs Args;Args.bUseAlpha=false;Args.bClampValue=true;Args.InitialColor=Model->MaterialColor(Parameter);
                    auto Set=[Model,Parameter,Changed](FLinearColor Color){Model->MaterialColors.Add(Parameter.Name,Color.GetClamped());Model->ApplyMaterialOverrides();Changed.ExecuteIfBound();};
                    Args.OnColorCommitted=FOnLinearColorValueChanged::CreateLambda(Set);Args.OnColorPickerCancelled=FOnColorPickerCancelled::CreateLambda(Set);
                    OpenColorPicker(Args);return FReply::Handled();
                })[SNew(SHorizontalBox)
                    +SHorizontalBox::Slot().AutoWidth().Padding(4)[SNew(SColorBlock).Size(FVector2D(28,16)).Color_Lambda([Model,Parameter]{return Model->MaterialColor(Parameter);})]
                    +SHorizontalBox::Slot().FillWidth(1).VAlign(VAlign_Center)[SNew(STextBlock).Text(FText::FromString(Parameter.Label))]]];
        }
        else Layout->AddSlot().AutoHeight().Padding(4,2)[SNew(SHorizontalBox)
            +SHorizontalBox::Slot().FillWidth(1).VAlign(VAlign_Center)[SNew(STextBlock).Text(FText::FromString(Parameter.Label))]
            +SHorizontalBox::Slot().FillWidth(.7f)[SNew(SSpinBox<float>).MinValue(Parameter.Min).MaxValue(Parameter.Max).Delta(.01f)
                .IsEnabled_Lambda([Model,Parameter]{return Model->SupportsMaterialParameter(Parameter);})
                .Value_Lambda([Model,Parameter]{return Model->MaterialScalar(Parameter);})
                .OnValueChanged_Lambda([Model,Parameter,Changed](float Value){Model->MaterialScalars.Add(Parameter.Name,FMath::Clamp(Value,Parameter.Min,Parameter.Max));Model->ApplyMaterialOverrides();Changed.ExecuteIfBound();})]];
    }
    Layout->AddSlot().AutoHeight().Padding(4)[SNew(SHorizontalBox)
        +SHorizontalBox::Slot()[SNew(SButton).Text(FText::FromString(TEXT("Reset to preset"))).OnClicked_Lambda([Model,Skin,Changed]{Model->ResetMaterialOverrides(Skin);Changed.ExecuteIfBound();return FReply::Handled();})]
        +SHorizontalBox::Slot().Padding(4,0,0,0)[SNew(SButton).Text(FText::FromString(TEXT("Save appearance"))).OnClicked_Lambda([Save]{Save.ExecuteIfBound();return FReply::Handled();})]];
    return Layout;
}
#include "Widgets/Layout/SBox.h"
namespace
{
    FString LabelFor(const FString& Path)
    {
        if(Path.IsEmpty())return TEXT("No hair");
        if(Path==TEXT("/MetaHumanCharacter/Face/SKM_Face.SKM_Face"))return TEXT("Installed rigged template");
        return FPackageName::ObjectPathToObjectName(Path).Replace(TEXT("_Binding"),TEXT("")).Replace(TEXT("_"),TEXT(" "));
    }
}
TSharedPtr<FDeferredCleanupSlateBrush> SOdysseyFaceAppearance::LoadThumbnail(const FString& Path,bool Body)
{
    // Supplied textures and package thumbnails only: never assemble a character or groom.
    UTexture2D* Texture=nullptr;
    if(Path.IsEmpty())Texture=LoadObject<UTexture2D>(nullptr,TEXT("/MetaHumanCharacter/Optional/Grooms/Thumbnails/Hair/None_HairThumb.None_HairThumb"));
    else if(Path.Contains(TEXT("/Bindings/Hair/")))
    {
        const FString Name=TEXT("WI_")+FPackageName::ObjectPathToObjectName(Path).Replace(TEXT("_Binding"),TEXT(""));
        const FString Asset=TEXT("/MetaHumanCharacter/Optional/Grooms/Bindings/Hair/")+Name+TEXT(".")+Name;
        if(auto* Item=LoadObject<UMetaHumanWardrobeItem>(nullptr,*Asset))Texture=Item->ThumbnailImage.LoadSynchronous();
    }
    else if(Path.Contains(TEXT("/Presets/")))
    {
        const FName Name=UMetaHumanCharacter::GetThumbnailPathInPackage(Path,Body?EMetaHumanCharacterThumbnailCameraPosition::Body:EMetaHumanCharacterThumbnailCameraPosition::Face);
        FThumbnailMap Images;ThumbnailTools::ConditionallyLoadThumbnailsForObjects({Name},Images);
        if(const auto* Thumb=Images.Find(Name);Thumb&&Thumb->GetImageWidth()>0&&Thumb->GetImageHeight()>0)
            Texture=UTexture2D::CreateTransient(Thumb->GetImageWidth(),Thumb->GetImageHeight(),FImageCoreUtils::GetPixelFormatForRawImageFormat(Thumb->GetImage().Format),NAME_None,Thumb->GetUncompressedImageData());
    }
    if(Texture)return FDeferredCleanupSlateBrush::CreateBrush(Texture);
    return nullptr;
}
TSharedRef<SWidget> SOdysseyFaceAppearance::PreviewRow(const FString& Path)
{
    if(!Thumbnails.Contains(Path))Thumbnails.Add(Path,LoadThumbnail(Path));
    auto Brush=Thumbnails.FindRef(Path);
    TSharedRef<SWidget> Icon=Brush.IsValid()?StaticCastSharedRef<SWidget>(SNew(SImage).Image(Brush->GetSlateBrush())):StaticCastSharedRef<SWidget>(SNew(STextBlock).Text(FText::FromString(TEXT("—"))).ToolTipText(FText::FromString(TEXT("No supplied thumbnail"))));
    return SNew(SBox).HeightOverride(40)[SNew(SHorizontalBox)
        +SHorizontalBox::Slot().AutoWidth().VAlign(VAlign_Center).Padding(2,0,8,0)[SNew(SBox).WidthOverride(36).HeightOverride(36)[Icon]]
        +SHorizontalBox::Slot().FillWidth(1).VAlign(VAlign_Center)[SNew(STextBlock).Text(FText::FromString(LabelFor(Path)))]];
}
TSharedRef<SWidget> SOdysseyFaceAppearance::Choice(const FString& Label,TArray<TSharedPtr<FString>>& Options,TFunction<FString()> Current,TFunction<void(const FString&)> Select)
{
    static const FComboBoxStyle ThumbnailStyle=FComboBoxStyle(FCoreStyle::Get().GetWidgetStyle<FComboBoxStyle>(TEXT("ComboBox"))).SetMenuRowPadding(FMargin(0));
    return SNew(SVerticalBox)
        +SVerticalBox::Slot().AutoHeight().Padding(4,4)[SNew(STextBlock).Text(FText::FromString(Label))]
        +SVerticalBox::Slot().AutoHeight().Padding(4,0)[SNew(SComboBox<TSharedPtr<FString>>).ComboBoxStyle(&ThumbnailStyle).OptionsSource(&Options).ContentPadding(FMargin(0)).MaxListHeight(400)
            .OnGenerateWidget_Lambda([this](TSharedPtr<FString> Value){return PreviewRow(*Value);})
            .OnSelectionChanged_Lambda([Select](TSharedPtr<FString> Value,ESelectInfo::Type){if(Value.IsValid())Select(*Value);})
            [SNew(STextBlock).Text_Lambda([Current]{return FText::FromString(LabelFor(Current()));})]];
}
void SOdysseyFaceAppearance::Construct(const FArguments&,TSharedRef<FOdysseyFaceAppearance> Model,TFunction<void(const FString&)> ChangeHead,FSimpleDelegate Changed)
{
    Appearance=Model; Faces.Add(MakeShared<FString>(TEXT("/MetaHumanCharacter/Face/SKM_Face.SKM_Face"))); Hairs.Add(MakeShared<FString>());
    for(const FString& Path:FOdysseyFaceAppearance::Discover(false)){Faces.Add(MakeShared<FString>(Path));Skins.Add(MakeShared<FString>(Path));}
    for(const FString& Path:FOdysseyFaceAppearance::Discover(true))Hairs.Add(MakeShared<FString>(Path));
    auto Layout=SNew(SVerticalBox);
    Layout->AddSlot().AutoHeight()[Choice(TEXT("Face preset"),Faces,[Model]{return Model->HeadPath;},ChangeHead)];
    Layout->AddSlot().AutoHeight().Padding(4)[SNew(SButton).Text(FText::FromString(TEXT("Use selected face asset")))
        .ToolTipText(FText::FromString(TEXT("Use a MetaHuman Character or rigged face skeletal mesh selected in the Content Browser.")))
        .OnClicked_Lambda([Model,ChangeHead]{TArray<FAssetData> Assets;FModuleManager::LoadModuleChecked<FContentBrowserModule>(TEXT("ContentBrowser")).Get().GetSelectedAssets(Assets);for(const auto& Asset:Assets){auto* Object=Asset.GetAsset();if(Object && (Object->IsA<UMetaHumanCharacter>()||Object->IsA<USkeletalMesh>())){ChangeHead(Asset.GetObjectPathString());return FReply::Handled();}}Model->Status=TEXT("Select a MetaHuman Character or face skeletal mesh in the Content Browser first.");return FReply::Handled();})];
    Layout->AddSlot().AutoHeight()[Choice(TEXT("Hair"),Hairs,[Model]{return Model->HairPath;},[Model,Changed](const FString& Path){Model->HairPath=Path;Changed.ExecuteIfBound();})];
    Layout->AddSlot().AutoHeight()[Choice(TEXT("Skin appearance from preset"),Skins,[Model]{return Model->SkinPath.IsEmpty()?(Model->HeadPath==TEXT("/MetaHumanCharacter/Face/SKM_Face.SKM_Face")?FString(TEXT("/MetaHumanCharacter/Optional/Presets/Ada.Ada")):Model->HeadPath):Model->SkinPath;},[Model,Changed](const FString& Path){Model->SetSkin(Path);Changed.ExecuteIfBound();})];
    Layout->AddSlot().AutoHeight().Padding(4,8)[SNew(STextBlock).Text(FText::FromString(TEXT("Preview proportions (%)")))
        .ToolTipText(FText::FromString(TEXT("Non-destructive overall head scaling, including its facial rig and hair. This does not sculpt or export modified DNA.")))];
    const TCHAR* Names[]={TEXT("Width"),TEXT("Depth"),TEXT("Height")};
    for(int32 Axis=0;Axis<3;++Axis)
        Layout->AddSlot().AutoHeight().Padding(4,2)[SNew(SHorizontalBox)
            +SHorizontalBox::Slot().FillWidth(1)[SNew(STextBlock).Text(FText::FromString(Names[Axis]))]
            +SHorizontalBox::Slot().FillWidth(1)[SNew(SSpinBox<float>).MinValue(75).MaxValue(125).Delta(1)
                .Value_Lambda([Model,Axis]{return static_cast<float>(Model->Dimensions[Axis]*100);})
                .OnValueChanged_Lambda([Model,Axis,Changed](float Value){Model->Dimensions[Axis]=FMath::Clamp(Value,75.f,125.f)/100.;Changed.ExecuteIfBound();})]];
    Layout->AddSlot().AutoHeight().Padding(4)[SNew(SButton).Text(FText::FromString(TEXT("Reset proportions"))).OnClicked_Lambda([Model,Changed]{Model->Dimensions=FVector::OneVector;Changed.ExecuteIfBound();return FReply::Handled();})];
    Layout->AddSlot().AutoHeight().Padding(4)[SNew(STextBlock).AutoWrapText(true).Text_Lambda([Model]{return FText::FromString(Model->Status);})];
    ChildSlot[Layout];
}
