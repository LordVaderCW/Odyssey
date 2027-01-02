#include "../UI/OdysseyUI.h"
#include "FacialPreviewControl.h"
#include "../Rendering/MetaHumanSchematicPose.h"
#include "../Rendering/MouthWireTopology.h"
using namespace System::Collections::Generic;
using namespace System::ComponentModel;
using namespace OdysseyLipSync::Rendering;
using namespace Odyssey::Classes::Systems::Dialogue::Characters;
namespace OdysseyLipSync { namespace Controls {
    FacialPreviewControl::FacialPreviewControl(Application::DocumentSession^ session)
    {
        mesh_=gcnew MetaHumanModel();mesh_->DetailLevel=3;requestedDna_=UI::OdysseyControlSettings::Current->PreviewDnaPath;
        UI::OdysseyControlSettings::Changed+=gcnew EventHandler(this,&FacialPreviewControl::PreviewPreferences);
        controls_=gcnew Dictionary<String^,double>();worker_=gcnew BackgroundWorker();worker_->DoWork+=gcnew DoWorkEventHandler(this,&FacialPreviewControl::Sample);worker_->RunWorkerCompleted+=gcnew RunWorkerCompletedEventHandler(this,&FacialPreviewControl::Sampled);session_=session; Dock=DockStyle::Fill; BackColor=UI::OdysseyThemeManager::Palette->Viewport; ShowBoneMap=false;ShowMesh=false;ShowEyelashes=false;ShowTopology=true;ShowOverlays=true;camera_=gcnew SchematicCamera();camera_->PreviewPose();TabStop=true;
        renderStatus_=gcnew Label();renderStatus_->AutoSize=false;renderStatus_->Dock=DockStyle::Top;renderStatus_->Height=24;renderStatus_->BackColor=UI::OdysseyThemeManager::Palette->Viewport;renderStatus_->ForeColor=UI::OdysseyThemeManager::Palette->ViewportText;renderStatus_->TextAlign=ContentAlignment::MiddleLeft;renderStatus_->Padding=System::Windows::Forms::Padding(4,0,4,0);renderStatus_->Visible=false;Controls->Add(renderStatus_);
        screenBones_=gcnew Dictionary<String^,PointF>();
        SetStyle(ControlStyles::AllPaintingInWmPaint|ControlStyles::UserPaint|ControlStyles::ResizeRedraw,true);
        session_->Changed+=gcnew EventHandler(this,&FacialPreviewControl::RefreshView); session_->PositionChanged+=gcnew EventHandler(this,&FacialPreviewControl::RefreshView);session_->PreviewChanged+=gcnew EventHandler(this,&FacialPreviewControl::RefreshView);
    }
    FacialPreviewControl::~FacialPreviewControl()
    { disposed_=true;pending_=nullptr;feedback_=nullptr;controls_=nullptr;if(!worker_->IsBusy){delete worker_;delete mesh_;}UI::OdysseyControlSettings::Changed-=gcnew EventHandler(this,&FacialPreviewControl::PreviewPreferences);session_->Changed-=gcnew EventHandler(this,&FacialPreviewControl::RefreshView); session_->PositionChanged-=gcnew EventHandler(this,&FacialPreviewControl::RefreshView);session_->PreviewChanged-=gcnew EventHandler(this,&FacialPreviewControl::RefreshView); delete background_; }
    void FacialPreviewControl::PreviewPreferences(Object^,EventArgs^)
    {auto path=UI::OdysseyControlSettings::Current->PreviewDnaPath;if(path!=requestedDna_){requestedDna_=path;delete background_;background_=nullptr;frameKey_=nullptr;RefreshView(this,EventArgs::Empty);Invalidate();}}
    void FacialPreviewControl::RefreshView(Object^,EventArgs^) {if(disposed_)return;if(!Visible||session_->VisualUpdatesSuspended){pending_=nullptr;return;}pending_=session_->CapturePreview();if(!worker_->IsBusy){auto next=pending_;pending_=nullptr;OdysseyLipSync::UI::OdysseyUiDispatcher::StartWorker(worker_,next);}}
    void FacialPreviewControl::Sample(Object^,DoWorkEventArgs^ e)
    {
        auto sample=safe_cast<Application::PreviewSample^>(e->Argument);
        auto returned=feedback_;
        if(returned!=nullptr&&(DateTime::UtcNow-returned->Received).TotalSeconds>=.25)returned=nullptr;
        auto local=returned!=nullptr&&returned->Motion!=nullptr?nullptr:sample->Evaluate();
        auto values=returned!=nullptr?returned->Compose(local):local;
        if(!UseSchematic)mesh_->EvaluatePose(requestedDna_,values,returned==nullptr?nullptr:returned->Motion);
        e->Result=gcnew array<Object^>{sample->Animation,values};
    }
    void FacialPreviewControl::Sampled(Object^,RunWorkerCompletedEventArgs^ e)
    {
        if(!disposed_&&IsHandleCreated&&InvokeRequired){
            BeginInvoke(gcnew RunWorkerCompletedEventHandler(this,&FacialPreviewControl::Sampled),gcnew array<Object^>{nullptr,e});return;
        }
        if(disposed_){delete worker_;delete mesh_;return;}
        if(e->Error==nullptr){
            auto result=safe_cast<array<Object^>^>(e->Result);
            if(result[0]==session_->CapturePreview()->Animation)controls_=safe_cast<Dictionary<String^,double>^>(result[1]);
        }
        if(reportedLevel_!=DetailLevel||reportedCount_!=DetailLevelCount){
            reportedLevel_=DetailLevel;reportedCount_=DetailLevelCount;
            DetailLevelsChanged(this,EventArgs::Empty);
        }
        if(!Visible||session_->VisualUpdatesSuspended){pending_=nullptr;return;}
        if(pending_!=nullptr){
            auto next=pending_;pending_=nullptr;OdysseyLipSync::UI::OdysseyUiDispatcher::StartWorker(worker_,next);
        }
        Invalidate();
    }
    void FacialPreviewControl::OnVisibleChanged(EventArgs^ e)
    {Control::OnVisibleChanged(e);if(session_!=nullptr&&worker_!=nullptr)RefreshView(this,e);}
    void FacialPreviewControl::OnEnabledChanged(EventArgs^ e)
    {
        // WinForms synchronously repaints UserPaint controls while changing Enabled.
        // Retain the current frame during that transition and queue normal rendering;
        // locking editors for a background load must not initialize a GPU viewport.
        bool previous=changingEnabled_;changingEnabled_=true;
        try{Control::OnEnabledChanged(e);}
        finally{changingEnabled_=previous;}
        Invalidate();
    }
    void FacialPreviewControl::SetFeedback(Unreal::FaceFeedback^ frame)
    {
        // Expiration also needs one repaint so a disconnected stream returns to
        // the authored pose. Unchanged or absent feedback needs no repaint.
        if(frame!=nullptr&&(DateTime::UtcNow-frame->Received).TotalSeconds>=.25)frame=nullptr;
        if(Object::ReferenceEquals(feedback_,frame))return;
        feedback_=frame;
        // During playback PositionChanged schedules one solve and one present.
        if(!session_->IsPlaying)RefreshView(this,EventArgs::Empty);
    }
    void FacialPreviewControl::OnMouseDown(MouseEventArgs^ e)
    {
        Control::OnMouseDown(e);Focus();
        dragMode_=e->Button==System::Windows::Forms::MouseButtons::Right?1:e->Button==System::Windows::Forms::MouseButtons::Left&&(ModifierKeys&Keys::Control)==Keys::Control?2:0;
        if(dragMode_){dragPoint_=e->Location;Capture=true;}
    }
    void FacialPreviewControl::OnMouseUp(MouseEventArgs^ e){Control::OnMouseUp(e);dragMode_=0;Capture=false;}
    void FacialPreviewControl::OnMouseCaptureChanged(EventArgs^ e){Control::OnMouseCaptureChanged(e);if(!Capture)dragMode_=0;}
    void FacialPreviewControl::OnMouseMove(MouseEventArgs^ e)
    {
        Control::OnMouseMove(e);
        if(dragMode_){int dx=e->X-dragPoint_.X,dy=e->Y-dragPoint_.Y;dragPoint_=e->Location;if(dragMode_==1)camera_->Pan(dx,dy,Width,Height);else camera_->Orbit(dx,dy);Invalidate();return;}

    }
    void FacialPreviewControl::OnMouseWheel(MouseEventArgs^ e)
    {Control::OnMouseWheel(e);if((ModifierKeys&Keys::Control)==Keys::Control)camera_->Lens(e->Delta);else camera_->Zoom=Math::Max(.5,Math::Min(2.0,camera_->Zoom*Math::Pow(1.1,e->Delta/120.0)));Invalidate();}
    PointF FacialPreviewControl::Project(SchematicPoint p,Dictionary<String^,double>^ c,double weight)
    {return camera_->Project(SchematicGeometry::Transform(p,c,weight),Width,Height);}
    void FacialPreviewControl::Wire(Graphics^ g,Pen^ pen,SchematicPoint a,SchematicPoint b,Dictionary<String^,double>^ c,double weight)
    {auto p=Project(a,c,weight),q=Project(b,c,weight);double dx=p.X-q.X,dy=p.Y-q.Y;if(dx*dx+dy*dy>.01)g->DrawLine(pen,p,q);}
    void FacialPreviewControl::WndProc(Message% m)
    {
        bool old=printing_,enabledChange=changingEnabled_,enableMessage=m.Msg==0xA;
        if(m.Msg==0x317||m.Msg==0x318)printing_=true;
        if(enableMessage)changingEnabled_=true;
        try{Control::WndProc(m);}
        finally{printing_=old;changingEnabled_=enabledChange;}
        if(enableMessage)Invalidate();
    }
    void FacialPreviewControl::OnPaintBackground(PaintEventArgs^ e)
    {if(!DeferringEnabledPaint()&&(UseSchematic||!mesh_->Ready))Control::OnPaintBackground(e);}
    void FacialPreviewControl::OnPaint(PaintEventArgs^ e)
    {
        Control::OnPaint(e);if(DeferringEnabledPaint()||Width<=0||Height<=0)return;
        if(!UseSchematic)
        {
            bool current=mesh_->DnaPath==(String::IsNullOrWhiteSpace(requestedDna_)?MetaHumanModel::DefaultPath():requestedDna_);
            renderStatus_->Visible=ShowOverlays&&current&&mesh_->Ready;renderStatus_->Text=mesh_->Status;
            renderStatus_->BackColor=UI::OdysseyThemeManager::Palette->Viewport;renderStatus_->ForeColor=UI::OdysseyThemeManager::Palette->ViewportText;
            if(!printing_&&current&&mesh_->Ready&&mesh_->Present(Handle,Width,Height,camera_,ShowMesh,ShowTopology,ShowBoneMap,ShowEyelashes))return;
            String^ key=String::Join("|",gcnew array<Object^>{Width,Height,mesh_->Revision,UI::OdysseyThemeManager::Revision,camera_->Yaw,camera_->Pitch,camera_->PanX,camera_->PanY,camera_->FieldOfView,camera_->Zoom,ShowMesh,ShowTopology,ShowBoneMap,ShowEyelashes});
            if(current&&key!=frameKey_){auto next=mesh_->Capture(Width,Height,camera_,ShowMesh,ShowTopology,ShowBoneMap,ShowEyelashes);if(next!=nullptr){delete background_;background_=next;frameKey_=key;}}
            if(current&&mesh_->Ready&&background_!=nullptr&&background_->Size==ClientSize)e->Graphics->DrawImageUnscaled(background_,0,0);else e->Graphics->Clear(UI::OdysseyThemeManager::Palette->Viewport);
            auto color=UI::OdysseyThemeManager::Palette->ViewportText;
            if(ShowOverlays||!mesh_->Ready||!current)TextRenderer::DrawText(e->Graphics,current?mesh_->Status:"Loading local MetaHuman DNA...",Font,Rectangle(4,3,Math::Max(1,Width-8),!mesh_->Ready?Height-8:38),color,TextFormatFlags::WordBreak|TextFormatFlags::EndEllipsis);
            return;
        }
        renderStatus_->Visible=false;
        bool returned=feedback_!=nullptr&&(DateTime::UtcNow-feedback_->Received).TotalSeconds<.25;
        auto c=controls_;if(c==nullptr)c=gcnew Dictionary<String^,double>();
        String^ key=String::Join("|",gcnew array<Object^>{Width,Height,UI::OdysseyThemeManager::Revision,Font,camera_->Yaw,camera_->Pitch,camera_->PanX,camera_->PanY,camera_->FieldOfView,camera_->Zoom,ShowTopology,ShowBoneMap,ShowOverlays,returned,session_->LayerPreview!=nullptr});
        if(background_==nullptr||key!=frameKey_||!Object::ReferenceEquals(c,renderedControls_))
        {
            auto next=gcnew Bitmap(Width,Height,Imaging::PixelFormat::Format32bppPArgb);auto graphics=Graphics::FromImage(next);
            try{DrawScene(graphics,c,returned);delete background_;background_=next;next=nullptr;frameKey_=key;renderedControls_=c;}
            finally{delete graphics;delete next;}
        }
        e->Graphics->DrawImageUnscaled(background_,0,0);
    }
    void FacialPreviewControl::DrawScene(Graphics^ g,Dictionary<String^,double>^ c,bool returned)
    {
        auto pose=MetaHumanSchematicPose::Sample(c);auto neutral=MetaHumanSchematicPose::Sample(gcnew Dictionary<String^,double>());
        g->Clear(UI::OdysseyThemeManager::Palette->Viewport);g->SmoothingMode=Drawing2D::SmoothingMode::AntiAlias;
        auto wire=gcnew Pen(UI::OdysseyThemeManager::Palette->Wireframe,1);auto feature=gcnew Pen(UI::OdysseyThemeManager::Palette->Geometry,2);
        auto rear=gcnew Pen(UI::OdysseyThemeManager::Palette->ViewportGrid,1);
        try
        {
            if(ShowTopology)
            {
                // Full sphere topology with depth, animated jaw and local eye/brow/cheek deformations.
                auto vertices=gcnew array<SchematicPoint>(25*49);
                for(int row=0;row<=24;++row)for(int col=0;col<=48;++col)
                {
                    double lat=(row/24.0-.5)*Math::PI,lon=col/48.0*Math::PI*2;
                    double y=.45*Math::Sin(lat),radius=.35*Math::Cos(lat)*(1-.12*Math::Max(0.0,Math::Sin(lat)));
                    SchematicPoint p(radius*Math::Sin(lon),y,.30*Math::Cos(lat)*Math::Cos(lon));
                    if(p.Z>0)
                    {
                        double dy=0,total=0;
                        for each(auto bone in pose)
                        {
                            if(!bone.Key->Contains("Forehead")&&!bone.Key->Contains("Eyelid"))continue;
                            auto n=neutral[bone.Key];double dx=p.X-n.X,yy=p.Y-n.Y,w=Math::Exp(-(dx*dx+yy*yy)/.006);
                            dy+=(bone.Value.Y-n.Y)*w;total+=w;
                        }
                        p.Y+=dy/Math::Max(1.0,total);
                        p.Y+=SchematicGeometry::Value(c,"CTRL_expressions_jawOpen")*.09*Math::Max(0.0,(y-.10)/.35);
                        String^ side=p.X>=0?"L":"R";
                        p.Y-=.025*SchematicGeometry::Value(c,"CTRL_expressions_eyeCheekRaise"+side)*Math::Exp(-(p.Y*p.Y+(Math::Abs(p.X)-.23)*(Math::Abs(p.X)-.23))/.012);
                    }
                    vertices[row*49+col]=p;
                    auto pen=p.Z<0?rear:wire;
                    if(col>0)Wire(g,pen,vertices[row*49+col-1],p,c,1);
                    if(row>0)Wire(g,pen,vertices[(row-1)*49+col],p,c,1);
                }
                // Neck joins the fixed shoulder base to the animated head; translation is blended along its length.
                for(int ring=0;ring<5;++ring)for(int col=0;col<24;++col)
                {
                    double t=ring/4.0,a=col*Math::PI/12,b=(col+1)*Math::PI/12;
                    SchematicPoint p(.13*Math::Cos(a),.65-t*.27,.13*Math::Sin(a)),q(.13*Math::Cos(b),.65-t*.27,.13*Math::Sin(b));
                    auto pa=Project(p,c,t),pb=Project(q,c,t);g->DrawLine(wire,pa,pb);
                    if(ring>0){auto previous=Project(SchematicPoint(p.X,p.Y+.27/4,p.Z),c,(ring-1)/4.0);g->DrawLine(wire,previous,pa);}
                }
            }
            screenBones_->Clear();for each(auto bone in pose)screenBones_[bone.Key]=Project(SchematicGeometry::Face(bone.Value),c,1);
            auto normal=SchematicCamera::Rotate(SchematicGeometry::Transform(SchematicPoint(0,0,1),c,1),camera_->Yaw,camera_->Pitch,0);
            auto centre=SchematicCamera::Rotate(SchematicGeometry::Transform(SchematicPoint(0,0,0),c,1),camera_->Yaw,camera_->Pitch,0);
            if(normal.Z-centre.Z>0)
            {
                for each(String^ side in gcnew array<String^>{"L","R"})
                {
                    String^ p="FACIAL_"+side+"_";
                    g->DrawBezier(feature,screenBones_[p+"EyeCornerInner"],screenBones_[p+"EyelidUpperA"],screenBones_[p+"EyelidUpperB"],screenBones_[p+"EyeCornerOuter"]);
                    g->DrawBezier(feature,screenBones_[p+"EyeCornerOuter"],screenBones_[p+"EyelidLowerB"],screenBones_[p+"EyelidLowerA"],screenBones_[p+"EyeCornerInner"]);
                    g->DrawCurve(feature,gcnew array<PointF>{screenBones_[p+"ForeheadIn"],screenBones_[p+"ForeheadMid"],screenBones_[p+"ForeheadOut"]});
                    auto pupil=pose[p+"Pupil"];
                    for(int i=0;i<24;++i){double a=i*Math::PI/12,b=(i+1)*Math::PI/12;Wire(g,feature,SchematicGeometry::Face(PointF(pupil.X+static_cast<float>(.023*Math::Cos(a)),pupil.Y+static_cast<float>(.023*Math::Sin(a)))),SchematicGeometry::Face(PointF(pupil.X+static_cast<float>(.023*Math::Cos(b)),pupil.Y+static_cast<float>(.023*Math::Sin(b)))),c,1);}
                }
                Wire(g,feature,SchematicPoint(0,-.08,.32),SchematicPoint(0,.06,.40),c,1);
                Wire(g,feature,SchematicPoint(0,.06,.40),SchematicPoint(-.035,.065,.31),c,1);Wire(g,feature,SchematicPoint(0,.06,.40),SchematicPoint(.035,.065,.31),c,1);
                for(int half=0;half<2;++half)
                {
                    auto lip=MouthWireTopology::Lip(c,half==0);auto pen=gcnew Pen(half==0?Color::HotPink:Color::MediumOrchid,1);
                    try{for(int row=0;row<(ShowTopology?4:1);++row)for(int i=0;i<25;++i){auto a=SchematicGeometry::Face(lip[row*25+i]);if(i<24)Wire(g,pen,a,SchematicGeometry::Face(lip[row*25+i+1]),c,1);if(ShowTopology&&row<3)Wire(g,pen,a,SchematicGeometry::Face(lip[(row+1)*25+i]),c,1);}}
                    finally{delete pen;}
                }
                double teethDown=SchematicGeometry::Value(c,"CTRL_expressions_teethDownU")*.04;
                if(SchematicGeometry::Value(c,"CTRL_expressions_jawOpen")>.12||teethDown>0)
                {
                    auto upper=MouthWireTopology::Lip(c,true),lower=MouthWireTopology::Lip(c,false);
                    auto outline=gcnew array<PointF>(50);for(int i=0;i<25;++i){outline[i]=Project(SchematicGeometry::Face(upper[i]),c,1);outline[25+i]=Project(SchematicGeometry::Face(lower[24-i]),c,1);}
                    auto aperture=gcnew Drawing2D::GraphicsPath();auto state=g->Save();auto teeth=gcnew Pen(UI::OdysseyThemeManager::Palette->MeshTeeth,1);auto tongue=gcnew Pen(UI::OdysseyThemeManager::Palette->MeshTongue,1);
                    try{aperture->AddPolygon(outline);g->SetClip(aperture,Drawing2D::CombineMode::Intersect);
                        for(int i=0;i<8;++i){double x=-.12+i*.03;Wire(g,teeth,SchematicPoint(x,.15+teethDown,.285),SchematicPoint(x,.185+teethDown,.285),c,1);Wire(g,teeth,SchematicPoint(x,.185+teethDown,.285),SchematicPoint(x+.03,.185+teethDown,.285),c,1);}
                        double up=(SchematicGeometry::Value(c,"CTRL_expressions_tongueUp")-SchematicGeometry::Value(c,"CTRL_expressions_tongueDown"))*.055;
                        double tip=SchematicGeometry::Value(c,"CTRL_expressions_tongueTipUp")*.045;
                        double reach=SchematicGeometry::Value(c,"CTRL_expressions_tongueOut");
                        double width=.06-.035*SchematicGeometry::Value(c,"CTRL_expressions_tongueNarrow");
                        for(int r=0;r<3;++r){
                            double y=.23-up+r*.012*(1-.5*SchematicGeometry::Value(c,"CTRL_expressions_tongueThin"));
                            auto centre=SchematicPoint(0,y-.01-tip-Math::Min(.05,.11*reach),.28+.065*reach);
                            Wire(g,tongue,SchematicPoint(-width,y,.28),centre,c,1);
                            Wire(g,tongue,centre,SchematicPoint(width,y,.28),c,1);
                        }
                    }finally{g->Restore(state);delete aperture;delete teeth;delete tongue;}
                }
                if(ShowBoneMap)for each(auto bone in screenBones_)g->FillEllipse(UI::OdysseyDrawing::Brush(UI::OdysseyThemeManager::Palette->Geometry),bone.Value.X-2,bone.Value.Y-2,4.0f,4.0f);
            }
            else screenBones_->Clear();
            auto brush=UI::OdysseyDrawing::Brush(UI::OdysseyThemeManager::Palette->ViewportText);
            TextRenderer::DrawText(g,"3D schematic • no DNA mesh",Font,Rectangle(4,3,Math::Max(1,Width-8),20),UI::OdysseyThemeManager::Palette->ViewportText,TextFormatFlags::EndEllipsis|TextFormatFlags::SingleLine);
            if(ShowOverlays){g->DrawString(returned?"Live Unreal return":session_->LayerPreview!=nullptr?"Auditioning expression layers":"Playing authored curves",Font,brush,4.0f,static_cast<float>(Height-39));TextRenderer::DrawText(g,"MMB pan · Ctrl+drag orbit",Font,Rectangle(4,Height-21,Math::Max(1,Width-8),20),UI::OdysseyThemeManager::Palette->ViewportText,TextFormatFlags::EndEllipsis|TextFormatFlags::SingleLine);}
        }
        finally{delete wire;delete feature;delete rear;}
    }
}}
