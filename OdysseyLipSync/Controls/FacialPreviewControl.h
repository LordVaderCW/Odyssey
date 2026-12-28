#pragma once
#include "../Application/DocumentSession.h"
#include "../Unreal/FaceFeedback.h"
#include "../Rendering/SchematicViewport.h"
#include "../Rendering/MetaHumanModel.h"
using namespace System::Windows::Forms;
using namespace System::Drawing;
namespace OdysseyLipSync { namespace Controls {
    /// <summary>Standalone MetaHuman DNA mesh preview with a schematic mode for diagnostics.</summary>
    public ref class FacialPreviewControl sealed : public Control
    {
    public:
        FacialPreviewControl(Application::DocumentSession^ session);
        ~FacialPreviewControl();
        /// <summary>Show joint landmarks; hover to see exact MetaHuman bone names.</summary>
        property bool ShowBoneMap;
        property bool ShowTopology;
        property bool ShowOverlays;
        property bool UseSchematic;
        void SetFeedback(Unreal::FaceFeedback^ frame);
        void ResetCamera(){camera_->Reset();Invalidate();}

    protected:
        virtual void OnPaint(PaintEventArgs^ e) override;
        virtual void OnVisibleChanged(EventArgs^ e) override;
        virtual void OnMouseDown(MouseEventArgs^ e) override;
        virtual void OnMouseUp(MouseEventArgs^ e) override;
        virtual void OnMouseCaptureChanged(EventArgs^ e) override;
        virtual void OnMouseMove(MouseEventArgs^ e) override;
        virtual void OnMouseWheel(MouseEventArgs^ e) override;
    private:
        Rendering::MetaHumanModel^ mesh_;String^ requestedDna_;
        void PreviewPreferences(Object^,EventArgs^);
        Application::DocumentSession^ session_;
        Rendering::SchematicCamera^ camera_;Point dragPoint_;int dragMode_;bool disposed_;
        Unreal::FaceFeedback^ feedback_;
        System::ComponentModel::BackgroundWorker^ worker_;
        Application::PreviewSample^ pending_;
        System::Collections::Generic::Dictionary<String^,double>^ controls_;
        void Sample(Object^,System::ComponentModel::DoWorkEventArgs^);
        void Sampled(Object^,System::ComponentModel::RunWorkerCompletedEventArgs^);
        Bitmap^ background_;String^ frameKey_;System::Collections::Generic::Dictionary<String^,double>^ renderedControls_;
        void DrawScene(Graphics^ g,System::Collections::Generic::Dictionary<String^,double>^ c,bool returned);
        PointF Project(Rendering::SchematicPoint p,System::Collections::Generic::Dictionary<String^,double>^ c,double weight);
        void Wire(Graphics^ g,Pen^ pen,Rendering::SchematicPoint a,Rendering::SchematicPoint b,System::Collections::Generic::Dictionary<String^,double>^ c,double weight);
        void RefreshView(Object^ sender, EventArgs^ e);
        System::Collections::Generic::Dictionary<String^, PointF>^ screenBones_;
        ToolTip^ boneTip_;
        String^ lastBone_;
    };
}}
