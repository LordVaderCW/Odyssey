#pragma once
#include "AnimationPlotColors.h"
#include "TimelineViewport.h"

namespace OdysseyLipSync { namespace Controls {
    using namespace System;
    using namespace System::Drawing;
    using namespace System::Windows::Forms;

    // The workspace shares tick positions. Audio labels always show seconds.
    ref class TimelineRuler sealed {
        Graphics^ graphics_;
        Drawing::Font^ font_;
        int width_,height_,tick_,lastRight_;
        float labelY_;
    public:
        static int HeightFor(Control^ owner){return owner->Font->Height+1;}

        static void DrawHead(Control^ owner,Graphics^ g,int x,int height){
        int row=HeightFor(owner),r=UI::OdysseyThemeManager::Scale(owner,5),y=row-UI::OdysseyThemeManager::Scale(owner,4);
        auto gold=UI::OdysseyDrawing::Brush(AnimationPlotColors::RulerHead);
        auto shadow=UI::OdysseyDrawing::Brush(Color::FromArgb(75,52,12));
        g->FillRectangle(shadow,x-1,row,2,height-row);
        g->FillRectangle(gold,x,row,1,height-row);
        auto points=gcnew array<Point>{Point(x-r,y),Point(x+r,y),Point(x+r,row),Point(x,row+r),Point(x-r,row)};
        g->FillPolygon(gold,points);
        auto edge=gcnew Pen(Color::FromArgb(158,108,12));
        try{g->DrawPolygon(edge,points);}finally{delete edge;}
        g->FillRectangle(shadow,x,y+1,1,row-y);
        }
        TimelineRuler(Control^ owner,Graphics^ graphics):TimelineRuler(owner,graphics,owner->ClientSize.Width){}
        TimelineRuler(Control^ owner,Graphics^ graphics,int width){
            graphics_=graphics;
            width_=width;
            height_=HeightFor(owner);
            tick_=UI::OdysseyThemeManager::Scale(owner,4);
            graphics_->FillRectangle(UI::OdysseyDrawing::Brush(AnimationPlotColors::Ruler),0,0,width_,height_);
            graphics_->FillRectangle(UI::OdysseyDrawing::Brush(AnimationPlotColors::RulerEdge),0,height_-1,width_,1);
            graphics_->TextRenderingHint=System::Drawing::Text::TextRenderingHint::AntiAliasGridFit;
            float pixels=Math::Max(1.f,(height_-tick_+1)*.82f);
            font_=gcnew Drawing::Font(owner->Font->FontFamily,pixels,owner->Font->Style,GraphicsUnit::Pixel);
            labelY_=Math::Max(0.f,(height_-tick_+1-font_->GetHeight(graphics_))*.5f);
        }
        ~TimelineRuler(){delete font_;}
        int Measure(String^ text){return (int)Math::Ceiling(graphics_->MeasureString(text,font_).Width);}
        void DrawScale(Control^ owner,Application::DocumentSession^ session,TimelineViewport^ view,bool audio){
            DrawRange(owner,session,view->Offset,view->Span,view->End,view->Left(owner),view->Width(owner),owner->Height,audio,AnimationPlotColors::Grid);
        }
        void DrawRange(Control^ owner,Application::DocumentSession^ session,double offset,double span,double end,int inset,int width,int height,bool audio,Color gridColor){
            int fps=session->Project->FramesPerSecond;
            String^ longest=session->FormatTime(end);
            double units=session->TimeDisplay==0?1:fps;
            int labelWidth=Measure(longest)+UI::OdysseyThemeManager::Scale(owner,16);
            double raw=span*units/Math::Max(1,width/Math::Max(labelWidth,UI::OdysseyThemeManager::Scale(owner,76)));
            double magnitude=Math::Pow(10,Math::Floor(Math::Log10(raw)));
            double ratio=raw/magnitude;
            double step=Math::Max(1.0/fps,(ratio<=1?1:ratio<=2?2:ratio<=5?5:10)*magnitude/units);
            int subdivisions=5;
            if(session->TimeDisplay!=0){
                int frames=(int)Math::Round(step*fps);
                subdivisions=frames%5==0?5:frames%2==0?2:1;
            }
            double minor=step/subdivisions;
            auto grid=UI::OdysseyDrawing::Brush(gridColor);
            for(long long i=(long long)Math::Ceiling(offset/minor-1e-7);i*minor<=offset+span+1e-8;++i){
                double t=i*minor;int x=(int)Math::Round(inset+(t-offset)/span*width);
                bool major=i%subdivisions==0;
                Tick(x,major);
                if(!major)continue;
                graphics_->FillRectangle(grid,x,height_,1,height-height_);
                Label(x,audio?t.ToString("F2"):session->FormatTime(t));
            }
        }
        void Tick(int x,bool major){
            int length=major?tick_:Math::Max(1,tick_/2);
            graphics_->FillRectangle(UI::OdysseyDrawing::Brush(AnimationPlotColors::RulerTick),x,height_-length,1,length);
        }
        void Label(int x,String^ text){
            int width=Measure(text);
            int left=Math::Max(0,Math::Min(x+2,width_-width));
            if(left<lastRight_)return;
            graphics_->DrawString(text,font_,UI::OdysseyDrawing::Brush(AnimationPlotColors::RulerText),(float)left,labelY_);
            lastRight_=left+6;
        }
    };
}}
