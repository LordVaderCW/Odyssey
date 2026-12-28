#include "../UI/OdysseyUI.h"
#include "PhonemeEditorForm.h"
using namespace Odyssey::Classes::Systems::Dialogue::Phonetics;
namespace OdysseyLipSync { namespace Forms {
    PhonemeEditorForm::PhonemeEditorForm(Application::DocumentSession^ session)
    {
        session_ = session; Text = "Manual phoneme timing — OdysseyLipSync"; Size = Drawing::Size(720,480); MinimumSize = Drawing::Size(500,320);
        auto split = gcnew OdysseyLipSync::UI::OdysseySplitContainer(); split->Size = Drawing::Size(700,400); split->SplitterDistance = 350; split->Dock = DockStyle::Fill;
        phones_ = gcnew OdysseyLipSync::UI::OdysseyListBox(); phones_->Dock = DockStyle::Fill; properties_ = gcnew OdysseyLipSync::UI::OdysseyPropertyInspector(); properties_->Dock = DockStyle::Fill;
        split->Panel1->Controls->Add(OdysseyLipSync::UI::OdysseyScrollHost::Wrap(phones_)); split->Panel2->Controls->Add(properties_); Controls->Add(split);
        auto label = gcnew Label(); label->Text = "Seconds are authoritative. Regenerate from existing phonemes after correction; manual curves are protected."; label->Dock = DockStyle::Bottom; label->Height = 36; Controls->Add(label);
        phones_->SelectedIndexChanged += gcnew EventHandler(this, &PhonemeEditorForm::SelectPhone);
        properties_->BeforeEdit += gcnew EventHandler(this, &PhonemeEditorForm::CaptureBaseline);
        properties_->Edited += gcnew EventHandler(this, &PhonemeEditorForm::EditPhone);
        session_->Changed += gcnew EventHandler(this, &PhonemeEditorForm::RefreshDocument); RefreshDocument(this, EventArgs::Empty);
    }
    PhonemeEditorForm::~PhonemeEditorForm() { session_->Changed -= gcnew EventHandler(this, &PhonemeEditorForm::RefreshDocument); }
    void PhonemeEditorForm::RefreshDocument(Object^, EventArgs^)
    {
        refreshing_ = true; int selected = phones_->SelectedIndex; phones_->BeginUpdate();
        try
        {
            phones_->Items->Clear(); auto line = session_->SelectedLine;
            if (line != nullptr && line->Phonemes != nullptr) for each (auto phone in line->Phonemes->Items)
                phones_->Items->Add(String::Format("{0:F3} – {1:F3}   {2}   {3}",phone->Start,phone->End,phone->Symbol,phone->Word));
            if (phones_->Items->Count > 0) phones_->SelectedIndex = Math::Max(0,Math::Min(phones_->Items->Count-1,selected));
        }
        finally { phones_->EndUpdate(); refreshing_ = false; }
        SelectPhone(this, EventArgs::Empty);
    }
    void PhonemeEditorForm::SelectPhone(Object^, EventArgs^)
    {
        if (refreshing_) return; auto line = session_->SelectedLine; int index = phones_->SelectedIndex;
        properties_->SelectedObject = line != nullptr && line->Phonemes != nullptr && index >= 0 ? line->Phonemes->Items[index] : nullptr;
        before_ = session_->Snapshot();
    }
    void PhonemeEditorForm::CaptureBaseline(Object^,EventArgs^){before_=session_->Snapshot();}
    void PhonemeEditorForm::EditPhone(Object^, EventArgs^)
    {
        try { auto phone = safe_cast<TimedPhoneme^>(properties_->SelectedObject); phone->Manual = true; session_->CommitProperties(before_); }
        catch (Exception^ error) { MessageBox::Show(this,error->Message,"Invalid phoneme correction",MessageBoxButtons::OK,MessageBoxIcon::Error); }
    }
}}
