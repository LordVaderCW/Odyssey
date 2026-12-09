// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Odyssey.Classes.Systems.Dialogue;
using Odyssey.Classes.Systems.Resources;

namespace Odyssey.Classes.Systems.Editor.Dialogue
{
    /// <summary>Validated TLK editing transactions, bounded undo/redo and atomic persistence for SDK hosts.</summary>
    /// <remarks>Only mutate the editor supplied to Apply. Unmodified binary copies retain their original bytes.</remarks>
    public sealed class TalkTableDocument : IDisposable
    {
        private byte[] current, baseline, original;
        private clsDialogTlkEditor saved;
        private readonly List<byte[]> undo = new List<byte[]>(), redo = new List<byte[]>();
        /// <summary>Current SDK editor; use Apply to change it.</summary>
        public clsDialogTlkEditor Editor { get; private set; }
        /// <summary>Current source path, empty for new/archive documents.</summary>
        public string SourcePath { get; private set; }
        /// <summary>Suggested filename.</summary>
        public string ResourceName { get; private set; }
        /// <summary>Host game context (-1 unspecified, 0 K1, 1 K2), not stored in TLK bytes.</summary>
        public int GameIndex { get; private set; }
        /// <summary>Whether editing and saving over the source are disabled.</summary>
        public bool IsReadOnly { get; private set; }
        /// <summary>Whether serialized entries/language differ from the last saved state.</summary>
        public bool HasChanges { get { return !current.SequenceEqual(baseline); } }
        /// <summary>Number of entries at last load/save.</summary>
        public int OriginalEntryCount { get { return saved.EntryCount; } }
        /// <summary>Whether Undo is available.</summary>
        public bool CanUndo { get { return undo.Count > 0; } }
        /// <summary>Whether Redo is available.</summary>
        public bool CanRedo { get { return redo.Count > 0; } }
        /// <summary>Raised after changes and persistence.</summary>
        public event EventHandler Changed;
        private TalkTableDocument(byte[] bytes, string name, string path, int gameIndex, bool readOnly)
        {
            SelectGame(gameIndex);
            Editor = new clsDialogTlkEditor(bytes);
            try { current = Editor.ToByteArray(); saved = new clsDialogTlkEditor(current); }
            catch { Editor.Dispose(); throw; }
            baseline = current; original = (byte[])bytes.Clone(); SourcePath = path; ResourceName = name; IsReadOnly = readOnly; SelectGame(gameIndex);
        }
        /// <summary>Creates an empty table in the selected language.</summary>
        public static TalkTableDocument Create(string name, int gameIndex, int languageId)
        { using (var table = new clsDialogTlk { LanguageID = languageId }) return Load(table.BuildTalkTable(), name, gameIndex, false); }
        /// <summary>Loads binary TLK bytes without a writable destination.</summary>
        public static TalkTableDocument Load(byte[] data, string name, int gameIndex, bool readOnly)
        { return new TalkTableDocument(data, name, "", gameIndex, readOnly); }
        /// <summary>Loads a binary TLK file.</summary>
        public static TalkTableDocument LoadFile(string path, int gameIndex, bool readOnly)
        { string full = Path.GetFullPath(path); return new TalkTableDocument(File.ReadAllBytes(full), Path.GetFileName(full), full, gameIndex, readOnly); }
        /// <summary>Changes the host game context without changing file data.</summary>
        public void SelectGame(int gameIndex)
        { if (gameIndex < -1 || gameIndex > 1) throw new ArgumentOutOfRangeException("gameIndex"); GameIndex = gameIndex; }
        /// <summary>Applies a compound edit to a private copy; any failure retains the current document.</summary>
        public void Apply(Action<clsDialogTlkEditor> edit)
        {
            RequireWritable(); if (edit == null) throw new ArgumentNullException("edit");
            using (var working = new clsDialogTlkEditor(current)) { edit(working); Commit(working.ToByteArray()); }
        }
        /// <summary>Changes the language and transcodes all text, failing if any character cannot be represented.</summary>
        public void SetLanguage(int languageId)
        {
            RequireWritable();
            using (var table = new clsDialogTlk { LanguageID = languageId })
            { foreach (var entry in Editor.GetEntries()) table.AddTalkEntry(entry); Commit(table.BuildTalkTable()); }
        }
        private void RequireWritable() { if (IsReadOnly) throw new InvalidOperationException("This talk table is read-only. Save a separate copy before editing."); }
        private void Commit(byte[] data)
        {
            var verified = new clsDialogTlkEditor(data);
            if (data.SequenceEqual(current)) { verified.Dispose(); return; }
            Push(undo, current); redo.Clear(); Editor.Dispose(); Editor = verified; current = data; Notify();
        }
        private static void Push(List<byte[]> history, byte[] data)
        { history.Add(data); while (history.Count > 100 || (history.Count > 1 && history.Sum(v => (long)v.Length) > 67108864)) history.RemoveAt(0); }
        private void Travel(List<byte[]> from, List<byte[]> to)
        { var data = from[from.Count - 1]; var restored = new clsDialogTlkEditor(data); Push(to, current); from.RemoveAt(from.Count - 1); Editor.Dispose(); Editor = restored; current = data; Notify(); }
        /// <summary>Undoes the most recent edit.</summary>
        public void Undo() { if (!IsReadOnly && undo.Count > 0) Travel(undo, redo); }
        /// <summary>Redoes an undone edit.</summary>
        public void Redo() { if (!IsReadOnly && redo.Count > 0) Travel(redo, undo); }
        /// <summary>Returns original bytes for an unchanged resource, otherwise its current serialization.</summary>
        public byte[] GetBytes() { return (byte[])(HasChanges ? current : original).Clone(); }
        /// <summary>Returns an independent saved entry, or null for a newly appended StringRef.</summary>
        public DialogTlkStrDataElement GetSavedEntry(int stringRef) { return stringRef >= 0 && stringRef < saved.EntryCount ? saved.GetEntry(stringRef) : null; }
        /// <summary>Whether the entry differs from the saved baseline.</summary>
        public bool IsEntryModified(int stringRef)
        { var old = GetSavedEntry(stringRef); var value = Editor.GetEntry(stringRef); return old == null || !EntriesEqual(old, value); }
        /// <summary>Compares entry text, flags, references and exact audio metadata.</summary>
        public static bool EntriesEqual(DialogTlkStrDataElement a, DialogTlkStrDataElement b)
        { return a.Flags == b.Flags && a.Text == b.Text && a.SoundResRef == b.SoundResRef && a.VolumeVariance == b.VolumeVariance && a.PitchVariance == b.PitchVariance && BitConverter.ToInt32(BitConverter.GetBytes(a.SoundLength), 0) == BitConverter.ToInt32(BitConverter.GetBytes(b.SoundLength), 0); }
        /// <summary>Returns [relative text offset, text size, absolute text offset] for the current serialized entry.</summary>
        public int[] GetStorage(int stringRef)
        {
            Editor.ValidateStringReference(stringRef); byte[] data = HasChanges ? current : original; int start = checked(20 + 40 * stringRef);
            int offset = BitConverter.ToInt32(data, start + 28), size = BitConverter.ToInt32(data, start + 32);
            return new[] { offset, size, checked(BitConverter.ToInt32(data, 16) + offset) };
        }
        /// <summary>Saves atomically and optionally backs up a replaced destination. A read-only source requires a different path.</summary>
        public string Save(string path, bool overwrite, bool backupExisting)
        {
            string full = Path.GetFullPath(path);
            if (IsReadOnly && String.Equals(full, SourcePath, StringComparison.OrdinalIgnoreCase)) throw new IOException("Choose a different destination for this read-only talk table.");
            var nextBaseline = new clsDialogTlkEditor(current); string backup;
            try { backup = ResourceFileWriter.Write(full, GetBytes(), overwrite, backupExisting); } catch { nextBaseline.Dispose(); throw; }
            original = GetBytes(); baseline = current; saved.Dispose(); saved = nextBaseline;
            SourcePath = full; ResourceName = Path.GetFileName(full); IsReadOnly = false; Notify(); return backup;
        }
        private void Notify() { var handler = Changed; if (handler != null) handler(this, EventArgs.Empty); }
        /// <summary>Accepts the current table after a successful containing-archive save, retaining history and writing no file.</summary>
        public void AcceptContainerSave()
        { if (IsReadOnly) throw new InvalidOperationException("This talk table is read-only."); var next = new clsDialogTlkEditor(current); original = GetBytes(); baseline = current; saved.Dispose(); saved = next; Notify(); }
        /// <summary>Releases editor models and retained undo data.</summary>
        public void Dispose() { if (Editor != null) Editor.Dispose(); if (saved != null) saved.Dispose(); Editor = saved = null; current = baseline = original = null; undo.Clear(); redo.Clear(); Changed = null; }
    }
}
