#include "../UI/OdysseyUI.h"
#include "AnimationGraphControl.h"
#include "../UI/OdysseyWindow.h"
#include "AnimationPlotColors.h"
#include "../UI/OdysseyStandard.h"
using namespace System::ComponentModel;
namespace OdysseyLipSync { namespace Controls {
    static ToolStripButton^ Tool(ToolStrip^ bar,String^ text,String^ hint,EventHandler^ action,bool toggle){
        auto item=gcnew UI::OdysseyToolbarButton(text);
        item->DisplayStyle=ToolStripItemDisplayStyle::Text;item->CheckOnClick=toggle;item->ToolTipText=hint;
        if(action!=nullptr){
            if(toggle)item->CheckedChanged+=action;
            else item->Click+=action;
        }
        bar->Items->Add(item);return item;
    }
    static void Highlight(UI::OdysseyButton^ button,bool active){
        if(button->Primary!=active){button->Primary=active;button->Invalidate();}
    }
    void AnimationGraphControl::Transport(Object^ sender,EventArgs^){
        Commit();
        auto button=safe_cast<UI::OdysseyButton^>(sender);
        String^ id=safe_cast<String^>(button->Tag);
        if(id=="play")session_->Play();
        else if(id=="pause")session_->Pause();
        else if(id=="start")session_->Seek(0);
        else if(id=="stop")session_->Stop();
        else if(id=="loop")session_->LoopPlayback=!session_->LoopPlayback;
        else if(id=="previousKey"||id=="nextKey")session_->StepKey(id=="nextKey");
        else if(button==follow_){time_->ToggleFollow();if(time_->Follow)FollowPosition();}
        else if(button==boxTool_)Highlight(button,!button->Primary);
        UpdateTransport();Focus();
    }
    void AnimationGraphControl::UpdateTransport(){
        Highlight(play_,session_->IsPlaying);Highlight(loop_,session_->LoopPlayback);
    }
    AnimationGraphControl::AnimationGraphControl(Application::DocumentSession^ session)
    {
        trackWidth_=desiredWidth_=190;session_=session;key_=-1;group_=gcnew Dictionary<int,HashSet<int>^>();groupOrigins_=gcnew Dictionary<int,Dictionary<int,Tuple<double,double>^>^>();channelIds_=gcnew List<int>();time_=gcnew GraphTimeView();vertical_=1;selected_=gcnew HashSet<int>();origins_=gcnew Dictionary<int,Tuple<double,double>^>();dirtyPlot_=true;
        Dock=DockStyle::Fill;TabStop=true;BackColor=AnimationPlotColors::Background;Padding=System::Windows::Forms::Padding(0,6,0,0);
        SetStyle(ControlStyles::AllPaintingInWmPaint|ControlStyles::UserPaint|ControlStyles::OptimizedDoubleBuffer|ControlStyles::ResizeRedraw|ControlStyles::Selectable,true);
        auto trackPanel=gcnew OdysseyLipSync::UI::OdysseyPanel();trackPanel->Dock=DockStyle::None;trackPanel->Width=190;Controls->Add(trackPanel);
        channels_=gcnew OdysseyLipSync::UI::OdysseyListBox();channels_->Dock=DockStyle::Fill;channels_->DrawMode=DrawMode::OwnerDrawFixed;channels_->ItemHeight=24;channels_->DrawItem+=gcnew DrawItemEventHandler(this,&AnimationGraphControl::DrawTrack);channels_->Width=190;channels_->BackColor=BackColor;channels_->ForeColor=UI::OdysseyThemeManager::Palette->Text;channels_->HorizontalScrollbar=true;channels_->IntegralHeight=false;
        channels_->SelectedIndexChanged+=gcnew EventHandler(this,&AnimationGraphControl::SelectChannel);channelHost_=UI::OdysseyScrollHost::Wrap(channels_);trackPanel->Controls->Add(channelHost_);UI::OdysseyScrollHost::Find(channels_)->ViewportChanged+=gcnew EventHandler(this,&AnimationGraphControl::TracksScrolled);
        trackTree_=gcnew UI::OdysseyTreeView();trackTree_->CheckBoxes=true;trackTree_->ShowNodeToolTips=true;trackTree_->Indent=UI::OdysseyThemeManager::Scale(this,13);trackTree_->AfterSelect+=gcnew TreeViewEventHandler(this,&AnimationGraphControl::TrackSelected);trackTree_->AfterCheck+=gcnew TreeViewEventHandler(this,&AnimationGraphControl::TrackChecked);trackTreeHost_=UI::OdysseyScrollHost::Wrap(trackTree_);trackPanel->Controls->Add(trackTreeHost_);trackTreeHost_->BringToFront();channelHost_->Visible=false;auto trackMenu=gcnew OdysseyLipSync::UI::OdysseyContextMenu();trackMenu->Renderer=gcnew UI::OdysseyFlatRenderer();for each(String^ command in gcnew array<String^>{"Toggle lock","Isolate channel","Show all channels"}){auto item=gcnew OdysseyLipSync::UI::OdysseyMenuItem(command);item->Click+=gcnew EventHandler(this,&AnimationGraphControl::TrackAction);trackMenu->Items->Add(item);}trackTree_->ContextMenuStrip=trackMenu;
        channelHost_->Layout+=gcnew LayoutEventHandler(this,&AnimationGraphControl::TrackLayout);
        tips_=gcnew UI::OdysseyToolTip();
        findLabel_=gcnew Label();findLabel_->Text="Find";findLabel_->TextAlign=ContentAlignment::MiddleLeft;
        Controls->Add(findLabel_);
        search_=gcnew UI::OdysseyTextBox();search_->AccessibleName="Search animation tracks";
        search_->TextChanged+=gcnew EventHandler(this,&AnimationGraphControl::FilterTracks);Controls->Add(search_);
        tips_->SetToolTip(search_,"Type part of a track name.");
        tips_->SetToolTip(trackTree_,"Select a track to edit it. Tick to show it.");
        tips_->SetToolTip(channels_,"Select a row to edit its keys.");
        trackHeading_=gcnew UI::OdysseyPanelTitle("Tracks");trackHeading_->Dock=DockStyle::None;Controls->Add(trackHeading_);
        curveHeading_=gcnew UI::OdysseyPanelTitle("Animation");curveHeading_->Dock=DockStyle::None;Controls->Add(curveHeading_);

        tips_->SetToolTip(curveHeading_,"Ctrl + wheel to zoom. Middle-drag to pan.");
        tips_->SetToolTip(trackHeading_,"Right-click a track to lock or isolate it.");
        auto bar=gcnew UI::OdysseyToolBar();mainBar_=bar;bar->Tag="animation-tools";bar->Dock=DockStyle::None;bar->AutoSize=false;
        dope_=Tool(bar,"Dope sheet","Show key timing by track.",gcnew EventHandler(this,&AnimationGraphControl::ViewChanged),true);
        overlay_=Tool(bar,"Overlay","Show matching curves together.",gcnew EventHandler(this,&AnimationGraphControl::ViewChanged),true);
        auto transport=gcnew EventHandler(this,&AnimationGraphControl::Transport);
        UI::OdysseyButton::AddMediaTool(bar,tips_,"start","Go to the start",transport);
        play_=UI::OdysseyButton::AddMediaTool(bar,tips_,"play","Play",transport);
        UI::OdysseyButton::AddMediaTool(bar,tips_,"pause","Pause",transport);
        UI::OdysseyButton::AddMediaTool(bar,tips_,"stop","Stop",transport);
        loop_=UI::OdysseyButton::AddMediaTool(bar,tips_,"loop","Loop playback",transport);
        UI::OdysseyButton::AddMediaTool(bar,tips_,"previousKey","Previous key",transport);
        UI::OdysseyButton::AddMediaTool(bar,tips_,"nextKey","Next key",transport);
        bar->Items->Add(gcnew ToolStripSeparator());
        auto fit=gcnew EventHandler(this,&AnimationGraphControl::FitTimeline);
        UI::OdysseyButton::AddMediaTool(bar,tips_,"fit","Fit all",fit);
        UI::OdysseyButton::AddMediaTool(bar,tips_,"editor-selection","Fit selected keys or track",gcnew EventHandler(this,&AnimationGraphControl::FitSelected));
        UI::OdysseyButton::AddMediaTool(bar,tips_,"editor-clock","Show eight seconds",fit);
        UI::OdysseyButton::AddMediaTool(bar,tips_,"editor-range","Fit the active range",gcnew EventHandler(this,&AnimationGraphControl::FitActiveRange));
        follow_=UI::OdysseyButton::AddMediaTool(bar,tips_,"follow","Follow the playhead",transport);follow_->Primary=true;
        boxTool_=UI::OdysseyButton::AddMediaTool(bar,tips_,"editor-box","Box select",transport);
        bar->Items->Add(gcnew ToolStripSeparator());
        bar->Items->Add(gcnew ToolStripLabel("Snap"));
        snap_=gcnew UI::OdysseyToolbarComboBox();snap_->DropDownStyle=ComboBoxStyle::DropDownList;
        snap_->AutoSize=false;snap_->Width=82;snap_->ComboBox->AccessibleName="Time snapping";
        for each(String^ name in gcnew array<String^>{"Off","Frame","0.1 s"})snap_->Items->Add(name);
        snap_->SelectedIndex=1;bar->Items->Add(snap_);
        tips_->SetToolTip(snap_->ComboBox,"Align keys to frames or tenths of a second.");
        bar->Items->Add(gcnew ToolStripSeparator());
        category_=gcnew UI::OdysseyToolbarComboBox();category_->AutoSize=false;category_->Width=155;
        category_->DropDownStyle=ComboBoxStyle::DropDownList;category_->ComboBox->AccessibleName="Track group";
        tips_->SetToolTip(category_->ComboBox,"Show a group of related tracks.");
        category_->SelectedIndexChanged+=gcnew EventHandler(this,&AnimationGraphControl::FilterTracks);
        bar->Items->Add(category_);Controls->Add(bar);

        auto values=gcnew UI::OdysseyToolBar();valuesBar_=values;values->Tag="animation-tools";values->AutoSize=false;values->Dock=DockStyle::None;
        values->Items->Add(gcnew ToolStripLabel("Time (s)"));
        timeBox_=gcnew UI::OdysseyToolbarTextBox();timeBox_->AutoSize=false;timeBox_->Width=74;
        timeBox_->TextBox->AccessibleName="Keyframe time in seconds";
        timeBox_->KeyDown+=gcnew KeyEventHandler(this,&AnimationGraphControl::NumericKey);values->Items->Add(timeBox_);
        tips_->SetToolTip(timeBox_->TextBox,"Enter a time in seconds and press Enter.");
        values->Items->Add(gcnew ToolStripLabel("Value"));
        valueBox_=gcnew UI::OdysseyToolbarTextBox();valueBox_->AutoSize=false;valueBox_->Width=62;
        valueBox_->TextBox->AccessibleName="Keyframe value";
        valueBox_->KeyDown+=gcnew KeyEventHandler(this,&AnimationGraphControl::NumericKey);values->Items->Add(valueBox_);
        tips_->SetToolTip(valueBox_->TextBox,"Enter a value from 0 to 1 and press Enter.");
        values->Items->Add(gcnew ToolStripLabel("Mode"));
        mode_=gcnew UI::OdysseyToolbarComboBox();mode_->DropDownStyle=ComboBoxStyle::DropDownList;
        mode_->AutoSize=false;mode_->Width=120;mode_->ComboBox->AccessibleName="Keyframe interpolation";
        for each(String^ name in Enum::GetNames(FacialInterpolation::typeid))mode_->Items->Add(name);
        mode_->SelectedIndexChanged+=gcnew EventHandler(this,&AnimationGraphControl::ChangeMode);values->Items->Add(mode_);
        tips_->SetToolTip(mode_->ComboBox,"Choose how the curve leaves a key.");
        values->Items->Add(gcnew ToolStripSeparator());
        auto tangent=gcnew EventHandler(this,&AnimationGraphControl::Tangent);
        Tool(values,"Auto","Smooth the selected keys.",tangent,false);
        Tool(values,"Flat","Level the handles at each selected key.",tangent,false);
        Tool(values,"Linear","Connect keys with straight lines.",tangent,false);
        properties_=Tool(values,"Handles...","Edit the key and its Bezier handles.",gcnew EventHandler(this,&AnimationGraphControl::EditKey),false);
        for each(ToolStripItem^ item in values->Items)if(dynamic_cast<ToolStripButton^>(item)!=nullptr){
            item->AccessibleName=item->Text;
            item->Tag="editor-"+(item==properties_?"handles":item->Text->ToLowerInvariant());
            item->Image=UI::OdysseyIconRegistry::Get(safe_cast<String^>(item->Tag),20);
            item->DisplayStyle=ToolStripItemDisplayStyle::Image;
        }
        Controls->Add(values);
        sampler_=gcnew BackgroundWorker();sampler_->DoWork+=gcnew DoWorkEventHandler(this,&AnimationGraphControl::Sample);sampler_->RunWorkerCompleted+=gcnew RunWorkerCompletedEventHandler(this,&AnimationGraphControl::Sampled);sampleTimer_=gcnew System::Windows::Forms::Timer();sampleTimer_->Interval=16;sampleTimer_->Tick+=gcnew EventHandler(this,&AnimationGraphControl::StartSampling);

        menu_=gcnew OdysseyLipSync::UI::OdysseyContextMenu();auto interpolation=gcnew OdysseyLipSync::UI::OdysseyMenuItem("Interpolation");
        for each(String^ name in Enum::GetNames(FacialInterpolation::typeid)){auto item=gcnew OdysseyLipSync::UI::OdysseyMenuItem(name);item->Tag=Enum::Parse(FacialInterpolation::typeid,name);item->Click+=gcnew EventHandler(this,&AnimationGraphControl::ChangeMode);interpolation->DropDownItems->Add(item);}menu_->Items->Add(interpolation);
        menu_->Items->Add("Key values / Bezier handles...",nullptr,gcnew EventHandler(this,&AnimationGraphControl::EditKey));
        menu_->Items->Add("Select all keys",nullptr,gcnew EventHandler(this,&AnimationGraphControl::SelectAll));menu_->Items->Add("Delete selected keys",nullptr,gcnew EventHandler(this,&AnimationGraphControl::DeleteSelection));
        viewDuration_=session_->Duration;
        session_->PreviewChanged+=gcnew EventHandler(this,&AnimationGraphControl::PreviewDurationChanged);
        time_->Changed+=gcnew Action<double>(this,&AnimationGraphControl::TimeChanged);
        UI::OdysseyControlSettings::Changed+=gcnew EventHandler(this,&AnimationGraphControl::ControlMetricsChanged);session_->TimelineSettingsChanged+=gcnew EventHandler(this,&AnimationGraphControl::FitActiveRange);session_->CurvesChanged+=gcnew EventHandler(this,&AnimationGraphControl::CurvesEdited);session_->Changed+=gcnew EventHandler(this,&AnimationGraphControl::RefreshData);session_->PlayheadChanged+=gcnew EventHandler(this,&AnimationGraphControl::RefreshPosition);RefreshData(this,EventArgs::Empty);
    }
    void AnimationGraphControl::UseWorkspaceTabs(){if(compact_)return;compact_=true;dope_->Visible=false;overlay_->Visible=false;valuesBar_->Visible=true;trackHeading_->Visible=true;Redraw();}
    void AnimationGraphControl::AlignTracks(){
        if(peer_==nullptr||closing_||peer_->closing_)return;
        PerformLayout();peer_->PerformLayout();
    }
    void AnimationGraphControl::OnSizeChanged(EventArgs^ e){
        Control::OnSizeChanged(e);
        if(sampleTimer_!=nullptr&&!closing_)Redraw();
    }
    void AnimationGraphControl::OnVisibleChanged(EventArgs^ e){
        Control::OnVisibleChanged(e);AlignTracks();
        if(Visible&&!closing_&&sampleTimer_!=nullptr){UpdateTransport();if(session_->IsPlaying)FollowPosition();if(sampleVersion_!=displayVersion_)sampleTimer_->Start();}
    }
    void AnimationGraphControl::OnDpiChangedAfterParent(EventArgs^ e){Control::OnDpiChangedAfterParent(e);channels_->ItemHeight=UI::OdysseyThemeManager::Scale(this,TrackHeight());MeasureTracks();PerformLayout();Redraw();}
    // Narrow, tall panes have room for two complete rows of tools.
    static void WrapTools(ToolStrip^ bar,bool wrap,ToolStripItem^ last){
        auto style=wrap?ToolStripLayoutStyle::Flow:ToolStripLayoutStyle::HorizontalStackWithOverflow;
        if(bar->LayoutStyle==style)return;
        bar->LayoutStyle=style;
        if(wrap)safe_cast<FlowLayoutSettings^>(bar->LayoutSettings)->SetFlowBreak(last,true);
    }
    void AnimationGraphControl::OnLayout(LayoutEventArgs^ e)
    {
        Control::OnLayout(e);
        if(arrangingChrome_||mainBar_==nullptr||valuesBar_==nullptr)return;
        arrangingChrome_=true;
        try
        {
            auto preferences=UI::OdysseyControlSettings::Current;int inset=UI::OdysseyThemeManager::Scale(this,preferences->CommandPadding),gap=UI::OdysseyThemeManager::Scale(this,preferences->ContentInset);
            bool small=CanvasHeight()<400||CanvasWidth()<820;
            if(small){inset=UI::OdysseyThemeManager::Scale(this,2);gap=inset;}
            auto padding=System::Windows::Forms::Padding(inset);
            if(mainBar_->Padding!=padding)mainBar_->Padding=padding;
            if(valuesBar_->Padding!=padding)valuesBar_->Padding=padding;
            auto minimum=Drawing::Size(0,UI::OdysseyThemeManager::Scale(this,small?31:preferences->CommandRowHeight));
            if(mainBar_->MinimumSize!=minimum)mainBar_->MinimumSize=minimum;
            if(valuesBar_->MinimumSize!=minimum)valuesBar_->MinimumSize=minimum;
            auto contentPadding=System::Windows::Forms::Padding(0,inset,0,0);
            if(Padding!=contentPadding)Padding=contentPadding;
            bool wrap=compact_&&CanvasHeight()>=400&&CanvasWidth()>=395;
            WrapTools(mainBar_,wrap&&CanvasWidth()<690,mainBar_->Items[mainBar_->Items->IndexOf(snap_)-2]);
            int mainHeight=Math::Max(minimum.Height,mainBar_->GetPreferredSize(Drawing::Size(ClientSize.Width,0)).Height);
            auto mainBounds=Rectangle(0,inset,ClientSize.Width,mainHeight);if(mainBar_->Bounds!=mainBounds)mainBar_->Bounds=mainBounds;
            int desired=desiredWidth_;
            if(peer_!=nullptr&&Visible&&peer_->Visible&&FindForm()==peer_->FindForm())
                desired=Math::Max(desired,peer_->desiredWidth_);
            trackWidth_=Math::Max(155,Math::Min(desired,Math::Min(CanvasWidth()*42/100,CanvasWidth()-555)));
            int left=Math::Min(ClientSize.Width,UI::OdysseyThemeManager::Scale(this,trackWidth_+5));
            int width=Math::Max(0,ClientSize.Width-left);
            WrapTools(valuesBar_,wrap&&CanvasWidth()-trackWidth_<555,valueBox_);
            int height=Math::Max(minimum.Height,valuesBar_->GetPreferredSize(Drawing::Size(width,0)).Height);
            auto bounds=Rectangle(left,mainBar_->Bottom+gap,width,height);
            if(valuesBar_->Bounds!=bounds){valuesBar_->Bounds=bounds;Redraw();}
            int side=Math::Min(left,UI::OdysseyThemeManager::Scale(this,trackWidth_));
            int labelWidth=UI::OdysseyThemeManager::Scale(this,38);
            findLabel_->Bounds=Rectangle(0,bounds.Top,labelWidth,height);
            search_->Bounds=Rectangle(labelWidth,bounds.Top+(height-search_->Height)/2,Math::Max(0,side-labelWidth),search_->Height);
            int titleHeight=UI::OdysseyThemeManager::Scale(this,26);
            int top=UI::OdysseyThemeManager::Scale(this,PlotTop());
            int titleTop=UI::OdysseyThemeManager::Scale(this,RulerTop())-titleHeight-UI::OdysseyThemeManager::Scale(this,3);
            trackHeading_->Bounds=Rectangle(0,titleTop,side,titleHeight);
            curveHeading_->Bounds=Rectangle(left,titleTop,width,titleHeight);
            auto host=UI::OdysseyScrollHost::Find(channels_);
            int border=host==nullptr?0:host->ViewportBounds.Top;
            auto trackBounds=Rectangle(0,top-border,side,Math::Max(0,ClientSize.Height-top+border));
            if(channelHost_->Parent!=nullptr&&channelHost_->Parent->Bounds!=trackBounds)channelHost_->Parent->Bounds=trackBounds;
        }
        finally{arrangingChrome_=false;}
    }
    int AnimationGraphControl::TrackHeight(){return UI::OdysseyControlSettings::Current->RowHeight;}
    void AnimationGraphControl::ControlMetricsChanged(Object^,EventArgs^){if(closing_)return;UI::OdysseyControlSettings::ApplyMetrics(this);PerformLayout();Redraw();}
    void AnimationGraphControl::TrackLayout(Object^,LayoutEventArgs^){if(!arrangingChrome_&&IsHandleCreated)PerformLayout();}
    void AnimationGraphControl::SetView(bool dope,bool overlay,String^ filter){
        master_=false;dope_->Checked=dope;overlay_->Checked=overlay;
        fds_=filter=="CTRL_expressions_";
        String^ query=fds_?"":filter;
        if(search_->Text==query)FilterTracks(nullptr,EventArgs::Empty);else search_->Text=query;
    }
    AnimationGraphControl::~AnimationGraphControl(){if(peer_!=nullptr)peer_->peer_=nullptr;peer_=nullptr;time_->Changed-=gcnew Action<double>(this,&AnimationGraphControl::TimeChanged);session_->PreviewChanged-=gcnew EventHandler(this,&AnimationGraphControl::PreviewDurationChanged);UI::OdysseyControlSettings::Changed-=gcnew EventHandler(this,&AnimationGraphControl::ControlMetricsChanged);session_->TimelineSettingsChanged-=gcnew EventHandler(this,&AnimationGraphControl::FitActiveRange);closing_=true;samples_=nullptr;before_=nullptr;if(!sampler_->IsBusy)delete sampler_;sampleTimer_->Stop();delete sampleTimer_;session_->CurvesChanged-=gcnew EventHandler(this,&AnimationGraphControl::CurvesEdited);session_->Changed-=gcnew EventHandler(this,&AnimationGraphControl::RefreshData);session_->PlayheadChanged-=gcnew EventHandler(this,&AnimationGraphControl::RefreshPosition);delete plot_;delete menu_;delete tips_;}
    int AnimationGraphControl::PlotWidth(){return Math::Max(1,CanvasWidth()-PlotLeft()-8);}
    void AnimationGraphControl::UpdateHeadings(){
        if(curveHeading_==nullptr||listing_)return;
        auto curve=CurrentCurve();
        String^ count=channelIds_->Count.ToString();
        if(trackHeading_->Detail!=count)trackHeading_->Detail=count;
        String^ title="Animation";String^ detail="";
        if(master_)title="All curves";
        else if(curve!=nullptr){
            title=dope_->Checked?"Dope sheet":overlay_->Checked?"Overlay":curve->Channel->Replace("CTRL_expressions_","FDS: ");
            if(curve->Locked)title+="  (locked)";else if(curve->Manual&&!dope_->Checked&&!overlay_->Checked)title+="  (edited)";
            int selected=0;
            for each(auto set in group_->Values)selected+=set->Count;
            detail=selected>0?selected.ToString()+" selected":dope_->Checked||overlay_->Checked?"":curve->Keys->Count.ToString("N0")+" keys";
        }
        if(channelIds_->Count==0&&!master_){title=session_->Animation==nullptr?"Animation":"No matching tracks";detail="";}
        if(curveHeading_->Text!=title){curveHeading_->Text=title;curveHeading_->Invalidate();}
        if(curveHeading_->Detail!=detail)curveHeading_->Detail=detail;
    }
    void AnimationGraphControl::Redraw(){UpdateHeadings();translatedSamples_=false;dirtyPlot_=true;++sampleVersion_;if(sampleTimer_!=nullptr&&!closing_&&Visible)sampleTimer_->Start();Invalidate();}
    void AnimationGraphControl::ClearSelection(){group_->Clear();selected_=gcnew HashSet<int>();key_=-1;}
    void AnimationGraphControl::ActivateTrack(int index){curve_=index;if(!group_->ContainsKey(index))group_->Add(index,gcnew HashSet<int>());selected_=group_[index];key_=-1;for each(int i in selected_){key_=i;break;}}
    void AnimationGraphControl::SelectChannel(Object^,EventArgs^){if(listing_||channels_->SelectedIndex<0)return;master_=false;Commit();ClearSelection();ActivateTrack(channelIds_[channels_->SelectedIndex]);UpdateMode();Redraw();}
    Color AnimationGraphControl::TrackColor(int index){return AnimationPlotColors::Track(index);}
    void AnimationGraphControl::DrawTrack(Object^,DrawItemEventArgs^ e)
    {
        if(e->Index<0||e->Index>=channelIds_->Count)return;
        int index=channelIds_[e->Index];auto c=session_->Animation->Curves[index];
        auto foreground=UI::OdysseyStandardArtwork::ListItem(channels_,e);
        int inset=UI::OdysseyThemeManager::Scale(this,6),markerHeight=UI::OdysseyThemeManager::Scale(this,12),textInset=UI::OdysseyThemeManager::Scale(this,14);
        auto brush=gcnew SolidBrush(TrackColor(index));e->Graphics->FillRectangle(brush,e->Bounds.X+inset,e->Bounds.Y+(e->Bounds.Height-markerHeight)/2,UI::OdysseyThemeManager::Scale(this,3),markerHeight);delete brush;
        bool selected=(e->State&DrawItemState::Selected)==DrawItemState::Selected;
        TextRenderer::DrawText(e->Graphics,safe_cast<String^>(channels_->Items[e->Index]),Font,Rectangle(e->Bounds.X+textInset,e->Bounds.Y,Math::Max(0,e->Bounds.Width-textInset),e->Bounds.Height),c->Visible||selected?foreground:UI::OdysseyThemeManager::Palette->DisabledText,TextFormatFlags::EndEllipsis|TextFormatFlags::NoPrefix|TextFormatFlags::VerticalCenter|TextFormatFlags::PreserveGraphicsClipping);
        TracksScrolled(nullptr,EventArgs::Empty);
    }
    void AnimationGraphControl::TracksScrolled(Object^,EventArgs^)
    {
        if(!closing_&&dope_!=nullptr&&dope_->Checked&&plottedTop_!=channels_->TopIndex)
        {
            plottedTop_=channels_->TopIndex;dirtyPlot_=true;
            int left=UI::OdysseyThemeManager::Scale(this,PlotLeft()),top=UI::OdysseyThemeManager::Scale(this,PlotTop());
            Invalidate(Rectangle(left,top,Math::Max(0,Width-left),Math::Max(0,Height-top)));
        }
    }
    static String^ TrackGroup(String^ name,bool fds){
        String^ lower=name->ToLowerInvariant();
        if(!fds&&lower->StartsWith("ctrl_"))return "FDS controls";
        if(lower->StartsWith("odyssey_direction"))return "Directions";
        if(lower->StartsWith("odyssey_layer_"))return "Expression layers";
        if(lower->Contains("jaw")||lower->Contains("teeth"))return "Jaw and teeth";
        if(lower->Contains("tongue"))return "Tongue";
        if(lower->Contains("corner"))return "Mouth corners";
        if(lower->Contains("lip")||lower->Contains("mouth"))return "Lips";
        if(lower->Contains("brow")||lower->Contains("forehead"))return "Brows";
        if(lower->Contains("eye")||lower->Contains("lid"))return "Eyes";
        if(lower->Contains("cheek")||lower->Contains("nose"))return "Cheeks and nose";
        if(lower->Contains("head")||lower->Contains("neck"))return "Head and neck";
        return "Facial expressions";
    }
    static String^ TrackCaption(String^ name){
        return name->Replace("CTRL_expressions_","")->Replace("ODYSSEY_directions_disabled","Directions disabled")
            ->Replace("ODYSSEY_axis_","Axis: ")->Replace("ODYSSEY_head_HeadDirection_","Head: ")
            ->Replace("ODYSSEY_layer_","Layer: ")->Replace("ODYSSEY_direction_","Direction: ")
            ->Replace("HeadDirection_","Head ")->Replace("Eyes_eye","Eye ")->Replace("_enabled"," (enabled)");
    }
    void AnimationGraphControl::MeasureTracks(){
        int pixels=0;
        for each(String^ name in channels_->Items)pixels=Math::Max(pixels,TextRenderer::MeasureText(name,channels_->Font).Width);
        int next=Math::Max(175,(int)Math::Ceiling(pixels*96./DeviceDpi)+(dope_->Checked?36:96));
        if(desiredWidth_!=next){desiredWidth_=next;PerformLayout();AlignTracks();}
    }
    void AnimationGraphControl::FilterTracks(Object^,EventArgs^){
        if(listing_)return;
        if(dragging_)Commit();
        auto animation=session_->Animation;
        auto signature=gcnew System::Text::StringBuilder(fds_?"fds:":"all:");
        signature->Append(category_->Text)->Append("|")->Append(search_->Text);
        if(animation!=nullptr)for each(auto c in animation->Curves)
            signature->Append(c->Channel)->Append(c->Visible)->Append(c->Locked)->Append(c->Manual);
        String^ key=signature->ToString();
        if(key==trackSignature_){UpdateMode();Redraw();return;}
        trackSignature_=key;listing_=true;channels_->BeginUpdate();trackTree_->BeginUpdate();
        try{
            auto expanded=gcnew HashSet<String^>();
            for each(TreeNode^ node in trackTree_->Nodes)if(node->IsExpanded)expanded->Add(node->Text);
            bool first=trackTree_->Nodes->Count==0;
            trackTree_->Nodes->Clear();channels_->Items->Clear();channelIds_->Clear();
            auto master=trackTree_->Nodes->Add("All curves");master->Tag=-1;master->Checked=true;
            master->ToolTipText="View all source and FDS curves together.";
            auto categories=gcnew Dictionary<String^,TreeNode^>();
            TreeNode^ active=nullptr;
            // Keep the authored index for edits while grouping adjacent rows independently of the file order.
            auto groups=gcnew Dictionary<String^,List<int>^>(StringComparer::OrdinalIgnoreCase);
            auto order=gcnew array<String^>{"Jaw and teeth","Lips","Mouth corners","Tongue","Brows","Eyes",
                "Cheeks and nose","Head and neck","Facial expressions","Expression layers","Directions","FDS controls"};
            if(animation!=nullptr)for(int i=0;i<animation->Curves->Count;++i){
                auto name=animation->Curves[i]->Channel;
                if(fds_&&!name->StartsWith("CTRL_expressions_",StringComparison::OrdinalIgnoreCase))continue;
                auto group=TrackGroup(name,fds_);
                if(!groups->ContainsKey(group))groups->Add(group,gcnew List<int>());
                groups[group]->Add(i);
            }
            String^ previous=category_->Text;
            category_->Items->Clear();category_->Items->Add("All tracks");
            for each(auto name in order)if(groups->ContainsKey(name))category_->Items->Add(name);
            category_->SelectedIndex=Math::Max(0,category_->Items->IndexOf(previous));
            for each(auto category in order)if(groups->ContainsKey(category))for each(int i in groups[category]){
                if(category_->SelectedIndex>0&&category!=category_->Text)continue;
                auto c=animation->Curves[i];
                auto caption=TrackCaption(c->Channel);
                if(c->Channel->IndexOf(search_->Text,StringComparison::OrdinalIgnoreCase)<0&&
                    caption->IndexOf(search_->Text,StringComparison::OrdinalIgnoreCase)<0)continue;
                String^ lower=c->Channel->ToLowerInvariant();
                if(!categories->ContainsKey(category))categories->Add(category,trackTree_->Nodes->Add(category));
                auto leaf=categories[category]->Nodes->Add(caption+(c->Locked?" [locked]":""));
                leaf->ToolTipText=c->Channel;leaf->Tag=i;leaf->Checked=c->Visible;leaf->ForeColor=TrackColor(i);
                if(active==nullptr||i==curve_)active=leaf;
                channelIds_->Add(i);
                channels_->Items->Add((lower->StartsWith("ctrl_")?"FDS: ":"")+caption+(c->Locked?" [L]":c->Manual?" *":""));
            }
            int found=channelIds_->IndexOf(curve_);
            if(found>=0)channels_->SelectedIndex=found;
            else{
                ClearSelection();
                if(active!=nullptr){channels_->SelectedIndex=0;ActivateTrack(channelIds_[0]);}
            }
            for each(TreeNode^ node in trackTree_->Nodes){
                bool all=true;for each(TreeNode^ child in node->Nodes)all=all&&child->Checked;
                node->Checked=all;
                if(first||expanded->Contains(node->Text)||search_->Text->Length>0||fds_)node->Expand();
            }
            trackTree_->SelectedNode=master_?master:active;
            if(active!=nullptr&&!master_)active->EnsureVisible();
        }finally{channels_->EndUpdate();trackTree_->EndUpdate();listing_=false;}
        MeasureTracks();UpdateMode();Redraw();
    }
    void AnimationGraphControl::ViewChanged(Object^,EventArgs^){Commit();channelHost_->Visible=dope_->Checked;trackTreeHost_->Visible=!dope_->Checked;if(dope_->Checked)channelHost_->BringToFront();else trackTreeHost_->BringToFront();MeasureTracks();Redraw();}
    int AnimationGraphControl::DopeTrackAt(int y){int row=channels_->TopIndex+(y-PlotTop())/TrackHeight();return row>=0&&row<channelIds_->Count?channelIds_[row]:-1;}
    PointF AnimationGraphControl::TrackKeyPoint(int track,FacialKey^ key){PointF p=KeyPoint(key);if(dope_->Checked)p.Y=static_cast<float>(PlotTop()+TrackHeight()/2.0+(channelIds_->IndexOf(track)-channels_->TopIndex)*TrackHeight());return p;}
    Application::CurveEditState^ AnimationGraphControl::BeginSelectionEdit(){auto indices=gcnew List<int>();for each(auto pair in group_)if(pair.Value->Count>0&&!session_->Animation->Curves[pair.Key]->Locked)indices->Add(pair.Key);return session_->BeginCurveEdit(indices->ToArray());}
    void AnimationGraphControl::CaptureOrigins(){groupOrigins_->Clear();for each(auto pair in group_)if(!session_->Animation->Curves[pair.Key]->Locked){auto times=gcnew Dictionary<int,Tuple<double,double>^>();for each(int i in pair.Value){auto k=session_->Animation->Curves[pair.Key]->Keys[i];times->Add(i,gcnew Tuple<double,double>(k->Time,k->Value));}groupOrigins_->Add(pair.Key,times);}}
    void AnimationGraphControl::FitActiveRange(Object^,EventArgs^){time_->Set(session_->RangeStart,session_->Duration/Math::Max(.001,session_->RangeEnd-session_->RangeStart),session_->Duration);}
    void AnimationGraphControl::FitTimeline(Object^ sender,EventArgs^){auto button=dynamic_cast<Control^>(sender);double zoom=button!=nullptr&&String::Equals(button->Tag,"editor-clock")?Math::Max(1.0,session_->Duration/8.0):1;vertical_=1;valueOffset_=0;time_->Set(session_->Position,zoom,session_->Duration);Redraw();}
    void AnimationGraphControl::TrackSelected(Object^,TreeViewEventArgs^ e){if(listing_||e->Node->Tag==nullptr)return;int index=safe_cast<int>(e->Node->Tag);bool wasMaster=master_;master_=index<0;if(master_){ClearSelection();dope_->Checked=false;UpdateMode();Redraw();}else{channels_->SelectedIndex=channelIds_->IndexOf(index);if(wasMaster){ActivateTrack(index);UpdateMode();}Redraw();}}
    void AnimationGraphControl::TrackChecked(Object^,TreeViewEventArgs^ e){if(listing_)return;if(e->Node->Tag!=nullptr&&safe_cast<int>(e->Node->Tag)<0){listing_=true;e->Node->Checked=true;listing_=false;return;}auto indices=gcnew List<int>();if(e->Node->Tag!=nullptr)indices->Add(safe_cast<int>(e->Node->Tag));else for each(TreeNode^ child in e->Node->Nodes)if(child->Tag!=nullptr)indices->Add(safe_cast<int>(child->Tag));auto edit=session_->BeginCurveEdit(indices->ToArray());for each(int index in indices)session_->Animation->Curves[index]->Visible=e->Node->Checked;session_->CommitCurveEdit(edit);}
    void AnimationGraphControl::TrackAction(Object^ sender,EventArgs^){if(master_)return;if(CurrentCurve()==nullptr)return;String^ command=safe_cast<ToolStripItem^>(sender)->Text;auto indices=gcnew List<int>();if(command=="Toggle lock")indices->Add(curve_);else for(int i=0;i<session_->Animation->Curves->Count;++i)indices->Add(i);auto edit=session_->BeginCurveEdit(indices->ToArray());for each(int i in indices){auto curve=session_->Animation->Curves[i];if(command=="Toggle lock")curve->Locked=!curve->Locked;else curve->Visible=command=="Show all channels"||i==curve_;}session_->CommitCurveEdit(edit);}
    void AnimationGraphControl::FitSelected(Object^,EventArgs^){if(master_){FitTimeline(nullptr,EventArgs::Empty);return;}auto c=CurrentCurve();if(c==nullptr)return;double start=session_->Duration,end=0,maxValue=.1;bool any=false;for each(auto pair in group_)for each(int i in pair.Value){auto k=session_->Animation->Curves[pair.Key]->Keys[i];start=Math::Min(start,k->Time);end=Math::Max(end,k->Time);maxValue=Math::Max(maxValue,k->Value);any=true;}if(!any)for each(auto k in c->Keys){start=Math::Min(start,k->Time);end=Math::Max(end,k->Time);maxValue=Math::Max(maxValue,k->Value);any=true;}if(!any)return;double span=Math::Max(.1,(end-start)*1.15);vertical_=Math::Min(8.0,.9/maxValue);valueOffset_=0;time_->Set(start-span*.075,Math::Min(256.0,session_->Duration/span),session_->Duration);Redraw();}
    void AnimationGraphControl::CurvesEdited(Object^ sender,EventArgs^ e)
    {
        // Another view can insert or delete keys without replacing the curve.
        // Its old indices no longer identify the same selection in this view.
        if(!committing_)ClearSelection();
        RefreshData(sender,e);
    }
    void AnimationGraphControl::RefreshData(Object^,EventArgs^)
    {
        viewDuration_=session_->Duration;
        if(CurrentCurve()!=displayedCurve_)ClearSelection();dragging_=boxing_=false;Capture=false;auto a=session_->Animation;
        if(a!=nullptr){curve_=Math::Max(0,Math::Min(curve_,a->Curves->Count-1));if(animationId_!=a->DialogueId){animationId_=a->DialogueId;valueOffset_=0;time_->Set(0.,session_->Duration/8,session_->Duration);}}
        ActivateTrack(curve_);FilterTracks(nullptr,EventArgs::Empty);displayedCurve_=CurrentCurve();UpdateMode();Redraw();
    }

    void AnimationGraphControl::PreviewDurationChanged(Object^,EventArgs^){
        // A short clip can grow during a speech audition. Only its time scale changes here.
        double duration=session_->Duration;
        if(closing_||duration==viewDuration_)return;
        viewDuration_=duration;
        time_->Set(time_->Offset,time_->Zoom,duration);
        Redraw();
    }
    void AnimationGraphControl::FollowPosition(){
        if(!time_->Follow||time_->Navigating||dragging_||boxing_||scrubbing_||panning_)return;
        double span=session_->Duration/time_->Zoom,position=session_->Position;
        if(position>=time_->Offset&&position<=time_->Offset+span*.9)return;
        double next=Math::Max(0.0,Math::Min(session_->Duration-span,position-span*.15));
        time_->Set(next,time_->Zoom,session_->Duration);
    }
    void AnimationGraphControl::RefreshPosition(Object^,EventArgs^)
    {
        if(!Visible||session_->VisualUpdatesSuspended)return;
        UpdateTransport();
        FollowPosition();
        float x=static_cast<float>((PlotLeft()+(session_->Position-time_->Offset)*PlotWidth()*time_->Zoom/session_->Duration)*DeviceDpi/96.0);
        if(dirtyPlot_||plot_==nullptr||plot_->Size!=ClientSize)Invalidate();
        else
        {
            int left=Math::Max(0,static_cast<int>(Math::Floor(Math::Min(paintedPlayhead_,x)))-UI::OdysseyThemeManager::Scale(this,8));
            int right=Math::Min(Width,static_cast<int>(Math::Ceiling(Math::Max(paintedPlayhead_,x)))+UI::OdysseyThemeManager::Scale(this,9));
            if(right>left)Invalidate(Rectangle(left,0,right-left,Height));
        }
        if(!session_->IsPlaying&&IsHandleCreated)Update();
    }
    FacialCurve^ AnimationGraphControl::CurrentCurve(){return session_->Animation!=nullptr&&curve_>=0&&curve_<session_->Animation->Curves->Count?session_->Animation->Curves[curve_]:nullptr;}
    double AnimationGraphControl::TimeAt(int x){double t=Math::Max(0.0,Math::Min(session_->Duration,time_->Offset+(x-PlotLeft())*session_->Duration/(PlotWidth()*time_->Zoom)));return snap_->SelectedIndex==2?Math::Round(t*10)/10:snap_->SelectedIndex==1?Math::Round(t*session_->Project->FramesPerSecond)/session_->Project->FramesPerSecond:t;}
    double AnimationGraphControl::ValueAt(int y){return Math::Max(0.0,Math::Min(1.0,valueOffset_+(CanvasHeight()-8.0-y)/(Math::Max(1,CanvasHeight()-PlotTop()-8)*vertical_)));}
    PointF AnimationGraphControl::KeyPoint(FacialKey^ key){return PointF(static_cast<float>(PlotLeft()+(key->Time-time_->Offset)*PlotWidth()*time_->Zoom/session_->Duration),static_cast<float>(CanvasHeight()-8-(key->Value-valueOffset_)*Math::Max(1,CanvasHeight()-PlotTop()-8)*vertical_));}
    PointF AnimationGraphControl::HandlePoint(int direction)
    {
        auto c=CurrentCurve();auto k=c->Keys[key_];double span=direction<0?(key_>0?k->Time-c->Keys[key_-1]->Time:0):(key_+1<c->Keys->Count?c->Keys[key_+1]->Time-k->Time:0);
        double dt=span*(direction<0?-k->InWeight:k->OutWeight);auto temporary=gcnew FacialKey();temporary->Time=k->Time+dt;temporary->Value=k->Value+dt*(direction<0?k->InTangent:k->OutTangent);return KeyPoint(temporary);
    }
    int AnimationGraphControl::HitKey(Point p){auto c=CurrentCurve();if(c==nullptr||!c->Visible)return -1;int hit=-1;double best=100;for(int i=FirstKey(c,time_->Offset+(p.X-PlotLeft()-10)*session_->Duration/(PlotWidth()*time_->Zoom));i<c->Keys->Count;++i){PointF k=TrackKeyPoint(curve_,c->Keys[i]);if(k.X>p.X+10)break;double dx=k.X-p.X,dy=k.Y-p.Y,d=dx*dx+dy*dy;if(d<best){hit=i;best=d;}}return hit;}
    int AnimationGraphControl::FirstKey(FacialCurve^ curve,double time){int low=0,high=curve->Keys->Count;while(low<high){int mid=low+(high-low)/2;if(curve->Keys[mid]->Time<time)low=mid+1;else high=mid;}return low;}
    void AnimationGraphControl::DrawTrackKeys(Graphics^ g,int track,FacialCurve^ curve,Brush^ brush)
    {
        float lastX=-100,lastY=-100;for(int j=FirstKey(curve,time_->Offset);j<curve->Keys->Count;++j){PointF p=TrackKeyPoint(track,curve->Keys[j]);if(p.X>CanvasWidth())break;bool selected=group_->ContainsKey(track)&&group_[track]->Contains(j);if(!selected&&Math::Abs(p.X-lastX)<2&&Math::Abs(p.Y-lastY)<2)continue;DrawKey(g,curve->Keys[j],p,selected,brush);lastX=p.X;lastY=p.Y;}
    }
    void AnimationGraphControl::DrawKey(Graphics^ g,FacialKey^ key,PointF p,bool selected,Brush^ brush)
    {
        float r=3.0f;Brush^ fill=brush;
        if(key->Interpolation==FacialInterpolation::Bezier||key->Interpolation==FacialInterpolation::Cubic||key->Interpolation==FacialInterpolation::AutoClamped)g->FillEllipse(fill,p.X-r,p.Y-r,2*r,2*r);
        else if(key->Interpolation==FacialInterpolation::Constant)g->FillRectangle(fill,p.X-r,p.Y-r,2*r,2*r);
        else {array<PointF>^ points=key->Interpolation==FacialInterpolation::Linear?gcnew array<PointF>{PointF(p.X,p.Y-r),PointF(p.X+r,p.Y),PointF(p.X,p.Y+r),PointF(p.X-r,p.Y)}:gcnew array<PointF>{PointF(p.X-r,p.Y-r),PointF(p.X+r,p.Y-r),PointF(p.X,p.Y),PointF(p.X+r,p.Y+r),PointF(p.X-r,p.Y+r),PointF(p.X,p.Y)};g->FillPolygon(fill,points);}
        if(selected)g->DrawEllipse(UI::OdysseyDrawing::Pen(AnimationPlotColors::Text),p.X-7,p.Y-7,14.0f,14.0f);
    }
    static Color EditorGrid(){
        return AnimationPlotColors::Dark?AnimationPlotColors::Grid:Color::FromArgb(163,183,202);
    }
    void AnimationGraphControl::DrawScale(Graphics^ g){
        auto state=g->Save();g->ResetTransform();
        int left=UI::OdysseyThemeManager::Scale(this,trackWidth_+5),y=UI::OdysseyThemeManager::Scale(this,RulerTop());
        g->TranslateTransform((float)left,(float)y);
        try{
            TimelineRuler ruler(this,g,Math::Max(1,Width-left));
            ruler.DrawRange(this,session_,time_->Offset,session_->Duration/time_->Zoom,session_->Duration,
                UI::OdysseyThemeManager::Scale(this,PlotLeft())-left,Math::Max(1,UI::OdysseyThemeManager::Scale(this,PlotWidth())),
                Math::Max(TimelineRuler::HeightFor(this),Height-y),false,EditorGrid());
        }finally{g->Restore(state);}
    }
    void AnimationGraphControl::DrawHead(Graphics^ g){
        paintedPlayhead_=-1;
        if(session_->Position<time_->Offset-1e-8||session_->Position>time_->Offset+session_->Duration/time_->Zoom+1e-8)return;
        int x=(int)Math::Round((PlotLeft()+(session_->Position-time_->Offset)*PlotWidth()*time_->Zoom/session_->Duration)*DeviceDpi/96.);
        int y=UI::OdysseyThemeManager::Scale(this,RulerTop());
        if(Height-y<=TimelineRuler::HeightFor(this))return;
        paintedPlayhead_=(float)x;
        auto state=g->Save();g->TranslateTransform(0.f,(float)y);
        try{TimelineRuler::DrawHead(this,g,x,Height-y);}finally{g->Restore(state);}
    }
    bool AnimationGraphControl::OnRuler(int x,int y){
        return x>=trackWidth_+5&&y>=RulerTop()&&(y<PlotTop()||
            (paintedPlayhead_>=0&&y<=PlotTop()+5&&Math::Abs(x-paintedPlayhead_*96./DeviceDpi)<=6));
    }
    void AnimationGraphControl::DrawPlot(Graphics^ g)
    {
        g->Clear(AnimationPlotColors::Background);g->SmoothingMode=System::Drawing::Drawing2D::SmoothingMode::AntiAlias;

        DrawScale(g);
        auto c=CurrentCurve();
        if(c==nullptr||(!master_&&channelIds_->Count==0)){
            String^ message=c==nullptr?"Create an animation to edit its curves.":"Try a different track name.";
            g->DrawString(message,Font,UI::OdysseyDrawing::Brush(AnimationPlotColors::Text),(float)(PlotLeft()+2),(float)(PlotTop()+6));return;
        }
        g->TextRenderingHint=System::Drawing::Text::TextRenderingHint::AntiAliasGridFit;
        float gh=static_cast<float>(Math::Max(1,CanvasHeight()-PlotTop()-8)*vertical_);double scale=PlotWidth()*time_->Zoom/session_->Duration;
        if(!dope_->Checked)for(int i=0;i<=4;++i){float y=CanvasHeight()-8-static_cast<float>(i*.25-valueOffset_)*gh;if(y>=PlotTop()&&y<=CanvasHeight()-8){g->DrawLine(UI::OdysseyDrawing::Pen(EditorGrid()),(float)PlotLeft(),y,static_cast<float>(CanvasWidth()),y);g->DrawString((i*.25).ToString("F2"),Font,UI::OdysseyDrawing::Brush(AnimationPlotColors::Text),(float)(PlotLeft()+1),i==0?y-14:y);}}
        auto saved=g->Save();g->SetClip(Rectangle(PlotLeft(),PlotTop(),PlotWidth()+5,Math::Max(1,CanvasHeight()-PlotTop()-8)));
        if(dope_->Checked)
        {
            for(int row=Math::Max(0,channels_->TopIndex);row<channelIds_->Count;++row){int index=channelIds_[row];float y=static_cast<float>(PlotTop()+(row-channels_->TopIndex)*TrackHeight());if(y>CanvasHeight()-8)break;auto curve=session_->Animation->Curves[index];if((row%2)==0){auto stripe=gcnew SolidBrush(Color::FromArgb(32,AnimationPlotColors::Grid));g->FillRectangle(stripe,(float)PlotLeft(),y,static_cast<float>(PlotWidth()),static_cast<float>(TrackHeight()));delete stripe;}g->DrawLine(UI::OdysseyDrawing::Pen(EditorGrid()),(float)PlotLeft(),y+TrackHeight(),static_cast<float>(CanvasWidth()),y+TrackHeight());if(!curve->Visible)continue;auto brush=gcnew SolidBrush(TrackColor(index));DrawTrackKeys(g,index,curve,brush);delete brush;}
        }
        else
        {
            if(samples_!=nullptr&&(displayVersion_==sampleVersion_||translatedSamples_))for each(auto pair in samples_){if(!master_&&pair.Key==curve_&&pair.Value->Length>1){auto fill=gcnew array<PointF>(pair.Value->Length+2);Array::Copy(pair.Value,fill,pair.Value->Length);fill[fill->Length-2]=PointF(pair.Value[pair.Value->Length-1].X,static_cast<float>(CanvasHeight()-8+valueOffset_*gh));fill[fill->Length-1]=PointF(pair.Value[0].X,static_cast<float>(CanvasHeight()-8+valueOffset_*gh));g->FillPolygon(UI::OdysseyDrawing::Brush(Color::FromArgb(36,TrackColor(pair.Key))),fill);}auto pen=gcnew Pen(TrackColor(pair.Key),pair.Key==curve_?2.0f:1.0f);g->DrawLines(pen,pair.Value);delete pen;}
            if(!master_&&c->Visible){auto brush=gcnew SolidBrush(TrackColor(curve_));DrawTrackKeys(g,curve_,c,brush);delete brush;
                if(key_>=0&&key_<c->Keys->Count&&(c->Keys[key_]->Interpolation==FacialInterpolation::Bezier||c->Keys[key_]->Interpolation==FacialInterpolation::Cubic))for(int dir=-1;dir<=1;dir+=2){PointF h=HandlePoint(dir),k=KeyPoint(c->Keys[key_]);g->DrawLine(UI::OdysseyDrawing::Pen(AnimationPlotColors::Primary),k,h);g->FillEllipse(UI::OdysseyDrawing::Brush(AnimationPlotColors::Primary),h.X-4,h.Y-4,8.0f,8.0f);}}
        }
        g->Restore(saved);
        if(session_->SelectedLine!=nullptr)for each(auto marker in session_->SelectedLine->Markers){float x=static_cast<float>(PlotLeft()+(marker->Time-time_->Offset)*scale);if(x>=PlotLeft()&&x<CanvasWidth()){g->DrawLine(UI::OdysseyDrawing::Pen(AnimationPlotColors::Primary),x,static_cast<float>(PlotTop()),x,static_cast<float>(CanvasHeight()-8));g->DrawString(marker->Name,Font,UI::OdysseyDrawing::Brush(AnimationPlotColors::Primary),x+3,static_cast<float>(PlotTop()));}}
    }
    void AnimationGraphControl::OnPaint(PaintEventArgs^ e)
    {
        if(themeRevision_!=UI::OdysseyThemeManager::Revision){themeRevision_=UI::OdysseyThemeManager::Revision;dirtyPlot_=true;}
        Control::OnPaint(e);if(CanvasWidth()<=0||CanvasHeight()<=0)return;
        if(plot_==nullptr||plot_->Size!=ClientSize){delete plot_;plot_=gcnew Bitmap(Width,Height);dirtyPlot_=true;}
        if(dope_->Checked&&plottedTop_!=channels_->TopIndex){plottedTop_=channels_->TopIndex;dirtyPlot_=true;}
        if(dirtyPlot_){auto g=Graphics::FromImage(plot_);try{g->ScaleTransform(DeviceDpi/96.0f,DeviceDpi/96.0f);DrawPlot(g);dirtyPlot_=false;}finally{delete g;}}
        e->Graphics->DrawImageUnscaled(plot_,0,0);DrawHead(e->Graphics);
        auto transform=e->Graphics->Save();e->Graphics->ScaleTransform(DeviceDpi/96.0f,DeviceDpi/96.0f);
        if(boxing_){auto brush=gcnew SolidBrush(Color::FromArgb(40,AnimationPlotColors::Primary));e->Graphics->FillRectangle(brush,box_);delete brush;e->Graphics->DrawRectangle(UI::OdysseyDrawing::Pen(AnimationPlotColors::Primary),box_);}e->Graphics->Restore(transform);
    }
    void AnimationGraphControl::OnMouseDown(MouseEventArgs^ e)
    {
        Control::OnMouseDown(e);e=LogicalMouse(e);Focus();if(e->Button==System::Windows::Forms::MouseButtons::Middle&&(ModifierKeys&Keys::Control)==Keys::Control){FitTimeline(nullptr,EventArgs::Empty);return;}
        if(e->Button==System::Windows::Forms::MouseButtons::Left&&OnRuler(e->X,e->Y)){
            Commit();scrubbing_=true;time_->Navigating=true;Cursor=Cursors::Hand;Capture=true;session_->Seek(TimeAt(e->X));return;
        }
        if(e->X<trackWidth_+5||e->Y<RulerTop())return;
        if(e->Button==System::Windows::Forms::MouseButtons::Middle){Commit();boxing_=false;panning_=true;panStart_=e->Location;panOffset_=time_->Offset;panValueOffset_=valueOffset_;panTop_=channels_->TopIndex;time_->Navigating=true;Cursor=Cursors::SizeAll;Capture=true;return;}
        if(panning_||e->Y<PlotTop()||(!master_&&channelIds_->Count==0))return;if(master_){if(e->Button==System::Windows::Forms::MouseButtons::Left){scrubbing_=true;time_->Navigating=true;Capture=true;session_->Seek(TimeAt(e->X));}return;}auto c=CurrentCurve();if(c==nullptr)return;
        if(dope_->Checked){int index=DopeTrackAt(e->Y);if(index<0)return;ActivateTrack(index);c=CurrentCurve();listing_=true;channels_->SelectedIndex=channelIds_->IndexOf(index);listing_=false;}
        int hit=HitKey(e->Location);
        if(e->Button==System::Windows::Forms::MouseButtons::Right){if(hit>=0&&!selected_->Contains(hit)){selected_->Clear();selected_->Add(hit);key_=hit;}UpdateMode();Redraw();menu_->Show(this,Point(e->X*DeviceDpi/96,e->Y*DeviceDpi/96));return;}
        if(e->Button!=System::Windows::Forms::MouseButtons::Left)return;
        handle_=0;
        if(!dope_->Checked&&key_>=0&&!c->Locked&&(c->Keys[key_]->Interpolation==FacialInterpolation::Bezier||c->Keys[key_]->Interpolation==FacialInterpolation::Cubic))for(int dir=-1;dir<=1;dir+=2){PointF h=HandlePoint(dir);if(Math::Abs(h.X-e->X)<7&&Math::Abs(h.Y-e->Y)<7&&((dir<0&&key_>0)||(dir>0&&key_+1<c->Keys->Count)))handle_=dir;}
        if(handle_!=0){before_=session_->BeginCurveEdit(gcnew array<int>{curve_});dragging_=true;Capture=true;return;}
        if(hit>=0)
        {
            if((ModifierKeys&Keys::Shift)==Keys::Shift){if(selected_->Contains(hit)){selected_->Remove(hit);key_=-1;for each(int remaining in selected_){key_=remaining;break;}UpdateMode();Redraw();return;}selected_->Add(hit);}
            else if(!selected_->Contains(hit)){ClearSelection();ActivateTrack(curve_);selected_->Add(hit);}key_=hit;
            if((ModifierKeys&Keys::Control)==Keys::Control){ClearSelection();ActivateTrack(curve_);selected_->Add(hit);key_=hit;CycleSelection();return;}
            if(!c->Locked){before_=BeginSelectionEdit();CaptureOrigins();dragTime_=TimeAt(e->X);dragValue_=ValueAt(e->Y);dragging_=true;Capture=true;}
        }
        else if(boxTool_->Primary||(ModifierKeys&Keys::Shift)==Keys::Shift){if((ModifierKeys&Keys::Shift)!=Keys::Shift){ClearSelection();ActivateTrack(curve_);}boxing_=true;boxStart_=e->Location;box_=Rectangle(e->X,e->Y,0,0);Capture=true;}
        else{ClearSelection();ActivateTrack(curve_);scrubbing_=true;time_->Navigating=true;Capture=true;session_->Seek(TimeAt(e->X));}UpdateMode();Redraw();
    }
    void AnimationGraphControl::OnMouseMove(MouseEventArgs^ e)
    {
        Control::OnMouseMove(e);e=LogicalMouse(e);
        if(!panning_&&!dragging_&&!boxing_)Cursor=scrubbing_||OnRuler(e->X,e->Y)?Cursors::Hand:Cursors::Default;
        if(panning_)
        {
            double previous=valueOffset_;
            time_->Set(panOffset_-(e->X-panStart_.X)*session_->Duration/(PlotWidth()*time_->Zoom),time_->Zoom,session_->Duration);
            if(dope_->Checked){
                if(channelIds_->Count>0)channels_->TopIndex=Math::Max(0,Math::Min(channelIds_->Count-1,panTop_-(e->Y-panStart_.Y)/TrackHeight()));
            }else{
                valueOffset_=panValueOffset_+(e->Y-panStart_.Y)/(Math::Max(1,CanvasHeight()-PlotTop()-8)*vertical_);
                if(previous!=valueOffset_)ShiftPlot(0.,valueOffset_-previous);
            }
            return;
        }
        if(boxing_){box_=Rectangle(Math::Min(boxStart_.X,e->X),Math::Min(boxStart_.Y,e->Y),Math::Abs(e->X-boxStart_.X),Math::Abs(e->Y-boxStart_.Y));Invalidate();return;}if(scrubbing_){session_->Seek(TimeAt(e->X));return;}
        auto c=CurrentCurve();if(!dragging_||c==nullptr||c->Locked||key_<0)return;
        if(handle_!=0)
        {
            auto k=c->Keys[key_];double span=handle_<0?k->Time-c->Keys[key_-1]->Time:c->Keys[key_+1]->Time-k->Time;
            double raw=time_->Offset+(e->X-PlotLeft())*session_->Duration/(PlotWidth()*time_->Zoom);double dt=handle_*Math::Max(span*.001,Math::Min(span,handle_*(raw-k->Time)));
            double value=valueOffset_+(CanvasHeight()-8.0-e->Y)/(Math::Max(1,CanvasHeight()-PlotTop()-8)*vertical_);double slope=(value-k->Value)/dt;
            if(handle_<0){k->InWeight=-dt/span;k->InTangent=slope;if(key_>0)c->Keys[key_-1]->Interpolation=FacialInterpolation::Bezier;}else{k->OutWeight=dt/span;k->OutTangent=slope;k->Interpolation=FacialInterpolation::Bezier;}
        }
        else
        {
            double dt=TimeAt(e->X)-dragTime_,dv=dope_->Checked?0:ValueAt(e->Y)-dragValue_,minT=-1e20,maxT=1e20,minV=-1,maxV=1;
            for each(auto track in groupOrigins_){auto curve=session_->Animation->Curves[track.Key];auto selection=group_[track.Key];for each(auto entry in track.Value){int i=entry.Key;auto p=entry.Value;minT=Math::Max(minT,-p->Item1);maxT=Math::Min(maxT,session_->Animation->Duration-p->Item1);minV=Math::Max(minV,-p->Item2);maxV=Math::Min(maxV,1.0-p->Item2);if(i>0&&!selection->Contains(i-1))minT=Math::Max(minT,curve->Keys[i-1]->Time+Math::Min(1e-6,(p->Item1-curve->Keys[i-1]->Time)*.5)-p->Item1);if(i+1<curve->Keys->Count&&!selection->Contains(i+1))maxT=Math::Min(maxT,curve->Keys[i+1]->Time-Math::Min(1e-6,(curve->Keys[i+1]->Time-p->Item1)*.5)-p->Item1);}}
            dt=Math::Max(minT,Math::Min(maxT,dt));dv=Math::Max(minV,Math::Min(maxV,dv));for each(auto track in groupOrigins_){auto curve=session_->Animation->Curves[track.Key];for each(auto entry in track.Value){curve->Keys[entry.Key]->Time=entry.Value->Item1+dt;curve->Keys[entry.Key]->Value=entry.Value->Item2+dv;}if(track.Value->Count>0)curve->Manual=true;}
        }
        c->Manual=true;session_->NotifyPreviewChanged();Redraw();
    }
    void AnimationGraphControl::Commit()
    {
        if(scrubbing_||panning_)time_->Navigating=false;
        dragging_=false;scrubbing_=false;panning_=false;Cursor=Cursors::Default;handle_=0;Capture=false;
        if(before_!=nullptr){auto selection=gcnew List<int>(selected_);int active=key_;auto before=before_;before_=nullptr;
            committing_=true;
            try{session_->CommitCurveEdit(before);}finally{committing_=false;}
            auto c=CurrentCurve();if(c!=nullptr){for each(int i in selection)if(i<c->Keys->Count)selected_->Add(i);key_=active<c->Keys->Count?active:-1;}UpdateMode();Redraw();}
    }
    void AnimationGraphControl::OnMouseUp(MouseEventArgs^ e)
    {
        Control::OnMouseUp(e);e=LogicalMouse(e);if(panning_){if(e->Button==System::Windows::Forms::MouseButtons::Middle)Commit();return;}if(boxing_){auto c=CurrentCurve();if(c!=nullptr){auto indices=dope_->Checked?channelIds_:gcnew List<int>(gcnew array<int>{curve_});for each(int index in indices){auto curve=session_->Animation->Curves[index];if(!curve->Visible)continue;if(!group_->ContainsKey(index))group_->Add(index,gcnew HashSet<int>());for(int i=0;i<curve->Keys->Count;++i)if(box_.Contains(Point::Round(TrackKeyPoint(index,curve->Keys[i]))))group_[index]->Add(i);}ActivateTrack(curve_);}boxing_=false;UpdateMode();Redraw();}Commit();
    }

    void AnimationGraphControl::OnMouseCaptureChanged(EventArgs^ e){Control::OnMouseCaptureChanged(e);if(!Capture){boxing_=false;if(dragging_||scrubbing_||panning_)Commit();}}
    void AnimationGraphControl::OnMouseDoubleClick(MouseEventArgs^ e)
    {
        Control::OnMouseDoubleClick(e);if(master_||channelIds_->Count==0)return;e=LogicalMouse(e);Commit();auto c=CurrentCurve();if(e->Button!=System::Windows::Forms::MouseButtons::Left||c==nullptr||c->Locked||OnRuler(e->X,e->Y)||e->Y<PlotTop()||e->X<PlotLeft())return;
        double time=Math::Min(session_->Animation->Duration,TimeAt(e->X));int i=0;while(i<c->Keys->Count&&c->Keys[i]->Time<time)++i;if(i<c->Keys->Count&&Math::Abs(c->Keys[i]->Time-time)<1e-8)return;
        before_=session_->BeginCurveEdit(gcnew array<int>{curve_});auto k=gcnew FacialKey();k->Time=time;k->Value=dope_->Checked?c->Evaluate(time):ValueAt(e->Y);k->Interpolation=session_->Project->GenerationInterpolation;c->Keys->Insert(i,k);c->Manual=true;selected_->Clear();selected_->Add(i);key_=i;Commit();
    }
    void AnimationGraphControl::UpdateMode(){updating_=true;auto c=CurrentCurve();mode_->Enabled=c!=nullptr&&!c->Locked&&selected_->Count>0;mode_->SelectedIndex=c!=nullptr&&key_>=0&&key_<c->Keys->Count?static_cast<int>(c->Keys[key_]->Interpolation):-1;bool selected=c!=nullptr&&key_>=0&&key_<c->Keys->Count;timeBox_->Enabled=selected&&!c->Locked;
        properties_->Enabled=timeBox_->Enabled;
        for each(ToolStripItem^ item in valuesBar_->Items)if(dynamic_cast<ToolStripButton^>(item)!=nullptr&&item!=properties_)item->Enabled=mode_->Enabled;
        valueBox_->Enabled=timeBox_->Enabled;timeBox_->Text=selected?c->Keys[key_]->Time.ToString("0.0000"):"";valueBox_->Text=selected?c->Keys[key_]->Value.ToString("0.0000"):"";updating_=false;}
    void AnimationGraphControl::ApplyMode(FacialInterpolation mode){if(CurrentCurve()==nullptr)return;before_=BeginSelectionEdit();for each(auto track in before_->Curves){auto c=session_->Animation->Curves[track.Key];for each(int i in group_[track.Key])c->SetInterpolation(i,mode);c->Manual=true;}Commit();}
    void AnimationGraphControl::ChangeMode(Object^ sender,EventArgs^){if(updating_)return;auto item=dynamic_cast<ToolStripMenuItem^>(sender);if(item!=nullptr)ApplyMode(safe_cast<FacialInterpolation>(item->Tag));else if(mode_->SelectedIndex>=0)ApplyMode(static_cast<FacialInterpolation>(mode_->SelectedIndex));}
    void AnimationGraphControl::CycleSelection(){auto c=CurrentCurve();if(c!=nullptr&&key_>=0)ApplyMode(static_cast<FacialInterpolation>((static_cast<int>(c->Keys[key_]->Interpolation)+1)%Enum::GetValues(FacialInterpolation::typeid)->Length));}
    void AnimationGraphControl::SelectAll(Object^,EventArgs^){if(master_||channelIds_->Count==0)return;auto c=CurrentCurve();ClearSelection();ActivateTrack(curve_);if(c!=nullptr)for(int i=0;i<c->Keys->Count;++i)selected_->Add(i);key_=selected_->Count>0?0:-1;UpdateMode();Redraw();}
    void AnimationGraphControl::DeleteSelection(Object^,EventArgs^){if(master_)return;if(CurrentCurve()==nullptr)return;before_=BeginSelectionEdit();for each(auto track in before_->Curves){auto c=session_->Animation->Curves[track.Key];for(int i=c->Keys->Count-1;i>=0;--i)if(group_[track.Key]->Contains(i))c->Keys->RemoveAt(i);c->Manual=true;}ClearSelection();ActivateTrack(curve_);Commit();}
    void AnimationGraphControl::EditKey(Object^,EventArgs^)
    {
        auto c=CurrentCurve();if(c==nullptr||c->Locked||key_<0)return;auto k=c->Keys[key_];auto copy=gcnew FacialKey();copy->AutoKeyed=k->AutoKeyed;copy->Time=k->Time;copy->Value=k->Value;copy->Interpolation=k->Interpolation;copy->InTangent=k->InTangent;copy->OutTangent=k->OutTangent;copy->InWeight=k->InWeight;copy->OutWeight=k->OutWeight;
        auto dialog=gcnew OdysseyLipSync::UI::OdysseyWindow();dialog->Text="Key values and Bezier handles";dialog->Size=Drawing::Size(400,400);dialog->StartPosition=FormStartPosition::CenterParent;auto grid=gcnew UI::OdysseyPropertyInspector();grid->Dock=DockStyle::Fill;grid->SelectedObject=copy;for each(System::ComponentModel::PropertyDescriptor^ property in System::ComponentModel::TypeDescriptor::GetProperties(copy))grid->ExpandCategory(property->Category);dialog->Controls->Add(grid);auto ok=gcnew OdysseyLipSync::UI::OdysseyButton();ok->Text="Apply";ok->Dock=DockStyle::Bottom;ok->DialogResult=DialogResult::OK;dialog->Controls->Add(ok);dialog->AcceptButton=ok;UI::OdysseyThemeManager::Apply(dialog);
        if(dialog->ShowDialog(FindForm())==DialogResult::OK){if(copy->Time<0||copy->Time>session_->Animation->Duration||(key_>0&&copy->Time<=c->Keys[key_-1]->Time)||(key_+1<c->Keys->Count&&copy->Time>=c->Keys[key_+1]->Time)||copy->Value<0||copy->Value>1||Double::IsNaN(copy->Time)||Double::IsNaN(copy->Value)||Double::IsInfinity(copy->Time)||Double::IsInfinity(copy->Value)||copy->InWeight<.001||copy->InWeight>1||copy->OutWeight<.001||copy->OutWeight>1||Double::IsNaN(copy->InWeight)||Double::IsNaN(copy->OutWeight)||Double::IsNaN(copy->InTangent)||Double::IsNaN(copy->OutTangent)||Double::IsInfinity(copy->InTangent)||Double::IsInfinity(copy->OutTangent))MessageBox::Show(dialog,"Keep time between neighbouring keys, value in 0–1, and handle weights in 0.001–1.");else{before_=session_->BeginCurveEdit(gcnew array<int>{curve_});c->Keys[key_]=copy;c->Manual=true;Commit();}}delete dialog;
    }
    bool AnimationGraphControl::IsInputKey(Keys data){return data==Keys::Delete||data==Keys::I||Control::IsInputKey(data);}
    void AnimationGraphControl::OnMouseWheel(MouseEventArgs^ e)
    {
        Control::OnMouseWheel(e);NavigateWheel(LogicalMouse(e),ModifierKeys);
    }
    void AnimationGraphControl::NavigateWheel(MouseEventArgs^ e,Keys modifiers){
        double factor=e->Delta>0?1.25:.8;
        auto keys=modifiers&(Keys::Control|Keys::Shift);
        if(keys==Keys::Control){
            double zoom=Math::Max(1.,Math::Min(256.,time_->Zoom*factor));
            double fraction=Math::Max(0.,Math::Min(1.,(e->X-PlotLeft())/(double)PlotWidth()));
            time_->Set(time_->Offset+fraction*session_->Duration*(1./time_->Zoom-1./zoom),zoom,session_->Duration);
        }else if(keys==Keys::Shift){
            vertical_=Math::Max(.25,Math::Min(8.,vertical_*factor));Redraw();
        }else time_->Set(time_->Offset+(e->Delta>0?-1:1)*session_->Duration/time_->Zoom*.1,time_->Zoom,session_->Duration);
    }
    void AnimationGraphControl::ShareTimeWith(AnimationGraphControl^ other){
        time_->Changed-=gcnew Action<double>(this,&AnimationGraphControl::TimeChanged);
        time_=other->time_;peer_=other;other->peer_=this;
        time_->Changed+=gcnew Action<double>(this,&AnimationGraphControl::TimeChanged);
        TimeChanged(0.);
    }
    void AnimationGraphControl::TimeChanged(double shift){
        Highlight(follow_,time_->Follow);
        if(shift!=0.&&Visible)ShiftPlot(shift,0.);
        else Redraw();
    }
    void AnimationGraphControl::ShiftPlot(double shift,double rise){
        // Reuse each pane's cached samples at its own pixel scale during a pan.
        bool translated=samples_!=nullptr&&(displayVersion_==sampleVersion_||translatedSamples_);
        if(translated){
            float dx=static_cast<float>(shift*PlotWidth()*time_->Zoom/session_->Duration);
            float dy=static_cast<float>(rise*Math::Max(1,CanvasHeight()-PlotTop()-8)*vertical_);
            for each(auto pair in samples_)for(int i=0;i<pair.Value->Length;++i)
                pair.Value[i]=PointF(pair.Value[i].X+dx,pair.Value[i].Y+dy);
        }
        Redraw();translatedSamples_=translated;
    }
    void AnimationGraphControl::OnKeyDown(KeyEventArgs^ e)
    {
        Control::OnKeyDown(e);if(e->Control&&(e->KeyCode==Keys::Z||e->KeyCode==Keys::Y)){Commit();if(e->KeyCode==Keys::Y||e->Shift)session_->Redo();else session_->Undo();e->Handled=true;return;}if(e->KeyCode==Keys::M){Commit();session_->AddMarker();e->Handled=true;return;}
        if(e->Control&&e->KeyCode==Keys::A){SelectAll(nullptr,EventArgs::Empty);e->Handled=true;return;}
        if(e->KeyCode==Keys::Escape&&before_!=nullptr){auto before=before_;before_=nullptr;dragging_=boxing_=false;Capture=false;session_->CancelCurveEdit(before);e->Handled=true;return;}
        if(channelIds_->Count>0&&(e->KeyCode==Keys::PageDown||e->KeyCode==Keys::PageUp)){channels_->SelectedIndex=Math::Max(0,Math::Min(channels_->Items->Count-1,channels_->SelectedIndex+(e->KeyCode==Keys::PageDown?1:-1)));e->Handled=true;return;}
        if(master_||channelIds_->Count==0)return;auto c=CurrentCurve();if(c==nullptr)return;if(e->KeyCode==Keys::V||e->KeyCode==Keys::L){before_=session_->BeginCurveEdit(gcnew array<int>{curve_});if(e->KeyCode==Keys::V)c->Visible=!c->Visible;else c->Locked=!c->Locked;Commit();e->Handled=true;return;}
        if(e->KeyCode==Keys::Delete){DeleteSelection(nullptr,EventArgs::Empty);e->Handled=true;}if(e->KeyCode==Keys::I){CycleSelection();e->Handled=true;}
    }
    void AnimationGraphControl::NumericKey(Object^,KeyEventArgs^ e)
    {
        if(e->KeyCode!=Keys::Enter)return;e->SuppressKeyPress=true;auto c=CurrentCurve();if(c==nullptr||c->Locked||key_<0)return;double time,value;if(!Double::TryParse(timeBox_->Text,time)||!Double::TryParse(valueBox_->Text,value)||Double::IsNaN(time)||Double::IsNaN(value)||Double::IsInfinity(time)||Double::IsInfinity(value)||time<0||time>session_->Animation->Duration||value<0||value>1||(key_>0&&time<=c->Keys[key_-1]->Time)||(key_+1<c->Keys->Count&&time>=c->Keys[key_+1]->Time)){System::Media::SystemSounds::Beep->Play();UpdateMode();return;}before_=session_->BeginCurveEdit(gcnew array<int>{curve_});c->Keys[key_]->Time=time;c->Keys[key_]->Value=value;c->Manual=true;Commit();Focus();
    }
    void AnimationGraphControl::Tangent(Object^ sender,EventArgs^)
    {
        auto item=safe_cast<ToolStripButton^>(sender);String^ command=safe_cast<String^>(item->Tag);if(command=="editor-linear"){ApplyMode(FacialInterpolation::Linear);return;}if(command=="editor-auto"){ApplyMode(FacialInterpolation::AutoClamped);return;}
        if(CurrentCurve()==nullptr)return;before_=BeginSelectionEdit();for each(auto track in before_->Curves){auto c=session_->Animation->Curves[track.Key];for each(int i in group_[track.Key]){c->SetInterpolation(i,FacialInterpolation::Bezier);c->Keys[i]->OutTangent=0;c->Keys[i]->InTangent=0;if(i+1<c->Keys->Count)c->Keys[i+1]->InTangent=0;}c->Manual=true;}Commit();
    }
    void AnimationGraphControl::StartSampling(Object^,EventArgs^)
    {
        sampleTimer_->Stop();if(closing_||sampler_->IsBusy||dope_->Checked||CurrentCurve()==nullptr||displayVersion_==sampleVersion_)return;
        auto snapshot=session_->CaptureSourceAnimation();
        if(snapshot==nullptr)return;
        auto curves=gcnew Dictionary<int,FacialCurve^>();
        // Read both channel metadata and key data from one immutable source revision.
        if(master_){
            for(int i=0;i<snapshot->Curves->Count;++i)curves->Add(i,snapshot->Curves[i]);
        }else for each(int index in channelIds_){
            if(index<0||index>=snapshot->Curves->Count)continue;
            auto curve=snapshot->Curves[index];
            if(curve->Visible&&(index==curve_||(overlay_->Checked&&!curve->RigBaked)))curves->Add(index,curve);
        }
        UI::OdysseyUiDispatcher::StartWorker(sampler_,gcnew array<Object^>{sampleVersion_,curves,PlotWidth(),CanvasHeight(),time_->Offset,time_->Zoom,vertical_,session_->Duration,PlotTop(),valueOffset_,PlotLeft()});
    }
    void AnimationGraphControl::Sample(Object^,DoWorkEventArgs^ e)
    {
        auto args=safe_cast<array<Object^>^>(e->Argument);auto curves=safe_cast<Dictionary<int,FacialCurve^>^>(args[1]);int width=safe_cast<int>(args[2]),height=safe_cast<int>(args[3]);double offset=safe_cast<double>(args[4]),zoom=safe_cast<double>(args[5]),vertical=safe_cast<double>(args[6]),duration=safe_cast<double>(args[7]);auto result=gcnew Dictionary<int,array<PointF>^>();
        for each(auto pair in curves){auto points=gcnew array<PointF>(Math::Max(2,width));for(int x=0;x<points->Length;++x)points[x]=PointF(static_cast<float>(safe_cast<int>(args[10])+x),static_cast<float>(height-8-(pair.Value->Evaluate(offset+x*duration/(width*zoom))-safe_cast<double>(args[9]))*Math::Max(1,height-safe_cast<int>(args[8])-8)*vertical));result->Add(pair.Key,points);}e->Result=gcnew array<Object^>{args[0],result};
    }
    void AnimationGraphControl::Sampled(Object^,RunWorkerCompletedEventArgs^ e)
    {
        if(closing_||IsDisposed){delete sampler_;return;}if(e->Error==nullptr){auto r=safe_cast<array<Object^>^>(e->Result);if(safe_cast<int>(r[0])==sampleVersion_){samples_=safe_cast<Dictionary<int,array<PointF>^>^>(r[1]);displayVersion_=sampleVersion_;translatedSamples_=false;dirtyPlot_=true;Invalidate();}}else{displayVersion_=sampleVersion_;}StartSampling(nullptr,EventArgs::Empty);
    }
}}
