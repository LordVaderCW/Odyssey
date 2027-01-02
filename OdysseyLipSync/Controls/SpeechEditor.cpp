#include "SpeechEditor.h"
#include "AnimationPlotColors.h"
using namespace OdysseyLipSync::UI;
using namespace Odyssey::Classes::Systems::Dialogue::Animation;
using namespace Odyssey::Classes::Systems::Dialogue::Phonetics;
using namespace Odyssey::Classes::Systems::Dialogue::Serialization;
using namespace Odyssey::Classes::Systems::Dialogue::Visemes;
using namespace System::ComponentModel;
namespace OdysseyLipSync { namespace Controls {
    static array<String^>^ SpeechChannels(){return gcnew array<String^>{"jawOpen","lipClose","lipRound","lipStretch","tongueUp","lowerLipBite","upperLipRaise","lowerLipDepress","upperLipRollIn","lowerLipRollIn","lipPress","lipPurse","mouthCornerPull","mouthCornerDepress","upperLipDown","tongueTipUp","tongueDown","tongueOut","upperTeethDown","lowerLipRollOut","tongueNarrow","lowerLipUp","cornerNarrow","tongueThin","lowerLipPush"};}
    void SpeechEnvelopePlot::OnMouseDown(MouseEventArgs^ e){
        Control::OnMouseDown(e);
        if(e->Button==System::Windows::Forms::MouseButtons::Left&&session_->SpeechPreview!=nullptr)
            session_->Seek(Math::Max(0.,Math::Min(1.,(e->X-36.)/Math::Max(1,Width-42)))*session_->SpeechPreview->Duration);
    }
    SpeechEnvelopePlot::SpeechEnvelopePlot(Application::DocumentSession^ session){session_=session;dirty_=true;Dock=DockStyle::Fill;SetStyle(ControlStyles::UserPaint|ControlStyles::OptimizedDoubleBuffer|ControlStyles::AllPaintingInWmPaint|ControlStyles::ResizeRedraw,true);session_->PreviewChanged+=gcnew EventHandler(this,&SpeechEnvelopePlot::RefreshPlot);session_->PositionChanged+=gcnew EventHandler(this,&SpeechEnvelopePlot::RefreshPosition);}
    SpeechEnvelopePlot::~SpeechEnvelopePlot(){delete plot_;session_->PreviewChanged-=gcnew EventHandler(this,&SpeechEnvelopePlot::RefreshPlot);session_->PositionChanged-=gcnew EventHandler(this,&SpeechEnvelopePlot::RefreshPosition);}
    void SpeechEnvelopePlot::RefreshPlot(Object^,EventArgs^){dirty_=true;Invalidate();}
    void SpeechEnvelopePlot::RefreshPosition(Object^,EventArgs^){if(Visible)Invalidate();}
    void SpeechEnvelopePlot::OnPaint(PaintEventArgs^ e){
        if(Width<1||Height<1)return;if(theme_!=OdysseyThemeManager::Revision){theme_=OdysseyThemeManager::Revision;dirty_=true;}
        if(plot_==nullptr||plot_->Size!=ClientSize){delete plot_;plot_=gcnew Bitmap(Width,Height);dirty_=true;}if(dirty_){auto g=Graphics::FromImage(plot_);try{DrawPlot(g);dirty_=false;}finally{delete g;}}
        e->Graphics->DrawImageUnscaled(plot_,0,0);if(session_->SpeechPreview!=nullptr){auto pen=gcnew Pen(AnimationPlotColors::Playhead,2);float x=36+static_cast<float>((Width-42)*session_->Position/Math::Max(.01,session_->SpeechPreview->Duration));e->Graphics->DrawLine(pen,x,0.f,x,static_cast<float>(Height));delete pen;}
    }
    void SpeechEnvelopePlot::DrawPlot(Graphics^ g){
        g->Clear(AnimationPlotColors::Background);auto animation=session_->SpeechPreview;auto ink=gcnew SolidBrush(AnimationPlotColors::Text);auto pen=gcnew Pen(AnimationPlotColors::Grid);
        try{
            g->SmoothingMode=Drawing2D::SmoothingMode::AntiAlias;
            g->TextRenderingHint=Drawing::Text::TextRenderingHint::AntiAliasGridFit;
            if(animation==nullptr){g->DrawString("No live preview.",Font,ink,6.f,8.f);return;}
            auto names=SpeechChannels();auto curves=gcnew List<FacialCurve^>();
            for(int i=0;i<names->Length;++i){
                if(channel_=="Overview"?i>=5:channel_!="All curves"&&channel_!=names[i])continue;
                for each(auto curve in animation->Curves)if(curve->Channel==names[i]){
                    for each(auto key in curve->Keys)if(key->Value>.001){curves->Add(curve);break;}
                    break;
                }
            }
            if(curves->Count==0){g->DrawString("No movement on these tracks.",Font,ink,6.f,8.f);return;}
            int columns=Math::Max(1,(Width-12)/145),legendRows=(curves->Count+columns-1)/columns;int top=16+legendRows*20,bottom=Math::Max(top+1,Height-24);int chartWidth=Math::Max(1,Width-42);
            for(int i=0;i<curves->Count;++i){pen->Color=AnimationPlotColors::Track(Array::IndexOf(names,curves[i]->Channel));float x=6+static_cast<float>((i%columns)*145),y=6+static_cast<float>((i/columns)*20);g->DrawLine(pen,x,y+6,x+14,y+6);g->DrawString(curves[i]->Channel,Font,ink,x+18,y);}
            pen->Color=AnimationPlotColors::Grid;for(int i=0;i<3;++i){float y=top+(bottom-top)*i/2.f;g->DrawLine(pen,36.f,y,static_cast<float>(Width),y);g->DrawString((100-50*i).ToString()+"%",Font,ink,0.f,y-7);}
            double duration=Math::Max(.01,animation->Duration);for each(auto curve in curves){pen->Color=AnimationPlotColors::Track(Array::IndexOf(names,curve->Channel));auto points=gcnew array<PointF>(Math::Max(2,Math::Min(chartWidth,1000)));for(int i=0;i<points->Length;++i){double t=duration*i/(points->Length-1);points[i]=PointF(36+static_cast<float>(chartWidth*t/duration),static_cast<float>(bottom-curve->Evaluate(t)*(bottom-top)));}g->DrawLines(pen,points);}
            for(int i=0;i<=4;++i){float x=36+chartWidth*i/4.f;auto text=(duration*i/4).ToString("F2")+" s";g->DrawString(text,Font,ink,Math::Max(0.f,Math::Min(x,Width-g->MeasureString(text,Font).Width)),static_cast<float>(bottom+3));}
        }finally{delete ink;delete pen;}
    }
    static OdysseyTableLayoutPanel^ SpeechGrid(int width){
        auto grid=gcnew OdysseyTableLayoutPanel();grid->Dock=DockStyle::Fill;
        grid->Margin=System::Windows::Forms::Padding(0);grid->RowCount=0;grid->ColumnCount=width?2:1;
        if(width)grid->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Absolute,(float)width));
        grid->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Percent,100));
        return grid;
    }
    static int SpeechRow(TableLayoutPanel^ grid,int height){
        grid->RowStyles->Add(gcnew RowStyle(height?SizeType::Absolute:SizeType::Percent,height?(float)height:100.f));
        return grid->RowCount++;
    }
    static void SpeechPlace(TableLayoutPanel^ grid,Control^ item,int height){
        grid->Controls->Add(item,0,SpeechRow(grid,height));grid->SetColumnSpan(item,grid->ColumnCount);
    }
    static Label^ Caption(String^ text){
        auto label=gcnew Label();label->Text=text;label->Dock=DockStyle::Fill;
        label->TextAlign=ContentAlignment::MiddleLeft;label->AutoEllipsis=true;return label;
    }
    static ComboBox^ Selector(TableLayoutPanel^ grid,String^ name){
        int row=SpeechRow(grid,32);grid->Controls->Add(Caption(name),0,row);
        auto combo=gcnew OdysseyComboBox();combo->DropDownStyle=ComboBoxStyle::DropDownList;
        combo->AccessibleName=name;combo->Dock=DockStyle::Fill;grid->Controls->Add(combo,1,row);return combo;
    }
    static OdysseyFlowLayoutPanel^ Strip(){
        auto strip=gcnew OdysseyFlowLayoutPanel();strip->WrapContents=false;strip->Dock=DockStyle::Fill;
        strip->Margin=System::Windows::Forms::Padding(0);return strip;
    }
    SpeechEditorWindow::SpeechEditorWindow(Application::DocumentSession^ session,FacialSetupControl^ setup){
        session_=session;setup_=setup;profile_=VisemeProfile::CreateEnglish();Text="Speech Editor \u2014 OdysseyLipSync";StartPosition=FormStartPosition::CenterParent;
        AutoScaleMode=System::Windows::Forms::AutoScaleMode::Dpi;AutoScaleDimensions=SizeF(96,96);
        ClientSize=Drawing::Size(1000,616);MinimumSize=SizeFromClientSize(Drawing::Size(870,568));
        Font=OdysseyThemeManager::Font;tips_=gcnew OdysseyToolTip();
        auto shell=SpeechGrid(342);shell->Padding=System::Windows::Forms::Padding(10,10,10,6);
        SpeechRow(shell,0);SpeechRow(shell,40);Controls->Add(shell);
        BuildPreview(shell);BuildWorkspace(shell);BuildFooter(shell);
        worker_=gcnew BackgroundWorker();worker_->DoWork+=gcnew DoWorkEventHandler(this,&SpeechEditorWindow::GeneratePreview);worker_->RunWorkerCompleted+=gcnew RunWorkerCompletedEventHandler(this,&SpeechEditorWindow::PreviewReady);debounce_=gcnew System::Windows::Forms::Timer();debounce_->Interval=120;debounce_->Tick+=gcnew EventHandler(this,&SpeechEditorWindow::StartPreview);
        live_->CheckedChanged+=gcnew EventHandler(this,&SpeechEditorWindow::QueuePreview);sample_->SelectedIndexChanged+=gcnew EventHandler(this,&SpeechEditorWindow::SourceSelected);
        session_->PositionChanged+=gcnew EventHandler(this,&SpeechEditorWindow::UpdateTransport);
        session_->CurvesChanged+=gcnew EventHandler(this,&SpeechEditorWindow::QueuePreview);session_->GenerationSettingsChanged+=gcnew EventHandler(this,&SpeechEditorWindow::QueuePreview);session_->Changed+=gcnew EventHandler(this,&SpeechEditorWindow::LoadPhones);LoadPhones(nullptr,EventArgs::Empty);OdysseyThemeManager::Apply(this);
    }
    void SpeechEditorWindow::BuildPreview(TableLayoutPanel^ shell){
        auto left=SpeechGrid(84);left->Margin=System::Windows::Forms::Padding(0,0,12,0);
        shell->Controls->Add(left,0,0);SpeechPlace(left,gcnew OdysseyPanelTitle("Speech preview"),26);
        sample_=Selector(left,"Source");
        sample_->Items->Add("Recording phonemes");
        for each(String^ symbol in gcnew array<String^>{"AA","AE","AH","EH","ER","IH","IY","AO","OW","UH","UW","B","F","M","P","S","T","TH","V","W"})
            sample_->Items->Add(symbol);
        tips_->SetToolTip(sample_,"Use the recording or try a single sound.");
        viseme_=Selector(left,"Viseme");viseme_->Items->Add("From recording");
        for each(auto name in profile_->Poses->Keys)viseme_->Items->Add(name);
        tips_->SetToolTip(viseme_,"Choose a mouth shape to try its sound.");
        viseme_->SelectedIndexChanged+=gcnew EventHandler(this,&SpeechEditorWindow::VisemeSelected);
        SpeechRow(left,4);speechControls_=setup_->DetachSpeechControls();
        speechControls_->Margin=System::Windows::Forms::Padding(0);SpeechPlace(left,speechControls_,0);
    }
    OdysseyButton^ SpeechEditorWindow::MediaButton(Control^ parent,String^ icon,String^ command,String^ hint){
        auto button=gcnew OdysseyButton();button->CompactSquare=true;button->Size=Drawing::Size(24,24);
        button->MediaPlaybackButton=true;button->PreserveImageColors=true;button->Image=OdysseyIconRegistry::GetMedia(icon,20);
        button->Tag=command;button->AccessibleName=hint;button->Margin=System::Windows::Forms::Padding(0,0,4,0);
        tips_->SetToolTip(button,hint);button->Click+=gcnew EventHandler(this,&SpeechEditorWindow::Command);
        parent->Controls->Add(button);return button;
    }
    void SpeechEditorWindow::BuildWorkspace(TableLayoutPanel^ shell){
        auto right=SpeechGrid(0);shell->Controls->Add(right,1,0);
        transportTitle_=gcnew OdysseyPanelTitle("Playback");SpeechPlace(right,transportTitle_,26);
        auto tools=SpeechGrid(126);SpeechRow(tools,0);SpeechPlace(right,tools,36);
        auto transport=Strip();transport->Padding=System::Windows::Forms::Padding(0,6,0,0);tools->Controls->Add(transport,0,0);
        MediaButton(transport,"start","Start","Go to the start");
        play_=MediaButton(transport,"play","Play / Pause","Play");play_->Primary=true;
        MediaButton(transport,"stop","Stop","Stop playback");
        loop_=MediaButton(transport,"loop","Loop range","Loop the selected range or the whole clip");
        auto navigation=Strip();navigation_=navigation;navigation->FlowDirection=FlowDirection::RightToLeft;
        navigation->Padding=System::Windows::Forms::Padding(0,6,0,0);tools->Controls->Add(navigation,1,0);
        MediaButton(navigation,"fit","Fit","Fit the whole timeline");
        MediaButton(navigation,"zoomIn","Zoom +","Zoom in");
        MediaButton(navigation,"zoomOut","Zoom -","Zoom out");
        auto hint=Caption("Ctrl + wheel to zoom     Middle-drag to pan");
        hint->AutoSize=true;hint->Dock=DockStyle::None;hint->Anchor=AnchorStyles::Left;
        hint->Margin=System::Windows::Forms::Padding(0,0,10,0);navigation->Controls->Add(hint);

        tabs_=gcnew OdysseyTabControl();tabs_->Dock=DockStyle::Fill;tabs_->Margin=System::Windows::Forms::Padding(0);
        auto stage=gcnew OdysseyPanel();stage->Dock=DockStyle::Fill;stage->Margin=System::Windows::Forms::Padding(0);
        SpeechPlace(right,stage,0);stage->Controls->Add(tabs_);
        for each(String^ name in gcnew array<String^>{"Timeline","Phoneme timings","Speech curves"})tabs_->TabPages->Add(gcnew TabPage(name));
        auto tracks=SpeechGrid(0);tabs_->TabPages[0]->Controls->Add(tracks);
        auto view=gcnew TimelineViewport(session_,true);
        timelines_=gcnew array<TimelineControl^>(3);
        for(int i=0;i<3;++i){
            auto timeline=gcnew TimelineControl(session_,i==0?"Audio":i==1?"Phonemes":"Visemes",i==0);
            timelines_[i]=timeline;timeline->Compact=true;timeline->LinkViewport(view);
            timeline->SelectionChanged+=gcnew EventHandler(this,&SpeechEditorWindow::SyncSelection);
            timeline->AccessibleName=timeline->Text;
            tips_->SetToolTip(timeline,"Drag to scrub. Shift-drag to select a loop.");
            SpeechPlace(tracks,timeline,0);tracks->RowStyles[i]->Height=i==0?54.f:23.f;
        }

        auto timings=SpeechGrid(0);tabs_->TabPages[1]->Controls->Add(timings);
        phones_=gcnew OdysseyDataGrid();phones_->Dock=DockStyle::Fill;phones_->AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode::Fill;
        phones_->RowHeadersVisible=false;phones_->SelectionMode=DataGridViewSelectionMode::FullRowSelect;
        for each(String^ name in gcnew array<String^>{"Phoneme","Start (s)","End (s)","Word"}){
            int index=phones_->Columns->Add(name,name);
            phones_->Columns[index]->SortMode=DataGridViewColumnSortMode::NotSortable;
        }
        phones_->Columns[3]->FillWeight=150;
        // Format only the display. Untouched timings keep their original doubles.
        for(int i=1;i<=2;++i)phones_->Columns[i]->DefaultCellStyle->Format="F3";
        tips_->SetToolTip(phones_,"Select a row to jump to that sound.");
        SpeechPlace(timings,OdysseyScrollHost::Wrap(phones_),0);
        phones_->CellValueChanged+=gcnew DataGridViewCellEventHandler(this,&SpeechEditorWindow::TimingEdited);
        phones_->CurrentCellDirtyStateChanged+=gcnew EventHandler(this,&SpeechEditorWindow::TimingDirtyChanged);
        phones_->SelectionChanged+=gcnew EventHandler(this,&SpeechEditorWindow::PhoneSelected);

        auto curves=SpeechGrid(72);tabs_->TabPages[2]->Controls->Add(curves);
        channels_=Selector(curves,"Show");channels_->Items->AddRange(gcnew array<String^>{"Overview","All curves"});
        for each(String^ name in SpeechChannels())channels_->Items->Add(name);
        tips_->SetToolTip(channels_,"Show several curves or isolate one.");
        plot_=gcnew SpeechEnvelopePlot(session_);SpeechPlace(curves,plot_,0);
        tips_->SetToolTip(plot_,"Click to move the playhead.");
        channels_->SelectedIndexChanged+=gcnew EventHandler(this,&SpeechEditorWindow::ChannelSelected);channels_->SelectedIndex=0;
        SetupDocking(tabs_,true);
        EditorTabChanged+=gcnew EventHandler(this,&SpeechEditorWindow::TabSelected);
    }
    void SpeechEditorWindow::BuildFooter(TableLayoutPanel^ shell){
        auto footer=SpeechGrid(144);footer->ColumnCount=3;footer->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Absolute,220));
        SpeechRow(footer,0);shell->Controls->Add(footer,0,1);shell->SetColumnSpan(footer,2);
        live_=gcnew OdysseyCheckBox();live_->Text="Live preview";live_->Checked=true;live_->Dock=DockStyle::Fill;
        tips_->SetToolTip(live_,"Preview changes on the character as you edit.");footer->Controls->Add(live_,0,0);
        status_=Caption("");footer->Controls->Add(status_,1,0);
        auto actions=Strip();actions->FlowDirection=FlowDirection::RightToLeft;
        actions->Padding=System::Windows::Forms::Padding(0,4,0,0);footer->Controls->Add(actions,2,0);
        apply_=gcnew OdysseyButton();apply_->Tag="Apply speech";apply_->Width=122;apply_->Primary=true;
        apply_->Click+=gcnew EventHandler(this,&SpeechEditorWindow::Command);actions->Controls->Add(apply_);
        auto close=gcnew OdysseyButton();close->Text="Close";close->Tag="Close";close->Width=80;
        tips_->SetToolTip(close,"Close the preview.");close->Click+=gcnew EventHandler(this,&SpeechEditorWindow::Command);
        actions->Controls->Add(close);CancelButton=close;
    }

    SpeechEditorWindow::~SpeechEditorWindow(){
        closing_=true;delete debounce_;delete tips_;pending_=nullptr;
        session_->CurvesChanged-=gcnew EventHandler(this,&SpeechEditorWindow::QueuePreview);
        session_->GenerationSettingsChanged-=gcnew EventHandler(this,&SpeechEditorWindow::QueuePreview);
        session_->Changed-=gcnew EventHandler(this,&SpeechEditorWindow::LoadPhones);
        session_->PositionChanged-=gcnew EventHandler(this,&SpeechEditorWindow::UpdateTransport);
        session_->SpeechPreview=nullptr;if(!worker_->IsBusy)delete worker_;
    }
    void SpeechEditorWindow::OnVisibleChanged(EventArgs^ e){DockingEditorWindow::OnVisibleChanged(e);if(live_==nullptr)return;RequestPreview();}
    void SpeechEditorWindow::RequestPreview(){QueuePreview(nullptr,EventArgs::Empty);}
    void SpeechEditorWindow::QueuePreview(Object^,EventArgs^){
        if(closing_||debounce_==nullptr)return;
        ++version_;pending_=nullptr;previewPhones_=nullptr;
        for each(auto timeline in timelines_)timeline->PreviewPhonemes=nullptr;
        session_->SpeechPreview=nullptr;debounce_->Stop();
        UpdateTransport(nullptr,EventArgs::Empty);
        if(!live_->Checked||!Visible){
            if(session_->Position>session_->Duration)session_->Seek(session_->Duration);
        }else debounce_->Start();
        UpdateFooter();
    }
    void SpeechEditorWindow::TimingDirtyChanged(Object^,EventArgs^){
        if(!binding_&&!closing_)UpdateFooter();
    }
    void SpeechEditorWindow::TimingEdited(Object^,DataGridViewCellEventArgs^ e){
        if(binding_||closing_||e->RowIndex<0)return;
        timingEdits_=true;UpdateFooter();
    }
    void SpeechEditorWindow::UpdateFooter(){
        bool timings=CurrentEditorTab==1,sample=sample_->SelectedIndex>0;
        bool ready=live_->Checked&&previewPhones_!=nullptr&&session_->SpeechPreview!=nullptr;
        apply_->Text=timings?"Apply timings":sample?"Apply sample":"Apply speech";
        apply_->Enabled=timings?timingEdits_||phones_->IsCurrentCellDirty:ready&&!timingEdits_;
        tips_->SetToolTip(apply_,timings?"Save the edited phoneme times.":sample?"Replace the line's sounds and curves with this sample.":"Save the preview curves to this line.");
        if(timings)status_->Text=hasPhones_?"Select a row to jump to a sound. Times are in seconds.":"No recording phonemes to edit.";
        else if(timingEdits_)status_->Text="Apply your edits in Phoneme timings first.";
        else if(!live_->Checked)status_->Text="Live preview is off. Showing the recording.";
        else if(!ready)status_->Text=sample||hasPhones_?"Updating preview...":"Choose a sample sound to preview.";
        else if(sample)status_->Text="Applying this sample replaces the line's sounds and curves.";
        else if(CurrentEditorTab==2)status_->Text="Choose a track to isolate it. Click the graph to seek.";
        else status_->Text="Preview ready. Shift-drag the waveform to select a loop.";
    }
    void SpeechEditorWindow::StartPreview(Object^,EventArgs^){debounce_->Stop();try{PhonemeResource^ phones=nullptr;auto line=session_->SelectedLine;if(sample_->SelectedIndex==0){if(line==nullptr||line->Phonemes==nullptr||line->Phonemes->Items->Count==0){status_->Text="Choose a sample phoneme to preview without a recording.";session_->SpeechPreview=nullptr;return;}phones=PerformanceResourceSerializer::ReadPhonemes(PerformanceResourceSerializer::WritePhonemes(line->Phonemes));}else{phones=gcnew PhonemeResource();for(int i=0;i<3;++i){auto phone=gcnew TimedPhoneme();phone->Symbol=i==1?sample_->Text:"SIL";phone->Start=i;phone->End=i+1;phones->Items->Add(phone);}}pending_=gcnew array<Object^>{version_,session_->CaptureGenerationSettings(),phones,session_->CapturePreview()->Animation};if(!worker_->IsBusy){auto work=pending_;pending_=nullptr;OdysseyUiDispatcher::StartWorker(worker_,work);}}catch(Exception^ error){status_->Text=error->Message;}}
    void SpeechEditorWindow::GeneratePreview(Object^,DoWorkEventArgs^ e){
        auto work=safe_cast<array<Object^>^>(e->Argument);auto settings=safe_cast<Application::GenerationEditState^>(work[1]);auto existing=safe_cast<FacialAnimation^>(work[3]);
        auto animation=FacialAnimationGenerator::Generate(safe_cast<PhonemeResource^>(work[2]),settings->FramesPerSecond,1,existing,settings->AnticipationSeconds,settings->Interpolation,settings->Settings);
        if(existing!=nullptr){animation->Duration=Math::Max(animation->Duration,existing->Duration);animation->DirectionCues->Clear();for each(auto cue in existing->DirectionCues)animation->DirectionCues->Add(cue->Copy());}
        animation->Validate();e->Result=gcnew array<Object^>{work[0],animation,work[2]};
    }

    void SpeechEditorWindow::PreviewReady(Object^,RunWorkerCompletedEventArgs^ e){
        if(closing_){delete worker_;return;}
        if(e->Error!=nullptr){
            if(Visible&&live_->Checked&&pending_==nullptr&&!debounce_->Enabled)status_->Text=e->Error->Message;
        }else{
            auto result=safe_cast<array<Object^>^>(e->Result);
            if(safe_cast<int>(result[0])==version_&&live_->Checked&&Visible){
                previewPhones_=safe_cast<PhonemeResource^>(result[2]);
                for each(auto timeline in timelines_)timeline->PreviewPhonemes=previewPhones_;
                session_->SpeechPreview=safe_cast<FacialAnimation^>(result[1]);
                UpdateFooter();UpdateTransport(nullptr,EventArgs::Empty);
            }
        }
        if(pending_!=nullptr){auto work=pending_;pending_=nullptr;OdysseyUiDispatcher::StartWorker(worker_,work);}
    }
    void SpeechEditorWindow::SyncSelection(Object^ sender,EventArgs^){
        auto selected=safe_cast<TimelineControl^>(sender);
        for each(auto lane in timelines_){
            lane->SelectionStart=selected->SelectionStart;lane->SelectionEnd=selected->SelectionEnd;
            lane->Invalidate();
        }
        UpdateTransport(nullptr,EventArgs::Empty);
    }
    static int PhoneIndex(PhonemeResource^ phones,double time){
        int lo=0,hi=phones==nullptr?0:phones->Items->Count;
        while(lo<hi){
            int middle=lo+(hi-lo)/2;
            if(phones->Items[middle]->End<=time)lo=middle+1;else hi=middle;
        }
        return lo;
    }
    void SpeechEditorWindow::UpdateTransport(Object^,EventArgs^){
        if(closing_||!Visible||timelines_==nullptr)return;
        auto phones=previewPhones_!=nullptr?previewPhones_:session_->SelectedLine==nullptr?nullptr:session_->SelectedLine->Phonemes;
        int index=PhoneIndex(phones,session_->Position);
        auto phone=phones!=nullptr&&index<phones->Items->Count?phones->Items[index]:nullptr;
        if(phone!=nullptr&&phone->Start>session_->Position)phone=nullptr;
        if(phone!=currentPhone_){
            currentPhone_=phone;
            String^ caption="Playback";
            if(phone!=nullptr&&phone->Symbol!="SIL"){
                if(!String::IsNullOrWhiteSpace(phone->Word))caption=phone->Word;
                caption+="    "+phone->Symbol+" / "+profile_->Resolve(phone->Symbol);
            }
            transportTitle_->Text=caption;transportTitle_->Invalidate();
        }
        String^ detail=timelines_[0]->PlaybackTimeText;
        if(transportTitle_->Detail!=detail)transportTitle_->Detail=detail;
        if(playing_!=session_->IsPlaying){
            playing_=session_->IsPlaying;
            play_->Image=OdysseyIconRegistry::GetMedia(playing_?"pause":"play",20);
            play_->AccessibleName=playing_?"Pause":"Play";tips_->SetToolTip(play_,play_->AccessibleName);
        }
        if(loop_->Primary!=session_->LoopPlayback){loop_->Primary=session_->LoopPlayback;loop_->Invalidate();}
    }
    void SpeechEditorWindow::TabSelected(Object^,EventArgs^){
        navigation_->Visible=CurrentEditorTab==0;UpdateFooter();
        if(CurrentEditorTab!=1||!hasPhones_||phones_->IsCurrentCellInEditMode)return;
        auto phones=session_->SelectedLine->Phonemes;
        int index=Math::Min(phones->Items->Count-1,PhoneIndex(phones,session_->Position));
        if(index<0||index>=phones_->Rows->Count||phones_->Rows[index]->IsNewRow)return;
        binding_=true;
        try{
            phones_->CurrentCell=phones_->Rows[index]->Cells[0];
            phones_->FirstDisplayedScrollingRowIndex=Math::Max(0,index-3);
        }finally{binding_=false;}
    }
    void SpeechEditorWindow::ChannelSelected(Object^,EventArgs^){
        plot_->Channel=channels_->Text;
    }
    void SpeechEditorWindow::SourceSelected(Object^,EventArgs^){
        if(binding_)return;
        binding_=true;
        try{
            viseme_->SelectedIndex=sample_->SelectedIndex>0?viseme_->Items->IndexOf(profile_->Resolve(sample_->Text)):0;
        }finally{binding_=false;}
        RequestPreview();
    }
    void SpeechEditorWindow::LoadPhones(Object^,EventArgs^){
        if(closing_)return;
        auto line=session_->SelectedLine;
        bool available=line!=nullptr&&line->Phonemes!=nullptr&&line->Phonemes->Items->Count>0;
        bool choose=line!=line_||hasPhones_!=available||sample_->SelectedIndex<0;
        binding_=true;
        try{
            phones_->Rows->Clear();line_=line;hasPhones_=available;timingEdits_=false;
            if(available)for each(auto p in line->Phonemes->Items)
                phones_->Rows->Add(gcnew array<Object^>{p->Symbol,p->Start,p->End,p->Word});
            if(choose){
                sample_->SelectedIndex=available?0:1;
                for each(auto lane in timelines_){lane->SelectionStart=0;lane->SelectionEnd=0;}
                timelines_[0]->ResetView();
            }
        }finally{binding_=false;}
        SourceSelected(nullptr,EventArgs::Empty);
    }
    void SpeechEditorWindow::SavePhones(Object^,EventArgs^){
        try{
            auto line=session_->SelectedLine;
            if(line_!=line)throw gcnew InvalidOperationException("The recording changed. Reopen its phoneme timings.");
            if(!phones_->EndEdit())return;
            auto original=line==nullptr?nullptr:line->Phonemes;
            auto resource=gcnew PhonemeResource();resource->Provider="Manual speech editor";
            if(original!=nullptr)resource->Language=original->Language;
            for each(DataGridViewRow^ row in phones_->Rows)if(!row->IsNewRow){
                auto phone=gcnew TimedPhoneme();
                phone->Symbol=Convert::ToString(row->Cells[0]->Value)->Trim()->ToUpperInvariant();
                phone->Start=Convert::ToDouble(row->Cells[1]->Value);phone->End=Convert::ToDouble(row->Cells[2]->Value);
                phone->Word=Convert::ToString(row->Cells[3]->Value);phone->Manual=true;
                if(original!=nullptr&&row->Index<original->Items->Count){
                    auto previous=original->Items[row->Index];
                    if(phone->Symbol==previous->Symbol){
                        phone->Ipa=previous->Ipa;
                        if(phone->Start==previous->Start&&phone->End==previous->End&&phone->Word==previous->Word){
                            phone->Manual=previous->Manual;phone->Confidence=previous->Confidence;
                        }
                    }
                }
                resource->Items->Add(phone);
            }
            resource->Validate();session_->EnsureManualAnimation();auto before=session_->Snapshot();
            resource->DialogueId=session_->SelectedLine->Id;session_->SelectedLine->Phonemes=resource;
            session_->CommitProperties(before);
            sample_->SelectedIndex=0;timingEdits_=false;RequestPreview();status_->Text="Phoneme timings saved.";
        }catch(Exception^ error){status_->Text=error->Message;}
    }
    void SpeechEditorWindow::PhoneSelected(Object^,EventArgs^){if(binding_||phones_->CurrentRow==nullptr||phones_->CurrentRow->IsNewRow)return;double time;if(Double::TryParse(Convert::ToString(phones_->CurrentRow->Cells[1]->Value),time))session_->Seek(time);}
    void SpeechEditorWindow::VisemeSelected(Object^,EventArgs^){
        if(binding_)return;
        if(viseme_->SelectedIndex==0){sample_->SelectedIndex=0;return;}
        for each(auto pair in profile_->Phonemes)if(pair.Value==viseme_->Text){
            int index=sample_->Items->IndexOf(pair.Key);
            if(index<0)index=sample_->Items->Add(pair.Key);
            sample_->SelectedIndex=index;live_->Checked=true;session_->Seek(1.5);break;
        }
    }
    void SpeechEditorWindow::Command(Object^ sender,EventArgs^){
        auto name=safe_cast<String^>(safe_cast<Control^>(sender)->Tag);
        try{
            if(name=="Close"){Close();return;}
            if(name=="Start")session_->Seek(0);
            else if(name=="Play / Pause"){
                if(sample_->SelectedIndex>0&&live_->Checked&&!session_->IsPlaying&&!session_->IsPaused)session_->Seek(0);
                session_->PlayPause();
            }
            else if(name=="Stop")session_->Stop();
            else if(name=="Fit")timelines_[0]->ResetView();
            else if(name=="Zoom +"||name=="Zoom -")timelines_[0]->ZoomBy(name=="Zoom +"?1.25:.8);
            else if(name=="Loop range"){
                auto audio=timelines_[0];
                if(session_->LoopPlayback){session_->LoopPlayback=false;session_->LoopSelection=false;}
                else if(audio->SelectionEnd>audio->SelectionStart)audio->LoopRange(nullptr,EventArgs::Empty);
                else session_->LoopPlayback=true;
                for each(auto lane in timelines_)lane->Invalidate();
            }
            else if(name=="Apply speech"){
                if(CurrentEditorTab==1){SavePhones(nullptr,EventArgs::Empty);return;}
                if(timingEdits_){UpdateFooter();return;}
                if(session_->SpeechPreview==nullptr||worker_->IsBusy||debounce_->Enabled)
                    throw gcnew InvalidOperationException("Wait for the preview to finish.");
                auto preview=session_->SpeechPreview;auto phones=previewPhones_;
                session_->EnsureManualAnimation();auto before=session_->Snapshot();
                auto saved=PerformanceResourceSerializer::ReadAnimation(PerformanceResourceSerializer::WriteAnimation(preview));
                saved->DialogueId=session_->SelectedLine->Id;session_->SelectedLine->Animation=saved;
                if(phones!=nullptr){
                    auto savedPhones=PerformanceResourceSerializer::ReadPhonemes(PerformanceResourceSerializer::WritePhonemes(phones));
                    savedPhones->DialogueId=session_->SelectedLine->Id;session_->SelectedLine->Phonemes=savedPhones;
                }
                session_->CommitProperties(before);status_->Text="Speech applied. Undo restores the previous curves.";
            }
            UpdateTransport(nullptr,EventArgs::Empty);
        }catch(Exception^ error){status_->Text=error->Message;}
    }
}}
