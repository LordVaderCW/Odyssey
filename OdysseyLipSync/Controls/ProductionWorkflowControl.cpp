#include "../UI/OdysseyChromeArtwork.h"
#include "../UI/OdysseyUI.h"
#include "../Forms/AnimationGenerationForm.h"
#include "ProductionWorkflowControl.h"
#include "../Forms/NewProjectForm.h"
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
// Modeless editor shares the document and transport with the main workspace.
ref class AnimationEditorWindow sealed : Form
{
public:
    AnimationEditorWindow()
    {
        Text="Animation Editor — OdysseyLipSync";KeyPreview=true;ShowInTaskbar=true;
        AutoScaleMode=System::Windows::Forms::AutoScaleMode::Dpi;AutoScaleDimensions=SizeF(96,96);
        ClientSize=Drawing::Size(1280,760);MinimumSize=Drawing::Size(800,500);
        StartPosition=FormStartPosition::CenterParent;
    }
protected:
    virtual void OnFormClosing(FormClosingEventArgs^ e) override
    {
        if(e->CloseReason==CloseReason::UserClosing){e->Cancel=true;Hide();}
        Form::OnFormClosing(e);
    }
    virtual void OnKeyDown(KeyEventArgs^ e) override
    {auto host=dynamic_cast<IDockPlaybackHost^>(Owner);if(host==nullptr||!host->HandlePlaybackKey(this,e,false))Form::OnKeyDown(e);}
    virtual void OnKeyUp(KeyEventArgs^ e) override
    {auto host=dynamic_cast<IDockPlaybackHost^>(Owner);if(host==nullptr||!host->HandlePlaybackKey(this,e,true))Form::OnKeyUp(e);}
    virtual void OnDeactivate(EventArgs^ e) override
    {auto host=dynamic_cast<IDockPlaybackHost^>(Owner);if(host!=nullptr)host->ResetPlaybackKey();Form::OnDeactivate(e);}
};
    ref class ScreenplayRow sealed {public: property String^ Character;property String^ Text;property Nullable<double> Start;property Nullable<double> End;property String^ NeedsReview;property String^ DialogueId;};
    ref class DirectionRow sealed {public: property String^ Character;property String^ Directions;property String^ Text;property double Start;property double End;property String^ DialogueId;property int CueIndex;property String^ OriginalDirections;};
    namespace {
        // Join by stable dialogue identity, including alternate branches and repeated takes.
        // Detection is a review view of authored metadata; it does not apply animation.
        List<DirectionRow^>^ DetectDirections(Odyssey::Classes::Systems::Dialogue::Script::DialogueProject^ script,DialogueAudioMatchReport^ report)
        {
            auto rows=gcnew List<DirectionRow^>();
            if(script==nullptr||report==nullptr)return rows;
            auto lines=gcnew Dictionary<String^,Odyssey::Classes::Systems::Dialogue::Script::DialogueLine^>(StringComparer::Ordinal);
            for each(auto line in script->Lines)if(!String::IsNullOrEmpty(line->Id))lines[line->Id]=line;
            for each(auto match in report->Matches)
            {
                Odyssey::Classes::Systems::Dialogue::Script::DialogueLine^ line;
                if(String::IsNullOrEmpty(match->DialogueId)||!lines->TryGetValue(match->DialogueId,line)||String::IsNullOrEmpty(line->Direction))continue;
                auto briefs=System::Text::RegularExpressions::Regex::Split(line->Direction,"LipSync Directions:\\s*",System::Text::RegularExpressions::RegexOptions::IgnoreCase);
                for(int i=1;i<briefs->Length;++i)
                {
                    auto brief=briefs[i]->Trim()->TrimEnd('|')->TrimEnd();if(String::IsNullOrEmpty(brief))continue;
                    auto row=gcnew DirectionRow();row->Character=match->Character;row->Directions=brief;row->OriginalDirections=brief;row->CueIndex=i-1;row->Text=match->Text;row->Start=match->Start;row->End=match->End;row->DialogueId=match->DialogueId;rows->Add(row);
                }
            }
            return rows;
        }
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
        auto layout=gcnew OdysseyLipSync::UI::OdysseyTableLayoutPanel(); layout->Dock=DockStyle::Fill; layout->ColumnCount=1; layout->RowCount=6;
        array<int>^ heights=gcnew array<int>{36,36,0,100,36,44};
        for(int i=0;i<heights->Length;++i) layout->RowStyles->Add(gcnew RowStyle(i==2?SizeType::Percent:SizeType::Absolute,static_cast<float>(i==2?100:heights[i])));
        navigation_=gcnew OdysseyLipSync::UI::OdysseyFlowLayoutPanel(); navigation_->Dock=DockStyle::Fill;
        Action(navigation_,"New workspace","new"); Action(navigation_,"Open…","open"); Action(navigation_,"Generation settings...","timing");
        heading_=gcnew Label(); heading_->AutoSize=true; heading_->Padding=System::Windows::Forms::Padding(12,7,0,0); heading_->Text="Speech animation workspace"; navigation_->Controls->Add(heading_); layout->Controls->Add(navigation_,0,0);
        actions_=gcnew OdysseyLipSync::UI::OdysseyFlowLayoutPanel(); actions_->Dock=DockStyle::Fill;
        Action(actions_,"Add script…","script"); Action(actions_,"Add audio…","audio"); Action(actions_,"Match script","match"); Action(actions_,"Create animation","generate"); Action(actions_,"Open OdysseyDNA","preview"); Action(actions_,"Import LIP…","lip"); Action(actions_,"Export to Unreal","export"); layout->Controls->Add(actions_,0,1);
        auto split=gcnew OdysseyLipSync::UI::OdysseySplitContainer(); split->Dock=DockStyle::Fill; split->Size=Drawing::Size(1180,300); split->SplitterDistance=240; split->Panel1MinSize=200; split->Panel2MinSize=650;
        queue_=Grid(true); Column(queue_,"Recording","Name",125,true); Column(queue_,"Status","Stage",110,false); queue_->CurrentCellChanged+=gcnew EventHandler(this,&ProductionWorkflowControl::SelectClip); split->Panel1->Controls->Add(OdysseyLipSync::UI::OdysseyScrollHost::Wrap(queue_));
        auto characterPanel=gcnew OdysseyLipSync::UI::OdysseyPanel();characterPanel_=characterPanel; characterPanel->Dock=DockStyle::Top; characterPanel->Height=54;
        auto characterLabel=gcnew Label(); characterLabel->Text="Character"; characterLabel->Dock=DockStyle::Top; characterLabel->Height=20;
        character_=gcnew OdysseyLipSync::UI::OdysseyComboBox(); character_->Dock=DockStyle::Top; character_->DropDownStyle=ComboBoxStyle::DropDownList; character_->DropDownWidth=300;
        character_->SelectedIndexChanged+=gcnew EventHandler(this,&ProductionWorkflowControl::CharacterChanged);
        characterPanel->Controls->Add(character_); characterPanel->Controls->Add(characterLabel); split->Panel1->Controls->Add(characterPanel);
        auto workspace=gcnew OdysseyLipSync::UI::OdysseySplitContainer(); workspace->Dock=DockStyle::Fill; workspace->Size=Drawing::Size(930,300); workspace->SplitterDistance=680; workspace->FixedPanel=FixedPanel::Panel2; workspace->Panel1MinSize=420; workspace->Panel2MinSize=200; split->Panel2->Controls->Add(workspace);
        auto preview=gcnew FacialPreviewControl(session_);face_=preview; preview->Dock=DockStyle::Fill; workspace->Panel2->Controls->Add(preview);
        auto tabs=gcnew OdysseyTabControl(); tabs_=tabs; tabs->Dock=DockStyle::Fill;
        auto scriptPage=gcnew TabPage("Screenplay"); script_=gcnew ScreenplayReadingControl(); script_->Dock=DockStyle::Fill; script_->Text="Add a Word document, text or Fountain screenplay. For legacy recordings you can add audio and an existing LIP without a screenplay."; scriptPage->Controls->Add(OdysseyLipSync::UI::OdysseyScrollHost::Wrap(script_)); tabs->TabPages->Add(scriptPage);
        auto matchPage=gcnew TabPage("Dialogue Sync"); matches_=Grid(false); matches_->DefaultCellStyle->WrapMode=DataGridViewTriState::True; matches_->AutoSizeRowsMode=DataGridViewAutoSizeRowsMode::DisplayedCells; Column(matches_,"Character","Character",90,false); Column(matches_,"Dialogue","Text",160,true); Column(matches_,"Start","Start",55,false); Column(matches_,"End","End",55,false); matches_->CellDoubleClick+=gcnew DataGridViewCellEventHandler(this,&ProductionWorkflowControl::SeekMatch); matchPage->Controls->Add(OdysseyLipSync::UI::OdysseyScrollHost::Wrap(matches_)); tabs->TabPages->Add(matchPage);
        auto directionPage=gcnew TabPage("LipSync Director Cues");directions_=Grid(false);
        directions_->DefaultCellStyle->WrapMode=DataGridViewTriState::True;directions_->AutoSizeRowsMode=DataGridViewAutoSizeRowsMode::DisplayedCells;
        Column(directions_,"Character","Character",100,false);Column(directions_,"LipSync directions","Directions",260,true);Column(directions_,"Dialogue","Text",180,true);Column(directions_,"Start","Start",55,false);Column(directions_,"End","End",55,false);
        directions_->Columns["Directions"]->FillWeight=65;directions_->Columns["Text"]->FillWeight=35;
        directions_->CellDoubleClick+=gcnew DataGridViewCellEventHandler(this,&ProductionWorkflowControl::SeekMatch);
        directionsStatus_=gcnew Label();directionsStatus_->Dock=DockStyle::Bottom;directionsStatus_->Height=36;directionsStatus_->Text="Match a recording to see its screenplay LipSync directions.";
        directionPage->Controls->Add(OdysseyLipSync::UI::OdysseyScrollHost::Wrap(directions_));directionPage->Controls->Add(directionsStatus_);tabs->TabPages->Add(directionPage);
        matches_->Columns["Character"]->ReadOnly=true;
        for each(DataGridViewColumn^ column in directions_->Columns)column->ReadOnly=column->Name!="Directions";
        for each(auto grid in gcnew array<DataGridView^>{matches_,directions_})
        {
            grid->EditMode=DataGridViewEditMode::EditOnKeystrokeOrF2;
            grid->CellValueChanged+=gcnew DataGridViewCellEventHandler(this,&ProductionWorkflowControl::EditDialogue);
            grid->CellValidating+=gcnew DataGridViewCellValidatingEventHandler(this,&ProductionWorkflowControl::ValidateDialogueCell);
            grid->DataError+=gcnew DataGridViewDataErrorEventHandler(this,&ProductionWorkflowControl::DialogueDataError);
        }
        for each(TabPage^ page in gcnew array<TabPage^>{matchPage,directionPage})
        {
            auto bar=gcnew OdysseyLipSync::UI::OdysseyFlowLayoutPanel();bar->Dock=DockStyle::Bottom;bar->Height=34;
            auto save=gcnew OdysseyButton();save->Text="Save changes";save->AutoSize=true;save->Enabled=false;save->Click+=gcnew EventHandler(this,&ProductionWorkflowControl::SaveDialogueClick);bar->Controls->Add(save);
            auto revert=gcnew OdysseyButton();revert->Text="Revert";revert->AutoSize=true;revert->Click+=gcnew EventHandler(this,&ProductionWorkflowControl::RevertDialogueClick);bar->Controls->Add(revert);
            if(page==matchPage)saveDialogue_=save;else saveCues_=save;
            page->Controls->Add(bar);
        }
        auto transcriptPage=gcnew TabPage("Timing Tuning"); transcript_=Grid(false); Column(transcript_,"Spoken word","Text",160,true); Column(transcript_,"Start (s)","Start",65,false); Column(transcript_,"End (s)","End",65,false);
        transcript_->Columns["Start"]->DefaultCellStyle->Format="F3";transcript_->Columns["End"]->DefaultCellStyle->Format="F3";transcript_->CellValidating+=gcnew DataGridViewCellValidatingEventHandler(this,&ProductionWorkflowControl::ValidateTranscriptCell); transcript_->CellValueChanged+=gcnew DataGridViewCellEventHandler(this,&ProductionWorkflowControl::EditTranscript);
        saveTranscript_=gcnew OdysseyLipSync::UI::OdysseyButton(); saveTranscript_->Dock=DockStyle::Bottom; saveTranscript_->Height=30; saveTranscript_->Text="Save transcript corrections"; saveTranscript_->Tag="transcript"; saveTranscript_->Click+=gcnew EventHandler(this,&ProductionWorkflowControl::Command);
        transcriptPage->Controls->Add(OdysseyLipSync::UI::OdysseyScrollHost::Wrap(transcript_)); transcriptPage->Controls->Add(saveTranscript_); tabs->TabPages->Add(transcriptPage);
        auto graph=gcnew AnimationGraphControl(session_);graph_=graph;graph->Dock=DockStyle::Fill;
        output_=gcnew OdysseyLipSync::UI::OdysseyTextBox(); output_->Dock=DockStyle::Fill; output_->Multiline=true; output_->ReadOnly=true; output_->ScrollBars=ScrollBars::Both;
        workspace->Panel1->Controls->Add(tabs); layout->Controls->Add(split,0,2);
        waveform_=gcnew TimelineControl(session_,"Audio — click to scrub",true); waveform_->Dock=DockStyle::Fill; layout->Controls->Add(waveform_,0,3);
        auto transport=gcnew OdysseyLipSync::UI::OdysseyFlowLayoutPanel(); transport->Dock=DockStyle::Fill; Action(transport,"Load selected","listen"); Action(transport,"Play","play"); Action(transport,"Pause","pause"); Action(transport,"Stop","stop");
        followDialogue_=gcnew OdysseyLipSync::UI::OdysseyCheckBox(); followDialogue_->Text="Follow dialogue"; followDialogue_->AutoSize=true; followDialogue_->Checked=true; followDialogue_->Margin=System::Windows::Forms::Padding(6,6,6,0); followDialogue_->CheckedChanged+=gcnew EventHandler(this,&ProductionWorkflowControl::FollowChanged); transport->Controls->Add(followDialogue_);
        Action(transport,"Cancel","cancel"); progress_=gcnew OdysseyLipSync::UI::OdysseyProgressBar(); progress_->Width=100; progress_->Style=ProgressBarStyle::Marquee; progress_->Visible=false; transport->Controls->Add(progress_); layout->Controls->Add(transport,0,4);
        auto status=gcnew OdysseyLipSync::UI::OdysseyTableLayoutPanel(); status->Dock=DockStyle::Fill; status->RowCount=2; status->ColumnCount=1;
        detail_=gcnew Label(); detail_->Dock=DockStyle::Fill; detail_->Text=""; status->Controls->Add(detail_,0,0);
        state_=gcnew Label(); state_->Dock=DockStyle::Fill; state_->Text="Ready"; status->Controls->Add(state_,0,1); layout->Controls->Add(status,0,5); Controls->Add(layout);
        worker_=gcnew BackgroundWorker(); worker_->WorkerReportsProgress=true; worker_->DoWork+=gcnew DoWorkEventHandler(this,&ProductionWorkflowControl::Work); worker_->ProgressChanged+=gcnew ProgressChangedEventHandler(this,&ProductionWorkflowControl::Progress); worker_->RunWorkerCompleted+=gcnew RunWorkerCompletedEventHandler(this,&ProductionWorkflowControl::Completed);
        session_->PositionChanged+=gcnew EventHandler(this,&ProductionWorkflowControl::PositionChanged);legacyLayout_=layout;BuildProfessionalShell();session_->Changed+=gcnew EventHandler(this,&ProductionWorkflowControl::SessionChanged); RefreshQueue();
    }
    ProductionWorkflowControl::~ProductionWorkflowControl() {closing_=true;delete speechWindow_;speechWindow_=nullptr;delete animationWindow_;animationWindow_=nullptr;generationPending_=nullptr;session_->GenerationSettingsChanged-=gcnew EventHandler(this,&ProductionWorkflowControl::SessionGenerationChanged);if(!generationWorker_->IsBusy)delete generationWorker_;if(!catalogWorker_->IsBusy)delete catalogWorker_;if(!pipelineWorker_->IsBusy)delete pipelineWorker_;session_->Changed-=gcnew EventHandler(this,&ProductionWorkflowControl::SessionChanged);delete tips_; delete output_; delete legacyLayout_; session_->PositionChanged-=gcnew EventHandler(this,&ProductionWorkflowControl::PositionChanged); if(cancellation_!=nullptr)cancellation_->Cancel();if(!worker_->IsBusy){delete worker_;delete cancellation_;}catalogPending_=nullptr;pipelinePending_=nullptr;completedModel_=nullptr;previewDocument_=nullptr;followedAudio_=nullptr; }
    bool ProductionWorkflowControl::IsBusy::get() { return worker_->IsBusy||generationWorker_->IsBusy||generationPending_!=nullptr||(facialSetup_!=nullptr&&facialSetup_->IsBusy); }
    String^ ProductionWorkflowControl::WorkspaceName::get() { return production_==nullptr?"":Path::GetFileName(production_->DirectoryPath->TrimEnd(Path::DirectorySeparatorChar,Path::AltDirectorySeparatorChar)); }
    void ProductionWorkflowControl::NewWorkspace()
    { for each(Control^ control in navigation_->Controls) if(dynamic_cast<Button^>(control)!=nullptr && safe_cast<String^>(control->Tag)=="new") { Command(control,EventArgs::Empty); return; } }
    void ProductionWorkflowControl::ResetWorkspace()
    { production_=nullptr; selectedId_=nullptr; audioClipId_=nullptr; followedAudio_=nullptr; RefreshQueue(); }
    void ProductionWorkflowControl::Cancel() { if(facialSetup_!=nullptr)facialSetup_->CancelPendingKey(); if(cancellation_!=nullptr) cancellation_->Cancel(); }
    void ProductionWorkflowControl::SetProjectLoading(bool loading)
    {
        if(projectLoading_==loading)return;
        projectLoading_=loading;
        facialSetup_->LockingForLoad=loading;
        try{dock_->Enabled=!loading;}finally{facialSetup_->LockingForLoad=false;}
        if(animationModes_!=nullptr)animationModes_->Enabled=!loading;
        if(loading)
        {
            projectLoadingPanels_=gcnew List<OdysseyDockPanel^>();
            for each(auto panel in dock_->Panels->Values)
            {
                auto window=panel->Floating;
                // Detached panels no longer inherit the dock's input state.
                // Lock their editors while keeping the window movable/closable;
                // restoring the panel itself also works after it returns home.
                if(window!=nullptr&&!window->IsDisposed&&!panel->IsDisposed&&panel->Enabled)
                {projectLoadingPanels_->Add(panel);panel->Enabled=false;}
            }
        }
        else if(projectLoadingPanels_!=nullptr)
        {
            auto panels=projectLoadingPanels_;projectLoadingPanels_=nullptr;
            for each(auto panel in panels)if(!panel->IsDisposed)panel->Enabled=true;
        }
    }
    void ProductionWorkflowControl::SavePendingEdits() { if(generationWorker_->IsBusy||generationPending_!=nullptr)throw gcnew InvalidOperationException("Generation settings are still saving. Please retry when saving completes."); SaveDialogue(); if(!transcript_->EndEdit())throw gcnew InvalidOperationException("Correct the highlighted transcript timing first.");if(!transcriptDirty_)return;SaveTranscript();WaitForProcessing();if(transcriptDirty_)throw gcnew IOException("Transcript corrections were not saved. "+state_->Text); }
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
            for each(String^ path in Application::ProductionWorkflow::FindProjectFiles(directory))
            { if(File::Exists(path)) {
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
            DialogueProjectSerializer::Save(project,model->ScriptPath);
            model->Manifest->ScriptName=Path::GetFileName(session_->FilePath); model->Save();
        }
        OpenProduction(model->ProjectFilePath);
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
                if(session_->Audio!=nullptr||session_->Animation!=nullptr) session_->Play(); return;
            }
            if(command=="pause") { session_->Pause(); return; }
            if(command=="stop") { session_->Stop(); return; }
            if(IsBusy||projectLoading_) return;
            if((transcriptDirty_||dialogueDirty_) && command!="transcript") SavePendingEdits();
            if(command=="timing")
            {
                auto manifest=production_==nullptr?gcnew Application::ProductionManifest():production_->Manifest;
                if(production_==nullptr){
                    auto current=session_->CaptureGenerationSettings();
                    manifest->FramesPerSecond=current->FramesPerSecond;manifest->AnticipationSeconds=current->AnticipationSeconds;
                    manifest->GenerationInterpolation=current->Interpolation;manifest->GenerationSettings=current->Settings;
                }
                auto dialog=gcnew Forms::AnimationGenerationForm(manifest,session_->Animation,session_->SelectedLine==nullptr?nullptr:session_->SelectedLine->Phonemes);
                try { if(dialog->ShowDialog(this)==DialogResult::OK) {
                    auto next=gcnew Application::GenerationEditState();next->FramesPerSecond=dialog->FrameRate;next->AnticipationSeconds=dialog->Anticipation;next->Interpolation=dialog->Interpolation;next->Settings=dialog->Settings;QueueGeneration(next,true);
                }} finally { delete dialog; }return;
            }
            if(command=="new" || (command=="script" && production_==nullptr))
            {
                if(BeforePreview!=nullptr && !BeforePreview()) return;
                String^ location=production_==nullptr?Path::Combine(Environment::GetFolderPath(Environment::SpecialFolder::MyDocuments),"Odyssey","Projects"):Path::GetDirectoryName(production_->DirectoryPath);
                auto dialog=gcnew Forms::NewProjectForm(location);
                try { if(dialog->ShowDialog(this)!=DialogResult::OK) return; production_=dialog->CreatedProject; selectedId_=nullptr; audioClipId_=nullptr; followedAudio_=nullptr; previewProject_=nullptr; session_->NewProject(); RefreshQueue(); }
                finally { delete dialog; }
                if(command=="new") return;
            }
            if(command=="open")
            {
                auto dialog=gcnew OpenFileDialog(); dialog->Filter="Odyssey LipSync projects|*.odyl;*.ody;*.json;*.odlg;*.olwf|LipSync project|*.odyl|Earlier projects|*.ody;*.json;*.odlg;*.olwf";
                try { if(dialog->ShowDialog(this)==DialogResult::OK) { if(ProjectOpenRequested!=nullptr) ProjectOpenRequested(dialog->FileName); else OpenProduction(dialog->FileName); } } finally { delete dialog; } return;
            }
            if(command=="script" || command=="audio")
            {
                auto dialog=gcnew OpenFileDialog(); dialog->Multiselect=command=="audio"; dialog->Filter=command=="script"?"Screenplays|*.docx;*.txt;*.fountain":"Recordings|*.wav;*.mp3";
                if(production_!=nullptr)dialog->InitialDirectory=Path::Combine(production_->DirectoryPath,command=="script"?"Script":"Audio");
                try { if(dialog->ShowDialog(this)==DialogResult::OK) Start(command,dialog->FileNames); } finally { delete dialog; } return;
            }
            if(command=="remove")
            {
                auto clip=Selected(); if(clip==nullptr || production_==nullptr) return;
                SavePendingEdits();
                if(audioClipId_==clip->Id && BeforePreview!=nullptr && !BeforePreview()) return;
                Start("remove",gcnew array<String^>{clip->Id}); return;
            }
            if(command=="lip")
            {
                auto clip=Selected(); if(clip==nullptr) throw gcnew InvalidOperationException("Add and select an audio recording first.");
                auto dialog=gcnew OpenFileDialog(); dialog->Filter="KotOR lip-sync|*.lip";
                try { if(dialog->ShowDialog(this)==DialogResult::OK) { production_->ImportLegacyLip(clip,dialog->FileName); RefreshQueue(); state_->Text="Legacy mouth poses loaded. Choose Create animation."; } } finally { delete dialog; } return;
            }
            if(command=="match" || command=="generate" || command=="export" || command=="directions") { if((command=="export" || command=="generate" || command=="directions") && BeforePreview!=nullptr && !BeforePreview()) return; Start(command,nullptr); return; }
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
        if(dialogueDirty_)SaveDialogue();
        if(production_==nullptr) throw gcnew InvalidOperationException("Start a production first.");
        if(job=="match" || job=="generate" || job=="preview" || job=="export" || job=="directions") production_->RequireCharacter();
        if(job=="script" || job=="match") session_->Stop();
        if(job=="match"||job=="generate"||job=="export"||job=="directions")ShowOutput();
        job_=job; paths_=paths;completedModel_=nullptr; previewDocument_=session_->Project;previewRevision_=session_->EditRevision; previewSessionFile_=session_->FilePath; auto selected=Selected(); selectedId_=selected==nullptr?nullptr:selected->Id;
        if(job=="generate" || job=="directions")
        {
            if(selected==nullptr) throw gcnew InvalidOperationException("Add and select an audio recording first.");
            previewProject_=production_->ClipPath(selected,"recording.json");
        }
        delete cancellation_; cancellation_=gcnew System::Threading::CancellationTokenSource();
        matches_->Enabled=false;directions_->Enabled=false;navigation_->Enabled=false; assets_->Enabled=false;if(generateButton_!=nullptr)generateButton_->Enabled=false; actions_->Enabled=false; character_->Enabled=false; queue_->Enabled=false; transcript_->Enabled=false; saveTranscript_->Enabled=false; progress_->Visible=true;
        state_->Text="Processing… Completed recordings remain saved if you cancel.";
        if(InvokeRequired) throw gcnew InvalidOperationException("Start processing on the UI thread.");
        if(dynamic_cast<WindowsFormsSynchronizationContext^>(System::Threading::SynchronizationContext::Current)==nullptr)
            System::Threading::SynchronizationContext::SetSynchronizationContext(gcnew WindowsFormsSynchronizationContext());
        UpdatePipeline(job_,false);OdysseyUiDispatcher::StartWorker(worker_,production_->ProjectFilePath);
    }
    void ProductionWorkflowControl::ReportProgress(String^ message) { worker_->ReportProgress(0,message); }
    void ProductionWorkflowControl::Progress(Object^,ProgressChangedEventArgs^ e) { if(closing_)return;state_->Text=safe_cast<String^>(e->UserState);outputView_->Write("Info",state_->Text);UpdatePipeline(state_->Text,false); }
    void ProductionWorkflowControl::Work(Object^,DoWorkEventArgs^ e)
    {
        auto model=Application::ProductionWorkflow::Open(safe_cast<String^>(e->Argument));completedModel_=model; auto token=cancellation_->Token;
        if(job_=="script") model->ImportScript(paths_[0],token);
        else if(job_=="transcript")
        {for each(auto clip in model->Manifest->Clips)if(clip->Id==paths_[1]){model->SaveTranscript(clip,WordRecognitionResult::FromJson(paths_[0]));e->Result=model->Match(clip,token);return;}throw gcnew InvalidOperationException("The transcript recording no longer exists.");}
        else if(job_=="audio") { model->AddAudio(paths_,token); if(model->Manifest->Clips->Count>0)e->Result=model->Manifest->Clips[model->Manifest->Clips->Count-1]->Id; }
        else if(job_=="remove")
        {
            for each(auto clip in model->Manifest->Clips) if(clip->Id==paths_[0]) { token.ThrowIfCancellationRequested(); model->RemoveClip(clip); return; }
            throw gcnew InvalidOperationException("The recording is no longer in this project.");
        }
        else if(job_=="directions")
        {
            for each(auto clip in model->Manifest->Clips)if(clip->Id==selectedId_){ReportProgress("Applying direction timing: "+clip->Name);model->RetimeDirections(clip,token);e->Result=Application::ProjectLoader::LoadClip(model,clip,token);return;}
            throw gcnew InvalidOperationException("The selected recording no longer exists.");
        }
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
            if(e->Error==nullptr && job_=="remove")
            {
                if(audioClipId_==paths_[0]) { session_->Stop(); session_->NewProject(); audioClipId_=nullptr; followedAudio_=nullptr; previewProject_=nullptr; }
                selectedId_=nullptr; assetKinds_=nullptr; ++catalogVersion_;catalogPending_=nullptr;++pipelineVersion_;pipelinePending_=nullptr;
                matches_->DataSource=nullptr;directions_->DataSource=nullptr;transcript_->DataSource=nullptr;
            }
            if(e->Error==nullptr && job_=="audio") selectedId_=safe_cast<String^>(e->Result);
            if(completedModel_!=nullptr)production_=completedModel_;completedModel_=nullptr;RefreshQueue();
            if(e->Error!=nullptr) { UpdatePipeline(e->Error->Message,true); output_->AppendText(e->Error->ToString()+Environment::NewLine); state_->Text=dynamic_cast<OperationCanceledException^>(e->Error)!=nullptr?"Cancelled. Completed stages were kept; continue whenever ready.":e->Error->Message; return; }
            if(job_=="preview" || job_=="listen" || job_=="load" || job_=="generate" || job_=="directions")
            {
                cancellation_->Token.ThrowIfCancellationRequested();
                if(session_->Project!=previewDocument_ || session_->EditRevision!=previewRevision_ || session_->FilePath!=previewSessionFile_) throw gcnew InvalidOperationException("The editor changed while audio was loading. Your edits were kept; load the recording again when ready.");
                auto prepared=safe_cast<Application::PreparedDocument^>(e->Result);session_->Install(prepared);
                audioClipId_=selectedId_;followedAudio_=prepared->Audio;waveform_->ResetView();
                if(job_=="preview") { state_->Text="Opening OdysseyDNA. Audio starts when the head is ready."; PreviewRequested(this,EventArgs::Empty); }
                else if(job_=="generate") { ShowAnimation(); state_->Text="Animation created and loaded. Play it here or choose Open OdysseyDNA."; }
                else if(job_=="directions"){session_->Stop();state_->Text="Direction timing applied and recording reloaded. Review timing warnings in Output.";}
                else if(job_=="load"){session_->Stop();state_->Text="Recording and saved animation loaded. Ready to edit or play.";} else { state_->Text="Listen and correct the transcript before alignment."; session_->PlayPause(); }
            }
            else state_->Text=job_=="match"?"Matched recordings. Review the spoken transcript, then create animation.":job_=="generate"?"Animation saved. Select a recording and preview it with sound.":"Saved. Continue with the next step.";
            if(job_=="remove")state_->Text="Recording removed from the project. Its audio and animation files were retained.";
            if(job_=="script")ShowScreenplay();
            if(job_=="match")tabs_->SelectedIndex=1;
            if(job_=="export") { state_->Text="Exported curves.csv + unreal-audio.wav. In Unreal: select the face mesh, Tools > Import facial animation CSV."; System::Diagnostics::Process::Start(production_->DirectoryPath); }
            if(job_=="audio")
            {
                if(!String::IsNullOrWhiteSpace(production_->Manifest->Character)) Start("match",nullptr);
                else state_->Text="Recordings saved. Add a script and choose a character, then Match script and Create animation.";
            }
            if((job_=="script" || job_=="match") && Selected()!=nullptr && audioClipId_==Selected()->Id && Object::ReferenceEquals(followedAudio_,session_->Audio))
            {
                String^ report=production_->ClipPath(Selected(),"matches.json");
                if(File::Exists(report)) session_->SetMatches(DialogueAudioMatchReport::FromJson(PerformanceResourceSerializer::ReadFile(report)));
                if(job_=="script")state_->Text="Script updated and existing transcripts rematched. Recordings and animation edits were preserved.";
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
    void ProductionWorkflowControl::SelectClip(Object^,EventArgs^){if(refreshing_)return;try{if(transcriptDirty_||dialogueDirty_)SavePendingEdits();matches_->Enabled=false;directions_->Enabled=false;directions_->DataSource=nullptr;directionsStatus_->Text=production_==nullptr?"Match a recording to see its screenplay LipSync directions.":"Loading LipSync Director Cues...";transcript_->Enabled=false;saveTranscript_->Enabled=false;auto clip=Selected();selectedId_=clip==nullptr?nullptr:clip->Id;activeMatch_=-2;++catalogVersion_;if(production_==nullptr){screenplay_=nullptr;scriptSnapshot_=nullptr;reportSnapshot_=nullptr;editReport_=nullptr;dialogueDirty_=false;saveDialogue_->Enabled=false;saveCues_->Enabled=false;matches_->DataSource=nullptr;directions_->DataSource=nullptr;transcript_->DataSource=nullptr;character_->Items->Clear();character_->Items->Add("Choose a screenplay character...");character_->SelectedIndex=0;RefreshAssets();return;}catalogPending_=gcnew array<Object^>{catalogVersion_,production_->ProjectFilePath,selectedId_,tabs_->SelectedIndex,gcnew array<Color>{OdysseyThemeManager::Palette->Text,OdysseyThemeManager::Palette->Accent,OdysseyThemeManager::Palette->Muted,OdysseyThemeManager::Palette->Panel}};if(!catalogWorker_->IsBusy){auto next=catalogPending_;catalogPending_=nullptr;OdysseyUiDispatcher::StartWorker(catalogWorker_,next);}}catch(Exception^ error){state_->Text=error->Message;}}
    void ProductionWorkflowControl::ReadCatalog(Object^,DoWorkEventArgs^ e){auto input=safe_cast<array<Object^>^>(e->Argument);auto model=Application::ProductionWorkflow::Open(safe_cast<String^>(input[1]));String^ path=model->ScriptPath;auto script=File::Exists(path)?DialogueProjectSerializer::Load(path):nullptr;path=Path::Combine(model->DirectoryPath,"processing.log");String^ log=RecentLog(path);auto stages=gcnew Dictionary<String^,String^>();auto kinds=gcnew Dictionary<String^,int>();DialogueAudioMatchReport^ report=nullptr;ForcedAlignmentResult^ alignment=nullptr;bool legacy=false;for each(auto clip in model->Manifest->Clips){stages[clip->Id]=model->Stage(clip);kinds[clip->Id]=(File::Exists(model->ClipPath(clip,"recording.json"))?1:0)|(File::Exists(model->ClipPath(clip,"curves.csv"))?2:0);if(clip->Id!=safe_cast<String^>(input[2]))continue;path=model->ClipPath(clip,"matches.json");if(File::Exists(path))report=DialogueAudioMatchReport::FromJson(PerformanceResourceSerializer::ReadFile(path));path=model->ClipPath(clip,"alignment.json");if(File::Exists(path)&&!File::Exists(model->ClipPath(clip,"alignment-stale.txt")))alignment=ForcedAlignmentResult::FromJson(PerformanceResourceSerializer::ReadFile(path));legacy=File::Exists(model->ClipPath(clip,"source.lip"));}auto formatted=ScreenplayReadingControl::Prepare(script==nullptr?"Add a Word document, text or Fountain screenplay.":script->Screenplay,safe_cast<array<Color>^>(input[4]));if(script!=nullptr)ScreenplayReadingControl::PrepareDialogue(formatted,script->Lines);e->Result=gcnew array<Object^>{input,script,log,stages,report,alignment,legacy,formatted,kinds,DetectDirections(script,report)};}
    void ProductionWorkflowControl::CatalogReady(Object^,RunWorkerCompletedEventArgs^ e){if(closing_){delete catalogWorker_;return;}try{if(e->Error!=nullptr)throw e->Error;auto result=safe_cast<array<Object^>^>(e->Result);auto input=safe_cast<array<Object^>^>(result[0]);if(safe_cast<int>(input[0])==catalogVersion_){refreshing_=true;screenplay_=safe_cast<Odyssey::Classes::Systems::Dialogue::Script::DialogueProject^>(result[1]);script_->Install(safe_cast<PreparedScreenplay^>(result[7]));assetKinds_=safe_cast<Dictionary<String^,int>^>(result[8]);auto stages=safe_cast<Dictionary<String^,String^>^>(result[3]);for each(DataGridViewRow^ row in queue_->Rows){auto clip=safe_cast<Application::ProductionClip^>(row->Tag);if(stages->ContainsKey(clip->Id))row->Cells[1]->Value=stages[clip->Id];}auto names=gcnew SortedSet<String^>(StringComparer::OrdinalIgnoreCase);if(screenplay_!=nullptr)for each(auto line in screenplay_->Lines)if(!String::IsNullOrWhiteSpace(line->Character))names->Add(line->Character);character_->Items->Clear();character_->Items->Add("Choose a screenplay character...");character_->SelectedIndex=0;for each(String^ name in names){int index=character_->Items->Add(name);if(String::Equals(name,production_->Manifest->Character,StringComparison::OrdinalIgnoreCase))character_->SelectedIndex=index;}character_->Enabled=names->Count>0&&!IsBusy;matches_->Enabled=!IsBusy;directions_->Enabled=!IsBusy;transcript_->Enabled=!IsBusy;auto report=dynamic_cast<DialogueAudioMatchReport^>(result[4]);auto aligned=dynamic_cast<ForcedAlignmentResult^>(result[5]);auto detected=safe_cast<List<DirectionRow^>^>(result[9]);directions_->DataSource=detected;
        directionsStatus_->Text=report==nullptr?"Match a recording to see its screenplay LipSync directions.":detected->Count==0?"No LipSync directions detected for this recording.\r\nAdd directions to the screenplay, then import and match it again.":String::Format("{0} directions across all speakers. Times show matched-line ranges.\r\nDouble-click to seek. Animation uses the selected character.",detected->Count);
        scriptSnapshot_=screenplay_==nullptr?nullptr:DialogueProjectSerializer::Serialize(screenplay_);reportSnapshot_=report==nullptr?nullptr:report->ToJson();editReport_=report;editingClipId_=selectedId_;dialogueDirty_=false;saveDialogue_->Enabled=false;saveCues_->Enabled=false;
        matches_->DataSource=report==nullptr?nullptr:report->Matches;transcript_->DataSource=report==nullptr?nullptr:report->Recognition->Words;transcript_->Tag=report==nullptr?nullptr:report->Recognition;transcript_->ReadOnly=false;transcript_->Columns["Text"]->ReadOnly=false;transcriptDirty_=false;saveTranscript_->Enabled=report!=nullptr&&!IsBusy;if(report!=nullptr){int review=0;for each(auto match in report->Matches)if(match->NeedsReview)++review;detail_->Text=String::Format("{0} matched lines · {1:P1} word coverage · {2} reviews",report->Matches->Count,report->RecordingCoverage,review);}else detail_->Text=safe_cast<bool>(result[6])?"Original LIP mouth poses. Create animation to retarget.":"Match this recording to find its screenplay dialogue.";if(aligned!=nullptr){transcript_->DataSource=aligned->Words->Words;transcript_->Tag=aligned->Words;transcript_->Columns["Text"]->ReadOnly=true;saveTranscript_->Enabled=!IsBusy;detail_->Text=String::Format("Aligned: {0} words · {1} phonemes. Pronunciation review: {2}",aligned->Words->Words->Count,aligned->Phonemes->Items->Count,String::Join(", ",aligned->ReviewWords));}String^ log=safe_cast<String^>(result[2]);if(report!=nullptr||aligned!=nullptr)log=log->TrimEnd()+Environment::NewLine+detail_->Text;output_->Text=log;refreshing_=false;RefreshAssets();activeMatch_=-2;PositionChanged(nullptr,EventArgs::Empty);}}catch(Exception^ error){state_->Text=error->Message;outputView_->Write("Error",error->Message);}finally{refreshing_=false;if(catalogPending_!=nullptr){auto next=catalogPending_;catalogPending_=nullptr;OdysseyUiDispatcher::StartWorker(catalogWorker_,next);}}}
    void ProductionWorkflowControl::EditDialogue(Object^,DataGridViewCellEventArgs^ e)
    {if(refreshing_||e->RowIndex<0||editReport_==nullptr)return;dialogueDirty_=true;saveDialogue_->Enabled=true;saveCues_->Enabled=true;}
    void ProductionWorkflowControl::ValidateDialogueCell(Object^ sender,DataGridViewCellValidatingEventArgs^ e)
    {
        if(refreshing_||e->RowIndex<0)return;auto grid=safe_cast<DataGridView^>(sender);auto row=grid->Rows[e->RowIndex];row->ErrorText="";
        String^ name=grid->Columns[e->ColumnIndex]->Name;String^ text=Convert::ToString(e->FormattedValue);
        if(name=="Start"||name=="End")
        {
            double value;bool valid=Double::TryParse(text,value)&&!Double::IsNaN(value)&&!Double::IsInfinity(value)&&value>=0&&editReport_!=nullptr&&value<=editReport_->Recognition->Duration;
            if(valid){double other=Convert::ToDouble(row->Cells[name=="Start"?"End":"Start"]->Value);valid=name=="Start"?value<other:value>other;}
            if(!valid){e->Cancel=true;row->ErrorText="Use a positive interval within the recording: start < end.";}
        }
        else if((name=="Text"||name=="Directions")&&String::IsNullOrWhiteSpace(text)){e->Cancel=true;row->ErrorText="This value cannot be empty.";}
    }
    void ProductionWorkflowControl::DialogueDataError(Object^ sender,DataGridViewDataErrorEventArgs^ e)
    {e->ThrowException=false;e->Cancel=true;if(e->RowIndex>=0)safe_cast<DataGridView^>(sender)->Rows[e->RowIndex]->ErrorText="Enter valid dialogue text or a time in seconds.";}
    void ProductionWorkflowControl::SaveDialogueClick(Object^,EventArgs^)
    {try{SaveDialogue();}catch(Exception^ error){state_->Text="Edits were not saved: "+error->Message;outputDocument_->Write("Error",state_->Text);ShowOutput();}}
    void ProductionWorkflowControl::RevertDialogueClick(Object^,EventArgs^)
    {
        if(reportSnapshot_==nullptr)return;refreshing_=true;
        try{matches_->CancelEdit();directions_->CancelEdit();editReport_=DialogueAudioMatchReport::FromJson(reportSnapshot_);matches_->DataSource=editReport_->Matches;directions_->DataSource=DetectDirections(screenplay_,editReport_);dialogueDirty_=false;saveDialogue_->Enabled=false;saveCues_->Enabled=false;state_->Text="Unsaved dialogue and cue edits reverted.";}
        finally{refreshing_=false;}
    }
    void ProductionWorkflowControl::SaveDialogue()
    {
        if(!matches_->EndEdit()||!directions_->EndEdit())throw gcnew InvalidOperationException("Correct the highlighted dialogue or cue first.");
        if(!dialogueDirty_)return;
        if(IsBusy||catalogWorker_->IsBusy)throw gcnew InvalidOperationException("Wait for the current operation before saving dialogue edits.");
        if(production_==nullptr||scriptSnapshot_==nullptr||reportSnapshot_==nullptr)throw gcnew InvalidOperationException("Open a matched recording first.");
        auto revised=DialogueProjectSerializer::Deserialize(scriptSnapshot_);auto before=DialogueAudioMatchReport::FromJson(reportSnapshot_);
        auto texts=gcnew Dictionary<String^,String^>();auto cues=gcnew Dictionary<String^,DirectionRow^>();
        for(int i=0;i<editReport_->Matches->Count;++i)
        {
            auto match=editReport_->Matches[i];if(match->End<=match->Start||match->End>editReport_->Recognition->Duration)throw gcnew FormatException("Dialogue times must be positive intervals within the recording.");
            if(match->Text==before->Matches[i]->Text)continue;
            if(texts->ContainsKey(match->DialogueId)&&texts[match->DialogueId]!=match->Text)throw gcnew FormatException("Repeated takes refer to the same screenplay line. Give them the same dialogue text.");
            texts[match->DialogueId]=match->Text;
        }
        for each(DataGridViewRow^ item in directions_->Rows)
        {
            auto cue=dynamic_cast<DirectionRow^>(item->DataBoundItem);if(cue==nullptr||cue->Directions==cue->OriginalDirections)continue;
            String^ key=cue->DialogueId+"/"+cue->CueIndex;
            if(cues->ContainsKey(key)&&cues[key]->Directions!=cue->Directions)throw gcnew FormatException("Repeated takes share their screenplay cue. Give them the same cue text.");
            cues[key]=cue;
        }
        for each(auto entry in texts)revised=Odyssey::Classes::Systems::Dialogue::Script::ScreenplayParser::Edit(revised,entry.Key,entry.Value,-1,nullptr);
        for each(auto entry in cues)revised=Odyssey::Classes::Systems::Dialogue::Script::ScreenplayParser::Edit(revised,entry.Value->DialogueId,nullptr,entry.Value->CueIndex,entry.Value->Directions);
        Application::ProductionClip^ clip=nullptr;for each(auto recording in production_->Manifest->Clips)if(recording->Id==editingClipId_)clip=recording;
        if(clip==nullptr)throw gcnew InvalidOperationException("The edited recording no longer exists.");
        auto candidate=DialogueAudioMatchReport::FromJson(editReport_->ToJson());candidate->Recognition=before->Recognition;
        production_->SaveDialogueEdits(clip,scriptSnapshot_,reportSnapshot_,revised,candidate);
        dialogueDirty_=false;saveDialogue_->Enabled=false;saveCues_->Enabled=false;
        auto saved=DialogueAudioMatchReport::FromJson(PerformanceResourceSerializer::ReadFile(production_->ClipPath(clip,"matches.json")));
        if(audioClipId_==clip->Id){session_->Pause();session_->SetMatches(saved);}
        screenplay_=revised;scriptSnapshot_=DialogueProjectSerializer::Serialize(revised);reportSnapshot_=saved->ToJson();editReport_=saved;
        refreshing_=true;try{matches_->DataSource=saved->Matches;directions_->DataSource=DetectDirections(revised,saved);script_->LoadScreenplay(revised->Screenplay);script_->BindDialogue(revised->Lines);}finally{refreshing_=false;}
        state_->Text="Saved to the project screenplay. Create animation to apply revised cues and timing.";outputDocument_->Write("Info",state_->Text);activeMatch_=-2;UpdatePipeline(nullptr,false);
    }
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
    {if(e->RowIndex<0||Selected()==nullptr||audioClipId_!=Selected()->Id)return;auto grid=safe_cast<DataGridView^>(sender);auto match=dynamic_cast<DialogueAudioMatch^>(safe_cast<OdysseyDataGrid^>(grid)->RowItem(e->RowIndex));if(match!=nullptr)session_->Seek(match->Start);else if(dynamic_cast<DirectionRow^>(safe_cast<OdysseyDataGrid^>(grid)->RowItem(e->RowIndex))!=nullptr)session_->Seek(safe_cast<DirectionRow^>(safe_cast<OdysseyDataGrid^>(grid)->RowItem(e->RowIndex))->Start);else{auto row=dynamic_cast<ScreenplayRow^>(safe_cast<OdysseyDataGrid^>(grid)->RowItem(e->RowIndex));if(row!=nullptr&&row->Start.HasValue)session_->Seek(row->Start.Value);}}
    void ProductionWorkflowControl::PositionChanged(Object^,EventArgs^)
    {
        if(generateButton_!=nullptr)generateButton_->Enabled=CanCommand("generate");
        RefreshSpeedButtons();
        if(frameNumber_!=nullptr){bindingFrame_=true;try{frameNumber_->Value=Decimal(Math::Max(0.0,Math::Min(Decimal::ToDouble(frameNumber_->Maximum),Math::Round(session_->Position*session_->Project->FramesPerSecond))));}finally{bindingFrame_=false;}}
        if(matches_->IsCurrentCellInEditMode||directions_->IsCurrentCellInEditMode)return;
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
        if(directions_->Visible){directions_->ClearSelection();directions_->CurrentCell=nullptr;}
        if(index<0) { if(matches_->Visible)matches_->CurrentCell=nullptr; script_->HighlightDialogue(nullptr); return; }
        auto row=matches_->Rows[index];
        if(matches_->Visible){matches_->CurrentCell=row->Cells[0];row->Selected=true;if(matches_->Height>matches_->ColumnHeadersHeight+48)matches_->FirstDisplayedScrollingRowIndex=Math::Max(0,index-2);}
        String^ id=safe_cast<DialogueAudioMatch^>(row->DataBoundItem)->DialogueId;script_->HighlightDialogue(id);
        if(directions_->Visible)for each(DataGridViewRow^ direction in directions_->Rows)
        {
            auto cue=dynamic_cast<DirectionRow^>(direction->DataBoundItem);
            if(cue==nullptr||cue->DialogueId!=id||session_->Position<cue->Start||session_->Position>=cue->End)continue;
            if(directions_->CurrentCell==nullptr){directions_->CurrentCell=direction->Cells[0];if(directions_->Height>directions_->ColumnHeadersHeight+48)directions_->FirstDisplayedScrollingRowIndex=Math::Max(0,direction->Index-1);}
            direction->Selected=true;
        }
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
        if(!File::Exists(production_->ScriptPath)) throw gcnew InvalidOperationException(state_->Text);
        Start("audio",gcnew array<String^>{audio}); WaitForProcessing();
        if(production_->Manifest->Clips->Count!=1) throw gcnew InvalidOperationException(state_->Text);
        Start("generate",nullptr); WaitForProcessing();
        if(!File::Exists(production_->ClipPath(production_->Manifest->Clips[0],"curves.csv"))) throw gcnew InvalidOperationException(state_->Text);
        if(session_->Animation==nullptr || session_->Audio==nullptr || session_->FilePath!=production_->ClipPath(production_->Manifest->Clips[0],"recording.json"))
            throw gcnew InvalidOperationException("Create animation did not load the new recording into the lower animation workspace: "+state_->Text);
        for each(Control^ button in actions_->Controls) if(safe_cast<String^>(button->Tag)=="script" && !button->Enabled)
            throw gcnew InvalidOperationException("Add script became disabled after animation generation.");
        auto generated=gcnew Bitmap(Width,Height);
        try { DrawToBitmap(generated,Rectangle(0,0,Width,Height)); generated->Save(Path::Combine(directory,"generated-animation.png")); } finally { delete generated; }
        PreviewSelected(); WaitForProcessing();
        if(session_->Animation==nullptr || session_->Audio==nullptr) throw gcnew InvalidOperationException(state_->Text);
        Verify(directory); File::WriteAllText(Path::Combine(directory,"ui-pipeline.txt"),"PASS: script import, audio addition, matching, alignment, curve export and preview used the asynchronous UI processing path; Create animation loaded audio and curves immediately, opened the separate animation window, and kept Add script enabled.");
    }
    void ProductionWorkflowControl::Verify(String^ directory)
    {
        ShowScreenplay();PerformLayout();tabs_->PerformLayout();

        int originalTab=tabs_->SelectedIndex;
        tabs_->SelectedIndex=1;PerformLayout();tabs_->PerformLayout();
        if(Width<900 || Height<400 || matches_->Width<260) throw gcnew InvalidOperationException(String::Format("Production layout is clipped: workspace {0} x {1}, matched grid width {2}.",Width,Height,matches_->Width));
        auto matchedPage=tabs_->TabPages[1];
        int contentInset=OdysseyThemeManager::Scale(tabs_,OdysseyControlSettings::Current->ContentInset);
        Control^ matchedHost=matches_;
        while(matchedHost!=nullptr&&matchedHost->Parent!=matchedPage)matchedHost=matchedHost->Parent;
        String^ matchedGeometry=String::Format("DPI={0}; configured inset={1}; padding={2}; tab body={3}; page={4}; grid host={5}",tabs_->DeviceDpi,contentInset,matchedPage->Padding,tabs_->DisplayRectangle,matchedPage->Bounds,matchedHost==nullptr?Rectangle::Empty:matchedHost->Bounds);
        // Preset/collapsed layouts can leave an empty tab body. Padding still
        // applies, but there is no drawable interior to contain the grid yet.
        bool drawableBody=matchedPage->ClientSize.Width>2*contentInset&&matchedPage->ClientSize.Height>2*contentInset;
        bool outsideInset=matchedHost!=nullptr&&drawableBody&&(matchedHost->Left!=contentInset||matchedHost->Top!=contentInset||matchedHost->Right>matchedPage->ClientSize.Width-contentInset||matchedHost->Bottom>matchedPage->ClientSize.Height-contentInset);
        if(matchedPage->Padding!=System::Windows::Forms::Padding(contentInset)||matchedPage->Bounds!=tabs_->DisplayRectangle||matchedHost==nullptr||outsideInset)
            throw gcnew InvalidOperationException("Matched lines must occupy the configured inset below their tabs. "+matchedGeometry);
        File::WriteAllText(Path::Combine(directory,"matched-lines-layout.txt"),matchedGeometry);
        if(tabs_->TabPages->Count!=4||tabs_->TabPages[2]->Text!="LipSync Director Cues"||tabs_->TabPages[3]->Text!="Timing Tuning")throw gcnew InvalidOperationException("Unexpected document tab order.");
        auto matchedImage=gcnew Bitmap(Width,Height);try{DrawToBitmap(matchedImage,Rectangle(0,0,Width,Height));matchedImage->Save(Path::Combine(directory,"matched-lines-padding.png"));}finally{delete matchedImage;}

        ShowAnimation();
        if(!animationWindow_->Contains(animationModes_)||!animationWindow_->Visible||!dock_->Documents->Panel2Collapsed)throw gcnew InvalidOperationException("Animation must remain in its separate modeless editor window.");
        ShowOutput();
        if(dialogueSplit_->Panel2Collapsed||!animationWindow_->Contains(animationModes_))throw gcnew InvalidOperationException("Output must not move the animation editor.");
        if(dock_->Panels->ContainsKey("pipeline")||dock_->Panels->ContainsKey("output")||dock_->Panels->ContainsKey("character"))throw gcnew InvalidOperationException("Unexpected workspace panels.");
        tabs_->SelectedIndex=0;
        if(!dock_->DockingEnabled)throw gcnew InvalidOperationException("Workspace panels must support docking.");
        dock_->FloatPanel("preview");if(dock_->Panels["preview"]->Floating==nullptr)throw gcnew InvalidOperationException("The preview panel could not detach.");dock_->ReturnPanel("preview");
        if(tabs_->TabPages[0]->Controls->Count!=1 || !tabs_->TabPages[0]->Contains(script_))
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

    void ProductionWorkflowControl::ExecuteCommand(String^ command){auto button=gcnew OdysseyLipSync::UI::OdysseyButton();button->Tag=command;try{Command(button,EventArgs::Empty);}finally{delete button;}}
    bool ProductionWorkflowControl::CanCommand(String^ command){if(command=="advanced")return false;if(IsBusy||projectLoading_)return command=="cancel";if(command=="new"||command=="open"||command=="script")return true;if(command=="timing")return true;if(command=="audio")return production_!=nullptr;if(command=="play"||command=="pause"||command=="stop")return session_->Audio!=nullptr||session_->Animation!=nullptr;if(command=="listen"||command=="load"||command=="lip"||command=="remove")return production_!=nullptr&&Selected()!=nullptr;return production_!=nullptr&&Selected()!=nullptr&&character_->SelectedIndex>0;}
    void ProductionWorkflowControl::BuildProfessionalShell(){
        Controls->Remove(legacyLayout_);auto root=gcnew OdysseyLipSync::UI::OdysseyTableLayoutPanel();root->Dock=DockStyle::Fill;root->ColumnCount=1;root->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Percent,100));root->RowCount=4;root->RowStyles->Add(gcnew RowStyle(SizeType::Absolute,30));root->RowStyles->Add(gcnew RowStyle(SizeType::Absolute,72));root->RowStyles->Add(gcnew RowStyle(SizeType::Percent,100));root->RowStyles->Add(gcnew RowStyle(SizeType::Absolute,72));root->Padding=System::Windows::Forms::Padding(6,6,6,0);Controls->Add(root);
        auto documents=gcnew OdysseyLipSync::UI::OdysseyPanel();documents->Dock=DockStyle::Fill;documents->Tag="panel-shell";for each(TabPage^ page in tabs_->TabPages)page->Padding=System::Windows::Forms::Padding(4,6,4,4);tabs_->TabPages[0]->Controls->Clear();tabs_->TabPages[0]->Controls->Add(OdysseyLipSync::UI::OdysseyScrollHost::Wrap(script_));
        graph_->UseWorkspaceTabs();animationModes_=gcnew OdysseyTabControl();animationModes_->AnimationEditorIcons=true;for each(String^ name in gcnew array<String^>{"Dope Sheet","Curve Editor","FDS Controls","Overlay"})animationModes_->TabPages->Add(gcnew TabPage(name));animationModes_->TabPages[1]->Controls->Add(graph_);animationModes_->SelectedIndex=1;animationModes_->SelectedIndexChanged+=gcnew EventHandler(this,&ProductionWorkflowControl::AnimationMode);auto returned=gcnew TabPage("Unreal return");feedback_=gcnew UnrealFeedbackControl();returned->Controls->Add(feedback_);animationModes_->TabPages->Add(returned);
        tabs_->SelectedIndexChanged+=gcnew EventHandler(this,&ProductionWorkflowControl::DocumentTabChanged);
        outputDocument_=gcnew OdysseyOutputView();outputView_=outputDocument_;output_->TextChanged+=gcnew EventHandler(this,&ProductionWorkflowControl::OutputChanged);
        auto animationHost=gcnew OdysseyPanel();animationHost->Dock=DockStyle::Fill;
        dock_=gcnew OdysseyDockManager(documents,animationHost);dock_->StandaloneAnimation=true;root->Controls->Add(dock_,0,2);leftColumn_=gcnew OdysseyPanel();dock_->SetFixedLeftContent(leftColumn_);
        animationWindow_=gcnew AnimationEditorWindow();animationWindow_->Controls->Add(animationModes_);OdysseyThemeManager::Apply(animationWindow_);
        dialogueSplit_=gcnew OdysseyLipSync::UI::OdysseySplitContainer();dialogueSplit_->Dock=DockStyle::Fill;dialogueSplit_->Orientation=Orientation::Horizontal;
        dialogueSplit_->Size=Drawing::Size(650,400);dialogueSplit_->SplitterDistance=235;dialogueSplit_->SplitterWidth=OdysseyThemeManager::Scale(dialogueSplit_,4);
        dialogueSplit_->FixedPanel=FixedPanel::Panel2;dialogueSplit_->Panel1MinSize=0;dialogueSplit_->Panel2MinSize=0;
        dialogueSplit_->Panel1->Controls->Add(tabs_);dialogueSplit_->Panel2->Controls->Add(outputDocument_);dialogueSplit_->Panel2Collapsed=true;outputHeight_=150;
        outputDocument_->CloseRequested+=gcnew EventHandler(this,&ProductionWorkflowControl::HideOutput);
        outputDocument_->Leave+=gcnew EventHandler(this,&ProductionWorkflowControl::OutputLeave);
        auto dialogueBody=gcnew OdysseyLipSync::UI::OdysseyPanel();dialogueBody->Dock=DockStyle::Fill;dialogueBody->Controls->Add(dialogueSplit_);
        outputToggle_=gcnew OdysseyButton();outputToggle_->Text="Output";outputToggle_->AccessibleName="Toggle Output log";outputToggle_->Dock=DockStyle::Bottom;outputToggle_->Height=24;outputToggle_->Click+=gcnew EventHandler(this,&ProductionWorkflowControl::ToggleOutputClick);dialogueBody->Controls->Add(outputToggle_);
        dock_->AddPanel("dialogue","Dialogue System",dialogueBody,"Documents");

        auto project=gcnew OdysseyLipSync::UI::OdysseyPanel();project->Dock=DockStyle::Fill;assets_=gcnew OdysseySidebarTreeView();assets_->AfterExpand+=gcnew TreeViewEventHandler(this,&ProductionWorkflowControl::ProjectRootChanged);assets_->AfterCollapse+=gcnew TreeViewEventHandler(this,&ProductionWorkflowControl::ProjectRootChanged);assets_->AfterSelect+=gcnew TreeViewEventHandler(this,&ProductionWorkflowControl::AssetSelected);assets_->NodeMouseClick+=gcnew TreeNodeMouseClickEventHandler(this,&ProductionWorkflowControl::AssetClicked);assets_->NodeMouseDoubleClick+=gcnew TreeNodeMouseClickEventHandler(this,&ProductionWorkflowControl::AssetActivated);assets_->AllowDrop=true;assets_->DragEnter+=gcnew DragEventHandler(this,&ProductionWorkflowControl::DragAsset);assets_->DragDrop+=gcnew DragEventHandler(this,&ProductionWorkflowControl::DropAsset);auto assetMenu=gcnew OdysseyLipSync::UI::OdysseyContextMenu();assetMenu->Renderer=gcnew OdysseyFlatRenderer();for each(String^ command in gcnew array<String^>{"Open asset","Reload recording","Add script","Add audio","Remove recording","Expand all","Collapse all"}){auto item=gcnew OdysseyLipSync::UI::OdysseyMenuItem(command);item->Click+=gcnew EventHandler(this,&ProductionWorkflowControl::AssetMenu);assetMenu->Items->Add(item);}assetMenu->Opening+=gcnew CancelEventHandler(this,&ProductionWorkflowControl::AssetMenuOpening);assets_->ContextMenuStrip=assetMenu;project->Controls->Add(OdysseyLipSync::UI::OdysseyScrollHost::Wrap(assets_));queue_->Visible=false;projectPanel_=dock_->AddFixedPanel("project","Project Explorer",project);projectPanel_->Dock=DockStyle::Top;leftColumn_->Controls->Add(projectPanel_);leftColumn_->SizeChanged+=gcnew EventHandler(this,&ProductionWorkflowControl::UpdateLeftPanels);pipelineWorker_=gcnew BackgroundWorker();pipelineWorker_->DoWork+=gcnew DoWorkEventHandler(this,&ProductionWorkflowControl::ReadPipeline);pipelineWorker_->RunWorkerCompleted+=gcnew RunWorkerCompletedEventHandler(this,&ProductionWorkflowControl::PipelineReady);
        auto viewport=gcnew OdysseyLipSync::UI::OdysseyPanel();viewport->Dock=DockStyle::Fill;viewport->Controls->Add(face_);auto viewportBar=gcnew OdysseyToolBar();viewportBar_=viewportBar;viewportBar->Tag="preview-toolbar";viewportBar->AutoSize=false;viewportBar->Height=OdysseyThemeManager::Scale(viewportBar,40);viewportBar->Padding=System::Windows::Forms::Padding(OdysseyThemeManager::Scale(viewportBar,4));viewportBar->ImageScalingSize=Drawing::Size(24,24);face_->DetailLevelsChanged+=gcnew EventHandler(this,&ProductionWorkflowControl::ViewportLevelsChanged);viewportBar->Dock=DockStyle::Top;viewportBar->ShowItemToolTips=false;viewportBar->CanOverflow=true;viewportBar->LayoutStyle=ToolStripLayoutStyle::HorizontalStackWithOverflow;for each(String^ name in gcnew array<String^>{"Mesh","Lashes","Points","Topology","Overlays","Reset"}){auto b=gcnew OdysseyLipSync::UI::OdysseyToolbarButton(name);b->Tag=name;b->DisplayStyle=ToolStripItemDisplayStyle::Image;b->AccessibleName=name=="Mesh"?"Show mesh surface":name=="Lashes"?"Show eyelashes":name;b->Image=OdysseyIconRegistry::GetViewport(name,24);b->AutoSize=false;b->Margin=System::Windows::Forms::Padding(0);b->Size=Drawing::Size(OdysseyThemeManager::Scale(viewportBar,32),OdysseyThemeManager::Scale(viewportBar,32));b->Checked=name=="Topology"||name=="Overlays";b->ToolTipText=name=="Reset"?"Reset camera. Right drag: pan. Ctrl + left drag: orbit. Ctrl + wheel: FOV.":name;b->Click+=gcnew EventHandler(this,&ProductionWorkflowControl::ViewportCommand);viewportBar->Items->Add(b);}viewportBar->Items->Add(gcnew OdysseyLipSync::UI::OdysseyMenuSeparator());viewportBar->Items->Add(gcnew ToolStripLabel("LOD"));for(int level=1;level<=4;++level){auto b=gcnew OdysseyLipSync::UI::OdysseyToolbarButton(level.ToString());b->Tag="LOD"+level.ToString();b->AccessibleName="Detail level "+level.ToString()+(level==1?" (highest detail)":"");b->AutoSize=false;b->Margin=System::Windows::Forms::Padding(0);b->Size=Drawing::Size(OdysseyThemeManager::Scale(viewportBar,32),OdysseyThemeManager::Scale(viewportBar,32));b->Checked=level==face_->DetailLevel;b->Click+=gcnew EventHandler(this,&ProductionWorkflowControl::ViewportCommand);viewportBar->Items->Add(b);}
        auto mouth=gcnew OdysseyLipSync::UI::OdysseyToolbarButton("Mouth");
        mouth->Tag="Mouth";mouth->AccessibleName="Focus on mouth";
        mouth->DisplayStyle=ToolStripItemDisplayStyle::Text;
        mouth->Click+=gcnew EventHandler(this,&ProductionWorkflowControl::ViewportCommand);
        viewportBar->Items->Add(mouth);
        viewport->Controls->Add(viewportBar);dock_->AddPanel("preview","Character Preview",viewport,"Documents");
        auto properties=gcnew OdysseyLipSync::UI::OdysseyPanel();properties->Dock=DockStyle::Fill;properties->Padding=System::Windows::Forms::Padding(2);facialSetup_=gcnew FacialSetupControl(session_);facialSetup_->StatusChanged+=gcnew System::Action<String^>(this,&ProductionWorkflowControl::SetPreviewStatus);facialSetup_->GenerationChanged+=gcnew EventHandler(this,&ProductionWorkflowControl::GenerationEdited);facialSetup_->Command+=gcnew System::Action<String^>(this,&ProductionWorkflowControl::ForwardSetupCommand);properties->Controls->Add(facialSetup_);facialPanel_=dock_->AddFixedPanel("inspector","Facial Expression Control",properties);dock_->SetFixedRightContent(facialPanel_,384);facialPanel_->Dock=DockStyle::Top;facialPanel_->Parent->ClientSizeChanged+=gcnew EventHandler(this,&ProductionWorkflowControl::UpdateFacialPanel);facialSetup_->FacialLayoutChanged+=gcnew EventHandler(this,&ProductionWorkflowControl::UpdateFacialPanel);characterPanel_->Padding=System::Windows::Forms::Padding(6);safe_cast<OdysseyPanel^>(characterPanel_)->ShowFrame=true;characterPanel_->AutoSize=true;safe_cast<Panel^>(characterPanel_)->AutoSizeMode=System::Windows::Forms::AutoSizeMode::GrowAndShrink;characterPanel_->Dock=DockStyle::Top;leftColumn_->Controls->Add(characterPanel_);speechWindow_=gcnew SpeechEditorWindow(session_,facialSetup_);projectPanel_->BringToFront();UpdateLeftPanels(nullptr,EventArgs::Empty);UpdateFacialPanel(nullptr,EventArgs::Empty);
        auto waveformTools=gcnew OdysseyFlowLayoutPanel();waveformTools->Name="waveform-toolbar";waveformTools->AccessibleName="Waveform tools";waveformTools->Dock=DockStyle::Fill;waveformTools->WrapContents=false;waveformTools->Margin=System::Windows::Forms::Padding(3,0,3,0);waveformTools->Padding=System::Windows::Forms::Padding(0,3,0,3);root->Controls->Add(waveformTools,0,0);
        waveform_->Compact=true;waveform_->PlaybackOverlay=true;waveform_->MinimumSize=Drawing::Size(80,32);waveform_->Dock=DockStyle::Fill;root->Controls->Add(waveform_,0,1);tips_=gcnew OdysseyLipSync::UI::OdysseyToolTip();auto transport=gcnew OdysseyLipSync::UI::OdysseyFlowLayoutPanel();transport->Dock=DockStyle::None;transport->WrapContents=false;transport->AutoSize=true;transport->AutoSizeMode=System::Windows::Forms::AutoSizeMode::GrowAndShrink;transport->Padding=System::Windows::Forms::Padding(0);transport->Margin=System::Windows::Forms::Padding(0,0,8,0);
        for each(String^ name in gcnew array<String^>{"listen","start","previousDialogue","play","pause","stop","nextDialogue","loop","previousKey","nextKey","subtitles","zoomOut","zoomIn","fit","follow","cancel"}){auto b=gcnew OdysseyButton();b->CompactSquare=true;b->Width=24;b->Height=24;b->Primary=name=="play";b->Margin=System::Windows::Forms::Padding(0,0,4,0);b->MediaPlaybackButton=true;b->PreserveImageColors=name!="follow";b->Image=OdysseyIconRegistry::GetMedia(name,20);b->Tag=name;b->AccessibleName=name;tips_->SetToolTip(b,name=="previousKey"?"Previous key":name=="nextKey"?"Next key":name=="previousDialogue"?"Previous dialogue":name=="nextDialogue"?"Next dialogue":name=="start"?"Return to beginning":name=="listen"?"Load selected recording":name=="subtitles"?"Subtitles (linked with OdysseyDNA)":name=="loop"?"Loop playback":name=="follow"?"Follow dialogue":name=="cancel"?"Cancel (operation)":name=="zoomIn"?"Zoom in":name=="zoomOut"?"Zoom out":name=="fit"?"Fit timeline":name);if(name=="loop")loopButton_=b;if(name=="subtitles")subtitleButton_=b;if(name=="follow")followButton_=b;if(name=="cancel")cancelButton_=b;b->Click+=gcnew EventHandler(this,&ProductionWorkflowControl::ViewportCommand);if(name=="play")b->MouseUp+=gcnew MouseEventHandler(this,&ProductionWorkflowControl::PlayContext);transport->Controls->Add(b);if(name=="previousKey"){frameNumber_=gcnew OdysseyNumericUpDown();frameNumber_->Name="current-frame";frameNumber_->Tag="compact-field";frameNumber_->Size=Drawing::Size(72,24);frameNumber_->Maximum=5184000;frameNumber_->AccessibleName="Current frame";frameNumber_->Margin=System::Windows::Forms::Padding(0,0,4,0);frameNumber_->ValueChanged+=gcnew EventHandler(this,&ProductionWorkflowControl::SeekFrame);transport->Controls->Add(frameNumber_);}}
        for each(String^ name in gcnew array<String^>{"autoKey","directions"}){auto b=gcnew OdysseyButton();b->Text=name=="autoKey"?"AutoKey":"Directions: On";b->Width=name=="autoKey"?64:100;b->CompactHeight=true;b->Height=24;b->FlatStyle=FlatStyle::Flat;b->FlatAppearance->BorderSize=1;b->UseVisualStyleBackColor=false;b->Margin=System::Windows::Forms::Padding(0,0,4,0);b->Tag=name;b->AccessibleName=name=="autoKey"?"AutoKey":"Use detected directions";b->Click+=gcnew EventHandler(this,&ProductionWorkflowControl::ViewportCommand);tips_->SetToolTip(b,name=="autoKey"?"AutoKey: seek, then adjust enabled facial controls to record keys. Green means off; red means recording keys.":"Include detected screenplay directions in playback and export. Manual expression keys remain active. Saved with this recording.");if(name=="autoKey"){transport->Controls->Add(b);autoKeyButton_=b;b->SemanticFace=true;}else {b->CompactHeight=true;b->Height=24;waveformTools->Controls->Add(b);directionsButton_=b;}}
        auto keyAll=gcnew OdysseyButton();keyAll->Text="Key All";keyAll->Name="key-all";keyAll->AccessibleName="Key all facial tracks";keyAll->CompactHeight=true;keyAll->Size=Drawing::Size(64,24);keyAll->Margin=System::Windows::Forms::Padding(0,0,4,0);keyAll->Click+=gcnew EventHandler(this,&ProductionWorkflowControl::KeyAllClick);tips_->SetToolTip(keyAll,"Set a key for every facial control at the current frame.");transport->Controls->Add(keyAll);
        auto setPose=gcnew OdysseyButton();setPose->Text="Set pose";setPose->Name="set-pose";setPose->AccessibleName="Set pose at current frame";setPose->CompactHeight=true;setPose->Size=Drawing::Size(64,24);setPose->Margin=System::Windows::Forms::Padding(0,0,4,0);setPose->Click+=gcnew EventHandler(this,&ProductionWorkflowControl::KeyAllClick);tips_->SetToolTip(setPose,"Set the current facial pose at the playhead.");transport->Controls->Add(setPose);
        speedButtons_=gcnew array<OdysseyButton^>(3);auto rates=gcnew array<double>{.5,1,2};auto captions=gcnew array<String^>{"0.5×","1×","2×"};
        for(int i=0;i<rates->Length;++i){auto button=gcnew OdysseyButton();button->Text=captions[i];button->CompactHeight=true;button->Size=Drawing::Size(40,24);button->Margin=System::Windows::Forms::Padding(0,0,4,0);button->Tag=rates[i];button->AccessibleName="Playback speed "+captions[i];button->Click+=gcnew EventHandler(this,&ProductionWorkflowControl::SpeedChanged);speedButtons_[i]=button;waveformTools->Controls->Add(button);}
        RefreshSpeedButtons();waveformTools->Controls->Add(transport);waveformTools->Controls->SetChildIndex(transport,0);
        keyframeBar_=gcnew KeyframeBar(session_);
        waveform_->LinkViewport(keyframeBar_->Viewport);
        root->CellPaint+=gcnew TableLayoutCellPaintEventHandler(this,&ProductionWorkflowControl::DrawWaveSeparator);
        keyframeBar_->ClearRequested+=gcnew EventHandler(this,&ProductionWorkflowControl::ClearManualKeys);keyframeBar_->OpenAnimation+=gcnew EventHandler(this,&ProductionWorkflowControl::OpenAnimationClick);keyframeBar_->Status+=gcnew System::Action<String^>(this,&ProductionWorkflowControl::SetPreviewStatus);root->Controls->Add(keyframeBar_,0,3);
        detail_->Visible=false;state_->Visible=false;OdysseyThemeManager::Apply(this);dock_->SetLayout("Default");
    }
    void ProductionWorkflowControl::AnimationMode(Object^,EventArgs^){int index=animationModes_->SelectedIndex;if(index==0||index==1||index==2||index==3){animationModes_->TabPages[index]->Controls->Add(graph_);graph_->SetView(index==0,index==3,index==2?"CTRL_expressions_":"");}}
    void ProductionWorkflowControl::ShowScreenplay(){dock_->ShowPanel("dialogue");tabs_->SelectedIndex=0;dock_->Documents->Panel1Collapsed=false;}
    void ProductionWorkflowControl::ShowDocument(String^ title,Control^ content)
    {
        TabPage^ selected=nullptr;
        for each(TabPage^ page in tabs_->TabPages)if(page->Controls->Contains(content)){selected=page;break;}
        if(selected==nullptr){selected=gcnew TabPage(title);content->Dock=DockStyle::Fill;selected->Controls->Add(content);tabs_->TabPages->Add(selected);OdysseyThemeManager::Apply(selected);}
        dock_->ShowPanel("dialogue");tabs_->SelectedTab=selected;dock_->Documents->Panel1Collapsed=false;content->Focus();
    }
    void ProductionWorkflowControl::OpenAnimationClick(Object^,EventArgs^){ShowAnimation();}
    void ProductionWorkflowControl::KeyAllClick(Object^,EventArgs^){try{facialSetup_->KeyAll();SetPreviewStatus("Keyed all facial tracks at the playhead.");}catch(Exception^ e){SetPreviewStatus(e->Message);}}
    void ProductionWorkflowControl::SeekFrame(Object^,EventArgs^){if(!bindingFrame_){session_->Pause();session_->Seek(Decimal::ToDouble(frameNumber_->Value)/session_->Project->FramesPerSecond);}}
    void ProductionWorkflowControl::PlayContext(Object^,MouseEventArgs^ e){if(e->Button==System::Windows::Forms::MouseButtons::Right)keyframeBar_->ShowTimeConfiguration();}
    void ProductionWorkflowControl::ShowSpeech(){if(speechWindow_==nullptr||speechWindow_->IsDisposed)return;auto owner=FindForm();if(!speechWindow_->Visible){if(owner!=nullptr&&owner->Location.X < -10000){speechWindow_->StartPosition=FormStartPosition::Manual;speechWindow_->Location=owner->Location;}speechWindow_->Show(owner);}speechWindow_->WindowState=FormWindowState::Normal;speechWindow_->Activate();}
    void ProductionWorkflowControl::ShowAnimation()
    {
        if(animationWindow_==nullptr||animationWindow_->IsDisposed)return;
        auto owner=FindForm();
        if(!animationWindow_->Visible)
        {
            if(owner!=nullptr&&owner->Location.X < -10000){animationWindow_->StartPosition=FormStartPosition::Manual;animationWindow_->Location=owner->Location;}
            OdysseyThemeManager::Apply(animationWindow_);animationWindow_->Show(owner);
        }
        if(animationWindow_->WindowState==FormWindowState::Minimized)animationWindow_->WindowState=FormWindowState::Normal;
        animationWindow_->Activate();animationModes_->Focus();
    }
    void ProductionWorkflowControl::ProjectRootChanged(Object^,TreeViewEventArgs^ e)
    {
        if(e->Node!=nullptr&&e->Node->Parent==nullptr)UpdateLeftPanels(nullptr,EventArgs::Empty);
    }
    void ProductionWorkflowControl::DrawWaveSeparator(Object^,TableLayoutCellPaintEventArgs^ e){
        if(e->Row!=1)return;
        auto bounds=e->CellBounds;
        e->Graphics->FillRectangle(OdysseyDrawing::Brush(OdysseyThemeManager::Palette->Separator),
            waveform_->Left,bounds.Bottom-1,waveform_->Width,1);
    }
    void ProductionWorkflowControl::UpdateFacialPanel(Object^,EventArgs^)
    {
        if(closing_||facialPanel_==nullptr||facialPanel_->IsDisposed||facialPanel_->Parent==nullptr||facialSetup_==nullptr||facialSetup_->IsDisposed)return;
        int preferred=facialPanel_->VerticalChrome+facialSetup_->Parent->Padding.Vertical+facialSetup_->FacialPreferredHeight;
        int height=Math::Max(1,Math::Min(preferred,facialPanel_->Parent->ClientSize.Height));
        if(facialPanel_->Height!=height)facialPanel_->Height=height;
    }
    void ProductionWorkflowControl::UpdateLeftPanels(Object^,EventArgs^)
    {
        if(projectPanel_==nullptr||leftColumn_==nullptr||assets_==nullptr)return;
        // Only the workspace root changes the viewport; child assets scroll within it.
        int rows=assets_->Nodes->Count>0&&!assets_->Nodes[0]->IsExpanded?1:8;
        int desired=projectPanel_->HeaderExtent+rows*assets_->ItemHeight+OdysseyThemeManager::Scale(this,12);
        int limit=Math::Max(OdysseyThemeManager::Scale(this,150),leftColumn_->ClientSize.Height-characterPanel_->Height);
        int height=Math::Min(desired,limit);if(projectPanel_->Height!=height)projectPanel_->Height=height;

    }
    void ProductionWorkflowControl::ShowOutput()
    {
        dock_->Documents->Panel1Collapsed=false;dialogueSplit_->Panel2Collapsed=false;
        int extent=dialogueSplit_->Height-dialogueSplit_->SplitterWidth;
        if(extent>1)dialogueSplit_->SplitterDistance=Math::Max(0,extent-Math::Min(outputHeight_,Math::Max(60,extent/2)));
        outputDocument_->Focus();
    }
    void ProductionWorkflowControl::HideOutput(Object^,EventArgs^)
    {if(!dialogueSplit_->Panel2Collapsed)outputHeight_=Math::Max(60,dialogueSplit_->Panel2->Height);dialogueSplit_->Panel2Collapsed=true;tabs_->Focus();}
    void ProductionWorkflowControl::ToggleOutput(){if(dialogueSplit_->Panel2Collapsed)ShowOutput();else HideOutput(nullptr,EventArgs::Empty);}
    void ProductionWorkflowControl::ToggleOutputClick(Object^,EventArgs^){ToggleOutput();}
    void ProductionWorkflowControl::OutputLeave(Object^,EventArgs^){if(!closing_&&IsHandleCreated&&!outputDocument_->Pinned)BeginInvoke(gcnew System::Action(this,&ProductionWorkflowControl::AutoHideOutput));}
    void ProductionWorkflowControl::AutoHideOutput(){if(!closing_&&!outputDocument_->Pinned&&!outputDocument_->ContainsFocus&&!outputToggle_->Focused)HideOutput(nullptr,EventArgs::Empty);}
    void ProductionWorkflowControl::DocumentTabChanged(Object^,EventArgs^)
    {
        if(dock_==nullptr)return;
        activeMatch_=-2;PositionChanged(this,EventArgs::Empty);
    }
    void ProductionWorkflowControl::SetWorkspace(String^ name){dock_->SetLayout(name);if(name=="Phonetic Analysis"){ShowSpeech();}if(name=="Animation Authoring")ShowAnimation();if(name=="Screenplay Editing")ShowScreenplay();if(name=="Unreal Engine Export")ShowOutput();DocumentTabChanged(nullptr,EventArgs::Empty);}
    void ProductionWorkflowControl::TogglePanel(String^ id){if(id=="animation")ShowAnimation();else if(id=="speech")ShowSpeech();else dock_->TogglePanel(id);}
    void ProductionWorkflowControl::SaveLayout(){dock_->DialogueOutputVisible=!dialogueSplit_->Panel2Collapsed;dock_->DialogueOutputPinned=outputDocument_->Pinned;dock_->DialogueOutputHeight=dialogueSplit_->Panel2Collapsed?outputHeight_:dialogueSplit_->Panel2->Height;dock_->SaveLayout();}
    void ProductionWorkflowControl::RestoreLayout(){dock_->DialogueOutputPinned=true;dock_->DialogueOutputHeight=150;dock_->RestoreLayout();outputHeight_=dock_->DialogueOutputHeight;outputDocument_->Pinned=dock_->DialogueOutputPinned;if(dock_->DialogueOutputVisible)ShowOutput();}
    void ProductionWorkflowControl::OutputChanged(Object^,EventArgs^){if(outputView_!=nullptr){outputDocument_->LoadLog(output_->Text);}}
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
        if(autoKeyButton_!=nullptr){autoKeyButton_->Enabled=!busy&&!HasBackgroundWork;autoKeyButton_->BackColor=session_->AutoKey?OdysseyThemeManager::Palette->AutoKeyOn:OdysseyThemeManager::Palette->AutoKeyOff;autoKeyButton_->ForeColor=OdysseyThemeManager::Palette->BrandWhite;OdysseyThemeManager::SetAutoKeyCaption(FindForm(),session_->AutoKey);}
        if(directionsButton_!=nullptr){directionsButton_->Enabled=!busy&&!HasBackgroundWork&&session_->Animation!=nullptr;directionsButton_->ForeColor=session_->UseDetectedDirections?OdysseyThemeManager::Palette->ActiveText:OdysseyThemeManager::Palette->Icon;directionsButton_->Text=session_->UseDetectedDirections?"Directions: On":"Directions: Off";directionsButton_->BackColor=session_->UseDetectedDirections?OdysseyThemeManager::Palette->Accent:OdysseyThemeManager::Palette->Secondary;}
        if(cancelButton_!=nullptr){cancelButton_->Enabled=busy||HasBackgroundWork;String^ text="Cancel ("+(busy?operation:OperationName)+")";if(tips_->GetToolTip(cancelButton_)!=text)tips_->SetToolTip(cancelButton_,text);}
        auto buttons=gcnew array<Button^>{subtitleButton_,followButton_,loopButton_};auto states=gcnew array<bool>{session_->ShowSubtitles,followDialogue_->Checked,session_->LoopPlayback};auto names=gcnew array<String^>{"subtitles","follow","loop"};
        for(int i=0;i<buttons->Length;++i){auto button=dynamic_cast<OdysseyButton^>(buttons[i]);if(button!=nullptr&&button->Primary!=states[i]){button->Primary=states[i];button->Image=button->PreserveImageColors?OdysseyIconRegistry::GetMedia(names[i],20):OdysseyIconRegistry::Get((states[i]?"inverse:":"")+names[i],20);button->Invalidate();}}
    }
    void ProductionWorkflowControl::RefreshSpeedButtons(){
        if(speedButtons_==nullptr)return;
        for each(auto button in speedButtons_){bool selected=Math::Abs(session_->PlaybackRate-safe_cast<double>(button->Tag))<.0001;if(button->Primary!=selected){button->Primary=selected;button->Invalidate();}button->AccessibleDescription=selected?"Selected":"";}
    }
    void ProductionWorkflowControl::SpeedChanged(Object^ sender,EventArgs^){try{session_->PlaybackRate=safe_cast<double>(safe_cast<Button^>(sender)->Tag);RefreshSpeedButtons();}catch(Exception^ e){state_->Text=e->Message;}}

    void ProductionWorkflowControl::ViewportLevelsChanged(Object^,EventArgs^)
    {if(viewportBar_==nullptr||viewportBar_->IsDisposed)return;for each(ToolStripItem^ entry in viewportBar_->Items){auto button=dynamic_cast<ToolStripButton^>(entry);auto tag=dynamic_cast<String^>(entry->Tag);if(button!=nullptr&&tag!=nullptr&&tag->StartsWith("LOD")){int level=Int32::Parse(tag->Substring(3));button->Checked=level==face_->DetailLevel;button->Enabled=level<=face_->DetailLevelCount;}}}
    void ProductionWorkflowControl::ViewportCommand(Object^ sender,EventArgs^){String^ name;auto item=dynamic_cast<ToolStripItem^>(sender);name=item!=nullptr?safe_cast<String^>(item->Tag):safe_cast<String^>(safe_cast<Control^>(sender)->Tag);if(name=="cancel"){Cancel();EditorCommand("cancel");return;}if(projectLoading_)return;else if(name=="autoKey"){session_->AutoKey=!session_->AutoKey;RefreshTransport(false,"");}else if(name=="directions"){try{session_->UseDetectedDirections=!session_->UseDetectedDirections;}catch(Exception^ error){state_->Text=error->Message;}RefreshTransport(false,"");}else if(name=="follow")followDialogue_->Checked=!followDialogue_->Checked;else if(name=="Lashes")face_->ShowEyelashes=!face_->ShowEyelashes;else if(name=="Mesh")face_->ShowMesh=!face_->ShowMesh;else if(name->StartsWith("LOD")){face_->SelectDetailLevel(Int32::Parse(name->Substring(3)));ViewportLevelsChanged(nullptr,EventArgs::Empty);}else if(name=="Points")face_->ShowBoneMap=!face_->ShowBoneMap;else if(name=="Topology")face_->ShowTopology=!face_->ShowTopology;else if(name=="Overlays")face_->ShowOverlays=!face_->ShowOverlays;else if(name=="Reset")face_->ResetCamera();else if(name=="Mouth")face_->FocusMouth();else if(name=="start")session_->Seek(0);else if(name=="previousDialogue"||name=="nextDialogue")session_->SeekDialogue(name=="nextDialogue");else if(name=="previousKey"||name=="nextKey")session_->StepKey(name=="nextKey");else if(name=="loop")session_->LoopPlayback=!session_->LoopPlayback;else if(name=="subtitles")session_->ShowSubtitles=!session_->ShowSubtitles;else if(name=="zoomIn")waveform_->ZoomBy(1.25);else if(name=="zoomOut")waveform_->ZoomBy(.8);else if(name=="fit")waveform_->ResetView();else ExecuteCommand(name);if(item!=nullptr){auto b=dynamic_cast<ToolStripButton^>(item);if(b!=nullptr&&!name->StartsWith("LOD"))b->Checked=name=="Lashes"?face_->ShowEyelashes:name=="Mesh"?face_->ShowMesh:name=="Points"?face_->ShowBoneMap:name=="Topology"?face_->ShowTopology:name=="Overlays"?face_->ShowOverlays:false;}if(loopButton_!=nullptr){loopButton_->BackColor=session_->LoopPlayback?OdysseyThemeManager::Palette->Accent:OdysseyThemeManager::Palette->Secondary;subtitleButton_->BackColor=session_->ShowSubtitles?OdysseyThemeManager::Palette->Accent:OdysseyThemeManager::Palette->Secondary;}face_->Invalidate();}
    void ProductionWorkflowControl::RefreshAssets(){if(assets_==nullptr)return;auto selected=assets_->SelectedNode;String^ selectedTag=selected==nullptr?selectedId_:dynamic_cast<String^>(selected->Tag);String^ selectedGroup=selected==nullptr?"Audio":selected->Parent==nullptr?"":selected->Parent->Text;bool wasRefreshing=refreshing_;refreshing_=true;assets_->BeginUpdate();assets_->Nodes->Clear();auto root=assets_->Nodes->Add(production_==nullptr?"Workspace":WorkspaceName);auto scripts=root->Nodes->Add("Script");scripts->Tag="script";auto audio=root->Nodes->Add("Audio");auto lines=root->Nodes->Add("Matched dialogue");lines->Tag="matches";auto animations=root->Nodes->Add("Animation Assets");animations->Tag="animation";auto characters=root->Nodes->Add("Characters");characters->Tag="folder:Characters";auto references=root->Nodes->Add("Reference Videos");references->Tag="folder:Reference Videos";auto profiles=characters->Nodes->Add("Character profiles");auto exports=root->Nodes->Add("Exported Assets");exports->Tag="output";if(production_!=nullptr){if(!String::IsNullOrEmpty(production_->Manifest->ScriptName))scripts->Nodes->Add(production_->Manifest->ScriptName)->Tag="screenplay";for each(auto clip in production_->Manifest->Clips){audio->Nodes->Add(clip->Name)->Tag=clip->Id;if(assetKinds_!=nullptr&&assetKinds_->ContainsKey(clip->Id)&&(assetKinds_[clip->Id]&1))animations->Nodes->Add(clip->Name)->Tag=clip->Id;if(assetKinds_!=nullptr&&assetKinds_->ContainsKey(clip->Id)&&(assetKinds_[clip->Id]&2))exports->Nodes->Add(clip->Name+" / curves.csv")->Tag=clip->Id;}if(character_->SelectedIndex>0)characters->Nodes->Add(character_->Text);if(session_->Project->Rig!=nullptr)profiles->Nodes->Add("Active rig mapping");}root->Expand();scripts->Expand();audio->Expand();if(selectedTag!=nullptr)for each(TreeNode^ group in root->Nodes){if(dynamic_cast<String^>(group->Tag)==selectedTag)assets_->SelectedNode=group;for each(TreeNode^ child in group->Nodes)if(group->Text==selectedGroup && dynamic_cast<String^>(child->Tag)==selectedTag)assets_->SelectedNode=child;}assets_->EndUpdate();refreshing_=wasRefreshing;UpdatePipeline(nullptr,false);}
    void ProductionWorkflowControl::AssetSelected(Object^,TreeViewEventArgs^ e){if(refreshing_||IsBusy)return;auto id=dynamic_cast<String^>(e->Node->Tag);if(id==nullptr||id==selectedId_)return;for each(DataGridViewRow^ row in queue_->Rows){auto clip=dynamic_cast<Application::ProductionClip^>(row->Tag);if(clip!=nullptr&&clip->Id==id){queue_->CurrentCell=row->Cells[0];return;}}}
    void ProductionWorkflowControl::AssetActivated(Object^,TreeNodeMouseClickEventArgs^ e){if(IsBusy)return;auto id=dynamic_cast<String^>(e->Node->Tag);if(id!=nullptr && id->StartsWith("folder:") && production_!=nullptr){auto folder=Path::Combine(production_->DirectoryPath,id->Substring(7));if(Directory::Exists(folder))System::Diagnostics::Process::Start("explorer.exe","\""+folder+"\"");}else if(id=="script")ExecuteCommand("script");else if(id=="screenplay")ShowScreenplay();else if(id=="matches")tabs_->SelectedIndex=1;else if(id=="animation")ShowAnimation();else if(id=="output")ShowOutput();else if(id!=nullptr){for each(DataGridViewRow^ row in queue_->Rows){auto clip=dynamic_cast<Application::ProductionClip^>(row->Tag);if(clip!=nullptr&&clip->Id==id){queue_->CurrentCell=row->Cells[0];ExecuteCommand("listen");break;}}}}
    void ProductionWorkflowControl::AssetClicked(Object^,TreeNodeMouseClickEventArgs^ e)
    { if(e->Button==System::Windows::Forms::MouseButtons::Right)assets_->SelectedNode=e->Node; }
    void ProductionWorkflowControl::AssetMenuOpening(Object^,CancelEventArgs^)
    {
        auto node=assets_->SelectedNode;
        bool recording=node!=nullptr && node->Parent!=nullptr && node->Parent->Text=="Audio" && Selected()!=nullptr && safe_cast<String^>(node->Tag)==Selected()->Id;
        for each(ToolStripItem^ item in assets_->ContextMenuStrip->Items)if(item->Text=="Remove recording"||item->Text=="Reload recording")item->Enabled=recording && CanCommand(item->Text=="Reload recording"?"load":"remove");
    }
    void ProductionWorkflowControl::AssetMenu(Object^ sender,EventArgs^){String^ action=safe_cast<ToolStripItem^>(sender)->Text;if(action=="Expand all")assets_->ExpandAll();else if(action=="Collapse all")assets_->CollapseAll();else if(action=="Add script")ExecuteCommand("script");else if(action=="Add audio")ExecuteCommand("audio");else if(action=="Reload recording"){if(CanCommand("load"))ExecuteCommand("load");}else if(action=="Remove recording")ExecuteCommand("remove");else if(assets_->SelectedNode!=nullptr)AssetActivated(nullptr,gcnew TreeNodeMouseClickEventArgs(assets_->SelectedNode,System::Windows::Forms::MouseButtons::Left,2,0,0));}
    void ProductionWorkflowControl::DragAsset(Object^,DragEventArgs^ e){if(!IsBusy&&e->Data->GetDataPresent(DataFormats::FileDrop))e->Effect=DragDropEffects::Copy;}
    void ProductionWorkflowControl::DropAsset(Object^,DragEventArgs^ e){try{if(IsBusy||production_==nullptr)return;auto files=safe_cast<array<String^>^>(e->Data->GetData(DataFormats::FileDrop));if(files->Length==0)return;String^ ext=Path::GetExtension(files[0])->ToLowerInvariant();if(ext==".wav"||ext==".mp3")Start("audio",files);else if(files->Length==1&&(ext==".docx"||ext==".txt"||ext==".fountain"))Start("script",files);}catch(Exception^ error){state_->Text=error->Message;outputView_->Write("Error",error->Message);}}
    void ProductionWorkflowControl::UpdatePipeline(String^ message,bool failed){if(pipeline_==nullptr)return;if(message!=nullptr){int stage=job_=="export"?5:job_=="generate"?2:0;if(message->IndexOf("Align",StringComparison::OrdinalIgnoreCase)>=0)stage=1;if(message->IndexOf("bake",StringComparison::OrdinalIgnoreCase)>=0)stage=3;if(failed){pipelineFailure_=message;pipelineFailedStage_=stage;}else pipelineFailure_=nullptr;pipeline_->SetStage(stage,failed?PipelineState::Failed:PipelineState::Processing,message);return;}auto clip=Selected();++pipelineVersion_;if(production_==nullptr||clip==nullptr){for(int i=0;i<6;++i)pipeline_->SetStage(i,PipelineState::Pending,"Select a recording");return;}pipelinePending_=gcnew array<Object^>{pipelineVersion_,production_->ProjectFilePath,clip->Id};if(!pipelineWorker_->IsBusy){auto input=pipelinePending_;pipelinePending_=nullptr;OdysseyUiDispatcher::StartWorker(pipelineWorker_,input);}}
    void ProductionWorkflowControl::ReadPipeline(Object^,DoWorkEventArgs^ e){auto input=safe_cast<array<Object^>^>(e->Argument);auto states=gcnew array<PipelineState>(6);auto details=gcnew array<String^>(6);for(int i=0;i<6;++i)details[i]="No saved result";auto model=Application::ProductionWorkflow::Open(safe_cast<String^>(input[1]));Application::ProductionClip^ clip=nullptr;for each(auto c in model->Manifest->Clips)if(c->Id==safe_cast<String^>(input[2]))clip=c;if(clip==nullptr)return;int stage=0;try{String^ path=model->ClipPath(clip,"matches.json");if(File::Exists(path)){auto report=DialogueAudioMatchReport::FromJson(PerformanceResourceSerializer::ReadFile(path));int review=0;for each(auto row in report->Matches)if(row->NeedsReview)++review;states[0]=review>0?PipelineState::Warning:report->Matches->Count>0?PipelineState::Completed:PipelineState::Warning;details[0]=String::Format("{0} matched lines; {1} need review",report->Matches->Count,review);}stage=1;path=model->ClipPath(clip,"alignment.json");if(File::Exists(path)){auto alignment=ForcedAlignmentResult::FromJson(PerformanceResourceSerializer::ReadFile(path));states[1]=alignment->ReviewWords->Count>0?PipelineState::Warning:PipelineState::Completed;details[1]=String::Format("{0} aligned phonemes; {1} pronunciation reviews",alignment->Phonemes->Items->Count,alignment->ReviewWords->Count);}stage=4;path=model->ClipPath(clip,"recording.json");if(File::Exists(path)){auto project=DialogueProjectSerializer::Load(path);bool curves=project->Lines->Count>0&&project->Lines[0]->Animation!=nullptr&&project->Lines[0]->Animation->Curves->Count>0;for(int i=2;i<=4;++i){states[i]=curves?PipelineState::Completed:PipelineState::Warning;details[i]=curves?"Saved animation passed SDK resource validation":"Recording contains no animation curves";}if(!model->AnimationCurrent(clip))for(int i=2;i<=4;++i){states[i]=PipelineState::Invalidated;details[i]="Source or selected character changed. Create animation again.";}}stage=5;if(File::Exists(model->ClipPath(clip,"curves.csv"))&&File::Exists(model->ClipPath(clip,"unreal-audio.wav"))){states[5]=PipelineState::Completed;details[5]="Unreal CurveTable CSV and PCM audio exported";}if(File::Exists(model->ClipPath(clip,"alignment-stale.txt")))for(int i=1;i<6;++i){states[i]=PipelineState::Invalidated;details[i]="Transcript changed; regenerate dependent resources";}}catch(Exception^ error){states[stage]=PipelineState::Failed;details[stage]=error->Message;}e->Result=gcnew array<Object^>{input[0],states,details};}
    void ProductionWorkflowControl::PipelineReady(Object^,RunWorkerCompletedEventArgs^ e){if(closing_){delete pipelineWorker_;return;}if(e->Error==nullptr&&e->Result!=nullptr){auto result=safe_cast<array<Object^>^>(e->Result);if(safe_cast<int>(result[0])==pipelineVersion_){auto states=safe_cast<array<PipelineState>^>(result[1]);auto details=safe_cast<array<String^>^>(result[2]);for(int i=0;i<6;++i)pipeline_->SetStage(i,states[i],details[i]);String^ summary=String::Join("|",details);if(summary!=pipelineSummary_){pipelineSummary_=summary;for(int i=0;i<6;++i)if(states[i]!=PipelineState::Pending)outputView_->Write(states[i]==PipelineState::Failed?"Error":states[i]==PipelineState::Warning||states[i]==PipelineState::Invalidated?"Warning":"Info",details[i]);}if(pipelineFailure_!=nullptr)pipeline_->SetStage(pipelineFailedStage_,PipelineState::Failed,pipelineFailure_);else if(IsBusy)UpdatePipeline(state_->Text,false);}}else if(e->Error!=nullptr)outputView_->Write("Error",e->Error->Message);if(pipelinePending_!=nullptr){auto next=pipelinePending_;pipelinePending_=nullptr;OdysseyUiDispatcher::StartWorker(pipelineWorker_,next);}}
}}
