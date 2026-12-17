#pragma once
// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
using namespace System;
using namespace System::Collections::Generic;
using namespace Odyssey::Classes::Systems::Dialogue::Script;
using namespace Odyssey::Classes::Systems::Dialogue::Audio;
using namespace Odyssey::Classes::Systems::SoundSystem::Playback;

namespace OdysseyLipSync { namespace Application {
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
        void PlayPause();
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
        List<String^>^ undo_;
        List<String^>^ redo_;
        PcmAudio^ audio_;
        Odyssey::Classes::Systems::Dialogue::Alignment::DialogueAudioMatchReport^ matches_;
        WindowsAudioPlaybackBackend^ player_;
        System::Diagnostics::Stopwatch^ clock_;
        double position_, startPosition_;
        bool playing_;
        Dictionary<String^, double>^ upperFacePreview_;
        void Remember(String^ snapshot);
        void Restore(String^ snapshot);
    };
}}
