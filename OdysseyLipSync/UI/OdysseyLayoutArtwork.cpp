#include "OdysseyLayoutArtwork.h"
#include "OdysseyUI.h"
using namespace System::Runtime::InteropServices;
using namespace System::Runtime::CompilerServices;
namespace OdysseyLipSync { namespace UI {
static void LayoutPart(Graphics^ g,Image^ image,Rectangle source,Rectangle target)
{
    if(target.Width>0&&target.Height>0)g->DrawImage(image,target,source,GraphicsUnit::Pixel);
}
// Fixed corners keep the supplied outlines crisp at real control sizes.
static void LayoutNine(Graphics^ g,Image^ image,Rectangle source,Rectangle target,int corner,int edge,bool frameOnly)
{
    edge=Math::Min(edge,Math::Min(target.Width/2,target.Height/2));
    for(int row=0;row<3;++row)for(int col=0;col<3;++col)
    {
        if(frameOnly&&row==1&&col==1)continue;
        int sx=col==0?source.Left:col==1?source.Left+corner:source.Right-corner;
        int sy=row==0?source.Top:row==1?source.Top+corner:source.Bottom-corner;
        int sw=col==1?source.Width-2*corner:corner,sh=row==1?source.Height-2*corner:corner;
        // The group-box sample has a fixed caption gap. Rebuild its top edge;
        // the actual caption and mnemonic determine the live gap below.
        if(source.Y==37&&row==0&&col==1){sx=130;sw=80;}
        int dx=col==0?target.Left:col==1?target.Left+edge:target.Right-edge;
        int dy=row==0?target.Top:row==1?target.Top+edge:target.Bottom-edge;
        LayoutPart(g,image,Rectangle(sx,sy,sw,sh),Rectangle(dx,dy,col==1?target.Width-2*edge:edge,row==1?target.Height-2*edge:edge));
    }
}
void OdysseyLayoutArtwork::Frame(Graphics^ g,Rectangle bounds,String^ kind,String^ state)
{
    if(bounds.Width<2||bounds.Height<2)return;
    auto image=OdysseyIconRegistry::GetLayoutComponent(kind=="GroupBox"?"GroupBoxes":"Panels",kind+"_"+state);
    g->FillRectangle(OdysseyDrawing::Brush(Color::FromArgb(252,252,252)),bounds);
    LayoutNine(g,image,kind=="GroupBox"?Rectangle(14,37,228,194):Rectangle(14,25,228,206),bounds,10,4,true);
}
void OdysseyLayoutArtwork::Splitter(Graphics^ g,Rectangle bounds,bool vertical,String^ state)
{
    if(bounds.Width<=0||bounds.Height<=0)return;
    auto image=OdysseyIconRegistry::GetLayoutComponent("Splitters","Splitter"+(vertical?"Vertical":"Horizontal")+"_"+state);
    int length=vertical?bounds.Height:bounds.Width;
    // Five slices preserve both end caps and the centered grip without repeating it.
    int cap=Math::Min(3,length/2),grip=Math::Min(36,Math::Max(0,length-2*cap));
    int stretch=(length-2*cap-grip)/2;
    array<int>^ src=gcnew array<int>{16,22,102,154,234,240};
    array<int>^ dst=gcnew array<int>{0,cap,cap+stretch,cap+stretch+grip,length-cap,length};
    for(int i=0;i<5;++i)
    {
        Rectangle source=vertical?Rectangle(118,src[i],20,src[i+1]-src[i]):Rectangle(src[i],118,src[i+1]-src[i],20);
        Rectangle target=vertical?Rectangle(bounds.X,bounds.Y+dst[i],bounds.Width,dst[i+1]-dst[i]):Rectangle(bounds.X+dst[i],bounds.Y,dst[i+1]-dst[i],bounds.Height);
        LayoutPart(g,image,source,target);
    }
}
void OdysseyLayoutArtwork::Separator(Graphics^ g,Rectangle bounds,bool vertical,bool enabled)
{
    auto image=OdysseyIconRegistry::GetLayoutComponent("Separators","Separator"+(vertical?"Vertical":"Horizontal")+(enabled?"_Enabled":"_Disabled"));
    Rectangle target=vertical?Rectangle(bounds.X+bounds.Width/2-1,bounds.Y,2,bounds.Height):Rectangle(bounds.X,bounds.Y+bounds.Height/2-1,bounds.Width,2);
    LayoutPart(g,image,vertical?Rectangle(126,16,4,224):Rectangle(16,126,224,4),target);
}
void OdysseyLayoutArtwork::Progress(Graphics^ g,Rectangle bounds,bool vertical,bool enabled,int minimum,int maximum,int value,bool marquee,double phase,bool reverse)
{
    if(bounds.Width<3||bounds.Height<3)return;
    String^ direction=vertical?"Vertical":"Horizontal",^state=enabled?"_Enabled":"_Disabled";
    auto track=OdysseyIconRegistry::GetLayoutComponent("ProgressTracks","ProgressTrack"+direction+state);
    g->FillRectangle(OdysseyDrawing::Brush(Color::FromArgb(252,252,252)),bounds);
    LayoutNine(g,track,vertical?Rectangle(114,16,28,224):Rectangle(16,114,224,28),bounds,6,3,false);
    Rectangle inner=Rectangle::Inflate(bounds,-4,-4);
    if(inner.Width<=0||inner.Height<=0)return;
    int length=vertical?inner.Height:inner.Width;
    double fraction=maximum<=minimum?0:Math::Max(0.0,Math::Min(1.0,(static_cast<double>(value)-minimum)/(static_cast<double>(maximum)-minimum)));
    int fill=marquee?Math::Max(1,static_cast<int>(length*.30)):static_cast<int>(Math::Round(length*fraction));
    if(fill<=0)return;
    phase=Math::Max(0.0,Math::Min(1.0,phase));
    int offset=marquee?static_cast<int>((length-fill)*phase):0;
    if(vertical!=reverse)offset=length-fill-offset;
    Rectangle target=vertical?Rectangle(inner.X,inner.Y+offset,inner.Width,fill):Rectangle(inner.X+offset,inner.Y,fill,inner.Height);
    auto image=OdysseyIconRegistry::GetLayoutComponent(marquee?"ProgressIndicators":"ProgressFills",(marquee?"ProgressIndicator":"ProgressFill")+direction+state);
    Rectangle source=marquee?(vertical?Rectangle(119,96,18,64):Rectangle(96,119,64,18)):(vertical?Rectangle(119,20,18,216):Rectangle(20,119,216,18));
    LayoutNine(g,image,source,target,3,Math::Min(2,fill/2),false);
}

ref class LayoutBinding sealed : NativeWindow
{
public:
    static ConditionalWeakTable<Control^,LayoutBinding^>^ Bindings=gcnew ConditionalWeakTable<Control^,LayoutBinding^>();
    LayoutBinding(Control^ control)
    {
        control_=control;progress_=dynamic_cast<ProgressBar^>(control);OdysseyLayoutArtwork::ApplyColors(control);
        control->Disposed+=gcnew EventHandler(this,&LayoutBinding::Disposed);
        control->EnabledChanged+=gcnew EventHandler(this,&LayoutBinding::Changed);
        control->VisibleChanged+=gcnew EventHandler(this,&LayoutBinding::Changed);
        control->SizeChanged+=gcnew EventHandler(this,&LayoutBinding::Changed);
        control->Enter+=gcnew EventHandler(this,&LayoutBinding::Changed);
        control->Leave+=gcnew EventHandler(this,&LayoutBinding::Changed);
        control->MouseEnter+=gcnew EventHandler(this,&LayoutBinding::Changed);
        control->MouseLeave+=gcnew EventHandler(this,&LayoutBinding::Changed);
        if(progress_!=nullptr)
        {
            timer_=gcnew Timer();timer_->Interval=40;timer_->Tick+=gcnew EventHandler(this,&LayoutBinding::Tick);
            control->HandleCreated+=gcnew EventHandler(this,&LayoutBinding::Created);
            control->HandleDestroyed+=gcnew EventHandler(this,&LayoutBinding::Destroyed);
            if(control->IsHandleCreated)Created(control,EventArgs::Empty);
        }
        else
        {
            control->Paint+=gcnew PaintEventHandler(this,&LayoutBinding::Paint);
            control->TextChanged+=gcnew EventHandler(this,&LayoutBinding::Changed);
            control->MouseMove+=gcnew MouseEventHandler(this,&LayoutBinding::Moved);
            control->MouseDown+=gcnew MouseEventHandler(this,&LayoutBinding::Down);
            control->MouseUp+=gcnew MouseEventHandler(this,&LayoutBinding::Up);
            control->MouseCaptureChanged+=gcnew EventHandler(this,&LayoutBinding::CaptureChanged);
            if(dynamic_cast<GroupBox^>(control)!=nullptr||dynamic_cast<Panel^>(control)!=nullptr)WatchChildren(control,true);
        }
    }
protected:
    virtual void WndProc(Message% m) override
    {
        int message=m.Msg;
        NativeWindow::WndProc(m);
        if(control_==nullptr)return;
        if(message==0xF||message==0x318||message==0x317)PaintProgress(message==0xF?IntPtr::Zero:m.WParam);
        else if(message==0xA||message==0x5||(message>=0x400&&message<=0x420))control_->Invalidate();
    }
private:
    Control^ control_;ProgressBar^ progress_;Timer^ timer_;bool painting_,hot_,dragging_;double phase_;
    [DllImport("user32.dll")] static IntPtr GetDC(IntPtr window);
    [DllImport("user32.dll")] static int ReleaseDC(IntPtr window,IntPtr dc);
    [DllImport("user32.dll")] static bool IsWindowVisible(IntPtr window);
    [DllImport("user32.dll",EntryPoint="GetWindowLongW")] static int GetWindowLong(IntPtr window,int index);
    // A pointer leaving a child must also refresh its enclosing frame. Track
    // additions/removals so dynamically rebuilt panels do not retain old controls.
    void WatchChildren(Control^ node,bool attach)
    {
        if(attach)
        {
            node->ControlAdded+=gcnew ControlEventHandler(this,&LayoutBinding::ChildAdded);
            node->ControlRemoved+=gcnew ControlEventHandler(this,&LayoutBinding::ChildRemoved);
            if(node!=control_){node->MouseEnter+=gcnew EventHandler(this,&LayoutBinding::Changed);node->MouseLeave+=gcnew EventHandler(this,&LayoutBinding::Changed);}
        }
        else
        {
            node->ControlAdded-=gcnew ControlEventHandler(this,&LayoutBinding::ChildAdded);
            node->ControlRemoved-=gcnew ControlEventHandler(this,&LayoutBinding::ChildRemoved);
            if(node!=control_){node->MouseEnter-=gcnew EventHandler(this,&LayoutBinding::Changed);node->MouseLeave-=gcnew EventHandler(this,&LayoutBinding::Changed);}
        }
        for each(Control^ child in node->Controls)WatchChildren(child,attach);
    }
    void ChildAdded(Object^,ControlEventArgs^ e){WatchChildren(e->Control,true);}
    void ChildRemoved(Object^,ControlEventArgs^ e){WatchChildren(e->Control,false);}
    void UpdateTimer()
    {
        if(timer_!=nullptr)timer_->Enabled=control_!=nullptr&&control_->IsHandleCreated&&control_->Visible&&control_->Enabled&&progress_->Style==ProgressBarStyle::Marquee&&progress_->MarqueeAnimationSpeed>0;
    }
    void Created(Object^,EventArgs^){if(Handle!=IntPtr::Zero)ReleaseHandle();AssignHandle(control_->Handle);UpdateTimer();}
    void Destroyed(Object^,EventArgs^){timer_->Stop();ReleaseHandle();}
    void Changed(Object^,EventArgs^){if(control_!=nullptr&&!control_->IsDisposed){UpdateTimer();control_->Invalidate();}}
    void Tick(Object^,EventArgs^)
    {
        UpdateTimer();if(!timer_->Enabled)return;
        phase_+=timer_->Interval/static_cast<double>(Math::Max(400.0,static_cast<double>(progress_->MarqueeAnimationSpeed)*20));
        if(phase_>=2)phase_-=2;control_->Invalidate();
    }
    Rectangle SplitBounds()
    {
        auto split=dynamic_cast<SplitContainer^>(control_);
        return split==nullptr?control_->ClientRectangle:split->SplitterRectangle;
    }
    void Moved(Object^,MouseEventArgs^ e)
    {
        bool hot=SplitBounds().Contains(e->Location);if(hot!=hot_){hot_=hot;control_->Invalidate();}
    }
    void Down(Object^,MouseEventArgs^ e)
    {
        auto split=dynamic_cast<SplitContainer^>(control_);
        if(e->Button==MouseButtons::Left&&SplitBounds().Contains(e->Location)&&(split==nullptr||!split->IsSplitterFixed)){dragging_=true;control_->Invalidate();}
    }
    void Up(Object^,MouseEventArgs^){dragging_=false;control_->Invalidate();}
    void CaptureChanged(Object^,EventArgs^){if(!control_->Capture){dragging_=false;control_->Invalidate();}}
    void Paint(Object^,PaintEventArgs^ e)
    {
        auto split=dynamic_cast<SplitContainer^>(control_);auto legacy=dynamic_cast<System::Windows::Forms::Splitter^>(control_);
        bool hot=control_->ClientRectangle.Contains(control_->PointToClient(Control::MousePosition));
        String^ state=!control_->Enabled?"Disabled":control_->ContainsFocus?"Focused":hot?"Hovered":"Enabled";
        if(split!=nullptr||legacy!=nullptr)
        {
            if(split!=nullptr&&(split->Panel1Collapsed||split->Panel2Collapsed))return;
            bool vertical=split!=nullptr?split->Orientation==Orientation::Vertical:legacy->Dock==DockStyle::Left||legacy->Dock==DockStyle::Right;
            state=!control_->Enabled||(split!=nullptr&&split->IsSplitterFixed)?"Disabled":dragging_?"Dragging":control_->Focused?"Focused":hot_&&hot?"Hovered":"Enabled";
            OdysseyLayoutArtwork::Splitter(e->Graphics,SplitBounds(),vertical,state);return;
        }
        auto group=dynamic_cast<GroupBox^>(control_);
        auto bounds=control_->ClientRectangle;
        if(group!=nullptr)
        {
            e->Graphics->Clear(group->BackColor);
            int titleHeight=group->Font->Height;
            bounds.Y+=titleHeight/2;bounds.Height-=titleHeight/2;
            auto saved=e->Graphics->Save();
            int width=Math::Min(Math::Max(0,group->Width-20),TextRenderer::MeasureText(group->Text,group->Font).Width);
            Rectangle caption(group->RightToLeft==RightToLeft::Yes?group->Width-width-10:10,0,width,titleHeight+2);
            if(group->Text->Length>0)e->Graphics->ExcludeClip(Rectangle::Inflate(caption,3,0));
            OdysseyLayoutArtwork::Frame(e->Graphics,bounds,"GroupBox",state);e->Graphics->Restore(saved);
            TextRenderer::DrawText(e->Graphics,group->Text,group->Font,caption,group->Enabled?group->ForeColor:SystemColors::GrayText,TextFormatFlags::EndEllipsis|(group->RightToLeft==RightToLeft::Yes?TextFormatFlags::Right|TextFormatFlags::RightToLeft:TextFormatFlags::Left));
        }
        else OdysseyLayoutArtwork::Frame(e->Graphics,bounds,"Panel",state);
    }
    void PaintProgress(IntPtr target)
    {
        UpdateTimer();
        if(painting_||control_==nullptr||!control_->IsHandleCreated||(target==IntPtr::Zero&&(!control_->Visible||!IsWindowVisible(control_->Handle))))return;
        painting_=true;IntPtr dc=target;Graphics^ g=nullptr;
        try
        {
            if(dc==IntPtr::Zero)dc=GetDC(control_->Handle);if(dc==IntPtr::Zero)return;
            g=Graphics::FromHdc(dc);g->Clear(control_->Parent==nullptr?control_->BackColor:control_->Parent->BackColor);
            OdysseyLayoutArtwork::Progress(g,control_->ClientRectangle,(GetWindowLong(control_->Handle,-16)&4)!=0,control_->Enabled,progress_->Minimum,progress_->Maximum,progress_->Value,progress_->Style==ProgressBarStyle::Marquee,phase_<=1?phase_:2-phase_,progress_->RightToLeft==RightToLeft::Yes&&progress_->RightToLeftLayout);
        }
        finally{delete g;if(target==IntPtr::Zero&&dc!=IntPtr::Zero)ReleaseDC(control_->Handle,dc);painting_=false;}
    }
    void Disposed(Object^ sender,EventArgs^)
    {
        auto control=safe_cast<Control^>(sender);
        if(dynamic_cast<GroupBox^>(control)!=nullptr||dynamic_cast<Panel^>(control)!=nullptr)WatchChildren(control,false);
        control->Disposed-=gcnew EventHandler(this,&LayoutBinding::Disposed);
        control->EnabledChanged-=gcnew EventHandler(this,&LayoutBinding::Changed);
        control->VisibleChanged-=gcnew EventHandler(this,&LayoutBinding::Changed);
        control->SizeChanged-=gcnew EventHandler(this,&LayoutBinding::Changed);
        control->Enter-=gcnew EventHandler(this,&LayoutBinding::Changed);
        control->Leave-=gcnew EventHandler(this,&LayoutBinding::Changed);
        control->MouseEnter-=gcnew EventHandler(this,&LayoutBinding::Changed);
        control->MouseLeave-=gcnew EventHandler(this,&LayoutBinding::Changed);
        control->HandleCreated-=gcnew EventHandler(this,&LayoutBinding::Created);
        control->HandleDestroyed-=gcnew EventHandler(this,&LayoutBinding::Destroyed);
        control->Paint-=gcnew PaintEventHandler(this,&LayoutBinding::Paint);
        control->TextChanged-=gcnew EventHandler(this,&LayoutBinding::Changed);
        control->MouseMove-=gcnew MouseEventHandler(this,&LayoutBinding::Moved);
        control->MouseDown-=gcnew MouseEventHandler(this,&LayoutBinding::Down);
        control->MouseUp-=gcnew MouseEventHandler(this,&LayoutBinding::Up);
        control->MouseCaptureChanged-=gcnew EventHandler(this,&LayoutBinding::CaptureChanged);
        if(timer_!=nullptr){timer_->Stop();delete timer_;timer_=nullptr;}
        ReleaseHandle();Bindings->Remove(safe_cast<Control^>(sender));progress_=nullptr;control_=nullptr;
    }
};
void OdysseyLayoutArtwork::ApplyColors(Control^ control)
{
    if(dynamic_cast<GroupBox^>(control)==nullptr&&!(dynamic_cast<Panel^>(control)!=nullptr&&dynamic_cast<String^>(control->Tag)=="artwork-panel"))return;
    Color background=Color::FromArgb(252,252,252),foreground=Color::FromArgb(13,48,78);
    if(control->BackColor!=background)control->BackColor=background;
    if(control->ForeColor!=foreground)control->ForeColor=foreground;
    for each(Control^ child in control->Controls)
        if(dynamic_cast<Label^>(child)!=nullptr){if(child->BackColor!=background)child->BackColor=background;if(child->ForeColor!=foreground)child->ForeColor=foreground;}
}
void OdysseyLayoutArtwork::Attach(Control^ control)
{
    if(control==nullptr||control->IsDisposed)return;
    bool supported=dynamic_cast<ProgressBar^>(control)!=nullptr||dynamic_cast<SplitContainer^>(control)!=nullptr||dynamic_cast<System::Windows::Forms::Splitter^>(control)!=nullptr||dynamic_cast<GroupBox^>(control)!=nullptr||
        (dynamic_cast<Panel^>(control)!=nullptr&&dynamic_cast<String^>(control->Tag)=="artwork-panel");
    if(!supported)return;
    LayoutBinding^ binding;if(!LayoutBinding::Bindings->TryGetValue(control,binding))LayoutBinding::Bindings->Add(control,gcnew LayoutBinding(control));
}
}}
