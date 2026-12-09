// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Odyssey.Classes.Systems.Editor.Textures;

namespace OdysseyDesktop.Forms.EditorMenu
{
    public partial class OdysseyTextureEditorForm
    {
        private CancellationTokenSource batchCancel;
        private bool conversionNeedsCopy;
        public Task CurrentOperation { get; private set; }
        private void InitializeEditing()
        {
            Wire(() => Alpha("invert"), mnuChannelsInvertAlpha); Wire(() => Alpha("opaque"), mnuChannelsRemoveAlpha); Wire(ImportAlpha, mnuChannelsImportAlpha); Wire(ExportAlpha, mnuChannelsExportAlpha);
            btnInvertAlpha.Click += delegate { Run(() => Alpha("invert")); }; btnRemoveAlpha.Click += delegate { Run(() => Alpha("opaque")); }; btnApplyAlphaThreshold.Click += delegate { Run(() => Alpha("threshold")); }; btnImportAlpha.Click += delegate { Run(ImportAlpha); }; btnExportAlpha.Click += delegate { Run(ExportAlpha); };
            Wire(() => { tabInspector.SelectedTab = tpgTXI; tabDiagnostics.SelectedTab = tpgTXISource; }, mnuToolsEditTXI); Wire(LoadTxi, tsbLoadTXISource); Wire(SaveTxi, tsbSaveTXISource); Wire(ApplyTxi, tsbApplyTXISource); Wire(ValidateTxi, tsbValidateTXI);
            btnLoadTXI.Click += delegate { Run(LoadTxi); }; btnSaveTXI.Click += delegate { Run(SaveTxi); }; btnApplyTXI.Click += delegate { Run(ApplyTxi); }; btnResetTXI.Click += delegate { txiPending = false; RefreshDocument(); };
            rtbTXISource.TextChanged += delegate { if (!rendering && Document != null) { txiPending = rtbTXISource.Text != texture.Txi; RefreshTxiProperties(); UpdateState(); } };
            cboOutputFormat.Items.Clear(); cboOutputFormat.Items.AddRange(new object[] { "TPC", "TGA", "DDS", "PNG", "BMP", "JPEG" }); cboEncoding.Items.Clear(); cboEncoding.Items.AddRange(Enum.GetNames(typeof(TextureEncoding))); cboResampling.Items.Clear(); cboResampling.Items.AddRange(new object[] { "Area (alpha-aware)", "Nearest neighbour" }); cboResampling.SelectedIndex = 0;
            nudWidth.Maximum = nudHeight.Maximum = 8192; nudWidth.Minimum = nudHeight.Minimum = 1; nudAlphaThreshold.Maximum = 255; nudAlphaThreshold.Value = 128;
            nudWidth.ValueChanged += delegate { if (!rendering && texture != null && chkMaintainAspectRatio.Checked) { rendering = true; nudHeight.Value = Math.Max(1, Math.Min(8192, Math.Round(nudWidth.Value * texture.Height / texture.Width))); rendering = false; } }; nudHeight.ValueChanged += delegate { if (!rendering && texture != null && chkMaintainAspectRatio.Checked) { rendering = true; nudWidth.Value = Math.Max(1, Math.Min(8192, Math.Round(nudHeight.Value * texture.Width / texture.Height))); rendering = false; } };
            btnApplyConversion.Click += delegate { Run(ApplyConversion); }; btnResetConversion.Click += delegate { ResetConversion(); }; chkValidateOutput.Checked = true; chkValidateOutput.Enabled = false; chkValidateOutput.Text = "Validate output before saving"; chkPreserveOriginal.Text = "Save conversion as separate copy";
            Wire(() => { tabDiagnostics.SelectedTab = tpgHistogram; RefreshHistogram(); }, mnuViewHistogram); Wire(RefreshHistogram, tsbRefreshHistogram); Wire(ExportHistogram, tsbExportHistogram); tscHistogramChannel.SelectedIndexChanged += delegate { if (!rendering) RefreshHistogram(); };
        }
        private void ReplaceBase(TextureLevel level)
        { RequireWritable(); if (texture.IsCube) { Edit(draft => { draft.ReplaceLevel(face, 0, level); if (draft.MipCount > 1) draft.GenerateMipmaps(); }); } else { bool mips = texture.MipCount > 1; Edit(draft => { draft.Faces[0].Clear(); draft.Faces[0].Add(level); if (mips) draft.GenerateMipmaps(); }); } }
        private TextureLevel ChooseImage()
        { ofdImportTexture.Filter = TextureFilter; if (ofdImportTexture.ShowDialog(this) != DialogResult.OK) return null; var input = TextureCodec.Decode(File.ReadAllBytes(ofdImportTexture.FileName), ofdImportTexture.FileName); if (input.IsCube) throw new InvalidOperationException("Export one cube face before using it as an image."); return input.Faces[0][0]; }
        private void ReplaceImage() { RequireWritable(); var level = ChooseImage(); if (level != null) ReplaceBase(level); }
        private void ReplaceMipmap() { RequireWritable(); var level = ChooseImage(); if (level != null) Edit(draft => draft.ReplaceLevel(face, mip, level)); }
        private void ImportCubeFace() { RequireWritable(); if (!texture.IsCube) throw new InvalidOperationException("Open a six-face DDS/TPC cube map first."); var level = ChooseImage(); if (level != null) ReplaceBase(level); }
        private void CropImage() { RequireWritable(); string value = RequestText("Crop base image: x,y,width,height", "0,0," + texture.Width + "," + texture.Height); if (value != null) { int[] values = ParseNumbers(value, 4); Edit(draft => draft.Crop(new Rectangle(values[0], values[1], values[2], values[3]))); } }
        private void Alpha(string operation) { Edit(draft => draft.Alpha(operation, (byte)nudAlphaThreshold.Value)); }
        private void ImportAlpha() { RequireWritable(); var level = ChooseImage(); if (level != null) Edit(draft => draft.ImportAlpha(face, level)); }
        private void ExportAlpha()
        { if (texture == null) return; var level = texture.Faces[face][mip]; using (var bitmap = level.CreateBitmap()) { var copy = TextureLevel.FromBitmap(bitmap); for (int i = 0; i < copy.Pixels.Length; i += 4) { copy.Pixels[i] = copy.Pixels[i + 1] = copy.Pixels[i + 2] = copy.Pixels[i + 3]; copy.Pixels[i + 3] = 255; } sfdAlpha.Filter = "PNG alpha image|*.png"; if (sfdAlpha.ShowDialog(this) == DialogResult.OK) WriteBytes(sfdAlpha.FileName, TextureCodec.EncodeLevel(copy, "PNG", TextureEncoding.Gray)); } }
        private void ExportSelected()
        { if (texture == null) return; sfdExportTexture.Filter = "PNG|*.png|TGA|*.tga|BMP|*.bmp|JPEG|*.jpg"; sfdExportTexture.FileName = Path.GetFileNameWithoutExtension(Document.Name) + "-face" + face + "-mip" + mip + ".png"; if (sfdExportTexture.ShowDialog(this) != DialogResult.OK) return; string format = TextureCodec.FormatFor(sfdExportTexture.FileName); WriteBytes(sfdExportTexture.FileName, TextureCodec.EncodeLevel(texture.Faces[face][mip], format, TextureEncoding.RGBA)); Log("Exported this selected image only. Use Save As for the complete texture and TXI package."); }
        private void LoadTxi() { RequireWritable(); ofdTXI.Filter = "Texture information|*.txi"; if (ofdTXI.ShowDialog(this) == DialogResult.OK) { if (new FileInfo(ofdTXI.FileName).Length > 1048576) throw new InvalidDataException("TXI exceeds 1 MiB."); rtbTXISource.Text = Encoding.GetEncoding(1252).GetString(File.ReadAllBytes(ofdTXI.FileName)).TrimEnd('\0'); } }
        private void SaveTxi() { if (Document == null) return; CommitTxi(); sfdTXI.Filter = "Texture information|*.txi"; sfdTXI.FileName = Path.ChangeExtension(Document.Name, ".txi"); if (sfdTXI.ShowDialog(this) == DialogResult.OK) WriteBytes(sfdTXI.FileName, Document.GetTxiBytes()); }
        private void ValidateTxi() { var errors = TextureTxi.Validate(rtbTXISource.Text); if (errors.Count > 0) throw new InvalidDataException(String.Join("\r\n", errors)); Log("TXI scalar checks passed. Unknown directives are preserved; shaders are not executed."); }
        private void CommitTxi() { if (!txiPending) return; RequireWritable(); ValidateTxi(); string source = rtbTXISource.Text; Document.Apply(draft => draft.Txi = source); txiPending = false; texture = Document.Read(); }
        private void ApplyTxi() { CommitTxi(); RefreshDocument(); }
        private void RefreshTxiProperties() { prgTXIProperties.SelectedObject = new TxiProperties(this); }
        private void ResetConversion()
        { if (texture == null) return; bool prior = rendering; rendering = true; try { cboOutputFormat.SelectedItem = texture.Format; cboEncoding.SelectedItem = texture.Encoding.ToString(); nudWidth.Value = texture.Width; nudHeight.Value = texture.Height; chkPreserveAlpha.Checked = chkPreserveTXI.Checked = true; chkGenerateMipmaps.Checked = texture.MipCount > 1; } finally { rendering = prior; } }
        private sealed class Conversion
        {
            internal string Format; internal TextureEncoding Encoding; internal int Width, Height; internal bool Nearest, Alpha, Txi, Mips;
            internal void Apply(TextureData draft) { if (draft.Width != Width || draft.Height != Height) draft.Resize(Width, Height, Nearest); if (!Alpha) draft.Alpha("opaque", 0); if (!Txi) draft.Txi = ""; draft.Format = Format; draft.Encoding = Encoding; if (Mips) draft.GenerateMipmaps(); else draft.RemoveMipmaps(); }
        }
        private Conversion ReadConversion() { if (cboOutputFormat.SelectedItem == null || cboEncoding.SelectedItem == null) throw new InvalidOperationException("Choose an output format and encoding."); return new Conversion { Format = cboOutputFormat.Text, Encoding = (TextureEncoding)Enum.Parse(typeof(TextureEncoding), cboEncoding.Text), Width = (int)nudWidth.Value, Height = (int)nudHeight.Value, Nearest = cboResampling.SelectedIndex == 1, Alpha = chkPreserveAlpha.Checked, Txi = chkPreserveTXI.Checked, Mips = chkGenerateMipmaps.Checked }; }
        private void ApplyConversion()
        {
            RequireWritable(); CommitTxi(); var options = ReadConversion(); bool copy = chkPreserveOriginal.Checked; var preview = Document.Read(); options.Apply(preview); TextureCodec.Encode(preview, options.Format);
            if ((options.Encoding == TextureEncoding.DXT1 || options.Encoding == TextureEncoding.DXT5 || options.Format == "JPEG" || !options.Alpha || !options.Txi) && !ConfirmAction("Apply this conversion to the editing buffer? DXT/JPEG are lossy; unchecked preservation options remove their data. Undo remains available.")) return;
            Document.Apply(options.Apply); conversionNeedsCopy |= copy; RefreshDocument(); Log("Conversion applied to the buffer. Save publishes output; basic DXT compression should be reviewed visually.");
        }
        private void BatchConvert()
        {
            if (batchCancel != null || session == null) return; var options = ReadConversion(); using (var input = new OpenFileDialog { Filter = TextureFilter, Multiselect = true }) using (var output = new FolderBrowserDialog { Description = "Choose a parent folder for a new texture batch" }) {
                if (input.ShowDialog(this) != DialogResult.OK || output.ShowDialog(this) != DialogResult.OK) return; string root = Path.Combine(output.SelectedPath, "TextureBatch-" + Guid.NewGuid().ToString("N")); session.EnsureWritableOutput(Path.Combine(root, "output.tpc")); string[] paths = input.FileNames; int game = Document == null ? session.GameIndex : Document.GameIndex; batchCancel = new CancellationTokenSource(); CurrentOperation = RunBatch(paths, root, game, options, batchCancel.Token); UpdateState();
            }
        }
        private async Task RunBatch(string[] paths, string root, int game, Conversion options, CancellationToken cancel)
        { try { var results = await Task.Run(() => TextureBatchConverter.Convert(paths, root, options.Format, game, options.Apply, cancel)); foreach (string result in results) Log(result); } catch (Exception error) { Report(error); } finally { batchCancel.Dispose(); batchCancel = null; UpdateState(); } }
        private void ValidateTexture()
        { if (Document == null) return; CommitTxi(); lvwValidation.Items.Clear(); var report = Document.Validate(); foreach (string line in report.Errors) lvwValidation.Items.Add(new ListViewItem(new[] { "Error", "Structure", Document.Name, line })); foreach (string line in report.Warnings) lvwValidation.Items.Add(new ListViewItem(new[] { "Warning", "Output", Document.Name, line })); foreach (string line in report.Checks.Concat(report.SkippedChecks)) lvwValidation.Items.Add(new ListViewItem(new[] { "Info", "Scope", Document.Name, line })); foreach (string line in TextureTxi.Validate(texture.Txi)) lvwValidation.Items.Add(new ListViewItem(new[] { "Error", "TXI", Document.Name, line })); tabDiagnostics.SelectedTab = tpgValidation; }
        private void ExportReport() { ValidateTexture(); sfdReport.Filter = "Text report|*.txt"; if (sfdReport.ShowDialog(this) == DialogResult.OK) WriteBytes(sfdReport.FileName, Encoding.UTF8.GetBytes(String.Join(Environment.NewLine, lvwValidation.Items.Cast<ListViewItem>().Select(row => String.Join(" | ", row.SubItems.Cast<ListViewItem.ListViewSubItem>().Select(item => item.Text)))))); }
        private void ExportHistogram() { if (texture == null) return; var values = texture.Histogram(face, mip); var csv = new StringBuilder("Value,Red,Green,Blue,Alpha\r\n"); for (int i = 0; i < 256; i++) csv.AppendLine(i + "," + String.Join(",", values.Select(channel => channel[i]))); using (var save = new SaveFileDialog { Filter = "CSV histogram|*.csv" }) if (save.ShowDialog(this) == DialogResult.OK) WriteBytes(save.FileName, Encoding.UTF8.GetBytes(csv.ToString())); }
        private sealed class TextureProperties
        {
            private readonly OdysseyTextureEditorForm form; internal TextureProperties(OdysseyTextureEditorForm value) { form = value; }
            public string Format { get { return form.texture.Format; } } public string Encoding { get { return form.texture.Encoding.ToString(); } } public int Width { get { return form.texture.Width; } } public int Height { get { return form.texture.Height; } } public int Faces { get { return form.texture.Faces.Count; } } public int MipLevels { get { return form.texture.MipCount; } } public long DecodedBytes { get { return form.texture.PixelBytes; } }
            [Description("TPC header alpha-test value. Other formats do not store it.")] public float AlphaTest { get { return form.texture.AlphaTest; } set { if (form.texture.Format != "TPC") throw new InvalidOperationException("Alpha Test is stored only in TPC. Convert to TPC before editing this header value."); form.Edit(draft => draft.AlphaTest = value); } }
        }
        private sealed class TxiProperties
        {
            private readonly OdysseyTextureEditorForm form; internal TxiProperties(OdysseyTextureEditorForm value) { form = value; }
            private string Get(string name) { return TextureTxi.Get(form.rtbTXISource.Text, name); } private void Set(string name, string value) { form.RequireWritable(); form.rtbTXISource.Text = TextureTxi.Set(form.rtbTXISource.Text, name, value); }
            public string EnvironmentMap { get { return Get("envmaptexture"); } set { Set("envmaptexture", value); } } public string BumpMap { get { return Get("bumpmaptexture"); } set { Set("bumpmaptexture", value); } } public string Blending { get { return Get("blending"); } set { Set("blending", value); } } public string ProcedureType { get { return Get("proceduretype"); } set { Set("proceduretype", value); } } public string FramesAcross { get { return Get("numx"); } set { Set("numx", value); } } public string FramesDown { get { return Get("numy"); } set { Set("numy", value); } } public string FramesPerSecond { get { return Get("fps"); } set { Set("fps", value); } } public string Decal { get { return Get("decal"); } set { Set("decal", value); } }
        }
    }
}
