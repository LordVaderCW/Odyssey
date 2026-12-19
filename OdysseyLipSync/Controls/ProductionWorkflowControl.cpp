#include "../Forms/AnimationGenerationForm.h"
#include "ProductionWorkflowControl.h"
#include "FacialPreviewControl.h"
#include "AnimationGraphControl.h"
#include "../Interoperability/AudioImporter.h"
using namespace System::IO;
using namespace OdysseyLipSync::UI;
using namespace System::Drawing;
using namespace Odyssey::Classes::Systems::Dialogue::Alignment;
using namespace Odyssey::Classes::Systems::Dialogue::Serialization;
using namespace Odyssey::Classes::Systems::Dialogue::Providers;
namespace OdysseyLipSync { namespace Controls {
    ref class ScreenplayRow sealed {public: property String^ Character;property String^ Text;property Nullable<double> Start;property Nullable<double> End;property String^ NeedsReview;property String^ DialogueId;};
    namespace {
        String^ RecentLog(String^ path)
        {
            if(!File::Exists(path))return "";
            auto stream=gcnew FileStream(path,FileMode::Open,FileAccess::Read,FileShare::ReadWrite|FileShare::Delete);
            try {
                const int limit=1024*1024;bool truncated=stream->Length>limit;
                if(truncated)stream->Seek(-limit,SeekOrigin::End);
                auto bytes=gcnew array<Byte>(static_cast<int>(Math::Min(static_cast<long long>(limit),stream->Length)));
                int used=0,count;while(used<bytes->Length&&(count=stream->Read(bytes,used,bytes->Length-used))>0)used+=count;
                String^ text=System::Text::Encoding::UTF8->GetString(bytes,0,used);
                if(truncated){int newline=text->IndexOf('\n');if(newline>=0)text=text->Substring(newline+1);text="Showing the most recent 1 MiB of processing.log. The full log remains on disk.\r\n"+text;}
                return text;
            }finally{delete stream;}
        }
        DataGridView^ Grid(bool readOnly)
        {
            auto grid=gcnew OdysseyDataGrid(); grid->Dock=DockStyle::Fill; grid->ReadOnly=readOnly; grid->AutoGenerateColumns=false;
            grid->AllowUserToAddRows=false; grid->AllowUserToDeleteRows=false; grid->RowHeadersVisible=false; grid->MultiSelect=true;
            grid->SelectionMode=DataGridViewSelectionMode::FullRowSelect; grid->BackgroundColor=OdysseyThemeManager::Palette->Panel; grid->BorderStyle=BorderStyle::None; return grid;
        }
        void Column(DataGridView^ grid,String^ title,String^ field,int width,bool fill)
        {
            auto column=gcnew DataGridViewTextBoxColumn(); column->HeaderText=title; column->DataPropertyName=field; column->Name=field;
            column->Width=width; if(field=="Start" || field=="End") column->DefaultCellStyle->Format="F2"; if(fill) column->AutoSizeMode=DataGridViewAutoSizeColumnMode::Fill; grid->Columns->Add(column);
        }
    }
    ProductionWorkflowControl::ProductionWorkflowControl(Application::DocumentSession^ session)
    {
        AutoScaleMode=System::Windows::Forms::AutoScaleMode::Dpi;AutoScaleDimensions=SizeF(96,96);session_=session;generationWorker_=gcnew BackgroundWorker();generationWorker_->DoWork+=gcnew DoWorkEventHandler(this,&ProductionWorkflowControl::WriteGeneration);generationWorker_->RunWorkerCompleted+=gcnew RunWorkerCompletedEventHandler(this,&ProductionWorkflowControl::GenerationReady);session_->GenerationSettingsChanged+=gcnew EventHandler(this,&ProductionWorkflowControl::SessionGenerationChanged);catalogWorker_=gcnew BackgroundWorker();catalogWorker_->DoWork+=gcnew DoWorkEventHandler(this,&ProductionWorkflowControl::ReadCatalog);catalogWorker_->RunWorkerCompleted+=gcnew RunWorkerCompletedEventHandler(this,&ProductionWorkflowControl::CatalogReady); activeMatch_=-2; Dock=DockStyle::Fill; BackColor=SystemColors::Control; Padding=System::Windows::Forms::Padding(6);
        auto layout=gcnew TableLayoutPanel(); layout->Dock=DockStyle::Fill; layout->ColumnCount=1; layout->RowCount=6;
        array<int>^ heights=gcnew array<int>{36,36,0,100,36,44};
        for(int i=0;i<heights->Length;++i) layout->RowStyles->Add(gcnew RowStyle(i==2?SizeType::Percent:SizeType::Absolute,static_cast<float>(i==2?100:heights[i])));
        navigation_=gcnew FlowLayoutPanel(); navigation_->Dock=DockStyle::Fill;
        Action(navigation_,"New workspace","new"); Action(navigation_,"Open…","open"); Action(navigation_,"Full editor","advanced"); Action(navigation_,"Generation settings...","timing");
        heading_=gcnew Label(); heading_->AutoSize=true; heading_->Padding=System::Windows::Forms::Padding(12,7,0,0); heading_->Text="Speech animation workspace"; navigation_->Controls->Add(heading_); layout->Controls->Add(navigation_,0,0);
        actions_=gcnew FlowLayoutPanel(); actions_->Dock=DockStyle::Fill;
        Action(actions_,"Add script…","script"); Action(actions_,"Add audio…","audio"); Action(actions_,"Match script","match"); Action(actions_,"Create animation","generate"); Action(actions_,"Open OdysseyDNA","preview"); Action(actions_,"Import LIP…","lip"); Action(actions_,"Export to Unreal","export"); layout->Controls->Add(actions_,0,1);
        auto split=gcnew SplitContainer(); split->Dock=DockStyle::Fill; split->Size=Drawing::Size(1180,300); split->SplitterDistance=240; split->Panel1MinSize=200; split->Panel2MinSize=650;
        queue_=Grid(true); Column(queue_,"Recording","Name",125,true); Column(queue_,"Status","Stage",110,false); queue_->SelectionChanged+=gcnew EventHandler(this,&ProductionWorkflowControl::SelectClip); split->Panel1->Controls->Add(queue_);
        auto characterPanel=gcnew Panel();characterPanel_=characterPanel; characterPanel->Dock=DockStyle::Top; characterPanel->Height=54;
        auto characterLabel=gcnew Label(); characterLabel->Text="Character"; characterLabel->Dock=DockStyle::Top; characterLabel->Height=20;
        character_=gcnew ComboBox(); character_->Dock=DockStyle::Top; character_->DropDownStyle=ComboBoxStyle::DropDownList; character_->DropDownWidth=300;
        character_->SelectedIndexChanged+=gcnew EventHandler(this,&ProductionWorkflowControl::CharacterChanged);
        characterPanel->Controls->Add(character_); characterPanel->Controls->Add(characterLabel); split->Panel1->Controls->Add(characterPanel);
        auto workspace=gcnew SplitContainer(); workspace->Dock=DockStyle::Fill; workspace->Size=Drawing::Size(930,300); workspace->SplitterDistance=680; workspace->FixedPanel=FixedPanel::Panel2; workspace->Panel1MinSize=420; workspace->Panel2MinSize=200; split->Panel2->Controls->Add(workspace);
        auto preview=gcnew FacialPreviewControl(session_);face_=preview; preview->Dock=DockStyle::Fill; workspace->Panel2->Controls->Add(preview);
        auto tabs=gcnew OdysseyTabControl(); tabs_=tabs; tabs->Dock=DockStyle::Fill;
        auto scriptPage=gcnew TabPage("Screenplay"); script_=gcnew ScreenplayReadingControl(); script_->Dock=DockStyle::Fill; script_->Text="Add a Word document, text or Fountain screenplay. For legacy recordings you can add audio and an existing LIP without a screenplay."; scriptPage->Controls->Add(script_); tabs->TabPages->Add(scriptPage);
        auto matchPage=gcnew TabPage("Matched lines"); matches_=Grid(true); matches_->DefaultCellStyle->WrapMode=DataGridViewTriState::True; matches_->AutoSizeRowsMode=DataGridViewAutoSizeRowsMode::DisplayedCells; Column(matches_,"Character","Character",90,false); Column(matches_,"Dialogue","Text",160,true); Column(matches_,"Start","Start",55,false); Column(matches_,"End","End",55,false); matches_->CellDoubleClick+=gcnew DataGridViewCellEventHandler(this,&ProductionWorkflowControl::SeekMatch); matchPage->Controls->Add(matches_); tabs->TabPages->Add(matchPage);
        auto transcriptPage=gcnew TabPage("Words / timing"); transcript_=Grid(false); Column(transcript_,"Spoken word","Text",160,true); Column(transcript_,"Start (s)","Start",65,false); Column(transcript_,"End (s)","End",65,false);
        transcript_->Columns["Start"]->DefaultCellStyle->Format="F3";transcript_->Columns["End"]->DefaultCellStyle->Format="F3";transcript_->CellValidating+=gcnew DataGridViewCellValidatingEventHandler(this,&ProductionWorkflowControl::ValidateTranscriptCell); transcript_->CellValueChanged+=gcnew DataGridViewCellEventHandler(this,&ProductionWorkflowControl::EditTranscript);
        saveTranscript_=gcnew Button(); saveTranscript_->Dock=DockStyle::Bottom; saveTranscript_->Height=30; saveTranscript_->Text="Save transcript corrections"; saveTranscript_->Tag="transcript"; saveTranscript_->Click+=gcnew EventHandler(this,&ProductionWorkflowControl::Command);
        transcriptPage->Controls->Add(transcript_); transcriptPage->Controls->Add(saveTranscript_); tabs->TabPages->Add(transcriptPage);
        auto curvesPage=gcnew TabPage("Animation"); auto graph=gcnew AnimationGraphControl(session_);graph_=graph; graph->Dock=DockStyle::Fill; curvesPage->Controls->Add(graph); tabs->TabPages->Add(curvesPage);
        auto outputPage=gcnew TabPage("Output"); output_=gcnew TextBox(); output_->Dock=DockStyle::Fill; output_->Multiline=true; output_->ReadOnly=true; output_->ScrollBars=ScrollBars::Both; outputPage->Controls->Add(output_); tabs->TabPages->Add(outputPage);
        workspace->Panel1->Controls->Add(tabs); layout->Controls->Add(split,0,2);
        waveform_=gcnew TimelineControl(session_,"Audio — click to scrub",true); waveform_->Dock=DockStyle::Fill; layout->Controls->Add(waveform_,0,3);
        auto transport=gcnew FlowLayoutPanel(); transport->Dock=DockStyle::Fill; Action(transport,"Load selected","listen"); Action(transport,"Play","play"); Action(transport,"Pause","pause"); Action(transport,"Stop","stop");
        time_=gcnew Label(); time_->AutoSize=true; time_->Padding=System::Windows::Forms::Padding(5,6,5,0); time_->Text="No recording loaded"; transport->Controls->Add(time_);
        followDialogue_=gcnew CheckBox(); followDialogue_->Text="Follow dialogue"; followDialogue_->AutoSize=true; followDialogue_->Checked=true; followDialogue_->Margin=System::Windows::Forms::Padding(6,6,6,0); followDialogue_->CheckedChanged+=gcnew EventHandler(this,&ProductionWorkflowControl::FollowChanged); transport->Controls->Add(followDialogue_);
        Action(transport,"Cancel","cancel"); progress_=gcnew ProgressBar(); progress_->Width=100; progress_->Style=ProgressBarStyle::Marquee; progress_->Visible=false; transport->Controls->Add(progress_); layout->Controls->Add(transport,0,4);
        auto status=gcnew TableLayoutPanel(); status->Dock=DockStyle::Fill; status->RowCount=2; status->ColumnCount=1;
        detail_=gcnew Label(); detail_->Dock=DockStyle::Fill; detail_->Text=""; status->Controls->Add(detail_,0,0);
        state_=gcnew Label(); state_->Dock=DockStyle::Fill; state_->Text="Ready"; status->Controls->Add(state_,0,1); layout->Controls->Add(status,0,5); Controls->Add(layout);
        worker_=gcnew BackgroundWorker(); worker_->WorkerReportsProgress=true; worker_->DoWork+=gcnew DoWorkEventHandler(this,&ProductionWorkflowControl::Work); worker_->ProgressChanged+=gcnew ProgressChangedEventHandler(this,&ProductionWorkflowControl::Progress); worker_->RunWorkerCompleted+=gcnew RunWorkerCompletedEventHandler(this,&ProductionWorkflowControl::Completed);
        session_->PositionChanged+=gcnew EventHandler(this,&ProductionWorkflowControl::PositionChanged);legacyLayout_=layout;BuildProfessionalShell();session_->Changed+=gcnew EventHandler(this,&ProductionWorkflowControl::SessionChanged); RefreshQueue();
    }
    ProductionWorkflowControl::~ProductionWorkflowControl() {closing_=true;generationPending_=nullptr;session_->GenerationSettingsChanged-=gcnew EventHandler(this,&ProductionWorkflowControl::SessionGenerationChanged);if(!generationWorker_->IsBusy)delete generationWorker_;if(!catalogWorker_->IsBusy)delete catalogWorker_;if(!pipelineWorker_->IsBusy)delete pipelineWorker_;session_->Changed-=gcnew EventHandler(this,&ProductionWorkflowControl::SessionChanged);delete tips_; delete output_; delete legacyLayout_; session_->PositionChanged-=gcnew EventHandler(this,&ProductionWorkflowControl::PositionChanged); if(cancellation_!=nullptr)cancellation_->Cancel();if(!worker_->IsBusy){delete worker_;delete cancellation_;}catalogPending_=nullptr;pipelinePending_=nullptr;completedModel_=nullptr;previewDocument_=nullptr;followedAudio_=nullptr; }
    bool ProductionWorkflowControl::IsBusy::get() { return worker_->IsBusy||generationWorker_->IsBusy||generationPending_!=nullptr||(facialSetup_!=nullptr&&facialSetup_->IsBusy); }
    String^ ProductionWorkflowControl::WorkspaceName::get() { return production_==nullptr?"":Path::GetFileName(production_->DirectoryPath->TrimEnd(Path::DirectorySeparatorChar,Path::AltDirectorySeparatorChar)); }
    void ProductionWorkflowControl::NewWorkspace()
    { for each(Control^ control in navigation_->Controls) if(dynamic_cast<Button^>(control)!=nullptr && safe_cast<String^>(control->Tag)=="new") { Command(control,EventArgs::Empty); return; } }
    void ProductionWorkflowControl::ResetWorkspace()
    { production_=nullptr; selectedId_=nullptr; audioClipId_=nullptr; followedAudio_=nullptr; RefreshQueue(); }
    void ProductionWorkflowControl::Cancel() { if(facialSetup_!=nullptr)facialSetup_->CancelPendingKey(); if(cancellation_!=nullptr) cancellation_->Cancel(); }
    void ProductionWorkflowControl::SavePendingEdits() { if(generationWorker_->IsBusy||generationPending_!=nullptr)throw gcnew InvalidOperationException("Generation settings are still saving. Please retry when saving completes."); if(!transcript_->EndEdit())throw gcnew InvalidOperationException("Correct the highlighted transcript timing first.");if(!transcriptDirty_)return;SaveTranscript();WaitForProcessing();if(transcriptDirty_)throw gcnew IOException("Transcript corrections were not saved. "+state_->Text); }
    void ProductionWorkflowControl::PreviewSelected()
    {
        for each(Control^ control in actions_->Controls) if(safe_cast<String^>(control->Tag)=="preview") { Command(control,EventArgs::Empty); return; }
    }
    void ProductionWorkflowControl::SetPreviewStatus(String^ message)
    {
        if(!worker_->IsBusy && state_->Text!=message)state_->Text=message;
    }
    Button^ ProductionWorkflowControl::Action(FlowLayoutPanel^ parent,String^ label,String^ command)
    { auto button=gcnew OdysseyButton(); button->AutoSize=true; button->Height=28; button->Text=label; button->Tag=command; button->Click+=gcnew EventHandler(this,&ProductionWorkflowControl::Command); parent->Controls->Add(button); return button; }
    void ProductionWorkflowControl::OpenProduction(String^ path)
    { if(IsBusy) throw gcnew InvalidOperationException("Wait for processing to finish."); production_=Application::ProductionWorkflow::Open(path); selectedId_=nullptr; RefreshQueue(); tabs_->SelectedIndex=0; state_->Text="Opened "+production_->Manifest->ScriptName; }
    void ProductionWorkflowControl::InstallProject(Application::PreparedProject^ project)
    {
        assetKinds_=nullptr;production_=project->Workflow;selectedId_=project->ClipId;audioClipId_=project->ClipId;followedAudio_=project->Document->Audio;
        ++catalogVersion_;catalogPending_=nullptr;++pipelineVersion_;pipelinePending_=nullptr;
        transcriptDirty_=false;session_->Install(project->Document);RefreshQueue();tabs_->SelectedIndex=0;waveform_->ResetView();
        state_->Text=String::IsNullOrEmpty(project->Warning)?"Project loaded. Ready to edit or play.":project->Warning;
    }
    void ProductionWorkflowControl::FollowSession()
    {
        if(String::IsNullOrEmpty(session_->FilePath)) return;
        String^ directory=Path::GetDirectoryName(session_->FilePath);
        for(int i=0;i<3 && directory!=nullptr;++i,directory=Path::GetDirectoryName(directory))
        {
            for each(String^ name in gcnew array<String^>{"production.json","production.olwf"})
            { String^ path=Path::Combine(directory,name); if(File::Exists(path)) {
                if(i>0){auto candidate=Application::ProductionWorkflow::Open(path);bool belongs=false;for each(auto clip in candidate->Manifest->Clips)if(String::Equals(Path::GetFullPath(candidate->ClipPath(clip,"recording.json")),Path::GetFullPath(session_->FilePath),StringComparison::OrdinalIgnoreCase))belongs=true;if(!belongs)continue;}
                if(production_==nullptr || !String::Equals(production_->DirectoryPath,directory,StringComparison::OrdinalIgnoreCase)) OpenProduction(path); return; } }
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
                if(session_->Audio!=nullptr) session_->Play(); return;
            }
            if(command=="pause") { session_->Pause(); return; }
            if(command=="stop") { session_->Stop(); return; }
            if(IsBusy||projectLoading_) return;
            if(transcriptDirty_ && command!="transcript") SavePendingEdits();
            if(command=="advanced") { AdvancedRequested(this,EventArgs::Empty); return; }
            if(command=="timing")
            {
                if(production_==nullptr) throw gcnew InvalidOperationException("Open a production workspace first.");
                auto dialog=gcnew Forms::AnimationGenerationForm(production_->Manifest,session_->Animation,session_->SelectedLine==nullptr?nullptr:session_->SelectedLine->Phonemes);
                try { if(dialog->ShowDialog(this)==DialogResult::OK) {
                    auto next=gcnew Application::GenerationEditState();next->FramesPerSecond=dialog->FrameRate;next->AnticipationSeconds=dialog->Anticipation;next->Interpolation=dialog->Interpolation;next->Settings=dialog->Settings;QueueGeneration(next,true);
                }} finally { delete dialog; }return;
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
            if(command=="preview" || command=="listen" || command=="load")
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
        job_=job; paths_=paths;completedModel_=nullptr; previewDocument_=session_->Project;previewRevision_=session_->EditRevision; previewSessionFile_=session_->FilePath; auto selected=Selected(); selectedId_=selected==nullptr?nullptr:selected->Id;
        if(job=="generate")
        {
            if(selected==nullptr) throw gcnew InvalidOperationException("Add and select an audio recording first.");
            previewProject_=production_->ClipPath(selected,"recording.json");
        }
        delete cancellation_; cancellation_=gcnew System::Threading::CancellationTokenSource();
        navigation_->Enabled=false; assets_->Enabled=false;if(generateButton_!=nullptr)generateButton_->Enabled=false; actions_->Enabled=false; character_->Enabled=false; queue_->Enabled=false; transcript_->Enabled=false; saveTranscript_->Enabled=false; progress_->Visible=true;
        state_->Text="Processing… Completed recordings remain saved if you cancel.";
        if(InvokeRequired) throw gcnew InvalidOperationException("Start processing on the UI thread.");
        if(dynamic_cast<WindowsFormsSynchronizationContext^>(System::Threading::SynchronizationContext::Current)==nullptr)
            System::Threading::SynchronizationContext::SetSynchronizationContext(gcnew WindowsFormsSynchronizationContext());
        UpdatePipeline(job_,false);OdysseyUiDispatcher::StartWorker(worker_,Path::Combine(production_->DirectoryPath,"production.json"));
    }
    void ProductionWorkflowControl::ReportProgress(String^ message) { worker_->ReportProgress(0,message); }
    void ProductionWorkflowControl::Progress(Object^,ProgressChangedEventArgs^ e) { if(closing_)return;state_->Text=safe_cast<String^>(e->UserState);outputView_->Write("Info",state_->Text);UpdatePipeline(state_->Text,false); }
    void ProductionWorkflowControl::Work(Object^,DoWorkEventArgs^ e)
    {
        auto model=Application::ProductionWorkflow::Open(safe_cast<String^>(e->Argument));completedModel_=model; auto token=cancellation_->Token;
        if(job_=="script") model->ImportScript(paths_[0],token);
        else if(job_=="transcript")
        {for each(auto clip in model->Manifest->Clips)if(clip->Id==paths_[1]){model->SaveTranscript(clip,WordRecognitionResult::FromJson(paths_[0]));e->Result=model->Match(clip,token);return;}throw gcnew InvalidOperationException("The transcript recording no longer exists.");}
        else if(job_=="audio") model->AddAudio(paths_,token);
        else if(job_=="preview" || job_=="listen" || job_=="load")
        {
            // Check cached recognition against the copied recording before attaching generated curves.
            for each(auto clip in model->Manifest->Clips) if(clip->Id==selectedId_)
            {
                if(job_=="preview") { model->Match(clip,token); if(!model->AnimationCurrent(clip)) throw gcnew InvalidOperationException("Create animation again for the selected character before previewing."); }
            }
            for each(auto clip in model->Manifest->Clips)if(clip->Id==selectedId_){e->Result=Application::ProjectLoader::LoadClip(model,clip,token);return;}
            throw gcnew InvalidOperationException("The selected recording no longer exists.");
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
                if(clip->Id==selectedId_) { e->Result=Application::ProjectLoader::LoadClip(model,clip,token); break; }
        }
    }
    void ProductionWorkflowControl::Completed(Object^,RunWorkerCompletedEventArgs^ e)
    {
        if(closing_){completedModel_=nullptr;previewDocument_=nullptr;delete worker_;delete cancellation_;return;}
        navigation_->Enabled=true; assets_->Enabled=true;queue_->Enabled=true; progress_->Visible=false;
        try
        {
            if(job_=="transcript")
            {
                if(e->Error!=nullptr){transcript_->Enabled=true;saveTranscript_->Enabled=true;actions_->Enabled=true;character_->Enabled=production_!=nullptr;if(generateButton_!=nullptr)generateButton_->Enabled=true;throw e->Error;}
                transcriptDirty_=false;session_->Pause();session_->SetMatches(safe_cast<DialogueAudioMatchReport^>(e->Result));RefreshQueue();state_->Text="Transcript timings saved. Create animation to update generated curves; manual tracks are preserved.";return;
            }
            if(completedModel_!=nullptr)production_=completedModel_;completedModel_=nullptr;RefreshQueue();
            if(e->Error!=nullptr) { UpdatePipeline(e->Error->Message,true); output_->AppendText(e->Error->ToString()+Environment::NewLine); state_->Text=dynamic_cast<OperationCanceledException^>(e->Error)!=nullptr?"Cancelled. Completed stages were kept; continue whenever ready.":e->Error->Message; return; }
            if(job_=="preview" || job_=="listen" || job_=="load" || job_=="generate")
            {
                cancellation_->Token.ThrowIfCancellationRequested();
                if(session_->Project!=previewDocument_ || session_->EditRevision!=previewRevision_ || session_->FilePath!=previewSessionFile_) throw gcnew InvalidOperationException("The editor changed while audio was loading. Your edits were kept; load the recording again when ready.");
                auto prepared=safe_cast<Application::PreparedDocument^>(e->Result);session_->Install(prepared);
                audioClipId_=selectedId_;followedAudio_=prepared->Audio;waveform_->ResetView();
                if(job_=="preview") { state_->Text="Opening OdysseyDNA. Audio starts when the head is ready."; PreviewRequested(this,EventArgs::Empty); }
                else if(job_=="generate") { tabs_->SelectedIndex=3; state_->Text="Animation created and loaded. Play it here or choose Open OdysseyDNA."; }
                else if(job_=="load"){session_->Stop();state_->Text="Recording and saved animation loaded. Ready to edit or play.";} else { state_->Text="Listen and correct the transcript before alignment."; session_->PlayPause(); }
            }
            else state_->Text=job_=="match"?"Matched recordings. Review the spoken transcript, then create animation.":job_=="generate"?"Animation saved. Select a recording and preview it with sound.":"Saved. Continue with the next step.";
            if(job_=="script")ShowScreenplay();
            if(job_=="match")tabs_->SelectedIndex=1;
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
        finally {if(!worker_->IsBusy){completedModel_=nullptr;previewDocument_=nullptr;paths_=nullptr;}}
    }
    void ProductionWorkflowControl::RefreshQueue()
    {
        refreshing_=true;
        try
        {
            character_->Enabled=production_!=nullptr;
            queue_->Rows->Clear();
            if(production_!=nullptr) for each(auto clip in production_->Manifest->Clips)
            { int row=queue_->Rows->Add(clip->Name,"Checking saved resources…"); queue_->Rows[row]->Tag=clip; if(clip->Id==selectedId_) queue_->CurrentCell=queue_->Rows[row]->Cells[0]; }
            if(queue_->CurrentCell==nullptr&&queue_->Rows->Count>0)queue_->CurrentCell=queue_->Rows[0]->Cells[0];
            actions_->Enabled=true;
            if(production_!=nullptr)
            {
                heading_->Text=Path::GetFileName(production_->DirectoryPath);
            }
            else { screenplay_=nullptr; heading_->Text="Speech animation workspace"; script_->LoadScreenplay("Add a screenplay and recording to begin."); output_->Clear(); }
            for each(Control^ button in actions_->Controls)
            {
                String^ command=safe_cast<String^>(button->Tag);
                button->Enabled=command=="script"?true:command=="audio"?production_!=nullptr:production_!=nullptr && production_->Manifest->Clips->Count>0;
                if(command=="match" || command=="generate" || command=="preview" || command=="export") button->Enabled=button->Enabled && character_->SelectedIndex>0;
            }
        }
        finally { refreshing_=false; }
        SelectClip(this,EventArgs::Empty);
        RefreshAssets();WorkspaceChanged(this,EventArgs::Empty);
    }
    void ProductionWorkflowControl::CharacterChanged(Object^,EventArgs^)
    {
        if(refreshing_ || production_==nullptr || IsBusy) return;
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
    void ProductionWorkflowControl::SelectClip(Object^,EventArgs^){if(refreshing_)return;try{if(transcriptDirty_)SavePendingEdits();transcript_->Enabled=false;saveTranscript_->Enabled=false;auto clip=Selected();selectedId_=clip==nullptr?nullptr:clip->Id;activeMatch_=-2;++catalogVersion_;if(production_==nullptr){screenplay_=nullptr;matches_->DataSource=nullptr;transcript_->DataSource=nullptr;character_->Items->Clear();character_->Items->Add("Choose a screenplay character...");character_->SelectedIndex=0;RefreshAssets();return;}catalogPending_=gcnew array<Object^>{catalogVersion_,Path::Combine(production_->DirectoryPath,"production.json"),selectedId_,tabs_->SelectedIndex,gcnew array<Color>{OdysseyThemeManager::Palette->Text,OdysseyThemeManager::Palette->Accent,OdysseyThemeManager::Palette->Muted}};if(!catalogWorker_->IsBusy){auto next=catalogPending_;catalogPending_=nullptr;OdysseyUiDispatcher::StartWorker(catalogWorker_,next);}}catch(Exception^ error){state_->Text=error->Message;}}
    void ProductionWorkflowControl::ReadCatalog(Object^,DoWorkEventArgs^ e){auto input=safe_cast<array<Object^>^>(e->Argument);auto model=Application::ProductionWorkflow::Open(safe_cast<String^>(input[1]));String^ path=Path::Combine(model->DirectoryPath,"screenplay.json");auto script=File::Exists(path)?DialogueProjectSerializer::Load(path):nullptr;path=Path::Combine(model->DirectoryPath,"processing.log");String^ log=RecentLog(path);auto stages=gcnew Dictionary<String^,String^>();auto kinds=gcnew Dictionary<String^,int>();DialogueAudioMatchReport^ report=nullptr;ForcedAlignmentResult^ alignment=nullptr;bool legacy=false;for each(auto clip in model->Manifest->Clips){stages[clip->Id]=model->Stage(clip);kinds[clip->Id]=(File::Exists(model->ClipPath(clip,"recording.json"))?1:0)|(File::Exists(model->ClipPath(clip,"curves.csv"))?2:0);if(clip->Id!=safe_cast<String^>(input[2]))continue;path=model->ClipPath(clip,"matches.json");if(File::Exists(path))report=DialogueAudioMatchReport::FromJson(PerformanceResourceSerializer::ReadFile(path));path=model->ClipPath(clip,"alignment.json");if(File::Exists(path)&&!File::Exists(model->ClipPath(clip,"alignment-stale.txt")))alignment=ForcedAlignmentResult::FromJson(PerformanceResourceSerializer::ReadFile(path));legacy=File::Exists(model->ClipPath(clip,"source.lip"));}auto formatted=ScreenplayReadingControl::Prepare(script==nullptr?"Add a Word document, text or Fountain screenplay.":script->Screenplay,safe_cast<array<Color>^>(input[4]));if(script!=nullptr)ScreenplayReadingControl::PrepareDialogue(formatted,script->Lines);e->Result=gcnew array<Object^>{input,script,log,stages,report,alignment,legacy,formatted,kinds};}
    void ProductionWorkflowControl::CatalogReady(Object^,RunWorkerCompletedEventArgs^ e){if(closing_){delete catalogWorker_;return;}try{if(e->Error!=nullptr)throw e->Error;auto result=safe_cast<array<Object^>^>(e->Result);auto input=safe_cast<array<Object^>^>(result[0]);if(safe_cast<int>(input[0])==catalogVersion_){refreshing_=true;screenplay_=safe_cast<Odyssey::Classes::Systems::Dialogue::Script::DialogueProject^>(result[1]);script_->Install(safe_cast<PreparedScreenplay^>(result[7]));output_->Text=safe_cast<String^>(result[2]);assetKinds_=safe_cast<Dictionary<String^,int>^>(result[8]);auto stages=safe_cast<Dictionary<String^,String^>^>(result[3]);for each(DataGridViewRow^ row in queue_->Rows){auto clip=safe_cast<Application::ProductionClip^>(row->Tag);if(stages->ContainsKey(clip->Id))row->Cells[1]->Value=stages[clip->Id];}auto names=gcnew SortedSet<String^>(StringComparer::OrdinalIgnoreCase);if(screenplay_!=nullptr)for each(auto line in screenplay_->Lines)if(!String::IsNullOrWhiteSpace(line->Character))names->Add(line->Character);character_->Items->Clear();character_->Items->Add("Choose a screenplay character...");character_->SelectedIndex=0;for each(String^ name in names){int index=character_->Items->Add(name);if(String::Equals(name,production_->Manifest->Character,StringComparison::OrdinalIgnoreCase))character_->SelectedIndex=index;}character_->Enabled=names->Count>0&&!IsBusy;transcript_->Enabled=!IsBusy;auto report=dynamic_cast<DialogueAudioMatchReport^>(result[4]);auto aligned=dynamic_cast<ForcedAlignmentResult^>(result[5]);matches_->DataSource=report==nullptr?nullptr:report->Matches;transcript_->DataSource=report==nullptr?nullptr:report->Recognition->Words;transcript_->Tag=report==nullptr?nullptr:report->Recognition;transcript_->ReadOnly=false;transcript_->Columns["Text"]->ReadOnly=false;transcriptDirty_=false;saveTranscript_->Enabled=report!=nullptr&&!IsBusy;if(report!=nullptr){int review=0;for each(auto match in report->Matches)if(match->NeedsReview)++review;detail_->Text=String::Format("{0} matched lines · {1:P1} word coverage · {2} reviews",report->Matches->Count,report->RecordingCoverage,review);}else detail_->Text=safe_cast<bool>(result[6])?"Original LIP mouth poses. Create animation to retarget.":"Match this recording to find its screenplay dialogue.";if(aligned!=nullptr){transcript_->DataSource=aligned->Words->Words;transcript_->Tag=aligned->Words;transcript_->Columns["Text"]->ReadOnly=true;saveTranscript_->Enabled=!IsBusy;detail_->Text=String::Format("Aligned: {0} words · {1} phonemes. Pronunciation review: {2}",aligned->Words->Words->Count,aligned->Phonemes->Items->Count,String::Join(", ",aligned->ReviewWords));}refreshing_=false;RefreshAssets();activeMatch_=-2;PositionChanged(nullptr,EventArgs::Empty);}}catch(Exception^ error){state_->Text=error->Message;outputView_->Write("Error",error->Message);}finally{refreshing_=false;if(catalogPending_!=nullptr){auto next=catalogPending_;catalogPending_=nullptr;OdysseyUiDispatcher::StartWorker(catalogWorker_,next);}}}
    void ProductionWorkflowControl::EditTranscript(Object^,DataGridViewCellEventArgs^) { if(!refreshing_ && !transcript_->ReadOnly) transcriptDirty_=true; }
    void ProductionWorkflowControl::SaveTranscript()
    {
        if(!transcript_->EndEdit())throw gcnew InvalidOperationException("Correct the highlighted transcript timing first.");if(!transcriptDirty_) return;
        Application::ProductionClip^ clip=nullptr; for each(auto candidate in production_->Manifest->Clips) if(candidate->Id==selectedId_) clip=candidate;
        if(clip==nullptr) throw gcnew InvalidOperationException("No transcript selected.");
        auto words=safe_cast<WordRecognitionResult^>(transcript_->Tag);words->Validate();auto codec=gcnew System::Web::Script::Serialization::JavaScriptSerializer();codec->MaxJsonLength=16000000;
        Start("transcript",gcnew array<String^>{codec->Serialize(words),clip->Id});state_->Text="Saving transcript timings…";
    }
    void ProductionWorkflowControl::ValidateTranscriptCell(Object^,DataGridViewCellValidatingEventArgs^ e)
    {
        if(refreshing_||e->RowIndex<0||transcript_->ReadOnly)return;auto row=transcript_->Rows[e->RowIndex];row->ErrorText="";String^ column=transcript_->Columns[e->ColumnIndex]->DataPropertyName;
        if(column!="Start"&&column!="End")return;double value;auto words=dynamic_cast<WordRecognitionResult^>(transcript_->Tag);if(words==nullptr)return;
        auto word=safe_cast<RecognizedWord^>(row->DataBoundItem);int index=words->Words->IndexOf(word);
        if(!Double::TryParse(Convert::ToString(e->FormattedValue),System::Globalization::NumberStyles::Float,System::Globalization::CultureInfo::CurrentCulture,value)||Double::IsNaN(value)||Double::IsInfinity(value)||value<0||value>words->Duration||
            (column=="Start"&&(value>=word->End||(index>0&&value<words->Words[index-1]->End)))||
            (column=="End"&&(value<=word->Start||(index+1<words->Words->Count&&value>words->Words[index+1]->Start))))
        {e->Cancel=true;row->ErrorText="Enter seconds within the recording, with Start < End and no overlap with neighboring words.";state_->Text=row->ErrorText;}
    }
    void ProductionWorkflowControl::SeekMatch(Object^ sender,DataGridViewCellEventArgs^ e)
    {if(e->RowIndex<0||Selected()==nullptr||audioClipId_!=Selected()->Id)return;auto grid=safe_cast<DataGridView^>(sender);auto match=dynamic_cast<DialogueAudioMatch^>(safe_cast<OdysseyDataGrid^>(grid)->RowItem(e->RowIndex));if(match!=nullptr)session_->Seek(match->Start);else{auto row=dynamic_cast<ScreenplayRow^>(safe_cast<OdysseyDataGrid^>(grid)->RowItem(e->RowIndex));if(row!=nullptr&&row->Start.HasValue)session_->Seek(row->Start.Value);}}
    void ProductionWorkflowControl::PositionChanged(Object^,EventArgs^)
    {
        if(generateButton_!=nullptr)generateButton_->Enabled=CanCommand("generate");
        time_->Text=session_->Audio==nullptr?"No recording loaded":String::Format("{0}   {1:F2} / {2:F2} s",session_->IsPlaying?"Playing":session_->Position==0?"Ready":"Paused",session_->Position,session_->Duration);
        if(refreshing_ || followDialogue_==nullptr || !followDialogue_->Checked) return;
        int index=-1;
        if(Selected()!=nullptr && audioClipId_==Selected()->Id && followedAudio_!=nullptr && Object::ReferenceEquals(followedAudio_,session_->Audio))
            for(int row=0;row<matches_->Rows->Count;++row)
            {
                auto match=dynamic_cast<DialogueAudioMatch^>(matches_->Rows[row]->DataBoundItem);
                if(match!=nullptr && session_->Position>=match->Start && session_->Position<match->End) { index=row; break; }
            }
        if(index==activeMatch_) return;
        activeMatch_=index;
        if(matches_->Visible)matches_->ClearSelection();
        if(index<0) { if(matches_->Visible)matches_->CurrentCell=nullptr; script_->HighlightDialogue(nullptr); return; }
        auto row=matches_->Rows[index];
        if(matches_->Visible){matches_->CurrentCell=row->Cells[0];row->Selected=true;if(matches_->Height>matches_->ColumnHeadersHeight+48)matches_->FirstDisplayedScrollingRowIndex=Math::Max(0,index-2);}
        String^ id=safe_cast<DialogueAudioMatch^>(row->DataBoundItem)->DialogueId;script_->HighlightDialogue(id);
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
        if(Width<900 || Height<400 || matches_->Width<260) throw gcnew InvalidOperationException("Production layout is clipped.");
        int originalTab=tabs_->SelectedIndex;
        tabs_->SelectedIndex=1;PerformLayout();
        if(tabs_->TabPages[1]->Padding.Left!=2||tabs_->TabPages[1]->Padding.Top!=2)throw gcnew InvalidOperationException("Matched lines must retain the two-pixel inset.");
        auto matchedImage=gcnew Bitmap(Width,Height);try{DrawToBitmap(matchedImage,Rectangle(0,0,Width,Height));matchedImage->Save(Path::Combine(directory,"matched-lines-padding.png"));}finally{delete matchedImage;}

        tabs_->SelectedIndex=3;
        if(animationModes_->Parent!=tabs_->TabPages[3]||!dock_->Documents->Panel2Collapsed)throw gcnew InvalidOperationException("Animation must open the real authoring workspace.");
        tabs_->SelectedIndex=0;
        if(animationModes_->Parent!=dock_->Documents->Panel2)throw gcnew InvalidOperationException("Leaving Animation did not restore the shared editor.");
        if(dock_->DockingEnabled)throw gcnew InvalidOperationException("Guided docking must remain disabled.");
        dock_->FloatPanel("preview");if(dock_->Panels["preview"]->Floating!=nullptr)throw gcnew InvalidOperationException("Disabled docking allowed a floating window.");
        if(tabs_->TabPages[0]->Controls->Count!=1 || tabs_->TabPages[0]->Controls[0]!=script_)
            throw gcnew InvalidOperationException("The original screenplay reader must be the first Screenplay view.");
        ShowScreenplay();
        SelectClip(nullptr,EventArgs::Empty); // A saved-resource refresh must preserve the reader.
        dock_->PersistenceEnabled=false;auto catalogWait=System::Diagnostics::Stopwatch::StartNew();while((catalogWorker_->IsBusy||catalogPending_!=nullptr)&&catalogWait->Elapsed.TotalSeconds<10){System::Windows::Forms::Application::DoEvents();System::Threading::Thread::Sleep(5);}
        if(catalogWorker_->IsBusy || catalogPending_!=nullptr || tabs_->SelectedIndex!=0 || !script_->Visible)
            throw gcnew InvalidOperationException("Catalog refresh hid the screenplay reader.");
        double originalPosition=session_->Position;
        if(transcript_->Rows->Count>0&&(transcript_->ReadOnly||transcript_->Columns["Start"]->ReadOnly||transcript_->Columns["End"]->ReadOnly||!saveTranscript_->Enabled))throw gcnew InvalidOperationException("Transcript timings must remain editable after alignment.");
        int followed=0;
        for(int row=0;row<matches_->Rows->Count;++row)
        {
            auto match=safe_cast<DialogueAudioMatch^>(matches_->Rows[row]->DataBoundItem);
            session_->Seek((match->Start+match->End)/2);
            if((matches_->Visible&&(matches_->CurrentRow==nullptr || matches_->CurrentRow->Index!=row)) || script_->SelectionLength==0)
                throw gcnew InvalidOperationException(String::Format("Playback did not follow dialogue {0}; row={1}, current={2}, active={3}, selection={4}, status={5}",match->DialogueId,row,matches_->CurrentRow==nullptr?-1:matches_->CurrentRow->Index,activeMatch_,script_->SelectionLength,state_->Text));
            String^ shown=System::Text::RegularExpressions::Regex::Replace(System::Text::RegularExpressions::Regex::Replace(script_->SelectedText,"\\[([^\\]\\r\\n]{1,160})\\]",""),"[ \\t]{2,}"," ")->Trim();
            if(shown!=match->Text) throw gcnew InvalidOperationException(String::Format("Reader mismatch: expected={0}; shown={1}; refreshing={2}; follow={3}; active={4}; position={5}; selected={6}; audioClip={7}",match->Text,shown,refreshing_,followDialogue_->Checked,activeMatch_,session_->Position,selectedId_,audioClipId_));
            auto paragraphPosition=script_->GetPositionFromCharIndex(script_->SelectionStart);
            if(paragraphPosition.Y < -script_->Font->Height || paragraphPosition.Y >= script_->ClientSize.Height)
                throw gcnew InvalidOperationException("The screenplay reader did not scroll the active paragraph into view.");
            auto paragraphEnd=script_->GetPositionFromCharIndex(script_->SelectionStart+script_->SelectionLength-1);
            if(Math::Abs((paragraphPosition.Y+paragraphEnd.Y+script_->Font->Height)/2-script_->ClientSize.Height/2)>script_->Font->Height*2)
                throw gcnew InvalidOperationException(String::Format("Spoken paragraph is not centered: row={0}, top={1}, bottom={2}, viewport={3}.",row,paragraphPosition.Y,paragraphEnd.Y,script_->ClientSize.Height));
            ++followed;
        }
        session_->Seek(0);
        if(matches_->Rows->Count>0 && safe_cast<DialogueAudioMatch^>(matches_->Rows[0]->DataBoundItem)->Start>0 && script_->SelectionLength!=0)
            throw gcnew InvalidOperationException("A dialogue stayed highlighted during the opening silence.");
        session_->Seek(originalPosition);
        File::WriteAllText(Path::Combine(directory,"playback-follow.txt"),String::Format("PASS: {0} matched dialogue rows and visible screenplay paragraphs followed playback; reader remains visible after catalog refresh; opening silence and backward seek verified.",followed));
        auto bitmap=gcnew Bitmap(Width,Height); try { DrawToBitmap(bitmap,Rectangle(0,0,Width,Height)); bitmap->Save(Path::Combine(directory,"production-workflow.png")); int tab=tabs_->SelectedIndex; tabs_->SelectedIndex=0; DrawToBitmap(bitmap,Rectangle(0,0,Width,Height)); bitmap->Save(Path::Combine(directory,"screenplay-reading.png")); int scene=script_->Find("SCENE 003"); if(scene>=0) { script_->Select(scene,0); script_->ScrollToCaret(); DrawToBitmap(bitmap,Rectangle(0,0,Width,Height)); bitmap->Save(Path::Combine(directory,"screenplay-scene.png")); } tabs_->SelectedIndex=tab; } finally { delete bitmap; }
        tabs_->SelectedIndex=originalTab;
    }

    void ProductionWorkflowControl::ExecuteCommand(String^ command){auto button=gcnew Button();button->Tag=command;try{Command(button,EventArgs::Empty);}finally{delete button;}}
    bool ProductionWorkflowControl::CanCommand(String^ command){if(IsBusy||projectLoading_)return command=="cancel";if(command=="new"||command=="open"||command=="script"||command=="advanced")return true;if(command=="audio"||command=="timing")return production_!=nullptr;if(command=="play"||command=="pause"||command=="stop")return session_->Audio!=nullptr;if(command=="listen"||command=="lip")return production_!=nullptr&&Selected()!=nullptr;return production_!=nullptr&&Selected()!=nullptr&&character_->SelectedIndex>0;}
    void ProductionWorkflowControl::BuildProfessionalShell(){
        Controls->Remove(legacyLayout_);auto root=gcnew TableLayoutPanel();root->Dock=DockStyle::Fill;root->ColumnCount=1;root->RowCount=2;root->RowStyles->Add(gcnew RowStyle(SizeType::Percent,100));root->Padding=System::Windows::Forms::Padding(6,6,6,0);root->RowStyles->Add(gcnew RowStyle(SizeType::Absolute,72));Controls->Add(root);
        auto documents=tabs_;for each(TabPage^ page in tabs_->TabPages)page->Padding=System::Windows::Forms::Padding(2);tabs_->TabPages[0]->Controls->Clear();tabs_->TabPages[0]->Controls->Add(script_);
        graph_->UseWorkspaceTabs();animationModes_=gcnew OdysseyTabControl();for each(String^ name in gcnew array<String^>{"Dope Sheet","Curve Editor","Phonemes","Visemes","FDS Controls","Overlay","Timeline"})animationModes_->TabPages->Add(gcnew TabPage(name));animationModes_->TabPages[1]->Controls->Add(graph_);animationModes_->SelectedIndex=1;animationModes_->TabPages[2]->Controls->Add(gcnew TimelineControl(session_,"Phonemes",false));animationModes_->TabPages[3]->Controls->Add(gcnew TimelineControl(session_,"Visemes",false));animationModes_->TabPages[6]->Controls->Add(gcnew TimelineControl(session_,"Timeline / M: marker",true));animationModes_->SelectedIndexChanged+=gcnew EventHandler(this,&ProductionWorkflowControl::AnimationMode);auto returned=gcnew TabPage("Unreal return");feedback_=gcnew UnrealFeedbackControl();returned->Controls->Add(feedback_);animationModes_->TabPages->Add(returned);
        tabs_->SelectedIndexChanged+=gcnew EventHandler(this,&ProductionWorkflowControl::DocumentTabChanged);
        outputView_=gcnew OdysseyOutputView();outputView_->SetCompact();outputDocument_=gcnew OdysseyOutputView();tabs_->TabPages[4]->Controls->Clear();tabs_->TabPages[4]->Controls->Add(outputDocument_);output_->TextChanged+=gcnew EventHandler(this,&ProductionWorkflowControl::OutputChanged);
        dock_=gcnew OdysseyDockManager(documents,animationModes_);dock_->DockingEnabled=false;root->Controls->Add(dock_,0,0);
        auto project=gcnew Panel();project->Dock=DockStyle::Fill;assets_=gcnew OdysseyTreeView();assets_->AfterSelect+=gcnew TreeViewEventHandler(this,&ProductionWorkflowControl::AssetSelected);assets_->NodeMouseDoubleClick+=gcnew TreeNodeMouseClickEventHandler(this,&ProductionWorkflowControl::AssetActivated);assets_->AllowDrop=true;assets_->DragEnter+=gcnew DragEventHandler(this,&ProductionWorkflowControl::DragAsset);assets_->DragDrop+=gcnew DragEventHandler(this,&ProductionWorkflowControl::DropAsset);auto assetMenu=gcnew System::Windows::Forms::ContextMenuStrip();assetMenu->Renderer=gcnew OdysseyFlatRenderer();for each(String^ command in gcnew array<String^>{"Open asset","Add script","Add audio","Expand all","Collapse all"}){auto item=gcnew ToolStripMenuItem(command);item->Click+=gcnew EventHandler(this,&ProductionWorkflowControl::AssetMenu);assetMenu->Items->Add(item);}assets_->ContextMenuStrip=assetMenu;project->Controls->Add(assets_);queue_->Visible=false;dock_->AddPanel("project","Project Explorer",project,"Left");pipeline_=gcnew OdysseyPipeline();pipelineWorker_=gcnew BackgroundWorker();pipelineWorker_->DoWork+=gcnew DoWorkEventHandler(this,&ProductionWorkflowControl::ReadPipeline);pipelineWorker_->RunWorkerCompleted+=gcnew RunWorkerCompletedEventHandler(this,&ProductionWorkflowControl::PipelineReady);auto pipelineHost=gcnew Panel();pipelineHost->Dock=DockStyle::Fill;pipelineHost->Padding=System::Windows::Forms::Padding(6);pipeline_->Dock=DockStyle::Fill;pipelineHost->Controls->Add(pipeline_);auto generate=gcnew OdysseyButton();generateButton_=generate;generate->Enabled=false;generate->Dock=DockStyle::Bottom;generate->Height=32;generate->Text="Generate Lip Sync";generate->Primary=true;generate->Image=OdysseyIconRegistry::Get("inverse:play",20);generate->Tag="generate";generate->Click+=gcnew EventHandler(this,&ProductionWorkflowControl::Command);pipelineHost->Controls->Add(generate);dock_->AddPanel("pipeline","Generation Pipeline",pipelineHost,"LowerLeft");dock_->AddPanel("output","Output",outputView_,"BottomLeft");dock_->ShowPanel("pipeline");
        auto viewport=gcnew Panel();viewport->Dock=DockStyle::Fill;viewport->Controls->Add(face_);auto viewportBar=gcnew OdysseyToolBar();viewportBar->Dock=DockStyle::Top;for each(String^ name in gcnew array<String^>{"Points","Topology","Overlays","Reset","Maximize","OdysseyDNA"}){auto b=gcnew ToolStripButton(name);b->Tag=name;b->DisplayStyle=ToolStripItemDisplayStyle::Image;b->Image=OdysseyIconRegistry::Get(name,16);b->AutoSize=false;b->Size=Drawing::Size(28,24);b->Checked=name=="Points"||name=="Topology"||name=="Overlays";b->ToolTipText=name=="OdysseyDNA"?"Open actual shaded / wireframe MetaHuman geometry in Unreal":name;b->Click+=gcnew EventHandler(this,&ProductionWorkflowControl::ViewportCommand);viewportBar->Items->Add(b);}viewport->Controls->Add(viewportBar);dock_->AddPanel("preview","Character Preview",viewport,"Right");
        auto properties=gcnew Panel();properties->Dock=DockStyle::Fill;properties->Padding=System::Windows::Forms::Padding(2);facialSetup_=gcnew FacialSetupControl(session_);facialSetup_->StatusChanged+=gcnew System::Action<String^>(this,&ProductionWorkflowControl::SetPreviewStatus);facialSetup_->GenerationChanged+=gcnew EventHandler(this,&ProductionWorkflowControl::GenerationEdited);facialSetup_->Command+=gcnew System::Action<String^>(this,&ProductionWorkflowControl::ForwardSetupCommand);properties->Controls->Add(facialSetup_);characterPanel_->Dock=DockStyle::Top;properties->Controls->Add(characterPanel_);dock_->AddPanel("inspector","Facial Setup",properties,"LowerRight");
        auto timeline=gcnew TableLayoutPanel();timeline->Dock=DockStyle::Fill;timeline->Padding=System::Windows::Forms::Padding(2);timeline->ColumnCount=2;timeline->RowCount=1;timeline->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Absolute,750));timeline->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Percent,100));waveform_->Compact=true;waveform_->MinimumSize=Drawing::Size(80,32);waveform_->Dock=DockStyle::Fill;timeline->Controls->Add(waveform_,1,0);tips_=gcnew ToolTip();auto transport=gcnew FlowLayoutPanel();transport->Dock=DockStyle::Fill;transport->WrapContents=false;transport->Padding=System::Windows::Forms::Padding(0,10,0,0);
        for each(String^ name in gcnew array<String^>{"listen","start","previousDialogue","play","pause","stop","nextDialogue","loop","subtitles","zoomOut","zoomIn","fit","follow","cancel"}){auto b=gcnew OdysseyButton();b->Width=28;b->Height=28;b->Primary=name=="play";b->Margin=System::Windows::Forms::Padding(0,0,4,0);b->Image=OdysseyIconRegistry::Get(name=="play"?"inverse:play":name,20);b->Tag=name;b->AccessibleName=name;tips_->SetToolTip(b,name=="previousDialogue"?"Previous dialogue":name=="nextDialogue"?"Next dialogue":name=="start"?"Return to beginning":name=="listen"?"Load selected recording":name=="subtitles"?"Subtitles (linked with OdysseyDNA)":name=="loop"?"Loop playback":name=="follow"?"Follow dialogue":name=="cancel"?"Cancel (operation)":name=="zoomIn"?"Zoom in":name=="zoomOut"?"Zoom out":name=="fit"?"Fit timeline":name);if(name=="loop")loopButton_=b;if(name=="subtitles")subtitleButton_=b;if(name=="follow")followButton_=b;if(name=="cancel")cancelButton_=b;b->Click+=gcnew EventHandler(this,&ProductionWorkflowControl::ViewportCommand);transport->Controls->Add(b);}
        speed_=gcnew ComboBox();speed_->DropDownStyle=ComboBoxStyle::DropDownList;speed_->Width=64;speed_->Items->AddRange(gcnew array<String^>{"0.25×","0.5×","0.75×","1×","1.25×","1.5×","2×"});speed_->SelectedIndex=3;speed_->SelectedIndexChanged+=gcnew EventHandler(this,&ProductionWorkflowControl::SpeedChanged);tips_->SetToolTip(speed_,"Playback speed");transport->Controls->Add(speed_);time_->AutoSize=false;time_->Width=178;time_->Height=28;time_->Margin=System::Windows::Forms::Padding(0);time_->TextAlign=ContentAlignment::MiddleCenter;transport->Controls->Add(time_);timeline->Controls->Add(transport,0,0);root->Controls->Add(timeline,0,1);
        detail_->Visible=false;state_->Visible=false;OdysseyThemeManager::Apply(this);dock_->SetLayout("Default");
    }
    void ProductionWorkflowControl::AnimationMode(Object^,EventArgs^){int index=animationModes_->SelectedIndex;if(index==0||index==1||index==4||index==5){animationModes_->TabPages[index]->Controls->Add(graph_);graph_->SetView(index==0,index==5,index==4?"CTRL_expressions_":"");}}
    void ProductionWorkflowControl::ShowScreenplay(){tabs_->SelectedIndex=0;dock_->Documents->Panel1Collapsed=false;}
    void ProductionWorkflowControl::ShowAnimation(){tabs_->SelectedIndex=3;dock_->Documents->Panel1Collapsed=false;}
    void ProductionWorkflowControl::DocumentTabChanged(Object^,EventArgs^)
    {
        if(dock_==nullptr)return;auto workspace=dock_->Documents;workspace->Panel1Collapsed=false;
        if(tabs_->SelectedIndex==3){if(!animationExpanded_)previousAnimationCollapsed_=workspace->Panel2Collapsed;animationExpanded_=true;tabs_->TabPages[3]->Controls->Add(animationModes_);workspace->Panel2Collapsed=true;}
        else if(animationExpanded_){animationExpanded_=false;workspace->Panel2->Controls->Add(animationModes_);workspace->Panel2Collapsed=previousAnimationCollapsed_;}
        activeMatch_=-2;PositionChanged(this,EventArgs::Empty);
    }
    void ProductionWorkflowControl::SetWorkspace(String^ name){dock_->SetLayout(name);if(name=="Phonetic Analysis")animationModes_->SelectedIndex=2;if(name=="Screenplay Editing")ShowScreenplay();if(name=="Unreal Engine Export")tabs_->SelectedIndex=4;DocumentTabChanged(nullptr,EventArgs::Empty);}
    void ProductionWorkflowControl::TogglePanel(String^ id){dock_->TogglePanel(id);}
    void ProductionWorkflowControl::SaveLayout(){dock_->SaveLayout();}
    void ProductionWorkflowControl::RestoreLayout(){dock_->RestoreLayout();}
    void ProductionWorkflowControl::OutputChanged(Object^,EventArgs^){if(outputView_!=nullptr){outputView_->LoadLog(output_->Text);outputDocument_->LoadLog(output_->Text);}}
    void ProductionWorkflowControl::ForwardSetupCommand(String^ command){EditorCommand(command);}
    void ProductionWorkflowControl::BuildInspector(){if(facialSetup_==nullptr)return;if(production_!=nullptr)facialSetup_->BindGeneration(production_->Manifest->FramesPerSecond,production_->Manifest->AnticipationSeconds,production_->Manifest->GenerationInterpolation,production_->Manifest->GenerationSettings);else facialSetup_->BindGeneration(session_->Project->FramesPerSecond,session_->Project->AnticipationSeconds,session_->Project->GenerationInterpolation,session_->Project->GenerationSettings);}
    void ProductionWorkflowControl::GenerationEdited(Object^,EventArgs^)
    {
        if(worker_->IsBusy){state_->Text="Wait for animation processing before changing generation settings.";BuildInspector();return;}
        auto next=gcnew Application::GenerationEditState();next->FramesPerSecond=facialSetup_->FrameRate;next->AnticipationSeconds=facialSetup_->LeadSeconds;next->Interpolation=facialSetup_->Interpolation;next->Settings=facialSetup_->GenerationSettings;QueueGeneration(next,true);
    }
    void ProductionWorkflowControl::QueueGeneration(Application::GenerationEditState^ settings,bool commit)
    {
        // Copy only these few values. Workers never read controls or the live project.
        generationPending_=gcnew array<Object^>{session_->Project,production_,WorkspacePath,settings->Copy(),commit};
        state_->Text="Saving generation settings…";
        if(!generationWorker_->IsBusy){generationActive_=generationPending_;generationPending_=nullptr;OdysseyUiDispatcher::StartWorker(generationWorker_,generationActive_);}
    }
    void ProductionWorkflowControl::WriteGeneration(Object^,DoWorkEventArgs^ e)
    {
        auto input=safe_cast<array<Object^>^>(e->Argument);auto next=safe_cast<Application::GenerationEditState^>(input[3]);next->Validate();
        auto path=safe_cast<String^>(input[2]);
        if(!String::IsNullOrEmpty(path)){
            auto model=Application::ProductionWorkflow::Open(path);model->Manifest->FramesPerSecond=next->FramesPerSecond;model->Manifest->AnticipationSeconds=next->AnticipationSeconds;model->Manifest->GenerationInterpolation=next->Interpolation;model->Manifest->GenerationSettings=next->Settings->Copy();model->Save();
        }
        e->Result=input;
    }
    void ProductionWorkflowControl::GenerationReady(Object^,RunWorkerCompletedEventArgs^ e)
    {
        if(closing_){delete generationWorker_;return;}
        auto input=generationActive_;generationActive_=nullptr;
        try{
            if(e->Error!=nullptr)throw e->Error;
            // A result can only update the workspace/document it was requested for.
            if(input[0]==session_->Project&&input[1]==production_){
                auto next=safe_cast<Application::GenerationEditState^>(input[3]);
                if(production_!=nullptr){production_->Manifest->FramesPerSecond=next->FramesPerSecond;production_->Manifest->AnticipationSeconds=next->AnticipationSeconds;production_->Manifest->GenerationInterpolation=next->Interpolation;production_->Manifest->GenerationSettings=next->Settings->Copy();}
                applyingGeneration_=true;try{if(safe_cast<bool>(input[4]))session_->CommitGenerationSettings(next);}finally{applyingGeneration_=false;}
                if(generationPending_==nullptr){BuildInspector();state_->Text="Generation settings saved. Create animation to apply source interpolation; manual layers are preserved.";UpdatePipeline(nullptr,false);}
            }
        }catch(Exception^ error){state_->Text="Generation settings could not be saved: "+error->Message;outputView_->Write("Error",state_->Text);if(generationPending_==nullptr)BuildInspector();}
        if(generationPending_!=nullptr){generationActive_=generationPending_;generationPending_=nullptr;OdysseyUiDispatcher::StartWorker(generationWorker_,generationActive_);}
    }
    void ProductionWorkflowControl::SessionGenerationChanged(Object^,EventArgs^)
    {
        if(applyingGeneration_||closing_)return;
        auto next=session_->CaptureGenerationSettings();
        if(production_!=nullptr){production_->Manifest->FramesPerSecond=next->FramesPerSecond;production_->Manifest->AnticipationSeconds=next->AnticipationSeconds;production_->Manifest->GenerationInterpolation=next->Interpolation;production_->Manifest->GenerationSettings=next->Settings->Copy();}
        facialSetup_->BindGeneration(next->FramesPerSecond,next->AnticipationSeconds,next->Interpolation,next->Settings);QueueGeneration(next,false);
    }
    void ProductionWorkflowControl::SessionChanged(Object^,EventArgs^){if(!generationWorker_->IsBusy&&generationPending_==nullptr)BuildInspector();}

    void ProductionWorkflowControl::RefreshTransport(bool busy,String^ operation){
        if(cancelButton_!=nullptr){cancelButton_->Enabled=busy||HasBackgroundWork;String^ text="Cancel ("+(busy?operation:OperationName)+")";if(tips_->GetToolTip(cancelButton_)!=text)tips_->SetToolTip(cancelButton_,text);}
        auto buttons=gcnew array<Button^>{subtitleButton_,followButton_,loopButton_};auto states=gcnew array<bool>{session_->ShowSubtitles,followDialogue_->Checked,session_->LoopPlayback};auto names=gcnew array<String^>{"subtitles","follow","loop"};
        for(int i=0;i<buttons->Length;++i){auto button=dynamic_cast<OdysseyButton^>(buttons[i]);if(button!=nullptr&&button->Primary!=states[i]){button->Primary=states[i];button->Image=OdysseyIconRegistry::Get((states[i]?"inverse:":"")+names[i],20);button->Invalidate();}}
    }
    void ProductionWorkflowControl::SpeedChanged(Object^,EventArgs^){try{array<double>^ rates=gcnew array<double>{.25,.5,.75,1,1.25,1.5,2};session_->PlaybackRate=rates[speed_->SelectedIndex];}catch(Exception^ e){state_->Text=e->Message;}}
    void ProductionWorkflowControl::ViewportCommand(Object^ sender,EventArgs^){String^ name;auto item=dynamic_cast<ToolStripItem^>(sender);name=item!=nullptr?safe_cast<String^>(item->Tag):safe_cast<String^>(safe_cast<Control^>(sender)->Tag);if(name=="cancel"){Cancel();EditorCommand("cancel");return;}if(projectLoading_)return;else if(name=="follow")followDialogue_->Checked=!followDialogue_->Checked;else if(name=="Points")face_->ShowBoneMap=!face_->ShowBoneMap;else if(name=="Topology")face_->ShowTopology=!face_->ShowTopology;else if(name=="Overlays")face_->ShowOverlays=!face_->ShowOverlays;else if(name=="Reset")face_->ResetCamera();else if(name=="Maximize")dock_->MaximizePanel("preview");else if(name=="OdysseyDNA")EditorCommand("metaHumanPreview");else if(name=="start")session_->Seek(0);else if(name=="previousDialogue"||name=="nextDialogue")session_->SeekDialogue(name=="nextDialogue");else if(name=="loop")session_->LoopPlayback=!session_->LoopPlayback;else if(name=="subtitles")session_->ShowSubtitles=!session_->ShowSubtitles;else if(name=="zoomIn")waveform_->ZoomBy(1.25);else if(name=="zoomOut")waveform_->ZoomBy(.8);else if(name=="fit")waveform_->ResetView();else ExecuteCommand(name);if(item!=nullptr){auto b=dynamic_cast<ToolStripButton^>(item);if(b!=nullptr)b->Checked=name=="Points"?face_->ShowBoneMap:name=="Topology"?face_->ShowTopology:name=="Overlays"?face_->ShowOverlays:false;}if(loopButton_!=nullptr){loopButton_->BackColor=session_->LoopPlayback?OdysseyThemeManager::Palette->Selected:OdysseyThemeManager::Palette->Panel;subtitleButton_->BackColor=session_->ShowSubtitles?OdysseyThemeManager::Palette->Selected:OdysseyThemeManager::Palette->Panel;}face_->Invalidate();}
    void ProductionWorkflowControl::RefreshAssets(){if(assets_==nullptr)return;assets_->BeginUpdate();assets_->Nodes->Clear();auto root=assets_->Nodes->Add(production_==nullptr?"Workspace":WorkspaceName);auto scripts=root->Nodes->Add("Screenplays");scripts->Tag="script";auto audio=root->Nodes->Add("Audio recordings");auto lines=root->Nodes->Add("Matched dialogue");lines->Tag="matches";auto animations=root->Nodes->Add("Animation assets");animations->Tag="animation";auto characters=root->Nodes->Add("Characters");auto profiles=root->Nodes->Add("Character profiles");auto exports=root->Nodes->Add("Exported resources");exports->Tag="output";if(production_!=nullptr){if(!String::IsNullOrEmpty(production_->Manifest->ScriptName))scripts->Nodes->Add(production_->Manifest->ScriptName)->Tag="screenplay";for each(auto clip in production_->Manifest->Clips){audio->Nodes->Add(clip->Name)->Tag=clip->Id;if(assetKinds_!=nullptr&&assetKinds_->ContainsKey(clip->Id)&&(assetKinds_[clip->Id]&1))animations->Nodes->Add(clip->Name)->Tag=clip->Id;if(assetKinds_!=nullptr&&assetKinds_->ContainsKey(clip->Id)&&(assetKinds_[clip->Id]&2))exports->Nodes->Add(clip->Name+" / curves.csv")->Tag=clip->Id;}if(character_->SelectedIndex>0)characters->Nodes->Add(character_->Text);if(session_->Project->Rig!=nullptr)profiles->Nodes->Add("Active rig mapping");}root->Expand();scripts->Expand();audio->Expand();assets_->EndUpdate();UpdatePipeline(nullptr,false);}
    void ProductionWorkflowControl::AssetSelected(Object^,TreeViewEventArgs^ e){if(refreshing_||IsBusy)return;auto id=dynamic_cast<String^>(e->Node->Tag);if(id==nullptr||id==selectedId_)return;for each(DataGridViewRow^ row in queue_->Rows){auto clip=dynamic_cast<Application::ProductionClip^>(row->Tag);if(clip!=nullptr&&clip->Id==id){queue_->CurrentCell=row->Cells[0];return;}}}
    void ProductionWorkflowControl::AssetActivated(Object^,TreeNodeMouseClickEventArgs^ e){if(IsBusy)return;auto id=dynamic_cast<String^>(e->Node->Tag);if(id=="script")ExecuteCommand("script");else if(id=="screenplay")ShowScreenplay();else if(id=="matches")tabs_->SelectedIndex=1;else if(id=="animation")ShowAnimation();else if(id=="output")tabs_->SelectedIndex=4;else if(id!=nullptr){for each(DataGridViewRow^ row in queue_->Rows){auto clip=dynamic_cast<Application::ProductionClip^>(row->Tag);if(clip!=nullptr&&clip->Id==id){queue_->CurrentCell=row->Cells[0];ExecuteCommand("listen");break;}}}}
    void ProductionWorkflowControl::AssetMenu(Object^ sender,EventArgs^){String^ action=safe_cast<ToolStripItem^>(sender)->Text;if(action=="Expand all")assets_->ExpandAll();else if(action=="Collapse all")assets_->CollapseAll();else if(action=="Add script")ExecuteCommand("script");else if(action=="Add audio")ExecuteCommand("audio");else if(assets_->SelectedNode!=nullptr)AssetActivated(nullptr,gcnew TreeNodeMouseClickEventArgs(assets_->SelectedNode,System::Windows::Forms::MouseButtons::Left,2,0,0));}
    void ProductionWorkflowControl::DragAsset(Object^,DragEventArgs^ e){if(!IsBusy&&e->Data->GetDataPresent(DataFormats::FileDrop))e->Effect=DragDropEffects::Copy;}
    void ProductionWorkflowControl::DropAsset(Object^,DragEventArgs^ e){try{if(IsBusy||production_==nullptr)return;auto files=safe_cast<array<String^>^>(e->Data->GetData(DataFormats::FileDrop));if(files->Length==0)return;String^ ext=Path::GetExtension(files[0])->ToLowerInvariant();if(ext==".wav"||ext==".mp3")Start("audio",files);else if(files->Length==1&&(ext==".docx"||ext==".txt"||ext==".fountain"))Start("script",files);}catch(Exception^ error){state_->Text=error->Message;outputView_->Write("Error",error->Message);}}
    void ProductionWorkflowControl::UpdatePipeline(String^ message,bool failed){if(pipeline_==nullptr)return;if(message!=nullptr){int stage=job_=="export"?5:job_=="generate"?2:0;if(message->IndexOf("Align",StringComparison::OrdinalIgnoreCase)>=0)stage=1;if(message->IndexOf("bake",StringComparison::OrdinalIgnoreCase)>=0)stage=3;if(failed){pipelineFailure_=message;pipelineFailedStage_=stage;}else pipelineFailure_=nullptr;pipeline_->SetStage(stage,failed?PipelineState::Failed:PipelineState::Processing,message);return;}auto clip=Selected();++pipelineVersion_;if(production_==nullptr||clip==nullptr){for(int i=0;i<6;++i)pipeline_->SetStage(i,PipelineState::Pending,"Select a recording");return;}pipelinePending_=gcnew array<Object^>{pipelineVersion_,Path::Combine(production_->DirectoryPath,"production.json"),clip->Id};if(!pipelineWorker_->IsBusy){auto input=pipelinePending_;pipelinePending_=nullptr;OdysseyUiDispatcher::StartWorker(pipelineWorker_,input);}}
    void ProductionWorkflowControl::ReadPipeline(Object^,DoWorkEventArgs^ e){auto input=safe_cast<array<Object^>^>(e->Argument);auto states=gcnew array<PipelineState>(6);auto details=gcnew array<String^>(6);for(int i=0;i<6;++i)details[i]="No saved result";auto model=Application::ProductionWorkflow::Open(safe_cast<String^>(input[1]));Application::ProductionClip^ clip=nullptr;for each(auto c in model->Manifest->Clips)if(c->Id==safe_cast<String^>(input[2]))clip=c;if(clip==nullptr)return;int stage=0;try{String^ path=model->ClipPath(clip,"matches.json");if(File::Exists(path)){auto report=DialogueAudioMatchReport::FromJson(PerformanceResourceSerializer::ReadFile(path));int review=0;for each(auto row in report->Matches)if(row->NeedsReview)++review;states[0]=review>0?PipelineState::Warning:report->Matches->Count>0?PipelineState::Completed:PipelineState::Warning;details[0]=String::Format("{0} matched lines; {1} need review",report->Matches->Count,review);}stage=1;path=model->ClipPath(clip,"alignment.json");if(File::Exists(path)){auto alignment=ForcedAlignmentResult::FromJson(PerformanceResourceSerializer::ReadFile(path));states[1]=alignment->ReviewWords->Count>0?PipelineState::Warning:PipelineState::Completed;details[1]=String::Format("{0} aligned phonemes; {1} pronunciation reviews",alignment->Phonemes->Items->Count,alignment->ReviewWords->Count);}stage=4;path=model->ClipPath(clip,"recording.json");if(File::Exists(path)){auto project=DialogueProjectSerializer::Load(path);bool curves=project->Lines->Count>0&&project->Lines[0]->Animation!=nullptr&&project->Lines[0]->Animation->Curves->Count>0;for(int i=2;i<=4;++i){states[i]=curves?PipelineState::Completed:PipelineState::Warning;details[i]=curves?"Saved animation passed SDK resource validation":"Recording contains no animation curves";}if(!model->AnimationCurrent(clip))for(int i=2;i<=4;++i){states[i]=PipelineState::Invalidated;details[i]="Source or selected character changed. Create animation again.";}}stage=5;if(File::Exists(model->ClipPath(clip,"curves.csv"))&&File::Exists(model->ClipPath(clip,"unreal-audio.wav"))){states[5]=PipelineState::Completed;details[5]="Unreal CurveTable CSV and PCM audio exported";}if(File::Exists(model->ClipPath(clip,"alignment-stale.txt")))for(int i=1;i<6;++i){states[i]=PipelineState::Invalidated;details[i]="Transcript changed; regenerate dependent resources";}}catch(Exception^ error){states[stage]=PipelineState::Failed;details[stage]=error->Message;}e->Result=gcnew array<Object^>{input[0],states,details};}
    void ProductionWorkflowControl::PipelineReady(Object^,RunWorkerCompletedEventArgs^ e){if(closing_){delete pipelineWorker_;return;}if(e->Error==nullptr&&e->Result!=nullptr){auto result=safe_cast<array<Object^>^>(e->Result);if(safe_cast<int>(result[0])==pipelineVersion_){auto states=safe_cast<array<PipelineState>^>(result[1]);auto details=safe_cast<array<String^>^>(result[2]);for(int i=0;i<6;++i)pipeline_->SetStage(i,states[i],details[i]);String^ summary=String::Join("|",details);if(summary!=pipelineSummary_){pipelineSummary_=summary;for(int i=0;i<6;++i)if(states[i]!=PipelineState::Pending)outputView_->Write(states[i]==PipelineState::Failed?"Error":states[i]==PipelineState::Warning||states[i]==PipelineState::Invalidated?"Warning":"Info",details[i]);}if(pipelineFailure_!=nullptr)pipeline_->SetStage(pipelineFailedStage_,PipelineState::Failed,pipelineFailure_);else if(IsBusy)UpdatePipeline(state_->Text,false);}}else if(e->Error!=nullptr)outputView_->Write("Error",e->Error->Message);if(pipelinePending_!=nullptr){auto next=pipelinePending_;pipelinePending_=nullptr;OdysseyUiDispatcher::StartWorker(pipelineWorker_,next);}}
}}
