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
        internal void AppendSample(double time, double value)
        {
            // Drop only redundant constant samples, keeping both ends of each hold.
            int count=Keys.Count;
            if(count>=2 && Math.Abs(Keys[count-1].Value-value)<1e-12 && Math.Abs(Keys[count-2].Value-value)<1e-12) Keys.RemoveAt(count-1);
            Keys.Add(new FacialKey {Time=time,Value=value,Interpolation=FacialInterpolation.Linear});
        }
        internal static double Clamp(double value) { return Math.Max(0, Math.Min(1, value)); }
    }
    /// <summary>Engine-independent version-one facial animation resource.</summary>
    public sealed class FacialAnimation
    {
        /// <summary>Initializes a 30 FPS lip-sync resource.</summary>
        public FacialAnimation() { Format = "olip"; Version = 1; DialogueId = ""; FramesPerSecond = 60; Curves = new List<FacialCurve>(); }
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
        /// <summary>Generator revision; zero denotes legacy or externally authored curves.</summary>
        public int ArticulationVersion { get; set; }
        /// <summary>Preparation duration baked into generated curves, in seconds.</summary>
        public double AnticipationSeconds { get; set; }
        /// <summary>Independent facial channels.</summary>
        public List<FacialCurve> Curves { get; set; }
        /// <summary>Returns a channel value, or neutral when absent.</summary>
        public double Evaluate(string channel, double seconds) { foreach (var curve in Curves) if (curve.Channel == channel) return curve.Evaluate(seconds); return 0; }
        /// <summary>Checks envelope, channel uniqueness, key ordering, finite ranges and interpolation.</summary>
        public void Validate()
        {
            Guid id;
            if ((Format != "olip" && Format != "ofac") || Version != 1 || DialogueId == null || (DialogueId.Length != 0 && !Guid.TryParse(DialogueId, out id)) || !Finite(Duration) || Duration < 0 || Duration > 86400 || Curves == null || Curves.Count > 256 || Array.IndexOf(new[] {24,25,30,48,50,60,120}, FramesPerSecond) < 0) throw new FormatException("Invalid facial animation envelope.");
            if (ArticulationVersion < 0 || !Finite(AnticipationSeconds) || AnticipationSeconds < 0 || AnticipationSeconds > .2) throw new FormatException("Invalid articulation settings.");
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
        /// <summary>Current articulation algorithm revision.</summary>
        public const int CurrentVersion = 3;
        /// <summary>Default preparation time in seconds; tune to the recording.</summary>
        public const double DefaultAnticipationSeconds = .08;
        /// <summary>Samples anticipatory viseme envelopes. Preserves manually edited or locked previous channels.</summary>
        public static FacialAnimation Generate(PhonemeResource phonemes, int fps, double intensity, FacialAnimation previous)
        { return Generate(phonemes, fps, intensity, previous, Visemes.VisemeProfile.CreateEnglish()); }
        /// <summary>Generates articulation with a caller-supplied validated viseme profile.</summary>
        public static FacialAnimation Generate(PhonemeResource phonemes, int fps, double intensity, FacialAnimation previous, Visemes.VisemeProfile profile)
        { return Generate(phonemes, fps, intensity, previous, profile, DefaultAnticipationSeconds); }
        /// <summary>Generates editable articulation with preparation in seconds (zero to 0.2). Audio and phoneme timestamps are unchanged.</summary>
        public static FacialAnimation Generate(PhonemeResource phonemes, int fps, double intensity, FacialAnimation previous, double anticipationSeconds)
        { return Generate(phonemes, fps, intensity, previous, Visemes.VisemeProfile.CreateEnglish(), anticipationSeconds); }
        /// <summary>Generates articulation using a custom profile and configurable preparation duration.</summary>
        public static FacialAnimation Generate(PhonemeResource phonemes, int fps, double intensity, FacialAnimation previous, Visemes.VisemeProfile profile, double anticipationSeconds)
        {
            if (Double.IsNaN(anticipationSeconds) || anticipationSeconds < 0 || anticipationSeconds > .2) throw new ArgumentOutOfRangeException("anticipationSeconds");
            if (phonemes == null) throw new ArgumentNullException("phonemes"); phonemes.Validate();
            if (profile == null) throw new ArgumentNullException("profile"); profile.Validate();
            if (Double.IsNaN(intensity) || intensity < 0 || intensity > 1) throw new ArgumentOutOfRangeException("intensity");
            var result = new FacialAnimation { ArticulationVersion = CurrentVersion, AnticipationSeconds = anticipationSeconds, DialogueId = phonemes.DialogueId, FramesPerSecond = fps, Duration = phonemes.Items.Count == 0 ? 0 : phonemes.Items[phonemes.Items.Count - 1].End + 0.12 };
            result.Validate(); if (previous != null) previous.Validate();
            string[] channels = { "jawOpen", "lipClose", "lipRound", "lipStretch", "tongueUp", "lowerLipBite", "upperLipRaise", "lowerLipDepress", "upperLipRollIn", "lowerLipRollIn", "lipPress", "lipPurse", "mouthCornerPull", "mouthCornerDepress", "upperLipDown" };
            long frames = (long)Math.Ceiling(result.Duration * fps);
            if ((frames + 1) * channels.Length > 2000000) throw new ArgumentException("Clip exceeds the animation key budget; split into dialogue lines.");
            foreach (string channel in channels)
            {
                FacialCurve retained = null; if (previous != null) foreach (var curve in previous.Curves) if (curve.Channel == channel && (curve.Manual || curve.Locked)) retained = curve;
                if (retained != null) { result.Curves.Add(Copy(retained)); result.Duration = Math.Max(result.Duration, previous.Duration); continue; }
                result.Curves.Add(new FacialCurve { Channel = channel });
            }
            // Segment bounds keep preparation active before speech, but close the mouth after it.
            // Precompute once: a long uninterrupted recording must not be rescanned for every frame.
            int count = phonemes.Items.Count;
            var starts = new double[count]; var ends = new double[count]; var leads = new double[count];
            for (int i = 0; i < count; ++i)
            {
                var phone = phonemes.Items[i]; starts[i] = phone.Start; leads[i] = anticipationSeconds;
                if (i > 0 && Speech(phonemes.Items[i-1].Symbol) && phone.Start-phonemes.Items[i-1].End < .001)
                { starts[i] = starts[i-1]; leads[i] = Math.Min(leads[i], (phonemes.Items[i-1].End-phonemes.Items[i-1].Start)*.5); }
            }
            for (int i = count-1; i >= 0; --i)
            {
                var phone = phonemes.Items[i]; ends[i] = phone.End;
                if (i+1 < count && Speech(phonemes.Items[i+1].Symbol) && phonemes.Items[i+1].Start-phone.End < .001) ends[i] = ends[i+1];
            }
            int first = 0;
            for (long frame = 0; frame <= frames; ++frame)
            {
                double time = Math.Min(result.Duration, (double)frame / fps); var values = new double[channels.Length];
                double totalWeight = 0, speechGate = 0, closure = 0, bite = 0, biteJaw = 1;
                while (first < phonemes.Items.Count && phonemes.Items[first].End + 0.1 < time) ++first;
                for (int i = first; i < phonemes.Items.Count && phonemes.Items[i].Start - anticipationSeconds <= time; ++i)
                {
                    var phone = phonemes.Items[i]; if (!Speech(phone.Symbol)) continue;
                    double lead = leads[i];
                    double attack = lead > 0 ? Smooth((time-phone.Start+lead)/(lead*.75)) : (time >= phone.Start ? 1 : 0);
                    double release = Smooth((phone.End+.04-time)/.06), weight = Math.Min(attack, release);
                    totalWeight += weight;
                    for (int c = 0; c < channels.Length; ++c) values[c] += profile.Weight(phone.Symbol, channels[c]) * weight;
                    double gateAttack = anticipationSeconds > 0 ? Smooth((time-starts[i]+anticipationSeconds)/(anticipationSeconds*.75)) : (time >= starts[i] ? 1 : 0);
                    speechGate = Math.Max(speechGate, Math.Min(gateAttack, Smooth((ends[i]-time)/.04)));
                    // Prepare contact before acoustic onset and retain it throughout the consonant.
                    // Do not force an upcoming contact more than halfway through a short preceding phone.
                    double contact = attack * (time < phone.End ? 1 : Smooth((phone.End+.025-time)/.025));
                    closure = Math.Max(closure, profile.Weight(phone.Symbol, "lipClose") * contact);
                    double biteContact = profile.Weight(phone.Symbol, "lowerLipBite") * contact;
                    bite = Math.Max(bite, biteContact);
                    biteJaw = Math.Min(biteJaw, 1-biteContact*(1-profile.Weight(phone.Symbol, "jawOpen")));
                }
                for (int c = 0; c < channels.Length; ++c) values[c] = totalWeight > 0 ? values[c] / totalWeight * intensity * speechGate : 0;
                // Bilabial contact is not weakened by neighbouring vowels or artistic intensity.
                values[1] = Math.Max(1-speechGate, Math.Max(values[1], closure));
                values[5] = Math.Max(values[5], Math.Min(bite, speechGate)) * (1-closure);
                values[6] *= (1-values[1])*(1-values[14]); values[7] *= 1-values[1];
                values[0] = Math.Min(values[0], biteJaw);
                values[2] *= 1-values[5];
                values[0] *= 1 - values[1]; values[2] *= 1 - values[1]; values[3] *= (1 - values[1]) * (1 - values[2]);
                for (int c = 0; c < channels.Length; ++c) if (!result.Curves[c].Manual && !result.Curves[c].Locked) result.Curves[c].AppendSample(time,values[c]);
            }
            if (previous != null) foreach (var curve in previous.Curves)
                if (Array.IndexOf(channels, curve.Channel) < 0 && (!curve.RigBaked || curve.Manual || curve.Locked)) { result.Curves.Add(Copy(curve)); result.Duration = Math.Max(result.Duration, previous.Duration); }
            result.Validate(); return result;
        }
        private static bool Speech(string symbol) { return symbol != "SIL" && symbol != "UNK"; }
        private static double Smooth(double value) { value = FacialCurve.Clamp(value); return value * value * (3 - 2 * value); }
        private static FacialCurve Copy(FacialCurve source)
        {
            var result = new FacialCurve { Channel = source.Channel, Locked = source.Locked, Manual = source.Manual, Visible = source.Visible, RigBaked = source.RigBaked };
            foreach (var key in source.Keys) result.Keys.Add(new FacialKey { Time = key.Time, Value = key.Value, Interpolation = key.Interpolation, InTangent = key.InTangent, OutTangent = key.OutTangent }); return result;
        }
    }
}
