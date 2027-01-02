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
        /// <summary>Recorded by Auto Key. Absent on legacy and explicitly inserted keys.</summary>
        public bool AutoKeyed { get; set; }
        /// <summary>Interior sample from a reusable transition. Replaced when refitting generated tracks.</summary>
        public bool TransitionPoint { get; set; }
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
        /// <summary>Optional interior points in normalized time. Endpoints remain implicit.</summary>
        public List<FacialKey> Points { get; set; }
        /// <summary>Whether the Bezier handles were authored explicitly.</summary>
        public bool CustomBezier { get; set; }
        internal static List<FacialKey> CopyPoints(List<FacialKey> points)
        {
            return points==null ? null : FacialAnimationGenerator.Copy(new FacialCurve{Keys=points}).Keys;
        }
        internal static bool SamePoints(List<FacialKey> a,List<FacialKey> b)
        {
            if((a==null?0:a.Count)!=(b==null?0:b.Count))return false;
            if(a!=null)for(int i=0;i<a.Count;i++){
                var x=a[i];var y=b[i];
                if(x.Time!=y.Time||x.Value!=y.Value||x.InWeight!=y.InWeight||x.OutWeight!=y.OutWeight||
                    x.InTangent!=y.InTangent||x.OutTangent!=y.OutTangent)return false;
            }
            return true;
        }
        internal static void ValidatePoints(List<FacialKey> points)
        {
            if(points==null)return;
            if(points.Count>32)throw new FormatException("A transition supports up to 32 interior points.");
            double last=0;
            foreach(var p in points){
                if(p==null||!(p.Time>=last+.0001&&p.Time<=.9999&&p.Value>=0&&p.Value<=1&&
                    p.InWeight>=.001&&p.InWeight<=1&&p.OutWeight>=.001&&p.OutWeight<=1&&
                    Math.Abs(p.InTangent)<=1000&&Math.Abs(p.OutTangent)<=1000))
                    throw new FormatException("Invalid transition point or handle.");
                last=p.Time;
            }
        }
        /// <summary>Independent settings for history and worker snapshots.</summary>
        public SpeechCurveSettings Copy() { var s=(SpeechCurveSettings)MemberwiseClone();s.Points=CopyPoints(Points);return s; }
        /// <summary>Compares the complete envelope.</summary>
        public bool Matches(SpeechCurveSettings other) { return other!=null&&Mode==other.Mode&&InWeight==other.InWeight&&OutWeight==other.OutWeight&&InSlope==other.InSlope&&OutSlope==other.OutSlope&&CustomBezier==other.CustomBezier&&SamePoints(Points,other.Points); }
        /// <summary>Reject invalid persisted interpolation and handles.</summary>
        public void Validate()
        {
            ValidatePoints(Points);
            if(!Enum.IsDefined(typeof(FacialInterpolation),Mode))throw new FormatException("Invalid speech curve interpolation.");
            foreach(double v in new[]{InWeight,OutWeight,InSlope,OutSlope})if(double.IsNaN(v)||double.IsInfinity(v))throw new FormatException("Speech curve handles must be finite.");
            if(InWeight<.001||InWeight>1||OutWeight<.001||OutWeight>1||InSlope<0||InSlope>3||OutSlope<0||OutSlope>3)throw new FormatException("Speech curve handles are out of range.");
        }
        /// <summary>Builds the exact normalized segment used for both the graph and sampled articulation.</summary>
        public FacialCurve CreateCurve()
        {
            Validate();var curve=new FacialCurve();
            curve.Keys.Add(new FacialKey{Time=0,Value=0,Interpolation=Mode,OutWeight=OutWeight,OutTangent=OutSlope});
            if(Mode==FacialInterpolation.Bezier&&Points!=null)
                foreach(var p in CopyPoints(Points)){p.Interpolation=Mode;curve.Keys.Add(p);}
            curve.Keys.Add(new FacialKey{Time=1,Value=1,InWeight=InWeight,InTangent=InSlope});return curve;
        }
    }
    /// <summary>Source fitting and normalized Bezier handles used before rig baking.</summary>
    public sealed class CurveGenerationSettings
    {
        /// <summary>Compatible defaults for existing projects.</summary>
        public CurveGenerationSettings() { ReductionTolerance=.0025; InWeight=OutWeight=1.0/3; InSlope=OutSlope=0; Vowels=new SpeechCurveSettings();Consonants=new SpeechCurveSettings(); }
        /// <summary>Opt into engine smoothstep in place of the selected envelope on vowel-led phrase entries.</summary>
        public bool SmoothVowelEntry { get; set; }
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
        /// <summary>Normalized interior points in the custom source transition.</summary>
        public List<FacialKey> Points { get; set; }
        /// <summary>Separate editable source shape from fitting and phoneme controls.</summary>
        public SpeechCurveSettings Transition(FacialInterpolation mode)
        {
            return new SpeechCurveSettings{Mode=mode,CustomBezier=CustomBezier,InWeight=InWeight,OutWeight=OutWeight,
                InSlope=InSlope,OutSlope=OutSlope,Points=SpeechCurveSettings.CopyPoints(Points)};
        }
        /// <summary>Apply an edited shape without changing unrelated speech settings.</summary>
        public void SetTransition(SpeechCurveSettings shape)
        {
            shape.Validate();CustomBezier=shape.CustomBezier;InWeight=shape.InWeight;OutWeight=shape.OutWeight;
            InSlope=shape.InSlope;OutSlope=shape.OutSlope;Points=SpeechCurveSettings.CopyPoints(shape.Points);
        }
        /// <summary>Independent editable settings.</summary>
        public CurveGenerationSettings Copy() { var copy=(CurveGenerationSettings)MemberwiseClone();copy.Points=SpeechCurveSettings.CopyPoints(Points);copy.Vowels=Vowels.Copy();copy.Consonants=Consonants.Copy();return copy; }
        /// <summary>Whether these settings produce the same source fit.</summary>
        public bool Matches(CurveGenerationSettings other)
        {
            if(other==null)other=new CurveGenerationSettings();
            return SmoothVowelEntry==other.SmoothVowelEntry && ReductionTolerance==other.ReductionTolerance && InWeight==other.InWeight && OutWeight==other.OutWeight && InSlope==other.InSlope && OutSlope==other.OutSlope && CustomBezier==other.CustomBezier && SpeechCurveSettings.SamePoints(Points,other.Points) && Vowels.Matches(other.Vowels) && Consonants.Matches(other.Consonants);
        }
        /// <summary>Reject corrupt or non-finite persisted settings.</summary>
        public void Validate()
        {
            SpeechCurveSettings.ValidatePoints(Points);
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
        public const int CurrentVersion = 24;
        /// <summary>Default preparation time in seconds; tune to the recording.</summary>
        public const double DefaultAnticipationSeconds = .08;
        private static readonly HashSet<string> VowelSymbols=new HashSet<string>(new[]{"AA","AE","AH","AO","AW","AY","EH","ER","EY","IH","IY","OW","OY","UH","UW","AX","AXR","IX","UX"},StringComparer.OrdinalIgnoreCase);
        /// <summary>Samples anticipatory viseme envelopes. Preserves manually edited or locked previous channels.</summary>
        public static FacialAnimation Generate(PhonemeResource phonemes, int fps, double intensity, FacialAnimation previous)
        { return Generate(phonemes, fps, intensity, previous, DefaultAnticipationSeconds); }
        /// <summary>Generates articulation with a caller-supplied validated viseme profile.</summary>
        public static FacialAnimation Generate(PhonemeResource phonemes, int fps, double intensity, FacialAnimation previous, Visemes.VisemeProfile profile)
        { return Generate(phonemes, fps, intensity, previous, profile, DefaultAnticipationSeconds); }
        /// <summary>Generates editable articulation with preparation in seconds (zero to 0.2). Audio and phoneme timestamps are unchanged.</summary>
        public static FacialAnimation Generate(PhonemeResource phonemes, int fps, double intensity, FacialAnimation previous, double anticipationSeconds)
        { return GenerateEnvelopes(phonemes,fps,intensity,previous,Visemes.VisemeProfile.CreateEnglish(),anticipationSeconds,new CurveGenerationSettings(),true); }
        /// <summary>Generates articulation using a custom profile and configurable preparation duration.</summary>
        public static FacialAnimation Generate(PhonemeResource phonemes, int fps, double intensity, FacialAnimation previous, Visemes.VisemeProfile profile, double anticipationSeconds)
        { return GenerateEnvelopes(phonemes,fps,intensity,previous,profile,anticipationSeconds,new CurveGenerationSettings()); }
        // Only the bundled English generator infers a second target. Caller-supplied
        // profiles own their mappings, including any explicit stressed vowels.
        private static string GlideTarget(string symbol)
        {
            switch(symbol) {
                case "AY": case "OY": return "IH";
                case "EY": return "IY";
                case "AW": case "OW": return "UW";
                default: return null;
            }
        }
        private static double Ease(double phase)
        {
            double t=FacialCurve.Clamp(phase);
            return t*t*(3-2*t);
        }
        private const int UpperRoll=8, LowerRoll=9, TipUp=15, TongueDown=16, TongueOut=17;
        private const int UpperTeethDown=18, LowerRollOut=19, TongueNarrow=20;
        private const int LowerLipUp=21, CornerNarrow=22, TongueThin=23, LowerLipPush=24;
        // The breath and hum share a single opening. Move the tip inside
        // the mouth, then draw it back before the lips press together.
        private static void ShapeHmph(TimedPhoneme breath,TimedPhoneme hum,double time,double lead,double intensity,double[] values,ref double speechGate)
        {
            double prepare=Math.Min(lead,.075);
            double peak=breath.Start+.42*(breath.End-breath.Start);
            double inhale=Ease((time-breath.Start+prepare)/(peak-breath.Start+prepare));
            double opening=inhale*Ease((hum.Start-time)/(hum.Start-peak));
            double lift=inhale*Ease((hum.Start-time)/(hum.Start-peak+.015));
            double pressure=Ease((time-peak)/(hum.Start-peak+.022))*Ease((hum.End+.115-time)/.135);
            double breathWeight=opening*intensity,pressWeight=pressure*intensity;
            speechGate=Math.Max(speechGate,opening);
            values[0]=Math.Max(values[0],.26*breathWeight);
            values[1]=Math.Min(values[1],1-.96*breathWeight);
            values[2]=Math.Max(values[2],.22*breathWeight);
            values[7]=Math.Max(values[7],.16*breathWeight);
            values[4]=Math.Max(values[4],.085*lift*intensity);
            values[TipUp]=Math.Max(values[TipUp],.32*lift*intensity);
            values[10]=Math.Max(values[10],.60*pressWeight);
            values[LowerLipUp]=Math.Max(values[LowerLipUp],.17*pressWeight);
            values[LowerLipPush]=Math.Max(values[LowerLipPush],.18*pressWeight);
            values[CornerNarrow]=Math.Max(values[CornerNarrow],.16*pressWeight);
        }
        // The lips part rapidly, then stay slightly parted as the intake
        // fades. Yield to an approaching vowel without an intervening seal.
        private static void ShapeGasp(TimedPhoneme gasp,double time,double lead,double intensity,double[] values,ref double speechGate)
        {
            double prepare=Math.Min(.075,lead);
            double peak=gasp.Start+Math.Min(.075,(gasp.End-gasp.Start)*.30);
            double rise=Ease((time-gasp.Start+prepare)/(peak-gasp.Start+prepare));
            double settle=Ease((time-peak)/(gasp.End-peak));
            double tail=Ease((gasp.End+.22-time)/.22);
            double weight=rise*tail*(1-speechGate);
            if(weight<=0)return;
            double strength=weight*intensity;
            values[0]+=(.46-.23*settle)*strength;
            values[1]=Math.Max(0,values[1]-(.98-.20*settle)*strength);
            values[2]+=(.24-.15*settle)*strength;
            values[6]+=.13*strength;
            values[7]+=.20*strength;
            values[4]+=.055*strength;
            values[TipUp]+=.075*strength;
            values[LowerRollOut]+=.08*strength;
            speechGate+=weight;
        }
        private static bool Labiodental(string symbol) { return symbol=="F" || symbol=="V"; }
        private static bool Bilabial(string symbol) { return symbol=="M" || symbol=="P" || symbol=="B"; }
        private static bool Interdental(string symbol) { return symbol=="TH" || symbol=="DH"; }
        // Keep the tip visible during TH/DH, then let the next vowel take over.
        // A following stop needs the tip back behind the teeth more quickly.
        private static double InterdentalGesture(TimedPhoneme phone,TimedPhoneme next,double time,double lead,double sustained,bool shortVowelStop,bool frontVowel)
        {
            bool connected=next!=null && next.Start-phone.End<.001;
            bool vowel=connected && IsVowel(next.Symbol);
            double intoNext=connected ? Math.Min(vowel ? .055 : .022,(next.End-next.Start)*(vowel ? .90 : .60)) : 0;
            double early=Math.Min(vowel ? .012 : .018,(phone.End-phone.Start)*.25);
            if(connected && Interdental(next.Symbol))early=0;
            // A sustained final TH has time to withdraw before the next stop.
            early+=(.095-early)*sustained;
            intoNext*=1-sustained;
            // Finish advancing just inside the consonant, even when preparation
            // is shortened by a preceding phone. Keep a plateau on short DH.
            double settle=Math.Min(.016,(phone.End-phone.Start)*.35);
            if(frontVowel && vowel) {
                early=Math.Min(.040,(phone.End-phone.Start)*.32);
                intoNext=Math.Min(.055,(next.End-next.Start)*.65);
            }
            if(shortVowelStop) {
                // Give the tip time to withdraw before a second tongue contact.
                settle=Math.Min(.010,(phone.End-phone.Start)*.25);
                early=Math.Min(.023,(phone.End-phone.Start)*.48);
                intoNext=Math.Min(.063,(next.End-next.Start)*.90);
            }
            return Gesture(time-phone.Start-settle,phone.End-time-early,
                Math.Min(lead,shortVowelStop ? .105 : .075)+settle,early+intoNext);
        }
        // The tongue rises through the preceding vowel, settles behind the
        // incisors and starts down before the following vowel takes over.
        private static double LateralGesture(TimedPhoneme phone,TimedPhoneme next,double time,double lead,string previous)
        {
            double duration=phone.End-phone.Start;
            bool connected=next!=null && next.Start-phone.End<.001 && Speech(next.Symbol);
            bool vowel=connected && IsVowel(next.Symbol);
            double settle=Math.Min(.030,duration*.34);
            // Withdraw the dental tip before lifting behind the incisors.
            // A short L still needs a ramp after TH clearance lets go.
            if(Interdental(previous)) {
                lead=Math.Min(lead,.010);
                settle=Math.Min(.055,duration*.74);
            }
            if(Labiodental(previous))settle=Math.Min(.046,duration*.58);
            double early=Math.Min(vowel ? .032 : .050,duration*.35);
            double tail=connected ? Math.Min(vowel ? .080 : .024,next.End-next.Start) : 0;
            // Clear the tongue progressively before the lower lip meets the
            // teeth. A short L cannot wait for the full F/V lip contact.
            if(connected && Labiodental(next.Symbol))early=Math.Min(.052,duration*.62);
            return Gesture(time-phone.Start-settle,phone.End-time-early,lead+settle,early+tail);
        }
        // Sustain the vowel through the R in EH-R-Z/S ("dares"). Either
        // phone can drive this envelope, even with preparation disabled.
        private static double RhoticOpening(List<TimedPhoneme> items,string[] symbols,int index,double time)
        {
            if(index<0 || index+2>=items.Count || symbols[index]!="EH" || symbols[index+1]!="R"
                || (symbols[index+2]!="Z" && symbols[index+2]!="S"))return 0;
            var vowel=items[index];var r=items[index+1];var hiss=items[index+2];
            if(vowel.Word!=r.Word || r.Word!=hiss.Word || r.Start-vowel.End>=.001 || hiss.Start-r.End>=.001)return 0;
            double rise=Math.Min(.085,vowel.End-vowel.Start);
            double early=Math.Min(.060,(r.End-r.Start)*.4);
            double tail=Math.Min(.035,(hiss.End-hiss.Start)*.45);
            return Gesture(time-vowel.Start-rise,r.End-time-early,rise,early+tail);
        }
        private static bool Joined(List<TimedPhoneme> phones,int i)
        {
            return i>=0 && i+1<phones.Count && phones[i].Word==phones[i+1].Word
                && phones[i+1].Start-phones[i].End<.001;
        }

        private static void LiftLowerRim(double[] values,double strength,double amount)
        {
            values[LowerLipUp]+=(.18*strength-values[LowerLipUp])*amount;
            values[LowerRollOut]+=(.05*strength-values[LowerRollOut])*amount;
            values[7]+=(.055*strength-values[7])*amount;
        }

        // Shape connected sounds before the contact and clearance constraints.
        // The active phone selects the gesture even with speech lead disabled.
        private static void ShapeSyllable(List<TimedPhoneme> phones,string[] symbols,int i,double time,
            double lead,double strength,double[] values,double[] rounded)
        {
            string symbol=symbols[i];
            int vowel=symbol=="N" ? i-1 : i;
            if(Joined(phones,vowel) && (symbols[vowel]=="IH" || symbols[vowel]=="IX") && symbols[vowel+1]=="N") {
                var start=phones[vowel];var nasal=phones[vowel+1];
                double duration=start.End-start.Start;
                double through=Math.Min(.065,(nasal.End-nasal.Start)*.75);
                double peak=start.Start+Math.Min(.040,duration*.60);
                double spread=Gesture(time-peak,start.End-time,peak-start.Start,through);
                values[0]+=(.31*strength-values[0])*spread;
                values[3]+=(.36*strength-values[3])*spread;
                LiftLowerRim(values,strength,spread);
                // Let the tongue rise during the front vowel while the lips stay wide.
                double early=Math.Min(lead,duration*.75);
                double lift=Ease((time-nasal.Start+early)/(early+through*.55));
                double tip=.10+.55*lift;
                // The short IH between two nasals only needs a dip. Start
                // from the previous contact instead of snapping to a low tip.
                if(vowel>0 && symbols[vowel-1]=="N" && start.Start-phones[vowel-1].End<.001)
                    tip+=(.65-tip)*(1-Ease((time-start.Start)/.055));
                double influence=Ease((time-start.Start)/(duration*.25))*Ease((nasal.End-time)/through);
                values[TipUp]+=(tip*strength-values[TipUp])*influence;
            }

            // T and R leave room for the lips to round ahead of UW. Let the
            // tip release independently rather than holding T through the R.
            int t=symbol=="T" ? i : symbol=="R" ? i-1 : symbol=="UW" ? i-2 : symbol=="D" ? i-3 : -1;
            if(Joined(phones,t) && Joined(phones,t+1) && symbols[t]=="T" && symbols[t+1]=="R" && symbols[t+2]=="UW") {
                var stop=phones[t];var r=phones[t+1];var u=phones[t+2];
                bool beforeD=Joined(phones,t+2) && symbols[t+3]=="D";
                if(i<=t+2 || beforeD) {
                    double prepare=Math.Min(lead,Math.Min(.135,u.Start-stop.Start));
                    double onset=u.Start-prepare;
                    double length=u.End-u.Start;
                    double rise=prepare+Math.Min(.030,length*.25);
                    double release=beforeD ? Math.Min(.040,(phones[t+3].End-phones[t+3].Start)*.8) : 0;
                    double early=Math.Min(lead,Math.Min(.055,length*.45));
                    double fade=beforeD ? early+release : length*.40;
                    double mix=Ease((time-onset)/rise);
                    if(beforeD)mix*=Ease((u.End+release-time)/fade);
                    double shape=Ease((time-onset)/(rise*.5))*Ease((u.End+release-time)/(beforeD ? release : fade));
                    // Follow one continuous arc across the overlapping consonants
                    // and vowel instead of averaging three competing lip targets.
                    values[0]+=(strength*(.245-.025*mix)-values[0])*shape;
                    foreach(int c in RoundedChannels) {
                        // A little residual rounding carries into the D.
                        double target=rounded[c]*mix;
                        if(c==2 && beforeD)target+=.12*(1-mix)*Ease((time-u.Start)/(length*.5));
                        values[c]+=(strength*target-values[c])*shape;
                    }
                    double lower=Math.Min(lead,Math.Min(.045,(stop.End-stop.Start)*.5));
                    double relax=Ease((time-r.Start+lower)/(lower+(r.End-r.Start)));
                    double tip=.65-.62*relax;
                    double handoff=Ease((time-stop.Start)/Math.Min(.060,stop.End-stop.Start));
                    if(beforeD) {
                        double lift=Ease((time-u.End+early)/(early+release*.45));
                        tip+=(.65-tip)*lift;
                        handoff*=Ease((u.End+release-time)/(release*.5));
                    } else handoff*=Ease((u.End-time)/fade);
                    values[TipUp]+=(strength*tip-values[TipUp])*handoff;
                }
            }

            // A long D-ER has its own vowel opening after the tongue releases.
            // Short unstressed endings keep the profile's reduced vowel.
            if((symbol=="ER" || symbol=="AXR") && Joined(phones,i-1) && symbols[i-1]=="D") {
                var er=phones[i];
                double length=er.End-er.Start;
                double phase=(time-er.Start)/length;
                double weight=Ease((length-.095)/.120)*Ease((er.End-time)/Math.Min(.080,length*.35));
                double opening=Ease((time-er.Start)/Math.Min(.105,length*.42));
                double relax=Ease((phase-.40)/.52);
                values[0]+=(strength*(.25+opening*(.185-.145*relax))-values[0])*weight;
                values[2]+=(strength*(.14+.095*opening-.095*relax)-values[2])*weight;
                values[3]+=(strength*(.05+.085*opening)-values[3])*weight;
                LiftLowerRim(values,strength,weight*opening);
                double drop=Ease((time-er.Start)/Math.Min(.085,length*.42));
                values[TipUp]+=(strength*(.65-.49*drop)-values[TipUp])*weight;
            }
        }
        private static readonly int[] RoundedChannels={2,11,14,LowerLipUp,CornerNarrow,LowerRollOut};

        // Keep a slight opening across a short pause before TH or DH.
        // Only the normal dental gesture may move the tip past the teeth.
        private static void RhoticPause(TimedPhoneme vowel,TimedPhoneme dental,double time,double lead,
            double intensity,double[] values,ref double speechGate)
        {
            double gap=dental.Start-vowel.End;
            if(gap<=0 || gap>=.275 || lead<=0)return;
            double release=Math.Min(.115,(vowel.End-vowel.Start)*.40);
            double elapsed=time-vowel.End+release;
            double remaining=dental.Start-time;
            if(elapsed<=0 || remaining<=0)return;
            double amount=Ease(gap/.070)*Ease((.275-gap)/.075)*Ease(lead/.080)
                *Ease(elapsed/(release*.25))*Ease(remaining/.040);
            double relax=Ease(elapsed/(release+Math.Min(.045,gap*.25)));
            double window=Math.Min(lead,Math.Min(.145,gap));
            double prepare=Ease((window-remaining)/(window*.65));
            double flatten=Ease((window-remaining)/(window*.74));
            double open=.33-.225*relax*(1-prepare);
            double closure=.44*relax*(1-prepare);
            double lift=.16-.070*relax*(1-prepare);
            values[0]+=(open*intensity-values[0])*amount;
            values[1]+=(closure-values[1])*amount;
            values[2]+=(.16*(1-relax)*intensity-values[2])*amount;
            values[TipUp]+=(lift*intensity-values[TipUp])*amount;
            values[4]+=(lift*intensity-values[4])*amount;
            values[TongueThin]+=(flatten*intensity-values[TongueThin])*amount;
            values[TongueNarrow]+=(.38*flatten*intensity-values[TongueNarrow])*amount;
            speechGate=Math.Max(speechGate,amount*(1-closure));
        }

        private static bool DentalVowelStop(List<TimedPhoneme> phones,string[] symbols,int i)
        {
            return i>0 && Joined(phones,i-1) && Joined(phones,i) && Interdental(symbols[i-1])
                && IsVowel(symbols[i]) && symbols[i+1]=="T" && phones[i].End-phones[i].Start<.15;
        }

        // With a short vowel between DH and T the independent T gesture
        // otherwise peaks as soon as the dental clearance constraint lets go.
        private static void DentalToStop(List<TimedPhoneme> phones,string[] symbols,int active,
            double time,double lead,double strength,double[] values)
        {
            int i=symbols[active]=="T" ? active-1 : active;
            if(!DentalVowelStop(phones,symbols,i))return;
            var vowel=phones[i];var stop=phones[i+1];
            double length=vowel.End-vowel.Start;
            double settle=Math.Min(.042,(stop.End-stop.Start)*.4);
            double early=Math.Min(lead,Math.Min(.040,length*.55));
            double rise=Ease((time-stop.Start+early)/(early+settle));
            double weight=Ease((.15-length)/.055)*Ease((time-vowel.Start)/Math.Min(.030,length*.5))
                *Ease((stop.Start+2*settle-time)/settle);
            double tip=.16+.49*rise;
            double opening=.245+.114*(1-rise);
            values[0]+=(opening*strength-values[0])*weight;
            values[TongueNarrow]=Math.Max(values[TongueNarrow],.20*strength*weight);
            values[TipUp]+=(tip*strength-values[TipUp])*weight;
            values[4]+=(strength*(.09+.035*rise)-values[4])*weight;
            values[TongueDown]*=1-weight;
            values[TongueThin]=Math.Max(values[TongueThin],(.99-.67*rise)*strength*weight);
        }

        // T and D share the same contact across a word boundary. Release
        // the tip progressively as the jaw opens into the following EH.
        private static void ReleaseStopPair(List<TimedPhoneme> phones,string[] symbols,int active,
            double time,double lead,double strength,double[] values)
        {
            int i=symbols[active]=="EH" ? active-1 : active;
            if(i<1 || symbols[i-1]!="T" || symbols[i]!="D" || !Joined(phones,i)
                || symbols[i+1]!="EH" || phones[i].Start-phones[i-1].End>=.001)return;
            var stop=phones[i];var vowel=phones[i+1];
            double early=Math.Min(lead,Math.Min(.035,(stop.End-stop.Start)*.55));
            double tail=Math.Min(.085,(vowel.End-vowel.Start)*.60);
            double weight=Ease((time-stop.Start)/Math.Min(.025,(stop.End-stop.Start)*.40))
                *Ease((vowel.Start+tail-time)/(tail*.35));
            double drop=Ease((time-vowel.Start+early*.35)/(tail+early*.35));
            double open=Ease((time-vowel.Start+early)/(tail+early));
            values[TipUp]+=(strength*.65*(1-drop)-values[TipUp])*weight;
            values[0]+=(strength*(.245+.26*open)-values[0])*weight;
        }

        // A short acoustic gap need not create a visible lip seal. Carry
        // the last consonant into the opening vowel without moving its onset.
        private static void VowelEntry(TimedPhoneme consonant,TimedPhoneme vowel,bool hiss,
            double time,double lead,double intensity,double[] values,ref double speechGate)
        {
            double gap=vowel.Start-consonant.End;
            if(gap<.001 || gap>=.155 || lead<=0)return;
            double length=Math.Min(lead,Math.Min(.125,gap+(consonant.End-consonant.Start)*.55));
            double elapsed=time-vowel.Start+length;
            if(elapsed<=0)return;
            double weight=Ease(gap/.05)*Ease((.155-gap)/.055)*Ease(lead/.070)*Ease(elapsed/(length*.22));
            double open=Ease(elapsed/length);
            double lower=Ease(elapsed/(length*.92));
            double jaw=hiss ? .17+.29*open : .245+.185*open;
            double tip=hiss ? .14*(1-lower) : .65-.59*lower;
            double body=hiss ? .09-.04*lower : .125-.225*lower;
            BlendOralPose(values,weight,intensity,jaw,tip,body,hiss ? .14+.20*open : .10-.04*open);
            values[1]*=1-weight;
            speechGate=Math.Max(speechGate,weight);
        }

        // For EH-N-T and AH/AE-N-D the tongue makes one continuous
        // contact behind the upper teeth. Firm it slightly at the stop.
        private static void NasalStop(List<TimedPhoneme> phones,string[] symbols,int active,
            double time,double lead,double strength,double[] values)
        {
            string current=symbols[active];
            int i=current=="N" ? active-1 : current=="T" || current=="D" ? active-2 :
                current=="ER" || current=="AXR" ? active-3 : active;
            if(i<0 || !Joined(phones,i) || !Joined(phones,i+1) || symbols[i+1]!="N")return;
            bool front=symbols[i]=="EH" && symbols[i+2]=="T";
            bool wide=symbols[i]=="AE";
            if(!front && (!(wide || symbols[i]=="AH") || symbols[i+2]!="D"))return;
            var vowel=phones[i];var nasal=phones[i+1];var stop=phones[i+2];
            double early=Math.Min(lead,Math.Min(.115,(vowel.End-vowel.Start)*.85));
            double settle=Math.Min(.030,(nasal.End-nasal.Start)*.43);
            double onset=nasal.Start-early;
            double attack=Ease((time-onset)/(early+settle));
            double weight=Ease((time-onset)/((early+settle)*.32));
            double firm=Ease((time-nasal.Start)/(stop.Start-nasal.Start));
            // Support the lower lip while the tongue moves behind the teeth.
            double rimRise=Math.Min(.09,(vowel.End-vowel.Start)*.5);
            double rimFall=Math.Min(.075,(stop.End-stop.Start)*.85);
            double rim=Ease((time-vowel.Start)/rimRise)*Ease((stop.End-time)/rimFall);
            // An earlier B may still be rolling inward. Blend the signed
            // curl so the two directions never pull against one another.
            rim*=(1-values[1])*(1-values[5])*(1-Ease(values[LowerRoll]/.12));
            if(rim>0) {
                LiftLowerRim(values,strength,rim);
                double curl=values[LowerRollOut]-values[LowerRoll];
                values[LowerRollOut]=Math.Max(0,curl);
                values[LowerRoll]=Math.Max(0,-curl);
            }
            double tip=(front ? 0 : wide ? .126 : .06)*(1-attack)+(.57+.08*firm)*attack;
            // A brief vowel between two ND contacts has less time for
            // the tongue to lower. Let the previous D finish releasing.
            if(Joined(phones,i-1) && symbols[i-1]=="D" && vowel.End-vowel.Start<.10) {
                double release=Ease((time-vowel.Start)/Math.Min(.05,vowel.End-vowel.Start));
                tip+=(.65-tip)*(1-release);
                weight*=release;
            }
            double jaw=(front ? .46 : wide ? .68 : .43)*(1-attack)+.245*attack;
            double body=(front ? .05 : wide ? -.21 : -.10)*(1-attack)+.125*attack;
            double stretch=(front ? .34 : wide ? .37 : .06)*(1-attack)+.10*attack;
            bool rhotic=Joined(phones,i+2) && (symbols[i+3]=="ER" || symbols[i+3]=="AXR");
            if(rhotic) {
                var er=phones[i+3];
                double tail=Math.Min(.078,(er.End-er.Start)*.88);
                double release=Math.Min(lead,Math.Min(.028,(stop.End-stop.Start)*.40));
                double drop=Ease((time-er.Start+release)/(release+tail));
                tip+=(.135-tip)*drop;
                jaw+=((front ? .29 : .27)-jaw)*drop;
                stretch+=(.03-stretch)*drop;
                weight*=Ease((er.Start+tail-time)/(tail*.42));
            } else {
                weight*=Ease((stop.End-time)/Math.Min(.065,(stop.End-stop.Start)*.8));
            }
            // On M-AE-N the seal is already releasing the jaw. Do not
            // compound that rise with the wide vowel's contact target.
            if(wide && Joined(phones,i-1) && symbols[i-1]=="M")
                jaw*=1-values[1];
            weight*=1-Math.Max(values[1],values[5]);
            BlendOralPose(values,weight,strength,jaw,tip,body,stretch);
            double support=(front ? attack : 1)*strength*weight;
            values[TongueThin]=Math.Max(values[TongueThin],.32*support);
            values[TongueNarrow]=Math.Max(values[TongueNarrow],.20*support);
        }

        private static void BlendOralPose(double[] values,double weight,double strength,double jaw,
            double tip,double body,double stretch)
        {
            values[0]+=(jaw*strength-values[0])*weight;
            values[TipUp]+=(tip*strength-values[TipUp])*weight;
            values[4]+=(Math.Max(0,body)*strength-values[4])*weight;
            values[TongueDown]+=(Math.Max(0,-body)*strength-values[TongueDown])*weight;
            values[3]+=(stretch*strength-values[3])*weight;
        }

        // S to T to AE, as in "stand". Establish the tip before opening
        // into the stressed vowel, then release it as the tongue body lowers.
        private static void OpenAfterST(List<TimedPhoneme> phones,string[] symbols,int active,
            double time,double lead,double strength,double[] values)
        {
            int i=symbols[active]=="S" ? active+1 : symbols[active]=="AE" ? active-1 : active;
            if(i<1 || !Joined(phones,i-1) || !Joined(phones,i) || symbols[i-1]!="S"
                || symbols[i]!="T" || symbols[i+1]!="AE")return;
            var stop=phones[i];var vowel=phones[i+1];
            double early=Math.Min(lead,Math.Min(.075,(stop.Start-phones[i-1].Start)*.55));
            double lift=Ease((time-stop.Start+early)/(early+(stop.End-stop.Start)*.32));
            double tail=Math.Min(.10,(vowel.End-vowel.Start)*.46);
            double release=Math.Min(lead,Math.Min(.03,(stop.End-stop.Start)*.43));
            double drop=Ease((time-vowel.Start+release)/(release+tail));
            double weight=Ease((time-stop.Start+early)/Math.Max(.015,early*.4))*Ease((vowel.Start+tail-time)/(tail*.3));
            double jaw=.10+.145*lift+.435*drop;
            double tip=.14+.51*lift-.524*drop;
            double body=.052+.073*lift-.335*drop;
            BlendOralPose(values,weight,strength,jaw,tip,body,.24-.14*lift+.27*drop);
        }

        // Allow a short vowel to remain visible. Finish sealing just inside
        // the consonant and release into the next sound without spanning it.
        private static double BilabialGesture(List<TimedPhoneme> phones,string[] symbols,int i,double time,
            double anticipation,double lead,out double pressure)
        {
            var phone=phones[i];
            bool nasal=symbols[i]=="M";
            double settle=0;
            if(i>0 && phone.Start-phones[i-1].End<.001 && Speech(symbols[i-1])) {
                var previous=phones[i-1];
                double available=previous.End-previous.Start;
                if(IsVowel(symbols[i-1])) {
                    // H shares the following vowel's lip shape, as in "him".
                    if(i>=2 && symbols[i-2]=="HH" && phones[i-2].Word==previous.Word && previous.Start-phones[i-2].End<.001)
                        available+=Math.Min(.035,phones[i-2].End-phones[i-2].Start);
                    else if(nasal && symbols[i-1]=="AH" && Joined(phones,i-2) && symbols[i-2]=="K")
                        available+=Math.Min(.030,phones[i-2].End-phones[i-2].Start);
                    else if(symbols[i]=="B" && symbols[i-1]=="AH" && i>=2 && symbols[i-2]=="Z" &&
                        previous.Start-phones[i-2].End<.001)available+=Math.Min(.024,phones[i-2].End-phones[i-2].Start);
                    else if(i>=2 && Bilabial(symbols[i-2]) && previous.Start-phones[i-2].End<.001)available*=.60;
                    else available*=.85;
                    lead=Math.Min(anticipation,available);
                }
                if(symbols[i]=="P" && symbols[i-1]=="S")lead=Math.Min(anticipation,available*.78);
                // Transfer the lower lip from the incisors to the upper lip.
                // Preserve the V before bringing both lips together on M.
                if(nasal && symbols[i-1]=="V")lead=Math.Min(anticipation,Math.Min(.075,available*.85));
                // The tongue can finish ND while the lips prepare the M.
                if((nasal || symbols[i]=="B") && symbols[i-1]=="D" && Joined(phones,i-2) && symbols[i-2]=="N")
                    lead=Math.Min(anticipation,Math.Min(.072,phone.Start-phones[i-2].Start));
                if(nasal && symbols[i-1]=="N" && Joined(phones,i-2) && symbols[i-2]=="AA")
                    lead=Math.Min(anticipation,Math.Min(.072,available+.028));
                // NG leaves the lips free to prepare a following stop.
                if(symbols[i]=="B" && symbols[i-1]=="NG")lead=Math.Min(anticipation,available);
                lead=Math.Min(lead,nasal ? .110 : .078);
                if(lead>0 && !Bilabial(symbols[i-1]) && !Labiodental(symbols[i-1]))
                    settle=Math.Min((phone.End-phone.Start)*.20,Math.Min(.020,Math.Max(0,.090-lead)));
            }
            double tail=nasal ? .074 : .058;
            double soften=0;
            if(i+1<phones.Count && phones[i+1].Start-phone.End<.001 && Speech(symbols[i+1])) {
                var next=phones[i+1];
                if(nasal && (symbols[i+1]=="K" || symbols[i+1]=="G"))tail=.090;
                if(symbols[i]=="B" && symbols[i+1]=="AE" && i>0 && symbols[i-1]=="NG" &&
                    phone.Start-phones[i-1].End<.001)tail=.078;
                if(symbols[i]=="P" && i+2<phones.Count && symbols[i+1]=="AH" && symbols[i+2]=="Z" && Joined(phones,i+1))
                    tail=Math.Min(.076,next.End-next.Start+.016);
                else tail=Math.Min(tail,(next.End-next.Start)*.90);
                // In B-IH-L and P-AH-L, share the release with the tongue
                // lift. A short R in P-R-AA can also borrow from the vowel.
                if(i+2<phones.Count && Joined(phones,i+1)) {
                    bool lateral=symbols[i+2]=="L" && ((symbols[i]=="B" && symbols[i+1]=="IH")
                        || (symbols[i]=="P" && symbols[i+1]=="AH"));
                    bool cluster=symbols[i]=="P" && symbols[i+1]=="R" && symbols[i+2]=="AA";
                    if(lateral || cluster)
                        tail=Math.Min(.065,next.End-next.Start+Math.Min(.024,(phones[i+2].End-phones[i+2].Start)*.3));
                    if(nasal && symbols[i+1]=="IH" && symbols[i+2]=="NG")
                        tail=Math.Min(.068,phones[i+2].Start-phone.End+(phones[i+2].End-phones[i+2].Start)*.35);
                    // P can release over the Y and into a short rounded UW.
                    if(symbols[i]=="P" && symbols[i+1]=="Y" && symbols[i+2]=="UW")
                        tail=Math.Min(.078,next.End-next.Start+(phones[i+2].End-phones[i+2].Start)*.45);
                }
                if(Interdental(symbols[i+1]) || Labiodental(symbols[i+1]))tail=Math.Min(tail,.045);
                if(i+2<phones.Count && Bilabial(symbols[i+2]) && phones[i+2].Start-next.End<.001)
                    tail=Math.Min(tail,(next.End-next.Start)*.55);
                if(!Bilabial(symbols[i+1]))soften=Math.Min(.036,(phone.End-phone.Start)*.25);
            }
            // Release some pressure before the lips physically separate.
            double elapsed=time-phone.Start-settle,remaining=phone.End-time;
            pressure=Gesture(elapsed,remaining-soften,lead+settle,tail+soften);
            return Gesture(elapsed,remaining,lead+settle,tail);
        }
        // Matching release and attack curves keep the two targets moving
        // through their boundary, even when a short vowel overlaps both.
        private struct Transition
        {
            public double Start, Duration;
            public bool CarryAcrossPause;
            public double Progress(double time) { return Ease((time-Start)/Duration); }
        }

        private static bool GradualTipLift(List<TimedPhoneme> phones,string[] symbols,int i)
        {
            if(i==0 || i+1>=phones.Count || phones[i].Start-phones[i-1].End>=.001 ||
                phones[i+1].Start-phones[i].End>=.001)return false;
            string previous=symbols[i-1],next=symbols[i+1];
            bool within=Joined(phones,i-1) && Joined(phones,i);
            switch(symbols[i]) {
                case "T":
                    return (within && previous=="AH" && next=="EH") ||
                        (within && previous=="UW" && next=="ER") ||
                        (previous=="K" && next=="R" && Joined(phones,i-1)) ||
                        (previous=="AW" && next=="AH" && Joined(phones,i-1)) ||
                        (previous=="NG" && (next=="IH" || next=="AH")) ||
                        (previous=="R" && next=="IH" && within) ||
                        (previous=="IH" && next=="W") ||
                        ((previous=="IY" || previous=="R") && next=="AH");
                case "N":
                    return (within && previous=="AA" && next=="T") ||
                        (previous=="AE" && next=="IH" && Joined(phones,i-1)) ||
                        (within && previous=="IH" && next=="T") ||
                        (previous=="AH" && next=="S" && Joined(phones,i-1)) ||
                        (previous=="IY" && next=="AW") ||
                        (previous=="EH" && Joined(phones,i-1) && Joined(phones,i-2) && symbols[i-2]=="DH");
                case "D": return (within && previous=="EH" && next=="IY") ||
                        (previous=="UW" && next=="AY" && Joined(phones,i));
                default: return false;
            }
        }

        private static void ConnectPhones(List<TimedPhoneme> phones,string[] symbols,double lead,
            Transition[] attack,Transition[] release,Transition[] rest)
        {
            if(lead<=0)return;
            int previous=-1;
            for(int i=0;i<phones.Count;++i) {
                if(symbols[i]=="SIL")continue;
                int j=previous;
                previous=i;
                if(j<0)continue;
                var left=phones[j];var right=phones[i];
                double gap=right.Start-left.End;
                bool joined=gap<.001 && left.Word==right.Word;
                double before,after;
                // Avoid an early W taking over the preceding IY. A brief
                // pause can be used for rounding but never span a long rest.
                if(symbols[j]=="IY" && symbols[i]=="W" && gap<.075) {
                    before=.058+gap;after=.022;
                } else if((symbols[j]=="AW" || symbols[j]=="AY") && symbols[i]=="EH" && gap>=.001 && gap<=.090 && lead>=gap+.015) {
                    // Keep the glide through the brief pause in "my Exile" or "now, Exile".
                    // Fade across the gap instead of closing between vowels.
                    before=gap+.015;after=.008;
                } else if(symbols[j]=="S" && symbols[i]=="AO" && gap>=.001 && gap<.090 && lead>=gap+.020) {
                    // Carry the sibilant's open air channel into the rounded
                    // vowel, including a brief word boundary such as S / Ordo.
                    before=gap+.020;after=.008;
                } else if(gap>=.001)continue;
                // Rounding can start as a preceding consonant releases.
                // Keep most of the F on the lower lip before rounding for W.
                else if(symbols[j]=="F" && symbols[i]=="W") {before=.040;after=.060;}
                else if(symbols[j]=="R" && symbols[i]=="W") {before=.044;after=.063;}
                else if(symbols[j]=="T" && symbols[i]=="W") {before=.048;after=.055;}
                else if(symbols[j]=="OW" && symbols[i]=="W") {before=.050;after=.042;}
                else if(symbols[j]=="AY" && symbols[i]=="W") {before=.050;after=.036;}
                else if(symbols[j]=="S" && symbols[i]=="W") {before=.047;after=.034;}
                else if(symbols[j]=="UW" && symbols[i]=="W") {before=.022;after=.046;}
                else if(symbols[j]=="S" && symbols[i]=="AA" && left.Word!=right.Word) {before=.048;after=.039;}
                else if(Labiodental(symbols[j]) && symbols[i]=="L") {before=.025;after=.042;}
                else if(symbols[j]=="V" && symbols[i]=="IH") {before=.018;after=.035;}
                else if(symbols[j]=="D" && symbols[i]=="AW" && j>0 &&
                    symbols[j-1]=="N" && Joined(phones,j-1)) {
                    // The ND contact separates two openings in "found out".
                    // Delay the new vowel until the tip starts to come down.
                    before=.019;after=.064;
                }
                else if(symbols[j]=="S" && symbols[i]=="AH" && j>0 && symbols[j-1]=="T" &&
                    Joined(phones,j-1) && left.Word!=right.Word) {before=.024;after=.041;}
                else if(symbols[j]=="ER" && symbols[i]=="S" && left.Word!=right.Word) {
                    before=.055;after=.065;
                } else if(symbols[i]=="W" && (symbols[j]=="D" || symbols[j]=="AH" || symbols[j]=="Z" || symbols[j]=="K")) {
                    before=.050;after=.046;
                } else if(symbols[j]=="IY" && symbols[i]=="AE" && Joined(phones,i) && symbols[i+1]=="M") {
                    // Lower the tongue continuously from the high vowel into AE before the seal.
                    before=.050;after=.030;
                } else if(symbols[j]=="Z" && symbols[i]=="HH" && Joined(phones,i) && symbols[i+1]=="UW") {
                    before=.045;after=.034;
                } else if(symbols[j]=="UW" && symbols[i]=="HH" && Joined(phones,i) && symbols[i+1]=="AE") {
                    before=.030;after=.050;
                } else if(!joined)continue;
                else if(symbols[j]=="V" && symbols[i]=="AY") {before=.022;after=.064;}
                else if(symbols[j]=="AY" && symbols[i]=="V" && Joined(phones,i) && symbols[i+1]=="D") {
                    before=.051;after=.022;
                }
                else if(symbols[j]=="F" && symbols[i]=="UH") {before=.020;after=.031;}
                else if(symbols[j]=="UW" && symbols[i]=="T" && Joined(phones,i) && symbols[i+1]=="ER") {
                    before=.027;after=.023;
                }
                else if(symbols[j]=="N" && symbols[i]=="AW") {before=.047;after=.054;}
                else if(symbols[j]=="Y" && symbols[i]=="AE") {before=.070;after=.048;}
                else if(symbols[j]=="F" && (symbols[i]=="AW" || symbols[i]=="AY")) {before=.017;after=.074;}
                else if(symbols[j]=="AY" && symbols[i]=="N" && Joined(phones,i) && symbols[i+1]=="D") {
                    before=.056;after=.026;
                }
                else if(symbols[j]=="IH" && symbols[i]=="V") {before=.046;after=.022;}
                else if(symbols[j]=="V" && (symbols[i]=="ER" || symbols[i]=="AH")) {before=.019;after=.036;}
                else if(symbols[j]=="AW" && (symbols[i]=="N" || symbols[i]=="T")) {
                    // Share the end of the glide with the tongue contact.
                    before=.056;after=.026;
                }
                else if(symbols[j]=="W" && symbols[i]=="AA") {before=.074;after=.023;}
                else if(symbols[j]=="W" && symbols[i]=="EH") {before=.078;after=.025;}
                else if(symbols[j]=="AA" && symbols[i]=="N" && Joined(phones,i) && symbols[i+1]=="T") {
                    // Reach the nasal through the vowel instead of opening
                    // all the way for a vowel only two or three frames long.
                    before=.046;after=.017;
                }
                else if(symbols[j]=="W" && symbols[i]=="AO") {before=.100;after=.053;}
                else if(symbols[j]=="AO" && symbols[i]=="R" && j>0 && symbols[j-1]=="W" && Joined(phones,j-1)) {
                    before=.090;after=.044;
                    // Keep the audible R open and settle into the following
                    // rest. Never extend into the next word or past clip end.
                    if(i+1<phones.Count && symbols[i+1]=="SIL" && phones[i+1].End-right.End>.25)
                        rest[i]=new Transition{Start=right.End-.022,Duration=.100};
                }
                else if(symbols[j]=="HH" && symbols[i]=="UW") {before=.055;after=.026;}
                else if(symbols[j]=="HH" && symbols[i]=="IY") {before=.048;after=.030;}
                else if(symbols[j]=="Y" && symbols[i]=="UW") {before=.068;after=.032;}
                else if(symbols[j]=="UW" && symbols[i]=="L") {before=.035;after=.048;}
                else if(((symbols[j]=="M" && symbols[i]=="IY") ||
                    (symbols[j]=="AH" && symbols[i]=="N" && Joined(phones,j-1) && symbols[j-1]=="W"))
                    && i+1<phones.Count && symbols[i+1]=="SIL" && phones[i+1].End-right.End>.25) {
                    // Keep the voiced tail of M-IY or W-AH-N audible in the
                    // pose. Let the final closure settle in the long pause.
                    rest[i]=new Transition{Start=right.End-.022,Duration=.100};
                    if(symbols[i]=="IY")continue;
                    before=.054;after=.032;
                }
                else if(symbols[j]=="AW" && symbols[i]=="S" && j>0 && symbols[j-1]=="L" && Joined(phones,j-1)) {
                    // Let the lips finish rounding once before spreading into S.
                    before=.035;after=.058;
                }
                else if(symbols[j]=="AE" && symbols[i]=="V" && j>0 && symbols[j-1]=="HH" && Joined(phones,j-1)) {
                    before=.057;after=.024;
                }
                else if(symbols[j]=="S" && symbols[i]=="T" && right.End-right.Start<.080 &&
                    (i+1==phones.Count || phones[i+1].Start-right.End>.25 ||
                     (symbols[i+1]=="SIL" && phones[i+1].End-right.End>.25))) {
                    // Finish a short final T before settling the lips. A long
                    // following pause has room for the visual release.
                    before=.075;after=.010;
                    rest[j]=rest[i]=new Transition{Start=right.End-.035,Duration=.095};
                }
                else if(symbols[j]=="AH" && symbols[i]=="S" && right.End-right.Start>=.10 &&
                    Joined(phones,j) && i+1<phones.Count && symbols[i+1]=="SIL" && phones[i+1].End-right.End>.18) {
                    // Finish the hiss before the lips settle. The last audible
                    // frames of a sustained S still need a narrow air channel.
                    before=.042;after=.030;
                    rest[j]=rest[i]=new Transition{Start=right.End-.025,Duration=.092};
                }
                else if(symbols[j]=="S" && symbols[i]=="IH") {before=.095;after=.025;}
                else if((symbols[j]=="IH" || symbols[j]=="IY") && symbols[i]=="TH") {before=.070;after=.035;}
                else if(symbols[j]=="TH" && symbols[i]=="IH" && attack[j].Duration>0) {before=.040;after=.055;}
                else if(symbols[j]=="R" && symbols[i]=="IY") {
                    // Let a following lip closure prepare on a brief IY.
                    if(Joined(phones,i) && Bilabial(symbols[i+1]))continue;
                    before=.065;after=.028;
                }
                else if(symbols[j]=="EH" && symbols[i]=="V") {before=.075;after=.024;}
                else if(symbols[j]=="W" && symbols[i]=="AH") {before=.055;after=.045;}
                else if(symbols[j]=="AH" && symbols[i]=="N" && i+1<phones.Count && symbols[i+1]=="S" && Joined(phones,i)) {
                    before=.054;after=.032;
                } else if(symbols[j]=="N" && symbols[i]=="S") {before=.055;after=.045;}
                else if(symbols[j]=="AH" && symbols[i]=="Z") {before=.032;after=.040;}
                else if(symbols[j]=="Z" && symbols[i]=="EH") {before=.068;after=.058;}
                else if(symbols[j]=="EH" && symbols[i]=="S") {before=.078;after=.052;}
                else continue;
                double available=gap+(left.End-left.Start)*.95;
                // A brief Y can share the free lip time at the end of T/K.
                if(symbols[j]=="Y" && symbols[i]=="UW" && j>0 && (symbols[j-1]=="T" || symbols[j-1]=="K")
                    && left.Start-phones[j-1].End<.001)
                    available+=Math.Min(.035,(phones[j-1].End-phones[j-1].Start)*.6);
                before=Math.Min(lead,Math.Min(before,available));
                bool carry=gap>=.001 && (symbols[i]=="EH" || symbols[i]=="AO");
                double tailLimit=carry ? .098 : .078;
                after=Math.Min(after,Math.Min(tailLimit-gap,(right.End-right.Start)*.80));
                if(before<gap)continue;
                attack[i]=release[j]=new Transition{Start=right.Start-before,Duration=before+after,CarryAcrossPause=carry};
            }
        }

        private static bool IndependentGesture(int channel)
        {
            return channel==UpperRoll || channel==LowerRoll || channel==TipUp || channel==TongueOut;
        }
        private static double Gesture(double elapsed,double remaining,double lead,double tail)
        {
            double attack=lead>0 ? Ease(1+elapsed/lead) : (elapsed>=0 ? 1 : 0);
            return attack*Ease(1+remaining/tail);
        }
        private static FacialAnimation GenerateEnvelopes(PhonemeResource phonemes, int fps, double intensity, FacialAnimation previous, Visemes.VisemeProfile profile, double anticipationSeconds,CurveGenerationSettings settings,bool english=false)
        {
            if (Double.IsNaN(anticipationSeconds) || anticipationSeconds < 0 || anticipationSeconds > .2) throw new ArgumentOutOfRangeException("anticipationSeconds");
            if (phonemes == null) throw new ArgumentNullException("phonemes"); phonemes.Validate();
            if (profile == null) throw new ArgumentNullException("profile"); profile.Validate();
            if (Double.IsNaN(intensity) || intensity < 0 || intensity > 1) throw new ArgumentOutOfRangeException("intensity");
            var result = new FacialAnimation { ArticulationVersion = CurrentVersion, AnticipationSeconds = anticipationSeconds, DialogueId = phonemes.DialogueId, FramesPerSecond = fps, Duration = phonemes.Items.Count == 0 ? 0 : phonemes.Items[phonemes.Items.Count - 1].End + 0.12 };
            result.Validate(); if (previous != null) previous.Validate();
            string[] channels = { "jawOpen", "lipClose", "lipRound", "lipStretch", "tongueUp", "lowerLipBite", "upperLipRaise", "lowerLipDepress", "upperLipRollIn", "lowerLipRollIn", "lipPress", "lipPurse", "mouthCornerPull", "mouthCornerDepress", "upperLipDown", "tongueTipUp", "tongueDown", "tongueOut", "upperTeethDown", "lowerLipRollOut", "tongueNarrow", "lowerLipUp", "cornerNarrow", "tongueThin", "lowerLipPush" };
            var dentalPose=new double[channels.Length];
            var lateralPose=new double[channels.Length];
            var roundedPose=new double[channels.Length];
            if(english)for(int c=0;c<channels.Length;++c) {
                dentalPose[c]=profile.Weight("TH",channels[c]);
                lateralPose[c]=profile.Weight("L",channels[c]);
                roundedPose[c]=profile.Weight("UW",channels[c]);
            }
            // A lighter UW after TR keeps the centre of the lips open.
            roundedPose[2]*=.91;
            roundedPose[11]*=.88;
            roundedPose[CornerNarrow]*=.84;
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
            var envelopes=new FacialCurve[count];
            var symbols=new string[count];
            var glides=new string[count];
            var hums=new List<int>();
            int nextHum=0;
            var gasps=new List<int>();
            int nextGasp=0;
            for(int i=0;i<count;i++) {
                string symbol=phonemes.Items[i].Symbol;
                symbols[i]=english ? symbol.ToUpperInvariant().TrimEnd('0','1','2') : symbol;
                if(english && symbols[i]=="GASP") {gasps.Add(i);symbols[i]="SIL";}
            }
            var smoothEntry=new bool[count];
            var entryEnvelope=new FacialCurve[count];
            var gradualLift=new bool[count];
            var restFade=new double[count];
            var starts = new double[count]; var ends = new double[count]; var leads = new double[count];
            for (int i = 0; i < count; ++i)
            {
                var phone = phonemes.Items[i]; starts[i] = phone.Start; leads[i] = anticipationSeconds;

                // Keep the recorded HH and M editable. For an isolated interjection,
                // use one gesture instead of the normal vowel and bilabial envelopes.
                if(english && symbols[i]=="HH" && i+1<count &&
                    String.Equals(phone.Word,"hmph",StringComparison.OrdinalIgnoreCase) &&
                    String.Equals(phonemes.Items[i+1].Word,phone.Word,StringComparison.OrdinalIgnoreCase) &&
                    phonemes.Items[i+1].Symbol=="M" && Joined(phonemes.Items,i) &&
                    (i==0 || symbols[i-1]=="SIL") && (i+2==count || phonemes.Items[i+2].Symbol=="SIL"))hums.Add(i);
                if(hums.Count>0 && i<=hums[hums.Count-1]+1)symbols[i]="SIL";
                glides[i]=english ? GlideTarget(symbols[i]) : null;
                envelopes[i]=IsVowel(symbols[i])?vowelCurve:consonantCurve;
                entryEnvelope[i]=envelopes[i];
                smoothEntry[i]=english && (envelopes[i]==vowelCurve ||
                    (symbols[i]=="DH" && Joined(phonemes.Items,i) && Joined(phonemes.Items,i+1)
                    && symbols[i+1]=="EH" && symbols[i+2]=="N"));
                if (i > 0 && Speech(symbols[i-1]) && phone.Start-phonemes.Items[i-1].End < .001)
                {
                    starts[i] = starts[i-1];
                    smoothEntry[i]=smoothEntry[i-1];
                    entryEnvelope[i]=entryEnvelope[i-1];
                    // K/G leave the lips free to shape a vowel as an earlier
                    // closure releases, for example the M-K-AH in "him come".
                    bool freeLips=english && i>=2 && Bilabial(symbols[i-2]) && envelopes[i]==vowelCurve
                        && (symbols[i-1]=="K" || symbols[i-1]=="G") && phonemes.Items[i-1].Start-phonemes.Items[i-2].End<.001;
                    double previousDuration=phonemes.Items[i-1].End-phonemes.Items[i-1].Start;
                    leads[i]=Math.Min(anticipationSeconds,previousDuration*(freeLips ? .80 : .50));
                }
            }
            int nextSpoken=count;
            for (int i = count-1; i >= 0; --i)
            {
                var phone = phonemes.Items[i]; ends[i] = phone.End;
                gradualLift[i]=english && GradualTipLift(phonemes.Items,symbols,i);
                if (i+1 < count && Speech(symbols[i+1]) && phonemes.Items[i+1].Start-phone.End < .001) {
                    ends[i] = ends[i+1];
                    restFade[i]=restFade[i+1];
                } else if(english && Speech(symbols[i])) {
                    // One release per phrase. A lingering preceding phone must
                    // not reopen the mouth as the last sound settles.
                    switch(symbols[i]) {
                        case "UW": case "AW": case "IY": case "Z": case "NG":
                        case "SH": case "N": case "L": case "T": case "TH":
                        case "D": case "S": case "K": case "AY": case "ER":
                            bool connected=nextSpoken<count && phonemes.Items[nextSpoken].Start-phone.End<.155;
                            // Stay open across connected speech. An approaching
                            // lip seal needs the release even across a short gap.
                            if(connected && !Bilabial(symbols[nextSpoken]))break;
                            // Leave existing stop contacts alone. A sustained
                            // UW-N-D (as in "wound") has room to settle.
                            if(symbols[i]=="D" && !(i>0 && symbols[i-1]=="ER" && Joined(phonemes.Items,i-1))
                                && !(i>=2 && symbols[i-2]=="UW" && symbols[i-1]=="N"
                                && Joined(phonemes.Items,i-2) && Joined(phonemes.Items,i-1)))break;
                            if(symbols[i]=="T" && i>0 && symbols[i-1]=="S")break;
                            // Diphthongs need time to reach the second vowel before rest.
                            double fade=(symbols[i]=="TH" || glides[i]!=null) ? .065 : .105;
                            restFade[i]=Math.Min(fade,(phone.End-phone.Start)*.82);
                            break;
                    }
                }
                if(Speech(symbols[i]))nextSpoken=i;
            }
            var attacks=new Transition[count];var releases=new Transition[count];
            var rests=new Transition[count];
            if(english)ConnectPhones(phonemes.Items,symbols,anticipationSeconds,attacks,releases,rests);
            // These final sounds have no lip seal of their own. Spend part
            // of a real pause settling the mouth, leaving room for re-entry.
            if(english)for(int i=1;i+1<count;++i) {
                if(symbols[i+1]!="SIL" || !Joined(phonemes.Items,i-1) || rests[i].Duration>0)continue;
                var phone=phonemes.Items[i];
                double pause=phonemes.Items[i+1].End-phone.End;
                if(pause<.12 || phone.End-phone.Start<.070)continue;
                if((symbols[i]=="AE" && symbols[i-1]=="Y") ||
                    (symbols[i]=="R" && (symbols[i-1]=="UW" || symbols[i-1]=="AO")) ||
                    (symbols[i]=="V" && symbols[i-1]=="AY") ||
                    (symbols[i]=="CH" && symbols[i-1]=="AH")) {
                    double tail=Math.Min(.070,pause*.34);
                    rests[i]=new Transition{Start=phone.End-.042,Duration=.042+tail};
                }
            }
            int first = 0, previousPhone = -1, nextPhone = 0;
            for (long frame = 0; frame <= frames; ++frame)
            {
                double time = Math.Min(result.Duration, (double)frame / fps); var values = new double[channels.Length];
                double totalWeight = 0, jawWeight = 0, speechGate = 0, closure = 0, bite = 0, biteJaw = 1;
                int active=-1;
                double reachScale=1, sustainedTH=0, dentalSeal=0, rhotic=0, stopBlend=0, stopLift=0;
                double lipPressure=0, lipReturn=0, lateral=0, lateralWeight=0, interdental=0, tipPreparation=0, tipAlignment=0;
                while (first < phonemes.Items.Count && phonemes.Items[first].End + 0.1 < time) ++first;
                for (int i = first; i < phonemes.Items.Count && phonemes.Items[i].Start - anticipationSeconds <= time; ++i)
                {
                    var phone = phonemes.Items[i]; if (!Speech(symbols[i])) continue;
                    double lead = leads[i];
                    var envelope=envelopes[i];
                    double attack = lead > 0 ? envelope.Evaluate((time-phone.Start+lead)/(lead*.75)) : (time >= phone.Start ? 1 : 0);
                    double elapsed=time-phone.Start, remaining=phone.End-time;
                    double duration=phone.End-phone.Start;
                    if(elapsed>=0 && remaining>0)active=i;
                    double tail=english ? Math.Min(.075,Math.Max(.035,duration*.55)) : .04;
                    double release=envelope.Evaluate((remaining+tail)/(tail+.02));
                    if(rests[i].Duration>0)release=1-rests[i].Progress(time);
                    if(attacks[i].Duration>0)attack=attacks[i].Progress(time);
                    if(releases[i].Duration>0)release=1-releases[i].Progress(time);
                    double weight=Math.Min(attack,release);
                    if(weight<=0 && remaining<-.08)continue;
                    string symbol=symbols[i], glide=glides[i];
                    bool labiodental=english && Labiodental(symbol);
                    bool bilabial=english && Bilabial(symbol);
                    if(bilabial) {
                        double pressure;
                        weight=BilabialGesture(phonemes.Items,symbols,i,time,anticipationSeconds,lead,out pressure);
                        lipPressure=Math.Max(lipPressure,pressure);
                    }
                    bool th=english && Interdental(symbol);
                    if(english && (symbol=="EH" || symbol=="R"))
                        rhotic=Math.Max(rhotic,RhoticOpening(phonemes.Items,symbols,symbol=="EH" ? i : i-1,time));
                    bool lateralPhone=english && symbol=="L";
                    if(lateralPhone) {
                        // A vowel can share the lift. Keep the usual shorter
                        // preparation after a consonant or at phrase entry.
                        double liftLead=Math.Min(lead,.070);
                        if(i>0 && starts[i]<phone.Start && envelopes[i-1]==vowelCurve) {
                            double available=phone.Start-Math.Max(starts[i],phonemes.Items[i-1].Start-.040);
                            liftLead=Math.Min(Math.Min(.140,anticipationSeconds),available);
                        }
                        lateralWeight=Math.Max(lateralWeight,weight);
                        string prior=i>0 && starts[i]<phone.Start ? symbols[i-1] : null;
                        lateral=Math.Max(lateral,LateralGesture(phone,i+1<count ? phonemes.Items[i+1] : null,time,liftLead,prior));
                    }
                    if(th) {
                        bool frontVowel=attacks[i].Duration>0 && symbol=="TH";
                        if(frontVowel)lead=phone.Start-attacks[i].Start;
                        // Travel from the stop to the dental position without
                        // thrusting the tip out on the first frame of DH.
                        bool afterT=symbol=="DH" && i>0 && symbols[i-1]=="T" && starts[i]<phone.Start;
                        bool reducedDH=symbol=="DH" && i>0 && symbols[i-1]=="D" && starts[i]<phone.Start && duration<.040;
                        if(afterT || reducedDH)lead=Math.Min(anticipationSeconds,Math.Min(.048,(phone.Start-phonemes.Items[i-1].Start)*.78));
                        bool afterN=symbol=="DH" && i>0 && starts[i]<phone.Start && symbols[i-1]=="N";
                        if(afterN)lead=Math.Min(anticipationSeconds,Math.Min(.052,phone.Start-phonemes.Items[i-1].Start));
                        var following=i+1<count ? phonemes.Items[i+1] : null;
                        bool beforeStop=following!=null && following.Start-phone.End<.001 &&
                            (symbols[i+1]=="D" || symbols[i+1]=="T");
                        double sustained=beforeStop ? Ease((duration-.110)/.080) : 0;
                        dentalSeal=Math.Max(dentalSeal,sustained*Gesture(elapsed-.105,remaining-.025,.085,.075));
                        // The tip transfers from between the teeth to behind
                        // them. Its lift need not wait for all jaw clearance
                        // to fade before the following D/T can take over.
                        if(beforeStop && remaining<=.074 && sustained>0) {
                            double settle=Math.Min(.024,(following.End-following.Start)*.40);
                            double progress=Ease((.074-remaining)/(.074+settle));
                            stopBlend=sustained*Ease(1+(remaining+settle)/.025);
                            stopLift=.10+(profile.Weight(symbols[i+1],"tongueTipUp")-.10)*progress;
                        }
                        bool shortVowelStop=DentalVowelStop(phonemes.Items,symbols,i+1);
                        double dental=InterdentalGesture(phone,following,time,lead,sustained,shortVowelStop,frontVowel);
                        if(dental>interdental) {
                            interdental=dental;
                            sustainedTH=sustained*Ease((elapsed-.020)/.085);
                            reachScale=shortVowelStop ? .92 : afterT ? .84 : frontVowel ? .91+.09*sustainedTH : 1;
                            // A reduced article after D has time for only a partial reach.
                            if(reducedDH)reachScale*=.48+.52*Ease(duration/.040);
                            if(afterN)reachScale*=.86+.14*Ease(duration/.10);
                        }
                        // Flatten the tongue while it is still inside the mouth.
                        // Keep it thin through withdrawal, including after a short DH.
                        double hold=(frontVowel ? .015 : .04)*(1-sustained)+.005*sustained;
                        tipPreparation=Math.Max(tipPreparation,Gesture(elapsed,remaining+hold,Math.Min(frontVowel ? .105 : .075,anticipationSeconds),.08-hold));
                        // Release an elevated N/L tip on the way to the incisors.
                        // Do not hold it down into a subsequent D or L.
                        double alignment=Gesture(elapsed,remaining,Math.Min(.08,anticipationSeconds),.018);
                        tipAlignment=Math.Max(tipAlignment,alignment*(1-sustained)+dental*sustained);
                    }
                    // The lower lip recoils only into an adjacent vowel. Shorten
                    // the motion for a short vowel and never carry it through a pause.
                    if(labiodental && remaining<0 && i+1<count && envelopes[i+1]==vowelCurve) {
                        var next=phonemes.Items[i+1];
                        if(next.Start-phone.End<.001) {
                            double phase=(time-next.Start)/Math.Min(.078,next.End-next.Start);
                            lipReturn=Math.Max(lipReturn,Ease(phase/.46)*Ease((1-phase)/.54));
                        }
                    }
                    // A short vowel undershoots its second position. The acoustic
                    // interval itself is never shifted, split or extended.
                    double blend=glide==null ? 0 : Ease((elapsed/duration-.18)/.68)*Math.Min(1,duration/.11);
                    if(english && symbol=="OW")
                        blend=Ease((elapsed/duration-.12)/.75)*Math.Min(1,duration/.11);
                    if(english && symbol=="AW" && Joined(phonemes.Items,i) &&
                        (symbols[i+1]=="N" || symbols[i+1]=="T"))
                        blend=Ease((elapsed/duration-.10)/.82)*Math.Min(1,duration/.11);
                    // Give a short AW between L and S enough time to round
                    // while the tongue is still lowering from the lateral.
                    if(english && symbol=="AW" && Joined(phonemes.Items,i-1) && symbols[i-1]=="L"
                        && Joined(phonemes.Items,i) && symbols[i+1]=="S")
                        blend=Ease(elapsed/duration)*Math.Min(1,duration/.11);
                    // H has no lip contact of its own. Let the following vowel
                    // shape it, e.g. rounding before the UW in "who".
                    if(english && symbol=="HH" && i+1<count && envelopes[i+1]==vowelCurve &&
                        phonemes.Items[i+1].Start-phone.End<.001 && phone.Word==phonemes.Items[i+1].Word) {
                        glide=symbols[i+1];
                        // A breath preceding UW carries the same rounding.
                        // Start forming the vowel on the release of the hiss.
                        blend=glide=="UW" && releases[i].Duration>0
                            ? Ease((elapsed+Math.Min(lead,.035))/(duration+.035))
                            : .65*Ease(elapsed/duration);
                    }
                    totalWeight += weight;
                    // The explicit seal below already closes the jaw. Mixing
                    // another zero-jaw pose here would suppress it twice.
                    if(!bilabial)jawWeight+=weight;
                    for (int c = 0; c < channels.Length; ++c) {
                        if(bilabial && c==10)continue; // lip pressure has its own release
                        if(lateralPhone && (c==4 || c==TipUp || c==TongueNarrow || c==TongueThin))continue;
                        if(th && (c==TongueOut || c==TongueNarrow || c==TongueThin || c==TipUp || c==LowerLipUp || c==CornerNarrow))continue;
                        double target=profile.Weight(symbol,channels[c]);
                        if(blend>0)target+=(profile.Weight(glide,channels[c])-target)*blend;
                        if(c==LowerLipUp && symbol=="W" && attacks[i].Duration>0 && starts[i]==phone.Start)target+=.12;
                        // Preserve the peak of short tongue contacts and let the
                        // two lip surfaces roll off independently of the jaw.
                        if(english && IndependentGesture(c)) {
                            bool roll=c==UpperRoll || c==LowerRoll;
                            double preparation=c==UpperRoll ? .100 : c==LowerRoll ? .085 : .070;
                            double decay=c==UpperRoll ? .095 : c==LowerRoll ? (labiodental ? .032 : .080) : .060;
                            // Roll can start while the jaw is still open. Limit it to
                            // the current phrase and ease it out before silence.
                            double onset=roll ? Math.Min(anticipationSeconds,preparation) : Math.Min(lead,preparation);
                            double gesture=Gesture(elapsed,remaining,onset,decay);
                            // Give the tip the preceding vowel to travel and
                            // finish the lift inside a short nasal or stop.
                            if(c==TipUp && gradualLift[i]) {
                                double available=phone.Start-phonemes.Items[i-1].Start;
                                if(symbol=="T" && symbols[i-1]=="NG" && Joined(phonemes.Items,i-2) && symbols[i-2]=="IH")
                                    available+=Math.Min(.035,phonemes.Items[i-1].Start-phonemes.Items[i-2].Start);
                                double rise=Math.Min(anticipationSeconds,Math.Min(.075,available));
                                double settle=Math.Min(.023,duration*.50);
                                gesture=Gesture(elapsed-settle,remaining,rise+settle,decay);
                            }
                            // A short unstressed vowel can be shorter than
                            // one lift. Use its full duration and settle into
                            // the nasal, retaining the dedicated N-D/T contacts.
                            if(c==TipUp && symbol=="N" && Joined(phonemes.Items,i-1) && symbols[i-1]=="AH"
                                && (i+1==count || symbols[i+1]=="Z" || symbols[i+1]=="SIL")) {
                                double rise=Math.Min(anticipationSeconds,Math.Min(.080,phone.Start-phonemes.Items[i-1].Start));
                                double settle=Math.Min(.030,duration*.50);
                                gesture=Gesture(elapsed-settle,remaining,rise+settle,decay);
                            }
                            if(c==TipUp && symbol=="D" && Joined(phonemes.Items,i-1) && symbols[i-1]=="R"
                                && Joined(phonemes.Items,i) && symbols[i+1]=="OW") {
                                double rise=Math.Min(anticipationSeconds,Math.Min(.060,phone.Start-phonemes.Items[i-1].Start));
                                double settle=Math.Min(.018,duration*.30);
                                gesture=Gesture(elapsed-settle,remaining,rise+settle,decay);
                            }
                            if(c==TipUp && symbol=="S" && attacks[i].Duration>0 && symbols[i-1]=="ER") {
                                // Support the blade for S, then lower it into IH
                                // while the front of the tongue prepares for TH.
                                gesture=weight;
                                target=.21;
                            }
                            if(c==TipUp && ((symbol=="N" && releases[i].Duration>0 && attacks[i].Duration>0) || (symbol=="T" && rests[i].Duration>0)))
                                gesture=weight;
                            if(roll)gesture*=Ease((ends[i]-time)/decay);
                            values[c]=Math.Max(values[c],target*gesture);
                        } else values[c]+=target*weight;
                    }
                    double gateAttack = anticipationSeconds > 0 ? envelope.Evaluate((time-starts[i]+anticipationSeconds)/(anticipationSeconds*.75)) : (time >= starts[i] ? 1 : 0);
                    double gateRelease=english && symbol=="D" && ends[i]==phone.End && Joined(phonemes.Items,i-1) && symbols[i-1]=="N"
                        ? Ease(remaining/Math.Min(.125,duration*.60))
                        : english && (symbol=="ER" || symbol=="AXR") && ends[i]==phone.End && Joined(phonemes.Items,i-1) && symbols[i-1]=="D" && duration>.15
                        ? Ease(remaining/Math.Min(.115,duration*.40))
                        : english && symbol=="OW" && ends[i]==phone.End
                        ? Ease(remaining/Math.Min(.080,duration*.25)) : envelope.Evaluate((ends[i]-time)/.04);
                    if(restFade[i]>.045)gateRelease=Ease((ends[i]-time)/restFade[i]);
                    if(rests[i].Duration>0)gateRelease=1-rests[i].Progress(time);
                    // Keep a single opening for vowel and DH-EH-N entries. Using the
                    // next consonant's envelope can advance the jaw in one frame.
                    if(smoothEntry[i] && anticipationSeconds>0) {
                        double phase=(time-starts[i]+anticipationSeconds)/anticipationSeconds;
                        gateAttack=entryEnvelope[i]==vowelCurve&&!settings.SmoothVowelEntry
                            ? vowelCurve.Evaluate(phase) : Ease(phase);
                    }
                    if(releases[i].CarryAcrossPause)gateRelease=1;
                    if((symbol=="EH" || symbol=="AO") && attacks[i].Duration>0 && starts[i]==phone.Start)
                        gateAttack=Math.Max(gateAttack,Ease((time-attacks[i].Start)/(.5*attacks[i].Duration)));
                    if(symbol=="W" && attacks[i].Duration>0 && starts[i]==phone.Start)
                        gateAttack=Math.Max(gateAttack,Ease((time-attacks[i].Start)/(.4*attacks[i].Duration)));
                    // Before a phrase-initial M/B/P, the lips are already shut
                    // only if the preceding sound has actually returned to rest.
                    double priorGate=speechGate;
                    speechGate = Math.Max(speechGate, Math.Min(gateAttack, gateRelease));
                    // Prepare contact before acoustic onset and retain it throughout the consonant.
                    // Bilabials already have their own preparation and release.
                    double releaseTime=labiodental ? .032 : .045;
                    double early=labiodental ? Math.Min(.008,duration*.20) : 0;
                    if(labiodental && rests[i].Duration>0) {
                        early=Math.Min(.032,duration*.30);
                        releaseTime=early+.043;
                    }
                    if(labiodental && releases[i].Duration>0 && i+1<count &&
                        (symbols[i+1]=="AW" || symbols[i+1]=="AY" || symbols[i+1]=="W" ||
                         symbols[i+1]=="ER" || symbols[i+1]=="AH")) {
                        early=Math.Min(.024,duration*.32);
                        releaseTime=early+Math.Min(.040,(phonemes.Items[i+1].End-phone.End)*.50);
                    }
                    if(labiodental && symbol=="V" && Joined(phonemes.Items,i) && symbols[i+1]=="R") {
                        early=Math.Min(.028,duration*.25);
                        releaseTime=early+Math.Min(.028,(phonemes.Items[i+1].End-phone.End)*.45);
                    }
                    if(labiodental && symbol=="V" && Joined(phonemes.Items,i) && symbols[i+1]=="D") {
                        early=Math.Min(.018,duration*.35);
                        releaseTime=early+Math.Min(.044,phonemes.Items[i+1].End-phone.End);
                    }
                    // Let the lower lip uncurl as the jaw clears for L or
                    // a short vowel. Keep contact through the centre of F/V.
                    if(labiodental && releases[i].Duration>0 && i+1<count &&
                        (symbols[i+1]=="L" || symbols[i+1]=="UH" || symbols[i+1]=="IH")) {
                        early=Math.Min(.026,duration*.35);
                        releaseTime=early+Math.Min(.042,(phonemes.Items[i+1].End-phone.End)*.88);
                    }
                    // Trade lip contact for tongue clearance gradually across
                    // a contiguous F/V to TH/DH boundary, as in "half the".
                    if(labiodental && i+1<count && Interdental(symbols[i+1]) && phonemes.Items[i+1].Start-phone.End<.001) {
                        early=Math.Min(.054,duration*.35);
                        releaseTime=early+.024;
                    }
                    double contact = attack * (english ? Ease(1+(remaining-early)/releaseTime) : envelope.Evaluate(1+remaining/.025));
                    // A quick consonant envelope can otherwise close the lips
                    // before the preceding diphthong has finished changing shape.
                    if(labiodental) {
                        // Allow the lip to settle just inside the consonant. Use the
                        // selected consonant envelope at phrase entry, as before.
                        double settle=Math.Min(.016,duration*.25);
                        if(attacks[i].Duration>0 && symbol=="V") {
                            lead=phone.Start-attacks[i].Start;
                            settle=Math.Min(.024,duration*.25);
                        }
                        double landing=starts[i]<phone.Start
                            ? Ease((elapsed+lead)/(lead+settle))
                            : envelope.Evaluate((elapsed+lead)/(lead+settle));
                        contact=landing*Ease(1+(remaining-early)/releaseTime);
                    } else if(bilabial)
                        contact=starts[i]==phone.Start && elapsed<0 ? Math.Max(1-priorGate,weight) : weight;
                    else if(english && starts[i]<phone.Start)
                        contact=Gesture(elapsed,remaining-early,Math.Min(lead,.065),releaseTime);
                    closure = Math.Max(closure, profile.Weight(symbol, "lipClose") * contact);
                    double biteContact = profile.Weight(symbol, "lowerLipBite") * contact;
                    bite = Math.Max(bite, biteContact);
                    biteJaw = Math.Min(biteJaw, 1-biteContact*(1-profile.Weight(symbol, "jawOpen")));
                }
                for (int c = 0; c < channels.Length; ++c) {
                    bool peak=english && IndependentGesture(c);
                    double blendWeight=c==0 ? jawWeight : totalWeight;
                    double scale=peak ? 1 : (blendWeight>0 ? 1/blendWeight : 0);
                    double gate=english && (c==UpperRoll || c==LowerRoll) ? 1 : speechGate;
                    values[c]=FacialCurve.Clamp(values[c]*scale*intensity*gate);
                }
                if(english) {
                    if(active>=0)ShapeSyllable(phonemes.Items,symbols,active,time,anticipationSeconds,intensity*speechGate,values,roundedPose);
                    double elevation=values[4]-values[TongueDown];
                    values[4]=Math.Max(0,elevation);values[TongueDown]=Math.Max(0,-elevation);
                    values[TongueOut]*=1-Math.Max(closure,bite);
                }
                // Bilabial contact is not weakened by neighbouring vowels or artistic intensity.
                values[1] = Math.Max(1-speechGate, english ? closure : Math.Max(values[1], closure));
                values[5] = (english ? Math.Min(bite,speechGate) : Math.Max(values[5], Math.Min(bite, speechGate))) * (1-closure);
                if(english) {
                    // Keep pressure tied to the seal through overlapping
                    // vowels and through consecutive closures such as M-P.
                    if(closure>0) {
                        double pressure=lipPressure*intensity*speechGate;
                        values[10]=values[10]*(1-closure)+profile.Weight("M","lipPress")*pressure;
                        values[14]=Math.Max(values[14],profile.Weight("M","upperLipDown")*pressure);
                    }
                    // Separate contact timing from bite depth. The lip comes up
                    // first and the incisors settle gently onto it before release.
                    double tuck=values[5];
                    values[0]+=(.56*intensity*speechGate-values[0])*rhotic;
                    values[UpperTeethDown]=.075*tuck*tuck;
                    values[6]+=(.15*intensity-values[6])*tuck;
                    values[7]*=1-tuck;
                    values[14]*=1-tuck;
                    double free=(1-tuck)*(1-values[1])*(1-interdental);
                    values[LowerLipUp]=values[LowerLipUp]*free+.15*tuck*intensity;
                    // Center the rim beneath the incisors without deepening the bite.
                    values[LowerLipPush]=.20*tuck*intensity;
                    values[CornerNarrow]*=free;
                    values[LowerRollOut]=Math.Max(values[LowerRollOut],.12*lipReturn*intensity*speechGate)*free;
                    // Avoid driving both directions of the same curl at once.
                    double curl=values[LowerRollOut]-values[LowerRoll]*(1-lipReturn);
                    values[LowerRollOut]=Math.Max(0,curl);
                    values[LowerRoll]=Math.Max(0,-curl);
                    values[0]+=(Math.Min(values[0],.10)-values[0])*tuck;
                    values[TongueThin]=dentalPose[TongueThin]*tipPreparation*intensity*speechGate;
                    if(lateral>0 || lateralWeight>0) {
                        double strength=intensity*speechGate;
                        // Keep B/P/M seals and F/V contact in charge of the jaw.
                        double openingTarget=lateralPose[0]*strength;
                        if(active>0 && symbols[active]=="L" && symbols[active-1]=="AY" &&
                            active+1<count && symbols[active+1]=="SIL") {
                            // Ease down through a sustained final L as voicing
                            // fades. Keep the tip supported until the release.
                            var phone=phonemes.Items[active];
                            double span=phone.End-phone.Start;
                            openingTarget*=1-.28*Ease((span-.12)/.16)*Ease((time-phone.Start)/span);
                        }
                        values[0]+=(openingTarget-values[0])*lateral*(1-tuck);
                        double opening=values[0]*(1-values[1]);
                        double lift=lateral*Math.Min(strength,opening/lateralPose[0]);
                        values[TipUp]=Math.Max(values[TipUp],lateralPose[TipUp]*lift);
                        values[TongueNarrow]=Math.Max(values[TongueNarrow],lateralPose[TongueNarrow]*lift);
                        values[TongueThin]=Math.Max(values[TongueThin],lateralPose[TongueThin]*lift);
                        double height=values[4]-values[TongueDown];
                        // Keep the sides off the lower teeth while the tip
                        // waits for the jaw, including the release from B.
                        double support=.020*Ease(Math.Min(lateralWeight,speechGate)/.08)*intensity;
                        height=height*(1-lateral)+Math.Max(support,lateralPose[4]*lift);
                        values[4]=Math.Max(0,height);
                        values[TongueDown]=Math.Max(0,-height);
                    }
                    if(interdental>0 || tipAlignment>0) {
                        // Make room between the incisors before advancing the tip.
                        // On release, retract first and only then close the jaw.
                        double phase=interdental*(1-Math.Max(values[1],tuck));
                        // Phase already eases at both ends. Open ahead of reach and
                        // support the tip through the last part of withdrawal.
                        double clearance=1-(1-phase)*(1-phase)*(1-phase);
                        double reach=Math.Max(0,(phase-.08)/.92)*(1-values[1])*Ease((.5-values[1])/.4);
                        double strength=intensity*speechGate;
                        values[LowerLipUp]+=dentalPose[LowerLipUp]*phase*strength;
                        values[CornerNarrow]+=dentalPose[CornerNarrow]*phase*strength;
                        values[TongueOut]=dentalPose[TongueOut]*reach*strength*reachScale;
                        values[TongueNarrow]=dentalPose[TongueNarrow]*clearance*strength;
                        values[TongueThin]=Math.Max(values[TongueThin],dentalPose[TongueThin]*clearance*strength);
                        // Only lower a previously raised tip during preparation.
                        // Lifting a resting tip here can push it into closed teeth.
                        double raised=Ease((values[TipUp]-dentalPose[TipUp]*strength)/.35);
                        double align=Math.Max(clearance,tipAlignment*raised);
                        values[TipUp]+=(dentalPose[TipUp]*strength-values[TipUp])*align;
                        values[0]+=(dentalPose[0]*strength-values[0])*clearance;
                        values[6]+=(dentalPose[6]*strength-values[6])*phase;
                        values[14]*=1-phase;
                        double height=values[4]-values[TongueDown];
                        height+=(dentalPose[4]*strength-height)*align;
                        values[4]=Math.Max(0,height);values[TongueDown]=Math.Max(0,-height);
                        values[UpperTeethDown]*=1-clearance;
                        // Retain a small air gap. Bring the lips closer first
                        // and shorten reach as the jaw settles into a long TH.
                        double settle=sustainedTH*phase;
                        values[TongueOut]*=1-.50*sustainedTH;
                        values[TipUp]-=.06*settle*strength;
                        values[4]=Math.Max(0,values[4]-.05*settle*strength);
                        values[LowerLipUp]+=.17*settle*strength;
                        values[CornerNarrow]+=.08*settle*strength;
                        values[6]=Math.Max(0,values[6]-.095*settle*strength);
                        values[14]+=.11*settle*strength;
                    }
                    if(stopBlend>0) {
                        values[TipUp]+=(stopLift*intensity*speechGate-values[TipUp])*stopBlend;
                        values[TongueNarrow]=Math.Max(values[TongueNarrow],.20*stopBlend*intensity*speechGate);
                    }
                    // Keep the opening small into the stop, including after
                    // the tip has already cleared the upper front teeth.
                    values[0]+=(Math.Min(values[0],.21*intensity*speechGate)-values[0])*dentalSeal;
                }
                values[6] *= (1-values[1])*(1-values[14]); values[7] *= 1-values[1];
                values[0] = Math.Min(values[0], biteJaw);
                values[2] *= 1-values[5];
                if(english)values[5]*=.68;
                values[0] *= 1 - values[1]; values[2] *= 1 - values[1]; values[3] *= (1 - values[1]) * (1 - values[2]);
                if(english && intensity>0) {
                    // A separate cursor spans both explicit SIL entries and
                    // unlabelled gaps. An unknown phone interrupts the pairing.
                    while(nextPhone<count && (symbols[nextPhone]=="SIL" || phonemes.Items[nextPhone].Start<=time)) {
                        if(symbols[nextPhone]!="SIL")previousPhone=nextPhone;
                        ++nextPhone;
                    }
                    if(previousPhone>=0 && nextPhone<count && Interdental(symbols[nextPhone])
                        && (symbols[previousPhone]=="ER" || symbols[previousPhone]=="AXR"))
                        RhoticPause(phonemes.Items[previousPhone],phonemes.Items[nextPhone],time,anticipationSeconds,
                            intensity,values,ref speechGate);
                    if(previousPhone>=0 && nextPhone<count && ((symbols[previousPhone]=="Z" && symbols[nextPhone]=="EH")
                        || (symbols[previousPhone]=="T" && symbols[nextPhone]=="AH")))
                        VowelEntry(phonemes.Items[previousPhone],phonemes.Items[nextPhone],symbols[previousPhone]=="Z",
                            time,anticipationSeconds,intensity,values,ref speechGate);
                    if(active>=0) {
                        OpenAfterST(phonemes.Items,symbols,active,time,anticipationSeconds,intensity*speechGate,values);
                        NasalStop(phonemes.Items,symbols,active,time,anticipationSeconds,intensity*speechGate,values);
                        DentalToStop(phonemes.Items,symbols,active,time,anticipationSeconds,intensity*speechGate,values);
                        ReleaseStopPair(phonemes.Items,symbols,active,time,anticipationSeconds,intensity*speechGate,values);
                    }
                    while(nextHum<hums.Count && time>phonemes.Items[hums[nextHum]+1].End+.115)nextHum++;
                    if(nextHum<hums.Count) {
                        int h=hums[nextHum];
                        if(time>=phonemes.Items[h].Start-.075)
                            ShapeHmph(phonemes.Items[h],phonemes.Items[h+1],time,anticipationSeconds,intensity,values,ref speechGate);
                    }
                    while(nextGasp<gasps.Count && time>phonemes.Items[gasps[nextGasp]].End+.22)nextGasp++;
                    if(nextGasp<gasps.Count)
                        ShapeGasp(phonemes.Items[gasps[nextGasp]],time,anticipationSeconds,intensity,values,ref speechGate);
                    // Keep the tongue sides inside the dental arch near closures.
                    // A lowered tongue body still needs support at its front edge.
                    double jaw=values[0]/intensity;
                    // Keep the tongue sides supported while the flattened
                    // blade retracts, including a short DH-AH before W.
                    double lowBlade=tipPreparation*(1-Ease(values[4]/(.045*intensity)));
                    double support=Math.Max(Math.Max(closure,Math.Max(bite,lowBlade)),Math.Max(Ease(values[TongueDown]/(.05*intensity)),
                        Ease((values[TipUp]/intensity-.20)/.35)))*intensity*Ease(speechGate/.08);
                    values[TongueNarrow]=Math.Max(values[TongueNarrow],.20*support);
                    values[TongueThin]=Math.Max(values[TongueThin],.32*support);
                    // Blend to a supported resting tongue behind the sealed lips.
                    double rest=1-Ease((speechGate-.20)/.20);
                    double body=(values[4]-values[TongueDown])*(1-rest)+.020*intensity*rest;
                    // Support the tongue through a slow opening or closing,
                    // including the last fraction of a fading F/V contact.
                    if(closure==0 && body>=0)
                        body=Math.Max(body,.020*intensity*Ease((values[1]-.42)/.20));
                    values[TongueDown]=Math.Max(0,-body);
                    values[4]=Math.Min(Math.Max(0,body),intensity*Math.Max(.02,Math.Min(.16,jaw*.52)));
                    double limit=values[0]*(2.50+.28*Ease((jaw-.20)/.10));
                    values[TipUp]=Math.Max(.60*values[TongueDown],Math.Min(values[TipUp],limit));
                }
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
            var result=GenerateEnvelopes(phonemes,fps,intensity,previous,Visemes.VisemeProfile.CreateEnglish(),anticipationSeconds,settings,true);result.GenerationInterpolation=interpolation;result.GenerationSettings=settings.Copy();
            foreach(var curve in result.Curves)if(!curve.Manual&&!curve.Locked)ConfigureCurve(curve,interpolation,settings);
            result.Validate();return result;
        }
        /// <summary>Fits source anchors and configures outgoing segments; shared by preview and generation.</summary>
        public static void ConfigureCurve(FacialCurve curve,FacialInterpolation interpolation,CurveGenerationSettings settings)
        {
            settings.Validate();if(!Enum.IsDefined(typeof(FacialInterpolation),interpolation))throw new ArgumentOutOfRangeException("interpolation");
            if(curve.Locked||curve.Manual)return;
            curve.Keys.RemoveAll(k=>k.TransitionPoint);
            ReduceSourceKeys(curve,settings.ReductionTolerance,interpolation==FacialInterpolation.SmoothStep);
            for(int i=0;i<curve.Keys.Count;++i)curve.SetInterpolation(i,interpolation);
            if(interpolation!=FacialInterpolation.Bezier||!settings.CustomBezier||curve.Keys.Count<2)return;
            var expanded=settings.Points!=null&&settings.Points.Count>0?new List<FacialKey>():null;
            for(int i=0;i+1<curve.Keys.Count;++i)
            {
                var a=curve.Keys[i];var b=curve.Keys[i+1];
                double span=b.Time-a.Time,rise=b.Value-a.Value,slope=rise/span;
                a.OutWeight=settings.OutWeight;b.InWeight=settings.InWeight;
                a.OutTangent=slope*settings.OutSlope;b.InTangent=slope*settings.InSlope;
                if(expanded==null)continue;
                expanded.Add(a);
                if(rise==0)continue;
                foreach(var p in settings.Points){
                    double time=a.Time+p.Time*span;
                    if(time<=expanded[expanded.Count-1].Time||time>=b.Time)continue;
                    expanded.Add(new FacialKey{Time=time,Value=FacialCurve.Clamp(a.Value+p.Value*rise),
                        Interpolation=FacialInterpolation.Bezier,TransitionPoint=true,
                        InWeight=p.InWeight,OutWeight=p.OutWeight,InTangent=p.InTangent*slope,OutTangent=p.OutTangent*slope});
                }
            }
            if(expanded!=null){expanded.Add(curve.Keys[curve.Keys.Count-1]);curve.Keys=expanded;}
        }
        private static bool Speech(string symbol) { return symbol != "SIL" && symbol != "UNK"; }
        /// <summary>ARPABET vowels, including optional stress suffixes.</summary>
        public static bool IsVowel(string symbol) { return symbol!=null&&VowelSymbols.Contains(symbol.TrimEnd('0','1','2')); }
        // Fit editable source anchors before choosing interpolation and baking the rig.
        // Retain every plateau boundary and reversal so silence/contact endpoints cannot drift.
        // Linear reduction error is at most 0.25% of the normalized control range.
        private static void ReduceSourceKeys(FacialCurve curve,double tolerance,bool smoothStep)
        {
            var keys=curve.Keys;if(keys.Count<3||tolerance==0)return;var keep=new bool[keys.Count];keep[0]=keep[keys.Count-1]=true;
            for(int i=1;i+1<keys.Count;++i)if((keys[i].Value-keys[i-1].Value)*(keys[i+1].Value-keys[i].Value)<=0)keep[i]=true;
            var pending=new Stack<int[]>();int first=0;
            for(int i=1;i<keys.Count;++i)if(keep[i]){pending.Push(new[]{first,i});first=i;}
            while(pending.Count>0)
            {
                var range=pending.Pop();int a=range[0],b=range[1],split=-1;double error=tolerance;
                for(int i=a+1;i<b;++i) {
                    double t=(keys[i].Time-keys[a].Time)/(keys[b].Time-keys[a].Time);
                    double span=keys[b].Value-keys[a].Value;
                    double delta=Math.Abs(keys[i].Value-(keys[a].Value+span*t));
                    // A straight line can fit the middle of a rapid tongue
                    // release while smoothstep would accelerate it again.
                    if(smoothStep)delta=Math.Max(delta,Math.Abs(keys[i].Value-(keys[a].Value+span*Ease(t))));
                    if(delta>error){error=delta;split=i;}
                }
                if(split>=0){keep[split]=true;pending.Push(new[]{a,split});pending.Push(new[]{split,b});}
            }
            var result=new List<FacialKey>();for(int i=0;i<keys.Count;++i)if(keep[i])result.Add(keys[i]);curve.Keys=result;
        }
        /// <summary>Copies a curve for isolated worker sampling and compact editor history.</summary>
        public static FacialCurve Copy(FacialCurve source)
        {
            var result = new FacialCurve { Channel = source.Channel, Locked = source.Locked, Manual = source.Manual, Visible = source.Visible, RigBaked = source.RigBaked };
            foreach (var key in source.Keys) result.Keys.Add(new FacialKey { AutoKeyed = key.AutoKeyed, TransitionPoint = key.TransitionPoint, Time = key.Time, Value = key.Value, Interpolation = key.Interpolation, InTangent = key.InTangent, OutTangent = key.OutTangent, InWeight=key.InWeight, OutWeight=key.OutWeight }); return result;
        }
    }
}
