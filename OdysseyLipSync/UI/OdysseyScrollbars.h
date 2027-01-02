#pragma once
using namespace System;
using namespace System::Drawing;
using namespace System::Windows::Forms;
namespace OdysseyLipSync { namespace UI {
/// <summary>Component hit rectangles shared by drawing and pointer handling.</summary>
public value struct OdysseyScrollbarGeometry
{
    System::Drawing::Rectangle Bounds,FirstArrow,Track,Thumb,LastArrow;
};
ref class NativeNonClientBuffer;
ref class OdysseyScrollBar;
/// <summary>A single buffered nonclient paint owned by the derived control.</summary>
public ref class OdysseyNonClientSurface sealed
{
public:
    OdysseyNonClientSurface(Control^ control);
    ~OdysseyNonClientSurface();
    property IntPtr Hdc {IntPtr get();}
    property Drawing::Graphics^ Graphics {Drawing::Graphics^ get();}
    property System::Drawing::Rectangle Bounds {System::Drawing::Rectangle get(){return bounds_;}}
    property System::Drawing::Rectangle ClientBounds {System::Drawing::Rectangle get(){return client_;}}
    void Commit();
    static void Invalidate(Control^ control);
private:
    Control^ control_;NativeNonClientBuffer^ buffer_;Drawing::Graphics^ graphics_;IntPtr hdc_;
    System::Drawing::Rectangle bounds_,client_;
    void ReleaseNative();
};
/// <summary>Transparent artwork composed inside the owning control's paint buffer.</summary>
public ref class OdysseyScrollbarArtwork abstract sealed
{
public:
    static void Install();
    static void Attach(Control^ control);
    static OdysseyScrollbarGeometry Geometry(OdysseyScrollBar^ control);
    static void PaintEmbedded(Control^ control,IntPtr target,bool clientCoordinates);
    static void Draw(Graphics^ graphics, System::Drawing::Rectangle bounds, bool vertical, int arrowLength,
        int thumbStart, int thumbLength, bool enabled, bool dragging, bool firstEnabled, bool lastEnabled);
};
ref class OdysseyScrollbarBehavior;
/// <summary>Control-owned scrollbar; no SCROLLBAR window, native skin or animation.</summary>
public ref class OdysseyScrollBar : Control
{
public:
    OdysseyScrollBar(bool vertical);
    ~OdysseyScrollBar();
    property int Minimum {int get(){return minimum_;}void set(int value);}
    property int Maximum {int get(){return maximum_;}void set(int value);}
    property int SmallChange {int get(){return Math::Min(small_,LargeChange);}void set(int value);}
    property int LargeChange {int get(){return (int)Math::Min((long long)large_,(long long)maximum_-minimum_+1);}void set(int value);}
    property int Value {int get(){return value_;}void set(int value);}
    property bool Vertical {bool get(){return vertical_;}}
    property int ReachableMaximum {int get(){return (int)Math::Max((long long)minimum_,(long long)maximum_-Math::Max(1,LargeChange)+1);}}
    event ScrollEventHandler^ Scroll;
    event EventHandler^ ValueChanged;
    void SetRange(int minimum,int maximum,int page,int value);
protected:
    virtual void OnPaint(PaintEventArgs^ e) override;
    virtual void WndProc(Message% m) override;
    virtual bool IsInputKey(Keys key) override;
    virtual void OnTabStopChanged(EventArgs^ e) override;
private:
    OdysseyScrollbarBehavior^ behavior_;
    int minimum_,maximum_,small_,large_,value_;bool vertical_;
    void ScrollTo(ScrollEventType type,int value);
};
public ref class OdysseyHScrollBar : OdysseyScrollBar
{
public:
    OdysseyHScrollBar():OdysseyScrollBar(false){}
};
public ref class OdysseyVScrollBar : OdysseyScrollBar
{
public:
    OdysseyVScrollBar():OdysseyScrollBar(true){}
};
/// <summary>Native content is clipped to its client viewport; only custom bars are exposed.</summary>
public ref class OdysseyScrollHost : UserControl
{
public:
    OdysseyScrollHost(Control^ content);
    ~OdysseyScrollHost();
    static Control^ Wrap(Control^ content);
    static OdysseyScrollHost^ Find(Control^ content);
    static void Notify(Control^ content);
    static void PrepareContentWindowPosition(Control^ content,Message% message);
    static bool HandleWheel(Control^ content,Message% message);
    property Control^ Content {Control^ get(){return content_;}}
    property OdysseyHScrollBar^ HorizontalBar {OdysseyHScrollBar^ get(){return horizontal_;}}
    property OdysseyVScrollBar^ VerticalBar {OdysseyVScrollBar^ get(){return vertical_;}}
internal:
    property int PreviewBarWidth;
public:
    property bool ShowVerticalBar {bool get(){return showVerticalBar_;} void set(bool value);}
    property System::Drawing::Rectangle ViewportBounds {System::Drawing::Rectangle get();}
    event EventHandler^ ViewportChanged;
    void SyncFromContent();
    void BeginContentUpdate();
    void EndContentUpdate();
protected:
    virtual void OnHandleCreated(EventArgs^ e) override;
    virtual void OnLayout(LayoutEventArgs^ e) override;
    virtual void OnVisibleChanged(EventArgs^ e) override;
    virtual void OnPaint(PaintEventArgs^ e) override;
private:
    Control^ content_;Panel^ viewport_;OdysseyHScrollBar^ horizontal_;OdysseyVScrollBar^ vertical_;
    bool arranging_,scheduled_,scrolling_,showVerticalBar_;int lastX_,lastY_,edge_,wheelX_,wheelY_;
    int contentUpdateDepth_;IntPtr contentUpdateWindow_;
    void Schedule();
    void ContentChanged(Object^ sender,EventArgs^ e);
    void ContentInvalidated(Object^ sender,InvalidateEventArgs^ e);
    void Scrolled(Object^ sender,ScrollEventArgs^ e);
};
}}
