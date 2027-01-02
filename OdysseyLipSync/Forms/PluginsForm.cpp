// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "PluginsForm.h"
#include "../UI/OdysseyUI.h"
using namespace OdysseyLipSync::UI;
using namespace System::Windows::Forms;
using namespace System::Drawing;
namespace OdysseyLipSync { namespace Forms {
    static Label^ Cell(TableLayoutPanel^ table,int column,int row,String^ text)
    {
        auto label=gcnew Label();
        label->Text=text;
        label->AutoEllipsis=true;
        label->Dock=DockStyle::Fill;
        label->TextAlign=ContentAlignment::MiddleLeft;
        table->Controls->Add(label,column,row);
        return label;
    }
    static Button^ ActionButton(FlowLayoutPanel^ bar,String^ text,EventHandler^ click)
    {
        auto button=gcnew OdysseyButton();
        button->Text=text;
        button->AutoSize=true;
        button->Click+=click;
        bar->Controls->Add(button);
        return button;
    }
    PluginsForm::PluginsForm(OdysseyLipSync::Controls::ProductionWorkflowControl^ workspace)
    {
        workspace_=workspace;
        Text="Plugins";
        StartPosition=FormStartPosition::CenterParent;
        ShowInTaskbar=false;
        AutoScaleMode=System::Windows::Forms::AutoScaleMode::Dpi;
        AutoScaleDimensions=SizeF(96,96);
        ClientSize=Drawing::Size(510,220);
        MinimumSize=Drawing::Size(510,254);
        auto layout=gcnew OdysseyTableLayoutPanel();
        layout->Padding=System::Windows::Forms::Padding(10);
        layout->Dock=DockStyle::Fill;
        layout->ColumnCount=2;
        layout->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Percent,60));
        layout->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Percent,40));
        for each(int height in gcnew array<int>{26,31,26,26,0,42})
            layout->RowStyles->Add(gcnew RowStyle(height==0?SizeType::Percent:SizeType::Absolute,height==0?100.0f:static_cast<float>(height)));
        auto title=gcnew OdysseyPanelTitle("Installed SDK plugins");
        layout->Controls->Add(title,0,0);
        layout->SetColumnSpan(title,2);
        selector_=gcnew OdysseyComboBox();
        selector_->DropDownStyle=ComboBoxStyle::DropDownList;
        selector_->Dock=DockStyle::Fill;
        selector_->SelectedIndexChanged+=gcnew EventHandler(this,&PluginsForm::SelectPlugin);
        layout->Controls->Add(selector_,0,1);
        state_=Cell(layout,1,1,"");
        wordLabel_=Cell(layout,0,2,"");words_=Cell(layout,1,2,"");
        phoneLabel_=Cell(layout,0,3,"");phones_=Cell(layout,1,3,"");
        detail_=Cell(layout,0,4,"");
        layout->SetColumnSpan(detail_,2);
        auto bar=gcnew OdysseyFlowLayoutPanel();
        bar->Dock=DockStyle::Fill;
        bar->FlowDirection=FlowDirection::RightToLeft;
        bar->WrapContents=false;
        bar->Margin=System::Windows::Forms::Padding(0);
        ActionButton(bar,"Refresh",gcnew EventHandler(this,&PluginsForm::RefreshPlugin));
        folder_=ActionButton(bar,"Plugin folder",gcnew EventHandler(this,&PluginsForm::ShowFolder));
        ActionButton(bar,"Show output",gcnew EventHandler(this,&PluginsForm::ShowOutput));
        layout->Controls->Add(bar,0,5);
        layout->SetColumnSpan(bar,2);
        Controls->Add(layout);
        OdysseyThemeManager::Apply(this);
        RefreshPlugin(nullptr,EventArgs::Empty);
    }
    void PluginsForm::Report(OdysseyLipSync::Controls::ProductionWorkflowControl^ workspace,Application::SpeechPlugin^ plugin)
    {
        workspace->WriteOutput(plugin->Installed?"Info":"Warning",plugin->Installed?
            plugin->Name+" "+plugin->Version+" loaded.":"Using direct SDK providers. "+plugin->Issue);
        workspace->WriteOutput(plugin->RecognitionStatus=="Ready"?"Info":"Warning","Word recognition (recognize_words.py) - "+plugin->RecognitionStatus);
        workspace->WriteOutput(plugin->AlignmentStatus=="Ready"?"Info":"Warning","Phoneme alignment (align_phonemes.py) - "+plugin->AlignmentStatus);
    }
    void PluginsForm::RefreshPlugin(Object^ sender,EventArgs^)
    {
        speech_=gcnew Application::SpeechPlugin();
        selector_->Items->Clear();
        selector_->Items->Add(speech_->Name);
        for each(auto definition in speech_->Library->Plugins)
            if(definition->Id!="odyssey.lipsync.speech" && definition->CompatibleApplication=="OdysseyLipSync")
                selector_->Items->Add(definition);
        selector_->SelectedIndex=0;
        if(sender!=nullptr)Report(workspace_,speech_);
    }
    void PluginsForm::SelectPlugin(Object^,EventArgs^)
    {
        if(selector_->SelectedIndex<0)return;
        auto plugin=speech_;
        if(selector_->SelectedIndex>0)
        {
            auto entry=safe_cast<Odyssey::Classes::Systems::PluginSystem::clsPluginDefinition^>(selector_->SelectedItem);
            state_->Text=plugin->Library->ValidatePluginFiles(entry)?"Registered":"Missing files";
            wordLabel_->Text="Version";words_->Text=entry->Version;
            phoneLabel_->Text="Type";phones_->Text=entry->PluginType;
            detail_->Text=entry->Description;
            folder_->Tag=entry->PluginDirectory;
            folder_->Enabled=IO::Directory::Exists(entry->PluginDirectory);
            return;
        }
        wordLabel_->Text="Word recognition";
        phoneLabel_->Text="Phoneme alignment";
        state_->Text=plugin->Installed?"Installed   "+plugin->Version:"SDK fallback";
        words_->Text=plugin->RecognitionStatus;
        phones_->Text=plugin->AlignmentStatus;
        detail_->Text=!plugin->Installed?"The plugin is unavailable. See Output for details.":
            (words_->Text=="Ready"&&phones_->Text=="Ready"?"Match Script recognises words. Create Animation aligns phonemes.":
            "See Tools > Application diagnostics to check local speech files.");
        folder_->Tag=Application::SpeechPlugin::Folder;
        folder_->Enabled=IO::Directory::Exists(Application::SpeechPlugin::Folder);
    }
    void PluginsForm::ShowFolder(Object^,EventArgs^)
    {
        try { Diagnostics::Process::Start(safe_cast<String^>(folder_->Tag)); }
        catch(Exception^ error){workspace_->WriteOutput("Error",error->Message);ShowOutput(nullptr,EventArgs::Empty);}
    }
    void PluginsForm::ShowOutput(Object^,EventArgs^)
    {
        workspace_->ShowOutput();
        Close();
    }
}}
