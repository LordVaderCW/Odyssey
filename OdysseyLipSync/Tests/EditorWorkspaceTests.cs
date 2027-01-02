using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Threading;
using WF=System.Windows.Forms;
using C=OdysseyLipSync.Controls;
using UI=OdysseyLipSync.UI;
using A=OdysseyLipSync.Application;
using Odyssey.Classes.Systems.Dialogue.Animation;
using Odyssey.Classes.Systems.Dialogue.Expressions;
using Odyssey.Classes.Systems.Dialogue.Phonetics;

internal static class EditorWorkspaceTests
{
    static int assertions;
    const BindingFlags Flags=BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public;
    static object Field(object target,string name){
        for(Type type=target.GetType();type!=null;type=type.BaseType){
            var field=type.GetField(name,Flags);if(field!=null)return field.GetValue(target);
        }
        throw new MissingFieldException(target.GetType().Name,name);
    }
    static void Call(object target,string name,params object[] args){
        for(Type type=target.GetType();type!=null;type=type.BaseType){
            var method=type.GetMethod(name,Flags);if(method!=null){method.Invoke(target,args);return;}
        }
        throw new MissingMethodException(target.GetType().Name,name);
    }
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
    static void WaveformRuler(string directory)
    {
        using(var s=new A.DocumentSession()){
            var audio=new Odyssey.Classes.Systems.Dialogue.Audio.PcmAudio(8000,1,new float[80000]);
            var peaks=new float[3200];
            for(int i=0;i<peaks.Length;i++)peaks[i]=(float)(.85*Math.Abs(Math.Sin(i*.014)*Math.Cos(i*.038)*Math.Sin(i*.8)));
            s.SetAudio(audio);s.CacheWaveform(audio,peaks);
            using(var wave=new C.TimelineControl(s,"Audio",true){Compact=true,PlaybackOverlay=true,Size=new Size(1100,66)})
            using(var image=new Bitmap(wave.Width,wave.Height)){
                s.Seek(2.5);wave.DrawToBitmap(image,wave.ClientRectangle);
                image.Save(Path.Combine(directory,"waveform-ruler.png"));
                int top=wave.Font.Height+1;
                var plot=(Bitmap)Field(wave,"plot_");
                Check(wave.Controls.Count==0&&image.GetPixel(70,1)==Color.FromArgb(54,69,84),"integrated graphite ruler without child controls");
                Check(image.GetPixel(22,top-1)==Color.FromArgb(163,183,201),"minor time ticks in compact row");
                int changed=0;
                for(int y=0;y<top;y++)for(int x=0;x<wave.Width;x++)
                    if(image.GetPixel(x,y)!=plot.GetPixel(x,y))changed++;
                Check(changed==top&&image.GetPixel(275,1)==Color.FromArgb(255,191,50),"only a single moving line across the audio ruler");
                s.Seek(3.5);wave.DrawToBitmap(image,wave.ClientRectangle);
                Check(plot==Field(wave,"plot_")&&!(bool)Field(wave,"dirtyPlot_")&&image.GetPixel(275,1)==plot.GetPixel(275,1),"seek restores cached ruler without a trail");
                wave.SetViewport(2,2);
                var click=new WF.MouseEventArgs(WF.MouseButtons.Left,1,275,4,0);
                Call(wave,"OnMouseDown",click);Call(wave,"OnMouseUp",click);
                Near(s.Position,3.25,"ruler keeps existing zoomed audio scrub mapping");
                wave.DrawToBitmap(image,wave.ClientRectangle);
                Check(image.GetPixel(275,1)==Color.FromArgb(255,191,50),"ticker aligned after zoom");
                wave.PlaybackOverlay=false;wave.DrawToBitmap(image,wave.ClientRectangle);
                Check(image.GetPixel(70,1)!=Color.FromArgb(54,69,84),"other timelines retain their original header");
            }
        }
    }
    static void KeyStripInteraction(string directory)
    {
        using(var s=new A.DocumentSession())
        using(var form=new WF.Form{ClientSize=new Size(1092,118),StartPosition=WF.FormStartPosition.CenterScreen})
        using(var strip=new C.KeyframeStrip(s){Dock=WF.DockStyle.Bottom,Height=72}){
            var focus=new WF.TextBox();
            form.Controls.Add(focus);form.Controls.Add(strip);
            s.ConfigureTimeline(60,1,0,10,1,false,false);
            foreach(string axis in new[]{"X","Y","Z"}){
                var curve=new FacialCurve{Channel="Position."+axis};
                curve.Keys.Add(new FacialKey{Time=axis[0]-'X'+1,Value=.25});
                curve.Keys.Add(new FacialKey{Time=4,Value=.5});
                s.Animation.Curves.Add(curve);
            }
            var control=FacialLayerAuthoring.Controls[0];
            s.AutoKey=true;s.AutoKeyControls(new[]{control},6,.8,true,FacialInterpolation.Linear);s.AutoKey=false;
            string weight=control.Positive.WeightChannel;
            var saved=Odyssey.Classes.Systems.Dialogue.Serialization.DialogueProjectSerializer.Deserialize(s.Snapshot());
            var keys=saved.Lines[s.SelectedIndex].Animation.Curves.Find(c=>c.Channel==weight).Keys;
            Check(!keys[0].AutoKeyed&&keys[1].AutoKeyed,"Auto Key origin survives serialization, excluding the neutral anchor");
            FacialLayerAuthoring.SetControlKey(saved.Lines[s.SelectedIndex].Animation,control,6,.7,true,FacialInterpolation.Linear);
            Check(!keys[1].AutoKeyed,"explicit key replaces recorded origin");
            s.Seek(5);
            // The regression host starts hidden. The second Show exposes the native
            // window for hit testing without moving the user's mouse.
            form.Show();form.Hide();form.TopMost=true;form.Show();form.Activate();focus.Focus();Pump(250);
            Func<double,int> x=t=>(int)Math.Round((float)strip.GetType().GetMethod("X",Flags).Invoke(strip,new object[]{t}));
            int y=(int)strip.GetType().GetMethod("LaneY",Flags).Invoke(strip,null);
            Action<string,WF.MouseButtons,int,int> mouse=(action,button,px,py)=>Call(strip,"OnMouse"+action,new WF.MouseEventArgs(button,1,px,py,0));
            var left=WF.MouseButtons.Left;var middle=WF.MouseButtons.Middle;
            using(var bitmap=new Bitmap(strip.Width,strip.Height)){
                strip.DrawToBitmap(bitmap,strip.ClientRectangle);bitmap.Save(Path.Combine(directory,"keyframe-colors.png"));
                Check(x(0)<12&&x(10)>strip.Width-12&&strip.CounterBounds.Top>y+6,"full-width plot with readout below markers");
                Color r=bitmap.GetPixel(x(1),y),g=bitmap.GetPixel(x(2),y),b=bitmap.GetPixel(x(3),y),a=bitmap.GetPixel(x(6),y);
                Check(r.R>r.G&&g.G>g.B&&b.B>b.R&&a.R>220&&a.G>190&&a.B<90,"X, Y, Z and Auto Key colors");
                Check(bitmap.GetPixel(x(4),y-4)==r&&bitmap.GetPixel(x(4),y)==g&&bitmap.GetPixel(x(4),y+4)==b,"three-axis bands on one key");
            }
            int anchor=x(4);
            Point screen=strip.PointToScreen(new Point(anchor,y));
            var wheel=WF.Message.Create(focus.Handle,0x20A,(IntPtr)((120<<16)|8),(IntPtr)((screen.Y<<16)|(screen.X&65535)));
            Check(strip.PreFilterMessage(ref wheel),"Ctrl+wheel targets the hovered strip");
            Check(form.ActiveControl==focus,"wheel zoom preserves input focus");
            Check(strip.ViewSpan<10&&Math.Abs(x(4)-anchor)<=1,"zoom anchors at cursor");
            mouse("Down",middle,anchor,y);mouse("Move",middle,anchor+50,y);mouse("Up",middle,anchor+50,y);
            Check(Math.Abs(x(4)-anchor-50)<=1&&s.RangeStart==0&&s.RangeEnd==10&&s.Position==5,"pan without transport changes");
            Call(strip,"ZoomAt",anchor,-120);Near(strip.ViewSpan,10,"wheel zoom out");
            mouse("Down",left,x(1),y);mouse("Up",left,x(1),y);
            var selection=(HashSet<double>)Field(strip,"selected_");
            Check(selection.SetEquals(new[]{1.0})&&s.Position==5,"left key click selects without seeking");
            int pickY=strip.Font.Height-1;
            mouse("Move",WF.MouseButtons.None,x(5),pickY);
            Check(strip.Cursor==WF.Cursors.Hand,"pointing hand over pick");
            mouse("Down",left,x(5),pickY);mouse("Move",left,x(7),pickY);
            Check(strip.Cursor==WF.Cursors.Hand,"pointing hand while scrubbing");
            mouse("Up",left,x(7),pickY);
            Check(strip.Cursor==WF.Cursors.Hand,"pointing hand after ruler release");
            Check(selection.Contains(1)&&s.Position==7,"ruler drag seeks without replacing selection");
            mouse("Down",WF.MouseButtons.Right,x(4),y);
            Call(strip,"PrepareMenu",strip.ContextMenuStrip,new System.ComponentModel.CancelEventArgs());
            var submenu=(WF.ToolStripMenuItem)Field(strip,"channels_");
            Check(selection.SetEquals(new[]{4.0})&&submenu.DropDownItems.Count==4,"right-click targets a stacked key");
            submenu.DropDownItems[2].PerformClick();
            Call(strip,"PrepareMenu",strip.ContextMenuStrip,new System.ComponentModel.CancelEventArgs());
            ((WF.ToolStripItem)Field(strip,"remove_")).PerformClick();
            Check(Curve(s,"Position.Y").Keys.Count==1&&Curve(s,"Position.X").Keys.Count==2&&Curve(s,"Position.Z").Keys.Count==2,"individual delete preserves adjacent channels");
            s.Undo();Check(Curve(s,"Position.Y").Keys.Count==2,"channel delete undo");
            strip.SelectTime(6,false);strip.MoveSelected(1,false);
            Check(Curve(s,weight).Keys.Find(k=>k.Time==7).AutoKeyed,"retiming preserves recorded origin");
            Call(strip,"ZoomAt",x(5),3600);
            Check(strip.ViewSpan>=4.0/60,"bounded frame-level zoom");
            double zoom=strip.ViewSpan;
            double start=strip.ViewStart;
            s.Seek(1);Near(strip.ViewStart,start,"paused seek preserves manual pan");
            s.Play();
            Check(x(1)>=0&&x(1)<strip.Width,"playback brings the pick into the current zoom");
            start=strip.ViewStart;
            s.Seek(start+zoom*.9);Near(strip.ViewStart,start,"keep backdrop stable inside the visible page");
            s.Seek(start+zoom*1.01);
            Check(strip.ViewStart>start&&x(s.Position)>0&&x(s.Position)<strip.Width/4,"page forward with overlap");
            s.Seek(9.99);Near(strip.ViewStart+zoom,10,"last page clamps to range end");
            s.Seek(0);Near(strip.ViewStart,0,"loop returns to the first page");
            Near(strip.ViewSpan,zoom,"auto pan preserves zoom");
            s.Pause();
            mouse("DoubleClick",middle,anchor,y);Near(strip.ViewSpan,10,"fit restores full range");
            form.Close();
        }
    }
    static void CheckWindowIcon(WF.Form window)
    {
        using(var brand=Odyssey.Classes.Global.Application.SdkBranding.CreateIcon(Odyssey.Classes.Global.Application.OdysseyBrandAsset.LipSyncIcon))
        using(var expected=brand.ToBitmap())
        using(var actual=window.Icon.ToBitmap()){
            Check(window.ShowIcon&&expected.Size==actual.Size,window.Text+" has a caption icon");
            for(int y=0;y<expected.Height;y++)for(int x=0;x<expected.Width;x++)
                if(actual.GetPixel(x,y)!=expected.GetPixel(x,y))throw new Exception(window.Text+" has the wrong app icon");
        }
    }
    static void AnimationSourceSampling()
    {
        using(var session=new A.DocumentSession())
        using(var graph=new C.AnimationGraphControl(session)){
            session.AddLine();
            var source=new FacialAnimation{Duration=2,DialogueId=session.SelectedLine.Id};
            foreach(string name in new[]{"jawOpen","lipClose"}){
                var curve=new FacialCurve{Channel=name};
                curve.Keys.Add(new FacialKey{Time=0,Value=source.Curves.Count==0?.25:.75});
                source.Curves.Add(curve);
            }
            session.SelectedLine.Animation=source;session.Notify();
            graph.Size=new Size(1000,480);graph.UseWorkspaceTabs();
            var preview=new FacialAnimation{Duration=2};
            var other=new FacialCurve{Channel="lipClose"};other.Keys.Add(new FacialKey{Time=0,Value=.1});
            preview.Curves.Add(other);session.SpeechPreview=preview;
            var tree=(WF.TreeView)Field(graph,"trackTree_");
            Call(graph,"TrackSelected",tree,new WF.TreeViewEventArgs(tree.Nodes[0]));
            Call(graph,"StartSampling",null,EventArgs.Empty);
            Wait(()=>(int)Field(graph,"displayVersion_")== (int)Field(graph,"sampleVersion_"),"source sampling finishes with a shorter audition");
            var samples=(Dictionary<int,PointF[]>)Field(graph,"samples_");
            Check(samples.Count==2&&samples.ContainsKey(1),"master retains tracks absent from the audition");
            foreach(int i in new[]{0,1}){
                var expected=(PointF)graph.GetType().GetMethod("KeyPoint",Flags).Invoke(graph,new object[]{source.Curves[i].Keys[0]});
                Near(samples[i][0].Y,expected.Y,"graph samples the same source as editable keys");
            }
            Check(session.CapturePreview().Animation==preview,"character still uses the speech audition");
            session.SpeechPreview=null;
            using(var second=new C.AnimationGraphControl(session)){
                foreach(var view in new[]{graph,second}){
                    Call(view,"ClearSelection");Call(view,"ActivateTrack",0);
                    ((HashSet<int>)Field(view,"selected_")).Add(0);
                    Call(view,"ActivateTrack",0);
                }
                Call(second,"DeleteSelection",null,EventArgs.Empty);
                Check(source.Curves[0].Keys.Count==0&&((HashSet<int>)Field(graph,"selected_")).Count==0,
                    "deleting a key in another view clears its stale index");
                Call(graph,"FitSelected",null,EventArgs.Empty);
            }
        }
    }

    static void AnimationTools(C.AnimationGraphControl graph,A.DocumentSession session)
    {
        var main=(WF.ToolStrip)Field(graph,"mainBar_");
        int tools=0;
        foreach(WF.ToolStripItem item in main.Items){
            var host=item as WF.ToolStripControlHost;
            var button=host==null?null:host.Control as UI.OdysseyButton;
            if(button==null)continue;
            ++tools;
            Check(button.MediaPlaybackButton&&button.Width==UI.OdysseyThemeManager.Scale(graph,24)&&button.Height==button.Width&&button.Image!=null,
                "24px media artwork on "+button.AccessibleName+" "+button.Bounds);
        }
        Check(tools==13,"media and navigation actions use icon controls");
        var type=graph.GetType();
        int top=(int)type.GetMethod("RulerTop",Flags).Invoke(graph,null);
        int left=(int)type.GetMethod("PlotLeft",Flags).Invoke(graph,null);
        int width=(int)type.GetMethod("PlotWidth",Flags).Invoke(graph,null);
        Func<int,WF.MouseEventArgs> mouse=x=>new WF.MouseEventArgs(WF.MouseButtons.Left,1,UI.OdysseyThemeManager.Scale(graph,x),UI.OdysseyThemeManager.Scale(graph,top+5),0);
        var press=mouse(left+width/4);var drag=mouse(left+width/2);
        Call(graph,"OnMouseDown",press);
        Check(graph.Capture&&graph.Cursor==WF.Cursors.Hand,"ruler captures a scrub with the hand cursor");
        double start=session.Position;Call(graph,"OnMouseMove",drag);Call(graph,"OnMouseUp",drag);
        Check(session.Position>start&&!graph.Capture,"dragging the pick seeks and releases capture");
        session.Seek(8.1);
    }
    static void Persistence(string directory)
    {
        string path=Path.Combine(directory,"editor-layout.json");
        Func<UI.OdysseyTabControl> make=()=>{
            var tabs=new UI.OdysseyTabControl();
            tabs.TabPages.Add("Dope Sheet");tabs.TabPages.Add("Curve Editor");tabs.TabPages.Add("FDS Controls");tabs.TabPages.Add("Unreal return");
            tabs.SelectedIndex=1;return tabs;
        };
        using(var owner=new WF.Form{StartPosition=WF.FormStartPosition.Manual,Location=new Point(-30000,-30000),ShowInTaskbar=false}){
            owner.Show();
            Size frame,take;int distance;
            var tabs=make();
            using(var editor=new C.DockingEditorWindow(tabs,null)){
                editor.StartPosition=WF.FormStartPosition.Manual;editor.Location=owner.Location;editor.Show(owner);Pump(50);
                Call(editor,"ConfigureLayout",path);
                editor.ClientSize=new Size(1190,682);frame=editor.Size;
                var sheet=tabs.TabPages[0];var curves=tabs.TabPages[1];var fds=tabs.TabPages[2];
                DragEditorPage(sheet,tabs,new Point(tabs.Width-5,tabs.Height/2),"Right");
                var split=(WF.SplitContainer)tabs.Parent.Parent;
                split.SplitterDistance=655;distance=split.SplitterDistance;
                Call(editor,"FloatPage",fds,owner.Location);var floating=fds.FindForm();floating.ClientSize=new Size(940,600);take=floating.Size;
                tabs.SelectedTab=curves;editor.Close();Pump(50);
                Check(!editor.Visible&&!floating.Visible&&File.Exists(path),"closing saves both docked and floating panes");
                editor.Show(owner);Pump(50);Check(floating.Visible&&floating.Size==take,"reopening restores the floating editor");
            }
            tabs=make();
            using(var editor=new C.DockingEditorWindow(tabs,null)){
                editor.StartPosition=WF.FormStartPosition.Manual;editor.Location=owner.Location;Call(editor,"ConfigureLayout",path);
                editor.Show(owner);Pump(150);
                Check(editor.Size==frame&&tabs.TabCount==2&&tabs.SelectedTab.Text=="Curve Editor"&&editor.OwnedForms.Length==1,"restored layout and selected tab from disk");
                var split=(WF.SplitContainer)tabs.Parent.Parent;
                Check(Math.Abs(split.SplitterDistance-distance)<=2&&editor.OwnedForms[0].Size==take,"restored split ratio and floating bounds");
                ((WF.Button)Field(editor,"reset_")).PerformClick();Pump(80);
                Check(tabs.Parent==editor&&tabs.TabCount==4&&tabs.SelectedIndex==1&&editor.OwnedForms.Length==0&&editor.ClientSize==new Size(1000,616),"reset restores all pages and editor size");
            }
        }
    }
    static void SpeechResize(C.SpeechEditorWindow speech)
    {
        var tabs=(WF.TabControl)Field(speech,"tabs_");
        var old=speech.Size;var before=tabs.Size;int changes=0;
        EventHandler changed=(s,e)=>++changes;tabs.SizeChanged+=changed;
        Call(speech,"OnResizeBegin",EventArgs.Empty);
        for(int i=1;i<=40;i++){speech.Size=new Size(old.Width+2*i,old.Height+i);WF.Application.DoEvents();}
        Check(changes==0&&tabs.Size==before,"speech plot layout deferred during interactive resize");
        Call(speech,"OnResizeEnd",EventArgs.Empty);Pump(80);
        Console.WriteLine("Speech resize: 40 changes, "+changes+" tab layout changes including release");
        Check(tabs.Width>before.Width&&tabs.Height>before.Height&&changes==1,"speech tabs resize once on release");
        tabs.SizeChanged-=changed;speech.Size=old;Pump(100);
    }
    static void LinkedTime(WF.Control sheet,WF.Control graph,A.DocumentSession session)
    {
        var view=Field(graph,"time_");
        Check(view==Field(sheet,"time_"),"graph views share the same horizontal timeline");
        Func<double> start=()=>(double)Field(view,"Offset");
        Func<double> span=()=>session.Duration/(double)Field(view,"Zoom");
        Func<WF.Control,string,int> metric=(control,name)=>(int)control.GetType().GetMethod(name,Flags).Invoke(control,null);
        Action<WF.Control> aligned=control=>{
            var point=(PointF)control.GetType().GetMethod("KeyPoint",Flags).Invoke(control,new object[]{new FacialKey{Time=session.Position}});
            double x=(point.X-metric(control,"PlotLeft"))/metric(control,"PlotWidth");
            Near(x,(session.Position-start())/span(),"time maps to the same fraction in both panes");
        };
        var wheel=new WF.MouseEventArgs(WF.MouseButtons.None,0,metric(sheet,"PlotLeft")+metric(sheet,"PlotWidth")/2,200,120);
        double original=span();
        Call(sheet,"NavigateWheel",wheel,WF.Keys.Control);
        Near(span(),original/1.25,"dope sheet zoom");aligned(sheet);aligned(graph);
        double left=start();
        Func<int,WF.MouseEventArgs> pan=dx=>new WF.MouseEventArgs(WF.MouseButtons.Middle,1,
            UI.OdysseyThemeManager.Scale(graph,metric(graph,"PlotLeft")+120+dx),UI.OdysseyThemeManager.Scale(graph,metric(graph,"PlotTop")+8),0);
        Call(graph,"OnMouseDown",pan(0));Call(graph,"OnMouseMove",pan(-55));Call(graph,"OnMouseUp",pan(-55));
        Check(start()>left&&(bool)Field(view,"Follow"),"curve pan updates the sheet and keeps playback following");
        aligned(sheet);aligned(graph);
        var follow=(WF.Button)Field(sheet,"follow_");follow.PerformClick();
        Check(!(bool)Field(view,"Follow")&&!((UI.OdysseyButton)Field(graph,"follow_")).Primary,"turning off follow updates the other button");
        follow.PerformClick();
        left=start();session.Seek(left+span()*.9-.06);
        session.Play();
        try{Wait(()=>{session.Tick();return start()>left;},"playback crosses the follow threshold after a pan");}
        finally{session.Pause();}
        Check(session.Position>=start()&&session.Position<=start()+span(),"playhead visible in both editors after auto-pan");
        aligned(sheet);aligned(graph);
        session.Seek(8.1);
        Call(graph,"NavigateWheel",new WF.MouseEventArgs(WF.MouseButtons.None,0,metric(graph,"PlotLeft"),200,-120),WF.Keys.Control);
        Near(span(),original,"inverse zoom from the curve editor");aligned(sheet);aligned(graph);
    }
    static void DragEditorPage(WF.TabPage page,WF.TabControl destination,Point local,string zone)
    {
        var source=(UI.OdysseyTabControl)page.Parent;source.SelectedTab=page;
        var form=source.FindForm();var hit=source.GetHeaderHitBounds(source.SelectedIndex);
        Call(form,"Down",source,new WF.MouseEventArgs(WF.MouseButtons.Left,1,hit.Left+5,hit.Top+5,0));
        var p=source.PointToClient(destination.PointToScreen(local));
        var mouse=new WF.MouseEventArgs(WF.MouseButtons.Left,1,p.X,p.Y,0);
        Call(form,"DragTab",source,mouse);
        var overlay=(WF.Form)Field(form,"preview_");var guide=(WF.Form)Field(form,"guides_");
        Check(overlay!=null&&overlay.Visible&&overlay.Opacity<.6&&guide.Visible,"translucent destination and docking guides");
        var area=destination.RectangleToScreen(destination.ClientRectangle);
        Check(zone=="Right"?overlay.Right==area.Right&&overlay.Width<area.Width:
            zone=="Bottom"?overlay.Bottom==area.Bottom&&overlay.Height<area.Height:
            zone=="Top"?overlay.Top==area.Top&&overlay.Height<area.Height:
            overlay.Bounds==area,"expected "+zone+" preview in "+area+", saw "+overlay.Bounds);
        if(form!=destination.FindForm())Check(form.Opacity<.7,"dragged floating window becomes translucent");
        Call(form,"Up",source,mouse);Pump(100);
        Check(overlay.IsDisposed&&guide.IsDisposed,"drag overlay and guides released after drop");
    }
    static void AnimationDocking(WF.Form editor,WF.TabControl tabs,A.DocumentSession session,string directory)
    {
        var initial=tabs.TabPages[1];var dope=tabs.TabPages[0];tabs.SelectedTab=dope;
        var button=(WF.Button)Field(editor,"dockButton_");button.PerformClick();Pump(80);
        var detached=dope.FindForm();
        Check(detached!=editor&&detached.Owner==editor&&tabs.TabCount==3&&dope.Controls[0].Visible,"floating dope sheet stays in the Animation Editor window family");
        CheckWindowIcon(detached);tabs.SelectedTab=initial;Pump(40);
        Check(initial.Controls[0].Visible&&dope.Controls[0].Visible,"independent graph views remain visible together");
        detached.Size=detached.MinimumSize;Pump(50);
        LinkedTime(dope.Controls[0],initial.Controls[0],session);
        ((WF.Button)Field(detached,"dockButton_")).PerformClick();Pump(80);
        Check(tabs.TabCount==4&&tabs.TabPages[0]==dope&&dope.FindForm()==editor,"docking restores original tab order");
        var hit=((UI.OdysseyTabControl)tabs).GetHeaderHitBounds(0);
        Call(editor,"Down",tabs,new WF.MouseEventArgs(WF.MouseButtons.Left,1,hit.Left+5,hit.Top+5,0));
        Call(editor,"Up",tabs,new WF.MouseEventArgs(WF.MouseButtons.Left,1,-50,hit.Bottom+50,0));Pump(80);
        Check(dope.FindForm()!=editor&&tabs.TabCount==3,"dragging a header outside the strip detaches its tab");
        DragEditorPage(dope,tabs,new Point(tabs.Width-15,tabs.Height/2),"Right");
        tabs.SelectedTab=initial;Pump(150);
        Check(dope.FindForm()==editor&&dope.Parent!=tabs&&initial.Controls[0].Visible&&dope.Controls[0].Visible,"right split shows both views");
        LinkedTime(dope.Controls[0],initial.Controls[0],session);
        var split=(WF.SplitContainer)tabs.Parent.Parent;
        Capture(split,Path.Combine(directory,"animation-split.png"));
        DragEditorPage(dope,tabs,new Point(tabs.Width/2,tabs.Height/2),"Group");
        Check(split.IsDisposed&&tabs.Parent==editor,"empty split collapses on regroup");
        DragEditorPage(dope,tabs,new Point(tabs.Width/2,tabs.Height-10),"Bottom");
        tabs.SelectedTab=initial;Pump(100);
        split=(WF.SplitContainer)tabs.Parent.Parent;
        Check(split.Orientation==WF.Orientation.Horizontal&&dope.Parent!=tabs,"bottom split creates stacked views");
        Check((int)Field(dope.Controls[0],"trackWidth_")== (int)Field(initial.Controls[0],"trackWidth_"),"stacked views align the ruler and pick");
        Capture(split,Path.Combine(directory,"animation-stack.png"));
        DragEditorPage(dope,tabs,new Point(tabs.Width/2,tabs.Height/2),"Group");
        DragEditorPage(dope,tabs,new Point(tabs.Width/2,45),"Top");
        tabs.SelectedTab=initial;Pump(100);
        Check(dope.PointToScreen(Point.Empty).Y<initial.PointToScreen(Point.Empty).Y,"top guide docks above the current tabs");
        DragEditorPage(dope,tabs,new Point(tabs.Width/2,tabs.Height/2),"Group");
        tabs.SelectedTab=dope;button.PerformClick();Pump(50);
        detached=dope.FindForm();
        var left=tabs.PointToScreen(new Point(20,tabs.Height/2));
        Call(detached,"MoveCaption",left);
        var preview=(WF.Form)Field(detached,"preview_");
        Check(detached.Opacity<.7&&preview.Left==tabs.PointToScreen(Point.Empty).X&&preview.Width<tabs.Width,"floating caption drag previews a left split");
        Call(detached,"CancelDrag");
        Check(preview.IsDisposed&&detached.Opacity==1&&dope.FindForm()==detached,"cancel restores opacity without docking");
        Call(detached,"MoveCaption",left);Call(detached,"EndCaptionDrag");Pump(100);
        tabs.SelectedTab=initial;
        Check(dope.FindForm()==editor&&dope.PointToScreen(Point.Empty).X<initial.PointToScreen(Point.Empty).X,"caption drop docks to the left");
        // Merge the original strip into the new pane to exercise both collapse directions.
        var other=(WF.TabControl)dope.Parent;
        for(int i=0;i<3;i++){
            var last=tabs.TabPages[tabs.TabCount-1];
            DragEditorPage(last,other,new Point(other.Width/2,other.Height/2),"Group");
        }
        Check(tabs.Parent==editor&&tabs.TabCount==4&&other.IsDisposed,"root tab strip survives collapse from either side");
        tabs.SelectedTab=dope;button.PerformClick();Pump(50);dope.FindForm().Close();Pump(80);
        Check(tabs.TabPages[0]==dope&&tabs.TabCount==4,"closing a floating view docks the original page");
        tabs.SelectedTab=initial;
        var graph=initial.Controls[0];Pump(120);
        var old=editor.Size;var before=graph.Size;
        Call(editor,"OnResizeBegin",EventArgs.Empty);
        var clock=System.Diagnostics.Stopwatch.StartNew();
        int version=(int)Field(graph,"sampleVersion_");
        for(int i=1;i<=40;i++){editor.Size=new Size(old.Width+2*i,old.Height+i);WF.Application.DoEvents();}
        int versions=(int)Field(graph,"sampleVersion_")-version;
        Console.WriteLine("Animation resize: 40 changes, "+versions+" graph invalidations during drag, "+clock.ElapsedMilliseconds+" ms");
        Check(versions==0&&graph.Size==before,"no curve resampling or graph layout during frame dragging");
        Call(editor,"OnResizeEnd",EventArgs.Empty);Pump(120);
        Check(graph.Width>before.Width&&graph.Height>before.Height,"graph fits the new size on release");
        editor.Size=old;Pump(100);
    }
    static void UnrealReturn(C.ProductionWorkflowControl workflow)
    {
        var feedback=(C.UnrealFeedbackControl)Field(workflow,"feedback_");
        var frame=new OdysseyLipSync.Unreal.FaceFeedback{Stream="editor-test",Character="test",Sequence=1,Received=DateTime.UtcNow,Curves=new Dictionary<string,double>{{"CTRL_expressions_jawOpen",.5}}};
        workflow.UpdateFeedback(frame);
        ((WF.Button)Field(feedback,"record_")).PerformClick();
        frame.Sequence=2;frame.EngineSeconds=.05;workflow.UpdateFeedback(frame);
        feedback.ReturnEnabled=false;
        var take=(A.DocumentSession)Field(feedback,"take_");
        Check(take.Animation!=null&&take.Animation.Curves.Count==1,"turning off Unreal return preserves an active recording");
        workflow.UpdateFeedback(frame);
        Check(Field(feedback,"latest_")==null&&Field(Field(workflow,"face_"),"feedback_")==null,"disabled return stops capture and facial preview");
        feedback.ReturnEnabled=true;frame.Received=DateTime.UtcNow;workflow.UpdateFeedback(frame);
        Check(Field(feedback,"latest_")==frame,"Unreal return resumes");
    }

    static void ConcurrentEditors(string directory)
    {
        string path=Environment.GetEnvironmentVariable("ODYSSEY_GENERATION_PREVIEW_FIXTURE");
        if(String.IsNullOrEmpty(path))return;
        var theme=UI.OdysseyThemeManager.Preset;
        try{
            using(var session=new A.DocumentSession())
            using(var host=new WF.Form{ClientSize=new Size(1500,950),StartPosition=WF.FormStartPosition.Manual,Location=new Point(-30000,-30000),ShowInTaskbar=false})
            using(var workflow=new C.ProductionWorkflowControl(session)){
                host.Controls.Add(workflow);host.Show();
                session.Open(path);session.SelectLine(0);
                var audio=Environment.GetEnvironmentVariable("ODYSSEY_SPEECH_AUDIO");
                if(!String.IsNullOrEmpty(audio))session.SetAudio(Odyssey.Classes.Systems.Dialogue.Audio.WaveDecoder.Load(audio));
                var original=session.Snapshot();
                var graph=(C.AnimationGraphControl)Field(workflow,"graph_");
                var tabs=(WF.TabControl)Field(workflow,"animationModes_");
                var editor=(WF.Form)Field(workflow,"animationWindow_");
                var speech=(C.SpeechEditorWindow)Field(workflow,"speechWindow_");
                var sample=(WF.ComboBox)Field(speech,"sample_");
                workflow.ShowSpeech();Wait(()=>session.SpeechPreview!=null,"recorded speech can be auditioned");
                workflow.ShowAnimation();session.Seek(8.1);
                Check(editor.Visible&&speech.Visible,"both editors are open");
                CheckWindowIcon(editor);CheckWindowIcon(speech);
                var search=(WF.TextBox)Field(graph,"search_");search.Text="jawOpen";
                Action sampled=()=>Wait(()=>(int)Field(graph,"displayVersion_")== (int)Field(graph,"sampleVersion_")&&Field(graph,"samples_")!=null,"graph finishes with both editors open");
                Action<string> capture=name=>{
                    graph.Refresh();Pump(160);
                    if(tabs.SelectedIndex==1||tabs.SelectedIndex==2)sampled();
                    using(var image=new Bitmap(editor.ClientSize.Width,editor.ClientSize.Height)){
                        using(var g=Graphics.FromImage(image))g.Clear(editor.BackColor);
                        tabs.DrawToBitmap(image,tabs.Bounds);
                        foreach(string field in new[]{"dockButton_","reset_"}){
                            var button=(WF.Button)Field(editor,field);
                            Check(button.Visible&&editor.ClientRectangle.Contains(button.Bounds),field+" fits the Animation Editor");
                            button.DrawToBitmap(image,button.Bounds);
                        }
                        image.Save(Path.Combine(directory,"animation-"+name+".png"));
                    }
                };
                sampled();
                foreach(string preset in new[]{"Light","Dark"}){
                    UI.OdysseyThemeManager.SetPreset(preset);UI.OdysseyThemeManager.Apply(editor);UI.OdysseyThemeManager.Apply(speech);Pump(75);sampled();capture(preset);
                }
                AnimationTools(graph,session);
                SpeechResize(speech);
                var strip=(WF.TabControl)Field(speech,"tabs_");
                var timings=strip.TabPages[1];
                DragEditorPage(timings,strip,new Point(strip.Width/2,strip.Height-5),"Bottom");
                Check(timings.Parent!=strip&&timings.Visible,"timing editor docks below the timeline");
                Capture((WF.SplitContainer)strip.Parent.Parent,Path.Combine(directory,"speech-split.png"));
                DragEditorPage(timings,strip,new Point(strip.Width/2,strip.Height/2),"Group");
                strip.SelectedTab=timings;
                Check(((WF.Button)Field(speech,"apply_")).Text.Contains("timing"),"timings retain their apply command");
                strip.SelectedIndex=0;
                AnimationDocking(editor,tabs,session,directory);
                sample.SelectedItem="TH";Wait(()=>session.SpeechPreview!=null,"switching to a shorter sample succeeds");
                editor.Size=editor.MinimumSize;
                tabs.SelectedIndex=2;graph=(C.AnimationGraphControl)tabs.SelectedTab.Controls[0];search=(WF.TextBox)Field(graph,"search_");Pump(100);
                Check(search.Text=="","FDS search opens ready for a name");
                search.Text="jaw";Pump(40);
                var matches=(List<int>)Field(graph,"channelIds_");
                Check(matches.Count>0&&matches.TrueForAll(i=>session.Animation.Curves[i].Channel.StartsWith("CTRL_expressions_")),"FDS search stays scoped to controls");
                search.Text="";capture("fds");
                tabs.SelectedIndex=3;Pump(100);capture("return");UnrealReturn(workflow);capture("take");
                tabs.SelectedIndex=0;graph=(C.AnimationGraphControl)tabs.SelectedTab.Controls[0];
                search=(WF.TextBox)Field(graph,"search_");matches=(List<int>)Field(graph,"channelIds_");Pump(100);
                AnimationTools(graph,session);capture("tracks");
                int fullWidth=(int)Field(graph,"trackWidth_");
                Check(matches.Count==session.Animation.Curves.Count&&new HashSet<int>(matches).Count==matches.Count,"all tracks are grouped exactly once");
                var group=(UI.OdysseyToolbarComboBox)Field(graph,"category_");
                group.ComboBox.SelectedItem="Lips";Pump(80);
                Check(matches.Count>0&&matches.Count<session.Animation.Curves.Count,"track groups filter the dope sheet");
                Check((int)Field(graph,"trackWidth_")<=fullWidth,"filtered track list fits the current labels");
                capture("dope");
                var list=(WF.ListBox)Field(graph,"channels_");
                int first=list.TopIndex;
                var bounds=list.GetItemRectangle(first);
                var label=graph.PointToClient(list.PointToScreen(new Point(bounds.Left,bounds.Top+bounds.Height/2)));
                var position=(PointF)graph.GetType().GetMethod("TrackKeyPoint",Flags).Invoke(graph,new object[]{matches[first],new FacialKey()});
                Check(Math.Abs(label.Y-position.Y*graph.DeviceDpi/96)<=1,"dope sheet keys align with filtered track labels");
                tabs.SelectedIndex=1;graph=(C.AnimationGraphControl)tabs.SelectedTab.Controls[0];search=(WF.TextBox)Field(graph,"search_");
                Check(search.Text=="jawOpen","the curve editor kept its search while other tabs were open");sampled();
                var channel=session.Animation.Curves[(int)Field(graph,"curve_")];
                var point=(PointF)graph.GetType().GetMethod("KeyPoint",Flags).Invoke(graph,new object[]{channel.Keys.Find(k=>k.Time>=7.5&&k.Value>.02)});
                var mouse=new WF.MouseEventArgs(WF.MouseButtons.Left,1,(int)Math.Round(point.X*graph.DeviceDpi/96),(int)Math.Round(point.Y*graph.DeviceDpi/96),0);
                Call(graph,"OnMouseDown",mouse);Call(graph,"OnMouseUp",mouse);sampled();capture("compact");
                foreach(string field in new[]{"mainBar_","valuesBar_"}){
                    var bar=(WF.ToolStrip)Field(graph,field);
                    foreach(WF.ToolStripItem item in bar.Items)if(item.Available)
                        Check(item.Placement==WF.ToolStripItemPlacement.Main&&bar.ClientRectangle.Contains(item.Bounds),"compact toolbar fits "+item.Text+" "+item.Bounds+" in "+bar.ClientRectangle);
                }
                Check(((WF.TextBox)((WF.ToolStripControlHost)Field(graph,"timeBox_")).Control).Enabled,"click on a plotted key enables numeric editing");
                var snap=(UI.OdysseyToolbarComboBox)Field(graph,"snap_");
                Check(snap.SelectedIndex==1&&snap.Items.Count==3,"single snap selector defaults to frames");
                speech.LivePreview=false;Pump(30);speech.Close();editor.Close();
                workflow.ShowAnimation();workflow.ShowSpeech();speech.LivePreview=true;sample.SelectedIndex=0;
                Wait(()=>session.SpeechPreview!=null,"reopening in reverse order restores live preview");
                tabs.SelectedIndex=1;sampled();Check(session.Snapshot()==original,"audition and mode switches leave authored keys unchanged");
                editor.Close();speech.Close();host.Close();
            }
        }finally{UI.OdysseyThemeManager.SetPreset(theme);}
    }

    static void SpeechPreviewLayout(string directory)
    {
        var source=Environment.GetEnvironmentVariable("ODYSSEY_GENERATION_PREVIEW_FIXTURE");
        if(String.IsNullOrEmpty(source))return;
        var theme=UI.OdysseyThemeManager.Preset;
        try{
            using(var session=new A.DocumentSession())
            using(var setup=new C.FacialSetupControl(session))
            using(var speech=new C.SpeechEditorWindow(session,setup)){
                session.Open(source);session.SelectLine(0);
                string audio=Environment.GetEnvironmentVariable("ODYSSEY_SPEECH_AUDIO");
                if(!String.IsNullOrEmpty(audio))session.SetAudio(Odyssey.Classes.Systems.Dialogue.Audio.WaveDecoder.Load(audio));
                string original=session.Snapshot();
                speech.StartPosition=WF.FormStartPosition.Manual;speech.Location=new Point(-30000,-30000);speech.ShowInTaskbar=false;speech.Show();
                var sample=(WF.ComboBox)Field(speech,"sample_");var tabs=(WF.TabControl)Field(speech,"tabs_");
                var viseme=(WF.ComboBox)Field(speech,"viseme_");var apply=(WF.Button)Field(speech,"apply_");
                var lanes=(C.TimelineControl[])Field(speech,"timelines_");
                Check(sample.SelectedIndex==0,"loading a recording after editor construction selects its phonemes");
                Wait(()=>apply.Enabled&&lanes[1].PreviewPhonemes!=null,"recording preview is ready");
                Check(lanes[1].PreviewPhonemes.Items.Count==session.SelectedLine.Phonemes.Items.Count,"recorded timing count matches");
                var sections=(WF.Control)Field(setup,"speechSections_");
                foreach(WF.Control child in sections.Controls[0].Controls)
                    if(child is WF.Button&&!((WF.Control)child.Tag).Visible)((WF.Button)child).PerformClick();
                Pump(500);session.Seek(8.1);
                Action<string> capture=name=>{
                    Pump(120);
                    using(var image=new Bitmap(speech.ClientSize.Width,speech.ClientSize.Height)){
                        for(int i=speech.Controls.Count-1;i>=0;--i){
                            var child=speech.Controls[i];
                            if(child.Visible)child.DrawToBitmap(image,child.Bounds);
                        }
                        image.Save(Path.Combine(directory,"speech-"+name+".png"));
                    }
                };
                foreach(string preset in new[]{"Light","Dark"}){
                    UI.OdysseyThemeManager.SetPreset(preset);UI.OdysseyThemeManager.Apply(speech);capture(preset);
                }
                lanes[0].ZoomBy(22);Near(lanes[0].ViewZoom,lanes[2].ViewZoom,"recording zoom reaches visemes");
                lanes[2].SetViewport(28,7.5);Near(lanes[1].ViewOffset,7.5,"panning a viseme lane moves phonemes");
                capture("detail");
                var title=(WF.Control)Field(speech,"transportTitle_");
                Check(title.Text!="Playback","the current sound and viseme are visible even when blocks are too small");
                lanes[2].SelectionStart=8;lanes[2].SelectionEnd=8.25;lanes[2].LoopRange(null,EventArgs.Empty);
                Near(lanes[0].SelectionStart,8,"selected region shared with waveform");
                lanes[0].ClearRange(null,EventArgs.Empty);Near(lanes[2].SelectionEnd,0,"clearing waveform range clears all lanes");
                session.LoopPlayback=false;
                tabs.SelectedIndex=1;capture("timings");
                var table=(WF.DataGridView)Field(speech,"phones_");
                Near(session.Position,8.1,"opening timings keeps the playhead in place");
                Check(table.CurrentRow.Index>0&&Convert.ToDouble(table.CurrentRow.Cells[1].Value)<=8.1&&Convert.ToDouble(table.CurrentRow.Cells[2].Value)>8.1,"timings jump to the playing phoneme");
                Check(Convert.ToString(table.CurrentRow.Cells[1].FormattedValue)==Convert.ToDouble(table.CurrentRow.Cells[1].Value).ToString("F3"),"grid shows seconds to three decimals");
                Check(apply.Text=="Apply timings"&&!apply.Enabled,"only the timing action is offered on the timing tab");
                tabs.SelectedIndex=2;capture("overview");
                var channels=(WF.ComboBox)Field(speech,"channels_");channels.SelectedItem="jawOpen";capture("jaw");
                tabs.SelectedIndex=0;speech.Size=speech.MinimumSize;capture("compact");
                Check(!apply.Parent.ClientRectangle.IsEmpty&&apply.Parent.ClientRectangle.Contains(apply.Bounds),"primary action fits compact footer");
                viseme.SelectedItem="Open";Check(!apply.Enabled&&sample.SelectedIndex>0,"choosing a viseme invalidates the previous result");
                Wait(()=>apply.Enabled&&apply.Text=="Apply sample","sample action identifies replacement");
                speech.LivePreview=false;
                Check(!apply.Enabled&&session.SpeechPreview==null,"no stale preview can be applied");
                Check(session.Snapshot()==original,"preview and theme changes leave the recording intact");
                tabs.SelectedIndex=1;var row=table.CurrentRow;var previous=session.SelectedLine.Phonemes.Items[0];
                row.Cells[3].Value="test";
                Check(apply.Enabled,"editing a phoneme enables the timing action");
                tabs.SelectedIndex=0;speech.LivePreview=true;Wait(()=>session.SpeechPreview!=null,"preview available during a timing edit");
                Check(!apply.Enabled,"pending timings block applying an outdated preview");
                tabs.SelectedIndex=1;apply.PerformClick();
                var updated=session.SelectedLine.Phonemes.Items[0];
                Check(updated.End==previous.End&&updated.Manual==previous.Manual&&updated.Confidence==previous.Confidence,"untouched phoneme precision and flags survive editing another row");
                Check(session.SelectedLine.Phonemes.Items.Exists(x=>x.Word=="test"),"footer applies edited grid values");
                speech.Close();
            }
        }finally{UI.OdysseyThemeManager.SetPreset(theme);}
    }
    static void CheckMenuGroup(WF.ToolStripMenuItem group, WF.ToolStripMenuItem recent,
        Dictionary<string,WF.ToolStripMenuItem> commands, HashSet<WF.Keys> shortcuts)
    {
        bool afterSeparator=true;
        foreach(WF.ToolStripItem entry in group.DropDownItems){
            if(entry is WF.ToolStripSeparator){
                Check(!afterSeparator,"empty section in "+group.Text);
                afterSeparator=true;
                continue;
            }
            afterSeparator=false;
            var item=(WF.ToolStripMenuItem)entry;
            if(item==recent)continue;
            if(item.HasDropDownItems){
                CheckMenuGroup(item,recent,commands,shortcuts);
                continue;
            }
            string id=item.Tag as string;
            Check(!String.IsNullOrEmpty(id)&&!commands.ContainsKey(id),"missing or duplicate menu command: "+item.Text);
            commands.Add(id,item);
            if(item.ShortcutKeys!=WF.Keys.None)
                Check(shortcuts.Add(item.ShortcutKeys),"duplicate shortcut: "+item.ShortcutKeys);
        }
        Check(!afterSeparator,"empty menu or trailing separator in "+group.Text);
    }

    public static int Writer(string directory)
    {
        using(var main=new OdysseyLipSync.Forms.MainForm()){
            main.GetType().GetField("verificationMode_",Flags).SetValue(main,true);
            main.Show();Pump(200);CheckWriterAndPlugins(main,directory);main.Close();
        }
        return assertions;
    }
    static void CheckWriterAndPlugins(WF.Form main,string directory)
    {
        var workflow=(C.ProductionWorkflowControl)Field(main,"production_");
        Call(main,"Execute","plugins");
        var plugins=(WF.Form)Field(main,"pluginsWindow_");
        CheckWindowIcon(plugins);
        Check(((WF.Label)Field(plugins,"state_")).Text.StartsWith("Installed"),"bundled SDK speech plugin binds both entry points");
        Call(main,"Execute","plugins");
        Check(plugins==Field(main,"pluginsWindow_"),"reuse the Plugins window");
        Capture(plugins,Path.Combine(directory,"plugins.png"));
        Call(plugins,"ShowOutput",null,EventArgs.Empty);
        Pump(120);
        var output=(WF.TextBoxBase)Field(Field(workflow,"outputDocument_"),"text_");
        Check(workflow.OutputVisible && output.Text.Contains("recognize_words.py") && output.Text.Contains("align_phonemes.py"),"main Output contains both speech workers");
        Capture(main,Path.Combine(directory,"application-output.png"));
        workflow.ToggleOutput();

        var project=A.ProductionWorkflow.Create(Path.Combine(directory,"writer-"+Guid.NewGuid().ToString("N").Substring(0,8)));
        workflow.OpenProduction(project.ProjectFilePath);
        Call(main,"Execute","scriptWindow");
        var writer=(WF.Form)Field(main,"screenplayWindow_");
        CheckWindowIcon(writer);
        var source=(WF.RichTextBox)Field(writer,"editor_");
        var preview=(WF.RichTextBox)Field(writer,"page_");
        Call(writer,"Insert","scene");
        Check(source.SelectedText=="INT. LOCATION - DAY","scene template ready to replace");
        source.SelectedText="INT. OBSERVATORY - NIGHT";
        Call(writer,"Insert","action");
        source.SelectedText="A light moves across the far wall.";
        Call(writer,"Insert","character");
        var key=new WF.KeyPressEventArgs('m');
        Call(writer,"TypeCharacter",source,key);
        Check(key.KeyChar=='M',"speaker template capitalises typing");
        source.SelectedText="MARA";
        Call(writer,"Insert","parenthetical");
        source.SelectedText="quietly";
        Call(writer,"Insert","dialogue");
        source.SelectedText="Did you hear that?";
        Call(writer,"Insert","character");
        source.SelectedText="JON";
        Call(writer,"Insert","dialogue");
        source.SelectedText="Just the wind. Leave the light on.";
        Call(writer,"Insert","transition");
        source.Select(source.TextLength,0);
        Wait(()=>preview.Text.Contains("Just the wind."),"writer shows formatted page preview");
        Check(preview.Text.Contains("(quietly)")&&preview.Text.Contains("CUT TO:"),"delivery and transition preview: "+source.Text+" / "+preview.Text);
        Check(!File.Exists(project.ScriptPath),"draft does not write a project");
        Capture(writer,Path.Combine(directory,"screenplay-writer.png"));
        var apply=(WF.Button)Field(writer,"apply_");
        var scenes=(WF.ListBox)Field(writer,"scenes_");
        var cast=(WF.ListBox)Field(writer,"cast_");
        var tools=(WF.Control)Field(writer,"tools_");
        string draft=source.Text;
        Check(scenes.Items.Count==1&&cast.Items.Count==2,"scene and cast lists use formatted source");
        source.AppendText("\n\nEXT. RIDGE - DAWN\n\nMARA\nThat was no wind.");
        Wait(()=>scenes.Items.Count==2,"outline updates during typing");
        scenes.SelectedIndex=0;Check(source.SelectionStart==0,"outline jumps to first scene");
        scenes.SelectedIndex=1;
        Check(source.SelectionStart==source.Text.IndexOf("EXT. RIDGE")&&preview.SelectionStart==preview.Text.IndexOf("EXT. RIDGE"),"second scene synchronises source and preview");
        cast.SelectedIndex=0;source.Select(source.TextLength,0);
        ((WF.Button)Field(writer,"cue_")).PerformClick();
        Check(source.Text.EndsWith("\n\nJON"),"insert a character from the cast");
        Call(writer,"ShowSearch",false);
        var find=(WF.TextBox)Field(writer,"find_");
        var replace=(WF.TextBox)Field(writer,"replacement_");
        find.Text="wind";replace.Text="rain";
        Call(writer,"FindMatch",false);
        Check(source.SelectionStart==source.Text.IndexOf("wind"),"forward search wraps");
        Call(writer,"FindMatch",true);
        Check(source.SelectionStart==source.Text.LastIndexOf("wind"),"reverse search wraps");
        var search=(WF.Control)Field(writer,"search_");
        foreach(WF.Control child in search.Controls)if(child is WF.Button&&child.Text=="Replace")((WF.Button)child).PerformClick();
        Check(source.Text.Contains("no rain")&&source.Text.Contains("the wind"),"replace one match");
        var fullSize=writer.Size;writer.Size=writer.MinimumSize;Pump(100);
        foreach(WF.Control b in tools.Controls){
            Check(b.Visible&&tools.ClientRectangle.Contains(b.Bounds),"compact writer command fits "+b.Name);
            foreach(WF.Control other in tools.Controls)if(b!=other)Check(!b.Bounds.IntersectsWith(other.Bounds),"writer commands are separate");
        }
        foreach(WF.Control item in search.Controls)Check(search.ClientRectangle.Contains(item.Bounds),"compact search fits "+item.Text+" "+item.Bounds);
        Wait(()=>preview.Text.Contains("no rain"),"preview updates after replacement");
        Capture(writer,Path.Combine(directory,"writer-compact.png"));
        var scriptTheme=UI.OdysseyThemeManager.CaptureTheme();
        try{
            UI.OdysseyThemeManager.SetPreset("Dark");UI.OdysseyThemeManager.Apply(writer);Pump(80);
            Check(source.Font.Name=="Consolas"&&source.Text.Contains("no rain"),"theme change preserves source typeface and draft");
            writer.Size=fullSize;Pump(80);
            Capture(writer,Path.Combine(directory,"writer-dark.png"));
        }finally{UI.OdysseyThemeManager.ApplyTheme(scriptTheme);UI.OdysseyThemeManager.Apply(writer);}
        Wait(()=>(int)Field(writer,"installed_")== (int)Field(writer,"revision_"),"theme change finishes formatting");
        var heading=preview.Text.IndexOf("EXT. RIDGE");
        Pump(80);
        var location=preview.GetPositionFromCharIndex(heading+3);
        location.Y+=6;
        int hit=preview.GetCharIndexFromPosition(location);
        Call(writer,"JumpToSource",preview,new WF.MouseEventArgs(WF.MouseButtons.Left,2,location.X,location.Y,0));
        Check(source.SelectionStart==source.Text.IndexOf("EXT. RIDGE"),"page double-click jumps to the original source paragraph: expected "+source.Text.IndexOf("EXT. RIDGE")+" got "+source.SelectionStart+" at "+location+" hit "+hit+" heading "+heading+" revisions "+Field(writer,"installed_")+"/"+Field(writer,"revision_"));
        source.Text="INT. FIRST - DAY\n\n"+new string('a',320)+"\n\n[id=0e814a77-fddb-4176-a62b-ba0de80adf60]\nEXT. LAST - NIGHT";
        Wait(()=>preview.Text.Contains("EXT. LAST"),"long source finishes formatting");
        scenes.SelectedIndex=1;
        Check(preview.SelectionStart==preview.Text.IndexOf("EXT. LAST"),"wrapped lines and hidden IDs do not offset the page selection");

        Call(writer,"Command","outline");Call(writer,"Command","preview");
        Check(!scenes.Visible&&!preview.Visible&&source.Visible,"focus mode keeps source");
        Call(writer,"Command","outline");Call(writer,"Command","preview");
        Check(scenes.Visible&&preview.Visible,"restore both panels");
        writer.Size=fullSize;search.Visible=false;
        source.Text=draft;Wait(()=>scenes.Items.Count==1,"restore draft");
        apply.PerformClick();
        Wait(()=>apply.Enabled&&!workflow.IsBusy,"writer completes its background update");
        var script=Odyssey.Classes.Systems.Dialogue.Serialization.DialogueProjectSerializer.Load(project.ScriptPath);
        Check(script.Lines.Count==2&&script.Lines[0].Character=="MARA"&&script.Lines[0].Direction=="quietly"&&script.Lines[1].Character=="JON","apply extracts only spoken lines");
        Check(script.Screenplay==source.Text && script.Lines[0].Scene=="INT. OBSERVATORY - NIGHT","source and scene survive project reload");
        string saved=script.Screenplay;
        source.Text="INT. A ROOM - DAY\n\nNo spoken lines.";
        apply.PerformClick();
        Check(workflow.ReadScreenplay()==saved,"invalid draft leaves the script intact");
        source.Text=saved.Replace("Did you hear that?","Is anyone there?");
        apply.PerformClick();
        Wait(()=>apply.Enabled&&!workflow.IsBusy,"reapply updated script");
        var edited=Odyssey.Classes.Systems.Dialogue.Serialization.DialogueProjectSerializer.Load(project.ScriptPath);
        Check(edited.Lines[1].Id==script.Lines[1].Id&&edited.Lines[0].Text=="Is anyone there?","unchanged dialogue identity retained");
        Check(Directory.GetFiles(Path.Combine(project.DirectoryPath,"History"),"screenplay.json",SearchOption.AllDirectories).Length>0,"writer saves previous project script");
        writer.Close();
        Check(writer.IsDisposed,"applied writer closes cleanly");
        bool conflict=false;
        try{project.UpdateScreenplay(saved,saved,CancellationToken.None);}catch(InvalidOperationException){conflict=true;}
        Check(conflict&&workflow.ReadScreenplay()==edited.Screenplay,"stale script update rejected without overwriting a newer edit");
        workflow.ResetWorkspace();
    }

    static void CheckSpeechPlugin(string directory)
    {
        var library=new Odyssey.Classes.Systems.PluginSystem.clsPluginManager();
        library.LoadPlugins();
        var entry=library.FindPluginById("odyssey.lipsync.speech");
        Check(entry!=null&&entry.IsInstalled&&library.ValidatePluginFiles(entry),"speech script registered in the SDK library");
        var absent=new Odyssey.Classes.Systems.PluginSystem.clsPluginManager(Path.Combine(directory,"absent-library"));
        var type=typeof(A.ProductionWorkflow).Assembly.GetType("OdysseyLipSync.Application.SpeechPlugin",true);
        var fallback=Activator.CreateInstance(type,Flags,null,new object[]{absent},null);
        Check(!(bool)type.GetProperty("Installed",Flags).GetValue(fallback,null),"missing library selects direct SDK fallback");
        string audio=Environment.GetEnvironmentVariable("ODYSSEY_SPEECH_PLUGIN_TEST_AUDIO");
        if(String.IsNullOrEmpty(audio))return;
        var clip=Odyssey.Classes.Systems.Dialogue.Audio.WaveDecoder.Load(audio);
        string path=Path.Combine(directory,"speech-check.wav");
        File.WriteAllBytes(path,clip.Trim(0,Math.Min(9,clip.Duration)).ToWave());
        var model=A.ProductionWorkflow.Create(Path.Combine(directory,"speech-check-"+Guid.NewGuid().ToString("N").Substring(0,8)));
        model.UpdateScreenplay("INT. HALL - NIGHT\n\nSPEAKER\nWho is this intruder that dares enter Sith dominions?", "",CancellationToken.None);
        model.AddAudio(new[]{path},CancellationToken.None);
        var take=model.Manifest.Clips[0];
        var report=model.Match(take,CancellationToken.None);
        Check(report.Recognition.Words.Count>0,"SDK script recognises speech");
        var direct=(Odyssey.Classes.Systems.Dialogue.Alignment.WordRecognitionResult)type.GetMethod("Recognize",Flags).Invoke(fallback,new object[]{path,CancellationToken.None});
        Check(direct.Words.Count==report.Recognition.Words.Count,"fallback produces the same word count");
        for(int i=0;i<direct.Words.Count;i++){
            Check(direct.Words[i].Text==report.Recognition.Words[i].Text,"same word through plugin and fallback");
            Near(direct.Words[i].Start,report.Recognition.Words[i].Start,"same word onset through plugin and fallback");
            Near(direct.Words[i].End,report.Recognition.Words[i].End,"same word ending through plugin and fallback");
        }
        model.Generate(take,CancellationToken.None,delegate(string message){Console.WriteLine(message);});
        var project=Odyssey.Classes.Systems.Dialogue.Serialization.DialogueProjectSerializer.Load(model.ClipPath(take,"recording.json"));
        var line=project.Lines[0];
        Check(line.Phonemes.Items.Count>0&&line.Animation.Curves.Count>=25,"plugin alignment produces speech curves");
        Console.WriteLine("SDK speech plugin produced {0} words, {1} phonemes, {2} curves",report.Recognition.Words.Count,line.Phonemes.Items.Count,line.Animation.Curves.Count);
    }

    static void CheckMenus(WF.Form main,string directory)
    {
        var menu=main.MainMenuStrip;
        var recent=(WF.ToolStripMenuItem)Field(main,"recentMenu_");
        var commands=new Dictionary<string,WF.ToolStripMenuItem>();
        var shortcuts=new HashSet<WF.Keys>();
        string[] headings={"&File","&Edit","&View","&Dialogue","&Audio","A&nimation","&Characters","&Tools","&Help"};
        Check(menu.Items.Count==headings.Length,"main menu count");
        for(int i=0;i<headings.Length;i++){
            var group=(WF.ToolStripMenuItem)menu.Items[i];
            Check(group.Text==headings[i]&&!group.IsOnOverflow,"menu heading "+headings[i]);
            CheckMenuGroup(group,recent,commands,shortcuts);
        }
        Check(commands.Count==76&&shortcuts.Count==23&&!commands.ContainsKey("upperFace"),"menu commands and shortcuts preserved");
        Check(commands["properties"].ShortcutKeys==WF.Keys.F4&&!commands.ContainsKey("panel:inspector"),"single facial panel shortcut");
        Check(commands["play"].ShortcutKeys==WF.Keys.F5&&commands["stop"].ShortcutKeys==(WF.Keys.Shift|WF.Keys.F5),"playback shortcuts");
        Check(commands["metaHumanPreview"].ShortcutKeys==(WF.Keys.Control|WF.Keys.Shift|WF.Keys.M),"OdysseyDNA shortcut");
        Check(commands["workflow:export"].OwnerItem==commands["unrealExport"].OwnerItem,"project and current Unreal export together");
        Check(commands["validate"].OwnerItem==recent.OwnerItem&&commands["validate"].ShortcutKeys==WF.Keys.F7,"project validation in File");
        foreach(string name in new[]{"preview30","preview60"}){
            commands[name].PerformClick();
            Call(Field(main,"commands_"),"Refresh");
            Check(commands[name].Checked&&commands["preview30"].Checked!=commands["preview60"].Checked,"preview rate check: "+name);
        }
        Check(!commands["cancel"].Enabled&&!commands["importLegacyLip"].Enabled,"idle and line-specific commands unavailable in empty project");
        Check(commands["editPhonemes"].Enabled&&commands["editAnimation"].Enabled,"editors available in empty project");
        Capture(menu,Path.Combine(directory,"main-menu.png"));
        foreach(int index in new[]{0,2,4,5,7}){
            var group=(WF.ToolStripMenuItem)menu.Items[index];
            group.ShowDropDown();
            try{Capture(group.DropDown,Path.Combine(directory,"menu-"+group.Text.Replace("&","")+".png"));}
            finally{group.HideDropDown();}
        }
        Console.WriteLine("Verified {0} menu commands and {1} unique shortcuts",commands.Count,shortcuts.Count);
    }

    public static int Run(string directory)
    {
        Directory.CreateDirectory(directory);
        foreach(var type in typeof(C.AnimationGraphControl).Assembly.GetTypes())
            if(typeof(WF.Form).IsAssignableFrom(type))
                Check(typeof(UI.OdysseyWindow).IsAssignableFrom(type),type.Name+" inherits the LipSync window icon");
        Persistence(directory);
        AnimationSourceSampling();
        ConcurrentEditors(directory);
        SpeechPreviewLayout(directory);
        ManualResetAndClock();
        WaveformRuler(directory);
        KeyStripInteraction(directory);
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

            var modes=(WF.TabControl)Field(workflow,"animationModes_");Check(modes.TabPages.Count==4&&modes.TabPages[2].Text=="FDS Controls"&&modes.TabPages[3].Text=="Unreal return","Animation Editor contains facial animation tools without speech tabs");
            var bar=(C.KeyframeBar)Field(workflow,"keyframeBar_");Check(bar.Height==72,"keyframe bar occupies the reserved 72px strip");Check(bar.Controls.Count==1&&bar.Controls[0] is C.KeyframeStrip&&bar.Controls[0].Bounds==bar.ClientRectangle,"bottom strip contains only the full-height keyframe timeline");var strip=(C.KeyframeStrip)bar.Controls[0];Check(strip.CounterText=="180 / 600"&&strip.CounterBounds.Left<10&&strip.CounterBounds.Bottom==strip.Height&&strip.CounterBounds.Width<strip.Width/2,"counter stays at the lower left of the full-width timeline");Capture(form,Path.Combine(directory,"main-keyframe-workspace.png"));
            var topWave=(C.TimelineControl)Field(workflow,"waveform_");
            int waveHeight=(int)topWave.GetType().GetMethod("PlotTop",Flags).Invoke(topWave,null);
            int barHeight=(int)strip.GetType().GetMethod("RulerHeight",Flags).Invoke(strip,null);
            Check(barHeight==waveHeight&&barHeight==strip.Font.Height+1,"both rulers use the same compact height");
            Check(topWave.PointToScreen(Point.Empty).X==strip.PointToScreen(Point.Empty).X&&strip.Width==topWave.Width,"aligned timeline client edges");
            Action verifyView=delegate{
                Near(topWave.ViewOffset,strip.ViewStart,"shared timeline offset");
                Near(session.Duration/topWave.ViewZoom,strip.ViewSpan,"shared timeline span");
                foreach(double f in new[]{0,.25,.5,.9,1}){
                    var times=new object[]{strip.ViewStart+strip.ViewSpan*f};
                    float audioX=(float)topWave.GetType().GetMethod("PixelAt",Flags).Invoke(topWave,times);
                    Near(audioX,(float)strip.GetType().GetMethod("X",Flags).Invoke(strip,times),"peaks and keys share pixel coordinates");
                }
            };
            verifyView();
            Call(strip,"ZoomAt",strip.Width/2,480);verifyView();
            var middle=WF.MouseButtons.Middle;
            double beforePan=strip.ViewStart;
            Call(topWave,"OnMouseDown",new WF.MouseEventArgs(middle,1,640,25,0));
            Call(topWave,"OnMouseMove",new WF.MouseEventArgs(middle,1,740,25,0));
            Call(topWave,"OnMouseUp",new WF.MouseEventArgs(middle,1,740,25,0));
            Check(strip.ViewStart<beforePan&&session.Position==3,"waveform middle drag pans both without seeking");
            verifyView();Call(topWave,"NavigateWheel",500,120,true);verifyView();
            topWave.ZoomBy(1.25);verifyView();
            session.Play();session.Seek(9.5);verifyView();
            Check(strip.ViewStart>0&&strip.ViewStart+strip.ViewSpan>=9.5,"both follow playback");
            session.Seek(.01);verifyView();session.Pause();
            topWave.ResetView();verifyView();Near(strip.ViewSpan,10,"audio fit resets both timelines");
            session.Seek(3);
            Call(workflow,"PlayContext",auto,new WF.MouseEventArgs(WF.MouseButtons.Right,1,0,0,0));Check(((WF.Form)Field(bar,"timeWindow_")).Visible,"right-click Play opens modeless Time Configuration");((WF.Form)Field(bar,"timeWindow_")).Close();
            workflow.ShowSpeech();var speech=(C.SpeechEditorWindow)Field(workflow,"speechWindow_");var sample=(WF.ComboBox)Field(speech,"sample_");sample.SelectedItem="AA";speech.LivePreview=true;speech.RequestPreview();Wait(()=>session.SpeechPreview!=null,"sample phoneme builds live preview without a recording");
            session.Seek(1.5);var face=session.CapturePreview().Evaluate();Check(face.Count>0,"speech preview reaches character evaluation");string saved=session.Snapshot();string previousPreview=Odyssey.Classes.Systems.Dialogue.Serialization.PerformanceResourceSerializer.WriteAnimation(session.SpeechPreview);var settings=session.CaptureGenerationSettings();
            // The curve editor's concrete enum is set via its settings type to keep this test tied to the installed SDK.
            var vowel=settings.Settings.Vowels;var modeProperty=vowel.GetType().GetProperty("Mode");modeProperty.SetValue(vowel,Enum.Parse(modeProperty.PropertyType,"EaseIn"),null);session.CommitGenerationSettings(settings);Wait(()=>session.SpeechPreview!=null,"changing vowel curve regenerates live preview");Check(previousPreview!=Odyssey.Classes.Systems.Dialogue.Serialization.PerformanceResourceSerializer.WriteAnimation(session.SpeechPreview),"vowel settings change generated preview data");Check(session.Animation.Curves.Count>50,"live preview preserves authored facial tracks");
            var timelines=(C.TimelineControl[])Field(speech,"timelines_");timelines[0].ZoomBy(2);Near(timelines[1].ViewZoom,timelines[0].ViewZoom,"phoneme zoom follows audio");Near(timelines[2].ViewOffset,timelines[0].ViewOffset,"viseme pan follows audio");
            using(var button=new WF.Button{Tag="Apply speech"})Call(speech,"Command",button,EventArgs.Empty);Check(session.Animation.Curves.Count>50,"applying speech preserves manual face curves");Wait(()=>session.SpeechPreview!=null,"applied speech refreshes its live preview");Check(session.SelectedLine.Phonemes!=null&&session.SelectedLine.Phonemes.Items.Count==3,"applying audition saves its phoneme timing with the animation");Capture(speech,Path.Combine(directory,"speech-editor.png"));
            var speechTabs=(WF.TabControl)Field(speech,"tabs_");speechTabs.SelectedIndex=2;Capture(speech,Path.Combine(directory,"speech-curves.png"));speech.Size=speech.MinimumSize;Pump(50);
            var toolbar=((WF.Control)Field(speech,"live_")).Parent;foreach(WF.Control control in toolbar.Controls)Check(toolbar.ClientRectangle.Contains(control.Bounds),"speech toolbar fits minimum window size");Capture(speech,Path.Combine(directory,"speech-editor-small.png"));
            speechTabs.SelectedIndex=1;var grid=(WF.DataGridView)Field(speech,"phones_");string beforePhones=session.Snapshot();grid.Rows.Clear();grid.Rows.Add("AA",1,2,"a");grid.Rows.Add("B",1.5,2.5,"b");Call(speech,"SavePhones",null,EventArgs.Empty);Check(session.Snapshot()==beforePhones,"overlapping phoneme timings are rejected atomically");grid.Rows[1].Cells[1].Value=2.1;Call(speech,"SavePhones",null,EventArgs.Empty);Check(session.SelectedLine.Phonemes.Items.Count==2&&session.SelectedLine.Phonemes.Items[1].Manual,"valid timing edits are saved as manual phonemes");session.Undo();Check(session.SelectedLine.Phonemes.Items.Count==3,"phoneme timing edits are undoable");
            speech.RequestPreview();speech.Hide();Pump(200);Check(session.SpeechPreview==null,"stale preview result cannot reappear after hiding editor");speech.Show(form);Wait(()=>session.SpeechPreview!=null,"reopening speech restores live audition");
            speech.Close();Check(!speech.Visible&&session.SpeechPreview==null&&form.Enabled,"closing speech preview restores main authoring without blocking window");form.Close();
        }
        using(var main=new OdysseyLipSync.Forms.MainForm()){
            main.GetType().GetField("verificationMode_",Flags).SetValue(main,true);main.Show();Pump(200);var ribbon=(WF.ToolStrip)Field(main,"toolbar_");int speechIndex=-1;for(int i=0;i<ribbon.Items.Count;i++)if((string)ribbon.Items[i].Tag=="editPhonemes")speechIndex=i;
            CheckMenus(main,directory);
            using(var about=new OdysseyLipSync.Forms.AboutForm()){
                CheckWindowIcon(main);CheckWindowIcon(about);
                string version=typeof(OdysseyLipSync.Forms.MainForm).Assembly.GetName().Version.ToString(3);
                string status=((WF.ToolStripItem)Field(main,"versions_")).Text;
                Check(about.Controls[0].Controls[2].Text.Contains("LipSync: "+version)&&status.Contains("LipSync: "+version),"About and status match assembly");
                string sdk=typeof(Odyssey.Classes.Systems.Dialogue.Animation.FacialCurve).Assembly.GetName().Version.ToString(3);
                Check(about.Controls[0].Controls[2].Text.Contains("SDK: "+sdk)&&status.Contains("SDK: "+sdk),"SDK About and status match assembly");
                Console.WriteLine("Verified About and status for LipSync "+version+", SDK "+sdk);
            }
            var area=WF.Screen.PrimaryScreen.WorkingArea;
            Console.WriteLine("Pointer display {0}, main window {1}, primary {2}, bounds {3}",WF.Screen.FromPoint(WF.Cursor.Position).DeviceName,WF.Screen.FromControl(main).DeviceName,WF.Screen.PrimaryScreen.DeviceName,main.Bounds);
            Check(main.StartPosition==WF.FormStartPosition.Manual&&WF.Screen.FromControl(main).Primary,"main window starts on the primary desktop");
            Check(main.Left==area.Left+Math.Max(0,(area.Width-main.Width)/2)&&main.Top==area.Top+Math.Max(0,(area.Height-main.Height)/2),"center within the primary working area");
            Check(speechIndex>0&&(string)ribbon.Items[speechIndex-1].Tag=="workflow:audio"&&(string)ribbon.Items[speechIndex+1].Tag=="workflow:match","Speech Editor ribbon button sits between Add Audio and Match Script");Check(ribbon.Items[speechIndex].Image!=null&&ribbon.Items[speechIndex].Text=="Speech Editor","Speech Editor has its own ribbon icon and label");
            ribbon.Items[speechIndex].PerformClick();var workflow=(C.ProductionWorkflowControl)Field(main,"production_");Check(((WF.Form)Field(workflow,"speechWindow_")).Visible,"ribbon opens the modeless Speech Editor");((WF.Form)Field(workflow,"speechWindow_")).Hide();
            CheckWriterAndPlugins(main,directory);
            Capture(main,Path.Combine(directory,"ribbon-and-animation-bar.png"));main.Size=main.MinimumSize;Pump(100);var media=((WF.Control)Field(workflow,"autoKeyButton_")).Parent;foreach(WF.Control item in media.Parent.Controls)Check(media.Parent.ClientRectangle.Contains(item.Bounds),"top media row fits the minimum window width: "+item.Bounds);foreach(WF.Control item in media.Controls)Check(item.Height==24&&media.ClientRectangle.Contains(item.Bounds),"all media controls retain their 24px height");Capture(main,Path.Combine(directory,"minimum-window.png"));main.Close();
        }
        // External acoustic processing must not block an open WinForms test window.
        CheckSpeechPlugin(directory);
        return assertions;
    }
}
