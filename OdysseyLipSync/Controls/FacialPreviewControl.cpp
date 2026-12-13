#include "FacialPreviewControl.h"
#include "../Rendering/MetaHumanSchematicPose.h"
using namespace System::Collections::Generic;
using namespace Odyssey::Classes::Systems::Dialogue::Characters;
namespace OdysseyLipSync { namespace Controls {
    FacialPreviewControl::FacialPreviewControl(Application::DocumentSession^ session)
    {
        session_=session; Dock=DockStyle::Fill; BackColor=Color::FromArgb(32,36,42); ShowBoneMap=true;
        boneTip_=gcnew ToolTip(); screenBones_=gcnew Dictionary<String^,PointF>();
        SetStyle(ControlStyles::AllPaintingInWmPaint|ControlStyles::UserPaint|ControlStyles::OptimizedDoubleBuffer|ControlStyles::ResizeRedraw,true);
        session_->Changed+=gcnew EventHandler(this,&FacialPreviewControl::RefreshView); session_->PositionChanged+=gcnew EventHandler(this,&FacialPreviewControl::RefreshView);
    }
    FacialPreviewControl::~FacialPreviewControl()
    { session_->Changed-=gcnew EventHandler(this,&FacialPreviewControl::RefreshView); session_->PositionChanged-=gcnew EventHandler(this,&FacialPreviewControl::RefreshView); delete boneTip_; }
    void FacialPreviewControl::RefreshView(Object^,EventArgs^) { Invalidate(); }
    void FacialPreviewControl::OnMouseMove(MouseEventArgs^ e)
    {
        Control::OnMouseMove(e); String^ name=""; double closest=100;
        if(ShowBoneMap) for each(auto bone in screenBones_) { double dx=e->X-bone.Value.X,dy=e->Y-bone.Value.Y,dist=dx*dx+dy*dy; if(dist<closest) { closest=dist; name=bone.Key; } }
        if(name!=lastBone_) { lastBone_=name; boneTip_->SetToolTip(this,name); }
    }
    void FacialPreviewControl::OnPaint(PaintEventArgs^ e)
    {
        Control::OnPaint(e); auto animation=session_->Animation; double time=session_->Position;
        auto controls=MetaHumanFaceMap::Evaluate(animation,time,session_->UpperFacePreview);
        auto pose=OdysseyLipSync::Rendering::MetaHumanSchematicPose::Sample(controls);
        float jaw=animation==nullptr?0:static_cast<float>(animation->Evaluate("jawOpen",time));
        float closure=animation==nullptr?0:static_cast<float>(animation->Evaluate("lipClose",time));
        float round=animation==nullptr?0:static_cast<float>(animation->Evaluate("lipRound",time));
        float stretch=animation==nullptr?0:static_cast<float>(animation->Evaluate("lipStretch",time));
        float size=static_cast<float>(Math::Max(20,Math::Min(Width-25,Height-90))), x=Width/2.0f, y=55+size/2;
        screenBones_->Clear(); for each(auto bone in pose) screenBones_[bone.Key]=PointF(x+bone.Value.X*size,y+bone.Value.Y*size);
        auto face=gcnew Pen(Color::Silver,2); auto lip=gcnew Pen(Color::LightCoral,2); auto brow=gcnew Pen(Color::Gainsboro,4); auto lid=gcnew Pen(Color::LightSteelBlue,2);
        try
        {
            auto g=e->Graphics; g->SmoothingMode=Drawing2D::SmoothingMode::AntiAlias;
            g->DrawString("MetaHuman eye / brow bone map - UE 5.6.1",Font,Brushes::Gainsboro,4.0f,3.0f);
            g->DrawString("Schematic projection; character L is viewer right",Font,Brushes::Gray,4.0f,20.0f);
            g->DrawEllipse(face,x-size*.35f,y-size*.46f,size*.7f,size*.9f);
            for each(String^ side in gcnew array<String^>{"L","R"})
            {
                String^ p="FACIAL_"+side+"_"; auto eye=gcnew Drawing2D::GraphicsPath();
                try
                {
                    eye->AddBezier(screenBones_[p+"EyeCornerInner"],screenBones_[p+"EyelidUpperA"],screenBones_[p+"EyelidUpperB"],screenBones_[p+"EyeCornerOuter"]);
                    eye->AddBezier(screenBones_[p+"EyeCornerOuter"],screenBones_[p+"EyelidLowerB"],screenBones_[p+"EyelidLowerA"],screenBones_[p+"EyeCornerInner"]); eye->CloseFigure();
                    g->FillPath(Brushes::WhiteSmoke,eye); auto state=g->Save();
                    try { g->SetClip(eye,Drawing2D::CombineMode::Intersect); auto pupil=screenBones_[p+"Pupil"]; float r=size*.026f;
                        g->FillEllipse(Brushes::SteelBlue,pupil.X-r,pupil.Y-r,2*r,2*r); g->FillEllipse(Brushes::Black,pupil.X-r*.45f,pupil.Y-r*.45f,r*.9f,r*.9f); }
                    finally { g->Restore(state); }
                    g->DrawPath(lid,eye);
                    g->DrawCurve(brow,gcnew array<PointF>{screenBones_[p+"ForeheadIn"],screenBones_[p+"ForeheadMid"],screenBones_[p+"ForeheadOut"]},.4f);
                }
                finally { delete eye; }
            }
            g->DrawLines(face,gcnew array<PointF>{PointF(x,y-size*.08f),PointF(x-size*.025f,y+size*.06f),PointF(x+size*.025f,y+size*.06f)});
            float mouthWidth=size*(.3f+stretch*.12f-round*.15f), mouthHeight=Math::Max(2.0f,size*(.03f+jaw*.2f)*(1-closure));
            g->DrawEllipse(lip,x-mouthWidth/2,y+size*.17f-mouthHeight/2,mouthWidth,mouthHeight);
            if(ShowBoneMap) for each(auto bone in screenBones_) g->FillEllipse(Brushes::DeepSkyBlue,bone.Value.X-2,bone.Value.Y-2,4.0f,4.0f);
            g->DrawString(session_->UpperFacePreview==nullptr?"Playing authored curves":"Auditioning unsaved eye / brow pose",Font,Brushes::Gainsboro,4.0f,static_cast<float>(Height-23));
        }
        finally { delete face; delete lip; delete brow; delete lid; }
    }
}}
