#include "OdysseyDockManager.h"
using namespace System::IO;
namespace OdysseyLipSync
{
namespace UI
{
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
    s->SplitterWidth = OdysseyThemeManager::Scale(s,4);
    s->SplitterDistance = distance;
    s->BackColor = OdysseyThemeManager::Palette->Separator;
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
    header_ = gcnew OdysseyToolBar();
    header_->CanOverflow=false;
    header_->Tag = id == "project" ? "active-panel-header" : "panel-header";
    header_->AutoSize = false;
    header_->Height = 28;
    header_->Padding = System::Windows::Forms::Padding(2);
    header_->Dock = DockStyle::Top;
    auto name = gcnew ToolStripLabel(title);
    title_=name;name->AutoSize=false;name->AccessibleName=title;
    header_->Layout+=gcnew LayoutEventHandler(this,&OdysseyDockPanel::HeaderLayout);
    name->Image = OdysseyIconRegistry::Get(id == "project" ? "inverse:open" : id == "preview" ? "dna" : id=="animation"?"animation":"settings", 32);
    name->Font = gcnew Drawing::Font(OdysseyThemeManager::Font, FontStyle::Bold);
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
    header_->MouseDown += gcnew MouseEventHandler(this, &OdysseyDockPanel::HeaderDown);
    header_->MouseMove += gcnew MouseEventHandler(this, &OdysseyDockPanel::HeaderMove);
    QueryContinueDrag+=gcnew QueryContinueDragEventHandler(this,&OdysseyDockPanel::ContinueDrag);
    auto menu = gcnew OdysseyLipSync::UI::OdysseyToolbarDropDownButton("Panel options");
    menu_=menu;
    menu->Alignment = ToolStripItemAlignment::Right;
    menu->DisplayStyle=ToolStripItemDisplayStyle::Image;menu->ImageScaling=ToolStripItemImageScaling::None;menu->ShowDropDownArrow=false;
    menu->AccessibleName="Docking and options for "+title;
    menu->AutoSize=false;menu->Margin=System::Windows::Forms::Padding(0);menu->ToolTipText="Docking and panel options";
    for each (String ^ command in gcnew array<String ^>{"Float", "Return", "Collapse", "Maximize", "Hide"})
    {
        auto item = gcnew OdysseyLipSync::UI::OdysseyMenuItem(command=="Float"?"Detach":command=="Return"?"Return to workspace":command);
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
    Padding=System::Windows::Forms::Padding(0,OdysseyThemeManager::Scale(this,4),0,0);
    headerGap_->Height=OdysseyThemeManager::Scale(this,4);
    try
    {
        int iconWidth=Math::Max(32,preferences->IconWidth),iconHeight=Math::Max(32,preferences->IconHeight);
        header_->Height=OdysseyThemeManager::Scale(this,Math::Max(preferences->TitleHeight,Math::Max(36,iconHeight)+2*preferences->HeaderPadding)+2*preferences->HeaderMargin);
        header_->Padding=System::Windows::Forms::Padding(OdysseyThemeManager::Scale(this,preferences->HeaderPadding+preferences->HeaderMargin));
        title_->Margin=System::Windows::Forms::Padding(0);
        header_->ImageScalingSize=Drawing::Size(OdysseyThemeManager::Scale(this,iconWidth),OdysseyThemeManager::Scale(this,iconHeight));
        title_->Image=OdysseyIconRegistry::Get(Id=="project"?"inverse:open":Id=="preview"?"dna":Id=="animation"?"animation":"settings",OdysseyThemeManager::Scale(this,Math::Max(iconWidth,iconHeight)));
        int actionIcon=OdysseyThemeManager::Scale(this,32);
        close_->Image=OdysseyIconRegistry::Get("close",actionIcon);menu_->Image=OdysseyIconRegistry::Get("panel-options",actionIcon);
        close_->Size=Drawing::Size(OdysseyThemeManager::Scale(this,36),OdysseyThemeManager::Scale(this,36));menu_->Size=close_->Size;
        close_->Available=manager_->DockingEnabled||preferences->ShowPanelCloseButtons;
        menu_->Available=manager_->DockingEnabled||preferences->ShowPanelMenus;
        title_->DisplayStyle=preferences->ShowPanelIcons?ToolStripItemDisplayStyle::ImageAndText:ToolStripItemDisplayStyle::Text;
    }
    finally{header_->PerformLayout();}
    ClipHeader(nullptr,EventArgs::Empty);
}
void OdysseyDockPanel::ClipHeader(Object^,EventArgs^)
{
    if(header_==nullptr||Width<=0||Height<=0)return;
    float margin=static_cast<float>(OdysseyThemeManager::Scale(this,OdysseyControlSettings::Current->HeaderMargin));
    float w=Width-2*margin,h=header_->Height-2*margin,r=Math::Min(10.0f,h/2);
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
    int width=header_->DisplayRectangle.Width-10;
    if(close_->Available)width-=close_->Width+close_->Margin.Horizontal;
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
    for each(auto target in manager_->Panels->Values)if(target!=this)
    {
        auto item=gcnew OdysseyMenuItem(target->Title+(target->Floating!=nullptr?" (detached)":""));
        item->Tag="with:"+target->Id;item->Click+=gcnew EventHandler(this,&OdysseyDockPanel::Action);dockWith_->DropDownItems->Add(item);
    }
    dockWith_->Enabled=manager_->DockingEnabled&&dockWith_->DropDownItems->Count>0;
    for each(ToolStripItem^ item in menu_->DropDownItems)
    {
        auto command=dynamic_cast<String^>(item->Tag);if(command=="Float")item->Enabled=manager_->DockingEnabled;
        if(command=="Return")item->Enabled=manager_->DockingEnabled&&(Floating!=nullptr||Region!=Home);
    }
}
void OdysseyDockPanel::ToggleCollapse()
{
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
    dragStart_=e->Button==System::Windows::Forms::MouseButtons::Left&&(item==nullptr||item==title_)?e->Location:Point(-1,-1);
}
void OdysseyDockPanel::HeaderMove(Object ^, MouseEventArgs ^ e)
{
    if(!manager_->DockingEnabled)return;
    if (dragStart_.X>=0&&e->Button == System::Windows::Forms::MouseButtons::Left &&
        (Math::Abs(e->X - dragStart_.X) > SystemInformation::DragSize.Width ||
         Math::Abs(e->Y - dragStart_.Y) > SystemInformation::DragSize.Height))
    {
        dragStart_=Point(-1,-1);dragCancelled_=false;
        auto effect=DoDragDrop(this,DragDropEffects::Move);
        if(effect==DragDropEffects::None&&!dragCancelled_)
        {
            manager_->FloatPanel(Id);
            if(Floating!=nullptr){Floating->WindowState=FormWindowState::Normal;Floating->Location=Point(System::Windows::Forms::Cursor::Position.X-40,System::Windows::Forms::Cursor::Position.Y-20);}
        }
    }
}
void OdysseyDockPanel::ContinueDrag(Object^,QueryContinueDragEventArgs^ e){if(e->EscapePressed)dragCancelled_=true;}
void OdysseyDockPanel::Float()
{
    manager_->FloatPanel(Id);
}
OdysseyDockManager::OdysseyDockManager(Control ^ documents, Control ^ animation)
{
    AutoScaleMode = System::Windows::Forms::AutoScaleMode::Dpi;
    AutoScaleDimensions = SizeF(96, 96);
    Size = Drawing::Size(1280, 500);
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
    center_->Panel1->Controls->Add(OdysseyScrollHost::Wrap(upperViewport_));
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
    leftStack_->SizeChanged += gcnew EventHandler(this, &OdysseyDockManager::ResizeLayout);
    right_->SizeChanged += gcnew EventHandler(this, &OdysseyDockManager::ResizeLayout);
    rightStack_->SizeChanged += gcnew EventHandler(this, &OdysseyDockManager::ResizeLayout);
}
OdysseyDockManager::~OdysseyDockManager()
{
    disposing_=true;
    for each(auto panel in Panels->Values)if(panel->Floating!=nullptr)
    {if(panel->Parent!=nullptr)panel->Parent->Controls->Remove(panel);panel->Floating=nullptr;}
    for each(auto window in gcnew List<Form^>(floatingGroups_->Keys))
    {window->FormClosing-=gcnew FormClosingEventHandler(this,&OdysseyDockManager::FloatingClosing);delete window;}
    floatingGroups_->Clear();floatingIds_->Clear();dropTargets_->Clear();
    for each (auto panel in Panels->Values)
        if (panel->Parent == nullptr)
            delete panel;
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
    // Preset/restoration passes often select a panel already in this group.
    // Retain its tab and native children instead of removing and rebuilding them.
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
    tab->Controls->Add(panel);
    group->TabPages->Add(tab);group->SelectedTab=tab;
    panel->Visible = true;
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
    if(panel->Floating!=nullptr&&floatingGroups_[panel->Floating]->TabCount==1){ShowPanel(id);panel->Floating->Activate();return;}
    auto owner=FindForm();auto window=gcnew Form();window->Text=panel->Title+" — OdysseyLipSync";
    window->Size=Drawing::Size(760,560);window->MinimumSize=Drawing::Size(320,240);window->AutoScaleMode=System::Windows::Forms::AutoScaleMode::Dpi;
    window->AutoScaleDimensions=SizeF(96,96);window->Font=OdysseyThemeManager::Font;
    window->StartPosition=FormStartPosition::CenterParent;
    if(owner!=nullptr&&owner->Location.X < -10000){window->StartPosition=FormStartPosition::Manual;window->Location=owner->Location;window->ShowInTaskbar=false;}
    auto tabs=gcnew OdysseyTabControl();tabs->HideSingleTab=true;
    window->Controls->Add(tabs);floatingGroups_->Add(window,tabs);floatingIds_->Add(window,Guid::NewGuid().ToString("N"));
    RegisterDropTarget(tabs,"floating:"+floatingIds_[window]);RegisterDropTarget(window,"floating:"+floatingIds_[window]);
    window->FormClosing+=gcnew FormClosingEventHandler(this,&OdysseyDockManager::FloatingClosing);
    DockInWindow(id,window);OdysseyThemeManager::Apply(window);window->Show(owner);
}
void OdysseyDockManager::DockInWindow(String^ id,Form^ window)
{
    if(!Panels->ContainsKey(id)||!floatingGroups_->ContainsKey(window))return;
    auto panel=Panels[id];if(panel->Floating==window){ShowPanel(id);return;}
    RemoveFromGroup(panel);panel->Floating=window;AddToGroup(panel,floatingGroups_[window]);UpdateFloatingTitle(window);Visibility();
}
void OdysseyDockManager::DockWith(String^ id,String^ targetId)
{
    if(!DockingEnabled||id==targetId||!Panels->ContainsKey(id)||!Panels->ContainsKey(targetId))return;
    auto target=Panels[targetId];if(target->Floating!=nullptr)DockInWindow(id,target->Floating);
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
    root_->Panel1Collapsed = a && b && c;
    leftStack_->Panel1Collapsed = a && !(b && c);
    leftStack_->Panel2Collapsed = b && c && !a;
    lowerLeft_->Panel1Collapsed = b && !c;
    lowerLeft_->Panel2Collapsed = c && !b;
    bool characterEmpty=groups_["Character"]->TabCount==0, inspectorEmpty=groups_["LowerRight"]->TabCount==0;
    right_->Panel2Collapsed = characterEmpty&&inspectorEmpty;
    rightStack_->Panel1Collapsed=characterEmpty&&!inspectorEmpty;
    rightStack_->Panel2Collapsed=inspectorEmpty&&!characterEmpty;
    bool previewEmpty=groups_["Right"]->TabCount==0;
    if(previewEmpty&&topWorkspace_->Panel1Collapsed)topWorkspace_->Panel1Collapsed=false;
    topWorkspace_->Panel2Collapsed = previewEmpty;
    if(Panels->ContainsKey("animation"))
    {
        bool animationEmpty=groups_["Animation"]->TabCount==0;
        if(animationEmpty&&center_->Panel1Collapsed)center_->Panel1Collapsed=false;
        if(Panels->ContainsKey("dialogue"))
        {
            bool upperEmpty=a&&b&&c&&characterEmpty&&inspectorEmpty&&previewEmpty&&groups_["Documents"]->TabCount==0;
            if(upperEmpty&&!animationEmpty)center_->Panel2Collapsed=false;
            center_->Panel1Collapsed=upperEmpty&&!animationEmpty;
        }
        center_->Panel2Collapsed=animationEmpty;
    }
    if(Panels->ContainsKey("dialogue"))topWorkspace_->Panel1Collapsed=groups_["Documents"]->TabCount==0&&!topWorkspace_->Panel2Collapsed;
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
        if(target->StartsWith("panel:"))DockWith(panel->Id,target->Substring(6));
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
    auto stack = panel->Region == "Left"                                         ? leftStack_
                 : panel->Region == "LowerLeft" || panel->Region == "BottomLeft" ? lowerLeft_
                                                                                 : nullptr;
    if (stack == nullptr)
        return;
    bool lower = panel->Region == "BottomLeft";
    auto preferences=OdysseyControlSettings::Current;
    int header=OdysseyThemeManager::Scale(this,Math::Max(preferences->TitleHeight,Math::Max(36,preferences->IconHeight)+2*preferences->HeaderPadding)+2*preferences->HeaderMargin+8);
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
        if (!right_->Panel2Collapsed && right_->Width > right + 300 && right_->SplitterDistance < 280)
            SetDistance(right_, right_->Width - right);
        for each (auto stack in gcnew array<SplitContainer ^>{leftStack_, lowerLeft_})
            if (stack->Height > 180 && !stack->Panel1Collapsed && !stack->Panel2Collapsed &&
                (stack->SplitterDistance > stack->Height * .75 || stack->SplitterDistance < stack->Height * .25))
                SetDistance(stack, stack->Height * 55 / 100);
        if (!right_->Panel2Collapsed && right_->Width > 600 && right_->Panel2->Width < 260)
            SetDistance(right_, right_->Width - OdysseyThemeManager::Scale(this, 270));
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
    maximized_ = nullptr;
    for each (auto p in Panels->Values)
    {
        Move(p->Id, p->Home);
        if (p->Collapsed)
            p->ToggleCollapse();
    }
    if (Panels->ContainsKey("pipeline"))
        ShowPanel("pipeline");
    root_->Panel1Collapsed = false;
    right_->Panel2Collapsed = false;
    center_->Panel1Collapsed = false;
    center_->Panel2Collapsed = false;
    topWorkspace_->Panel1Collapsed = false;
    int left = Math::Min(OdysseyThemeManager::Scale(this, 280), Math::Max(210, Width * 18 / 100));
    int inspector = Math::Min(OdysseyThemeManager::Scale(this, 370), Math::Max(270, Width * 22 / 100));
    SetDistance(root_, Math::Min(left, Math::Max(25, root_->Width - 500)));
    root_->PerformLayout();
    root_->Panel2->PerformLayout();
    right_->PerformLayout();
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
    ResizeLayout(nullptr, EventArgs::Empty);
}
void OdysseyDockManager::MaximizePanel(String ^ id)
{
    if (!Panels->ContainsKey(id))
        return;
    auto panel = Panels[id];
    if (maximized_ == id)
    {
        maximized_ = nullptr;
        if (maximizedWasFloating_ && panel->Floating != nullptr)
            panel->Floating->WindowState = FormWindowState::Normal;
        else
            Move(id, panel->Region);
        return;
    }
    maximized_ = id;
    maximizedWasFloating_ = panel->Floating != nullptr;
    panel->Float();
    if(panel->Floating!=nullptr)panel->Floating->WindowState = FormWindowState::Maximized;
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
    auto layout = gcnew DockLayout();
    layout->DialogueOutputVisible=DialogueOutputVisible;layout->DialogueOutputPinned=DialogueOutputPinned;layout->DialogueOutputHeight=DialogueOutputHeight;
    layout->Preset = Preset;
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
        if (layout->Version != 3)
        {
            SetLayout("Default");
            return;
        }
        SetLayout(layout->Preset);
        DialogueOutputVisible=layout->DialogueOutputVisible;DialogueOutputPinned=layout->DialogueOutputPinned;DialogueOutputHeight=Math::Max(60,Math::Min(600,layout->DialogueOutputHeight));
        auto restoredWindows=gcnew Dictionary<String^,Form^>();
        for each (auto p in layout->Panels)
            if (Panels->ContainsKey(p->Id) && groups_->ContainsKey(p->Region))
            {
                Move(p->Id, p->Region);
                if (p->Collapsed)
                    Panels[p->Id]->ToggleCollapse();
                if (p->Floating && DockingEnabled)
                {
                    if(!String::IsNullOrEmpty(p->FloatingGroup)&&restoredWindows->ContainsKey(p->FloatingGroup))DockInWindow(p->Id,restoredWindows[p->FloatingGroup]);
                    else {Panels[p->Id]->Float();if(!String::IsNullOrEmpty(p->FloatingGroup))restoredWindows[p->FloatingGroup]=Panels[p->Id]->Floating;}
                    auto area = Screen::FromControl(this)->WorkingArea;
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
        SetDistance(right_,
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
