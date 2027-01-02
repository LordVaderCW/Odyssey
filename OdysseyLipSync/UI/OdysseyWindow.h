#pragma once

namespace OdysseyLipSync { namespace UI {
    /// <summary>Every LipSync window owns its caption icon for its entire lifetime.</summary>
    public ref class OdysseyWindow : public System::Windows::Forms::Form
    {
    public:
        OdysseyWindow(){
            using namespace Odyssey::Classes::Global::Application;
            ownedIcon_=SdkBranding::CreateIcon(OdysseyBrandAsset::LipSyncIcon);
            Icon=ownedIcon_;
        }
        ~OdysseyWindow(){
            Icon=nullptr;
            delete ownedIcon_;
        }
    private:
        System::Drawing::Icon^ ownedIcon_;
    };
    // Native frame dragging can deliver many sizes per paint. Keep cached editor
    // plots at their last size until the user releases the frame.
    public ref class OdysseyEditorWindow abstract : public OdysseyWindow
    {
        bool sizing_;
    protected:
        virtual void OnResizeBegin(System::EventArgs^ e) override{
            if(!sizing_){sizing_=true;SuspendLayout();}
            OdysseyWindow::OnResizeBegin(e);
        }
        virtual void OnResizeEnd(System::EventArgs^ e) override{
            if(sizing_){sizing_=false;ResumeLayout(true);}
            OdysseyWindow::OnResizeEnd(e);
        }
    };
}}
