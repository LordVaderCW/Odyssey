// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using WF = System.Windows.Forms;
using OdysseyLipSync.Application;
using OdysseyLipSync.Controls;
using OdysseyLipSync.Forms;
using OdysseyLipSync.Rendering;
using Odyssey.Classes.Systems.Dialogue.Animation;

internal static class PlaybackTests
{
    const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
    static object Field(object obj,string name) {return obj.GetType().GetField(name,Flags).GetValue(obj);}
    static void Check(bool ok,string message) {if(!ok)throw new Exception(message);}
    // Compare the tip with the lip silhouette on the same evaluated mesh.
    // Keep this readback outside the timed playback section.
    static void CaptureTongueViews(MetaHumanModel renderer,string evidence,string frame)
    {
        foreach(int angle in new[]{0,-55,-90,90}) {
            double yaw=Math.PI*angle/180;
            var camera=new SchematicCamera{FieldOfView=15,Zoom=2,PanY=-.125,Yaw=yaw,PanX=-.30*Math.Sin(yaw)};
            string view=angle==0?"front":angle==-55?"side":angle==-90?"profile":"opposite";
            foreach(string mode in new[]{"shaded","wire","overlay"}) {
                string prefix=mode=="shaded"?view:mode+"-"+view;
                using(var image=renderer.Capture(480,300,camera,mode!="wire",mode!="shaded",false,false)) {
                    Check(image!=null,"Tongue "+prefix+" render failed: "+renderer.Status);
                    image.Save(Path.Combine(evidence,prefix+"-"+frame+".png"));
                }
            }
        }
    }
    [DllImport("OdysseyMetaHuman.dll",CallingConvention=CallingConvention.Cdecl)]
    static extern int odmh_display_stats(IntPtr handle,out uint present,out uint refresh);
    [DllImport("dwmapi.dll")] static extern int DwmFlush();

    // Only read aggregate swap-chain counters. A missed sample undercounts
    // displayed frames, so report the observed lower bound separately.
    sealed class DisplayObserver : IDisposable
    {
        readonly object gate;
        readonly object model;
        readonly IntPtr handle;
        Thread thread;
        volatile bool stopped;
        internal readonly List<uint> Refreshes=new List<uint>();
        internal int Samples;
        public DisplayObserver(FacialPreviewControl face)
        {
            object mesh=Field(face,"mesh_");model=mesh;
            gate=Field(mesh,"gate_");handle=(IntPtr)Field(mesh,"native_");
            thread=new Thread(Observe);thread.IsBackground=true;thread.Start();
        }
        void Observe()
        {
            uint previous=0;
            while(!stopped && DwmFlush()==0){
                Monitor.Enter(gate);
                try{
                    uint present,refresh;
                    if(handle!=(IntPtr)Field(model,"native_")||odmh_display_stats(handle,out present,out refresh)==0)continue;
                    Samples++;
                    if(present!=previous){Refreshes.Add(refresh);previous=present;}
                }finally{Monitor.Exit(gate);}
            }
        }
        public void Dispose(){stopped=true;thread.Join();}
    }

    static double P95(List<double> samples)
    {
        Check(samples.Count>0,"No samples");
        samples.Sort();return samples[(samples.Count-1)*95/100];
    }

    static double FrameRoughness(FacialAnimation animation,string name)
    {
        double sum=0;
        int frames=(int)(animation.Duration*60);
        for(int i=1;i<frames;++i) {
            double d=animation.Evaluate(name,(i+1)/60.0)-2*animation.Evaluate(name,i/60.0)+animation.Evaluate(name,(i-1)/60.0);
            sum+=d*d;
        }
        return Math.Sqrt(sum/Math.Max(1,frames-1));
    }
    static bool RebuildCopy(string path)
    {
        var loaded=ProjectLoader.Load(path,CancellationToken.None);
        using(var s=new DocumentSession()){
            s.Install(loaded.Document);
            Check(s.Animation!=null&&s.Audio!=null,"Select a current recording with audio.");
            Check(s.Audio.Duration>9&&s.SelectedLine.Phonemes!=null,"Use an aligned recording longer than nine seconds.");
            string original=s.Snapshot();
            bool directions=s.UseDetectedDirections;
            var source=s.Animation;
            var work=s.CaptureManualKeyReset(path);
            work.Rebuild(CancellationToken.None);s.CommitManualKeyReset(work);
            Check(s.Animation!=source && s.IsDirty,"Reset must be a project edit");
            Check(s.Animation.DirectionCues.Count==source.DirectionCues.Count,"Direction cue count changed");
            Check(s.UseDetectedDirections==directions,"Directions switch changed during reset");
            Check(s.Animation.ArticulationVersion==FacialAnimationGenerator.CurrentVersion,"Outdated articulation");
            foreach(string channel in new[]{"jawOpen","lipRound","lipStretch","tongueUp","upperLipRollIn","lowerLipRollIn"})
                Console.WriteLine("60 Hz RMS second difference {0}: {1:F5} -> {2:F5}",channel,FrameRoughness(source,channel),FrameRoughness(s.Animation,channel));
            int keys=0,manual=0;
            foreach(var c in s.Animation.Curves){
                keys+=c.Keys.Count;
                if(c.Manual&&!c.Locked&&!c.Channel.StartsWith("ODYSSEY_direction"))manual++;
            }
            Check(manual==0,"Unlocked manual keys survived");
            string clean=s.Snapshot();s.Undo();
            Check(s.Snapshot()==original,"Undo must restore the exact original performance");
            s.Redo();Check(s.Snapshot()==clean,"Redo must restore the exact reset performance");
            s.Save(s.FilePath);
            var model=loaded.Workflow;var clip=model.Manifest.Clips.Find(delegate(ProductionClip c){return c.Id==loaded.ClipId;});
            model.Export(clip,CancellationToken.None);
            Console.WriteLine("Reset {0} to {1} curves, {2} keys, {3} cues, {4} phonemes. Directions enabled {5}. Undo/redo, save and export passed.",
                source.Curves.Count,s.Animation.Curves.Count,keys,s.Animation.DirectionCues.Count,s.SelectedLine.Phonemes.Items.Count,s.UseDetectedDirections);
            return directions;
        }
    }

    public static int Run(string evidence,string path)
    {
        var root=Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"../Diagnostics"))+Path.DirectorySeparatorChar;
        Check(Path.GetFullPath(path).StartsWith(root,StringComparison.OrdinalIgnoreCase),"Use a disposable production copy in Build/Diagnostics");
        // Opt in only with a dedicated running host and a disposable speech-only project.
        bool linked=Environment.GetEnvironmentVariable("ODYSSEY_TEST_LINKED_PLAYBACK")=="1";
        bool directions=linked?false:RebuildCopy(path);
        using(var f=new MainForm())
        using(var step=new WF.Timer())
        using(var context=new WF.ApplicationContext()){
            typeof(MainForm).GetField("verificationMode_",Flags).SetValue(f,true);
            var version=typeof(MainForm).Assembly.GetName().Version.ToString(3);
            var sdk=typeof(FacialAnimationGenerator).Assembly.GetName().Version.ToString(3);
            using(var about=new AboutForm()){
                var info=about.Controls[0].Controls[2].Text;
                var status=((WF.ToolStripItem)Field(f,"versions_")).Text;
                Check(info.Contains("LipSync: "+version)&&status.Contains("LipSync: "+version),"About/status version");
                Check(info.Contains("SDK: "+sdk)&&status.Contains("SDK: "+sdk),"SDK About/status version");
                Console.WriteLine("About and status verified: "+version+", SDK "+sdk);
            }
            f.OpenProject(path);
            typeof(MainForm).GetMethod("WaitForProjectLoad",Flags).Invoke(f,null);
            f.WindowState=WF.FormWindowState.Maximized;f.Show();f.Activate();
            var w=Field(f,"production_");
            ((OdysseyLipSync.UI.OdysseyDockManager)Field(w,"dock_")).ShowPanel("preview");
            var s=(DocumentSession)Field(f,"session_");
            var face=(FacialPreviewControl)Field(w,"face_");
            face.ShowMesh=true;face.ShowTopology=false;
            Check(s.UseDetectedDirections==directions,"Directions switch changed on reopen");
            var preview=(OdysseyLipSync.Unreal.PreviewController)Field(f,"unrealPreview_");
            if(linked){
                string endpoint=null;
                var editor=OdysseyLipSync.Unreal.FacePreviewBridge.FindEditor(preview.Settings.Project,ref endpoint);
                Check(editor!=null&&Path.GetFullPath(endpoint).StartsWith(root,StringComparison.OrdinalIgnoreCase),"Use a dedicated Unreal test endpoint under Build/Diagnostics");
                editor.Dispose();
                preview.LaunchPreview();
                Console.WriteLine("Live test, Directions enabled {0}, duration {1:F3}s",directions,s.Duration);
            }
            if(!directions&&!linked) {
                var toolbar=(WF.ToolStrip)Field(w,"viewportBar_");
                foreach(WF.ToolStripItem button in toolbar.Items)if((button.Tag as string)=="Mouth")button.PerformClick();
                var camera=(SchematicCamera)Field(face,"camera_");
                Check(camera.Yaw==0 && camera.FieldOfView<25,"Mouth camera did not activate");
                using(var renderer=new MetaHumanModel()) {
                    renderer.DetailLevel=face.DetailLevel;
                    var seen=new HashSet<string>();
                    var phones=s.SelectedLine.Phonemes.Items;
                    for(int i=0;i<phones.Count;++i) {
                        var p=phones[i];
                        bool interdental=p.Symbol=="TH"||p.Symbol=="DH";
                        string label=p.Symbol;
                        if(interdental && (i+1==phones.Count || !FacialAnimationGenerator.IsVowel(phones[i+1].Symbol)))label+="-final";
                        if(Array.IndexOf(new[]{"UW","TH","DH","L","AY","F","V","M","OW","AA"},p.Symbol)<0 || !seen.Add(label))continue;
                        var times=new Dictionary<string,double>();
                        if(p.Symbol=="AY"||p.Symbol=="OW") {
                            times.Add("20",p.Start+.2*(p.End-p.Start));
                            times.Add("80",p.Start+.8*(p.End-p.Start));
                        } else times.Add("50",(p.Start+p.End)*.5);
                        if(interdental || p.Symbol=="V"||p.Symbol=="F") {
                            double release=Math.Round(p.End*s.Animation.FramesPerSecond);
                            for(int frame=0;frame<=5;++frame)times.Add("release-"+frame,Math.Min(s.Animation.Duration,(release+frame)/s.Animation.FramesPerSecond));
                        }
                        foreach(var moment in times) {
                            var sample=s.CapturePreview();sample.Seconds=moment.Value;
                            var pose=sample.Evaluate();
                            renderer.Evaluate((string)Field(face,"requestedDna_"),pose);
                            using(var image=renderer.Capture(480,300,camera,true,false,false,false)){
                                Check(image!=null,"Mouth render failed: "+renderer.Status);
                                image.Save(Path.Combine(evidence,"mouth-"+label+"-"+moment.Key+".png"));
                            }
                            if(interdental)CaptureTongueViews(renderer,evidence,label+"-"+moment.Key);
                            if(p.Symbol=="V"||p.Symbol=="F")
                                Console.WriteLine("{0} {1} {2:F4}s  teeth {3:F3}, bite {4:F3}, roll out {5:F3}",
                                    p.Word,p.Symbol,sample.Seconds,pose["CTRL_expressions_teethDownU"],
                                    pose["CTRL_expressions_mouthLowerLipBiteL"],pose["CTRL_expressions_mouthLowerLipRollOutL"]);
                            Console.WriteLine("{0} {1} {2:F3}s jaw {3:F2}, round {4:F2}, tip {5:F2}, down {6:F2}, out {7:F2}",
                                p.Word,p.Symbol,sample.Seconds,pose["CTRL_expressions_jawOpen"],pose["CTRL_expressions_mouthFunnelUL"],
                                pose["CTRL_expressions_tongueTipUp"],pose["CTRL_expressions_tongueDown"],pose["CTRL_expressions_tongueOut"]);
                        }
                    }
                }
            }
            var strip=(KeyframeStrip)Field(Field(w,"keyframeBar_"),"strip_");
            var waveform=(TimelineControl)Field(w,"waveform_");
            using(var bar=new System.Drawing.Bitmap(strip.Width,strip.Height)){
                strip.DrawToBitmap(bar,strip.ClientRectangle);
                bar.Save(Path.Combine(evidence,"playback-keyframe-bar.png"));
            }
            var clock=new Stopwatch();long submitted=0,poses=0;
            object mesh=Field(face,"mesh_");
            var poseCounter=mesh.GetType().GetProperty("PresentedPoses");
            var gaps=new List<double>();var motion=new List<double>();
            int repeats=0;double paint=-1,at=-1;
            object cache=null;
            int fullInvalidations=0;
            strip.Invalidated+=delegate(object sender,WF.InvalidateEventArgs e){
                if(clock.IsRunning && e.InvalidRect.Contains(strip.ClientRectangle))fullInvalidations++;
            };
            DisplayObserver observer=null;
            var player=(Odyssey.Classes.Systems.SoundSystem.Playback.ResponsiveAudioTransport)Field(s,"player_");
            var errors=new List<double>();
            face.Paint+=delegate{
                if(!clock.IsRunning)return;
                var now=clock.Elapsed.TotalMilliseconds;
                if(paint>=0)gaps.Add(now-paint);
                paint=now;
            };
            s.TransportPositionChanged+=delegate{
                if(!clock.IsRunning)return;
                if(at>=0){
                    if(s.Position<=at)repeats++;
                    motion.Add(1000*(s.Position-at));
                }
                at=s.Position;
                errors.Add(1000*Math.Abs(s.Position-player.Position));
            };
            long firstReturn=-1,lastReturn=-1,firstSource=0,lastSource=0;
            int changed=0,unique=0;
            var lag=new List<double>();
            float[] previous=null;
            var readyTimeout=Stopwatch.StartNew();
            if(linked)s.TransportPositionChanged+=delegate{
                if(!clock.IsRunning)return;
                var frame=preview.Feedback;
                if(frame==null||frame.Motion==null)return;
                if(firstReturn==-1){firstReturn=frame.Sequence;firstSource=frame.SourceSequence;}
                lag.Add((s.Position-frame.PlaybackSeconds)*1000);
                if(frame.Sequence==lastReturn)return;
                unique++;
                if(previous!=null)for(int i=0;i<21;++i)if(Math.Abs(previous[i]-frame.Motion[i])>.000001){changed++;break;}
                previous=frame.Motion;lastReturn=frame.Sequence;lastSource=frame.SourceSequence;
            };
            int phase=0;
            step.Tick+=delegate{
                step.Stop();
                if(phase==0){
                    if(linked){
                        Check(readyTimeout.Elapsed.TotalSeconds<90,"Timed out waiting for linked character. "+preview.PreviewStatus);
                        if(!preview.PreviewReady||preview.Feedback==null||preview.Feedback.Motion==null){step.Interval=250;step.Start();return;}
                        Check(!s.UseDetectedDirections,"Linked Vitiate test requires Directions off");
                        var versionStatus=((WF.ToolStripItem)Field(f,"versions_")).Text;
                        Check(versionStatus.Contains("UE Plugin: "+preview.Feedback.PluginVersion),"Live plugin version and status must match");
                        Console.WriteLine("Connected plugin {0}, {1} expressions, {2} motion values",preview.Feedback.PluginVersion,preview.Feedback.Curves.Count,preview.Feedback.Motion.Length);
                    }
                    Check(s.Audio!=null&&s.Animation!=null,"Reopened copy missing audio/animation");
                    Console.WriteLine("Visible {0}, face {1}, LOD {2}, {3}",f.Size,face.Size,face.DetailLevel,face.RendererStatus);
                    f.Text="Automated playback test in progress - OdysseyLipSync";
                    // Exercise the cached strip across multiple zoomed pages of real playback.
                    strip.GetType().GetMethod("ZoomAt",Flags).Invoke(strip,new object[]{0,8*120});
                    s.PreviewFramesPerSecond=60;s.Play();step.Interval=2000;
                }else if(phase==1){
                    Check(face.Visible&&face.HardwareRendering&&s.Position>0,"Hardware preview and audio required");
                    cache=Field(strip,"backdrop_");submitted=face.PresentedFrames;poses=(long)poseCounter.GetValue(mesh,null);
                    if(linked)Console.WriteLine("Measurement start {0:o} playhead {1:F3}",DateTime.UtcNow,s.Position);
                    observer=new DisplayObserver(face);clock.Start();step.Interval=(int)(Math.Min(45,s.Audio.Duration-3)*1000);
                }else if(phase==2){
                    clock.Stop();observer.Dispose();
                    double seconds=clock.Elapsed.TotalSeconds;
                    double fps=(face.PresentedFrames-submitted)/seconds;
                    double poseRate=((long)poseCounter.GetValue(mesh,null)-poses)/seconds;
                    int displayed=observer.Refreshes.Count;
                    Console.WriteLine("Distinct rig revisions presented/s {0:F2}",poseRate);
                    double gap=P95(gaps),error=P95(errors),jump=P95(motion);
                    Console.WriteLine("{0:F3}s, {1:F2} ticks/s, {2:F2} presents/s, {3} repeated or reversed positions, p95 step {4:F2} ms, p95 gap to sampled audio {5:F2} ms, p95 paint gap {6:F2} ms, max {7:F2} ms",
                        seconds,errors.Count/seconds,fps,repeats,jump,error,gap,gaps[gaps.Count-1]);
                    Console.WriteLine("DXGI unique displayed presents {0} over {1} successful queries ({2:F2}/s observed).",displayed,observer.Samples,displayed/seconds);
                    File.WriteAllLines(Path.Combine(evidence,"refreshes.txt"),observer.Refreshes.ConvertAll(delegate(uint r){return r.ToString();}).ToArray());
                    observer=null;
                    Console.WriteLine("Full keyframe strip invalidations during playback: "+fullInvalidations);
                    if(linked){
                        Console.WriteLine("Measurement end {0:o} playhead {1:F3}",DateTime.UtcNow,s.Position);
                        Console.WriteLine("Return sequence rate {0:F2}, input sequence rate {1:F2}, unique received {2:F2}/s, moving neck/head {3:F2}/s, p95 return age {4:F2}ms",
                            (lastReturn-firstReturn)/seconds,(lastSource-firstSource)/seconds,unique/seconds,changed/seconds,P95(lag));
                        Check(lastSource>firstSource&&changed>seconds*25&&P95(lag)<120&&lastReturn-firstReturn>=seconds*58,"Unreal motion return did not sustain playback");
                    }
                    Check(cache!=null&&Object.ReferenceEquals(cache,Field(strip,"backdrop_")),"Keyframe background replaced during playback");
                    double start=strip.ViewStart,span=strip.ViewSpan;
                    Check(Math.Abs(waveform.ViewOffset-start)<1e-8&&Math.Abs(s.Duration/waveform.ViewZoom-span)<1e-8,"Playback rulers diverged");
                    Console.WriteLine("Zoomed strip followed {0:F3}s into page {1:F3}-{2:F3}s",s.Position,start,start+span);
                    Check(start>0&&s.Position>=start&&s.Position<=start+span,"Zoomed strip lost the playback pick");
                    s.Pause();
                    using(var bar=new System.Drawing.Bitmap(strip.Width,strip.Height)){
                        strip.DrawToBitmap(bar,strip.ClientRectangle);
                        bar.Save(Path.Combine(evidence,"playback-keyframe-follow.png"));
                    }
                    using(var both=new System.Drawing.Bitmap(strip.Width,waveform.Height+strip.Height)){
                        waveform.DrawToBitmap(both,waveform.ClientRectangle);
                        strip.DrawToBitmap(both,new System.Drawing.Rectangle(0,waveform.Height,strip.Width,strip.Height));
                        both.Save(Path.Combine(evidence,"linked-timelines.png"));
                    }
                    Check(fps>=59&&poseRate>=59&&poseRate<=61&&displayed/seconds>=59&&gap<20&&repeats==0&&jump<20&&error<50,"Playback missed the 60 Hz pacing target");
                    s.Seek(1);s.PreviewFramesPerSecond=30;s.Play();step.Interval=1000;
                }else if(phase==3){
                    poses=(long)poseCounter.GetValue(mesh,null);clock.Restart();step.Interval=3000;
                }else{
                    clock.Stop();double fps=((long)poseCounter.GetValue(mesh,null)-poses)/clock.Elapsed.TotalSeconds;
                    Console.WriteLine("30 Hz mode {0:F2} distinct poses/s",fps);
                    s.Stop();Check(Math.Abs(fps-30)<2,"30 Hz playback failed");
                    context.ExitThread();return;
                }
                phase++;step.Start();
            };
            try{step.Interval=2000;step.Start();WF.Application.Run(context);}
            finally{if(observer!=null)observer.Dispose();}
        }
        return 0;
    }
}
