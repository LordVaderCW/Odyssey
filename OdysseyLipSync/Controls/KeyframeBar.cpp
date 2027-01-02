#include "KeyframeBar.h"
#include "TimelineRuler.h"
#include "TimelineControl.h"
using namespace OdysseyLipSync::UI;
using namespace Odyssey::Classes::Systems::Dialogue::Animation;
namespace OdysseyLipSync { namespace Controls {
    static bool EditableTrack(FacialCurve^ curve){
        return !curve->Channel->StartsWith("ODYSSEY_axis_")&&!curve->Channel->StartsWith("ODYSSEY_direction_")&&curve->Channel!="ODYSSEY_directions_disabled";
    }
    // The rig also has scalar facial controls. Only assign a spatial axis where
    // the channel actually describes a direction in the preview.
    enum KeyMask { AxisX=1,AxisY=2,AxisZ=4,Recorded=8 };
    static int AxisFor(String^ channel){
        if(channel->EndsWith("_enabled")||channel->StartsWith("ODYSSEY_influence_"))return 0;
        auto match=System::Text::RegularExpressions::Regex::Match(channel,
            "(?:^|[._ :/]|position|translation|rotation|scale|rotate|translate|pos|rot)([xyz])$",
            System::Text::RegularExpressions::RegexOptions::IgnoreCase|System::Text::RegularExpressions::RegexOptions::CultureInvariant);
        if(match->Success)return 1<<(Char::ToUpperInvariant(channel[channel->Length-1])-'X');
        auto name=channel->Substring(channel->LastIndexOf('_')+1);
        if(name->EndsWith("L")||name->EndsWith("R"))name=name->Substring(0,name->Length-1);
        if(name=="eyeLookLeft"||name=="eyeLookRight"||name=="lipStretch"||name=="mouthStretch"||
            name=="tongueNarrow"||name=="cornerNarrow"||name=="mouthCornerNarrow"||name=="browLateral")return AxisX;
        if(name=="jawOpen"||name=="tongueUp"||name=="tongueTipUp"||name=="tongueDown"||name=="eyeLookUp"||
            name=="eyeLookDown"||name=="upperTeethDown"||name=="teethDownU"||name=="upperLipDown"||name=="lowerLipUp"||
            name=="upperLipRaise"||name=="mouthUpperLipRaise"||name=="lowerLipDepress"||name=="mouthLowerLipDepress"||
            name=="browRaiseIn"||name=="browRaiseOuter"||name=="browDown"||name=="earUp")return AxisY;
        if(name=="tongueOut"||name=="lowerLipPush"||name=="mouthLipsPushD"||name=="mouthLipsPushU")return AxisZ;
        return 0;
    }
    static Color KeyColor(int mask){
        switch(mask){
            case AxisX:return Color::FromArgb(229,65,65);
            case AxisY:return Color::FromArgb(20,174,93);
            case AxisZ:return Color::FromArgb(49,122,241);
            case Recorded:return Color::FromArgb(255,214,37);
            default:return AnimationPlotColors::Dark?Color::FromArgb(165,189,206):Color::FromArgb(86,111,132);
        }
    }
    KeyframeStrip::KeyframeStrip(Application::DocumentSession^ session){
        view_=gcnew TimelineViewport(session);
        view_->Changed+=gcnew EventHandler(this,&KeyframeStrip::ViewChanged);
        session_=session;selected_=gcnew HashSet<double>();Dock=DockStyle::Fill;TabStop=true;AccessibleName="Animation keyframe bar";
        AccessibleDescription="Drag the ruler to scrub. Ctrl+wheel zooms, middle drag pans. Right-click keys for channel actions.";
        SetStyle(ControlStyles::UserPaint|ControlStyles::AllPaintingInWmPaint|ControlStyles::OptimizedDoubleBuffer|ControlStyles::ResizeRedraw|ControlStyles::Selectable,true);
        session_->Changed+=gcnew EventHandler(this,&KeyframeStrip::RefreshStrip);
        session_->CurvesChanged+=gcnew EventHandler(this,&KeyframeStrip::RefreshStrip);
        session_->PositionChanged+=gcnew EventHandler(this,&KeyframeStrip::RefreshHead);
        session_->TimelineSettingsChanged+=gcnew EventHandler(this,&KeyframeStrip::RefreshStrip);
        auto menu=gcnew OdysseyContextMenu();
        jump_=menu->Items->Add("Go to key",nullptr,gcnew EventHandler(this,&KeyframeStrip::JumpClick));
        channels_=gcnew OdysseyMenuItem("Select channel");menu->Items->Add(channels_);
        remove_=menu->Items->Add("Delete selected keys",nullptr,gcnew EventHandler(this,&KeyframeStrip::DeleteClick));
        menu->Items->Add(gcnew ToolStripSeparator());
        fit_=menu->Items->Add("Fit timeline",nullptr,gcnew EventHandler(this,&KeyframeStrip::FitClick));
        menu->Items->Add("Open Animation Editor",nullptr,gcnew EventHandler(this,&KeyframeStrip::EditorClick));
        menu->Items->Add("Clear manual keyframes…",nullptr,gcnew EventHandler(this,&KeyframeStrip::ClearClick));
        menu->Opening+=gcnew System::ComponentModel::CancelEventHandler(this,&KeyframeStrip::PrepareMenu);
        ContextMenuStrip=menu;
    }
    KeyframeStrip::~KeyframeStrip(){
        view_->Changed-=gcnew EventHandler(this,&KeyframeStrip::ViewChanged);
        delete backdrop_;delete ContextMenuStrip;
        session_->Changed-=gcnew EventHandler(this,&KeyframeStrip::RefreshStrip);
        session_->CurvesChanged-=gcnew EventHandler(this,&KeyframeStrip::RefreshStrip);
        session_->PositionChanged-=gcnew EventHandler(this,&KeyframeStrip::RefreshHead);
        session_->TimelineSettingsChanged-=gcnew EventHandler(this,&KeyframeStrip::RefreshStrip);
    }
    void KeyframeStrip::RefreshStrip(Object^,EventArgs^){view_->Sync();cachedTimes_=nullptr;dirty_=true;Invalidate();}
    void KeyframeStrip::RefreshHead(Object^,EventArgs^){
        if(!Visible)return;
        view_->Follow();
        if(dirty_||backdrop_==nullptr||session_->RangeStart!=view_->Start||session_->RangeEnd!=view_->End||session_->EditRevision!=keyRevision_){Invalidate();return;}
        int r=OdysseyThemeManager::Scale(this,10);
        if(paintedHead_>=0)Invalidate(Rectangle((int)paintedHead_-r,0,2*r+2,Height));
        if(session_->Position>=view_->Offset&&session_->Position<=view_->Offset+view_->Span)
            Invalidate(Rectangle((int)X(session_->Position)-r,0,2*r+2,Height));
        Invalidate(CounterBounds);
    }
    array<double>^ KeyframeStrip::KeyTimes::get(){
        if(cachedTimes_!=nullptr&&keyAnimation_==session_->Animation&&keyRevision_==session_->EditRevision)return cachedTimes_;
        if(keyAnimation_!=session_->Animation){selected_->Clear();channel_=nullptr;}
        keyAnimation_=session_->Animation;keyRevision_=session_->EditRevision;
        masks_=gcnew Dictionary<double,int>();
        bool scoped=false;
        if(session_->Animation!=nullptr)for each(auto curve in session_->Animation->Curves)if(EditableTrack(curve)){
            int axis=AxisFor(curve->Channel);
            for each(auto key in curve->Keys){
                int mask=0;masks_->TryGetValue(key->Time,mask);
                masks_[key->Time]=mask|(key->AutoKeyed?Recorded:axis);
                if(channel_==curve->Channel&&selected_->Contains(key->Time)){
                    scoped=true;channelMask_=key->AutoKeyed?Recorded:axis;
                }
            }
        }
        if(channel_!=nullptr&&!scoped){selected_->Clear();channel_=nullptr;}
        auto times=gcnew array<double>(masks_->Count);masks_->Keys->CopyTo(times,0);Array::Sort(times);
        selected_->IntersectWith(times);cachedTimes_=times;return times;
    }
    void KeyframeStrip::ViewChanged(Object^,EventArgs^){dirty_=true;Invalidate();}
    int KeyframeStrip::RulerHeight(){return TimelineRuler::HeightFor(this);}
    int KeyframeStrip::LaneY(){return (RulerHeight()+CounterBounds.Top)/2;}
    Rectangle KeyframeStrip::CounterBounds::get(){
        int gap=OdysseyThemeManager::Scale(this,6);
        int height=Math::Min(Height/3,Font->Height+gap);
        return Rectangle(gap,Height-height,Math::Max(0,Math::Min(counterWidth_,Width-2*gap)),height);
    }
    float KeyframeStrip::X(double t){return view_->X(this,t);}
    double KeyframeStrip::TimeAt(int x){
        double t=view_->Time(this,x);
        int fps=session_->Project->FramesPerSecond;
        return Math::Max(view_->Start,Math::Min(view_->End,Math::Round(t*fps)/fps));
    }
    int KeyframeStrip::FirstIndex(double time){
        int i=Array::BinarySearch(KeyTimes,time);return i<0?~i:i;
    }
    bool KeyframeStrip::OnRuler(int x,int y){
        return y<RulerHeight()||(paintedHead_>=0&&y<=RulerHeight()+OdysseyThemeManager::Scale(this,5)&&Math::Abs(x-paintedHead_)<=OdysseyThemeManager::Scale(this,5));
    }
    double KeyframeStrip::HitTestKey(int x,int y){
        if(Math::Abs(y-LaneY())>OdysseyThemeManager::Scale(this,10))return -1;
        int i=FirstIndex(view_->Time(this,x));
        double hit=-1;float distance=(float)OdysseyThemeManager::Scale(this,7);
        for(int j=Math::Max(0,i-1);j<=i&&j<cachedTimes_->Length;j++){
            double t=cachedTimes_[j];if(t<view_->Offset||t>view_->Offset+view_->Span)continue;
            float d=Math::Abs(X(t)-x);if(d<=distance){distance=d;hit=t;}
        }
        return hit;
    }
    void KeyframeStrip::ZoomAt(int x,int delta){
        if(!dragging_&&!boxing_&&!scrubbing_)view_->Zoom(this,x,delta);
    }
    void KeyframeStrip::FitClick(Object^,EventArgs^){view_->Fit();}
    void KeyframeStrip::OnHandleCreated(EventArgs^ e){
        Control::OnHandleCreated(e);System::Windows::Forms::Application::AddMessageFilter(this);
    }
    void KeyframeStrip::OnHandleDestroyed(EventArgs^ e){
        System::Windows::Forms::Application::RemoveMessageFilter(this);Control::OnHandleDestroyed(e);
    }
    // Some Windows wheel settings send messages to the focused editor even
    // when the cursor is over the strip. Do not steal focus or scroll its parent.
    bool KeyframeStrip::PreFilterMessage(Message% message){
        if(message.Msg!=0x020A||(message.WParam.ToInt64()&8)==0||!Visible||!Enabled||!IsHandleCreated)return false;
        auto bits=message.LParam.ToInt64();
        Point screen((short)bits,(short)(bits>>16));
        auto target=WindowFromPoint(screen);
        int delta=(short)(message.WParam.ToInt64()>>16);
        if(target==Handle){ZoomAt(PointToClient(screen).X,delta);return true;}
        auto audio=dynamic_cast<TimelineControl^>(Control::FromHandle(target));
        if(audio==nullptr||audio->Viewport!=view_)return false;
        audio->NavigateWheel(audio->PointToClient(screen).X,delta,(message.WParam.ToInt64()&4)==0);
        return true;
    }
    void KeyframeStrip::OnMouseWheel(MouseEventArgs^ e){
        if((ModifierKeys&Keys::Control)!=Keys::Control||!ClientRectangle.Contains(e->Location)){Control::OnMouseWheel(e);return;}
        ZoomAt(e->X,e->Delta);auto handled=dynamic_cast<HandledMouseEventArgs^>(e);if(handled!=nullptr)handled->Handled=true;
    }
    void KeyframeStrip::DrawKey(Graphics^ g,int x,int mask,bool selected,int width){
        int h=OdysseyThemeManager::Scale(this,12),y=LaneY()-h/2;
        int left=x-width/2;
        auto outline=AnimationPlotColors::Dark?Color::White:Color::FromArgb(18,39,58);
        if(selected){
            g->FillRectangle(OdysseyDrawing::Brush(outline),left-3,y-3,width+6,h+6);
            g->FillRectangle(OdysseyDrawing::Brush(AnimationPlotColors::Background),left-1,y-1,width+2,h+2);
        }
        if(mask&Recorded){
            if(!selected)g->FillRectangle(OdysseyDrawing::Brush(Color::FromArgb(140,95,0)),left-1,y-1,width+2,h+2);
            mask=Recorded;
        }
        int count=(mask&1)+((mask>>1)&1)+((mask>>2)&1);
        if(count<2){g->FillRectangle(OdysseyDrawing::Brush(KeyColor(mask)),left,y,width,h);return;}
        // Horizontal bands stay visible even at a single pixel per frame.
        int row=0;
        for(int bit=1;bit<=4;bit*=2)if(mask&bit){
            int top=y+h*row/count;++row;
            g->FillRectangle(OdysseyDrawing::Brush(KeyColor(bit)),left,top,width,y+h*row/count-top);
        }
    }
    void KeyframeStrip::DrawBackdrop(Graphics^ g){
        g->TextRenderingHint=System::Drawing::Text::TextRenderingHint::AntiAliasGridFit;
        String^ longest=session_->FormatTime(view_->End);
        counterWidth_=(int)Math::Ceiling(g->MeasureString(longest+" / "+longest,Font).Width)+OdysseyThemeManager::Scale(this,6);
        g->Clear(AnimationPlotColors::Background);
        TimelineRuler ruler(this,g);
        ruler.DrawScale(this,session_,view_,false);
        int first=FirstIndex(view_->Offset),width=OdysseyThemeManager::Scale(this,9);
        // Keep isolated keys easy to grab, shrinking only where neighbors crowd them.
        int leftSpace=width+1;
        auto recorded=gcnew List<int>();
        int previous=-1,mask=0;
        for(int i=first;i<cachedTimes_->Length;i++){
            double t=cachedTimes_[i];if(t>view_->Offset+view_->Span)break;
            if(selected_->Contains(t)&&channel_==nullptr&&(!dragging_||!clone_))continue;
            int pixel=(int)Math::Round(X(t));
            if(previous==pixel){mask|=masks_[t];continue;}
            if(previous>=0){
                if(mask&Recorded)recorded->Add(previous);
                else DrawKey(g,previous,mask,false,Math::Max(1,Math::Min(leftSpace,pixel-previous)-1));
                leftSpace=Math::Min(width+1,pixel-previous);
            }
            previous=pixel;mask=masks_[t];
        }
        if(previous>=0){
            if(mask&Recorded)recorded->Add(previous);
            else DrawKey(g,previous,mask,false,Math::Max(1,leftSpace-1));
        }
        for each(int x in recorded)DrawKey(g,x,Recorded,false,width);
        if(!dragging_)for each(double t in selected_)if(t>=view_->Offset&&t<=view_->Offset+view_->Span)
            DrawKey(g,(int)Math::Round(X(t)),channel_==nullptr?masks_[t]:channelMask_,true,width);
    }
    void KeyframeStrip::DrawHead(Graphics^ g){
        paintedHead_=-1;
        if(session_->Position<view_->Offset-1e-8||session_->Position>view_->Offset+view_->Span+1e-8)return;
        int x=(int)Math::Round(X(session_->Position));paintedHead_=(float)x;
        int row=RulerHeight(),r=OdysseyThemeManager::Scale(this,5),y=row-OdysseyThemeManager::Scale(this,4);
        auto gold=OdysseyDrawing::Brush(AnimationPlotColors::RulerHead);
        auto shadow=OdysseyDrawing::Brush(Color::FromArgb(75,52,12));
        g->FillRectangle(shadow,x-1,row,2,Height-row);
        g->FillRectangle(gold,x,row,1,Height-row);
        auto points=gcnew array<Point>{Point(x-r,y),Point(x+r,y),Point(x+r,row),Point(x,row+r),Point(x-r,row)};
        g->FillPolygon(gold,points);
        auto edge=gcnew Pen(Color::FromArgb(158,108,12));
        try{g->DrawPolygon(edge,points);}finally{delete edge;}
        g->FillRectangle(shadow,x,y+1,1,row-y);
    }
    void KeyframeStrip::OnPaint(PaintEventArgs^ e){
        if(Width<=0||Height<=0)return;
        view_->Sync();
        if(backdrop_==nullptr||backdrop_->Size!=ClientSize){
            delete backdrop_;backdrop_=gcnew Bitmap(Width,Height,Imaging::PixelFormat::Format32bppPArgb);dirty_=true;
        }
        if(dirty_||theme_!=OdysseyThemeManager::Revision||dpi_!=DeviceDpi||rulerFont_!=Font||display_!=session_->TimeDisplay||
            fps_!=session_->Project->FramesPerSecond||keyAnimation_!=session_->Animation||keyRevision_!=session_->EditRevision){
            display_=session_->TimeDisplay;fps_=session_->Project->FramesPerSecond;
            theme_=OdysseyThemeManager::Revision;dpi_=DeviceDpi;rulerFont_=Font;
            backdrop_->SetResolution((float)DeviceDpi,(float)DeviceDpi);
            auto layer=Graphics::FromImage(backdrop_);
            try{DrawBackdrop(layer);dirty_=false;}finally{delete layer;}
        }
        auto g=e->Graphics;g->DrawImageUnscaled(backdrop_,0,0);
        if(dragging_)for each(double time in selected_){
            double t=time+delta_;if(t<view_->Offset||t>view_->Offset+view_->Span)continue;
            DrawKey(g,(int)Math::Round(X(t)),channel_==nullptr?masks_[time]:channelMask_,true,OdysseyThemeManager::Scale(this,9));
        }
        if(boxing_){
            int left=Math::Max(0,Math::Min(anchor_,current_)),right=Math::Min(Width-1,Math::Max(anchor_,current_));
            if(right>=left){
                auto rect=Rectangle(left,RulerHeight(),right-left,Height-RulerHeight()-1);
                auto pen=gcnew Pen(AnimationPlotColors::Primary);
                try{
                    g->FillRectangle(OdysseyDrawing::Brush(Color::FromArgb(38,pen->Color)),rect);
                    g->DrawRectangle(pen,rect);
                }finally{delete pen;}
            }
        }
        DrawHead(g);
        // Mask grid and playhead only under the actual lower-left readout.
        String^ text=CounterText;
        auto bounds=CounterBounds;
        auto hint=g->TextRenderingHint;
        try{
            g->TextRenderingHint=System::Drawing::Text::TextRenderingHint::AntiAliasGridFit;
            bounds.Width=Math::Min(bounds.Width,(int)Math::Ceiling(g->MeasureString(text,Font).Width)+4);
            g->FillRectangle(OdysseyDrawing::Brush(AnimationPlotColors::Background),bounds);
            g->DrawString(text,Font,OdysseyDrawing::Brush(AnimationPlotColors::Text),
                (float)bounds.Left+2,bounds.Top+(bounds.Height-Font->GetHeight(g))*.5f);
        }finally{g->TextRenderingHint=hint;}
    }
    void KeyframeStrip::SelectTime(double time,bool append){
        if(!append)selected_->Clear();
        channel_=nullptr;if(Array::BinarySearch(KeyTimes,time)>=0)selected_->Add(time);dirty_=true;Invalidate();
    }
    void KeyframeStrip::EndGesture(){
        if(dragging_||boxing_)dirty_=true;
        if(panning_)view_->Panning=false;
        dragging_=boxing_=scrubbing_=panning_=collapse_=false;Capture=false;Cursor=Cursors::Default;Invalidate();
    }
    void KeyframeStrip::OnMouseDown(MouseEventArgs^ e){
        Control::OnMouseDown(e);view_->Sync();
        if(e->Button==System::Windows::Forms::MouseButtons::Right){
            EndGesture();double hit=HitTestKey(e->X,e->Y);
            if(hit>=0&&!selected_->Contains(hit))SelectTime(hit,false);
            if(hit<0){selected_->Clear();channel_=nullptr;dirty_=true;Invalidate();}
            Focus();return;
        }
        if(e->Button==System::Windows::Forms::MouseButtons::Middle){
            EndGesture();panning_=true;view_->BeginPan(e->X);Cursor=Cursors::Hand;Capture=true;return;
        }
        if(e->Button!=System::Windows::Forms::MouseButtons::Left||panning_)return;
        Focus();session_->Pause();anchor_=current_=e->X;anchorTime_=TimeAt(e->X);delta_=0;revision_=session_->EditRevision;
        if(OnRuler(e->X,e->Y)){
            scrubbing_=true;Cursor=Cursors::Hand;Capture=true;session_->Seek(anchorTime_);return;
        }
        bool append=(ModifierKeys&Keys::Control)==Keys::Control;
        clone_=(ModifierKeys&Keys::Shift)==Keys::Shift;
        hit_=HitTestKey(e->X,e->Y);
        if(hit_>=0){
            if(append&&selected_->Remove(hit_)){channel_=nullptr;dirty_=true;Invalidate();return;}
            if(!selected_->Contains(hit_))SelectTime(hit_,append);
            else collapse_=selected_->Count>1&&!append;
            dragging_=true;
        }else{
            if(!append)selected_->Clear();channel_=nullptr;boxing_=true;
        }
        dirty_=true;Capture=true;Invalidate();
    }
    void KeyframeStrip::OnMouseMove(MouseEventArgs^ e){
        Control::OnMouseMove(e);current_=e->X;
        if(panning_){view_->Pan(this,current_);return;}
        if(scrubbing_){session_->Seek(TimeAt(e->X));return;}
        if(dragging_)delta_=Math::Abs(current_-anchor_)<SystemInformation::DragSize.Width/2?0:TimeAt(e->X)-anchorTime_;
        if(dragging_||boxing_){Invalidate();return;}
        Cursor=(OnRuler(e->X,e->Y)||HitTestKey(e->X,e->Y)>=0)?Cursors::Hand:Cursors::Default;
    }
    void KeyframeStrip::OnMouseUp(MouseEventArgs^ e){
        Control::OnMouseUp(e);
        if(panning_){if(e->Button==System::Windows::Forms::MouseButtons::Middle)EndGesture();return;}
        if(e->Button!=System::Windows::Forms::MouseButtons::Left)return;
        try{
            if(dragging_&&Math::Abs(delta_)>1e-8){
                if(revision_!=session_->EditRevision)throw gcnew InvalidOperationException("Animation changed during key dragging.");
                MoveSelected(delta_,clone_);
            }else if(collapse_)SelectTime(hit_,false);
            if(boxing_&&anchor_!=current_){
                int left=Math::Min(anchor_,current_),right=Math::Max(anchor_,current_);
                for(int i=FirstIndex(view_->Offset);i<cachedTimes_->Length;i++){
                    double t=cachedTimes_[i];if(t>view_->Offset+view_->Span||X(t)>right)break;
                    if(X(t)>=left)selected_->Add(t);
                }
            }
        }catch(Exception^ error){Status(error->Message);}
        EndGesture();
        if(ClientRectangle.Contains(e->Location)&&OnRuler(e->X,e->Y))Cursor=Cursors::Hand;
    }
    void KeyframeStrip::OnMouseCaptureChanged(EventArgs^ e){
        Control::OnMouseCaptureChanged(e);
        if(!Capture&&(dragging_||boxing_||scrubbing_||panning_))EndGesture();
    }
    void KeyframeStrip::OnMouseDoubleClick(MouseEventArgs^ e){
        Control::OnMouseDoubleClick(e);
        if(e->Button==System::Windows::Forms::MouseButtons::Middle){EndGesture();FitClick(this,e);}
        else if(e->Button==System::Windows::Forms::MouseButtons::Left&&!OnRuler(e->X,e->Y)){
            EndGesture();OpenEditor(this,EventArgs::Empty);
        }
    }
    bool KeyframeStrip::InScope(FacialCurve^ curve){
        return EditableTrack(curve)&&(channel_==nullptr||channel_==curve->Channel);
    }
    array<String^>^ KeyframeStrip::SelectedChannels(){
        auto names=gcnew List<String^>();
        for each(auto curve in session_->Animation->Curves)if(InScope(curve))for each(auto key in curve->Keys)if(selected_->Contains(key->Time)){
            if(curve->Locked)throw gcnew InvalidOperationException("A selected track is locked.");
            names->Add(curve->Channel);break;
        }
        return names->ToArray();
    }
    void KeyframeStrip::PrepareMenu(Object^,System::ComponentModel::CancelEventArgs^){
        while(channels_->DropDownItems->Count)delete channels_->DropDownItems[0];
        int count=0;bool locked=false;
        if(KeyTimes->Length&&selected_->Count&&session_->Animation!=nullptr){
            for each(auto curve in session_->Animation->Curves)if(EditableTrack(curve)){
                bool listed=false;
                for each(auto key in curve->Keys)if(selected_->Contains(key->Time)){
                    if(InScope(curve)){++count;locked|=curve->Locked;}
                    if(!listed&&selected_->Count==1){
                        hit_=key->Time;
                        auto item=gcnew OdysseyMenuItem(curve->Channel+(curve->Locked?" (locked)":key->AutoKeyed?" (Auto)":""),
                            nullptr,gcnew EventHandler(this,&KeyframeStrip::ChooseChannel));
                        item->Tag=curve->Channel;item->Checked=channel_==curve->Channel;
                        channels_->DropDownItems->Add(item);listed=true;
                    }
                }
            }
        }
        channels_->Visible=channels_->DropDownItems->Count>1;
        if(channels_->DropDownItems->Count>1){
            auto all=gcnew OdysseyMenuItem("All channels",nullptr,gcnew EventHandler(this,&KeyframeStrip::ChooseChannel));
            all->Checked=channel_==nullptr;channels_->DropDownItems->Insert(0,all);
        }
        jump_->Enabled=selected_->Count==1;
        jump_->Text=jump_->Enabled?"Go to key  "+session_->FormatTime(hit_):"Go to key";
        remove_->Enabled=count>0&&!locked;
        remove_->Text=locked?"Delete unavailable (locked)":count==1?"Delete key":count>1?"Delete "+count.ToString()+" keys":"Delete selected keys";
        fit_->Enabled=view_->Span<view_->End-view_->Start;
    }
    void KeyframeStrip::ChooseChannel(Object^ sender,EventArgs^){
        channel_=dynamic_cast<String^>(safe_cast<ToolStripItem^>(sender)->Tag);
        cachedTimes_=nullptr;
        Status(channel_==nullptr?"Selected all channels at this time.":"Selected "+channel_+" at "+session_->FormatTime(hit_));
        dirty_=true;Invalidate();
    }
    void KeyframeStrip::JumpClick(Object^,EventArgs^){session_->Pause();session_->Seek(hit_);}

    void KeyframeStrip::MoveSelected(double delta,bool clone){
        if(Double::IsNaN(delta)||Double::IsInfinity(delta))throw gcnew ArgumentException("Invalid key movement.");if(session_->Animation==nullptr||selected_->Count==0)return;auto before=session_->CaptureNamedCurves(SelectedChannels());auto after=gcnew Dictionary<String^,FacialCurve^>();
        for each(auto entry in before){auto curve=FacialAnimationGenerator::Copy(entry.Value);auto keys=gcnew List<FacialKey^>();auto moving=FacialAnimationGenerator::Copy(entry.Value);for each(auto key in moving->Keys)if(selected_->Contains(key->Time)){key->Time+=delta;if(key->Time<0||key->Time>session_->Animation->Duration)throw gcnew InvalidOperationException("Keys must stay within the animation duration.");keys->Add(key);}
            if(!clone)for(int i=curve->Keys->Count-1;i>=0;--i)if(selected_->Contains(curve->Keys[i]->Time))curve->Keys->RemoveAt(i);
            for each(auto key in keys){int index=0;while(index<curve->Keys->Count&&curve->Keys[index]->Time<key->Time-1e-8)++index;if(index<curve->Keys->Count&&Math::Abs(curve->Keys[index]->Time-key->Time)<1e-8)throw gcnew InvalidOperationException("A key already occupies the destination time.");curve->Keys->Insert(index,key);}curve->Manual=true;after[entry.Key]=curve;
        }session_->CommitNamedCurves(before,after);auto moved=gcnew HashSet<double>();for each(double t in selected_)moved->Add(t+delta);selected_=moved;dirty_=true;Invalidate();
    }
    void KeyframeStrip::DeleteSelected(){if(session_->Animation==nullptr||selected_->Count==0)return;auto before=session_->CaptureNamedCurves(SelectedChannels());auto after=gcnew Dictionary<String^,FacialCurve^>();for each(auto entry in before){auto copy=FacialAnimationGenerator::Copy(entry.Value);for(int i=copy->Keys->Count-1;i>=0;--i)if(selected_->Contains(copy->Keys[i]->Time))copy->Keys->RemoveAt(i);copy->Manual=true;after[entry.Key]=copy;}session_->CommitNamedCurves(before,after);selected_->Clear();channel_=nullptr;dirty_=true;Invalidate();}
    void KeyframeStrip::DeleteClick(Object^,EventArgs^){try{DeleteSelected();}catch(Exception^ e){Status(e->Message);}}
    void KeyframeStrip::ClearClick(Object^,EventArgs^){ClearRequested(this,EventArgs::Empty);}
    void KeyframeStrip::EditorClick(Object^,EventArgs^){OpenEditor(this,EventArgs::Empty);}
    void KeyframeStrip::OnKeyDown(KeyEventArgs^ e){Control::OnKeyDown(e);if(e->KeyCode==Keys::Delete){DeleteClick(nullptr,EventArgs::Empty);e->Handled=true;}if(e->KeyCode==Keys::Escape)EndGesture();if(e->Control&&e->KeyCode==Keys::Z)session_->Undo();if(e->Control&&e->KeyCode==Keys::Y)session_->Redo();}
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
