// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Odyssey.Classes.Systems.Resources;
using OdysseyDesktop.Services;

namespace OdysseyDesktop.Forms.ToolsMenu
{
    public partial class OdysseyResourceConverterForm
    {
        public void AddFiles(IEnumerable<string> paths) { if (IsBusy) throw new InvalidOperationException("Wait for the current operation to finish."); AddInputs(paths.Select(p => new ResourceImportInput(p))); }
        private void AddInputs(IEnumerable<ResourceImportInput> inputs)
        {
            var known = new HashSet<string>(queue.Select(r => Path.GetFullPath(r.Source)),StringComparer.OrdinalIgnoreCase); var rows = new List<QueueRow>(); int duplicates = 0;
            foreach (var input in inputs) { string full = Path.GetFullPath(input.Path); if (!known.Add(full)) { duplicates++; continue; } if (known.Count > 1000) throw new InvalidDataException("Queue at most 1000 resources per batch."); var file = new FileInfo(full); if (!file.Exists) throw new FileNotFoundException("Source file does not exist.",full); rows.Add(new QueueRow { Input = input,Bytes = file.Length,Status = "Queued",Output = "" }); }
            queue.AddRange(rows); LastPlan = null; RefreshQueue(); Log("Added " + rows.Count + " files; " + duplicates + " duplicates skipped. Folder inputs retain their relative paths.");
        }
        public Task AddFolderAsync(string path) { bool recursive = chkIncludeSubdirectories.Checked; return Start(async (token,version) => { var files = await Task.Run(() => ResourceImportService.ListDirectory(path,recursive,token)); token.ThrowIfCancellationRequested(); if (Current(version)) AddInputs(files); }); }
        private QueueRow[] Selected() => lvwConversionQueue.SelectedItems.Cast<ListViewItem>().Select(row => (QueueRow)row.Tag).ToArray();
        private QueueRow Single() { var rows = Selected(); if (rows.Length != 1) throw new InvalidOperationException("Select one queued resource."); return rows[0]; }
        private void SelectRow(QueueRow entry) { foreach (ListViewItem row in lvwConversionQueue.Items) { row.Selected = row.Tag == entry; if (row.Selected) { row.Focused = true; row.EnsureVisible(); } } ShowProperties(); }
        private void ShowProperties() { if (updating) return; var rows = Selected(); updating = true; cboSelectedResource.SelectedItem = rows.Length == 1 ? (object)rows[0] : "Batch model conversion settings"; prgConversionSettings.SelectedObject = rows.Length == 1 ? (object)rows[0] : modelSettings; updating = false; }
        private void RefreshQueue()
        {
            var selected = new HashSet<QueueRow>(Selected()); updating = true; lvwConversionQueue.BeginUpdate();
            try { lvwConversionQueue.Items.Clear(); foreach (var entry in queue) { var row = new ListViewItem(new[] { entry.Name,Path.GetExtension(entry.Source),cboTargetFormat.Text,entry.Bytes.ToString("N0"),entry.Status,entry.Status == "Converted" ? "100%" : "—" }) { Tag = entry,Selected = selected.Contains(entry) }; lvwConversionQueue.Items.Add(row); } cboSelectedResource.Items.Clear(); cboSelectedResource.Items.Add("Batch model conversion settings"); cboSelectedResource.Items.AddRange(queue.Cast<object>().ToArray()); cboSelectedResource.SelectedIndex = 0; }
            finally { lvwConversionQueue.EndUpdate(); updating = false; }
            stlQueuedCount.Text = "Queued: " + queue.Count; stlCompletedCount.Text = "Completed: " + queue.Count(r => r.Status == "Converted"); stlFailedCount.Text = "Failed: " + queue.Count(r => r.Status == "Failed"); ShowProperties(); UpdateState();
        }
        private void UpdateState()
        {
            bool idle = !IsBusy,selected = Selected().Length > 0,single = Selected().Length == 1;
            tlsConverter.Enabled = grpConversionConfiguration.Enabled = grpOutputConfiguration.Enabled = prgConversionSettings.Enabled = idle;
            tsbRemoveSelected.Enabled = mnuQueueRemoveSelected.Enabled = idle && selected; tsbClearQueue.Enabled = mnuQueueClear.Enabled = idle && queue.Count > 0;
            mnuQueueMoveUp.Enabled = mnuQueueMoveDown.Enabled = idle && selected; mnuQueueOpenSource.Enabled = idle && single && OpenResource != null;
            mnuQueueOpenSourceLocation.Enabled = mnuQueueProperties.Enabled = idle && single; mnuQueueOpenOutputLocation.Enabled = idle && single && !String.IsNullOrEmpty(Single().Output) && File.Exists(Single().Output); mnuQueueCopyPath.Enabled = idle && selected;
            btnConvertAll.Enabled = idle && queue.Count > 0 && !String.IsNullOrWhiteSpace(txtOutputDirectory.Text); btnConvertSelected.Enabled = mnuQueueConvertSelected.Enabled = btnConvertAll.Enabled && selected; btnCancelOperation.Enabled = IsBusy; btnClose.Enabled = idle;
        }
        private void RemoveSelected() { if (IsBusy) return; var selected = new HashSet<QueueRow>(Selected()); queue.RemoveAll(selected.Contains); LastPlan = null; RefreshQueue(); }
        private void ClearQueue() { if (IsBusy) return; queue.Clear(); LastPlan = null; RefreshQueue(); }
        private void MoveSelected(int direction)
        {
            if (IsBusy) return; var selected = new HashSet<QueueRow>(Selected()); var indices = Enumerable.Range(0,queue.Count).ToArray(); if (direction > 0) Array.Reverse(indices);
            foreach (int index in indices) { int adjacent = index+direction; if (adjacent < 0 || adjacent >= queue.Count || !selected.Contains(queue[index]) || selected.Contains(queue[adjacent])) continue; var row = queue[index]; queue[index] = queue[adjacent]; queue[adjacent] = row; } LastPlan = null; RefreshQueue();
        }
        private void OpenSource() { var row = Single(); if (OpenResource == null) throw new InvalidOperationException("Open this tool from Odyssey Desktop to view resources."); if (!OpenResource(new ResourceOpenRequest(BrowserResource.FromFile(row.Source),cboSourceGame.SelectedIndex-1,true))) Log("Source editor was not opened."); }
        private void DragEntered(object sender,DragEventArgs e) { e.Effect = !IsBusy && e.Data.GetDataPresent(DataFormats.FileDrop) ? DragDropEffects.Copy : DragDropEffects.None; }
        private async void Dropped(object sender,DragEventArgs e)
        {
            if (IsBusy || !e.Data.GetDataPresent(DataFormats.FileDrop)) return; string[] paths = (string[])e.Data.GetData(DataFormats.FileDrop); bool recursive = chkIncludeSubdirectories.Checked;
            await Start(async (token,version) => { var inputs = await Task.Run(() => { var result = new List<ResourceImportInput>(); foreach (string path in paths) { token.ThrowIfCancellationRequested(); if (Directory.Exists(path)) result.AddRange(ResourceImportService.ListDirectory(path,recursive,token)); else result.Add(new ResourceImportInput(path)); if (result.Count > 1000) throw new InvalidDataException("Drop at most 1000 files."); } return result; }); if (Current(version)) AddInputs(inputs); });
        }
        public Task ConvertAsync(bool selectedOnly = false)
        {
            var rows = selectedOnly ? Selected() : queue.ToArray(); var options = CaptureOptions(); LastPlan = null;
            return Start(async (token,version) => {
                if (session == null) throw new InvalidOperationException("Bind an SDK session before conversion."); if (rows.Length == 0) throw new InvalidOperationException("Select or queue resources first."); foreach (var row in rows) row.Status = "Preparing"; RefreshQueue(); lvwConversionResults.Items.Clear(); lvwValidationResults.Items.Clear();
                var plan = await Task.Run(() => ResourceConversionService.Prepare(rows.Select(r => r.Input),options,token)); token.ThrowIfCancellationRequested(); if (!Current(version)) return; LastPlan = plan; ShowResults(plan);
                if (plan.ReplacedFiles.Length > 0 && !ConfirmReplacements(plan)) { foreach (var row in rows) row.Status = "Not published"; Log("Replacement review cancelled; no destination files changed."); return; }
                token.ThrowIfCancellationRequested(); if (!Current(version)) return; await Task.Run(() => plan.Apply(token)); if (closing || IsDisposed) return;
                ShowResults(plan); Log("Converted " + plan.Items.Count(i => i.Status == "Converted") + "; failed " + plan.Items.Count(i => i.Status == "Failed") + "." + (plan.ReportPath == null ? "" : " XML report: " + plan.ReportPath)); tabDiagnostics.SelectedTab = tpgConversionResults;
                if (options.OpenDirectory && Directory.Exists(options.Directory) && plan.Items.Any(i => i.Status == "Converted")) RevealDirectory(Path.GetFullPath(options.Directory));
            });
        }
        private void ShowResults(ResourceConversionPlan plan)
        {
            lvwConversionResults.BeginUpdate(); lvwValidationResults.BeginUpdate(); lvwConversionResults.Items.Clear(); lvwValidationResults.Items.Clear();
            foreach (var item in plan.Items) { var row = queue.FirstOrDefault(r => Path.GetFullPath(r.Source).Equals(item.Source,StringComparison.OrdinalIgnoreCase)); if (row != null) { row.Status = item.Status; row.Output = item.Status == "Converted" ? item.Destination : ""; } lvwConversionResults.Items.Add(new ListViewItem(new[] { Path.GetFileName(item.Source),item.Source,item.Destination,item.Milliseconds + " ms preparation",item.Status }));
                foreach (string line in item.Details.Split(new[] { Environment.NewLine },StringSplitOptions.RemoveEmptyEntries).Take(100)) lvwValidationResults.Items.Add(new ListViewItem(new[] { item.Status == "Failed" ? "Error" : line.StartsWith("Not checked:",StringComparison.Ordinal) || line.Contains("not tested") ? "Not checked" : "Information","",Path.GetFileName(item.Source),line })); Log(Path.GetFileName(item.Source) + ": " + item.Status + Environment.NewLine + item.Details); }
            lvwConversionResults.EndUpdate(); lvwValidationResults.EndUpdate(); RefreshQueue();
        }
    }
}
