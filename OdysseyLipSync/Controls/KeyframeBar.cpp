#include "KeyframeBar.h"
#include "AnimationPlotColors.h"
using namespace OdysseyLipSync::UI;
using namespace Odyssey::Classes::Systems::Dialogue::Animation;
namespace OdysseyLipSync { namespace Controls {
    static bool EditableTrack(FacialCurve^ curve){return !curve->Channel->StartsWith("ODYSSEY_axis_")&&!curve->Channel->StartsWith("ODYSSEY_direction_")&&curve->Channel!="ODYSSEY_directions_disabled";}
    KeyframeStrip::KeyframeStrip(Application::DocumentSession^ session){
        session_=session;selected_=gcnew HashSet<double>();Dock=DockStyle::Fill;TabStop=true;AccessibleName="Animation keyframe bar";
        SetStyle(ControlStyles::UserPaint|ControlStyles::AllPaintingInWmPaint|ControlStyles::OptimizedDoubleBuffer|ControlStyles::ResizeRedraw|ControlStyles::Selectable,true);
        session_->Changed+=gcnew EventHandler(this,&KeyframeStrip::RefreshStrip);session_->CurvesChanged+=gcnew EventHandler(this,&KeyframeStrip::RefreshStrip);session_->PositionChanged+=gcnew EventHandler(this,&KeyframeStrip::RefreshHead);session_->TimelineSettingsChanged+=gcnew EventHandler(this,&KeyframeStrip::RefreshStrip);
        auto menu=gcnew OdysseyContextMenu();menu->Items->Add("Delete selected keys",nullptr,gcnew EventHandler(this,&KeyframeStrip::DeleteClick));menu->Items->Add("Clear manual keyframes…",nullptr,gcnew EventHandler(this,&KeyframeStrip::ClearClick));menu->Items->Add("Open Animation Editor",nullptr,gcnew EventHandler(this,&KeyframeStrip::EditorClick));ContextMenuStrip=menu;
    }
    KeyframeStrip::~KeyframeStrip(){delete backdrop_;session_->Changed-=gcnew EventHandler(this,&KeyframeStrip::RefreshStrip);session_->CurvesChanged-=gcnew EventHandler(this,&KeyframeStrip::RefreshStrip);session_->PositionChanged-=gcnew EventHandler(this,&KeyframeStrip::RefreshHead);session_->TimelineSettingsChanged-=gcnew EventHandler(this,&KeyframeStrip::RefreshStrip);}
    void KeyframeStrip::RefreshStrip(Object^,EventArgs^){cachedTimes_=nullptr;dirty_=true;Invalidate();}
    void KeyframeStrip::RefreshHead(Object^,EventArgs^){
        if(!Visible)return;
        if(dirty_||backdrop_==nullptr||session_->RangeStart!=start_||session_->RangeEnd!=end_||session_->EditRevision!=keyRevision_){Invalidate();return;}
        Invalidate(Rectangle(static_cast<int>(paintedHead_)-3,0,7,Height));
        Invalidate(Rectangle(static_cast<int>(X(session_->Position))-3,0,7,Height));
        Invalidate(CounterBounds);
    }
    array<double>^ KeyframeStrip::KeyTimes::get(){if(cachedTimes_!=nullptr&&keyAnimation_==session_->Animation&&keyRevision_==session_->EditRevision)return cachedTimes_;if(keyAnimation_!=session_->Animation)selected_->Clear();keyAnimation_=session_->Animation;keyRevision_=session_->EditRevision;auto times=gcnew SortedSet<double>();if(session_->Animation!=nullptr)for each(auto curve in session_->Animation->Curves)if(EditableTrack(curve))for each(auto key in curve->Keys)times->Add(key->Time);auto result=gcnew array<double>(times->Count);times->CopyTo(result);selected_->IntersectWith(times);cachedTimes_=result;return result;}
    float KeyframeStrip::X(double t){return 8+static_cast<float>((t-session_->RangeStart)/Math::Max(.001,session_->RangeEnd-session_->RangeStart)*(Width-16));}
    double KeyframeStrip::TimeAt(int x){double t=session_->RangeStart+(x-8)*Math::Max(.001,session_->RangeEnd-session_->RangeStart)/Math::Max(1,Width-16);return Math::Max(session_->RangeStart,Math::Min(session_->RangeEnd,Math::Round(t*session_->Project->FramesPerSecond)/session_->Project->FramesPerSecond));}
    Rectangle KeyframeStrip::CounterBounds::get(){int gap=OdysseyThemeManager::Scale(this,6),height=Font->Height+OdysseyThemeManager::Scale(this,8);return Rectangle(gap,Math::Max(0,Height-height),Math::Max(0,Width-2*gap),Math::Min(Height,height));}
    void KeyframeStrip::DrawBackdrop(Graphics^ g){
        auto p=OdysseyThemeManager::Palette;g->Clear(AnimationPlotColors::Background);float scale=DeviceDpi/96.f;float row=20*scale;
        auto pen=gcnew Pen(AnimationPlotColors::Grid);auto ink=gcnew SolidBrush(p->Text);auto keyBrush=gcnew SolidBrush(p->Accent);
        try{int ticks=Math::Max(1,Width/OdysseyThemeManager::Scale(this,100));double units=session_->TimeDisplay==1?session_->Project->FramesPerSecond:1;double raw=Math::Max(1e-6,(session_->RangeEnd-session_->RangeStart)*units/ticks);double magnitude=Math::Pow(10,Math::Floor(Math::Log10(raw)));double ratio=raw/magnitude;double step=(ratio<=1?1:ratio<=2?2:ratio<=5?5:10)*magnitude/units;for(double t=Math::Ceiling(session_->RangeStart/step)*step;t<=session_->RangeEnd+1e-8;t+=step){float x=X(t);g->DrawLine(pen,x,row,x,static_cast<float>(Height));auto text=session_->FormatTime(t);auto size=g->MeasureString(text,Font);g->DrawString(text,Font,ink,Math::Max(0.f,Math::Min(x,Width-size.Width)),0.f);}
            auto points=gcnew array<PointF>(4);
            float y=row+(Height-row)/2,r=4*scale;
            int previous=Int32::MinValue;
            auto times=KeyTimes;
            // Paint selection last, so an overlapping unselected tick cannot hide it.
            for(int pass=0;pass<(dragging_||!selected_->Count?1:2);++pass){
              previous=Int32::MinValue;
              for each(double time in times){
                if(time<start_||time>end_||selected_->Contains(time)!=(pass==1))continue;
                float x=X(time);int pixel=static_cast<int>(Math::Round(x));
                if(pixel==previous)continue;
                previous=pixel;
                points[0]=PointF(x,y-r);points[1]=PointF(x+r,y);points[2]=PointF(x,y+r);points[3]=PointF(x-r,y);
                g->FillPolygon(pass==0?keyBrush:OdysseyDrawing::Brush(p->Success),points);
              }
            }
        }finally{delete pen;delete ink;delete keyBrush;}
    }
    void KeyframeStrip::OnPaint(PaintEventArgs^ e){
        if(Width<=0||Height<=0)return;
        if(backdrop_==nullptr||backdrop_->Size!=ClientSize){
            delete backdrop_;backdrop_=gcnew Bitmap(Width,Height,Imaging::PixelFormat::Format32bppPArgb);dirty_=true;
        }
        if(dirty_||theme_!=OdysseyThemeManager::Revision||dpi_!=DeviceDpi||rulerFont_!=Font||
            start_!=session_->RangeStart||end_!=session_->RangeEnd||display_!=session_->TimeDisplay||
            fps_!=session_->Project->FramesPerSecond||keyAnimation_!=session_->Animation||keyRevision_!=session_->EditRevision){
            start_=session_->RangeStart;end_=session_->RangeEnd;display_=session_->TimeDisplay;fps_=session_->Project->FramesPerSecond;
            theme_=OdysseyThemeManager::Revision;dpi_=DeviceDpi;rulerFont_=Font;
            auto layer=Graphics::FromImage(backdrop_);
            try{DrawBackdrop(layer);dirty_=false;}finally{delete layer;}
        }
        auto g=e->Graphics;auto p=OdysseyThemeManager::Palette;
        g->DrawImageUnscaled(backdrop_,0,0);
        float scale=DeviceDpi/96.f,row=20*scale,y=row+(Height-row)/2,r=4*scale;
        auto pen=gcnew Pen(AnimationPlotColors::Grid);
        try{
            if(dragging_)for each(double time in selected_){
                if(time<start_||time>end_)continue;
                float x=X(time+delta_);
                g->FillPolygon(OdysseyDrawing::Brush(p->Success),gcnew array<PointF>{PointF(x,y-r),PointF(x+r,y),PointF(x,y+r),PointF(x-r,y)});
            }
            pen->Color=session_->AutoKey?p->Warning:AnimationPlotColors::Playhead;pen->Width=2;float head=X(session_->Position);paintedHead_=head;g->DrawLine(pen,head,0.f,head,static_cast<float>(Height));
            if(boxing_){pen->Color=p->Accent;g->DrawRectangle(pen,Math::Min(anchor_,current_),static_cast<int>(row),Math::Abs(current_-anchor_),Math::Max(1,Height-static_cast<int>(row)-1));}
            TextRenderer::DrawText(g,CounterText,Font,CounterBounds,AnimationPlotColors::Text,TextFormatFlags::Left|TextFormatFlags::VerticalCenter|TextFormatFlags::SingleLine|TextFormatFlags::NoPrefix);
        }finally{delete pen;}
    }
    void KeyframeStrip::SelectTime(double time,bool append){if(!append)selected_->Clear();selected_->Add(time);dirty_=true;Invalidate();}
    void KeyframeStrip::OnMouseDown(MouseEventArgs^ e){Control::OnMouseDown(e);Focus();if(e->Button==System::Windows::Forms::MouseButtons::Right){dragging_=boxing_=scrubbing_=false;Capture=false;dirty_=true;Invalidate();return;}if(e->Button!=System::Windows::Forms::MouseButtons::Left)return;
        session_->Pause();anchor_=current_=e->X;anchorTime_=TimeAt(e->X);delta_=0;revision_=session_->EditRevision;clone_=(ModifierKeys&Keys::Shift)==Keys::Shift;
        if(e->Y<OdysseyThemeManager::Scale(this,20)){scrubbing_=true;session_->Seek(anchorTime_);}else{double hit=-1;float distance=static_cast<float>(OdysseyThemeManager::Scale(this,7));for each(double t in KeyTimes){float d=Math::Abs(X(t)-e->X);if(d<distance){distance=d;hit=t;}}if(hit>=0){if(!selected_->Contains(hit))SelectTime(hit,(ModifierKeys&Keys::Control)==Keys::Control);dragging_=true;}else{if((ModifierKeys&Keys::Control)!=Keys::Control)selected_->Clear();boxing_=true;}}dirty_=true;Capture=true;Invalidate();
    }
    void KeyframeStrip::OnMouseMove(MouseEventArgs^ e){Control::OnMouseMove(e);current_=e->X;if(scrubbing_)session_->Seek(TimeAt(e->X));if(dragging_)delta_=TimeAt(e->X)-anchorTime_;if(dragging_||boxing_)Invalidate();}
    void KeyframeStrip::OnMouseUp(MouseEventArgs^ e){Control::OnMouseUp(e);try{if(dragging_&&Math::Abs(delta_)>1e-8){if(revision_!=session_->EditRevision)throw gcnew InvalidOperationException("Animation changed during key dragging.");MoveSelected(delta_,clone_);}if(boxing_)for each(double t in KeyTimes)if(X(t)>=Math::Min(anchor_,current_)&&X(t)<=Math::Max(anchor_,current_))selected_->Add(t);}catch(Exception^ error){Status(error->Message);}dragging_=boxing_=scrubbing_=false;Capture=false;dirty_=true;Invalidate();}
    void KeyframeStrip::OnMouseCaptureChanged(EventArgs^ e){Control::OnMouseCaptureChanged(e);if(!Capture){dragging_=boxing_=scrubbing_=false;dirty_=true;Invalidate();}}
    void KeyframeStrip::OnMouseDoubleClick(MouseEventArgs^ e){Control::OnMouseDoubleClick(e);OpenEditor(this,EventArgs::Empty);}
    void KeyframeStrip::MoveSelected(double delta,bool clone){
        if(Double::IsNaN(delta)||Double::IsInfinity(delta))throw gcnew ArgumentException("Invalid key movement.");if(session_->Animation==nullptr||selected_->Count==0)return;auto names=gcnew List<String^>();for each(auto c in session_->Animation->Curves)if(EditableTrack(c))for each(auto k in c->Keys)if(selected_->Contains(k->Time)){if(c->Locked)throw gcnew InvalidOperationException("A selected track is locked.");names->Add(c->Channel);break;}
        auto before=session_->CaptureNamedCurves(names->ToArray());auto after=gcnew Dictionary<String^,FacialCurve^>();
        for each(auto entry in before){auto curve=FacialAnimationGenerator::Copy(entry.Value);auto keys=gcnew List<FacialKey^>();auto moving=FacialAnimationGenerator::Copy(entry.Value);for each(auto key in moving->Keys)if(selected_->Contains(key->Time)){key->Time+=delta;if(key->Time<0||key->Time>session_->Animation->Duration)throw gcnew InvalidOperationException("Keys must stay within the animation duration.");keys->Add(key);}
            if(!clone)for(int i=curve->Keys->Count-1;i>=0;--i)if(selected_->Contains(curve->Keys[i]->Time))curve->Keys->RemoveAt(i);
            for each(auto key in keys){int index=0;while(index<curve->Keys->Count&&curve->Keys[index]->Time<key->Time-1e-8)++index;if(index<curve->Keys->Count&&Math::Abs(curve->Keys[index]->Time-key->Time)<1e-8)throw gcnew InvalidOperationException("A key already occupies the destination time.");curve->Keys->Insert(index,key);}curve->Manual=true;after[entry.Key]=curve;
        }session_->CommitNamedCurves(before,after);auto moved=gcnew HashSet<double>();for each(double t in selected_)moved->Add(t+delta);selected_=moved;dirty_=true;Invalidate();
    }
    void KeyframeStrip::DeleteSelected(){if(session_->Animation==nullptr||selected_->Count==0)return;auto names=gcnew List<String^>();for each(auto curve in session_->Animation->Curves)if(EditableTrack(curve))for each(auto key in curve->Keys)if(selected_->Contains(key->Time)){if(curve->Locked)throw gcnew InvalidOperationException("A selected track is locked.");names->Add(curve->Channel);break;}auto before=session_->CaptureNamedCurves(names->ToArray());auto after=gcnew Dictionary<String^,FacialCurve^>();for each(auto entry in before){auto copy=FacialAnimationGenerator::Copy(entry.Value);for(int i=copy->Keys->Count-1;i>=0;--i)if(selected_->Contains(copy->Keys[i]->Time))copy->Keys->RemoveAt(i);copy->Manual=true;after[entry.Key]=copy;}session_->CommitNamedCurves(before,after);selected_->Clear();Invalidate();}
    void KeyframeStrip::DeleteClick(Object^,EventArgs^){try{DeleteSelected();}catch(Exception^ e){Status(e->Message);}}
    void KeyframeStrip::ClearClick(Object^,EventArgs^){ClearRequested(this,EventArgs::Empty);}
    void KeyframeStrip::EditorClick(Object^,EventArgs^){OpenEditor(this,EventArgs::Empty);}
    void KeyframeStrip::OnKeyDown(KeyEventArgs^ e){Control::OnKeyDown(e);if(e->KeyCode==Keys::Delete){DeleteClick(nullptr,EventArgs::Empty);e->Handled=true;}if(e->KeyCode==Keys::Escape){dragging_=boxing_=scrubbing_=false;Capture=false;Invalidate();}if(e->Control&&e->KeyCode==Keys::Z)session_->Undo();if(e->Control&&e->KeyCode==Keys::Y)session_->Redo();}
    static NumericUpDown^ TimeNumber(TableLayoutPanel^ grid,String^ label,int row,double value){auto text=gcnew Label();text->Text=label;text->AutoSize=true;text->Anchor=AnchorStyles::Left;grid->Controls->Add(text,0,row);auto field=gcnew OdysseyNumericUpDown();field->Maximum=5184000;field->DecimalPlaces=0;field->Value=Decimal(value);field->Dock=DockStyle::Fill;grid->Controls->Add(field,1,row);return field;}
    TimeConfigurationForm::TimeConfigurationForm(Application::DocumentSession^ session){
        session_=session;boundProject_=session_->Project;boundLine_=session_->SelectedLine;Text="Time Configuration — OdysseyLipSync";ClientSize=Drawing::Size(420,410);MinimumSize=Drawing::Size(440,450);StartPosition=FormStartPosition::CenterParent;AutoScaleMode=System::Windows::Forms::AutoScaleMode::Dpi;
        auto grid=gcnew OdysseyTableLayoutPanel();grid->Dock=DockStyle::Fill;grid->Padding=System::Windows::Forms::Padding(12);grid->ColumnCount=2;grid->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Percent,55));grid->ColumnStyles->Add(gcnew ColumnStyle(SizeType::Percent,45));Controls->Add(grid);
        for(int i=0;i<11;++i)grid->RowStyles->Add(gcnew RowStyle(SizeType::Absolute,32));grid->RowCount=12;grid->RowStyles->Add(gcnew RowStyle(SizeType::Percent,100));
        auto labels=gcnew array<String^>{"Animation FPS","Time display","Playback speed"};auto combos=gcnew array<ComboBox^>(3);for(int i=0;i<3;++i){auto l=gcnew Label();l->Text=labels[i];l->AutoSize=true;l->Anchor=AnchorStyles::Left;grid->Controls->Add(l,0,i);auto c=gcnew OdysseyComboBox();c->DropDownStyle=ComboBoxStyle::DropDownList;c->Dock=DockStyle::Fill;grid->Controls->Add(c,1,i);combos[i]=c;}
        fps_=combos[0];fps_->Items->AddRange(gcnew array<Object^>{"30","60"});fps_->SelectedIndex=session_->Project->FramesPerSecond==30?0:1;display_=combos[1];display_->Items->AddRange(gcnew array<Object^>{"Seconds","Frames","Timecode"});display_->SelectedIndex=session_->TimeDisplay;speed_=combos[2];speed_->Items->AddRange(gcnew array<Object^>{"0.5×","1×","2×"});speed_->SelectedIndex=session_->PlaybackRate<1?0:session_->PlaybackRate>1?2:1;
        int fps=session_->Project->FramesPerSecond;start_=TimeNumber(grid,"Start frame",3,Math::Round(session_->RangeStart*fps));end_=TimeNumber(grid,"End frame",4,Math::Round(session_->RangeEnd*fps));current_=TimeNumber(grid,"Current frame",5,Math::Round(session_->Position*fps));summary_=gcnew Label();summary_->Dock=DockStyle::Fill;grid->Controls->Add(summary_,0,6);grid->SetColumnSpan(summary_,2);
        loop_=gcnew OdysseyCheckBox();loop_->Text="Loop playback";loop_->Checked=session_->LoopPlayback;loop_->Dock=DockStyle::Fill;grid->Controls->Add(loop_,0,7);grid->SetColumnSpan(loop_,2);range_=gcnew OdysseyCheckBox();range_->Text="Play active range";range_->Checked=session_->RangePlayback;range_->Dock=DockStyle::Fill;grid->Controls->Add(range_,0,8);grid->SetColumnSpan(range_,2);
        auto apply=gcnew OdysseyButton();apply->Text="Apply";apply->Click+=gcnew EventHandler(this,&TimeConfigurationForm::ApplyTime);grid->Controls->Add(apply,1,9);error_=gcnew Label();error_->Dock=DockStyle::Fill;grid->Controls->Add(error_,0,10);grid->SetColumnSpan(error_,2);grid->SetRowSpan(error_,2);start_->ValueChanged+=gcnew EventHandler(this,&TimeConfigurationForm::Summary);end_->ValueChanged+=gcnew EventHandler(this,&TimeConfigurationForm::Summary);fps_->SelectedIndexChanged+=gcnew EventHandler(this,&TimeConfigurationForm::Summary);Summary(nullptr,EventArgs::Empty);OdysseyThemeManager::Apply(this);
    }
    void TimeConfigurationForm::Summary(Object^,EventArgs^){summary_->Text=String::Format("Length: {0} frames  •  Frame count: {1}",end_->Value-start_->Value,end_->Value-start_->Value+1);}
    void TimeConfigurationForm::ApplyTime(Object^,EventArgs^){try{if(boundProject_!=session_->Project||boundLine_!=session_->SelectedLine)throw gcnew InvalidOperationException("The recording changed. Reopen Time Configuration.");int fps=Int32::Parse(fps_->Text);session_->ConfigureTimeline(fps,display_->SelectedIndex,Decimal::ToDouble(start_->Value)/fps,Decimal::ToDouble(end_->Value)/fps,speed_->SelectedIndex==0?.5:speed_->SelectedIndex==2?2:1,loop_->Checked,range_->Checked);session_->Seek(Decimal::ToDouble(current_->Value)/fps);boundLine_=session_->SelectedLine;error_->Text="Time settings applied.";}catch(Exception^ e){error_->Text=e->Message;}}
    KeyframeBar::KeyframeBar(Application::DocumentSession^ session){
        session_=session;Name="workspace-keyframe-bar";Dock=DockStyle::Fill;Margin=System::Windows::Forms::Padding(3,0,3,0);strip_=gcnew KeyframeStrip(session);Controls->Add(strip_);
        strip_->ClearRequested+=gcnew EventHandler(this,&KeyframeBar::ClearClick);
        strip_->OpenEditor+=gcnew EventHandler(this,&KeyframeBar::Editor);strip_->Status+=gcnew Action<String^>(this,&KeyframeBar::Feedback);
    }
    KeyframeBar::~KeyframeBar(){delete timeWindow_;}
    void KeyframeBar::ShowTimeConfiguration(){if(timeWindow_==nullptr||timeWindow_->IsDisposed)timeWindow_=gcnew TimeConfigurationForm(session_);if(!timeWindow_->Visible)timeWindow_->Show(FindForm());timeWindow_->Activate();}
    void KeyframeBar::ClearClick(Object^,EventArgs^){ClearRequested(this,EventArgs::Empty);}
    void KeyframeBar::Editor(Object^,EventArgs^){OpenAnimation(this,EventArgs::Empty);}
    void KeyframeBar::Feedback(String^ text){Status(text);}
}}
