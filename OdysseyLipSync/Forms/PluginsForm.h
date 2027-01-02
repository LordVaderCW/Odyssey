#pragma once
#include "../Application/SpeechPlugin.h"
#include "../UI/OdysseyWindow.h"
#include "../Controls/ProductionWorkflowControl.h"
namespace OdysseyLipSync { namespace Forms {
    ref class PluginsForm sealed : public OdysseyLipSync::UI::OdysseyWindow
    {
        OdysseyLipSync::Controls::ProductionWorkflowControl^ workspace_;
        System::Windows::Forms::Label ^state_, ^words_, ^phones_, ^detail_;
        System::Windows::Forms::Button^ folder_;
        System::Windows::Forms::ComboBox^ selector_;
        System::Windows::Forms::Label ^wordLabel_, ^phoneLabel_;
        Application::SpeechPlugin^ speech_;
        void SelectPlugin(Object^ sender,EventArgs^ e);
        void RefreshPlugin(Object^ sender,EventArgs^ e);
        void ShowFolder(Object^ sender,EventArgs^ e);
        void ShowOutput(Object^ sender,EventArgs^ e);
    public:
        PluginsForm(OdysseyLipSync::Controls::ProductionWorkflowControl^ workspace);
        static void Report(OdysseyLipSync::Controls::ProductionWorkflowControl^ workspace,Application::SpeechPlugin^ plugin);
    };
}}
