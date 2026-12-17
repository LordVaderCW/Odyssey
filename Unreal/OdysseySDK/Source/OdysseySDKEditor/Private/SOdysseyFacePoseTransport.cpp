// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "SOdysseyFacePoseTransport.h"
#include "Widgets/Input/SButton.h"
#include "Widgets/Input/SCheckBox.h"
#include "Widgets/Input/SSlider.h"
#include "Widgets/Input/SSpinBox.h"
#include "Widgets/Text/STextBlock.h"
#include "Widgets/Layout/SBox.h"

void SOdysseyFacePoseTransport::Construct(const FArguments&,TSharedRef<FOdysseyFacePoseLibrary> Library,TFunction<double()> SpeechSeconds,FSimpleDelegate Changed)
{
    Model=Library;Seconds=MoveTemp(SpeechSeconds);OnChanged=Changed;
    ChildSlot[SNew(SVerticalBox)
        +SVerticalBox::Slot().AutoHeight().Padding(8,2)[SNew(SHorizontalBox)
            .IsEnabled_Lambda([this]{return Model->Active&&Model->Duration>0;})
            +SHorizontalBox::Slot().AutoWidth().Padding(0,0,4,0)[SNew(SButton).Text(FText::FromString(TEXT("Play"))).IsEnabled_Lambda([this]{return !Model->Playing;})
                .OnClicked_Lambda([this]{Model->SetPlaying(true,Seconds());OnChanged.ExecuteIfBound();return FReply::Handled();})]
            +SHorizontalBox::Slot().AutoWidth().Padding(0,0,4,0)[SNew(SButton).Text(FText::FromString(TEXT("Pause"))).IsEnabled_Lambda([this]{return Model->Playing;})
                .OnClicked_Lambda([this]{Model->SetPlaying(false,Seconds());OnChanged.ExecuteIfBound();return FReply::Handled();})]
            +SHorizontalBox::Slot().AutoWidth().Padding(0,0,8,0)[SNew(SButton).Text(FText::FromString(TEXT("Stop")))
                .OnClicked_Lambda([this]{Model->SetPlaying(false,Seconds());Model->Seek(0,Seconds());OnChanged.ExecuteIfBound();return FReply::Handled();})]
            +SHorizontalBox::Slot().FillWidth(1).VAlign(VAlign_Center).Padding(4,0)[SNew(SSlider)
                .Value_Lambda([this]{return Model->Duration>0?static_cast<float>(Model->PoseTime/Model->Duration):0.f;})
                .OnMouseCaptureBegin_Lambda([this]{ResumeAfterScrub=Model->Playing;Model->SetPlaying(false,Seconds());})
                .OnValueChanged_Lambda([this](float Value){Model->Seek(Value*Model->Duration,Seconds());OnChanged.ExecuteIfBound();})
                .OnMouseCaptureEnd_Lambda([this]{if(ResumeAfterScrub)Model->SetPlaying(true,Seconds());})]
            +SHorizontalBox::Slot().AutoWidth().Padding(6,0)[SNew(SBox).WidthOverride(90)[SNew(SSpinBox<double>)
                .MinValue(0).MaxValue_Lambda([this]{return Model->Duration;}).Delta(.01).MaxFractionalDigits(3)
                .Value_Lambda([this]{return Model->PoseTime;})
                .OnValueCommitted_Lambda([this](double Value,ETextCommit::Type){Model->Seek(Value,Seconds());OnChanged.ExecuteIfBound();})]]
            +SHorizontalBox::Slot().AutoWidth().VAlign(VAlign_Center).Padding(0,0,8,0)[SNew(STextBlock)
                .Text_Lambda([this]{return FText::FromString(FString::Printf(TEXT("/ %.3f s"),Model->Duration));})]
            +SHorizontalBox::Slot().AutoWidth().VAlign(VAlign_Center).Padding(0,0,8,0)[SNew(SCheckBox)
                .IsChecked_Lambda([this]{return Model->Loop?ECheckBoxState::Checked:ECheckBoxState::Unchecked;})
                .OnCheckStateChanged_Lambda([this](ECheckBoxState Value){Model->SetLoop(Value==ECheckBoxState::Checked,Seconds());})
                [SNew(STextBlock).Text(FText::FromString(TEXT("Loop")))]]]];
}
