#include "../UI/OdysseyUI.h"
#include "TimelineControl.h"
#include "AnimationPlotColors.h"
using namespace System::ComponentModel;
namespace OdysseyLipSync { namespace Controls {
    TimelineControl::TimelineControl(Application::DocumentSession^ session, String^ label, bool waveform)
    {
        session_ = session; waveform_ = waveform; dirtyPlot_=true; Text = label; zoom_ = 1; profile_ = Odyssey::Classes::Systems::Dialogue::Visemes::VisemeProfile::CreateEnglish(); BackColor = UI::OdysseyThemeManager::Palette->Panel; ForeColor = UI::OdysseyThemeManager::Palette->Text;
        SetStyle(ControlStyles::AllPaintingInWmPaint | ControlStyles::UserPaint | ControlStyles::OptimizedDoubleBuffer | ControlStyles::ResizeRedraw | ControlStyles::Selectable, true);
        TabStop = true; Dock = DockStyle::Fill; MinimumSize = Drawing::Size(100, 50);
        peakWorker_=gcnew BackgroundWorker();peakWorker_->DoWork+=gcnew DoWorkEventHandler(this,&TimelineControl::CalculatePeaks);peakWorker_->RunWorkerCompleted+=gcnew RunWorkerCompletedEventHandler(this,&TimelineControl::PeaksReady);
        session_->PreviewChanged+=gcnew EventHandler(this,&TimelineControl::RefreshDuration);
        session_->CurvesChanged+=gcnew EventHandler(this,&TimelineControl::RefreshData);
        session_->Changed += gcnew EventHandler(this, &TimelineControl::RefreshData);
        session_->PlayheadChanged += gcnew EventHandler(this, &TimelineControl::RefreshPosition);
        auto menu=gcnew OdysseyLipSync::UI::OdysseyContextMenu();menu->Renderer=gcnew UI::OdysseyFlatRenderer();menu->Items->Add("Loop selected range",nullptr,gcnew EventHandler(this,&TimelineControl::LoopRange));menu->Items->Add("Clear selection / loop region",nullptr,gcnew EventHandler(this,&TimelineControl::ClearRange));ContextMenuStrip=menu;
        RefreshData(this, EventArgs::Empty);
    }
    TimelineControl::~TimelineControl()
    {
        closing_=true;cachedAudio_=nullptr;peaks_=nullptr;if(!peakWorker_->IsBusy)delete peakWorker_;session_->CurvesChanged-=gcnew EventHandler(this,&TimelineControl::RefreshData);
        delete plot_;
        session_->PreviewChanged-=gcnew EventHandler(this,&TimelineControl::RefreshDuration);
        session_->Changed -= gcnew EventHandler(this, &TimelineControl::RefreshData);
        session_->PlayheadChanged -= gcnew EventHandler(this, &TimelineControl::RefreshPosition);
    }
    void TimelineControl::RefreshDuration(Object^,EventArgs^){double duration=session_->Duration;if(plotDuration_==duration)return;plotDuration_=duration;offset_=Math::Max(0.0,Math::Min(duration-duration/zoom_,offset_));dirtyPlot_=true;Invalidate();}
    void TimelineControl::RefreshData(Object^, EventArgs^)
    {
        RefreshDuration(nullptr,EventArgs::Empty);
        if (cachedAudio_ != session_->Audio) { cachedAudio_ = session_->Audio;peaks_=session_->WaveformPeaks;if(waveform_&&peaks_==nullptr&&cachedAudio_!=nullptr&&!peakWorker_->IsBusy)UI::OdysseyUiDispatcher::StartWorker(peakWorker_,cachedAudio_); }
        dirtyPlot_=true;Invalidate();
    }
    void TimelineControl::CalculatePeaks(Object^,DoWorkEventArgs^ e){auto audio=safe_cast<Odyssey::Classes::Systems::Dialogue::Audio::PcmAudio^>(e->Argument);e->Result=gcnew array<Object^>{audio,audio->Waveform(Math::Min(16000,Math::Max(1,audio->FrameCount)))};}
    void TimelineControl::PeaksReady(Object^,RunWorkerCompletedEventArgs^ e){if(closing_||IsDisposed){delete peakWorker_;return;}if(e->Error!=nullptr)return;auto result=safe_cast<array<Object^>^>(e->Result);if(result[0]==cachedAudio_){peaks_=safe_cast<array<float>^>(result[1]);session_->CacheWaveform(cachedAudio_,peaks_);dirtyPlot_=true;Invalidate();}else if(cachedAudio_!=nullptr)UI::OdysseyUiDispatcher::StartWorker(peakWorker_,cachedAudio_);}
    void TimelineControl::RefreshPosition(Object^, EventArgs^)
    {
        if(!Visible||session_->VisualUpdatesSuspended)return;
        float x=static_cast<float>((session_->Position-offset_)*Width*zoom_/session_->Duration);
        if(dirtyPlot_||plot_==nullptr||plot_->Size!=ClientSize)Invalidate();
        else
        {
            int left=Math::Max(0,static_cast<int>(Math::Floor(Math::Min(paintedPlayhead_,x)))-3);
            int right=Math::Min(Width,static_cast<int>(Math::Ceiling(Math::Max(paintedPlayhead_,x)))+4);
            if(right>left)Invalidate(Rectangle(left,0,right-left,Height));
        }
        if(PlaybackOverlay)Invalidate(Rectangle(0,Math::Max(0,Height-Font->Height-UI::OdysseyThemeManager::Scale(this,8)),Width,Font->Height+UI::OdysseyThemeManager::Scale(this,8)));
        if(!session_->IsPlaying&&IsHandleCreated)Update();
    }
    void TimelineControl::OnFontChanged(EventArgs^ e){Control::OnFontChanged(e);dirtyPlot_=true;Invalidate();}
    void TimelineControl::ResetView() { zoom_ = 1; offset_ = 0; dirtyPlot_=true;Invalidate();ViewportChanged(this,EventArgs::Empty); }
    void TimelineControl::ZoomBy(double factor){zoom_=Math::Max(1.0,Math::Min(256.0,zoom_*factor));offset_=Math::Max(0.0,Math::Min(session_->Duration-session_->Duration/zoom_,session_->Position-session_->Duration/zoom_*.25));dirtyPlot_=true;Invalidate();ViewportChanged(this,EventArgs::Empty);}
    void TimelineControl::LoopRange(Object^,EventArgs^){if(SelectionEnd<=SelectionStart)return;session_->LoopStart=SelectionStart;session_->LoopEnd=SelectionEnd;session_->LoopSelection=true;session_->LoopPlayback=true;Invalidate();}
    void TimelineControl::ClearRange(Object^,EventArgs^){SelectionStart=0;SelectionEnd=0;session_->LoopSelection=false;Invalidate();}
    double TimelineControl::TimeAt(int x) { return Math::Max(0.0, Math::Min(session_->Duration, offset_ + x * session_->Duration / (Math::Max(1, ClientSize.Width) * zoom_))); }
    void TimelineControl::DrawPlot(Graphics^ g)
    {
        g->Clear(AnimationPlotColors::Background); int width = ClientSize.Width, height = ClientSize.Height; if (width <= 0 || height <= 0) return;
        auto phones=previewPhones_!=nullptr?previewPhones_:session_->SelectedLine==nullptr?nullptr:session_->SelectedLine->Phonemes;
        double span = session_->Duration / zoom_, scale = width / span;
        Pen^ grid = gcnew Pen(AnimationPlotColors::Grid); Pen^ wave = gcnew Pen(waveform_?AnimationPlotColors::Waveform:Text=="Visemes"?AnimationPlotColors::Track(1):AnimationPlotColors::Primary);
        SolidBrush^ text = gcnew SolidBrush(AnimationPlotColors::Text);
        try
        {
            const int top=PlotTop();
            if(!Compact)g->DrawString(Text, Font, text, 7.0f, 4.0f);
            float labelWidth=g->MeasureString(String::Format("{0:F2}",offset_+span),Font).Width;
            int ticks=10;for each(int candidate in gcnew array<int>{10,5,2,1}){ticks=candidate;if(width/static_cast<float>(ticks)>=labelWidth+8)break;}
            for (int i = 0; i < ticks; ++i)
            {
                float x = static_cast<float>(i * width / static_cast<double>(ticks)); if(height>top)g->DrawLine(grid, x, static_cast<float>(top), x, static_cast<float>(height));
                String^ label=String::Format("{0:F2}",offset_+span*i/ticks);
                float labelX=Math::Max(0.0f,Math::Min(x+2,width-g->MeasureString(label,Font).Width));
                g->DrawString(label, Font, text, labelX, Compact?0.0f:static_cast<float>(Font->Height+8));
            }

            if(height<=top)return;
            if (waveform_ && peaks_ != nullptr)
            {
                float middle = top + (height-top)/2.0f;
                // One physical pixel per bar, with a DPI-scaled gap. Each bar
                // represents the full interval so dense audio keeps its peaks.
                int stride=Math::Max(2,UI::OdysseyThemeManager::Scale(this,3));
                for (int x = 0; x < width; x+=stride)
                {
                    if (cachedAudio_->Duration == 0 || TimeAt(x) >= cachedAudio_->Duration) continue;
                    int first = Math::Min(peaks_->Length - 1, static_cast<int>(TimeAt(x) / cachedAudio_->Duration * peaks_->Length));
                    int last = Math::Min(peaks_->Length, Math::Max(first + 1, static_cast<int>(TimeAt(Math::Min(width,x+stride)) / cachedAudio_->Duration * peaks_->Length)));
                    float peak = 0; for (int j = first; j < last; ++j) peak = Math::Max(peak, peaks_[j]);
                    float amplitude=peak*Math::Max(0,height-top-4)/2.0f;
                    g->DrawLine(wave, static_cast<float>(x), middle-amplitude, static_cast<float>(x), middle+amplitude);
                }
            }
            else if (!waveform_ && phones != nullptr)
            {
                for each (auto phone in phones->Items)
                {
                    float x = static_cast<float>((phone->Start - offset_) * scale), w = static_cast<float>((phone->End - phone->Start) * scale);
                    if (x + w < 0 || x > width) continue;
                    g->DrawRectangle(wave, x, static_cast<float>(top+3), w, Math::Max(1.0f, static_cast<float>(height-top-9)));
                    g->DrawString(Text == "Visemes" ? profile_->Resolve(phone->Symbol) : phone->Symbol, Font, text, x + 2, static_cast<float>(top+6));
                }
            }
            else if(height-top>=Font->Height&&width>16)
            {
                String^ message=waveform_?(cachedAudio_!=nullptr?"Loading waveform...":Compact?"No recording loaded":"Open a WAV or MP3 recording to inspect its waveform."):"No timed data loaded.";
                g->FillRectangle(UI::OdysseyDrawing::Brush(AnimationPlotColors::Background),0,top,width,height-top);
                TextRenderer::DrawText(g,message,Font,Rectangle(8,top,width-16,Math::Max(0,height-top-(PlaybackOverlay?Font->Height+UI::OdysseyThemeManager::Scale(this,8):0))),AnimationPlotColors::Text,AnimationPlotColors::Background,
                    TextFormatFlags::SingleLine|TextFormatFlags::VerticalCenter|TextFormatFlags::EndEllipsis|TextFormatFlags::NoPrefix|TextFormatFlags::NoPadding);
            }
            if(waveform_&&session_->Matches!=nullptr)for each(auto line in session_->Matches->Matches){float x=static_cast<float>((line->Start-offset_)*scale);if(x>=0&&x<width){g->DrawLine(UI::OdysseyDrawing::Pen(AnimationPlotColors::Grid),x,36.0f,x,static_cast<float>(height));}}
            if(waveform_&&zoom_>=4&&session_->SelectedLine!=nullptr&&session_->SelectedLine->Phonemes!=nullptr)for each(auto phone in session_->SelectedLine->Phonemes->Items){float x=static_cast<float>((phone->Start-offset_)*scale);if(x>=0&&x<width){g->DrawLine(UI::OdysseyDrawing::Pen(AnimationPlotColors::Grid),x,static_cast<float>(height-12),x,static_cast<float>(height));}}
            if(session_->SelectedLine!=nullptr)for each(auto marker in session_->SelectedLine->Markers){float x=static_cast<float>((marker->Time-offset_)*scale);if(x>=0&&x<width){g->DrawLine(UI::OdysseyDrawing::Pen(AnimationPlotColors::Primary),x,40.0f,x,static_cast<float>(height));g->DrawString(marker->Name,Font,UI::OdysseyDrawing::Brush(AnimationPlotColors::Primary),x+3,40.0f);}}
        }
        finally { delete text; delete wave; delete grid; }
    }
    Rectangle TimelineControl::OverlayBounds(bool counter)
    {
        int padding=UI::OdysseyThemeManager::Scale(this,4),gap=UI::OdysseyThemeManager::Scale(this,6);
        int width=Math::Min(Math::Max(0,ClientSize.Width/2-2*gap),TextRenderer::MeasureText(counter?PlaybackTimeText:PlaybackStatusText,Font).Width+2*padding);
        int height=Math::Min(ClientSize.Height,Font->Height+2*padding);
        return Rectangle(counter?Math::Max(0,ClientSize.Width-gap-width):gap,Math::Max(0,ClientSize.Height-height),width,height);
    }
    void TimelineControl::DrawPlaybackOverlay(Graphics^ g)
    {
        for(int i=0;i<2;++i){bool counter=i==1;
            auto bounds=OverlayBounds(counter);if(bounds.Width<=0||bounds.Height<=0)continue;
            TextRenderer::DrawText(g,counter?PlaybackTimeText:PlaybackStatusText,Font,bounds,AnimationPlotColors::Text,
                TextFormatFlags::SingleLine|TextFormatFlags::VerticalCenter|TextFormatFlags::EndEllipsis|TextFormatFlags::NoPrefix|(counter?TextFormatFlags::Right:TextFormatFlags::Left));
        }
    }
    void TimelineControl::OnPaint(PaintEventArgs^ e)
    {
        if(themeRevision_!=UI::OdysseyThemeManager::Revision){themeRevision_=UI::OdysseyThemeManager::Revision;dirtyPlot_=true;}
        Control::OnPaint(e);if(Width<=0||Height<=0)return;
        if(plot_==nullptr||plot_->Size!=ClientSize){delete plot_;plot_=gcnew Bitmap(Width,Height);dirtyPlot_=true;}
        if(dirtyPlot_){auto g=Graphics::FromImage(plot_);try{DrawPlot(g);dirtyPlot_=false;}finally{delete g;}}
        e->Graphics->DrawImageUnscaled(plot_,0,0);double scale=Width*zoom_/session_->Duration;
        if(SelectionEnd>SelectionStart&&Height>PlotTop()){auto brush=gcnew SolidBrush(Color::FromArgb(55,AnimationPlotColors::Primary));e->Graphics->FillRectangle(brush,static_cast<float>((SelectionStart-offset_)*scale),static_cast<float>(PlotTop()),static_cast<float>((SelectionEnd-SelectionStart)*scale),static_cast<float>(Height-PlotTop()));delete brush;}
        if(session_->LoopSelection&&session_->LoopEnd>session_->LoopStart){float left=static_cast<float>((session_->LoopStart-offset_)*scale),right=static_cast<float>((session_->LoopEnd-offset_)*scale);e->Graphics->FillRectangle(UI::OdysseyDrawing::Brush(AnimationPlotColors::Primary),left,0.0f,right-left,3.0f);}
        float x=static_cast<float>((session_->Position-offset_)*scale);paintedPlayhead_=x;auto pen=gcnew Pen(AnimationPlotColors::Playhead,2);e->Graphics->DrawLine(pen,x,0.0f,x,static_cast<float>(Height));delete pen;
        if(PlaybackOverlay)DrawPlaybackOverlay(e->Graphics);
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
        offset_ = Math::Max(0.0, Math::Min(session_->Duration - session_->Duration / zoom_, offset_)); dirtyPlot_=true;Invalidate();ViewportChanged(this,EventArgs::Empty);
    }
    void TimelineControl::OnKeyDown(KeyEventArgs^ e)
    {
        Control::OnKeyDown(e);
        if(e->KeyCode==Keys::M){session_->AddMarker();e->Handled=true;}
        if (e->KeyCode == Keys::Left || e->KeyCode == Keys::Right) { session_->Seek(session_->Position + (e->KeyCode == Keys::Left ? -1.0 : 1.0) / session_->Project->FramesPerSecond); e->Handled = true; }
        if (e->KeyCode == Keys::Home) { session_->Seek(0); e->Handled = true; }
    }
}}
