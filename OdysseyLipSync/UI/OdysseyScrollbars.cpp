#include "OdysseyScrollbars.h"
#include "OdysseyUI.h"
#include "OdysseyFields.h"
#include "OdysseyStandard.h"
#include "OdysseyNavigation.h"
#include "OdysseyLayoutArtwork.h"
#include "OdysseyChromeArtwork.h"
using namespace System::Runtime::InteropServices;
using namespace System::Runtime::CompilerServices;
namespace OdysseyLipSync { namespace UI {
static void ScrollPart(Graphics^ g,Image^ image,RectangleF source,RectangleF target)
{
    if(target.Width>0&&target.Height>0)g->DrawImage(image,target,source,GraphicsUnit::Pixel);
}
static RectangleF AxisRect(bool vertical,float start,float cross,float length,float thickness)
{
    return vertical?RectangleF(cross,start,thickness,length):RectangleF(start,cross,length,thickness);
}
// Stretch only blank regions; retain rounded ends, border width and central grip.
static void ScrollStrip(Graphics^ g,Image^ image,Rectangle source,Rectangle target,bool vertical,bool grip)
{
    float start=(float)(vertical?target.Top:target.Left),cross=(float)(vertical?target.Left:target.Top);
    float length=(float)(vertical?target.Height:target.Width),thickness=(float)(vertical?target.Width:target.Height);
    float srcStart=(float)(vertical?source.Top:source.Left),srcCross=(float)(vertical?source.Left:source.Top);
    float srcLength=(float)(vertical?source.Height:source.Width),srcThickness=(float)(vertical?source.Width:source.Height);
    if(length<=0||thickness<=0)return;
    float cap=grip?6.f:10.f,center=grip?20.f:0.f;
    float scale=Math::Min(thickness/srcThickness,length/(cap*2+center));
    float edge=cap*scale,middle=center*scale,stretch=(length-2*edge-middle)/2;
    ScrollPart(g,image,AxisRect(vertical,srcStart,srcCross,cap,srcThickness),AxisRect(vertical,start,cross,edge,thickness));
    ScrollPart(g,image,AxisRect(vertical,srcStart+cap,srcCross,(srcLength-center)/2-cap,srcThickness),AxisRect(vertical,start+edge,cross,stretch,thickness));
    if(grip)ScrollPart(g,image,AxisRect(vertical,srcStart+(srcLength-center)/2,srcCross,center,srcThickness),AxisRect(vertical,start+(length-middle)/2,cross,middle,thickness));
    ScrollPart(g,image,AxisRect(vertical,srcStart+(srcLength+center)/2,srcCross,(srcLength-center)/2-cap,srcThickness),AxisRect(vertical,start+(length+middle)/2,cross,stretch,thickness));
    ScrollPart(g,image,AxisRect(vertical,srcStart+srcLength-cap,srcCross,cap,srcThickness),AxisRect(vertical,start+length-edge,cross,edge,thickness));
}
void OdysseyScrollbarArtwork::Draw(Graphics^ g,Rectangle bounds,bool vertical,int arrowLength,
    int thumbStart,int thumbLength,bool enabled,bool dragging,bool firstEnabled,bool lastEnabled)
{
    if(bounds.Width<=0||bounds.Height<=0)return;
    auto saved=g->Save();
    try
    {
        g->SetClip(bounds,Drawing2D::CombineMode::Intersect);
        g->FillRectangle(OdysseyDrawing::Brush(Color::FromArgb(252,252,252)),bounds);
        g->InterpolationMode=Drawing2D::InterpolationMode::HighQualityBicubic;
        g->PixelOffsetMode=Drawing2D::PixelOffsetMode::HighQuality;
        String^ axis=vertical?"Vertical":"Horizontal";
        String^ state=enabled?"_Enabled":"_Disabled";
        int length=vertical?bounds.Height:bounds.Width,thickness=vertical?bounds.Width:bounds.Height;
        int arrow=Math::Max(0,Math::Min(arrowLength,length/2));
        auto track=vertical?Rectangle(bounds.X,bounds.Y+arrow,thickness,length-2*arrow):Rectangle(bounds.X+arrow,bounds.Y,length-2*arrow,thickness);
        ScrollStrip(g,OdysseyIconRegistry::GetScrollbarComponent("Tracks","Track"+axis+state),
            vertical?Rectangle(110,16,36,224):Rectangle(16,110,224,36),track,vertical,false);
        int inset=Math::Max(1,(int)Math::Round(thickness*5.0/36));
        int first=Math::Max(arrow,thumbStart),last=Math::Min(length-arrow,thumbStart+thumbLength);
        if(last>first&&thickness>2*inset)
        {
            auto thumb=vertical?Rectangle(bounds.X+inset,bounds.Y+first,thickness-2*inset,last-first):Rectangle(bounds.X+first,bounds.Y+inset,last-first,thickness-2*inset);
            ScrollStrip(g,OdysseyIconRegistry::GetScrollbarComponent("Thumbs","Thumb"+axis+(!enabled?"_Disabled":dragging?"_Dragging":"_Enabled")),
                vertical?Rectangle(115,74,26,108):Rectangle(74,115,108,26),thumb,vertical,true);
        }
        auto before=vertical?Rectangle(bounds.X,bounds.Y,thickness,arrow):Rectangle(bounds.X,bounds.Y,arrow,thickness);
        auto after=vertical?Rectangle(bounds.X,bounds.Bottom-arrow,thickness,arrow):Rectangle(bounds.Right-arrow,bounds.Y,arrow,thickness);
        String^ firstArrow=vertical?"ArrowUp":"ArrowLeft";String^ lastArrow=vertical?"ArrowDown":"ArrowRight";
        ScrollPart(g,OdysseyIconRegistry::GetScrollbarComponent("Arrows",firstArrow+(enabled&&firstEnabled?"_Enabled":"_Disabled")),RectangleF(17,17,222,222),before);
        ScrollPart(g,OdysseyIconRegistry::GetScrollbarComponent("Arrows",lastArrow+(enabled&&lastEnabled?"_Enabled":"_Disabled")),RectangleF(17,17,222,222),after);
    }
    finally {g->Restore(saved);}
}
[StructLayout(LayoutKind::Sequential)]
value struct ScrollRect {int Left,Top,Right,Bottom;};
[StructLayout(LayoutKind::Sequential)]
value struct ScrollGeometry
{
    int Size;ScrollRect Bounds;int Arrow,ThumbStart,ThumbEnd,Reserved;
    unsigned int State,First,Before,Thumb,After,Last;
};
ref class ScrollbarWindow sealed : NativeWindow
{
public:
    literal int ClientObject=-4,VerticalObject=-5,HorizontalObject=-6;
    ScrollbarWindow(Control^ control)
    {
        control_=control;dragging_=-1;
        timer_=gcnew Timer();timer_->Interval=16;timer_->Tick+=gcnew EventHandler(this,&ScrollbarWindow::Tick);
        control->HandleCreated+=gcnew EventHandler(this,&ScrollbarWindow::Created);
        control->HandleDestroyed+=gcnew EventHandler(this,&ScrollbarWindow::Destroyed);
        control->Disposed+=gcnew EventHandler(this,&ScrollbarWindow::Disposed);
        if(control->IsHandleCreated)Created(control,EventArgs::Empty);
    }
    static ConditionalWeakTable<Control^,ScrollbarWindow^>^ Windows=gcnew ConditionalWeakTable<Control^,ScrollbarWindow^>();
protected:
    virtual void WndProc(Message% m) override
    {
        int message=m.Msg;
        // Windows owns capture, repeat, range clamping and Scroll/ValueChanged events.
        bool press=(message==0xA1&&(m.WParam.ToInt32()==6||m.WParam.ToInt32()==7))||
            (message==0x201&&dynamic_cast<ScrollBar^>(control_)!=nullptr);
        if(press)
        {
            int id=dynamic_cast<ScrollBar^>(control_)!=nullptr?ClientObject:m.WParam.ToInt32()==7?VerticalObject:HorizontalObject;
            ScrollGeometry info;info.Size=60;
            if(GetScrollBarInfo(Handle,id,info))
            {
                long long coordinates=m.LParam.ToInt64();
                Point point((short)(coordinates&0xffff),(short)((coordinates>>16)&0xffff));
                if(id==ClientObject)point=control_->PointToScreen(point);
                bool vertical=id==VerticalObject||(id==ClientObject&&dynamic_cast<VScrollBar^>(control_)!=nullptr);
                int position=vertical?point.Y-info.Bounds.Top:point.X-info.Bounds.Left;
                if(position>=info.ThumbStart&&position<info.ThumbEnd)dragging_=id;
            }
            timer_->Start();Paint(IntPtr::Zero,false);
            try {NativeWindow::WndProc(m);}
            finally {if(timer_!=nullptr)timer_->Stop();dragging_=-1;Paint(IntPtr::Zero,false);}
            return;
        }
        NativeWindow::WndProc(m);
        if(message==0xA){control_->Invalidate();return;} // Coalesce enable-state painting across the workspace.
        if(message==0x317)Paint(m.WParam,false); // WM_PRINT includes nonclient coordinates.
        else if(message==0x318&&dynamic_cast<ScrollBar^>(control_)!=nullptr)Paint(m.WParam,true);
        else if(message==0xF||message==0x85||message==0x5||message==0x114||message==0x115||
            message==0x20A||message==0x20E||message==0x215||message==0xE9||message==0xE0||message==0xE4||
            message==0xA0||message==0x2A2||(dynamic_cast<ScrollBar^>(control_)!=nullptr&&(message==0x200||message==0x2A3)))
            Paint(IntPtr::Zero,false);
    }
private:
    Control^ control_;Timer^ timer_;bool painting_;int dragging_;
    [DllImport("user32.dll")] static bool IsWindowVisible(IntPtr window);
    [DllImport("user32.dll")] static bool GetScrollBarInfo(IntPtr window,int id,ScrollGeometry% geometry);
    [DllImport("user32.dll")] static bool GetWindowRect(IntPtr window,ScrollRect% bounds);
    [DllImport("user32.dll")] static IntPtr GetWindowDC(IntPtr window);
    [DllImport("user32.dll")] static int ReleaseDC(IntPtr window,IntPtr dc);
    void Created(Object^,EventArgs^){if(Handle!=IntPtr::Zero)ReleaseHandle();AssignHandle(control_->Handle);}
    void Destroyed(Object^,EventArgs^){timer_->Stop();dragging_=-1;ReleaseHandle();}
    void Disposed(Object^ sender,EventArgs^)
    {
        auto control=safe_cast<Control^>(sender);
        control->HandleCreated-=gcnew EventHandler(this,&ScrollbarWindow::Created);
        control->HandleDestroyed-=gcnew EventHandler(this,&ScrollbarWindow::Destroyed);
        control->Disposed-=gcnew EventHandler(this,&ScrollbarWindow::Disposed);
        delete timer_;timer_=nullptr;ReleaseHandle();control_=nullptr;Windows->Remove(control);
    }
    void Tick(Object^,EventArgs^){Paint(IntPtr::Zero,false);}
    void Paint(IntPtr target,bool client)
    {
        if(painting_||control_==nullptr||control_->IsDisposed||Handle==IntPtr::Zero||(target==IntPtr::Zero&&(!control_->Visible||!IsWindowVisible(Handle))))return;
        painting_=true;IntPtr window=Handle,dc=target;
        Graphics^ graphics=nullptr;
        try
        {
            ScrollRect windowBounds;if(!GetWindowRect(window,windowBounds))return;
            auto bar=dynamic_cast<ScrollBar^>(control_);
            for(int axis=0;axis<(bar==nullptr?2:1);++axis)
            {
                int id=bar!=nullptr?ClientObject:axis==0?VerticalObject:HorizontalObject;
                ScrollGeometry info;info.Size=60;
                if(!GetScrollBarInfo(window,id,info)||(info.State&0x18000)!=0)continue;
                if(dc==IntPtr::Zero)dc=GetWindowDC(window);
                if(dc==IntPtr::Zero)return;
                if(graphics==nullptr)graphics=Graphics::FromHdc(dc);
                bool vertical=bar!=nullptr?dynamic_cast<VScrollBar^>(bar)!=nullptr:axis==0;
                Rectangle bounds(info.Bounds.Left-windowBounds.Left,info.Bounds.Top-windowBounds.Top,
                    info.Bounds.Right-info.Bounds.Left,info.Bounds.Bottom-info.Bounds.Top);
                if(client&&bar!=nullptr)bounds=bar->ClientRectangle;
                OdysseyScrollbarArtwork::Draw(graphics,bounds,vertical,info.Arrow,info.ThumbStart,info.ThumbEnd-info.ThumbStart,
                    control_->Enabled&&(info.State&1)==0,dragging_==id,(info.First&1)==0,(info.Last&1)==0);
            }
        }
        finally {delete graphics;if(target==IntPtr::Zero&&dc!=IntPtr::Zero)ReleaseDC(window,dc);painting_=false;}
    }
};
ref class ScrollbarDiscovery sealed : IMessageFilter
{
public:
    virtual bool PreFilterMessage(Message% message)
    {
        if(message.Msg==0xF)
        {
            auto control=Control::FromHandle(message.HWnd);
            if(control!=nullptr){OdysseyScrollbarArtwork::Attach(control);OdysseyFieldArtwork::Attach(control);OdysseyStandardArtwork::Attach(control);OdysseyNavigationArtwork::Attach(control);OdysseyLayoutArtwork::Attach(control);OdysseyChromeArtwork::Attach(control);}
        }
        return false;
    }
};
void OdysseyScrollbarArtwork::Install()
{
    Application::AddMessageFilter(gcnew ScrollbarDiscovery());
}
void OdysseyScrollbarArtwork::Attach(Control^ control)
{
    if(control==nullptr||control->IsDisposed)return;
    bool scrollable=dynamic_cast<ScrollableControl^>(control)!=nullptr||dynamic_cast<TextBoxBase^>(control)!=nullptr||
        dynamic_cast<TreeView^>(control)!=nullptr||dynamic_cast<ListView^>(control)!=nullptr||dynamic_cast<ListBox^>(control)!=nullptr||dynamic_cast<ScrollBar^>(control)!=nullptr;
    if(!scrollable)return;
    ScrollbarWindow^ existing;
    if(!ScrollbarWindow::Windows->TryGetValue(control,existing))ScrollbarWindow::Windows->Add(control,gcnew ScrollbarWindow(control));
}
}}
