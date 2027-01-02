#include "ApplicationSettingsForm.h"
#include "../UI/SettingsControlPreview.h"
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
    // Keep editors in a single table. Build the rows off-screen and measure
    // once, including when Windows re-shows the child controls on a page change.
    ref class SettingsTablePage sealed : OdysseyTableLayoutPanel {
    public:
        SettingsTablePage(){SuspendLayout();Font=OdysseyThemeManager::Font;Dock=DockStyle::Fill;AutoScroll=true;}
        void Put(Control^ child,int column,int row,int span){
            while(RowStyles->Count<=row)RowStyles->Add(gcnew RowStyle(SizeType::AutoSize));
            if(span>1)SetColumnSpan(child,span);
            Controls->Add(child,column,row);
        }
        void Heading(String^ title){
            auto heading=gcnew OdysseyPanelTitle(title);
            heading->Margin=System::Windows::Forms::Padding(0,0,0,5);
            RowStyles->Add(gcnew RowStyle(SizeType::Absolute,32));
            Put(heading,0,0,ColumnCount);
        }
    protected:
        virtual void OnVisibleChanged(EventArgs^ e) override{
            SuspendLayout();
            try{OdysseyTableLayoutPanel::OnVisibleChanged(e);}
            finally{ResumeLayout(true);}
        }
    };
    namespace {
        SettingsTablePage^ SettingsPage(String^ title,int columns=3) {
            auto page=gcnew SettingsTablePage();
            page->Size=Drawing::Size(680,500);page->Padding=Padding(6);page->ColumnCount=columns;
            if(columns==3){
                page->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Absolute,122));
                page->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Percent,100));
                page->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Absolute,84));
            }else{
                for(int side=0;side<2;++side){
                    page->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Percent,50));
                    if(columns==6)page->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Absolute,32));
                    page->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Absolute,columns==6?88.f:112.f));
                }
            }
            page->Heading(title);return page;
        }
        Label^ Caption(String^ text){
            auto label=gcnew Label();label->Text=text;label->UseMnemonic=false;
            label->Anchor=AnchorStyles::Left|AnchorStyles::Right;label->AutoSize=true;
            label->Margin=Padding(4,3,3,3);return label;
        }
        void SettingRow(SettingsTablePage^ page,int row,String^ label,Control^ editor,Control^ action=nullptr){
            page->Put(Caption(label),0,row,1);
            editor->AccessibleName=label;editor->Margin=Padding(3,2,3,2);
            if(dynamic_cast<ComboBox^>(editor)!=nullptr||dynamic_cast<Button^>(editor)!=nullptr)editor->Anchor=AnchorStyles::Left;
            else editor->Anchor=AnchorStyles::Left|AnchorStyles::Right;
            page->Put(editor,1,row,action==nullptr?2:1);
            if(action!=nullptr){action->Anchor=AnchorStyles::Left|AnchorStyles::Right;action->Margin=Padding(3,2,3,2);page->Put(action,2,row,1);}
        }
        void CompactField(SettingsTablePage^ page,int index,String^ text,Control^ field){
            int col=(index%2)*2,row=1+index/2;
            auto label=Caption(text);if(col)label->Margin=Padding(10,3,2,3);
            page->Put(label,col,row,1);
            field->AccessibleName=text;field->Width=100;field->Anchor=AnchorStyles::Left;
            field->Margin=Padding(3,2,3,2);page->Put(field,col+1,row,1);
        }
        ComboBox^ Choice(){auto c=gcnew OdysseyComboBox();c->Width=100;c->DropDownStyle=ComboBoxStyle::DropDownList;return c;}
        void SettingsSection(SettingsTablePage^ page,int row,String^ title){
            auto caption=gcnew OdysseyPanelTitle(title);caption->Dock=DockStyle::Top;
            caption->Height=23;caption->Margin=Padding(0,6,0,3);
            page->Put(caption,0,row,page->ColumnCount);
        }
        Label^ Note(SettingsTablePage^ page,int row,String^ text){
            auto note=Caption(text);note->Margin=Padding(4,5,4,6);page->Put(note,0,row,page->ColumnCount);return note;
        }
        bool ThemeHex(String^ text,Color% color){int value=0;if(text==nullptr)return false;text=text->Trim();if(text->StartsWith("#"))text=text->Substring(1);if(text->Length!=6||!Int32::TryParse(text,System::Globalization::NumberStyles::HexNumber,System::Globalization::CultureInfo::InvariantCulture,value))return false;color=Color::FromArgb((value>>16)&255,(value>>8)&255,value&255);return true;}
        String^ ColorHex(Color color){return String::Format("#{0:X2}{1:X2}{2:X2}",color.R,color.G,color.B);}
        bool BuiltInTheme(String^ name){return String::Equals(name,"Light",StringComparison::OrdinalIgnoreCase)||String::Equals(name,"Dark",StringComparison::OrdinalIgnoreCase)||String::Equals(name,"Slate",StringComparison::OrdinalIgnoreCase);}
    }
    ApplicationSettingsForm::ApplicationSettingsForm(Application::DocumentSession^ session,Unreal::PreviewSettings^ settings)
    {
        originalTheme_=OdysseyThemeManager::Preset;originalPalette_=OdysseyThemeManager::CaptureTheme();originalControls_=OdysseyControlSettings::Current;
        session_=session;settings_=settings->Copy();settingsProject_=session_->Project;originalFrameRate_=session_->Project->FramesPerSecond;
        SuspendLayout();tips_=gcnew OdysseyToolTip();
        Text="Application Settings";Size=Drawing::Size(920,610);MinimumSize=Drawing::Size(760,520);
        StartPosition=FormStartPosition::CenterParent;AutoScaleMode=System::Windows::Forms::AutoScaleMode::Dpi;
        auto layout=gcnew OdysseyLipSync::UI::OdysseyTableLayoutPanel();layout->Dock=DockStyle::Fill;layout->ColumnCount=2;layout->RowCount=2;
        layout->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Absolute,206));layout->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Percent,100));
        layout->RowStyles->Add(gcnew RowStyle(SizeType::Percent,100));layout->RowStyles->Add(gcnew RowStyle(SizeType::Absolute,46));
        groups_=gcnew SettingsNavigationList();groups_->Dock=DockStyle::Fill;groups_->BorderStyle=BorderStyle::None;groups_->IntegralHeight=false;
        groups_->AccessibleName="Settings groups";groups_->DrawMode=DrawMode::OwnerDrawFixed;groups_->ItemHeight=OdysseyThemeManager::Scale(this,28);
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
        auto pathLabels=gcnew array<String^>{"Application","User settings","Project folder"};
        for(int i=0;i<locations->Length;++i){
            auto field=gcnew OdysseyTextBox();field->ReadOnly=true;field->Text=locations[i];
            SettingRow(paths,i+1,pathLabels[i],field);tips_->SetToolTip(field,locations[i]);
        }
        Note(paths,4,"Select a path and press Ctrl+C to copy it. Use Save As to change the project folder.");
        pages_["Paths"]=paths;AddPageNode(application,"Paths","Paths");

        auto appearance=BuildThemePage();
        pages_["Theme and Colour Palette"]=appearance;AddPageNode(appearanceGroup,"Theme and Colour Palette","Theme and Colour Palette");
        auto controls=SettingsPage("Control Customisations",4);auto preferences=OdysseyControlSettings::Current;
        geometryFields_=gcnew System::Collections::Generic::Dictionary<String^,NumericUpDown^>();
        SettingsSection(controls,1,"Panel headers");
        showPanelIcons_=gcnew OdysseyCheckBox();showPanelIcons_->Text="Title icons";showPanelIcons_->Checked=preferences->ShowPanelIcons;
        showPanelMenus_=gcnew OdysseyCheckBox();showPanelMenus_->Text="Options menus";showPanelMenus_->Checked=preferences->ShowPanelMenus;
        showPanelClose_=gcnew OdysseyCheckBox();showPanelClose_->Text="Hide buttons on docked panels";showPanelClose_->Checked=preferences->ShowPanelCloseButtons;
        showPanelMaximize_=gcnew OdysseyCheckBox();showPanelMaximize_->Text="Maximize and restore buttons";showPanelMaximize_->Checked=preferences->ShowPanelMaximizeButtons;
        int toggleIndex=0;
        for each(auto toggle in gcnew array<CheckBox^>{showPanelIcons_,showPanelMenus_,showPanelClose_,showPanelMaximize_}){
            toggle->Anchor=AnchorStyles::Left|AnchorStyles::Right;toggle->AutoSize=false;
            toggle->Margin=System::Windows::Forms::Padding(toggleIndex%2?10:4,0,0,0);
            controls->Put(toggle,2*(toggleIndex%2),2+toggleIndex/2,2);++toggleIndex;
        }
        tips_->SetToolTip(showPanelClose_,"Reopen hidden panels from the Window menu.");
        titleAlignment_=Choice();iconAlignment_=Choice();
        for each(auto choice in gcnew array<ComboBox^>{titleAlignment_,iconAlignment_})choice->Items->AddRange(gcnew array<String^>{"Left","Center","Right"});
        titleAlignment_->SelectedItem=preferences->TitleAlignment;iconAlignment_->SelectedItem=preferences->IconAlignment;
        CompactField(controls,6,"Title position",titleAlignment_);CompactField(controls,7,"Icon position",iconAlignment_);
        SettingsSection(controls,5,"Header sizes (px)");
        titleHeight_=gcnew OdysseyLipSync::UI::OdysseyNumericUpDown();iconWidth_=gcnew OdysseyLipSync::UI::OdysseyNumericUpDown();iconHeight_=gcnew OdysseyLipSync::UI::OdysseyNumericUpDown();headerPadding_=gcnew OdysseyLipSync::UI::OdysseyNumericUpDown();headerMargin_=gcnew OdysseyLipSync::UI::OdysseyNumericUpDown();
        auto metrics=gcnew array<NumericUpDown^>{titleHeight_,iconWidth_,iconHeight_,headerPadding_,headerMargin_};
        auto metricNames=gcnew array<String^>{"Title height","Icon width","Icon height","Padding","Margin"};
        auto values=gcnew array<int>{preferences->TitleHeight,preferences->IconWidth,preferences->IconHeight,preferences->HeaderPadding,preferences->HeaderMargin};
        auto minimums=gcnew array<int>{24,8,8,0,0};auto maximums=gcnew array<int>{96,64,64,24,16};
        auto propertyNames=gcnew array<String^>{"TitleHeight","IconWidth","IconHeight","HeaderPadding","HeaderMargin"};
        for(int i=0;i<metrics->Length;++i){metrics[i]->Minimum=minimums[i];metrics[i]->Maximum=maximums[i];metrics[i]->Value=values[i];CompactField(controls,10+i,metricNames[i],metrics[i]);geometryFields_[propertyNames[i]]=metrics[i];}
        auto extraNames=gcnew array<String^>{"HeaderInset","HeaderButtonPadding","ToolbarButtonSize","ToolbarIconSize","ToolbarHeight","ToolbarPadding","RibbonButtonHeight","RibbonIconSize","RibbonPadding","TabHeight","TabPaddingX","TabPaddingY","ContentInset","CommandRowHeight","CommandPadding","ButtonHeight","FieldHeight","RowHeight","ScrollBarWidth","SplitterWidth"};
        auto extraLabels=gcnew array<String^>{"Header inset","Button padding","Button size","Icon size","Bar height","Bar padding","Ribbon button","Ribbon icon","Ribbon padding","Tab height","Tab padding X","Tab padding Y","Content inset","Command row","Command padding","Button height","Field height","Row height","Scrollbar width","Splitter width"};
        auto extraMinimums=gcnew array<int>{0,0,16,8,20,0,32,8,0,18,0,0,0,24,0,20,20,16,10,3};
        auto extraMaximums=gcnew array<int>{24,24,72,64,120,24,100,64,24,72,40,24,24,100,24,72,64,72,40,24};
        int slot=15;
        for(int i=0;i<extraNames->Length;++i){
            if(i==2||i==9||i==13){
                int sectionRow=1+(slot+1)/2;
                SettingsSection(controls,sectionRow,i==2?"Toolbars and ribbon (px)":i==9?"Tabs and content (px)":"Controls and scrolling (px)");
                slot=2*sectionRow;
            }
            auto metric=gcnew OdysseyNumericUpDown();metric->Minimum=extraMinimums[i];metric->Maximum=extraMaximums[i];
            metric->Value=safe_cast<int>(OdysseyControlPreferences::typeid->GetProperty(extraNames[i])->GetValue(preferences,nullptr));
            geometryFields_[extraNames[i]]=metric;CompactField(controls,slot++,extraLabels[i],metric);
        }
        auto transition=gcnew OdysseyNumericUpDown();transition->Minimum=0;transition->Maximum=5000;transition->Increment=25;
        transition->Value=preferences->SectionTransitionMs;geometryFields_["SectionTransitionMs"]=transition;
        CompactField(controls,slot,"Dropdown (ms)",transition);
        tips_->SetToolTip(transition,"Time to open or close a speech or facial section. Set to 0 for instant changes.");
        pages_["Control Customisations"]=controls;AddPageNode(appearanceGroup,"Control Customisations","Control Customisations");

        editor_=gcnew OdysseyLipSync::UI::OdysseyTextBox();project_=gcnew OdysseyLipSync::UI::OdysseyTextBox();mesh_=gcnew OdysseyLipSync::UI::OdysseyTextBox();editor_->Text=settings_->Editor;project_->Text=settings_->Project;mesh_->Text=settings_->Mesh;
        auto engine=SettingsPage("Engine Settings");
        SettingRow(engine,1,"Face mesh asset",mesh_);
        Note(engine,2,"Paste the Unreal object path for the face mesh used by OdysseyDNA.");
        pages_["Engine Settings"]=engine;AddPageNode(unrealGroup,"Engine Settings","Engine Settings");

        auto unreal=SettingsPage("Engine Paths");
        auto fields=gcnew array<TextBox^>{editor_,project_};auto labels=gcnew array<String^>{"Unreal Editor","Preview project"};
        for(int i=0;i<2;++i){
            auto browse=gcnew OdysseyButton();browse->Text="Browse…";browse->Tag=fields[i];
            browse->Click+=gcnew EventHandler(this,&ApplicationSettingsForm::Browse);
            SettingRow(unreal,i+1,labels[i],fields[i],browse);
            tips_->SetToolTip(browse,i==0?"Choose UnrealEditor.exe.":"Choose the .uproject file to preview.");
        }
        Note(unreal,3,"Preview opens this project or connects to it if it is already running.");
        pages_["Engine Paths"]=unreal;AddPageNode(unrealGroup,"Engine Paths","Engine Paths");

        auto plugin=SettingsPage("Plugin Management");
        pluginProject_=gcnew Label();pluginProject_->AutoEllipsis=true;pluginProject_->Text=project_->Text;
        pluginProject_->TextAlign=ContentAlignment::MiddleLeft;SettingRow(plugin,1,"Preview project",pluginProject_);
        pluginPackage_=gcnew OdysseyTextBox();pluginPackage_->ReadOnly=true;
        browsePackage_=gcnew OdysseyButton();browsePackage_->Text="Browse…";browsePackage_->Click+=gcnew EventHandler(this,&ApplicationSettingsForm::BrowsePackage);
        SettingRow(plugin,2,"Plugin package",pluginPackage_,browsePackage_);
        tips_->SetToolTip(browsePackage_,"Choose the folder containing OdysseySDK.uplugin.");
        SettingsSection(plugin,3,"Odyssey SDK");
        pluginStatus_=Note(plugin,4,"Checking plugin installation…");
        installPlugin_=gcnew OdysseyButton();installPlugin_->Text="Install plugin";installPlugin_->Enabled=false;installPlugin_->Width=122;
        installPlugin_->Click+=gcnew EventHandler(this,&ApplicationSettingsForm::InstallPlugin);
        installPlugin_->Anchor=AnchorStyles::Left;plugin->Put(installPlugin_,0,5,3);
        Note(plugin,6,"Install copies the plugin immediately. Enable Odyssey SDK in Unreal and restart Unreal.");
        pages_["Plugin Management"]=plugin;AddPageNode(unrealGroup,"Plugin Management","Plugin Management");
        AddPageNode(unrealGroup,"RigLogic Bindings","Bindings");

        auto rates=SettingsPage("Frame Rate");
        frameRate_=Choice();frameRate_->Items->AddRange(gcnew array<String^>{"30","60"});frameRate_->SelectedItem=originalFrameRate_.ToString();
        SettingRow(rates,1,"Animation FPS",frameRate_);
        Note(rates,2,"Applies to this project. Regenerate the animation to update existing curves.");
        previewRate_=Choice();previewRate_->Items->AddRange(gcnew array<String^>{"30","60"});previewRate_->SelectedItem=session_->PreviewFramesPerSecond.ToString();
        SettingRow(rates,3,"Preview FPS",previewRate_);
        Note(rates,4,"Sets the desktop and Unreal preview rate for this session.");
        pages_["Frame Rate"]=rates;AddPageNode(lipsync,"Frame Rate","Frame Rate");

        auto desktop=SettingsPage("Character Preview");dna_=gcnew OdysseyTextBox();dna_->ReadOnly=true;dna_->Text=preferences->PreviewDnaPath;
        importDna_=gcnew OdysseyButton();importDna_->Text="Import…";importDna_->Click+=gcnew EventHandler(this,&ApplicationSettingsForm::ImportDna);
        SettingRow(desktop,1,"Local head DNA",dna_,importDna_);
        tips_->SetToolTip(importDna_,"Check a rigged head DNA file and copy it into your Characters library.");
        auto defaultDna=gcnew OdysseyButton();defaultDna->Text="Use MetaHuman template";defaultDna->Width=190;
        defaultDna->Click+=gcnew EventHandler(this,&ApplicationSettingsForm::DefaultDna);SettingRow(desktop,2,"Default mesh",defaultDna);
        Note(desktop,3,"Leave the path empty for the bundled template. Local preview shows the animated mesh without hair or textures.");
        SettingsSection(desktop,4,"Viewport shortcuts");
        SettingRow(desktop,5,"Pan",Caption("Middle mouse drag"));
        SettingRow(desktop,6,"Orbit",Caption("Ctrl + left mouse drag"));
        SettingRow(desktop,7,"Field of view",Caption("Ctrl + mouse wheel"));
        SettingRow(desktop,8,"Wireframe",Caption("Toggle the topology button"));
        pages_["Character Preview"]=desktop;AddPageNode(lipsync,"Character Preview","Character Preview");
        for each(TextBox^ field in gcnew array<TextBox^>{editor_,project_,mesh_,pluginPackage_,dna_}){
            field->TextChanged+=gcnew EventHandler(this,&ApplicationSettingsForm::PathHint);
            PathHint(field,EventArgs::Empty);
        }
        dnaWorker_=gcnew BackgroundWorker();dnaWorker_->DoWork+=gcnew DoWorkEventHandler(this,&ApplicationSettingsForm::DnaWork);dnaWorker_->RunWorkerCompleted+=gcnew RunWorkerCompletedEventHandler(this,&ApplicationSettingsForm::DnaReady);
        dna_->TextChanged+=gcnew EventHandler(this,&ApplicationSettingsForm::PreviewDna);
        AddPageNode(lipsync,"Character Rig","Character Rig");navigation_["Bindings"]="Bindings";
        for each(auto key in gcnew System::Collections::Generic::List<String^>(pages_->Keys)){
            auto table=safe_cast<SettingsTablePage^>(pages_[key]);
            table->RowStyles->Add(gcnew RowStyle(SizeType::Absolute,1));
            table->RowCount=table->RowStyles->Count;
            auto page=OdysseyScrollHost::Wrap(table);
            pages_[key]=page;page->Visible=false;content_->Controls->Add(page);
        }
        auto footer=gcnew OdysseyPanel();footer->Dock=DockStyle::Fill;
        error_=gcnew Label();error_->Dock=DockStyle::Fill;error_->AutoEllipsis=true;
        error_->TextAlign=ContentAlignment::MiddleLeft;error_->Text=settings_->LoadWarning;footer->Controls->Add(error_);
        auto actions=gcnew OdysseyFlowLayoutPanel();actions->Dock=DockStyle::Right;actions->Width=176;
        actions->Padding=System::Windows::Forms::Padding(3);actions->FlowDirection=FlowDirection::RightToLeft;
        auto cancel=gcnew OdysseyButton();cancel->Text="Cancel";cancel->CompactHeight=true;cancel->DialogResult=System::Windows::Forms::DialogResult::Cancel;cancel->Click+=gcnew EventHandler(this,&ApplicationSettingsForm::CancelSettings);actions->Controls->Add(cancel);CancelButton=cancel;
        auto save=gcnew OdysseyButton();save->Text="Save";save->Primary=true;save->CompactHeight=true;save->Click+=gcnew EventHandler(this,&ApplicationSettingsForm::Save);actions->Controls->Add(save);AcceptButton=save;footer->Controls->Add(actions);layout->Controls->Add(footer,1,1);Controls->Add(layout);
        // Applying field metrics one by one to a live palette forces a full
        // layout pass per colour. Release the batch only after styling.
        OdysseyThemeManager::Apply(this);
        for each(Control^ host in pages_->Values)safe_cast<OdysseyScrollHost^>(host)->Content->ResumeLayout(true);
        error_->ForeColor=OdysseyThemeManager::Palette->Error;
        ShowGroup("Theme and Colour Palette");ResumeLayout(true);
        pluginWorker_=gcnew BackgroundWorker();pluginWorker_->DoWork+=gcnew DoWorkEventHandler(this,&ApplicationSettingsForm::PluginWork);pluginWorker_->RunWorkerCompleted+=gcnew RunWorkerCompletedEventHandler(this,&ApplicationSettingsForm::PluginReady);
        pluginProbe_=gcnew Timer();pluginProbe_->Interval=300;pluginProbe_->Tick+=gcnew EventHandler(this,&ApplicationSettingsForm::ProbePlugin);
        theme_->SelectedIndexChanged+=gcnew EventHandler(this,&ApplicationSettingsForm::ThemeChanged);
        auto previewControl=gcnew EventHandler(this,&ApplicationSettingsForm::PreviewControls);
        for each(auto choice in gcnew array<ComboBox^>{titleAlignment_,iconAlignment_}){
            choice->SelectedIndexChanged+=previewControl;
        }
        for each(auto pair in geometryFields_){
            pair.Value->Tag=pair.Key;
            pair.Value->ValueChanged+=previewControl;
        }
        for each(auto toggle in gcnew array<CheckBox^>{showPanelIcons_,showPanelMenus_,showPanelClose_,showPanelMaximize_}){
            toggle->CheckedChanged+=previewControl;
        }
        graphicsReady_=true;
        project_->TextChanged+=gcnew EventHandler(this,&ApplicationSettingsForm::QueuePluginProbe);FormClosing+=gcnew FormClosingEventHandler(this,&ApplicationSettingsForm::SettingsClosing);
    }
    TableLayoutPanel^ ApplicationSettingsForm::BuildThemePage()
    {
        auto page=SettingsPage("Theme and Colour Palette",6);
        themeDrafts_=gcnew System::Collections::Generic::Dictionary<String^,OdysseyThemeDefinition^>(StringComparer::OrdinalIgnoreCase);
        colorFields_=gcnew System::Collections::Generic::Dictionary<String^,TextBox^>();colorSwatches_=gcnew System::Collections::Generic::Dictionary<String^,Control^>();
        theme_=Choice();theme_->Items->AddRange(OdysseyThemeManager::ThemeNames());theme_->Width=200;theme_->DropDownWidth=280;
        themeName_=gcnew OdysseyTextBox();themeName_->MaxLength=80;themeName_->Leave+=gcnew EventHandler(this,&ApplicationSettingsForm::ThemeNameChanged);
        baseTheme_=Choice();baseTheme_->Items->AddRange(gcnew array<String^>{"Light","Dark"});
        auto header=gcnew OdysseyTableLayoutPanel();header->ColumnCount=4;header->RowCount=2;header->AutoSize=true;
        header->Dock=DockStyle::Fill;header->Margin=System::Windows::Forms::Padding(0);
        header->ColumnStyles->Add(gcnew ColumnStyle(SizeType::AutoSize));
        header->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Percent,48));
        header->ColumnStyles->Add(gcnew ColumnStyle(SizeType::AutoSize));
        header->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Percent,52));
        theme_->Anchor=AnchorStyles::Left|AnchorStyles::Right;themeName_->Anchor=AnchorStyles::Left|AnchorStyles::Right;
        theme_->AccessibleName="Theme";themeName_->AccessibleName="Theme name";baseTheme_->AccessibleName="New theme base";
        header->Controls->Add(Caption("Theme"),0,0);header->Controls->Add(theme_,1,0);
        header->Controls->Add(Caption("Name"),2,0);header->Controls->Add(themeName_,3,0);
        header->Controls->Add(Caption("Base"),0,1);
        auto actions=gcnew OdysseyFlowLayoutPanel();actions->AutoSize=true;actions->WrapContents=false;actions->Dock=DockStyle::Fill;
        actions->Margin=System::Windows::Forms::Padding(0);actions->Controls->Add(baseTheme_);
        auto create=gcnew OdysseyButton();create->Text="New theme";create->Width=96;
        create->Click+=gcnew EventHandler(this,&ApplicationSettingsForm::NewTheme);actions->Controls->Add(create);
        tips_->SetToolTip(create,"Start a new theme using the selected base colours.");
        tips_->SetToolTip(themeName_,"Use a unique name to save your own theme.");
        for each(String^ action in gcnew array<String^>{"Import…","Export…"}){
            auto button=gcnew OdysseyButton();button->Text=action;button->Tag=action->StartsWith("Import")?"import":"export";
            button->Click+=gcnew EventHandler(this,&ApplicationSettingsForm::ThemeFile);actions->Controls->Add(button);
            tips_->SetToolTip(button,action->StartsWith("Import")?"Preview a theme file before saving.":"Write this palette to a theme file.");
        }
        header->Controls->Add(actions,1,1);header->SetColumnSpan(actions,3);page->Put(header,0,1,6);
        Note(page,2,"Pick a swatch or enter a hex colour. Cancel restores the previous palette.");
        auto names=gcnew System::Collections::Generic::List<String^>(originalPalette_->Colors->Keys);names->Sort(StringComparer::Ordinal);
        int index=0;
        for each(String^ name in names){
            int col=(index%2)*3,row=3+index/2;++index;
            auto label=Caption(System::Text::RegularExpressions::Regex::Replace(name,"([a-z])([A-Z])","$1 $2"));
            if(col)label->Margin=System::Windows::Forms::Padding(12,3,2,3);
            page->Put(label,col,row,1);
            auto swatch=gcnew SettingsColorSwatch();swatch->CompactHeight=true;swatch->Tag=name;swatch->Size=Drawing::Size(30,25);
            swatch->Margin=System::Windows::Forms::Padding(1);swatch->Anchor=AnchorStyles::Left|AnchorStyles::Right;
            swatch->AccessibleName="Choose "+name+" colour";swatch->Click+=gcnew EventHandler(this,&ApplicationSettingsForm::PickThemeColor);
            page->Put(swatch,col+1,row,1);colorSwatches_[name]=swatch;
            auto value=gcnew OdysseyTextBox();value->Tag=name;value->MaxLength=7;value->AccessibleName=name+" hex colour";
            value->Anchor=AnchorStyles::Left|AnchorStyles::Right;value->Margin=System::Windows::Forms::Padding(2);
            value->TextChanged+=gcnew EventHandler(this,&ApplicationSettingsForm::ThemeColorChanged);
            page->Put(value,col+2,row,1);colorFields_[name]=value;
        }
        LoadThemeDraft(originalPalette_,false);return page;
    }
    void ApplicationSettingsForm::LoadThemeDraft(OdysseyThemeDefinition^ definition,bool preview)
    {
        // Imported documents may specify only overrides. Expand their declared
        // base before filling editors, so omitted roles never inherit stale UI.
        if(preview)OdysseyThemeManager::ApplyTheme(definition);
        auto complete=preview?OdysseyThemeManager::CaptureTheme():definition->Copy();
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
    void ApplicationSettingsForm::PreviewControls(Object^ sender,EventArgs^)
    {
        if(!graphicsReady_||disposed_||closing_||graphicsSaved_||graphicsRestored_||controlPreview_==nullptr)return;
        auto field=dynamic_cast<NumericUpDown^>(sender);
        controlPreview_->ShowDraft(ReadControls(),field==nullptr?"Header":safe_cast<String^>(field->Tag));
    }
    void ApplicationSettingsForm::PreviewDna(Object^,EventArgs^)
    {
        if(!graphicsReady_||disposed_||closing_||graphicsSaved_||graphicsRestored_)return;
        // DNA remains live. Never publish pending geometry with a character change.
        auto current=OdysseyControlSettings::Current;
        current->PreviewDnaPath=dna_->Text;OdysseyControlSettings::Apply(current);
    }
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
        closing_=true;delete tips_;delete groupFont_;groupFont_=nullptr;delete pluginProbe_;if(pluginCancellation_!=nullptr)pluginCancellation_->Cancel();
        // Form.Icon may fall back to the owner's icon after Close disposes us.
        // Dispose only the icon this dialog created, including repeated disposal.
        if(dnaWorker_!=nullptr&&!dnaWorker_->IsBusy)delete dnaWorker_;
        if(pluginWorker_!=nullptr&&!pluginWorker_->IsBusy){delete pluginWorker_;delete pluginCancellation_;}
    }
    void ApplicationSettingsForm::QueuePluginProbe(Object^,EventArgs^)
    {if(closing_||installingPlugin_)return;pluginProject_->Text=project_->Text;installPlugin_->Enabled=false;tips_->SetToolTip(pluginProject_,project_->Text);pluginProbe_->Stop();if(activePage_=="Plugin Management")pluginProbe_->Start();}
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
        int inset=OdysseyThemeManager::Scale(groups_,section?8:20);
        bounds.X+=inset;bounds.Width-=inset+4;
        TextRenderer::DrawText(e->Graphics,title,section?groupFont_:groups_->Font,bounds,foreground,TextFormatFlags::Left|TextFormatFlags::VerticalCenter|TextFormatFlags::NoPadding|TextFormatFlags::EndEllipsis);
    }
    void ApplicationSettingsForm::GroupChanged(Object^,EventArgs^)
    {
        if(pages_==nullptr||groups_->SelectedItem==nullptr||sections_->Contains(safe_cast<String^>(groups_->SelectedItem)))return;
        String^ page=navigation_[safe_cast<String^>(groups_->SelectedItem)];
        if(page==activePage_)return;
        content_->SuspendLayout();
        try{
            if(!pages_->ContainsKey(page)&&(page=="Bindings"||page=="Character Rig")){
                BuildRigPage();
                for each(String^ key in gcnew array<String^>{"Character Rig","Bindings"}){
                    auto panel=pages_[key];panel->Visible=false;
                    content_->Controls->Add(panel);OdysseyThemeManager::Apply(panel);
                }
            }
            if(page=="Control Customisations"&&controlPreview_==nullptr){
                controlPreview_=gcnew SettingsControlPreview();
                content_->Controls->Add(controlPreview_);OdysseyThemeManager::Apply(controlPreview_);
                controlPreview_->ShowDraft(ReadControls(),nullptr);
            }
            else if(page=="Control Customisations")controlPreview_->RefreshSample();
            if(controlPreview_!=nullptr)controlPreview_->Visible=page=="Control Customisations";
            if(activePage_!=nullptr)pages_[activePage_]->Visible=false;
            activePage_=page;pages_[page]->Visible=true;
        }finally{content_->ResumeLayout(true);}
        if(pluginProbe_!=nullptr){
            pluginProbe_->Stop();
            if(page=="Plugin Management")QueuePluginProbe(nullptr,EventArgs::Empty);
        }
    }
    void ApplicationSettingsForm::PathHint(Object^ sender,EventArgs^){
        auto field=safe_cast<TextBox^>(sender);
        tips_->SetToolTip(field,field->Text);
    }
    void ApplicationSettingsForm::Browse(Object^ sender,EventArgs^){auto field=safe_cast<TextBox^>(safe_cast<Control^>(sender)->Tag);auto dialog=gcnew OpenFileDialog();try{dialog->Filter=field==editor_?"Unreal editor|UnrealEditor.exe":"Unreal project|*.uproject";if(dialog->ShowDialog(this)==System::Windows::Forms::DialogResult::OK)field->Text=dialog->FileName;}finally{delete dialog;}}
    void ApplicationSettingsForm::Save(Object^,EventArgs^)
    {
        if(installingPlugin_||dnaWorker_->IsBusy){error_->Text="Wait for the current installation or DNA import to finish before saving Settings.";return;}
        try {
            if(bindings_!=nullptr){
                if(!bindings_->EndEdit())throw gcnew InvalidOperationException("Correct the selected binding before saving.");
                rig_->Validate();
            }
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
        auto heading=gcnew OdysseyPanelTitle("RigLogic Bindings");heading->Dock=DockStyle::Top;heading->Height=OdysseyThemeManager::Scale(this,28);
        auto note=gcnew Label();note->Text="Preview and export share these mappings. Save stores them in the project.";
        note->Dock=DockStyle::Bottom;note->TextAlign=ContentAlignment::MiddleLeft;note->Height=OdysseyThemeManager::Scale(this,36);
        bindings_=gcnew OdysseyDataGrid();bindings_->ReadOnly=false;
        bindings_->DataError+=gcnew DataGridViewDataErrorEventHandler(this,&ApplicationSettingsForm::BindingError);
        bindings_->AutoGenerateColumns=false;map->Controls->Add(OdysseyScrollHost::Wrap(bindings_));
        for each(String^ name in gcnew array<String^>{"Source","Target","Scale","Offset","Invert","Minimum","Maximum"}){
            DataGridViewColumn^ c=name=="Invert"?safe_cast<DataGridViewColumn^>(gcnew DataGridViewCheckBoxColumn()):safe_cast<DataGridViewColumn^>(gcnew DataGridViewTextBoxColumn());
            c->Name=name;c->HeaderText=name=="Minimum"?"Min":name=="Maximum"?"Max":name;c->DataPropertyName=name;
            if(name=="Source"||name=="Target"){
                c->FillWeight=name=="Target"?65.f:35.f;
                c->MinimumWidth=OdysseyThemeManager::Scale(this,86);c->AutoSizeMode=DataGridViewAutoSizeColumnMode::Fill;
            }else{
                c->AutoSizeMode=DataGridViewAutoSizeColumnMode::None;c->Width=OdysseyThemeManager::Scale(this,name=="Offset"||name=="Invert"?62:name=="Scale"?56:48);
                c->SortMode=DataGridViewColumnSortMode::NotSortable;
            }
            bindings_->Columns->Add(c);
        }
        bindings_->CellValueChanged+=gcnew DataGridViewCellEventHandler(this,&ApplicationSettingsForm::BindingChanged);
        map->Controls->Add(heading);map->Controls->Add(note);
        bones_=gcnew OdysseyDataGrid();bones_->ReadOnly=true;bones_->AutoGenerateColumns=false;for each(String^ name in gcnew array<String^>{"Name","Region","Side"}){auto c=gcnew DataGridViewTextBoxColumn();c->HeaderText=name;c->DataPropertyName=name;c->FillWeight=name=="Name"?50.f:25.f;c->AutoSizeMode=DataGridViewAutoSizeColumnMode::Fill;bones_->Columns->Add(c);}page->Controls->Add(OdysseyScrollHost::Wrap(bones_));
        auto bar=gcnew OdysseyFlowLayoutPanel();bar->Dock=DockStyle::Top;bar->AutoSize=true;
        rigPreset_=Choice();rigPreset_->Width=OdysseyThemeManager::Scale(this,248);rigPreset_->DropDownWidth=OdysseyThemeManager::Scale(this,360);rigPreset_->Items->AddRange(gcnew array<String^>{"Current character rig","MetaHuman — standard FDS mapping"});rigPreset_->SelectedIndex=0;rigPreset_->SelectedIndexChanged+=gcnew EventHandler(this,&ApplicationSettingsForm::RigChanged);bar->Controls->Add(rigPreset_);
        for each(String^ text in gcnew array<String^>{"Import rig…","Export rig…"}){auto b=gcnew OdysseyButton();b->Text=text;b->AutoSize=true;b->Click+=gcnew EventHandler(this,&ApplicationSettingsForm::RigFile);bar->Controls->Add(b);}page->Controls->Add(bar);
        auto rigTitle=gcnew OdysseyPanelTitle("Character Rig");rigTitle->Dock=DockStyle::Top;rigTitle->Height=OdysseyThemeManager::Scale(this,28);page->Controls->Add(rigTitle);
        tips_->SetToolTip(rigPreset_,"Choose the rig to preview and save with the project.");
        rig_=session_->Project->Rig==nullptr?MetaHumanFaceMap::CreatePreviewProfile():PerformanceResourceSerializer::ReadRig(PerformanceResourceSerializer::WriteRig(session_->Project->Rig));BindRig();
    }
    void ApplicationSettingsForm::BindingError(Object^,DataGridViewDataErrorEventArgs^ e){e->ThrowException=false;e->Cancel=true;error_->Text="Enter a valid number for this binding.";}
    void ApplicationSettingsForm::BindRig(){bindingRig_=true;bindings_->DataSource=gcnew System::ComponentModel::BindingList<FacialRigBinding^>(rig_->Bindings);bones_->DataSource=rig_->Bones;bindingRig_=false;}
    void ApplicationSettingsForm::RigChanged(Object^,EventArgs^){if(bindingRig_)return;if(rigPreset_->SelectedIndex==1)rig_=MetaHumanFaceMap::CreatePreviewProfile();else rig_=session_->Project->Rig==nullptr?MetaHumanFaceMap::CreatePreviewProfile():PerformanceResourceSerializer::ReadRig(PerformanceResourceSerializer::WriteRig(session_->Project->Rig));rigDirty_=true;BindRig();}
    void ApplicationSettingsForm::BindingChanged(Object^,DataGridViewCellEventArgs^){if(!bindingRig_)rigDirty_=true;}
    void ApplicationSettingsForm::RigFile(Object^ sender,EventArgs^){try{bool importing=safe_cast<Button^>(sender)->Text->StartsWith("Import");FileDialog^ dialog=importing?safe_cast<FileDialog^>(gcnew OpenFileDialog()):safe_cast<FileDialog^>(gcnew SaveFileDialog());try{dialog->Filter="Odyssey rig profile|*.json";if(dialog->ShowDialog(this)!=System::Windows::Forms::DialogResult::OK)return;if(importing){rig_=PerformanceResourceSerializer::ReadRig(System::IO::File::ReadAllText(dialog->FileName));rigDirty_=true;BindRig();}else{bindings_->EndEdit();rig_->Validate();DialogueProjectSerializer::WriteAtomic(dialog->FileName,PerformanceResourceSerializer::WriteRig(rig_));}}finally{delete dialog;}}catch(Exception^ e){error_->Text=e->Message;}}
}}
