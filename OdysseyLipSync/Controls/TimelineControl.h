#pragma once
#include "../Application/DocumentSession.h"
using namespace System::Drawing;
using namespace System::Windows::Forms;
namespace OdysseyLipSync { namespace Controls {
    /// <summary>GDI+ waveform/timeline viewport sharing the session's playback clock.</summary>
    public ref class TimelineControl : public Control
    {
    public:
        TimelineControl(Application::DocumentSession^ session, String^ label, bool waveform);
        ~TimelineControl();
        property bool Compact { bool get(){return compact_;} void set(bool value){if(compact_!=value){compact_=value;dirtyPlot_=true;Invalidate();}} }
        property bool PlaybackOverlay {bool get(){return playbackOverlay_;}void set(bool value){if(playbackOverlay_!=value){playbackOverlay_=value;dirtyPlot_=true;Invalidate();}}}
        property String^ PlaybackStatusText {String^ get(){return session_->IsPlaying?"Playing":session_->IsPaused?"Paused":"Stopped";}}
        property String^ PlaybackTimeText {String^ get(){return String::Format("{0:F2} / {1:F2} s",session_->Position,session_->Audio==nullptr&&session_->Animation==nullptr&&session_->SpeechPreview==nullptr?0.0:session_->Duration);}}
        property double SelectionStart;
        property double SelectionEnd;
        property Odyssey::Classes::Systems::Dialogue::Phonetics::PhonemeResource^ PreviewPhonemes {Odyssey::Classes::Systems::Dialogue::Phonetics::PhonemeResource^ get(){return previewPhones_;}void set(Odyssey::Classes::Systems::Dialogue::Phonetics::PhonemeResource^ value){previewPhones_=value;dirtyPlot_=true;Invalidate();}}
        event EventHandler^ ViewportChanged;
        property double ViewZoom {double get(){return zoom_;}}
        property double ViewOffset {double get(){return offset_;}}
        void SetViewport(double zoom,double offset){zoom_=Math::Max(1.0,Math::Min(256.0,zoom));offset_=Math::Max(0.0,Math::Min(session_->Duration-session_->Duration/zoom_,offset));dirtyPlot_=true;Invalidate();}
        void ResetView();
        void ZoomBy(double factor);
        void LoopRange(Object^ sender,EventArgs^ e);
        void ClearRange(Object^ sender,EventArgs^ e);
    protected:
        virtual void OnPaint(PaintEventArgs^ e) override;
        virtual void OnFontChanged(EventArgs^ e) override;
        virtual void OnMouseDown(MouseEventArgs^ e) override;
        virtual void OnMouseUp(MouseEventArgs^ e) override;
        virtual void OnMouseMove(MouseEventArgs^ e) override;
        virtual void OnMouseWheel(MouseEventArgs^ e) override;
        virtual void OnKeyDown(KeyEventArgs^ e) override;
    private:
        Odyssey::Classes::Systems::Dialogue::Phonetics::PhonemeResource^ previewPhones_;
        Application::DocumentSession^ session_;
        bool waveform_,compact_,playbackOverlay_;
        bool closing_;
        System::ComponentModel::BackgroundWorker^ peakWorker_;
        void CalculatePeaks(Object^ sender,System::ComponentModel::DoWorkEventArgs^ e);
        void PeaksReady(Object^ sender,System::ComponentModel::RunWorkerCompletedEventArgs^ e);

        bool scrubbing_,selecting_,dirtyPlot_;
        Bitmap^ plot_;
        float paintedPlayhead_;
        int themeRevision_;
        void DrawPlot(Graphics^ g);
        Rectangle OverlayBounds(bool counter);
        void DrawPlaybackOverlay(Graphics^ g);
        int PlotTop(){return Compact?Font->Height+1:2*Font->Height+12;}
        double zoom_, offset_,plotDuration_;
        array<float>^ peaks_;
        Odyssey::Classes::Systems::Dialogue::Audio::PcmAudio^ cachedAudio_;
        Odyssey::Classes::Systems::Dialogue::Visemes::VisemeProfile^ profile_;
        void RefreshData(Object^ sender, EventArgs^ e);
        void RefreshPosition(Object^ sender, EventArgs^ e);
        void RefreshDuration(Object^ sender,EventArgs^ e);
        double TimeAt(int x);
    };
}}
