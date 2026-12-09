// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Odyssey.Classes.Systems.FileFormats;
using Odyssey.Classes.Systems.Editor.TwoDA;

namespace Odyssey.Classes.Systems.Editor.GFF
{
    /// <summary>GFF document transactions, undo/redo and safe file persistence shared by SDK hosts.</summary>
    /// <remarks>Mutate the working model supplied to Apply; treat Model as read-only outside that callback.
    /// No legacy Kotor Tool metadata is added. Unchanged binary resources keep their original bytes when copied.</remarks>
    public sealed class GffDocument : IDisposable
    {
        private byte[] baseline, current, original;
        private readonly List<byte[]> undo = new List<byte[]>(), redo = new List<byte[]>();
        /// <summary>Current SDK GFF model.</summary>
        public clsGFF Model { get; private set; }
        /// <summary>Original file path, empty for new or archive resources.</summary>
        public string SourcePath { get; private set; }
        /// <summary>Suggested filename.</summary>
        public string ResourceName { get; private set; }
        /// <summary>Whether edits and saves over the source are disabled.</summary>
        public bool IsReadOnly { get; private set; }
        /// <summary>True if serialized resource data differs from the last load/save.</summary>
        public bool HasChanges { get { return !current.SequenceEqual(baseline); } }
        /// <summary>Whether an edit can be undone.</summary>
        public bool CanUndo { get { return undo.Count > 0; } }
        /// <summary>Whether an edit can be redone.</summary>
        public bool CanRedo { get { return redo.Count > 0; } }
        /// <summary>Raised after an edit, undo/redo or save.</summary>
        public event EventHandler Changed;
        private GffDocument(clsGFF model, string name, string path, bool readOnly, byte[] originalBytes)
        { Model = model; ResourceName = name; SourcePath = path; IsReadOnly = readOnly; current = model.ToByteArray(model.FileType, false); baseline = current; original = originalBytes ?? current; }
        /// <summary>Creates an empty GFF resource of the requested header type.</summary>
        public static GffDocument Create(string fileType, string name, int gameIndex)
        { var model = new clsGFF(gameIndex); return Load(model.ToByteArray(fileType, false), name, gameIndex, false); }
        /// <summary>Loads binary GFF bytes without assigning a writable destination.</summary>
        public static GffDocument Load(byte[] bytes, string name, int gameIndex, bool readOnly)
        { return new GffDocument(new clsGFF(bytes, gameIndex, false), name, "", readOnly, (byte[])bytes.Clone()); }
        /// <summary>Loads a binary GFF or SDK XML/JSON interchange file.</summary>
        public static GffDocument LoadFile(string path, int gameIndex, bool readOnly)
        {
            string full = Path.GetFullPath(path), extension = Path.GetExtension(full).ToLowerInvariant();
            if (extension == ".xml" || extension == ".json")
            {
                var model = extension == ".xml" ? GffInterchange.FromXml(File.ReadAllText(full), gameIndex) : GffInterchange.FromJson(File.ReadAllText(full), gameIndex);
                return new GffDocument(model, Path.GetFileNameWithoutExtension(full) + "." + model.FileType.Trim().ToLowerInvariant(), "", readOnly, null);
            }
            var result = Load(File.ReadAllBytes(full), Path.GetFileName(full), gameIndex, readOnly); result.SourcePath = full; return result;
        }
        /// <summary>Applies an edit to a private copy and publishes it only after binary serialization and parsing both succeed.</summary>
        public void Apply(Action<clsGFF> edit)
        {
            if (IsReadOnly) throw new InvalidOperationException("This GFF is open read-only. Save a separate copy before editing.");
            if (edit == null) throw new ArgumentNullException("edit");
            var working = new clsGFF(current, Model.GameVersionIndex, false); edit(working);
            Commit(working.ToByteArray(Model.FileType, false));
        }
        /// <summary>Changes the four-byte resource type header as an undoable edit.</summary>
        public void SetFileType(string type)
        {
            if (IsReadOnly) throw new InvalidOperationException("This GFF is open read-only.");
            Commit(Model.ToByteArray(type, false));
        }
        /// <summary>Changes only the SDK's interpretation context; binary GFF resources do not encode a target game.</summary>
        public void SelectGame(int gameIndex)
        { if (gameIndex < -1 || gameIndex > 1) throw new ArgumentOutOfRangeException("gameIndex"); Model = new clsGFF(current, gameIndex, false); Notify(); }
        private void Commit(byte[] bytes)
        {
            var verified = new clsGFF(bytes, Model.GameVersionIndex, false);
            if (bytes.SequenceEqual(current)) return;
            Push(undo, current); redo.Clear(); current = bytes; Model = verified; Notify();
        }
        /// <summary>Restores the preceding committed edit.</summary>
        public void Undo() { if (!IsReadOnly && undo.Count > 0) Travel(undo, redo); }
        /// <summary>Restores a previously undone edit.</summary>
        public void Redo() { if (!IsReadOnly && redo.Count > 0) Travel(redo, undo); }
        private void Travel(List<byte[]> from, List<byte[]> to)
        { Push(to, current); current = from[from.Count - 1]; from.RemoveAt(from.Count - 1); Model = new clsGFF(current, Model.GameVersionIndex, false); Notify(); }
        private static void Push(List<byte[]> states, byte[] value)
        { states.Add(value); while (states.Count > 100 || (states.Count > 1 && states.Sum(s => (long)s.Length) > 67108864)) states.RemoveAt(0); }
        /// <summary>Returns current binary bytes. An unchanged resource retains its original representation.</summary>
        public byte[] GetBytes() { return (byte[])(HasChanges ? current : original).Clone(); }
        /// <summary>Returns an independent SDK model of the last saved resource for comparison or Revert Field.</summary>
        public clsGFF GetSavedModel() { return new clsGFF(baseline, Model.GameVersionIndex, false); }
        /// <summary>Saves atomically without adding metadata. Read-only resources require a different path; a saved copy becomes writable.</summary>
        public void Save(string path, bool overwrite)
        { SaveWithBackup(path, overwrite, false); }
        /// <summary>Saves the document and optionally backs up an overwritten destination atomically; returns its backup path.</summary>
        public string SaveWithBackup(string path, bool overwrite, bool backupExisting)
        {
            string full = Path.GetFullPath(path);
            if (IsReadOnly && String.Equals(full, SourcePath, StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("Choose a different destination for this read-only GFF.");
            if (String.Equals(full, SourcePath, StringComparison.OrdinalIgnoreCase) && (!File.Exists(full) || new FileInfo(full).Length != original.Length || !File.ReadAllBytes(full).SequenceEqual(original))) throw new IOException("The source GFF changed outside this editor. Reload it or save a separate copy.");
            byte[] bytes = GetBytes(); string backup = Odyssey.Classes.Systems.Resources.ResourceFileWriter.Write(full, bytes, overwrite, backupExisting);
            baseline = current; original = bytes; SourcePath = full; ResourceName = Path.GetFileName(full); IsReadOnly = false; Notify();
            return backup;
        }
        /// <summary>Exports separate XML, JSON or a readable text field listing. Does not change the current save path or dirty state.</summary>
        public void Export(string path, bool overwrite)
        {
            string full = Path.GetFullPath(path);
            if (String.Equals(full, SourcePath, StringComparison.OrdinalIgnoreCase)) throw new IOException("Export requires a different destination from the open resource.");
            string content;
            switch (Path.GetExtension(full).ToLowerInvariant())
            {
                case ".xml": content = GffInterchange.ToXml(Model, Model.FileType); break;
                case ".json": content = GffInterchange.ToJson(Model, Model.FileType); break;
                case ".txt":
                    var text = new StringBuilder(Model.FileType + " " + Model.FileVersion + "\r\n");
                    for (int i = 0; i < Model.StructureCount; i++) { var structure = Model.GetStructureAt(i); text.AppendLine("Structure " + i + " (ID " + structure.type + ")"); foreach (var field in structure.fields) text.AppendLine("  " + field.label + " [" + field.Type + "] " + GffValues.Format(field)); }
                    content = text.ToString(); break;
                default: throw new ArgumentException("Choose .xml, .json or .txt for GFF export.", "path");
            }
            WriteBytes(full, Encoding.UTF8.GetBytes(content), overwrite);
        }
        /// <summary>Writes bytes atomically; used for GFF documents and binary field exports. overwrite=false also rejects destination races.</summary>
        public static void WriteBytes(string path, byte[] bytes, bool overwrite)
        {
            Odyssey.Classes.Systems.Resources.ResourceFileWriter.Write(path, bytes, overwrite, false);
        }
        private void Notify() { var handler = Changed; if (handler != null) handler(this, EventArgs.Empty); }
        /// <summary>Accepts the current state after a host has successfully stored it in a containing archive; writes no file and retains undo history.</summary>
        public void AcceptContainerSave()
        { if (IsReadOnly) throw new InvalidOperationException("This GFF is read-only."); original = GetBytes(); baseline = current; Notify(); }
        /// <summary>Releases retained document and undo data.</summary>
        public void Dispose() { undo.Clear(); redo.Clear(); baseline = current = original = null; Model = null; Changed = null; }
    }
}
