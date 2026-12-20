#pragma once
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
        array<double>^ Source;
        array<double>^ Original;
        String^ Caption;
    protected:
        virtual void OnPaint(PaintEventArgs^ e) override;
    private:
        void DrawSeries(Graphics^ g,array<double>^ values,Rectangle area,Color color);
    };
    public ref class AnimationGenerationForm sealed : public Form
    {
    public:
        AnimationGenerationForm(Application::ProductionManifest^ manifest,FacialAnimation^ animation,Odyssey::Classes::Systems::Dialogue::Phonetics::PhonemeResource^ phonemes);
        ~AnimationGenerationForm();
        property double Anticipation { double get(){return Decimal::ToDouble(lead_->Value)/1000;} }
        property int FrameRate { int get(){return rate_->SelectedIndex==1?30:60;} }
        property FacialInterpolation Interpolation { FacialInterpolation get(){return static_cast<FacialInterpolation>(mode_->SelectedIndex);} }
        property CurveGenerationSettings^ Settings { CurveGenerationSettings^ get(); }
    protected:
        virtual void OnFormClosed(FormClosedEventArgs^ e) override;
    private:
        CurveGenerationSettings^ sourceSettings_;
        NumericUpDown^ lead_;
        NumericUpDown^ reduction_;
        NumericUpDown^ inWeight_;
        NumericUpDown^ outWeight_;
        NumericUpDown^ inSlope_;
        NumericUpDown^ outSlope_;
        CheckBox^ custom_;
        ComboBox^ rate_;
        ComboBox^ mode_;
        ComboBox^ track_;
        Label^ state_;
        GenerationCurvePreview^ preview_;
        BackgroundWorker^ worker_;
        System::Windows::Forms::Timer^ debounce_;
        List<FacialCurve^>^ tracks_;
        Odyssey::Classes::Systems::Dialogue::Phonetics::PhonemeResource^ phonemes_;
        bool ready_,pending_,closed_;
        int revision_;
        NumericUpDown^ Number(TableLayoutPanel^ grid,String^ name,double value,double min,double max,int decimals);
        ComboBox^ Choice(TableLayoutPanel^ grid,String^ name,array<String^>^ choices,int selected);
        void AddRow(TableLayoutPanel^ grid,String^ name,Control^ control);
        void Changed(Object^ sender,EventArgs^ e);
        void StartPreview(Object^ sender,EventArgs^ e);
        void Sample(Object^ sender,DoWorkEventArgs^ e);
        void Sampled(Object^ sender,RunWorkerCompletedEventArgs^ e);
        void Reset(Object^ sender,EventArgs^ e);
    };
}}
