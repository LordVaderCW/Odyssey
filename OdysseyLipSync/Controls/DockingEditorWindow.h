#pragma once
#include "../UI/DockOverlay.h"
#include "../UI/OdysseyDockManager.h"

namespace OdysseyLipSync { namespace Controls {
using namespace System;
using namespace System::Windows::Forms;
using namespace System::Drawing;
using namespace System::Collections::Generic;
using namespace OdysseyLipSync::UI;

public ref class EditorPlacement sealed {
public:
    property int Index; property int X; property int Y; property int Width; property int Height;
    property bool Maximized;
};
public ref class EditorGroup sealed {
public:
    property List<int>^ Pages; property int Selected;
    property bool Stacked; property double Ratio;
    property EditorGroup^ First; property EditorGroup^ Second;
};
public ref class EditorWorkspace sealed {
public:
    property int Version; property EditorGroup^ Root;
    property EditorPlacement^ Window; property List<EditorPlacement^>^ Floating;
};

public ref class DockingEditorWindow : public OdysseyEditorWindow {
    DockingEditorWindow^ parentEditor_;
    OdysseyTabControl ^tabs_,^active_,^source_,^target_;
    List<OdysseyTabControl^>^ groups_;
    List<TabPage^>^ order_;
    OdysseyButton^ dockButton_;
    OdysseyToolTip^ tips_;
    TabPage^ dragPage_;
    Point dragStart_;
    EditorDockOverlay ^preview_,^guides_;
    EditorDrop drop_;
    bool moving_,showing_;

    DockingEditorWindow^ Root(){return parentEditor_==nullptr?this:parentEditor_;}
    IDockPlaybackHost^ PlaybackHost(){return dynamic_cast<IDockPlaybackHost^>(Root()->Owner);}
    void EnabledChangedInEditor(Object^,EventArgs^){
        if(!tabs_->Enabled)CancelDrag();
        for each(auto group in groups_)if(group!=tabs_)group->Enabled=tabs_->Enabled;
        for each(Form^ form in OwnedForms)if(dynamic_cast<DockingEditorWindow^>(form)!=nullptr)form->Enabled=tabs_->Enabled;
        PositionButton();
    }
    void PositionButton(){
        if(dockButton_==nullptr||active_==nullptr||!active_->IsHandleCreated||active_->IsDisposed)return;
        int size=OdysseyThemeManager::Scale(this,24),pad=OdysseyThemeManager::Scale(this,3);
        auto origin=PointToClient(active_->PointToScreen(Point::Empty));
        int left=active_->Width-size-pad;
        auto last=active_->GetHeaderHitBounds(active_->TabCount-1);
        dockButton_->Visible=active_->TabCount>0&&!last.IsEmpty&&last.Right<left;
        if(reset_!=nullptr){
            reset_->SetBounds(origin.X+left-(active_->TabCount>0?size+pad:0),origin.Y+pad,size,size);
            reset_->Visible=active_->TabCount==0||(!last.IsEmpty&&last.Right<left-size-pad);
            reset_->Enabled=tabs_->Enabled;
        }
        dockButton_->Enabled=tabs_->Enabled;
        dockButton_->SetBounds(origin.X+left,origin.Y+pad,size,size);
    }
    void ActivateGroup(Object^ sender,EventArgs^){
        active_=safe_cast<OdysseyTabControl^>(sender);PositionButton();NotifyActive(active_);
    }
    void LayoutGroup(Object^,EventArgs^){PositionButton();}
    void Bind(OdysseyTabControl^ group){
        groups_->Add(group);group->AnimationEditorIcons=!speech_;group->ContextMenuStrip=menu_;
        group->MouseDown+=gcnew MouseEventHandler(this,&DockingEditorWindow::Down);
        group->MouseMove+=gcnew MouseEventHandler(this,&DockingEditorWindow::DragTab);
        group->MouseUp+=gcnew MouseEventHandler(this,&DockingEditorWindow::Up);
        group->MouseCaptureChanged+=gcnew EventHandler(this,&DockingEditorWindow::CaptureChanged);
        group->Enter+=gcnew EventHandler(this,&DockingEditorWindow::ActivateGroup);
        group->SizeChanged+=gcnew EventHandler(this,&DockingEditorWindow::LayoutGroup);
        group->LocationChanged+=gcnew EventHandler(this,&DockingEditorWindow::LayoutGroup);
        group->SelectedIndexChanged+=gcnew EventHandler(this,&DockingEditorWindow::SelectionChanged);
        tips_->SetToolTip(group,"Drag a tab to a docking guide or double-click to float it.");
    }
    void Down(Object^ sender,MouseEventArgs^ e){
        CancelDrag();
        if(e->Button!=System::Windows::Forms::MouseButtons::Left)return;
        auto group=safe_cast<OdysseyTabControl^>(sender);
        for(int i=0;i<group->TabCount;++i)if(group->GetHeaderHitBounds(i).Contains(e->Location)){
            active_=source_=group;dragPage_=group->TabPages[i];dragStart_=e->Location;PositionButton();break;
        }
    }
    bool Moved(Point point){
        return Math::Abs(dragStart_.X-point.X)>=SystemInformation::DragSize.Width||
               Math::Abs(dragStart_.Y-point.Y)>=SystemInformation::DragSize.Height;
    }
    void DragTab(Object^,MouseEventArgs^ e){
        if(dragPage_!=nullptr&&(showing_||Moved(e->Location)))Preview(source_->PointToScreen(e->Location));
    }
    void Preview(Point screen){
        if(!showing_){
            showing_=true;
            if(parentEditor_!=nullptr)Opacity=.48;
            preview_=gcnew EditorDockOverlay(false);guides_=gcnew EditorDockOverlay(true);
        }
        drop_=EditorDrop::Outside;target_=nullptr;
        for each(auto group in Root()->groups_){
            if(!group->Visible||!group->Enabled)continue;
            auto area=group->RectangleToScreen(group->ClientRectangle);
            if(!area.Contains(screen))continue;
            target_=group;
            int unit=OdysseyThemeManager::Scale(group,36);
            if(group==source_&&group->SelectedIndex>=0&&screen.Y-area.Top<group->GetHeaderHitBounds(group->SelectedIndex).Bottom){
                guides_->Hide();preview_->Hide();return;
            }
            drop_=guides_->Target(area,screen,unit,group!=source_,group->TabCount>(group==source_?1:0),speech_);
            if(drop_!=EditorDrop::Outside){
                auto zone=area;
                int gutter=OdysseyThemeManager::Scale(group,6);
                if(drop_==EditorDrop::Left||drop_==EditorDrop::Right){
                    zone.Width=(area.Width-gutter)/2;if(drop_==EditorDrop::Right)zone.X=area.Right-zone.Width;
                }else if(drop_==EditorDrop::Top||drop_==EditorDrop::Bottom){
                    zone.Height=(area.Height-gutter)/2;if(drop_==EditorDrop::Bottom)zone.Y=area.Bottom-zone.Height;
                }
                preview_->Place(this,zone,drop_);
            }else FloatHint(screen);
            if(guides_->group_||guides_->rows_||guides_->sides_){
                guides_->Place(this,Rectangle(area.X+(area.Width-unit*3)/2,area.Y+(area.Height-unit*3)/2,3*unit,3*unit),drop_);
                guides_->Invalidate();
            }else guides_->Hide();
            return;
        }
        guides_->Hide();FloatHint(screen);
    }
    void FloatHint(Point screen){
        if(moving_){preview_->Hide();return;}
        auto area=Screen::FromPoint(screen)->WorkingArea;
        auto size=parentEditor_!=nullptr?Size:SizeFromClientSize(Drawing::Size(
            OdysseyThemeManager::Scale(this,1000),OdysseyThemeManager::Scale(this,616)));
        int w=Math::Min(area.Width,size.Width),h=Math::Min(area.Height,size.Height);
        auto box=Rectangle(Math::Max(area.Left,Math::Min(screen.X-70,area.Right-w)),
            Math::Max(area.Top,Math::Min(screen.Y-30,area.Bottom-h)),w,h);
        if(Left < -10000)box.Location=Location;
        preview_->Place(this,box,EditorDrop::Outside);
    }
    void CancelDrag(){
        if(showing_){
            if(parentEditor_!=nullptr)Opacity=1.;
            delete guides_;delete preview_;guides_=preview_=nullptr;
        }
        dragPage_=nullptr;target_=source_=nullptr;showing_=moving_=false;drop_=EditorDrop::Outside;
    }
    void CheckCapture(){if(source_!=nullptr&&!source_->Capture&&!moving_)CancelDrag();}
    void CaptureChanged(Object^,EventArgs^){
        // The custom tab strip releases capture immediately before MouseUp.
        if(dragPage_!=nullptr&&!source_->Capture&&IsHandleCreated)
            BeginInvoke(gcnew MethodInvoker(this,&DockingEditorWindow::CheckCapture));
    }
    void Up(Object^,MouseEventArgs^ e){
        if(dragPage_==nullptr)return;
        if(e->Button!=System::Windows::Forms::MouseButtons::Left){CancelDrag();return;}
        if(e->Clicks==2){CancelDrag();ToggleDock(nullptr,EventArgs::Empty);return;}
        if(!Moved(e->Location)){CancelDrag();return;}
        if(parentEditor_==nullptr&&source_->GetHeaderHitBounds(source_->SelectedIndex).Bottom>e->Y&&source_->ClientRectangle.Contains(e->Location)){
            CancelDrag();return;
        }
        Preview(source_->PointToScreen(e->Location));CompleteDrop();
    }
    void CompleteDrop(){
        auto page=dragPage_;auto target=target_;auto drop=drop_;bool title=moving_;
        Point location=preview_->Location;
        CancelDrag();
        if(drop!=EditorDrop::Outside)Root()->DockPage(page,target,drop);
        else if(parentEditor_==nullptr)FloatPage(page,location);
        else if(!title)Location=location;
    }
    OdysseyTabControl^ Split(OdysseyTabControl^ target,EditorDrop drop){
        bool horizontal=drop==EditorDrop::Top||drop==EditorDrop::Bottom;
        bool before=drop==EditorDrop::Left||drop==EditorDrop::Top;
        auto parent=target->Parent;
        auto split=gcnew OdysseySplitContainer();
        split->Dock=DockStyle::Fill;split->Size=target->Size;
        split->Orientation=horizontal?Orientation::Horizontal:Orientation::Vertical;
        split->SplitterWidth=OdysseyThemeManager::Scale(this,6);
        split->SplitterDistance=((horizontal?target->Height:target->Width)-split->SplitterWidth)/2;
        int minimum=OdysseyThemeManager::Scale(this,horizontal?(speech_?175:240):(speech_?225:350));
        split->Panel1MinSize=minimum;split->Panel2MinSize=minimum;
        auto added=gcnew OdysseyTabControl();Bind(added);
        parent->SuspendLayout();
        try{
            (before?split->Panel1:split->Panel2)->Controls->Add(added);
            (before?split->Panel2:split->Panel1)->Controls->Add(target);
            parent->Controls->Add(split);
        }finally{parent->ResumeLayout(true);}
        dockButton_->BringToFront();if(reset_!=nullptr)reset_->BringToFront();
        return added;
    }
    void Collapse(OdysseyTabControl^ empty){
        if(empty->TabCount||groups_->Count==1)return;
        auto split=safe_cast<OdysseySplitContainer^>(empty->Parent->Parent);
        auto other=empty->Parent==split->Panel1?split->Panel2:split->Panel1;
        auto survivor=other->Controls[0];
        auto parent=split->Parent;
        parent->SuspendLayout();
        try{
            // The workflow owns a stable reference to the original tab strip.
            if(empty==tabs_){
                auto leaf=survivor;
                while(dynamic_cast<OdysseySplitContainer^>(leaf)!=nullptr)
                    leaf=safe_cast<OdysseySplitContainer^>(leaf)->Panel1->Controls[0];
                auto donor=safe_cast<OdysseyTabControl^>(leaf);
                auto selected=donor->SelectedTab;
                while(donor->TabCount){
                    auto page=donor->TabPages[0];donor->TabPages->Remove(page);tabs_->TabPages->Add(page);
                }
                tabs_->SelectedTab=selected;
                if(donor==survivor)survivor=tabs_;
                else donor->Parent->Controls->Add(tabs_);
                if(active_==donor)active_=tabs_;
                empty=donor;
            }
            groups_->Remove(empty);if(active_==empty)active_=tabs_;
            tips_->SetToolTip(empty,nullptr);
            parent->Controls->Add(survivor);
            delete empty;delete split;
        }finally{parent->ResumeLayout(true);}
        dockButton_->BringToFront();if(reset_!=nullptr)reset_->BringToFront();
    }
    void Insert(OdysseyTabControl^ group,TabPage^ page){
        int insert=0;
        while(insert<group->TabCount&&order_->IndexOf(group->TabPages[insert])<order_->IndexOf(page))++insert;
        group->TabPages->Insert(insert,page);group->SelectedTab=page;active_=group;
    }
    void DockPage(TabPage^ page,OdysseyTabControl^ target,EditorDrop drop){
        auto source=safe_cast<OdysseyTabControl^>(page->Parent);
        auto window=safe_cast<DockingEditorWindow^>(source->FindForm());
        if(drop!=EditorDrop::Group)target=Split(target,drop);
        source->TabPages->Remove(page);Insert(target,page);
        if(window==this)Collapse(source);else window->Close();
        active_->Focus();PositionButton();
    }
    void ToggleDock(Object^,EventArgs^){
        if(parentEditor_!=nullptr){Close();return;}
        if(active_->SelectedTab!=nullptr)FloatPage(active_->SelectedTab,Point(Left+60,Top+60));
    }
    void FloatPage(TabPage^ page,Point position){
        auto source=dynamic_cast<OdysseyTabControl^>(page->Parent);
        if(parentEditor_!=nullptr||!groups_->Contains(source))return;
        auto detached=gcnew OdysseyTabControl();
        auto window=gcnew DockingEditorWindow(detached,this);
        window->Text=page->Text+(speech_?" - Speech Editor":" - Animation Editor");
        window->StartPosition=FormStartPosition::Manual;
        auto area=Screen::FromPoint(position)->WorkingArea;
        window->Location=Left < -10000?Location:Point(Math::Max(area.Left,Math::Min(position.X,area.Right-window->Width)),
            Math::Max(area.Top,Math::Min(position.Y,area.Bottom-window->Height)));
        source->TabPages->Remove(page);detached->TabPages->Add(page);
        Collapse(source);PositionButton();
        OdysseyThemeManager::Apply(window);window->Show(this);window->PositionButton();
    }
    String^ layoutPath_;
    Control^ stage_;
    OdysseyButton^ reset_;
    OdysseyContextMenu^ menu_;
    int defaultIndex_,currentIndex_;
    Drawing::Size defaultClient_;
    bool restoring_,loaded_,speech_;
    static Rectangle NormalBounds(Form^ window){
        return window->WindowState==FormWindowState::Normal?window->Bounds:window->RestoreBounds;
    }
    static void PlaceWindow(Form^ window,EditorPlacement^ saved){
        auto bounds=Rectangle(saved->X,saved->Y,saved->Width,saved->Height);
        if(bounds.Width<=0||bounds.Height<=0)return;
        auto area=Screen::FromRectangle(bounds)->WorkingArea;
        int width=Math::Max(window->MinimumSize.Width,Math::Min(bounds.Width,area.Width));
        int height=Math::Max(window->MinimumSize.Height,Math::Min(bounds.Height,area.Height));
        window->StartPosition=FormStartPosition::Manual;
        window->Bounds=Rectangle(Math::Max(area.Left,Math::Min(area.Right-width,bounds.X)),
            Math::Max(area.Top,Math::Min(area.Bottom-height,bounds.Y)),width,height);
        if(window->Owner!=nullptr&&window->Owner->Left < -10000)window->Location=window->Owner->Location;
        if(saved->Maximized)window->WindowState=FormWindowState::Maximized;
    }
    EditorPlacement^ Placement(DockingEditorWindow^ window,int index){
        auto b=NormalBounds(window);auto saved=gcnew EditorPlacement();
        saved->Index=index;saved->X=b.X;saved->Y=b.Y;saved->Width=b.Width;saved->Height=b.Height;
        saved->Maximized=window->WindowState==FormWindowState::Maximized;
        return saved;
    }
    EditorGroup^ CaptureGroup(Control^ control){
        auto group=gcnew EditorGroup();
        auto strip=dynamic_cast<OdysseyTabControl^>(control);
        if(strip!=nullptr){
            group->Pages=gcnew List<int>();
            for each(TabPage^ page in strip->TabPages)group->Pages->Add(order_->IndexOf(page));
            group->Selected=order_->IndexOf(strip->SelectedTab);
        }else{
            auto split=safe_cast<OdysseySplitContainer^>(control);
            group->Stacked=split->Orientation==Orientation::Horizontal;
            group->Ratio=(double)split->SplitterDistance/Math::Max(1,(group->Stacked?split->Height:split->Width)-split->SplitterWidth);
            group->First=CaptureGroup(split->Panel1->Controls[0]);
            group->Second=CaptureGroup(split->Panel2->Controls[0]);
        }
        return group;
    }
    bool ValidGroup(EditorGroup^ group,HashSet<int>^ used,int depth){
        if(group==nullptr||depth>order_->Count)return false;
        if(group->Pages==nullptr)return group->Ratio>0&&group->Ratio<1&&
            ValidGroup(group->First,used,depth+1)&&ValidGroup(group->Second,used,depth+1);
        for each(int index in group->Pages)if(index<0||index>=order_->Count||!used->Add(index))return false;
        return (!depth&&group->Pages->Count==0)||group->Pages->Contains(group->Selected);
    }
    void RestoreGroup(EditorGroup^ saved,OdysseyTabControl^ target){
        if(saved->Pages!=nullptr){
            for each(int index in saved->Pages)target->TabPages->Add(order_[index]);
            if(saved->Pages->Count)target->SelectedTab=order_[saved->Selected];
            return;
        }
        auto second=Split(target,saved->Stacked?EditorDrop::Bottom:EditorDrop::Right);
        auto split=safe_cast<OdysseySplitContainer^>(second->Parent->Parent);
        int extent=(saved->Stacked?split->Height:split->Width)-split->SplitterWidth;
        split->SplitterDistance=Math::Max(split->Panel1MinSize,Math::Min(extent-split->Panel2MinSize,(int)Math::Round(extent*saved->Ratio)));
        RestoreGroup(saved->First,target);RestoreGroup(saved->Second,second);
    }
    void ClearLayout(){
        CancelDrag();
        for each(Form^ form in OwnedForms){
            auto window=dynamic_cast<DockingEditorWindow^>(form);
            if(window!=nullptr){window->tabs_->TabPages->Clear();delete window;}
        }
        for each(auto strip in groups_)strip->TabPages->Clear();
        auto old=DockRoot();
        active_=tabs_;groups_->Clear();groups_->Add(tabs_);
        if(old!=tabs_){stage_->Controls->Add(tabs_);delete old;}
    }
    Control^ DockRoot(){
        Control^ control=tabs_;
        while(control->Parent!=stage_)control=control->Parent;
        return control;
    }
    void RestoreWorkspace(){
        if(loaded_||parentEditor_!=nullptr)return;
        loaded_=true;
        if(String::IsNullOrEmpty(layoutPath_)||!IO::File::Exists(layoutPath_))return;
        try{
            auto serializer=gcnew System::Web::Script::Serialization::JavaScriptSerializer();
            auto saved=serializer->Deserialize<EditorWorkspace^>(IO::File::ReadAllText(layoutPath_));
            auto used=gcnew HashSet<int>();
            if(saved==nullptr||saved->Version!=1||saved->Window==nullptr||saved->Floating==nullptr||!ValidGroup(saved->Root,used,0))return;
            for each(auto f in saved->Floating)if(f==nullptr||f->Index<0||f->Index>=order_->Count||!used->Add(f->Index))return;
            if(used->Count!=order_->Count)return;
            restoring_=true;
            ClearLayout();
            PlaceWindow(this,saved->Window);PerformLayout();stage_->PerformLayout();
            RestoreGroup(saved->Root,tabs_);
            for each(auto f in saved->Floating){
                auto page=order_[f->Index];tabs_->TabPages->Add(page);
                FloatPage(page,Point(f->X,f->Y));PlaceWindow(page->FindForm(),f);
            }
            int index=saved->Window->Index;
            if(index>=0&&index<order_->Count){
                auto strip=safe_cast<OdysseyTabControl^>(order_[index]->Parent);
                if(groups_->Contains(strip))active_=strip;
            }
        }catch(Exception^ error){
            Diagnostics::Debug::WriteLine(error->Message);
            if(restoring_)ResetWorkspace();
        }finally{restoring_=false;PositionButton();NotifyActive(active_);}
    }
    void ResetClick(Object^,EventArgs^){Root()->ResetWorkspace();}
    void NotifyActive(OdysseyTabControl^ strip){
        auto root=Root();
        if(root->restoring_||root->IsDisposed||strip==nullptr||strip->SelectedTab==nullptr)return;
        int index=root->order_->IndexOf(strip->SelectedTab);
        if(index<0)return;
        root->currentIndex_=index;
        root->EditorTabChanged(root,EventArgs::Empty);
    }
    void SelectionChanged(Object^ sender,EventArgs^){
        auto group=safe_cast<OdysseyTabControl^>(sender);
        if(group==active_)NotifyActive(group);
        PositionButton();
    }
internal:
    void ConfigureLayout(String^ path){layoutPath_=path;}
    void SaveWorkspace(){
        if(!loaded_||restoring_||String::IsNullOrEmpty(layoutPath_)||parentEditor_!=nullptr)return;
        try{
            auto saved=gcnew EditorWorkspace();saved->Version=1;
            saved->Root=CaptureGroup(DockRoot());
            saved->Window=Placement(this,currentIndex_);
            saved->Floating=gcnew List<EditorPlacement^>();
            for each(Form^ form in OwnedForms){
                auto window=dynamic_cast<DockingEditorWindow^>(form);
                if(window!=nullptr&&window->tabs_->TabCount)
                    saved->Floating->Add(Placement(window,order_->IndexOf(window->tabs_->SelectedTab)));
            }
            IO::Directory::CreateDirectory(IO::Path::GetDirectoryName(layoutPath_));
            auto serializer=gcnew System::Web::Script::Serialization::JavaScriptSerializer();
            Odyssey::Classes::Systems::Dialogue::Serialization::DialogueProjectSerializer::WriteAtomic(layoutPath_,serializer->Serialize(saved));
        }catch(Exception^ error){Diagnostics::Debug::WriteLine(error->Message);}
    }
    void ResetWorkspace(){
        restoring_=true;
        try{
            ClearLayout();WindowState=FormWindowState::Normal;ClientSize=defaultClient_;
            auto area=Screen::FromControl(Owner==nullptr?this:Owner)->WorkingArea;
            Location=Point(area.X+Math::Max(0,(area.Width-Width)/2),area.Y+Math::Max(0,(area.Height-Height)/2));
            if(Owner!=nullptr&&Owner->Left < -10000)Location=Owner->Location;
            tabs_->TabPages->AddRange(order_->ToArray());tabs_->SelectedIndex=defaultIndex_;
        }finally{restoring_=false;}
        PositionButton();NotifyActive(tabs_);SaveWorkspace();
    }
protected:
    event EventHandler^ EditorTabChanged;
    property int CurrentEditorTab {int get(){return currentIndex_;}}
    DockingEditorWindow(){}
    void SetupDocking(OdysseyTabControl^ tabs,bool speech){
        speech_=speech;stage_=tabs->Parent;defaultClient_=ClientSize;
        active_=tabs_=tabs;order_=gcnew List<TabPage^>();
        groups_=gcnew List<OdysseyTabControl^>();tips_=gcnew OdysseyToolTip();
        for each(TabPage^ page in tabs_->TabPages)order_->Add(page);
        currentIndex_=defaultIndex_=Math::Max(0,tabs_->SelectedIndex);
        menu_=gcnew OdysseyContextMenu();
        menu_->Items->Add("Reset layout",nullptr,gcnew EventHandler(this,&DockingEditorWindow::ResetClick));
        Bind(tabs_);
        tabs_->EnabledChanged+=gcnew EventHandler(this,&DockingEditorWindow::EnabledChangedInEditor);
        if(parentEditor_==nullptr){
            reset_=gcnew OdysseyButton();reset_->CompactSquare=true;reset_->AccessibleName="Reset layout";
            reset_->Image=OdysseyIconRegistry::Get("reset",16);tips_->SetToolTip(reset_,"Reset layout");
            reset_->Click+=gcnew EventHandler(this,&DockingEditorWindow::ResetClick);Controls->Add(reset_);reset_->BringToFront();
        }
        dockButton_=gcnew OdysseyButton();dockButton_->CompactSquare=true;
        dockButton_->SetBounds(ClientSize.Width-38,12,24,24);
        dockButton_->Image=OdysseyIconRegistry::Get(parentEditor_==nullptr?"restore":"maximize",16);
        dockButton_->AccessibleName=parentEditor_==nullptr?"Undock this tab":speech_?"Dock in Speech Editor":"Dock in Animation Editor";
        tips_->SetToolTip(dockButton_,dockButton_->AccessibleName);
        dockButton_->Click+=gcnew EventHandler(this,&DockingEditorWindow::ToggleDock);
        Controls->Add(dockButton_);dockButton_->BringToFront();if(reset_!=nullptr)reset_->BringToFront();
    }
public:
    DockingEditorWindow(OdysseyTabControl^ tabs,DockingEditorWindow^ parentEditor){
        parentEditor_=parentEditor;
        Text="Animation Editor \u2014 OdysseyLipSync";KeyPreview=true;ShowInTaskbar=parentEditor==nullptr;
        AutoScaleMode=System::Windows::Forms::AutoScaleMode::Dpi;AutoScaleDimensions=SizeF(96,96);
        ClientSize=Drawing::Size(1000,616);MinimumSize=SizeFromClientSize(Drawing::Size(870,520));
        Font=OdysseyThemeManager::Font;Padding=System::Windows::Forms::Padding(10,10,10,6);
        StartPosition=FormStartPosition::CenterParent;Controls->Add(tabs);
        SetupDocking(tabs,parentEditor!=nullptr&&parentEditor->speech_);
    }
    ~DockingEditorWindow(){CancelDrag();delete tips_;delete menu_;}
protected:
    virtual void OnShown(EventArgs^ e) override{Form::OnShown(e);RestoreWorkspace();PositionButton();}
    virtual void OnActivated(EventArgs^ e) override{Form::OnActivated(e);if(parentEditor_!=nullptr&&active_!=nullptr)NotifyActive(active_);}
    virtual void OnVisibleChanged(EventArgs^ e) override{
        Form::OnVisibleChanged(e);
        if(parentEditor_==nullptr&&loaded_&&!IsDisposed&&!Disposing)
            for each(Form^ form in OwnedForms)if(dynamic_cast<DockingEditorWindow^>(form)!=nullptr)form->Visible=Visible;
    }
    virtual bool ProcessCmdKey(Message% msg,Keys keys) override{
        if(keys==Keys::Escape&&dragPage_!=nullptr&&!moving_){CancelDrag();return true;}
        return Form::ProcessCmdKey(msg,keys);
    }
    void MoveCaption(Point point){
        moving_=true;source_=tabs_;dragPage_=tabs_->SelectedTab;Preview(point);
    }
    virtual void WndProc(Message% message) override{
        // Only native caption moves of floating panes enter docking mode.
        if(message.Msg==0x216&&parentEditor_!=nullptr&&tabs_->SelectedTab!=nullptr){
            MoveCaption(System::Windows::Forms::Cursor::Position);
        }
        if(message.Msg==0x1F&&moving_)CancelDrag();
        OdysseyEditorWindow::WndProc(message);
    }
    virtual void OnResizeEnd(EventArgs^ e) override{
        OdysseyEditorWindow::OnResizeEnd(e);
        if(moving_){
            if((Control::MouseButtons&System::Windows::Forms::MouseButtons::Left)!=System::Windows::Forms::MouseButtons::None)CancelDrag();
            else BeginInvoke(gcnew MethodInvoker(this,&DockingEditorWindow::EndCaptionDrag));
        }
        PositionButton();
    }
    void EndCaptionDrag(){if(moving_)CompleteDrop();}
    virtual void OnFormClosing(FormClosingEventArgs^ e) override{
        CancelDrag();
        if(e->CloseReason==CloseReason::UserClosing){
            if(parentEditor_==nullptr){
                e->Cancel=true;
                SaveWorkspace();Hide();
            }else if(!parentEditor_->IsDisposed&&tabs_->TabCount){
                auto page=tabs_->TabPages[0];tabs_->TabPages->Remove(page);
                parentEditor_->Insert(parentEditor_->tabs_,page);parentEditor_->PositionButton();
            }
        }
        Form::OnFormClosing(e);
    }
    virtual void OnKeyDown(KeyEventArgs^ e) override
    {auto host=PlaybackHost();if(host==nullptr||!host->HandlePlaybackKey(this,e,false))Form::OnKeyDown(e);}
    virtual void OnKeyUp(KeyEventArgs^ e) override
    {auto host=PlaybackHost();if(host==nullptr||!host->HandlePlaybackKey(this,e,true))Form::OnKeyUp(e);}
    virtual void OnDeactivate(EventArgs^ e) override
    {auto host=PlaybackHost();if(host!=nullptr)host->ResetPlaybackKey();Form::OnDeactivate(e);}
};
}}
