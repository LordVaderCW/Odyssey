#pragma once
#include "../Application/DocumentSession.h"
using namespace System::Windows::Forms;
namespace OdysseyLipSync { namespace Forms {
    /// <summary>Independent screenplay workspace with an explicit apply transaction.</summary>
    public ref class ScreenplayForm sealed : public Form
    {
    public:
        ScreenplayForm(Application::DocumentSession^ session);
        ~ScreenplayForm();
    private:
        Application::DocumentSession^ session_;
        RichTextBox^ editor_;
        String^ original_;
        System::Drawing::Font^ editorFont_;
        void Apply(Object^ sender, EventArgs^ e);
        void Closing(Object^ sender, FormClosingEventArgs^ e);
    };
}}
