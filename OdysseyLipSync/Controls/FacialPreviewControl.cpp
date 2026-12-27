#include "../UI/OdysseyUI.h"
#include "FacialPreviewControl.h"
#include "../Rendering/MetaHumanSchematicPose.h"
#include "../Rendering/MouthWireTopology.h"
using namespace System::Collections::Generic;
using namespace System::ComponentModel;
using namespace Odyssey::Classes::Systems::Dialogue::Characters;
namespace OdysseyLipSync { namespace Controls {
    FacialPreviewControl::FacialPreviewControl(Application::DocumentSession^ session)
    {
        controls_=gcnew Dictionary<String^,double>();worker_=gcnew BackgroundWorker();worker_->DoWork+=gcnew DoWorkEventHandler(this,&FacialPreviewControl::Sample);worker_->RunWorkerCompleted+=gcnew RunWorkerCompletedEventHandler(this,&FacialPreviewControl::Sampled);session_=session; Dock=DockStyle::Fill; BackColor=UI::OdysseyThemeManager::Palette->Viewport; ShowBoneMap=true;ShowTopology=true;ShowOverlays=true;zoom_=1;
        // A cached schematic guide surface, never presented as imported character geometry.
        guide_=gcnew Drawing2D::GraphicsPath();
        for(int direction=0;direction<2;++direction)for(int line=1;line<24;++line){auto points=gcnew array<PointF>(49);for(int step=0;step<=48;++step){double latitude=(direction==0?line/24.0:step/48.0)*Math::PI-Math::PI/2;double longitude=(direction==0?step/48.0:line/24.0)*Math::PI-Math::PI/2;double vertical=Math::Sin(latitude);double radius=.35*Math::Cos(latitude)*(1-.12*Math::Max(0.0,vertical));points[step]=PointF(static_cast<float>(radius*Math::Sin(longitude)),static_cast<float>(.45*vertical+.018*Math::Cos(longitude)*Math::Cos(latitude)));}guide_->StartFigure();guide_->AddLines(points);}
        boneTip_=gcnew ToolTip(); screenBones_=gcnew Dictionary<String^,PointF>();
        SetStyle(ControlStyles::AllPaintingInWmPaint|ControlStyles::UserPaint|ControlStyles::OptimizedDoubleBuffer|ControlStyles::ResizeRedraw,true);
        session_->Changed+=gcnew EventHandler(this,&FacialPreviewControl::RefreshView); session_->PositionChanged+=gcnew EventHandler(this,&FacialPreviewControl::RefreshView);session_->PreviewChanged+=gcnew EventHandler(this,&FacialPreviewControl::RefreshView);
    }
    FacialPreviewControl::~FacialPreviewControl()
    { disposed_=true;pending_=nullptr;feedback_=nullptr;controls_=nullptr;if(!worker_->IsBusy)delete worker_;session_->Changed-=gcnew EventHandler(this,&FacialPreviewControl::RefreshView); session_->PositionChanged-=gcnew EventHandler(this,&FacialPreviewControl::RefreshView);session_->PreviewChanged-=gcnew EventHandler(this,&FacialPreviewControl::RefreshView); delete boneTip_;delete guide_;delete background_; }
    void FacialPreviewControl::RefreshView(Object^,EventArgs^) {if(disposed_)return;if(!Visible||session_->VisualUpdatesSuspended){pending_=nullptr;return;}pending_=session_->CapturePreview();if(!worker_->IsBusy){auto next=pending_;pending_=nullptr;OdysseyLipSync::UI::OdysseyUiDispatcher::StartWorker(worker_,next);}}
    void FacialPreviewControl::Sample(Object^,DoWorkEventArgs^ e){auto sample=safe_cast<Application::PreviewSample^>(e->Argument);e->Result=gcnew array<Object^>{sample->Animation,sample->Evaluate()};}
    void FacialPreviewControl::Sampled(Object^,RunWorkerCompletedEventArgs^ e){if(!disposed_&&IsHandleCreated&&InvokeRequired){BeginInvoke(gcnew RunWorkerCompletedEventHandler(this,&FacialPreviewControl::Sampled),gcnew array<Object^>{nullptr,e});return;}if(disposed_){delete worker_;return;}if(e->Error==nullptr){auto result=safe_cast<array<Object^>^>(e->Result);if(result[0]==session_->CapturePreview()->Animation)controls_=safe_cast<Dictionary<String^,double>^>(result[1]);}if(!Visible||session_->VisualUpdatesSuspended){pending_=nullptr;return;}if(pending_!=nullptr){auto next=pending_;pending_=nullptr;OdysseyLipSync::UI::OdysseyUiDispatcher::StartWorker(worker_,next);}Invalidate();}
    void FacialPreviewControl::OnVisibleChanged(EventArgs^ e)
    {Control::OnVisibleChanged(e);if(session_!=nullptr&&worker_!=nullptr)RefreshView(this,e);}
    void FacialPreviewControl::DrawBackground(Graphics^ target,float size,float x,float y)
    {
        if(background_==nullptr||background_->Size!=ClientSize||backgroundZoom_!=zoom_||
            backgroundTheme_!=UI::OdysseyThemeManager::Revision||backgroundTopology_!=ShowTopology||backgroundFont_!=Font)
        {
            delete background_;background_=nullptr;
            auto next=gcnew Bitmap(Width,Height,Imaging::PixelFormat::Format32bppPArgb);
            auto g=Graphics::FromImage(next);
            try
            {
                g->Clear(UI::OdysseyThemeManager::Palette->Viewport);
                g->SmoothingMode=Drawing2D::SmoothingMode::AntiAlias;
                g->DrawString("FDS schematic • no DNA geometry",Font,UI::OdysseyDrawing::Brush(UI::OdysseyThemeManager::Palette->ViewportText),4.0f,3.0f);
                if(ShowTopology)
                {
                    auto state=g->Save();auto wire=gcnew Pen(Color::FromArgb(85,UI::OdysseyThemeManager::Palette->ViewportText),1.0f/size);
                    try{g->TranslateTransform(x,y);g->ScaleTransform(size,size);g->DrawPath(wire,guide_);}
                    finally{g->Restore(state);delete wire;}
                    auto edge=gcnew Pen(UI::OdysseyThemeManager::Palette->ViewportText,2);
                    try{g->DrawEllipse(edge,x-size*.35f,y-size*.46f,size*.7f,size*.9f);}finally{delete edge;}
                }
                background_=next;next=nullptr;backgroundZoom_=zoom_;backgroundTheme_=UI::OdysseyThemeManager::Revision;backgroundTopology_=ShowTopology;backgroundFont_=Font;
            }
            finally{delete g;delete next;}
        }
        target->DrawImageUnscaled(background_,0,0);
    }
    void FacialPreviewControl::SetFeedback(Unreal::FaceFeedback^ frame)
    {
        // Expiration also needs one repaint so a disconnected stream returns to
        // the authored pose. Unchanged or absent feedback needs no repaint.
        if(frame!=nullptr&&(DateTime::UtcNow-frame->Received).TotalSeconds>=1)frame=nullptr;
        if(Object::ReferenceEquals(feedback_,frame))return;
        feedback_=frame;if(Visible&&!session_->VisualUpdatesSuspended)Invalidate();
    }
    void FacialPreviewControl::OnMouseMove(MouseEventArgs^ e)
    {
        Control::OnMouseMove(e); String^ name=""; double closest=100;
        if(ShowBoneMap) for each(auto bone in screenBones_) { double dx=e->X-bone.Value.X,dy=e->Y-bone.Value.Y,dist=dx*dx+dy*dy; if(dist<closest) { closest=dist; name=bone.Key; } }
        if(name!=lastBone_) { lastBone_=name; boneTip_->SetToolTip(this,name); }
    }
    void FacialPreviewControl::OnMouseWheel(MouseEventArgs^ e){Control::OnMouseWheel(e);zoom_=Math::Max(.5,Math::Min(3.0,zoom_*(e->Delta>0?1.1:.9)));Invalidate();}
    void FacialPreviewControl::OnPaint(PaintEventArgs^ e)
    {
        Control::OnPaint(e);if(Width<=0||Height<=0)return;
        bool returned=feedback_!=nullptr&&(DateTime::UtcNow-feedback_->Received).TotalSeconds<1;auto controls=returned?feedback_->Curves:controls_;
        auto pose=OdysseyLipSync::Rendering::MetaHumanSchematicPose::Sample(controls);
        float size=static_cast<float>(zoom_*Math::Max(20.0,Math::Min((Width-16)/.7,(Height-44)/.9))), x=Width/2.0f, y=22+size*.46f;
        screenBones_->Clear(); for each(auto bone in pose) screenBones_[bone.Key]=PointF(x+bone.Value.X*size,y+bone.Value.Y*size);
        auto face=gcnew Pen(UI::OdysseyThemeManager::Palette->ViewportText,2); auto brow=gcnew Pen(UI::OdysseyThemeManager::Palette->ViewportText,4); auto lid=gcnew Pen(UI::OdysseyThemeManager::Palette->ViewportText,2);
        try
        {
            auto g=e->Graphics; g->SmoothingMode=Drawing2D::SmoothingMode::AntiAlias;
            DrawBackground(g,size,x,y);

            for each(String^ side in gcnew array<String^>{"L","R"})
            {
                String^ p="FACIAL_"+side+"_"; auto eye=gcnew Drawing2D::GraphicsPath();
                try
                {
                    eye->AddBezier(screenBones_[p+"EyeCornerInner"],screenBones_[p+"EyelidUpperA"],screenBones_[p+"EyelidUpperB"],screenBones_[p+"EyeCornerOuter"]);
                    eye->AddBezier(screenBones_[p+"EyeCornerOuter"],screenBones_[p+"EyelidLowerB"],screenBones_[p+"EyelidLowerA"],screenBones_[p+"EyeCornerInner"]); eye->CloseFigure();
                    g->FillPath(UI::OdysseyDrawing::Brush(BackColor),eye);auto state=g->Save();
                    try { g->SetClip(eye,Drawing2D::CombineMode::Intersect); auto pupil=screenBones_[p+"Pupil"]; float r=size*.026f;
                        g->DrawEllipse(UI::OdysseyDrawing::Pen(UI::OdysseyThemeManager::Palette->ViewportText),pupil.X-r,pupil.Y-r,2*r,2*r); g->DrawEllipse(UI::OdysseyDrawing::Pen(UI::OdysseyThemeManager::Palette->Accent),pupil.X-r*.45f,pupil.Y-r*.45f,r*.9f,r*.9f); }
                    finally { g->Restore(state); }
                    g->DrawPath(lid,eye);
                    g->DrawCurve(brow,gcnew array<PointF>{screenBones_[p+"ForeheadIn"],screenBones_[p+"ForeheadMid"],screenBones_[p+"ForeheadOut"]},.4f);
                }
                finally { delete eye; }
            }
            g->DrawLines(face,gcnew array<PointF>{PointF(x,y-size*.08f),PointF(x-size*.025f,y+size*.06f),PointF(x+size*.025f,y+size*.06f)});
            if(ShowTopology)OdysseyLipSync::Rendering::MouthWireTopology::Draw(g,controls,x,y,size);
            if(ShowBoneMap) for each(auto bone in screenBones_) g->FillEllipse(UI::OdysseyDrawing::Brush(UI::OdysseyThemeManager::Palette->Accent),bone.Value.X-2,bone.Value.Y-2,4.0f,4.0f);
            if(ShowOverlays)g->DrawString(returned?"Live Unreal return • "+feedback_->Pose:session_->LayerPreview!=nullptr?"Auditioning expression layers":session_->UpperFacePreview==nullptr?"Playing authored curves":"Auditioning unsaved eye / brow pose",Font,UI::OdysseyDrawing::Brush(UI::OdysseyThemeManager::Palette->ViewportText),4.0f,static_cast<float>(Height-23));
        }
        finally { delete face; delete brow; delete lid; }
    }
}}
