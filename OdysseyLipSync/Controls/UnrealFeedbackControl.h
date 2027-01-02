#pragma once
#include "../Unreal/FaceFeedback.h"
#include "AnimationGraphControl.h"
#include "../UI/OdysseyUI.h"
namespace OdysseyLipSync { namespace Controls {
    public ref class FeedbackTraceControl sealed : public Control {
    public: FeedbackTraceControl();void Append(Unreal::FaceFeedback^ frame,bool repaint);void Clear(){frames_->Clear();Channel=nullptr;Invalidate();}String^ Channel;
    protected: virtual void OnPaint(PaintEventArgs^ e) override;
    private: System::Collections::Generic::List<Unreal::FaceFeedback^>^ frames_;
    };
    public ref class UnrealFeedbackControl sealed : public UserControl {
    public:
        property bool ReturnEnabled {bool get(){return enabled_->Checked;}void set(bool value){enabled_->Checked=value;}}
        UnrealFeedbackControl();~UnrealFeedbackControl();void UpdateFeedback(Unreal::FaceFeedback^ frame){UpdateFeedback(frame,true);}void UpdateFeedback(Unreal::FaceFeedback^ frame,bool render);
    private:
        Unreal::FeedbackCapture^ capture_;Unreal::FaceFeedback^ latest_;Application::DocumentSession^ take_;
        UI::OdysseyDataGrid^ values_;FeedbackTraceControl^ trace_;UI::OdysseyTabControl^ views_;AnimationGraphControl^ graph_;
        UI::OdysseyButton^ record_;UI::OdysseyButton^ stop_;UI::OdysseyButton^ save_;Label^ status_;
        UI::OdysseyToolTip^ tips_;UI::OdysseyCheckBox^ enabled_;
        System::Windows::Forms::Timer^ clock_;
        void TickTake(Object^,EventArgs^);
        void ToggleReturn(Object^,EventArgs^);
        System::Collections::Generic::Dictionary<String^,int>^ rows_;DateTime painted_;
        System::ComponentModel::BackgroundWorker^ writer_;bool closing_,deferredVisuals_;
        void Record(Object^,EventArgs^);void Stop(Object^,EventArgs^);void Save(Object^,EventArgs^);void SelectChannel(Object^,EventArgs^);
        void Write(Object^,System::ComponentModel::DoWorkEventArgs^);void Written(Object^,System::ComponentModel::RunWorkerCompletedEventArgs^);
    };
}}
