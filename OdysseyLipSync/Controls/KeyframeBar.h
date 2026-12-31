#pragma once
#include "../Application/DocumentSession.h"
#include "../UI/OdysseyUI.h"
using namespace System;
using namespace System::Drawing;
using namespace System::Windows::Forms;
using namespace System::Collections::Generic;
namespace OdysseyLipSync { namespace Controls {
    public ref class KeyframeStrip sealed : Control {
    public:
        KeyframeStrip(Application::DocumentSession^ session);
        ~KeyframeStrip();
        void DeleteSelected();
        void MoveSelected(double delta,bool clone);
        void SelectTime(double time,bool append);
        property array<double>^ KeyTimes {array<double>^ get();}
        event EventHandler^ OpenEditor;
        event EventHandler^ ClearRequested;
        event Action<String^>^ Status;
        property String^ CounterText {String^ get(){return session_->FormatTime(session_->Position)+" / "+session_->FormatTime(session_->RangeEnd);}}
        property Rectangle CounterBounds {Rectangle get();}
    protected:
        virtual void OnPaint(PaintEventArgs^ e) override;
        virtual void OnMouseDown(MouseEventArgs^ e) override;
        virtual void OnMouseMove(MouseEventArgs^ e) override;
        virtual void OnMouseUp(MouseEventArgs^ e) override;
        virtual void OnMouseCaptureChanged(EventArgs^ e) override;
        virtual void OnMouseDoubleClick(MouseEventArgs^ e) override;
        virtual void OnKeyDown(KeyEventArgs^ e) override;
    private:
        Application::DocumentSession^ session_;HashSet<double>^ selected_;
        Object^ keyAnimation_;long long keyRevision_;array<double>^ cachedTimes_;
        bool dragging_,boxing_,scrubbing_,clone_;int anchor_,current_;double anchorTime_,delta_;long long revision_;
        double TimeAt(int x);float X(double time);void RefreshStrip(Object^,EventArgs^);
        Bitmap^ backdrop_;
        bool dirty_;
        int theme_,dpi_,display_,fps_;
        double start_,end_;
        float paintedHead_;
        Drawing::Font^ rulerFont_;
        void RefreshHead(Object^,EventArgs^);
        void DrawBackdrop(Graphics^ g);
        void ClearClick(Object^,EventArgs^);void DeleteClick(Object^,EventArgs^);void EditorClick(Object^,EventArgs^);
    };
    public ref class TimeConfigurationForm sealed : Form {
    public:TimeConfigurationForm(Application::DocumentSession^ session);
    private:
        Object^ boundProject_;Object^ boundLine_;
        Application::DocumentSession^ session_;ComboBox^ fps_;ComboBox^ display_;ComboBox^ speed_;
        NumericUpDown^ start_;NumericUpDown^ end_;NumericUpDown^ current_;CheckBox^ loop_;CheckBox^ range_;Label^ summary_;Label^ error_;
        void ApplyTime(Object^,EventArgs^);void Summary(Object^,EventArgs^);
    };
    public ref class KeyframeBar sealed : UserControl {
    public:KeyframeBar(Application::DocumentSession^ session);~KeyframeBar();
        event EventHandler^ OpenAnimation;
        event EventHandler^ ClearRequested;event Action<String^>^ Status;
        void ShowTimeConfiguration();
    private:
        Application::DocumentSession^ session_;KeyframeStrip^ strip_;Form^ timeWindow_;
        void ClearClick(Object^,EventArgs^);void Editor(Object^,EventArgs^);void Feedback(String^);
    };
}}
