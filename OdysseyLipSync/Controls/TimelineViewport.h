#pragma once
#include "../Application/DocumentSession.h"
#include "../UI/OdysseyUI.h"

namespace OdysseyLipSync { namespace Controls {
    using namespace System;
    using namespace System::Windows::Forms;

    // The two workspace strips share seconds, not zoom ratios. One common
    // transform includes the end padding needed to show the outermost keys.
    ref class TimelineViewport sealed {
        Application::DocumentSession^ session_;
        bool fullClip_;
        double panStart_;
        int anchor_;
        double LimitSpan(double value){
            return Math::Min(Math::Max(.001,End-Start),Math::Max(4.0/session_->Project->FramesPerSecond,value));
        }
    public:
        TimelineViewport(Application::DocumentSession^ session):TimelineViewport(session,false){}
        // A speech audition can extend beyond the workspace playback range.
        TimelineViewport(Application::DocumentSession^ session,bool fullClip){session_=session;fullClip_=fullClip;Sync();}
        double Start,End,Offset,Span;
        bool Panning;
        event EventHandler^ Changed;
        void Sync(){
            double start=fullClip_?0.:session_->RangeStart,end=fullClip_?session_->Duration:session_->RangeEnd;
            if(Start==start&&End==end&&Span>0)return;
            Start=start;End=end;
            Offset=Start;Span=Math::Max(.001,End-Start);
            Changed(this,EventArgs::Empty);
        }
        int Left(Control^ owner){return UI::OdysseyThemeManager::Scale(owner,8);}
        int Width(Control^ owner){return Math::Max(1,owner->ClientSize.Width-2*Left(owner));}
        float X(Control^ owner,double time){
            return Left(owner)+static_cast<float>((time-Offset)/Span*Width(owner));
        }
        double Time(Control^ owner,int pixel){
            return Offset+(pixel-Left(owner))*Span/Width(owner);
        }
        void Set(double offset,double span){
            Sync();span=LimitSpan(span);
            offset=Math::Max(Start,Math::Min(End-span,offset));
            if(Offset==offset&&Span==span)return;
            Offset=offset;Span=span;Changed(this,EventArgs::Empty);
        }
        void Fit(){Sync();Set(Start,End-Start);}
        void Zoom(Control^ owner,int x,int delta){
            ZoomBy(owner,x,Math::Pow(1.35,delta/120.));
        }
        void ZoomBy(Control^ owner,int x,double factor){
            if(Panning||factor<=0)return;
            Sync();
            double fraction=Math::Max(0.,Math::Min(1.,(x-Left(owner))/(double)Width(owner)));
            double next=LimitSpan(Span/factor);
            Set(Offset+(Span-next)*fraction,next);
        }
        void BeginPan(int x){Sync();Panning=true;panStart_=Offset;anchor_=x;}
        void Pan(Control^ owner,int x){Set(panStart_-(x-anchor_)*Span/Width(owner),Span);}
        void Follow(){
            if(Panning||!session_->IsPlaying)return;
            Sync();
            double t=session_->Position;
            // Keep one eighth of the previous page and reuse both cached plots
            // until the next crossing. Looping also brings the start back.
            if(Span<End-Start&&t>=Start&&t<=End&&(t<Offset||t>Offset+Span))
                Set(t-Span*.125,Span);
        }
    };
}}
