// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Odyssey.Classes.Systems.Diagnostics;
using Odyssey.Classes.Systems.Resources;
using OdysseyDesktop.Services;

namespace OdysseyDesktop.Forms.ToolsMenu
{
    public partial class OdysseySDKDiagnosticsForm : IDesktopSessionForm
    {
        private DesktopSession session;
        private CancellationTokenSource cancellation;
        private int contextVersion;
        private SdkDiagnosticCheck[] checks = new SdkDiagnosticCheck[0];
        private readonly List<SdkDiagnosticResult> results = new List<SdkDiagnosticResult>();
        public SdkInspectionSnapshot Snapshot { get; private set; }
        public SdkPerformanceSample Performance { get; private set; }
        public IList<SdkDiagnosticResult> Results => results.AsReadOnly();
        public bool IsBusy => cancellation != null;
        public Task CurrentOperation { get; private set; }
        public Func<string> RequestReportPath { get; set; }
        public Func<string> RequestLogPath { get; set; }
        private void InitializeSdkForm()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            RequestReportPath = () => sfdDiagnosticReport.ShowDialog(this) == DialogResult.OK ? sfdDiagnosticReport.FileName : null; RequestLogPath = () => sfdOutputLog.ShowDialog(this) == DialogResult.OK ? sfdOutputLog.FileName : null;
            lblFormDescription.Text = "Inspect SDK APIs, host runtime and bounded diagnostic checks.";
            rtbOutputLog.Clear(); rtbExceptionDetails.Clear(); rtbDiagnosticReport.Clear(); lblSubsystemCount.Text = "SDK namespaces"; tpgSubsystems.Text = "API namespaces"; tpgExceptions.Text = "Check exceptions"; colSubsystemName.Width = 330;
            tsbRefresh.Click += async delegate { await RefreshAsync(); }; mnuCategoryRefresh.Click += async delegate { await RefreshAsync(); }; tsbRunDiagnostics.Click += async delegate { await RunDiagnosticsAsync(); }; btnRunDiagnostics.Click += async delegate { await RunDiagnosticsAsync(); }; mnuCategoryRunDiagnostics.Click += async delegate { await RunDiagnosticsAsync(); };
            tsbCancelDiagnostics.Click += delegate { cancellation?.Cancel(); }; btnCancelDiagnostics.Click += delegate { cancellation?.Cancel(); }; btnClose.Click += delegate { Close(); };
            mnuCategoryExpandAll.Click += delegate { tvwDiagnosticCategories.ExpandAll(); }; mnuCategoryCollapseAll.Click += delegate { var selected = tvwDiagnosticCategories.SelectedNode; tvwDiagnosticCategories.CollapseAll(); tvwDiagnosticCategories.SelectedNode = selected ?? tvwDiagnosticCategories.Nodes.Cast<TreeNode>().FirstOrDefault(); }; mnuCategoryProperties.Click += delegate { ShowCategory(); };
            tvwDiagnosticCategories.AfterSelect += delegate { UpdateState(); }; tvwDiagnosticCategories.NodeMouseClick += delegate(object sender,TreeNodeMouseClickEventArgs e) { if (e.Button == MouseButtons.Right) tvwDiagnosticCategories.SelectedNode = e.Node; };
            foreach (var list in new[] { lvwSystemOverview,lvwSubsystems,lvwAssemblies,lvwCapabilities,lvwPerformance }) { list.HideSelection = false; list.DoubleClick += delegate { if (list.SelectedItems.Count == 1) ShowProperties(list.SelectedItems[0].Tag ?? new { Name = list.SelectedItems[0].Text,Value = list.SelectedItems[0].SubItems[1].Text }); }; }
            foreach (var toggle in new[] { tsbShowPassed,tsbShowErrors,tsbShowWarnings,tsbShowInformation }) toggle.CheckedChanged += delegate { RenderResults(); };
            tsbClearResults.Click += delegate { results.Clear(); RenderReport(); RenderResults(); }; tsbClearOutput.Click += delegate { rtbOutputLog.Clear(); }; tsbClearOutputLog.Click += delegate { rtbOutputLog.Clear(); }; tsbCopyOutput.Click += delegate { Run(() => Copy(rtbOutputLog.Text)); }; tsbCopyReport.Click += delegate { Run(() => Copy(rtbDiagnosticReport.Text)); }; tsbSaveOutput.Click += delegate { Run(() => { string path = RequestLogPath(); if (path != null) SaveOutput(path,false); }); }; tsbExportReport.Click += delegate { Run(() => { string path = RequestReportPath(); if (path != null) SaveOutput(path,true); }); };
            lvwDiagnosticResults.HideSelection = false; lvwDiagnosticResults.SelectedIndexChanged += delegate { UpdateState(); }; lvwDiagnosticResults.DoubleClick += delegate { ShowResult(); }; mnuResultViewDetails.Click += delegate { ShowResult(); }; mnuResultCopy.Click += delegate { Run(() => { var selected = SelectedResult(); if (selected != null) Copy(SdkDiagnosticsService.ExportReport(new[] { selected },"txt")); }); }; mnuResultCopyAll.Click += delegate { Run(() => Copy(SdkDiagnosticsService.ExportReport(results,"txt"))); }; mnuResultRunAgain.Click += async delegate { var row = SelectedResult(); if (row != null) await RunDiagnosticsAsync(row.Check.Id); };
            lvwExceptions.SelectedIndexChanged += delegate { rtbExceptionDetails.Text = lvwExceptions.SelectedItems.Count == 1 ? (string)lvwExceptions.SelectedItems[0].Tag : ""; };
            btnRefreshPerformance.Click += delegate { Run(RefreshPerformance); }; chkAutoRefreshPerformance.CheckedChanged += delegate { UpdateTimer(); }; nudRefreshInterval.ValueChanged += delegate { UpdateTimer(); }; tmrPerformance.Tick += delegate { Run(RefreshPerformance); }; VisibleChanged += delegate { UpdateTimer(); };
            FormClosing += delegate(object sender,FormClosingEventArgs e) { if (IsBusy) { cancellation.Cancel(); e.Cancel = true; Log("Cancelling diagnostics. Close after they stop."); } }; Disposed += delegate { if (session != null) session.Changed -= SessionChanged; cancellation?.Cancel(); };
            ttpDiagnostics.SetToolTip(lblSDKStatusValue,"Initialization and API inventory are separate from diagnostic outcomes. Passing these bounded checks does not prove every SDK feature or game behaviour."); UpdateState();
        }
        public void BindSession(DesktopSession value) { if (session != null) session.Changed -= SessionChanged; session = value ?? throw new ArgumentNullException(nameof(value)); session.Changed += SessionChanged; chkAutoRefreshPerformance.Checked = session.CurrentPreferences.EnablePerformanceMonitoring; PopulateChecks(); Run(() => { RenderSnapshot(SdkDiagnosticsService.Inspect()); RefreshPerformance(); }); }
        private void SessionChanged(object sender,EventArgs e) { contextVersion++; cancellation?.Cancel(); PopulateChecks(); Log("SDK context changed. An active diagnostic run is cancelled; existing reports retain their original observations."); }
        private void PopulateChecks()
        {
            string selected = tvwDiagnosticCategories.SelectedNode?.Tag as string; checks = SdkDiagnosticsService.Checks(session.App.Context,AppDomain.CurrentDomain.BaseDirectory).ToArray(); tvwDiagnosticCategories.BeginUpdate(); tvwDiagnosticCategories.Nodes.Clear(); var root = new TreeNode("Odyssey SDK — all checks"); tvwDiagnosticCategories.Nodes.Add(root);
            foreach (var group in checks.GroupBy(c => c.Category)) { var node = new TreeNode(group.Key) { Tag = group.Key,ToolTipText = "Run "+group.Count()+" bounded check(s)." }; foreach (var check in group) node.Nodes.Add(new TreeNode(check.Id) { Tag = check.Id,ToolTipText = check.Description }); root.Nodes.Add(node); } root.Expand(); tvwDiagnosticCategories.SelectedNode = Flatten(root).FirstOrDefault(n => (n.Tag as string) == selected) ?? root; tvwDiagnosticCategories.EndUpdate(); UpdateState();
        }
        private static IEnumerable<TreeNode> Flatten(TreeNode root) { yield return root; foreach (TreeNode node in root.Nodes) foreach (var child in Flatten(node)) yield return child; }
        public Task RefreshAsync() => Start(async (token,version) => { var snapshot = await Task.Run(() => SdkDiagnosticsService.Inspect()); token.ThrowIfCancellationRequested(); if (version != contextVersion || IsDisposed) return; PopulateChecks(); RenderSnapshot(snapshot); RefreshPerformance(); Log("Refreshed SDK inventory. Availability labels describe API presence; run checks for tested coverage."); });
        public Task RunDiagnosticsAsync(string checkId = null)
        {
            if (IsBusy) return CurrentOperation; string selection = checkId ?? tvwDiagnosticCategories.SelectedNode?.Tag as string; var chosen = checks.Where(c => selection == null || c.Id == selection || c.Category == selection).ToArray();
            return Start(async (token,version) => {
                results.Clear(); RenderResults(); RenderReport(); var progress = new Progress<Tuple<int,int>>(p => { if (version == contextVersion && !IsDisposed && IsBusy) { prbDiagnostics.Style = ProgressBarStyle.Blocks; prbDiagnostics.Maximum = Math.Max(1,p.Item2); prbDiagnostics.Value = Math.Min(p.Item1,prbDiagnostics.Maximum); lblDiagnosticProgress.Text = p.Item1+" of "+p.Item2+" checks processed"; } });
                var completed = await Task.Run(() => SdkDiagnosticsService.Run(chosen,token,(done,total) => ((IProgress<Tuple<int,int>>)progress).Report(Tuple.Create(done,total)))); if (version != contextVersion || IsDisposed) { Log("Discarded results from a changed SDK context."); return; } results.AddRange(completed); RenderResults(); RenderReport(); foreach (var row in completed) Log(row.Check.Id+": "+row.Status+Environment.NewLine+Details(row)); stlElapsedTime.Text = "Elapsed: "+TimeSpan.FromMilliseconds(results.Sum(r => r.Duration.TotalMilliseconds)).ToString(@"hh\:mm\:ss"); tabDiagnostics.SelectedTab = tpgDiagnosticResults; Log(token.IsCancellationRequested ? "Cancelled; completed checks retained and remaining checks labelled Not run." : "Diagnostics finished. Review the reported coverage; game execution was not tested.");
            });
        }
        private Task Start(Func<CancellationToken,int,Task> work) { if (IsBusy) return CurrentOperation ?? Task.FromResult(0); CurrentOperation = Work(work); return CurrentOperation; }
        private async Task Work(Func<CancellationToken,int,Task> work) { if (session == null) { Log("Bind an SDK session first."); return; } var operation = new CancellationTokenSource(); cancellation = operation; int version = contextVersion; UpdateState(); prbDiagnostics.Style = ProgressBarStyle.Marquee; try { await work(operation.Token,version); } catch (OperationCanceledException) { Log("Diagnostics cancelled."); } catch (Exception e) { Log(e.ToString()); AddException(DateTime.UtcNow,e.GetType().Name,"Host",e.Message,e.ToString()); } finally { if (cancellation == operation) cancellation = null; operation.Dispose(); if (!IsDisposed) { prbDiagnostics.Style = ProgressBarStyle.Blocks; UpdateState(); } } }
        private void ShowCategory() { string selection = tvwDiagnosticCategories.SelectedNode?.Tag as string; var selected = checks.Where(c => selection == null || c.Id == selection || c.Category == selection).ToArray(); ShowProperties(new { Category = selection ?? "All checks",Checks = selected.Length,Descriptions = String.Join(Environment.NewLine,selected.Select(c => c.Description)),Coverage = "Bounded smoke checks and read-only observations; no game execution." }); }
        private void ShowProperties(object value) { prgDiagnosticProperties.SelectedObject = value; tabInspection.SelectedTab = tpgProperties; }
        private SdkDiagnosticResult SelectedResult() => lvwDiagnosticResults.SelectedItems.Count == 1 ? (SdkDiagnosticResult)lvwDiagnosticResults.SelectedItems[0].Tag : null;
        private void ShowResult() { var r = SelectedResult(); if (r == null) return; ShowProperties(new { r.Check.Id,r.Check.Category,r.Check.Description,r.Status,r.CompletedUtc,Milliseconds = r.Duration.TotalMilliseconds,Coverage = Details(r) }); if (!String.IsNullOrEmpty(r.ExceptionDetails)) { rtbExceptionDetails.Text = r.ExceptionDetails; tabDiagnostics.SelectedTab = tpgExceptions; } }
        private static string Details(SdkDiagnosticResult r) => String.Join(Environment.NewLine,r.Findings.Errors.Select(s => "Error: "+s).Concat(r.Findings.Warnings.Select(s => "Warning: "+s)).Concat(r.Findings.Checks.Select(s => "Checked: "+s)).Concat(r.Findings.Notes).Concat(r.Findings.SkippedChecks.Select(s => "Not checked: "+s)));
        private void RenderReport() { rtbDiagnosticReport.Text = results.Count == 0 ? "" : SdkDiagnosticsService.ExportReport(results,"txt"); UpdateState(); }
        private void RenderResults()
        {
            lvwDiagnosticResults.BeginUpdate(); lvwDiagnosticResults.Items.Clear(); lvwExceptions.Items.Clear(); rtbExceptionDetails.Clear();
            foreach (var r in results) { if (r.Status == "Passed" ? tsbShowPassed.Checked : r.Status == "Error" ? tsbShowErrors.Checked : r.Status == "Warning" ? tsbShowWarnings.Checked : tsbShowInformation.Checked) lvwDiagnosticResults.Items.Add(new ListViewItem(new[] { r.Status,r.Check.Id,r.Check.Category,Details(r).Replace(Environment.NewLine," | "),r.Duration.TotalMilliseconds.ToString("0.0")+" ms" }) { Tag = r }); if (!String.IsNullOrEmpty(r.ExceptionDetails)) AddException(r.CompletedUtc,"Check exception",r.Check.Id,r.Findings.Errors.FirstOrDefault() ?? "",r.ExceptionDetails); }
            lvwDiagnosticResults.EndUpdate(); int passed = results.Count(r => r.Status == "Passed"),errors = results.Count(r => r.Status == "Error"),warnings = results.Count(r => r.Status == "Warning"); tsbShowPassed.Text = "Passed ("+passed+")"; tsbShowErrors.Text = "Errors ("+errors+")"; tsbShowWarnings.Text = "Warnings ("+warnings+")"; tsbShowInformation.Text = "Information ("+(results.Count-passed-errors-warnings)+")"; stlCheckCount.Text = "Checks: "+results.Count; stlPassedCount.Text = "Passed: "+passed; stlFailedCount.Text = "Failed: "+errors; stlWarningCount.Text = "Warnings: "+warnings; UpdateState();
        }
        private void AddException(DateTime time,string type,string source,string message,string detail) { lvwExceptions.Items.Add(new ListViewItem(new[] { time.ToLocalTime().ToString("HH:mm:ss"),type,source,message }) { Tag = detail }); }
        private void UpdateState() { bool idle = !IsBusy,ready = idle && session != null; tsbRefresh.Enabled = mnuCategoryRefresh.Enabled = ready; tsbRunDiagnostics.Enabled = btnRunDiagnostics.Enabled = mnuCategoryRunDiagnostics.Enabled = ready && checks.Length > 0; tsbCancelDiagnostics.Enabled = btnCancelDiagnostics.Enabled = IsBusy; btnClose.Enabled = idle; tsbClearResults.Enabled = idle && results.Count > 0; tsbCopyReport.Enabled = tsbExportReport.Enabled = results.Count > 0 && idle; mnuResultRunAgain.Enabled = ready && SelectedResult() != null; mnuResultViewDetails.Enabled = mnuResultCopy.Enabled = SelectedResult() != null; mnuResultCopyAll.Enabled = results.Count > 0; }
        private void UpdateTimer() { if (IsDisposed) return; tmrPerformance.Interval = (int)nudRefreshInterval.Value*1000; tmrPerformance.Enabled = Visible && chkAutoRefreshPerformance.Checked; }
        private static void Copy(string text) { if (!String.IsNullOrEmpty(text)) Clipboard.SetText(text); }
        public void SaveOutput(string path,bool report) { if (session == null) throw new InvalidOperationException("Bind an SDK session first."); if (report && results.Count == 0) throw new InvalidOperationException("Run diagnostics before exporting a report."); string extension = Path.GetExtension(path); string text = report ? SdkDiagnosticsService.ExportReport(results,extension) : rtbOutputLog.Text; string full = Path.GetFullPath(path); if (Path.GetExtension(full).Equals(".dll",StringComparison.OrdinalIgnoreCase) || Path.GetExtension(full).Equals(".exe",StringComparison.OrdinalIgnoreCase) || full.Equals(session.SettingsPath,StringComparison.OrdinalIgnoreCase)) throw new IOException("Choose a report filename outside application binaries and SDK settings."); session.EnsureWritableOutput(full); ResourceFileWriter.Write(full,new UTF8Encoding(false).GetBytes(text),true,true); Log("Saved "+full); }
        private void Run(Action action) { try { action(); } catch (Exception e) { Log(e.Message); AddException(DateTime.UtcNow,e.GetType().Name,"Host",e.Message,e.ToString()); } }
        private void Log(string text) { if (IsDisposed) return; rtbOutputLog.AppendText(text+Environment.NewLine); if (rtbOutputLog.TextLength > 200000) rtbOutputLog.Text = "[Earlier output omitted]\r\n"+rtbOutputLog.Text.Substring(rtbOutputLog.TextLength-150000); stlStatus.Text = text.Split('\n','\r')[0]; stlStatus.ToolTipText = text; }
    }
}
