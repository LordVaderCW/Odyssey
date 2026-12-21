// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "Widgets/SLeafWidget.h"
#include "Rendering/DrawElements.h"
#include "Styling/CoreStyle.h"

/** Paint-only guides; input remains with the editor viewport. */
class SOdysseyCameraGuides : public SLeafWidget
{
public:
    SLATE_BEGIN_ARGS(SOdysseyCameraGuides){} SLATE_ATTRIBUTE(bool,Bars) SLATE_ATTRIBUTE(bool,Grids) SLATE_END_ARGS()
    void Construct(const FArguments& Args){Bars=Args._Bars;Grids=Args._Grids;SetVisibility(EVisibility::HitTestInvisible);}
    virtual FVector2D ComputeDesiredSize(float) const override{return FVector2D::ZeroVector;}
    virtual int32 OnPaint(const FPaintArgs&,const FGeometry& G,const FSlateRect&,FSlateWindowElementList& Out,int32 Layer,const FWidgetStyle&,bool) const override
    {
        const FVector2D Size=G.GetLocalSize();const float Top=Bars.Get()?FMath::Max(0.f,(float(Size.Y)-float(Size.X)/2.39f)*.5f):0;
        if(Top>0)for(float Y:{0.f,float(Size.Y)-Top})FSlateDrawElement::MakeBox(Out,Layer,G.ToPaintGeometry(FVector2D(Size.X,Top),FSlateLayoutTransform(FVector2D(0,Y))),FCoreStyle::Get().GetBrush("WhiteBrush"),ESlateDrawEffect::None,FLinearColor::Black);
        if(Grids.Get())
        {
            auto Line=[&](FVector2D A,FVector2D B){TArray<FVector2D> Points={A,B};FSlateDrawElement::MakeLines(Out,Layer+1,G.ToPaintGeometry(),Points,ESlateDrawEffect::None,FLinearColor(1,1,1,.5f),true,1);};
            const float H=Size.Y-2*Top;
            for(float Fraction:{.05f,.1f}){const float X=Size.X*Fraction,Y=Top+H*Fraction,R=Size.X-X,B=Top+H*(1-Fraction);Line({X,Y},{R,Y});Line({R,Y},{R,B});Line({R,B},{X,B});Line({X,B},{X,Y});}
            for(float Fraction:{1.f/3,2.f/3}){Line({Size.X*Fraction,Top},{Size.X*Fraction,Top+H});Line({0,Top+H*Fraction},{Size.X,Top+H*Fraction});}
        }
        return Layer+1;
    }
private:
    TAttribute<bool> Bars,Grids;
};
