// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using Odyssey.Classes.Systems.Dialogue.Phonetics;

namespace Odyssey.Classes.Systems.Dialogue.Animation
{
    /// <summary>Key segment interpolation mode.</summary>
    public enum FacialInterpolation
    {
        /// <summary>Hold the preceding value.</summary>
        Constant,
        /// <summary>Linear interpolation.</summary>
        Linear,
        /// <summary>Cubic smoothstep with zero endpoint derivatives.</summary>
        SmoothStep,
        /// <summary>Cubic Hermite interpolation using explicit slopes.</summary>
        Cubic
    }
    /// <summary>One normalized animation key, using seconds and value-per-second tangents.</summary>
    public sealed class FacialKey
    {
        /// <summary>Time in double-precision seconds.</summary>
        public double Time { get; set; }
        /// <summary>Normalized value in [0,1].</summary>
        public double Value { get; set; }
        /// <summary>Interpolation towards the next key.</summary>
        public FacialInterpolation Interpolation { get; set; }
        /// <summary>Incoming Hermite slope.</summary>
        public double InTangent { get; set; }
        /// <summary>Outgoing Hermite slope.</summary>
        public double OutTangent { get; set; }
    }
    /// <summary>Independently editable abstract facial control curve.</summary>
    public sealed class FacialCurve
    {
        /// <summary>Initializes an empty visible curve.</summary>
        public FacialCurve() { Channel = ""; Keys = new List<FacialKey>(); Visible = true; }
        /// <summary>Engine-independent control name.</summary>
        public string Channel { get; set; }
        /// <summary>Strictly time-ordered keys.</summary>
        public List<FacialKey> Keys { get; set; }
        /// <summary>Protects the entire curve from regeneration after manual correction.</summary>
        public bool Manual { get; set; }
        /// <summary>Editor visibility.</summary>
        public bool Visible { get; set; }
        /// <summary>Editor edit lock.</summary>
        public bool Locked { get; set; }
        /// <summary>True for an automatically baked rig-control copy; later manual source edits supersede it unless this curve is also edited.</summary>
        public bool RigBaked { get; set; }
        /// <summary>Evaluates with clamped endpoints and clamped Hermite overshoot.</summary>
        public double Evaluate(double time)
        {
            if (Double.IsNaN(time) || Double.IsInfinity(time)) throw new ArgumentOutOfRangeException("time");
            if (Keys.Count == 0) return 0; if (time <= Keys[0].Time) return Keys[0].Value;
            int low = 0, high = Keys.Count - 1;
            while (low + 1 < high) { int middle = (low + high) / 2; if (Keys[middle].Time <= time) low = middle; else high = middle; }
            if (time >= Keys[high].Time) return Keys[high].Value;
            FacialKey a = Keys[low], b = Keys[high]; double span = b.Time - a.Time, t = (time - a.Time) / span;
            if (a.Interpolation == FacialInterpolation.Constant) return a.Value;
            if (a.Interpolation == FacialInterpolation.SmoothStep) t = t * t * (3 - 2 * t);
            if (a.Interpolation == FacialInterpolation.Cubic)
            {
                double t2 = t * t, t3 = t2 * t;
                return Clamp((2*t3-3*t2+1)*a.Value + (t3-2*t2+t)*span*a.OutTangent + (-2*t3+3*t2)*b.Value + (t3-t2)*span*b.InTangent);
            }
            return a.Value + (b.Value - a.Value) * t;
        }
        internal static double Clamp(double value) { return Math.Max(0, Math.Min(1, value)); }
    }
    /// <summary>Engine-independent version-one facial animation resource.</summary>
    public sealed class FacialAnimation
    {
        /// <summary>Initializes a 30 FPS lip-sync resource.</summary>
        public FacialAnimation() { Format = "olip"; Version = 1; DialogueId = ""; FramesPerSecond = 30; Curves = new List<FacialCurve>(); }
        /// <summary>olip or ofac discriminator.</summary>
        public string Format { get; set; }
        /// <summary>Schema version.</summary>
        public int Version { get; set; }
        /// <summary>Owning dialogue GUID or empty.</summary>
        public string DialogueId { get; set; }
        /// <summary>Sampling rate; seconds remain authoritative.</summary>
        public int FramesPerSecond { get; set; }
        /// <summary>Total duration, including return to neutral.</summary>
        public double Duration { get; set; }
        /// <summary>Independent facial channels.</summary>
        public List<FacialCurve> Curves { get; set; }
        /// <summary>Returns a channel value, or neutral when absent.</summary>
        public double Evaluate(string channel, double seconds) { foreach (var curve in Curves) if (curve.Channel == channel) return curve.Evaluate(seconds); return 0; }
        /// <summary>Checks envelope, channel uniqueness, key ordering, finite ranges and interpolation.</summary>
        public void Validate()
        {
            Guid id;
            if ((Format != "olip" && Format != "ofac") || Version != 1 || DialogueId == null || (DialogueId.Length != 0 && !Guid.TryParse(DialogueId, out id)) || !Finite(Duration) || Duration < 0 || Duration > 86400 || Curves == null || Curves.Count > 256 || Array.IndexOf(new[] {24,25,30,48,50,60,120}, FramesPerSecond) < 0) throw new FormatException("Invalid facial animation envelope.");
            var channels = new HashSet<string>(StringComparer.Ordinal); long count = 0;
            foreach (var curve in Curves)
            {
                if (curve == null || String.IsNullOrEmpty(curve.Channel) || !channels.Add(curve.Channel) || curve.Keys == null) throw new FormatException("Invalid animation channel.");
                count += curve.Keys.Count; if (count > 2000000) throw new FormatException("Animation key limit exceeded."); double previous = -1;
                foreach (var key in curve.Keys)
                {
                    if (key == null || !Finite(key.Time) || key.Time < 0 || key.Time <= previous || key.Time > Duration || !Finite(key.Value) || key.Value < 0 || key.Value > 1 || !Finite(key.InTangent) || !Finite(key.OutTangent) || !Enum.IsDefined(typeof(FacialInterpolation),key.Interpolation)) throw new FormatException("Invalid animation key.");
                    previous = key.Time;
                }
            }
        }
        private static bool Finite(double x) { return !Double.IsNaN(x) && !Double.IsInfinity(x); }
    }
    /// <summary>Deterministic basic articulation generator. Estimates require artistic review and rig calibration.</summary>
    public static class FacialAnimationGenerator
    {
        /// <summary>Samples anticipatory viseme envelopes. Preserves manually edited or locked previous channels.</summary>
        public static FacialAnimation Generate(PhonemeResource phonemes, int fps, double intensity, FacialAnimation previous)
        { return Generate(phonemes, fps, intensity, previous, Visemes.VisemeProfile.CreateEnglish()); }
        /// <summary>Generates articulation with a caller-supplied validated viseme profile.</summary>
        public static FacialAnimation Generate(PhonemeResource phonemes, int fps, double intensity, FacialAnimation previous, Visemes.VisemeProfile profile)
        {
            if (phonemes == null) throw new ArgumentNullException("phonemes"); phonemes.Validate();
            if (profile == null) throw new ArgumentNullException("profile"); profile.Validate();
            if (Double.IsNaN(intensity) || intensity < 0 || intensity > 1) throw new ArgumentOutOfRangeException("intensity");
            var result = new FacialAnimation { DialogueId = phonemes.DialogueId, FramesPerSecond = fps, Duration = phonemes.Items.Count == 0 ? 0 : phonemes.Items[phonemes.Items.Count - 1].End + 0.12 };
            result.Validate(); if (previous != null) previous.Validate();
            string[] channels = { "jawOpen", "lipClose", "lipRound", "lipStretch", "tongueUp", "lowerLipBite" };
            long frames = (long)Math.Ceiling(result.Duration * fps);
            if ((frames + 1) * channels.Length > 2000000) throw new ArgumentException("Clip exceeds the animation key budget; split into dialogue lines.");
            foreach (string channel in channels)
            {
                FacialCurve retained = null; if (previous != null) foreach (var curve in previous.Curves) if (curve.Channel == channel && (curve.Manual || curve.Locked)) retained = curve;
                if (retained != null) { result.Curves.Add(Copy(retained)); result.Duration = Math.Max(result.Duration, previous.Duration); continue; }
                result.Curves.Add(new FacialCurve { Channel = channel });
            }
            int first = 0;
            for (long frame = 0; frame <= frames; ++frame)
            {
                double time = Math.Min(result.Duration, (double)frame / fps); var values = new double[channels.Length];
                while (first < phonemes.Items.Count && phonemes.Items[first].End + 0.1 < time) ++first;
                for (int i = first; i < phonemes.Items.Count && phonemes.Items[i].Start - 0.08 <= time; ++i)
                {
                    var phone = phonemes.Items[i]; if (phone.Symbol == "SIL" || phone.Symbol == "UNK") continue;
                    double attack = Smooth((time - phone.Start + 0.08) / 0.1), release = Smooth((phone.End + 0.1 - time) / 0.12), weight = Math.Min(attack, release) * intensity;
                    for (int c = 0; c < channels.Length; ++c) values[c] = Math.Max(values[c], profile.Weight(phone.Symbol, channels[c]) * weight);
                }
                values[0] *= 1 - values[1]; values[2] *= 1 - values[1]; values[3] *= (1 - values[1]) * (1 - values[2]);
                for (int c = 0; c < channels.Length; ++c) if (!result.Curves[c].Manual && !result.Curves[c].Locked) result.Curves[c].Keys.Add(new FacialKey { Time = time, Value = values[c], Interpolation = FacialInterpolation.Linear });
            }
            if (previous != null) foreach (var curve in previous.Curves)
                if (Array.IndexOf(channels, curve.Channel) < 0) { result.Curves.Add(Copy(curve)); result.Duration = Math.Max(result.Duration, previous.Duration); }
            result.Validate(); return result;
        }
        private static double Smooth(double value) { value = FacialCurve.Clamp(value); return value * value * (3 - 2 * value); }
        private static FacialCurve Copy(FacialCurve source)
        {
            var result = new FacialCurve { Channel = source.Channel, Locked = source.Locked, Manual = source.Manual, Visible = source.Visible, RigBaked = source.RigBaked };
            foreach (var key in source.Keys) result.Keys.Add(new FacialKey { Time = key.Time, Value = key.Value, Interpolation = key.Interpolation, InTangent = key.InTangent, OutTangent = key.OutTangent }); return result;
        }
    }
}
