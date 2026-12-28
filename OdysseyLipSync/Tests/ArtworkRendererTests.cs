// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using UI=OdysseyLipSync.UI;
using WF=System.Windows.Forms;

internal static class ArtworkRendererTests
{
    private static int assertions;
    private static void Check(bool value,string message)
    {
        if(!value)throw new Exception("FAIL: "+message);
        assertions++;
    }
    private static bool Near(Color actual,Color expected,int tolerance)
    {
        return Math.Abs(actual.A-expected.A)<=tolerance&&Math.Abs(actual.R-expected.R)<=tolerance&&
            Math.Abs(actual.G-expected.G)<=tolerance&&Math.Abs(actual.B-expected.B)<=tolerance;
    }
    public static int Run(string directory)
    {
        assertions=0;Directory.CreateDirectory(directory);
        Color sentinel=Color.FromArgb(201,37,149);
        using(var source=new Bitmap(4,4,PixelFormat.Format32bppArgb))
        using(var output=new Bitmap(40,40,PixelFormat.Format32bppPArgb))
        using(var graphics=Graphics.FromImage(output))
        {
            for(int y=0;y<4;y++)for(int x=0;x<4;x++)source.SetPixel(x,y,
                y<2?(x<2?Color.FromArgb(0,90,110,130):Color.Red):(x<2?Color.FromArgb(128,0,255,0):Color.Blue));
            graphics.Clear(sentinel);graphics.InterpolationMode=InterpolationMode.NearestNeighbor;
            long before=UI.OdysseyArtworkRenderer.HardwareRenderCount;
            UI.OdysseyArtworkRenderer.DrawImage(graphics,source,new Rectangle(4,5,16,16),new Rectangle(0,0,4,4));
            long after=UI.OdysseyArtworkRenderer.HardwareRenderCount;
            string backend=UI.OdysseyArtworkRenderer.Backend;
            Console.WriteLine("Backend: "+backend);
            Check(Near(output.GetPixel(6,7),sentinel,0),"fully transparent source pixels preserve the destination background");
            Check(Near(output.GetPixel(17,7),Color.Red,1),"opaque source pixels preserve original color");
            Color blended=Color.FromArgb((sentinel.R*127+127)/255,(255*128+sentinel.G*127+127)/255,(sentinel.B*127+127)/255);
            Check(Near(output.GetPixel(6,18),blended,2),"premultiplied half-alpha pixels blend without white or black backplates");
            Check(Near(output.GetPixel(17,18),Color.Blue,1),"source quadrant coordinates remain correct");
            Check(Near(output.GetPixel(3,5),sentinel,0),"destination bounds do not bleed into neighboring pixels");
            long cachedBytes=UI.OdysseyArtworkRenderer.CacheBytes;
            UI.OdysseyArtworkRenderer.DrawImage(graphics,source,new Rectangle(22,5,16,16),new Rectangle(0,0,4,4));
            Check(UI.OdysseyArtworkRenderer.HardwareRenderCount==after,"same source crop and size reuse the cached result without another GPU render/readback");
            Check(UI.OdysseyArtworkRenderer.CacheBytes==cachedBytes,"destination position does not duplicate cache entries");
            Check(UI.OdysseyArtworkRenderer.MemoryCacheBytes>=16*16*4,"resampled output is retained in the bounded RAM cache");
            if(backend.StartsWith("Direct2D"))
            {
                Check(after==before+1,"host executed one hardware resample for the first cache miss");
                Check(UI.OdysseyArtworkRenderer.GraphicsCacheBytes>=4*4*4,"source pixels are retained in graphics memory");
            }
            else Console.WriteLine("Hardware unavailable on this host; cached GDI+ fallback exercised.");
            UI.OdysseyArtworkRenderer.DrawImage(graphics,source,new Rectangle(3,25,11,7),new Rectangle(2,2,2,2));
            Check(Near(output.GetPixel(8,28),Color.Blue,1),"cropped source bounds sample only the selected component");
            output.Save(Path.Combine(directory,"artwork-alpha-cache.png"));

            graphics.Clear(sentinel);graphics.TranslateTransform(6,9);graphics.SetClip(new Rectangle(2,2,4,4));
            float[] transform=graphics.Transform.Elements;RectangleF clip=graphics.ClipBounds;
            UI.OdysseyArtworkRenderer.DrawImage(graphics,source,new Rectangle(0,0,12,12),new Rectangle(2,2,2,2));
            Check(Near(output.GetPixel(9,12),Color.Blue,1),"caller translation is applied to cached artwork");
            Check(Near(output.GetPixel(7,12),sentinel,0)&&Near(output.GetPixel(12,12),sentinel,0),"caller clipping excludes pixels outside its active clip");
            float[] retained=graphics.Transform.Elements;bool transformMatches=true;
            for(int i=0;i<transform.Length;i++)transformMatches&=transform[i]==retained[i];
            Check(transformMatches&&graphics.ClipBounds.Equals(clip),"drawing preserves the caller transform and clip state");
            graphics.ResetTransform();graphics.ResetClip();graphics.Clear(Color.FromArgb(21,24,28));
            UI.OdysseyArtworkRenderer.DrawImage(graphics,source,new Rectangle(0,0,16,16),new Rectangle(0,0,4,4));
            Check(Near(output.GetPixel(2,2),Color.FromArgb(21,24,28),0),"transparent pixels retain a dark theme surface");
            output.Save(Path.Combine(directory,"artwork-dark-alpha.png"));

            before=UI.OdysseyArtworkRenderer.HardwareRenderCount;cachedBytes=UI.OdysseyArtworkRenderer.CacheBytes;
            UI.OdysseyArtworkRenderer.DrawImage(graphics,source,Rectangle.Empty,new Rectangle(0,0,4,4));
            Check(before==UI.OdysseyArtworkRenderer.HardwareRenderCount&&cachedBytes==UI.OdysseyArtworkRenderer.CacheBytes,"empty target creates no hardware work or cache entry");
            using(var oversized=new Bitmap(2050,1100,PixelFormat.Format32bppPArgb))
            using(var largeGraphics=Graphics.FromImage(oversized))
            {
                largeGraphics.InterpolationMode=InterpolationMode.NearestNeighbor;
                UI.OdysseyArtworkRenderer.DrawImage(largeGraphics,source,new Rectangle(0,0,2050,1100),new Rectangle(2,2,2,2));
                Check(Near(oversized.GetPixel(1000,500),Color.Blue,1),"oversized target uses a correct direct fallback");
                Check(before==UI.OdysseyArtworkRenderer.HardwareRenderCount&&cachedBytes==UI.OdysseyArtworkRenderer.CacheBytes,"oversized transient target cannot evict bounded component caches");
            }
            Check(UI.OdysseyArtworkRenderer.MemoryCacheBytes<=32L*1024*1024&&UI.OdysseyArtworkRenderer.GraphicsCacheBytes<=32L*1024*1024,"CPU and GPU cache bytes remain within declared bounds");
            Console.WriteLine("Hardware renders: "+UI.OdysseyArtworkRenderer.HardwareRenderCount);
            Console.WriteLine("GPU bytes: "+UI.OdysseyArtworkRenderer.GraphicsCacheBytes+"; RAM bytes: "+UI.OdysseyArtworkRenderer.MemoryCacheBytes);
        }
        CommandSurfaces(directory);
        return assertions;
    }
    private static void CommandSurfaces(string directory)
    {
        string previous=UI.OdysseyThemeManager.Preset;
        try
        {
            UI.OdysseyThemeManager.SetPreset("Dark");
            using(var form=new OdysseyLipSync.Forms.MainForm())
            {
                form.GetType().GetField("verificationMode_",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).SetValue(form,true);
                var pending=new System.Collections.Generic.Queue<WF.Control>();pending.Enqueue(form);
                var media=new System.Collections.Generic.List<UI.OdysseyButton>();UI.OdysseyToolBar ribbon=null;
                while(pending.Count>0)
                {
                    var control=pending.Dequeue();var button=control as UI.OdysseyButton;var toolbar=control as UI.OdysseyToolBar;
                    if(button!=null&&button.MediaPlaybackButton)media.Add(button);
                    if(toolbar!=null&&toolbar.CommandRibbon)ribbon=toolbar;
                    foreach(WF.Control child in control.Controls)pending.Enqueue(child);
                }
                Check(ribbon!=null,"actual application ribbon opts into transparent command faces");
                Check(media.Count==14,"all fourteen actual playback commands opt into a full light face in Dark mode");
                using(var gallery=new Bitmap(media.Count*36,40))using(var canvas=Graphics.FromImage(gallery))
                {
                    canvas.Clear(UI.OdysseyThemeManager.Palette.Panel);int x=0;
                    foreach(var button in media)
                    using(var bitmap=new Bitmap(button.Width,button.Height))
                    {
                        bool enabled=button.Enabled;button.Enabled=true;button.DrawToBitmap(bitmap,new Rectangle(Point.Empty,bitmap.Size));
                        Color face=bitmap.GetPixel(2,2);
                        Check(face.R>=190&&face.G>=210&&face.B>=220,"playback command has a light full-control surface: "+button.AccessibleName);
                        Check(Near(face,bitmap.GetPixel(button.Width-3,button.Height-3),0),"playback face fills corners beyond the icon: "+button.AccessibleName);
                        if(button.PreserveImageColors)
                        {
                            var source=(Bitmap)button.Image;int ox=(button.Width-source.Width)/2,oy=(button.Height-source.Height)/2;bool opaque=false,transparent=false;
                            for(int sy=0;sy<source.Height;sy++)for(int sx=0;sx<source.Width;sx++)
                            {
                                Color ink=source.GetPixel(sx,sy),actual=bitmap.GetPixel(ox+sx,oy+sy);
                                if(ink.A==255&&!opaque){Check(Near(actual,ink,1),"playback source ink remains unchanged: "+button.AccessibleName);opaque=true;}
                                if(ink.A==0&&!transparent){Check(Near(actual,face,0),"playback transparent canvas exposes whole-button face: "+button.AccessibleName);transparent=true;}
                            }
                            Check(opaque&&transparent,"playback check exercises icon ink and transparent canvas: "+button.AccessibleName);
                        }
                        canvas.DrawImageUnscaled(bitmap,x,6);x+=36;button.Enabled=enabled;
                    }
                    gallery.Save(Path.Combine(directory,"actual-media-controls-dark.png"));
                }
                var item=(WF.ToolStripButton)ribbon.Items[0];
                using(var bitmap=new Bitmap(item.Width,item.Height))using(var graphics=Graphics.FromImage(bitmap))
                using(var gradient=new LinearGradientBrush(new Rectangle(Point.Empty,bitmap.Size),Color.FromArgb(90,100,114),Color.FromArgb(30,35,44),90))
                {
                    graphics.FillRectangle(gradient,new Rectangle(Point.Empty,bitmap.Size));
                    using(var baseline=(Bitmap)bitmap.Clone())
                    {
                        foreach(bool enabled in new bool[]{true,false})
                        {
                            item.Enabled=enabled;ribbon.Renderer.DrawButtonBackground(new WF.ToolStripItemRenderEventArgs(graphics,item));
                            bool retained=true;for(int y=0;y<bitmap.Height;y++)for(int xx=0;xx<bitmap.Width;xx++)retained&=bitmap.GetPixel(xx,y).ToArgb()==baseline.GetPixel(xx,y).ToArgb();
                            Check(retained,"normal ribbon button preserves every gradient pixel, enabled="+enabled);
                        }
                    }
                    Color beforeSelection=bitmap.GetPixel(4,4);
                    item.Enabled=true;item.Checked=true;ribbon.Renderer.DrawButtonBackground(new WF.ToolStripItemRenderEventArgs(graphics,item));
                    Check(bitmap.GetPixel(4,4).ToArgb()!=beforeSelection.ToArgb(),"selected ribbon feedback changes the normal interior surface");
                    Check(bitmap.GetPixel(4,4).ToArgb()!=bitmap.GetPixel(4,bitmap.Height-5).ToArgb(),"selected ribbon feedback retains the underlying gradient variation");
                }
            }
        }
        finally{UI.OdysseyThemeManager.SetPreset(previous);}
    }
}
