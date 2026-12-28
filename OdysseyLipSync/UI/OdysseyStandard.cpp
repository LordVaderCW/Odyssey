#include "OdysseyStandard.h"
#include "OdysseyUI.h"
#include "OdysseyArtworkRenderer.h"
#include "OdysseyScrollbars.h"
using namespace System::Runtime::InteropServices;
namespace OdysseyLipSync { namespace UI {
static void StandardPart(Graphics^ g,Image^ image,Rectangle source,Rectangle target)
{
    if(target.Width>0&&target.Height>0)OdysseyArtworkRenderer::DrawImage(g,image,target,source);
}
void OdysseyStandardArtwork::Surface(Graphics^ g,Rectangle bounds,String^ kind,String^ state)
{
    if(bounds.Width<=0||bounds.Height<=0)return;
    // Selection examples belong to the documentation, not the control's contents.
    if(kind=="TextBox"&&state=="Selected")state="Focused";
    if(kind=="ListBox"&&state=="Selected")state="Focused";
    String^ folder=kind=="Button"?"Buttons":kind=="TextBox"?"TextBoxes":kind=="ListBox"?"ListBoxes":"ListItems";
    auto image=OdysseyIconRegistry::GetStandardComponent(folder,kind+"_"+state);
    auto saved=g->Save();
    try
    {
        g->InterpolationMode=Drawing2D::InterpolationMode::HighQualityBicubic;
        g->PixelOffsetMode=Drawing2D::PixelOffsetMode::HighQuality;
        bool item=kind=="ListItem",flat=item&&(state=="Selected"||state=="Enabled"||state=="Disabled");
        Rectangle source=kind=="ListBox"?Rectangle(14,32,228,192):item?(flat?Rectangle(16,100,224,56):Rectangle(14,98,228,60)):Rectangle(14,96,228,64);
        int corner=flat?6:10,edge=Math::Min(flat?3:4,Math::Min(bounds.Width/2,bounds.Height/2));
        for(int row=0;row<3;++row)for(int col=0;col<3;++col)
        {
            int sx=col==0?source.Left:col==1?source.Left+corner:source.Right-corner;
            int sy=row==0?source.Top:row==1?source.Top+corner:source.Bottom-corner;
            int sw=col==1?source.Width-2*corner:corner,sh=row==1?source.Height-2*corner:corner;
            // Only sample the blank top portion of a list frame: its hover artwork has an example row.
            if(kind=="ListBox"&&row==1){sy=48;sh=32;}
            int dx=col==0?bounds.Left:col==1?bounds.Left+edge:bounds.Right-edge;
            int dy=row==0?bounds.Top:row==1?bounds.Top+edge:bounds.Bottom-edge;
            StandardPart(g,image,Rectangle(sx,sy,sw,sh),Rectangle(dx,dy,col==1?bounds.Width-2*edge:edge,row==1?bounds.Height-2*edge:edge));
        }
    }
    finally{g->Restore(saved);}
}
Color OdysseyStandardArtwork::ListItem(ListBox^ list,DrawItemEventArgs^ e)
{
    bool selected=(e->State&DrawItemState::Selected)==DrawItemState::Selected;
    bool focused=list->Focused&&(e->State&DrawItemState::Focus)==DrawItemState::Focus;
    bool hot=list->ClientRectangle.Contains(list->PointToClient(Control::MousePosition))&&
        list->IndexFromPoint(list->PointToClient(Control::MousePosition))==e->Index;
    String^ state=!list->Enabled?"Disabled":selected?"Selected":focused?"Focused":hot?"Hovered":"Enabled";
    e->Graphics->FillRectangle(OdysseyDrawing::Brush(list->BackColor),e->Bounds);
    Surface(e->Graphics,e->Bounds,"ListItem",state);
    if(selected&&focused&&list->Enabled)
        ControlPaint::DrawFocusRectangle(e->Graphics,Rectangle::Inflate(e->Bounds,-4,-2),OdysseyThemeManager::Palette->BrandWhite,OdysseyThemeManager::Palette->Navy);
    return !list->Enabled?OdysseyThemeManager::Palette->DisabledText:selected?OdysseyThemeManager::Palette->BrandWhite:list->ForeColor;
}
[StructLayout(LayoutKind::Sequential)]
value struct StandardPaint
{
    IntPtr Hdc;int Erase,Left,Top,Right,Bottom,Restore,Update;
    int Reserved0,Reserved1,Reserved2,Reserved3,Reserved4,Reserved5,Reserved6,Reserved7;
};
ref class StandardNative abstract sealed
{
public:
    [DllImport("user32.dll")] static bool RedrawWindow(IntPtr window,IntPtr bounds,IntPtr region,unsigned int flags);
    [DllImport("user32.dll")] static IntPtr BeginPaint(IntPtr window,StandardPaint% paint);
    [DllImport("user32.dll")] static bool EndPaint(IntPtr window,StandardPaint% paint);
};
void OdysseyStandardArtwork::Frame(Control^ control,Graphics^ graphics,Rectangle bounds,String^ kind,int edge)
{
    if(edge<=0||bounds.Width<=0||bounds.Height<=0)return;
    auto saved=graphics->Save();
    try
    {
        graphics->ExcludeClip(Rectangle::Inflate(bounds,-edge,-edge));
        auto background=control->Parent==nullptr?control->BackColor:control->Parent->BackColor;
        graphics->FillRectangle(OdysseyDrawing::Brush(background),bounds);
        bool hot=control->ClientRectangle.Contains(control->PointToClient(Control::MousePosition));
        String^ state=!control->Enabled?"Disabled":control->ContainsFocus?"Focused":hot?"Hovered":"Enabled";
        if(kind=="TreeView"||kind=="ListView")OdysseyNavigationArtwork::Surface(graphics,bounds,kind,state);
        else Surface(graphics,bounds,kind,state);
    }
    finally{graphics->Restore(saved);}
}
void OdysseyStandardArtwork::InvalidateFrame(Control^ control)
{
    auto host=OdysseyScrollHost::Find(control);if(host!=nullptr){OdysseyScrollHost::Notify(control);host->Invalidate();return;}
    if(control!=nullptr&&!control->IsDisposed&&control->IsHandleCreated)
        StandardNative::RedrawWindow(control->Handle,IntPtr::Zero,IntPtr::Zero,0x0401); // RDW_FRAME | RDW_INVALIDATE; coalesced by Windows.
}
void OdysseyStandardArtwork::ApplyColors(Control^ control)
{
    if((dynamic_cast<TextBox^>(control)!=nullptr&&dynamic_cast<UpDownBase^>(control->Parent)==nullptr)||dynamic_cast<ListBox^>(control)!=nullptr)
    {
        auto palette=OdysseyThemeManager::Palette;
        if(control->BackColor!=palette->Panel)control->BackColor=palette->Panel;
        if(control->ForeColor!=palette->Text)control->ForeColor=palette->Text;
    }
}
void OdysseyStandardArtwork::Attach(Control^ control)
{
    // Retained for existing theme callers. Every component owns its painting;
    // no arbitrary HWND is subclassed and no post-paint overlay is installed.
    if(control==nullptr||control->IsDisposed)return;
    if(dynamic_cast<OdysseyTextBox^>(control)!=nullptr||dynamic_cast<OdysseyListBox^>(control)!=nullptr)ApplyColors(control);
}
OdysseyTextBox::OdysseyTextBox(){SetStyle(ControlStyles::ResizeRedraw,true);OdysseyStandardArtwork::ApplyColors(this);}
OdysseyRichTextBox::OdysseyRichTextBox(){SetStyle(ControlStyles::ResizeRedraw,true);}
OdysseyListBox::OdysseyListBox()
{
    clientBuffer_=gcnew BufferedGraphicsContext();
    hotItem_=-1;DrawMode=System::Windows::Forms::DrawMode::OwnerDrawFixed;
    SetStyle(ControlStyles::ResizeRedraw,true);automaticItemHeight_=Math::Max(18,Font->Height+4);ItemHeight=automaticItemHeight_;OdysseyStandardArtwork::ApplyColors(this);
}
OdysseyListBox::~OdysseyListBox(){delete clientBuffer_;clientBuffer_=nullptr;}
void OdysseyListBox::OnDrawItem(DrawItemEventArgs^ e)
{
    if(e->Index>=0&&e->Index<Items->Count)
    {
        auto color=OdysseyStandardArtwork::ListItem(this,e);
        auto bounds=e->Bounds;bounds.X+=6;bounds.Width=Math::Max(0,bounds.Width-10);
        TextRenderer::DrawText(e->Graphics,GetItemText(Items[e->Index]),Font,bounds,color,
            TextFormatFlags::VerticalCenter|TextFormatFlags::NoPrefix|TextFormatFlags::EndEllipsis|
            (RightToLeft==System::Windows::Forms::RightToLeft::Yes?TextFormatFlags::Right|TextFormatFlags::RightToLeft:TextFormatFlags::Left));
    }
    // Existing specialized row painters still receive the normal owner-draw event.
    ListBox::OnDrawItem(e);
}
void OdysseyListBox::OnFontChanged(EventArgs^ e)
{
    int previous=ItemHeight;bool automatic=automaticItemHeight_==0||previous==automaticItemHeight_;
    ListBox::OnFontChanged(e);automaticItemHeight_=Math::Max(18,Font->Height+4);
    ItemHeight=automatic?automaticItemHeight_:previous;Invalidate();
}
void OdysseyListBox::OnMouseMove(MouseEventArgs^ e)
{
    ListBox::OnMouseMove(e);int index=IndexFromPoint(e->Location);if(index==hotItem_)return;
    int previous=hotItem_;hotItem_=index;
    if(previous>=0&&previous<Items->Count)Invalidate(GetItemRectangle(previous));
    if(index>=0)Invalidate(GetItemRectangle(index));
}
void OdysseyTextBox::WndProc(Message% m)
{
    int message=m.Msg;
    if(message==0x85&&OdysseyScrollHost::Find(this)!=nullptr){OdysseyScrollHost::Notify(this);m.Result=IntPtr::Zero;return;}
    if(message==0x85&&!paintingFrame_&&IsHandleCreated)
    {
        paintingFrame_=true;OdysseyNonClientSurface^ surface=nullptr;
        try
        {
            surface=gcnew OdysseyNonClientSurface(this);
            Message native=Message::Create(Handle,0x317,surface->Hdc,IntPtr(2)); // PRF_NONCLIENT into the owned back buffer.
            TextBox::WndProc(native);
            OdysseyScrollbarArtwork::PaintEmbedded(this,surface->Hdc,false);
            OdysseyStandardArtwork::Frame(this,surface->Graphics,surface->Bounds,"TextBox",BorderStyle==System::Windows::Forms::BorderStyle::None?0:BorderStyle==System::Windows::Forms::BorderStyle::FixedSingle?1:2);
            surface->Commit();m.Result=IntPtr::Zero;
        }
        finally{delete surface;paintingFrame_=false;}
        return;
    }
    TextBox::WndProc(m);
    if(message!=0xF&&message!=0x14&&message!=0x84&&message!=0x317&&message!=0x318&&message!=0xD&&message!=0xE)OdysseyScrollHost::Notify(this);
    if(message==0x317&&m.WParam!=IntPtr::Zero&&!paintingFrame_&&(m.LParam.ToInt64()&2)!=0)
    {
        OdysseyScrollbarArtwork::PaintEmbedded(this,m.WParam,false);
        auto graphics=Graphics::FromHdc(m.WParam);
        try{OdysseyStandardArtwork::Frame(this,graphics,Rectangle(Point::Empty,Size),"TextBox",BorderStyle==System::Windows::Forms::BorderStyle::None?0:BorderStyle==System::Windows::Forms::BorderStyle::FixedSingle?1:2);}
        finally{delete graphics;}
    }
    if(message==0x114||message==0x115||message==0x20A||message==0x20E||message==0x5||message==0xA)
        OdysseyStandardArtwork::InvalidateFrame(this);
}
void OdysseyTextBox::OnGotFocus(EventArgs^ e){TextBox::OnGotFocus(e);OdysseyStandardArtwork::InvalidateFrame(this);}
void OdysseyTextBox::OnLostFocus(EventArgs^ e){TextBox::OnLostFocus(e);OdysseyStandardArtwork::InvalidateFrame(this);}
void OdysseyTextBox::OnMouseEnter(EventArgs^ e){TextBox::OnMouseEnter(e);OdysseyStandardArtwork::InvalidateFrame(this);}
void OdysseyTextBox::OnMouseLeave(EventArgs^ e){TextBox::OnMouseLeave(e);OdysseyStandardArtwork::InvalidateFrame(this);}
void OdysseyTextBox::OnEnabledChanged(EventArgs^ e){TextBox::OnEnabledChanged(e);OdysseyStandardArtwork::InvalidateFrame(this);}
void OdysseyRichTextBox::WndProc(Message% m)
{
    if((m.Msg==0x20A||m.Msg==0x20E)&&(m.WParam.ToInt64()&8)==0&&OdysseyScrollHost::Find(this)!=nullptr)
    {
        long long coordinates=m.LParam.ToInt64();auto point=PointToClient(Point((short)(coordinates&65535),(short)((coordinates>>16)&65535)));
        auto wheel=gcnew HandledMouseEventArgs(System::Windows::Forms::MouseButtons::None,0,point.X,point.Y,(short)((m.WParam.ToInt64()>>16)&65535));
        RichTextBox::OnMouseWheel(wheel);
        if(wheel->Handled){m.Result=IntPtr::Zero;return;}
        if(OdysseyScrollHost::HandleWheel(this,m))return;
    }
    int message=m.Msg;
    if(message==0x85&&OdysseyScrollHost::Find(this)!=nullptr){OdysseyScrollHost::Notify(this);m.Result=IntPtr::Zero;return;}
    if(message==0x85&&!paintingFrame_&&IsHandleCreated)
    {
        paintingFrame_=true;OdysseyNonClientSurface^ surface=nullptr;
        try
        {
            surface=gcnew OdysseyNonClientSurface(this);
            Message native=Message::Create(Handle,0x317,surface->Hdc,IntPtr(2)); // PRF_NONCLIENT into the owned back buffer.
            RichTextBox::WndProc(native);
            OdysseyScrollbarArtwork::PaintEmbedded(this,surface->Hdc,false);
            OdysseyStandardArtwork::Frame(this,surface->Graphics,surface->Bounds,"TextBox",BorderStyle==System::Windows::Forms::BorderStyle::None?0:BorderStyle==System::Windows::Forms::BorderStyle::FixedSingle?1:2);
            surface->Commit();m.Result=IntPtr::Zero;
        }
        finally{delete surface;paintingFrame_=false;}
        return;
    }
    RichTextBox::WndProc(m);
    if(message!=0xF&&message!=0x14&&message!=0x84&&message!=0x317&&message!=0x318&&message!=0xD&&message!=0xE&&message!=0x4DD)OdysseyScrollHost::Notify(this);
    if(message==0x317&&m.WParam!=IntPtr::Zero&&!paintingFrame_&&(m.LParam.ToInt64()&2)!=0)
    {
        OdysseyScrollbarArtwork::PaintEmbedded(this,m.WParam,false);
        auto graphics=Graphics::FromHdc(m.WParam);
        try{OdysseyStandardArtwork::Frame(this,graphics,Rectangle(Point::Empty,Size),"TextBox",BorderStyle==System::Windows::Forms::BorderStyle::None?0:BorderStyle==System::Windows::Forms::BorderStyle::FixedSingle?1:2);}
        finally{delete graphics;}
    }
    // RichEdit also paints its native bar during programmatic scrolling and RTF layout.
    // Queue the owning nonclient paint after those operations have updated the range.
    if(message==0x114||message==0x115||message==0x20A||message==0x20E||message==0x5||message==0xA||
        message==0xB5||message==0xB6||message==0xB7||message==0x4DE||message==0xC||message==0x449||message==0x447)
        OdysseyStandardArtwork::InvalidateFrame(this);
}
void OdysseyRichTextBox::OnGotFocus(EventArgs^ e){RichTextBox::OnGotFocus(e);OdysseyStandardArtwork::InvalidateFrame(this);}
void OdysseyRichTextBox::OnLostFocus(EventArgs^ e){RichTextBox::OnLostFocus(e);OdysseyStandardArtwork::InvalidateFrame(this);}
void OdysseyRichTextBox::OnMouseEnter(EventArgs^ e){RichTextBox::OnMouseEnter(e);OdysseyStandardArtwork::InvalidateFrame(this);}
void OdysseyRichTextBox::OnMouseLeave(EventArgs^ e){RichTextBox::OnMouseLeave(e);OdysseyStandardArtwork::InvalidateFrame(this);}
void OdysseyRichTextBox::OnEnabledChanged(EventArgs^ e){RichTextBox::OnEnabledChanged(e);OdysseyStandardArtwork::InvalidateFrame(this);}
void OdysseyRichTextBox::OnVScroll(EventArgs^ e){RichTextBox::OnVScroll(e);OdysseyStandardArtwork::InvalidateFrame(this);}
void OdysseyRichTextBox::OnHScroll(EventArgs^ e){RichTextBox::OnHScroll(e);OdysseyStandardArtwork::InvalidateFrame(this);}
void OdysseyListBox::WndProc(Message% m)
{
    int message=m.Msg;
    // Native lists otherwise erase their client before each scrolling repaint. Keep
    // their native item layout/input, but publish all owner-drawn rows in one frame.
    if(message==0x14&&clientBuffer_!=nullptr&&!printingClient_){m.Result=IntPtr(1);return;}
    if(message==0xF&&!paintingClient_&&clientBuffer_!=nullptr&&ClientSize.Width>0&&ClientSize.Height>0)
    {
        paintingClient_=true;StandardPaint paint={};IntPtr window=Handle;
        IntPtr dc=StandardNative::BeginPaint(window,paint);BufferedGraphics^ buffer=nullptr;Graphics^ target=nullptr;
        try
        {
            if(dc!=IntPtr::Zero)
            {
                target=Graphics::FromHdc(dc);
                auto maximum=Drawing::Size(ClientSize.Width+1,ClientSize.Height+1);if(clientBuffer_->MaximumBuffer!=maximum)clientBuffer_->MaximumBuffer=maximum;
                buffer=clientBuffer_->Allocate(target,ClientRectangle);buffer->Graphics->Clear(BackColor);
                IntPtr memory=buffer->Graphics->GetHdc();
                try{Message native=Message::Create(window,0x318,memory,IntPtr(4));ListBox::WndProc(native);}
                finally{buffer->Graphics->ReleaseHdc(memory);}
                buffer->Render(target);
            }
            m.Result=IntPtr::Zero;
        }
        finally{delete buffer;delete target;StandardNative::EndPaint(window,paint);paintingClient_=false;}
        return;
    }
    if(message==0x85&&OdysseyScrollHost::Find(this)!=nullptr){OdysseyScrollHost::Notify(this);m.Result=IntPtr::Zero;return;}
    if(message==0x85&&!paintingFrame_&&IsHandleCreated)
    {
        paintingFrame_=true;OdysseyNonClientSurface^ surface=nullptr;
        try
        {
            surface=gcnew OdysseyNonClientSurface(this);
            Message native=Message::Create(Handle,0x317,surface->Hdc,IntPtr(2)); // PRF_NONCLIENT into the owned back buffer.
            ListBox::WndProc(native);
            OdysseyScrollbarArtwork::PaintEmbedded(this,surface->Hdc,false);
            OdysseyStandardArtwork::Frame(this,surface->Graphics,surface->Bounds,"ListBox",BorderStyle==System::Windows::Forms::BorderStyle::None?0:BorderStyle==System::Windows::Forms::BorderStyle::FixedSingle?1:2);
            surface->Commit();m.Result=IntPtr::Zero;
        }
        finally{delete surface;paintingFrame_=false;}
        return;
    }
    bool printing=printingClient_;if(message==0x317||message==0x318)printingClient_=true;
    try{ListBox::WndProc(m);}finally{printingClient_=printing;}
    if(message==0x114||message==0x115||message==0x20A||message==0x20E||message==0x5||message==0x100||(message>=0x180&&message<=0x1B3))OdysseyScrollHost::Notify(this);
    if(message==0x317&&m.WParam!=IntPtr::Zero&&!paintingFrame_&&(m.LParam.ToInt64()&2)!=0)
    {
        OdysseyScrollbarArtwork::PaintEmbedded(this,m.WParam,false);
        auto graphics=Graphics::FromHdc(m.WParam);
        try{OdysseyStandardArtwork::Frame(this,graphics,Rectangle(Point::Empty,Size),"ListBox",BorderStyle==System::Windows::Forms::BorderStyle::None?0:BorderStyle==System::Windows::Forms::BorderStyle::FixedSingle?1:2);}
        finally{delete graphics;}
    }
    if(message==0x114||message==0x115||message==0x20A||message==0x20E||message==0x5||message==0xA)
        OdysseyStandardArtwork::InvalidateFrame(this);
}
void OdysseyListBox::OnGotFocus(EventArgs^ e){ListBox::OnGotFocus(e);OdysseyStandardArtwork::InvalidateFrame(this);}
void OdysseyListBox::OnLostFocus(EventArgs^ e){ListBox::OnLostFocus(e);OdysseyStandardArtwork::InvalidateFrame(this);}
void OdysseyListBox::OnMouseEnter(EventArgs^ e){ListBox::OnMouseEnter(e);OdysseyStandardArtwork::InvalidateFrame(this);}
void OdysseyListBox::OnMouseLeave(EventArgs^ e){ListBox::OnMouseLeave(e);hotItem_=-1;Invalidate();OdysseyStandardArtwork::InvalidateFrame(this);}
void OdysseyListBox::OnEnabledChanged(EventArgs^ e){ListBox::OnEnabledChanged(e);OdysseyStandardArtwork::InvalidateFrame(this);}
}}
