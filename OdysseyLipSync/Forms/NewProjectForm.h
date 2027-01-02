// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "../UI/OdysseyWindow.h"
#include "../Application/ProductionWorkflow.h"
using namespace System::Windows::Forms;
namespace OdysseyLipSync { namespace Forms {
    public ref class NewProjectForm sealed : public OdysseyLipSync::UI::OdysseyWindow
    {
    public:
        NewProjectForm(System::String^ location);
        property Application::ProductionWorkflow^ CreatedProject;
    private:
        TextBox^ name_;
        TextBox^ location_;
        CheckBox^ subfolder_;
        TextBox^ preview_;
        Label^ validation_;
        Button^ create_;
        void RefreshPlan(System::Object^ sender,System::EventArgs^ e);
        void Browse(System::Object^ sender,System::EventArgs^ e);
        void CreateProject(System::Object^ sender,System::EventArgs^ e);
    };
}}
