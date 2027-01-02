using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using WF=System.Windows.Forms;
using UI=OdysseyLipSync.UI;

internal static class DockingInteractionTests
{
    [DllImport("user32.dll",EntryPoint="SendMessageW")]
    private static extern IntPtr Send(IntPtr window,int message,IntPtr wparam,IntPtr lparam);
    [DllImport("user32.dll",EntryPoint="PostMessageW")]
    private static extern bool Post(IntPtr window,int message,IntPtr wparam,IntPtr lparam);
    private static readonly BindingFlags Fields=BindingFlags.Instance|BindingFlags.NonPublic;
    private static int assertions;
    private static object Field(object instance,string name){return instance.GetType().GetField(name,Fields).GetValue(instance);}
    private static void Check(bool value,string message){if(!value)throw new Exception(message);assertions++;}
    private static void PumpFor(int milliseconds)
    {
        var clock=System.Diagnostics.Stopwatch.StartNew();
        while(clock.ElapsedMilliseconds<milliseconds){WF.Application.DoEvents();System.Threading.Thread.Sleep(2);}
    }
    private static void PlaybackStripChecks(OdysseyLipSync.Controls.ProductionWorkflowControl workflow,OdysseyLipSync.Application.DocumentSession session,string directory)
    {
        var buttons=(UI.OdysseyButton[])Field(workflow,"speedButtons_");var waveform=(OdysseyLipSync.Controls.TimelineControl)Field(workflow,"waveform_");
        Check(buttons.Length==3&&buttons[0].Text=="0.5×"&&buttons[1].Text=="1×"&&buttons[2].Text=="2×","media bar offers exactly the three requested speed buttons");
        var toolbar=buttons[0].Parent;var shell=(WF.TableLayoutPanel)waveform.Parent;var directions=(WF.Button)Field(workflow,"directionsButton_");
        Check(toolbar.Name=="waveform-toolbar"&&toolbar.Parent==shell&&shell.GetRow(toolbar)==0&&toolbar.Height==UI.OdysseyThemeManager.Scale(toolbar,30)&&toolbar.Bottom<=waveform.Top&&toolbar.Left==waveform.Left&&toolbar.Width==waveform.Width,"30px waveform toolbar spans the strip directly above the waveform");
        Check(toolbar.Controls.Count==5&&toolbar.Controls[1]==directions,"Directions and speeds follow the media group");
        foreach(WF.Control control in toolbar.Controls)Check(control.Height==UI.OdysseyThemeManager.Scale(control,24)&&toolbar.ClientRectangle.Contains(control.Bounds),"toolbar buttons retain 24px height inside the 30px strip: "+control.GetType().Name+" "+control.Bounds+" / "+toolbar.ClientRectangle);
        for(int i=0;i<3;i++)Check(toolbar.Controls[i+2]==buttons[i],"speed buttons follow Directions in order");
        var media=((WF.Button)Field(workflow,"autoKeyButton_")).Parent;
        Check(media.Parent==toolbar&&toolbar.Controls[0]==media&&media.Left==toolbar.Padding.Left&&media.Right<directions.Left,"media controls and AutoKey occupy the far left toolbar group");
        foreach(WF.Control control in media.Controls)Check(control.Height==UI.OdysseyThemeManager.Scale(control,24)&&media.ClientRectangle.Contains(control.Bounds),"media controls fit the shared 24px toolbar row");
        for(int i=0;i<3;i++){
            buttons[i].PerformClick();Check(Math.Abs(session.PlaybackRate-new[]{.5,1.0,2.0}[i])<.0001,"speed button updates shared playback rate");
            for(int j=0;j<3;j++)Check(buttons[j].Primary==(i==j),"only active speed is highlighted");
        }
        session.PlaybackRate=.5;Check(buttons[0].Primary&&!buttons[2].Primary,"external playback-rate changes refresh selected speed");buttons[1].PerformClick();
        Check(waveform.PlaybackOverlay&&waveform.Controls.Count==0,"waveform draws overlays without intercepting child controls");
        session.Stop();Check(waveform.PlaybackStatusText=="Stopped"&&!session.IsPaused,"stop overlay reflects explicit transport state");
        session.Play();Check(waveform.PlaybackStatusText=="Playing","play overlay updates immediately");session.Pause();Check(waveform.PlaybackStatusText=="Paused"&&session.Position==0,"paused at the beginning remains Paused");
        session.Seek(2.5);Check(waveform.PlaybackTimeText==String.Format("{0:F2} / {1:F2} s",2.5,session.Duration),"counter shows shared position and duration");
        using(var bitmap=new Bitmap(waveform.Width,waveform.Height)){waveform.DrawToBitmap(bitmap,waveform.ClientRectangle);bitmap.Save(Path.Combine(directory,"waveform-paused-overlay.png"));}
        var cached=Field(waveform,"plot_");session.Seek(3.5);
        using(var bitmap=new Bitmap(waveform.Width,waveform.Height))waveform.DrawToBitmap(bitmap,waveform.ClientRectangle);
        Check(Object.ReferenceEquals(cached,Field(waveform,"plot_"))&&!(bool)Field(waveform,"dirtyPlot_"),"counter changes reuse the cached waveform plot");
        var bounds=waveform.GetType().GetMethod("OverlayBounds",Fields);var left=(Rectangle)bounds.Invoke(waveform,new object[]{false});var right=(Rectangle)bounds.Invoke(waveform,new object[]{true});
        Check(waveform.ClientRectangle.Contains(left)&&waveform.ClientRectangle.Contains(right)&&left.Bottom==waveform.Height&&right.Bottom==waveform.Height&&left.Right<right.Left,"status and time occupy separate lower waveform corners");
        using(var transparent=new Bitmap(waveform.Width,waveform.Height))using(var graphics=Graphics.FromImage(transparent)){
            graphics.Clear(Color.Magenta);waveform.GetType().GetMethod("DrawPlaybackOverlay",Fields).Invoke(waveform,new object[]{graphics});
            foreach(var rectangle in new[]{left,right}){int changed=0;for(int y=rectangle.Top;y<rectangle.Bottom;y++)for(int x=rectangle.Left;x<rectangle.Right;x++)if(transparent.GetPixel(x,y).ToArgb()!=Color.Magenta.ToArgb())changed++;
                Check(changed>0&&changed<rectangle.Width*rectangle.Height/2,"overlay draws text while preserving the underlying waveform pixels");
                Check(transparent.GetPixel(rectangle.Left,rectangle.Top).ToArgb()==Color.Magenta.ToArgb(),"overlay corner has no opaque background");}
        }
        int inset=UI.OdysseyThemeManager.Scale(waveform,8);
        double target=session.Duration*(right.Left+right.Width/2-inset)/(waveform.Width-2*inset);
        waveform.GetType().GetMethod("OnMouseDown",Fields).Invoke(waveform,new object[]{new WF.MouseEventArgs(WF.MouseButtons.Left,1,right.Left+right.Width/2,waveform.Height-2,0)});
        waveform.GetType().GetMethod("OnMouseUp",Fields).Invoke(waveform,new object[]{new WF.MouseEventArgs(WF.MouseButtons.Left,1,0,0,0)});
        Check(Math.Abs(session.Position-target)<.0001,"scrubbing works through the time overlay");
        session.Seek(session.Duration-.001);session.Play();System.Threading.Thread.Sleep(20);session.Tick();Check(waveform.PlaybackStatusText=="Stopped"&&session.Position==0,"natural playback completion updates overlay to Stopped");
        session.Play();session.Pause();session.Seek(2);
    }
    internal static void WaitForSections(OdysseyLipSync.Controls.FacialSetupControl setup)
    {
        var timer=(WF.Timer)Field(setup,"sectionTimer_");var clock=System.Diagnostics.Stopwatch.StartNew();
        while(timer.Enabled&&clock.ElapsedMilliseconds<3000){WF.Application.DoEvents();System.Threading.Thread.Sleep(2);}
        Check(!timer.Enabled,"section transitions finish and stop their shared timer");
    }
    private static IntPtr PointValue(Point point){return new IntPtr(unchecked((int)((uint)(ushort)point.X|((uint)(ushort)point.Y<<16))));}
    private static void Mouse(WF.Control control,int message,Point screen,int buttons)
    {Send(control.Handle,message,new IntPtr(buttons),PointValue(control.PointToClient(screen)));}
    private static WF.ToolStrip Header(UI.OdysseyDockPanel panel){return (WF.ToolStrip)Field(panel,"header_");}
    private static void CheckHeaderCommands(UI.OdysseyDockPanel panel,bool detached)
    {
        panel.GetType().GetMethod("PrepareMenu",Fields).Invoke(panel,new object[]{null,EventArgs.Empty});
        var menu=(WF.ToolStripDropDownButton)Field(panel,"menu_");
        foreach(WF.ToolStripItem item in menu.DropDownItems)
        {
            string tag=item.Tag as string;
            if(tag=="Float")Check(item.Available==!detached,"Detach is available only in the workspace");
            if(tag=="Return")Check(item.Available==detached&&item.Text=="Attach","Attach is available only in a detached window");
            Check(tag!="Maximize"&&tag!="Hide","window buttons are absent from the options menu");
        }
        Check(((WF.ToolStripItem)Field(panel,"close_")).Available==!detached,"Hide is available only in the workspace");
        Check(((WF.ToolStripItem)Field(panel,"maximize_")).Available,"maximize is a titlebar button");
    }
    private static Point TitlePoint(UI.OdysseyDockPanel panel)
    {
        var header=Header(panel);var title=(WF.ToolStripItem)Field(panel,"title_");
        return header.PointToScreen(new Point(title.Bounds.Left+Math.Min(20,title.Width/2),title.Bounds.Top+title.Height/2));
    }
    private static void StartDrag(UI.OdysseyDockPanel panel)
    {
        Point start=TitlePoint(panel);var header=Header(panel);
        Mouse(header,0x201,start,1);Mouse(header,0x200,new Point(start.X+12,start.Y+8),1);WF.Application.DoEvents();
    }
    private static void MoveDrag(UI.OdysseyDockPanel panel,Point screen)
    {Mouse(Header(panel),0x200,screen,1);WF.Application.DoEvents();}
    private static void Release(UI.OdysseyDockPanel panel,Point screen)
    {Mouse(Header(panel),0x202,screen,0);WF.Application.DoEvents();}
    private static void Escape(UI.OdysseyDockPanel panel)
    {Post(Header(panel).Handle,0x100,new IntPtr(27),IntPtr.Zero);Post(Header(panel).Handle,0x101,new IntPtr(27),IntPtr.Zero);WF.Application.DoEvents();}

    private static void CheckSplitterPreferences(string directory)
    {
        string previousPath=UI.OdysseyControlSettings.StoragePath;
        var previous=UI.OdysseyControlSettings.Current;
        string path=Path.Combine(directory,"splitter-preferences-"+Guid.NewGuid().ToString("N")+".json");
        try
        {
            UI.OdysseyControlSettings.StoragePath=path;UI.OdysseyControlSettings.Load();
            Check(UI.OdysseyControlSettings.Current.SplitterWidth==10&&UI.OdysseyControlSettings.Current.ScrollBarWidth==10,"new installations use 10px dividers and vertical scrollbars");
            foreach(var sample in new[]{new[]{1,5,10},new[]{1,16,16},new[]{2,16,10},new[]{2,5,5},new[]{3,16,16}})
            {
                File.WriteAllText(path,"{\"Version\":"+sample[0]+",\"SplitterWidth\":"+sample[1]+",\"IconWidth\":18,\"ScrollBarWidth\":18}");
                UI.OdysseyControlSettings.Load();
                var loaded=UI.OdysseyControlSettings.Current;
                Check(loaded.Version==4&&loaded.SplitterWidth==sample[2]&&loaded.IconWidth==18&&loaded.ScrollBarWidth==10,"default scrollbar width migrates to 10px while preserving divider settings: schema "+sample[0]+" width "+sample[1]);
            }
            var saved=UI.OdysseyControlSettings.Current;saved.SplitterWidth=12;UI.OdysseyControlSettings.Save(saved);
            UI.OdysseyControlSettings.Apply(new UI.OdysseyControlPreferences());UI.OdysseyControlSettings.Load();
            Check(UI.OdysseyControlSettings.Current.Version==4&&UI.OdysseyControlSettings.Current.SplitterWidth==12,"custom divider width survives saving and reopening settings");
        }
        finally
        {
            UI.OdysseyControlSettings.StoragePath=previousPath;UI.OdysseyControlSettings.Apply(previous);
            if(File.Exists(path))File.Delete(path);
        }
    }

    // Exercise the restored native layout without capturing or moving the
    // desktop pointer. Mouse dragging is supplied by the 1.3.10 implementation.
    public static int RunSplitters(string directory)
    {
        assertions=0;
        CheckSplitterPreferences(directory);
        foreach(var orientation in new[]{WF.Orientation.Vertical,WF.Orientation.Horizontal})
        foreach(bool rtl in new[]{false,true})
        using(var form=new WF.Form())using(var split=new UI.OdysseySplitContainer())
        {
            form.ShowInTaskbar=false;form.StartPosition=WF.FormStartPosition.Manual;
            form.Location=new Point(-30000,-30000);form.ClientSize=new Size(600,400);
            split.Dock=WF.DockStyle.Fill;split.Orientation=orientation;
            split.RightToLeft=rtl?WF.RightToLeft.Yes:WF.RightToLeft.No;
            form.Controls.Add(split);split.SplitterWidth=10;split.Panel1MinSize=80;split.Panel2MinSize=100;
            var first=new WF.Panel{Dock=WF.DockStyle.Fill};
            var second=new WF.Panel{Dock=WF.DockStyle.Fill};
            var nested=new UI.OdysseySplitContainer{Dock=WF.DockStyle.Fill};
            var content=new WF.Panel{Dock=WF.DockStyle.Fill};
            nested.Panel2.Controls.Add(content);second.Controls.Add(nested);
            split.Panel1.Controls.Add(first);split.Panel2.Controls.Add(second);
            form.Show();WF.Application.DoEvents();
            foreach(int distance in new[]{80,150,260,110,220})
            {
                split.SplitterDistance=distance;WF.Application.DoEvents();
                Check(split.SplitterDistance==distance,"restored divider accepts final distances in both orientations and RTL");
                Check(first.Bounds==split.Panel1.ClientRectangle&&second.Bounds==split.Panel2.ClientRectangle,"pane contents settle to native panel bounds");
                Check(nested.Bounds==second.ClientRectangle&&content.Bounds==nested.Panel2.ClientRectangle,"nested dividers and their contents reflow after resizing");
                Check(split.SplitterHitBounds==split.SplitterRectangle,"divider artwork and native input use the same rectangle");
            }
            split.Panel2Collapsed=true;WF.Application.DoEvents();
            Check(first.Bounds==split.Panel1.ClientRectangle,"panel collapse lays out remaining content");
            split.Panel2Collapsed=false;WF.Application.DoEvents();
            Check(second.Bounds==split.Panel2.ClientRectangle&&content.Visible,"restoring the panel restores nested content");
        }
        return assertions;
    }

    private static void CheckTransitionPreferences(string directory)
    {
        string previousPath=UI.OdysseyControlSettings.StoragePath;
        var previous=UI.OdysseyControlSettings.Current;
        string path=Path.Combine(directory,"transition-preferences.json");
        try
        {
            UI.OdysseyControlSettings.StoragePath=path;
            File.WriteAllText(path,"{\"Version\":4,\"IconWidth\":19}");UI.OdysseyControlSettings.Load();
            Check(UI.OdysseyControlSettings.Current.SectionTransitionMs==250&&UI.OdysseyControlSettings.Current.IconWidth==19,"older control settings retain custom dimensions and default to 250ms slides");
            using(var session=new OdysseyLipSync.Application.DocumentSession())
            using(var settings=new OdysseyLipSync.Forms.ApplicationSettingsForm(session,new OdysseyLipSync.Unreal.PreviewSettings(Path.Combine(directory,"preview-settings.json"))))
            {
                settings.ShowInTaskbar=false;settings.StartPosition=WF.FormStartPosition.Manual;settings.Location=new Point(-30000,-30000);settings.Show();settings.ShowGroup("Control Customisations");WF.Application.DoEvents();
                var fields=(Dictionary<string,WF.NumericUpDown>)Field(settings,"geometryFields_");var duration=fields["SectionTransitionMs"];
                Check(duration.Value==250&&duration.Minimum==0&&duration.Maximum==5000,"Control Customisations exposes the dropdown duration and instant option");
                duration.Value=500;Check(UI.OdysseyControlSettings.Current.SectionTransitionMs==500,"dropdown duration previews through the existing control settings flow");
                var draft=(UI.OdysseyControlPreferences)settings.GetType().GetMethod("ReadControls",Fields).Invoke(settings,null);
                Check(draft.SectionTransitionMs==500,"the Save draft contains the selected dropdown duration");
                var parent=(WF.ScrollableControl)duration.Parent;parent.ScrollControlIntoView(duration);WF.Application.DoEvents();
                using(var image=new Bitmap(settings.Width,settings.Height)){settings.DrawToBitmap(image,new Rectangle(Point.Empty,image.Size));image.Save(Path.Combine(directory,"transition-settings.png"));}
                settings.Close();Check(UI.OdysseyControlSettings.Current.SectionTransitionMs==250,"closing without Save restores the original dropdown duration");
                UI.OdysseyControlSettings.Save(draft);UI.OdysseyControlSettings.Apply(new UI.OdysseyControlPreferences());UI.OdysseyControlSettings.Load();
                Check(UI.OdysseyControlSettings.Current.SectionTransitionMs==500&&UI.OdysseyControlSettings.Current.IconWidth==19,"saved dropdown duration survives reload alongside existing customisations");
            }
            var instant=UI.OdysseyControlSettings.Current;instant.SectionTransitionMs=0;UI.OdysseyControlSettings.Save(instant);UI.OdysseyControlSettings.Load();
            Check(UI.OdysseyControlSettings.Current.SectionTransitionMs==0,"instant transitions persist without reverting to the default");
            foreach(int invalid in new[]{-1,5001})
            {
                var preferences=instant.Copy();preferences.SectionTransitionMs=invalid;bool rejected=false;
                try{UI.OdysseyControlSettings.Save(preferences);}catch(ArgumentException){rejected=true;}
                Check(rejected&&UI.OdysseyControlSettings.Current.SectionTransitionMs==0,"invalid transition duration cannot overwrite saved preferences");
            }
        }
        finally{UI.OdysseyControlSettings.StoragePath=previousPath;UI.OdysseyControlSettings.Apply(previous);}
    }
    public static int RunCharacterPanel(string directory)
    {
        assertions=0;CheckTransitionPreferences(directory);
        foreach(int dpi in new[]{96,144})foreach(bool vertical in new[]{true,false})
        using(var bitmap=new Bitmap(vertical?12:320,vertical?320:12))
        {
            bitmap.SetResolution(dpi,dpi);
            using(var graphics=Graphics.FromImage(bitmap)){graphics.Clear(Color.Transparent);UI.OdysseyLayoutArtwork.Splitter(graphics,new Rectangle(Point.Empty,bitmap.Size),vertical,"Enabled");}
            int first=320,last=-1;
            for(int along=0;along<320;along++)for(int across=0;across<12;across++)if(bitmap.GetPixel(vertical?across:along,vertical?along:across).A!=0){first=Math.Min(first,along);last=Math.Max(last,along);}
            int extent=100*dpi/96,begin=(320-extent)/2;
            Check(first>=begin&&last<begin+extent&&last-first>=extent-4,"visible splitter grip is centered and 100 logical pixels at DPI "+dpi+" vertical="+vertical);
        }
        using(var session=new OdysseyLipSync.Application.DocumentSession())
        using(var form=new WF.Form())
        using(var workflow=new OdysseyLipSync.Controls.ProductionWorkflowControl(session))
        {
            form.ShowInTaskbar=false;form.StartPosition=WF.FormStartPosition.Manual;
            form.Location=new Point(-30000,-30000);form.ClientSize=new Size(1500,900);
            var dock=(UI.OdysseyDockManager)Field(workflow,"dock_");
            dock.PersistenceEnabled=false;dock.LayoutPath=Path.Combine(directory,"fixed-workspace-layout.json");
            form.Controls.Add(workflow);form.Show();WF.Application.DoEvents();
            var selector=(WF.Control)Field(workflow,"characterPanel_");
            var character=(WF.ComboBox)Field(workflow,"character_");
            var column=(WF.Control)Field(workflow,"leftColumn_");
            var root=(WF.SplitContainer)Field(dock,"root_");
            var project=dock.Panels["project"];Check(!dock.Panels.ContainsKey("speech"),"Speech Editor launcher panel is retired");
            var inspector=dock.Panels["inspector"];var right=(WF.SplitContainer)Field(dock,"right_");
            var groups=(Dictionary<string,UI.OdysseyTabControl>)Field(dock,"groups_");
            Action checkPosition=delegate
            {
                Check(selector.Visible&&selector.Parent==column&&selector.Dock==WF.DockStyle.Top,"character selector stays fixed in the left column");
                Check(selector.Top==0&&selector.Bottom==project.Top&&column.Controls.Count==2,"selector and compact explorer are the only fixed left panels");
                var waveform=(WF.Control)Field(workflow,"waveform_");var shell=(WF.TableLayoutPanel)dock.Parent;var media=(WF.Control)Field(workflow,"autoKeyButton_");
                Check(waveform.Parent==shell&&shell.GetRow(waveform)==1&&shell.GetRow(dock)==2&&waveform.Left==dock.Left&&waveform.Width==dock.Width&&waveform.Bottom<=dock.Top,"waveform spans the workspace above every panel and character selection");
                var bottomStrip=shell.GetControlFromPosition(0,3);
                Check(shell.GetRow(media.Parent.Parent)==0&&shell.RowCount==4&&bottomStrip!=null&&bottomStrip.Name=="workspace-keyframe-bar"&&bottomStrip.Controls.Count>0&&bottomStrip.Height==UI.OdysseyThemeManager.Scale(bottomStrip,72)&&bottomStrip.Top>=dock.Bottom,"media controls occupy the top toolbar while the 72px bottom strip contains the shared keyframe bar");
                Check(selector.Width==root.Panel1.ClientSize.Width,"fixed selector tracks column width");
                Check(selector.ClientRectangle.Contains(character.Bounds),"character field fits the compact panel");
                Check(selector.Controls.Count==2&&character.Parent==selector,"selector has only its label and field");
                Check(project.Height<column.ClientSize.Height-selector.Height,"compact explorer retains space below its content");
                Check(inspector.Parent==right.Panel2&&inspector.Visible&&right.IsSplitterFixed&&right.Panel2.Width==UI.OdysseyThemeManager.Scale(dock,384),"facial controls keep their fixed width and right-side position");
            };
            checkPosition();
            Check(!dock.Panels.ContainsKey("character")&&!dock.Panels.ContainsKey("animation"),"selector and separate animation window have no docking placements");
            Check(dock.Documents.Panel2Collapsed,"main window has no bottom animation dock");
            Check(groups["Documents"].TabPages.Count==2&&(string)groups["Documents"].TabPages[0].Tag=="preview"&&(string)groups["Documents"].TabPages[1].Tag=="dialogue","preview and dialogue default to adjacent tabs in order: "+groups["Documents"].TabPages.Count+" / "+(groups["Documents"].TabPages.Count>0?groups["Documents"].TabPages[0].Tag:"empty"));
            Check(dock.BackColor==UI.OdysseyThemeManager.Palette.Panel&&root.BackColor==dock.BackColor,"shell and grips use the plain panel background");
            foreach(var fixedPanel in new[]{project,inspector})
            {
                var originalParent=fixedPanel.Parent;
                foreach(string field in new[]{"menu_","close_","maximize_"})Check(!((WF.ToolStripItem)Field(fixedPanel,field)).Available,"fixed panels have no docking or window buttons");
                dock.FloatPanel(fixedPanel.Id);dock.HidePanel(fixedPanel.Id);dock.DockWith(fixedPanel.Id,"dialogue");
                Check(fixedPanel.Parent==originalParent&&fixedPanel.Visible&&fixedPanel.Floating==null,"fixed panel cannot detach, hide or dock elsewhere");
            }
            foreach(var size in new[]{new Size(1280,720),new Size(1680,950)})
            {form.ClientSize=size;root.SplitterDistance=310;WF.Application.DoEvents();checkPosition();}
            foreach(string preset in new[]{"Screenplay Editing","Animation Authoring","Character Preview","Default"})
            {workflow.SetWorkspace(preset);WF.Application.DoEvents();Check(selector.Visible&&project.Visible,"fixed column survives preset "+preset);checkPosition();}
            Check(column.Width==UI.OdysseyThemeManager.Scale(dock,255),"workspace presets use the compact explorer width");
            var editor=(WF.Form)Field(workflow,"animationWindow_");workflow.ShowAnimation();WF.Application.DoEvents();
            Check(editor.TopLevel&&editor.Visible&&editor.Owner==form&&!editor.Modal,"animation editor is a modeless top-level owned window");
            Check(((WF.Control)Field(workflow,"animationModes_")).FindForm()==editor,"all animation tabs belong to the separate editor");
            editor.Close();WF.Application.DoEvents();Check(!editor.IsDisposed&&!editor.Visible,"closing hides reusable animation window");
            workflow.ShowAnimation();Check(editor.Visible,"ribbon command reopens the same animation editor");
            using(var bitmap=new Bitmap(editor.ClientSize.Width,editor.ClientSize.Height)){editor.DrawToBitmap(bitmap,new Rectangle(Point.Empty,bitmap.Size));bitmap.Save(Path.Combine(directory,"animation-window.png"));}editor.Hide();
            dock.PersistenceEnabled=true;dock.SaveLayout();
            var serializer=new System.Web.Script.Serialization.JavaScriptSerializer();
            var saved=serializer.Deserialize<UI.DockLayout>(File.ReadAllText(dock.LayoutPath));
            Check(saved.Version==4,"reorganized layout uses version four");
            foreach(var placement in saved.Panels)Check(placement.Id!="character"&&placement.Id!="project"&&placement.Id!="speech"&&placement.Id!="animation","fixed panels and editor are absent from saved dock placements");
            saved.Version=3;
            saved.Panels.Add(new UI.DockPlacement{Id="project",Region="Left",Floating=true,Hidden=true});
            saved.Panels.Add(new UI.DockPlacement{Id="animation",Region="Animation",Floating=true,Hidden=false});
            saved.Panels.Add(new UI.DockPlacement{Id="inspector",Region="LowerRight",Floating=true,Hidden=true});saved.RightWidth=600;
            foreach(var placement in saved.Panels)if(placement.Id=="preview"){placement.Region="Preview";placement.Floating=true;}
            File.WriteAllText(dock.LayoutPath,serializer.Serialize(saved));dock.RestoreLayout();WF.Application.DoEvents();checkPosition();
            Check(groups["Documents"].TabPages.Count==2&&dock.Panels["preview"].Floating==null,"legacy dock settings migrate to tabbed preview and dialogue");
            dock.FloatPanel("preview");Check(dock.Panels["preview"].Floating!=null,"preview remains detachable");dock.ReturnPanel("preview");
            dock.Move("preview","Animation");Check(dock.Panels["preview"].Region=="Documents"&&dock.Panels["preview"].Visible,"obsolete bottom docking target cannot hide a movable panel");
            dock.FloatPanel("dialogue");Check(dock.Panels["dialogue"].Floating!=null,"dialogue remains detachable");dock.ReturnPanel("dialogue");
            dock.PersistenceEnabled=false;workflow.SetWorkspace("Default");
            var setup=(OdysseyLipSync.Controls.FacialSetupControl)Field(workflow,"facialSetup_");
            var sections=(WF.FlowLayoutPanel)Field(setup,"sections_");var speechSections=(WF.FlowLayoutPanel)Field(setup,"speechSections_");
            var titles=new List<string>();foreach(WF.Control group in sections.Controls)foreach(WF.Control control in group.Controls)if(control is WF.Button)titles.Add(control.Text.Substring(2));
            Check(titles.Contains("Facial Articulation")&&titles.Contains("Face Expression")&&!titles.Contains("Face")&&!titles.Contains("Interpolation Settings")&&!titles.Contains("Configuration"),"facial groups are merged, renamed and cleaned up");
            Check(speechSections.Controls.Count==3&&((WF.Form)Field(workflow,"speechWindow_")).Contains(speechSections),"three speech groups live together in the Speech Editor");
            var anatomy=new[]{"Brows & Forehead","Eyes & Eyelids","Ears","Lower Face","Head Direction & Tilt","Neck Position"};
            for(int i=0;i<anatomy.Length;i++)Check(titles.IndexOf(anatomy[i])>=0&&(i==0||titles.IndexOf(anatomy[i-1])<titles.IndexOf(anatomy[i])),"merged sections follow anatomical order");
            foreach(WF.Control group in sections.Controls)foreach(WF.Control child in group.Controls)if(child is WF.Button&&child.Text.StartsWith("▾"))((WF.Button)child).PerformClick();
            WaitForSections(setup);WF.Application.DoEvents();
            int collapsedFacialHeight=inspector.Height;
            foreach(WF.Control group in sections.Controls)foreach(WF.Control child in group.Controls)if(child is WF.Button){
                var body=(WF.Control)child.Tag;
                Check(child.Height==UI.OdysseyThemeManager.Scale(child,24)&&group.Height==child.Height&&body.Top==child.Bottom,"compact section body begins below the title");
                Check(child.AccessibleName==child.Text.Substring(2)&&child.Font.Equals(UI.OdysseyThemeManager.PanelTitleFont),"section shares the panel title font and has a plain accessible name");
                using(var headerImage=new Bitmap(child.Width,child.Height)){
                    child.DrawToBitmap(headerImage,child.ClientRectangle);
                    Check(headerImage.GetPixel(1,child.Height/2).ToArgb()==UI.OdysseyThemeManager.Palette.LipSyncGreen.ToArgb(),"branded left accent on "+child.AccessibleName);
                }
            }
            using(var image=new Bitmap(inspector.Width,inspector.Height)){inspector.DrawToBitmap(image,inspector.ClientRectangle);image.Save(Path.Combine(directory,"facial-sections.png"));}
            Check(inspector.Dock==WF.DockStyle.Top&&setup.Height==setup.FacialPreferredHeight&&inspector.Height<inspector.Parent.ClientSize.Height,"collapsed facial panel shrinks to its content");
            WF.Button combinedHeader=null;foreach(WF.Control group in sections.Controls)foreach(WF.Control child in group.Controls)if(child is WF.Button&&child.Text.EndsWith("Eyes & Eyelids"))combinedHeader=(WF.Button)child;
            combinedHeader.PerformClick();WaitForSections(setup);
            Check(inspector.Height>collapsedFacialHeight&&inspector.Height<=inspector.Parent.ClientSize.Height,"expanding a merged group grows panel within the available workspace");
            combinedHeader.PerformClick();WaitForSections(setup);Check(inspector.Height==collapsedFacialHeight,"closing merged group restores compact panel height");

            var tree=(WF.TreeView)Field(workflow,"assets_");var treeHost=UI.OdysseyScrollHost.Find(tree);
            int fixedHeight=project.Height;var audioNode=tree.Nodes[0].Nodes[1];
            for(int i=0;i<30;i++)audioNode.Nodes.Add("Recording "+i);audioNode.Expand();WF.Application.DoEvents();treeHost.SyncFromContent();
            Check(project.Height==fixedHeight&&treeHost.VerticalBar.Enabled,"expanding project assets scrolls within a fixed-height explorer");
            var top=tree.TopNode;var scroll=typeof(UI.OdysseyScrollBar).GetMethod("ScrollTo",Fields);
            scroll.Invoke(treeHost.VerticalBar,new object[]{WF.ScrollEventType.ThumbTrack,12});treeHost.SyncFromContent();
            Check(tree.TopNode!=top&&treeHost.VerticalBar.Value>0,"project scrollbar moves the visible tree entries");
            using(var bitmap=new Bitmap(column.Width,column.Height)){column.DrawToBitmap(bitmap,new Rectangle(Point.Empty,bitmap.Size));bitmap.Save(Path.Combine(directory,"fixed-explorer-scroll.png"));}
            for(int cycle=0;cycle<3;cycle++)
            {
                tree.Nodes[0].Collapse(true);WF.Application.DoEvents();treeHost.SyncFromContent();
                Check(project.Height==fixedHeight-7*tree.ItemHeight,"collapsed workspace reduces explorer to one root row");
                Check(tree.TopNode==tree.Nodes[0]&&!treeHost.VerticalBar.Enabled&&tree.ClientSize.Height>=tree.ItemHeight,"collapsed workspace stays visible without empty scroll space");
                Check(column.Controls.Count==2,"collapsing explorer does not restore a speech launcher");
                if(cycle==0)using(var bitmap=new Bitmap(column.Width,column.Height)){column.DrawToBitmap(bitmap,new Rectangle(Point.Empty,bitmap.Size));bitmap.Save(Path.Combine(directory,"collapsed-workspace.png"));}
                tree.Nodes[0].Expand();WF.Application.DoEvents();treeHost.SyncFromContent();
                Check(project.Height==fixedHeight&&treeHost.VerticalBar.Enabled,"expanding workspace restores fixed scrollable explorer");
                Check(column.Controls.Count==2,"expanding explorer does not restore a speech launcher");
            }
            audioNode.Collapse();audioNode.Nodes.Clear();tree.Nodes[0].EnsureVisible();WF.Application.DoEvents();treeHost.SyncFromContent();
            Check(project.Height==fixedHeight&&!treeHost.VerticalBar.Enabled,"collapsing assets preserves explorer height and releases unneeded scrolling");
            workflow.ShowSpeech();var speechEditor=(WF.Form)Field(workflow,"speechWindow_");var speech=speechEditor;WF.Application.DoEvents();
            var speechHost=UI.OdysseyScrollHost.Find(speechSections);
            Action checkWidths=delegate{
                WF.Application.DoEvents();
                foreach(var list in new[]{speechSections,sections})
                {
                    var host=UI.OdysseyScrollHost.Find(list);host.SyncFromContent();WF.Application.DoEvents();
                    Check(host.VerticalBar.Visible&&!host.HorizontalBar.Visible&&host.ClientRectangle.Contains(host.VerticalBar.Bounds)&&host.VerticalBar.Width==UI.OdysseyThemeManager.Scale(host,10),"only the 10px vertical track is visible inside the panel: speech="+(list==speechSections)+" host="+host.ClientRectangle+" viewport="+host.ViewportBounds+" V="+host.VerticalBar.Bounds+"/"+host.VerticalBar.Visible+" H="+host.HorizontalBar.Bounds+"/"+host.HorizontalBar.Visible+" content="+list.Bounds+" client="+list.ClientSize);
                    foreach(WF.Control group in list.Controls)Check(group.Width==list.ClientSize.Width-list.Padding.Horizontal-group.Margin.Horizontal,"expander fills available content width without a spare scrollbar gutter");
                    Check(!host.HorizontalBar.Enabled,"fitted expanders never introduce horizontal scrolling");
                }
            };
            checkWidths();int compact=speech.Height;var speechButtons=new List<WF.Button>();
            foreach(WF.Control group in speechSections.Controls)foreach(WF.Control child in group.Controls)if(child is WF.Button)speechButtons.Add((WF.Button)child);
            foreach(var button in speechButtons)
                Check(button.Height==UI.OdysseyThemeManager.Scale(button,24)&&button.Font.Equals(UI.OdysseyThemeManager.PanelTitleFont)&&((WF.Control)button.Tag).Top==button.Bottom,"compact speech title and body meet at the header edge");
            using(var image=new Bitmap(speechHost.Width,speechHost.Height)){speechHost.DrawToBitmap(image,speechHost.ClientRectangle);image.Save(Path.Combine(directory,"speech-sections.png"));}
            var firstBody=(WF.Control)speechButtons[0].Tag;int bodyHeight=firstBody.Height;
            var originalPreferences=UI.OdysseyControlSettings.Current;
            try
            {
                var preferences=originalPreferences.Copy();preferences.SectionTransitionMs=500;UI.OdysseyControlSettings.Apply(preferences);
                var configuredClock=System.Diagnostics.Stopwatch.StartNew();speechButtons[0].PerformClick();WaitForSections(setup);
                Check(configuredClock.ElapsedMilliseconds>=450&&configuredClock.ElapsedMilliseconds<1000,"section expansion uses the configured 500ms duration");
                preferences.SectionTransitionMs=0;UI.OdysseyControlSettings.Apply(preferences);speechButtons[0].PerformClick();
                Check(speech.Height==compact&&!firstBody.Visible&&!((WF.Timer)Field(setup,"sectionTimer_")).Enabled,"zero duration closes immediately without an active timer");
                speechButtons[0].PerformClick();Check(speechButtons[0].Parent.Height==speechButtons[0].Height+bodyHeight&&firstBody.Visible,"zero duration opens immediately to full height");
                speechButtons[0].PerformClick();
            }
            finally{UI.OdysseyControlSettings.Apply(originalPreferences);}
            var transitionTimer=(WF.Timer)Field(setup,"sectionTimer_");int observedFrames=0;bool sawPartialFacial=false;string movingTrackError=null;
            EventHandler checkFrame=delegate{
                observedFrames++;
                foreach(WF.Control group in sections.Controls)foreach(WF.Control child in group.Controls)
                    if(child is WF.Button&&child.Text.EndsWith("Facial Articulation")){var body=(WF.Control)child.Tag;if(group.Height>child.Height&&group.Height<child.Height+body.Height)sawPartialFacial=true;}
                foreach(var list in new[]{speechSections,sections})
                {
                    var host=UI.OdysseyScrollHost.Find(list);var track=host.VerticalBar;var view=host.ViewportBounds;
                    if(track.Right!=host.ClientSize.Width||track.Left!=view.Right||view.Width!=host.ClientSize.Width-track.Width)
                        movingTrackError="track moved during transition: "+track.Bounds+" viewport="+view+" host="+host.ClientRectangle;
                    if(list.ClientSize.Width<view.Width||list.ClientSize.Height<view.Height)
                        movingTrackError="native scrollbar entered visible viewport: client="+list.ClientSize+" viewport="+view;
                }
            };
            transitionTimer.Tick+=checkFrame;
            speechButtons[0].PerformClick();PumpFor(80);
            int partialHeight=speechButtons[0].Parent.Height;
            Check(partialHeight>speechButtons[0].Height&&partialHeight<speechButtons[0].Height+bodyHeight,"speech opens through intermediate slide heights");
            Check(firstBody.Height==bodyHeight&&firstBody.Top==speechButtons[0].Height,"slide clips the full-size body without stretching child controls");
            speechButtons[0].PerformClick();
            Check(speechButtons[0].Parent.Height==partialHeight,"reversing a slide preserves its current position");WaitForSections(setup);
            Check(speech.Height==compact&&!firstBody.Visible,"reversed slide returns to the compact panel and hides its controls");
            var expansionClock=System.Diagnostics.Stopwatch.StartNew();speechButtons[0].PerformClick();WaitForSections(setup);
            Check(expansionClock.ElapsedMilliseconds>=200&&expansionClock.ElapsedMilliseconds<500,"full expansion takes approximately 0.25 seconds");
            Check(speech.Height==compact&&firstBody.Visible&&project.Height==fixedHeight,"speech expands inside its editor without resizing the explorer or editor");checkWidths();
            foreach(var button in speechButtons)if(button.Text.StartsWith("▸"))button.PerformClick();WaitForSections(setup);speechHost.SyncFromContent();
            Check(speechHost.FindForm()==speechEditor&&speechHost.VerticalBar.Enabled,"expanded speech is capped to the column with accessible overflow");checkWidths();
            using(var bitmap=new Bitmap(column.Width,column.Height)){column.DrawToBitmap(bitmap,new Rectangle(Point.Empty,bitmap.Size));bitmap.Save(Path.Combine(directory,"expanded-speech-scroll.png"));}
            foreach(var button in speechButtons)button.PerformClick();WaitForSections(setup);speechHost.SyncFromContent();
            Check(speech.Height==compact&&!speechHost.VerticalBar.Enabled,"collapsed speech releases unused scrolling within its editor");checkWidths();
            foreach(int width in new[]{240,360,280}){root.SplitterDistance=width;checkWidths();}
            WF.Control fps=(WF.Control)Field(setup,"fps_"),tolerance=(WF.Control)Field(setup,"reduction_");
            var articulationBody=fps.Parent.Parent.Parent.Parent;
            Check(articulationBody.Contains(tolerance)&&articulationBody.Contains((WF.Control)Field(setup,"transition_")),"articulation and interpolation share one expandable group");
            object jaw=null;foreach(object row in (System.Collections.IEnumerable)Field(setup,"rows_"))if(((Odyssey.Classes.Systems.Dialogue.Expressions.FacialLayerDefinition)row.GetType().GetField("Definition").GetValue(row)).Id=="Jaw_jawOpen")jaw=row;
            Check(jaw!=null,"jaw authoring row exists");
            var slider=(OdysseyLipSync.Controls.OdysseyStrengthSlider)jaw.GetType().GetField("Slider").GetValue(jaw);
            var enabled=(WF.CheckBox)jaw.GetType().GetField("Enabled").GetValue(jaw);
            var key=(WF.Button)jaw.GetType().GetField("Key").GetValue(jaw);
            Check(slider.Enabled&&enabled.Enabled&&enabled.Checked&&key.Enabled&&session.Animation==null,"empty workspace enables facial posing and keying");
            Check(((WF.Button)Field(workflow,"autoKeyButton_")).Enabled,"AutoKey is available before an animation exists");
            slider.Value=40;setup.GetType().GetMethod("PreviewLayer",Fields).Invoke(setup,new object[]{slider,EventArgs.Empty});session.NewProject();Check(session.LayerPreview==null&&slider.Value==0,"new empty workspace clears transient face pose");
            string initial=session.Snapshot();slider.Value=75;
            setup.GetType().GetMethod("PreviewLayer",Fields).Invoke(setup,new object[]{slider,EventArgs.Empty});
            Check(session.CapturePreview().Evaluate()["CTRL_expressions_jawOpen"]>.7,"empty workspace pose reaches evaluated face preview");
            Check(session.Snapshot()==initial&&!session.IsDirty,"posing alone does not create a project edit");
            setup.GetType().GetMethod("KeyLayer",Fields).Invoke(setup,new object[]{key,EventArgs.Empty});
            var clock=System.Diagnostics.Stopwatch.StartNew();while(setup.IsBusy&&clock.ElapsedMilliseconds<5000){WF.Application.DoEvents();System.Threading.Thread.Sleep(2);}WF.Application.DoEvents();
            Check(!setup.IsBusy&&session.Animation!=null&&session.Animation.Curves.Count>0,"first key creates an unsaved standalone animation");
            Check(session.SelectedLine.Text==""&&session.Audio==null&&session.CapturePreview().Evaluate()["CTRL_expressions_jawOpen"]>.7,"manual key needs no screenplay or audio and preserves pose");
            Check(workflow.CanCommand("play"),"manual animation enables main transport without audio");workflow.ExecuteCommand("play");Check(session.IsPlaying,"main transport plays silent manual animation");workflow.ExecuteCommand("pause");
            session.Undo();Check(session.Animation.Curves.Count==0,"undo removes manual key");session.Undo();Check(session.Animation==null,"undo restores empty workspace");
            session.AutoKey=true;session.Seek(2);slider.Value=80;
            setup.GetType().GetMethod("PreviewLayer",Fields).Invoke(setup,new object[]{slider,EventArgs.Empty});
            setup.GetType().GetMethod("CommitLayer",Fields).Invoke(setup,new object[]{slider,EventArgs.Empty});
            Check(session.Animation!=null&&session.Animation.Curves.Count>0,"AutoKey starts animation from empty workspace");
            string path=Path.Combine(directory,"manual-animation.json");session.Save(path);session.Open(path);session.SelectLine(0);session.Seek(2);
            Check(session.CapturePreview().Evaluate()["CTRL_expressions_jawOpen"]>.7,"standalone manual animation saves and reloads its keys");
            PlaybackStripChecks(workflow,session,directory);
            dock.ShowPanel("preview");WF.Application.DoEvents();
            foreach(WF.Control group in sections.Controls)foreach(WF.Control control in group.Controls)if(control is WF.Button&&control.Text.EndsWith("Facial Articulation"))((WF.Button)control).PerformClick();
            WaitForSections(setup);Check(sawPartialFacial,"facial sections render intermediate slide heights");Check(fps.Visible&&tolerance.Visible,"one articulation expander reveals both generation and interpolation settings");
            transitionTimer.Tick-=checkFrame;
            Check(observedFrames>=10&&movingTrackError==null,"every animation frame keeps native bars cropped and custom tracks pinned: "+movingTrackError);
            checkWidths();
            foreach(var list in new[]{speechSections,sections})foreach(WF.Control group in list.Controls)foreach(WF.Control child in group.Controls)
                if(child is WF.Panel)Check(child.Width<=group.ClientSize.Width,"section body fits its group: body="+child.Bounds+" group="+group.ClientRectangle);
            var lead=(WF.Control)Field(setup,"lead_");var transitionEditor=Field(setup,"transition_");var mode=(WF.Control)Field(transitionEditor,"mode_");
            var fpsBounds=new Rectangle(fps.PointToScreen(Point.Empty),fps.Size);var leadBounds=new Rectangle(lead.PointToScreen(Point.Empty),lead.Size);
            Check(fpsBounds.Top==leadBounds.Top&&fpsBounds.Right<leadBounds.Left,"FPS and speech lead fields sit side by side on one row");
            Check(lead.Parent.Parent.ClientRectangle.Contains(lead.Parent.Bounds)&&lead.Parent.ClientRectangle.Contains(lead.Bounds),"speech lead field fits the fixed width without clipping");
            Check(mode.PointToScreen(Point.Empty).Y-fpsBounds.Bottom<=UI.OdysseyThemeManager.Scale(setup,32),"interpolation follows the first row without the former blank gap");
            Check(!UI.OdysseyScrollHost.Find(sections).HorizontalBar.Enabled,"fixed facial panel needs no horizontal scrolling");
            Check(mode.Left>100&&mode.Right<=mode.Parent.Width,"interpolation label and selector share one line");
            var numbers=new List<WF.Control>((WF.NumericUpDown[])Field(transitionEditor,"handles_"));
            foreach(string field in new[]{"fps_","lead_","reduction_"})numbers.Add((WF.Control)Field(setup,field));
            foreach(var number in numbers)
            {
                var field=number.AccessibleName;
                Check(number.Parent.ClientRectangle.Contains(number.Bounds),"numeric row contains the entire field and bottom border: "+field);
                Check(number.Height>=UI.OdysseyThemeManager.Scale(number,UI.OdysseyControlSettings.Current.FieldHeight),"numeric field retains the configured height: "+field);
            }
            foreach(WF.Control number in (WF.NumericUpDown[])Field(setup,"directionTimes_"))
                Check(number.Parent.ClientRectangle.Contains(number.Bounds),"direction timing row includes its numeric bottom border");
            using(var bitmap=new Bitmap(setup.Width,setup.Height)){setup.DrawToBitmap(bitmap,new Rectangle(Point.Empty,bitmap.Size));bitmap.Save(Path.Combine(directory,"facial-articulation.png"));}
            using(var bitmap=new Bitmap(workflow.Width,workflow.Height)){workflow.DrawToBitmap(bitmap,new Rectangle(Point.Empty,bitmap.Size));bitmap.Save(Path.Combine(directory,"fixed-workspace.png"));}
            // WM_PRINT can paint clipped native children over sibling custom bars.
            // Capture the visible composite as well to inspect the actual tracks.
            var originalLocation=form.Location;
            try
            {
                form.Location=new Point(20,20);form.TopMost=true;form.Refresh();WF.Application.DoEvents();
                PumpFor(100);
                var geometry=new System.Text.StringBuilder();
                for(WF.Control current=articulationBody;current!=null;current=current.Parent)
                    geometry.AppendLine(current.GetType().Name+" bounds="+current.Bounds+" client="+current.ClientRectangle+" display="+(current is WF.ScrollableControl?((WF.ScrollableControl)current).DisplayRectangle.ToString():""));
                geometry.AppendLine("track="+UI.OdysseyScrollHost.Find(sections).VerticalBar.Bounds+" viewport="+UI.OdysseyScrollHost.Find(sections).ViewportBounds);
                File.WriteAllText(Path.Combine(directory,"section-geometry.txt"),geometry.ToString());
                using(var bitmap=new Bitmap(workflow.Width,workflow.Height))using(var graphics=Graphics.FromImage(bitmap))
                {graphics.CopyFromScreen(workflow.PointToScreen(Point.Empty),Point.Empty,bitmap.Size);bitmap.Save(Path.Combine(directory,"fixed-workspace-live.png"));}
                var frames=new List<Bitmap>();var frameTimes=new List<long>();var captureClock=System.Diagnostics.Stopwatch.StartNew();
                EventHandler capture=delegate{
                    checkFrame(null,EventArgs.Empty);
                    var bitmap=new Bitmap(speechHost.Width+setup.Width,Math.Max(speechHost.Height,setup.Height));
                    using(var graphics=Graphics.FromImage(bitmap))
                    {
                        graphics.Clear(Color.White);
                        graphics.CopyFromScreen(speechHost.PointToScreen(Point.Empty),Point.Empty,speechHost.Size);
                        graphics.CopyFromScreen(setup.PointToScreen(Point.Empty),new Point(speechHost.Width,0),setup.Size);
                    }
                    frames.Add(bitmap);frameTimes.Add(captureClock.ElapsedMilliseconds);
                };
                WF.Button articulationHeader=null;
                foreach(WF.Control child in articulationBody.Parent.Controls)if(child is WF.Button)articulationHeader=(WF.Button)child;
                transitionTimer.Tick+=capture;
                try
                {
                    speechButtons[0].PerformClick();articulationHeader.PerformClick();WaitForSections(setup);PumpFor(50);
                    speechButtons[0].PerformClick();articulationHeader.PerformClick();WaitForSections(setup);PumpFor(50);
                }
                finally{transitionTimer.Tick-=capture;}
                Directory.CreateDirectory(Path.Combine(directory,"slide-frames"));
                for(int index=0;index<frames.Count;index++)using(var bitmap=frames[index])bitmap.Save(Path.Combine(directory,"slide-frames",index.ToString("D3")+"-"+frameTimes[index]+"ms.png"));
                Check(frames.Count>=4&&movingTrackError==null,"live slide frames preserve scrollbar geometry: "+movingTrackError);
                foreach(var list in new[]{sections,speechSections})
                {
                    if(list==speechSections){speechEditor.Location=new Point(30,30);speechEditor.TopMost=true;speechEditor.Show();speechEditor.Activate();PumpFor(150);}
                    foreach(WF.Control group in list.Controls)foreach(WF.Control child in group.Controls)
                        if(child is WF.Button&&child.Text.StartsWith("▸"))((WF.Button)child).PerformClick();
                    WaitForSections(setup);var host=UI.OdysseyScrollHost.Find(list);host.SyncFromContent();form.Refresh();WF.Application.DoEvents();
                    int maximum=host.VerticalBar.ReachableMaximum;
                    Check(maximum>0,"expanded facial/speech panel overflows for live scrolling verification");
                    assertions+=ScrollbarMetricsTests.VerifyScrollingPaint(host,list,
                        new[]{maximum/8,maximum/2,maximum-3,maximum/3,maximum/10,maximum*3/4,0},directory,list==sections?"facial":"speech");
                }
            }
            finally{speechEditor.TopMost=false;speechEditor.Hide();form.TopMost=false;form.Location=originalLocation;}
            speechEditor.Show();WF.Application.DoEvents();speechButtons[0].PerformClick();var sectionTimer=(WF.Timer)Field(setup,"sectionTimer_");
            Check(sectionTimer.Enabled,"an active transition exists before teardown");setup.Dispose();
            Check(!sectionTimer.Enabled,"disposing the facial control stops transitions including detached speech groups");
        }
        return assertions;
    }
    public static int Run(string directory)
    {
        assertions=0;var previous=UI.OdysseyControlSettings.Current;
        try
        {
            UI.OdysseyControlSettings.Apply(new UI.OdysseyControlPreferences());
            using(var form=new WF.Form())using(var dock=new UI.OdysseyDockManager(new UI.OdysseyPanel(),new UI.OdysseyPanel()))
            {
                form.ShowInTaskbar=false;form.StartPosition=WF.FormStartPosition.Manual;form.Location=new Point(-30000,-30000);form.ClientSize=new Size(1400,800);
                dock.PersistenceEnabled=false;dock.Dock=WF.DockStyle.Fill;form.Controls.Add(dock);
                var project=dock.AddPanel("project","Project",new UI.OdysseyPanel(),"Left");
                var preview=dock.AddPanel("preview","Preview",new UI.OdysseyPanel(),"Right");
                var inspector=dock.AddPanel("inspector","Inspector",new UI.OdysseyPanel(),"LowerRight");
                dock.AddPanel("dialogue","Dialogue",new UI.OdysseyPanel(),"Documents");dock.AddPanel("animation","Animation",new UI.OdysseyPanel(),"Animation");
                form.Show();WF.Application.DoEvents();dock.SetLayout("Default");
                var header=Header(project);var menu=(WF.ToolStripDropDownButton)Field(project,"menu_");
                Check(!menu.AutoToolTip&&String.IsNullOrEmpty(menu.ToolTipText),"panel options has no automatic tooltip");
                Check(Send(header.Handle,0x21,form.Handle,new IntPtr((0x201<<16)|1)).ToInt32()==1,"inactive header activates without consuming the first mouse click");
                Point menuPoint=header.PointToScreen(new Point(menu.Bounds.Left+menu.Width/2,menu.Bounds.Top+menu.Height/2));
                Mouse(header,0x201,menuPoint,1);Mouse(header,0x202,menuPoint,0);WF.Application.DoEvents();
                Check(menu.DropDown.Visible,"the first native mouse click opens panel options");menu.HideDropDown();
                CheckHeaderCommands(project,false);
                var split=(UI.OdysseySplitContainer)Field(dock,"root_");
                Check(split.SplitterWidth==UI.OdysseyThemeManager.Scale(split,10)&&split.SplitterHitBounds==split.SplitterRectangle,"10px divider drawing and interaction use the native splitter rectangle");

                var compact=new UI.OdysseyControlPreferences{IconWidth=12,IconHeight=16,TitleHeight=24,HeaderPadding=0,HeaderMargin=1,HeaderInset=2,HeaderButtonPadding=1};
                UI.OdysseyControlSettings.Apply(compact);WF.Application.DoEvents();
                Check(header.ImageScalingSize==new Size(UI.OdysseyThemeManager.Scale(header,12),UI.OdysseyThemeManager.Scale(header,16)),"header honors small nonsquare icon dimensions");
                Check(header.Height==UI.OdysseyThemeManager.Scale(header,26)&&menu.Size==new Size(UI.OdysseyThemeManager.Scale(header,14),UI.OdysseyThemeManager.Scale(header,18)),"compact header and button padding replace fixed minimums");
                Check(project.Padding.Top==UI.OdysseyThemeManager.Scale(project,2)&&((WF.Control)Field(project,"headerGap_")).Height==UI.OdysseyThemeManager.Scale(project,2),"header inset controls both shell gaps");
                compact.ShowPanelMenus=false;compact.ShowPanelCloseButtons=false;UI.OdysseyControlSettings.Apply(compact);
                Check(!menu.Available&&!((WF.ToolStripItem)Field(project,"close_")).Available&&dock.DockingEnabled,"header visibility settings apply while docking remains enabled");
                UI.OdysseyControlSettings.Apply(new UI.OdysseyControlPreferences());WF.Application.DoEvents();

                var content=project.Content;var originalGroup=project.Parent.Parent;int originalIndex=((WF.TabControl)originalGroup).TabPages.IndexOf((WF.TabPage)project.Parent);
                StartDrag(project);
                Check(dock.IsDragging&&project.Floating!=null,"native title movement detaches before mouse release");
                var floating=project.Floating;
                CheckHeaderCommands(project,true);
                Check(floating.FormBorderStyle==WF.FormBorderStyle.None&&Math.Abs(floating.Opacity-.5)<.001,"dragging uses a borderless half-opacity editor");
                Point outside=new Point(form.Left+form.Width+100,form.Top+80);MoveDrag(project,outside);
                Check(dock.DockPreviewTarget==null&&floating.Left>form.Left+form.Width-200,"the actual floating editor follows a drag outside the workspace");
                Escape(project);
                Check(!dock.IsDragging&&project.Floating==null&&floating.IsDisposed&&Object.ReferenceEquals(project.Parent.Parent,originalGroup),"Escape restores the original dock group and closes the drag window");
                CheckHeaderCommands(project,false);
                Check(((WF.TabControl)originalGroup).TabPages.IndexOf((WF.TabPage)project.Parent)==originalIndex&&Object.ReferenceEquals(content,project.Content)&&!content.IsDisposed,"cancel retains tab order and editor instance");

                StartDrag(project);Rectangle workspace=dock.RectangleToScreen(dock.ClientRectangle);Point bottom=new Point(workspace.Left+workspace.Width/2,workspace.Bottom-4);
                MoveDrag(project,bottom);
                Check(dock.DockPreviewTarget=="Animation"&&!dock.DockPreviewBounds.IsEmpty&&((WF.Form)Field(dock,"dragPreview_")).Visible,"workspace docking edge displays its prospective destination");
                Release(project,bottom);
                Check(!dock.IsDragging&&project.Floating==null&&project.Region=="Animation"&&dock.DockPreviewBounds.IsEmpty,"release docks at the highlighted edge and clears the preview");dock.ReturnPanel("project");

                dock.FloatPanel("preview");WF.Application.DoEvents();var standalone=preview.Floating;Rectangle hiddenBounds=standalone.Bounds;
                // Windows relocates restored windows that are outside every
                // monitor. Exercise this transition using a real working area.
                Rectangle working=WF.Screen.PrimaryScreen.WorkingArea;
                standalone.Bounds=new Rectangle(working.Left+20,working.Top+20,Math.Min(760,working.Width-40),Math.Min(560,working.Height-40));WF.Application.DoEvents();Rectangle restoredBounds=standalone.Bounds;
                Mouse(Header(preview),0x203,TitlePoint(preview),1);WF.Application.DoEvents();
                Check(standalone.WindowState==WF.FormWindowState.Maximized,"detached title double-click maximizes");
                Mouse(Header(preview),0x203,TitlePoint(preview),1);WF.Application.DoEvents();
                Check(standalone.WindowState==WF.FormWindowState.Normal&&standalone.Bounds==restoredBounds,"detached title double-click restores exact bounds");
                standalone.WindowState=WF.FormWindowState.Maximized;WF.Application.DoEvents();
                ((WF.ToolStripButton)Field(preview,"maximize_")).PerformClick();WF.Application.DoEvents();
                Check(standalone.WindowState==WF.FormWindowState.Normal,"restore button uses actual window state after external maximize");
                standalone.WindowState=WF.FormWindowState.Maximized;WF.Application.DoEvents();
                StartDrag(preview);Check(dock.IsDragging&&standalone.WindowState==WF.FormWindowState.Normal,"dragging a maximized detached editor restores it for movement");Escape(preview);
                Check(preview.Floating==standalone&&standalone.WindowState==WF.FormWindowState.Maximized&&standalone.RestoreBounds==restoredBounds,"Escape retains the maximized window's original restore bounds");
                standalone.WindowState=WF.FormWindowState.Normal;WF.Application.DoEvents();Check(standalone.Bounds==restoredBounds,"unmaximizing after cancelled drag restores the original size and position: actual="+standalone.Bounds+", original="+restoredBounds+", restore="+standalone.RestoreBounds);
                standalone.WindowState=WF.FormWindowState.Maximized;WF.Application.DoEvents();standalone.WindowState=WF.FormWindowState.Normal;WF.Application.DoEvents();
                Check(standalone.Bounds==restoredBounds,"repeated maximize and restore preserves borderless outer bounds");
                standalone.WindowState=WF.FormWindowState.Minimized;WF.Application.DoEvents();standalone.WindowState=WF.FormWindowState.Normal;WF.Application.DoEvents();
                Check(standalone.Bounds==restoredBounds,"minimize and restore preserves borderless outer bounds");standalone.Bounds=hiddenBounds;
                Check(standalone.ClientSize==standalone.Size,"borderless restore does not reserve an invisible native frame");
                dock.DockWith("inspector","preview");WF.Application.DoEvents();var shared=preview.Floating;Rectangle originalBounds=shared.Bounds;
                Check(shared.FormBorderStyle==WF.FormBorderStyle.None&&((WF.TabControl)shared.Controls[0]).TabCount==2,"detached panels retain a shared borderless tab group");
                var corner=shared.PointToScreen(new Point(shared.ClientSize.Width-2,shared.ClientSize.Height-2));
                Check(Send(shared.Handle,0x84,IntPtr.Zero,PointValue(corner)).ToInt32()==17,"borderless window exposes native bottom-right resizing");
                StartDrag(inspector);Check(inspector.Floating!=shared&&preview.Floating==shared,"dragging one shared tab detaches only that editor");Escape(inspector);
                Check(inspector.Floating==shared&&preview.Floating==shared&&shared.Bounds==originalBounds&&Math.Abs(shared.Opacity-1)<.001,"cancel rejoins the original shared window and restores its bounds and opacity");
                dock.ShowPanel("project");StartDrag(project);Point sharedCenter=shared.PointToScreen(new Point(shared.ClientSize.Width/2,shared.ClientSize.Height/2));MoveDrag(project,sharedCenter);
                Check(dock.DockPreviewTarget!=null&&dock.DockPreviewTarget.StartsWith("floating:"),"drag recognizes an existing detached group");Release(project,sharedCenter);
                Check(project.Floating==shared&&((WF.TabControl)shared.Controls[0]).TabCount==3,"release joins the highlighted detached group");
                dock.LayoutPath=Path.Combine(directory,"docking-interaction-layout.json");dock.PersistenceEnabled=true;dock.SaveLayout();dock.ReturnFloatingWindow(shared);dock.RestoreLayout();WF.Application.DoEvents();
                shared=project.Floating;
                Check(shared!=null&&preview.Floating==shared&&inspector.Floating==shared&&shared.FormBorderStyle==WF.FormBorderStyle.None,"saved drag-created floating group restores with custom chrome");
                shared.Close();WF.Application.DoEvents();WF.Application.DoEvents();
                Check(project.Floating==null&&preview.Floating==null&&inspector.Floating==null,"closing a shared floating window returns all its editors");

                dock.FloatPanel("preview");dock.FloatPanel("inspector");WF.Application.DoEvents();var older=preview.Floating;var newer=inspector.Floating;
                newer.Bounds=older.Bounds;older.BringToFront();older.Activate();WF.Application.DoEvents();
                var groupIds=(Dictionary<WF.Form,string>)Field(dock,"floatingIds_");Point overlap=older.PointToScreen(new Point(older.ClientSize.Width/2,older.ClientSize.Height/2));
                StartDrag(project);MoveDrag(project,overlap);
                Check(dock.DockPreviewTarget=="floating:"+groupIds[older],"overlapping detached groups target the activated older window in front");Release(project,overlap);
                Check(project.Floating==older,"drop joins the visible front group rather than the newer group behind it");dock.ReturnPanel("project");
                newer.BringToFront();newer.Activate();WF.Application.DoEvents();StartDrag(project);MoveDrag(project,overlap);
                Check(dock.DockPreviewTarget=="floating:"+groupIds[newer],"changing native window order changes the highlighted group");Escape(project);
                dock.ReturnFloatingWindow(older);dock.ReturnFloatingWindow(newer);
                dock.PersistenceEnabled=false;
            }
        }
        finally{UI.OdysseyControlSettings.Apply(previous);}
        return assertions;
    }
}
