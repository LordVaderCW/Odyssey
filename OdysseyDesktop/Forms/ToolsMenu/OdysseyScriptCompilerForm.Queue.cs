// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Odyssey.Classes.Systems.Resources;
using Odyssey.Classes.Systems.ScriptSystem;

namespace OdysseyDesktop.Forms.ToolsMenu
{
    public partial class OdysseyScriptCompilerForm
    {
        public void AddScripts(IEnumerable<string> paths) { if (IsBusy) throw new InvalidOperationException("Wait for the current build to finish."); AddInputs(paths.Select(p => new ResourceImportInput(p))); }
        private void AddInputs(IEnumerable<ResourceImportInput> inputs)
        {
            var seen = new HashSet<string>(queue.Select(r => Path.GetFullPath(r.Source)),StringComparer.OrdinalIgnoreCase); var added = new List<QueueRow>();
            foreach (var input in inputs) { if (!Path.GetExtension(input.Path).Equals(".nss",StringComparison.OrdinalIgnoreCase)) throw new ArgumentException("Queue NSS source files; includes are resolved separately."); if (!File.Exists(input.Path)) throw new FileNotFoundException(input.Path); if (!seen.Add(Path.GetFullPath(input.Path))) continue; if (seen.Count > 1000) throw new InvalidDataException("Queue at most 1000 scripts."); added.Add(new QueueRow { Input = input }); }
            queue.AddRange(added); RefreshQueue(); Log("Added " + added.Count + " scripts. Sources without main/StartingConditional are treated as include-only files.");
        }
        public Task AddFolderAsync(string folder) { bool recurse = chkIncludeSubdirectories.Checked; return Start(async (token,version) => { var files = await Task.Run(() => ResourceImportService.ListDirectory(folder,recurse,token).Where(i => Path.GetExtension(i.Path).Equals(".nss",StringComparison.OrdinalIgnoreCase)).ToArray()); token.ThrowIfCancellationRequested(); if (Current(version)) AddInputs(files); }); }
        public void AddIncludeDirectory(string directory) { if (IsBusy) throw new InvalidOperationException("Wait for the build to stop."); string path = Path.GetFullPath(directory); if (!Directory.Exists(path)) throw new DirectoryNotFoundException(path); if (!includes.Contains(path,StringComparer.OrdinalIgnoreCase)) includes.Add(path); RenderIncludes(); SettingsChanged(); }
        private void RenderIncludes() { var selected = new HashSet<string>(lvwIncludeDirectories.SelectedItems.Cast<ListViewItem>().Select(r => (string)r.Tag),StringComparer.OrdinalIgnoreCase); lvwIncludeDirectories.Items.Clear(); foreach (string path in includes) lvwIncludeDirectories.Items.Add(new ListViewItem(new[] { path,Directory.Exists(path) ? "Available" : "Missing — fix before building" }) { Tag = path,Selected = selected.Contains(path) }); UpdateState(); }
        private void MoveInclude(int direction) { if (IsBusy || lvwIncludeDirectories.SelectedItems.Count != 1) return; string path = (string)lvwIncludeDirectories.SelectedItems[0].Tag; int index = includes.IndexOf(path),next = index+direction; if (next < 0 || next >= includes.Count) return; includes.RemoveAt(index); includes.Insert(next,path); RenderIncludes(); SettingsChanged(); }
        private QueueRow[] Selected() => lvwCompilationQueue.SelectedItems.Cast<ListViewItem>().Select(r => (QueueRow)r.Tag).ToArray();
        private QueueRow Single() { var selected = Selected(); if (selected.Length != 1) throw new InvalidOperationException("Select one script first."); return selected[0]; }
        private void RemoveSelected() { if (IsBusy) return; var selected = new HashSet<QueueRow>(Selected()); queue.RemoveAll(selected.Contains); RefreshQueue(); }
        private void ClearQueue() { if (IsBusy) return; queue.Clear(); RefreshQueue(); }
        private void MoveSelected(int direction) { if (IsBusy) return; var selected = new HashSet<QueueRow>(Selected()); var order = Enumerable.Range(0,queue.Count).ToArray(); if (direction > 0) Array.Reverse(order); foreach (int index in order) { int next = index+direction; if (next < 0 || next >= queue.Count || !selected.Contains(queue[index]) || selected.Contains(queue[next])) continue; var row = queue[index]; queue[index] = queue[next]; queue[next] = row; } RefreshQueue(); }
        private void RefreshQueue()
        {
            var selected = new HashSet<QueueRow>(Selected()); lvwCompilationQueue.BeginUpdate(); lvwCompilationQueue.Items.Clear();
            foreach (var row in queue) lvwCompilationQueue.Items.Add(new ListViewItem(new[] { row.Name,row.Output,row.Status,(row.Result?.Diagnostics.Count(d => d.Severity == "Error") ?? 0).ToString(),(row.Result?.Diagnostics.Count(d => d.Severity == "Warning") ?? 0).ToString() }) { Tag = row,Selected = selected.Contains(row) });
            lvwCompilationQueue.EndUpdate(); stlQueuedCount.Text = "Queued: " + queue.Count; stlSucceededCount.Text = "Succeeded: " + queue.Count(r => r.Status == "Compiled"); stlFailedCount.Text = "Failed: " + queue.Count(r => r.Status == "Failed"); UpdateState();
        }
        private void UpdateState()
        {
            bool idle = !IsBusy,selected = Selected().Length > 0,single = Selected().Length == 1,ready = idle && queue.Count > 0 && cboTargetGame.SelectedIndex > 0 && !String.IsNullOrWhiteSpace(txtOutputDirectory.Text);
            tsbAddScripts.Enabled = tsbAddFolder.Enabled = idle; tsbRemoveSelected.Enabled = mnuQueueRemoveSelected.Enabled = idle && selected; tsbClearQueue.Enabled = mnuQueueClear.Enabled = idle && queue.Count > 0;
            tsbCompileAll.Enabled = btnCompileAll.Enabled = ready; tsbCompileSelected.Enabled = btnCompileSelected.Enabled = mnuQueueCompileSelected.Enabled = ready && selected; tsbCancelBuild.Enabled = btnCancelBuild.Enabled = IsBusy;
            grpCompilerConfiguration.Enabled = tabCompilerSettings.Enabled = idle; btnClose.Enabled = idle; tsbSaveBuildReport.Enabled = idle && LastPlan != null;
            mnuQueueOpenScript.Enabled = idle && single && OpenScript != null; mnuQueueOpenSourceLocation.Enabled = mnuQueueProperties.Enabled = idle && single; mnuQueueOpenOutputLocation.Enabled = idle && single && !String.IsNullOrEmpty(Single().Output) && File.Exists(Single().Output); mnuQueueMoveUp.Enabled = mnuQueueMoveDown.Enabled = idle && selected;
            tsbRemoveIncludeDirectory.Enabled = idle && lvwIncludeDirectories.SelectedItems.Count > 0; tsbMoveIncludeUp.Enabled = tsbMoveIncludeDown.Enabled = idle && lvwIncludeDirectories.SelectedItems.Count == 1;
            mnuErrorGoToSource.Enabled = idle && lvwErrorList.SelectedItems.Count == 1 && OpenScript != null; mnuErrorCopy.Enabled = lvwErrorList.SelectedItems.Count > 0; mnuErrorCopyAll.Enabled = diagnostics.Count > 0;
        }
        private void OpenSelectedScript() { var row = Single(); if (OpenScript == null) throw new InvalidOperationException("Open this tool from Odyssey Desktop to use the script editor."); var resolver = new ScriptBatchSourceResolver(new string[0],null,null,null,CancellationToken.None); OpenScript(resolver.ReadFile(row.Source),cboTargetGame.SelectedIndex-1,1,1); }
        private void OpenDiagnostic()
        {
            if (lvwErrorList.SelectedItems.Count != 1 || OpenScript == null) return; var row = (DiagnosticRow)lvwErrorList.SelectedItems[0].Tag; string name = Path.GetFileName(row.Diagnostic.File); var source = row.Item.Sources.FirstOrDefault(s => s.Name.Equals(name,StringComparison.OrdinalIgnoreCase));
            if (source == null && (String.IsNullOrEmpty(name) || name.Equals(Path.GetFileName(row.Item.Source),StringComparison.OrdinalIgnoreCase)) && File.Exists(row.Item.Source)) source = new ScriptBatchSourceResolver(new string[0],null,null,null,CancellationToken.None).ReadFile(row.Item.Source);
            if (source == null) throw new FileNotFoundException("This diagnostic source is unavailable. Inspect the retained compiler workspace."); OpenScript(source,LastPlan?.GameIndex ?? cboTargetGame.SelectedIndex-1,Math.Max(1,row.Diagnostic.Line),Math.Max(1,row.Diagnostic.Column));
        }
        private void RenderDiagnostics()
        {
            lvwErrorList.BeginUpdate(); lvwErrorList.Items.Clear();
            foreach (var row in diagnostics.Where(r => r.Diagnostic.Severity == "Error" ? tsbShowErrors.Checked : r.Diagnostic.Severity == "Warning" ? tsbShowWarnings.Checked : tsbShowMessages.Checked)) { var d = row.Diagnostic; var source = row.Item.Sources.FirstOrDefault(s => s.Name.Equals(Path.GetFileName(d.File),StringComparison.OrdinalIgnoreCase)); lvwErrorList.Items.Add(new ListViewItem(new[] { d.Severity,d.Code,d.Message,d.File,d.Line > 0 ? d.Line.ToString() : "—",d.Column > 0 ? d.Column.ToString() : "—",source?.Location ?? row.Item.Source }) { Tag = row }); }
            lvwErrorList.EndUpdate(); int errors = diagnostics.Count(r => r.Diagnostic.Severity == "Error"),warnings = diagnostics.Count(r => r.Diagnostic.Severity == "Warning"); tsbShowErrors.Text = "Errors (" + errors + ")"; tsbShowWarnings.Text = "Warnings (" + warnings + ")"; tsbShowMessages.Text = "Messages (" + (diagnostics.Count-errors-warnings) + ")"; stlErrorCount.Text = "Errors: " + errors; stlWarningCount.Text = "Warnings: " + warnings; UpdateState();
        }
        private void CopyDiagnostics(bool all) { var selected = all ? diagnostics : lvwErrorList.SelectedItems.Cast<ListViewItem>().Select(r => (DiagnosticRow)r.Tag).ToList(); if (selected.Count > 0) Clipboard.SetText(String.Join(Environment.NewLine,selected.Select(r => r.Diagnostic.ToString()))); }
        private void ShowResults(ScriptBatchPlan plan)
        {
            diagnostics.Clear(); lvwBuildResults.Items.Clear();
            foreach (var item in plan.Items) { var row = queue.FirstOrDefault(r => Path.GetFullPath(r.Source).Equals(item.Source,StringComparison.OrdinalIgnoreCase)); if (row != null) { row.Result = item; row.Status = item.Status; row.Output = item.Status == "Compiled" ? item.Destination : ""; } foreach (var diagnostic in item.Diagnostics) diagnostics.Add(new DiagnosticRow { Item = item,Diagnostic = diagnostic });
                lvwBuildResults.Items.Add(new ListViewItem(new[] { item.Source,item.Destination,item.Status == "Compiled" && File.Exists(item.Destination) ? new FileInfo(item.Destination).Length.ToString("N0") : "—",item.Build == null ? "—" : item.Build.Duration.TotalSeconds.ToString("0.00") + " s",item.Status }));
            } RenderDiagnostics(); RefreshQueue();
        }
        public Task CompileAsync(bool selectedOnly = false)
        {
            var rows = selectedOnly ? Selected() : queue.ToArray(); var options = CaptureOptions(); bool reveal = chkOpenOutputDirectory.Checked; int projectGame = session?.Project?.ProjectKotorVersionIndex ?? -1; LastPlan = null;
            return Start(async (token,version) => {
                if (session == null) throw new InvalidOperationException("Bind an SDK session before building."); if (options.ProjectDirectory != null && projectGame >= 0 && projectGame != options.GameIndex) throw new InvalidOperationException("The current project targets another game. Change target game or clear project include lookup.");
                foreach (var row in rows) { row.Status = "Building"; row.Output = ""; row.Result = null; } diagnostics.Clear(); lvwBuildResults.Items.Clear(); RenderDiagnostics(); RefreshQueue();
                var progress = new Progress<Tuple<int,int>>(p => { if (Current(version) && IsBusy) { prbBuildProgress.Style = ProgressBarStyle.Blocks; prbBuildProgress.Maximum = Math.Max(1,p.Item2); prbBuildProgress.Value = Math.Min(p.Item1,prbBuildProgress.Maximum); lblBuildProgress.Text = p.Item1 + " of " + p.Item2 + " processed"; } });
                var plan = await Task.Run(() => ScriptBatchBuildService.Prepare(rows.Select(r => r.Input),options,token,(done,total) => ((IProgress<Tuple<int,int>>)progress).Report(Tuple.Create(done,total)))); token.ThrowIfCancellationRequested(); if (!Current(version)) return; LastPlan = plan; ShowResults(plan);
                foreach (var item in plan.Items) Log(Path.GetFileName(item.Source) + ": " + item.Status + Environment.NewLine + (item.Build?.Output ?? "") + Environment.NewLine + String.Join(Environment.NewLine,item.Diagnostics));
                if (plan.ReplacedFiles.Length > 0 && !ConfirmReplacements(plan)) { PublicationFailed("Not published"); Log("Replacement review cancelled. Compiled assets remain in the evidence workspace; destination files are unchanged."); return; }
                token.ThrowIfCancellationRequested(); if (!Current(version)) return; await Task.Run(() => plan.Apply(token)); if (closing || IsDisposed) return; ShowResults(plan); tabDiagnostics.SelectedTab = diagnostics.Any(d => d.Diagnostic.Severity == "Error") ? tpgErrorList : tpgBuildResults;
                Log("Published " + plan.Items.Count(i => i.Status == "Compiled") + " scripts; " + plan.Items.Count(i => i.Status == "Failed") + " failed." + (plan.ReportPath == null ? "" : " Report: " + plan.ReportPath)); if (reveal && plan.Items.Any(i => i.Status == "Compiled")) RevealDirectory(Path.GetFullPath(options.OutputDirectory));
            });
        }
        public void SaveOutput(string path,bool report) { if (session == null) throw new InvalidOperationException("Bind an SDK session first."); session.EnsureWritableOutput(path); string text = report ? LastPlan == null ? throw new InvalidOperationException("Run a build before exporting its report.") : ScriptBatchBuildService.ExportReport(LastPlan) : rtbBuildOutput.Text; ResourceFileWriter.Write(path,new UTF8Encoding(false).GetBytes(text),true,true); }
        private void DragEntered(object sender,DragEventArgs e) { e.Effect = !IsBusy && e.Data.GetDataPresent(DataFormats.FileDrop) ? DragDropEffects.Copy : DragDropEffects.None; }
        private async void Dropped(object sender,DragEventArgs e) { if (IsBusy || !e.Data.GetDataPresent(DataFormats.FileDrop)) return; var paths = (string[])e.Data.GetData(DataFormats.FileDrop); bool recursive = chkIncludeSubdirectories.Checked; await Start(async (token,version) => { var sources = await Task.Run(() => { var result = new List<ResourceImportInput>(); foreach (string path in paths) { token.ThrowIfCancellationRequested(); if (Directory.Exists(path)) result.AddRange(ResourceImportService.ListDirectory(path,recursive,token).Where(i => Path.GetExtension(i.Path).Equals(".nss",StringComparison.OrdinalIgnoreCase))); else result.Add(new ResourceImportInput(path)); if (result.Count > 1000) throw new InvalidDataException("Drop at most 1000 source scripts."); } return result; }); if (Current(version)) AddInputs(sources); }); }
    }
}
