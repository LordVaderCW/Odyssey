// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "SOdysseySpeechBlend.h"
#include "Widgets/SLeafWidget.h"
#include "Rendering/DrawElements.h"
#include "Widgets/Input/SButton.h"
#include "Widgets/Input/SCheckBox.h"
#include "Widgets/Input/SComboBox.h"
#include "Widgets/Input/SSpinBox.h"
#include "Widgets/Text/STextBlock.h"
#include "Widgets/Layout/SBox.h"
namespace
{
    class SEaseGraph : public SLeafWidget
    {
    public:
        SLATE_BEGIN_ARGS(SEaseGraph){} SLATE_END_ARGS()
        TSharedPtr<FOdysseySpeechBlend> Model;
        void Construct(const FArguments&,TSharedRef<FOdysseySpeechBlend> InModel){Model=InModel;}
        virtual FVector2D ComputeDesiredSize(float) const override{return FVector2D(200,70);}
        virtual int32 OnPaint(const FPaintArgs&,const FGeometry& G,const FSlateRect&,FSlateWindowElementList& Out,int32 Layer,const FWidgetStyle&,bool) const override
        {
            const FVector2D Size=G.GetLocalSize();TArray<FVector2D> Points;
            for(int32 I=0;I<=64;++I){const float T=I/64.f;Points.Add(FVector2D(8+T*(Size.X-16),Size.Y-8-Model->Ease(T)*(Size.Y-16)));}
            FSlateDrawElement::MakeLines(Out,Layer,G.ToPaintGeometry(),Points,ESlateDrawEffect::None,FLinearColor(.1f,.8f,1.f),true,2.f);return Layer;
        }
    };
}
TSharedRef<SWidget> SOdysseySpeechBlend::Number(const TCHAR* Label,float FOdysseySpeechBlend::*Member,float Max)
{
    return SNew(SHorizontalBox)
        +SHorizontalBox::Slot().VAlign(VAlign_Center).Padding(6,2)[SNew(STextBlock).Text(FText::FromString(Label))]
        +SHorizontalBox::Slot().AutoWidth().Padding(4,2)[SNew(SBox).WidthOverride(90)[SNew(SSpinBox<float>).MinValue(0).MaxValue(Max).Delta(Max>1?5.f:.05f).MaxFractionalDigits(2)
            .Value_Lambda([this,Member]{return Settings.Get()->*Member;})
            .OnValueChanged_Lambda([this,Member,Max](float Value){if(FMath::IsFinite(Value)){Settings.Get()->*Member=FMath::Clamp(Value,0.f,Max);OnChanged.ExecuteIfBound();}})]];
}
void SOdysseySpeechBlend::Construct(const FArguments&,TSharedRef<FOdysseySpeechBlend> Model,FSimpleDelegate Changed,FSimpleDelegate Save)
{
    Settings=Model;OnChanged=Changed;
    for(const TCHAR* Name:{TEXT("Linear"),TEXT("SmoothStep"),TEXT("SmootherStep")})Shapes.Add(MakeShared<FString>(Name));
    ChildSlot[SNew(SVerticalBox)
        +SVerticalBox::Slot().AutoHeight().Padding(6,3)[SNew(SCheckBox).IsChecked_Lambda([this]{return Settings->Enabled?ECheckBoxState::Checked:ECheckBoxState::Unchecked;})
            .OnCheckStateChanged_Lambda([this](ECheckBoxState Value){Settings->Enabled=Value==ECheckBoxState::Checked;OnChanged.ExecuteIfBound();})[SNew(STextBlock).Text(FText::FromString(TEXT("Blend speech transitions")))]]
        +SVerticalBox::Slot().AutoHeight()[Number(TEXT("Phoneme blend (ms)"),&FOdysseySpeechBlend::PhonemeMs,400)]
        +SVerticalBox::Slot().AutoHeight()[Number(TEXT("Word blend (ms)"),&FOdysseySpeechBlend::WordMs,400)]
        +SVerticalBox::Slot().AutoHeight()[Number(TEXT("Blend amount"),&FOdysseySpeechBlend::Strength,1)]
        +SVerticalBox::Slot().AutoHeight().Padding(6,3)[SNew(SComboBox<TSharedPtr<FString>>).OptionsSource(&Shapes)
            .OnGenerateWidget_Lambda([](TSharedPtr<FString> Value){return SNew(STextBlock).Text(FText::FromString(*Value));})
            .OnSelectionChanged_Lambda([this](TSharedPtr<FString> Value,ESelectInfo::Type){if(Value.IsValid()){Settings->Shape=*Value;OnChanged.ExecuteIfBound();}})
            [SNew(STextBlock).Text_Lambda([this]{return FText::FromString(Settings->Shape);})]]
        +SVerticalBox::Slot().AutoHeight()[SNew(SEaseGraph,Model)]
        +SVerticalBox::Slot().AutoHeight().Padding(6,3)[SNew(STextBlock).AutoWrapText(true).Text(FText::FromString(TEXT("Preview layer before expressions. Silence, lip contact and authored tracks stay protected. Source animation exports are unchanged.")))]
        +SVerticalBox::Slot().AutoHeight().Padding(4)[SNew(SHorizontalBox)
            +SHorizontalBox::Slot()[SNew(SButton).Text(FText::FromString(TEXT("Reset blending"))).OnClicked_Lambda([this]{*Settings=FOdysseySpeechBlend();OnChanged.ExecuteIfBound();return FReply::Handled();})]
            +SHorizontalBox::Slot()[SNew(SButton).Text(FText::FromString(TEXT("Save blending"))).OnClicked_Lambda([Save]{Save.ExecuteIfBound();return FReply::Handled();})]]];
}
