#include "OdysseyChromeArtwork.h"
#include "OdysseyUI.h"
#include "OdysseyArtworkRenderer.h"
using namespace System::Collections::Generic;
using namespace System::Runtime::CompilerServices;
namespace OdysseyLipSync { namespace UI {
static void ChromePart(Graphics^ g,Image^ image,Rectangle source,Rectangle target)
{
    if(target.Width>0&&target.Height>0)OdysseyArtworkRenderer::DrawImage(g,image,target,source);
}
static void RenderChrome(Graphics^ g,Rectangle bounds,String^ kind,String^ state)
{
    String^ folder;Rectangle source;int corner=8,edge=3;
    bool focused=state=="Focused",outlined=focused||state=="Hovered";
    if(kind=="ContextMenu"){folder="ContextMenus";source=Rectangle(14,31,228,194);state=state=="Disabled"?state:"Enabled";}
    else if(kind=="ContextMenuItem"){folder="ContextMenuItems";source=outlined?Rectangle(14,98,228,60):Rectangle(16,100,224,56);}
    else if(kind=="MenuBarItem"){folder="MenuBarItems";source=focused?Rectangle(14,100,228,56):Rectangle(16,102,224,52);}
    else if(kind=="MenuBar"){folder="MenuBars";source=Rectangle(14,102,228,52);state=state=="Disabled"?state:"Enabled";}
    else if(kind=="StatusBar"){folder="StatusBars";source=Rectangle(14,104,228,48);state=state=="Disabled"?state:"Enabled";}
    else if(kind=="StatusItem"){folder="StatusItems";source=focused?Rectangle(14,104,228,48):Rectangle(16,106,224,44);}
    else if(kind=="ToolbarButton"){folder="ToolbarButtons";source=Rectangle(19,19,218,218);corner=22;edge=4;}
    else if(kind=="Toolbar"){folder="Toolbars";source=Rectangle(14,97,228,62);state=state=="Disabled"?state:"Enabled";}
    else {folder="Tooltips";source=Rectangle(16,91,224,74);edge=4;}
    auto image=OdysseyIconRegistry::GetChromeComponent(folder,kind+"_"+state);
    bool tip=folder=="Tooltips";
    Rectangle target=bounds;
    int pointer=kind=="TooltipPlain"||!tip?0:Math::Min(8,bounds.Height/3);
    if(pointer>0){target.Height-=pointer;if(kind=="TooltipPointerTop")target.Y+=pointer;}
    edge=Math::Min(edge,Math::Min(target.Width/2,target.Height/2));
    for(int row=0;row<3;++row)for(int col=0;col<3;++col)
    {
        int sx=col==0?source.Left:col==1?source.Left+corner:source.Right-corner;
        int sy=row==0?source.Top:row==1?source.Top+corner:source.Bottom-corner;
        int sw=col==1?source.Width-2*corner:corner,sh=row==1?source.Height-2*corner:corner;
        // The container PNGs contain example items/separators. Sample only clean
        // outer edges; actual native items, separators and grips are painted later.
        if(kind=="ContextMenu"&&row==1){sy=48;sh=20;}
        if(kind=="StatusBar"&&col==1){sx=24;sw=24;}
        if(kind=="Toolbar")
        {
            if(col==1){sx=57;sw=2;}
            if(row==1){sy=110;sh=30;if(col==0){sx=14;sw=5;}else if(col==2){sx=237;sw=5;}}
        }
        int dx=col==0?target.Left:col==1?target.Left+edge:target.Right-edge;
        int dy=row==0?target.Top:row==1?target.Top+edge:target.Bottom-edge;
        ChromePart(g,image,Rectangle(sx,sy,sw,sh),Rectangle(dx,dy,col==1?target.Width-2*edge:edge,row==1?target.Height-2*edge:edge));
    }
    if(pointer>0)
        ChromePart(g,image,kind=="TooltipPointerTop"?Rectangle(110,74,36,18):Rectangle(110,164,36,18),Rectangle(bounds.X+bounds.Width/2-pointer,kind=="TooltipPointerTop"?bounds.Top:target.Bottom-1,pointer*2,pointer+1));
}
ref class ChromeCache abstract sealed
{
public:
    static Dictionary<String^,Bitmap^>^ Images=gcnew Dictionary<String^,Bitmap^>();
    static Queue<String^>^ Order=gcnew Queue<String^>();
    static long long Bytes;
};
void OdysseyChromeArtwork::Surface(Graphics^ g,Rectangle bounds,String^ kind,String^ state)
{
    if(bounds.Width<=0||bounds.Height<=0)return;
    long long bytes=(long long)bounds.Width*bounds.Height*4;
    if(bytes>8*1024*1024){auto saved=g->Save();try{g->SetClip(bounds);RenderChrome(g,bounds,kind,state);}finally{g->Restore(saved);}return;}
    String^ key=OdysseyThemeManager::Revision+"/"+kind+"/"+state+"/"+bounds.Width+"x"+bounds.Height;
    Bitmap^ image;
    if(!ChromeCache::Images->TryGetValue(key,image))
    {
        while(ChromeCache::Order->Count>0&&(ChromeCache::Bytes+bytes>16*1024*1024||ChromeCache::Images->Count>=192))
        {
            auto oldest=ChromeCache::Order->Dequeue();auto expired=ChromeCache::Images[oldest];
            ChromeCache::Bytes-=(long long)expired->Width*expired->Height*4;ChromeCache::Images->Remove(oldest);delete expired;
        }
        image=gcnew Bitmap(bounds.Width,bounds.Height,Imaging::PixelFormat::Format32bppPArgb);auto graphics=Graphics::FromImage(image);
        try{RenderChrome(graphics,Rectangle(Point::Empty,bounds.Size),kind,state);}
        catch(Exception^){delete image;throw;}
        finally{delete graphics;}
        ChromeCache::Images->Add(key,image);ChromeCache::Order->Enqueue(key);ChromeCache::Bytes+=bytes;
    }
    g->DrawImageUnscaled(image,bounds.Location);
}
void OdysseyChromeArtwork::Symbol(Graphics^ g,Rectangle bounds,String^ kind,String^ state,bool mirror,bool vertical)
{
    if(bounds.Width<=0||bounds.Height<=0)return;
    String^ folder=kind=="ContextSubmenuArrow"?"ContextMenuArrows":kind=="ToolbarOverflow"?"ToolbarOverflow":kind=="StatusResizeGrip"?"StatusResizeGrips":kind=="StatusSeparator"?"StatusSeparators":"ContextMenuSeparators";
    if(kind=="StatusResizeGrip"||kind=="StatusSeparator"||kind=="ContextMenuSeparator")state=state=="Disabled"?state:"Enabled";
    auto image=OdysseyIconRegistry::GetChromeComponent(folder,kind+"_"+state);
    Rectangle source=kind=="ContextSubmenuArrow"?Rectangle(87,41,82,174):kind=="ToolbarOverflow"?Rectangle(35,55,154,146):kind=="StatusResizeGrip"?Rectangle(71,71,149,149):kind=="StatusSeparator"?Rectangle(126,16,4,224):Rectangle(16,126,224,4);
    auto saved=g->Save();
    try
    {
        g->TranslateTransform(bounds.X+bounds.Width/2.0f,bounds.Y+bounds.Height/2.0f);
        if(mirror)g->ScaleTransform(-1.0f,1.0f);if(vertical)g->RotateTransform(90.0f);
        float width=vertical?(float)bounds.Height:(float)bounds.Width,height=vertical?(float)bounds.Width:(float)bounds.Height;
        if(kind!="ContextMenuSeparator"&&kind!="StatusSeparator")
        {float scale=Math::Min(width/source.Width,height/source.Height);width=source.Width*scale;height=source.Height*scale;}
        g->InterpolationMode=Drawing2D::InterpolationMode::HighQualityBicubic;
        g->DrawImage(image,RectangleF(-width/2,-height/2,width,height),source,GraphicsUnit::Pixel);
    }
    finally{g->Restore(saved);}
}
String^ OdysseyChromeArtwork::State(ToolStripItem^ item)
{
    if(!item->Enabled)return "Disabled";
    auto button=dynamic_cast<ToolStripButton^>(item);
    auto drop=dynamic_cast<ToolStripDropDownItem^>(item);
    // OnRenderItemCheck draws the menu tick. Keep the row free for hover and keyboard focus.
    if(item->Pressed||(button!=nullptr&&button->Checked)||(drop!=nullptr&&drop->HasDropDownItems&&drop->DropDown->Visible))return "Selected";
    auto owner=item->GetCurrentParent();
    bool hot=owner!=nullptr&&owner->Visible&&item->Bounds.Contains(owner->PointToClient(Control::MousePosition));
    if(hot)return "Hovered";
    return item->Selected?"Focused":"Enabled";
}
Color OdysseyChromeArtwork::Foreground(ToolStripItem^ item)
{
    auto state=State(item);
    bool context=dynamic_cast<ToolStripDropDown^>(item->GetCurrentParent())!=nullptr&&dynamic_cast<ToolStripMenuItem^>(item)!=nullptr;
    if(dynamic_cast<ToolStripLabel^>(item)!=nullptr&&dynamic_cast<ToolStripStatusLabel^>(item)==nullptr)state=item->Enabled?"Enabled":"Disabled";
    return state=="Disabled"?OdysseyThemeManager::Palette->DisabledText:state=="Selected"||(state=="Hovered"&&!context)?OdysseyThemeManager::Palette->BrandWhite:OdysseyThemeManager::Palette->Text;
}
ref class TipArtwork sealed
{
public:
    static ConditionalWeakTable<ToolTip^,TipArtwork^>^ Tips=gcnew ConditionalWeakTable<ToolTip^,TipArtwork^>();
    TipArtwork(ToolTip^ tip)
    {
        tip_=tip;tip->OwnerDraw=true;tip->Draw+=gcnew DrawToolTipEventHandler(this,&TipArtwork::Draw);
        tip->Popup+=gcnew PopupEventHandler(this,&TipArtwork::Popup);tip->Disposed+=gcnew EventHandler(this,&TipArtwork::Disposed);
    }
private:
    ToolTip^ tip_;
    void Popup(Object^,PopupEventArgs^ e)
    {
        // Retain native placement, delay, cancellation and text. Owner drawing only
        // adds breathing room; wrapped native text already has its measured height.
        e->ToolTipSize=Drawing::Size(e->ToolTipSize.Width+12,e->ToolTipSize.Height+10);
    }
    void Draw(Object^,DrawToolTipEventArgs^ e)
    {
        bool enabled=e->AssociatedControl==nullptr||e->AssociatedControl->Enabled;
        e->Graphics->FillRectangle(OdysseyDrawing::Brush(OdysseyThemeManager::Palette->Panel),e->Bounds);
        OdysseyChromeArtwork::Surface(e->Graphics,e->Bounds,"TooltipPlain",enabled?"Enabled":"Disabled");
        auto bounds=Rectangle::Inflate(e->Bounds,-7,-5);auto font=e->Font;auto color=enabled?OdysseyThemeManager::Palette->BrandWhite:OdysseyThemeManager::Palette->DisabledText;
        if(!String::IsNullOrEmpty(tip_->ToolTipTitle))
        {
            auto bold=gcnew Drawing::Font(font,FontStyle::Bold);
            try{TextRenderer::DrawText(e->Graphics,tip_->ToolTipTitle,bold,Rectangle(bounds.X,bounds.Y,bounds.Width,bold->Height+3),color,TextFormatFlags::NoPrefix|TextFormatFlags::EndEllipsis);bounds.Y+=bold->Height+3;bounds.Height-=bold->Height+3;}
            finally{delete bold;}
        }
        TextRenderer::DrawText(e->Graphics,e->ToolTipText,font,bounds,color,TextFormatFlags::NoPrefix|TextFormatFlags::WordBreak|TextFormatFlags::VerticalCenter);
    }
    void Disposed(Object^,EventArgs^)
    {
        tip_->Draw-=gcnew DrawToolTipEventHandler(this,&TipArtwork::Draw);tip_->Popup-=gcnew PopupEventHandler(this,&TipArtwork::Popup);
        tip_->Disposed-=gcnew EventHandler(this,&TipArtwork::Disposed);Tips->Remove(tip_);tip_=nullptr;
    }
};
void OdysseyChromeArtwork::AttachToolTip(ToolTip^ tip)
{
    if(tip==nullptr)return;TipArtwork^ binding;if(!TipArtwork::Tips->TryGetValue(tip,binding))TipArtwork::Tips->Add(tip,gcnew TipArtwork(tip));
}
ref class StripArtwork sealed
{
public:
    static ConditionalWeakTable<ToolStrip^,StripArtwork^>^ Strips=gcnew ConditionalWeakTable<ToolStrip^,StripArtwork^>();
    StripArtwork(ToolStrip^ strip)
    {
        strip_=strip;strip->MouseMove+=gcnew MouseEventHandler(this,&StripArtwork::Move);
        strip->MouseLeave+=gcnew EventHandler(this,&StripArtwork::Leave);strip->Disposed+=gcnew EventHandler(this,&StripArtwork::Disposed);
    }
    void Tooltips()
    {
        if(tipsReady_||!strip_->ShowItemToolTips)return;
        // .NET Framework ToolStrip owns its native ToolTip internally. Reuse that
        // component so automatic item tips keep their timing and keyboard behavior.
        auto property=ToolStrip::typeid->GetProperty("ToolTip",Reflection::BindingFlags::Instance|Reflection::BindingFlags::NonPublic);
        if(property!=nullptr){auto tip=dynamic_cast<ToolTip^>(property->GetValue(strip_,nullptr));OdysseyChromeArtwork::AttachToolTip(tip);tipsReady_=tip!=nullptr;}
    }
private:
    ToolStrip^ strip_;ToolStripItem^ hot_;bool tipsReady_;
    void Move(Object^,MouseEventArgs^ e)
    {
        auto item=strip_->GetItemAt(e->Location);if(item==hot_)return;
        if(hot_!=nullptr)hot_->Invalidate();hot_=item;if(hot_!=nullptr)hot_->Invalidate();
    }
    void Leave(Object^,EventArgs^){if(hot_!=nullptr)hot_->Invalidate();hot_=nullptr;}
    void Disposed(Object^,EventArgs^)
    {
        strip_->MouseMove-=gcnew MouseEventHandler(this,&StripArtwork::Move);strip_->MouseLeave-=gcnew EventHandler(this,&StripArtwork::Leave);
        strip_->Disposed-=gcnew EventHandler(this,&StripArtwork::Disposed);Strips->Remove(strip_);hot_=nullptr;strip_=nullptr;
    }
};
void OdysseyChromeArtwork::Attach(Control^ control)
{
    auto strip=dynamic_cast<ToolStrip^>(control);if(strip==nullptr||strip->IsDisposed)return;
    StripArtwork^ binding;
    if(!StripArtwork::Strips->TryGetValue(strip,binding)){binding=gcnew StripArtwork(strip);StripArtwork::Strips->Add(strip,binding);}
    if(dynamic_cast<OdysseyFlatRenderer^>(strip->Renderer)==nullptr)strip->Renderer=gcnew OdysseyFlatRenderer();
    auto tag=dynamic_cast<String^>(strip->Tag);
    if(tag!="panel-header"&&tag!="active-panel-header")
    {
        Color back=OdysseyThemeManager::Palette->Panel,fore=OdysseyThemeManager::Palette->Text;
        if(strip->BackColor!=back)strip->BackColor=back;if(strip->ForeColor!=fore)strip->ForeColor=fore;
    }
    binding->Tooltips();
}

OdysseyContextMenu::OdysseyContextMenu()
{ DoubleBuffered=true;OdysseyChromeArtwork::Attach(this); }
OdysseyDropDownMenu::OdysseyDropDownMenu()
{ DoubleBuffered=true;OdysseyChromeArtwork::Attach(this); }
OdysseyStatusBar::OdysseyStatusBar()
{ DoubleBuffered=true;OdysseyChromeArtwork::Attach(this); }
ToolStripDropDown^ OdysseyMenuItem::CreateDefaultDropDown()
{ auto menu=gcnew OdysseyDropDownMenu();menu->OwnerItem=this;return menu; }
ToolStripDropDown^ OdysseyToolbarDropDownButton::CreateDefaultDropDown()
{ auto menu=gcnew OdysseyDropDownMenu();menu->OwnerItem=this;return menu; }
ToolStripItem^ OdysseyContextMenu::CreateDefaultItem(String^ text,System::Drawing::Image^ image,EventHandler^ click)
{ return gcnew OdysseyMenuItem(text,image,click); }
ToolStripItem^ OdysseyDropDownMenu::CreateDefaultItem(String^ text,System::Drawing::Image^ image,EventHandler^ click)
{ return gcnew OdysseyMenuItem(text,image,click); }
}}
