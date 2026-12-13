// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "SOdysseyFaceAppearance.h"
#include "OdysseyFaceAppearance.h"
#include "Widgets/Input/SComboBox.h"
#include "Widgets/Input/SSpinBox.h"
#include "Widgets/Input/SButton.h"
#include "Widgets/Text/STextBlock.h"
#include "Widgets/SBoxPanel.h"
#include "Misc/PackageName.h"
#include "ContentBrowserModule.h"
#include "IContentBrowserSingleton.h"
#include "Modules/ModuleManager.h"
#include "Engine/SkeletalMesh.h"
#include "MetaHumanCharacter.h"
namespace
{
    FString LabelFor(const FString& Path)
    {
        if(Path.IsEmpty())return TEXT("No hair");
        if(Path==TEXT("/MetaHumanCharacter/Face/SKM_Face.SKM_Face"))return TEXT("Installed rigged template");
        return FPackageName::ObjectPathToObjectName(Path).Replace(TEXT("_Binding"),TEXT("")).Replace(TEXT("_"),TEXT(" "));
    }
}
TSharedRef<SWidget> SOdysseyFaceAppearance::Choice(const FString& Label,TArray<TSharedPtr<FString>>& Options,TFunction<FString()> Current,TFunction<void(const FString&)> Select)
{
    return SNew(SVerticalBox)
        +SVerticalBox::Slot().AutoHeight().Padding(4,4)[SNew(STextBlock).Text(FText::FromString(Label))]
        +SVerticalBox::Slot().AutoHeight().Padding(4,0)[SNew(SComboBox<TSharedPtr<FString>>).OptionsSource(&Options)
            .OnGenerateWidget_Lambda([](TSharedPtr<FString> Value){return SNew(STextBlock).Text(FText::FromString(LabelFor(*Value)));})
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
    Layout->AddSlot().AutoHeight().Padding(4)[SNew(SButton).Text(FText::FromString(TEXT("Generate facial rig (Epic service)")))
        .IsEnabled_Lambda([Model]{return !Model->HasRig()&&!Model->Rigging();})
        .ToolTipText(FText::FromString(TEXT("Sends this preset's geometry to Epic's MetaHuman rigging service. Requires Epic sign-in. The preview enables speech after the genuine rig is ready.")))
        .OnClicked_Lambda([Model]{Model->RequestRig();return FReply::Handled();})];
    Layout->AddSlot().AutoHeight().Padding(4)[SNew(STextBlock).AutoWrapText(true).Text_Lambda([Model]{return FText::FromString(Model->Status);})];
    ChildSlot[Layout];
}
