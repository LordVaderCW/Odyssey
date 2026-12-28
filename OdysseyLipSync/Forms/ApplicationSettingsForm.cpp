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
    namespace {
        TableLayoutPanel^ SettingsPage(String^ title) {
            auto page=gcnew OdysseyLipSync::UI::OdysseyTableLayoutPanel();page->Dock=DockStyle::Fill;page->AutoScroll=true;page->Padding=Padding(16);page->ColumnCount=3;
            page->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Absolute,150));page->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Percent,100));page->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Absolute,84));
            auto heading=gcnew Label();heading->Text=title;heading->Dock=DockStyle::Fill;heading->TextAlign=ContentAlignment::MiddleLeft;page->RowStyles->Add(gcnew RowStyle(SizeType::Absolute,40));page->Controls->Add(heading,0,0);page->SetColumnSpan(heading,3);return page;
        }
        void SettingRow(TableLayoutPanel^ page,int row,String^ label,Control^ editor){
            page->RowStyles->Add(gcnew RowStyle(SizeType::Absolute,40));auto caption=gcnew Label();caption->Text=label;caption->Anchor=AnchorStyles::Left;caption->AutoSize=true;page->Controls->Add(caption,0,row);editor->Dock=DockStyle::Fill;editor->AccessibleName=label;page->Controls->Add(editor,1,row);
        }
        ComboBox^ Choice(){auto c=gcnew OdysseyLipSync::UI::OdysseyComboBox();c->DropDownStyle=ComboBoxStyle::DropDownList;return c;}
    }
    ApplicationSettingsForm::ApplicationSettingsForm(Application::DocumentSession^ session,Unreal::PreviewSettings^ settings)
    {
        originalTheme_=OdysseyThemeManager::Preset;originalControls_=OdysseyControlSettings::Current;
        session_=session;settings_=settings->Copy();settingsProject_=session_->Project;originalFrameRate_=session_->Project->FramesPerSecond;
        Text="Application Settings";ownedIcon_=SdkBranding::CreateIcon();Icon=ownedIcon_;Size=Drawing::Size(960,660);MinimumSize=Drawing::Size(760,520);
        StartPosition=FormStartPosition::CenterParent;AutoScaleMode=System::Windows::Forms::AutoScaleMode::Dpi;
        auto layout=gcnew OdysseyLipSync::UI::OdysseyTableLayoutPanel();layout->Dock=DockStyle::Fill;layout->ColumnCount=2;layout->RowCount=2;
        layout->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Absolute,230));layout->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Percent,100));
        layout->RowStyles->Add(gcnew RowStyle(SizeType::Percent,100));layout->RowStyles->Add(gcnew RowStyle(SizeType::Absolute,76));
        groups_=gcnew OdysseyLipSync::UI::OdysseyListBox();groups_->Dock=DockStyle::Fill;groups_->BorderStyle=BorderStyle::None;groups_->IntegralHeight=false;
        groups_->AccessibleName="Settings groups";groups_->DrawMode=DrawMode::OwnerDrawFixed;groups_->ItemHeight=OdysseyThemeManager::Scale(this,36);
        groups_->SelectedIndexChanged+=gcnew EventHandler(this,&ApplicationSettingsForm::GroupChanged);
        groups_->DrawItem+=gcnew DrawItemEventHandler(this,&ApplicationSettingsForm::DrawGroup);
        groupFont_=gcnew Drawing::Font(OdysseyThemeManager::Font,FontStyle::Bold);
        auto groupsHost=OdysseyScrollHost::Wrap(groups_);layout->Controls->Add(groupsHost,0,0);layout->SetRowSpan(groupsHost,2);
        content_=gcnew OdysseyLipSync::UI::OdysseyPanel();content_->Dock=DockStyle::Fill;layout->Controls->Add(content_,1,0);
        pages_=gcnew System::Collections::Generic::Dictionary<String^,Control^>();navigation_=gcnew System::Collections::Generic::Dictionary<String^,String^>();sections_=gcnew System::Collections::Generic::HashSet<String^>();
        String^ application="Application Settings";String^ appearanceGroup="Appearance Settings";
        String^ unrealGroup="Unreal Engine";String^ lipsync="LipSync Settings";

        auto paths=SettingsPage("Application paths");
        auto locations=gcnew array<String^>{AppDomain::CurrentDomain->BaseDirectory,Path::Combine(Environment::GetFolderPath(Environment::SpecialFolder::LocalApplicationData),"OdysseyLipSync"),String::IsNullOrEmpty(session_->FilePath)?"No project saved or opened":Path::GetDirectoryName(session_->FilePath)};
        auto pathLabels=gcnew array<String^>{"Application folder","User settings","Current document"};
        for(int i=0;i<locations->Length;++i){auto field=gcnew OdysseyLipSync::UI::OdysseyTextBox();field->ReadOnly=true;field->Text=locations[i];SettingRow(paths,i+1,pathLabels[i],field);}
        auto pathNote=gcnew Label();pathNote->Text="These locations follow the application installation and the current document. Choose a project location when creating or saving a project. Unreal paths are managed under Unreal Engine.";
        pathNote->Dock=DockStyle::Fill;paths->Controls->Add(pathNote,0,4);paths->SetColumnSpan(pathNote,3);paths->RowStyles->Add(gcnew RowStyle(SizeType::Absolute,90));
        pages_["Paths"]=paths;AddPageNode(application,"Paths","Paths");

        auto appearance=SettingsPage("Application appearance");theme_=Choice();theme_->Items->AddRange(gcnew array<String^>{"Light","Dark"});theme_->SelectedItem=OdysseyThemeManager::Preset;SettingRow(appearance,1,"Theme preset",theme_);
        auto themeNote=gcnew Label();themeNote->Text="Changes preview immediately throughout the application. Save remembers your choices; Cancel, Escape or closing this window restores the previous appearance.";
        themeNote->Dock=DockStyle::Fill;appearance->Controls->Add(themeNote,0,2);appearance->SetColumnSpan(themeNote,3);appearance->RowStyles->Add(gcnew RowStyle(SizeType::Absolute,90));
        pages_["Theme and Colour Palette"]=appearance;AddPageNode(appearanceGroup,"Theme and Colour Palette","Theme and Colour Palette");
        auto controls=SettingsPage("Control Customisations / Panel headers");auto preferences=OdysseyControlSettings::Current;
        showPanelIcons_=gcnew OdysseyLipSync::UI::OdysseyCheckBox();showPanelIcons_->Text="Show title icons";showPanelIcons_->Checked=preferences->ShowPanelIcons;
        showPanelMenus_=gcnew OdysseyLipSync::UI::OdysseyCheckBox();showPanelMenus_->Text="Show options menus (⋮)";showPanelMenus_->Checked=preferences->ShowPanelMenus;
        showPanelClose_=gcnew OdysseyLipSync::UI::OdysseyCheckBox();showPanelClose_->Text="Show close buttons (×)";showPanelClose_->Checked=preferences->ShowPanelCloseButtons;
        SettingRow(controls,1,"Title icons",showPanelIcons_);SettingRow(controls,2,"Options menus",showPanelMenus_);SettingRow(controls,3,"Close buttons",showPanelClose_);
        titleAlignment_=Choice();iconAlignment_=Choice();
        for each(auto choice in gcnew array<ComboBox^>{titleAlignment_,iconAlignment_})choice->Items->AddRange(gcnew array<String^>{"Left","Center","Right"});
        titleAlignment_->SelectedItem=preferences->TitleAlignment;iconAlignment_->SelectedItem=preferences->IconAlignment;
        SettingRow(controls,4,"Title position",titleAlignment_);SettingRow(controls,5,"Icon position",iconAlignment_);
        titleHeight_=gcnew OdysseyLipSync::UI::OdysseyNumericUpDown();iconWidth_=gcnew OdysseyLipSync::UI::OdysseyNumericUpDown();iconHeight_=gcnew OdysseyLipSync::UI::OdysseyNumericUpDown();headerPadding_=gcnew OdysseyLipSync::UI::OdysseyNumericUpDown();headerMargin_=gcnew OdysseyLipSync::UI::OdysseyNumericUpDown();
        auto metrics=gcnew array<NumericUpDown^>{titleHeight_,iconWidth_,iconHeight_,headerPadding_,headerMargin_};
        auto metricNames=gcnew array<String^>{"Title height (px)","Icon width (px)","Icon height (px)","Padding (px)","Margin (px)"};
        auto values=gcnew array<int>{preferences->TitleHeight,preferences->IconWidth,preferences->IconHeight,preferences->HeaderPadding,preferences->HeaderMargin};
        auto minimums=gcnew array<int>{24,8,8,0,0};auto maximums=gcnew array<int>{96,64,64,24,16};
        for(int i=0;i<metrics->Length;++i){metrics[i]->Minimum=minimums[i];metrics[i]->Maximum=maximums[i];metrics[i]->Value=values[i];SettingRow(controls,6+i,metricNames[i],metrics[i]);}
        auto controlNote=gcnew Label();controlNote->Text="Live preview. Heights expand to fit the icon and padding. Values scale with display DPI. Use the Window menu to show hidden panels.";
        controlNote->Dock=DockStyle::Fill;controls->Controls->Add(controlNote,0,11);controls->SetColumnSpan(controlNote,3);controls->RowStyles->Add(gcnew RowStyle(SizeType::Absolute,80));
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
        BuildRigPage();AddPageNode(lipsync,"Character Rig","Character Rig");AddPageNode(lipsync,"Bindings","Bindings");
        for each(auto key in gcnew System::Collections::Generic::List<String^>(pages_->Keys)){auto page=pages_[key];auto scrollable=dynamic_cast<ScrollableControl^>(page);if(scrollable!=nullptr&&scrollable->AutoScroll)page=OdysseyScrollHost::Wrap(page);pages_[key]=page;content_->Controls->Add(page);page->Visible=false;}
        auto footer=gcnew OdysseyLipSync::UI::OdysseyPanel();footer->Dock=DockStyle::Fill;error_=gcnew Label();error_->Dock=DockStyle::Fill;error_->Text=settings_->LoadWarning;footer->Controls->Add(error_);
        auto actions=gcnew OdysseyLipSync::UI::OdysseyFlowLayoutPanel();actions->Dock=DockStyle::Bottom;actions->Height=40;actions->Padding=System::Windows::Forms::Padding(4);actions->FlowDirection=FlowDirection::RightToLeft;
        auto cancel=gcnew OdysseyButton();cancel->Text="Cancel";cancel->DialogResult=System::Windows::Forms::DialogResult::Cancel;cancel->Click+=gcnew EventHandler(this,&ApplicationSettingsForm::CancelSettings);actions->Controls->Add(cancel);CancelButton=cancel;
        auto save=gcnew OdysseyButton();save->Text="Save";save->Click+=gcnew EventHandler(this,&ApplicationSettingsForm::Save);actions->Controls->Add(save);AcceptButton=save;footer->Controls->Add(actions);layout->Controls->Add(footer,1,1);Controls->Add(layout);
        OdysseyThemeManager::Apply(this);error_->ForeColor=OdysseyThemeManager::Palette->Error;ShowGroup("Theme and Colour Palette");PerformLayout();
        pluginWorker_=gcnew BackgroundWorker();pluginWorker_->DoWork+=gcnew DoWorkEventHandler(this,&ApplicationSettingsForm::PluginWork);pluginWorker_->RunWorkerCompleted+=gcnew RunWorkerCompletedEventHandler(this,&ApplicationSettingsForm::PluginReady);
        pluginProbe_=gcnew Timer();pluginProbe_->Interval=300;pluginProbe_->Tick+=gcnew EventHandler(this,&ApplicationSettingsForm::ProbePlugin);
        for each(auto choice in gcnew array<ComboBox^>{theme_,titleAlignment_,iconAlignment_})choice->SelectedIndexChanged+=gcnew EventHandler(this,&ApplicationSettingsForm::PreviewGraphics);
        for each(auto metric in metrics)metric->ValueChanged+=gcnew EventHandler(this,&ApplicationSettingsForm::PreviewGraphics);
        for each(auto toggle in gcnew array<CheckBox^>{showPanelIcons_,showPanelMenus_,showPanelClose_})toggle->CheckedChanged+=gcnew EventHandler(this,&ApplicationSettingsForm::PreviewGraphics);
        graphicsReady_=true;
        project_->TextChanged+=gcnew EventHandler(this,&ApplicationSettingsForm::QueuePluginProbe);FormClosing+=gcnew FormClosingEventHandler(this,&ApplicationSettingsForm::SettingsClosing);QueuePluginProbe(nullptr,EventArgs::Empty);
    }
    OdysseyControlPreferences^ ApplicationSettingsForm::ReadControls()
    {
        auto p=gcnew OdysseyControlPreferences();p->PreviewDnaPath=dna_->Text;p->ShowPanelIcons=showPanelIcons_->Checked;p->ShowPanelMenus=showPanelMenus_->Checked;p->ShowPanelCloseButtons=showPanelClose_->Checked;
        p->TitleAlignment=safe_cast<String^>(titleAlignment_->SelectedItem);p->IconAlignment=safe_cast<String^>(iconAlignment_->SelectedItem);
        p->TitleHeight=Decimal::ToInt32(titleHeight_->Value);p->IconWidth=Decimal::ToInt32(iconWidth_->Value);p->IconHeight=Decimal::ToInt32(iconHeight_->Value);p->HeaderPadding=Decimal::ToInt32(headerPadding_->Value);p->HeaderMargin=Decimal::ToInt32(headerMargin_->Value);return p;
    }
    void ApplicationSettingsForm::ApplyGraphics(String^ theme,OdysseyControlPreferences^ preferences)
    {
        bool changed=theme!=OdysseyThemeManager::Preset;
        if(changed)OdysseyThemeManager::SetPreset(theme);
        OdysseyControlSettings::Apply(preferences);
        if(changed){for each(Form^ form in System::Windows::Forms::Application::OpenForms)OdysseyThemeManager::Apply(form);OdysseyThemeManager::Apply(this);}
    }
    void ApplicationSettingsForm::PreviewGraphics(Object^,EventArgs^)
    {if(graphicsReady_&&!disposed_)ApplyGraphics(safe_cast<String^>(theme_->SelectedItem),ReadControls());}
    void ApplicationSettingsForm::RestoreGraphics()
    {if(!graphicsReady_||graphicsSaved_||graphicsRestored_)return;graphicsRestored_=true;ApplyGraphics(originalTheme_,originalControls_);}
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
        if(disposed_)return;RestoreGraphics();disposed_=true;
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
    {if(installingPlugin_){e->Cancel=true;error_->Text="Plugin installation is in progress. Wait for it to finish before closing Settings.";}else RestoreGraphics();}
    void ApplicationSettingsForm::ShowGroup(String^ name)
    {
        // Retain existing menu/test entry points while exposing the grouped navigation.
        if(name=="Appearance"||name=="Appearance Settings")name="Theme and Colour Palette";
        else if(name=="Unreal Engine")name="Plugin Management";
        else if(name=="Rig and bindings")name="Bindings";
        else if(name=="Application Settings")name="Paths";
        else if(name=="LipSync Settings")name="Frame Rate";
        if(!navigation_->ContainsKey(name))throw gcnew ArgumentException("Unknown settings page: "+name);
        groups_->SelectedItem=name;
    }
    void ApplicationSettingsForm::DrawGroup(Object^,DrawItemEventArgs^ e)
    {
        if(e->Index<0)return;
        String^ title=safe_cast<String^>(groups_->Items[e->Index]);bool section=sections_->Contains(title);
        auto bounds=e->Bounds;auto foreground=OdysseyStandardArtwork::ListItem(groups_,e);
        bounds.X+=section?16:30;bounds.Width-=section?20:34;
        TextRenderer::DrawText(e->Graphics,title,section?groupFont_:groups_->Font,bounds,foreground,TextFormatFlags::Left|TextFormatFlags::VerticalCenter|TextFormatFlags::EndEllipsis);
    }
    void ApplicationSettingsForm::GroupChanged(Object^,EventArgs^)
    {
        if(pages_==nullptr||groups_->SelectedItem==nullptr)return;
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
            auto next=settings_->Copy();next->Editor=editor_->Text;next->Project=project_->Text;next->Mesh=mesh_->Text;
            if(editor_->Text!=settings_->Editor||project_->Text!=settings_->Project||mesh_->Text!=settings_->Mesh)next->Save();
            String^ theme=safe_cast<String^>(theme_->SelectedItem);
            if(theme!=originalTheme_)OdysseyThemeManager::SavePreset(theme);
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
        auto bar=gcnew OdysseyLipSync::UI::OdysseyFlowLayoutPanel();bar->Dock=DockStyle::Top;bar->Height=64;rigPreset_=gcnew OdysseyLipSync::UI::OdysseyComboBox();rigPreset_->DropDownStyle=ComboBoxStyle::DropDownList;rigPreset_->Width=340;rigPreset_->Items->AddRange(gcnew array<String^>{"Current character rig","MetaHuman — standard FDS mapping"});rigPreset_->SelectedIndex=0;rigPreset_->SelectedIndexChanged+=gcnew EventHandler(this,&ApplicationSettingsForm::RigChanged);bar->Controls->Add(rigPreset_);
        for each(String^ text in gcnew array<String^>{"Import rig…","Export rig…"}){auto b=gcnew OdysseyButton();b->Text=text;b->AutoSize=true;b->Click+=gcnew EventHandler(this,&ApplicationSettingsForm::RigFile);bar->Controls->Add(b);}page->Controls->Add(bar);
        rig_=session_->Project->Rig==nullptr?MetaHumanFaceMap::CreatePreviewProfile():PerformanceResourceSerializer::ReadRig(PerformanceResourceSerializer::WriteRig(session_->Project->Rig));BindRig();
    }
    void ApplicationSettingsForm::BindingError(Object^,DataGridViewDataErrorEventArgs^ e){e->ThrowException=false;e->Cancel=true;error_->Text="Enter a valid number for this binding.";}
    void ApplicationSettingsForm::BindRig(){bindingRig_=true;bindings_->DataSource=gcnew System::ComponentModel::BindingList<FacialRigBinding^>(rig_->Bindings);bones_->DataSource=rig_->Bones;bindingRig_=false;}
    void ApplicationSettingsForm::RigChanged(Object^,EventArgs^){if(bindingRig_)return;if(rigPreset_->SelectedIndex==1)rig_=MetaHumanFaceMap::CreatePreviewProfile();else rig_=session_->Project->Rig==nullptr?MetaHumanFaceMap::CreatePreviewProfile():PerformanceResourceSerializer::ReadRig(PerformanceResourceSerializer::WriteRig(session_->Project->Rig));rigDirty_=true;BindRig();}
    void ApplicationSettingsForm::BindingChanged(Object^,DataGridViewCellEventArgs^){if(!bindingRig_)rigDirty_=true;}
    void ApplicationSettingsForm::RigFile(Object^ sender,EventArgs^){try{bool importing=safe_cast<Button^>(sender)->Text->StartsWith("Import");FileDialog^ dialog=importing?safe_cast<FileDialog^>(gcnew OpenFileDialog()):safe_cast<FileDialog^>(gcnew SaveFileDialog());try{dialog->Filter="Odyssey rig profile|*.json";if(dialog->ShowDialog(this)!=System::Windows::Forms::DialogResult::OK)return;if(importing){rig_=PerformanceResourceSerializer::ReadRig(System::IO::File::ReadAllText(dialog->FileName));rigDirty_=true;BindRig();}else{bindings_->EndEdit();rig_->Validate();DialogueProjectSerializer::WriteAtomic(dialog->FileName,PerformanceResourceSerializer::WriteRig(rig_));}}finally{delete dialog;}}catch(Exception^ e){error_->Text=e->Message;}}
}}
