#pragma once
#include "../UI/OdysseyWindow.h"
#include "PlaybackScheduler.h"
#include "../Application/DocumentSession.h"
#include "../Application/RecentProjects.h"
#include "../Controls/ProductionWorkflowControl.h"
#include "../Controls/TimelineControl.h"
#include "ScreenplayForm.h"
#include "PluginsForm.h"
#include "../Controls/AnimationGraphControl.h"
#include "../Controls/FacialPreviewControl.h"
#include "RecordingPreviewForm.h"
#include "../Unreal/PreviewController.h"
using namespace System::ComponentModel;
using namespace System::Windows::Forms;
namespace OdysseyLipSync { namespace Forms {
    /// <summary>Application composition root. Data and playback belong to DocumentSession.</summary>
    public ref class MainForm sealed : public OdysseyLipSync::UI::OdysseyWindow, public UI::IDockPlaybackHost
    {
    public:
        MainForm();
        virtual bool HandlePlaybackKey(Control^ focusRoot,KeyEventArgs^ e,bool keyUp);
        virtual void ResetPlaybackKey(){spaceHeld_=false;}
        /// <summary>Opens a production or dialogue project by its JSON format, preserving pending edits.</summary>
        void OpenProject(String^ path);
        /// <summary>Opens the guided production workspace from its saved manifest.</summary>
        void OpenProduction(String^ path);
        /// <summary>Shows a prepared production and loads its selected clip through the normal asynchronous UI action.</summary>
        void PresentProduction(String^ path);
        /// <summary>Checks a real production in the guided UI without launching Unreal.</summary>
        void VerifyProduction(String^ path,String^ evidenceDirectory);
        /// <summary>Exercises the real OdysseyDNA command against the configured Unreal host.</summary>
        void VerifyUnrealPreview(String^ path,String^ evidenceDirectory);
        /// <summary>Tests the full guided background pipeline against explicitly supplied inputs.</summary>
        void VerifyProductionSources(String^ directory,String^ script,String^ audio);
        ~MainForm();
        /// <summary>Queues visible import, extraction, recognition and recording preview after the form opens.</summary>
        void PresentRecording(String^ screenplayPath, String^ audioPath, String^ outputDirectory);
        /// <summary>Opens an existing performance and its associated audio in the eye/brow editor.</summary>
        void PresentExpressions(String^ projectPath);
        /// <summary>Opens a saved performance in the main workspace with both independent editors.</summary>
        void PresentEditors(String^ projectPath);
        /// <summary>Opens a saved performance and launches the native dual head preview.</summary>
        void PresentMetaHuman(String^ projectPath);
        /// <summary>Runs off-screen layout/interoperability checks without opening user documents.</summary>
        void VerifyLayout(String^ evidenceDirectory);
        /// <summary>Exercises the real background recognition and match-review window on explicitly supplied fixtures.</summary>
        Odyssey::Classes::Systems::Dialogue::Alignment::DialogueAudioMatchReport^ VerifyMatching(String^ projectPath, String^ audioPath);
    protected:
        virtual void OnLoad(EventArgs^ e) override;
        virtual void OnResizeBegin(EventArgs^ e) override;
        virtual void OnResizeEnd(EventArgs^ e) override;
        virtual void OnResize(EventArgs^ e) override;
        virtual void OnKeyDown(KeyEventArgs^ e) override;
        virtual void OnKeyUp(KeyEventArgs^ e) override;
        virtual void OnDeactivate(EventArgs^ e) override;
    private:
        bool spaceHeld_;bool disposing_;
        Object^ loadingProject_;
        long long loadingRevision_;
        Exception^ lastProjectError_;
        void ProjectLoaded(RunWorkerCompletedEventArgs^ e);
        void WaitForProjectLoad();
        Application::DocumentSession^ session_;
        OdysseyLipSync::Controls::ProductionWorkflowControl^ production_;
        void ShowProduction();
        void ShowDialogueTools();
        Control^ dialogueTools_;
        void VerifyProjectOpening(String^ evidenceDirectory);
        void ProductionPreview(Object^ sender, EventArgs^ e);
        void BeginProductionPreview(Object^ sender, EventArgs^ e);
        bool pendingProductionPlay_;
        DateTime productionPreviewStarted_;
        MenuStrip^ menu_;
        Application::RecentProjects^ recentProjects_;
        ToolStripMenuItem^ recentMenu_;
        void RefreshRecentProjects(Object^ sender,EventArgs^ e);
        void OpenRecentProject(Object^ sender,EventArgs^ e);
        void ClearRecentProjects(Object^ sender,EventArgs^ e);
        void RememberProject(String^ path);
        ToolStrip^ toolbar_;
        UI::OdysseyCommandManager^ commands_;
        void RunCommand(String^ command);
        bool CanCommand(String^ command);
        bool CommandChecked(String^ command);

        StatusStrip^ status_;
        ToolStripStatusLabel^ statusText_;ToolStripStatusLabel^ versions_;String^ pluginVersion_;
        String^ versionPrefix_;String^ displayedPluginVersion_;
        UI::OdysseyToolStripProgressBar^ progress_;
        SplitContainer^ outer_;
        SplitContainer^ bottom_;
        SplitContainer^ inspectorSplit_;
        TabControl^ workspace_;
        TabControl^ reports_;
        TabControl^ explorers_;
        TreeView^ projectTree_;
        TreeView^ sceneTree_;
        TreeView^ characterTree_;
        ListView^ dialogueList_;
        TextBox^ filter_;
        RichTextBox^ screenplay_;
        OdysseyLipSync::UI::OdysseyPropertyInspector^ properties_;
        TextBox^ output_;
        ListView^ errors_;
        TextBox^ diagnostics_;
        OdysseyLipSync::Controls::FacialPreviewControl^ preview_;
        OdysseyLipSync::Controls::TimelineControl^ waveform_;
        Timer^ timer_;
        PlaybackScheduler^ scheduler_;
        long long maintenanceAt_;
        void UpdateTimerInterval();
        BackgroundWorker^ worker_;
        System::Threading::CancellationTokenSource^ speechCancellation_;
        ScreenplayForm^ screenplayWindow_;
        PluginsForm^ pluginsWindow_;
        RecordingPreviewForm^ recordingWindow_;
        Unreal::PreviewController^ unrealPreview_;
        String^ lastPreviewStatus_;
        bool launchMetaHuman_;
        Odyssey::Classes::Systems::Dialogue::Audio::PcmAudio^ lastMatchAudio_;
        String^ lastMatchProject_;
        String^ loadingReportPath_;
        String^ pendingEditor_;
        bool presentBothEditors_;
        String^ propertySnapshot_;
        String^ loadingPath_;
        String^ loadingLineId_;
        bool refreshing_;
        bool associateLoading_;
        bool productionActive_;
        bool verificationMode_;
        Odyssey::Classes::Systems::Dialogue::Alignment::DialogueAudioMatchReport^ lastMatch_;
        String^ job_;
        String^ generationSnapshot_;
        int generationIndex_;
        String^ presentationScript_;
        String^ presentationAudio_;
        String^ presentationDirectory_;
        String^ expressionProject_;
        void BeginPresentation(Object^ sender, EventArgs^ e);
        void BuildMenus();
        void BuildWorkspace();
        ToolStripMenuItem^ Menu(String^ text);
        void Item(ToolStripMenuItem^ parent, String^ text, String^ command, Keys shortcut, bool enabled);
        void Button(String^ text, String^ command);
        void Command(Object^ sender, EventArgs^ e);
        void Execute(String^ command);
        void OpenEditor(String^ command);
        void RefreshDocument(Object^ sender, EventArgs^ e);
        void RefreshCurves(Object^ sender,EventArgs^ e);
        void CapturePropertyBaseline(Object^ sender,EventArgs^ e);
        void RefreshPosition(Object^ sender, EventArgs^ e);
        void RefreshStatus();
        void SelectionChanged(Object^ sender, EventArgs^ e);
        void FilterChanged(Object^ sender, EventArgs^ e);
        void PropertiesChanged(Object^ sender, EventArgs^ e);
        void Tick(Object^ sender, EventArgs^ e);
        void Closing(Object^ sender, FormClosingEventArgs^ e);
        void LoadAudio(Object^ sender, DoWorkEventArgs^ e);
        void AudioLoaded(Object^ sender, RunWorkerCompletedEventArgs^ e);
        void ProcessingProgress(Object^ sender, ProgressChangedEventArgs^ e);
        void StartAudioLoad(String^ path, bool associate);
        void StartExport(String^ command,String^ path);
        void StartScreenplayImport(String^ path);
        void StartAudioMatch(String^ path);
        void ResetLayout();
        bool ConfirmSave();
        bool Save(bool saveAs);
        void ApplyScreenplay();
        void ScreenplayLeave(Object^ sender, EventArgs^ e);
        void Log(String^ message);
        void Report(Exception^ error);
        void ShowTimeline(String^ title, bool waveform);
    };
}}
