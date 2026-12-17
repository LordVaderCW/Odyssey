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
        virtual FVector2D ComputeDesiredSize(float) const override{return FVector2D(200,130);}
        virtual int32 OnPaint(const FPaintArgs&,const FGeometry& G,const FSlateRect&,FSlateWindowElementList& Out,int32 Layer,const FWidgetStyle&,bool) const override
        {
            const FVector2D Size=G.GetLocalSize();
            const FLinearColor Colors[]={FLinearColor(.1f,.8f,1.f),FLinearColor(1.f,.65f,.1f),FLinearColor(.9f,.35f,.8f)};
            const float Span=FMath::Max(40.f,FMath::Max(Model->PhonemeMs,Model->WordMs));
            for(int32 C=0;C<3;++C)
            {
                TArray<FVector2D> Points;
                for(int32 I=0;I<=160;++I){const float T=I/160.f;Points.Add(FVector2D(8+T*(Size.X-16),Size.Y-8-Model->GraphValue((T-.5f)*Span,C)*(Size.Y-16)));}
                FSlateDrawElement::MakeLines(Out,Layer+C,G.ToPaintGeometry(),Points,ESlateDrawEffect::None,Colors[C],true,2.f);
            }
            return Layer+2;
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
    Settings=Model;OnChanged=Changed;OnSave=Save;
    for(const TCHAR* Name:{TEXT("Linear"),TEXT("SmoothStep"),TEXT("SmootherStep"),TEXT("Ease"),TEXT("Ease In"),TEXT("Ease Out"),TEXT("Ease In Out"),TEXT("Bezier"),TEXT("Step")})Shapes.Add(MakeShared<FString>(Name));
    ChildSlot[SNew(SVerticalBox)
        +SVerticalBox::Slot().AutoHeight().Padding(6,3)[SNew(SComboBox<TSharedPtr<FString>>).OptionsSource(&Shapes)
            .OnGenerateWidget_Lambda([](TSharedPtr<FString> Value){return SNew(STextBlock).Text(FText::FromString(*Value));})
            .OnSelectionChanged_Lambda([this](TSharedPtr<FString> Value,ESelectInfo::Type){if(Value.IsValid()){Settings->Shape=*Value;OnChanged.ExecuteIfBound();}})
            [SNew(STextBlock).Text_Lambda([this]{return FText::FromString(Settings->Shape);})]]
        +SVerticalBox::Slot().AutoHeight()[SNew(SVerticalBox).Visibility_Lambda([this]{return Settings->Shape==TEXT("Bezier")?EVisibility::Visible:EVisibility::Collapsed;})
            +SVerticalBox::Slot().AutoHeight()[Number(TEXT("Handle 1 time"),&FOdysseySpeechBlend::BezierX1,1)]
            +SVerticalBox::Slot().AutoHeight()[Number(TEXT("Handle 1 value"),&FOdysseySpeechBlend::BezierY1,1)]
            +SVerticalBox::Slot().AutoHeight()[Number(TEXT("Handle 2 time"),&FOdysseySpeechBlend::BezierX2,1)]
            +SVerticalBox::Slot().AutoHeight()[Number(TEXT("Handle 2 value"),&FOdysseySpeechBlend::BezierY2,1)]]
        +SVerticalBox::Slot().AutoHeight()[SNew(SEaseGraph,Model)]
        +SVerticalBox::Slot().AutoHeight().Padding(6,2)[SNew(STextBlock).ColorAndOpacity(FLinearColor(.1f,.8f,1.f)).Text(FText::FromString(TEXT("Cyan: phoneme transition")))]
        +SVerticalBox::Slot().AutoHeight().Padding(6,2)[SNew(STextBlock).ColorAndOpacity(FLinearColor(1.f,.65f,.1f)).Text(FText::FromString(TEXT("Amber: word transition")))]
        +SVerticalBox::Slot().AutoHeight().Padding(6,2)[SNew(STextBlock).ColorAndOpacity(FLinearColor(.9f,.35f,.8f)).Text(FText::FromString(TEXT("Pink: blend strength envelope (phoneme)")))]
        +SVerticalBox::Slot().AutoHeight().Padding(6,2)[SNew(STextBlock).AutoWrapText(true).Text_Lambda([this]{return FText::FromString(FString::Printf(TEXT("Time: -%.0f to +%.0f ms, boundary at centre. Values: 0 to 1. Durations and strength: Blends > Speech blending."),FMath::Max(40.f,FMath::Max(Settings->PhonemeMs,Settings->WordMs))/2,FMath::Max(40.f,FMath::Max(Settings->PhonemeMs,Settings->WordMs))/2));})]
        +SVerticalBox::Slot().AutoHeight().Padding(6,3)[SNew(STextBlock).AutoWrapText(true).Text(FText::FromString(TEXT("Preview layer before expressions. Silence, lip contact and authored tracks stay protected. Source animation exports are unchanged.")))]];
}

TSharedRef<SWidget> SOdysseySpeechBlend::BlendingControls()
{
    return SNew(SVerticalBox)
        +SVerticalBox::Slot().AutoHeight().Padding(6,3)[SNew(SCheckBox).IsChecked_Lambda([this]{return Settings->Enabled?ECheckBoxState::Checked:ECheckBoxState::Unchecked;})
            .OnCheckStateChanged_Lambda([this](ECheckBoxState Value){Settings->Enabled=Value==ECheckBoxState::Checked;OnChanged.ExecuteIfBound();})[SNew(STextBlock).Text(FText::FromString(TEXT("Blend speech transitions")))]]
        +SVerticalBox::Slot().AutoHeight()[Number(TEXT("Phoneme blend (ms)"),&FOdysseySpeechBlend::PhonemeMs,400)]
        +SVerticalBox::Slot().AutoHeight()[Number(TEXT("Word blend (ms)"),&FOdysseySpeechBlend::WordMs,400)]
        +SVerticalBox::Slot().AutoHeight()[Number(TEXT("Blend amount"),&FOdysseySpeechBlend::Strength,1)]
        +SVerticalBox::Slot().AutoHeight().Padding(4)[SNew(SHorizontalBox)
            +SHorizontalBox::Slot()[SNew(SButton).Text(FText::FromString(TEXT("Reset blending"))).OnClicked_Lambda([this]{*Settings=FOdysseySpeechBlend();OnChanged.ExecuteIfBound();return FReply::Handled();})]
            +SHorizontalBox::Slot()[SNew(SButton).Text(FText::FromString(TEXT("Save blending"))).OnClicked_Lambda([this]{OnSave.ExecuteIfBound();return FReply::Handled();})]];
}
