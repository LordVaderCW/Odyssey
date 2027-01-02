#include "OdysseyScrollbars.h"
#include "OdysseyUI.h"
#include "OdysseyArtworkRenderer.h"
#include "OdysseyStandard.h"
using namespace System::Runtime::InteropServices;
using namespace System::Runtime::CompilerServices;
namespace OdysseyLipSync { namespace UI {
static void ScrollPart(Graphics^ g,Image^ image,RectangleF source,RectangleF target)
{
    if(target.Width<=0||target.Height<=0)return;
    // Snap shared slice edges together; reuse GPU-resampled components at device pixels.
    auto destination=Rectangle::FromLTRB((int)Math::Round(target.Left),(int)Math::Round(target.Top),(int)Math::Round(target.Right),(int)Math::Round(target.Bottom));
    auto crop=Rectangle::FromLTRB((int)Math::Round(source.Left),(int)Math::Round(source.Top),(int)Math::Round(source.Right),(int)Math::Round(source.Bottom));
    if(destination.Width>0&&destination.Height>0)OdysseyArtworkRenderer::DrawImage(g,image,destination,crop);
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
[StructLayout(LayoutKind::Sequential)]
value struct ScrollInfo {unsigned int Size,Mask;int Minimum,Maximum;unsigned int Page;int Position,TrackPosition;};
[StructLayout(LayoutKind::Sequential)]
value struct ScrollPoint {int X,Y;};
[StructLayout(LayoutKind::Sequential)]
value struct ScrollBitmapInfo
{
    unsigned int Size;int Width,Height;unsigned short Planes,Bits;
    unsigned int Compression,ImageSize;int XPixels,YPixels;unsigned int Colors,Important;
};
ref class ScrollNative abstract sealed
{
public:
    [DllImport("user32.dll")] static bool SystemParametersInfo(unsigned int action,unsigned int parameter,int% value,unsigned int flags);
    [DllImport("user32.dll")] static int GetWindowLong(IntPtr window,int index);
    [DllImport("user32.dll")] static bool GetScrollInfo(IntPtr window,int axis,ScrollInfo% info);
    [DllImport("user32.dll")] static int SetScrollInfo(IntPtr window,int axis,ScrollInfo% info,bool redraw);
    [DllImport("user32.dll")] static IntPtr SendMessage(IntPtr window,int message,IntPtr wParam,IntPtr lParam);
    [DllImport("user32.dll",EntryPoint="SendMessage")] static IntPtr SendPoint(IntPtr window,int message,IntPtr wParam,ScrollPoint% point);
    [DllImport("user32.dll")] static bool GetScrollBarInfo(IntPtr window,int id,ScrollGeometry% geometry);
    [DllImport("user32.dll")] static bool GetWindowRect(IntPtr window,ScrollRect% bounds);
    [DllImport("user32.dll")] static IntPtr GetWindowDC(IntPtr window);
    [DllImport("user32.dll")] static int ReleaseDC(IntPtr window,IntPtr dc);
    [DllImport("user32.dll")] static bool RedrawWindow(IntPtr window,IntPtr rectangle,IntPtr region,unsigned int flags);
    [DllImport("gdi32.dll")] static int SaveDC(IntPtr dc);
    [DllImport("gdi32.dll")] static bool RestoreDC(IntPtr dc,int state);
    [DllImport("gdi32.dll")] static int IntersectClipRect(IntPtr dc,int left,int top,int right,int bottom);
    [DllImport("gdi32.dll")] static int ExcludeClipRect(IntPtr dc,int left,int top,int right,int bottom);
    [DllImport("gdi32.dll")] static bool BitBlt(IntPtr destination,int x,int y,int width,int height,IntPtr source,int sourceX,int sourceY,unsigned int operation);
    [DllImport("gdi32.dll")] static IntPtr CreateCompatibleDC(IntPtr dc);
    [DllImport("gdi32.dll")] static IntPtr CreateDIBSection(IntPtr dc,ScrollBitmapInfo% info,unsigned int usage,IntPtr% bits,IntPtr section,unsigned int offset);
    [DllImport("gdi32.dll")] static IntPtr SelectObject(IntPtr dc,IntPtr item);
    [DllImport("gdi32.dll")] static bool DeleteObject(IntPtr item);
    [DllImport("gdi32.dll")] static bool DeleteDC(IntPtr dc);
};
// GetHdc() on Graphics.FromImage yields a temporary drawing target, not a readable
// copy of that bitmap. Keep an actual DIB selected into a memory DC for the final blit.
ref class NativeNonClientBuffer sealed
{
public:
    static ConditionalWeakTable<Control^,NativeNonClientBuffer^>^ Cache=gcnew ConditionalWeakTable<Control^,NativeNonClientBuffer^>();
    static long long Bytes;
    IntPtr Dc;
    Drawing::Size Size;
    static NativeNonClientBuffer^ Acquire(Control^ control,Drawing::Size size)
    {
        NativeNonClientBuffer^ entry=nullptr;
        if(Cache->TryGetValue(control,entry)&&entry->Size!=size){entry->Retire();entry=nullptr;}
        long long bytes=(long long)size.Width*size.Height*4;
        if(entry==nullptr&&bytes<=8*1024*1024&&Bytes+bytes<=32*1024*1024)
        {entry=gcnew NativeNonClientBuffer(control,size);Cache->Add(control,entry);}
        if(entry==nullptr||entry->leased_)entry=gcnew NativeNonClientBuffer(nullptr,size);
        entry->leased_=true;return entry;
    }
    void Release(){leased_=false;if(retired_||control_==nullptr)delete this;}
    ~NativeNonClientBuffer(){this->!NativeNonClientBuffer();}
    !NativeNonClientBuffer()
    {
        if(Dc!=IntPtr::Zero){ScrollNative::SelectObject(Dc,previous_);ScrollNative::DeleteDC(Dc);Dc=IntPtr::Zero;}
        if(bitmap_!=IntPtr::Zero){ScrollNative::DeleteObject(bitmap_);bitmap_=IntPtr::Zero;System::Threading::Interlocked::Add(Bytes,-bytes_);}
    }
private:
    Control^ control_;IntPtr bitmap_,previous_;bool leased_,retired_;long long bytes_;
    NativeNonClientBuffer(Control^ control,Drawing::Size size)
    {
        Size=size;bytes_=(long long)size.Width*size.Height*4;
        ScrollBitmapInfo info=ScrollBitmapInfo();info.Size=40;info.Width=size.Width;info.Height=-size.Height;info.Planes=1;info.Bits=32;
        Dc=ScrollNative::CreateCompatibleDC(IntPtr::Zero);IntPtr bits;
        bitmap_=ScrollNative::CreateDIBSection(Dc,info,0,bits,IntPtr::Zero,0);
        if(Dc==IntPtr::Zero||bitmap_==IntPtr::Zero)
        {if(Dc!=IntPtr::Zero)ScrollNative::DeleteDC(Dc);Dc=IntPtr::Zero;if(bitmap_!=IntPtr::Zero)ScrollNative::DeleteObject(bitmap_);bitmap_=IntPtr::Zero;throw gcnew InvalidOperationException("Cannot allocate the control paint buffer.");}
        previous_=ScrollNative::SelectObject(Dc,bitmap_);System::Threading::Interlocked::Add(Bytes,bytes_);
        control_=control;if(control_!=nullptr)control_->Disposed+=gcnew EventHandler(this,&NativeNonClientBuffer::Disposed);
    }
    void Retire()
    {
        if(retired_)return;retired_=true;
        if(control_!=nullptr){control_->Disposed-=gcnew EventHandler(this,&NativeNonClientBuffer::Disposed);Cache->Remove(control_);control_=nullptr;}
        if(!leased_)delete this;
    }
    void Disposed(Object^,EventArgs^){Retire();}
};
ref class NonClientBuffer sealed
{
public:
    static ConditionalWeakTable<Control^,NonClientBuffer^>^ Cache=gcnew ConditionalWeakTable<Control^,NonClientBuffer^>();
    static System::Collections::Generic::Dictionary<Bitmap^,NonClientBuffer^>^ Leases=gcnew System::Collections::Generic::Dictionary<Bitmap^,NonClientBuffer^>();
    static long long Bytes;
    Bitmap^ Image;bool Leased,Retired;
    NonClientBuffer(Control^ control,Drawing::Size size)
    {
        control_=control;Image=gcnew Bitmap(size.Width,size.Height,Imaging::PixelFormat::Format32bppPArgb);
        Bytes+=(long long)size.Width*size.Height*4;control->Disposed+=gcnew EventHandler(this,&NonClientBuffer::Disposed);
    }
    void Retire()
    {
        if(Retired)return;Retired=true;control_->Disposed-=gcnew EventHandler(this,&NonClientBuffer::Disposed);Cache->Remove(control_);control_=nullptr;
        if(!Leased)ReleaseImage();
    }
    static Bitmap^ Acquire(Control^ control,Drawing::Size size)
    {
        NonClientBuffer^ entry=nullptr;
        if(Cache->TryGetValue(control,entry)&&entry->Image->Size!=size){entry->Retire();entry=nullptr;}
        long long bytes=(long long)size.Width*size.Height*4;
        if(entry==nullptr&&bytes<=8*1024*1024&&Bytes+bytes<=32*1024*1024){entry=gcnew NonClientBuffer(control,size);Cache->Add(control,entry);}
        if(entry==nullptr||entry->Leased)return gcnew Bitmap(size.Width,size.Height,Imaging::PixelFormat::Format32bppPArgb);
        entry->Leased=true;Leases->Add(entry->Image,entry);return entry->Image;
    }
    static void Release(Bitmap^ image)
    {
        NonClientBuffer^ entry;
        if(!Leases->TryGetValue(image,entry)){delete image;return;}
        Leases->Remove(image);entry->Leased=false;if(entry->Retired)entry->ReleaseImage();
    }
private:
    Control^ control_;
    void Disposed(Object^,EventArgs^){Retire();}
    void ReleaseImage(){if(Image!=nullptr){Bytes-=(long long)Image->Width*Image->Height*4;delete Image;Image=nullptr;}}
};
OdysseyNonClientSurface::OdysseyNonClientSurface(Control^ control)
{
    if(control==nullptr||!control->IsHandleCreated)throw gcnew ArgumentException("A created control is required.","control");
    control_=control;ScrollRect window;
    if(!ScrollNative::GetWindowRect(control->Handle,window))throw gcnew InvalidOperationException("Cannot read the control bounds.");
    bounds_=Rectangle(0,0,Math::Max(1,window.Right-window.Left),Math::Max(1,window.Bottom-window.Top));
    auto origin=control->PointToScreen(Point::Empty);
    client_=Rectangle(origin.X-window.Left,origin.Y-window.Top,control->ClientSize.Width,control->ClientSize.Height);
    buffer_=NativeNonClientBuffer::Acquire(control,bounds_.Size);
    try{graphics_=Drawing::Graphics::FromHdc(buffer_->Dc);graphics_->Clear(control->BackColor);}
    catch(Exception^){delete graphics_;graphics_=nullptr;buffer_->Release();buffer_=nullptr;throw;}
}
void OdysseyNonClientSurface::ReleaseNative(){if(hdc_!=IntPtr::Zero){graphics_->ReleaseHdc(hdc_);hdc_=IntPtr::Zero;}}
IntPtr OdysseyNonClientSurface::Hdc::get(){if(hdc_==IntPtr::Zero)hdc_=graphics_->GetHdc();return hdc_;}
Drawing::Graphics^ OdysseyNonClientSurface::Graphics::get(){ReleaseNative();return graphics_;}
void OdysseyNonClientSurface::Commit()
{
    ReleaseNative();if(control_==nullptr||control_->IsDisposed||!control_->IsHandleCreated)return;
    auto dc=ScrollNative::GetWindowDC(control_->Handle);if(dc==IntPtr::Zero)return;
    int state=ScrollNative::SaveDC(dc);
    try
    {
        ScrollNative::IntersectClipRect(dc,bounds_.Left,bounds_.Top,bounds_.Right,bounds_.Bottom);
        ScrollNative::ExcludeClipRect(dc,client_.Left,client_.Top,client_.Right,client_.Bottom);
        graphics_->Flush(Drawing2D::FlushIntention::Sync);
        ScrollNative::BitBlt(dc,0,0,bounds_.Width,bounds_.Height,buffer_->Dc,0,0,0x00CC0020);
    }
    finally{ReleaseNative();if(state!=0)ScrollNative::RestoreDC(dc,state);ScrollNative::ReleaseDC(control_->Handle,dc);}
}
OdysseyNonClientSurface::~OdysseyNonClientSurface(){ReleaseNative();delete graphics_;if(buffer_!=nullptr)buffer_->Release();buffer_=nullptr;control_=nullptr;}
void OdysseyNonClientSurface::Invalidate(Control^ control){auto host=OdysseyScrollHost::Find(control);if(host!=nullptr){OdysseyScrollHost::Notify(control);host->Invalidate();return;}if(control!=nullptr&&!control->IsDisposed&&control->IsHandleCreated)ScrollNative::RedrawWindow(control->Handle,IntPtr::Zero,IntPtr::Zero,0x401);}

void OdysseyScrollbarArtwork::Install(){} // Kept for source compatibility; ownership is explicit.
void OdysseyScrollbarArtwork::Attach(Control^){} // No global discovery or external window subclassing.
OdysseyScrollbarGeometry OdysseyScrollbarArtwork::Geometry(OdysseyScrollBar^ bar)
{
    OdysseyScrollbarGeometry result;result.Bounds=bar->ClientRectangle;
    bool vertical=bar->Vertical;
    int length=vertical?result.Bounds.Height:result.Bounds.Width,thickness=vertical?result.Bounds.Width:result.Bounds.Height;
    int arrow=Math::Min(length/2,thickness);
    int available=Math::Max(0,length-2*arrow),start=arrow;
    long long range=(long long)bar->Maximum-bar->Minimum+1;
    int thumb=Math::Min(available,Math::Max(Math::Min(Math::Max(8,thickness/2),available),(int)(available*Math::Min((long long)bar->LargeChange,range)/Math::Max(1LL,range))));
    if(bar->ReachableMaximum>bar->Minimum)start=arrow+(int)(((long long)available-thumb)*(Math::Min(bar->ReachableMaximum,Math::Max(bar->Minimum,bar->Value))-(long long)bar->Minimum)/(bar->ReachableMaximum-(long long)bar->Minimum));
    result.FirstArrow=vertical?Rectangle(0,0,thickness,arrow):Rectangle(0,0,arrow,thickness);
    result.LastArrow=vertical?Rectangle(0,length-arrow,thickness,arrow):Rectangle(length-arrow,0,arrow,thickness);
    result.Track=vertical?Rectangle(0,arrow,thickness,available):Rectangle(arrow,0,available,thickness);
    result.Thumb=vertical?Rectangle(0,start,thickness,thumb):Rectangle(start,0,thumb,thickness);
    return result;
}
void OdysseyScrollbarArtwork::PaintEmbedded(Control^ control,IntPtr target,bool clientCoordinates)
{
    if(control==nullptr||control->IsDisposed||!control->IsHandleCreated||target==IntPtr::Zero||OdysseyScrollHost::Find(control)!=nullptr)return;
    ScrollRect window;if(!ScrollNative::GetWindowRect(control->Handle,window))return;
    auto origin=clientCoordinates?control->PointToScreen(Point::Empty):Point(window.Left,window.Top);
    auto bar=dynamic_cast<ScrollBar^>(control);Drawing::Graphics^ g=nullptr;
    Rectangle verticalBounds=Rectangle::Empty,horizontalBounds=Rectangle::Empty;
    try
    {
        for(int axis=0;axis<(bar==nullptr?2:1);++axis)
        {
            int id=bar!=nullptr?-4:axis==0?-5:-6;ScrollGeometry native;native.Size=60;
            if(!ScrollNative::GetScrollBarInfo(control->Handle,id,native)||(native.State&0x18000)!=0)continue;
            if(g==nullptr)g=Drawing::Graphics::FromHdc(target);
            Rectangle bounds(native.Bounds.Left-origin.X,native.Bounds.Top-origin.Y,native.Bounds.Right-native.Bounds.Left,native.Bounds.Bottom-native.Bounds.Top);
            if(bar==nullptr){if(axis==0)verticalBounds=bounds;else horizontalBounds=bounds;}
            g->FillRectangle(OdysseyDrawing::Brush(control->BackColor),bounds);
            Draw(g,bounds,bar!=nullptr?dynamic_cast<VScrollBar^>(bar)!=nullptr:axis==0,native.Arrow,native.ThumbStart,native.ThumbEnd-native.ThumbStart,
                control->Enabled&&(native.State&1)==0,(native.Thumb&8)!=0,(native.First&1)==0,(native.Last&1)==0);
        }
        if(!verticalBounds.IsEmpty&&!horizontalBounds.IsEmpty)
            g->FillRectangle(OdysseyDrawing::Brush(control->BackColor),Rectangle(verticalBounds.Left,horizontalBounds.Top,verticalBounds.Width,horizontalBounds.Height));
    }
    finally{delete g;}
}

// This behavior is owned and disposed by each derived scrollbar. Painting and input use
// exactly the same component rectangles; no native modal mouse loop can paint over it.
ref class OdysseyScrollbarBehavior sealed
{
public:
    OdysseyScrollbarBehavior(OdysseyScrollBar^ bar,Action<ScrollEventType,int>^ dispatch)
    {
        bar_=bar;dispatch_=dispatch;timer_=gcnew Timer();timer_->Interval=400;
        timer_->Tick+=gcnew EventHandler(this,&OdysseyScrollbarBehavior::Repeat);
        bar->MouseDown+=gcnew MouseEventHandler(this,&OdysseyScrollbarBehavior::Down);
        bar->MouseMove+=gcnew MouseEventHandler(this,&OdysseyScrollbarBehavior::Move);
        bar->MouseUp+=gcnew MouseEventHandler(this,&OdysseyScrollbarBehavior::Up);
        bar->MouseCaptureChanged+=gcnew EventHandler(this,&OdysseyScrollbarBehavior::CaptureChanged);
        bar->ValueChanged+=gcnew EventHandler(this,&OdysseyScrollbarBehavior::Changed);
        bar->EnabledChanged+=gcnew EventHandler(this,&OdysseyScrollbarBehavior::Changed);
    }
    ~OdysseyScrollbarBehavior()
    {
        timer_->Stop();delete timer_;timer_=nullptr;
        bar_->MouseDown-=gcnew MouseEventHandler(this,&OdysseyScrollbarBehavior::Down);
        bar_->MouseMove-=gcnew MouseEventHandler(this,&OdysseyScrollbarBehavior::Move);
        bar_->MouseUp-=gcnew MouseEventHandler(this,&OdysseyScrollbarBehavior::Up);
        bar_->MouseCaptureChanged-=gcnew EventHandler(this,&OdysseyScrollbarBehavior::CaptureChanged);
        bar_->ValueChanged-=gcnew EventHandler(this,&OdysseyScrollbarBehavior::Changed);
        bar_->EnabledChanged-=gcnew EventHandler(this,&OdysseyScrollbarBehavior::Changed);
        bar_=nullptr;dispatch_=nullptr;
    }
    property bool Dragging {bool get(){return dragging_;}}
    bool Key(Keys key)
    {
        if(!bar_->Enabled)return false;
        switch(key)
        {
        case Keys::Left:case Keys::Up:Step(ScrollEventType::SmallDecrement,-bar_->SmallChange);break;
        case Keys::Right:case Keys::Down:Step(ScrollEventType::SmallIncrement,bar_->SmallChange);break;
        case Keys::PageUp:Step(ScrollEventType::LargeDecrement,-bar_->LargeChange);break;
        case Keys::PageDown:Step(ScrollEventType::LargeIncrement,bar_->LargeChange);break;
        case Keys::Home:dispatch_(ScrollEventType::First,bar_->Minimum);break;
        case Keys::End:dispatch_(ScrollEventType::Last,Maximum());break;
        default:return false;
        }
        dispatch_(ScrollEventType::EndScroll,bar_->Value);return true;
    }
    void Wheel(int delta)
    {
        wheel_+=delta;int steps=wheel_/SystemInformation::MouseWheelScrollDelta;wheel_%=SystemInformation::MouseWheelScrollDelta;
        if(steps!=0){int lines=SystemInformation::MouseWheelScrollLines;if(lines==-1)Step(steps>0?ScrollEventType::LargeDecrement:ScrollEventType::LargeIncrement,-(long long)steps*bar_->LargeChange);
            else Step(steps>0?ScrollEventType::SmallDecrement:ScrollEventType::SmallIncrement,-(long long)steps*Math::Max(0,lines)*bar_->SmallChange);dispatch_(ScrollEventType::EndScroll,bar_->Value);}
    }
private:
    OdysseyScrollBar^ bar_;Action<ScrollEventType,int>^ dispatch_;Timer^ timer_;bool dragging_,pressed_;int grab_,wheel_;ScrollEventType repeatType_;
    bool Vertical(){return bar_->Vertical;}
    int Axis(Point point){return Vertical()?point.Y:point.X;}
    int Start(Rectangle bounds){return Vertical()?bounds.Top:bounds.Left;}
    int Length(Rectangle bounds){return Vertical()?bounds.Height:bounds.Width;}
    int Maximum(){return (int)Math::Max((long long)bar_->Minimum,(long long)bar_->Maximum-Math::Max(1,bar_->LargeChange)+1);}
    void Step(ScrollEventType type,long long delta){dispatch_(type,(int)Math::Min((long long)Maximum(),Math::Max((long long)bar_->Minimum,bar_->Value+delta)));}
    void Down(Object^,MouseEventArgs^ e)
    {
        if(e->Button!=MouseButtons::Left||!bar_->Enabled)return;
        auto geometry=OdysseyScrollbarArtwork::Geometry(bar_);if(!geometry.Bounds.Contains(e->Location))return;
        pressed_=true;bar_->Capture=true;
        if(geometry.Thumb.Contains(e->Location)&&Length(geometry.Thumb)>0){dragging_=true;grab_=Axis(e->Location)-Start(geometry.Thumb);bar_->Invalidate();return;}
        repeatType_=geometry.FirstArrow.Contains(e->Location)?ScrollEventType::SmallDecrement:geometry.LastArrow.Contains(e->Location)?ScrollEventType::SmallIncrement:
            Axis(e->Location)<Start(geometry.Thumb)?ScrollEventType::LargeDecrement:ScrollEventType::LargeIncrement;
        RepeatAction(e->Location);timer_->Interval=400;timer_->Start();
    }
    void Move(Object^,MouseEventArgs^ e)
    {
        if(!dragging_||!bar_->Enabled)return;
        auto geometry=OdysseyScrollbarArtwork::Geometry(bar_);int travel=Length(geometry.Track)-Length(geometry.Thumb);
        if(travel<=0)return;int distance=Math::Max(0,Math::Min(travel,Axis(e->Location)-grab_-Start(geometry.Track)));
        int value=(int)(bar_->Minimum+((long long)Maximum()-bar_->Minimum)*distance/travel);dispatch_(ScrollEventType::ThumbTrack,value);
    }
    void End()
    {
        if(!pressed_)return;timer_->Stop();bool wasDragging=dragging_;dragging_=false;pressed_=false;
        if(wasDragging)dispatch_(ScrollEventType::ThumbPosition,bar_->Value);
        dispatch_(ScrollEventType::EndScroll,bar_->Value);bar_->Invalidate();
    }
    void Up(Object^,MouseEventArgs^ e){if(e->Button==MouseButtons::Left){End();bar_->Capture=false;}}
    void CaptureChanged(Object^,EventArgs^){if(!bar_->Capture)End();}
    void Changed(Object^,EventArgs^){if(!bar_->Enabled){End();bar_->Capture=false;}bar_->Invalidate();}
    void Repeat(Object^,EventArgs^){timer_->Interval=50;RepeatAction(bar_->PointToClient(Control::MousePosition));}
    void RepeatAction(Point point)
    {
        auto geometry=OdysseyScrollbarArtwork::Geometry(bar_);
        if(!geometry.Bounds.Contains(point))return;
        if(repeatType_==ScrollEventType::SmallDecrement&&geometry.FirstArrow.Contains(point))Step(repeatType_,-bar_->SmallChange);
        else if(repeatType_==ScrollEventType::SmallIncrement&&geometry.LastArrow.Contains(point))Step(repeatType_,bar_->SmallChange);
        else if(repeatType_==ScrollEventType::LargeDecrement&&Axis(point)<Start(geometry.Thumb))Step(repeatType_,-bar_->LargeChange);
        else if(repeatType_==ScrollEventType::LargeIncrement&&Axis(point)>=Start(geometry.Thumb)+Length(geometry.Thumb))Step(repeatType_,bar_->LargeChange);
    }
};

static Color ScrollBackground(Control^ control)
{
    for(auto current=control;current!=nullptr;current=current->Parent)if(current->BackColor.A==255)return current->BackColor;
    return OdysseyThemeManager::Palette->Panel;
}
static void DrawOwnedScrollbar(OdysseyScrollBar^ bar,Graphics^ g,bool dragging)
{
    auto geometry=OdysseyScrollbarArtwork::Geometry(bar);bool vertical=bar->Vertical;
    g->Clear(ScrollBackground(bar->Parent));
    int maximum=(int)Math::Max((long long)bar->Minimum,(long long)bar->Maximum-Math::Max(1,bar->LargeChange)+1);
    OdysseyScrollbarArtwork::Draw(g,geometry.Bounds,vertical,vertical?geometry.FirstArrow.Height:geometry.FirstArrow.Width,
        vertical?geometry.Thumb.Top:geometry.Thumb.Left,vertical?geometry.Thumb.Height:geometry.Thumb.Width,bar->Enabled,dragging,bar->Value>bar->Minimum,bar->Value<maximum);
}

OdysseyScrollBar::OdysseyScrollBar(bool vertical)
{
    vertical_=vertical;minimum_=0;maximum_=100;small_=1;large_=10;value_=0;
    SetStyle(ControlStyles::UserPaint|ControlStyles::UserMouse|ControlStyles::AllPaintingInWmPaint|ControlStyles::OptimizedDoubleBuffer|ControlStyles::ResizeRedraw|ControlStyles::Selectable,true);
    DoubleBuffered=true;TabStop=true;int thickness=OdysseyThemeManager::Scale(this,OdysseyControlSettings::Current->ScrollBarWidth);Size=vertical?Drawing::Size(thickness,160):Drawing::Size(160,thickness);
    AccessibleRole=System::Windows::Forms::AccessibleRole::ScrollBar;
    behavior_=gcnew OdysseyScrollbarBehavior(this,gcnew Action<ScrollEventType,int>(this,&OdysseyScrollBar::ScrollTo));
}
OdysseyScrollBar::~OdysseyScrollBar(){delete behavior_;behavior_=nullptr;}
void OdysseyScrollBar::Minimum::set(int value){minimum_=value;if(maximum_<value)maximum_=value;Value=Math::Max(minimum_,Math::Min(maximum_,value_));Invalidate();}
void OdysseyScrollBar::Maximum::set(int value){maximum_=value;if(minimum_>value)minimum_=value;Value=Math::Max(minimum_,Math::Min(maximum_,value_));Invalidate();}
void OdysseyScrollBar::SmallChange::set(int value){if(value<0)throw gcnew ArgumentOutOfRangeException("value");small_=value;}
void OdysseyScrollBar::LargeChange::set(int value){if(value<0)throw gcnew ArgumentOutOfRangeException("value");large_=value;Invalidate();}
void OdysseyScrollBar::Value::set(int value){if(value<minimum_||value>maximum_)throw gcnew ArgumentOutOfRangeException("value");if(value_==value)return;value_=value;ValueChanged(this,EventArgs::Empty);Invalidate();}
void OdysseyScrollBar::SetRange(int minimum,int maximum,int page,int value)
{
    maximum=Math::Max(minimum,maximum);page=Math::Max(0,page);value=Math::Max(minimum,Math::Min(maximum,value));
    if(minimum_==minimum&&maximum_==maximum&&large_==page&&value_==value)return;
    minimum_=minimum;maximum_=maximum;large_=page;Value=value;Invalidate();
}
void OdysseyScrollBar::OnTabStopChanged(EventArgs^ e){SetStyle(ControlStyles::Selectable,TabStop);Control::OnTabStopChanged(e);}
void OdysseyScrollBar::OnPaint(PaintEventArgs^ e){DrawOwnedScrollbar(this,e->Graphics,behavior_!=nullptr&&behavior_->Dragging);Control::OnPaint(e);}
bool OdysseyScrollBar::IsInputKey(Keys key){switch(key&Keys::KeyCode){case Keys::Left:case Keys::Right:case Keys::Up:case Keys::Down:case Keys::Home:case Keys::End:case Keys::PageUp:case Keys::PageDown:return true;default:return Control::IsInputKey(key);}}
void OdysseyScrollBar::ScrollTo(ScrollEventType type,int value)
{
    auto e=gcnew ScrollEventArgs(type,Value,value,Vertical?ScrollOrientation::VerticalScroll:ScrollOrientation::HorizontalScroll);
    Scroll(this,e);Value=Math::Max(Minimum,Math::Min(ReachableMaximum,e->NewValue));Invalidate();
    // Content handlers can repaint synchronously during thumb tracking. Paint
    // the accepted thumb position in the same input event; queued mouse moves
    // must not leave the scrollbar waiting for an idle WM_PAINT.
    Update();
}
void OdysseyScrollBar::WndProc(Message% m)
{
    if(!Enabled&&(m.Msg==0x100||m.Msg==0x101||m.Msg==0x201||m.Msg==0x202||m.Msg==0x203||m.Msg==0x20A)){m.Result=IntPtr::Zero;return;}
    if(behavior_!=nullptr&&Enabled)
    {
        if(m.Msg==0x100&&IsInputKey((Keys)m.WParam.ToInt32())){auto e=gcnew KeyEventArgs((Keys)m.WParam.ToInt32()|Control::ModifierKeys);OnKeyDown(e);if(!e->Handled)behavior_->Key(e->KeyCode);m.Result=IntPtr::Zero;return;}
        if(m.Msg==0x101){OnKeyUp(gcnew KeyEventArgs((Keys)m.WParam.ToInt32()|Control::ModifierKeys));m.Result=IntPtr::Zero;return;}
        if(m.Msg==0x20A){int delta=(short)((m.WParam.ToInt64()>>16)&0xffff);int x=(short)(m.LParam.ToInt64()&0xffff),y=(short)((m.LParam.ToInt64()>>16)&0xffff);auto point=PointToClient(Point(x,y));auto e=gcnew HandledMouseEventArgs(System::Windows::Forms::MouseButtons::None,0,point.X,point.Y,delta);Control::OnMouseWheel(e);if(!e->Handled)behavior_->Wheel(delta);m.Result=IntPtr::Zero;return;}
    }
    Control::WndProc(m);
}

// The viewport is a real parent HWND. Native nonclient bars and native grid bar
// children lie outside its client clip; no native paint can reach the custom peers.
OdysseyScrollHost::OdysseyScrollHost(Control^ content)
{
    if(content==nullptr)throw gcnew ArgumentNullException("content");
    content_=content;lastX_=lastY_=-1;showVerticalBar_=true;
    SetStyle(ControlStyles::UserPaint|ControlStyles::AllPaintingInWmPaint|ControlStyles::OptimizedDoubleBuffer|ControlStyles::ResizeRedraw,true);
    AutoScaleMode=System::Windows::Forms::AutoScaleMode::None;TabStop=false;BackColor=ScrollBackground(content);
    Bounds=content->Bounds;Dock=content->Dock;Anchor=content->Anchor;Margin=content->Margin;TabIndex=content->TabIndex;Name=content->Name+"ScrollHost";
    MinimumSize=content->MinimumSize;MaximumSize=content->MaximumSize;RightToLeft=content->RightToLeft;
    viewport_=gcnew OdysseyPanel();viewport_->TabStop=false;viewport_->BackColor=BackColor;
    horizontal_=gcnew OdysseyHScrollBar();vertical_=gcnew OdysseyVScrollBar();horizontal_->TabStop=false;vertical_->TabStop=false;
    horizontal_->Enabled=false;vertical_->Enabled=false;
    horizontal_->Visible=false;
    Controls->Add(viewport_);Controls->Add(horizontal_);Controls->Add(vertical_);
    content->Dock=DockStyle::None;content->Anchor=AnchorStyles::Top|AnchorStyles::Left;content->Margin=System::Windows::Forms::Padding(0);
    viewport_->Controls->Add(content);
    horizontal_->Scroll+=gcnew ScrollEventHandler(this,&OdysseyScrollHost::Scrolled);
    vertical_->Scroll+=gcnew ScrollEventHandler(this,&OdysseyScrollHost::Scrolled);
    content->HandleCreated+=gcnew EventHandler(this,&OdysseyScrollHost::ContentChanged);
    content->SizeChanged+=gcnew EventHandler(this,&OdysseyScrollHost::ContentChanged);
    content->TextChanged+=gcnew EventHandler(this,&OdysseyScrollHost::ContentChanged);
    content->FontChanged+=gcnew EventHandler(this,&OdysseyScrollHost::ContentChanged);
    content->EnabledChanged+=gcnew EventHandler(this,&OdysseyScrollHost::ContentChanged);
    content->BackColorChanged+=gcnew EventHandler(this,&OdysseyScrollHost::ContentChanged);
    content->GotFocus+=gcnew EventHandler(this,&OdysseyScrollHost::ContentChanged);
    content->LostFocus+=gcnew EventHandler(this,&OdysseyScrollHost::ContentChanged);
    content->Invalidated+=gcnew InvalidateEventHandler(this,&OdysseyScrollHost::ContentInvalidated);
    horizontal_->BringToFront();vertical_->BringToFront();
    auto rich=dynamic_cast<RichTextBox^>(content);if(rich!=nullptr){rich->VScroll+=gcnew EventHandler(this,&OdysseyScrollHost::ContentChanged);rich->HScroll+=gcnew EventHandler(this,&OdysseyScrollHost::ContentChanged);}
}
OdysseyScrollHost::~OdysseyScrollHost()
{
    if(content_!=nullptr)
    {
        content_->HandleCreated-=gcnew EventHandler(this,&OdysseyScrollHost::ContentChanged);content_->SizeChanged-=gcnew EventHandler(this,&OdysseyScrollHost::ContentChanged);
        content_->TextChanged-=gcnew EventHandler(this,&OdysseyScrollHost::ContentChanged);content_->FontChanged-=gcnew EventHandler(this,&OdysseyScrollHost::ContentChanged);
        content_->EnabledChanged-=gcnew EventHandler(this,&OdysseyScrollHost::ContentChanged);content_->BackColorChanged-=gcnew EventHandler(this,&OdysseyScrollHost::ContentChanged);
        content_->GotFocus-=gcnew EventHandler(this,&OdysseyScrollHost::ContentChanged);content_->LostFocus-=gcnew EventHandler(this,&OdysseyScrollHost::ContentChanged);
        content_->Invalidated-=gcnew InvalidateEventHandler(this,&OdysseyScrollHost::ContentInvalidated);
        auto rich=dynamic_cast<RichTextBox^>(content_);if(rich!=nullptr){rich->VScroll-=gcnew EventHandler(this,&OdysseyScrollHost::ContentChanged);rich->HScroll-=gcnew EventHandler(this,&OdysseyScrollHost::ContentChanged);}
    }
}
Control^ OdysseyScrollHost::Wrap(Control^ content)
{
    if(content==nullptr)return nullptr;auto found=Find(content);if(found!=nullptr)return found;
    auto parent=content->Parent;int index=parent==nullptr?-1:parent->Controls->GetChildIndex(content);
    auto host=gcnew OdysseyScrollHost(content);
    if(parent!=nullptr){parent->Controls->Add(host);if(index>=0)parent->Controls->SetChildIndex(host,index);}
    return host;
}
OdysseyScrollHost^ OdysseyScrollHost::Find(Control^ content)
{
    if(content==nullptr||content->Parent==nullptr)return nullptr;
    auto host=dynamic_cast<OdysseyScrollHost^>(content->Parent->Parent);
    return host!=nullptr&&Object::ReferenceEquals(host->content_,content)?host:nullptr;
}
void OdysseyScrollHost::Notify(Control^ content){auto host=Find(content);if(host!=nullptr)host->Schedule();}
// RichEdit's WM_MOUSEWHEEL starts an internal animated scroll which outlives
// later EM_SETSCROLLPOS calls. Own wheel accumulation and issue discrete content
// commands so a subsequent thumb drag cannot inherit an unfinished animation.
bool OdysseyScrollHost::HandleWheel(Control^ content,Message% message)
{
    auto host=Find(content);
    if(host==nullptr||dynamic_cast<RichTextBox^>(content)==nullptr||!content->Enabled||
        (message.Msg!=0x20A&&message.Msg!=0x20E)||(message.WParam.ToInt64()&8)!=0||(Control::ModifierKeys&Keys::Control)==Keys::Control)return false;
    bool horizontal=message.Msg==0x20E;int delta=(short)((message.WParam.ToInt64()>>16)&0xffff);
    if(horizontal)delta=-delta;
    int pending=(horizontal?host->wheelX_:host->wheelY_)+delta;
    int steps=pending/SystemInformation::MouseWheelScrollDelta;pending%=SystemInformation::MouseWheelScrollDelta;
    if(horizontal)host->wheelX_=pending;else host->wheelY_=pending;
    if(steps!=0)
    {
        int lines=SystemInformation::MouseWheelScrollLines;if(horizontal){int characters;if(ScrollNative::SystemParametersInfo(0x006C,0,characters,0))lines=characters;}
        int count=lines<0?Math::Abs(steps):Math::Abs(steps)*Math::Max(0,lines);
        int command=steps>0?(lines<0?2:0):(lines<0?3:1);
        for(int index=0;index<count;++index)ScrollNative::SendMessage(content->Handle,horizontal?0x114:0x115,IntPtr(command),IntPtr::Zero);
        if(count>0)ScrollNative::SendMessage(content->Handle,horizontal?0x114:0x115,IntPtr(8),IntPtr::Zero);
        host->SyncFromContent();
    }
    message.Result=IntPtr::Zero;return true;
}
Rectangle OdysseyScrollHost::ViewportBounds::get(){return viewport_==nullptr?Rectangle::Empty:viewport_->Bounds;}
void OdysseyScrollHost::ShowVerticalBar::set(bool value)
{
    if(showVerticalBar_==value)return;
    showVerticalBar_=value;vertical_->Visible=value;SyncFromContent();
}
[StructLayout(LayoutKind::Sequential)] value struct ContentWindowPosition
{IntPtr Window,After;int X,Y,Width,Height;unsigned int Flags;};
[StructLayout(LayoutKind::Sequential)] value struct ContentWindowStyle {unsigned int Old,New;};
void OdysseyScrollHost::PrepareContentWindowPosition(Control^ content,Message% message)
{
    auto host=Find(content);
    if(host==nullptr||host->contentUpdateWindow_==IntPtr::Zero||message.LParam==IntPtr::Zero)return;
    if(message.Msg==0x7C)
    {
        if(message.WParam.ToInt64()!=-16)return;
        auto style=safe_cast<ContentWindowStyle>(Marshal::PtrToStructure(message.LParam,ContentWindowStyle::typeid));
        // AutoScroll updates WS_HSCROLL/WS_VSCROLL through UpdateStyles, which
        // also re-adds WS_VISIBLE from managed state. Preserve redraw suspension.
        style.New&=~0x10000000U;Marshal::StructureToPtr(style,message.LParam,false);return;
    }
    auto position=safe_cast<ContentWindowPosition>(Marshal::PtrToStructure(message.LParam,ContentWindowPosition::typeid));
    // WinForms can add SWP_SHOWWINDOW while resizing a WM_SETREDRAW-suspended
    // control. Keep it suppressed until EndContentUpdate, including copied bits.
    position.Flags=(position.Flags&~0x0040U)|0x0008U|0x0100U;
    Marshal::StructureToPtr(position,message.LParam,false);
}
void OdysseyScrollHost::BeginContentUpdate()
{
    if(contentUpdateDepth_++!=0)return;
    // SuspendLayout alone does not stop SetScrollInfo/SetWindowPos from painting
    // native bars or copying child pixels at intermediate animation sizes.
    if(content_!=nullptr&&!content_->IsDisposed&&content_->IsHandleCreated&&
        (ScrollNative::GetWindowLong(content_->Handle,-16)&0x10000000)!=0)
    {
        contentUpdateWindow_=content_->Handle;
        ScrollNative::SendMessage(contentUpdateWindow_,0xB,IntPtr::Zero,IntPtr::Zero);
    }
}
void OdysseyScrollHost::EndContentUpdate()
{
    if(contentUpdateDepth_==0||--contentUpdateDepth_!=0)return;
    try{SyncFromContent();}
    finally
    {
        auto window=contentUpdateWindow_;contentUpdateWindow_=IntPtr::Zero;
        if(window!=IntPtr::Zero&&content_!=nullptr&&!content_->IsDisposed&&content_->IsHandleCreated&&content_->Handle==window)
            ScrollNative::SendMessage(window,0xB,IntPtr(1),IntPtr::Zero);
        if(!IsDisposed){Invalidate(true);Update();}
    }
}
void OdysseyScrollHost::Schedule()
{
    if(arranging_||scrolling_||scheduled_||IsDisposed||!IsHandleCreated)return;
    scheduled_=true;BeginInvoke(gcnew MethodInvoker(this,&OdysseyScrollHost::SyncFromContent));
}
void OdysseyScrollHost::ContentChanged(Object^,EventArgs^){Schedule();}
void OdysseyScrollHost::ContentInvalidated(Object^,InvalidateEventArgs^){Schedule();}
void OdysseyScrollHost::OnHandleCreated(EventArgs^ e){UserControl::OnHandleCreated(e);Schedule();}
void OdysseyScrollHost::OnLayout(LayoutEventArgs^ e){UserControl::OnLayout(e);SyncFromContent();}
void OdysseyScrollHost::OnVisibleChanged(EventArgs^ e){UserControl::OnVisibleChanged(e);if(Visible)Schedule();}
static ScrollBar^ GridModel(DataGridView^ grid,bool vertical)
{
    auto flags=System::Reflection::BindingFlags::NonPublic|System::Reflection::BindingFlags::Instance;
    auto property=DataGridView::typeid->GetProperty(vertical?"VerticalScrollBar":"HorizontalScrollBar",flags);
    if(property==nullptr)throw gcnew InvalidOperationException("The Windows Forms grid scrollbar model is unavailable.");
    return safe_cast<ScrollBar^>(property->GetValue(grid,nullptr));
}
static void HostedScrollbarMetrics(Control^ content,DataGridView^ grid,bool% hasV,bool% hasH,int% nativeWidth,int% nativeHeight)
{
    hasV=false;hasH=false;if(!content->IsHandleCreated)return;
    int style=ScrollNative::GetWindowLong(content->Handle,-16);
    for(int axis=0;axis<2;++axis)
    {
        bool vertical=axis==1,present=false;int extent=0;
        if(grid!=nullptr)
        {
            auto model=GridModel(grid,vertical);
            // Visible inherits the parent's visibility, whereas this model must
            // remain accurate while an inactive tab or startup form is hidden.
            present=model->IsHandleCreated&&(ScrollNative::GetWindowLong(model->Handle,-16)&0x10000000)!=0;
            if(present)extent=vertical?model->Width:model->Height;
        }
        else
        {
            present=(style&(vertical?0x00200000:0x00100000))!=0;
            ScrollGeometry geometry;geometry.Size=60;
            if(present&&ScrollNative::GetScrollBarInfo(content->Handle,vertical?-5:-6,geometry))
                extent=vertical?geometry.Bounds.Right-geometry.Bounds.Left:geometry.Bounds.Bottom-geometry.Bounds.Top;
        }
        if(vertical){hasV=present;if(extent>0)nativeWidth=extent;}
        else {hasH=present;if(extent>0)nativeHeight=extent;}
    }
}
void OdysseyScrollHost::SyncFromContent()
{
    scheduled_=false;if(arranging_||IsDisposed||!IsHandleCreated||content_==nullptr||content_->IsDisposed||viewport_==nullptr||content_->Parent!=viewport_||ClientSize.Width<=0||ClientSize.Height<=0)return;
    arranging_=true;
    try
    {
        int thickness=showVerticalBar_?OdysseyThemeManager::Scale(this,PreviewBarWidth>0?PreviewBarWidth:OdysseyControlSettings::Current->ScrollBarWidth):0;
        auto grid=dynamic_cast<DataGridView^>(content_);
        bool nativeV=false,nativeH=false;
        int nativeWidth=SystemInformation::VerticalScrollBarWidth,nativeHeight=SystemInformation::HorizontalScrollBarHeight;
        HostedScrollbarMetrics(content_,grid,nativeV,nativeH,nativeWidth,nativeHeight);
        // Reserve the vertical track only. Compensate for the hidden native
        // bars as they appear/disappear; the visible content viewport stays stable.
        for(int pass=0;pass<4;++pass)
        {
            bool beforeV=nativeV,beforeH=nativeH;int beforeWidth=nativeWidth,beforeHeight=nativeHeight;
            // Resolve width first: a newly visible native vertical bar can
            // temporarily cause horizontal overflow. Compensating both axes
            // together makes near-threshold panels oscillate between two sizes.
            int contentWidth=Math::Max(1,ClientSize.Width-thickness+(nativeV?nativeWidth:0));
            if(content_->Width!=contentWidth)content_->Width=contentWidth;
            if(!content_->IsHandleCreated)content_->CreateControl();if(!content_->IsHandleCreated)return;
            HostedScrollbarMetrics(content_,grid,nativeV,nativeH,nativeWidth,nativeHeight);
            int contentHeight=Math::Max(1,ClientSize.Height+(nativeH?nativeHeight:0));
            if(content_->Height!=contentHeight)content_->Height=contentHeight;
            HostedScrollbarMetrics(content_,grid,nativeV,nativeH,nativeWidth,nativeHeight);
            if(nativeV==beforeV&&nativeH==beforeH&&nativeWidth==beforeWidth&&nativeHeight==beforeHeight)break;
        }
        ScrollRect window;ScrollNative::GetWindowRect(content_->Handle,window);
        auto client=content_->RectangleToScreen(content_->ClientRectangle).Location;Point origin(client.X-window.Left,client.Y-window.Top);
        Rectangle view(origin,content_->ClientSize);
        Color background=content_->BackColor.A==255?content_->BackColor:ScrollBackground(Parent==nullptr?(Control^)this:Parent);
        bool leftBar=(ScrollNative::GetWindowLong(content_->Handle,-20)&0x00404000)!=0||(grid!=nullptr&&content_->RightToLeft==System::Windows::Forms::RightToLeft::Yes);
        for(int axis=0;axis<2;++axis)
        {
            bool vertical=axis==1;OdysseyScrollBar^ bar=vertical?(OdysseyScrollBar^)vertical_:(OdysseyScrollBar^)horizontal_;
            Rectangle bounds;bool present=false;int minimum=0,maximum=0,page=0,value=0,small=1;
            if(grid!=nullptr)
            {
                auto model=GridModel(grid,vertical);present=model->IsHandleCreated&&(ScrollNative::GetWindowLong(model->Handle,-16)&0x10000000)!=0;
                bounds=model->Bounds;bounds.Offset(origin);
                minimum=model->Minimum;maximum=model->Maximum;page=model->LargeChange;value=model->Value;small=model->SmallChange;
                if(present){if(vertical){if(bounds.Left<view.Left+view.Width/2){view.X=bounds.Right;view.Width=Math::Max(0,content_->ClientSize.Width-bounds.Width);}else view.Width=Math::Max(0,bounds.Left-view.Left);}else view.Height=Math::Max(0,bounds.Top-view.Top);}
            }
            else
            {
                int style=ScrollNative::GetWindowLong(content_->Handle,-16);present=(style&(vertical?0x00200000:0x00100000))!=0;
                ScrollInfo info;info.Size=28;info.Mask=0x17;
                if(ScrollNative::GetScrollInfo(content_->Handle,axis,info)){minimum=info.Minimum;maximum=info.Maximum;page=(int)info.Page;value=info.Position;}
                ScrollGeometry native;native.Size=60;
                if(present&&ScrollNative::GetScrollBarInfo(content_->Handle,vertical?-5:-6,native))bounds=Rectangle(native.Bounds.Left-window.Left,native.Bounds.Top-window.Top,native.Bounds.Right-native.Bounds.Left,native.Bounds.Bottom-native.Bounds.Top);
                else if(vertical)bounds=Rectangle(view.Right,view.Top,SystemInformation::VerticalScrollBarWidth,view.Height);
                else bounds=Rectangle(view.Left,view.Bottom,view.Width,SystemInformation::HorizontalScrollBarHeight);
            }
            if(vertical&&present)leftBar=bounds.Left<view.Left;
            if(!present){minimum=maximum=value=0;page=1;}
            bar->BackColor=background;bar->SmallChange=small;bar->SetRange(minimum,maximum,page,value);
            bar->Enabled=vertical&&showVerticalBar_&&content_->Enabled&&present&&bar->ReachableMaximum>bar->Minimum;
        }
        Point contentOffset(-view.Left,-view.Top);
        // Native client metrics can lag a layout/overflow change by one message.
        // They determine the crop offset, never the owned track's destination:
        // keep the visible viewport and track pinned to the host's border budget.
        int borderX=Math::Max(0,origin.X-(grid==nullptr&&nativeV&&leftBar?nativeWidth:0));
        int borderY=Math::Max(0,origin.Y);
        view=Rectangle(borderX+(leftBar?thickness:0),borderY,
            Math::Max(0,ClientSize.Width-2*borderX-thickness),Math::Max(0,ClientSize.Height-2*borderY));
        Rectangle verticalBounds=showVerticalBar_?Rectangle(leftBar?view.Left-thickness:view.Right,view.Top,thickness,view.Height):Rectangle::Empty;
        Rectangle horizontalBounds=Rectangle::Empty;
        bool layoutChanged=viewport_->Bounds!=view||vertical_->Bounds!=verticalBounds||horizontal_->Bounds!=horizontalBounds;
        vertical_->Bounds=verticalBounds;horizontal_->Bounds=horizontalBounds;
        // Keep the native crop offset separate from the destination: a wider
        // left-side custom bar moves the viewport, not the first content pixel.
        viewport_->Bounds=view;content_->Location=contentOffset;
        if(BackColor!=background){BackColor=background;layoutChanged=true;}if(viewport_->BackColor!=background)viewport_->BackColor=background;
        int edge=Math::Max(0,Math::Min(origin.X,origin.Y));if(edge_!=edge){edge_=edge;layoutChanged=true;}
        int x=horizontal_->Value,y=vertical_->Value;
        bool moved=x!=lastX_||y!=lastY_;lastX_=x;lastY_=y;
        if(layoutChanged)Invalidate();if(moved)ViewportChanged(this,EventArgs::Empty);
    }
    finally{arranging_=false;}
}
void OdysseyScrollHost::OnPaint(PaintEventArgs^ e)
{
    UserControl::OnPaint(e);if(content_==nullptr)return;
    String^ kind=dynamic_cast<TreeView^>(content_)!=nullptr?"TreeView":dynamic_cast<ListView^>(content_)!=nullptr?"ListView":dynamic_cast<ListBox^>(content_)!=nullptr?"ListBox":"TextBox";
    OdysseyStandardArtwork::Frame(content_,e->Graphics,ClientRectangle,kind,edge_);
}
void OdysseyScrollHost::Scrolled(Object^ sender,ScrollEventArgs^ e)
{
    if(scrolling_||content_==nullptr||content_->IsDisposed||!content_->IsHandleCreated)return;
    auto bar=safe_cast<OdysseyScrollBar^>(sender);bool vertical=bar->Vertical;int value=e->NewValue;
    scrolling_=true;
    try
    {
        auto grid=dynamic_cast<DataGridView^>(content_);auto list=dynamic_cast<ListBox^>(content_);auto rich=dynamic_cast<RichTextBox^>(content_);
        if(grid!=nullptr)
        {
            auto model=GridModel(grid,vertical);auto invoke=ScrollBar::typeid->GetMethod("OnScroll",System::Reflection::BindingFlags::Instance|System::Reflection::BindingFlags::NonPublic);
            auto forwarded=gcnew ScrollEventArgs(e->Type,model->Value,value,e->ScrollOrientation);
            invoke->Invoke(model,gcnew array<Object^>{forwarded});model->Value=Math::Max(model->Minimum,Math::Min(model->Maximum,forwarded->NewValue));
        }
        else if(dynamic_cast<ScrollableControl^>(content_)!=nullptr)
        {
            // WinForms panels read the OS-owned nTrackPos during WM_*SCROLL.
            // SetScrollInfo cannot set that read-only value for a custom thumb.
            // Drive the managed display rectangle directly, preserving the other
            // axis and the full 32-bit range. AutoScrollPosition reads negative
            // offsets but accepts positive document coordinates when assigned.
            auto panel=safe_cast<ScrollableControl^>(content_);
            if(e->Type!=ScrollEventType::EndScroll)
            {
                auto position=panel->AutoScrollPosition;
                Point target(vertical?-position.X:value,vertical?value:-position.Y);
                if(target!=Point(-position.X,-position.Y))
                {
                    // ScrollWindowEx otherwise copies stale child pixels while
                    // continuous thumb input postpones their WM_PAINT messages.
                    // Paint the clipped viewport and its descendants before the
                    // next input event, without reflowing or hiding the panel.
                    panel->AutoScrollPosition=target;
                    if(contentUpdateDepth_==0&&!IsDisposed&&viewport_->IsHandleCreated)
                        ScrollNative::RedrawWindow(viewport_->Handle,IntPtr::Zero,IntPtr::Zero,0x185);
                }
            }
        }
        else if(list!=nullptr&&vertical)
        {if(list->Items->Count>0&&e->Type!=ScrollEventType::EndScroll)list->TopIndex=Math::Min(list->Items->Count-1,value);}
        else if(rich!=nullptr&&(e->Type==ScrollEventType::ThumbTrack||e->Type==ScrollEventType::ThumbPosition))
        {ScrollPoint point;ScrollNative::SendPoint(content_->Handle,0x4DD,IntPtr::Zero,point);if(vertical)point.Y=value;else point.X=value;ScrollNative::SendPoint(content_->Handle,0x4DE,IntPtr::Zero,point);}
        else if(vertical&&dynamic_cast<TreeView^>(content_)!=nullptr&&(e->Type==ScrollEventType::ThumbTrack||e->Type==ScrollEventType::ThumbPosition))
        {
            auto tree=safe_cast<TreeView^>(content_);auto node=tree->TopNode;int distance=value-bar->Value;
            while(node!=nullptr&&distance>0&&node->NextVisibleNode!=nullptr){node=node->NextVisibleNode;--distance;}
            while(node!=nullptr&&distance<0&&node->PrevVisibleNode!=nullptr){node=node->PrevVisibleNode;++distance;}
            if(node!=nullptr)tree->TopNode=node;
        }
        else if(dynamic_cast<ListView^>(content_)!=nullptr&&(e->Type==ScrollEventType::ThumbTrack||e->Type==ScrollEventType::ThumbPosition))
        {
            auto listView=safe_cast<ListView^>(content_);int distance=value-bar->Value;
            if(vertical&&listView->View==System::Windows::Forms::View::Details&&listView->Items->Count>0)distance*=Math::Max(1,listView->GetItemRect(0).Height);
            ScrollNative::SendMessage(content_->Handle,0x1014,IntPtr(vertical?0:distance),IntPtr(vertical?distance:0));
        }
        else
        {
            int command=(int)e->Type;
            ScrollInfo info;info.Size=28;info.Mask=0x10;info.TrackPosition=value;
            ScrollNative::SetScrollInfo(content_->Handle,vertical?1:0,info,false);
            ScrollNative::SendMessage(content_->Handle,vertical?0x115:0x114,IntPtr((value<<16)|(command&0xffff)),IntPtr::Zero);
        }
        // Read back the content model rather than assuming a native control accepted
        // the requested location (for example, a partially visible final list row).
        ScrollInfo actual;actual.Size=28;actual.Mask=0x17;
        if(grid!=nullptr)e->NewValue=GridModel(grid,vertical)->Value;
        else if(ScrollNative::GetScrollInfo(content_->Handle,vertical?1:0,actual))e->NewValue=actual.Position;
    }
    finally{scrolling_=false;}
    Schedule();
}
}}
