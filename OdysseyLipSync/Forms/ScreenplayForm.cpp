#include "../UI/OdysseyUI.h"
#include "ScreenplayForm.h"
namespace OdysseyLipSync { namespace Forms {
    ScreenplayForm::ScreenplayForm(Application::DocumentSession^ session)
    {
        session_ = session; original_ = session->Project->Screenplay;
        Text = "Screenplay — OdysseyLipSync"; Size = System::Drawing::Size(900, 650); MinimumSize = System::Drawing::Size(520, 350);
        StartPosition = FormStartPosition::CenterParent;
        editor_ = gcnew OdysseyLipSync::UI::OdysseyRichTextBox(); editor_->Dock = DockStyle::Fill; editor_->Text = original_; editor_->AcceptsTab = true;
        editorFont_ = gcnew System::Drawing::Font("Consolas", 11); editor_->Font = editorFont_; editor_->DetectUrls = false;
        Button^ apply = gcnew OdysseyLipSync::UI::OdysseyButton(); apply->Text = "Apply screenplay"; apply->Dock = DockStyle::Bottom; apply->Height = 34;
        apply->Click += gcnew EventHandler(this, &ScreenplayForm::Apply);
        Controls->Add(OdysseyLipSync::UI::OdysseyScrollHost::Wrap(editor_)); Controls->Add(apply); FormClosing += gcnew FormClosingEventHandler(this, &ScreenplayForm::Closing);
    }
    ScreenplayForm::~ScreenplayForm() { delete editor_; delete editorFont_; }
    void ScreenplayForm::Apply(Object^, EventArgs^)
    {
        try
        {
            if (session_->Project->Screenplay != original_) throw gcnew InvalidOperationException("The screenplay changed in another editor. Close this window and reopen it before applying edits.");
            session_->SetScreenplay(editor_->Text); original_ = editor_->Text;
        }
        catch (Exception^ error) { MessageBox::Show(this, error->Message, "Screenplay", MessageBoxButtons::OK, MessageBoxIcon::Error); }
    }
    void ScreenplayForm::Closing(Object^, FormClosingEventArgs^ e)
    {
        if (editor_->Text != original_ && MessageBox::Show(this, "Discard unapplied screenplay edits?", "Screenplay", MessageBoxButtons::YesNo, MessageBoxIcon::Question) != System::Windows::Forms::DialogResult::Yes) e->Cancel = true;
    }
}}
