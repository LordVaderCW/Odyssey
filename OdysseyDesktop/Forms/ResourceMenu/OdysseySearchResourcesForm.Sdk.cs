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
using Odyssey.Classes.Systems.Resources;
using Odyssey.Classes.Systems.Resources.Search;
using OdysseyDesktop.Services;

namespace OdysseyDesktop.Forms.ResourceMenu
{
    public partial class OdysseySearchResourcesForm : IDesktopSessionForm
    {
        private DesktopSession session;
        private CancellationTokenSource cancellation;
        private bool closing;
        private int contextVersion;
        public ResourceDiscoveryReport Report { get; private set; }
        public Task CurrentOperation { get; private set; }
        public bool IsSearching => cancellation != null;
        public Func<ResourceOpenRequest,bool> OpenResource { get; set; }
        public Func<string> RequestExtractionDirectory { get; set; }
        public Func<string> RequestExportPath { get; set; }
        public Action<string> OpenLocation { get; set; }
        private void InitializeSdkForm()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            cboGameInstallation.SelectedIndex = cboResourceType.SelectedIndex = 0;
            cboGameInstallation.Items.AddRange(new object[] { "KotOR (K1) installations","KotOR II (K2) installations" });
            for (int i = 0; i < clbResourceSources.Items.Count; i++) clbResourceSources.SetItemChecked(i,i != 8 && i != 9);
            RequestExtractionDirectory = () => fbdExtractionDirectory.ShowDialog(this) == DialogResult.OK ? fbdExtractionDirectory.SelectedPath : null;
            RequestExportPath = () => sfdSearchResults.ShowDialog(this) == DialogResult.OK ? sfdSearchResults.FileName : null;
            OpenLocation = path => Process.Start(new ProcessStartInfo("explorer.exe","/select,\"" + path + "\"") { UseShellExecute = true });
            lblSearchDescription.Text = "Names only. Blank = all; wildcards match a whole filename or ResRef.";
            ttpSearch.SetToolTip(chkIncludeDuplicates,"Keep each source's copy. If unchecked, keep the first name found per game; this is not game load precedence.");
            ttpSearch.SetToolTip(chkExactName,"Match the whole filename or ResRef. Wildcards already use whole-name matching.");
            ttpSearch.SetToolTip(clbResourceSources,"Project, Override, Texture, Save, Workshop and Lip roots include their archives independently. Loose Files covers the installation root and Movies. Other game archives are filtered by format.");
            ttpSearch.SetToolTip(mnuResultAddToProject.Owner,"Copy one selected resource into the open project's Resources directory.");
            lblSearchStatus.AutoSize = false; lblSearchStatus.AutoEllipsis = true; lblSearchStatus.Width = ClientSize.Width-220; lblSearchStatus.Height = 24;
            lvwSearchResults.HideSelection = false; lvwSearchResults.MultiSelect = true;
            btnSearch.Click += async delegate { await SearchAsync(); };
            cboResourceName.KeyDown += async delegate(object sender,KeyEventArgs e) { if (e.KeyCode == Keys.Enter) { e.Handled = e.SuppressKeyPress = true; await SearchAsync(); } };
            btnStopSearch.Click += delegate { StopSearch(); };
            btnClose.Click += delegate { Close(); };
            btnSelectAllSources.Click += delegate { SetSources(true); }; btnClearSources.Click += delegate { SetSources(false); };
            chkUseWildcards.CheckedChanged += delegate { if (chkUseWildcards.Checked) chkRegularExpression.Checked = false; UpdateState(); };
            chkRegularExpression.CheckedChanged += delegate { if (chkRegularExpression.Checked) chkUseWildcards.Checked = false; UpdateState(); };
            cboGameInstallation.SelectedIndexChanged += delegate { UpdateState(); };
            btnOpenResource.Click += delegate { Run(() => OpenSelected(false)); }; mnuResultOpen.Click += delegate { Run(() => OpenSelected(false)); };
            mnuResultOpenReadOnly.Click += delegate { Run(() => OpenSelected(true)); }; lvwSearchResults.DoubleClick += delegate { Run(() => OpenSelected(false)); };
            btnExtractSelected.Click += delegate { Run(Extract); }; mnuResultExtract.Click += delegate { Run(Extract); };
            btnExportResults.Click += delegate { Run(() => { string path = RequestExportPath(); if (path != null) ExportTo(path); }); };
            mnuResultAddToProject.Click += delegate { Run(() => { var item = Single(); string path = ResourceDocuments.CopyToProject(Browser(item),session,item.GameIndex,item.Read(session.App.Resources,64*1024*1024)); Status("Working copy added: " + path); }); };
            mnuResultOpenLocation.Click += delegate { Run(() => { string path = Single().Path; if (!File.Exists(path)) throw new FileNotFoundException("The resource source no longer exists.",path); OpenLocation(path); }); };
            mnuResultCopyName.Click += delegate { Run(() => Copy(r => r.Name)); }; mnuResultCopyPath.Click += delegate { Run(() => Copy(r => r.Path)); }; mnuResultCopyDetails.Click += delegate { Run(() => Copy(Details)); };
            mnuResultSelectAll.Click += delegate { foreach (ListViewItem row in lvwSearchResults.Items) row.Selected = true; };
            mnuResultProperties.Click += delegate { Preview(); rtbResourceDetails.Focus(); };
            lvwSearchResults.SelectedIndexChanged += delegate { UpdateState(); Preview(); };
            FormClosing += delegate { closing = true; cancellation?.Cancel(); };
            Disposed += delegate { if (session != null) session.Changed -= SessionChanged; };
            UpdateState(); Preview();
        }
        public void BindSession(DesktopSession value)
        { if (session != null) session.Changed -= SessionChanged; session = value ?? throw new ArgumentNullException(nameof(value)); session.Changed += SessionChanged; SessionChanged(this,EventArgs.Empty); }
        private void SessionChanged(object sender,EventArgs args)
        { contextVersion++; cancellation?.Cancel(); Report = null; lvwSearchResults.Items.Clear(); Preview(); UpdateState(); Status("Choose a resource name and sources, then Search."); }
        private void SetSources(bool value) { for (int i = 0; i < clbResourceSources.Items.Count; i++) clbResourceSources.SetItemChecked(i,value); }
        public void StopSearch() { cancellation?.Cancel(); Status("Stopping; completed results will be retained."); }
        private void Status(string text) { if (!IsDisposed) { lblSearchStatus.Text = text; ttpSearch.SetToolTip(lblSearchStatus,text); } }
        private void Run(Action action) { try { action(); } catch (Exception error) { Status(error.Message); rtbResourceDetails.Text = error.Message; } }
        private ResourceDiscoveryQuery CaptureQuery()
        {
            if (session == null) throw new InvalidOperationException("Open Search Resources from an SDK desktop session.");
            int scope = cboGameInstallation.SelectedIndex; var games = new List<OdysseyGameContext>();
            if (scope == 1) { if (session.GameIndex < 0) throw new InvalidOperationException("Select an active game in the main window first."); games.Add(session.App.GetGame(session.GameIndex)); }
            else if (scope != 2) foreach (var profile in session.GetInstallations()) { if (scope >= 3 && profile.GameVersion != scope-3) continue; games.Add(new OdysseyGameContext(profile.GameVersion,profile.DirectoryPath,profile)); }
            if (scope == 2 && session.Project == null) throw new InvalidOperationException("Open a project before searching its resources.");
            var roots = new List<string>();
            if (session.Project != null) {
                roots.Add(session.Project.ProjectDirectory); string manifest = session.Project.Project.ModManifestPath;
                if (!String.IsNullOrWhiteSpace(manifest)) roots.Add(Path.GetDirectoryName(Path.GetFullPath(Path.Combine(session.Project.ProjectDirectory,manifest))));
            }
            ResourceDiscoverySources sources = ResourceDiscoverySources.None; foreach (int index in clbResourceSources.CheckedIndices) sources |= (ResourceDiscoverySources)(1 << index);
            if (scope == 2 && (sources & ResourceDiscoverySources.Project) == 0) throw new InvalidOperationException("Enable Project Resources for the Current Project scope.");
            if (scope == 2) sources = ResourceDiscoverySources.Project;
            if (scope >= 3 && session.Project != null && session.Project.ProjectKotorVersionIndex != scope-3) roots.Clear();
            if (games.Count == 0 && roots.Count == 0) throw new InvalidOperationException("Configure a game installation or open a project first.");
            return new ResourceDiscoveryQuery { Name = cboResourceName.Text,Extension = cboResourceType.SelectedIndex == 0 ? null : cboResourceType.Text.Split(' ')[0],
                MatchCase = chkMatchCase.Checked,ExactName = chkExactName.Checked,Wildcards = chkUseWildcards.Checked,RegularExpression = chkRegularExpression.Checked,
                IncludeDuplicates = chkIncludeDuplicates.Checked,Recursive = chkSearchSubdirectories.Checked,Sources = sources,Games = games.ToArray(),
                ProjectDirectories = roots.Distinct(StringComparer.OrdinalIgnoreCase).ToArray(),ProjectGameIndex = session.Project?.ProjectKotorVersionIndex ?? -1 };
        }
        public Task SearchAsync() { if (IsSearching) return CurrentOperation ?? Task.FromResult(0); CurrentOperation = SearchCoreAsync(); return CurrentOperation; }
        private async Task SearchCoreAsync()
        {
            if (closing || IsDisposed) return; int version = contextVersion; CancellationTokenSource operation = null;
            try {
                var query = CaptureQuery(); ResourceDiscovery.Validate(query); erpSearch.SetError(cboResourceName,"");
                operation = new CancellationTokenSource(); cancellation = operation; UpdateState(); prgSearch.Style = ProgressBarStyle.Marquee; Status("Searching source indexes…");
                var progress = new Progress<int>(count => { if (!closing && !IsDisposed && cancellation == operation && version == contextVersion) Status("Examined " + count + " resources…"); });
                var report = await Task.Run(() => { if ((query.Sources & ResourceDiscoverySources.Workshop) != 0) query.SteamLibraries = clsPathManager.GetAllSteamLibraries(); return ResourceDiscovery.Search(query,operation.Token,count => ((IProgress<int>)progress).Report(count)); });
                if (closing || IsDisposed || version != contextVersion) return; Report = report;
                lvwSearchResults.BeginUpdate(); try { lvwSearchResults.Items.Clear(); foreach (var item in Report.Resources) lvwSearchResults.Items.Add(new ListViewItem(new[] { item.Name,Path.GetExtension(item.Name).TrimStart('.').ToUpperInvariant(),item.Source + " / " + GameName(item.GameIndex),item.Entry == null ? "(loose file)" : Path.GetFileName(item.Path),ResourceSize(item),item.Path }) { Tag = item }); } finally { lvwSearchResults.EndUpdate(); }
                if (!cboResourceName.Items.Contains(query.Name)) { cboResourceName.Items.Insert(0,query.Name); while (cboResourceName.Items.Count > 20) cboResourceName.Items.RemoveAt(cboResourceName.Items.Count-1); }
                Status(Coverage()); if (lvwSearchResults.Items.Count > 0) lvwSearchResults.Items[0].Selected = true; Preview();
            } catch (Exception error) { if (!closing && !IsDisposed) { erpSearch.SetError(cboResourceName,error.Message); Status(error.Message); } }
            finally { if (operation != null) { if (cancellation == operation) cancellation = null; operation.Dispose(); } if (!closing && !IsDisposed) { prgSearch.Style = ProgressBarStyle.Blocks; UpdateState(); } }
        }
        private static string GameName(int game) => game < 0 ? "game unknown" : "K" + (game+1);
        private static string ResourceSize(DiscoveredResource item) => item.Length < 0 ? "Not read (KEY index)" : item.Length + " bytes";
        private static string Details(DiscoveredResource item) => item.Name + Environment.NewLine + "Game: " + GameName(item.GameIndex) + Environment.NewLine + (item.Game == null ? "" : "Installation: " + item.Game.DirectoryPath + Environment.NewLine) + "Source: " + item.Source + Environment.NewLine + "Location: " + item.Path + Environment.NewLine + "Size: " + ResourceSize(item) + Environment.NewLine + (item.Entry == null ? "Loose file or archive container." : "Archive member; resource ID " + item.Entry.ResourceID + ", offset " + item.Entry.Offset + ".") + Environment.NewLine + "Metadata only; contents have not been validated.";
        private string Coverage() => Report == null ? "No search results." : Report.Resources.Count + " matches; " + Report.Examined + " examined; " + Report.DuplicatesSuppressed + " same-name copies hidden; " + Report.Problems.Count + " coverage messages." + (Report.Cancelled ? " Cancelled." : "") + (Report.Truncated ? " Limited; narrow the search." : "");
        private void Preview()
        { string text = Coverage(); if (Report != null) text += Environment.NewLine + String.Join(Environment.NewLine,Report.Problems.Take(30)); if (lvwSearchResults.SelectedItems.Count == 1) text = Details(Single()) + Environment.NewLine + Environment.NewLine + text; rtbResourceDetails.Text = text; }
        private DiscoveredResource Single() { if (lvwSearchResults.SelectedItems.Count != 1) throw new InvalidOperationException("Select one resource."); return (DiscoveredResource)lvwSearchResults.SelectedItems[0].Tag; }
        private static BrowserResource Browser(DiscoveredResource item) => item.Entry == null ? BrowserResource.FromFile(item.Path) : BrowserResource.FromArchive(item.Source,item.Entry);
        private void OpenSelected(bool readOnly) { var item = Single(); item.EnsureUnchanged(); if (OpenResource == null) throw new InvalidOperationException("Open this window from the desktop main window to open resources."); if (item.Game != null && !String.Equals(item.Game.DirectoryPath,session.App.GetGame(item.GameIndex).DirectoryPath,StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("Activate this installation in Game Configuration before opening resources with its game tables: " + item.Game.DirectoryPath + ". You can still extract this result."); if (!OpenResource(new ResourceOpenRequest(Browser(item),item.GameIndex,readOnly))) throw new InvalidOperationException("Opening the resource was cancelled."); }
        private void Copy(Func<DiscoveredResource,string> text) { string result = String.Join(Environment.NewLine,lvwSearchResults.SelectedItems.Cast<ListViewItem>().Select(row => text((DiscoveredResource)row.Tag))); if (result.Length > 0) Clipboard.SetText(result); }
        private void Extract() { string directory = RequestExtractionDirectory(); if (directory != null) ExtractSelectedTo(directory); }
        public void ExtractSelectedTo(string directory)
        {
            if (session == null || IsSearching) throw new InvalidOperationException("Wait for the search to finish before extracting.");
            var selected = lvwSearchResults.SelectedItems.Cast<ListViewItem>().Select(row => (DiscoveredResource)row.Tag).ToArray();
            if (selected.Length == 0) throw new InvalidOperationException("Select resources to extract.");
            var package = new Dictionary<string,byte[]>(StringComparer.OrdinalIgnoreCase); long total = 0;
            foreach (var item in selected) {
                string output = Path.GetFullPath(Path.Combine(directory,item.Name)); session.EnsureWritableOutput(output);
                if (selected.Any(source => String.Equals(Path.GetFullPath(source.Path),output,StringComparison.OrdinalIgnoreCase))) throw new IOException("Choose an extraction directory outside the selected source files.");
                if (package.ContainsKey(item.Name)) throw new IOException("Several selected sources contain " + item.Name + ". Select one version before extracting to a flat directory.");
                byte[] bytes = item.Read(session.App.Resources,64*1024*1024); total += bytes.Length; if (total > 256L*1024*1024) throw new InvalidDataException("Selected resources exceed the 256 MiB extraction limit."); package.Add(item.Name,bytes);
            }
            ResourcePackageWriter.Write(directory,package,false,true); Status("Extracted " + package.Count + " resources to " + Path.GetFullPath(directory) + ". Existing different files were not replaced.");
        }
        public void ExportTo(string path) { if (session == null || Report == null || IsSearching) throw new InvalidOperationException("Complete a search before exporting."); session.EnsureWritableOutput(path); ResourceFileWriter.Write(path,new UTF8Encoding(false).GetBytes(ResourceDiscovery.Export(Report,Path.GetExtension(path))),true,true); Status("Exported results and coverage to " + path); }
        private void UpdateState()
        {
            bool busy = IsSearching,single = lvwSearchResults.SelectedItems.Count == 1,selected = lvwSearchResults.SelectedItems.Count > 0;
            foreach (Control control in grpSearchCriteria.Controls) control.Enabled = !busy; btnStopSearch.Enabled = busy;
            clbResourceSources.Enabled = btnSelectAllSources.Enabled = btnClearSources.Enabled = !busy;
            chkExactName.Enabled = !busy && !chkUseWildcards.Checked;
            btnOpenResource.Enabled = mnuResultOpen.Enabled = mnuResultOpenReadOnly.Enabled = !busy && single;
            btnExtractSelected.Enabled = mnuResultExtract.Enabled = !busy && selected;
            mnuResultAddToProject.Enabled = !busy && single && session?.Project != null && !session.Project.IsReadOnly;
            mnuResultOpenLocation.Enabled = mnuResultProperties.Enabled = !busy && single;
            mnuResultCopyName.Enabled = mnuResultCopyPath.Enabled = mnuResultCopyDetails.Enabled = !busy && selected;
            mnuResultSelectAll.Enabled = !busy && lvwSearchResults.Items.Count > 0; btnExportResults.Enabled = !busy && Report != null;
            lblResourceCount.Text = "Resources: " + lvwSearchResults.Items.Count;
        }
    }
}
