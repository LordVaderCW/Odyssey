// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "MouthWireTopology.h"
namespace OdysseyLipSync { namespace Rendering {
    void MouthWireTopology::Edge(Graphics^ g,Pen^ pen,PointF a,PointF b)
    {
        if(Single::IsNaN(a.X)||Single::IsNaN(a.Y)||Single::IsNaN(b.X)||Single::IsNaN(b.Y)||Single::IsInfinity(a.X)||Single::IsInfinity(a.Y)||Single::IsInfinity(b.X)||Single::IsInfinity(b.Y))throw gcnew InvalidOperationException("Non-finite schematic edge.");
        // Closed lips and collapsed corner loops share vertices. GDI+ antialiasing
        // cannot reliably rasterize these zero/subpixel length segments.
        float dx=a.X-b.X,dy=a.Y-b.Y;if(dx*dx+dy*dy<.01f)return;
        g->DrawLine(pen,a,b);
    }
    float MouthWireTopology::Value(Dictionary<String^,double>^ controls,String^ stem)
    { double value; return controls->TryGetValue("CTRL_expressions_"+stem,value)?static_cast<float>(Math::Max(0.0,Math::Min(1.0,value))):0; }
    array<PointF>^ MouthWireTopology::Lip(Dictionary<String^,double>^ c,bool upper)
    {
        auto points=gcnew array<PointF>(25*4);
        float jaw=Value(c,"jawOpen");
        for(int i=0;i<25;++i)
        {
            float u=(i-12)/12.0f; String^ suffix=u>=0?"L":"R";
            float close=Math::Max(Value(c,"mouthLipsTogetherU"+suffix),Value(c,"mouthLipsTogetherD"+suffix));
            float round=Value(c,"mouthFunnelU"+suffix),purse=Value(c,"mouthLipsPurseU"+suffix),stretch=Value(c,"mouthStretch"+suffix);
            float raise=Value(c,"mouthUpperLipRaise"+suffix),lower=Value(c,"mouthLowerLipDepress"+suffix);
            float roll=Value(c,(upper?"mouthUpperLipRollIn":"mouthLowerLipRollIn")+suffix),press=Value(c,"mouthLipsPress"+suffix);
            float pull=Value(c,"mouthCornerPull"+suffix),down=Value(c,"mouthCornerDepress"+suffix);
            float shape=static_cast<float>(Math::Pow(Math::Max(0.0f,1-u*u),.65));
            float width=.16f+.04f*stretch-.065f*round-.025f*purse-.022f*Value(c,"mouthCornerNarrow"+suffix);
            float aperture=(jaw*.17f+raise*.025f+lower*.035f)*(1-close);
            float center=.17f + .018f*down*u*u-.025f*pull*u*u;
            float inner=center+(upper?-.35f:.65f)*aperture*shape;
            // Lower the upper surface towards the teeth, without crossing the lower
            // lip or breaking a closed seam. Closure owns the contacting contour.
            float upperDrop=Math::Min(.04f*Value(c,"mouthUpperLipTowardsTeeth"+suffix),aperture*.8f);
            if(upper) inner+=upperDrop*shape;
            float thickness=(upper?.026f:.036f)*(1-.8f*roll)*(1-.5f*press)*shape;
            if(!upper){
                float lift=.009f*Value(c,"mouthLowerLipBite"+suffix)+.033f*Value(c,"mouthLowerLipTowardsTeeth"+suffix);
                inner-=Math::Min((aperture-upperDrop)*.55f,lift)*shape;
                thickness*=1+Value(c,"mouthLowerLipRollOut"+suffix);
            }
            if(upper) thickness*=.8f+.3f*static_cast<float>(Math::Sin(Math::Abs(u)*Math::PI*2));
            for(int row=0;row<4;++row) points[row*25+i]=PointF(u*(width+row*.003f),inner+(upper?-1:1)*thickness*row/3);
        }
        return points;
    }
    void MouthWireTopology::Draw(Graphics^ g,Dictionary<String^,double>^ c,float x,float y,float scale)
    {
        for(int half=0;half<2;++half)
        {
            auto p=Lip(c,half==0); auto pen=gcnew Pen(half==0?Color::HotPink:Color::MediumOrchid,1);
            try { for(int row=0;row<4;++row) for(int i=0;i<25;++i)
            {
                PointF a=p[row*25+i]; a=PointF(x+a.X*scale,y+a.Y*scale);
                if(i<24) { PointF b=p[row*25+i+1];Edge(g,pen,a,PointF(x+b.X*scale,y+b.Y*scale)); }
                if(row<3) { PointF b=p[(row+1)*25+i];Edge(g,pen,a,PointF(x+b.X*scale,y+b.Y*scale));
                    if(i<24){b=p[(row+1)*25+i+1];Edge(g,pen,a,PointF(x+b.X*scale,y+b.Y*scale));} }
            }} finally {delete pen;}
        }
        // Concentric cheek/jaw edge loops connect the moving chin to the mouth perimeter.
        auto pen=gcnew Pen(Color::CadetBlue,1); auto chin=gcnew Pen(Color::LightSteelBlue,1);
        try { auto upper=Lip(c,true);auto lower=Lip(c,false);
            auto rings=gcnew array<PointF>(4*49);
            float jaw=Value(c,"jawOpen");
            for(int r=0;r<4;++r) for(int i=0;i<49;++i)
            {
                double angle=i*Math::PI*2/48;float u=static_cast<float>(Math::Cos(angle)); bool top=Math::Sin(angle)<0;
                int idx=Math::Max(0,Math::Min(24,static_cast<int>((u+1)*12)));
                PointF lip=top?upper[75+idx]:lower[75+idx];float t=r/3.0f;
                float outerX=u*.31f,outerY=.14f+static_cast<float>(Math::Sin(angle))*(top?.19f:.26f+jaw*.08f);
                rings[r*49+i]=PointF(x+(lip.X*(1-t)+outerX*t)*scale,y+(lip.Y*(1-t)+outerY*t)*scale);
                auto line=top?pen:chin;
                if(i>0)Edge(g,line,rings[r*49+i-1],rings[r*49+i]);
                if(r>0) {Edge(g,line,rings[(r-1)*49+i],rings[r*49+i]);if(i>0)Edge(g,line,rings[(r-1)*49+i-1],rings[r*49+i]);}
            }
            float close=Math::Max(Value(c,"mouthLipsTogetherUL"),Value(c,"mouthLipsTogetherDL"));
            float teethDown=Value(c,"teethDownU")*.04f;
            if((jaw>.12f||teethDown>0)&&close<1) // Clip teeth and tongue to the lip aperture.
            {
                auto state=g->Save(); auto aperture=gcnew Drawing2D::GraphicsPath();
                try {auto outline=gcnew array<PointF>(50);for(int i=0;i<25;++i){outline[i]=PointF(x+upper[i].X*scale,y+upper[i].Y*scale);outline[25+i]=PointF(x+lower[24-i].X*scale,y+lower[24-i].Y*scale);}aperture->AddPolygon(outline);g->SetClip(aperture,Drawing2D::CombineMode::Intersect);
                    for(int i=0;i<8;++i)g->DrawRectangle(Pens::WhiteSmoke,x+(-.12f+i*.03f)*scale,y+(.15f+teethDown)*scale,.03f*scale,.035f*scale);
                    float tongue=Value(c,"tongueUp")-Value(c,"tongueDown");
                    float width=.06f-.035f*Value(c,"tongueNarrow");
                    float tip=Value(c,"tongueTipUp")*.045f+Math::Min(.05f,.11f*Value(c,"tongueOut"));
                    for(int r=0;r<3;++r){
                        float level=y+(.23f-tongue*.055f+r*.012f*(1-.5f*Value(c,"tongueThin")))*scale;
                        g->DrawCurve(Pens::LightGreen,gcnew array<PointF>{PointF(x-width*scale,level),PointF(x,level-(.01f+tip)*scale),PointF(x+width*scale,level)});
                    }
                } finally {g->Restore(state);delete aperture;}
            }
        } finally {delete pen;delete chin;}
    }
}}
