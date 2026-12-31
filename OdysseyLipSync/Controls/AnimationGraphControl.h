#pragma once
#include "../UI/OdysseyChromeArtwork.h"
#include "../Application/DocumentSession.h"
using namespace System::Windows::Forms;
using namespace System::Drawing;
using namespace System::Collections::Generic;
using namespace Odyssey::Classes::Systems::Dialogue::Animation;
namespace OdysseyLipSync { namespace Controls {
    /// <summary>Curve editing with one undo transaction per gesture and a cached static plot.</summary>
    public ref class AnimationGraphControl sealed : public Control
    {
    public:
        AnimationGraphControl(Application::DocumentSession^ session);
        ~AnimationGraphControl();
        void SetView(bool dope,bool overlay,String^ filter);
        void UseWorkspaceTabs();
    protected:
        virtual void OnDpiChangedAfterParent(EventArgs^ e) override;
        virtual void OnLayout(LayoutEventArgs^ e) override;
        virtual void OnPaint(PaintEventArgs^ e) override;
        virtual void OnMouseDown(MouseEventArgs^ e) override;
        virtual void OnMouseMove(MouseEventArgs^ e) override;
        virtual void OnMouseUp(MouseEventArgs^ e) override;
        virtual void OnMouseCaptureChanged(EventArgs^ e) override;
        virtual void OnMouseDoubleClick(MouseEventArgs^ e) override;
        virtual void OnMouseWheel(MouseEventArgs^ e) override;
        virtual void OnKeyDown(KeyEventArgs^ e) override;
        virtual bool IsInputKey(Keys keyData) override;
    private:
        Application::DocumentSession^ session_;
        int curve_,key_,handle_;
        float paintedPlayhead_;
        bool compact_,master_;
        ToolStrip^ mainBar_;ToolStrip^ valuesBar_;Label^ trackHeading_;
        bool arrangingChrome_;
        int PlotTop(){return valuesBar_==nullptr?70:Math::Max(70,static_cast<int>(Math::Ceiling(valuesBar_->Bottom*96.0/DeviceDpi))+22);}
        ListBox^ channels_;
        TreeView^ trackTree_;
        Control^ channelHost_;
        Control^ trackTreeHost_;
        Control^ trackSpacer_;
        void TrackLayout(Object^ sender,LayoutEventArgs^ e);
        void ControlMetricsChanged(Object^ sender,EventArgs^ e);
        int TrackHeight();
        ToolStripButton^ timeSnap_;
        void TrackSelected(Object^ sender,TreeViewEventArgs^ e);
        void TrackChecked(Object^ sender,TreeViewEventArgs^ e);
        void TrackAction(Object^ sender,EventArgs^ e);
        void FitSelected(Object^ sender,EventArgs^ e);
        TextBox^ search_;
        List<int>^ channelIds_;
        ToolStripButton^ dope_;
        ToolStripButton^ overlay_;
        OdysseyLipSync::UI::OdysseyToolbarTextBox^ timeBox_;
        OdysseyLipSync::UI::OdysseyToolbarTextBox^ valueBox_;
        Dictionary<int,HashSet<int>^>^ group_;
        Dictionary<int,Dictionary<int,Tuple<double,double>^>^>^ groupOrigins_;
        System::ComponentModel::BackgroundWorker^ sampler_;
        System::Windows::Forms::Timer^ sampleTimer_;
        Dictionary<int,array<PointF>^>^ samples_;
        int sampleVersion_,displayVersion_,plottedTop_;
        bool closing_;
        void FilterTracks(Object^ sender,EventArgs^ e);
        void DrawTrack(Object^ sender,DrawItemEventArgs^ e);
        void TracksScrolled(Object^ sender,EventArgs^ e);
        void ViewChanged(Object^ sender,EventArgs^ e);
        void NumericKey(Object^ sender,KeyEventArgs^ e);
        void Tangent(Object^ sender,EventArgs^ e);
        void StartSampling(Object^ sender,EventArgs^ e);
        void Sample(Object^ sender,System::ComponentModel::DoWorkEventArgs^ e);
        void Sampled(Object^ sender,System::ComponentModel::RunWorkerCompletedEventArgs^ e);
        void ClearSelection();
        void ActivateTrack(int index);
        Application::CurveEditState^ BeginSelectionEdit();
        void CaptureOrigins();
        Color TrackColor(int index);
        int DopeTrackAt(int y);
        PointF TrackKeyPoint(int track,FacialKey^ key);

        ToolStripButton^ follow_;
        ToolStripButton^ boxTool_;
        ToolStripButton^ snap_;
        OdysseyLipSync::UI::OdysseyToolbarComboBox^ mode_;
        System::Windows::Forms::ContextMenuStrip^ menu_;
        HashSet<int>^ selected_;
        Dictionary<int,Tuple<double,double>^>^ origins_;
        bool listing_,dragging_,boxing_,scrubbing_,updating_,panning_,translatedSamples_;
        Point panStart_;
        double panOffset_,panValueOffset_,valueOffset_;
        int panTop_;
        String^ animationId_;
        String^ trackSignature_;
        Application::CurveEditState^ before_;
        double zoom_,offset_,vertical_,dragTime_,dragValue_;
        Point boxStart_;
        Rectangle box_;
        Bitmap^ plot_;
        int themeRevision_;
        bool dirtyPlot_;
        void Redraw();
        void DrawPlot(Graphics^ g);
        void DrawKey(Graphics^ g,FacialKey^ key,PointF point,bool selected,Brush^ brush);
        void SelectChannel(Object^ sender,EventArgs^ e);
        void FitTimeline(Object^ sender,EventArgs^ e);
        void FitActiveRange(Object^,EventArgs^);
        void KeyStep(Object^,EventArgs^);
        void ChangeMode(Object^ sender,EventArgs^ e);
        void ApplyMode(FacialInterpolation mode);
        void CycleSelection();
        void DeleteSelection(Object^ sender,EventArgs^ e);
        void SelectAll(Object^ sender,EventArgs^ e);
        void EditKey(Object^ sender,EventArgs^ e);
        void UpdateMode();
        void RefreshData(Object^ sender,EventArgs^ e);
        void RefreshPosition(Object^ sender,EventArgs^ e);
        FacialCurve^ displayedCurve_;
        FacialCurve^ CurrentCurve();
        int PlotWidth();
        int CanvasWidth(){return static_cast<int>(Width*96.0/DeviceDpi);}
        int CanvasHeight(){return static_cast<int>(Height*96.0/DeviceDpi);}
        MouseEventArgs^ LogicalMouse(MouseEventArgs^ e){return gcnew MouseEventArgs(e->Button,e->Clicks,static_cast<int>(e->X*96.0/DeviceDpi),static_cast<int>(e->Y*96.0/DeviceDpi),e->Delta);}

        double TimeAt(int x);
        double ValueAt(int y);
        PointF KeyPoint(FacialKey^ key);
        PointF HandlePoint(int direction);
        int HitKey(Point point);
        int FirstKey(FacialCurve^ curve,double time);
        void DrawTrackKeys(Graphics^ g,int track,FacialCurve^ curve,Brush^ brush);
        void Commit();
    };
}}
