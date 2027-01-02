#include "OdysseyDockManager.h"
#include "OdysseyWindow.h"
using namespace System::IO;
namespace OdysseyLipSync
{
namespace UI
{
ref class DockNative abstract sealed
{
public:
    [System::Runtime::InteropServices::DllImport("user32.dll")]
    static IntPtr GetTopWindow(IntPtr parent);
    [System::Runtime::InteropServices::DllImport("user32.dll")]
    static IntPtr GetWindow(IntPtr window,unsigned int command);
};
ref class DockHeaderStrip sealed : OdysseyToolBar
{
public:
    DockHeaderStrip(OdysseyDockManager^ manager,OdysseyDockPanel^ panel){manager_=manager;panel_=panel;SetStyle(ControlStyles::StandardDoubleClick,true);}
protected:
    virtual void WndProc(Message% message) override
    {
        // Activate an inactive floating editor without consuming its first click.
        if(message.Msg==0x0021){message.Result=IntPtr(1);return;}
        if(panel_->RouteHeaderMouse(message)){message.Result=IntPtr::Zero;return;}
        OdysseyToolBar::WndProc(message);
    }
    virtual bool ProcessCmdKey(Message% message,Keys keys) override
    {
        if(keys==Keys::Escape&&manager_->IsDragging){manager_->EndPanelDrag(true);return true;}
        return OdysseyToolBar::ProcessCmdKey(message,keys);
    }
private:
    OdysseyDockManager^ manager_;
    OdysseyDockPanel^ panel_;
};
ref class DockFloatingWindow sealed : public OdysseyLipSync::UI::OdysseyWindow
{
public:
    DockFloatingWindow(OdysseyDockManager^ manager)
    {
        manager_=manager;KeyPreview=true;FormBorderStyle=System::Windows::Forms::FormBorderStyle::None;
        AutoScaleMode=System::Windows::Forms::AutoScaleMode::Dpi;AutoScaleDimensions=SizeF(96,96);
        Padding=System::Windows::Forms::Padding(OdysseyThemeManager::Scale(this,6));
        SetStyle(ControlStyles::AllPaintingInWmPaint|ControlStyles::OptimizedDoubleBuffer|ControlStyles::ResizeRedraw,true);
    }
protected:
    virtual property System::Windows::Forms::CreateParams^ CreateParams
    {
        System::Windows::Forms::CreateParams^ get() override
        {auto value=Form::CreateParams;value->Style|=0x00040000;return value;}
    }
    virtual Drawing::Size SizeFromClientSize(Drawing::Size clientSize) override
    {
        // WS_THICKFRAME retains Windows sizing behavior, but our nonclient
        // calculation gives the complete window to the custom chrome.
        return clientSize;
    }
    virtual void WndProc(Message% message) override
    {
        if(message.Msg==0x0083){message.Result=IntPtr::Zero;return;}
        if(message.Msg==0x0084&&WindowState==FormWindowState::Normal)
        {
            Int64 packed=message.LParam.ToInt64();auto point=PointToClient(Point(static_cast<short>(packed&0xffff),static_cast<short>((packed>>16)&0xffff)));
            int edge=OdysseyThemeManager::Scale(this,6);bool left=point.X<edge,right=point.X>=ClientSize.Width-edge,top=point.Y<edge,bottom=point.Y>=ClientSize.Height-edge;
            int hit=top?(left?13:right?14:12):bottom?(left?16:right?17:15):left?10:right?11:0;
            if(hit!=0){message.Result=IntPtr(hit);return;}
        }
        auto previousState=WindowState;
        Form::WndProc(message);
        if(previousState==FormWindowState::Normal&&WindowState!=FormWindowState::Normal)
        {
            // WinForms saves ClientSize on maximize/minimize, then adds the
            // WS_THICKFRAME metrics when restoring it. Our WM_NCCALCSIZE
            // makes client and outer bounds identical. Record these bounds
            // explicitly as outer bounds while the OS owns the window size.
            auto restore=RestoreBounds;
            if(restore.Width>0&&restore.Height>0)
                Form::SetBoundsCore(restore.X,restore.Y,restore.Width,restore.Height,BoundsSpecified::All);
        }
    }
    virtual bool ProcessCmdKey(Message% message,Keys keys) override
    {
        if(keys==Keys::Escape&&manager_->IsDragging){manager_->EndPanelDrag(true);return true;}
        return Form::ProcessCmdKey(message,keys);
    }
    virtual void OnPaint(PaintEventArgs^ e) override
    {
        Form::OnPaint(e);auto bounds=ClientRectangle;bounds.Width--;bounds.Height--;
        e->Graphics->DrawRectangle(OdysseyDrawing::Pen(OdysseyThemeManager::Palette->Border),bounds);
    }
    virtual void OnKeyDown(KeyEventArgs^ e) override
    {
        auto host=dynamic_cast<IDockPlaybackHost^>(Owner);
        if(host!=nullptr&&host->HandlePlaybackKey(this,e,false))return;
        Form::OnKeyDown(e);
    }
    virtual void OnKeyUp(KeyEventArgs^ e) override
    {
        auto host=dynamic_cast<IDockPlaybackHost^>(Owner);
        if(host!=nullptr&&host->HandlePlaybackKey(this,e,true))return;
        Form::OnKeyUp(e);
    }
    virtual void OnDeactivate(EventArgs^ e) override
    {
        auto host=dynamic_cast<IDockPlaybackHost^>(Owner);if(host!=nullptr)host->ResetPlaybackKey();
        Form::OnDeactivate(e);
    }
private:
    OdysseyDockManager^ manager_;
};
ref class DockTargetPreview sealed : public OdysseyLipSync::UI::OdysseyWindow
{
public:
    DockTargetPreview()
    {
        FormBorderStyle=System::Windows::Forms::FormBorderStyle::None;ShowInTaskbar=false;
        StartPosition=FormStartPosition::Manual;Opacity=.35;
        BackColor=OdysseyThemeManager::Palette->Focus;
    }
protected:
    virtual property bool ShowWithoutActivation { bool get() override{return true;} }
    virtual property System::Windows::Forms::CreateParams^ CreateParams
    {
        System::Windows::Forms::CreateParams^ get() override
        {auto value=Form::CreateParams;value->ExStyle|=0x080000A0;return value;}
    }
    virtual void WndProc(Message% message) override
    {if(message.Msg==0x0084){message.Result=IntPtr(-1);return;}Form::WndProc(message);}
};
// Frame only the content. Keep the aligned title separate with a four-pixel gutter.
ref class DockPanelBody sealed : OdysseyPanel
{
public:
    DockPanelBody()
    {
        Dock=DockStyle::Fill;Padding=System::Windows::Forms::Padding(4);Tag="artwork-panel";
        SetStyle(ControlStyles::UserPaint|ControlStyles::AllPaintingInWmPaint|
                 ControlStyles::OptimizedDoubleBuffer|ControlStyles::ResizeRedraw,true);
    }
};
static SplitContainer ^ DockSplit(Orientation orientation, int width, int height, int distance) {
    auto s = gcnew OdysseyLipSync::UI::OdysseySplitContainer();
    s->Dock = DockStyle::Fill;
    s->Orientation = orientation;
    s->Size = Drawing::Size(width, height);
    s->SplitterWidth = OdysseyThemeManager::Scale(s,OdysseyControlSettings::Current->SplitterWidth);
    s->SplitterDistance = distance;
    s->BackColor = OdysseyThemeManager::Palette->Panel;
    return s;
} static void SetDistance(SplitContainer ^ split, int requested)
{
    int extent = split->Orientation == Orientation::Vertical ? split->ClientSize.Width : split->ClientSize.Height;
    int high = extent - split->SplitterWidth - split->Panel2MinSize;
    if (high >= split->Panel1MinSize)
        split->SplitterDistance = Math::Max(split->Panel1MinSize, Math::Min(high, requested));
}
DockLayout::DockLayout()
{
    Version = 3;
    DialogueOutputPinned=true;DialogueOutputHeight=150;
    OutputRatio = .63;
    PreviewWidth = 300;
    LeftRatio = .55;
    RightRatio = .55;
    ActiveTabs = gcnew Dictionary<String ^, String ^>();
    LeftWidth = 220;
    RightWidth = 290;
    DocumentRatio = .45;
    Preset = "Default";
    Panels = gcnew List<DockPlacement ^>();
}
OdysseyDockPanel::OdysseyDockPanel(String ^ id, String ^ title, Control ^ content, OdysseyDockManager ^ manager)
{
    Id = id;
    Title = title;
    Content = content;
    manager_ = manager;
    Dock = DockStyle::Fill;
    MinimumSize = Drawing::Size(100, 28);
    Tag="panel-shell";
    content->Dock = DockStyle::Fill;
    body_=gcnew DockPanelBody();body_->Controls->Add(content);
    Controls->Add(body_);
    headerGap_=gcnew OdysseyLipSync::UI::OdysseyPanel();headerGap_->Dock=DockStyle::Top;
    headerGap_->Height=OdysseyThemeManager::Scale(this,4);
    Controls->Add(headerGap_);
    header_ = gcnew DockHeaderStrip(manager_,this);
    header_->CanOverflow=false;
    header_->Tag = id == "project" ? "active-panel-header" : "panel-header";
    header_->AutoSize = false;
    header_->Height = 28;
    header_->Padding = System::Windows::Forms::Padding(2);
    header_->Dock = DockStyle::Top;
    auto name = gcnew ToolStripLabel(title);
    title_=name;name->AutoSize=false;name->AccessibleName=title;
    header_->Layout+=gcnew LayoutEventHandler(this,&OdysseyDockPanel::HeaderLayout);
    name->Image = OdysseyIconRegistry::Get(id == "project" ? "inverse:open" : id == "preview" ? "dna" : id=="animation"?"animation":"settings", 22);
    name->Font = OdysseyThemeManager::PanelTitleFont;
    header_->Items->Add(name);
    auto close = gcnew OdysseyLipSync::UI::OdysseyToolbarButton("Hide panel");
    close_=close;
    close->ToolTipText = "Hide panel";
    close->Tag = "Hide";
    close->Alignment = ToolStripItemAlignment::Right;
    close->DisplayStyle=ToolStripItemDisplayStyle::Image;close->ImageScaling=ToolStripItemImageScaling::None;
    close->AccessibleName="Hide "+title;
    close->AutoSize=false;close->Margin=System::Windows::Forms::Padding(0);
    close->Click += gcnew EventHandler(this, &OdysseyDockPanel::Action);
    header_->Items->Add(close);
    maximize_=gcnew OdysseyToolbarButton("Maximize panel");
    maximize_->Tag="Maximize";maximize_->Alignment=ToolStripItemAlignment::Right;
    maximize_->DisplayStyle=ToolStripItemDisplayStyle::Image;maximize_->ImageScaling=ToolStripItemImageScaling::None;
    maximize_->AutoSize=false;maximize_->Margin=System::Windows::Forms::Padding(0);
    maximize_->Click+=gcnew EventHandler(this,&OdysseyDockPanel::Action);
    header_->Items->Add(maximize_);
    header_->MouseCaptureChanged+=gcnew EventHandler(this,&OdysseyDockPanel::HeaderCaptureChanged);
    auto menu = gcnew OdysseyLipSync::UI::OdysseyToolbarDropDownButton("Panel options");
    menu_=menu;
    menu->Alignment = ToolStripItemAlignment::Right;
    menu->DisplayStyle=ToolStripItemDisplayStyle::Image;menu->ImageScaling=ToolStripItemImageScaling::None;menu->ShowDropDownArrow=false;
    menu->AccessibleName="Docking and options for "+title;
    menu->AutoSize=false;menu->Margin=System::Windows::Forms::Padding(0);menu->AutoToolTip=false;menu->ToolTipText=String::Empty;
    for each (String ^ command in gcnew array<String ^>{"Float", "Return", "Collapse"})
    {
        auto item = gcnew OdysseyLipSync::UI::OdysseyMenuItem(command=="Float"?"Detach":command=="Return"?"Attach":command);
        item->Tag = command;
        if(command=="Float")item->Image=OdysseyIconRegistry::GetViewport("Undock",16);
        else if(command=="Collapse")item->Image=OdysseyIconRegistry::GetViewport("Collapse",16);
        else if(command!="Maximize"&&command!="Hide")item->Image=OdysseyIconRegistry::GetViewport("Dock",16);
        if(!manager_->DockingEnabled && command!="Collapse" && command!="Maximize" && command!="Hide")item->Enabled=false;
        item->Click += gcnew EventHandler(this, &OdysseyDockPanel::Action);
        menu->DropDownItems->Add(item);
    }
    dockWith_=gcnew OdysseyMenuItem("Dock with");menu->DropDownItems->Insert(2,dockWith_);
    menu->DropDownOpening+=gcnew EventHandler(this,&OdysseyDockPanel::PrepareMenu);
    header_->Items->Add(menu);
    Controls->Add(header_);
    SizeChanged+=gcnew EventHandler(this,&OdysseyDockPanel::ClipHeader);
    OdysseyControlSettings::Changed+=gcnew EventHandler(this,&OdysseyDockPanel::ApplyHeaderPreferences);
    ApplyHeaderPreferences(nullptr,EventArgs::Empty);
    manager_->RegisterDropTarget(this,"panel:"+id);manager_->RegisterDropTarget(header_,"panel:"+id);
    manager_->RegisterDropTarget(body_,"panel:"+id);
}
OdysseyDockPanel::~OdysseyDockPanel()
{ OdysseyControlSettings::Changed-=gcnew EventHandler(this,&OdysseyDockPanel::ApplyHeaderPreferences); }
void OdysseyDockPanel::ApplyHeaderPreferences(Object^,EventArgs^)
{
    if(IsDisposed||Disposing)return;
    auto preferences=OdysseyControlSettings::Current;
    Padding=System::Windows::Forms::Padding(0,OdysseyThemeManager::Scale(this,preferences->HeaderInset),0,0);
    headerGap_->Height=OdysseyThemeManager::Scale(this,preferences->HeaderInset);
    try
    {
        int iconWidth=preferences->IconWidth,iconHeight=preferences->IconHeight;
        int actionHeight=iconHeight+2*preferences->HeaderButtonPadding;
        header_->SizePanelHeader(preferences);
        title_->Margin=System::Windows::Forms::Padding(0);
        title_->Image=OdysseyIconRegistry::Get(Id=="project"?"inverse:open":Id=="preview"?"dna":Id=="animation"?"animation":"settings",OdysseyThemeManager::Scale(this,Math::Max(iconWidth,iconHeight)));
        int actionIcon=OdysseyThemeManager::Scale(this,Math::Max(iconWidth,iconHeight));
        close_->Image=OdysseyIconRegistry::Get("close",actionIcon);menu_->Image=OdysseyIconRegistry::Get("panel-options",actionIcon);
        close_->Size=Drawing::Size(OdysseyThemeManager::Scale(this,iconWidth+2*preferences->HeaderButtonPadding),OdysseyThemeManager::Scale(this,actionHeight));menu_->Size=close_->Size;maximize_->Size=close_->Size;
        RefreshHeaderState();
        menu_->Available=!Fixed&&preferences->ShowPanelMenus;
        title_->DisplayStyle=preferences->ShowPanelIcons?ToolStripItemDisplayStyle::ImageAndText:ToolStripItemDisplayStyle::Text;
    }
    finally{header_->PerformLayout();}
    ClipHeader(nullptr,EventArgs::Empty);
}
void OdysseyDockPanel::RefreshHeaderState()
{
    if(close_==nullptr||maximize_==nullptr)return;
    auto preferences=OdysseyControlSettings::Current;
    menu_->Available=!Fixed&&preferences->ShowPanelMenus;
    close_->Available=!Fixed&&Floating==nullptr&&preferences->ShowPanelCloseButtons;
    maximize_->Available=!Fixed&&preferences->ShowPanelMaximizeButtons;
    bool maximized=Floating!=nullptr&&Floating->WindowState==FormWindowState::Maximized;
    maximize_->Text=maximized?"Restore panel":"Maximize panel";
    maximize_->ToolTipText=maximize_->Text;maximize_->AccessibleName=maximize_->Text+" "+Title;
    maximize_->Image=OdysseyIconRegistry::Get(maximized?"restore":"maximize",OdysseyThemeManager::Scale(this,Math::Max(preferences->IconWidth,preferences->IconHeight)));
    header_->PerformLayout();
}
void OdysseyDockPanel::ClipHeader(Object^,EventArgs^)
{
    if(header_==nullptr||Width<=0||Height<=0)return;
    float margin=static_cast<float>(OdysseyThemeManager::Scale(this,OdysseyControlSettings::Current->HeaderMargin));
    float w=Width-2*margin,h=header_->Height-2*margin,r=Math::Min((float)OdysseyThemeManager::Scale(this,6),h/2);
    if(w<=r||h<=r)return;
    auto path=gcnew Drawing2D::GraphicsPath();
    path->AddLine(margin,margin,margin+w-r,margin);
    path->AddArc(margin+w-2*r,margin,2*r,2*r,270,90);
    path->AddArc(margin+w-2*r,margin+h-2*r,2*r,2*r,0,90);
    path->AddLine(margin+w-r,margin+h,margin,margin+h);path->CloseFigure();
    auto offset=gcnew Drawing2D::Matrix();offset->Translate(0,static_cast<float>(Padding.Top));path->Transform(offset);delete offset;
    auto region=gcnew Drawing::Region(path);
    // Keep a narrow fringe for the renderer's blended edge; a binary region
    // exactly on the curve clips those pixels and reintroduces stair steps.
    auto fringe=gcnew Drawing::Pen(Color::Black,2.0f);path->Widen(fringe);region->Union(path);delete fringe;delete path;
    int contentTop=Padding.Top+header_->Height+headerGap_->Height;
    if(Height>contentTop)region->Union(Rectangle(0,contentTop,Width,Height-contentTop));
    auto old=Control::Region;Control::Region=region;if(old!=nullptr)delete old;
}
void OdysseyDockPanel::HeaderLayout(Object^,LayoutEventArgs^)
{
    if(close_==nullptr||menu_==nullptr)return;
    int width=header_->DisplayRectangle.Width-OdysseyThemeManager::Scale(this,OdysseyControlSettings::Current->HeaderButtonPadding);
    if(close_->Available)width-=close_->Width+close_->Margin.Horizontal;
    if(maximize_!=nullptr&&maximize_->Available)width-=maximize_->Width+maximize_->Margin.Horizontal;
    if(menu_->Available)width-=menu_->Width+menu_->Margin.Horizontal;
    auto size=Drawing::Size(Math::Max(1,width),Math::Max(1,header_->Height-header_->Padding.Vertical));
    if(title_->Size!=size)title_->Size=size;
    header_->Invalidate();
}
void OdysseyDockPanel::Action(Object ^ sender, EventArgs ^)
{
    String ^ action = safe_cast<String ^>(safe_cast<ToolStripItem ^>(sender)->Tag);
    if(!manager_->DockingEnabled&&action!="Collapse"&&action!="Maximize"&&action!="Hide")return;
    if (action == "Float")
        Float();
    else if(action=="Return")manager_->ReturnPanel(Id);
    else if(action->StartsWith("with:"))manager_->DockWith(Id,action->Substring(5));
    else if (action == "Collapse")
        ToggleCollapse();
    else if (action == "Hide")
        manager_->HidePanel(Id);
    else if (action == "Maximize")
        manager_->MaximizePanel(Id);
    else
        manager_->Move(Id, action);
}
void OdysseyDockPanel::PrepareMenu(Object^,EventArgs^)
{
    while(dockWith_->DropDownItems->Count>0){auto item=dockWith_->DropDownItems[0];dockWith_->DropDownItems->RemoveAt(0);delete item;}
    for each(auto target in manager_->Panels->Values)if(target!=this&&!target->Fixed)
    {
        auto item=gcnew OdysseyMenuItem(target->Title+(target->Floating!=nullptr?" (detached)":""));
        item->Tag="with:"+target->Id;item->Click+=gcnew EventHandler(this,&OdysseyDockPanel::Action);dockWith_->DropDownItems->Add(item);
    }
    dockWith_->Enabled=manager_->DockingEnabled&&dockWith_->DropDownItems->Count>0;
    for each(ToolStripItem^ item in menu_->DropDownItems)
    {
        auto command=dynamic_cast<String^>(item->Tag);
        if(command=="Float"){item->Available=Floating==nullptr;item->Enabled=manager_->DockingEnabled;}
        if(command=="Return"){item->Available=Floating!=nullptr;item->Enabled=manager_->DockingEnabled;}
    }
}
void OdysseyDockPanel::ToggleCollapse()
{
    if(Fixed)return;
    Collapsed = !Collapsed;
    for each(ToolStripItem^ item in menu_->DropDownItems)if(String::Equals(item->Tag,"Collapse")){item->Text=Collapsed?"Expand":"Collapse";item->Image=OdysseyIconRegistry::GetViewport(Collapsed?"Expand":"Collapse",16);}
    Content->Visible = !Collapsed;
    body_->Visible = !Collapsed;
    if (Floating == nullptr)
        manager_->CollapseChanged(Id);
}
void OdysseyDockPanel::HeaderDown(Object ^, MouseEventArgs ^ e)
{
    auto item=header_->GetItemAt(e->Location);
    dragStart_=Point(-1,-1);dragArmed_=false;
    if(!Fixed&&manager_->DockingEnabled&&e->Button==System::Windows::Forms::MouseButtons::Left&&(item==nullptr||item==title_))
    {
        dragStart_=header_->PointToScreen(e->Location);dragGrab_=PointToClient(dragStart_);dragArmed_=true;
        header_->Capture=true;
    }
}
bool OdysseyDockPanel::RouteHeaderMouse(Message% message)
{
    if(header_==nullptr||!Enabled)return false;
    if(message.Msg==0x0203&&Floating!=nullptr)
    {
        dragArmed_=false;header_->Capture=false;
        if(manager_->IsDragging)manager_->EndPanelDrag(true);
        manager_->MaximizePanel(Id);return true;
    }
    if(message.Msg!=0x0201&&message.Msg!=0x0200&&message.Msg!=0x0202)return false;
    Int64 point=message.LParam.ToInt64();int x=static_cast<short>(point&0xffff),y=static_cast<short>((point>>16)&0xffff);
    auto button=message.Msg==0x0201||message.Msg==0x0202||(message.WParam.ToInt64()&1)!=0?System::Windows::Forms::MouseButtons::Left:System::Windows::Forms::MouseButtons::None;
    auto e=gcnew MouseEventArgs(button,1,x,y,0);
    if(message.Msg==0x0201){HeaderDown(header_,e);return dragArmed_;}
    if(!dragArmed_&&!manager_->IsDragging)return false;
    if(message.Msg==0x0200)HeaderMove(header_,e);else HeaderUp(header_,e);
    return true;
}
void OdysseyDockPanel::HeaderMove(Object ^, MouseEventArgs ^ e)
{
    if(!manager_->DockingEnabled)return;
    auto screen=header_->PointToScreen(e->Location);
    if(manager_->IsDragging){manager_->UpdatePanelDrag(screen);return;}
    if (dragArmed_&&header_->Capture&&e->Button == System::Windows::Forms::MouseButtons::Left &&
        (Math::Abs(screen.X-dragStart_.X)>OdysseyThemeManager::Scale(this,2)||Math::Abs(screen.Y-dragStart_.Y)>OdysseyThemeManager::Scale(this,2)))
    {
        transferringCapture_=true;
        try{manager_->BeginPanelDrag(Id,screen,dragGrab_);}
        finally{transferringCapture_=false;}
    }
}
void OdysseyDockPanel::HeaderUp(Object^,MouseEventArgs^ e)
{
    if(e->Button!=System::Windows::Forms::MouseButtons::Left)return;
    if(manager_->IsDragging){manager_->UpdatePanelDrag(header_->PointToScreen(e->Location));manager_->EndPanelDrag(false);}
    header_->Capture=false;dragStart_=Point(-1,-1);dragArmed_=false;
}
void OdysseyDockPanel::HeaderCaptureChanged(Object^,EventArgs^)
{if(!transferringCapture_&&!header_->Capture&&dragArmed_){dragArmed_=false;if(manager_->IsDragging)manager_->EndPanelDrag(true);}}
void OdysseyDockPanel::CaptureHeader(bool capture){header_->Capture=capture;if(capture)header_->Focus();}
void OdysseyDockPanel::Float()
{
    manager_->FloatPanel(Id);
}
OdysseyDockManager::OdysseyDockManager(Control ^ documents, Control ^ animation)
{
    AutoScaleMode = System::Windows::Forms::AutoScaleMode::Dpi;
    AutoScaleDimensions = SizeF(96, 96);
    Size = Drawing::Size(1280, 500);
    branches_=gcnew List<SplitContainer^>();
    PersistenceEnabled = true;
    DockingEnabled = true;
    Preset = "Default";
    Dock = DockStyle::Fill;
    Tag="panel-shell";
    Padding=System::Windows::Forms::Padding(OdysseyThemeManager::Scale(this,4),0,OdysseyThemeManager::Scale(this,4),OdysseyThemeManager::Scale(this,4));
    Panels = gcnew Dictionary<String ^, OdysseyDockPanel ^>();
    groups_ = gcnew Dictionary<String ^, OdysseyTabControl ^>();
    floatingGroups_=gcnew Dictionary<Form^,OdysseyTabControl^>();floatingIds_=gcnew Dictionary<Form^,String^>();
    dropTargets_=gcnew Dictionary<Control^,String^>();
    visibility_ = gcnew Dictionary<String ^, bool>();
    root_ = DockSplit(Orientation::Vertical, 1280, 500, 220);
    right_ = DockSplit(Orientation::Vertical, 1050, 500, 750);
    leftStack_ = DockSplit(Orientation::Horizontal, 220, 500, 260);
    rightStack_ = DockSplit(Orientation::Horizontal, 210, 500, 260);
    lowerLeft_ = DockSplit(Orientation::Horizontal, 240, 300, 190);
    topWorkspace_ = DockSplit(Orientation::Vertical, 800, 260, 550);
    center_ = DockSplit(Orientation::Horizontal, 1280, 500, 240);
    root_->FixedPanel = FixedPanel::Panel1;
    right_->FixedPanel = FixedPanel::Panel2;
    root_->Panel1->Controls->Add(leftStack_);
    root_->Panel2->Controls->Add(right_);
    right_->Panel1->Controls->Add(topWorkspace_);
    right_->Panel2->Controls->Add(rightStack_);
    // All side panels belong to the upper workspace. Animation spans the full
    // lower row, including the space beneath the project explorer and inspector.
    // Keep the editor row within the host while narrow windows scroll the full
    // upper workspace instead of crushing the document between fixed side panes.
    upperViewport_=gcnew OdysseyPanel();upperViewport_->Dock=DockStyle::Fill;
    upperViewport_->AutoScroll=true;
    upperViewport_->AutoScrollMinSize=Drawing::Size(OdysseyThemeManager::Scale(this,1280),0);
    upperViewport_->Controls->Add(root_);
    auto upperHost=safe_cast<OdysseyScrollHost^>(OdysseyScrollHost::Wrap(upperViewport_));
    // The workspace shell only clips native overflow; individual editors own
    // their vertical tracks. Do not add another track outside the inspector.
    upperHost->ShowVerticalBar=false;
    center_->Panel1->Controls->Add(upperHost);
    topWorkspace_->Panel1->Controls->Add(documents);
    center_->Panel2->Controls->Add(animation);
    for each (String ^ key in gcnew array<String ^>{"Left", "LowerLeft", "BottomLeft", "Right", "LowerRight", "Character", "Documents", "Animation"})
    {
        auto tabs = gcnew OdysseyTabControl();
        tabs->Tag = key;
        tabs->HideSingleTab = true;
        RegisterDropTarget(tabs,key);
        groups_->Add(key, tabs);
    }
    leftStack_->Panel1->Controls->Add(groups_["Left"]);
    leftStack_->Panel2->Controls->Add(lowerLeft_);
    lowerLeft_->Panel1->Controls->Add(groups_["LowerLeft"]);
    lowerLeft_->Panel2->Controls->Add(groups_["BottomLeft"]);
    topWorkspace_->Panel2->Controls->Add(groups_["Right"]);
    topWorkspace_->FixedPanel = FixedPanel::Panel2;
    rightStack_->Panel1Collapsed = true;
    rightStack_->FixedPanel = FixedPanel::Panel1;
    rightStack_->Panel1->Controls->Add(groups_["Character"]);
    rightStack_->Panel2->Controls->Add(groups_["LowerRight"]);
    documents->Controls->Add(groups_["Documents"]);animation->Controls->Add(groups_["Animation"]);
    Controls->Add(center_);
    Resize += gcnew EventHandler(this, &OdysseyDockManager::ResizeLayout);
    EnabledChanged+=gcnew EventHandler(this,&OdysseyDockManager::DragAvailabilityChanged);
    leftStack_->SizeChanged += gcnew EventHandler(this, &OdysseyDockManager::ResizeLayout);
    right_->SizeChanged += gcnew EventHandler(this, &OdysseyDockManager::ResizeLayout);
    rightStack_->SizeChanged += gcnew EventHandler(this, &OdysseyDockManager::ResizeLayout);
}
OdysseyDockManager::~OdysseyDockManager()
{
    disposing_=true;
    EndPanelDrag(true);if(dragPreview_!=nullptr){delete dragPreview_;dragPreview_=nullptr;}
    for each(auto panel in Panels->Values)if(panel->Floating!=nullptr)
    {if(panel->Parent!=nullptr)panel->Parent->Controls->Remove(panel);panel->Floating=nullptr;}
    for each(auto window in gcnew List<Form^>(floatingGroups_->Keys))
    {window->FormClosing-=gcnew FormClosingEventHandler(this,&OdysseyDockManager::FloatingClosing);delete window;}
    floatingGroups_->Clear();floatingIds_->Clear();dropTargets_->Clear();
    for each (auto panel in Panels->Values)
        if (panel->Parent == nullptr)
            delete panel;
}
void OdysseyDockManager::SetFixedLeftHeader(Control^ content)
{
    if(fixedLeftHeader_==content)return;
    if(fixedLeftHeader_!=nullptr)root_->Panel1->Controls->Remove(fixedLeftHeader_);
    fixedLeftHeader_=content;
    if(content!=nullptr)
    {
        content->Dock=DockStyle::Top;
        root_->Panel1->Controls->Add(content);
        leftStack_->BringToFront();
    }
    Visibility();
}
void OdysseyDockManager::SetFixedLeftContent(Control^ content)
{
    SetFixedLeftHeader(content);
    if(content!=nullptr)content->Dock=DockStyle::Fill;
}
void OdysseyDockManager::SetFixedRightContent(Control^ content,int logicalWidth)
{
    if(fixedRightContent_!=nullptr)right_->Panel2->Controls->Remove(fixedRightContent_);
    fixedRightContent_=content;fixedRightWidth_=logicalWidth;
    right_->IsSplitterFixed=content!=nullptr;
    rightStack_->Visible=content==nullptr;
    if(content!=nullptr){content->Dock=DockStyle::Fill;right_->Panel2->Controls->Add(content);content->BringToFront();}
    Visibility();ResizeLayout(nullptr,EventArgs::Empty);
}
OdysseyDockPanel^ OdysseyDockManager::AddFixedPanel(String^ id,String^ title,Control^ content)
{
    auto panel=gcnew OdysseyDockPanel(id,title,content,this);
    panel->Fixed=true;panel->Home="Fixed";panel->Region="Fixed";
    Panels->Add(id,panel);visibility_[id]=true;panel->RefreshHeaderState();
    return panel;
}
OdysseyDockPanel ^ OdysseyDockManager::AddPanel(String ^ id, String ^ title, Control ^ content, String ^ region)
{
    auto panel = gcnew OdysseyDockPanel(id, title, content, this);
    panel->Home = region;
    Panels->Add(id, panel);
    Move(id, region);
    return panel;
}
void OdysseyDockManager::Move(String ^ id, String ^ region)
{
    if (!Panels->ContainsKey(id) || !groups_->ContainsKey(region))
        return;
    auto panel = Panels[id];
    if(panel->Fixed)return;
    // Preset/restoration passes often select a panel already in this group.
    // Retain its tab and native children instead of removing and rebuilding them.
    if(StandaloneAnimation&&(region=="Left"||region=="LowerLeft"||region=="BottomLeft"||region=="Animation"))region="Documents";
    if(fixedRightContent_!=nullptr&&(region=="LowerRight"||region=="Character"))region="Documents";
    auto existing = dynamic_cast<TabPage ^>(panel->Parent);
    if (panel->Floating == nullptr && existing != nullptr && existing->Parent == groups_[region])
    {
        groups_[region]->SelectedTab = existing;
        panel->Visible = true;
        visibility_[id] = true;
        Visibility();
        return;
    }
    RemoveFromGroup(panel);
    panel->Region = region;
    AddToGroup(panel,groups_[region]);
    Visibility();
}
void OdysseyDockManager::AddToGroup(OdysseyDockPanel^ panel,OdysseyTabControl^ group)
{
    auto tab = gcnew TabPage(panel->Title);
    tab->Padding=System::Windows::Forms::Padding(0);
    tab->Tag = panel->Id;
    tab->BackColor=OdysseyThemeManager::Palette->Panel;tab->ForeColor=OdysseyThemeManager::Palette->Text;
    if(flexible_)panel->Dock=(panel->Floating==nullptr&&panel->Home==panel->Region&&
        panel->Id=="inspector")?DockStyle::Top:DockStyle::Fill;
    tab->Controls->Add(panel);
    group->TabPages->Add(tab);group->SelectedTab=tab;
    panel->Visible = true;
    panel->RefreshHeaderState();
    visibility_[panel->Id] = true;
}
void OdysseyDockManager::RemoveFromGroup(OdysseyDockPanel^ panel)
{
    auto window=panel->Floating;panel->Floating=nullptr;
    auto page=dynamic_cast<TabPage^>(panel->Parent);
    if(page!=nullptr)
    {
        auto tabs=dynamic_cast<TabControl^>(page->Parent);page->Controls->Remove(panel);
        if(tabs!=nullptr)tabs->TabPages->Remove(page);delete page;
    }
    else if(panel->Parent!=nullptr)panel->Parent->Controls->Remove(panel);
    if(window!=nullptr&&floatingGroups_->ContainsKey(window))
    {
        if(floatingGroups_[window]->TabCount==0)
        {
            dropTargets_->Remove(floatingGroups_[window]);dropTargets_->Remove(window);
            floatingGroups_->Remove(window);floatingIds_->Remove(window);
            window->FormClosing-=gcnew FormClosingEventHandler(this,&OdysseyDockManager::FloatingClosing);delete window;
        }
        else UpdateFloatingTitle(window);
    }
}
void OdysseyDockManager::HidePanel(String ^ id)
{
    if (!Panels->ContainsKey(id))
        return;
    auto panel = Panels[id];
    if(panel->Fixed)return;
    RemoveFromGroup(panel);
    panel->Visible = false;
    visibility_[id] = false;
    Visibility();
}
void OdysseyDockManager::ShowPanel(String ^ id)
{
    if (!Panels->ContainsKey(id))
        return;
    auto panel = Panels[id];
    if(panel->Fixed)return;
    if (panel->Floating != nullptr)
    {
        panel->Visible = true;
        panel->Floating->Show();
        auto page=dynamic_cast<TabPage^>(panel->Parent);if(page!=nullptr)floatingGroups_[panel->Floating]->SelectedTab=page;
        visibility_[id] = true;
    }
    else
        Move(id, panel->Region);
}
void OdysseyDockManager::FloatPanel(String ^ id)
{
    if(!DockingEnabled||!Panels->ContainsKey(id))return;
    auto panel=Panels[id];
    if(panel->Fixed)return;
    if(panel->Floating!=nullptr&&floatingGroups_[panel->Floating]->TabCount==1){ShowPanel(id);panel->Floating->Activate();return;}
    auto owner=FindForm();auto window=gcnew DockFloatingWindow(this);window->Text=panel->Title+" — OdysseyLipSync";
    window->Size=Drawing::Size(760,560);window->MinimumSize=Drawing::Size(320,240);window->AutoScaleMode=System::Windows::Forms::AutoScaleMode::Dpi;
    window->AutoScaleDimensions=SizeF(96,96);window->Font=OdysseyThemeManager::Font;
    window->StartPosition=FormStartPosition::CenterParent;
    if(creatingDrag_){window->StartPosition=FormStartPosition::Manual;window->Size=dragInitialSize_;window->Location=dragInitialLocation_;window->Opacity=.5;}
    if(owner!=nullptr&&owner->Location.X < -10000){window->StartPosition=FormStartPosition::Manual;window->Location=owner->Location;window->ShowInTaskbar=false;}
    auto tabs=gcnew OdysseyTabControl();tabs->HideSingleTab=true;
    if(flexible_)BindStrip(tabs);
    window->Controls->Add(tabs);floatingGroups_->Add(window,tabs);floatingIds_->Add(window,Guid::NewGuid().ToString("N"));
    RegisterDropTarget(tabs,"floating:"+floatingIds_[window]);RegisterDropTarget(window,"floating:"+floatingIds_[window]);
    window->FormClosing+=gcnew FormClosingEventHandler(this,&OdysseyDockManager::FloatingClosing);
    window->SizeChanged+=gcnew EventHandler(this,&OdysseyDockManager::FloatingSizeChanged);
    DockInWindow(id,window);OdysseyThemeManager::Apply(window);window->Show(owner);
}
void OdysseyDockManager::DockInWindow(String^ id,Form^ window)
{
    if(!Panels->ContainsKey(id)||!floatingGroups_->ContainsKey(window))return;
    auto panel=Panels[id];
    if(panel->Fixed)return;if(panel->Floating==window){ShowPanel(id);return;}
    RemoveFromGroup(panel);panel->Floating=window;AddToGroup(panel,floatingGroups_[window]);UpdateFloatingTitle(window);Visibility();
}
void OdysseyDockManager::DockWith(String^ id,String^ targetId)
{
    if(!DockingEnabled||id==targetId||!Panels->ContainsKey(id)||!Panels->ContainsKey(targetId))return;
    if(Panels[id]->Fixed||Panels[targetId]->Fixed)return;auto target=Panels[targetId];if(target->Floating!=nullptr)DockInWindow(id,target->Floating);
    else {ShowPanel(targetId);Move(id,target->Region);}
}
void OdysseyDockManager::ReturnPanel(String^ id)
{if(Panels->ContainsKey(id)){auto panel=Panels[id];Move(id,panel->Floating!=nullptr?panel->Region:panel->Home);}}
void OdysseyDockManager::UpdateFloatingTitle(Form^ window)
{
    if(!floatingGroups_->ContainsKey(window))return;auto titles=gcnew List<String^>();
    for each(TabPage^ page in floatingGroups_[window]->TabPages)titles->Add(page->Text);
    window->Text=String::Join(" + ",titles->ToArray())+" — OdysseyLipSync";
}
void OdysseyDockManager::FloatingSizeChanged(Object^ sender,EventArgs^)
{
    auto window=dynamic_cast<Form^>(sender);
    for each(auto panel in Panels->Values)if(panel->Floating==window)panel->RefreshHeaderState();
}
void OdysseyDockManager::FloatingClosing(Object^ sender,FormClosingEventArgs^ e)
{
    if(disposing_||e->CloseReason!=CloseReason::UserClosing)return;
    e->Cancel=true;BeginInvoke(gcnew System::Action<Form^>(this,&OdysseyDockManager::ReturnFloatingWindow),gcnew array<Object^>{sender});
}
void OdysseyDockManager::ReturnFloatingWindow(Form^ window)
{
    if(disposing_||!floatingGroups_->ContainsKey(window))return;
    auto ids=gcnew List<String^>();for each(auto panel in Panels->Values)if(panel->Floating==window)ids->Add(panel->Id);
    for each(String^ id in ids)ReturnPanel(id);
}
void OdysseyDockManager::RegisterDropTarget(Control^ control,String^ destination)
{
    if(!dropTargets_->ContainsKey(control))
    {control->AllowDrop=true;control->DragEnter+=gcnew DragEventHandler(this,&OdysseyDockManager::DockEnter);control->DragDrop+=gcnew DragEventHandler(this,&OdysseyDockManager::DockDrop);}
    dropTargets_[control]=destination;
}
static Rectangle DockVisibleBounds(Control^ control)
{
    if(control==nullptr||control->IsDisposed||!control->Visible)return Rectangle::Empty;
    auto result=control->RectangleToScreen(control->ClientRectangle);
    for(auto parent=control->Parent;parent!=nullptr;parent=parent->Parent)
        result.Intersect(parent->RectangleToScreen(parent->ClientRectangle));
    return result;
}
void OdysseyDockManager::BeginPanelDrag(String^ id,Point screenPosition,Point grabOffset)
{
    if(disposing_||!DockingEnabled||!Enabled||!Panels->ContainsKey(id))return;
    if(dragging_!=nullptr)EndPanelDrag(true);
    auto panel=Panels[id];
    if(panel->Fixed)return;auto page=dynamic_cast<TabPage^>(panel->Parent);
    auto group=page==nullptr?nullptr:dynamic_cast<TabControl^>(page->Parent);
    dragOriginWindow_=panel->Floating;dragOriginRegion_=panel->Region;
    dragOriginIndex_=group==nullptr?-1:group->TabPages->IndexOf(page);
    dragOriginSelection_=group==nullptr||group->SelectedTab==nullptr?nullptr:dynamic_cast<String^>(group->SelectedTab->Tag);
    dragOriginState_=dragOriginWindow_==nullptr?FormWindowState::Normal:dragOriginWindow_->WindowState;
    dragOriginBounds_=dragOriginWindow_==nullptr?Rectangle::Empty:dragOriginState_==FormWindowState::Normal?dragOriginWindow_->Bounds:dragOriginWindow_->RestoreBounds;
    int border=OdysseyThemeManager::Scale(this,6);
    dragInitialSize_=Drawing::Size(Math::Max(320,panel->Width+border*2),Math::Max(240,panel->Height+border*2));
    dragInitialLocation_=Point(screenPosition.X-grabOffset.X-border,screenPosition.Y-grabOffset.Y-border);
    creatingDrag_=true;
    try{FloatPanel(id);}
    finally{creatingDrag_=false;}
    auto window=panel->Floating;if(window==nullptr)return;
    window->WindowState=FormWindowState::Normal;window->Opacity=.5;
    auto panelOrigin=panel->PointToScreen(Point::Empty);
    dragOffset_=Point(grabOffset.X+panelOrigin.X-window->Left,grabOffset.Y+panelOrigin.Y-window->Top);
    dragging_=panel;panel->CaptureHeader(true);UpdatePanelDrag(screenPosition);
}
void OdysseyDockManager::UpdatePanelDrag(Point screenPosition)
{
    if(dragging_==nullptr)return;
    auto window=dragging_->Floating;
    if(window==nullptr||window->IsDisposed||!DockingEnabled||!Enabled){EndPanelDrag(true);return;}
    window->Location=Point(screenPosition.X-dragOffset_.X,screenPosition.Y-dragOffset_.Y);
    FindDragTarget(screenPosition);
}
void OdysseyDockManager::DragAvailabilityChanged(Object^,EventArgs^)
{if(!Enabled&&dragging_!=nullptr)EndPanelDrag(true);}
Rectangle OdysseyDockManager::RegionPreview(String^ region,Rectangle workspace)
{
    auto bounds=DockVisibleBounds(groups_[region]);
    if(bounds.Width>0&&bounds.Height>0)return bounds;
    int side=Math::Max(80,workspace.Width/4),row=Math::Max(80,workspace.Height/3);
    if(region=="Animation")return Rectangle(workspace.Left,workspace.Bottom-row,workspace.Width,row);
    if(region=="Left")return Rectangle(workspace.Left,workspace.Top,side,workspace.Height-row);
    if(region=="LowerRight")return Rectangle(workspace.Right-side,workspace.Top,side,workspace.Height-row);
    return Rectangle(workspace.Left+side,workspace.Top,Math::Max(1,workspace.Width-side*2),workspace.Height-row);
}
void OdysseyDockManager::SetDragTarget(String^ target,Rectangle bounds)
{
    dragTarget_=target;dragPreviewBounds_=bounds;
    if(guides_!=nullptr&&(target==nullptr||target->StartsWith("floating:")))guides_->Hide();
    if(String::IsNullOrEmpty(target)||bounds.Width<=0||bounds.Height<=0)
    {if(dragPreview_!=nullptr)dragPreview_->Hide();return;}
    if(dragPreview_==nullptr)dragPreview_=gcnew DockTargetPreview();
    dragPreview_->BackColor=OdysseyThemeManager::Palette->Focus;dragPreview_->Bounds=bounds;
    if(!dragPreview_->Visible)dragPreview_->Show(FindForm());
    dragPreview_->BringToFront();
}
// Standalone production panels use the same five targets as the editors.
// The character selector stays above the left tree and transport stays outside it.
void OdysseyDockManager::EnableWorkspaceDocking(){
    flexible_=true;
    for each(auto group in groups_->Values)BindStrip(group);
}
void OdysseyDockManager::BindStrip(OdysseyTabControl^ group){
    group->MouseDown+=gcnew MouseEventHandler(this,&OdysseyDockManager::TabDown);
    group->MouseMove+=gcnew MouseEventHandler(this,&OdysseyDockManager::TabMove);
    group->MouseUp+=gcnew MouseEventHandler(this,&OdysseyDockManager::TabUp);
}
void OdysseyDockManager::TabDown(Object^ sender,MouseEventArgs^ e){
    tabDrag_=nullptr;
    auto strip=safe_cast<OdysseyTabControl^>(sender);
    if(!DockingEnabled||e->Button!=System::Windows::Forms::MouseButtons::Left)return;
    for(int i=0;i<strip->TabCount;++i)if(strip->GetHeaderHitBounds(i).Contains(e->Location)){
        tabDrag_=safe_cast<String^>(strip->TabPages[i]->Tag);tabStart_=e->Location;break;
    }
}
void OdysseyDockManager::TabMove(Object^ sender,MouseEventArgs^ e){
    if(tabDrag_==nullptr||e->Button!=System::Windows::Forms::MouseButtons::Left||dragging_!=nullptr)return;
    auto strip=safe_cast<OdysseyTabControl^>(sender);
    if(!strip->Capture||(Math::Abs(e->Y-tabStart_.Y)<SystemInformation::DragSize.Height&&
        Math::Abs(e->X-tabStart_.X)<SystemInformation::DragSize.Width))return;
    auto id=tabDrag_;tabDrag_=nullptr;auto point=strip->PointToScreen(e->Location);
    strip->Capture=false;BeginPanelDrag(id,point,Point(44,14));
}
void OdysseyDockManager::TabUp(Object^,MouseEventArgs^ e){
    auto id=tabDrag_;tabDrag_=nullptr;
    if(id!=nullptr&&e->Clicks==2){
        if(Panels[id]->Floating==nullptr)FloatPanel(id);else ReturnPanel(id);
    }
}
String^ OdysseyDockManager::AddSplit(WorkspaceSplit^ data){
    auto target=groups_[data->Host];auto parent=target->Parent;
    auto added=gcnew OdysseyTabControl();added->Tag=data->Name;added->HideSingleTab=true;
    BindStrip(added);RegisterDropTarget(added,data->Name);groups_->Add(data->Name,added);
    auto split=DockSplit(data->Stacked?Orientation::Horizontal:Orientation::Vertical,
        Math::Max(100,target->Width),Math::Max(100,target->Height),40);
    split->Tag=data;
    int extent=(data->Stacked?split->Height:split->Width)-split->SplitterWidth;
    int minimum=Math::Min(extent/3,OdysseyThemeManager::Scale(this,data->Stacked?150:205));
    split->Panel1MinSize=minimum;split->Panel2MinSize=minimum;
    SetDistance(split,(int)Math::Round(extent*data->Ratio));
    parent->SuspendLayout();
    try{
        (data->Before?split->Panel1:split->Panel2)->Controls->Add(added);
        (data->Before?split->Panel2:split->Panel1)->Controls->Add(target);
        parent->Controls->Add(split);split->BringToFront();branches_->Add(split);
    }finally{parent->ResumeLayout(true);}
    return data->Name;
}
void OdysseyDockManager::PruneSplits(bool all){
    for(int i=branches_->Count-1;i>=0;--i){
        auto split=branches_[i];auto data=safe_cast<WorkspaceSplit^>(split->Tag);
        auto leaf=groups_[data->Name];
        if(leaf->TabCount||leaf->Parent->Parent!=split)continue;
        bool retained=false;
        for each(auto panel in Panels->Values)if(panel->Region==data->Name)retained=true;
        if(retained&&!all)continue;
        auto other=data->Before?split->Panel2:split->Panel1;
        auto sibling=other->Controls[0];auto parent=split->Parent;
        parent->Controls->Add(sibling);sibling->BringToFront();
        dropTargets_->Remove(leaf);groups_->Remove(data->Name);branches_->RemoveAt(i);delete split;
    }
}
bool OdysseyDockManager::Occupied(Control^ branch){
    auto strip=dynamic_cast<OdysseyTabControl^>(branch);
    if(strip!=nullptr)return strip->TabCount>0;
    auto split=safe_cast<SplitContainer^>(branch);
    bool a=Occupied(split->Panel1->Controls[0]),b=Occupied(split->Panel2->Controls[0]);
    if(a)split->Panel1Collapsed=false;
    if(b)split->Panel2Collapsed=false;
    if(a&&!b)split->Panel2Collapsed=true;
    if(b&&!a)split->Panel1Collapsed=true;
    return a||b;
}
bool OdysseyDockManager::RegionOccupied(String^ name){
    Control^ item=groups_[name];
    while(dynamic_cast<SplitterPanel^>(item->Parent)!=nullptr&&branches_->Contains(dynamic_cast<SplitContainer^>(item->Parent->Parent)))
        item=item->Parent->Parent;
    return Occupied(item);
}
void OdysseyDockManager::WorkspaceTarget(Point point){
    if(guides_==nullptr)guides_=gcnew EditorDockOverlay(true);
    for each(auto pair in groups_){
        auto group=pair.Value;
        if(!group->Visible||!group->Enabled)continue;
        auto area=DockVisibleBounds(group);if(!area.Contains(point))continue;
        int unit=OdysseyThemeManager::Scale(group,36);
        auto drop=guides_->Target(area,point,unit,true,group->TabCount>0,true);
        String^ key=pair.Key;
        if(drop==EditorDrop::Group)SetDragTarget(key,area);
        else if(drop==EditorDrop::Outside){
            dragTarget_=nullptr;dragPreviewBounds_=Rectangle::Empty;
            if(dragPreview_!=nullptr)dragPreview_->Hide();
        }
        else{
            auto part=area;
            int gap=OdysseyThemeManager::Scale(this,OdysseyControlSettings::Current->SplitterWidth);
            bool stacked=drop==EditorDrop::Top||drop==EditorDrop::Bottom;
            bool before=drop==EditorDrop::Left||drop==EditorDrop::Top;
            if(stacked){part.Height=(area.Height-gap)/2;if(!before)part.Y=area.Bottom-part.Height;}
            else{part.Width=(area.Width-gap)/2;if(!before)part.X=area.Right-part.Width;}
            proposed_=gcnew WorkspaceSplit();proposed_->Host=key;proposed_->Stacked=stacked;
            proposed_->Before=before;proposed_->Ratio=.5;proposed_->Name="pane-"+Guid::NewGuid().ToString("N");
            SetDragTarget("split:"+key,part);
        }
        guides_->Place(dragging_->Floating,Rectangle(area.X+(area.Width-3*unit)/2,area.Y+(area.Height-3*unit)/2,3*unit,3*unit),drop);
        guides_->Invalidate();return;
    }
    SetDragTarget(nullptr,Rectangle::Empty);
}
void OdysseyDockManager::FindDragTarget(Point screenPosition)
{
    proposed_=nullptr;
    auto candidates=gcnew Dictionary<IntPtr,Form^>();
    for each(auto window in floatingGroups_->Keys)
    {
        if(window==dragging_->Floating||window==dragPreview_||window->IsDisposed||!window->Visible||!window->IsHandleCreated)continue;
        auto bounds=DockVisibleBounds(floatingGroups_[window]);
        if(bounds.Contains(screenPosition))candidates[window->Handle]=window;
    }
    // Activation changes window order independently of the saved group order.
    // A visited set bounds traversal if another process destroys/reuses a HWND.
    auto visited=gcnew HashSet<IntPtr>();
    for(auto handle=DockNative::GetTopWindow(IntPtr::Zero);candidates->Count>0&&handle!=IntPtr::Zero&&visited->Add(handle);handle=DockNative::GetWindow(handle,2))
    {
        Form^ window;
        if(candidates->TryGetValue(handle,window))
        {SetDragTarget("floating:"+floatingIds_[window],DockVisibleBounds(floatingGroups_[window]));return;}
    }
    auto workspace=DockVisibleBounds(this);
    if(!workspace.Contains(screenPosition)){SetDragTarget(nullptr,Rectangle::Empty);return;}
    if(flexible_){WorkspaceTarget(screenPosition);return;}
    if(fixedRightContent_!=nullptr&&DockVisibleBounds(fixedRightContent_).Contains(screenPosition)){SetDragTarget(nullptr,Rectangle::Empty);return;}
    int edge=OdysseyThemeManager::Scale(this,36);String^ region=nullptr;
    if(screenPosition.Y>=workspace.Bottom-edge)region=StandaloneAnimation?"Documents":"Animation";
    else if(!StandaloneAnimation&&screenPosition.X<workspace.Left+edge)region="Left";
    else if(fixedRightContent_==nullptr&&screenPosition.X>=workspace.Right-edge)region="LowerRight";
    else if(screenPosition.Y<workspace.Top+edge)region="Documents";
    if(region!=nullptr){SetDragTarget(region,RegionPreview(region,workspace));return;}
    for each(auto panel in Panels->Values)
    {
        if(panel==dragging_||panel->Fixed||panel->Floating!=nullptr)continue;
        auto bounds=DockVisibleBounds(panel);
        if(bounds.Contains(screenPosition)){SetDragTarget("panel:"+panel->Id,bounds);return;}
    }
    for each(auto group in groups_)
    {
        auto bounds=DockVisibleBounds(group.Value);
        if(bounds.Contains(screenPosition)){SetDragTarget(group.Key,bounds);return;}
    }
    SetDragTarget(nullptr,Rectangle::Empty);
}
void OdysseyDockManager::EndPanelDrag(bool cancel)
{
    auto panel=dragging_;auto target=dragTarget_;dragging_=nullptr;
    if(guides_!=nullptr){delete guides_;guides_=nullptr;}
    SetDragTarget(nullptr,Rectangle::Empty);
    if(panel==nullptr)return;
    panel->CaptureHeader(false);
    if(panel->Floating!=nullptr&&!panel->Floating->IsDisposed)panel->Floating->Opacity=1;
    if(disposing_||panel->IsDisposed)return;
    if(cancel)
    {
        if(dragOriginWindow_!=nullptr&&!dragOriginWindow_->IsDisposed&&floatingGroups_->ContainsKey(dragOriginWindow_))
        {
            if(panel->Floating!=dragOriginWindow_)DockInWindow(panel->Id,dragOriginWindow_);
            dragOriginWindow_->Bounds=dragOriginBounds_;dragOriginWindow_->WindowState=dragOriginState_;
        }
        else Move(panel->Id,dragOriginRegion_);
        auto page=dynamic_cast<TabPage^>(panel->Parent);auto group=page==nullptr?nullptr:dynamic_cast<TabControl^>(page->Parent);
        if(group!=nullptr)
        {
            int index=Math::Max(0,Math::Min(group->TabCount-1,dragOriginIndex_));
            if(group->TabPages->IndexOf(page)!=index){group->TabPages->Remove(page);group->TabPages->Insert(index,page);}
            for each(TabPage^ candidate in group->TabPages)if(String::Equals(candidate->Tag,dragOriginSelection_)){group->SelectedTab=candidate;break;}
        }
    }
    else if(!String::IsNullOrEmpty(target))
    {
        if(proposed_!=nullptr&&target->StartsWith("split:"))Move(panel->Id,AddSplit(proposed_));
        else if(target->StartsWith("panel:"))DockWith(panel->Id,target->Substring(6));
        else if(target->StartsWith("floating:"))
        {for each(auto pair in floatingIds_)if(pair.Value==target->Substring(9)){DockInWindow(panel->Id,pair.Key);break;}}
        else Move(panel->Id,target);
    }
    proposed_=nullptr;if(flexible_)PruneSplits(false);
    dragOriginWindow_=nullptr;dragOriginRegion_=nullptr;dragOriginSelection_=nullptr;
}
void OdysseyDockManager::TogglePanel(String ^ id)
{
    if (!Panels->ContainsKey(id))
        return;
    if (!IsPanelVisible(id))
        ShowPanel(id);
    else
        HidePanel(id);
}
void OdysseyDockManager::Visibility()
{
    bool a = groups_["Left"]->TabCount == 0, b = groups_["LowerLeft"]->TabCount == 0,
         c = groups_["BottomLeft"]->TabCount == 0;
    root_->Panel1Collapsed = a && b && c && fixedLeftHeader_==nullptr;
    leftStack_->Visible = !flexible_&&!(a && b && c);
    leftStack_->Panel1Collapsed = a && !(b && c);
    leftStack_->Panel2Collapsed = b && c && !a;
    lowerLeft_->Panel1Collapsed = b && !c;
    lowerLeft_->Panel2Collapsed = c && !b;
    bool characterEmpty=groups_["Character"]->TabCount==0, inspectorEmpty=groups_["LowerRight"]->TabCount==0;
    if(flexible_){
        inspectorEmpty=!RegionOccupied("LowerRight");
        RegionOccupied("Documents");RegionOccupied("Right");
    }
    right_->Panel2Collapsed = fixedRightContent_==nullptr&&characterEmpty&&inspectorEmpty;
    rightStack_->Panel1Collapsed=characterEmpty&&!inspectorEmpty;
    rightStack_->Panel2Collapsed=inspectorEmpty&&!characterEmpty;
    bool previewEmpty=flexible_?!RegionOccupied("Right"):groups_["Right"]->TabCount==0;
    if(previewEmpty&&topWorkspace_->Panel1Collapsed)topWorkspace_->Panel1Collapsed=false;
    topWorkspace_->Panel2Collapsed = previewEmpty;
    if(StandaloneAnimation){center_->Panel1Collapsed=false;center_->Panel2Collapsed=true;}
    else if(Panels->ContainsKey("animation"))
    {
        bool animationEmpty=groups_["Animation"]->TabCount==0;
        if(animationEmpty&&center_->Panel1Collapsed)center_->Panel1Collapsed=false;
        if(Panels->ContainsKey("dialogue"))
        {
            bool upperEmpty=fixedLeftHeader_==nullptr&&fixedRightContent_==nullptr&&a&&b&&c&&characterEmpty&&inspectorEmpty&&previewEmpty&&groups_["Documents"]->TabCount==0;
            if(upperEmpty&&!animationEmpty)center_->Panel2Collapsed=false;
            center_->Panel1Collapsed=upperEmpty&&!animationEmpty;
        }
        center_->Panel2Collapsed=animationEmpty;
    }
    if(Panels->ContainsKey("dialogue"))topWorkspace_->Panel1Collapsed=(flexible_?!RegionOccupied("Documents"):groups_["Documents"]->TabCount==0)&&!topWorkspace_->Panel2Collapsed;
    for each (auto tabs in groups_->Values)
        tabs->PerformLayout();
}
void OdysseyDockManager::DockEnter(Object ^, DragEventArgs ^ e)
{
    if(!DockingEnabled){e->Effect=DragDropEffects::None;return;}
    if (!e->Data->GetDataPresent(OdysseyDockPanel::typeid))
        return;
    auto panel = dynamic_cast<OdysseyDockPanel ^>(e->Data->GetData(OdysseyDockPanel::typeid));
    if (panel != nullptr && Panels->ContainsKey(panel->Id) && Panels[panel->Id] == panel)
        e->Effect = DragDropEffects::Move;
}
void OdysseyDockManager::DockDrop(Object ^ sender, DragEventArgs ^ e)
{
    DockEnter(sender, e);
    if (e->Effect == DragDropEffects::Move)
    {
        auto panel = safe_cast<OdysseyDockPanel ^>(e->Data->GetData(OdysseyDockPanel::typeid));
        String^ target=nullptr;if(!dropTargets_->TryGetValue(safe_cast<Control^>(sender),target))return;
        if(proposed_!=nullptr&&target->StartsWith("split:"))Move(panel->Id,AddSplit(proposed_));
        else if(target->StartsWith("panel:"))DockWith(panel->Id,target->Substring(6));
        else if(target->StartsWith("floating:"))
        {for each(auto pair in floatingIds_)if(pair.Value==target->Substring(9)){DockInWindow(panel->Id,pair.Key);break;}}
        else Move(panel->Id,target);
    }
}
void OdysseyDockManager::CollapseChanged(String ^ id)
{
    if (!Panels->ContainsKey(id))
        return;
    auto panel = Panels[id];
    if(panel->Fixed)return;
    auto stack = panel->Region == "Left"                                         ? leftStack_
                 : panel->Region == "LowerLeft" || panel->Region == "BottomLeft" ? lowerLeft_
                                                                                 : nullptr;
    if (stack == nullptr)
        return;
    bool lower = panel->Region == "BottomLeft";
    int header=panel->HeaderExtent;
    SetDistance(stack, panel->Collapsed ? (lower ? stack->Height - header
                                                 : header)
                                        : stack->Height / 2);
}
void OdysseyDockManager::ResizeLayout(Object ^, EventArgs ^)
{
    if (arranging_ || Width < 300 || Height < 150)
        return;
    arranging_ = true;
    try
    {
        int left = Math::Min(OdysseyThemeManager::Scale(this, 220), Width / 4),
            right = Math::Min(OdysseyThemeManager::Scale(this, 290), Width / 4);
        if (!root_->Panel1Collapsed && root_->SplitterDistance > Width - 400)
            SetDistance(root_, Math::Max(100, left));
        if (fixedRightContent_==nullptr && !right_->Panel2Collapsed && right_->Width > right + 300 && right_->SplitterDistance < 280)
            SetDistance(right_, right_->Width - right);
        for each (auto stack in gcnew array<SplitContainer ^>{leftStack_, lowerLeft_})
            if (stack->Height > 180 && !stack->Panel1Collapsed && !stack->Panel2Collapsed &&
                (stack->SplitterDistance > stack->Height * .75 || stack->SplitterDistance < stack->Height * .25))
                SetDistance(stack, stack->Height * 55 / 100);
        if (fixedRightContent_==nullptr && !right_->Panel2Collapsed && right_->Width > 600 && right_->Panel2->Width < 260)
            SetDistance(right_, right_->Width - OdysseyThemeManager::Scale(this, 270));
        if(fixedRightContent_!=nullptr)
            SetDistance(right_,right_->Width-right_->SplitterWidth-OdysseyThemeManager::Scale(this,fixedRightWidth_));
        if(groups_["Character"]->TabCount>0&&!rightStack_->Panel1Collapsed&&!rightStack_->Panel2Collapsed)
            SetDistance(rightStack_,OdysseyThemeManager::Scale(this,100));
        int h = center_->Height;
        if (!center_->Panel1Collapsed && !center_->Panel2Collapsed && h > 120)
        {
            if (center_->SplitterDistance > h - 65)
                SetDistance(center_, h / 2);
            int minimum=Math::Min(OdysseyThemeManager::Scale(this,280),Math::Max(80,h/2));
            if(Panels->ContainsKey("animation")&&center_->Panel2->Height<minimum)SetDistance(center_,h-center_->SplitterWidth-minimum);
        }
    }
    finally
    {
        arranging_ = false;
    }
}
void OdysseyDockManager::SetLayout(String ^ name)
{
    Preset = name;
    for each (auto p in Panels->Values)
    {
        if(p->Fixed)continue;
        Move(p->Id, p->Home);
        if (p->Collapsed)
            p->ToggleCollapse();
    }
    if(flexible_)PruneSplits(true);
    if (Panels->ContainsKey("pipeline"))
        ShowPanel("pipeline");
    root_->Panel1Collapsed = false;
    right_->Panel2Collapsed = false;
    center_->Panel1Collapsed = false;
    center_->Panel2Collapsed = false;
    topWorkspace_->Panel1Collapsed = false;
    int left = OdysseyThemeManager::Scale(this,255);
    int inspector = Math::Min(OdysseyThemeManager::Scale(this, 370), Math::Max(270, Width * 22 / 100));
    SetDistance(root_, Math::Min(left, Math::Max(25, root_->Width - 500)));
    root_->PerformLayout();
    root_->Panel2->PerformLayout();
    right_->PerformLayout();
    if(flexible_)inspector=OdysseyThemeManager::Scale(this,384)+right_->SplitterWidth;
    SetDistance(right_, Math::Max(100, right_->Width - inspector));
    right_->Panel1->PerformLayout();
    center_->PerformLayout();
    center_->Panel1->PerformLayout();
    SetDistance(center_, Math::Max(40, center_->Height * 48 / 100));
    SetDistance(rightStack_,OdysseyThemeManager::Scale(this,100));
    SetDistance(leftStack_, Math::Max(40, leftStack_->Height * 37 / 100));
    SetDistance(lowerLeft_, Math::Max(40, lowerLeft_->Height * 63 / 100));
    SetDistance(topWorkspace_,
                Math::Max(100, topWorkspace_->Width - Math::Min(330, Math::Max(200, topWorkspace_->Width * 30 / 100))));
    if (name == "Screenplay Editing")
    {
        // Registered editor panels own their visibility. Collapsing only the
        // splitter is undone when another dock group updates its occupancy.
        if(Panels->ContainsKey("animation"))HidePanel("animation");
        else center_->Panel2Collapsed = true;
        HidePanel("preview");
    }
    else if (name == "Animation Authoring")
    {
        if(Panels->ContainsKey("animation")&&Panels->ContainsKey("dialogue"))
        {
            for each(auto panel in Panels->Values)
                if(panel->Region!="Animation")HidePanel(panel->Id);
        }
        else
        {
            center_->Panel1Collapsed = true;
            HidePanel("output");
        }
    }
    else if (name == "Character Preview")
    {
        HidePanel("pipeline");
        HidePanel("output");
        if(Panels->ContainsKey("animation"))HidePanel("animation");
        else center_->Panel2Collapsed = true;
        if(Panels->ContainsKey("dialogue"))HidePanel("dialogue");
        else topWorkspace_->Panel1Collapsed = true;
    }
    else if (name == "Unreal Engine Export")
    {
        if(Panels->ContainsKey("animation"))HidePanel("animation");
        else center_->Panel2Collapsed = true;
        ShowPanel("pipeline");
    }
    else if (name == "Phonetic Analysis")
        HidePanel("preview");
    if(StandaloneAnimation)
    {
        center_->Panel1Collapsed=false;center_->Panel2Collapsed=true;
        if(Panels->ContainsKey("preview")&&Panels->ContainsKey("dialogue"))
        {
            auto tabs=groups_["Documents"];
            auto page=dynamic_cast<TabPage^>(Panels["preview"]->Parent);
            if(page!=nullptr&&page->Parent==tabs&&tabs->TabPages->IndexOf(page)>0){auto ordered=gcnew List<TabPage^>();ordered->Add(page);for each(TabPage^ other in tabs->TabPages)if(other!=page)ordered->Add(other);tabs->TabPages->Clear();tabs->TabPages->AddRange(ordered->ToArray());}
            auto dialogue=dynamic_cast<TabPage^>(Panels["dialogue"]->Parent);
            if(dialogue!=nullptr&&dialogue->Parent==tabs)tabs->SelectedTab=dialogue;
        }
    }
    ResizeLayout(nullptr, EventArgs::Empty);
}
void OdysseyDockManager::MaximizePanel(String ^ id)
{
    if (!Panels->ContainsKey(id))
        return;
    auto panel = Panels[id];
    if(panel->Fixed)return;
    if(panel->Floating==nullptr)panel->Float();
    if(panel->Floating!=nullptr)
        panel->Floating->WindowState=panel->Floating->WindowState==FormWindowState::Maximized?FormWindowState::Normal:FormWindowState::Maximized;
    panel->RefreshHeaderState();
}
bool OdysseyDockManager::IsPanelVisible(String ^ id)
{
    return Panels->ContainsKey(id) &&
           visibility_->ContainsKey(id)&&visibility_[id]&&
           (Panels[id]->Floating==nullptr||Panels[id]->Floating->Visible);
}
String ^ OdysseyDockManager::SettingsPath()
{
    if (!String::IsNullOrEmpty(LayoutPath))
        return LayoutPath;
    return Path::Combine(Environment::GetFolderPath(Environment::SpecialFolder::LocalApplicationData),
                         "OdysseyLipSync/ui-workspace.json");
}
void OdysseyDockManager::SaveLayout()
{
    if (!PersistenceEnabled)
        return;
    auto layout = gcnew DockLayout();layout->Version=flexible_?5:StandaloneAnimation?4:3;
    layout->DialogueOutputVisible=DialogueOutputVisible;layout->DialogueOutputPinned=DialogueOutputPinned;layout->DialogueOutputHeight=DialogueOutputHeight;
    layout->Preset = Preset;
    layout->Splits=gcnew List<WorkspaceSplit^>();
    for each(auto split in branches_){
        auto data=safe_cast<WorkspaceSplit^>(split->Tag);
        int extent=(data->Stacked?split->Height:split->Width)-split->SplitterWidth;
        if(extent>0&&!split->Panel1Collapsed&&!split->Panel2Collapsed)
            data->Ratio=Math::Max(.05,Math::Min(.95,split->SplitterDistance/(double)extent));
        layout->Splits->Add(data);
    }
    // SplitterDistance retains the docked size while a detached/hidden panel has
    // a zero-width SplitterPanel; persist that retained size for its return.
    layout->PreviewWidth = Math::Max(140,topWorkspace_->Width-topWorkspace_->SplitterDistance-topWorkspace_->SplitterWidth);
    layout->OutputRatio =
        lowerLeft_->Height > 0 ? lowerLeft_->SplitterDistance / static_cast<double>(lowerLeft_->Height) : .63;
    for each (auto group in groups_)
        if (group.Value->SelectedTab != nullptr)
            layout->ActiveTabs[group.Key] = safe_cast<String ^>(group.Value->SelectedTab->Tag);
    for each(auto group in floatingGroups_)if(group.Value->SelectedTab!=nullptr)
        layout->ActiveTabs["floating:"+floatingIds_[group.Key]]=safe_cast<String^>(group.Value->SelectedTab->Tag);
    layout->LeftRatio =
        leftStack_->Height > 0 ? leftStack_->SplitterDistance / static_cast<double>(leftStack_->Height) : .55;
    layout->RightRatio =
        rightStack_->Height > 0 ? rightStack_->SplitterDistance / static_cast<double>(rightStack_->Height) : .55;
    layout->LeftWidth = root_->SplitterDistance;
    layout->RightWidth = right_->Width - right_->SplitterDistance;
    layout->DocumentRatio =
        center_->Height > 0 ? center_->SplitterDistance / static_cast<double>(center_->Height) : .45;
    for each (auto p in Panels->Values)
    {
        if(p->Fixed)continue;
        auto entry = gcnew DockPlacement();
        entry->Id = p->Id;
        entry->Region = p->Region;
        entry->Hidden =
            p->Floating != nullptr ? !p->Floating->Visible : (!visibility_->ContainsKey(p->Id) || !visibility_[p->Id]);
        entry->Floating = p->Floating != nullptr;
        if(entry->Floating&&floatingIds_->ContainsKey(p->Floating))entry->FloatingGroup=floatingIds_[p->Floating];
        entry->Collapsed = p->Collapsed;
        if (p->Floating != nullptr)
        {
            Rectangle b =
                p->Floating->WindowState == FormWindowState::Normal ? p->Floating->Bounds : p->Floating->RestoreBounds;
            entry->X = b.X;
            entry->Y = b.Y;
            entry->Width = b.Width;
            entry->Height = b.Height;
        }
        layout->Panels->Add(entry);
    }
    Directory::CreateDirectory(Path::GetDirectoryName(SettingsPath()));
    auto serializer = gcnew System::Web::Script::Serialization::JavaScriptSerializer();
    Odyssey::Classes::Systems::Dialogue::Serialization::DialogueProjectSerializer::WriteAtomic(
        SettingsPath(), serializer->Serialize(layout));
}
void OdysseyDockManager::RestoreLayout()
{
    if (!PersistenceEnabled || !File::Exists(SettingsPath()))
        return;
    try
    {
        auto serializer = gcnew System::Web::Script::Serialization::JavaScriptSerializer();
        auto layout = serializer->Deserialize<DockLayout ^>(File::ReadAllText(SettingsPath()));
        if (layout == nullptr || layout->Panels == nullptr)
            return;
        if (layout->Version != 3 && !(StandaloneAnimation&&layout->Version==4) && !(flexible_&&layout->Version==5))
        {
            SetLayout("Default");
            return;
        }
        SetLayout(layout->Preset);
        if(flexible_&&layout->Splits!=nullptr&&layout->Splits->Count<=32)
            for each(auto data in layout->Splits){
                if(data==nullptr||String::IsNullOrEmpty(data->Name)||!data->Name->StartsWith("pane-")||
                    data->Host=="Left"||groups_->ContainsKey(data->Name)||!groups_->ContainsKey(data->Host)||!(data->Ratio>0&&data->Ratio<1))continue;
                AddSplit(data);
            }
        DialogueOutputVisible=layout->DialogueOutputVisible;DialogueOutputPinned=layout->DialogueOutputPinned;DialogueOutputHeight=Math::Max(60,Math::Min(600,layout->DialogueOutputHeight));
        auto restoredWindows=gcnew Dictionary<String^,Form^>();
        for each (auto p in layout->Panels)
            if (!(flexible_&&layout->Version<5&&(p->Id=="project"||p->Id=="inspector")) && Panels->ContainsKey(p->Id) && !Panels[p->Id]->Fixed && groups_->ContainsKey(p->Region) && !(StandaloneAnimation&&layout->Version==3&&(p->Id=="preview"||p->Id=="dialogue")))
            {
                Move(p->Id, p->Region);
                if (p->Collapsed)
                    Panels[p->Id]->ToggleCollapse();
                if (p->Floating && DockingEnabled)
                {
                    if(!String::IsNullOrEmpty(p->FloatingGroup)&&restoredWindows->ContainsKey(p->FloatingGroup))DockInWindow(p->Id,restoredWindows[p->FloatingGroup]);
                    else {Panels[p->Id]->Float();if(!String::IsNullOrEmpty(p->FloatingGroup))restoredWindows[p->FloatingGroup]=Panels[p->Id]->Floating;}
                    auto area = Screen::FromRectangle(Rectangle(p->X,p->Y,p->Width,p->Height))->WorkingArea;
                    Panels[p->Id]->Floating->Bounds = Rectangle(Math::Max(area.Left, Math::Min(area.Right - 240, p->X)),
                                                                Math::Max(area.Top, Math::Min(area.Bottom - 180, p->Y)),
                                                                Math::Max(240, Math::Min(area.Width, p->Width)),
                                                                Math::Max(180, Math::Min(area.Height, p->Height)));
                    auto owner=FindForm();if(owner!=nullptr&&owner->Location.X < -10000)Panels[p->Id]->Floating->Location=owner->Location;
                }
                if (p->Hidden)
                    HidePanel(p->Id);
            }
        SetDistance(root_, Math::Max(100, Math::Min(root_->Width - 400, layout->LeftWidth)));
        if(fixedRightContent_==nullptr&&(!flexible_||layout->Version>=5))SetDistance(right_,
                    Math::Max(100, right_->Width - Math::Max(270, Math::Min(right_->Width / 2, layout->RightWidth))));
        SetDistance(center_, static_cast<int>(center_->Height * Math::Max(.2, Math::Min(.8, layout->DocumentRatio))));
        if (layout->ActiveTabs != nullptr)
            for each (auto pair in layout->ActiveTabs)
            {
                if (groups_->ContainsKey(pair.Key))
                    for each (TabPage ^ page in groups_[pair.Key]->TabPages)
                        if (safe_cast<String ^>(page->Tag) == pair.Value)
                            groups_[pair.Key]->SelectedTab = page;
                if(pair.Key->StartsWith("floating:")&&restoredWindows->ContainsKey(pair.Key->Substring(9)))
                    for each(TabPage^ page in floatingGroups_[restoredWindows[pair.Key->Substring(9)]]->TabPages)
                        if(safe_cast<String^>(page->Tag)==pair.Value)floatingGroups_[restoredWindows[pair.Key->Substring(9)]]->SelectedTab=page;
            }
        SetDistance(leftStack_, static_cast<int>(leftStack_->Height * Math::Max(.2, Math::Min(.8, layout->LeftRatio))));
        SetDistance(lowerLeft_,
                    static_cast<int>(lowerLeft_->Height * Math::Max(.2, Math::Min(.8, layout->OutputRatio))));
        SetDistance(topWorkspace_,
                    topWorkspace_->Width - Math::Max(140, Math::Min(topWorkspace_->Width / 2, layout->PreviewWidth)));
        SetDistance(rightStack_,
                    OdysseyThemeManager::Scale(this,100));
        // Older workspaces had no registered Animation shell; their upper
        // panel flags remained visible beneath the preset's collapsed parent.
        if(Preset=="Animation Authoring"&&Panels->ContainsKey("animation")&&Panels->ContainsKey("dialogue"))
        {
            bool hasAnimationPlacement=false;
            for each(auto entry in layout->Panels)if(entry->Id=="animation"){hasAnimationPlacement=true;break;}
            if(!hasAnimationPlacement)
                for each(auto panel in Panels->Values)if(panel->Region!="Animation")HidePanel(panel->Id);
        }
    }
    catch (Exception ^)
    {
        SetLayout("Default");
    }
}
} // namespace UI
} // namespace OdysseyLipSync
