#include "../UI/OdysseyUI.h"
// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "AudioMatchForm.h"
using namespace System::IO;
namespace OdysseyLipSync { namespace Forms {
    void AudioMatchForm::PausePlayback(Object^,EventArgs^) { session_->Pause(); }
    void AudioMatchForm::StopPlayback(Object^,EventArgs^) { session_->Stop(); }
    AudioMatchForm::AudioMatchForm(Application::DocumentSession^ session, DialogueAudioMatchReport^ report)
    {
        session_ = session; report_ = report; audio_ = session->Audio;
        Text = "Recording / screenplay matches — OdysseyLipSync"; Size = Drawing::Size(1150, 650); MinimumSize = Drawing::Size(800, 450);
        auto summary = gcnew Label(); summary->Dock = DockStyle::Top; summary->Height = 62; summary->Padding = System::Windows::Forms::Padding(8);
        summary->Text = String::Format("{0} — {1} candidate lines, {2:P1} of recognised words matched.\r\nAudition every candidate. Speaker names come from the script. These are word matches, not phoneme forced alignment.", report->RecordingName, report->Matches->Count, report->RecordingCoverage);
        auto buttons = gcnew OdysseyLipSync::UI::OdysseyFlowLayoutPanel(); buttons->Dock = DockStyle::Bottom; buttons->Height = 42; buttons->Padding = System::Windows::Forms::Padding(4);
        auto seek = gcnew OdysseyLipSync::UI::OdysseyButton(); seek->Text = "Seek to match"; seek->AutoSize = true; seek->Click += gcnew EventHandler(this, &AudioMatchForm::SeekSelected); buttons->Controls->Add(seek);
        auto play = gcnew OdysseyLipSync::UI::OdysseyButton(); play->Text = "Play"; play->AutoSize = true; play->Click += gcnew EventHandler(this, &AudioMatchForm::PlaySelected); buttons->Controls->Add(play);
        auto pause=gcnew OdysseyLipSync::UI::OdysseyButton();pause->Text="Pause";pause->AutoSize=true;pause->Click+=gcnew EventHandler(this,&AudioMatchForm::PausePlayback);buttons->Controls->Add(pause);
        auto stop=gcnew OdysseyLipSync::UI::OdysseyButton();stop->Text="Stop";stop->AutoSize=true;stop->Click+=gcnew EventHandler(this,&AudioMatchForm::StopPlayback);buttons->Controls->Add(stop);
        auto exportButton = gcnew OdysseyLipSync::UI::OdysseyButton(); exportButton->Text = "Export match report…"; exportButton->AutoSize = true; exportButton->Click += gcnew EventHandler(this, &AudioMatchForm::Export); buttons->Controls->Add(exportButton);
        grid_ = gcnew OdysseyLipSync::UI::OdysseyGridView(); grid_->Dock = DockStyle::Fill; grid_->ReadOnly = true; grid_->AllowUserToAddRows = false; grid_->AllowUserToDeleteRows = false;
        grid_->AutoGenerateColumns = false; grid_->SelectionMode = DataGridViewSelectionMode::FullRowSelect; grid_->MultiSelect = false;
        for each (String^ name in gcnew array<String^>{"Character","Text","Start","End","Coverage","AcousticConfidence","NeedsReview","Scene","BranchContext"})
        {
            auto column = gcnew DataGridViewTextBoxColumn(); column->Name = name; column->HeaderText = name; column->DataPropertyName = name;
            column->Width = name == "Text" ? 360 : name == "Scene" ? 220 : 100;
            if (name == "Start" || name == "End") column->DefaultCellStyle->Format = "F3";
            if (name == "Coverage" || name == "AcousticConfidence") column->DefaultCellStyle->Format = "P1";
            grid_->Columns->Add(column);
        }
        grid_->DataSource = gcnew System::ComponentModel::BindingList<DialogueAudioMatch^>(report_->Matches);
        Controls->Add(OdysseyLipSync::UI::OdysseyScrollHost::Wrap(grid_)); Controls->Add(summary); Controls->Add(buttons);
    }
    void AudioMatchForm::SeekSelected(Object^, EventArgs^)
    {
        if (grid_->CurrentRow == nullptr) return;
        auto match = safe_cast<DialogueAudioMatch^>(grid_->CurrentRow->DataBoundItem);
        if (session_->Audio != audio_) session_->SetAudio(audio_);
        session_->Seek(match->Start);
    }
    void AudioMatchForm::PlaySelected(Object^ sender, EventArgs^ e)
    {
        try { if (!session_->IsPlaying) SeekSelected(sender, e); session_->Play(); }
        catch (Exception^ error) { MessageBox::Show(this, error->Message, "Audio playback"); }
    }
    void AudioMatchForm::Export(Object^, EventArgs^)
    {
        auto dialog = gcnew SaveFileDialog();
        try
        {
            dialog->Filter = "Odyssey audio matching report (*.json)|*.json"; dialog->FileName = Path::GetFileNameWithoutExtension(report_->RecordingName) + "-matches.json";
            if (dialog->ShowDialog(this) == System::Windows::Forms::DialogResult::OK)
                Odyssey::Classes::Systems::Dialogue::Serialization::DialogueProjectSerializer::WriteAtomic(dialog->FileName, report_->ToJson());
        }
        catch (Exception^ error) { MessageBox::Show(this, error->Message, "Export failed"); }
        finally { delete dialog; }
    }
}}
