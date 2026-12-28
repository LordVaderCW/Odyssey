#include "OdysseyScrollbars.h"
#include "OdysseyUI.h"
#include "OdysseyArtworkRenderer.h"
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
value struct ScrollBitmapInfo
{
    unsigned int Size;int Width,Height;unsigned short Planes,Bits;
    unsigned int Compression,ImageSize;int XPixels,YPixels;unsigned int Colors,Important;
};
ref class ScrollNative abstract sealed
{
public:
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
void OdysseyNonClientSurface::Invalidate(Control^ control){if(control!=nullptr&&!control->IsDisposed&&control->IsHandleCreated)ScrollNative::RedrawWindow(control->Handle,IntPtr::Zero,IntPtr::Zero,0x401);}

void OdysseyScrollbarArtwork::Install(){} // Kept for source compatibility; ownership is explicit.
void OdysseyScrollbarArtwork::Attach(Control^){} // No global discovery or external window subclassing.
OdysseyScrollbarGeometry OdysseyScrollbarArtwork::Geometry(ScrollBar^ bar)
{
    auto horizontal=dynamic_cast<OdysseyHScrollBar^>(bar);if(horizontal!=nullptr)horizontal->RefreshNativeGeometry();
    auto verticalControl=dynamic_cast<OdysseyVScrollBar^>(bar);if(verticalControl!=nullptr)verticalControl->RefreshNativeGeometry();
    OdysseyScrollbarGeometry result;result.Bounds=bar->ClientRectangle;
    bool vertical=dynamic_cast<VScrollBar^>(bar)!=nullptr;
    int length=vertical?result.Bounds.Height:result.Bounds.Width,thickness=vertical?result.Bounds.Width:result.Bounds.Height;
    int arrow=Math::Min(length/2,vertical?SystemInformation::VerticalScrollBarArrowHeight:SystemInformation::HorizontalScrollBarArrowWidth);
    int available=Math::Max(0,length-2*arrow),start=arrow,thumb=available;
    ScrollGeometry native;native.Size=60;
    if(bar->IsHandleCreated&&ScrollNative::GetScrollBarInfo(bar->Handle,-4,native)&&native.Arrow>0&&native.ThumbStart>=native.Arrow&&native.ThumbEnd>=native.ThumbStart)
    {arrow=Math::Max(0,Math::Min(length/2,native.Arrow));start=native.ThumbStart;thumb=Math::Max(0,native.ThumbEnd-native.ThumbStart);}
    else
    {
        long long range=(long long)bar->Maximum-bar->Minimum+1;
        int maximum=(int)Math::Max((long long)bar->Minimum,(long long)bar->Maximum-Math::Max(1,bar->LargeChange)+1);
        thumb=Math::Min(available,Math::Max(Math::Min(8,available),(int)(available*Math::Min((long long)bar->LargeChange,range)/Math::Max(1LL,range))));
        if(maximum>bar->Minimum)start=arrow+(int)(((long long)available-thumb)*(bar->Value-(long long)bar->Minimum)/(maximum-(long long)bar->Minimum));
    }
    result.FirstArrow=vertical?Rectangle(0,0,thickness,arrow):Rectangle(0,0,arrow,thickness);
    result.LastArrow=vertical?Rectangle(0,length-arrow,thickness,arrow):Rectangle(length-arrow,0,arrow,thickness);
    result.Track=vertical?Rectangle(0,arrow,thickness,Math::Max(0,length-2*arrow)):Rectangle(arrow,0,Math::Max(0,length-2*arrow),thickness);
    result.Thumb=vertical?Rectangle(0,start,thickness,thumb):Rectangle(start,0,thumb,thickness);
    return result;
}
void OdysseyScrollbarArtwork::PaintEmbedded(Control^ control,IntPtr target,bool clientCoordinates)
{
    if(control==nullptr||control->IsDisposed||!control->IsHandleCreated||target==IntPtr::Zero)return;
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
    OdysseyScrollbarBehavior(ScrollBar^ bar,Action<ScrollEventType,int>^ dispatch)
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
    ScrollBar^ bar_;Action<ScrollEventType,int>^ dispatch_;Timer^ timer_;bool dragging_,pressed_;int grab_,wheel_;ScrollEventType repeatType_;
    bool Vertical(){return dynamic_cast<VScrollBar^>(bar_)!=nullptr;}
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

static void DrawOwnedScrollbar(ScrollBar^ bar,Graphics^ g,bool dragging)
{
    auto geometry=OdysseyScrollbarArtwork::Geometry(bar);bool vertical=dynamic_cast<VScrollBar^>(bar)!=nullptr;
    g->Clear(bar->Parent==nullptr?OdysseyThemeManager::Palette->Panel:bar->Parent->BackColor);
    int maximum=(int)Math::Max((long long)bar->Minimum,(long long)bar->Maximum-Math::Max(1,bar->LargeChange)+1);
    OdysseyScrollbarArtwork::Draw(g,geometry.Bounds,vertical,vertical?geometry.FirstArrow.Height:geometry.FirstArrow.Width,
        vertical?geometry.Thumb.Top:geometry.Thumb.Left,vertical?geometry.Thumb.Height:geometry.Thumb.Width,bar->Enabled,dragging,bar->Value>bar->Minimum,bar->Value<maximum);
}

#define ODYSSEY_SCROLLBAR_IMPLEMENTATION(TYPE,BASE) \
TYPE::TYPE(){SetStyle(ControlStyles::UserPaint|ControlStyles::UserMouse|ControlStyles::AllPaintingInWmPaint|ControlStyles::OptimizedDoubleBuffer|ControlStyles::ResizeRedraw,true);DoubleBuffered=true;behavior_=gcnew OdysseyScrollbarBehavior(this,gcnew Action<ScrollEventType,int>(this,&TYPE::ScrollTo));} \
TYPE::~TYPE(){delete behavior_;behavior_=nullptr;} \
void TYPE::RefreshNativeGeometry(){ \
    if(refreshingGeometry_||!IsHandleCreated||ClientSize.Width<=0||ClientSize.Height<=0)return; \
    String^ key=Handle.ToInt64()+"/"+ClientSize.Width+"/"+ClientSize.Height+"/"+Minimum+"/"+Maximum+"/"+LargeChange+"/"+Value+"/"+Enabled; \
    if(key==geometryKey_)return;refreshingGeometry_=true;auto image=NonClientBuffer::Acquire(this,ClientSize);auto graphics=Graphics::FromImage(image);IntPtr dc=IntPtr::Zero; \
    try{dc=graphics->GetHdc();auto print=Message::Create(Handle,0x318,dc,IntPtr(4));DefWndProc(print);geometryKey_=key;} \
    finally{if(dc!=IntPtr::Zero)graphics->ReleaseHdc(dc);delete graphics;NonClientBuffer::Release(image);refreshingGeometry_=false;} \
} \
void TYPE::OnPaint(PaintEventArgs^ e){DrawOwnedScrollbar(this,e->Graphics,behavior_!=nullptr&&behavior_->Dragging);BASE::OnPaint(e);} \
void TYPE::ScrollTo(ScrollEventType type,int value){auto e=gcnew ScrollEventArgs(type,Value,value,dynamic_cast<VScrollBar^>(this)!=nullptr?ScrollOrientation::VerticalScroll:ScrollOrientation::HorizontalScroll);OnScroll(e);int maximum=(int)Math::Max((long long)Minimum,(long long)Maximum-Math::Max(1,LargeChange)+1);Value=Math::Max(Minimum,Math::Min(maximum,e->NewValue));Invalidate();} \
void TYPE::WndProc(Message% m){ \
    if(m.Msg==0xE0||m.Msg==0xE9||m.Msg==0xE6){if(m.Msg==0xE0)m.LParam=IntPtr::Zero;else if(m.Msg==0xE9)m.WParam=IntPtr::Zero;else m.Msg=0xE2;BASE::WndProc(m);geometryKey_=nullptr;Invalidate();return;} \
    if(!Enabled&&(m.Msg==0x100||m.Msg==0x101||m.Msg==0x201||m.Msg==0x202||m.Msg==0x203||m.Msg==0x20A)){m.Result=IntPtr::Zero;return;} \
    if(behavior_!=nullptr&&Enabled){int x=(short)(m.LParam.ToInt64()&0xffff),y=(short)((m.LParam.ToInt64()>>16)&0xffff); \
        if(m.Msg==0x201||m.Msg==0x203){Focus();OnMouseDown(gcnew MouseEventArgs(System::Windows::Forms::MouseButtons::Left,m.Msg==0x203?2:1,x,y,0));m.Result=IntPtr::Zero;return;} \
        if(m.Msg==0x200){OnMouseMove(gcnew MouseEventArgs((m.WParam.ToInt64()&1)!=0?System::Windows::Forms::MouseButtons::Left:System::Windows::Forms::MouseButtons::None,0,x,y,0));m.Result=IntPtr::Zero;return;} \
        if(m.Msg==0x202){OnMouseUp(gcnew MouseEventArgs(System::Windows::Forms::MouseButtons::Left,1,x,y,0));m.Result=IntPtr::Zero;return;} \
        if(m.Msg==0x100){auto e=gcnew KeyEventArgs((Keys)m.WParam.ToInt32());OnKeyDown(e);if(e->Handled||behavior_->Key(e->KeyCode)){m.Result=IntPtr::Zero;return;}} \
        if(m.Msg==0x101){OnKeyUp(gcnew KeyEventArgs((Keys)m.WParam.ToInt32()));m.Result=IntPtr::Zero;return;} \
        if(m.Msg==0x20A){int delta=(short)((m.WParam.ToInt64()>>16)&0xffff);auto point=PointToClient(Point(x,y));auto e=gcnew HandledMouseEventArgs(System::Windows::Forms::MouseButtons::None,0,point.X,point.Y,delta);Control::OnMouseWheel(e);if(!e->Handled)behavior_->Wheel(delta);m.Result=IntPtr::Zero;return;} \
    } \
    if(m.Msg==0x14){m.Result=IntPtr(1);return;}BASE::WndProc(m);}
ODYSSEY_SCROLLBAR_IMPLEMENTATION(OdysseyHScrollBar,HScrollBar)
ODYSSEY_SCROLLBAR_IMPLEMENTATION(OdysseyVScrollBar,VScrollBar)
#undef ODYSSEY_SCROLLBAR_IMPLEMENTATION
}}
