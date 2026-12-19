#include "ApplicationSettingsForm.h"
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
            auto page=gcnew TableLayoutPanel();page->Dock=DockStyle::Fill;page->AutoScroll=true;page->Padding=Padding(16);page->ColumnCount=3;
            page->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Absolute,150));page->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Percent,100));page->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Absolute,84));
            auto heading=gcnew Label();heading->Text=title;heading->Dock=DockStyle::Fill;heading->TextAlign=ContentAlignment::MiddleLeft;page->RowStyles->Add(gcnew RowStyle(SizeType::Absolute,40));page->Controls->Add(heading,0,0);page->SetColumnSpan(heading,3);return page;
        }
        void SettingRow(TableLayoutPanel^ page,int row,String^ label,Control^ editor){
            page->RowStyles->Add(gcnew RowStyle(SizeType::Absolute,40));auto caption=gcnew Label();caption->Text=label;caption->Anchor=AnchorStyles::Left;caption->AutoSize=true;page->Controls->Add(caption,0,row);editor->Dock=DockStyle::Fill;editor->AccessibleName=label;page->Controls->Add(editor,1,row);
        }
        ComboBox^ Choice(){auto c=gcnew ComboBox();c->DropDownStyle=ComboBoxStyle::DropDownList;return c;}
    }
    ApplicationSettingsForm::ApplicationSettingsForm(Application::DocumentSession^ session,Unreal::PreviewSettings^ settings)
    {
        session_=session;settings_=settings->Copy();Text="Application Settings";Size=Drawing::Size(960,520);MinimumSize=Drawing::Size(760,440);StartPosition=FormStartPosition::CenterParent;AutoScaleMode=System::Windows::Forms::AutoScaleMode::Dpi;
        auto layout=gcnew TableLayoutPanel();layout->Dock=DockStyle::Fill;layout->ColumnCount=2;layout->RowCount=2;layout->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Absolute,170));layout->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Percent,100));layout->RowStyles->Add(gcnew RowStyle(SizeType::Percent,100));layout->RowStyles->Add(gcnew RowStyle(SizeType::Absolute,76));
        groups_=gcnew ListBox();groups_->Dock=DockStyle::Fill;groups_->BorderStyle=BorderStyle::None;groups_->IntegralHeight=false;groups_->Items->AddRange(gcnew array<String^>{"Playback","Appearance","Unreal Engine"});groups_->AccessibleName="Settings groups";groups_->SelectedIndexChanged+=gcnew EventHandler(this,&ApplicationSettingsForm::GroupChanged);layout->Controls->Add(groups_,0,0);layout->SetRowSpan(groups_,2);
        content_=gcnew Panel();content_->Dock=DockStyle::Fill;layout->Controls->Add(content_,1,0);pages_=gcnew System::Collections::Generic::Dictionary<String^,Control^>();
        auto playback=SettingsPage("Playback and preview");fps_=Choice();fps_->Items->AddRange(gcnew array<String^>{"30 FPS","60 FPS"});fps_->SelectedIndex=session->PreviewFramesPerSecond==30?0:1;SettingRow(playback,1,"Preview frame rate",fps_);
        speed_=Choice();speed_->Items->AddRange(gcnew array<String^>{"0.25×","0.5×","0.75×","1×","1.25×","1.5×","2×"});auto rates=gcnew array<double>{.25,.5,.75,1,1.25,1.5,2};speed_->SelectedIndex=3;for(int i=0;i<rates->Length;++i)if(Math::Abs(rates[i]-session->PlaybackRate)<.001)speed_->SelectedIndex=i;SettingRow(playback,2,"Playback speed",speed_);
        loop_=gcnew CheckBox();loop_->Checked=session->LoopPlayback;SettingRow(playback,3,"Loop playback",loop_);subtitles_=gcnew CheckBox();subtitles_->Checked=session->ShowSubtitles;SettingRow(playback,4,"Show subtitles",subtitles_);pages_["Playback"]=playback;
        auto appearance=SettingsPage("Application appearance");theme_=Choice();theme_->Items->AddRange(gcnew array<String^>{"Light","Dark","Slate"});theme_->SelectedItem=OdysseyThemeManager::Preset;SettingRow(appearance,1,"Theme preset",theme_);
        auto themeNote=gcnew Label();themeNote->Text="Applies to the application, editors and controls when you save. Your theme is restored on the next launch.\r\n\r\nPanel docking is temporarily disabled. Splitters still resize the workspace.";themeNote->Dock=DockStyle::Fill;appearance->Controls->Add(themeNote,0,2);appearance->SetColumnSpan(themeNote,3);appearance->RowStyles->Add(gcnew RowStyle(SizeType::Absolute,110));pages_["Appearance"]=appearance;
        auto unreal=SettingsPage("Unreal Engine / OdysseyDNA");editor_=gcnew TextBox();project_=gcnew TextBox();mesh_=gcnew TextBox();editor_->Text=settings_->Editor;project_->Text=settings_->Project;mesh_->Text=settings_->Mesh;
        auto fields=gcnew array<TextBox^>{editor_,project_,mesh_};auto labels=gcnew array<String^>{"Unreal editor","Preview project","Face mesh asset"};
        for(int i=0;i<3;++i){SettingRow(unreal,i+1,labels[i],fields[i]);if(i<2){auto browse=gcnew OdysseyButton();browse->Text="Browse…";browse->Dock=DockStyle::Fill;browse->Tag=fields[i];browse->Click+=gcnew EventHandler(this,&ApplicationSettingsForm::Browse);unreal->Controls->Add(browse,2,i+1);}}
        pluginPackage_=gcnew TextBox();pluginPackage_->ReadOnly=true;SettingRow(unreal,4,"Built plugin package",pluginPackage_);
        browsePackage_=gcnew OdysseyButton();browsePackage_->Text="Browse…";browsePackage_->Dock=DockStyle::Fill;browsePackage_->Click+=gcnew EventHandler(this,&ApplicationSettingsForm::BrowsePackage);unreal->Controls->Add(browsePackage_,2,4);
        installPlugin_=gcnew OdysseyButton();installPlugin_->Text="Install Odyssey SDK plugin";installPlugin_->Enabled=false;installPlugin_->AutoSize=true;installPlugin_->Click+=gcnew EventHandler(this,&ApplicationSettingsForm::InstallPlugin);SettingRow(unreal,5,"Project plugin",installPlugin_);
        pluginStatus_=gcnew Label();pluginStatus_->Text="Checking plugin installation…";pluginStatus_->Dock=DockStyle::Fill;unreal->Controls->Add(pluginStatus_,0,6);unreal->SetColumnSpan(pluginStatus_,3);unreal->RowStyles->Add(gcnew RowStyle(SizeType::Absolute,60));
        auto note=gcnew Label();note->Text="OdysseyDNA opens this project or updates its existing Unreal session. Install copies a built plugin into this project's Plugins folder. Enable Odyssey SDK in Unreal's Plugins window and restart Unreal after installation.";note->Dock=DockStyle::Fill;unreal->Controls->Add(note,0,7);unreal->SetColumnSpan(note,3);unreal->RowStyles->Add(gcnew RowStyle(SizeType::Absolute,80));pages_["Unreal Engine"]=unreal;
        BuildRigPage();
        for each(auto page in pages_->Values){content_->Controls->Add(page);page->Visible=false;}
        auto footer=gcnew Panel();footer->Dock=DockStyle::Fill;error_=gcnew Label();error_->Dock=DockStyle::Fill;error_->Text=settings_->LoadWarning;footer->Controls->Add(error_);
        auto actions=gcnew FlowLayoutPanel();actions->Dock=DockStyle::Bottom;actions->Height=40;actions->Padding=System::Windows::Forms::Padding(4);actions->FlowDirection=FlowDirection::RightToLeft;
        auto cancel=gcnew OdysseyButton();cancel->Text="Cancel";cancel->DialogResult=System::Windows::Forms::DialogResult::Cancel;actions->Controls->Add(cancel);CancelButton=cancel;
        auto save=gcnew OdysseyButton();save->Text="Save";save->Click+=gcnew EventHandler(this,&ApplicationSettingsForm::Save);actions->Controls->Add(save);AcceptButton=save;footer->Controls->Add(actions);layout->Controls->Add(footer,1,1);Controls->Add(layout);
        groups_->DrawMode=DrawMode::OwnerDrawFixed;groups_->ItemHeight=OdysseyThemeManager::Scale(this,36);groups_->DrawItem+=gcnew DrawItemEventHandler(this,&ApplicationSettingsForm::DrawGroup);
        groups_->SelectedIndex=0;OdysseyThemeManager::Apply(this);error_->ForeColor=OdysseyThemeManager::Palette->Error;
        pluginWorker_=gcnew BackgroundWorker();pluginWorker_->DoWork+=gcnew DoWorkEventHandler(this,&ApplicationSettingsForm::PluginWork);pluginWorker_->RunWorkerCompleted+=gcnew RunWorkerCompletedEventHandler(this,&ApplicationSettingsForm::PluginReady);
        pluginProbe_=gcnew Timer();pluginProbe_->Interval=300;pluginProbe_->Tick+=gcnew EventHandler(this,&ApplicationSettingsForm::ProbePlugin);
        project_->TextChanged+=gcnew EventHandler(this,&ApplicationSettingsForm::QueuePluginProbe);FormClosing+=gcnew FormClosingEventHandler(this,&ApplicationSettingsForm::SettingsClosing);QueuePluginProbe(nullptr,EventArgs::Empty);
    }
    ApplicationSettingsForm::~ApplicationSettingsForm()
    {
        closing_=true;delete pluginProbe_;if(pluginCancellation_!=nullptr)pluginCancellation_->Cancel();
        if(pluginWorker_!=nullptr&&!pluginWorker_->IsBusy){delete pluginWorker_;delete pluginCancellation_;}
    }
    void ApplicationSettingsForm::QueuePluginProbe(Object^,EventArgs^)
    {if(closing_||installingPlugin_)return;installPlugin_->Enabled=false;pluginProbe_->Stop();pluginProbe_->Start();}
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
        pages_["Unreal Engine"]->Enabled=false;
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
        pages_["Unreal Engine"]->Enabled=true;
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
    void ApplicationSettingsForm::SettingsClosing(Object^,FormClosingEventArgs^ e)
    {if(installingPlugin_){e->Cancel=true;error_->Text="Plugin installation is in progress. Wait for it to finish before closing Settings.";}}
    void ApplicationSettingsForm::ShowGroup(String^ name){groups_->SelectedItem=name;}
    void ApplicationSettingsForm::DrawGroup(Object^,DrawItemEventArgs^ e)
    {
        if(e->Index<0)return;auto p=OdysseyThemeManager::Palette;bool selected=(e->State&DrawItemState::Selected)==DrawItemState::Selected;
        e->Graphics->FillRectangle(OdysseyDrawing::Brush(selected?p->Selected:p->Panel),e->Bounds);
        if(selected)e->Graphics->FillRectangle(OdysseyDrawing::Brush(p->Accent),Rectangle(e->Bounds.X,e->Bounds.Y,3,e->Bounds.Height));
        auto bounds=e->Bounds;bounds.X+=12;bounds.Width-=16;TextRenderer::DrawText(e->Graphics,safe_cast<String^>(groups_->Items[e->Index]),groups_->Font,bounds,p->Text,TextFormatFlags::Left|TextFormatFlags::VerticalCenter|TextFormatFlags::EndEllipsis);e->DrawFocusRectangle();
    }
    void ApplicationSettingsForm::GroupChanged(Object^,EventArgs^){if(pages_==nullptr||groups_->SelectedItem==nullptr)return;for each(auto pair in pages_)pair.Value->Visible=pair.Key==safe_cast<String^>(groups_->SelectedItem);}
    void ApplicationSettingsForm::Browse(Object^ sender,EventArgs^){auto field=safe_cast<TextBox^>(safe_cast<Control^>(sender)->Tag);auto dialog=gcnew OpenFileDialog();try{dialog->Filter=field==editor_?"Unreal editor|UnrealEditor.exe":"Unreal project|*.uproject";if(dialog->ShowDialog(this)==System::Windows::Forms::DialogResult::OK)field->Text=dialog->FileName;}finally{delete dialog;}}
    void ApplicationSettingsForm::Save(Object^,EventArgs^)
    {
        if(installingPlugin_){error_->Text="Wait for plugin installation to finish before saving Settings.";return;}
        try {
            if(!bindings_->EndEdit())throw gcnew InvalidOperationException("Correct the selected binding before saving.");rig_->Validate();
            auto next=settings_->Copy();next->Editor=editor_->Text;next->Project=project_->Text;next->Mesh=mesh_->Text;
            if(editor_->Text!=settings_->Editor||project_->Text!=settings_->Project||mesh_->Text!=settings_->Mesh)next->Save();
            String^ theme=safe_cast<String^>(theme_->SelectedItem);OdysseyThemeManager::SavePreset(theme);OdysseyThemeManager::SetPreset(theme);
            session_->PreviewFramesPerSecond=fps_->SelectedIndex==0?30:60;session_->PlaybackRate=(gcnew array<double>{.25,.5,.75,1,1.25,1.5,2})[speed_->SelectedIndex];session_->LoopPlayback=loop_->Checked;session_->ShowSubtitles=subtitles_->Checked;
            if(rigDirty_){String^ before=session_->Snapshot();session_->Project->Rig=PerformanceResourceSerializer::ReadRig(PerformanceResourceSerializer::WriteRig(rig_));session_->CommitProperties(before);}
            settings_=next;DialogResult=System::Windows::Forms::DialogResult::OK;Close();
        }catch(Exception^ error){error_->Text=error->Message;}
    }
    void ApplicationSettingsForm::BuildRigPage(){
        groups_->Items->Add("Rig and bindings");auto page=gcnew Panel();page->Dock=DockStyle::Fill;page->Padding=System::Windows::Forms::Padding(8);pages_["Rig and bindings"]=page;
        auto tabs=gcnew OdysseyTabControl();auto map=gcnew TabPage("Control bindings");auto topology=gcnew TabPage("Facial topology");tabs->TabPages->Add(map);tabs->TabPages->Add(topology);map->Padding=System::Windows::Forms::Padding(2);topology->Padding=System::Windows::Forms::Padding(2);page->Controls->Add(tabs);
        bindings_=gcnew OdysseyDataGrid();bindings_->ReadOnly=false;bindings_->DataError+=gcnew DataGridViewDataErrorEventHandler(this,&ApplicationSettingsForm::BindingError);bindings_->AutoGenerateColumns=false;map->Controls->Add(bindings_);for each(String^ name in gcnew array<String^>{"Source","Target","Scale","Offset","Invert","Minimum","Maximum"}){DataGridViewColumn^ c=name=="Invert"?safe_cast<DataGridViewColumn^>(gcnew DataGridViewCheckBoxColumn()):safe_cast<DataGridViewColumn^>(gcnew DataGridViewTextBoxColumn());c->Name=name;c->HeaderText=name;c->DataPropertyName=name;c->Width=name=="Source"||name=="Target"?190:68;bindings_->Columns->Add(c);}bindings_->CellValueChanged+=gcnew DataGridViewCellEventHandler(this,&ApplicationSettingsForm::BindingChanged);
        bones_=gcnew OdysseyDataGrid();bones_->ReadOnly=true;bones_->AutoGenerateColumns=false;for each(String^ name in gcnew array<String^>{"Name","Region","Side"}){auto c=gcnew DataGridViewTextBoxColumn();c->HeaderText=name;c->DataPropertyName=name;c->AutoSizeMode=DataGridViewAutoSizeColumnMode::Fill;bones_->Columns->Add(c);}topology->Controls->Add(bones_);
        auto bar=gcnew FlowLayoutPanel();bar->Dock=DockStyle::Top;bar->Height=64;rigPreset_=gcnew ComboBox();rigPreset_->DropDownStyle=ComboBoxStyle::DropDownList;rigPreset_->Width=340;rigPreset_->Items->AddRange(gcnew array<String^>{"Current character rig","MetaHuman — standard FDS mapping"});rigPreset_->SelectedIndex=0;rigPreset_->SelectedIndexChanged+=gcnew EventHandler(this,&ApplicationSettingsForm::RigChanged);bar->Controls->Add(rigPreset_);
        for each(String^ text in gcnew array<String^>{"Import rig…","Export rig…"}){auto b=gcnew OdysseyButton();b->Text=text;b->AutoSize=true;b->Click+=gcnew EventHandler(this,&ApplicationSettingsForm::RigFile);bar->Controls->Add(b);}page->Controls->Add(bar);
        rig_=session_->Project->Rig==nullptr?MetaHumanFaceMap::CreatePreviewProfile():PerformanceResourceSerializer::ReadRig(PerformanceResourceSerializer::WriteRig(session_->Project->Rig));BindRig();
    }
    void ApplicationSettingsForm::BindingError(Object^,DataGridViewDataErrorEventArgs^ e){e->ThrowException=false;e->Cancel=true;error_->Text="Enter a valid number for this binding.";}
    void ApplicationSettingsForm::BindRig(){bindingRig_=true;bindings_->DataSource=gcnew System::ComponentModel::BindingList<FacialRigBinding^>(rig_->Bindings);bones_->DataSource=rig_->Bones;bindingRig_=false;}
    void ApplicationSettingsForm::RigChanged(Object^,EventArgs^){if(bindingRig_)return;if(rigPreset_->SelectedIndex==1)rig_=MetaHumanFaceMap::CreatePreviewProfile();else rig_=session_->Project->Rig==nullptr?MetaHumanFaceMap::CreatePreviewProfile():PerformanceResourceSerializer::ReadRig(PerformanceResourceSerializer::WriteRig(session_->Project->Rig));rigDirty_=true;BindRig();}
    void ApplicationSettingsForm::BindingChanged(Object^,DataGridViewCellEventArgs^){if(!bindingRig_)rigDirty_=true;}
    void ApplicationSettingsForm::RigFile(Object^ sender,EventArgs^){try{bool importing=safe_cast<Button^>(sender)->Text->StartsWith("Import");FileDialog^ dialog=importing?safe_cast<FileDialog^>(gcnew OpenFileDialog()):safe_cast<FileDialog^>(gcnew SaveFileDialog());try{dialog->Filter="Odyssey rig profile|*.json";if(dialog->ShowDialog(this)!=System::Windows::Forms::DialogResult::OK)return;if(importing){rig_=PerformanceResourceSerializer::ReadRig(System::IO::File::ReadAllText(dialog->FileName));rigDirty_=true;BindRig();}else{bindings_->EndEdit();rig_->Validate();DialogueProjectSerializer::WriteAtomic(dialog->FileName,PerformanceResourceSerializer::WriteRig(rig_));}}finally{delete dialog;}}catch(Exception^ e){error_->Text=e->Message;}}
}}
