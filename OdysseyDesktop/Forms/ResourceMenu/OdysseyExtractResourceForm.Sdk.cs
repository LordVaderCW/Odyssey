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
using Odyssey.Classes.Global.Application;
using Odyssey.Classes.Global.Settings;
using Odyssey.Classes.Systems.Diagnostics;
using Odyssey.Classes.Systems.Resources;
using Odyssey.Classes.Systems.Resources.Search;
using OdysseyDesktop.Services;

namespace OdysseyDesktop.Forms.ResourceMenu
{
    public partial class OdysseyExtractResourceForm : IDesktopSessionForm
    {
        private sealed class InstallationChoice { internal GameInstallationProfile Profile; public override string ToString() => Profile.DisplayName + " — " + Profile.DirectoryPath; }
        private sealed class SourceGroup { internal string Path; internal OdysseyGameContext Game; internal IList<DiscoveredResource> Resources; internal string[] Problems; }
        private DesktopSession session;
        private CancellationTokenSource cancellation;
        private int contextVersion;
        private bool closing,updating,rendering;
        private SourceGroup currentGroup;
        private readonly HashSet<string> checkedResources = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        public Task CurrentOperation { get; private set; }
        public bool IsBusy => cancellation != null;
        public ResourceExtractionPlan LastPlan { get; private set; }
        public Func<ResourceOpenRequest,bool> OpenResource { get; set; }
        public Func<bool,string> RequestSource { get; set; }
        public Func<string> RequestOutput { get; set; }
        public Func<string> RequestLogPath { get; set; }
        public Func<ResourceExtractionPlan,bool> ConfirmReplacements { get; set; }
        public Action<string> OpenOutputDirectory { get; set; }
        private void InitializeSdkForm()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            cboGameInstallation.SelectedIndex = 2; cboSourceType.SelectedIndex = 7; cboResourceType.SelectedIndex = cboConflictResolution.SelectedIndex = 0;
            RequestSource = directory => directory ? (fbdSourceDirectory.ShowDialog(this) == DialogResult.OK ? fbdSourceDirectory.SelectedPath : null) : (ofdSourceArchive.ShowDialog(this) == DialogResult.OK ? ofdSourceArchive.FileName : null);
            RequestOutput = () => fbdOutputDirectory.ShowDialog(this) == DialogResult.OK ? fbdOutputDirectory.SelectedPath : null;
            RequestLogPath = () => sfdExtractionLog.ShowDialog(this) == DialogResult.OK ? sfdExtractionLog.FileName : null;
            ConfirmReplacements = plan => MessageBox.Show(this,"Replace these prepared extraction outputs?\r\n\r\n" + String.Join("\r\n",plan.ReplacedFiles.Take(20)) + (plan.ReplacedFiles.Length > 20 ? "\r\n…and " + (plan.ReplacedFiles.Length-20) + " more." : "") + "\r\n\r\nExisting contents will receive unique backups.","Review extraction",MessageBoxButtons.YesNo,MessageBoxIcon.Question) == DialogResult.Yes;
            OpenOutputDirectory = path => Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
            cboGameInstallation.SelectedIndexChanged += delegate { SourceChanged(); }; cboSourceType.SelectedIndexChanged += delegate { SourceChanged(); };
            txtSourcePath.TextChanged += delegate { if (!updating) InvalidateSource(); UpdateState(); };
            btnBrowseSource.Click += async delegate { string path = RequestSource(cboSourceType.SelectedIndex == 7); if (path != null) { txtSourcePath.Text = path; await RefreshAsync(); } };
            tsbRefreshContainers.Click += async delegate { await RefreshAsync(); }; mnuContainerRefresh.Click += async delegate { await RefreshAsync(); };
            tsbExpandContainers.Click += delegate { tvwResourceContainers.ExpandAll(); }; mnuContainerExpandAll.Click += delegate { tvwResourceContainers.ExpandAll(); };
            tsbCollapseContainers.Click += delegate { CollapseContainers(); }; mnuContainerCollapseAll.Click += delegate { CollapseContainers(); };
            tvwResourceContainers.AfterSelect += async delegate(object sender,TreeViewEventArgs e) { if (!updating && e.Node != null && e.Node.Tag is SourceGroup) await LoadContainerAsync(e.Node); };
            tvwResourceContainers.NodeMouseClick += delegate(object sender,TreeNodeMouseClickEventArgs e) { if (e.Button == MouseButtons.Right) tvwResourceContainers.SelectedNode = e.Node; };
            cmsResourceContainers.Opening += delegate(object sender,CancelEventArgs e) { if (IsBusy) e.Cancel = true; };
            txtResourceFilter.TextChanged += delegate { RenderAvailable(); }; cboResourceType.SelectedIndexChanged += delegate { if (!updating) RenderAvailable(); };
            btnClearFilter.Click += delegate { txtResourceFilter.Clear(); cboResourceType.SelectedIndex = 0; RenderAvailable(); };
            lvwAvailableResources.HideSelection = lvwExtractionQueue.HideSelection = false;
            lvwAvailableResources.ItemChecked += delegate(object sender,ItemCheckedEventArgs e) { if (rendering) return; if (e.Item.Tag is DiscoveredResource) { string key = Identity((DiscoveredResource)e.Item.Tag); if (e.Item.Checked) checkedResources.Add(key); else checkedResources.Remove(key); } UpdateState(); };
            lvwAvailableResources.SelectedIndexChanged += delegate { UpdateState(); }; lvwExtractionQueue.SelectedIndexChanged += delegate { UpdateState(); };
            tsbCheckAllResources.Click += delegate { CheckAvailable(false,true); }; tsbUncheckAllResources.Click += delegate { CheckAvailable(false,false); };
            mnuResourceCheckSelected.Click += delegate { CheckAvailable(true,true); }; mnuResourceUncheckSelected.Click += delegate { CheckAvailable(true,false); };
            mnuResourceSelectAll.Click += delegate { foreach (ListViewItem row in lvwAvailableResources.Items) row.Selected = true; };
            tsbAddCheckedToQueue.Click += delegate { Run(() => AddRows(lvwAvailableResources.CheckedItems.Cast<ListViewItem>())); }; mnuResourceAddChecked.Click += delegate { Run(() => AddRows(lvwAvailableResources.CheckedItems.Cast<ListViewItem>())); };
            mnuResourceAddSelected.Click += delegate { Run(() => AddRows(lvwAvailableResources.SelectedItems.Cast<ListViewItem>())); };
            tsbAddContainerToQueue.Click += delegate { Run(AddContainer); }; mnuContainerAddToQueue.Click += delegate { Run(AddContainer); };
            tsbRemoveQueuedResources.Click += delegate { RemoveQueued(); }; mnuQueueRemoveSelected.Click += delegate { RemoveQueued(); };
            tsbClearExtractionQueue.Click += delegate { ClearQueue(); }; mnuQueueClear.Click += delegate { ClearQueue(); };
            mnuQueueSelectAll.Click += delegate { foreach (ListViewItem row in lvwExtractionQueue.Items) row.Selected = true; };
            tsbValidateQueue.Click += async delegate { await ValidateQueueAsync(false); }; mnuQueueValidate.Click += async delegate { await ValidateQueueAsync(true); };
            mnuResourceOpenReadOnly.Click += delegate { Run(OpenSelected); };
            mnuResourceCopyName.Click += delegate { CopyRows(lvwAvailableResources,r => r.Name); }; mnuResourceCopySource.Click += delegate { CopyRows(lvwAvailableResources,r => r.Path); };
            mnuResourceProperties.Click += delegate { Run(() => ShowDetails(Details(One(lvwAvailableResources)))); }; mnuQueueProperties.Click += delegate { Run(() => ShowDetails(Details(One(lvwExtractionQueue)))); };
            mnuContainerProperties.Click += delegate { ShowDetails(currentGroup == null ? "Select a source container." : currentGroup.Path + "\r\nIndexed resources: " + (currentGroup.Resources?.Count ?? 0) + "\r\n" + String.Join("\r\n",currentGroup.Problems ?? new string[0])); };
            mnuQueueCopyDestination.Click += delegate { Run(() => { string text = String.Join(Environment.NewLine,lvwExtractionQueue.SelectedItems.Cast<ListViewItem>().Select(r => r.SubItems[4].Text)); if (text.Length > 0) Clipboard.SetText(text); }); };
            btnBrowseOutput.Click += delegate { string path = RequestOutput(); if (path != null) txtOutputDirectory.Text = path; };
            txtOutputDirectory.TextChanged += delegate { PreviewQueue(); }; chkOrganiseByType.CheckedChanged += delegate { PreviewQueue(); }; chkPreserveContainerNames.CheckedChanged += delegate { PreviewQueue(); };
            btnExtractResources.Click += async delegate { await ExtractAsync(); }; btnStopExtraction.Click += delegate { cancellation?.Cancel(); Log("Stopping; partial extraction outputs will be rolled back."); };
            btnViewLog.Click += delegate { tabExtractionWorkspace.SelectedTab = tpgExtractionLog; }; tsbClearLog.Click += delegate { rtbExtractionLog.Clear(); };
            tsbSaveLog.Click += delegate { Run(() => { string path = RequestLogPath(); if (path != null) SaveLog(path); }); }; btnClose.Click += delegate { Close(); };
            FormClosing += delegate { closing = true; cancellation?.Cancel(); }; Disposed += delegate { if (session != null) session.Changed -= SessionChanged; };
            ttpExtraction.SetToolTip(chkIncludeDependencies,"Known GFF script, dialogue, item and placement references only. Missing dependencies and unchecked dynamic/model/texture chains are listed in the log and inventory.");
            ttpExtraction.SetToolTip(chkPreserveContainerNames,"Add the archive or loose directory name to output paths. Same-named containers can still conflict.");
            UpdateState();
        }
        public void BindSession(DesktopSession value) { if (session != null) session.Changed -= SessionChanged; session = value ?? throw new ArgumentNullException(nameof(value)); session.Changed += SessionChanged; SessionChanged(this,EventArgs.Empty); }
        private void SessionChanged(object sender,EventArgs args)
        {
            contextVersion++; cancellation?.Cancel(); LastPlan = null; updating = true;
            try { while (cboGameInstallation.Items.Count > 3) cboGameInstallation.Items.RemoveAt(3); foreach (var profile in session.GetInstallations()) cboGameInstallation.Items.Add(new InstallationChoice { Profile = profile }); cboGameInstallation.SelectedIndex = session.GameIndex < 0 ? 2 : 1; cboSourceType.SelectedIndex = session.GameIndex < 0 ? 7 : 0; }
            finally { updating = false; }
            lvwExtractionQueue.Items.Clear(); checkedResources.Clear(); SourceChanged(); if (IsBusy) Log("SDK context changed; pending extraction was cancelled.");
        }
        private OdysseyGameContext SelectedGame()
        {
            var choice = cboGameInstallation.SelectedItem as InstallationChoice; if (choice != null) return new OdysseyGameContext(choice.Profile.GameVersion,choice.Profile.DirectoryPath,choice.Profile);
            return cboGameInstallation.SelectedIndex == 1 && session != null && session.GameIndex >= 0 ? session.App.GetGame(session.GameIndex) : null;
        }
        private void SourceChanged()
        {
            if (updating) return; updating = true;
            try { var game = SelectedGame(); if (cboSourceType.SelectedIndex == 0) txtSourcePath.Text = game?.DirectoryPath ?? ""; else if (cboSourceType.SelectedIndex == 8) txtSourcePath.Text = session?.Project?.ProjectDirectory ?? ""; txtSourcePath.ReadOnly = cboSourceType.SelectedIndex == 0 || cboSourceType.SelectedIndex == 8; }
            finally { updating = false; }
            InvalidateSource(); UpdateState();
        }
        private void InvalidateSource() { contextVersion++; cancellation?.Cancel(); currentGroup = null; tvwResourceContainers.Nodes.Clear(); lvwAvailableResources.Items.Clear(); }
        private void CollapseContainers() { TreeNode selected = tvwResourceContainers.SelectedNode; while (selected?.Parent != null) selected = selected.Parent; tvwResourceContainers.CollapseAll(); if (selected != null) tvwResourceContainers.SelectedNode = selected; }
        public Task RefreshAsync() => Start(async (token,version) => {
            if (session == null) throw new InvalidOperationException("Bind an SDK desktop session first."); var game = SelectedGame(); int type = cboSourceType.SelectedIndex; string source = txtSourcePath.Text;
            var groups = new List<SourceGroup>();
            if (type == 0) {
                if (game == null) throw new InvalidOperationException("Choose an active or registered installation."); game.EnsureAvailable();
                groups.Add(new SourceGroup { Path = game.KeyPath,Game = game });
                foreach (string directory in new[] { game.OverridePath,game.ModulesPath,game.TextureDirectory,game.LipsDirectory,game.MusicDirectory,game.VoiceDirectory,game.SoundsDirectory,game.SaveGamesDirectory }) if (Directory.Exists(directory)) groups.Add(new SourceGroup { Path = directory,Game = game });
            } else {
                if (type == 8) { if (session.Project == null) throw new InvalidOperationException("Open a project before browsing it."); string link = session.Project.Project.ModManifestPath; if (!String.IsNullOrWhiteSpace(link)) source = Path.GetDirectoryName(Path.GetFullPath(Path.Combine(session.Project.ProjectDirectory,link))); game = session.Project.ProjectKotorVersionIndex < 0 ? null : session.App.GetGame(session.Project.ProjectKotorVersionIndex); }
                if (String.IsNullOrWhiteSpace(source)) throw new InvalidOperationException("Choose a source path."); string[] extensions = { "",".key",".bif",".erf",".rim",".mod",".sav" }; if (type >= 1 && type <= 6 && !Path.GetExtension(source).Equals(extensions[type],StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("The selected source type requires " + extensions[type] + ".");
                groups.Add(new SourceGroup { Path = Path.GetFullPath(source),Game = game });
            }
            if (!Current(version)) return; updating = true; try { tvwResourceContainers.Nodes.Clear(); foreach (var group in groups) tvwResourceContainers.Nodes.Add(new TreeNode(Path.GetFileName(group.Path.TrimEnd(Path.DirectorySeparatorChar))) { Tag = group,ToolTipText = group.Path }); tvwResourceContainers.SelectedNode = tvwResourceContainers.Nodes[0]; } finally { updating = false; }
            await LoadGroup(tvwResourceContainers.Nodes[0],token,version);
        });
        private Task LoadContainerAsync(TreeNode node) => Start((token,version) => LoadGroup(node,token,version));
        private async Task LoadGroup(TreeNode node,CancellationToken token,int version)
        {
            var group = (SourceGroup)node.Tag;
            if (group.Resources == null) {
                var report = await Task.Run(() => ResourceExtractionCatalog.Read(group.Path,group.Game,token)); if (!Current(version)) return;
                group.Resources = report.Resources; group.Problems = report.Problems.Concat(report.Truncated ? new[] { "Index is limited. Select a specific archive source to browse entries beyond this limit." } : new string[0]).Concat(report.Cancelled ? new[] { "Indexing cancelled; resources shown are partial." } : new string[0]).ToArray();
                foreach (string message in group.Problems) Log(message);
                if (Directory.Exists(group.Path) || Path.GetExtension(group.Path).Equals(".key",StringComparison.OrdinalIgnoreCase)) foreach (var container in group.Resources.Where(r => r.Entry != null).GroupBy(r => r.Path,StringComparer.OrdinalIgnoreCase)) node.Nodes.Add(new TreeNode(Path.GetFileName(container.Key)) { Tag = new SourceGroup { Path = container.Key,Game = group.Game,Resources = container.ToArray(),Problems = new string[0] },ToolTipText = container.Key });
            }
            if (!Current(version)) return; currentGroup = group;
            updating = true; try { cboResourceType.Items.Clear(); cboResourceType.Items.Add("All Resource Types"); foreach (string ext in group.Resources.Select(r => Path.GetExtension(r.Name).TrimStart('.').ToUpperInvariant()).Distinct().OrderBy(e => e)) cboResourceType.Items.Add(ext); cboResourceType.SelectedIndex = 0; } finally { updating = false; }
            RenderAvailable(); Log("Indexed " + group.Resources.Count + " resources in " + group.Path + ". Payloads have not been validated.");
        }
        private void RenderAvailable()
        {
            if (closing || IsDisposed || currentGroup?.Resources == null) return; rendering = true; lvwAvailableResources.BeginUpdate();
            try { lvwAvailableResources.Items.Clear(); string filter = txtResourceFilter.Text,extension = cboResourceType.SelectedIndex <= 0 ? null : cboResourceType.Text; foreach (var resource in currentGroup.Resources) { if (filter.Length > 0 && resource.Name.IndexOf(filter,StringComparison.OrdinalIgnoreCase) < 0) continue; if (extension != null && !Path.GetExtension(resource.Name).TrimStart('.').Equals(extension,StringComparison.OrdinalIgnoreCase)) continue; lvwAvailableResources.Items.Add(new ListViewItem(new[] { resource.Name,Path.GetExtension(resource.Name),SizeText(resource),resource.Entry == null ? "(loose)" : Path.GetFileName(resource.Path),"Indexed",resource.Path }) { Tag = resource,Checked = checkedResources.Contains(Identity(resource)) }); } }
            finally { lvwAvailableResources.EndUpdate(); rendering = false; UpdateState(); }
        }
        private static string Identity(DiscoveredResource resource) => resource.GameIndex + "|" + resource.Path + "|" + resource.Name + "|" + (resource.Entry == null ? "file" : resource.Entry.ResourceID.ToString());
        private static string SizeText(DiscoveredResource resource) => resource.Length < 0 ? "Not read (KEY)" : resource.Length + " bytes";
        private static string Details(DiscoveredResource resource) => resource.Name + "\r\n" + resource.Path + "\r\n" + SizeText(resource) + "\r\nGame: " + (resource.GameIndex < 0 ? "unknown" : "K" + (resource.GameIndex+1)) + "\r\nMetadata only; content validity was not established.";
        private static DiscoveredResource One(ListView list) { if (list.SelectedItems.Count != 1) throw new InvalidOperationException("Select one resource."); return (DiscoveredResource)list.SelectedItems[0].Tag; }
        private void CheckAvailable(bool selectedOnly,bool value) { foreach (var row in selectedOnly ? lvwAvailableResources.SelectedItems.Cast<ListViewItem>() : lvwAvailableResources.Items.Cast<ListViewItem>()) row.Checked = value; }
        private void AddRows(IEnumerable<ListViewItem> rows) { AddResources(rows.Select(r => (DiscoveredResource)r.Tag)); }
        public void AddResources(IEnumerable<DiscoveredResource> resources)
        {
            if (IsBusy) throw new InvalidOperationException("Wait for the current operation."); var existing = new HashSet<string>(lvwExtractionQueue.Items.Cast<ListViewItem>().Select(r => Identity((DiscoveredResource)r.Tag)),StringComparer.OrdinalIgnoreCase); var additions = new List<ListViewItem>();
            foreach (var resource in resources) { if (!existing.Add(Identity(resource))) continue; if (existing.Count > 10000) throw new InvalidDataException("Queue exceeds 10000 resources."); additions.Add(new ListViewItem(new[] { resource.Name,Path.GetExtension(resource.Name),SizeText(resource),resource.Path,"","Ready" }) { Tag = resource }); }
            lvwExtractionQueue.Items.AddRange(additions.ToArray()); PreviewQueue(); UpdateState();
        }
        private void AddContainer() { if (currentGroup?.Resources == null) throw new InvalidOperationException("Select an indexed container."); AddResources(currentGroup.Resources); }
        private void RemoveQueued() { if (IsBusy) return; foreach (var row in lvwExtractionQueue.SelectedItems.Cast<ListViewItem>().ToArray()) lvwExtractionQueue.Items.Remove(row); UpdateState(); }
        private void ClearQueue() { if (!IsBusy) { lvwExtractionQueue.Items.Clear(); LastPlan = null; UpdateState(); } }
        private void PreviewQueue()
        {
            if (IsBusy) return; foreach (ListViewItem row in lvwExtractionQueue.Items) { var resource = (DiscoveredResource)row.Tag; string relative = resource.Name; if (chkOrganiseByType.Checked) relative = Path.Combine(Path.GetExtension(relative).TrimStart('.').ToUpperInvariant(),relative); if (chkPreserveContainerNames.Checked) relative = Path.Combine(resource.Entry == null ? new DirectoryInfo(Path.GetDirectoryName(resource.Path)).Name : Path.GetFileNameWithoutExtension(resource.Path),relative); row.SubItems[4].Text = Path.Combine(txtOutputDirectory.Text,relative); row.SubItems[5].Text = "Ready"; }
        }
        public Task ValidateQueueAsync(bool selectedOnly = false) => Start(async (token,version) => {
            var rows = (selectedOnly ? lvwExtractionQueue.SelectedItems.Cast<ListViewItem>() : lvwExtractionQueue.Items.Cast<ListViewItem>()).ToArray(); if (rows.Length == 0) throw new InvalidOperationException("Queue resources before validating."); var manager = session.App.Resources;
            foreach (var row in rows) { token.ThrowIfCancellationRequested(); var resource = (DiscoveredResource)row.Tag; try { var report = await Task.Run(() => ResourceHeaderInspector.Inspect(resource.Name,resource.Read(manager,64*1024*1024))); if (!Current(version)) return; row.SubItems[5].Text = !report.Passed ? "Validation errors" : report.SkippedChecks.Count > 0 ? "Checks incomplete" : "Listed checks passed"; Log(resource.Name + ": " + row.SubItems[5].Text + "\r\n" + String.Join("\r\n",report.Errors.Concat(report.Warnings).Concat(report.SkippedChecks)) + "\r\nRuntime behaviour was not tested."); } catch (Exception error) { if (error is OperationCanceledException) throw; if (!Current(version)) return; row.SubItems[5].Text = "Cannot validate"; Log(resource.Name + ": " + error.Message); } }
        });
        public Task ExtractAsync() => Start(async (token,version) => {
            if (session == null) throw new InvalidOperationException("Bind an SDK desktop session first."); if (String.IsNullOrWhiteSpace(txtOutputDirectory.Text)) throw new InvalidOperationException("Choose an output directory.");
            var selected = lvwExtractionQueue.Items.Cast<ListViewItem>().Select(r => (DiscoveredResource)r.Tag).ToArray(); var policies = new[] { ResourceImportConflict.Replace,ResourceImportConflict.Skip,ResourceImportConflict.Replace,ResourceImportConflict.Rename,ResourceImportConflict.Abort }; int conflict = cboConflictResolution.SelectedIndex; bool open = chkOpenOutputDirectory.Checked;
            var options = new ResourceExtractionOptions { Directory = txtOutputDirectory.Text,OrganiseByType = chkOrganiseByType.Checked,PreserveContainerNames = chkPreserveContainerNames.Checked,IncludeDependencies = chkIncludeDependencies.Checked,GenerateManifest = chkGenerateManifest.Checked,Conflict = policies[conflict],EnsureWritableOutput = session.EnsureWritableOutput }; var manager = session.App.Resources;
            Log("Preparing extraction; outputs have not been written."); var plan = await Task.Run(() => { var resolver = new ResourceExtractionResolver(token); return ResourceExtractionService.Prepare(selected,options,manager,resolver.Resolve,token); });
            if (!Current(version)) return; LastPlan = plan; foreach (string message in plan.Messages) Log(message);
            if (conflict == 0 && plan.ReplacedFiles.Length > 0 && !ConfirmReplacements(plan)) { Log("Extraction cancelled before writing."); return; }
            if (!Current(version)) return; token.ThrowIfCancellationRequested(); await Task.Run(() => plan.Apply(token)); if (!Current(version)) return;
            foreach (ListViewItem row in lvwExtractionQueue.Items) { var resource = (DiscoveredResource)row.Tag; string source = resource.Path + (resource.Entry == null ? "" : " :: " + resource.Name); var item = plan.Items.FirstOrDefault(i => i.Source == source); if (item != null) { row.SubItems[4].Text = item.Destination; row.SubItems[5].Text = item.Status; } }
            Log("Extracted " + plan.Items.Count(i => i.Status == "Extracted") + " resources; skipped " + plan.Items.Count(i => i.Status.StartsWith("Skipped")) + "." + (plan.ManifestPath == null ? "" : "\r\nInventory: " + plan.ManifestPath) + (plan.Backups.Length == 0 ? "" : "\r\nBackups:\r\n" + String.Join("\r\n",plan.Backups)));
            if (open && plan.Items.Any(i => i.Status == "Extracted")) OpenOutputDirectory(Path.GetFullPath(options.Directory));
        });
        private void OpenSelected()
        {
            var resource = One(lvwAvailableResources); resource.EnsureUnchanged(); if (OpenResource == null) throw new InvalidOperationException("Open this form from the main desktop window to use resource editors.");
            if (resource.Game != null && !resource.Game.DirectoryPath.Equals(session.App.GetGame(resource.GameIndex).DirectoryPath,StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("Activate this installation before opening resources with its game tables. Extraction remains available.");
            var browser = resource.Entry == null ? BrowserResource.FromFile(resource.Path) : BrowserResource.FromArchive(resource.Source,resource.Entry); if (!OpenResource(new ResourceOpenRequest(browser,resource.GameIndex,true))) throw new InvalidOperationException("Opening the resource was cancelled.");
        }
        public void SaveLog(string path) { if (session == null) throw new InvalidOperationException("Bind an SDK session first."); session.EnsureWritableOutput(path); ResourceFileWriter.Write(path,new UTF8Encoding(false).GetBytes(rtbExtractionLog.Text),true,true); }
        private void CopyRows(ListView list,Func<DiscoveredResource,string> value) { Run(() => { string text = String.Join(Environment.NewLine,list.SelectedItems.Cast<ListViewItem>().Select(r => value((DiscoveredResource)r.Tag))); if (text.Length > 0) Clipboard.SetText(text); }); }
        private Task Start(Func<CancellationToken,int,Task> work) { if (IsBusy) return CurrentOperation ?? Task.FromResult(0); CurrentOperation = Work(work); return CurrentOperation; }
        private async Task Work(Func<CancellationToken,int,Task> work)
        {
            if (closing || IsDisposed) return; var operation = new CancellationTokenSource(); cancellation = operation; int version = contextVersion; erpExtraction.Clear(); UpdateState(); prgExtraction.Style = ProgressBarStyle.Marquee;
            try { await work(operation.Token,version); } catch (OperationCanceledException) { if (Current(version)) Log("Operation cancelled. Partial extraction writes were restored."); } catch (Exception e) { if (!closing && !IsDisposed) { erpExtraction.SetError(btnExtractResources,e.Message); Log(e.Message); } }
            finally { if (cancellation == operation) cancellation = null; operation.Dispose(); if (!closing && !IsDisposed) { prgExtraction.Style = ProgressBarStyle.Blocks; UpdateState(); } }
        }
        private bool Current(int version) => !closing && !IsDisposed && version == contextVersion;
        private void Run(Action action) { try { action(); } catch (Exception e) { Log(e.Message); } }
        private void ShowDetails(string text) { Log(text); tabExtractionWorkspace.SelectedTab = tpgExtractionLog; }
        private void Log(string text) { if (closing || IsDisposed) return; rtbExtractionLog.AppendText(text + Environment.NewLine); if (rtbExtractionLog.TextLength > 200000) rtbExtractionLog.Text = rtbExtractionLog.Text.Substring(rtbExtractionLog.TextLength-150000); lblExtractionStatus.Text = text.Split('\r','\n')[0]; ttpExtraction.SetToolTip(lblExtractionStatus,text); }
        private void UpdateState()
        {
            bool busy = IsBusy,available = lvwAvailableResources.Items.Count > 0,selected = lvwAvailableResources.SelectedItems.Count > 0,queued = lvwExtractionQueue.Items.Count > 0,qselected = lvwExtractionQueue.SelectedItems.Count > 0;
            grpExtractionSource.Enabled = grpExtractionDestination.Enabled = tlsResourceContainers.Enabled = tvwResourceContainers.Enabled = tlsAvailableResources.Enabled = tlsExtractionQueue.Enabled = lvwAvailableResources.Enabled = lvwExtractionQueue.Enabled = pnlResourceFilter.Enabled = !busy;
            btnBrowseSource.Enabled = !busy && cboSourceType.SelectedIndex != 0 && cboSourceType.SelectedIndex != 8;
            tsbCheckAllResources.Enabled = tsbUncheckAllResources.Enabled = mnuResourceSelectAll.Enabled = !busy && available; tsbAddCheckedToQueue.Enabled = mnuResourceAddChecked.Enabled = !busy && lvwAvailableResources.CheckedItems.Count > 0;
            tsbAddContainerToQueue.Enabled = mnuContainerAddToQueue.Enabled = !busy && currentGroup?.Resources != null; mnuResourceAddSelected.Enabled = mnuResourceCheckSelected.Enabled = mnuResourceUncheckSelected.Enabled = mnuResourceCopyName.Enabled = mnuResourceCopySource.Enabled = !busy && selected;
            mnuResourceOpenReadOnly.Enabled = mnuResourceProperties.Enabled = !busy && lvwAvailableResources.SelectedItems.Count == 1;
            tsbRemoveQueuedResources.Enabled = mnuQueueRemoveSelected.Enabled = mnuQueueValidate.Enabled = mnuQueueCopyDestination.Enabled = !busy && qselected; tsbClearExtractionQueue.Enabled = mnuQueueClear.Enabled = tsbValidateQueue.Enabled = mnuQueueSelectAll.Enabled = !busy && queued;
            mnuQueueProperties.Enabled = !busy && lvwExtractionQueue.SelectedItems.Count == 1; btnExtractResources.Enabled = !busy && queued; btnStopExtraction.Enabled = busy;
        }
    }
}
