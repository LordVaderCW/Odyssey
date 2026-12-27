#pragma once
#include "../Application/DocumentSession.h"
#include "../Unreal/FaceFeedback.h"
using namespace System::Windows::Forms;
using namespace System::Drawing;
namespace OdysseyLipSync { namespace Controls {
    /// <summary>Schematic GDI+ articulation preview, explicitly not a MetaHuman renderer.</summary>
    public ref class FacialPreviewControl sealed : public Control
    {
    public:
        FacialPreviewControl(Application::DocumentSession^ session);
        ~FacialPreviewControl();
        /// <summary>Show joint landmarks; hover to see exact MetaHuman bone names.</summary>
        property bool ShowBoneMap;
        property bool ShowTopology;
        property bool ShowOverlays;
        void SetFeedback(Unreal::FaceFeedback^ frame);
        void ResetCamera(){zoom_=1;Invalidate();}

    protected:
        virtual void OnPaint(PaintEventArgs^ e) override;
        virtual void OnVisibleChanged(EventArgs^ e) override;
        virtual void OnMouseMove(MouseEventArgs^ e) override;
        virtual void OnMouseWheel(MouseEventArgs^ e) override;
    private:
        Application::DocumentSession^ session_;
        double zoom_;bool disposed_;
        Unreal::FaceFeedback^ feedback_;
        System::ComponentModel::BackgroundWorker^ worker_;
        Application::PreviewSample^ pending_;
        System::Collections::Generic::Dictionary<String^,double>^ controls_;
        void Sample(Object^,System::ComponentModel::DoWorkEventArgs^);
        void Sampled(Object^,System::ComponentModel::RunWorkerCompletedEventArgs^);
        Drawing2D::GraphicsPath^ guide_;
        Bitmap^ background_;
        double backgroundZoom_;
        int backgroundTheme_;
        bool backgroundTopology_;
        Drawing::Font^ backgroundFont_;
        void DrawBackground(Graphics^ target,float size,float x,float y);
        void RefreshView(Object^ sender, EventArgs^ e);
        System::Collections::Generic::Dictionary<String^, PointF>^ screenBones_;
        ToolTip^ boneTip_;
        String^ lastBone_;
    };
}}
