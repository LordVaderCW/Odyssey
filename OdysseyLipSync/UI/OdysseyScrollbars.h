#pragma once
using namespace System;
using namespace System::Drawing;
using namespace System::Windows::Forms;
namespace OdysseyLipSync { namespace UI {
/// <summary>Native component hit rectangles shared by drawing and pointer handling.</summary>
public value struct OdysseyScrollbarGeometry
{
    System::Drawing::Rectangle Bounds,FirstArrow,Track,Thumb,LastArrow;
};
ref class NativeNonClientBuffer;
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
    static OdysseyScrollbarGeometry Geometry(ScrollBar^ control);
    static void PaintEmbedded(Control^ control,IntPtr target,bool clientCoordinates);
    static void Draw(Graphics^ graphics, System::Drawing::Rectangle bounds, bool vertical, int arrowLength,
        int thumbStart, int thumbLength, bool enabled, bool dragging, bool firstEnabled, bool lastEnabled);
};
ref class OdysseyScrollbarBehavior;
public ref class OdysseyHScrollBar : HScrollBar
{
public:
    OdysseyHScrollBar();
    ~OdysseyHScrollBar();
internal:
    void RefreshNativeGeometry();
protected:
    virtual void OnPaint(PaintEventArgs^ e) override;
    virtual void WndProc(Message% m) override;
private:
    OdysseyScrollbarBehavior^ behavior_;
    String^ geometryKey_;bool refreshingGeometry_;
    void ScrollTo(ScrollEventType type,int value);
};
public ref class OdysseyVScrollBar : VScrollBar
{
public:
    OdysseyVScrollBar();
    ~OdysseyVScrollBar();
internal:
    void RefreshNativeGeometry();
protected:
    virtual void OnPaint(PaintEventArgs^ e) override;
    virtual void WndProc(Message% m) override;
private:
    OdysseyScrollbarBehavior^ behavior_;
    String^ geometryKey_;bool refreshingGeometry_;
    void ScrollTo(ScrollEventType type,int value);
};
}}
