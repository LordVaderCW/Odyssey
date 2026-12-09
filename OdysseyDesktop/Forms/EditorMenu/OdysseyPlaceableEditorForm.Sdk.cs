// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Odyssey.Classes.Systems.Editor.Placeables;
using Odyssey.Classes.Systems.Editor.GFF;
using Odyssey.Classes.Systems.FileFormats;
using OdysseyDesktop.Services;

namespace OdysseyDesktop.Forms.EditorMenu
{
    public partial class OdysseyPlaceableEditorForm : IContainerDocument
    {
        private DesktopSession session;
        private bool rendering;
        public GffDocument Document { get; private set; }
        public Func<string, byte[]> ResourceResolver { get; set; }
        public Func<string, string, string> RequestText { get; set; }
        public Func<string, bool> ConfirmAction { get; set; }
        public Func<DialogResult> ConfirmUnsavedChanges { get; set; }
        public Func<SaveDocumentRequest, bool> RequestSaveAs { get; set; }
        public Func<SaveDocumentRequest, bool> SaveToContainer { get; set; }
        public Func<GFFExoLocString, GFFExoLocString> RequestLocalizations { get; set; }
        public event EventHandler CommandsChanged;
        private bool Writable => Document != null && !Document.IsReadOnly;
        private int Game => Document == null ? -1 : Document.Model.GameVersionIndex;
        private void InitializeSdkForm()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            RequestText = (title, value) => EditorDialogs.Prompt(this, title, value);
            ConfirmAction = text => MessageBox.Show(this, text, "Placeable Editor", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
            ConfirmUnsavedChanges = () => MessageBox.Show(this, "Save changes to " + Document.ResourceName + "?", "Placeable Editor", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            RequestSaveAs = request => EditorDialogs.SaveAs(this, session, request);
            RequestLocalizations = value => EditorDialogs.LocalizedStrings(this, value);
            cboTargetGame.Items.Clear(); cboTargetGame.Items.AddRange(new object[] { "Unspecified", "KOTOR I", "KOTOR II" });
            cboTargetGame.SelectedIndexChanged += delegate { if (!rendering && Document != null) Run(() => { CommitPending(); Document.SelectGame(cboTargetGame.SelectedIndex - 1); LoadReferences(); RefreshDocument(); }); };
            Wire(NewResource, tsbNew); Wire(() => OpenFile(false), tsbOpen); Wire(() => OpenFile(true), tsbImport);
            Wire(() => Save(false), tsbSave); Wire(() => Save(true), tsbSaveAs); Wire(Export, tsbExport);
            Wire(() => Execute(DocumentCommand.Undo), tsbUndo); Wire(() => Execute(DocumentCommand.Redo), tsbRedo);
            Wire(ValidateResource, tsbValidate); Wire(OpenModelPreview, tsbPreview);
            btnRefreshPreview.Click += delegate { Run(() => { CommitPending(); LoadReferences(); RefreshDocument(); RefreshPreview(); }); };
            InitializeFields(); InitializeInventoryAndScripts(); InitializePreview();
            FormClosing += delegate(object sender, FormClosingEventArgs e) { try { if (!PrepareChange()) e.Cancel = true; } catch (Exception ex) { Report(ex); e.Cancel = true; } };
            Disposed += delegate { Document?.Dispose(); references?.Dispose(); talkTable?.Dispose(); thumbnail?.Dispose(); CommandsChanged = null; };
            KeyPreview = true; KeyDown += delegate(object sender, KeyEventArgs e) { if (e.Control && e.KeyCode == Keys.S) { Run(() => Save(e.Shift)); e.Handled = e.SuppressKeyPress = true; } else if (e.Control && (e.KeyCode == Keys.Z || e.KeyCode == Keys.Y) && !(FocusedControl() is TextBoxBase)) { Run(() => Execute(e.KeyCode == Keys.Z ? DocumentCommand.Undo : DocumentCommand.Redo)); e.Handled = e.SuppressKeyPress = true; } };
            SetDocument(PlaceableEditing.Create("newplaceable.utp", -1));
        }
        private void Wire(Action action, params ToolStripItem[] placeables) { foreach (var placeable in placeables) placeable.Click += delegate { Run(action); }; }
        private void Run(Action action) { try { action(); } catch (Exception error) { Report(error); } finally { if (!IsDisposed) UpdateState(); } }
        private void Report(Exception error) { stlStatus.Text = error.Message; stlStatus.ToolTipText = error.Message; rtbOutput.AppendText("Error: " + error.Message + Environment.NewLine); }
        private void RequireWritable() { if (!Writable) throw new InvalidOperationException("This placeable is read-only. Save and open a separate working copy first."); }
        public void BindSession(DesktopSession value) { CommitPending(); session = value ?? throw new ArgumentNullException(nameof(value)); if (Document != null) Document.SelectGame(session.GameIndex); LoadReferences(); RefreshDocument(); }
        private void SetDocument(GffDocument value)
        { PlaceableEditing.RequirePlaceable(value.Model); Document?.Dispose(); Document = value; Document.Changed += delegate { InvalidateDiagnostics(); }; pending.Clear(); inventoryDirty = false; inventoryIndex = -1; lvwHistory.Items.Clear(); lvwValidation.Items.Clear(); lvwDependencies.Items.Clear(); ClearPreview(); LoadReferences(); RefreshDocument(); stlStatus.Text = "Loaded placeable; edit a working copy or inspect its references."; }
        private void InvalidateDiagnostics() { if (lvwValidation.Items.Count > 0 || lvwDependencies.Items.Count > 0) { lvwValidation.Items.Clear(); lvwDependencies.Items.Clear(); lvwValidation.Items.Add(new ListViewItem(new[] { "Info","CHANGED","Placeable","The resource or target game changed. Validate again to check this version." })); } }
        private bool PrepareChange() { if (Document == null || (!Document.HasChanges && pending.Count == 0 && !inventoryDirty)) return true; var result = ConfirmUnsavedChanges(); return result == DialogResult.No || result == DialogResult.Yes && Save(false); }
        private void NewResource() { if (!PrepareChange()) return; ResourceResolver = null; SaveToContainer = null; SetDocument(PlaceableEditing.Create("newplaceable.utp", session == null ? -1 : session.GameIndex)); }
        public bool LoadResource(byte[] bytes, string name, int game, bool readOnly)
        { var value = GffDocument.Load(bytes, name, game, readOnly); try { PlaceableEditing.RequirePlaceable(value.Model); if (!PrepareChange()) { value.Dispose(); return false; } } catch { value.Dispose(); throw; } SetDocument(value); return true; }
        public bool LoadFile(string path, bool readOnly, int game)
        { if (session != null) try { session.EnsureWritableOutput(path); } catch (InvalidOperationException) { readOnly = true; } catch (IOException) { readOnly = true; } var value = GffDocument.LoadFile(path, game, readOnly); try { PlaceableEditing.RequirePlaceable(value.Model); if (!PrepareChange()) { value.Dispose(); return false; } } catch { value.Dispose(); throw; } ResourceResolver = null; SaveToContainer = null; SetDocument(value); return true; }
        public bool LoadFile(string path, bool readOnly) { return LoadFile(path, readOnly, session == null ? -1 : session.GameIndex); }
        private void OpenFile(bool interchange) { ofdPlaceable.Filter = interchange ? "Placeable interchange (*.xml;*.json)|*.xml;*.json|Placeable (*.utp)|*.utp" : "Placeable template (*.utp)|*.utp"; if (ofdPlaceable.ShowDialog(this) == DialogResult.OK) LoadFile(ofdPlaceable.FileName, false); }
        public bool Save(bool saveAs)
        {
            CommitPending(); var request = SaveDocumentRequest.ForGff(Document, RefreshDocument);
            if (!saveAs && SaveToContainer != null && String.IsNullOrEmpty(Document.SourcePath) && Writable) return SaveToContainer(request);
            if (saveAs || String.IsNullOrEmpty(Document.SourcePath) || Document.IsReadOnly) return RequestSaveAs(request);
            Guard(Document.SourcePath); Document.SaveWithBackup(Document.SourcePath, true, true); RefreshDocument(); return true;
        }
        private void Guard(string path) { if (session == null) throw new InvalidOperationException("Bind an SDK desktop session before writing files."); session.EnsureWritableOutput(path); }
        private void Export() { CommitPending(); sfdPlaceable.Filter = "SDK GFF XML (*.xml)|*.xml|SDK GFF JSON (*.json)|*.json|Field report (*.txt)|*.txt"; sfdPlaceable.FileName = Path.GetFileNameWithoutExtension(Document.ResourceName) + ".xml"; if (sfdPlaceable.ShowDialog(this) != DialogResult.OK) return; Guard(sfdPlaceable.FileName); Document.Export(sfdPlaceable.FileName, true); stlStatus.Text = "Exported " + sfdPlaceable.FileName; }
        private void Edit(string description, Action<clsGFF> action)
        { RequireWritable(); CommitPending(); Document.Apply(action); lvwHistory.Items.Add(new ListViewItem(new[] { DateTime.Now.ToString("HH:mm:ss"), description, "Previous state retained in Undo", "Committed" })); RefreshDocument(); }
        private void RefreshDocument()
        {
            if (Document == null || IsDisposed) return; rendering = true;
            try { cboTargetGame.SelectedIndex = Game + 1; lblResource.Text = Document.ResourceName + (Document.IsReadOnly ? " — read-only" : ""); LoadFields(); LoadInventoryAndScripts(); RefreshOverview(); }
            finally { rendering = false; } UpdateState();
        }
        private void UpdateState()
        {
            if (Document == null) return; bool changed = Document.HasChanges || (pending.Count > 0 || inventoryDirty); Text = "Placeable Editor — " + Document.ResourceName + (changed ? " *" : ""); stlModified.Text = changed ? "Modified" : "Saved";
            tsbSave.Enabled = Writable; tsbUndo.Enabled = Writable && (Document.CanUndo || (pending.Count > 0 || inventoryDirty)); tsbRedo.Enabled = Writable && Document.CanRedo;
            foreach (var field in fields) field.Control.Enabled = Writable;
            txtName.ReadOnly = rtbDescription.ReadOnly = rtbComments.ReadOnly = txtDescriptionStringRef.ReadOnly = !Writable;
            btnLocalisedName.Enabled = btnLocalisedDescription.Enabled = Writable;
            btnBrowseConversation.Enabled = btnBrowseKey.Enabled = Writable;
            foreach (ToolStripItem item in new ToolStripItem[] { tsbAddItem,tsbRemoveItem,tsbDuplicateItem,tsbMoveItemUp,tsbMoveItemDown,tsbClearInventory,mnuInventoryAdd,mnuInventoryRemove,mnuInventoryDuplicate,mnuInventoryMoveUp,mnuInventoryMoveDown,tsbAssignScript,tsbCreateScript,tsbClearScript,mnuScriptAssign,mnuScriptCreate,mnuScriptClear }) item.Enabled = Writable;
            pnlInventoryEditor.Enabled = inventoryIndex >= 0; txtItemResRef.ReadOnly = !Writable; chkItemDroppable.Enabled = btnBrowseItem.Enabled = Writable; btnApplyInventoryItem.Enabled = Writable && inventoryDirty; dgvScripts.ReadOnly = !Writable;
            CommandsChanged?.Invoke(this, EventArgs.Empty);
        }
        private bool DialogueGraphFieldExists(string name) => Odyssey.Classes.Systems.Editor.Dialogue.DialogueGraph.Field(Document.Model,0,name) != null;
        private Control FocusedControl() { Control control = ActiveControl; while (control is ContainerControl && ((ContainerControl)control).ActiveControl != null) control = ((ContainerControl)control).ActiveControl; return control; }
        public bool CanExecute(DocumentCommand command) { if (Document == null) return false; if (command == DocumentCommand.SaveAs) return true; if (command == DocumentCommand.Save) return Writable; if (command == DocumentCommand.Undo) return Writable && (Document.CanUndo || (pending.Count > 0 || inventoryDirty)); if (command == DocumentCommand.Redo) return Writable && Document.CanRedo; return FocusedControl() is TextBoxBase && (command == DocumentCommand.Copy || Writable); }
        public bool Execute(DocumentCommand command)
        { if (!CanExecute(command)) return false; if (command == DocumentCommand.Save || command == DocumentCommand.SaveAs) return Save(command == DocumentCommand.SaveAs); if (command == DocumentCommand.Undo || command == DocumentCommand.Redo) { CommitPending(); if (command == DocumentCommand.Undo) Document.Undo(); else Document.Redo(); RefreshDocument(); return true; } var text = FocusedControl() as TextBoxBase; if (text == null) return false; if (command == DocumentCommand.Copy) text.Copy(); else if (command == DocumentCommand.Cut) text.Cut(); else if (command == DocumentCommand.Paste) text.Paste(); else if (command == DocumentCommand.Delete) text.SelectedText = ""; return true; }
    }
}
