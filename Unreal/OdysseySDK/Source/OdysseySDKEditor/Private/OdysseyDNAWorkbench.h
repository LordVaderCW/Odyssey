// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "Widgets/Layout/SBorder.h"
#include "Widgets/Layout/SBox.h"
#include "Widgets/Input/SButton.h"
#include "Widgets/Input/SSlider.h"
#include "Widgets/Input/SSpinBox.h"
#include "Widgets/Input/SCheckBox.h"
#include "Widgets/Text/STextBlock.h"
#include "Styling/CoreStyle.h"

namespace OdysseyDNAWorkbench
{
    inline const FLinearColor Accent(.12f,.82f,.60f);
    inline const FLinearColor Muted(.52f,.64f,.76f);
    inline const FLinearColor Surface(.019f,.024f,.031f);

    inline TSharedRef<SWidget> Panel(TSharedRef<SWidget> Body,FMargin Padding=FMargin(10,8))
    {
        return SNew(SBorder).BorderImage(FCoreStyle::Get().GetBrush(TEXT("WhiteBrush")))
            .BorderBackgroundColor(Surface).Padding(Padding)[Body];
    }
    inline TSharedRef<SWidget> Section(const TCHAR* Title,TSharedRef<SWidget> Body)
    {
        return Panel(SNew(SVerticalBox)
            +SVerticalBox::Slot().AutoHeight().Padding(0,0,0,5)[SNew(STextBlock)
                .Text(FText::FromString(Title)).Font(FCoreStyle::GetDefaultFontStyle("Bold",9)).ColorAndOpacity(Muted)]
            +SVerticalBox::Slot().AutoHeight()[Body]);
    }
    inline TSharedRef<SWidget> Row(TAttribute<FText> Title,TSharedRef<SWidget> Value)
    {
        return SNew(SHorizontalBox)
            +SHorizontalBox::Slot().AutoWidth().VAlign(VAlign_Center).Padding(0,3,8,3)
                [SNew(STextBlock).Text(Title)]
            +SHorizontalBox::Slot().FillWidth(1).HAlign(HAlign_Right).VAlign(VAlign_Center)[Value];
    }
    inline TSharedRef<SWidget> Row(const TCHAR* Title,TSharedRef<SWidget> Value)
    {
        return Row(FText::FromString(Title),Value);
    }
    inline TSharedRef<SWidget> Field(const TCHAR* Title,TSharedRef<SWidget> Editor)
    {
        return SNew(SHorizontalBox)
            +SHorizontalBox::Slot().AutoWidth().VAlign(VAlign_Center).Padding(0,0,8,0)
                [SNew(SBox).WidthOverride(98)[SNew(STextBlock).Text(FText::FromString(Title))]]
            +SHorizontalBox::Slot().FillWidth(1).VAlign(VAlign_Center)[Editor];
    }

    inline TSharedRef<SWidget> ActionRow(TSharedRef<SWidget> Editor,TSharedRef<SWidget> Action)
    {
        return SNew(SHorizontalBox)
            +SHorizontalBox::Slot().FillWidth(1).VAlign(VAlign_Center)[Editor]
            +SHorizontalBox::Slot().AutoWidth().Padding(5,0,0,0).VAlign(VAlign_Center)
                [SNew(SBox).WidthOverride(65)[Action]];
    }

    // Use a logarithmic slider for native light units. Numeric entry stays linear.
    inline TSharedRef<SWidget> Adjust(const TCHAR* Title,const TCHAR* Hint,float Low,float High,float Step,
        TAttribute<float> Value,FOnFloatValueChanged Commit)
    {
        const bool Light=High>=10000.f;
        auto Apply=[Low,High,Commit](float V)
        {
            if(FMath::IsFinite(V))Commit.ExecuteIfBound(FMath::Clamp(V,Low,High));
        };
        auto Controls=SNew(SHorizontalBox)
            +SHorizontalBox::Slot().FillWidth(1).VAlign(VAlign_Center).Padding(0,0,7,0)
                [SNew(SSlider).SliderHandleColor(Accent)
                    .Value_Lambda([Value,Low,High,Light]{
                        const float V=FMath::Clamp(Value.Get(),Low,High);
                        return Light?FMath::Loge(1.f+V)/FMath::Loge(1.f+High):(V-Low)/(High-Low);
                    })
                    .OnValueChanged_Lambda([Low,High,Light,Apply](float T){
                        Apply(T>=1.f?High:Light?FMath::Pow(1.f+High,T)-1.f:FMath::Lerp(Low,High,T));
                    })]
            +SHorizontalBox::Slot().AutoWidth().VAlign(VAlign_Center)[SNew(SBox).WidthOverride(Light?86:72)
                [SNew(SSpinBox<float>).MinValue(Low).MaxValue(High).MinSliderValue(Low)
                    .MaxSliderValue_Lambda([Light,Value,High]{return Light?FMath::Clamp(Value.Get()*2.f,10.f,High):High;})
                    .Delta(Step).MinFractionalDigits(0).MaxFractionalDigits(3).Value(Value).OnValueChanged_Lambda(Apply)]];
        return SNew(SBox).Padding(0,1).ToolTipText(FText::FromString(Hint))[Field(Title,Controls)];
    }

    inline TSharedRef<SWidget> Toggle(TAttribute<FText> Title,const TCHAR* Hint,TAttribute<bool> Value,FOnCheckStateChanged Changed)
    {
        return SNew(SBox).ToolTipText(FText::FromString(Hint))[Row(Title,SNew(SCheckBox)
            .IsChecked_Lambda([Value]{return Value.Get()?ECheckBoxState::Checked:ECheckBoxState::Unchecked;})
            .OnCheckStateChanged(Changed))];
    }
    inline TSharedRef<SWidget> Toggle(const TCHAR* Title,const TCHAR* Hint,TAttribute<bool> Value,FOnCheckStateChanged Changed)
    {
        return Toggle(FText::FromString(Title),Hint,Value,Changed);
    }
}
