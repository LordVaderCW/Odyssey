#include "DocumentSession.h"
using namespace System::IO;
using namespace Odyssey::Classes::Systems::Dialogue::Serialization;
namespace OdysseyLipSync { namespace Application {
    DocumentSession::DocumentSession()
    {
        PreviewFramesPerSecond=60;
        undo_ = gcnew List<String^>(); redo_ = gcnew List<String^>();
        player_ = gcnew WindowsAudioPlaybackBackend(); clock_ = gcnew System::Diagnostics::Stopwatch();
        NewProject();
    }
    DocumentSession::~DocumentSession() { clock_->Stop(); delete player_; }
    bool DocumentSession::IsDirty::get() { return Snapshot() != baseline_; }
    DialogueLine^ DocumentSession::SelectedLine::get() { return SelectedIndex >= 0 && SelectedIndex < project_->Lines->Count ? project_->Lines[SelectedIndex] : nullptr; }
    double DocumentSession::Duration::get()
    {
        double duration = audio_ == nullptr ? 0 : audio_->Duration;
        if (Animation != nullptr) duration = Math::Max(duration, Animation->Duration);
        if (SelectedLine != nullptr && SelectedLine->Phonemes != nullptr && SelectedLine->Phonemes->Items->Count > 0)
            duration = Math::Max(duration, SelectedLine->Phonemes->Items[SelectedLine->Phonemes->Items->Count - 1]->End);
        return duration == 0 ? 10 : duration;
    }
    String^ DocumentSession::Diagnostic::get()
    {
        return String::Format("SDK: {0}\r\nProcess: {1}-bit\r\nCLR: {2}\r\nProject: {3}\r\nDialogue lines: {4}\r\nAudio: {5}\r\n\r\nAcoustic word matching: optional local faster-whisper worker.\r\nAcoustic word and phoneme alignment: optional local MFA backend in the production workflow.\r\nUnreal target discovered during audit: 5.6.1.\r\nMetaHuman rendering: external native Unreal RigLogic preview.",
            DialogueProject::typeid->Assembly->FullName, IntPtr::Size * 8, Environment::Version, path_, project_->Lines->Count,
            audio_ == nullptr ? "none" : String::Format("{0} Hz, {1} channels, {2:F3} s", audio_->SampleRate, audio_->Channels, audio_->Duration));
    }
    void DocumentSession::NewProject()
    {
        Stop(); audio_ = nullptr; matches_=nullptr; project_ = gcnew DialogueProject(); path_ = ""; SelectedIndex = -1;
        undo_->Clear(); redo_->Clear(); baseline_ = Snapshot(); Notify();
    }
    void DocumentSession::Open(String^ path)
    {
        DialogueProject^ next = DialogueProjectSerializer::Load(path); // Validate before replacing the live document.
        Stop(); audio_ = nullptr; matches_=nullptr; project_ = next; path_ = Path::GetFullPath(path); SelectedIndex = -1;
        undo_->Clear(); redo_->Clear(); baseline_ = Snapshot(); Notify();
    }
    void DocumentSession::Save(String^ path)
    {
        String^ destination = Path::GetFullPath(path);
        if(String::Equals(Path::GetExtension(destination),".odlg",StringComparison::OrdinalIgnoreCase))
        {
            destination=Path::ChangeExtension(destination,".json");
            if(File::Exists(destination)) throw gcnew IOException("A JSON version already exists. Open that project, or use Save As with a different JSON filename.");
        }
        if (path_->Length != 0 && !String::Equals(Path::GetDirectoryName(path_), Path::GetDirectoryName(destination), StringComparison::OrdinalIgnoreCase))
        {
            for each (DialogueLine^ line in project_->Lines)
                if (line->AudioPath->Length != 0 || line->Takes->Count != 0)
                    throw gcnew InvalidOperationException("Save As with audio references must remain in the project folder. Copy the project folder to relocate it.");
        }
        DialogueProjectSerializer::Save(project_, destination); path_ = destination; baseline_ = Snapshot(); Notify();
    }
    String^ DocumentSession::Snapshot() { return DialogueProjectSerializer::Serialize(project_); }
    void DocumentSession::Remember(String^ snapshot)
    {
        undo_->Add(snapshot); if (undo_->Count > 100) undo_->RemoveAt(0); redo_->Clear();
        long long length = 0; for each (String^ item in undo_) length += item->Length;
        while (length > 32000000 && undo_->Count > 1) { length -= undo_[0]->Length; undo_->RemoveAt(0); }
    }
    void DocumentSession::SetScreenplay(String^ text)
    {
        // RichEdit normalizes line endings when displaying text. A focus change
        // must not turn that display conversion into a document edit.
        if (text == project_->Screenplay || text->Replace("\r\n","\n")->Replace("\r","\n") == project_->Screenplay->Replace("\r\n","\n")->Replace("\r","\n")) return;
        Remember(Snapshot()); project_->Screenplay = text; Notify();
    }
    void DocumentSession::ExtractDialogue()
    {
        auto lines = ScreenplayParser::Parse(project_->Screenplay, project_->Lines);
        String^ before = Snapshot(); auto previous = project_->Lines; project_->Lines = lines;
        try { DialogueProjectSerializer::Validate(project_); } catch (Exception^) { project_->Lines = previous; throw; }
        Remember(before); SelectedIndex = lines->Count > 0 ? 0 : -1; Notify();
    }
    void DocumentSession::AdoptTaggedText() { SetScreenplay(ScreenplayParser::ToTaggedText(project_->Lines)); }
    void DocumentSession::AddLine() { Remember(Snapshot()); project_->Lines->Add(gcnew DialogueLine()); SelectedIndex = project_->Lines->Count - 1; Notify(); }
    void DocumentSession::DeleteSelectedLine()
    {
        if (SelectedLine == nullptr) return;
        String^ id = SelectedLine->Id;
        for each (DialogueLine^ line in project_->Lines) if (line->Branches->Contains(id)) throw gcnew InvalidOperationException("Remove branches targeting this line before deleting it.");
        Remember(Snapshot()); project_->Lines->RemoveAt(SelectedIndex); SelectedIndex = -1; Notify();
    }
    void DocumentSession::SelectLine(int index) { if (index == SelectedIndex) return; Stop(); audio_ = nullptr; matches_=nullptr; SelectedIndex = index; Notify(); }
    void DocumentSession::CommitProperties(String^ before)
    {
        try { DialogueProjectSerializer::Validate(project_); } catch (Exception^) { Restore(before); throw; }
        if (before != Snapshot()) Remember(before); Notify();
    }
    void DocumentSession::ApplySnapshot(String^ snapshot)
    {
        auto next = DialogueProjectSerializer::Deserialize(snapshot); Remember(Snapshot()); project_ = next; Notify();
    }
    void DocumentSession::Restore(String^ snapshot) { Stop(); audio_ = nullptr; matches_=nullptr; project_ = DialogueProjectSerializer::Deserialize(snapshot); if (SelectedIndex >= project_->Lines->Count) SelectedIndex = -1; Notify(); }
    void DocumentSession::Undo() { if (!CanUndo) return; String^ next = undo_[undo_->Count - 1]; redo_->Add(Snapshot()); undo_->RemoveAt(undo_->Count - 1); Restore(next); }
    void DocumentSession::Redo() { if (!CanRedo) return; String^ next = redo_[redo_->Count - 1]; undo_->Add(Snapshot()); redo_->RemoveAt(redo_->Count - 1); Restore(next); }
    void DocumentSession::SetAudio(PcmAudio^ audio) { Stop(); matches_=nullptr; audio_ = audio; Notify(); }
    void DocumentSession::SetMatches(Odyssey::Classes::Systems::Dialogue::Alignment::DialogueAudioMatchReport^ report) { matches_=report; }
    String^ DocumentSession::Subtitle::get()
    {
        if(audio_==nullptr || matches_==nullptr)return "";
        for each(auto match in matches_->Matches) if(position_>=match->Start && position_<match->End)
            return match->Character+": "+match->Text+(match->NeedsReview?" [timing needs review]":"");
          return "";
    }
    int DocumentSession::RecognizedWordIndex(double seconds)
    {
        if(audio_==nullptr||matches_==nullptr||matches_->Recognition==nullptr)return -1;
        auto words=matches_->Recognition->Words;int lo=0,hi=words->Count;
        while(lo<hi){int mid=lo+(hi-lo)/2;if(words[mid]->Start<=seconds)lo=mid+1;else hi=mid;}
        int index=lo-1;return index>=0&&seconds<words[index]->End?index:-1;
    }
    void DocumentSession::AssociateAudio(String^ path)
    {
        if (SelectedLine == nullptr || path_->Length == 0) throw gcnew InvalidOperationException("Save the project and select a dialogue line first.");
        String^ root = Path::GetDirectoryName(path_) + Path::DirectorySeparatorChar;
        String^ full = Path::GetFullPath(path);
        if (!full->StartsWith(root, StringComparison::OrdinalIgnoreCase)) throw gcnew InvalidOperationException("Copy the recording into the project folder before associating it.");
        String^ relative = full->Substring(root->Length)->Replace('\\', '/'); DialogueProjectSerializer::ValidatePath(relative);
        Remember(Snapshot()); if (SelectedLine->AudioPath->Length != 0 && !SelectedLine->Takes->Contains(SelectedLine->AudioPath)) SelectedLine->Takes->Add(SelectedLine->AudioPath);
        SelectedLine->AudioPath = relative; SelectedLine->Status = DialogueStatus::Recorded; Notify();
    }
    void DocumentSession::Seek(double seconds)
    {
        if (Double::IsNaN(seconds) || Double::IsInfinity(seconds)) throw gcnew ArgumentOutOfRangeException("seconds");
        position_ = Math::Max(0.0, Math::Min(Duration, seconds)); startPosition_ = position_; clock_->Restart();
        if (player_->HasAudio) player_->PositionMilliseconds = static_cast<long long>(position_ * 1000.0);
        PositionChanged(this, EventArgs::Empty);
    }
    void DocumentSession::PlayPause()
    {
        if (playing_) { if (player_->HasAudio) player_->Pause(); clock_->Stop(); playing_ = false; }
        else
        {
            if (position_ >= Duration) Seek(0);
            if (audio_ != nullptr && !player_->HasAudio) { player_->LoadBytes(audio_->ToWave()); player_->PositionMilliseconds = static_cast<long long>(position_ * 1000.0); }
            if (player_->HasAudio) player_->Resume(); startPosition_ = position_; clock_->Restart(); playing_ = true;
        }
        PositionChanged(this, EventArgs::Empty);
    }
    void DocumentSession::Stop() { playing_ = false; clock_->Stop(); player_->Stop(); position_ = 0; PositionChanged(this, EventArgs::Empty); }
    void DocumentSession::Tick()
    {
        if (!playing_) return;
        position_ = player_->HasAudio ? player_->PositionMilliseconds / 1000.0 : startPosition_ + clock_->Elapsed.TotalSeconds;
        if (position_ >= Duration || (player_->HasAudio && !player_->IsPlaying))
        {
            playing_ = false; clock_->Stop();
            // Audio is authoritative; do not jump to a longer estimated animation's end.
            position_ = player_->HasAudio && audio_ != nullptr ? audio_->Duration : Duration;
        }
        PositionChanged(this, EventArgs::Empty);
    }
    void DocumentSession::SetUpperFacePreview(Dictionary<String^, double>^ pose)
    {
        upperFacePreview_ = pose == nullptr ? nullptr : gcnew Dictionary<String^, double>(pose);
        PositionChanged(this, EventArgs::Empty);
    }
    void DocumentSession::Notify() { Changed(this, EventArgs::Empty); }
}}
