#pragma once
#include "FacialSetupControl.h"
#include "TimelineControl.h"
namespace OdysseyLipSync { namespace Controls {
    public ref class SpeechEnvelopePlot sealed : Control {
    public:
        property String^ Channel {void set(String^ value){channel_=value;RefreshPlot(nullptr,EventArgs::Empty);}}
        SpeechEnvelopePlot(Application::DocumentSession^ session);~SpeechEnvelopePlot();
    protected:virtual void OnMouseDown(MouseEventArgs^ e) override;
        virtual void OnPaint(PaintEventArgs^ e) override;
    private:String^ channel_;Application::DocumentSession^ session_;Bitmap^ plot_;bool dirty_;int theme_;void DrawPlot(Graphics^ g);void RefreshPlot(Object^,EventArgs^);void RefreshPosition(Object^,EventArgs^);
    };
    public ref class SpeechEditorWindow sealed : Form {
    public:SpeechEditorWindow(Application::DocumentSession^ session,FacialSetupControl^ setup);~SpeechEditorWindow();
        property bool LivePreview {bool get(){return live_->Checked;}void set(bool value){live_->Checked=value;}}
        void RequestPreview();
    protected:virtual void OnFormClosing(FormClosingEventArgs^ e) override;virtual void OnVisibleChanged(EventArgs^ e) override;
    private:
        Odyssey::Classes::Systems::Dialogue::Phonetics::PhonemeResource^ previewPhones_;
        Application::DocumentSession^ session_;FacialSetupControl^ setup_;Control^ speechControls_;
        UI::OdysseyToolTip^ tips_;
        UI::OdysseyPanelTitle^ transportTitle_;
        Odyssey::Classes::Systems::Dialogue::Visemes::VisemeProfile^ profile_;
        Odyssey::Classes::Systems::Dialogue::Phonetics::TimedPhoneme^ currentPhone_;
        void SyncSelection(Object^,EventArgs^);
        UI::OdysseyButton^ play_;
        UI::OdysseyButton^ apply_;
        UI::OdysseyButton^ loop_;
        Control^ navigation_;
        SpeechEnvelopePlot^ plot_;
        ComboBox^ channels_;
        UI::OdysseyTabControl^ tabs_;array<TimelineControl^>^ timelines_;CheckBox^ live_;ComboBox^ sample_;ComboBox^ viseme_;Label^ status_;DataGridView^ phones_;
        System::ComponentModel::BackgroundWorker^ worker_;System::Windows::Forms::Timer^ debounce_;array<Object^>^ pending_;int version_;bool closing_,binding_,hasPhones_,playing_,timingEdits_;
        void UpdateFooter();
        void TimingDirtyChanged(Object^,EventArgs^);
        void TimingEdited(Object^,DataGridViewCellEventArgs^);
        Object^ line_;
        void BuildPreview(TableLayoutPanel^ shell);
        void BuildWorkspace(TableLayoutPanel^ shell);
        void BuildFooter(TableLayoutPanel^ shell);
        UI::OdysseyButton^ MediaButton(Control^ parent,String^ icon,String^ command,String^ hint);
        void UpdateTransport(Object^,EventArgs^);
        void SourceSelected(Object^,EventArgs^);
        void ChannelSelected(Object^,EventArgs^);
        void TabSelected(Object^,EventArgs^);
        void QueuePreview(Object^,EventArgs^);void StartPreview(Object^,EventArgs^);void GeneratePreview(Object^,System::ComponentModel::DoWorkEventArgs^);void PreviewReady(Object^,System::ComponentModel::RunWorkerCompletedEventArgs^);
        void Command(Object^,EventArgs^);void LoadPhones(Object^,EventArgs^);void SavePhones(Object^,EventArgs^);void PhoneSelected(Object^,EventArgs^);void VisemeSelected(Object^,EventArgs^);
    };
}}
