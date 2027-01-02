// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using WF=System.Windows.Forms;
using UI=OdysseyLipSync.UI;

internal static class SettingsAppearanceTests
{
    public sealed class InspectorSample
    {
        public InspectorSample(){Caption="Sample";Weight=.5;Enabled=true;Labels=new List<string>{"Entry"};}
        [Category("Sizing")]public string Caption{get;set;}
        [Category("Sizing")]public double Weight{get;set;}
        [Category("Sizing")]public bool Enabled{get;set;}
        [Category("Sizing")]public WF.DockStyle Placement{get;set;}
        [Category("Sizing")]public List<string> Labels{get;set;}
    }
    static int assertions;
    const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    [DllImport("user32.dll",CharSet=CharSet.Unicode)]static extern IntPtr SendMessage(IntPtr window,int message,IntPtr wParam,IntPtr lParam);
    [StructLayout(LayoutKind.Sequential)]struct NativeRect{public int Left,Top,Right,Bottom;}
    [StructLayout(LayoutKind.Sequential)]struct NativeScrollbar{public int Size;public NativeRect Bounds;public int LineButton,ThumbTop,ThumbBottom,Reserved;[MarshalAs(UnmanagedType.ByValArray,SizeConst=6)]public int[] States;}
    [DllImport("user32.dll")]static extern bool GetScrollBarInfo(IntPtr window,int objectId,ref NativeScrollbar info);
    static object Field(object value,string name){return value.GetType().GetField(name,Private).GetValue(value);}
    static object Invoke(object value,string name,params object[] arguments){return value.GetType().GetMethod(name,Private).Invoke(value,arguments);}
    static void Check(bool value,string message){++assertions;if(!value)throw new Exception(message);}
    static void SamePalette(UI.OdysseyThemeDefinition expected,string message)
    {
        var actual=UI.OdysseyThemeManager.CaptureTheme();Check(actual.Name==expected.Name&&actual.BasePreset==expected.BasePreset,message+" identity");
        Check(actual.Colors.Count==expected.Colors.Count,message+" complete role count");
        foreach(var color in expected.Colors)Check(actual.Colors[color.Key]==color.Value,message+" "+color.Key);
    }
    static void SameControls(UI.OdysseyControlPreferences expected,string message)
    {
        var actual=UI.OdysseyControlSettings.Current;
        foreach(var property in typeof(UI.OdysseyControlPreferences).GetProperties())Check(object.Equals(property.GetValue(actual,null),property.GetValue(expected,null)),message+" "+property.Name);
    }
    static void Show(WF.Form form)
    {
        form.ShowInTaskbar=false;form.StartPosition=WF.FormStartPosition.Manual;form.Location=new Point(-30000,-30000);form.Show();WF.Application.DoEvents();
    }
    static void Capture(WF.Form form,string path)
    {
        WF.Application.DoEvents();using(var image=new Bitmap(form.Width,form.Height)){form.DrawToBitmap(image,new Rectangle(Point.Empty,image.Size));image.Save(path);}
        // WM_PRINT traverses native child nonclient areas even when an HWND
        // viewport clips them on screen. Keep a real composite for review too.
        var location=form.Location;bool topMost=form.TopMost;
        try{form.Location=new Point(20,20);form.TopMost=true;form.Activate();form.Refresh();WF.Application.DoEvents();System.Threading.Thread.Sleep(80);using(var image=new Bitmap(form.Width,form.Height))using(var graphics=Graphics.FromImage(image)){graphics.CopyFromScreen(form.Location,Point.Empty,image.Size);image.Save(Path.Combine(Path.GetDirectoryName(path),Path.GetFileNameWithoutExtension(path)+"-live.png"));}}
        finally{form.TopMost=topMost;form.Location=location;WF.Application.DoEvents();}
    }
    static void CheckPageScroll(OdysseyLipSync.Forms.ApplicationSettingsForm settings,string name)
    {
        settings.ShowGroup(name);WF.Application.DoEvents();var pages=(Dictionary<string,WF.Control>)Field(settings,"pages_");var host=pages[name] as UI.OdysseyScrollHost;
        Check(host!=null,"long settings page owns a custom scrollbar host: "+name);host.SyncFromContent();
        if(name=="Control Customisations"){
            var pane=(WF.Control)Field(settings,"controlPreview_");
            Check(host.Bottom<=pane.Top&&pane.Bottom==pane.Parent.ClientSize.Height,"the preview and the scrollable area are separate on first display");
        }
        Check(host.VerticalBar.Visible&&host.ClientRectangle.Contains(host.VerticalBar.Bounds)&&host.VerticalBar.Width==UI.OdysseyThemeManager.Scale(settings,UI.OdysseyControlSettings.Current.ScrollBarWidth),"settings page exposes its correctly sized custom vertical peer: "+name);
        var native=new NativeScrollbar{Size=Marshal.SizeOf(typeof(NativeScrollbar)),States=new int[6]};Check(GetScrollBarInfo(host.Content.Handle,-5,ref native),"settings native scroll model is available: "+name);
        var nativeBounds=Rectangle.FromLTRB(native.Bounds.Left,native.Bounds.Top,native.Bounds.Right,native.Bounds.Bottom);var visible=host.RectangleToScreen(host.ViewportBounds);
        Check(!visible.IntersectsWith(nativeBounds),"settings viewport excludes the native scrollbar pixels: "+name);
        var arrow=UI.OdysseyScrollbarArtwork.Geometry(host.VerticalBar).LastArrow;var point=new Point(arrow.Left+arrow.Width/2,arrow.Top+arrow.Height/2);var packed=new IntPtr((point.Y<<16)|(point.X&65535));int before=host.VerticalBar.Value;
        SendMessage(host.VerticalBar.Handle,0x201,new IntPtr(1),packed);SendMessage(host.VerticalBar.Handle,0x202,IntPtr.Zero,packed);WF.Application.DoEvents();host.SyncFromContent();
        Check(host.VerticalBar.Value>before&&((WF.ScrollableControl)host.Content).AutoScrollPosition.Y<0,"custom settings scrollbar moves the actual page: "+name+" before "+before+" after "+host.VerticalBar.Value+" max "+host.VerticalBar.ReachableMaximum+" pos "+((WF.ScrollableControl)host.Content).AutoScrollPosition+" display "+host.Content.DisplayRectangle+" client "+host.Content.ClientSize);
        int destination=host.VerticalBar.ReachableMaximum/2;
        typeof(UI.OdysseyScrollBar).GetMethod("ScrollTo",Private).Invoke(host.VerticalBar,new object[]{WF.ScrollEventType.ThumbTrack,destination});host.SyncFromContent();
        Check(host.VerticalBar.Value==destination&&((WF.ScrollableControl)host.Content).AutoScrollPosition.Y==-destination,"dragging the settings thumb moves the page before release: "+name);
        ((WF.ScrollableControl)host.Content).AutoScrollPosition=Point.Empty;host.SyncFromContent();
    }
    static void CheckSelectedLabel(WF.ListBox sidebar)
    {
        var bounds=sidebar.GetItemRectangle(sidebar.SelectedIndex);bounds.X+=30;bounds.Width-=34;int foreground=UI.OdysseyThemeManager.Palette.BrandWhite.ToArgb()&0xffffff,matches=0;
        using(var image=new Bitmap(sidebar.Width,sidebar.Height)){sidebar.DrawToBitmap(image,new Rectangle(Point.Empty,image.Size));for(int y=Math.Max(0,bounds.Top);y<Math.Min(image.Height,bounds.Bottom);y++)for(int x=Math.Max(0,bounds.Left);x<Math.Min(image.Width,bounds.Right);x++)if((image.GetPixel(x,y).ToArgb()&0xffffff)==foreground)matches++;}
        Check(matches>10,"selected settings label remains visible on the supplied navy row");
    }
    static void MeasureControlEdits(string directory,OdysseyLipSync.Forms.ApplicationSettingsForm settings)
    {
        settings.ShowGroup("Control Customisations");WF.Application.DoEvents();
        using(var other=new WF.Form())
        {
            var button=new UI.OdysseyButton();
            other.Controls.Add(button);UI.OdysseyThemeManager.Apply(other);Show(other);
            int layouts=0,changes=0;
            other.Layout+=delegate{layouts++;};
            EventHandler changed=delegate{changes++;};
            var fields=(Dictionary<string,WF.NumericUpDown>)Field(settings,"geometryFields_");
            var height=fields["ButtonHeight"];decimal saved=height.Value;
            UI.OdysseyControlSettings.Changed+=changed;
            var clock=System.Diagnostics.Stopwatch.StartNew();
            try{
                for(int i=0;i<20;++i){height.Value=saved+1+i%6;WF.Application.DoEvents();}
                clock.Stop();
                File.WriteAllText(Path.Combine(directory,"control-edits.txt"),string.Format(
                    "20 button height edits {0:F1} ms, {1} global notifications, {2} other window layouts",clock.Elapsed.TotalMilliseconds,changes,layouts));
                Check(changes==0&&layouts==0,"control edits skip global notifications and unrelated layouts");
                Check(button.Height==UI.OdysseyThemeManager.Scale(other,(int)saved),"another window keeps its button height");
                var preview=(WF.Control)Field(settings,"controlPreview_");
                var sample=(WF.Button)Field(preview,"action_");
                var draft=(UI.OdysseyControlPreferences)Field(preview,"draft_");
                Check(sample.Visible&&sample.Height==UI.OdysseyThemeManager.Scale(settings,draft.ButtonHeight)&&draft.ButtonHeight<height.Value,
                    "sample uses a scaled button height");
            }finally{UI.OdysseyControlSettings.Changed-=changed;height.Value=saved;}
        }
    }
    static void MeasurePages(string directory,OdysseyLipSync.Application.DocumentSession session,OdysseyLipSync.Unreal.PreviewSettings preview)
    {
        var clock=System.Diagnostics.Stopwatch.StartNew();
        using(var settings=new OdysseyLipSync.Forms.ApplicationSettingsForm(session,preview))
        {
            var timings=new List<string>();
            timings.Add("Construct ms "+clock.Elapsed.TotalMilliseconds.ToString("F1"));
            Show(settings);
            timings.Add("Open through first display ms "+clock.Elapsed.TotalMilliseconds.ToString("F1"));
            Check(Field(settings,"bindings_")==null&&!((WF.Timer)Field(settings,"pluginProbe_")).Enabled,
                "the initial palette defers rig binding and plugin checks");
            var sidebar=(WF.ListBox)Field(settings,"groups_");
            var sections=(HashSet<string>)Field(settings,"sections_");
            var pages=new List<string>();
            foreach(string page in sidebar.Items)if(!sections.Contains(page))pages.Add(page);
            for(int pass=0;pass<4;pass++)
            {
                var total=System.Diagnostics.Stopwatch.StartNew();
                foreach(string page in pages)
                {
                    clock.Restart();
                    settings.ShowGroup(page);
                    WF.Application.DoEvents();
                    timings.Add(pass+" "+page+" ms "+clock.Elapsed.TotalMilliseconds.ToString("F1"));
                }
                timings.Add("Visit all "+pages.Count+" pages pass "+pass+" ms "+total.Elapsed.TotalMilliseconds.ToString("F1"));
            }
            File.WriteAllLines(Path.Combine(directory,"settings-timings.txt"),timings.ToArray());
            foreach(string prefix in new[]{"settings-","minimum-"})
            {
              if(prefix=="minimum-")settings.Size=settings.MinimumSize;
              foreach(string page in pages)
              {
                settings.ShowGroup(page);WF.Application.DoEvents();
                var views=(Dictionary<string,WF.Control>)Field(settings,"pages_");
                var view=views[((Dictionary<string,string>)Field(settings,"navigation_"))[page]];
                Check(view.Visible&&view.Parent.ClientRectangle.Contains(view.Bounds),"page fits "+prefix+page);
                var scroll=view as UI.OdysseyScrollHost;
                if(scroll!=null){
                    var table=(WF.TableLayoutPanel)scroll.Content;
                    Check(!table.HorizontalScroll.Visible,"no sideways scrolling on "+prefix+page);
                    if(page=="Theme and Colour Palette"){
                        var fields=(Dictionary<string,WF.TextBox>)Field(settings,"colorFields_");
                        var left=fields["Accent"];var right=fields["ActiveText"];
                        Check(left.Top==right.Top&&left.Right<right.Left&&right.Right<=table.ClientSize.Width,
                            "paired palette editors fit side by side at "+settings.Size);
                    }
                }
                if(page=="RigLogic Bindings"){
                    var grid=(WF.DataGridView)Field(settings,"bindings_");
                    Check(grid.Columns.Count==7&&grid.GetColumnDisplayRectangle(6,false).Right<=grid.ClientSize.Width,
                        "rightmost binding column fits at "+settings.Size);
                }
                using(var image=new Bitmap(settings.Width,settings.Height)){
                    settings.DrawToBitmap(image,new Rectangle(Point.Empty,image.Size));
                    image.Save(Path.Combine(directory,prefix+page+".png"));
                }
              }
            }
            MeasureControlEdits(directory,settings);
            var pane=(WF.Control)Field(settings,"controlPreview_");
            Check(pane.GetType().GetField("picker_",Private)==null,"examples share a single preview");
            var fieldsByName=(Dictionary<string,WF.NumericUpDown>)Field(settings,"geometryFields_");
            var keys=new[]{"TitleHeight","ToolbarButtonSize","RibbonButtonHeight","TabHeight","FieldHeight","ScrollBarWidth","SectionTransitionMs"};
            var samples=new List<WF.Control>();
            foreach(string name in new[]{"header_","toolbar_","ribbon_","tabs_","commands_","split_","section_"})
                samples.Add((WF.Control)Field(pane,name));
            var previous=UI.OdysseyControlSettings.Current;
            foreach(var size in new[]{settings.MinimumSize,new Size(920,610)}){
                settings.Size=size;WF.Application.DoEvents();
                foreach(string mode in new[]{"default","maximum","minimum"}){
                    if(mode!="default"){
                        foreach(var editor in fieldsByName.Values)editor.Value=mode=="maximum"?editor.Maximum:editor.Minimum;
                    }
                    WF.Application.DoEvents();
                    var controlsPage=((Dictionary<string,WF.Control>)Field(settings,"pages_"))["Control Customisations"];
                    Check(controlsPage.Bottom<=pane.Top&&pane.Bottom==pane.Parent.ClientSize.Height,"preview remains below the editor at "+size+" "+mode);
                    Check(pane.Parent.ClientRectangle.Contains(pane.Bounds)&&pane.Height<settings.ClientSize.Height/2,
                        "preview leaves the settings scrollable at "+size+" "+mode);
                    for(int i=0;i<samples.Count;i++){
                        var sample=samples[i];
                        Check(sample.Visible&&sample.Width>0&&sample.Height>0&&sample.Parent.ClientRectangle.Contains(sample.Bounds),
                            "visible and contained "+keys[i]+" at "+size+" "+mode+" "+sample.Bounds+" in "+sample.Parent.ClientRectangle);
                        for(int j=0;j<i;j++)if(sample.Parent==samples[j].Parent)
                            Check(!sample.Bounds.IntersectsWith(samples[j].Bounds),"examples do not overlap "+keys[i]+" and "+keys[j]);
                        var bar=sample as WF.ToolStrip;
                        if(bar!=null)foreach(WF.ToolStripItem item in bar.Items)
                            Check(item.Visible&&!item.IsOnOverflow,"all sample tools fit "+keys[i]+" "+item.Text+" "+mode);
                    }
                    foreach(string name in new[]{"field_","action_","body_","listHost_"}){
                        var item=(WF.Control)Field(pane,name);
                        Check(item.Visible&&item.Parent.ClientRectangle.Contains(item.Bounds),name+" stays in view at "+size+" "+mode);
                    }
                    var draft=(UI.OdysseyControlPreferences)Field(pane,"draft_");
                    Check(((UI.OdysseyScrollHost)Field(pane,"listHost_")).VerticalBar.Width==UI.OdysseyThemeManager.Scale(settings,draft.ScrollBarWidth),"local scrollbar width");
                    using(var image=new Bitmap(settings.Width,settings.Height)){
                        settings.DrawToBitmap(image,new Rectangle(Point.Empty,image.Size));
                        image.Save(Path.Combine(directory,"preview-"+size.Width+"-"+mode+".png"));
                    }
                }
                foreach(var pair in fieldsByName)pair.Value.Value=(int)typeof(UI.OdysseyControlPreferences).GetProperty(pair.Key).GetValue(previous,null);
            }
            var titleIcons=(WF.CheckBox)Field(settings,"showPanelIcons_");titleIcons.Checked=false;
            var sampleHeader=(WF.ToolStrip)Field(pane,"header_");
            Check(sampleHeader.Visible&&sampleHeader.Items[0].DisplayStyle==WF.ToolStripItemDisplayStyle.Text,
                "sample panel follows the icon switch");
            fieldsByName["FieldHeight"].Value=43;
            settings.ShowGroup("Theme and Colour Palette");UI.OdysseyThemeManager.Apply(settings);
            settings.ShowGroup("Control Customisations");WF.Application.DoEvents();
            Check(((WF.TextBox)Field(pane,"field_")).Height==UI.OdysseyThemeManager.Scale(settings,((UI.OdysseyControlPreferences)Field(pane,"draft_")).FieldHeight),
                "draft preview survives a theme refresh and a page switch");
            fieldsByName["SectionTransitionMs"].Value=0;
            ((WF.Button)Field(pane,"section_")).PerformClick();
            Check(((WF.Control)Field(pane,"body_")).Height==0,"zero duration closes sample section immediately");
            SameControls(previous,"all samples are isolated from application preferences");
            settings.ShowGroup("Paths");Check(!pane.Visible,"sample stays inside Control Customisations");
            settings.Close();
        }
    }
    public static int Run(string directory)
    {
        assertions=0;var previousTheme=UI.OdysseyThemeManager.CaptureTheme();var previousControls=UI.OdysseyControlSettings.Current;
        string previousLibrary=UI.OdysseyThemeManager.ThemeStorageDirectory,previousPath=UI.OdysseyControlSettings.StoragePath;
        string root=Path.Combine(directory,"settings-appearance-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);
        try
        {
            UI.OdysseyThemeManager.ThemeStorageDirectory=Path.Combine(root,"themes");UI.OdysseyControlSettings.StoragePath=Path.Combine(root,"controls.json");UI.OdysseyControlSettings.Apply(new UI.OdysseyControlPreferences());
            UI.OdysseyThemeManager.SetPreset("Dark");var dark=UI.OdysseyThemeManager.CaptureTheme();var original=dark.Copy();original.Name="Original custom palette";original.Colors["Panel"]="#183A4E";original.Colors["Accent"]="#37A6C8";UI.OdysseyThemeManager.ApplyTheme(original);UI.OdysseyThemeManager.SaveCustomTheme(original);
            var controls=UI.OdysseyControlSettings.Current;
            using(var session=new OdysseyLipSync.Application.DocumentSession())
            {
                var preview=new OdysseyLipSync.Unreal.PreviewSettings(Path.Combine(root,"preview.json"));
                MeasurePages(directory,session,preview);
                for(int dismissal=0;dismissal<3;dismissal++)
                {
                    using(var settings=new OdysseyLipSync.Forms.ApplicationSettingsForm(session,preview))
                    {
                        Show(settings);var sidebar=(WF.ListBox)Field(settings,"groups_");var sections=(HashSet<string>)Field(settings,"sections_");
                        Check(sidebar is UI.OdysseyListBox&&sidebar.Tag as string=="settings-navigation","settings sidebar retains buffered list ownership and its layout role");
                        Check(!sidebar.Items.Contains("Bindings")&&sidebar.Items.Contains("RigLogic Bindings"),"bindings has one visible navigation entry");settings.ShowGroup("Bindings");Check((string)sidebar.SelectedItem=="RigLogic Bindings","legacy Bindings command opens RigLogic Bindings");
                        int selected=sidebar.SelectedIndex,changes=0;EventHandler changed=delegate{changes++;};sidebar.SelectedIndexChanged+=changed;
                        foreach(string section in sections)
                        {
                            int index=sidebar.Items.IndexOf(section);sidebar.SelectedIndex=index;Check(sidebar.SelectedIndex==selected,"programmatic navigation rejects section "+section);
                            sidebar.TopIndex=Math.Max(0,index-1);var bounds=sidebar.GetItemRectangle(index);var point=new Point(bounds.Left+12,bounds.Top+bounds.Height/2);var location=new IntPtr((point.Y<<16)|(point.X&65535));
                            SendMessage(sidebar.Handle,0x201,new IntPtr(1),location);SendMessage(sidebar.Handle,0x202,IntPtr.Zero,location);Check(sidebar.SelectedIndex==selected,"native mouse click rejects section "+section);
                        }
                        Check(changes==0,"section clicks never publish a page selection change");sidebar.SelectedIndexChanged-=changed;
                        SendMessage(sidebar.Handle,0x100,new IntPtr((int)WF.Keys.Home),IntPtr.Zero);Check((string)sidebar.SelectedItem=="Paths","Home skips the initial section heading");
                        SendMessage(sidebar.Handle,0x100,new IntPtr((int)WF.Keys.Down),IntPtr.Zero);Check((string)sidebar.SelectedItem=="Theme and Colour Palette","Down skips the next section heading");
                        SendMessage(sidebar.Handle,0x100,new IntPtr((int)WF.Keys.Up),IntPtr.Zero);Check((string)sidebar.SelectedItem=="Paths","Up skips a section heading in reverse");
                        SendMessage(sidebar.Handle,0x100,new IntPtr((int)WF.Keys.End),IntPtr.Zero);Check((string)sidebar.SelectedItem=="Character Rig","End lands on a selectable page");
                        int hoverInvalidations=0;WF.InvalidateEventHandler invalidated=delegate{hoverInvalidations++;};sidebar.Invalidated+=invalidated;
                        var mouseMove=sidebar.GetType().GetMethod("OnMouseMove",Private);for(int y=2;y<sidebar.Height;y+=12)mouseMove.Invoke(sidebar,new object[]{new WF.MouseEventArgs(WF.MouseButtons.None,0,20,y,0)});sidebar.Invalidated-=invalidated;
                        Check(hoverInvalidations==0,"moving over settings rows does not invalidate hover artwork");
                        settings.ShowGroup("Control Customisations");var geometry=(Dictionary<string,WF.NumericUpDown>)Field(settings,"geometryFields_");
                        if(dismissal==0){CheckPageScroll(settings,"Control Customisations");CheckSelectedLabel(sidebar);Capture(settings,Path.Combine(directory,"settings-control-customisations.png"));}
                        Check(geometry.Count==26 && geometry.ContainsKey("SectionTransitionMs"),"geometry and section timing preferences have editors");
                        foreach(var pair in geometry){Check(pair.Value.Width==UI.OdysseyThemeManager.Scale(settings,100),"compact numeric width: "+pair.Key);Check(Decimal.ToInt32(pair.Value.Value)==(int)typeof(UI.OdysseyControlPreferences).GetProperty(pair.Key).GetValue(controls,null),"geometry editor retains saved value: "+pair.Key);}
                        foreach(string name in new[]{"theme_","baseTheme_","titleAlignment_","iconAlignment_","frameRate_","previewRate_"})
                        {
                            settings.ShowGroup(name=="frameRate_"||name=="previewRate_"?"Frame Rate":name=="titleAlignment_"||name=="iconAlignment_"?"Control Customisations":"Theme and Colour Palette");WF.Application.DoEvents();
                            var choice=(WF.ComboBox)Field(settings,name);Check(choice.Visible&&choice.Width>=UI.OdysseyThemeManager.Scale(settings,name=="theme_"?160:96)&&choice.Width<=UI.OdysseyThemeManager.Scale(settings,name=="theme_"?340:120),"compact visible choice width: "+name+" = "+choice.Width);
                        }
                        var previewPane=(WF.Control)Field(settings,"controlPreview_");
                        settings.ShowGroup("Control Customisations");
                        geometry["IconWidth"].Value=8;
                        var header=(WF.ToolStrip)Field(previewPane,"header_");
                        Check(header.Visible&&header.ImageScalingSize.Width==UI.OdysseyThemeManager.Scale(settings,12),"local preview shows small header icons");
                        geometry["ToolbarButtonSize"].Value=48;
                        var toolbar=(WF.ToolStrip)Field(previewPane,"toolbar_");
                        Check(toolbar.Visible&&toolbar.Items[0].Width==UI.OdysseyThemeManager.Scale(settings,26),"local preview sizes the toolbar");
                        SameControls(controls,"changing geometry leaves application settings untouched");
                        settings.ShowGroup("Theme and Colour Palette");var colors=(Dictionary<string,WF.TextBox>)Field(settings,"colorFields_");var themes=(WF.ComboBox)Field(settings,"theme_");var nameField=(WF.TextBox)Field(settings,"themeName_");
                        if(dismissal==0){CheckPageScroll(settings,"Theme and Colour Palette");Capture(settings,Path.Combine(directory,"settings-theme-editor.png"));}
                        Check(colors.Count==original.Colors.Count,"every current palette role has an editable hex field");foreach(var pair in original.Colors)Check(colors.ContainsKey(pair.Key)&&colors[pair.Key].Text==pair.Value,"complete custom palette is loaded: "+pair.Key);
                        colors["Panel"].Text="#21435A";colors["PlotTracks[5]"].Text="#B978CF";Check(UI.OdysseyThemeManager.CaptureTheme().Colors["Panel"]=="#21435A"&&UI.OdysseyThemeManager.CaptureTheme().Colors["PlotTracks[5]"]=="#B978CF","UI hex edits preview both control and graph roles");
                        string renamed="Draft palette "+dismissal;nameField.Text=renamed;Invoke(settings,"ThemeNameChanged",null,EventArgs.Empty);themes.SelectedItem="Light";themes.SelectedItem=renamed;
                        Check(colors["Panel"].Text=="#21435A"&&colors["PlotTracks[5]"].Text=="#B978CF","renaming and switching preserve unsaved palette edits");
                        var lastValid=UI.OdysseyThemeManager.CaptureTheme();colors["Panel"].Text="#12ZZ45";SamePalette(lastValid,"incomplete or invalid hex leaves live palette intact");Invoke(settings,"Save",null,EventArgs.Empty);Check(settings.DialogResult!=WF.DialogResult.OK&&!File.Exists(UI.OdysseyControlSettings.StoragePath),"invalid palette blocks Settings Save before persistence");colors["Panel"].Text="#21435A";
                        var exported=(UI.OdysseyThemeDefinition)Invoke(settings,"ReadThemeDraft");string exportPath=Path.Combine(root,"export-"+dismissal+".odml");UI.OdysseyThemeManager.SaveTheme(exportPath,exported);var imported=UI.OdysseyThemeManager.LoadTheme(exportPath);imported.Name="Imported palette "+dismissal;Invoke(settings,"LoadThemeDraft",imported,true);Check(colors["Panel"].Text=="#21435A"&&UI.OdysseyThemeManager.Preset==imported.Name,"loaded theme fills the editor and previews without saving the library");Check(Array.IndexOf(UI.OdysseyThemeManager.ThemeNames(),imported.Name)<0,"import remains a draft before Settings Save");
                        var partial=new UI.OdysseyThemeDefinition{Name="Partial imported palette "+dismissal,BasePreset="Dark"};partial.Colors["Panel"]="#314C63";Invoke(settings,"LoadThemeDraft",partial,true);Check(colors["Panel"].Text=="#314C63"&&colors["Accent"].Text==dark.Colors["Accent"],"partial import expands its own base instead of retaining the previous editor colours");
                        nameField.Focus();nameField.Text=partial.Name+" Pending name";
                        if(dismissal==0)settings.CancelButton.PerformClick();else if(dismissal==1)Invoke(settings,"ProcessDialogKey",WF.Keys.Escape);else settings.Close();Check(File.Exists(exportPath),"Cancel leaves an explicitly exported theme file intact");
                    }
                    SamePalette(original,"all dismissal paths restore the full custom palette");SameControls(controls,"all dismissal paths restore geometry");Check(!File.Exists(UI.OdysseyControlSettings.StoragePath),"dismissal does not persist control settings");
                }
                string savedName="Saved custom appearance";
                using(var settings=new OdysseyLipSync.Forms.ApplicationSettingsForm(session,preview))
                {
                    Show(settings);((WF.ComboBox)Field(settings,"baseTheme_")).SelectedItem="Dark";((WF.TextBox)Field(settings,"themeName_")).Text=savedName;Invoke(settings,"NewTheme",null,EventArgs.Empty);
                    var colors=(Dictionary<string,WF.TextBox>)Field(settings,"colorFields_");Check(colors["Panel"].Text==dark.Colors["Panel"],"New theme clones the requested base rather than the edited active palette");colors["Panel"].Text="#263F54";colors["MeshTongue"].Text="#8EC897";
                    ((Dictionary<string,WF.NumericUpDown>)Field(settings,"geometryFields_"))["TabPaddingX"].Value=18;Invoke(settings,"Save",null,EventArgs.Empty);Check(settings.DialogResult==WF.DialogResult.OK,"valid custom palette and geometry save together");
                }
                Check(UI.OdysseyThemeManager.Preset==savedName&&UI.OdysseyThemeManager.CaptureTheme().Colors["Panel"]=="#263F54"&&UI.OdysseyControlSettings.Current.TabPaddingX==18,"Save retains edited active palette and geometry");
                UI.OdysseyThemeManager.SetPreset("Light");UI.OdysseyThemeManager.LoadSettings();Check(UI.OdysseyThemeManager.Preset==savedName&&UI.OdysseyThemeManager.CaptureTheme().Colors["MeshTongue"]=="#8EC897","saved startup theme reloads the complete custom palette");
                using(var settings=new OdysseyLipSync.Forms.ApplicationSettingsForm(session,preview)){var colors=(Dictionary<string,WF.TextBox>)Field(settings,"colorFields_");Check(colors["Panel"].Text=="#263F54"&&((WF.ComboBox)Field(settings,"theme_")).Items.Contains(savedName),"reopened Settings exposes the saved custom theme");}
            }
            using(var host=new WF.Form())using(var inspector=new UI.OdysseyPropertyInspector())
            {
                host.ClientSize=new Size(360,340);host.Controls.Add(inspector);var sample=new InspectorSample();inspector.SelectedObject=sample;inspector.ExpandCategory("Sizing");
                // Repeated-theme bounds must start from the application's font;
                // changing the default WinForms font is a real layout change.
                UI.OdysseyThemeManager.Apply(host);Show(host);
                var editors=(Dictionary<string,WF.Control>)Field(inspector,"editors_");var body=((Dictionary<string,WF.Panel>)Field(inspector,"bodies_"))["Sizing"];int edited=0;inspector.Edited+=delegate{edited++;};
                foreach(var dimensions in new[]{new[]{20,20},new[]{64,72},new[]{26,28}})
                {
                    var metrics=UI.OdysseyControlSettings.Current;metrics.FieldHeight=dimensions[0];metrics.ButtonHeight=dimensions[1];UI.OdysseyControlSettings.Apply(metrics);WF.Application.DoEvents();
                    if(dimensions[0]==64)
                    {
                        var number=(WF.NumericUpDown)editors["Weight"];var originalFont=number.Font;int requested=UI.OdysseyThemeManager.Scale(inspector,dimensions[0]);
                        using(var largerFont=new Font(originalFont.FontFamily,originalFont.Size+4,originalFont.Style))
                        {
                            try
                            {
                                number.Font=largerFont;WF.Application.DoEvents();Check(number.Height==requested,"numeric font changes retain the enlarged requested field height");
                                int scaled=requested*3/2;number.SetBounds(number.Left,number.Top,number.Width,scaled,WF.BoundsSpecified.Height);
                                Check(number.Height==scaled,"explicit scaled bounds after a font change replace the numeric height request");
                                number.Font=originalFont;WF.Application.DoEvents();Check(number.Height==scaled,"restoring the numeric font preserves its latest explicit height");
                            }
                            finally{number.Font=originalFont;inspector.ReflowMetrics();WF.Application.DoEvents();}
                        }
                        Check(number.Height==requested&&edited==0&&sample.Weight==.5,"inspector reflow restores the requested metric without editing the numeric value");
                        WF.TextBox nativeEdit=null;foreach(WF.Control child in number.Controls)if(child is WF.TextBox)nativeEdit=(WF.TextBox)child;
                        Check(nativeEdit!=null&&nativeEdit.Visible,"enlarged numeric retains its visible native text editor");
                        var editBounds=nativeEdit.Bounds;var spinBounds=((UI.OdysseyNumericUpDown)number).ButtonBounds;
                        Check(number.ClientRectangle.Contains(editBounds)&&number.ClientRectangle.Contains(spinBounds)&&!editBounds.IntersectsWith(spinBounds),"numeric input and spin targets fit without overlapping at the enlarged field height");
                        Check(Math.Abs(editBounds.Top-(number.ClientSize.Height-editBounds.Height)/2)<=UI.OdysseyThemeManager.Scale(number,1),"numeric text remains vertically centered in the enlarged field");
                        int transientHeightChanges=0;EventHandler editResized=delegate{if(nativeEdit.Height!=editBounds.Height)transientHeightChanges++;};nativeEdit.SizeChanged+=editResized;
                        try{for(int repeat=0;repeat<3;repeat++){UI.OdysseyControlSettings.ApplyMetrics(number);UI.OdysseyThemeManager.Apply(number);WF.Application.DoEvents();Check(number.Height==requested&&nativeEdit.Bounds==editBounds&&((UI.OdysseyNumericUpDown)number).ButtonBounds==spinBounds,"repeated metric and theme application preserves owned numeric input bounds");}}
                        finally{nativeEdit.SizeChanged-=editResized;}
                        Check(transientHeightChanges==0&&edited==0&&sample.Weight==.5,"metric updates do not stretch the native numeric editor or publish property edits");
                    }
                    int previousBottom=0,rows=0;
                    foreach(WF.Control control in body.Controls)
                    {
                        var label=control as WF.Label;if(label==null)continue;var editor=editors[(string)label.Tag];
                        Check(label.Top>=previousBottom&&editor.Top>=label.Bottom,"property row follows the previous actual editor without overlap: "+label.Tag);
                        int requested=UI.OdysseyThemeManager.Scale(inspector,editor is WF.Button?dimensions[1]:dimensions[0]);Check(editor.Height>=requested&&body.ClientRectangle.Contains(editor.Bounds),"property editor fits the requested height and body: "+label.Tag+" requested="+requested+" bounds="+editor.Bounds+" body="+body.ClientRectangle);
                        previousBottom=editor.Bottom;rows++;
                    }
                    Check(rows==5&&body.Top==UI.OdysseyThemeManager.Scale(inspector,dimensions[1])&&body.Parent.Height==body.Top+body.Height,"property category layout follows current button height and all five rows");
                    var viewport=UI.OdysseyScrollHost.Find((WF.Control)Field(inspector,"rows_"));Check(body.Width<=viewport.ViewportBounds.Width,"property rows fit the actual custom-scrollbar viewport");
                }
                Check(edited==0&&sample.Caption=="Sample"&&sample.Weight==.5&&sample.Enabled,"geometry reflow preserves property values and emits no edits");
            }
            return assertions;
        }
        finally{UI.OdysseyThemeManager.ThemeStorageDirectory=previousLibrary;UI.OdysseyControlSettings.StoragePath=previousPath;UI.OdysseyControlSettings.Apply(previousControls);UI.OdysseyThemeManager.ApplyTheme(previousTheme);}
    }
}
