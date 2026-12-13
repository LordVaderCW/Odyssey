#pragma once
#include "../Application/DocumentSession.h"
using namespace System::Windows::Forms;
namespace OdysseyLipSync { namespace Forms {
    /// <summary>Independent manual phoneme editor; validates timing corrections transactionally.</summary>
    public ref class PhonemeEditorForm sealed : public Form
    {
    public:
        PhonemeEditorForm(Application::DocumentSession^ session);
        ~PhonemeEditorForm();
    private:
        Application::DocumentSession^ session_;
        ListBox^ phones_;
        PropertyGrid^ properties_;
        String^ before_;
        bool refreshing_;
        void RefreshDocument(Object^ sender, EventArgs^ e);
        void SelectPhone(Object^ sender, EventArgs^ e);
        void EditPhone(Object^ sender, PropertyValueChangedEventArgs^ e);
    };
}}
