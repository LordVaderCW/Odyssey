// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;

namespace Odyssey.Classes.Systems.Editor.TwoDA
{
    /// <summary>Supported table representations. Binary is the normal KOTOR game-resource format.</summary>
    public enum TwoDaFormat
    {
        /// <summary>2DA V2.b game resource.</summary>
        Binary,
        /// <summary>Aurora 2DA V2.0 text interchange.</summary>
        Text,
        /// <summary>Comma-separated values with row labels and column headings.</summary>
        Csv,
        /// <summary>SDK table XML with schema.</summary>
        Xml,
        /// <summary>Quoted tab-separated table.</summary>
        Tsv,
        /// <summary>Versioned SDK table JSON.</summary>
        Json
    }
    /// <summary>A table cell address and value used by find and compare operations. Column zero is the row label.</summary>
    public sealed class TwoDaCell
    {
        /// <summary>Zero-based row position.</summary>
        public int Row { get; internal set; }
        /// <summary>Zero-based column position, including the row-label column.</summary>
        public int Column { get; internal set; }
        /// <summary>Column heading.</summary>
        public string ColumnName { get; internal set; }
        /// <summary>Current cell text, or null for a missing row/column during comparison.</summary>
        public string Value { get; internal set; }
        /// <summary>Other table's cell text for comparison, otherwise null.</summary>
        public string OtherValue { get; internal set; }
    }
    /// <summary>Transactional 2DA editing with bounded undo/redo, format-aware saves and read-only source protection.</summary>
    /// <remarks>Mutate Editor only inside Apply. Hosts enforce installation and project-path policies before Save/Export.</remarks>
    public sealed class TwoDaDocument : IDisposable
    {
        private sealed class State : IDisposable
        {
            internal DataTable Table; internal TwoDaFormat Format;
            public void Dispose() { Table.Dispose(); }
        }
        private readonly List<State> undo = new List<State>(), redo = new List<State>();
        private State baseline;
        /// <summary>Underlying SDK table editor. Apply groups edits into one reversible operation.</summary>
        public cls2DAEditor Editor { get; private set; }
        /// <summary>File associated with this document, or empty for a new/archive resource.</summary>
        public string SourcePath { get; private set; }
        /// <summary>Suggested resource name.</summary>
        public string ResourceName { get; private set; }
        /// <summary>Current save representation.</summary>
        public TwoDaFormat Format { get; private set; }
        /// <summary>True when editing and saving over the source are disabled.</summary>
        public bool IsReadOnly { get; private set; }
        /// <summary>Whether an edit can be undone.</summary>
        public bool CanUndo { get { return undo.Count > 0; } }
        /// <summary>Whether an undone edit can be redone.</summary>
        public bool CanRedo { get { return redo.Count > 0; } }
        /// <summary>True when table data, default or output format differs from the last load/save.</summary>
        public bool HasChanges { get { return baseline.Format != Format || !Equal(Editor.Table, baseline.Table); } }
        /// <summary>Raised after a committed edit, undo, redo or save.</summary>
        public event EventHandler Changed;
        private TwoDaDocument(cls2DAEditor editor, string name, string path, TwoDaFormat format, bool readOnly)
        { Editor = editor; ResourceName = name; SourcePath = path; Format = format; IsReadOnly = readOnly; baseline = Capture(); }
        /// <summary>Creates an unsaved binary table with the requested data columns.</summary>
        public static TwoDaDocument Create(string name, int gameIndex, params string[] columns)
        { var editor = new cls2DAEditor(gameIndex); editor.Create(name, columns); return new TwoDaDocument(editor, name, "", TwoDaFormat.Binary, false); }
        /// <summary>Loads a file using SDK serializers, automatically detecting text versus binary .2da resources.</summary>
        public static TwoDaDocument LoadFile(string path, int gameIndex, bool readOnly)
        {
            string full = Path.GetFullPath(path); var document = Load(File.ReadAllBytes(full), Path.GetFileName(full), gameIndex, readOnly);
            document.SourcePath = full; return document;
        }
        /// <summary>Loads bytes without assigning a writable file destination, suitable for resources read from archives.</summary>
        public static TwoDaDocument Load(byte[] bytes, string name, int gameIndex, bool readOnly)
        {
            if (bytes == null) throw new ArgumentNullException("bytes");
            var editor = new cls2DAEditor(gameIndex); TwoDaFormat format;
            try
            {
                string extension = Path.GetExtension(name).ToLowerInvariant();
                if (extension == ".xml") { editor.LoadXml(Encoding.UTF8.GetString(bytes)); format = TwoDaFormat.Xml; }
                else if (extension == ".csv") { editor.LoadCsv(Encoding.UTF8.GetString(bytes), name); format = TwoDaFormat.Csv; }
                else if (extension == ".tsv") { using (var table = TwoDaInterchange.FromTsv(Encoding.UTF8.GetString(bytes), name)) editor.LoadTable(table); format = TwoDaFormat.Tsv; }
                else if (extension == ".json") { using (var table = TwoDaInterchange.FromJson(Encoding.UTF8.GetString(bytes))) editor.LoadTable(table); format = TwoDaFormat.Json; }
                else { editor.Load(bytes, name); format = editor.FileType == "text" ? TwoDaFormat.Text : TwoDaFormat.Binary; }
                return new TwoDaDocument(editor, name, "", format, readOnly);
            }
            catch { editor.Dispose(); throw; }
        }
        /// <summary>Applies an edit atomically and records one undo step. Invalid edits restore the previous table.</summary>
        public void Apply(Action<cls2DAEditor> edit)
        {
            if (IsReadOnly) throw new InvalidOperationException("This resource is open read-only. Save a separate copy before editing.");
            if (edit == null) throw new ArgumentNullException("edit");
            State before = Capture();
            try { edit(Editor); cls2DABinarySerializer.ValidateTable(Editor.Table); Editor.Table.AcceptChanges(); }
            catch { Restore(before); before.Dispose(); throw; }
            if (Equal(Editor.Table, before.Table)) { before.Dispose(); return; }
            Push(undo, before); Clear(redo); Notify();
        }
        /// <summary>Selects the output representation, refusing conversions that would silently lose the table default.</summary>
        public void SetFormat(TwoDaFormat format)
        {
            if (IsReadOnly) throw new InvalidOperationException("This resource is open read-only.");
            Serialize(format); if (Format == format) return;
            Push(undo, Capture()); Clear(redo); Format = format; Notify();
        }
        /// <summary>Restores the previous edit.</summary>
        public void Undo() { if (IsReadOnly || undo.Count == 0) return; Travel(undo, redo); }
        /// <summary>Restores the next undone edit.</summary>
        public void Redo() { if (IsReadOnly || redo.Count == 0) return; Travel(redo, undo); }
        /// <summary>Gets the last-saved cell text for Revert Cell, or the missing-value marker when it did not exist.</summary>
        public string GetSavedValue(int row, string column)
        { return row < 0 || row >= baseline.Table.Rows.Count || !baseline.Table.Columns.Contains(column) ? cls2DAEditor.EmptyValue : Convert.ToString(baseline.Table.Rows[row][column]); }
        /// <summary>Serializes the current table and validates all representation constraints without writing.</summary>
        public byte[] Serialize(TwoDaFormat format)
        {
            if ((format == TwoDaFormat.Binary || format == TwoDaFormat.Csv) && !String.IsNullOrEmpty(Convert.ToString(Editor.Table.ExtendedProperties[cls2DATextSerializer.DefaultProperty])))
                throw new InvalidDataException("Binary and CSV tables cannot store a DEFAULT value. Clear the default explicitly or use text/XML.");
            switch (format)
            {
                case TwoDaFormat.Binary: return Editor.ToByteArray();
                case TwoDaFormat.Text: return cls2DATextSerializer.Serialize(Editor.Table);
                case TwoDaFormat.Csv: return Encoding.UTF8.GetBytes(Editor.ToCsv());
                case TwoDaFormat.Xml: return Editor.ToXmlByteArray();
                case TwoDaFormat.Tsv: return Encoding.UTF8.GetBytes(TwoDaInterchange.ToTsv(Editor.Table));
                case TwoDaFormat.Json: return Encoding.UTF8.GetBytes(TwoDaInterchange.ToJson(Editor.Table));
                default: throw new ArgumentOutOfRangeException("format");
            }
        }
        /// <summary>Saves atomically. A read-only source requires a different destination. Successful Save As makes the copy writable.</summary>
        public void Save(string path, bool overwrite)
        { Save(path, Format, overwrite); }

        /// <summary>Saves in an explicit representation without losing metadata. Read-only resources may be converted only into a different file.</summary>
        public void Save(string path, TwoDaFormat format, bool overwrite)
        { SaveWithBackup(path, format, overwrite, false); }
        /// <summary>Saves in the selected representation and optionally backs up an overwritten destination; returns its backup path.</summary>
        public string SaveWithBackup(string path, TwoDaFormat format, bool overwrite, bool backupExisting)
        {
            string full = Path.GetFullPath(path);
            if (IsReadOnly && String.Equals(full, SourcePath, StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("Choose a different destination for this read-only resource.");
            string backup = Odyssey.Classes.Systems.Resources.ResourceFileWriter.Write(full, Serialize(format), overwrite, backupExisting);
            Format = format;
            SourcePath = full; ResourceName = Path.GetFileName(full); IsReadOnly = false;
            baseline.Dispose(); baseline = Capture(); Editor.CommitChanges(); Notify();
            return backup;
        }
        /// <summary>Accepts current table/format after a successful containing-archive save; writes no file and retains history.</summary>
        public void AcceptContainerSave()
        { if (IsReadOnly) throw new InvalidOperationException("This table is read-only."); var saved = Capture(); baseline.Dispose(); baseline = saved; Editor.CommitChanges(); Notify(); }
        /// <summary>Exports a separate representation without changing this document's source, dirty state or history.</summary>
        public void Export(string path, TwoDaFormat format, bool overwrite)
        {
            string full = Path.GetFullPath(path);
            if (String.Equals(full, SourcePath, StringComparison.OrdinalIgnoreCase)) throw new IOException("Export requires a different destination from the open resource.");
            Write(full, Serialize(format), overwrite);
        }
        private static void Write(string path, byte[] bytes, bool overwrite)
        {
            if (overwrite) { cls2DABinarySerializer.WriteFileAtomic(path, bytes); return; }
            string directory = Path.GetDirectoryName(path); Directory.CreateDirectory(directory);
            string temporary = Path.Combine(directory, ".odyssey-" + Guid.NewGuid().ToString("N"));
            try { using (var file = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write)) { file.Write(bytes, 0, bytes.Length); file.Flush(true); } File.Move(temporary, path); }
            finally { if (File.Exists(temporary)) File.Delete(temporary); }
        }
        /// <summary>Finds cells containing text, including row labels. Results use physical row/column positions.</summary>
        public ReadOnlyCollection<TwoDaCell> Find(string text, bool matchCase)
        {
            if (String.IsNullOrEmpty(text)) return new List<TwoDaCell>().AsReadOnly();
            var result = new List<TwoDaCell>();
            for (int row = 0; row < Editor.RowCount; row++) for (int column = 0; column < Editor.TotalColumnCount; column++)
            {
                string value = Editor.GetCellValue(row, column);
                if (value.IndexOf(text, matchCase ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase) >= 0)
                    result.Add(new TwoDaCell { Row = row, Column = column, ColumnName = Editor.GetColumnName(column), Value = value });
            }
            return result.AsReadOnly();
        }
        /// <summary>Compares by physical row index and exact column name, including missing rows/columns and row labels.</summary>
        public ReadOnlyCollection<TwoDaCell> Compare(DataTable other)
        {
            cls2DABinarySerializer.ValidateTable(other); var result = new List<TwoDaCell>();
            var columns = Editor.Table.Columns.Cast<DataColumn>().ToDictionary(c => c.ColumnName, c => c.Ordinal, StringComparer.Ordinal);
            var otherColumns = other.Columns.Cast<DataColumn>().ToDictionary(c => c.ColumnName, c => c.Ordinal, StringComparer.Ordinal);
            var names = columns.Keys.Union(otherColumns.Keys, StringComparer.Ordinal);
            foreach (string name in names)
            {
                int column, otherColumn;
                if (!columns.TryGetValue(name, out column)) column = -1;
                if (!otherColumns.TryGetValue(name, out otherColumn)) otherColumn = -1;
                for (int row = 0; row < Math.Max(Editor.RowCount, other.Rows.Count); row++)
                {
                    string value = row < Editor.RowCount && column >= 0 ? Convert.ToString(Editor.Table.Rows[row][column]) : null;
                    string otherValue = row < other.Rows.Count && otherColumn >= 0 ? Convert.ToString(other.Rows[row][otherColumn]) : null;
                    if (value != otherValue) result.Add(new TwoDaCell { Row = row, Column = column, ColumnName = name, Value = value, OtherValue = otherValue });
                }
            }
            string currentDefault = Convert.ToString(Editor.Table.ExtendedProperties[cls2DATextSerializer.DefaultProperty]);
            string otherDefault = Convert.ToString(other.ExtendedProperties[cls2DATextSerializer.DefaultProperty]);
            if (currentDefault != otherDefault) result.Add(new TwoDaCell { Row = -1, Column = -1, ColumnName = "DEFAULT", Value = currentDefault, OtherValue = otherDefault });
            return result.AsReadOnly();
        }
        private State Capture() { return new State { Table = Editor.GetTableCopy(), Format = Format }; }
        private void Restore(State state) { Editor.LoadTable(state.Table); Format = state.Format; }
        private void Travel(List<State> from, List<State> to)
        { Push(to, Capture()); State state = from[from.Count - 1]; from.RemoveAt(from.Count - 1); Restore(state); state.Dispose(); Notify(); }
        private static void Push(List<State> states, State state) { states.Add(state); if (states.Count > 100) { states[0].Dispose(); states.RemoveAt(0); } }
        private static void Clear(List<State> states) { foreach (var state in states) state.Dispose(); states.Clear(); }
        private static bool Equal(DataTable a, DataTable b)
        {
            if (a.Columns.Count != b.Columns.Count || a.Rows.Count != b.Rows.Count || Convert.ToString(a.ExtendedProperties[cls2DATextSerializer.DefaultProperty]) != Convert.ToString(b.ExtendedProperties[cls2DATextSerializer.DefaultProperty])) return false;
            for (int column = 0; column < a.Columns.Count; column++) if (a.Columns[column].ColumnName != b.Columns[column].ColumnName) return false;
            for (int row = 0; row < a.Rows.Count; row++) for (int column = 0; column < a.Columns.Count; column++) if (Convert.ToString(a.Rows[row][column]) != Convert.ToString(b.Rows[row][column])) return false;
            return true;
        }
        private void Notify() { var handler = Changed; if (handler != null) handler(this, EventArgs.Empty); }
        /// <summary>Disposes the table and all history snapshots.</summary>
        public void Dispose() { Clear(undo); Clear(redo); if (baseline != null) { baseline.Dispose(); baseline = null; } Editor.Dispose(); Changed = null; }
    }
}
