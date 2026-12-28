// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using WF = System.Windows.Forms;
using UI = OdysseyLipSync.UI;

internal static class CustomControlInputTests
{
    [StructLayout(LayoutKind.Sequential)]
    private struct NativeGeometry
    {
        public int Size, Left, Top, Right, Bottom, Arrow, ThumbStart, ThumbEnd, Reserved;
        public uint State, First, Before, Thumb, After, Last;
    }
    [DllImport("user32.dll", EntryPoint="SendMessageW")]
    private static extern IntPtr SendMessage(IntPtr window,int message,IntPtr parameter,IntPtr data);
    [DllImport("user32.dll")]
    private static extern bool GetScrollBarInfo(IntPtr window,int id,ref NativeGeometry geometry);
    [DllImport("user32.dll")]
    private static extern bool GetClientRect(IntPtr window,out Rectangle rectangle);
    [DllImport("dwmapi.dll")]
    private static extern int DwmFlush();
    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr window,int attribute,ref int value,int size);
    private static int assertions;
    private static void Check(bool condition,string description)
    { ++assertions; if(!condition)throw new Exception(description); }
    private static IntPtr Coordinates(Point point)
    { return new IntPtr((point.X&65535)|((point.Y&65535)<<16)); }
    private static Point Center(Rectangle bounds)
    { return new Point(bounds.Left+bounds.Width/2,bounds.Top+bounds.Height/2); }
    private static void Mouse(WF.Control control,int message,Point point)
    { SendMessage(control.Handle,message,message==0x202?IntPtr.Zero:new IntPtr(1),Coordinates(point)); }
    private static void Click(WF.Control control,Point point)
    { Mouse(control,0x201,point);Mouse(control,0x202,point); }
    private static void Key(WF.Control control,WF.Keys key)
    { SendMessage(control.Handle,0x100,new IntPtr((int)key),IntPtr.Zero);SendMessage(control.Handle,0x101,new IntPtr((int)key),IntPtr.Zero); }
    private static void Pump(){WF.Application.DoEvents();}

    public static int Run(string directory)
    {
        assertions=0;Directory.CreateDirectory(directory);
        string previous=UI.OdysseyThemeManager.Preset;
        try
        {
            foreach(string theme in new[]{"Light","Dark"})
            {
                UI.OdysseyThemeManager.SetPreset(theme);
                using(var host=new WF.Form())
                {
                    host.ShowInTaskbar=false;host.StartPosition=WF.FormStartPosition.Manual;
                    host.Location=new Point(-30000,-30000);host.ClientSize=new Size(820,650);
                    UI.OdysseyThemeManager.Apply(host);host.Show();Pump();
                    // These explicit sizes exercise component hit geometry at the layout sizes
                    // used for 96, 144 and 192 DPI, without changing the process DPI context.
                    foreach(int dpi in new[]{96,144,192})
                    {
                        ExerciseBar(host,new UI.OdysseyHScrollBar(),false,dpi,theme);
                        ExerciseBar(host,new UI.OdysseyVScrollBar(),true,dpi,theme);
                    }
                    ExerciseGrid(host,directory,theme);
                    ExerciseEmbedded(host,directory,theme);
                }
                ExerciseScreenplay(directory,theme);
            }
        }
        finally{UI.OdysseyThemeManager.SetPreset(previous);}
        return assertions;
    }
    private static void ExerciseBar(WF.Form host,WF.ScrollBar bar,bool vertical,int dpi,string theme)
    {
        string name=theme+" "+dpi+" "+(vertical?"vertical":"horizontal");
        using(bar)
        {
            bar.Minimum=10;bar.Maximum=109;bar.LargeChange=10;bar.SmallChange=1;bar.Value=40;
            bar.SetBounds(14,14,vertical?20*dpi/96:230*dpi/96,vertical?230*dpi/96:20*dpi/96);
            host.Controls.Add(bar);UI.OdysseyThemeManager.Apply(bar);bar.CreateControl();Pump();
            var geometry=UI.OdysseyScrollbarArtwork.Geometry(bar);
            var native=new NativeGeometry();native.Size=60;
            Check(GetScrollBarInfo(bar.Handle,-4,ref native),name+" native scrollbar geometry available");
            Check((vertical?geometry.FirstArrow.Height:geometry.FirstArrow.Width)==native.Arrow,name+" arrow hit area matches native geometry");
            Check((vertical?geometry.Thumb.Top:geometry.Thumb.Left)==native.ThumbStart,name+" thumb start matches native geometry");
            Check((vertical?geometry.Thumb.Height:geometry.Thumb.Width)==native.ThumbEnd-native.ThumbStart,name+" thumb extent matches native geometry");
            Check(geometry.FirstArrow.IntersectsWith(geometry.Thumb)==false&&geometry.LastArrow.IntersectsWith(geometry.Thumb)==false,name+" hit regions do not overlap arrows and thumb");
            var events=new List<WF.ScrollEventType>();int changes=0;
            bar.Scroll+=delegate(object sender,WF.ScrollEventArgs e){events.Add(e.Type);};
            bar.ValueChanged+=delegate{changes++;};
            Click(bar,Center(geometry.FirstArrow));
            Check(bar.Value==39&&changes==1,name+" first-arrow hit decrements exactly once; value="+bar.Value+", changes="+changes+", events="+String.Join(",",events.ConvertAll(delegate(WF.ScrollEventType e){return e.ToString();}).ToArray()));
            Check(Exact(events,WF.ScrollEventType.SmallDecrement,WF.ScrollEventType.EndScroll),name+" first-arrow event sequence has no duplicate movement");
            events.Clear();changes=0;
            Click(bar,Center(UI.OdysseyScrollbarArtwork.Geometry(bar).LastArrow));
            Check(bar.Value==40&&changes==1,name+" last-arrow hit increments exactly once");
            Check(Exact(events,WF.ScrollEventType.SmallIncrement,WF.ScrollEventType.EndScroll),name+" last-arrow event sequence has no duplicate movement");
            geometry=UI.OdysseyScrollbarArtwork.Geometry(bar);
            Point after=vertical?new Point(geometry.Track.Left+geometry.Track.Width/2,geometry.Track.Bottom-2):new Point(geometry.Track.Right-2,geometry.Track.Top+geometry.Track.Height/2);
            events.Clear();changes=0;Click(bar,after);
            Check(bar.Value==50&&changes==1,name+" track hit pages once");
            Check(Exact(events,WF.ScrollEventType.LargeIncrement,WF.ScrollEventType.EndScroll),name+" page event sequence has no duplicate movement");
            bar.Value=40;events.Clear();changes=0;geometry=UI.OdysseyScrollbarArtwork.Geometry(bar);
            Point grip=Center(geometry.Thumb);
            Point end=vertical?new Point(grip.X,geometry.Track.Bottom-geometry.Thumb.Height+(grip.Y-geometry.Thumb.Top)):new Point(geometry.Track.Right-geometry.Thumb.Width+(grip.X-geometry.Thumb.Left),grip.Y);
            Mouse(bar,0x201,grip);Check(bar.Capture,name+" thumb owns pointer capture");Mouse(bar,0x200,end);Mouse(bar,0x202,end);
            Check(bar.Value==100&&changes==1&&!bar.Capture,name+" drag clamps at reachable maximum and releases capture");
            Check(Exact(events,WF.ScrollEventType.ThumbTrack,WF.ScrollEventType.ThumbPosition,WF.ScrollEventType.EndScroll),name+" drag emits one track and one commit");
            events.Clear();changes=0;Key(bar,WF.Keys.Home);
            Check(bar.Value==10&&changes==1&&Exact(events,WF.ScrollEventType.First,WF.ScrollEventType.EndScroll),name+" Home reaches minimum once; value="+bar.Value+", changes="+changes+", events="+String.Join(",",events.ConvertAll(delegate(WF.ScrollEventType e){return e.ToString();}).ToArray()));
            events.Clear();changes=0;Key(bar,WF.Keys.End);
            Check(bar.Value==100&&changes==1&&Exact(events,WF.ScrollEventType.Last,WF.ScrollEventType.EndScroll),name+" End reaches page-adjusted maximum once");
            bar.Value=40;events.Clear();changes=0;Key(bar,WF.Keys.PageDown);
            Check(bar.Value==50&&changes==1&&Exact(events,WF.ScrollEventType.LargeIncrement,WF.ScrollEventType.EndScroll),name+" PageDown retains one value event");
            events.Clear();changes=0;Key(bar,vertical?WF.Keys.Up:WF.Keys.Left);
            Check(bar.Value==49&&changes==1&&Exact(events,WF.ScrollEventType.SmallDecrement,WF.ScrollEventType.EndScroll),name+" arrow key retains one value event");
            bar.Value=60;events.Clear();changes=0;
            int wheelLines=WF.SystemInformation.MouseWheelScrollLines;
            SendMessage(bar.Handle,0x20A,new IntPtr(120<<16),Coordinates(bar.PointToScreen(Center(bar.ClientRectangle))));
            int expected=wheelLines==-1?50:Math.Max(10,60-Math.Max(0,wheelLines));
            Check(bar.Value==expected&&changes==(expected==60?0:1),name+" wheel respects system line or page setting; value="+bar.Value+", expected="+expected+", changes="+changes);
            bar.Value=40;events.Clear();changes=0;geometry=UI.OdysseyScrollbarArtwork.Geometry(bar);Mouse(bar,0x201,Center(geometry.Thumb));
            bar.Enabled=false;Pump();
            Check(!bar.Capture&&bar.Value==40,name+" disabling cancels pointer capture without movement");
            int stoppedEvents=events.Count;Click(bar,Center(geometry.LastArrow));Key(bar,WF.Keys.End);
            Check(bar.Value==40&&events.Count==stoppedEvents,name+" disabled input cannot scroll");
            bar.Enabled=true;events.Clear();geometry=UI.OdysseyScrollbarArtwork.Geometry(bar);Mouse(bar,0x201,Center(geometry.Thumb));bar.Capture=false;
            Check(Exact(events,WF.ScrollEventType.ThumbPosition,WF.ScrollEventType.EndScroll),name+" capture loss commits exactly once");
            bar.GetType().GetMethod("RecreateHandle",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(bar,null);Pump();
            bar.Value=40;events.Clear();changes=0;Key(bar,vertical?WF.Keys.Down:WF.Keys.Right);
            Check(bar.Value==41&&changes==1,name+" recreated handle preserves range and one input event");
            WF.ScrollEventHandler constrain=delegate(object sender,WF.ScrollEventArgs e){if(e.Type==WF.ScrollEventType.SmallIncrement)e.NewValue=e.OldValue;};
            bar.Scroll+=constrain;events.Clear();changes=0;Key(bar,vertical?WF.Keys.Down:WF.Keys.Right);bar.Scroll-=constrain;
            Check(bar.Value==41&&changes==0&&Exact(events,WF.ScrollEventType.SmallIncrement,WF.ScrollEventType.EndScroll),name+" application Scroll handler can constrain the proposed value");
            using(var image=new Bitmap(bar.Width,bar.Height))bar.DrawToBitmap(image,bar.ClientRectangle);
            host.Controls.Remove(bar);
        }
    }
    private static bool Exact(List<WF.ScrollEventType> events,params WF.ScrollEventType[] expected)
    {if(events.Count!=expected.Length)return false;for(int i=0;i<events.Count;i++)if(events[i]!=expected[i])return false;return true;}
    private static void ExerciseGrid(WF.Form host,string directory,string theme)
    {
        WF.ScrollBar disposedHorizontal=null,disposedVertical=null;
        using(var grid=new UI.OdysseyGridView())
        {
            grid.AllowUserToAddRows=false;grid.SetBounds(12,12,780,550);grid.RowHeadersVisible=false;
            for(int i=0;i<8;i++){int column=grid.Columns.Add("Column"+i,"Column "+i);grid.Columns[column].Width=180;}
            for(int i=0;i<90;i++){grid.Rows.Add("Row "+i);grid.Rows[i].Height=20+(i%3)*3;}
            host.Controls.Add(grid);UI.OdysseyThemeManager.Apply(grid);Pump();
            WF.HScrollBar horizontal=null;WF.VScrollBar vertical=null;
            foreach(WF.Control child in grid.Controls){if(child is WF.HScrollBar)horizontal=(WF.HScrollBar)child;if(child is WF.VScrollBar)vertical=(WF.VScrollBar)child;}
            Check(horizontal is UI.OdysseyHScrollBar&&vertical is UI.OdysseyVScrollBar,theme+" grid owns actual custom scrollbar children");
            Check(horizontal.Visible&&vertical.Visible,theme+" grid native layout exposes both custom scrollbars");
            int scrolls=0;grid.Scroll+=delegate{scrolls++;};
            Click(vertical,Center(UI.OdysseyScrollbarArtwork.Geometry(vertical).LastArrow));Pump();
            Check(grid.FirstDisplayedScrollingRowIndex>0&&scrolls==1,theme+" grid vertical component scrolls one row through native event handlers");
            int oldOffset=grid.HorizontalScrollingOffset;scrolls=0;
            Click(horizontal,Center(UI.OdysseyScrollbarArtwork.Geometry(horizontal).LastArrow));Pump();
            Check(grid.HorizontalScrollingOffset>oldOffset&&scrolls==1,theme+" grid horizontal component scrolls once through native event handlers");
            grid.FirstDisplayedScrollingRowIndex=55;Pump();
            Check(vertical.Value>vertical.Minimum,theme+" grid programmatic row scrolling updates its custom thumb");
            int before=grid.FirstDisplayedScrollingRowIndex;grid.Focus();
            SendMessage(grid.Handle,0x20A,new IntPtr(120<<16),Coordinates(grid.PointToScreen(new Point(100,100))));Pump();
            Check(WF.SystemInformation.MouseWheelScrollLines==0||grid.FirstDisplayedScrollingRowIndex<before,theme+" grid native mouse wheel remains connected; before="+before+", after="+grid.FirstDisplayedScrollingRowIndex);
            grid.CurrentCell=grid.Rows[grid.FirstDisplayedScrollingRowIndex].Cells[0];grid.BeginEdit(false);
            Check(grid.IsCurrentCellInEditMode,theme+" custom grid scrollbar ownership preserves native cell editing");grid.EndEdit();
            using(var screenshot=new Bitmap(grid.Width,grid.Height))
            {
                grid.DrawToBitmap(screenshot,grid.ClientRectangle);
                Check(screenshot.GetPixel(vertical.Left+vertical.Width/2,horizontal.Top+horizontal.Height/2).ToArgb()==grid.BackgroundColor.ToArgb(),theme+" grid scrollbar intersection uses the theme surface");
                screenshot.Save(Path.Combine(directory,"custom-input-grid-"+theme+".png"));
            }
            disposedHorizontal=horizontal;disposedVertical=vertical;host.Controls.Remove(grid);
        }
        Check(disposedHorizontal.IsDisposed&&disposedVertical.IsDisposed,theme+" grid disposes both owned custom scrollbars");
    }
    private static void ExerciseEmbedded(WF.Form host,string directory,string theme)
    {
        using(var tree=new UI.OdysseyTreeView())using(var list=new UI.OdysseyListView())
        {
            tree.Dock=WF.DockStyle.None;tree.SetBounds(12,12,380,500);tree.CheckBoxes=true;
            for(int i=0;i<100;i++)tree.Nodes.Add("Tree item "+i+" with a long label to retain horizontal scrolling");
            list.View=WF.View.Details;list.FullRowSelect=true;list.SetBounds(410,12,390,500);list.Columns.Add("Name",460);list.Columns.Add("Value",130);
            for(int i=0;i<100;i++){var item=new WF.ListViewItem("List item "+i);item.SubItems.Add(i.ToString());list.Items.Add(item);}
            host.Controls.Add(tree);host.Controls.Add(list);UI.OdysseyThemeManager.Apply(host);Pump();
            tree.SelectedNode=tree.Nodes[75];tree.SelectedNode.EnsureVisible();list.Items[75].Selected=true;list.EnsureVisible(75);Pump();
            Check(tree.TopNode.Index>0,theme+" derived tree retains native EnsureVisible scrolling");
            Check(list.TopItem!=null&&list.TopItem.Index>0,theme+" derived list retains native EnsureVisible scrolling");
            var treeGeometry=new NativeGeometry();treeGeometry.Size=60;var listGeometry=new NativeGeometry();listGeometry.Size=60;
            Check(GetScrollBarInfo(tree.Handle,-5,ref treeGeometry)&&(treeGeometry.State&0x18000)==0,theme+" tree native embedded vertical hit geometry remains visible");
            Check(GetScrollBarInfo(list.Handle,-5,ref listGeometry)&&(listGeometry.State&0x18000)==0,theme+" list native embedded vertical hit geometry remains visible");
            Rectangle label=tree.SelectedNode.Bounds;Point center=Center(label);
            Check(tree.GetNodeAt(center)==tree.SelectedNode,theme+" tree row hit area remains aligned after scrolling");
            Rectangle listLabel=list.Items[75].GetBounds(WF.ItemBoundsPortion.Label);
            Check(list.GetItemAt(listLabel.Left+4,listLabel.Top+listLabel.Height/2)==list.Items[75],theme+" list row hit area remains aligned after scrolling");
            var selectedTree=tree.SelectedNode;var clientTree=tree.ClientSize;var clientList=list.ClientSize;
            for(int i=0;i<8;i++){SendMessage(tree.Handle,0x85,new IntPtr(1),IntPtr.Zero);SendMessage(list.Handle,0x85,new IntPtr(1),IntPtr.Zero);}
            Check(tree.SelectedNode==selectedTree&&list.Items[75].Selected,theme+" repeated buffered frame paint preserves selection");
            Check(tree.ClientSize==clientTree&&list.ClientSize==clientList,theme+" repeated frame paint preserves native client and hit bounds");
            list.Columns[0].Width=130;list.Columns[1].Width=80;Pump();list.Refresh();
            Rectangle header=Rectangle.Empty;IntPtr headerWindow=SendMessage(list.Handle,0x101F,IntPtr.Zero,IntPtr.Zero);
            Check(headerWindow!=IntPtr.Zero&&GetClientRect(headerWindow,out header),theme+" native list header remains available for resizing");
            Point clientOrigin=list.PointToScreen(Point.Empty),windowOrigin=host.PointToScreen(list.Location);
            using(var headerImage=new Bitmap(list.Width,list.Height))
            {
                list.DrawToBitmap(headerImage,list.ClientRectangle);
                Color emptyFace=headerImage.GetPixel(clientOrigin.X-windowOrigin.X+list.ClientSize.Width-10,clientOrigin.Y-windowOrigin.Y+header.Height/2);
                Check(emptyFace.ToArgb()==list.BackColor.ToArgb(),theme+" unused native header face matches theme background; actual="+emptyFace+", expected="+list.BackColor);
            }
            using(var screenshot=new Bitmap(host.ClientSize.Width,host.ClientSize.Height))
            {host.DrawToBitmap(screenshot,host.ClientRectangle);screenshot.Save(Path.Combine(directory,"custom-input-embedded-"+theme+".png"));}
            host.Controls.Remove(tree);host.Controls.Remove(list);
        }
    }
    private static void ExerciseScreenplay(string directory,string theme)
    {
        using(var host=new WF.Form())using(var tabs=new UI.OdysseyTabControl())using(var reader=new OdysseyLipSync.Controls.ScreenplayReadingControl())
        {
            host.ShowInTaskbar=false;host.TopMost=true;host.StartPosition=WF.FormStartPosition.Manual;
            var area=WF.Screen.PrimaryScreen.WorkingArea;host.Location=new Point(area.Left+30,area.Top+30);host.ClientSize=new Size(720,420);
            host.Text="Screenplay scrollbar verification";tabs.Dock=WF.DockStyle.Fill;
            var page=new WF.TabPage("Screenplay");page.Padding=new WF.Padding(2);page.Controls.Add(reader);tabs.TabPages.Add(page);tabs.TabPages.Add("Dialogue Sync");host.Controls.Add(tabs);
            UI.OdysseyThemeManager.Apply(host);
            var text=new StringBuilder();for(int i=0;i<100;i++)text.AppendLine("[section] SCENE "+i+"\n[speaker] ALEX\n[speech] Formatted screenplay paragraph "+i+" verifies the read-only borderless reader scrollbar.\n[action] The scene continues.");
            var palette=UI.OdysseyThemeManager.Palette;
            var prepared=OdysseyLipSync.Controls.ScreenplayReadingControl.Prepare(text.ToString(),new[]{palette.Text,palette.Accent,palette.Muted,palette.Panel});
            prepared.Dialogue=new Dictionary<string,Tuple<int,int>>();prepared.Dialogue["follow"]=Tuple.Create(prepared.Speech[80].Item3,prepared.Speech[80].Item4);
            reader.Install(prepared);int noTransition=1;DwmSetWindowAttribute(host.Handle,3,ref noTransition,4);host.Show();reader.Focus();Pump();
            Check(reader.BorderStyle==WF.BorderStyle.None&&reader.ReadOnly&&reader.WordWrap,theme+" live reader uses actual borderless formatted configuration");
            VerifyLiveReader(reader,directory,theme,"initial");
            reader.Select(reader.TextLength*2/3,0);reader.ScrollToCaret();Pump();
            VerifyLiveReader(reader,directory,theme,"caret");
            Check(reader.HighlightDialogue("follow"),theme+" live screenplay follows the real dialogue centering path");Pump();
            VerifyLiveReader(reader,directory,theme,"follow");
            SendMessage(reader.Handle,0x20A,new IntPtr(unchecked(-120<<16)),Coordinates(reader.PointToScreen(new Point(100,100))));Pump();
            VerifyLiveReader(reader,directory,theme,"wheel");
            var bar=new NativeGeometry();bar.Size=60;GetScrollBarInfo(reader.Handle,-5,ref bar);
            SendMessage(reader.Handle,0xA0,new IntPtr(7),Coordinates(new Point((bar.Left+bar.Right)/2,bar.Top+bar.Arrow/2)));Pump();
            VerifyLiveReader(reader,directory,theme,"hover");
            SendMessage(reader.Handle,0x115,new IntPtr(1),IntPtr.Zero);Pump();
            VerifyLiveReader(reader,directory,theme,"scroll");
            host.ClientSize=new Size(840,490);Pump();
            VerifyLiveReader(reader,directory,theme,"resize");
            host.Close();
        }
    }
    private static void VerifyLiveReader(OdysseyLipSync.Controls.ScreenplayReadingControl reader,string directory,string theme,string stage)
    {
        var native=new NativeGeometry();native.Size=60;
        Check(GetScrollBarInfo(reader.Handle,-5,ref native)&&(native.State&0x18000)==0,theme+" live reader scrollbar geometry visible after "+stage);
        Point origin=reader.Parent.PointToScreen(reader.Location);
        Rectangle bar=Rectangle.FromLTRB(native.Left-origin.X,native.Top-origin.Y,native.Right-origin.X,native.Bottom-origin.Y);
        using(var expected=new Bitmap(reader.Width,reader.Height))using(var actual=new Bitmap(reader.Width,reader.Height))
        {
            using(var graphics=Graphics.FromImage(expected))
            {
                graphics.Clear(reader.BackColor);IntPtr dc=graphics.GetHdc();
                try{UI.OdysseyScrollbarArtwork.PaintEmbedded(reader,dc,false);}finally{graphics.ReleaseHdc(dc);}
            }
            // Capture the composed visible control: WM_PRINT alone concealed the old black transfer.
            DwmFlush();using(var graphics=Graphics.FromImage(actual))graphics.CopyFromScreen(origin,Point.Empty,reader.Size);
            int matches=0,total=0,ink=0;
            for(int y=bar.Top;y<bar.Bottom;y++)for(int x=bar.Left;x<bar.Right;x++)
            {
                Color wanted=expected.GetPixel(x,y),seen=actual.GetPixel(x,y);total++;
                if(Math.Abs(wanted.R-seen.R)<=4&&Math.Abs(wanted.G-seen.G)<=4&&Math.Abs(wanted.B-seen.B)<=4)matches++;
                if(wanted.ToArgb()!=reader.BackColor.ToArgb())ink++;
            }
            actual.Save(Path.Combine(directory,"custom-input-screenplay-"+theme+"-"+stage+".png"));
            Check(ink>bar.Height,theme+" live reader expected scrollbar includes track, arrows and thumb after "+stage);
            Check(matches>=total*98/100,theme+" live reader paints actual scrollbar pixels after "+stage+"; matched="+matches+"/"+total);
        }
    }
}
