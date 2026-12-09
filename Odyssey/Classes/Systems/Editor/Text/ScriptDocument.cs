// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using Odyssey.Classes.Systems.Resources;

namespace Odyssey.Classes.Systems.Editor.Text
{
    /// <summary>NSS editing with preserved source encoding, read-only enforcement and atomic saves.</summary>
    public sealed class ScriptDocument
    {
        private byte[] original;
        /// <summary>Legacy text editor backing this document; hosts should make changes through this document and retain its read-only policy.</summary>
        public clsTextEditor Editor { get; private set; }
        /// <summary>Current source filename, without a directory.</summary>
        public string Name { get; private set; }
        /// <summary>Full save path, or empty for new/archive documents.</summary>
        public string SourcePath { get; private set; }
        /// <summary>Whether document editing operations are disabled until Save As creates a copy.</summary>
        public bool IsReadOnly { get; private set; }
        /// <summary>Whether text or encoding differs from the saved baseline.</summary>
        public bool HasChanges { get { return Editor.IsDirty; } }
        /// <summary>Loads a bounded source buffer without writing or retaining caller-owned bytes.</summary>
        public static ScriptDocument Load(byte[] bytes, string name, int gameIndex, bool readOnly)
        {
            if (bytes == null) throw new ArgumentNullException("bytes");
            if (bytes.Length > 8 * 1024 * 1024) throw new InvalidDataException("Script sources are limited to 8 MiB.");
            var editor = new clsTextEditor(); editor.LoadDocument(bytes, name); editor.KotorVersionIndex = gameIndex;
            if (editor.Text.IndexOf('\0') >= 0) throw new InvalidDataException("This file contains binary data, not NSS source text.");
            return new ScriptDocument { Editor = editor, Name = Path.GetFileName(name), SourcePath = "", IsReadOnly = readOnly, original = (byte[])bytes.Clone() };
        }
        /// <summary>Loads an NSS source and records its full path; no file is changed.</summary>
        public static ScriptDocument LoadFile(string path, int gameIndex, bool readOnly)
        { if (new FileInfo(path).Length > 8 * 1024 * 1024) throw new InvalidDataException("Script sources are limited to 8 MiB."); var result = Load(File.ReadAllBytes(path), Path.GetFileName(path), gameIndex, readOnly); result.SourcePath = Path.GetFullPath(path); return result; }
        /// <summary>Creates a UTF-8 source with an empty main function.</summary>
        public static ScriptDocument Create(string name, int gameIndex)
        { return Load(new System.Text.UTF8Encoding(false).GetBytes("void main()\r\n{\r\n}\r\n"), name, gameIndex, false); }
        /// <summary>Replaces source text as one undoable operation, enforcing the read-only policy and size limit.</summary>
        public void SetText(string text)
        { EnsureWritable(); if (text == null) throw new ArgumentNullException("text"); if (text.Length > 8 * 1024 * 1024 || text.IndexOf('\0') >= 0) throw new InvalidDataException("Invalid or oversized script source."); Editor.HistoryLimit = Math.Max(1, Math.Min(100, (64 * 1024 * 1024) / Math.Max(1, Math.Max(Editor.TextLength, text.Length) * 2))); Editor.SetText(text); }
        /// <summary>Restores the previous text and selection when writable.</summary>
        public bool Undo() { EnsureWritable(); return Editor.Undo(); }
        /// <summary>Reapplies an undone text edit when writable.</summary>
        public bool Redo() { EnsureWritable(); return Editor.Redo(); }
        /// <summary>Returns original bytes when unchanged, otherwise serializes with the original encoding and BOM.</summary>
        public byte[] GetBytes() { return HasChanges ? Editor.ToByteArray() : (byte[])original.Clone(); }
        /// <summary>Atomically writes NSS bytes and accepts the saved baseline; returns the backup path when replacing with a backup.</summary>
        public string Save(string path, bool overwrite, bool backup)
        {
            path = Path.GetFullPath(path);
            if (IsReadOnly && String.Equals(path, SourcePath, StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("Save a copy of this read-only script to another location.");
            if (!String.Equals(Path.GetExtension(path), ".nss", StringComparison.OrdinalIgnoreCase)) throw new ArgumentException("Script source files must use the .nss extension.");
            byte[] bytes = GetBytes(); string result = ResourceFileWriter.Write(path, bytes, overwrite, backup);
            original = bytes; SourcePath = path; Name = Path.GetFileName(path); IsReadOnly = false; Editor.AcceptChanges(); return result;
        }
        private void EnsureWritable() { if (IsReadOnly) throw new InvalidOperationException("This script is read-only. Save a working copy before editing."); }
        /// <summary>Accepts current source after a successful containing-archive save; writes no file and retains history.</summary>
        public void AcceptContainerSave() { EnsureWritable(); original = GetBytes(); Editor.AcceptChanges(); }
    }
}
