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
    /// <summary>A user-facing axis backed by one or two existing animation layers.</summary>
    public sealed class FacialControlDefinition
    {
        /// <summary>Positive endpoint, or intensity layer for a one-way control.</summary>
        public FacialLayerDefinition Positive { get; set; }
        /// <summary>Negative endpoint; null when the rig has no opposing expression.</summary>
        public FacialLayerDefinition Negative { get; set; }
        /// <summary>Human-readable endpoint names.</summary>
        public string Name { get; set; }
        /// <summary>Maps a normalized slider position to its positive strength.</summary>
        public double PositiveStrength(double position) { return Negative==null?position:Math.Max(0,position*2-1); }
        /// <summary>Maps a normalized slider position to its negative strength.</summary>
        public double NegativeStrength(double position) { return Negative==null?0:Math.Max(0,1-position*2); }
    }
    /// <summary>Reusable layer vocabulary and composition shared by generation, preview and export.</summary>
    public static class FacialLayerAuthoring
    {
        private static readonly List<FacialLayerDefinition> definitions=Build();
        private static readonly System.Collections.ObjectModel.ReadOnlyCollection<FacialLayerDefinition> readOnlyDefinitions=definitions.AsReadOnly();
        /// <summary>Installed layer definitions shared by authoring and evaluation.</summary>
        public static System.Collections.ObjectModel.ReadOnlyCollection<FacialLayerDefinition> Definitions { get {return readOnlyDefinitions;} }
        private static readonly System.Collections.ObjectModel.ReadOnlyCollection<FacialControlDefinition> controls=BuildControls().AsReadOnly();
        /// <summary>Compact controls. Existing channel names remain unchanged for saved animations.</summary>
        public static System.Collections.ObjectModel.ReadOnlyCollection<FacialControlDefinition> Controls { get {return controls;} }
        /// <summary>Marks curves authored as one centered axis without changing legacy layer mixtures.</summary>
        public static string AxisChannel(FacialControlDefinition control) {return "ODYSSEY_axis_"+control.Positive.Id;}
        /// <summary>Tracks owned by a control, used for atomic key insertion, deletion and undo.</summary>
        public static string[] ControlChannels(FacialControlDefinition control)
        {var names=new List<string>();foreach(var d in new[]{control.Positive,control.Negative})if(d!=null){names.Add(d.WeightChannel);names.Add(d.EnabledChannel);}if(control.Negative!=null)names.Add(AxisChannel(control));return names.ToArray();}
        /// <summary>Keys both endpoints atomically, including the centered-axis evaluation marker.</summary>
        public static void SetControlKey(FacialAnimation animation,FacialControlDefinition control,double time,double position,bool enabled,FacialInterpolation mode)
        { SetControlKey(animation,control,time,position,enabled,mode,false); }
        private static void SetControlKey(FacialAnimation animation,FacialControlDefinition control,double time,double position,bool enabled,FacialInterpolation mode,bool autoKeyed)
        {
            if(animation==null||control==null||!controls.Contains(control)||double.IsNaN(position)||double.IsInfinity(position)||position<0||position>1)throw new ArgumentException("Invalid expression control key.");
            foreach(string name in ControlChannels(control)){var curve=animation.Curves.Find(delegate(FacialCurve c){return c.Channel==name;});if(curve!=null&&curve.Locked)throw new InvalidOperationException("This expression track is locked.");}
            SetKey(animation,control.Positive,time,control.PositiveStrength(position),enabled,mode,autoKeyed);
            if(control.Negative!=null){SetKey(animation,control.Negative,time,control.NegativeStrength(position),enabled,mode,autoKeyed);Insert(animation,AxisChannel(control),0,1,FacialInterpolation.Constant);}
        }
        /// <summary>Auto Key preserves existing animation and establishes neutral frame-zero values for new tracks.</summary>
        public static void SetAutoKey(FacialAnimation animation,FacialControlDefinition control,double time,double position,bool enabled,FacialInterpolation mode)
        { SetFrameKey(animation,control,time,position,enabled,mode,true); }
        /// <summary>Replace a control frame, distinguishing explicit pose insertion from Auto Key recording.</summary>
        public static void SetFrameKey(FacialAnimation animation,FacialControlDefinition control,double time,double position,bool enabled,FacialInterpolation mode,bool autoKeyed)
        {
            if(animation==null||control==null||!controls.Contains(control)||double.IsNaN(time)||double.IsInfinity(time)||time<0||time>animation.Duration||animation.FramesPerSecond<=0||double.IsNaN(position)||double.IsInfinity(position)||position<0||position>1||!Enum.IsDefined(typeof(FacialInterpolation),mode))throw new ArgumentException("Invalid Auto Key time, value or control.");
            foreach(string name in ControlChannels(control)){var curve=animation.Curves.Find(delegate(FacialCurve c){return c.Channel==name;});if(curve!=null&&curve.Locked)throw new InvalidOperationException("This expression track is locked.");}
            time=Math.Min(animation.Duration,Math.Round(time*animation.FramesPerSecond)/animation.FramesPerSecond);
            foreach(var definition in new[]{control.Positive,control.Negative})if(definition!=null)
                foreach(string name in new[]{definition.WeightChannel,definition.EnabledChannel})
                {
                    var curve=animation.Curves.Find(delegate(FacialCurve c){return c.Channel==name;});
                    if(curve==null){curve=new FacialCurve{Channel=name,Manual=true};animation.Curves.Add(curve);}
                    if(curve.Keys.Count==0&&time>0)curve.Keys.Add(new FacialKey{Time=0,Value=name==definition.EnabledChannel&&enabled?1:0,Interpolation=name==definition.EnabledChannel?FacialInterpolation.Constant:mode});
                    // Replace a key in the selected frame rather than creating almost coincident keys.
                    curve.Keys.RemoveAll(delegate(FacialKey key){return Math.Abs(key.Time-time)<.5/animation.FramesPerSecond+1e-9;});
                }
            SetControlKey(animation,control,time,position,enabled,mode,autoKeyed);
        }
        /// <summary>Stable, ordinary manual curve containing an influence strength.</summary>
        public static string InfluenceChannel(FacialLayerDefinition source,FacialLayerDefinition target) {return "ODYSSEY_influence_"+source.Id+"__"+target.Id;}
        /// <summary>All channels owned by a directed control influence, including reverse polarity.</summary>
        public static string[] InfluenceChannels(FacialControlDefinition source,FacialControlDefinition target)
        {
            var result=new List<string>();foreach(var s in new[]{source.Positive,source.Negative})foreach(var t in new[]{target.Positive,target.Negative})if(s!=null&&t!=null)result.Add(InfluenceChannel(s,t));return result.ToArray();
        }
        /// <summary>Creates a bounded, non-recursive influence; negative amounts reverse a bipolar target.</summary>
        public static Dictionary<string,FacialCurve> InfluenceCurves(FacialControlDefinition source,FacialControlDefinition target,double amount)
        {
            if(source==null||target==null||source==target||double.IsNaN(amount)||double.IsInfinity(amount)||Math.Abs(amount)>1||(amount<0&&target.Negative==null))throw new ArgumentException("Invalid expression influence.");
            var result=new Dictionary<string,FacialCurve>();foreach(string channel in InfluenceChannels(source,target))result[channel]=null;
            if(amount==0)return result;
            AddInfluence(result,source.Positive,amount>0?target.Positive:target.Negative,Math.Abs(amount));
            if(source.Negative!=null&&target.Negative!=null)AddInfluence(result,source.Negative,amount>0?target.Negative:target.Positive,Math.Abs(amount));
            return result;
        }
        private static void AddInfluence(Dictionary<string,FacialCurve> result,FacialLayerDefinition source,FacialLayerDefinition target,double amount)
        {string channel=InfluenceChannel(source,target);result[channel]=new FacialCurve{Channel=channel,Manual=true,Keys=new List<FacialKey>{new FacialKey{Time=0,Value=amount,Interpolation=FacialInterpolation.Constant}}};}
        /// <summary>Keys every direction of a relationship without discarding other animation keys.</summary>
        public static void SetInfluenceKey(FacialAnimation animation,FacialControlDefinition source,FacialControlDefinition target,double time,double amount,FacialInterpolation mode)
        { SetInfluenceKey(animation,source,target,time,amount,mode,false); }
        /// <summary>Record the origin of a frame-snapped influence key.</summary>
        public static void SetInfluenceKey(FacialAnimation animation,FacialControlDefinition source,FacialControlDefinition target,double time,double amount,FacialInterpolation mode,bool autoKeyed)
        {
            var values=InfluenceCurves(source,target,amount);
            if(animation==null||double.IsNaN(time)||double.IsInfinity(time)||time<0||time>animation.Duration||animation.FramesPerSecond<=0||!Enum.IsDefined(typeof(FacialInterpolation),mode))throw new ArgumentException("Invalid influence key time or interpolation.");
            foreach(string channel in values.Keys){var curve=animation.Curves.Find(delegate(FacialCurve c){return c.Channel==channel;});if(curve!=null&&curve.Locked)throw new InvalidOperationException("This influence track is locked.");}
            time=Math.Min(animation.Duration,Math.Round(time*animation.FramesPerSecond)/animation.FramesPerSecond);
            foreach(var value in values)
            {
                var curve=animation.Curves.Find(delegate(FacialCurve c){return c.Channel==value.Key;});
                if(curve!=null)curve.Keys.RemoveAll(delegate(FacialKey k){return Math.Abs(k.Time-time)<.5/animation.FramesPerSecond+1e-9;});
                Insert(animation,value.Key,time,value.Value==null?0:value.Value.Evaluate(0),mode,autoKeyed);
            }
        }
        /// <summary>Whether the animation contains authored layer controls.</summary>
        public static bool HasLayers(FacialAnimation animation) {return animation!=null&&animation.Curves.Exists(delegate(FacialCurve c){return c.Channel.StartsWith("ODYSSEY_layer_",StringComparison.Ordinal);});}
        /// <summary>Samples the layer intensity at the supplied time.</summary>
        public static double Strength(FacialAnimation animation,FacialLayerDefinition definition,double time) {return animation==null?0:animation.Evaluate(definition.WeightChannel,time);}
        /// <summary>Samples the layer enabled state at the supplied time.</summary>
        public static bool Enabled(FacialAnimation animation,FacialLayerDefinition definition,double time) {return animation!=null&&animation.Evaluate(definition.EnabledChannel,time)>=.5;}
        /// <summary>Writes validated manual intensity and enabled keys, preserving locked tracks.</summary>
        public static void SetKey(FacialAnimation animation,FacialLayerDefinition definition,double time,double strength,bool enabled,FacialInterpolation interpolation)
        { SetKey(animation,definition,time,strength,enabled,interpolation,false); }
        private static void SetKey(FacialAnimation animation,FacialLayerDefinition definition,double time,double strength,bool enabled,FacialInterpolation interpolation,bool autoKeyed)
        {
            if(!Enum.IsDefined(typeof(FacialInterpolation),interpolation)||animation==null||definition==null||!definitions.Contains(definition)||double.IsNaN(time)||double.IsInfinity(time)||time<0||time>animation.Duration||double.IsNaN(strength)||double.IsInfinity(strength)||strength<0||strength>1)throw new ArgumentException("Invalid expression key.");
            foreach(string name in new[]{definition.WeightChannel,definition.EnabledChannel}){var existing=animation.Curves.Find(delegate(FacialCurve c){return c.Channel==name;});if(existing!=null&&existing.Locked)throw new InvalidOperationException("This expression track is locked.");}
            Insert(animation,definition.WeightChannel,time,strength,interpolation,autoKeyed);Insert(animation,definition.EnabledChannel,time,enabled?1:0,FacialInterpolation.Constant,autoKeyed);
        }
        private static void Insert(FacialAnimation animation,string channel,double time,double value,FacialInterpolation mode,bool autoKeyed=false)
        {
            var curve=animation.Curves.Find(delegate(FacialCurve c){return c.Channel==channel;});
            if(curve==null){curve=new FacialCurve{Channel=channel,Manual=true};animation.Curves.Add(curve);if(time>0)curve.Keys.Add(new FacialKey{Time=0,Value=0,Interpolation=FacialInterpolation.Constant});}
            curve.Manual=true;var key=curve.Keys.Find(delegate(FacialKey k){return Math.Abs(k.Time-time)<1e-8;});
            if(key==null){key=new FacialKey{Time=time};curve.Keys.Add(key);curve.Keys.Sort(delegate(FacialKey a,FacialKey b){return a.Time.CompareTo(b.Time);});}
            key.Value=value;key.Interpolation=mode;key.AutoKeyed=autoKeyed;
        }
        /// <summary>Composes keyed layers and optional transient audition into evaluated controls.</summary>
        public static void Apply(FacialAnimation animation,double time,Dictionary<string,double> controls,IDictionary<string,double> preview)
        {
            double neutral=0;var weights=new Dictionary<string,double>();var affected=new HashSet<string>();
            var curves=new Dictionary<string,FacialCurve>();if(animation!=null)foreach(var curve in animation.Curves)curves[curve.Channel]=curve;
            var muted=LipSyncDirectionAuthoring.MutedChannels(animation);
            foreach(var definition in definitions)
            {
                FacialCurve weight,enabled;double audition;
                double strength=curves.TryGetValue(definition.WeightChannel,out weight)&&curves.TryGetValue(definition.EnabledChannel,out enabled)&&enabled.Evaluate(time)>=.5?weight.Evaluate(time):0;
                if(muted.Contains(definition.WeightChannel))strength=0;
                if(preview!=null&&preview.TryGetValue(definition.WeightChannel,out audition))strength=audition;
                weights[definition.Id]=strength;if(weight!=null||(preview!=null&&preview.ContainsKey(definition.WeightChannel)))affected.Add(definition.Id);
            }
            NormalizeAxes(weights,curves,null);
            // Read only the original source weights: cycles and chains cannot amplify recursively.
            var contributions=new Dictionary<string,double>();
            var influenceValues=new Dictionary<string,double>();
            foreach(var curve in curves.Values)if(curve.Channel.StartsWith("ODYSSEY_influence_",StringComparison.Ordinal))influenceValues[curve.Channel]=curve.Evaluate(time);
            if(preview!=null)foreach(var value in preview)if(value.Key.StartsWith("ODYSSEY_influence_",StringComparison.Ordinal)&&!double.IsNaN(value.Value)&&!double.IsInfinity(value.Value))influenceValues[value.Key]=Math.Max(0,Math.Min(1,value.Value));
            foreach(var influence in influenceValues)
            {
                string[] pair=influence.Key.Substring(18).Split(new[]{"__"},StringSplitOptions.None);double source;
                if(pair.Length!=2||!weights.TryGetValue(pair[0],out source)||!weights.ContainsKey(pair[1]))continue;
                double current;contributions.TryGetValue(pair[1],out current);contributions[pair[1]]=current+source*influence.Value;affected.Add(pair[1]);
            }
            foreach(var pair in contributions)weights[pair.Key]=Math.Min(1,weights[pair.Key]+pair.Value);
            NormalizeAxes(weights,curves,contributions);
            foreach(var definition in definitions)
            {
                if(affected.Contains(definition.Id))
                    foreach(var pose in definition.Pose)if(!controls.ContainsKey(pose.Key))controls.Add(pose.Key,0);
                double strength=weights[definition.Id];
                if(strength<=0)continue;
                if(definition.Id=="Neutral"){neutral=strength;continue;}
                foreach(var pose in definition.Pose){double current;controls.TryGetValue(pose.Key,out current);controls[pose.Key]=Math.Max(0,Math.Min(1,current+pose.Value*strength));}
            }
            if(neutral>0)foreach(string key in new List<string>(controls.Keys))if(key.StartsWith("CTRL_expressions_",StringComparison.Ordinal))controls[key]*=1-neutral;
        }
        private static void NormalizeAxes(Dictionary<string,double> weights,Dictionary<string,FacialCurve> curves,Dictionary<string,double> influences)
        {
            foreach(var control in controls)if(control.Negative!=null&&(curves.ContainsKey(AxisChannel(control))||(influences!=null&&(influences.ContainsKey(control.Positive.Id)||influences.ContainsKey(control.Negative.Id)))))
            {double value=weights[control.Positive.Id]-weights[control.Negative.Id];weights[control.Positive.Id]=Math.Max(0,value);weights[control.Negative.Id]=Math.Max(0,-value);}
        }
        private static List<FacialLayerDefinition> Build()
        {
            var result=new List<FacialLayerDefinition>();
            foreach(FacialEmotion emotion in Enum.GetValues(typeof(FacialEmotion))){var pose=new Dictionary<string,double>();foreach(var p in UpperFaceAuthoring.Preset(emotion,1))if(p.Value!=0)pose.Add("CTRL_expressions_"+p.Key,p.Value);AddFaceArticulation(pose,emotion);result.Add(new FacialLayerDefinition{Id=emotion.ToString(),Name=emotion.ToString(),Group="Face",Pose=pose});}
            string[] groups={"Eyes","Eyelids","Brows","Mouth","Jaw","Cheek","Forehead","Ears"};
            string[][] stems={new[]{"eyeLookLeft","eyeLookRight","eyeLookUp","eyeLookDown"},new[]{"eyeBlink","eyeWiden","eyeSquintInner","eyeRelax"},new[]{"browRaiseIn","browRaiseOuter","browDown","browLateral"},new[]{"mouthCornerPull","mouthCornerDepress","mouthUpperLipRaise","mouthLowerLipDepress","mouthStretch","mouthLipsPress","mouthUpperLipRollIn","mouthLowerLipRollIn"},new[]{"jawOpen"},new[]{"eyeCheekRaise"},new[]{"browRaiseIn","browRaiseOuter"},new[]{"earUp"}};
            for(int i=0;i<groups.Length;++i)foreach(string stem in stems[i])foreach(string side in stem=="jawOpen"?new[]{""}:new[]{"L","R"})result.Add(new FacialLayerDefinition{Id=groups[i]+"_"+stem+side,Name=Label(stem)+(side==""?"":side=="L"?" left":" right"),Group=groups[i],Pose=new Dictionary<string,double>{{"CTRL_expressions_"+stem+side,1}}});
            foreach(string group in new[]{"Head Position","Head Direction","Head Angle"})foreach(string name in group=="Head Position"?new[]{"Left","Right","Up","Down","Forward","Back"}:group=="Head Direction"?new[]{"Look left","Look right","Look up","Look down"}:new[]{"Tilt left","Tilt right"})
            {string id=group.Replace(" ","")+"_"+name.Replace(" ","");result.Add(new FacialLayerDefinition{Id=id,Name=name,Group=group,Pose=new Dictionary<string,double>{{"ODYSSEY_head_"+id,1}}});}
            return result;
        }
        // Manual Face Expression layers include the lower face. Automatic upper-face
        // direction authoring retains its speech-preserving vocabulary.
        private static void AddFaceArticulation(Dictionary<string,double> pose,FacialEmotion emotion)
        {
            string stem=null;double amount=0;
            switch(emotion)
            {
                case FacialEmotion.Happy: stem="mouthCornerPull";amount=.8;break;
                case FacialEmotion.Sad: case FacialEmotion.Concerned: case FacialEmotion.Distressed: stem="mouthCornerDepress";amount=.5;break;
                case FacialEmotion.Angry: case FacialEmotion.Hostile: case FacialEmotion.Determined: stem="mouthLipsPress";amount=.65;break;
                case FacialEmotion.Afraid: stem="mouthStretch";amount=.5;pose["CTRL_expressions_jawOpen"]=.2;break;
                case FacialEmotion.Surprised: pose["CTRL_expressions_jawOpen"]=.55;break;
                case FacialEmotion.Disgusted: stem="mouthUpperLipRaise";amount=.7;break;
                case FacialEmotion.Excited: stem="mouthCornerPull";amount=.7;pose["CTRL_expressions_jawOpen"]=.25;break;
                case FacialEmotion.Sarcastic: pose["CTRL_expressions_mouthCornerPullR"]=.4;break;
            }
            if(stem!=null){pose["CTRL_expressions_"+stem+"L"]=amount;pose["CTRL_expressions_"+stem+"R"]=amount;}
        }
        private static List<FacialControlDefinition> BuildControls()
        {
            var opposites=new Dictionary<string,string>();
            foreach(string side in new[]{"L","R"})foreach(string pair in new[]{"Eyes_eyeLookRight|Eyes_eyeLookLeft","Eyes_eyeLookUp|Eyes_eyeLookDown","Eyelids_eyeBlink|Eyelids_eyeWiden","Brows_browRaiseIn|Brows_browDown","Mouth_mouthCornerPull|Mouth_mouthCornerDepress"}){string[] ids=pair.Split('|');opposites.Add(ids[0]+side,ids[1]+side);}
            foreach(string pair in new[]{"HeadPosition_Right|HeadPosition_Left","HeadPosition_Up|HeadPosition_Down","HeadPosition_Forward|HeadPosition_Back","HeadDirection_Lookright|HeadDirection_Lookleft","HeadDirection_Lookup|HeadDirection_Lookdown","HeadAngle_Tiltright|HeadAngle_Tiltleft"}){string[] ids=pair.Split('|');opposites.Add(ids[0],ids[1]);}
            var result=new List<FacialControlDefinition>();foreach(var definition in definitions)
            {
                if(opposites.ContainsValue(definition.Id))continue;string opposite;FacialLayerDefinition negative=null;
                if(opposites.TryGetValue(definition.Id,out opposite))negative=definitions.Find(delegate(FacialLayerDefinition d){return d.Id==opposite;});
                string name=negative==null?definition.Name:negative.Name+" / "+definition.Name;
                string side=definition.Id.EndsWith("L",StringComparison.Ordinal)?" (left)":" (right)";
                if(definition.Id.StartsWith("Eyes_eyeLookRight",StringComparison.Ordinal))name="Gaze left / right"+side;
                if(definition.Id.StartsWith("Eyes_eyeLookUp",StringComparison.Ordinal))name="Gaze down / up"+side;
                if(definition.Id.StartsWith("Eyelids_eyeBlink",StringComparison.Ordinal))name="Widen / close eyelid"+side;
                if(definition.Id.StartsWith("Brows_browRaiseIn",StringComparison.Ordinal))name="Lower / raise inner brow"+side;
                if(definition.Id.StartsWith("Mouth_mouthCornerPull",StringComparison.Ordinal))name="Lower / raise mouth corner"+side;
                result.Add(new FacialControlDefinition{Positive=definition,Negative=negative,Name=name});
            }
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
