#pragma once
#include "../UI/OdysseyWindow.h"
#include "../Application/DocumentSession.h"
using namespace System::Windows::Forms;
namespace OdysseyLipSync { namespace Forms {
    /// <summary>Independent read-only host and dependency diagnostics.</summary>
    public ref class DiagnosticsForm sealed : public OdysseyLipSync::UI::OdysseyWindow
    {
    public:
        DiagnosticsForm(Application::DocumentSession^ session)
        {
            Text = "Diagnostics — OdysseyLipSync"; Size = System::Drawing::Size(720, 420); MinimumSize = System::Drawing::Size(450, 260);
            TextBox^ report = gcnew OdysseyLipSync::UI::OdysseyTextBox(); report->Multiline = true; report->ReadOnly = true; report->ScrollBars = ScrollBars::Both;
            report->Dock = DockStyle::Fill; report->Text = session->Diagnostic; Controls->Add(report);
        }
    };
}}
