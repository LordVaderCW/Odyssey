// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using Odyssey.Classes.Systems.Dialogue.Animation;

namespace Odyssey.Classes.Systems.Dialogue.Characters
{
    /// <summary>Semantic joint reference. Controls name influencing expression inputs, not direct bone transforms or a RigLogic solve.</summary>
    public sealed class FacialBoneReference
    {
        /// <summary>Constructs an empty semantic reference.</summary>
        public FacialBoneReference() { Name = ""; Region = ""; Side = ""; Controls = new List<string>(); }
        /// <summary>Exact target skeleton joint name.</summary>
        public string Name { get; set; }
        /// <summary>Anatomical region used to identify this joint in a schematic.</summary>
        public string Region { get; set; }
        /// <summary>Character-relative L, R or C, never viewer-relative.</summary>
        public string Side { get; set; }
        /// <summary>Related expression controls; character DNA determines their actual joint contributions.</summary>
        public List<string> Controls { get; set; }
    }

    /// <summary>Upper-face semantic map verified against UE 5.6.1 MetaHuman source and face-template joint names. No character-specific transforms are assumed.</summary>
    public static class MetaHumanFaceMap
    {
        /// <summary>Bakes calibrated MetaHuman FDS controls at the source frame rate, retaining double-precision seconds and compressing constant spans.</summary>
        /// <param name="source">Validated abstract or manually authored facial animation.</param>
        /// <param name="calibration">Optional character-specific rig mapping.</param>
        /// <param name="cancellation">Cancellation checked on every frame.</param>
        /// <returns>An independent ofac resource containing the exact controls used by the native preview.</returns>
        public static FacialAnimation BakePreview(FacialAnimation source, FacialRigProfile calibration, System.Threading.CancellationToken cancellation)
        {
            if (source == null) throw new ArgumentNullException("source"); source.Validate();
            if (calibration != null) calibration.Validate();
            var result = new FacialAnimation { Format = "ofac", DialogueId = source.DialogueId, Duration = source.Duration, FramesPerSecond = source.FramesPerSecond };
            foreach(var cue in source.DirectionCues)result.DirectionCues.Add(cue.Copy());
            var channels = new Dictionary<string, FacialCurve>(StringComparer.Ordinal);
            int frames = (int)Math.Ceiling(source.Duration * source.FramesPerSecond);
            if (frames > 2000000) throw new ArgumentException("Animation exceeds the baking frame limit.");
            for (int frame = 0; frame <= frames; ++frame)
            {
                cancellation.ThrowIfCancellationRequested(); double time = Math.Min(source.Duration, (double)frame / source.FramesPerSecond);
                foreach (var value in EvaluatePreview(source, time, null, calibration))
                {
                    FacialCurve curve;
                    if (!channels.TryGetValue(value.Key, out curve)) { curve = new FacialCurve { Channel = value.Key, RigBaked = true }; channels.Add(value.Key, curve); result.Curves.Add(curve); }
                    curve.AppendSample(time,value.Value);
                }
            }
            result.Validate(); return result;
        }
        /// <summary>Control stems, each with an independent character-left and character-right component.</summary>
        public static string[] ControlStems { get { return new[] { "browRaiseIn", "browRaiseOuter", "browDown", "browLateral", "eyeBlink", "eyeWiden", "eyeSquintInner", "eyeCheekRaise", "eyeRelax", "eyeLookUp", "eyeLookDown", "eyeLookLeft", "eyeLookRight" }; } }
        /// <summary>Builds editable initial FDS mappings for independent mouth articulation and upper face. Speech scales are artistic defaults, not character calibration.</summary>
        public static FacialRigProfile CreatePreviewProfile()
        {
            var profile = CreateProfile(); profile.Name = "MetaHuman UE 5.6.1 — speech and upper-face preview";
            profile.Bindings.Add(new FacialRigBinding { Source = "jawOpen", Target = "CTRL_expressions_jawOpen" });
            profile.Bindings.Add(new FacialRigBinding { Source = "upperTeethDown", Target = "CTRL_expressions_teethDownU" });
            foreach (string channel in new[]{"tongueUp","tongueTipUp","tongueDown","tongueOut","tongueNarrow","tongueThin"})
                profile.Bindings.Add(new FacialRigBinding { Source = channel, Target = "CTRL_expressions_" + channel });
            foreach (string side in new[] { "L", "R" })
            {
                profile.Bindings.Add(new FacialRigBinding { Source = "upperLipDown", Target = "CTRL_expressions_mouthUpperLipTowardsTeeth" + side });
                profile.Bindings.Add(new FacialRigBinding { Source = "lowerLipUp", Target = "CTRL_expressions_mouthLowerLipTowardsTeeth" + side });
                profile.Bindings.Add(new FacialRigBinding { Source = "lowerLipPush", Target = "CTRL_expressions_mouthLipsPushD" + side });
                profile.Bindings.Add(new FacialRigBinding { Source = "cornerNarrow", Target = "CTRL_expressions_mouthCornerNarrow" + side });
                string[] sources = { "upperLipRaise", "lowerLipDepress", "upperLipRollIn", "lowerLipRollIn", "lipPress", "mouthCornerPull", "mouthCornerDepress" };
                string[] targets = { "mouthUpperLipRaise", "mouthLowerLipDepress", "mouthUpperLipRollIn", "mouthLowerLipRollIn", "mouthLipsPress", "mouthCornerPull", "mouthCornerDepress" };
                for (int i=0;i<sources.Length;++i) profile.Bindings.Add(new FacialRigBinding { Source=sources[i], Target="CTRL_expressions_"+targets[i]+side });
                profile.Bindings.Add(new FacialRigBinding { Source = "lipStretch", Target = "CTRL_expressions_mouthStretch" + side });
                profile.Bindings.Add(new FacialRigBinding { Source = "lowerLipBite", Target = "CTRL_expressions_mouthLowerLipBite" + side });
                profile.Bindings.Add(new FacialRigBinding { Source = "lowerLipRollOut", Target = "CTRL_expressions_mouthLowerLipRollOut" + side });
                foreach (string region in new[] { "D", "U" })
                {
                    profile.Bindings.Add(new FacialRigBinding { Source = "lipPurse", Target = "CTRL_expressions_mouthLipsPurse" + region + side });
                    profile.Bindings.Add(new FacialRigBinding { Source = "lipClose", Target = "CTRL_expressions_mouthLipsTogether" + region + side });
                    profile.Bindings.Add(new FacialRigBinding { Source = "lipRound", Target = "CTRL_expressions_mouthFunnel" + region + side });
                }
            }
            profile.Validate(); return profile;
        }
        /// <summary>Samples the preview profile, upper-face audition and optional character calibration into named FDS controls. A native RigLogic host performs deformation.</summary>
        public static Dictionary<string, double> EvaluatePreview(FacialAnimation animation, double seconds, IDictionary<string, double> audition, FacialRigProfile calibration)
        {return EvaluatePreview(animation,seconds,audition,calibration,null);}

        /// <summary>Samples independent speech/manual and generated-direction sources for OdysseyDNA graphs. Existing combined preview remains authoritative for legacy playback.</summary>
        public static Dictionary<string,Dictionary<string,double>> EvaluateGraphLayers(FacialAnimation animation,double seconds,IDictionary<string,double> audition,FacialRigProfile calibration,IDictionary<string,double> preview)
        {
            var result=new Dictionary<string,Dictionary<string,double>>();
            result["Speech"]=EvaluatePreview(Expressions.LipSyncDirectionAuthoring.Partition(animation,false,preview),seconds,audition,calibration,preview);
            var directions=Expressions.LipSyncDirectionAuthoring.Partition(animation,true,preview);
            result["Directions"]=new Dictionary<string,double>();
            if(Expressions.LipSyncDirectionAuthoring.Enabled(animation)) Expressions.FacialLayerAuthoring.Apply(directions,seconds,result["Directions"],null);
            return result;
        }
        /// <summary>Returns the most recently started structured direction cue. Legacy recordings remain available through sampled direction curves.</summary>
        public static Dictionary<string,object> CurrentDirectionCue(FacialAnimation animation,double seconds,IDictionary<string,double> preview)
        {
            if(animation==null||!Expressions.LipSyncDirectionAuthoring.Enabled(animation))return null;
            FacialDirectionCue selected=null;
            foreach(var cue in animation.DirectionCues)if(cue.Start<=seconds&&(selected==null||cue.Start>=selected.Start))selected=cue;
            if(selected==null)return null;
            var from=new FacialAnimation{Duration=animation.Duration};var pose=new FacialAnimation{Duration=animation.Duration};
            var labels=new Dictionary<string,string>();
            foreach(var control in Expressions.FacialLayerAuthoring.Controls)
            {
                double target;if(!selected.Pose.TryGetValue(control.Positive.Id,out target))continue;
                string[] names=Expressions.FacialLayerAuthoring.ControlChannels(control);
                if(!animation.Curves.Exists(delegate(FacialCurve c){return c.Channel=="ODYSSEY_direction_"+control.Positive.Id;}))continue;
                if(animation.Curves.Exists(delegate(FacialCurve c){return Array.IndexOf(names,c.Channel)>=0&&(c.Manual||c.Locked);}))continue;
                if(preview!=null&&(preview.ContainsKey(control.Positive.WeightChannel)||(control.Negative!=null&&preview.ContainsKey(control.Negative.WeightChannel))))continue;
                double initial;selected.From.TryGetValue(control.Positive.Id,out initial);
                Expressions.FacialLayerAuthoring.SetControlKey(from,control,0,control.Negative==null?initial:(initial+1)/2,true,FacialInterpolation.Constant);
                Expressions.FacialLayerAuthoring.SetControlKey(pose,control,0,control.Negative==null?target:(target+1)/2,true,FacialInterpolation.Constant);
                labels[control.Positive.Id]=control.Name;
            }
            if(labels.Count==0)return null;
            foreach(var curve in animation.Curves)if(curve.Channel.StartsWith("ODYSSEY_influence_",StringComparison.Ordinal)){from.Curves.Add(curve);pose.Curves.Add(curve);}
            var initialValues=new Dictionary<string,double>();var targetValues=new Dictionary<string,double>();
            Expressions.FacialLayerAuthoring.Apply(from,seconds,initialValues,null);Expressions.FacialLayerAuthoring.Apply(pose,seconds,targetValues,null);
            return new Dictionary<string,object>{{"Character",selected.Character},{"DialogueId",selected.DialogueId},{"Start",selected.Start},{"A",selected.Transition},{"B",selected.Hold},{"C",selected.Release},{"Controls",labels},{"From",initialValues},{"Pose",targetValues}};
        }
        /// <summary>Samples facial and head controls with character calibration, authored expression layers and optional transient preview overrides.</summary>
        /// <param name="animation">Animation to sample, or null to preview controls without an animation.</param>
        /// <param name="seconds">Playback position in seconds.</param>
        /// <param name="audition">Optional normalized upper-face overrides keyed by abstract control name.</param>
        /// <param name="calibration">Optional character-specific rig mapping.</param>
        /// <param name="layerPreview">Optional normalized expression strengths keyed by layer weight-channel name; supplied entries enable their layers for this preview.</param>
        /// <returns>A new dictionary of named FDS and head controls with values in [0,1].</returns>
        /// <remarks>Preview overrides do not modify animation keys. A native RigLogic host performs facial deformation.</remarks>
        public static Dictionary<string, double> EvaluatePreview(FacialAnimation animation, double seconds, IDictionary<string, double> audition, FacialRigProfile calibration,IDictionary<string,double> layerPreview)
        {
            var result = new Dictionary<string, double>(StringComparer.Ordinal);
            if (animation != null) result = CreatePreviewProfile().Evaluate(animation, seconds);
            foreach (var value in Evaluate(animation, seconds, audition)) result[value.Key] = value.Value;
            if (animation != null && calibration != null)
                foreach (var value in calibration.Evaluate(animation, seconds))
                    if (value.Key.StartsWith("CTRL_expressions_", StringComparison.Ordinal)) result[value.Key] = value.Value;
            // Explicit FDS curves have precedence over the approximate abstract speech mapping.
            if (animation != null)
            {
                var bindings = CreatePreviewProfile().Bindings;
                bool authoredLayers=Expressions.FacialLayerAuthoring.HasLayers(animation);
                foreach (var curve in animation.Curves)
                {
                    if(curve.Channel.StartsWith("ODYSSEY_head_",StringComparison.Ordinal)) {if(!curve.RigBaked||curve.Manual||!authoredLayers) result[curve.Channel]=Math.Max(0,Math.Min(1,curve.Evaluate(seconds)));continue;}
                    if (!curve.Channel.StartsWith("CTRL_expressions_", StringComparison.Ordinal)) continue;
                    if(curve.RigBaked&&!curve.Manual&&authoredLayers)continue;
                    bool authoredSource = false;
                    foreach (var binding in bindings) if (binding.Target == curve.Channel)
                    {
                        var source = SourceCurve(animation, binding.Source);
                        if (source != null && source.Manual) authoredSource = true;
                    }
                    // Subsequent abstract/upper-face edits supersede an automatic bake;
                    // an explicitly edited FDS curve remains the artist's final override.
                    if (curve.Manual || !curve.RigBaked || !authoredSource) result[curve.Channel] = Math.Max(0, Math.Min(1, curve.Evaluate(seconds)));
                }
            }
            if (audition != null) foreach (var value in Evaluate(null, seconds, audition)) result[value.Key] = value.Value;
            Expressions.FacialLayerAuthoring.Apply(animation,seconds,result,layerPreview);
            foreach (var value in result)
                if (Double.IsNaN(value.Value) || Double.IsInfinity(value.Value) || value.Value < 0 || value.Value > 1) throw new ArgumentException("Preview controls must be finite and within [0,1].");
            return result;
        }
        /// <summary>Builds a version-one rig profile with exact CTRL_expressions names and explicit joint references.</summary>
        public static FacialRigProfile CreateProfile()
        {
            var profile = new FacialRigProfile { Name = "MetaHuman UE 5.6.1 — eyes and eyebrows", TargetSystem = "MetaHuman/FDS/UE5.6.1" };
            foreach (string side in new[] { "L", "R" })
            {
                foreach (string stem in ControlStems) profile.Bindings.Add(new FacialRigBinding { Source = stem + side, Target = "CTRL_expressions_" + stem + side });
                Bone(profile, side, "ForeheadIn", "Inner brow", "browRaiseIn", "browDown", "browLateral");
                Bone(profile, side, "ForeheadMid", "Middle brow", "browRaiseIn", "browRaiseOuter", "browDown");
                Bone(profile, side, "ForeheadOut", "Outer brow", "browRaiseOuter", "browDown", "browLateral");
                Bone(profile, side, "Eye", "Eyeball", "eyeLookUp", "eyeLookDown", "eyeLookLeft", "eyeLookRight");
                Bone(profile, side, "Pupil", "Pupil", "eyeLookUp", "eyeLookDown", "eyeLookLeft", "eyeLookRight");
                Bone(profile, side, "EyelidUpperA", "Upper lid", "eyeBlink", "eyeWiden", "eyeRelax");
                Bone(profile, side, "EyelidUpperB", "Upper lid", "eyeBlink", "eyeWiden", "eyeRelax");
                Bone(profile, side, "EyelidLowerA", "Lower lid", "eyeBlink", "eyeSquintInner", "eyeCheekRaise");
                Bone(profile, side, "EyelidLowerB", "Lower lid", "eyeBlink", "eyeSquintInner", "eyeCheekRaise");
                Bone(profile, side, "EyeCornerInner", "Inner eye corner", "eyeSquintInner");
                Bone(profile, side, "EyeCornerOuter", "Outer eye corner", "eyeCheekRaise");
            }
            profile.Validate(); return profile;
        }
        private static void Bone(FacialRigProfile profile, string side, string name, string region, params string[] controls)
        {
            var bone = new FacialBoneReference { Name = "FACIAL_" + side + "_" + name, Side = side, Region = region };
            foreach (string control in controls) bone.Controls.Add("CTRL_expressions_" + control + side);
            profile.Bones.Add(bone);
        }
        /// <summary>Samples the verified control vocabulary, including legacy Odyssey upper-face aliases. Preview overrides are transient normalized abstract values.</summary>
        public static Dictionary<string, double> Evaluate(FacialAnimation animation, double seconds, IDictionary<string, double> preview)
        {
            var result = new Dictionary<string, double>(StringComparer.Ordinal);
            foreach (string side in new[] { "L", "R" }) foreach (string stem in ControlStems)
            {
                string name = stem + side; double value = animation == null ? 0 : animation.Evaluate(name, seconds);
                if (animation != null && !animation.Curves.Exists(delegate(FacialCurve curve) { return curve.Channel == name; }))
                {
                    string legacy = stem == "browRaiseIn" || stem == "browRaiseOuter" ? "browUp" + (side == "L" ? "Left" : "Right") :
                        stem == "browDown" ? "browDown" : stem == "eyeWiden" ? "eyeWide" : stem == "eyeSquintInner" ? "eyeSquint" : stem == "eyeCheekRaise" ? "cheekRaise" : "";
                    if (legacy.Length > 0) value = animation.Evaluate(legacy, seconds);
                }
                double overrideValue; if (preview != null && preview.TryGetValue(name, out overrideValue)) value = overrideValue;
                if (Double.IsNaN(value) || Double.IsInfinity(value)) throw new ArgumentException("Non-finite upper-face control.");
                result.Add("CTRL_expressions_" + name, Math.Max(0, Math.Min(1, value)));
            }
            return result;
        }
        /// <summary>Internal legacy alias lookup used when migrating an authored upper-face segment.</summary>
        internal static FacialCurve SourceCurve(FacialAnimation animation,string name)
        {
            var direct=animation.Curves.Find(delegate(FacialCurve curve){return curve.Channel==name;}); if(direct!=null)return direct;
            string side=name.EndsWith("L",StringComparison.Ordinal)?"Left":"Right";
            string alias=name.StartsWith("browRaiseIn",StringComparison.Ordinal)||name.StartsWith("browRaiseOuter",StringComparison.Ordinal)?"browUp"+side:
                name.StartsWith("browDown",StringComparison.Ordinal)?"browDown":name.StartsWith("eyeWiden",StringComparison.Ordinal)?"eyeWide":
                name.StartsWith("eyeSquintInner",StringComparison.Ordinal)?"eyeSquint":name.StartsWith("eyeCheekRaise",StringComparison.Ordinal)?"cheekRaise":"";
            return animation.Curves.Find(delegate(FacialCurve curve){return curve.Channel==alias;});
        }
    }
}
