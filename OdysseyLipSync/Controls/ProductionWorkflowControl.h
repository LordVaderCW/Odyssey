#pragma once
#include "KeyframeBar.h"
#include "SpeechEditor.h"
#include "../Application/ProductionWorkflow.h"
#include "../Application/ProjectLoader.h"
#include "TimelineControl.h"
#include "ScreenplayReadingControl.h"
#include "../UI/OdysseyDockManager.h"
#include "AnimationGraphControl.h"
#include "FacialPreviewControl.h"
#include "UnrealFeedbackControl.h"
#include "FacialSetupControl.h"
using namespace System::ComponentModel;
namespace OdysseyLipSync { namespace Controls {
    /// <summary>Guided production workspace; processing runs off the UI thread and playback shares DocumentSession.</summary>
    public ref class ProductionWorkflowControl sealed : public UserControl
    {
    public:
        ProductionWorkflowControl(Application::DocumentSession^ session);
        ~ProductionWorkflowControl();
        event EventHandler^ PreviewRequested;
        event EventHandler^ WorkspaceChanged;
        property String^ WorkspaceName { String^ get(); }
        property String^ WorkspacePath {String^ get(){return production_==nullptr?"":production_->ProjectFilePath;}}
        void NewWorkspace();
        void ExecuteCommand(String^ command);
        bool CanCommand(String^ command);
        void SetWorkspace(String^ name);
        void RefreshTransport(bool busy,String^ operation);
        void UpdateFeedback(Unreal::FaceFeedback^ frame){
            // Return affects the incoming face only. Keep outgoing preview and subtitle sync independent.
            if(!feedback_->ReturnEnabled)frame=nullptr;
            feedback_->UpdateFeedback(frame,!session_->VisualUpdatesSuspended);face_->SetFeedback(frame);
        }
        void TogglePanel(String^ id);
        bool PanelVisible(String^ id){return id=="animation"?animationWindow_!=nullptr&&animationWindow_->Visible:id=="character"?characterPanel_->Visible:dock_->IsPanelVisible(id);}
        property String^ WorkspaceLayout {String^ get(){return dock_->Preset;}}
        void WriteOutput(String^ level,String^ message){outputDocument_->Write(level,message);}
        void SaveLayout();
        void RestoreLayout();
        void ShowAnimation();
        void FocusProjectExplorer(){assets_->Focus();}
        void ShowSpeech();
        void ShowScreenplay();
        String^ ReadScreenplay();
        void ApplyScreenplay(String^ text,String^ expected,Action<Exception^>^ completed);
        void ShowDocument(String^ title,Control^ content);
        void ShowCharacter(){character_->Focus();}
        void ShowOutput();
        void ToggleOutput();
        property bool OutputVisible {bool get(){return !dialogueSplit_->Panel2Collapsed;}}
        void ShowProperties(){dock_->ShowPanel("inspector");BuildInspector();}
        event Action<String^>^ EditorCommand;

        void ResetWorkspace();
        property Func<bool>^ BeforePreview;
        /// <summary>Routes the Open action through the host's shared project loader.</summary>
        property Action<String^>^ ProjectOpenRequested;
        property bool IsBusy { bool get(); }
        property bool HasBackgroundWork {bool get(){return IsBusy||catalogWorker_->IsBusy||pipelineWorker_->IsBusy;}}
        property String^ AlignmentStatus {String^ get(){return detail_->Text;}}
        property String^ WorkspaceStatus {String^ get(){return state_->Text;}}
        property String^ OperationName {String^ get(){return facialSetup_!=nullptr&&facialSetup_->IsBusy?"editing expression key":generationWorker_->IsBusy?"saving generation settings":worker_->IsBusy?job_:"operation";}}
        property String^ ProcessingStatus {String^ get(){return facialSetup_!=nullptr&&facialSetup_->IsBusy?"Editing expression key…":generationWorker_->IsBusy?"Saving generation settings…":worker_->IsBusy?state_->Text:"Loading project resources…";}}
        void Cancel();
        void OpenProduction(String^ path);
        void InstallProject(Application::PreparedProject^ project);
        void SetProjectLoading(bool loading);
        void FollowSession();
        void Verify(String^ directory);
        /// <summary>Exercises the actual asynchronous import-to-preview UI path with explicit test inputs.</summary>
        void VerifyFromSources(String^ directory,String^ script,String^ audio);
        /// <summary>Invokes the same selected-recording preview action as the guided UI.</summary>
        void PreviewSelected();
        void ClearManualKeys(Object^,EventArgs^){EditorCommand("clearManualKeys");}
        /// <summary>Displays launch/readiness feedback from the native preview without blocking processing.</summary>
        void SetPreviewStatus(String^ message);
        /// <summary>Commits pending transcript edits before leaving or closing the production workspace.</summary>
        void SavePendingEdits();
        property bool HasWorkspace {bool get(){return production_!=nullptr;}}
        void SaveWorkspace(){SavePendingEdits();if(production_!=nullptr)production_->Save();}
    private:
        Application::DocumentSession^ session_;
        UI::OdysseyDockManager^ dock_;
        KeyframeBar^ keyframeBar_;SpeechEditorWindow^ speechWindow_;
        void OpenAnimationClick(Object^,EventArgs^);void KeyAllClick(Object^,EventArgs^);void PlayContext(Object^,MouseEventArgs^);
        Form^ animationWindow_;Panel^ leftColumn_;
        UI::OdysseyDockPanel^ facialPanel_;
        void UpdateFacialPanel(Object^,EventArgs^);
        List<UI::OdysseyDockPanel^>^ projectLoadingPanels_;
        UI::OdysseyTreeView^ assets_;
        Dictionary<String^,int>^ assetKinds_;
        UI::OdysseyPipeline^ pipeline_;
        BackgroundWorker^ catalogWorker_;array<Object^>^ catalogPending_;int catalogVersion_;
        void ReadCatalog(Object^ sender,DoWorkEventArgs^ e);void CatalogReady(Object^ sender,RunWorkerCompletedEventArgs^ e);
        BackgroundWorker^ pipelineWorker_;array<Object^>^ pipelinePending_;int pipelineVersion_;String^ pipelineSummary_;bool closing_;String^ pipelineFailure_;int pipelineFailedStage_;
        void ReadPipeline(Object^ sender,DoWorkEventArgs^ e);void PipelineReady(Object^ sender,RunWorkerCompletedEventArgs^ e);
        UI::OdysseyOutputView^ outputView_;
        UI::OdysseyOutputView^ outputDocument_;


        Odyssey::Classes::Systems::Dialogue::Script::DialogueProject^ screenplay_;
        FacialSetupControl^ facialSetup_;
        BackgroundWorker^ generationWorker_;
        array<Object^>^ generationPending_;
        array<Object^>^ generationActive_;
        bool applyingGeneration_;
        void QueueGeneration(Application::GenerationEditState^ settings,bool commit);
        void WriteGeneration(Object^,DoWorkEventArgs^);
        void GenerationReady(Object^,RunWorkerCompletedEventArgs^);
        void SessionGenerationChanged(Object^,EventArgs^);
        void GenerationEdited(Object^,EventArgs^);void ForwardSetupCommand(String^ command);
        array<UI::OdysseyButton^>^ speedButtons_;
        void RefreshSpeedButtons();
        ToolTip^ tips_;
        NumericUpDown^ frameNumber_;bool bindingFrame_;void SeekFrame(Object^,EventArgs^);
        Button^ followButton_;Button^ cancelButton_;Button^ autoKeyButton_;Button^ directionsButton_;
        Button^ loopButton_; Button^ subtitleButton_;Button^ generateButton_;
        void SpeedChanged(Object^ sender,EventArgs^ e);
        AnimationGraphControl^ graph_;
        UnrealFeedbackControl^ feedback_;
        FacialPreviewControl^ face_;
        UI::OdysseyTabControl^ animationModes_;
        Control^ legacyLayout_;
        Control^ characterPanel_;
        void BuildProfessionalShell();
        void RefreshAssets();
        void AssetSelected(Object^ sender,TreeViewEventArgs^ e);
        void AssetActivated(Object^ sender,TreeNodeMouseClickEventArgs^ e);
        void AssetMenu(Object^ sender,EventArgs^ e);
        void AssetClicked(Object^ sender,TreeNodeMouseClickEventArgs^ e);
        void AssetMenuOpening(Object^ sender,CancelEventArgs^ e);
        void DropAsset(Object^ sender,DragEventArgs^ e);
        void DragAsset(Object^ sender,DragEventArgs^ e);
        void OutputChanged(Object^ sender,EventArgs^ e);
        void BuildInspector();
        void SessionChanged(Object^ sender,EventArgs^ e);
        ToolStrip^ viewportBar_;
        void ViewportLevelsChanged(Object^ sender,EventArgs^ e);
        void ViewportCommand(Object^ sender,EventArgs^ e);
        void DocumentTabChanged(Object^ sender,EventArgs^ e);
        void UpdatePipeline(String^ message,bool failed);

        Application::ProductionWorkflow^ production_;
        Application::ProductionWorkflow^ completedModel_;
        BackgroundWorker^ worker_;
        System::Threading::CancellationTokenSource^ cancellation_;
        FlowLayoutPanel^ actions_;
        FlowLayoutPanel^ navigation_;
        TabControl^ tabs_;
        ScreenplayReadingControl^ script_;
        TextBox^ output_;
        Label^ heading_;
        ComboBox^ character_;
        void CharacterChanged(Object^ sender,EventArgs^ e);
        Label^ state_;
        Label^ detail_;
        ProgressBar^ progress_;
        DataGridView^ queue_;
        DataGridView^ matches_;
        DataGridView^ directions_;
        Label^ directionsStatus_;
        SplitContainer^ dialogueSplit_;
        Button^ outputToggle_;
        int outputHeight_;
        void HideOutput(Object^,EventArgs^);
        void ToggleOutputClick(Object^,EventArgs^);
        void OutputLeave(Object^,EventArgs^);
        void AutoHideOutput();
        Button^ saveDialogue_;
        Button^ saveCues_;
        bool dialogueDirty_;
        String^ scriptSnapshot_;
        Action<Exception^>^ writerCompleted_;
        String^ reportSnapshot_;
        String^ editingClipId_;
        Odyssey::Classes::Systems::Dialogue::Alignment::DialogueAudioMatchReport^ editReport_;
        void EditDialogue(Object^,DataGridViewCellEventArgs^);
        void ValidateDialogueCell(Object^,DataGridViewCellValidatingEventArgs^);
        void DialogueDataError(Object^,DataGridViewDataErrorEventArgs^);
        void SaveDialogueClick(Object^,EventArgs^);
        void RevertDialogueClick(Object^,EventArgs^);
        void SaveDialogue();
        DataGridView^ transcript_;
        Button^ saveTranscript_;
        TimelineControl^ waveform_;
        void DrawWaveSeparator(Object^,TableLayoutCellPaintEventArgs^);
        String^ job_;
        array<String^>^ paths_;
        String^ previewProject_;
        Object^ previewDocument_;
        long long previewRevision_;
        String^ previewSessionFile_;
        String^ selectedId_;
        String^ audioClipId_;
        Odyssey::Classes::Systems::Dialogue::Audio::PcmAudio^ followedAudio_;
        CheckBox^ followDialogue_;
        int activeMatch_;
        bool refreshing_;
        bool projectLoading_;
        bool transcriptDirty_;
        Button^ Action(FlowLayoutPanel^ parent,String^ label,String^ command);
        void Command(Object^ sender,EventArgs^ e);
        void Start(String^ job,array<String^>^ paths);
        void Work(Object^ sender,DoWorkEventArgs^ e);
        void Completed(Object^ sender,RunWorkerCompletedEventArgs^ e);
        void Progress(Object^ sender,ProgressChangedEventArgs^ e);
        void ReportProgress(String^ message);
        void RefreshQueue();
        void WaitForProcessing();
        void SelectClip(Object^ sender,EventArgs^ e);
        void EditTranscript(Object^ sender,DataGridViewCellEventArgs^ e);
        void ValidateTranscriptCell(Object^ sender,DataGridViewCellValidatingEventArgs^ e);
        void SeekMatch(Object^ sender,DataGridViewCellEventArgs^ e);
        Application::ProductionClip^ Selected();
        void SaveTranscript();
        void PositionChanged(Object^ sender,EventArgs^ e);
        void FollowChanged(Object^ sender,EventArgs^ e);
    };
}}
