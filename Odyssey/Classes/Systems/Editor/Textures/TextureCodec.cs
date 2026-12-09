// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using Odyssey.Classes.Systems.FileFormats.Media;

namespace Odyssey.Classes.Systems.Editor.Textures
{
    /// <summary>Bounded PC TPC/DDS mip and cube transport, plus standard image exchange. Cube faces use stored order/orientation; no display rotation is written back.</summary>
    public static class TextureCodec
    {
        /// <summary>Maps a filename extension to a supported container identifier; JPG becomes JPEG.</summary>
        public static string FormatFor(string name)
        { string format = Path.GetExtension(name).TrimStart('.').ToUpperInvariant(); return format == "JPG" ? "JPEG" : format; }
        /// <summary>Reads a bounded PC texture into independent faces and mip levels. Unsupported layouts fail explicitly.</summary>
        public static TextureData Decode(byte[] bytes, string name)
        {
            if (bytes == null || bytes.Length == 0 || bytes.Length > 134217728) throw new InvalidDataException("Texture input must be between 1 byte and 128 MiB.");
            string format = FormatFor(name); TextureData result;
            if (format == "TPC") result = ReadTpc(bytes);
            else if (format == "DDS") result = ReadDds(bytes);
            else {
                TextureLevel level;
                if (format == "TGA") {
                    if (bytes.Length < 18) throw new InvalidDataException("The TGA header is incomplete."); TextureData.CheckDimensions(U16(bytes, 12), U16(bytes, 14));
                    var decoded = new clsTGASystem().Decode(bytes); using (var bitmap = new clsTGASystem().CreateBitmap(decoded)) level = TextureLevel.FromBitmap(bitmap);
                } else if (new[] { "PNG", "BMP", "JPEG" }.Contains(format)) {
                    using (var stream = new MemoryStream(bytes, false)) using (var image = Image.FromStream(stream, false, true)) { TextureData.CheckDimensions(image.Width, image.Height); if (image.GetFrameCount(new FrameDimension(image.FrameDimensionsList[0])) != 1) throw new NotSupportedException("Multi-frame images need explicit frame extraction."); var bitmap = image as Bitmap; if (bitmap == null) throw new NotSupportedException("A raster bitmap is required."); level = TextureLevel.FromBitmap(bitmap); }
                } else throw new NotSupportedException("Open TPC, DDS, TGA, PNG, BMP or JPEG textures.");
                result = new TextureData { Format = format, Encoding = format == "JPEG" ? TextureEncoding.RGB : TextureEncoding.RGBA }; result.Faces.Add(new List<TextureLevel> { level });
            }
            result.Validate(); foreach (var face in result.Faces) foreach (var level in face) if (level.Encoded != null) level.EncodedPixelHash = level.PixelHash(); return result;
        }
        private static TextureData ReadTpc(byte[] bytes)
        {
            if (bytes.Length < 128) throw new InvalidDataException("The TPC header is incomplete.");
            int width = U16(bytes, 8), storedHeight = U16(bytes, 10), encoding = bytes[12], mips = bytes[13], size = I32(bytes, 0); bool compressed = size > 0;
            if (size < 0) throw new InvalidDataException("Negative TPC data size.");
            bool cube = compressed && storedHeight == (long)width * 6; int height = cube ? storedHeight / 6 : storedHeight;
            TextureEncoding kind = encoding == 2 ? compressed ? TextureEncoding.DXT1 : TextureEncoding.RGB : encoding == 4 ? compressed ? TextureEncoding.DXT5 : TextureEncoding.RGBA : encoding == 1 && !compressed ? TextureEncoding.Gray : throwEncoding();
            ValidateLayout(width, height, mips, cube ? 6 : 1);
            if (compressed && size != EncodedSize(width, height, kind)) throw new NotSupportedException("TPC base size does not match a standard PC image/cube layout. Animated and platform-specific layouts are not rewritten.");
            var result = new TextureData { Format = "TPC", Encoding = kind, AlphaTest = BitConverter.ToSingle(bytes, 4), Header = bytes.Take(128).ToArray() };
            int offset = 128; for (int face = 0; face < (cube ? 6 : 1); face++) { var chain = new List<TextureLevel>(); int w = width, h = height; for (int mip = 0; mip < mips; mip++) { int length = EncodedSize(w, h, kind); Require(bytes, offset, length); byte[] data = Slice(bytes, offset, length); chain.Add(new TextureLevel { Width = w, Height = h, Pixels = DecodePixels(data, w, h, kind, true), Encoded = data, EncodedAs = kind, SourceOffset = offset, SourceSize = length }); offset += length; w = Math.Max(1, w / 2); h = Math.Max(1, h / 2); } result.Faces.Add(chain); }
            if (bytes.Length - offset > 1048576) throw new InvalidDataException("TPC TXI footer exceeds 1 MiB."); result.OriginalTxi = Slice(bytes, offset, bytes.Length - offset); result.Txi = System.Text.Encoding.GetEncoding(1252).GetString(result.OriginalTxi).TrimEnd('\0'); result.OriginalTxiText = result.Txi; return result;
        }
        private static TextureEncoding throwEncoding() { throw new NotSupportedException("This PC texture editor supports grayscale, RGB, RGBA, DXT1 and DXT5. Xbox swizzled encodings are not rewritten."); }
        private static TextureData ReadDds(byte[] bytes)
        {
            if (bytes.Length < 128 || System.Text.Encoding.ASCII.GetString(bytes, 0, 4) != "DDS " || I32(bytes, 4) != 124 || I32(bytes, 76) != 32) throw new InvalidDataException("Invalid DDS header.");
            int width = I32(bytes, 16), height = I32(bytes, 12), mips = Math.Max(1, I32(bytes, 28)); uint caps = BitConverter.ToUInt32(bytes, 112); bool cube = (caps & 0x200) != 0;
            if ((caps & 0x200000) != 0 || I32(bytes, 24) > 1) throw new NotSupportedException("Volume DDS textures are not supported."); if (cube && (caps & 0xfc00) != 0xfc00) throw new InvalidDataException("DDS cube maps must contain all six faces.");
            string four = System.Text.Encoding.ASCII.GetString(bytes, 84, 4); TextureEncoding kind; bool raw = (I32(bytes, 80) & 4) == 0;
            if (!raw) kind = four == "DXT1" ? TextureEncoding.DXT1 : four == "DXT5" ? TextureEncoding.DXT5 : throwEncoding();
            else { int bits = I32(bytes, 88); if ((bits != 24 && bits != 32) || I32(bytes, 92) != 0xff0000 || I32(bytes, 96) != 0xff00 || I32(bytes, 100) != 0xff || (bits == 32 && BitConverter.ToUInt32(bytes, 104) != 0xff000000)) throw new NotSupportedException("Uncompressed DDS import requires standard BGR24 or BGRA32 channel masks."); kind = bits == 24 ? TextureEncoding.RGB : TextureEncoding.RGBA; if ((I32(bytes, 8) & 8) != 0 && I32(bytes, 20) != width * bits / 8) throw new NotSupportedException("Padded DDS rows need conversion to tightly packed pixels first."); }
            ValidateLayout(width, height, mips, cube ? 6 : 1); var result = new TextureData { Format = "DDS", Encoding = kind }; int offset = 128;
            for (int face = 0; face < (cube ? 6 : 1); face++) { var chain = new List<TextureLevel>(); int w = width, h = height; for (int mip = 0; mip < mips; mip++) { int length = EncodedSize(w, h, kind); Require(bytes, offset, length); byte[] data = Slice(bytes, offset, length); byte[] pixels = DecodePixels(data, w, h, kind, false); chain.Add(new TextureLevel { Width = w, Height = h, Pixels = pixels, SourceOffset = offset, SourceSize = length }); offset += length; w = Math.Max(1, w / 2); h = Math.Max(1, h / 2); } result.Faces.Add(chain); }
            if (offset != bytes.Length) throw new NotSupportedException("DDS contains additional array/trailing data; refusing to discard it."); return result;
        }
        private static void ValidateLayout(int width, int height, int mips, int faces)
        {
            TextureData.CheckDimensions(width, height); if (mips < 1 || mips > TextureData.MaximumMipCount(width, height)) throw new InvalidDataException("Invalid mip count."); long pixels = 0; for (int i = 0; i < mips; i++) { pixels += (long)width * height * faces; width = Math.Max(1, width / 2); height = Math.Max(1, height / 2); } if (pixels > TextureData.MaximumPixels) throw new InvalidDataException("Texture faces and mips exceed the 64 MiB decoded budget.");
        }
        /// <summary>Serializes the complete texture; single-image formats refuse multi-face or multi-mip data.</summary>
        public static byte[] Encode(TextureData texture, string format)
        {
            texture.Validate(); format = format.ToUpperInvariant(); if (format == "JPG") format = "JPEG";
            if (format == "TPC" && System.Text.RegularExpressions.Regex.IsMatch(texture.Txi, @"(?im)^\s*proceduretype\s+cycle\b")) throw new NotSupportedException("Animated cycle TPC output requires a frame-aware encoder.");
            if (format == "TPC") return WriteTpc(texture); if (format == "DDS") return WriteDds(texture);
            if (texture.IsCube || texture.MipCount > 1) throw new InvalidOperationException("This image format stores one image. Export the selected face/mip or remove lower levels explicitly.");
            if (texture.Encoding == TextureEncoding.DXT1 || texture.Encoding == TextureEncoding.DXT5) throw new ArgumentException("DXT encoding is available only for TPC and DDS. Choose RGB, RGBA or Gray for image output.");
            return EncodeLevel(texture.Faces[0][0], format, texture.Encoding);
        }
        /// <summary>Exports one selected image as TGA, PNG, BMP or JPEG; no TXI sidecar is written.</summary>
        public static byte[] EncodeLevel(TextureLevel level, string format, TextureEncoding encoding)
        {
            format = format.ToUpperInvariant(); if (format == "JPG") format = "JPEG";
            if (format == "TGA") {
                if (encoding == TextureEncoding.DXT1 || encoding == TextureEncoding.DXT5) throw new ArgumentException("TGA uses RGB, RGBA or grayscale encoding.");
                int bpp = encoding == TextureEncoding.Gray ? 1 : encoding == TextureEncoding.RGB ? 3 : 4;
                using (var stream = new MemoryStream()) using (var writer = new BinaryWriter(stream)) { var header = new byte[18]; header[2] = (byte)(bpp == 1 ? 3 : 2); Put16(header, 12, level.Width); Put16(header, 14, level.Height); header[16] = (byte)(bpp * 8); header[17] = (byte)(32 + (bpp == 4 ? 8 : 0)); writer.Write(header); for (int i = 0; i < level.Pixels.Length; i += 4) { if (bpp == 1) writer.Write(Gray(level.Pixels, i)); else { writer.Write(level.Pixels, i, bpp); } } return stream.ToArray(); }
            }
            if (format != "PNG" && format != "BMP" && format != "JPEG") throw new ArgumentException("Export a single image as PNG, TGA, BMP or JPEG.");
            var converted = level.Clone(); if (encoding == TextureEncoding.Gray || encoding == TextureEncoding.RGB || format == "JPEG") for (int i = 0; i < converted.Pixels.Length; i += 4) { if (encoding == TextureEncoding.Gray) converted.Pixels[i] = converted.Pixels[i + 1] = converted.Pixels[i + 2] = Gray(converted.Pixels, i); converted.Pixels[i + 3] = 255; }
            if (format == "BMP") {
                // BITMAPV4HEADER explicitly declares alpha; the old GDI BMP writer otherwise loses it on reload.
                byte[] header = new byte[122]; header[0] = (byte)'B'; header[1] = (byte)'M'; Put32(header, 2, header.Length + converted.Pixels.Length); Put32(header, 10, header.Length); Put32(header, 14, 108); Put32(header, 18, level.Width); Put32(header, 22, -level.Height); Put16(header, 26, 1); Put16(header, 28, 32); Put32(header, 30, 3); Put32(header, 34, converted.Pixels.Length); Put32(header, 54, 0xff0000); Put32(header, 58, 0xff00); Put32(header, 62, 0xff); Put32(header, 66, unchecked((int)0xff000000)); Put32(header, 70, 0x73524742);
                using (var stream = new MemoryStream()) { stream.Write(header, 0, header.Length); stream.Write(converted.Pixels, 0, converted.Pixels.Length); return stream.ToArray(); }
            }
            using (var bitmap = converted.CreateBitmap()) using (var stream = new MemoryStream()) { bitmap.Save(stream, format == "PNG" ? ImageFormat.Png : format == "BMP" ? ImageFormat.Bmp : ImageFormat.Jpeg); return stream.ToArray(); }
        }
        private static byte[] WriteTpc(TextureData texture)
        {
            bool compressed = texture.Encoding == TextureEncoding.DXT1 || texture.Encoding == TextureEncoding.DXT5;
            if (texture.IsCube && !compressed) throw new InvalidOperationException("PC TPC cube maps require DXT1 or DXT5; choose DDS for uncompressed cube exchange.");
            if (texture.IsCube && texture.Height * 6 >= 32768) throw new InvalidDataException("The stored TPC cube height exceeds its header range.");
            byte[] header = texture.Header == null ? new byte[128] : (byte[])texture.Header.Clone(); Put32(header, 0, compressed ? EncodedSize(texture.Width, texture.Height, texture.Encoding) : 0); Buffer.BlockCopy(BitConverter.GetBytes(texture.AlphaTest), 0, header, 4, 4); Put16(header, 8, texture.Width); Put16(header, 10, texture.Height * texture.Faces.Count); header[12] = (byte)(texture.Encoding == TextureEncoding.Gray ? 1 : texture.Encoding == TextureEncoding.RGB || texture.Encoding == TextureEncoding.DXT1 ? 2 : 4); header[13] = (byte)texture.MipCount;
            using (var stream = new MemoryStream()) using (var writer = new BinaryWriter(stream)) { writer.Write(header); foreach (var face in texture.Faces) foreach (var level in face) writer.Write(level.Encoded != null && level.EncodedAs == texture.Encoding && level.PixelHash() == level.EncodedPixelHash ? level.Encoded : EncodePixels(level, texture.Encoding, true)); writer.Write(TxiBytes(texture)); return stream.ToArray(); }
        }
        private static byte[] WriteDds(TextureData texture)
        {
            if (texture.Encoding == TextureEncoding.Gray) throw new ArgumentException("Choose RGB/RGBA or DXT encoding for DDS."); bool compressed = texture.Encoding == TextureEncoding.DXT1 || texture.Encoding == TextureEncoding.DXT5; bool alpha = texture.Encoding == TextureEncoding.RGBA || texture.Encoding == TextureEncoding.DXT5;
            byte[] header = new byte[128]; Buffer.BlockCopy(System.Text.Encoding.ASCII.GetBytes("DDS "), 0, header, 0, 4); Put32(header, 4, 124); Put32(header, 8, 0x1007 | (compressed ? 0x80000 : 8) | (texture.MipCount > 1 ? 0x20000 : 0)); Put32(header, 12, texture.Height); Put32(header, 16, texture.Width); Put32(header, 20, compressed ? EncodedSize(texture.Width, texture.Height, texture.Encoding) : texture.Width * (alpha ? 4 : 3)); Put32(header, 28, texture.MipCount); Put32(header, 76, 32); Put32(header, 80, compressed ? 4 : 0x40 | (alpha ? 1 : 0));
            if (compressed) Buffer.BlockCopy(System.Text.Encoding.ASCII.GetBytes(alpha ? "DXT5" : "DXT1"), 0, header, 84, 4); else { Put32(header, 88, alpha ? 32 : 24); Put32(header, 92, 0xff0000); Put32(header, 96, 0xff00); Put32(header, 100, 0xff); if (alpha) Put32(header, 104, unchecked((int)0xff000000)); }
            Put32(header, 108, 0x1000 | (texture.MipCount > 1 ? 0x400008 : 0) | (texture.IsCube ? 8 : 0)); Put32(header, 112, texture.IsCube ? 0xfe00 : 0);
            using (var stream = new MemoryStream()) using (var writer = new BinaryWriter(stream)) { writer.Write(header); foreach (var face in texture.Faces) foreach (var level in face) writer.Write(EncodePixels(level, texture.Encoding, false)); return stream.ToArray(); }
        }
        internal static byte[] TxiBytes(TextureData texture)
        { if (texture.OriginalTxi != null && texture.Txi == texture.OriginalTxiText) return (byte[])texture.OriginalTxi.Clone(); return System.Text.Encoding.GetEncoding(1252, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback).GetBytes(texture.Txi); }
        private static byte[] DecodePixels(byte[] data, int width, int height, TextureEncoding encoding, bool tpc)
        {
            byte[] result;
            if (encoding == TextureEncoding.DXT1) result = clsDXTSystem.DecodeDXT1(data, width, height);
            else if (encoding == TextureEncoding.DXT5) result = clsDXTSystem.DecodeDXT5(data, width, height);
            else { result = new byte[width * height * 4]; int bpp = encoding == TextureEncoding.Gray ? 1 : encoding == TextureEncoding.RGB ? 3 : 4; for (int i = 0, j = 0; i < result.Length; i += 4, j += bpp) { result[i] = bpp == 1 ? data[j] : data[j + (tpc ? 2 : 0)]; result[i + 1] = bpp == 1 ? data[j] : data[j + 1]; result[i + 2] = bpp == 1 ? data[j] : data[j + (tpc ? 0 : 2)]; result[i + 3] = bpp == 4 ? data[j + 3] : (byte)255; } }
            if (tpc) Odyssey.Classes.Systems.Texture.clsImageSystem.FlipImageVertically(result, width * 4, height); return result;
        }
        private static byte[] EncodePixels(TextureLevel level, TextureEncoding encoding, bool tpc)
        {
            byte[] pixels = (byte[])level.Pixels.Clone(); if (tpc) Odyssey.Classes.Systems.Texture.clsImageSystem.FlipImageVertically(pixels, level.Width * 4, level.Height);
            if (encoding == TextureEncoding.DXT1 || encoding == TextureEncoding.DXT5) return TextureDxtEncoder.Encode(pixels, level.Width, level.Height, encoding == TextureEncoding.DXT5);
            int bpp = encoding == TextureEncoding.Gray ? 1 : encoding == TextureEncoding.RGB ? 3 : 4; byte[] result = new byte[level.Width * level.Height * bpp]; for (int i = 0, j = 0; i < pixels.Length; i += 4, j += bpp) { if (bpp == 1) result[j] = Gray(pixels, i); else { result[j] = pixels[i + (tpc ? 2 : 0)]; result[j + 1] = pixels[i + 1]; result[j + 2] = pixels[i + (tpc ? 0 : 2)]; if (bpp == 4) result[j + 3] = pixels[i + 3]; } } return result;
        }
        internal static int EncodedSize(int width, int height, TextureEncoding encoding) { return encoding == TextureEncoding.Gray ? checked(width * height) : clsTPCSystem.GetMipLevelSize(width, height, encoding == TextureEncoding.RGB || encoding == TextureEncoding.DXT1 ? 2 : 4, encoding == TextureEncoding.DXT1 || encoding == TextureEncoding.DXT5); }
        private static byte Gray(byte[] pixels, int index) { return (byte)((pixels[index + 2] * 299 + pixels[index + 1] * 587 + pixels[index] * 114 + 500) / 1000); }
        private static int U16(byte[] bytes, int offset) { return BitConverter.ToUInt16(bytes, offset); }
        private static int I32(byte[] bytes, int offset) { return BitConverter.ToInt32(bytes, offset); }
        private static void Put16(byte[] bytes, int offset, int value) { Buffer.BlockCopy(BitConverter.GetBytes((ushort)value), 0, bytes, offset, 2); }
        private static void Put32(byte[] bytes, int offset, int value) { Buffer.BlockCopy(BitConverter.GetBytes(value), 0, bytes, offset, 4); }
        private static void Require(byte[] bytes, int offset, int length) { if (offset < 0 || length < 0 || (long)offset + length > bytes.Length) throw new InvalidDataException("The texture mip/face data is truncated."); }
        private static byte[] Slice(byte[] bytes, int offset, int length) { var result = new byte[length]; Buffer.BlockCopy(bytes, offset, result, 0, length); return result; }
    }
}
