// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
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
    public partial class OdysseyResourceValidatorForm
    {
        private static bool Same(DiscoveredResource a,DiscoveredResource b) => a.Path.Equals(b.Path,StringComparison.OrdinalIgnoreCase) && a.Name.Equals(b.Name,StringComparison.OrdinalIgnoreCase) && a.Entry?.ResourceID == b.Entry?.ResourceID;
        private DiscoveredResource[] Selected() => lvwResourceQueue.SelectedItems.Cast<ListViewItem>().Select(i => (DiscoveredResource)i.Tag).ToArray();
        private Finding SelectedFinding() => lvwValidationResults.SelectedItems.Count == 1 ? (Finding)lvwValidationResults.SelectedItems[0].Tag : null;
        private static object Metadata(DiscoveredResource r) => new { r.Name,r.Path,r.Source,Bytes = r.Length,Game = r.GameIndex < 0 ? "Unknown" : "K"+(r.GameIndex+1),Storage = r.Entry == null ? "File" : "Archive member" };
        public void AddResources(IEnumerable<string> paths) { if (IsBusy) throw new InvalidOperationException("Wait for validation to stop."); AddCaptured(paths.Take(10001).Select(p => ResourceExtractionCatalog.CaptureFile(p)).ToArray()); }
        private void AddCaptured(IEnumerable<DiscoveredResource> resources) { var incoming = resources.Take(10001).ToArray(); if (incoming.Length > 10000 || queue.Count+incoming.Count(r => !queue.Any(q => Same(q,r))) > 10000) throw new InvalidDataException("Queue at most 10000 resources."); foreach (var resource in incoming) if (!queue.Any(q => Same(q,resource))) queue.Add(resource); RefreshQueue(); }
        public Task AddFolderAsync(string path) { bool recursive = chkIncludeSubdirectories.Checked; return Start(async (token,version) => { var resources = await Task.Run(() => ResourceImportService.ListDirectory(path,recursive,token).Select(i => ResourceExtractionCatalog.CaptureFile(i.Path)).ToArray()); token.ThrowIfCancellationRequested(); if (version == contextVersion && !IsDisposed) AddCaptured(resources); }); }
        private void RemoveSelected() { if (IsBusy) return; var selected = Selected(); queue.RemoveAll(selected.Contains); RefreshQueue(); }
        private void ClearQueue() { if (IsBusy) return; queue.Clear(); RefreshQueue(); }
        private void RefreshQueue()
        {
            var selected = Selected(); lvwResourceQueue.BeginUpdate(); lvwResourceQueue.Items.Clear();
            foreach (var resource in queue) { var results = LastReport?.Items.Where(i => Same(i.Resource,resource) || (resource.Entry == null && resource.Path.Equals(i.Resource.Path,StringComparison.OrdinalIgnoreCase))).ToArray() ?? new ResourceValidationItem[0]; string state = results.Length == 0 ? "Queued" : results.Any(i => i.Status == "Failed") ? "Failed" : results.Any(i => i.Status == "Cancelled" || i.Status == "Not attempted") ? "Incomplete" : results.Any(i => i.Status == "Review" || i.Status == "Not checked") ? "Review" : "Checked"; lvwResourceQueue.Items.Add(new ListViewItem(new[] { resource.Name,Path.GetExtension(resource.Name),state,results.Sum(i => i.Findings.Errors.Count).ToString(),results.Sum(i => i.Findings.Warnings.Count).ToString(),resource.Length < 0 ? "Indexed" : resource.Length.ToString("N0") }) { Tag = resource,Selected = selected.Any(s => Same(s,resource)) }); }
            lvwResourceQueue.EndUpdate(); stlQueuedCount.Text = "Queued: "+queue.Count; UpdateState();
        }
        private void UpdateState()
        {
            bool idle = !IsBusy,selected = Selected().Length > 0,single = Selected().Length == 1,ready = idle && session != null && (queue.Count > 0 || cboResourceScope.SelectedIndex >= 2);
            tsbAddResources.Enabled = tsbAddFolder.Enabled = idle; tsbAddProject.Enabled = idle && session?.Project != null; tsbRemoveSelected.Enabled = mnuQueueRemoveSelected.Enabled = idle && selected; tsbClearQueue.Enabled = mnuQueueClear.Enabled = idle && queue.Count > 0;
            tsbValidateAll.Enabled = btnValidateAll.Enabled = ready; tsbValidateSelected.Enabled = btnValidateSelected.Enabled = mnuQueueValidateSelected.Enabled = idle && selected && session != null; tsbCancelValidation.Enabled = btnCancelValidation.Enabled = IsBusy; btnClose.Enabled = idle;
            grpValidationConfiguration.Enabled = tabValidationSettings.Enabled = idle; tsbExportReport.Enabled = idle && reportXml != null; tsbClearResults.Enabled = idle && LastReport != null;
            mnuQueueOpenResource.Enabled = idle && single && OpenResource != null; mnuQueueOpenLocation.Enabled = mnuQueueProperties.Enabled = idle && single; mnuQueueViewDependencies.Enabled = idle && single && LastReport != null;
            mnuResultOpenResource.Enabled = idle && SelectedFinding() != null && OpenResource != null; mnuResultViewDetails.Enabled = mnuResultRevalidate.Enabled = idle && SelectedFinding() != null; mnuResultCopy.Enabled = lvwValidationResults.SelectedItems.Count > 0; mnuResultCopyAll.Enabled = findings.Count > 0;
        }
        private DiscoveredResource[] DiscoverScope(int scope,int game,bool recursive,bool archive,string project,CancellationToken token,List<string> coverage)
        {
            if (scope == 2) { if (String.IsNullOrEmpty(project)) throw new InvalidOperationException("Open a project first."); return ResourceImportService.ListDirectory(project,recursive,token).Select(i => ResourceExtractionCatalog.CaptureFile(i.Path)).ToArray(); }
            if (game < 0) throw new InvalidOperationException("Select a game for this resource scope."); var context = session.App.GetGame(game); if (!context.IsAvailable) throw new DirectoryNotFoundException("Configure the selected game installation first.");
            var result = ResourceDiscovery.Search(new ResourceDiscoveryQuery { Games = new[] { context },Sources = scope == 3 ? ResourceDiscoverySources.Override : scope == 4 ? ResourceDiscoverySources.Module|ResourceDiscoverySources.Rim|ResourceDiscoverySources.Erf : ResourceDiscoverySources.All & ~ResourceDiscoverySources.Project & ~ResourceDiscoverySources.Workshop,Recursive = recursive,IncludeDuplicates = true },token);
            coverage.AddRange(result.Problems); if (result.Truncated) coverage.Add("Discovery reached its limit. The selected scope was only partly indexed; validate smaller folders or archives for full coverage."); token.ThrowIfCancellationRequested(); return result.Resources.Where(r => archive || r.Entry == null).ToArray();
        }
        public Task ValidateAsync(bool selectedOnly = false) => ValidateSourcesAsync(null,selectedOnly);
        private Task ValidateSourcesAsync(DiscoveredResource[] explicitSources,bool selectedOnly = false)
        {
            if (IsBusy) return CurrentValidation; var options = CaptureOptions(); int scope = selectedOnly || explicitSources != null ? 1 : cboResourceScope.SelectedIndex,dependencyScope = cboDependencySource.SelectedIndex; var selected = explicitSources ?? (scope == 1 ? Selected() : queue.ToArray()); var dependencyQueue = queue.ToArray(); string project = session?.Project?.ProjectDirectory; int projectGame = session?.Project?.ProjectKotorVersionIndex ?? -1; bool recursive = chkIncludeSubdirectories.Checked,generate = chkGenerateReport.Checked,includeChecked = chkIncludePassedResources.Checked,verbose = chkVerboseLogging.Checked;
            return Start(async (token,version) => {
                if (session == null) throw new InvalidOperationException("Bind an SDK session first."); if ((scope == 2 || dependencyScope == 1 || dependencyScope == 3) && projectGame >= 0 && projectGame != options.GameIndex) throw new InvalidOperationException("Select the project's game before using its resources."); if ((dependencyScope == 1 || dependencyScope == 3) && project == null) throw new InvalidOperationException("Open a project or choose another dependency source.");
                if ((dependencyScope == 2 || dependencyScope == 3) && (options.GameIndex < 0 || !session.App.GetGame(options.GameIndex).IsAvailable)) throw new InvalidOperationException("Select and configure the game dependency source first.");
                ClearResults(); var coverage = new List<string>();
                var progress = new Progress<Tuple<int,int>>(p => { if (!IsDisposed && version == contextVersion && IsBusy) { prbValidationProgress.Style = ProgressBarStyle.Blocks; prbValidationProgress.Maximum = Math.Max(1,p.Item2); prbValidationProgress.Value = Math.Min(p.Item1,prbValidationProgress.Maximum); lblValidationProgress.Text = p.Item1+" of "+p.Item2+" processed"; } });
                var result = await Task.Run(() => {
                    var resources = scope >= 2 ? DiscoverScope(scope,options.GameIndex,recursive,options.ArchiveContents,project,token,coverage) : selected.Select(r => RefreshForValidation(r,token)).ToArray();
                    var resolver = new ResourceValidationResolver(resources.Concat(dependencyQueue.Where(q => !resources.Any(r => Same(r,q)))).GroupBy(r => r.Path+"|"+r.Name+"|"+r.Entry?.ResourceID,StringComparer.OrdinalIgnoreCase).Select(g => g.First()),dependencyScope == 1 || dependencyScope == 3 ? project : null,dependencyScope == 2 || dependencyScope == 3 ? session.App.GetGame(options.GameIndex) : null,token);
                    return ResourceValidationService.Validate(resources,options,session.App.Resources,resolver.Resolve,token,(done,total) => ((IProgress<Tuple<int,int>>)progress).Report(Tuple.Create(done,total)));
                });
                if (IsDisposed || version != contextVersion) { Log("SDK context changed; results from the interrupted context were discarded."); return; }
                LastReport = result; reportContextVersion = version; BuildFindings(); foreach (string note in coverage.Concat(result.Coverage)) Log(note); foreach (var item in result.Items) { Log(item.Resource.Name+": "+item.Status); foreach (string error in item.Findings.Errors) Log("Error: "+error); foreach (string warning in item.Findings.Warnings) Log("Review: "+warning); if (verbose) foreach (string detail in item.Findings.Checks.Concat(item.Findings.Notes).Concat(item.Findings.SkippedChecks.Select(s => "Not checked: "+s))) Log(detail); }
                if (generate) { reportXml = result.ToXml(includeChecked); if (coverage.Count > 0) { var xml = System.Xml.Linq.XElement.Parse(reportXml); xml.SetAttributeValue("scopeIncomplete",true); xml.Add(coverage.Select(c => new System.Xml.Linq.XElement("DiscoveryCoverage",c))); reportXml = xml.ToString(); } }
                prgValidationSummary.SelectedObject = new { TargetGame = result.GameIndex < 0 ? "Unknown" : "K"+(result.GameIndex+1),Rules = result.Rules.ToString(),Resources = result.Items.Count,Checked = result.Items.Count(i => i.Status == "Checked"),Failed = result.Items.Count(i => i.Status == "Failed"),Review = result.Items.Count(i => i.Status == "Review"),Unattempted = result.Items.Count(i => i.Status == "Not attempted"),result.Cancelled,result.Truncated,result.WarningsAsErrors,Seconds = result.Duration.TotalSeconds,Coverage = "Only listed static checks; runtime behaviour not tested." };
                stlElapsedTime.Text = "Elapsed: "+result.Duration.ToString(@"hh\:mm\:ss"); tabDiagnostics.SelectedTab = tpgValidationResults; RefreshQueue(); Log(result.Cancelled ? "Validation cancelled; partial results and coverage are available." : "Validation finished. Review errors, warnings and checks not performed before making changes.");
            });
        }
        private static DiscoveredResource RefreshForValidation(DiscoveredResource resource,CancellationToken token)
        { try { return ResourceValidationService.RefreshSource(resource,token); } catch (IOException) { return resource; } catch (InvalidOperationException) { return resource; } }
        private void Open(DiscoveredResource resource,ResourceValidationItem result)
        {
            if (result != null && reportContextVersion != contextVersion) throw new InvalidOperationException("SDK context changed since this report. Revalidate before opening a finding.");
            resource.EnsureUnchanged(); if (result != null && !String.IsNullOrEmpty(result.Sha256)) using (var sha = SHA256.Create()) if (BitConverter.ToString(sha.ComputeHash(resource.Read(session.App.Resources,64*1024*1024))).Replace("-","") != result.Sha256) throw new IOException("Resource content changed since validation. Revalidate before opening this finding.");
            if (OpenResource == null) throw new InvalidOperationException("Open this tool from Odyssey Desktop to use the editors."); int game = result == null ? cboTargetGame.SelectedIndex-1 : LastReport.GameIndex; var browser = resource.Entry == null ? BrowserResource.FromFile(resource.Path) : BrowserResource.FromArchive(resource.Source,resource.Entry); if (!OpenResource(new ResourceOpenRequest(browser,game,true))) throw new InvalidOperationException("Opening this resource was cancelled.");
        }
        public void SaveOutput(string path,bool report) { if (session == null) throw new InvalidOperationException("Bind an SDK session first."); string text = report ? reportXml ?? throw new InvalidOperationException("Enable Prepare XML report and run validation first.") : rtbOutputLog.Text; if (queue.Any(r => Path.GetFullPath(path).Equals(r.Path,StringComparison.OrdinalIgnoreCase)) || (LastReport != null && LastReport.Items.Any(i => Path.GetFullPath(path).Equals(i.Resource.Path,StringComparison.OrdinalIgnoreCase) || i.Dependencies.Any(d => d.Status == "Resolved" && Path.GetFullPath(path).Equals(d.Path,StringComparison.OrdinalIgnoreCase))))) throw new IOException("A validation report cannot replace an inspected resource."); session.EnsureWritableOutput(path); ResourceFileWriter.Write(path,new UTF8Encoding(false).GetBytes(text),true,true); }
        private void DragEntered(object sender,DragEventArgs e) { e.Effect = !IsBusy && e.Data.GetDataPresent(DataFormats.FileDrop) ? DragDropEffects.Copy : DragDropEffects.None; }
        private async void Dropped(object sender,DragEventArgs e) { if (IsBusy || !e.Data.GetDataPresent(DataFormats.FileDrop)) return; var paths = (string[])e.Data.GetData(DataFormats.FileDrop); bool recursive = chkIncludeSubdirectories.Checked; await Start(async (token,version) => { var resources = await Task.Run(() => { var list = new List<DiscoveredResource>(); foreach (string path in paths) { token.ThrowIfCancellationRequested(); if (Directory.Exists(path)) list.AddRange(ResourceImportService.ListDirectory(path,recursive,token).Select(i => ResourceExtractionCatalog.CaptureFile(i.Path))); else list.Add(ResourceExtractionCatalog.CaptureFile(path)); if (list.Count > 10000) throw new InvalidDataException("Drop at most 10000 resources."); } return list; }); token.ThrowIfCancellationRequested(); if (!IsDisposed && version == contextVersion) AddCaptured(resources); }); }
    }
}
