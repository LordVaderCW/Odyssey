#pragma once
#include "../UI/OdysseyWindow.h"
#include "../Application/DocumentSession.h"
#include "../UI/OdysseyUI.h"
using namespace System::Windows::Forms;
namespace OdysseyLipSync { namespace Forms {
    /// <summary>Independent manual phoneme editor; validates timing corrections transactionally.</summary>
    public ref class PhonemeEditorForm sealed : public OdysseyLipSync::UI::OdysseyWindow
    {
    public:
        PhonemeEditorForm(Application::DocumentSession^ session);
        ~PhonemeEditorForm();
    private:
        Application::DocumentSession^ session_;
        ListBox^ phones_;
        OdysseyLipSync::UI::OdysseyPropertyInspector^ properties_;
        String^ before_;
        bool refreshing_;
        void RefreshDocument(Object^ sender, EventArgs^ e);
        void SelectPhone(Object^ sender, EventArgs^ e);
        void CaptureBaseline(Object^ sender,EventArgs^ e);
        void EditPhone(Object^ sender, EventArgs^ e);
    };
}}
