#pragma once
#include "../Application/ProductionWorkflow.h"
#include "TimelineControl.h"
#include "ScreenplayReadingControl.h"
using namespace System::ComponentModel;
namespace OdysseyLipSync { namespace Controls {
    /// <summary>Guided production workspace; processing runs off the UI thread and playback shares DocumentSession.</summary>
    public ref class ProductionWorkflowControl sealed : public UserControl
    {
    public:
        ProductionWorkflowControl(Application::DocumentSession^ session);
        ~ProductionWorkflowControl();
        event EventHandler^ AdvancedRequested;
        event EventHandler^ PreviewRequested;
        event EventHandler^ WorkspaceChanged;
        property String^ WorkspaceName { String^ get(); }
        void NewWorkspace();
        void ResetWorkspace();
        property Func<bool>^ BeforePreview;
        /// <summary>Routes the Open action through the host's shared project loader.</summary>
        property Action<String^>^ ProjectOpenRequested;
        property bool IsBusy { bool get(); }
        void Cancel();
        void OpenProduction(String^ path);
        void FollowSession();
        void Verify(String^ directory);
        /// <summary>Exercises the actual asynchronous import-to-preview UI path with explicit test inputs.</summary>
        void VerifyFromSources(String^ directory,String^ script,String^ audio);
        /// <summary>Invokes the same selected-recording preview action as the guided UI.</summary>
        void PreviewSelected();
        /// <summary>Displays launch/readiness feedback from the native preview without blocking processing.</summary>
        void SetPreviewStatus(String^ message);
        /// <summary>Commits pending transcript edits before leaving or closing the production workspace.</summary>
        void SavePendingEdits();
    private:
        Application::DocumentSession^ session_;
        Application::ProductionWorkflow^ production_;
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
        Label^ time_;
        Label^ detail_;
        ProgressBar^ progress_;
        DataGridView^ queue_;
        DataGridView^ matches_;
        DataGridView^ transcript_;
        Button^ saveTranscript_;
        TimelineControl^ waveform_;
        String^ job_;
        array<String^>^ paths_;
        String^ previewProject_;
        String^ previewSnapshot_;
        String^ previewSessionFile_;
        String^ selectedId_;
        String^ audioClipId_;
        Odyssey::Classes::Systems::Dialogue::Audio::PcmAudio^ followedAudio_;
        CheckBox^ followDialogue_;
        int activeMatch_;
        bool refreshing_;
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
        void SeekMatch(Object^ sender,DataGridViewCellEventArgs^ e);
        Application::ProductionClip^ Selected();
        void SaveTranscript();
        void PositionChanged(Object^ sender,EventArgs^ e);
        void FollowChanged(Object^ sender,EventArgs^ e);
    };
}}
