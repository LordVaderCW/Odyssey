#include "TimelineControl.h"
namespace OdysseyLipSync { namespace Controls {
    TimelineControl::TimelineControl(Application::DocumentSession^ session, String^ label, bool waveform)
    {
        session_ = session; waveform_ = waveform; Text = label; zoom_ = 1; profile_ = Odyssey::Classes::Systems::Dialogue::Visemes::VisemeProfile::CreateEnglish(); BackColor = Color::FromArgb(30, 34, 40); ForeColor = Color::Gainsboro;
        SetStyle(ControlStyles::AllPaintingInWmPaint | ControlStyles::UserPaint | ControlStyles::OptimizedDoubleBuffer | ControlStyles::ResizeRedraw | ControlStyles::Selectable, true);
        TabStop = true; Dock = DockStyle::Fill; MinimumSize = Drawing::Size(100, 50);
        session_->Changed += gcnew EventHandler(this, &TimelineControl::RefreshData);
        session_->PositionChanged += gcnew EventHandler(this, &TimelineControl::RefreshPosition);
        RefreshData(this, EventArgs::Empty);
    }
    TimelineControl::~TimelineControl()
    {
        session_->Changed -= gcnew EventHandler(this, &TimelineControl::RefreshData);
        session_->PositionChanged -= gcnew EventHandler(this, &TimelineControl::RefreshPosition);
    }
    void TimelineControl::RefreshData(Object^, EventArgs^)
    {
        if (cachedAudio_ != session_->Audio) { cachedAudio_ = session_->Audio; peaks_ = cachedAudio_ == nullptr ? nullptr : cachedAudio_->Waveform(Math::Min(16000, Math::Max(1, cachedAudio_->FrameCount))); }
        Invalidate();
    }
    void TimelineControl::RefreshPosition(Object^, EventArgs^) { Invalidate(); }
    void TimelineControl::ResetView() { zoom_ = 1; offset_ = 0; Invalidate(); }
    double TimelineControl::TimeAt(int x) { return Math::Max(0.0, Math::Min(session_->Duration, offset_ + x * session_->Duration / (Math::Max(1, ClientSize.Width) * zoom_))); }
    void TimelineControl::OnPaint(PaintEventArgs^ e)
    {
        Control::OnPaint(e); int width = ClientSize.Width, height = ClientSize.Height; if (width <= 0 || height <= 0) return;
        double span = session_->Duration / zoom_, scale = width / span;
        Pen^ grid = gcnew Pen(Color::FromArgb(55, 61, 70)); Pen^ wave = gcnew Pen(Color::FromArgb(78, 187, 204)); Pen^ cursor = gcnew Pen(Color::Orange, 2);
        SolidBrush^ text = gcnew SolidBrush(ForeColor); SolidBrush^ selection = gcnew SolidBrush(Color::FromArgb(55, 130, 180, 240));
        try
        {
            e->Graphics->DrawString(Text, Font, text, 7.0f, 4.0f);
            for (int i = 0; i <= 10; ++i)
            {
                float x = static_cast<float>(i * width / 10.0); e->Graphics->DrawLine(grid, x, 23.0f, x, static_cast<float>(height));
                e->Graphics->DrawString(String::Format("{0:F2}", offset_ + span * i / 10), Font, text, x + 2, 23.0f);
            }
            if (SelectionEnd > SelectionStart) e->Graphics->FillRectangle(selection, static_cast<float>((SelectionStart - offset_) * scale), 42.0f, static_cast<float>((SelectionEnd - SelectionStart) * scale), static_cast<float>(height - 42));
            if (waveform_ && peaks_ != nullptr)
            {
                float middle = 42 + (height - 42) / 2.0f;
                for (int x = 0; x < width; ++x)
                {
                    if (cachedAudio_->Duration == 0 || TimeAt(x) >= cachedAudio_->Duration) continue;
                    int first = Math::Min(peaks_->Length - 1, static_cast<int>(TimeAt(x) / cachedAudio_->Duration * peaks_->Length));
                    int last = Math::Min(peaks_->Length, Math::Max(first + 1, static_cast<int>(TimeAt(x + 1) / cachedAudio_->Duration * peaks_->Length)));
                    float peak = 0; for (int j = first; j < last; ++j) peak = Math::Max(peak, peaks_[j]);
                    e->Graphics->DrawLine(wave, static_cast<float>(x), middle - peak * (height - 48) / 2, static_cast<float>(x), middle + peak * (height - 48) / 2);
                }
            }
            else if (!waveform_ && session_->SelectedLine != nullptr && session_->SelectedLine->Phonemes != nullptr)
            {
                for each (auto phone in session_->SelectedLine->Phonemes->Items)
                {
                    float x = static_cast<float>((phone->Start - offset_) * scale), w = static_cast<float>((phone->End - phone->Start) * scale);
                    if (x + w < 0 || x > width) continue;
                    e->Graphics->DrawRectangle(wave, x, 45.0f, w, Math::Max(1.0f, static_cast<float>(height - 51)));
                    e->Graphics->DrawString(Text == "Visemes" ? profile_->Resolve(phone->Symbol) : phone->Symbol, Font, text, x + 2, 48.0f);
                }
            }
            else e->Graphics->DrawString(waveform_ ? "Open a WAV or MP3 recording to inspect its waveform." : "No timed data loaded.", Font, text, 8.0f, 48.0f);
            float position = static_cast<float>((session_->Position - offset_) * scale); e->Graphics->DrawLine(cursor, position, 0.0f, position, static_cast<float>(height));
        }
        finally { delete selection; delete text; delete cursor; delete wave; delete grid; }
    }
    void TimelineControl::OnMouseDown(MouseEventArgs^ e)
    {
        Control::OnMouseDown(e); Focus();
        if (e->Button == System::Windows::Forms::MouseButtons::Left) { if ((ModifierKeys & Keys::Shift) == Keys::Shift) { SelectionStart = TimeAt(e->X); SelectionEnd = SelectionStart; } else session_->Seek(TimeAt(e->X)); }
    }
    void TimelineControl::OnMouseMove(MouseEventArgs^ e)
    {
        Control::OnMouseMove(e);
        if (e->Button == System::Windows::Forms::MouseButtons::Left) { if ((ModifierKeys & Keys::Shift) == Keys::Shift) { SelectionEnd = Math::Max(SelectionStart, TimeAt(e->X)); Invalidate(); } else session_->Seek(TimeAt(e->X)); }
    }
    void TimelineControl::OnMouseWheel(MouseEventArgs^ e)
    {
        Control::OnMouseWheel(e);
        double anchor = TimeAt(e->X);
        if ((ModifierKeys & Keys::Control) == Keys::Control) { zoom_ = Math::Max(1.0, Math::Min(256.0, zoom_ * (e->Delta > 0 ? 1.25 : 0.8))); offset_ = anchor - e->X * session_->Duration / (Math::Max(1, ClientSize.Width) * zoom_); }
        else offset_ += (e->Delta > 0 ? -1 : 1) * session_->Duration / zoom_ * 0.1;
        offset_ = Math::Max(0.0, Math::Min(session_->Duration - session_->Duration / zoom_, offset_)); Invalidate();
    }
    void TimelineControl::OnKeyDown(KeyEventArgs^ e)
    {
        Control::OnKeyDown(e);
        if (e->KeyCode == Keys::Left || e->KeyCode == Keys::Right) { session_->Seek(session_->Position + (e->KeyCode == Keys::Left ? -1.0 : 1.0) / session_->Project->FramesPerSecond); e->Handled = true; }
        if (e->KeyCode == Keys::Home) { session_->Seek(0); e->Handled = true; }
    }
}}
