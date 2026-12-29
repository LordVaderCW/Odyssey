#include "ApplicationSettingsForm.h"
#include "../UI/OdysseyStandard.h"
#include "../Rendering/MetaHumanModel.h"
using namespace System::Windows::Forms;
using namespace System::Drawing;
using namespace OdysseyLipSync::UI;
using namespace Odyssey::Classes::Systems::Dialogue::Characters;
using namespace Odyssey::Classes::Systems::Dialogue::Serialization;
using namespace System::IO;
using namespace System::ComponentModel;
using namespace Odyssey::Classes::Global::Application;
namespace OdysseyLipSync { namespace Forms {
    // Native list geometry and buffered drawing are retained; section labels do
    // not participate in mouse, keyboard or programmatic selection.
    ref class SettingsNavigationList sealed : OdysseyListBox {
    public:
        SettingsNavigationList(){lastSelection_=-1;Tag="settings-navigation";}
        property System::Collections::Generic::HashSet<String^>^ SectionTitles;
    protected:
        virtual void OnDrawItem(DrawItemEventArgs^ e) override{ListBox::OnDrawItem(e);}
        virtual void OnMouseMove(MouseEventArgs^ e) override{ListBox::OnMouseMove(e);}
        virtual void OnMouseEnter(EventArgs^ e) override{ListBox::OnMouseEnter(e);}
        virtual void OnMouseLeave(EventArgs^ e) override{ListBox::OnMouseLeave(e);}
        virtual void OnSelectedIndexChanged(EventArgs^ e) override{
            if(selecting_)return;
            if(IsSection(SelectedIndex)){selecting_=true;try{SelectedIndex=lastSelection_;}finally{selecting_=false;}return;}
            lastSelection_=SelectedIndex;ListBox::OnSelectedIndexChanged(e);
        }
        virtual void OnKeyDown(KeyEventArgs^ e) override{
            int direction=0,target=SelectedIndex;
            if(e->KeyCode==Keys::Up){direction=-1;--target;}
            else if(e->KeyCode==Keys::Down){direction=1;++target;}
            else if(e->KeyCode==Keys::Home){direction=1;target=0;}
            else if(e->KeyCode==Keys::End){direction=-1;target=Items->Count-1;}
            else if(e->KeyCode==Keys::PageUp){direction=-1;target=Math::Max(0,target-Math::Max(1,ClientSize.Height/Math::Max(1,ItemHeight)));}
            else if(e->KeyCode==Keys::PageDown){direction=1;target=Math::Min(Items->Count-1,target+Math::Max(1,ClientSize.Height/Math::Max(1,ItemHeight)));}
            if(direction!=0){while(target>=0&&target<Items->Count&&IsSection(target))target+=direction;if(target>=0&&target<Items->Count)SelectedIndex=target;e->Handled=true;e->SuppressKeyPress=true;}
            ListBox::OnKeyDown(e);
        }
        virtual void WndProc(Message% m) override{
            if(m.Msg==0x201||m.Msg==0x203||(m.Msg==0x200&&Capture)){
                long long position=m.LParam.ToInt64();int index=IndexFromPoint(Point((short)(position&65535),(short)((position>>16)&65535)));
                if(IsSection(index)){m.Result=IntPtr::Zero;return;}
            }
            OdysseyListBox::WndProc(m);
        }
    private:
        int lastSelection_;bool selecting_;
        bool IsSection(int index){return index>=0&&index<Items->Count&&SectionTitles!=nullptr&&SectionTitles->Contains(safe_cast<String^>(Items[index]));}
    };
    ref class SettingsColorSwatch sealed : OdysseyButton {
    public:
        property Color Swatch;
    protected:
        virtual void OnPaint(PaintEventArgs^ e) override{
            e->Graphics->Clear(Parent==nullptr?OdysseyThemeManager::Palette->Panel:Parent->BackColor);
            auto bounds=Drawing::Rectangle::Inflate(ClientRectangle,-2,-2);
            e->Graphics->FillRectangle(OdysseyDrawing::Brush(Swatch),bounds);
            e->Graphics->DrawRectangle(OdysseyDrawing::Pen(Focused?OdysseyThemeManager::Palette->Focus:OdysseyThemeManager::Palette->Border),Drawing::Rectangle(bounds.X,bounds.Y,Math::Max(0,bounds.Width-1),Math::Max(0,bounds.Height-1)));
        }
    };
    ref class SettingsTablePage sealed : OdysseyTableLayoutPanel {
    public:
        SettingsTablePage(){pending_=gcnew System::Collections::Generic::List<Control^>();}
        void AddRowControl(Control^ control,int column,int row){SetColumn(control,column);SetRow(control,row);pending_->Add(control);}
        void CompleteRows(){auto rows=pending_->ToArray();pending_->Clear();Controls->AddRange(rows);}
    private:
        System::Collections::Generic::List<Control^>^ pending_;
    };
    // A palette row has two fixed-width editors. Avoid nested AutoSize flow
    // measurement inside the large table on every font, colour and text update.
    ref class SettingsColorRow sealed : OdysseyPanel {
    public:
        SettingsColorRow(){AutoSize=true;Margin=System::Windows::Forms::Padding(0);Padding=System::Windows::Forms::Padding(0);}
        virtual Drawing::Size GetPreferredSize(Drawing::Size) override {
            int height=Font->Height;
            for each(Control^ child in Controls)height=Math::Max(height,child->Height+child->Margin.Vertical);
            return Drawing::Size(OdysseyThemeManager::Scale(this,162),height);
        }
    protected:
        virtual void OnLayout(LayoutEventArgs^ e) override {
            OdysseyPanel::OnLayout(e);int x=0;
            for each(Control^ child in Controls){x+=child->Margin.Left;auto point=Point(x,Math::Max(child->Margin.Top,(ClientSize.Height-child->Height)/2));if(child->Location!=point)child->Location=point;x+=child->Width+child->Margin.Right;}
        }
    };
    namespace {
        TableLayoutPanel^ SettingsPage(String^ title) {
            auto page=gcnew SettingsTablePage();page->Font=OdysseyThemeManager::Font;page->Size=Drawing::Size(680,500);page->Dock=DockStyle::Fill;page->AutoScroll=true;page->Padding=Padding(16);page->ColumnCount=3;
            page->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Absolute,150));page->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Percent,100));page->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Absolute,100));
            auto heading=gcnew Label();heading->Text=title;heading->Dock=DockStyle::Fill;heading->TextAlign=ContentAlignment::MiddleLeft;page->RowStyles->Add(gcnew RowStyle(SizeType::Absolute,40));page->Controls->Add(heading,0,0);page->SetColumnSpan(heading,3);return page;
        }
        void SettingRow(TableLayoutPanel^ page,int row,String^ label,Control^ editor){
            page->RowStyles->Add(gcnew RowStyle(SizeType::AutoSize));auto caption=gcnew Label();caption->Font=page->Font;caption->Text=label;caption->Anchor=AnchorStyles::Left;caption->AutoSize=true;caption->MaximumSize=Drawing::Size(OdysseyThemeManager::Scale(page,144),0);editor->AccessibleName=label;editor->Margin=Padding(3,5,3,5);
            if(dynamic_cast<ComboBox^>(editor)!=nullptr||dynamic_cast<NumericUpDown^>(editor)!=nullptr){editor->Dock=DockStyle::None;editor->Anchor=AnchorStyles::Left;editor->Width=OdysseyThemeManager::Scale(page,dynamic_cast<NumericUpDown^>(editor)!=nullptr?100:200);}
            else editor->Dock=DockStyle::Fill;
            // Prepare complete rows off the live table, then attach the collection
            // once. Adding each of the palette's editors separately repeatedly
            // measured every preceding row during construction.
            OdysseyThemeManager::Apply(editor);
            auto settings=safe_cast<SettingsTablePage^>(page);settings->AddRowControl(caption,0,row);settings->AddRowControl(editor,1,row);
        }
        ComboBox^ Choice(){auto c=gcnew OdysseyLipSync::UI::OdysseyComboBox();c->DropDownStyle=ComboBoxStyle::DropDownList;return c;}
        void SettingsSection(TableLayoutPanel^ page,int row,String^ title){auto caption=gcnew Label();caption->Text=title;caption->Dock=DockStyle::Fill;caption->TextAlign=ContentAlignment::MiddleLeft;page->RowStyles->Add(gcnew RowStyle(SizeType::Absolute,36));page->Controls->Add(caption,0,row);page->SetColumnSpan(caption,3);}
        bool ThemeHex(String^ text,Color% color){int value=0;if(text==nullptr)return false;text=text->Trim();if(text->StartsWith("#"))text=text->Substring(1);if(text->Length!=6||!Int32::TryParse(text,System::Globalization::NumberStyles::HexNumber,System::Globalization::CultureInfo::InvariantCulture,value))return false;color=Color::FromArgb((value>>16)&255,(value>>8)&255,value&255);return true;}
        String^ ColorHex(Color color){return String::Format("#{0:X2}{1:X2}{2:X2}",color.R,color.G,color.B);}
        bool BuiltInTheme(String^ name){return String::Equals(name,"Light",StringComparison::OrdinalIgnoreCase)||String::Equals(name,"Dark",StringComparison::OrdinalIgnoreCase)||String::Equals(name,"Slate",StringComparison::OrdinalIgnoreCase);}
    }
    ApplicationSettingsForm::ApplicationSettingsForm(Application::DocumentSession^ session,Unreal::PreviewSettings^ settings)
    {
        originalTheme_=OdysseyThemeManager::Preset;originalPalette_=OdysseyThemeManager::CaptureTheme();originalControls_=OdysseyControlSettings::Current;
        session_=session;settings_=settings->Copy();settingsProject_=session_->Project;originalFrameRate_=session_->Project->FramesPerSecond;
        Text="Application Settings";ownedIcon_=SdkBranding::CreateIcon(OdysseyBrandAsset::LipSyncIcon);Icon=ownedIcon_;Size=Drawing::Size(960,660);MinimumSize=Drawing::Size(760,520);
        StartPosition=FormStartPosition::CenterParent;AutoScaleMode=System::Windows::Forms::AutoScaleMode::Dpi;
        auto layout=gcnew OdysseyLipSync::UI::OdysseyTableLayoutPanel();layout->Dock=DockStyle::Fill;layout->ColumnCount=2;layout->RowCount=2;
        layout->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Absolute,230));layout->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Percent,100));
        layout->RowStyles->Add(gcnew RowStyle(SizeType::Percent,100));layout->RowStyles->Add(gcnew RowStyle(SizeType::Absolute,76));
        groups_=gcnew SettingsNavigationList();groups_->Dock=DockStyle::Fill;groups_->BorderStyle=BorderStyle::None;groups_->IntegralHeight=false;
        groups_->AccessibleName="Settings groups";groups_->DrawMode=DrawMode::OwnerDrawFixed;groups_->ItemHeight=OdysseyThemeManager::Scale(this,36);
        groups_->SelectedIndexChanged+=gcnew EventHandler(this,&ApplicationSettingsForm::GroupChanged);
        groups_->DrawItem+=gcnew DrawItemEventHandler(this,&ApplicationSettingsForm::DrawGroup);
        groupFont_=gcnew Drawing::Font(OdysseyThemeManager::Font,FontStyle::Bold);
        auto groupsHost=OdysseyScrollHost::Wrap(groups_);layout->Controls->Add(groupsHost,0,0);layout->SetRowSpan(groupsHost,2);
        content_=gcnew OdysseyLipSync::UI::OdysseyPanel();content_->Dock=DockStyle::Fill;layout->Controls->Add(content_,1,0);
        pages_=gcnew System::Collections::Generic::Dictionary<String^,Control^>();navigation_=gcnew System::Collections::Generic::Dictionary<String^,String^>();sections_=gcnew System::Collections::Generic::HashSet<String^>();
        safe_cast<SettingsNavigationList^>(groups_)->SectionTitles=sections_;
        String^ application="Application Settings";String^ appearanceGroup="Appearance Settings";
        String^ unrealGroup="Unreal Engine";String^ lipsync="LipSync Settings";

        auto paths=SettingsPage("Application paths");
        auto locations=gcnew array<String^>{AppDomain::CurrentDomain->BaseDirectory,Path::Combine(Environment::GetFolderPath(Environment::SpecialFolder::LocalApplicationData),"OdysseyLipSync"),String::IsNullOrEmpty(session_->FilePath)?"No project saved or opened":Path::GetDirectoryName(session_->FilePath)};
        auto pathLabels=gcnew array<String^>{"Application folder","User settings","Current document"};
        for(int i=0;i<locations->Length;++i){auto field=gcnew OdysseyLipSync::UI::OdysseyTextBox();field->ReadOnly=true;field->Text=locations[i];SettingRow(paths,i+1,pathLabels[i],field);}
        auto pathNote=gcnew Label();pathNote->Text="These locations follow the application installation and the current document. Choose a project location when creating or saving a project. Unreal paths are managed under Unreal Engine.";
        pathNote->Dock=DockStyle::Fill;paths->Controls->Add(pathNote,0,4);paths->SetColumnSpan(pathNote,3);paths->RowStyles->Add(gcnew RowStyle(SizeType::Absolute,90));
        pages_["Paths"]=paths;AddPageNode(application,"Paths","Paths");

        auto appearance=BuildThemePage();
        pages_["Theme and Colour Palette"]=appearance;AddPageNode(appearanceGroup,"Theme and Colour Palette","Theme and Colour Palette");
        auto controls=SettingsPage("Control Customisations / Panel headers");auto preferences=OdysseyControlSettings::Current;
        geometryFields_=gcnew System::Collections::Generic::Dictionary<String^,NumericUpDown^>();
        showPanelIcons_=gcnew OdysseyLipSync::UI::OdysseyCheckBox();showPanelIcons_->Text="Show title icons";showPanelIcons_->Checked=preferences->ShowPanelIcons;
        showPanelMenus_=gcnew OdysseyLipSync::UI::OdysseyCheckBox();showPanelMenus_->Text="Show options menus (⋮)";showPanelMenus_->Checked=preferences->ShowPanelMenus;
        showPanelClose_=gcnew OdysseyLipSync::UI::OdysseyCheckBox();showPanelClose_->Text="Show hide buttons (attached panels)";showPanelClose_->Checked=preferences->ShowPanelCloseButtons;
        SettingRow(controls,1,"Title icons",showPanelIcons_);SettingRow(controls,2,"Options menus",showPanelMenus_);SettingRow(controls,3,"Hide buttons",showPanelClose_);
        showPanelMaximize_=gcnew OdysseyCheckBox();showPanelMaximize_->Text="Show maximize / restore buttons";showPanelMaximize_->Checked=preferences->ShowPanelMaximizeButtons;SettingRow(controls,4,"Maximize buttons",showPanelMaximize_);
        titleAlignment_=Choice();iconAlignment_=Choice();
        for each(auto choice in gcnew array<ComboBox^>{titleAlignment_,iconAlignment_})choice->Items->AddRange(gcnew array<String^>{"Left","Center","Right"});
        titleAlignment_->SelectedItem=preferences->TitleAlignment;iconAlignment_->SelectedItem=preferences->IconAlignment;
        SettingRow(controls,5,"Title position",titleAlignment_);SettingRow(controls,6,"Icon position",iconAlignment_);
        titleHeight_=gcnew OdysseyLipSync::UI::OdysseyNumericUpDown();iconWidth_=gcnew OdysseyLipSync::UI::OdysseyNumericUpDown();iconHeight_=gcnew OdysseyLipSync::UI::OdysseyNumericUpDown();headerPadding_=gcnew OdysseyLipSync::UI::OdysseyNumericUpDown();headerMargin_=gcnew OdysseyLipSync::UI::OdysseyNumericUpDown();
        auto metrics=gcnew array<NumericUpDown^>{titleHeight_,iconWidth_,iconHeight_,headerPadding_,headerMargin_};
        auto metricNames=gcnew array<String^>{"Title height (px)","Icon width (px)","Icon height (px)","Padding (px)","Margin (px)"};
        auto values=gcnew array<int>{preferences->TitleHeight,preferences->IconWidth,preferences->IconHeight,preferences->HeaderPadding,preferences->HeaderMargin};
        auto minimums=gcnew array<int>{24,8,8,0,0};auto maximums=gcnew array<int>{96,64,64,24,16};
        auto propertyNames=gcnew array<String^>{"TitleHeight","IconWidth","IconHeight","HeaderPadding","HeaderMargin"};
        for(int i=0;i<metrics->Length;++i){metrics[i]->Minimum=minimums[i];metrics[i]->Maximum=maximums[i];metrics[i]->Value=values[i];SettingRow(controls,7+i,metricNames[i],metrics[i]);geometryFields_[propertyNames[i]]=metrics[i];}
        auto extraNames=gcnew array<String^>{"HeaderInset","HeaderButtonPadding","ToolbarButtonSize","ToolbarIconSize","ToolbarHeight","ToolbarPadding","RibbonButtonHeight","RibbonIconSize","RibbonPadding","TabHeight","TabPaddingX","TabPaddingY","ContentInset","CommandRowHeight","CommandPadding","ButtonHeight","FieldHeight","RowHeight","ScrollBarWidth","SplitterWidth"};
        auto extraLabels=gcnew array<String^>{"Header inset (px)","Header button padding (px)","Toolbar button size (px)","Toolbar icon size (px)","Toolbar height (px)","Toolbar padding (px)","Ribbon button height (px)","Ribbon icon size (px)","Ribbon padding (px)","Tab height (px)","Tab horizontal padding (px)","Tab vertical padding (px)","Content inset (px)","Command row height (px)","Command padding (px)","Button height (px)","Field height (px)","Row height (px)","Scrollbar width (px)","Splitter width (px)"};
        auto extraMinimums=gcnew array<int>{0,0,16,8,20,0,32,8,0,18,0,0,0,24,0,20,20,16,10,3};
        auto extraMaximums=gcnew array<int>{24,24,72,64,120,24,100,64,24,72,40,24,24,100,24,72,64,72,40,24};
        int controlRow=12;
        for(int i=0;i<extraNames->Length;++i){
            if(i==2)SettingsSection(controls,controlRow++,"Toolbars and command ribbons");
            else if(i==9)SettingsSection(controls,controlRow++,"Tabs and content");
            else if(i==13)SettingsSection(controls,controlRow++,"Controls and scrolling");
            auto metric=gcnew OdysseyLipSync::UI::OdysseyNumericUpDown();metric->Minimum=extraMinimums[i];metric->Maximum=extraMaximums[i];metric->Value=safe_cast<int>(OdysseyControlPreferences::typeid->GetProperty(extraNames[i])->GetValue(preferences,nullptr));geometryFields_[extraNames[i]]=metric;SettingRow(controls,controlRow++,extraLabels[i],metric);
        }
        SettingsSection(controls,controlRow++,"Section transitions");
        auto transition=gcnew OdysseyNumericUpDown();transition->Minimum=0;transition->Maximum=5000;transition->Increment=25;
        transition->Value=preferences->SectionTransitionMs;transition->AccessibleName="Dropdown transition time in milliseconds";
        geometryFields_["SectionTransitionMs"]=transition;SettingRow(controls,controlRow++,"Dropdown transition (ms)",transition);
        auto transitionNote=gcnew Label();transitionNote->Text="Speech and facial section dropdowns. 250 ms = 0.25 seconds. Set 0 for instant opening and closing.";
        transitionNote->Dock=DockStyle::Fill;controls->Controls->Add(transitionNote,0,controlRow++);controls->SetColumnSpan(transitionNote,3);controls->RowStyles->Add(gcnew RowStyle(SizeType::Absolute,56));
        auto controlNote=gcnew Label();controlNote->Text="Live preview. Heights expand to fit the icon and padding. Pixel dimensions scale with display DPI. Use the Window menu to show hidden panels.";
        controlNote->Dock=DockStyle::Fill;controls->Controls->Add(controlNote,0,controlRow);controls->SetColumnSpan(controlNote,3);controls->RowStyles->Add(gcnew RowStyle(SizeType::Absolute,80));
        pages_["Control Customisations"]=controls;AddPageNode(appearanceGroup,"Control Customisations","Control Customisations");

        editor_=gcnew OdysseyLipSync::UI::OdysseyTextBox();project_=gcnew OdysseyLipSync::UI::OdysseyTextBox();mesh_=gcnew OdysseyLipSync::UI::OdysseyTextBox();editor_->Text=settings_->Editor;project_->Text=settings_->Project;mesh_->Text=settings_->Mesh;
        auto engine=SettingsPage("Unreal Engine / Engine Settings");SettingRow(engine,1,"Face mesh asset",mesh_);
        auto engineNote=gcnew Label();engineNote->Text="OdysseyDNA uses this Unreal face mesh object path. The preview opens the configured project or connects to its existing Unreal session. Set the executable and project under Engine Paths.";
        engineNote->Dock=DockStyle::Fill;engine->Controls->Add(engineNote,0,2);engine->SetColumnSpan(engineNote,3);engine->RowStyles->Add(gcnew RowStyle(SizeType::Absolute,110));pages_["Engine Settings"]=engine;AddPageNode(unrealGroup,"Engine Settings","Engine Settings");
        auto unreal=SettingsPage("Unreal Engine / Engine Paths");auto fields=gcnew array<TextBox^>{editor_,project_};auto labels=gcnew array<String^>{"Unreal editor","Preview project"};
        for(int i=0;i<2;++i){SettingRow(unreal,i+1,labels[i],fields[i]);auto browse=gcnew OdysseyButton();browse->Text="Browse…";browse->Dock=DockStyle::Fill;browse->Tag=fields[i];browse->Click+=gcnew EventHandler(this,&ApplicationSettingsForm::Browse);unreal->Controls->Add(browse,2,i+1);}
        pages_["Engine Paths"]=unreal;AddPageNode(unrealGroup,"Engine Paths","Engine Paths");
        auto plugin=SettingsPage("Unreal Engine / Plugin Management");pluginProject_=gcnew Label();pluginProject_->AutoEllipsis=true;pluginProject_->Text=project_->Text;SettingRow(plugin,1,"Preview project",pluginProject_);
        pluginPackage_=gcnew OdysseyLipSync::UI::OdysseyTextBox();pluginPackage_->ReadOnly=true;SettingRow(plugin,2,"Built plugin package",pluginPackage_);
        browsePackage_=gcnew OdysseyButton();browsePackage_->Text="Browse…";browsePackage_->Dock=DockStyle::Fill;browsePackage_->Click+=gcnew EventHandler(this,&ApplicationSettingsForm::BrowsePackage);plugin->Controls->Add(browsePackage_,2,2);
        installPlugin_=gcnew OdysseyButton();installPlugin_->Text="Install Odyssey SDK plugin";installPlugin_->Enabled=false;installPlugin_->AutoSize=true;installPlugin_->Click+=gcnew EventHandler(this,&ApplicationSettingsForm::InstallPlugin);SettingRow(plugin,3,"Project plugin",installPlugin_);
        pluginStatus_=gcnew Label();pluginStatus_->Text="Checking plugin installation…";pluginStatus_->Dock=DockStyle::Fill;plugin->Controls->Add(pluginStatus_,0,4);plugin->SetColumnSpan(pluginStatus_,3);plugin->RowStyles->Add(gcnew RowStyle(SizeType::Absolute,60));
        auto note=gcnew Label();note->Text="Install copies a built plugin into the preview project's Plugins folder immediately. Enable Odyssey SDK in Unreal's Plugins window and restart Unreal after installation. Change the destination under Engine Paths.";
        note->Dock=DockStyle::Fill;plugin->Controls->Add(note,0,5);plugin->SetColumnSpan(note,3);plugin->RowStyles->Add(gcnew RowStyle(SizeType::Absolute,100));pages_["Plugin Management"]=plugin;AddPageNode(unrealGroup,"Plugin Management","Plugin Management");
        AddPageNode(unrealGroup,"RigLogic Bindings","Bindings");

        auto rates=SettingsPage("LipSync / Frame Rate");frameRate_=Choice();frameRate_->Items->AddRange(gcnew array<String^>{"30","60"});frameRate_->SelectedItem=originalFrameRate_.ToString();SettingRow(rates,1,"Animation FPS",frameRate_);
        previewRate_=Choice();previewRate_->Items->AddRange(gcnew array<String^>{"30","60"});previewRate_->SelectedItem=session_->PreviewFramesPerSecond.ToString();SettingRow(rates,2,"Preview update FPS",previewRate_);
        auto rateNote=gcnew Label();rateNote->Text="Animation FPS updates the current project's generation settings. Regenerate animation to bake the new rate into existing curves. Preview update FPS controls this session's desktop and Unreal update cadence.";
        rateNote->Dock=DockStyle::Fill;rates->Controls->Add(rateNote,0,3);rates->SetColumnSpan(rateNote,3);rates->RowStyles->Add(gcnew RowStyle(SizeType::Absolute,110));pages_["Frame Rate"]=rates;AddPageNode(lipsync,"Frame Rate","Frame Rate");
        auto desktop=SettingsPage("Desktop character preview");dna_=gcnew OdysseyLipSync::UI::OdysseyTextBox();dna_->ReadOnly=true;dna_->Text=preferences->PreviewDnaPath;SettingRow(desktop,1,"Local head DNA",dna_);
        importDna_=gcnew OdysseyButton();importDna_->Text="Import…";importDna_->Dock=DockStyle::Fill;importDna_->Click+=gcnew EventHandler(this,&ApplicationSettingsForm::ImportDna);desktop->Controls->Add(importDna_,2,1);
        auto defaultDna=gcnew OdysseyButton();defaultDna->Text="Use bundled MetaHuman template";defaultDna->AutoSize=true;defaultDna->Click+=gcnew EventHandler(this,&ApplicationSettingsForm::DefaultDna);SettingRow(desktop,2,"Default mesh",defaultDna);
        auto dnaNote=gcnew Label();dnaNote->Text="Preview facial animation using a local copy of your character's head DNA. Import checks the file and adds it to your Characters library. Unreal does not need to be installed or running.\r\n\r\nLeave the path empty to use the bundled MetaHuman template. For a precise match to your character, import its fully rigged head DNA. The preview shows the mesh and animation; hair and textures are not included.\r\n\r\nMiddle drag: pan. Ctrl + left drag: orbit. Ctrl + wheel: field of view. The topology button switches between shaded and shaded-with-wire views.";
        dnaNote->Dock=DockStyle::Fill;desktop->Controls->Add(dnaNote,0,3);desktop->SetColumnSpan(dnaNote,3);desktop->RowStyles->Add(gcnew RowStyle(SizeType::Absolute,260));pages_["Character Preview"]=desktop;AddPageNode(lipsync,"Character Preview","Character Preview");
        dnaWorker_=gcnew BackgroundWorker();dnaWorker_->DoWork+=gcnew DoWorkEventHandler(this,&ApplicationSettingsForm::DnaWork);dnaWorker_->RunWorkerCompleted+=gcnew RunWorkerCompletedEventHandler(this,&ApplicationSettingsForm::DnaReady);
        dna_->TextChanged+=gcnew EventHandler(this,&ApplicationSettingsForm::PreviewGraphics);
        BuildRigPage();AddPageNode(lipsync,"Character Rig","Character Rig");navigation_["Bindings"]="Bindings";
        for each(auto key in gcnew System::Collections::Generic::List<String^>(pages_->Keys)){auto page=pages_[key];auto table=dynamic_cast<SettingsTablePage^>(page);if(table!=nullptr)table->CompleteRows();auto scrollable=dynamic_cast<ScrollableControl^>(page);if(scrollable!=nullptr&&scrollable->AutoScroll)page=OdysseyScrollHost::Wrap(page);pages_[key]=page;page->Visible=false;content_->Controls->Add(page);}
        auto footer=gcnew OdysseyLipSync::UI::OdysseyPanel();footer->Dock=DockStyle::Fill;error_=gcnew Label();error_->Dock=DockStyle::Fill;error_->Text=settings_->LoadWarning;footer->Controls->Add(error_);
        auto actions=gcnew OdysseyLipSync::UI::OdysseyFlowLayoutPanel();actions->Dock=DockStyle::Bottom;actions->Height=40;actions->Padding=System::Windows::Forms::Padding(4);actions->FlowDirection=FlowDirection::RightToLeft;
        auto cancel=gcnew OdysseyButton();cancel->Text="Cancel";cancel->DialogResult=System::Windows::Forms::DialogResult::Cancel;cancel->Click+=gcnew EventHandler(this,&ApplicationSettingsForm::CancelSettings);actions->Controls->Add(cancel);CancelButton=cancel;
        auto save=gcnew OdysseyButton();save->Text="Save";save->Click+=gcnew EventHandler(this,&ApplicationSettingsForm::Save);actions->Controls->Add(save);AcceptButton=save;footer->Controls->Add(actions);layout->Controls->Add(footer,1,1);Controls->Add(layout);
        OdysseyThemeManager::Apply(this);error_->ForeColor=OdysseyThemeManager::Palette->Error;ShowGroup("Theme and Colour Palette");PerformLayout();
        pluginWorker_=gcnew BackgroundWorker();pluginWorker_->DoWork+=gcnew DoWorkEventHandler(this,&ApplicationSettingsForm::PluginWork);pluginWorker_->RunWorkerCompleted+=gcnew RunWorkerCompletedEventHandler(this,&ApplicationSettingsForm::PluginReady);
        pluginProbe_=gcnew Timer();pluginProbe_->Interval=300;pluginProbe_->Tick+=gcnew EventHandler(this,&ApplicationSettingsForm::ProbePlugin);
        theme_->SelectedIndexChanged+=gcnew EventHandler(this,&ApplicationSettingsForm::ThemeChanged);
        for each(auto choice in gcnew array<ComboBox^>{titleAlignment_,iconAlignment_})choice->SelectedIndexChanged+=gcnew EventHandler(this,&ApplicationSettingsForm::PreviewGraphics);
        for each(auto metric in geometryFields_->Values)metric->ValueChanged+=gcnew EventHandler(this,&ApplicationSettingsForm::PreviewGraphics);
        for each(auto toggle in gcnew array<CheckBox^>{showPanelIcons_,showPanelMenus_,showPanelClose_,showPanelMaximize_})toggle->CheckedChanged+=gcnew EventHandler(this,&ApplicationSettingsForm::PreviewGraphics);
        graphicsReady_=true;
        project_->TextChanged+=gcnew EventHandler(this,&ApplicationSettingsForm::QueuePluginProbe);FormClosing+=gcnew FormClosingEventHandler(this,&ApplicationSettingsForm::SettingsClosing);QueuePluginProbe(nullptr,EventArgs::Empty);
    }
    TableLayoutPanel^ ApplicationSettingsForm::BuildThemePage()
    {
        auto page=SettingsPage("Theme and Colour Palette");
        themeDrafts_=gcnew System::Collections::Generic::Dictionary<String^,OdysseyThemeDefinition^>(StringComparer::OrdinalIgnoreCase);
        colorFields_=gcnew System::Collections::Generic::Dictionary<String^,TextBox^>();colorSwatches_=gcnew System::Collections::Generic::Dictionary<String^,Control^>();
        theme_=Choice();theme_->Items->AddRange(OdysseyThemeManager::ThemeNames());SettingRow(page,1,"Theme",theme_);
        themeName_=gcnew OdysseyTextBox();SettingRow(page,2,"Theme name",themeName_);themeName_->Dock=DockStyle::None;themeName_->Anchor=AnchorStyles::Left;themeName_->Width=200;themeName_->MaxLength=80;themeName_->Leave+=gcnew EventHandler(this,&ApplicationSettingsForm::ThemeNameChanged);
        baseTheme_=Choice();baseTheme_->Items->AddRange(gcnew array<String^>{"Light","Dark"});SettingRow(page,3,"New theme base",baseTheme_);
        auto create=gcnew OdysseyButton();create->Text="New theme";create->Dock=DockStyle::Fill;create->Click+=gcnew EventHandler(this,&ApplicationSettingsForm::NewTheme);page->Controls->Add(create,2,3);
        auto files=gcnew OdysseyFlowLayoutPanel();files->Dock=DockStyle::Fill;files->WrapContents=false;files->Margin=System::Windows::Forms::Padding(0);
        for each(String^ action in gcnew array<String^>{"Import theme…","Export theme…"}){auto button=gcnew OdysseyButton();button->Text=action;button->AutoSize=true;button->Tag=action->StartsWith("Import")?"import":"export";button->Click+=gcnew EventHandler(this,&ApplicationSettingsForm::ThemeFile);files->Controls->Add(button);}
        page->RowStyles->Add(gcnew RowStyle(SizeType::Absolute,40));page->Controls->Add(files,1,4);page->SetColumnSpan(files,2);
        auto note=gcnew Label();note->Text="Choose a swatch or enter a hex colour to preview changes. New theme clones the selected Light or Dark base. Save stores your theme; Cancel, Escape and closing restore the complete previous palette. Imported themes remain a draft until Save.";note->Dock=DockStyle::Fill;page->RowStyles->Add(gcnew RowStyle(SizeType::Absolute,84));page->Controls->Add(note,0,5);page->SetColumnSpan(note,3);
        SettingsSection(page,6,"Palette colours");
        auto names=gcnew System::Collections::Generic::List<String^>(originalPalette_->Colors->Keys);names->Sort(StringComparer::Ordinal);
        int row=7;
        for each(String^ name in names){
            auto cell=gcnew SettingsColorRow();cell->Font=page->Font;
            auto swatch=gcnew SettingsColorSwatch();swatch->Tag=name;swatch->Size=Drawing::Size(44,28);swatch->AccessibleName="Choose "+name+" colour";swatch->Click+=gcnew EventHandler(this,&ApplicationSettingsForm::PickThemeColor);cell->Controls->Add(swatch);colorSwatches_[name]=swatch;
            auto value=gcnew OdysseyTextBox();value->Tag=name;value->Width=106;value->MaxLength=7;value->AccessibleName=name+" hex colour";value->TextChanged+=gcnew EventHandler(this,&ApplicationSettingsForm::ThemeColorChanged);cell->Controls->Add(value);colorFields_[name]=value;
            String^ label=System::Text::RegularExpressions::Regex::Replace(name,"([a-z])([A-Z])","$1 $2");SettingRow(page,row++,label,cell);
        }
        LoadThemeDraft(originalPalette_,false);return page;
    }
    void ApplicationSettingsForm::LoadThemeDraft(OdysseyThemeDefinition^ definition,bool preview)
    {
        // Imported documents may specify only overrides. Expand their declared
        // base before filling editors, so omitted roles never inherit stale UI.
        OdysseyThemeManager::ApplyTheme(definition);auto complete=OdysseyThemeManager::CaptureTheme();
        bindingTheme_=true;
        try{
            draftTheme_=complete;loadedThemeName_=draftTheme_->Name;themeDrafts_[draftTheme_->Name]=draftTheme_->Copy();
            if(!theme_->Items->Contains(draftTheme_->Name))theme_->Items->Add(draftTheme_->Name);
            theme_->SelectedItem=draftTheme_->Name;themeName_->Text=draftTheme_->Name;baseTheme_->SelectedItem=draftTheme_->BasePreset;
            for each(auto pair in colorFields_){Color color;if(!draftTheme_->Colors->ContainsKey(pair.Key)||!ThemeHex(draftTheme_->Colors[pair.Key],color))continue;pair.Value->Text=ColorHex(color);safe_cast<SettingsColorSwatch^>(colorSwatches_[pair.Key])->Swatch=color;colorSwatches_[pair.Key]->Invalidate();}
        }finally{bindingTheme_=false;}
        if(preview)PreviewTheme();
    }
    OdysseyThemeDefinition^ ApplicationSettingsForm::ReadThemeDraft()
    {
        auto result=draftTheme_->Copy();result->Name=themeName_->Text->Trim();
        if(String::IsNullOrWhiteSpace(result->Name)||result->Name->Length>80)throw gcnew FormatException("Enter a theme name between 1 and 80 characters.");
        for each(wchar_t character in result->Name)if(Char::IsControl(character))throw gcnew FormatException("Theme names cannot contain control characters.");
        if(BuiltInTheme(result->Name)&&!String::Equals(result->Name,draftTheme_->Name,StringComparison::OrdinalIgnoreCase))throw gcnew InvalidOperationException("Choose a new theme name; Light and Dark are built-in themes.");
        for each(auto pair in colorFields_){Color color;if(!ThemeHex(pair.Value->Text,color))throw gcnew FormatException("Enter a six-digit hex colour for "+pair.Key+", for example #17384A.");result->Colors[pair.Key]=ColorHex(color);}
        return result;
    }
    String^ ApplicationSettingsForm::NewThemeName(String^ baseName)
    {
        auto names=gcnew System::Collections::Generic::HashSet<String^>(OdysseyThemeManager::ThemeNames(),StringComparer::OrdinalIgnoreCase);for each(String^ name in themeDrafts_->Keys)names->Add(name);
        String^ stem=baseName+" Custom";String^ candidate=stem;int suffix=2;while(names->Contains(candidate))candidate=String::Format("{0} {1}",stem,suffix++);return candidate;
    }
    void ApplicationSettingsForm::PreviewTheme()
    {
        auto theme=ReadThemeDraft();OdysseyThemeManager::ApplyTheme(theme);draftTheme_=theme;
        themeDrafts_[theme->Name]=theme->Copy();bindingTheme_=true;try{if(!theme_->Items->Contains(theme->Name))theme_->Items->Add(theme->Name);theme_->SelectedItem=theme->Name;}finally{bindingTheme_=false;}
        bool appliedSettings=false;
        for each(Form^ form in System::Windows::Forms::Application::OpenForms)if(!form->IsDisposed){OdysseyThemeManager::Apply(form);if(Object::ReferenceEquals(form,this))appliedSettings=true;}
        if(!appliedSettings&&!IsDisposed)OdysseyThemeManager::Apply(this);
        if(error_!=nullptr){error_->ForeColor=OdysseyThemeManager::Palette->Error;error_->Text="";}
        for each(auto swatch in colorSwatches_->Values)swatch->Invalidate();
    }
    void ApplicationSettingsForm::ThemeChanged(Object^,EventArgs^)
    {
        if(bindingTheme_||!graphicsReady_||closing_||graphicsSaved_||graphicsRestored_||theme_->SelectedItem==nullptr)return;
        try{
            String^ name=safe_cast<String^>(theme_->SelectedItem);auto previous=ReadThemeDraft();themeDrafts_[previous->Name]=previous;OdysseyThemeDefinition^ next;
            if(!theme_->Items->Contains(previous->Name))theme_->Items->Add(previous->Name);
            if(!themeDrafts_->TryGetValue(name,next)){OdysseyThemeManager::SetPreset(name);next=OdysseyThemeManager::CaptureTheme();}
            LoadThemeDraft(next,true);
        }catch(Exception^ error){bindingTheme_=true;try{theme_->SelectedItem=draftTheme_->Name;}finally{bindingTheme_=false;}error_->Text=error->Message;}
    }
    void ApplicationSettingsForm::ThemeNameChanged(Object^,EventArgs^)
    {
        if(bindingTheme_||!graphicsReady_||closing_||graphicsSaved_||graphicsRestored_||draftTheme_->Name==themeName_->Text->Trim())return;
        try{PreviewTheme();}catch(Exception^ error){error_->Text=error->Message;}
    }
    void ApplicationSettingsForm::NewTheme(Object^,EventArgs^)
    {
        try{String^ basis=safe_cast<String^>(baseTheme_->SelectedItem);String^ name=themeName_->Text->Trim();if(String::IsNullOrWhiteSpace(name)||BuiltInTheme(name)||name==loadedThemeName_)name=NewThemeName(basis);OdysseyThemeManager::SetPreset(basis);auto next=OdysseyThemeManager::CaptureTheme();next->Name=name;LoadThemeDraft(next,true);}
        catch(Exception^ error){error_->Text=error->Message;}
    }
    void ApplicationSettingsForm::ThemeColorChanged(Object^ sender,EventArgs^)
    {
        if(bindingTheme_||!graphicsReady_||closing_||graphicsSaved_||graphicsRestored_)return;auto field=safe_cast<TextBox^>(sender);Color color;
        if(!ThemeHex(field->Text,color)){error_->Text="Enter a six-digit hex colour, for example #17384A.";return;}
        try{
            if(BuiltInTheme(themeName_->Text->Trim()))themeName_->Text=NewThemeName(draftTheme_->BasePreset);
            safe_cast<SettingsColorSwatch^>(colorSwatches_[safe_cast<String^>(field->Tag)])->Swatch=color;
            PreviewTheme();
        }catch(Exception^ error){error_->Text=error->Message;}
    }
    void ApplicationSettingsForm::PickThemeColor(Object^ sender,EventArgs^)
    {
        String^ name=safe_cast<String^>(safe_cast<Control^>(sender)->Tag);auto dialog=gcnew ColorDialog();
        try{Color color;if(ThemeHex(colorFields_[name]->Text,color))dialog->Color=color;dialog->FullOpen=true;dialog->SolidColorOnly=true;if(dialog->ShowDialog(this)==System::Windows::Forms::DialogResult::OK)colorFields_[name]->Text=ColorHex(dialog->Color);}
        finally{delete dialog;}
    }
    void ApplicationSettingsForm::ThemeFile(Object^ sender,EventArgs^)
    {
        bool importing=safe_cast<String^>(safe_cast<Control^>(sender)->Tag)=="import";FileDialog^ dialog=importing?safe_cast<FileDialog^>(gcnew OpenFileDialog()):safe_cast<FileDialog^>(gcnew SaveFileDialog());
        try{dialog->Filter="Odyssey theme|*.odml";dialog->DefaultExt="odml";dialog->AddExtension=true;if(dialog->ShowDialog(this)!=System::Windows::Forms::DialogResult::OK)return;if(importing){auto previous=ReadThemeDraft();themeDrafts_[previous->Name]=previous;auto imported=OdysseyThemeManager::LoadTheme(dialog->FileName);if(BuiltInTheme(imported->Name))imported->Name=NewThemeName(imported->BasePreset);LoadThemeDraft(imported,true);}else{OdysseyThemeManager::SaveTheme(dialog->FileName,ReadThemeDraft());error_->Text="Theme exported.";}}
        catch(Exception^ error){error_->Text=error->Message;}finally{delete dialog;}
    }
    OdysseyControlPreferences^ ApplicationSettingsForm::ReadControls()
    {
        auto p=originalControls_->Copy();p->PreviewDnaPath=dna_->Text;p->ShowPanelIcons=showPanelIcons_->Checked;p->ShowPanelMenus=showPanelMenus_->Checked;p->ShowPanelCloseButtons=showPanelClose_->Checked;p->ShowPanelMaximizeButtons=showPanelMaximize_->Checked;
        p->TitleAlignment=safe_cast<String^>(titleAlignment_->SelectedItem);p->IconAlignment=safe_cast<String^>(iconAlignment_->SelectedItem);
        for each(auto pair in geometryFields_)OdysseyControlPreferences::typeid->GetProperty(pair.Key)->SetValue(p,Decimal::ToInt32(pair.Value->Value),nullptr);return p;
    }
    void ApplicationSettingsForm::ApplyGraphics(OdysseyThemeDefinition^ theme,OdysseyControlPreferences^ preferences)
    {
        auto previousRevision=OdysseyThemeManager::Revision;
        OdysseyThemeManager::ApplyTheme(theme);
        OdysseyControlSettings::Apply(preferences);
        if(previousRevision==OdysseyThemeManager::Revision)return;
        bool appliedSettings=false;
        for each(Form^ form in System::Windows::Forms::Application::OpenForms)if(!form->IsDisposed&&!(closing_&&Object::ReferenceEquals(form,this))){OdysseyThemeManager::Apply(form);if(Object::ReferenceEquals(form,this))appliedSettings=true;}
        if(!appliedSettings&&!IsDisposed&&!closing_)OdysseyThemeManager::Apply(this);
    }
    void ApplicationSettingsForm::PreviewGraphics(Object^,EventArgs^)
    {if(graphicsReady_&&!disposed_&&!closing_&&!graphicsSaved_&&!graphicsRestored_)OdysseyControlSettings::Apply(ReadControls());}
    void ApplicationSettingsForm::RestoreGraphics()
    {if(!graphicsReady_||graphicsSaved_||graphicsRestored_)return;graphicsRestored_=true;ApplyGraphics(originalPalette_,originalControls_);}
    void ApplicationSettingsForm::ImportDna(Object^,EventArgs^)
    {
        if(dnaWorker_->IsBusy)return;auto dialog=gcnew OpenFileDialog();
        try{dialog->Filter="MetaHuman head DNA|*.dna";if(dialog->ShowDialog(this)!=System::Windows::Forms::DialogResult::OK)return;importDna_->Enabled=false;error_->Text="Validating and copying local MetaHuman DNA…";OdysseyUiDispatcher::StartWorker(dnaWorker_,dialog->FileName);}finally{delete dialog;}
    }
    void ApplicationSettingsForm::DefaultDna(Object^,EventArgs^){dna_->Text="";}
    void ApplicationSettingsForm::DnaWork(Object^,DoWorkEventArgs^ e){e->Result=Rendering::MetaHumanModel::Import(safe_cast<String^>(e->Argument));}
    void ApplicationSettingsForm::DnaReady(Object^,RunWorkerCompletedEventArgs^ e)
    {
        if(disposed_){delete dnaWorker_;return;}
        if(IsHandleCreated&&InvokeRequired){BeginInvoke(gcnew RunWorkerCompletedEventHandler(this,&ApplicationSettingsForm::DnaReady),gcnew array<Object^>{nullptr,e});return;}
        importDna_->Enabled=true;if(e->Error!=nullptr){error_->Text=e->Error->Message;return;}dna_->Text=safe_cast<String^>(e->Result);error_->Text="Local DNA copied. Save remembers this preview character; Cancel restores the previous selection.";
    }
    void ApplicationSettingsForm::AddPageNode(String^ group,String^ title,String^ page)
    {if(sections_->Add(group)){groups_->Items->Add(group);navigation_[group]=page;}groups_->Items->Add(title);navigation_[title]=page;}
    ApplicationSettingsForm::~ApplicationSettingsForm()
    {
        if(disposed_)return;closing_=true;RestoreGraphics();disposed_=true;
        closing_=true;delete groupFont_;groupFont_=nullptr;delete pluginProbe_;if(pluginCancellation_!=nullptr)pluginCancellation_->Cancel();
        // Form.Icon may fall back to the owner's icon after Close disposes us.
        // Dispose only the icon this dialog created, including repeated disposal.
        if(ownedIcon_!=nullptr){Icon=nullptr;delete ownedIcon_;ownedIcon_=nullptr;}
        if(dnaWorker_!=nullptr&&!dnaWorker_->IsBusy)delete dnaWorker_;
        if(pluginWorker_!=nullptr&&!pluginWorker_->IsBusy){delete pluginWorker_;delete pluginCancellation_;}
    }
    void ApplicationSettingsForm::QueuePluginProbe(Object^,EventArgs^)
    {if(closing_||installingPlugin_)return;pluginProject_->Text=project_->Text;installPlugin_->Enabled=false;pluginProbe_->Stop();pluginProbe_->Start();}
    void ApplicationSettingsForm::ProbePlugin(Object^,EventArgs^)
    {
        pluginProbe_->Stop();if(closing_||installingPlugin_)return;
        if(pluginWorker_->IsBusy){probePending_=true;return;}
        probePending_=false;pluginStatus_->Text="Checking plugin installation…";
        OdysseyUiDispatcher::StartWorker(pluginWorker_,gcnew array<String^>{"probe",project_->Text,pluginPackage_->Text});
    }
    void ApplicationSettingsForm::BrowsePackage(Object^,EventArgs^)
    {
        auto dialog=gcnew FolderBrowserDialog();try{dialog->Description="Select the built Odyssey SDK plugin folder containing OdysseySDK.uplugin.";dialog->SelectedPath=pluginPackage_->Text;if(dialog->ShowDialog(this)==System::Windows::Forms::DialogResult::OK){pluginPackage_->Text=dialog->SelectedPath;QueuePluginProbe(nullptr,EventArgs::Empty);}}finally{delete dialog;}
    }
    void ApplicationSettingsForm::InstallPlugin(Object^,EventArgs^)
    {
        if(pluginWorker_->IsBusy||!installPlugin_->Enabled)return;
        pluginProbe_->Stop();probePending_=false;installingPlugin_=true;installPlugin_->Enabled=false;project_->Enabled=false;browsePackage_->Enabled=false;
        for each(String^ page in gcnew array<String^>{"Engine Paths","Engine Settings","Plugin Management"})pages_[page]->Enabled=false;
        delete pluginCancellation_;pluginCancellation_=gcnew System::Threading::CancellationTokenSource();pluginStatus_->Text="Installing Odyssey SDK plugin…";
        OdysseyUiDispatcher::StartWorker(pluginWorker_,gcnew array<String^>{"install",project_->Text,pluginPackage_->Text});
    }
    void ApplicationSettingsForm::PluginWork(Object^,DoWorkEventArgs^ e)
    {
        auto input=safe_cast<array<String^>^>(e->Argument);
        String^ package=String::IsNullOrWhiteSpace(input[2])?UnrealPluginInstaller::FindPackage(AppDomain::CurrentDomain->BaseDirectory):input[2];
        String^ destination=UnrealPluginInstaller::Destination(input[1]);
        bool existing=File::Exists(destination)||Directory::Exists(destination);
        String^ message;bool canInstall=false;
        if(input[0]=="install")
        {
            UnrealPluginInstaller::Install(input[1],package,pluginCancellation_->Token,nullptr);
            message="Installed. Enable Odyssey SDK in Unreal's Plugins window, then restart Unreal.";
        }
        else if(existing)
        {
            if(UnrealPluginInstaller::MissingPackageFiles(destination)->Length==0)message="Odyssey SDK is already installed in this project.";
            else message="An existing plugin folder is incomplete. It has been left untouched; repair it before installing.";
        }
        else if(String::IsNullOrWhiteSpace(package)||UnrealPluginInstaller::MissingPackageFiles(package)->Length!=0)message="No complete built plugin package found. Browse to a packaged Odyssey SDK plugin.";
        else {message="Odyssey SDK is not installed in this project.";canInstall=true;}
        e->Result=gcnew array<Object^>{input,package,message,canInstall};
    }
    void ApplicationSettingsForm::PluginReady(Object^,RunWorkerCompletedEventArgs^ e)
    {
        if(closing_){delete pluginWorker_;delete pluginCancellation_;return;}
        bool installed=installingPlugin_;installingPlugin_=false;project_->Enabled=true;browsePackage_->Enabled=true;
        for each(String^ page in gcnew array<String^>{"Engine Paths","Engine Settings","Plugin Management"})pages_[page]->Enabled=true;
        if(e->Error!=nullptr){pluginStatus_->Text=e->Error->Message;installPlugin_->Enabled=false;}
        else
        {
            auto result=safe_cast<array<Object^>^>(e->Result);auto input=safe_cast<array<String^>^>(result[0]);
            if(input[1]==project_->Text&&(input[2]==pluginPackage_->Text||installed))
            {pluginPackage_->Text=safe_cast<String^>(result[1]);pluginStatus_->Text=safe_cast<String^>(result[2]);installPlugin_->Enabled=safe_cast<bool>(result[3]);}
            else probePending_=true;
        }
        delete pluginCancellation_;pluginCancellation_=nullptr;
        if(probePending_)QueuePluginProbe(nullptr,EventArgs::Empty);
    }
    void ApplicationSettingsForm::CancelSettings(Object^,EventArgs^){Close();}
    void ApplicationSettingsForm::SettingsClosing(Object^,FormClosingEventArgs^ e)
    {if(installingPlugin_){e->Cancel=true;error_->Text="Plugin installation is in progress. Wait for it to finish before closing Settings.";}else{closing_=true;RestoreGraphics();}}
    void ApplicationSettingsForm::ShowGroup(String^ name)
    {
        // Retain existing menu/test entry points while exposing the grouped navigation.
        if(name=="Appearance"||name=="Appearance Settings")name="Theme and Colour Palette";
        else if(name=="Unreal Engine")name="Plugin Management";
        else if(name=="Rig and bindings"||name=="Bindings")name="RigLogic Bindings";
        else if(name=="Application Settings")name="Paths";
        else if(name=="LipSync Settings")name="Frame Rate";
        if(!navigation_->ContainsKey(name))throw gcnew ArgumentException("Unknown settings page: "+name);
        groups_->SelectedItem=name;
    }
    void ApplicationSettingsForm::DrawGroup(Object^,DrawItemEventArgs^ e)
    {
        if(e->Index<0)return;
        String^ title=safe_cast<String^>(groups_->Items[e->Index]);bool section=sections_->Contains(title);
        auto bounds=e->Bounds;bool selected=!section&&(e->State&DrawItemState::Selected)==DrawItemState::Selected;
        e->Graphics->FillRectangle(OdysseyDrawing::Brush(groups_->BackColor),bounds);
        if(selected)OdysseyStandardArtwork::Surface(e->Graphics,bounds,"ListItem","Selected");
        auto foreground=!groups_->Enabled?OdysseyThemeManager::Palette->DisabledText:section?OdysseyThemeManager::Palette->Muted:selected?OdysseyThemeManager::Palette->BrandWhite:OdysseyThemeManager::Palette->Text;
        if(selected&&groups_->Focused)ControlPaint::DrawFocusRectangle(e->Graphics,Drawing::Rectangle::Inflate(bounds,-4,-3),OdysseyThemeManager::Palette->Focus,groups_->BackColor);
        bounds.X+=section?16:30;bounds.Width-=section?20:34;
        TextRenderer::DrawText(e->Graphics,title,section?groupFont_:groups_->Font,bounds,foreground,TextFormatFlags::Left|TextFormatFlags::VerticalCenter|TextFormatFlags::EndEllipsis);
    }
    void ApplicationSettingsForm::GroupChanged(Object^,EventArgs^)
    {
        if(pages_==nullptr||groups_->SelectedItem==nullptr||sections_->Contains(safe_cast<String^>(groups_->SelectedItem)))return;
        String^ page=navigation_[safe_cast<String^>(groups_->SelectedItem)];
        try{for each(auto pair in pages_)pair.Value->Visible=pair.Key==page;}finally{content_->PerformLayout();}
    }
    void ApplicationSettingsForm::Browse(Object^ sender,EventArgs^){auto field=safe_cast<TextBox^>(safe_cast<Control^>(sender)->Tag);auto dialog=gcnew OpenFileDialog();try{dialog->Filter=field==editor_?"Unreal editor|UnrealEditor.exe":"Unreal project|*.uproject";if(dialog->ShowDialog(this)==System::Windows::Forms::DialogResult::OK)field->Text=dialog->FileName;}finally{delete dialog;}}
    void ApplicationSettingsForm::Save(Object^,EventArgs^)
    {
        if(installingPlugin_||dnaWorker_->IsBusy){error_->Text="Wait for the current installation or DNA import to finish before saving Settings.";return;}
        try {
            if(!bindings_->EndEdit())throw gcnew InvalidOperationException("Correct the selected binding before saving.");rig_->Validate();
            int fps=Int32::Parse(safe_cast<String^>(frameRate_->SelectedItem));
            if((rigDirty_||fps!=originalFrameRate_)&&session_->Project!=settingsProject_)throw gcnew InvalidOperationException("The active project changed. Reopen Settings before editing its rig or frame rate.");
            auto generation=session_->CaptureGenerationSettings();generation->FramesPerSecond=fps;generation->Validate();
            auto theme=ReadThemeDraft();OdysseyThemeManager::ApplyTheme(theme);themeDrafts_[theme->Name]=theme;
            auto next=settings_->Copy();next->Editor=editor_->Text;next->Project=project_->Text;next->Mesh=mesh_->Text;
            if(editor_->Text!=settings_->Editor||project_->Text!=settings_->Project||mesh_->Text!=settings_->Mesh)next->Save();
            for each(auto draft in themeDrafts_->Values)if(!BuiltInTheme(draft->Name))OdysseyThemeManager::SaveCustomTheme(draft);
            OdysseyThemeManager::SavePreset(theme->Name);
            auto preferences=ReadControls();
            OdysseyControlSettings::Save(preferences);
            if(rigDirty_){String^ before=session_->Snapshot();session_->Project->Rig=PerformanceResourceSerializer::ReadRig(PerformanceResourceSerializer::WriteRig(rig_));session_->CommitProperties(before);}
            if(fps!=originalFrameRate_)session_->CommitGenerationSettings(generation);
            session_->PreviewFramesPerSecond=Int32::Parse(safe_cast<String^>(previewRate_->SelectedItem));
            settings_=next;graphicsSaved_=true;DialogResult=System::Windows::Forms::DialogResult::OK;Close();
        }catch(Exception^ error){error_->Text=error->Message;}
    }
    void ApplicationSettingsForm::BuildRigPage(){
        auto page=gcnew OdysseyLipSync::UI::OdysseyPanel();page->Dock=DockStyle::Fill;page->Padding=System::Windows::Forms::Padding(8);pages_["Character Rig"]=page;
        auto map=gcnew OdysseyLipSync::UI::OdysseyPanel();map->Dock=DockStyle::Fill;map->Padding=System::Windows::Forms::Padding(8);pages_["Bindings"]=map;
        auto heading=gcnew Label();heading->Text="Character curve bindings / RigLogic mapping";heading->Dock=DockStyle::Top;heading->Height=36;
        auto note=gcnew Label();note->Text="Shared character mappings used by preview and export. Source/target curves, scales and limits are saved with the project; Unreal evaluates the character's DNA through RigLogic.";note->Dock=DockStyle::Bottom;note->Height=64;
        bindings_=gcnew OdysseyDataGrid();bindings_->ReadOnly=false;bindings_->DataError+=gcnew DataGridViewDataErrorEventHandler(this,&ApplicationSettingsForm::BindingError);bindings_->AutoGenerateColumns=false;map->Controls->Add(OdysseyScrollHost::Wrap(bindings_));for each(String^ name in gcnew array<String^>{"Source","Target","Scale","Offset","Invert","Minimum","Maximum"}){DataGridViewColumn^ c=name=="Invert"?safe_cast<DataGridViewColumn^>(gcnew DataGridViewCheckBoxColumn()):safe_cast<DataGridViewColumn^>(gcnew DataGridViewTextBoxColumn());c->Name=name;c->HeaderText=name;c->DataPropertyName=name;c->Width=name=="Source"||name=="Target"?190:68;bindings_->Columns->Add(c);}bindings_->CellValueChanged+=gcnew DataGridViewCellEventHandler(this,&ApplicationSettingsForm::BindingChanged);map->Controls->Add(heading);map->Controls->Add(note);
        bones_=gcnew OdysseyDataGrid();bones_->ReadOnly=true;bones_->AutoGenerateColumns=false;for each(String^ name in gcnew array<String^>{"Name","Region","Side"}){auto c=gcnew DataGridViewTextBoxColumn();c->HeaderText=name;c->DataPropertyName=name;c->AutoSizeMode=DataGridViewAutoSizeColumnMode::Fill;bones_->Columns->Add(c);}page->Controls->Add(OdysseyScrollHost::Wrap(bones_));
        auto bar=gcnew OdysseyLipSync::UI::OdysseyFlowLayoutPanel();bar->Dock=DockStyle::Top;bar->Height=64;rigPreset_=gcnew OdysseyLipSync::UI::OdysseyComboBox();rigPreset_->DropDownStyle=ComboBoxStyle::DropDownList;rigPreset_->Width=220;rigPreset_->DropDownWidth=360;rigPreset_->Items->AddRange(gcnew array<String^>{"Current character rig","MetaHuman — standard FDS mapping"});rigPreset_->SelectedIndex=0;rigPreset_->SelectedIndexChanged+=gcnew EventHandler(this,&ApplicationSettingsForm::RigChanged);bar->Controls->Add(rigPreset_);
        for each(String^ text in gcnew array<String^>{"Import rig…","Export rig…"}){auto b=gcnew OdysseyButton();b->Text=text;b->AutoSize=true;b->Click+=gcnew EventHandler(this,&ApplicationSettingsForm::RigFile);bar->Controls->Add(b);}page->Controls->Add(bar);
        rig_=session_->Project->Rig==nullptr?MetaHumanFaceMap::CreatePreviewProfile():PerformanceResourceSerializer::ReadRig(PerformanceResourceSerializer::WriteRig(session_->Project->Rig));BindRig();
    }
    void ApplicationSettingsForm::BindingError(Object^,DataGridViewDataErrorEventArgs^ e){e->ThrowException=false;e->Cancel=true;error_->Text="Enter a valid number for this binding.";}
    void ApplicationSettingsForm::BindRig(){bindingRig_=true;bindings_->DataSource=gcnew System::ComponentModel::BindingList<FacialRigBinding^>(rig_->Bindings);bones_->DataSource=rig_->Bones;bindingRig_=false;}
    void ApplicationSettingsForm::RigChanged(Object^,EventArgs^){if(bindingRig_)return;if(rigPreset_->SelectedIndex==1)rig_=MetaHumanFaceMap::CreatePreviewProfile();else rig_=session_->Project->Rig==nullptr?MetaHumanFaceMap::CreatePreviewProfile():PerformanceResourceSerializer::ReadRig(PerformanceResourceSerializer::WriteRig(session_->Project->Rig));rigDirty_=true;BindRig();}
    void ApplicationSettingsForm::BindingChanged(Object^,DataGridViewCellEventArgs^){if(!bindingRig_)rigDirty_=true;}
    void ApplicationSettingsForm::RigFile(Object^ sender,EventArgs^){try{bool importing=safe_cast<Button^>(sender)->Text->StartsWith("Import");FileDialog^ dialog=importing?safe_cast<FileDialog^>(gcnew OpenFileDialog()):safe_cast<FileDialog^>(gcnew SaveFileDialog());try{dialog->Filter="Odyssey rig profile|*.json";if(dialog->ShowDialog(this)!=System::Windows::Forms::DialogResult::OK)return;if(importing){rig_=PerformanceResourceSerializer::ReadRig(System::IO::File::ReadAllText(dialog->FileName));rigDirty_=true;BindRig();}else{bindings_->EndEdit();rig_->Validate();DialogueProjectSerializer::WriteAtomic(dialog->FileName,PerformanceResourceSerializer::WriteRig(rig_));}}finally{delete dialog;}}catch(Exception^ e){error_->Text=e->Message;}}
}}
