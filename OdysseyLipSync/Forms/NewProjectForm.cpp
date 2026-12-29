// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "NewProjectForm.h"
#include "../UI/OdysseyUI.h"
using namespace System;
using namespace System::IO;
using namespace System::Drawing;
namespace OdysseyLipSync { namespace Forms {
    NewProjectForm::NewProjectForm(String^ location)
    {
        Text="Odyssey LipSync - New Project"; Name="NewProjectForm";
        AutoScaleMode=System::Windows::Forms::AutoScaleMode::Dpi; AutoScaleDimensions=SizeF(96,96);
        Font=gcnew Drawing::Font("Segoe UI",9); ClientSize=Drawing::Size(720,540);
        MinimumSize=Drawing::Size(680,570); StartPosition=FormStartPosition::CenterParent;
        MinimizeBox=false; MaximizeBox=false; ShowInTaskbar=false;
        auto layout=gcnew OdysseyLipSync::UI::OdysseyTableLayoutPanel(); layout->Dock=DockStyle::Fill;
        layout->Padding=System::Windows::Forms::Padding(20); layout->ColumnCount=3; layout->RowCount=8;
        layout->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Absolute,110));
        layout->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Percent,100));
        layout->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Absolute,90));
        for each(int height in gcnew array<int>{42,58,38,38,34,0,48,42})
            layout->RowStyles->Add(gcnew RowStyle(height==0?SizeType::Percent:SizeType::Absolute,height==0?100.0f:static_cast<float>(height)));
        Controls->Add(layout);
        auto title=gcnew Label();title->Text="Create a New Project";title->Font=gcnew Drawing::Font(Font->FontFamily,18,FontStyle::Bold);title->Dock=DockStyle::Fill;
        layout->Controls->Add(title,0,0);layout->SetColumnSpan(title,3);
        auto description=gcnew Label();description->Text="Speech animation project\r\nOrganize screenplays, recordings, facial animation and OdysseyDNA performances.";description->Dock=DockStyle::Fill;
        layout->Controls->Add(description,0,1);layout->SetColumnSpan(description,3);
        auto nameLabel=gcnew Label();nameLabel->Text="Project name:";nameLabel->AutoSize=true;nameLabel->Margin=System::Windows::Forms::Padding(3,7,3,3);layout->Controls->Add(nameLabel,0,2);
        name_=gcnew OdysseyLipSync::UI::OdysseyTextBox();name_->Name="ProjectName";name_->Dock=DockStyle::Fill;name_->Text="Untitled";layout->Controls->Add(name_,1,2);layout->SetColumnSpan(name_,2);
        auto locationLabel=gcnew Label();locationLabel->Text="Location:";locationLabel->AutoSize=true;locationLabel->Margin=System::Windows::Forms::Padding(3,7,3,3);layout->Controls->Add(locationLabel,0,3);
        location_=gcnew OdysseyLipSync::UI::OdysseyTextBox();location_->Name="ProjectLocation";location_->Dock=DockStyle::Fill;location_->Text=location;layout->Controls->Add(location_,1,3);
        auto browse=gcnew OdysseyLipSync::UI::OdysseyButton();browse->Text="Browse...";browse->Dock=DockStyle::Fill;browse->Click+=gcnew EventHandler(this,&NewProjectForm::Browse);layout->Controls->Add(browse,2,3);
        subfolder_=gcnew OdysseyLipSync::UI::OdysseyCheckBox();subfolder_->Name="CreateProjectDirectory";subfolder_->Text="Create a folder for this project";subfolder_->Checked=true;subfolder_->Dock=DockStyle::Fill;layout->Controls->Add(subfolder_,1,4);layout->SetColumnSpan(subfolder_,2);
        preview_=gcnew OdysseyLipSync::UI::OdysseyTextBox();preview_->Name="DestinationPreview";preview_->Multiline=true;preview_->ReadOnly=true;preview_->ScrollBars=ScrollBars::Vertical;preview_->Dock=DockStyle::Fill;preview_->TabStop=false;auto previewHost=OdysseyLipSync::UI::OdysseyScrollHost::Wrap(preview_);layout->Controls->Add(previewHost,0,5);layout->SetColumnSpan(previewHost,3);
        validation_=gcnew Label();validation_->Name="ValidationMessage";validation_->Dock=DockStyle::Fill;validation_->Padding=System::Windows::Forms::Padding(0,7,0,0);layout->Controls->Add(validation_,0,6);layout->SetColumnSpan(validation_,3);
        auto buttons=gcnew OdysseyLipSync::UI::OdysseyFlowLayoutPanel();buttons->Dock=DockStyle::Fill;buttons->FlowDirection=FlowDirection::RightToLeft;layout->Controls->Add(buttons,0,7);layout->SetColumnSpan(buttons,3);
        auto cancel=gcnew OdysseyLipSync::UI::OdysseyButton();cancel->Name="CancelProject";cancel->Text="Cancel";cancel->Size=Drawing::Size(90,30);cancel->DialogResult=System::Windows::Forms::DialogResult::Cancel;buttons->Controls->Add(cancel);CancelButton=cancel;
        create_=gcnew OdysseyLipSync::UI::OdysseyButton();create_->Name="CreateProject";create_->Text="Create Project";create_->Size=Drawing::Size(120,30);create_->Click+=gcnew EventHandler(this,&NewProjectForm::CreateProject);buttons->Controls->Add(create_);AcceptButton=create_;
        name_->TextChanged+=gcnew EventHandler(this,&NewProjectForm::RefreshPlan);
        location_->TextChanged+=gcnew EventHandler(this,&NewProjectForm::RefreshPlan);
        subfolder_->CheckedChanged+=gcnew EventHandler(this,&NewProjectForm::RefreshPlan);
        RefreshPlan(nullptr,EventArgs::Empty);ActiveControl=name_;name_->SelectAll();
    }
    void NewProjectForm::RefreshPlan(Object^,EventArgs^)
    {
        name_->Enabled=subfolder_->Checked;
        try {
            String^ destination=Application::ProductionWorkflow::PlanNewProject(location_->Text,name_->Text,subfolder_->Checked);
            preview_->Text="Project folder:\r\n"+destination+"\r\n\r\n"+Path::GetFileName(destination)+".odyl\r\n"+String::Join("\r\n",Application::ProductionWorkflow::ProjectFolders());
            validation_->Text="Existing script and audio files will be kept. Add them to the project after creation.";validation_->ForeColor=SystemColors::ControlText;create_->Enabled=true;
        } catch(Exception^ error) {preview_->Text="Choose a project name and location.";validation_->Text=error->Message;validation_->ForeColor=Color::Firebrick;create_->Enabled=false;}
    }
    void NewProjectForm::Browse(Object^,EventArgs^)
    {
        auto dialog=gcnew FolderBrowserDialog();dialog->Description="Select the project location.";
        if(Directory::Exists(location_->Text))dialog->SelectedPath=location_->Text;
        try {if(dialog->ShowDialog(this)==System::Windows::Forms::DialogResult::OK)location_->Text=dialog->SelectedPath;}finally{delete dialog;}
    }
    void NewProjectForm::CreateProject(Object^,EventArgs^)
    {
        try {
            String^ destination=Application::ProductionWorkflow::PlanNewProject(location_->Text,name_->Text,subfolder_->Checked);
            CreatedProject=Application::ProductionWorkflow::Create(destination);
            DialogResult=System::Windows::Forms::DialogResult::OK;Close();
        } catch(Exception^ error) {validation_->Text="Could not create project: "+error->Message;validation_->ForeColor=Color::Firebrick;}
    }
}}
