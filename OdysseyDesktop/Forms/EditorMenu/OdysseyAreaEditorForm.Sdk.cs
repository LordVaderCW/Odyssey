// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Odyssey.Classes.Systems.Editor.Archives;
using Odyssey.Classes.Systems.Editor.Modules;
using Odyssey.Classes.Systems.Resources;
using OdysseyDesktop.Services;

namespace OdysseyDesktop.Forms.EditorMenu
{
    public partial class OdysseyAreaEditorForm : IDesktopDocument
    {
        private DesktopSession session;
        private bool rendering;
        private Selection selection;
        private sealed class Selection { internal string Type, Name; internal AreaObjectKind Kind; internal int Index; }
        public AreaDocument Document { get; private set; }
        public Func<string, string, string> RequestText { get; set; }
        public Func<string, bool> ConfirmAction { get; set; }
        public Func<DialogResult> ConfirmUnsavedChanges { get; set; }
        public Func<string, string> RequestSaveFolder { get; set; }
        public Func<AreaDocument, bool> SaveToContainer { get; set; }
        public Action<string, byte[], int, bool, Action<byte[]>> OpenResourceEditor { get; set; }
        public event EventHandler CommandsChanged;
        private bool Writable { get { return Document != null && !Document.Resources.IsReadOnly; } }
        private void InitializeSdkForm()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            RequestText = (title, value) => EditorDialogs.Prompt(this, title, value);
            ConfirmAction = message => MessageBox.Show(this, message, "Area Editor", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
            ConfirmUnsavedChanges = () => MessageBox.Show(this, "Save changes to " + Document.ResRef + " and its related resources?", "Unsaved area changes", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            RequestSaveFolder = initial => { fbdAreaDirectory.Description = "Save this area resource package into a folder"; fbdAreaDirectory.SelectedPath = initial; return fbdAreaDirectory.ShowDialog(this) == DialogResult.OK ? fbdAreaDirectory.SelectedPath : null; };
            OpenResourceEditor = (name, bytes, game, readOnly, save) => {
                var ownerDocument = Document;
                EmbeddedResourceEditor.Open(this, session, name, bytes, game, readOnly, save, resource => { var entry = ownerDocument.FindResource(resource); return entry == null ? null : entry.GetBytes(); }, package => {
                    RequireWritable(); if (Document != ownerDocument) throw new InvalidOperationException("The parent area changed; reopen this resource.");
                    var resources = package.Select(item => ArchiveResource.FromFileName(item.Key, item.Value)).ToArray();
                    Document.Resources.Apply(edit => { foreach (var resource in resources) edit.Put(resource, true); }); RefreshDocument();
                });
            };
            txtArea.ReadOnly = txtModule.ReadOnly = txtAreaResRef.ReadOnly = txtAreaARE.ReadOnly = txtAreaGIT.ReadOnly = txtAreaLYT.ReadOnly = txtAreaVIS.ReadOnly = txtAreaPTH.ReadOnly = true;
            cboTargetGame.Items.Clear(); cboTargetGame.Items.AddRange(new object[] { "Select game", "KotOR I", "KotOR II" });
            cboTargetGame.SelectedIndexChanged += delegate { if (!rendering && Document != null) Run(() => { try { CommitPending(); Document.SelectGame(cboTargetGame.SelectedIndex - 1); LoadGameReferences(); RefreshDocument(); } finally { rendering = true; cboTargetGame.SelectedIndex = Document.GameIndex + 1; rendering = false; } }); };
            Wire(() => { if (PrepareChange()) { string name = RequestText("New area ResRef (metadata only; room assets must be supplied)", "newarea"); if (name != null) { SaveToContainer = null; SetDocument(AreaDocument.Create(name, session == null ? -1 : session.GameIndex), ""); } } }, tsbNew);
            ofdArea.Filter = "Area definition (*.are)|*.are"; Wire(() => { if (ofdArea.ShowDialog(this) == DialogResult.OK) LoadFile(ofdArea.FileName, false); }, tsbOpen);
            Wire(() => Save(false), tsbSave); Wire(() => Save(true), tsbSaveAs); Wire(() => Execute(DocumentCommand.Undo), tsbUndo); Wire(() => Execute(DocumentCommand.Redo), tsbRedo);
            Wire(() => { CommitPending(); RefreshDocument(); Log("Refreshed the area buffer; source files were not reloaded."); }, tsbRefresh, tsbRefreshExplorer, mnuExplorerRefresh);
            Wire(() => tvwArea.ExpandAll(), tsbExpandAll); Wire(() => tvwArea.CollapseAll(), tsbCollapseAll);
            Wire(ValidateArea, tsbValidate, tsbValidateRooms, tsbValidateScripts, tsbValidatePaths, tsbValidateWalkmeshes);
            txtExplorerFilter.TextChanged += delegate { if (!rendering) Run(RefreshExplorer); }; btnClearExplorerFilter.Click += delegate { txtExplorerFilter.Clear(); };
            tvwArea.NodeMouseClick += delegate(object sender, TreeNodeMouseClickEventArgs e) { if (e.Button == MouseButtons.Right) tvwArea.SelectedNode = e.Node; };
            tvwArea.AfterSelect += delegate { if (!rendering) Run(() => Select(tvwArea.SelectedNode == null ? null : tvwArea.SelectedNode.Tag as Selection)); };
            tvwArea.NodeMouseDoubleClick += delegate { Run(EditSelected); }; Wire(EditSelected, mnuExplorerOpen); Wire(() => { tabProperties.SelectedTab = tpgSelection; }, mnuExplorerProperties);
            Wire(AddSelected, mnuExplorerAdd); Wire(RemoveSelected, mnuExplorerRemove); Wire(() => FrameSelection(false), mnuExplorerLocate);
            Wire(() => rtbOutput.Clear(), tsbClearOutput); Wire(() => { if (sfdOutput.ShowDialog(this) == DialogResult.OK) { session.EnsureWritableOutput(sfdOutput.FileName); ResourceFileWriter.Write(sfdOutput.FileName, new System.Text.UTF8Encoding(false).GetBytes(rtbOutput.Text), true, true); } }, tsbSaveOutput);
            Wire(() => { validation.Clear(); RefreshValidation(); }, tsbClearValidation); foreach (var item in new[] { tsbShowErrors, tsbShowWarnings, tsbShowMessages }) { item.Checked = item.CheckOnClick = true; item.CheckedChanged += delegate { RefreshValidation(); }; }
            InitializeFields(); InitializeObjects(); InitializeRoomsAndPaths(); InitializeViewport(); InitializeAudio(); InitializeAreaLayout();
            KeyPreview = true; KeyDown += delegate(object sender, KeyEventArgs e) { if (e.Control && (e.KeyCode == Keys.S || e.KeyCode == Keys.Z || e.KeyCode == Keys.Y)) { Run(() => { if (e.KeyCode == Keys.S) Save(e.Shift); else Execute(e.KeyCode == Keys.Z ? DocumentCommand.Undo : DocumentCommand.Redo); }); e.SuppressKeyPress = true; } };
            FormClosing += delegate(object sender, FormClosingEventArgs e) { try { if (!PrepareChange()) e.Cancel = true; } catch (Exception error) { Report(error); e.Cancel = true; } };
            Disposed += delegate { DisposeAudio(); if (talkTable != null) talkTable.Dispose(); CommandsChanged = null; };
            SetDocument(AreaDocument.Create("newarea", -1), "");
        }
        public void BindSession(DesktopSession value) { session = value ?? throw new ArgumentNullException("value"); if (Document.GameIndex < 0) Document.SelectGame(session.GameIndex); LoadGameReferences(); RefreshDocument(); }
        /// <summary>Opens a separate related-area buffer whose save merges only its changes into this area's resource package.</summary>
        public OdysseyAreaEditorForm CreateRelatedAreaEditor(string resref, bool readOnly)
        {
            CommitPending(); var parent = Document; var child = new OdysseyAreaEditorForm();
            try { child.BindSession(session); child.LoadResources(resref,parent.Resources.Resources,parent.GameIndex,readOnly || parent.Resources.IsReadOnly,txtModule.Text);
                child.SaveToContainer = edited => { RequireWritable(); if (Document != parent) throw new InvalidOperationException("The containing area changed; reopen its door instance."); edited.SaveToArchive(parent.Resources); RefreshDocument(); return true; }; return child;
            } catch { child.Dispose(); throw; }
        }
        private void RequireWritable() { if (!Writable) throw new InvalidOperationException("Save As a separate area package before editing this read-only source."); }
        private void Wire(Action action, params ToolStripItem[] items) { foreach (var item in items) item.Click += delegate { Run(action); }; }
        private void Run(Action action) { try { action(); } catch (Exception error) { Report(error); } finally { if (!IsDisposed) UpdateState(); } }
        private void Report(Exception error) { stlStatus.Text = error.Message; stlStatus.ToolTipText = error.Message; Log("Error: " + error.Message); erpArea.SetError(tabArea, error.Message); }
        private void Log(string text) { rtbOutput.AppendText(text + Environment.NewLine); }
        private void SetDocument(AreaDocument document, string module)
        { var resolver = new ModuleResourceResolver(module, ResolveGameResource); StopAudio(); Document = document; Document.ResolveResource = resolver.Resolve; selection = null; transformPending = false; geometryFramed = false; pending.Clear(); validation.Clear(); RefreshValidation(); txtModule.Text = module; LoadGameReferences(); RefreshDocument(); }
        private ArchiveResource ResolveGameResource(string name)
        {
            if (session == null || Document.GameIndex < 0 || !session.App.GetGame(Document.GameIndex).IsAvailable) return null;
            byte[] bytes = session.App.Resources.GetGameResource(Document.GameIndex, Path.GetFileNameWithoutExtension(name), Path.GetExtension(name).TrimStart('.')); return bytes == null ? null : ArchiveResource.FromFileName(name, bytes);
        }
        public bool LoadFile(string path, bool readOnly, int? gameIndex = null)
        {
            if (session == null) throw new InvalidOperationException("Bind an SDK session before opening an area."); try { session.EnsureWritableOutput(path); } catch (IOException) { readOnly = true; } catch (InvalidOperationException) { readOnly = true; }
            var next = AreaDocument.LoadFile(path, gameIndex ?? Document.GameIndex, readOnly); if (!PrepareChange()) return false; SaveToContainer = null; SetDocument(next, ""); return true;
        }
        public bool LoadResources(string resref, IEnumerable<ArchiveResource> resources, int gameIndex, bool readOnly, string module)
        { var next = AreaDocument.Load(resref, resources, gameIndex, readOnly); if (!PrepareChange()) return false; SaveToContainer = null; SetDocument(next, module); return true; }
        private bool PrepareChange() { CommitPending(); if (Document == null || !Document.Resources.HasChanges) return true; var choice = ConfirmUnsavedChanges(); return choice == DialogResult.No || choice == DialogResult.Yes && Save(false); }
        private bool Save(bool saveAs)
        {
            CommitPending(); if (!saveAs && SaveToContainer != null && Writable && String.IsNullOrEmpty(Document.SourceDirectory)) { bool saved = SaveToContainer(Document); if (saved) RefreshDocument(); return saved; }
            string folder = Document.SourceDirectory; if (saveAs || !Writable || String.IsNullOrEmpty(folder)) { folder = RequestSaveFolder(folder); if (folder == null) return false; if (Document.Resources.Resources.Any(resource => File.Exists(Path.Combine(folder, resource.Name))) && !ConfirmAction("Write this package's " + Document.Resources.Resources.Count + " resources into:\r\n" + folder + "\r\nExisting resource files will be replaced with backups. Unrelated files remain.")) return false; }
            foreach (var resource in Document.Resources.Resources) session.EnsureWritableOutput(Path.Combine(folder, resource.Name)); var outputs = Document.SaveFolder(folder, true, true); foreach (var output in outputs.Where(item => item.Changed)) Log("Saved " + output.Path + (String.IsNullOrEmpty(output.BackupPath) ? "" : "; backup: " + output.BackupPath)); RefreshDocument(); return true;
        }
        public bool CanExecute(DocumentCommand command)
        { if (Document == null) return false; switch (command) { case DocumentCommand.Save: case DocumentCommand.SaveAs: return session != null; case DocumentCommand.Undo: return Writable && (pending.Count > 0 || transformPending || Document.Resources.CanUndo); case DocumentCommand.Redo: return Writable && pending.Count == 0 && !transformPending && Document.Resources.CanRedo; case DocumentCommand.Copy: return selection != null && selection.Type == "object"; case DocumentCommand.Cut: return Writable && selection != null && selection.Type == "object"; case DocumentCommand.Delete: return Writable && selection != null && (selection.Type == "object" || selection.Type == "room" || selection.Type == "path"); case DocumentCommand.Paste: return Writable && copiedInstance != null; default: return false; } }
        public bool Execute(DocumentCommand command)
        {
            if (!CanExecute(command)) return false; switch (command) { case DocumentCommand.Save: return Save(false); case DocumentCommand.SaveAs: return Save(true); case DocumentCommand.Undo: if (pending.Count > 0 || transformPending) { pending.Clear(); transformPending = false; } else Document.Resources.Undo(); RefreshDocument(); break; case DocumentCommand.Redo: Document.Resources.Redo(); RefreshDocument(); break; case DocumentCommand.Copy: CopyInstance(); break; case DocumentCommand.Cut: CopyInstance(); RemoveSelected(); break; case DocumentCommand.Paste: PasteInstance(); break; case DocumentCommand.Delete: RemoveSelected(); break; } return true;
        }
        private void RefreshDocument()
        {
            if (Document == null) return; rendering = true; try { txtArea.Text = String.IsNullOrEmpty(Document.SourceDirectory) ? Document.ResRef + ".are (resource buffer)" : Path.Combine(Document.SourceDirectory, Document.ResRef + ".are"); txtAreaResRef.Text = Document.ResRef; cboTargetGame.SelectedIndex = Document.GameIndex + 1; LoadFields(); RefreshObjectList(); RefreshRoomsAndPaths(); RefreshExplorer(); LoadSelection(); RefreshGeometry(); } finally { rendering = false; } UpdateState();
        }
        private void RefreshExplorer()
        {
            if (Document == null) return; bool old = rendering; rendering = true; tvwArea.BeginUpdate(); try { tvwArea.Nodes.Clear(); var root = tvwArea.Nodes.Add(Document.ResRef); var info = root.Nodes.Add("Area metadata"); info.Tag = new Selection { Type = "area" }; var rooms = root.Nodes.Add("Rooms"); foreach (string name in RoomNames()) if (Matches(name, txtExplorerFilter.Text)) rooms.Nodes.Add(name).Tag = new Selection { Type = "room", Name = name };
                var instances = AreaInstances.Read(Document.ReadGit()); foreach (AreaObjectKind kind in Enum.GetValues(typeof(AreaObjectKind))) { var group = root.Nodes.Add(kind.ToString()); group.Tag = new Selection { Type = "category", Kind = kind }; foreach (var item in instances.Where(item => item.Kind == kind)) if (Matches(item.Template + " " + item.Tag, txtExplorerFilter.Text)) group.Nodes.Add(kind + " " + item.Index + " — " + (String.IsNullOrEmpty(item.Tag) ? item.Template : item.Tag)).Tag = new Selection { Type = "object", Kind = kind, Index = item.Index }; }
                var paths = root.Nodes.Add("Path points"); using (var graph = Document.ReadPaths()) foreach (var point in graph.Points) paths.Nodes.Add("Point " + point.Index).Tag = new Selection { Type = "path", Index = point.Index }; root.Expand();
            } finally { tvwArea.EndUpdate(); rendering = old; }
        }
        private static bool Matches(string text, string search) { return text.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0; }
        private void Select(Selection next) { if (rendering) return; CommitPending(); selection = next; LoadSelection(); UpdateState(); pnlViewport.Invalidate(); }
        private void UpdateState()
        {
            if (Document == null) return; bool instance = selection != null && selection.Type == "object", room = selection != null && selection.Type == "room", path = selection != null && selection.Type == "path";
            foreach (var item in new ToolStripItem[] { tsbAddObject, tsbCreateInstance, tsbImportInstance, tsbAddRoom, tsbImportLayout, tsbImportVisibility, tsbAssignScript, tsbCreateScript, tsbClearScript, tsbAddPathPoint, tsbImportWalkmesh }) item.Enabled = Writable;
            foreach (var item in new ToolStripItem[] { tsbRemoveObject, tsbDuplicateObject, tsbDeleteInstance, tsbDuplicateInstance, mnuObjectRemove, mnuObjectDuplicate }) item.Enabled = Writable && instance;
            tsbEditInstance.Enabled = mnuObjectEdit.Enabled = tsbLocateInstance.Enabled = mnuObjectLocate.Enabled = mnuObjectOpenTemplate.Enabled = mnuObjectCopyResRef.Enabled = instance;
            tsbRemoveRoom.Enabled = Writable && room; tsbEditRoom.Enabled = tsbLocateRoom.Enabled = room; tsbRemovePathPoint.Enabled = Writable && path; tsbConnectPathPoints.Enabled = tsbDisconnectPathPoints.Enabled = Writable && FieldSelectedPathCount() >= 2;
            tsbUndo.Enabled = CanExecute(DocumentCommand.Undo); tsbRedo.Enabled = CanExecute(DocumentCommand.Redo); btnApplyTransform.Enabled = btnResetTransform.Enabled = Writable && selection != null && (instance || path || room); grpIdentity.Enabled = grpAreaSettings.Enabled = grpLighting.Enabled = Writable;
            tsbSave.Enabled = tsbSaveAs.Enabled = session != null; stpAreaProgress.Visible = false;
            foreach (var combo in new[] { cboAmbientSound, cboMusicDay, cboMusicNight, cboMusicBattle }) combo.Enabled = Writable;
            mnuExplorerAdd.Enabled = Writable; mnuExplorerRemove.Enabled = Writable && (instance || room || path); stlViewportSelection.Text = selection == null ? "No selection" : selection.Type + " " + (selection.Name ?? selection.Index.ToString());
            grpPosition.Enabled = Writable && (instance || path || room); grpOrientation.Enabled = Writable && instance && AreaInstances.SupportsBearing(selection.Kind); nudPositionZ.Enabled = !path; tsbMove.Enabled = Writable && (instance || path); tsbRotate.Enabled = Writable && instance && AreaInstances.SupportsBearing(selection.Kind); mnuViewportMove.Enabled = tsbMove.Enabled; mnuViewportRotate.Enabled = tsbRotate.Enabled;
            btnCheckVisibleRooms.Enabled = btnClearVisibleRooms.Enabled = clbVisibleRooms.Enabled = Writable && room;
            Text = "Area Editor — " + Document.ResRef + ((Document.Resources.HasChanges || pending.Count > 0 || transformPending) ? " *" : "") + (Document.Resources.IsReadOnly ? " (read-only)" : ""); stlModified.Text = Document.Resources.HasChanges || pending.Count > 0 || transformPending ? "Modified" : "Saved baseline"; stlRoomCount.Text = lvwRooms.Items.Count + " rooms"; stlObjectCount.Text = AreaInstances.Read(Document.ReadGit()).Count + " objects"; stlSelectedCount.Text = selection == null ? "No selection" : "1 selected"; var handler = CommandsChanged; if (handler != null) handler(this, EventArgs.Empty);
        }
        private void EditSelected() { if (selection == null) return; if (selection.Type == "object") EditInstance(); else if (selection.Type == "room") EditRoom(); else if (selection.Type == "path") tabProperties.SelectedTab = tpgTransform; else tabArea.SelectedTab = tpgGeneral; }
        private void AddSelected() { if (selection != null && selection.Type == "room") AddRoom(); else if (selection != null && selection.Type == "path") AddPathPoint(); else CreateInstance(); }
        private void RemoveSelected() { if (selection == null) return; if (selection.Type == "object") RemoveInstance(); else if (selection.Type == "room") RemoveRoom(); else if (selection.Type == "path") RemovePathPoint(); }
    }
}
