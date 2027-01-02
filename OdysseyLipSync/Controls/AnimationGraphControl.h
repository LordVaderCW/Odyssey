#pragma once
#include "TimelineRuler.h"
#include "../UI/OdysseyChromeArtwork.h"
#include "../UI/OdysseyUI.h"
#include "../Application/DocumentSession.h"
using namespace System::Windows::Forms;
using namespace System::Drawing;
using namespace System::Collections::Generic;
using namespace Odyssey::Classes::Systems::Dialogue::Animation;
namespace OdysseyLipSync { namespace Controls {
    // The dope sheet and curve editor share horizontal navigation only. All
    // coordinates are in seconds so differently sized panes stay aligned.
    ref class GraphTimeView sealed {
    public:
        GraphTimeView(){Zoom=1;Follow=true;}
        double Offset,Zoom;
        bool Follow,Navigating;
        event System::Action<double>^ Changed;
        void Set(double offset,double zoom,double duration){
            zoom=System::Math::Max(1.,zoom);
            offset=System::Math::Max(0.,System::Math::Min(duration-duration/zoom,offset));
            if(Offset==offset&&Zoom==zoom)return;
            double shift=Navigating&&Zoom==zoom?Offset-offset:0.;
            Offset=offset;Zoom=zoom;Changed(shift);
        }
        void ToggleFollow(){Follow=!Follow;Changed(0.);}
    };

    /// <summary>Curve editing with one undo transaction per gesture and a cached static plot.</summary>
    public ref class AnimationGraphControl sealed : public Control
    {
    public:
        AnimationGraphControl(Application::DocumentSession^ session);
        ~AnimationGraphControl();
        void SetView(bool dope,bool overlay,String^ filter);
        void UseWorkspaceTabs();
    internal:
        void ShareTimeWith(AnimationGraphControl^ other);
    protected:
        virtual void OnSizeChanged(EventArgs^ e) override;
        virtual void OnVisibleChanged(EventArgs^ e) override;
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
        bool compact_,master_,fds_;
        double viewDuration_;
        void PreviewDurationChanged(Object^,EventArgs^);
        ToolStrip^ mainBar_;ToolStrip^ valuesBar_;Label^ findLabel_;
        UI::OdysseyPanelTitle^ trackHeading_;
        UI::OdysseyPanelTitle^ curveHeading_;
        UI::OdysseyToolTip^ tips_;
        UI::OdysseyButton^ play_;
        UI::OdysseyButton^ loop_;
        ToolStripButton^ properties_;
        void Transport(Object^ sender,EventArgs^ e);
        void UpdateTransport();
        void UpdateHeadings();
        bool arrangingChrome_;
        int trackWidth_,desiredWidth_;
        int PlotLeft(){return trackWidth_+13;}
        int RulerTop(){return valuesBar_==nullptr?70:Math::Max(70,static_cast<int>(Math::Ceiling(valuesBar_->Bottom*96.0/DeviceDpi))+32);}
        int PlotTop(){return RulerTop()+(int)Math::Ceiling(TimelineRuler::HeightFor(this)*96./DeviceDpi);}
        bool OnRuler(int x,int y);
        void DrawScale(Graphics^ g);
        void DrawHead(Graphics^ g);
        void MeasureTracks();
        UI::OdysseyToolbarComboBox^ category_;
        ListBox^ channels_;
        TreeView^ trackTree_;
        Control^ channelHost_;
        Control^ trackTreeHost_;
        void TrackLayout(Object^ sender,LayoutEventArgs^ e);
        void ControlMetricsChanged(Object^ sender,EventArgs^ e);
        int TrackHeight();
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
        bool closing_,committing_;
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

        UI::OdysseyButton^ follow_;
        UI::OdysseyButton^ boxTool_;
        UI::OdysseyToolbarComboBox^ snap_;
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
        GraphTimeView^ time_;
        AnimationGraphControl^ peer_;
        void AlignTracks();
        void TimeChanged(double shift);
        void ShiftPlot(double shift,double rise);
        void NavigateWheel(MouseEventArgs^ e,Keys modifiers);
        double vertical_,dragTime_,dragValue_;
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
        void ChangeMode(Object^ sender,EventArgs^ e);
        void ApplyMode(FacialInterpolation mode);
        void CycleSelection();
        void DeleteSelection(Object^ sender,EventArgs^ e);
        void SelectAll(Object^ sender,EventArgs^ e);
        void EditKey(Object^ sender,EventArgs^ e);
        void UpdateMode();
        void CurvesEdited(Object^ sender,EventArgs^ e);
        void RefreshData(Object^ sender,EventArgs^ e);
        void FollowPosition();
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
