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
        Cubic,
        /// <summary>Accelerate from rest.</summary>
        EaseIn,
        /// <summary>Decelerate to rest.</summary>
        EaseOut,
        /// <summary>Cubic acceleration and deceleration.</summary>
        EaseInOut,
        /// <summary>Time-weighted Bezier handles.</summary>
        Bezier,
        /// <summary>Continuous monotone tangents without overshoot.</summary>
        AutoClamped
    }
    /// <summary>One normalized animation key, using seconds and value-per-second tangents.</summary>
    public sealed class FacialKey
    {
        /// <summary>Creates one-third-length Bezier handles.</summary>
        public FacialKey() { InWeight = OutWeight = 1.0/3.0; }
        /// <summary>Incoming handle length as a fraction of the preceding segment.</summary>
        public double InWeight { get; set; }
        /// <summary>Outgoing handle length as a fraction of the following segment.</summary>
        public double OutWeight { get; set; }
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
            FacialKey a = Keys[low], b = Keys[high]; if(time==a.Time)return a.Value; double span = b.Time - a.Time, t = (time - a.Time) / span;
            if (a.Interpolation == FacialInterpolation.Constant) return a.Value;
            if (a.Interpolation == FacialInterpolation.SmoothStep) t = t * t * (3 - 2 * t);
            if (a.Interpolation == FacialInterpolation.EaseIn) t=t*t*t;
            if (a.Interpolation == FacialInterpolation.EaseOut) t=1-Math.Pow(1-t,3);
            if (a.Interpolation == FacialInterpolation.EaseInOut) t=t<.5?4*t*t*t:1-Math.Pow(-2*t+2,3)/2;
            if (a.Interpolation == FacialInterpolation.Bezier)
            {
                double lo=0,hi=1,u=t;
                for(int i=0;i<48;++i) { u=(lo+hi)/2; double x=Bezier(0,a.OutWeight,1-b.InWeight,1,u); if(x<t)lo=u;else hi=u; }
                return Clamp(Bezier(a.Value,a.Value+a.OutTangent*span*a.OutWeight,b.Value-b.InTangent*span*b.InWeight,b.Value,u));
            }
            if (a.Interpolation == FacialInterpolation.AutoClamped)
            {
                double t2=t*t,t3=t2*t;
                return Clamp((2*t3-3*t2+1)*a.Value+(t3-2*t2+t)*span*AutoTangent(low)+(-2*t3+3*t2)*b.Value+(t3-t2)*span*AutoTangent(high));
            }
            if (a.Interpolation == FacialInterpolation.Cubic)
            {
                double t2 = t * t, t3 = t2 * t;
                return Clamp((2*t3-3*t2+1)*a.Value + (t3-2*t2+t)*span*a.OutTangent + (-2*t3+3*t2)*b.Value + (t3-t2)*span*b.InTangent);
            }
            return a.Value + (b.Value - a.Value) * t;
        }
        private static double Bezier(double a,double b,double c,double d,double t) { double q=1-t;return q*q*q*a+3*q*q*t*b+3*q*t*t*c+t*t*t*d; }
        /// <summary>Shape-preserving weighted harmonic tangent; extrema stay flat.</summary>
        public double AutoTangent(int index)
        {
            if(Keys.Count<2)return 0;
            if(index==0)return (Keys[1].Value-Keys[0].Value)/(Keys[1].Time-Keys[0].Time);
            if(index==Keys.Count-1)return (Keys[index].Value-Keys[index-1].Value)/(Keys[index].Time-Keys[index-1].Time);
            double h0=Keys[index].Time-Keys[index-1].Time,h1=Keys[index+1].Time-Keys[index].Time;
            double d0=(Keys[index].Value-Keys[index-1].Value)/h0,d1=(Keys[index+1].Value-Keys[index].Value)/h1;
            if(d0*d1<=0)return 0;
            double w0=2*h1+h0,w1=h1+2*h0;return (w0+w1)/(w0/d0+w1/d1);
        }
        /// <summary>Assigns a segment mode and initializes editable Bezier/Hermite handles.</summary>
        public void SetInterpolation(int index,FacialInterpolation mode)
        {
            if(Locked)throw new InvalidOperationException("Curve is locked.");
            if(!Enum.IsDefined(typeof(FacialInterpolation),mode))throw new ArgumentOutOfRangeException("mode");
            var key=Keys[index];key.Interpolation=mode;
            if(mode==FacialInterpolation.Bezier||mode==FacialInterpolation.Cubic)
            { key.InTangent=key.OutTangent=AutoTangent(index);key.InWeight=key.OutWeight=1.0/3.0; if(index+1<Keys.Count)Keys[index+1].InTangent=AutoTangent(index+1); }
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
    /// <summary>Normalized phoneme attack/release shape, shared by generation and its graph.</summary>
    public sealed class SpeechCurveSettings
    {
        /// <summary>Preserves the original smoothstep envelope for existing projects.</summary>
        public SpeechCurveSettings() { Mode=FacialInterpolation.SmoothStep; InWeight=OutWeight=1.0/3; }
        /// <summary>Attack and release interpolation.</summary>
        public FacialInterpolation Mode { get; set; }
        /// <summary>Incoming Bezier handle duration fraction.</summary>
        public double InWeight { get; set; }
        /// <summary>Outgoing Bezier handle duration fraction.</summary>
        public double OutWeight { get; set; }
        /// <summary>Incoming normalized slope.</summary>
        public double InSlope { get; set; }
        /// <summary>Outgoing normalized slope.</summary>
        public double OutSlope { get; set; }
        /// <summary>Independent settings for history and worker snapshots.</summary>
        public SpeechCurveSettings Copy() { return (SpeechCurveSettings)MemberwiseClone(); }
        /// <summary>Compares the complete envelope.</summary>
        public bool Matches(SpeechCurveSettings other) { return other!=null&&Mode==other.Mode&&InWeight==other.InWeight&&OutWeight==other.OutWeight&&InSlope==other.InSlope&&OutSlope==other.OutSlope; }
        /// <summary>Reject invalid persisted interpolation and handles.</summary>
        public void Validate()
        {
            if(!Enum.IsDefined(typeof(FacialInterpolation),Mode))throw new FormatException("Invalid speech curve interpolation.");
            foreach(double v in new[]{InWeight,OutWeight,InSlope,OutSlope})if(double.IsNaN(v)||double.IsInfinity(v))throw new FormatException("Speech curve handles must be finite.");
            if(InWeight<.001||InWeight>1||OutWeight<.001||OutWeight>1||InSlope<0||InSlope>3||OutSlope<0||OutSlope>3)throw new FormatException("Speech curve handles are out of range.");
        }
        /// <summary>Builds the exact normalized segment used for both the graph and sampled articulation.</summary>
        public FacialCurve CreateCurve()
        {
            Validate();var curve=new FacialCurve();
            curve.Keys.Add(new FacialKey{Time=0,Value=0,Interpolation=Mode,OutWeight=OutWeight,OutTangent=OutSlope});
            curve.Keys.Add(new FacialKey{Time=1,Value=1,InWeight=InWeight,InTangent=InSlope});return curve;
        }
    }
    /// <summary>Source fitting and normalized Bezier handles used before rig baking.</summary>
    public sealed class CurveGenerationSettings
    {
        /// <summary>Compatible defaults for existing projects.</summary>
        public CurveGenerationSettings() { ReductionTolerance=.0025; InWeight=OutWeight=1.0/3; InSlope=OutSlope=0; Vowels=new SpeechCurveSettings();Consonants=new SpeechCurveSettings(); }
        /// <summary>Vowel attack/release shape.</summary>
        public SpeechCurveSettings Vowels { get; set; }
        /// <summary>Consonant attack/release shape.</summary>
        public SpeechCurveSettings Consonants { get; set; }
        /// <summary>Maximum linear fitting error, in normalized control units (0 preserves all samples).</summary>
        public double ReductionTolerance { get; set; }
        /// <summary>Incoming handle fraction of the segment duration.</summary>
        public double InWeight { get; set; }
        /// <summary>Outgoing handle fraction of the segment duration.</summary>
        public double OutWeight { get; set; }
        /// <summary>Incoming slope relative to each segment's value/time slope.</summary>
        public double InSlope { get; set; }
        /// <summary>Outgoing slope relative to each segment's value/time slope.</summary>
        public double OutSlope { get; set; }
        /// <summary>Use explicitly authored Bezier handles instead of automatic tangents.</summary>
        public bool CustomBezier { get; set; }
        /// <summary>Independent editable settings.</summary>
        public CurveGenerationSettings Copy() { var copy=(CurveGenerationSettings)MemberwiseClone();copy.Vowels=Vowels.Copy();copy.Consonants=Consonants.Copy();return copy; }
        /// <summary>Whether these settings produce the same source fit.</summary>
        public bool Matches(CurveGenerationSettings other)
        {
            if(other==null)other=new CurveGenerationSettings();
            return ReductionTolerance==other.ReductionTolerance && InWeight==other.InWeight && OutWeight==other.OutWeight && InSlope==other.InSlope && OutSlope==other.OutSlope && CustomBezier==other.CustomBezier && Vowels.Matches(other.Vowels) && Consonants.Matches(other.Consonants);
        }
        /// <summary>Reject corrupt or non-finite persisted settings.</summary>
        public void Validate()
        {
            if(Vowels==null||Consonants==null)throw new FormatException("Missing speech curve settings.");Vowels.Validate();Consonants.Validate();
            double[] values={ReductionTolerance,InWeight,OutWeight,InSlope,OutSlope};
            foreach(double v in values)if(double.IsNaN(v)||double.IsInfinity(v))throw new FormatException("Curve settings must be finite.");
            if(ReductionTolerance<0||ReductionTolerance>.02||InWeight<.001||InWeight>1||OutWeight<.001||OutWeight>1||InSlope<0||InSlope>3||OutSlope<0||OutSlope>3)throw new FormatException("Curve fitting or Bezier handles are out of range.");
        }
    }

    /// <summary>Original generated direction pose and its effective A/B/C timing, before curve sampling.</summary>
    public sealed class FacialDirectionCue
    {
        /// <summary>Initializes bounded empty cue metadata.</summary>
        public FacialDirectionCue(){Character=DialogueId="";From=new Dictionary<string,double>();Pose=new Dictionary<string,double>();}
        /// <summary>Screenplay character.</summary>
        public string Character {get;set;}
        /// <summary>Matched screenplay line ID.</summary>
        public string DialogueId {get;set;}
        /// <summary>Recording-relative start in seconds.</summary>
        public double Start {get;set;}
        /// <summary>Move into pose, seconds.</summary>
        public double Transition {get;set;}
        /// <summary>Hold at pose, seconds.</summary>
        public double Hold {get;set;}
        /// <summary>Return to neutral, seconds.</summary>
        public double Release {get;set;}
        /// <summary>Initial signed values keyed by Facial Expression Control identifier.</summary>
        public Dictionary<string,double> From {get;set;}
        /// <summary>Target signed values keyed by Facial Expression Control identifier.</summary>
        public Dictionary<string,double> Pose {get;set;}
        /// <summary>Independent snapshot for workers and baking.</summary>
        public FacialDirectionCue Copy(){return new FacialDirectionCue{Character=Character,DialogueId=DialogueId,Start=Start,Transition=Transition,Hold=Hold,Release=Release,From=new Dictionary<string,double>(From),Pose=new Dictionary<string,double>(Pose)};}
        /// <summary>Checks bounded finite cue metadata.</summary>
        public void Validate(double duration)
        {
            if(Character==null||Character.Length>256||DialogueId==null||DialogueId.Length>128||From==null||Pose==null||From.Count>256||Pose.Count>256)throw new FormatException("Invalid direction cue.");
            foreach(double v in new[]{Start,Transition,Hold,Release})if(double.IsNaN(v)||double.IsInfinity(v)||v<0)throw new FormatException("Invalid direction cue timing.");
            if(Transition>60||Hold>60||Release>60||Start+Transition+Hold+Release>duration+1e-6)throw new FormatException("Direction cue exceeds recording.");
            foreach(var values in new[]{From,Pose})foreach(var p in values)if(string.IsNullOrEmpty(p.Key)||p.Key.Length>128||double.IsNaN(p.Value)||double.IsInfinity(p.Value)||p.Value< -1||p.Value>1)throw new FormatException("Invalid direction cue control.");
        }
    }
    /// <summary>Engine-independent version-one facial animation resource.</summary>
    public sealed class FacialAnimation
    {
        /// <summary>Initializes a 60 FPS lip-sync resource.</summary>
        public FacialAnimation() { DirectionCues=new List<FacialDirectionCue>(); GenerationSettings=new CurveGenerationSettings(); GenerationInterpolation=FacialInterpolation.Linear; Format = "olip"; Version = 1; DialogueId = ""; FramesPerSecond = 60; Curves = new List<FacialCurve>(); }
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
        /// <summary>Interpolation selected when automatic source keys were generated.</summary>
        public FacialInterpolation GenerationInterpolation { get; set; }
        /// <summary>Settings used to fit generated source curves.</summary>
        public CurveGenerationSettings GenerationSettings { get; set; }
        /// <summary>Independent facial channels.</summary>
        public List<FacialCurve> Curves { get; set; }
        /// <summary>Optional original generated direction cues; empty for legacy recordings.</summary>
        public List<FacialDirectionCue> DirectionCues {get;set;}
        /// <summary>Returns a channel value, or neutral when absent.</summary>
        public double Evaluate(string channel, double seconds) { foreach (var curve in Curves) if (curve.Channel == channel) return curve.Evaluate(seconds); return 0; }
        /// <summary>Checks envelope, channel uniqueness, key ordering, finite ranges and interpolation.</summary>
        public void Validate()
        {
            Guid id;
            if ((Format != "olip" && Format != "ofac") || Version != 1 || DialogueId == null || (DialogueId.Length != 0 && !Guid.TryParse(DialogueId, out id)) || !Finite(Duration) || Duration < 0 || Duration > 86400 || Curves == null || Curves.Count > 256 || Array.IndexOf(new[] {24,25,30,48,50,60,120}, FramesPerSecond) < 0) throw new FormatException("Invalid facial animation envelope.");
            if(GenerationSettings==null)throw new FormatException("Missing generation settings."); GenerationSettings.Validate();
            if(DirectionCues==null||DirectionCues.Count>10000)throw new FormatException("Invalid direction cue collection.");
            foreach(var cue in DirectionCues){if(cue==null)throw new FormatException("Missing direction cue.");cue.Validate(Duration);}
            if (!Enum.IsDefined(typeof(FacialInterpolation),GenerationInterpolation) || ArticulationVersion < 0 || !Finite(AnticipationSeconds) || AnticipationSeconds < 0 || AnticipationSeconds > .2) throw new FormatException("Invalid articulation settings.");
            var channels = new HashSet<string>(StringComparer.Ordinal); long count = 0;
            foreach (var curve in Curves)
            {
                if (curve == null || String.IsNullOrEmpty(curve.Channel) || !channels.Add(curve.Channel) || curve.Keys == null) throw new FormatException("Invalid animation channel.");
                count += curve.Keys.Count; if (count > 2000000) throw new FormatException("Animation key limit exceeded."); double previous = -1;
                foreach (var key in curve.Keys)
                {
                    if (key == null || !Finite(key.Time) || key.Time < 0 || key.Time <= previous || key.Time > Duration || !Finite(key.Value) || key.Value < 0 || key.Value > 1 || !Finite(key.InTangent) || !Finite(key.OutTangent) || !Finite(key.InWeight) || !Finite(key.OutWeight) || key.InWeight<.001 || key.InWeight>1 || key.OutWeight<.001 || key.OutWeight>1 || !Enum.IsDefined(typeof(FacialInterpolation),key.Interpolation)) throw new FormatException("Invalid animation key.");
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
        public const int CurrentVersion = 4;
        /// <summary>Default preparation time in seconds; tune to the recording.</summary>
        public const double DefaultAnticipationSeconds = .08;
        private static readonly HashSet<string> VowelSymbols=new HashSet<string>(new[]{"AA","AE","AH","AO","AW","AY","EH","ER","EY","IH","IY","OW","OY","UH","UW","AX","AXR","IX","UX"},StringComparer.OrdinalIgnoreCase);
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
        { return GenerateEnvelopes(phonemes,fps,intensity,previous,profile,anticipationSeconds,new CurveGenerationSettings()); }
        private static FacialAnimation GenerateEnvelopes(PhonemeResource phonemes, int fps, double intensity, FacialAnimation previous, Visemes.VisemeProfile profile, double anticipationSeconds,CurveGenerationSettings settings)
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
            var vowelCurve=settings.Vowels.CreateCurve();var consonantCurve=settings.Consonants.CreateCurve();
            int count = phonemes.Items.Count;
            var envelopes=new FacialCurve[count];for(int i=0;i<count;++i)envelopes[i]=IsVowel(phonemes.Items[i].Symbol)?vowelCurve:consonantCurve;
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
                    var envelope=envelopes[i];
                    double attack = lead > 0 ? envelope.Evaluate((time-phone.Start+lead)/(lead*.75)) : (time >= phone.Start ? 1 : 0);
                    double release = envelope.Evaluate((phone.End+.04-time)/.06), weight = Math.Min(attack, release);
                    totalWeight += weight;
                    for (int c = 0; c < channels.Length; ++c) values[c] += profile.Weight(phone.Symbol, channels[c]) * weight;
                    double gateAttack = anticipationSeconds > 0 ? envelope.Evaluate((time-starts[i]+anticipationSeconds)/(anticipationSeconds*.75)) : (time >= starts[i] ? 1 : 0);
                    speechGate = Math.Max(speechGate, Math.Min(gateAttack, envelope.Evaluate((ends[i]-time)/.04)));
                    // Prepare contact before acoustic onset and retain it throughout the consonant.
                    // Do not force an upcoming contact more than halfway through a short preceding phone.
                    double contact = attack * (time < phone.End ? 1 : envelope.Evaluate((phone.End+.025-time)/.025));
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
            if(previous!=null)foreach(var cue in previous.DirectionCues)if(cue.Start+cue.Transition+cue.Hold+cue.Release<=result.Duration+1e-6)result.DirectionCues.Add(cue.Copy());
            result.Validate(); return result;
        }
        /// <summary>Generates source curves using the selected interpolation before rig baking; manual and locked tracks survive.</summary>
        public static FacialAnimation Generate(PhonemeResource phonemes,int fps,double intensity,FacialAnimation previous,double anticipationSeconds,FacialInterpolation interpolation)
        {
            return Generate(phonemes,fps,intensity,previous,anticipationSeconds,interpolation,new CurveGenerationSettings());
        }
        /// <summary>Generates with editable fitting and Bezier settings; preserves manual and locked tracks.</summary>
        public static FacialAnimation Generate(PhonemeResource phonemes,int fps,double intensity,FacialAnimation previous,double anticipationSeconds,FacialInterpolation interpolation,CurveGenerationSettings settings)
        {
            if(settings==null)throw new ArgumentNullException("settings");settings.Validate();
            if(!Enum.IsDefined(typeof(FacialInterpolation),interpolation))throw new ArgumentOutOfRangeException("interpolation");
            var result=GenerateEnvelopes(phonemes,fps,intensity,previous,Visemes.VisemeProfile.CreateEnglish(),anticipationSeconds,settings);result.GenerationInterpolation=interpolation;result.GenerationSettings=settings.Copy();
            foreach(var curve in result.Curves)if(!curve.Manual&&!curve.Locked)ConfigureCurve(curve,interpolation,settings);
            result.Validate();return result;
        }
        /// <summary>Fits source anchors and configures outgoing segments; shared by preview and generation.</summary>
        public static void ConfigureCurve(FacialCurve curve,FacialInterpolation interpolation,CurveGenerationSettings settings)
        {
            settings.Validate();if(!Enum.IsDefined(typeof(FacialInterpolation),interpolation))throw new ArgumentOutOfRangeException("interpolation");
            if(curve.Locked||curve.Manual)return;
            ReduceSourceKeys(curve,settings.ReductionTolerance);
            for(int i=0;i<curve.Keys.Count;++i)curve.SetInterpolation(i,interpolation);
            if(interpolation==FacialInterpolation.Bezier&&settings.CustomBezier)
                for(int i=0;i+1<curve.Keys.Count;++i)
                {
                    var a=curve.Keys[i];var b=curve.Keys[i+1];double slope=(b.Value-a.Value)/(b.Time-a.Time);
                    a.OutWeight=settings.OutWeight;b.InWeight=settings.InWeight;
                    a.OutTangent=slope*settings.OutSlope;b.InTangent=slope*settings.InSlope;
                }
        }
        private static bool Speech(string symbol) { return symbol != "SIL" && symbol != "UNK"; }
        /// <summary>ARPABET vowels, including optional stress suffixes.</summary>
        public static bool IsVowel(string symbol) { return symbol!=null&&VowelSymbols.Contains(symbol.TrimEnd('0','1','2')); }
        // Fit editable source anchors before choosing interpolation and baking the rig.
        // Retain every plateau boundary and reversal so silence/contact endpoints cannot drift.
        // Linear reduction error is at most 0.25% of the normalized control range.
        private static void ReduceSourceKeys(FacialCurve curve,double tolerance)
        {
            var keys=curve.Keys;if(keys.Count<3||tolerance==0)return;var keep=new bool[keys.Count];keep[0]=keep[keys.Count-1]=true;
            for(int i=1;i+1<keys.Count;++i)if((keys[i].Value-keys[i-1].Value)*(keys[i+1].Value-keys[i].Value)<=0)keep[i]=true;
            var pending=new Stack<int[]>();int first=0;
            for(int i=1;i<keys.Count;++i)if(keep[i]){pending.Push(new[]{first,i});first=i;}
            while(pending.Count>0)
            {
                var range=pending.Pop();int a=range[0],b=range[1],split=-1;double error=tolerance;
                for(int i=a+1;i<b;++i){double t=(keys[i].Time-keys[a].Time)/(keys[b].Time-keys[a].Time);double delta=Math.Abs(keys[i].Value-(keys[a].Value+(keys[b].Value-keys[a].Value)*t));if(delta>error){error=delta;split=i;}}
                if(split>=0){keep[split]=true;pending.Push(new[]{a,split});pending.Push(new[]{split,b});}
            }
            var result=new List<FacialKey>();for(int i=0;i<keys.Count;++i)if(keep[i])result.Add(keys[i]);curve.Keys=result;
        }
        /// <summary>Copies a curve for isolated worker sampling and compact editor history.</summary>
        public static FacialCurve Copy(FacialCurve source)
        {
            var result = new FacialCurve { Channel = source.Channel, Locked = source.Locked, Manual = source.Manual, Visible = source.Visible, RigBaked = source.RigBaked };
            foreach (var key in source.Keys) result.Keys.Add(new FacialKey { Time = key.Time, Value = key.Value, Interpolation = key.Interpolation, InTangent = key.InTangent, OutTangent = key.OutTangent, InWeight=key.InWeight, OutWeight=key.OutWeight }); return result;
        }
    }
}
