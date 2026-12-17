// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "SOdysseyFaceInspection.h"
#include "Animation/DebugSkelMeshComponent.h"
#include "Widgets/Colors/SColorPicker.h"
#include "Widgets/Colors/SColorBlock.h"
#include "Widgets/Input/SButton.h"
#include "Widgets/Input/SSearchBox.h"
#include "Widgets/Input/SSpinBox.h"
#include "Widgets/Text/STextBlock.h"
#include "Widgets/Layout/SBox.h"

void SOdysseyFaceInspection::Apply(const FOdysseyFaceInspectionSettings& Value)
{if(Inspector->Apply(Value))OnChanged.ExecuteIfBound();}
void SOdysseyFaceInspection::SetColor(FLinearColor Color,bool Wire)
{auto Value=Inspector->Settings;if(Wire)Value.WireColor=Color;else Value.MeshColor=Color;Apply(Value);}
FReply SOdysseyFaceInspection::PickColor(bool Wire)
{
    FColorPickerArgs Args;Args.ParentWidget=AsShared();Args.bUseAlpha=false;Args.bClampValue=true;
    Args.bOnlyRefreshOnMouseUp=true;Args.InitialColor=Wire?Inspector->Settings.WireColor:Inspector->Settings.MeshColor;
    Args.OnColorCommitted=FOnLinearColorValueChanged::CreateSP(this,&SOdysseyFaceInspection::SetColor,Wire);
    Args.OnColorPickerCancelled=FOnColorPickerCancelled::CreateSP(this,&SOdysseyFaceInspection::SetColor,Wire);
    OpenColorPicker(Args);return FReply::Handled();
}
TSharedRef<SWidget> SOdysseyFaceInspection::ColorButton(const TCHAR* Text,bool Wire)
{
    return SNew(SButton).IsEnabled_Lambda([this]{return Inspector->Settings.Mode!=TEXT("Anatomy wire");}).ToolTipText(FText::FromString(TEXT("Choose a colour for the right-hand mesh only.")))
        .OnClicked(this,&SOdysseyFaceInspection::PickColor,Wire)
        [SNew(SHorizontalBox)
            +SHorizontalBox::Slot().AutoWidth().Padding(3)[SNew(SColorBlock).Size(FVector2D(20,14))
                .Color_Lambda([this,Wire]{return Wire?Inspector->Settings.WireColor:Inspector->Settings.MeshColor;})]
            +SHorizontalBox::Slot().AutoWidth().Padding(3)[SNew(STextBlock).Text(FText::FromString(Text))]];
}
void SOdysseyFaceInspection::FilterBones(const FText& Text)
{
    Bones.Empty();
    if(Inspector->Face)for(int32 I=0;I<Inspector->Face->GetNumBones();++I)
    {const FString Name=Inspector->Face->GetBoneName(I).ToString();if(Name.Contains(Text.ToString()))Bones.Add(MakeShared<FString>(Name));}
    Bones.Sort([](const TSharedPtr<FString>& A,const TSharedPtr<FString>& B){return *A<*B;});
    if(BoneList)BoneList->RefreshOptions();
}
void SOdysseyFaceInspection::Construct(const FArguments&,TSharedRef<FOdysseyFaceInspection> Model,FSimpleDelegate Changed)
{
    Inspector=Model;OnChanged=Changed;
    for(const TCHAR* Mode:{TEXT("Anatomy wire"),TEXT("Wireframe"),TEXT("Solid"),TEXT("Solid + wire"),TEXT("Bone weights")})Modes.Add(MakeShared<FString>(Mode));
    for(int32 LOD=0;LOD<Inspector->LODCount();++LOD)DetailLevels.Add(MakeShared<int32>(LOD));
    FilterBones(FText::GetEmpty());
    auto Item=[](TSharedPtr<FString> Value)->TSharedRef<SWidget>{return SNew(STextBlock).Text(FText::FromString(*Value));};
    ChildSlot[SNew(SVerticalBox)
        +SVerticalBox::Slot().AutoHeight().Padding(4)[SNew(SHorizontalBox)
            +SHorizontalBox::Slot().FillWidth(1).Padding(2)[SNew(SComboBox<TSharedPtr<FString>>).OptionsSource(&Modes).OnGenerateWidget_Lambda(Item)
                .OnSelectionChanged_Lambda([this](TSharedPtr<FString> Mode,ESelectInfo::Type){if(Mode){auto Value=Inspector->Settings;Value.Mode=*Mode;Apply(Value);}})
                [SNew(STextBlock).Text_Lambda([this]{return FText::FromString(Inspector->Settings.Mode);})]]
        ]
        +SVerticalBox::Slot().AutoHeight().Padding(4)[SNew(SHorizontalBox)
            +SHorizontalBox::Slot().FillWidth(1).Padding(2)[ColorButton(TEXT("Wire colour"),true)]
            +SHorizontalBox::Slot().FillWidth(1).Padding(2)[ColorButton(TEXT("Mesh colour"),false)]
]
        +SVerticalBox::Slot().AutoHeight().Padding(4,0)[SNew(SHorizontalBox)
            +SHorizontalBox::Slot().FillWidth(1).Padding(2)[SNew(SSearchBox).HintText(FText::FromString(TEXT("Filter bones…"))).OnTextChanged(this,&SOdysseyFaceInspection::FilterBones)]
        ]
        +SVerticalBox::Slot().AutoHeight().Padding(6,2)[SNew(SHorizontalBox)
            +SHorizontalBox::Slot().FillWidth(1)[SAssignNew(BoneList,SComboBox<TSharedPtr<FString>>).OptionsSource(&Bones).MaxListHeight(300).OnGenerateWidget_Lambda(Item)
                .OnSelectionChanged_Lambda([this](TSharedPtr<FString> Bone,ESelectInfo::Type){if(Bone){auto Value=Inspector->Settings;Value.Bone=*Bone;Value.Mode=TEXT("Bone weights");Apply(Value);}})
                [SNew(STextBlock).Text_Lambda([this]{return FText::FromString(Inspector->Settings.Bone);})]]]
        +SVerticalBox::Slot().AutoHeight().Padding(6,2)[SNew(STextBlock).AutoWrapText(true).Text_Lambda([this]{return FText::FromString(Inspector->Description());})]
        +SVerticalBox::Slot().AutoHeight().Padding(6,2)[SNew(STextBlock).AutoWrapText(true)
            .Text(FText::FromString(TEXT("Eyes white | eyelids red | brows cyan | nose violet | lips pink | cheeks teal | hover yellow")))
            .Visibility_Lambda([this]{return Inspector->Settings.Mode==TEXT("Anatomy wire")?EVisibility::Visible:EVisibility::Collapsed;})]
        +SVerticalBox::Slot().AutoHeight().Padding(6,2)[SNew(STextBlock).AutoWrapText(true).Text(FText::FromString(TEXT("Direct skin weights, 0-1. Purple = no influence. Colours apply to solid / wire modes.")))
            .Visibility_Lambda([this]{return Inspector->Settings.Mode==TEXT("Bone weights")?EVisibility::Visible:EVisibility::Collapsed;})]];
}

TSharedRef<SWidget> SOdysseyFaceInspection::LODControls()
{
    return SNew(SVerticalBox)
        +SVerticalBox::Slot().AutoHeight().Padding(6,2)[SNew(SHorizontalBox)
            +SHorizontalBox::Slot().FillWidth(1)[SNew(SComboBox<TSharedPtr<int32>>).OptionsSource(&DetailLevels)
                .ToolTipText(FText::FromString(TEXT("Higher LOD numbers display fewer triangles in the right viewport only. The shaded head and exported animation stay unchanged.")))
                .OnGenerateWidget_Lambda([this](TSharedPtr<int32> LOD)->TSharedRef<SWidget>{return SNew(STextBlock).Text(FText::FromString(Inspector->DetailLabel(*LOD)));})
                .OnSelectionChanged_Lambda([this](TSharedPtr<int32> LOD,ESelectInfo::Type){if(LOD){auto Value=Inspector->Settings;Value.LOD=*LOD;Apply(Value);}})
                [SNew(STextBlock).AutoWrapText(true).Text_Lambda([this]{return FText::FromString(TEXT("Mesh detail: ")+Inspector->DetailLabel(Inspector->Settings.LOD));})]]];
}
