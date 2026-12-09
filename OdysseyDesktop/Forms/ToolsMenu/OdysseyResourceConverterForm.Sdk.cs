// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Odyssey.Classes.Systems.Resources;
using OdysseyDesktop.Services;

namespace OdysseyDesktop.Forms.ToolsMenu
{
    public partial class OdysseyResourceConverterForm : IDesktopSessionForm
    {
        private sealed class QueueRow
        {
            [ReadOnly(true)] public string Name { get { return Path.GetFileName(Input.Path); } }
            [ReadOnly(true)] public string Source { get { return Input.Path; } }
            [ReadOnly(true)] public string RelativePath { get { return Input.RelativePath; } }
            [ReadOnly(true)] public string Category { get { return ResourceConversionService.CategoryFor(Source); } }
            [ReadOnly(true)] public long Bytes { get; set; }
            [ReadOnly(true)] public string Status { get; set; }
            [ReadOnly(true)] public string Output { get; set; }
            internal ResourceImportInput Input;
            public override string ToString() => Name;
        }
        private sealed class ModelSettings
        {
            [Description("Full path to a local MDLOps 1.0.2-compatible executable, used only for model compilation/decompilation.")] public string Executable { get; set; } = "";
            [Description("Retained isolated model conversion inputs, output and log files.")] public string EvidenceDirectory { get; set; } = "";
            [Description("Optional folder containing explicit MDL/MDX supermodel dependencies.")] public string DependencyDirectory { get; set; } = "";
            [Description("Maximum external conversion duration, 1–3600 seconds.")] public int TimeoutSeconds { get; set; } = 120;
        }
        private DesktopSession session;
        private readonly List<QueueRow> queue = new List<QueueRow>();
        private ModelSettings modelSettings = new ModelSettings();
        private CancellationTokenSource cancellation;
        private int contextVersion;
        private bool updating,closing;
        public Task CurrentOperation { get; private set; }
        public bool IsBusy => cancellation != null;
        public ResourceConversionPlan LastPlan { get; private set; }
        public Func<ResourceOpenRequest,bool> OpenResource { get; set; }
        public Func<string[]> RequestFiles { get; set; }
        public Func<string> RequestFolder { get; set; }
        public Func<string> RequestOutput { get; set; }
        public Func<bool,string> RequestPresetPath { get; set; }
        public Func<string> RequestReportPath { get; set; }
        public Func<ResourceConversionPlan,bool> ConfirmReplacements { get; set; }
        public Action<string> RevealDirectory { get; set; }
        private void InitializeSdkForm()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            RequestFiles = () => ofdSourceResources.ShowDialog(this) == DialogResult.OK ? ofdSourceResources.FileNames : null;
            RequestFolder = () => fbdSourceDirectory.ShowDialog(this) == DialogResult.OK ? fbdSourceDirectory.SelectedPath : null;
            RequestOutput = () => fbdOutputDirectory.ShowDialog(this) == DialogResult.OK ? fbdOutputDirectory.SelectedPath : null;
            ofdConversionPreset.Filter = sfdConversionPreset.Filter = "Odyssey conversion preset (*.xml)|*.xml";
            RequestPresetPath = save => save ? (sfdConversionPreset.ShowDialog(this) == DialogResult.OK ? sfdConversionPreset.FileName : null) : (ofdConversionPreset.ShowDialog(this) == DialogResult.OK ? ofdConversionPreset.FileName : null);
            RequestReportPath = () => sfdConversionReport.ShowDialog(this) == DialogResult.OK ? sfdConversionReport.FileName : null;
            ConfirmReplacements = plan => MessageBox.Show(this,"Replace these conversion outputs? Existing contents will receive backups.\r\n\r\n" + String.Join("\r\n",plan.ReplacedFiles.Take(20)) + (plan.ReplacedFiles.Length > 20 ? "\r\n…and " + (plan.ReplacedFiles.Length-20) + " more." : ""),"Review converted outputs",MessageBoxButtons.YesNo,MessageBoxIcon.Question) == DialogResult.Yes;
            RevealDirectory = path => Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
            updating = true; cboResourceCategory.Items.Clear(); cboResourceCategory.Items.AddRange(new object[] { "Auto","Texture","Model","Walkmesh","GFF","Table","TLK","Audio","Layout","Archive" });
            cboSourceGame.Items.Clear(); cboTargetGame.Items.Clear(); var games = new object[] { "Unspecified","Knights of the Old Republic","Knights of the Old Republic II" }; cboSourceGame.Items.AddRange(games); cboTargetGame.Items.AddRange(games); updating = false;
            tsbAddFiles.Click += delegate { Run(() => { var paths = RequestFiles(); if (paths != null) AddFiles(paths); }); }; tsbAddFolder.Click += async delegate { string path = RequestFolder(); if (path != null) await AddFolderAsync(path); };
            tsbRemoveSelected.Click += delegate { RemoveSelected(); }; mnuQueueRemoveSelected.Click += delegate { RemoveSelected(); }; tsbClearQueue.Click += delegate { ClearQueue(); }; mnuQueueClear.Click += delegate { ClearQueue(); };
            mnuQueueMoveUp.Click += delegate { MoveSelected(-1); }; mnuQueueMoveDown.Click += delegate { MoveSelected(1); };
            mnuQueueOpenSource.Click += delegate { Run(OpenSource); }; lvwConversionQueue.DoubleClick += delegate { Run(OpenSource); };
            mnuQueueOpenSourceLocation.Click += delegate { Run(() => RevealDirectory(Path.GetDirectoryName(Single().Source))); }; mnuQueueOpenOutputLocation.Click += delegate { Run(() => RevealDirectory(Path.GetDirectoryName(Single().Output))); };
            mnuQueueCopyPath.Click += delegate { Run(() => { if (Selected().Length > 0) Clipboard.SetText(String.Join(Environment.NewLine,Selected().Select(r => r.Source))); }); }; mnuQueueProperties.Click += delegate { ShowProperties(); prgConversionSettings.Focus(); };
            lvwConversionQueue.HideSelection = false; lvwConversionQueue.SelectedIndexChanged += delegate { if (!updating) ShowProperties(); UpdateState(); };
            cboSelectedResource.SelectedIndexChanged += delegate { if (updating) return; if (cboSelectedResource.SelectedItem is QueueRow) SelectRow((QueueRow)cboSelectedResource.SelectedItem); else prgConversionSettings.SelectedObject = modelSettings; };
            cboResourceCategory.SelectedIndexChanged += delegate { if (!updating) { PopulateFormats(null); SettingsChanged(); } };
            foreach (var combo in new[] { cboSourceFormat,cboTargetFormat,cboSourceGame,cboTargetGame }) combo.SelectedIndexChanged += delegate { SettingsChanged(); };
            foreach (var box in new[] { chkPreserveDirectoryStructure,chkOverwriteExistingFiles,chkValidateOutput,chkContinueOnError,chkIncludeSubdirectories,chkPreserveSourceFiles,chkCreateConversionReport,chkOpenOutputDirectory }) box.CheckedChanged += delegate { SettingsChanged(); };
            txtOutputDirectory.TextChanged += delegate { SettingsChanged(); }; prgConversionSettings.PropertyValueChanged += delegate { SettingsChanged(); };
            cboConversionPreset.SelectedIndexChanged += delegate { if (!updating && cboConversionPreset.SelectedIndex == 0) ApplyOptions(new ResourceConversionOptions()); };
            tsbResetSettings.Click += delegate { ApplyOptions(new ResourceConversionOptions()); };
            tsbLoadPreset.Click += delegate { Run(() => { string path = RequestPresetPath(false); if (path != null) LoadPreset(path); }); }; tsbSavePreset.Click += delegate { Run(() => { string path = RequestPresetPath(true); if (path != null) SavePreset(path); }); };
            btnBrowseOutput.Click += delegate { string path = RequestOutput(); if (path != null) txtOutputDirectory.Text = path; };
            btnConvertAll.Click += async delegate { await ConvertAsync(false); }; btnConvertSelected.Click += async delegate { await ConvertAsync(true); }; mnuQueueConvertSelected.Click += async delegate { await ConvertAsync(true); };
            btnCancelOperation.Click += delegate { cancellation?.Cancel(); Log("Cancellation requested. Published batch outputs will be restored; model process evidence is retained."); }; btnClose.Click += delegate { Close(); };
            tsbClearOutput.Click += delegate { rtbOutput.Clear(); }; tsbSaveOutput.Click += delegate { Run(() => { string path = RequestReportPath(); if (path != null) SaveOutput(path); }); };
            AllowDrop = lvwConversionQueue.AllowDrop = true; DragEnter += DragEntered; lvwConversionQueue.DragEnter += DragEntered; DragDrop += Dropped; lvwConversionQueue.DragDrop += Dropped;
            FormClosing += delegate(object sender,FormClosingEventArgs e) { if (IsBusy) { cancellation.Cancel(); e.Cancel = true; Log("Stopping conversion. Close again when the operation has finished."); } else closing = true; };
            Disposed += delegate { if (session != null) session.Changed -= SessionChanged; cancellation?.Cancel(); };
            ttpConverter.SetToolTip(chkPreserveSourceFiles,"Keep conversion outputs separate from every source/companion. When disabled, same-resource replacement is allowed with backup; differently named sources are never deleted.");
            ttpConverter.SetToolTip(cboTargetGame,"Format conversion does not remap game table IDs, scripts or resource references. Different explicit source/target games are rejected.");
            ttpConverter.SetToolTip(cboResourceCategory,"GFF includes dialogue and structured game resources. XML, JSON and CSV use the chosen target family to resolve ambiguous extensions.");
            ApplyOptions(new ResourceConversionOptions()); RefreshQueue();
        }
        public void BindSession(DesktopSession value) { if (session != null) session.Changed -= SessionChanged; session = value ?? throw new ArgumentNullException(nameof(value)); session.Changed += SessionChanged; if (queue.Count == 0) { updating = true; cboSourceGame.SelectedIndex = session.GameIndex+1; cboTargetGame.SelectedIndex = session.GameIndex+1; updating = false; } }
        private void SessionChanged(object sender,EventArgs args) { contextVersion++; cancellation?.Cancel(); LastPlan = null; Log("SDK context changed; any pending conversion is cancelled. Existing source files remain queued."); }
        private void PopulateFormats(string target)
        {
            bool wasUpdating = updating; updating = true; string category = cboResourceCategory.SelectedItem as string ?? "Auto",source = cboSourceFormat.SelectedItem as string; cboTargetFormat.Items.Clear(); cboTargetFormat.Items.AddRange(ResourceConversionService.Targets.Where(t => category == "Auto" || t.StartsWith(category + ":",StringComparison.Ordinal)).Cast<object>().ToArray()); cboTargetFormat.SelectedIndex = target != null && cboTargetFormat.Items.Contains(target) ? cboTargetFormat.Items.IndexOf(target) : 0;
            cboSourceFormat.Items.Clear(); cboSourceFormat.Items.Add("Auto"); var extensions = new[] { "tpc","tga","dds","png","jpg","jpeg","bmp","mdl","ascii","wok","pwk","dwk","bwm","gff","utc","uti","utp","utd","utm","uts","utt","utw","ute","are","git","ifo","dlg","jrl","fac","gui","bic","2da","tlk","mod","erf","rim","sav","hak","wav","mp3","mp2","mp1","ogg","lyt","xml","json","csv","tsv" };
            cboSourceFormat.Items.AddRange(extensions.Where(ext => category == "Auto" || ResourceConversionService.CategoryFor("source." + ext) == category || new[] { "xml","json","csv" }.Contains(ext)).Cast<object>().ToArray()); cboSourceFormat.SelectedIndex = source != null && cboSourceFormat.Items.Contains(source) ? cboSourceFormat.Items.IndexOf(source) : 0; updating = wasUpdating;
        }
        public ResourceConversionOptions CaptureOptions() => new ResourceConversionOptions { Category = cboResourceCategory.Text,SourceFormat = cboSourceFormat.Text,Target = cboTargetFormat.Text,Directory = txtOutputDirectory.Text.Trim(),SourceGame = cboSourceGame.SelectedIndex-1,TargetGame = cboTargetGame.SelectedIndex-1,PreserveDirectories = chkPreserveDirectoryStructure.Checked,Overwrite = chkOverwriteExistingFiles.Checked,Validate = chkValidateOutput.Checked,ContinueOnError = chkContinueOnError.Checked,Recursive = chkIncludeSubdirectories.Checked,PreserveSources = chkPreserveSourceFiles.Checked,GenerateReport = chkCreateConversionReport.Checked,OpenDirectory = chkOpenOutputDirectory.Checked,ModelExecutable = modelSettings.Executable,ModelBuildDirectory = modelSettings.EvidenceDirectory,ModelDependencyDirectory = modelSettings.DependencyDirectory,ModelTimeoutSeconds = modelSettings.TimeoutSeconds,EnsureWritableOutput = session == null ? (Action<string>)null : session.EnsureWritableOutput };
        public void ApplyOptions(ResourceConversionOptions options)
        {
            if (IsBusy) throw new InvalidOperationException("Wait for conversion to stop before changing settings."); if (options == null || !cboResourceCategory.Items.Contains(options.Category) || !ResourceConversionService.Targets.Contains(options.Target) || options.SourceGame < -1 || options.SourceGame > 1 || options.TargetGame < -1 || options.TargetGame > 1) throw new ArgumentException("Invalid conversion settings."); updating = true;
            try { cboResourceCategory.SelectedItem = options.Category; PopulateFormats(options.Target); if (!cboSourceFormat.Items.Contains(options.SourceFormat)) cboSourceFormat.Items.Add(options.SourceFormat); cboSourceFormat.SelectedItem = options.SourceFormat; cboSourceGame.SelectedIndex = options.SourceGame+1; cboTargetGame.SelectedIndex = options.TargetGame+1; txtOutputDirectory.Text = options.Directory; chkPreserveDirectoryStructure.Checked = options.PreserveDirectories; chkOverwriteExistingFiles.Checked = options.Overwrite; chkValidateOutput.Checked = options.Validate; chkContinueOnError.Checked = options.ContinueOnError; chkIncludeSubdirectories.Checked = options.Recursive; chkPreserveSourceFiles.Checked = options.PreserveSources; chkCreateConversionReport.Checked = options.GenerateReport; chkOpenOutputDirectory.Checked = options.OpenDirectory; modelSettings = new ModelSettings { Executable = options.ModelExecutable,EvidenceDirectory = options.ModelBuildDirectory,DependencyDirectory = options.ModelDependencyDirectory,TimeoutSeconds = options.ModelTimeoutSeconds }; cboConversionPreset.SelectedIndex = 0; }
            finally { updating = false; } LastPlan = null; RefreshQueue();
        }
        public void SavePreset(string path) { if (session == null) throw new InvalidOperationException("Bind an SDK session before saving settings."); ResourceConversionService.SavePreset(path,CaptureOptions()); Log("Saved XML conversion preset: " + path); }
        public void LoadPreset(string path) { ApplyOptions(ResourceConversionService.LoadPreset(path)); updating = true; cboConversionPreset.SelectedIndex = 1; updating = false; Log("Loaded XML preset: " + path + ". Queue contents are unchanged."); }
        private void SettingsChanged() { if (updating) return; updating = true; cboConversionPreset.SelectedIndex = 1; updating = false; LastPlan = null; RefreshQueue(); }
        private Task Start(Func<CancellationToken,int,Task> work) { if (IsBusy) return CurrentOperation ?? Task.FromResult(0); CurrentOperation = Work(work); return CurrentOperation; }
        private async Task Work(Func<CancellationToken,int,Task> work)
        {
            if (closing || IsDisposed) return; var operation = new CancellationTokenSource(); cancellation = operation; int version = contextVersion; var watch = Stopwatch.StartNew(); erpConverter.Clear(); UpdateState(); stpConversionProgress.Style = ProgressBarStyle.Marquee;
            try { await work(operation.Token,version); } catch (OperationCanceledException) { PublicationFailed("Cancelled"); Log("Conversion cancelled. Partial destination writes were restored; model diagnostics are retained."); } catch (Exception error) { if (!IsDisposed) { PublicationFailed("Not published"); erpConverter.SetError(btnConvertAll,error.Message); Log(error.Message); } }
            finally { if (cancellation == operation) cancellation = null; operation.Dispose(); if (!IsDisposed) { stpConversionProgress.Style = ProgressBarStyle.Blocks; stlElapsedTime.Text = "Elapsed: " + watch.Elapsed.ToString(@"hh\:mm\:ss"); RefreshQueue(); } }
        }
        private void PublicationFailed(string status) { foreach (var row in queue.Where(r => r.Status == "Preparing" || r.Status == "Prepared")) { row.Status = status; row.Output = ""; } foreach (ListViewItem row in lvwConversionResults.Items) if (row.SubItems[4].Text == "Prepared") row.SubItems[4].Text = status; }
        private bool Current(int version) => !closing && !IsDisposed && version == contextVersion;
        private void Run(Action action) { try { action(); } catch (Exception error) { erpConverter.SetError(btnConvertAll,error.Message); Log(error.Message); } }
        private void Log(string text) { if (IsDisposed) return; rtbOutput.AppendText(text + Environment.NewLine); if (rtbOutput.TextLength > 200000) rtbOutput.Text = rtbOutput.Text.Substring(rtbOutput.TextLength-150000); stlStatus.Text = text.Split('\r','\n')[0]; stlStatus.ToolTipText = text; }
        public void SaveOutput(string path) { if (session == null) throw new InvalidOperationException("Bind an SDK session first."); session.EnsureWritableOutput(path); ResourceFileWriter.Write(path,new UTF8Encoding(false).GetBytes(rtbOutput.Text),true,true); }
    }
}
