// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Odyssey.Classes.Systems.Diagnostics;
using Odyssey.Classes.Systems.Editor.Archives;
using Odyssey.Classes.Systems.Resources;
using OdysseyDesktop.Services;

namespace OdysseyDesktop.Forms.ToolsMenu
{
    public partial class OdysseyArchiveManagerForm
    {
        private sealed class Finding { internal string Severity,Message,Name; }
        private void RefreshDocument()
        {
            string selected = lvwArchiveResources.SelectedItems.Count == 1 ? ((EntryView)lvwArchiveResources.SelectedItems[0].Tag).Name : null;
            updating = true;
            try {
                entries.Clear();
                if (Document != null) {
                    var layout = Document.GetLayout().ToDictionary(r => r.Name,StringComparer.OrdinalIgnoreCase);
                    foreach (var resource in Document.Resources) { var entry = layout[resource.Name]; entries.Add(new EntryView { Name = resource.Name,Type = resource.Type,ResourceId = entry.ResourceId,Size = resource.Length,Offset = entry.Offset,Source = Document.SourcePath ?? Document.Name,Resource = resource }); }
                } else if (indexed != null) foreach (var resource in indexed) if (resource.Entry != null) entries.Add(new EntryView { Name = resource.Name,Type = unchecked((uint)resource.Entry.ResourceType),ResourceId = resource.Entry.ResourceID,Size = resource.Length,Offset = -1,Source = resource.Path,Indexed = resource });
                txtArchiveFile.Text = SourcePath ?? Document?.Name ?? ""; lblArchiveFormatValue.Text = Document?.Format ?? (indexPath == null ? "—" : Path.GetExtension(indexPath).TrimStart('.').ToUpperInvariant()); lblArchiveVersionValue.Text = Document != null ? "V1.0" : "—";
                cboArchiveAccess.SelectedIndex = Document != null && !Document.IsReadOnly ? 1 : 0;
                string type = cboResourceType.SelectedItem as string; cboResourceType.Items.Clear(); cboResourceType.Items.Add("All types"); cboResourceType.Items.AddRange(entries.Select(e => Path.GetExtension(e.Name)).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(e => e).Cast<object>().ToArray()); cboResourceType.SelectedIndex = type == null || !cboResourceType.Items.Contains(type) ? 0 : cboResourceType.Items.IndexOf(type);
                tvwArchiveExplorer.BeginUpdate(); tvwArchiveExplorer.Nodes.Clear();
                if (Document != null || indexed != null) { var root = tvwArchiveExplorer.Nodes.Add(Document?.Name ?? Path.GetFileName(indexPath)); foreach (var group in entries.GroupBy(e => Path.GetExtension(e.Name)).OrderBy(g => g.Key)) { var node = root.Nodes.Add(group.Key + " (" + group.Count() + ")"); node.Tag = group.Key; foreach (var entry in group) node.Nodes.Add(new TreeNode(entry.Name) { Tag = entry }); } root.Expand(); }
                tvwArchiveExplorer.EndUpdate(); lvwPendingChanges.Items.Clear();
                if (Document != null) foreach (var change in Document.GetChanges()) lvwPendingChanges.Items.Add(new ListViewItem(new[] { change.Kind,change.Name,change.OriginalSize.ToString("N0"),change.NewSize.ToString("N0"),"Archive buffer","Pending" }) { Tag = change });
                cboSelectedResource.Items.Clear(); cboSelectedResource.Items.AddRange(entries.Cast<object>().ToArray());
                stlResourceCount.Text = entries.Count.ToString("N0") + " resources"; stlModifiedCount.Text = lvwPendingChanges.Items.Count + " pending changes"; stlArchiveSize.Text = Document != null ? Document.GetBytes().LongLength.ToString("N0") + " bytes" : "Index only";
                Text = "Archive Manager" + (Document != null ? " — " + Document.Name + (Document.HasChanges ? " *" : "") : indexPath != null ? " — " + Path.GetFileName(indexPath) : "");
            } finally { updating = false; }
            RenderRows(); if (selected != null) SelectEntry(selected); if (lvwArchiveResources.SelectedItems.Count == 0) ShowArchiveProperties(); UpdateState();
        }
        private void RenderRows()
        {
            var changes = Document == null ? new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase) : Document.GetChanges().GroupBy(c => c.Name,StringComparer.OrdinalIgnoreCase).ToDictionary(g => g.Key,g => g.First().Kind,StringComparer.OrdinalIgnoreCase);
            string filter = txtResourceFilter.Text.Trim(),type = cboResourceType.SelectedIndex > 0 ? (string)cboResourceType.SelectedItem : null;
            lvwArchiveResources.BeginUpdate(); lvwArchiveResources.Items.Clear();
            foreach (var entry in entries.Where(e => (filter.Length == 0 || e.Name.IndexOf(filter,StringComparison.OrdinalIgnoreCase) >= 0) && (type == null || Path.GetExtension(e.Name).Equals(type,StringComparison.OrdinalIgnoreCase)) && (treeType == null || Path.GetExtension(e.Name).Equals(treeType,StringComparison.OrdinalIgnoreCase)))) {
                string change; lvwArchiveResources.Items.Add(new ListViewItem(new[] { entry.Name,Path.GetExtension(entry.Name).TrimStart('.'),entry.Indexed == null ? entry.ResourceId.ToString() : "See KEY/BIF",entry.Size < 0 ? "Not indexed" : entry.Size.ToString("N0"),entry.Offset < 0 ? "Not indexed" : "0x" + entry.Offset.ToString("X"),changes.TryGetValue(entry.Name,out change) ? change : "Unchanged" }) { Tag = entry });
            }
            lvwArchiveResources.EndUpdate(); UpdateState();
        }
        public bool SelectResource(string name) { SelectEntry(name); return lvwArchiveResources.SelectedItems.Count == 1; }
        private void SelectEntry(string name) { foreach (ListViewItem row in lvwArchiveResources.Items) { row.Selected = ((EntryView)row.Tag).Name.Equals(name,StringComparison.OrdinalIgnoreCase); if (row.Selected) { row.Focused = true; row.EnsureVisible(); } } ShowProperties(); UpdateState(); }
        private EntryView[] SelectedEntries() => lvwArchiveResources.SelectedItems.Cast<ListViewItem>().Select(row => (EntryView)row.Tag).ToArray();
        private EntryView Single() { var selected = SelectedEntries(); if (selected.Length != 1) throw new InvalidOperationException("Select one resource first."); return selected[0]; }
        private byte[] Read(EntryView entry) { if (entry.Resource != null) { if (entry.Size > 64L*1024*1024) throw new InvalidDataException("Resource exceeds the 64 MiB operation limit: " + entry.Name); return entry.Resource.GetBytes(); } if (session == null) throw new InvalidOperationException("Bind an SDK session before reading indexed resources."); return entry.Indexed.Read(session.App.Resources,64*1024*1024); }
        private void ShowProperties() { if (updating) return; var selected = SelectedEntries(); prgResourceProperties.SelectedObject = selected.Length == 1 ? selected[0] : null; updating = true; cboSelectedResource.SelectedItem = selected.Length == 1 ? selected[0] : null; updating = false; }
        private void ShowArchiveProperties() { prgResourceProperties.SelectedObject = new { File = txtArchiveFile.Text,Format = lblArchiveFormatValue.Text,Resources = entries.Count,ReadOnly = !Writable,PendingChanges = lvwPendingChanges.Items.Count,IndexedOffsets = Document != null }; }
        private void UpdateState()
        {
            bool loaded = Document != null || indexed != null,single = lvwArchiveResources.SelectedItems.Count == 1,selected = lvwArchiveResources.SelectedItems.Count > 0,idle = !IsBusy;
            tsbNewArchive.Enabled = tsbOpenArchive.Enabled = btnBrowseArchive.Enabled = idle; tsbSaveArchive.Enabled = CanExecute(DocumentCommand.Save); tsbSaveArchiveAs.Enabled = idle && loaded;
            tsbCloseArchive.Enabled = tsbRefreshArchive.Enabled = idle && loaded; cboArchiveAccess.Enabled = idle && Document != null; cboTargetGame.Enabled = idle;
            tsbAddResources.Enabled = mnuResourceAdd.Enabled = Writable; tsbReplaceResource.Enabled = mnuResourceReplace.Enabled = mnuResourceRename.Enabled = Writable && single; tsbRemoveResources.Enabled = mnuResourceRemove.Enabled = Writable && selected;
            tsbExtractResources.Enabled = mnuResourceExtract.Enabled = idle && selected; mnuExplorerExtract.Enabled = idle && loaded; tsbValidateArchive.Enabled = idle && loaded; mnuResourceValidate.Enabled = idle && selected;
            tsbRebuildArchive.Enabled = Writable; tsbRevertAll.Enabled = Writable && Document.HasChanges; tsbRevertSelected.Enabled = Writable && lvwPendingChanges.SelectedItems.Count > 0; mnuResourceRevert.Enabled = Writable && selected && Document.HasChanges;
            mnuResourceOpen.Enabled = mnuResourceOpenReadOnly.Enabled = idle && single; mnuResourceCopyName.Enabled = mnuResourceProperties.Enabled = idle && selected; mnuExplorerRefresh.Enabled = mnuExplorerProperties.Enabled = idle && loaded;
            btnCancelOperation.Enabled = IsBusy; btnClose.Enabled = idle; CommandsChanged?.Invoke(this,EventArgs.Empty);
        }
        private void AddFromDialog() { string[] paths = RequestAddPaths(); if (paths != null) AddFiles(paths); }
        public void AddFiles(IEnumerable<string> paths)
        {
            RequireWritable(); var resources = new List<ArchiveResource>(); long size = 0;
            foreach (string path in paths) { if (resources.Count >= 10000) throw new InvalidDataException("Add at most 10,000 files at a time."); byte[] bytes = ReadInput(path); size += bytes.Length; if (size > 256L*1024*1024) throw new InvalidDataException("Selected inputs exceed 256 MiB."); resources.Add(ArchiveResource.FromFileName(Path.GetFileName(path),bytes)); }
            Document.Apply(edit => { foreach (var resource in resources) edit.Put(resource,false); }); RefreshDocument(); Log("Added " + resources.Count + " resources to the archive buffer. Save to write the archive.");
        }
        private static byte[] ReadInput(string path) { using (var stream = File.OpenRead(path)) { if (stream.Length > 64L*1024*1024) throw new InvalidDataException("Input exceeds 64 MiB."); using (var reader = new BinaryReader(stream)) return reader.ReadBytes((int)stream.Length); } }
        private void ReplaceFromDialog() { var entry = Single(); string path = RequestReplacementPath(); if (path != null) ReplaceResource(entry.Name,path); }
        public void ReplaceResource(string name,string path) { RequireWritable(); var old = Document.Find(name) ?? throw new FileNotFoundException(name); var replacement = ArchiveResource.FromFileName(Path.GetFileName(path),ReadInput(path)); if (replacement.Type != old.Type) throw new InvalidDataException("Replacement must have the same resource type as " + name + "."); Document.Apply(edit => edit.Put(new ArchiveResource(old.ResRef,old.Type,replacement.GetBytes()),true)); RefreshDocument(); }
        private void RemoveSelected() { RequireWritable(); var names = SelectedEntries().Select(e => e.Name).ToArray(); Document.Apply(edit => { foreach (string name in names) edit.Remove(name); }); RefreshDocument(); }
        public void OpenEntry(string name,bool readOnly)
        {
            if (session == null) throw new InvalidOperationException("Bind an SDK session first."); var entry = entries.Single(e => e.Name.Equals(name,StringComparison.OrdinalIgnoreCase)); var parent = Document; byte[] original = Read(entry); bool locked = readOnly || parent == null || parent.IsReadOnly;
            if (entry.Indexed?.Game != null && GameIndex >= 0 && !String.Equals(entry.Indexed.Game.DirectoryPath,session.App.GetGame(GameIndex).DirectoryPath,StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("Activate the indexed game's installation before opening resources with game-table lookups.");
            Func<string,byte[]> resolve = filename => { var local = entries.FirstOrDefault(e => e.Name.Equals(filename,StringComparison.OrdinalIgnoreCase)); if (local != null) return Read(local); if (entry.Indexed != null) { var found = new ResourceExtractionResolver(CancellationToken.None).Resolve(entry.Indexed,filename); return found?.Read(session.App.Resources,64*1024*1024); } if (GameIndex < 0) return null; var game = session.App.GetGame(GameIndex); if (!game.IsAvailable) return null; string over = Path.Combine(game.OverridePath,filename); if (File.Exists(over)) return ResourceExtractionCatalog.CaptureFile(over,game).Read(session.App.Resources,64*1024*1024); var foundEntry = ResourceExtractionCatalog.Read(game.KeyPath,game,CancellationToken.None).Resources.FirstOrDefault(r => r.Name.Equals(filename,StringComparison.OrdinalIgnoreCase)); return foundEntry?.Read(session.App.Resources,64*1024*1024); };
            var expected = parent?.Resources.ToDictionary(r => r.Name,r => r,StringComparer.OrdinalIgnoreCase);
            Action<IDictionary<string,byte[]>> commit = package => {
                if (Document != parent || parent == null || parent.IsReadOnly) throw new InvalidOperationException("The containing archive changed or became read-only. Reopen the resource.");
                foreach (var item in package) { ArchiveResource before; expected.TryGetValue(item.Key,out before); var now = parent.Find(item.Key); if (before == null ? now != null : now == null || !before.GetBytes().SequenceEqual(now.GetBytes())) throw new InvalidOperationException("A resource changed while its editor was open: " + item.Key); }
                parent.Apply(edit => { foreach (var item in package) edit.Put(ArchiveResource.FromFileName(item.Key,item.Value),true); }); expected = parent.Resources.ToDictionary(r => r.Name,r => r,StringComparer.OrdinalIgnoreCase); RefreshDocument();
            };
            EmbeddedResourceEditor.Open(this,session,name,original,GameIndex,locked,bytes => commit(new Dictionary<string,byte[]> { { name,bytes } }),resolve,commit);
        }
        private async Task ExtractFromDialog(bool container) { try { var selected = container ? lvwArchiveResources.Items.Cast<ListViewItem>().Select(r => ((EntryView)r.Tag).Name).ToArray() : SelectedEntries().Select(r => r.Name).ToArray(); string path = RequestExtractDirectory(); if (path != null) await ExtractToAsync(path,selected); } catch (Exception error) { Log(error.Message); } }
        public Task ExtractToAsync(string directory,IEnumerable<string> names)
        {
            string[] selected = names.ToArray(); var archive = Document; var source = entries.Where(e => selected.Contains(e.Name,StringComparer.OrdinalIgnoreCase)).ToArray();
            return Start(async (token,version) => { if (session == null) throw new InvalidOperationException("Bind an SDK session first."); if (source.Length != selected.Distinct(StringComparer.OrdinalIgnoreCase).Count()) throw new InvalidDataException("One or more selected resources are missing."); var manager = session.App.Resources; Action<string> guard = session.EnsureWritableOutput;
                var plan = await Task.Run(() => archive != null ? archive.PrepareExtraction(selected,directory,ResourceImportConflict.Abort,guard,token) : ResourceExtractionService.Prepare(source.Select(e => e.Indexed),new ResourceExtractionOptions { Directory = directory,Conflict = ResourceImportConflict.Abort,EnsureWritableOutput = guard },manager,null,token));
                token.ThrowIfCancellationRequested(); if (!Current(version)) return; await Task.Run(() => plan.Apply(token,null)); if (Current(version)) Log("Extracted " + plan.Items.Count + " resources to " + directory + ". Existing different files were not overwritten.");
            });
        }
        private List<Finding> Inspect(IEnumerable<EntryView> resources,CancellationToken token)
        {
            var result = new List<Finding>();
            foreach (var entry in resources) {
                token.ThrowIfCancellationRequested(); if (result.Count >= 10000) { result.Add(new Finding { Severity = "Not checked",Name = "Remaining resources",Message = "Report reached 10,000 findings. Select a smaller group." }); break; }
                try { var report = ResourceHeaderInspector.Inspect(entry.Name,Read(entry)); foreach (string message in report.Errors) result.Add(new Finding { Severity = "Error",Name = entry.Name,Message = message }); foreach (string message in report.Warnings) result.Add(new Finding { Severity = "Warning",Name = entry.Name,Message = message }); foreach (string message in report.SkippedChecks) result.Add(new Finding { Severity = "Not checked",Name = entry.Name,Message = message }); foreach (string message in report.Notes) result.Add(new Finding { Severity = "Information",Name = entry.Name,Message = message }); if (report.Errors.Count == 0) result.Add(new Finding { Severity = "Information",Name = entry.Name,Message = report.Checks.Count > 0 ? "Listed header/structure checks completed; see unchecked coverage. Game behaviour was not tested." : "No structural check is available for this resource type." }); }
                catch (Exception error) { result.Add(new Finding { Severity = "Error",Name = entry.Name,Message = error.Message }); }
            }
            return result;
        }
        private void DisplayValidation(List<Finding> findings) { lvwValidation.BeginUpdate(); lvwValidation.Items.Clear(); foreach (var finding in findings) lvwValidation.Items.Add(new ListViewItem(new[] { finding.Severity,"",finding.Message,finding.Name,"—" })); lvwValidation.EndUpdate(); tabDiagnostics.SelectedTab = tpgValidation; Log(findings.Count(f => f.Severity == "Error") + " errors, " + findings.Count(f => f.Severity == "Warning") + " warnings. Unchecked coverage is listed separately; this is not a game runtime test."); }
        public Task ValidateAsync(bool selectedOnly = false) { var snapshot = selectedOnly ? SelectedEntries() : entries.ToArray(); return Start(async (token,version) => { var result = await Task.Run(() => Inspect(snapshot,token)); if (Current(version)) DisplayValidation(result); }); }
        public IEnumerable<DesktopSearchResource> CaptureSearchResources(bool allTabs,bool content)
        {
            var parent = Document; var sourceIndex = indexed; long total = 0;
            foreach (var entry in entries) { var snapshot = DesktopSearchResource.Buffer(this,session,entry.Name,GameIndex,() => Read(entry),content); total += Math.Max(0,snapshot.Input.Length); if (total > 256L*1024*1024) throw new InvalidDataException("Archive search snapshot exceeds 256 MiB. Use a narrower resource source."); var open = snapshot.Open; snapshot.Open = readOnly => { if (!readOnly && (Document != parent || indexed != sourceIndex)) throw new InvalidOperationException("This archive changed. Run the search again."); if (!readOnly && parent != null && !entry.Resource.GetBytes().SequenceEqual(parent.Find(entry.Name)?.GetBytes() ?? new byte[0])) throw new InvalidOperationException("This resource changed. Run the search again."); open(readOnly); if (!readOnly) SelectEntry(entry.Name); }; yield return snapshot; }
        }
    }
}
