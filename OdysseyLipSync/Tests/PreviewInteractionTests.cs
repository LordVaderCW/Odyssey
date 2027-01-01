// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Odyssey.Classes.Systems.Dialogue.Animation;
using OdysseyLipSync.Application;
using OdysseyLipSync.Controls;
using OdysseyLipSync.UI;

internal static class PreviewInteractionTests
{
    static int assertions;
    const BindingFlags Fields=BindingFlags.NonPublic|BindingFlags.Instance;
    [DllImport("dwmapi.dll")]static extern int DwmSetWindowAttribute(IntPtr window,int attribute,ref int value,int size);
    [DllImport("dwmapi.dll")]static extern int DwmGetWindowAttribute(IntPtr window,int attribute,out int value,int size);
    [DllImport("dwmapi.dll")]static extern int DwmFlush();
    static object Field(object value,string name){return value.GetType().GetField(name,Fields).GetValue(value);}
    static void Check(bool value,string message){++assertions;if(!value)throw new Exception(message);}
    static void Pump(int milliseconds){var clock=Stopwatch.StartNew();while(clock.ElapsedMilliseconds<milliseconds){Application.DoEvents();Thread.Sleep(2);}}
    static void Mouse(FacialPreviewControl control,string method,MouseButtons buttons,int x,int y){control.GetType().GetMethod(method,Fields).Invoke(control,new object[]{new MouseEventArgs(buttons,1,x,y,0)});}
    static Bitmap LiveFrame(FacialPreviewControl face)
    {
        face.Invalidate();face.Update();Pump(120);DwmFlush();var image=new Bitmap(face.Width,face.Height);
        using(var graphics=Graphics.FromImage(image))graphics.CopyFromScreen(face.PointToScreen(Point.Empty),Point.Empty,image.Size);
        return image;
    }
    static int ChangedPixels(Bitmap before,Bitmap after)
    {
        int changed=0;for(int y=30;y<before.Height-10;y++)for(int x=10;x<before.Width-10;x++)
        {var a=before.GetPixel(x,y);var b=after.GetPixel(x,y);if(Math.Abs(a.R-b.R)+Math.Abs(a.G-b.G)+Math.Abs(a.B-b.B)>30)changed++;}
        return changed;
    }
    static void LiveTheme(FacialPreviewControl face,Form form,string directory)
    {
        var original=OdysseyThemeManager.CaptureTheme();bool topology=face.ShowTopology,overlays=face.ShowOverlays;Bitmap before=null;
        try
        {
            face.ResetCamera();face.ShowTopology=false;face.ShowOverlays=false;
            var theme=original.Copy();theme.Name="GPU palette regression";theme.Colors["Viewport"]="#512034";
            OdysseyThemeManager.ApplyTheme(theme);OdysseyThemeManager.Apply(form);before=LiveFrame(face);
            Check(face.HardwareRendering,"theme changes retain the Direct3D hardware backend");
            var background=before.GetPixel(8,before.Height-8);var expected=ColorTranslator.FromHtml("#512034");
            Check(Math.Abs(background.R-expected.R)+Math.Abs(background.G-expected.G)+Math.Abs(background.B-expected.B)<=4,"live GPU clear color follows custom Viewport role");
            foreach(var change in new[]{new[]{"MeshSurface","#25C570"},new[]{"MeshLips","#20E0F0"},new[]{"MeshTeeth","#F02080"},new[]{"MeshIris","#F02010"},new[]{"MeshPupil","#F0E020"},new[]{"MeshHighlight","#2050F0"}})
            {
                theme.Colors[change[0]]=change[1];long frames=face.PresentedFrames;OdysseyThemeManager.ApplyTheme(theme);OdysseyThemeManager.Apply(form);
                var after=LiveFrame(face);Check(face.HardwareRendering&&face.PresentedFrames>frames,"custom "+change[0]+" presents a new GPU frame");
                int changed=ChangedPixels(before,after);Check(changed>3,"live GPU material responds to "+change[0]+"; changed pixels="+changed);
                before.Dispose();before=after;
            }
            face.ShowTopology=true;before.Dispose();before=LiveFrame(face);
            theme.Colors["Wireframe"]="#FF2040";theme.Colors["Geometry"]="#20FF40";OdysseyThemeManager.ApplyTheme(theme);OdysseyThemeManager.Apply(form);
            using(var after=LiveFrame(face)){Check(ChangedPixels(before,after)>100,"live GPU topology follows wire and feature roles");after.Save(Path.Combine(directory,"preview-live-custom-theme.png"));}
        }
        finally{if(before!=null)before.Dispose();face.ShowTopology=topology;face.ShowOverlays=overlays;OdysseyThemeManager.ApplyTheme(original);OdysseyThemeManager.Apply(form);face.Invalidate();Pump(100);}
    }
    public static int Run(string directory)
    {
        assertions=0;var preset=OdysseyThemeManager.CaptureTheme();var preferences=OdysseyControlSettings.Current;var selected=preferences.Copy();selected.PreviewDnaPath=OdysseyLipSync.Rendering.MetaHumanModel.DefaultPath();OdysseyControlSettings.Apply(selected);
        try
        {
            using(var session=new DocumentSession())using(var form=new Form())using(var face=new FacialPreviewControl(session))
            {
                session.AddLine();var animation=new FacialAnimation{Duration=30,DialogueId=session.SelectedLine.Id};var jaw=new FacialCurve{Channel="jawOpen"};jaw.Keys.Add(new FacialKey{Time=0,Value=.1});jaw.Keys.Add(new FacialKey{Time=30,Value=.9});animation.Curves.Add(jaw);session.SelectedLine.Animation=animation;session.Notify();
                form.StartPosition=FormStartPosition.Manual;form.Location=new Point(20,20);form.ClientSize=new Size(1200,760);form.TopMost=true;form.ShowInTaskbar=false;form.Controls.Add(face);face.ShowOverlays=true;face.ShowMesh=true;
                int disabled=1;DwmSetWindowAttribute(form.Handle,3,ref disabled,4);form.Show();form.Activate();
                var wait=Stopwatch.StartNew();while(!face.HardwareRendering&&wait.ElapsedMilliseconds<10000){face.Invalidate();Pump(10);}
                Check(face.HardwareRendering,"actual preview control presents through hardware: "+face.RendererStatus);
                Console.WriteLine("Preview backend: "+face.RendererStatus);
                long enabledFrames=face.PresentedFrames;form.Enabled=false;
                Check(face.PresentedFrames==enabledFrames,"disabling editors does not synchronously present a preview frame");
                form.Enabled=true;
                Check(face.PresentedFrames==enabledFrames,"enabling editors queues preview rendering outside the input-state transition");
                face.Invalidate();Pump(100);
                Check(face.HardwareRendering&&face.PresentedFrames>enabledFrames,"queued preview repaint resumes after enabling editors");
                form.WindowState=FormWindowState.Maximized;face.Invalidate();Pump(150);
                Check(form.WindowState==FormWindowState.Maximized&&face.HardwareRendering,"maximized preview retains hardware presentation");
                var frames=face.PresentedFrames;var cpu=Process.GetCurrentProcess().TotalProcessorTime;var clock=Stopwatch.StartNew();session.Play();Mouse(face,"OnMouseDown",MouseButtons.Right,300,250);
                while(clock.ElapsedMilliseconds<1200){session.Tick();int i=(int)(clock.ElapsedMilliseconds/16);Mouse(face,"OnMouseMove",MouseButtons.Right,300+i%20,250+i%10);Pump(12);Check(session.IsPlaying,"camera capture must not pause playback");}
                Mouse(face,"OnMouseUp",MouseButtons.Right,300,250);
                Check(session.Position>1,"transport advances during camera dragging");Check(face.PresentedFrames-frames>20,"GPU preview continues presenting animated frames during camera capture");
                var camera=(OdysseyLipSync.Rendering.SchematicCamera)Field(face,"camera_");var pan=camera.PanX;Check(pan!=0,"real preview mouse handlers pan camera");
                frames=face.PresentedFrames;for(int i=0;i<30;++i){camera.Orbit(1,0);session.Tick();face.Invalidate();Pump(12);Check(session.IsPlaying,"orbit redraw must retain playback state");}Check(face.PresentedFrames>frames+10,"camera orbit and animation present together");session.Pause();
                Console.WriteLine("Maximized live preview "+face.Width+"x"+face.Height+": "+clock.ElapsedMilliseconds+" ms wall, "+(Process.GetCurrentProcess().TotalProcessorTime-cpu).TotalMilliseconds+" ms CPU, "+face.PresentedFrames+" GPU frames");
                var controls=Field(face,"controls_");jaw.Keys[0].Value=.85;session.NotifyPreviewChanged();wait.Restart();while(object.ReferenceEquals(controls,Field(face,"controls_"))&&wait.ElapsedMilliseconds<3000)Pump(5);Check(!object.ReferenceEquals(controls,Field(face,"controls_")),"paused preview reacts to edits without waiting for mouse release");
                face.Invalidate();Pump(100);DwmFlush();using(var image=new Bitmap(face.Width,face.Height)){using(var g=Graphics.FromImage(image))g.CopyFromScreen(face.PointToScreen(Point.Empty),Point.Empty,image.Size);int navy=0,ink=0;for(int y=30;y<image.Height;y+=4)for(int x=0;x<image.Width;x+=4){var p=image.GetPixel(x,y);if(p.B>p.R+20)navy++;if(p.R>60&&p.G>90&&p.B>100)ink++;}Check(navy>10000&&ink>100,"actual WinForms GPU preview is visibly presented");image.Save(Path.Combine(directory,"preview-live-camera.png"));}
                frames=face.PresentedFrames;form.WindowState=FormWindowState.Normal;face.Invalidate();Pump(150);
                Check(face.HardwareRendering&&face.PresentedFrames>frames,"restoring maximized preview resizes its GPU buffers and continues presenting");
                LiveTheme(face,form,directory);
                form.Hide();
            }
            using(var session=new DocumentSession())using(var form=new Form())using(var workflow=new ProductionWorkflowControl(session))
            {
                session.AddLine();session.SelectedLine.Animation=new FacialAnimation{Duration=5,DialogueId=session.SelectedLine.Id};session.Notify();form.ClientSize=new Size(1400,850);form.StartPosition=FormStartPosition.Manual;form.Location=new Point(-30000,-30000);form.Controls.Add(workflow);form.Show();Pump(100);
                var button=(OdysseyButton)Field(workflow,"autoKeyButton_");var toolbar=(ToolStrip)Field(workflow,"viewportBar_");
                foreach(string theme in new[]{"Light","Dark"})
                {
                    OdysseyThemeManager.SetPreset(theme);OdysseyThemeManager.Apply(form);workflow.RefreshTransport(false,"");
                    Check(button.BackColor==Color.FromArgb(8,122,88),"AutoKey off has exact green in "+theme);Check(button.SemanticFace,"AutoKey owns persistent semantic face");
                    button.PerformClick();Check(session.AutoKey&&button.BackColor==Color.FromArgb(192,57,57),"AutoKey on has exact red in "+theme);int caption;int result=DwmGetWindowAttribute(form.Handle,35,out caption,4);if(result==0)Check(caption==ColorTranslator.ToWin32(Color.FromArgb(192,57,57)),"form caption follows active AutoKey");
                    button.PerformClick();Check(!session.AutoKey&&button.BackColor==Color.FromArgb(8,122,88),"AutoKey off restores green");if(DwmGetWindowAttribute(form.Handle,35,out caption,4)==0)Check(caption==ColorTranslator.ToWin32(OdysseyThemeManager.Palette.Navy),"form caption restores navy");
                    Check(toolbar.Height==OdysseyThemeManager.Scale(toolbar,40),"preview toolbar keeps 40px height");foreach(ToolStripItem item in toolbar.Items)if(item is ToolStripButton)Check(item.Width==OdysseyThemeManager.Scale(toolbar,32)&&item.Height==OdysseyThemeManager.Scale(toolbar,32),"preview buttons have32px hit areas");
                    using(var image=new Bitmap(button.Width,button.Height)){button.DrawToBitmap(image,button.ClientRectangle);Check(image.GetPixel(4,4).ToArgb()==Color.FromArgb(8,122,88).ToArgb(),"AutoKey face keeps exact color under native focus/hover painting");}
                }
                using(var output=new OdysseyOutputView()){output.Size=new Size(700,250);form.Controls.Add(output);output.BringToFront();output.Write("Success","Success marker");output.Write("Warning","Warning marker");output.Write("Error","Error marker");Pump(50);var text=(RichTextBox)Field(output,"text_");foreach(var pair in new[]{new object[]{"Success",Color.FromArgb(8,122,88)},new object[]{"Warning",Color.FromArgb(183,121,31)},new object[]{"Error",Color.FromArgb(192,57,57)}}){int index=text.Text.IndexOf("["+(string)pair[0]+"]",StringComparison.Ordinal);Check(index>=0,"output retains severity label");text.Select(index,3);Check(text.SelectionColor==(Color)pair[1],"output severity uses exact design color");}}
            }
        }
        finally{OdysseyThemeManager.ApplyTheme(preset);OdysseyControlSettings.Apply(preferences);}
        Console.WriteLine("PASS: "+assertions+" preview, AutoKey, toolbar and severity assertions");return assertions;
    }
}
