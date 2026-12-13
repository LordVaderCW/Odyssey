// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using Odyssey.Classes.Systems.Dialogue.Animation;

namespace Odyssey.Classes.Systems.Dialogue.Expressions
{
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
