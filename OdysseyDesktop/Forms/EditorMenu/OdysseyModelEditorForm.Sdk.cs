// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Odyssey.Classes.Systems.Editor.Models;
using Odyssey.Classes.Systems.ModelSystem;
using Odyssey.Classes.Systems.ModelSystem.Binary;
using Odyssey.Classes.Systems.ModelSystem.Geometry;
using Odyssey.Classes.Systems.ModelSystem.Preview;
using Odyssey.Classes.Systems.Resources;
using OdysseyDesktop.Services;

namespace OdysseyDesktop.Forms.EditorMenu
{
    public partial class OdysseyModelEditorForm : IDesktopDocument, IContainerDocument
    {
        private DesktopSession session;
        private bool rendering;
        private ModelDocument model;
        private ModelPreviewController preview;
        private byte[] binaryMdl, binaryMdx;
        private string resourceName = "newmodel.ascii", sourcePath = "", clipboard;
        private int gameIndex = -1, selectedNode = -1;
        private readonly HashSet<int> hiddenNodes = new HashSet<int>();
        private CancellationTokenSource conversionCancel;
        public ModelSourceDocument Document { get; private set; }
        public ModelConversionProfile ConversionProfile { get; private set; }
        public Task CurrentOperation { get; private set; }
        public Func<string, string, string> RequestText { get; set; }
        public Func<string, string, string> RequestSource { get; set; }
        public Func<string, bool> ConfirmAction { get; set; }
        public Func<DialogResult> ConfirmUnsavedChanges { get; set; }
        public Func<SaveDocumentRequest, bool> RequestSaveAs { get; set; }
        public Func<SaveDocumentRequest, bool> SaveToContainer { get; set; }
        public Func<string, byte[]> ResourceResolver { get; set; }
        public Func<string> ReadClipboardText { get; set; }
        public Action<string> WriteClipboardText { get; set; }
        public event EventHandler CommandsChanged;
        private bool Busy { get { return conversionCancel != null; } }
        private bool Writable { get { return Document != null && !Document.IsReadOnly && !Busy; } }
        private void InitializeSdkForm()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            RequestText = (title, value) => EditorDialogs.Prompt(this, title, value); RequestSource = SourceDialog;
            ConfirmAction = text => MessageBox.Show(this, text, "Model Editor", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
            ConfirmUnsavedChanges = () => MessageBox.Show(this, "Save the edited model source?", "Unsaved model", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            RequestSaveAs = request => EditorDialogs.SaveAs(this, session, request); ReadClipboardText = () => Clipboard.ContainsText() ? Clipboard.GetText() : null; WriteClipboardText = value => Clipboard.SetText(value);
            ConversionProfile = new ModelConversionProfile();
            Wire(NewDocument, tsbNew, mnuFileNew); ofdModel.Filter = "Model source or binary (*.mdl;*.ascii)|*.mdl;*.ascii";
            Wire(() => { if (ofdModel.ShowDialog(this) == DialogResult.OK) LoadFile(ofdModel.FileName, false); }, tsbOpen, mnuFileOpen, mnuFileImport);
            Wire(() => Save(false), tsbSave, mnuFileSave); Wire(() => Save(true), tsbSaveAs, mnuFileSaveAs); Wire(Close, mnuFileClose);
            Wire(() => Execute(DocumentCommand.Undo), tsbUndo, mnuEditUndo); Wire(() => Execute(DocumentCommand.Redo), tsbRedo, mnuEditRedo);
            Wire(() => Execute(DocumentCommand.Copy), mnuEditCopy); Wire(() => Execute(DocumentCommand.Cut), mnuEditCut); Wire(() => Execute(DocumentCommand.Paste), mnuEditPaste); Wire(() => Execute(DocumentCommand.Delete), mnuEditDelete, mnuModelRemoveNode, mnuContextDelete);
            Wire(ExportModel, tsbExport, mnuFileExport); Wire(ValidateModel, tsbValidate, tsbRunValidation, mnuToolsValidate); Wire(Dependencies, mnuToolsDependencies); Wire(Statistics, mnuToolsStatistics);
            Wire(() => { lvwValidation.Items.Clear(); }, tsbClearValidation); Wire(ExportReport, tsbExportValidation, mnuToolsExportReport); Wire(() => rtbOutput.Clear(), tsbClearOutput); Wire(() => { if (sfdOutput.ShowDialog(this) == DialogResult.OK) WriteText(sfdOutput.FileName, rtbOutput.Text); }, tsbSaveOutput);
            Wire(() => StartConversion(false), tsbCompile, mnuToolsCompile); Wire(() => StartConversion(true), mnuToolsDecompile);
            mnuTools.DropDownItems.Add(new ToolStripSeparator()); mnuTools.DropDownItems.Add("Model conversion settings…", null, (sender, e) => Run(ConversionSettings));
            mnuTools.DropDownItems.Add("Edit complete source…", null, (sender, e) => Run(() => { RequireWritable(); string value = RequestSource("Complete model source — unsupported blocks are retained", Document.Text); if (value != null) { Document.SetText(value); RefreshDocument(); } }));
            mnuTools.DropDownItems.Add("Cancel conversion", null, (sender, e) => { if (conversionCancel != null) conversionCancel.Cancel(); });
            cboTargetGame.Items.Clear(); cboTargetGame.Items.AddRange(new object[] { "Unspecified", "K1", "K2" }); cboTargetGame.DropDownStyle = ComboBoxStyle.DropDownList; cboTargetGame.SelectedIndexChanged += delegate { if (!rendering && !Busy) { gameIndex = cboTargetGame.SelectedIndex - 1; if (Document != null) Document.SelectGame(gameIndex); DisposeTextures(); RefreshMaterials(); } };
            cboClassification.Items.Clear(); cboClassification.Items.AddRange(new object[] { "Other", "Effect", "Tile", "Character", "Door", "Lightsaber", "Placeable", "Flyer" }); cboClassification.DropDownStyle = ComboBoxStyle.DropDown; cboClassification.Leave += delegate { if (!rendering && Writable && cboClassification.Text != model.Classification) Run(CommitClassification); };
            btnClearFilter.Click += delegate { txtNodeFilter.Clear(); }; txtNodeFilter.TextChanged += delegate { if (!rendering) RefreshHierarchy(); }; Wire(() => tvwModel.ExpandAll(), tsbExpandAll); Wire(() => tvwModel.CollapseAll(), tsbCollapseAll); Wire(RefreshDocument, tsbRefreshHierarchy);
            InitializeEditing(); InitializeAnimation(); InitializeViewport(); InitializeMaterials(); InitializeLayout();
            KeyPreview = true; KeyDown += delegate(object sender, KeyEventArgs e) { if (e.Control && e.KeyCode == Keys.S) { Run(() => Save(e.Shift)); e.SuppressKeyPress = true; } else if (pnlViewport.ContainsFocus || tvwModel.ContainsFocus) { DocumentCommand? command = e.Control ? e.KeyCode == Keys.Z ? DocumentCommand.Undo : e.KeyCode == Keys.Y ? DocumentCommand.Redo : e.KeyCode == Keys.C ? DocumentCommand.Copy : e.KeyCode == Keys.V ? DocumentCommand.Paste : e.KeyCode == Keys.X ? DocumentCommand.Cut : (DocumentCommand?)null : e.KeyCode == Keys.Delete ? DocumentCommand.Delete : (DocumentCommand?)null; if (command.HasValue) { Run(() => Execute(command.Value)); e.SuppressKeyPress = true; } } };
            FormClosing += delegate(object sender, FormClosingEventArgs e) { if (Busy) { conversionCancel.Cancel(); e.Cancel = true; stlStatus.Text = "Cancelling conversion; close again when it stops."; return; } try { if (!PrepareChange()) e.Cancel = true; } catch (Exception error) { Report(error); e.Cancel = true; } };
            Disposed += delegate { if (preview != null) preview.Dispose(); DisposeTextures(); CommandsChanged = null; };
            SetSource(ModelSourceDocument.Create("newmodel", -1));
        }
        public void BindSession(DesktopSession value)
        { session = value ?? throw new ArgumentNullException("value"); if (gameIndex < 0) gameIndex = value.GameIndex; if (Document != null) Document.SelectGame(gameIndex); string path = Path.Combine(Path.GetDirectoryName(session.SettingsPath), "model-conversion.xml"); if (File.Exists(path)) { try { ConversionProfile = ModelConversionProfile.Load(path); } catch (Exception error) { Report(error); } } RefreshDocument(); }
        private void Wire(Action action, params ToolStripItem[] controls) { foreach (var control in controls) control.Click += delegate { Run(action); }; }
        private void Run(Action action) { try { action(); } catch (Exception error) { Report(error); } finally { if (!IsDisposed) UpdateState(); } }
        private void Report(Exception error) { stlStatus.Text = error.Message; stlStatus.ToolTipText = error.Message; Log("Error: " + error.Message); }
        private void Log(string text) { rtbOutput.AppendText(text + Environment.NewLine); }
        private void RequireWritable() { if (!Writable) throw new InvalidOperationException(Busy ? "Wait for the model conversion to finish." : Document == null ? "Decompile this binary into separate source before editing." : "Save As a separate source copy before editing."); }
        private void Edit(Action<ModelSourceEdit> edit) { RequireWritable(); Document.Apply(edit); RefreshDocument(); }
        private void CommitClassification() { if (Writable && cboClassification.Text != model.Classification) { ModelSourceEdit.Identifier(cboClassification.Text); Edit(draft => draft.SetHeaderProperty("classification", cboClassification.Text)); } }
        private bool PrepareChange() { if (Busy) throw new InvalidOperationException("Wait for conversion or cancel it first."); CommitClassification(); if (Document == null || !Document.HasChanges) return true; var result = ConfirmUnsavedChanges(); return result == DialogResult.No || result == DialogResult.Yes && Save(false); }
        private void NewDocument() { if (!PrepareChange()) return; string name = RequestText("New model name", "newmodel"); if (name != null) { var next = ModelSourceDocument.Create(name, gameIndex); ResourceResolver = null; SetSource(next); } }
        private void SetSource(ModelSourceDocument document)
        { Document = document; binaryMdl = binaryMdx = null; resourceName = document.Name; sourcePath = document.SourcePath; gameIndex = document.GameIndex; SaveToContainer = null; externalAssets.Clear(); selectedNode = 0; hiddenNodes.Clear(); selection.Clear(); RefreshDocument(); Frame(true); }
        public bool LoadFile(string path, bool readOnly, int? game = null)
        {
            if (session == null) throw new InvalidOperationException("Bind the SDK session before opening a model."); if (new FileInfo(path).Length > 67108864) throw new InvalidDataException("Models are limited to 64 MiB.");
            try { session.EnsureWritableOutput(path); } catch (IOException) { readOnly = true; } catch (InvalidOperationException) { readOnly = true; }
            byte[] bytes = File.ReadAllBytes(path); int target = game ?? gameIndex; bool binary = IsBinary(bytes);
            if (!binary) { var next = ModelSourceDocument.LoadFile(path, target, readOnly); if (!PrepareChange()) return false; ResourceResolver = null; SetSource(next); return true; }
            string companion = Path.ChangeExtension(path, ".mdx"); byte[] mdx = File.Exists(companion) ? ReadBounded(companion) : ResolveResource(Path.GetFileName(companion), Path.GetDirectoryName(path), target, false);
            return LoadBinary(bytes, mdx, Path.GetFileName(path), target, Path.GetFullPath(path));
        }
        public bool LoadResource(byte[] bytes, string name, int game, bool readOnly, byte[] companion = null)
        { if (!IsBinary(bytes)) { var next = ModelSourceDocument.Load(bytes, name, game, readOnly); if (!PrepareChange()) return false; SetSource(next); return true; } return LoadBinary(bytes, companion ?? ResolveResource(Path.ChangeExtension(name, ".mdx"), null, game), name, game, ""); }
        private bool LoadBinary(byte[] mdl, byte[] mdx, string name, int game, string path)
        {
            if (game < 0) throw new InvalidOperationException("Select K1 or K2 before opening a binary model."); if (mdx == null) throw new FileNotFoundException("The matching MDX companion is missing. Supply both resources.");
            var next = BinaryModel.ReadForInspection(mdl, mdx, game == 1); if (!PrepareChange()) return false; Document = null; binaryMdl = (byte[])mdl.Clone(); binaryMdx = (byte[])mdx.Clone(); resourceName = name; sourcePath = path; gameIndex = game; model = next; SaveToContainer = null; if (!String.IsNullOrEmpty(path)) ResourceResolver = null; externalAssets.Clear(); selectedNode = 0; hiddenNodes.Clear(); selection.Clear(); RefreshDocument(); Frame(true); return true;
        }
        private static bool IsBinary(byte[] bytes) { return bytes != null && bytes.Length >= 4 && BitConverter.ToUInt32(bytes, 0) == 0; }
        private static byte[] ReadBounded(string path) { if (new FileInfo(path).Length > 67108864) throw new InvalidDataException("Model resource exceeds 64 MiB."); return File.ReadAllBytes(path); }
        private byte[] ResolveResource(string name, string directory = null, int? target = null, bool useResolver = true)
        { if (useResolver && ResourceResolver != null) { byte[] supplied = ResourceResolver(name); if (supplied != null) return supplied; } string folder = directory ?? (String.IsNullOrEmpty(sourcePath) ? null : Path.GetDirectoryName(sourcePath)); if (folder != null && Path.GetFileName(name) == name && File.Exists(Path.Combine(folder, name))) return ReadBounded(Path.Combine(folder, name)); int game = target ?? gameIndex; return session != null && game >= 0 && session.App.GetGame(game).IsAvailable ? session.App.Resources.GetGameResource(game, Path.GetFileNameWithoutExtension(name), Path.GetExtension(name).TrimStart('.')) : null; }
        private bool Save(bool saveAs)
        {
            if (session == null || Busy) return false; CommitClassification();
            if (Document == null) { using (var folder = new FolderBrowserDialog { Description = "Save an unchanged copy of both MDL and MDX" }) { if (folder.ShowDialog(this) != DialogResult.OK) return false; session.EnsureWritableOutput(Path.Combine(folder.SelectedPath, resourceName)); session.EnsureWritableOutput(Path.Combine(folder.SelectedPath, Path.ChangeExtension(resourceName, ".mdx"))); ResourcePackageWriter.Write(folder.SelectedPath, new Dictionary<string, byte[]> { { resourceName, binaryMdl }, { Path.ChangeExtension(resourceName, ".mdx"), binaryMdx } }, true, true); Log("Saved the exact binary pair. Use Decompile to create editable source."); return true; } }
            if (!saveAs && SaveToContainer != null && !Document.IsReadOnly && String.IsNullOrEmpty(Document.SourcePath)) return SaveToContainer(SaveDocumentRequest.ForModelSource(Document, RefreshDocument));
            if (saveAs || Document.IsReadOnly || String.IsNullOrEmpty(Document.SourcePath)) return RequestSaveAs(SaveDocumentRequest.ForModelSource(Document, RefreshDocument));
            session.EnsureWritableOutput(Document.SourcePath); string backup = Document.Save(Document.SourcePath, true, true); Log("Saved source: " + Document.SourcePath + (backup == null ? "" : "; backup: " + backup)); RefreshDocument(); return true;
        }
        public bool CanExecute(DocumentCommand command)
        { if (Busy) return false; switch (command) { case DocumentCommand.Save: case DocumentCommand.SaveAs: return session != null; case DocumentCommand.Undo: return Document != null && Document.CanUndo; case DocumentCommand.Redo: return Document != null && Document.CanRedo; case DocumentCommand.Copy: return Document != null && selectedNode >= 0; case DocumentCommand.Cut: case DocumentCommand.Delete: return Writable && selectedNode >= 0; case DocumentCommand.Paste: return Writable; default: return false; } }
        public bool Execute(DocumentCommand command)
        {
            if (!CanExecute(command)) return false;
            switch (command) { case DocumentCommand.Save: return Save(false); case DocumentCommand.SaveAs: return Save(true); case DocumentCommand.Undo: Document.Undo(); selection.Clear(); RefreshDocument(); break; case DocumentCommand.Redo: Document.Redo(); selection.Clear(); RefreshDocument(); break;
                case DocumentCommand.Copy: CopySelection(); break; case DocumentCommand.Cut: CopySelection(); DeleteSelection(); break; case DocumentCommand.Delete: DeleteSelection(); break;
                case DocumentCommand.Paste: string text = ReadClipboardText == null ? clipboard : ReadClipboardText(); if (String.IsNullOrEmpty(text)) throw new InvalidOperationException("Copy model nodes before pasting."); Edit(draft => draft.PasteNodes(text, selectedNode < 0 ? "NULL" : model.Nodes[selectedNode].Name)); break; } return true;
        }
        private void RefreshDocument()
        {
            if (Document != null) { model = Document.ReadModel(); resourceName = Document.Name; sourcePath = Document.SourcePath; gameIndex = Document.GameIndex; } if (model == null) return;
            if (preview != null) preview.Dispose(); preview = new ModelPreviewController(model); selectedNode = Math.Max(0, Math.Min(selectedNode, model.NodeCount - 1)); hiddenNodes.RemoveWhere(index => index >= model.NodeCount); rendering = true;
            try { cboTargetGame.SelectedIndex = gameIndex + 1; cboClassification.Text = model.Classification; RefreshHierarchy(); RefreshLists(); RefreshSelection(); RefreshAnimations(); }
            finally { rendering = false; } DisposeTextures(); RefreshMaterials(); UpdateState(); pnlViewport.Invalidate();
        }
        private void UpdateState()
        {
            if (model == null) return; Text = "Model Editor — " + resourceName + (Document != null && Document.HasChanges ? " *" : "") + (Document == null ? " (binary inspection)" : Document.IsReadOnly ? " (read-only source)" : "");
            lblModelName.Text = resourceName; tsbSave.Enabled = tsbSaveAs.Enabled = mnuFileSave.Enabled = mnuFileSaveAs.Enabled = CanExecute(DocumentCommand.Save); tsbUndo.Enabled = mnuEditUndo.Enabled = CanExecute(DocumentCommand.Undo); tsbRedo.Enabled = mnuEditRedo.Enabled = CanExecute(DocumentCommand.Redo);
            mnuEditCopy.Enabled = CanExecute(DocumentCommand.Copy); mnuEditCut.Enabled = CanExecute(DocumentCommand.Cut); mnuEditPaste.Enabled = CanExecute(DocumentCommand.Paste); mnuEditDelete.Enabled = CanExecute(DocumentCommand.Delete);
            foreach (var item in new[] { mnuModelAddNode, mnuModelRenameNode, mnuModelReparentNode, mnuModelRemoveNode, mnuEditDuplicate, mnuContextRename, mnuContextDuplicate, mnuContextReparent, mnuContextDelete, mnuGeometryWeld, mnuGeometrySkinWeights, mnuAnimationAdd, mnuAnimationImport, mnuAnimationRemove, mnuMaterialsAssignTexture, mnuMaterialsReplaceTexture }) item.Enabled = Writable;
            btnApplyTransform.Enabled = btnResetTransform.Enabled = btnApplyMaterial.Enabled = Writable; prgNodeProperties.Enabled = prgModelProperties.Enabled = prgMaterialProperties.Enabled = Writable; cboClassification.Enabled = Writable; cboTargetGame.Enabled = !Busy;
            tsbCompile.Enabled = mnuToolsCompile.Enabled = Document != null && !Busy; mnuToolsDecompile.Enabled = Document == null && !Busy; stpProgress.Visible = Busy; stpProgress.Style = ProgressBarStyle.Marquee;
            stlNodeCount.Text = model.NodeCount + " nodes"; stlMeshCount.Text = model.MeshCount + " meshes"; stlVertexCount.Text = model.VertexCount + " vertices"; stlFaceCount.Text = model.FaceCount + " faces"; stlAnimationCount.Text = model.AnimationCount + " preview clips"; stlModified.Text = Document != null && Document.HasChanges ? "Modified" : "";
            var changed = CommandsChanged; if (changed != null) changed(this, EventArgs.Empty);
        }
        private void WriteText(string path, string text) { session.EnsureWritableOutput(path); ResourceFileWriter.Write(path, new UTF8Encoding(false).GetBytes(text), true, true); Log("Wrote " + path); }
        private string SourceDialog(string title, string text)
        { using (var dialog = new Form { Text = title, Size = new Size(820, 650), StartPosition = FormStartPosition.CenterParent }) { var editor = new TextBox { Multiline = true, AcceptsReturn = true, AcceptsTab = true, WordWrap = false, ScrollBars = ScrollBars.Both, Dock = DockStyle.Fill, Font = new Font(FontFamily.GenericMonospace, 10), Text = text, MaxLength = 67108864 }; var buttons = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 40, FlowDirection = FlowDirection.RightToLeft }; var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel }; var apply = new Button { Text = "Apply", DialogResult = DialogResult.OK }; buttons.Controls.AddRange(new Control[] { cancel, apply }); dialog.Controls.Add(editor); dialog.Controls.Add(buttons); dialog.CancelButton = cancel; return dialog.ShowDialog(this) == DialogResult.OK ? editor.Text : null; } }
    }
}
