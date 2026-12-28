#pragma once
using namespace System;
using namespace System::Drawing;
using namespace System::Windows::Forms;
namespace OdysseyLipSync { namespace UI {
/// <summary>Transparent component artwork shared by the derived layout controls.</summary>
public ref class OdysseyLayoutArtwork abstract sealed
{
public:
    static void Attach(Control^ control);
    static void ApplyColors(Control^ control);
    static void Frame(Graphics^ graphics,System::Drawing::Rectangle bounds,String^ kind,String^ state);
    static void Splitter(Graphics^ graphics,System::Drawing::Rectangle bounds,bool vertical,String^ state);
    static void Separator(Graphics^ graphics,System::Drawing::Rectangle bounds,bool vertical,bool enabled);
    static void Progress(Graphics^ graphics,System::Drawing::Rectangle bounds,bool vertical,bool enabled,int minimum,int maximum,int value,bool marquee,double phase,bool reverse);
};
ref class LayoutHoverTracker;

/// <summary>Layout containers paint from a retained buffer while native layout stays live.</summary>
public ref class OdysseyFlowLayoutPanel : FlowLayoutPanel
{
public: OdysseyFlowLayoutPanel(){SetStyle(ControlStyles::AllPaintingInWmPaint|ControlStyles::OptimizedDoubleBuffer|ControlStyles::ResizeRedraw,true);}
protected:
    virtual void WndProc(Message% message) override;
    virtual void OnScroll(ScrollEventArgs^ e) override;
private:
    bool paintingScrollbars_;
};
public ref class OdysseyTableLayoutPanel : TableLayoutPanel
{
public: OdysseyTableLayoutPanel(){SetStyle(ControlStyles::AllPaintingInWmPaint|ControlStyles::OptimizedDoubleBuffer|ControlStyles::ResizeRedraw,true);}
protected:
    virtual void WndProc(Message% message) override;
    virtual void OnScroll(ScrollEventArgs^ e) override;
private:
    bool paintingScrollbars_;
};

public ref class OdysseyGroupBox : GroupBox
{
public:
    OdysseyGroupBox();
    ~OdysseyGroupBox();
protected:
    virtual void OnPaint(PaintEventArgs^ e) override;
    virtual void OnEnabledChanged(EventArgs^ e) override;
    virtual void OnEnter(EventArgs^ e) override;
    virtual void OnLeave(EventArgs^ e) override;
    virtual void OnTextChanged(EventArgs^ e) override;
    virtual void OnFontChanged(EventArgs^ e) override;
private:
    LayoutHoverTracker^ hover_;
};

public ref class OdysseyPanel : Panel
{
public:
    OdysseyPanel();
    ~OdysseyPanel();
    property bool ShowFrame { bool get(){return showFrame_;} void set(bool value){showFrame_=value;Invalidate();} }
protected:
    virtual property System::Windows::Forms::CreateParams^ CreateParams { System::Windows::Forms::CreateParams^ get() override; }
    virtual void OnPaint(PaintEventArgs^ e) override;
    virtual void OnEnabledChanged(EventArgs^ e) override;
    virtual void OnEnter(EventArgs^ e) override;
    virtual void OnLeave(EventArgs^ e) override;
    virtual void WndProc(Message% message) override;
    virtual void OnScroll(ScrollEventArgs^ e) override;
private:
    bool showFrame_,paintingScrollbars_;
    LayoutHoverTracker^ hover_;
};

/// <summary>The supplied divider occupies the native splitter's exact drag rectangle.</summary>
public ref class OdysseySplitContainer : SplitContainer
{
public:
    OdysseySplitContainer();
    property System::Drawing::Rectangle SplitterHitBounds { System::Drawing::Rectangle get(){return SplitterRectangle;} }
protected:
    virtual void OnPaint(PaintEventArgs^ e) override;
    virtual void OnMouseMove(MouseEventArgs^ e) override;
    virtual void OnMouseDown(MouseEventArgs^ e) override;
    virtual void OnMouseUp(MouseEventArgs^ e) override;
    virtual void OnMouseLeave(EventArgs^ e) override;
    virtual void OnMouseCaptureChanged(EventArgs^ e) override;
    virtual void OnEnabledChanged(EventArgs^ e) override;
    virtual void OnGotFocus(EventArgs^ e) override;
    virtual void OnLostFocus(EventArgs^ e) override;
private:
    bool hot_,dragging_;
};

public ref class OdysseySplitter : System::Windows::Forms::Splitter
{
public:
    OdysseySplitter();
    property System::Drawing::Rectangle SplitterHitBounds { System::Drawing::Rectangle get(){return ClientRectangle;} }
protected:
    virtual void OnPaint(PaintEventArgs^ e) override;
    virtual void OnMouseDown(MouseEventArgs^ e) override;
    virtual void OnMouseUp(MouseEventArgs^ e) override;
    virtual void OnMouseEnter(EventArgs^ e) override;
    virtual void OnMouseLeave(EventArgs^ e) override;
    virtual void OnMouseCaptureChanged(EventArgs^ e) override;
    virtual void OnEnabledChanged(EventArgs^ e) override;
private:
    bool hot_,dragging_;
};

/// <summary>Retains ProgressBar range/stepping semantics with a single buffered paint path.</summary>
public ref class OdysseyProgressBar : ProgressBar
{
public:
    OdysseyProgressBar();
    ~OdysseyProgressBar();
    property bool Vertical { bool get(){return vertical_;} void set(bool value); }
protected:
    virtual property System::Windows::Forms::CreateParams^ CreateParams { System::Windows::Forms::CreateParams^ get() override; }
    virtual void WndProc(Message% message) override;
    virtual void OnPaint(PaintEventArgs^ e) override;
    virtual void OnHandleCreated(EventArgs^ e) override;
    virtual void OnHandleDestroyed(EventArgs^ e) override;
    virtual void OnVisibleChanged(EventArgs^ e) override;
    virtual void OnEnabledChanged(EventArgs^ e) override;
    virtual void OnRightToLeftChanged(EventArgs^ e) override;
private:
    Timer^ timer_;
    System::Diagnostics::Stopwatch^ clock_;
    bool vertical_;
    double phase_;
    void UpdateAnimation();
    void Animate(Object^ sender,EventArgs^ e);
};

/// <summary>A real OdysseyProgressBar hosted by a ToolStrip, including status strips.</summary>
public ref class OdysseyToolStripProgressBar : ToolStripControlHost
{
public:
    OdysseyToolStripProgressBar();
    property OdysseyProgressBar^ ProgressBar { OdysseyProgressBar^ get(){return safe_cast<OdysseyProgressBar^>(Control);} }
    property int Minimum { int get(){return ProgressBar->Minimum;} void set(int value){ProgressBar->Minimum=value;} }
    property int Maximum { int get(){return ProgressBar->Maximum;} void set(int value){ProgressBar->Maximum=value;} }
    property int Value { int get(){return ProgressBar->Value;} void set(int value){ProgressBar->Value=value;} }
    property int Step { int get(){return ProgressBar->Step;} void set(int value){ProgressBar->Step=value;} }
    property ProgressBarStyle Style { ProgressBarStyle get(){return ProgressBar->Style;} void set(ProgressBarStyle value){ProgressBar->Style=value;} }
    property int MarqueeAnimationSpeed { int get(){return ProgressBar->MarqueeAnimationSpeed;} void set(int value){ProgressBar->MarqueeAnimationSpeed=value;} }
    property bool RightToLeftLayout { bool get(){return ProgressBar->RightToLeftLayout;} void set(bool value){ProgressBar->RightToLeftLayout=value;} }
    void Increment(int value){ProgressBar->Increment(value);}
    void PerformStep(){ProgressBar->PerformStep();}
};

public ref class OdysseySeparator : Control
{
public:
    OdysseySeparator();
    property bool Vertical { bool get(){return vertical_;} void set(bool value){vertical_=value;Invalidate();} }
protected:
    virtual void OnPaint(PaintEventArgs^ e) override;
private:
    bool vertical_;
};
}}
