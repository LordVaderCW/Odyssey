#include "../UI/OdysseyUI.h"
#include "AnimationGraphControl.h"
#include "AnimationPlotColors.h"
#include "../UI/OdysseyStandard.h"
using namespace System::ComponentModel;
namespace OdysseyLipSync { namespace Controls {
    AnimationGraphControl::AnimationGraphControl(Application::DocumentSession^ session)
    {
        session_=session;key_=-1;group_=gcnew Dictionary<int,HashSet<int>^>();groupOrigins_=gcnew Dictionary<int,Dictionary<int,Tuple<double,double>^>^>();channelIds_=gcnew List<int>();zoom_=vertical_=1;selected_=gcnew HashSet<int>();origins_=gcnew Dictionary<int,Tuple<double,double>^>();dirtyPlot_=true;
        Dock=DockStyle::Fill;TabStop=true;BackColor=AnimationPlotColors::Background;Padding=System::Windows::Forms::Padding(0,6,0,0);
        SetStyle(ControlStyles::AllPaintingInWmPaint|ControlStyles::UserPaint|ControlStyles::OptimizedDoubleBuffer|ControlStyles::ResizeRedraw|ControlStyles::Selectable,true);
        auto trackPanel=gcnew OdysseyLipSync::UI::OdysseyPanel();trackPanel->Dock=DockStyle::None;trackPanel->Width=190;Controls->Add(trackPanel);
        channels_=gcnew OdysseyLipSync::UI::OdysseyListBox();channels_->Dock=DockStyle::Fill;channels_->DrawMode=DrawMode::OwnerDrawFixed;channels_->ItemHeight=24;channels_->DrawItem+=gcnew DrawItemEventHandler(this,&AnimationGraphControl::DrawTrack);channels_->Width=190;channels_->BackColor=BackColor;channels_->ForeColor=UI::OdysseyThemeManager::Palette->Text;channels_->HorizontalScrollbar=true;channels_->IntegralHeight=false;
        channels_->SelectedIndexChanged+=gcnew EventHandler(this,&AnimationGraphControl::SelectChannel);channelHost_=UI::OdysseyScrollHost::Wrap(channels_);trackPanel->Controls->Add(channelHost_);UI::OdysseyScrollHost::Find(channels_)->ViewportChanged+=gcnew EventHandler(this,&AnimationGraphControl::TracksScrolled);
        trackTree_=gcnew UI::OdysseyTreeView();trackTree_->CheckBoxes=true;trackTree_->AfterSelect+=gcnew TreeViewEventHandler(this,&AnimationGraphControl::TrackSelected);trackTree_->AfterCheck+=gcnew TreeViewEventHandler(this,&AnimationGraphControl::TrackChecked);trackTreeHost_=UI::OdysseyScrollHost::Wrap(trackTree_);trackPanel->Controls->Add(trackTreeHost_);trackTreeHost_->BringToFront();channelHost_->Visible=false;auto trackMenu=gcnew OdysseyLipSync::UI::OdysseyContextMenu();trackMenu->Renderer=gcnew UI::OdysseyFlatRenderer();for each(String^ command in gcnew array<String^>{"Toggle lock","Isolate channel","Show all channels"}){auto item=gcnew OdysseyLipSync::UI::OdysseyMenuItem(command);item->Click+=gcnew EventHandler(this,&AnimationGraphControl::TrackAction);trackMenu->Items->Add(item);}trackTree_->ContextMenuStrip=trackMenu;
        trackSpacer_=gcnew UI::OdysseyPanel();trackSpacer_->Dock=DockStyle::Top;trackSpacer_->Height=0;trackPanel->Controls->Add(trackSpacer_);channelHost_->Layout+=gcnew LayoutEventHandler(this,&AnimationGraphControl::TrackLayout);
        search_=gcnew OdysseyLipSync::UI::OdysseyTextBox();search_->Dock=DockStyle::Top;search_->Height=24;search_->BackColor=UI::OdysseyThemeManager::Palette->Secondary;search_->ForeColor=UI::OdysseyThemeManager::Palette->Text;search_->AccessibleName="Search animation tracks";search_->TextChanged+=gcnew EventHandler(this,&AnimationGraphControl::FilterTracks);trackPanel->Controls->Add(search_);
        auto trackTitle=gcnew Label();trackHeading_=trackTitle;trackTitle->Text="Animation tracks";trackTitle->Dock=DockStyle::Top;trackTitle->Height=22;trackTitle->ForeColor=UI::OdysseyThemeManager::Palette->Muted;trackPanel->Controls->Add(trackTitle);
        auto bar=gcnew OdysseyLipSync::UI::OdysseyToolBar();mainBar_=bar;bar->BackColor=UI::OdysseyThemeManager::Palette->Header;bar->ForeColor=UI::OdysseyThemeManager::Palette->Text;bar->Renderer=gcnew UI::OdysseyFlatRenderer();bar->Dock=DockStyle::None;bar->AutoSize=false;bar->GripStyle=ToolStripGripStyle::Hidden;
        dope_=gcnew OdysseyLipSync::UI::OdysseyToolbarButton("Dope sheet");dope_->CheckOnClick=true;dope_->CheckedChanged+=gcnew EventHandler(this,&AnimationGraphControl::ViewChanged);bar->Items->Add(dope_);
        overlay_=gcnew OdysseyLipSync::UI::OdysseyToolbarButton("Overlay");overlay_->CheckOnClick=true;overlay_->ToolTipText="Show filtered source tracks together in their track colors.";overlay_->CheckedChanged+=gcnew EventHandler(this,&AnimationGraphControl::ViewChanged);bar->Items->Add(overlay_);
        auto fit=gcnew OdysseyLipSync::UI::OdysseyToolbarButton("Fit");fit->Click+=gcnew EventHandler(this,&AnimationGraphControl::FitTimeline);bar->Items->Add(fit);
        auto fitSelected=gcnew OdysseyLipSync::UI::OdysseyToolbarButton("Fit selected");fitSelected->Click+=gcnew EventHandler(this,&AnimationGraphControl::FitSelected);bar->Items->Add(fitSelected);
        auto detail=gcnew OdysseyLipSync::UI::OdysseyToolbarButton("8 seconds");detail->Tag="detail";detail->Click+=gcnew EventHandler(this,&AnimationGraphControl::FitTimeline);bar->Items->Add(detail);
        follow_=gcnew OdysseyLipSync::UI::OdysseyToolbarButton("Follow");follow_->CheckOnClick=true;follow_->Checked=true;bar->Items->Add(follow_);
        boxTool_=gcnew OdysseyLipSync::UI::OdysseyToolbarButton("Box select");boxTool_->CheckOnClick=true;boxTool_->ToolTipText="Drag a box around keys. Shift adds to the selection.";bar->Items->Add(boxTool_);
        snap_=gcnew OdysseyLipSync::UI::OdysseyToolbarButton("Snap frames");snap_->CheckOnClick=true;snap_->Checked=true;bar->Items->Add(snap_);
        timeSnap_=gcnew OdysseyLipSync::UI::OdysseyToolbarButton("Snap 0.1s");timeSnap_->CheckOnClick=true;bar->Items->Add(timeSnap_);
        mode_=gcnew OdysseyLipSync::UI::OdysseyToolbarComboBox();mode_->DropDownStyle=ComboBoxStyle::DropDownList;mode_->AutoSize=false;mode_->Width=115;mode_->ToolTipText="Keyframe interpolation";mode_->ComboBox->AccessibleName="Keyframe interpolation";
        for each(String^ name in Enum::GetNames(FacialInterpolation::typeid))mode_->Items->Add(name);
        mode_->SelectedIndexChanged+=gcnew EventHandler(this,&AnimationGraphControl::ChangeMode);bar->Items->Add(mode_);
        auto properties=gcnew OdysseyLipSync::UI::OdysseyToolbarButton("Key values...");properties->Click+=gcnew EventHandler(this,&AnimationGraphControl::EditKey);bar->Items->Add(properties);for each(ToolStripItem^ item in bar->Items){auto b=dynamic_cast<ToolStripButton^>(item);if(b==nullptr||b==dope_||b==overlay_)continue;b->ToolTipText=b->Text;b->Image=UI::OdysseyIconRegistry::Get(b->Text,16);b->DisplayStyle=ToolStripItemDisplayStyle::Text;b->AutoSize=true;}Controls->Add(bar);
        auto activeRange=gcnew UI::OdysseyToolbarButton("Active range");activeRange->Click+=gcnew EventHandler(this,&AnimationGraphControl::FitActiveRange);bar->Items->Add(activeRange);
        for each(String^ name in gcnew array<String^>{"Previous key","Next key"}){auto step=gcnew UI::OdysseyToolbarButton(name);step->Tag=name;step->Click+=gcnew EventHandler(this,&AnimationGraphControl::KeyStep);bar->Items->Add(step);}
        auto values=gcnew OdysseyLipSync::UI::OdysseyToolBar();valuesBar_=values;values->AutoSize=false;values->BackColor=bar->BackColor;values->Renderer=gcnew UI::OdysseyFlatRenderer();values->ForeColor=UI::OdysseyThemeManager::Palette->Text;values->GripStyle=ToolStripGripStyle::Hidden;values->Dock=DockStyle::None;values->Anchor=AnchorStyles::Top|AnchorStyles::Left;
        values->Items->Add("Time (s)");timeBox_=gcnew OdysseyLipSync::UI::OdysseyToolbarTextBox();timeBox_->AutoSize=false;timeBox_->Width=75;timeBox_->TextBox->AccessibleName="Keyframe time in seconds";timeBox_->KeyDown+=gcnew KeyEventHandler(this,&AnimationGraphControl::NumericKey);values->Items->Add(timeBox_);values->Items->Add("Value");valueBox_=gcnew OdysseyLipSync::UI::OdysseyToolbarTextBox();valueBox_->AutoSize=false;valueBox_->Width=60;valueBox_->TextBox->AccessibleName="Keyframe value";valueBox_->KeyDown+=gcnew KeyEventHandler(this,&AnimationGraphControl::NumericKey);values->Items->Add(valueBox_);
        for each(String^ name in gcnew array<String^>{"Auto tangents","Flat tangents","Linear"}){auto b=gcnew OdysseyLipSync::UI::OdysseyToolbarButton(name);b->Tag=name;b->ToolTipText=name;b->DisplayStyle=ToolStripItemDisplayStyle::Text;b->AutoSize=true;b->Click+=gcnew EventHandler(this,&AnimationGraphControl::Tangent);values->Items->Add(b);}Controls->Add(values);
        sampler_=gcnew BackgroundWorker();sampler_->DoWork+=gcnew DoWorkEventHandler(this,&AnimationGraphControl::Sample);sampler_->RunWorkerCompleted+=gcnew RunWorkerCompletedEventHandler(this,&AnimationGraphControl::Sampled);sampleTimer_=gcnew System::Windows::Forms::Timer();sampleTimer_->Interval=16;sampleTimer_->Tick+=gcnew EventHandler(this,&AnimationGraphControl::StartSampling);

        menu_=gcnew OdysseyLipSync::UI::OdysseyContextMenu();auto interpolation=gcnew OdysseyLipSync::UI::OdysseyMenuItem("Interpolation");
        for each(String^ name in Enum::GetNames(FacialInterpolation::typeid)){auto item=gcnew OdysseyLipSync::UI::OdysseyMenuItem(name);item->Tag=Enum::Parse(FacialInterpolation::typeid,name);item->Click+=gcnew EventHandler(this,&AnimationGraphControl::ChangeMode);interpolation->DropDownItems->Add(item);}menu_->Items->Add(interpolation);
        menu_->Items->Add("Key values / Bezier handles...",nullptr,gcnew EventHandler(this,&AnimationGraphControl::EditKey));
        menu_->Items->Add("Select all keys",nullptr,gcnew EventHandler(this,&AnimationGraphControl::SelectAll));menu_->Items->Add("Delete selected keys",nullptr,gcnew EventHandler(this,&AnimationGraphControl::DeleteSelection));
        UI::OdysseyControlSettings::Changed+=gcnew EventHandler(this,&AnimationGraphControl::ControlMetricsChanged);session_->TimelineSettingsChanged+=gcnew EventHandler(this,&AnimationGraphControl::FitActiveRange);session_->CurvesChanged+=gcnew EventHandler(this,&AnimationGraphControl::RefreshData);session_->Changed+=gcnew EventHandler(this,&AnimationGraphControl::RefreshData);session_->PlayheadChanged+=gcnew EventHandler(this,&AnimationGraphControl::RefreshPosition);RefreshData(this,EventArgs::Empty);
    }
    void AnimationGraphControl::UseWorkspaceTabs(){if(compact_)return;compact_=true;dope_->Visible=false;overlay_->Visible=false;valuesBar_->Visible=true;trackHeading_->Visible=true;Redraw();}
    void AnimationGraphControl::OnDpiChangedAfterParent(EventArgs^ e){Control::OnDpiChangedAfterParent(e);channels_->ItemHeight=UI::OdysseyThemeManager::Scale(this,TrackHeight());PerformLayout();Redraw();}
    void AnimationGraphControl::OnLayout(LayoutEventArgs^ e)
    {
        Control::OnLayout(e);
        if(arrangingChrome_||mainBar_==nullptr||valuesBar_==nullptr)return;
        arrangingChrome_=true;
        try
        {
            auto preferences=UI::OdysseyControlSettings::Current;int inset=UI::OdysseyThemeManager::Scale(this,preferences->CommandPadding),gap=UI::OdysseyThemeManager::Scale(this,preferences->ContentInset);
            auto padding=System::Windows::Forms::Padding(inset);
            if(mainBar_->Padding!=padding)mainBar_->Padding=padding;
            if(valuesBar_->Padding!=padding)valuesBar_->Padding=padding;
            auto minimum=Drawing::Size(0,UI::OdysseyThemeManager::Scale(this,preferences->CommandRowHeight));
            if(mainBar_->MinimumSize!=minimum)mainBar_->MinimumSize=minimum;
            if(valuesBar_->MinimumSize!=minimum)valuesBar_->MinimumSize=minimum;
            auto contentPadding=System::Windows::Forms::Padding(0,inset,0,0);
            if(Padding!=contentPadding)Padding=contentPadding;
            int mainHeight=Math::Max(minimum.Height,mainBar_->GetPreferredSize(Drawing::Size(ClientSize.Width,0)).Height);
            auto mainBounds=Rectangle(0,inset,ClientSize.Width,mainHeight);if(mainBar_->Bounds!=mainBounds)mainBar_->Bounds=mainBounds;
            auto trackBounds=Rectangle(0,mainBar_->Bottom,Math::Min(ClientSize.Width,UI::OdysseyThemeManager::Scale(this,190)),Math::Max(0,ClientSize.Height-mainBar_->Bottom));
            if(channelHost_->Parent!=nullptr&&channelHost_->Parent->Bounds!=trackBounds)channelHost_->Parent->Bounds=trackBounds;
            int left=Math::Min(ClientSize.Width,UI::OdysseyThemeManager::Scale(this,195));
            int width=Math::Max(0,ClientSize.Width-left);
            int height=Math::Max(minimum.Height,valuesBar_->GetPreferredSize(Drawing::Size(width,0)).Height);
            auto bounds=Rectangle(left,mainBar_->Bottom+gap,width,height);
            if(valuesBar_->Bounds!=bounds){valuesBar_->Bounds=bounds;Redraw();}
            if(trackSpacer_!=nullptr&&channelHost_->Parent!=nullptr)
            {
                auto host=UI::OdysseyScrollHost::Find(channels_);
                int border=host==nullptr?0:host->ViewportBounds.Top;
                int spacer=Math::Max(0,UI::OdysseyThemeManager::Scale(this,PlotTop())-channelHost_->Parent->Top-trackHeading_->Height-search_->Height-border);
                if(trackSpacer_->Height!=spacer)trackSpacer_->Height=spacer;
            }
        }
        finally{arrangingChrome_=false;}
    }
    int AnimationGraphControl::TrackHeight(){return UI::OdysseyControlSettings::Current->RowHeight;}
    void AnimationGraphControl::ControlMetricsChanged(Object^,EventArgs^){if(closing_)return;UI::OdysseyControlSettings::ApplyMetrics(this);PerformLayout();Redraw();}
    void AnimationGraphControl::TrackLayout(Object^,LayoutEventArgs^){if(!arrangingChrome_&&IsHandleCreated)PerformLayout();}
    void AnimationGraphControl::SetView(bool dope,bool overlay,String^ filter){master_=false;dope_->Checked=dope;overlay_->Checked=overlay;search_->Text=filter;Redraw();}
    AnimationGraphControl::~AnimationGraphControl(){UI::OdysseyControlSettings::Changed-=gcnew EventHandler(this,&AnimationGraphControl::ControlMetricsChanged);session_->TimelineSettingsChanged-=gcnew EventHandler(this,&AnimationGraphControl::FitActiveRange);closing_=true;samples_=nullptr;before_=nullptr;if(!sampler_->IsBusy)delete sampler_;sampleTimer_->Stop();delete sampleTimer_;session_->CurvesChanged-=gcnew EventHandler(this,&AnimationGraphControl::RefreshData);session_->Changed-=gcnew EventHandler(this,&AnimationGraphControl::RefreshData);session_->PlayheadChanged-=gcnew EventHandler(this,&AnimationGraphControl::RefreshPosition);delete plot_;delete menu_;}
    int AnimationGraphControl::PlotWidth(){return Math::Max(1,CanvasWidth()-200);}
    void AnimationGraphControl::Redraw(){translatedSamples_=false;dirtyPlot_=true;++sampleVersion_;if(sampleTimer_!=nullptr&&!closing_)sampleTimer_->Start();Invalidate();}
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
            int left=UI::OdysseyThemeManager::Scale(this,195),top=UI::OdysseyThemeManager::Scale(this,PlotTop());
            Invalidate(Rectangle(left,top,Math::Max(0,Width-left),Math::Max(0,Height-top)));
        }
    }
    void AnimationGraphControl::FilterTracks(Object^,EventArgs^){if(dragging_)Commit();auto signature=gcnew System::Text::StringBuilder(search_->Text);if(session_->Animation!=nullptr)for each(auto c in session_->Animation->Curves)signature->Append(c->Channel)->Append(c->Visible)->Append(c->Locked)->Append(c->Manual);String^ key=signature->ToString();if(key==trackSignature_){UpdateMode();Redraw();return;}trackSignature_=key;listing_=true;channels_->BeginUpdate();trackTree_->BeginUpdate();auto expanded=gcnew HashSet<String^>();for each(TreeNode^ node in trackTree_->Nodes)if(node->IsExpanded)expanded->Add(node->Text);bool first=trackTree_->Nodes->Count==0;trackTree_->Nodes->Clear();auto master=trackTree_->Nodes->Add("Master — all curves");master->Tag=-1;master->Checked=true;auto categories=gcnew Dictionary<String^,TreeNode^>();channels_->Items->Clear();channelIds_->Clear();auto a=session_->Animation;if(a!=nullptr)for(int i=0;i<a->Curves->Count;++i){auto c=a->Curves[i];if(c->Channel->IndexOf(search_->Text,StringComparison::OrdinalIgnoreCase)<0)continue;String^ lower=c->Channel->ToLowerInvariant();String^ category=lower->StartsWith("ctrl_")?"FDS controls":lower->Contains("jaw")?"Jaw":lower->Contains("tongue")?"Tongue":lower->Contains("corner")?"Mouth corners":lower->Contains("brow")?"Eyebrows":lower->Contains("eye")||lower->Contains("lid")?"Eyes":lower->Contains("cheek")?"Cheeks":lower->Contains("lip")||lower->Contains("mouth")?"Lips":"Facial expressions";if(!categories->ContainsKey(category)){auto root=trackTree_->Nodes->Add(category);categories->Add(category,root);}auto leaf=categories[category]->Nodes->Add(c->Channel->Replace("CTRL_expressions_","FDS: ")+(c->Locked?" [locked]":""));leaf->Tag=i;leaf->Checked=c->Visible;leaf->ForeColor=TrackColor(i);if(i==curve_&&!master_)trackTree_->SelectedNode=leaf;channelIds_->Add(i);channels_->Items->Add(c->Channel->Replace("CTRL_expressions_","FDS: ")+(c->Locked?" [L]":c->Manual?" *":""));}int found=channelIds_->IndexOf(curve_);if(found>=0)channels_->SelectedIndex=found;else if(channelIds_->Count>0){channels_->SelectedIndex=0;ActivateTrack(channelIds_[0]);}channels_->EndUpdate();for each(TreeNode^ node in trackTree_->Nodes){bool all=true;for each(TreeNode^ child in node->Nodes)all=all&&child->Checked;node->Checked=all;if(first||expanded->Contains(node->Text)||search_->Text->Length>0)node->Expand();}if(master_)trackTree_->SelectedNode=master;trackTree_->EndUpdate();listing_=false;UpdateMode();Redraw();}
    void AnimationGraphControl::ViewChanged(Object^,EventArgs^){Commit();channelHost_->Visible=dope_->Checked;trackTreeHost_->Visible=!dope_->Checked;if(dope_->Checked)channelHost_->BringToFront();else trackTreeHost_->BringToFront();Redraw();}
    int AnimationGraphControl::DopeTrackAt(int y){int row=channels_->TopIndex+(y-PlotTop())/TrackHeight();return row>=0&&row<channelIds_->Count?channelIds_[row]:-1;}
    PointF AnimationGraphControl::TrackKeyPoint(int track,FacialKey^ key){PointF p=KeyPoint(key);if(dope_->Checked)p.Y=static_cast<float>(PlotTop()+TrackHeight()/2.0+(channelIds_->IndexOf(track)-channels_->TopIndex)*TrackHeight());return p;}
    Application::CurveEditState^ AnimationGraphControl::BeginSelectionEdit(){auto indices=gcnew List<int>();for each(auto pair in group_)if(pair.Value->Count>0&&!session_->Animation->Curves[pair.Key]->Locked)indices->Add(pair.Key);return session_->BeginCurveEdit(indices->ToArray());}
    void AnimationGraphControl::CaptureOrigins(){groupOrigins_->Clear();for each(auto pair in group_)if(!session_->Animation->Curves[pair.Key]->Locked){auto times=gcnew Dictionary<int,Tuple<double,double>^>();for each(int i in pair.Value){auto k=session_->Animation->Curves[pair.Key]->Keys[i];times->Add(i,gcnew Tuple<double,double>(k->Time,k->Value));}groupOrigins_->Add(pair.Key,times);}}
    void AnimationGraphControl::FitActiveRange(Object^,EventArgs^){offset_=session_->RangeStart;zoom_=Math::Max(1.0,session_->Duration/Math::Max(.001,session_->RangeEnd-session_->RangeStart));follow_->Checked=false;Redraw();}
    void AnimationGraphControl::KeyStep(Object^ sender,EventArgs^){session_->StepKey(safe_cast<String^>(safe_cast<ToolStripItem^>(sender)->Tag)=="Next key");}
    void AnimationGraphControl::FitTimeline(Object^ sender,EventArgs^){auto button=dynamic_cast<ToolStripButton^>(sender);zoom_=button!=nullptr&&button->Tag!=nullptr?Math::Max(1.0,session_->Duration/8.0):1;vertical_=1;valueOffset_=0;offset_=Math::Max(0.0,Math::Min(session_->Position,session_->Duration-session_->Duration/zoom_));Redraw();}
    void AnimationGraphControl::TrackSelected(Object^,TreeViewEventArgs^ e){if(listing_||e->Node->Tag==nullptr)return;int index=safe_cast<int>(e->Node->Tag);bool wasMaster=master_;master_=index<0;if(master_){ClearSelection();dope_->Checked=false;UpdateMode();Redraw();}else{channels_->SelectedIndex=channelIds_->IndexOf(index);if(wasMaster){ActivateTrack(index);UpdateMode();}Redraw();}}
    void AnimationGraphControl::TrackChecked(Object^,TreeViewEventArgs^ e){if(listing_)return;if(e->Node->Tag!=nullptr&&safe_cast<int>(e->Node->Tag)<0){listing_=true;e->Node->Checked=true;listing_=false;return;}auto indices=gcnew List<int>();if(e->Node->Tag!=nullptr)indices->Add(safe_cast<int>(e->Node->Tag));else for each(TreeNode^ child in e->Node->Nodes)if(child->Tag!=nullptr)indices->Add(safe_cast<int>(child->Tag));auto edit=session_->BeginCurveEdit(indices->ToArray());for each(int index in indices)session_->Animation->Curves[index]->Visible=e->Node->Checked;session_->CommitCurveEdit(edit);}
    void AnimationGraphControl::TrackAction(Object^ sender,EventArgs^){if(master_)return;if(CurrentCurve()==nullptr)return;String^ command=safe_cast<ToolStripItem^>(sender)->Text;auto indices=gcnew List<int>();if(command=="Toggle lock")indices->Add(curve_);else for(int i=0;i<session_->Animation->Curves->Count;++i)indices->Add(i);auto edit=session_->BeginCurveEdit(indices->ToArray());for each(int i in indices){auto curve=session_->Animation->Curves[i];if(command=="Toggle lock")curve->Locked=!curve->Locked;else curve->Visible=command=="Show all channels"||i==curve_;}session_->CommitCurveEdit(edit);}
    void AnimationGraphControl::FitSelected(Object^,EventArgs^){if(master_){FitTimeline(nullptr,EventArgs::Empty);return;}auto c=CurrentCurve();if(c==nullptr)return;double start=session_->Duration,end=0,maxValue=.1;bool any=false;for each(auto pair in group_)for each(int i in pair.Value){auto k=session_->Animation->Curves[pair.Key]->Keys[i];start=Math::Min(start,k->Time);end=Math::Max(end,k->Time);maxValue=Math::Max(maxValue,k->Value);any=true;}if(!any)for each(auto k in c->Keys){start=Math::Min(start,k->Time);end=Math::Max(end,k->Time);maxValue=Math::Max(maxValue,k->Value);any=true;}if(!any)return;double span=Math::Max(.1,(end-start)*1.15);zoom_=Math::Max(1.0,Math::Min(256.0,session_->Duration/span));offset_=Math::Max(0.0,Math::Min(session_->Duration-session_->Duration/zoom_,start-span*.075));vertical_=Math::Min(8.0,.9/maxValue);valueOffset_=0;follow_->Checked=false;Redraw();}
    void AnimationGraphControl::RefreshData(Object^,EventArgs^)
    {
        if(CurrentCurve()!=displayedCurve_)ClearSelection();dragging_=boxing_=false;Capture=false;auto a=session_->Animation;
        if(a!=nullptr){curve_=Math::Max(0,Math::Min(curve_,a->Curves->Count-1));if(animationId_!=a->DialogueId){animationId_=a->DialogueId;zoom_=Math::Max(1.0,session_->Duration/8);offset_=0;valueOffset_=0;}}
        ActivateTrack(curve_);FilterTracks(nullptr,EventArgs::Empty);displayedCurve_=CurrentCurve();UpdateMode();Redraw();
    }

    void AnimationGraphControl::RefreshPosition(Object^,EventArgs^)
    {
        if(!Visible||session_->VisualUpdatesSuspended)return;
        if(follow_->Checked&&!dragging_&&!boxing_&&!scrubbing_&&!panning_){double span=session_->Duration/zoom_;if(session_->Position<offset_||session_->Position>offset_+span*.9){double next=Math::Max(0.0,Math::Min(session_->Duration-span,session_->Position-span*.15));if(next!=offset_){offset_=next;Redraw();}}}
        float x=static_cast<float>((195+(session_->Position-offset_)*PlotWidth()*zoom_/session_->Duration)*DeviceDpi/96.0);
        if(dirtyPlot_||plot_==nullptr||plot_->Size!=ClientSize)Invalidate();
        else
        {
            int left=Math::Max(0,static_cast<int>(Math::Floor(Math::Min(paintedPlayhead_,x)))-3);
            int right=Math::Min(Width,static_cast<int>(Math::Ceiling(Math::Max(paintedPlayhead_,x)))+4);
            if(right>left)Invalidate(Rectangle(left,0,right-left,Height));
        }
        if(!session_->IsPlaying&&IsHandleCreated)Update();
    }
    FacialCurve^ AnimationGraphControl::CurrentCurve(){return session_->Animation!=nullptr&&curve_>=0&&curve_<session_->Animation->Curves->Count?session_->Animation->Curves[curve_]:nullptr;}
    double AnimationGraphControl::TimeAt(int x){double t=Math::Max(0.0,Math::Min(session_->Duration,offset_+(x-195)*session_->Duration/(PlotWidth()*zoom_)));return timeSnap_->Checked?Math::Round(t*10)/10:snap_->Checked?Math::Round(t*session_->Project->FramesPerSecond)/session_->Project->FramesPerSecond:t;}
    double AnimationGraphControl::ValueAt(int y){return Math::Max(0.0,Math::Min(1.0,valueOffset_+(CanvasHeight()-25.0-y)/(Math::Max(1,CanvasHeight()-PlotTop()-25)*vertical_)));}
    PointF AnimationGraphControl::KeyPoint(FacialKey^ key){return PointF(static_cast<float>(195+(key->Time-offset_)*PlotWidth()*zoom_/session_->Duration),static_cast<float>(CanvasHeight()-25-(key->Value-valueOffset_)*Math::Max(1,CanvasHeight()-PlotTop()-25)*vertical_));}
    PointF AnimationGraphControl::HandlePoint(int direction)
    {
        auto c=CurrentCurve();auto k=c->Keys[key_];double span=direction<0?(key_>0?k->Time-c->Keys[key_-1]->Time:0):(key_+1<c->Keys->Count?c->Keys[key_+1]->Time-k->Time:0);
        double dt=span*(direction<0?-k->InWeight:k->OutWeight);auto temporary=gcnew FacialKey();temporary->Time=k->Time+dt;temporary->Value=k->Value+dt*(direction<0?k->InTangent:k->OutTangent);return KeyPoint(temporary);
    }
    int AnimationGraphControl::HitKey(Point p){auto c=CurrentCurve();if(c==nullptr||!c->Visible)return -1;int hit=-1;double best=100;for(int i=FirstKey(c,offset_+(p.X-205)*session_->Duration/(PlotWidth()*zoom_));i<c->Keys->Count;++i){PointF k=TrackKeyPoint(curve_,c->Keys[i]);if(k.X>p.X+10)break;double dx=k.X-p.X,dy=k.Y-p.Y,d=dx*dx+dy*dy;if(d<best){hit=i;best=d;}}return hit;}
    int AnimationGraphControl::FirstKey(FacialCurve^ curve,double time){int low=0,high=curve->Keys->Count;while(low<high){int mid=low+(high-low)/2;if(curve->Keys[mid]->Time<time)low=mid+1;else high=mid;}return low;}
    void AnimationGraphControl::DrawTrackKeys(Graphics^ g,int track,FacialCurve^ curve,Brush^ brush)
    {
        float lastX=-100,lastY=-100;for(int j=FirstKey(curve,offset_);j<curve->Keys->Count;++j){PointF p=TrackKeyPoint(track,curve->Keys[j]);if(p.X>CanvasWidth())break;bool selected=group_->ContainsKey(track)&&group_[track]->Contains(j);if(!selected&&Math::Abs(p.X-lastX)<2&&Math::Abs(p.Y-lastY)<2)continue;DrawKey(g,curve->Keys[j],p,selected,brush);lastX=p.X;lastY=p.Y;}
    }
    void AnimationGraphControl::DrawKey(Graphics^ g,FacialKey^ key,PointF p,bool selected,Brush^ brush)
    {
        float r=3.0f;Brush^ fill=brush;
        if(key->Interpolation==FacialInterpolation::Bezier||key->Interpolation==FacialInterpolation::Cubic||key->Interpolation==FacialInterpolation::AutoClamped)g->FillEllipse(fill,p.X-r,p.Y-r,2*r,2*r);
        else if(key->Interpolation==FacialInterpolation::Constant)g->FillRectangle(fill,p.X-r,p.Y-r,2*r,2*r);
        else {array<PointF>^ points=key->Interpolation==FacialInterpolation::Linear?gcnew array<PointF>{PointF(p.X,p.Y-r),PointF(p.X+r,p.Y),PointF(p.X,p.Y+r),PointF(p.X-r,p.Y)}:gcnew array<PointF>{PointF(p.X-r,p.Y-r),PointF(p.X+r,p.Y-r),PointF(p.X,p.Y),PointF(p.X+r,p.Y+r),PointF(p.X-r,p.Y+r),PointF(p.X,p.Y)};g->FillPolygon(fill,points);}
        if(selected)g->DrawEllipse(UI::OdysseyDrawing::Pen(AnimationPlotColors::Text),p.X-7,p.Y-7,14.0f,14.0f);
    }
    void AnimationGraphControl::DrawPlot(Graphics^ g)
    {
        g->Clear(AnimationPlotColors::Background);g->SmoothingMode=System::Drawing::Drawing2D::SmoothingMode::AntiAlias;

        auto c=CurrentCurve();if(c==nullptr){g->DrawString("Create animation to edit its source curves.",Font,UI::OdysseyDrawing::Brush(AnimationPlotColors::Text),200.0f,static_cast<float>(PlotTop()-20));return;}
        g->DrawString(master_?"MASTER • all source and FDS curves":(dope_->Checked?"DOPE SHEET  •  drag across rows to select keys  |  ":"CURVES  •  ")+c->Channel+(c->Locked?" [locked]":c->Manual?" (edited)":"")+"   "+selected_->Count.ToString()+" selected",Font,UI::OdysseyDrawing::Brush(AnimationPlotColors::Primary),195.0f,static_cast<float>(PlotTop()-20));
        float gh=static_cast<float>(Math::Max(1,CanvasHeight()-PlotTop()-25)*vertical_);double scale=PlotWidth()*zoom_/session_->Duration;
        for(int i=0;i<=32;++i){float x=195+i*PlotWidth()/32.0f;g->DrawLine(UI::OdysseyDrawing::Pen(Color::FromArgb(90,AnimationPlotColors::Grid)),x,static_cast<float>(PlotTop()),x,static_cast<float>(CanvasHeight()-25));}
        for(int i=0;i<=8;++i){float x=195+i*PlotWidth()/8.0f;g->DrawLine(UI::OdysseyDrawing::Pen(AnimationPlotColors::Grid),x,static_cast<float>(PlotTop()),x,static_cast<float>(CanvasHeight()-25));g->DrawString(session_->FormatTime(offset_+i*session_->Duration/zoom_/8),Font,UI::OdysseyDrawing::Brush(AnimationPlotColors::Text),x,static_cast<float>(CanvasHeight()-22));}
        if(!dope_->Checked)for(int i=0;i<=4;++i){float y=CanvasHeight()-25-static_cast<float>(i*.25-valueOffset_)*gh;if(y>=PlotTop()&&y<=CanvasHeight()-25){g->DrawLine(UI::OdysseyDrawing::Pen(AnimationPlotColors::Grid),195.0f,y,static_cast<float>(CanvasWidth()),y);g->DrawString((i*.25).ToString("F2"),Font,UI::OdysseyDrawing::Brush(AnimationPlotColors::Text),196.0f,i==0?y-14:y);}}
        auto saved=g->Save();g->SetClip(Rectangle(195,PlotTop(),PlotWidth()+5,Math::Max(1,CanvasHeight()-PlotTop()-25)));
        if(dope_->Checked)
        {
            for(int row=channels_->TopIndex;row<channelIds_->Count;++row){int index=channelIds_[row];float y=static_cast<float>(PlotTop()+(row-channels_->TopIndex)*TrackHeight());if(y>CanvasHeight()-25)break;auto curve=session_->Animation->Curves[index];if((row%2)==0){auto stripe=gcnew SolidBrush(Color::FromArgb(32,AnimationPlotColors::Grid));g->FillRectangle(stripe,195.0f,y,static_cast<float>(PlotWidth()),static_cast<float>(TrackHeight()));delete stripe;}g->DrawLine(UI::OdysseyDrawing::Pen(AnimationPlotColors::Grid),195.0f,y+TrackHeight(),static_cast<float>(CanvasWidth()),y+TrackHeight());if(!curve->Visible)continue;auto brush=gcnew SolidBrush(TrackColor(index));DrawTrackKeys(g,index,curve,brush);delete brush;}
        }
        else
        {
            if(samples_!=nullptr&&(displayVersion_==sampleVersion_||translatedSamples_))for each(auto pair in samples_){if(!master_&&pair.Key==curve_&&pair.Value->Length>1){auto fill=gcnew array<PointF>(pair.Value->Length+2);Array::Copy(pair.Value,fill,pair.Value->Length);fill[fill->Length-2]=PointF(pair.Value[pair.Value->Length-1].X,static_cast<float>(CanvasHeight()-25+valueOffset_*gh));fill[fill->Length-1]=PointF(pair.Value[0].X,static_cast<float>(CanvasHeight()-25+valueOffset_*gh));g->FillPolygon(UI::OdysseyDrawing::Brush(Color::FromArgb(36,TrackColor(pair.Key))),fill);}auto pen=gcnew Pen(TrackColor(pair.Key),pair.Key==curve_?2.0f:1.0f);g->DrawLines(pen,pair.Value);delete pen;}
            if(!master_&&c->Visible){auto brush=gcnew SolidBrush(TrackColor(curve_));DrawTrackKeys(g,curve_,c,brush);delete brush;
                if(key_>=0&&key_<c->Keys->Count&&(c->Keys[key_]->Interpolation==FacialInterpolation::Bezier||c->Keys[key_]->Interpolation==FacialInterpolation::Cubic))for(int dir=-1;dir<=1;dir+=2){PointF h=HandlePoint(dir),k=KeyPoint(c->Keys[key_]);g->DrawLine(UI::OdysseyDrawing::Pen(AnimationPlotColors::Primary),k,h);g->FillEllipse(UI::OdysseyDrawing::Brush(AnimationPlotColors::Primary),h.X-4,h.Y-4,8.0f,8.0f);}}
        }
        g->Restore(saved);
        if(session_->SelectedLine!=nullptr)for each(auto marker in session_->SelectedLine->Markers){float x=static_cast<float>(195+(marker->Time-offset_)*scale);if(x>=195&&x<CanvasWidth()){g->DrawLine(UI::OdysseyDrawing::Pen(AnimationPlotColors::Primary),x,static_cast<float>(PlotTop()),x,static_cast<float>(CanvasHeight()-25));g->DrawString(marker->Name,Font,UI::OdysseyDrawing::Brush(AnimationPlotColors::Primary),x+3,static_cast<float>(PlotTop()));}}
    }
    void AnimationGraphControl::OnPaint(PaintEventArgs^ e)
    {
        if(themeRevision_!=UI::OdysseyThemeManager::Revision){themeRevision_=UI::OdysseyThemeManager::Revision;dirtyPlot_=true;}
        Control::OnPaint(e);if(CanvasWidth()<=0||CanvasHeight()<=0)return;
        if(plot_==nullptr||plot_->Size!=ClientSize){delete plot_;plot_=gcnew Bitmap(Width,Height);Redraw();}
        if(dope_->Checked&&plottedTop_!=channels_->TopIndex){plottedTop_=channels_->TopIndex;dirtyPlot_=true;}
        if(dirtyPlot_){auto g=Graphics::FromImage(plot_);try{g->ScaleTransform(DeviceDpi/96.0f,DeviceDpi/96.0f);DrawPlot(g);dirtyPlot_=false;}finally{delete g;}}
        e->Graphics->DrawImageUnscaled(plot_,0,0);auto transform=e->Graphics->Save();e->Graphics->ScaleTransform(DeviceDpi/96.0f,DeviceDpi/96.0f);float x=static_cast<float>(195+(session_->Position-offset_)*PlotWidth()*zoom_/session_->Duration);paintedPlayhead_=x*DeviceDpi/96.0f;if(x>=195&&x<CanvasWidth())e->Graphics->DrawLine(UI::OdysseyDrawing::Pen(AnimationPlotColors::Playhead),x,static_cast<float>(PlotTop()),x,static_cast<float>(CanvasHeight()));
        if(boxing_){auto brush=gcnew SolidBrush(Color::FromArgb(40,AnimationPlotColors::Primary));e->Graphics->FillRectangle(brush,box_);delete brush;e->Graphics->DrawRectangle(UI::OdysseyDrawing::Pen(AnimationPlotColors::Primary),box_);}e->Graphics->Restore(transform);
    }
    void AnimationGraphControl::OnMouseDown(MouseEventArgs^ e)
    {
        Control::OnMouseDown(e);e=LogicalMouse(e);Focus();if(e->Button==System::Windows::Forms::MouseButtons::Middle&&(ModifierKeys&Keys::Control)==Keys::Control){FitTimeline(nullptr,EventArgs::Empty);return;}
        if(e->X<195||e->Y<PlotTop())return;
        if(e->Button==System::Windows::Forms::MouseButtons::Middle){Commit();boxing_=false;panning_=true;panStart_=e->Location;panOffset_=offset_;panValueOffset_=valueOffset_;panTop_=channels_->TopIndex;follow_->Checked=false;Cursor=Cursors::SizeAll;Capture=true;return;}
        if(panning_)return;if(master_){if(e->Button==System::Windows::Forms::MouseButtons::Left){scrubbing_=true;Capture=true;session_->Seek(TimeAt(e->X));}return;}auto c=CurrentCurve();if(c==nullptr)return;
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
        else if(boxTool_->Checked||(ModifierKeys&Keys::Shift)==Keys::Shift){if((ModifierKeys&Keys::Shift)!=Keys::Shift){ClearSelection();ActivateTrack(curve_);}boxing_=true;boxStart_=e->Location;box_=Rectangle(e->X,e->Y,0,0);Capture=true;}
        else{ClearSelection();ActivateTrack(curve_);scrubbing_=true;Capture=true;session_->Seek(TimeAt(e->X));}UpdateMode();Redraw();
    }
    void AnimationGraphControl::OnMouseMove(MouseEventArgs^ e)
    {
        Control::OnMouseMove(e);e=LogicalMouse(e);
        if(panning_)
        {
            double oldOffset=offset_,oldValue=valueOffset_;
            offset_=Math::Max(0.0,Math::Min(session_->Duration-session_->Duration/zoom_,panOffset_-(e->X-panStart_.X)*session_->Duration/(PlotWidth()*zoom_)));
            if(dope_->Checked){if(channelIds_->Count>0)channels_->TopIndex=Math::Max(0,Math::Min(channelIds_->Count-1,panTop_-(e->Y-panStart_.Y)/TrackHeight()));}
            else valueOffset_=panValueOffset_+(e->Y-panStart_.Y)/(Math::Max(1,CanvasHeight()-PlotTop()-25)*vertical_);
            // Keep cached curves attached to the pointer while the new visible range samples in the worker.
            bool translated=samples_!=nullptr&&(displayVersion_==sampleVersion_||translatedSamples_);
            if(translated){float dx=static_cast<float>((oldOffset-offset_)*PlotWidth()*zoom_/session_->Duration),dy=static_cast<float>((valueOffset_-oldValue)*Math::Max(1,CanvasHeight()-PlotTop()-25)*vertical_);for each(auto pair in samples_)for(int i=0;i<pair.Value->Length;++i)pair.Value[i]=PointF(pair.Value[i].X+dx,pair.Value[i].Y+dy);}
            Redraw();translatedSamples_=translated;return;
        }
        if(boxing_){box_=Rectangle(Math::Min(boxStart_.X,e->X),Math::Min(boxStart_.Y,e->Y),Math::Abs(e->X-boxStart_.X),Math::Abs(e->Y-boxStart_.Y));Invalidate();return;}if(scrubbing_){session_->Seek(TimeAt(e->X));return;}
        auto c=CurrentCurve();if(!dragging_||c==nullptr||c->Locked||key_<0)return;
        if(handle_!=0)
        {
            auto k=c->Keys[key_];double span=handle_<0?k->Time-c->Keys[key_-1]->Time:c->Keys[key_+1]->Time-k->Time;
            double raw=offset_+(e->X-195)*session_->Duration/(PlotWidth()*zoom_);double dt=handle_*Math::Max(span*.001,Math::Min(span,handle_*(raw-k->Time)));
            double value=valueOffset_+(CanvasHeight()-25.0-e->Y)/(Math::Max(1,CanvasHeight()-PlotTop()-25)*vertical_);double slope=(value-k->Value)/dt;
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
        dragging_=false;scrubbing_=false;panning_=false;Cursor=Cursors::Default;handle_=0;Capture=false;
        if(before_!=nullptr){auto selection=gcnew List<int>(selected_);int active=key_;auto before=before_;before_=nullptr;session_->CommitCurveEdit(before);auto c=CurrentCurve();if(c!=nullptr){for each(int i in selection)if(i<c->Keys->Count)selected_->Add(i);key_=active<c->Keys->Count?active:-1;}UpdateMode();Redraw();}
    }
    void AnimationGraphControl::OnMouseUp(MouseEventArgs^ e)
    {
        Control::OnMouseUp(e);e=LogicalMouse(e);if(panning_){if(e->Button==System::Windows::Forms::MouseButtons::Middle)Commit();return;}if(boxing_){auto c=CurrentCurve();if(c!=nullptr){auto indices=dope_->Checked?channelIds_:gcnew List<int>(gcnew array<int>{curve_});for each(int index in indices){auto curve=session_->Animation->Curves[index];if(!curve->Visible)continue;if(!group_->ContainsKey(index))group_->Add(index,gcnew HashSet<int>());for(int i=0;i<curve->Keys->Count;++i)if(box_.Contains(Point::Round(TrackKeyPoint(index,curve->Keys[i]))))group_[index]->Add(i);}ActivateTrack(curve_);}boxing_=false;UpdateMode();Redraw();}Commit();
    }

    void AnimationGraphControl::OnMouseCaptureChanged(EventArgs^ e){Control::OnMouseCaptureChanged(e);if(!Capture){boxing_=false;if(dragging_||scrubbing_||panning_)Commit();}}
    void AnimationGraphControl::OnMouseDoubleClick(MouseEventArgs^ e)
    {
        Control::OnMouseDoubleClick(e);if(master_)return;e=LogicalMouse(e);Commit();auto c=CurrentCurve();if(e->Button!=System::Windows::Forms::MouseButtons::Left||c==nullptr||c->Locked||e->Y<PlotTop()||e->X<195)return;
        double time=Math::Min(session_->Animation->Duration,TimeAt(e->X));int i=0;while(i<c->Keys->Count&&c->Keys[i]->Time<time)++i;if(i<c->Keys->Count&&Math::Abs(c->Keys[i]->Time-time)<1e-8)return;
        before_=session_->BeginCurveEdit(gcnew array<int>{curve_});auto k=gcnew FacialKey();k->Time=time;k->Value=dope_->Checked?c->Evaluate(time):ValueAt(e->Y);k->Interpolation=session_->Project->GenerationInterpolation;c->Keys->Insert(i,k);c->Manual=true;selected_->Clear();selected_->Add(i);key_=i;Commit();
    }
    void AnimationGraphControl::UpdateMode(){updating_=true;auto c=CurrentCurve();mode_->Enabled=c!=nullptr&&!c->Locked&&selected_->Count>0;mode_->SelectedIndex=c!=nullptr&&key_>=0&&key_<c->Keys->Count?static_cast<int>(c->Keys[key_]->Interpolation):-1;bool selected=c!=nullptr&&key_>=0&&key_<c->Keys->Count;timeBox_->Enabled=selected&&!c->Locked;valueBox_->Enabled=timeBox_->Enabled;timeBox_->Text=selected?c->Keys[key_]->Time.ToString("0.0000"):"";valueBox_->Text=selected?c->Keys[key_]->Value.ToString("0.0000"):"";updating_=false;}
    void AnimationGraphControl::ApplyMode(FacialInterpolation mode){if(CurrentCurve()==nullptr)return;before_=BeginSelectionEdit();for each(auto track in before_->Curves){auto c=session_->Animation->Curves[track.Key];for each(int i in group_[track.Key])c->SetInterpolation(i,mode);c->Manual=true;}Commit();}
    void AnimationGraphControl::ChangeMode(Object^ sender,EventArgs^){if(updating_)return;auto item=dynamic_cast<ToolStripMenuItem^>(sender);if(item!=nullptr)ApplyMode(safe_cast<FacialInterpolation>(item->Tag));else if(mode_->SelectedIndex>=0)ApplyMode(static_cast<FacialInterpolation>(mode_->SelectedIndex));}
    void AnimationGraphControl::CycleSelection(){auto c=CurrentCurve();if(c!=nullptr&&key_>=0)ApplyMode(static_cast<FacialInterpolation>((static_cast<int>(c->Keys[key_]->Interpolation)+1)%Enum::GetValues(FacialInterpolation::typeid)->Length));}
    void AnimationGraphControl::SelectAll(Object^,EventArgs^){if(master_)return;auto c=CurrentCurve();ClearSelection();ActivateTrack(curve_);if(c!=nullptr)for(int i=0;i<c->Keys->Count;++i)selected_->Add(i);key_=selected_->Count>0?0:-1;UpdateMode();Redraw();}
    void AnimationGraphControl::DeleteSelection(Object^,EventArgs^){if(master_)return;if(CurrentCurve()==nullptr)return;before_=BeginSelectionEdit();for each(auto track in before_->Curves){auto c=session_->Animation->Curves[track.Key];for(int i=c->Keys->Count-1;i>=0;--i)if(group_[track.Key]->Contains(i))c->Keys->RemoveAt(i);c->Manual=true;}ClearSelection();ActivateTrack(curve_);Commit();}
    void AnimationGraphControl::EditKey(Object^,EventArgs^)
    {
        auto c=CurrentCurve();if(c==nullptr||c->Locked||key_<0)return;auto k=c->Keys[key_];auto copy=gcnew FacialKey();copy->AutoKeyed=k->AutoKeyed;copy->Time=k->Time;copy->Value=k->Value;copy->Interpolation=k->Interpolation;copy->InTangent=k->InTangent;copy->OutTangent=k->OutTangent;copy->InWeight=k->InWeight;copy->OutWeight=k->OutWeight;
        auto dialog=gcnew Form();dialog->Text="Key values and Bezier handles";dialog->Size=Drawing::Size(400,400);dialog->StartPosition=FormStartPosition::CenterParent;auto grid=gcnew UI::OdysseyPropertyInspector();grid->Dock=DockStyle::Fill;grid->SelectedObject=copy;for each(System::ComponentModel::PropertyDescriptor^ property in System::ComponentModel::TypeDescriptor::GetProperties(copy))grid->ExpandCategory(property->Category);dialog->Controls->Add(grid);auto ok=gcnew OdysseyLipSync::UI::OdysseyButton();ok->Text="Apply";ok->Dock=DockStyle::Bottom;ok->DialogResult=DialogResult::OK;dialog->Controls->Add(ok);dialog->AcceptButton=ok;UI::OdysseyThemeManager::Apply(dialog);
        if(dialog->ShowDialog(FindForm())==DialogResult::OK){if(copy->Time<0||copy->Time>session_->Animation->Duration||(key_>0&&copy->Time<=c->Keys[key_-1]->Time)||(key_+1<c->Keys->Count&&copy->Time>=c->Keys[key_+1]->Time)||copy->Value<0||copy->Value>1||Double::IsNaN(copy->Time)||Double::IsNaN(copy->Value)||Double::IsInfinity(copy->Time)||Double::IsInfinity(copy->Value)||copy->InWeight<.001||copy->InWeight>1||copy->OutWeight<.001||copy->OutWeight>1||Double::IsNaN(copy->InWeight)||Double::IsNaN(copy->OutWeight)||Double::IsNaN(copy->InTangent)||Double::IsNaN(copy->OutTangent)||Double::IsInfinity(copy->InTangent)||Double::IsInfinity(copy->OutTangent))MessageBox::Show(dialog,"Keep time between neighbouring keys, value in 0–1, and handle weights in 0.001–1.");else{before_=session_->BeginCurveEdit(gcnew array<int>{curve_});c->Keys[key_]=copy;c->Manual=true;Commit();}}delete dialog;
    }
    bool AnimationGraphControl::IsInputKey(Keys data){return data==Keys::Delete||data==Keys::I||Control::IsInputKey(data);}
    void AnimationGraphControl::OnMouseWheel(MouseEventArgs^ e)
    {
        Control::OnMouseWheel(e);e=LogicalMouse(e);double anchor=TimeAt(e->X),factor=e->Delta>0?1.25:.8;
        if((ModifierKeys&(Keys::Control|Keys::Shift))==(Keys::Control|Keys::Shift))offset_+=(e->Delta>0?-1:1)*session_->Duration/zoom_*.1;
        else if((ModifierKeys&Keys::Control)==Keys::Control){zoom_=Math::Max(1.0,Math::Min(256.0,zoom_*factor));offset_=anchor-(e->X-195)*session_->Duration/(PlotWidth()*zoom_);}
        else if((ModifierKeys&Keys::Shift)==Keys::Shift)vertical_=Math::Max(.25,Math::Min(8.0,vertical_*factor));else offset_+=(e->Delta>0?-1:1)*session_->Duration/zoom_*.1;
        offset_=Math::Max(0.0,Math::Min(session_->Duration-session_->Duration/zoom_,offset_));Redraw();
    }
    void AnimationGraphControl::OnKeyDown(KeyEventArgs^ e)
    {
        Control::OnKeyDown(e);if(e->Control&&(e->KeyCode==Keys::Z||e->KeyCode==Keys::Y)){Commit();if(e->KeyCode==Keys::Y||e->Shift)session_->Redo();else session_->Undo();e->Handled=true;return;}if(e->KeyCode==Keys::M){Commit();session_->AddMarker();e->Handled=true;return;}
        if(e->Control&&e->KeyCode==Keys::A){SelectAll(nullptr,EventArgs::Empty);e->Handled=true;return;}
        if(e->KeyCode==Keys::Escape&&before_!=nullptr){auto before=before_;before_=nullptr;dragging_=boxing_=false;Capture=false;session_->CancelCurveEdit(before);e->Handled=true;return;}
        if(session_->Animation!=nullptr&&(e->KeyCode==Keys::PageDown||e->KeyCode==Keys::PageUp)){channels_->SelectedIndex=Math::Max(0,Math::Min(channels_->Items->Count-1,channels_->SelectedIndex+(e->KeyCode==Keys::PageDown?1:-1)));e->Handled=true;return;}
        if(master_)return;auto c=CurrentCurve();if(c==nullptr)return;if(e->KeyCode==Keys::V||e->KeyCode==Keys::L){before_=session_->BeginCurveEdit(gcnew array<int>{curve_});if(e->KeyCode==Keys::V)c->Visible=!c->Visible;else c->Locked=!c->Locked;Commit();e->Handled=true;return;}
        if(e->KeyCode==Keys::Delete){DeleteSelection(nullptr,EventArgs::Empty);e->Handled=true;}if(e->KeyCode==Keys::I){CycleSelection();e->Handled=true;}
    }
    void AnimationGraphControl::NumericKey(Object^,KeyEventArgs^ e)
    {
        if(e->KeyCode!=Keys::Enter)return;e->SuppressKeyPress=true;auto c=CurrentCurve();if(c==nullptr||c->Locked||key_<0)return;double time,value;if(!Double::TryParse(timeBox_->Text,time)||!Double::TryParse(valueBox_->Text,value)||Double::IsNaN(time)||Double::IsNaN(value)||Double::IsInfinity(time)||Double::IsInfinity(value)||time<0||time>session_->Animation->Duration||value<0||value>1||(key_>0&&time<=c->Keys[key_-1]->Time)||(key_+1<c->Keys->Count&&time>=c->Keys[key_+1]->Time)){System::Media::SystemSounds::Beep->Play();UpdateMode();return;}before_=session_->BeginCurveEdit(gcnew array<int>{curve_});c->Keys[key_]->Time=time;c->Keys[key_]->Value=value;c->Manual=true;Commit();Focus();
    }
    void AnimationGraphControl::Tangent(Object^ sender,EventArgs^)
    {
        auto item=safe_cast<ToolStripButton^>(sender);String^ command=safe_cast<String^>(item->Tag);if(command=="Linear"){ApplyMode(FacialInterpolation::Linear);return;}if(command=="Auto tangents"){ApplyMode(FacialInterpolation::AutoClamped);return;}
        if(CurrentCurve()==nullptr)return;before_=BeginSelectionEdit();for each(auto track in before_->Curves){auto c=session_->Animation->Curves[track.Key];for each(int i in group_[track.Key]){c->SetInterpolation(i,FacialInterpolation::Bezier);c->Keys[i]->OutTangent=0;c->Keys[i]->InTangent=0;if(i+1<c->Keys->Count)c->Keys[i+1]->InTangent=0;}c->Manual=true;}Commit();
    }
    void AnimationGraphControl::StartSampling(Object^,EventArgs^)
    {
        sampleTimer_->Stop();if(closing_||sampler_->IsBusy||dope_->Checked||CurrentCurve()==nullptr||displayVersion_==sampleVersion_)return;
        auto snapshot=session_->CapturePreview()->Animation;auto curves=gcnew Dictionary<int,FacialCurve^>();for(int index=0;index<session_->Animation->Curves->Count;++index){auto c=session_->Animation->Curves[index];if(master_||(channelIds_->Contains(index)&&c->Visible&&(index==curve_||(overlay_->Checked&&!c->RigBaked))))curves->Add(index,snapshot->Curves[index]);}
        UI::OdysseyUiDispatcher::StartWorker(sampler_,gcnew array<Object^>{sampleVersion_,curves,PlotWidth(),CanvasHeight(),offset_,zoom_,vertical_,session_->Duration,PlotTop(),valueOffset_});
    }
    void AnimationGraphControl::Sample(Object^,DoWorkEventArgs^ e)
    {
        auto args=safe_cast<array<Object^>^>(e->Argument);auto curves=safe_cast<Dictionary<int,FacialCurve^>^>(args[1]);int width=safe_cast<int>(args[2]),height=safe_cast<int>(args[3]);double offset=safe_cast<double>(args[4]),zoom=safe_cast<double>(args[5]),vertical=safe_cast<double>(args[6]),duration=safe_cast<double>(args[7]);auto result=gcnew Dictionary<int,array<PointF>^>();
        for each(auto pair in curves){auto points=gcnew array<PointF>(Math::Max(2,width));for(int x=0;x<points->Length;++x)points[x]=PointF(static_cast<float>(195+x),static_cast<float>(height-25-(pair.Value->Evaluate(offset+x*duration/(width*zoom))-safe_cast<double>(args[9]))*Math::Max(1,height-safe_cast<int>(args[8])-25)*vertical));result->Add(pair.Key,points);}e->Result=gcnew array<Object^>{args[0],result};
    }
    void AnimationGraphControl::Sampled(Object^,RunWorkerCompletedEventArgs^ e)
    {
        if(closing_||IsDisposed){delete sampler_;return;}if(e->Error==nullptr){auto r=safe_cast<array<Object^>^>(e->Result);if(safe_cast<int>(r[0])==sampleVersion_){samples_=safe_cast<Dictionary<int,array<PointF>^>^>(r[1]);displayVersion_=sampleVersion_;translatedSamples_=false;dirtyPlot_=true;Invalidate();}}else{displayVersion_=sampleVersion_;}StartSampling(nullptr,EventArgs::Empty);
    }
}}
