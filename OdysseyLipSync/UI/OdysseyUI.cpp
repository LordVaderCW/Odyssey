#include "OdysseyUI.h"
#include "SettingsControlPreview.h"
#include "OdysseyWindow.h"
#include "OdysseyScrollbars.h"
#include "OdysseyFields.h"
#include "OdysseyStandard.h"
#include "OdysseyNavigation.h"
#include "OdysseyLayoutArtwork.h"
#include "OdysseyChromeArtwork.h"
using namespace System::ComponentModel;
namespace OdysseyLipSync
{
namespace UI
{
String^ OdysseyControlSettings::Path()
{
    return String::IsNullOrWhiteSpace(StoragePath)?System::IO::Path::Combine(
        Environment::GetFolderPath(Environment::SpecialFolder::LocalApplicationData),"OdysseyLipSync/control-settings.json"):StoragePath;
}
void OdysseyControlPreferences::Validate()
{
    if(Version!=4||(TitleAlignment!="Left"&&TitleAlignment!="Center"&&TitleAlignment!="Right")||
       (IconAlignment!="Left"&&IconAlignment!="Center"&&IconAlignment!="Right")||
       TitleHeight<24||TitleHeight>96||IconWidth<8||IconWidth>64||IconHeight<8||IconHeight>64||
       HeaderPadding<0||HeaderPadding>24||HeaderMargin<0||HeaderMargin>16||HeaderInset<0||HeaderInset>24||HeaderButtonPadding<0||HeaderButtonPadding>24||
       ToolbarButtonSize<16||ToolbarButtonSize>72||ToolbarIconSize<8||ToolbarIconSize>64||ToolbarHeight<20||ToolbarHeight>120||ToolbarPadding<0||ToolbarPadding>24||
       RibbonButtonHeight<32||RibbonButtonHeight>100||RibbonIconSize<8||RibbonIconSize>64||RibbonPadding<0||RibbonPadding>24||
       TabHeight<18||TabHeight>72||TabPaddingX<0||TabPaddingX>40||TabPaddingY<0||TabPaddingY>24||ContentInset<0||ContentInset>24||
       CommandRowHeight<24||CommandRowHeight>100||CommandPadding<0||CommandPadding>24||ButtonHeight<20||ButtonHeight>72||FieldHeight<20||FieldHeight>64||
       RowHeight<16||RowHeight>72||ScrollBarWidth<10||ScrollBarWidth>40||SplitterWidth<3||SplitterWidth>24)
        throw gcnew ArgumentException("Invalid control dimensions.");
    if(SectionTransitionMs<0||SectionTransitionMs>5000)
        throw gcnew ArgumentException("Dropdown transition time must be between 0 and 5000 milliseconds.");
}
void OdysseyControlSettings::Apply(OdysseyControlPreferences^ preferences)
{
    if(preferences==nullptr||preferences->Version!=4)throw gcnew ArgumentException("Unsupported control preferences.");
    preferences->Validate();
    bool equal=true;
    for each(auto property in OdysseyControlPreferences::typeid->GetProperties())
        if(!Object::Equals(property->GetValue(current_,nullptr),property->GetValue(preferences,nullptr))){equal=false;break;}
    if(equal)return;
    current_=preferences->Copy();
    for each(Form^ form in System::Windows::Forms::Application::OpenForms)ApplyMetrics(form);
    Changed(nullptr,EventArgs::Empty);
}
void OdysseyControlSettings::Load()
{
    auto preferences=gcnew OdysseyControlPreferences();
    try
    {
        String^ path=Path();
        if(System::IO::File::Exists(path)&&(gcnew System::IO::FileInfo(path))->Length<=65536)
        {
            auto saved=(gcnew System::Web::Script::Serialization::JavaScriptSerializer())->Deserialize<OdysseyControlPreferences^>(System::IO::File::ReadAllText(path));
            if(saved!=nullptr)
            {
                // Migrate only the default for the saved schema. A custom 16px
                // width from version 1 must not be mistaken for version 2's default.
                if(saved->Version==1||saved->Version==2)
                {
                    int previousDefault=saved->Version==1?5:16;
                    if(saved->SplitterWidth==previousDefault)saved->SplitterWidth=10;
                    saved->Version=3;
                }
                if(saved->Version==3)
                {
                    if(saved->ScrollBarWidth==18)saved->ScrollBarWidth=10;
                    saved->Version=4;
                }
                saved->Validate();preferences=saved;
            }
        }
    }
    catch(Exception^) { }
    Apply(preferences);
}
void OdysseyControlSettings::Save(OdysseyControlPreferences^ preferences)
{
    if(preferences==nullptr||preferences->Version!=4)throw gcnew ArgumentException("Unsupported control preferences.");
    preferences->Validate();String^ path=System::IO::Path::GetFullPath(Path());
    System::IO::Directory::CreateDirectory(System::IO::Path::GetDirectoryName(path));
    Odyssey::Classes::Systems::Dialogue::Serialization::DialogueProjectSerializer::WriteAtomic(path,
        (gcnew System::Web::Script::Serialization::JavaScriptSerializer())->Serialize(preferences));
    Apply(preferences);
}
void OdysseyUiDispatcher::StartWorker(BackgroundWorker^ worker,Object^ input)
{
    if(System::Threading::Thread::CurrentThread->GetApartmentState()!=System::Threading::ApartmentState::STA)
        throw gcnew InvalidOperationException("UI work must be scheduled from the UI thread.");
    if(dynamic_cast<WindowsFormsSynchronizationContext^>(System::Threading::SynchronizationContext::Current)==nullptr)
        System::Threading::SynchronizationContext::SetSynchronizationContext(gcnew WindowsFormsSynchronizationContext());
    worker->RunWorkerAsync(input);
}
OdysseyPalette ^ OdysseyThemeManager::CreatePalette(String^ name)
{
        auto p = gcnew OdysseyPalette();
        // Odyssey Light colour specification; semantic roles stay distinct.
        p->Navy = ColorTranslator::FromHtml("#0D304E");
        p->BrandWhite = ColorTranslator::FromHtml("#FCFCFC");
        p->LipSyncGreen = ColorTranslator::FromHtml("#16B85C");
        p->Background = ColorTranslator::FromHtml("#F0F3F5");
        p->Panel = ColorTranslator::FromHtml("#FCFCFC");
        p->Secondary = ColorTranslator::FromHtml("#F5F7F9");
        p->Header = ColorTranslator::FromHtml("#E8EDF1");
        p->Border = ColorTranslator::FromHtml("#B8C4CE");
        p->Text = ColorTranslator::FromHtml("#182B3A");
        p->SecondaryText = ColorTranslator::FromHtml("#526575");
        p->Muted = ColorTranslator::FromHtml("#788B99");
        p->Accent = ColorTranslator::FromHtml("#0D304E");
        p->ActiveText = ColorTranslator::FromHtml("#FCFCFC");
        p->Icon = ColorTranslator::FromHtml("#0D304E");
        p->Selected = ColorTranslator::FromHtml("#D5E5EF");
        p->Status = ColorTranslator::FromHtml("#E8EDF1");
        p->Separator = ColorTranslator::FromHtml("#D0D9E0");
        p->Hover = ColorTranslator::FromHtml("#DCE7EF");
        p->Pressed = ColorTranslator::FromHtml("#C4D7E5");
        p->Disabled = ColorTranslator::FromHtml("#EDF0F2");
        p->DisabledText = ColorTranslator::FromHtml("#98A5AF");
        p->Focus = ColorTranslator::FromHtml("#07506A");
        p->Viewport = ColorTranslator::FromHtml("#082437");
        p->ViewportGrid = ColorTranslator::FromHtml("#29465B");
        p->Wireframe = ColorTranslator::FromHtml("#8CA5B8");
        p->ViewportText = ColorTranslator::FromHtml("#DCE7EF");
        p->Geometry = ColorTranslator::FromHtml("#40BFEF");
        p->Playhead = ColorTranslator::FromHtml("#E5B95C");
        p->Waveform = ColorTranslator::FromHtml("#527F9F");
        p->Success = ColorTranslator::FromHtml("#087A58");
        p->Warning = ColorTranslator::FromHtml("#B7791F");
        p->Error = ColorTranslator::FromHtml("#C03939");
        p->Grid = ColorTranslator::FromHtml("#D0D9E0");
        p->Tracks = gcnew array<Color>{p->Geometry, ColorTranslator::FromHtml("#32D583"),
                                       ColorTranslator::FromHtml("#D88CDE"), p->Playhead,
                                       ColorTranslator::FromHtml("#F28C70"), ColorTranslator::FromHtml("#9694E8")};
        p->AutoKeyOff=ColorTranslator::FromHtml("#087A58");p->AutoKeyOn=ColorTranslator::FromHtml("#C03939");
        p->PreviewSelected=ColorTranslator::FromHtml("#C4D7E5");p->PlaybackFace=p->Panel;
        p->LogSuccess=ColorTranslator::FromHtml("#087A58");p->LogWarning=ColorTranslator::FromHtml("#B7791F");p->LogError=ColorTranslator::FromHtml("#C03939");
        p->PlotBackground=ColorTranslator::FromHtml("#F7FAFC");p->PlotGrid=ColorTranslator::FromHtml("#CCD9E3");p->PlotText=p->Text;
        p->PlotPrimary=ColorTranslator::FromHtml("#00658C");p->PlotPlayhead=ColorTranslator::FromHtml("#8C6200");
        p->PlotTracks=gcnew array<Color>{p->PlotPrimary,ColorTranslator::FromHtml("#087A50"),ColorTranslator::FromHtml("#8B3E95"),p->PlotPlayhead,ColorTranslator::FromHtml("#AE4123"),ColorTranslator::FromHtml("#584EA4")};
        p->MeshSurface=ColorTranslator::FromHtml("#DFA889");p->MeshLips=ColorTranslator::FromHtml("#BC5358");p->MeshTeeth=ColorTranslator::FromHtml("#CCD0BF");p->MeshIris=ColorTranslator::FromHtml("#328789");
        p->MeshPupil=ColorTranslator::FromHtml("#040608");p->MeshHighlight=ColorTranslator::FromHtml("#EBF0E8");p->MeshTongue=ColorTranslator::FromHtml("#BF6A76");
    if(name=="Dark")
    {
        p->Background=ColorTranslator::FromHtml("#202226");
        p->Panel=ColorTranslator::FromHtml("#292C31");
        p->Secondary=ColorTranslator::FromHtml("#32363D");
        p->Header=ColorTranslator::FromHtml("#383D45");
        p->Border=ColorTranslator::FromHtml("#66717D");p->Text=ColorTranslator::FromHtml("#EDF1F5");p->Muted=ColorTranslator::FromHtml("#B5C0CB");
        p->Selected=ColorTranslator::FromHtml("#245A80");p->Grid=ColorTranslator::FromHtml("#46515D");p->Accent=ColorTranslator::FromHtml("#45AEFF");
        p->Success=ColorTranslator::FromHtml("#80CA67");p->Warning=ColorTranslator::FromHtml("#E6B851");p->Error=ColorTranslator::FromHtml("#FF8980");
        p->SecondaryText=p->Muted;p->Icon=p->Text;p->ActiveText=p->Navy;
        p->Status=p->Header;p->Separator=p->Grid;p->Hover=p->Header;p->Pressed=p->Selected;
        p->Disabled=p->Secondary;p->DisabledText=p->Muted;p->Focus=p->Accent;
        p->PlaybackFace=ColorTranslator::FromHtml("#C4D7E5");
        p->PlotBackground=p->Viewport;p->PlotGrid=p->ViewportGrid;p->PlotText=p->ViewportText;p->PlotPrimary=p->Geometry;p->PlotPlayhead=p->Playhead;
        p->PlotTracks=safe_cast<array<Color>^>(p->Tracks->Clone());
    }
    return p;
}
OdysseyPalette ^ OdysseyThemeManager::Palette::get()
{
    if(palette_==nullptr)palette_=CreatePalette(basePreset_);
    return palette_;
}
Drawing::Font ^ OdysseyThemeManager::Font::get()
{
    if(font_==nullptr)font_=gcnew Drawing::Font("Segoe UI",10);
    return font_;
}
Drawing::Font^ OdysseyThemeManager::PanelTitleFont::get()
{
    if(panelTitleFont_==nullptr)panelTitleFont_=gcnew Drawing::Font("Segoe UI Semibold",9.5f,FontStyle::Regular);
    return panelTitleFont_;
}
int OdysseyThemeManager::Scale(Control ^ c, int logical)
{
    return static_cast<int>(Math::Round(logical * c->DeviceDpi / 96.0));
}
Color OdysseyThemeManager::Track(int i)
{
    auto colors = Palette->Tracks;
    return colors[Math::Abs(i) % colors->Length];
}
void OdysseyThemeManager::ApplyWindowColors(Object^ sender, EventArgs^)
{
    auto form=dynamic_cast<Form^>(sender);
    if(form==nullptr||form->IsDisposed||!form->IsHandleCreated)return;
    auto p=Palette;
    Object^ state=nullptr;
    int caption=ColorTranslator::ToWin32(autoKeyCaptions_->TryGetValue(form,state)?p->AutoKeyOn:p->Navy), text=ColorTranslator::ToWin32(p->BrandWhite);
    try
    {
        // Windows 11 DWM colours preserve the native caption and window behaviour.
        // Unsupported attributes return a failure code and leave the OS caption intact.
        DwmSetWindowAttribute(form->Handle,35,caption,4);
        DwmSetWindowAttribute(form->Handle,36,text,4);
    }
    catch(System::DllNotFoundException^) { }
    catch(System::EntryPointNotFoundException^) { }
}
void OdysseyThemeManager::SetAutoKeyCaption(Form^ form,bool active)
{
    if(form==nullptr||form->IsDisposed)return;
    Object^ value=nullptr;bool previous=autoKeyCaptions_->TryGetValue(form,value);
    if(previous==active)return;
    if(active)autoKeyCaptions_->Add(form,gcnew Object());else autoKeyCaptions_->Remove(form);
    ApplyWindowColors(form,EventArgs::Empty);
}
void OdysseyThemeManager::Apply(Control ^ c)
{
    if(dynamic_cast<String^>(c->Tag)!="writer-source")
        c->Font = dynamic_cast<String^>(c->Tag)=="output-log" ? gcnew Drawing::Font("Consolas",9) : Font;
    if(dynamic_cast<String^>(c->Tag)=="small-label"||dynamic_cast<OdysseySidebarTreeView^>(c)!=nullptr)
    {
        if(toolbarFont_==nullptr)toolbarFont_=gcnew Drawing::Font("Segoe UI",9);
        c->Font=toolbarFont_;
    }
    auto p = Palette;
    auto form=dynamic_cast<Form^>(c);
    if(form!=nullptr)
    {
        form->HandleCreated-=gcnew EventHandler(&OdysseyThemeManager::ApplyWindowColors);
        form->HandleCreated+=gcnew EventHandler(&OdysseyThemeManager::ApplyWindowColors);
        ApplyWindowColors(form,EventArgs::Empty);
    }
    if(dynamic_cast<DataGridView^>(c)!=nullptr)
    {
        auto g=safe_cast<DataGridView^>(c);g->BackgroundColor=p->Panel;g->GridColor=p->Grid;g->DefaultCellStyle->BackColor=p->Panel;g->DefaultCellStyle->ForeColor=p->Text;g->DefaultCellStyle->SelectionBackColor=p->Selected;g->DefaultCellStyle->SelectionForeColor=p->Text;g->AlternatingRowsDefaultCellStyle->BackColor=p->Background;g->ColumnHeadersDefaultCellStyle->BackColor=p->Header;g->ColumnHeadersDefaultCellStyle->ForeColor=p->Text;
    }
    if(dynamic_cast<PropertyGrid^>(c)!=nullptr)
    {auto g=safe_cast<PropertyGrid^>(c);g->ViewBackColor=p->Panel;g->ViewForeColor=p->Text;g->CategoryForeColor=p->Text;g->LineColor=p->Grid;g->HelpBackColor=p->Background;g->HelpForeColor=p->Text;}
    if (dynamic_cast<ToolStrip ^>(c) != nullptr)
    {
        auto s = safe_cast<ToolStrip ^>(c);
        auto ribbon = dynamic_cast<OdysseyToolBar ^>(s);
        if (ribbon != nullptr && ribbon->CommandRibbon)
        {
            if (toolbarFont_ == nullptr)
                toolbarFont_ = gcnew Drawing::Font("Segoe UI", 9);
            s->Font = toolbarFont_;
        }
        s->Renderer = gcnew OdysseyFlatRenderer();
        auto tag = dynamic_cast<String ^>(s->Tag);
        s->BackColor = (tag == "active-panel-header" || tag == "panel-header") ? p->Navy :
            dynamic_cast<StatusStrip^>(s)!=nullptr ? p->Status : dynamic_cast<MenuStrip^>(s)!=nullptr ? p->Background : p->Secondary;
        s->ForeColor = (tag == "active-panel-header" || tag == "panel-header") ? p->BrandWhite : p->Icon;
        for each(ToolStripItem^ item in s->Items)
        {
            item->ForeColor=s->ForeColor;
            // Header action tags route commands; their explicit image identities
            // and DPI-scaled sizes are retained and tinted by the renderer.
            if(tag!="active-panel-header"&&tag!="panel-header"&&item->Image!=nullptr&&
               !String::Equals(item->Image->Tag,"supplied-artwork")&&dynamic_cast<String^>(item->Tag)!=nullptr)
                item->Image=ribbon!=nullptr&&ribbon->CommandRibbon?OdysseyIconRegistry::GetRibbon(safe_cast<String^>(item->Tag),24):OdysseyIconRegistry::Get(safe_cast<String^>(item->Tag),16);
        }
    }
    else if (dynamic_cast<Button ^>(c) != nullptr)
    {
        auto b = safe_cast<Button ^>(c);
        b->FlatStyle = System::Windows::Forms::FlatStyle::Flat;
        b->FlatAppearance->BorderSize = 1;
        b->FlatAppearance->BorderColor = p->Border;
        b->FlatAppearance->MouseOverBackColor=p->Hover;
        b->FlatAppearance->MouseDownBackColor=p->Pressed;
        if(dynamic_cast<OdysseySectionHeader^>(b)!=nullptr)b->Font=PanelTitleFont;
        auto custom=dynamic_cast<OdysseyButton^>(b);
        if(custom==nullptr||!custom->SemanticFace)b->BackColor=p->Secondary;
        else if(dynamic_cast<String^>(b->Tag)=="autoKey"){Object^ state=nullptr;auto captionForm=b->FindForm();b->BackColor=captionForm!=nullptr&&autoKeyCaptions_->TryGetValue(captionForm,state)?p->AutoKeyOn:p->AutoKeyOff;}
        b->ForeColor=custom!=nullptr&&custom->SemanticFace?p->BrandWhite:p->Icon;
    }
    else if (dynamic_cast<SplitContainer^>(c)!=nullptr)
    { c->BackColor=p->Panel;c->ForeColor=p->Text; }
    else if (dynamic_cast<Form^>(c)!=nullptr)
    { c->BackColor=p->Background;c->ForeColor=p->Text; }
    else if (dynamic_cast<Panel ^>(c) != nullptr || dynamic_cast<TabPage ^>(c) != nullptr || dynamic_cast<UserControl ^>(c) != nullptr)
    { c->BackColor=p->Panel;c->ForeColor=p->Text; }
    else if (dynamic_cast<Label ^>(c) != nullptr || dynamic_cast<CheckBox ^>(c) != nullptr || dynamic_cast<RadioButton^>(c) != nullptr)
    {
        c->ForeColor = p->Text;
    }
    else if (dynamic_cast<TextBoxBase ^>(c) != nullptr || dynamic_cast<ComboBox ^>(c) != nullptr ||
             dynamic_cast<NumericUpDown ^>(c) != nullptr)
    {
        c->BackColor = p->Panel;
        c->ForeColor = p->Text;
    }
    else {c->BackColor=p->Panel;c->ForeColor=p->Text;}
    OdysseyControlSettings::ApplyControlMetrics(c);
    for each (Control ^ child in c->Controls)
        Apply(child);
    auto inspector=dynamic_cast<OdysseyPropertyInspector^>(c);if(inspector!=nullptr)inspector->ReflowMetrics();
    auto preview=dynamic_cast<SettingsControlPreview^>(c);if(preview!=nullptr)preview->RefreshSample();
    OdysseyFieldArtwork::ApplyColors(c);
    OdysseyStandardArtwork::ApplyColors(c);
    OdysseyLayoutArtwork::ApplyColors(c);
    OdysseyNavigationArtwork::ApplyColors(c);
    c->Invalidate();
}
SolidBrush ^ OdysseyDrawing::Brush(Color color)
{
    int key = color.ToArgb();
    if (!brushes_->ContainsKey(key))
        brushes_->Add(key, gcnew SolidBrush(color));
    return brushes_[key];
}
Drawing::Pen ^ OdysseyDrawing::Pen(Color color)
{
    int key = color.ToArgb();
    if (!pens_->ContainsKey(key))
        pens_->Add(key, gcnew Drawing::Pen(color));
    return pens_[key];
}
static bool PanelHeader(ToolStrip^ strip)
{auto tag=dynamic_cast<String^>(strip->Tag);return tag=="panel-header"||tag=="active-panel-header";}
static OdysseyControlPreferences^ HeaderPreferences(ToolStrip^ owner)
{
    auto bar=dynamic_cast<OdysseyToolBar^>(owner);
    return bar!=nullptr&&bar->PreviewPreferences!=nullptr?bar->PreviewPreferences:OdysseyControlSettings::Current;
}
static Rectangle HeaderIconBounds(ToolStripItem^ item)
{
    auto p=HeaderPreferences(item->Owner);int w=OdysseyThemeManager::Scale(item->Owner,p->IconWidth),h=OdysseyThemeManager::Scale(item->Owner,p->IconHeight);
    w=Math::Min(w,item->Width);h=Math::Min(h,item->Height);
    if(dynamic_cast<ToolStripLabel^>(item)==nullptr)return Rectangle((item->Width-w)/2,(item->Height-h)/2,w,h);
    if(p->IconAlignment=="Center"&&p->TitleAlignment=="Center")
    {int text=Math::Min(Math::Max(0,item->Width-w-6),TextRenderer::MeasureText(item->Text,item->Font).Width);return Rectangle(Math::Max(0,(item->Width-w-6-text)/2),(item->Height-h)/2,w,h);}
    return Rectangle(p->IconAlignment=="Right"?item->Width-w:p->IconAlignment=="Center"?(item->Width-w)/2:0,(item->Height-h)/2,w,h);
}
static void DrawPanelSurface(Graphics^ g,Control^ owner,float margin,bool hover,bool pressed)
{
    g->Clear(owner->Parent==nullptr?OdysseyThemeManager::Palette->Separator:owner->Parent->BackColor);
    float w=owner->Width-2*margin,h=owner->Height-2*margin;
    float r=Math::Min((float)OdysseyThemeManager::Scale(owner,6),h/2);
    if(w<=2*r||h<=r)return;
    auto path=gcnew Drawing2D::GraphicsPath();auto state=g->Save();
    auto palette=OdysseyThemeManager::Palette;
    auto fill=gcnew Drawing2D::LinearGradientBrush(RectangleF(0.f,0.f,w,h),palette->Navy,Color::FromArgb(15,66,91),0.f);
    try{
        g->SmoothingMode=Drawing2D::SmoothingMode::AntiAlias;
        g->PixelOffsetMode=Drawing2D::PixelOffsetMode::HighQuality;
        g->TranslateTransform(margin,margin);
        path->AddLine(0.f,0.f,w-r,0.f);
        path->AddArc(w-2*r,0.f,2*r,2*r,270.f,90.f);
        path->AddArc(w-2*r,h-2*r,2*r,2*r,0.f,90.f);
        path->AddLine(w-r,h,0.f,h);path->CloseFigure();
        g->FillPath(fill,path);
        if(pressed||hover)
            g->FillPath(OdysseyDrawing::Brush(pressed?Color::FromArgb(44,Color::Black):Color::FromArgb(26,Color::White)),path);
        g->FillRectangle(OdysseyDrawing::Brush(palette->LipSyncGreen),0.f,0.f,(float)OdysseyThemeManager::Scale(owner,3),h);
    }
    finally{g->Restore(state);delete fill;delete path;}
}
static void DrawPanelTitle(Graphics^ g,Rectangle area,String^ text,Drawing::Font^ font,Color color,StringAlignment alignment)
{
    if(area.Width<=0)return;
    auto format=gcnew StringFormat(StringFormatFlags::NoWrap);
    auto state=g->Save();
    try{
        format->Alignment=alignment;
        format->LineAlignment=StringAlignment::Center;format->Trimming=StringTrimming::EllipsisCharacter;
        g->TextRenderingHint=System::Drawing::Text::TextRenderingHint::AntiAliasGridFit;
        g->DrawString(text,font,OdysseyDrawing::Brush(color),RectangleF((float)area.X,(float)area.Y,(float)area.Width,(float)area.Height),format);
    }finally{g->Restore(state);delete format;}
}
void OdysseyFlatRenderer::OnRenderToolStripBackground(ToolStripRenderEventArgs ^ e)
{
    if(dynamic_cast<String^>(e->ToolStrip->Tag)=="animation-tools"){
        e->Graphics->FillRectangle(OdysseyDrawing::Brush(OdysseyThemeManager::Palette->Panel),e->AffectedBounds);
        return;
    }
    if(PanelHeader(e->ToolStrip))
    {
        DrawPanelSurface(e->Graphics,e->ToolStrip,(float)OdysseyThemeManager::Scale(e->ToolStrip,HeaderPreferences(e->ToolStrip)->HeaderMargin),false,false);
        return;
    }
    String^ kind=dynamic_cast<ToolStripDropDown^>(e->ToolStrip)!=nullptr?"ContextMenu":dynamic_cast<MenuStrip^>(e->ToolStrip)!=nullptr?"MenuBar":dynamic_cast<StatusStrip^>(e->ToolStrip)!=nullptr?"StatusBar":"Toolbar";
    auto palette=OdysseyThemeManager::Palette;
    Color background=kind=="StatusBar"?palette->Status:kind=="MenuBar"?palette->Background:kind=="ContextMenu"?palette->Panel:palette->Secondary;
    e->Graphics->FillRectangle(OdysseyDrawing::Brush(background),e->AffectedBounds);
    OdysseyChromeArtwork::Surface(e->Graphics,e->ToolStrip->ClientRectangle,kind,e->ToolStrip->Enabled?"Enabled":"Disabled");
}
void OdysseyFlatRenderer::OnRenderToolStripBorder(ToolStripRenderEventArgs ^ e)
{
    if(PanelHeader(e->ToolStrip)||dynamic_cast<String^>(e->ToolStrip->Tag)=="animation-tools")return;
    // Native menu rows can extend into the frame; restore only the outer edge
    // after item painting, without covering text, checks or embedded controls.
    auto saved=e->Graphics->Save();
    try
    {
        auto bounds=e->ToolStrip->ClientRectangle;e->Graphics->ExcludeClip(Rectangle::Inflate(bounds,-2,-2));
        String^ kind=dynamic_cast<ToolStripDropDown^>(e->ToolStrip)!=nullptr?"ContextMenu":dynamic_cast<MenuStrip^>(e->ToolStrip)!=nullptr?"MenuBar":dynamic_cast<StatusStrip^>(e->ToolStrip)!=nullptr?"StatusBar":"Toolbar";
        OdysseyChromeArtwork::Surface(e->Graphics,bounds,kind,e->ToolStrip->Enabled?"Enabled":"Disabled");
    }
    finally{e->Graphics->Restore(saved);}
}
static bool ActiveItem(ToolStripItem^ item)
{
    auto button=dynamic_cast<ToolStripButton^>(item);
    return button!=nullptr&&button->Checked;
}
static Color ItemForeground(ToolStripItem^ item)
{
    auto p=OdysseyThemeManager::Palette;
    auto parent=item->GetCurrentParent();
    if(parent!=nullptr&&PanelHeader(parent))
    {
        if(!item->Enabled)return p->DisabledText;
        auto drop=dynamic_cast<ToolStripDropDownButton^>(item);
        if(drop!=nullptr)
        {
            if(!drop->ShowDropDownArrow&&drop->DisplayStyle==ToolStripItemDisplayStyle::Image)return OdysseyChromeArtwork::Foreground(item);
            return item->Pressed||item->Selected?p->BrandWhite:p->Text;
        }
        return p->BrandWhite;
    }
    if(parent!=nullptr&&dynamic_cast<String^>(parent->Tag)=="preview-toolbar"&&ActiveItem(item))return p->Navy;
    return OdysseyChromeArtwork::Foreground(item);
}
void OdysseyFlatRenderer::OnRenderButtonBackground(ToolStripItemRenderEventArgs ^ e)
{
    auto p=OdysseyThemeManager::Palette;
    bool active=ActiveItem(e->Item);
    auto ribbon=dynamic_cast<OdysseyToolBar^>(e->ToolStrip);
    if(dynamic_cast<String^>(e->ToolStrip->Tag)=="animation-tools"&&!active){
        auto bounds=Rectangle(Point::Empty,e->Item->Size);bounds.Inflate(-1,-1);
        Color fill=e->Item->Pressed?p->Pressed:e->Item->Selected?p->Hover:p->Secondary;
        e->Graphics->FillRectangle(OdysseyDrawing::Brush(fill),bounds);
        e->Graphics->DrawRectangle(OdysseyDrawing::Pen(e->Item->Selected?p->Focus:p->Grid),bounds);
        return;
    }
    if(dynamic_cast<String^>(e->ToolStrip->Tag)=="preview-toolbar")
    {
        auto bounds=Rectangle(Point::Empty,e->Item->Size);bounds.Inflate(-1,-1);
        Color fill=active?p->PreviewSelected:e->Item->Pressed?p->Pressed:e->Item->Selected?p->Hover:p->Secondary;
        e->Graphics->FillRectangle(OdysseyDrawing::Brush(fill),bounds);
        e->Graphics->DrawRectangle(OdysseyDrawing::Pen(e->Item->Selected?p->Focus:p->Border),bounds);
        return;
    }
    if(ribbon!=nullptr&&ribbon->CommandRibbon)
    {
        // Leave the ribbon gradient visible through every normal/disabled face.
        // Interaction feedback is translucent over that same continuous surface.
        if(e->Item->Enabled&&(e->Item->Selected||e->Item->Pressed||active))
        {
            auto bounds=Rectangle(Point::Empty,e->Item->Size);bounds.Inflate(-1,-1);
            auto overlay=Color::FromArgb(e->Item->Pressed?112:active?88:48,p->Accent);
            e->Graphics->FillRectangle(OdysseyDrawing::Brush(overlay),bounds);
            e->Graphics->DrawRectangle(OdysseyDrawing::Pen(p->Focus),bounds);
        }
        return;
    }
    if(!PanelHeader(e->ToolStrip)&&!(active&&String::Equals(dynamic_cast<String^>(e->Item->Tag),"recording")))
    {
        auto bounds=Rectangle(Point::Empty,e->Item->Size);bounds.Inflate(-1,-1);
        OdysseyChromeArtwork::Surface(e->Graphics,bounds,"ToolbarButton",OdysseyChromeArtwork::State(e->Item));return;
    }
    auto toolbar=dynamic_cast<OdysseyToolBar^>(e->ToolStrip);
    bool header=dynamic_cast<String^>(e->ToolStrip->Tag)!=nullptr;
    if(!e->Item->Enabled||e->Item->Selected||e->Item->Pressed||active||(!header&&(toolbar==nullptr||!toolbar->CommandRibbon)))
    {
        Color fill=!e->Item->Enabled?p->Disabled:e->Item->Pressed?p->Pressed:e->Item->Selected?p->Hover:
            active?(String::Equals(dynamic_cast<String^>(e->Item->Tag),"recording")?p->Error:p->Accent):p->Secondary;
        auto rect=Rectangle(1,1,Math::Max(1,e->Item->Width-3),Math::Max(1,e->Item->Height-3));
        e->Graphics->FillRectangle(OdysseyDrawing::Brush(fill),rect);
        e->Graphics->DrawRectangle(OdysseyDrawing::Pen(e->Item->Selected?p->Focus:p->Border),rect);
    }
}
void OdysseyFlatRenderer::OnRenderDropDownButtonBackground(ToolStripItemRenderEventArgs^ e)
{
    if(!PanelHeader(e->ToolStrip)){OnRenderButtonBackground(e);return;}
    auto bounds=Rectangle(Point::Empty,e->Item->Size);bounds.Inflate(-1,-1);
    auto drop=dynamic_cast<ToolStripDropDownButton^>(e->Item);
    if(drop!=nullptr&&!drop->ShowDropDownArrow&&drop->DisplayStyle==ToolStripItemDisplayStyle::Image)
    {
        OdysseyChromeArtwork::Surface(e->Graphics,bounds,"ToolbarButton",OdysseyChromeArtwork::State(e->Item));return;
    }
    OdysseyFieldArtwork::Field(e->Graphics,bounds,"DropdownButton",Math::Min(bounds.Width/2,(int)Math::Round(bounds.Height*52.0/64)),e->Item->Enabled,e->Item->Selected||e->Item->Pressed);
}
void OdysseyFlatRenderer::OnRenderMenuItemBackground(ToolStripItemRenderEventArgs ^ e)
{
    OdysseyChromeArtwork::Surface(e->Graphics,Rectangle(Point::Empty,e->Item->Size),dynamic_cast<ToolStripDropDown^>(e->ToolStrip)!=nullptr?"ContextMenuItem":"MenuBarItem",OdysseyChromeArtwork::State(e->Item));
}
void OdysseyFlatRenderer::OnRenderToolStripStatusLabelBackground(ToolStripItemRenderEventArgs^ e)
{
    OdysseyChromeArtwork::Surface(e->Graphics,Rectangle(Point::Empty,e->Item->Size),"StatusItem",OdysseyChromeArtwork::State(e->Item));
    auto label=dynamic_cast<ToolStripStatusLabel^>(e->Item);
    if(label!=nullptr&&label->BorderSides!=ToolStripStatusLabelBorderSides::None)
    {
        bool enabled=label->Enabled;
        if((label->BorderSides&ToolStripStatusLabelBorderSides::Top)!=ToolStripStatusLabelBorderSides::None)OdysseyChromeArtwork::Symbol(e->Graphics,Rectangle(2,0,Math::Max(0,label->Width-4),1),"StatusSeparator",enabled?"Enabled":"Disabled",false,true);
        if((label->BorderSides&ToolStripStatusLabelBorderSides::Bottom)!=ToolStripStatusLabelBorderSides::None)OdysseyChromeArtwork::Symbol(e->Graphics,Rectangle(2,label->Height-1,Math::Max(0,label->Width-4),1),"StatusSeparator",enabled?"Enabled":"Disabled",false,true);
        if((label->BorderSides&ToolStripStatusLabelBorderSides::Left)!=ToolStripStatusLabelBorderSides::None)OdysseyChromeArtwork::Symbol(e->Graphics,Rectangle(0,2,1,Math::Max(0,label->Height-4)),"StatusSeparator",enabled?"Enabled":"Disabled",false,false);
        if((label->BorderSides&ToolStripStatusLabelBorderSides::Right)!=ToolStripStatusLabelBorderSides::None)OdysseyChromeArtwork::Symbol(e->Graphics,Rectangle(label->Width-1,2,1,Math::Max(0,label->Height-4)),"StatusSeparator",enabled?"Enabled":"Disabled",false,false);
    }
}
void OdysseyFlatRenderer::OnRenderStatusStripSizingGrip(ToolStripRenderEventArgs^ e)
{
    auto status=dynamic_cast<StatusStrip^>(e->ToolStrip);if(status==nullptr||!status->SizingGrip)return;
    int size=Math::Min(OdysseyThemeManager::Scale(status,12),Math::Max(1,status->Height-4));
    auto bounds=Rectangle(status->RightToLeft==RightToLeft::Yes?2:Math::Max(0,status->Width-size-2),Math::Max(0,status->Height-size-2),size,size);
    OdysseyChromeArtwork::Symbol(e->Graphics,bounds,"StatusResizeGrip",status->Enabled?"Enabled":"Disabled",status->RightToLeft==RightToLeft::Yes,false);
}
void OdysseyFlatRenderer::OnRenderOverflowButtonBackground(ToolStripItemRenderEventArgs^ e)
{
    auto state=OdysseyChromeArtwork::State(e->Item);auto bounds=Rectangle(Point::Empty,e->Item->Size);
    OdysseyChromeArtwork::Surface(e->Graphics,bounds,"ToolbarButton",state);
    bounds.Inflate(-2,-4);
    OdysseyChromeArtwork::Symbol(e->Graphics,bounds,"ToolbarOverflow",state=="Hovered"?"Selected":state,e->ToolStrip->RightToLeft==RightToLeft::Yes,e->ToolStrip->Orientation==Orientation::Vertical);
}
void OdysseyFlatRenderer::OnRenderSplitButtonBackground(ToolStripItemRenderEventArgs^ e)
{
    OnRenderButtonBackground(e);auto split=dynamic_cast<ToolStripSplitButton^>(e->Item);
    if(split!=nullptr)ToolStripProfessionalRenderer::OnRenderArrow(gcnew ToolStripArrowRenderEventArgs(e->Graphics,e->Item,split->DropDownButtonBounds,ItemForeground(e->Item),ArrowDirection::Down));
}
void OdysseyFlatRenderer::OnRenderItemCheck(ToolStripItemImageRenderEventArgs^ e)
{
    auto menu=dynamic_cast<ToolStripMenuItem^>(e->Item);
    if(menu!=nullptr&&menu->CheckState==CheckState::Indeterminate){ToolStripProfessionalRenderer::OnRenderItemCheck(e);return;}
    auto image=OdysseyIconRegistry::GetSelectionComponent("Checkbox",e->Item->Enabled,true);
    e->Graphics->DrawImage(image,e->ImageRectangle,Rectangle(22,22,212,212),GraphicsUnit::Pixel);
}
void OdysseyFlatRenderer::OnRenderItemText(ToolStripItemTextRenderEventArgs^ e)
{
    e->TextColor=ItemForeground(e->Item);
    if(PanelHeader(e->ToolStrip)&&dynamic_cast<ToolStripLabel^>(e->Item)!=nullptr)
    {
        auto p=HeaderPreferences(e->ToolStrip);auto area=Rectangle(0,0,e->Item->Width,e->Item->Height);
        if(p->ShowPanelIcons)
        {
            auto icon=HeaderIconBounds(e->Item);int gap=6;
            if(p->IconAlignment=="Left"){area.X=icon.Right+gap;area.Width-=area.X;}
            else if(p->IconAlignment=="Right")area.Width=Math::Max(0,icon.Left-gap);
            else if(p->TitleAlignment=="Center") {area.X=icon.Right+gap;area.Width=Math::Max(0,e->Item->Width-2*icon.Left-icon.Width-gap);}
            else if(p->TitleAlignment=="Right"){area.X=icon.Right+gap;area.Width-=area.X;}
            else area.Width=Math::Max(0,icon.Left-gap);
        }
        auto alignment=p->TitleAlignment=="Center"?StringAlignment::Center:p->TitleAlignment=="Right"?StringAlignment::Far:StringAlignment::Near;
        DrawPanelTitle(e->Graphics,area,e->Text,e->Item->Font,e->TextColor,alignment);
        return;
    }
    // The stock renderer substitutes system grey for disabled item text.
    // Paint the existing text/font/bounds directly to honour the disabled token.
    if(e->TextDirection==ToolStripTextDirection::Horizontal)
        TextRenderer::DrawText(e->Graphics,e->Text,e->TextFont,e->TextRectangle,e->TextColor,e->TextFormat);
    else ToolStripProfessionalRenderer::OnRenderItemText(e);
}
void OdysseyFlatRenderer::OnRenderItemImage(ToolStripItemImageRenderEventArgs^ e)
{
    auto ribbon=dynamic_cast<OdysseyToolBar^>(e->Item->Owner);
    if((OdysseyThemeManager::Preset=="Light"||OdysseyThemeManager::Preset=="Dark")&&((ribbon!=nullptr&&ribbon->CommandRibbon)||(e->Image!=nullptr&&String::Equals(e->Image->Tag,"supplied-artwork"))))
    {
        // Composite the original alpha directly; disabled artwork changes only
        // opacity, so transparent pixels never acquire a colour-key backplate.
        if(e->Image==nullptr)return;
        auto bounds=PanelHeader(e->ToolStrip)||String::Equals(e->ToolStrip->Tag,"output-title")?HeaderIconBounds(e->Item):e->ImageRectangle;
        if(e->Item->Enabled)e->Graphics->DrawImage(e->Image,bounds);
        else
        {
            auto attributes=gcnew Imaging::ImageAttributes();auto matrix=gcnew Imaging::ColorMatrix();matrix->Matrix33=.42f;
            try{attributes->SetColorMatrix(matrix);e->Graphics->DrawImage(e->Image,bounds,0,0,e->Image->Width,e->Image->Height,GraphicsUnit::Pixel,attributes);}
            finally{delete attributes;}
        }
        return;
    }
    // Tint only the existing monochrome tool glyphs. The separate brand bitmap
    // in OdysseyToolBar::OnPaint is never recoloured or replaced.
    if(e->Image==nullptr)return;
    Color color=ItemForeground(e->Item);
    auto matrix=gcnew Imaging::ColorMatrix();matrix->Matrix00=0;matrix->Matrix11=0;matrix->Matrix22=0;
    matrix->Matrix40=color.R/255.0f;matrix->Matrix41=color.G/255.0f;matrix->Matrix42=color.B/255.0f;
    auto attributes=gcnew Imaging::ImageAttributes();
    try{attributes->SetColorMatrix(matrix);e->Graphics->DrawImage(e->Image,PanelHeader(e->ToolStrip)||String::Equals(e->ToolStrip->Tag,"output-title")?HeaderIconBounds(e->Item):e->ImageRectangle,0,0,e->Image->Width,e->Image->Height,GraphicsUnit::Pixel,attributes);}
    finally{delete attributes;}
}
void OdysseyFlatRenderer::OnRenderArrow(ToolStripArrowRenderEventArgs^ e)
{
    if(e->Item->Owner!=nullptr&&PanelHeader(e->Item->Owner)&&dynamic_cast<ToolStripDropDownButton^>(e->Item)!=nullptr&&e->Direction==ArrowDirection::Down)return;
    if(e->Direction==ArrowDirection::Left||e->Direction==ArrowDirection::Right)
    {auto bounds=e->ArrowRectangle;bounds.Inflate(-2,-1);OdysseyChromeArtwork::Symbol(e->Graphics,bounds,"ContextSubmenuArrow",OdysseyChromeArtwork::State(e->Item),e->Direction==ArrowDirection::Left,false);return;}
    e->ArrowColor=ItemForeground(e->Item);ToolStripProfessionalRenderer::OnRenderArrow(e);
}
void OdysseyFlatRenderer::OnRenderSeparator(ToolStripSeparatorRenderEventArgs^ e)
{
    if(dynamic_cast<ToolStripDropDown^>(e->ToolStrip)!=nullptr)
        OdysseyChromeArtwork::Symbol(e->Graphics,Rectangle(5,e->Item->Height/2-1,Math::Max(0,e->Item->Width-10),2),"ContextMenuSeparator",e->Item->Enabled?"Enabled":"Disabled",false,false);
    else if(dynamic_cast<StatusStrip^>(e->ToolStrip)!=nullptr)
        OdysseyChromeArtwork::Symbol(e->Graphics,Rectangle(e->Item->Width/2,3,1,Math::Max(0,e->Item->Height-6)),"StatusSeparator",e->Item->Enabled?"Enabled":"Disabled",false,false);
    else OdysseyLayoutArtwork::Separator(e->Graphics,Rectangle(3,3,Math::Max(0,e->Item->Width-6),Math::Max(0,e->Item->Height-6)),e->Vertical,e->Item->Enabled);
}
void OdysseyFlatRenderer::OnRenderImageMargin(ToolStripRenderEventArgs ^)
{ /* Keep the supplied context-menu surface beneath native checks and icons. */ }
OdysseyPanelTitle::OdysseyPanelTitle(String^ caption)
{
    Text=caption;Dock=DockStyle::Fill;Margin=System::Windows::Forms::Padding(0);
    SetStyle(ControlStyles::UserPaint|ControlStyles::OptimizedDoubleBuffer|ControlStyles::ResizeRedraw,true);
    AccessibleRole=System::Windows::Forms::AccessibleRole::StaticText;
}
void OdysseyPanelTitle::OnPaint(PaintEventArgs^ e)
{
    auto p=OdysseyThemeManager::Palette;
    DrawPanelSurface(e->Graphics,this,0.f,false,false);
    int pad=OdysseyThemeManager::Scale(this,10);
    auto font=OdysseyThemeManager::PanelTitleFont;
    int detail=String::IsNullOrEmpty(detail_)?0:Math::Min(Width/2,TextRenderer::MeasureText(detail_,font).Width+pad);
    DrawPanelTitle(e->Graphics,Rectangle(pad,0,Width-2*pad-detail,Height),Text,font,p->BrandWhite,StringAlignment::Near);
    if(detail>0)DrawPanelTitle(e->Graphics,Rectangle(Width-pad-detail,0,detail,Height),detail_,font,p->BrandWhite,StringAlignment::Far);
}
OdysseySectionHeader::OdysseySectionHeader()
{
    CompactHeight=true;
    int h=OdysseyThemeManager::Scale(this,24);
    MinimumSize=Drawing::Size(0,h);
    Height=h;
    Font=OdysseyThemeManager::PanelTitleFont;
    Cursor=Cursors::Hand;
}
void OdysseySectionHeader::OnPaint(PaintEventArgs^ e)
{
    auto g=e->Graphics;
    auto palette=OdysseyThemeManager::Palette;
    DrawPanelSurface(g,this,0.f,Enabled&&hot_,Enabled&&pressed_&&(hot_||!Capture));
    auto color=Enabled?palette->BrandWhite:palette->DisabledText;
    int inset=OdysseyThemeManager::Scale(this,24);
    auto area=Rectangle(inset,0,Width-inset-OdysseyThemeManager::Scale(this,6),Height);
    DrawPanelTitle(g,area,AccessibleName,Font,color,StringAlignment::Near);
    // Keep the disclosure mark centered independently of the font's glyph metrics.
    float x=static_cast<float>(OdysseyThemeManager::Scale(this,14)),y=Height*.5f;
    float r=static_cast<float>(OdysseyThemeManager::Scale(this,4));
    auto saved=g->Save();
    auto pen=gcnew Drawing::Pen(color,1.6f*DeviceDpi/96.f);
    try{
        g->SmoothingMode=Drawing2D::SmoothingMode::AntiAlias;
        pen->LineJoin=Drawing2D::LineJoin::Round;
        g->TranslateTransform(x,y);
        if(Expanded)g->RotateTransform(90.f);
        g->DrawLines(pen,gcnew array<PointF>{PointF(-r*.5f,-r),PointF(r*.5f,0.f),PointF(-r*.5f,r)});
    }finally{delete pen;g->Restore(saved);}
    if(Focused&&ShowFocusCues&&area.Width>0)
        ControlPaint::DrawFocusRectangle(g,Rectangle::Inflate(area,0,-2),color,palette->Navy);
}
OdysseyButton^ OdysseyButton::AddMediaTool(ToolStrip^ bar,OdysseyToolTip^ tips,String^ icon,String^ hint,EventHandler^ action){
    auto button=gcnew OdysseyButton();
    button->CompactSquare=true;button->MediaPlaybackButton=true;
    button->PreserveImageColors=icon!="follow"&&icon!="previousKey"&&icon!="nextKey"&&!icon->StartsWith("editor-");
    button->Image=OdysseyIconRegistry::GetMedia(icon,20);button->Tag=icon;
    button->AccessibleName=hint;tips->SetToolTip(button,hint);
    int size=OdysseyThemeManager::Scale(bar,24);
    button->Size=Drawing::Size(size,size);button->Click+=action;
    auto host=gcnew ToolStripControlHost(button);host->AutoSize=false;
    host->Size=button->Size;host->Margin=System::Windows::Forms::Padding(0,0,OdysseyThemeManager::Scale(bar,4),0);
    bar->Items->Add(host);return button;
}
OdysseyButton::OdysseyButton()
{
    SetStyle(ControlStyles::UserPaint|ControlStyles::AllPaintingInWmPaint|ControlStyles::OptimizedDoubleBuffer|ControlStyles::ResizeRedraw,true);
    Height = OdysseyThemeManager::Scale(this,OdysseyControlSettings::Current->ButtonHeight);
    MinimumSize = Drawing::Size(28,Height);
    FlatStyle = System::Windows::Forms::FlatStyle::Flat;
    FlatAppearance->BorderSize = 1;
    FlatAppearance->BorderColor = OdysseyThemeManager::Palette->Border;
    BackColor = OdysseyThemeManager::Palette->Secondary;
    ForeColor = OdysseyThemeManager::Palette->Icon;
    Font = OdysseyThemeManager::Font;
}
void OdysseyButton::OnMouseEnter(EventArgs ^ e)
{
    hot_ = true;
    Invalidate();
    Button::OnMouseEnter(e);
}
void OdysseyButton::OnMouseLeave(EventArgs ^ e)
{
    hot_ = false;
    Invalidate();
    Button::OnMouseLeave(e);
}
void OdysseyButton::OnMouseDown(MouseEventArgs^ e)
{ if(e->Button==System::Windows::Forms::MouseButtons::Left){pressed_=true;Invalidate();}Button::OnMouseDown(e); }
void OdysseyButton::OnMouseUp(MouseEventArgs^ e)
{ pressed_=false;Invalidate();Button::OnMouseUp(e); }
void OdysseyButton::OnMouseCaptureChanged(EventArgs^ e)
{ if(!Capture){pressed_=false;Invalidate();}Button::OnMouseCaptureChanged(e); }
void OdysseyButton::OnKeyDown(KeyEventArgs^ e)
{ if(e->KeyCode==Keys::Space){pressed_=true;Invalidate();}Button::OnKeyDown(e); }
void OdysseyButton::OnKeyUp(KeyEventArgs^ e)
{ pressed_=false;Invalidate();Button::OnKeyUp(e); }
void OdysseyButton::OnLostFocus(EventArgs^ e)
{ pressed_=false;Invalidate();Button::OnLostFocus(e); }
void OdysseyButton::OnPaint(PaintEventArgs ^ e)
{
    auto p = OdysseyThemeManager::Palette;
    bool custom=OdysseyThemeManager::Preset!="Light"&&OdysseyThemeManager::Preset!="Dark";
    auto g = e->Graphics;
    g->Clear(Parent == nullptr ? p->Background : Parent->BackColor);
    auto r = Rectangle(0, 0, Width - 1, Height - 1);
    bool active=Primary||BackColor==p->Accent||BackColor==p->Success||BackColor==p->Error;
    bool down=pressed_&&(hot_||!Capture);
    auto fill=!Enabled?p->Disabled:down?p->Pressed:hot_?p->Hover:Primary?p->Accent:BackColor;
    auto foreground=!Enabled?p->DisabledText:down||hot_?p->Icon:active?p->ActiveText:ForeColor;
    bool semantic=SemanticFace||BackColor==p->Success||BackColor==p->Error;
    if(SemanticFace){fill=BackColor;foreground=p->BrandWhite;}
    bool lightMedia=MediaPlaybackButton&&(OdysseyThemeManager::BasePreset=="Dark"||custom);
    if(lightMedia)
    {
        fill=!Enabled?p->Disabled:down?p->Pressed:hot_?p->Hover:p->PlaybackFace;
        foreground=!Enabled?p->DisabledText:OdysseyThemeManager::BasePreset=="Dark"?p->Navy:p->Icon;
        // The whole hit area is the light surface; the source icon keeps its alpha.
        g->FillRectangle(OdysseyDrawing::Brush(fill),ClientRectangle);
        g->DrawRectangle(OdysseyDrawing::Pen(Focused||active?p->Focus:p->Border),r);
    }
    else if(!PreserveImageColors&&!semantic)
    {
        String^ state=!Enabled?"Disabled":down||active?"Selected":hot_?"Hovered":Focused?"Focused":"Enabled";
        OdysseyStandardArtwork::Surface(g,ClientRectangle,"Button",state);
        foreground=!Enabled?p->DisabledText:down||active||hot_?p->BrandWhite:p->Text;
        fill=down||active?p->Navy:hot_?p->Focus:BackColor;
        if(Focused&&(down||active||hot_))
        {
            auto saved=g->Save();g->ExcludeClip(Rectangle::Inflate(ClientRectangle,-2,-2));
            OdysseyStandardArtwork::Surface(g,ClientRectangle,"Button","Focused");g->Restore(saved);
        }
    }
    else
    {
        g->FillRectangle(OdysseyDrawing::Brush(fill),r);
        g->DrawRectangle(OdysseyDrawing::Pen(Focused?p->Focus:p->Border),r);
    }
    if(PreserveImageColors&&active&&Enabled)g->DrawRectangle(OdysseyDrawing::Pen(p->Focus),Rectangle(1,1,Width-3,Height-3));
    if (Image != nullptr)
    {
        int x = Text->Length == 0 ? (Width - Image->Width) / 2 : 8;
        int y = (Height - Image->Height) / 2;
        if(PreserveImageColors&&!(custom&&MediaPlaybackButton))
        {
            if(Enabled)g->DrawImage(Image,x,y,Image->Width,Image->Height);
            else ControlPaint::DrawImageDisabled(g,Image,x,y,fill);
        }
        else
        {
        auto matrix=gcnew Imaging::ColorMatrix();matrix->Matrix00=0;matrix->Matrix11=0;matrix->Matrix22=0;
        matrix->Matrix40=foreground.R/255.0f;matrix->Matrix41=foreground.G/255.0f;matrix->Matrix42=foreground.B/255.0f;
        auto attributes=gcnew Imaging::ImageAttributes();
        try{attributes->SetColorMatrix(matrix);g->DrawImage(Image,Rectangle(x,y,Image->Width,Image->Height),0,0,Image->Width,Image->Height,GraphicsUnit::Pixel,attributes);}
        finally{delete attributes;}
        }
    }
    auto text = r;
    if (Image != nullptr && Text->Length > 0)
    {
        text.X += Image->Width + 12;
        text.Width -= Image->Width + 16;
    }
    TextRenderer::DrawText(g, Text, Font, text, foreground,
                           (TextAlign == ContentAlignment::MiddleLeft
                                ? TextFormatFlags::Left | TextFormatFlags::LeftAndRightPadding
                                : TextFormatFlags::HorizontalCenter) |
                               TextFormatFlags::VerticalCenter | TextFormatFlags::EndEllipsis |
                               (UseMnemonic ? TextFormatFlags::Default : TextFormatFlags::NoPrefix) |
                               (Text->Length == 1 && Width < Height ? TextFormatFlags::NoPadding : TextFormatFlags::Default));
    if (Focused && ShowFocusCues)
        ControlPaint::DrawFocusRectangle(g, Rectangle(3, 3, Width - 6, Height - 6), foreground, fill);
}
void OdysseyToolBar::OnPaint(PaintEventArgs ^ e)
{
    ToolStrip::OnPaint(e);
    if (!CommandRibbon)
        return;
    auto p = OdysseyThemeManager::Palette;
    int start = 4, end = 4, groupIndex = 0;
    for each (ToolStripItem ^ item in Items)
    {
        if (!item->IsOnOverflow && item->Available)
        {
            end = item->Bounds.Right;
            if (dynamic_cast<ToolStripSeparator ^>(item) != nullptr)
            {
                auto caption = dynamic_cast<String ^>(item->Tag);
                if (caption != nullptr)
                    TextRenderer::DrawText(e->Graphics, caption, Font,
                                           Rectangle(start, Height - 20, Math::Max(1, end - start - 6), 18), p->SecondaryText,
                                           TextFormatFlags::HorizontalCenter | TextFormatFlags::VerticalCenter);
                start = end + 4;
                ++groupIndex;
            }
        }
    }
    if (end > start)
        TextRenderer::DrawText(e->Graphics,
                               (gcnew array<String ^>{"Project", "Preparation", "Animation", "Integration",
                                                      "Tools"})[Math::Min(4, groupIndex)],
                               Font, Rectangle(start, Height - 20, end - start, 18), p->SecondaryText,
                               TextFormatFlags::HorizontalCenter | TextFormatFlags::VerticalCenter);
    if (brandLogo_!=nullptr && Width - end > OdysseyThemeManager::Scale(this,210))
    {
        int inset=OdysseyThemeManager::Scale(this,12);
        int width=Math::Min(Width-end-inset*2,OdysseyThemeManager::Scale(this,310));
        int height=Math::Min(Height-inset*2,width*brandLogo_->Height/brandLogo_->Width);
        width=height*brandLogo_->Width/brandLogo_->Height;
        auto previous=e->Graphics->InterpolationMode;
        e->Graphics->InterpolationMode=System::Drawing::Drawing2D::InterpolationMode::HighQualityBicubic;
        e->Graphics->DrawImage(brandLogo_,Rectangle(Width-inset-width,(Height-height)/2,width,height));
        e->Graphics->InterpolationMode=previous;
    }
}
void OdysseyToolBar::CommandRibbon::set(bool value)
{
    commandRibbon_=value;
    if(value&&brandLogo_==nullptr)brandLogo_=Odyssey::Classes::Global::Application::SdkBranding::CreateImage(Odyssey::Classes::Global::Application::OdysseyBrandAsset::LipSyncLogo);
    Invalidate();
}
OdysseyToolBar::~OdysseyToolBar(){delete brandLogo_;brandLogo_=nullptr;}
static void DrawSelectionGlyph(Graphics^ graphics, String^ kind, bool enabled, bool selected, Rectangle bounds)
{
    auto state=graphics->Save();
    try
    {
        graphics->InterpolationMode=Drawing2D::InterpolationMode::HighQualityBicubic;
        graphics->PixelOffsetMode=Drawing2D::PixelOffsetMode::HighQuality;
        Rectangle source=kind=="ToggleSwitch"?Rectangle(13,65,230,126):Rectangle(22,22,212,212);
        graphics->DrawImage(OdysseyIconRegistry::GetSelectionComponent(kind,enabled,selected),bounds,source,GraphicsUnit::Pixel);
    }
    finally { graphics->Restore(state); }
}
static Drawing::Size SelectionPreferredSize(ButtonBase^ control,bool toggle)
{
    auto text=TextRenderer::MeasureText(control->Text,control->Font,Drawing::Size::Empty,TextFormatFlags::SingleLine);
    int glyph=OdysseyThemeManager::Scale(control,16),width=OdysseyThemeManager::Scale(control,toggle?30:16);
    int gap=String::IsNullOrEmpty(control->Text)?0:OdysseyThemeManager::Scale(control,4);
    return Drawing::Size(width+gap+text.Width+control->Padding.Horizontal+2,
        Math::Max(glyph,text.Height)+control->Padding.Vertical+4);
}
static void PaintSelection(ButtonBase^ control,PaintEventArgs^ e,String^ kind,bool selected,
    ContentAlignment checkAlign,bool focusCues,bool keyboardCues)
{
    // Transparent ButtonBase controls can retain native text during WM_PRINT.
    // Repaint the solid parent surface before drawing the custom glyph and label.
    Color background=control->BackColor;
    for(Control^ parent=control->Parent;background.A==0&&parent!=nullptr;parent=parent->Parent)background=parent->BackColor;
    if(background.A==0)background=OdysseyThemeManager::Palette->Panel;
    e->Graphics->FillRectangle(OdysseyDrawing::Brush(background),control->ClientRectangle);
    auto area=control->ClientRectangle;area.X+=control->Padding.Left;area.Y+=control->Padding.Top;
    area.Width-=control->Padding.Horizontal;area.Height-=control->Padding.Vertical;
    if(area.Width<=0||area.Height<=0)return;
    int height=Math::Min(area.Height,OdysseyThemeManager::Scale(control,16));
    int width=kind=="ToggleSwitch"?(int)Math::Round(height*230.0/126):height;
    width=Math::Min(width,area.Width);
    bool right=checkAlign==ContentAlignment::TopRight||checkAlign==ContentAlignment::MiddleRight||checkAlign==ContentAlignment::BottomRight;
    if(control->RightToLeft==RightToLeft::Yes)right=!right;
    int y=checkAlign==ContentAlignment::TopLeft||checkAlign==ContentAlignment::TopRight?area.Top:
        checkAlign==ContentAlignment::BottomLeft||checkAlign==ContentAlignment::BottomRight?area.Bottom-height:area.Top+(area.Height-height)/2;
    Rectangle glyph(right?area.Right-width:area.Left,y,width,height);
    DrawSelectionGlyph(e->Graphics,kind,control->Enabled,selected,glyph);
    int gap=OdysseyThemeManager::Scale(control,4);
    Rectangle text=right?Rectangle(area.Left,area.Top,Math::Max(0,area.Width-width-gap),area.Height):
        Rectangle(glyph.Right+gap,area.Top,Math::Max(0,area.Width-width-gap),area.Height);
    auto flags=TextFormatFlags::VerticalCenter|TextFormatFlags::SingleLine|TextFormatFlags::EndEllipsis|TextFormatFlags::NoPadding;
    if(!control->UseMnemonic)flags=flags|TextFormatFlags::NoPrefix;
    else if(!keyboardCues)flags=flags|TextFormatFlags::HidePrefix;
    if(control->RightToLeft==RightToLeft::Yes)flags=flags|TextFormatFlags::RightToLeft|TextFormatFlags::Right;
    TextRenderer::DrawText(e->Graphics,control->Text,control->Font,text,
        control->Enabled?control->ForeColor:OdysseyThemeManager::Palette->DisabledText,flags);
    if(control->Focused&&focusCues){auto focus=control->ClientRectangle;focus.Inflate(-1,-1);ControlPaint::DrawFocusRectangle(e->Graphics,focus,control->ForeColor,control->BackColor);}
}
OdysseyCheckBox::OdysseyCheckBox()
{
    SetStyle(ControlStyles::UserPaint|ControlStyles::AllPaintingInWmPaint|ControlStyles::OptimizedDoubleBuffer|ControlStyles::ResizeRedraw,true);
    Font=OdysseyThemeManager::Font;BackColor=Color::Transparent;ForeColor=OdysseyThemeManager::Palette->Text;
}
Drawing::Size OdysseyCheckBox::GetPreferredSize(Drawing::Size){return SelectionPreferredSize(this,false);}
void OdysseyCheckBox::OnPaint(PaintEventArgs^ e)
{
    // Preserve native presentation for states with no supplied artwork.
    if(ThreeState||CheckState==System::Windows::Forms::CheckState::Indeterminate||Appearance==System::Windows::Forms::Appearance::Button){CheckBox::OnPaint(e);return;}
    PaintSelection(this,e,"Checkbox",Checked,CheckAlign,ShowFocusCues,ShowKeyboardCues);
}
OdysseyRadioButton::OdysseyRadioButton()
{
    SetStyle(ControlStyles::UserPaint|ControlStyles::AllPaintingInWmPaint|ControlStyles::OptimizedDoubleBuffer|ControlStyles::ResizeRedraw,true);
    Font=OdysseyThemeManager::Font;BackColor=Color::Transparent;ForeColor=OdysseyThemeManager::Palette->Text;
}
Drawing::Size OdysseyRadioButton::GetPreferredSize(Drawing::Size){return SelectionPreferredSize(this,false);}
void OdysseyRadioButton::OnPaint(PaintEventArgs^ e)
{
    if(Appearance==System::Windows::Forms::Appearance::Button){RadioButton::OnPaint(e);return;}
    PaintSelection(this,e,"RadioButton",Checked,CheckAlign,ShowFocusCues,ShowKeyboardCues);
}
OdysseyToggleSwitch::OdysseyToggleSwitch(){AccessibleRole=System::Windows::Forms::AccessibleRole::CheckButton;}
Drawing::Size OdysseyToggleSwitch::GetPreferredSize(Drawing::Size){return SelectionPreferredSize(this,true);}
void OdysseyToggleSwitch::OnPaint(PaintEventArgs^ e)
{
    if(ThreeState||CheckState==System::Windows::Forms::CheckState::Indeterminate||Appearance==System::Windows::Forms::Appearance::Button){OdysseyCheckBox::OnPaint(e);return;}
    PaintSelection(this,e,"ToggleSwitch",Checked,CheckAlign,ShowFocusCues,ShowKeyboardCues);
}
ToolStripItem^ OdysseyToolBar::CreateDefaultItem(String^ text,Image^ image,EventHandler^ click)
{return gcnew OdysseyToolbarButton(text,image,click);}
ToolStripItem^ OdysseyMenuBar::CreateDefaultItem(String^ text,Image^ image,EventHandler^ click)
{return gcnew OdysseyMenuItem(text,image,click);}
void OdysseyToolBar::SizePanelHeader(OdysseyControlPreferences^ preferences)
{
    int iconWidth=preferences->IconWidth,iconHeight=preferences->IconHeight;
    int actionHeight=iconHeight+2*preferences->HeaderButtonPadding;
    int contentHeight=Math::Max(preferences->TitleHeight,Math::Max(preferences->ShowPanelIcons?iconHeight:0,
        preferences->ShowPanelMenus||preferences->ShowPanelCloseButtons||preferences->ShowPanelMaximizeButtons?actionHeight:0));
    Height=OdysseyThemeManager::Scale(this,contentHeight+2*preferences->HeaderPadding+2*preferences->HeaderMargin);
    int inset=OdysseyThemeManager::Scale(this,preferences->HeaderPadding+preferences->HeaderMargin);
    Padding=System::Windows::Forms::Padding(inset+OdysseyThemeManager::Scale(this,7),inset,inset+OdysseyThemeManager::Scale(this,3),inset);
    ImageScalingSize=Drawing::Size(OdysseyThemeManager::Scale(this,iconWidth),OdysseyThemeManager::Scale(this,iconHeight));
}
OdysseyToolBar::OdysseyToolBar()
{
    DoubleBuffered=true;OdysseyChromeArtwork::Attach(this);
    GripStyle = ToolStripGripStyle::Hidden;
    Renderer = gcnew OdysseyFlatRenderer();
    BackColor = OdysseyThemeManager::Palette->Background;
    ForeColor = OdysseyThemeManager::Palette->Text;
    Font = OdysseyThemeManager::Font;
    ImageScalingSize = Drawing::Size(16, 16);
    CanOverflow = true;
    Padding = System::Windows::Forms::Padding(4);
}
OdysseyMenuBar::OdysseyMenuBar()
{
    DoubleBuffered=true;OdysseyChromeArtwork::Attach(this);
    Renderer = gcnew OdysseyFlatRenderer();
    BackColor = OdysseyThemeManager::Palette->Background;
    ForeColor = OdysseyThemeManager::Palette->Text;
    Font = OdysseyThemeManager::Font;
}
OdysseyTabControl::OdysseyTabControl()
{
    DrawMode = TabDrawMode::OwnerDrawFixed;
    ItemSize = Drawing::Size(100, HeaderHeight());
    Padding = Point(TabPreferences()->TabPaddingX,TabPreferences()->TabPaddingY);
    Dock = DockStyle::Fill;
    Font = OdysseyThemeManager::Font;
    SetStyle(ControlStyles::UserPaint | ControlStyles::AllPaintingInWmPaint | ControlStyles::OptimizedDoubleBuffer |
                 ControlStyles::ResizeRedraw,
             true);
}
Rectangle OdysseyTabControl::DisplayRectangle::get()
{
    int top = HideSingleTab && TabCount <= 1 ? 0 : HeaderHeight();
    // Dock groups carry panels with their own content frame and title cap.
    // A second frame here would inset the title inside the container.
    int border=HideSingleTab?0:2;
    return Rectangle(border, top + border, Math::Max(0, ClientSize.Width - 2*border), Math::Max(0, ClientSize.Height - top - 2*border));
}
int OdysseyTabControl::HeaderWidth(int index)
{
    return Math::Max(OdysseyThemeManager::Scale(this,70),TextRenderer::MeasureText(TabPages[index]->Text,Font).Width+2*OdysseyThemeManager::Scale(this,TabPreferences()->TabPaddingX)+(TabIcon(index)!=nullptr?OdysseyThemeManager::Scale(this,26):0));
}
Rectangle OdysseyTabControl::TabBounds(int index)
{
    int x = 0;
    for (int i = firstTab_; i <= index && i < TabCount; ++i)
    {
        int w=HeaderWidth(i);
        if (i == index)
            return Rectangle(x, 0, w, HeaderHeight());
        x += w;
    }
    return Rectangle::Empty;
}
Image^ OdysseyTabControl::TabIcon(int index)
{
    return AnimationEditorIcons?OdysseyIconRegistry::GetEditorTab(TabPages[index]->Text,OdysseyThemeManager::Scale(this,20)):nullptr;
}
Rectangle OdysseyTabControl::OverflowBounds()
{
    if(TabCount==0||(HideSingleTab&&TabCount<=1)||(firstTab_==0&&TabBounds(TabCount-1).Right<=ClientSize.Width))return Rectangle::Empty;
    int width=Math::Min(ClientSize.Width,OdysseyThemeManager::Scale(this,22));
    return Rectangle(ClientSize.Width-width,0,width,HeaderHeight());
}
Rectangle OdysseyTabControl::GetHeaderHitBounds(int index)
{
    if(index<firstTab_||index<0||index>=TabCount||(HideSingleTab&&TabCount<=1))return Rectangle::Empty;
    auto overflow=OverflowBounds();int right=overflow.IsEmpty?ClientSize.Width:overflow.Left;
    return Rectangle::Intersect(TabBounds(index),Rectangle(0,0,Math::Max(0,right),HeaderHeight()));
}
int OdysseyTabControl::HeaderAt(Point location)
{
    if(OverflowBounds().Contains(location))return -2;
    for(int i=firstTab_;i<TabCount;++i)if(GetHeaderHitBounds(i).Contains(location))return i;
    return -1;
}
void OdysseyTabControl::HideNativeOverflow()
{
    if(!IsHandleCreated)return;
    // The derived header has one overflow target; the native child uses another layout.
    auto child=FindTabChild(Handle,IntPtr::Zero,"msctls_updown32",nullptr);
    if(child!=IntPtr::Zero)ShowTabChild(child,0);
}
void OdysseyTabControl::WndProc(Message% message)
{
    int id=message.Msg;
    if(id==0x84&&!(HideSingleTab&&TabCount<=1))
    {
        Point screen((short)(message.LParam.ToInt64()&0xffff),(short)((message.LParam.ToInt64()>>16)&0xffff));
        Point client=PointToClient(screen);
        // Native labels are narrower than our icon-bearing headers. Their unused
        // area reports HTTRANSPARENT, preventing Windows from delivering hover or clicks.
        if(Rectangle(0,0,ClientSize.Width,HeaderHeight()).Contains(client))
        {message.Result=IntPtr(1);return;}
    }
    if(id==0x201||id==0x203||id==0x202)
    {
        Point point((short)(message.LParam.ToInt64()&0xffff),(short)((message.LParam.ToInt64()>>16)&0xffff));
        bool header=!(HideSingleTab&&TabCount<=1)&&Rectangle(0,0,ClientSize.Width,HeaderHeight()).Contains(point);
        if(header||headerPressed_)
        {
            if(id==0x202)
            {
                bool click=headerPressed_&&header&&Enabled;int clicks=headerClicks_;headerPressed_=false;Capture=false;
                auto e=gcnew MouseEventArgs(System::Windows::Forms::MouseButtons::Left,Math::Max(1,clicks),point.X,point.Y,0);
                if(click){if(clicks==2){OnDoubleClick(EventArgs::Empty);OnMouseDoubleClick(e);}else{OnClick(EventArgs::Empty);OnMouseClick(e);}}
                OnMouseUp(e);
            }
            else if(Enabled)
            {
                Focus();headerClicks_=id==0x203?2:1;headerPressed_=true;Capture=true;
                OnMouseDown(gcnew MouseEventArgs(System::Windows::Forms::MouseButtons::Left,headerClicks_,point.X,point.Y,0));
            }
            message.Result=IntPtr::Zero;return;
        }
    }
    // Native keyboard navigation, validation, accessibility and page switching remain intact.
    TabControl::WndProc(message);
    if(id==0x5||id==0x47||id==0x210||(id>=0x1300&&id<=0x1340))HideNativeOverflow();
}
void OdysseyTabControl::OnLayout(LayoutEventArgs ^ e)
{
    TabControl::OnLayout(e);
    int total=0;for(int i=0;i<TabCount;++i)total+=HeaderWidth(i);
    if(total<=ClientSize.Width)firstTab_=0;
    for each (TabPage ^ page in TabPages)
        page->Bounds = DisplayRectangle;
    HideNativeOverflow();
    Invalidate();
}
void OdysseyTabControl::OnSelectedIndexChanged(EventArgs ^ e)
{
    if (SelectedIndex < firstTab_)
        firstTab_ = Math::Max(0, SelectedIndex);
    auto overflow=OverflowBounds();int right=overflow.IsEmpty?ClientSize.Width:overflow.Left;
    while (firstTab_ < SelectedIndex && TabBounds(SelectedIndex).Right > right)
        ++firstTab_;
    TabControl::OnSelectedIndexChanged(e);
    PerformLayout();
    Invalidate();
}
void OdysseyTabControl::OnPaint(PaintEventArgs ^ e)
{
    auto p = OdysseyThemeManager::Palette;
    auto g = e->Graphics;
    if (HideSingleTab && TabCount <= 1)
    {
        g->FillRectangle(OdysseyDrawing::Brush(p->Panel),e->ClipRectangle);
        return;
    }
    g->FillRectangle(OdysseyDrawing::Brush(p->Panel),e->ClipRectangle);
    auto body = DisplayRectangle;
    if(!HideSingleTab)OdysseyNavigationArtwork::Surface(g,Rectangle(0,body.Y-2,Width,Math::Max(0,Height-body.Y+2)),"TabControl",!Enabled?"Disabled":ContainsFocus||SelectedIndex>=0?"Selected":hotTab_>=0?"Hovered":"Enabled");
    for (int i = firstTab_; i < TabCount; ++i)
    {
        auto r = TabBounds(i);
        auto hit=GetHeaderHitBounds(i);
        if (hit.IsEmpty)
            break;
        auto clipped=g->Save();g->SetClip(hit,Drawing2D::CombineMode::Intersect);
        bool active = i == SelectedIndex;
        String^ state=!Enabled?"Disabled":active?"Selected":i==hotTab_?"Hovered":"Enabled";
        OdysseyNavigationArtwork::Surface(g,r,"TabHeader",state);
        if(active&&Focused&&ShowFocusCues)ControlPaint::DrawFocusRectangle(g,Rectangle::Inflate(r,-4,-4),p->BrandWhite,p->Navy);
        auto textBounds=r;
        auto icon=TabIcon(i);
        if(icon!=nullptr)
        {
            int x=r.X+OdysseyThemeManager::Scale(this,TabPreferences()->TabPaddingX),y=r.Y+(r.Height-icon->Height)/2;
            auto surface=active?p->Navy:p->Panel;
            if(Enabled)g->DrawImage(icon,x,y,icon->Width,icon->Height);
            else ControlPaint::DrawImageDisabled(g,icon,x,y,surface);
            int inset=OdysseyThemeManager::Scale(this,TabPreferences()->TabPaddingX+26);
            textBounds.X+=inset;textBounds.Width-=inset+OdysseyThemeManager::Scale(this,TabPreferences()->TabPaddingX);
        }
        TextRenderer::DrawText(g, TabPages[i]->Text, Font, textBounds, OdysseyNavigationArtwork::Foreground(state),
                               TextFormatFlags::HorizontalCenter | TextFormatFlags::VerticalCenter |
                                   TextFormatFlags::EndEllipsis | TextFormatFlags::PreserveGraphicsClipping);
        g->Restore(clipped);
    }
    auto overflow=OverflowBounds();
    if (!overflow.IsEmpty)
    {
        auto r = overflow;
        g->FillRectangle(OdysseyDrawing::Brush(p->Header), r);
        TextRenderer::DrawText(g, "›", Font, r, p->Text,
                               TextFormatFlags::HorizontalCenter | TextFormatFlags::VerticalCenter);
    }
}
void OdysseyTabControl::OnDrawItem(DrawItemEventArgs ^)
{
}
void OdysseyTabControl::OnMouseDown(MouseEventArgs ^ e)
{
    if(Enabled&&e->Button==System::Windows::Forms::MouseButtons::Left)
    {
        int hit=HeaderAt(e->Location);
        if(hit==-2&&TabCount>0)SelectedIndex=(SelectedIndex+1)%TabCount;
        else if(hit>=0)SelectedIndex=hit;
        if(hit!=-1)Focus();
    }
    TabControl::OnMouseDown(e);
}
void OdysseyTabControl::OnMouseMove(MouseEventArgs^ e)
{
    int next=HeaderAt(e->Location);if(next<0)next=-1;
    if(next!=hotTab_){hotTab_=next;Invalidate();}
    TabControl::OnMouseMove(e);
}
void OdysseyTabControl::OnMouseLeave(EventArgs^ e)
{ hotTab_=-1;Invalidate();TabControl::OnMouseLeave(e); }
void OdysseyTabControl::OnMouseCaptureChanged(EventArgs^ e)
{ if(!Capture)headerPressed_=false;TabControl::OnMouseCaptureChanged(e); }
void OdysseyTabControl::OnMouseWheel(MouseEventArgs ^ e)
{
    // Editor contents own wheel scrolling and zooming. Never change documents here.
    auto wheel=dynamic_cast<HandledMouseEventArgs^>(e);
    if(wheel!=nullptr)wheel->Handled=true;
}
OdysseyDataGrid::OdysseyDataGrid()
{
    sorted_=-1;
    sortWorker_ = gcnew BackgroundWorker();
    sortWorker_->DoWork += gcnew DoWorkEventHandler(this, &OdysseyDataGrid::SortRows);
    sortWorker_->RunWorkerCompleted += gcnew RunWorkerCompletedEventHandler(this, &OdysseyDataGrid::SortedRows);
    DoubleBuffered = true;
    AutoGenerateColumns = false;
    AllowUserToAddRows = false;
    AllowUserToDeleteRows = false;
    RowHeadersVisible = false;
    MultiSelect = true;
    SelectionMode = DataGridViewSelectionMode::FullRowSelect;
    Dock = DockStyle::Fill;
    BorderStyle = System::Windows::Forms::BorderStyle::None;
    EnableHeadersVisualStyles = false;
    RowTemplate->Height = 24;
    ColumnHeadersHeight = 28;
    ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode::DisableResizing;
    BackgroundColor = OdysseyThemeManager::Palette->Panel;
    GridColor = OdysseyThemeManager::Palette->Grid;
    DefaultCellStyle->BackColor = BackgroundColor;
    DefaultCellStyle->ForeColor = OdysseyThemeManager::Palette->Text;
    DefaultCellStyle->SelectionBackColor = OdysseyThemeManager::Palette->Selected;
    DefaultCellStyle->SelectionForeColor = OdysseyThemeManager::Palette->Text;
    AlternatingRowsDefaultCellStyle->BackColor = OdysseyThemeManager::Palette->Background;
    ColumnHeadersDefaultCellStyle->BackColor = OdysseyThemeManager::Palette->Header;
    ColumnHeadersDefaultCellStyle->ForeColor = OdysseyThemeManager::Palette->Text;
    Font = OdysseyThemeManager::Font;
    ClipboardCopyMode = DataGridViewClipboardCopyMode::EnableAlwaysIncludeHeaderText;
    auto menu = gcnew OdysseyLipSync::UI::OdysseyContextMenu();
    menu->Renderer = gcnew OdysseyFlatRenderer();
    menu->Items->Add("Copy selected rows", nullptr, gcnew EventHandler(this, &OdysseyDataGrid::CopyRows));
    ContextMenuStrip = menu;
    ColumnHeaderMouseClick += gcnew DataGridViewCellMouseEventHandler(this, &OdysseyDataGrid::SortColumn);
}
OdysseyDataGrid::~OdysseyDataGrid()
{
    closing_ = true;
    if (!sortWorker_->IsBusy)
        delete sortWorker_;
}
void OdysseyDataGrid::BindVirtual(System::Collections::IList ^ rows)
{
    ++rowsVersion_;
    DataSource = nullptr;
    virtualRows_ = rows;
    VirtualMode = true;
    ReadOnly = true;
    RowCount = rows == nullptr ? 0 : rows->Count;
    for each (DataGridViewColumn ^ column in Columns)
        column->SortMode = DataGridViewColumnSortMode::Programmatic;
    Invalidate();
}
Object ^ OdysseyDataGrid::RowItem(int index)
{
    return virtualRows_ != nullptr && index >= 0 && index < virtualRows_->Count ? virtualRows_[index]
           : index >= 0 && index < Rows->Count                                  ? Rows[index]->DataBoundItem
                                                                                : nullptr;
}
void OdysseyDataGrid::OnCellValueNeeded(DataGridViewCellValueEventArgs ^ e)
{
    DataGridView::OnCellValueNeeded(e);
    auto row = RowItem(e->RowIndex);
    if (row != nullptr)
    {
        auto property = TypeDescriptor::GetProperties(row)[Columns[e->ColumnIndex]->DataPropertyName];
        if (property != nullptr)
            e->Value = property->GetValue(row);
    }
}
void OdysseyDataGrid::CopyRows(Object ^, EventArgs ^)
{
    auto data = GetClipboardContent();
    if (data != nullptr)
        Clipboard::SetDataObject(data);
}
void OdysseyDataGrid::OnCellPainting(DataGridViewCellPaintingEventArgs^ e)
{
    OdysseyGridView::OnCellPainting(e);
    if(e->Handled||e->RowIndex<0||e->ColumnIndex<0)return;
    auto cell=dynamic_cast<DataGridViewCheckBoxCell^>(Rows[e->RowIndex]->Cells[e->ColumnIndex]);
    if(cell==nullptr||cell->ThreeState)return;
    Object^ formatted=cell->IsInEditMode?cell->EditingCellFormattedValue:e->FormattedValue;
    auto value=dynamic_cast<IConvertible^>(formatted);
    if(value==nullptr||value->GetTypeCode()!=TypeCode::Boolean)return;
    e->Paint(e->ClipBounds,e->PaintParts&~DataGridViewPaintParts::ContentForeground);
    int size=Math::Min(OdysseyThemeManager::Scale(this,16),Math::Min(e->CellBounds.Width,e->CellBounds.Height)-4);
    if(size>0)DrawSelectionGlyph(e->Graphics,"Checkbox",Enabled&&!cell->ReadOnly,Convert::ToBoolean(formatted),
        Rectangle(e->CellBounds.X+(e->CellBounds.Width-size)/2,e->CellBounds.Y+(e->CellBounds.Height-size)/2,size,size));
    e->Handled=true;
}
void OdysseyDataGrid::OnCellFormatting(DataGridViewCellFormattingEventArgs ^ e)
{
    DataGridView::OnCellFormatting(e);
    if (e->ColumnIndex >= 0 && Columns[e->ColumnIndex]->DataPropertyName == "NeedsReview")
    {
        String ^ value = Convert::ToString(e->Value);
        bool warning = value == "True" || value == "Review" || value == "Unmatched";
        e->Value = value == "True" ? "Review" : value == "False" ? "✓" : value;
        e->CellStyle->ForeColor =
            warning ? OdysseyThemeManager::Palette->Warning : OdysseyThemeManager::Palette->Success;
        e->FormattingApplied = true;
    }
}
void OdysseyDataGrid::OnDataBindingComplete(DataGridViewBindingCompleteEventArgs ^ e)
{
    DataGridView::OnDataBindingComplete(e);
    for each (DataGridViewColumn ^ c in Columns)
        c->SortMode = DataGridViewColumnSortMode::Programmatic;
}
ref class RowComparer sealed : System::Collections::IComparer
{
  public:
    int Column;
    bool Descending;
    virtual int Compare(Object ^ a, Object ^ b)
    {
        Object ^ x = safe_cast<DataGridViewRow ^>(a)->Cells[Column]->Value;
        Object ^ y = safe_cast<DataGridViewRow ^>(b)->Cells[Column]->Value;
        int n = System::Collections::Comparer::DefaultInvariant->Compare(x, y);
        return Descending ? -n : n;
    }
};
ref class BoundRowComparer sealed : IComparer<Object ^>
{
  public:
    PropertyDescriptor ^ Property;
    bool Descending;
    virtual int Compare(Object ^ a, Object ^ b)
    {
        int n = System::Collections::Comparer::DefaultInvariant->Compare(Property->GetValue(a), Property->GetValue(b));
        return Descending ? -n : n;
    }
};
void OdysseyDataGrid::SortColumn(Object ^, DataGridViewCellMouseEventArgs ^ e)
{
    if (e->ColumnIndex < 0 || Columns[e->ColumnIndex]->SortMode == DataGridViewColumnSortMode::NotSortable || IsCurrentCellInEditMode || sortWorker_->IsBusy)
        return;
    descending_ = sorted_ == e->ColumnIndex ? !descending_ : false;
    sorted_ = e->ColumnIndex;
    auto binding = virtualRows_ != nullptr ? virtualRows_ : dynamic_cast<System::Collections::IList ^>(DataSource);
    if (binding != nullptr)
    {
        auto list = gcnew List<Object ^>();
        for each (Object ^ item in binding)
            list->Add(item);
        if (list->Count == 0)
            return;
        auto compare = gcnew BoundRowComparer();
        compare->Property = TypeDescriptor::GetProperties(list[0])[Columns[e->ColumnIndex]->DataPropertyName];
        if (compare->Property == nullptr)
            return;
        compare->Descending = descending_;
        if (virtualRows_ != nullptr)
        {
            OdysseyUiDispatcher::StartWorker(sortWorker_,gcnew array<Object ^>{rowsVersion_, list, compare});
            return;
        }
        list->Sort(compare);
        auto old = dynamic_cast<BindingSource ^>(DataSource);
        auto source = gcnew BindingSource();
        source->DataSource = list;
        DataSource = source;
        if (old != nullptr)
            delete old;
    }
    else
    {
        auto comparer = gcnew RowComparer();
        comparer->Column = e->ColumnIndex;
        comparer->Descending = descending_;
        Sort(comparer);
    }
    for each (DataGridViewColumn ^ c in Columns)
        c->HeaderCell->SortGlyphDirection = System::Windows::Forms::SortOrder::None;
    Columns[e->ColumnIndex]->HeaderCell->SortGlyphDirection =
        descending_ ? System::Windows::Forms::SortOrder::Descending : System::Windows::Forms::SortOrder::Ascending;
}
void OdysseyDataGrid::SortRows(Object ^, DoWorkEventArgs ^ e)
{
    auto args = safe_cast<array<Object ^> ^>(e->Argument);
    safe_cast<List<Object ^> ^>(args[1])->Sort(safe_cast<BoundRowComparer ^>(args[2]));
    e->Result = args;
}
void OdysseyDataGrid::SortedRows(Object ^, RunWorkerCompletedEventArgs ^ e)
{
    if (closing_)
    {
        delete sortWorker_;
        return;
    }
    if (e->Error != nullptr)
        return;
    auto args = safe_cast<array<Object ^> ^>(e->Result);
    if (safe_cast<int>(args[0]) != rowsVersion_)
        return;
    virtualRows_ = safe_cast<List<Object ^> ^>(args[1]);
    ClearSelection();
    Invalidate();
    for each (DataGridViewColumn ^ c in Columns)
        c->HeaderCell->SortGlyphDirection = System::Windows::Forms::SortOrder::None;
    Columns[sorted_]->HeaderCell->SortGlyphDirection =
        descending_ ? System::Windows::Forms::SortOrder::Descending : System::Windows::Forms::SortOrder::Ascending;
}
void OdysseyTreeView::WndProc(Message% m)
{
    int message=m.Msg;
    if(message==0x85&&OdysseyScrollHost::Find(this)!=nullptr){OdysseyScrollHost::Notify(this);m.Result=IntPtr::Zero;return;}
    if(updatingNodes_&&(message==0x204E||message==0x4E)&&m.LParam!=IntPtr::Zero&&
        System::Runtime::InteropServices::Marshal::ReadInt32(m.LParam,IntPtr::Size*2)==-12)
    {
        // StateImageList rebuilds native nodes synchronously. Framework custom
        // draw must not inspect partially realized nodes during that transaction.
        m.Result=IntPtr(4);return; // NM_CUSTOMDRAW / CDRF_SKIPDEFAULT.
    }
    if(message==0x201&&Enabled&&FullRowSelect)
    {
        Point point((short)(m.LParam.ToInt64()&0xffff),(short)((m.LParam.ToInt64()>>16)&0xffff));
        auto hit=HitTest(point);
        auto blank=TreeViewHitTestLocations::RightOfLabel|TreeViewHitTestLocations::Indent;
        if(hit->Node!=nullptr&&(int)(hit->Location&blank)!=0)
        {
            // Native full-row selection is ignored when connector lines are enabled.
            // Select the visible row while leaving native expander/state-image input alone.
            rowMouseSelection_=true;
            try{SelectedNode=hit->Node;}
            finally{rowMouseSelection_=false;}
        }
    }
    if(message==0x85&&!paintingFrame_&&IsHandleCreated)
    {
        paintingFrame_=true;OdysseyNonClientSurface^ surface=nullptr;
        try
        {
            surface=gcnew OdysseyNonClientSurface(this);
            Message native=Message::Create(Handle,0x317,surface->Hdc,IntPtr(2));
            TreeView::WndProc(native);
            OdysseyScrollbarArtwork::PaintEmbedded(this,surface->Hdc,false);
            OdysseyStandardArtwork::Frame(this,surface->Graphics,surface->Bounds,"TreeView",BorderStyle==System::Windows::Forms::BorderStyle::None?0:BorderStyle==System::Windows::Forms::BorderStyle::FixedSingle?1:2);
            surface->Commit();m.Result=IntPtr::Zero;
        }
        finally{delete surface;paintingFrame_=false;}
        return;
    }
    TreeView::WndProc(m);
    if(message==0x114||message==0x115||message==0x20A||message==0x20E||message==0x5||message==0xA||(message>=0x1100&&message<=0x1160))OdysseyScrollHost::Notify(this);
    if(message==0x317&&m.WParam!=IntPtr::Zero&&!paintingFrame_&&(m.LParam.ToInt64()&2)!=0)
    {
        OdysseyScrollbarArtwork::PaintEmbedded(this,m.WParam,false);
        auto graphics=Graphics::FromHdc(m.WParam);
        try{OdysseyStandardArtwork::Frame(this,graphics,Rectangle(Point::Empty,Size),"TreeView",BorderStyle==System::Windows::Forms::BorderStyle::None?0:BorderStyle==System::Windows::Forms::BorderStyle::FixedSingle?1:2);}
        finally{delete graphics;}
    }
    if(message==0x114||message==0x115||message==0x20A||message==0x20E||message==0x5||message==0xA)
        OdysseyStandardArtwork::InvalidateFrame(this);
}
void OdysseyTreeView::OnBeforeSelect(TreeViewCancelEventArgs^ e)
{
    if(!rowMouseSelection_){TreeView::OnBeforeSelect(e);return;}
    auto mouse=gcnew TreeViewCancelEventArgs(e->Node,e->Cancel,TreeViewAction::ByMouse);
    TreeView::OnBeforeSelect(mouse);e->Cancel=mouse->Cancel;
}
void OdysseyTreeView::OnAfterSelect(TreeViewEventArgs^ e)
{
    TreeView::OnAfterSelect(rowMouseSelection_?gcnew TreeViewEventArgs(e->Node,TreeViewAction::ByMouse):e);
}
OdysseyTreeView::OdysseyTreeView()
{
    SetStyle(ControlStyles::OptimizedDoubleBuffer|ControlStyles::AllPaintingInWmPaint,true);
    Dock = DockStyle::Fill;
    BorderStyle = System::Windows::Forms::BorderStyle::Fixed3D;
    BackColor = OdysseyThemeManager::Palette->Panel;
    ForeColor = OdysseyThemeManager::Palette->Text;
    FullRowSelect = true;
    HideSelection = false;
    ItemHeight = 24;
    DrawMode = TreeViewDrawMode::OwnerDrawAll;
    Font = OdysseyThemeManager::Font;
}
OdysseyTreeView::~OdysseyTreeView(){updatingNodes_=true;refreshingCheckImages_=true;StateImageList=nullptr;delete checkImages_;checkImages_=nullptr;}
void OdysseyTreeView::RefreshCheckImages()
{
    if(!CheckBoxes||!IsHandleCreated||refreshingCheckImages_||IsDisposed||Disposing)return;
    bool updating=updatingNodes_;updatingNodes_=true;refreshingCheckImages_=true;
    auto next=gcnew System::Windows::Forms::ImageList();auto bitmaps=gcnew array<Bitmap^>(2);
    try
    {
        next->ColorDepth=System::Windows::Forms::ColorDepth::Depth32Bit;
        int size=OdysseyThemeManager::Scale(this,16);next->ImageSize=Drawing::Size(size,size);
        for(int i=0;i<2;++i)
        {
            bitmaps[i]=gcnew Bitmap(size,size);auto graphics=Graphics::FromImage(bitmaps[i]);
            try{DrawSelectionGlyph(graphics,"Checkbox",Enabled,i==1,Rectangle(0,0,size,size));}
            finally{delete graphics;}
            next->Images->Add(bitmaps[i]);
        }
        IntPtr handle=next->Handle;
        // Installing a state list may synchronously recreate the native tree.
        // Keep this complete replacement local until that transaction finishes;
        // nested handle callbacks must not replace or dispose either owner.
        auto previous=checkImages_;StateImageList=next;checkImages_=next;next=nullptr;delete previous;
    }
    finally
    {
        for each(auto bitmap in bitmaps)delete bitmap;
        delete next;updatingNodes_=updating;refreshingCheckImages_=false;
    }
    if(!updatingNodes_)Invalidate();
}
void OdysseyTreeView::OnHandleCreated(EventArgs^ e)
{
    bool updating=updatingNodes_;updatingNodes_=true;
    try
    {
        TreeView::OnHandleCreated(e);
        TreeMessage(Handle,0x112C,IntPtr(4),IntPtr(4)); // TVM_SETEXTENDEDSTYLE / TVS_EX_DOUBLEBUFFER.
        RefreshCheckImages();
        if(recreatingSelection_!=nullptr&&recreatingSelection_->TreeView==this)SelectedNode=recreatingSelection_;
        recreatingSelection_=nullptr;
    }
    finally{updatingNodes_=updating;}
    Invalidate();
}
void OdysseyTreeView::OnHandleDestroyed(EventArgs^ e)
{
    if(RecreatingHandle)recreatingSelection_=SelectedNode;
    TreeView::OnHandleDestroyed(e);
}
void OdysseyTreeView::OnEnabledChanged(EventArgs^ e)
{
    // Native enable changes and state-image replacement otherwise repaint every node twice.
    TreeView::OnEnabledChanged(e);RefreshCheckImages();Invalidate();
}
static void NavigationIcon(Graphics^ g,Image^ image,Rectangle bounds,Color color)
{
    auto matrix=gcnew Imaging::ColorMatrix();matrix->Matrix00=0;matrix->Matrix11=0;matrix->Matrix22=0;
    matrix->Matrix40=color.R/255.0f;matrix->Matrix41=color.G/255.0f;matrix->Matrix42=color.B/255.0f;matrix->Matrix33=color.A/255.0f;
    auto attributes=gcnew Imaging::ImageAttributes();
    try{attributes->SetColorMatrix(matrix);g->DrawImage(image,bounds,0,0,image->Width,image->Height,GraphicsUnit::Pixel,attributes);}
    finally{delete attributes;}
}
static String^ NavigationTreeRow(TreeView^ tree,DrawTreeNodeEventArgs^ e)
{
    bool selected=e->Node==tree->SelectedNode;
    bool hot=tree->GetNodeAt(tree->PointToClient(Control::MousePosition))==e->Node;
    String^ state=!tree->Enabled?"Disabled":selected?"Selected":hot?"Hovered":"Enabled";
    auto row=Rectangle(0,e->Node->Bounds.Y,tree->ClientSize.Width,tree->ItemHeight);
    OdysseyNavigationArtwork::Surface(e->Graphics,row,"TreeNode",state);
    int textX=e->Node->Bounds.X,checkWidth=tree->CheckBoxes&&tree->StateImageList!=nullptr?tree->StateImageList->ImageSize.Width:0;
    int x=textX-checkWidth-tree->Indent/2,y=row.Y+row.Height/2;
    if(tree->ShowLines)
    {
        auto pen=gcnew Drawing::Pen(selected?OdysseyThemeManager::Palette->BrandWhite:OdysseyThemeManager::Palette->Focus);pen->DashStyle=Drawing2D::DashStyle::Dot;
        try
        {
            if(e->Node->Parent!=nullptr||tree->ShowRootLines){e->Graphics->DrawLine(pen,x,row.Top,x,y);if(e->Node->NextNode!=nullptr)e->Graphics->DrawLine(pen,x,y,x,row.Bottom);e->Graphics->DrawLine(pen,x,y,textX-checkWidth,y);}
            for(auto ancestor=e->Node->Parent;ancestor!=nullptr;ancestor=ancestor->Parent){x-=tree->Indent;if(ancestor->NextNode!=nullptr)e->Graphics->DrawLine(pen,x,row.Top,x,row.Bottom);}
        }
        finally{delete pen;}
    }
    if(tree->ShowPlusMinus&&e->Node->Nodes->Count>0)
    {
        int size=OdysseyThemeManager::Scale(tree,10);x=textX-checkWidth-tree->Indent/2;
        OdysseyNavigationArtwork::Symbol(e->Graphics,Rectangle(x-size/2,y-size/2,size,size),"TreeExpander",e->Node->IsExpanded,state);
    }
    // The framework can expose an empty or partially rebuilt state image list
    // while native nodes are being realized. Its dimensions still define the
    // checkbox hit area; draw our owned state without indexing that transient list.
    if(checkWidth>0)DrawSelectionGlyph(e->Graphics,"Checkbox",tree->Enabled,e->Node->Checked,
        Rectangle(textX-checkWidth,y-checkWidth/2,checkWidth,checkWidth));
    return state;
}
void OdysseyTreeView::OnMouseMove(MouseEventArgs^ e)
{auto next=GetNodeAt(e->Location);if(next!=hotNode_){hotNode_=next;Invalidate();}TreeView::OnMouseMove(e);}
void OdysseyTreeView::OnMouseLeave(EventArgs^ e){hotNode_=nullptr;Invalidate();TreeView::OnMouseLeave(e);}
void OdysseyTreeView::OnGotFocus(EventArgs^ e){TreeView::OnGotFocus(e);Invalidate();}
void OdysseyTreeView::OnLostFocus(EventArgs^ e){TreeView::OnLostFocus(e);Invalidate();}
void OdysseyTreeView::OnDrawNode(DrawTreeNodeEventArgs ^ e)
{
    auto state=NavigationTreeRow(this,e);int x=e->Node->Bounds.X,y=e->Node->Bounds.Y;
    Color foreground=state=="Disabled"?OdysseyThemeManager::Palette->DisabledText:state=="Selected"?OdysseyThemeManager::Palette->BrandWhite:OdysseyThemeManager::Palette->Text;
    if(!CheckBoxes)
    {
        String^ label=e->Node->Text->ToLowerInvariant();
        String^ id=e->Node->Level==0||label->Contains("screenplays")?"open":label->Contains("audio")||e->Node->Parent!=nullptr&&e->Node->Parent->Text=="Audio recordings"?"audio":label->Contains("animation")?"animation":label->Contains("character")?"dna":label->Contains("export")?"export":"script";
        NavigationIcon(e->Graphics,OdysseyIconRegistry::Get(id,16),Rectangle(x+2,y+(ItemHeight-16)/2,16,16),state=="Selected"?foreground:Color::FromArgb(state=="Disabled"?107:255,OdysseyThemeManager::Palette->Focus));x+=22;
    }
    if(CheckBoxes&&e->Node->Tag!=nullptr){e->Graphics->FillRectangle(OdysseyDrawing::Brush(e->Node->ForeColor),x+2,y+5,12,12);x+=20;}
    TextRenderer::DrawText(e->Graphics,e->Node->Text,Font,Rectangle(x,y,Math::Max(0,ClientSize.Width-x),ItemHeight),foreground,TextFormatFlags::VerticalCenter|TextFormatFlags::EndEllipsis|TextFormatFlags::NoPrefix);
}
OdysseySidebarTreeView::OdysseySidebarTreeView()
{
    ShowLines=false;ShowRootLines=true;ShowPlusMinus=true;
    DrawMode=TreeViewDrawMode::OwnerDrawAll;
    ItemHeight=OdysseyThemeManager::Scale(this,24);Indent=OdysseyThemeManager::Scale(this,13);
    AccessibleName="Project Explorer";
    if(headingFont_==nullptr)headingFont_=gcnew Drawing::Font(Font,FontStyle::Bold);
}
OdysseySidebarTreeView::~OdysseySidebarTreeView(){delete headingFont_;headingFont_=nullptr;}
System::Windows::Forms::CreateParams^ OdysseySidebarTreeView::CreateParams::get()
{
    auto parameters=TreeView::CreateParams;
    parameters->Style|=0x8000; // TVS_NOHSCROLL: long asset names use ellipsis, like sidebar entries.
    return parameters;
}
void OdysseySidebarTreeView::OnFontChanged(EventArgs^ e)
{
    OdysseyTreeView::OnFontChanged(e);
    delete headingFont_;headingFont_=gcnew Drawing::Font(Font,FontStyle::Bold);
}
void OdysseySidebarTreeView::OnDrawNode(DrawTreeNodeEventArgs^ e)
{
    auto state=NavigationTreeRow(this,e);
    auto row=Rectangle(0,e->Node->Bounds.Y,ClientSize.Width,ItemHeight);
    int textX=e->Node->Bounds.X;
    Color foreground=state=="Disabled"?OdysseyThemeManager::Palette->DisabledText:state=="Selected"?OdysseyThemeManager::Palette->BrandWhite:OdysseyThemeManager::Palette->Text;
    int padding=OdysseyThemeManager::Scale(this,2);textX+=padding;
    String^ label=e->Node->Text->ToLowerInvariant();
    String^ icon=e->Node->Level==0||label->Contains("screenplays")?"open"
        :label->Contains("audio")||e->Node->Parent!=nullptr&&e->Node->Parent->Text=="Audio recordings"?"audio"
        :label->Contains("animation")?"animation":label->Contains("character")?"dna"
        :label->Contains("export")?"export":"script";
    int iconSize=OdysseyThemeManager::Scale(this,14);
    NavigationIcon(e->Graphics,OdysseyIconRegistry::Get(icon,iconSize),Rectangle(textX,row.Y+(row.Height-iconSize)/2,iconSize,iconSize),state=="Selected"?foreground:Color::FromArgb(state=="Disabled"?107:255,OdysseyThemeManager::Palette->Focus));
    textX+=iconSize+OdysseyThemeManager::Scale(this,4);
    TextRenderer::DrawText(e->Graphics,e->Node->Text,e->Node->Level<=1?headingFont_:Font,
        Rectangle(textX,row.Y,Math::Max(0,row.Width-textX-padding),row.Height),foreground,
        TextFormatFlags::VerticalCenter|TextFormatFlags::EndEllipsis|TextFormatFlags::NoPrefix);
}
ref class SectionProperty sealed : PropertyDescriptor
{
  public:
    SectionProperty(PropertyDescriptor ^ source, Object ^ target, String ^ category, bool readOnly)
        : PropertyDescriptor(category + "/" + source->Name, nullptr)
    {
        source_ = source;
        target_ = target;
        category_ = category;
        readOnly_ = readOnly;
    }
    virtual property Type ^
        ComponentType {
            Type ^ get() override
            {
                return target_->GetType();
            }
        } virtual property Type ^
        PropertyType {
            Type ^ get() override
            {
                return source_->PropertyType;
            }
        } virtual property bool IsReadOnly
    {
        bool get() override
        {
            return readOnly_ || source_->IsReadOnly;
        }
    }
    virtual property String ^
        Category {
            String ^ get() override
            {
                return category_;
            }
        } virtual property String ^
        DisplayName {
            String ^ get() override
            {
                return source_->DisplayName;
            }
        } virtual property String ^
        Description {
            String ^ get() override
            {
                return source_->Description;
            }
        } virtual bool
        CanResetValue(Object ^) override
    {
        return !IsReadOnly && source_->CanResetValue(target_);
    }
    virtual Object ^ GetValue(Object ^) override
    {
        return source_->GetValue(target_);
    }
    virtual void SetValue(Object ^, Object ^ value) override
    {
        if (!IsReadOnly)
            source_->SetValue(target_, value);
    }
    virtual void ResetValue(Object ^) override
    {
        if (!IsReadOnly)
            source_->ResetValue(target_);
    }
    virtual bool ShouldSerializeValue(Object ^) override
    {
        return false;
    }

  private:
    PropertyDescriptor ^ source_;
    Object ^ target_;
    String ^ category_;
    bool readOnly_;
};
OdysseyPropertySections::OdysseyPropertySections()
{
    properties_ = gcnew List<PropertyDescriptor ^>();
}
void OdysseyPropertySections::Add(String ^ category, Object ^ target, array<String ^> ^ names, bool readOnly)
{
    if (target == nullptr)
        return;
    auto properties = TypeDescriptor::GetProperties(target);
    for each (String ^ name in names)
    {
        auto property = properties[name];
        if (property != nullptr)
            properties_->Add(gcnew SectionProperty(property, target, category, readOnly));
    }
}
PropertyDescriptorCollection ^ OdysseyPropertySections::GetProperties()
{
    return gcnew PropertyDescriptorCollection(properties_->ToArray(), true);
}
PropertyDescriptorCollection ^ OdysseyPropertySections::GetProperties(array<Attribute ^> ^)
{
    return GetProperties();
}
OdysseyPropertyGrid::OdysseyPropertyGrid()
{
    Dock = DockStyle::Fill;
    PropertySort = System::Windows::Forms::PropertySort::Categorized;
    ToolbarVisible = false;
    ViewBackColor = OdysseyThemeManager::Palette->Panel;
    ViewForeColor = OdysseyThemeManager::Palette->Text;
    LineColor = OdysseyThemeManager::Palette->Grid;
    CategoryForeColor = OdysseyThemeManager::Palette->Text;
    HelpBackColor = OdysseyThemeManager::Palette->Background;
    HelpForeColor = OdysseyThemeManager::Palette->Muted;
    Font = OdysseyThemeManager::Font;
}
OdysseyPropertyInspector::OdysseyPropertyInspector()
{
    Dock = DockStyle::Fill;
    BackColor = OdysseyThemeManager::Palette->Panel;
    rows_ = gcnew OdysseyLipSync::UI::OdysseyFlowLayoutPanel();
    rows_->Dock = DockStyle::Fill;
    rows_->FlowDirection = FlowDirection::TopDown;
    rows_->WrapContents = false;
    rows_->AutoScroll = true;
    rows_->BackColor = BackColor;
    Controls->Add(OdysseyScrollHost::Wrap(rows_));
    expanded_ = gcnew Dictionary<String ^, bool>();
    editors_ = gcnew Dictionary<String ^, Control ^>();
    descriptors_ = gcnew Dictionary<String ^, PropertyDescriptor ^>();
    bodies_ = gcnew Dictionary<String ^, Panel ^>();
    rows_->SizeChanged += gcnew EventHandler(this, &OdysseyPropertyInspector::ResizeRows);
}
void OdysseyPropertyInspector::SelectedObject::set(Object ^ value)
{
    target_ = value;
    auto props = value == nullptr ? gcnew PropertyDescriptorCollection(nullptr) : TypeDescriptor::GetProperties(value,gcnew array<Attribute^>{BrowsableAttribute::Yes});
    auto signature = gcnew System::Text::StringBuilder();
    descriptors_->Clear();
    for each (PropertyDescriptor ^ prop in props)
    {
        signature->Append(prop->Category)->Append(prop->Name)->Append(prop->PropertyType->FullName)->Append(prop->IsReadOnly);
        descriptors_[prop->Name] = prop;
    }
    if (signature_ != signature->ToString())
    {
        updating_ = true;
        try
        {
            while (rows_->Controls->Count > 0)
            {
                auto old = rows_->Controls[0];
                rows_->Controls->Remove(old);
                delete old;
            }
            editors_->Clear();
            bodies_->Clear();
            auto metrics=OdysseyControlSettings::Current;
            int headingHeight=OdysseyThemeManager::Scale(this,metrics->ButtonHeight);
            for each (PropertyDescriptor ^ prop in props)
            {
                if (!bodies_->ContainsKey(prop->Category))
                {
                    auto section = gcnew OdysseyLipSync::UI::OdysseyPanel();
                    section->AutoSize = false;
                    section->Height = headingHeight;
                    section->Margin = System::Windows::Forms::Padding(0, 0, 0, OdysseyThemeManager::Scale(this,8));
                    auto body = gcnew OdysseyLipSync::UI::OdysseyPanel();
                    body->Location=Point(0,headingHeight);
                    body->Anchor=AnchorStyles::Top|AnchorStyles::Left|AnchorStyles::Right;
                    body->Height = 0;
                    if (!expanded_->ContainsKey(prop->Category))
                        expanded_[prop->Category] =
                            prop->Category == "Character / project" || prop->Category == "Facial articulation" || prop->Category==CategoryAttribute::Default->Category;
                    body->Visible = expanded_[prop->Category];
                    body->Tag = prop->Category;
                    bodies_[prop->Category] = body;
                    section->Controls->Add(body);
                    auto header = gcnew OdysseyButton();
                    header->Dock = DockStyle::Top;
                    header->Height = headingHeight;
                    header->Tag = prop->Category;
                    header->Text = (expanded_[prop->Category] ? "▾  " : "▸  ") + prop->Category;
                    header->TextAlign = ContentAlignment::MiddleLeft;
                    header->BackColor = OdysseyThemeManager::Palette->Header;
                    header->Click += gcnew EventHandler(this, &OdysseyPropertyInspector::ToggleCategory);
                    section->Controls->Add(header);
                    rows_->Controls->Add(section);
                }
                auto body = bodies_[prop->Category];
                int y = body->Height;
                auto label = gcnew Label();
                label->Text = prop->DisplayName == "FramesPerSecond"           ? "Frame rate (FPS)"
                              : prop->DisplayName == "GenerationInterpolation" ? "Interpolation"
                              : prop->Name->EndsWith("AnticipationSeconds")    ? "Speech lead (seconds)"
                                                                               : prop->DisplayName;
                label->Location = Point(OdysseyThemeManager::Scale(this,6), y + OdysseyThemeManager::Scale(this,5));
                label->Tag=prop->Name;
                label->AutoEllipsis = true;
                label->Height = Math::Max(label->Font->Height,OdysseyThemeManager::Scale(this,20));
                label->Anchor = AnchorStyles::Top | AnchorStyles::Left | AnchorStyles::Right;
                body->Controls->Add(label);
                Control ^ editor;
                auto type = prop->PropertyType;
                if (type == Boolean::typeid)
                {
                    auto c = gcnew OdysseyLipSync::UI::OdysseyCheckBox();
                    c->CheckedChanged += gcnew EventHandler(this, &OdysseyPropertyInspector::Commit);
                    editor = c;
                }
                else if (type->IsEnum)
                {
                    auto c = gcnew OdysseyLipSync::UI::OdysseyComboBox();
                    c->DropDownStyle = ComboBoxStyle::DropDownList;
                    c->Items->AddRange(Enum::GetNames(type));
                    c->SelectedIndexChanged += gcnew EventHandler(this, &OdysseyPropertyInspector::Commit);
                    editor = c;
                }
                else if (type == Int32::typeid || type == Double::typeid || type == Single::typeid ||
                         type == Decimal::typeid)
                {
                    auto c = gcnew OdysseyLipSync::UI::OdysseyNumericUpDown();
                    c->Minimum = Decimal(-1000000);
                    c->Maximum = Decimal(1000000);
                    c->DecimalPlaces = type == Int32::typeid ? 0 : 3;
                    c->Increment = type == Int32::typeid ? Decimal(1) : Decimal(.01);
                    c->ValueChanged += gcnew EventHandler(this, &OdysseyPropertyInspector::Commit);
                    editor = c;
                }
                else if (type == String::typeid)
                {
                    auto c = gcnew OdysseyLipSync::UI::OdysseyTextBox();
                    c->LostFocus += gcnew EventHandler(this, &OdysseyPropertyInspector::Commit);
                    editor = c;
                }
                else
                {
                    auto c = gcnew OdysseyButton();
                    c->Click += gcnew EventHandler(this, &OdysseyPropertyInspector::EditComplex);
                    editor = c;
                }
                editor->Tag = prop->Name;
                editor->Location = Point(label->Left,label->Bottom);
                editor->Height = OdysseyThemeManager::Scale(this,dynamic_cast<Button^>(editor)!=nullptr?metrics->ButtonHeight:metrics->FieldHeight);
                editor->Anchor = AnchorStyles::Top | AnchorStyles::Left | AnchorStyles::Right;
                editor->Enabled = !prop->IsReadOnly || dynamic_cast<OdysseyButton ^>(editor) != nullptr;
                body->Controls->Add(editor);
                editors_[prop->Name] = editor;
                body->Height = editor->Bottom + OdysseyThemeManager::Scale(this,7);
                body->Parent->Height = headingHeight + (expanded_[prop->Category] ? body->Height : 0);
            }
            signature_ = signature->ToString();
            ResizeRows(nullptr, EventArgs::Empty);
        }
        finally
        {
            rows_->PerformLayout();
            updating_ = false;
        }
    }
    RefreshValues();
}
void OdysseyPropertyInspector::ResizeRows(Object ^, EventArgs ^)
{
    ReflowMetrics();
}
void OdysseyPropertyInspector::ReflowMetrics()
{
    if(reflowing_||rows_==nullptr||editors_==nullptr||bodies_==nullptr)return;
    reflowing_=true;
    try{
        auto metrics=OdysseyControlSettings::Current;auto host=OdysseyScrollHost::Find(rows_);
        int available=rows_->ClientSize.Width;if(host!=nullptr&&host->ViewportBounds.Width>0)available=Math::Min(available,host->ViewportBounds.Width);
        int width=Math::Max(80,available-OdysseyThemeManager::Scale(this,2));
        int headingHeight=OdysseyThemeManager::Scale(this,metrics->ButtonHeight),inset=OdysseyThemeManager::Scale(this,6),labelInset=OdysseyThemeManager::Scale(this,5),bottomGap=OdysseyThemeManager::Scale(this,7);
        // A taller row can introduce a scrollbar while this method owns the
        // layout guard. Resolve the resulting viewport change here because the
        // synchronous SizeChanged callback deliberately cannot reenter us.
        for(int pass=0;pass<3;++pass){
            for each(Control^ section in rows_->Controls){
                section->Width=width;section->Margin=System::Windows::Forms::Padding(0,0,0,OdysseyThemeManager::Scale(this,8));
                for each(Control^ child in section->Controls)if(dynamic_cast<Button^>(child)!=nullptr)child->Height=headingHeight;
                for each(Control^ child in section->Controls){
                    auto body=dynamic_cast<Panel^>(child);if(body==nullptr)continue;
                    body->Location=Point(0,headingHeight);body->Width=width;int y=0;
                    for each(Control^ item in body->Controls){
                        auto label=dynamic_cast<Label^>(item);if(label==nullptr)continue;
                        String^ name=dynamic_cast<String^>(label->Tag);Control^ editor;
                        if(name==nullptr||!editors_->TryGetValue(name,editor))continue;
                        int innerWidth=Math::Max(40,width-inset*2);label->Bounds=Drawing::Rectangle(inset,y+labelInset,innerWidth,Math::Max(label->Font->Height,OdysseyThemeManager::Scale(this,20)));
                        editor->Bounds=Drawing::Rectangle(inset,label->Bottom,innerWidth,OdysseyThemeManager::Scale(this,dynamic_cast<Button^>(editor)!=nullptr?metrics->ButtonHeight:metrics->FieldHeight));
                        y=editor->Bottom+bottomGap;
                    }
                    body->Height=y;String^ category=safe_cast<String^>(body->Tag);section->Height=headingHeight+(expanded_[category]?y:0);
                }
            }
            rows_->PerformLayout();if(host!=nullptr)host->SyncFromContent();
            available=rows_->ClientSize.Width;if(host!=nullptr&&host->ViewportBounds.Width>0)available=Math::Min(available,host->ViewportBounds.Width);
            int nextWidth=Math::Max(80,available-OdysseyThemeManager::Scale(this,2));if(nextWidth==width)break;width=nextWidth;
        }
    }finally{reflowing_=false;}
}
void OdysseyPropertyInspector::RefreshValues()
{
    updating_ = true;
    try
    {
        for each (auto pair in editors_)
        {
            auto prop = descriptors_[pair.Key];
            auto value = prop->GetValue(target_);
            auto editor = pair.Value;
            if (dynamic_cast<CheckBox ^>(editor) != nullptr)
                safe_cast<CheckBox ^>(editor)->Checked = Convert::ToBoolean(value);
            else if (dynamic_cast<NumericUpDown ^>(editor) != nullptr)
            {
                auto n = safe_cast<NumericUpDown ^>(editor);
                n->Value = Math::Max(n->Minimum, Math::Min(n->Maximum, Convert::ToDecimal(value)));
            }
            else if (dynamic_cast<ComboBox ^>(editor) != nullptr)
                safe_cast<ComboBox ^>(editor)->SelectedItem = Convert::ToString(value);
            else if (dynamic_cast<OdysseyButton ^>(editor) != nullptr)
            {
                auto list = dynamic_cast<System::Collections::ICollection ^>(value);
                editor->Text = list != nullptr ? list->Count.ToString() + " items…" : "Inspect…";
            }
            else if (!editor->Focused)
                editor->Text = Convert::ToString(value);
        }
    }
    finally
    {
        updating_ = false;
    }
}
void OdysseyPropertyInspector::ToggleCategory(Object ^ sender, EventArgs ^)
{
    auto b = safe_cast<Control ^>(sender);
    auto category = safe_cast<String ^>(b->Tag);
    auto body = bodies_[category];
    expanded_[category] = !expanded_[category];
    body->Visible = expanded_[category];
    b->Text = (expanded_[category] ? "▾  " : "▸  ") + category;
    ReflowMetrics();
}
void OdysseyPropertyInspector::ExpandCategory(String ^ category)
{
    if (!bodies_->ContainsKey(category))
        return;
    auto body = bodies_[category];
    expanded_[category] = true;
    body->Visible = true;
    for each (Control ^ c in body->Parent->Controls)
        if (dynamic_cast<Button ^>(c) != nullptr)
            c->Text = "▾  " + category;
    ResizeRows(nullptr,EventArgs::Empty);
    rows_->ScrollControlIntoView(body->Parent);
}
void OdysseyPropertyInspector::Commit(Object ^ sender, EventArgs ^)
{
    if (updating_ || target_ == nullptr)
        return;
    auto editor = safe_cast<Control ^>(sender);
    String ^ name = safe_cast<String ^>(editor->Tag);
    if (!descriptors_->ContainsKey(name))
        return;
    auto prop = descriptors_[name];
    if (prop->IsReadOnly)
        return;
    try
    {
        Object ^ value;
        if (dynamic_cast<CheckBox ^>(editor) != nullptr)
            value = safe_cast<CheckBox ^>(editor)->Checked;
        else if (dynamic_cast<NumericUpDown ^>(editor) != nullptr)
            value = Convert::ChangeType(safe_cast<NumericUpDown ^>(editor)->Value, prop->PropertyType);
        else if (prop->PropertyType->IsEnum)
            value = Enum::Parse(prop->PropertyType, editor->Text);
        else
            value = editor->Text;
        if (Object::Equals(value, prop->GetValue(target_)))
            return;
        BeforeEdit(this, EventArgs::Empty);
        prop->SetValue(target_, value);
        Edited(this, EventArgs::Empty);
    }
    catch (Exception ^ error)
    {
        MessageBox::Show(this, error->Message, "Property validation", MessageBoxButtons::OK, MessageBoxIcon::Warning);
        RefreshValues();
    }
}
void OdysseyPropertyInspector::EditComplex(Object ^ sender, EventArgs ^)
{
    auto prop = descriptors_[safe_cast<String ^>(safe_cast<Control ^>(sender)->Tag)];
    auto value = prop->GetValue(target_);
    if (value == nullptr)
        return;
    BeforeEdit(this, EventArgs::Empty);
    auto dialog = gcnew OdysseyLipSync::UI::OdysseyWindow();
    dialog->Text = prop->DisplayName;
    dialog->Size = Drawing::Size(560, 480);
    dialog->StartPosition = FormStartPosition::CenterParent;
    auto grid = gcnew OdysseyPropertyInspector();
    grid->Dock = DockStyle::Fill;
    grid->SelectedObject = value;
    grid->Enabled = !prop->IsReadOnly;
    dialog->Controls->Add(grid);
    OdysseyThemeManager::Apply(dialog);
    try
    {
        dialog->ShowDialog(this);
        Edited(this, EventArgs::Empty);
    }
    finally
    {
        delete dialog;
    }
}
Image ^ OdysseyIconRegistry::GetRibbon(String ^ command, int size)
{
    if(size<=0)throw gcnew ArgumentOutOfRangeException("size");
    String^ file=nullptr;
    if(command=="new")file="New";
    else if(command=="open")file="Open";
    else if(command=="save")file="Save";
    else if(command=="saveAll")file="SaveAll";
    else if(command=="workflow:script")file="AddScript";
    else if(command=="workflow:audio")file="AddAudio";
    else if(command=="workflow:match")file="MatchScript";
    else if(command=="workflow:timing")file="Generate";
    else if(command=="workflow:generate")file="CreateAnimation";
    else if(command=="editAnimation")file="EditAnimation";
    else if(command=="workflow:listen")file="Preview";
    else if(command=="exportAnimation")file="Export";
    else if(command=="metaHumanPreview")file="OdysseyDNA";
    else if(command=="workflow:lip")file="ImportLIP";
    else if(command=="workflow:export")file="UnrealExport";
    else if(command=="settings")file="Settings";
    else if(command=="plugins")file="Plugins";
    else if(command=="help")file="Help";
    if(file==nullptr)return Get(command,size);
    return LoadArtwork("Ribbon",file,size);
}
Image ^ OdysseyIconRegistry::GetMedia(String ^ command, int size)
{
    String^ file=nullptr;
    if(command=="play")file="Play";
    else if(command=="pause")file="Pause";
    else if(command=="stop")file="Stop";
    else if(command=="start"||command=="previousDialogue"||command=="skipBack")file="SkipBack";
    else if(command=="nextDialogue"||command=="skipForward")file="SkipForward";
    else if(command=="rewind")file="Rewind";
    else if(command=="fastForward")file="FastForward";
    else if(command=="loop")file="Loop";
    else if(command=="repeat")file="Repeat";
    else if(command=="listen"||command=="volume")file="Volume";
    else if(command=="mute")file="Mute";
    else if(command=="subtitles")file="Subtitles";
    else if(command=="zoomIn")file="ZoomIn";
    else if(command=="zoomOut")file="ZoomOut";
    else if(command=="fit"||command=="fullscreen")file="Fullscreen";
    else if(command=="cancel")file="Cancel";
    if(file==nullptr)return Get(command,size);
    return LoadArtwork("Media",file,size);
}
Image ^ OdysseyIconRegistry::LoadArtwork(String ^ folder, String ^ file, int size)
{
    if(size<=0)throw gcnew ArgumentOutOfRangeException("size");
    String^ key="artwork:"+folder+":"+file+":"+size.ToString();
    Image^ cached;
    if(images_->TryGetValue(key,cached))return cached;
    String^ path=System::IO::Path::Combine(Application::StartupPath,"Resources/"+folder+"/"+file+".png");
    auto source=Image::FromFile(path);
    auto bitmap=gcnew Bitmap(size,size,Imaging::PixelFormat::Format32bppArgb);
    bitmap->Tag="supplied-artwork";
    auto graphics=Graphics::FromImage(bitmap);
    try
    {
        graphics->Clear(Color::Transparent);
        graphics->InterpolationMode=Drawing2D::InterpolationMode::HighQualityBicubic;
        graphics->PixelOffsetMode=Drawing2D::PixelOffsetMode::HighQuality;
        graphics->CompositingQuality=Drawing2D::CompositingQuality::HighQuality;
        float scale=Math::Min((float)size/source->Width,(float)size/source->Height);
        float width=source->Width*scale,height=source->Height*scale;
        graphics->DrawImage(source,RectangleF((size-width)/2,(size-height)/2,width,height));
    }
    finally{delete graphics;delete source;}
    images_[key]=bitmap;
    return bitmap;
}
Image ^ OdysseyIconRegistry::GetViewport(String ^ command, int size)
{
    String^ file=command=="Mesh"?"ShadedViewport":command=="Topology"?"MeshViewport":command;
    if(file=="ShadedViewport"||file=="MeshViewport"||file=="SplitViewport"||file=="Collapse"||file=="Expand"||file=="Dock"||file=="Undock")return LoadArtwork("Viewport",file,size);
    return Get(command,size);
}
Image^ OdysseyIconRegistry::GetSelectionComponent(String^ kind,bool enabled,bool selected)
{
    String^ folder=kind=="Checkbox"?"Checkboxes":kind=="RadioButton"?"RadioButtons":kind=="ToggleSwitch"?"ToggleSwitches":"";
    if(folder->Length==0)throw gcnew ArgumentException("Unknown selection control kind.","kind");
    String^ state=kind=="Checkbox"?(selected?"Checked":"Unchecked"):kind=="RadioButton"?(selected?"Selected":"Unselected"):(selected?"On":"Off");
    return LoadComponentArtwork("Selection/"+folder,kind+(enabled?"_Enabled_":"_Disabled_")+state,false);
}
Image^ OdysseyIconRegistry::LoadComponentArtwork(String^ folder,String^ file,bool neutralFace)
{
    auto original=LoadArtwork(folder,file,256);
    bool custom=OdysseyThemeManager::Preset!="Light"&&OdysseyThemeManager::Preset!="Dark";
    if(!custom&&(!neutralFace||OdysseyThemeManager::BasePreset!="Dark"))return original;
    static int componentRevision=-1;
    if(componentRevision!=OdysseyThemeManager::Revision)
    {
        for each(String^ entry in gcnew List<String^>(images_->Keys))if(entry->StartsWith("component:")){auto stale=images_[entry];images_->Remove(entry);delete stale;}
        componentRevision=OdysseyThemeManager::Revision;
    }
    String^ key="component:"+OdysseyThemeManager::Revision.ToString()+":"+folder+":"+file;Image^ cached;
    if(images_->TryGetValue(key,cached))return cached;
    auto bitmap=gcnew Bitmap(original->Width,original->Height,Imaging::PixelFormat::Format32bppArgb);
    auto graphics=Graphics::FromImage(bitmap);
    try{graphics->CompositingMode=Drawing2D::CompositingMode::SourceCopy;graphics->DrawImageUnscaled(original,0,0);}
    finally{delete graphics;}
    auto data=bitmap->LockBits(Rectangle(0,0,bitmap->Width,bitmap->Height),Imaging::ImageLockMode::ReadWrite,Imaging::PixelFormat::Format32bppArgb);
    try
    {
        auto palette=OdysseyThemeManager::Palette;auto panel=palette->Panel;
        auto sourceColors=gcnew array<Color>{Color::FromArgb(13,48,78),Color::FromArgb(7,80,106),Color::FromArgb(22,184,92),Color::FromArgb(18,191,93),Color::FromArgb(184,196,206)};
        auto targetColors=gcnew array<Color>{palette->Navy,palette->Focus,palette->LipSyncGreen,palette->LipSyncGreen,palette->Border};
        bool scrollbarArrow=folder=="Scrollbars/Arrows";
        auto glyph=file->EndsWith("_Disabled",StringComparison::Ordinal)?OdysseyThemeManager::Palette->DisabledText:OdysseyThemeManager::Palette->Text;
        for(int y=0;y<bitmap->Height;++y)
        {
            auto pixels=static_cast<unsigned char*>(data->Scan0.ToPointer())+y*data->Stride;
            for(int x=0;x<bitmap->Width;++x)
            {
                auto pixel=pixels+4*x;
                // Arrow ink has its own foreground role. Resolve it before the
                // generic navy mapping so custom dark themes retain contrast.
                if(scrollbarArrow&&pixel[3]!=0&&x>=48&&x<208&&y>=48&&y<208)
                {
                    double coverage=(252.0-pixel[2])/239.0;
                    if(coverage>0.01&&coverage<=1.01&&Math::Abs(pixel[1]-(252.0-204.0*coverage))<3&&Math::Abs(pixel[0]-(252.0-174.0*coverage))<3)
                    {
                        coverage=Math::Min(1.0,coverage);
                        pixel[0]=(unsigned char)Math::Round(panel.B+(glyph.B-panel.B)*coverage);
                        pixel[1]=(unsigned char)Math::Round(panel.G+(glyph.G-panel.G)*coverage);
                        pixel[2]=(unsigned char)Math::Round(panel.R+(glyph.R-panel.R)*coverage);
                        continue;
                    }
                }
                if(custom&&pixel[3]!=0)
                {
                    auto face=neutralFace?panel:palette->BrandWhite;
                    if(pixel[0]>=248&&pixel[1]>=248&&pixel[2]>=248){pixel[0]=face.B;pixel[1]=face.G;pixel[2]=face.R;continue;}
                    double best=4.0,coverage=0;int match=-1;
                    for(int i=0;i<sourceColors->Length;++i)
                    {
                        auto source=sourceColors[i];double alpha=Math::Max(0.0,Math::Min(1.0,(252.0-pixel[2])/(252.0-source.R)));
                        double error=Math::Abs(pixel[0]-(252+(source.B-252)*alpha))+Math::Abs(pixel[1]-(252+(source.G-252)*alpha));
                        if(error<best){best=error;match=i;coverage=alpha;}
                    }
                    if(match>=0){auto target=targetColors[match];pixel[0]=(unsigned char)Math::Round(face.B+(target.B-face.B)*coverage);pixel[1]=(unsigned char)Math::Round(face.G+(target.G-face.G)*coverage);pixel[2]=(unsigned char)Math::Round(face.R+(target.R-face.R)*coverage);continue;}
                }
                // Only neutral control faces change. Preserve alpha, brand colours,
                // and every selected white symbol (symbol folders bypass this path).
                if(pixel[3]!=0&&pixel[0]>=248&&pixel[1]>=248&&pixel[2]>=248)
                {pixel[0]=panel.B;pixel[1]=panel.G;pixel[2]=panel.R;}
            }
        }
    }
    finally{bitmap->UnlockBits(data);}
    bitmap->Tag="supplied-artwork";images_->Add(key,bitmap);return bitmap;
}
Image^ OdysseyIconRegistry::GetChromeComponent(String^ folder,String^ name)
{
    return LoadComponentArtwork("Chrome/"+folder,name,folder=="ContextMenus"||folder=="ContextMenuItems"||folder=="MenuBars"||folder=="MenuBarItems"||folder=="StatusBars"||folder=="StatusItems"||folder=="Toolbars"||folder=="ToolbarButtons"||folder=="Tooltips");
}
Image^ OdysseyIconRegistry::GetLayoutComponent(String^ folder,String^ name)
{
    return LoadComponentArtwork("Layout/"+folder,name,folder=="GroupBoxes"||folder=="Panels"||folder=="ProgressTracks"||folder=="Splitters");
}
Image^ OdysseyIconRegistry::GetNavigationComponent(String^ folder,String^ name)
{
    return LoadComponentArtwork("Navigation/"+folder,name,folder!="SortIndicators"&&folder!="TreeExpanders");
}
Image^ OdysseyIconRegistry::GetStandardComponent(String^ folder,String^ name)
{
    return LoadComponentArtwork("Standard/"+folder,name,folder!="TextComponents");
}
Image^ OdysseyIconRegistry::GetFieldComponent(String^ folder,String^ name)
{
    return LoadComponentArtwork("Fields/"+folder,name,folder!="Arrows");
}
Image^ OdysseyIconRegistry::GetScrollbarComponent(String^ folder,String^ name)
{
    // Thumb artwork is a coloured body with white grip ink, not a neutral face.
    return LoadComponentArtwork("Scrollbars/"+folder,name,folder=="Tracks"||folder=="Arrows");
}
Image ^ OdysseyIconRegistry::GetSliderComponent(String ^ name)
{
    return LoadComponentArtwork("Sliders/Components",name,name=="SliderTrack"||name=="SliderBipolarTrack");
}
Image ^ OdysseyIconRegistry::GetEditorTab(String ^ title, int size)
{
    String^ file=title->Replace(" ","");
    if(file=="Unrealreturn")return Get("editor-return",size);
    if(file=="CurveEditor"||file=="DopeSheet"||file=="FDSControls"||file=="Phonemes"||file=="Timeline"||file=="Visemes")return LoadArtwork("EditorTabs",file,size);
    return nullptr;
}
Image ^ OdysseyIconRegistry::Get(String ^ command, int size)
{
    Color ink=command->StartsWith("inverse:")?OdysseyThemeManager::Palette->ActiveText:OdysseyThemeManager::Palette->Icon;
    String ^ key = "procedural:"+ink.ToArgb().ToString()+":"+command+":"+size.ToString();
    if (images_->ContainsKey(key))
        return images_[key];
    auto bitmap = gcnew Bitmap(size, size);
    auto g = Graphics::FromImage(bitmap);
    auto pen = gcnew Pen(ink,1.7f);
    g->SmoothingMode = Drawing2D::SmoothingMode::AntiAlias;
    g->ScaleTransform(size / 24.0f, size / 24.0f);
    String ^ id = command->ToLowerInvariant();
    if (id->StartsWith("inverse:"))
        id = id->Substring(8);
    if (id == "workflow:listen")
        id = "preview";
    else if (id == "workflow:preview" || id == "metahumanpreview")
        id = "dna";
    else if (id->StartsWith("workflow:"))
        id = id->Substring(9);
    if(id=="editphonemes")
    {
        g->DrawLines(pen,gcnew array<Point>{Point(3,3),Point(21,3),Point(21,17),Point(11,17),Point(6,21),Point(6,17),Point(3,17),Point(3,3)});
        g->DrawLine(pen,7,8,7,12);g->DrawLine(pen,10,6,10,14);g->DrawLine(pen,13,8,13,12);g->DrawLine(pen,16,5,16,15);
    }
    else if(id=="previouskey"||id=="nextkey")
    {
        if(id=="nextkey"){g->TranslateTransform(24.f,0.f);g->ScaleTransform(-1.f,1.f);}
        g->DrawLines(pen,gcnew array<Point>{Point(8,5),Point(2,12),Point(8,19)});
        g->FillPolygon(OdysseyDrawing::Brush(ink),gcnew array<Point>{Point(16,5),Point(22,12),Point(16,19),Point(10,12)});
    }
    else if (id == "keyframe")
        g->FillPolygon(OdysseyDrawing::Brush(ink),gcnew array<Point>{Point(12,4),Point(20,12),Point(12,20),Point(4,12)});
    else if (id == "remove-key")
        g->DrawLine(pen,5,12,19,12);
    else if (id == "influence")
    {
        g->DrawLine(pen,8,12,16,6);g->DrawLine(pen,8,12,16,18);
        g->DrawEllipse(pen,2,9,6,6);g->DrawEllipse(pen,16,3,6,6);g->DrawEllipse(pen,16,15,6,6);
    }
    else if (id == "apply-pose")
        g->DrawLines(pen,gcnew array<Point>{Point(4,12),Point(9,17),Point(20,6)});
    else if (id == "delete-pose")
    {
        g->DrawLine(pen,4,6,20,6);g->DrawRectangle(pen,9,3,6,3);
        g->DrawLines(pen,gcnew array<Point>{Point(6,7),Point(7,21),Point(17,21),Point(18,7)});
        g->DrawLine(pen,10,10,10,17);g->DrawLine(pen,14,10,14,17);
    }
    else if (id->Contains("play") || id == "preview")
    {
        g->DrawPolygon(pen, gcnew array<Point>{Point(7, 4), Point(20, 12), Point(7, 20)});
    }
    else if (id == "close")
    {
        pen->StartCap=Drawing2D::LineCap::Round;pen->EndCap=Drawing2D::LineCap::Round;
        g->DrawLine(pen,3,3,21,21);g->DrawLine(pen,21,3,3,21);
    }
    else if(id=="panel-options")
    {
        pen->StartCap=Drawing2D::LineCap::Round;pen->EndCap=Drawing2D::LineCap::Round;
        g->DrawLine(pen,3,5,21,5);g->DrawLine(pen,3,12,21,12);g->DrawLine(pen,3,19,21,19);
    }
    else if (id == "pause")
    {
        g->DrawRectangle(pen, 6, 4, 3, 16);
        g->DrawRectangle(pen, 15, 4, 3, 16);
    }
    else if (id == "stop")
        g->DrawRectangle(pen, 5, 5, 14, 14);
    else if (id->Contains("open"))
    {
        g->DrawLines(pen, gcnew array<Point>{Point(3, 19), Point(3, 5), Point(10, 5), Point(12, 8), Point(21, 8),
                                             Point(21, 19), Point(3, 19), Point(6, 10), Point(21, 10)});
    }
    else if (id->Contains("save"))
    {
        g->DrawRectangle(pen, 4, 3, 16, 18);
        g->DrawRectangle(pen, 8, 3, 8, 6);
        g->DrawRectangle(pen, 8, 14, 8, 7);
    }
    else if (id->Contains("audio") || id == "listen")
    {
        g->DrawLines(pen, gcnew array<Point>{Point(3, 10), Point(7, 10), Point(12, 5), Point(12, 19), Point(7, 14),
                                             Point(3, 14), Point(3, 10)});
        g->DrawArc(pen, 9, 5, 11, 14, -60, 120);
    }
    else if (id->Contains("export"))
    {
        g->DrawLines(pen, gcnew array<Point>{Point(4, 15), Point(4, 21), Point(20, 21), Point(20, 15)});
        g->DrawLine(pen, 12, 17, 12, 3);
        g->DrawLines(pen, gcnew array<Point>{Point(7, 8), Point(12, 3), Point(17, 8)});
    }
    else if (id == "loop")
    {
        g->DrawArc(pen, 4, 4, 16, 16, 35, 285);
        g->DrawLines(pen, gcnew array<Point>{Point(16, 3), Point(20, 6), Point(20, 1)});
    }
    else if (id == "lashes")
    {
        g->DrawArc(pen, 3, 7, 18, 10, 195, 150);
        g->DrawLine(pen, 4, 11, 2, 7);g->DrawLine(pen, 8, 8, 6, 3);
        g->DrawLine(pen, 12, 7, 12, 2);g->DrawLine(pen, 16, 8, 18, 3);
        g->DrawLine(pen, 20, 11, 22, 7);
    }
    else if (id == "dna")
    {
        g->DrawEllipse(pen, 5, 2, 14, 20);
        g->DrawLine(pen, 8, 9, 10, 9);
        g->DrawLine(pen, 14, 9, 16, 9);
        g->DrawLine(pen, 9, 17, 15, 17);
        g->DrawLine(pen, 12, 9, 11, 14);
    }
    else if (id == "match")
    {
        g->DrawEllipse(pen, 2, 5, 12, 9);
        g->DrawEllipse(pen, 10, 10, 12, 9);
        g->DrawLine(pen, 8, 10, 16, 14);
    }
    else if (id == "plugins")
    {
        g->DrawRectangle(pen, 4, 4, 16, 16);
        g->DrawEllipse(pen, 9, 1, 6, 6);
        g->DrawEllipse(pen, 17, 9, 6, 6);
        g->DrawLine(pen, 8, 12, 16, 12);
    }
    else if(id=="cancel") { g->DrawPolygon(pen,gcnew array<Point>{Point(8,2),Point(16,2),Point(22,8),Point(22,16),Point(16,22),Point(8,22),Point(2,16),Point(2,8)});g->DrawLine(pen,8,8,16,16);g->DrawLine(pen,16,8,8,16); }
    else if(id=="zoomin"||id=="zoomout") {g->DrawEllipse(pen,3,3,13,13);g->DrawLine(pen,14,14,21,21);g->DrawLine(pen,6,9,13,9);if(id=="zoomin")g->DrawLine(pen,9,6,9,13);}
    else if (id == "subtitles")
    {
        g->DrawRectangle(pen, 2, 5, 20, 14);
        g->DrawArc(pen, 5, 8, 6, 8, 55, 250);
        g->DrawArc(pen, 13, 8, 6, 8, 55, 250);
    }
    else if (id == "nextdialogue")
    {
        g->DrawLine(pen, 20, 5, 20, 19);
        g->DrawLines(pen, gcnew array<Point>{Point(6, 5), Point(17, 12), Point(6, 19)});
    }
    else if (id == "start" || id == "previousdialogue")
    {
        g->DrawLine(pen, 4, 5, 4, 19);
        g->DrawLines(pen, gcnew array<Point>{Point(18, 5), Point(7, 12), Point(18, 19)});
    }
    else if (id->Contains("generate") || id->Contains("animation") || id->Contains("curve"))
    {
        g->DrawLines(pen, gcnew array<Point>{Point(3, 20), Point(8, 8), Point(14, 15), Point(21, 3)});
        for each (Point q in gcnew array<Point>{Point(3, 20), Point(8, 8), Point(14, 15), Point(21, 3)})
            g->DrawRectangle(pen, q.X - 2, q.Y - 2, 4, 4);
    }
    else if (id == "points" || id == "topology" || id == "overlays")
    {
        for (int row = 0; row < 3; ++row)
            for (int col = 0; col < 3; ++col)
            {
                float x = 4 + col * 8.0f, y = 4 + row * 8.0f;
                g->DrawRectangle(pen, x - 1, y - 1, 2.0f, 2.0f);
                if (id != "points")
                {
                    if (col < 2)
                        g->DrawLine(pen, x, y, x + 8, y);
                    if (row < 2)
                        g->DrawLine(pen, x, y, x, y + 8);
                }
            }
    }
    else if (id == "restore")
    {
        g->DrawLines(pen,gcnew array<Point>{Point(8,8),Point(8,3),Point(21,3),Point(21,16),Point(16,16)});
        g->DrawRectangle(pen,3,8,13,13);
    }
    else if(id=="editor-selection"){
        g->DrawEllipse(pen,3,3,13,13);g->DrawLine(pen,14,14,21,21);
        g->FillPolygon(OdysseyDrawing::Brush(ink),gcnew array<Point>{Point(9,5),Point(13,9),Point(9,13),Point(5,9)});
    }
    else if(id=="editor-range"){
        g->DrawLines(pen,gcnew array<Point>{Point(7,4),Point(3,4),Point(3,20),Point(7,20)});
        g->DrawLines(pen,gcnew array<Point>{Point(17,4),Point(21,4),Point(21,20),Point(17,20)});
        g->DrawLine(pen,6,12,18,12);g->DrawLine(pen,12,8,12,16);
    }
    else if(id=="editor-box"){
        pen->DashStyle=Drawing2D::DashStyle::Dash;g->DrawRectangle(pen,3,3,17,16);
        pen->DashStyle=Drawing2D::DashStyle::Solid;
        g->FillPolygon(OdysseyDrawing::Brush(ink),gcnew array<Point>{Point(11,9),Point(21,14),Point(16,15),Point(13,21)});
    }
    else if(id=="editor-clock"){
        g->DrawEllipse(pen,3,4,18,18);g->DrawLine(pen,12,13,12,7);g->DrawLine(pen,12,13,16,15);g->DrawLine(pen,9,1,15,1);
    }
    else if(id=="editor-return"){
        g->DrawBezier(pen,2,20,12,20,12,13,22,13);
        pen->Color=Color::FromArgb(0,182,109);
        g->DrawLines(pen,gcnew array<Point>{Point(20,3),Point(20,8),Point(4,8)});
        g->DrawLines(pen,gcnew array<Point>{Point(9,3),Point(4,8),Point(9,13)});
    }
    else if(id=="editor-record")g->FillEllipse(OdysseyDrawing::Brush(Color::Crimson),4,4,16,16);
    else if(id=="editor-auto")g->DrawBezier(pen,2,19,12,19,12,5,22,5);
    else if(id=="editor-flat"||id=="editor-linear"||id=="editor-handles"){
        int y=id=="editor-flat"?12:19;
        g->DrawLine(pen,4,y,20,24-y);g->FillRectangle(OdysseyDrawing::Brush(ink),9,9,6,6);
        if(id=="editor-handles")g->DrawBezier(pen,2,17,8,23,16,1,22,7);
        g->FillEllipse(OdysseyDrawing::Brush(ink),2,y-2,4,4);g->FillEllipse(OdysseyDrawing::Brush(ink),18,22-y,4,4);
    }
    else if (id == "maximize" || id == "fit" || id == "fit selected")
    {
        for (int x = 0; x < 2; ++x)
            for (int y = 0; y < 2; ++y)
            {
                int xx = x ? 21 : 3, yy = y ? 21 : 3;
                g->DrawLine(pen, xx, yy, xx + (x ? -6 : 6), yy);
                g->DrawLine(pen, xx, yy, xx, yy + (y ? -6 : 6));
            }
    }
    else if (id == "reset" || id == "follow" || id == "8 seconds")
    {
        g->DrawArc(pen, 4, 4, 16, 16, 40, 300);
        g->DrawLines(pen, gcnew array<Point>{Point(17, 3), Point(21, 5), Point(18, 10)});
    }
    else if (id->Contains("snap") || id == "box select")
    {
        g->DrawRectangle(pen, 4, 4, 16, 16);
        g->DrawLine(pen, 12, 4, 12, 20);
        g->DrawLine(pen, 4, 12, 20, 12);
    }
    else if (id->Contains("tangent") || id == "linear" || id->Contains("key values"))
    {
        g->DrawBezier(pen, 3, 20, 5, 2, 19, 22, 21, 4);
        g->DrawRectangle(pen, 2, 18, 3, 3);
        g->DrawRectangle(pen, 19, 3, 3, 3);
    }
    else if (id == "help")
    {
        g->DrawEllipse(pen, 3, 3, 18, 18);
        g->DrawArc(pen, 9, 6, 6, 7, 180, 260);
        g->DrawLine(pen, 12, 12, 12, 15);
        g->DrawEllipse(pen, 11, 18, 1, 1);
    }
    else if (id->Contains("setting") || id->Contains("timing"))
    {
        g->DrawEllipse(pen, 7, 7, 10, 10);
        for (int i = 0; i < 8; ++i)
        {
            double a = i * Math::PI / 4;
            g->DrawLine(pen, static_cast<float>(12 + 7 * Math::Cos(a)), static_cast<float>(12 + 7 * Math::Sin(a)),
                        static_cast<float>(12 + 10 * Math::Cos(a)), static_cast<float>(12 + 10 * Math::Sin(a)));
        }
    }
    else
    {
        g->DrawLines(pen, gcnew array<Point>{Point(5, 21), Point(5, 3), Point(15, 3), Point(20, 8), Point(20, 21),
                                             Point(5, 21)});
        g->DrawLine(pen, 8, 12, 17, 12);
        g->DrawLine(pen, 8, 16, 17, 16);
    }
    delete pen;
    delete g;
    images_->Add(key, bitmap);
    return bitmap;
}
OdysseyCommandManager::OdysseyCommandManager()
{
    commands_ = gcnew Dictionary<String ^, OdysseyCommand ^>();
    items_ = gcnew List<ToolStripItem ^>();
}
void OdysseyCommandManager::Register(String ^ id, String ^ label, Action<String ^> ^ execute,
                                     Func<String ^, bool> ^ available)
{
    auto c = gcnew OdysseyCommand();
    c->Id = id;
    c->Label = label;
    c->Execute = execute;
    c->Available = available;
    commands_[id] = c;
}
void OdysseyCommandManager::Bind(ToolStripItem ^ item, String ^ id)
{
    item->Tag = id;
    item->Click += gcnew EventHandler(this, &OdysseyCommandManager::Click);
    items_->Add(item);
}
void OdysseyCommandManager::Click(Object ^ sender, EventArgs ^)
{
    Invoke(safe_cast<String ^>(safe_cast<ToolStripItem ^>(sender)->Tag));
}
void OdysseyCommandManager::Invoke(String ^ id)
{
    if (commands_->ContainsKey(id))
    {
        auto c = commands_[id];
        if (c->Available == nullptr || c->Available(id))
            c->Execute(id);
    }
}
void OdysseyCommandManager::Refresh()
{
    for each (auto item in items_)
        if (!item->IsDisposed && commands_->ContainsKey(safe_cast<String ^>(item->Tag)))
        {
            auto c = commands_[safe_cast<String ^>(item->Tag)];
            item->Enabled = c->Available == nullptr || c->Available(c->Id);
            auto menu = dynamic_cast<ToolStripMenuItem ^>(item);
            if (menu != nullptr && Checked != nullptr)
                menu->Checked = Checked(c->Id);
        }
}
OdysseyPipeline::OdysseyPipeline()
{
    Dock = DockStyle::Fill;
    Font = OdysseyThemeManager::Font;
    BackColor = OdysseyThemeManager::Palette->Panel;
    SetStyle(ControlStyles::UserPaint | ControlStyles::OptimizedDoubleBuffer | ControlStyles::AllPaintingInWmPaint,
             true);
    States = gcnew array<PipelineState>(6);
    labels_ = gcnew array<String ^>{"Script / audio matching", "Phonetic analysis",    "Lip-sync curves",
                                    "Facial animation",        "Animation validation", "Unreal Engine export"};
    details_ = gcnew array<String ^>(6);
    tip_ = gcnew OdysseyToolTip();
}
OdysseyPipeline::~OdysseyPipeline()
{
    delete tip_;
}
void OdysseyPipeline::SetStage(int i, PipelineState state, String ^ detail)
{
    if (i < 0 || i >= 6)
        return;
    States[i] = state;
    details_[i] = detail;
    Invalidate();
}
void OdysseyPipeline::OnPaint(PaintEventArgs ^ e)
{
    Control::OnPaint(e);
    auto p = OdysseyThemeManager::Palette;
    int row = Math::Max(1, Math::Min(OdysseyThemeManager::Scale(this,OdysseyControlSettings::Current->RowHeight), Height / 6));
    for (int i = 0; i < 6; ++i)
    {
        auto state = States[i];
        Color color = state == PipelineState::Completed                                          ? p->Success
                      : state == PipelineState::Failed                                           ? p->Error
                      : state == PipelineState::Processing                                       ? p->Accent
                      : (state == PipelineState::Warning || state == PipelineState::Invalidated) ? p->Warning
                                                                                                 : p->Muted;
        int y = i * row;
        auto pen = gcnew Pen(color, 1.5f);
        e->Graphics->SmoothingMode = Drawing2D::SmoothingMode::AntiAlias;
        e->Graphics->DrawEllipse(pen, 8, y + 3, 14, 14);
        if (state == PipelineState::Completed)
        {
            e->Graphics->FillEllipse(OdysseyDrawing::Brush(color), 8, y + 3, 14, 14);
            e->Graphics->DrawLines(OdysseyDrawing::Pen(p->Panel),
                                   gcnew array<Point>{Point(11, y + 10), Point(14, y + 13), Point(19, y + 7)});
        }
        if (state == PipelineState::Warning || state == PipelineState::Invalidated || state == PipelineState::Failed)
            TextRenderer::DrawText(e->Graphics, state == PipelineState::Failed ? "×" : "!", Font,
                                   Rectangle(8, y + 1, 15, 18), color,
                                   TextFormatFlags::HorizontalCenter | TextFormatFlags::VerticalCenter);
        delete pen;
        TextRenderer::DrawText(e->Graphics, (i + 1).ToString() + ". " + labels_[i], Font,
                               Rectangle(28, y, Math::Max(1, Width - 30), row), p->Text,
                               TextFormatFlags::VerticalCenter | TextFormatFlags::EndEllipsis);
    }
}
void OdysseyPipeline::OnMouseMove(MouseEventArgs ^ e)
{
    Control::OnMouseMove(e);
    int i = e->Y / Math::Max(1, Math::Min(OdysseyThemeManager::Scale(this,OdysseyControlSettings::Current->RowHeight), Height / 6));
    if (i < 6)
        tip_->SetToolTip(this, States[i].ToString() + ": " + details_[i]);
}
OdysseyOutputView::OdysseyOutputView()
{
    Dock=DockStyle::Fill;entries_=gcnew List<array<String^>^>();
    text_=gcnew OdysseyLipSync::UI::OdysseyRichTextBox();text_->Dock=DockStyle::Fill;text_->ReadOnly=true;
    text_->WordWrap=false;text_->DetectUrls=false;text_->HideSelection=false;
    text_->BorderStyle=System::Windows::Forms::BorderStyle::None;text_->ScrollBars=RichTextBoxScrollBars::Both;
    text_->AccessibleName="Output log";text_->Tag="output-log";text_->Font=gcnew Drawing::Font("Consolas",9);
    text_->KeyDown+=gcnew KeyEventHandler(this,&OdysseyOutputView::OutputKey);Controls->Add(OdysseyScrollHost::Wrap(text_));
    auto bar=gcnew OdysseyToolBar();bar->Dock=DockStyle::Top;
    bar->Items->Add(gcnew ToolStripLabel("Show output from:"));
    auto source=gcnew OdysseyLipSync::UI::OdysseyToolbarComboBox();source->DropDownStyle=ComboBoxStyle::DropDownList;
    source->ComboBox->AccessibleName="Output source filter";
    source->Items->AddRange(gcnew array<String^>{"All sources","Processing","Application"});source->SelectedIndex=0;
    source_=source->ComboBox;source_->SelectedIndexChanged+=gcnew EventHandler(this,&OdysseyOutputView::Filter);bar->Items->Add(source);
    auto filters=gcnew OdysseyLipSync::UI::OdysseyToolbarComboBox();filters->DropDownStyle=ComboBoxStyle::DropDownList;filters->Width=78;
    filters->ComboBox->AccessibleName="Output severity filter";
    filters->Items->AddRange(gcnew array<String^>{"All levels","Info","Warning","Error"});filters->SelectedIndex=0;
    filter_=filters->ComboBox;filter_->SelectedIndexChanged+=gcnew EventHandler(this,&OdysseyOutputView::Filter);bar->Items->Add(filters);
    auto clear=gcnew OdysseyLipSync::UI::OdysseyToolbarButton("Clear");clear->ToolTipText="Clear the selected output source";clear->Click+=gcnew EventHandler(this,&OdysseyOutputView::ClearLog);bar->Items->Add(clear);
    auto copy=gcnew OdysseyLipSync::UI::OdysseyToolbarButton("Copy");copy->Click+=gcnew EventHandler(this,&OdysseyOutputView::Copy);bar->Items->Add(copy);
    wrap_=gcnew OdysseyLipSync::UI::OdysseyToolbarButton("Wrap");wrap_->CheckOnClick=true;wrap_->Click+=gcnew EventHandler(this,&OdysseyOutputView::Wrap);bar->Items->Add(wrap_);
    follow_=gcnew OdysseyLipSync::UI::OdysseyCheckBox();follow_->Text="Follow";follow_->Checked=true;follow_->AutoSize=true;bar->Items->Add(gcnew ToolStripControlHost(follow_));
    Controls->Add(bar);
    auto title=gcnew OdysseyToolBar();title->Tag="output-title";title->Dock=DockStyle::Top;title->AutoSize=false;title->Height=OdysseyThemeManager::Scale(this,44);title->Padding=System::Windows::Forms::Padding(OdysseyThemeManager::Scale(this,4));title->Items->Add(gcnew ToolStripLabel("Output"));
    auto gap=gcnew OdysseyLipSync::UI::OdysseyPanel();gap->Dock=DockStyle::Top;gap->Height=OdysseyThemeManager::Scale(this,4);gap->Tag="header-inset";Controls->Add(gap);
    auto close=gcnew OdysseyLipSync::UI::OdysseyToolbarButton("Hide Output");close->Alignment=ToolStripItemAlignment::Right;close->DisplayStyle=ToolStripItemDisplayStyle::Image;close->ImageScaling=ToolStripItemImageScaling::None;close->Image=OdysseyIconRegistry::Get("close",OdysseyThemeManager::Scale(this,22));close->AutoSize=false;close->Margin=System::Windows::Forms::Padding(0);close->Size=Drawing::Size(OdysseyThemeManager::Scale(this,36),OdysseyThemeManager::Scale(this,36));close->AccessibleName="Hide Output";close->ToolTipText="Hide Output (Esc)";close->Click+=gcnew EventHandler(this,&OdysseyOutputView::CloseOutput);title->Items->Add(close);
    pin_=gcnew OdysseyLipSync::UI::OdysseyToolbarButton("Pin");pin_->CheckOnClick=true;pin_->Checked=true;pin_->ToolTipText="Pin Output open; unpin to hide it when focus leaves";pin_->Alignment=ToolStripItemAlignment::Right;pin_->Click+=gcnew EventHandler(this,&OdysseyOutputView::PinOutput);title->Items->Add(pin_);Controls->Add(title);
    auto menu=gcnew OdysseyLipSync::UI::OdysseyContextMenu();menu->Items->Add("Copy selection / output",nullptr,gcnew EventHandler(this,&OdysseyOutputView::Copy));menu->Items->Add("Clear output",nullptr,gcnew EventHandler(this,&OdysseyOutputView::ClearLog));text_->ContextMenuStrip=menu;
    text_->VisibleChanged+=gcnew EventHandler(this,&OdysseyOutputView::RefreshWhenVisible);
    text_->ForeColorChanged+=gcnew EventHandler(this,&OdysseyOutputView::Filter);
}
OdysseyOutputView::~OdysseyOutputView(){closing_=true;}
void OdysseyOutputView::SetCompact(){for each(Control^ c in Controls)if(dynamic_cast<ToolStrip^>(c)!=nullptr)c->Visible=false;}
bool OdysseyOutputView::ReadyForRows(){return !closing_&&!Disposing&&!IsDisposed&&!text_->IsDisposed&&!text_->Disposing&&text_->Visible;}
void OdysseyOutputView::RefreshWhenVisible(Object^,EventArgs^){if(pendingRows_&&ReadyForRows())Filter(nullptr,EventArgs::Empty);}
void OdysseyOutputView::Write(String^ level,String^ message)
{
    if(closing_||Disposing||IsDisposed)return;
    entries_->Add(gcnew array<String^>{DateTime::Now.ToString("HH:mm:ss"),level,message,"Application"});
    if(entries_->Count>5000)entries_->RemoveAt(0);Filter(nullptr,EventArgs::Empty);
}
void OdysseyOutputView::LoadLog(String^ text)
{
    if(closing_||Disposing||IsDisposed||text==log_)return;log_=text;
    for(int i=entries_->Count-1;i>=0;--i)if(entries_[i][3]=="Processing")entries_->RemoveAt(i);
    for each(String^ line in text->Split('\n'))if(!String::IsNullOrWhiteSpace(line))
    {String^ level=line->IndexOf("error",StringComparison::OrdinalIgnoreCase)>=0?"Error":line->IndexOf("review",StringComparison::OrdinalIgnoreCase)>=0?"Warning":"Info";entries_->Add(gcnew array<String^>{"",level,line->TrimEnd(),"Processing"});}
    while(entries_->Count>5000)entries_->RemoveAt(0);Filter(nullptr,EventArgs::Empty);
}
void OdysseyOutputView::Filter(Object^,EventArgs^)
{
    if(!ReadyForRows()){pendingRows_=true;return;}pendingRows_=false;
    auto value=gcnew System::Text::StringBuilder();
    for each(auto entry in entries_)if((source_->SelectedIndex==0||source_->Text==entry[3])&&(filter_->SelectedIndex==0||filter_->Text==entry[1]))
        value->AppendLine((entry[0]->Length>0?entry[0]+"  ":"")+"["+entry[1]+"] "+entry[2]);
    auto next=value->ToString();if(next==text_->Text&&outputPaletteRevision_==OdysseyThemeManager::Revision)return;
    outputPaletteRevision_=OdysseyThemeManager::Revision;
    int start=text_->SelectionStart,length=text_->SelectionLength;
    auto scroll=Drawing::Point();ScrollMessage(text_->Handle,0x0400+221,IntPtr::Zero,scroll);
    auto palette=OdysseyThemeManager::Palette;
    auto rtf=gcnew System::Text::StringBuilder("{\\rtf1\\ansi\\deff0{\\fonttbl{\\f0 Consolas;}}{\\colortbl;");
    for each(Color color in gcnew array<Color>{palette->Text,palette->Muted,palette->LogSuccess,palette->LogWarning,palette->LogError})
        rtf->Append("\\red")->Append(color.R)->Append("\\green")->Append(color.G)->Append("\\blue")->Append(color.B)->Append(";");
    rtf->Append("}\\f0\\fs18 ");
    for each(auto entry in entries_)if((source_->SelectedIndex==0||source_->Text==entry[3])&&(filter_->SelectedIndex==0||filter_->Text==entry[1]))
    {
        int severity=String::Equals(entry[1],"Error",StringComparison::OrdinalIgnoreCase)?5:String::Equals(entry[1],"Warning",StringComparison::OrdinalIgnoreCase)?4:String::Equals(entry[1],"Success",StringComparison::OrdinalIgnoreCase)?3:1;
        auto parts=gcnew array<String^>{entry[0]->Length>0?entry[0]+"  ":"","["+entry[1]+"] ",entry[2]};
        for(int part=0;part<parts->Length;++part)
        {
            rtf->Append("\\cf")->Append(part==0?2:part==1?severity:1)->Append(" ");
            for each(Char c in parts[part]){if(c=='\\'||c=='{'||c=='}')rtf->Append('\\')->Append(c);else if(c=='\r'){}else if(c=='\n')rtf->Append("\\line ");else if(c>127)rtf->Append("\\u")->Append(static_cast<short>(c))->Append('?');else rtf->Append(c);}
        }
        rtf->Append("\\par ");
    }
    rtf->Append("}");text_->Rtf=rtf->ToString();
    if(follow_->Checked&&length==0){text_->Select(text_->TextLength,0);text_->ScrollToCaret();}
    else {text_->Select(Math::Min(start,text_->TextLength),Math::Min(length,Math::Max(0,text_->TextLength-start)));ScrollMessage(text_->Handle,0x0400+222,IntPtr::Zero,scroll);}
}
void OdysseyOutputView::ClearLog(Object^,EventArgs^){for(int i=entries_->Count-1;i>=0;--i)if(source_->SelectedIndex==0||entries_[i][3]==source_->Text)entries_->RemoveAt(i);Filter(nullptr,EventArgs::Empty);}
void OdysseyOutputView::Copy(Object^,EventArgs^){String^ value=text_->SelectionLength>0?text_->SelectedText:text_->Text;if(value->Length>0)Clipboard::SetText(value);}
void OdysseyOutputView::Wrap(Object^,EventArgs^){text_->WordWrap=wrap_->Checked;}
void OdysseyOutputView::CloseOutput(Object^,EventArgs^){CloseRequested(this,EventArgs::Empty);}
void OdysseyOutputView::PinOutput(Object^,EventArgs^){PinChanged(this,EventArgs::Empty);}
void OdysseyOutputView::OutputKey(Object^,KeyEventArgs^ e){if(e->KeyCode==Keys::Escape){CloseRequested(this,EventArgs::Empty);e->SuppressKeyPress=true;}}
} // namespace UI
} // namespace OdysseyLipSync
