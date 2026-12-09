// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using Odyssey.Classes.Global.Shared.MathFunctions;
using Odyssey.Classes.Systems.Editor.Textures;
using Odyssey.Classes.Systems.ModelSystem.Geometry;

namespace Odyssey.Classes.Systems.ModelSystem.Preview
{
    /// <summary>Options for a bounded static model thumbnail, independent of a desktop UI.</summary>
    public sealed class ModelThumbnailSettings
    {
        /// <summary>Horizontal orbit angle in radians.</summary>
        public double Yaw { get; set; }
        /// <summary>Vertical orbit angle in radians.</summary>
        public double Pitch { get; set; }
        /// <summary>Draws mesh edges instead of filled triangles.</summary>
        public bool Wireframe { get; set; }
        /// <summary>Samples supplied diffuse textures. Missing textures use shaded neutral geometry.</summary>
        public bool Textures { get; set; }
        /// <summary>Draws a ground grid beneath the model.</summary>
        public bool Grid { get; set; }
        /// <summary>Draws the local world axes.</summary>
        public bool Axes { get; set; }
        /// <summary>Draws the model's world-space bounding box.</summary>
        public bool Bounds { get; set; }
        /// <summary>Creates an oblique textured view with grid and axes.</summary>
        public ModelThumbnailSettings() { Yaw = .5; Pitch = .3; Textures = Grid = Axes = true; }
    }
    /// <summary>Static orthographic CPU inspection renderer. Uses a depth buffer and alpha cutoff; does not simulate animation, skinning, shaders, lights or transparency blending.</summary>
    public static class ModelThumbnailRenderer
    {
        private sealed class Triangle { internal ModelVector3[] World, Screen; internal ModelVector2[] UV; internal TextureLevel Texture; internal double Light; }
        /// <summary>Renders an owned bitmap. The caller disposes it; model and supplied BGRA texture levels are borrowed. Limits: 1024 square, 100000 faces, 500000 vertices and 100 million raster samples.</summary>
        public static Bitmap Render(ModelDocument model,int width,int height,ModelThumbnailSettings settings,Func<string,TextureLevel> textureResolver = null)
        {
            if (model == null || settings == null) throw new ArgumentNullException(model == null ? "model" : "settings"); if (width < 16 || height < 16 || width > 1024 || height > 1024) throw new ArgumentOutOfRangeException("width","Thumbnail dimensions must be between 16 and 1024 pixels."); if (Double.IsNaN(settings.Yaw) || Double.IsInfinity(settings.Yaw) || Double.IsNaN(settings.Pitch) || Double.IsInfinity(settings.Pitch)) throw new ArgumentException("Camera angles must be finite.");
            var triangles = new List<Triangle>(); var textures = new Dictionary<string,TextureLevel>(StringComparer.OrdinalIgnoreCase); long vertices = 0,textureBytes = 0;
            var min = new ModelVector3(Double.MaxValue,Double.MaxValue,Double.MaxValue); var max = -min;
            for (int node = 0; node < model.NodeCount; node++) {
                var mesh = model.Nodes[node].Mesh; if (mesh == null || !mesh.Render) continue; vertices += mesh.VertexCount; if (vertices > 500000 || triangles.Count + mesh.FaceCount > 100000) throw new InvalidDataException("Model exceeds the thumbnail geometry limits. Open it in the Model Editor."); mesh.Validate();
                var transform = model.GetWorldMatrix(node); var points = mesh.Vertices.Select(transform.TransformPoint).ToArray(); foreach (var point in points) { if (!point.IsFinite) throw new InvalidDataException("Model has non-finite world coordinates."); min = ModelVector3.Min(min,point); max = ModelVector3.Max(max,point); }
                TextureLevel texture = null; string name = mesh.Bitmap ?? "";
                if (settings.Textures && textureResolver != null && name.Length > 0 && !name.Equals("NULL",StringComparison.OrdinalIgnoreCase)) { if (!textures.TryGetValue(name,out texture)) { if (textures.Count >= 128) throw new InvalidDataException("Thumbnail uses more than 128 textures."); texture = textureResolver(name); if (texture != null) { if (texture.Width <= 0 || texture.Height <= 0 || texture.Pixels == null || (long)texture.Width*texture.Height*4 != texture.Pixels.Length) throw new InvalidDataException("Invalid thumbnail texture level."); textureBytes += texture.Pixels.Length; if (textureBytes > 64L*1024*1024) throw new InvalidDataException("Thumbnail textures exceed 64 MiB."); } textures.Add(name,texture); } }
                foreach (var face in mesh.Faces) { var world = new[] { points[face.VertexA],points[face.VertexB],points[face.VertexC] }; var normal = ModelVector3.Cross(world[1]-world[0],world[2]-world[0]).Normalized(); var uv = face.TextureA >= 0 && face.TextureB >= 0 && face.TextureC >= 0 ? new[] { mesh.TextureVertices[face.TextureA],mesh.TextureVertices[face.TextureB],mesh.TextureVertices[face.TextureC] } : null; triangles.Add(new Triangle { World = world,UV = uv,Texture = texture,Light = .45 + .55*Math.Abs(ModelVector3.Dot(normal,new ModelVector3(.3,-.4,.85).Normalized())) }); }
            }
            double cy = Math.Cos(settings.Yaw),sy = Math.Sin(settings.Yaw),cp = Math.Cos(settings.Pitch),sp = Math.Sin(settings.Pitch);
            Func<ModelVector3,ModelVector3> project = p => { double depth = p.Y*cy-p.X*sy; return new ModelVector3(p.X*cy+p.Y*sy,p.Z*cp-depth*sp,depth*cp+p.Z*sp); };
            var projected = triangles.SelectMany(t => t.World).Select(project).ToArray(); if (projected.Any(p => !p.IsFinite)) throw new InvalidDataException("Model projection exceeds finite coordinate limits."); double left = projected.Length == 0 ? -1 : projected.Min(p => p.X),right = projected.Length == 0 ? 1 : projected.Max(p => p.X),bottom = projected.Length == 0 ? -1 : projected.Min(p => p.Y),top = projected.Length == 0 ? 1 : projected.Max(p => p.Y); if (Double.IsInfinity(right-left) || Double.IsInfinity(top-bottom)) throw new InvalidDataException("Model extent exceeds finite coordinate limits."); double scale = Math.Min(Math.Max(1,width-24)/Math.Max(.01,right-left),Math.Max(1,height-24)/Math.Max(.01,top-bottom));
            Func<ModelVector3,ModelVector3> screen = p => { var q = project(p); return new ModelVector3(width*.5+(q.X-(left+right)*.5)*scale,height*.5-(q.Y-(bottom+top)*.5)*scale,q.Z); };
            Func<ModelVector3,PointF> screen2 = p => { var q = screen(p); return new PointF((float)q.X,(float)q.Y); };
            var image = new Bitmap(width,height); try {
                using (var g = Graphics.FromImage(image)) { g.Clear(Color.FromArgb(25,29,37)); if (settings.Grid && projected.Length > 0) { double extent = Math.Max(max.X-min.X,max.Y-min.Y); if (extent < .01) extent = 1; using (var pen = new Pen(Color.FromArgb(45,52,62))) for (int i = 0; i <= 10; i++) { double step = extent*i/10; g.DrawLine(pen,screen2(new ModelVector3(min.X+step,min.Y,min.Z)),screen2(new ModelVector3(min.X+step,min.Y+extent,min.Z))); g.DrawLine(pen,screen2(new ModelVector3(min.X,min.Y+step,min.Z)),screen2(new ModelVector3(min.X+extent,min.Y+step,min.Z))); } } }
                if (!settings.Wireframe) {
                    var level = TextureLevel.FromBitmap(image); var depth = Enumerable.Repeat(Double.NegativeInfinity,width*height).ToArray(); long samples = 0;
                    foreach (var triangle in triangles) { triangle.Screen = triangle.World.Select(screen).ToArray(); Raster(triangle,level,depth,ref samples); } image.Dispose(); image = level.CreateBitmap();
                }
                using (var g = Graphics.FromImage(image)) {
                    if (settings.Wireframe) using (var pen = new Pen(Color.FromArgb(140,180,230),.6f)) foreach (var triangle in triangles) g.DrawPolygon(pen,triangle.World.Select(screen2).ToArray());
                    if (projected.Length > 0 && settings.Bounds) { var corners = new ModelVector3[8]; for (int i = 0; i < 8; i++) corners[i] = new ModelVector3((i&1) == 0 ? min.X : max.X,(i&2) == 0 ? min.Y : max.Y,(i&4) == 0 ? min.Z : max.Z); using (var pen = new Pen(Color.Goldenrod)) for (int i = 0; i < 8; i++) foreach (int bit in new[] { 1,2,4 }) if ((i&bit) == 0) g.DrawLine(pen,screen2(corners[i]),screen2(corners[i|bit])); }
                    if (projected.Length > 0 && settings.Axes) { double length = Math.Max(.1,(max-min).Length*.3); var origin = new ModelVector3((min.X+max.X)*.5,(min.Y+max.Y)*.5,min.Z); var axes = new[] { ModelVector3.UnitX,ModelVector3.UnitY,ModelVector3.UnitZ }; var colours = new[] { Color.IndianRed,Color.LightGreen,Color.CornflowerBlue }; for (int i = 0; i < 3; i++) using (var pen = new Pen(colours[i],2)) g.DrawLine(pen,screen2(origin),screen2(origin+axes[i]*length)); }
                } return image;
            } catch { image.Dispose(); throw; }
        }
        private static double Edge(ModelVector3 a,ModelVector3 b,double x,double y) { return (x-a.X)*(b.Y-a.Y)-(y-a.Y)*(b.X-a.X); }
        private static void Raster(Triangle t,TextureLevel image,double[] depths,ref long samples)
        {
            var a = t.Screen[0]; var b = t.Screen[1]; var c = t.Screen[2]; double area = Edge(a,b,c.X,c.Y); if (Math.Abs(area) < 1e-10) return;
            int x0 = Math.Max(0,(int)Math.Floor(Math.Min(a.X,Math.Min(b.X,c.X)))),x1 = Math.Min(image.Width-1,(int)Math.Ceiling(Math.Max(a.X,Math.Max(b.X,c.X)))); int y0 = Math.Max(0,(int)Math.Floor(Math.Min(a.Y,Math.Min(b.Y,c.Y)))),y1 = Math.Min(image.Height-1,(int)Math.Ceiling(Math.Max(a.Y,Math.Max(b.Y,c.Y)))); samples += (long)(x1-x0+1)*(y1-y0+1); if (samples > 100000000) throw new InvalidDataException("Model exceeds the thumbnail raster-work limit.");
            for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) { double w0 = Edge(b,c,x+.5,y+.5)/area,w1 = Edge(c,a,x+.5,y+.5)/area,w2 = 1-w0-w1; if (w0 < 0 || w1 < 0 || w2 < 0) continue; double depth = a.Z*w0+b.Z*w1+c.Z*w2; int pixel = y*image.Width+x; if (depth < depths[pixel]) continue;
                int blue = 190,green = 160,red = 130; if (t.Texture != null && t.UV != null) { double u = t.UV[0].X*w0+t.UV[1].X*w1+t.UV[2].X*w2,v = t.UV[0].Y*w0+t.UV[1].Y*w1+t.UV[2].Y*w2; int tx = Math.Min(t.Texture.Width-1,(int)((u-Math.Floor(u))*t.Texture.Width)),ty = Math.Min(t.Texture.Height-1,(int)((1-(v-Math.Floor(v)))*t.Texture.Height)); int source = (ty*t.Texture.Width+tx)*4; if (t.Texture.Pixels[source+3] < 128) continue; blue = t.Texture.Pixels[source]; green = t.Texture.Pixels[source+1]; red = t.Texture.Pixels[source+2]; }
                depths[pixel] = depth; pixel *= 4; image.Pixels[pixel] = (byte)(blue*t.Light); image.Pixels[pixel+1] = (byte)(green*t.Light); image.Pixels[pixel+2] = (byte)(red*t.Light); image.Pixels[pixel+3] = 255;
            }
        }
    }
}
