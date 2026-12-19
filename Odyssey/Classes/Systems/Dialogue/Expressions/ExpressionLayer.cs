// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using Odyssey.Classes.Systems.Dialogue.Animation;

namespace Odyssey.Classes.Systems.Dialogue.Expressions
{
    /// <summary>One keyable authoring layer. Strength and enabled state are ordinary manual curves.</summary>
    public sealed class FacialLayerDefinition
    {
        /// <summary>Stable layer identifier.</summary>
        public string Id { get; set; }
        /// <summary>Display name for the layer.</summary>
        public string Name { get; set; }
        /// <summary>Authoring section containing the layer.</summary>
        public string Group { get; set; }
        /// <summary>Normalized target-control contributions at full strength.</summary>
        public Dictionary<string,double> Pose { get; set; }
        /// <summary>Manual curve storing layer intensity.</summary>
        public string WeightChannel { get { return "ODYSSEY_layer_"+Id; } }
        /// <summary>Constant curve storing the enabled state.</summary>
        public string EnabledChannel { get { return WeightChannel+"_enabled"; } }
    }
    /// <summary>Reusable layer vocabulary and composition shared by generation, preview and export.</summary>
    public static class FacialLayerAuthoring
    {
        private static readonly List<FacialLayerDefinition> definitions=Build();
        private static readonly System.Collections.ObjectModel.ReadOnlyCollection<FacialLayerDefinition> readOnlyDefinitions=definitions.AsReadOnly();
        /// <summary>Installed layer definitions shared by authoring and evaluation.</summary>
        public static System.Collections.ObjectModel.ReadOnlyCollection<FacialLayerDefinition> Definitions { get {return readOnlyDefinitions;} }
        /// <summary>Whether the animation contains authored layer controls.</summary>
        public static bool HasLayers(FacialAnimation animation) {return animation!=null&&animation.Curves.Exists(delegate(FacialCurve c){return c.Channel.StartsWith("ODYSSEY_layer_",StringComparison.Ordinal);});}
        /// <summary>Samples the layer intensity at the supplied time.</summary>
        public static double Strength(FacialAnimation animation,FacialLayerDefinition definition,double time) {return animation==null?0:animation.Evaluate(definition.WeightChannel,time);}
        /// <summary>Samples the layer enabled state at the supplied time.</summary>
        public static bool Enabled(FacialAnimation animation,FacialLayerDefinition definition,double time) {return animation!=null&&animation.Evaluate(definition.EnabledChannel,time)>=.5;}
        /// <summary>Writes validated manual intensity and enabled keys, preserving locked tracks.</summary>
        public static void SetKey(FacialAnimation animation,FacialLayerDefinition definition,double time,double strength,bool enabled,FacialInterpolation interpolation)
        {
            if(!Enum.IsDefined(typeof(FacialInterpolation),interpolation)||animation==null||definition==null||!definitions.Contains(definition)||double.IsNaN(time)||double.IsInfinity(time)||time<0||time>animation.Duration||double.IsNaN(strength)||double.IsInfinity(strength)||strength<0||strength>1)throw new ArgumentException("Invalid expression key.");
            foreach(string name in new[]{definition.WeightChannel,definition.EnabledChannel}){var existing=animation.Curves.Find(delegate(FacialCurve c){return c.Channel==name;});if(existing!=null&&existing.Locked)throw new InvalidOperationException("This expression track is locked.");}
            Insert(animation,definition.WeightChannel,time,strength,interpolation);Insert(animation,definition.EnabledChannel,time,enabled?1:0,FacialInterpolation.Constant);
        }
        private static void Insert(FacialAnimation animation,string channel,double time,double value,FacialInterpolation mode)
        {
            var curve=animation.Curves.Find(delegate(FacialCurve c){return c.Channel==channel;});
            if(curve==null){curve=new FacialCurve{Channel=channel,Manual=true};animation.Curves.Add(curve);if(time>0)curve.Keys.Add(new FacialKey{Time=0,Value=0,Interpolation=FacialInterpolation.Constant});}
            curve.Manual=true;var key=curve.Keys.Find(delegate(FacialKey k){return Math.Abs(k.Time-time)<1e-8;});
            if(key==null){key=new FacialKey{Time=time};curve.Keys.Add(key);curve.Keys.Sort(delegate(FacialKey a,FacialKey b){return a.Time.CompareTo(b.Time);});}
            key.Value=value;key.Interpolation=mode;
        }
        /// <summary>Composes keyed layers and optional transient audition into evaluated controls.</summary>
        public static void Apply(FacialAnimation animation,double time,Dictionary<string,double> controls,IDictionary<string,double> preview)
        {
            double neutral=0;
            foreach(var definition in definitions)
            {
                if((animation!=null&&animation.Curves.Exists(delegate(FacialCurve c){return c.Channel==definition.WeightChannel;}))||(preview!=null&&preview.ContainsKey(definition.WeightChannel)))
                    foreach(var pose in definition.Pose)if(!controls.ContainsKey(pose.Key))controls.Add(pose.Key,0);
                double strength=Strength(animation,definition,time),audition;
                bool enabled=Enabled(animation,definition,time);
                if(preview!=null&&preview.TryGetValue(definition.WeightChannel,out audition)){strength=audition;enabled=true;}
                if(!enabled||strength<=0)continue;
                if(definition.Id=="Neutral"){neutral=strength;continue;}
                foreach(var pose in definition.Pose){double current;controls.TryGetValue(pose.Key,out current);controls[pose.Key]=Math.Max(0,Math.Min(1,current+pose.Value*strength));}
            }
            if(neutral>0)foreach(string key in new List<string>(controls.Keys))if(key.StartsWith("CTRL_expressions_",StringComparison.Ordinal))controls[key]*=1-neutral;
        }
        private static List<FacialLayerDefinition> Build()
        {
            var result=new List<FacialLayerDefinition>();
            foreach(FacialEmotion emotion in Enum.GetValues(typeof(FacialEmotion))){var pose=new Dictionary<string,double>();foreach(var p in UpperFaceAuthoring.Preset(emotion,1))if(p.Value!=0)pose.Add("CTRL_expressions_"+p.Key,p.Value);result.Add(new FacialLayerDefinition{Id=emotion.ToString(),Name=emotion.ToString(),Group="Face",Pose=pose});}
            string[] groups={"Eyes","Eyelids","Brows","Mouth","Jaw","Cheek","Forehead"};
            string[][] stems={new[]{"eyeLookLeft","eyeLookRight","eyeLookUp","eyeLookDown"},new[]{"eyeBlink","eyeWiden","eyeSquintInner","eyeRelax"},new[]{"browRaiseIn","browRaiseOuter","browDown","browLateral"},new[]{"mouthCornerPull","mouthCornerDepress","mouthUpperLipRaise","mouthLowerLipDepress","mouthStretch","mouthLipsPress","mouthUpperLipRollIn","mouthLowerLipRollIn"},new[]{"jawOpen"},new[]{"eyeCheekRaise"},new[]{"browRaiseIn","browRaiseOuter"}};
            for(int i=0;i<groups.Length;++i)foreach(string stem in stems[i])foreach(string side in stem=="jawOpen"?new[]{""}:new[]{"L","R"})result.Add(new FacialLayerDefinition{Id=groups[i]+"_"+stem+side,Name=Label(stem)+(side==""?"":side=="L"?" left":" right"),Group=groups[i],Pose=new Dictionary<string,double>{{"CTRL_expressions_"+stem+side,1}}});
            foreach(string group in new[]{"Head Position","Head Direction","Head Angle"})foreach(string name in group=="Head Position"?new[]{"Left","Right","Up","Down","Forward","Back"}:group=="Head Direction"?new[]{"Look left","Look right","Look up","Look down"}:new[]{"Tilt left","Tilt right"})
            {string id=group.Replace(" ","")+"_"+name.Replace(" ","");result.Add(new FacialLayerDefinition{Id=id,Name=name,Group=group,Pose=new Dictionary<string,double>{{"ODYSSEY_head_"+id,1}}});}
            return result;
        }
        private static string Label(string value){var text=System.Text.RegularExpressions.Regex.Replace(value,"([a-z])([A-Z])","$1 $2");return char.ToUpperInvariant(text[0])+text.Substring(1);}
    }
    /// <summary>Emotion vocabulary, deliberately separate from vocal delivery.</summary>
    public enum FacialEmotion
    {
        /// <summary>Neutral expression.</summary>
        Neutral,
        /// <summary>Happy expression.</summary>
        Happy,
        /// <summary>Sad expression.</summary>
        Sad,
        /// <summary>Angry expression.</summary>
        Angry,
        /// <summary>Afraid expression.</summary>
        Afraid,
        /// <summary>Surprised expression.</summary>
        Surprised,
        /// <summary>Disgusted expression.</summary>
        Disgusted,
        /// <summary>Confused expression.</summary>
        Confused,
        /// <summary>Suspicious expression.</summary>
        Suspicious,
        /// <summary>Concerned expression.</summary>
        Concerned,
        /// <summary>Determined expression.</summary>
        Determined,
        /// <summary>Sarcastic expression.</summary>
        Sarcastic,
        /// <summary>Hostile expression.</summary>
        Hostile,
        /// <summary>Calm expression.</summary>
        Calm,
        /// <summary>Excited expression.</summary>
        Excited,
        /// <summary>Exhausted expression.</summary>
        Exhausted,
        /// <summary>Distressed expression.</summary>
        Distressed
    }
    /// <summary>One upper-face expression envelope. Speech articulation channels are excluded.</summary>
    public sealed class ExpressionLayer
    {
        /// <summary>Creates a neutral layer with quarter-second transitions.</summary>
        public ExpressionLayer() { Intensity = 0.5; Transition = 0.25; }
        /// <summary>Emotional state.</summary>
        public FacialEmotion Emotion { get; set; }
        /// <summary>Strength in [0,1].</summary>
        public double Intensity { get; set; }
        /// <summary>Layer onset in seconds.</summary>
        public double Start { get; set; }
        /// <summary>Layer ending in seconds.</summary>
        public double End { get; set; }
        /// <summary>Attack/release duration, in seconds.</summary>
        public double Transition { get; set; }
        /// <summary>Validates the expression envelope against the animation duration.</summary>
        public void Validate(double duration)
        {
            if (!Enum.IsDefined(typeof(FacialEmotion),Emotion) || !Finite(Intensity) || Intensity<0 || Intensity>1 || !Finite(Start) || !Finite(End) || Start<0 || End<Start || End>duration || !Finite(Transition) || Transition<0)
                throw new FormatException("Invalid expression layer.");
        }
        private static bool Finite(double value) { return !Double.IsNaN(value) && !Double.IsInfinity(value); }
    }
    /// <summary>Stylized upper-face expression defaults intended for artist calibration, not emotion inference.</summary>
    public static class ExpressionComposer
    {
        /// <summary>Adds independently editable upper-face curves, preserving manually edited/locked channels.</summary>
        /// <remarks>Only brow/eye/cheek/nose channels are touched; jaw, lips and tongue remain authoritative.</remarks>
        public static void Apply(FacialAnimation animation, IList<ExpressionLayer> layers)
        {
            if (animation == null || layers == null) throw new ArgumentNullException("animation"); animation.Validate();
            if (layers.Count > 256) throw new ArgumentException("Expression layer budget exceeded.");
            foreach(var layer in layers) { if(layer==null) throw new FormatException("Null expression layer.");layer.Validate(animation.Duration); }
            string[] channels={"browUpLeft","browUpRight","browDown","eyeWide","eyeSquint","cheekRaise","noseWrinkle"};
            var generated=new List<FacialCurve>(); int frames=(int)Math.Ceiling(animation.Duration*animation.FramesPerSecond);
            if((long)(frames+1)*channels.Length>2000000) throw new ArgumentException("Expression key budget exceeded.");
            foreach(string channel in channels)
            {
                FacialCurve previous=animation.Curves.Find(delegate(FacialCurve existing){return existing.Channel==channel;});
                if(previous!=null && (previous.Manual || previous.Locked)) continue;
                var curve=new FacialCurve {Channel=channel};
                for(int frame=0;frame<=frames;++frame)
                {
                    double time=Math.Min(animation.Duration,(double)frame/animation.FramesPerSecond),value=0;
                    foreach(var layer in layers)
                    {
                        if(time<layer.Start || time>layer.End)continue;
                        double blend=layer.Transition==0?1:Math.Min(Smooth((time-layer.Start)/layer.Transition),Smooth((layer.End-time)/layer.Transition));
                        value+=Pose(layer.Emotion,channel)*layer.Intensity*blend;
                    }
                    curve.Keys.Add(new FacialKey{Time=time,Value=Math.Max(0,Math.Min(1,value)),Interpolation=FacialInterpolation.Linear});
                }
                generated.Add(curve);
            }
            // Validate a candidate before committing replacement curves to the caller's document.
            var candidate=new FacialAnimation {Format=animation.Format,Version=animation.Version,DialogueId=animation.DialogueId,Duration=animation.Duration,FramesPerSecond=animation.FramesPerSecond};
            foreach(var curve in animation.Curves) if(!generated.Exists(delegate(FacialCurve next){return next.Channel==curve.Channel;})) candidate.Curves.Add(curve);
            candidate.Curves.AddRange(generated);candidate.Validate();animation.Curves=candidate.Curves;
        }
        private static double Smooth(double x) {x=Math.Max(0,Math.Min(1,x));return x*x*(3-2*x);}
        private static double Pose(FacialEmotion emotion,string channel)
        {
            switch(emotion)
            {
                case FacialEmotion.Happy: return channel=="cheekRaise"?0.8:channel=="eyeSquint"?0.3:0;
                case FacialEmotion.Sad: return channel=="browUpLeft"||channel=="browUpRight"?0.5:0;
                case FacialEmotion.Angry: case FacialEmotion.Hostile: return channel=="browDown"?0.9:channel=="eyeSquint"?0.4:0;
                case FacialEmotion.Afraid: return channel=="eyeWide"?0.9:channel.StartsWith("browUp")?0.7:0;
                case FacialEmotion.Surprised: return channel=="eyeWide"||channel.StartsWith("browUp")?1:0;
                case FacialEmotion.Disgusted: return channel=="noseWrinkle"?1:channel=="eyeSquint"?0.4:0;
                case FacialEmotion.Confused: return channel=="browUpLeft"?0.7:channel=="browDown"?0.2:0;
                case FacialEmotion.Suspicious: return channel=="browUpRight"?0.4:channel=="eyeSquint"?0.6:0;
                case FacialEmotion.Concerned: return channel.StartsWith("browUp")?0.4:channel=="eyeWide"?0.2:0;
                case FacialEmotion.Determined: return channel=="browDown"?0.5:channel=="eyeSquint"?0.3:0;
                case FacialEmotion.Sarcastic: return channel=="browUpRight"?0.8:channel=="cheekRaise"?0.3:0;
                case FacialEmotion.Calm: return channel=="eyeSquint"?0.15:0;
                case FacialEmotion.Excited: return channel=="cheekRaise"?0.9:channel=="eyeWide"?0.6:channel.StartsWith("browUp")?0.5:0;
                case FacialEmotion.Exhausted: return channel=="eyeSquint"?0.7:0;
                case FacialEmotion.Distressed: return channel=="browDown"?0.5:channel.StartsWith("browUp")?0.4:channel=="eyeWide"?0.5:0;
                default:return 0;
            }
        }
    }
}
