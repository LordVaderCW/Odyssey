#include "OdysseyFields.h"
#include "OdysseyUI.h"
#include "OdysseyArtworkRenderer.h"
#include "OdysseyScrollbars.h"
#include "OdysseyStandard.h"
using namespace System::Runtime::InteropServices;
namespace OdysseyLipSync { namespace UI {
static String^ FieldState(bool enabled,bool selected){return !enabled?"_Disabled":selected?"_Selected":"_Enabled";}
static void FieldPart(Graphics^ g,Image^ image,RectangleF source,RectangleF target)
{
    if(target.Width<=0||target.Height<=0)return;
    // Round shared endpoints, so adjoining slices meet on the same device pixel.
    Rectangle destination=Rectangle::FromLTRB((int)Math::Round(target.Left),(int)Math::Round(target.Top),(int)Math::Round(target.Right),(int)Math::Round(target.Bottom));
    Rectangle pixels=Rectangle::FromLTRB((int)Math::Round(source.Left),(int)Math::Round(source.Top),(int)Math::Round(source.Right),(int)Math::Round(source.Bottom));
    if(destination.Width>0&&destination.Height>0)OdysseyArtworkRenderer::DrawImage(g,image,destination,pixels);
}
static void FieldStrip(Graphics^ g,Image^ image,Rectangle source,Rectangle target,int left,int right)
{
    float scale=Math::Min(target.Height/(float)source.Height,target.Width/(float)Math::Max(1,left+right));
    float first=left*scale,last=right*scale;
    FieldPart(g,image,RectangleF((float)source.X,(float)source.Y,(float)left,(float)source.Height),RectangleF((float)target.X,(float)target.Y,first,(float)target.Height));
    FieldPart(g,image,RectangleF((float)(source.X+left),(float)source.Y,(float)(source.Width-left-right),(float)source.Height),RectangleF(target.X+first,(float)target.Y,target.Width-first-last,(float)target.Height));
    FieldPart(g,image,RectangleF((float)(source.Right-right),(float)source.Y,(float)right,(float)source.Height),RectangleF(target.Right-last,(float)target.Y,last,(float)target.Height));
}
void OdysseyFieldArtwork::Field(Graphics^ g,Rectangle bounds,String^ kind,int buttonWidth,bool enabled,bool selected)
{
    if(bounds.Width<=0||bounds.Height<=0)return;
    auto saved=g->Save();
    try
    {
        g->InterpolationMode=Drawing2D::InterpolationMode::HighQualityBicubic;g->PixelOffsetMode=Drawing2D::PixelOffsetMode::HighQuality;
        String^ folder=kind=="ComboBox"?"ComboBoxes":kind=="NumericUpDown"?"NumericUpDown":"DropdownMenus";
        auto image=OdysseyIconRegistry::GetFieldComponent(folder,kind+FieldState(enabled,selected));
        int button=Math::Max(0,Math::Min(buttonWidth,bounds.Width));
        FieldStrip(g,image,Rectangle(14,96,176,64),Rectangle(bounds.X,bounds.Y,bounds.Width-button,bounds.Height),10,0);
        FieldPart(g,image,RectangleF(190,96,52,64),Rectangle(bounds.Right-button,bounds.Y,button,bounds.Height));
    }
    finally{g->Restore(saved);}
}
void OdysseyFieldArtwork::MenuItem(Graphics^ g,Rectangle bounds,bool enabled,bool selected)
{
    auto saved=g->Save();
    try
    {
        g->InterpolationMode=Drawing2D::InterpolationMode::HighQualityBicubic;g->PixelOffsetMode=Drawing2D::PixelOffsetMode::HighQuality;
        auto image=OdysseyIconRegistry::GetFieldComponent("DropdownMenus","MenuItem"+FieldState(enabled,selected));
        FieldStrip(g,image,selected&&enabled?Rectangle(16,100,224,56):Rectangle(15,99,226,58),bounds,6,3);
    }
    finally{g->Restore(saved);}
}
void OdysseyFieldArtwork::MenuSurface(Graphics^ g,Rectangle bounds,bool enabled)
{
    // Use the supplied outer frame without baking its three example rows into a real menu.
    if(bounds.Width<=0||bounds.Height<=0)return;
    auto saved=g->Save();
    try
    {
        auto image=OdysseyIconRegistry::GetFieldComponent("DropdownMenus","DropdownMenu"+FieldState(enabled,false));
        g->InterpolationMode=Drawing2D::InterpolationMode::HighQualityBicubic;g->PixelOffsetMode=Drawing2D::PixelOffsetMode::HighQuality;
        int edge=Math::Min(4,Math::Min(bounds.Width/2,bounds.Height/2));
        for(int row=0;row<3;++row)for(int col=0;col<3;++col)
        {
            int sx=col==0?14:col==1?24:232,sy=row==0?32:row==1?48:214;
            int sw=col==1?208:10,sh=row==1?32:10;
            int dx=col==0?bounds.Left:col==1?bounds.Left+edge:bounds.Right-edge;
            int dy=row==0?bounds.Top:row==1?bounds.Top+edge:bounds.Bottom-edge;
            FieldPart(g,image,Rectangle(sx,sy,sw,sh),Rectangle(dx,dy,col==1?bounds.Width-2*edge:edge,row==1?bounds.Height-2*edge:edge));
        }
    }
    finally{g->Restore(saved);}
}
[StructLayout(LayoutKind::Sequential)] value struct FieldRect {int Left,Top,Right,Bottom;};
[StructLayout(LayoutKind::Sequential)] value struct ComboGeometry {int Size;FieldRect Item,Button;unsigned int State;IntPtr Combo,Edit,List;};
ref class FieldNative abstract sealed
{
public:
    [DllImport("user32.dll")] static bool RedrawWindow(IntPtr window,IntPtr bounds,IntPtr region,unsigned int flags);
    [DllImport("user32.dll")] static bool ShowWindow(IntPtr window,int command);
    [DllImport("user32.dll")] static bool SetWindowPos(IntPtr window,IntPtr after,int x,int y,int width,int height,unsigned int flags);
    [DllImport("user32.dll")] static bool GetWindowRect(IntPtr window,FieldRect% bounds);
    [DllImport("user32.dll")] static bool GetComboBoxInfo(IntPtr window,ComboGeometry% info);
    [DllImport("user32.dll",EntryPoint="SendMessageW")] static IntPtr SendMessage(IntPtr window,int message,IntPtr parameter,IntPtr data);
    [DllImport("gdi32.dll")] static int SaveDC(IntPtr dc);
    [DllImport("gdi32.dll")] static bool RestoreDC(IntPtr dc,int saved);
    [DllImport("gdi32.dll")] static int IntersectClipRect(IntPtr dc,int left,int top,int right,int bottom);
    [DllImport("gdi32.dll")] static bool OffsetViewportOrgEx(IntPtr dc,int x,int y,IntPtr previous);
    [DllImport("gdi32.dll")] static IntPtr CreateSolidBrush(int color);
    [DllImport("gdi32.dll")] static bool DeleteObject(IntPtr value);
    [DllImport("gdi32.dll")] static int SetBkColor(IntPtr dc,int color);
    [DllImport("gdi32.dll")] static int SetTextColor(IntPtr dc,int color);
};
ref class OdysseyComboPopup sealed : ToolStripDropDown
{
public:
    OdysseyComboPopup(){SetStyle(ControlStyles::AllPaintingInWmPaint|ControlStyles::OptimizedDoubleBuffer,true);}
protected:
    virtual void OnPaintBackground(PaintEventArgs^ e) override
    {e->Graphics->Clear(OdysseyThemeManager::Palette->Panel);OdysseyFieldArtwork::MenuSurface(e->Graphics,ClientRectangle,Enabled);}
};
OdysseyComboBox::OdysseyComboBox()
{
    SetStyle(ControlStyles::UserPaint|ControlStyles::AllPaintingInWmPaint|ControlStyles::OptimizedDoubleBuffer|ControlStyles::ResizeRedraw,true);
    DrawMode=System::Windows::Forms::DrawMode::OwnerDrawFixed;
    automaticItemHeight_=Math::Max(16,Font->Height+2);ItemHeight=automaticItemHeight_;
    OdysseyFieldArtwork::ApplyColors(this);
}
OdysseyComboBox::~OdysseyComboBox(){if(popup_!=nullptr){popup_->Close();delete popup_;popup_=nullptr;}else if(popupHost_!=nullptr){delete popupHost_;popupHost_=nullptr;}}
OdysseyScrollHost^ OdysseyComboBox::PopupScrollHost::get(){return popupList_==nullptr?nullptr:OdysseyScrollHost::Find(popupList_);}
void OdysseyComboBox::PreparePopupList()
{
    if(popupList_==nullptr)
    {
        auto list=gcnew OdysseyListBox();list->BorderStyle=System::Windows::Forms::BorderStyle::None;list->IntegralHeight=false;
        list->DrawMode=System::Windows::Forms::DrawMode::OwnerDrawFixed;list->Dock=DockStyle::Fill;
        popupList_=list;popupHost_=OdysseyScrollHost::Wrap(list);
        list->SelectedIndexChanged+=gcnew EventHandler(this,&OdysseyComboBox::PopupSelected);
        list->MouseUp+=gcnew MouseEventHandler(this,&OdysseyComboBox::PopupClicked);
        list->MouseWheel+=gcnew MouseEventHandler(this,&OdysseyComboBox::PopupWheel);
        list->KeyDown+=gcnew KeyEventHandler(this,&OdysseyComboBox::PopupKey);
        list->DrawItem+=gcnew DrawItemEventHandler(this,&OdysseyComboBox::PopupDraw);
    }
    updatingPopup_=true;
    try
    {
        popupList_->Font=Font;popupList_->ItemHeight=ItemHeight;popupList_->BackColor=BackColor;popupList_->ForeColor=ForeColor;popupList_->RightToLeft=RightToLeft;
        popupList_->BeginUpdate();
        try{popupList_->Items->Clear();for each(Object^ item in Items)popupList_->Items->Add(GetItemText(item));popupList_->SelectedIndex=SelectedIndex;}
        finally{popupList_->EndUpdate();}
    }
    finally{updatingPopup_=false;}
}
void OdysseyComboBox::OpenPopup()
{
    if(opening_||Disposing||IsDisposed||!Enabled||DropDownStyle==ComboBoxStyle::Simple||(popup_!=nullptr&&popup_->Visible))return;
    opening_=true;
    try
    {
        OnDropDown(EventArgs::Empty);popupOriginalIndex_=SelectedIndex;PreparePopupList();
        if(popup_==nullptr)
        {
            popup_=gcnew OdysseyComboPopup();popup_->AutoClose=true;popup_->Padding=System::Windows::Forms::Padding(3);popup_->Margin=System::Windows::Forms::Padding(0);
            popup_->Closing+=gcnew ToolStripDropDownClosingEventHandler(this,&OdysseyComboBox::PopupClosing);
            popup_->Closed+=gcnew ToolStripDropDownClosedEventHandler(this,&OdysseyComboBox::PopupClosed);
            popupHost_->Dock=DockStyle::None;auto item=gcnew ToolStripControlHost(popupHost_);item->Margin=System::Windows::Forms::Padding(0);item->Padding=System::Windows::Forms::Padding(0);item->AutoSize=false;popup_->Items->Add(item);
        }
        int rows=Math::Max(1,Math::Min(MaxDropDownItems,Items->Count));
        int height=IntegralHeight?rows*ItemHeight:Math::Min(DropDownHeight,Math::Max(ItemHeight,Items->Count*ItemHeight));
        int width=Math::Max(Width,DropDownWidth);
        auto screen=Screen::FromControl(this)->WorkingArea;auto point=PointToScreen(Point(0,Height));
        height=Math::Min(height,Math::Max(ItemHeight,Math::Max(point.Y-screen.Top,screen.Bottom-point.Y)-6));
        auto size=Drawing::Size(Math::Max(1,width-6),Math::Max(1,height));popupHost_->Size=size;popup_->Items[0]->Size=size;
        Invalidate();Update();popup_->RightToLeft=RightToLeft;popup_->Show(this,Point(RightToLeft==System::Windows::Forms::RightToLeft::Yes?Width-width:0,Height));
        PopupScrollHost->SyncFromContent();popupList_->Focus();
        // Finish the complete popup (including its native owner-drawn list) before
        // returning to the message loop; otherwise the first frame contains holes.
        FieldNative::RedrawWindow(popup_->Handle,IntPtr::Zero,IntPtr::Zero,0x185);Invalidate();Update();
    }
    finally{opening_=false;}
}
void OdysseyComboBox::ClosePopup(bool commit,bool restore)
{
    if(popup_==nullptr||!popup_->Visible)return;
    if(restore&&popupOriginalIndex_>=-1&&popupOriginalIndex_<Items->Count)SelectedIndex=popupOriginalIndex_;
    if(commit)OnSelectionChangeCommitted(EventArgs::Empty);
    // The parameterless overload also exits WinForms menu mode when the final
    // standalone popup closes. Close(reason) leaves its cached owner active.
    popup_->Close();if(!Disposing&&!IsDisposed&&IsHandleCreated)Focus();
}
void OdysseyComboBox::PopupClosing(Object^,ToolStripDropDownClosingEventArgs^ e)
{
    // The menu filter sees the owner's click before the combo's WndProc. Let
    // WndProc toggle the still-open popup, instead of closing then reopening it.
    if(e->CloseReason!=ToolStripDropDownCloseReason::AppClicked||
        (Control::MouseButtons&System::Windows::Forms::MouseButtons::Left)==System::Windows::Forms::MouseButtons::None)return;
    auto point=PointToClient(Control::MousePosition);
    if(ClientRectangle.Contains(point)&&(DropDownStyle==ComboBoxStyle::DropDownList||ButtonBounds.Contains(point)))e->Cancel=true;
}
void OdysseyComboBox::PopupClosed(Object^,ToolStripDropDownClosedEventArgs^){OnDropDownClosed(EventArgs::Empty);Invalidate();}
void OdysseyComboBox::PopupSelected(Object^,EventArgs^)
{if(!updatingPopup_&&popupList_!=nullptr&&popupList_->SelectedIndex>=-1&&popupList_->SelectedIndex<Items->Count)SelectedIndex=popupList_->SelectedIndex;}
void OdysseyComboBox::PopupClicked(Object^,MouseEventArgs^ e)
{if(e->Button==System::Windows::Forms::MouseButtons::Left&&popupList_->IndexFromPoint(e->Location)>=0){if(DropDownStyle==ComboBoxStyle::Simple)OnSelectionChangeCommitted(EventArgs::Empty);else ClosePopup(true,false);}}
void OdysseyComboBox::PopupKey(Object^,KeyEventArgs^ e)
{
    if(e->KeyCode==Keys::Enter){e->Handled=true;e->SuppressKeyPress=true;ClosePopup(true,false);}
    else if(e->KeyCode==Keys::Escape){e->Handled=true;e->SuppressKeyPress=true;ClosePopup(false,true);}
    else if(e->KeyCode==Keys::F4||(e->Alt&&(e->KeyCode==Keys::Up||e->KeyCode==Keys::Down))){e->Handled=true;e->SuppressKeyPress=true;ClosePopup(true,false);}
    else if(e->KeyCode==Keys::Tab){ClosePopup(true,false);}
}
void OdysseyComboBox::SelectWheel(int delta)
{
    wheelDelta_+=delta;int steps=wheelDelta_/120;wheelDelta_%=120;if(steps==0||Items->Count==0)return;
    int next=Math::Max(0,Math::Min(Items->Count-1,SelectedIndex-steps));if(next==SelectedIndex)return;
    SelectedIndex=next;if(popupList_!=nullptr){updatingPopup_=true;try{popupList_->SelectedIndex=next;}finally{updatingPopup_=false;}}
    OnSelectionChangeCommitted(EventArgs::Empty);Invalidate();Update();
}
void OdysseyComboBox::OnMouseWheel(MouseEventArgs^ e)
{
    if(WheelSelectsItems){auto handled=dynamic_cast<HandledMouseEventArgs^>(e);if(handled!=nullptr)handled->Handled=true;SelectWheel(e->Delta);return;}ComboBox::OnMouseWheel(e);
}
void OdysseyComboBox::PopupWheel(Object^,MouseEventArgs^ e)
{if(WheelSelectsItems){auto handled=dynamic_cast<HandledMouseEventArgs^>(e);if(handled!=nullptr)handled->Handled=true;SelectWheel(e->Delta);}}
void OdysseyComboBox::PopupDraw(Object^,DrawItemEventArgs^ e){OnDrawItem(e);}
bool OdysseyComboBox::ProcessCmdKey(Message% message,Keys keys)
{
    if(keys==Keys::F4||keys==(Keys::Alt|Keys::Down)||keys==(Keys::Alt|Keys::Up))
    {if(popup_!=nullptr&&popup_->Visible)ClosePopup(true,false);else OpenPopup();return true;}
    return ComboBox::ProcessCmdKey(message,keys);
}
void OdysseyComboBox::LayoutSimple()
{
    if(simpleLayout_||DropDownStyle!=ComboBoxStyle::Simple||!IsHandleCreated)return;
    simpleLayout_=true;
    try
    {
        ComboGeometry info;info.Size=Marshal::SizeOf(ComboGeometry::typeid);
        if(FieldNative::GetComboBoxInfo(Handle,info)&&info.List!=IntPtr::Zero)FieldNative::ShowWindow(info.List,0);
        PreparePopupList();if(popupHost_->Parent!=this)Controls->Add(popupHost_);
        int top=Math::Max(Font->Height+6,info.Item.Bottom+2);popupHost_->Dock=DockStyle::None;popupHost_->Bounds=Rectangle(0,top,Width,Math::Max(0,Height-top));
        popupHost_->BringToFront();PopupScrollHost->SyncFromContent();
    }
    finally{simpleLayout_=false;}
}
void OdysseyComboBox::OnLayout(LayoutEventArgs^ e){ComboBox::OnLayout(e);LayoutSimple();LayoutEditor();}
void OdysseyComboBox::OnHandleCreated(EventArgs^ e){ComboBox::OnHandleCreated(e);LayoutEditor();}
Rectangle OdysseyComboBox::ButtonBounds::get()
{
    if(DropDownStyle==ComboBoxStyle::Simple)return Rectangle::Empty;
    ComboGeometry info;info.Size=Marshal::SizeOf(ComboGeometry::typeid);
    bool left=RightToLeft==System::Windows::Forms::RightToLeft::Yes;
    if(IsHandleCreated&&FieldNative::GetComboBoxInfo(Handle,info))left=info.Button.Left<Width/2;
    int width=Math::Min(ClientSize.Width,OdysseyThemeManager::Scale(this,24));
    return Rectangle(left?0:ClientSize.Width-width,0,width,ClientSize.Height);
}
Rectangle OdysseyComboBox::TextBounds::get()
{
    ComboGeometry info;info.Size=Marshal::SizeOf(ComboGeometry::typeid);
    bool geometry=IsHandleCreated&&FieldNative::GetComboBoxInfo(Handle,info);
    auto button=ButtonBounds;int left=button.Left==0&&button.Width>0?button.Right+4:4;
    int right=button.Left>0?button.Left-4:ClientSize.Width-4;
    int top=geometry?info.Item.Top:2,bottom=geometry?info.Item.Bottom:ClientSize.Height-2;
    return Rectangle(left,top,Math::Max(0,right-left),Math::Max(0,bottom-top));
}
void OdysseyComboBox::LayoutEditor()
{
    if(layingOutEdit_||!IsHandleCreated||DropDownStyle!=ComboBoxStyle::DropDown)return;
    ComboGeometry info;info.Size=Marshal::SizeOf(ComboGeometry::typeid);
    if(!FieldNative::GetComboBoxInfo(Handle,info)||info.Edit==IntPtr::Zero||info.Edit==Handle)return;
    auto bounds=TextBounds;FieldRect actual;
    if(FieldNative::GetWindowRect(info.Edit,actual)&&PointToClient(Point(actual.Left,actual.Top))==bounds.Location&&actual.Right-actual.Left==bounds.Width&&actual.Bottom-actual.Top==bounds.Height)return;
    layingOutEdit_=true;
    try{FieldNative::SetWindowPos(info.Edit,IntPtr::Zero,bounds.X,bounds.Y,bounds.Width,bounds.Height,0x14);}
    finally{layingOutEdit_=false;}
}
void OdysseyComboBox::WndProc(Message% m)
{
    if(m.Msg==0x14F){if(m.WParam!=IntPtr::Zero)OpenPopup();else ClosePopup(false,false);m.Result=IntPtr(1);return;}
    if(m.Msg==0x157){m.Result=IntPtr(popup_!=nullptr&&popup_->Visible?1:0);return;}
    if((m.Msg==0x201||m.Msg==0x203)&&Enabled&&DropDownStyle!=ComboBoxStyle::Simple)
    {
        Point point((short)(m.LParam.ToInt64()&0xffff),(short)((m.LParam.ToInt64()>>16)&0xffff));
        if(DropDownStyle==ComboBoxStyle::DropDownList||ButtonBounds.Contains(point))
        {Focus();popupMouse_=true;if(popup_!=nullptr&&popup_->Visible)ClosePopup(false,false);else OpenPopup();m.Result=IntPtr::Zero;return;}
    }
    if(m.Msg==0x202&&popupMouse_){popupMouse_=false;m.Result=IntPtr::Zero;return;}
    if((m.Msg==0x100||m.Msg==0x104)&&((Keys)m.WParam.ToInt32()==Keys::F4||((Control::ModifierKeys&Keys::Alt)==Keys::Alt&&((Keys)m.WParam.ToInt32()==Keys::Up||(Keys)m.WParam.ToInt32()==Keys::Down))))
    {if(popup_!=nullptr&&popup_->Visible)ClosePopup(true,false);else OpenPopup();m.Result=IntPtr::Zero;return;}

    if((m.Msg==0x133||m.Msg==0x138)&&m.WParam!=IntPtr::Zero)
    {
        // UserPaint bypasses the base combo's native editor color response.
        // Supply the child editor with the same theme colors as our own surface.
        int background=BackColor.R|(BackColor.G<<8)|(BackColor.B<<16);
        if(editBackgroundBrush_==IntPtr::Zero||editBackgroundColor_!=background)
        {
            if(editBackgroundBrush_!=IntPtr::Zero)FieldNative::DeleteObject(editBackgroundBrush_);
            editBackgroundBrush_=FieldNative::CreateSolidBrush(background);editBackgroundColor_=background;
        }
        auto foreground=Enabled?ForeColor:OdysseyThemeManager::Palette->DisabledText;
        FieldNative::SetBkColor(m.WParam,background);
        FieldNative::SetTextColor(m.WParam,foreground.R|(foreground.G<<8)|(foreground.B<<16));
        m.Result=editBackgroundBrush_;return;
    }
    // Native focus/selection handlers paint the stock face directly to a DC,
    // bypassing UserPaint. Keep their state changes, then repaint our own face.
    if(!suppressNativePaint_&&IsHandleCreated&&Visible&&(m.Msg==0x7||m.Msg==0x8||m.Msg==0x14E)){
        suppressNativePaint_=true;auto redraw=Message::Create(Handle,0xB,IntPtr::Zero,IntPtr::Zero);DefWndProc(redraw);
        try{ComboBox::WndProc(m);}finally{redraw.WParam=IntPtr(1);DefWndProc(redraw);suppressNativePaint_=false;Invalidate();Update();}return;
    }
    ComboBox::WndProc(m);
    if(m.Msg==0x5||m.Msg==0x47||m.Msg==0x30)LayoutEditor();
    if(printingEdit_||DropDownStyle!=ComboBoxStyle::DropDown||m.WParam==IntPtr::Zero||
        !(m.Msg==0x318||(m.Msg==0x317&&(m.LParam.ToInt64()&4)!=0)))return;
    ComboGeometry info;info.Size=Marshal::SizeOf(ComboGeometry::typeid);
    if(!IsHandleCreated||!FieldNative::GetComboBoxInfo(Handle,info)||info.Edit==IntPtr::Zero||info.Edit==Handle)return;
    // DrawToBitmap does not enumerate the unmanaged native edit child. Ask that
    // same editor to print into the supplied capture DC, retaining its text state.
    int saved=FieldNative::SaveDC(m.WParam);if(saved==0)return;
    printingEdit_=true;
    try
    {
        auto bounds=TextBounds;
        FieldNative::IntersectClipRect(m.WParam,bounds.Left,bounds.Top,bounds.Right,bounds.Bottom);
        FieldNative::OffsetViewportOrgEx(m.WParam,bounds.Left,bounds.Top,IntPtr::Zero);
        FieldNative::SendMessage(info.Edit,0x318,m.WParam,IntPtr(12));
    }
    finally{FieldNative::RestoreDC(m.WParam,saved);printingEdit_=false;}
}
void OdysseyComboBox::OnHandleDestroyed(EventArgs^ e)
{
    // Teardown must release menu mode without focusing or recreating this HWND.
    if(popup_!=nullptr)popup_->Close();
    ComboBox::OnHandleDestroyed(e);
    if(editBackgroundBrush_!=IntPtr::Zero){FieldNative::DeleteObject(editBackgroundBrush_);editBackgroundBrush_=IntPtr::Zero;}
}
void OdysseyComboBox::OnPaint(PaintEventArgs^ e)
{
    auto g=e->Graphics;auto saved=g->Save();
    try
    {
        g->FillRectangle(OdysseyDrawing::Brush(BackColor),ClientRectangle);
        auto component=g->Save();
        try
        {
            if(ButtonBounds.Width>0&&ButtonBounds.Left<Width/2){g->TranslateTransform((float)Width,0);g->ScaleTransform(-1,1);}
            OdysseyFieldArtwork::Field(g,ClientRectangle,"ComboBox",ButtonBounds.Width,Enabled,ContainsFocus||DroppedDown);
        }
        finally{g->Restore(component);}
        if(DropDownStyle==ComboBoxStyle::DropDownList)
        {
            auto bounds=TextBounds;
            TextRenderer::DrawText(g,Text,Font,bounds,Enabled?ForeColor:OdysseyThemeManager::Palette->DisabledText,
                TextFormatFlags::VerticalCenter|TextFormatFlags::SingleLine|TextFormatFlags::EndEllipsis|TextFormatFlags::NoPrefix|
                (RightToLeft==System::Windows::Forms::RightToLeft::Yes?TextFormatFlags::Right|TextFormatFlags::RightToLeft:TextFormatFlags::Left));
        }
    }
    finally{g->Restore(saved);}
    ComboBox::OnPaint(e);
}
void OdysseyComboBox::OnDrawItem(DrawItemEventArgs^ e)
{
    // The closed face is painted exclusively by OnPaint, never as a list item.
    if((e->State&DrawItemState::ComboBoxEdit)==DrawItemState::ComboBoxEdit)return;
    bool selected=(e->State&DrawItemState::Selected)==DrawItemState::Selected;
    e->Graphics->FillRectangle(OdysseyDrawing::Brush(BackColor),e->Bounds);
    OdysseyFieldArtwork::MenuItem(e->Graphics,e->Bounds,Enabled,selected);
    String^ text=e->Index>=0&&e->Index<Items->Count?GetItemText(Items[e->Index]):Text;
    auto bounds=e->Bounds;bounds.X+=4;bounds.Width=Math::Max(0,bounds.Width-8);
    TextRenderer::DrawText(e->Graphics,text,Font,bounds,!Enabled?OdysseyThemeManager::Palette->DisabledText:selected?OdysseyThemeManager::Palette->BrandWhite:ForeColor,
        TextFormatFlags::VerticalCenter|TextFormatFlags::SingleLine|TextFormatFlags::EndEllipsis|TextFormatFlags::NoPrefix|
        (RightToLeft==System::Windows::Forms::RightToLeft::Yes?TextFormatFlags::Right|TextFormatFlags::RightToLeft:TextFormatFlags::Left));
    e->DrawFocusRectangle();ComboBox::OnDrawItem(e);
}
void OdysseyComboBox::OnFontChanged(EventArgs^ e)
{
    int previous=ItemHeight;bool automatic=automaticItemHeight_==0||previous==automaticItemHeight_;
    ComboBox::OnFontChanged(e);automaticItemHeight_=Math::Max(16,Font->Height+2);
    ItemHeight=automatic?automaticItemHeight_:previous;Invalidate();
}
void OdysseyComboBox::OnDropDownStyleChanged(EventArgs^ e)
{
    ClosePopup(false,false);
    SetStyle(ControlStyles::UserPaint|ControlStyles::AllPaintingInWmPaint|ControlStyles::OptimizedDoubleBuffer,true);
    ComboBox::OnDropDownStyleChanged(e);LayoutSimple();LayoutEditor();Invalidate();
}
void OdysseyComboBox::OnDropDown(EventArgs^ e){ComboBox::OnDropDown(e);Invalidate();}
void OdysseyComboBox::OnDropDownClosed(EventArgs^ e){ComboBox::OnDropDownClosed(e);Invalidate();}
void OdysseyComboBox::OnGotFocus(EventArgs^ e){ComboBox::OnGotFocus(e);Invalidate();}
void OdysseyComboBox::OnLostFocus(EventArgs^ e){ComboBox::OnLostFocus(e);Invalidate();}
void OdysseyComboBox::OnMouseEnter(EventArgs^ e){ComboBox::OnMouseEnter(e);Invalidate();}
void OdysseyComboBox::OnMouseLeave(EventArgs^ e){ComboBox::OnMouseLeave(e);Invalidate();}

// The public custom numeric control owns this visible child. The original button
// window remains the input engine, including capture, validation and accelerated
// repeat. It never paints on screen, so a native paint cannot flash through artwork.
ref class OdysseySpinButtons sealed : Control
{
public:
    OdysseySpinButtons(NumericUpDown^ owner,Control^ native)
    {
        owner_=owner;native_=native;pressed_=-1;active_=-1;TabStop=false;
        SetStyle(ControlStyles::UserPaint|ControlStyles::AllPaintingInWmPaint|ControlStyles::OptimizedDoubleBuffer|ControlStyles::ResizeRedraw,true);
        native_->MouseUp+=gcnew MouseEventHandler(this,&OdysseySpinButtons::Released);
        native_->MouseCaptureChanged+=gcnew EventHandler(this,&OdysseySpinButtons::CaptureChanged);
        native_->MouseMove+=gcnew MouseEventHandler(this,&OdysseySpinButtons::NativeMoved);
    }
    ~OdysseySpinButtons()
    {
        if(native_!=nullptr)
        {
            native_->MouseUp-=gcnew MouseEventHandler(this,&OdysseySpinButtons::Released);
            native_->MouseCaptureChanged-=gcnew EventHandler(this,&OdysseySpinButtons::CaptureChanged);
            native_->MouseMove-=gcnew MouseEventHandler(this,&OdysseySpinButtons::NativeMoved);
            native_=nullptr;owner_=nullptr;
        }
    }
protected:
    virtual void OnPaint(PaintEventArgs^ e) override
    {
        auto g=e->Graphics;g->FillRectangle(OdysseyDrawing::Brush(owner_->BackColor),ClientRectangle);
        g->InterpolationMode=Drawing2D::InterpolationMode::HighQualityBicubic;g->PixelOffsetMode=Drawing2D::PixelOffsetMode::HighQuality;
        auto component=g->Save();
        try
        {
            if(Left<owner_->Width/2){g->TranslateTransform((float)Width,0);g->ScaleTransform(-1,1);}
            FieldPart(g,OdysseyIconRegistry::GetFieldComponent("NumericUpDown","NumericUpDown"+FieldState(owner_->Enabled,owner_->ContainsFocus)),RectangleF(190,100,48,56),ClientRectangle);
        }
        finally{g->Restore(component);}
        if(pressed_>=0&&owner_->Enabled)
        {
            int half=Height/2;
            FieldPart(g,OdysseyIconRegistry::GetFieldComponent("Buttons",pressed_==0?"NumericUpButton_Selected":"NumericDownButton_Selected"),RectangleF(22,77,212,102),Rectangle(0,pressed_==0?0:half,Width,pressed_==0?half:Height-half));
        }
        Control::OnPaint(e);
    }
    virtual void OnMouseDown(MouseEventArgs^ e) override
    {
        Control::OnMouseDown(e);if(e->Button!=System::Windows::Forms::MouseButtons::Left||!owner_->Enabled)return;
        active_=e->Y<Height/2?0:1;pressed_=active_;Invalidate();
        FieldNative::SendMessage(native_->Handle,0x201,IntPtr(1),IntPtr((e->Y<<16)|(e->X&0xffff)));
    }
    virtual void OnMouseLeave(EventArgs^ e) override{Control::OnMouseLeave(e);Invalidate();}
private:
    NumericUpDown^ owner_;Control^ native_;int pressed_,active_;
    void Released(Object^,MouseEventArgs^){pressed_=-1;active_=-1;Invalidate();}
    void CaptureChanged(Object^,EventArgs^){if(native_!=nullptr&&!native_->Capture){pressed_=-1;active_=-1;Invalidate();}}
    void NativeMoved(Object^,MouseEventArgs^ e)
    {
        if(native_==nullptr||!native_->Capture)return;
        int half=e->Y<Height/2?0:1;
        int value=ClientRectangle.Contains(e->Location)&&half==active_?active_:-1;
        if(pressed_!=value){pressed_=value;Invalidate();}
    }
};
OdysseyNumericUpDown::OdysseyNumericUpDown()
{
    AutoSize=false;SetStyle(ControlStyles::FixedHeight,false);
    SetStyle(ControlStyles::AllPaintingInWmPaint|ControlStyles::OptimizedDoubleBuffer|ControlStyles::ResizeRedraw,true);
    for each(Control^ child in Controls)if(child->GetType()->Name=="UpDownButtons"){nativeButtons_=child;break;}
    if(nativeButtons_!=nullptr)
    {
        buttons_=gcnew OdysseySpinButtons(this,nativeButtons_);buttons_->Name="OdysseySpinButtons";
        buttons_->Bounds=nativeButtons_->Bounds;Controls->Add(buttons_);nativeButtons_->Visible=false;buttons_->BringToFront();
    }
    OdysseyFieldArtwork::ApplyColors(this);
}
Rectangle OdysseyNumericUpDown::ButtonBounds::get(){return buttons_==nullptr?Rectangle::Empty:buttons_->Bounds;}
void OdysseyNumericUpDown::SetBoundsCore(int x,int y,int width,int height,BoundsSpecified specified)
{
    if(sizing_)return;
    if(requestedHeight_<=0||(specified&BoundsSpecified::Height)==BoundsSpecified::Height)requestedHeight_=height;
    requestedHeight_=Math::Max(MinimumSize.Height,requestedHeight_);
    if(MaximumSize.Height>0)requestedHeight_=Math::Min(requestedHeight_,MaximumSize.Height);
    sizing_=true;
    try{
        Control::SetBoundsCore(x,y,width,height,specified);
        // UpDownBase's internal ApplyBoundsConstraints forces its preferred
        // height even with AutoSize off. The owned HWND supplies the custom
        // outer extent; WM_WINDOWPOSCHANGED synchronizes managed bounds.
        if(IsHandleCreated&&Height!=requestedHeight_)FieldNative::SetWindowPos(Handle,IntPtr::Zero,0,0,Width,requestedHeight_,0x16);
    }finally{sizing_=false;}
}
void OdysseyNumericUpDown::OnHandleCreated(EventArgs^ e)
{int height=requestedHeight_;NumericUpDown::OnHandleCreated(e);if(height>0)SetBoundsCore(Left,Top,Width,height,BoundsSpecified::Height);}
void OdysseyNumericUpDown::OnFontChanged(EventArgs^ e)
{
    // UpDownBase updates the native edit font but also resets its outer height
    // to PreferredHeight. Keep the caller's extent; later explicit DPI bounds
    // still update requestedHeight_ through SetBoundsCore.
    int height=requestedHeight_;NumericUpDown::OnFontChanged(e);
    if(height>0)SetBoundsCore(Left,Top,Width,height,BoundsSpecified::Height);
    PerformLayout();
}
void OdysseyNumericUpDown::OnTextBoxResize(Object^,EventArgs^){if(!arranging_&&!sizing_)PerformLayout();}
void OdysseyNumericUpDown::OnLayout(LayoutEventArgs^ e)
{
    NumericUpDown::OnLayout(e);if(arranging_||buttons_==nullptr||nativeButtons_==nullptr)return;
    arranging_=true;
    try{
        int inset=BorderStyle==System::Windows::Forms::BorderStyle::None?0:OdysseyThemeManager::Scale(this,2);
        int spin=Math::Min(Math::Max(0,ClientSize.Width-inset*2),OdysseyThemeManager::Scale(this,18));
        bool left=(UpDownAlign==LeftRightAlignment::Left)^(RightToLeft==System::Windows::Forms::RightToLeft::Yes);
        nativeButtons_->Bounds=Rectangle(left?inset:ClientSize.Width-inset-spin,inset,spin,Math::Max(0,ClientSize.Height-inset*2));
        for each(Control^ child in Controls)if(dynamic_cast<TextBox^>(child)!=nullptr)
            child->Bounds=Rectangle(left?inset+spin:inset,Math::Max(inset,(ClientSize.Height-child->Height)/2),Math::Max(0,ClientSize.Width-inset*2-spin),child->Height);
        buttons_->Bounds=nativeButtons_->Bounds;nativeButtons_->Visible=false;buttons_->BringToFront();
    }
    finally{arranging_=false;}
}
void OdysseyNumericUpDown::OnPaint(PaintEventArgs^ e)
{
    NumericUpDown::OnPaint(e);
    auto g=e->Graphics;auto saved=g->Save();
    try
    {
        for each(Control^ child in Controls)if(child->Visible)g->ExcludeClip(child->Bounds);
        g->FillRectangle(OdysseyDrawing::Brush(BackColor),ClientRectangle);
        if(!ButtonBounds.IsEmpty&&ButtonBounds.Left<Width/2){g->TranslateTransform((float)Width,0);g->ScaleTransform(-1,1);}
        OdysseyFieldArtwork::Field(g,ClientRectangle,"NumericUpDown",ButtonBounds.Width,Enabled,ContainsFocus);
    }
    finally{g->Restore(saved);}
    // The base paint event and the component frame share the same back buffer.
}
void OdysseyNumericUpDown::OnGotFocus(EventArgs^ e){NumericUpDown::OnGotFocus(e);Invalidate(true);}
void OdysseyNumericUpDown::OnLostFocus(EventArgs^ e){NumericUpDown::OnLostFocus(e);Invalidate(true);}
void OdysseyNumericUpDown::OnEnabledChanged(EventArgs^ e){NumericUpDown::OnEnabledChanged(e);Invalidate(true);}
void OdysseyFieldArtwork::ApplyColors(Control^ control)
{
    if(dynamic_cast<ComboBox^>(control)!=nullptr||dynamic_cast<NumericUpDown^>(control)!=nullptr)
    {
        auto palette=OdysseyThemeManager::Palette;
        if(control->BackColor!=palette->Panel)control->BackColor=palette->Panel;
        if(control->ForeColor!=palette->Text)control->ForeColor=palette->Text;
        if(dynamic_cast<NumericUpDown^>(control)!=nullptr)for each(Control^ child in control->Controls)
        {
            if(child->BackColor!=palette->Panel)child->BackColor=palette->Panel;
            if(child->ForeColor!=palette->Text)child->ForeColor=palette->Text;
        }
    }
}
void OdysseyFieldArtwork::Attach(Control^ control)
{
    // Compatibility entry point for theme application. Rendering belongs to the
    // derived control; discovery never subclasses arbitrary native windows.
    if(control==nullptr||control->IsDisposed)return;
    if(dynamic_cast<OdysseyComboBox^>(control)!=nullptr||dynamic_cast<OdysseyNumericUpDown^>(control)!=nullptr)ApplyColors(control);
}
}}
