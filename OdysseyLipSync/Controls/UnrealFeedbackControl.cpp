#include "UnrealFeedbackControl.h"
using namespace OdysseyLipSync::UI;
using namespace System::ComponentModel;
using namespace System::Collections::Generic;
using namespace Odyssey::Classes::Systems::Dialogue::Serialization;
namespace OdysseyLipSync { namespace Controls {
    FeedbackTraceControl::FeedbackTraceControl(){Dock=DockStyle::Fill;frames_=gcnew List<Unreal::FaceFeedback^>();SetStyle(ControlStyles::UserPaint|ControlStyles::OptimizedDoubleBuffer|ControlStyles::AllPaintingInWmPaint|ControlStyles::ResizeRedraw,true);}
    void FeedbackTraceControl::Append(Unreal::FaceFeedback^ frame,bool repaint){if(frames_->Count>0&&frames_[0]->Stream!=frame->Stream)frames_->Clear();frames_->Add(frame);while(frames_->Count>180||frame->EngineSeconds-frames_[0]->EngineSeconds>5)frames_->RemoveAt(0);if(repaint&&Visible)Invalidate();}
    void FeedbackTraceControl::OnPaint(PaintEventArgs^ e)
    {
        auto p=OdysseyThemeManager::Palette;auto g=e->Graphics;g->Clear(p->Panel);g->SmoothingMode=Drawing2D::SmoothingMode::AntiAlias;
        auto area=Rectangle(38,30,Math::Max(1,Width-50),Math::Max(1,Height-58));
        for(int i=0;i<=4;++i){int y=area.Bottom-area.Height*i/4;g->DrawLine(OdysseyDrawing::Pen(AnimationPlotColors::Dark?p->Grid:Color::FromArgb(163,183,202)),area.Left,y,area.Right,y);g->DrawString((i/4.0).ToString("0.00"),Font,OdysseyDrawing::Brush(p->Muted),0.f,static_cast<float>(y-8));}
        TextRenderer::DrawText(g,Channel==nullptr?"Select a returned curve":Channel,Font,Rectangle(4,4,Width-8,24),p->Text,TextFormatFlags::EndEllipsis);
        if(frames_->Count<2||Channel==nullptr)return;double end=frames_[frames_->Count-1]->EngineSeconds;auto points=gcnew List<PointF>();
        for each(auto frame in frames_){double value;if(frame->Curves->TryGetValue(Channel,value))points->Add(PointF(static_cast<float>(area.Right-(end-frame->EngineSeconds)*area.Width/5),static_cast<float>(area.Bottom-Math::Max(0.0,Math::Min(1.0,value))*area.Height)));}
        if(points->Count>1)g->DrawLines(OdysseyDrawing::Pen(p->Geometry),points->ToArray());g->DrawString("Last 5 seconds · evaluated Unreal controls",Font,OdysseyDrawing::Brush(p->Muted),static_cast<float>(area.Left),static_cast<float>(area.Bottom+4));
    }
    UnrealFeedbackControl::UnrealFeedbackControl()
    {
        Dock=DockStyle::Fill;capture_=gcnew Unreal::FeedbackCapture();take_=gcnew Application::DocumentSession();take_->AddLine();rows_=gcnew Dictionary<String^,int>();
        views_=gcnew OdysseyTabControl();auto live=gcnew TabPage("Live return");auto captured=gcnew TabPage("Captured take");views_->TabPages->Add(live);views_->TabPages->Add(captured);Controls->Add(views_);
        auto split=gcnew OdysseyLipSync::UI::OdysseySplitContainer();split->Dock=DockStyle::Fill;split->Size=Drawing::Size(700,300);split->SplitterDistance=250;values_=gcnew OdysseyDataGrid();values_->ReadOnly=true;values_->Columns->Add("Channel","Returned control");values_->Columns->Add("Value","Value");values_->Columns[0]->AutoSizeMode=DataGridViewAutoSizeColumnMode::Fill;values_->Columns[1]->Width=60;values_->SelectionChanged+=gcnew EventHandler(this,&UnrealFeedbackControl::SelectChannel);split->Panel1->Controls->Add(OdysseyLipSync::UI::OdysseyScrollHost::Wrap(values_));trace_=gcnew FeedbackTraceControl();split->Panel2->Controls->Add(trace_);live->Controls->Add(split);
        graph_=gcnew AnimationGraphControl(take_);graph_->UseWorkspaceTabs();captured->Controls->Add(graph_);
        clock_=gcnew System::Windows::Forms::Timer();clock_->Interval=16;
        clock_->Tick+=gcnew EventHandler(this,&UnrealFeedbackControl::TickTake);
        graph_->VisibleChanged+=gcnew EventHandler(this,&UnrealFeedbackControl::TickTake);
        auto bar=gcnew OdysseyToolBar();bar->Tag="animation-tools";bar->Dock=DockStyle::Top;tips_=gcnew OdysseyToolTip();
        enabled_=gcnew OdysseyCheckBox();enabled_->Text="Unreal return";enabled_->AutoSize=true;enabled_->Checked=true;
        tips_->SetToolTip(enabled_,"Preview the Unreal face, head and neck.");
        enabled_->CheckedChanged+=gcnew EventHandler(this,&UnrealFeedbackControl::ToggleReturn);
        bar->Items->Add(gcnew ToolStripControlHost(enabled_));bar->Items->Add(gcnew ToolStripSeparator());
        record_=OdysseyButton::AddMediaTool(bar,tips_,"editor-record","Record return",gcnew EventHandler(this,&UnrealFeedbackControl::Record));
        stop_=OdysseyButton::AddMediaTool(bar,tips_,"stop","Stop recording",gcnew EventHandler(this,&UnrealFeedbackControl::Stop));
        save_=OdysseyButton::AddMediaTool(bar,tips_,"save","Save captured animation",gcnew EventHandler(this,&UnrealFeedbackControl::Save));
        record_->Enabled=false;stop_->Enabled=false;save_->Enabled=false;Controls->Add(bar);
        status_=gcnew Label();status_->Dock=DockStyle::Bottom;status_->Height=26;status_->Text="Connect OdysseyDNA to view live face curves.";Controls->Add(status_);
        writer_=gcnew BackgroundWorker();writer_->DoWork+=gcnew DoWorkEventHandler(this,&UnrealFeedbackControl::Write);writer_->RunWorkerCompleted+=gcnew RunWorkerCompletedEventHandler(this,&UnrealFeedbackControl::Written);
    }
    UnrealFeedbackControl::~UnrealFeedbackControl(){closing_=true;delete clock_;delete tips_;delete graph_;delete take_;if(!writer_->IsBusy)delete writer_;}
    void UnrealFeedbackControl::TickTake(Object^,EventArgs^){
        if(closing_)return;
        clock_->Enabled=graph_->Visible;
        if(graph_->Visible)take_->Tick();else if(take_->IsPlaying)take_->Pause();
    }
    void UnrealFeedbackControl::ToggleReturn(Object^,EventArgs^){
        if(!ReturnEnabled&&capture_->Recording)Stop(nullptr,EventArgs::Empty);
        latest_=nullptr;values_->Rows->Clear();rows_->Clear();trace_->Clear();record_->Enabled=false;
        status_->Text=ReturnEnabled?"Waiting for Unreal face curves.":"Unreal return is off.";
    }
    void UnrealFeedbackControl::UpdateFeedback(Unreal::FaceFeedback^ frame,bool render)
    {
        if(closing_||!ReturnEnabled)return;bool fresh=frame!=nullptr&&(DateTime::UtcNow-frame->Received).TotalSeconds<.25;
        if(render){record_->Enabled=fresh&&!capture_->Recording&&!writer_->IsBusy;stop_->Enabled=capture_->Recording;stop_->Primary=capture_->Recording;}
        else deferredVisuals_=true;
        if(!fresh){if(latest_!=nullptr){latest_=nullptr;status_->Text="Waiting for Unreal. Using local animation."; }if(capture_->Recording){Stop(nullptr,EventArgs::Empty);status_->Text="Return stream disconnected; the partial take is preserved.";}return;}
        bool same=latest_!=nullptr&&latest_->Stream==frame->Stream&&latest_->Sequence==frame->Sequence;
        bool recording=capture_->Recording;
        if(!same)
        {
            if(latest_!=nullptr&&(latest_->Stream!=frame->Stream||latest_->Character!=frame->Character)){values_->Rows->Clear();rows_->Clear();}
            latest_=frame;trace_->Append(frame,render);capture_->Append(frame);
            if(recording&&!capture_->Recording){String^ why=capture_->Status;Stop(nullptr,EventArgs::Empty);status_->Text=why;}
        }
        if(!render||!Visible)return;
        if(!deferredVisuals_&&(same||(DateTime::UtcNow-painted_).TotalMilliseconds<100))return;
        if(deferredVisuals_)trace_->Invalidate();deferredVisuals_=false;painted_=DateTime::UtcNow;
        for each(auto pair in frame->Curves){int row;if(!rows_->TryGetValue(pair.Key,row)){row=values_->Rows->Add(pair.Key,"");rows_[pair.Key]=row;}values_->Rows[row]->Cells[1]->Value=pair.Value.ToString("F3");}
        if(capture_->Recording)status_->Text=String::Format("Recording {0:F1}s · {1} curves. Returned controls are not sent back to Unreal.",capture_->Animation->Duration,frame->Curves->Count);
        else if(!recording)status_->Text="Live Unreal return · "+frame->Pose+(frame->Motion==nullptr?" · face only, local head":" · face, head and neck");
    }
    void UnrealFeedbackControl::SelectChannel(Object^,EventArgs^){if(values_->CurrentRow!=nullptr){trace_->Channel=safe_cast<String^>(values_->CurrentRow->Cells[0]->Value);trace_->Invalidate();}}
    void UnrealFeedbackControl::Record(Object^,EventArgs^){if(!ReturnEnabled||latest_==nullptr)return;capture_->Start();if(latest_!=nullptr)capture_->Append(latest_);save_->Enabled=false;record_->Enabled=false;stop_->Enabled=true;stop_->Primary=true;views_->SelectedIndex=0;}
    void UnrealFeedbackControl::Stop(Object^,EventArgs^){capture_->Stop();stop_->Enabled=false;stop_->Primary=false;if(capture_->Animation!=nullptr&&capture_->Animation->Curves->Count>0){capture_->Animation->DialogueId=take_->SelectedLine->Id;take_->SelectedLine->Animation=capture_->Animation;take_->Notify();save_->Enabled=true;views_->SelectedIndex=1;}status_->Text=capture_->Status;}
    void UnrealFeedbackControl::Save(Object^,EventArgs^)
    {
        auto dialog=gcnew SaveFileDialog();try{dialog->Filter="Odyssey facial animation|*.json";dialog->FileName="Unreal-return.json";if(dialog->ShowDialog(this)!=DialogResult::OK)return;graph_->Enabled=false;save_->Enabled=false;record_->Enabled=false;OdysseyUiDispatcher::StartWorker(writer_,gcnew array<Object^>{dialog->FileName,take_->Animation});status_->Text="Saving captured animation…";}finally{delete dialog;}
    }
    void UnrealFeedbackControl::Write(Object^,DoWorkEventArgs^ e){auto args=safe_cast<array<Object^>^>(e->Argument);DialogueProjectSerializer::WriteAtomic(safe_cast<String^>(args[0]),PerformanceResourceSerializer::WriteAnimation(safe_cast<Odyssey::Classes::Systems::Dialogue::Animation::FacialAnimation^>(args[1])));e->Result=args[0];}
    void UnrealFeedbackControl::Written(Object^,RunWorkerCompletedEventArgs^ e){if(closing_){delete writer_;return;}graph_->Enabled=true;save_->Enabled=true;status_->Text=e->Error==nullptr?"Saved captured animation: "+safe_cast<String^>(e->Result):e->Error->Message;}
}}
