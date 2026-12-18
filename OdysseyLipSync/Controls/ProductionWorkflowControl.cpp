#include "ProductionWorkflowControl.h"
#include "FacialPreviewControl.h"
#include "AnimationGraphControl.h"
#include "../Interoperability/AudioImporter.h"
using namespace System::IO;
using namespace System::Drawing;
using namespace Odyssey::Classes::Systems::Dialogue::Alignment;
using namespace Odyssey::Classes::Systems::Dialogue::Serialization;
using namespace Odyssey::Classes::Systems::Dialogue::Providers;
namespace OdysseyLipSync { namespace Controls {
    namespace {
        DataGridView^ Grid(bool readOnly)
        {
            auto grid=gcnew DataGridView(); grid->Dock=DockStyle::Fill; grid->ReadOnly=readOnly; grid->AutoGenerateColumns=false;
            grid->AllowUserToAddRows=false; grid->AllowUserToDeleteRows=false; grid->RowHeadersVisible=false; grid->MultiSelect=false;
            grid->SelectionMode=DataGridViewSelectionMode::FullRowSelect; grid->BackgroundColor=Color::White; grid->BorderStyle=BorderStyle::FixedSingle; return grid;
        }
        void Column(DataGridView^ grid,String^ title,String^ field,int width,bool fill)
        {
            auto column=gcnew DataGridViewTextBoxColumn(); column->HeaderText=title; column->DataPropertyName=field; column->Name=field;
            column->Width=width; if(field=="Start" || field=="End") column->DefaultCellStyle->Format="F2"; if(fill) column->AutoSizeMode=DataGridViewAutoSizeColumnMode::Fill; grid->Columns->Add(column);
        }
    }
    ProductionWorkflowControl::ProductionWorkflowControl(Application::DocumentSession^ session)
    {
        session_=session; activeMatch_=-2; Dock=DockStyle::Fill; BackColor=SystemColors::Control; Padding=System::Windows::Forms::Padding(6);
        auto layout=gcnew TableLayoutPanel(); layout->Dock=DockStyle::Fill; layout->ColumnCount=1; layout->RowCount=6;
        array<int>^ heights=gcnew array<int>{36,36,0,100,36,44};
        for(int i=0;i<heights->Length;++i) layout->RowStyles->Add(gcnew RowStyle(i==2?SizeType::Percent:SizeType::Absolute,static_cast<float>(i==2?100:heights[i])));
        navigation_=gcnew FlowLayoutPanel(); navigation_->Dock=DockStyle::Fill;
        Action(navigation_,"New workspace","new"); Action(navigation_,"Open…","open"); Action(navigation_,"Full editor","advanced"); Action(navigation_,"Speech timing...","timing");
        heading_=gcnew Label(); heading_->AutoSize=true; heading_->Padding=System::Windows::Forms::Padding(12,7,0,0); heading_->Text="Speech animation workspace"; navigation_->Controls->Add(heading_); layout->Controls->Add(navigation_,0,0);
        actions_=gcnew FlowLayoutPanel(); actions_->Dock=DockStyle::Fill;
        Action(actions_,"Add script…","script"); Action(actions_,"Add audio…","audio"); Action(actions_,"Match script","match"); Action(actions_,"Create animation","generate"); Action(actions_,"Preview MetaHuman","preview"); Action(actions_,"Import LIP…","lip"); Action(actions_,"Export to Unreal","export"); layout->Controls->Add(actions_,0,1);
        auto split=gcnew SplitContainer(); split->Dock=DockStyle::Fill; split->Size=Drawing::Size(1180,300); split->SplitterDistance=240; split->Panel1MinSize=200; split->Panel2MinSize=650;
        queue_=Grid(true); Column(queue_,"Recording","Name",125,true); Column(queue_,"Status","Stage",110,false); queue_->SelectionChanged+=gcnew EventHandler(this,&ProductionWorkflowControl::SelectClip); split->Panel1->Controls->Add(queue_);
        auto characterPanel=gcnew Panel(); characterPanel->Dock=DockStyle::Top; characterPanel->Height=54;
        auto characterLabel=gcnew Label(); characterLabel->Text="Character to animate (required)"; characterLabel->Dock=DockStyle::Top; characterLabel->Height=20;
        character_=gcnew ComboBox(); character_->Dock=DockStyle::Top; character_->DropDownStyle=ComboBoxStyle::DropDownList; character_->DropDownWidth=300;
        character_->SelectedIndexChanged+=gcnew EventHandler(this,&ProductionWorkflowControl::CharacterChanged);
        characterPanel->Controls->Add(character_); characterPanel->Controls->Add(characterLabel); split->Panel1->Controls->Add(characterPanel);
        auto workspace=gcnew SplitContainer(); workspace->Dock=DockStyle::Fill; workspace->Size=Drawing::Size(930,300); workspace->SplitterDistance=680; workspace->FixedPanel=FixedPanel::Panel2; workspace->Panel1MinSize=420; workspace->Panel2MinSize=200; split->Panel2->Controls->Add(workspace);
        auto preview=gcnew FacialPreviewControl(session_); preview->Dock=DockStyle::Fill; workspace->Panel2->Controls->Add(preview);
        auto tabs=gcnew TabControl(); tabs_=tabs; tabs->Dock=DockStyle::Fill;
        auto scriptPage=gcnew TabPage("Screenplay"); script_=gcnew ScreenplayReadingControl(); script_->Dock=DockStyle::Fill; script_->Text="Add a Word document, text or Fountain screenplay. For legacy recordings you can add audio and an existing LIP without a screenplay."; scriptPage->Controls->Add(script_); tabs->TabPages->Add(scriptPage);
        auto matchPage=gcnew TabPage("Matched lines"); matches_=Grid(true); matches_->DefaultCellStyle->WrapMode=DataGridViewTriState::True; matches_->AutoSizeRowsMode=DataGridViewAutoSizeRowsMode::DisplayedCells; Column(matches_,"Character","Character",90,false); Column(matches_,"Dialogue","Text",160,true); Column(matches_,"Start","Start",55,false); Column(matches_,"Review","NeedsReview",50,false); matches_->CellDoubleClick+=gcnew DataGridViewCellEventHandler(this,&ProductionWorkflowControl::SeekMatch); matchPage->Controls->Add(matches_); tabs->TabPages->Add(matchPage);
        auto transcriptPage=gcnew TabPage("Words / timing"); transcript_=Grid(false); Column(transcript_,"Spoken word","Text",160,true); Column(transcript_,"Start (s)","Start",65,false); Column(transcript_,"End (s)","End",65,false);
        transcript_->Columns["Start"]->ReadOnly=true; transcript_->Columns["End"]->ReadOnly=true; transcript_->CellValueChanged+=gcnew DataGridViewCellEventHandler(this,&ProductionWorkflowControl::EditTranscript);
        saveTranscript_=gcnew Button(); saveTranscript_->Dock=DockStyle::Bottom; saveTranscript_->Height=30; saveTranscript_->Text="Save transcript corrections"; saveTranscript_->Tag="transcript"; saveTranscript_->Click+=gcnew EventHandler(this,&ProductionWorkflowControl::Command);
        transcriptPage->Controls->Add(transcript_); transcriptPage->Controls->Add(saveTranscript_); tabs->TabPages->Add(transcriptPage);
        auto curvesPage=gcnew TabPage("Animation"); auto graph=gcnew AnimationGraphControl(session_); graph->Dock=DockStyle::Fill; curvesPage->Controls->Add(graph); tabs->TabPages->Add(curvesPage);
        auto outputPage=gcnew TabPage("Output"); output_=gcnew TextBox(); output_->Dock=DockStyle::Fill; output_->Multiline=true; output_->ReadOnly=true; output_->ScrollBars=ScrollBars::Both; outputPage->Controls->Add(output_); tabs->TabPages->Add(outputPage);
        workspace->Panel1->Controls->Add(tabs); layout->Controls->Add(split,0,2);
        waveform_=gcnew TimelineControl(session_,"Audio — click to scrub",true); waveform_->Dock=DockStyle::Fill; layout->Controls->Add(waveform_,0,3);
        auto transport=gcnew FlowLayoutPanel(); transport->Dock=DockStyle::Fill; Action(transport,"Load selected","listen"); Action(transport,"Play / pause","play"); Action(transport,"Stop","stop");
        time_=gcnew Label(); time_->AutoSize=true; time_->Padding=System::Windows::Forms::Padding(5,6,5,0); time_->Text="No recording loaded"; transport->Controls->Add(time_);
        followDialogue_=gcnew CheckBox(); followDialogue_->Text="Follow dialogue"; followDialogue_->AutoSize=true; followDialogue_->Checked=true; followDialogue_->Margin=System::Windows::Forms::Padding(6,6,6,0); followDialogue_->CheckedChanged+=gcnew EventHandler(this,&ProductionWorkflowControl::FollowChanged); transport->Controls->Add(followDialogue_);
        Action(transport,"Cancel","cancel"); progress_=gcnew ProgressBar(); progress_->Width=100; progress_->Style=ProgressBarStyle::Marquee; progress_->Visible=false; transport->Controls->Add(progress_); layout->Controls->Add(transport,0,4);
        auto status=gcnew TableLayoutPanel(); status->Dock=DockStyle::Fill; status->RowCount=2; status->ColumnCount=1;
        detail_=gcnew Label(); detail_->Dock=DockStyle::Fill; detail_->Text="Add script → add recordings → match → create animation → preview / export."; status->Controls->Add(detail_,0,0);
        state_=gcnew Label(); state_->Dock=DockStyle::Fill; state_->Text="Ready. Your full editor remains available from the toolbar."; status->Controls->Add(state_,0,1); layout->Controls->Add(status,0,5); Controls->Add(layout);
        worker_=gcnew BackgroundWorker(); worker_->WorkerReportsProgress=true; worker_->DoWork+=gcnew DoWorkEventHandler(this,&ProductionWorkflowControl::Work); worker_->ProgressChanged+=gcnew ProgressChangedEventHandler(this,&ProductionWorkflowControl::Progress); worker_->RunWorkerCompleted+=gcnew RunWorkerCompletedEventHandler(this,&ProductionWorkflowControl::Completed);
        session_->PositionChanged+=gcnew EventHandler(this,&ProductionWorkflowControl::PositionChanged); RefreshQueue();
    }
    ProductionWorkflowControl::~ProductionWorkflowControl() { session_->PositionChanged-=gcnew EventHandler(this,&ProductionWorkflowControl::PositionChanged); delete worker_; delete cancellation_; }
    bool ProductionWorkflowControl::IsBusy::get() { return worker_->IsBusy; }
    String^ ProductionWorkflowControl::WorkspaceName::get() { return production_==nullptr?"":Path::GetFileName(production_->DirectoryPath->TrimEnd(Path::DirectorySeparatorChar,Path::AltDirectorySeparatorChar)); }
    void ProductionWorkflowControl::NewWorkspace()
    { for each(Control^ control in navigation_->Controls) if(dynamic_cast<Button^>(control)!=nullptr && safe_cast<String^>(control->Tag)=="new") { Command(control,EventArgs::Empty); return; } }
    void ProductionWorkflowControl::ResetWorkspace()
    { production_=nullptr; selectedId_=nullptr; audioClipId_=nullptr; followedAudio_=nullptr; RefreshQueue(); }
    void ProductionWorkflowControl::Cancel() { if(cancellation_!=nullptr) cancellation_->Cancel(); }
    void ProductionWorkflowControl::SavePendingEdits() { transcript_->EndEdit(); SaveTranscript(); }
    void ProductionWorkflowControl::PreviewSelected()
    {
        for each(Control^ control in actions_->Controls) if(safe_cast<String^>(control->Tag)=="preview") { Command(control,EventArgs::Empty); return; }
    }
    void ProductionWorkflowControl::SetPreviewStatus(String^ message)
    {
        if(!worker_->IsBusy && state_->Text!=message)state_->Text=message;
    }
    Button^ ProductionWorkflowControl::Action(FlowLayoutPanel^ parent,String^ label,String^ command)
    { auto button=gcnew Button(); button->AutoSize=true; button->Height=28; button->Text=label; button->Tag=command; button->Click+=gcnew EventHandler(this,&ProductionWorkflowControl::Command); parent->Controls->Add(button); return button; }
    void ProductionWorkflowControl::OpenProduction(String^ path)
    { if(IsBusy) throw gcnew InvalidOperationException("Wait for processing to finish."); production_=Application::ProductionWorkflow::Open(path); selectedId_=nullptr; RefreshQueue(); tabs_->SelectedIndex=0; state_->Text="Opened "+production_->Manifest->ScriptName; }
    void ProductionWorkflowControl::FollowSession()
    {
        if(String::IsNullOrEmpty(session_->FilePath)) return;
        String^ directory=Path::GetDirectoryName(session_->FilePath);
        for(int i=0;i<3 && directory!=nullptr;++i,directory=Path::GetDirectoryName(directory))
        {
            for each(String^ name in gcnew array<String^>{"production.json","production.olwf"})
            { String^ path=Path::Combine(directory,name); if(File::Exists(path)) { if(production_==nullptr || !String::Equals(production_->DirectoryPath,directory,StringComparison::OrdinalIgnoreCase)) OpenProduction(path); return; } }
        }
        // Guided editing belongs to the saved project's root, including its imported script.
        directory=Path::GetDirectoryName(session_->FilePath);
        auto project=DialogueProjectSerializer::Deserialize(session_->Snapshot());
        if(project->Lines->Count==0 && !String::IsNullOrWhiteSpace(project->Screenplay))
            project->Lines=Odyssey::Classes::Systems::Dialogue::Script::ScreenplayParser::Parse(project->Screenplay,project->Lines);
        auto model=Application::ProductionWorkflow::Create(directory);
        if(project->Lines->Count>0)
        {
            DialogueProjectSerializer::Save(project,Path::Combine(directory,"screenplay.json"));
            model->Manifest->ScriptName=Path::GetFileName(session_->FilePath); model->Save();
        }
        OpenProduction(Path::Combine(directory,"production.json"));
    }
    Application::ProductionClip^ ProductionWorkflowControl::Selected()
    { return queue_->CurrentRow==nullptr?nullptr:dynamic_cast<Application::ProductionClip^>(queue_->CurrentRow->Tag); }
    void ProductionWorkflowControl::Command(Object^ sender,EventArgs^)
    {
        try
        {
            String^ command=safe_cast<String^>(safe_cast<Button^>(sender)->Tag);
            if(command=="cancel") { Cancel(); return; }
            if(command=="play")
            {
                if(production_!=nullptr && Selected()!=nullptr && audioClipId_==Selected()->Id && session_->Animation!=nullptr && !production_->AnimationCurrent(Selected()))
                    throw gcnew InvalidOperationException("Create animation again for the selected character before playing its curves.");
                if(session_->Audio!=nullptr) session_->PlayPause(); return;
            }
            if(command=="stop") { session_->Stop(); return; }
            if(IsBusy) return;
            if(transcriptDirty_ && command!="transcript") SavePendingEdits();
            if(command=="advanced") { AdvancedRequested(this,EventArgs::Empty); return; }
            if(command=="timing")
            {
                if(production_==nullptr) throw gcnew InvalidOperationException("Open a production workspace first.");
                auto dialog=gcnew Form(); dialog->Text="Speech preparation"; dialog->ClientSize=Drawing::Size(440,210); dialog->FormBorderStyle=FormBorderStyle::FixedDialog; dialog->StartPosition=FormStartPosition::CenterParent; dialog->MaximizeBox=false; dialog->MinimizeBox=false;
                auto label=gcnew Label(); label->Text="Prepare mouth before sound (ms)"; label->AutoSize=true; label->Location=Point(16,20); dialog->Controls->Add(label);
                auto amount=gcnew NumericUpDown(); amount->Minimum=0; amount->Maximum=200; amount->Increment=5; amount->Value=Decimal(production_->Manifest->AnticipationSeconds*1000); amount->Location=Point(300,16); amount->Width=110; dialog->Controls->Add(amount);
                auto help=gcnew Label(); help->Text="Default: 80 ms. Short adjacent sounds use less preparation.\nAudio, word timings and subtitles stay unchanged.\nChoose Create animation afterwards to apply to recordings.\nManual and locked curves are preserved."; help->AutoSize=true; help->Location=Point(16,50); dialog->Controls->Add(help);
                auto rate=gcnew ComboBox(); rate->DropDownStyle=ComboBoxStyle::DropDownList; rate->Items->Add("60 FPS (default)"); rate->Items->Add("30 FPS (legacy hardware)"); rate->SelectedIndex=production_->Manifest->FramesPerSecond==30?1:0; rate->Location=Point(16,130); rate->Width=230; dialog->Controls->Add(rate);
                auto ok=gcnew Button(); ok->Text="Save"; ok->DialogResult=DialogResult::OK; ok->Location=Point(250,170); dialog->Controls->Add(ok); dialog->AcceptButton=ok;
                auto cancel=gcnew Button(); cancel->Text="Cancel"; cancel->DialogResult=DialogResult::Cancel; cancel->Location=Point(335,170); dialog->Controls->Add(cancel); dialog->CancelButton=cancel;
                try { if(dialog->ShowDialog(this)==DialogResult::OK) { double previous=production_->Manifest->AnticipationSeconds; int previousRate=production_->Manifest->FramesPerSecond; production_->Manifest->FramesPerSecond=rate->SelectedIndex==1?30:60; production_->Manifest->AnticipationSeconds=Decimal::ToDouble(amount->Value)/1000; try { production_->Save(); } catch(Exception^) { production_->Manifest->AnticipationSeconds=previous; production_->Manifest->FramesPerSecond=previousRate; throw; } state_->Text="Speech timing saved. Choose Create animation to regenerate; manual and locked tracks are preserved."; } }
                finally { delete dialog; } return;
            }
            if(command=="new" || (command=="script" && production_==nullptr))
            {
                if(BeforePreview!=nullptr && !BeforePreview()) return;
                auto dialog=gcnew FolderBrowserDialog(); dialog->Description="Choose where to create a new speech-animation workspace.";
                try { if(dialog->ShowDialog(this)!=DialogResult::OK) return; String^ manifest=Path::Combine(dialog->SelectedPath,"production.json"); auto model=File::Exists(manifest)?Application::ProductionWorkflow::Open(manifest):Application::ProductionWorkflow::Create(dialog->SelectedPath); production_=model; selectedId_=nullptr; audioClipId_=nullptr; followedAudio_=nullptr; session_->NewProject(); RefreshQueue(); }
                finally { delete dialog; }
                if(command=="new") return;
            }
            if(command=="open")
            {
                auto dialog=gcnew OpenFileDialog(); dialog->Filter="Odyssey projects|*.json;*.odlg;*.olwf|Production workspace|production.json;*.olwf|Dialogue projects|*.json;*.odlg";
                try { if(dialog->ShowDialog(this)==DialogResult::OK) { if(ProjectOpenRequested!=nullptr) ProjectOpenRequested(dialog->FileName); else OpenProduction(dialog->FileName); } } finally { delete dialog; } return;
            }
            if(command=="script" || command=="audio")
            {
                auto dialog=gcnew OpenFileDialog(); dialog->Multiselect=command=="audio"; dialog->Filter=command=="script"?"Screenplays|*.docx;*.txt;*.fountain":"Recordings|*.wav;*.mp3";
                try { if(dialog->ShowDialog(this)==DialogResult::OK) Start(command,dialog->FileNames); } finally { delete dialog; } return;
            }
            if(command=="lip")
            {
                auto clip=Selected(); if(clip==nullptr) throw gcnew InvalidOperationException("Add and select an audio recording first.");
                auto dialog=gcnew OpenFileDialog(); dialog->Filter="KotOR lip-sync|*.lip";
                try { if(dialog->ShowDialog(this)==DialogResult::OK) { production_->ImportLegacyLip(clip,dialog->FileName); RefreshQueue(); state_->Text="Legacy mouth poses loaded. Choose Create animation."; } } finally { delete dialog; } return;
            }
            if(command=="match" || command=="generate" || command=="export") { if((command=="export" || command=="generate") && BeforePreview!=nullptr && !BeforePreview()) return; Start(command,nullptr); return; }
            if(command=="transcript") { SaveTranscript(); return; }
            if(command=="preview" || command=="listen")
            {
                auto clip=Selected(); if(clip==nullptr) return;
                previewProject_=production_->ClipPath(clip,"recording.json");
                if(command=="preview" && !File::Exists(previewProject_)) throw gcnew InvalidOperationException("Create animation for this recording first.");
                if(BeforePreview!=nullptr && !BeforePreview()) return;
                Start(command,gcnew array<String^>{production_->ClipPath(clip,clip->AudioFile)});
            }
        }
        catch(Exception^ error) { state_->Text=error->Message; output_->AppendText(error->ToString()+Environment::NewLine); }
    }
    void ProductionWorkflowControl::Start(String^ job,array<String^>^ paths)
    {
        if(production_==nullptr) throw gcnew InvalidOperationException("Start a production first.");
        if(job=="match" || job=="generate" || job=="preview" || job=="export") production_->RequireCharacter();
        if(job=="script" || job=="match") session_->Stop();
        job_=job; paths_=paths; previewSnapshot_=session_->Snapshot(); previewSessionFile_=session_->FilePath; auto selected=Selected(); selectedId_=selected==nullptr?nullptr:selected->Id;
        if(job=="generate")
        {
            if(selected==nullptr) throw gcnew InvalidOperationException("Add and select an audio recording first.");
            previewProject_=production_->ClipPath(selected,"recording.json");
        }
        delete cancellation_; cancellation_=gcnew System::Threading::CancellationTokenSource();
        navigation_->Enabled=false; actions_->Enabled=false; character_->Enabled=false; queue_->Enabled=false; transcript_->Enabled=false; saveTranscript_->Enabled=false; progress_->Visible=true;
        state_->Text="Processing… Completed recordings remain saved if you cancel.";
        if(InvokeRequired) throw gcnew InvalidOperationException("Start processing on the UI thread.");
        if(dynamic_cast<WindowsFormsSynchronizationContext^>(System::Threading::SynchronizationContext::Current)==nullptr)
            System::Threading::SynchronizationContext::SetSynchronizationContext(gcnew WindowsFormsSynchronizationContext());
        worker_->RunWorkerAsync(Path::Combine(production_->DirectoryPath,"production.json"));
    }
    void ProductionWorkflowControl::ReportProgress(String^ message) { worker_->ReportProgress(0,message); }
    void ProductionWorkflowControl::Progress(Object^,ProgressChangedEventArgs^ e) { state_->Text=safe_cast<String^>(e->UserState); }
    void ProductionWorkflowControl::Work(Object^,DoWorkEventArgs^ e)
    {
        auto model=Application::ProductionWorkflow::Open(safe_cast<String^>(e->Argument)); auto token=cancellation_->Token;
        if(job_=="script") model->ImportScript(paths_[0],token);
        else if(job_=="audio") model->AddAudio(paths_,token);
        else if(job_=="preview" || job_=="listen")
        {
            // Check cached recognition against the copied recording before attaching generated curves.
            for each(auto clip in model->Manifest->Clips) if(clip->Id==selectedId_)
            {
                if(job_=="preview") { model->Match(clip,token); if(!model->AnimationCurrent(clip)) throw gcnew InvalidOperationException("Create animation again for the selected character before previewing."); }
            }
            e->Result=Interoperability::AudioImporter::Load(paths_[0]); return;
        }
        else
        {
            auto errors=gcnew System::Text::StringBuilder();
            for each(auto clip in model->Manifest->Clips)
            {
                token.ThrowIfCancellationRequested();
                try
                {
                    if(job_=="export") { if(File::Exists(model->ClipPath(clip,"recording.json"))) model->Export(clip,token); }
                    else if(job_=="generate") model->Generate(clip,token,gcnew System::Action<String^>(this,&ProductionWorkflowControl::ReportProgress));
                    else { ReportProgress("Matching screenplay: "+clip->Name); model->Match(clip,token); }
                }
                catch(OperationCanceledException^) { throw; }
                catch(Exception^ error) { model->Log("ERROR "+clip->Name+": "+error->ToString()); errors->AppendLine(clip->Name+": "+error->Message); }
            }
            if(errors->Length>0) throw gcnew InvalidOperationException(errors->ToString());
            if(job_=="generate") for each(auto clip in model->Manifest->Clips)
                if(clip->Id==selectedId_) { e->Result=Interoperability::AudioImporter::Load(model->ClipPath(clip,clip->AudioFile)); break; }
        }
    }
    void ProductionWorkflowControl::Completed(Object^,RunWorkerCompletedEventArgs^ e)
    {
        navigation_->Enabled=true; queue_->Enabled=true; progress_->Visible=false;
        try
        {
            production_=Application::ProductionWorkflow::Open(Path::Combine(production_->DirectoryPath,"production.json")); RefreshQueue();
            if(e->Error!=nullptr) { output_->AppendText(e->Error->ToString()+Environment::NewLine); state_->Text=dynamic_cast<OperationCanceledException^>(e->Error)!=nullptr?"Cancelled. Completed stages were kept; continue whenever ready.":e->Error->Message; return; }
            if(job_=="preview" || job_=="listen" || job_=="generate")
            {
                if(session_->Snapshot()!=previewSnapshot_ || session_->FilePath!=previewSessionFile_) throw gcnew InvalidOperationException("The editor changed while audio was loading. Your edits were kept; load the recording again when ready.");
                if(File::Exists(previewProject_) && production_->AnimationCurrent(Selected())) { session_->Open(previewProject_); session_->SelectLine(0); } else session_->NewProject();
                audioClipId_=selectedId_; followedAudio_=safe_cast<Odyssey::Classes::Systems::Dialogue::Audio::PcmAudio^>(e->Result); session_->SetAudio(followedAudio_); waveform_->ResetView();
                String^ matchesPath=production_->ClipPath(Selected(),"matches.json");
                if(File::Exists(matchesPath)) session_->SetMatches(DialogueAudioMatchReport::FromJson(PerformanceResourceSerializer::ReadFile(matchesPath)));
                if(job_=="preview") { state_->Text="Opening MetaHuman preview. Audio starts when the head is ready."; PreviewRequested(this,EventArgs::Empty); }
                else if(job_=="generate") { tabs_->SelectedIndex=3; state_->Text="Animation created and loaded. Play it here or choose Preview MetaHuman."; }
                else { state_->Text="Listen and correct the transcript before alignment."; session_->PlayPause(); }
            }
            else state_->Text=job_=="match"?"Matched recordings. Review the spoken transcript, then create animation.":job_=="generate"?"Animation saved. Select a recording and preview it with sound.":"Saved. Continue with the next step.";
            if(job_=="export") { state_->Text="Exported curves.csv + unreal-audio.wav. In Unreal: select the face mesh, Tools > Import facial animation CSV."; System::Diagnostics::Process::Start(production_->DirectoryPath); }
            if(job_=="audio")
            {
                if(!String::IsNullOrWhiteSpace(production_->Manifest->Character)) Start("match",nullptr);
                else state_->Text="Recordings saved. Add a script and choose a character, then Match script and Create animation.";
            }
            if(job_=="script" && Selected()!=nullptr && audioClipId_==Selected()->Id && Object::ReferenceEquals(followedAudio_,session_->Audio))
            {
                String^ report=production_->ClipPath(Selected(),"matches.json");
                if(File::Exists(report)) session_->SetMatches(DialogueAudioMatchReport::FromJson(PerformanceResourceSerializer::ReadFile(report)));
                state_->Text="Script updated and existing transcripts rematched. Recordings and animation edits were preserved.";
            }
        }
        catch(Exception^ error) { state_->Text=error->Message; output_->AppendText(error->ToString()+Environment::NewLine); }
    }
    void ProductionWorkflowControl::RefreshQueue()
    {
        refreshing_=true;
        try
        {
            character_->Items->Clear(); character_->Items->Add("Choose a screenplay character..."); character_->SelectedIndex=0;
            if(production_!=nullptr) for each(String^ name in production_->Characters())
            { int index=character_->Items->Add(name); if(String::Equals(name,production_->Manifest->Character,StringComparison::OrdinalIgnoreCase)) character_->SelectedIndex=index; }
            character_->Enabled=production_!=nullptr && character_->Items->Count>1;
            queue_->Rows->Clear();
            if(production_!=nullptr) for each(auto clip in production_->Manifest->Clips)
            { int row=queue_->Rows->Add(clip->Name,production_->Stage(clip)); queue_->Rows[row]->Tag=clip; if(clip->Id==selectedId_) queue_->CurrentCell=queue_->Rows[row]->Cells[0]; }
            actions_->Enabled=true;
            if(production_!=nullptr)
            {
                heading_->Text=Path::GetFileName(production_->DirectoryPath);
                String^ screenplay=Path::Combine(production_->DirectoryPath,"screenplay.json");
                if(File::Exists(screenplay)) { auto project=DialogueProjectSerializer::Load(screenplay); script_->LoadScreenplay(project->Screenplay); script_->BindDialogue(project->Lines); }
                else script_->LoadScreenplay("Add a Word document, text or Fountain screenplay. Legacy recordings can use an existing LIP without a screenplay.");
                String^ log=Path::Combine(production_->DirectoryPath,"processing.log"); if(File::Exists(log)) output_->Text=File::ReadAllText(log);
            }
            else { heading_->Text="Speech animation workspace"; script_->LoadScreenplay("Add a screenplay and recording to begin."); output_->Clear(); }
            for each(Control^ button in actions_->Controls)
            {
                String^ command=safe_cast<String^>(button->Tag);
                button->Enabled=command=="script"?true:command=="audio"?production_!=nullptr:production_!=nullptr && production_->Manifest->Clips->Count>0;
                if(command=="match" || command=="generate" || command=="preview" || command=="export") button->Enabled=button->Enabled && character_->SelectedIndex>0;
            }
        }
        finally { refreshing_=false; }
        SelectClip(this,EventArgs::Empty);
        WorkspaceChanged(this,EventArgs::Empty);
    }
    void ProductionWorkflowControl::CharacterChanged(Object^,EventArgs^)
    {
        if(refreshing_ || production_==nullptr) return;
        if(character_->SelectedIndex<=0) { RefreshQueue(); return; }
        try
        {
            SavePendingEdits();
            if(BeforePreview!=nullptr && !BeforePreview()) { RefreshQueue(); return; }
            production_->SelectCharacter(safe_cast<String^>(character_->SelectedItem));
            session_->Stop(); session_->NewProject(); audioClipId_=nullptr; followedAudio_=nullptr;
            RefreshQueue(); state_->Text="Character saved. Match script and create animation; other speakers remain at rest.";
        }
        catch(Exception^ error) { state_->Text=error->Message; RefreshQueue(); }
    }
    void ProductionWorkflowControl::SelectClip(Object^,EventArgs^)
    {
        if(refreshing_) return;
        try
        {
            if(transcriptDirty_) SaveTranscript();
            auto clip=Selected(); selectedId_=clip==nullptr?nullptr:clip->Id; refreshing_=true; transcriptDirty_=false;
            activeMatch_=-2; script_->HighlightDialogue(nullptr); matches_->DataSource=nullptr; transcript_->DataSource=nullptr; transcript_->Tag=nullptr; transcript_->ReadOnly=false; transcript_->Enabled=true; saveTranscript_->Enabled=false;
            if(clip==nullptr) return;
            String^ path=production_->ClipPath(clip,"matches.json"); if(!File::Exists(path)) { detail_->Text=File::Exists(production_->ClipPath(clip,"source.lip"))?"Original LIP mouth poses. Create animation to retarget; no word/phoneme inference.":"Match this recording to find the spoken screenplay section."; return; }
            auto report=DialogueAudioMatchReport::FromJson(PerformanceResourceSerializer::ReadFile(path));
            matches_->DataSource=report->Matches; tabs_->SelectedIndex=1; transcript_->DataSource=report->Recognition->Words; transcript_->Tag=report->Recognition;
            int review=0; for each(auto match in report->Matches) if(match->NeedsReview) ++review;
            detail_->Text=String::Format("{0} candidate lines · {1:P1} recognized-word coverage · {2} lines to review",report->Matches->Count,report->RecordingCoverage,review);
            String^ aligned=production_->ClipPath(clip,"alignment.json");
            if(File::Exists(aligned) && !File::Exists(production_->ClipPath(clip,"alignment-stale.txt")))
            {
                auto result=ForcedAlignmentResult::FromJson(PerformanceResourceSerializer::ReadFile(aligned)); transcript_->DataSource=result->Words->Words; transcript_->ReadOnly=true;
                detail_->Text=String::Format("Acoustically aligned: {0} words · {1} phoneme intervals. Pronunciation review: {2}",result->Words->Words->Count,result->Phonemes->Items->Count,String::Join(", ",result->ReviewWords));
            }
            else saveTranscript_->Enabled=true;
        }
        catch(Exception^ error) { state_->Text=error->Message; output_->AppendText(error->ToString()+Environment::NewLine); }
        finally { refreshing_=false; PositionChanged(this,EventArgs::Empty); }
    }
    void ProductionWorkflowControl::EditTranscript(Object^,DataGridViewCellEventArgs^) { if(!refreshing_ && !transcript_->ReadOnly) transcriptDirty_=true; }
    void ProductionWorkflowControl::SaveTranscript()
    {
        if(!transcriptDirty_) return; transcript_->EndEdit();
        Application::ProductionClip^ clip=nullptr; for each(auto candidate in production_->Manifest->Clips) if(candidate->Id==selectedId_) clip=candidate;
        if(clip==nullptr) throw gcnew InvalidOperationException("No transcript selected.");
        production_->SaveTranscript(clip,safe_cast<WordRecognitionResult^>(transcript_->Tag)); transcriptDirty_=false; state_->Text="Transcript corrections saved.";
    }
    void ProductionWorkflowControl::SeekMatch(Object^,DataGridViewCellEventArgs^ e)
    { if(e->RowIndex>=0 && Selected()!=nullptr && audioClipId_==Selected()->Id) session_->Seek(safe_cast<DialogueAudioMatch^>(matches_->Rows[e->RowIndex]->DataBoundItem)->Start); }
    void ProductionWorkflowControl::PositionChanged(Object^,EventArgs^)
    {
        time_->Text=session_->Audio==nullptr?"No recording loaded":String::Format("{0}   {1:F2} / {2:F2} s",session_->IsPlaying?"Playing":"Paused",session_->Position,session_->Duration);
        if(refreshing_ || followDialogue_==nullptr || !followDialogue_->Checked) return;
        int index=-1;
        if(Selected()!=nullptr && audioClipId_==Selected()->Id && followedAudio_!=nullptr && Object::ReferenceEquals(followedAudio_,session_->Audio))
            for(int row=0;row<matches_->Rows->Count;++row)
            {
                auto match=dynamic_cast<DialogueAudioMatch^>(matches_->Rows[row]->DataBoundItem);
                if(match!=nullptr && session_->Position>=match->Start && session_->Position<match->End) { index=row; break; }
            }
        if(index==activeMatch_) return;
        activeMatch_=index; matches_->ClearSelection();
        if(index<0) { matches_->CurrentCell=nullptr; script_->HighlightDialogue(nullptr); return; }
        auto row=matches_->Rows[index]; matches_->CurrentCell=row->Cells[0]; row->Selected=true;
        matches_->FirstDisplayedScrollingRowIndex=Math::Max(0,index-2);
        script_->HighlightDialogue(safe_cast<DialogueAudioMatch^>(row->DataBoundItem)->DialogueId);
    }
    void ProductionWorkflowControl::FollowChanged(Object^,EventArgs^)
    { activeMatch_=-2; if(!followDialogue_->Checked) script_->HighlightDialogue(nullptr); PositionChanged(this,EventArgs::Empty); }
    void ProductionWorkflowControl::WaitForProcessing()
    {
        auto clock=System::Diagnostics::Stopwatch::StartNew();
        do { System::Windows::Forms::Application::DoEvents(); System::Threading::Thread::Sleep(10); }
        while(IsBusy && clock->Elapsed.TotalMinutes<12);
        if(IsBusy) { Cancel(); while(IsBusy) { System::Windows::Forms::Application::DoEvents(); System::Threading::Thread::Sleep(10); } throw gcnew TimeoutException("Production UI processing timed out."); }
        System::Windows::Forms::Application::DoEvents();
    }
    void ProductionWorkflowControl::VerifyFromSources(String^ directory,String^ script,String^ audio)
    {
        production_=Application::ProductionWorkflow::Create(directory); RefreshQueue();
        Start("script",gcnew array<String^>{script}); WaitForProcessing();
        if(!File::Exists(Path::Combine(directory,"screenplay.json"))) throw gcnew InvalidOperationException(state_->Text);
        Start("audio",gcnew array<String^>{audio}); WaitForProcessing();
        if(production_->Manifest->Clips->Count!=1) throw gcnew InvalidOperationException(state_->Text);
        Start("generate",nullptr); WaitForProcessing();
        if(!File::Exists(production_->ClipPath(production_->Manifest->Clips[0],"curves.csv"))) throw gcnew InvalidOperationException(state_->Text);
        if(session_->Animation==nullptr || session_->Audio==nullptr || session_->FilePath!=production_->ClipPath(production_->Manifest->Clips[0],"recording.json") || tabs_->SelectedIndex!=3)
            throw gcnew InvalidOperationException("Create animation did not load the new recording into the Animation tab: "+state_->Text);
        for each(Control^ button in actions_->Controls) if(safe_cast<String^>(button->Tag)=="script" && !button->Enabled)
            throw gcnew InvalidOperationException("Add script became disabled after animation generation.");
        auto generated=gcnew Bitmap(Width,Height);
        try { DrawToBitmap(generated,Rectangle(0,0,Width,Height)); generated->Save(Path::Combine(directory,"generated-animation.png")); } finally { delete generated; }
        PreviewSelected(); WaitForProcessing();
        if(session_->Animation==nullptr || session_->Audio==nullptr) throw gcnew InvalidOperationException(state_->Text);
        Verify(directory); File::WriteAllText(Path::Combine(directory,"ui-pipeline.txt"),"PASS: script import, audio addition, matching, alignment, curve export and preview used the asynchronous UI processing path; Create animation loaded audio and curves immediately, selected the Animation tab, and kept Add script enabled.");
    }
    void ProductionWorkflowControl::Verify(String^ directory)
    {
        if(Width<900 || Height<480 || queue_->Width<190 || matches_->Width<350) throw gcnew InvalidOperationException("Production layout is clipped.");
        double originalPosition=session_->Position;
        int followed=0;
        for(int row=0;row<matches_->Rows->Count;++row)
        {
            auto match=safe_cast<DialogueAudioMatch^>(matches_->Rows[row]->DataBoundItem);
            session_->Seek((match->Start+match->End)/2);
            if(matches_->CurrentRow==nullptr || matches_->CurrentRow->Index!=row || script_->SelectionLength==0)
                throw gcnew InvalidOperationException("Playback did not follow dialogue "+match->DialogueId);
            String^ shown=System::Text::RegularExpressions::Regex::Replace(System::Text::RegularExpressions::Regex::Replace(script_->SelectedText,"\\[([^\\]\\r\\n]{1,160})\\]",""),"[ \\t]{2,}"," ")->Trim();
            if(shown!=match->Text) throw gcnew InvalidOperationException("The highlighted screenplay text differs from the active dialogue.");
            ++followed;
        }
        session_->Seek(0);
        if(matches_->Rows->Count>0 && safe_cast<DialogueAudioMatch^>(matches_->Rows[0]->DataBoundItem)->Start>0 && matches_->SelectedRows->Count!=0)
            throw gcnew InvalidOperationException("A dialogue stayed highlighted during the opening silence.");
        session_->Seek(originalPosition);
        File::WriteAllText(Path::Combine(directory,"playback-follow.txt"),String::Format("PASS: {0} matched dialogue rows and screenplay paragraphs followed playback; opening silence and backward seek verified.",followed));
        auto bitmap=gcnew Bitmap(Width,Height); try { DrawToBitmap(bitmap,Rectangle(0,0,Width,Height)); bitmap->Save(Path::Combine(directory,"production-workflow.png")); int tab=tabs_->SelectedIndex; tabs_->SelectedIndex=0; DrawToBitmap(bitmap,Rectangle(0,0,Width,Height)); bitmap->Save(Path::Combine(directory,"screenplay-reading.png")); int scene=script_->Find("SCENE 003"); if(scene>=0) { script_->Select(scene,0); script_->ScrollToCaret(); DrawToBitmap(bitmap,Rectangle(0,0,Width,Height)); bitmap->Save(Path::Combine(directory,"screenplay-scene.png")); } tabs_->SelectedIndex=tab; } finally { delete bitmap; }
    }
}}
