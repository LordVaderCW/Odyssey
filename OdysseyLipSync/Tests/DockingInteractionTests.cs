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
            Check(UI.OdysseyControlSettings.Current.SplitterWidth==10,"new installations use 10px dividers");
            foreach(var sample in new[]{new[]{1,5,10},new[]{1,16,16},new[]{2,16,10},new[]{2,5,5},new[]{3,16,16}})
            {
                File.WriteAllText(path,"{\"Version\":"+sample[0]+",\"SplitterWidth\":"+sample[1]+",\"IconWidth\":18}");
                UI.OdysseyControlSettings.Load();
                var loaded=UI.OdysseyControlSettings.Current;
                Check(loaded.Version==3&&loaded.SplitterWidth==sample[2]&&loaded.IconWidth==18,"old default divider widths migrate without changing custom widths or unrelated metrics: schema "+sample[0]+" width "+sample[1]);
            }
            var saved=UI.OdysseyControlSettings.Current;saved.SplitterWidth=12;UI.OdysseyControlSettings.Save(saved);
            UI.OdysseyControlSettings.Apply(new UI.OdysseyControlPreferences());UI.OdysseyControlSettings.Load();
            Check(UI.OdysseyControlSettings.Current.Version==3&&UI.OdysseyControlSettings.Current.SplitterWidth==12,"custom divider width survives saving and reopening settings");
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

    public static int RunCharacterPanel(string directory)
    {
        assertions=0;
        using(var session=new OdysseyLipSync.Application.DocumentSession())
        using(var form=new WF.Form())
        using(var workflow=new OdysseyLipSync.Controls.ProductionWorkflowControl(session))
        {
            form.ShowInTaskbar=false;form.StartPosition=WF.FormStartPosition.Manual;
            form.Location=new Point(-30000,-30000);form.ClientSize=new Size(1500,900);
            var dock=(UI.OdysseyDockManager)Field(workflow,"dock_");
            dock.PersistenceEnabled=false;dock.LayoutPath=Path.Combine(directory,"fixed-character-layout.json");
            form.Controls.Add(workflow);form.Show();WF.Application.DoEvents();
            var selector=(WF.Control)Field(workflow,"characterPanel_");
            var character=(WF.ComboBox)Field(workflow,"character_");
            var root=(WF.SplitContainer)Field(dock,"root_");
            var stack=(WF.SplitContainer)Field(dock,"leftStack_");
            Action checkPosition=delegate
            {
                Check(selector.Visible&&selector.Parent==root.Panel1&&selector.Dock==WF.DockStyle.Top,"character selector stays fixed in the left column");
                Check(selector.Top==0&&selector.Bottom<=stack.Top,"fixed selector sits above Project Explorer without overlap");
                Check(selector.Width==root.Panel1.ClientSize.Width,"fixed selector tracks the column width");
                Check(selector.ClientRectangle.Contains(character.Bounds),"character field fits the compact panel");
                Check(selector.Controls.Count==2&&character.Parent==selector,"selector contains only its label and field, without a dock titlebar");
            };
            checkPosition();
            Check(!dock.Panels.ContainsKey("character"),"character selector is not a dockable panel");
            Check(((WF.SplitContainer)Field(dock,"rightStack_")).Panel1Collapsed,"old right-hand character slot has no reserved space");
            Check(dock.BackColor==UI.OdysseyThemeManager.Palette.Panel&&root.BackColor==dock.BackColor,"shell and grips use the plain panel background");
            var groups=(Dictionary<string,UI.OdysseyTabControl>)Field(dock,"groups_");
            using(var bitmap=new Bitmap(groups["Left"].Width,groups["Left"].Height))
            {
                groups["Left"].DrawToBitmap(bitmap,new Rectangle(Point.Empty,bitmap.Size));
                Check(bitmap.GetPixel(0,0).ToArgb()==UI.OdysseyThemeManager.Palette.Panel.ToArgb(),"single dock group leaves no grey-blue background behind the panel");
            }
            foreach(var size in new[]{new Size(1280,720),new Size(1680,950)})
            {
                form.ClientSize=size;root.SplitterDistance=310;WF.Application.DoEvents();checkPosition();
            }
            foreach(string preset in new[]{"Screenplay Editing","Animation Authoring","Character Preview","Default"})
            {workflow.SetWorkspace(preset);WF.Application.DoEvents();Check(selector.Visible&&selector.Parent==root.Panel1,"fixed selector survives preset "+preset);}
            dock.HidePanel("project");WF.Application.DoEvents();
            Check(selector.Visible&&!root.Panel1Collapsed,"hiding Project Explorer does not hide the fixed selector");
            dock.ShowPanel("project");WF.Application.DoEvents();checkPosition();
            dock.PersistenceEnabled=true;dock.SaveLayout();
            var serializer=new System.Web.Script.Serialization.JavaScriptSerializer();
            var saved=serializer.Deserialize<UI.DockLayout>(File.ReadAllText(dock.LayoutPath));
            foreach(var placement in saved.Panels)Check(placement.Id!="character","new layouts do not persist a character docking placement");
            saved.Panels.Add(new UI.DockPlacement{Id="character",Region="Character",Floating=true,Hidden=true});
            File.WriteAllText(dock.LayoutPath,serializer.Serialize(saved));
            int floating=form.OwnedForms.Length;dock.RestoreLayout();WF.Application.DoEvents();checkPosition();
            Check(form.OwnedForms.Length==floating&&!dock.Panels.ContainsKey("character"),"old hidden/floating character placement cannot recreate or move the selector");
            character.Enabled=true;workflow.ShowCharacter();
            Check(character.ContainsFocus,"Characters command focuses the fixed field");
            dock.PersistenceEnabled=false;workflow.SetWorkspace("Default");WF.Application.DoEvents();
            using(var bitmap=new Bitmap(root.Panel1.Width,root.Panel1.Height))
            {
                root.Panel1.DrawToBitmap(bitmap,new Rectangle(Point.Empty,bitmap.Size));
                bitmap.Save(Path.Combine(directory,"fixed-character-panel.png"));
            }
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
