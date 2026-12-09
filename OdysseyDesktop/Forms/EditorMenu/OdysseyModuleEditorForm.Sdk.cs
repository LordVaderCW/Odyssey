// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Odyssey.Classes.Systems.Diagnostics;
using Odyssey.Classes.Systems.Editor.Archives;
using Odyssey.Classes.Systems.Editor.Modules;
using Odyssey.Classes.Systems.Resources;
using OdysseyDesktop.Services;

namespace OdysseyDesktop.Forms.EditorMenu
{
    public partial class OdysseyModuleEditorForm : IDesktopDocument
    {
        private DesktopSession session;
        private bool rendering;
        public ModuleDocument Document { get; private set; }
        public Func<string, string, string> RequestText { get; set; }
        public Func<string, bool> ConfirmAction { get; set; }
        public Func<DialogResult> ConfirmUnsavedChanges { get; set; }
        public Func<SaveDocumentRequest, bool> RequestSaveAs { get; set; }
        public Action<string, byte[], int, bool, Action<byte[]>> OpenResourceEditor { get; set; }
        public event EventHandler CommandsChanged;
        private bool Writable { get { return Document != null && !Document.Archive.IsReadOnly && buildCancel == null; } }
        private string SelectedResource { get { return lvwResources.Focused && lvwResources.SelectedItems.Count > 0 ? (string)lvwResources.SelectedItems[0].Tag : tvwModule.SelectedNode == null ? null : tvwModule.SelectedNode.Tag as string; } }
        private string ListResource { get { return lvwResources.SelectedItems.Count == 0 ? null : (string)lvwResources.SelectedItems[0].Tag; } }
        private string SelectedArea { get { return lvwAreas.SelectedItems.Count == 0 ? null : (string)lvwAreas.SelectedItems[0].Tag; } }
        private void InitializeSdkForm()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            RequestText = (title, value) => EditorDialogs.Prompt(this, title, value);
            ConfirmAction = message => MessageBox.Show(this, message, "Module editor", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
            ConfirmUnsavedChanges = () => MessageBox.Show(this, "Save changes to " + Document.Archive.Name + "?", "Unsaved module changes", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            RequestSaveAs = request => EditorDialogs.SaveAs(this, session, request);
            OpenResourceEditor = (name, bytes, game, readOnly, save) => {
                var ownerDocument = Document;
                EmbeddedResourceEditor.Open(this, session, name, bytes, game, readOnly, save, resource => { var entry = ownerDocument.Archive.Find(resource) ?? ResolveGameResource(resource); return entry == null ? null : entry.GetBytes(); }, package => {
                    RequireWritable(); if (Document != ownerDocument) throw new InvalidOperationException("The parent module changed; reopen this resource.");
                    var resources = package.Select(item => { CheckResource(item.Key, item.Value); return ArchiveResource.FromFileName(item.Key, item.Value); }).ToArray();
                    Document.Archive.Apply(edit => { foreach (var resource in resources) edit.Put(resource, true); }); RefreshDocument();
                });
            };
            txtModule.ReadOnly = txtModuleResRef.ReadOnly = true; cboModuleFormat.Enabled = false; stpModuleProgress.Visible = false;
            cboTargetGame.Items.Clear(); cboTargetGame.Items.AddRange(new object[] { "Select game", "KotOR I", "KotOR II" });
            cboTargetGame.SelectedIndexChanged += delegate { if (!rendering && Document != null) Run(() => { try { CommitPending(); Document.SelectGame(cboTargetGame.SelectedIndex - 1); LoadTalkTable(); RefreshDocument(); } finally { rendering = true; cboTargetGame.SelectedIndex = Document.GameIndex + 1; rendering = false; } }); };
            Wire(() => { if (PrepareChange()) { string name = RequestText("New module filename (1–16 character name, .mod)", "newmodule.mod"); if (name != null) SetDocument(ModuleDocument.Create(name, session == null ? -1 : session.GameIndex)); } }, tsbNew);
            ofdModule.Filter = "Module archives|*.mod;*.rim;*.erf;*.hak;*.sav|All files|*.*";
            Wire(() => { if (ofdModule.ShowDialog(this) == DialogResult.OK) LoadFile(ofdModule.FileName, false); }, tsbOpen);
            var openFolder = new ToolStripButton("Open Folder"); tlsModule.Items.Insert(tlsModule.Items.IndexOf(tsbOpen) + 1, openFolder);
            Wire(() => { using (var dialog = new FolderBrowserDialog { Description = "Open a flat extracted module folder as an unsaved archive copy" }) if (dialog.ShowDialog(this) == DialogResult.OK) LoadDirectory(dialog.SelectedPath); }, openFolder);
            Wire(() => Save(false), tsbSave); Wire(() => Save(true), tsbSaveAs);
            Wire(() => { CommitPending(); RefreshDocument(); Log("View refreshed from the module buffer. External source files have not been reloaded."); }, tsbRefresh, tsbRefreshExplorer, mnuExplorerRefresh);
            Wire(CreateArea, tsbAddArea, tsbCreateArea, mnuExplorerAddArea); Wire(ImportArea, tsbImportArea);
            Wire(() => EditResource(SelectedArea == null ? null : SelectedArea + ".are", false), tsbEditArea, mnuAreaOpen);
            Wire(RemoveArea, tsbRemoveArea, mnuAreaRemove); Wire(SetEntryArea, tsbSetEntryArea, mnuAreaSetEntry);
            Wire(ImportResources, tsbAddResource, tsbImportResource, mnuExplorerAddResource);
            Wire(() => EditResource(ListResource, false), tsbOpenResource, mnuResourceOpen); Wire(() => EditResource(ListResource, true), mnuResourceOpenReadOnly);
            Wire(() => EditResource(SelectedResource, false), mnuExplorerOpen); Wire(() => EditResource(SelectedResource, true), mnuExplorerOpenReadOnly);
            Wire(() => RemoveResource(ListResource), tsbDeleteResource, mnuResourceRemove); Wire(() => RemoveResource(SelectedResource), tsbRemoveResource, mnuExplorerRemove);
            Wire(() => ReplaceResource(ListResource), tsbReplaceResource, mnuResourceReplace);
            Wire(() => ExtractResource(ListResource), tsbExtractResource, mnuResourceExtract); Wire(() => ExtractResource(SelectedResource), mnuExplorerExtract);
            Wire(RenameResource, mnuExplorerRename); Wire(() => Save(true), tsbExport); tsbExport.Text = "Export Copy";
            Wire(() => tvwModule.ExpandAll(), tsbExpandAll); Wire(() => tvwModule.CollapseAll(), tsbCollapseAll);
            Wire(() => ShowProperties(SelectedResource), mnuExplorerProperties); Wire(() => ShowProperties(ListResource), mnuResourceProperties); Wire(() => ShowProperties(SelectedArea == null ? null : SelectedArea + ".are"), mnuAreaProperties);
            Wire(() => { if (ListResource != null) Clipboard.SetText(ListResource); }, mnuResourceCopyName);
            txtExplorerFilter.TextChanged += delegate { if (!rendering) RefreshResources(); }; txtResourceFilter.TextChanged += delegate { if (!rendering) RefreshResources(); };
            cboResourceType.SelectedIndexChanged += delegate { if (!rendering) RefreshResources(); }; btnClearExplorerFilter.Click += delegate { txtExplorerFilter.Clear(); }; btnClearResourceFilter.Click += delegate { txtResourceFilter.Clear(); cboResourceType.SelectedIndex = 0; };
            tvwModule.NodeMouseClick += delegate(object sender, TreeNodeMouseClickEventArgs e) { if (e.Button == MouseButtons.Right) tvwModule.SelectedNode = e.Node; };
            tvwModule.AfterSelect += delegate { if (!rendering) ShowProperties(SelectedResource); }; tvwModule.NodeMouseDoubleClick += delegate { Run(() => EditResource(SelectedResource, false)); };
            lvwResources.SelectedIndexChanged += delegate { if (!rendering) { ShowProperties(ListResource); UpdateState(); } }; lvwAreas.SelectedIndexChanged += delegate { if (!rendering) UpdateState(); };
            lvwResources.DoubleClick += delegate { Run(() => EditResource(ListResource, false)); }; lvwAreas.DoubleClick += delegate { Run(() => EditResource(SelectedArea == null ? null : SelectedArea + ".are", false)); };
            cmsExplorer.Opening += delegate { UpdateState(); }; cmsResources.Opening += delegate { UpdateState(); }; cmsAreas.Opening += delegate { UpdateState(); };
            InitializeFields(); InitializeBuild(); InitializeModuleLayout();
            FormClosing += delegate(object sender, FormClosingEventArgs e) { try { if (buildCancel != null) { buildCancel.Cancel(); Log("Cancelling preparation. Close again after the operation finishes."); e.Cancel = true; } else if (!PrepareChange()) e.Cancel = true; } catch (Exception error) { Report(error); e.Cancel = true; } };
            Disposed += delegate { if (buildCancel != null) buildCancel.Cancel(); if (talkTable != null) talkTable.Dispose(); CommandsChanged = null; };
            KeyPreview = true; KeyDown += delegate(object sender, KeyEventArgs e) { if (!e.Control) return; if (e.KeyCode == Keys.S) { Run(() => Save(e.Shift)); e.SuppressKeyPress = true; } else if (e.KeyCode == Keys.Z || e.KeyCode == Keys.Y) { Run(() => Execute(e.KeyCode == Keys.Z ? DocumentCommand.Undo : DocumentCommand.Redo)); e.SuppressKeyPress = true; } };
            SetDocument(ModuleDocument.Create("newmodule.mod", -1));
        }
        public void BindSession(DesktopSession value) { session = value ?? throw new ArgumentNullException("value"); if (Document.GameIndex < 0) Document.SelectGame(session.GameIndex); LoadTalkTable(); RefreshDocument(); SetDefaultBuildDirectory(); }
        private void Wire(Action action, params ToolStripItem[] items) { foreach (var item in items) item.Click += delegate { Run(action); }; }
        private void Run(Action action) { try { action(); } catch (Exception error) { Report(error); } finally { if (!IsDisposed) UpdateState(); } }
        private void Report(Exception error) { stlStatus.Text = error.Message; stlStatus.ToolTipText = error.Message; Log("Error: " + error.Message); erpModule.SetError(tabModule, error.Message); }
        private void Log(string message) { rtbOutput.AppendText(message + Environment.NewLine); }
        private void RequireWritable() { if (!Writable) throw new InvalidOperationException("Save As an editable copy before changing this read-only module, and wait for any build to finish."); }
        private void SetDocument(ModuleDocument document) { Document = document; pending.Clear(); validation.Clear(); lastBuild = null; prgSelectedResource.SelectedObject = null; tvwDependencies.Nodes.Clear(); lvwDependencies.Items.Clear(); RefreshValidation(); LoadTalkTable(); RefreshDocument(); SetDefaultBuildDirectory(); }
        public bool LoadFile(string path, bool readOnly, int? gameIndex = null)
        {
            if (buildCancel != null) return false; if (session == null) throw new InvalidOperationException("Bind the SDK session first.");
            try { session.EnsureWritableOutput(path); } catch (IOException) { readOnly = true; } catch (InvalidOperationException) { readOnly = true; }
            var next = ModuleDocument.LoadFile(path, gameIndex ?? (Document == null ? session.GameIndex : Document.GameIndex), readOnly);
            if (!PrepareChange()) return false; SetDocument(next); return true;
        }
        public bool LoadBytes(byte[] bytes, string name, int gameIndex, bool readOnly) { if (buildCancel != null) return false; var next = ModuleDocument.Load(bytes, name, gameIndex, readOnly); if (!PrepareChange()) return false; SetDocument(next); return true; }
        public bool LoadDirectory(string path)
        {
            if (buildCancel != null) return false; var files = Directory.GetFiles(path); if (!files.Any(f => Path.GetFileName(f).Equals("module.ifo", StringComparison.OrdinalIgnoreCase))) throw new InvalidDataException("Choose a flat extracted module folder containing module.ifo.");
            var archive = ArchiveDocument.Create("imported.mod", "MOD"); var resources = new List<ArchiveResource>();
            foreach (string file in files) { if ((File.GetAttributes(file) & FileAttributes.ReparsePoint) != 0) throw new IOException("Do not import a resource through a symbolic link: " + file); try { resources.Add(ArchiveResource.FromFileName(Path.GetFileName(file), File.ReadAllBytes(file))); } catch (ArgumentException) { Log("Skipped non-resource file: " + Path.GetFileName(file)); } }
            archive.Apply(edit => { foreach (var resource in resources) edit.Put(resource, false); }); var next = ModuleDocument.Load(archive.GetBytes(), "imported.mod", Document.GameIndex, false);
            if (!PrepareChange()) return false; SetDocument(next); Log("Opened a folder snapshot. Save As writes a new archive; Build / Directory exports a new folder."); return true;
        }
        private bool PrepareChange() { CommitPending(); if (Document == null || !Document.Archive.HasChanges) return true; var choice = ConfirmUnsavedChanges(); return choice == DialogResult.No || choice == DialogResult.Yes && Save(false); }
        private bool Save(bool saveAs)
        {
            if (buildCancel != null) return false; CommitPending(); var archive = Document.Archive;
            if (saveAs || archive.IsReadOnly || String.IsNullOrEmpty(archive.SourcePath)) return RequestSaveAs(SaveDocumentRequest.ForModule(Document, RefreshDocument));
            if (session == null) throw new InvalidOperationException("Bind the SDK session first."); session.EnsureWritableOutput(archive.SourcePath); string backup = archive.Save(archive.SourcePath, true, true); RefreshDocument(); Log("Saved " + archive.SourcePath + (String.IsNullOrEmpty(backup) ? "" : "; backup: " + backup)); return true;
        }
        public bool CanExecute(DocumentCommand command)
        { if (Document == null || buildCancel != null) return false; switch (command) { case DocumentCommand.Save: case DocumentCommand.SaveAs: return true; case DocumentCommand.Undo: return Writable && (pending.Count > 0 || Document.Archive.CanUndo); case DocumentCommand.Redo: return Writable && pending.Count == 0 && Document.Archive.CanRedo; case DocumentCommand.Copy: return FocusedText() != null && FocusedText().SelectionLength > 0; case DocumentCommand.Cut: return Writable && FocusedText() != null && !FocusedText().ReadOnly && FocusedText().SelectionLength > 0; case DocumentCommand.Paste: return Writable && FocusedText() != null && !FocusedText().ReadOnly; case DocumentCommand.Delete: return Writable && (FocusedText() != null && !FocusedText().ReadOnly || SelectedResource != null); default: return false; } }
        public bool Execute(DocumentCommand command)
        {
            if (!CanExecute(command)) return false; switch (command) { case DocumentCommand.Save: return Save(false); case DocumentCommand.SaveAs: return Save(true); case DocumentCommand.Undo: if (pending.Count > 0) pending.Clear(); else Document.Archive.Undo(); RefreshDocument(); break; case DocumentCommand.Redo: Document.Archive.Redo(); RefreshDocument(); break; case DocumentCommand.Copy: FocusedText().Copy(); break; case DocumentCommand.Cut: FocusedText().Cut(); break; case DocumentCommand.Paste: FocusedText().Paste(); break; case DocumentCommand.Delete: if (FocusedText() != null) FocusedText().SelectedText = ""; else RemoveResource(SelectedResource); break; } return true;
        }
        private TextBoxBase FocusedText() { Control c = ActiveControl; while (c is ContainerControl && ((ContainerControl)c).ActiveControl != null) c = ((ContainerControl)c).ActiveControl; return c as TextBoxBase; }
        private void RefreshDocument()
        {
            if (Document == null) return; rendering = true; try {
                txtModule.Text = Document.Archive.SourcePath ?? Document.Archive.Name; txtModuleResRef.Text = Path.GetFileNameWithoutExtension(Document.Archive.Name); cboTargetGame.SelectedIndex = Document.GameIndex + 1;
                cboModuleFormat.Items.Clear(); cboModuleFormat.Items.Add(Document.Archive.Format); cboModuleFormat.SelectedIndex = 0;
                LoadFields(); string type = Convert.ToString(cboResourceType.SelectedItem); cboResourceType.Items.Clear(); cboResourceType.Items.Add("All types"); cboResourceType.Items.AddRange(Document.Archive.Resources.Select(r => r.Extension).Distinct().OrderBy(s => s).Cast<object>().ToArray()); cboResourceType.SelectedIndex = Math.Max(0, cboResourceType.Items.IndexOf(type));
                RefreshResources(); lvwModuleSummary.Items.Clear(); foreach (var pair in new[] { new[] { "Archive", Document.Archive.Name }, new[] { "Format", Document.Archive.Format }, new[] { "Game", Document.GameIndex < 0 ? "Unspecified" : "K" + (Document.GameIndex + 1) }, new[] { "Resources", Document.Archive.Resources.Count.ToString() }, new[] { "Source access", Document.Archive.IsReadOnly ? "Read-only; Save As to edit" : "Editable buffer" } }) lvwModuleSummary.Items.Add(new ListViewItem(pair));
            } finally { rendering = false; } UpdateState();
        }
        private void RefreshResources()
        {
            if (Document == null) return; string selected = ListResource; var treeSelected = tvwModule.SelectedNode == null ? null : tvwModule.SelectedNode.Tag as string;
            lvwResources.BeginUpdate(); tvwModule.BeginUpdate(); try { lvwResources.Items.Clear(); tvwModule.Nodes.Clear(); var root = tvwModule.Nodes.Add(Document.Archive.Name); var groups = new Dictionary<string, TreeNode>();
                foreach (var resource in Document.Archive.Resources.OrderBy(r => r.Name, StringComparer.OrdinalIgnoreCase)) {
                    if (resource.Name.IndexOf(txtResourceFilter.Text, StringComparison.OrdinalIgnoreCase) >= 0 && (cboResourceType.SelectedIndex <= 0 || resource.Extension == Convert.ToString(cboResourceType.SelectedItem))) { var item = new ListViewItem(new[] { resource.ResRef, resource.Extension.ToUpperInvariant(), resource.Length.ToString("N0") + " bytes", "Module buffer", "" }) { Tag = resource.Name }; lvwResources.Items.Add(item); item.Selected = resource.Name == selected; }
                    if (resource.Name.IndexOf(txtExplorerFilter.Text, StringComparison.OrdinalIgnoreCase) < 0) continue; string category = Category(resource.Extension); TreeNode group; if (!groups.TryGetValue(category, out group)) { group = root.Nodes.Add(category); groups.Add(category, group); } var node = group.Nodes.Add(resource.Name); node.Tag = resource.Name; if (resource.Name == treeSelected) tvwModule.SelectedNode = node;
                } root.Expand();
            } finally { lvwResources.EndUpdate(); tvwModule.EndUpdate(); }
        }
        private static string Category(string extension) { switch (extension) { case "ifo": return "Module information"; case "are": case "git": case "lyt": case "vis": return "Areas"; case "utc": return "Creatures"; case "uti": return "Items"; case "utp": return "Placeables"; case "utd": return "Doors"; case "dlg": return "Dialogues"; case "nss": case "ncs": return "Scripts"; case "utm": return "Merchants"; case "utt": return "Triggers"; case "utw": return "Waypoints"; case "ute": return "Encounters"; case "uts": case "wav": return "Sounds"; default: return "Other resources"; } }
        private void ShowProperties(string name) { prgSelectedResource.SelectedObject = name == null ? null : Document.Archive.Find(name); }
        private void UpdateState()
        {
            if (Document == null) return; bool idle = buildCancel == null, hasInfo = Document.Archive.Find("module.ifo") != null;
            foreach (var item in new ToolStripItem[] { tsbNew, tsbOpen, tsbSave, tsbSaveAs, tsbExport, tsbRefresh, tsbRefreshExplorer, mnuExplorerRefresh, tsbValidate, tsbBuild }) item.Enabled = idle;
            foreach (var item in new ToolStripItem[] { tsbAddArea, tsbCreateArea, tsbImportArea, mnuExplorerAddArea }) item.Enabled = Writable && hasInfo;
            foreach (var item in new ToolStripItem[] { tsbAddResource, tsbImportResource, mnuExplorerAddResource }) item.Enabled = Writable;
            foreach (var item in new ToolStripItem[] { tsbRemoveArea, mnuAreaRemove, tsbSetEntryArea, mnuAreaSetEntry }) item.Enabled = Writable && SelectedArea != null;
            foreach (var item in new ToolStripItem[] { tsbDeleteResource, mnuResourceRemove, tsbReplaceResource, mnuResourceReplace }) item.Enabled = Writable && ListResource != null;
            foreach (var item in new ToolStripItem[] { tsbRemoveResource, mnuExplorerRemove, mnuExplorerRename }) item.Enabled = Writable && SelectedResource != null;
            foreach (var item in new ToolStripItem[] { tsbOpenResource, mnuResourceOpen, mnuResourceOpenReadOnly, tsbExtractResource, mnuResourceExtract, mnuResourceCopyName, mnuResourceProperties }) item.Enabled = idle && ListResource != null;
            foreach (var item in new ToolStripItem[] { mnuExplorerOpen, mnuExplorerOpenReadOnly, mnuExplorerExtract, mnuExplorerProperties }) item.Enabled = idle && SelectedResource != null;
            tsbEditArea.Enabled = mnuAreaOpen.Enabled = mnuAreaProperties.Enabled = idle && SelectedArea != null;
            grpIdentity.Enabled = grpTimeConfiguration.Enabled = grpDescription.Enabled = grpEntryArea.Enabled = grpEntryPosition.Enabled = grpEntryOrientation.Enabled = Writable && hasInfo;
            dgvEvents.Enabled = idle && hasInfo; dgvEvents.ReadOnly = true; tsbAssignEventScript.Enabled = tsbCreateEventScript.Enabled = tsbClearEventScript.Enabled = Writable && hasInfo;
            cboTargetGame.Enabled = idle; btnBuildModule.Enabled = idle; tsbCancelOperation.Enabled = !idle; btnCleanBuild.Enabled = idle && lastBuild != null; tsbTestModule.Enabled = idle && lastBuild != null && lastBuild.Success;
            grpBuildConfiguration.Enabled = grpBuildOptions.Enabled = idle; btnSelectEntryPosition.Enabled = btnResetEntryPosition.Enabled = Writable && hasInfo;
            Text = "Module Editor — " + Document.Archive.Name + ((Document.Archive.HasChanges || pending.Count > 0) ? " *" : "") + (Document.Archive.IsReadOnly ? " (read-only)" : "");
            stlModified.Text = Document.Archive.HasChanges || pending.Count > 0 ? "Modified" : "Saved baseline"; stlAreaCount.Text = lvwAreas.Items.Count + " areas"; stlResourceCount.Text = Document.Archive.Resources.Count + " resources";
            var handler = CommandsChanged; if (handler != null) handler(this, EventArgs.Empty);
        }
        public void ImportResourceBytes(IEnumerable<ArchiveResource> resources) { RequireWritable(); CommitPending(); var input = resources.ToArray(); Document.Archive.Apply(edit => { foreach (var resource in input) edit.Put(resource, false); }); RefreshDocument(); }
        private void ImportResources() { RequireWritable(); ofdResources.Multiselect = true; if (ofdResources.ShowDialog(this) == DialogResult.OK) ImportResourceBytes(ofdResources.FileNames.Select(path => ArchiveResource.FromFileName(Path.GetFileName(path), File.ReadAllBytes(path)))); }
        private void EditResource(string name, bool readOnly)
        {
            if (name == null || buildCancel != null) return; CommitPending(); var resource = Document.Archive.Find(name); if (resource == null) return; bool locked = readOnly || !Writable;
            if (resource.Extension == "are") { using (var area = CreateAreaEditor(resource.ResRef, locked)) area.ShowDialog(this); return; }
            OpenResourceEditor(name, resource.GetBytes(), Document.GameIndex, locked, bytes => { RequireWritable(); CheckResource(name, bytes); Document.Archive.Apply(edit => edit.Put(new ArchiveResource(resource.ResRef, resource.Type, bytes), true)); RefreshDocument(); });
        }
        /// <summary>Opens an independent area buffer whose Save merges changed resources into this module's undoable buffer.</summary>
        public OdysseyAreaEditorForm CreateAreaEditor(string resref, bool readOnly)
        {
            CommitPending(); var area = new OdysseyAreaEditorForm();
            try { area.BindSession(session); area.LoadResources(resref, Document.Archive.Resources, Document.GameIndex, readOnly || !Writable, String.IsNullOrEmpty(Document.Archive.SourcePath) ? Document.Archive.Name : Document.Archive.SourcePath); var parent = Document.Archive;
                area.SaveToContainer = edited => { RequireWritable(); if (Document.Archive != parent) throw new InvalidOperationException("The parent module changed; reopen the area."); edited.SaveToArchive(parent); RefreshDocument(); return true; }; return area;
            } catch { area.Dispose(); throw; }
        }
        private static void CheckResource(string name, byte[] bytes) { var report = ResourceHeaderInspector.Inspect(name, bytes); if (report.Errors.Count > 0) throw new InvalidDataException(name + ": " + report.Errors[0]); }
        private void ReplaceResource(string name) { if (name == null) return; RequireWritable(); ofdResources.Multiselect = false; if (ofdResources.ShowDialog(this) != DialogResult.OK) return; byte[] bytes = File.ReadAllBytes(ofdResources.FileName); CheckResource(name, bytes); CommitPending(); var old = Document.Archive.Find(name); Document.Archive.Apply(edit => edit.Put(new ArchiveResource(old.ResRef, old.Type, bytes), true)); RefreshDocument(); }
        private void RemoveResource(string name) { if (name == null) return; RequireWritable(); if (!ConfirmAction("Remove " + name + " from the module buffer? References may need updating. Undo restores the resource.")) return; CommitPending(); Document.Archive.Apply(edit => edit.Remove(name)); RefreshDocument(); }
        private void RenameResource() { string name = SelectedResource; if (name == null) return; RequireWritable(); var resource = Document.Archive.Find(name); string next = RequestText("New resource name without extension. Script and external references need separate review.", resource.ResRef); if (next == null || next == resource.ResRef) return; CommitPending(); if (resource.Extension == "are" && Document.GetAreaNames().Contains(resource.ResRef, StringComparer.OrdinalIgnoreCase)) Document.RenameArea(resource.ResRef, next); else Document.Archive.Apply(edit => edit.Rename(name, next)); RefreshDocument(); }
        private void ExtractResource(string name) { if (name == null) return; using (var dialog = new SaveFileDialog { FileName = name, Filter = "Resource|*." + Path.GetExtension(name).TrimStart('.'), OverwritePrompt = true }) if (dialog.ShowDialog(this) == DialogResult.OK) { session.EnsureWritableOutput(dialog.FileName); if (String.Equals(Path.GetFullPath(dialog.FileName), Document.Archive.SourcePath, StringComparison.OrdinalIgnoreCase)) throw new IOException("Choose a destination other than the source archive."); ResourceFileWriter.Write(dialog.FileName, Document.Archive.Find(name).GetBytes(), true, true); Log("Extracted " + dialog.FileName); } }
        private void CreateArea() { RequireWritable(); string name = RequestText("New area ResRef (metadata only; add room models/layout before playing)", "newarea"); if (name == null) return; CommitPending(); Document.CreateArea(name, name); RefreshDocument(); Log("Created empty ARE/GIT metadata for " + name + ". It has no playable room geometry yet."); }
        private void ImportArea() { RequireWritable(); ofdArea.Filter = "Area definition (*.are)|*.are"; if (ofdArea.ShowDialog(this) != DialogResult.OK) return; string path = ofdArea.FileName, git = Path.ChangeExtension(path, ".git"); if (!File.Exists(git)) throw new FileNotFoundException("Import requires the matching placement file beside the ARE: " + git); CommitPending(); Document.AddArea(Path.GetFileNameWithoutExtension(path), File.ReadAllBytes(path), File.ReadAllBytes(git)); RefreshDocument(); Log("Imported ARE/GIT. Import the area's layout, visibility and custom room assets through Add Resources as needed."); }
        private void RemoveArea() { if (SelectedArea == null) return; RequireWritable(); string name = SelectedArea; if (!ConfirmAction("Remove " + name + " and its same-name ARE/GIT/LYT/VIS resources? Shared room models remain. Undo restores this change.")) return; CommitPending(); Document.RemoveArea(name); RefreshDocument(); }
        private void SetEntryArea() { if (SelectedArea == null) return; string name = SelectedArea; RequireWritable(); CommitPending(); Document.EditInfo(info => ModuleDocument.SetScalar(info, "Mod_Entry_Area", Odyssey.Classes.Systems.FileFormats.GFFField.GFF_CResRef, name)); RefreshDocument(); }
    }
}
