#include "OdysseyFields.h"
#include "OdysseyUI.h"
using namespace System::Runtime::InteropServices;
using namespace System::Runtime::CompilerServices;
namespace OdysseyLipSync { namespace UI {
static String^ FieldState(bool enabled,bool selected){return !enabled?"_Disabled":selected?"_Selected":"_Enabled";}
static void FieldPart(Graphics^ g,Image^ image,RectangleF source,RectangleF target)
{
    if(target.Width>0&&target.Height>0)g->DrawImage(image,target,source,GraphicsUnit::Pixel);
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
        g->FillRectangle(OdysseyDrawing::Brush(Color::FromArgb(252,252,252)),bounds);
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
        g->FillRectangle(OdysseyDrawing::Brush(Color::FromArgb(252,252,252)),bounds);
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
        g->FillRectangle(OdysseyDrawing::Brush(Color::FromArgb(252,252,252)),bounds);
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
ref class FieldWindow sealed : NativeWindow
{
public:
    static ConditionalWeakTable<Control^,FieldWindow^>^ Windows=gcnew ConditionalWeakTable<Control^,FieldWindow^>();
    FieldWindow(Control^ control)
    {
        control_=control;pressed_=-1;
        control->HandleCreated+=gcnew EventHandler(this,&FieldWindow::Created);
        control->HandleDestroyed+=gcnew EventHandler(this,&FieldWindow::Destroyed);
        control->Disposed+=gcnew EventHandler(this,&FieldWindow::Disposed);
        control->Enter+=gcnew EventHandler(this,&FieldWindow::Changed);
        control->Leave+=gcnew EventHandler(this,&FieldWindow::Changed);
        control->EnabledChanged+=gcnew EventHandler(this,&FieldWindow::Changed);
        auto combo=dynamic_cast<ComboBox^>(control);
        if(combo!=nullptr&&combo->DrawMode==System::Windows::Forms::DrawMode::Normal)
        {
            ownsItems_=true;combo->DrawMode=System::Windows::Forms::DrawMode::OwnerDrawFixed;
            combo->ItemHeight=Math::Max(16,combo->Font->Height+2);
            combo->DrawItem+=gcnew DrawItemEventHandler(this,&FieldWindow::DrawItem);
            combo->DropDown+=gcnew EventHandler(this,&FieldWindow::Changed);
            combo->DropDownClosed+=gcnew EventHandler(this,&FieldWindow::Changed);
        }
        if(control->IsHandleCreated)Created(control,EventArgs::Empty);
    }
protected:
    virtual void WndProc(Message% m) override
    {
        int message=m.Msg;
        if(message==0x201&&IsButtons())pressed_=((short)((m.LParam.ToInt64()>>16)&0xffff)<control_->Height/2)?0:1;
        if(message==0x202||message==0x215)pressed_=-1;
        NativeWindow::WndProc(m);
        if(message==0xA){control_->Invalidate();return;} // Coalesce enable-state painting across the workspace.
        if(message==0x317||message==0x318)Paint(m.WParam);
        else if(message==0xF||message==0x85||message==0x5||message==0x7||message==0x8||
            message==0x200||message==0x2A3||message==0x201||message==0x202||message==0x215||message==0x14F)
            Paint(IntPtr::Zero);
    }
private:
    Control^ control_;bool painting_,ownsItems_;int pressed_;
    [DllImport("user32.dll")] static bool IsWindowVisible(IntPtr window);
    [DllImport("user32.dll")] static IntPtr GetDC(IntPtr window);
    [DllImport("user32.dll")] static int ReleaseDC(IntPtr window,IntPtr dc);
    [DllImport("user32.dll")] static bool GetComboBoxInfo(IntPtr window,ComboGeometry% info);
    bool IsButtons(){return control_!=nullptr&&control_->GetType()->Name=="UpDownButtons"&&dynamic_cast<NumericUpDown^>(control_->Parent)!=nullptr;}
    void Created(Object^,EventArgs^){if(Handle!=IntPtr::Zero)ReleaseHandle();AssignHandle(control_->Handle);}
    void Destroyed(Object^,EventArgs^){pressed_=-1;ReleaseHandle();}
    void Changed(Object^,EventArgs^)
    {
        if(control_==nullptr||control_->IsDisposed)return;
        control_->Invalidate();for each(Control^ child in control_->Controls)child->Invalidate();
    }
    void Disposed(Object^ sender,EventArgs^)
    {
        auto control=safe_cast<Control^>(sender);
        control->HandleCreated-=gcnew EventHandler(this,&FieldWindow::Created);control->HandleDestroyed-=gcnew EventHandler(this,&FieldWindow::Destroyed);
        control->Disposed-=gcnew EventHandler(this,&FieldWindow::Disposed);control->Enter-=gcnew EventHandler(this,&FieldWindow::Changed);
        control->Leave-=gcnew EventHandler(this,&FieldWindow::Changed);control->EnabledChanged-=gcnew EventHandler(this,&FieldWindow::Changed);
        auto combo=dynamic_cast<ComboBox^>(control);
        if(combo!=nullptr&&ownsItems_){combo->DrawItem-=gcnew DrawItemEventHandler(this,&FieldWindow::DrawItem);combo->DropDown-=gcnew EventHandler(this,&FieldWindow::Changed);combo->DropDownClosed-=gcnew EventHandler(this,&FieldWindow::Changed);}
        ReleaseHandle();control_=nullptr;Windows->Remove(control);
    }
    void DrawItem(Object^ sender,DrawItemEventArgs^ e)
    {
        auto combo=safe_cast<ComboBox^>(sender);bool selected=(e->State&DrawItemState::Selected)==DrawItemState::Selected;
        OdysseyFieldArtwork::MenuItem(e->Graphics,e->Bounds,combo->Enabled,selected);
        String^ text=e->Index>=0?combo->GetItemText(combo->Items[e->Index]):combo->Text;
        auto bounds=e->Bounds;bounds.X+=4;bounds.Width=Math::Max(0,bounds.Width-8);
        TextRenderer::DrawText(e->Graphics,text,combo->Font,bounds,!combo->Enabled?OdysseyThemeManager::Palette->DisabledText:selected?Color::FromArgb(252,252,252):Color::FromArgb(13,48,78),TextFormatFlags::VerticalCenter|TextFormatFlags::SingleLine|TextFormatFlags::EndEllipsis|TextFormatFlags::NoPrefix);
        e->DrawFocusRectangle();
    }
    void Paint(IntPtr target)
    {
        if(painting_||control_==nullptr||control_->IsDisposed||Handle==IntPtr::Zero||(target==IntPtr::Zero&&(!control_->Visible||!IsWindowVisible(Handle))))return;
        painting_=true;IntPtr window=Handle,dc=target;Graphics^ graphics=nullptr;
        try
        {
            OdysseyFieldArtwork::ApplyColors(control_);
            if(dc==IntPtr::Zero)dc=GetDC(window);if(dc==IntPtr::Zero)return;
            graphics=Graphics::FromHdc(dc);
            auto combo=dynamic_cast<ComboBox^>(control_);auto number=dynamic_cast<NumericUpDown^>(control_);
            if(combo!=nullptr)
            {
                if(combo->DropDownStyle==ComboBoxStyle::Simple)return;
                ComboGeometry info;info.Size=Marshal::SizeOf(ComboGeometry::typeid);
                if(!GetComboBoxInfo(window,info))return;
                if(combo->DropDownStyle==ComboBoxStyle::DropDown)graphics->ExcludeClip(Rectangle(info.Item.Left,info.Item.Top,info.Item.Right-info.Item.Left,info.Item.Bottom-info.Item.Top));
                OdysseyFieldArtwork::Field(graphics,combo->ClientRectangle,"ComboBox",combo->ClientSize.Width-info.Button.Left,combo->Enabled,combo->ContainsFocus||combo->DroppedDown);
                if(combo->DropDownStyle==ComboBoxStyle::DropDownList)
                {
                    auto bounds=Rectangle(4,2,Math::Max(0,info.Button.Left-7),Math::Max(0,combo->Height-4));
                    TextRenderer::DrawText(graphics,combo->Text,combo->Font,bounds,combo->Enabled?Color::FromArgb(13,48,78):OdysseyThemeManager::Palette->DisabledText,TextFormatFlags::VerticalCenter|TextFormatFlags::SingleLine|TextFormatFlags::EndEllipsis|TextFormatFlags::NoPrefix);
                }
            }
            else if(number!=nullptr)
            {
                int button=SystemInformation::VerticalScrollBarWidth;
                for each(Control^ child in number->Controls){graphics->ExcludeClip(child->Bounds);if(child->GetType()->Name=="UpDownButtons")button=number->Width-child->Left;}
                OdysseyFieldArtwork::Field(graphics,number->ClientRectangle,"NumericUpDown",button,number->Enabled,number->ContainsFocus);
            }
            else if(IsButtons())
            {
                auto parent=safe_cast<NumericUpDown^>(control_->Parent);auto bounds=control_->ClientRectangle;
                graphics->Clear(Color::FromArgb(252,252,252));graphics->InterpolationMode=Drawing2D::InterpolationMode::HighQualityBicubic;graphics->PixelOffsetMode=Drawing2D::PixelOffsetMode::HighQuality;
                FieldPart(graphics,OdysseyIconRegistry::GetFieldComponent("NumericUpDown","NumericUpDown"+FieldState(parent->Enabled,parent->ContainsFocus)),RectangleF(190,100,48,56),bounds);
                if(pressed_>=0&&parent->Enabled)
                {
                    int half=bounds.Height/2;String^ name=pressed_==0?"NumericUpButton_Selected":"NumericDownButton_Selected";
                    FieldPart(graphics,OdysseyIconRegistry::GetFieldComponent("Buttons",name),RectangleF(22,77,212,102),Rectangle(0,pressed_==0?0:half,bounds.Width,pressed_==0?half:bounds.Height-half));
                }
            }
        }
        finally{delete graphics;if(target==IntPtr::Zero&&dc!=IntPtr::Zero)ReleaseDC(window,dc);painting_=false;}
    }
};
void OdysseyFieldArtwork::ApplyColors(Control^ control)
{
    if(dynamic_cast<ComboBox^>(control)!=nullptr||dynamic_cast<NumericUpDown^>(control)!=nullptr||dynamic_cast<NumericUpDown^>(control->Parent)!=nullptr)
    {
        Color background=Color::FromArgb(252,252,252),foreground=Color::FromArgb(13,48,78);
        if(control->BackColor!=background)control->BackColor=background;if(control->ForeColor!=foreground)control->ForeColor=foreground;
        if(dynamic_cast<NumericUpDown^>(control)!=nullptr)for each(Control^ child in control->Controls){if(child->BackColor!=background)child->BackColor=background;if(child->ForeColor!=foreground)child->ForeColor=foreground;}
    }
}
void OdysseyFieldArtwork::Attach(Control^ control)
{
    if(control==nullptr||control->IsDisposed)return;
    bool supported=dynamic_cast<ComboBox^>(control)!=nullptr||dynamic_cast<NumericUpDown^>(control)!=nullptr||
        (control->GetType()->Name=="UpDownButtons"&&dynamic_cast<NumericUpDown^>(control->Parent)!=nullptr);
    if(!supported)return;
    FieldWindow^ existing;if(!FieldWindow::Windows->TryGetValue(control,existing))FieldWindow::Windows->Add(control,gcnew FieldWindow(control));
    if(dynamic_cast<NumericUpDown^>(control)!=nullptr)for each(Control^ child in control->Controls)Attach(child);
}
}}
