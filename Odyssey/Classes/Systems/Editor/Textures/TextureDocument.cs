// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Odyssey.Classes.Systems.Diagnostics;
using Odyssey.Classes.Systems.Resources;

namespace Odyssey.Classes.Systems.Editor.Textures
{
    /// <summary>Transactional texture editing with bounded undo, exact untouched bytes and guarded paired texture/TXI saves.</summary>
    public sealed class TextureDocument
    {
        private TextureData data;
        private readonly List<TextureData> undo = new List<TextureData>(), redo = new List<TextureData>();
        private byte[] original, savedImage, savedSidecar;
        private string fingerprint, baseline, originalFingerprint, originalPixelFingerprint, originalFormat;
        /// <summary>Current resource filename.</summary>
        public string Name { get; private set; }
        /// <summary>Full loose-file source path, or empty for a resource buffer.</summary>
        public string SourcePath { get; private set; }
        /// <summary>Whether edits require saving a separate copy first.</summary>
        public bool IsReadOnly { get; private set; }
        /// <summary>Target K1=0, K2=1 or unspecified=-1.</summary>
        public int GameIndex { get; private set; }
        /// <summary>Current selected output container.</summary>
        public string Format { get { return data.Format; } }
        /// <summary>Whether current pixels or metadata differ from the accepted baseline.</summary>
        public bool HasChanges { get { return fingerprint != baseline; } }
        /// <summary>Whether a prior editable transaction can be restored.</summary>
        public bool CanUndo { get { return !IsReadOnly && undo.Count > 0; } }
        /// <summary>Whether an undone transaction can be reapplied.</summary>
        public bool CanRedo { get { return !IsReadOnly && redo.Count > 0; } }
        /// <summary>Loads resource bytes and an optional non-TPC TXI sidecar without writing files.</summary>
        public static TextureDocument Load(byte[] bytes, string name, int game, bool readOnly, byte[] sidecar)
        {
            var texture = TextureCodec.Decode(bytes, name); if (texture.Format != "TPC" && sidecar != null) { if (sidecar.Length > 1048576) throw new InvalidDataException("TXI exceeds 1 MiB."); texture.OriginalTxi = (byte[])sidecar.Clone(); texture.Txi = Encoding.GetEncoding(1252).GetString(sidecar).TrimEnd('\0'); texture.OriginalTxiText = texture.Txi; texture.Validate(); }
            var document = new TextureDocument { data = texture, Name = Path.GetFileName(name), SourcePath = "", IsReadOnly = readOnly, original = (byte[])bytes.Clone(), savedImage = (byte[])bytes.Clone(), savedSidecar = sidecar == null ? null : (byte[])sidecar.Clone(), originalFormat = texture.Format }; document.SelectGame(game); document.fingerprint = document.baseline = document.originalFingerprint = Fingerprint(texture); document.originalPixelFingerprint = Fingerprint(texture, false); return document;
        }
        /// <summary>Reads a texture and matching loose TXI sidecar with bounded input sizes.</summary>
        public static TextureDocument LoadFile(string path, int game, bool readOnly)
        { string full = Path.GetFullPath(path), sidecar = Path.ChangeExtension(full, ".txi"); var document = Load(ReadBounded(full, 134217728), Path.GetFileName(full), game, readOnly, TextureCodec.FormatFor(path) != "TPC" && File.Exists(sidecar) ? ReadBounded(sidecar, 1048576) : null); document.SourcePath = full; return document; }
        /// <summary>Creates a transparent unsaved RGBA texture.</summary>
        public static TextureDocument Create(string name, int width, int height, int game)
        { TextureData.CheckDimensions(width, height); using (var bitmap = new Bitmap(width, height)) { var texture = new TextureData(); texture.Faces.Add(new List<TextureLevel> { TextureLevel.FromBitmap(bitmap) }); var doc = Load(TextureCodec.Encode(texture, "TGA"), Path.ChangeExtension(name, ".tga"), game, false, null); doc.baseline = ""; return doc; } }
        /// <summary>Selects the target game without converting pixels.</summary>
        public void SelectGame(int game) { if (game < -1 || game > 1) throw new ArgumentOutOfRangeException("game"); GameIndex = game; }
        /// <summary>Returns a deep independent draft for inspection or editing.</summary>
        public TextureData Read() { return data.Clone(); }
        /// <summary>Commits one validated independent transaction; failures leave the document unchanged.</summary>
        public void Apply(Action<TextureData> operation)
        {
            Writable(); if (operation == null) throw new ArgumentNullException("operation"); var draft = data.Clone(); operation(draft); draft.Validate(); string next = Fingerprint(draft); if (next == fingerprint) return;
            // A caller may edit Pixels directly. Invalidate cached compressed levels whenever their decoded data changed.
            for (int face = 0; face < draft.Faces.Count; face++) for (int mip = 0; mip < draft.Faces[face].Count; mip++) {
                var level = draft.Faces[face][mip]; if (face >= data.Faces.Count || mip >= data.Faces[face].Count || level.Width != data.Faces[face][mip].Width || level.Height != data.Faces[face][mip].Height || !level.Pixels.SequenceEqual(data.Faces[face][mip].Pixels)) level.Changed();
            }
            undo.Add(data); data = draft.Clone(); fingerprint = next; redo.Clear(); TrimHistory();
        }
        private void TrimHistory() { while (undo.Count > 30 || undo.Sum(item => item.PixelBytes) + redo.Sum(item => item.PixelBytes) > 134217728) { if (undo.Count == 0) break; undo.RemoveAt(0); } }
        /// <summary>Restores the preceding transaction while retaining the saved baseline.</summary>
        public bool Undo() { Writable(); if (undo.Count == 0) return false; redo.Add(data); data = undo[undo.Count - 1]; undo.RemoveAt(undo.Count - 1); fingerprint = Fingerprint(data); return true; }
        /// <summary>Reapplies the next transaction.</summary>
        public bool Redo() { Writable(); if (redo.Count == 0) return false; undo.Add(data); data = redo[redo.Count - 1]; redo.RemoveAt(redo.Count - 1); fingerprint = Fingerprint(data); return true; }
        /// <summary>Returns exact original bytes when unchanged, otherwise encodes current content.</summary>
        public byte[] Serialize(string format)
        { if (format == originalFormat && (fingerprint == originalFingerprint || format != "TPC" && Fingerprint(data, false) == originalPixelFingerprint)) return (byte[])original.Clone(); return TextureCodec.Encode(data, format); }
        /// <summary>Returns original TXI bytes when unchanged, otherwise strict Windows-1252 source bytes.</summary>
        public byte[] GetTxiBytes() { return TextureCodec.TxiBytes(data); }
        /// <summary>Returns the non-TPC TXI sidecar required for a complete save package.</summary>
        public IDictionary<string, byte[]> Companions(string name, string format)
        { var result = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase); if (format != "TPC" && (data.Txi.Length > 0 || data.OriginalTxi != null)) result.Add(Path.ChangeExtension(Path.GetFileName(name), ".txi"), GetTxiBytes()); return result; }
        /// <summary>Writes the texture and any non-TPC TXI sidecar together. Callers must authorize every output path first.</summary>
        public string Save(string path, string format, bool overwrite, bool backup, bool continueEditing)
        {
            string full = Path.GetFullPath(path); if (TextureCodec.FormatFor(full) != format) throw new ArgumentException("The filename extension must match the texture format."); bool same = String.Equals(full, SourcePath, StringComparison.OrdinalIgnoreCase);
            if (same && IsReadOnly) throw new InvalidOperationException("Choose a separate output for a protected texture.");
            if (same) { CheckExternal(full, savedImage); if (originalFormat != "TPC") CheckExternal(Path.ChangeExtension(full, ".txi"), savedSidecar); }
            byte[] bytes = Serialize(format); var outputs = new Dictionary<string, byte[]>(Companions(Path.GetFileName(full), format), StringComparer.OrdinalIgnoreCase); outputs.Add(Path.GetFileName(full), bytes);
            if (!same && !String.IsNullOrEmpty(SourcePath) && format != "TPC" && originalFormat != "TPC" && Path.ChangeExtension(full, ".txi").Equals(Path.ChangeExtension(SourcePath, ".txi"), StringComparison.OrdinalIgnoreCase) && (savedSidecar == null ? GetTxiBytes().Length > 0 : !GetTxiBytes().SequenceEqual(savedSidecar))) throw new IOException("This copy would replace the source texture's TXI. Choose a different basename or folder for the pair.");
            // Decode before publication: unsupported or malformed generated output never becomes the saved baseline.
            var decoded = TextureCodec.Decode(bytes, "check." + format.ToLowerInvariant()); CopySidecar(decoded);
            var written = ResourcePackageWriter.Write(Path.GetDirectoryName(full), outputs, overwrite, backup);
            if (continueEditing) { SourcePath = full; Name = Path.GetFileName(full); IsReadOnly = false; Accept(bytes, decoded); savedSidecar = outputs.ContainsKey(Path.ChangeExtension(Name, ".txi")) ? outputs[Path.ChangeExtension(Name, ".txi")] : null; }
            return String.Join("; ", written.Where(item => !String.IsNullOrEmpty(item.BackupPath)).Select(item => item.BackupPath));
        }
        /// <summary>Accepts a successful containing-resource save, retaining undo and decoded published pixels.</summary>
        public void AcceptContainerSave()
        { Writable(); byte[] bytes = Serialize(data.Format); var decoded = TextureCodec.Decode(bytes, "saved." + data.Format.ToLowerInvariant()); CopySidecar(decoded); Accept(bytes, decoded); }
        private void CopySidecar(TextureData decoded) { if (decoded.Format != "TPC" && (data.Txi.Length > 0 || data.OriginalTxi != null)) { decoded.Txi = data.Txi; decoded.OriginalTxi = GetTxiBytes(); decoded.OriginalTxiText = data.Txi; } }
        private void Accept(byte[] bytes, TextureData decoded) { data = decoded; original = savedImage = (byte[])bytes.Clone(); originalFormat = data.Format; fingerprint = baseline = originalFingerprint = Fingerprint(data); originalPixelFingerprint = Fingerprint(data, false); }
        /// <summary>Reports structural checks and explicit conversion/runtime limitations.</summary>
        public DiagnosticReport Validate()
        {
            var report = new DiagnosticReport(); try { data.Validate(); report.Checks.Add("All face and mip dimensions and pixel buffers are consistent."); } catch (Exception error) { report.Errors.Add(error.Message); }
            if ((data.Width & (data.Width - 1)) != 0 || (data.Height & (data.Height - 1)) != 0) report.Warnings.Add("The dimensions are not powers of two. Check the target game's texture requirements before packaging.");
            if (data.Encoding == TextureEncoding.DXT1 || data.Encoding == TextureEncoding.DXT5) report.Warnings.Add("Changed compressed levels use basic lossy DXT encoding. Review the result; untouched TPC levels retain their original compressed bytes.");
            if (data.Encoding == TextureEncoding.RGB || data.Encoding == TextureEncoding.Gray || data.Format == "JPEG") if (data.Faces.Any(face => face.Any(level => Enumerable.Range(0, level.Pixels.Length / 4).Any(i => level.Pixels[i * 4 + 3] != 255)))) report.Warnings.Add("The selected output encoding discards alpha. Choose RGBA or DXT5 to retain smooth transparency.");
            if (data.Format != "TPC" && data.Format != "DDS" && (data.IsCube || data.MipCount > 1)) report.Errors.Add("This output format cannot store multiple faces or mip levels. Export one selected image or convert to TPC/DDS.");
            if (data.IsCube) report.Checks.Add("Six square faces use stored resource order and orientation; the preview does not apply engine cube-map transforms.");
            if (data.Format != "TPC" && data.Format != "DDS") report.Warnings.Add("Pixel edits re-encode this image. File-specific extra metadata may be omitted; unchanged images retain their original bytes.");
            report.SkippedChecks.Add("TXI shader behaviour, engine texture limits and in-game rendering were not executed."); return report;
        }
        private void Writable() { if (IsReadOnly) throw new InvalidOperationException("Save a separate copy before editing this protected texture."); }
        private static void CheckExternal(string path, byte[] expected) { if (expected == null ? File.Exists(path) : !File.Exists(path) || !ReadBounded(path, 134217728).SequenceEqual(expected)) throw new IOException("The texture or TXI changed outside this editor. Reopen it or Save As: " + path); }
        private static byte[] ReadBounded(string path, long limit) { if (new FileInfo(path).Length > limit) throw new InvalidDataException("The resource exceeds its size limit: " + path); return File.ReadAllBytes(path); }
        private static string Fingerprint(TextureData texture, bool includeTxi = true)
        {
            using (var hash = SHA256.Create()) using (var stream = new CryptoStream(Stream.Null, hash, CryptoStreamMode.Write)) using (var writer = new BinaryWriter(stream)) { writer.Write(texture.Format); writer.Write((int)texture.Encoding); writer.Write(texture.AlphaTest); if (includeTxi) writer.Write(texture.Txi); writer.Write(texture.Faces.Count); writer.Write(texture.MipCount); foreach (var face in texture.Faces) foreach (var level in face) { writer.Write(level.Width); writer.Write(level.Height); writer.Write(level.Pixels); } writer.Flush(); stream.FlushFinalBlock(); return BitConverter.ToString(hash.Hash); }
        }
    }
}
