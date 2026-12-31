using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Threading;
using WF=System.Windows.Forms;
using C=OdysseyLipSync.Controls;
using A=OdysseyLipSync.Application;
using Odyssey.Classes.Systems.Dialogue.Animation;
using Odyssey.Classes.Systems.Dialogue.Expressions;
using Odyssey.Classes.Systems.Dialogue.Phonetics;

internal static class EditorWorkspaceTests
{
    static int assertions;
    const BindingFlags Flags=BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public;
    static object Field(object target,string name){return target.GetType().GetField(name,Flags).GetValue(target);}
    static void Call(object target,string name,params object[] args){target.GetType().GetMethod(name,Flags).Invoke(target,args);}
    static void Check(bool value,string message){assertions++;if(!value)throw new Exception(message);}
    static void Near(double value,double expected,string message){Check(Math.Abs(value-expected)<.00001,message+": "+value);}
    static void Pump(int ms){var clock=System.Diagnostics.Stopwatch.StartNew();while(clock.ElapsedMilliseconds<ms){WF.Application.DoEvents();Thread.Sleep(2);}}
    static void Wait(Func<bool> ready,string message){var clock=System.Diagnostics.Stopwatch.StartNew();while(!ready()&&clock.ElapsedMilliseconds<15000)Pump(10);Check(ready(),message);}
    static void Capture(WF.Control c,string path){c.Refresh();Pump(150);using(var bitmap=new Bitmap(c.Width,c.Height)){c.DrawToBitmap(bitmap,new Rectangle(Point.Empty,bitmap.Size));bitmap.Save(path);}}
    static IEnumerable<object> Rows(C.FacialSetupControl setup){foreach(object row in (IEnumerable)Field(setup,"rows_"))yield return row;}
    static object Row(C.FacialSetupControl setup,string id){foreach(var row in Rows(setup))if(((FacialLayerDefinition)Field(row,"Definition")).Id==id)return row;throw new Exception(id);}
    static void Edit(C.FacialSetupControl setup,object row,int value){var slider=(C.OdysseyStrengthSlider)Field(row,"Slider");slider.Value=value;Call(setup,"PreviewLayer",slider,EventArgs.Empty);Call(setup,"CommitLayer",slider,EventArgs.Empty);}
    static FacialCurve Curve(A.DocumentSession session,string name){return session.Animation.Curves.Find(c=>c.Channel==name);}
    static void ManualResetAndClock()
    {
        using(var s=new A.DocumentSession()){
            s.EnsureManualAnimation();
            var a=s.Animation;
            var manual=new FacialCurve{Channel="manual",Manual=true};
            manual.Keys.Add(new FacialKey{Time=0,Value=.8});
            a.Curves.Add(manual);
            var locked=new FacialCurve{Channel="locked",Manual=true,Locked=true};
            locked.Keys.Add(new FacialKey{Time=0,Value=.5});a.Curves.Add(locked);
            var control=FacialLayerAuthoring.Controls[0];
            FacialLayerAuthoring.SetControlKey(a,control,0,.7,true,FacialInterpolation.Linear);
            a.Curves.Add(new FacialCurve{Channel="ODYSSEY_direction_"+control.Positive.Id});
            s.UseDetectedDirections=false;
            string before=s.Snapshot();
            var work=s.CaptureManualKeyReset(null);
            bool cancelled=false;
            try{work.Rebuild(new CancellationToken(true));}catch(OperationCanceledException){cancelled=true;}
            Check(cancelled&&before==s.Snapshot(),"Cancellation leaves every key intact");
            work.Rebuild(CancellationToken.None);
            s.CommitManualKeyReset(work);
            Check(Curve(s,"manual")==null&&Curve(s,"locked").Locked,"Clear preserves locked keys");
            Check(!s.UseDetectedDirections&&Curve(s,control.Positive.WeightChannel)!=null,"Standalone reset keeps direction channels and disabled state");
            s.Undo();Check(s.Snapshot()==before,"Exact undo after clear");
            var stale=s.CaptureManualKeyReset(null);stale.Rebuild(CancellationToken.None);s.UseDetectedDirections=true;
            bool rejected=false;try{s.CommitManualKeyReset(stale);}catch(InvalidOperationException){rejected=true;}
            Check(rejected&&Curve(s,"manual")!=null,"Reject stale clear");
            s.SetAudio(new Odyssey.Classes.Systems.Dialogue.Audio.PcmAudio(8000,1,new float[8000]));
            var method=typeof(A.DocumentSession).GetMethod("VisualPosition",Flags);
            Func<double,double,double> advance=delegate(double device,double now){
                double value=(double)method.Invoke(s,new object[]{device,now});
                typeof(A.DocumentSession).GetField("position_",Flags).SetValue(s,value);
                return value;
            };
            s.Seek(0);Near(advance(0,.1),0,"Wait for audio startup");
            Near(advance(.03,.13),.03,"Anchor to first observation");
            Near(advance(.03,.146),.046,"Interpolate repeated position");
            Near(advance(.03,.4),.08,"Bound prediction when audio stalls");
            s.Seek(.01);Near(advance(.01,.02),.01,"Seek clears interpolation history");
        }
    }
    public static int Run(string directory)
    {
        Directory.CreateDirectory(directory);
        ManualResetAndClock();
        using(var session=new A.DocumentSession())
        using(var strip=new C.KeyframeStrip(session){Size=new Size(1600,72)})
        using(var surface=new Bitmap(1600,72)){
            session.EnsureManualAnimation();session.Animation.Duration=100;
            var track=new FacialCurve{Channel="jawOpen"};
            for(int i=0;i<6000;i++)track.Keys.Add(new FacialKey{Time=i/60.0,Value=.2});
            session.Animation.Curves.Add(track);session.Notify();
            strip.DrawToBitmap(surface,strip.ClientRectangle);
            var times=strip.KeyTimes;var layer=Field(strip,"backdrop_");
            Check(times.Length==6000,"Dense display preserves every selectable key");
            var elapsed=System.Diagnostics.Stopwatch.StartNew();
            for(int i=0;i<60;i++){
                session.Seek(i/60.0);
                Check(!(bool)Field(strip,"dirty_"),"A seek reuses the stationary keys");
                strip.DrawToBitmap(surface,strip.ClientRectangle);
            }
            Console.WriteLine("6000 times, 60 full cached keyframe paints including seeks: "+elapsed.ElapsedMilliseconds+" ms");
            Check(layer==Field(strip,"backdrop_")&&strip.KeyTimes==times,"Cache and hit times reused");
            strip.SelectTime(1,false);strip.DeleteSelected();
            Check((bool)Field(strip,"dirty_")&&strip.KeyTimes.Length==5999,"Deletion invalidates cached keys");
            session.Undo();Check(strip.KeyTimes.Length==6000,"Undo restores dense key times");
        }
        using(var session=new A.DocumentSession())using(var form=new WF.Form{ClientSize=new Size(480,800)})using(var setup=new C.FacialSetupControl(session))
        {
            form.Controls.Add(setup);form.Show();Pump(100);
            foreach(var row in Rows(setup))Check(((WF.CheckBox)Field(row,"Enabled")).Checked,"blank workspace defaults every facial track to On");
            session.EnsureManualAnimation();foreach(var row in Rows(setup))Check(((WF.CheckBox)Field(row,"Enabled")).Checked,"unkeyed loaded animation defaults every facial track to On");
            var jaw=Row(setup,"Jaw_jawOpen");var on=(WF.CheckBox)Field(jaw,"Enabled");session.Seek(1);Edit(setup,jaw,37);on.Checked=false;on.Checked=true;session.AutoKey=true;session.Seek(1);
            Check(on.Checked&&((C.OdysseyStrengthSlider)Field(jaw,"Slider")).Value==37,"arming AutoKey preserves current enabled pose");
            on.Checked=false;Near(Curve(session,((FacialLayerDefinition)Field(jaw,"Definition")).EnabledChannel).Evaluate(1),0,"AutoKey records track Off");
            on.Checked=true;Near(Curve(session,((FacialLayerDefinition)Field(jaw,"Definition")).EnabledChannel).Evaluate(1),1,"AutoKey records track On");
            session.Seek(2);foreach(var row in Rows(setup)){
                var link=Field(row,"Link") as WF.CheckBox;if(link!=null)link.Checked=false;
                ((WF.CheckBox)Field(row,"Enabled")).Checked=true;Edit(setup,row,63);
                var control=(FacialControlDefinition)Field(row,"Control");Near(Curve(session,control.Positive.WeightChannel).Evaluate(2),control.PositiveStrength(.63),"AutoKey writes each manually adjusted track: "+control.Name);
            }
            session.Seek(4);Edit(setup,jaw,82);Near(Curve(session,((FacialLayerDefinition)Field(jaw,"Definition")).WeightChannel).Evaluate(2),.63,"later adjustment preserves earlier key");
            session.AutoKey=false;session.Seek(5);int count=Curve(session,((FacialLayerDefinition)Field(jaw,"Definition")).WeightChannel).Keys.Count;setup.KeyAll();foreach(var row in Rows(setup)){var control=(FacialControlDefinition)Field(row,"Control");Check(Curve(session,control.Positive.WeightChannel).Keys.Exists(k=>Math.Abs(k.Time-5)<1e-8),"Key All includes every facial track");}session.Undo();Check(Curve(session,((FacialLayerDefinition)Field(jaw,"Definition")).WeightChannel).Keys.Count==count,"Key All is one undo step");session.Redo();session.Animation.Validate();
            var axis=(C.OdysseyStrengthSlider)Field(Row(setup,"Mouth_mouthCornerPullL"),"Slider");Check(axis.LeftCaption=="↓"&&axis.RightCaption=="↑","vertical range uses arrows");var raise=(C.OdysseyStrengthSlider)Field(Row(setup,"Mouth_mouthUpperLipRaiseL"),"Slider");Check(raise.LeftCaption==""&&raise.RightCaption=="↑","one-way raise has no ambiguous zero or O label");
            session.AutoKey=true;session.Seek(6);on.Checked=false;session.AutoKey=false;
            string saved=Path.Combine(directory,"enabled-keys.json");session.Save(saved);session.Open(saved);session.SelectLine(0);session.Seek(4);Check(((WF.CheckBox)Field(jaw,"Enabled")).Checked,"authored enable state survives save/open");session.Seek(6);Check(!on.Checked,"explicit Off key survives save/open");
        }
        using(var session=new A.DocumentSession())using(var setup=new C.FacialSetupControl(session)){
            var jaw=Row(setup,"Jaw_jawOpen");Edit(setup,jaw,37);setup.KeyAll();
            Near(Curve(session,((FacialLayerDefinition)Field(jaw,"Definition")).WeightChannel).Evaluate(0),.37,"Key All preserves the manually posed track when creating the first animation");
        }
        using(var session=new A.DocumentSession())using(var setup=new C.FacialSetupControl(session)){
            var jaw=Row(setup,"Jaw_jawOpen");session.AutoKey=true;session.Seek(2);((WF.CheckBox)Field(jaw,"Enabled")).Checked=false;
            Check(session.Animation!=null&&!((WF.CheckBox)Field(jaw,"Enabled")).Checked,"first AutoKey toggle from blank creates animation without resetting Off");
            ((WF.CheckBox)Field(jaw,"Enabled")).Checked=true;Edit(setup,jaw,45);Near(Curve(session,((FacialLayerDefinition)Field(jaw,"Definition")).WeightChannel).Evaluate(2),.45,"first manual track remains usable after enable toggle");
        }
        using(var session=new A.DocumentSession())using(var strip=new C.KeyframeStrip(session)){
            session.EnsureManualAnimation();var curve=new FacialCurve{Channel="JawOpen"};curve.Keys.Add(new FacialKey{Time=1,Value=.2});curve.Keys.Add(new FacialKey{Time=3,Value=.8});session.Animation.Curves.Add(curve);session.Notify();
            strip.SelectTime(1,false);strip.MoveSelected(1,false);Near(session.Animation.Curves[0].Keys[0].Time,2,"key bar moves keys");Check(session.Animation.Curves[0].Manual,"retiming marks a generated curve as manually authored");session.Undo();Check(!session.Animation.Curves[0].Manual,"undo restores generated curve ownership");Near(session.Animation.Curves[0].Keys[0].Time,1,"key move undo restores time");
            strip.SelectTime(1,false);strip.MoveSelected(.5,true);Check(session.Animation.Curves[0].Keys.Count==3,"shift-style clone preserves source key");strip.DeleteSelected();Check(session.Animation.Curves[0].Keys.Count==2,"key bar deletes selected keys");session.Undo();Check(session.Animation.Curves[0].Keys.Count==3,"key deletion undo restores key");
            strip.SelectTime(1,false);string snapshot=session.Snapshot();bool rejected=false;try{strip.MoveSelected(2,false);}catch(InvalidOperationException){rejected=true;}Check(rejected&&snapshot==session.Snapshot(),"collision rejects complete key move without changing document");
            session.Animation.Curves[0].Locked=true;rejected=false;try{strip.DeleteSelected();}catch(InvalidOperationException){rejected=true;}Check(rejected,"key bar respects locked tracks");session.Animation.Curves[0].Locked=false;
            session.ConfigureTimeline(30,1,1,4,.5,true,true);Check(session.Project.FramesPerSecond==30&&session.Animation.FramesPerSecond==30&&session.FormatTime(2)=="60","time configuration updates animation FPS and frame display");Near(session.RangeStart,1,"active range start");Near(session.RangeEnd,4,"active range end");session.Seek(0);session.Play();Near(session.Position,1,"play starts at active range");session.Pause();session.Seek(4);session.Play();Near(session.Position,1,"play restarts at active range start");session.Pause();session.ConfigureTimeline(30,1,1,4,1,false,true);session.Seek(3.99);session.Play();Pump(40);session.Tick();Check(!session.IsPlaying&&session.IsPaused,"active range stops playback at its endpoint");Near(session.Position,4,"active range endpoint is exact");session.Seek(1);session.StepKey(true);Near(session.Position,1.5,"next key uses shared animation");
            session.ConfigureTimeline(60,2,0,10,1,false,false);Check(session.FormatTime(1.5)=="00:00:01:30","timecode uses configured frame rate");
            session.SetAudio(new Odyssey.Classes.Systems.Dialogue.Audio.PcmAudio(8000,1,new float[800]));session.Seek(.3);session.Play();Pump(150);session.Tick();Check(session.IsPlaying&&session.Position>.3,"animation continues beyond the recording end");session.Stop();
            using(var configuration=new C.TimeConfigurationForm(session)){configuration.Show();Capture(configuration,Path.Combine(directory,"time-configuration.png"));configuration.Close();}
        }
        using(var session=new A.DocumentSession())using(var strip=new C.KeyframeStrip(session)){
            session.EnsureManualAnimation();var curve=new FacialCurve{Channel="jawOpen"};curve.Keys.Add(new FacialKey{Time=1,Value=.2});session.Animation.Curves.Add(curve);session.Notify();
            strip.SelectTime(1,false);strip.DeleteSelected();Check(session.Animation.Curves[0].Manual&&session.Animation.Curves[0].Keys.Count==0,"deleting the final key retains a manual empty curve");
            var phones=new PhonemeResource();phones.Items.Add(new TimedPhoneme{Symbol="AA",Start=1,End=2});
            var regenerated=FacialAnimationGenerator.Generate(phones,30,1,session.Animation,0,FacialInterpolation.Linear);
            Check(regenerated.Curves.Find(c=>c.Channel=="jawOpen").Keys.Count==0,"speech regeneration respects an explicitly emptied track");
            session.ConfigureTimeline(30,1,15,20,1,false,true);session.Undo();Near(session.RangeStart,0,"undoing extension restores a valid range start");Near(session.RangeEnd,10,"undoing extension clamps active range to duration");session.Redo();Near(session.RangeStart,15,"redo restores the extended active range");
        }
        using(var session=new A.DocumentSession())using(var setup=new C.FacialSetupControl(session)){
            session.SetAudio(new Odyssey.Classes.Systems.Dialogue.Audio.PcmAudio(8000,1,new float[1600]));session.EnsureManualAnimation();
            using(var speech=new C.SpeechEditorWindow(session,setup)){
                speech.Show();speech.RequestPreview();Wait(()=>session.SpeechPreview!=null,"short recording can audition a complete sample");Check(session.Duration>=3,"audition temporarily extends playback duration");session.Seek(1.5);Near(session.Position,1.5,"sample center remains seekable beyond short audio");
                speech.LivePreview=false;Near(session.Duration,.2,"disabling audition restores recording duration");Check(session.Position<=session.Duration,"leaving audition restores a valid recording playhead");
                foreach(var timeline in (C.TimelineControl[])Field(speech,"timelines_"))Check(timeline.PreviewPhonemes==null,"disabling audition restores original phoneme lanes");
                speech.Close();
            }
        }
        using(var session=new A.DocumentSession())using(var form=new WF.Form{ClientSize=new Size(1500,950)})using(var workflow=new C.ProductionWorkflowControl(session)){
            form.Controls.Add(workflow);workflow.Dock=WF.DockStyle.Fill;form.Show();Pump(250);
            var auto=(WF.Button)Field(workflow,"autoKeyButton_");var keyAll=(WF.Button)auto.Parent.Controls[auto.Parent.Controls.GetChildIndex(auto)+1];Check(keyAll.Name=="key-all","master Key All immediately follows AutoKey");
            keyAll.PerformClick();Check(session.Animation!=null&&session.Animation.Curves.Count>50,"master button keys all facial controls from empty workspace");
            var media=auto.Parent;int keyAllIndex=media.Controls.GetChildIndex(keyAll);var setPose=(WF.Button)media.Controls[keyAllIndex+1];Check(setPose.Name=="set-pose","Set pose immediately follows Key All");
            var frame=(WF.NumericUpDown)Field(workflow,"frameNumber_");int frameIndex=media.Controls.GetChildIndex(frame);var previous=(WF.Button)media.Controls[frameIndex-1];var next=(WF.Button)media.Controls[frameIndex+1];
            Check((string)previous.Tag=="previousKey"&&(string)next.Tag=="nextKey"&&(string)media.Controls[frameIndex+2].Tag=="subtitles","previous key, current frame and next key precede CC in the media bar");
            session.Seek(2);setPose.PerformClick();session.Seek(0);next.PerformClick();Near(session.Position,2,"relocated next key navigates the authored pose");Check(frame.Value==120,"frame field follows key navigation");previous.PerformClick();Near(session.Position,0,"relocated previous key navigates back");frame.Value=90;Near(session.Position,1.5,"relocated frame input seeks the shared playhead");session.Seek(3);Check(frame.Value==180,"scrubbing updates the frame input");
            var dock=(OdysseyLipSync.UI.OdysseyDockManager)Field(workflow,"dock_");Check(!dock.Panels.ContainsKey("speech"),"main workspace no longer has a Speech Editor launcher panel");

            var modes=(WF.TabControl)Field(workflow,"animationModes_");Check(modes.TabPages.Count==5&&modes.TabPages[2].Text=="FDS Controls","Animation Editor contains facial animation tools without speech tabs");
            var bar=(C.KeyframeBar)Field(workflow,"keyframeBar_");Check(bar.Height==72,"keyframe bar occupies the reserved 72px strip");Check(bar.Controls.Count==1&&bar.Controls[0] is C.KeyframeStrip&&bar.Controls[0].Bounds==bar.ClientRectangle,"bottom strip contains only the full-height keyframe timeline");var strip=(C.KeyframeStrip)bar.Controls[0];Check(strip.CounterText=="180 / 600"&&strip.CounterBounds.Left<10&&strip.CounterBounds.Bottom==strip.Height,"counter overlays the lower-left corner of the keyframe timeline");Capture(form,Path.Combine(directory,"main-keyframe-workspace.png"));
            Call(workflow,"PlayContext",auto,new WF.MouseEventArgs(WF.MouseButtons.Right,1,0,0,0));Check(((WF.Form)Field(bar,"timeWindow_")).Visible,"right-click Play opens modeless Time Configuration");((WF.Form)Field(bar,"timeWindow_")).Close();
            workflow.ShowSpeech();var speech=(C.SpeechEditorWindow)Field(workflow,"speechWindow_");var sample=(WF.ComboBox)Field(speech,"sample_");sample.SelectedItem="AA";speech.LivePreview=true;speech.RequestPreview();Wait(()=>session.SpeechPreview!=null,"sample phoneme builds live preview without a recording");
            session.Seek(1.5);var face=session.CapturePreview().Evaluate();Check(face.Count>0,"speech preview reaches character evaluation");string saved=session.Snapshot();string previousPreview=Odyssey.Classes.Systems.Dialogue.Serialization.PerformanceResourceSerializer.WriteAnimation(session.SpeechPreview);var settings=session.CaptureGenerationSettings();
            // The curve editor's concrete enum is set via its settings type to keep this test tied to the installed SDK.
            var vowel=settings.Settings.Vowels;var modeProperty=vowel.GetType().GetProperty("Mode");modeProperty.SetValue(vowel,Enum.Parse(modeProperty.PropertyType,"EaseIn"),null);session.CommitGenerationSettings(settings);Wait(()=>session.SpeechPreview!=null,"changing vowel curve regenerates live preview");Check(previousPreview!=Odyssey.Classes.Systems.Dialogue.Serialization.PerformanceResourceSerializer.WriteAnimation(session.SpeechPreview),"vowel settings change generated preview data");Check(session.Animation.Curves.Count>50,"live preview preserves authored facial tracks");
            var timelines=(C.TimelineControl[])Field(speech,"timelines_");timelines[0].ZoomBy(2);Near(timelines[1].ViewZoom,timelines[0].ViewZoom,"phoneme zoom follows audio");Near(timelines[2].ViewOffset,timelines[0].ViewOffset,"viseme pan follows audio");
            using(var button=new WF.Button{Tag="Apply speech"})Call(speech,"Command",button,EventArgs.Empty);Check(session.Animation.Curves.Count>50,"applying speech preserves manual face curves");Wait(()=>session.SpeechPreview!=null,"applied speech refreshes its live preview");Check(session.SelectedLine.Phonemes!=null&&session.SelectedLine.Phonemes.Items.Count==3,"applying audition saves its phoneme timing with the animation");Capture(speech,Path.Combine(directory,"speech-editor.png"));
            var speechTabs=(WF.TabControl)Field(speech,"tabs_");speechTabs.SelectedIndex=3;Capture(speech,Path.Combine(directory,"speech-curves.png"));speech.Size=speech.MinimumSize;Pump(50);
            var toolbar=((WF.Control)Field(speech,"live_")).Parent;foreach(WF.Control control in toolbar.Controls)Check(toolbar.ClientRectangle.Contains(control.Bounds),"speech toolbar fits minimum window size");Capture(speech,Path.Combine(directory,"speech-editor-small.png"));
            speechTabs.SelectedIndex=1;var grid=(WF.DataGridView)Field(speech,"phones_");string beforePhones=session.Snapshot();grid.Rows.Clear();grid.Rows.Add("AA",1,2,"a");grid.Rows.Add("B",1.5,2.5,"b");Call(speech,"SavePhones",null,EventArgs.Empty);Check(session.Snapshot()==beforePhones,"overlapping phoneme timings are rejected atomically");grid.Rows[1].Cells[1].Value=2.1;Call(speech,"SavePhones",null,EventArgs.Empty);Check(session.SelectedLine.Phonemes.Items.Count==2&&session.SelectedLine.Phonemes.Items[1].Manual,"valid timing edits are saved as manual phonemes");session.Undo();Check(session.SelectedLine.Phonemes.Items.Count==3,"phoneme timing edits are undoable");
            speech.RequestPreview();speech.Hide();Pump(200);Check(session.SpeechPreview==null,"stale preview result cannot reappear after hiding editor");speech.Show(form);Wait(()=>session.SpeechPreview!=null,"reopening speech restores live audition");
            speech.Close();Check(!speech.Visible&&session.SpeechPreview==null&&form.Enabled,"closing speech preview restores main authoring without blocking window");form.Close();
        }
        using(var main=new OdysseyLipSync.Forms.MainForm()){
            main.GetType().GetField("verificationMode_",Flags).SetValue(main,true);main.Show();Pump(200);var ribbon=(WF.ToolStrip)Field(main,"toolbar_");int speechIndex=-1;for(int i=0;i<ribbon.Items.Count;i++)if((string)ribbon.Items[i].Tag=="editPhonemes")speechIndex=i;
            Check(speechIndex>0&&(string)ribbon.Items[speechIndex-1].Tag=="workflow:audio"&&(string)ribbon.Items[speechIndex+1].Tag=="workflow:match","Speech Editor ribbon button sits between Add Audio and Match Script");Check(ribbon.Items[speechIndex].Image!=null&&ribbon.Items[speechIndex].Text=="Speech Editor","Speech Editor has its own ribbon icon and label");
            ribbon.Items[speechIndex].PerformClick();var workflow=(C.ProductionWorkflowControl)Field(main,"production_");Check(((WF.Form)Field(workflow,"speechWindow_")).Visible,"ribbon opens the modeless Speech Editor");((WF.Form)Field(workflow,"speechWindow_")).Hide();Capture(main,Path.Combine(directory,"ribbon-and-animation-bar.png"));main.Size=main.MinimumSize;Pump(100);var media=((WF.Control)Field(workflow,"autoKeyButton_")).Parent;foreach(WF.Control item in media.Parent.Controls)Check(media.Parent.ClientRectangle.Contains(item.Bounds),"top media row fits the minimum window width: "+item.Bounds);foreach(WF.Control item in media.Controls)Check(item.Height==24&&media.ClientRectangle.Contains(item.Bounds),"all media controls retain their 24px height");Capture(main,Path.Combine(directory,"minimum-window.png"));main.Close();
        }
        return assertions;
    }
}
