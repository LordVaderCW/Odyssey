#pragma once
// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
using namespace System;
using namespace System::Collections::Generic;
using namespace Odyssey::Classes::Systems::Dialogue::Script;
using namespace Odyssey::Classes::Systems::Dialogue::Audio;
using namespace Odyssey::Classes::Systems::SoundSystem::Playback;

namespace OdysseyLipSync { namespace Application {
    public ref class CurveEditState sealed
    {
    public:
        String^ LineId;
        Dictionary<int,Odyssey::Classes::Systems::Dialogue::Animation::FacialCurve^>^ Curves;
    };
    ref class SessionHistory sealed
    {
    public:
        String^ Snapshot;
        CurveEditState^ Curves;
        long long Revision;
        String^ MarkerLineId;
        List<TimelineMarker^>^ Markers;
    };
    /// <summary>Owns one project, editor history and synchronized transport; contains no Windows Forms code.</summary>
    public ref class DocumentSession sealed
    {
    public:
        DocumentSession();
        property int PreviewFramesPerSecond;
        ~DocumentSession();
        property DialogueProject^ Project { DialogueProject^ get() { return project_; } }
        property String^ FilePath { String^ get() { return path_; } }
        property bool IsDirty { bool get(); }
        property bool CanUndo { bool get() { return undo_->Count > 0; } }
        property bool CanRedo { bool get() { return redo_->Count > 0; } }
        property int SelectedIndex;
        property DialogueLine^ SelectedLine { DialogueLine^ get(); }
        property PcmAudio^ Audio { PcmAudio^ get() { return audio_; } }
        property double Position { double get() { return position_; } }
        property double Duration { double get(); }
        property Odyssey::Classes::Systems::Dialogue::Animation::FacialAnimation^ Animation { Odyssey::Classes::Systems::Dialogue::Animation::FacialAnimation^ get() { return SelectedLine == nullptr ? nullptr : SelectedLine->Animation; } }
        property bool IsPlaying { bool get() { return playing_; } }
        property String^ Diagnostic { String^ get(); }
        event EventHandler^ Changed;
        event EventHandler^ CurvesChanged;
        property bool FastIsDirty { bool get(){return revision_!=savedRevision_;} }
        CurveEditState^ BeginCurveEdit(array<int>^ indices);
        void CommitCurveEdit(CurveEditState^ before);
        void CancelCurveEdit(CurveEditState^ before);
        event EventHandler^ PositionChanged;
        void NewProject();
        void Open(String^ path);
        void Save(String^ path);
        void SetScreenplay(String^ text);
        void ExtractDialogue();
        void AdoptTaggedText();
        void AddLine();
        void DeleteSelectedLine();
        void SelectLine(int index);
        void CommitProperties(String^ before);
        void ApplySnapshot(String^ snapshot);
        void CancelEdit(String^ snapshot) { Restore(snapshot); }
        String^ Snapshot();
        void Undo();
        void Redo();
        void SetAudio(PcmAudio^ audio);
        /// <summary>Recording-bound, half-open matched dialogue captions. Cleared when audio changes.</summary>
        void SetMatches(Odyssey::Classes::Systems::Dialogue::Alignment::DialogueAudioMatchReport^ report);
        property String^ Subtitle { String^ get(); }
        /// <summary>Index of the observed word at a recording time, or -1 when unavailable.</summary>
        int RecognizedWordIndex(double seconds);

        void AssociateAudio(String^ path);
        void Seek(double seconds);
        property bool LoopPlayback;
        property bool ShowSubtitles;
        property bool LoopSelection;
        property double LoopStart;
        property double LoopEnd;
        property double PlaybackRate { double get(){return playbackRate_;} void set(double value); }
        property Odyssey::Classes::Systems::Dialogue::Alignment::DialogueAudioMatchReport^ Matches { Odyssey::Classes::Systems::Dialogue::Alignment::DialogueAudioMatchReport^ get(){return matches_;} }
        void SeekDialogue(bool next);
        void Play();
        void Pause();
        void PlayPause();
        void AddMarker();
        property String^ EditBaseline { String^ get() { return editBaseline_==nullptr?Snapshot():editBaseline_; } }
        void Stop();
        void Tick();
        void Notify();
        /// <summary>Transient eye/brow pose; only authored curves are saved.</summary>
        property Dictionary<String^, double>^ UpperFacePreview { Dictionary<String^, double>^ get() { return upperFacePreview_; } }
        void SetUpperFacePreview(Dictionary<String^, double>^ pose);
    private:
        DialogueProject^ project_;
        String^ path_;
        String^ baseline_;
        String^ editBaseline_;
        List<SessionHistory^>^ undo_;
        List<SessionHistory^>^ redo_;
        long long revision_,savedRevision_,nextRevision_;
        void MoveHistory(List<SessionHistory^>^ from,List<SessionHistory^>^ to);
        void TrimHistory();
        void NotifyCurves();
        PcmAudio^ audio_;
        Odyssey::Classes::Systems::Dialogue::Alignment::DialogueAudioMatchReport^ matches_;
        ResponsiveAudioTransport^ player_;
        System::Diagnostics::Stopwatch^ clock_;
        double position_, startPosition_,playbackRate_;
        bool playing_;
        Dictionary<String^, double>^ upperFacePreview_;
        void Remember(String^ snapshot);
        void Restore(String^ snapshot);
    };
    public ref class PreviewPreferences sealed {
    public: PreviewPreferences(DocumentSession^ session){session_=session;}
        [System::ComponentModel::Category("Preview")]
        property int FramesPerSecond {int get(){return session_->PreviewFramesPerSecond;}void set(int value){if(value!=30&&value!=60)throw gcnew ArgumentException("Choose 30 or 60 FPS.");session_->PreviewFramesPerSecond=value;}}
        [System::ComponentModel::Category("Transport")]
        property double PlaybackSpeed {double get(){return session_->PlaybackRate;}void set(double value){session_->PlaybackRate=value;}}
        [System::ComponentModel::Category("Transport")]
        property bool Loop {bool get(){return session_->LoopPlayback;}void set(bool value){session_->LoopPlayback=value;}}
        [System::ComponentModel::Category("Transport")]
        property bool Subtitles {bool get(){return session_->ShowSubtitles;}void set(bool value){session_->ShowSubtitles=value;}}
    private: DocumentSession^ session_;
    };
}}
