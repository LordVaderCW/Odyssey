#pragma once
#include "../Application/DocumentSession.h"
using namespace System::Windows::Forms;
using namespace System::Drawing;
using namespace Odyssey::Classes::Systems::Dialogue::Animation;
namespace OdysseyLipSync { namespace Controls {
    /// <summary>Editable curve viewport. Changes are committed through the document history.</summary>
    public ref class AnimationGraphControl sealed : public Control
    {
    public:
        AnimationGraphControl(Application::DocumentSession^ session);
        ~AnimationGraphControl();
    protected:
        virtual void OnPaint(PaintEventArgs^ e) override;
        virtual void OnMouseDown(MouseEventArgs^ e) override;
        virtual void OnMouseMove(MouseEventArgs^ e) override;
        virtual void OnMouseUp(MouseEventArgs^ e) override;
        virtual void OnMouseDoubleClick(MouseEventArgs^ e) override;
        virtual void OnMouseWheel(MouseEventArgs^ e) override;
        virtual void OnKeyDown(KeyEventArgs^ e) override;
        virtual bool IsInputKey(Keys keyData) override;
    private:
        Application::DocumentSession^ session_;
        int curve_, key_;
        ListBox^ channels_;
        ToolStripButton^ follow_;
        bool listing_;
        String^ animationId_;
        void SelectChannel(Object^ sender, EventArgs^ e);
        void FitTimeline(Object^ sender, EventArgs^ e);
        int PlotWidth();
        bool dragging_;
        double zoom_, offset_, vertical_;
        String^ before_;
        void RefreshData(Object^ sender, EventArgs^ e);
        void RefreshPosition(Object^ sender, EventArgs^ e);
        FacialCurve^ CurrentCurve();
        double TimeAt(int x);
        double ValueAt(int y);
        void Commit();
    };
}}
