// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "../UI/OdysseyWindow.h"
#include "../Controls/ProductionWorkflowControl.h"
#include "../Controls/ScreenplayReadingControl.h"
using namespace System::Windows::Forms;
namespace OdysseyLipSync { namespace Forms {
    public ref class ScreenplayForm sealed : public UI::OdysseyEditorWindow
    {
    public:
        ScreenplayForm(Application::DocumentSession^ session);
        ScreenplayForm(Application::DocumentSession^ session,OdysseyLipSync::Controls::ProductionWorkflowControl^ workspace);
        ~ScreenplayForm();
    private:
        Application::DocumentSession^ session_;
        OdysseyLipSync::Controls::ProductionWorkflowControl^ workspace_;
        RichTextBox^ editor_;
        OdysseyLipSync::Controls::ScreenplayReadingControl^ page_;
        Label^ status_;
        Button^ apply_;
        UI::OdysseyPanel^ tools_;
        UI::OdysseyToolTip^ tips_;
        UI::OdysseyPanelTitle ^sceneTitle_, ^castTitle_, ^sourceTitle_;
        UI::OdysseySplitContainer ^work_, ^panes_;
        ListBox ^scenes_, ^cast_;
        Button^ cue_;
        FlowLayoutPanel^ search_;
        TextBox ^find_, ^replacement_;
        Label ^matches_, ^position_;
        OdysseyLipSync::Controls::PreparedScreenplay^ formatted_;
        array<String^>^ characters_;
        int installed_,paragraph_;
        bool syncing_;
        void BuildSearch();
        void SearchCommand(Object^ sender,EventArgs^ e);
        void SearchKey(Object^ sender,KeyEventArgs^ e);
        void FindMatch(bool previous);
        void ShowSearch(bool replace);
        void SceneChanged(Object^ sender,EventArgs^ e);
        void InsertCue(Object^ sender,EventArgs^ e);
        void CaretChanged(Object^ sender,EventArgs^ e);
        void FitPage(Object^ sender,EventArgs^ e);
        void JumpToSource(Object^ sender,MouseEventArgs^ e);
        void Command(String^ action);
        void DraftState();
    protected:
        virtual bool ProcessCmdKey(Message% message,Keys keys) override;
    private:
        String ^original_, ^saved_, ^workspacePath_, ^documentId_;
        System::Drawing::Font^ editorFont_;
        Timer^ debounce_;
        System::ComponentModel::BackgroundWorker^ preview_;
        bool pending_,applying_,closing_;
        int revision_;
        int uppercaseStart_;
        void TypeCharacter(Object^ sender,KeyPressEventArgs^ e);
        void Build();
        void AddTool(String^ action,String^ text,String^ tip);
        void Tool(Object^ sender,EventArgs^ e);
        void Insert(String^ role);
        void SourceKey(Object^ sender,KeyEventArgs^ e);
        void Edit(Object^ sender,EventArgs^ e);
        void Render(Object^ sender,EventArgs^ e);
        void Prepare(Object^ sender,System::ComponentModel::DoWorkEventArgs^ e);
        void Prepared(Object^ sender,System::ComponentModel::RunWorkerCompletedEventArgs^ e);
        bool ConfirmDiscard();
        void Apply(Object^ sender,EventArgs^ e);
        void Applied(Exception^ error);
        void Closing(Object^ sender,FormClosingEventArgs^ e);
    };
}}
