// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Odyssey.Classes.Systems.Editor.Textures
{
    /// <summary>Editable PC texture encodings. DXT encoding is lossy; RGB discards alpha.</summary>
    public enum TextureEncoding
    {
        /// <summary>Uncompressed RGB without alpha.</summary>
        RGB,
        /// <summary>Uncompressed RGBA with alpha.</summary>
        RGBA,
        /// <summary>Uncompressed eight-bit luminance.</summary>
        Gray,
        /// <summary>Lossy BC1 blocks with optional threshold transparency.</summary>
        DXT1,
        /// <summary>Lossy BC3 colour and interpolated alpha blocks.</summary>
        DXT5
    }
    /// <summary>A top-left BGRA mip level. Instances returned by a document are independent copies.</summary>
    public sealed class TextureLevel
    {
        /// <summary>Image width in pixels.</summary>
        public int Width { get; internal set; }
        /// <summary>Image height in pixels.</summary>
        public int Height { get; internal set; }
        /// <summary>Mutable top-left BGRA bytes in this independent draft.</summary>
        public byte[] Pixels { get; internal set; }
        internal byte[] Encoded;
        internal string EncodedPixelHash;
        internal TextureEncoding EncodedAs;
        /// <summary>Original payload byte offset, or -1 after replacement.</summary>
        public int SourceOffset { get; internal set; }
        /// <summary>Original encoded payload size, or zero after replacement.</summary>
        public int SourceSize { get; internal set; }
        /// <summary>Whether this level has no reusable original payload.</summary>
        public bool Modified { get { return Encoded == null; } }
        internal TextureLevel Clone() { return new TextureLevel { Width = Width, Height = Height, Pixels = (byte[])Pixels.Clone(), Encoded = Encoded, EncodedPixelHash = EncodedPixelHash, EncodedAs = EncodedAs, SourceOffset = SourceOffset, SourceSize = SourceSize }; }
        internal string PixelHash() { using (var hash = System.Security.Cryptography.SHA256.Create()) return BitConverter.ToString(hash.ComputeHash(Pixels)); }
        /// <summary>Creates an owned bitmap; the caller must dispose it.</summary>
        public Bitmap CreateBitmap()
        {
            var image = new Bitmap(Width, Height, PixelFormat.Format32bppArgb); var data = image.LockBits(new Rectangle(0, 0, Width, Height), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
            try { for (int y = 0; y < Height; y++) Marshal.Copy(Pixels, y * Width * 4, IntPtr.Add(data.Scan0, y * data.Stride), Width * 4); } finally { image.UnlockBits(data); } return image;
        }
        /// <summary>Copies an image into bounded top-left BGRA pixels.</summary>
        public static TextureLevel FromBitmap(Bitmap image)
        {
            TextureData.CheckDimensions(image.Width, image.Height); var level = new TextureLevel { Width = image.Width, Height = image.Height, Pixels = new byte[checked(image.Width * image.Height * 4)], SourceOffset = -1 };
            Bitmap converted = null; try {
                // Avoid compositing ARGB through Graphics: it erases RGB beneath alpha zero and rounds fractional-alpha colours.
                Bitmap source = image; if (image.PixelFormat != PixelFormat.Format32bppArgb) { converted = new Bitmap(image.Width, image.Height, PixelFormat.Format32bppArgb); using (var graphics = Graphics.FromImage(converted)) { graphics.CompositingMode = CompositingMode.SourceCopy; graphics.DrawImageUnscaled(image, 0, 0); } source = converted; }
                var data = source.LockBits(new Rectangle(0, 0, source.Width, source.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
                try { for (int y = 0; y < source.Height; y++) Marshal.Copy(IntPtr.Add(data.Scan0, y * data.Stride), level.Pixels, y * source.Width * 4, source.Width * 4); } finally { source.UnlockBits(data); }
            } finally { if (converted != null) converted.Dispose(); } return level;
        }
        internal void Changed() { Encoded = null; SourceOffset = -1; SourceSize = 0; }
    }
    /// <summary>A bounded draft of all texture faces and mip levels, with retained TXI text.</summary>
    public sealed class TextureData
    {
        /// <summary>Maximum combined pixel count across all faces and mip levels.</summary>
        public const int MaximumPixels = 16777216;
        /// <summary>TPC, DDS, TGA, PNG, BMP or JPEG output container.</summary>
        public string Format { get; set; }
        /// <summary>Pixel encoding selected for output.</summary>
        public TextureEncoding Encoding { get; set; }
        /// <summary>TPC header alpha-test value; other output formats do not store it.</summary>
        public float AlphaTest { get; set; }
        /// <summary>Complete TXI source, retaining unknown directives and comments.</summary>
        public string Txi { get; set; }
        /// <summary>One image chain or six cube-face chains, in stored resource order.</summary>
        public List<List<TextureLevel>> Faces { get; private set; }
        internal byte[] Header, OriginalTxi;
        internal string OriginalTxiText;
        /// <summary>Image width in pixels.</summary>
        public int Width { get { return Faces[0][0].Width; } }
        /// <summary>Image height in pixels.</summary>
        public int Height { get { return Faces[0][0].Height; } }
        /// <summary>Mip levels per face, including the base image.</summary>
        public int MipCount { get { return Faces[0].Count; } }
        /// <summary>Whether this draft contains six square faces.</summary>
        public bool IsCube { get { return Faces.Count == 6; } }
        /// <summary>Combined decoded BGRA storage size.</summary>
        public long PixelBytes { get { return Faces.Sum(face => face.Sum(level => (long)level.Pixels.Length)); } }
        /// <summary>Creates an empty RGBA/TGA draft; add one or six base images before validation.</summary>
        public TextureData() { Format = "TGA"; Encoding = TextureEncoding.RGBA; Txi = ""; Faces = new List<List<TextureLevel>>(); }
        internal TextureData Clone() { return new TextureData { Format = Format, Encoding = Encoding, AlphaTest = AlphaTest, Txi = Txi, Header = Header, OriginalTxi = OriginalTxi, OriginalTxiText = OriginalTxiText, Faces = Faces.Select(face => face.Select(level => level.Clone()).ToList()).ToList() }; }
        /// <summary>Rejects dimensions outside the bounded editing limits before allocating pixels.</summary>
        public static void CheckDimensions(int width, int height) { if (width <= 0 || height <= 0 || width > 8192 || height > 8192 || (long)width * height > MaximumPixels) throw new InvalidDataException("Textures are limited to 8192 per side and 16 million pixels across all faces and mip levels."); }
        /// <summary>Returns the number of halving levels down to one pixel.</summary>
        public static int MaximumMipCount(int width, int height) { int count = 1; while (width > 1 || height > 1) { width = Math.Max(1, width / 2); height = Math.Max(1, height / 2); count++; } return count; }
        /// <summary>Checks complete face/mip geometry, memory bounds and supported layout.</summary>
        public void Validate()
        {
            if (!new[] { "TPC", "TGA", "DDS", "PNG", "BMP", "JPEG" }.Contains(Format)) throw new InvalidDataException("Choose TPC, TGA, DDS, PNG, BMP or JPEG.");
            if (!Enum.IsDefined(typeof(TextureEncoding), Encoding) || Single.IsNaN(AlphaTest) || Single.IsInfinity(AlphaTest)) throw new InvalidDataException("Invalid texture encoding or alpha-test value.");
            if (Faces.Count != 1 && Faces.Count != 6) throw new InvalidDataException("A texture needs one image or six cube faces.");
            if (Faces.Any(face => face.Count == 0)) throw new InvalidDataException("Every face needs a base image.");
            if (MipCount > MaximumMipCount(Width, Height)) throw new InvalidDataException("Too many mipmap levels.");
            if (IsCube && Width != Height) throw new InvalidDataException("Cube faces must be square.");
            foreach (var face in Faces) { int width = Width, height = Height; if (face.Count != MipCount) throw new InvalidDataException("All cube faces need the same mip chain."); foreach (var level in face) { CheckDimensions(level.Width, level.Height); if (level.Width != width || level.Height != height || level.Pixels == null || level.Pixels.Length != width * height * 4) throw new InvalidDataException("Mipmap dimensions or pixel data do not match the texture."); width = Math.Max(1, width / 2); height = Math.Max(1, height / 2); } }
            if (PixelBytes > MaximumPixels * 4L) throw new InvalidDataException("The combined texture mip/face pixels exceed 64 MiB.");
            if (Txi == null || Txi.Length > 1048576 || Txi.IndexOf('\0') >= 0) throw new InvalidDataException("TXI must be text no larger than 1 MiB.");
            // Frame-packed cycle textures have a different payload layout; never rewrite them as ordinary 2D images.
            if (Format == "TPC" && System.Text.RegularExpressions.Regex.IsMatch(Txi, @"(?im)^\s*proceduretype\s+cycle\b")) throw new NotSupportedException("Animated cycle TPC layouts need a frame-aware editor; this editor cannot safely rewrite them.");
        }
        /// <summary>Replaces exactly one matching face/mip image without changing the other levels.</summary>
        public void ReplaceLevel(int face, int mip, TextureLevel replacement)
        { var previous = Faces[face][mip]; if (replacement.Width != previous.Width || replacement.Height != previous.Height) throw new ArgumentException("The replacement must match this mip's dimensions."); Faces[face][mip] = replacement.Clone(); Faces[face][mip].Changed(); }
        /// <summary>Retains each base image and removes its lower-resolution levels.</summary>
        public void RemoveMipmaps() { foreach (var face in Faces) if (face.Count > 1) face.RemoveRange(1, face.Count - 1); }
        /// <summary>Regenerates every lower level using alpha-aware area filtering.</summary>
        public void GenerateMipmaps()
        { CheckAllocation(Width, Height, Faces.Count, true); RemoveMipmaps(); foreach (var face in Faces) while (face.Last().Width > 1 || face.Last().Height > 1) face.Add(Resample(face.Last(), Math.Max(1, face.Last().Width / 2), Math.Max(1, face.Last().Height / 2), false)); Validate(); }
        /// <summary>Resamples all base faces. Existing lower levels are regenerated to avoid stale images.</summary>
        public void Resize(int width, int height, bool nearest)
        { CheckDimensions(width, height); if (IsCube && width != height) throw new ArgumentException("Cube faces must stay square."); bool mips = MipCount > 1; CheckAllocation(width, height, Faces.Count, mips); foreach (var face in Faces) face[0] = Resample(face[0], width, height, nearest); RemoveMipmaps(); if (mips) GenerateMipmaps(); }
        /// <summary>Crops a 2D base image and regenerates existing lower levels.</summary>
        public void Crop(Rectangle rectangle)
        { if (IsCube) throw new InvalidOperationException("Crop individual exported faces, then import matching square faces."); if (rectangle.Width <= 0 || rectangle.Height <= 0 || rectangle.X < 0 || rectangle.Y < 0 || (long)rectangle.X + rectangle.Width > Width || (long)rectangle.Y + rectangle.Height > Height) throw new ArgumentException("The crop rectangle must lie inside the base image."); bool mips = MipCount > 1; using (var bitmap = Faces[0][0].CreateBitmap()) using (var crop = bitmap.Clone(rectangle, PixelFormat.Format32bppArgb)) Faces[0][0] = TextureLevel.FromBitmap(crop); RemoveMipmaps(); if (mips) GenerateMipmaps(); }
        /// <summary>Applies a rotation or reflection to every face and mip.</summary>
        public void Transform(RotateFlipType transform)
        { foreach (var face in Faces) for (int i = 0; i < face.Count; i++) using (var bitmap = face[i].CreateBitmap()) { bitmap.RotateFlip(transform); face[i] = TextureLevel.FromBitmap(bitmap); } }
        /// <summary>Applies an alpha operation to every face and mip: invert, opaque, or threshold.</summary>
        public void Alpha(string operation, byte threshold)
        { if (operation != "invert" && operation != "opaque" && operation != "threshold") throw new ArgumentException("Unknown alpha operation."); foreach (var face in Faces) foreach (var level in face) { for (int i = 3; i < level.Pixels.Length; i += 4) level.Pixels[i] = operation == "invert" ? (byte)(255 - level.Pixels[i]) : operation == "opaque" ? (byte)255 : level.Pixels[i] >= threshold ? (byte)255 : (byte)0; level.Changed(); } if (operation != "opaque" && (Encoding == TextureEncoding.RGB || Encoding == TextureEncoding.Gray || Encoding == TextureEncoding.DXT1)) Encoding = TextureEncoding.RGBA; }
        /// <summary>Imports grayscale luminance as base-face alpha, then regenerates lower levels if present.</summary>
        public void ImportAlpha(int face, TextureLevel image)
        { if (image.Width != Width || image.Height != Height) throw new ArgumentException("The alpha image must match the base dimensions."); var level = Faces[face][0]; for (int i = 0; i < level.Pixels.Length; i += 4) level.Pixels[i + 3] = (byte)((image.Pixels[i + 2] * 299 + image.Pixels[i + 1] * 587 + image.Pixels[i] * 114 + 500) / 1000); level.Changed(); if (Encoding == TextureEncoding.RGB || Encoding == TextureEncoding.Gray || Encoding == TextureEncoding.DXT1) Encoding = TextureEncoding.RGBA; if (MipCount > 1) GenerateMipmaps(); }
        /// <summary>Counts red, green, blue and alpha values for one face/mip.</summary>
        public long[][] Histogram(int face, int mip)
        { var result = new[] { new long[256], new long[256], new long[256], new long[256] }; byte[] pixels = Faces[face][mip].Pixels; for (int i = 0; i < pixels.Length; i += 4) { result[0][pixels[i + 2]]++; result[1][pixels[i + 1]]++; result[2][pixels[i]]++; result[3][pixels[i + 3]]++; } return result; }
        private static void CheckAllocation(int width, int height, int faces, bool mips)
        { long pixels = (long)width * height * faces; while (mips && (width > 1 || height > 1)) { width = Math.Max(1, width / 2); height = Math.Max(1, height / 2); pixels += (long)width * height * faces; } if (pixels > MaximumPixels) throw new InvalidDataException("The requested faces and mip levels exceed the 64 MiB decoded budget."); }
        private static TextureLevel Resample(TextureLevel source, int width, int height, bool nearest)
        {
            CheckDimensions(width, height); var result = new TextureLevel { Width = width, Height = height, Pixels = new byte[width * height * 4], SourceOffset = -1 };
            // Area box filtering averages premultiplied colour and alpha, avoiding dark halos around transparent texels.
            for (int y = 0; y < height; y++) for (int x = 0; x < width; x++) {
                int target = (y * width + x) * 4;
                if (nearest) { int sx = Math.Min(source.Width - 1, (int)((x + .5) * source.Width / width)), sy = Math.Min(source.Height - 1, (int)((y + .5) * source.Height / height)); Buffer.BlockCopy(source.Pixels, (sy * source.Width + sx) * 4, result.Pixels, target, 4); continue; }
                double left = (double)x * source.Width / width, right = (double)(x + 1) * source.Width / width, top = (double)y * source.Height / height, bottom = (double)(y + 1) * source.Height / height, weight = 0, alpha = 0; var color = new double[3];
                for (int sy = (int)top; sy < Math.Ceiling(bottom); sy++) for (int sx = (int)left; sx < Math.Ceiling(right); sx++) { double area = (Math.Min(right, sx + 1) - Math.Max(left, sx)) * (Math.Min(bottom, sy + 1) - Math.Max(top, sy)); int index = (Math.Min(source.Height - 1, sy) * source.Width + Math.Min(source.Width - 1, sx)) * 4; double a = source.Pixels[index + 3]; weight += area; alpha += a * area; for (int c = 0; c < 3; c++) color[c] += source.Pixels[index + c] * a * area; }
                result.Pixels[target + 3] = (byte)Math.Max(0, Math.Min(255, Math.Round(alpha / weight))); for (int c = 0; c < 3; c++) result.Pixels[target + c] = alpha == 0 ? (byte)0 : (byte)Math.Max(0, Math.Min(255, Math.Round(color[c] / alpha)));
            } return result;
        }
    }
}
