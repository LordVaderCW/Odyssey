// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "RecordingPreviewForm.h"
#include "../UI/OdysseyUI.h"
#include "UpperFaceEditorForm.h"
using namespace System::IO;
using namespace System::Drawing;
using namespace Odyssey::Classes::Systems::Dialogue::Script;
using namespace Odyssey::Classes::Systems::Dialogue::Serialization;
using namespace Odyssey::Classes::Systems::Dialogue::Providers;
using namespace Odyssey::Classes::Systems::Dialogue::Animation;
namespace OdysseyLipSync { namespace Forms {
    void RecordingPreviewForm::PausePlayback(Object^,EventArgs^) { session_->Pause(); }
    void RecordingPreviewForm::StopPlayback(Object^,EventArgs^) { session_->Stop(); }
    RecordingPreviewForm::RecordingPreviewForm(DialogueAudioMatchReport^ report, Odyssey::Classes::Systems::Dialogue::Audio::PcmAudio^ audio, String^ sourceAudio, String^ directory)
    {
        report_ = report; sourceAudio_ = sourceAudio; directory_ = directory; activeMatch_ = -1;
        ownsSession_ = true; session_ = gcnew Application::DocumentSession(); session_->SetAudio(audio);
        InitializeView();
    }
    RecordingPreviewForm::RecordingPreviewForm(Application::DocumentSession^ session)
    {
        if(session==nullptr) throw gcnew ArgumentNullException("session");
        session_=session; ready_=true; activeMatch_=-1;
        InitializeView(); SetReport(nullptr);
    }
    void RecordingPreviewForm::InitializeView()
    {
        Text = "Recording performance — OdysseyLipSync"; Size = Drawing::Size(1280,720); MinimumSize = Drawing::Size(1024,640);
        StartPosition = FormStartPosition::CenterParent;
        auto summary = gcnew Label(); summary->Dock = DockStyle::Top; summary->Height = 65; summary->Padding = System::Windows::Forms::Padding(10);
        summary_=summary;
        auto body = gcnew OdysseyLipSync::UI::OdysseySplitContainer(); body->Size = Drawing::Size(1200,600); body->Dock = DockStyle::Fill; body->Orientation = Orientation::Horizontal; body->SplitterDistance = 370;
        body->Panel1MinSize = 220; body->Panel2MinSize = 140;
        auto top = gcnew OdysseyLipSync::UI::OdysseySplitContainer(); top->Size = Drawing::Size(1200,370); top->Dock = DockStyle::Fill; top->SplitterDistance = 760;
        top->Panel1MinSize = 450; top->Panel2MinSize = 300; body->Panel1->Controls->Add(top);
        grid_ = gcnew OdysseyLipSync::UI::OdysseyGridView(); grid_->Dock = DockStyle::Fill; grid_->ReadOnly = true; grid_->AutoGenerateColumns = false;
        grid_->AllowUserToAddRows = false; grid_->AllowUserToDeleteRows = false; grid_->MultiSelect = false; grid_->RowHeadersVisible = false;
        grid_->SelectionMode = DataGridViewSelectionMode::FullRowSelect; grid_->RowTemplate->Height = 28;
        for each (String^ name in gcnew array<String^>{"Character","Text","Start","End","NeedsReview"})
        {
            auto column = gcnew DataGridViewTextBoxColumn(); column->Name = name; column->HeaderText = name; column->DataPropertyName = name;
            column->Width = name == "Character" ? 100 : 80; column->SortMode = DataGridViewColumnSortMode::NotSortable;
            if (name == "Text") { column->AutoSizeMode = DataGridViewAutoSizeColumnMode::Fill; column->MinimumWidth = 200; }
            if (name == "Start" || name == "End") column->DefaultCellStyle->Format = "F2";
            grid_->Columns->Add(column);
        }
        grid_->CellDoubleClick += gcnew DataGridViewCellEventHandler(this,&RecordingPreviewForm::SeekRow);
        top->Panel1->Controls->Add(OdysseyLipSync::UI::OdysseyScrollHost::Wrap(grid_));
        top->Panel2->Controls->Add(gcnew OdysseyLipSync::Controls::FacialPreviewControl(session_));
        detail_ = gcnew Label(); detail_->Dock = DockStyle::Bottom; detail_->Height = 35; top->Panel2->Controls->Add(detail_);
        auto tabs = gcnew OdysseyLipSync::UI::OdysseyTabControl(); tabs->Dock = DockStyle::Fill;
        array<Control^>^ views = gcnew array<Control^>{gcnew OdysseyLipSync::Controls::TimelineControl(session_,"Waveform",true),
            gcnew OdysseyLipSync::Controls::TimelineControl(session_,"Phonemes",false), gcnew OdysseyLipSync::Controls::TimelineControl(session_,"Visemes",false),
            gcnew OdysseyLipSync::Controls::AnimationGraphControl(session_)};
        array<String^>^ titles = gcnew array<String^>{"Audio waveform","Phonemes","Visemes","Facial curves"};
        for (int i=0;i<views->Length;++i) { auto page=gcnew TabPage(titles[i]); views[i]->Dock=DockStyle::Fill; page->Controls->Add(views[i]); tabs->TabPages->Add(page); }
        body->Panel2->Controls->Add(tabs);
        caption_=gcnew Label(); caption_->Dock=DockStyle::Bottom; caption_->Height=70; caption_->Padding=System::Windows::Forms::Padding(10);
        auto buttons=gcnew OdysseyLipSync::UI::OdysseyFlowLayoutPanel(); buttons->Dock=DockStyle::Bottom; buttons->Height=40;
        auto play=gcnew OdysseyLipSync::UI::OdysseyButton(); play->Text="Play"; play->AutoSize=true; play->Click+=gcnew EventHandler(this,&RecordingPreviewForm::Play); buttons->Controls->Add(play);
        auto pause=gcnew OdysseyLipSync::UI::OdysseyButton();pause->Text="Pause";pause->AutoSize=true;pause->Click+=gcnew EventHandler(this,&RecordingPreviewForm::PausePlayback);buttons->Controls->Add(pause);
        auto stop=gcnew OdysseyLipSync::UI::OdysseyButton();stop->Text="Stop";stop->AutoSize=true;stop->Click+=gcnew EventHandler(this,&RecordingPreviewForm::StopPlayback);buttons->Controls->Add(stop);
        auto restart=gcnew OdysseyLipSync::UI::OdysseyButton(); restart->Text="Restart"; restart->Click+=gcnew EventHandler(this,&RecordingPreviewForm::Restart); buttons->Controls->Add(restart);
        auto seek=gcnew OdysseyLipSync::UI::OdysseyButton(); seek->Text="Audition selected line"; seek->AutoSize=true; seek->Click+=gcnew EventHandler(this,&RecordingPreviewForm::Seek); buttons->Controls->Add(seek);
        auto save=gcnew OdysseyLipSync::UI::OdysseyButton(); save->Text="Save corrections"; save->AutoSize=true; save->Click+=gcnew EventHandler(this,&RecordingPreviewForm::SaveCorrections); buttons->Controls->Add(save);
        auto upper=gcnew OdysseyLipSync::UI::OdysseyButton(); upper->Text="Eyes / eyebrows"; upper->AutoSize=true; upper->Click+=gcnew EventHandler(this,&RecordingPreviewForm::EditUpperFace); buttons->Controls->Add(upper);
        loop_=gcnew OdysseyLipSync::UI::OdysseyCheckBox(); loop_->Text="Loop recording"; loop_->Checked=ownsSession_; loop_->Visible=ownsSession_; loop_->AutoSize=true; buttons->Controls->Add(loop_);
        state_=gcnew Label(); state_->AutoSize=true; state_->Text="Generating estimated phonemes and six facial curves…"; buttons->Controls->Add(state_);
        Controls->Add(body); Controls->Add(caption_); Controls->Add(buttons); Controls->Add(summary);
        cancellation_=gcnew System::Threading::CancellationTokenSource(); worker_=gcnew BackgroundWorker();
        worker_->DoWork+=gcnew DoWorkEventHandler(this,&RecordingPreviewForm::Generate); worker_->RunWorkerCompleted+=gcnew RunWorkerCompletedEventHandler(this,&RecordingPreviewForm::Generated);
        timer_=gcnew Timer(); timer_->Interval=16; timer_->Tick+=gcnew EventHandler(this,&RecordingPreviewForm::Tick);
        Shown+=gcnew EventHandler(this,&RecordingPreviewForm::Begin); FormClosing+=gcnew FormClosingEventHandler(this,&RecordingPreviewForm::Closing);
        SetReport(report_);
        if(!ownsSession_) state_->Text="Shared project and playback; edits are saved with the main project.";
    }
    void RecordingPreviewForm::SetReport(DialogueAudioMatchReport^ report)
    {
        if(report_!=report || grid_->DataSource==nullptr)
        {
            report_=report; session_->SetMatches(report); activeMatch_=-2;
            grid_->DataSource=report==nullptr ? nullptr : gcnew BindingList<DialogueAudioMatch^>(report->Matches);
        }
        summary_->Text=report==nullptr ? "Current project performance | shared playback and animation\r\nNo matching report for this audio. A verified matches.json beside the project is loaded with its recording."
            : String::Format("{0} | {1} candidate dialogue paragraphs | {2:P1} recognised-word coverage\r\n{3} Schematic MetaHuman bone-map preview. Speaker names come from the screenplay.",report->RecordingName,report->Matches->Count,report->RecordingCoverage,session_->SelectedLine!=nullptr && session_->SelectedLine->Phonemes!=nullptr && !session_->SelectedLine->Phonemes->Estimated ? "Acoustically aligned phonemes." : "Estimated or unavailable phoneme timing; review before production.");
    }
    RecordingPreviewForm::~RecordingPreviewForm()
    {
        cancellation_->Cancel(); delete timer_; delete worker_;
        for each(Form^ owned in OwnedForms) delete owned;
        while (Controls->Count>0) delete Controls[0]; if(ownsSession_) delete session_; delete cancellation_;
    }
    void RecordingPreviewForm::Begin(Object^,EventArgs^) { if(!ownsSession_) { timer_->Start(); return; } SaveStatus("generating"); worker_->RunWorkerAsync(); }
    void RecordingPreviewForm::Generate(Object^,DoWorkEventArgs^ e)
    {
        auto token=cancellation_->Token;
        auto project=gcnew DialogueProject(); project->Name=Path::GetFileNameWithoutExtension(sourceAudio_)+" — recording performance (estimated phones)";
        auto line=gcnew DialogueLine(); line->Character="RECORDING PERFORMANCE";
        line->Scene=report_->Matches->Count>0 ? report_->Matches[0]->Scene : "Recording";
        auto text=gcnew System::Text::StringBuilder(); for each(auto word in report_->Recognition->Words) { text->Append(word->Text->Trim()); text->Append(" "); }
        line->Text=text->ToString()->Trim(); line->Language=report_->Recognition->Language;
        line->Direction="Aggregate recording preview. Script speaker associations are in matches.json. Phoneme subdivisions are estimated, not acoustically aligned.";
        auto estimator=gcnew WordTimedPhonemeEstimator(nullptr,gcnew EnglishGraphemeProvider());
        line->Phonemes=estimator->Generate(report_->Recognition,token); line->Phonemes->DialogueId=line->Id;
        token.ThrowIfCancellationRequested(); line->Animation=FacialAnimationGenerator::Generate(line->Phonemes,project->FramesPerSecond,1,nullptr);
        line->Status=DialogueStatus::Animated; line->AudioPath="Audio/"+Path::GetFileName(sourceAudio_);
        project->Lines->Add(line); project->Screenplay=ScreenplayParser::ToTaggedText(project->Lines);
        token.ThrowIfCancellationRequested(); Directory::CreateDirectory(Path::Combine(directory_,"Audio"));
        File::Copy(sourceAudio_,Path::Combine(directory_,line->AudioPath),false);
        DialogueProjectSerializer::WriteAtomic(Path::Combine(directory_,"matches.json"),report_->ToJson());
        DialogueProjectSerializer::WriteAtomic(Path::Combine(directory_,"phonemes.json"),PerformanceResourceSerializer::WritePhonemes(line->Phonemes));
        DialogueProjectSerializer::WriteAtomic(Path::Combine(directory_,"recording-animation.json"),PerformanceResourceSerializer::WriteAnimation(line->Animation));
        DialogueProjectSerializer::WriteAtomic(Path::Combine(directory_,"visemes.json"),PerformanceResourceSerializer::WriteVisemes(Odyssey::Classes::Systems::Dialogue::Visemes::VisemeProfile::CreateEnglish()));
        DialogueProjectSerializer::Save(project,Path::Combine(directory_,"recording.json")); e->Result=project;
    }
    void RecordingPreviewForm::Generated(Object^,RunWorkerCompletedEventArgs^ e)
    {
        if(IsDisposed) return;
        if(closePending_) { Close(); return; }
        if(e->Error!=nullptr) { state_->Text=e->Error->Message; SaveStatus("failed: "+e->Error->Message); return; }
        auto audio=session_->Audio;
        session_->Open(Path::Combine(directory_,"recording.json")); session_->SelectLine(0); session_->SetAudio(audio); session_->SetMatches(report_);
        ready_=true; state_->Text=String::Format("Saved {0} phones + {1} curves | 30 FPS",session_->SelectedLine->Phonemes->Items->Count,session_->Animation->Curves->Count);
        try { session_->PlayPause(); timer_->Start(); Activate(); SaveStatus("playing"); }
        catch(Exception^ error) { state_->Text=error->Message; SaveStatus("failed: "+error->Message); }
    }
    void RecordingPreviewForm::Play(Object^,EventArgs^) { if(ready_) session_->Play(); }
    void RecordingPreviewForm::Restart(Object^,EventArgs^) { if(ready_) { session_->Seek(0); if(!session_->IsPlaying) session_->PlayPause(); } }
    void RecordingPreviewForm::Seek(Object^,EventArgs^)
    { if(ready_ && grid_->CurrentRow!=nullptr) { session_->Seek(safe_cast<DialogueAudioMatch^>(grid_->CurrentRow->DataBoundItem)->Start); if(!session_->IsPlaying) session_->PlayPause(); } }
    void RecordingPreviewForm::SeekRow(Object^ sender,DataGridViewCellEventArgs^ e) { if(e->RowIndex>=0) Seek(sender,EventArgs::Empty); }
    void RecordingPreviewForm::EditUpperFace(Object^,EventArgs^)
    {
        if(!ready_) return;
        if(!ownsSession_) { UpperFaceRequested(this,EventArgs::Empty); return; }
        if(upperFaceWindow_==nullptr || upperFaceWindow_->IsDisposed) { upperFaceWindow_=gcnew UpperFaceEditorForm(session_); upperFaceWindow_->Show(this); }
        if(upperFaceWindow_->WindowState==FormWindowState::Minimized) upperFaceWindow_->WindowState=FormWindowState::Normal;
        upperFaceWindow_->Activate();
    }
    void RecordingPreviewForm::SaveCorrections(Object^,EventArgs^)
    {
        if(!ready_) return;
        try
        {
            if(!ownsSession_)
            {
                if(String::IsNullOrEmpty(session_->FilePath)) throw gcnew InvalidOperationException("Save the project from the main window first.");
                session_->Save(session_->FilePath); state_->Text="Saved shared project and manual curve corrections."; return;
            }
            DialogueProjectSerializer::WriteAtomic(Path::Combine(directory_,"phonemes.json"),PerformanceResourceSerializer::WritePhonemes(session_->SelectedLine->Phonemes));
            DialogueProjectSerializer::WriteAtomic(Path::Combine(directory_,"recording-animation.json"),PerformanceResourceSerializer::WriteAnimation(session_->Animation));
            session_->Save(Path::Combine(directory_,"recording.json")); state_->Text="Saved performance and manual curve corrections.";
        }
        catch(Exception^ error) { MessageBox::Show(this,error->Message,"Save failed"); }
    }
    void RecordingPreviewForm::Closing(Object^,FormClosingEventArgs^ e)
    {
        if(!ownsSession_) { timer_->Stop(); return; }
        if(worker_->IsBusy) { closePending_=true; cancellation_->Cancel(); e->Cancel=true; return; }
        if(ready_ && session_->IsDirty)
        {
            auto answer=MessageBox::Show(this,"Save manual recording-performance corrections?","OdysseyLipSync",MessageBoxButtons::YesNoCancel,MessageBoxIcon::Question);
            if(answer==System::Windows::Forms::DialogResult::Cancel) { e->Cancel=true; return; }
            if(answer==System::Windows::Forms::DialogResult::Yes) { SaveCorrections(this,EventArgs::Empty); if(session_->IsDirty) { e->Cancel=true; return; } }
        }
        timer_->Stop(); session_->Stop(); SaveStatus("closed");
    }
    void RecordingPreviewForm::Tick(Object^,EventArgs^)
    {timer_->Interval=session_->PreviewFramesPerSecond==30?33:16;
        try
        {
            bool wasPlaying=session_->IsPlaying; if(ownsSession_) session_->Tick();
            if(ownsSession_ && wasPlaying && !session_->IsPlaying && loop_->Checked) { session_->Seek(0); session_->PlayPause(); }
            double time=session_->Position; int index=-1;
            if(report_!=nullptr) for(int i=0;i<report_->Matches->Count;++i) if(time>=report_->Matches[i]->Start && time<report_->Matches[i]->End) { index=i; break; }
            if(index!=activeMatch_)
            {
                activeMatch_=index;
                if(index>=0)
                {
                    auto match=report_->Matches[index]; caption_->Text=match->Character+": "+match->Text;
                    grid_->CurrentCell=grid_->Rows[index]->Cells[0]; grid_->ClearSelection(); grid_->Rows[index]->Selected=true;
                    grid_->FirstDisplayedScrollingRowIndex=Math::Max(0,index-2);
                }
                else caption_->Text="";
            }
            if(report_==nullptr && session_->SelectedLine!=nullptr) caption_->Text=session_->SelectedLine->Character+": "+session_->SelectedLine->Text;
            detail_->Text=String::Format("{0:F2} / {1:F2} s   jaw {2:F2}   lip closure {3:F2}",time,session_->Duration,session_->Animation==nullptr ? 0 : session_->Animation->Evaluate("jawOpen",time),session_->Animation==nullptr ? 0 : session_->Animation->Evaluate("lipClose",time));
            if(!ownsSession_) return;
            if(!captured_ && time>2) { Capture(); captured_=true; }
            if((DateTime::UtcNow-lastStatus_).TotalSeconds>2)
            {
                lastStatus_=DateTime::UtcNow; SaveStatus(session_->IsPlaying ? "playing" : "paused");
                String^ commandPath=Path::Combine(directory_,"transport.command");
                if(File::Exists(commandPath))
                {
                    String^ command=File::ReadAllText(commandPath)->Trim(); File::Delete(commandPath);
                    if(command=="pause" && session_->IsPlaying) session_->PlayPause();
                    else if(command=="play" && !session_->IsPlaying) session_->PlayPause();
                    else if(command=="restart") Restart(this,EventArgs::Empty);
                    else if(command=="capture") Capture();
                    else if(command->StartsWith("seek ")) session_->Seek(Double::Parse(command->Substring(5),Globalization::CultureInfo::InvariantCulture));
                }
            }
        }
        catch(Exception^ error) { timer_->Stop(); session_->Stop(); state_->Text=error->Message; SaveStatus("failed: "+error->Message); }
    }
    void RecordingPreviewForm::Capture()
    {
        auto bitmap=gcnew Bitmap(Width,Height);
        try { DrawToBitmap(bitmap,Rectangle(0,0,Width,Height)); bitmap->Save(Path::Combine(directory_,"preview.png"),Imaging::ImageFormat::Png); }
        finally { delete bitmap; }
    }
    void RecordingPreviewForm::SaveStatus(String^ state)
    {
        if(!ownsSession_) return;
        auto culture=Globalization::CultureInfo::InvariantCulture;
        File::WriteAllText(Path::Combine(directory_,"preview-status.txt"),"State: "+state+"\r\nPosition: "+session_->Position.ToString("F3",culture)+
            "\r\nMatched lines: "+report_->Matches->Count+"\r\nPhonemes estimated: true\r\nJaw: "+(session_->Animation==nullptr ? "0" : session_->Animation->Evaluate("jawOpen",session_->Position).ToString("F4",culture))+
            "\r\nCaption: "+caption_->Text+"\r\n");
    }
}}
