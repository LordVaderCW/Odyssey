// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Text;
using Odyssey.Classes.Systems.Editor.Text;
using Odyssey.Classes.Systems.ModelSystem.ASCII;
using Odyssey.Classes.Systems.ModelSystem.Geometry;
using Odyssey.Classes.Systems.Resources;

namespace Odyssey.Classes.Systems.Editor.Models
{
    /// <summary>ASCII model editing that preserves unedited source, including unsupported controllers, effects and comments. Binary conversion is a separate explicit operation.</summary>
    public sealed class ModelSourceDocument
    {
        private clsTextEditor editor;
        private byte[] saved;
        /// <summary>Source filename.</summary>
        public string Name { get; private set; }
        /// <summary>Full source path, or empty for an unsaved buffer.</summary>
        public string SourcePath { get; private set; }
        /// <summary>Target K1=0, K2=1 or unspecified=-1.</summary>
        public int GameIndex { get; private set; }
        /// <summary>Whether the source is protected from editing.</summary>
        public bool IsReadOnly { get; private set; }
        /// <summary>Exact current source text, including comments and original line endings.</summary>
        public string Text { get { return editor.Text; } }
        /// <summary>Whether the source differs from its saved baseline.</summary>
        public bool HasChanges { get { return editor.IsDirty; } }
        /// <summary>Whether an earlier source transaction can be restored.</summary>
        public bool CanUndo { get { return !IsReadOnly && editor.CanUndo; } }
        /// <summary>Whether an undone transaction can be reapplied.</summary>
        public bool CanRedo { get { return !IsReadOnly && editor.CanRedo; } }
        /// <summary>Loads source bytes and verifies preview geometry without discarding unknown text.</summary>
        public static ModelSourceDocument Load(byte[] bytes, string name, int gameIndex, bool readOnly)
        {
            if (bytes == null) throw new ArgumentNullException("bytes"); if (bytes.Length > AsciiModel.MaximumFileSize) throw new InvalidDataException("ASCII models are limited to 64 MiB.");
            var result = new ModelSourceDocument { editor = new clsTextEditor(), saved = (byte[])bytes.Clone(), Name = Path.GetFileName(name), SourcePath = "", IsReadOnly = readOnly };
            result.editor.LoadDocument(bytes, name); result.SelectGame(gameIndex); ValidateSource(result.Text); return result;
        }
        /// <summary>Reads source without modifying its file.</summary>
        public static ModelSourceDocument LoadFile(string path, int gameIndex, bool readOnly)
        { string full = Path.GetFullPath(path); if (new FileInfo(full).Length > AsciiModel.MaximumFileSize) throw new InvalidDataException("ASCII model exceeds 64 MiB."); var result = Load(File.ReadAllBytes(full), Path.GetFileName(full), gameIndex, readOnly); result.SourcePath = full; return result; }
        /// <summary>Creates an unsaved model with one dummy root.</summary>
        public static ModelSourceDocument Create(string modelName, int gameIndex)
        {
            ModelSourceEdit.Identifier(modelName);
            return Load(new UTF8Encoding(false).GetBytes("newmodel " + modelName + "\r\nsetsupermodel " + modelName + " NULL\r\nclassification Other\r\nsetanimationscale 1\r\nbeginmodelgeom " + modelName + "\r\nnode dummy " + modelName + "\r\n  parent NULL\r\nendnode\r\nendmodelgeom " + modelName + "\r\ndonemodel " + modelName + "\r\n"), modelName + ".ascii", gameIndex, false);
        }
        /// <summary>Changes the explicit conversion target; it does not convert model content.</summary>
        public void SelectGame(int gameIndex) { if (gameIndex < -1 || gameIndex > 1) throw new ArgumentOutOfRangeException("gameIndex"); GameIndex = gameIndex; }
        /// <summary>Returns an independent supported preview. Unsupported source remains in Text and is not serialized from this preview.</summary>
        public ModelDocument ReadModel() { return AsciiModel.Parse(Text); }
        /// <summary>Returns a separate source editor draft; changing it cannot mutate this document.</summary>
        public ModelSourceEdit ReadSource() { return new ModelSourceEdit(Text); }
        /// <summary>Commits one source transaction only after full geometry/hierarchy validation. Failed edits leave bytes and history unchanged.</summary>
        public void Apply(Action<ModelSourceEdit> edit)
        { Writable(); if (edit == null) throw new ArgumentNullException("edit"); var draft = ReadSource(); edit(draft); SetText(draft.Text); }
        /// <summary>Replaces source text as one validated transaction, retaining unsupported blocks exactly as supplied.</summary>
        public void SetText(string text)
        {
            Writable(); ValidateSource(text); editor.HistoryLimit = Math.Max(1, Math.Min(50, 67108864 / Math.Max(1, Math.Max(Text.Length, text.Length) * 2))); editor.SetText(text);
        }
        private static void ValidateSource(string text)
        { if (text == null || text.Length > AsciiModel.MaximumFileSize || text.IndexOf('\0') >= 0) throw new InvalidDataException("Expected bounded ASCII model source, not a binary MDL."); new ModelSourceEdit(text).Validate(); AsciiModel.Parse(text).Validate(); }
        private void Writable() { if (IsReadOnly) throw new InvalidOperationException("Save a separate source copy before editing this model."); }
        /// <summary>Restores the preceding exact source.</summary>
        public bool Undo() { Writable(); return editor.Undo(); }
        /// <summary>Reapplies the following source state.</summary>
        public bool Redo() { Writable(); return editor.Redo(); }
        /// <summary>Returns unchanged original bytes, or edited text using the original encoding and BOM.</summary>
        public byte[] GetBytes() { return HasChanges ? editor.ToByteArray() : (byte[])saved.Clone(); }
        /// <summary>Accepts a successful containing-resource transaction without writing files.</summary>
        public void AcceptContainerSave() { Writable(); saved = GetBytes(); editor.AcceptChanges(); }
        /// <summary>Saves source with external-change protection and optional replacement backup. This never writes binary MDL/MDX.</summary>
        public string Save(string path, bool overwrite, bool backupExisting)
        {
            string full = Path.GetFullPath(path); bool same = String.Equals(full, SourcePath, StringComparison.OrdinalIgnoreCase);
            if (IsReadOnly && same) throw new InvalidOperationException("Choose a separate output for this protected source.");
            if (same && (!File.Exists(full) || !System.Linq.Enumerable.SequenceEqual(saved, File.ReadAllBytes(full)))) throw new IOException("The source changed outside this editor. Reopen it or save a separate copy.");
            string extension = Path.GetExtension(full).ToLowerInvariant(); if (extension != ".ascii" && extension != ".mdl") throw new ArgumentException("Save model source as .ascii or .mdl; compiling binary output is a separate command.");
            byte[] bytes = GetBytes(); string backup = ResourceFileWriter.Write(full, bytes, overwrite, backupExisting); SourcePath = full; Name = Path.GetFileName(full); IsReadOnly = false; saved = bytes; editor.AcceptChanges(); return backup;
        }
    }
}
