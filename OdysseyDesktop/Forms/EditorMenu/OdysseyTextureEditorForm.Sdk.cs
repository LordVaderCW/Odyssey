// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Odyssey.Classes.Systems.Editor.Textures;
using Odyssey.Classes.Systems.Resources;
using OdysseyDesktop.Services;

namespace OdysseyDesktop.Forms.EditorMenu
{
    public partial class OdysseyTextureEditorForm : IDesktopDocument, IContainerDocument
    {
        private DesktopSession session;
        private TextureData texture;
        private bool rendering, txiPending;
        private int face, mip;
        private const string TextureFilter = "Textures|*.tpc;*.dds;*.tga;*.png;*.bmp;*.jpg;*.jpeg";
        public TextureDocument Document { get; private set; }
        public Func<DialogResult> ConfirmUnsavedChanges { get; set; }
        public Func<string, bool> ConfirmAction { get; set; }
        public Func<string, string, string> RequestText { get; set; }
        public Func<SaveDocumentRequest, bool> RequestSaveAs { get; set; }
        public Func<SaveDocumentRequest, bool> SaveToContainer { get; set; }
        public Func<Bitmap> ReadClipboardImage { get; set; }
        public Action<Bitmap> WriteClipboardImage { get; set; }
        public event EventHandler CommandsChanged;
        private bool Writable { get { return Document != null && !Document.IsReadOnly && batchCancel == null; } }
        private void InitializeSdkForm()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            ConfirmUnsavedChanges = () => MessageBox.Show(this, "Save texture and TXI changes?", "Unsaved texture", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            ConfirmAction = text => MessageBox.Show(this, text, "Texture Editor", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
            RequestText = (title, value) => EditorDialogs.Prompt(this, title, value); RequestSaveAs = request => EditorDialogs.SaveAs(this, session, request);
            ReadClipboardImage = () => { if (!Clipboard.ContainsImage()) return null; using (var image = Clipboard.GetImage()) return image == null ? null : new Bitmap(image); }; WriteClipboardImage = image => Clipboard.SetImage(image);
            Wire(NewDocument, tsbNew, mnuFileNew); Wire(OpenDocument, tsbOpen, mnuFileOpen, tsbImport, mnuFileImport);
            Wire(() => Save(false), tsbSave, mnuFileSave); Wire(() => Save(true), tsbSaveAs, mnuFileSaveAs); Wire(Close, mnuFileClose);
            Wire(() => Execute(DocumentCommand.Undo), tsbUndo, mnuEditUndo); Wire(() => Execute(DocumentCommand.Redo), tsbRedo, mnuEditRedo);
            Wire(() => Execute(DocumentCommand.Copy), mnuEditCopy, mnuContextCopy); Wire(() => Execute(DocumentCommand.Paste), mnuEditPaste);
            Wire(ReplaceImage, mnuEditReplace, mnuContextReplace); Wire(ExportSelected, tsbExport, mnuFileExport, mnuContextExport, mnuMipmapsExport, tsbExportMipmap, tsbExportCubeFace);
            Wire(() => { tabInspector.SelectedTab = tpgProperties; }, mnuTextureProperties, mnuContextProperties);
            Wire(() => { tabInspector.SelectedTab = tpgConversion; }, mnuTextureResize, tsbResize, mnuTextureConvert, tsbConvert);
            Wire(CropImage, mnuTextureCrop); Wire(() => Edit(draft => draft.Transform(RotateFlipType.Rotate270FlipNone)), mnuTextureRotateLeft); Wire(() => Edit(draft => draft.Transform(RotateFlipType.Rotate90FlipNone)), mnuTextureRotateRight); Wire(() => Edit(draft => draft.Transform(RotateFlipType.RotateNoneFlipX)), mnuTextureFlipHorizontal); Wire(() => Edit(draft => draft.Transform(RotateFlipType.RotateNoneFlipY)), mnuTextureFlipVertical);
            Wire(() => Edit(draft => draft.GenerateMipmaps()), mnuMipmapsGenerate, mnuMipmapsRegenerate, tsbGenerateMipmaps, tsbRegenerateMipmaps); Wire(() => Edit(draft => draft.RemoveMipmaps()), mnuMipmapsRemove, tsbRemoveMipmaps); Wire(ReplaceMipmap, mnuMipmapsReplace, tsbReplaceMipmap); Wire(ImportCubeFace, tsbImportCubeFace);
            Wire(ValidateTexture, tsbValidate, mnuToolsValidate, tsbRunValidation, tsbValidateCubeMap); Wire(() => lvwValidation.Items.Clear(), tsbClearValidation); Wire(ExportReport, tsbExportValidation, mnuToolsExportReport);
            Wire(() => rtbOutput.Clear(), tsbClearOutput); Wire(() => { if (sfdOutput.ShowDialog(this) == DialogResult.OK) WriteBytes(sfdOutput.FileName, Encoding.UTF8.GetBytes(rtbOutput.Text)); }, tsbSaveOutput);
            Wire(BatchConvert, mnuToolsBatchConvert); mnuTools.DropDownItems.Add("Cancel batch conversion", null, (sender, args) => { if (batchCancel != null) batchCancel.Cancel(); });
            cboTargetGame.Items.Clear(); cboTargetGame.Items.AddRange(new object[] { "Unspecified", "K1", "K2" }); cboTargetGame.SelectedIndexChanged += delegate { if (!rendering && Document != null) Document.SelectGame(cboTargetGame.SelectedIndex - 1); };
            txtExplorerFilter.TextChanged += delegate { if (!rendering) RefreshExplorer(); }; btnClearFilter.Click += delegate { txtExplorerFilter.Clear(); }; Wire(() => tvwTextures.ExpandAll(), tsbExpandAll); Wire(() => tvwTextures.CollapseAll(), tsbCollapseAll); Wire(RefreshDocument, tsbRefreshExplorer);
            tvwTextures.AfterSelect += delegate { if (!rendering && tvwTextures.SelectedNode != null && tvwTextures.SelectedNode.Tag is Point) { var selected = (Point)tvwTextures.SelectedNode.Tag; SelectLevel(selected.X, selected.Y); } };
            lvwMipmaps.SelectedIndexChanged += delegate { if (!rendering && lvwMipmaps.SelectedItems.Count > 0) SelectLevel(face, (int)lvwMipmaps.SelectedItems[0].Tag); }; lvwCubeFaces.SelectedIndexChanged += delegate { if (!rendering && lvwCubeFaces.SelectedItems.Count > 0) SelectLevel((int)lvwCubeFaces.SelectedItems[0].Tag, 0); };
            InitializeEditing(); InitializePreview(); InitializeLayout();
            KeyPreview = true; KeyDown += delegate(object sender, KeyEventArgs args) { if (args.Control && args.KeyCode == Keys.S) { Run(() => Save(args.Shift)); args.SuppressKeyPress = true; } else if (pnlPreview.ContainsFocus || tvwTextures.ContainsFocus) { DocumentCommand? command = args.Control ? args.KeyCode == Keys.Z ? DocumentCommand.Undo : args.KeyCode == Keys.Y ? DocumentCommand.Redo : args.KeyCode == Keys.C ? DocumentCommand.Copy : args.KeyCode == Keys.V ? DocumentCommand.Paste : (DocumentCommand?)null : null; if (command.HasValue) { Run(() => Execute(command.Value)); args.SuppressKeyPress = true; } } };
            FormClosing += delegate(object sender, FormClosingEventArgs args) { if (batchCancel != null) { batchCancel.Cancel(); args.Cancel = true; return; } try { if (!PrepareChange()) args.Cancel = true; } catch (Exception error) { Report(error); args.Cancel = true; } };
            Disposed += delegate { DisposePreview(); ClearThumbnails(); CommandsChanged = null; };
            UpdateState();
        }
        public void BindSession(DesktopSession value) { session = value ?? throw new ArgumentNullException("value"); if (Document != null && Document.GameIndex < 0) Document.SelectGame(session.GameIndex); UpdateState(); }
        private void Wire(Action action, params ToolStripItem[] items) { foreach (var item in items) item.Click += delegate { Run(action); }; }
        private void Run(Action action) { try { action(); } catch (Exception error) { Report(error); } finally { if (!IsDisposed) UpdateState(); } }
        private void Report(Exception error) { stlStatus.Text = error.Message; stlStatus.ToolTipText = error.Message; Log("Error: " + error.Message); }
        private void Log(string text) { rtbOutput.AppendText(text + Environment.NewLine); }
        private void RequireWritable() { if (!Writable) throw new InvalidOperationException(batchCancel != null ? "Wait for batch conversion or cancel it." : "Open a writable texture or Save As a separate copy first."); }
        private void Edit(Action<TextureData> edit) { RequireWritable(); CommitTxi(); Document.Apply(edit); RefreshDocument(); }
        private bool PrepareChange() { if (batchCancel != null) throw new InvalidOperationException("Wait for batch conversion or cancel it."); if (Document == null) return true; CommitTxi(); if (!Document.HasChanges) return true; var result = ConfirmUnsavedChanges(); return result == DialogResult.No || result == DialogResult.Yes && Save(false); }
        private void NewDocument() { if (!PrepareChange()) return; string value = RequestText("New texture: width,height", "256,256"); if (value == null) return; int[] size = ParseNumbers(value, 2); SetDocument(TextureDocument.Create("newtexture.tga", size[0], size[1], session == null ? -1 : session.GameIndex)); }
        private void OpenDocument() { ofdTexture.Filter = TextureFilter; if (ofdTexture.ShowDialog(this) == DialogResult.OK) LoadFile(ofdTexture.FileName, false); }
        private static int[] ParseNumbers(string text, int count) { var values = text.Split(',').Select(value => Int32.Parse(value.Trim(), System.Globalization.CultureInfo.InvariantCulture)).ToArray(); if (values.Length != count) throw new ArgumentException("Enter " + count + " comma-separated whole numbers."); return values; }
        public bool LoadFile(string path, bool readOnly, int? game = null)
        { if (session == null) throw new InvalidOperationException("Bind the SDK session first."); try { session.EnsureWritableOutput(path); } catch (IOException) { readOnly = true; } catch (InvalidOperationException) { readOnly = true; } var next = TextureDocument.LoadFile(path, game ?? session.GameIndex, readOnly); if (!PrepareChange()) return false; SetDocument(next); return true; }
        public bool LoadResource(byte[] bytes, string name, int game, bool readOnly, byte[] txi = null)
        { var next = TextureDocument.Load(bytes, name, game, readOnly, txi); if (!PrepareChange()) return false; SetDocument(next); return true; }
        private void SetDocument(TextureDocument document) { Document = document; SaveToContainer = null; conversionNeedsCopy = false; face = mip = 0; txiPending = false; pan = PointF.Empty; zoom = 0; RefreshDocument(); }
        private bool Save(bool saveAs)
        {
            if (Document == null || session == null) return false; CommitTxi(); var request = SaveDocumentRequest.ForTexture(Document, RefreshDocument, session.EnsureWritableOutput);
            if (!saveAs && !conversionNeedsCopy && SaveToContainer != null && !Document.IsReadOnly && String.IsNullOrEmpty(Document.SourcePath)) return SaveToContainer(request);
            if (saveAs || conversionNeedsCopy || Document.IsReadOnly || String.IsNullOrEmpty(Document.SourcePath) || TextureCodec.FormatFor(Document.SourcePath) != Document.Format) { bool saved = RequestSaveAs(request); if (saved && !Document.HasChanges) conversionNeedsCopy = false; return saved; }
            request.Write(Document.SourcePath, Document.Format, true, true, true); Log("Saved texture and its TXI metadata with replacement backups."); return true;
        }
        public bool CanExecute(DocumentCommand command)
        { if (Document == null || batchCancel != null) return false; switch (command) { case DocumentCommand.Save: case DocumentCommand.SaveAs: return session != null; case DocumentCommand.Undo: return Document.CanUndo || txiPending; case DocumentCommand.Redo: return Document.CanRedo; case DocumentCommand.Copy: return true; case DocumentCommand.Paste: return Writable; default: return false; } }
        public bool Execute(DocumentCommand command)
        { if (!CanExecute(command)) return false; switch (command) { case DocumentCommand.Save: return Save(false); case DocumentCommand.SaveAs: return Save(true); case DocumentCommand.Undo: if (txiPending) { txiPending = false; RefreshDocument(); } else { Document.Undo(); RefreshDocument(); } break; case DocumentCommand.Redo: Document.Redo(); RefreshDocument(); break; case DocumentCommand.Copy: using (var image = texture.Faces[face][mip].CreateBitmap()) WriteClipboardImage(image); break; case DocumentCommand.Paste: using (var image = ReadClipboardImage()) { if (image == null) throw new InvalidOperationException("The clipboard does not contain an image."); ReplaceBase(TextureLevel.FromBitmap(image)); } break; } return true; }
        private void RefreshDocument()
        {
            if (Document == null) { UpdateState(); return; } texture = Document.Read(); face = Math.Min(face, texture.Faces.Count - 1); mip = Math.Min(mip, texture.MipCount - 1); rendering = true;
            try { cboTargetGame.SelectedIndex = Document.GameIndex + 1; lblResourceName.Text = Document.Name; txtTextureFormat.Text = texture.Format + " / " + texture.Encoding; if (!txiPending) rtbTXISource.Text = texture.Txi; prgTextureProperties.SelectedObject = new TextureProperties(this); RefreshTxiProperties(); RefreshExplorer(); RefreshMipmaps(); ResetConversion(); }
            finally { rendering = false; } RefreshPreview(); UpdateState();
        }
        private void UpdateState()
        {
            bool loaded = Document != null; foreach (var control in new ToolStripItem[] { tsbSave, mnuFileSave, tsbSaveAs, mnuFileSaveAs }) control.Enabled = loaded && session != null && batchCancel == null;
            tsbUndo.Enabled = mnuEditUndo.Enabled = CanExecute(DocumentCommand.Undo); tsbRedo.Enabled = mnuEditRedo.Enabled = CanExecute(DocumentCommand.Redo);
            foreach (var control in new ToolStripItem[] { mnuEditPaste, mnuEditReplace, mnuContextReplace, mnuTextureCrop, mnuTextureRotateLeft, mnuTextureRotateRight, mnuTextureFlipHorizontal, mnuTextureFlipVertical, mnuMipmapsGenerate, mnuMipmapsRegenerate, mnuMipmapsRemove, mnuMipmapsReplace, tsbGenerateMipmaps, tsbRegenerateMipmaps, tsbRemoveMipmaps, tsbReplaceMipmap, tsbImportCubeFace, mnuChannelsImportAlpha, mnuChannelsInvertAlpha, mnuChannelsRemoveAlpha, tsbApplyTXISource }) control.Enabled = Writable;
            btnApplyConversion.Enabled = btnImportAlpha.Enabled = btnInvertAlpha.Enabled = btnRemoveAlpha.Enabled = btnApplyAlphaThreshold.Enabled = btnApplyTXI.Enabled = Writable; rtbTXISource.ReadOnly = !Writable; prgTXIProperties.Enabled = Writable; cboTargetGame.Enabled = batchCancel == null;
            if (loaded) { Text = "Texture Editor — " + Document.Name + (Document.HasChanges || txiPending ? " *" : "") + (Document.IsReadOnly ? " (read-only)" : ""); stlDimensions.Text = texture.Width + " × " + texture.Height; stlEncoding.Text = texture.Encoding.ToString(); stlMipmaps.Text = texture.MipCount + " mip levels / " + texture.Faces.Count + " faces"; stlAlpha.Text = texture.Faces[face][mip].Pixels.Where((value, index) => index % 4 == 3).Any(value => value != 255) ? "Transparency present" : "Opaque"; stlModified.Text = Document.HasChanges || txiPending ? "Modified" : "Saved baseline"; }
            stpProgress.Visible = batchCancel != null; stpProgress.Style = ProgressBarStyle.Marquee; var changed = CommandsChanged; if (changed != null) changed(this, EventArgs.Empty);
        }
        private void RefreshExplorer()
        { if (texture == null) return; bool prior = rendering; rendering = true; tvwTextures.BeginUpdate(); try { tvwTextures.Nodes.Clear(); var root = new TreeNode(Document.Name); for (int f = 0; f < texture.Faces.Count; f++) { var parent = new TreeNode(texture.IsCube ? "Stored cube face " + f : "Image"); for (int m = 0; m < texture.MipCount; m++) { var level = texture.Faces[f][m]; string text = "Mip " + m + " — " + level.Width + " × " + level.Height; if (text.IndexOf(txtExplorerFilter.Text, StringComparison.OrdinalIgnoreCase) >= 0) parent.Nodes.Add(new TreeNode(text) { Tag = new Point(f, m) }); } if (parent.Nodes.Count > 0) root.Nodes.Add(parent); } tvwTextures.Nodes.Add(root); root.ExpandAll(); } finally { tvwTextures.EndUpdate(); rendering = prior; } }
        private void SelectLevel(int selectedFace, int selectedMip) { face = selectedFace; mip = selectedMip; RefreshMipmaps(); RefreshPreview(); UpdateState(); }
        private void WriteBytes(string path, byte[] bytes)
        {
            string full = Path.GetFullPath(path); if (Document != null && !String.IsNullOrEmpty(Document.SourcePath) && (full.Equals(Document.SourcePath, StringComparison.OrdinalIgnoreCase) || Document.Format != "TPC" && full.Equals(Path.ChangeExtension(Document.SourcePath, ".txi"), StringComparison.OrdinalIgnoreCase))) throw new IOException("Use Save to publish this document and its TXI together, or choose a separate export filename.");
            session.EnsureWritableOutput(full); ResourceFileWriter.Write(full, bytes, true, true); Log("Wrote " + full);
        }
        private void InitializeLayout()
        {
            foreach (TabPage page in tabInspector.TabPages) page.AutoScroll = true; spcPreview.Panel2MinSize = 260; spcPreview.FixedPanel = FixedPanel.Panel2; lblPreviewPlaceholder.Visible = false; lblHistogramPlaceholder.Visible = false; picTexture.Visible = false; Size = new Size(1300, 800);
            lblPixelPosition.AutoSize = true; lblPixelPosition.Location = new Point(6, 5); lblPixelColour.AutoSize = true; lblPixelColour.Location = new Point(145, 5); pnlPixelColour.Location = new Point(455, 3);
            chkPreserveOriginal.AutoSize = false; chkPreserveOriginal.Size = new Size(204, 32); chkValidateOutput.Top = chkPreserveOriginal.Bottom + 3; grpConversionOptions.Height = chkValidateOutput.Bottom + 10; btnApplyConversion.Top = grpConversionOptions.Bottom + 8; btnResetConversion.Top = btnApplyConversion.Bottom + 5;
        }
    }
}
