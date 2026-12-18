#include "DocumentSession.h"
using namespace System::IO;
using namespace Odyssey::Classes::Systems::Dialogue::Animation;
using namespace Odyssey::Classes::Systems::Dialogue::Serialization;
namespace OdysseyLipSync { namespace Application {
    static List<TimelineMarker^>^ CopyMarkers(List<TimelineMarker^>^ source){auto result=gcnew List<TimelineMarker^>();for each(auto marker in source){auto copy=gcnew TimelineMarker();copy->Time=marker->Time;copy->Name=marker->Name;result->Add(copy);}return result;}
    DocumentSession::DocumentSession()
    {
        PreviewFramesPerSecond=60;ShowSubtitles=true;playbackRate_=1;
        undo_ = gcnew List<SessionHistory^>(); redo_ = gcnew List<SessionHistory^>();
        player_ = gcnew ResponsiveAudioTransport(); clock_ = gcnew System::Diagnostics::Stopwatch();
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
        Stop(); audio_ = nullptr; player_->SetAudio(nullptr); matches_=nullptr; project_ = gcnew DialogueProject(); path_ = ""; SelectedIndex = -1;
        undo_->Clear(); redo_->Clear(); baseline_ = Snapshot(); savedRevision_=revision_; Notify();
    }
    void DocumentSession::Open(String^ path)
    {
        DialogueProject^ next = DialogueProjectSerializer::Load(path); // Validate before replacing the live document.
        Stop(); audio_ = nullptr; player_->SetAudio(nullptr); matches_=nullptr; project_ = next; path_ = Path::GetFullPath(path); SelectedIndex = -1;
        undo_->Clear(); redo_->Clear(); baseline_ = Snapshot(); savedRevision_=revision_; Notify();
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
        DialogueProjectSerializer::Save(project_, destination); path_ = destination; baseline_ = Snapshot(); savedRevision_=revision_; Notify();
    }
    String^ DocumentSession::Snapshot() { return DialogueProjectSerializer::Serialize(project_); }
    void DocumentSession::Remember(String^ snapshot)
    {
        auto entry=gcnew SessionHistory();entry->Snapshot=snapshot;entry->Revision=revision_;undo_->Add(entry);redo_->Clear();revision_=++nextRevision_;TrimHistory();
    }
    void DocumentSession::TrimHistory()
    {
        long long size=0;for each(auto entry in undo_){if(entry->Snapshot!=nullptr)size+=entry->Snapshot->Length*2;if(entry->Curves!=nullptr)for each(auto curve in entry->Curves->Curves->Values)size+=curve->Keys->Count*80;}
        while(undo_->Count>1&&(undo_->Count>100||size>64000000)){auto entry=undo_[0];if(entry->Snapshot!=nullptr)size-=entry->Snapshot->Length*2;if(entry->Curves!=nullptr)for each(auto curve in entry->Curves->Curves->Values)size-=curve->Keys->Count*80;undo_->RemoveAt(0);}
    }
    CurveEditState^ DocumentSession::BeginCurveEdit(array<int>^ indices)
    {
        if(Animation==nullptr)throw gcnew InvalidOperationException("No animation selected.");auto state=gcnew CurveEditState();state->LineId=SelectedLine->Id;state->Curves=gcnew Dictionary<int,FacialCurve^>();
        for each(int index in indices){if(index<0||index>=Animation->Curves->Count)throw gcnew ArgumentOutOfRangeException("indices");if(!state->Curves->ContainsKey(index))state->Curves->Add(index,FacialAnimationGenerator::Copy(Animation->Curves[index]));}return state;
    }
    void DocumentSession::NotifyCurves(){editBaseline_=nullptr;CurvesChanged(this,EventArgs::Empty);PositionChanged(this,EventArgs::Empty);}
    void DocumentSession::CancelCurveEdit(CurveEditState^ state)
    {
        if(state==nullptr||SelectedLine==nullptr||SelectedLine->Id!=state->LineId)return;
        for each(auto pair in state->Curves)Animation->Curves[pair.Key]=FacialAnimationGenerator::Copy(pair.Value);NotifyCurves();
    }
    void DocumentSession::CommitCurveEdit(CurveEditState^ state)
    {
        if(state==nullptr||SelectedLine==nullptr||state->LineId!=SelectedLine->Id)throw gcnew InvalidOperationException("Animation changed during the edit.");
        auto check=gcnew FacialAnimation();check->Duration=Animation->Duration;bool changed=false;
        for each(auto pair in state->Curves){auto a=pair.Value;auto b=Animation->Curves[pair.Key];check->Curves->Add(b);
            if(a->Keys->Count!=b->Keys->Count||a->Manual!=b->Manual||a->Locked!=b->Locked||a->Visible!=b->Visible)changed=true;
            else for(int i=0;i<a->Keys->Count&&!changed;++i){auto x=a->Keys[i];auto y=b->Keys[i];changed=x->Time!=y->Time||x->Value!=y->Value||x->Interpolation!=y->Interpolation||x->InWeight!=y->InWeight||x->OutWeight!=y->OutWeight||x->InTangent!=y->InTangent||x->OutTangent!=y->OutTangent;}}
        try{check->Validate();}catch(Exception^){CancelCurveEdit(state);throw;}
        if(!changed)return;auto entry=gcnew SessionHistory();entry->Curves=state;entry->Revision=revision_;undo_->Add(entry);redo_->Clear();revision_=++nextRevision_;TrimHistory();NotifyCurves();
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
    void DocumentSession::SelectLine(int index) { if (index == SelectedIndex) return; Stop(); audio_ = nullptr; player_->SetAudio(nullptr); matches_=nullptr; SelectedIndex = index; Notify(); }
    void DocumentSession::CommitProperties(String^ before)
    {
        try { DialogueProjectSerializer::Validate(project_); } catch (Exception^) { Restore(before); throw; }
        if (before != Snapshot()) Remember(before); Notify();
    }
    void DocumentSession::ApplySnapshot(String^ snapshot)
    {
        auto next = DialogueProjectSerializer::Deserialize(snapshot); Remember(Snapshot()); project_ = next; Notify();
    }
    void DocumentSession::Restore(String^ snapshot)
    {
        String^ id=SelectedLine==nullptr?"":SelectedLine->Id;
        String^ audioPath=SelectedLine==nullptr?"":SelectedLine->AudioPath;
        project_=DialogueProjectSerializer::Deserialize(snapshot);
        if(SelectedIndex>=project_->Lines->Count)SelectedIndex=-1;
        if(SelectedLine==nullptr||SelectedLine->Id!=id||SelectedLine->AudioPath!=audioPath)
        { Stop();audio_=nullptr;player_->SetAudio(nullptr);matches_=nullptr; }
        Notify();
    }
    void DocumentSession::MoveHistory(List<SessionHistory^>^ from,List<SessionHistory^>^ to)
    {
        if(from->Count==0)return;auto entry=from[from->Count-1];auto reverse=gcnew SessionHistory();reverse->Revision=revision_;
        if(entry->Markers!=nullptr){
            DialogueLine^ line=nullptr;for each(auto candidate in project_->Lines)if(candidate->Id==entry->MarkerLineId){line=candidate;break;}if(line==nullptr)throw gcnew InvalidOperationException("Marker dialogue no longer exists.");
            reverse->MarkerLineId=line->Id;reverse->Markers=CopyMarkers(line->Markers);line->Markers=entry->Markers;from->RemoveAt(from->Count-1);to->Add(reverse);revision_=entry->Revision;NotifyCurves();
        }
        else if(entry->Curves==nullptr){reverse->Snapshot=Snapshot();from->RemoveAt(from->Count-1);to->Add(reverse);revision_=entry->Revision;Restore(entry->Snapshot);}
        else{
            int index=-1;for(int i=0;i<project_->Lines->Count;++i)if(project_->Lines[i]->Id==entry->Curves->LineId){index=i;break;}if(index<0)throw gcnew InvalidOperationException("The edited dialogue line no longer exists.");
            if(SelectedIndex!=index)SelectLine(index);auto indices=gcnew array<int>(entry->Curves->Curves->Count);entry->Curves->Curves->Keys->CopyTo(indices,0);reverse->Curves=BeginCurveEdit(indices);from->RemoveAt(from->Count-1);to->Add(reverse);revision_=entry->Revision;CancelCurveEdit(entry->Curves);
        }
    }
    void DocumentSession::Undo(){MoveHistory(undo_,redo_);}
    void DocumentSession::Redo(){MoveHistory(redo_,undo_);}
    void DocumentSession::SetAudio(PcmAudio^ audio) { Stop(); LoopSelection=false; matches_=nullptr; audio_ = audio; player_->SetAudio(audio==nullptr?nullptr:gcnew Func<array<Byte>^>(audio, &PcmAudio::ToWave)); Notify(); }
    void DocumentSession::SetMatches(Odyssey::Classes::Systems::Dialogue::Alignment::DialogueAudioMatchReport^ report) { matches_=report; }
    String^ DocumentSession::Subtitle::get()
    {
        if(!ShowSubtitles||audio_==nullptr || matches_==nullptr)return "";
        for each(auto match in matches_->Matches) if(position_>=match->Start && position_<match->End)
            return match->Character+": "+match->Text;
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
        player_->Seek(position_);
        PositionChanged(this, EventArgs::Empty);
    }
    void DocumentSession::PlaybackRate::set(double value){if(Double::IsNaN(value)||value<.25||value>2)throw gcnew ArgumentOutOfRangeException("value");player_->SetRate(value);startPosition_=position_;clock_->Restart();playbackRate_=value;}
    void DocumentSession::SeekDialogue(bool next){if(matches_==nullptr||matches_->Matches->Count==0){Seek(next?Duration:0);return;}double target=next?Duration:0;for each(auto match in matches_->Matches){if(next&&match->Start>position_+.001)target=Math::Min(target,match->Start);if(!next&&match->Start<position_-.001)target=Math::Max(target,match->Start);}Seek(target);}
    void DocumentSession::Play()
    {
        if(playing_)return;
        if(position_ >= (audio_==nullptr?Duration:audio_->Duration))Seek(0);
        player_->SetPlaying(true);startPosition_=position_;clock_->Restart();playing_=true;
        PositionChanged(this,EventArgs::Empty);
    }
    void DocumentSession::Pause()
    {
        if(!playing_)return;
        player_->SetPlaying(false);clock_->Stop();playing_=false;
        PositionChanged(this,EventArgs::Empty);
    }
    void DocumentSession::PlayPause() { if(playing_)Pause();else Play(); }
    void DocumentSession::Stop() { playing_=false;clock_->Stop();player_->Stop();position_=startPosition_=0;PositionChanged(this,EventArgs::Empty); }
    void DocumentSession::Tick()
    {
        String^ error=player_->TakeError();if(error!=nullptr){Pause();throw gcnew InvalidOperationException(error);}
        if(!playing_)return;
        position_=audio_==nullptr?startPosition_+clock_->Elapsed.TotalSeconds*playbackRate_:player_->Position;
        if(LoopPlayback&&LoopSelection&&LoopEnd>LoopStart&&position_>=LoopEnd){Seek(LoopStart);return;}
        if((audio_!=nullptr&&player_->Ended)||position_>=(audio_==nullptr?Duration:audio_->Duration)){if(LoopPlayback){Seek(LoopSelection&&LoopEnd>LoopStart?LoopStart:0);player_->SetPlaying(true);}else Stop();return;}
        PositionChanged(this,EventArgs::Empty);
    }
    void DocumentSession::AddMarker()
    {
        if(SelectedLine==nullptr)return;
        for each(auto existing in SelectedLine->Markers)if(Math::Abs(existing->Time-position_)<.001)return;
        auto entry=gcnew SessionHistory();entry->MarkerLineId=SelectedLine->Id;entry->Markers=CopyMarkers(SelectedLine->Markers);entry->Revision=revision_;auto marker=gcnew TimelineMarker();marker->Time=position_;
        marker->Name="Marker "+(SelectedLine->Markers->Count+1).ToString();SelectedLine->Markers->Add(marker);
        undo_->Add(entry);redo_->Clear();revision_=++nextRevision_;TrimHistory();NotifyCurves();
    }
    void DocumentSession::SetUpperFacePreview(Dictionary<String^, double>^ pose)
    {
        upperFacePreview_ = pose == nullptr ? nullptr : gcnew Dictionary<String^, double>(pose);
        PositionChanged(this, EventArgs::Empty);
    }
    void DocumentSession::Notify() { editBaseline_=Snapshot();if(editBaseline_!=baseline_&&revision_==savedRevision_)revision_=++nextRevision_; Changed(this, EventArgs::Empty); }
}}
