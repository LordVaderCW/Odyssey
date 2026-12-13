#include "AnimationGraphControl.h"
namespace OdysseyLipSync { namespace Controls {
    AnimationGraphControl::AnimationGraphControl(Application::DocumentSession^ session)
    {
        session_ = session; key_ = -1; zoom_ = 1; vertical_ = 1; Dock = DockStyle::Fill; TabStop = true; BackColor = Color::FromArgb(30,34,40);
        SetStyle(ControlStyles::AllPaintingInWmPaint | ControlStyles::UserPaint | ControlStyles::OptimizedDoubleBuffer | ControlStyles::ResizeRedraw | ControlStyles::Selectable, true);
        session_->Changed += gcnew EventHandler(this, &AnimationGraphControl::RefreshData); session_->PositionChanged += gcnew EventHandler(this, &AnimationGraphControl::RefreshPosition);
    }
    AnimationGraphControl::~AnimationGraphControl() { session_->Changed -= gcnew EventHandler(this, &AnimationGraphControl::RefreshData); session_->PositionChanged -= gcnew EventHandler(this, &AnimationGraphControl::RefreshPosition); }
    void AnimationGraphControl::RefreshData(Object^, EventArgs^) { key_ = -1; dragging_ = false; Capture = false; Invalidate(); }
    void AnimationGraphControl::RefreshPosition(Object^, EventArgs^) { Invalidate(); }
    FacialCurve^ AnimationGraphControl::CurrentCurve() { return session_->Animation != nullptr && curve_ >= 0 && curve_ < session_->Animation->Curves->Count ? session_->Animation->Curves[curve_] : nullptr; }
    double AnimationGraphControl::TimeAt(int x) { double seconds = Math::Max(0.0, Math::Min(session_->Duration, offset_ + x * session_->Duration / (Math::Max(1, Width)*zoom_))); return Math::Round(seconds * session_->Project->FramesPerSecond) / session_->Project->FramesPerSecond; }
    double AnimationGraphControl::ValueAt(int y) { return Math::Max(0.0, Math::Min(1.0, (Height - 25.0 - y) / (Math::Max(1, Height - 65)*vertical_))); }
    void AnimationGraphControl::OnPaint(PaintEventArgs^ e)
    {
        Control::OnPaint(e); auto animation = session_->Animation;
        e->Graphics->DrawString("PgUp/PgDn: channel • double-click: key • Del: remove • I: interpolation • V: visibility • L: lock", Font, Brushes::Gainsboro, 4.0f, 3.0f);
        if (animation == nullptr) { e->Graphics->DrawString("Generate an estimated animation or import a resource.", Font, Brushes::Gainsboro, 10.0f, 60.0f); return; }
        array<Color>^ colors = gcnew array<Color>{Color::Turquoise,Color::Salmon,Color::Gold,Color::Orchid,Color::LightGreen,Color::CornflowerBlue};
        float scale = static_cast<float>(Width * zoom_ / session_->Duration); double graphHeight = Math::Max(1, Height - 65)*vertical_;
        for (int i = 0; i < animation->Curves->Count; ++i)
        {
            auto curve = animation->Curves[i]; Color color = colors[i % colors->Length]; Pen^ pen = gcnew Pen(color, i == curve_ ? 2.0f : 1.0f); SolidBrush^ brush = gcnew SolidBrush(color);
            try
            {
                int legendIndex = i - (curve_/6)*6;
                if (legendIndex >= 0 && legendIndex < 6) e->Graphics->DrawString((i == curve_ ? "● " : "") + curve->Channel + (curve->Locked ? " [L]" : curve->Manual ? " *" : ""), Font, brush, static_cast<float>(legendIndex * 104), 21.0f);
                if (!curve->Visible) continue;
                float previousY = static_cast<float>(Height - 25 - curve->Evaluate(offset_) * graphHeight);
                for (int x = 1; x < Width; ++x) { float y = static_cast<float>(Height - 25 - curve->Evaluate(offset_ + x / scale) * graphHeight); e->Graphics->DrawLine(pen, static_cast<float>(x-1), previousY, static_cast<float>(x), y); previousY = y; }
                if (i == curve_) for (int j = 0; j < curve->Keys->Count; ++j) { auto key = curve->Keys[j]; float x = static_cast<float>(key->Time-offset_)*scale, y = static_cast<float>(Height-25-key->Value*graphHeight); e->Graphics->FillRectangle(j == key_ ? Brushes::White : brush, x-2, y-2, 5.0f, 5.0f); }
            }
            finally { delete pen; delete brush; }
        }
        float position = static_cast<float>(session_->Position-offset_) * scale; e->Graphics->DrawLine(Pens::Orange, position, 40.0f, position, static_cast<float>(Height));
    }
    void AnimationGraphControl::OnMouseDown(MouseEventArgs^ e)
    {
        Control::OnMouseDown(e); Focus(); if (e->Button != System::Windows::Forms::MouseButtons::Left) return;
        if (e->Y < 40) { curve_ = (curve_/6)*6+e->X / 104; key_ = -1; Invalidate(); return; }
        auto curve = CurrentCurve(); key_ = -1; if (curve == nullptr) return;
        double best = 64;
        for (int i = 0; i < curve->Keys->Count; ++i)
        {
            auto key = curve->Keys[i]; double dx = (key->Time-offset_) / session_->Duration * Width * zoom_ - e->X, dy = Height - 25 - key->Value * Math::Max(1,Height-65)*vertical_ - e->Y;
            double distance = dx*dx+dy*dy; if (distance < best) { key_ = i; best = distance; }
        }
        if (key_ >= 0 && !curve->Locked) { before_ = session_->Snapshot(); dragging_ = true; Capture = true; }
        else session_->Seek(TimeAt(e->X)); Invalidate();
    }
    void AnimationGraphControl::OnMouseMove(MouseEventArgs^ e)
    {
        Control::OnMouseMove(e); auto curve = CurrentCurve(); if (!dragging_ || curve == nullptr || key_ < 0) return;
        double time = Math::Min(session_->Animation->Duration, TimeAt(e->X));
        if ((key_ == 0 || time > curve->Keys[key_-1]->Time) && (key_+1 == curve->Keys->Count || time < curve->Keys[key_+1]->Time)) curve->Keys[key_]->Time = time;
        curve->Keys[key_]->Value = ValueAt(e->Y); curve->Manual = true; Invalidate();
    }
    void AnimationGraphControl::Commit()
    {
        dragging_ = false; Capture = false;
        if (before_ != nullptr)
        {
            int selected = key_; String^ previous = before_; before_ = nullptr; session_->CommitProperties(previous);
            auto curve = CurrentCurve(); key_ = curve != nullptr && selected < curve->Keys->Count ? selected : -1; Invalidate();
        }
    }
    void AnimationGraphControl::OnMouseUp(MouseEventArgs^ e) { Control::OnMouseUp(e); Commit(); }
    void AnimationGraphControl::OnMouseDoubleClick(MouseEventArgs^ e)
    {
        Control::OnMouseDoubleClick(e); Commit(); auto curve = CurrentCurve(); if (curve == nullptr || curve->Locked || e->Y < 40) return;
        double time = Math::Min(session_->Animation->Duration, TimeAt(e->X)); int index = 0;
        while (index < curve->Keys->Count && curve->Keys[index]->Time < time) ++index;
        if (index < curve->Keys->Count && Math::Abs(curve->Keys[index]->Time - time) < 1e-8) return;
        before_ = session_->Snapshot(); auto key = gcnew FacialKey(); key->Time = time; key->Value = ValueAt(e->Y); key->Interpolation = FacialInterpolation::Linear;
        curve->Keys->Insert(index, key); curve->Manual = true; Commit();
    }
    bool AnimationGraphControl::IsInputKey(Keys keyData) { return keyData == Keys::Delete || keyData == Keys::I || Control::IsInputKey(keyData); }
    void AnimationGraphControl::OnMouseWheel(MouseEventArgs^ e)
    {
        Control::OnMouseWheel(e); double anchor=TimeAt(e->X), factor=e->Delta>0?1.25:0.8;
        if ((ModifierKeys & Keys::Control) == Keys::Control) { zoom_=Math::Max(1.0,Math::Min(256.0,zoom_*factor)); offset_=anchor-e->X*session_->Duration/(Math::Max(1,Width)*zoom_); }
        else if ((ModifierKeys & Keys::Shift) == Keys::Shift) vertical_=Math::Max(0.25,Math::Min(8.0,vertical_*factor));
        else offset_+=(e->Delta>0?-1:1)*session_->Duration/zoom_*0.1;
        offset_=Math::Max(0.0,Math::Min(session_->Duration-session_->Duration/zoom_,offset_)); Invalidate();
    }
    void AnimationGraphControl::OnKeyDown(KeyEventArgs^ e)
    {
        Control::OnKeyDown(e);
        if (session_->Animation != nullptr && (e->KeyCode == Keys::PageDown || e->KeyCode == Keys::PageUp))
        { curve_=Math::Max(0,Math::Min(session_->Animation->Curves->Count-1,curve_+(e->KeyCode==Keys::PageDown?1:-1))); key_=-1; Invalidate(); e->Handled=true; return; }
        auto curve = CurrentCurve(); if (curve == nullptr) return;
        if (e->KeyCode == Keys::V || e->KeyCode == Keys::L) { before_=session_->Snapshot(); if(e->KeyCode==Keys::V)curve->Visible=!curve->Visible;else curve->Locked=!curve->Locked;Commit();e->Handled=true;return; }
        if (curve->Locked || key_ < 0 || key_ >= curve->Keys->Count) return;
        if (e->KeyCode != Keys::Delete && e->KeyCode != Keys::I) return;
        before_ = session_->Snapshot(); if (e->KeyCode == Keys::Delete) curve->Keys->RemoveAt(key_);
        else curve->Keys[key_]->Interpolation = static_cast<FacialInterpolation>((static_cast<int>(curve->Keys[key_]->Interpolation)+1)%4);
        curve->Manual = true; Commit(); e->Handled = true;
    }
}}
