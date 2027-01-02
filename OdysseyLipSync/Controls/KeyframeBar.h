#pragma once
#include "../UI/OdysseyWindow.h"
#include "TimelineViewport.h"
#include "../UI/OdysseyUI.h"
using namespace System;
using namespace System::Drawing;
using namespace System::Windows::Forms;
using namespace System::Collections::Generic;
namespace OdysseyLipSync { namespace Controls {
    public ref class KeyframeStrip sealed : Control, IMessageFilter {
    public:
        KeyframeStrip(Application::DocumentSession^ session);
        ~KeyframeStrip();
        virtual bool PreFilterMessage(Message% message);
        void DeleteSelected();
        void MoveSelected(double delta,bool clone);
        void SelectTime(double time,bool append);
        property array<double>^ KeyTimes {array<double>^ get();}
        property double ViewStart {double get(){return view_->Offset;}}
        property double ViewSpan {double get(){return view_->Span;}}
        event EventHandler^ OpenEditor;
        event EventHandler^ ClearRequested;
        event Action<String^>^ Status;
        property String^ CounterText {String^ get(){return session_->FormatTime(session_->Position)+" / "+session_->FormatTime(session_->RangeEnd);}}
        property Rectangle CounterBounds {Rectangle get();}
    internal:
        property TimelineViewport^ Viewport {TimelineViewport^ get(){return view_;}}
    protected:
        virtual void OnHandleCreated(EventArgs^ e) override;
        virtual void OnHandleDestroyed(EventArgs^ e) override;
        virtual void OnMouseWheel(MouseEventArgs^ e) override;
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
        Dictionary<double,int>^ masks_;
        String^ channel_;
        int channelMask_;
        ToolStripMenuItem^ channels_;
        ToolStripItem ^jump_, ^remove_, ^fit_;
        void PrepareMenu(Object^,System::ComponentModel::CancelEventArgs^);
        void ChooseChannel(Object^,EventArgs^);
        void JumpClick(Object^,EventArgs^);
        bool InScope(Odyssey::Classes::Systems::Dialogue::Animation::FacialCurve^ curve);
        array<String^>^ SelectedChannels();
        bool dragging_,boxing_,scrubbing_,panning_,clone_,collapse_;
        int anchor_,current_;
        double anchorTime_,hit_,delta_;
        long long revision_;
        [System::Runtime::InteropServices::DllImport("user32.dll")]
        static IntPtr WindowFromPoint(Point point);
        void EndGesture();
        void ViewChanged(Object^,EventArgs^);
        void ZoomAt(int x,int delta);
        void FitClick(Object^,EventArgs^);
        int RulerHeight();
        int LaneY();
        int FirstIndex(double time);
        bool OnRuler(int x,int y);
        double HitTestKey(int x,int y);
        double TimeAt(int x);
        float X(double time);
        void RefreshStrip(Object^,EventArgs^);
        Bitmap^ backdrop_;
        bool dirty_;
        int theme_,dpi_,display_,fps_,counterWidth_;
        TimelineViewport^ view_;
        float paintedHead_;
        Drawing::Font^ rulerFont_;
        void RefreshHead(Object^,EventArgs^);
        void DrawBackdrop(Graphics^ g);
        void DrawKey(Graphics^ g,int x,int mask,bool selected,int width);
        void DrawHead(Graphics^ g);
        void ClearClick(Object^,EventArgs^);void DeleteClick(Object^,EventArgs^);void EditorClick(Object^,EventArgs^);
    };
    public ref class TimeConfigurationForm sealed : public OdysseyLipSync::UI::OdysseyWindow {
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
    internal:
        property TimelineViewport^ Viewport {TimelineViewport^ get(){return strip_->Viewport;}}
    private:
        Application::DocumentSession^ session_;KeyframeStrip^ strip_;Form^ timeWindow_;
        void ClearClick(Object^,EventArgs^);void Editor(Object^,EventArgs^);void Feedback(String^);
    };
}}
