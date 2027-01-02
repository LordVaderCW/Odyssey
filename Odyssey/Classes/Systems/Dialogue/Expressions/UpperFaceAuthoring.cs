// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using Odyssey.Classes.Systems.Dialogue.Animation;
using Odyssey.Classes.Systems.Dialogue.Characters;

namespace Odyssey.Classes.Systems.Dialogue.Expressions
{
    /// <summary>Artist-authored independent eye and eyebrow controls; presets are stylized choices, not emotion recognition.</summary>
    public static class UpperFaceAuthoring
    {
        /// <summary>Returns a complete neutral upper-face pose.</summary>
        public static Dictionary<string, double> Neutral()
        { var result = new Dictionary<string,double>(); foreach (string stem in MetaHumanFaceMap.ControlStems) { result.Add(stem+"L",0); result.Add(stem+"R",0); } return result; }
        /// <summary>Creates an editable emotive preset at the requested strength without touching speech articulation.</summary>
        public static Dictionary<string, double> Preset(FacialEmotion emotion, double intensity)
        {
            if (!Enum.IsDefined(typeof(FacialEmotion), emotion) || !Finite(intensity) || intensity < 0 || intensity > 1) throw new ArgumentException("Invalid expression preset.");
            var pose = Neutral();
            switch(emotion)
            {
                case FacialEmotion.Happy: Both(pose,"eyeCheekRaise",.65); Both(pose,"eyeSquintInner",.2); break;
                case FacialEmotion.Sad: Both(pose,"browRaiseIn",.8); Both(pose,"browDown",.25); Both(pose,"eyeRelax",.35); break;
                case FacialEmotion.Angry: case FacialEmotion.Hostile: Both(pose,"browDown",.9); Both(pose,"eyeSquintInner",.5); break;
                case FacialEmotion.Afraid: Both(pose,"browRaiseIn",.9); Both(pose,"browRaiseOuter",.45); Both(pose,"eyeWiden",.85); break;
                case FacialEmotion.Surprised: Both(pose,"browRaiseIn",.9); Both(pose,"browRaiseOuter",1); Both(pose,"eyeWiden",1); break;
                case FacialEmotion.Disgusted: Both(pose,"browDown",.5); Both(pose,"eyeSquintInner",.65); Both(pose,"eyeCheekRaise",.4); break;
                case FacialEmotion.Confused: pose["browRaiseOuterL"]=.8; pose["browDownR"]=.35; break;
                case FacialEmotion.Suspicious: pose["browRaiseOuterR"]=.5; Both(pose,"eyeSquintInner",.6); pose["browDownL"]=.4; break;
                case FacialEmotion.Concerned: Both(pose,"browRaiseIn",.65); Both(pose,"browDown",.2); Both(pose,"eyeWiden",.2); break;
                case FacialEmotion.Determined: Both(pose,"browDown",.6); Both(pose,"eyeSquintInner",.3); break;
                case FacialEmotion.Sarcastic: pose["browRaiseOuterR"]=.9; pose["browRaiseInR"]=.4; pose["eyeSquintInnerL"]=.4; break;
                case FacialEmotion.Calm: Both(pose,"eyeRelax",.15); break;
                case FacialEmotion.Excited: Both(pose,"browRaiseIn",.5); Both(pose,"browRaiseOuter",.65); Both(pose,"eyeWiden",.6); Both(pose,"eyeCheekRaise",.35); break;
                case FacialEmotion.Exhausted: Both(pose,"eyeRelax",.8); Both(pose,"browRaiseIn",.15); break;
                case FacialEmotion.Distressed: Both(pose,"browRaiseIn",.8); Both(pose,"browDown",.5); Both(pose,"eyeWiden",.5); break;
            }
            foreach(string name in new List<string>(pose.Keys)) pose[name]*=intensity;
            return pose;
        }
        /// <summary>Inserts a SmoothStep pose envelope into a selected time range. Outside keys, locked curves and speech curves remain unchanged. New/edited upper-face channels are marked manual.</summary>
        public static void Apply(FacialAnimation animation, IDictionary<string,double> pose, double start, double end, double transition)
        {
            if(animation==null || pose==null) throw new ArgumentNullException("animation"); animation.Validate();
            if(!Finite(start)||!Finite(end)||!Finite(transition)||start<0||end<=start||end>animation.Duration||transition<=0) throw new ArgumentException("Invalid upper-face range.");
            var allowed=Neutral();
            foreach(var item in pose) if(!allowed.ContainsKey(item.Key)||!Finite(item.Value)||item.Value<0||item.Value>1) throw new ArgumentException("Invalid upper-face control.");
            double fade=Math.Min(transition,(end-start)/2);
            var replacements=new List<FacialCurve>();
            foreach(var item in pose)
            {
                var old=MetaHumanFaceMap.SourceCurve(animation,item.Key); if(old!=null && old.Locked) continue; if(old!=null)old=ExplicitCurve(old);
                var curve=new FacialCurve{Channel=item.Key,Manual=true,Visible=old==null || old.Visible};
                if(old!=null) foreach(var key in old.Keys) if(key.Time<start||key.Time>end) curve.Keys.Add(new FacialKey{AutoKeyed=key.AutoKeyed,Time=key.Time,Value=key.Value,Interpolation=key.Interpolation,InTangent=key.InTangent,OutTangent=key.OutTangent,InWeight=key.InWeight,OutWeight=key.OutWeight});
                // Keep neutral outside a newly authored region, including an explicit origin.
                if(old==null && start>0) curve.Keys.Add(new FacialKey{Time=0,Value=0,Interpolation=FacialInterpolation.Constant});
                var startKey=new FacialKey{Time=start,Value=old==null?0:old.Evaluate(start),Interpolation=FacialInterpolation.SmoothStep}; curve.Keys.Add(startKey);
                curve.Keys.Add(new FacialKey{Time=start+fade,Value=item.Value,Interpolation=FacialInterpolation.SmoothStep});
                if(end-fade>start+fade) curve.Keys.Add(new FacialKey{Time=end-fade,Value=item.Value,Interpolation=FacialInterpolation.SmoothStep});
                var endKey=new FacialKey{Time=end,Value=old==null?0:old.Evaluate(end),Interpolation=FacialInterpolation.Linear}; curve.Keys.Add(endKey);
                if(old!=null) PreserveOutside(old,curve,startKey,endKey);
                if(old==null && end<animation.Duration) curve.Keys.Add(new FacialKey{Time=animation.Duration,Value=0,Interpolation=FacialInterpolation.Linear});
                curve.Keys.Sort(delegate(FacialKey a,FacialKey b){return a.Time.CompareTo(b.Time);}); replacements.Add(curve);
            }
            var candidate=new FacialAnimation{Format=animation.Format,Version=animation.Version,DialogueId=animation.DialogueId,Duration=animation.Duration,FramesPerSecond=animation.FramesPerSecond};
            foreach(var curve in animation.Curves) if(!replacements.Exists(delegate(FacialCurve next){return next.Channel==curve.Channel;})) candidate.Curves.Add(curve);
            candidate.Curves.AddRange(replacements); candidate.Validate(); animation.Curves=candidate.Curves;
        }
        private static void Both(Dictionary<string,double> pose,string stem,double value) { pose[stem+"L"]=value; pose[stem+"R"]=value; }
        private static void PreserveOutside(FacialCurve original,FacialCurve edited,FacialKey start,FacialKey end)
        {
            // Split the original boundary segments as Hermite polynomials so samples
            // outside the authored interval retain their original interpolation.
            if(original.Keys.Count>0 && original.Keys[original.Keys.Count-1].Time<start.Time)
                edited.Keys.Find(delegate(FacialKey key){return key.Time==original.Keys[original.Keys.Count-1].Time;}).Interpolation=FacialInterpolation.Constant;
            if(original.Keys.Count>0 && end.Time<original.Keys[0].Time) end.Interpolation=FacialInterpolation.Constant;
            for(int i=0;i+1<original.Keys.Count;++i)
            {
                var a=original.Keys[i]; var b=original.Keys[i+1];
                if(a.Time<start.Time && b.Time>=start.Time)
                {
                    CheckBoundary(a,b,start.Time);
                    var left=edited.Keys.Find(delegate(FacialKey key){return key.Time==a.Time;});
                    if(a.Interpolation==FacialInterpolation.Bezier) CutBezier(a,b,left,start,start.Time,true);
                    else if(a.Interpolation==FacialInterpolation.Constant) left.Interpolation=FacialInterpolation.Constant;
                    else { left.Interpolation=FacialInterpolation.Cubic; left.OutTangent=Slope(a,b,a.Time); start.InTangent=Slope(a,b,start.Time); }
                }
                if(a.Time<=end.Time && b.Time>end.Time)
                {
                    CheckBoundary(a,b,end.Time);
                    var right=edited.Keys.Find(delegate(FacialKey key){return key.Time==b.Time;});
                    if(a.Interpolation==FacialInterpolation.Bezier) CutBezier(a,b,end,right,end.Time,false);
                    else if(a.Interpolation==FacialInterpolation.Constant) end.Interpolation=FacialInterpolation.Constant;
                    else { end.Interpolation=FacialInterpolation.Cubic; end.OutTangent=Slope(a,b,end.Time); right.InTangent=Slope(a,b,b.Time); }
                }
            }
        }
        // Freeze automatic tangents before inserting expression keys, and split piecewise
        // easing at its midpoint. Editing one region must not change surrounding motion.
        private static FacialCurve ExplicitCurve(FacialCurve source)
        {
            var result=new FacialCurve{Channel=source.Channel,Visible=source.Visible,Manual=source.Manual};
            foreach(var k in source.Keys)result.Keys.Add(new FacialKey{AutoKeyed=k.AutoKeyed,Time=k.Time,Value=k.Value,Interpolation=k.Interpolation,InTangent=k.InTangent,OutTangent=k.OutTangent,InWeight=k.InWeight,OutWeight=k.OutWeight});
            var mids=new List<FacialKey>();
            for(int i=0;i+1<source.Keys.Count;++i)
            {
                var a=result.Keys[i];var b=result.Keys[i+1];double slope=(b.Value-a.Value)/(b.Time-a.Time);var mode=a.Interpolation;
                if(mode==FacialInterpolation.AutoClamped){a.Interpolation=FacialInterpolation.Cubic;a.OutTangent=source.AutoTangent(i);b.InTangent=source.AutoTangent(i+1);}
                if(mode==FacialInterpolation.EaseIn||mode==FacialInterpolation.EaseOut){a.Interpolation=FacialInterpolation.Cubic;a.OutTangent=mode==FacialInterpolation.EaseIn?0:3*slope;b.InTangent=mode==FacialInterpolation.EaseIn?3*slope:0;}
                if(mode==FacialInterpolation.EaseInOut){a.Interpolation=FacialInterpolation.Cubic;a.OutTangent=0;b.InTangent=0;mids.Add(new FacialKey{Time=(a.Time+b.Time)/2,Value=(a.Value+b.Value)/2,Interpolation=FacialInterpolation.Cubic,InTangent=3*slope,OutTangent=3*slope});}
            }
            result.Keys.AddRange(mids);result.Keys.Sort(delegate(FacialKey a,FacialKey b){return a.Time.CompareTo(b.Time);});return result;
        }
        private struct Handle { public double X,Y;public Handle(double x,double y){X=x;Y=y;} }
        private static Handle Mix(Handle a,Handle b,double t){return new Handle(a.X+(b.X-a.X)*t,a.Y+(b.Y-a.Y)*t);}
        private static double HandleSlope(Handle a,Handle b){return Math.Abs(b.X-a.X)<1e-15?0:(b.Y-a.Y)/(b.X-a.X);}
        private static void CutBezier(FacialKey a,FacialKey b,FacialKey left,FacialKey right,double time,bool keepLeft)
        {
            double span=b.Time-a.Time,lo=0,hi=1,u=.5;var p=new Handle(a.Time,a.Value);var q=new Handle(a.Time+span*a.OutWeight,a.Value+span*a.OutWeight*a.OutTangent);var r=new Handle(b.Time-span*b.InWeight,b.Value-span*b.InWeight*b.InTangent);var s=new Handle(b.Time,b.Value);
            for(int i=0;i<60;++i){u=(lo+hi)/2;double x=Mix(Mix(Mix(p,q,u),Mix(q,r,u),u),Mix(Mix(q,r,u),Mix(r,s,u),u),u).X;if(x<time)lo=u;else hi=u;}
            var pq=Mix(p,q,u);var qr=Mix(q,r,u);var rs=Mix(r,s,u);var pqr=Mix(pq,qr,u);var qrs=Mix(qr,rs,u);var split=Mix(pqr,qrs,u);
            if(split.Y < -1e-12||split.Y>1+1e-12)throw new InvalidOperationException("Expression boundary intersects a clamped Bezier overshoot. Move it to an existing key.");
            left.Interpolation=FacialInterpolation.Bezier;
            if(keepLeft){left.OutWeight=(pq.X-p.X)/(time-a.Time);left.OutTangent=HandleSlope(p,pq);right.InWeight=(time-pqr.X)/(time-a.Time);right.InTangent=HandleSlope(pqr,split);}
            else{left.OutWeight=(qrs.X-time)/(b.Time-time);left.OutTangent=HandleSlope(split,qrs);right.InWeight=(s.X-rs.X)/(b.Time-time);right.InTangent=HandleSlope(rs,s);}
        }
        private static void CheckBoundary(FacialKey a,FacialKey b,double time)
        {
            if(a.Interpolation!=FacialInterpolation.Cubic)return;
            double span=b.Time-a.Time,t=(time-a.Time)/span,t2=t*t,t3=t2*t;
            double raw=(2*t3-3*t2+1)*a.Value+(t3-2*t2+t)*span*a.OutTangent+(-2*t3+3*t2)*b.Value+(t3-t2)*span*b.InTangent;
            if(raw < -1e-12 || raw > 1+1e-12) throw new InvalidOperationException("Expression boundary intersects a clamped cubic overshoot. Move the boundary to an existing key to preserve the surrounding curve.");
        }
        private static double Slope(FacialKey a,FacialKey b,double time)
        {
            double span=b.Time-a.Time,t=(time-a.Time)/span;
            if(a.Interpolation==FacialInterpolation.Linear) return (b.Value-a.Value)/span;
            if(a.Interpolation==FacialInterpolation.SmoothStep) return 6*t*(1-t)*(b.Value-a.Value)/span;
            if(a.Interpolation==FacialInterpolation.Cubic) return ((6*t*t-6*t)*a.Value+(3*t*t-4*t+1)*span*a.OutTangent+(-6*t*t+6*t)*b.Value+(3*t*t-2*t)*span*b.InTangent)/span;
            return 0;
        }
        private static bool Finite(double value) { return !Double.IsNaN(value)&&!Double.IsInfinity(value); }
    }
}
