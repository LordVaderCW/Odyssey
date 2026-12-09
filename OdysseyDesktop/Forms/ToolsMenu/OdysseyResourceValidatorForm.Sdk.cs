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
using Odyssey.Classes.Systems.Diagnostics;
using Odyssey.Classes.Systems.Resources;
using Odyssey.Classes.Systems.Resources.Search;
using OdysseyDesktop.Services;

namespace OdysseyDesktop.Forms.ToolsMenu
{
    public partial class OdysseyResourceValidatorForm : IDesktopSessionForm
    {
        private sealed class Finding { internal ResourceValidationItem Item; internal string Severity,Text,Rule; }
        private DesktopSession session;
        private readonly List<DiscoveredResource> queue = new List<DiscoveredResource>();
        private readonly List<Finding> findings = new List<Finding>();
        private CancellationTokenSource cancellation;
        private int contextVersion,reportContextVersion;
        private bool updating;
        private string reportXml;
        private static readonly ResourceValidationRules[] rules = { ResourceValidationRules.Headers,ResourceValidationRules.Structure,ResourceValidationRules.Dependencies,ResourceValidationRules.Names,ResourceValidationRules.Duplicates,ResourceValidationRules.GameContext };
        public bool IsBusy => cancellation != null;
        public Task CurrentValidation { get; private set; }
        public ResourceValidationReport LastReport { get; private set; }
        public Func<string[]> RequestResources { get; set; }
        public Func<string> RequestFolder { get; set; }
        public Func<string> RequestReportPath { get; set; }
        public Func<string> RequestLogPath { get; set; }
        public Func<ResourceOpenRequest,bool> OpenResource { get; set; }
        public Action<string> RevealDirectory { get; set; }
        private void InitializeSdkForm()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            RequestResources = () => ofdResources.ShowDialog(this) == DialogResult.OK ? ofdResources.FileNames : null;
            RequestFolder = () => fbdResourceDirectory.ShowDialog(this) == DialogResult.OK ? fbdResourceDirectory.SelectedPath : null;
            RequestReportPath = () => sfdValidationReport.ShowDialog(this) == DialogResult.OK ? sfdValidationReport.FileName : null;
            RequestLogPath = () => sfdOutputLog.ShowDialog(this) == DialogResult.OK ? sfdOutputLog.FileName : null;
            RevealDirectory = path => Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
            sfdValidationReport.Filter = "Validation XML (*.xml)|*.xml"; sfdValidationReport.DefaultExt = "xml";
            updating = true; clbValidationRules.Items.Clear(); clbValidationRules.Items.AddRange(new object[] { "Known headers and embedded names","Format structure, geometry and link checks","Explicit resource dependencies","Resource filename conventions","Duplicate names within this batch","Game context and NCS action IDs" });
            cboValidationProfile.Items.Clear(); cboValidationProfile.Items.AddRange(new object[] { "Quick: headers and names","Standard: structure and duplicates","All supported checks","Dependencies only","Game context and structure","Custom" });
            cboResourceScope.Items[5] = "Indexed game resources (bounded)"; cboDependencySource.Items[0] = "Local container/siblings and queue"; cboTargetGame.SelectedIndex = 0; cboResourceScope.SelectedIndex = 0; cboDependencySource.SelectedIndex = 0; cboValidationProfile.SelectedIndex = 2; updating = false; ApplyProfile();
            chkGenerateReport.Text = "Prepare XML report for export"; chkIncludePassedResources.Text = "Include checked resources in XML report"; chkResolveDependencies.Text = "Check explicit resource dependencies"; chkDetectDuplicateResources.Text = "Check names duplicated within this batch"; rtbOutputLog.Clear(); tsbShowPassed.Text = "Checks passed (0)";
            cboValidationProfile.SelectedIndexChanged += delegate { if (!updating) ApplyProfile(); };
            clbValidationRules.ItemCheck += delegate(object sender,ItemCheckEventArgs e) { if (updating) return; updating = true; cboValidationProfile.SelectedIndex = 5; if (e.Index == 2) chkResolveDependencies.Checked = e.NewValue == CheckState.Checked; if (e.Index == 4) chkDetectDuplicateResources.Checked = e.NewValue == CheckState.Checked; updating = false; };
            chkResolveDependencies.CheckedChanged += delegate { if (!updating) clbValidationRules.SetItemChecked(2,chkResolveDependencies.Checked); }; chkDetectDuplicateResources.CheckedChanged += delegate { if (!updating) clbValidationRules.SetItemChecked(4,chkDetectDuplicateResources.Checked); };
            btnSelectAllRules.Click += delegate { SetRules(ResourceValidationRules.All); }; btnClearAllRules.Click += delegate { SetRules(ResourceValidationRules.None); };
            cboResourceScope.SelectedIndexChanged += delegate { UpdateState(); }; cboTargetGame.SelectedIndexChanged += delegate { if (!updating) { contextVersion++; cancellation?.Cancel(); } };
            tsbAddResources.Click += delegate { Run(() => { var paths = RequestResources(); if (paths != null) AddResources(paths); }); }; tsbAddFolder.Click += async delegate { string path = RequestFolder(); if (path != null) await AddFolderAsync(path); }; tsbAddProject.Click += async delegate { if (session?.Project != null) await AddFolderAsync(session.Project.ProjectDirectory); };
            tsbRemoveSelected.Click += delegate { RemoveSelected(); }; mnuQueueRemoveSelected.Click += delegate { RemoveSelected(); }; tsbClearQueue.Click += delegate { ClearQueue(); }; mnuQueueClear.Click += delegate { ClearQueue(); };
            tsbValidateAll.Click += async delegate { await ValidateAsync(false); }; btnValidateAll.Click += async delegate { await ValidateAsync(false); }; tsbValidateSelected.Click += async delegate { await ValidateAsync(true); }; btnValidateSelected.Click += async delegate { await ValidateAsync(true); }; mnuQueueValidateSelected.Click += async delegate { await ValidateAsync(true); };
            tsbCancelValidation.Click += delegate { cancellation?.Cancel(); }; btnCancelValidation.Click += delegate { cancellation?.Cancel(); }; btnClose.Click += delegate { Close(); };
            lvwResourceQueue.HideSelection = lvwValidationResults.HideSelection = false; lvwResourceQueue.SelectedIndexChanged += delegate { UpdateState(); }; lvwValidationResults.SelectedIndexChanged += delegate { UpdateState(); };
            mnuQueueOpenResource.Click += delegate { Run(() => Open(Selected().Single(),null)); }; lvwResourceQueue.DoubleClick += delegate { Run(() => Open(Selected().Single(),null)); }; mnuQueueOpenLocation.Click += delegate { Run(() => RevealDirectory(Path.GetDirectoryName(Selected().Single().Path))); };
            mnuQueueProperties.Click += delegate { Run(() => { prgResourceProperties.SelectedObject = Metadata(Selected().Single()); tabValidationSettings.SelectedTab = tpgResourceProperties; }); }; mnuQueueViewDependencies.Click += delegate { var resource = Selected().FirstOrDefault(); ShowDependencies(resource == null ? null : LastReport?.Items.FirstOrDefault(i => Same(i.Resource,resource))); };
            mnuResultOpenResource.Click += delegate { Run(() => { var item = SelectedFinding()?.Item; if (item != null) Open(item.Resource,item); }); }; lvwValidationResults.DoubleClick += delegate { mnuResultOpenResource.PerformClick(); };
            mnuResultViewDetails.Click += delegate { var row = SelectedFinding(); if (row != null) { prgResourceProperties.SelectedObject = new { Resource = row.Item.Resource.Name,Source = row.Item.Resource.Path,row.Item.Status,row.Item.Sha256,row.Severity,Description = row.Text,Rule = row.Rule }; tabValidationSettings.SelectedTab = tpgResourceProperties; ShowDependencies(row.Item); } };
            mnuResultRevalidate.Click += async delegate { var row = SelectedFinding(); if (row != null) await ValidateSourcesAsync(new[] { row.Item.Resource }); };
            mnuResultCopy.Click += delegate { Run(() => CopyFindings(false)); }; mnuResultCopyAll.Click += delegate { Run(() => CopyFindings(true)); };
            foreach (var toggle in new[] { tsbShowErrors,tsbShowWarnings,tsbShowMessages,tsbShowPassed }) toggle.CheckedChanged += delegate { RenderFindings(); };
            tsbClearResults.Click += delegate { ClearResults(); }; tsbClearOutput.Click += delegate { rtbOutputLog.Clear(); }; tsbCopyOutput.Click += delegate { Run(() => { if (rtbOutputLog.TextLength > 0) Clipboard.SetText(rtbOutputLog.Text); }); }; tsbSaveOutput.Click += delegate { Run(() => { string path = RequestLogPath(); if (path != null) SaveOutput(path,false); }); }; tsbExportReport.Click += delegate { Run(() => { string path = RequestReportPath(); if (path != null) SaveOutput(path,true); }); };
            tvwDependencies.AfterSelect += delegate { RenderDependencyDetails(tvwDependencies.SelectedNode?.Tag as ResourceValidationItem); };
            AllowDrop = lvwResourceQueue.AllowDrop = true; DragEnter += DragEntered; lvwResourceQueue.DragEnter += DragEntered; DragDrop += Dropped; lvwResourceQueue.DragDrop += Dropped;
            FormClosing += delegate(object sender,FormClosingEventArgs e) { if (IsBusy) { cancellation.Cancel(); e.Cancel = true; Log("Cancelling validation. Close after it has stopped."); } }; Disposed += delegate { if (session != null) session.Changed -= SessionChanged; cancellation?.Cancel(); };
            ttpValidator.SetToolTip(chkWarningsAsErrors,"Warnings keep their wording and severity but cause a failed resource status. Skipped coverage is never promoted to a fault."); ttpValidator.SetToolTip(cboResourceScope,"Discovery and payload limits are reported explicitly. Large installations need smaller selections for complete coverage."); RefreshQueue();
        }
        public void BindSession(DesktopSession value) { if (session != null) session.Changed -= SessionChanged; session = value ?? throw new ArgumentNullException(nameof(value)); session.Changed += SessionChanged; updating = true; cboTargetGame.SelectedIndex = session.GameIndex+1; updating = false; UpdateState(); }
        private void SessionChanged(object sender,EventArgs args) { contextVersion++; cancellation?.Cancel(); Log("SDK context changed. Pending validation was cancelled; previous findings retain their captured game context."); UpdateState(); }
        private void SetRules(ResourceValidationRules value) { updating = true; for (int i = 0;i < rules.Length;i++) clbValidationRules.SetItemChecked(i,(value & rules[i]) != 0); chkResolveDependencies.Checked = (value & ResourceValidationRules.Dependencies) != 0; chkDetectDuplicateResources.Checked = (value & ResourceValidationRules.Duplicates) != 0; cboValidationProfile.SelectedIndex = 5; updating = false; }
        private void ApplyProfile() { int profile = cboValidationProfile.SelectedIndex; if (profile < 0 || profile == 5) return; SetRules(profile == 0 ? ResourceValidationRules.Headers|ResourceValidationRules.Names : profile == 1 ? ResourceValidationRules.Headers|ResourceValidationRules.Structure|ResourceValidationRules.Duplicates : profile == 2 ? ResourceValidationRules.All : profile == 3 ? ResourceValidationRules.Dependencies : ResourceValidationRules.GameContext|ResourceValidationRules.Structure); updating = true; cboValidationProfile.SelectedIndex = profile; updating = false; }
        public ResourceValidationOptions CaptureOptions() { ResourceValidationRules selected = ResourceValidationRules.None; for (int i = 0;i < rules.Length;i++) if (clbValidationRules.GetItemChecked(i)) selected |= rules[i]; return new ResourceValidationOptions { Rules = selected,GameIndex = cboTargetGame.SelectedIndex-1,ArchiveContents = chkValidateArchiveContents.Checked,ContinueOnError = chkContinueOnError.Checked,WarningsAsErrors = chkWarningsAsErrors.Checked }; }
        private void Run(Action action) { try { action(); } catch (Exception e) { erpValidator.SetError(btnValidateAll,e.Message); Log(e.Message); } }
        private void Log(string text) { if (IsDisposed) return; rtbOutputLog.AppendText(text+Environment.NewLine); if (rtbOutputLog.TextLength > 200000) rtbOutputLog.Text = rtbOutputLog.Text.Substring(rtbOutputLog.TextLength-150000); stlStatus.Text = text.Split('\n','\r')[0]; stlStatus.ToolTipText = text; }
        private Task Start(Func<CancellationToken,int,Task> work) { if (IsBusy) return CurrentValidation ?? Task.FromResult(0); CurrentValidation = Work(work); return CurrentValidation; }
        private async Task Work(Func<CancellationToken,int,Task> work) { var operation = new CancellationTokenSource(); cancellation = operation; int version = contextVersion; erpValidator.Clear(); UpdateState(); prbValidationProgress.Style = ProgressBarStyle.Marquee; try { await work(operation.Token,version); } catch (OperationCanceledException) { Log("Validation cancelled. Resource files were not modified."); } catch (Exception e) { erpValidator.SetError(btnValidateAll,e.Message); Log(e.Message); } finally { if (cancellation == operation) cancellation = null; operation.Dispose(); if (!IsDisposed) { prbValidationProgress.Style = ProgressBarStyle.Blocks; RefreshQueue(); UpdateState(); } } }
    }
}
