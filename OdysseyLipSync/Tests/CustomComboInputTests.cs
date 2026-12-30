// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using WF=System.Windows.Forms;
using UI=OdysseyLipSync.UI;
internal static class CustomComboInputTests
{
    [StructLayout(LayoutKind.Sequential)] private struct Rect {public int Left,Top,Right,Bottom;}
    [StructLayout(LayoutKind.Sequential)] private struct ComboInfo {public int Size;public Rect Item,Button;public uint State;public IntPtr Combo,Edit,List;}
    [DllImport("user32.dll",EntryPoint="SendMessageW")] private static extern IntPtr Send(IntPtr handle,int message,IntPtr parameter,IntPtr data);
    [DllImport("user32.dll",EntryPoint="SendMessageW",CharSet=CharSet.Unicode)] private static extern IntPtr Text(IntPtr handle,int message,IntPtr parameter,string data);
    [DllImport("user32.dll")] private static extern bool GetWindowRect(IntPtr handle,out Rect bounds);
    [DllImport("user32.dll")] private static extern bool GetComboBoxInfo(IntPtr handle,ref ComboInfo info);
    [DllImport("user32.dll")] private static extern bool ShowWindow(IntPtr handle,int command);
    [DllImport("user32.dll")] private static extern bool SetForegroundWindow(IntPtr handle);
    [DllImport("user32.dll")] private static extern bool IsWindowVisible(IntPtr handle);
    [DllImport("dwmapi.dll")] private static extern int DwmFlush();
    [DllImport("dwmapi.dll")] private static extern int DwmSetWindowAttribute(IntPtr window,int attribute,ref int value,int size);
    [DllImport("user32.dll")] private static extern bool SetCursorPos(int x,int y);
    [DllImport("user32.dll")] private static extern void mouse_event(uint flags,uint x,uint y,uint data,UIntPtr extra);
    private static int assertions;
    private static void Check(bool value,string message){assertions++;if(!value)throw new Exception(message);}
    private static void Pump(){WF.Application.DoEvents();}
    private static void Wait(int milliseconds){var watch=System.Diagnostics.Stopwatch.StartNew();while(watch.ElapsedMilliseconds<milliseconds){Pump();System.Threading.Thread.Sleep(2);}}
    private static IntPtr Coordinates(Point p){return new IntPtr((p.X&65535)|((p.Y&65535)<<16));}
    private static Point Center(Rectangle r){return new Point(r.Left+r.Width/2,r.Top+r.Height/2);}
    private static void Mouse(WF.Control control,int message,Point p){Send(control.Handle,message,message==0x202?IntPtr.Zero:new IntPtr(1),Coordinates(p));}
    private static void Click(WF.Control control,Point p){var screen=control.PointToScreen(p);SetCursorPos(screen.X,screen.Y);Wait(30);mouse_event(2,0,0,0,UIntPtr.Zero);Wait(30);mouse_event(4,0,0,0,UIntPtr.Zero);Wait(30);}
    private static void Key(WF.Control control,WF.Keys key){Send(control.Handle,0x100,new IntPtr((int)key),IntPtr.Zero);Send(control.Handle,0x101,new IntPtr((int)key),IntPtr.Zero);Pump();}
    public static int Run(string directory)
    {
        assertions=0;string previous=UI.OdysseyThemeManager.Preset;Point originalCursor=WF.Cursor.Position;
        try
        {
            foreach(string theme in new[]{"Light","Dark"})
            {
                UI.OdysseyThemeManager.SetPreset(theme);
                using(var form=new WF.Form())using(var combo=new UI.OdysseyComboBox())
                {
                    form.ShowInTaskbar=false;form.TopMost=true;form.StartPosition=WF.FormStartPosition.Manual;
                    var area=WF.Screen.PrimaryScreen.WorkingArea;form.Location=new Point(area.Left+60,area.Top+60);form.ClientSize=new Size(500,320);
                    combo.DropDownStyle=WF.ComboBoxStyle.DropDownList;combo.SetBounds(30,30,340,30);combo.MaxDropDownItems=10;
                    for(int i=0;i<500;i++)combo.Items.Add("Character "+i);
                    combo.SelectedIndex=3;form.Controls.Add(combo);UI.OdysseyThemeManager.Apply(form);
                    int noTransition=1;DwmSetWindowAttribute(form.Handle,3,ref noTransition,4);form.Show();ShowWindow(form.Handle,5);SetForegroundWindow(form.Handle);Wait(100);DwmFlush();
                    int opens=0,closes=0,commits=0;combo.DropDown+=delegate{opens++;};combo.DropDownClosed+=delegate{closes++;};combo.SelectionChangeCommitted+=delegate{commits++;};
                    Click(combo,Center(combo.ButtonBounds));
                    Check(combo.DroppedDown&&opens==1,theme+" combo button opens the owned popup exactly once");
                    var info=new ComboInfo();info.Size=Marshal.SizeOf(typeof(ComboInfo));
                    Check(GetComboBoxInfo(combo.Handle,ref info)&&!IsWindowVisible(info.List),theme+" native ComboLBox is never exposed");
                    Check(combo.PopupList!=null&&combo.PopupList.Visible&&combo.PopupScrollHost!=null,theme+" popup owns its custom list and clipped content viewport");
                    var host=combo.PopupScrollHost;host.SyncFromContent();Pump();var bar=host.VerticalBar;
                    Check(bar.Visible&&bar.Parent==host&&!typeof(WF.ScrollBar).IsAssignableFrom(bar.GetType()),theme+" dropdown has an independently rendered scrollbar control");
                    int top=combo.PopupList.TopIndex;Click(bar,Center(UI.OdysseyScrollbarArtwork.Geometry(bar).LastArrow));
                    Check(combo.DroppedDown&&combo.PopupList.TopIndex>top&&commits==0,theme+" dropdown arrow scrolls content without closing or committing selection: open="+combo.DroppedDown+" top="+combo.PopupList.TopIndex+" before="+top+" commits="+commits);
                    for(int cycle=0;cycle<3;cycle++)
                    {
                        var geometry=UI.OdysseyScrollbarArtwork.Geometry(bar);var start=Center(geometry.Thumb);
                        var end=new Point(start.X,cycle%2==0?geometry.Track.Bottom-geometry.Thumb.Height/2-2:geometry.Track.Top+geometry.Thumb.Height/2+20);
                        var screenStart=bar.PointToScreen(start);SetCursorPos(screenStart.X,screenStart.Y);Wait(50);mouse_event(2,0,0,0,UIntPtr.Zero);Wait(50);
                        var screenEnd=bar.PointToScreen(end);SetCursorPos(screenEnd.X,screenEnd.Y);Wait(150);int value=bar.Value;Wait(300);
                        Check(bar.Capture&&bar.Value==value,theme+" dropdown thumb remains stable during drag pause "+cycle+"; capture="+bar.Capture+", held="+value+", actual="+bar.Value);
                        mouse_event(4,0,0,0,UIntPtr.Zero);Wait(700);
                        Check(combo.DroppedDown&&!bar.Capture&&!IsWindowVisible(info.List),theme+" dropdown retains custom scrollbar after release and native fade interval "+cycle);
                        VerifyPixels(bar,Path.Combine(directory,"custom-popup-"+theme+"-"+cycle+".png"),theme);
                    }
                    var item=combo.PopupList.GetItemRectangle(combo.PopupList.TopIndex);Click(combo.PopupList,Center(item));
                    Check(!combo.DroppedDown&&commits==1&&closes==1,theme+" visible dropdown item commits and closes exactly once");
                    // Check the very first published frame, without a delayed repaint.
                    using(var other=new WF.TextBox()){other.SetBounds(30,280,100,24);form.Controls.Add(other);other.Focus();Pump();
                        Mouse(combo,0x201,Center(combo.ButtonBounds));VerifyFace(combo.PopupScrollHost,Path.Combine(directory,"popup-opening-"+theme+".png"),theme+" complete popup opening frame");VerifyFace(combo,Path.Combine(directory,"combo-opening-"+theme+".png"),theme+" opening frame");
                        Check(!IsWindowVisible(info.List),theme+" first opening frame never exposes stock list");Mouse(combo,0x202,Center(combo.ButtonBounds));combo.DroppedDown=false;
                    }
                    combo.WheelSelectsItems=true;combo.SelectedIndex=3;int wheelCommits=commits;
                    Send(combo.Handle,0x20A,new IntPtr(120<<16),Coordinates(combo.PointToScreen(Center(combo.ClientRectangle))));Check(combo.SelectedIndex==2&&commits==wheelCommits+1,theme+" closed pose wheel changes and commits immediately");
                    combo.DroppedDown=true;Send(combo.PopupList.Handle,0x20A,new IntPtr(unchecked(-120<<16)),Coordinates(combo.PopupList.PointToScreen(new Point(10,10))));Check(combo.SelectedIndex==3&&combo.PopupList.SelectedIndex==3&&commits==wheelCommits+2,theme+" open pose wheel changes selected item and commits immediately");combo.DroppedDown=false;combo.WheelSelectsItems=false;
                    commits=1;closes=1; // Remaining checks use the original selection workflow counters.
                    int selected=combo.SelectedIndex;combo.DroppedDown=true;Pump();Key(combo.PopupList,WF.Keys.Down);Key(combo.PopupList,WF.Keys.Escape);
                    Check(!combo.DroppedDown&&combo.SelectedIndex==selected&&commits==1,theme+" Escape restores opening selection without a committed-change event");
                    Key(combo,WF.Keys.F4);Check(combo.DroppedDown,theme+" F4 opens custom dropdown");Key(combo.PopupList,WF.Keys.End);Key(combo.PopupList,WF.Keys.Enter);
                    Check(!combo.DroppedDown&&combo.SelectedIndex==499&&commits==2,theme+" popup End and Enter select the final item and commit once");
                    combo.RightToLeft=WF.RightToLeft.Yes;Click(combo,Center(combo.ButtonBounds));Check(combo.DroppedDown,theme+" mirrored dropdown retains its real button hit area");combo.DroppedDown=false;Pump();
                    combo.RightToLeft=WF.RightToLeft.No;combo.DropDownStyle=WF.ComboBoxStyle.DropDown;Pump();
                    info=new ComboInfo();info.Size=Marshal.SizeOf(typeof(ComboInfo));GetComboBoxInfo(combo.Handle,ref info);
                    Check(info.Edit!=IntPtr.Zero&&info.Edit!=combo.Handle,theme+" editable combo retains its native text editor");
                    Text(info.Edit,0xC,IntPtr.Zero,"Typed character");Pump();Check(combo.Text=="Typed character",theme+" editable combo reports native editor text");
                    combo.DroppedDown=true;Pump();Check(combo.DroppedDown&&combo.PopupScrollHost.VerticalBar.Visible,theme+" editable combo opens the same custom scrollable popup");combo.DroppedDown=false;Pump();
                    combo.GetType().GetMethod("RecreateHandle",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(combo,null);Pump();
                    combo.DroppedDown=true;Pump();Check(combo.DroppedDown&&combo.PopupScrollHost.VerticalBar.Visible,theme+" handle recreation preserves owned popup behavior");combo.DroppedDown=false;Pump();
                    // Real input goes through ToolStrip's message filter before
                    // the combo receives its button message. SendMessage alone
                    // misses the owner-click close/reopen regression.
                    foreach(var style in new[]{WF.ComboBoxStyle.DropDownList,WF.ComboBoxStyle.DropDown})
                    {
                        combo.DropDownStyle=style;combo.Items.Clear();
                        for(int i=0;i<8;i++)combo.Items.Add("Curve "+i);
                        combo.SelectedIndex=2;Pump();
                        foreach(bool mirrored in new[]{false,true})
                        {
                            combo.RightToLeft=mirrored?WF.RightToLeft.Yes:WF.RightToLeft.No;Pump();
                            combo.Width=mirrored?300:340;Pump();
                            Check(combo.ButtonBounds.Width==UI.OdysseyThemeManager.Scale(combo,24),theme+" dropdown button reserves 24px after style/size/RTL changes");
                            if(style==WF.ComboBoxStyle.DropDown){
                                var editInfo=new ComboInfo();editInfo.Size=Marshal.SizeOf(typeof(ComboInfo));GetComboBoxInfo(combo.Handle,ref editInfo);Rect editBounds;GetWindowRect(editInfo.Edit,out editBounds);
                                var edit=combo.RectangleToClient(Rectangle.FromLTRB(editBounds.Left,editBounds.Top,editBounds.Right,editBounds.Bottom));
                                Check(!edit.IntersectsWith(combo.ButtonBounds),theme+" native text editor stays outside the wider arrow hit target");
                            }

                            for(int cycle=0;cycle<4;cycle++)
                            {
                                int opened=opens,closed=closes,committed=commits;
                                var button=combo.ButtonBounds;Point hit=cycle%2==0?new Point(button.Left==0?button.Right-3:button.Left+2,button.Top+button.Height/2):Center(button);
                                Click(combo,hit);Wait(30);
                                Check(combo.DroppedDown&&opens==opened+1,theme+" owner click opens once: "+style+" RTL="+mirrored+" cycle="+cycle);
                                Click(combo,hit);Wait(30);
                                Check(!combo.DroppedDown&&!combo.PopupList.Visible&&opens==opened+1&&closes==closed+1,theme+" second owner click closes without reopening: "+style+" RTL="+mirrored+" cycle="+cycle);
                                Check(commits==committed&&combo.SelectedIndex==2,theme+" toggling leaves selection and commit count unchanged: "+style+" RTL="+mirrored+" cycle="+cycle+" selected="+combo.SelectedIndex+" text="+combo.Text+" commits="+commits+" expected="+committed);
                            }
                            Click(combo,Center(combo.ButtonBounds));Wait(30);Click(form,new Point(420,270));Wait(30);
                            Check(!combo.DroppedDown,theme+" outside click still dismisses popup: "+style+" RTL="+mirrored);
                            Click(combo,Center(combo.ButtonBounds));Wait(30);
                            Check(combo.DroppedDown,theme+" first click after outside dismissal opens normally");combo.DroppedDown=false;Pump();
                        }
                    }
                    form.Close();
                }
            }
        }
        finally{mouse_event(4,0,0,0,UIntPtr.Zero);SetCursorPos(originalCursor.X,originalCursor.Y);UI.OdysseyThemeManager.SetPreset(previous);}
        return assertions;
    }
    private static void VerifyFace(WF.Control combo,string path,string label)
    {
        using(var actual=new Bitmap(combo.Width,combo.Height))using(var expected=new Bitmap(combo.Width,combo.Height)){
            DwmFlush();using(var g=Graphics.FromImage(actual))g.CopyFromScreen(combo.PointToScreen(Point.Empty),Point.Empty,combo.Size);actual.Save(path);
            // DrawToBitmap on a clipped native list prints over its sibling scrollbar.
            // Compare that host's opening frame to a fully refreshed screen frame.
            if(combo is UI.OdysseyScrollHost){combo.Refresh();foreach(WF.Control child in combo.Controls)child.Refresh();DwmFlush();using(var g=Graphics.FromImage(expected))g.CopyFromScreen(combo.PointToScreen(Point.Empty),Point.Empty,combo.Size);}
            else combo.DrawToBitmap(expected,combo.ClientRectangle);
            expected.Save(Path.ChangeExtension(path,"expected.png"));int matches=0,total=combo.Width*combo.Height;
            for(int y=0;y<combo.Height;y++)for(int x=0;x<combo.Width;x++){var a=actual.GetPixel(x,y);var e=expected.GetPixel(x,y);if(Math.Abs(a.R-e.R)<=4&&Math.Abs(a.G-e.G)<=4&&Math.Abs(a.B-e.B)<=4)matches++;}
            Check(matches>=total*98/100,label+" custom face is complete immediately: "+matches+"/"+total);
        }
    }
    private static void VerifyPixels(UI.OdysseyScrollBar bar,string path,string label)
    {
        using(var expected=new Bitmap(bar.Width,bar.Height))using(var actual=new Bitmap(bar.Width,bar.Height))
        {
            bar.DrawToBitmap(expected,bar.ClientRectangle);DwmFlush();using(var graphics=Graphics.FromImage(actual))graphics.CopyFromScreen(bar.PointToScreen(Point.Empty),Point.Empty,bar.Size);
            int matches=0,total=bar.Width*bar.Height;
            for(int y=0;y<bar.Height;y++)for(int x=0;x<bar.Width;x++){var a=actual.GetPixel(x,y);var e=expected.GetPixel(x,y);if(Math.Abs(a.R-e.R)<=4&&Math.Abs(a.G-e.G)<=4&&Math.Abs(a.B-e.B)<=4)matches++;}
            actual.Save(path);Check(matches>=total*98/100,label+" live custom popup scrollbar remains rendered after idle; matching="+matches+"/"+total);
        }
    }
}
