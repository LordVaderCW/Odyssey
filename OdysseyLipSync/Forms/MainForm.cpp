#include "AnimationGenerationForm.h"
#include "MainForm.h"
#include "../UI/OdysseyNavigation.h"
#include "NewProjectForm.h"
#include "../Application/ProjectLoader.h"
#include "../Application/ApplicationPaths.h"
#include "ApplicationSettingsForm.h"
#include "DiagnosticsForm.h"
#include "AboutForm.h"
#include "PhonemeEditorForm.h"
#include "../Interoperability/AudioImporter.h"
#include "AudioMatchForm.h"
#include "RecordingPreviewForm.h"
#include "UpperFaceEditorForm.h"
#include "../Rendering/MetaHumanSchematicPose.h"
using namespace System::IO;
using namespace OdysseyLipSync::UI;
using namespace System::Drawing;
using namespace Odyssey::Classes::Systems::Dialogue::Script;
using namespace Odyssey::Classes::Systems::Dialogue::Serialization;
using namespace Odyssey::Classes::Systems::Dialogue::Audio;
using namespace Odyssey::Classes::Systems::Dialogue::Providers;
using namespace Odyssey::Classes::Systems::Dialogue::Animation;
namespace OdysseyLipSync { namespace Forms {
    // Drives the real modal New command during the explicit off-screen UI verification.
    ref class NewProjectVerification sealed
    {
    public:
        String^ Location;
        void Complete(Object^ sender,EventArgs^)
        {
            NewProjectForm^ dialog=nullptr;
            for each(Form^ form in System::Windows::Forms::Application::OpenForms)
                if(dynamic_cast<NewProjectForm^>(form)!=nullptr){dialog=safe_cast<NewProjectForm^>(form);break;}
            if(dialog==nullptr)return;
            safe_cast<System::Windows::Forms::Timer^>(sender)->Stop();
            dialog->Location=Point(-30000,-30000);
            dialog->Controls->Find("ProjectLocation",true)[0]->Text=Location;
            dialog->Controls->Find("ProjectName",true)[0]->Text="New project";
            safe_cast<Button^>(dialog->Controls->Find("CreateProject",true)[0])->PerformClick();
        }
    };
    namespace {
        TabPage^ Page(TabControl^ tabs, String^ title, Control^ content)
        {
            TabPage^ page = gcnew TabPage(title); page->Padding = Padding(3); if(dynamic_cast<TreeView^>(content)!=nullptr||dynamic_cast<ListView^>(content)!=nullptr||dynamic_cast<ListBox^>(content)!=nullptr||dynamic_cast<TextBoxBase^>(content)!=nullptr||dynamic_cast<DataGridView^>(content)!=nullptr)content=OdysseyScrollHost::Wrap(content);content->Dock = DockStyle::Fill;
            page->Controls->Add(content); tabs->TabPages->Add(page); return page;
        }
        SplitContainer^ Split(Orientation orientation, int width, int height, int distance)
        {
            auto split = gcnew OdysseyLipSync::UI::OdysseySplitContainer(); split->Size = Drawing::Size(width, height); split->Orientation = orientation;
            split->SplitterDistance = distance; split->Dock = DockStyle::Fill; split->SplitterWidth = 5; return split;
        }
        TextBox^ ReportBox() { auto box = gcnew OdysseyLipSync::UI::OdysseyTextBox(); box->Multiline = true; box->ReadOnly = true; box->ScrollBars = ScrollBars::Both; box->WordWrap = false; return box; }
    }
    MainForm::MainForm()
    {
        KeyPreview=true;DoubleBuffered=true;
        Icon=Odyssey::Classes::Global::Application::SdkBranding::CreateIcon(Odyssey::Classes::Global::Application::OdysseyBrandAsset::LipSyncIcon);
        recentProjects_=gcnew Application::RecentProjects(Path::Combine(Environment::GetFolderPath(Environment::SpecialFolder::LocalApplicationData),"OdysseyLipSync","recent-projects.json"));
        session_ = gcnew Application::DocumentSession();
        unrealPreview_=gcnew Unreal::PreviewController(session_,gcnew Unreal::PreviewSettings());
        Text = "OdysseyLipSync"; Name = "OdysseyLipSyncMainForm";
        AutoScaleMode = System::Windows::Forms::AutoScaleMode::Dpi;
        // WinForms CenterScreen follows the pointer. Use the primary working
        // area, including its taskbar offsets, only for initial placement.
        auto area=Screen::PrimaryScreen->WorkingArea;
        MinimumSize=Drawing::Size(1024,640);
        Size=Drawing::Size(Math::Min(1680,area.Width-80),Math::Min(950,area.Height-80));
        StartPosition=FormStartPosition::Manual;
        Location=Point(area.Left+Math::Max(0,(area.Width-Width)/2),area.Top+Math::Max(0,(area.Height-Height)/2));
        commands_=gcnew OdysseyCommandManager();commands_->Checked=gcnew Func<String^,bool>(this,&MainForm::CommandChecked);Font=OdysseyThemeManager::Font;BackColor=OdysseyThemeManager::Palette->Background;
        BuildWorkspace(); BuildMenus();
        status_ = gcnew OdysseyLipSync::UI::OdysseyStatusBar(); statusText_ = gcnew OdysseyLipSync::UI::OdysseyStatusItem("Ready"); statusText_->Spring = true;statusText_->AutoToolTip=true; statusText_->TextAlign = ContentAlignment::MiddleLeft;
        progress_ = gcnew OdysseyLipSync::UI::OdysseyToolStripProgressBar(); progress_->Visible = true;progress_->Width=140;progress_->ToolTipText="Processing progress"; status_->Items->Add(progress_);status_->Items->Add(statusText_);versions_=gcnew OdysseyLipSync::UI::OdysseyStatusItem();pluginVersion_="unavailable";try{String^ descriptor=Path::Combine(Path::GetDirectoryName(unrealPreview_->Settings->Project),"Plugins/OdysseySDK/OdysseySDK.uplugin");if(File::Exists(descriptor)&&(gcnew FileInfo(descriptor))->Length<65536){auto metadata=(gcnew System::Web::Script::Serialization::JavaScriptSerializer())->Deserialize<System::Collections::Generic::Dictionary<String^,Object^>^>(File::ReadAllText(descriptor));Object^ value=nullptr;if(metadata->TryGetValue("VersionName",value))pluginVersion_=Convert::ToString(value);}}catch(Exception^){};status_->Items->Add(versions_);
        versionPrefix_="LipSync: "+System::Reflection::Assembly::GetExecutingAssembly()->GetName()->Version->ToString(3)+" | SDK: "+Odyssey::Classes::Systems::Dialogue::Script::DialogueProject::typeid->Assembly->GetName()->Version->ToString(3)+" | UE Plugin: ";
        Controls->Add(status_); Controls->Add(toolbar_); Controls->Add(menu_); MainMenuStrip = menu_;
        timer_ = gcnew Timer(); timer_->Interval = 100; timer_->Tick += gcnew EventHandler(this, &MainForm::Tick);
        worker_ = gcnew BackgroundWorker(); worker_->WorkerSupportsCancellation = true; worker_->WorkerReportsProgress = true;
        worker_->DoWork += gcnew DoWorkEventHandler(this, &MainForm::LoadAudio); worker_->RunWorkerCompleted += gcnew RunWorkerCompletedEventHandler(this, &MainForm::AudioLoaded);
        worker_->ProgressChanged += gcnew ProgressChangedEventHandler(this, &MainForm::ProcessingProgress);
        session_->CurvesChanged += gcnew EventHandler(this,&MainForm::RefreshCurves);
        session_->GenerationSettingsChanged += gcnew EventHandler(this,&MainForm::RefreshCurves);
        session_->Changed += gcnew EventHandler(this, &MainForm::RefreshDocument); session_->PositionChanged += gcnew EventHandler(this, &MainForm::RefreshPosition);
        FormClosing += gcnew FormClosingEventHandler(this, &MainForm::Closing);
        // Theme the host once. The production workspace themes its own controls
        // before attachment, so it need not repeat the entire traversal here.
        OdysseyThemeManager::Apply(this);
        production_=gcnew OdysseyLipSync::Controls::ProductionWorkflowControl(session_);
        production_->EditorCommand+=gcnew Action<String^>(this,&MainForm::RunCommand);
        production_->PreviewRequested+=gcnew EventHandler(this,&MainForm::ProductionPreview);
        production_->BeforePreview=gcnew Func<bool>(this,&MainForm::ConfirmSave);
        production_->ProjectOpenRequested=gcnew Action<String^>(this,&MainForm::OpenProject);
        production_->WorkspaceChanged+=gcnew EventHandler(this,&MainForm::RefreshDocument);
        Controls->Add(production_); Controls->SetChildIndex(production_,0); ShowProduction();
        ResetLayout();RefreshStatus();
        Log("C++/CLI host connected directly to Odyssey.dll. Acoustic word matching uses the optional local speech worker.");
    }
    void MainForm::OnLoad(EventArgs^ e)
    {
        Form::OnLoad(e);
        // Load runs after initial DPI/layout setup and before native visibility.
        // Shown is too late: restoring there exposes the default workspace first.
        if(!verificationMode_)production_->RestoreLayout();
        scheduler_=gcnew PlaybackScheduler(gcnew EventHandler(this,&MainForm::Tick));
        RefreshStatus();UpdateTimerInterval();
    }
    void MainForm::OnResizeBegin(EventArgs^ e)
    { Form::OnResizeBegin(e); }
    void MainForm::OnResizeEnd(EventArgs^ e)
    { Form::OnResizeEnd(e); }
    void MainForm::OnResize(EventArgs^ e)
    { Form::OnResize(e); }
    bool MainForm::HandlePlaybackKey(Control^ focusRoot,KeyEventArgs^ e,bool keyUp)
    {
        if(keyUp)
        {
            if(e->KeyCode==Keys::Space&&spaceHeld_){spaceHeld_=false;e->Handled=true;e->SuppressKeyPress=true;return true;}
            return false;
        }
        if(e->KeyCode==Keys::Space && e->Modifiers==Keys::None)
        {
            Control^ focused=focusRoot;
            while(true){Control^ child=nullptr;for each(Control^ candidate in focused->Controls)if(candidate->ContainsFocus){child=candidate;break;}if(child==nullptr)break;focused=child;}
            auto text=dynamic_cast<TextBoxBase^>(focused);
            bool editing=text!=nullptr&&!text->ReadOnly;
            for(Control^ c=focused;c!=nullptr&&c!=focusRoot;c=c->Parent)
            {
                auto combo=dynamic_cast<ComboBox^>(c);auto grid=dynamic_cast<DataGridView^>(c);
                if(dynamic_cast<NumericUpDown^>(c)!=nullptr || dynamic_cast<OdysseyPropertyInspector^>(c)!=nullptr ||
                   (combo!=nullptr&&(combo->DropDownStyle!=ComboBoxStyle::DropDownList||combo->DroppedDown)) ||
                   (grid!=nullptr&&grid->IsCurrentCellInEditMode))editing=true;
            }
            if(!editing&&CanCommand("play"))
            {
                e->Handled=true;e->SuppressKeyPress=true;
                if(!spaceHeld_){spaceHeld_=true;RunCommand(session_->IsPlaying?"pause":"play");}
                return true;
            }
        }
        return false;
    }
    void MainForm::OnKeyDown(KeyEventArgs^ e)
    {if(!HandlePlaybackKey(this,e,false))Form::OnKeyDown(e);}
    void MainForm::OnKeyUp(KeyEventArgs^ e)
    {if(!HandlePlaybackKey(this,e,true))Form::OnKeyUp(e);}
    void MainForm::OnDeactivate(EventArgs^ e) {spaceHeld_=false;Form::OnDeactivate(e);}
    void MainForm::ShowProduction() { productionActive_=true; production_->FollowSession(); production_->Visible=true; outer_->Visible=false; menu_->Visible=true; toolbar_->Visible=true; RefreshDocument(this,EventArgs::Empty); }
    void MainForm::ShowDialogueTools()
    {
        if(dialogueTools_==nullptr){
            auto split=Split(Orientation::Vertical,760,400,440);split->Panel1MinSize=180;split->Panel2MinSize=180;
            auto listHost=OdysseyScrollHost::Wrap(dialogueList_);listHost->Dock=DockStyle::Fill;split->Panel1->Controls->Add(listHost);
            split->Panel1->Controls->Add(filter_);split->Panel2->Controls->Add(properties_);dialogueTools_=split;
        }
        production_->ShowDocument("Dialogue resources",dialogueTools_);
    }
    void MainForm::OpenProduction(String^ path) { OpenProject(path); }
    void MainForm::OpenProject(String^ path)
    {
        if(worker_->IsBusy || production_->IsBusy) throw gcnew InvalidOperationException("Wait for processing to finish before opening another project.");
        path=Path::GetFullPath(path);
        if(!ConfirmSave())return;
        production_->SavePendingEdits();
        if(screenplayWindow_!=nullptr&&!screenplayWindow_->IsDisposed){screenplayWindow_->Close();if(!screenplayWindow_->IsDisposed)return;}
        session_->Pause();job_="project";loadingProject_=session_->Project;loadingRevision_=session_->EditRevision;lastProjectError_=nullptr;
        delete speechCancellation_;speechCancellation_=gcnew System::Threading::CancellationTokenSource();
        progress_->Style=ProgressBarStyle::Marquee;statusText_->Text="Opening "+Path::GetFileName(path)+"…";
        production_->SetProjectLoading(true);outer_->Enabled=false;
        OdysseyUiDispatcher::StartWorker(worker_,path);commands_->Refresh();
    }
    void MainForm::ProjectLoaded(RunWorkerCompletedEventArgs^ e)
    {
        try {
            if(e->Cancelled||worker_->CancellationPending||(speechCancellation_!=nullptr&&speechCancellation_->IsCancellationRequested))throw gcnew OperationCanceledException("Project loading cancelled; the current project was kept.");
            if(e->Error!=nullptr)throw e->Error;
            if(session_->Project!=loadingProject_||session_->EditRevision!=loadingRevision_)throw gcnew InvalidOperationException("The project changed while loading. The new result was discarded to preserve your edits.");
            auto loaded=safe_cast<Application::PreparedProject^>(e->Result);
            lastMatch_=nullptr;lastMatchAudio_=nullptr;lastMatchProject_=nullptr;generationSnapshot_=nullptr;
            productionActive_=true;production_->InstallProject(loaded);
            production_->Visible=true;outer_->Visible=false;menu_->Visible=true;toolbar_->Visible=true;
            RefreshDocument(nullptr,EventArgs::Empty);RememberProject(loaded->RequestedPath);
            if(!String::IsNullOrEmpty(loaded->Warning))Log(loaded->Warning);
            Log("Opened "+loaded->RequestedPath);
        }catch(Exception^ error){lastProjectError_=error;statusText_->Text=error->Message;if(verificationMode_||dynamic_cast<OperationCanceledException^>(error)!=nullptr)Log(error->Message);else Report(error);}
        finally {loadingProject_=nullptr;production_->SetProjectLoading(false);outer_->Enabled=true;commands_->Refresh();}
    }
    void MainForm::WaitForProjectLoad()
    {
        auto clock=System::Diagnostics::Stopwatch::StartNew();
        while((worker_->IsBusy||production_->HasBackgroundWork)&&clock->Elapsed.TotalSeconds<60){System::Windows::Forms::Application::DoEvents();System::Threading::Thread::Sleep(5);}
        System::Windows::Forms::Application::DoEvents();
        if(worker_->IsBusy||production_->HasBackgroundWork)throw gcnew TimeoutException("Project loading did not finish.");
        if(lastProjectError_!=nullptr)throw lastProjectError_;
    }
    void MainForm::RememberProject(String^ path)
    {
        if(verificationMode_||String::IsNullOrWhiteSpace(path))return;
        try { recentProjects_->Remember(path); }
        catch(Exception^ error) { Log("Could not save previous-project history: "+error->Message); }
    }
    void MainForm::RefreshRecentProjects(Object^,EventArgs^)
    {
        while(recentMenu_->DropDownItems->Count>0)delete recentMenu_->DropDownItems[0];
        int number=0;
        for each(String^ path in recentProjects_->Paths)
        {
            String^ name=String::Equals(Path::GetFileName(path),"production.json",StringComparison::OrdinalIgnoreCase)?Path::GetFileName(Path::GetDirectoryName(path)):Path::GetFileNameWithoutExtension(path);
            auto item=gcnew OdysseyLipSync::UI::OdysseyMenuItem("&"+(++number).ToString()+" "+name->Replace("&","&&"));item->Tag=path;item->ToolTipText=path;
            item->Enabled=File::Exists(path)&&(worker_==nullptr||!worker_->IsBusy)&&(production_==nullptr||!production_->IsBusy);
            item->Click+=gcnew EventHandler(this,&MainForm::OpenRecentProject);recentMenu_->DropDownItems->Add(item);
        }
        if(number==0){auto empty=gcnew OdysseyLipSync::UI::OdysseyMenuItem("No previous projects");empty->Enabled=false;recentMenu_->DropDownItems->Add(empty);}
        else {recentMenu_->DropDownItems->Add(gcnew OdysseyLipSync::UI::OdysseyMenuSeparator());recentMenu_->DropDownItems->Add("Clear history",nullptr,gcnew EventHandler(this,&MainForm::ClearRecentProjects));}
    }
    void MainForm::OpenRecentProject(Object^ sender,EventArgs^)
    { try { OpenProject(safe_cast<String^>(safe_cast<ToolStripItem^>(sender)->Tag)); } catch(Exception^ error){Report(error);} }
    void MainForm::ClearRecentProjects(Object^,EventArgs^)
    { try {recentProjects_->Clear();RefreshRecentProjects(nullptr,EventArgs::Empty);}catch(Exception^ error){Report(error);} }
    void MainForm::PresentProduction(String^ path) { OpenProduction(path); }
    void MainForm::BeginProductionPreview(Object^,EventArgs^) { production_->PreviewSelected(); }
    void MainForm::VerifyUnrealPreview(String^ path,String^ evidenceDirectory)
    {
        verificationMode_=true;Directory::CreateDirectory(evidenceDirectory);
        ShowInTaskbar=false;StartPosition=FormStartPosition::Manual;Location=Point(-30000,-30000);Show();OpenProject(path);WaitForProjectLoad();
        auto clock=System::Diagnostics::Stopwatch::StartNew();
        while(production_->IsBusy&&clock->Elapsed.TotalSeconds<60){System::Windows::Forms::Application::DoEvents();System::Threading::Thread::Sleep(10);}
        if(production_->IsBusy||session_->Audio==nullptr||session_->Animation==nullptr)throw gcnew InvalidOperationException("Native test requires loaded audio and animation.");
        auto report=gcnew System::Text::StringBuilder();auto json=gcnew System::Web::Script::Serialization::JavaScriptSerializer();
        String^ endpoint;auto initial=Unreal::FacePreviewBridge::FindEditor(unrealPreview_->Settings->Project,endpoint);
        int initialId=initial==nullptr?0:initial->Id;delete initial;
        report->AppendLine(initialId==0?"Mode: launch from closed":"Mode: reconnect to running editor");
        session_->Stop();commands_->Invoke("metaHumanPreview");clock->Restart();
        while(!unrealPreview_->PreviewReady&&clock->Elapsed.TotalSeconds<600)
        {
            System::Windows::Forms::Application::DoEvents();System::Threading::Thread::Sleep(20);
            if(unrealPreview_->PreviewFailed)throw gcnew InvalidOperationException(unrealPreview_->PreviewStatus);
        }
        if(!unrealPreview_->PreviewReady)throw gcnew TimeoutException(unrealPreview_->PreviewStatus);
        int editorId=unrealPreview_->EditorProcessId;
        if(initialId!=0&&editorId!=initialId)throw gcnew InvalidOperationException("Reconnect launched a duplicate editor.");
        report->AppendLine("PASS: OdysseyDNA command reached ready Unreal editor PID "+editorId+" without a preview form.");
        if(session_->IsPlaying)throw gcnew InvalidOperationException("Opening OdysseyDNA unexpectedly started playback.");
        System::Collections::Generic::Dictionary<String^,Object^>^ native=nullptr;
        // Verify real playhead seeks, subtitles and deformed joint acknowledgements, not just file writes.
        for each(double position in gcnew array<double>{2.2,11.3,30.0,.5})
        {
            session_->Seek(position);clock->Restart();bool acknowledged=false;
            while(!acknowledged&&clock->Elapsed.TotalSeconds<10)
            {
                System::Windows::Forms::Application::DoEvents();System::Threading::Thread::Sleep(20);
                try
                {
                    native=json->Deserialize<System::Collections::Generic::Dictionary<String^,Object^>^>(File::ReadAllText(unrealPreview_->FramePath+".status.json"));
                    acknowledged=Convert::ToBoolean(native["ReadyForPlayback"])&&Math::Abs(Convert::ToDouble(native["Seconds"])-position)<.025&&Object::Equals(native["Subtitle"],session_->Subtitle);
                }
                catch(System::IO::IOException^){ }
                catch(ArgumentException^){ }
            }
            if(!acknowledged)throw gcnew InvalidOperationException("Unreal did not acknowledge seek/subtitle at "+position.ToString(System::Globalization::CultureInfo::InvariantCulture));
            report->AppendLine(String::Format(System::Globalization::CultureInfo::InvariantCulture,"PASS: seek {0:F3}s; subtitle {1}; jaw {2}",position,native["Subtitle"],native["Jaw"]));
        }
        Object^ character=native["CharacterInstance"];
        commands_->Invoke("metaHumanPreview");commands_->Invoke("metaHumanPreview");clock->Restart();
        while((unrealPreview_->Busy||!unrealPreview_->PreviewReady)&&clock->Elapsed.TotalSeconds<30){System::Windows::Forms::Application::DoEvents();System::Threading::Thread::Sleep(20);}
        if(unrealPreview_->Busy||!unrealPreview_->PreviewReady||unrealPreview_->EditorProcessId!=editorId)throw gcnew InvalidOperationException("Repeated OdysseyDNA command did not reuse the editor.");
        // Read through the same transient replacement window as the production bridge.
        bool read=false;clock->Restart();while(!read&&clock->Elapsed.TotalSeconds<5){try{native=json->Deserialize<System::Collections::Generic::Dictionary<String^,Object^>^>(File::ReadAllText(unrealPreview_->FramePath+".status.json"));read=true;}catch(System::IO::IOException^){System::Windows::Forms::Application::DoEvents();System::Threading::Thread::Sleep(20);}}
        if(!read||!Object::Equals(character,native["CharacterInstance"]))throw gcnew InvalidOperationException("Reopening rebuilt the character.");
        report->AppendLine("PASS: repeat clicks reused the editor and character instance "+character+".");
        commands_->Invoke("play");clock->Restart();double start=session_->Position;
        while(session_->Position<start+1.0&&clock->Elapsed.TotalSeconds<5){System::Windows::Forms::Application::DoEvents();System::Threading::Thread::Sleep(10);}
        commands_->Invoke("pause");if(session_->Position<start+1.0||session_->IsPlaying)throw gcnew InvalidOperationException("Playback/pause failed during Unreal connection.");
        report->AppendLine("PASS: application transport advanced the common playback clock and paused.");
        commands_->Invoke("stop");clock->Restart();bool stopped=false;
        while(!stopped&&clock->Elapsed.TotalSeconds<10)
        {
            System::Windows::Forms::Application::DoEvents();System::Threading::Thread::Sleep(20);
            try{native=json->Deserialize<System::Collections::Generic::Dictionary<String^,Object^>^>(File::ReadAllText(unrealPreview_->FramePath+".status.json"));stopped=Math::Abs(Convert::ToDouble(native["Seconds"]))<.001;}catch(System::IO::IOException^){ }
        }
        if(!stopped)throw gcnew InvalidOperationException("Unreal did not follow Stop back to zero.");
        report->AppendLine("PASS: Stop reset the application and Unreal playheads to zero.");
        File::WriteAllText(Path::Combine(evidenceDirectory,"unreal-preview.txt"),report->ToString());
        File::WriteAllText(Path::Combine(evidenceDirectory,"unreal-final-status.json"),json->Serialize(native));
    }
    void MainForm::VerifyProductionSources(String^ directory,String^ script,String^ audio)
    {
        verificationMode_=true; ShowProduction(); ShowInTaskbar=false; StartPosition=FormStartPosition::Manual; Location=Point(-30000,-30000); Show();
        production_->VerifyFromSources(directory,script,audio);
    }
    void MainForm::VerifyProduction(String^ path,String^ evidenceDirectory)
    {
        verificationMode_=true; OpenProject(path);WaitForProjectLoad(); ShowInTaskbar=false; StartPosition=FormStartPosition::Manual; Location=Point(-30000,-30000); Show();
        if(Text->StartsWith("Untitled"))throw gcnew InvalidOperationException("Opened production did not set the window title before loading animation.");
        auto clock=System::Diagnostics::Stopwatch::StartNew();
        while(production_->IsBusy && clock->Elapsed.TotalSeconds<40) { System::Windows::Forms::Application::DoEvents(); System::Threading::Thread::Sleep(10); }
        System::Windows::Forms::Application::DoEvents();
        if(production_->IsBusy || session_->Audio==nullptr || session_->Animation==nullptr || session_->SelectedLine->Phonemes->Estimated) throw gcnew InvalidOperationException("Guided acoustic preview did not load.");
        session_->Seek(20.5);session_->Play();clock->Restart();
        while(session_->Position<=20.5&&clock->Elapsed.TotalSeconds<5){System::Windows::Forms::Application::DoEvents();System::Threading::Thread::Sleep(10);session_->Tick();}session_->Pause();
        if(session_->Position<=20.5) throw gcnew InvalidOperationException("Audio playback clock did not advance.");
        Directory::CreateDirectory(evidenceDirectory); production_->Verify(evidenceDirectory);
        for each(String^ command in gcnew array<String^>{"workflow:audio","workflow:match","workflow:generate","editAnimation","play"})
            if(!CanCommand(command))throw gcnew InvalidOperationException("Reopened project command stayed disabled: "+command);
        File::WriteAllText(Path::Combine(evidenceDirectory,"project-reopen.txt"),"PASS: project Open automatically loaded saved audio and animation; audio, matching, generation, animation editing and playback commands are available.");
        File::WriteAllText(Path::Combine(evidenceDirectory,"production-verified.txt"),String::Format("PASS: guided preview loaded {0} acoustic phoneme intervals and {1} curves; MP3 playback clock advanced to {2:F3}s.",session_->SelectedLine->Phonemes->Items->Count,session_->Animation->Curves->Count,session_->Position));
        clock->Restart();for(int i=0;i<240;++i){session_->Seek(i/5.0);System::Windows::Forms::Application::DoEvents();}
        File::WriteAllText(Path::Combine(evidenceDirectory,"scrub-timing.txt"),String::Format("240 seeks with the guided UI and message loop: {0:F1} ms total ({1:F2} ms average).",clock->Elapsed.TotalMilliseconds,clock->Elapsed.TotalMilliseconds/240));
        session_->Stop();
        for each(Drawing::Size size in gcnew array<Drawing::Size>{Drawing::Size(1280,720),Drawing::Size(1672,941),Drawing::Size(1920,1080),Drawing::Size(2560,1440),Drawing::Size(3840,2160)}){Size=size;production_->SetWorkspace("Default");PerformLayout();auto warm=gcnew Bitmap(Width,Height);DrawToBitmap(warm,Rectangle(0,0,Width,Height));delete warm;auto settle=System::Diagnostics::Stopwatch::StartNew();while(settle->Elapsed.TotalMilliseconds<250){System::Windows::Forms::Application::DoEvents();System::Threading::Thread::Sleep(5);}auto shot=gcnew Bitmap(Width,Height);try{DrawToBitmap(shot,Rectangle(0,0,Width,Height));shot->Save(Path::Combine(evidenceDirectory,String::Format("workspace-{0}x{1}.png",size.Width,size.Height)));}finally{delete shot;}}Size=Drawing::Size(1280,720);production_->SetWorkspace("Default");
        session_->Stop();clock->Restart();for(int i=0;i<60;++i){auto edit=session_->BeginCurveEdit(gcnew array<int>{0});session_->Animation->Curves[0]->Keys[0]->Value=i%2==0?.01:.02;session_->CommitCurveEdit(edit);System::Windows::Forms::Application::DoEvents();}
        File::WriteAllText(Path::Combine(evidenceDirectory,"curve-commit-timing.txt"),String::Format("60 curve commits in the loaded guided project, including UI message processing: {0:F1} ms total ({1:F2} ms average).",clock->Elapsed.TotalMilliseconds,clock->Elapsed.TotalMilliseconds/60));for(int i=0;i<60;++i)session_->Undo();
        auto settings=gcnew Application::ProductionManifest();auto generation=gcnew AnimationGenerationForm(settings,session_->Animation,session_->SelectedLine->Phonemes);generation->ShowInTaskbar=false;generation->StartPosition=FormStartPosition::Manual;generation->Location=Point(-30000,-30000);generation->Show();auto flags=System::Reflection::BindingFlags::NonPublic|System::Reflection::BindingFlags::Instance;
        auto preview=safe_cast<GenerationCurvePreview^>(generation->GetType()->GetField("preview_",flags)->GetValue(generation));clock->Restart();while(preview->Transition==nullptr&&clock->Elapsed.TotalSeconds<12){System::Windows::Forms::Application::DoEvents();System::Threading::Thread::Sleep(10);}if(preview->Transition==nullptr)throw gcnew InvalidOperationException("Recording generation preview did not complete.");auto image=gcnew Bitmap(generation->Width,generation->Height);generation->DrawToBitmap(image,Rectangle(0,0,image->Width,image->Height));image->Save(Path::Combine(evidenceDirectory,"recording-generation.png"));delete image;generation->Close();delete generation;
    }
    void MainForm::ProductionPreview(Object^,EventArgs^)
    {
        lastMatch_=session_->Matches;lastMatchAudio_=session_->Audio;lastMatchProject_=session_->FilePath;
        if(verificationMode_)return;
        unrealPreview_->LaunchPreview();pendingProductionPlay_=true;productionPreviewStarted_=DateTime::UtcNow;
    }
    void MainForm::PresentRecording(String^ screenplayPath, String^ audioPath, String^ outputDirectory)
    {
        ShowProduction();
        presentationScript_ = Path::GetFullPath(screenplayPath); presentationAudio_ = Path::GetFullPath(audioPath);
        presentationDirectory_ = Path::GetFullPath(outputDirectory);
        if (!File::Exists(presentationScript_) || !File::Exists(presentationAudio_)) throw gcnew FileNotFoundException("The screenplay and recording must exist.");
        if (Directory::Exists(presentationDirectory_) && Directory::GetFileSystemEntries(presentationDirectory_)->Length != 0)
            throw gcnew IOException("Use an empty output directory for a new recording presentation.");
        Directory::CreateDirectory(presentationDirectory_);
        Shown += gcnew EventHandler(this, &MainForm::BeginPresentation);
    }
    void MainForm::BeginPresentation(Object^, EventArgs^)
    {
        if (expressionProject_ != nullptr)
        {
            session_->Open(expressionProject_); if(session_->Project->Lines->Count==0) throw gcnew InvalidOperationException("The project has no dialogue.");
            session_->SelectLine(0); if(session_->SelectedLine->AudioPath->Length==0) { expressionProject_=nullptr; if(presentBothEditors_) Execute("recordingPerformance"); Execute("upperFace"); if(launchMetaHuman_) {Execute("metaHumanPreview");} return; }
            StartAudioLoad(Path::Combine(Application::ProductionWorkflow::ResourceDirectory(expressionProject_),session_->SelectedLine->AudioPath),false); return;
        }
        Log("Command workflow: import manuscript, extract dialogue, recognise recording, match screenplay, generate estimated articulation, play preview.");
        StartScreenplayImport(presentationScript_);
    }
    void MainForm::PresentExpressions(String^ projectPath)
    {
        ShowProduction();
        expressionProject_=Path::GetFullPath(projectPath);
        Shown+=gcnew EventHandler(this,&MainForm::BeginPresentation);
    }
    void MainForm::PresentEditors(String^ projectPath) { presentBothEditors_=true; PresentExpressions(projectPath); }
    void MainForm::PresentMetaHuman(String^ projectPath) { launchMetaHuman_=true; PresentExpressions(projectPath); }
    MainForm::~MainForm()
    {
        if(disposing_)return;
        disposing_=true;
        auto ownedIcon=Icon;Icon=nullptr;delete ownedIcon;
        delete scheduler_;scheduler_=nullptr;delete timer_;if(speechCancellation_!=nullptr)speechCancellation_->Cancel();if(worker_->IsBusy)worker_->CancelAsync();else{delete worker_;delete speechCancellation_;}loadingProject_=nullptr;generationSnapshot_=nullptr;lastMatch_=nullptr;lastMatchAudio_=nullptr;delete unrealPreview_;
        // Dispose views while their shared session is still alive.
        for each (Form^ owned in OwnedForms) delete owned;
        while (Controls->Count > 0) delete Controls[0];
        session_->CurvesChanged -= gcnew EventHandler(this,&MainForm::RefreshCurves);
        session_->GenerationSettingsChanged -= gcnew EventHandler(this,&MainForm::RefreshCurves);
        session_->Changed -= gcnew EventHandler(this, &MainForm::RefreshDocument);
        session_->PositionChanged -= gcnew EventHandler(this, &MainForm::RefreshPosition); delete session_;
    }
    ToolStripMenuItem^ MainForm::Menu(String^ text) { auto item = gcnew OdysseyLipSync::UI::OdysseyMenuItem(text); menu_->Items->Add(item); return item; }
    void MainForm::Item(ToolStripMenuItem^ parent, String^ text, String^ command, Keys shortcut, bool enabled)
    {
        auto item = gcnew OdysseyLipSync::UI::OdysseyMenuItem(text); item->Tag = command; item->ShortcutKeys = shortcut; item->Enabled = enabled;
        commands_->Register(command,text,gcnew Action<String^>(this,&MainForm::RunCommand),gcnew Func<String^,bool>(this,&MainForm::CanCommand));commands_->Bind(item,command);parent->DropDownItems->Add(item);
        if (!enabled) item->ToolTipText = "Not implemented in this development stage.";
    }
    void MainForm::Button(String^ text, String^ command)
    {
        auto button = gcnew OdysseyLipSync::UI::OdysseyToolbarButton(text); button->Tag = command; button->DisplayStyle = ToolStripItemDisplayStyle::ImageAndText;button->Image=OdysseyIconRegistry::GetRibbon(command,24);button->ImageScaling=ToolStripItemImageScaling::None;button->TextImageRelation=TextImageRelation::ImageAboveText;button->AutoSize=true;button->Padding=System::Windows::Forms::Padding(3,3,3,3);button->Margin=System::Windows::Forms::Padding(1,0,1,0);button->ToolTipText=text;
        commands_->Register(command,text,gcnew Action<String^>(this,&MainForm::RunCommand),gcnew Func<String^,bool>(this,&MainForm::CanCommand));commands_->Bind(button,command);toolbar_->Items->Add(button);
    }
    void MainForm::BuildMenus()
    {
        menu_ = gcnew OdysseyMenuBar(); toolbar_ = gcnew OdysseyToolBar(); toolbar_->GripStyle = ToolStripGripStyle::Hidden; safe_cast<OdysseyToolBar^>(toolbar_)->CommandRibbon=true;toolbar_->AutoSize=false;toolbar_->Height=82;toolbar_->Padding=System::Windows::Forms::Padding(6,5,6,22);
        auto file = Menu("&File"); Item(file, "&New project", "new", Keys::Control | Keys::N, true); Item(file, "&Open project…", "open", Keys::Control | Keys::O, true);
        recentMenu_=gcnew OdysseyLipSync::UI::OdysseyMenuItem("Previous Projects");recentMenu_->DropDownOpening+=gcnew EventHandler(this,&MainForm::RefreshRecentProjects);file->DropDownItems->Add(recentMenu_);RefreshRecentProjects(nullptr,EventArgs::Empty);
        Item(file, "&Save", "save", Keys::Control | Keys::S, true); Item(file, "Save &as…", "saveAs", Keys::Control | Keys::Shift | Keys::S, true);
        Item(file, "Import screenplay…", "importScript", Keys::None, true); Item(file, "Export dialogue CSV…", "exportCsv", Keys::None, true); Item(file, "Exit", "exit", Keys::Alt | Keys::F4, true);
        auto edit = Menu("&Edit"); Item(edit, "Undo project edit", "undo", Keys::Control | Keys::Alt | Keys::Z, true); Item(edit, "Redo project edit", "redo", Keys::Control | Keys::Alt | Keys::Y, true);
        Item(edit, "Find dialogue", "find", Keys::Control | Keys::F, true);
        auto view = Menu("&View"); Item(view, "Project explorers", "explorers", Keys::None, true); Item(view, "Properties inspector", "properties", Keys::F4, true); Item(view, "Output", "output", Keys::Control | Keys::Alt | Keys::O, true); Item(view, "Diagnostics", "diagnostics", Keys::None, true);
        Item(view, "Preview at 60 FPS (default)", "preview60", Keys::None, true); Item(view, "Preview at 30 FPS (legacy hardware)", "preview30", Keys::None, true);
        auto project = Menu("&Project"); Item(project, "Project properties", "projectProperties", Keys::None, true); Item(project, "Validate project", "validate", Keys::F7, true);
        auto script = Menu("&Screenplay"); Item(script, "Extract dialogue", "extract", Keys::Control | Keys::E, true); Item(script, "Write identity tags into screenplay", "tag", Keys::None, true);
        Item(script, "Add dialogue line", "addLine", Keys::Control | Keys::L, true); Item(script, "Delete selected dialogue", "deleteLine", Keys::None, true); Item(script, "Open independent screenplay editor", "scriptWindow", Keys::None, true);
        auto audio = Menu("&Audio"); Item(audio, "Open audio…", "openAudio", Keys::Control | Keys::Shift | Keys::O, true); Item(audio, "Associate audio with selected dialogue…", "associateAudio", Keys::None, true);
        Item(audio, "Load selected recording", "loadRecording", Keys::None, true); Item(audio, "Audio editor window", "audioWindow", Keys::None, true); Item(audio, "Play", "play", Keys::F5, true); Item(audio, "Pause", "pause", Keys::F6, true); Item(audio, "Stop", "stop", Keys::Shift | Keys::F5, true);
        Item(audio, "Analyse clip", "analyse", Keys::None, true); Item(audio, "Cancel loading", "cancel", Keys::Control | Keys::Shift | Keys::C, true);
        Item(audio, "Match recording to screenplay…", "matchAudio", Keys::None, true);
        auto phonetics = Menu("&Phonetics"); Item(phonetics, "Import legacy KotOR LIP…", "importLegacyLip", Keys::None, true); Item(phonetics, "Import timed phonemes…", "importPhonemes", Keys::None, true); Item(phonetics, "Export timed phonemes…", "exportPhonemes", Keys::None, true);
        Item(phonetics, "Edit phoneme timings…", "editPhonemes", Keys::None, true);
        Item(phonetics, "Acoustic alignment workflow…", "production", Keys::None, true);
        auto animation = Menu("A&nimation"); Item(animation, "Previous frame", "previous", Keys::None, true); Item(animation, "Next frame", "next", Keys::None, true); Item(animation, "Return to start", "start", Keys::None, true);
        Item(animation, "Estimate selected dialogue animation", "generate", Keys::Control | Keys::G, true);
        Item(animation, "Estimate all dialogue animations", "generateAll", Keys::None, true);
        Item(animation, "Generate from imported phonemes", "generateAligned", Keys::None, true);
        Item(animation, "Clear manual keyframes…", "clearManualKeys", Keys::None, true);
        Item(animation, "Export animation…", "exportAnimation", Keys::None, true);
        Item(animation, "Blend dialogue expression", "expression", Keys::None, true);
        Item(animation, "MetaHuman eyes and eyebrows…", "upperFace", Keys::Control | Keys::Shift | Keys::E, true);
        auto characters = Menu("&Characters"); Item(characters, "Character explorer", "characters", Keys::None, true); Item(characters, "Import rig profile…", "importRig", Keys::None, true);
        Item(characters, "Export rig profile…", "exportRig", Keys::None, true); Item(characters, "Test rig at playhead", "testRig", Keys::None, true);
        auto unreal = Menu("&Unreal Engine"); Item(unreal, "Integration diagnostics", "diagnostics", Keys::None, true); Item(unreal, "Export MetaHuman curves + WAV…", "unrealExport", Keys::None, true);
        Item(unreal,"OdysseyDNA…","metaHumanPreview",Keys::Control | Keys::Shift | Keys::M,true);
        auto tools = Menu("&Tools"); Item(tools, "Project validation", "validate", Keys::None, true); Item(tools, "Application diagnostics", "diagnostics", Keys::None, true);
        auto window = Menu("&Window"); Item(window, "Reset layout", "resetLayout", Keys::None, true); Item(window, "Close editor windows", "closeWindows", Keys::None, true);
        Item(window, "Recording performance", "recordingPerformance", Keys::Control | Keys::Shift | Keys::R, true);
        Item(window, "MetaHuman eyes and eyebrows", "upperFace", Keys::None, true);
        Item(window,"OdysseyDNA","metaHumanPreview",Keys::None,true);
        auto help = Menu("&Help"); Item(help, "Workflow help", "help", Keys::F1, true); Item(help, "About OdysseyLipSync", "about", Keys::None, true);
        Item(file,"Save All","saveAll",Keys::Control|Keys::Alt|Keys::S,true);
        for each(String^ name in gcnew array<String^>{"Default","Screenplay Editing","Phonetic Analysis","Animation Authoring","Character Preview","Unreal Engine Export"})Item(window,name,"workspace:"+name,Keys::None,true);
        for each(String^ name in gcnew array<String^>{"preview","inspector","dialogue"})Item(window,"Toggle "+name+" panel","panel:"+name,Keys::None,true);
        Item(script,"Add / replace script…","workflow:script",Keys::None,true);Item(animation,"Import LIP…","workflow:lip",Keys::None,true);Item(audio,"Add recording…","workflow:audio",Keys::None,true);Item(audio,"Remove recording","workflow:remove",Keys::None,true);Item(audio,"Match script","workflow:match",Keys::None,true);Item(animation,"Generation settings…","workflow:timing",Keys::None,true);Item(animation,"Create animation","workflow:generate",Keys::None,true);Item(animation,"Edit animation","editAnimation",Keys::None,true);Item(unreal,"Export production to Unreal","workflow:export",Keys::None,true);Item(tools,"Settings","settings",Keys::None,true);Item(tools,"Plugins / providers","plugins",Keys::None,true);
        Button("New","new");Button("Open","open");Button("Save","save");Button("Save All","saveAll");auto groupProject=gcnew OdysseyLipSync::UI::OdysseyMenuSeparator();groupProject->Tag="Project";toolbar_->Items->Add(groupProject);
        Button("Add Script","workflow:script");Button("Add Audio","workflow:audio");Button("Speech Editor","editPhonemes");Button("Match Script","workflow:match");Button("Generate","workflow:timing");auto groupPreparation=gcnew OdysseyLipSync::UI::OdysseyMenuSeparator();groupPreparation->Tag="Preparation";toolbar_->Items->Add(groupPreparation);
        Button("Create Animation","workflow:generate");Button("Animation Editor","editAnimation");Button("Preview","workflow:listen");Button("Export","exportAnimation");auto groupAnimation=gcnew OdysseyLipSync::UI::OdysseyMenuSeparator();groupAnimation->Tag="Animation";toolbar_->Items->Add(groupAnimation);
        Button("OdysseyDNA","metaHumanPreview");toolbar_->Items[toolbar_->Items->Count-1]->ToolTipText="Open or update the linked Unreal preview. Configure it in Settings > Unreal Engine.";Button("Import LIP","workflow:lip");Button("Unreal Export","workflow:export");auto groupIntegration=gcnew OdysseyLipSync::UI::OdysseyMenuSeparator();groupIntegration->Tag="Integration";toolbar_->Items->Add(groupIntegration);Button("Settings","settings");Button("Plugins","plugins");Button("Help","help");

    }
    void MainForm::BuildWorkspace()
    {
        outer_ = Split(Orientation::Vertical, 1264, 610, 240); outer_->Visible=false; outer_->Panel1MinSize = 180; outer_->Panel2MinSize = 650;
        outer_->FixedPanel = FixedPanel::Panel1; Controls->Add(outer_);
        explorers_ = gcnew OdysseyTabControl(); explorers_->Multiline = true; explorers_->Dock = DockStyle::Fill;
        projectTree_ = gcnew OdysseyTreeView(); sceneTree_ = gcnew OdysseyTreeView(); characterTree_ = gcnew OdysseyTreeView();
        Page(explorers_, "Project", projectTree_); Page(explorers_, "Screenplay", sceneTree_); Page(explorers_, "Characters", characterTree_);
        dialogueList_ = gcnew OdysseyListView(); dialogueList_->View = View::Details; dialogueList_->FullRowSelect = true; dialogueList_->MultiSelect = false; dialogueList_->HideSelection = false;
        dialogueList_->Columns->Add("Character", 85); dialogueList_->Columns->Add("Dialogue", 220); dialogueList_->Columns->Add("Status", 80);
        dialogueList_->SelectedIndexChanged += gcnew EventHandler(this, &MainForm::SelectionChanged);
        Page(explorers_, "Dialogue", dialogueList_); outer_->Panel1->Controls->Add(explorers_);
        filter_ = gcnew OdysseyLipSync::UI::OdysseyTextBox(); filter_->Dock = DockStyle::Top; filter_->AccessibleName = "Filter dialogue"; filter_->TextChanged += gcnew EventHandler(this, &MainForm::FilterChanged);
        outer_->Panel1->Controls->Add(filter_);
        bottom_ = Split(Orientation::Horizontal, 1000, 610, 450); bottom_->Panel1MinSize = 260; bottom_->Panel2MinSize = 90; outer_->Panel2->Controls->Add(bottom_);
        inspectorSplit_ = Split(Orientation::Vertical, 1000, 450, 740); inspectorSplit_->Panel1MinSize = 380; inspectorSplit_->Panel2MinSize = 200; inspectorSplit_->FixedPanel = FixedPanel::Panel2;
        bottom_->Panel1->Controls->Add(inspectorSplit_);
        workspace_ = gcnew OdysseyTabControl(); workspace_->Dock = DockStyle::Fill; inspectorSplit_->Panel1->Controls->Add(workspace_);
        screenplay_ = gcnew OdysseyLipSync::UI::OdysseyRichTextBox(); screenplay_->AcceptsTab = true; screenplay_->DetectUrls = false; screenplay_->WordWrap = false;
        screenplay_->Leave += gcnew EventHandler(this, &MainForm::ScreenplayLeave);
        Page(workspace_, "Screenplay", screenplay_);
        waveform_ = gcnew OdysseyLipSync::Controls::TimelineControl(session_, "Waveform — Ctrl+wheel zoom; wheel scroll; Shift+drag select", true); Page(workspace_, "Audio", waveform_);
        auto timeline = gcnew OdysseyLipSync::UI::OdysseyTableLayoutPanel(); timeline->RowCount = 2; timeline->ColumnCount = 1;
        timeline->RowStyles->Add(gcnew RowStyle(SizeType::Percent, 50)); timeline->RowStyles->Add(gcnew RowStyle(SizeType::Percent, 50));
        timeline->Controls->Add(gcnew OdysseyLipSync::Controls::TimelineControl(session_, "Phonemes", false), 0, 0); timeline->Controls->Add(gcnew OdysseyLipSync::Controls::TimelineControl(session_, "Visemes", false), 0, 1);
        Page(workspace_, "Phonemes / visemes", timeline); Page(workspace_, "Animation graph", gcnew OdysseyLipSync::Controls::AnimationGraphControl(session_));
        auto right = Split(Orientation::Horizontal, 240, 450, 150); right->Panel1MinSize = 90; right->Panel2MinSize = 120; inspectorSplit_->Panel2->Controls->Add(right);
        preview_ = gcnew OdysseyLipSync::Controls::FacialPreviewControl(session_);
        right->Panel1->Controls->Add(preview_); properties_ = gcnew OdysseyPropertyInspector(); properties_->Dock = DockStyle::Fill; right->Panel2->Controls->Add(properties_);
        properties_->BeforeEdit += gcnew EventHandler(this,&MainForm::CapturePropertyBaseline);
        properties_->Edited += gcnew EventHandler(this, &MainForm::PropertiesChanged);
        reports_ = gcnew OdysseyTabControl(); reports_->Dock = DockStyle::Fill; bottom_->Panel2->Controls->Add(reports_);
        output_ = ReportBox(); Page(reports_, "Output", output_); errors_ = gcnew OdysseyListView(); errors_->View = View::Details; errors_->Columns->Add("Error", 800); Page(reports_, "Error list", errors_);
        diagnostics_ = ReportBox(); Page(reports_, "Diagnostics", diagnostics_);
    }
    void MainForm::RunCommand(String^ command){try{Execute(command);}catch(Exception^ error){Report(error);}}
    bool MainForm::CommandChecked(String^ command){if(production_!=nullptr){if(command->StartsWith("panel:"))return production_->PanelVisible(command->Substring(6));if(command->StartsWith("workspace:"))return production_->WorkspaceLayout==command->Substring(10);if(command=="production")return production_->Visible;if(command=="explorers")return production_->Visible&&production_->PanelVisible("project");if(command=="properties")return production_->Visible&&production_->PanelVisible("inspector");}return false;}
    bool MainForm::CanCommand(String^ command){if(command=="advanced")return false;if(command=="recognize")return false;if(command=="cancel"||command=="diagnostics"||command=="help"||command->StartsWith("panel:")||command->StartsWith("workspace:"))return true;if(worker_!=nullptr&&worker_->IsBusy)return false;if(production_!=nullptr&&production_->IsBusy)return false;if(command->StartsWith("workflow:"))return production_!=nullptr&&production_->CanCommand(command->Substring(9));if(command=="clearManualKeys")return session_->Animation!=nullptr&&!production_->HasBackgroundWork;if(command=="undo")return session_->CanUndo;if(command=="redo")return session_->CanRedo;if(command=="play"||command=="pause"||command=="stop")return session_->Audio!=nullptr||session_->Animation!=nullptr;if(command=="editAnimation"||command=="editPhonemes")return true;if(command=="exportAnimation"||command=="unrealExport"||command=="testRig")return session_->Animation!=nullptr;if(command=="exportPhonemes"||command=="editPhonemes"||command=="generateAligned")return session_->SelectedLine!=nullptr&&session_->SelectedLine->Phonemes!=nullptr;if(command=="deleteLine"||command=="expression"||command=="associateAudio"||command=="loadRecording")return session_->SelectedLine!=nullptr;if(command=="analyse")return session_->Audio!=nullptr;if(command=="exportRig")return session_->Project->Rig!=nullptr;return true;}
    void MainForm::Command(Object^ sender, EventArgs^)
    {
        try { Execute(safe_cast<String^>(safe_cast<ToolStripItem^>(sender)->Tag)); }
        catch (Exception^ error) { Report(error); }
    }
    void MainForm::Execute(String^ command)
    {
        if(command=="metaHumanPreview" || command=="launchUnrealPreview" || command=="workflow:preview")
        {
            unrealPreview_->LaunchPreview();
            statusText_->Text=unrealPreview_->PreviewStatus;
            return;
        }
        if(command->StartsWith("workflow:")){if(!production_->Visible)ShowProduction();production_->ExecuteCommand(command->Substring(9));return;}
        if(command->StartsWith("workspace:")){ShowProduction();production_->SetWorkspace(command->Substring(10));return;}
        if(command->StartsWith("panel:")){ShowProduction();production_->TogglePanel(command->Substring(6));return;}
        if(command=="advanced")return; // Retired command; never exposes a second workspace.
        if(command=="editAnimation"){ShowProduction();production_->ShowAnimation();return;}
        if(command=="editPhonemes"){ShowProduction();production_->ShowSpeech();return;}
        if(command=="explorers"||command=="properties"){production_->TogglePanel(command=="explorers"?"project":"inspector");return;}
        if(command=="output"){production_->ToggleOutput();return;}
        if(command=="characters"){production_->ShowCharacter();return;}
        if(command=="projectProperties"){ShowDialogueTools();properties_->SelectedObject=session_->Project;propertySnapshot_=session_->Snapshot();return;}
        if(production_->Visible&&command=="importScript"){production_->ExecuteCommand("script");return;}
        if(command=="find"||command=="extract"||command=="addLine"||command=="deleteLine")ShowDialogueTools();
        if(command=="saveAll"){production_->SavePendingEdits();Save(false);return;}
        if(command=="settings"||command=="settingsRig"){auto form=gcnew ApplicationSettingsForm(session_,unrealPreview_->Settings);try{if(command=="settingsRig")form->ShowGroup("Rig and bindings");if(form->ShowDialog(this)==System::Windows::Forms::DialogResult::OK){unrealPreview_->Settings=form->Preview;for each(Form^ open in System::Windows::Forms::Application::OpenForms)OdysseyThemeManager::Apply(open);}}finally{delete form;}return;}
        if(command=="plugins"){auto form=gcnew Form();form->Text="Installed SDK and processing providers";form->Size=Drawing::Size(700,400);auto output=gcnew OdysseyOutputView();output->Write("Info",session_->Project->GetType()->Assembly->FullName);for each(String^ name in gcnew array<String^>{"recognize_words.py","align_phonemes.py"}){String^ path=Path::Combine(AppDomain::CurrentDomain->BaseDirectory,"Providers",name);output->Write(File::Exists(path)?"Info":"Warning",name+(File::Exists(path)?" installed":" not installed"));}output->Write("Info","Recognition and alignment runtime setup is reported in Tools > Application diagnostics. This build uses its SDK and external providers; it does not load arbitrary binary plugins.");form->Controls->Add(output);form->Show(this);return;}
        if(production_!=nullptr && production_->IsBusy) { if(command=="cancel") { production_->Cancel(); return; } if(command!="diagnostics") throw gcnew InvalidOperationException("Wait for workspace processing or cancel it before changing the editor."); }
        if (worker_->IsBusy && command != "cancel" && command != "diagnostics") throw gcnew InvalidOperationException("Wait for audio loading or cancel it before starting another command.");
        if(command=="clearManualKeys"){
            if(!CanCommand(command))return;
            auto source=session_->Animation;
            session_->Pause();
            String^ message="Clear all unlocked manual keys and influences for this recording?\r\n\r\n"
                "Speech will be rebuilt from available phonemes. Screenplay directions and locked controls are kept. "
                "You can undo this with Ctrl+Alt+Z.";
            if(MessageBox::Show(this,message,"Clear manual keyframes",MessageBoxButtons::YesNo,
                MessageBoxIcon::Question,MessageBoxDefaultButton::Button2)!=System::Windows::Forms::DialogResult::Yes)return;
            production_->SavePendingEdits();
            if(source!=session_->Animation||!CanCommand(command))throw gcnew InvalidOperationException("Recording changed or busy. Try again.");
            auto work=session_->CaptureManualKeyReset(productionActive_?production_->WorkspacePath:nullptr);
            job_=command;delete speechCancellation_;speechCancellation_=gcnew System::Threading::CancellationTokenSource();
            progress_->Style=ProgressBarStyle::Marquee;statusText_->Text="Rebuilding speech and directions…";
            OdysseyUiDispatcher::StartWorker(worker_,work);commands_->Refresh();return;
        }
        if(command=="preview60" || command=="preview30") { session_->PreviewFramesPerSecond=command=="preview30"?30:60; Log("Preview update target: "+session_->PreviewFramesPerSecond+" FPS"); return; }
        if (command == "production") { if(ConfirmSave()) ShowProduction(); return; }
        if (command == "new") { String^ previous=production_->WorkspacePath; production_->NewWorkspace(); if(production_->WorkspacePath!=previous){ShowProduction();RememberProject(production_->WorkspacePath);} }
        else if (command == "open")
        {
            OpenFileDialog^ dialog = gcnew OpenFileDialog();
            try { dialog->Filter = "Odyssey LipSync projects|*.odyl;*.ody;*.json;*.odlg;*.olwf|LipSync project|*.odyl|Earlier projects|*.ody;*.json;*.odlg;*.olwf"; if (dialog->ShowDialog(this) == System::Windows::Forms::DialogResult::OK) OpenProject(dialog->FileName); }
            finally { delete dialog; }
        }
        else if (command == "save" || command == "saveAs") Save(command == "saveAs");
        else if (command == "exit") Close();
        else if (command == "importScript")
        {
            OpenFileDialog^ dialog = gcnew OpenFileDialog();
            try { dialog->Filter = "Supported screenplays|*.docx;*.txt;*.fountain|Word document (*.docx)|*.docx|Text / Fountain|*.txt;*.fountain"; if (dialog->ShowDialog(this) == System::Windows::Forms::DialogResult::OK) { ApplyScreenplay(); StartScreenplayImport(dialog->FileName); } }
            finally { delete dialog; }
        }
        else if (command == "extract") { ApplyScreenplay(); session_->ExtractDialogue(); explorers_->SelectedIndex = 3; Log(String::Format("Extracted {0} dialogue lines. Adopt identity tags before revising spoken text.", session_->Project->Lines->Count)); }
        else if (command == "tag") { ApplyScreenplay(); session_->AdoptTaggedText(); Execute("scriptWindow"); }
        else if (command == "addLine") { ApplyScreenplay(); session_->AddLine(); }
        else if (command == "deleteLine") { ApplyScreenplay(); session_->DeleteSelectedLine(); }
        else if (command == "undo") { ApplyScreenplay(); session_->Undo(); }
        else if (command == "redo") session_->Redo();
        else if (command == "find") { filter_->Focus(); filter_->SelectAll(); }
        else if (command == "projectProperties") { ApplyScreenplay(); properties_->SelectedObject = session_->Project; propertySnapshot_ = session_->Snapshot(); }
        else if (command == "validate") { ApplyScreenplay(); DialogueProjectSerializer::Validate(session_->Project); Log("Project schema, identities, branch references and relative paths are valid."); }
        else if (command == "exportCsv")
        {
            ApplyScreenplay(); SaveFileDialog^ dialog = gcnew SaveFileDialog();
            try
            {
                dialog->Filter = "CSV|*.csv"; if (dialog->ShowDialog(this) != System::Windows::Forms::DialogResult::OK) return;
                auto text = gcnew System::Text::StringBuilder("Id,Chapter,Scene,Character,Text,Status,Audio\r\n");
                for each (DialogueLine^ line in session_->Project->Lines)
                {
                    array<String^>^ cells = gcnew array<String^>{ line->Id, line->Chapter, line->Scene, line->Character, line->Text, line->Status.ToString(), line->AudioPath };
                    for (int i = 0; i < cells->Length; ++i) { if (i > 0) text->Append(','); String^ value = cells[i]; if (value->Length > 0 && (gcnew String("=+-@"))->IndexOf(value[0]) >= 0) value = "'" + value; text->Append('"')->Append(value->Replace("\"", "\"\""))->Append('"'); }
                    text->Append("\r\n");
                }
                DialogueProjectSerializer::WriteAtomic(dialog->FileName, text->ToString()); Log("Dialogue CSV exported.");
            }
            finally { delete dialog; }
        }
        else if (command == "matchAudio")
        {
            ApplyScreenplay();
            if (session_->Project->Lines->Count == 0) throw gcnew InvalidOperationException("Extract screenplay dialogue before matching a recording.");
            auto dialog = gcnew OpenFileDialog();
            try { dialog->Filter = "Speech recording|*.mp3;*.wav"; if (dialog->ShowDialog(this) == System::Windows::Forms::DialogResult::OK) StartAudioMatch(dialog->FileName); }
            finally { delete dialog; }
        }
        else if (command == "openAudio" || command == "associateAudio")
        {
            ApplyScreenplay(); OpenFileDialog^ dialog = gcnew OpenFileDialog();
            try { dialog->Filter = "Supported recordings|*.wav;*.mp3|MP3 audio|*.mp3|PCM / IEEE float WAV|*.wav"; if (dialog->ShowDialog(this) == System::Windows::Forms::DialogResult::OK) StartAudioLoad(dialog->FileName, command == "associateAudio"); }
            finally { delete dialog; }
        }
        else if (command == "loadRecording")
        {
            if (session_->SelectedLine == nullptr || String::IsNullOrEmpty(session_->SelectedLine->AudioPath) || session_->FilePath->Length == 0) throw gcnew InvalidOperationException("Select a saved dialogue with an associated recording.");
            StartAudioLoad(Path::Combine(Application::ProductionWorkflow::ResourceDirectory(session_->FilePath), session_->SelectedLine->AudioPath), false);
        }
        else if (command == "analyse")
        {
            if (session_->Audio == nullptr) throw gcnew InvalidOperationException("Open a WAV or MP3 recording first.");
            job_="analyse";progress_->Visible=true;statusText_->Text="Analysing audio…";OdysseyUiDispatcher::StartWorker(worker_,session_->Audio);
        }
        else if (command == "generate" || command == "generateAll" || command == "generateAligned")
        {
            ApplyScreenplay();
            if (session_->Project->Lines->Count == 0 || (command != "generateAll" && session_->SelectedLine == nullptr)) throw gcnew InvalidOperationException("Extract dialogue and select a line first.");
            if (command == "generateAligned" && session_->SelectedLine->Phonemes == nullptr) throw gcnew InvalidOperationException("Import a timed phoneme resource first.");
            session_->Stop(); job_ = command; generationSnapshot_ = session_->Snapshot(); generationIndex_ = session_->SelectedIndex;
            progress_->Visible = true; progress_->Style = ProgressBarStyle::Continuous; progress_->Value = 0; statusText_->Text = "Generating animation…"; OdysseyUiDispatcher::StartWorker(worker_,nullptr);
        }
        else if (command == "editPhonemes") { auto form = gcnew PhonemeEditorForm(session_); form->Show(this); }
        else if (command == "upperFace" || command == "recordingPerformance" || command == "metaHumanPreview") OpenEditor(command);
        else if (command == "expression")
        {
            ApplyScreenplay(); if (session_->Animation == nullptr) throw gcnew InvalidOperationException("Generate animation for the selected dialogue first.");
            job_ = command; generationSnapshot_ = session_->Snapshot(); generationIndex_ = session_->SelectedIndex;
            progress_->Visible = true; progress_->Style = ProgressBarStyle::Marquee; OdysseyUiDispatcher::StartWorker(worker_,nullptr);
        }
        else if (command == "importRig" || command == "exportRig")
        {
            ApplyScreenplay(); FileDialog^ dialog = command == "importRig" ? safe_cast<FileDialog^>(gcnew OpenFileDialog()) : gcnew SaveFileDialog();
            if(!String::IsNullOrEmpty(production_->WorkspacePath))dialog->InitialDirectory=Path::Combine(Path::GetDirectoryName(production_->WorkspacePath),"Characters");
            try
            {
                dialog->Filter = "Rig profile JSON|*.json|Earlier rig profiles|*.orig"; if (dialog->ShowDialog(this) != System::Windows::Forms::DialogResult::OK) return;
                if (command == "importRig") { auto rig = PerformanceResourceSerializer::ReadRig(PerformanceResourceSerializer::ReadFile(dialog->FileName)); String^ before = session_->Snapshot(); session_->Project->Rig = rig; session_->CommitProperties(before); }
                else DialogueProjectSerializer::WriteAtomic(dialog->FileName,PerformanceResourceSerializer::WriteRig(session_->Project->Rig));
            }
            finally { delete dialog; }
        }
        else if (command == "testRig")
        {
            if (session_->Project->Rig == nullptr || session_->Animation == nullptr) throw gcnew InvalidOperationException("Import a rig profile and generate animation first.");
            auto values = session_->Project->Rig->Evaluate(session_->Animation,session_->Position);
            for each (auto item in values) Log(String::Format("{0} = {1:F4}",item.Key,item.Value));
        }
        else if(command=="importLegacyLip")
        {
            if(session_->SelectedLine==nullptr) throw gcnew InvalidOperationException("Select a dialogue line first.");
            auto dialog=gcnew OpenFileDialog(); dialog->Filter="KotOR lip-sync|*.lip";
            try { if(dialog->ShowDialog(this)!=System::Windows::Forms::DialogResult::OK) return;
                auto animation=LegacyLipReader::Load(dialog->FileName);
                if(session_->Audio!=nullptr && Math::Abs(session_->Audio->Duration-animation->Duration)>.5) throw gcnew FormatException("LIP and audio durations differ; load the matching audio first.");
                String^ before=session_->Snapshot(); animation->DialogueId=session_->SelectedLine->Id; session_->SelectedLine->Animation=animation;
                session_->SelectedLine->Phonemes=nullptr; session_->SelectedLine->Direction="Legacy LIP timed visemes; no recognized phonemes.";
                session_->CommitProperties(before); Log("Imported original LIP timestamps and retargeted mouth poses.");
            } finally { delete dialog; }
        }
        else if(command=="unrealExport")
        {
            if(session_->Animation==nullptr || session_->Audio==nullptr) throw gcnew InvalidOperationException("Load animation and its audio first.");
            auto dialog=gcnew SaveFileDialog(); dialog->Filter="Unreal CurveTable CSV|*.csv"; dialog->FileName="curves.csv";
            try { if(dialog->ShowDialog(this)!=System::Windows::Forms::DialogResult::OK) return;
                StartExport("unrealExport",dialog->FileName);
            } finally { delete dialog; }
        }
        else if (command == "importPhonemes")
        {
            ApplyScreenplay(); if (session_->SelectedLine == nullptr) throw gcnew InvalidOperationException("Select a dialogue resource first.");
            auto dialog = gcnew OpenFileDialog();
            try
            {
                dialog->Filter = "Timed phonemes JSON|*.json|Earlier phoneme resources|*.ophn"; if (dialog->ShowDialog(this) != System::Windows::Forms::DialogResult::OK) return;
                auto phonemes = PerformanceResourceSerializer::ReadPhonemes(PerformanceResourceSerializer::ReadFile(dialog->FileName));
                if (phonemes->DialogueId->Length != 0 && phonemes->DialogueId != session_->SelectedLine->Id) throw gcnew InvalidOperationException("Phoneme resource belongs to another dialogue identifier.");
                String^ before = session_->Snapshot(); phonemes->DialogueId = session_->SelectedLine->Id; session_->SelectedLine->Phonemes = phonemes;
                session_->CommitProperties(before); workspace_->SelectedIndex = 2; Log("Imported timed phonemes from " + phonemes->Provider + ". Production status remains an explicit review decision.");
            }
            finally { delete dialog; }
        }
        else if (command == "exportPhonemes" || command == "exportAnimation")
        {
            ApplyScreenplay(); if (session_->SelectedLine == nullptr) throw gcnew InvalidOperationException("Select a dialogue resource first.");
            auto dialog = gcnew SaveFileDialog();
            try { dialog->Filter = command == "exportPhonemes" ? "Phonemes JSON|*.json" : "Animation JSON|*.json"; if (dialog->ShowDialog(this) == System::Windows::Forms::DialogResult::OK) { StartExport(command,dialog->FileName); } }
            finally { delete dialog; }
        }
        else if (command == "cancel") { if (worker_->IsBusy) { worker_->CancelAsync(); if (speechCancellation_ != nullptr) speechCancellation_->Cancel(); statusText_->Text = "Cancelling — result will be discarded."; } }
        else if (command == "play") session_->Play(); else if(command=="pause")session_->Pause(); else if (command == "stop") session_->Stop();
        else if (command == "previous" || command == "next") session_->Seek(session_->Position + (command == "previous" ? -1.0 : 1.0) / session_->Project->FramesPerSecond);
        else if (command == "start") session_->Seek(0);
        else if (command == "scriptWindow")
        {
            ApplyScreenplay(); if (screenplayWindow_ == nullptr || screenplayWindow_->IsDisposed) { screenplayWindow_ = gcnew ScreenplayForm(session_); screenplayWindow_->Show(this); } else screenplayWindow_->Activate();
        }
        else if (command == "audioWindow") ShowTimeline("Audio waveform", true);
        else if (command == "diagnostics") { auto form = gcnew DiagnosticsForm(session_); form->Show(this); }
        else if (command == "explorers") outer_->Panel1Collapsed = !outer_->Panel1Collapsed;
        else if (command == "properties") inspectorSplit_->Panel2Collapsed = !inspectorSplit_->Panel2Collapsed;
        else if (command == "output") bottom_->Panel2Collapsed = !bottom_->Panel2Collapsed;
        else if (command == "characters") { outer_->Panel1Collapsed = false; explorers_->SelectedIndex = 2; }
        else if (command == "resetLayout") ResetLayout();
        else if (command == "closeWindows") { for each (Form^ form in OwnedForms) form->Close(); }
        else if (command == "help") MessageBox::Show(this, "The guided workspace is the application layout. Add a screenplay and recordings, choose a character, match the script and create animation. Review the screenplay, matched lines, timings and curves in the workspace tabs.\r\n\r\nWindow offers layout presets, panel visibility and Reset layout. Panel options and close buttons are hidden by default; enable them under Settings > Appearance Settings > Control Customisations. Splitters resize the panels.\r\n\r\nFind dialogue opens the Dialogue resources tab for searching, selection and property editing. Screenplay > Open independent screenplay editor edits source text; apply edits before extracting dialogue or adopting identity tags.\r\n\r\nSpace plays / pauses; F5 plays; Shift+F5 stops. Ctrl+wheel zooms the waveform; wheel scrolls. Shift+drag selects an audio range; right-click to loop it.\r\nCurve keys support dragging, selection, interpolation and undo/redo. Character calibration and final animation review remain artistic tasks.", "OdysseyLipSync workflow");
        else if (command == "about") {auto about=gcnew AboutForm();try{about->ShowDialog(this);}finally{delete about;}}
    }
    void MainForm::ApplyScreenplay() { session_->SetScreenplay(screenplay_->Text); }
    void MainForm::ScreenplayLeave(Object^, EventArgs^) { if (!refreshing_) { try { ApplyScreenplay(); } catch (Exception^ error) { Report(error); } } }
    void MainForm::RequestUpperFace(Object^, EventArgs^) { try { Execute("upperFace"); } catch(Exception^ error) { Report(error); } }
    void MainForm::OpenEditor(String^ command)
    {
        if(session_->SelectedLine==nullptr && session_->Project->Lines->Count>0) session_->SelectLine(0);
        if(session_->Audio==nullptr && session_->SelectedLine!=nullptr && session_->SelectedLine->AudioPath->Length>0 && session_->FilePath->Length>0)
        {
            StartAudioLoad(Path::Combine(Application::ProductionWorkflow::ResourceDirectory(session_->FilePath),session_->SelectedLine->AudioPath),false);
            pendingEditor_=command; return;
        }
        Form^ window;
        if(command=="recordingPerformance")
        {
            if(recordingWindow_==nullptr || recordingWindow_->IsDisposed)
            {
                recordingWindow_=gcnew RecordingPreviewForm(session_);
                recordingWindow_->UpperFaceRequested+=gcnew EventHandler(this,&MainForm::RequestUpperFace);
            }
            recordingWindow_->SetReport(session_->Audio!=nullptr && session_->Audio==lastMatchAudio_ && session_->FilePath==lastMatchProject_ ? lastMatch_ : nullptr);
            window=recordingWindow_;
        }
        else
        {
            if(upperFaceWindow_==nullptr || upperFaceWindow_->IsDisposed) upperFaceWindow_=gcnew UpperFaceEditorForm(session_);
            window=upperFaceWindow_;
        }
        if(verificationMode_) { window->ShowInTaskbar=false; window->StartPosition=FormStartPosition::Manual; window->Location=Point(-30000,-30000); }
        if(!window->Visible) window->Show(this);
        if(window->WindowState==FormWindowState::Minimized) window->WindowState=FormWindowState::Normal;
        window->BringToFront(); window->Activate();
    }
    bool MainForm::Save(bool saveAs)
    {
        ApplyScreenplay(); String^ path = session_->FilePath;if(!saveAs&&production_!=nullptr&&production_->Visible&&production_->HasWorkspace&&path->Length==0&&session_->Project->Lines->Count==0){production_->SaveWorkspace();RememberProject(production_->WorkspacePath);Log("Saved production workspace.");return true;}
        if (saveAs || path->Length == 0 || String::Equals(Path::GetExtension(path),".odlg",StringComparison::OrdinalIgnoreCase))
        {
            SaveFileDialog^ dialog = gcnew SaveFileDialog();
            try { dialog->Filter = "Dialogue project JSON|*.json"; dialog->FileName = path->Length == 0 ? "Dialogue.json" : Path::ChangeExtension(path,".json"); if (dialog->ShowDialog(this) != System::Windows::Forms::DialogResult::OK) return false; path = dialog->FileName; }
            finally { delete dialog; }
        }
        session_->Save(path);if(production_!=nullptr&&production_->Visible)production_->SaveWorkspace();RememberProject(productionActive_&&production_->HasWorkspace?production_->WorkspacePath:path); Log("Saved " + path); return true;
    }
    bool MainForm::ConfirmSave()
    {
        ApplyScreenplay(); if (!session_->FastIsDirty) return true;
        auto result = MessageBox::Show(this, "Save changes to this project?", "OdysseyLipSync", MessageBoxButtons::YesNoCancel, MessageBoxIcon::Question);
        return result == System::Windows::Forms::DialogResult::No || (result == System::Windows::Forms::DialogResult::Yes && Save(false));
    }
    void MainForm::CapturePropertyBaseline(Object^,EventArgs^){propertySnapshot_=session_->Snapshot();}
    void MainForm::RefreshCurves(Object^,EventArgs^)
    {
        String^ title=Text;int suffix=title->LastIndexOf(" — OdysseyLipSync");if(suffix>=0){title=title->Substring(0,suffix);if(title->EndsWith(" *"))title=title->Substring(0,title->Length-2);Text=title+(session_->FastIsDirty?" *":"")+" — OdysseyLipSync";}
    }
    void MainForm::RefreshDocument(Object^, EventArgs^)
    {
        if (refreshing_) return; refreshing_ = true;
        try
        {
            if (screenplay_->Text != session_->Project->Screenplay) screenplay_->Text = session_->Project->Screenplay;
            String^ name=production_!=nullptr && productionActive_ && production_->WorkspaceName->Length>0?production_->WorkspaceName:session_->Project->Name;
            if(name=="Untitled" && !String::IsNullOrEmpty(session_->FilePath)) name=Path::GetFileNameWithoutExtension(session_->FilePath);
            Text = name + (session_->FastIsDirty ? " *" : "") + " — OdysseyLipSync";
            propertySnapshot_ = session_->CachedEditBaseline; properties_->SelectedObject = session_->SelectedLine == nullptr ? safe_cast<Object^>(session_->Project) : session_->SelectedLine;
            projectTree_->BeginUpdate(); sceneTree_->BeginUpdate(); characterTree_->BeginUpdate(); dialogueList_->BeginUpdate();
            try
            {
                projectTree_->Nodes->Clear(); auto root = projectTree_->Nodes->Add(session_->Project->Name); root->Nodes->Add(String::Format("{0} dialogue resources", session_->Project->Lines->Count)); root->Nodes->Add("Frame rate: " + session_->Project->FramesPerSecond); root->Expand();
                sceneTree_->Nodes->Clear(); characterTree_->Nodes->Clear(); dialogueList_->Items->Clear();
                auto scenes = gcnew System::Collections::Generic::Dictionary<String^, TreeNode^>(); auto characters = gcnew System::Collections::Generic::HashSet<String^>();
                for (int i = 0; i < session_->Project->Lines->Count; ++i)
                {
                    auto line = session_->Project->Lines[i]; String^ group = line->Chapter + " / " + line->Scene;
                    if (!scenes->ContainsKey(group)) scenes->Add(group, sceneTree_->Nodes->Add(group)); scenes[group]->Nodes->Add(line->Character + ": " + line->Text);
                    if (characters->Add(line->Character)) characterTree_->Nodes->Add(line->Character);
                    String^ match = line->Character + " " + line->Text + " " + line->Status.ToString(); if (match->IndexOf(filter_->Text, StringComparison::OrdinalIgnoreCase) < 0) continue;
                    auto item = gcnew ListViewItem(line->Character); item->SubItems->Add(line->Text); item->SubItems->Add(line->Status.ToString()); item->Tag = i; dialogueList_->Items->Add(item); item->Selected = i == session_->SelectedIndex;
                }
            }
            finally { projectTree_->EndUpdate(); sceneTree_->EndUpdate(); characterTree_->EndUpdate(); dialogueList_->EndUpdate(); }
            diagnostics_->Text = session_->Diagnostic;
            if(recordingWindow_!=nullptr && !recordingWindow_->IsDisposed)
                recordingWindow_->SetReport(session_->Audio!=nullptr && session_->Audio==lastMatchAudio_ && session_->FilePath==lastMatchProject_ ? lastMatch_ : nullptr);
        }
        finally { refreshing_ = false; }
    }
    void MainForm::RefreshPosition(Object^, EventArgs^) { UpdateTimerInterval();if(!session_->IsPlaying)RefreshStatus(); }
    void MainForm::UpdateTimerInterval()
    {
        if(disposing_||timer_==nullptr)return;
        // Playback and a live Unreal connection keep their normal frame cadence.
        // An idle editor only needs occasional command/progress maintenance.
        bool realtime=session_->IsPlaying||(unrealPreview_->Active&&!unrealPreview_->PreviewFailed);
        int interval=realtime?(session_->PreviewFramesPerSecond==30?33:16):100;
        bool paced=scheduler_!=nullptr&&scheduler_->SetRate(realtime?(interval==33?30:60):0);
        if(timer_->Interval!=interval)timer_->Interval=interval;
        if(scheduler_!=nullptr)timer_->Enabled=!paced||!realtime;
    }
    void MainForm::RefreshStatus()
    {
        if(disposing_||status_==nullptr||versions_==nullptr)return;
        // Playback and workflow updates must resolve to the same message. Do not
        // briefly paint the editor summary over guided-workflow or operation text.
        String^ text=statusText_->Text;
        if(worker_==nullptr||!worker_->IsBusy)
        {
            if(production_!=nullptr&&production_->HasBackgroundWork)text=production_->ProcessingStatus;
            else if(unrealPreview_->Active&&(!unrealPreview_->PreviewReady||!productionActive_))text=unrealPreview_->PreviewStatus;
            else if(productionActive_&&production_!=nullptr)text=production_->WorkspaceStatus;
            else
            {
                String^ character=session_->SelectedLine==nullptr?"—":session_->SelectedLine->Character;
                text=String::Format("Project: {0}     |     Audio: {1}     |     Character: {2}     |     {3} FPS     |     {4}",session_->Project->Name,session_->Audio==nullptr?"None":session_->Duration.ToString("F2")+" s",character,session_->Project->FramesPerSecond,session_->IsPlaying?"Playing":"Ready");
            }
        }
        bool textChanged=!String::Equals(statusText_->Text,text,StringComparison::Ordinal);
        bool versionChanged=!String::Equals(displayedPluginVersion_,pluginVersion_,StringComparison::Ordinal);
        bool tooltipChanged=!String::Equals(statusText_->ToolTipText,text,StringComparison::Ordinal);
        if(!textChanged&&!versionChanged&&!tooltipChanged)return;
        try
        {
            if(textChanged)statusText_->Text=text;
            if(tooltipChanged)statusText_->ToolTipText=text;
            if(versionChanged){versions_->Text=versionPrefix_+pluginVersion_;displayedPluginVersion_=pluginVersion_;}
        }
        finally {status_->PerformLayout();}
    }
    void MainForm::SelectionChanged(Object^, EventArgs^)
    {
        if (refreshing_ || dialogueList_->SelectedItems->Count == 0 || worker_->IsBusy) return;
        try { int index = safe_cast<int>(dialogueList_->SelectedItems[0]->Tag); ApplyScreenplay(); session_->SelectLine(index); } catch (Exception^ error) { Report(error); }
    }
    void MainForm::FilterChanged(Object^, EventArgs^) { if (session_ != nullptr && properties_ != nullptr) { ApplyScreenplay(); RefreshDocument(this, EventArgs::Empty); } }
    void MainForm::PropertiesChanged(Object^, EventArgs^)
    {
        try { session_->CommitProperties(propertySnapshot_);propertySnapshot_=session_->Snapshot(); } catch (Exception^ error) { Report(error); }
    }
    void MainForm::Tick(Object^, EventArgs^)
    {if(disposing_)return;UpdateTimerInterval();
        try
        {
            session_->Tick();
            unrealPreview_->Update();
            auto returned=unrealPreview_->Feedback;
            if(returned!=nullptr&&returned->HasSubtitleState)session_->AcceptSubtitleState(returned->ShowSubtitles,returned->SubtitleRevision);
            production_->UpdateFeedback(returned);
            long long now=System::Diagnostics::Stopwatch::GetTimestamp();
            if(session_->IsPlaying && now<maintenanceAt_)return;
            maintenanceAt_=now+System::Diagnostics::Stopwatch::Frequency/10;
            commands_->Refresh();
            if(!progress_->Visible)progress_->Visible=true;
            if(!worker_->IsBusy)
            {
                bool processing=(production_!=nullptr&&production_->HasBackgroundWork)||unrealPreview_->Busy;
                auto style=processing?ProgressBarStyle::Marquee:ProgressBarStyle::Continuous;
                if(progress_->Style!=style)progress_->Style=style;
                if(!processing&&progress_->Value!=0)progress_->Value=0;
            }
            if(returned!=nullptr&&!String::IsNullOrEmpty(returned->PluginVersion))pluginVersion_=returned->PluginVersion;
            production_->RefreshTransport(worker_->IsBusy,job_);
            if(unrealPreview_->Active && !worker_->IsBusy && !production_->HasBackgroundWork && lastPreviewStatus_!=unrealPreview_->PreviewStatus)
            {
                lastPreviewStatus_=unrealPreview_->PreviewStatus;
                if(unrealPreview_->PreviewFailed)Log(lastPreviewStatus_);
            }
            if(pendingProductionPlay_)
            {
                production_->SetPreviewStatus(unrealPreview_->PreviewStatus);
                if(unrealPreview_->PreviewReady) { pendingProductionPlay_=false; production_->SetPreviewStatus("OdysseyDNA ready. Playing the selected recording."); if(!session_->IsPlaying) session_->PlayPause(); }
                else if(unrealPreview_->PreviewFailed) { pendingProductionPlay_=false; Log(unrealPreview_->PreviewStatus); }
                else if((DateTime::UtcNow-productionPreviewStarted_).TotalSeconds>600)
                {
                    pendingProductionPlay_=false;
                    production_->SetPreviewStatus("OdysseyDNA is taking longer than expected. Check the preview window; audio remains paused.");
                }
            }
            RefreshStatus();
        }
        catch(Exception^ error) { session_->Pause(); Report(error); }
    }
    void MainForm::Closing(Object^, FormClosingEventArgs^ e)
    {
        try { if(production_->IsBusy) { production_->Cancel(); e->Cancel=true; statusText_->Text="Cancelling production processing. Close again when finished."; return; } if (worker_->IsBusy) { worker_->CancelAsync(); if (speechCancellation_ != nullptr) speechCancellation_->Cancel(); e->Cancel = true; statusText_->Text = "Cancelling loading. Close again once it finishes."; } else { production_->SavePendingEdits(); e->Cancel = !ConfirmSave(); if(!e->Cancel&&!verificationMode_)production_->SaveLayout(); } }
        catch (Exception^ error) { e->Cancel = true; Report(error); }
    }
    void MainForm::StartExport(String^ command,String^ path)
    {
        Object^ resource=nullptr;if(command=="exportPhonemes"){using namespace Odyssey::Classes::Systems::Dialogue::Phonetics;auto source=session_->SelectedLine->Phonemes;auto copy=gcnew PhonemeResource();copy->Format=source->Format;copy->Version=source->Version;copy->DialogueId=source->DialogueId;copy->Language=source->Language;copy->Provider=source->Provider;copy->Estimated=source->Estimated;for each(auto item in source->Items){auto next=gcnew TimedPhoneme();next->Symbol=item->Symbol;next->Ipa=item->Ipa;next->Word=item->Word;next->Start=item->Start;next->End=item->End;next->Confidence=item->Confidence;next->Manual=item->Manual;copy->Items->Add(next);}resource=copy;}else{auto source=session_->Animation;auto copy=gcnew FacialAnimation();copy->Format=source->Format;copy->Version=source->Version;copy->DialogueId=source->DialogueId;copy->FramesPerSecond=source->FramesPerSecond;copy->Duration=source->Duration;copy->ArticulationVersion=source->ArticulationVersion;copy->AnticipationSeconds=source->AnticipationSeconds;copy->GenerationInterpolation=source->GenerationInterpolation;copy->GenerationSettings=source->GenerationSettings==nullptr?nullptr:source->GenerationSettings->Copy();for each(auto curve in source->Curves)copy->Curves->Add(FacialAnimationGenerator::Copy(curve));resource=copy;}
        auto rig=session_->Project->Rig==nullptr?nullptr:PerformanceResourceSerializer::ReadRig(PerformanceResourceSerializer::WriteRig(session_->Project->Rig));job_=command;delete speechCancellation_;speechCancellation_=gcnew System::Threading::CancellationTokenSource();progress_->Visible=true;statusText_->Text="Exporting captured animation…";OdysseyUiDispatcher::StartWorker(worker_,gcnew array<Object^>{path,resource,rig,session_->Audio});
    }
    void MainForm::StartAudioLoad(String^ path, bool associate)
    {
        if (associate && (session_->FilePath->Length == 0 || session_->SelectedLine == nullptr)) throw gcnew InvalidOperationException("Save the project and select a dialogue line first.");
        session_->Stop(); job_ = "audio"; generationSnapshot_ = session_->Snapshot(); loadingPath_ = path; associateLoading_ = associate; loadingLineId_ = session_->SelectedLine == nullptr ? "" : session_->SelectedLine->Id;
        loadingReportPath_=session_->FilePath->Length==0 ? nullptr : Path::Combine(Path::GetDirectoryName(session_->FilePath),"matches.json");
        progress_->Visible = true; progress_->Style = ProgressBarStyle::Marquee; statusText_->Text = "Decoding " + Path::GetFileName(path); OdysseyUiDispatcher::StartWorker(worker_,path);
    }
    void MainForm::StartScreenplayImport(String^ path)
    {
        job_ = "script"; generationSnapshot_ = session_->Snapshot(); loadingPath_ = path;
        progress_->Visible = true; progress_->Style = ProgressBarStyle::Marquee;
        statusText_->Text = "Importing " + Path::GetFileName(path); OdysseyUiDispatcher::StartWorker(worker_,path);
    }
    void MainForm::StartAudioMatch(String^ path)
    {
        session_->Stop(); job_ = "match"; generationSnapshot_ = session_->Snapshot(); loadingPath_ = path;
        delete speechCancellation_; speechCancellation_ = gcnew System::Threading::CancellationTokenSource();
        progress_->Visible = true; progress_->Style = ProgressBarStyle::Marquee;
        statusText_->Text = "Recognising speech and matching screenplay…"; OdysseyUiDispatcher::StartWorker(worker_,path);
    }
    void MainForm::LoadAudio(Object^, DoWorkEventArgs^ e)
    {
        if (worker_->CancellationPending) { e->Cancel = true; return; }
        if(job_=="clearManualKeys"){
            auto work=safe_cast<Application::ManualKeyReset^>(e->Argument);
            try{work->Rebuild(speechCancellation_->Token);e->Result=work;}
            catch(OperationCanceledException^){e->Cancel=true;}
            return;
        }
        if(job_=="project"){try{e->Result=Application::ProjectLoader::Load(safe_cast<String^>(e->Argument),speechCancellation_->Token);}catch(OperationCanceledException^){e->Cancel=true;}return;}
        if(job_=="analyse"){auto clip=safe_cast<PcmAudio^>(e->Argument);e->Result=String::Format("Duration {0:F3} s; {1} Hz; {2} channels; peak {3:F4}; RMS {4:F4}.",clip->Duration,clip->SampleRate,clip->Channels,clip->Peak(0,clip->FrameCount),clip->Rms(0,clip->FrameCount));return;}
        if(job_=="unrealExport"||job_=="exportAnimation"||job_=="exportPhonemes"){auto args=safe_cast<array<Object^>^>(e->Argument);String^ path=safe_cast<String^>(args[0]);auto token=speechCancellation_->Token;String^ text;if(job_=="unrealExport"){auto baked=Odyssey::Classes::Systems::Dialogue::Characters::MetaHumanFaceMap::BakePreview(safe_cast<FacialAnimation^>(args[1]),safe_cast<Odyssey::Classes::Systems::Dialogue::Characters::FacialRigProfile^>(args[2]),token);text=Odyssey::Classes::Systems::Dialogue::Export::UnrealCurveTableExporter::Write(baked,token);auto wave=safe_cast<PcmAudio^>(args[3])->ToWave();token.ThrowIfCancellationRequested();String^ wavePath=Path::ChangeExtension(path,".wav"),^temporary=wavePath+"."+Guid::NewGuid().ToString("N")+".tmp";try{File::WriteAllBytes(temporary,wave);DialogueProjectSerializer::WriteAtomic(path,text);if(File::Exists(wavePath))File::Replace(temporary,wavePath,nullptr);else File::Move(temporary,wavePath);}finally{if(File::Exists(temporary))File::Delete(temporary);}}else{text=job_=="exportAnimation"?PerformanceResourceSerializer::WriteAnimation(safe_cast<FacialAnimation^>(args[1])):PerformanceResourceSerializer::WritePhonemes(safe_cast<Odyssey::Classes::Systems::Dialogue::Phonetics::PhonemeResource^>(args[1]));token.ThrowIfCancellationRequested();DialogueProjectSerializer::WriteAtomic(path,text);}e->Result="Exported "+path+(job_=="unrealExport"?" and PCM WAV. Import the CSV on the selected Unreal face mesh.":"");return;}
        if (job_ == "audio")
        {
            auto audio=OdysseyLipSync::Interoperability::AudioImporter::Load(safe_cast<String^>(e->Argument));
            Odyssey::Classes::Systems::Dialogue::Alignment::DialogueAudioMatchReport^ report=nullptr;
            String^ warning=nullptr;
            if(loadingReportPath_!=nullptr && File::Exists(loadingReportPath_))
            {
                try
                {
                    if((gcnew FileInfo(loadingReportPath_))->Length>32000000) throw gcnew FormatException("Match report exceeds 32 MB.");
                    report=Odyssey::Classes::Systems::Dialogue::Alignment::DialogueAudioMatchReport::FromJson(File::ReadAllText(loadingReportPath_));
                    auto hash=System::Security::Cryptography::SHA256::Create(); auto stream=File::OpenRead(loadingPath_);
                    String^ digest;
                    try { digest=BitConverter::ToString(hash->ComputeHash(stream))->Replace("-",""); }
                    finally { delete stream; delete hash; }
                    if(!String::Equals(digest,report->RecordingSha256,StringComparison::OrdinalIgnoreCase) || Math::Abs(report->Recognition->Duration-audio->Duration)>.25)
                        throw gcnew FormatException("Saved matches belong to another recording or have no verified audio hash.");
                }
                catch(Exception^ error) { report=nullptr; warning="Matching report skipped: "+error->Message; }
            }
            e->Result=gcnew array<Object^>{audio,report,warning};
        }
        else if (job_ == "script") e->Result = ScreenplayDocumentImporter::Load(safe_cast<String^>(e->Argument));
        else if (job_ == "match")
        {
            try
            {
                String^ root = Application::ApplicationPaths::SharedPath("Tools/LipSyncSpeech");
                String^ python = Environment::GetEnvironmentVariable("ODYSSEY_SPEECH_PYTHON");
                String^ script = Environment::GetEnvironmentVariable("ODYSSEY_SPEECH_WORKER");
                String^ model = Environment::GetEnvironmentVariable("ODYSSEY_SPEECH_MODEL");
                auto provider = gcnew ExternalWordRecognitionProvider(String::IsNullOrEmpty(python) ? Path::Combine(root, "Scripts/python.exe") : python,
                    String::IsNullOrEmpty(script) ? Path::Combine(AppDomain::CurrentDomain->BaseDirectory, "Providers/recognize_words.py") : script,
                    String::IsNullOrEmpty(model) ? Path::Combine(root, "models/small.en") : model);
                auto token = speechCancellation_->Token;
                auto audio = OdysseyLipSync::Interoperability::AudioImporter::Load(loadingPath_);
                auto recognition = provider->Recognize(loadingPath_, "en", token);
                auto project = DialogueProjectSerializer::Deserialize(generationSnapshot_);
                auto report = Odyssey::Classes::Systems::Dialogue::Alignment::DialogueAudioMatcher::Match(project->Lines, recognition, token);
                report->RecordingName = Path::GetFileName(loadingPath_);
                auto hash = System::Security::Cryptography::SHA256::Create(); auto stream = File::OpenRead(loadingPath_);
                try { report->RecordingSha256 = BitConverter::ToString(hash->ComputeHash(stream))->Replace("-", "")->ToLowerInvariant(); }
                finally { delete stream; delete hash; }
                e->Result = gcnew array<Object^>{report, audio};
            }
            catch (OperationCanceledException^) { e->Cancel = true; return; }
        }
        else
        {
            auto project = DialogueProjectSerializer::Deserialize(generationSnapshot_);
            auto generator = gcnew ScriptPhonemeGenerator(nullptr, gcnew EnglishGraphemeProvider());
            int first = job_ == "generateAll" ? 0 : generationIndex_, end = job_ == "generateAll" ? project->Lines->Count : first + 1;
            for (int i = first; i < end; ++i)
            {
                if (worker_->CancellationPending) { e->Cancel = true; return; }
                auto line = project->Lines[i];
                if (job_ == "expression")
                {
                    auto layer = gcnew Odyssey::Classes::Systems::Dialogue::Expressions::ExpressionLayer();
                    layer->Emotion = safe_cast<Odyssey::Classes::Systems::Dialogue::Expressions::FacialEmotion>(Enum::Parse(Odyssey::Classes::Systems::Dialogue::Expressions::FacialEmotion::typeid,line->Emotion,true));
                    layer->Intensity = line->Intensity; layer->End = line->Animation->Duration;
                    auto layers = gcnew System::Collections::Generic::List<Odyssey::Classes::Systems::Dialogue::Expressions::ExpressionLayer^>(); layers->Add(layer);
                    Odyssey::Classes::Systems::Dialogue::Expressions::ExpressionComposer::Apply(line->Animation,layers); continue;
                }
                if (job_ != "generateAligned")
                {
                    if (line->Phonemes != nullptr) for each (auto phone in line->Phonemes->Items) if (phone->Manual) throw gcnew InvalidOperationException("Manual phoneme corrections exist. Generate from existing phonemes to preserve them.");
                    line->Phonemes = generator->Generate(line->Text, line->Language, project->WordsPerMinute, line->PauseSeconds, System::Threading::CancellationToken::None); line->Phonemes->DialogueId = line->Id;
                }
                line->Animation = FacialAnimationGenerator::Generate(line->Phonemes, project->FramesPerSecond, 1, line->Animation, project->AnticipationSeconds, project->GenerationInterpolation, project->GenerationSettings);
                line->Status = DialogueStatus::Animated; worker_->ReportProgress((i-first+1)*100/(end-first));
            }
            e->Result = DialogueProjectSerializer::Serialize(project);
        }
        if (worker_->CancellationPending) e->Cancel = true;
    }
    void MainForm::ProcessingProgress(Object^, ProgressChangedEventArgs^ e) { if(disposing_)return;progress_->Value = e->ProgressPercentage; statusText_->Text = String::Format("Generating animation: {0}%", e->ProgressPercentage); }
    void MainForm::AudioLoaded(Object^, RunWorkerCompletedEventArgs^ e)
    {
        if(disposing_){delete worker_;delete speechCancellation_;return;}
        progress_->Visible = true; progress_->Style=ProgressBarStyle::Continuous;progress_->Value=0;
        if(job_=="project"){ProjectLoaded(e);return;}
        try
        {
            if (e->Cancelled) { Log("Processing cancelled; result discarded."); return; } if (e->Error != nullptr) throw e->Error;
            if(job_=="clearManualKeys"){
                if(speechCancellation_->IsCancellationRequested){Log("Clear cancelled.");return;}
                session_->CommitManualKeyReset(safe_cast<Application::ManualKeyReset^>(e->Result));
                production_->SetPreviewStatus("Manual keys cleared. Ctrl+Alt+Z restores the previous animation.");
                commands_->Refresh();return;
            }
            if(job_=="analyse"||job_=="unrealExport"||job_=="exportAnimation"||job_=="exportPhonemes"){Log(safe_cast<String^>(e->Result));return;}
            if (session_->Snapshot() != generationSnapshot_) throw gcnew InvalidOperationException("Project changed during processing. Result discarded to preserve edits.");
            if (job_ == "match")
            {
                auto result = safe_cast<array<Object^>^>(e->Result);
                auto report = safe_cast<Odyssey::Classes::Systems::Dialogue::Alignment::DialogueAudioMatchReport^>(result[0]);
                lastMatch_ = report; lastMatchAudio_=safe_cast<PcmAudio^>(result[1]); lastMatchProject_=session_->FilePath;
                  session_->SetAudio(safe_cast<PcmAudio^>(result[1])); waveform_->ResetView(); workspace_->SelectedIndex = 1;
                  if (presentationDirectory_ != nullptr)
                  {
                      File::WriteAllText(Path::Combine(presentationDirectory_, "workflow.log"), output_->Text + String::Format("Matched {0} lines; coverage {1:P1}. Generating recording performance.\r\n",report->Matches->Count,report->RecordingCoverage));
                      auto presentation = gcnew RecordingPreviewForm(report, session_->Audio, presentationAudio_, presentationDirectory_);
                      presentation->Show(this); return;
                  }
                  auto review = gcnew AudioMatchForm(session_, report);
                if (verificationMode_) { review->ShowInTaskbar = false; review->StartPosition = FormStartPosition::Manual; review->Location = Point(-30000,-30000); }
                review->Show(this);
                Log(String::Format("Matched {0} candidate dialogue paragraphs; {1:P1} recognised-word coverage. Review and audition before using timings.", report->Matches->Count, report->RecordingCoverage)); return;
            }
            if (job_ == "script")
            {
                if (screenplay_->Text->Replace("\r", "") != session_->Project->Screenplay->Replace("\r", "")) throw gcnew InvalidOperationException("Screenplay was edited during import. Result discarded to preserve edits.");
                session_->SetScreenplay(safe_cast<String^>(e->Result)); workspace_->SelectedIndex = 0;
                int unassigned = System::Text::RegularExpressions::Regex::Matches(session_->Project->Screenplay, "(?m)^\\[unassigned\\]")->Count;
                if (unassigned > 0) Log(String::Format("Review required: {0} quoted paragraphs have no identified speaker and were marked [unassigned].", unassigned));
                Log("Imported screenplay text from " + loadingPath_ + ". Review the text, then Extract dialogue.");
                if (presentationDirectory_ != nullptr)
                {
                    Execute("extract"); session_->Project->Name = Path::GetFileNameWithoutExtension(presentationScript_);
                    session_->Save(Path::Combine(presentationDirectory_, "manuscript.json"));
                    Log(String::Format("Identified {0} dialogue paragraphs. Starting acoustic recognition of {1}.",session_->Project->Lines->Count,Path::GetFileName(presentationAudio_)));
                    File::WriteAllText(Path::Combine(presentationDirectory_, "workflow.log"),output_->Text);
                    StartAudioMatch(presentationAudio_);
                }
                return;
            }
            if (job_ != "audio") { session_->ApplySnapshot(safe_cast<String^>(e->Result)); workspace_->SelectedIndex = 3; Log("Generated animation; manual/locked channels preserved. Script estimates require pronunciation and artistic review."); return; }
            if ((session_->SelectedLine==nullptr ? "" : session_->SelectedLine->Id)!=loadingLineId_) throw gcnew InvalidOperationException("Dialogue selection changed while loading.");
            if (associateLoading_) session_->AssociateAudio(loadingPath_);
            auto loaded=safe_cast<array<Object^>^>(e->Result);
            lastMatch_=safe_cast<Odyssey::Classes::Systems::Dialogue::Alignment::DialogueAudioMatchReport^>(loaded[1]);
            lastMatchAudio_=safe_cast<PcmAudio^>(loaded[0]); lastMatchProject_=session_->FilePath;
            session_->SetAudio(lastMatchAudio_); session_->SetMatches(lastMatch_); waveform_->ResetView(); workspace_->SelectedIndex = 1; Log("Decoded " + loadingPath_);
            if(loaded[2]!=nullptr) Log(safe_cast<String^>(loaded[2]));
            if(lastMatch_!=nullptr) Log(String::Format("Restored {0} candidate dialogue matches; recording SHA-256 verified.",lastMatch_->Matches->Count));
            if(expressionProject_!=nullptr) { expressionProject_=nullptr; if(presentBothEditors_) Execute("recordingPerformance"); Execute("upperFace"); if(launchMetaHuman_) { Execute("metaHumanPreview"); } }
            if(pendingEditor_!=nullptr) { String^ command=pendingEditor_; pendingEditor_=nullptr; Execute(command); }
        }
        catch (Exception^ error) { Report(error); }
        finally { pendingEditor_=nullptr;if(!worker_->IsBusy)generationSnapshot_=nullptr; RefreshPosition(this, EventArgs::Empty); }
    }
    void MainForm::ShowTimeline(String^ title, bool waveform)
    {
        auto form = gcnew Form(); form->Text = title + " — OdysseyLipSync"; form->Size = Drawing::Size(900, 320); form->MinimumSize = Drawing::Size(400, 200);
        form->Controls->Add(gcnew OdysseyLipSync::Controls::TimelineControl(session_, title, waveform)); form->Show(this);
    }
    void MainForm::ResetLayout()
    {
        if(production_!=nullptr&&production_->Visible)production_->SetWorkspace("Default");
        outer_->Panel1Collapsed = false; inspectorSplit_->Panel2Collapsed = false; bottom_->Panel2Collapsed = false;
        outer_->SplitterDistance = Math::Max(180, Math::Min(240, outer_->Width - 655));
        inspectorSplit_->SplitterDistance = Math::Max(380, inspectorSplit_->Width - 255);
        bottom_->SplitterDistance = Math::Max(260, bottom_->Height - 150);
    }
    void MainForm::Log(String^ message) {if(production_!=nullptr)production_->WriteOutput("Info",message); output_->AppendText(DateTime::Now.ToString("HH:mm:ss") + "  " + message + "\r\n"); }
    void MainForm::Report(Exception^ error) {if(production_!=nullptr)production_->WriteOutput("Error",error->Message); errors_->Items->Add(error->Message); reports_->SelectedIndex = 1; Log(error->ToString()); if (!verificationMode_) MessageBox::Show(this, error->Message, "OdysseyLipSync", MessageBoxButtons::OK, MessageBoxIcon::Error); }
    Odyssey::Classes::Systems::Dialogue::Alignment::DialogueAudioMatchReport^ MainForm::VerifyMatching(String^ projectPath, String^ audioPath)
    {
        ShowProduction();
        verificationMode_ = true; ShowInTaskbar = false; StartPosition = FormStartPosition::Manual; Location = Point(-30000,-30000);
        Show(); System::Windows::Forms::Application::DoEvents();
        session_->Open(projectPath); String^ original = session_->Snapshot();
        System::Threading::SynchronizationContext::SetSynchronizationContext(gcnew WindowsFormsSynchronizationContext());
        StartAudioMatch(audioPath); auto timeout = System::Diagnostics::Stopwatch::StartNew();
        while ((worker_->IsBusy || lastMatch_ == nullptr) && errors_->Items->Count == 0 && timeout->Elapsed.TotalMinutes < 8)
        { System::Windows::Forms::Application::DoEvents(); System::Threading::Thread::Sleep(20); }
        if (worker_->IsBusy) { speechCancellation_->Cancel(); while (worker_->IsBusy) { System::Windows::Forms::Application::DoEvents(); System::Threading::Thread::Sleep(20); } }
        System::Windows::Forms::Application::DoEvents();
        if (lastMatch_ == nullptr || lastMatch_->Matches->Count == 0 || OwnedForms->Length == 0 || session_->Snapshot() != original)
            throw gcnew InvalidOperationException("Recording matching workflow failed: " + output_->Text);
        Form^ review = OwnedForms[0]; auto bitmap = gcnew Bitmap(review->Width, review->Height);
        try { review->DrawToBitmap(bitmap, Rectangle(0,0,bitmap->Width,bitmap->Height)); bitmap->Save(Path::Combine(Path::GetDirectoryName(projectPath), "audio-match-review.png")); }
        finally { delete bitmap; }
        return lastMatch_;
    }
    void MainForm::VerifyLayout(String^ evidenceDirectory)
    {
        VerifyProjectOpening(evidenceDirectory);
        ShowProduction();
        verificationMode_ = true;
        ShowInTaskbar = false; StartPosition = FormStartPosition::Manual; Location = Point(-30000,-30000);
        Show(); System::Windows::Forms::Application::DoEvents(); PerformLayout();
        ShowProduction(); PerformLayout(); production_->Verify(evidenceDirectory); ShowProduction();
        for each (Drawing::Size size in gcnew array<Drawing::Size>{ Drawing::Size(1280,720), Drawing::Size(1920,1080), Drawing::Size(2560,1440), Drawing::Size(3840,2160), Drawing::Size(1024,640), Drawing::Size(1280,720) })
        {
            Size = size; PerformLayout(); ResetLayout();
            ShowProduction(); PerformLayout(); production_->Verify(evidenceDirectory); ShowProduction();
            if (workspace_->Width < 300 || workspace_->Height < 200 || properties_->Width < 150) throw gcnew InvalidOperationException("Invalid workspace layout bounds.");
        }
        if (menu_->Items->Count != 13 || workspace_->TabPages->Count != 4) throw gcnew InvalidOperationException("Missing application surfaces.");
        // Render empty timelines at compact, minimum-height and enlarged-font sizes.
        auto emptySession=gcnew OdysseyLipSync::Application::DocumentSession();
        try
        {
            for(int variant=0;variant<4;++variant)
            {
                auto timeline=gcnew OdysseyLipSync::Controls::TimelineControl(emptySession,"Audio waveform",true);
                auto font=gcnew Drawing::Font("Segoe UI",variant==2?14.0f:9.0f);
                try
                {
                    timeline->Dock=DockStyle::None;timeline->MinimumSize=Drawing::Size(80,32);
                    timeline->Size=Drawing::Size(variant==1?160:500,variant==1?32:variant==3?150:56);
                    timeline->Font=font;timeline->Compact=variant!=3;timeline->CreateControl();
                    auto image=gcnew Bitmap(timeline->Width,timeline->Height);
                    try{timeline->DrawToBitmap(image,Rectangle(Point::Empty,timeline->Size));image->Save(Path::Combine(evidenceDirectory,"empty-waveform-"+variant+".png"));}
                    finally{delete image;}
                }
                finally{delete timeline;delete font;}
            }
        }
        finally{delete emptySession;}
        session_->Project->Screenplay = "INT. STUDIO - DAY\r\n\r\nALEX: Hello there.\r\n"; session_->ExtractDialogue();
        if (session_->Project->Lines->Count != 1) throw gcnew InvalidOperationException("SDK screenplay interop failed.");
        auto clip = gcnew PcmAudio(8000, 1, gcnew array<float>(8000)); session_->SetAudio(clip); session_->Seek(0.5);
        Bitmap^ bitmap = gcnew Bitmap(800, 200); try { waveform_->DrawToBitmap(bitmap, Rectangle(0,0,800,200)); } finally { delete bitmap; }
        System::Threading::SynchronizationContext::SetSynchronizationContext(gcnew WindowsFormsSynchronizationContext()); Execute("generate"); auto timeout = System::Diagnostics::Stopwatch::StartNew();
        while ((worker_->IsBusy || session_->Animation == nullptr) && timeout->Elapsed.TotalSeconds < 10) { System::Windows::Forms::Application::DoEvents(); System::Threading::Thread::Sleep(5); }
        System::Windows::Forms::Application::DoEvents();
        if (worker_->IsBusy || session_->Animation == nullptr || session_->Animation->Curves->Count != 15) throw gcnew InvalidOperationException(String::Format("Background generation workflow failed. busy={0}, selection={1}, animation={2}. Output: {3}", worker_->IsBusy,session_->SelectedIndex,session_->Animation==nullptr ? -1 : session_->Animation->Curves->Count,output_->Text));
        for each(String^ exportKind in gcnew array<String^>{"exportAnimation","exportPhonemes","unrealExport"}){String^ exported=Path::Combine(evidenceDirectory,exportKind+(exportKind=="unrealExport"?".csv":".json"));String^ snapshot=session_->Snapshot();StartExport(exportKind,exported);timeout->Restart();while(worker_->IsBusy&&timeout->Elapsed.TotalSeconds<10){System::Windows::Forms::Application::DoEvents();System::Threading::Thread::Sleep(5);}System::Windows::Forms::Application::DoEvents();if(worker_->IsBusy||!File::Exists(exported)||session_->Snapshot()!=snapshot){File::WriteAllText(Path::Combine(evidenceDirectory,"export-before.json"),snapshot);File::WriteAllText(Path::Combine(evidenceDirectory,"export-after.json"),session_->Snapshot());throw gcnew InvalidOperationException(String::Format("Asynchronous export failed: {0}; busy={1}; elapsed={2:F2}s; output={3}",exportKind,worker_->IsBusy,timeout->Elapsed.TotalSeconds,output_->Text));}if(exportKind=="exportAnimation")PerformanceResourceSerializer::ReadAnimation(File::ReadAllText(exported));if(exportKind=="exportPhonemes")PerformanceResourceSerializer::ReadPhonemes(File::ReadAllText(exported));if(exportKind=="unrealExport"&&!File::Exists(Path::ChangeExtension(exported,".wav")))throw gcnew InvalidOperationException("Unreal export omitted audio");}
        String^ identifier = session_->SelectedLine->Id; String^ before = session_->Snapshot();
        session_->SelectedLine->Text = "Revised dialogue"; session_->CommitProperties(before); session_->Undo();
        if (session_->SelectedLine->Text != "Hello there." || session_->SelectedLine->Id != identifier) throw gcnew InvalidOperationException("Document edit history failed.");
        session_->Redo(); session_->Undo(); session_->Seek(0.3); workspace_->SelectedIndex = 3;
        auto graph = safe_cast<OdysseyLipSync::Controls::AnimationGraphControl^>(workspace_->TabPages[3]->Controls[0]);
        auto target = session_->Animation->Curves[0]->Keys[3]; auto priorInterpolation = target->Interpolation;
        auto flags = System::Reflection::BindingFlags::Instance | System::Reflection::BindingFlags::NonPublic;
        auto targetPoint=safe_cast<PointF>(graph->GetType()->GetMethod("KeyPoint",flags)->Invoke(graph,gcnew array<Object^>{target}));
        int x=static_cast<int>(Math::Round(targetPoint.X*graph->DeviceDpi/96.0));
        int y=static_cast<int>(Math::Round(targetPoint.Y*graph->DeviceDpi/96.0));
        if(safe_cast<int>(graph->GetType()->GetMethod("HitKey",flags)->Invoke(graph,gcnew array<Object^>{Point(static_cast<int>(Math::Round(targetPoint.X)),static_cast<int>(Math::Round(targetPoint.Y)))}))!=3)
            throw gcnew InvalidOperationException("Rendered graph key and input hit geometry disagree.");
        auto mouse = gcnew MouseEventArgs(System::Windows::Forms::MouseButtons::Left,1,x,y,0);
        graph->GetType()->GetMethod("OnMouseDown",flags)->Invoke(graph,gcnew array<Object^>{mouse});
        graph->GetType()->GetMethod("OnMouseUp",flags)->Invoke(graph,gcnew array<Object^>{mouse});
        graph->GetType()->GetMethod("OnKeyDown",flags)->Invoke(graph,gcnew array<Object^>{gcnew KeyEventArgs(Keys::I)});
        if (!session_->Animation->Curves[0]->Manual || session_->Animation->Curves[0]->Keys[3]->Interpolation == priorInterpolation) throw gcnew InvalidOperationException("Graph key selection/interpolation failed.");
        int keys = session_->Animation->Curves[0]->Keys->Count;
        graph->GetType()->GetMethod("OnKeyDown",flags)->Invoke(graph,gcnew array<Object^>{gcnew KeyEventArgs(Keys::Delete)});
        if (session_->Animation->Curves[0]->Keys->Count != keys-1) throw gcnew InvalidOperationException("Graph key deletion failed.");
        graph->GetType()->GetMethod("OnMouseDoubleClick",flags)->Invoke(graph,gcnew array<Object^>{mouse});
        if (session_->Animation->Curves[0]->Keys->Count != keys) throw gcnew InvalidOperationException("Graph key insertion failed.");
        session_->Undo(); session_->Undo(); session_->Undo();
        // Exercise editing gestures on sparse source keys, independently of generated density.
        auto editSession=gcnew Application::DocumentSession();auto editHost=gcnew Form();
        try
        {
            editSession->AddLine();auto anim=gcnew FacialAnimation();anim->DialogueId=editSession->SelectedLine->Id;anim->Duration=4;
            auto source=gcnew FacialCurve();source->Channel="jawOpen";
            array<double>^ values=gcnew array<double>{.1,.3,.7,.9,.6};for(int i=0;i<5;++i){auto k=gcnew FacialKey();k->Time=i;k->Value=values[i];k->Interpolation=FacialInterpolation::Linear;source->Keys->Add(k);}anim->Curves->Add(source);editSession->SelectedLine->Animation=anim;editSession->Notify();
            auto editGraph=gcnew OdysseyLipSync::Controls::AnimationGraphControl(editSession);editHost->ClientSize=Drawing::Size(1000,500);editHost->Controls->Add(editGraph);editHost->ShowInTaskbar=false;editHost->StartPosition=FormStartPosition::Manual;editHost->Location=Point(-30000,-30000);editHost->Show();editHost->PerformLayout();
            auto down=editGraph->GetType()->GetMethod("OnMouseDown",flags);auto move=editGraph->GetType()->GetMethod("OnMouseMove",flags);auto up=editGraph->GetType()->GetMethod("OnMouseUp",flags);auto press=editGraph->GetType()->GetMethod("OnKeyDown",flags);
            // Middle drag moves the view in both axes without authoring animation or seeking.
            auto graphType=editGraph->GetType();String^ beforePan=editSession->Snapshot();double panPosition=editSession->Position;bool panUndo=editSession->CanUndo;
            graphType->GetField("zoom_",flags)->SetValue(editGraph,2.0);
            double dpiScale=editGraph->DeviceDpi/96.0;
            down->Invoke(editGraph,gcnew array<Object^>{gcnew MouseEventArgs(System::Windows::Forms::MouseButtons::Middle,1,static_cast<int>(500*dpiScale),static_cast<int>(200*dpiScale),0)});
            move->Invoke(editGraph,gcnew array<Object^>{gcnew MouseEventArgs(System::Windows::Forms::MouseButtons::Middle,1,static_cast<int>(420*dpiScale),static_cast<int>(240*dpiScale),0)});
            if(safe_cast<double>(graphType->GetField("offset_",flags)->GetValue(editGraph))<=0||safe_cast<double>(graphType->GetField("valueOffset_",flags)->GetValue(editGraph))<=0)throw gcnew InvalidOperationException("Middle drag must pan both curve axes.");
            auto pannedKey=safe_cast<PointF>(graphType->GetMethod("KeyPoint",flags)->Invoke(editGraph,gcnew array<Object^>{source->Keys[1]}));
            double hitValue=safe_cast<double>(graphType->GetMethod("ValueAt",flags)->Invoke(editGraph,gcnew array<Object^>{static_cast<int>(Math::Round(pannedKey.Y))}));
            if(Math::Abs(hitValue-.3)>.005)throw gcnew InvalidOperationException("Panned key hit coordinates do not match the rendered value.");
            up->Invoke(editGraph,gcnew array<Object^>{gcnew MouseEventArgs(System::Windows::Forms::MouseButtons::Middle,1,static_cast<int>(420*dpiScale),static_cast<int>(240*dpiScale),0)});
            if(editGraph->Capture||safe_cast<bool>(graphType->GetField("panning_",flags)->GetValue(editGraph))||editSession->Position!=panPosition||editSession->Snapshot()!=beforePan||editSession->CanUndo!=panUndo)throw gcnew InvalidOperationException("Panning edited animation, moved time, or retained mouse capture.");
            down->Invoke(editGraph,gcnew array<Object^>{gcnew MouseEventArgs(System::Windows::Forms::MouseButtons::Middle,1,static_cast<int>(500*dpiScale),static_cast<int>(200*dpiScale),0)});editGraph->Capture=false;
            if(safe_cast<bool>(graphType->GetField("panning_",flags)->GetValue(editGraph))||editGraph->Cursor!=Cursors::Default)throw gcnew InvalidOperationException("Losing mouse capture must end panning.");
            graphType->GetMethod("FitTimeline",flags)->Invoke(editGraph,gcnew array<Object^>{nullptr,EventArgs::Empty});
            if(safe_cast<double>(graphType->GetField("valueOffset_",flags)->GetValue(editGraph))!=0)throw gcnew InvalidOperationException("Fit must restore the curve value range after panning.");
            auto firstPoint=safe_cast<PointF>(graphType->GetMethod("KeyPoint",flags)->Invoke(editGraph,gcnew array<Object^>{editSession->Animation->Curves[0]->Keys[1]}));
            int px=static_cast<int>(Math::Round(firstPoint.X*dpiScale)),py=static_cast<int>(Math::Round(firstPoint.Y*dpiScale)),dragPixels=static_cast<int>(Math::Round(40*dpiScale));
            auto initial=gcnew MouseEventArgs(System::Windows::Forms::MouseButtons::Left,1,px,py,0);auto dragged=gcnew MouseEventArgs(System::Windows::Forms::MouseButtons::Left,1,px+dragPixels,py-dragPixels,0);
            down->Invoke(editGraph,gcnew array<Object^>{initial});move->Invoke(editGraph,gcnew array<Object^>{dragged});up->Invoke(editGraph,gcnew array<Object^>{dragged});
            if(editSession->Animation->Curves[0]->Keys[1]->Time<=1||editSession->Animation->Curves[0]->Keys[1]->Value<=.3||!editSession->CanUndo)throw gcnew InvalidOperationException("Key drag did not commit time and value on release.");
            editSession->Undo();if(editSession->Animation->Curves[0]->Keys[1]->Time!=1)throw gcnew InvalidOperationException("Key drag undo failed.");editSession->Redo();editSession->Undo();
            safe_cast<ToolStripButton^>(editGraph->GetType()->GetField("boxTool_",flags)->GetValue(editGraph))->Checked=true;
            firstPoint=safe_cast<PointF>(graphType->GetMethod("KeyPoint",flags)->Invoke(editGraph,gcnew array<Object^>{editSession->Animation->Curves[0]->Keys[1]}));
            auto secondPoint=safe_cast<PointF>(graphType->GetMethod("KeyPoint",flags)->Invoke(editGraph,gcnew array<Object^>{editSession->Animation->Curves[0]->Keys[2]}));
            int boxLeft=static_cast<int>(Math::Floor((Math::Min(firstPoint.X,secondPoint.X)-12)*dpiScale)),boxTop=static_cast<int>(Math::Floor((Math::Min(firstPoint.Y,secondPoint.Y)-12)*dpiScale));
            int boxRight=static_cast<int>(Math::Ceiling((Math::Max(firstPoint.X,secondPoint.X)+12)*dpiScale)),boxBottom=static_cast<int>(Math::Ceiling((Math::Max(firstPoint.Y,secondPoint.Y)+12)*dpiScale));
            down->Invoke(editGraph,gcnew array<Object^>{gcnew MouseEventArgs(System::Windows::Forms::MouseButtons::Left,1,boxLeft,boxTop,0)});
            move->Invoke(editGraph,gcnew array<Object^>{gcnew MouseEventArgs(System::Windows::Forms::MouseButtons::Left,1,boxRight,boxBottom,0)});
            up->Invoke(editGraph,gcnew array<Object^>{gcnew MouseEventArgs(System::Windows::Forms::MouseButtons::Left,1,boxRight,boxBottom,0)});
            auto selectedKeys=safe_cast<System::Collections::Generic::HashSet<int>^>(editGraph->GetType()->GetField("selected_",flags)->GetValue(editGraph));
            if(selectedKeys->Count!=2||!selectedKeys->Contains(1)||!selectedKeys->Contains(2))throw gcnew InvalidOperationException("Marquee must select exactly the enclosed keys.");
            auto applyMode=editGraph->GetType()->GetMethod("ApplyMode",flags);applyMode->Invoke(editGraph,gcnew array<Object^>{FacialInterpolation::EaseInOut});
            for(int i=1;i<=2;++i)if(editSession->Animation->Curves[0]->Keys[i]->Interpolation!=FacialInterpolation::EaseInOut)throw gcnew InvalidOperationException("Batch interpolation missed a selected key.");
            down->Invoke(editGraph,gcnew array<Object^>{initial});move->Invoke(editGraph,gcnew array<Object^>{dragged});up->Invoke(editGraph,gcnew array<Object^>{dragged});
            source=editSession->Animation->Curves[0];if(Math::Abs(source->Keys[2]->Time-source->Keys[1]->Time-1)>1e-10||Math::Abs(source->Keys[2]->Value-source->Keys[1]->Value-.4)>1e-10)throw gcnew InvalidOperationException("Group dragging changed key spacing.");
            press->Invoke(editGraph,gcnew array<Object^>{gcnew KeyEventArgs(Keys::L)});applyMode->Invoke(editGraph,gcnew array<Object^>{FacialInterpolation::Constant});if(source->Keys[1]->Interpolation!=FacialInterpolation::EaseInOut)throw gcnew InvalidOperationException("Locked curve accepted edits.");press->Invoke(editGraph,gcnew array<Object^>{gcnew KeyEventArgs(Keys::L)});
            applyMode->Invoke(editGraph,gcnew array<Object^>{FacialInterpolation::Bezier});
            editSession->Seek(1.5);press->Invoke(editGraph,gcnew array<Object^>{gcnew KeyEventArgs(Keys::M)});if(editSession->SelectedLine->Markers->Count!=1)throw gcnew InvalidOperationException("Graph M shortcut failed.");
            auto audioView=gcnew OdysseyLipSync::Controls::TimelineControl(editSession,"Audio - M: marker",true);audioView->Size=Drawing::Size(1000,120);
            editSession->Seek(2.5);audioView->GetType()->GetMethod("OnKeyDown",flags)->Invoke(audioView,gcnew array<Object^>{gcnew KeyEventArgs(Keys::M)});if(editSession->SelectedLine->Markers->Count!=2)throw gcnew InvalidOperationException("Shared audio/curve markers failed.");
            auto capture=gcnew Bitmap(editGraph->Width,editGraph->Height);editGraph->DrawToBitmap(capture,Rectangle(0,0,capture->Width,capture->Height));capture->Save(Path::Combine(evidenceDirectory,"curve-editing.png"));delete capture;
            capture=gcnew Bitmap(1000,120);audioView->DrawToBitmap(capture,Rectangle(0,0,1000,120));capture->Save(Path::Combine(evidenceDirectory,"timeline-markers.png"));delete capture;delete audioView;
            // Multi-track dope sheet: box-select two rows, move together, and undo as one edit.
            auto second=FacialAnimationGenerator::Copy(editSession->Animation->Curves[0]);second->Channel="lipClose";second->Manual=false;editSession->Animation->Curves->Add(second);editSession->Notify();
            auto dope=safe_cast<ToolStripButton^>(editGraph->GetType()->GetField("dope_",flags)->GetValue(editGraph));dope->Checked=true;
            auto trackPoint=graphType->GetMethod("TrackKeyPoint",flags);
            firstPoint=safe_cast<PointF>(trackPoint->Invoke(editGraph,gcnew array<Object^>{safe_cast<Object^>(0),editSession->Animation->Curves[0]->Keys[1]}));
            secondPoint=safe_cast<PointF>(trackPoint->Invoke(editGraph,gcnew array<Object^>{1,second->Keys[1]}));
            boxLeft=static_cast<int>(Math::Floor((Math::Min(firstPoint.X,secondPoint.X)-14)*dpiScale));boxTop=static_cast<int>(Math::Floor((Math::Min(firstPoint.Y,secondPoint.Y)-10)*dpiScale));
            boxRight=static_cast<int>(Math::Ceiling((Math::Max(firstPoint.X,secondPoint.X)+14)*dpiScale));boxBottom=static_cast<int>(Math::Ceiling((Math::Max(firstPoint.Y,secondPoint.Y)+10)*dpiScale));
            down->Invoke(editGraph,gcnew array<Object^>{gcnew MouseEventArgs(System::Windows::Forms::MouseButtons::Left,1,boxLeft,boxTop,0)});
            String^ dopeGesture=String::Format("first={0}; second={1}; box={2}; DPI={3}; plotTop={4}; rowHeight={5}; modifiers={6}; boxing={7}; capture={8}; master={9}; box tool={10}; listTop={11}",firstPoint,secondPoint,Rectangle::FromLTRB(boxLeft,boxTop,boxRight,boxBottom),editGraph->DeviceDpi,graphType->GetMethod("PlotTop",flags)->Invoke(editGraph,nullptr),graphType->GetMethod("TrackHeight",flags)->Invoke(editGraph,nullptr),Control::ModifierKeys,graphType->GetField("boxing_",flags)->GetValue(editGraph),editGraph->Capture,graphType->GetField("master_",flags)->GetValue(editGraph),safe_cast<ToolStripButton^>(graphType->GetField("boxTool_",flags)->GetValue(editGraph))->Checked,safe_cast<ListBox^>(graphType->GetField("channels_",flags)->GetValue(editGraph))->TopIndex);
            move->Invoke(editGraph,gcnew array<Object^>{gcnew MouseEventArgs(System::Windows::Forms::MouseButtons::Left,1,boxRight,boxBottom,0)});up->Invoke(editGraph,gcnew array<Object^>{gcnew MouseEventArgs(System::Windows::Forms::MouseButtons::Left,1,boxRight,boxBottom,0)});
            auto group=safe_cast<System::Collections::Generic::Dictionary<int,System::Collections::Generic::HashSet<int>^>^>(editGraph->GetType()->GetField("group_",flags)->GetValue(editGraph));
            if(!group->ContainsKey(0)||!group->ContainsKey(1)||group[0]->Count!=1||group[1]->Count!=1)throw gcnew InvalidOperationException(String::Format("Dope marquee did not select across tracks. {0}; selected0={1}; selected1={2}; boxAfter={3}",dopeGesture,group->ContainsKey(0)?group[0]->Count:-1,group->ContainsKey(1)?group[1]->Count:-1,graphType->GetField("box_",flags)->GetValue(editGraph)));
            double beforeTime=second->Keys[1]->Time;int keyX=static_cast<int>(Math::Round(firstPoint.X*dpiScale)),keyY=static_cast<int>(Math::Round(firstPoint.Y*dpiScale)),dopeDrag=static_cast<int>(Math::Round(30*dpiScale));down->Invoke(editGraph,gcnew array<Object^>{gcnew MouseEventArgs(System::Windows::Forms::MouseButtons::Left,1,keyX,keyY,0)});move->Invoke(editGraph,gcnew array<Object^>{gcnew MouseEventArgs(System::Windows::Forms::MouseButtons::Left,1,keyX+dopeDrag,keyY,0)});up->Invoke(editGraph,gcnew array<Object^>{gcnew MouseEventArgs(System::Windows::Forms::MouseButtons::Left,1,keyX+dopeDrag,keyY,0)});
            if(second->Keys[1]->Time<=beforeTime||Math::Abs(second->Keys[1]->Time-editSession->Animation->Curves[0]->Keys[1]->Time)>1e-9)throw gcnew InvalidOperationException("Dope group movement lost synchronization.");editSession->Undo();if(editSession->Animation->Curves[1]->Keys[1]->Time!=beforeTime)throw gcnew InvalidOperationException("Dope multi-track undo failed.");
            capture=gcnew Bitmap(editGraph->Width,editGraph->Height);editGraph->DrawToBitmap(capture,Rectangle(0,0,capture->Width,capture->Height));capture->Save(Path::Combine(evidenceDirectory,"dope-sheet.png"));delete capture;
            auto search=safe_cast<TextBox^>(editGraph->GetType()->GetField("search_",flags)->GetValue(editGraph));search->Text="lipClose";auto ids=safe_cast<System::Collections::Generic::List<int>^>(editGraph->GetType()->GetField("channelIds_",flags)->GetValue(editGraph));if(ids->Count!=1||ids[0]!=1)throw gcnew InvalidOperationException("Filtered track identity changed.");search->Clear();dope->Checked=false;
            auto generation=gcnew AnimationGenerationForm(gcnew Application::ProductionManifest(),editSession->Animation,nullptr);generation->ShowInTaskbar=false;generation->StartPosition=FormStartPosition::Manual;generation->Location=Point(-30000,-30000);generation->Show();
            auto preview=safe_cast<GenerationCurvePreview^>(generation->GetType()->GetField("preview_",flags)->GetValue(generation));auto wait=System::Diagnostics::Stopwatch::StartNew();while(preview->Transition==nullptr&&wait->Elapsed.TotalSeconds<4){System::Windows::Forms::Application::DoEvents();System::Threading::Thread::Sleep(10);}if(preview->Transition==nullptr)throw gcnew InvalidOperationException("Generation curve preview did not complete asynchronously.");
            auto editor=safe_cast<OdysseyLipSync::Controls::SpeechCurveEditor^>(generation->GetType()->GetField("editor_",flags)->GetValue(generation));
            auto generationMode=safe_cast<ComboBox^>(editor->GetType()->GetField("mode_",flags)->GetValue(editor));generationMode->SelectedIndex=static_cast<int>(FacialInterpolation::Bezier);
            auto weight=safe_cast<array<NumericUpDown^>^>(editor->GetType()->GetField("handles_",flags)->GetValue(editor))[1];weight->Value=Decimal(.6);weight->Value=Decimal(.7);weight->Value=Decimal(.8);auto priorPreview=preview->Transition;wait->Restart();while(preview->Transition==priorPreview&&wait->Elapsed.TotalSeconds<4){System::Windows::Forms::Application::DoEvents();System::Threading::Thread::Sleep(10);}
            if(preview->Transition==priorPreview)throw gcnew InvalidOperationException("Live custom handle preview did not update.");auto expected=gcnew FacialCurve();auto left=gcnew FacialKey();auto right=gcnew FacialKey();right->Time=1;right->Value=1;expected->Keys->Add(left);expected->Keys->Add(right);FacialAnimationGenerator::ConfigureCurve(expected,FacialInterpolation::Bezier,generation->Settings);if(Math::Abs(preview->Transition[150]-expected->Evaluate(150/599.0))>1e-8)throw gcnew InvalidOperationException("A stale worker result replaced the latest custom handle settings.");
            capture=gcnew Bitmap(generation->Width,generation->Height);generation->DrawToBitmap(capture,Rectangle(0,0,capture->Width,capture->Height));capture->Save(Path::Combine(evidenceDirectory,"animation-generation.png"));delete capture;generation->Close();delete generation;
            File::WriteAllText(Path::Combine(evidenceDirectory,"curve-editing.txt"),"PASS: middle-mouse pan, capture loss, coordinate round trip, drag/release, undo/redo, box selection, group dragging, batch interpolation, lock protection, M markers shared by waveform and curves.");
        }
        finally {delete editHost;delete editSession;}
        auto manualEditor = gcnew PhonemeEditorForm(session_); delete manualEditor;
        auto scriptEditor = gcnew ScreenplayForm(session_); delete scriptEditor;
        auto diagnostics = gcnew DiagnosticsForm(session_); delete diagnostics;
        auto upper=gcnew UpperFaceEditorForm(session_);
        try
        {
            auto pose=Odyssey::Classes::Systems::Dialogue::Expressions::UpperFaceAuthoring::Neutral();
            pose["eyeBlinkL"]=1;
            auto projected=OdysseyLipSync::Rendering::MetaHumanSchematicPose::Sample(Odyssey::Classes::Systems::Dialogue::Characters::MetaHumanFaceMap::Evaluate(nullptr,0,pose));
            if(projected->Count!=22 || projected["FACIAL_L_Eye"].X<=0 || projected["FACIAL_R_Eye"].X>=0 ||
                projected["FACIAL_L_EyelidUpperA"].Y!=projected["FACIAL_L_EyelidLowerA"].Y || projected["FACIAL_R_EyelidUpperA"].Y>=projected["FACIAL_R_EyelidLowerA"].Y)
                throw gcnew InvalidOperationException("MetaHuman landmark orientation/blink projection failed.");
            session_->Save(Path::Combine(evidenceDirectory,"upper-face-test.json"));
            upper->ShowInTaskbar=false; upper->StartPosition=FormStartPosition::Manual; upper->Location=Point(-30000,-30000); upper->Show(this);
            upper->ExecuteCommand("preset Sad");
            if(session_->UpperFacePreview==nullptr || session_->UpperFacePreview["browRaiseInL"]<=0) throw gcnew InvalidOperationException("Upper-face audition failed.");
            upper->ExecuteCommand("range 0 0.8"); upper->ExecuteCommand("apply"); upper->ExecuteCommand("save");
            if(session_->UpperFacePreview!=nullptr || session_->Animation->Evaluate("browRaiseInL",.4)<=0) throw gcnew InvalidOperationException("Upper-face authoring failed.");
            upper->ExecuteCommand("capture");
            for each(Drawing::Size testSize in gcnew array<Drawing::Size>{Drawing::Size(1000,700),Drawing::Size(1920,1080),Drawing::Size(1280,800)}) { upper->Size=testSize; upper->PerformLayout(); }
            auto exported=PerformanceResourceSerializer::ReadAnimation(File::ReadAllText(Path::Combine(evidenceDirectory,"metahuman-upper-face.json")));
            if(exported->Curves->Count!=26 || exported->Evaluate("CTRL_expressions_browRaiseInL",.4)<=0) throw gcnew InvalidOperationException("MetaHuman export failed.");
        }
        finally { delete upper; }
        // Exercise the real asynchronous frame writer without requiring Unreal for desktop tests.
        auto bridge=gcnew Unreal::FacePreviewBridge();
        try
        {
            session_->Seek(.3);
            File::WriteAllText(bridge->FramePath+".status.json","{\"Status\":\"Regression acknowledgement\"}");
            System::Threading::SynchronizationContext::SetSynchronizationContext(gcnew WindowsFormsSynchronizationContext());
            bridge->Send(session_); timeout->Restart();
            while(bridge->Status!="Regression acknowledgement" && timeout->Elapsed.TotalSeconds<5)
            { System::Windows::Forms::Application::DoEvents(); System::Threading::Thread::Sleep(5); }
            auto serializer=gcnew System::Web::Script::Serialization::JavaScriptSerializer();
            auto frame=serializer->Deserialize<System::Collections::Generic::Dictionary<String^,Object^>^>(File::ReadAllText(bridge->FramePath));
            auto curves=safe_cast<System::Collections::Generic::Dictionary<String^,Object^>^>(frame["Curves"]);
            if(bridge->Status!="Regression acknowledgement" || safe_cast<String^>(frame["Format"])!="odyssey.face-frame" || Convert::ToDouble(frame["Seconds"])!=.3 || curves->Count!=60)
                throw gcnew InvalidOperationException("Asynchronous MetaHuman curve transport failed.");
            File::Copy(bridge->FramePath,Path::Combine(evidenceDirectory,"metahuman-frame.json"),true);
            if(bridge->ReadyForPlayback)throw gcnew InvalidOperationException("Unconfirmed native readiness accepted.");
            bridge->RequestOpen();
            auto request=serializer->Deserialize<System::Collections::Generic::Dictionary<String^,Object^>^>(File::ReadAllText(bridge->FramePath+".open.json"));
            if(Convert::ToInt32(request["Version"])!=1 || safe_cast<String^>(request["Action"])!="Open")throw gcnew InvalidOperationException("Native tab reopen request failed.");
            // A fresh heartbeat from the previous stream must not start the new audio.
            File::WriteAllText(bridge->FramePath+".status.json","{\"Status\":\"Previous stream\",\"ReadyForPlayback\":true,\"Sequence\":1}");
            timeout->Restart();
            while(bridge->Status!="Previous stream" && timeout->Elapsed.TotalSeconds<5)
            {bridge->Send(session_);System::Windows::Forms::Application::DoEvents();System::Threading::Thread::Sleep(10);}
            if(bridge->ReadyForPlayback)throw gcnew InvalidOperationException("Previous stream acknowledgement started new audio.");
            auto current=serializer->Deserialize<System::Collections::Generic::Dictionary<String^,Object^>^>(File::ReadAllText(bridge->FramePath));
            File::WriteAllText(bridge->FramePath+".status.json","{\"Status\":\"Head ready\",\"ReadyForPlayback\":true,\"Sequence\":"+Convert::ToInt64(current["Sequence"]).ToString(System::Globalization::CultureInfo::InvariantCulture)+"}");
            timeout->Restart();
            while(!bridge->ReadyForPlayback && timeout->Elapsed.TotalSeconds<5)
            {bridge->Send(session_);System::Windows::Forms::Application::DoEvents();System::Threading::Thread::Sleep(10);}
            if(!bridge->ReadyForPlayback)throw gcnew InvalidOperationException("Explicit native readiness was not observed.");
            File::SetLastWriteTimeUtc(bridge->FramePath+".status.json",DateTime::UtcNow.AddSeconds(-10));
            timeout->Restart();
            while(bridge->ReadyForPlayback && timeout->Elapsed.TotalSeconds<5)
            {bridge->Send(session_);System::Windows::Forms::Application::DoEvents();System::Threading::Thread::Sleep(10);}
            if(bridge->ReadyForPlayback)throw gcnew InvalidOperationException("Stale native readiness was accepted.");
            String^ nextEndpoint=Path::Combine(evidenceDirectory,"reconnected-"+Guid::NewGuid().ToString("N"),"frame.json");
            bridge->Send(session_);bridge->Connect(nextEndpoint);bridge->RequestOpen();session_->Seek(.6);
            timeout->Restart();
            while(!File::Exists(nextEndpoint)&&timeout->Elapsed.TotalSeconds<5)
            {bridge->Send(session_);System::Windows::Forms::Application::DoEvents();System::Threading::Thread::Sleep(10);}
            if(!File::Exists(nextEndpoint))throw gcnew InvalidOperationException("Reconnected endpoint received no frames.");
            auto reconnected=serializer->Deserialize<System::Collections::Generic::Dictionary<String^,Object^>^>(File::ReadAllText(nextEndpoint));
            if(Convert::ToDouble(reconnected["Seconds"])!=.6||bridge->ReadyForPlayback||!File::Exists(nextEndpoint+".open.json"))throw gcnew InvalidOperationException("Reconnection reused an old frame/readiness state.");
            File::WriteAllText(Path::Combine(evidenceDirectory,"preview-launch-protocol.txt"),"PASS: reopen request, new-stream sequence acknowledgement, stale readiness rejection, and endpoint switching during an in-flight write.");
        }
        finally { delete bridge; }
        // Settings round-trip and validation use isolated paths; no live editor is started by layout tests.
        auto realSettings=unrealPreview_->Settings;
        auto previewSettings=gcnew Unreal::PreviewSettings(Path::Combine(evidenceDirectory,"preview-settings.json"));
        previewSettings->Editor=Path::Combine(evidenceDirectory,"UnrealEditor.exe");File::WriteAllText(previewSettings->Editor,"");
        previewSettings->Project=Path::Combine(evidenceDirectory,"Preview.uproject");File::WriteAllText(previewSettings->Project,"{}");
        previewSettings->Mesh="/MetaHumanCharacter/Face/SKM_Face.SKM_Face";previewSettings->Save();
        auto loadedSettings=gcnew Unreal::PreviewSettings(Path::Combine(evidenceDirectory,"preview-settings.json"));
        if(loadedSettings->Editor!=previewSettings->Editor||loadedSettings->Project!=previewSettings->Project||loadedSettings->Mesh!=previewSettings->Mesh)throw gcnew InvalidOperationException("Unreal settings did not round-trip.");
        auto settingsForm=gcnew ApplicationSettingsForm(session_,loadedSettings);settingsForm->ShowInTaskbar=false;settingsForm->StartPosition=FormStartPosition::Manual;settingsForm->Location=Point(-30000,-30000);settingsForm->Show(this);
        System::Windows::Forms::Application::DoEvents();
        settingsForm->ShowGroup("Unreal Engine");
        auto settingsImage=gcnew Bitmap(settingsForm->Width,settingsForm->Height);try{settingsForm->DrawToBitmap(settingsImage,Rectangle(0,0,settingsImage->Width,settingsImage->Height));settingsImage->Save(Path::Combine(evidenceDirectory,"application-unreal-settings.png"));}finally{delete settingsImage;}
        String^ unchangedSession=session_->Snapshot();
        for each(String^ theme in gcnew array<String^>{"Light","Dark","Slate"})
        {
            OdysseyThemeManager::SetPreset(theme);OdysseyThemeManager::Apply(settingsForm);
            for each(String^ group in gcnew array<String^>{"Appearance","Unreal Engine","Rig and bindings"})
            {
                settingsForm->ShowGroup(group);settingsForm->PerformLayout();
                auto capture=gcnew Bitmap(settingsForm->Width,settingsForm->Height);try{settingsForm->DrawToBitmap(capture,Rectangle(0,0,capture->Width,capture->Height));capture->Save(Path::Combine(evidenceDirectory,"settings-"+theme+"-"+group+".png"));}finally{delete capture;}
            }
        }
        OdysseyThemeManager::SetPreset("Light");
        settingsForm->Close();delete settingsForm;
        if(session_->Snapshot()!=unchangedSession)throw gcnew InvalidOperationException("Settings navigation or cancellation modified the project.");
        unrealPreview_->Settings=loadedSettings;loadedSettings->Project=Path::Combine(evidenceDirectory,"missing.uproject");int ownedBefore=OwnedForms->Length;
        bool invalidPreviewRejected=false;try{Execute("metaHumanPreview");}catch(FileNotFoundException^){invalidPreviewRejected=true;}
        unrealPreview_->Settings=realSettings;
        if(!invalidPreviewRejected||unrealPreview_->Busy||OwnedForms->Length!=ownedBefore)throw gcnew InvalidOperationException("Preview configuration validation opened a microform or started a worker.");
        int dnaButtons=0;for each(ToolStripItem^ item in toolbar_->Items){if(Object::Equals(item->Tag,"metaHumanPreview"))++dnaButtons;if(Object::Equals(item->Tag,"launchUnrealPreview"))throw gcnew InvalidOperationException("Redundant launch button remains.");}
        if(dnaButtons!=1)throw gcnew InvalidOperationException("Expected one direct OdysseyDNA toolbar command.");
        File::WriteAllText(Path::Combine(evidenceDirectory,"preview-settings.txt"),"PASS: settings persistence, application settings tab, validation before launch, single OdysseyDNA button and no preview microform.");
        // Exercise the actual toolbar/menu handlers, shared state and modeless lifetime.
        session_->SetAudio(clip); session_->Seek(.3);
        String^ editorSnapshot=session_->Snapshot();
        commands_->Invoke("recordingPerformance"); commands_->Invoke("upperFace");
        if(recordingWindow_==nullptr || upperFaceWindow_==nullptr || !recordingWindow_->Visible || !upperFaceWindow_->Visible)
            throw gcnew InvalidOperationException("Editor toolbar entry points failed.");
        auto firstRecording=recordingWindow_; auto firstUpper=upperFaceWindow_;
        recordingWindow_->WindowState=FormWindowState::Minimized;
        for each(ToolStripMenuItem^ category in menu_->Items) if(category->Text=="&Window")
            for each(ToolStripItem^ item in category->DropDownItems)
                if(safe_cast<String^>(item->Tag)=="recordingPerformance" || safe_cast<String^>(item->Tag)=="upperFace") item->PerformClick();
        if(recordingWindow_!=firstRecording || upperFaceWindow_!=firstUpper || recordingWindow_->WindowState!=FormWindowState::Normal)
            throw gcnew InvalidOperationException("Editor reuse/restore failed.");
        upperFaceWindow_->ExecuteCommand("preset Sad");
        if(session_->UpperFacePreview==nullptr) throw gcnew InvalidOperationException("Main/editor session is not shared.");
        recordingWindow_->GetType()->GetMethod("EditUpperFace",flags)->Invoke(recordingWindow_,gcnew array<Object^>{nullptr,EventArgs::Empty});
        if(upperFaceWindow_!=firstUpper) throw gcnew InvalidOperationException("Recording window duplicated the expression editor.");
        recordingWindow_->Close(); upperFaceWindow_->Close();
        if(session_->Snapshot()!=editorSnapshot || session_->Audio!=clip || session_->Position!=.3 || session_->UpperFacePreview!=nullptr)
            throw gcnew InvalidOperationException("Closing editor windows changed the shared project or transport.");
        Execute("recordingPerformance"); Execute("upperFace");
        if(recordingWindow_==firstRecording || upperFaceWindow_==firstUpper) throw gcnew InvalidOperationException("Editor reopening failed.");
        Execute("closeWindows");
        if(!recordingWindow_->IsDisposed || !upperFaceWindow_->IsDisposed) throw gcnew InvalidOperationException("Close editor windows failed.");
        session_->NewProject(); Execute("recordingPerformance"); Execute("upperFace");
        System::Windows::Forms::Application::DoEvents(); Execute("closeWindows");
        session_->Open(Path::Combine(evidenceDirectory,"upper-face-test.json")); session_->SelectLine(0);
        // Reopen saved candidates through the same asynchronous audio path used by the editor buttons.
        auto words=gcnew Odyssey::Classes::Systems::Dialogue::Alignment::WordRecognitionResult();
        words->Provider="UI regression fixture"; words->Language="en"; words->Duration=1;
        auto word=gcnew Odyssey::Classes::Systems::Dialogue::Alignment::RecognizedWord(); word->Text="Hello"; word->Start=.1; word->End=.3; word->Confidence=.9; words->Words->Add(word);
        word=gcnew Odyssey::Classes::Systems::Dialogue::Alignment::RecognizedWord(); word->Text="there"; word->Start=.4; word->End=.6; word->Confidence=.9; words->Words->Add(word);
        auto matches=Odyssey::Classes::Systems::Dialogue::Alignment::DialogueAudioMatcher::Match(session_->Project->Lines,words,System::Threading::CancellationToken::None);
        auto bytes=clip->ToWave(); auto hash=System::Security::Cryptography::SHA256::Create();
        try { matches->RecordingSha256=BitConverter::ToString(hash->ComputeHash(bytes))->Replace("-",""); } finally { delete hash; }
        matches->RecordingName="editor-recording.wav";
        File::WriteAllBytes(Path::Combine(evidenceDirectory,matches->RecordingName),bytes);
        session_->SelectedLine->AudioPath=matches->RecordingName; session_->Save(session_->FilePath);
        String^ beforeFocus=session_->Snapshot();
        screenplay_->Text=session_->Project->Screenplay->Replace("\r\n","\n")->Replace("\n","\r\n");
        ScreenplayLeave(this,EventArgs::Empty);
        if(session_->Snapshot()!=beforeFocus || session_->IsDirty) throw gcnew InvalidOperationException("RichEdit newline conversion changed the project.");
        String^ reportPath=Path::Combine(evidenceDirectory,"matches.json"); String^ validReport=matches->ToJson(); File::WriteAllText(reportPath,validReport);
        System::Threading::SynchronizationContext::SetSynchronizationContext(gcnew WindowsFormsSynchronizationContext());
        File::WriteAllText(Path::Combine(evidenceDirectory,"layout-progress.log"),"Starting asynchronous editor audio reload\r\n");session_->SetAudio(nullptr); Execute("recordingPerformance"); timeout->Restart();
        ScreenplayLeave(this,EventArgs::Empty); // Focus can leave the screenplay while audio loads.
        while((worker_->IsBusy || pendingEditor_!=nullptr) && timeout->Elapsed.TotalSeconds<10) { System::Windows::Forms::Application::DoEvents(); System::Threading::Thread::Sleep(5); }
        System::Windows::Forms::Application::DoEvents();
        File::AppendAllText(Path::Combine(evidenceDirectory,"layout-progress.log"),"Audio reload completed\r\n");
        if(lastMatch_==nullptr || lastMatch_->Matches->Count!=1 || recordingWindow_->IsDisposed || !recordingWindow_->Visible)
            throw gcnew InvalidOperationException(String::Format("Saved report/editor automatic audio loading failed. busy={0}, audio={1}, report={2}, disposed={3}, visible={4}, pending={5}, job={6}, path={7}. {8}",worker_->IsBusy,session_->Audio!=nullptr,lastMatch_==nullptr ? -1 : lastMatch_->Matches->Count,recordingWindow_->IsDisposed,recordingWindow_->Visible,pendingEditor_,job_,session_->FilePath,output_->Text));
        auto matchGrid=safe_cast<DataGridView^>(recordingWindow_->GetType()->GetField("grid_",flags)->GetValue(recordingWindow_));
        if(matchGrid->Rows->Count!=1) throw gcnew InvalidOperationException("Restored candidates are not visible.");
        for each(String^ invalid in gcnew array<String^>{validReport->Replace(matches->RecordingSha256,gcnew String('0',64)),"{}"})
        {
            System::Threading::SynchronizationContext::SetSynchronizationContext(gcnew WindowsFormsSynchronizationContext());
            File::AppendAllText(Path::Combine(evidenceDirectory,"layout-progress.log"),"Testing invalid report\r\n");File::WriteAllText(reportPath,invalid); auto priorAudio=session_->Audio; Execute("loadRecording"); timeout->Restart();
            while((worker_->IsBusy || session_->Audio==priorAudio) && timeout->Elapsed.TotalSeconds<10) { System::Windows::Forms::Application::DoEvents(); System::Threading::Thread::Sleep(5); }
            System::Windows::Forms::Application::DoEvents();
            File::AppendAllText(Path::Combine(evidenceDirectory,"layout-progress.log"),"Invalid report reload completed\r\n");if(worker_->IsBusy || session_->Audio==priorAudio || lastMatch_!=nullptr || matchGrid->Rows->Count!=0)
                throw gcnew InvalidOperationException("Malformed/mismatched report was not isolated from successful audio loading.");
        }
        File::WriteAllText(reportPath,validReport); Execute("closeWindows");
        File::WriteAllText(Path::Combine(evidenceDirectory,"editor-access-tests.txt"),"PASS: toolbar and Window menu dispatch; reuse; restore; shared audition; nested editor access; close/reopen; empty project; unchanged animation/audio/playhead.");
        File::AppendAllText(Path::Combine(evidenceDirectory,"editor-access-tests.txt"),"\r\nPASS: asynchronous associated audio load; verified saved candidates visible; wrong audio hash and malformed report discarded without losing audio.");
        bitmap = gcnew Bitmap(Width, Height);
        try { DrawToBitmap(bitmap, Rectangle(0,0,Width,Height)); bitmap->Save(Path::Combine(evidenceDirectory, "OdysseyLipSync-workspace.png")); }
        finally { delete bitmap; }
    }
    void MainForm::VerifyProjectOpening(String^ evidenceDirectory)
    {
        Directory::CreateDirectory(evidenceDirectory);
        String^ directory=Path::Combine(evidenceDirectory,"open-project-"+Guid::NewGuid().ToString("N"));
        auto model=Application::ProductionWorkflow::Create(directory);
        model->Manifest->ScriptName="Opening regression"; model->Save();
        String^ manifest=model->ProjectFilePath, ^renamed=Path::Combine(directory,"renamed.json");
        File::Copy(manifest,renamed); File::Copy(manifest,Path::Combine(directory,"earlier.olwf"));
        auto dialogue=gcnew DialogueProject(); dialogue->Name="Dialogue opening regression";
        String^ standalone=Path::Combine(directory,"standalone");Directory::CreateDirectory(standalone);
        String^ dialoguePath=Path::Combine(standalone,"dialogue.json"), ^legacyPath=Path::Combine(standalone,"legacy.odlg");
        DialogueProjectSerializer::Save(dialogue,dialoguePath); File::Copy(dialoguePath,legacyPath);
        auto window=gcnew MainForm();
        try
        {
            window->verificationMode_=true; window->ShowInTaskbar=false; window->StartPosition=FormStartPosition::Manual; window->Location=Point(-30000,-30000); window->Show();
            for each(String^ project in gcnew array<String^>{manifest,renamed,Path::Combine(directory,"earlier.olwf")})
            {
                window->OpenProject(project);window->WaitForProjectLoad();
                if(!window->production_->Visible || window->outer_->Visible) throw gcnew InvalidOperationException("Production project did not open in the guided workspace.");
                if(window->Text!=Path::GetFileName(directory)+" — OdysseyLipSync") throw gcnew InvalidOperationException("Guided title does not match the project root.");
            }
            for each(String^ project in gcnew array<String^>{dialoguePath,legacyPath})
            {
                // Exercise the guided Open callback as well as the shared menu loader.
                window->production_->ProjectOpenRequested(project);window->WaitForProjectLoad();
                if(!window->production_->Visible || window->outer_->Visible || window->session_->FilePath!=project || window->session_->Project->Id!=dialogue->Id) throw gcnew InvalidOperationException("Dialogue project did not default to the guided workspace.");
                window->Execute("advanced");if(!window->production_->Visible||window->outer_->Visible)throw gcnew InvalidOperationException("Retired Advanced Editor command exposed another workspace.");
            }
            String^ root=Path::Combine(evidenceDirectory,"root-project-"+Guid::NewGuid().ToString("N")); Directory::CreateDirectory(root);
            auto rootProject=gcnew DialogueProject(); rootProject->Screenplay="ALEX: Hello."; rootProject->Lines=ScreenplayParser::Parse(rootProject->Screenplay,nullptr);
            String^ rootFile=Path::Combine(root,"Named project.json"); DialogueProjectSerializer::Save(rootProject,rootFile);
            window->OpenProject(rootFile);window->WaitForProjectLoad();
            if(window->Text!=Path::GetFileName(root)+" — OdysseyLipSync") throw gcnew InvalidOperationException("Saved project filename was not shown in title.");
            window->ShowProduction();
            if(!File::Exists(window->production_->WorkspacePath) || !File::Exists(Path::Combine(root,"Script","screenplay.json")) || Directory::GetDirectories(root,"Speech-*")->Length!=0 || window->production_->WorkspaceName!=Path::GetFileName(root))
                throw gcnew InvalidOperationException("Guided workflow did not use the current project's root and screenplay.");
            window->OpenProject(rootFile);window->WaitForProjectLoad();
            if(!window->productionActive_ || !window->CanCommand("workflow:audio"))
                throw gcnew InvalidOperationException("Reopening the root document lost its guided workspace or commands.");
            window->recentProjects_=gcnew Application::RecentProjects(Path::Combine(directory,"test-recent-projects.json"));
            window->recentProjects_->Clear();window->recentProjects_->Remember(legacyPath);window->RefreshRecentProjects(nullptr,EventArgs::Empty);
            safe_cast<ToolStripMenuItem^>(window->recentMenu_->DropDownItems[0])->PerformClick();window->WaitForProjectLoad();
            if(window->session_->FilePath!=legacyPath)throw gcnew InvalidOperationException("Previous Projects did not use the shared project loader.");
            auto audioProject=gcnew DialogueProject();audioProject->Screenplay="ALEX: Audio test.";audioProject->Lines=ScreenplayParser::Parse(audioProject->Screenplay,nullptr);audioProject->Lines[0]->AudioPath="auto-load.wav";
            File::WriteAllBytes(Path::Combine(standalone,"auto-load.wav"),(gcnew PcmAudio(8000,1,gcnew array<float>(8000)))->ToWave());
            String^ audioProjectFile=Path::Combine(standalone,"audio-project.json");DialogueProjectSerializer::Save(audioProject,audioProjectFile);window->OpenProject(audioProjectFile);window->WaitForProjectLoad();
            auto loadClock=System::Diagnostics::Stopwatch::StartNew();while(window->worker_->IsBusy&&loadClock->Elapsed.TotalSeconds<10){System::Windows::Forms::Application::DoEvents();System::Threading::Thread::Sleep(5);}
            if(window->worker_->IsBusy||window->session_->Audio==nullptr||!window->CanCommand("play"))throw gcnew InvalidOperationException("Standalone project did not automatically load its saved recording.");
            auto space=gcnew KeyEventArgs(Keys::Space);window->OnKeyDown(space);
            if(!window->session_->IsPlaying||!space->SuppressKeyPress)throw gcnew InvalidOperationException("Space did not start playback.");
            window->OnKeyDown(gcnew KeyEventArgs(Keys::Space));
            if(!window->session_->IsPlaying)throw gcnew InvalidOperationException("Held Space toggled playback repeatedly.");
            window->OnKeyUp(gcnew KeyEventArgs(Keys::Space));window->OnKeyDown(gcnew KeyEventArgs(Keys::Space));window->OnKeyUp(gcnew KeyEventArgs(Keys::Space));
            if(window->session_->IsPlaying)throw gcnew InvalidOperationException("Second Space press did not pause playback.");
            auto input=gcnew OdysseyLipSync::UI::OdysseyTextBox();window->Controls->Add(input);input->BringToFront();input->Focus();space=gcnew KeyEventArgs(Keys::Space);window->OnKeyDown(space);
            if(space->SuppressKeyPress||window->session_->IsPlaying)throw gcnew InvalidOperationException("Space shortcut intercepted text entry.");delete input;
            window->production_->ShowAnimation();
            auto detached=safe_cast<Form^>(window->production_->GetType()->GetField("animationWindow_",System::Reflection::BindingFlags::Instance|System::Reflection::BindingFlags::NonPublic)->GetValue(window->production_));
            auto keyFlags=System::Reflection::BindingFlags::Instance|System::Reflection::BindingFlags::NonPublic;
            auto detachedDown=detached->GetType()->GetMethod("OnKeyDown",keyFlags),detachedUp=detached->GetType()->GetMethod("OnKeyUp",keyFlags);
            space=gcnew KeyEventArgs(Keys::Space);detachedDown->Invoke(detached,gcnew array<Object^>{space});
            if(!window->session_->IsPlaying||!space->SuppressKeyPress)throw gcnew InvalidOperationException("Detached animation Space did not start shared playback.");
            detachedDown->Invoke(detached,gcnew array<Object^>{gcnew KeyEventArgs(Keys::Space)});
            if(!window->session_->IsPlaying)throw gcnew InvalidOperationException("Detached held Space toggled repeatedly.");
            detachedUp->Invoke(detached,gcnew array<Object^>{gcnew KeyEventArgs(Keys::Space)});
            detachedDown->Invoke(detached,gcnew array<Object^>{gcnew KeyEventArgs(Keys::Space)});detachedUp->Invoke(detached,gcnew array<Object^>{gcnew KeyEventArgs(Keys::Space)});
            if(window->session_->IsPlaying)throw gcnew InvalidOperationException("Detached animation Space did not pause shared playback.");
            input=gcnew OdysseyTextBox();detached->Controls->Add(input);input->BringToFront();input->Focus();space=gcnew KeyEventArgs(Keys::Space);
            detachedDown->Invoke(detached,gcnew array<Object^>{space});
            if(space->SuppressKeyPress||window->session_->IsPlaying)throw gcnew InvalidOperationException("Detached shortcut intercepted text entry.");delete input;detached->Hide();
            // Return to the original document for the invalid-open preservation checks below.
            window->OpenProject(legacyPath);window->WaitForProjectLoad();
            String^ malformed=Path::Combine(standalone,"not-a-project.json");
            for each(String^ json in gcnew array<String^>{"{}","{\"Format\":\"animation\"}","{\"Format\":\"odlg\"}","{\"Format\":\"odyssey.production\"}"})
            {
                File::WriteAllText(malformed,json); bool rejected=false;
                try { window->OpenProject(malformed);window->WaitForProjectLoad(); } catch(FormatException^) { rejected=true; }
                if(!rejected || window->session_->FilePath!=legacyPath || !window->production_->Visible) throw gcnew InvalidOperationException("Invalid project replaced the current editor.");
            }
            auto driver=gcnew NewProjectVerification();driver->Location=directory;
            auto timer=gcnew System::Windows::Forms::Timer();timer->Interval=50;timer->Tick+=gcnew EventHandler(driver,&NewProjectVerification::Complete);
            try {window->Execute("advanced");timer->Start();window->Execute("new");}finally{delete timer;}
            if(window->production_->WorkspaceName!="New project" || window->session_->FilePath->Length!=0 || !window->production_->Visible || !File::Exists(Path::Combine(directory,"New project","New project.odyl"))) throw gcnew InvalidOperationException("New project did not install its named project and clear previous bindings.");
            File::WriteAllText(Path::Combine(evidenceDirectory,"project-opening.txt"),"PASS: all project formats default to guided mode; retired Advanced Editor commands retain the guided workspace; root documents reopen their companion workspace; associated audio loads automatically; Previous Projects uses the shared loader; invalid opens preserve the document; New clears stale bindings.");
        }
        finally { delete window; }
    }
}}
