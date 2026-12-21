// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "Widgets/SLeafWidget.h"
#include "Widgets/SCompoundWidget.h"
#include "Rendering/DrawElements.h"
#include "Widgets/Input/SComboBox.h"
#include "Widgets/Input/SSpinBox.h"
#include "Widgets/Text/STextBlock.h"
#include "Widgets/Layout/SBox.h"
#include "OdysseyIncomingTuning.h"
class SOdysseyIncomingGraph : public SLeafWidget
{
public:
    SLATE_BEGIN_ARGS(SOdysseyIncomingGraph){} SLATE_END_ARGS()
    void Construct(const FArguments&,const FOdysseyIncomingTuning* InModel,FString InRegion){Model=InModel;Region=MoveTemp(InRegion);ForceVolatile(true);}
    virtual FVector2D ComputeDesiredSize(float) const override{return {200,100};}
    virtual int32 OnPaint(const FPaintArgs&,const FGeometry& G,const FSlateRect&,FSlateWindowElementList& Out,int32 Layer,const FWidgetStyle&,bool) const override
    {
        const FVector2D S=G.GetLocalSize();TArray<FVector2D> Diagonal={{8,S.Y-8},{S.X-8,8}},Curve;
        FSlateDrawElement::MakeLines(Out,Layer,G.ToPaintGeometry(),Diagonal,ESlateDrawEffect::None,FLinearColor(.3,.3,.3),true);
        for(int32 I=0;I<=160;++I){const float X=I/160.f;Curve.Add({8+X*(S.X-16),S.Y-8-Model->Value(X,Region)*(S.Y-16)});}
        FSlateDrawElement::MakeLines(Out,Layer+1,G.ToPaintGeometry(),Curve,ESlateDrawEffect::None,FLinearColor(.1,.65,1),true,2);return Layer+1;
    }
private:
    const FOdysseyIncomingTuning* Model=nullptr;FString Region;
};
/** Uses the same evaluator, shape vocabulary and normalized Bezier handles as speech curves. */
class SOdysseyIncomingCurve : public SCompoundWidget
{
public:
    SLATE_BEGIN_ARGS(SOdysseyIncomingCurve){} SLATE_END_ARGS()
    void Construct(const FArguments&,FOdysseyIncomingTuning* InModel,FString InRegion,FSimpleDelegate InChanged)
    {
        Model=InModel;Region=MoveTemp(InRegion);Changed=InChanged;
        for(const TCHAR* Shape:{TEXT("Linear"),TEXT("SmoothStep"),TEXT("SmootherStep"),TEXT("Ease"),TEXT("Ease In"),TEXT("Ease Out"),TEXT("Ease In Out"),TEXT("Bezier"),TEXT("Step")})Shapes.Add(MakeShared<FString>(Shape));
        auto Box=SNew(SVerticalBox);
        Box->AddSlot().AutoHeight().Padding(2)[SNew(SComboBox<TSharedPtr<FString>>).OptionsSource(&Shapes)
            .OnGenerateWidget_Lambda([](TSharedPtr<FString> V){return SNew(STextBlock).Text(FText::FromString(*V));})
            .OnSelectionChanged_Lambda([this](TSharedPtr<FString> V,ESelectInfo::Type){if(V){Model->Regions[Region].Curve.Shape=*V;Changed.ExecuteIfBound();}})
            [SNew(STextBlock).Text_Lambda([this]{return FText::FromString(Model->Regions[Region].Curve.Shape);})]];
        auto Handles=SNew(SVerticalBox).Visibility_Lambda([this]{return Model->Regions[Region].Curve.Shape==TEXT("Bezier")?EVisibility::Visible:EVisibility::Collapsed;});
        Handles->AddSlot().AutoHeight()[Handle(TEXT("Handle 1 time"),&FOdysseySpeechBlend::BezierX1)];
        Handles->AddSlot().AutoHeight()[Handle(TEXT("Handle 1 value"),&FOdysseySpeechBlend::BezierY1)];
        Handles->AddSlot().AutoHeight()[Handle(TEXT("Handle 2 time"),&FOdysseySpeechBlend::BezierX2)];
        Handles->AddSlot().AutoHeight()[Handle(TEXT("Handle 2 value"),&FOdysseySpeechBlend::BezierY2)];
        Box->AddSlot().AutoHeight()[Handles];Box->AddSlot().AutoHeight()[SNew(SOdysseyIncomingGraph,Model,Region)];
        Box->AddSlot().AutoHeight().Padding(6,2)[SNew(STextBlock).Text(FText::FromString(TEXT("Input 0-1 / tuned output 0-1")))];ChildSlot[Box];
    }
private:
    FOdysseyIncomingTuning* Model=nullptr;FString Region;FSimpleDelegate Changed;TArray<TSharedPtr<FString>> Shapes;
    TSharedRef<SWidget> Handle(const TCHAR* Label,float FOdysseySpeechBlend::*Member)
    {
        return SNew(SHorizontalBox)
            +SHorizontalBox::Slot().VAlign(VAlign_Center).Padding(6,2)[SNew(STextBlock).Text(FText::FromString(Label))]
            +SHorizontalBox::Slot().AutoWidth().Padding(4,2)[SNew(SBox).WidthOverride(90)[SNew(SSpinBox<float>).MinValue(0).MaxValue(1).Delta(.05f)
                .Value_Lambda([this,Member]{return Model->Regions[Region].Curve.*Member;})
                .OnValueChanged_Lambda([this,Member](float V){if(FMath::IsFinite(V)){Model->Regions[Region].Curve.*Member=FMath::Clamp(V,0.f,1.f);Changed.ExecuteIfBound();}})]];
    }
};
