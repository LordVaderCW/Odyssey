#pragma once
#include "FacialSetupControl.h"
#include "TimelineControl.h"
namespace OdysseyLipSync { namespace Controls {
    public ref class SpeechEnvelopePlot sealed : Control {
    public:SpeechEnvelopePlot(Application::DocumentSession^ session);~SpeechEnvelopePlot();
    protected:virtual void OnPaint(PaintEventArgs^ e) override;
    private:Application::DocumentSession^ session_;Bitmap^ plot_;bool dirty_;int theme_;void DrawPlot(Graphics^ g);void RefreshPlot(Object^,EventArgs^);void RefreshPosition(Object^,EventArgs^);
    };
    public ref class SpeechEditorWindow sealed : Form {
    public:SpeechEditorWindow(Application::DocumentSession^ session,FacialSetupControl^ setup);~SpeechEditorWindow();
        property bool LivePreview {bool get(){return live_->Checked;}void set(bool value){live_->Checked=value;}}
        void RequestPreview();
    protected:virtual void OnFormClosing(FormClosingEventArgs^ e) override;virtual void OnVisibleChanged(EventArgs^ e) override;
    private:
        Odyssey::Classes::Systems::Dialogue::Phonetics::PhonemeResource^ previewPhones_;
        Application::DocumentSession^ session_;FacialSetupControl^ setup_;Control^ speechControls_;
        UI::OdysseyTabControl^ tabs_;array<TimelineControl^>^ timelines_;CheckBox^ live_;ComboBox^ sample_;ComboBox^ viseme_;Label^ status_;DataGridView^ phones_;
        System::ComponentModel::BackgroundWorker^ worker_;System::Windows::Forms::Timer^ debounce_;array<Object^>^ pending_;int version_;bool closing_,syncing_,binding_;Object^ line_;
        void QueuePreview(Object^,EventArgs^);void StartPreview(Object^,EventArgs^);void GeneratePreview(Object^,System::ComponentModel::DoWorkEventArgs^);void PreviewReady(Object^,System::ComponentModel::RunWorkerCompletedEventArgs^);
        void Command(Object^,EventArgs^);void SyncViewport(Object^,EventArgs^);void LoadPhones(Object^,EventArgs^);void SavePhones(Object^,EventArgs^);void PhoneSelected(Object^,EventArgs^);void VisemeSelected(Object^,EventArgs^);
    };
}}
