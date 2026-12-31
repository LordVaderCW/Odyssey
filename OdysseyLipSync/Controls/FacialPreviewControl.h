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
        /// <summary>Show joint landmarks.</summary>
        property bool ShowBoneMap;
        property bool ShowMesh;
        property bool ShowEyelashes;
        event EventHandler^ DetailLevelsChanged;
        property int DetailLevel {int get(){return Math::Max(1,Math::Min(mesh_->DetailLevel,DetailLevelCount));}}
        property int DetailLevelCount {int get(){return mesh_->DetailLevelCount>0?mesh_->DetailLevelCount:4;}}
        void SelectDetailLevel(int level){mesh_->DetailLevel=Math::Max(1,Math::Min(level,DetailLevelCount));RefreshView(this,EventArgs::Empty);Invalidate();}
        property bool ShowTopology;
        property bool ShowOverlays;
        property bool UseSchematic;
        property bool HardwareRendering {bool get(){return mesh_->HardwareRendering;}}
        property String^ RendererStatus {String^ get(){return mesh_->RendererStatus;}}
        property long long PresentedFrames {long long get(){return mesh_->PresentedFrames;}}
        void SetFeedback(Unreal::FaceFeedback^ frame);
        void ResetCamera(){if(UseSchematic)camera_->Reset();else camera_->PreviewPose();Invalidate();}
        void FocusMouth(){
            camera_->Reset();
            camera_->FieldOfView=18;
            camera_->Zoom=1.85;
            camera_->PanY=UseSchematic ? -.70 : -.125;
            Invalidate();
        }

    protected:
        virtual void OnPaint(PaintEventArgs^ e) override;
        virtual void OnPaintBackground(PaintEventArgs^ e) override;
        virtual void WndProc(Message% m) override;
        virtual void OnVisibleChanged(EventArgs^ e) override;
        virtual void OnEnabledChanged(EventArgs^ e) override;
        virtual void OnMouseDown(MouseEventArgs^ e) override;
        virtual void OnMouseUp(MouseEventArgs^ e) override;
        virtual void OnMouseCaptureChanged(EventArgs^ e) override;
        virtual void OnMouseMove(MouseEventArgs^ e) override;
        virtual void OnMouseWheel(MouseEventArgs^ e) override;
    private:
        [System::Runtime::InteropServices::DllImport("user32.dll",EntryPoint="IsWindowEnabled")]
        static int WindowEnabled(IntPtr window);
        // An ancestor can repaint before forwarding the state change to this HWND.
        bool DeferringEnabledPaint(){return changingEnabled_||(!printing_&&IsHandleCreated&&Enabled!=(WindowEnabled(Handle)!=0));}
        Rendering::MetaHumanModel^ mesh_;String^ requestedDna_;Label^ renderStatus_;bool printing_,changingEnabled_;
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
        int reportedLevel_,reportedCount_;
        void RefreshView(Object^ sender, EventArgs^ e);
        System::Collections::Generic::Dictionary<String^, PointF>^ screenBones_;
    };
}}
