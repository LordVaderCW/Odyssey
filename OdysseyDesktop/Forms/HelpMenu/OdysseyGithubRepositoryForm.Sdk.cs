// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Odyssey.Classes.Global.Application;
using Odyssey.Classes.Systems.Repositories;
using OdysseyDesktop.Services;
namespace OdysseyDesktop.Forms.HelpMenu
{
    public partial class OdysseyGithubRepositoryForm : IDesktopSessionForm
    {
        private DesktopSession session;
        private CancellationTokenSource cancellation;
        private GithubIssue[] issues = new GithubIssue[0];
        private bool rendering;
        public GithubRepositoryClient Client { get; set; } = new GithubRepositoryClient();
        public GithubRepositorySnapshot Snapshot { get; private set; }
        public GithubUpdateCheck UpdateCheck { get; private set; }
        public GithubDownloadResult LastDownload { get; private set; }
        public string LastError { get; private set; }
        public bool IsBusy => cancellation != null;
        public Task CurrentOperation { get; private set; }
        public Action<string> Launch { get; set; } = url => Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        public Func<GithubAsset,string> RequestDownloadPath { get; set; }
        private T Selected<T>(ListView list) where T:class => list.SelectedItems.Count == 1 ? list.SelectedItems[0].Tag as T : null;
        private void InitializeSdkForm()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            txtRepositoryUrl.ReadOnly = true; txtRepositoryUrl.Text = Client.RepositoryUrl;
            lblDescription.Text = "Browse public repository data. Downloads are saved only when selected; opening an issue link does not submit it.";
            rtbRepositoryDescription.Clear(); rtbReleaseNotes.Clear(); cboReleaseAssets.Items.Clear(); cboCommitBranch.Items.Clear();
            cboIssueState.SelectedIndex = 0; cboCommitCount.SelectedIndex = 0;
            mnuDownloadLatestRelease.Text = "Choose latest release asset...";
            ttpRepository.SetToolTip(txtIssueSearch,"Filter title, number, author and labels within the fetched first page; this is not a repository-wide search.");
            ttpRepository.SetToolTip(btnCheckForUpdates,"Compare the latest stable numeric tag with the installed SDK assembly version. No installation or download.");
            RequestDownloadPath = asset => { sfdDownloadAsset.FileName = SafeName(asset.Name); return sfdDownloadAsset.ShowDialog(this) == DialogResult.OK ? sfdDownloadAsset.FileName : null; };
            tsbRefresh.Click += async delegate { await RefreshAsync(); }; btnSearchIssues.Click += async delegate { await RefreshIssuesAsync(); };
            txtIssueSearch.TextChanged += delegate { RenderIssues(); }; txtIssueSearch.KeyDown += (s,e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; RenderIssues(); } };
            cboIssueState.SelectedIndexChanged += async delegate { if (!rendering && Snapshot != null) await RefreshIssuesAsync(); };
            btnRefreshCommits.Click += async delegate { await RefreshCommitsAsync(); };
            btnCheckForUpdates.Click += async delegate { await CheckUpdatesAsync(); };
            btnCancelOperation.Click += delegate { cancellation?.Cancel(); }; btnClose.Click += delegate { Close(); };
            btnOpenRepository.Click += delegate { Run(() => Open(Client.RepositoryUrl)); }; btnCopyRepositoryUrl.Click += delegate { Run(() => Copy(Client.RepositoryUrl)); };
            Wire(() => Open(Client.RepositoryUrl+"/tree/"+Uri.EscapeDataString(Snapshot.Repository.DefaultBranch)),tsbOpenSourceCode);
            Wire(() => Open(Client.RepositoryUrl+"/issues/new/choose"),tsbReportIssue); btnNewIssue.Click += delegate { Run(() => Open(Client.RepositoryUrl+"/issues/new/choose")); };
            Wire(() => Open(Client.RepositoryUrl+"/discussions"),tsbDiscussions); Wire(() => Open(Client.RepositoryUrl+"/pulls"),tsbContribute);
            lnkReadme.LinkClicked += delegate { Run(() => Open(Client.RepositoryUrl+"#readme")); }; lnkDocumentation.LinkClicked += delegate { Run(() => Open(Client.RepositoryUrl+"/tree/HEAD/Documentation")); };
            lnkLicense.LinkClicked += delegate { Run(() => Open(Client.RepositoryUrl+"/blob/HEAD/LICENSE")); }; lnkWiki.LinkClicked += delegate { Run(() => Open(Client.RepositoryUrl+"/wiki")); };
            foreach (var box in new[] { rtbReleaseNotes,rtbRepositoryDescription }) box.LinkClicked += (s,e) => Run(() => Open(e.LinkText));
            Wire(() => Open(Selected<GithubRelease>(lvwReleases)?.Url),mnuReleaseOpen); Wire(() => Copy(Selected<GithubRelease>(lvwReleases)?.Tag),mnuReleaseCopyTag); Wire(() => Copy(Selected<GithubRelease>(lvwReleases)?.Url),mnuReleaseCopyUrl);
            Wire(() => Open(Selected<GithubIssue>(lvwIssues)?.Url),mnuIssueOpen); Wire(() => Copy(Selected<GithubIssue>(lvwIssues)?.Number.ToString()),mnuIssueCopyNumber); Wire(() => Copy(Selected<GithubIssue>(lvwIssues)?.Url),mnuIssueCopyUrl);
            Wire(() => Open(Selected<GithubCommit>(lvwCommits)?.Url),mnuCommitOpen); Wire(() => Copy(Selected<GithubCommit>(lvwCommits)?.Sha),mnuCommitCopySHA); Wire(() => Copy(Selected<GithubCommit>(lvwCommits)?.Url),mnuCommitCopyUrl);
            Wire(() => Open(Selected<GithubBranch>(lvwBranches)?.Url),mnuBranchOpen); Wire(() => Copy(Selected<GithubBranch>(lvwBranches)?.Name),mnuBranchCopyName); Wire(() => Copy(Selected<GithubBranch>(lvwBranches)?.Sha),mnuBranchCopySHA);
            Wire(() => Open(Selected<GithubContributor>(lvwContributors)?.Url),mnuContributorOpen); Wire(() => Copy(Selected<GithubContributor>(lvwContributors)?.Name),mnuContributorCopyName); Wire(() => Copy(Selected<GithubContributor>(lvwContributors)?.Url),mnuContributorCopyUrl);
            lvwReleases.SelectedIndexChanged += delegate { ShowRelease(); }; cboReleaseAssets.SelectedIndexChanged += delegate { UpdateState(); };
            foreach (var list in new[] { lvwIssues,lvwCommits,lvwBranches,lvwContributors }) list.SelectedIndexChanged += delegate { UpdateState(); };
            lvwReleases.DoubleClick += delegate { Run(() => Open(Selected<GithubRelease>(lvwReleases)?.Url)); }; lvwIssues.DoubleClick += delegate { Run(() => Open(Selected<GithubIssue>(lvwIssues)?.Url)); }; lvwCommits.DoubleClick += delegate { Run(() => Open(Selected<GithubCommit>(lvwCommits)?.Url)); }; lvwBranches.DoubleClick += delegate { Run(() => Open(Selected<GithubBranch>(lvwBranches)?.Url)); }; lvwContributors.DoubleClick += delegate { Run(() => Open(Selected<GithubContributor>(lvwContributors)?.Url)); };
            btnOpenRelease.Click += delegate { Run(() => Open(Selected<GithubRelease>(lvwReleases)?.Url)); }; btnDownloadAsset.Click += async delegate { await DownloadDialogAsync(cboReleaseAssets.SelectedItem as GithubAsset); };
            mnuDownloadSource.Click += async delegate { if (Snapshot != null) await DownloadDialogAsync(Client.SourceArchive(Snapshot.Repository.DefaultBranch)); };
            Wire(ChooseLatestRelease,mnuDownloadLatestRelease);
            Shown += async delegate { if (Snapshot == null && !IsBusy) await RefreshAsync(); }; FormClosing += delegate { cancellation?.Cancel(); }; Disposed += delegate { cancellation?.Cancel(); };
            Status("Public GitHub data has not been requested yet."); UpdateState();
        }
        public void BindSession(DesktopSession value) { session = value ?? throw new ArgumentNullException(nameof(value)); UpdateState(); }
        private void Wire(Action action,params ToolStripItem[] items) { foreach (var item in items) item.Click += delegate { Run(action); }; }
        private void Run(Action action) { try { action(); } catch (Exception e) { LastError = e.Message; Status(e.Message); } }
        private void Open(string url) { if (!String.IsNullOrEmpty(url)) Launch(GithubRepositoryClient.PublicUrl(url)); }
        private void Copy(string value) { if (!String.IsNullOrEmpty(value)) { Clipboard.SetText(value); Status("Copied to clipboard."); } }
        private static string SafeName(string value) { string name = new string(Path.GetFileName(value ?? "download").Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c).ToArray()); return String.IsNullOrWhiteSpace(name) ? "download" : name; }
        private static string Date(DateTime? value) => value.HasValue ? value.Value.ToLocalTime().ToString("g") : "Not reported";
        private void Status(string text) { stlStatus.Text = text; stlStatus.ToolTipText = text; }
        public Task RefreshAsync()
        {
            var client = Client; int count = CommitCount();
            return CurrentOperation = OperateAsync("Reading public repository...",token => client.ReadSnapshot(null,count,token),snapshot => {
                Snapshot = snapshot; issues = snapshot.Issues; rendering = true; cboIssueState.SelectedIndex = 0; rendering = false; RenderSnapshot();
                Status(snapshot.Problems.Length == 0 ? "Repository loaded. Lists show only the first page; see Overview for coverage." : String.Join(" ",snapshot.Problems));
            });
        }
        public Task RefreshIssuesAsync()
        { string state = new[] { "open","closed","all" }[Math.Max(0,cboIssueState.SelectedIndex)]; var client = Client; return CurrentOperation = OperateAsync("Reading "+state+" issues...",token => client.ReadIssues(state,token),result => { issues = result; RenderIssues(); Status("Showing the fetched first page of "+state+" issues, excluding pull requests. Text filter applies only to this page."); }); }
        private int CommitCount() { int count; return Int32.TryParse(Convert.ToString(cboCommitCount.SelectedItem),out count) ? count : 25; }
        public Task RefreshCommitsAsync()
        { var client = Client; string branch = Convert.ToString(cboCommitBranch.SelectedItem); int count = CommitCount(); return CurrentOperation = OperateAsync("Reading commits...",token => client.ReadCommits(branch,count,token),result => { RenderCommits(result); Status("Showing up to "+count+" commits from "+branch+"."); }); }
        public Task CheckUpdatesAsync()
        { var client = Client; return CurrentOperation = OperateAsync("Checking latest stable release...",token => client.CheckForUpdates(typeof(clsMain).Assembly.GetName().Version,token),result => { UpdateCheck = result; rtbRepositoryDescription.AppendText("\n\nUpdate check:\n"+result.Explanation); tabRepository.SelectedTab = tpgOverview; Status(result.Explanation); }); }
        private async Task OperateAsync<T>(string message,Func<CancellationToken,T> work,Action<T> accept,bool committedResult = false)
        {
            if (IsBusy) return; var source = new CancellationTokenSource(); cancellation = source; LastError = null; UpdateState(); Status(message);
            try { var result = await Task.Run(() => work(source.Token)); if (IsDisposed || Disposing) return; if (!committedResult) source.Token.ThrowIfCancellationRequested(); accept(result); stlConnectionStatus.Text = "Last operation completed"; }
            catch (OperationCanceledException) { if (!IsDisposed && !Disposing) Status("Cancelled. Previously displayed data and existing destination files were retained."); }
            catch (Exception e) { if (!IsDisposed && !Disposing) { LastError = e.Message; Status(e.Message); stlConnectionStatus.Text = "Operation failed; previous data retained"; } }
            finally { cancellation = null; source.Dispose(); if (!IsDisposed && !Disposing) UpdateState(); }
        }
        private async Task DownloadDialogAsync(GithubAsset asset)
        { if (asset == null || IsBusy) return; try { string path = RequestDownloadPath(asset); if (path != null) await DownloadAsync(asset,path,File.Exists(path)); } catch (Exception e) { LastError = e.Message; Status(e.Message); } }
        public Task DownloadAsync(GithubAsset asset,string path,bool overwrite)
        {
            var client = Client; var progress = new Progress<Tuple<long,long>>(p => { if (!IsDisposed && !Disposing && IsBusy) Status("Downloading "+p.Item1.ToString("N0")+" bytes"+(p.Item2 >= 0 ? " of "+p.Item2.ToString("N0") : "")+"..."); });
            return CurrentOperation = OperateAsync("Downloading selected file...",token => client.Download(asset,path,overwrite,EnsureDownloadOutput,token,(done,total) => ((IProgress<Tuple<long,long>>)progress).Report(Tuple.Create(done,total))),result => { LastDownload = result; Status("Saved "+result.Path+". "+(result.DigestVerified ? "GitHub SHA-256 verified." : "SHA-256 calculated; GitHub supplied no digest.")+" Nothing installed or extracted."); },true);
        }
        private void EnsureDownloadOutput(string path)
        {
            if (session == null) throw new InvalidOperationException("Bind the Desktop session before downloading."); session.EnsureWritableOutput(path);
            string full = Path.GetFullPath(path),application = Path.GetFullPath(AppDomain.CurrentDomain.BaseDirectory).TrimEnd(Path.DirectorySeparatorChar)+Path.DirectorySeparatorChar;
            if (full.StartsWith(application,StringComparison.OrdinalIgnoreCase)) throw new IOException("Choose a download folder outside the running application's directory.");
            if (String.Equals(full,Path.GetFullPath(session.SettingsPath),StringComparison.OrdinalIgnoreCase)) throw new IOException("A download cannot replace Desktop settings.");
        }
        private void RenderSnapshot()
        {
            var info = Snapshot.Repository; txtRepositoryUrl.Text = info.Url; lblRepositoryOwner.Text = "Owner: "+Client.Owner; lblDefaultBranch.Text = "Default branch: "+info.DefaultBranch; lblRepositoryLicense.Text = "License: "+info.License;
            lblRepositoryStars.Text = "Stars: "+info.Stars; lblRepositoryForks.Text = "Forks: "+info.Forks; lblOpenIssues.Text = "Issues / PRs: "+info.OpenIssueAndPullRequestCount; lblLastUpdated.Text = "Updated: "+Date(info.UpdatedUtc); lblLatestRelease.Text = "Latest fetched release: "+(Snapshot.Releases.FirstOrDefault()?.Tag ?? "None available");
            rtbRepositoryDescription.Text = info.FullName+"\n\n"+info.Description+"\n\nCaptured: "+Date(Snapshot.CapturedUtc)+"\n\n"+String.Join("\n",Snapshot.Coverage)+"\n\n"+String.Join("\n",Snapshot.Problems);
            lvwReleases.Items.Clear(); foreach (var item in Snapshot.Releases) lvwReleases.Items.Add(new ListViewItem(new[] { item.Name,item.Tag,Date(item.PublishedUtc),item.Author,item.Draft ? "Draft" : item.Prerelease ? "Prerelease" : "Stable",item.Assets.Length.ToString() }) { Tag = item });
            lvwBranches.Items.Clear(); foreach (var item in Snapshot.Branches) lvwBranches.Items.Add(new ListViewItem(new[] { item.Name,item.Sha,item.Protected ? "Yes" : "No",item.Name == info.DefaultBranch ? "Yes" : "No" }) { Tag = item });
            cboCommitBranch.Items.Clear(); cboCommitBranch.Items.AddRange(Snapshot.Branches.Select(b => b.Name).Concat(new[] { info.DefaultBranch }).Distinct().Cast<object>().ToArray()); cboCommitBranch.SelectedItem = info.DefaultBranch;
            lvwContributors.Items.Clear(); foreach (var item in Snapshot.Contributors) lvwContributors.Items.Add(new ListViewItem(new[] { item.Name,item.Type,item.Contributions.ToString(),item.Url }) { Tag = item });
            RenderIssues(); RenderCommits(Snapshot.Commits); ShowRelease(); UpdateState();
        }
        private void RenderIssues()
        { string query = txtIssueSearch.Text.Trim(); lvwIssues.Items.Clear(); foreach (var item in issues.Where(i => (i.Number+" "+i.Title+" "+i.Author+" "+String.Join(" ",i.Labels)).IndexOf(query,StringComparison.OrdinalIgnoreCase) >= 0)) lvwIssues.Items.Add(new ListViewItem(new[] { item.Number.ToString(),item.Title,item.State,item.Author,String.Join(", ",item.Labels),Date(item.UpdatedUtc) }) { Tag = item }); UpdateState(); }
        private void RenderCommits(GithubCommit[] commits)
        { lvwCommits.Items.Clear(); foreach (var item in commits) lvwCommits.Items.Add(new ListViewItem(new[] { item.Sha,item.Message.Split('\n')[0],item.Author,Date(item.DateUtc) }) { Tag = item,ToolTipText = item.Message }); UpdateState(); }
        private void ShowRelease()
        { var release = Selected<GithubRelease>(lvwReleases); rtbReleaseNotes.Text = release?.Notes ?? "Select a release to read its notes and choose an asset."; cboReleaseAssets.Items.Clear(); if (release != null) cboReleaseAssets.Items.AddRange(release.Assets); if (cboReleaseAssets.Items.Count > 0) cboReleaseAssets.SelectedIndex = 0; UpdateState(); }
        private void ChooseLatestRelease()
        { var release = Snapshot?.Releases.Where(r => !r.Prerelease && !r.Draft).OrderByDescending(r => r.PublishedUtc).FirstOrDefault(); if (release == null) { Status("No stable release exists in the fetched page. Check for Updates queries GitHub's latest stable endpoint."); return; } tabRepository.SelectedTab = tpgReleases; foreach (ListViewItem row in lvwReleases.Items) row.Selected = ReferenceEquals(row.Tag,release); ShowRelease(); Status("Choose an asset, then Download. No file was downloaded automatically."); }
        private void UpdateState()
        {
            bool idle = !IsBusy,loaded = Snapshot != null; tsbRefresh.Enabled = btnCheckForUpdates.Enabled = idle; btnCancelOperation.Enabled = !idle; stpRepositoryProgress.Style = IsBusy ? ProgressBarStyle.Marquee : ProgressBarStyle.Blocks; stpRepositoryProgress.Visible = IsBusy;
            tsbOpenSourceCode.Enabled = loaded; mnuDownloadSource.Enabled = idle && loaded && session != null; mnuDownloadLatestRelease.Enabled = loaded && Snapshot.Releases.Length > 0; tsbDownload.Enabled = mnuDownloadSource.Enabled || mnuDownloadLatestRelease.Enabled;
            tsbReportIssue.Enabled = btnNewIssue.Enabled = !loaded || Snapshot.Repository.HasIssues; tsbDiscussions.Enabled = loaded && Snapshot.Repository.HasDiscussions; lnkWiki.Enabled = loaded && Snapshot.Repository.HasWiki;
            btnSearchIssues.Enabled = cboIssueState.Enabled = idle && loaded && Snapshot.Repository.HasIssues; btnRefreshCommits.Enabled = cboCommitBranch.Enabled = cboCommitCount.Enabled = idle && loaded;
            bool release = Selected<GithubRelease>(lvwReleases) != null; cboReleaseAssets.Enabled = idle && cboReleaseAssets.Items.Count > 0; btnDownloadAsset.Enabled = idle && session != null && cboReleaseAssets.SelectedItem is GithubAsset; btnOpenRelease.Enabled = release;
            foreach (var item in new[] { mnuReleaseOpen,mnuReleaseCopyTag,mnuReleaseCopyUrl }) item.Enabled = release;
            foreach (var item in new[] { mnuIssueOpen,mnuIssueCopyNumber,mnuIssueCopyUrl }) item.Enabled = Selected<GithubIssue>(lvwIssues) != null;
            foreach (var item in new[] { mnuCommitOpen,mnuCommitCopySHA,mnuCommitCopyUrl }) item.Enabled = Selected<GithubCommit>(lvwCommits) != null;
            foreach (var item in new[] { mnuBranchOpen,mnuBranchCopyName,mnuBranchCopySHA }) item.Enabled = Selected<GithubBranch>(lvwBranches) != null;
            foreach (var item in new[] { mnuContributorOpen,mnuContributorCopyName,mnuContributorCopyUrl }) item.Enabled = Selected<GithubContributor>(lvwContributors) != null;
            stlRateLimit.Text = "API remaining: "+(Client.RateLimitRemaining?.ToString() ?? "unknown"); stlRateLimit.ToolTipText = Client.RetryAfterUtc.HasValue ? "Retry after "+Date(Client.RetryAfterUtc) : "Reset: "+Date(Client.RateLimitResetUtc);
        }
    }
}
