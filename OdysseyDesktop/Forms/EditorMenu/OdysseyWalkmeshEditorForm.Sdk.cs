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
using Odyssey.Classes.Systems.Editor.Walkmesh;
using Odyssey.Classes.Systems.Resources;
using Odyssey.Classes.Systems.Walkmesh;
using OdysseyDesktop.Services;

namespace OdysseyDesktop.Forms.EditorMenu
{
    public partial class OdysseyWalkmeshEditorForm : IDesktopDocument, IContainerDocument
    {
        private DesktopSession session;
        private bool rendering;
        private WalkmeshGeometry geometry;
        private WalkmeshEdge[] edges = new WalkmeshEdge[0];
        private clsBWM.AABB_Node[] previewBounds = new clsBWM.AABB_Node[0];
        private readonly HashSet<int> selected = new HashSet<int>();
        private string selectionMode = "Object", clipboardFragment;
        public WalkmeshDocument Document { get; private set; }
        public Func<string, string, string> RequestText { get; set; }
        public Func<string, bool> ConfirmAction { get; set; }
        public Func<DialogResult> ConfirmUnsavedChanges { get; set; }
        public Func<SaveDocumentRequest, bool> RequestSaveAs { get; set; }
        public Func<SaveDocumentRequest, bool> SaveToContainer { get; set; }
        public Func<string> ReadClipboardText { get; set; }
        public Action<string> WriteClipboardText { get; set; }
        public event EventHandler CommandsChanged;
        private bool Writable { get { return Document != null && !Document.IsReadOnly; } }
        private void InitializeSdkForm()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            RequestText = (title, value) => EditorDialogs.Prompt(this, title, value); ConfirmAction = text => MessageBox.Show(this, text, "Walkmesh Editor", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
            ConfirmUnsavedChanges = () => MessageBox.Show(this, "Save changes to " + Document.Name + "?", "Unsaved walkmesh", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            RequestSaveAs = request => EditorDialogs.SaveAs(this, session, request);
            ReadClipboardText = () => Clipboard.ContainsText() ? Clipboard.GetText() : null; WriteClipboardText = text => Clipboard.SetText(text);
            Wire(NewDocument, tsbNew, mnuFileNew); ofdWalkmesh.Filter = "Binary walkmesh (*.wok;*.pwk;*.dwk;*.bwm)|*.wok;*.pwk;*.dwk;*.bwm";
            Wire(() => { if (ofdWalkmesh.ShowDialog(this) == DialogResult.OK) LoadFile(ofdWalkmesh.FileName, false); }, tsbOpen, mnuFileOpen);
            Wire(() => Save(false), tsbSave, mnuFileSave); Wire(() => Save(true), mnuFileSaveAs); Wire(ImportGeometry, mnuFileImport); Wire(ExportGeometry, mnuFileExport); Wire(Close, mnuFileClose);
            Wire(() => Execute(DocumentCommand.Undo), tsbUndo, mnuEditUndo); Wire(() => Execute(DocumentCommand.Redo), tsbRedo, mnuEditRedo);
            Wire(() => Execute(DocumentCommand.Copy), mnuEditCopy, mnuContextCopy); Wire(() => Execute(DocumentCommand.Cut), mnuEditCut); Wire(() => Execute(DocumentCommand.Paste), mnuEditPaste); Wire(() => Execute(DocumentCommand.Delete), mnuEditDelete, mnuGeometryDeleteSelected, mnuContextDelete);
            Wire(() => SetSelectionMode("Object"), mnuSelectionObject); Wire(() => SetSelectionMode("Vertex"), mnuSelectionVertex); Wire(() => SetSelectionMode("Edge"), mnuSelectionEdge); Wire(() => SetSelectionMode("Face"), mnuSelectionFace);
            radObject.CheckedChanged += delegate { if (!rendering && radObject.Checked) SetSelectionMode("Object"); }; radVertex.CheckedChanged += delegate { if (!rendering && radVertex.Checked) SetSelectionMode("Vertex"); }; radEdge.CheckedChanged += delegate { if (!rendering && radEdge.Checked) SetSelectionMode("Edge"); }; radFace.CheckedChanged += delegate { if (!rendering && radFace.Checked) SetSelectionMode("Face"); };
            Wire(() => { selected.Clear(); foreach (int index in Enumerable.Range(0, SelectionCount())) selected.Add(index); RefreshSelection(); }, mnuSelectionAll);
            Wire(() => { selected.Clear(); RefreshSelection(); }, mnuSelectionNone); Wire(() => { var inverse = Enumerable.Range(0, SelectionCount()).Where(index => !selected.Contains(index)).ToArray(); selected.Clear(); selected.UnionWith(inverse); RefreshSelection(); }, mnuSelectionInvert);
            Wire(SelectConnected, mnuSelectionConnected); Wire(SelectByMaterial, mnuSelectionByMaterial);
            Wire(() => { tabProperties.SelectedTab = tpgProperties; }, mnuContextProperties); Wire(() => Frame(false), mnuContextFocus); Wire(() => { viewportTool = "Select"; }, mnuContextSelect);
            Wire(ValidateMesh, tsbValidate, tsbRunValidation, mnuToolsValidate);
            Wire(Rebuild, tsbRebuild, mnuToolsRebuildWalkmesh, mnuGeometryRebuildAdjacency);
            Wire(() => { RequireWritable(); Document.RecalculateNormals(); RefreshDocument(); Log("Recalculated normals and plane distances; original navigation and AABB retained."); }, mnuGeometryRecalculateNormals);
            Wire(() => { RequireWritable(); Document.RebuildAabb(); RefreshDocument(); Log("Rebuilt the AABB tree; face order and original navigation retained."); }, mnuGeometryRebuildAABB);
            Wire(() => { validation.Clear(); RefreshValidation(); }, tsbClearValidation);
            Wire(ExportReport, mnuToolsExportReport, tsbExportValidation); Wire(() => rtbOutput.Clear(), tsbClearOutput); Wire(() => { if (sfdOutput.ShowDialog(this) == DialogResult.OK) WriteText(sfdOutput.FileName, rtbOutput.Text); }, tsbSaveOutput);
            Wire(FindDegenerate, mnuToolsFindDegenerateFaces); Wire(FindDuplicates, mnuToolsFindDuplicateVertices); Wire(FindOpenEdges, mnuToolsFindOpenEdges); Wire(FindInvalidAdjacency, mnuToolsFindInvalidAdjacency);
            InitializeGeometry(); InitializeSurfaces(); InitializeViewport(); InitializeLayout();
            KeyPreview = true; KeyDown += DocumentKeyDown;
            FormClosing += delegate(object sender, FormClosingEventArgs e) { try { if (!PrepareChange()) e.Cancel = true; } catch (Exception error) { Report(error); e.Cancel = true; } }; Disposed += delegate { CommandsChanged = null; };
            SetDocument(WalkmeshDocument.Create("newmesh.wok", -1, true));
        }
        public void BindSession(DesktopSession value) { session = value ?? throw new ArgumentNullException("value"); if (Document.GameIndex < 0) Document.SelectGame(session.GameIndex); LoadSurfaces(); RefreshDocument(); }
        private void DocumentKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.S) { Run(() => Save(e.Shift)); e.SuppressKeyPress = true; return; }
            // Leave text and numeric editors' native clipboard/undo shortcuts alone.
            bool geometryFocus = pnlViewport.ContainsFocus || tvwWalkmesh.ContainsFocus || new[] { lvwVertices, lvwFaces, lvwEdges, lvwAdjacency }.Any(list => list.ContainsFocus);
            if (!geometryFocus) return;
            DocumentCommand? command = e.Control ? e.KeyCode == Keys.C ? DocumentCommand.Copy : e.KeyCode == Keys.X ? DocumentCommand.Cut : e.KeyCode == Keys.V ? DocumentCommand.Paste : e.KeyCode == Keys.Z ? DocumentCommand.Undo : e.KeyCode == Keys.Y ? DocumentCommand.Redo : (DocumentCommand?)null : e.KeyCode == Keys.Delete ? DocumentCommand.Delete : (DocumentCommand?)null;
            if (command.HasValue) { Run(() => Execute(command.Value)); e.SuppressKeyPress = true; }
            else if (e.Control && e.KeyCode == Keys.A) { mnuSelectionAll.PerformClick(); e.SuppressKeyPress = true; }
        }
        private void Wire(Action action, params ToolStripItem[] items) { foreach (var item in items) item.Click += delegate { Run(action); }; }
        private void Run(Action action) { try { action(); } catch (Exception error) { Report(error); } finally { if (!IsDisposed) UpdateState(); } }
        private void Report(Exception error) { stlStatus.Text = error.Message; stlStatus.ToolTipText = error.Message; Log("Error: " + error.Message); }
        private void Log(string text) { rtbOutput.AppendText(Environment.NewLine + text); }
        private void RequireWritable() { if (!Writable) throw new InvalidOperationException("Save As a separate copy before editing this read-only walkmesh."); }
        private void WriteText(string path, string text) { session.EnsureWritableOutput(path); ResourceFileWriter.Write(path, new UTF8Encoding(false).GetBytes(text), true, true); Log("Wrote " + path); }
        private void SetDocument(WalkmeshDocument value) { Document = value; selected.Clear(); validation.Clear(); RefreshValidation(); LoadSurfaces(); RefreshDocument(); Frame(true); }
        private bool PrepareChange() { if (Document == null || !Document.HasChanges) return true; var choice = ConfirmUnsavedChanges(); return choice == DialogResult.No || choice == DialogResult.Yes && Save(false); }
        private void NewDocument() { if (!PrepareChange()) return; string type = RequestText("New mesh type: WOK (area), PWK (placeable), or DWK (door)", "WOK"); if (type == null) return; type = type.Trim().ToLowerInvariant(); if (!new[] { "wok", "pwk", "dwk" }.Contains(type)) throw new ArgumentException("Choose WOK, PWK or DWK."); SaveToContainer = null; SetDocument(WalkmeshDocument.Create("newmesh." + type, session == null ? -1 : session.GameIndex, type == "wok")); }
        public bool LoadFile(string path, bool readOnly, int? gameIndex = null)
        { if (session == null) throw new InvalidOperationException("Bind the SDK session before opening a file."); try { session.EnsureWritableOutput(path); } catch (IOException) { readOnly = true; } catch (InvalidOperationException) { readOnly = true; } var next = WalkmeshDocument.LoadFile(path, gameIndex ?? Document.GameIndex, readOnly); if (!PrepareChange()) return false; SaveToContainer = null; SetDocument(next); return true; }
        public bool LoadResource(byte[] bytes, string name, int gameIndex, bool readOnly)
        { var next = WalkmeshDocument.Load(bytes, name, gameIndex, readOnly); if (!PrepareChange()) return false; SaveToContainer = null; SetDocument(next); return true; }
        private bool Save(bool saveAs)
        { if (session == null) throw new InvalidOperationException("Bind the SDK session before saving."); if (!saveAs && SaveToContainer != null && Writable && String.IsNullOrEmpty(Document.SourcePath)) return SaveToContainer(SaveDocumentRequest.ForWalkmesh(Document, RefreshDocument)); if (saveAs || Document.IsReadOnly || String.IsNullOrEmpty(Document.SourcePath)) return RequestSaveAs(SaveDocumentRequest.ForWalkmesh(Document, RefreshDocument)); session.EnsureWritableOutput(Document.SourcePath); string backup = Document.Save(Document.SourcePath, true, true); Log("Saved " + Document.SourcePath + (String.IsNullOrEmpty(backup) ? "" : "; backup: " + backup)); RefreshDocument(); return true; }
        public bool CanExecute(DocumentCommand command)
        { if (Document == null) return false; switch (command) { case DocumentCommand.Save: case DocumentCommand.SaveAs: return session != null; case DocumentCommand.Undo: return Document.CanUndo; case DocumentCommand.Redo: return Document.CanRedo; case DocumentCommand.Copy: return selected.Count > 0; case DocumentCommand.Cut: case DocumentCommand.Delete: return Writable && selected.Count > 0; case DocumentCommand.Paste: return Writable; default: return false; } }
        public bool Execute(DocumentCommand command)
        { if (!CanExecute(command)) return false; switch (command) { case DocumentCommand.Save: return Save(false); case DocumentCommand.SaveAs: return Save(true); case DocumentCommand.Undo: Document.Undo(); selected.Clear(); RefreshDocument(); break; case DocumentCommand.Redo: Document.Redo(); selected.Clear(); RefreshDocument(); break; case DocumentCommand.Copy: CopySelection(); break; case DocumentCommand.Cut: CopySelection(); DeleteSelection(); break; case DocumentCommand.Paste: string fragment = ReadClipboardText == null ? clipboardFragment : ReadClipboardText(); if (String.IsNullOrEmpty(fragment)) throw new InvalidOperationException("Copy a walkmesh selection before pasting."); int[] added = Document.PasteFragment(fragment, new clsBWM.vert()); SetSelectionMode("Vertex"); selected.UnionWith(added); RefreshDocument(); break; case DocumentCommand.Delete: DeleteSelection(); break; } return true; }
        private void ImportGeometry()
        { if (!PrepareChange()) return; ofdImportGeometry.Filter = "ASCII walkmesh (*.ascii;*.txt)|*.ascii;*.txt|All files|*.*"; if (ofdImportGeometry.ShowDialog(this) != DialogResult.OK) return; if (!ConfirmAction("Import geometry as a new document? ASCII cannot retain all binary navigation and transition metadata. Area navigation will be rebuilt from the selected game's surface table.")) return; bool area = Document.ReadGeometry().Kind == 1; var next = WalkmeshDocument.ImportAscii(File.ReadAllText(ofdImportGeometry.FileName), Path.GetFileNameWithoutExtension(ofdImportGeometry.FileName) + (area ? ".wok" : ".pwk"), Document.GameIndex, area, surfaceBytes); SaveToContainer = null; SetDocument(next); }
        private void ExportGeometry()
        { sfdExportGeometry.Filter = "ASCII geometry (*.ascii)|*.ascii"; sfdExportGeometry.FileName = Path.GetFileNameWithoutExtension(Document.Name) + ".ascii"; if (sfdExportGeometry.ShowDialog(this) != DialogResult.OK) return; if (!ConfirmAction("Export geometry to ASCII? This format cannot retain all binary navigation/transition metadata; keep the binary original.")) return; WriteText(sfdExportGeometry.FileName, Document.ExportAscii("walk_parent")); }
        private void RefreshDocument()
        { if (Document == null) return; rendering = true; try { geometry = Document.ReadGeometry(); edges = Document.Edges().ToArray(); previewBounds = new clsBWM(Document.GetBytes()).AABB_Nodes.Where(node => Finite(node.BBox_Min) && Finite(node.BBox_Max) && node.BBox_Min.x <= node.BBox_Max.x && node.BBox_Min.y <= node.BBox_Max.y && node.BBox_Min.z <= node.BBox_Max.z).ToArray(); selected.RemoveWhere(index => index < 0 || index >= SelectionCount()); RefreshLists(); RefreshTree(); RefreshSelection(); } finally { rendering = false; } UpdateState(); pnlViewport.Invalidate(); }
        private int SelectionCount() { return geometry == null ? 0 : selectionMode == "Vertex" ? geometry.Vertices.Count : selectionMode == "Face" ? geometry.Faces.Count : selectionMode == "Edge" ? geometry.Faces.Count * 3 : 1; }
        private void SetSelectionMode(string mode) { if (selectionMode != mode) selected.Clear(); selectionMode = mode; bool old = rendering; rendering = true; radObject.Checked = mode == "Object"; radVertex.Checked = mode == "Vertex"; radEdge.Checked = mode == "Edge"; radFace.Checked = mode == "Face"; rendering = old; RefreshSelection(); UpdateState(); }
        private int[] SelectedFaces() { return selectionMode == "Object" && selected.Count > 0 ? Enumerable.Range(0, geometry.Faces.Count).ToArray() : selectionMode == "Face" ? selected.OrderBy(index => index).ToArray() : selectionMode == "Edge" ? selected.Select(index => index / 3).Distinct().ToArray() : new int[0]; }
        private int[] SelectedVertices() { return selectionMode == "Object" && selected.Count > 0 ? Enumerable.Range(0, geometry.Vertices.Count).ToArray() : selectionMode == "Vertex" ? selected.OrderBy(index => index).ToArray() : selectionMode == "Edge" ? selected.SelectMany(index => new[] { edges[index].Start, edges[index].End }).Distinct().ToArray() : SelectedFaces().SelectMany(index => new[] { geometry.Faces[index].A, geometry.Faces[index].B, geometry.Faces[index].C }).Distinct().ToArray(); }
        private void CopySelection() { clipboardFragment = Document.CopyFragment(SelectedVertices(), SelectedFaces()); if (WriteClipboardText != null) WriteClipboardText(clipboardFragment); UpdateState(); }
        private void UpdateState()
        {
            if (Document == null) return; tsbSave.Enabled = mnuFileSave.Enabled = mnuFileSaveAs.Enabled = CanExecute(DocumentCommand.Save); tsbUndo.Enabled = mnuEditUndo.Enabled = Document.CanUndo; tsbRedo.Enabled = mnuEditRedo.Enabled = Document.CanRedo;
            mnuEditCopy.Enabled = mnuContextCopy.Enabled = CanExecute(DocumentCommand.Copy); mnuEditCut.Enabled = CanExecute(DocumentCommand.Cut); mnuEditPaste.Enabled = CanExecute(DocumentCommand.Paste); mnuEditDelete.Enabled = mnuGeometryDeleteSelected.Enabled = mnuContextDelete.Enabled = CanExecute(DocumentCommand.Delete);
            foreach (var item in new[] { mnuGeometryAddVertex, mnuGeometryCreateFace, mnuGeometryWeldVertices, mnuGeometrySplitEdge, mnuGeometryFlipEdge, mnuGeometryFlipFace, mnuGeometryRecalculateNormals, mnuGeometryRebuildAdjacency, mnuGeometryRebuildAABB, mnuToolsRebuildWalkmesh, mnuSurfaceAssignMaterial }) item.Enabled = Writable;
            tsbRebuild.Enabled = Writable; btnApplyTransform.Enabled = Writable && SelectedVertices().Length > 0; btnAssignMaterial.Enabled = Writable && SelectedFaces().Length > 0; prgProperties.Enabled = Writable;
            tsbMove.Enabled = tsbRotate.Enabled = tsbScale.Enabled = Writable && selected.Count > 0; stpProgress.Visible = false;
            lblResourceName.Text = Document.Name; lblResourceFormat.Text = (geometry.Kind == 1 ? "Area WOK" : "Door / placeable") + " · " + (Document.GameIndex < 0 ? "game unspecified" : Document.GameIndex == 0 ? "K1" : "K2"); lblGeometryInformation.Text = geometry.Vertices.Count + " vertices / " + geometry.Faces.Count + " triangles";
            stlSelectionCount.Text = selected.Count + " " + selectionMode.ToLowerInvariant() + " selected"; stlVertexCount.Text = geometry.Vertices.Count + " vertices"; stlFaceCount.Text = geometry.Faces.Count + " faces"; stlEdgeCount.Text = edges.Length + " directed edges";
            Text = "Walkmesh Editor — " + Document.Name + (Document.HasChanges ? " *" : "") + (Document.IsReadOnly ? " (read-only)" : ""); var changed = CommandsChanged; if (changed != null) changed(this, EventArgs.Empty);
        }
    }
}
