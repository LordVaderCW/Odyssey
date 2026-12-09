// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Odyssey.Classes.Systems.Resources;
using OdysseyDesktop.Services;

namespace OdysseyDesktop.Forms.ResourceMenu
{
    public partial class OdysseyImportResourceForm : IDesktopSessionForm
    {
        private DesktopSession session;
        private CancellationTokenSource cancellation;
        private bool closing,updating;
        private int contextVersion;
        public Task CurrentOperation { get; private set; }
        public bool IsBusy => cancellation != null;
        public ResourceImportPlan LastPlan { get; private set; }
        public Func<string[]> RequestSourceFiles { get; set; }
        public Func<string> RequestSourceDirectory { get; set; }
        public Func<bool,string> RequestDestination { get; set; }
        public Func<ResourceImportPlan,bool> ConfirmReplacements { get; set; }
        public Action<string> OpenLocation { get; set; }
        private void InitializeSdkForm()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            cboTargetGame.SelectedIndex = cboDestinationType.SelectedIndex = cboConflictResolution.SelectedIndex = 0;
            RequestSourceFiles = () => ofdImportResources.ShowDialog(this) == DialogResult.OK ? ofdImportResources.FileNames : null;
            RequestSourceDirectory = () => fbdSourceDirectory.ShowDialog(this) == DialogResult.OK ? fbdSourceDirectory.SelectedPath : null;
            RequestDestination = archive => { if (!archive) return fbdDestinationDirectory.ShowDialog(this) == DialogResult.OK ? fbdDestinationDirectory.SelectedPath : null; using (var dialog = new SaveFileDialog { Filter = "Resource archives|*.mod;*.rim;*.erf;*.hak;*.sav",OverwritePrompt = false,FileName = txtDestinationPath.Text }) return dialog.ShowDialog(this) == DialogResult.OK ? dialog.FileName : null; };
            ConfirmReplacements = plan => MessageBox.Show(this,"The prepared import will update these existing files:\r\n\r\n" + String.Join("\r\n",plan.ReplacedFiles.Take(20)) + (plan.ReplacedFiles.Length > 20 ? "\r\n…and " + (plan.ReplacedFiles.Length-20) + " more." : "") + "\r\n\r\nContinue with this import?","Review import replacements",MessageBoxButtons.YesNo,MessageBoxIcon.Question) == DialogResult.Yes;
            OpenLocation = path => Process.Start(new ProcessStartInfo("explorer.exe","/select,\"" + path + "\"") { UseShellExecute = true });
            tsbAddFiles.Click += delegate { Run(() => { var files = RequestSourceFiles(); if (files != null) AddFiles(files); }); };
            tsbAddDirectory.Click += async delegate { string path = RequestSourceDirectory(); if (path != null) await AddDirectoryAsync(path); };
            tsbRemoveSelected.Click += delegate { RemoveSelected(); }; mnuQueueRemove.Click += delegate { RemoveSelected(); };
            tsbClearAll.Click += delegate { if (!IsBusy) { lvwImportQueue.Items.Clear(); UpdateState(); } };
            tsbValidateResources.Click += async delegate { await ValidateAsync(false); }; mnuQueueValidate.Click += async delegate { await ValidateAsync(true); };
            btnImportResources.Click += async delegate { await ImportAsync(); }; btnStopImport.Click += delegate { cancellation?.Cancel(); Log("Stopping; any partially written import will be rolled back."); };
            btnClose.Click += delegate { Close(); };
            btnBrowseDestination.Click += delegate { Run(() => { string path = RequestDestination(cboDestinationType.SelectedIndex == 4); if (path != null) txtDestinationPath.Text = path; }); };
            cboDestinationType.SelectedIndexChanged += delegate { UpdateDestination(); }; cboTargetGame.SelectedIndexChanged += delegate { UpdateDestination(); };
            txtDestinationPath.TextChanged += delegate { PreviewDestinations(); }; chkOrganiseByType.CheckedChanged += delegate { PreviewDestinations(); }; chkPreserveDirectoryStructure.CheckedChanged += delegate { PreviewDestinations(); };
            mnuQueueCheckSelected.Click += delegate { CheckRows(true,true); }; mnuQueueUncheckSelected.Click += delegate { CheckRows(true,false); }; mnuQueueCheckAll.Click += delegate { CheckRows(false,true); }; mnuQueueUncheckAll.Click += delegate { CheckRows(false,false); };
            mnuQueueSelectAll.Click += delegate { foreach (ListViewItem row in lvwImportQueue.Items) row.Selected = true; };
            mnuQueueCopyPath.Click += delegate { Run(() => { string text = String.Join(Environment.NewLine,lvwImportQueue.SelectedItems.Cast<ListViewItem>().Select(r => ((ResourceImportInput)r.Tag).Path)); if (text.Length > 0) Clipboard.SetText(text); }); };
            mnuQueueOpenLocation.Click += delegate { Run(() => { string path = Single().Path; if (!File.Exists(path)) throw new FileNotFoundException("Source no longer exists.",path); OpenLocation(path); }); };
            mnuQueueProperties.Click += delegate { Run(() => { var input = Single(); var file = new FileInfo(input.Path); Log(input.Path + "\r\nRelative path: " + input.RelativePath + "\r\n" + file.Length + " bytes; modified " + file.LastWriteTimeUtc.ToString("u") + "."); }); };
            lvwImportQueue.HideSelection = false; lvwImportQueue.SelectedIndexChanged += delegate { UpdateState(); }; lvwImportQueue.ItemChecked += delegate { UpdateState(); };
            lvwImportQueue.AllowDrop = true; lvwImportQueue.DragEnter += delegate(object sender,DragEventArgs e) { e.Effect = !IsBusy && e.Data.GetDataPresent(DataFormats.FileDrop) ? DragDropEffects.Copy : DragDropEffects.None; };
            lvwImportQueue.DragDrop += async delegate(object sender,DragEventArgs e) { foreach (string path in (string[])e.Data.GetData(DataFormats.FileDrop)) { if (Directory.Exists(path)) await AddDirectoryAsync(path); else Run(() => AddFiles(new[] { path })); } };
            FormClosing += delegate { closing = true; cancellation?.Cancel(); }; Disposed += delegate { if (session != null) session.Changed -= SessionChanged; };
            lblImportStatus.AutoSize = false; lblImportStatus.AutoEllipsis = true; lblImportStatus.Width = 570; lblImportStatus.Height = 18;
            ttpImport.SetToolTip(chkValidateResources,"Checks supported signatures and GFF structure. Missing format checks are reported; passing does not prove in-game safety.");
            ttpImport.SetToolTip(chkOrganiseByType,"Loose output is grouped by extension, for example UTC/file.utc. Game destinations and archives require flat names.");
            ttpImport.SetToolTip(cboConflictResolution,"Rename changes filenames only; embedded names and references are not rewritten.");
            UpdateState();
        }
        public void BindSession(DesktopSession value) { if (session != null) session.Changed -= SessionChanged; session = value ?? throw new ArgumentNullException(nameof(value)); session.Changed += SessionChanged; chkValidateResources.Checked = session.CurrentPreferences.ValidateImportedResources; cboConflictResolution.SelectedIndex = session.CurrentPreferences.ResourceConflictAction; SessionChanged(this,EventArgs.Empty); }
        private void SessionChanged(object sender,EventArgs args) { contextVersion++; cancellation?.Cancel(); LastPlan = null; cboTargetGame.SelectedIndex = session.GameIndex+1; UpdateDestination(); if (IsBusy) Log("SDK context changed. The pending operation has been cancelled."); }
        private void UpdateDestination()
        {
            if (updating) return; updating = true;
            try {
                int type = cboDestinationType.SelectedIndex,game = cboTargetGame.SelectedIndex-1;
                if (type == 0) { var project = session?.Project; string root = project?.ProjectDirectory; if (project != null && !String.IsNullOrWhiteSpace(project.Project.ModManifestPath)) root = Path.GetDirectoryName(Path.GetFullPath(Path.Combine(project.ProjectDirectory,project.Project.ModManifestPath))); txtDestinationPath.Text = root == null ? "" : Path.Combine(root,"Resources"); }
                else if (type == 1 || type == 2) txtDestinationPath.Text = session == null || game < 0 ? "" : type == 1 ? session.App.GetGame(game).OverridePath : session.App.GetGame(game).ModulesPath;
                txtDestinationPath.ReadOnly = type < 3; bool flat = type == 1 || type == 2 || type == 4;
                if (flat) { chkOrganiseByType.Checked = false; chkPreserveDirectoryStructure.Checked = false; }
                if (type == 1 || type == 2) chkBackupExisting.Checked = true;
                UpdateState(); PreviewDestinations();
            } finally { updating = false; }
        }
        public void AddFiles(IEnumerable<string> paths) { if (IsBusy) throw new InvalidOperationException("Wait for the current operation."); AddInputs(paths.Select(p => new ResourceImportInput(p)).ToArray()); }
        private void AddInputs(IEnumerable<ResourceImportInput> inputs)
        {
            var existing = new HashSet<string>(lvwImportQueue.Items.Cast<ListViewItem>().Select(r => ((ResourceImportInput)r.Tag).Path),StringComparer.OrdinalIgnoreCase);
            var rows = new List<ListViewItem>();
            foreach (var input in inputs) { if (!existing.Add(input.Path)) continue; if (existing.Count > 10000) throw new InvalidDataException("Import queue exceeds 10000 files."); var file = new FileInfo(input.Path); if (!file.Exists) throw new FileNotFoundException("Import source does not exist.",input.Path); rows.Add(new ListViewItem(new[] { file.Name,file.Extension.TrimStart('.').ToUpperInvariant(),file.Length + " bytes","","Ready",file.FullName }) { Tag = input,Checked = true }); }
            lvwImportQueue.Items.AddRange(rows.ToArray()); PreviewDestinations(true); UpdateState();
        }
        public Task AddDirectoryAsync(string path) => StartOperation(async (token,version) => { bool recursive = chkIncludeSubdirectories.Checked; var inputs = await Task.Run(() => ResourceImportService.ListDirectory(path,recursive,token)); if (Current(version)) { AddInputs(inputs); Log("Added directory inputs; archives remain single files in this queue."); } });
        public Task ValidateAsync(bool selectedOnly = false) => StartOperation(async (token,version) => {
            var rows = (selectedOnly ? lvwImportQueue.SelectedItems.Cast<ListViewItem>() : lvwImportQueue.CheckedItems.Cast<ListViewItem>()).ToArray();
            if (rows.Length == 0) throw new InvalidOperationException("Check or select files to validate.");
            foreach (var row in rows) {
                token.ThrowIfCancellationRequested(); string path = ((ResourceImportInput)row.Tag).Path;
                try { var report = await Task.Run(() => ResourceImportService.ValidateFile(path)); if (!Current(version)) return; row.SubItems[4].Text = !report.Passed ? "Validation errors" : report.SkippedChecks.Count > 0 ? "Checks incomplete" : "Listed checks passed";
                    Log(Path.GetFileName(path) + ": " + row.SubItems[4].Text + "\r\n" + String.Join("\r\n",report.Errors.Concat(report.Warnings).Concat(report.SkippedChecks)) + "\r\nRuntime behaviour was not tested.");
                } catch (Exception error) { if (error is OperationCanceledException) throw; if (!Current(version)) return; row.SubItems[4].Text = "Cannot validate"; Log(path + ": " + error.Message); }
            }
        });
        public Task ImportAsync() => StartOperation(async (token,version) => {
            var rows = lvwImportQueue.CheckedItems.Cast<ListViewItem>().ToArray(); if (rows.Length == 0) throw new InvalidOperationException("Check at least one resource to import.");
            var options = CaptureOptions(); int conflict = cboConflictResolution.SelectedIndex;
            var inputs = rows.Select(r => (ResourceImportInput)r.Tag).ToArray(); Log("Preparing import; no output files have been written.");
            var plan = await Task.Run(() => ResourceImportService.Prepare(inputs,options,token)); if (!Current(version)) return;
            LastPlan = plan; foreach (var item in plan.Items) { var row = rows.First(r => ((ResourceImportInput)r.Tag).Path == item.Source); row.SubItems[3].Text = item.Destination ?? ""; row.SubItems[4].Text = item.Status; if (!String.IsNullOrEmpty(item.Details)) Log(Path.GetFileName(item.Source) + ": " + item.Details); }
            if (conflict == 0 && (plan.Items.Any(i => i.ReplacesExisting) || options.Archive && plan.ReplacedFiles.Length > 0) && !ConfirmReplacements(plan)) { Log("Import cancelled before writing."); return; }
            if (!Current(version)) return; token.ThrowIfCancellationRequested();
            await Task.Run(() => plan.Apply(token)); if (!Current(version)) return;
            foreach (var item in plan.Items) rows.First(r => ((ResourceImportInput)r.Tag).Path == item.Source).SubItems[4].Text = item.Status;
            Log("Imported " + plan.Items.Count(i => i.Status == "Imported") + "; skipped " + plan.Items.Count(i => i.Status.StartsWith("Skipped")) + "." + (plan.Backups.Length == 0 ? "" : "\r\nBackups:\r\n" + String.Join("\r\n",plan.Backups)));
        });
        private ResourceImportOptions CaptureOptions()
        {
            if (session == null) throw new InvalidOperationException("Open this form from an SDK desktop session."); int game = cboTargetGame.SelectedIndex-1,type = cboDestinationType.SelectedIndex;
            if (game < 0) throw new InvalidOperationException("Select the target game."); if (String.IsNullOrWhiteSpace(txtDestinationPath.Text)) throw new InvalidOperationException("Choose an import destination.");
            var policies = new[] { ResourceImportConflict.Replace,ResourceImportConflict.Skip,ResourceImportConflict.Replace,ResourceImportConflict.Rename,ResourceImportConflict.Abort };
            var options = new ResourceImportOptions { Destination = txtDestinationPath.Text,Archive = type == 4,OrganiseByType = chkOrganiseByType.Checked,PreserveDirectories = chkPreserveDirectoryStructure.Checked,Validate = chkValidateResources.Checked,SkipUnsupported = chkSkipUnsupported.Checked,BackupExisting = chkBackupExisting.Checked,Conflict = policies[cboConflictResolution.SelectedIndex],EnsureWritableOutput = session.EnsureWritableOutput };
            if (type == 0) {
                if (session.Project == null) throw new InvalidOperationException("Open a project before importing into it."); if (session.Project.IsReadOnly) throw new InvalidOperationException("This project is open read-only.");
                if (session.Project.ProjectKotorVersionIndex != game) throw new InvalidOperationException("The target game must match the current project.");
                string link = session.Project.Project.ModManifestPath; if (!String.IsNullOrWhiteSpace(link)) { options.ManifestPath = Path.GetFullPath(Path.Combine(session.Project.ProjectDirectory,link)); options.Workspace = session.Project.ResolveModWorkspace(); options.Destination = Path.Combine(Path.GetDirectoryName(options.ManifestPath),"Resources"); }
            } else if (type == 1 || type == 2) {
                session.App.GetGame(game).EnsureAvailable(); session.EnsureWritableOutput(options.Destination); options.BackupExisting = true;
                if (type == 2 && lvwImportQueue.CheckedItems.Cast<ListViewItem>().Any(r => !new[] { ".mod",".rim",".erf" }.Contains(Path.GetExtension(((ResourceImportInput)r.Tag).Path).ToLowerInvariant()))) throw new InvalidOperationException("Game Modules accepts MOD, RIM or ERF containers. Import loose resources into a project or resource archive.");
            }
            return options;
        }
        private Task StartOperation(Func<CancellationToken,int,Task> work) { if (IsBusy) return CurrentOperation ?? Task.FromResult(0); CurrentOperation = OperationCore(work); return CurrentOperation; }
        private async Task OperationCore(Func<CancellationToken,int,Task> work)
        {
            if (closing || IsDisposed) return; var operation = new CancellationTokenSource(); cancellation = operation; int version = contextVersion; erpImport.Clear(); UpdateState(); prgImport.Style = ProgressBarStyle.Marquee;
            try { await work(operation.Token,version); } catch (OperationCanceledException) { if (Current(version)) Log("Operation cancelled. Any applied import files were restored."); } catch (Exception error) { if (!closing && !IsDisposed) { erpImport.SetError(btnImportResources,error.Message); Log(error.Message); } }
            finally { if (cancellation == operation) cancellation = null; operation.Dispose(); if (!closing && !IsDisposed) { prgImport.Style = ProgressBarStyle.Blocks; UpdateState(); } }
        }
        private bool Current(int version) => !closing && !IsDisposed && version == contextVersion;
        private void Log(string text) { if (closing || IsDisposed) return; rtbImportLog.AppendText(text + Environment.NewLine); if (rtbImportLog.TextLength > 200000) rtbImportLog.Text = rtbImportLog.Text.Substring(rtbImportLog.TextLength-150000); lblImportStatus.Text = text.Split('\r','\n')[0]; ttpImport.SetToolTip(lblImportStatus,text); }
        private void Run(Action action) { try { action(); } catch (Exception error) { Log(error.Message); } }
        private ResourceImportInput Single() { if (lvwImportQueue.SelectedItems.Count != 1) throw new InvalidOperationException("Select one queue entry."); return (ResourceImportInput)lvwImportQueue.SelectedItems[0].Tag; }
        private void RemoveSelected() { if (IsBusy) return; foreach (ListViewItem row in lvwImportQueue.SelectedItems.Cast<ListViewItem>().ToArray()) lvwImportQueue.Items.Remove(row); UpdateState(); }
        private void CheckRows(bool selectedOnly,bool value) { if (IsBusy) return; foreach (var row in selectedOnly ? lvwImportQueue.SelectedItems.Cast<ListViewItem>() : lvwImportQueue.Items.Cast<ListViewItem>()) row.Checked = value; UpdateState(); }
        private void PreviewDestinations(bool force = false)
        {
            if (IsBusy && !force) return; foreach (ListViewItem row in lvwImportQueue.Items) { var input = (ResourceImportInput)row.Tag; string relative = chkPreserveDirectoryStructure.Checked ? input.RelativePath : Path.GetFileName(input.Path); if (chkOrganiseByType.Checked) relative = Path.Combine(Path.GetExtension(input.Path).TrimStart('.').ToUpperInvariant(),relative); row.SubItems[3].Text = cboDestinationType.SelectedIndex == 4 ? txtDestinationPath.Text + " :: " + Path.GetFileName(input.Path) : Path.Combine(txtDestinationPath.Text,relative); row.SubItems[4].Text = "Ready"; }
        }
        private void UpdateState()
        {
            bool busy = IsBusy,selected = lvwImportQueue.SelectedItems.Count > 0,any = lvwImportQueue.Items.Count > 0,flat = new[] { 1,2,4 }.Contains(cboDestinationType.SelectedIndex);
            grpDestination.Enabled = grpImportOptions.Enabled = tlsImportQueue.Enabled = lvwImportQueue.Enabled = !busy;
            btnBrowseDestination.Enabled = !busy && cboDestinationType.SelectedIndex >= 3; chkOrganiseByType.Enabled = chkPreserveDirectoryStructure.Enabled = !busy && !flat; chkBackupExisting.Enabled = !busy && cboDestinationType.SelectedIndex != 1 && cboDestinationType.SelectedIndex != 2;
            btnStopImport.Enabled = busy; btnImportResources.Enabled = !busy && lvwImportQueue.CheckedItems.Count > 0; tsbRemoveSelected.Enabled = mnuQueueRemove.Enabled = !busy && selected; tsbClearAll.Enabled = !busy && any;
            tsbValidateResources.Enabled = !busy && lvwImportQueue.CheckedItems.Count > 0; mnuQueueValidate.Enabled = mnuQueueCheckSelected.Enabled = mnuQueueUncheckSelected.Enabled = mnuQueueCopyPath.Enabled = !busy && selected;
            mnuQueueOpenLocation.Enabled = mnuQueueProperties.Enabled = !busy && lvwImportQueue.SelectedItems.Count == 1; mnuQueueSelectAll.Enabled = mnuQueueCheckAll.Enabled = mnuQueueUncheckAll.Enabled = !busy && any;
        }
    }
}
