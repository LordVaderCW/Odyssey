// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "../UI/OdysseyUI.h"
#include "ScreenplayForm.h"
using namespace System::IO;
using namespace System::Drawing;
using namespace System::ComponentModel;
using namespace System::Text::RegularExpressions;
using namespace OdysseyLipSync::UI;
using namespace OdysseyLipSync::Controls;
using namespace Odyssey::Classes::Systems::Dialogue::Script;
using namespace Odyssey::Classes::Systems::Dialogue::Serialization;
namespace OdysseyLipSync { namespace Forms {
    // Flat command strip. Keep the native buttons for keyboard and accessibility.
    ref class WriterButton sealed : Button {
    public:
        bool Active,Labelled;
        String^ Caption;
        int Group;
        WriterButton(){
            FlatStyle=System::Windows::Forms::FlatStyle::Flat;
            SetStyle(ControlStyles::UserPaint|ControlStyles::AllPaintingInWmPaint|ControlStyles::OptimizedDoubleBuffer,true);
            Cursor=Cursors::Hand;
        }
    protected:
        virtual void OnMouseEnter(EventArgs^ e) override{Button::OnMouseEnter(e);Invalidate();}
        virtual void OnMouseLeave(EventArgs^ e) override{Button::OnMouseLeave(e);Invalidate();}
        virtual void OnPaint(PaintEventArgs^ e) override{
            auto g=e->Graphics;auto p=OdysseyThemeManager::Palette;
            bool hot=ClientRectangle.Contains(PointToClient(Control::MousePosition));
            auto ink=!Enabled?p->DisabledText:Active?p->BrandWhite:p->Icon;
            g->Clear(Active?p->Navy:hot?p->Hover:Parent->BackColor);
            int size=OdysseyThemeManager::Scale(this,18),pad=OdysseyThemeManager::Scale(this,6);
            int x=Labelled?pad:(Width-size)/2;
            String^ id=Name;
            {
                auto state=g->Save();
                g->TranslateTransform((float)x,(float)((Height-size)/2));g->ScaleTransform(size/20.f,size/20.f);
                g->SmoothingMode=Drawing2D::SmoothingMode::AntiAlias;
                auto pen=gcnew Pen(ink,1.6f);pen->LineJoin=Drawing2D::LineJoin::Round;
                if(id=="open"){
                    g->DrawLines(pen,gcnew array<Point>{Point(2,16),Point(2,4),Point(8,4),Point(10,6),Point(16,6),Point(16,9)});
                    g->DrawPolygon(pen,gcnew array<Point>{Point(2,16),Point(5,9),Point(19,9),Point(16,16)});
                }else if(id=="save"){
                    g->DrawPolygon(pen,gcnew array<Point>{Point(3,2),Point(14,2),Point(17,5),Point(17,18),Point(3,18)});
                    g->DrawRectangle(pen,6,2,7,5);g->DrawRectangle(pen,6,11,8,7);
                }else if(id=="undo"||id=="redo"){
                    if(id=="redo"){g->TranslateTransform(20,0);g->ScaleTransform(-1,1);}
                    g->DrawLines(pen,gcnew array<Point>{Point(7,3),Point(2,8),Point(7,13)});
                    g->DrawBezier(pen,2,8,11,7,16,8,18,16);
                }else if(id=="find"){
                    g->DrawEllipse(pen,2,2,11,11);g->DrawLine(pen,12,12,18,18);
                }else if(id=="outline"||id=="preview"){
                    g->DrawRectangle(pen,2,3,16,14);
                    int divider=id=="outline"?8:12;g->DrawLine(pen,divider,3,divider,17);
                    g->FillRectangle(OdysseyDrawing::Brush(Active?p->LipSyncGreen:ink),divider==8?4:14,5,2,10);
                }else if(id=="scene"){
                    g->DrawRectangle(pen,2,8,16,10);g->DrawLine(pen,2,4,17,1);g->DrawLine(pen,2,8,2,4);
                    for(int i=5;i<18;i+=5)g->DrawLine(pen,i,8,i-2,11);
                    g->DrawLine(pen,2,11,18,11);
                }else if(id=="action"){
                    for(int y=4;y<=16;y+=4)g->DrawLine(pen,2,y,y==16?12:18,y);
                }else if(id=="character"){
                    g->DrawEllipse(pen,7,2,6,7);g->DrawArc(pen,3,11,14,13,180,180);
                }else if(id=="parenthetical"){
                    g->DrawArc(pen,3,1,10,18,115,130);g->DrawArc(pen,7,1,10,18,-65,130);
                    for(int i=7;i<15;i+=3)g->FillEllipse(OdysseyDrawing::Brush(ink),i-1,9,2,2);
                }else if(id=="dialogue"){
                    g->DrawPolygon(pen,gcnew array<Point>{Point(2,3),Point(18,3),Point(18,14),Point(9,14),Point(5,18),Point(5,14),Point(2,14)});
                    g->DrawLine(pen,5,7,15,7);g->DrawLine(pen,5,10,12,10);
                }else{
                    g->DrawLine(pen,2,10,17,10);g->DrawLines(pen,gcnew array<Point>{Point(11,4),Point(17,10),Point(11,16)});
                }
                delete pen;g->Restore(state);
            }
            if(Labelled)TextRenderer::DrawText(g,Caption,Font,Rectangle(x+size+pad,0,Width-x-size-pad,Height),
                Active?p->BrandWhite:p->Text,TextFormatFlags::NoPrefix|TextFormatFlags::NoPadding|TextFormatFlags::VerticalCenter);
            if(Active)g->FillRectangle(OdysseyDrawing::Brush(p->LipSyncGreen),0,Height-2,Width,2);
            if(Focused&&ShowFocusCues)ControlPaint::DrawFocusRectangle(g,Rectangle::Inflate(ClientRectangle,-2,-2),ink,BackColor);
        }
    };

    ref class WriterBar sealed : OdysseyPanel {
        int Px(int value){return OdysseyThemeManager::Scale(this,value);}
    protected:
        virtual void OnLayout(LayoutEventArgs^ e) override{
            OdysseyPanel::OnLayout(e);
            int square=Px(30),gap=Px(9),left=Px(3),right=Width-left;
            int full=7*square+3*gap+2*left,compact=full,views=0;
            for each(WriterButton^ b in Controls){
                int label=TextRenderer::MeasureText(b->Text,Font).Width+Px(8);
                if(b->Group==2){
                    full+=square+label;
                    String^ shortName=b->Name=="character"?"Cue":b->Name=="parenthetical"?"Aside":
                        b->Name=="transition"?"Cut":b->Name=="dialogue"?"Line":b->Text;
                    compact+=square+TextRenderer::MeasureText(shortName,Font).Width;
                    b->Caption=shortName;
                }
                if(b->Group==3)views+=label;
            }
            bool expanded=Width>=full;
            for each(WriterButton^ b in Controls){
                bool labelled=b->Group==2?Width>=compact:b->Group==3&&(Width>=full+views||Width<compact);
                if(expanded)b->Caption=b->Text;
                int w=square+(labelled?TextRenderer::MeasureText(b->Caption,Font).Width+(expanded||b->Group==3?Px(8):0):0);
                if(b->Name=="undo"||b->Name=="scene")left+=gap;
                if(b->Group==3)right-=w;
                b->Labelled=labelled;b->SetBounds(b->Group==3?right:left,Px(3),w,Height-Px(6));
                if(b->Group!=3)left+=w;
            }
        }
        virtual void OnPaint(PaintEventArgs^ e) override{
            OdysseyPanel::OnPaint(e);
            auto pen=OdysseyDrawing::Pen(OdysseyThemeManager::Palette->Grid);
            for each(String^ id in gcnew array<String^>{"undo","scene","outline"}){
                auto b=Controls[id];if(b==nullptr)continue;
                int x=b->Left-Px(5);e->Graphics->DrawLine(pen,x,Px(7),x,Height-Px(7));
            }
        }
    };

    ScreenplayForm::ScreenplayForm(Application::DocumentSession^ session)
    {
        session_=session;
        Build();
    }
    ScreenplayForm::ScreenplayForm(Application::DocumentSession^ session,ProductionWorkflowControl^ workspace)
    {
        session_=session;
        workspace_=workspace;
        Build();
    }
    void ScreenplayForm::Build()
    {
        original_=workspace_==nullptr?session_->Project->Screenplay:workspace_->ReadScreenplay();
        documentId_=session_->Project->Id;
        workspacePath_=workspace_==nullptr?String::Empty:workspace_->WorkspacePath;
        SuspendLayout();
        Text="Screenplay Writer";
        StartPosition=FormStartPosition::CenterParent;
        Size=Drawing::Size(1220,730);
        MinimumSize=Drawing::Size(790,440);
        AutoScaleMode=System::Windows::Forms::AutoScaleMode::Dpi;
        AutoScaleDimensions=SizeF(96,96);
        Padding=System::Windows::Forms::Padding(6);
        tips_=gcnew OdysseyToolTip();
        tools_=gcnew WriterBar();tools_->Height=36;tools_->Dock=DockStyle::Top;
        tools_->AccessibleName="Screenplay tools";
        tools_->SuspendLayout();
        AddTool("open","Open","Open a Fountain, text or Word script  (Ctrl+O)");
        AddTool("save","Save As","Save a separate draft  (Ctrl+S)");
        AddTool("undo","Undo","Undo typing  (Ctrl+Z)");
        AddTool("redo","Redo","Redo typing  (Ctrl+Y)");
        AddTool("find","Find","Find and replace  (Ctrl+F)");
        AddTool("scene","Scene","Start a scene  (Ctrl+1)");
        AddTool("action","Action","Describe the action  (Ctrl+2)");
        AddTool("character","Character","Add a speaker  (Ctrl+3)");
        AddTool("parenthetical","Parenthetical","Add a delivery note  (Ctrl+4)");
        AddTool("dialogue","Dialogue","Add spoken words  (Ctrl+5)");
        AddTool("transition","Transition","Insert a transition  (Ctrl+6)");
        AddTool("preview","Preview","Show or hide the formatted page  (F7)");
        AddTool("outline","Outline","Show or hide scenes and cast  (F6)");
        tools_->ResumeLayout(false);
        BuildSearch();

        work_=gcnew OdysseySplitContainer();work_->Size=Drawing::Size(1180,600);
        work_->Dock=DockStyle::Fill;work_->FixedPanel=FixedPanel::Panel1;
        work_->Panel1MinSize=146;work_->Panel2MinSize=460;work_->SplitterDistance=236;
        auto nav=gcnew OdysseyTableLayoutPanel();nav->Dock=DockStyle::Fill;nav->ColumnCount=1;nav->RowCount=5;
        nav->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Percent,100));
        for each(int value in gcnew array<int>{26,-55,26,-45,32})
            nav->RowStyles->Add(gcnew RowStyle(value>0?SizeType::Absolute:SizeType::Percent,(float)Math::Abs(value)));
        sceneTitle_=gcnew OdysseyPanelTitle("Scenes");castTitle_=gcnew OdysseyPanelTitle("Cast");
        scenes_=gcnew OdysseyListBox();cast_=gcnew OdysseyListBox();
        scenes_->AccessibleName="Scene outline";cast_->AccessibleName="Characters and dialogue counts";
        for each(ListBox^ list in gcnew array<ListBox^>{scenes_,cast_}){
            list->IntegralHeight=false;list->BorderStyle=BorderStyle::None;list->Dock=DockStyle::Fill;
        }
        scenes_->SelectedIndexChanged+=gcnew EventHandler(this,&ScreenplayForm::SceneChanged);
        cast_->DoubleClick+=gcnew EventHandler(this,&ScreenplayForm::InsertCue);
        tips_->SetToolTip(scenes_,"Select a scene to jump to it.");
        tips_->SetToolTip(cast_,"Double-click a name to insert a character cue.");
        nav->Controls->Add(sceneTitle_,0,0);nav->Controls->Add(OdysseyScrollHost::Wrap(scenes_),0,1);
        nav->Controls->Add(castTitle_,0,2);nav->Controls->Add(OdysseyScrollHost::Wrap(cast_),0,3);
        auto cue=gcnew OdysseyButton();cue->Text="Insert character";cue->CompactHeight=true;
        cue->Dock=DockStyle::Fill;cue->Enabled=false;cue_=cue;
        cue->Click+=gcnew EventHandler(this,&ScreenplayForm::InsertCue);
        nav->Controls->Add(cue,0,4);work_->Panel1->Controls->Add(nav);

        panes_=gcnew OdysseySplitContainer();panes_->Size=Drawing::Size(968,600);
        panes_->Dock=DockStyle::Fill;panes_->Panel1MinSize=205;panes_->Panel2MinSize=215;panes_->SplitterDistance=456;
        work_->Panel2->Controls->Add(panes_);
        sourceTitle_=gcnew OdysseyPanelTitle("Screenplay source");
        sourceTitle_->Detail="Fountain";sourceTitle_->Dock=DockStyle::Top;sourceTitle_->Height=26;
        auto heading=gcnew OdysseyPanelTitle("Page preview");heading->Dock=DockStyle::Top;heading->Height=26;
        editor_=gcnew OdysseyRichTextBox();
        editor_->Dock=DockStyle::Fill;editor_->Tag="writer-source";
        editor_->DetectUrls=false;editor_->MaxLength=4000000;editor_->WordWrap=true;
        editor_->AcceptsTab=false;editor_->HideSelection=false;editor_->AccessibleName="Screenplay source";
        editor_->Text=original_;editor_->ClearUndo();saved_=editor_->Text;
        auto source=gcnew OdysseyPanel();source->Dock=DockStyle::Fill;source->Padding=System::Windows::Forms::Padding(5,7,1,3);
        source->Controls->Add(OdysseyScrollHost::Wrap(editor_));
        panes_->Panel1->Controls->Add(source);panes_->Panel1->Controls->Add(sourceTitle_);
        page_=gcnew ScreenplayReadingControl();
        tips_->SetToolTip(page_,"Double-click a paragraph to edit it in the source.");
        auto paper=gcnew OdysseyPanel();paper->Dock=DockStyle::Fill;
        paper->Padding=System::Windows::Forms::Padding(11,9,9,9);
        paper->Controls->Add(OdysseyScrollHost::Wrap(page_));
        panes_->Panel2->Controls->Add(paper);panes_->Panel2->Controls->Add(heading);
        auto bottom=gcnew OdysseyPanel();
        bottom->Dock=DockStyle::Bottom;
        bottom->Height=34;
        bottom->Padding=System::Windows::Forms::Padding(3,4,3,0);
        status_=gcnew Label();
        status_->TextAlign=ContentAlignment::MiddleLeft;
        status_->Dock=DockStyle::Fill;
        status_->AutoEllipsis=true;
        status_->UseMnemonic=false;
        auto apply=gcnew OdysseyButton();
        apply->Primary=true;
        apply_=apply;
        apply_->Text="Apply to project";
        apply_->Dock=DockStyle::Right;
        apply_->Width=145;
        apply_->Click+=gcnew EventHandler(this,&ScreenplayForm::Apply);
        bottom->Controls->Add(status_);
        bottom->Controls->Add(apply_);
        position_=gcnew Label();position_->Width=110;position_->TextAlign=ContentAlignment::MiddleLeft;
        position_->Dock=DockStyle::Left;bottom->Controls->Add(position_);
        Controls->Add(work_);
        Controls->Add(search_);
        Controls->Add(bottom);
        Controls->Add(tools_);
        OdysseyThemeManager::Apply(this);
        paper->BackColor=OdysseyThemeManager::Palette->Grid;
        editorFont_=gcnew Drawing::Font("Consolas",11);
        editor_->Font=editorFont_;
        debounce_=gcnew Timer();
        debounce_->Interval=240;
        debounce_->Tick+=gcnew EventHandler(this,&ScreenplayForm::Render);
        preview_=gcnew BackgroundWorker();
        preview_->DoWork+=gcnew DoWorkEventHandler(this,&ScreenplayForm::Prepare);
        preview_->RunWorkerCompleted+=gcnew RunWorkerCompletedEventHandler(this,&ScreenplayForm::Prepared);
        editor_->TextChanged+=gcnew EventHandler(this,&ScreenplayForm::Edit);
        uppercaseStart_=-1;
        editor_->KeyPress+=gcnew KeyPressEventHandler(this,&ScreenplayForm::TypeCharacter);
        editor_->KeyDown+=gcnew KeyEventHandler(this,&ScreenplayForm::SourceKey);
        editor_->SelectionChanged+=gcnew EventHandler(this,&ScreenplayForm::CaretChanged);
        page_->SizeChanged+=gcnew EventHandler(this,&ScreenplayForm::FitPage);
        page_->MouseDoubleClick+=gcnew MouseEventHandler(this,&ScreenplayForm::JumpToSource);
        ResumeLayout(true);
        FormClosing+=gcnew FormClosingEventHandler(this,&ScreenplayForm::Closing);
        ActiveControl=editor_;
        Edit(nullptr,EventArgs::Empty);
    }
    ScreenplayForm::~ScreenplayForm()
    {
        closing_=true;
        delete debounce_;delete tips_;
        if(preview_!=nullptr&&!preview_->IsBusy)delete preview_;
        delete editorFont_;
    }
    void ScreenplayForm::AddTool(String^ action,String^ text,String^ tip)
    {
        auto b=gcnew WriterButton();b->Name=action;b->Text=text;b->AccessibleName=text;
        b->Group=tools_->Controls->Count<2?0:tools_->Controls->Count<5?1:tools_->Controls->Count<11?2:3;
        b->Caption=text;b->Active=b->Group==3;
        tips_->SetToolTip(b,tip);b->Click+=gcnew EventHandler(this,&ScreenplayForm::Tool);
        tools_->Controls->Add(b);
    }
    void ScreenplayForm::BuildSearch()
    {
        search_=gcnew OdysseyFlowLayoutPanel();search_->Dock=DockStyle::Top;
        search_->Height=34;search_->Visible=false;search_->WrapContents=false;
        find_=gcnew OdysseyTextBox();replacement_=gcnew OdysseyTextBox();
        for each(TextBox^ field in gcnew array<TextBox^>{find_,replacement_}){
            field->Width=112;field->Tag="compact-field";
            field->AccessibleName=field==find_?"Find":"Replace with";
            field->KeyDown+=gcnew KeyEventHandler(this,&ScreenplayForm::SearchKey);
            auto label=gcnew Label();label->Text=field->AccessibleName;label->AutoSize=true;
            label->Margin=System::Windows::Forms::Padding(5,7,3,0);
            search_->Controls->Add(label);search_->Controls->Add(field);
        }
        for each(String^ name in gcnew array<String^>{"Previous","Next","Replace","Close"}){
            auto button=gcnew OdysseyButton();button->Text=name;button->CompactHeight=true;
            button->Width=name=="Previous"||name=="Replace"?75:54;
            button->Click+=gcnew EventHandler(this,&ScreenplayForm::SearchCommand);
            search_->Controls->Add(button);
        }
        matches_=gcnew Label();matches_->AutoSize=true;matches_->Margin=System::Windows::Forms::Padding(3,7,0,0);
        search_->Controls->Add(matches_);
    }
    void ScreenplayForm::ShowSearch(bool replace)
    {
        auto selected=editor_->SelectedText;
        if(selected->Length>0&&selected->Length<=256&&!selected->Contains("\n"))find_->Text=selected;
        search_->Visible=true;matches_->Text="";
        TextBox^ field=replace&&find_->TextLength>0?replacement_:find_;
        field->Focus();field->SelectAll();
    }
    void ScreenplayForm::SearchCommand(Object^ sender,EventArgs^)
    {
        auto action=safe_cast<Button^>(sender)->Text;
        if(action=="Close"){search_->Visible=false;editor_->Focus();return;}
        if(action=="Replace"&&!applying_&&find_->TextLength>0&&
            String::Equals(editor_->SelectedText,find_->Text,StringComparison::OrdinalIgnoreCase)){
            uppercaseStart_=-1;editor_->SelectedText=replacement_->Text;
        }
        FindMatch(action=="Previous");
    }
    void ScreenplayForm::SearchKey(Object^,KeyEventArgs^ e)
    {
        if(e->KeyCode==Keys::Enter){e->SuppressKeyPress=true;FindMatch(e->Shift);}
    }
    void ScreenplayForm::FindMatch(bool previous)
    {
        String^ term=find_->Text;
        if(term->Length==0){find_->Focus();return;}
        auto text=editor_->Text;
        int first=editor_->SelectionStart,after=first+editor_->SelectionLength;
        auto mode=StringComparison::OrdinalIgnoreCase;
        int index=previous?(first>0?text->LastIndexOf(term,first-1,mode):-1):text->IndexOf(term,after,mode);
        bool wrapped=index<0;
        if(wrapped)index=previous?text->LastIndexOf(term,mode):text->IndexOf(term,mode);
        matches_->Text=index<0?"No match":wrapped?"Wrapped":"";
        if(index>=0){editor_->Select(index,term->Length);editor_->ScrollToCaret();}
    }
    bool ScreenplayForm::ProcessCmdKey(Message% message,Keys keys)
    {
        if(keys==Keys::Escape&&search_->Visible){search_->Visible=false;editor_->Focus();return true;}
        if(keys==(Keys::Control|Keys::F)||keys==(Keys::Control|Keys::H)){ShowSearch(keys==(Keys::Control|Keys::H));return true;}
        if(keys==Keys::F3||keys==(Keys::Shift|Keys::F3)){
            if(!search_->Visible)ShowSearch(false);FindMatch(keys!=Keys::F3);return true;
        }
        if(keys==Keys::F6||keys==Keys::F7){Command(keys==Keys::F6?"outline":"preview");return true;}
        if(keys==(Keys::Control|Keys::O)||keys==(Keys::Control|Keys::S)){Command(keys==(Keys::Control|Keys::O)?"open":"save");return true;}
        int index=(int)keys-(int)(Keys::Control|Keys::D1);
        if(index>=0&&index<6){Command((gcnew array<String^>{"scene","action","character","parenthetical","dialogue","transition"})[index]);return true;}
        return OdysseyEditorWindow::ProcessCmdKey(message,keys);
    }
    void ScreenplayForm::DraftState()
    {
        bool modified=editor_->Text!=saved_;
        Text=modified?"Screenplay Writer *":"Screenplay Writer";
        sourceTitle_->Detail=modified?"Draft":"Fountain";
    }
    void ScreenplayForm::SceneChanged(Object^,EventArgs^)
    {
        int index=scenes_->SelectedIndex;
        if(syncing_||installed_!=revision_||formatted_==nullptr||index<0)return;
        editor_->Select(formatted_->SceneStarts[index],0);editor_->ScrollToCaret();
        CaretChanged(nullptr,EventArgs::Empty);
    }
    void ScreenplayForm::InsertCue(Object^,EventArgs^)
    {
        if(applying_||installed_!=revision_||cast_->SelectedIndex<0||characters_==nullptr)return;
        auto name=characters_[cast_->SelectedIndex];
        editor_->Select(editor_->SelectionStart+editor_->SelectionLength,0);
        Insert("character");editor_->SelectedText=name->ToUpperInvariant();editor_->Focus();
    }
    void ScreenplayForm::CaretChanged(Object^,EventArgs^)
    {
        if(syncing_||formatted_==nullptr||installed_!=revision_||closing_)return;
        int caret=editor_->SelectionStart;
        int scene=formatted_->SceneStarts->BinarySearch(caret);
        if(scene<0)scene=(~scene)-1;
        syncing_=true;
        try{
            if(scenes_->SelectedIndex!=scene)scenes_->SelectedIndex=scene;
            int paragraph=formatted_->SourceStarts->BinarySearch(caret);
            if(paragraph<0)paragraph=(~paragraph)-1;
            position_->Text=scene<0?"Draft":String::Format("Scene {0} of {1}",scene+1,formatted_->Scenes->Count);
            if(paragraph==paragraph_)return;
            paragraph_=paragraph;
            if(paragraph>=0&&!panes_->Panel2Collapsed){
                page_->Select(Math::Min(page_->TextLength,formatted_->PageStarts[paragraph]),0);
                page_->ScrollToCaret();
            }
        }finally{syncing_=false;}
    }
    void ScreenplayForm::FitPage(Object^,EventArgs^)
    {
        if(!page_->IsHandleCreated||page_->ClientSize.Width<=0)return;
        float scale=Math::Max(.78f,Math::Min(1.f,page_->ClientSize.Width/(float)OdysseyThemeManager::Scale(this,400)));
        if(Math::Abs(page_->ZoomFactor-scale)>.02f)page_->ZoomFactor=scale;
    }
    void ScreenplayForm::JumpToSource(Object^,MouseEventArgs^ e)
    {
        if(formatted_==nullptr||installed_!=revision_||e->Button!=System::Windows::Forms::MouseButtons::Left)return;
        int paragraph=formatted_->PageStarts->BinarySearch(page_->GetCharIndexFromPosition(e->Location));
        if(paragraph<0)paragraph=(~paragraph)-1;
        if(paragraph>=0){
            editor_->Select(formatted_->SourceStarts[paragraph],0);editor_->ScrollToCaret();editor_->Focus();
        }
    }
    bool ScreenplayForm::ConfirmDiscard()
    {
        return editor_->Text==saved_ || MessageBox::Show(this,"Discard this draft? Save As keeps a copy without changing the project.",
            Text,MessageBoxButtons::YesNo,MessageBoxIcon::Question,MessageBoxDefaultButton::Button2)==System::Windows::Forms::DialogResult::Yes;
    }
    void ScreenplayForm::Tool(Object^ sender,EventArgs^)
    {
        Command(safe_cast<Button^>(sender)->Name);
    }
    void ScreenplayForm::Command(String^ action)
    {
        if(applying_)return;
        try
        {
            if(action=="outline"||action=="preview"){
                auto tool=safe_cast<WriterButton^>(tools_->Controls[action]);
                tool->Active=!tool->Active;tool->Invalidate();
                if(action=="outline")work_->Panel1Collapsed=!tool->Active;
                else{panes_->Panel2Collapsed=!tool->Active;paragraph_=-2;CaretChanged(nullptr,EventArgs::Empty);}
            }
            else if(action=="find"){ShowSearch(false);return;}
            else if(action=="undo"){if(editor_->CanUndo)editor_->Undo();}
            else if(action=="redo"){if(editor_->CanRedo)editor_->Redo();}
            else if(action=="open")
            {
                auto dialog=gcnew OpenFileDialog();
                try
                {
                    dialog->Filter="Screenplays|*.fountain;*.txt;*.docx";
                    if(dialog->ShowDialog(this)!=System::Windows::Forms::DialogResult::OK || !ConfirmDiscard())return;
                    uppercaseStart_=-1;
                    editor_->Text=ScreenplayDocumentImporter::Load(dialog->FileName);
                    editor_->ClearUndo();
                    saved_=editor_->Text;DraftState();
                }
                finally {delete dialog;}
            }
            else if(action=="save")
            {
                auto dialog=gcnew SaveFileDialog();
                try
                {
                    dialog->Filter="Fountain screenplay|*.fountain|Plain text|*.txt";
                    dialog->FileName="Screenplay";
                    if(dialog->ShowDialog(this)!=System::Windows::Forms::DialogResult::OK)return;
                    String^ ext=Path::GetExtension(dialog->FileName)->ToLowerInvariant();
                    if(ext!=".fountain" && ext!=".txt")throw gcnew FormatException("Use .fountain or .txt.");
                    DialogueProjectSerializer::WriteAtomic(dialog->FileName,editor_->Text);
                    saved_=editor_->Text;DraftState();
                    status_->Text="Saved "+Path::GetFileName(dialog->FileName)+". Apply to update the project.";
                }
                finally {delete dialog;}
            }
            else Insert(action);
            editor_->Focus();
        }
        catch(Exception^ error){status_->Text=error->Message;}
    }
    void ScreenplayForm::Insert(String^ role)
    {
        auto selected=editor_->SelectedText->Trim();
        bool blank=selected->Length==0;
        bool block=role=="scene"||role=="character"||role=="action"||role=="transition";
        String^ body=selected;
        if(role=="scene")
        {
            if(blank)body="INT. LOCATION - DAY";
            else if(!Regex::IsMatch(body,"^(INT|EXT)\\.",RegexOptions::IgnoreCase))body="INT. "+body;
        }
        else if(role=="character" && blank)body="CHARACTER";
        else if(role=="parenthetical")body=blank?"quietly":body->Trim('(',')');
        else if(role=="dialogue" && blank)body="Dialogue.";
        else if(role=="action" && blank)body="Describe the action.";
        else if(role=="transition" && blank)body="CUT TO:";
        if(role=="scene"||role=="character"||role=="transition")body=body->ToUpperInvariant();
        int start=editor_->SelectionStart;
        auto source=editor_->Text;
        // Typing over the selected note leaves the caret just inside its closing bracket.
        if(blank && start<source->Length && source[start]==')' && role!="parenthetical")
        {
            ++start;
            editor_->Select(start,0);
        }
        String^ before=source->Substring(0,start);
        String^ after=source->Substring(start+editor_->SelectionLength);
        String^ lead=before->Length==0||before->EndsWith("\n")?"":"\n";
        if(block && before->Length>0 && !(before+lead)->EndsWith("\n\n"))lead+="\n";
        String^ tail=after->Length==0||after->StartsWith("\n")?"":"\n";
        if((role=="scene"||role=="transition"||role=="action") && after->Length>0 && !(tail+after)->StartsWith("\n\n"))tail+="\n";
        if(role=="parenthetical"){lead+="(";tail=")"+tail;}
        uppercaseStart_=(role=="character" || role=="scene" || role=="transition")?start+lead->Length:-1;
        editor_->SelectedText=lead+body+tail;
        editor_->Select(start+lead->Length+(blank?0:body->Length),blank?body->Length:0);
        editor_->ScrollToCaret();
    }
    void ScreenplayForm::TypeCharacter(Object^,KeyPressEventArgs^ e)
    {
        if(uppercaseStart_<0 || Char::IsControl(e->KeyChar))return;
        int caret=editor_->SelectionStart;
        if(caret<uppercaseStart_ || editor_->TextLength==0 || editor_->Text->LastIndexOf('\n',Math::Max(0,caret-1))+1!=uppercaseStart_)
            uppercaseStart_=-1;
        else e->KeyChar=Char::ToUpperInvariant(e->KeyChar);
    }
    void ScreenplayForm::SourceKey(Object^,KeyEventArgs^ e)
    {
        if(e->KeyCode==Keys::Enter)uppercaseStart_=-1;
        if(e->KeyData!=Keys::Enter || editor_->SelectionLength>0)return;
        int caret=editor_->SelectionStart;
        String^ source=editor_->Text;
        if(caret<source->Length && source[caret]==')' && (caret+1==source->Length || source[caret+1]=='\n'))
        {
            editor_->Select(caret+1,0);
            caret++;
        }
        if(caret<source->Length && source[caret]!='\n')return;
        int first=caret==0?0:source->LastIndexOf('\n',caret-1)+1;
        auto line=source->Substring(first,caret-first)->Trim();
        if(line->Length==0)return;
        // Standard screenplay blocks stay together. Shift+Enter always inserts one line.
        bool cue=Regex::IsMatch(line,"^\\p{Lu}[\\p{Lu}\\p{N} ._'()-]{0,79}$") &&
            !Regex::IsMatch(line,"^(INT|EXT)\\.");
        if(cue||line->StartsWith("(")||line->StartsWith("[speaker]")||line->StartsWith("[delivery]"))return;
        e->SuppressKeyPress=true;
        editor_->SelectedText="\n\n";
    }
    void ScreenplayForm::Edit(Object^,EventArgs^)
    {
        // RichEdit can report a theme refresh as a text edit. Keep an up-to-date
        // paragraph map usable until the source actually changes.
        if(formatted_!=nullptr&&installed_==revision_&&editor_->TextLength==formatted_->Source->Length&&
            editor_->Text==formatted_->Source)return;
        ++revision_;
        cue_->Enabled=false;
        if(editor_->TextLength==0||uppercaseStart_>=editor_->TextLength)uppercaseStart_=-1;
        pending_=true;
        debounce_->Stop();
        debounce_->Start();
        if(editor_->TextLength==0)status_->Text="Start with Scene, then add a character and dialogue.";
        if(Text=="Screenplay Writer"){Text="Screenplay Writer *";sourceTitle_->Detail="Draft";}
    }
    void ScreenplayForm::Render(Object^,EventArgs^)
    {
        debounce_->Stop();
        if(preview_->IsBusy || !pending_)return;
        pending_=false;
        DraftState();
        auto colors=OdysseyThemeManager::Palette;
        preview_->RunWorkerAsync(gcnew array<Object^>{revision_,editor_->Text,
            gcnew array<Color>{colors->Text,colors->Accent,colors->Muted,colors->Panel}});
    }
    void ScreenplayForm::Prepare(Object^,DoWorkEventArgs^ e)
    {
        auto args=safe_cast<array<Object^>^>(e->Argument);
        auto text=safe_cast<String^>(args[1]);
        auto prepared=ScreenplayReadingControl::PreparePage(text,safe_cast<array<Color>^>(args[2]));
        String^ report;
        auto counts=gcnew System::Collections::Generic::SortedDictionary<String^,int>(StringComparer::OrdinalIgnoreCase);
        int words=0;
        try{
            auto lines=ScreenplayParser::Parse(text,nullptr);
            for each(auto line in lines){
                int count=0;counts->TryGetValue(line->Character,count);counts[line->Character]=count+1;
                bool space=true;
                for each(wchar_t ch in line->Text){
                    bool separator=Char::IsWhiteSpace(ch);
                    if(!separator&&space)++words;
                    space=separator;
                }
            }
            report=lines->Count==0?"Add a character, then write their dialogue on the next line.":
                String::Format("{0} dialogue {1}     /     {2} spoken {3}",lines->Count,lines->Count==1?"line":"lines",words,words==1?"word":"words");
        }catch(Exception^ error){report=error->Message;}
        e->Result=gcnew array<Object^>{args[0],prepared,report,counts};
    }
    void ScreenplayForm::Prepared(Object^,RunWorkerCompletedEventArgs^ e)
    {
        if(closing_){delete preview_;return;}
        if(pending_){debounce_->Start();return;}
        if(e->Error!=nullptr){status_->Text=e->Error->Message;return;}
        auto result=safe_cast<array<Object^>^>(e->Result);
        if(safe_cast<int>(result[0])!=revision_)return;
        auto view=safe_cast<PreparedScreenplay^>(result[1]);
        auto counts=safe_cast<System::Collections::Generic::SortedDictionary<String^,int>^>(result[3]);
        String^ selected=cast_->SelectedIndex<0?nullptr:characters_[cast_->SelectedIndex];
        syncing_=true;scenes_->BeginUpdate();cast_->BeginUpdate();
        try{
            page_->Install(view);FitPage(nullptr,EventArgs::Empty);formatted_=view;installed_=revision_;paragraph_=-2;
            scenes_->Items->Clear();cast_->Items->Clear();
            int number=0;
            for each(String^ heading in view->Scenes)scenes_->Items->Add(String::Format("{0:00}   {1}",++number,heading));
            sceneTitle_->Detail=number.ToString();castTitle_->Detail=counts->Count.ToString();
            characters_=gcnew array<String^>(counts->Count);
            int i=0;
            for each(auto pair in counts){
                characters_[i]=pair.Key;cast_->Items->Add(String::Format("{0}    ({1})",pair.Key,pair.Value));
                if(pair.Key==selected)cast_->SelectedIndex=i;
                ++i;
            }
            if(cast_->SelectedIndex<0&&i>0)cast_->SelectedIndex=0;
            cue_->Enabled=i>0;
        }finally{scenes_->EndUpdate();cast_->EndUpdate();syncing_=false;}
        CaretChanged(nullptr,EventArgs::Empty);
        if(!applying_&&view->Source->Length>0)status_->Text=safe_cast<String^>(result[2]);
    }
    void ScreenplayForm::Apply(Object^,EventArgs^)
    {
        if(applying_)return;
        try
        {
            String^ text=editor_->Text;
            if(ScreenplayParser::Parse(text,nullptr)->Count==0)
                throw gcnew FormatException("Add a speaker and a line of dialogue before applying.");
            if(workspace_!=nullptr)
            {
                if(workspacePath_!=workspace_->WorkspacePath ||
                    (!workspace_->HasWorkspace && session_->Project->Id!=documentId_))
                    throw gcnew InvalidOperationException("The project changed. Save a copy and reopen the writer.");
                if(!workspace_->HasWorkspace)
                {
                    workspace_->NewWorkspace();
                    if(!workspace_->HasWorkspace)return;
                    workspacePath_=workspace_->WorkspacePath;
                    original_=workspace_->ReadScreenplay();
                }
                applying_=true;
                apply_->Enabled=false;
                editor_->ReadOnly=true;
                status_->Text="Updating the project screenplay...";
                workspace_->ApplyScreenplay(text,original_,gcnew System::Action<Exception^>(this,&ScreenplayForm::Applied));
                return;
            }
            if(session_->Project->Id!=documentId_ || session_->Project->Screenplay!=original_)
                throw gcnew InvalidOperationException("The script changed. Save a copy and reopen the writer.");
            auto project=DialogueProjectSerializer::Deserialize(session_->Snapshot());
            project->Lines=ScreenplayParser::Parse(text,project->Lines);
            project->Screenplay=text;
            DialogueProjectSerializer::Validate(project);
            session_->ApplySnapshot(DialogueProjectSerializer::Serialize(project));
            session_->SelectLine(0);
            Applied(nullptr);
        }
        catch(Exception^ error){Applied(error);}
    }
    void ScreenplayForm::Applied(Exception^ error)
    {
        if(closing_)return;
        applying_=false;
        apply_->Enabled=true;
        editor_->ReadOnly=false;
        if(error!=nullptr)
        {
            status_->Text=error->Message;
            if(workspace_!=nullptr)workspace_->WriteOutput("Error",error->Message);
            return;
        }
        original_=saved_=editor_->Text;DraftState();
        status_->Text="Screenplay applied. Review dialogue in the main window.";
        if(workspace_!=nullptr)workspace_->WriteOutput("Info","Screenplay updated from Screenplay Writer.");
    }
    void ScreenplayForm::Closing(Object^,FormClosingEventArgs^ e)
    {
        if(applying_ || !ConfirmDiscard())e->Cancel=true;
    }
}}
