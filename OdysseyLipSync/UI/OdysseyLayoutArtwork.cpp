#include "OdysseyLayoutArtwork.h"
#include "OdysseyUI.h"
#include "OdysseyScrollbars.h"
#include "OdysseyArtworkRenderer.h"


namespace OdysseyLipSync { namespace UI {
static void LayoutPart(Graphics^ g,Image^ image,System::Drawing::Rectangle source,System::Drawing::Rectangle target)
{
    if(target.Width>0&&target.Height>0)OdysseyArtworkRenderer::DrawImage(g,image,target,source);
}
// Fixed corners keep the supplied outlines crisp at real control sizes.
static void LayoutNine(Graphics^ g,Image^ image,System::Drawing::Rectangle source,System::Drawing::Rectangle target,int corner,int edge,bool frameOnly)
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
        LayoutPart(g,image,System::Drawing::Rectangle(sx,sy,sw,sh),System::Drawing::Rectangle(dx,dy,col==1?target.Width-2*edge:edge,row==1?target.Height-2*edge:edge));
    }
}
void OdysseyLayoutArtwork::Frame(Graphics^ g,System::Drawing::Rectangle bounds,String^ kind,String^ state)
{
    if(bounds.Width<2||bounds.Height<2)return;
    auto image=OdysseyIconRegistry::GetLayoutComponent(kind=="GroupBox"?"GroupBoxes":"Panels",kind+"_"+state);

    LayoutNine(g,image,kind=="GroupBox"?System::Drawing::Rectangle(14,37,228,194):Rectangle(14,25,228,206),bounds,10,4,true);
}
void OdysseyLayoutArtwork::Splitter(Graphics^ g,System::Drawing::Rectangle bounds,bool vertical,String^ state)
{
    if(bounds.Width<=0||bounds.Height<=0)return;
    // Keep the native splitter hit area; only its visible grip is shortened.
    int extent=static_cast<int>(Math::Round(100*(vertical?g->DpiY:g->DpiX)/96.0));
    if(vertical){int height=Math::Min(bounds.Height,extent);bounds.Y+=(bounds.Height-height)/2;bounds.Height=height;}
    else{int width=Math::Min(bounds.Width,extent);bounds.X+=(bounds.Width-width)/2;bounds.Width=width;}
    auto image=OdysseyIconRegistry::GetLayoutComponent("Splitters","Splitter"+(vertical?"Vertical":"Horizontal")+"_"+state);
    int length=vertical?bounds.Height:bounds.Width;
    // Five slices preserve both end caps and the centered grip without repeating it.
    int cap=Math::Min(3,length/2),grip=Math::Min(36,Math::Max(0,length-2*cap));
    int stretch=(length-2*cap-grip)/2;
    array<int>^ src=gcnew array<int>{16,22,102,154,234,240};
    array<int>^ dst=gcnew array<int>{0,cap,cap+stretch,cap+stretch+grip,length-cap,length};
    for(int i=0;i<5;++i)
    {
        System::Drawing::Rectangle source=vertical?System::Drawing::Rectangle(118,src[i],20,src[i+1]-src[i]):Rectangle(src[i],118,src[i+1]-src[i],20);
        System::Drawing::Rectangle target=vertical?System::Drawing::Rectangle(bounds.X,bounds.Y+dst[i],bounds.Width,dst[i+1]-dst[i]):Rectangle(bounds.X+dst[i],bounds.Y,dst[i+1]-dst[i],bounds.Height);
        LayoutPart(g,image,source,target);
    }
}
void OdysseyLayoutArtwork::Separator(Graphics^ g,System::Drawing::Rectangle bounds,bool vertical,bool enabled)
{
    auto image=OdysseyIconRegistry::GetLayoutComponent("Separators","Separator"+(vertical?"Vertical":"Horizontal")+(enabled?"_Enabled":"_Disabled"));
    System::Drawing::Rectangle target=vertical?System::Drawing::Rectangle(bounds.X+bounds.Width/2-1,bounds.Y,2,bounds.Height):Rectangle(bounds.X,bounds.Y+bounds.Height/2-1,bounds.Width,2);
    LayoutPart(g,image,vertical?System::Drawing::Rectangle(126,16,4,224):Rectangle(16,126,224,4),target);
}
void OdysseyLayoutArtwork::Progress(Graphics^ g,System::Drawing::Rectangle bounds,bool vertical,bool enabled,int minimum,int maximum,int value,bool marquee,double phase,bool reverse)
{
    if(bounds.Width<3||bounds.Height<3)return;
    String^ direction=vertical?"Vertical":"Horizontal",^state=enabled?"_Enabled":"_Disabled";
    auto track=OdysseyIconRegistry::GetLayoutComponent("ProgressTracks","ProgressTrack"+direction+state);

    LayoutNine(g,track,vertical?System::Drawing::Rectangle(114,16,28,224):Rectangle(16,114,224,28),bounds,6,3,false);
    System::Drawing::Rectangle inner=System::Drawing::Rectangle::Inflate(bounds,-4,-4);
    if(inner.Width<=0||inner.Height<=0)return;
    int length=vertical?inner.Height:inner.Width;
    double fraction=maximum<=minimum?0:Math::Max(0.0,Math::Min(1.0,(static_cast<double>(value)-minimum)/(static_cast<double>(maximum)-minimum)));
    int fill=marquee?Math::Max(1,static_cast<int>(length*.30)):static_cast<int>(Math::Round(length*fraction));
    if(fill<=0)return;
    phase=Math::Max(0.0,Math::Min(1.0,phase));
    int offset=marquee?static_cast<int>((length-fill)*phase):0;
    if(vertical!=reverse)offset=length-fill-offset;
    System::Drawing::Rectangle target=vertical?System::Drawing::Rectangle(inner.X,inner.Y+offset,inner.Width,fill):Rectangle(inner.X+offset,inner.Y,fill,inner.Height);
    auto image=OdysseyIconRegistry::GetLayoutComponent(marquee?"ProgressIndicators":"ProgressFills",(marquee?"ProgressIndicator":"ProgressFill")+direction+state);
    System::Drawing::Rectangle source=marquee?(vertical?System::Drawing::Rectangle(119,96,18,64):Rectangle(96,119,64,18)):(vertical?System::Drawing::Rectangle(119,20,18,216):Rectangle(20,119,216,18));
    LayoutNine(g,image,source,target,3,Math::Min(2,fill/2),false);
}

// Hover belongs to the containing control even when the pointer crosses a child.
// Each derived control owns its tracker; there is no global window hook or registry.
ref class LayoutHoverTracker sealed
{
public:
    LayoutHoverTracker(Control^ owner){owner_=owner;Watch(owner,true);}
    ~LayoutHoverTracker(){if(owner_!=nullptr){Watch(owner_,false);owner_=nullptr;}}
private:
    Control^ owner_;
    void Watch(Control^ node,bool add)
    {
        if(add)
        {
            node->MouseEnter+=gcnew EventHandler(this,&LayoutHoverTracker::Changed);
            node->MouseLeave+=gcnew EventHandler(this,&LayoutHoverTracker::Changed);
            node->ControlAdded+=gcnew ControlEventHandler(this,&LayoutHoverTracker::Added);
            node->ControlRemoved+=gcnew ControlEventHandler(this,&LayoutHoverTracker::Removed);
        }
        else
        {
            node->MouseEnter-=gcnew EventHandler(this,&LayoutHoverTracker::Changed);
            node->MouseLeave-=gcnew EventHandler(this,&LayoutHoverTracker::Changed);
            node->ControlAdded-=gcnew ControlEventHandler(this,&LayoutHoverTracker::Added);
            node->ControlRemoved-=gcnew ControlEventHandler(this,&LayoutHoverTracker::Removed);
        }
        for each(Control^ child in node->Controls)Watch(child,add);
    }
    void Changed(Object^,EventArgs^){if(owner_!=nullptr&&!owner_->IsDisposed)owner_->Invalidate();}
    void Added(Object^,ControlEventArgs^ e){Watch(e->Control,true);}
    void Removed(Object^,ControlEventArgs^ e){Watch(e->Control,false);}
};
static String^ LayoutState(Control^ control)
{
    return !control->Enabled?"Disabled":control->ContainsFocus?"Focused":
        control->ClientRectangle.Contains(control->PointToClient(Control::MousePosition))?"Hovered":"Enabled";
}
OdysseyGroupBox::OdysseyGroupBox()
{
    SetStyle(ControlStyles::UserPaint|ControlStyles::AllPaintingInWmPaint|ControlStyles::OptimizedDoubleBuffer|
        ControlStyles::ResizeRedraw|ControlStyles::SupportsTransparentBackColor,true);
    BackColor=Color::Transparent;
    hover_=gcnew LayoutHoverTracker(this);
}
OdysseyGroupBox::~OdysseyGroupBox(){delete hover_;hover_=nullptr;}
void OdysseyGroupBox::OnPaint(PaintEventArgs^ e)
{
    System::Drawing::Rectangle bounds=ClientRectangle;
    int titleHeight=Font->Height;
    bounds.Y+=titleHeight/2;bounds.Height-=titleHeight/2;
    int width=Math::Min(Math::Max(0,Width-20),TextRenderer::MeasureText(Text,Font).Width);
    System::Drawing::Rectangle caption(RightToLeft==System::Windows::Forms::RightToLeft::Yes?Width-width-10:10,0,width,titleHeight+2);
    auto saved=e->Graphics->Save();
    if(Text->Length>0)e->Graphics->ExcludeClip(System::Drawing::Rectangle::Inflate(caption,3,0));
    OdysseyLayoutArtwork::Frame(e->Graphics,bounds,"GroupBox",LayoutState(this));
    e->Graphics->Restore(saved);
    TextFormatFlags flags=TextFormatFlags::EndEllipsis|
        (RightToLeft==System::Windows::Forms::RightToLeft::Yes?TextFormatFlags::Right|TextFormatFlags::RightToLeft:TextFormatFlags::Left);
    if(!ShowKeyboardCues)flags=flags|TextFormatFlags::HidePrefix;
    TextRenderer::DrawText(e->Graphics,Text,Font,caption,Enabled?ForeColor:OdysseyThemeManager::Palette->DisabledText,flags);
    // Raise client Paint handlers without drawing the stock GroupBox a second time.
    Control::OnPaint(e);
}
void OdysseyGroupBox::OnEnabledChanged(EventArgs^ e){GroupBox::OnEnabledChanged(e);Invalidate();}
void OdysseyGroupBox::OnEnter(EventArgs^ e){GroupBox::OnEnter(e);Invalidate();}
void OdysseyGroupBox::OnLeave(EventArgs^ e){GroupBox::OnLeave(e);Invalidate();}
void OdysseyGroupBox::OnTextChanged(EventArgs^ e){GroupBox::OnTextChanged(e);Invalidate();}
void OdysseyGroupBox::OnFontChanged(EventArgs^ e){GroupBox::OnFontChanged(e);Invalidate();}

OdysseyPanel::OdysseyPanel()
{
    SetStyle(ControlStyles::UserPaint|ControlStyles::AllPaintingInWmPaint|ControlStyles::OptimizedDoubleBuffer|
        ControlStyles::ResizeRedraw|ControlStyles::SupportsTransparentBackColor,true);
    BackColor=Color::Transparent;
}
OdysseyPanel::~OdysseyPanel(){delete hover_;hover_=nullptr;}
System::Windows::Forms::CreateParams^ OdysseyPanel::CreateParams::get()
{
    auto parameters=Panel::CreateParams;
    // BorderStyle still supplies normal layout metrics, but the custom frame owns paint.
    parameters->Style&=~0x00800000;parameters->ExStyle&=~0x00000200;
    return parameters;
}
void OdysseyPanel::OnPaint(PaintEventArgs^ e)
{
    if(showFrame_||dynamic_cast<String^>(Tag)=="artwork-panel"||BorderStyle!=System::Windows::Forms::BorderStyle::None)
    {
        if(hover_==nullptr)hover_=gcnew LayoutHoverTracker(this);
        OdysseyLayoutArtwork::Frame(e->Graphics,ClientRectangle,"Panel",LayoutState(this));
    }
    Panel::OnPaint(e);
}
void OdysseyPanel::OnEnabledChanged(EventArgs^ e){Panel::OnEnabledChanged(e);Invalidate();}
void OdysseyPanel::OnEnter(EventArgs^ e){Panel::OnEnter(e);Invalidate();}
void OdysseyPanel::OnLeave(EventArgs^ e){Panel::OnLeave(e);Invalidate();}

// Scrollable containers keep the native scroll ranges, hit testing and child
// layout. Their non-client artwork is committed once from their owned buffer.
#define ODYSSEY_LAYOUT_SCROLLBARS(TYPE,BASE) \
void TYPE::WndProc(Message% m) \
{ \
    int message=m.Msg; \
    if(message==0x46||message==0x7C)OdysseyScrollHost::PrepareContentWindowPosition(this,m); \
    if(message==0x85&&OdysseyScrollHost::Find(this)!=nullptr) \
    {OdysseyScrollHost::Notify(this);m.Result=IntPtr::Zero;return;} \
    if(message==0x85&&!paintingScrollbars_&&IsHandleCreated&&(HorizontalScroll->Visible||VerticalScroll->Visible)) \
    { \
        paintingScrollbars_=true;OdysseyNonClientSurface^ surface=nullptr; \
        try \
        { \
            surface=gcnew OdysseyNonClientSurface(this); \
            Message native=Message::Create(Handle,0x317,surface->Hdc,IntPtr(2)); \
            BASE::WndProc(native); \
            OdysseyScrollbarArtwork::PaintEmbedded(this,surface->Hdc,false); \
            surface->Commit();m.Result=IntPtr::Zero; \
        } \
        finally{delete surface;paintingScrollbars_=false;} \
        return; \
    } \
    BASE::WndProc(m); \
    if(message==0x317&&m.WParam!=IntPtr::Zero&&!paintingScrollbars_&&(m.LParam.ToInt64()&2)!=0&&(HorizontalScroll->Visible||VerticalScroll->Visible)) \
        OdysseyScrollbarArtwork::PaintEmbedded(this,m.WParam,false); \
    if((HorizontalScroll->Visible||VerticalScroll->Visible)&&(message==0x114||message==0x115||message==0x20A||message==0x20E||message==0x5||message==0xA||message==0xA0||message==0x2A2)) \
        OdysseyNonClientSurface::Invalidate(this); \
} \
void TYPE::OnScroll(ScrollEventArgs^ e){BASE::OnScroll(e);OdysseyNonClientSurface::Invalidate(this);}
ODYSSEY_LAYOUT_SCROLLBARS(OdysseyPanel,Panel)
ODYSSEY_LAYOUT_SCROLLBARS(OdysseyFlowLayoutPanel,FlowLayoutPanel)
ODYSSEY_LAYOUT_SCROLLBARS(OdysseyTableLayoutPanel,TableLayoutPanel)
#undef ODYSSEY_LAYOUT_SCROLLBARS

OdysseySplitContainer::OdysseySplitContainer()
{
    SetStyle(ControlStyles::UserPaint|ControlStyles::AllPaintingInWmPaint|ControlStyles::OptimizedDoubleBuffer|ControlStyles::ResizeRedraw,true);
}
void OdysseySplitContainer::OnPaint(PaintEventArgs^ e)
{
    SplitContainer::OnPaint(e);
    if(Panel1Collapsed||Panel2Collapsed)return;
    String^ state=!Enabled||IsSplitterFixed?"Disabled":dragging_?"Dragging":Focused?"Focused":hot_?"Hovered":"Enabled";
    OdysseyLayoutArtwork::Splitter(e->Graphics,SplitterRectangle,Orientation==System::Windows::Forms::Orientation::Vertical,state);
}
void OdysseySplitContainer::OnMouseMove(MouseEventArgs^ e)
{
    bool hot=SplitterRectangle.Contains(e->Location);
    if(hot_!=hot){hot_=hot;Invalidate(SplitterRectangle);}
    SplitContainer::OnMouseMove(e);
}
void OdysseySplitContainer::OnMouseDown(MouseEventArgs^ e)
{
    if(Enabled&&!IsSplitterFixed&&e->Button==System::Windows::Forms::MouseButtons::Left&&SplitterRectangle.Contains(e->Location))
    {dragging_=true;Invalidate(SplitterRectangle);}
    SplitContainer::OnMouseDown(e);
}
void OdysseySplitContainer::OnMouseUp(MouseEventArgs^ e)
{
    SplitContainer::OnMouseUp(e);dragging_=false;Invalidate(SplitterRectangle);
}
void OdysseySplitContainer::OnMouseLeave(EventArgs^ e){SplitContainer::OnMouseLeave(e);hot_=false;Invalidate(SplitterRectangle);}
void OdysseySplitContainer::OnMouseCaptureChanged(EventArgs^ e)
{
    SplitContainer::OnMouseCaptureChanged(e);if(!Capture){dragging_=false;Invalidate(SplitterRectangle);}
}
void OdysseySplitContainer::OnEnabledChanged(EventArgs^ e){SplitContainer::OnEnabledChanged(e);Invalidate(SplitterRectangle);}
void OdysseySplitContainer::OnGotFocus(EventArgs^ e){SplitContainer::OnGotFocus(e);Invalidate(SplitterRectangle);}
void OdysseySplitContainer::OnLostFocus(EventArgs^ e){SplitContainer::OnLostFocus(e);Invalidate(SplitterRectangle);}

OdysseySplitter::OdysseySplitter()
{
    SetStyle(ControlStyles::UserPaint|ControlStyles::AllPaintingInWmPaint|ControlStyles::OptimizedDoubleBuffer|ControlStyles::ResizeRedraw,true);
}
void OdysseySplitter::OnPaint(PaintEventArgs^ e)
{
    String^ state=!Enabled?"Disabled":dragging_?"Dragging":Focused?"Focused":hot_?"Hovered":"Enabled";
    OdysseyLayoutArtwork::Splitter(e->Graphics,ClientRectangle,Dock==DockStyle::Left||Dock==DockStyle::Right,state);
    Control::OnPaint(e);
}
void OdysseySplitter::OnMouseDown(MouseEventArgs^ e)
{
    if(Enabled&&e->Button==System::Windows::Forms::MouseButtons::Left&&ClientRectangle.Contains(e->Location)){dragging_=true;Invalidate();}
    System::Windows::Forms::Splitter::OnMouseDown(e);
}
void OdysseySplitter::OnMouseUp(MouseEventArgs^ e){System::Windows::Forms::Splitter::OnMouseUp(e);dragging_=false;Invalidate();}
void OdysseySplitter::OnMouseEnter(EventArgs^ e){System::Windows::Forms::Splitter::OnMouseEnter(e);hot_=true;Invalidate();}
void OdysseySplitter::OnMouseLeave(EventArgs^ e){System::Windows::Forms::Splitter::OnMouseLeave(e);hot_=false;Invalidate();}
void OdysseySplitter::OnMouseCaptureChanged(EventArgs^ e)
{
    System::Windows::Forms::Splitter::OnMouseCaptureChanged(e);if(!Capture){dragging_=false;Invalidate();}
}
void OdysseySplitter::OnEnabledChanged(EventArgs^ e){System::Windows::Forms::Splitter::OnEnabledChanged(e);Invalidate();}

OdysseyProgressBar::OdysseyProgressBar()
{
    SetStyle(ControlStyles::UserPaint|ControlStyles::AllPaintingInWmPaint|ControlStyles::OptimizedDoubleBuffer|
        ControlStyles::ResizeRedraw|ControlStyles::SupportsTransparentBackColor,true);
    BackColor=Color::Transparent;
    timer_=gcnew Timer();timer_->Interval=16;timer_->Tick+=gcnew EventHandler(this,&OdysseyProgressBar::Animate);
    clock_=gcnew System::Diagnostics::Stopwatch();
}
OdysseyProgressBar::~OdysseyProgressBar()
{
    if(timer_!=nullptr){timer_->Stop();delete timer_;timer_=nullptr;}
    if(clock_!=nullptr)clock_->Stop();
}
void OdysseyProgressBar::Vertical::set(bool value)
{
    if(vertical_==value)return;vertical_=value;
    if(IsHandleCreated)RecreateHandle();else Invalidate();
}
System::Windows::Forms::CreateParams^ OdysseyProgressBar::CreateParams::get()
{
    auto parameters=ProgressBar::CreateParams;
    if(vertical_)parameters->Style|=4;
    return parameters;
}
void OdysseyProgressBar::UpdateAnimation()
{
    if(timer_==nullptr||clock_==nullptr)return;
    bool animate=IsHandleCreated&&Visible&&Enabled&&!IsDisposed&&Style==ProgressBarStyle::Marquee&&MarqueeAnimationSpeed>0;
    if(animate&&!timer_->Enabled){clock_->Restart();timer_->Start();}
    else if(!animate&&timer_->Enabled){timer_->Stop();clock_->Stop();}
}
void OdysseyProgressBar::Animate(Object^,EventArgs^)
{
    UpdateAnimation();if(timer_==nullptr||!timer_->Enabled)return;
    double elapsed=clock_->Elapsed.TotalMilliseconds;clock_->Restart();
    phase_+=elapsed/Math::Max(400.0,static_cast<double>(MarqueeAnimationSpeed)*20.0);
    phase_=phase_-2*Math::Floor(phase_/2);
    Invalidate();
}
void OdysseyProgressBar::WndProc(Message% message)
{
    int code=message.Msg;
    // The native timer must not paint underneath the custom marquee. Keep the
    // ProgressBar property/range implementation and service animation ourselves.
    if(code==0x40A){message.Result=IntPtr::Zero;UpdateAnimation();Invalidate();return;}
    ProgressBar::WndProc(message);
    if(code>=0x400&&code<=0x420){UpdateAnimation();Invalidate();}
}
void OdysseyProgressBar::OnPaint(PaintEventArgs^ e)
{
    UpdateAnimation();
    bool vertical=(CreateParams->Style&4)!=0;
    // A mirrored WinForms buffer already reverses horizontal paint coordinates.
    // Compensate here so RightToLeftLayout changes the visible fill exactly once;
    // vertical progress keeps its bottom-to-top direction in either reading order.
    bool reverse=!vertical&&((RightToLeft==System::Windows::Forms::RightToLeft::Yes&&RightToLeftLayout)!=IsMirrored);
    OdysseyLayoutArtwork::Progress(e->Graphics,ClientRectangle,vertical,Enabled,Minimum,Maximum,Value,
        Style==ProgressBarStyle::Marquee,phase_<=1?phase_:2-phase_,reverse);
    Control::OnPaint(e);
}
void OdysseyProgressBar::OnHandleCreated(EventArgs^ e){ProgressBar::OnHandleCreated(e);UpdateAnimation();}
void OdysseyProgressBar::OnHandleDestroyed(EventArgs^ e)
{
    if(timer_!=nullptr)timer_->Stop();if(clock_!=nullptr)clock_->Stop();ProgressBar::OnHandleDestroyed(e);
}
void OdysseyProgressBar::OnVisibleChanged(EventArgs^ e){ProgressBar::OnVisibleChanged(e);UpdateAnimation();Invalidate();}
void OdysseyProgressBar::OnEnabledChanged(EventArgs^ e){ProgressBar::OnEnabledChanged(e);UpdateAnimation();Invalidate();}
void OdysseyProgressBar::OnRightToLeftChanged(EventArgs^ e){ProgressBar::OnRightToLeftChanged(e);Invalidate();}

OdysseyToolStripProgressBar::OdysseyToolStripProgressBar():ToolStripControlHost(gcnew OdysseyProgressBar())
{
    AutoSize=false;Size=Drawing::Size(100,16);Margin=System::Windows::Forms::Padding(1,3,1,3);
    ProgressBar->AccessibleRole=System::Windows::Forms::AccessibleRole::ProgressBar;
}
OdysseySeparator::OdysseySeparator()
{
    SetStyle(ControlStyles::UserPaint|ControlStyles::AllPaintingInWmPaint|ControlStyles::OptimizedDoubleBuffer|
        ControlStyles::ResizeRedraw|ControlStyles::SupportsTransparentBackColor,true);
    BackColor=Color::Transparent;TabStop=false;Size=Drawing::Size(100,4);
}
void OdysseySeparator::OnPaint(PaintEventArgs^ e)
{
    OdysseyLayoutArtwork::Separator(e->Graphics,ClientRectangle,vertical_,Enabled);Control::OnPaint(e);
}
void OdysseyLayoutArtwork::ApplyColors(Control^)
{
    // Theme ownership stays with the control tree; artwork retains its source alpha.
}
void OdysseyLayoutArtwork::Attach(Control^)
{
    // Compatibility for older callers. Derived controls own their entire paint path.
}
}}
