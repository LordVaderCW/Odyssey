using System;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using WF=System.Windows.Forms;
using UI=OdysseyLipSync.UI;

internal static class ScrollbarMetricsTests
{
    [DllImport("user32.dll",EntryPoint="GetWindowLongW")]
    private static extern int Style(IntPtr window,int index);
    [DllImport("user32.dll",EntryPoint="GetPropW",CharSet=CharSet.Unicode)]
    private static extern IntPtr WindowProperty(IntPtr window,string name);
    [DllImport("user32.dll")]
    private static extern bool RedrawWindow(IntPtr window,IntPtr rectangle,IntPtr region,uint flags);
    [DllImport("dwmapi.dll")]
    private static extern int DwmFlush();
    private static int assertions;
    private static void Check(bool value,string message){if(!value)throw new Exception(message);assertions++;}
    private static bool NativeVisible(WF.Control control){return control.IsHandleCreated&&(Style(control.Handle,-16)&0x10000000)!=0;}
    private static WF.ScrollBar GridBar(WF.DataGridView grid,bool vertical)
    {
        return (WF.ScrollBar)typeof(WF.DataGridView).GetProperty(vertical?"VerticalScrollBar":"HorizontalScrollBar",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(grid,null);
    }
    private static void Bounds(UI.OdysseyScrollHost host,int width,string name,bool expectVertical)
    {
        int scaled=UI.OdysseyThemeManager.Scale(host,width);Rectangle view=host.ViewportBounds;
        Check(host.ClientRectangle.Contains(view),name+" viewport stays inside its host");
        Check(!host.HorizontalBar.Visible&&host.ClientSize.Height-view.Bottom<=UI.OdysseyThemeManager.Scale(host,4),name+" has no horizontal track or reserved bottom gap");
        if(expectVertical)Check(host.VerticalBar.Visible&&!host.HorizontalBar.Visible,name+" shows only the vertical scrollbar");
        if(host.VerticalBar.Visible)
        {
            Check(host.VerticalBar.Width==scaled&&host.ClientRectangle.Contains(host.VerticalBar.Bounds),name+" vertical bar honors the configured width without clipping");
            Check(!view.IntersectsWith(host.VerticalBar.Bounds),name+" vertical bar does not cover content");
        }
    }
    private static void LongText(WF.RichTextBox text)
    {
        var lines=new string[50];for(int i=0;i<lines.Length;i++)lines[i]="Line "+i+" "+new string('W',90);text.Text=String.Join("\r\n",lines);
    }
    private static void PanelThumbTracking()
    {
        foreach(WF.ScrollableControl panel in new WF.ScrollableControl[]{new UI.OdysseyFlowLayoutPanel(),new UI.OdysseyTableLayoutPanel()})
        using(var form=new WF.Form())
        {
            form.ShowInTaskbar=false;form.StartPosition=WF.FormStartPosition.Manual;form.Location=new Point(-30000,-30000);form.ClientSize=new Size(340,240);
            panel.Dock=WF.DockStyle.Fill;panel.AutoScroll=true;panel.AutoScrollMinSize=new Size(1800,120000);
            var table=panel as WF.TableLayoutPanel;if(table!=null){table.ColumnCount=1;table.ColumnStyles.Add(new WF.ColumnStyle(WF.SizeType.Absolute,10));}
            var host=(UI.OdysseyScrollHost)UI.OdysseyScrollHost.Wrap(panel);form.Controls.Add(host);
            Check(!panel.IsHandleCreated,"wrapping a settings/expression panel does not eagerly create its native children");
            form.Show();WF.Application.DoEvents();host.SyncFromContent();
            var scroll=typeof(UI.OdysseyScrollBar).GetMethod("ScrollTo",BindingFlags.NonPublic|BindingFlags.Instance);
            scroll.Invoke(host.HorizontalBar,new object[]{WF.ScrollEventType.ThumbTrack,500});
            foreach(int y in new[]{80000,100,95000,0})
            {
                scroll.Invoke(host.VerticalBar,new object[]{WF.ScrollEventType.ThumbTrack,y});host.SyncFromContent();
                Check(panel.AutoScrollPosition==new Point(-500,-y),"custom thumb moves the managed panel during dragging and preserves horizontal position: "+y);
                Check(host.VerticalBar.Value==y,"panel thumb and display rectangle agree after synchronization");
                scroll.Invoke(host.VerticalBar,new object[]{WF.ScrollEventType.ThumbPosition,y});
                scroll.Invoke(host.VerticalBar,new object[]{WF.ScrollEventType.EndScroll,y});host.SyncFromContent();
                Check(panel.AutoScrollPosition.Y==-y,"releasing the thumb retains the requested panel offset");
            }
            Rectangle stable=host.ViewportBounds;panel.AutoScrollMinSize=Size.Empty;if(table!=null){panel.AutoScroll=false;panel.AutoScroll=true;}host.SyncFromContent();
            Check(host.VerticalBar.Visible&&!host.HorizontalBar.Visible&&!host.VerticalBar.Enabled&&!host.HorizontalBar.Enabled,"empty settings panel retains a disabled vertical track: "+panel.GetType().Name+" V="+host.VerticalBar.Enabled+" H="+host.HorizontalBar.Enabled+" display="+panel.DisplayRectangle+" client="+panel.ClientSize+" min="+panel.AutoScrollMinSize);
            Check(host.ViewportBounds==stable&&panel.AutoScrollPosition==Point.Empty,"clearing panel overflow preserves its viewport and resets scrolling");
        }
    }
    private static Bitmap Capture(WF.Control control,Rectangle bounds)
    {
        DwmFlush();var image=new Bitmap(bounds.Width,bounds.Height);
        using(var graphics=Graphics.FromImage(image))graphics.CopyFromScreen(control.PointToScreen(bounds.Location),Point.Empty,bounds.Size);
        return image;
    }
    private static void ScrollingChildPaint(string directory)
    {
        using(var form=new WF.Form())
        {
            form.ShowInTaskbar=false;form.StartPosition=WF.FormStartPosition.Manual;form.Location=new Point(30,30);form.ClientSize=new Size(350,310);form.TopMost=true;
            var panel=new UI.OdysseyFlowLayoutPanel{Dock=WF.DockStyle.Fill,AutoScroll=true,FlowDirection=WF.FlowDirection.TopDown,WrapContents=false};
            for(int i=0;i<18;i++)
            {
                var group=new UI.OdysseyPanel{Size=new Size(320,145),Margin=new WF.Padding(2)};
                var body=new UI.OdysseyPanel{Bounds=new Rectangle(4,24,310,115)};
                group.Controls.Add(new WF.Label{Text="Expression "+i,Bounds=new Rectangle(4,2,290,20)});
                body.Controls.Add(new WF.Label{Text="Strength "+i,Bounds=new Rectangle(4,2,130,20)});
                body.Controls.Add(new UI.OdysseyButton{Text="Influence "+i,Bounds=new Rectangle(4,28,180,27)});
                body.Controls.Add(new UI.OdysseyNumericUpDown{Value=i,Bounds=new Rectangle(200,28,80,27)});
                body.Controls.Add(new UI.OdysseyCheckBox{Text="Enabled "+i,Checked=i%2==0,Bounds=new Rectangle(4,65,180,25)});
                group.Controls.Add(body);panel.Controls.Add(group);
            }
            var host=(UI.OdysseyScrollHost)UI.OdysseyScrollHost.Wrap(panel);form.Controls.Add(host);
            form.Show();WF.Application.DoEvents();host.SyncFromContent();form.Refresh();
            VerifyScrollingPaint(host,panel,new[]{135,281,910,1600,405,70,1200,0},directory,"nested");
        }
    }
    internal static int VerifyScrollingPaint(UI.OdysseyScrollHost host,WF.ScrollableControl panel,int[] positions,string directory,string name)
    {
        int initialAssertions=assertions;var timings=new System.Text.StringBuilder();
        var scroll=typeof(UI.OdysseyScrollBar).GetMethod("ScrollTo",BindingFlags.NonPublic|BindingFlags.Instance);
        // Include the thumb: repainting the contents alone can leave its old
        // position on screen until queued input finally allows WM_PAINT to run.
        Rectangle crop=host.ClientRectangle;
        foreach(int y in positions)
        {
            // Deliberately do not pump messages or release the thumb: the
            // content must be complete while consecutive input is arriving.
            var clock=System.Diagnostics.Stopwatch.StartNew();
            scroll.Invoke(host.VerticalBar,new object[]{WF.ScrollEventType.ThumbTrack,y});
            clock.Stop();timings.AppendLine(y+"="+clock.Elapsed.TotalMilliseconds.ToString("F2",System.Globalization.CultureInfo.InvariantCulture)+" ms");
            using(var moving=Capture(host,crop))
            {
                RedrawWindow(host.Handle,IntPtr.Zero,IntPtr.Zero,0x185);
                using(var settled=Capture(host,crop))
                {
                    int different=0;
                    for(int py=0;py<moving.Height;py++)for(int px=0;px<moving.Width;px++)
                        if(moving.GetPixel(px,py)!=settled.GetPixel(px,py))different++;
                    moving.Save(Path.Combine(directory,name+"-scroll-moving-"+y+".png"));
                    if(different>0)settled.Save(Path.Combine(directory,name+"-scroll-settled-"+y+".png"));
                    Check(different==0,"panel and thumb paint together before thumb release at "+y+"; stale pixels="+different);
                }
            }
            Check(panel.AutoScrollPosition.Y==-y,"painting preserves the requested thumb position at "+y);
            Check(host.VerticalBar.Value==y,"painted thumb and panel offsets agree at "+y);
        }
        File.WriteAllText(Path.Combine(directory,name+"-scroll-timings.txt"),timings.ToString());
        return assertions-initialAssertions;
    }
    private static void AnimatedOverflowThreshold()
    {
        using(var form=new WF.Form())
        {
            form.ShowInTaskbar=false;form.StartPosition=WF.FormStartPosition.Manual;form.Location=new Point(-30000,-30000);form.ClientSize=new Size(300,240);
            var panel=new UI.OdysseyFlowLayoutPanel{Dock=WF.DockStyle.Fill,AutoScroll=true,FlowDirection=WF.FlowDirection.TopDown,WrapContents=false,Padding=new WF.Padding(2)};
            var group=new UI.OdysseyPanel{Width=286,Height=210,Margin=new WF.Padding(0)};panel.Controls.Add(group);
            var host=(UI.OdysseyScrollHost)UI.OdysseyScrollHost.Wrap(panel);form.Controls.Add(host);form.Show();WF.Application.DoEvents();host.SyncFromContent();
            Rectangle track=host.VerticalBar.Bounds,view=host.ViewportBounds;
            // Cross the overflow boundary one pixel at a time in both directions,
            // including the native horizontal bar's 17px feedback window.
            for(int step=0;step<=100;step++)
            {
                group.Height=210+(step<=50?step:100-step);host.SyncFromContent();
                Check(host.VerticalBar.Bounds==track&&host.ViewportBounds==view,"overflow threshold keeps the vertical track and viewport fixed at step "+step);
                Check(panel.ClientSize.Width>=view.Width&&panel.ClientSize.Height>=view.Height,"native bars stay outside the viewport at step "+step);
                Check(!panel.HorizontalScroll.Visible,"fitted section never introduces native horizontal overflow at step "+step);
            }
        }
    }
    private static void ListAndTextTransitions()
    {
        foreach(WF.Control content in new WF.Control[]{new UI.OdysseyListBox{IntegralHeight=false,HorizontalScrollbar=true,HorizontalExtent=900},new UI.OdysseyListView{View=WF.View.Details},new UI.OdysseyTextBox{Multiline=true,WordWrap=false,ScrollBars=WF.ScrollBars.Both}})
        using(var form=new WF.Form())
        {
            form.ShowInTaskbar=false;form.StartPosition=WF.FormStartPosition.Manual;form.Location=new Point(-30000,-30000);form.ClientSize=new Size(300,220);content.Dock=WF.DockStyle.Fill;
            var list=content as WF.ListBox;var view=content as WF.ListView;var text=content as WF.TextBox;
            Action populate=delegate{
                if(list!=null){list.HorizontalExtent=900;for(int i=0;i<40;i++)list.Items.Add("Item "+i+new string('W',90));}
                if(view!=null){view.Columns.Add("Items",900);for(int i=0;i<40;i++)view.Items.Add("Item "+i);}
                if(text!=null){var lines=new string[40];for(int i=0;i<40;i++)lines[i]=new string('W',90);text.Text=String.Join("\r\n",lines);}
            };
            populate();var host=(UI.OdysseyScrollHost)UI.OdysseyScrollHost.Wrap(content);form.Controls.Add(host);form.Show();WF.Application.DoEvents();host.SyncFromContent();
            Rectangle stable=host.ViewportBounds;Check(host.VerticalBar.Enabled&&!host.HorizontalBar.Visible,"list/text overflow enables the vertical track: "+content.GetType().Name);
            if(list!=null){list.Items.Clear();list.HorizontalExtent=0;}if(view!=null){view.Items.Clear();view.Columns[0].Width=100;}if(text!=null)text.Clear();
            WF.Application.DoEvents();host.SyncFromContent();
            Check(host.VerticalBar.Visible&&!host.HorizontalBar.Visible&&!host.VerticalBar.Enabled&&!host.HorizontalBar.Enabled,"empty list/text keeps a disabled vertical bar: "+content.GetType().Name);
            Check(host.ViewportBounds==stable,"list/text viewport remains stable after overflow ends: "+content.GetType().Name);
        }
    }
    private static void AtomicPanelUpdates()
    {
        foreach(WF.ScrollableControl panel in new WF.ScrollableControl[]{new UI.OdysseyPanel(),new UI.OdysseyFlowLayoutPanel(),new UI.OdysseyTableLayoutPanel()})
        using(var form=new WF.Form())
        {
            form.ShowInTaskbar=false;form.StartPosition=WF.FormStartPosition.Manual;form.Location=new Point(-30000,-30000);form.ClientSize=new Size(300,240);
            panel.Dock=WF.DockStyle.Fill;panel.AutoScroll=true;panel.AutoScrollMinSize=new Size(280,320);
            var host=(UI.OdysseyScrollHost)UI.OdysseyScrollHost.Wrap(panel);form.Controls.Add(host);form.Show();WF.Application.DoEvents();host.SyncFromContent();
            foreach(int height in new[]{100,260,150,240})
            {
                IntPtr initialWindow=panel.Handle;
                host.BeginContentUpdate();host.BeginContentUpdate();
                try
                {
                    Check(WindowProperty(panel.Handle,"SysSetRedraw")!=IntPtr.Zero,"native drawing is suspended before changing the animated panel: "+panel.GetType().Name);
                    panel.AutoScrollMinSize=new Size(280,height);form.ClientSize=new Size(300,height+4);host.SyncFromContent();
                    host.EndContentUpdate();
                    Check(!NativeVisible(panel)&&WindowProperty(panel.Handle,"SysSetRedraw")!=IntPtr.Zero,"nested content update and native scrollbar styles do not enable drawing early: "+panel.GetType().Name);
                }
                finally{host.EndContentUpdate();}
                Check(NativeVisible(panel)&&panel.Visible&&panel.Handle==initialWindow&&WindowProperty(panel.Handle,"SysSetRedraw")==IntPtr.Zero,"content drawing is restored on the same window after a complete animation frame: "+panel.GetType().Name);
                Check(panel.ClientSize.Width>=host.ViewportBounds.Width&&panel.ClientSize.Height>=host.ViewportBounds.Height,"native bars are cropped before drawing resumes");
                Check(host.VerticalBar.Visible&&!host.HorizontalBar.Visible,"atomic update retains only the owned vertical track");
            }
            panel.Visible=false;host.BeginContentUpdate();host.EndContentUpdate();
            Check(!NativeVisible(panel)&&!panel.Visible,"ending an update never exposes previously hidden content");
        }
    }
    public static int Run(string directory)
    {
        assertions=0;var previous=UI.OdysseyControlSettings.Current;
        try
        {
            PanelThumbTracking();
            ScrollingChildPaint(directory);
            AnimatedOverflowThreshold();
            AtomicPanelUpdates();
            ListAndTextTransitions();
            using(var form=new WF.Form())
            {
                form.ShowInTaskbar=false;form.StartPosition=WF.FormStartPosition.Manual;form.Location=new Point(-30000,-30000);form.ClientSize=new Size(1000,560);
                var text=new UI.OdysseyRichTextBox{Dock=WF.DockStyle.None,WordWrap=false,ScrollBars=WF.RichTextBoxScrollBars.Both,Bounds=new Rectangle(10,10,290,240)};
                var tree=new UI.OdysseyTreeView{Dock=WF.DockStyle.None,RightToLeft=WF.RightToLeft.Yes,RightToLeftLayout=true,Bounds=new Rectangle(320,10,290,240)};
                var grid=new UI.OdysseyDataGrid{Dock=WF.DockStyle.None,RightToLeft=WF.RightToLeft.Yes,AllowUserToAddRows=false,AutoSizeColumnsMode=WF.DataGridViewAutoSizeColumnsMode.None,Bounds=new Rectangle(630,10,350,240)};
                for(int col=0;col<8;col++){grid.Columns.Add("Column"+col,"Column "+col);grid.Columns[col].Width=100;}
                for(int row=0;row<40;row++)grid.Rows.Add("Row "+row);
                for(int row=0;row<50;row++)tree.Nodes.Add("Track "+row+" "+new string('W',90));
                LongText(text);form.Controls.Add(UI.OdysseyScrollHost.Wrap(text));form.Controls.Add(UI.OdysseyScrollHost.Wrap(tree));form.Controls.Add(UI.OdysseyScrollHost.Wrap(grid));
                var textHost=UI.OdysseyScrollHost.Find(text);var treeHost=UI.OdysseyScrollHost.Find(tree);var gridHost=UI.OdysseyScrollHost.Find(grid);
                form.Show();WF.Application.DoEvents();
                foreach(int width in new[]{10,40,10})
                {
                    var preferences=previous.Copy();preferences.ScrollBarWidth=width;UI.OdysseyControlSettings.Apply(preferences);WF.Application.DoEvents();
                    textHost.SyncFromContent();treeHost.SyncFromContent();gridHost.SyncFromContent();
                    Bounds(textHost,width,"LTR text "+width,true);Bounds(treeHost,width,"RTL tree "+width,true);Bounds(gridHost,width,"RTL grid "+width,true);
                    Check(treeHost.VerticalBar.Right<=treeHost.ViewportBounds.Left,"RTL vertical bar occupies the left edge at width "+width);
                    Check(tree.RectangleToScreen(tree.ClientRectangle).Location==tree.Parent.RectangleToScreen(tree.Parent.ClientRectangle).Location,"RTL viewport preserves the first native content pixel at width "+width);

                    // A hidden tab must use the native grid model, not inherited
                    // Control.Visible, to reserve its configured scrollbar size.
                    gridHost.Visible=false;gridHost.Width=330;gridHost.SyncFromContent();
                    Check(NativeVisible(GridBar(grid,true))&&NativeVisible(GridBar(grid,false)),"hidden grid retains both native scrollbar models");
                    Rectangle hiddenView=gridHost.ViewportBounds,hiddenV=gridHost.VerticalBar.Bounds,hiddenH=gridHost.HorizontalBar.Bounds;
                    gridHost.Visible=true;gridHost.SyncFromContent();
                    Check(gridHost.ViewportBounds==hiddenView&&gridHost.VerticalBar.Bounds==hiddenV&&gridHost.HorizontalBar.Bounds==hiddenH,"showing a grid does not change the scrollbar width budget");
                    Bounds(gridHost,width,"shown RTL grid "+width,true);

                    // Overflow changes only enabled state, never the viewport.
                    Rectangle stableView=textHost.ViewportBounds,stableV=textHost.VerticalBar.Bounds,stableH=textHost.HorizontalBar.Bounds;
                    text.Text="short";textHost.SyncFromContent();
                    Check(textHost.VerticalBar.Visible&&!textHost.HorizontalBar.Visible&&!textHost.VerticalBar.Enabled&&!textHost.HorizontalBar.Enabled,"short text keeps only the disabled vertical bar visible");
                    Check(textHost.ViewportBounds==stableView&&textHost.VerticalBar.Bounds==stableV&&textHost.HorizontalBar.Bounds==stableH,"removing overflow preserves the viewport and scrollbar bounds");
                    int redraws=0;WF.InvalidateEventHandler invalidated=delegate{redraws++;};
                    textHost.Invalidated+=invalidated;textHost.VerticalBar.Invalidated+=invalidated;textHost.HorizontalBar.Invalidated+=invalidated;
                    for(int repeat=0;repeat<3;repeat++)textHost.SyncFromContent();
                    textHost.Invalidated-=invalidated;textHost.VerticalBar.Invalidated-=invalidated;textHost.HorizontalBar.Invalidated-=invalidated;
                    Check(redraws==0,"unchanged scrollbar synchronization requests no extra host or bar repaint");
                    LongText(text);textHost.SyncFromContent();Bounds(textHost,width,"new text overflow "+width,true);
                    Check(textHost.VerticalBar.Enabled&&!textHost.HorizontalBar.Visible&&textHost.ViewportBounds==stableView,"overflow enables the vertical bar without changing the viewport");
                    text.Enabled=false;textHost.SyncFromContent();Check(!textHost.VerticalBar.Enabled&&!textHost.HorizontalBar.Enabled,"disabled content disables both overflow bars");text.Enabled=true;textHost.SyncFromContent();
                    textHost.Size=new Size(245,170);textHost.SyncFromContent();Bounds(textHost,width,"resized text overflow "+width,true);
                    textHost.Size=new Size(290,240);textHost.SyncFromContent();
                    Rectangle treeView=treeHost.ViewportBounds,gridView=gridHost.ViewportBounds;
                    tree.Nodes.Clear();grid.Rows.Clear();foreach(WF.DataGridViewColumn column in grid.Columns)column.Width=20;
                    treeHost.SyncFromContent();gridHost.SyncFromContent();
                    foreach(var host in new[]{treeHost,gridHost})Check(host.VerticalBar.Visible&&!host.HorizontalBar.Visible&&!host.VerticalBar.Enabled&&!host.HorizontalBar.Enabled,"empty RTL content retains disabled bars");
                    Check(treeHost.ViewportBounds==treeView&&gridHost.ViewportBounds==gridView,"RTL tree and grid keep the same viewport without overflow");
                    for(int row=0;row<50;row++)tree.Nodes.Add("Track "+row+" "+new string('W',90));
                    foreach(WF.DataGridViewColumn column in grid.Columns)column.Width=100;for(int row=0;row<40;row++)grid.Rows.Add("Row "+row);
                    treeHost.SyncFromContent();gridHost.SyncFromContent();
                    Check(treeHost.VerticalBar.Enabled&&!treeHost.HorizontalBar.Visible&&gridHost.VerticalBar.Enabled&&!gridHost.HorizontalBar.Visible,"RTL overflow re-enables scrolling");
                }
                Directory.CreateDirectory(directory);
                using(var image=new Bitmap(form.ClientSize.Width,form.ClientSize.Height)){form.DrawToBitmap(image,form.ClientRectangle);image.Save(Path.Combine(directory,"scrollbar-metrics.png"));}
            }
        }
        finally{UI.OdysseyControlSettings.Apply(previous);}
        return assertions;
    }
}
