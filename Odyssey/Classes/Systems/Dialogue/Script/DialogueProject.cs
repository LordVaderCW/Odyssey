// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Odyssey.Classes.Systems.Dialogue.Script
{
    /// <summary>Production milestones; advances are explicit editorial decisions.</summary>
    public enum DialogueStatus
    {
        /// <summary>Authored dialogue.</summary>
        Written,
        /// <summary>A recording is associated.</summary>
        Recorded,
        /// <summary>Recording alignment has been checked.</summary>
        Aligned,
        /// <summary>Animation has been generated.</summary>
        Animated,
        /// <summary>Animation has been reviewed.</summary>
        Reviewed,
        /// <summary>Assets have been exported.</summary>
        Exported
    }

    /// <summary>A named recording-time marker shared by waveform and curve editors.</summary>
    public sealed class TimelineMarker
    {
        /// <summary>Creates an unnamed marker at the recording start.</summary>
        public TimelineMarker() { Name=""; }
        /// <summary>Position in recording seconds.</summary>
        public double Time { get; set; }
        /// <summary>Editor label.</summary>
        public string Name { get; set; }
    }

    /// <summary>One persistent dialogue resource. Paths are relative to the project.</summary>
    public sealed class DialogueLine
    {
        /// <summary>Constructs an independent line with a fresh identifier.</summary>
        public DialogueLine()
        {
            Id = Guid.NewGuid().ToString("D"); Chapter = ""; Scene = ""; Character = "";
            Text = ""; Direction = ""; StageDirections = ""; BranchContext = ""; Emotion = "Neutral"; Intensity = 0.5;
            Markers = new List<TimelineMarker>(); Language = "en"; AudioPath = ""; Takes = new List<string>(); Branches = new List<string>();
        }
        /// <summary>Stable GUID retained through edits and serialization.</summary>
        [ReadOnly(true)] public string Id { get; set; }
        /// <summary>Chapter heading.</summary>
        public string Chapter { get; set; }
        /// <summary>Scene heading.</summary>
        public string Scene { get; set; }
        /// <summary>Speaker name.</summary>
        public string Character { get; set; }
        /// <summary>Spoken words, excluding directions.</summary>
        public string Text { get; set; }
        /// <summary>Performance directions, including vocal delivery.</summary>
        public string Direction { get; set; }
        /// <summary>Non-spoken stagewriting immediately preceding this dialogue paragraph.</summary>
        public string StageDirections { get; set; }
        /// <summary>Authored branch heading or convergence context; does not infer executable branch links.</summary>
        public string BranchContext { get; set; }
        /// <summary>Expression name, separate from vocal delivery.</summary>
        public string Emotion { get; set; }
        /// <summary>Expression strength in [0,1].</summary>
        public double Intensity { get; set; }
        /// <summary>Trailing pause in double-precision seconds.</summary>
        public double PauseSeconds { get; set; }
        /// <summary>Language tag used to select a pronunciation provider.</summary>
        public string Language { get; set; }
        /// <summary>Selected recording path relative to the project file.</summary>
        public string AudioPath { get; set; }
        /// <summary>Alternative relative recording paths.</summary>
        public List<string> Takes { get; set; }
        /// <summary>Identifiers of potential subsequent dialogue lines.</summary>
        public List<string> Branches { get; set; }
        /// <summary>Last explicitly assigned production milestone.</summary>
        public DialogueStatus Status { get; set; }
        /// <summary>Recording-time editorial markers, saved with the line.</summary>
        [Browsable(false)] public List<TimelineMarker> Markers { get; set; }
        /// <summary>Optional timed phonetic data owned by this dialogue.</summary>
        [Browsable(false)] public Phonetics.PhonemeResource Phonemes { get; set; }
        /// <summary>Optional generated and manually corrected animation.</summary>
        [Browsable(false)] public Animation.FacialAnimation Animation { get; set; }
    }

    /// <summary>Versioned engine-independent screenplay project.</summary>
    public sealed class DialogueProject
    {
        /// <summary>Creates an empty version-one project.</summary>
        public DialogueProject()
        {
            Format = "odlg"; Version = 1; Id = Guid.NewGuid().ToString("D");
            Name = "Untitled"; Screenplay = ""; Lines = new List<DialogueLine>(); FramesPerSecond = 60; WordsPerMinute = 150; AnticipationSeconds = .08; GenerationInterpolation=Animation.FacialInterpolation.AutoClamped; GenerationSettings=new Animation.CurveGenerationSettings();
        }
        /// <summary>Resource discriminator.</summary>
        [ReadOnly(true)] public string Format { get; set; }
        /// <summary>Schema version; unknown versions are rejected.</summary>
        [ReadOnly(true)] public int Version { get; set; }
        /// <summary>Persistent project identifier.</summary>
        [ReadOnly(true)] public string Id { get; set; }
        /// <summary>Project display name.</summary>
        public string Name { get; set; }
        /// <summary>Original editable screenplay text.</summary>
        [Browsable(false)] public string Screenplay { get; set; }
        /// <summary>Editable dialogue resources in script order.</summary>
        [Browsable(false)] public List<DialogueLine> Lines { get; set; }
        /// <summary>Frame sampling and snapping rate.</summary>
        public int FramesPerSecond { get; set; }
        /// <summary>Estimated script speaking rate from 40 to 400 words per minute.</summary>
        public double WordsPerMinute { get; set; }
        /// <summary>Articulation preparation in seconds, from zero to 0.2; does not move audio or aligned word timings.</summary>
        [DisplayName("Speech preparation (seconds)"), Description("Zero to 0.2 seconds. Regenerate animation after changing; audio and aligned timestamps stay unchanged.")]
        public double AnticipationSeconds { get; set; }
        /// <summary>Source curve interpolation used by Create animation.</summary>
        public Animation.FacialInterpolation GenerationInterpolation { get; set; }
        /// <summary>Source fitting and tangent options used before animation baking.</summary>
        public Animation.CurveGenerationSettings GenerationSettings {get;set;}
        /// <summary>Optional reusable character rig calibration.</summary>
        [Browsable(false)] public Characters.FacialRigProfile Rig { get; set; }
    }
}
