#pragma once
#include "../UI/OdysseyWindow.h"
#include "../Controls/FacialSetupControl.h"
#include "../Application/ProductionWorkflow.h"
using namespace System::Windows::Forms;
using namespace System::Drawing;
using namespace System::ComponentModel;
using namespace Odyssey::Classes::Systems::Dialogue::Animation;
namespace OdysseyLipSync { namespace Forms {
    public ref class GenerationCurvePreview sealed : public Control
    {
    public:
        GenerationCurvePreview();
        array<double>^ Transition;
        void SetCurves(FacialCurve^ original,FacialCurve^ proposed,double duration);
        void ShowSeries(bool current,bool proposed);
        void Fit();
        property double Offset {double get(){return offset_;}}
        property double Span {double get(){return span_;}}
    protected:
        virtual void OnPaint(PaintEventArgs^ e) override;
        virtual void OnMouseDown(MouseEventArgs^ e) override;
        virtual void OnMouseUp(MouseEventArgs^ e) override;
        virtual void OnMouseMove(MouseEventArgs^ e) override;
        virtual void OnMouseLeave(EventArgs^ e) override;
        virtual void OnMouseWheel(MouseEventArgs^ e) override;
        virtual void OnMouseCaptureChanged(EventArgs^ e) override;
        virtual void OnResize(EventArgs^ e) override;
    private:
        FacialCurve^ original_;FacialCurve^ proposed_;
        array<PointF>^ before_;array<PointF>^ after_;
        bool current_,candidate_,panning_;
        int anchor_,hover_;
        double duration_,offset_,span_,panStart_;
        Rectangle Plot();
        void View(double start,double span);
        void ClearSamples();
        array<PointF>^ SampleLine(FacialCurve^ curve,Rectangle plot);
    };
    public ref class AnimationGenerationForm sealed : public OdysseyLipSync::UI::OdysseyWindow
    {
    public:
        AnimationGenerationForm(Application::ProductionManifest^ manifest,FacialAnimation^ animation,Odyssey::Classes::Systems::Dialogue::Phonetics::PhonemeResource^ phonemes);
        ~AnimationGenerationForm();
        property double Anticipation { double get(){return Decimal::ToDouble(lead_->Value)/1000;} }
        property int FrameRate { int get(){return rate_->SelectedIndex==1?30:60;} }
        property FacialInterpolation Interpolation { FacialInterpolation get(){return editor_->Mode;} }
        property CurveGenerationSettings^ Settings { CurveGenerationSettings^ get(); }
    protected:
        virtual void OnShown(EventArgs^ e) override;
        virtual void OnFormClosed(FormClosedEventArgs^ e) override;
    private:
        CurveGenerationSettings^ originalSettings_;
        FacialInterpolation originalMode_;
        double originalLead_;
        int originalRate_;
        NumericUpDown^ lead_;
        NumericUpDown^ reduction_;
        ComboBox^ rate_;
        OdysseyLipSync::Controls::SpeechCurveEditor^ editor_;
        UI::OdysseyPanelTitle^ graphTitle_;
        UI::OdysseyPanelTitle^ trackTitle_;
        UI::OdysseyToolTip^ tips_;
        UI::OdysseyButton^ revert_;
        CheckBox^ current_;
        CheckBox^ proposed_;
        Label^ currentCount_;
        Label^ proposedCount_;
        ComboBox^ track_;
        Label^ state_;
        GenerationCurvePreview^ preview_;
        BackgroundWorker^ worker_;
        System::Windows::Forms::Timer^ debounce_;
        List<FacialCurve^>^ tracks_;
        Odyssey::Classes::Systems::Dialogue::Phonetics::PhonemeResource^ phonemes_;
        bool ready_,pending_,closed_;
        int revision_,running_;
        void AddRow(TableLayoutPanel^ grid,String^ name,Control^ control);
        NumericUpDown^ Number(TableLayoutPanel^ grid,String^ name,double value,double min,double max,int decimals);
        void ToggleSeries(Object^ sender,EventArgs^ e);
        void FitTrack(Object^ sender,EventArgs^ e);
        void Changed(Object^ sender,EventArgs^ e);
        void StartPreview(Object^ sender,EventArgs^ e);
        void Sample(Object^ sender,DoWorkEventArgs^ e);
        void Sampled(Object^ sender,RunWorkerCompletedEventArgs^ e);
        void Reset(Object^ sender,EventArgs^ e);
    };
}}
