#pragma once
// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
using namespace System;
using namespace System::Collections::Generic;
using namespace Odyssey::Classes::Systems::Dialogue::Script;
using namespace Odyssey::Classes::Systems::Dialogue::Audio;
using namespace Odyssey::Classes::Systems::SoundSystem::Playback;

namespace OdysseyLipSync { namespace Application {
    /// <summary>Read-only worker input. Shared geometry/curves are replaced on document edits.</summary>
    public ref class PreviewSample sealed {
    public:
        Odyssey::Classes::Systems::Dialogue::Animation::FacialAnimation^ Animation;
        Odyssey::Classes::Systems::Dialogue::Characters::FacialRigProfile^ Rig;
        Dictionary<String^,double>^ Upper;Dictionary<String^,double>^ Layers;double Seconds;
        Dictionary<String^,double>^ Evaluate();
    };
    /// <summary>Worker-owned until published; contains no controls or live session references.</summary>
    public ref class PreparedDocument sealed {
    public:
        DialogueProject^ Project;
        String^ Path;
        String^ Baseline;
        int SelectedIndex;
        PcmAudio^ Audio;
        array<float>^ Peaks;
        void PrepareAudio(PcmAudio^ audio);
        Odyssey::Classes::Systems::Dialogue::Alignment::DialogueAudioMatchReport^ Matches;
        PreviewSample^ Preview;
        static PreparedDocument^ Create(DialogueProject^ project,String^ path,int selected);
    };
    public ref class CurveEditState sealed
    {
    public:
        String^ LineId;
        Dictionary<int,Odyssey::Classes::Systems::Dialogue::Animation::FacialCurve^>^ Curves;
    };
    /// <summary>Small, independent generation settings; never copies animation keys.</summary>
    public ref class GenerationEditState sealed
    {
    public:
        int FramesPerSecond;
        double AnticipationSeconds;
        Odyssey::Classes::Systems::Dialogue::Animation::FacialInterpolation Interpolation;
        Odyssey::Classes::Systems::Dialogue::Animation::CurveGenerationSettings^ Settings;
        void Validate();
        GenerationEditState^ Copy();
        bool Matches(GenerationEditState^ other);
    };
    // Detached worker input for rebuilding speech and direction-owned channels.
    public ref class ManualKeyReset sealed {
    internal:
        Object^ Source;
        long long Revision;
        String^ Recording;
        String^ Workspace;
        String^ Character;
        PreviewSample^ Sample;
        GenerationEditState^ Settings;
        Odyssey::Classes::Systems::Dialogue::Phonetics::PhonemeResource^ Phones;
        Odyssey::Classes::Systems::Dialogue::Animation::FacialAnimation^ Result;
    public:
        void Rebuild(System::Threading::CancellationToken token);
    };
    ref class SessionHistory sealed
    {
    public:
        String^ Snapshot;
        GenerationEditState^ Generation;
        String^ NamedLineId;
        Odyssey::Classes::Systems::Dialogue::Animation::FacialAnimation^ Performance;
        Dictionary<String^,Odyssey::Classes::Systems::Dialogue::Animation::FacialCurve^>^ NamedCurves;
        CurveEditState^ Curves;
        long long Revision;
        String^ MarkerLineId;
        List<TimelineMarker^>^ Markers;
    };
    /// <summary>Owns one project, editor history and synchronized transport; contains no Windows Forms code.</summary>
    public ref class DocumentSession sealed
    {
    internal:
        Odyssey::Classes::Systems::Dialogue::Animation::FacialAnimation^ CaptureSourceAnimation();
    public:
        DocumentSession();
        PreviewSample^ CapturePreview();
        void InvalidatePreview(){previewCache_=nullptr;}
        void NotifyPreviewChanged(){previewCache_=nullptr;PreviewChanged(this,EventArgs::Empty);}
        property int PreviewFramesPerSecond;
        ~DocumentSession();
        property DialogueProject^ Project { DialogueProject^ get() { return project_; } }
        property String^ FilePath { String^ get() { return path_; } }
        property bool IsDirty { bool get(); }
        property bool CanUndo { bool get() { return undo_->Count > 0; } }
        property bool CanRedo { bool get() { return redo_->Count > 0; } }
        property int SelectedIndex;
        property DialogueLine^ SelectedLine { DialogueLine^ get(); }
        property array<float>^ WaveformPeaks {array<float>^ get(){return waveformPeaks_;}}
        void CacheWaveform(PcmAudio^ audio,array<float>^ peaks){if(audio_==audio)waveformPeaks_=peaks;}
        property PcmAudio^ Audio { PcmAudio^ get() { return audio_; } }
        property double Position { double get() { return position_; } }
        property double Duration { double get(); }
        property Odyssey::Classes::Systems::Dialogue::Animation::FacialAnimation^ Animation { Odyssey::Classes::Systems::Dialogue::Animation::FacialAnimation^ get() { return SelectedLine == nullptr ? nullptr : SelectedLine->Animation; } }
        property bool IsPlaying { bool get() { return playing_; } }
        property bool IsPaused { bool get() { return paused_; } }
        /// <summary>Session-only authoring mode; opening a recording always disarms Auto Key.</summary>
        property bool AutoKey;
        property int TimeDisplay; // 0: seconds, 1: frames, 2: timecode
        property double RangeStart {double get(){return rangeStart_<Duration?rangeStart_:0;}void set(double value){rangeStart_=value;}}
        property double RangeEnd {double get(){return rangeEnd_>RangeStart?Math::Min(Duration,rangeEnd_):Duration;}}
        property bool RangePlayback;
        event EventHandler^ TimelineSettingsChanged;
        String^ FormatTime(double seconds);
        void ConfigureTimeline(int fps,int display,double start,double end,double speed,bool loop,bool useRange);
        void StepKey(bool next);
        property Odyssey::Classes::Systems::Dialogue::Animation::FacialAnimation^ SpeechPreview {Odyssey::Classes::Systems::Dialogue::Animation::FacialAnimation^ get(){return speechPreview_;}void set(Odyssey::Classes::Systems::Dialogue::Animation::FacialAnimation^ value){speechPreview_=value;NotifyPreviewChanged();}}

        property bool UseDetectedDirections {bool get();void set(bool value);}
        void SetDirectionTiming(Odyssey::Classes::Systems::Dialogue::Expressions::DirectionTimingSettings^ settings);
        void AutoKeyControls(array<Odyssey::Classes::Systems::Dialogue::Expressions::FacialControlDefinition^>^ controls,double time,double value,bool enabled,Odyssey::Classes::Systems::Dialogue::Animation::FacialInterpolation mode);
        property String^ Diagnostic { String^ get(); }
        event EventHandler^ Changed;
        event EventHandler^ CurvesChanged;
        event EventHandler^ GenerationSettingsChanged;
        GenerationEditState^ CaptureGenerationSettings();
        void CommitGenerationSettings(GenerationEditState^ settings);
        property bool FastIsDirty { bool get(){return revision_!=savedRevision_;} }
        property long long EditRevision {long long get(){return revision_;}}
        Dictionary<String^,Odyssey::Classes::Systems::Dialogue::Animation::FacialCurve^>^ CaptureNamedCurves(array<String^>^ names);
        void CommitNamedCurves(Dictionary<String^,Odyssey::Classes::Systems::Dialogue::Animation::FacialCurve^>^ before,Dictionary<String^,Odyssey::Classes::Systems::Dialogue::Animation::FacialCurve^>^ after);
        CurveEditState^ BeginCurveEdit(array<int>^ indices);
        void CommitCurveEdit(CurveEditState^ before);
        void CancelCurveEdit(CurveEditState^ before);
        event EventHandler^ PositionChanged;
        // Transport listeners continue at playback cadence while desktop visuals are held.
        event EventHandler^ TransportPositionChanged;
        property bool VisualUpdatesSuspended {bool get(){return visualUpdatesSuspended_;} void set(bool value);}
        event EventHandler^ PreviewChanged;
        event EventHandler^ PlayheadChanged;
        void NewProject();
        void Open(String^ path);
        void Install(PreparedDocument^ document);
        void Save(String^ path);
        void SetScreenplay(String^ text);
        void ExtractDialogue();
        void AdoptTaggedText();
        void AddLine();
        void EnsureManualAnimation();
        ManualKeyReset^ CaptureManualKeyReset(String^ workspace);
        void CommitManualKeyReset(ManualKeyReset^ reset);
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
        property bool ShowSubtitles {bool get(){return showSubtitles_;}void set(bool value){if(showSubtitles_==value)return;showSubtitles_=value;subtitleRevision_=Math::Max(subtitleRevision_+1,static_cast<long long>((DateTime::UtcNow-DateTime(1970,1,1)).TotalMilliseconds));}}
        property long long SubtitleRevision {long long get(){return subtitleRevision_;}}
        void AcceptSubtitleState(bool value,long long revision){if(revision>subtitleRevision_){showSubtitles_=value;subtitleRevision_=revision;}}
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
        property String^ CachedEditBaseline {String^ get(){return editBaseline_;}}
        property String^ EditBaseline { String^ get() { return editBaseline_==nullptr?Snapshot():editBaseline_; } }
        void Stop();
        void Tick();
        void Notify();
        /// <summary>Transient eye/brow pose; only authored curves are saved.</summary>
        property Dictionary<String^, double>^ UpperFacePreview { Dictionary<String^, double>^ get() { return upperFacePreview_; } }
        void SetUpperFacePreview(Dictionary<String^, double>^ pose);
        property Dictionary<String^,double>^ LayerPreview {Dictionary<String^,double>^ get(){return layerPreview_;}void set(Dictionary<String^,double>^ value){layerPreview_=value;PreviewChanged(this,EventArgs::Empty);}}
    private:
        double rangeStart_,rangeEnd_;Odyssey::Classes::Systems::Dialogue::Animation::FacialAnimation^ speechPreview_;
        PreviewSample^ previewCache_;Object^ previewSource_;long long previewRevision_;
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
        void InstallPerformance(Odyssey::Classes::Systems::Dialogue::Animation::FacialAnimation^ value);
        void ApplyNamedCurves(Dictionary<String^,Odyssey::Classes::Systems::Dialogue::Animation::FacialCurve^>^ curves);
        void ApplyGenerationSettings(GenerationEditState^ settings);
        PcmAudio^ audio_;
        array<float>^ waveformPeaks_;
        Odyssey::Classes::Systems::Dialogue::Alignment::DialogueAudioMatchReport^ matches_;
        ResponsiveAudioTransport^ player_;
        System::Diagnostics::Stopwatch^ clock_;
        double position_, startPosition_,playbackRate_;
        double lastDevice_,lastVisualTick_;
        bool trackingDevice_;
        void ResetVisualClock();
        double VisualPosition(double device,double elapsed);
        bool playing_,paused_,visualUpdatesSuspended_,audioTail_;
        void NotifyPosition();
        bool showSubtitles_;long long subtitleRevision_;
        Dictionary<String^, double>^ upperFacePreview_;
        Dictionary<String^,double>^ layerPreview_;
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
