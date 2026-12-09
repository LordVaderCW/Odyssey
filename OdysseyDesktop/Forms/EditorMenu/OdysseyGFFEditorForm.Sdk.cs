// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Odyssey.Classes.Systems.Editor.GFF;
using Odyssey.Classes.Systems.FileFormats;
using OdysseyDesktop.Services;

namespace OdysseyDesktop.Forms.EditorMenu
{
    public partial class OdysseyGFFEditorForm : IContainerDocument
    {
        private sealed class Address { internal int Structure, Field = -1, Entry = -1; }
        private DesktopSession session;
        private bool rendering, pending;
        private int structure, field = -1;
        private Address listEntry;
        private byte[] binary = new byte[0];
        private List<GffLocalizedText> strings = new List<GffLocalizedText>();
        private string search = "";
        private IList<GffSearchResult> matches = new List<GffSearchResult>();
        private int matchIndex = -1;
        public GffDocument Document { get; private set; }
        public Func<string, string, string> RequestText { get; set; }
        public Func<string, string, string> RequestMultilineText { get; set; }
        public Func<DialogResult> ConfirmUnsavedChanges { get; set; }
        public Func<SaveDocumentRequest, bool> RequestSaveAs { get; set; }
        public Func<SaveDocumentRequest, bool> SaveToContainer { get; set; }
        public event EventHandler CommandsChanged;
        private bool Writable { get { return Document != null && !Document.IsReadOnly; } }
        private GFF_Field SelectedField { get { return Document == null || field < 0 || structure >= Document.Model.StructureCount || field >= Document.Model.GetStructureAt(structure).fields.Length ? null : Document.Model.GetStructureAt(structure).fields[field]; } }
        private void InitializeSdkForm()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            RequestText = (title, value) => EditorDialogs.Prompt(this, title, value);
            RequestSaveAs = request => EditorDialogs.SaveAs(this, session, request);
            RequestMultilineText = (title, value) => EditorDialogs.Prompt(this, title, value, true);
            ConfirmUnsavedChanges = () => MessageBox.Show(this, "Save changes to " + Document.ResourceName + "?", "Unsaved GFF changes", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            txtResourceName.ReadOnly = true; cboFileVersion.Items.Clear(); cboFileVersion.Items.Add("V3.2"); cboFileVersion.SelectedIndex = 0; cboFileVersion.Enabled = false;
            cboTargetGame.SelectedIndex = 0;
            cboTargetGame.SelectedIndexChanged += delegate { if (!rendering && Document != null) Run(() => { CommitPending(); Document.SelectGame(cboTargetGame.SelectedIndex - 1); RefreshDocument(); }); };
            cboFileType.SelectedIndexChanged += delegate { if (!rendering && Document != null && cboFileType.SelectedIndex > 0) { Run(() => { CommitPending(); Document.SetFileType(cboFileType.Text); }); RefreshDocument(); } };
            tvwHierarchy.BeforeExpand += delegate(object sender, TreeViewCancelEventArgs e) { Run(() => PopulateNode(e.Node)); };
            tvwHierarchy.AfterSelect += delegate(object sender, TreeViewEventArgs e) { if (!rendering && e.Node.Tag is Address) { var address = (Address)e.Node.Tag; BeginInvoke(new Action(() => { if (!IsDisposed) Run(() => SelectAddress(address)); })); } };
            tvwHierarchy.NodeMouseDoubleClick += delegate(object sender, TreeNodeMouseClickEventArgs e) { if (e.Node.Tag is Address) Run(() => FollowReference((Address)e.Node.Tag)); };
            tvwHierarchy.NodeMouseClick += delegate(object sender, TreeNodeMouseClickEventArgs e) { if (e.Button == MouseButtons.Right) tvwHierarchy.SelectedNode = e.Node; };
            lvwStructureFields.MouseDown += delegate(object sender, MouseEventArgs e) { if (e.Button == MouseButtons.Right) { var hit = lvwStructureFields.HitTest(e.Location); if (hit.Item != null) { lvwStructureFields.SelectedItems.Clear(); hit.Item.Selected = true; } } };
            txtHierarchyFilter.TextChanged += delegate { if (!rendering) Run(() => { CommitPending(); BuildHierarchy(); }); };
            btnClearHierarchyFilter.Click += delegate { txtHierarchyFilter.Clear(); };
            lvwStructureFields.SelectedIndexChanged += delegate {
                if (rendering || lvwStructureFields.SelectedItems.Count != 1) return;
                int selected = (int)lvwStructureFields.SelectedItems[0].Tag;
                // Applying a pending draft rebuilds the list. Defer until the native
                // selection notification has finished using the selected ListViewItem.
                BeginInvoke(new Action(() => { if (!IsDisposed) Run(() => { CommitPending(); field = selected; RefreshFields(); LoadValue(); }); }));
            };
            lvwStructureFields.DoubleClick += delegate { Run(EditValue); };
            txtFieldLabel.TextChanged += DraftChanged; txtFieldValue.TextChanged += DraftChanged; txtStringReference.TextChanged += DraftChanged;
            cboFieldType.SelectedIndexChanged += delegate { if (!rendering && SelectedField != null) Run(() => { SetDraftValue((GFFField)cboFieldType.SelectedIndex); pending = true; UpdateState(); }); };
            txtStructureID.Leave += delegate { if (!rendering && Document != null && Writable) Run(() => { int id = ParseId(txtStructureID.Text); if (id != Document.Model.GetStructureAt(structure).type) Edit("Set structure ID", g => g.GetStructureAt(structure).type = id); }); };
            btnApplyValue.Click += delegate { Run(ApplyValue); }; btnRevertValue.Click += delegate { pending = false; LoadValue(); };
            Wire(() => NewResource(), mnuFileNew, tsbNew); Wire(() => OpenFile(false), mnuFileOpen, tsbOpen);
            Wire(() => Save(false), mnuFileSave, tsbSave); Wire(() => Save(true), mnuFileSaveAs, tsbSaveAs); Wire(Reload, mnuFileReload); Wire(Close, mnuFileClose);
            Wire(() => { CommitPending(); Document.Undo(); RefreshDocument(); }, mnuEditUndo, tsbUndo);
            Wire(() => { CommitPending(); Document.Redo(); RefreshDocument(); }, mnuEditRedo, tsbRedo);
            Wire(() => Execute(DocumentCommand.Cut), mnuEditCut, mnuNodeCut); Wire(() => Execute(DocumentCommand.Copy), mnuEditCopy, mnuNodeCopy);
            Wire(() => Execute(DocumentCommand.Paste), mnuEditPaste, mnuNodePaste); Wire(DeleteSelection, mnuEditDelete, tsbDelete, mnuNodeDelete);
            Wire(() => AddField(GFFField.GFF_Struct), mnuStructureAdd, tsbAddStructure, mnuNodeAddStructure);
            Wire(() => AddField(GFFField.GFF_List), mnuStructureAddList, tsbAddList, mnuNodeAddList);
            Wire(AddListEntry, mnuStructureAddListEntry, tsbAddListEntry, mnuNodeAddListEntry);
            Wire(DuplicateStructure, mnuStructureDuplicate); Wire(DeleteStructure, mnuStructureDelete);
            Wire(() => MoveStructure(-1), mnuStructureMoveUp); Wire(() => MoveStructure(1), mnuStructureMoveDown);
            Wire(() => { string value = RequestText("Structure ID (signed or unsigned 32-bit)", txtStructureID.Text); if (value != null) Edit("Set structure ID", g => g.GetStructureAt(structure).type = ParseId(value)); }, mnuStructureSetID);
            Wire(() => ShowInspector(tpgStructureProperties), mnuStructureProperties);
            Wire(() => AddField(GFFField.GFF_CExoString), mnuFieldsAdd, tsbAddField, mnuNodeAddField, mnuFieldAdd);
            Wire(RenameField, mnuFieldsRename, mnuFieldRename);
            Wire(() => { RequireField(); cboFieldType.Focus(); cboFieldType.DroppedDown = true; }, mnuFieldsChangeType, mnuFieldChangeType);
            Wire(DuplicateField, mnuFieldsDuplicate, mnuFieldDuplicate); Wire(DeleteField, mnuFieldsDelete, mnuFieldDelete);
            Wire(() => MoveField(-1), mnuFieldsMoveUp); Wire(() => MoveField(1), mnuFieldsMoveDown);
            Wire(EditValue, mnuFieldsEditValue, mnuFieldEdit); Wire(() => { RequireField(); Edit("Reset field", g => { var target = g.GetStructureAt(structure).fields[field]; target.value = GffValues.CreateDefault(g, target.Type); }); }, mnuFieldsResetValue);
            Wire(() => ShowInspector(tpgFieldProperties), mnuFieldsProperties, mnuFieldProperties, mnuNodeProperties);
            Wire(() => { RequireField(); Clipboard.SetText(GffValues.Format(SelectedField, true)); }, mnuFieldCopyValue);
            Wire(() => { RequireField(); string value = Clipboard.GetText(); Edit("Paste field value", g => { var target = g.GetStructureAt(structure).fields[field]; if (target.Type == GFFField.GFF_CExoLocString) throw new InvalidOperationException("Use the localized-string editor to edit its reference and substrings."); target.value = GffValues.Parse(target.Type, value); }); }, mnuFieldPasteValue);
            Wire(RevertField, mnuFieldRevert);
            Wire(() => { if (SelectedField != null) DuplicateField(); else DuplicateStructure(); }, mnuNodeDuplicate);
            Wire(() => { if (tvwHierarchy.SelectedNode != null) tvwHierarchy.SelectedNode.ExpandAll(); }, mnuNodeExpand);
            Wire(() => { if (tvwHierarchy.SelectedNode != null) tvwHierarchy.SelectedNode.Collapse(); }, mnuNodeCollapse);
            Wire(() => Clipboard.SetText("Structure " + structure + (field < 0 ? "" : "/Field " + field)), mnuNodeCopyPath);
            Wire(() => tvwHierarchy.ExpandAll(), tsbExpandAll); Wire(() => tvwHierarchy.CollapseAll(), tsbCollapseAll); Wire(() => { CommitPending(); RefreshDocument(); }, tsbRefreshHierarchy);
            Wire(() => Find(true, 1), mnuSearchFind, tsbFind); Wire(() => Find(false, 1), mnuSearchFindNext); Wire(() => Find(false, -1), mnuSearchFindPrevious);
            Wire(ReplaceText, mnuSearchReplace); Wire(() => GoTo(false), mnuSearchGoToField); Wire(() => GoTo(true), mnuSearchGoToStructure);
            Wire(ValidateResource, mnuToolsValidate, tsbValidate); Wire(Compare, mnuToolsCompare);
            Wire(() => OpenFile(true), mnuToolsImport, tsbImport); Wire(Export, mnuToolsExport, tsbExport);
            Wire(() => ShowInspector(tpgResourceProperties), mnuToolsStatistics);
            Wire(() => rtbOutput.Clear(), tsbClearOutput); Wire(() => { if (rtbOutput.TextLength > 0) Clipboard.SetText(rtbOutput.Text); }, tsbCopyOutput);
            Wire(() => { if (sfdOutput.ShowDialog(this) == DialogResult.OK) { RequireSession(); session.EnsureWritableOutput(sfdOutput.FileName); GffDocument.WriteBytes(sfdOutput.FileName, Encoding.UTF8.GetBytes(rtbOutput.Text), true); } }, tsbSaveOutput);
            Wire(() => EditString(true), tsbAddString); Wire(() => EditString(false), tsbEditString);
            Wire(() => { if (lvwLocalisedStrings.SelectedItems.Count != 1) return; strings.RemoveAt((int)lvwLocalisedStrings.SelectedItems[0].Tag); pending = true; RenderStrings(); UpdateState(); }, tsbRemoveString);
            lvwLocalisedStrings.DoubleClick += delegate { Run(() => EditString(false)); };
            Wire(() => { if (ofdBinary.ShowDialog(this) == DialogResult.OK) { binary = File.ReadAllBytes(ofdBinary.FileName); pending = true; RenderBinary(); UpdateState(); } }, tsbImportBinary);
            Wire(() => { if (sfdBinary.ShowDialog(this) == DialogResult.OK) { RequireSession(); session.EnsureWritableOutput(sfdBinary.FileName); GffDocument.WriteBytes(sfdBinary.FileName, binary, true); } }, tsbExportBinary);
            Wire(() => { binary = new byte[0]; pending = true; RenderBinary(); UpdateState(); }, tsbClearBinary);
            mnuViewHierarchy.CheckedChanged += delegate { spcHierarchy.Panel1Collapsed = !mnuViewHierarchy.Checked; };
            mnuViewInspector.CheckedChanged += delegate { spcWorkspace.Panel2Collapsed = !mnuViewInspector.Checked; };
            mnuViewDiagnostics.CheckedChanged += delegate { spcMain.Panel2Collapsed = !mnuViewDiagnostics.Checked; };
            mnuViewFieldTypes.CheckedChanged += delegate { if (Document != null) { colFieldType.Width = mnuViewFieldTypes.Checked ? 110 : 0; BuildHierarchy(); } };
            mnuViewFieldIndices.CheckedChanged += delegate { if (Document != null) { colFieldIndex.Width = mnuViewFieldIndices.Checked ? 60 : 0; BuildHierarchy(); } };
            mnuViewHighlightChanges.CheckedChanged += delegate { if (Document != null) RefreshFields(); };
            Wire(() => { mnuViewHierarchy.Checked = mnuViewInspector.Checked = mnuViewDiagnostics.Checked = mnuViewFieldTypes.Checked = mnuViewFieldIndices.Checked = mnuViewHighlightChanges.Checked = true; }, mnuViewResetLayout);
            lvwFindResults.DoubleClick += delegate { Run(() => { if (lvwFindResults.SelectedItems.Count == 1 && lvwFindResults.SelectedItems[0].Tag is GffSearchResult) { var found = (GffSearchResult)lvwFindResults.SelectedItems[0].Tag; SelectAddress(new Address { Structure = found.Structure, Field = found.Field }); } }); };
            FormClosing += delegate(object sender, FormClosingEventArgs e) { try { if (!PrepareChange()) e.Cancel = true; } catch (Exception error) { Report(error); e.Cancel = true; } };
            Disposed += delegate { if (Document != null) Document.Dispose(); CommandsChanged = null; };
            SetDocument(GffDocument.Create("GFF", "newresource.gff", -1));
        }
        private void Wire(Action action, params ToolStripItem[] items) { foreach (var item in items) item.Click += delegate { Run(action); }; }
        private void Run(Action action) { try { action(); } catch (Exception error) { Report(error); } finally { if (!IsDisposed) UpdateState(); } }
        private void Report(Exception error) { stlStatus.Text = error.Message; stlStatus.ToolTipText = error.Message; rtbOutput.AppendText("Error: " + error.Message + Environment.NewLine); erpEditor.SetError(grpFieldValue, error.Message); }
        private void RequireSession() { if (session == null) throw new InvalidOperationException("Open the editor from the Odyssey desktop SDK session."); }
        private void RequireField() { if (SelectedField == null) throw new InvalidOperationException("Select a field in the structure first."); }
        public void BindSession(DesktopSession value) { session = value ?? throw new ArgumentNullException("value"); if (Document != null) Document.SelectGame(session.GameIndex); RefreshDocument(); }
        private void SetDocument(GffDocument value)
        {
            if (Document != null) { Document.Changed -= DocumentChanged; Document.Dispose(); }
            Document = value; Document.Changed += DocumentChanged; structure = 0; field = -1; listEntry = null; pending = false;
            lvwValidation.Items.Clear(); lvwFindResults.Items.Clear(); lvwChangeHistory.Items.Clear(); matches = new List<GffSearchResult>(); matchIndex = -1;
            RefreshDocument();
        }
        private void DocumentChanged(object sender, EventArgs e)
        {
            if (lvwValidation.Items.Count > 0) { lvwValidation.Items.Clear(); lvwValidation.Items.Add(new ListViewItem(new[] { "Info", "CHANGED", "", "", "The resource changed. Validate again to check this version." })); }
            lvwFindResults.Items.Clear(); matches = new List<GffSearchResult>(); matchIndex = -1; UpdateState();
        }
        private bool PrepareChange()
        {
            if (Document == null || (!Document.HasChanges && !pending)) return true;
            var answer = ConfirmUnsavedChanges(); return answer == DialogResult.No || (answer == DialogResult.Yes && Save(false));
        }
        public bool LoadFile(string path, bool readOnly)
        { return LoadFile(path, readOnly, session == null ? -1 : session.GameIndex); }
        public bool LoadFile(string path, bool readOnly, int gameIndex)
        {
            RequireSession(); try { session.EnsureWritableOutput(path); } catch (InvalidOperationException) { readOnly = true; }
            catch (IOException) { readOnly = true; }
            var next = GffDocument.LoadFile(path, gameIndex, readOnly);
            try { if (!PrepareChange()) { next.Dispose(); return false; } } catch { next.Dispose(); throw; }
            SetDocument(next); return true;
        }
        public bool LoadResource(byte[] bytes, string name, int gameIndex, bool readOnly)
        {
            var next = GffDocument.Load(bytes, name, gameIndex, readOnly);
            try { if (!PrepareChange()) { next.Dispose(); return false; } } catch { next.Dispose(); throw; }
            SetDocument(next); return true;
        }
        private bool NewResource() { if (!PrepareChange()) return false; SetDocument(GffDocument.Create("GFF", "newresource.gff", session == null ? -1 : session.GameIndex)); return true; }
        private void OpenFile(bool import)
        {
            var dialog = import ? ofdImport : ofdResource;
            if (dialog.ShowDialog(this) == DialogResult.OK) LoadFile(dialog.FileName, false);
        }
        private void Reload() { if (String.IsNullOrEmpty(Document.SourcePath)) throw new InvalidOperationException("This resource has no saved binary file to reload."); LoadFile(Document.SourcePath, Document.IsReadOnly, Document.Model.GameVersionIndex); }
        private bool Save(bool saveAs)
        {
            RequireSession(); CommitPending(); string path = Document.SourcePath;
            if (!saveAs && SaveToContainer != null && !Document.IsReadOnly && String.IsNullOrEmpty(Document.SourcePath)) return SaveToContainer(SaveDocumentRequest.ForGff(Document, RefreshDocument)); 
            if (saveAs || Document.IsReadOnly || String.IsNullOrEmpty(path))
            {
                return RequestSaveAs(SaveDocumentRequest.ForGff(Document, RefreshDocument));
            }
            SaveTo(path, true); return true;
        }
        public void SaveTo(string path, bool overwrite)
        { RequireSession(); CommitPending(); session.EnsureWritableOutput(path); Document.Save(path, overwrite); RefreshDocument(); stlStatus.Text = "Saved " + path; }
        private void Export() { RequireSession(); CommitPending(); if (sfdExport.ShowDialog(this) != DialogResult.OK) return; session.EnsureWritableOutput(sfdExport.FileName); Document.Export(sfdExport.FileName, true); stlStatus.Text = "Exported " + sfdExport.FileName; }
        private void Edit(string action, Action<clsGFF> edit, bool commitDraft = true)
        {
            if (commitDraft) CommitPending();
            var before = Document.Model; Document.Apply(edit); pending = false;
            foreach (var difference in GffSearch.Compare(before, Document.Model))
                lvwChangeHistory.Items.Add(new ListViewItem(new[] { DateTime.Now.ToString("T"), action, difference.Path, difference.Before ?? "(missing)", difference.After ?? "(missing)" }));
            while (lvwChangeHistory.Items.Count > 1000) lvwChangeHistory.Items.RemoveAt(0);
            RefreshDocument(); erpEditor.SetError(grpFieldValue, ""); stlStatus.Text = action;
        }
        private void RefreshDocument()
        {
            if (Document == null || IsDisposed) return; rendering = true;
            try
            {
                structure = Math.Max(0, Math.Min(structure, Document.Model.StructureCount - 1));
                if (field >= Document.Model.GetStructureAt(structure).fields.Length) field = -1;
                txtResourceName.Text = Document.ResourceName;
                string type = Document.Model.FileType.Trim(); if (!cboFileType.Items.Contains(type)) cboFileType.Items.Add(type); cboFileType.SelectedItem = type;
                cboTargetGame.SelectedIndex = Document.Model.GameVersionIndex + 1;
                prgResourceProperties.SelectedObject = new { FileType = type, Version = Document.Model.FileVersion, Structures = Document.Model.StructureCount, Fields = Document.Model.GetStructures().Sum(s => s.fieldCount), Lists = Document.Model.RegisteredListCount, Path = Document.SourcePath, ReadOnly = Document.IsReadOnly };
                byte[] bytes = Document.GetBytes(); rtbRawData.Text = Hex(bytes, 65536);
            }
            finally { rendering = false; }
            BuildHierarchy(); RefreshFields(); LoadValue(); UpdateState();
        }
        private void BuildHierarchy()
        {
            if (Document == null) return; bool wasRendering = rendering; rendering = true;
            tvwHierarchy.BeginUpdate();
            try
            {
                tvwHierarchy.Nodes.Clear(); string filter = txtHierarchyFilter.Text.Trim();
                var hits = filter.Length == 0 ? null : new HashSet<int>(GffSearch.Find(Document.Model, filter, false).Select(h => h.Structure));
                for (int i = 0; i < Document.Model.StructureCount; i++)
                {
                    if (hits != null && !hits.Contains(i) && !i.ToString().Equals(filter)) continue;
                    var item = Document.Model.GetStructureAt(i);
                    var node = new TreeNode("Structure " + i + (i == 0 ? " (root)" : "") + " / ID " + item.type) { Tag = new Address { Structure = i } };
                    if (item.fieldCount > 0) node.Nodes.Add("Expand to view fields"); tvwHierarchy.Nodes.Add(node);
                    if (i == structure) { tvwHierarchy.SelectedNode = node; PopulateNode(node); node.Expand(); }
                }
                if (tvwHierarchy.Nodes.Count == 0) tvwHierarchy.Nodes.Add("No fields match this filter.");
            }
            finally { tvwHierarchy.EndUpdate(); rendering = wasRendering; }
        }
        private void PopulateNode(TreeNode node)
        {
            var address = node.Tag as Address; if (address == null || node.Nodes.Count != 1 || node.Nodes[0].Tag != null) return;
            node.Nodes.Clear();
            if (address.Field < 0)
            {
                var fields = Document.Model.GetStructureAt(address.Structure).fields;
                for (int i = 0; i < fields.Length; i++)
                {
                    var value = fields[i];
                    var child = new TreeNode((mnuViewFieldIndices.Checked ? i + ": " : "") + value.label + (mnuViewFieldTypes.Checked ? " [" + TypeName(value.Type) + "]" : "")) { Tag = new Address { Structure = address.Structure, Field = i } };
                    if (value.Type == GFFField.GFF_List) child.Nodes.Add("Expand to view list references");
                    if (value.Type == GFFField.GFF_Struct) child.Text += " -> structure " + value.value;
                    node.Nodes.Add(child);
                }
            }
            else
            {
                var list = (GFFList)Document.Model.GetStructureAt(address.Structure).fields[address.Field].value;
                for (int i = 0; i < list.structIndices.Count; i++) node.Nodes.Add(new TreeNode("Entry " + i + " -> structure " + list.structIndices[i]) { Tag = new Address { Structure = address.Structure, Field = address.Field, Entry = i } });
            }
        }
        private void SelectAddress(Address address)
        {
            CommitPending(); listEntry = null;
            if (address.Entry >= 0) { listEntry = address; structure = Convert.ToInt32(((GFFList)Document.Model.GetStructureAt(address.Structure).fields[address.Field].value).structIndices[address.Entry]); field = -1; }
            else { structure = address.Structure; field = address.Field; }
            RefreshFields(); LoadValue();
        }
        private void FollowReference(Address address)
        {
            if (address.Field < 0 || address.Entry >= 0) return;
            var selected = Document.Model.GetStructureAt(address.Structure).fields[address.Field];
            if (selected.Type == GFFField.GFF_Struct) SelectAddress(new Address { Structure = Convert.ToInt32(selected.value) });
        }
        private void RefreshFields()
        {
            if (Document == null || IsDisposed) return; bool wasRendering = rendering; rendering = true;
            try
            {
                var item = Document.Model.GetStructureAt(structure); lvwStructureFields.Items.Clear();
                var saved = Document.GetSavedModel();
                for (int i = 0; i < item.fields.Length; i++)
                {
                    var value = item.fields[i]; bool changed = structure >= saved.StructureCount || i >= saved.GetStructureAt(structure).fields.Length || Fingerprint(value) != Fingerprint(saved.GetStructureAt(structure).fields[i]);
                    var row = new ListViewItem(new[] { value.label, TypeName(value.Type), DisplayValue(value), i.ToString(), changed ? "Modified" : "" }) { Tag = i };
                    if (changed && mnuViewHighlightChanges.Checked) row.BackColor = Color.LightGoldenrodYellow;
                    lvwStructureFields.Items.Add(row); if (i == field) row.Selected = true;
                }
                txtStructurePath.Text = "Structure " + structure; txtStructureID.Text = item.type.ToString(CultureInfo.InvariantCulture);
                prgStructureProperties.SelectedObject = new { Index = structure, ID = item.type, Fields = item.fieldCount, Root = structure == 0 };
            }
            finally { rendering = wasRendering; }
        }
        private static string Fingerprint(GFF_Field value)
        {
            string result = value.label + "|" + value.Type + "|" + GffValues.Format(value, true);
            if (value.Type == GFFField.GFF_CExoLocString) result += String.Join("|", (((GFFExoLocString)value.value).subStringArr ?? new object[0]).Cast<GFFExoLocSubString>().Select(s => s.StringID + ":" + s.value));
            return result;
        }
        private static string DisplayValue(GFF_Field value) { return value.Type == GFFField.GFF_Void ? (((GFFVoid)value.value).bytes ?? new byte[0]).Length + " bytes" : GffValues.Format(value); }
        private static string TypeName(GFFField type) { return type.ToString().Replace("GFF_", ""); }
        private void LoadValue()
        {
            bool wasRendering = rendering; rendering = true;
            try
            {
                var selected = SelectedField; pending = false; strings.Clear(); binary = new byte[0];
                txtFieldLabel.Text = selected == null ? "" : selected.label; cboFieldType.SelectedIndex = selected == null ? -1 : (int)selected.Type;
                txtFieldValue.Text = selected == null ? "" : GffValues.Format(selected); txtStringReference.Text = "-1";
                if (selected != null && selected.Type == GFFField.GFF_CExoLocString)
                { var loc = (GFFExoLocString)selected.value; txtStringReference.Text = loc.StringRef.ToString(); strings = (loc.subStringArr ?? new object[0]).Cast<GFFExoLocSubString>().Select(s => new GffLocalizedText { Id = s.StringID, Text = s.value }).ToList(); }
                if (selected != null && selected.Type == GFFField.GFF_Void) binary = (byte[])(((GFFVoid)selected.value).bytes ?? new byte[0]).Clone();
                prgFieldProperties.SelectedObject = selected == null ? null : new { Structure = structure, Index = field, Label = selected.label, Type = TypeName(selected.Type), Value = DisplayValue(selected) };
                SelectValueTab(); RenderStrings(); RenderBinary();
            }
            finally { rendering = wasRendering; }
            UpdateState();
        }
        private void SetDraftValue(GFFField type)
        {
            bool wasRendering = rendering; rendering = true;
            try
            {
                strings.Clear(); binary = new byte[0]; txtStringReference.Text = "-1";
                txtFieldValue.Text = type == GFFField.GFF_Struct ? "" : GffValues.Format(new GFF_Field(type, "Value", GffValues.CreateDefault(new clsGFF(-1), type)));
                SelectValueTab(); RenderStrings(); RenderBinary();
            }
            finally { rendering = wasRendering; }
        }
        private void SelectValueTab() { tabValueEditor.SelectedTab = cboFieldType.SelectedIndex == 12 ? tpgLocalisedString : cboFieldType.SelectedIndex == 13 ? tpgBinaryValue : tpgScalarValue; }
        private void DraftChanged(object sender, EventArgs e) { if (!rendering && SelectedField != null && Writable) { pending = true; UpdateState(); } }
        private void CommitPending() { if (pending) ApplyValue(); }
        private void ApplyValue()
        {
            RequireField(); if (!Writable) throw new InvalidOperationException("This resource is open read-only.");
            string label = txtFieldLabel.Text, text = txtFieldValue.Text; var type = (GFFField)cboFieldType.SelectedIndex;
            string reference = txtStringReference.Text; var localized = strings.Select(s => new GffLocalizedText { Id = s.Id, Text = s.Text }).ToArray(); byte[] blob = (byte[])binary.Clone();
            Edit("Edit field", g => {
                GffEditing.RenameField(g, structure, field, label); object value;
                var target = g.GetStructureAt(structure).fields[field];
                if (type == GFFField.GFF_CExoLocString)
                { var subs = localized.Select(s => (object)new GFFExoLocSubString { StringID = s.Id, value = s.Text }).ToArray(); value = new GFFExoLocString { StringRef = ParseId(reference), subStringArr = subs, StringCount = subs.Length }; }
                else if (type == GFFField.GFF_Void) value = new GFFVoid { bytes = blob, size = blob.Length };
                // A label-only edit must retain NaN payloads and negative zero, even
                // when their friendly display is indistinguishable from another value.
                else if (type == target.Type && text == GffValues.Format(target)) value = target.value;
                else if (type == GFFField.GFF_Struct && text.Length == 0) value = GffValues.CreateDefault(g, type);
                else value = GffValues.Parse(type, text);
                target.Type = type; target.value = value;
            }, false);
        }
        private void RenderStrings()
        {
            lvwLocalisedStrings.Items.Clear();
            for (int i = 0; i < strings.Count; i++) { var value = strings[i]; lvwLocalisedStrings.Items.Add(new ListViewItem(new[] { value.Id.ToString(), (value.Id / 2).ToString(), (value.Id & 1) == 0 ? "Male / default" : "Female", value.Text }) { Tag = i }); }
        }
        private void EditString(bool add)
        {
            RequireField(); int index = add ? -1 : lvwLocalisedStrings.SelectedItems.Count == 1 ? (int)lvwLocalisedStrings.SelectedItems[0].Tag : -1;
            if (!add && index < 0) throw new InvalidOperationException("Select a localized string first.");
            string idText = add ? RequestText("String ID (language ID times 2, plus gender 0 or 1)", "0") : strings[index].Id.ToString(); if (idText == null) return;
            int id = Int32.Parse(idText, CultureInfo.InvariantCulture); if (id < 0) throw new ArgumentException("A localized string ID cannot be negative.");
            if (add && strings.Any(s => s.Id == id)) throw new InvalidOperationException("A localized string with this ID already exists.");
            string text = RequestMultilineText("Localized text", add ? "" : strings[index].Text); if (text == null) return;
            if (add) strings.Add(new GffLocalizedText { Id = id, Text = text }); else strings[index].Text = text;
            pending = true; RenderStrings(); UpdateState();
        }
        private static string Hex(byte[] bytes, int limit)
        {
            var text = new StringBuilder(); int count = Math.Min(bytes.Length, limit);
            for (int i = 0; i < count; i += 16) { text.Append(i.ToString("X8")).Append("  "); for (int j = i; j < Math.Min(i + 16, count); j++) text.Append(bytes[j].ToString("X2")).Append(' '); text.AppendLine(); }
            if (bytes.Length > limit) text.AppendLine("Preview shows the first " + limit + " of " + bytes.Length + " bytes. Export retains the complete value.");
            return text.ToString();
        }
        private void RenderBinary() { rtbBinaryValue.Text = Hex(binary, 16384); }
        private static int ParseId(string value) { int signed; return Int32.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out signed) ? signed : unchecked((int)UInt32.Parse(value, CultureInfo.InvariantCulture)); }
        private void UpdateState()
        {
            if (Document == null || IsDisposed) return; bool hasField = SelectedField != null;
            stlStructureCount.Text = "Structures: " + Document.Model.StructureCount; stlFieldCount.Text = "Fields: " + Document.Model.GetStructures().Sum(s => s.fieldCount); stlListCount.Text = "Lists: " + Document.Model.RegisteredListCount;
            stlModified.Text = Document.HasChanges || pending ? "Modified" : "Unmodified"; stlAccessMode.Text = Document.IsReadOnly ? "Read-only" : "Editable";
            Text = "Odyssey Desktop - " + Document.ResourceName + (Document.HasChanges || pending ? " *" : "") + (Document.IsReadOnly ? " (read-only)" : "");
            txtFieldLabel.ReadOnly = txtFieldValue.ReadOnly = txtStringReference.ReadOnly = !Writable || !hasField; txtStructureID.ReadOnly = !Writable;
            cboFileType.Enabled = Writable; cboFieldType.Enabled = Writable && hasField; btnApplyValue.Enabled = Writable && hasField && pending; btnRevertValue.Enabled = hasField && pending;
            mnuStructure.Enabled = mnuFields.Enabled = Writable;
            tsbAddField.Enabled = tsbAddStructure.Enabled = tsbAddList.Enabled = tsbAddListEntry.Enabled = tsbDelete.Enabled = Writable;
            mnuFileSave.Enabled = tsbSave.Enabled = CanExecute(DocumentCommand.Save);
            mnuEditUndo.Enabled = tsbUndo.Enabled = CanExecute(DocumentCommand.Undo); mnuEditRedo.Enabled = tsbRedo.Enabled = CanExecute(DocumentCommand.Redo);
            mnuEditCut.Enabled = mnuNodeCut.Enabled = CanExecute(DocumentCommand.Cut); mnuEditPaste.Enabled = mnuNodePaste.Enabled = CanExecute(DocumentCommand.Paste);
            mnuEditDelete.Enabled = CanExecute(DocumentCommand.Delete); mnuSearchReplace.Enabled = Writable;
            foreach (ToolStripItem item in cmsFields.Items) if (!(item is ToolStripSeparator)) item.Enabled = Writable || item == mnuFieldCopyValue || item == mnuFieldProperties;
            foreach (ToolStripItem item in cmsHierarchy.Items) if (!(item is ToolStripSeparator)) item.Enabled = Writable || item == mnuNodeCopy || item == mnuNodeCopyPath || item == mnuNodeExpand || item == mnuNodeCollapse || item == mnuNodeProperties;
            tsbAddString.Enabled = tsbEditString.Enabled = tsbRemoveString.Enabled = Writable && hasField && cboFieldType.SelectedIndex == 12;
            tsbImportBinary.Enabled = tsbClearBinary.Enabled = Writable && hasField && cboFieldType.SelectedIndex == 13;
            tsbExportBinary.Enabled = hasField && cboFieldType.SelectedIndex == 13; mnuFileReload.Enabled = !String.IsNullOrEmpty(Document.SourcePath);
            var handler = CommandsChanged; if (handler != null) handler(this, EventArgs.Empty);
        }
        public bool CanExecute(DocumentCommand command)
        {
            if (Document == null) return false;
            if (command == DocumentCommand.Copy || command == DocumentCommand.SaveAs) return true;
            if (!Writable) return false;
            if (command == DocumentCommand.Save) return pending || Document.HasChanges || String.IsNullOrEmpty(Document.SourcePath);
            if (command == DocumentCommand.Undo) return pending || Document.CanUndo; if (command == DocumentCommand.Redo) return !pending && Document.CanRedo;
            if (command == DocumentCommand.Cut || command == DocumentCommand.Delete) return SelectedField != null || structure != 0;
            return command == DocumentCommand.Paste;
        }
        public bool Execute(DocumentCommand command)
        {
            if (!CanExecute(command)) return false;
            if (command == DocumentCommand.Save || command == DocumentCommand.SaveAs) return Save(command == DocumentCommand.SaveAs);
            CommitPending();
            if (command == DocumentCommand.Undo) Document.Undo(); else if (command == DocumentCommand.Redo) Document.Redo();
            else if (command == DocumentCommand.Copy || command == DocumentCommand.Cut) { Clipboard.SetText(CopySelection()); if (command == DocumentCommand.Cut) DeleteSelection(); }
            else if (command == DocumentCommand.Paste) PasteSelection(Clipboard.GetText()); else if (command == DocumentCommand.Delete) DeleteSelection();
            RefreshDocument(); return true;
        }
        private void AddField(GFFField type)
        { CommitPending(); string label = RequestText("New field label (1 to 16 ASCII characters)", "NewField"); if (label == null) return; int index = Document.Model.GetStructureAt(structure).fieldCount; Edit("Add " + TypeName(type) + " field", g => g.AddFieldToStructure(g.GetStructureAt(structure), label, type, GffValues.CreateDefault(g, type))); field = index; RefreshFields(); LoadValue(); }
        private void AddListEntry()
        {
            CommitPending(); RequireField(); if (SelectedField.Type != GFFField.GFF_List) throw new InvalidOperationException("Select a LIST field to add an entry.");
            string id = RequestText("New list structure ID", "0"); if (id == null) return;
            Edit("Add list entry", g => g.AddListElement((GFFList)g.GetStructureAt(structure).fields[field].value, new GFF_Struct(0, ParseId(id))));
        }
        private void RenameField() { CommitPending(); RequireField(); string label = RequestText("Field label", SelectedField.label); if (label != null) Edit("Rename field", g => GffEditing.RenameField(g, structure, field, label)); }
        private void DuplicateField()
        {
            CommitPending(); RequireField(); string label = RequestText("Duplicate field label (at most 16 characters)", SelectedField.label.Length < 12 ? SelectedField.label + "Copy" : "FieldCopy"); if (label == null) return;
            Edit("Duplicate field", g => { var copy = GffValues.CloneField(g, g, g.GetStructureAt(structure).fields[field]); g.AddFieldToStructure(g.GetStructureAt(structure), label, copy.Type, copy.value); });
        }
        private void DeleteField() { CommitPending(); RequireField(); int old = field; Edit("Delete field", g => GffEditing.RemoveField(g, structure, old)); field = -1; RefreshFields(); LoadValue(); }
        private void MoveField(int direction) { CommitPending(); RequireField(); int from = field, to = from + direction; if (to < 0 || to >= Document.Model.GetStructureAt(structure).fieldCount) return; Edit("Move field", g => GffEditing.MoveField(g, structure, from, to)); field = to; RefreshFields(); LoadValue(); }
        private void DuplicateStructure()
        {
            CommitPending(); int selected = structure; Address entry = listEntry; int copied = -1;
            Edit("Duplicate structure", g => {
                var copy = GffValues.CloneField(g, g, new GFF_Field(GFFField.GFF_Struct, "Copy", selected)); copied = (int)copy.value;
                if (entry != null) { var list = (GFFList)g.GetStructureAt(entry.Structure).fields[entry.Field].value; list.structIndices.Insert(entry.Entry + 1, copied); }
            });
            structure = copied; field = -1; listEntry = null; RefreshDocument();
        }
        private void DeleteStructure()
        {
            CommitPending(); Address entry = listEntry;
            if (entry != null)
            { Edit("Remove list reference", g => ((GFFList)g.GetStructureAt(entry.Structure).fields[entry.Field].value).structIndices.RemoveAt(entry.Entry)); structure = entry.Structure; field = entry.Field; listEntry = null; RefreshDocument(); }
            else { int selected = structure; Edit("Delete unreferenced structure", g => GffEditing.RemoveStructure(g, selected)); structure = 0; field = -1; RefreshDocument(); }
        }
        private void DeleteSelection() { if (SelectedField != null) DeleteField(); else DeleteStructure(); }
        private void MoveStructure(int direction)
        {
            CommitPending(); Address entry = listEntry;
            if (entry != null)
            {
                var current = (GFFList)Document.Model.GetStructureAt(entry.Structure).fields[entry.Field].value; int to = entry.Entry + direction; if (to < 0 || to >= current.structIndices.Count) return;
                Edit("Move list entry", g => { var list = (GFFList)g.GetStructureAt(entry.Structure).fields[entry.Field].value; object value = list.structIndices[entry.Entry]; list.structIndices.RemoveAt(entry.Entry); list.structIndices.Insert(to, value); }); entry.Entry = to;
            }
            else { int from = structure, to = structure + direction; if (from == 0 || to <= 0 || to >= Document.Model.StructureCount) return; Edit("Move structure", g => GffEditing.MoveStructure(g, from, to)); structure = to; RefreshDocument(); }
        }
        private string CopySelection()
        {
            clsGFF copy;
            if (SelectedField != null) copy = GffEditing.CopyField(Document.Model, structure, field);
            else { copy = new clsGFF(Document.Model.GameVersionIndex); var item = GffValues.CloneField(Document.Model, copy, new GFF_Field(GFFField.GFF_Struct, "CopiedStructure", structure)); copy.AddFieldToStructure(copy.RootStructure, item.label, item.Type, item.value); }
            return GffInterchange.ToXml(copy, "GFF");
        }
        private void PasteSelection(string xml)
        {
            CommitPending(); var copied = GffInterchange.FromXml(xml, Document.Model.GameVersionIndex);
            if (copied.RootStructure.fieldCount != 1) throw new InvalidDataException("Paste expects one field copied from the GFF editor.");
            var source = copied.RootStructure.fields[0];
            if (SelectedField != null && SelectedField.Type == GFFField.GFF_List && source.Type == GFFField.GFF_Struct)
            { Edit("Paste list entry", g => { var clone = GffValues.CloneField(copied, g, source); g.AddListReference((GFFList)g.GetStructureAt(structure).fields[field].value, (int)clone.value); }); return; }
            string label = source.label;
            if (Document.Model.GetStructureAt(structure).fields.Any(f => f.label == label)) { label = RequestText("A field with this label exists; choose a new label", "PastedField"); if (label == null) return; }
            Edit("Paste field", g => { var clone = GffValues.CloneField(copied, g, source); g.AddFieldToStructure(g.GetStructureAt(structure), label, clone.Type, clone.value); });
        }
        private void RevertField()
        {
            RequireField(); var saved = Document.GetSavedModel(); string label = SelectedField.label;
            var original = structure < saved.StructureCount ? saved.GetStructureAt(structure).fields.FirstOrDefault(f => f.label == label) : null;
            if (original == null) throw new InvalidOperationException("No saved field with this label exists here. Use Undo to restore a rename or a new field.");
            pending = false; Edit("Revert saved field", g => g.GetStructureAt(structure).fields[field] = GffValues.CloneField(saved, g, original));
        }
        private void EditValue() { RequireField(); mnuViewInspector.Checked = true; if (SelectedField.Type == GFFField.GFF_CExoLocString) lvwLocalisedStrings.Focus(); else txtFieldValue.Focus(); }
        private void ShowInspector(TabPage page) { mnuViewInspector.Checked = true; tabInspector.SelectedTab = page; }
        private void Find(bool prompt, int direction)
        {
            CommitPending(); if (prompt || search.Length == 0) { string value = RequestText("Find label or value (case-insensitive)", search); if (value == null) return; search = value; matchIndex = -1; }
            matches = GffSearch.Find(Document.Model, search, false); lvwFindResults.Items.Clear();
            foreach (var found in matches) lvwFindResults.Items.Add(new ListViewItem(new[] { "Structure " + found.Structure + "/Field " + found.Field, found.Label, TypeName(found.Type), found.Value }) { Tag = found });
            mnuViewDiagnostics.Checked = true; tabDiagnostics.SelectedTab = tpgFindResults;
            if (matches.Count > 0) { matchIndex = (matchIndex + direction + matches.Count) % matches.Count; var item = matches[matchIndex]; SelectAddress(new Address { Structure = item.Structure, Field = item.Field }); }
            stlStatus.Text = matches.Count + " matching fields";
        }
        private void ReplaceText()
        {
            CommitPending(); string from = RequestText("Replace text (case-sensitive; string fields only)", search); if (from == null) return;
            string to = RequestMultilineText("Replacement text", ""); if (to == null) return; int count = 0;
            Edit("Replace string values", g => count = GffSearch.ReplaceText(g, from, to)); stlStatus.Text = "Replaced text in " + count + " values";
        }
        private void GoTo(bool targetStructure)
        {
            string value = RequestText(targetStructure ? "Structure index" : "Field index in current structure", "0"); if (value == null) return;
            int index = Int32.Parse(value, CultureInfo.InvariantCulture);
            if (targetStructure) { Document.Model.GetStructureAt(index); SelectAddress(new Address { Structure = index }); }
            else { if (index < 0 || index >= Document.Model.GetStructureAt(structure).fieldCount) throw new ArgumentOutOfRangeException("value", "That field index does not exist in this structure."); SelectAddress(new Address { Structure = structure, Field = index }); }
        }
        private void ValidateResource()
        {
            CommitPending(); lvwValidation.Items.Clear();
            try { byte[] bytes = Document.Model.ToByteArray(Document.Model.FileType, false); new clsGFF(bytes, Document.Model.GameVersionIndex, false); lvwValidation.Items.Add(new ListViewItem(new[] { "Passed", "GFF_FORMAT", "Resource", "", "All structures, typed values and references serialize and reload. Game-specific field schemas and combat behaviour are not checked." })); }
            catch (Exception error) { lvwValidation.Items.Add(new ListViewItem(new[] { "Error", "GFF_FORMAT", "Resource", "", error.Message })); }
            mnuViewDiagnostics.Checked = true; tabDiagnostics.SelectedTab = tpgValidation;
        }
        private void Compare()
        {
            CommitPending(); if (ofdCompare.ShowDialog(this) != DialogResult.OK) return;
            using (var other = GffDocument.LoadFile(ofdCompare.FileName, Document.Model.GameVersionIndex, true))
            {
                lvwFindResults.Items.Clear();
                foreach (var difference in GffSearch.Compare(Document.Model, other.Model)) lvwFindResults.Items.Add(new ListViewItem(new[] { difference.Path, "Difference", difference.Before ?? "(missing)", "Other: " + (difference.After ?? "(missing)") }));
                stlStatus.Text = lvwFindResults.Items.Count + " differences in headers, ordered structures or typed fields";
                mnuViewDiagnostics.Checked = true; tabDiagnostics.SelectedTab = tpgFindResults;
            }
        }
    }
}
