#include "OdysseyStandard.h"
#include "OdysseyUI.h"
#include "OdysseyNavigation.h"
using namespace System::Runtime::InteropServices;
using namespace System::Runtime::CompilerServices;
namespace OdysseyLipSync { namespace UI {
static void StandardPart(Graphics^ g,Image^ image,Rectangle source,Rectangle target)
{
    if(target.Width>0&&target.Height>0)g->DrawImage(image,target,source,GraphicsUnit::Pixel);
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
    e->Graphics->FillRectangle(OdysseyDrawing::Brush(Color::FromArgb(252,252,252)),e->Bounds);
    Surface(e->Graphics,e->Bounds,"ListItem",state);
    if(selected&&focused&&list->Enabled)
        ControlPaint::DrawFocusRectangle(e->Graphics,Rectangle::Inflate(e->Bounds,-4,-2),Color::White,Color::FromArgb(13,48,78));
    return !list->Enabled?SystemColors::GrayText:selected?Color::FromArgb(252,252,252):Color::FromArgb(13,48,78);
}
[StructLayout(LayoutKind::Sequential)] value struct StandardRect {int Left,Top,Right,Bottom;};
ref class StandardWindow sealed : NativeWindow
{
public:
    static ConditionalWeakTable<Control^,StandardWindow^>^ Windows=gcnew ConditionalWeakTable<Control^,StandardWindow^>();
    StandardWindow(Control^ control)
    {
        control_=control;hotItem_=-1;
        control->HandleCreated+=gcnew EventHandler(this,&StandardWindow::Created);
        control->HandleDestroyed+=gcnew EventHandler(this,&StandardWindow::Destroyed);
        control->Disposed+=gcnew EventHandler(this,&StandardWindow::Disposed);
        control->MouseEnter+=gcnew EventHandler(this,&StandardWindow::Changed);
        control->MouseLeave+=gcnew EventHandler(this,&StandardWindow::Changed);
        control->EnabledChanged+=gcnew EventHandler(this,&StandardWindow::Changed);
        control->MouseMove+=gcnew MouseEventHandler(this,&StandardWindow::Moved);
        auto list=dynamic_cast<ListBox^>(control);
        if(list!=nullptr&&list->DrawMode==DrawMode::Normal)
        {
            ownsItems_=true;list->DrawMode=DrawMode::OwnerDrawFixed;list->ItemHeight=Math::Max(18,list->Font->Height+4);
            list->DrawItem+=gcnew DrawItemEventHandler(this,&StandardWindow::DrawItem);
            list->FontChanged+=gcnew EventHandler(this,&StandardWindow::FontChanged);
        }
        OdysseyStandardArtwork::ApplyColors(control);
        if(control->IsHandleCreated)Created(control,EventArgs::Empty);
    }
protected:
    virtual void WndProc(Message% m) override
    {
        int message=m.Msg;
        NativeWindow::WndProc(m);
        if(message==0xA){control_->Invalidate();return;} // Coalesce enable-state painting across the workspace.
        if(message==0x317)Paint(m.WParam);
        else if(message==0xF||message==0x85||message==0x5||message==0x7||message==0x8)Paint(IntPtr::Zero);
    }
private:
    Control^ control_;bool painting_,ownsItems_;int hotItem_;
    [DllImport("user32.dll")] static IntPtr GetWindowDC(IntPtr window);
    [DllImport("user32.dll")] static bool IsWindowVisible(IntPtr window);
    [DllImport("user32.dll")] static int ReleaseDC(IntPtr window,IntPtr dc);
    [DllImport("user32.dll")] static bool GetWindowRect(IntPtr window,StandardRect% bounds);
    void Created(Object^,EventArgs^){if(Handle!=IntPtr::Zero)ReleaseHandle();AssignHandle(control_->Handle);}
    void Destroyed(Object^,EventArgs^){ReleaseHandle();}
    void Changed(Object^,EventArgs^){if(control_!=nullptr&&!control_->IsDisposed){hotItem_=-1;control_->Invalidate();}}
    void FontChanged(Object^,EventArgs^){auto list=safe_cast<ListBox^>(control_);list->ItemHeight=Math::Max(18,list->Font->Height+4);}
    void Moved(Object^,MouseEventArgs^ e)
    {
        auto list=dynamic_cast<ListBox^>(control_);if(list==nullptr)return;
        int index=list->IndexFromPoint(e->Location);if(index==hotItem_)return;
        int previous=hotItem_;hotItem_=index;
        if(previous>=0&&previous<list->Items->Count)list->Invalidate(list->GetItemRectangle(previous));
        if(index>=0)list->Invalidate(list->GetItemRectangle(index));
    }
    void DrawItem(Object^ sender,DrawItemEventArgs^ e)
    {
        auto list=safe_cast<ListBox^>(sender);if(e->Index<0||e->Index>=list->Items->Count)return;
        auto color=OdysseyStandardArtwork::ListItem(list,e);
        auto bounds=e->Bounds;bounds.X+=6;bounds.Width=Math::Max(0,bounds.Width-10);
        TextRenderer::DrawText(e->Graphics,list->GetItemText(list->Items[e->Index]),list->Font,bounds,color,
            TextFormatFlags::VerticalCenter|TextFormatFlags::NoPrefix|TextFormatFlags::EndEllipsis|
            (list->RightToLeft==RightToLeft::Yes?TextFormatFlags::Right|TextFormatFlags::RightToLeft:TextFormatFlags::Left));
    }
    void Disposed(Object^ sender,EventArgs^)
    {
        auto control=safe_cast<Control^>(sender);
        control->HandleCreated-=gcnew EventHandler(this,&StandardWindow::Created);control->HandleDestroyed-=gcnew EventHandler(this,&StandardWindow::Destroyed);
        control->Disposed-=gcnew EventHandler(this,&StandardWindow::Disposed);control->MouseEnter-=gcnew EventHandler(this,&StandardWindow::Changed);
        control->MouseLeave-=gcnew EventHandler(this,&StandardWindow::Changed);control->EnabledChanged-=gcnew EventHandler(this,&StandardWindow::Changed);
        control->MouseMove-=gcnew MouseEventHandler(this,&StandardWindow::Moved);
        auto list=dynamic_cast<ListBox^>(control);
        if(list!=nullptr&&ownsItems_){list->DrawItem-=gcnew DrawItemEventHandler(this,&StandardWindow::DrawItem);list->FontChanged-=gcnew EventHandler(this,&StandardWindow::FontChanged);}
        ReleaseHandle();control_=nullptr;Windows->Remove(control);
    }
    void Paint(IntPtr target)
    {
        if(painting_||control_==nullptr||control_->IsDisposed||!control_->IsHandleCreated||(target==IntPtr::Zero&&(!control_->Visible||!IsWindowVisible(control_->Handle))))return;
        auto text=dynamic_cast<TextBoxBase^>(control_);auto list=dynamic_cast<ListBox^>(control_);
        auto tree=dynamic_cast<TreeView^>(control_);auto view=dynamic_cast<ListView^>(control_);
        auto style=text!=nullptr?text->BorderStyle:list!=nullptr?list->BorderStyle:tree!=nullptr?tree->BorderStyle:view->BorderStyle;
        if(style==BorderStyle::None)return;
        painting_=true;IntPtr dc=target;Graphics^ graphics=nullptr;
        try
        {
            StandardRect window;if(!GetWindowRect(control_->Handle,window))return;
            if(dc==IntPtr::Zero)dc=GetWindowDC(control_->Handle);if(dc==IntPtr::Zero)return;
            graphics=Graphics::FromHdc(dc);auto saved=graphics->Save();
            try
            {
                Rectangle bounds(0,0,window.Right-window.Left,window.Bottom-window.Top);
                int edge=style==BorderStyle::FixedSingle?1:2;
                // Paint only the native frame, leaving text, caret, IME and scrollbars untouched.
                graphics->ExcludeClip(Rectangle::Inflate(bounds,-edge,-edge));
                graphics->FillRectangle(OdysseyDrawing::Brush(control_->Parent==nullptr?control_->BackColor:control_->Parent->BackColor),bounds);
                bool hot=control_->ClientRectangle.Contains(control_->PointToClient(Control::MousePosition));
                String^ state=!control_->Enabled?"Disabled":control_->ContainsFocus?"Focused":hot?"Hovered":"Enabled";
                if(tree!=nullptr||view!=nullptr)OdysseyNavigationArtwork::Surface(graphics,bounds,tree!=nullptr?"TreeView":"ListView",state);
                else OdysseyStandardArtwork::Surface(graphics,bounds,list!=nullptr?"ListBox":"TextBox",state);
            }
            finally{graphics->Restore(saved);}
        }
        finally{delete graphics;if(target==IntPtr::Zero&&dc!=IntPtr::Zero)ReleaseDC(control_->Handle,dc);painting_=false;}
    }
};
void OdysseyStandardArtwork::ApplyColors(Control^ control)
{
    if((dynamic_cast<TextBox^>(control)!=nullptr&&dynamic_cast<UpDownBase^>(control->Parent)==nullptr)||dynamic_cast<ListBox^>(control)!=nullptr)
    {
        Color background=Color::FromArgb(252,252,252),foreground=Color::FromArgb(13,48,78);
        if(control->BackColor!=background)control->BackColor=background;if(control->ForeColor!=foreground)control->ForeColor=foreground;
    }
}
void OdysseyStandardArtwork::Attach(Control^ control)
{
    if(control==nullptr||control->IsDisposed)return;
    // Numeric/combobox child edits belong to their field renderer.
    bool supported=(dynamic_cast<TextBoxBase^>(control)!=nullptr&&dynamic_cast<UpDownBase^>(control->Parent)==nullptr&&dynamic_cast<ComboBox^>(control->Parent)==nullptr)||
        (dynamic_cast<ListBox^>(control)!=nullptr&&dynamic_cast<CheckedListBox^>(control)==nullptr)||dynamic_cast<TreeView^>(control)!=nullptr||dynamic_cast<ListView^>(control)!=nullptr;
    if(!supported)return;
    StandardWindow^ existing;if(!StandardWindow::Windows->TryGetValue(control,existing))StandardWindow::Windows->Add(control,gcnew StandardWindow(control));
}
}}
