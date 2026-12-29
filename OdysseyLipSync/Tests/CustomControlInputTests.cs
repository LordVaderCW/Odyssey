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
    [DllImport("user32.dll", EntryPoint="SendMessageW")]
    private static extern IntPtr SendMessage(IntPtr window,int message,IntPtr parameter,IntPtr data);
    [DllImport("user32.dll")]
    private static extern bool GetClientRect(IntPtr window,out Rectangle rectangle);
    [DllImport("user32.dll")]
    private static extern bool SetCursorPos(int x,int y);
    [DllImport("user32.dll")]
    private static extern IntPtr WindowFromPoint(Point point);
    [DllImport("user32.dll")]
    private static extern void mouse_event(uint flags,uint x,uint y,uint data,UIntPtr extra);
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
    private static void PumpFor(int milliseconds){var timer=System.Diagnostics.Stopwatch.StartNew();do{Pump();System.Threading.Thread.Sleep(2);}while(timer.ElapsedMilliseconds<milliseconds);}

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
                    ExerciseBufferedList(host,theme);
                }
                ExerciseScreenplay(directory,theme);
            }
            assertions+=CustomComboInputTests.Run(directory);
        }
        finally{UI.OdysseyThemeManager.SetPreset(previous);}
        return assertions;
    }
    private static void ExerciseBar(WF.Form host,UI.OdysseyScrollBar bar,bool vertical,int dpi,string theme)
    {
        string name=theme+" "+dpi+" "+(vertical?"vertical":"horizontal");
        using(bar)
        {
            bar.Minimum=10;bar.Maximum=109;bar.LargeChange=10;bar.SmallChange=1;bar.Value=40;
            bar.SetBounds(14,14,vertical?20*dpi/96:230*dpi/96,vertical?230*dpi/96:20*dpi/96);
            host.Controls.Add(bar);UI.OdysseyThemeManager.Apply(bar);bar.CreateControl();Pump();
            var geometry=UI.OdysseyScrollbarArtwork.Geometry(bar);
            Check(!typeof(WF.ScrollBar).IsAssignableFrom(bar.GetType()),name+" scrollbar owns its window and input independently of native SCROLLBAR painting");
            Check(geometry.Bounds==bar.ClientRectangle&&geometry.Bounds.Contains(geometry.FirstArrow)&&geometry.Bounds.Contains(geometry.LastArrow)&&geometry.Track.Contains(geometry.Thumb),name+" artwork and input rectangles remain inside the control");
            Check((vertical?geometry.FirstArrow.Bottom:geometry.FirstArrow.Right)==(vertical?geometry.Track.Top:geometry.Track.Left)&&(vertical?geometry.Track.Bottom:geometry.Track.Right)==(vertical?geometry.LastArrow.Top:geometry.LastArrow.Left),name+" arrows and track partition the entire scroll axis without gaps");
            int travel=(vertical?geometry.Track.Height-geometry.Thumb.Height:geometry.Track.Width-geometry.Thumb.Width);
            int thumbOffset=(vertical?geometry.Thumb.Top-geometry.Track.Top:geometry.Thumb.Left-geometry.Track.Left);
            Check(Math.Abs(thumbOffset-travel*(bar.Value-bar.Minimum)/(double)(bar.ReachableMaximum-bar.Minimum))<=1,name+" displayed thumb represents the current page-adjusted value");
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
            bar.Value=40;events.Clear();geometry=UI.OdysseyScrollbarArtwork.Geometry(bar);grip=Center(geometry.Thumb);
            Mouse(bar,0x201,grip);Point middle=Center(geometry.Track);Mouse(bar,0x200,middle);int heldValue=bar.Value,heldEvents=events.Count;
            var pause=System.Diagnostics.Stopwatch.StartNew();while(pause.ElapsedMilliseconds<300){Pump();System.Threading.Thread.Sleep(2);}
            Check(bar.Capture&&bar.Value==heldValue&&events.Count==heldEvents,name+" stationary thumb drag stays captured without repeated movement or animation");
            Mouse(bar,0x202,middle);events.Clear();heldValue=bar.Value;
            SendMessage(bar.Handle,0x200,IntPtr.Zero,Coordinates(Center(geometry.LastArrow)));Pump();
            Check(!bar.Capture&&bar.Value==heldValue&&events.Count==0,name+" hovering a scrollbar cannot move its thumb");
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
        UI.OdysseyScrollBar disposedHorizontal=null,disposedVertical=null;
        using(var grid=new UI.OdysseyGridView())
        {
            grid.AllowUserToAddRows=false;grid.SetBounds(12,12,780,550);grid.RowHeadersVisible=false;
            for(int i=0;i<8;i++){int column=grid.Columns.Add("Column"+i,"Column "+i);grid.Columns[column].Width=180;}
            for(int i=0;i<90;i++){grid.Rows.Add("Row "+i);grid.Rows[i].Height=20+(i%3)*3;}
            using(var scrollHost=(UI.OdysseyScrollHost)UI.OdysseyScrollHost.Wrap(grid))
            {
            host.Controls.Add(scrollHost);UI.OdysseyThemeManager.Apply(scrollHost);Pump();scrollHost.SyncFromContent();Pump();
            var horizontal=scrollHost.HorizontalBar;var vertical=scrollHost.VerticalBar;
            Check(horizontal.Parent==scrollHost&&vertical.Parent==scrollHost,theme+" grid host owns both custom scrollbar peers");
            Check(!horizontal.Visible&&vertical.Visible,theme+" grid exposes only the vertical scrollbar");
            int scrolls=0;grid.Scroll+=delegate{scrolls++;};
            Click(vertical,Center(UI.OdysseyScrollbarArtwork.Geometry(vertical).LastArrow));Pump();
            Check(grid.FirstDisplayedScrollingRowIndex>0&&scrolls==1,theme+" grid vertical component scrolls one row through native event handlers");
            int oldOffset=grid.HorizontalScrollingOffset;scrolls=0;
            grid.HorizontalScrollingOffset=oldOffset+30;Pump();scrollHost.SyncFromContent();
            Check(grid.HorizontalScrollingOffset>oldOffset&&horizontal.Value==grid.HorizontalScrollingOffset&&scrolls>0,theme+" hidden horizontal model follows programmatic grid scrolling; offset="+grid.HorizontalScrollingOffset+", model="+horizontal.Value+", events="+scrolls);
            grid.FirstDisplayedScrollingRowIndex=55;Pump();
            Check(vertical.Value>vertical.Minimum,theme+" grid programmatic row scrolling updates its custom thumb");
            int before=grid.FirstDisplayedScrollingRowIndex;grid.Focus();
            SendMessage(grid.Handle,0x20A,new IntPtr(120<<16),Coordinates(grid.PointToScreen(new Point(100,100))));Pump();
            Check(WF.SystemInformation.MouseWheelScrollLines==0||grid.FirstDisplayedScrollingRowIndex<before,theme+" grid native mouse wheel remains connected; before="+before+", after="+grid.FirstDisplayedScrollingRowIndex);
            grid.CurrentCell=grid.Rows[grid.FirstDisplayedScrollingRowIndex].Cells[0];grid.BeginEdit(false);
            Check(grid.IsCurrentCellInEditMode,theme+" custom grid scrollbar ownership preserves native cell editing");grid.EndEdit();
            using(var screenshot=new Bitmap(scrollHost.Width,scrollHost.Height))
            {
                scrollHost.DrawToBitmap(screenshot,scrollHost.ClientRectangle);
                Check(horizontal.Bounds.IsEmpty&&scrollHost.ViewportBounds.Bottom>=scrollHost.ClientSize.Height-4,theme+" grid reserves no horizontal scrollbar intersection or bottom gap");
                screenshot.Save(Path.Combine(directory,"custom-input-grid-"+theme+".png"));
            }
            disposedHorizontal=horizontal;disposedVertical=vertical;host.Controls.Remove(scrollHost);
            }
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
            using(var treeHost=(UI.OdysseyScrollHost)UI.OdysseyScrollHost.Wrap(tree))using(var listHost=(UI.OdysseyScrollHost)UI.OdysseyScrollHost.Wrap(list))
            {
            host.Controls.Add(treeHost);host.Controls.Add(listHost);UI.OdysseyThemeManager.Apply(host);Pump();
            tree.SelectedNode=tree.Nodes[75];tree.SelectedNode.EnsureVisible();list.Items[75].Selected=true;list.EnsureVisible(75);Pump();
            Check(tree.TopNode.Index>0,theme+" derived tree retains native EnsureVisible scrolling");
            Check(list.TopItem!=null&&list.TopItem.Index>0,theme+" derived list retains native EnsureVisible scrolling");
            treeHost.SyncFromContent();listHost.SyncFromContent();Pump();
            Check(treeHost.VerticalBar.Visible&&treeHost.VerticalBar.Value>treeHost.VerticalBar.Minimum,theme+" tree custom thumb follows native EnsureVisible");
            Check(listHost.VerticalBar.Visible&&listHost.VerticalBar.Value>listHost.VerticalBar.Minimum,theme+" list custom thumb follows native EnsureVisible");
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
            Point clientOrigin=list.PointToScreen(Point.Empty),windowOrigin=list.Parent.PointToScreen(list.Location);
            using(var headerImage=new Bitmap(list.Width,list.Height))
            {
                list.DrawToBitmap(headerImage,list.ClientRectangle);
                Color emptyFace=headerImage.GetPixel(clientOrigin.X-windowOrigin.X+list.ClientSize.Width-10,clientOrigin.Y-windowOrigin.Y+header.Height/2);
                Check(emptyFace.ToArgb()==list.BackColor.ToArgb(),theme+" unused native header face matches theme background; actual="+emptyFace+", expected="+list.BackColor);
            }
            using(var screenshot=new Bitmap(host.ClientSize.Width,host.ClientSize.Height))
            {host.DrawToBitmap(screenshot,host.ClientRectangle);screenshot.Save(Path.Combine(directory,"custom-input-embedded-"+theme+".png"));}
            host.Controls.Remove(treeHost);host.Controls.Remove(listHost);
            }
        }
    }
    private static void ExerciseBufferedList(WF.Form host,string theme)
    {
        Point originalLocation=host.Location;bool originalTopMost=host.TopMost;
        try
        {
        host.TopMost=true;host.Location=new Point(WF.Screen.PrimaryScreen.WorkingArea.Left+30,WF.Screen.PrimaryScreen.WorkingArea.Top+30);PumpFor(80);
        using(var list=new UI.OdysseyListBox())
        {
            list.SetBounds(10,10,300,240);list.IntegralHeight=false;for(int i=0;i<200;i++)list.Items.Add("Animation track "+i);
            var scroll=(UI.OdysseyScrollHost)UI.OdysseyScrollHost.Wrap(list);host.Controls.Add(scroll);UI.OdysseyThemeManager.Apply(scroll);Pump();
            using(var image=new Bitmap(list.ClientSize.Width,list.ClientSize.Height))using(var graphics=Graphics.FromImage(image))
            {
                graphics.Clear(Color.Magenta);IntPtr target=graphics.GetHdc();IntPtr erased;
                try{erased=SendMessage(list.Handle,0x14,target,IntPtr.Zero);}finally{graphics.ReleaseHdc(target);}
                Check(erased!=IntPtr.Zero&&image.GetPixel(20,20).ToArgb()==Color.Magenta.ToArgb(),theme+" scrolling list suppresses direct native erase before its complete buffered frame");
            }
            var context=typeof(UI.OdysseyListBox).GetField("clientBuffer_",BindingFlags.Instance|BindingFlags.NonPublic);var buffer=context.GetValue(list);
            Check(buffer!=null,theme+" list owns a reusable client buffer");
            for(int cycle=0;cycle<8;cycle++)
            {
                list.TopIndex=cycle*9;list.Invalidate();list.Update();Pump();int top=list.TopIndex;Rectangle row=list.GetItemRectangle(top);
                Check(list.IndexFromPoint(Center(row))==top,theme+" buffered scrolling preserves native list row hit geometry "+cycle);
                Check(Object.ReferenceEquals(buffer,context.GetValue(list)),theme+" list reuses its client buffer across scrolling frames "+cycle);
                using(var image=new Bitmap(list.Width,list.Height))
                {
                    list.DrawToBitmap(image,new Rectangle(Point.Empty,image.Size));int ink=0;
                    for(int y=4;y<Math.Min(image.Height-4,80);y++)for(int x=8;x<Math.Min(image.Width-8,180);x++)if(image.GetPixel(x,y).ToArgb()!=list.BackColor.ToArgb())ink++;
                    Check(ink>100,theme+" buffered scrolling retains visible row text and artwork "+cycle);
                    Point clientOrigin=list.PointToScreen(Point.Empty),windowOrigin=list.Parent.PointToScreen(list.Location);int offsetX=clientOrigin.X-windowOrigin.X,offsetY=clientOrigin.Y-windowOrigin.Y;
                    using(var actual=new Bitmap(list.ClientSize.Width,list.ClientSize.Height))
                    {
                        DwmFlush();using(var screen=Graphics.FromImage(actual))screen.CopyFromScreen(clientOrigin,Point.Empty,actual.Size);
                        int matching=0,total=actual.Width*actual.Height;
                        for(int y=0;y<actual.Height;y++)for(int x=0;x<actual.Width;x++){Color wanted=image.GetPixel(x+offsetX,y+offsetY),seen=actual.GetPixel(x,y);if(Math.Abs(wanted.R-seen.R)<=4&&Math.Abs(wanted.G-seen.G)<=4&&Math.Abs(wanted.B-seen.B)<=4)matching++;}
                        Check(matching>=total*98/100,theme+" actual buffered list frame matches all native row content after scrolling "+cycle+"; matching="+matching+"/"+total);
                    }
                }
            }
            host.Controls.Remove(scroll);scroll.Dispose();
        }
        }
        finally{host.Location=originalLocation;host.TopMost=originalTopMost;}
    }
    private static void ExerciseScreenplay(string directory,string theme)
    {
        Point originalCursor=WF.Cursor.Position;
        try
        {
        using(var host=new WF.Form())using(var tabs=new UI.OdysseyTabControl())using(var reader=new OdysseyLipSync.Controls.ScreenplayReadingControl())
        {
            host.ShowInTaskbar=false;host.TopMost=true;host.StartPosition=WF.FormStartPosition.Manual;
            var area=WF.Screen.PrimaryScreen.WorkingArea;host.Location=new Point(area.Left+30,area.Top+30);host.ClientSize=new Size(720,420);
            host.Text="Screenplay scrollbar verification";tabs.Dock=WF.DockStyle.Fill;
            var page=new WF.TabPage("Screenplay");page.Padding=new WF.Padding(2);var readerHost=(UI.OdysseyScrollHost)UI.OdysseyScrollHost.Wrap(reader);page.Controls.Add(readerHost);tabs.TabPages.Add(page);tabs.TabPages.Add("Dialogue Sync");host.Controls.Add(tabs);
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
            var bar=readerHost.VerticalBar;
            SendMessage(bar.Handle,0x200,IntPtr.Zero,Coordinates(Center(UI.OdysseyScrollbarArtwork.Geometry(bar).FirstArrow)));Pump();
            VerifyLiveReader(reader,directory,theme,"hover");
            Click(bar,Center(UI.OdysseyScrollbarArtwork.Geometry(bar).LastArrow));Pump();
            VerifyLiveReader(reader,directory,theme,"scroll");
            for(int repeat=0;repeat<4;repeat++)
            {
                var thumb=Center(UI.OdysseyScrollbarArtwork.Geometry(bar).Thumb);var screen=bar.PointToScreen(thumb);SetCursorPos(screen.X,screen.Y);PumpFor(80);
                Check(WindowFromPoint(screen)==bar.Handle,theme+" physical pointer reaches the custom screenplay thumb "+repeat);
                mouse_event(2,0,0,0,UIntPtr.Zero);PumpFor(80);
                var destination=new Point(thumb.X,Math.Max(30,Math.Min(bar.Height-30,thumb.Y+(repeat%2==0?40:-40))));screen=bar.PointToScreen(destination);SetCursorPos(screen.X,screen.Y);PumpFor(80);
                int paused=bar.Value;var pausedBounds=bar.Bounds;var pausedThumb=UI.OdysseyScrollbarArtwork.Geometry(bar).Thumb;var pausedPointer=bar.PointToClient(WF.Cursor.Position);string pausedRange=bar.Minimum+"/"+bar.Maximum+"/"+bar.LargeChange;
                var pauseEvents=new List<string>();WF.ScrollEventHandler pauseScroll=delegate(object sender,WF.ScrollEventArgs e){pauseEvents.Add(e.Type+":"+e.OldValue+"->"+e.NewValue);};EventHandler pauseValue=delegate{pauseEvents.Add("ValueChanged:"+bar.Value);};bar.Scroll+=pauseScroll;bar.ValueChanged+=pauseValue;
                var wait=System.Diagnostics.Stopwatch.StartNew();while(wait.ElapsedMilliseconds<200){Pump();System.Threading.Thread.Sleep(2);}bar.Scroll-=pauseScroll;bar.ValueChanged-=pauseValue;
                Check(bar.Capture&&bar.Value==paused,theme+" screenplay thumb remains stable during paused drag "+repeat+"; capture="+bar.Capture+", held="+paused+", actual="+bar.Value+", bounds="+pausedBounds+"->"+bar.Bounds+", thumb="+pausedThumb+"->"+UI.OdysseyScrollbarArtwork.Geometry(bar).Thumb+", pointer="+pausedPointer+"->"+bar.PointToClient(WF.Cursor.Position)+", range="+pausedRange+"->"+bar.Minimum+"/"+bar.Maximum+"/"+bar.LargeChange+", events="+string.Join(",",pauseEvents));
                VerifyLiveReader(reader,directory,theme,"paused-drag-"+repeat);mouse_event(4,0,0,0,UIntPtr.Zero);Pump();
                screen=host.PointToScreen(new Point(5,5));SetCursorPos(screen.X,screen.Y);Pump();wait.Restart();while(wait.ElapsedMilliseconds<750){Pump();System.Threading.Thread.Sleep(2);}
                Check(!bar.Capture&&bar.Value==paused,theme+" screenplay scrollbar remains stable after release and delayed idle "+repeat);
                VerifyLiveReader(reader,directory,theme,"delayed-idle-"+repeat);
            }
            host.ClientSize=new Size(840,490);Pump();
            VerifyLiveReader(reader,directory,theme,"resize");
            host.Close();
        }
        }
        finally{mouse_event(4,0,0,0,UIntPtr.Zero);SetCursorPos(originalCursor.X,originalCursor.Y);}
    }
    private static void VerifyLiveReader(OdysseyLipSync.Controls.ScreenplayReadingControl reader,string directory,string theme,string stage)
    {
        var host=UI.OdysseyScrollHost.Find(reader);host.SyncFromContent();Pump();var bar=host.VerticalBar;
        Check(bar.Visible&&bar.Width>0&&bar.Height>0,theme+" live reader exposes its owned scrollbar after "+stage);
        Check(bar.Parent==host&&!typeof(WF.ScrollBar).IsAssignableFrom(bar.GetType()),theme+" live reader scrollbar is a custom control peer after "+stage);
        Check(!host.ViewportBounds.IntersectsWith(bar.Bounds)&&reader.Parent.ClientSize==host.ViewportBounds.Size,theme+" reader native window is clipped away from the custom scrollbar after "+stage);
        Point origin=bar.PointToScreen(Point.Empty);
        using(var expected=new Bitmap(bar.Width,bar.Height))using(var actual=new Bitmap(bar.Width,bar.Height))
        {
            bar.DrawToBitmap(expected,bar.ClientRectangle);
            // Capture the composed visible control: WM_PRINT alone concealed the old black transfer.
            DwmFlush();using(var graphics=Graphics.FromImage(actual))graphics.CopyFromScreen(origin,Point.Empty,bar.Size);
            int matches=0,total=0,ink=0;
            for(int y=0;y<bar.Height;y++)for(int x=0;x<bar.Width;x++)
            {
                Color wanted=expected.GetPixel(x,y),seen=actual.GetPixel(x,y);total++;
                if(Math.Abs(wanted.R-seen.R)<=4&&Math.Abs(wanted.G-seen.G)<=4&&Math.Abs(wanted.B-seen.B)<=4)matches++;
                if(wanted.ToArgb()!=bar.BackColor.ToArgb())ink++;
            }
            actual.Save(Path.Combine(directory,"custom-input-screenplay-"+theme+"-"+stage+".png"));
            Check(ink>bar.Height,theme+" live reader expected scrollbar includes track, arrows and thumb after "+stage);
            Check(matches>=total*98/100,theme+" live reader paints actual scrollbar pixels after "+stage+"; matched="+matches+"/"+total);
        }
    }
}
