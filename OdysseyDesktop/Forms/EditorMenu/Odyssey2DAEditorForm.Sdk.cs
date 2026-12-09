// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Odyssey.Classes.Systems.Editor.TwoDA;
using OdysseyDesktop.Services;

namespace OdysseyDesktop.Forms.EditorMenu
{
    public partial class Odyssey2DAEditorForm : IContainerDocument
    {
        private const string TableFilter = "2DA binary (*.2da)|*.2da|2DA text (*.2da)|*.2da|CSV table (*.csv)|*.csv|SDK XML table (*.xml)|*.xml|TSV table (*.tsv)|*.tsv|SDK JSON table (*.json)|*.json";
        private DesktopSession session;
        private bool rendering;
        private string search = "";
        private int searchPosition = -1;
        private IList<TwoDaCell> matches = new List<TwoDaCell>();
        public TwoDaDocument Document { get; private set; }
        public Func<string, string, string> RequestText { get; set; }
        public Func<DialogResult> ConfirmUnsavedChanges { get; set; }
        public Func<SaveDocumentRequest, bool> RequestSaveAs { get; set; }
        public Func<SaveDocumentRequest, bool> SaveToContainer { get; set; }
        public event EventHandler CommandsChanged;
        private int Row { get { return dgvTable.CurrentCell == null ? -1 : dgvTable.CurrentCell.RowIndex; } }
        private int Column { get { return dgvTable.CurrentCell == null ? -1 : dgvTable.CurrentCell.ColumnIndex; } }
        private bool Writable { get { return Document != null && !Document.IsReadOnly; } }
        private void InitializeSdkForm()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            RequestText = (title, value) => EditorDialogs.Prompt(this, title, value);
            RequestSaveAs = request => EditorDialogs.SaveAs(this, session, request);
            ConfirmUnsavedChanges = () => MessageBox.Show(this, "Save changes to " + Document.ResourceName + "?", "Unsaved 2DA changes", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            cboResourceFormat.Items.Clear(); cboResourceFormat.Items.AddRange(new object[] { "2DA V2.b (Binary)", "2DA V2.0 (Text)", "CSV", "SDK XML", "TSV", "SDK JSON" });
            cboTargetGame.SelectedIndex = 0;
            cboTargetGame.SelectedIndexChanged += delegate { if (!rendering && Document != null) Document.Editor.KotorVersionIndex = cboTargetGame.SelectedIndex - 1; };
            cboResourceFormat.SelectedIndexChanged += delegate { if (!rendering && Document != null) { Run(() => Document.SetFormat((TwoDaFormat)cboResourceFormat.SelectedIndex)); RefreshTable(); } };
            txtResourceName.ReadOnly = true; txtDefaultValue.Leave += delegate { if (!rendering && Document != null) SetDefault(txtDefaultValue.Text); };
            dgvTable.Columns.Clear(); dgvTable.VirtualMode = true; dgvTable.AutoGenerateColumns = false;
            dgvTable.AllowUserToAddRows = false; dgvTable.AllowUserToDeleteRows = false; dgvTable.AllowUserToOrderColumns = false;
            dgvTable.CellValueNeeded += delegate(object sender, DataGridViewCellValueEventArgs e) { if (Document != null && e.RowIndex < Document.Editor.RowCount && e.ColumnIndex < Document.Editor.TotalColumnCount) e.Value = Document.Editor.GetCellValue(e.RowIndex, e.ColumnIndex); };
            dgvTable.CellValuePushed += delegate(object sender, DataGridViewCellValueEventArgs e) { Run(() => Edit("Edit cell", ed => ed.SetCellValue(e.RowIndex, e.ColumnIndex, Convert.ToString(e.Value)))); };
            dgvTable.SelectionChanged += delegate { if (!rendering) UpdateSelection(); };
            dgvTable.CellFormatting += delegate(object sender, DataGridViewCellFormattingEventArgs e) {
                if (Document != null && mnuViewHighlightChanges.Checked && e.RowIndex >= 0 && e.ColumnIndex >= 0 && e.RowIndex < Document.Editor.RowCount)
                    if (Document.Editor.GetCellValue(e.RowIndex, e.ColumnIndex) != Document.GetSavedValue(e.RowIndex, Document.Editor.GetColumnName(e.ColumnIndex))) e.CellStyle.BackColor = Color.LightGoldenrodYellow;
            };
            dgvTable.CellMouseDown += delegate(object sender, DataGridViewCellMouseEventArgs e) {
                if (e.Button != MouseButtons.Right) return;
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0) dgvTable.CurrentCell = dgvTable[e.ColumnIndex, e.RowIndex];
                if (e.RowIndex >= 0 && e.ColumnIndex < 0) { dgvTable.ClearSelection(); dgvTable.Rows[e.RowIndex].Selected = true; if (dgvTable.ColumnCount > 0) dgvTable.CurrentCell = dgvTable[0, e.RowIndex]; cmsRows.Show(Cursor.Position); }
                if (e.ColumnIndex >= 0 && e.RowIndex < 0) { dgvTable.ClearSelection(); dgvTable.Columns[e.ColumnIndex].Selected = true; if (dgvTable.RowCount > 0) dgvTable.CurrentCell = dgvTable[e.ColumnIndex, 0]; cmsColumns.Show(Cursor.Position); }
            };
            dgvTable.DataError += delegate(object sender, DataGridViewDataErrorEventArgs e) { e.ThrowException = false; Report(e.Exception); };
            dgvTable.KeyDown += delegate(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Delete && !dgvTable.IsCurrentCellInEditMode) { e.SuppressKeyPress = true; Run(() => FillSelected(cls2DAEditor.EmptyValue)); } };
            btnApplyCell.Click += delegate { Run(() => { RequireCell(); int row = Row, column = Column; string value = txtCellValue.Text; Edit("Edit cell", ed => ed.SetCellValue(row, column, value)); }); };
            Wire(() => NewTable(), mnuFileNew, tsbNew); Wire(() => OpenFile(false), mnuFileOpen, tsbOpen);
            Wire(() => Save(false), mnuFileSave, tsbSave); Wire(() => Save(true), mnuFileSaveAs, tsbSaveAs);
            Wire(Reload, mnuFileReload); Wire(Close, mnuFileClose);
            Wire(() => { Document.Undo(); RefreshTable(); }, mnuEditUndo, tsbUndo);
            Wire(() => { Document.Redo(); RefreshTable(); }, mnuEditRedo, tsbRedo);
            Wire(() => Execute(DocumentCommand.Copy), mnuEditCopy, mnuCellCopy);
            Wire(() => Execute(DocumentCommand.Cut), mnuEditCut, mnuCellCut);
            Wire(() => Execute(DocumentCommand.Paste), mnuEditPaste, mnuCellPaste);
            Wire(() => FillSelected(cls2DAEditor.EmptyValue), mnuEditClear, mnuCellClear, mnuCellSetMissing);
            Wire(() => dgvTable.SelectAll(), mnuEditSelectAll);
            Wire(() => ShowInspector(tpgTableProperties), mnuTableProperties);
            Wire(() => { string value = RequestText("Table default (empty removes DEFAULT)", txtDefaultValue.Text); if (value != null) SetDefault(value); }, mnuTableDefaultValue);
            Wire(() => Sort(true), mnuTableSortAscending); Wire(() => Sort(false), mnuTableSortDescending);
            Wire(() => Edit("Clear table", ed => ed.ClearRows()), mnuTableClear);
            Wire(() => Edit("Add row", ed => ed.AddRow(NextRowLabel(ed))), mnuRowsAdd, mnuRowAdd, tsbAddRow);
            Wire(() => { RequireCell(); int row = Row; Edit("Insert row", ed => ed.InsertRow(row, NextRowLabel(ed))); }, mnuRowsInsert, mnuRowInsert);
            Wire(() => { RequireCell(); int row = Row; Edit("Duplicate row", ed => { int duplicate = ed.DuplicateRow(row); ed.SetRowLabel(duplicate, NextRowLabel(ed)); }); }, mnuRowsDuplicate, mnuRowDuplicate);
            Wire(DeleteRows, mnuRowsDelete, mnuRowDelete, tsbDeleteRow);
            Wire(() => MoveRow(-1), mnuRowsMoveUp, mnuRowMoveUp); Wire(() => MoveRow(1), mnuRowsMoveDown, mnuRowMoveDown);
            Wire(EditRowLabel, mnuRowsEditLabel, mnuRowEditLabel);
            Wire(() => { string start = RequestText("Renumber row labels starting at", "0"); if (start != null) Edit("Renumber row labels", ed => ed.RenumberRowLabelColumn(Int32.Parse(start), false)); }, mnuRowsRenumber);
            Wire(() => { RequireCell(); Clipboard.SetText(Document.Editor.CopyRowAsCsv(Row)); }, mnuRowCopy);
            Wire(() => AddColumn(false, false), mnuColumnsAdd, mnuColumnAdd, tsbAddColumn);
            Wire(() => AddColumn(true, false), mnuColumnsInsert, mnuColumnInsert);
            Wire(() => AddColumn(false, true), mnuColumnsDuplicate, mnuColumnDuplicate);
            Wire(RenameColumn, mnuColumnsRename, mnuColumnRename);
            Wire(DeleteColumns, mnuColumnsDelete, mnuColumnDelete, tsbDeleteColumn);
            Wire(() => MoveColumn(-1), mnuColumnsMoveLeft, mnuColumnMoveLeft); Wire(() => MoveColumn(1), mnuColumnsMoveRight, mnuColumnMoveRight);
            Wire(() => dgvTable.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.DisplayedCells), mnuColumnsAutoSize, mnuColumnAutoSize);
            Wire(() => ShowInspector(tpgColumnProperties), mnuColumnProperties);
            Wire(() => Find(true, 1), mnuSearchFind, tsbFind); Wire(() => Find(false, 1), mnuSearchFindNext); Wire(() => Find(false, -1), mnuSearchFindPrevious);
            Wire(Replace, mnuSearchReplace, tsbReplace); Wire(() => GoTo(true), mnuSearchGoToRow); Wire(() => GoTo(false), mnuSearchGoToColumn);
            Wire(ValidateTable, mnuToolsValidate, tsbValidate); Wire(Compare, mnuToolsCompare);
            Wire(() => OpenFile(true), mnuToolsImport, tsbImport); Wire(Export, mnuToolsExport, tsbExport);
            Wire(() => ShowInspector(tpgStatistics), mnuToolsStatistics);
            Wire(() => { string value = RequestText("Fill selected cells with", ""); if (value != null) FillSelected(value); }, mnuCellFillSelection);
            Wire(() => FillSelected(String.IsNullOrEmpty(txtDefaultValue.Text) ? cls2DAEditor.EmptyValue : txtDefaultValue.Text), mnuCellSetDefault);
            Wire(RevertCells, mnuCellRevert); Wire(() => ShowInspector(tpgCellProperties), mnuCellProperties);
            Wire(() => rtbOutput.Clear(), tsbClearOutput); Wire(() => { if (rtbOutput.TextLength > 0) Clipboard.SetText(rtbOutput.Text); }, tsbCopyOutput);
            Wire(() => { if (sfdOutput.ShowDialog(this) == DialogResult.OK) { RequireSession(); session.EnsureWritableOutput(sfdOutput.FileName); File.WriteAllText(sfdOutput.FileName, rtbOutput.Text); } }, tsbSaveOutput);
            mnuViewInspector.CheckedChanged += delegate { spcEditor.Panel2Collapsed = !mnuViewInspector.Checked; };
            mnuViewDiagnostics.CheckedChanged += delegate { spcMain.Panel2Collapsed = !mnuViewDiagnostics.Checked; };
            mnuViewCellEditor.CheckedChanged += delegate { pnlCellEditor.Visible = mnuViewCellEditor.Checked; };
            mnuViewRowHeaders.CheckedChanged += delegate { dgvTable.RowHeadersVisible = mnuViewRowHeaders.Checked; };
            mnuViewGridLines.CheckedChanged += delegate { dgvTable.CellBorderStyle = mnuViewGridLines.Checked ? DataGridViewCellBorderStyle.Single : DataGridViewCellBorderStyle.None; };
            mnuViewHighlightChanges.CheckedChanged += delegate { dgvTable.Invalidate(); };
            Wire(() => { mnuViewInspector.Checked = mnuViewDiagnostics.Checked = mnuViewCellEditor.Checked = mnuViewRowHeaders.Checked = mnuViewGridLines.Checked = mnuViewHighlightChanges.Checked = true; spcEditor.SplitterDistance = Math.Max(spcEditor.Panel1MinSize, spcEditor.Width * 3 / 4); spcMain.SplitterDistance = Math.Max(spcMain.Panel1MinSize, spcMain.Height * 3 / 4); }, mnuViewResetLayout);
            lvwFindResults.DoubleClick += delegate { Run(() => { if (lvwFindResults.SelectedItems.Count == 1) Navigate(lvwFindResults.SelectedItems[0].Tag as TwoDaCell); }); };
            FormClosing += delegate(object sender, FormClosingEventArgs e) { try { if (!PrepareChange()) e.Cancel = true; } catch (Exception error) { Report(error); e.Cancel = true; } };
            Disposed += delegate { if (Document != null) Document.Dispose(); CommandsChanged = null; };
            SetDocument(TwoDaDocument.Create("newtable.2da", -1, "label"));
        }
        private void Wire(Action action, params ToolStripItem[] items) { foreach (var item in items) item.Click += delegate { Run(action); }; }
        private void Run(Action action) { try { action(); } catch (Exception error) { Report(error); } finally { if (!IsDisposed) UpdateState(); } }
        private void Report(Exception error) { if (error == null) return; stlStatus.Text = error.Message; rtbOutput.AppendText("Error: " + error.Message + Environment.NewLine); erpEditor.SetError(dgvTable, error.Message); }
        private void RequireSession() { if (session == null) throw new InvalidOperationException("Open the editor from the Odyssey desktop SDK session."); }
        private void RequireCell() { if (Row < 0 || Column < 0) throw new InvalidOperationException("Select a table cell first."); }
        public void BindSession(DesktopSession value) { session = value ?? throw new ArgumentNullException("value"); if (Document != null) Document.Editor.KotorVersionIndex = session.GameIndex; RefreshTable(); }
        private void SetDocument(TwoDaDocument value)
        {
            if (Document != null) { Document.Changed -= DocumentChanged; Document.Dispose(); }
            Document = value; Document.Changed += DocumentChanged; searchPosition = -1; matches = new List<TwoDaCell>();
            lvwFindResults.Items.Clear(); lvwValidation.Items.Clear(); lvwChangeHistory.Items.Clear(); RefreshTable();
        }
        private void DocumentChanged(object sender, EventArgs e)
        {
            if (lvwValidation.Items.Count > 0) { lvwValidation.Items.Clear(); lvwValidation.Items.Add(new ListViewItem(new[] { "Info", "CHANGED", "", "", "The table changed. Run Validate Table again to check this version." })); }
            lvwFindResults.Items.Clear(); matches = new List<TwoDaCell>(); searchPosition = -1;
            UpdateState();
        }
        private bool PrepareChange()
        {
            dgvTable.EndEdit();
            if (Document == null || !Document.HasChanges) return true;
            DialogResult answer = ConfirmUnsavedChanges();
            return answer == DialogResult.No || (answer == DialogResult.Yes && Save(false));
        }
        public bool LoadFile(string path, bool readOnly)
        { return LoadFile(path, readOnly, session == null ? -1 : session.GameIndex); }
        public bool LoadFile(string path, bool readOnly, int gameIndex)
        {
            RequireSession();
            try { session.EnsureWritableOutput(path); } catch (InvalidOperationException) { readOnly = true; }
            catch (IOException) { readOnly = true; }
            var next = TwoDaDocument.LoadFile(path, gameIndex, readOnly);
            try { if (!PrepareChange()) { next.Dispose(); return false; } }
            catch { next.Dispose(); throw; }
            SetDocument(next); return true;
        }
        public bool LoadResource(byte[] bytes, string name, int gameIndex, bool readOnly)
        {
            var next = TwoDaDocument.Load(bytes, name, gameIndex, readOnly);
            try { if (!PrepareChange()) { next.Dispose(); return false; } }
            catch { next.Dispose(); throw; }
            SetDocument(next); return true;
        }
        private bool NewTable() { if (!PrepareChange()) return false; SetDocument(TwoDaDocument.Create("newtable.2da", session == null ? -1 : session.GameIndex, "label")); return true; }
        private void OpenFile(bool import)
        {
            var dialog = import ? ofdImport : ofdResource;
            dialog.Filter = "Supported tables|*.2da;*.csv;*.tsv;*.xml;*.json;*.txt|All files|*.*";
            if (dialog.ShowDialog(this) == DialogResult.OK) LoadFile(dialog.FileName, false);
        }
        private void Reload() { if (String.IsNullOrEmpty(Document.SourcePath)) throw new InvalidOperationException("This resource has no saved file to reload."); LoadFile(Document.SourcePath, Document.IsReadOnly, Document.Editor.KotorVersionIndex); }
        private bool Save(bool saveAs)
        {
            RequireSession(); dgvTable.EndEdit(); string path = Document.SourcePath; TwoDaFormat format = Document.Format;
            if (!saveAs && SaveToContainer != null && !Document.IsReadOnly && String.IsNullOrEmpty(Document.SourcePath)) return SaveToContainer(SaveDocumentRequest.ForTable(Document, RefreshTable)); 
            if (saveAs || Document.IsReadOnly || String.IsNullOrEmpty(path))
            {
                return RequestSaveAs(SaveDocumentRequest.ForTable(Document, RefreshTable));
            }
            session.EnsureWritableOutput(path); Document.Save(path, format, true); RefreshTable(); stlStatus.Text = "Saved " + path; return true;
        }
        public void SaveTo(string path, bool overwrite)
        { RequireSession(); dgvTable.EndEdit(); session.EnsureWritableOutput(path); Document.Save(path, overwrite); RefreshTable(); stlStatus.Text = "Saved " + path; }
        private static TwoDaFormat FormatForPath(string path, TwoDaFormat chosen)
        {
            switch (Path.GetExtension(path).ToLowerInvariant())
            {
                case ".2da": return chosen == TwoDaFormat.Text ? TwoDaFormat.Text : TwoDaFormat.Binary;
                case ".txt": return TwoDaFormat.Text; case ".csv": return TwoDaFormat.Csv; case ".xml": return TwoDaFormat.Xml;
                case ".tsv": return TwoDaFormat.Tsv; case ".json": return TwoDaFormat.Json;
                default: throw new InvalidOperationException("Choose a .2da, .txt, .csv, .tsv, .xml or .json destination.");
            }
        }
        private void Export()
        {
            sfdExport.Filter = TableFilter; sfdExport.FilterIndex = 3;
            if (sfdExport.ShowDialog(this) != DialogResult.OK) return;
            RequireSession(); session.EnsureWritableOutput(sfdExport.FileName);
            Document.Export(sfdExport.FileName, FormatForPath(sfdExport.FileName, (TwoDaFormat)(sfdExport.FilterIndex - 1)), true);
            stlStatus.Text = "Exported " + sfdExport.FileName;
        }
        private void Edit(string action, Action<cls2DAEditor> edit)
        {
            using (var before = Document.Editor.GetTableCopy())
            {
                Document.Apply(edit);
                foreach (var change in Document.Compare(before)) lvwChangeHistory.Items.Add(new ListViewItem(new[] { DateTime.Now.ToString("T"), action, change.Row.ToString(), change.ColumnName, change.OtherValue ?? "(missing)", change.Value ?? "(missing)" }));
                if (action == "Set table default") lvwChangeHistory.Items.Add(new ListViewItem(new[] { DateTime.Now.ToString("T"), action, "", "DEFAULT", Convert.ToString(before.ExtendedProperties[cls2DATextSerializer.DefaultProperty]), txtDefaultValue.Text }));
                while (lvwChangeHistory.Items.Count > 2000) lvwChangeHistory.Items.RemoveAt(0);
            }
            RefreshTable(); erpEditor.SetError(dgvTable, ""); stlStatus.Text = action;
        }
        private void RefreshTable()
        {
            if (Document == null || IsDisposed) return;
            int row = Row, column = Column; rendering = true;
            try
            {
                var editor = Document.Editor;
                bool changedColumns = dgvTable.ColumnCount != editor.TotalColumnCount || dgvTable.Columns.Cast<DataGridViewColumn>().Where((c, i) => c.HeaderText != editor.GetColumnName(i)).Any();
                if (changedColumns)
                {
                    dgvTable.RowCount = 0; dgvTable.Columns.Clear();
                    for (int c = 0; c < editor.TotalColumnCount; c++) dgvTable.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = editor.GetColumnName(c), Name = "column" + c, SortMode = DataGridViewColumnSortMode.NotSortable, Frozen = c == 0, Width = c == 0 ? 85 : 120 });
                }
                dgvTable.RowCount = editor.RowCount;
                if (row >= 0 && row < dgvTable.RowCount && column >= 0 && column < dgvTable.ColumnCount) dgvTable.CurrentCell = dgvTable[column, row];
                txtResourceName.Text = Document.ResourceName; txtDefaultValue.Text = Convert.ToString(editor.Table.ExtendedProperties[cls2DATextSerializer.DefaultProperty]);
                cboResourceFormat.SelectedIndex = (int)Document.Format; cboTargetGame.SelectedIndex = editor.KotorVersionIndex + 1;
                prgTableProperties.SelectedObject = new { Resource = Document.ResourceName, Path = Document.SourcePath, Format = Document.Format, Rows = editor.RowCount, DataColumns = editor.ColumnCount, Default = txtDefaultValue.Text, ReadOnly = Document.IsReadOnly };
                lvwStatistics.Items.Clear();
                lvwStatistics.Items.Add(new ListViewItem(new[] { "Rows", editor.RowCount.ToString() }));
                lvwStatistics.Items.Add(new ListViewItem(new[] { "Data columns", editor.ColumnCount.ToString() }));
                lvwStatistics.Items.Add(new ListViewItem(new[] { "Duplicate row labels", editor.HasDuplicateRowLabels() ? "Yes" : "No" }));
                dgvTable.Invalidate();
            }
            finally { rendering = false; }
            UpdateSelection(); UpdateState();
        }
        private void UpdateSelection()
        {
            if (Document == null) return;
            stlSelectionCount.Text = "Selected: " + dgvTable.SelectedCells.Count;
            bool valid = Row >= 0 && Column >= 0 && Row < Document.Editor.RowCount && Column < Document.Editor.TotalColumnCount;
            txtCellAddress.Text = valid ? "Row " + Row + ", " + Document.Editor.GetColumnName(Column) : "No cell selected";
            txtCellValue.Text = valid ? Document.Editor.GetCellValue(Row, Column) : "";
            prgCellProperties.SelectedObject = valid ? new { Row = Row, Column = Document.Editor.GetColumnName(Column), Value = txtCellValue.Text, SavedValue = Document.GetSavedValue(Row, Document.Editor.GetColumnName(Column)) } : null;
            prgColumnProperties.SelectedObject = Column >= 0 && Column < Document.Editor.TotalColumnCount ? new { Index = Column, Name = Document.Editor.GetColumnName(Column), Values = Document.Editor.RowCount } : null;
            UpdateState();
        }
        private void UpdateState()
        {
            if (Document == null || IsDisposed) return;
            stlRowCount.Text = "Rows: " + Document.Editor.RowCount; stlColumnCount.Text = "Columns: " + Document.Editor.ColumnCount;
            stlModified.Text = Document.HasChanges ? "Modified" : "Unmodified"; stlAccessMode.Text = Document.IsReadOnly ? "Read-only" : "Editable";
            Text = "Odyssey Desktop - " + Document.ResourceName + (Document.HasChanges ? " *" : "") + (Document.IsReadOnly ? " (read-only)" : "");
            dgvTable.ReadOnly = !Writable; txtCellValue.ReadOnly = !Writable;
            txtDefaultValue.ReadOnly = !Writable || (Document.Format != TwoDaFormat.Text && Document.Format != TwoDaFormat.Xml && Document.Format != TwoDaFormat.Json);
            mnuTableDefaultValue.Enabled = !txtDefaultValue.ReadOnly;
            cboResourceFormat.Enabled = Writable;
            btnApplyCell.Enabled = Writable && Row >= 0; mnuRows.Enabled = mnuColumns.Enabled = mnuTable.Enabled = Writable;
            tsbAddRow.Enabled = tsbDeleteRow.Enabled = tsbAddColumn.Enabled = tsbDeleteColumn.Enabled = Writable;
            mnuFileSave.Enabled = tsbSave.Enabled = CanExecute(DocumentCommand.Save);
            mnuEditUndo.Enabled = tsbUndo.Enabled = CanExecute(DocumentCommand.Undo); mnuEditRedo.Enabled = tsbRedo.Enabled = CanExecute(DocumentCommand.Redo);
            mnuEditCut.Enabled = mnuCellCut.Enabled = CanExecute(DocumentCommand.Cut); mnuEditPaste.Enabled = mnuCellPaste.Enabled = CanExecute(DocumentCommand.Paste);
            mnuEditClear.Enabled = mnuCellClear.Enabled = mnuCellSetMissing.Enabled = mnuCellSetDefault.Enabled = mnuCellFillSelection.Enabled = mnuCellRevert.Enabled = Writable && dgvTable.SelectedCells.Count > 0;
            mnuSearchReplace.Enabled = tsbReplace.Enabled = Writable;
            mnuFileReload.Enabled = !String.IsNullOrEmpty(Document.SourcePath);
            foreach (ToolStripItem item in cmsRows.Items) if (!(item is ToolStripSeparator)) item.Enabled = Writable || item == mnuRowCopy;
            foreach (ToolStripItem item in cmsColumns.Items) if (!(item is ToolStripSeparator)) item.Enabled = Writable || item == mnuColumnAutoSize || item == mnuColumnProperties;
            var handler = CommandsChanged; if (handler != null) handler(this, EventArgs.Empty);
        }
        public bool CanExecute(DocumentCommand command)
        {
            if (Document == null) return false;
            if (command == DocumentCommand.SaveAs) return true;
            if (command == DocumentCommand.Copy) return dgvTable.SelectedCells.Count > 0;
            if (!Writable) return false;
            if (command == DocumentCommand.Save) return Document.HasChanges || String.IsNullOrEmpty(Document.SourcePath);
            if (command == DocumentCommand.Undo) return Document.CanUndo;
            if (command == DocumentCommand.Redo) return Document.CanRedo;
            return dgvTable.SelectedCells.Count > 0;
        }
        public bool Execute(DocumentCommand command)
        {
            if (!CanExecute(command)) return false;
            if (command == DocumentCommand.Save || command == DocumentCommand.SaveAs) return Save(command == DocumentCommand.SaveAs);
            if (command == DocumentCommand.Undo) Document.Undo();
            else if (command == DocumentCommand.Redo) Document.Redo();
            else if (command == DocumentCommand.Copy || command == DocumentCommand.Cut)
            { var data = dgvTable.GetClipboardContent(); if (data != null) Clipboard.SetDataObject(data, true); if (command == DocumentCommand.Cut) FillSelected(cls2DAEditor.EmptyValue); }
            else if (command == DocumentCommand.Paste) Paste(Clipboard.GetText());
            else if (command == DocumentCommand.Delete) FillSelected(cls2DAEditor.EmptyValue);
            RefreshTable(); return true;
        }
        private Point[] SelectedCells() { return dgvTable.SelectedCells.Cast<DataGridViewCell>().Where(c => c.RowIndex >= 0).Select(c => new Point(c.ColumnIndex, c.RowIndex)).ToArray(); }
        private void FillSelected(string value) { var cells = SelectedCells(); Edit("Fill cells", ed => { foreach (var cell in cells) ed.SetCellValue(cell.Y, cell.X, value); }); }
        private void RevertCells() { var cells = SelectedCells(); Edit("Revert cells", ed => { foreach (var cell in cells) ed.SetCellValue(cell.Y, cell.X, Document.GetSavedValue(cell.Y, ed.GetColumnName(cell.X))); }); }
        private void Paste(string text)
        {
            RequireCell(); int row = Row, column = Column; var values = cls2DACsvSerializer.DeserializeRecords(text, '\t');
            if (values.Count == 0) return;
            if (row + values.Count > Document.Editor.RowCount || values.Any(v => column + v.Length > Document.Editor.TotalColumnCount)) throw new InvalidOperationException("The pasted range exceeds the table. Add rows or columns first.");
            Edit("Paste cells", ed => { for (int r = 0; r < values.Count; r++) for (int c = 0; c < values[r].Length; c++) ed.SetCellValue(row + r, column + c, values[r][c]); });
        }
        private static string NextRowLabel(cls2DAEditor editor) { int value = editor.RowCount; while (editor.ContainsRowLabel(value.ToString())) value++; return value.ToString(); }
        private void DeleteRows() { var rows = SelectedCells().Select(p => p.Y).Distinct().OrderByDescending(i => i).ToArray(); Edit("Delete rows", ed => { foreach (int row in rows) ed.RemoveRow(row); }); }
        private void MoveRow(int offset) { RequireCell(); int row = Row; if (row + offset < 0 || row + offset >= Document.Editor.RowCount) return; Edit("Move row", ed => ed.MoveRow(row, row + offset)); dgvTable.CurrentCell = dgvTable[Math.Max(0, Column), row + offset]; }
        private void EditRowLabel() { RequireCell(); int row = Row; string value = RequestText("Row label", Document.Editor.GetRowLabel(row)); if (value != null) Edit("Edit row label", ed => ed.SetRowLabel(row, value)); }
        private void AddColumn(bool insert, bool duplicate)
        {
            int column = Column; if (duplicate && column < 1) throw new InvalidOperationException("Select a data column to duplicate.");
            string name = RequestText("Column name", duplicate ? Document.Editor.GetColumnName(column) + "_copy" : "new_column"); if (name == null) return;
            Edit(duplicate ? "Duplicate column" : "Add column", ed => { string[] values = duplicate ? ed.GetColumnValues(column) : null; int index = ed.InsertColumn(insert ? Math.Max(1, column) : ed.TotalColumnCount, name); if (values != null) for (int row = 0; row < values.Length; row++) ed.SetCellValue(row, index, values[row]); });
        }
        private void RenameColumn() { RequireCell(); if (Column == 0) throw new InvalidOperationException("The row-label heading is fixed."); string old = Document.Editor.GetColumnName(Column); string name = RequestText("Column name", old); if (name != null) Edit("Rename column", ed => ed.RenameColumn(old, name)); }
        private void DeleteColumns() { var columns = SelectedCells().Select(p => p.X).Where(i => i > 0).Distinct().OrderByDescending(i => i).ToArray(); Edit("Delete columns", ed => { foreach (int column in columns) ed.RemoveColumn(column); }); }
        private void MoveColumn(int offset) { RequireCell(); int column = Column; if (column < 1 || column + offset < 1 || column + offset >= Document.Editor.TotalColumnCount) return; Edit("Move column", ed => ed.MoveColumn(column, column + offset)); }
        private void Sort(bool ascending) { RequireCell(); string name = Document.Editor.GetColumnName(Column); Edit("Sort rows", ed => { ed.Sort(name, ascending); using (var sorted = ed.GetSortedTableCopy()) ed.LoadTable(sorted); }); }
        private void SetDefault(string value)
        { Run(() => { if (!Writable || txtDefaultValue.ReadOnly) return; Edit("Set table default", ed => ed.Table.ExtendedProperties[cls2DATextSerializer.DefaultProperty] = value); }); }
        private void ShowInspector(TabPage page) { mnuViewInspector.Checked = true; tabInspector.SelectedTab = page; UpdateSelection(); }
        private void Find(bool prompt, int direction)
        {
            if (prompt || search.Length == 0) { string value = RequestText("Find text (case-insensitive)", search); if (value == null) return; search = value; searchPosition = -1; }
            matches = Document.Find(search, false); lvwFindResults.Items.Clear();
            foreach (var cell in matches) lvwFindResults.Items.Add(new ListViewItem(new[] { cell.Row.ToString(), cell.ColumnName, cell.Value, search }) { Tag = cell });
            mnuViewDiagnostics.Checked = true; tabDiagnostics.SelectedTab = tpgFindResults;
            if (matches.Count > 0) { searchPosition = (searchPosition + direction + matches.Count) % matches.Count; Navigate(matches[searchPosition]); }
            stlStatus.Text = matches.Count + " matching cells";
        }
        private void Navigate(TwoDaCell cell) { if (cell != null && cell.Row >= 0 && cell.Row < dgvTable.RowCount && cell.Column >= 0 && cell.Column < dgvTable.ColumnCount) { dgvTable.ClearSelection(); dgvTable.CurrentCell = dgvTable[cell.Column, cell.Row]; dgvTable.CurrentCell.Selected = true; } }
        private void Replace()
        {
            string from = RequestText("Replace exact cell value (case-sensitive)", search); if (from == null) return;
            string to = RequestText("Replacement value", ""); if (to == null) return;
            Edit("Replace values", ed => { for (int column = 1; column < ed.TotalColumnCount; column++) ed.ReplaceValues(ed.GetColumnName(column), from, to); });
        }
        private void GoTo(bool row)
        {
            string value = RequestText(row ? "Go to row index (zero-based)" : "Go to column name", row ? "0" : "label"); if (value == null) return;
            int r = row ? Int32.Parse(value) : Math.Max(0, Row), c = row ? Math.Max(0, Column) : Document.Editor.IndexOfColumnName(value);
            if (r < 0 || r >= dgvTable.RowCount || c < 0 || c >= dgvTable.ColumnCount) throw new InvalidOperationException("That row or column does not exist in this table.");
            dgvTable.CurrentCell = dgvTable[c, r];
        }
        private void ValidateTable()
        {
            lvwValidation.Items.Clear();
            try { byte[] bytes = Document.Serialize(Document.Format); lvwValidation.Items.Add(new ListViewItem(new[] { "Passed", "FORMAT", "", "", "Table can be serialized as " + Document.Format + " (" + bytes.Length + " bytes). Game-specific references are not checked." })); }
            catch (Exception error) { lvwValidation.Items.Add(new ListViewItem(new[] { "Error", "FORMAT", "", "", error.Message })); }
            if (Document.Editor.HasDuplicateRowLabels()) lvwValidation.Items.Add(new ListViewItem(new[] { "Warning", "ROW_LABEL", "", "", "Some row labels repeat. The engine uses physical row positions; repeated labels make editing ambiguous." }));
            mnuViewDiagnostics.Checked = true; tabDiagnostics.SelectedTab = tpgValidation;
        }
        private void Compare()
        {
            ofdCompare.Filter = "Supported tables|*.2da;*.csv;*.tsv;*.xml;*.json;*.txt";
            if (ofdCompare.ShowDialog(this) != DialogResult.OK) return;
            using (var other = TwoDaDocument.LoadFile(ofdCompare.FileName, Document.Editor.KotorVersionIndex, true))
            {
                lvwFindResults.Items.Clear();
                foreach (var cell in Document.Compare(other.Editor.Table)) lvwFindResults.Items.Add(new ListViewItem(new[] { cell.Row.ToString(), cell.ColumnName, cell.Value ?? "(missing)", "Other: " + (cell.OtherValue ?? "(missing)") }) { Tag = cell });
                stlStatus.Text = lvwFindResults.Items.Count + " differing cells (matched by row position and column name)";
                mnuViewDiagnostics.Checked = true; tabDiagnostics.SelectedTab = tpgFindResults;
            }
        }
    }
}
