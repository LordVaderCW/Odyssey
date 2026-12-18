#include "AnimationGraphControl.h"
using namespace System::ComponentModel;
namespace OdysseyLipSync { namespace Controls {
    AnimationGraphControl::AnimationGraphControl(Application::DocumentSession^ session)
    {
        session_=session;key_=-1;group_=gcnew Dictionary<int,HashSet<int>^>();groupOrigins_=gcnew Dictionary<int,Dictionary<int,Tuple<double,double>^>^>();channelIds_=gcnew List<int>();zoom_=vertical_=1;selected_=gcnew HashSet<int>();origins_=gcnew Dictionary<int,Tuple<double,double>^>();dirtyPlot_=true;
        Dock=DockStyle::Fill;TabStop=true;BackColor=Color::FromArgb(30,34,40);
        SetStyle(ControlStyles::AllPaintingInWmPaint|ControlStyles::UserPaint|ControlStyles::OptimizedDoubleBuffer|ControlStyles::ResizeRedraw|ControlStyles::Selectable,true);
        auto trackPanel=gcnew Panel();trackPanel->Dock=DockStyle::Left;trackPanel->Width=190;Controls->Add(trackPanel);
        channels_=gcnew ListBox();channels_->Dock=DockStyle::Fill;channels_->DrawMode=DrawMode::OwnerDrawFixed;channels_->ItemHeight=24;channels_->DrawItem+=gcnew DrawItemEventHandler(this,&AnimationGraphControl::DrawTrack);channels_->Width=190;channels_->BackColor=BackColor;channels_->ForeColor=Color::Gainsboro;channels_->HorizontalScrollbar=true;channels_->IntegralHeight=false;
        channels_->SelectedIndexChanged+=gcnew EventHandler(this,&AnimationGraphControl::SelectChannel);trackPanel->Controls->Add(channels_);
        search_=gcnew TextBox();search_->Dock=DockStyle::Top;search_->Height=24;search_->BackColor=Color::FromArgb(40,45,53);search_->ForeColor=Color::WhiteSmoke;search_->AccessibleName="Search animation tracks";search_->TextChanged+=gcnew EventHandler(this,&AnimationGraphControl::FilterTracks);trackPanel->Controls->Add(search_);
        auto trackTitle=gcnew Label();trackTitle->Text="TRACKS   •   search below";trackTitle->Dock=DockStyle::Top;trackTitle->Height=22;trackTitle->ForeColor=Color::Silver;trackPanel->Controls->Add(trackTitle);
        auto bar=gcnew ToolStrip();bar->BackColor=Color::FromArgb(42,47,55);bar->ForeColor=Color::Gainsboro;bar->Renderer=gcnew ToolStripProfessionalRenderer();bar->Dock=DockStyle::Top;bar->GripStyle=ToolStripGripStyle::Hidden;
        dope_=gcnew ToolStripButton("Dope sheet");dope_->CheckOnClick=true;dope_->CheckedChanged+=gcnew EventHandler(this,&AnimationGraphControl::ViewChanged);bar->Items->Add(dope_);
        overlay_=gcnew ToolStripButton("Overlay");overlay_->CheckOnClick=true;overlay_->ToolTipText="Show filtered source tracks together in their track colors.";overlay_->CheckedChanged+=gcnew EventHandler(this,&AnimationGraphControl::ViewChanged);bar->Items->Add(overlay_);
        auto fit=gcnew ToolStripButton("Fit");fit->Click+=gcnew EventHandler(this,&AnimationGraphControl::FitTimeline);bar->Items->Add(fit);
        auto detail=gcnew ToolStripButton("8 seconds");detail->Tag="detail";detail->Click+=gcnew EventHandler(this,&AnimationGraphControl::FitTimeline);bar->Items->Add(detail);
        follow_=gcnew ToolStripButton("Follow");follow_->CheckOnClick=true;follow_->Checked=true;bar->Items->Add(follow_);
        boxTool_=gcnew ToolStripButton("Box select");boxTool_->CheckOnClick=true;boxTool_->ToolTipText="Drag a box around keys. Shift adds to the selection.";bar->Items->Add(boxTool_);
        snap_=gcnew ToolStripButton("Snap frames");snap_->CheckOnClick=true;snap_->Checked=true;bar->Items->Add(snap_);
        mode_=gcnew ToolStripComboBox();mode_->DropDownStyle=ComboBoxStyle::DropDownList;mode_->AutoSize=false;mode_->Width=115;
        for each(String^ name in Enum::GetNames(FacialInterpolation::typeid))mode_->Items->Add(name);
        mode_->SelectedIndexChanged+=gcnew EventHandler(this,&AnimationGraphControl::ChangeMode);bar->Items->Add(mode_);
        auto properties=gcnew ToolStripButton("Key values...");properties->Click+=gcnew EventHandler(this,&AnimationGraphControl::EditKey);bar->Items->Add(properties);Controls->Add(bar);
        auto values=gcnew ToolStrip();values->AutoSize=false;values->Height=23;values->BackColor=bar->BackColor;values->ForeColor=Color::Gainsboro;values->GripStyle=ToolStripGripStyle::Hidden;values->Dock=DockStyle::None;values->Location=Point(195,25);values->Anchor=AnchorStyles::Top|AnchorStyles::Left|AnchorStyles::Right;values->Width=600;
        values->Items->Add("Time (s)");timeBox_=gcnew ToolStripTextBox();timeBox_->AutoSize=false;timeBox_->Width=75;timeBox_->KeyDown+=gcnew KeyEventHandler(this,&AnimationGraphControl::NumericKey);values->Items->Add(timeBox_);values->Items->Add("Value");valueBox_=gcnew ToolStripTextBox();valueBox_->AutoSize=false;valueBox_->Width=60;valueBox_->KeyDown+=gcnew KeyEventHandler(this,&AnimationGraphControl::NumericKey);values->Items->Add(valueBox_);
        for each(String^ name in gcnew array<String^>{"Auto tangents","Flat tangents","Linear"}){auto b=gcnew ToolStripButton(name);b->Tag=name;b->Click+=gcnew EventHandler(this,&AnimationGraphControl::Tangent);values->Items->Add(b);}Controls->Add(values);
        sampler_=gcnew BackgroundWorker();sampler_->DoWork+=gcnew DoWorkEventHandler(this,&AnimationGraphControl::Sample);sampler_->RunWorkerCompleted+=gcnew RunWorkerCompletedEventHandler(this,&AnimationGraphControl::Sampled);sampleTimer_=gcnew System::Windows::Forms::Timer();sampleTimer_->Interval=16;sampleTimer_->Tick+=gcnew EventHandler(this,&AnimationGraphControl::StartSampling);

        menu_=gcnew System::Windows::Forms::ContextMenuStrip();auto interpolation=gcnew ToolStripMenuItem("Interpolation");
        for each(String^ name in Enum::GetNames(FacialInterpolation::typeid)){auto item=gcnew ToolStripMenuItem(name);item->Tag=Enum::Parse(FacialInterpolation::typeid,name);item->Click+=gcnew EventHandler(this,&AnimationGraphControl::ChangeMode);interpolation->DropDownItems->Add(item);}menu_->Items->Add(interpolation);
        menu_->Items->Add("Key values / Bezier handles...",nullptr,gcnew EventHandler(this,&AnimationGraphControl::EditKey));
        menu_->Items->Add("Select all keys",nullptr,gcnew EventHandler(this,&AnimationGraphControl::SelectAll));menu_->Items->Add("Delete selected keys",nullptr,gcnew EventHandler(this,&AnimationGraphControl::DeleteSelection));
        session_->CurvesChanged+=gcnew EventHandler(this,&AnimationGraphControl::RefreshData);session_->Changed+=gcnew EventHandler(this,&AnimationGraphControl::RefreshData);session_->PositionChanged+=gcnew EventHandler(this,&AnimationGraphControl::RefreshPosition);RefreshData(this,EventArgs::Empty);
    }
    AnimationGraphControl::~AnimationGraphControl(){closing_=true;sampleTimer_->Stop();delete sampleTimer_;session_->CurvesChanged-=gcnew EventHandler(this,&AnimationGraphControl::RefreshData);session_->Changed-=gcnew EventHandler(this,&AnimationGraphControl::RefreshData);session_->PositionChanged-=gcnew EventHandler(this,&AnimationGraphControl::RefreshPosition);delete plot_;delete menu_;}
    int AnimationGraphControl::PlotWidth(){return Math::Max(1,Width-200);}
    void AnimationGraphControl::Redraw(){dirtyPlot_=true;++sampleVersion_;if(sampleTimer_!=nullptr&&!closing_)sampleTimer_->Start();Invalidate();}
    void AnimationGraphControl::ClearSelection(){group_->Clear();selected_=gcnew HashSet<int>();key_=-1;}
    void AnimationGraphControl::ActivateTrack(int index){curve_=index;if(!group_->ContainsKey(index))group_->Add(index,gcnew HashSet<int>());selected_=group_[index];key_=-1;for each(int i in selected_){key_=i;break;}}
    void AnimationGraphControl::SelectChannel(Object^,EventArgs^){if(listing_||channels_->SelectedIndex<0)return;Commit();ClearSelection();ActivateTrack(channelIds_[channels_->SelectedIndex]);UpdateMode();Redraw();}
    Color AnimationGraphControl::TrackColor(int index){array<Color>^ colors=gcnew array<Color>{Color::Turquoise,Color::Salmon,Color::LightGreen,Color::Gold,Color::CornflowerBlue,Color::Orchid};return colors[Math::Abs(index)%colors->Length];}
    void AnimationGraphControl::DrawTrack(Object^,DrawItemEventArgs^ e){if(e->Index<0||e->Index>=channelIds_->Count)return;int index=channelIds_[e->Index];auto c=session_->Animation->Curves[index];auto brush=gcnew SolidBrush((e->State&DrawItemState::Selected)==DrawItemState::Selected?Color::FromArgb(53,72,88):BackColor);e->Graphics->FillRectangle(brush,e->Bounds);delete brush;brush=gcnew SolidBrush(TrackColor(index));e->Graphics->FillRectangle(brush,e->Bounds.X+3,e->Bounds.Y+6,3,12);delete brush;TextRenderer::DrawText(e->Graphics,safe_cast<String^>(channels_->Items[e->Index]),Font,Rectangle(e->Bounds.X+12,e->Bounds.Y+3,e->Bounds.Width-12,20),c->Visible?TrackColor(index):Color::Gray,TextFormatFlags::EndEllipsis);if(dope_->Checked)Invalidate();}
    void AnimationGraphControl::FilterTracks(Object^,EventArgs^){if(dragging_)Commit();listing_=true;channels_->BeginUpdate();channels_->Items->Clear();channelIds_->Clear();auto a=session_->Animation;if(a!=nullptr)for(int i=0;i<a->Curves->Count;++i){auto c=a->Curves[i];if(c->Channel->IndexOf(search_->Text,StringComparison::OrdinalIgnoreCase)<0)continue;channelIds_->Add(i);channels_->Items->Add(c->Channel->Replace("CTRL_expressions_","FDS: ")+(c->Locked?" [L]":c->Manual?" *":""));}int found=channelIds_->IndexOf(curve_);if(found>=0)channels_->SelectedIndex=found;else if(channelIds_->Count>0){channels_->SelectedIndex=0;ActivateTrack(channelIds_[0]);}channels_->EndUpdate();listing_=false;UpdateMode();Redraw();}
    void AnimationGraphControl::ViewChanged(Object^,EventArgs^){Commit();Redraw();}
    int AnimationGraphControl::DopeTrackAt(int y){int row=channels_->TopIndex+(y-70)/24;return row>=0&&row<channelIds_->Count?channelIds_[row]:-1;}
    PointF AnimationGraphControl::TrackKeyPoint(int track,FacialKey^ key){PointF p=KeyPoint(key);if(dope_->Checked)p.Y=static_cast<float>(82+(channelIds_->IndexOf(track)-channels_->TopIndex)*24);return p;}
    Application::CurveEditState^ AnimationGraphControl::BeginSelectionEdit(){auto indices=gcnew List<int>();for each(auto pair in group_)if(pair.Value->Count>0&&!session_->Animation->Curves[pair.Key]->Locked)indices->Add(pair.Key);return session_->BeginCurveEdit(indices->ToArray());}
    void AnimationGraphControl::CaptureOrigins(){groupOrigins_->Clear();for each(auto pair in group_)if(!session_->Animation->Curves[pair.Key]->Locked){auto times=gcnew Dictionary<int,Tuple<double,double>^>();for each(int i in pair.Value){auto k=session_->Animation->Curves[pair.Key]->Keys[i];times->Add(i,gcnew Tuple<double,double>(k->Time,k->Value));}groupOrigins_->Add(pair.Key,times);}}
    void AnimationGraphControl::FitTimeline(Object^ sender,EventArgs^){auto button=dynamic_cast<ToolStripButton^>(sender);zoom_=button!=nullptr&&button->Tag!=nullptr?Math::Max(1.0,session_->Duration/8.0):1;vertical_=1;offset_=Math::Max(0.0,Math::Min(session_->Position,session_->Duration-session_->Duration/zoom_));Redraw();}
    void AnimationGraphControl::RefreshData(Object^,EventArgs^)
    {
        if(CurrentCurve()!=displayedCurve_)ClearSelection();dragging_=boxing_=false;Capture=false;auto a=session_->Animation;
        if(a!=nullptr){curve_=Math::Max(0,Math::Min(curve_,a->Curves->Count-1));if(animationId_!=a->DialogueId){animationId_=a->DialogueId;zoom_=Math::Max(1.0,session_->Duration/8);offset_=0;}}
        ActivateTrack(curve_);FilterTracks(nullptr,EventArgs::Empty);displayedCurve_=CurrentCurve();UpdateMode();Redraw();
    }

    void AnimationGraphControl::RefreshPosition(Object^,EventArgs^)
    {
        if(follow_->Checked&&!dragging_&&!boxing_&&!scrubbing_){double span=session_->Duration/zoom_;if(session_->Position<offset_||session_->Position>offset_+span*.9){double next=Math::Max(0.0,Math::Min(session_->Duration-span,session_->Position-span*.15));if(next!=offset_){offset_=next;Redraw();}}}Invalidate();
    }
    FacialCurve^ AnimationGraphControl::CurrentCurve(){return session_->Animation!=nullptr&&curve_>=0&&curve_<session_->Animation->Curves->Count?session_->Animation->Curves[curve_]:nullptr;}
    double AnimationGraphControl::TimeAt(int x){double t=Math::Max(0.0,Math::Min(session_->Duration,offset_+(x-195)*session_->Duration/(PlotWidth()*zoom_)));return snap_->Checked?Math::Round(t*session_->Project->FramesPerSecond)/session_->Project->FramesPerSecond:t;}
    double AnimationGraphControl::ValueAt(int y){return Math::Max(0.0,Math::Min(1.0,(Height-25.0-y)/(Math::Max(1,Height-95)*vertical_)));}
    PointF AnimationGraphControl::KeyPoint(FacialKey^ key){return PointF(static_cast<float>(195+(key->Time-offset_)*PlotWidth()*zoom_/session_->Duration),static_cast<float>(Height-25-key->Value*Math::Max(1,Height-95)*vertical_));}
    PointF AnimationGraphControl::HandlePoint(int direction)
    {
        auto c=CurrentCurve();auto k=c->Keys[key_];double span=direction<0?(key_>0?k->Time-c->Keys[key_-1]->Time:0):(key_+1<c->Keys->Count?c->Keys[key_+1]->Time-k->Time:0);
        double dt=span*(direction<0?-k->InWeight:k->OutWeight);auto temporary=gcnew FacialKey();temporary->Time=k->Time+dt;temporary->Value=k->Value+dt*(direction<0?k->InTangent:k->OutTangent);return KeyPoint(temporary);
    }
    int AnimationGraphControl::HitKey(Point p){auto c=CurrentCurve();if(c==nullptr||!c->Visible)return -1;int hit=-1;double best=100;for(int i=FirstKey(c,offset_+(p.X-205)*session_->Duration/(PlotWidth()*zoom_));i<c->Keys->Count;++i){PointF k=TrackKeyPoint(curve_,c->Keys[i]);if(k.X>p.X+10)break;double dx=k.X-p.X,dy=k.Y-p.Y,d=dx*dx+dy*dy;if(d<best){hit=i;best=d;}}return hit;}
    int AnimationGraphControl::FirstKey(FacialCurve^ curve,double time){int low=0,high=curve->Keys->Count;while(low<high){int mid=low+(high-low)/2;if(curve->Keys[mid]->Time<time)low=mid+1;else high=mid;}return low;}
    void AnimationGraphControl::DrawTrackKeys(Graphics^ g,int track,FacialCurve^ curve,Brush^ brush)
    {
        float lastX=-100,lastY=-100;for(int j=FirstKey(curve,offset_);j<curve->Keys->Count;++j){PointF p=TrackKeyPoint(track,curve->Keys[j]);if(p.X>Width)break;bool selected=group_->ContainsKey(track)&&group_[track]->Contains(j);if(!selected&&Math::Abs(p.X-lastX)<2&&Math::Abs(p.Y-lastY)<2)continue;DrawKey(g,curve->Keys[j],p,selected,brush);lastX=p.X;lastY=p.Y;}
    }
    void AnimationGraphControl::DrawKey(Graphics^ g,FacialKey^ key,PointF p,bool selected,Brush^ brush)
    {
        float r=selected?5.0f:3.0f;Brush^ fill=selected?Brushes::White:brush;
        if(key->Interpolation==FacialInterpolation::Bezier||key->Interpolation==FacialInterpolation::Cubic||key->Interpolation==FacialInterpolation::AutoClamped)g->FillEllipse(fill,p.X-r,p.Y-r,2*r,2*r);
        else if(key->Interpolation==FacialInterpolation::Constant)g->FillRectangle(fill,p.X-r,p.Y-r,2*r,2*r);
        else {array<PointF>^ points=key->Interpolation==FacialInterpolation::Linear?gcnew array<PointF>{PointF(p.X,p.Y-r),PointF(p.X+r,p.Y),PointF(p.X,p.Y+r),PointF(p.X-r,p.Y)}:gcnew array<PointF>{PointF(p.X-r,p.Y-r),PointF(p.X+r,p.Y-r),PointF(p.X,p.Y),PointF(p.X+r,p.Y+r),PointF(p.X-r,p.Y+r),PointF(p.X,p.Y)};g->FillPolygon(fill,points);}
        if(selected)g->DrawEllipse(Pens::Orange,p.X-7,p.Y-7,14.0f,14.0f);
    }
    void AnimationGraphControl::DrawPlot(Graphics^ g)
    {
        g->Clear(BackColor);g->SmoothingMode=System::Drawing::Drawing2D::SmoothingMode::AntiAlias;

        auto c=CurrentCurve();if(c==nullptr){g->DrawString("Create animation to edit its source curves.",Font,Brushes::Gainsboro,200.0f,60.0f);return;}
        g->DrawString((dope_->Checked?"DOPE SHEET  •  drag across rows to select keys  |  ":"CURVES  •  ")+c->Channel+(c->Locked?" [locked]":c->Manual?" (edited)":"")+"   "+selected_->Count.ToString()+" selected",Font,Brushes::Turquoise,195.0f,48.0f);
        float gh=static_cast<float>(Math::Max(1,Height-95)*vertical_);double scale=PlotWidth()*zoom_/session_->Duration;
        for(int i=0;i<=8;++i){float x=195+i*PlotWidth()/8.0f;g->DrawLine(Pens::DimGray,x,70.0f,x,static_cast<float>(Height-25));g->DrawString((offset_+i*session_->Duration/zoom_/8).ToString("F2"),Font,Brushes::Silver,x,static_cast<float>(Height-22));}
        if(!dope_->Checked)for(int i=0;i<=4;++i){float y=Height-25-i*.25f*gh;if(y>=70){g->DrawLine(Pens::DimGray,195.0f,y,static_cast<float>(Width),y);g->DrawString((i*.25).ToString("F2"),Font,Brushes::Gray,196.0f,i==0?y-14:y);}}
        auto saved=g->Save();g->SetClip(Rectangle(195,70,PlotWidth()+5,Math::Max(1,Height-95)));
        if(dope_->Checked)
        {
            for(int row=channels_->TopIndex;row<channelIds_->Count;++row){int index=channelIds_[row];float y=static_cast<float>(70+(row-channels_->TopIndex)*24);if(y>Height-25)break;auto curve=session_->Animation->Curves[index];if((row%2)==0){auto stripe=gcnew SolidBrush(Color::FromArgb(35,40,47));g->FillRectangle(stripe,195.0f,y,static_cast<float>(PlotWidth()),24.0f);delete stripe;}g->DrawLine(Pens::DimGray,195.0f,y+24,static_cast<float>(Width),y+24);if(!curve->Visible)continue;auto brush=gcnew SolidBrush(TrackColor(index));DrawTrackKeys(g,index,curve,brush);delete brush;}
        }
        else
        {
            if(samples_!=nullptr&&displayVersion_==sampleVersion_)for each(auto pair in samples_){auto pen=gcnew Pen(TrackColor(pair.Key),pair.Key==curve_?1.8f:1.0f);g->DrawLines(pen,pair.Value);delete pen;}
            if(c->Visible){auto brush=gcnew SolidBrush(TrackColor(curve_));DrawTrackKeys(g,curve_,c,brush);delete brush;
                if(key_>=0&&key_<c->Keys->Count&&(c->Keys[key_]->Interpolation==FacialInterpolation::Bezier||c->Keys[key_]->Interpolation==FacialInterpolation::Cubic))for(int dir=-1;dir<=1;dir+=2){PointF h=HandlePoint(dir),k=KeyPoint(c->Keys[key_]);g->DrawLine(Pens::Gold,k,h);g->FillEllipse(Brushes::Gold,h.X-4,h.Y-4,8.0f,8.0f);}}
        }
        g->Restore(saved);
        if(session_->SelectedLine!=nullptr)for each(auto marker in session_->SelectedLine->Markers){float x=static_cast<float>(195+(marker->Time-offset_)*scale);if(x>=195&&x<Width){g->DrawLine(Pens::MediumOrchid,x,70.0f,x,static_cast<float>(Height-25));g->DrawString(marker->Name,Font,Brushes::Violet,x+3,70.0f);}}
    }
    void AnimationGraphControl::OnPaint(PaintEventArgs^ e)
    {
        Control::OnPaint(e);if(Width<=0||Height<=0)return;
        if(plot_==nullptr||plot_->Size!=ClientSize){delete plot_;plot_=gcnew Bitmap(Width,Height);Redraw();}
        if(dope_->Checked&&plottedTop_!=channels_->TopIndex){plottedTop_=channels_->TopIndex;dirtyPlot_=true;}
        if(dirtyPlot_){auto g=Graphics::FromImage(plot_);try{DrawPlot(g);dirtyPlot_=false;}finally{delete g;}}
        e->Graphics->DrawImageUnscaled(plot_,0,0);float x=static_cast<float>(195+(session_->Position-offset_)*PlotWidth()*zoom_/session_->Duration);if(x>=195&&x<Width)e->Graphics->DrawLine(Pens::Orange,x,70.0f,x,static_cast<float>(Height));
        if(boxing_){auto brush=gcnew SolidBrush(Color::FromArgb(40,130,190,250));e->Graphics->FillRectangle(brush,box_);delete brush;e->Graphics->DrawRectangle(Pens::LightSkyBlue,box_);}
    }
    void AnimationGraphControl::OnMouseDown(MouseEventArgs^ e)
    {
        Control::OnMouseDown(e);Focus();if(e->Button==System::Windows::Forms::MouseButtons::Middle&&(ModifierKeys&Keys::Control)==Keys::Control){FitTimeline(nullptr,EventArgs::Empty);return;}
        if(e->X<195||e->Y<70)return;auto c=CurrentCurve();if(c==nullptr)return;
        if(dope_->Checked){int index=DopeTrackAt(e->Y);if(index<0)return;ActivateTrack(index);c=CurrentCurve();listing_=true;channels_->SelectedIndex=channelIds_->IndexOf(index);listing_=false;}
        int hit=HitKey(e->Location);
        if(e->Button==System::Windows::Forms::MouseButtons::Right){if(hit>=0&&!selected_->Contains(hit)){selected_->Clear();selected_->Add(hit);key_=hit;}UpdateMode();Redraw();menu_->Show(this,e->Location);return;}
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
        Control::OnMouseMove(e);if(boxing_){box_=Rectangle(Math::Min(boxStart_.X,e->X),Math::Min(boxStart_.Y,e->Y),Math::Abs(e->X-boxStart_.X),Math::Abs(e->Y-boxStart_.Y));Invalidate();return;}if(scrubbing_){session_->Seek(TimeAt(e->X));return;}
        auto c=CurrentCurve();if(!dragging_||c==nullptr||c->Locked||key_<0)return;
        if(handle_!=0)
        {
            auto k=c->Keys[key_];double span=handle_<0?k->Time-c->Keys[key_-1]->Time:c->Keys[key_+1]->Time-k->Time;
            double raw=offset_+(e->X-195)*session_->Duration/(PlotWidth()*zoom_);double dt=handle_*Math::Max(span*.001,Math::Min(span,handle_*(raw-k->Time)));
            double value=(Height-25.0-e->Y)/(Math::Max(1,Height-95)*vertical_);double slope=(value-k->Value)/dt;
            if(handle_<0){k->InWeight=-dt/span;k->InTangent=slope;if(key_>0)c->Keys[key_-1]->Interpolation=FacialInterpolation::Bezier;}else{k->OutWeight=dt/span;k->OutTangent=slope;k->Interpolation=FacialInterpolation::Bezier;}
        }
        else
        {
            double dt=TimeAt(e->X)-dragTime_,dv=dope_->Checked?0:ValueAt(e->Y)-dragValue_,minT=-1e20,maxT=1e20,minV=-1,maxV=1;
            for each(auto track in groupOrigins_){auto curve=session_->Animation->Curves[track.Key];auto selection=group_[track.Key];for each(auto entry in track.Value){int i=entry.Key;auto p=entry.Value;minT=Math::Max(minT,-p->Item1);maxT=Math::Min(maxT,session_->Animation->Duration-p->Item1);minV=Math::Max(minV,-p->Item2);maxV=Math::Min(maxV,1.0-p->Item2);if(i>0&&!selection->Contains(i-1))minT=Math::Max(minT,curve->Keys[i-1]->Time+Math::Min(1e-6,(p->Item1-curve->Keys[i-1]->Time)*.5)-p->Item1);if(i+1<curve->Keys->Count&&!selection->Contains(i+1))maxT=Math::Min(maxT,curve->Keys[i+1]->Time-Math::Min(1e-6,(curve->Keys[i+1]->Time-p->Item1)*.5)-p->Item1);}}
            dt=Math::Max(minT,Math::Min(maxT,dt));dv=Math::Max(minV,Math::Min(maxV,dv));for each(auto track in groupOrigins_){auto curve=session_->Animation->Curves[track.Key];for each(auto entry in track.Value){curve->Keys[entry.Key]->Time=entry.Value->Item1+dt;curve->Keys[entry.Key]->Value=entry.Value->Item2+dv;}if(track.Value->Count>0)curve->Manual=true;}
        }
        c->Manual=true;Redraw();
    }
    void AnimationGraphControl::Commit()
    {
        dragging_=false;scrubbing_=false;handle_=0;Capture=false;
        if(before_!=nullptr){auto selection=gcnew List<int>(selected_);int active=key_;auto before=before_;before_=nullptr;session_->CommitCurveEdit(before);auto c=CurrentCurve();if(c!=nullptr){for each(int i in selection)if(i<c->Keys->Count)selected_->Add(i);key_=active<c->Keys->Count?active:-1;}UpdateMode();Redraw();}
    }
    void AnimationGraphControl::OnMouseUp(MouseEventArgs^ e)
    {
        Control::OnMouseUp(e);if(boxing_){auto c=CurrentCurve();if(c!=nullptr){auto indices=dope_->Checked?channelIds_:gcnew List<int>(gcnew array<int>{curve_});for each(int index in indices){auto curve=session_->Animation->Curves[index];if(!curve->Visible)continue;if(!group_->ContainsKey(index))group_->Add(index,gcnew HashSet<int>());for(int i=0;i<curve->Keys->Count;++i)if(box_.Contains(Point::Round(TrackKeyPoint(index,curve->Keys[i]))))group_[index]->Add(i);}ActivateTrack(curve_);}boxing_=false;UpdateMode();Redraw();}Commit();
    }

    void AnimationGraphControl::OnMouseCaptureChanged(EventArgs^ e){Control::OnMouseCaptureChanged(e);if(!Capture){boxing_=false;if(dragging_||scrubbing_)Commit();}}
    void AnimationGraphControl::OnMouseDoubleClick(MouseEventArgs^ e)
    {
        Control::OnMouseDoubleClick(e);Commit();auto c=CurrentCurve();if(e->Button!=System::Windows::Forms::MouseButtons::Left||c==nullptr||c->Locked||e->Y<70||e->X<195)return;
        double time=Math::Min(session_->Animation->Duration,TimeAt(e->X));int i=0;while(i<c->Keys->Count&&c->Keys[i]->Time<time)++i;if(i<c->Keys->Count&&Math::Abs(c->Keys[i]->Time-time)<1e-8)return;
        before_=session_->BeginCurveEdit(gcnew array<int>{curve_});auto k=gcnew FacialKey();k->Time=time;k->Value=dope_->Checked?c->Evaluate(time):ValueAt(e->Y);k->Interpolation=session_->Project->GenerationInterpolation;c->Keys->Insert(i,k);c->Manual=true;selected_->Clear();selected_->Add(i);key_=i;Commit();
    }
    void AnimationGraphControl::UpdateMode(){updating_=true;auto c=CurrentCurve();mode_->Enabled=c!=nullptr&&!c->Locked&&selected_->Count>0;mode_->SelectedIndex=c!=nullptr&&key_>=0&&key_<c->Keys->Count?static_cast<int>(c->Keys[key_]->Interpolation):-1;bool selected=c!=nullptr&&key_>=0&&key_<c->Keys->Count;timeBox_->Enabled=selected&&!c->Locked;valueBox_->Enabled=timeBox_->Enabled;timeBox_->Text=selected?c->Keys[key_]->Time.ToString("0.0000"):"";valueBox_->Text=selected?c->Keys[key_]->Value.ToString("0.0000"):"";updating_=false;}
    void AnimationGraphControl::ApplyMode(FacialInterpolation mode){if(CurrentCurve()==nullptr)return;before_=BeginSelectionEdit();for each(auto track in before_->Curves){auto c=session_->Animation->Curves[track.Key];for each(int i in group_[track.Key])c->SetInterpolation(i,mode);c->Manual=true;}Commit();}
    void AnimationGraphControl::ChangeMode(Object^ sender,EventArgs^){if(updating_)return;auto item=dynamic_cast<ToolStripMenuItem^>(sender);if(item!=nullptr)ApplyMode(safe_cast<FacialInterpolation>(item->Tag));else if(mode_->SelectedIndex>=0)ApplyMode(static_cast<FacialInterpolation>(mode_->SelectedIndex));}
    void AnimationGraphControl::CycleSelection(){auto c=CurrentCurve();if(c!=nullptr&&key_>=0)ApplyMode(static_cast<FacialInterpolation>((static_cast<int>(c->Keys[key_]->Interpolation)+1)%Enum::GetValues(FacialInterpolation::typeid)->Length));}
    void AnimationGraphControl::SelectAll(Object^,EventArgs^){auto c=CurrentCurve();ClearSelection();ActivateTrack(curve_);if(c!=nullptr)for(int i=0;i<c->Keys->Count;++i)selected_->Add(i);key_=selected_->Count>0?0:-1;UpdateMode();Redraw();}
    void AnimationGraphControl::DeleteSelection(Object^,EventArgs^){if(CurrentCurve()==nullptr)return;before_=BeginSelectionEdit();for each(auto track in before_->Curves){auto c=session_->Animation->Curves[track.Key];for(int i=c->Keys->Count-1;i>=0;--i)if(group_[track.Key]->Contains(i))c->Keys->RemoveAt(i);c->Manual=true;}ClearSelection();ActivateTrack(curve_);Commit();}
    void AnimationGraphControl::EditKey(Object^,EventArgs^)
    {
        auto c=CurrentCurve();if(c==nullptr||c->Locked||key_<0)return;auto k=c->Keys[key_];auto copy=gcnew FacialKey();copy->Time=k->Time;copy->Value=k->Value;copy->Interpolation=k->Interpolation;copy->InTangent=k->InTangent;copy->OutTangent=k->OutTangent;copy->InWeight=k->InWeight;copy->OutWeight=k->OutWeight;
        auto dialog=gcnew Form();dialog->Text="Key values and Bezier handles";dialog->Size=Drawing::Size(400,400);dialog->StartPosition=FormStartPosition::CenterParent;auto grid=gcnew PropertyGrid();grid->Dock=DockStyle::Fill;grid->SelectedObject=copy;dialog->Controls->Add(grid);auto ok=gcnew Button();ok->Text="Apply";ok->Dock=DockStyle::Bottom;ok->DialogResult=DialogResult::OK;dialog->Controls->Add(ok);dialog->AcceptButton=ok;
        if(dialog->ShowDialog(FindForm())==DialogResult::OK){if(copy->Time<0||copy->Time>session_->Animation->Duration||(key_>0&&copy->Time<=c->Keys[key_-1]->Time)||(key_+1<c->Keys->Count&&copy->Time>=c->Keys[key_+1]->Time)||copy->Value<0||copy->Value>1||Double::IsNaN(copy->Time)||Double::IsNaN(copy->Value)||Double::IsInfinity(copy->Time)||Double::IsInfinity(copy->Value)||copy->InWeight<.001||copy->InWeight>1||copy->OutWeight<.001||copy->OutWeight>1||Double::IsNaN(copy->InWeight)||Double::IsNaN(copy->OutWeight)||Double::IsNaN(copy->InTangent)||Double::IsNaN(copy->OutTangent)||Double::IsInfinity(copy->InTangent)||Double::IsInfinity(copy->OutTangent))MessageBox::Show(dialog,"Keep time between neighbouring keys, value in 0–1, and handle weights in 0.001–1.");else{before_=session_->BeginCurveEdit(gcnew array<int>{curve_});c->Keys[key_]=copy;c->Manual=true;Commit();}}delete dialog;
    }
    bool AnimationGraphControl::IsInputKey(Keys data){return data==Keys::Delete||data==Keys::I||Control::IsInputKey(data);}
    void AnimationGraphControl::OnMouseWheel(MouseEventArgs^ e)
    {
        Control::OnMouseWheel(e);double anchor=TimeAt(e->X),factor=e->Delta>0?1.25:.8;
        if((ModifierKeys&(Keys::Control|Keys::Shift))==(Keys::Control|Keys::Shift))offset_+=(e->Delta>0?-1:1)*session_->Duration/zoom_*.1;
        else if((ModifierKeys&Keys::Control)==Keys::Control){zoom_=Math::Max(1.0,Math::Min(256.0,zoom_*factor));offset_=anchor-(e->X-195)*session_->Duration/(PlotWidth()*zoom_);}
        else if((ModifierKeys&Keys::Shift)==Keys::Shift)vertical_=Math::Max(.25,Math::Min(8.0,vertical_*factor));else offset_+=(e->Delta>0?-1:1)*session_->Duration/zoom_*.1;
        offset_=Math::Max(0.0,Math::Min(session_->Duration-session_->Duration/zoom_,offset_));Redraw();
    }
    void AnimationGraphControl::OnKeyDown(KeyEventArgs^ e)
    {
        Control::OnKeyDown(e);if(e->KeyCode==Keys::M){Commit();session_->AddMarker();e->Handled=true;return;}
        if(e->Control&&e->KeyCode==Keys::A){SelectAll(nullptr,EventArgs::Empty);e->Handled=true;return;}
        if(e->KeyCode==Keys::Escape&&before_!=nullptr){auto before=before_;before_=nullptr;dragging_=boxing_=false;Capture=false;session_->CancelCurveEdit(before);e->Handled=true;return;}
        if(session_->Animation!=nullptr&&(e->KeyCode==Keys::PageDown||e->KeyCode==Keys::PageUp)){channels_->SelectedIndex=Math::Max(0,Math::Min(channels_->Items->Count-1,channels_->SelectedIndex+(e->KeyCode==Keys::PageDown?1:-1)));e->Handled=true;return;}
        auto c=CurrentCurve();if(c==nullptr)return;if(e->KeyCode==Keys::V||e->KeyCode==Keys::L){before_=session_->BeginCurveEdit(gcnew array<int>{curve_});if(e->KeyCode==Keys::V)c->Visible=!c->Visible;else c->Locked=!c->Locked;Commit();e->Handled=true;return;}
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
        auto curves=gcnew Dictionary<int,FacialCurve^>();for each(int index in channelIds_){auto c=session_->Animation->Curves[index];if(c->Visible&&(index==curve_||(overlay_->Checked&&!c->RigBaked)))curves->Add(index,FacialAnimationGenerator::Copy(c));}
        sampler_->RunWorkerAsync(gcnew array<Object^>{sampleVersion_,curves,PlotWidth(),Height,offset_,zoom_,vertical_,session_->Duration});
    }
    void AnimationGraphControl::Sample(Object^,DoWorkEventArgs^ e)
    {
        auto args=safe_cast<array<Object^>^>(e->Argument);auto curves=safe_cast<Dictionary<int,FacialCurve^>^>(args[1]);int width=safe_cast<int>(args[2]),height=safe_cast<int>(args[3]);double offset=safe_cast<double>(args[4]),zoom=safe_cast<double>(args[5]),vertical=safe_cast<double>(args[6]),duration=safe_cast<double>(args[7]);auto result=gcnew Dictionary<int,array<PointF>^>();
        for each(auto pair in curves){auto points=gcnew array<PointF>(Math::Max(2,width));for(int x=0;x<points->Length;++x)points[x]=PointF(static_cast<float>(195+x),static_cast<float>(height-25-pair.Value->Evaluate(offset+x*duration/(width*zoom))*Math::Max(1,height-95)*vertical));result->Add(pair.Key,points);}e->Result=gcnew array<Object^>{args[0],result};
    }
    void AnimationGraphControl::Sampled(Object^,RunWorkerCompletedEventArgs^ e)
    {
        if(closing_||IsDisposed)return;if(e->Error==nullptr){auto r=safe_cast<array<Object^>^>(e->Result);if(safe_cast<int>(r[0])==sampleVersion_){samples_=safe_cast<Dictionary<int,array<PointF>^>^>(r[1]);displayVersion_=sampleVersion_;dirtyPlot_=true;Invalidate();}}else{displayVersion_=sampleVersion_;}StartSampling(nullptr,EventArgs::Empty);
    }
}}
