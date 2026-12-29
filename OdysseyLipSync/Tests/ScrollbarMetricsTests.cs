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
    private static int assertions;
    private static void Check(bool value,string message){if(!value)throw new Exception(message);assertions++;}
    private static bool NativeVisible(WF.Control control){return control.IsHandleCreated&&(Style(control.Handle,-16)&0x10000000)!=0;}
    private static WF.ScrollBar GridBar(WF.DataGridView grid,bool vertical)
    {
        return (WF.ScrollBar)typeof(WF.DataGridView).GetProperty(vertical?"VerticalScrollBar":"HorizontalScrollBar",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(grid,null);
    }
    private static void Bounds(UI.OdysseyScrollHost host,int width,string name,bool both)
    {
        int scaled=UI.OdysseyThemeManager.Scale(host,width);Rectangle view=host.ViewportBounds;
        Check(host.ClientRectangle.Contains(view),name+" viewport stays inside its host");
        if(both)Check(host.VerticalBar.Visible&&host.HorizontalBar.Visible,name+" exposes both native scroll axes");
        if(host.VerticalBar.Visible)
        {
            Check(host.VerticalBar.Width==scaled&&host.ClientRectangle.Contains(host.VerticalBar.Bounds),name+" vertical bar honors the configured width without clipping");
            Check(!view.IntersectsWith(host.VerticalBar.Bounds),name+" vertical bar does not cover content");
        }
        if(host.HorizontalBar.Visible)
        {
            Check(host.HorizontalBar.Height==scaled&&host.ClientRectangle.Contains(host.HorizontalBar.Bounds),name+" horizontal bar honors the configured width without clipping");
            Check(!view.IntersectsWith(host.HorizontalBar.Bounds),name+" horizontal bar does not cover content");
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
        }
    }
    public static int Run(string directory)
    {
        assertions=0;var previous=UI.OdysseyControlSettings.Current;
        try
        {
            PanelThumbTracking();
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
                foreach(int width in new[]{12,40,12})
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

                    // Force both disappearance and appearance in one explicit
                    // synchronization, without relying on later paint events.
                    text.Text="short";textHost.SyncFromContent();
                    Check(!textHost.VerticalBar.Visible&&!textHost.HorizontalBar.Visible,"short text releases both scrollbars");
                    LongText(text);textHost.SyncFromContent();Bounds(textHost,width,"new text overflow "+width,true);
                    textHost.Size=new Size(245,170);textHost.SyncFromContent();Bounds(textHost,width,"resized text overflow "+width,true);
                    textHost.Size=new Size(290,240);textHost.SyncFromContent();
                }
                Directory.CreateDirectory(directory);
                using(var image=new Bitmap(form.ClientSize.Width,form.ClientSize.Height)){form.DrawToBitmap(image,form.ClientRectangle);image.Save(Path.Combine(directory,"scrollbar-metrics.png"));}
            }
        }
        finally{UI.OdysseyControlSettings.Apply(previous);}
        return assertions;
    }
}
