#include "TimelineControl.h"
using namespace System::ComponentModel;
namespace OdysseyLipSync { namespace Controls {
    TimelineControl::TimelineControl(Application::DocumentSession^ session, String^ label, bool waveform)
    {
        session_ = session; waveform_ = waveform; dirtyPlot_=true; Text = label; zoom_ = 1; profile_ = Odyssey::Classes::Systems::Dialogue::Visemes::VisemeProfile::CreateEnglish(); BackColor = Color::FromArgb(30, 34, 40); ForeColor = Color::Gainsboro;
        SetStyle(ControlStyles::AllPaintingInWmPaint | ControlStyles::UserPaint | ControlStyles::OptimizedDoubleBuffer | ControlStyles::ResizeRedraw | ControlStyles::Selectable, true);
        TabStop = true; Dock = DockStyle::Fill; MinimumSize = Drawing::Size(100, 50);
        peakWorker_=gcnew BackgroundWorker();peakWorker_->DoWork+=gcnew DoWorkEventHandler(this,&TimelineControl::CalculatePeaks);peakWorker_->RunWorkerCompleted+=gcnew RunWorkerCompletedEventHandler(this,&TimelineControl::PeaksReady);
        session_->CurvesChanged+=gcnew EventHandler(this,&TimelineControl::RefreshData);
        session_->Changed += gcnew EventHandler(this, &TimelineControl::RefreshData);
        session_->PositionChanged += gcnew EventHandler(this, &TimelineControl::RefreshPosition);
        RefreshData(this, EventArgs::Empty);
    }
    TimelineControl::~TimelineControl()
    {
        closing_=true;session_->CurvesChanged-=gcnew EventHandler(this,&TimelineControl::RefreshData);
        delete plot_;
        session_->Changed -= gcnew EventHandler(this, &TimelineControl::RefreshData);
        session_->PositionChanged -= gcnew EventHandler(this, &TimelineControl::RefreshPosition);
    }
    void TimelineControl::RefreshData(Object^, EventArgs^)
    {
        if (cachedAudio_ != session_->Audio) { cachedAudio_ = session_->Audio;peaks_=nullptr;if(waveform_&&cachedAudio_!=nullptr&&!peakWorker_->IsBusy)peakWorker_->RunWorkerAsync(cachedAudio_); }
        dirtyPlot_=true;Invalidate();
    }
    void TimelineControl::CalculatePeaks(Object^,DoWorkEventArgs^ e){auto audio=safe_cast<Odyssey::Classes::Systems::Dialogue::Audio::PcmAudio^>(e->Argument);e->Result=gcnew array<Object^>{audio,audio->Waveform(Math::Min(16000,Math::Max(1,audio->FrameCount)))};}
    void TimelineControl::PeaksReady(Object^,RunWorkerCompletedEventArgs^ e){if(closing_||IsDisposed)return;if(e->Error!=nullptr)return;auto result=safe_cast<array<Object^>^>(e->Result);if(result[0]==cachedAudio_){peaks_=safe_cast<array<float>^>(result[1]);dirtyPlot_=true;Invalidate();}else if(cachedAudio_!=nullptr)peakWorker_->RunWorkerAsync(cachedAudio_);}
    void TimelineControl::RefreshPosition(Object^, EventArgs^) { Invalidate(); }
    void TimelineControl::ResetView() { zoom_ = 1; offset_ = 0; dirtyPlot_=true;Invalidate(); }
    double TimelineControl::TimeAt(int x) { return Math::Max(0.0, Math::Min(session_->Duration, offset_ + x * session_->Duration / (Math::Max(1, ClientSize.Width) * zoom_))); }
    void TimelineControl::DrawPlot(Graphics^ g)
    {
        g->Clear(BackColor); int width = ClientSize.Width, height = ClientSize.Height; if (width <= 0 || height <= 0) return;
        double span = session_->Duration / zoom_, scale = width / span;
        Pen^ grid = gcnew Pen(Color::FromArgb(55, 61, 70)); Pen^ wave = gcnew Pen(Color::FromArgb(78, 187, 204)); Pen^ cursor = gcnew Pen(Color::Orange, 2);
        SolidBrush^ text = gcnew SolidBrush(ForeColor); SolidBrush^ selection = gcnew SolidBrush(Color::FromArgb(55, 130, 180, 240));
        try
        {
            g->DrawString(Text, Font, text, 7.0f, 4.0f);
            for (int i = 0; i <= 10; ++i)
            {
                float x = static_cast<float>(i * width / 10.0); g->DrawLine(grid, x, 23.0f, x, static_cast<float>(height));
                g->DrawString(String::Format("{0:F2}", offset_ + span * i / 10), Font, text, x + 2, 23.0f);
            }

            if (waveform_ && peaks_ != nullptr)
            {
                float middle = 42 + (height - 42) / 2.0f;
                for (int x = 0; x < width; ++x)
                {
                    if (cachedAudio_->Duration == 0 || TimeAt(x) >= cachedAudio_->Duration) continue;
                    int first = Math::Min(peaks_->Length - 1, static_cast<int>(TimeAt(x) / cachedAudio_->Duration * peaks_->Length));
                    int last = Math::Min(peaks_->Length, Math::Max(first + 1, static_cast<int>(TimeAt(x + 1) / cachedAudio_->Duration * peaks_->Length)));
                    float peak = 0; for (int j = first; j < last; ++j) peak = Math::Max(peak, peaks_[j]);
                    g->DrawLine(wave, static_cast<float>(x), middle - peak * (height - 48) / 2, static_cast<float>(x), middle + peak * (height - 48) / 2);
                }
            }
            else if (!waveform_ && session_->SelectedLine != nullptr && session_->SelectedLine->Phonemes != nullptr)
            {
                for each (auto phone in session_->SelectedLine->Phonemes->Items)
                {
                    float x = static_cast<float>((phone->Start - offset_) * scale), w = static_cast<float>((phone->End - phone->Start) * scale);
                    if (x + w < 0 || x > width) continue;
                    g->DrawRectangle(wave, x, 45.0f, w, Math::Max(1.0f, static_cast<float>(height - 51)));
                    g->DrawString(Text == "Visemes" ? profile_->Resolve(phone->Symbol) : phone->Symbol, Font, text, x + 2, 48.0f);
                }
            }
            else g->DrawString(waveform_ ? "Open a WAV or MP3 recording to inspect its waveform." : "No timed data loaded.", Font, text, 8.0f, 48.0f);
            if(session_->SelectedLine!=nullptr)for each(auto marker in session_->SelectedLine->Markers){float x=static_cast<float>((marker->Time-offset_)*scale);if(x>=0&&x<width){g->DrawLine(Pens::MediumOrchid,x,40.0f,x,static_cast<float>(height));g->DrawString(marker->Name,Font,Brushes::Violet,x+3,40.0f);}}
        }
        finally { delete selection; delete text; delete cursor; delete wave; delete grid; }
    }
    void TimelineControl::OnPaint(PaintEventArgs^ e)
    {
        Control::OnPaint(e);if(Width<=0||Height<=0)return;
        if(plot_==nullptr||plot_->Size!=ClientSize){delete plot_;plot_=gcnew Bitmap(Width,Height);dirtyPlot_=true;}
        if(dirtyPlot_){auto g=Graphics::FromImage(plot_);try{DrawPlot(g);dirtyPlot_=false;}finally{delete g;}}
        e->Graphics->DrawImageUnscaled(plot_,0,0);double scale=Width*zoom_/session_->Duration;
        if(SelectionEnd>SelectionStart){auto brush=gcnew SolidBrush(Color::FromArgb(55,130,180,240));e->Graphics->FillRectangle(brush,static_cast<float>((SelectionStart-offset_)*scale),42.0f,static_cast<float>((SelectionEnd-SelectionStart)*scale),static_cast<float>(Math::Max(1,Height-42)));delete brush;}
        float x=static_cast<float>((session_->Position-offset_)*scale);auto pen=gcnew Pen(Color::Orange,2);e->Graphics->DrawLine(pen,x,0.0f,x,static_cast<float>(Height));delete pen;
    }
    void TimelineControl::OnMouseDown(MouseEventArgs^ e)
    {
        Control::OnMouseDown(e);Focus();
        if(e->Button==System::Windows::Forms::MouseButtons::Middle&&(ModifierKeys&Keys::Control)==Keys::Control){ResetView();return;}
        if(e->Button==System::Windows::Forms::MouseButtons::Left){scrubbing_=true;selecting_=(ModifierKeys&Keys::Shift)==Keys::Shift;Capture=true;if(selecting_){SelectionStart=TimeAt(e->X);SelectionEnd=SelectionStart;}else session_->Seek(TimeAt(e->X));}
    }
    void TimelineControl::OnMouseMove(MouseEventArgs^ e)
    {
        Control::OnMouseMove(e);if(!scrubbing_||!Capture)return;
        if(selecting_){SelectionEnd=Math::Max(SelectionStart,TimeAt(e->X));Invalidate();}else session_->Seek(TimeAt(e->X));
    }
    void TimelineControl::OnMouseUp(MouseEventArgs^ e){Control::OnMouseUp(e);scrubbing_=false;Capture=false;}
    void TimelineControl::OnMouseWheel(MouseEventArgs^ e)
    {
        Control::OnMouseWheel(e);
        double anchor = TimeAt(e->X);
        if ((ModifierKeys & (Keys::Control|Keys::Shift)) == (Keys::Control|Keys::Shift)) offset_ += (e->Delta > 0 ? -1 : 1) * session_->Duration / zoom_ * 0.1;
        else if ((ModifierKeys & Keys::Control) == Keys::Control) { zoom_ = Math::Max(1.0, Math::Min(256.0, zoom_ * (e->Delta > 0 ? 1.25 : 0.8))); offset_ = anchor - e->X * session_->Duration / (Math::Max(1, ClientSize.Width) * zoom_); }
        else offset_ += (e->Delta > 0 ? -1 : 1) * session_->Duration / zoom_ * 0.1;
        offset_ = Math::Max(0.0, Math::Min(session_->Duration - session_->Duration / zoom_, offset_)); dirtyPlot_=true;Invalidate();
    }
    void TimelineControl::OnKeyDown(KeyEventArgs^ e)
    {
        Control::OnKeyDown(e);
        if(e->KeyCode==Keys::M){session_->AddMarker();e->Handled=true;}
        if (e->KeyCode == Keys::Left || e->KeyCode == Keys::Right) { session_->Seek(session_->Position + (e->KeyCode == Keys::Left ? -1.0 : 1.0) / session_->Project->FramesPerSecond); e->Handled = true; }
        if (e->KeyCode == Keys::Home) { session_->Seek(0); e->Handled = true; }
    }
}}
