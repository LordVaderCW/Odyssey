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
using Odyssey.Classes.Systems.ScriptSystem;
using OdysseyDesktop.Services;

namespace OdysseyDesktop.Forms.ToolsMenu
{
    public partial class OdysseyScriptCompilerForm : IDesktopSessionForm
    {
        private sealed class AdvancedSettings
        {
            [Description("Compiler timeout, 1–3600 seconds.")] public int TimeoutSeconds { get; set; } = 120;
            [Description("Exit code representing compiler success.")] public int SuccessExitCode { get; set; }
            [Description("Flags expanded by {optimise}. Configure these for your installed compiler.")] public string OptimiseArguments { get; set; } = "";
            [Description("Flags expanded by {debug}. A sibling NDB is published when produced.")] public string DebugArguments { get; set; } = "";
            [Description("Separate directory retaining source snapshots, compiler outputs and logs.")] public string EvidenceDirectory { get; set; } = DefaultEvidenceDirectory();
        }
        private sealed class QueueRow
        {
            [ReadOnly(true)] public string Name => Path.GetFileName(Input.Path);
            [ReadOnly(true)] public string Source => Input.Path;
            [ReadOnly(true)] public string RelativePath => Input.RelativePath;
            [ReadOnly(true)] public string Status { get; set; } = "Queued";
            [ReadOnly(true)] public string Output { get; set; } = "";
            internal ResourceImportInput Input;
            internal ScriptBatchItem Result;
        }
        private sealed class DiagnosticRow { internal ScriptBatchItem Item; internal ScriptDiagnostic Diagnostic; }
        private DesktopSession session;
        private AdvancedSettings advanced = new AdvancedSettings();
        private readonly List<QueueRow> queue = new List<QueueRow>();
        private readonly List<string> includes = new List<string>();
        private readonly List<DiagnosticRow> diagnostics = new List<DiagnosticRow>();
        private CancellationTokenSource cancellation;
        private int contextVersion;
        private bool updating,closing;
        public Task CurrentBuild { get; private set; }
        public bool IsBusy => cancellation != null;
        public ScriptBatchPlan LastPlan { get; private set; }
        public Action<ScriptSource,int,int,int> OpenScript { get; set; }
        public Func<string[]> RequestScripts { get; set; }
        public Func<string> RequestFolder { get; set; }
        public Func<string> RequestCompiler { get; set; }
        public Func<string> RequestOutput { get; set; }
        public Func<string> RequestIncludeFolder { get; set; }
        public Func<string> RequestReportPath { get; set; }
        public Func<ScriptBatchPlan,bool> ConfirmReplacements { get; set; }
        public Action<string> RevealDirectory { get; set; }
        private static string DefaultEvidenceDirectory() { var path = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory); while (path != null && !path.Name.Equals("Build",StringComparison.OrdinalIgnoreCase)) path = path.Parent; return Path.Combine(path == null ? Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Build") : path.FullName,"Diagnostics","ScriptCompiler"); }
        private string ProfilePath => Path.Combine(Path.GetDirectoryName(session.SettingsPath),"script-compiler.xml");
        private void InitializeSdkForm()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            RequestScripts = () => ofdSourceScripts.ShowDialog(this) == DialogResult.OK ? ofdSourceScripts.FileNames : null;
            RequestFolder = () => fbdSourceDirectory.ShowDialog(this) == DialogResult.OK ? fbdSourceDirectory.SelectedPath : null;
            RequestCompiler = () => ofdCompilerExecutable.ShowDialog(this) == DialogResult.OK ? ofdCompilerExecutable.FileName : null;
            RequestOutput = () => fbdOutputDirectory.ShowDialog(this) == DialogResult.OK ? fbdOutputDirectory.SelectedPath : null;
            RequestIncludeFolder = () => fbdIncludeDirectory.ShowDialog(this) == DialogResult.OK ? fbdIncludeDirectory.SelectedPath : null;
            RequestReportPath = () => sfdBuildReport.ShowDialog(this) == DialogResult.OK ? sfdBuildReport.FileName : null;
            ConfirmReplacements = plan => MessageBox.Show(this,"Replace these compiled outputs? Existing files will receive backups.\r\n\r\n" + String.Join("\r\n",plan.ReplacedFiles.Take(20)) + (plan.ReplacedFiles.Length > 20 ? "\r\n…and " + (plan.ReplacedFiles.Length-20) + " more." : ""),"Review compiled output",MessageBoxButtons.YesNo,MessageBoxIcon.Question) == DialogResult.Yes;
            RevealDirectory = path => Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
            updating = true; cboCompilerBackend.Items.Clear(); cboCompilerBackend.Items.AddRange(new object[] { "Saved SDK compiler profile","Explicit external compiler" }); cboCompilerBackend.SelectedIndex = 1; cboTargetGame.SelectedIndex = 0; cboBuildConfiguration.SelectedIndex = 2; chkOptimiseBytecode.Checked = chkGenerateDebugInformation.Checked = false; prgCompilerSettings.SelectedObject = advanced; updating = false;
            cboCompilerBackend.SelectedIndexChanged += delegate { if (updating) return; if (cboCompilerBackend.SelectedIndex == 0) Run(LoadSavedCompiler); else Log("Choose an installed NWScript compiler and its documented argument template. The SDK launches it without a command shell."); };
            btnBrowseCompiler.Click += delegate { string path = RequestCompiler(); if (path != null) txtCompilerPath.Text = path; }; btnBrowseOutput.Click += delegate { string path = RequestOutput(); if (path != null) txtOutputDirectory.Text = path; };
            cboBuildConfiguration.SelectedIndexChanged += delegate { if (updating || cboBuildConfiguration.SelectedIndex == 2) return; updating = true; chkOptimiseBytecode.Checked = cboBuildConfiguration.SelectedIndex == 1; chkGenerateDebugInformation.Checked = cboBuildConfiguration.SelectedIndex == 0; updating = false; SettingsChanged(); };
            foreach (var box in new[] { chkOptimiseBytecode,chkGenerateDebugInformation }) box.CheckedChanged += delegate { if (!updating) { updating = true; cboBuildConfiguration.SelectedIndex = 2; updating = false; SettingsChanged(); } };
            foreach (var box in new[] { chkWarningsAsErrors,chkContinueOnError,chkValidateBytecode,chkGenerateBuildReport,chkIncludeSubdirectories,chkPreserveDirectoryStructure,chkOverwriteExistingFiles,chkOpenOutputDirectory,chkIncludeGameResources,chkIncludeProjectResources }) box.CheckedChanged += delegate { SettingsChanged(); };
            foreach (var text in new[] { txtCompilerPath,txtCompilerArguments,txtOutputDirectory }) text.TextChanged += delegate { SettingsChanged(); };
            cboTargetGame.SelectedIndexChanged += delegate { if (!updating) { contextVersion++; cancellation?.Cancel(); SettingsChanged(); } };
            prgCompilerSettings.PropertyValueChanged += delegate { SettingsChanged(); };
            tsbAddScripts.Click += delegate { Run(() => { var paths = RequestScripts(); if (paths != null) AddScripts(paths); }); }; tsbAddFolder.Click += async delegate { string path = RequestFolder(); if (path != null) await AddFolderAsync(path); };
            tsbRemoveSelected.Click += delegate { RemoveSelected(); }; mnuQueueRemoveSelected.Click += delegate { RemoveSelected(); }; tsbClearQueue.Click += delegate { ClearQueue(); }; mnuQueueClear.Click += delegate { ClearQueue(); }; mnuQueueMoveUp.Click += delegate { MoveSelected(-1); }; mnuQueueMoveDown.Click += delegate { MoveSelected(1); };
            tsbAddIncludeDirectory.Click += delegate { Run(() => { string path = RequestIncludeFolder(); if (path != null) AddIncludeDirectory(path); }); }; tsbRemoveIncludeDirectory.Click += delegate { var chosen = lvwIncludeDirectories.SelectedItems.Cast<ListViewItem>().Select(r => (string)r.Tag).ToArray(); includes.RemoveAll(chosen.Contains); RenderIncludes(); SettingsChanged(); }; tsbMoveIncludeUp.Click += delegate { MoveInclude(-1); }; tsbMoveIncludeDown.Click += delegate { MoveInclude(1); };
            lvwIncludeDirectories.HideSelection = false; lvwIncludeDirectories.SelectedIndexChanged += delegate { UpdateState(); }; lvwCompilationQueue.HideSelection = false; lvwCompilationQueue.SelectedIndexChanged += delegate { UpdateState(); };
            mnuQueueProperties.Click += delegate { var row = Selected().FirstOrDefault(); tabCompilerSettings.SelectedTab = tpgCompilerSettings; prgCompilerSettings.SelectedObject = row == null ? (object)advanced : row; };
            tabCompilerSettings.SelectedIndexChanged += delegate { if (tabCompilerSettings.SelectedTab == tpgCompilerSettings) prgCompilerSettings.SelectedObject = advanced; };
            mnuQueueOpenScript.Click += delegate { Run(OpenSelectedScript); }; lvwCompilationQueue.DoubleClick += delegate { Run(OpenSelectedScript); };
            mnuQueueOpenSourceLocation.Click += delegate { Run(() => RevealDirectory(Path.GetDirectoryName(Single().Source))); }; mnuQueueOpenOutputLocation.Click += delegate { Run(() => RevealDirectory(Path.GetDirectoryName(Single().Output))); };
            foreach (var button in new ToolStripItem[] { tsbCompileAll }) button.Click += async delegate { await CompileAsync(false); }; tsbCompileSelected.Click += async delegate { await CompileAsync(true); }; mnuQueueCompileSelected.Click += async delegate { await CompileAsync(true); }; btnCompileAll.Click += async delegate { await CompileAsync(false); }; btnCompileSelected.Click += async delegate { await CompileAsync(true); };
            tsbCancelBuild.Click += delegate { CancelBuild(); }; btnCancelBuild.Click += delegate { CancelBuild(); }; btnClose.Click += delegate { Close(); };
            tsbClearOutput.Click += delegate { rtbBuildOutput.Clear(); }; tsbCopyOutput.Click += delegate { Run(() => { if (rtbBuildOutput.TextLength > 0) Clipboard.SetText(rtbBuildOutput.Text); }); };
            tsbSaveOutput.Click += delegate { Run(() => { string path = RequestReportPath(); if (path != null) SaveOutput(path,false); }); }; tsbSaveBuildReport.Click += delegate { Run(() => { string path = RequestReportPath(); if (path != null) SaveOutput(path,true); }); };
            foreach (var toggle in new[] { tsbShowErrors,tsbShowWarnings,tsbShowMessages }) toggle.CheckedChanged += delegate { RenderDiagnostics(); };
            mnuErrorGoToSource.Click += delegate { Run(OpenDiagnostic); }; lvwErrorList.DoubleClick += delegate { Run(OpenDiagnostic); }; lvwErrorList.SelectedIndexChanged += delegate { UpdateState(); };
            mnuErrorCopy.Click += delegate { Run(() => CopyDiagnostics(false)); }; mnuErrorCopyAll.Click += delegate { Run(() => CopyDiagnostics(true)); };
            AllowDrop = lvwCompilationQueue.AllowDrop = true; DragEnter += DragEntered; lvwCompilationQueue.DragEnter += DragEntered; DragDrop += Dropped; lvwCompilationQueue.DragDrop += Dropped;
            FormClosing += delegate(object sender,FormClosingEventArgs e) { if (IsBusy) { CancelBuild(); e.Cancel = true; } else closing = true; }; Disposed += delegate { if (session != null) session.Changed -= SessionChanged; cancellation?.Cancel(); };
            ttpCompiler.SetToolTip(txtCompilerArguments,"Tokens: {input}, {output}, {directory}, {game}, {optimise}, {debug}. Path tokens are quoted automatically; use the compiler's documented syntax.");
            ttpCompiler.SetToolTip(chkValidateBytecode,"Check action IDs against captured nwscript.nss. Basic header, instruction and branch checks always run.");
            ttpCompiler.SetToolTip(chkContinueOnError,"Continue preparing successful scripts after a failure. When cleared, the first failed script stops the queue and withholds all asset outputs; the report can still be saved.");
            RefreshQueue(); RenderIncludes();
        }
        public void BindSession(DesktopSession value) { if (session != null) session.Changed -= SessionChanged; session = value ?? throw new ArgumentNullException(nameof(value)); session.Changed += SessionChanged; updating = true; cboTargetGame.SelectedIndex = (session.CurrentPreferences.CompilerTarget < 0 ? session.GameIndex : session.CurrentPreferences.CompilerTarget)+1; chkOptimiseBytecode.Checked = session.CurrentPreferences.EnableCompilerOptimisation; chkGenerateDebugInformation.Checked = session.CurrentPreferences.GenerateDebugInformation; chkWarningsAsErrors.Checked = session.CurrentPreferences.TreatWarningsAsErrors; updating = false; if (File.Exists(ProfilePath)) Run(() => { LoadSavedCompiler(); updating = true; cboCompilerBackend.SelectedIndex = 0; updating = false; }); }
        private void SessionChanged(object sender,EventArgs args) { contextVersion++; cancellation?.Cancel(); Log("SDK configuration changed. Pending compiler work is cancelled; queued source files are retained."); }
        private void LoadSavedCompiler() { if (session == null || !File.Exists(ProfilePath)) throw new FileNotFoundException("No saved SDK compiler profile exists. Configure the Script Editor compiler, or select Explicit external compiler here."); ConfigureCompiler(ScriptCompilerProfile.Load(ProfilePath)); Log("Loaded saved SDK compiler profile: " + ProfilePath); }
        public void ConfigureCompiler(ScriptCompilerProfile profile)
        { if (IsBusy) throw new InvalidOperationException("Wait for the build to stop."); updating = true; try { txtCompilerPath.Text = profile.Executable; txtCompilerArguments.Text = profile.Arguments; txtOutputDirectory.Text = profile.OutputDirectory ?? ""; advanced.TimeoutSeconds = profile.TimeoutSeconds; advanced.SuccessExitCode = profile.SuccessExitCode; advanced.OptimiseArguments = profile.OptimiseArguments; advanced.DebugArguments = profile.DebugArguments; includes.Clear(); includes.AddRange((profile.IncludeDirectories ?? "").Split(new[] { ';' },StringSplitOptions.RemoveEmptyEntries).Select(p => Path.GetFullPath(p.Trim())).Distinct(StringComparer.OrdinalIgnoreCase)); prgCompilerSettings.SelectedObject = advanced; prgCompilerSettings.Refresh(); } finally { updating = false; } RenderIncludes(); SettingsChanged(); }
        public ScriptBatchOptions CaptureOptions()
        {
            int game = cboTargetGame.SelectedIndex-1;
            return new ScriptBatchOptions { Compiler = new ScriptCompilerProfile { Executable = txtCompilerPath.Text.Trim(),Arguments = txtCompilerArguments.Text,TimeoutSeconds = advanced.TimeoutSeconds,SuccessExitCode = advanced.SuccessExitCode,OptimiseArguments = advanced.OptimiseArguments,DebugArguments = advanced.DebugArguments },GameIndex = game,OutputDirectory = txtOutputDirectory.Text.Trim(),WorkspaceDirectory = advanced.EvidenceDirectory,IncludeDirectories = includes.ToArray(),ProjectDirectory = chkIncludeProjectResources.Checked ? session?.Project?.ProjectDirectory : null,Game = chkIncludeGameResources.Checked && game >= 0 && session != null ? session.App.GetGame(game) : null,Resources = session?.App.Resources,Optimise = chkOptimiseBytecode.Checked,Debug = chkGenerateDebugInformation.Checked,WarningsAsErrors = chkWarningsAsErrors.Checked,ContinueOnError = chkContinueOnError.Checked,ValidateActions = chkValidateBytecode.Checked,GenerateReport = chkGenerateBuildReport.Checked,PreserveDirectories = chkPreserveDirectoryStructure.Checked,Overwrite = chkOverwriteExistingFiles.Checked,EnsureWritableOutput = session == null ? (Action<string>)null : session.EnsureWritableOutput };
        }
        private void SettingsChanged() { if (!updating) UpdateState(); }
        private void CancelBuild() { cancellation?.Cancel(); Log("Stopping build; partial published assets will be restored. Compiler evidence is retained. Close after the operation stops."); }
        private Task Start(Func<CancellationToken,int,Task> work) { if (IsBusy) return CurrentBuild ?? Task.FromResult(0); CurrentBuild = Work(work); return CurrentBuild; }
        private async Task Work(Func<CancellationToken,int,Task> work)
        {
            if (closing || IsDisposed) return; var operation = new CancellationTokenSource(); cancellation = operation; int version = contextVersion; var watch = Stopwatch.StartNew(); erpCompiler.Clear(); UpdateState(); prbBuildProgress.Style = ProgressBarStyle.Marquee;
            try { await work(operation.Token,version); } catch (OperationCanceledException) { PublicationFailed("Cancelled"); Log("Build cancelled. Destination assets were restored; retained evidence is available in compiler settings."); } catch (Exception error) { PublicationFailed("Not published"); erpCompiler.SetError(btnCompileAll,error.Message); Log(error.Message); }
            finally { if (cancellation == operation) cancellation = null; operation.Dispose(); if (!IsDisposed) { prbBuildProgress.Style = ProgressBarStyle.Blocks; stlElapsedTime.Text = "Elapsed: " + watch.Elapsed.ToString(@"hh\:mm\:ss"); RefreshQueue(); UpdateState(); } }
        }
        private void PublicationFailed(string status) { foreach (var row in queue.Where(r => r.Status == "Building" || r.Status == "Prepared")) { row.Status = status; row.Output = ""; } foreach (ListViewItem row in lvwBuildResults.Items) if (row.SubItems[4].Text == "Prepared") row.SubItems[4].Text = status; }
        private bool Current(int version) => !closing && !IsDisposed && version == contextVersion;
        private void Run(Action action) { try { action(); } catch (Exception error) { erpCompiler.SetError(btnCompileAll,error.Message); Log(error.Message); } }
        private void Log(string text) { if (IsDisposed) return; rtbBuildOutput.AppendText(text + Environment.NewLine); if (rtbBuildOutput.TextLength > 200000) rtbBuildOutput.Text = rtbBuildOutput.Text.Substring(rtbBuildOutput.TextLength-150000); stlStatus.Text = text.Split('\r','\n')[0]; stlStatus.ToolTipText = text; }
    }
}
