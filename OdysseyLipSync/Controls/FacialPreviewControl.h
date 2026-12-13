#pragma once
#include "../Application/DocumentSession.h"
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
    protected:
        virtual void OnPaint(PaintEventArgs^ e) override;
        virtual void OnMouseMove(MouseEventArgs^ e) override;
    private:
        Application::DocumentSession^ session_;
        void RefreshView(Object^ sender, EventArgs^ e);
        System::Collections::Generic::Dictionary<String^, PointF>^ screenBones_;
        ToolTip^ boneTip_;
        String^ lastBone_;
    };
}}
