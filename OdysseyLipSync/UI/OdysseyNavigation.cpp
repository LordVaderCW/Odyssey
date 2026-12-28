#include "OdysseyNavigation.h"
#include "OdysseyUI.h"
#include "OdysseyScrollbars.h"
#include "OdysseyStandard.h"
#include "OdysseyArtworkRenderer.h"
using namespace System::Runtime::CompilerServices;
using namespace System::Runtime::InteropServices;
namespace OdysseyLipSync { namespace UI {
[StructLayout(LayoutKind::Sequential)]
value struct HeaderRectangle {int Left,Top,Right,Bottom;};
[StructLayout(LayoutKind::Sequential)]
value struct HeaderNotice {IntPtr Window;UIntPtr Id;int Code;};
[StructLayout(LayoutKind::Sequential)]
value struct HeaderCustomDraw
{
    HeaderNotice Notice;int Stage;IntPtr Dc;HeaderRectangle Bounds;UIntPtr Item;unsigned int State;IntPtr Data;
};
ref class HeaderPaint abstract sealed
{
public:
    [DllImport("user32.dll",EntryPoint="SendMessageW")] static IntPtr Send(IntPtr window,int message,IntPtr parameter,IntPtr data);
    [DllImport("user32.dll",EntryPoint="SendMessageW")] static IntPtr SendRect(IntPtr window,int message,IntPtr parameter,HeaderRectangle% bounds);
    [DllImport("user32.dll")] static bool GetClientRect(IntPtr window,HeaderRectangle% bounds);
    static void Tail(ListView^ list,HeaderCustomDraw draw)
    {
        if(draw.Dc==IntPtr::Zero)return;HeaderRectangle client;if(!GetClientRect(draw.Notice.Window,client))return;
        auto graphics=Graphics::FromHdc(draw.Dc);
        try
        {
            // Keep native column order and RTL geometry; only the unused header face is ours.
            for(int i=0;i<list->Columns->Count;++i)
            {
                HeaderRectangle item;if(SendRect(draw.Notice.Window,0x1207,IntPtr(i),item)==IntPtr::Zero)return;
                graphics->ExcludeClip(Rectangle::FromLTRB(item.Left,item.Top,item.Right,item.Bottom));
            }
            graphics->FillRectangle(OdysseyDrawing::Brush(list->BackColor),Rectangle::FromLTRB(client.Left,client.Top,client.Right,client.Bottom));
        }
        finally{delete graphics;}
    }
};
static void RenderNavigationSurface(Graphics^ g,Rectangle bounds,String^ kind,String^ state)
{
    if(bounds.Width<=0||bounds.Height<=0)return;
    bool frame=kind=="ListView"||kind=="TreeView"||kind=="TabControl";
    if(frame&&state=="Selected")state="Focused";
    bool row=kind=="ListRow"||kind=="TreeNode",flat=row&&(state=="Selected"||state=="Enabled"||state=="Disabled");
    String^ folder=kind=="ColumnHeader"?"ColumnHeaders":kind=="ListRow"?"ListRows":kind=="ListView"?"ListViews":
        kind=="TabControl"?"TabControls":kind=="TabHeader"?"TabHeaders":kind=="TreeNode"?"TreeNodes":"TreeViews";
    auto image=OdysseyIconRegistry::GetNavigationComponent(folder,kind+"_"+state);
    Rectangle source=kind=="TabControl"?Rectangle(14,69,228,159):frame?Rectangle(14,25,228,206):
        kind=="TabHeader"?Rectangle(14,96,228,64):flat?Rectangle(16,100,224,56):Rectangle(14,98,228,60);
    int corner=flat?6:10,edge=Math::Min(flat?3:4,Math::Min(bounds.Width/2,bounds.Height/2));
    auto saved=g->Save();
    try
    {
        g->InterpolationMode=Drawing2D::InterpolationMode::HighQualityBicubic;g->PixelOffsetMode=Drawing2D::PixelOffsetMode::HighQuality;
        for(int rowIndex=0;rowIndex<3;++rowIndex)for(int col=0;col<3;++col)
        {
            int sx=col==0?source.Left:col==1?source.Left+corner:source.Right-corner;
            int sy=rowIndex==0?source.Top:rowIndex==1?source.Top+corner:source.Bottom-corner;
            int sw=col==1?source.Width-2*corner:corner,sh=rowIndex==1?source.Height-2*corner:corner;
            // Sample clear strips, never the example rows, columns, folders or tabs.
            if(frame&&rowIndex==1){sy=180;sh=24;}
            if(kind=="ListView"&&rowIndex==0&&col==1){sx=24;sw=24;}
            int dx=col==0?bounds.Left:col==1?bounds.Left+edge:bounds.Right-edge;
            int dy=rowIndex==0?bounds.Top:rowIndex==1?bounds.Top+edge:bounds.Bottom-edge;
            Rectangle target(dx,dy,col==1?bounds.Width-2*edge:edge,rowIndex==1?bounds.Height-2*edge:edge);
            if(target.Width>0&&target.Height>0)OdysseyArtworkRenderer::DrawImage(g,image,target,Rectangle(sx,sy,sw,sh));
        }
    }
    finally{g->Restore(saved);}
}
// Bounded cache avoids repeating nine resampling operations for each native row paint.
ref class NavigationSurfaces abstract sealed
{
public:
    static System::Collections::Generic::Dictionary<String^,Bitmap^>^ Images=gcnew System::Collections::Generic::Dictionary<String^,Bitmap^>();
    static System::Collections::Generic::Queue<String^>^ Order=gcnew System::Collections::Generic::Queue<String^>();
    static long long Bytes;
};
void OdysseyNavigationArtwork::Surface(Graphics^ g,Rectangle bounds,String^ kind,String^ state)
{
    if(bounds.Width<=0||bounds.Height<=0)return;
    long long bytes=(long long)bounds.Width*bounds.Height*4;
    if(bytes>8*1024*1024){RenderNavigationSurface(g,bounds,kind,state);return;}
    String^ key=OdysseyThemeManager::Revision+"/"+kind+"/"+state+"/"+bounds.Width+"x"+bounds.Height;
    Bitmap^ image;
    if(!NavigationSurfaces::Images->TryGetValue(key,image))
    {
        while(NavigationSurfaces::Order->Count>0&&(NavigationSurfaces::Bytes+bytes>24*1024*1024||NavigationSurfaces::Images->Count>=192))
        {
            auto oldest=NavigationSurfaces::Order->Dequeue();auto expired=NavigationSurfaces::Images[oldest];
            NavigationSurfaces::Bytes-=(long long)expired->Width*expired->Height*4;NavigationSurfaces::Images->Remove(oldest);delete expired;
        }
        image=gcnew Bitmap(bounds.Width,bounds.Height,Imaging::PixelFormat::Format32bppPArgb);auto graphics=Graphics::FromImage(image);
        try{RenderNavigationSurface(graphics,Rectangle(Point::Empty,bounds.Size),kind,state);}
        catch(Exception^){delete image;throw;}
        finally{delete graphics;}
        NavigationSurfaces::Images->Add(key,image);NavigationSurfaces::Order->Enqueue(key);NavigationSurfaces::Bytes+=bytes;
    }
    g->DrawImageUnscaled(image,bounds.Location);
}
void OdysseyNavigationArtwork::Symbol(Graphics^ g,Rectangle bounds,String^ kind,bool alternate,String^ state)
{
    bool tree=kind=="TreeExpander";
    if(!tree&&state!="Disabled"&&state!="Selected")state="Enabled";
    auto image=OdysseyIconRegistry::GetNavigationComponent(tree?"TreeExpanders":"SortIndicators",kind+"_"+(tree?(alternate?"Expanded":"Collapsed"):(alternate?"Descending":"Ascending"))+"_"+state);
    Rectangle source=tree?(alternate?Rectangle(43,80,170,96):Rectangle(80,43,96,170)):(alternate?Rectangle(45,92,166,88):Rectangle(45,76,166,88));
    float scale=Math::Min(bounds.Width/(float)source.Width,bounds.Height/(float)source.Height);
    RectangleF target(bounds.X+(bounds.Width-source.Width*scale)/2,bounds.Y+(bounds.Height-source.Height*scale)/2,source.Width*scale,source.Height*scale);
    auto saved=g->Save();
    try{g->InterpolationMode=Drawing2D::InterpolationMode::HighQualityBicubic;g->DrawImage(image,target,source,GraphicsUnit::Pixel);}
    finally{g->Restore(saved);}
}
Color OdysseyNavigationArtwork::Foreground(String^ state)
{
    return state=="Disabled"?OdysseyThemeManager::Palette->DisabledText:state=="Selected"||state=="Hovered"?Color::FromArgb(252,252,252):OdysseyThemeManager::Palette->Text;
}
void OdysseyNavigationArtwork::Header(Graphics^ g,Rectangle bounds,String^ text,Drawing::Font^ font,String^ state,SortOrder sort,HorizontalAlignment alignment)
{
    Surface(g,bounds,"ColumnHeader",state);
    auto textBounds=Rectangle::Inflate(bounds,-6,-2);
    if(sort!=SortOrder::None)
    {
        int size=Math::Max(8,Math::Min(12,bounds.Height/2));
        Symbol(g,Rectangle(bounds.Right-size-6,bounds.Y+(bounds.Height-size)/2,size,size),"SortIndicator",sort==SortOrder::Descending,state=="Hovered"?"Selected":state);
        textBounds.Width=Math::Max(0,textBounds.Width-size-6);
    }
    TextRenderer::DrawText(g,text,font,textBounds,Foreground(state),TextFormatFlags::VerticalCenter|TextFormatFlags::EndEllipsis|TextFormatFlags::NoPrefix|
        (alignment==HorizontalAlignment::Right?TextFormatFlags::Right:alignment==HorizontalAlignment::Center?TextFormatFlags::HorizontalCenter:TextFormatFlags::Left));
}
ref class GridArtwork sealed
{
public:
    static ConditionalWeakTable<Control^,GridArtwork^>^ Windows=gcnew ConditionalWeakTable<Control^,GridArtwork^>();
    GridArtwork(DataGridView^ grid)
    {
        grid_=grid;hotRow_=hotColumn_=-2;
        grid->CellPainting+=gcnew DataGridViewCellPaintingEventHandler(this,&GridArtwork::Cell);
        grid->RowPrePaint+=gcnew DataGridViewRowPrePaintEventHandler(this,&GridArtwork::Row);
        grid->MouseMove+=gcnew MouseEventHandler(this,&GridArtwork::Moved);
        grid->MouseLeave+=gcnew EventHandler(this,&GridArtwork::Leave);
        grid->EnabledChanged+=gcnew EventHandler(this,&GridArtwork::EnabledChanged);
        grid->Disposed+=gcnew EventHandler(this,&GridArtwork::Disposed);
    }
private:
    DataGridView^ grid_;int hotRow_,hotColumn_;
    void Disposed(Object^ sender,EventArgs^)
    {
        auto grid=safe_cast<DataGridView^>(sender);
        grid->CellPainting-=gcnew DataGridViewCellPaintingEventHandler(this,&GridArtwork::Cell);
        grid->RowPrePaint-=gcnew DataGridViewRowPrePaintEventHandler(this,&GridArtwork::Row);
        grid->MouseMove-=gcnew MouseEventHandler(this,&GridArtwork::Moved);
        grid->MouseLeave-=gcnew EventHandler(this,&GridArtwork::Leave);
        grid->EnabledChanged-=gcnew EventHandler(this,&GridArtwork::EnabledChanged);
        grid->Disposed-=gcnew EventHandler(this,&GridArtwork::Disposed);Windows->Remove(grid);grid_=nullptr;
    }
    void Moved(Object^,MouseEventArgs^ e)
    {
        auto hit=grid_->HitTest(e->X,e->Y);if(hit->RowIndex==hotRow_&&hit->ColumnIndex==hotColumn_)return;
        int previous=hotRow_;hotRow_=hit->RowIndex;hotColumn_=hit->ColumnIndex;
        if(previous>=0&&previous<grid_->RowCount)grid_->InvalidateRow(previous);
        if(hotRow_>=0&&hotRow_<grid_->RowCount)grid_->InvalidateRow(hotRow_);
        grid_->Invalidate(Rectangle(0,0,grid_->ClientSize.Width,grid_->ColumnHeadersHeight));
    }
    void EnabledChanged(Object^,EventArgs^){OdysseyNavigationArtwork::ApplyColors(grid_);}
    void Leave(Object^,EventArgs^){hotRow_=hotColumn_=-2;grid_->Invalidate();}
    void Cell(Object^,DataGridViewCellPaintingEventArgs^ e)
    {
        if(e->Handled||e->RowIndex!=-1||e->ColumnIndex<0)return;
        auto column=grid_->Columns[e->ColumnIndex];auto sort=column->HeaderCell->SortGlyphDirection;
        String^ state=!grid_->Enabled?"Disabled":sort!=SortOrder::None?"Selected":hotRow_==-1&&hotColumn_==e->ColumnIndex?"Hovered":"Enabled";
        auto saved=e->Graphics->Save();
        try
        {
            e->Graphics->SetClip(e->ClipBounds,Drawing2D::CombineMode::Intersect);
            auto align=e->CellStyle->Alignment;auto alignment=align==DataGridViewContentAlignment::MiddleRight||align==DataGridViewContentAlignment::TopRight||align==DataGridViewContentAlignment::BottomRight?HorizontalAlignment::Right:
                align==DataGridViewContentAlignment::MiddleCenter||align==DataGridViewContentAlignment::TopCenter||align==DataGridViewContentAlignment::BottomCenter?HorizontalAlignment::Center:HorizontalAlignment::Left;
            OdysseyNavigationArtwork::Header(e->Graphics,e->CellBounds,Convert::ToString(e->FormattedValue),e->CellStyle->Font,state,sort,alignment);
            e->Handled=true;
        }
        finally{e->Graphics->Restore(saved);}
    }
    void Row(Object^,DataGridViewRowPrePaintEventArgs^ e)
    {
        if(e->Handled)return;
        bool selected=(e->State&DataGridViewElementStates::Selected)==DataGridViewElementStates::Selected;
        String^ state=!grid_->Enabled?"Disabled":selected?"Selected":hotRow_==e->RowIndex?"Hovered":grid_->Focused&&grid_->CurrentCell!=nullptr&&grid_->CurrentCell->RowIndex==e->RowIndex?"Focused":"Enabled";
        auto bounds=e->RowBounds;if(grid_->RowHeadersVisible){bounds.X+=grid_->RowHeadersWidth;bounds.Width-=grid_->RowHeadersWidth;}
        auto saved=e->Graphics->Save();
        try{e->Graphics->SetClip(e->ClipBounds,Drawing2D::CombineMode::Intersect);e->Graphics->FillRectangle(OdysseyDrawing::Brush(grid_->DefaultCellStyle->BackColor),bounds);OdysseyNavigationArtwork::Surface(e->Graphics,bounds,"ListRow",state);}
        finally{e->Graphics->Restore(saved);}
        e->PaintParts=e->PaintParts&~DataGridViewPaintParts::Background&~DataGridViewPaintParts::SelectionBackground;
    }
};
void OdysseyNavigationArtwork::Attach(Control^ control)
{
    auto grid=dynamic_cast<OdysseyGridView^>(control);if(grid==nullptr||grid->IsDisposed)return;
    GridArtwork^ existing;if(!GridArtwork::Windows->TryGetValue(control,existing))GridArtwork::Windows->Add(control,gcnew GridArtwork(grid));
}
void OdysseyNavigationArtwork::ApplyColors(Control^ control)
{
    auto palette=OdysseyThemeManager::Palette;
    if(dynamic_cast<TreeView^>(control)!=nullptr||dynamic_cast<ListView^>(control)!=nullptr){if(control->BackColor!=palette->Panel)control->BackColor=palette->Panel;if(control->ForeColor!=palette->Text)control->ForeColor=palette->Text;}
    auto grid=dynamic_cast<DataGridView^>(control);
    if(grid!=nullptr)
    {
        grid->EnableHeadersVisualStyles=false;grid->BackgroundColor=palette->Panel;grid->DefaultCellStyle->BackColor=palette->Panel;grid->AlternatingRowsDefaultCellStyle->BackColor=palette->Panel;
        grid->DefaultCellStyle->ForeColor=grid->Enabled?palette->Text:palette->DisabledText;grid->DefaultCellStyle->SelectionBackColor=palette->Navy;grid->DefaultCellStyle->SelectionForeColor=grid->Enabled?Color::FromArgb(252,252,252):palette->DisabledText;
    }
}
// .NET Framework's grid exposes its scrollbar instances as protected getters but
// provides no factory. Replace the two exact backing fields before the grid is
// attached to a parent, retaining the framework's own event delegates and ranges.
static void ReplaceGridScrollbar(DataGridView^ grid,ScrollBar^ original,ScrollBar^ replacement,String^ fieldName)
{
    auto flags=System::Reflection::BindingFlags::Instance|System::Reflection::BindingFlags::NonPublic;
    auto field=DataGridView::typeid->GetField(fieldName,flags);
    auto eventsProperty=System::ComponentModel::Component::typeid->GetProperty("Events",flags);
    bool horizontal=dynamic_cast<HScrollBar^>(original)!=nullptr;
    if(field==nullptr||field->IsInitOnly||field->FieldType!=(horizontal?HScrollBar::typeid:VScrollBar::typeid)||
        !Object::ReferenceEquals(field->GetValue(grid),original)||eventsProperty==nullptr||original->Parent!=grid||original->IsHandleCreated)
    {delete replacement;throw gcnew InvalidOperationException("The installed Windows Forms framework does not expose the expected DataGridView scrollbar ownership contract.");}
    replacement->Visible=false;replacement->Minimum=original->Minimum;replacement->Maximum=original->Maximum;
    replacement->LargeChange=original->LargeChange;replacement->SmallChange=original->SmallChange;replacement->Value=original->Value;
    replacement->Name=original->Name;replacement->Bounds=original->Bounds;replacement->Anchor=original->Anchor;replacement->Dock=original->Dock;
    replacement->Margin=original->Margin;replacement->TabIndex=original->TabIndex;replacement->TabStop=original->TabStop;
    replacement->RightToLeft=original->RightToLeft;replacement->Enabled=original->Enabled;
    bool visible=original->Visible;
    auto originalEvents=safe_cast<System::ComponentModel::EventHandlerList^>(eventsProperty->GetValue(original,nullptr));
    auto replacementEvents=safe_cast<System::ComponentModel::EventHandlerList^>(eventsProperty->GetValue(replacement,nullptr));
    replacementEvents->AddHandlers(originalEvents);
    field->SetValue(grid,replacement);grid->Controls->Add(replacement);grid->Controls->Remove(original);
    delete originalEvents;delete original;replacement->Visible=visible;
}
OdysseyGridView::OdysseyGridView()
{
    DoubleBuffered=true;SetStyle(ControlStyles::OptimizedDoubleBuffer|ControlStyles::AllPaintingInWmPaint,true);
    ReplaceGridScrollbar(this,HorizontalScrollBar,gcnew OdysseyHScrollBar(),"horizScrollBar");
    ReplaceGridScrollbar(this,VerticalScrollBar,gcnew OdysseyVScrollBar(),"vertScrollBar");
    OdysseyNavigationArtwork::Attach(this);
}
void OdysseyGridView::OnPaint(PaintEventArgs^ e)
{
    DataGridView::OnPaint(e);
    if(HorizontalScrollBar->Visible&&VerticalScrollBar->Visible)
    {
        auto horizontal=HorizontalScrollBar->Bounds,vertical=VerticalScrollBar->Bounds;
        e->Graphics->FillRectangle(OdysseyDrawing::Brush(BackgroundColor),Rectangle(vertical.Left,horizontal.Top,vertical.Width,horizontal.Height));
    }
}
OdysseyListView::OdysseyListView(){OwnerDraw=true;DoubleBuffered=true;hotItem_=-1;}
String^ OdysseyListView::ItemState(ListViewItem^ item)
{return !Enabled?"Disabled":item->Selected?"Selected":item->Focused&&Focused?"Focused":item->Index==hotItem_?"Hovered":"Enabled";}
void OdysseyListView::OnDrawColumnHeader(DrawListViewColumnHeaderEventArgs^ e)
{
    if(View!=System::Windows::Forms::View::Details){e->DrawDefault=true;return;}
    bool sorted=e->ColumnIndex==0&&Sorting!=SortOrder::None;
    bool hot=(e->State&ListViewItemStates::Hot)==ListViewItemStates::Hot;
    String^ state=!Enabled?"Disabled":sorted?"Selected":hot?"Hovered":"Enabled";
    OdysseyNavigationArtwork::Header(e->Graphics,e->Bounds,e->Header->Text,Font,state,sorted?Sorting:SortOrder::None,e->Header->TextAlign);
    ListView::OnDrawColumnHeader(e);
}
void OdysseyListView::OnDrawItem(DrawListViewItemEventArgs^ e)
{
    if(View!=System::Windows::Forms::View::Details){e->DrawDefault=true;ListView::OnDrawItem(e);return;}
    auto row=e->Bounds;if(FullRowSelect){row.X=0;row.Width=ClientSize.Width;}
    e->Graphics->FillRectangle(OdysseyDrawing::Brush(BackColor),row);OdysseyNavigationArtwork::Surface(e->Graphics,row,"ListRow",ItemState(e->Item));
    ListView::OnDrawItem(e);
}
void OdysseyListView::OnDrawSubItem(DrawListViewSubItemEventArgs^ e)
{
    if(View!=System::Windows::Forms::View::Details){e->DrawDefault=true;return;}
    auto state=ItemState(e->Item);auto text=Rectangle::Inflate(e->Bounds,-6,0);
    // Repaint each cell as native list views can request individual subitems on hover.
    auto saved=e->Graphics->Save();
    try
    {
        e->Graphics->SetClip(e->Bounds,Drawing2D::CombineMode::Intersect);
        auto row=e->Item->Bounds;if(FullRowSelect){row.X=0;row.Width=ClientSize.Width;}
        e->Graphics->FillRectangle(OdysseyDrawing::Brush(BackColor),row);OdysseyNavigationArtwork::Surface(e->Graphics,row,"ListRow",state);
        if(e->ColumnIndex==0)
        {
            if(CheckBoxes)
            {
                int size=Math::Min(16,e->Bounds.Height-4);auto image=OdysseyIconRegistry::GetSelectionComponent("Checkbox",Enabled,e->Item->Checked);
                e->Graphics->DrawImage(image,Rectangle(text.X,text.Y+(text.Height-size)/2,size,size),Rectangle(22,22,212,212),GraphicsUnit::Pixel);text.X+=size+4;text.Width-=size+4;
            }
            if(SmallImageList!=nullptr)
            {
                int index=e->Item->ImageKey->Length>0?SmallImageList->Images->IndexOfKey(e->Item->ImageKey):e->Item->ImageIndex;
                if(index>=0&&index<SmallImageList->Images->Count){int size=SmallImageList->ImageSize.Width;e->Graphics->DrawImage(SmallImageList->Images[index],text.X,text.Y+(text.Height-SmallImageList->ImageSize.Height)/2);text.X+=size+4;text.Width-=size+4;}
            }
        }
        Color foreground=state=="Disabled"?OdysseyThemeManager::Palette->DisabledText:state=="Selected"?Color::FromArgb(252,252,252):e->SubItem->ForeColor;
        TextRenderer::DrawText(e->Graphics,e->SubItem->Text,e->SubItem->Font,text,foreground,TextFormatFlags::VerticalCenter|TextFormatFlags::EndEllipsis|TextFormatFlags::NoPrefix|
            (e->Header->TextAlign==HorizontalAlignment::Right?TextFormatFlags::Right:e->Header->TextAlign==HorizontalAlignment::Center?TextFormatFlags::HorizontalCenter:TextFormatFlags::Left));
    }
    finally{e->Graphics->Restore(saved);}
    ListView::OnDrawSubItem(e);
}
void OdysseyListView::OnMouseMove(MouseEventArgs^ e)
{auto hit=GetItemAt(e->X,e->Y);int next=hit==nullptr?-1:hit->Index;if(next!=hotItem_){hotItem_=next;OdysseyNonClientSurface::Invalidate(this);}ListView::OnMouseMove(e);}
void OdysseyListView::OnMouseEnter(EventArgs^ e){ListView::OnMouseEnter(e);OdysseyNonClientSurface::Invalidate(this);}
void OdysseyListView::OnMouseLeave(EventArgs^ e){hotItem_=-1;OdysseyNonClientSurface::Invalidate(this);ListView::OnMouseLeave(e);}
void OdysseyListView::OnGotFocus(EventArgs^ e){ListView::OnGotFocus(e);OdysseyNonClientSurface::Invalidate(this);}
void OdysseyListView::OnLostFocus(EventArgs^ e){ListView::OnLostFocus(e);OdysseyNonClientSurface::Invalidate(this);}
void OdysseyListView::OnEnabledChanged(EventArgs^ e){ListView::OnEnabledChanged(e);OdysseyNavigationArtwork::ApplyColors(this);OdysseyNonClientSurface::Invalidate(this);}
void OdysseyListView::WndProc(Message% m)
{
    HeaderCustomDraw headerDraw;bool ownsHeaderPaint=false;
    if(m.Msg==0x4E&&m.LParam!=IntPtr::Zero&&View==System::Windows::Forms::View::Details)
    {
        auto notice=safe_cast<HeaderNotice>(Marshal::PtrToStructure(m.LParam,HeaderNotice::typeid));
        if(notice.Code==-12&&notice.Window==HeaderPaint::Send(Handle,0x101F,IntPtr::Zero,IntPtr::Zero))
        {headerDraw=safe_cast<HeaderCustomDraw>(Marshal::PtrToStructure(m.LParam,HeaderCustomDraw::typeid));ownsHeaderPaint=true;}
    }
    if(m.Msg==0x85&&IsHandleCreated&&!paintingFrame_)
    {
        paintingFrame_=true;
        auto surface=gcnew OdysseyNonClientSurface(this);
        try
        {
            auto print=Message::Create(Handle,0x317,surface->Hdc,IntPtr(2));ListView::WndProc(print);
            OdysseyScrollbarArtwork::PaintEmbedded(this,surface->Hdc,false);
            OdysseyStandardArtwork::Frame(this,surface->Graphics,surface->Bounds,"ListView",BorderStyle==System::Windows::Forms::BorderStyle::None?0:BorderStyle==System::Windows::Forms::BorderStyle::FixedSingle?1:2);surface->Commit();
        }
        finally{delete surface;paintingFrame_=false;}
        m.Result=IntPtr::Zero;return;
    }
    ListView::WndProc(m);
    if(ownsHeaderPaint)
    {
        if(headerDraw.Stage==1)m.Result=IntPtr(m.Result.ToInt64()|0x10); // CDRF_NOTIFYPOSTPAINT
        else if(headerDraw.Stage==2)HeaderPaint::Tail(this,headerDraw);
    }
    if(m.Msg==0x317&&m.WParam!=IntPtr::Zero&&(m.LParam.ToInt64()&2)!=0)
    {
        OdysseyScrollbarArtwork::PaintEmbedded(this,m.WParam,false);
        auto graphics=Graphics::FromHdc(m.WParam);
        try{OdysseyStandardArtwork::Frame(this,graphics,Rectangle(Point::Empty,Size),"ListView",BorderStyle==System::Windows::Forms::BorderStyle::None?0:BorderStyle==System::Windows::Forms::BorderStyle::FixedSingle?1:2);}
        finally{delete graphics;}
    }
    if(m.Msg==0x114||m.Msg==0x115||m.Msg==0x20A||m.Msg==0x20E||m.Msg==0x5||m.Msg==0xA)OdysseyNonClientSurface::Invalidate(this);
}
}}
