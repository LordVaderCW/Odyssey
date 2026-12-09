// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Odyssey.Classes.Systems.Editor.Creatures;
using Odyssey.Classes.Systems.Editor.GFF;
using Odyssey.Classes.Systems.FileFormats;
using OdysseyDesktop.Services;

namespace OdysseyDesktop.Forms.EditorMenu
{
    public partial class OdysseyCreatureEditorForm : IContainerDocument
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
            ConfirmAction = text => MessageBox.Show(this, text, "Creature Editor", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
            ConfirmUnsavedChanges = () => MessageBox.Show(this, "Save changes to " + Document.ResourceName + "?", "Creature Editor", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            RequestSaveAs = request => EditorDialogs.SaveAs(this, session, request);
            RequestLocalizations = value => EditorDialogs.LocalizedStrings(this, value);
            cboTargetGame.Items.Clear(); cboTargetGame.Items.AddRange(new object[] { "Unspecified", "KOTOR I", "KOTOR II" });
            cboTargetGame.SelectedIndexChanged += delegate { if (!rendering && Document != null) Run(() => { CommitPending(); Document.SelectGame(cboTargetGame.SelectedIndex - 1); LoadReferences(); RefreshDocument(); }); };
            Wire(NewResource, tsbNew); Wire(() => OpenFile(false), tsbOpen); Wire(() => OpenFile(true), tsbImport);
            Wire(() => Save(false), tsbSave); Wire(() => Save(true), tsbSaveAs); Wire(Export, tsbExport);
            Wire(() => Execute(DocumentCommand.Undo), tsbUndo); Wire(() => Execute(DocumentCommand.Redo), tsbRedo);
            Wire(ValidateResource, tsbValidate); Wire(OpenModelPreview, tsbPreview);
            btnRefreshPreview.Click += delegate { Run(() => { CommitPending(); LoadReferences(); RefreshDocument(); RefreshPreview(); }); };
            InitializeFields(); InitializeLists(); InitializePreview();
            FormClosing += delegate(object sender, FormClosingEventArgs e) { try { if (!PrepareChange()) e.Cancel = true; } catch (Exception ex) { Report(ex); e.Cancel = true; } };
            Disposed += delegate { Document?.Dispose(); references?.Dispose(); talkTable?.Dispose(); picPortrait.Image?.Dispose(); CommandsChanged = null; };
            KeyPreview = true; KeyDown += delegate(object sender, KeyEventArgs e) { if (e.Control && e.KeyCode == Keys.S) { Run(() => Save(e.Shift)); e.Handled = e.SuppressKeyPress = true; } else if (e.Control && (e.KeyCode == Keys.Z || e.KeyCode == Keys.Y) && !(FocusedControl() is TextBoxBase)) { Run(() => Execute(e.KeyCode == Keys.Z ? DocumentCommand.Undo : DocumentCommand.Redo)); e.Handled = e.SuppressKeyPress = true; } };
            SetDocument(CreatureEditing.Create("newcreature.utc", -1));
        }
        private void Wire(Action action, params ToolStripItem[] items) { foreach (var item in items) item.Click += delegate { Run(action); }; }
        private void Run(Action action) { try { action(); } catch (Exception error) { Report(error); } finally { if (!IsDisposed) UpdateState(); } }
        private void Report(Exception error) { stlStatus.Text = error.Message; stlStatus.ToolTipText = error.Message; rtbOutput.AppendText("Error: " + error.Message + Environment.NewLine); }
        private void RequireWritable() { if (!Writable) throw new InvalidOperationException("This creature is read-only. Save and open a separate working copy first."); }
        public void BindSession(DesktopSession value) { CommitPending(); session = value ?? throw new ArgumentNullException(nameof(value)); if (Document != null) Document.SelectGame(session.GameIndex); LoadReferences(); RefreshDocument(); }
        private void SetDocument(GffDocument value)
        { CreatureEditing.RequireCreature(value.Model); Document?.Dispose(); Document = value; Document.Changed += delegate { InvalidateDiagnostics(); }; pending.Clear(); lvwHistory.Items.Clear(); lvwValidation.Items.Clear(); lvwDependencies.Items.Clear(); previewTriangles.Clear(); LoadReferences(); RefreshDocument(); stlStatus.Text = "Loaded creature; edit a working copy or inspect its references."; }
        private void InvalidateDiagnostics() { if (lvwValidation.Items.Count > 0 || lvwDependencies.Items.Count > 0) { lvwValidation.Items.Clear(); lvwDependencies.Items.Clear(); lvwValidation.Items.Add(new ListViewItem(new[] { "Info","CHANGED","Creature","The resource or target game changed. Validate again to check this version." })); } }
        private bool PrepareChange() { if (Document == null || (!Document.HasChanges && pending.Count == 0)) return true; var result = ConfirmUnsavedChanges(); return result == DialogResult.No || result == DialogResult.Yes && Save(false); }
        private void NewResource() { if (!PrepareChange()) return; ResourceResolver = null; SaveToContainer = null; SetDocument(CreatureEditing.Create("newcreature.utc", session == null ? -1 : session.GameIndex)); }
        public bool LoadResource(byte[] bytes, string name, int game, bool readOnly)
        { var value = GffDocument.Load(bytes, name, game, readOnly); try { CreatureEditing.RequireCreature(value.Model); if (!PrepareChange()) { value.Dispose(); return false; } } catch { value.Dispose(); throw; } SetDocument(value); return true; }
        public bool LoadFile(string path, bool readOnly, int game)
        { if (session != null) try { session.EnsureWritableOutput(path); } catch (InvalidOperationException) { readOnly = true; } catch (IOException) { readOnly = true; } var value = GffDocument.LoadFile(path, game, readOnly); try { CreatureEditing.RequireCreature(value.Model); if (!PrepareChange()) { value.Dispose(); return false; } } catch { value.Dispose(); throw; } ResourceResolver = null; SaveToContainer = null; SetDocument(value); return true; }
        public bool LoadFile(string path, bool readOnly) { return LoadFile(path, readOnly, session == null ? -1 : session.GameIndex); }
        private void OpenFile(bool interchange) { ofdCreature.Filter = interchange ? "Creature interchange (*.xml;*.json)|*.xml;*.json|Creature (*.utc)|*.utc" : "Creature template (*.utc)|*.utc"; if (ofdCreature.ShowDialog(this) == DialogResult.OK) LoadFile(ofdCreature.FileName, false); }
        public bool Save(bool saveAs)
        {
            CommitPending(); var request = SaveDocumentRequest.ForGff(Document, RefreshDocument);
            if (!saveAs && SaveToContainer != null && String.IsNullOrEmpty(Document.SourcePath) && Writable) return SaveToContainer(request);
            if (saveAs || String.IsNullOrEmpty(Document.SourcePath) || Document.IsReadOnly) return RequestSaveAs(request);
            Guard(Document.SourcePath); Document.SaveWithBackup(Document.SourcePath, true, true); RefreshDocument(); return true;
        }
        private void Guard(string path) { if (session == null) throw new InvalidOperationException("Bind an SDK desktop session before writing files."); session.EnsureWritableOutput(path); }
        private void Export() { CommitPending(); sfdCreature.Filter = "SDK GFF XML (*.xml)|*.xml|SDK GFF JSON (*.json)|*.json|Field report (*.txt)|*.txt"; sfdCreature.FileName = Path.GetFileNameWithoutExtension(Document.ResourceName) + ".xml"; if (sfdCreature.ShowDialog(this) != DialogResult.OK) return; Guard(sfdCreature.FileName); Document.Export(sfdCreature.FileName, true); stlStatus.Text = "Exported " + sfdCreature.FileName; }
        private void Edit(string description, Action<clsGFF> action)
        { RequireWritable(); CommitPending(); Document.Apply(action); lvwHistory.Items.Add(new ListViewItem(new[] { DateTime.Now.ToString("HH:mm:ss"), description, "Previous state retained in Undo", "Committed" })); RefreshDocument(); }
        private void RefreshDocument()
        {
            if (Document == null || IsDisposed) return; rendering = true;
            try { cboTargetGame.SelectedIndex = Game + 1; lblResource.Text = Document.ResourceName + (Document.IsReadOnly ? " — read-only" : ""); LoadFields(); LoadLists(); RefreshOverview(); }
            finally { rendering = false; } UpdateState();
        }
        private void UpdateState()
        {
            if (Document == null) return; bool changed = Document.HasChanges || pending.Count > 0; Text = "Creature Editor — " + Document.ResourceName + (changed ? " *" : ""); stlModified.Text = changed ? "Modified" : "Saved";
            tsbSave.Enabled = Writable; tsbUndo.Enabled = Writable && (Document.CanUndo || pending.Count > 0); tsbRedo.Enabled = Writable && Document.CanRedo;
            foreach (var field in fields) field.Control.Enabled = Writable; txtFirstName.ReadOnly = txtLastName.ReadOnly = rtbDescription.ReadOnly = rtbComments.ReadOnly = !Writable; btnFirstName.Enabled = btnLastName.Enabled = Writable;
            chkNotReorienting.Enabled = Writable && (Game == 1 || DialogueGraphFieldExists("NotReorienting"));
            foreach (ToolStripItem item in new ToolStripItem[] { tsbAddClass, tsbRemoveClass, tsbMoveClassUp, tsbMoveClassDown, tsbResetSkills, tsbAddInventoryItem, tsbRemoveInventoryItem, tsbDuplicateInventoryItem, tsbClearInventory, tsbEquipItem, tsbUnequipItem, tsbClearEquipment, tsbBrowseScript, tsbClearScript }) item.Enabled = Writable;
            btnResetAttributes.Enabled = btnAddFeat.Enabled = btnRemoveFeat.Enabled = btnAddPower.Enabled = btnRemovePower.Enabled = Writable; dgvSkills.ReadOnly = dgvScripts.ReadOnly = !Writable;
            CommandsChanged?.Invoke(this, EventArgs.Empty);
        }
        private bool DialogueGraphFieldExists(string name) => Odyssey.Classes.Systems.Editor.Dialogue.DialogueGraph.Field(Document.Model,0,name) != null;
        private Control FocusedControl() { Control control = ActiveControl; while (control is ContainerControl && ((ContainerControl)control).ActiveControl != null) control = ((ContainerControl)control).ActiveControl; return control; }
        public bool CanExecute(DocumentCommand command) { if (Document == null) return false; if (command == DocumentCommand.SaveAs) return true; if (command == DocumentCommand.Save) return Writable; if (command == DocumentCommand.Undo) return Writable && (Document.CanUndo || pending.Count > 0); if (command == DocumentCommand.Redo) return Writable && Document.CanRedo; return FocusedControl() is TextBoxBase && (command == DocumentCommand.Copy || Writable); }
        public bool Execute(DocumentCommand command)
        { if (!CanExecute(command)) return false; if (command == DocumentCommand.Save || command == DocumentCommand.SaveAs) return Save(command == DocumentCommand.SaveAs); if (command == DocumentCommand.Undo || command == DocumentCommand.Redo) { CommitPending(); if (command == DocumentCommand.Undo) Document.Undo(); else Document.Redo(); RefreshDocument(); return true; } var text = FocusedControl() as TextBoxBase; if (text == null) return false; if (command == DocumentCommand.Copy) text.Copy(); else if (command == DocumentCommand.Cut) text.Cut(); else if (command == DocumentCommand.Paste) text.Paste(); else if (command == DocumentCommand.Delete) text.SelectedText = ""; return true; }
    }
}
