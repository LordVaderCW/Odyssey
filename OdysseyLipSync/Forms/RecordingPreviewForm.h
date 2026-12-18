#pragma once
#include "../Application/DocumentSession.h"
#include "../Controls/TimelineControl.h"
#include "../Controls/FacialPreviewControl.h"
#include "../Controls/AnimationGraphControl.h"
#include "UpperFaceEditorForm.h"
using namespace System::ComponentModel;
using namespace System::Windows::Forms;
using namespace Odyssey::Classes::Systems::Dialogue::Alignment;
namespace OdysseyLipSync { namespace Forms {
    /// <summary>Recording-wide audition window with script candidates and an explicitly estimated articulation performance.</summary>
    public ref class RecordingPreviewForm sealed : public Form
    {
    public:
        RecordingPreviewForm(DialogueAudioMatchReport^ report, Odyssey::Classes::Systems::Dialogue::Audio::PcmAudio^ audio, String^ sourceAudio, String^ directory);
        /// <summary>Opens a view of the main document without generating or replacing resources.</summary>
        RecordingPreviewForm(Application::DocumentSession^ session);
        /// <summary>Sets reviewed candidates for the currently loaded recording, or clears them.</summary>
        void SetReport(DialogueAudioMatchReport^ report);
        /// <summary>Requests the owner's shared expression editor.</summary>
        event EventHandler^ UpperFaceRequested;
        ~RecordingPreviewForm();
    private:
        void PausePlayback(Object^ sender,EventArgs^ e);
        void StopPlayback(Object^ sender,EventArgs^ e);
        Application::DocumentSession^ session_;
        DialogueAudioMatchReport^ report_;
        String^ directory_;
        String^ sourceAudio_;
        DataGridView^ grid_;
        Label^ caption_;
        Label^ detail_;
        Label^ state_;
        Label^ summary_;
        UpperFaceEditorForm^ upperFaceWindow_;
        CheckBox^ loop_;
        Timer^ timer_;
        BackgroundWorker^ worker_;
        System::Threading::CancellationTokenSource^ cancellation_;
        DateTime lastStatus_;
        int activeMatch_;
        bool ready_, captured_, closePending_, ownsSession_;
        void InitializeView();
        void Begin(Object^ sender, EventArgs^ e);
        void Generate(Object^ sender, DoWorkEventArgs^ e);
        void Generated(Object^ sender, RunWorkerCompletedEventArgs^ e);
        void Tick(Object^ sender, EventArgs^ e);
        void Play(Object^ sender, EventArgs^ e);
        void Restart(Object^ sender, EventArgs^ e);
        void SaveCorrections(Object^ sender, EventArgs^ e);
        void EditUpperFace(Object^ sender, EventArgs^ e);
        void Seek(Object^ sender, EventArgs^ e);
        void SeekRow(Object^ sender, DataGridViewCellEventArgs^ e);
        void Closing(Object^ sender, FormClosingEventArgs^ e);
        void Capture();
        void SaveStatus(String^ state);
    };
}}
