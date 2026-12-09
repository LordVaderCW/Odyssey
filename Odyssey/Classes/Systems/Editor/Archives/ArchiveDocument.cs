// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using Odyssey.Classes.Systems.FileFormats;
using Odyssey.Classes.Systems.Resources;

namespace Odyssey.Classes.Systems.Editor.Archives
{
    /// <summary>Immutable archive entry, including resource type and original RIM resource ID.</summary>
    public sealed class ArchiveResource
    {
        internal readonly byte[] Data;
        internal readonly ushort Reserved;
        /// <summary>Resource reference without an extension.</summary>
        public string ResRef { get; private set; }
        /// <summary>Numeric resource type. Unknown types are retained.</summary>
        public uint Type { get; private set; }
        /// <summary>Original resource ID; ERF serialization uses table slot indices.</summary>
        public uint ResourceId { get; private set; }
        /// <summary>Known extension, or type_NUMBER for an unknown resource.</summary>
        public string Extension { get { string value = clsResourceTypeRegistry.GetRsrcTypeForID(unchecked((int)Type)); return value.StartsWith("Unk (") ? "type_" + Type : value; } }
        /// <summary>Flat filename used for extraction.</summary>
        public string Name { get { return ResRef + "." + Extension; } }
        /// <summary>Payload size in bytes.</summary>
        public int Length { get { return Data.Length; } }
        /// <summary>Creates a validated, independent resource buffer.</summary>
        public ArchiveResource(string resref, uint type, byte[] bytes) : this(resref, type, bytes, 0, 0) { }
        internal ArchiveResource(string resref, uint type, byte[] bytes, uint id, ushort reserved)
        {
            ValidateName(resref); if (bytes == null) throw new ArgumentNullException("bytes");
            ResRef = resref; Type = type; Data = (byte[])bytes.Clone(); ResourceId = id; Reserved = reserved;
        }
        /// <summary>Returns an independent payload copy.</summary>
        public byte[] GetBytes() { return (byte[])Data.Clone(); }
        /// <summary>Creates an entry from a known extension, or a type_NUMBER extension for unknown resource types.</summary>
        public static ArchiveResource FromFileName(string filename, byte[] bytes)
        {
            if (Path.GetFileName(filename) != filename) throw new ArgumentException("Use a flat resource filename.");
            string ext = Path.GetExtension(filename).TrimStart('.'); uint type; short known = clsResourceTypeRegistry.GetIDForRsrcType(ext);
            if (known >= 0) type = (uint)known;
            else if (!ext.StartsWith("type_", StringComparison.OrdinalIgnoreCase) || !UInt32.TryParse(ext.Substring(5), out type)) throw new ArgumentException("Unknown resource extension: " + ext);
            return new ArchiveResource(Path.GetFileNameWithoutExtension(filename), type, bytes);
        }
        internal static void ValidateName(string name)
        {
            if (String.IsNullOrEmpty(name) || name.Length > 16 || name != name.Trim() || name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || name.Contains(".") || name == "." || name == "..") throw new ArgumentException("Resource references must be 1–16 filename characters without a directory or extension.");
            Encoding.GetEncoding(1252, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback).GetBytes(name);
        }
        internal string Key { get { return ResRef.ToLowerInvariant() + ":" + Type; } }
    }
    /// <summary>Mutable transaction workspace. Entries themselves remain immutable.</summary>
    public sealed class ArchiveEdit
    {
        internal readonly List<ArchiveResource> Items;
        internal ArchiveEdit(IEnumerable<ArchiveResource> resources) { Items = resources.ToList(); }
        /// <summary>Current transaction entries in archive order.</summary>
        public ReadOnlyCollection<ArchiveResource> Resources { get { return Items.AsReadOnly(); } }
        /// <summary>Finds a case-insensitive filename, including unknown type_NUMBER names.</summary>
        public ArchiveResource Find(string filename) { return Items.FirstOrDefault(r => r.Name.Equals(filename, StringComparison.OrdinalIgnoreCase)); }
        /// <summary>Adds or explicitly replaces an entry. Replacement keeps its ID and reserved key bytes.</summary>
        public void Put(ArchiveResource resource, bool replace)
        {
            if (resource == null) throw new ArgumentNullException("resource"); int index = Items.FindIndex(r => r.Key == resource.Key);
            if (index >= 0) { if (!replace) throw new IOException("The archive already contains " + resource.Name + "."); var old = Items[index]; if (old.ResRef == resource.ResRef && old.Data.SequenceEqual(resource.Data)) return; Items[index] = new ArchiveResource(resource.ResRef, resource.Type, resource.Data, old.ResourceId, old.Reserved); }
            else { uint id = 0; var ids = new HashSet<uint>(Items.Select(r => r.ResourceId)); while (ids.Contains(id)) id++; Items.Add(new ArchiveResource(resource.ResRef, resource.Type, resource.Data, id, resource.Reserved)); }
        }
        /// <summary>Removes one resource by filename; returns false if absent.</summary>
        public bool Remove(string filename) { var resource = Find(filename); return resource != null && Items.Remove(resource); }
        /// <summary>Renames a resource without modifying its payload; references inside other resources are not rewritten.</summary>
        public void Rename(string filename, string resref)
        {
            var old = Find(filename); if (old == null) throw new FileNotFoundException("Resource not found: " + filename); ArchiveResource.ValidateName(resref);
            if (Items.Any(r => r != old && r.Type == old.Type && r.ResRef.Equals(resref, StringComparison.OrdinalIgnoreCase))) throw new IOException("The target resource name already exists.");
            Items[Items.IndexOf(old)] = new ArchiveResource(resref, old.Type, old.Data, old.ResourceId, old.Reserved);
        }
    }
    /// <summary>Copy-on-write archive transactions and atomic persistence for ERF/MOD/SAV/HAK and RIM V1.0.</summary>
    /// <remarks>Unchanged archives retain exact input bytes. Same-container edits retain header metadata, localized description bytes, resource order and untouched payloads. Format conversion uses the destination header layout.</remarks>
    public sealed partial class ArchiveDocument
    {
        private sealed class State { internal ArchiveResource[] Resources; internal string Format; internal byte[] RawBytes; }
        private State current, baseline;
        private byte[] erfHeader, rimHeader, localized;
        private readonly List<State> undo = new List<State>(), redo = new List<State>();
        /// <summary>Full original/save path, or empty for a new archive.</summary>
        public string SourcePath { get; private set; }
        /// <summary>Current filename.</summary>
        public string Name { get; private set; }
        /// <summary>Whether changes require first saving an editable copy.</summary>
        public bool IsReadOnly { get; private set; }
        /// <summary>Archive container type: MOD, ERF, SAV, HAK or RIM.</summary>
        public string Format { get { return current.Format; } }
        /// <summary>Current immutable resources in archive order.</summary>
        public ReadOnlyCollection<ArchiveResource> Resources { get { return Array.AsReadOnly(current.Resources); } }
        /// <summary>Whether the current transaction state differs from the saved baseline.</summary>
        public bool HasChanges { get { return !ReferenceEquals(current, baseline); } }
        /// <summary>Whether a previous transaction can be restored.</summary>
        public bool CanUndo { get { return !IsReadOnly && undo.Count > 0; } }
        /// <summary>Whether an undone transaction can be reapplied.</summary>
        public bool CanRedo { get { return !IsReadOnly && redo.Count > 0; } }
        /// <summary>Loads a supported archive, bounded to 256 MiB, without retaining the caller's buffer.</summary>
        public static ArchiveDocument Load(byte[] bytes, string name, bool readOnly)
        {
            if (bytes == null) throw new ArgumentNullException("bytes"); if (bytes.Length < 8 || bytes.Length > 268435456) throw new InvalidDataException("Archive is incomplete or exceeds 256 MiB.");
            var result = Empty(name); var items = new List<ArchiveResource>(); string format = Encoding.ASCII.GetString(bytes, 0, 4).Trim();
            if (format == "RIM")
            {
                using (var archive = new clsRIM(bytes)) foreach (var entry in archive.GetResourceInfoList()) items.Add(new ArchiveResource(entry.ResourceName, unchecked((uint)entry.ResourceTypeID), archive.GetResource(entry.Index), unchecked((uint)entry.ResourceID), 0));
                result.rimHeader = bytes.Take(120).ToArray();
            }
            else
            {
                using (var archive = new clsERF(bytes))
                {
                    foreach (var entry in archive.GetResourceInfoList()) items.Add(new ArchiveResource(entry.ResourceName, (uint)entry.ResourceTypeID, archive.GetResource(entry.Index), (uint)entry.ResourceID, BitConverter.ToUInt16(bytes, archive.OffKeyList + entry.Index * 24 + 22)));
                    result.erfHeader = bytes.Take(160).ToArray(); result.localized = bytes.Skip(archive.OffsetLocalizedString).Take(archive.LocalizedStringSize).ToArray();
                }
            }
            CheckEntries(items); result.current = result.baseline = new State { Format = format, Resources = items.ToArray(), RawBytes = (byte[])bytes.Clone() }; result.IsReadOnly = readOnly; return result;
        }
        /// <summary>Loads an archive file; the original file is not written.</summary>
        public static ArchiveDocument LoadFile(string path, bool readOnly)
        { if (new FileInfo(path).Length > 268435456) throw new InvalidDataException("Archive exceeds 256 MiB."); var document = Load(File.ReadAllBytes(path), Path.GetFileName(path), readOnly); document.SourcePath = Path.GetFullPath(path); document.sourceSnapshot = document.current.RawBytes; return document; }
        /// <summary>Creates an empty archive with an explicit supported container type.</summary>
        public static ArchiveDocument Create(string name, string format)
        { CheckFormat(format); var document = Empty(name); document.current = document.baseline = new State { Format = format, Resources = new ArchiveResource[0] }; document.current.RawBytes = document.Serialize(format); return document; }
        private static ArchiveDocument Empty(string name)
        { var result = new ArchiveDocument { Name = Path.GetFileName(name), SourcePath = "", erfHeader = new byte[160], rimHeader = new byte[120], localized = new byte[0] }; PutInt(result.erfHeader, 40, -1); return result; }
        private static void CheckFormat(string format) { if (!new[] { "MOD", "ERF", "SAV", "HAK", "RIM" }.Contains(format)) throw new ArgumentException("Unsupported archive format: " + format); }
        private static void CheckEntries(IEnumerable<ArchiveResource> resources)
        { var list = resources.ToArray(); if (list.Length > 100000 || list.Sum(r => (long)r.Length) > 268435456) throw new InvalidDataException("Archive exceeds 100,000 entries or 256 MiB of payloads."); if (list.GroupBy(r => r.Key).Any(g => g.Count() > 1)) throw new InvalidDataException("Archive has duplicate resource names/types; resolve the ambiguous entries before editing."); }
        /// <summary>Commits an all-or-nothing transaction; exceptions leave the current archive unchanged.</summary>
        public void Apply(Action<ArchiveEdit> edit)
        {
            if (IsReadOnly) throw new InvalidOperationException("This archive is read-only. Save a copy before editing."); if (edit == null) throw new ArgumentNullException("edit");
            var working = new ArchiveEdit(current.Resources); edit(working); CheckEntries(working.Items); if (current.Resources.SequenceEqual(working.Items)) return;
            Push(undo, current); redo.Clear(); current = new State { Format = current.Format, Resources = working.Items.ToArray() };
        }
        /// <summary>Changes archive type as an undoable operation. RIM cannot retain localized ERF descriptions.</summary>
        public void SetFormat(string format)
        {
            if (IsReadOnly) throw new InvalidOperationException("This archive is read-only."); CheckFormat(format); if (format == Format) return; CheckConversion(format); Push(undo, current); redo.Clear(); current = new State { Format = format, Resources = current.Resources };
        }
        private void CheckConversion(string format)
        { CheckConversion(format,current.Resources); }
        private void CheckConversion(string format,IEnumerable<ArchiveResource> resources)
        {
            if (format == "RIM" && (localized.Length > 0 || BitConverter.ToInt32(erfHeader, 40) != -1)) throw new InvalidOperationException("RIM cannot store this archive's localized description. Keep an ERF-family format to preserve it.");
            if (format != "RIM" && resources.Any(r => r.Type > UInt16.MaxValue)) throw new InvalidOperationException("An ERF resource type must fit in 16 bits; this RIM contains a larger type ID.");
        }
        /// <summary>Restores the previous archive transaction.</summary>
        public void Undo() { if (CanUndo) Travel(undo, redo); }
        /// <summary>Reapplies an undone archive transaction.</summary>
        public void Redo() { if (CanRedo) Travel(redo, undo); }
        private void Travel(List<State> from, List<State> to) { Push(to, current); current = from[from.Count - 1]; from.RemoveAt(from.Count - 1); }
        private static void Push(List<State> history, State state)
        { history.Add(state); while (history.Count > 50 || history.Count > 1 && history.SelectMany(s => s.Resources).Distinct().Sum(r => (long)r.Length) + history.Sum(s => s.RawBytes == null ? 0L : s.RawBytes.Length) > 67108864) history.RemoveAt(0); }
        /// <summary>Finds an entry by case-insensitive filename.</summary>
        public ArchiveResource Find(string name) { return current.Resources.FirstOrDefault(r => r.Name.Equals(name, StringComparison.OrdinalIgnoreCase)); }
        /// <summary>Finds an immutable entry from the most recently saved baseline.</summary>
        public ArchiveResource GetSavedResource(string name) { return baseline.Resources.FirstOrDefault(r => r.Name.Equals(name, StringComparison.OrdinalIgnoreCase)); }
        /// <summary>Accepts the current buffer after its resources were stored by a containing document or package writer. Writes no archive file and retains history.</summary>
        public void AcceptContainerSave() { if (IsReadOnly) throw new InvalidOperationException("This archive is read-only."); current.RawBytes = GetBytes(); baseline = current; }
        /// <summary>Returns exact input bytes for unchanged state, otherwise serializes the current container.</summary>
        public byte[] GetBytes() { return current.RawBytes != null ? (byte[])current.RawBytes.Clone() : Serialize(Format); }
        /// <summary>Serializes a supported container, preserving payloads. This does not change document state or write a file.</summary>
        public byte[] Serialize(string format)
        {
            CheckFormat(format); CheckConversion(format); if (format == Format && current.RawBytes != null) return (byte[])current.RawBytes.Clone();
            var resources = current.Resources; bool rim = format == "RIM"; byte[] header = (byte[])(rim ? rimHeader : erfHeader).Clone(); int keyOffset = rim ? 120 : checked(160 + localized.Length); int resourceOffset = checked(keyOffset + resources.Length * (rim ? 32 : 24)); int dataOffset = rim ? resourceOffset : checked(resourceOffset + resources.Length * 8);
            Buffer.BlockCopy(Encoding.ASCII.GetBytes(format.PadRight(4) + "V1.0"), 0, header, 0, 8);
            if (rim) { PutInt(header, 12, resources.Length); PutInt(header, 16, keyOffset); }
            else { PutInt(header, 12, localized.Length); PutInt(header, 16, resources.Length); PutInt(header, 20, 160); PutInt(header, 24, keyOffset); PutInt(header, 28, resourceOffset); }
            using (var stream = new MemoryStream()) using (var writer = new BinaryWriter(stream))
            {
                writer.Write(header); if (!rim) writer.Write(localized); int offset = dataOffset;
                for (int i = 0; i < resources.Length; i++)
                {
                    var entry = resources[i]; byte[] name = new byte[16]; byte[] text = Encoding.GetEncoding(1252).GetBytes(entry.ResRef); Buffer.BlockCopy(text, 0, name, 0, text.Length); writer.Write(name);
                    if (rim) { writer.Write(entry.Type); writer.Write(entry.ResourceId); writer.Write(offset); writer.Write(entry.Length); offset = checked(offset + entry.Length); }
                    else { writer.Write(i); writer.Write((ushort)entry.Type); writer.Write(entry.Reserved); }
                }
                if (!rim) foreach (var entry in resources) { writer.Write(offset); writer.Write(entry.Length); offset = checked(offset + entry.Length); }
                foreach (var entry in resources) writer.Write(entry.Data); return stream.ToArray();
            }
        }
        private static void PutInt(byte[] bytes, int offset, int value) { Buffer.BlockCopy(BitConverter.GetBytes(value), 0, bytes, offset, 4); }
        /// <summary>Atomically writes current bytes with optional backup, then accepts the saved baseline. Read-only sources require another path.</summary>
        public string Save(string path, bool overwrite, bool backup)
        { return SaveAs(path, Format, overwrite, backup); }
        /// <summary>Atomically writes a chosen container format, accepting the new path/format only after success.</summary>
        public string SaveAs(string path, string format, bool overwrite, bool backup)
        {
            path = Path.GetFullPath(path); if (IsReadOnly && String.Equals(path, SourcePath, StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("Choose a different destination for this read-only archive.");
            CheckFormat(format); if (!Path.GetExtension(path).Equals("." + format, StringComparison.OrdinalIgnoreCase)) throw new ArgumentException("Use the ." + format.ToLowerInvariant() + " extension for this container.");
            ResourceImportService.NoLinks(path);
            if (String.Equals(path,SourcePath,StringComparison.OrdinalIgnoreCase) && sourceSnapshot != null && !ResourceImportService.Matches(path,sourceSnapshot)) throw new IOException("The archive changed or was removed after loading. Reload it or save to a different path.");
            byte[] bytes = Serialize(format); string result = ResourceFileWriter.Write(path, bytes, overwrite, backup);
            if (format != Format) { Push(undo, current); redo.Clear(); current = new State { Format = format, Resources = current.Resources }; }
            current.RawBytes = bytes; baseline = current; sourceSnapshot = bytes; SourcePath = path; Name = Path.GetFileName(path); IsReadOnly = false; return result;
        }
    }
}
