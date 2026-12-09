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
using Odyssey.Classes.Systems.Editor.Archives;
using Odyssey.Classes.Systems.Resources;
using Odyssey.Classes.Systems.Resources.Search;
using OdysseyDesktop.Services;

namespace OdysseyDesktop.Forms.ToolsMenu
{
    public partial class OdysseyArchiveManagerForm : IDesktopDocument,IDesktopSearchDocument
    {
        private sealed class EntryView
        {
            [ReadOnly(true)] public string Name { get; set; }
            [ReadOnly(true)] public uint Type { get; set; }
            [ReadOnly(true)] public uint ResourceId { get; set; }
            [ReadOnly(true)] public long Size { get; set; }
            [ReadOnly(true)] public long Offset { get; set; }
            [ReadOnly(true)] public string Source { get; set; }
            internal ArchiveResource Resource;
            internal DiscoveredResource Indexed;
            public override string ToString() => Name;
        }
        private DesktopSession session;
        private readonly List<EntryView> entries = new List<EntryView>();
        private IList<DiscoveredResource> indexed;
        private string indexPath;
        private CancellationTokenSource cancellation;
        private bool updating,closing;
        private int contextVersion;
        private string treeType;
        public ArchiveDocument Document { get; private set; }
        public int GameIndex => cboTargetGame.SelectedIndex-1;
        public bool IsBusy => cancellation != null;
        public Task CurrentOperation { get; private set; }
        public event EventHandler CommandsChanged;
        public Func<string> RequestOpenPath { get; set; }
        public Func<string> RequestNewFormat { get; set; }
        public Func<string[]> RequestAddPaths { get; set; }
        public Func<string> RequestReplacementPath { get; set; }
        public Func<string,string> RequestResourceName { get; set; }
        public Func<string> RequestExtractDirectory { get; set; }
        public Func<string> RequestOutputPath { get; set; }
        public Func<SaveDocumentRequest,bool> RequestSaveAs { get; set; }
        public Func<DialogResult> ConfirmUnsavedChanges { get; set; }
        private bool Writable => Document != null && !Document.IsReadOnly && !IsBusy;
        private void InitializeSdkForm()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            cboTargetGame.SelectedIndex = cboArchiveAccess.SelectedIndex = cboResourceType.SelectedIndex = 0; txtArchiveFile.ReadOnly = true;
            RequestOpenPath = () => ofdArchive.ShowDialog(this) == DialogResult.OK ? ofdArchive.FileName : null;
            RequestNewFormat = () => EditorDialogs.Prompt(this,"New archive format: MOD, ERF, RIM, SAV or HAK","MOD");
            RequestAddPaths = () => ofdAddResources.ShowDialog(this) == DialogResult.OK ? ofdAddResources.FileNames : null;
            RequestReplacementPath = () => ofdReplaceResource.ShowDialog(this) == DialogResult.OK ? ofdReplaceResource.FileName : null;
            RequestResourceName = value => EditorDialogs.Prompt(this,"Resource reference (without extension); embedded references remain unchanged",value);
            RequestExtractDirectory = () => fbdExtractResources.ShowDialog(this) == DialogResult.OK ? fbdExtractResources.SelectedPath : null;
            RequestOutputPath = () => sfdOutput.ShowDialog(this) == DialogResult.OK ? sfdOutput.FileName : null;
            RequestSaveAs = request => EditorDialogs.SaveAs(this,session,request);
            ConfirmUnsavedChanges = () => MessageBox.Show(this,"Save pending archive changes before continuing?","Unsaved archive",MessageBoxButtons.YesNoCancel,MessageBoxIcon.Question);
            tsbNewArchive.Click += delegate { Run(() => { string format = RequestNewFormat(); if (format != null) NewArchive(format.Trim().ToUpperInvariant()); }); };
            tsbOpenArchive.Click += async delegate { await BrowseArchive(); }; btnBrowseArchive.Click += async delegate { await BrowseArchive(); };
            tsbSaveArchive.Click += delegate { Run(() => Save(false)); }; tsbSaveArchiveAs.Click += delegate { Run(() => Save(true)); };
            tsbCloseArchive.Click += delegate { Run(CloseArchive); }; btnClose.Click += delegate { Close(); };
            tsbRefreshArchive.Click += async delegate { string path = Document?.SourcePath ?? indexPath; if (String.IsNullOrEmpty(path)) RefreshDocument(); else await LoadFileAsync(path,Document?.IsReadOnly ?? true,GameIndex); };
            mnuExplorerRefresh.Click += delegate { Run(RefreshDocument); }; mnuExplorerExpandAll.Click += delegate { tvwArchiveExplorer.ExpandAll(); };
            mnuExplorerCollapseAll.Click += delegate { updating = true; try { tvwArchiveExplorer.CollapseAll(); if (tvwArchiveExplorer.Nodes.Count > 0) tvwArchiveExplorer.SelectedNode = tvwArchiveExplorer.Nodes[0]; treeType = null; } finally { updating = false; } RenderRows(); };
            tvwArchiveExplorer.NodeMouseClick += delegate(object sender,TreeNodeMouseClickEventArgs e) { if (e.Button == MouseButtons.Right) tvwArchiveExplorer.SelectedNode = e.Node; };
            tvwArchiveExplorer.AfterSelect += delegate(object sender,TreeViewEventArgs e) { if (updating || e.Node == null) return; var entry = e.Node.Tag as EntryView; treeType = entry == null ? e.Node.Tag as string : Path.GetExtension(entry.Name); RenderRows(); if (entry != null) SelectEntry(entry.Name); };
            txtResourceFilter.TextChanged += delegate { if (!updating) RenderRows(); }; cboResourceType.SelectedIndexChanged += delegate { if (!updating) RenderRows(); };
            btnClearFilter.Click += delegate { txtResourceFilter.Clear(); cboResourceType.SelectedIndex = 0; treeType = null; RenderRows(); };
            lvwArchiveResources.HideSelection = lvwPendingChanges.HideSelection = false; lvwArchiveResources.SelectedIndexChanged += delegate { ShowProperties(); UpdateState(); };
            cboSelectedResource.SelectedIndexChanged += delegate { if (!updating && cboSelectedResource.SelectedItem is EntryView) SelectEntry(((EntryView)cboSelectedResource.SelectedItem).Name); };
            cboArchiveAccess.SelectedIndexChanged += delegate { if (updating) return; if (Document != null) Document.SetReadOnly(cboArchiveAccess.SelectedIndex == 0); else if (indexed != null) { updating = true; cboArchiveAccess.SelectedIndex = 0; updating = false; Log("KEY/BIF indexes are read-only. Save As a resource archive to create an editable copy."); } UpdateState(); };
            cboTargetGame.SelectedIndexChanged += delegate { if (!updating) { contextVersion++; cancellation?.Cancel(); lvwValidation.Items.Clear(); } };
            tsbAddResources.Click += delegate { Run(AddFromDialog); }; mnuResourceAdd.Click += delegate { Run(AddFromDialog); };
            tsbReplaceResource.Click += delegate { Run(ReplaceFromDialog); }; mnuResourceReplace.Click += delegate { Run(ReplaceFromDialog); };
            mnuResourceRename.Click += delegate { Run(() => { var entry = Single(); string name = RequestResourceName(Path.GetFileNameWithoutExtension(entry.Name)); if (name != null) { RequireWritable(); Document.Apply(edit => edit.Rename(entry.Name,name)); RefreshDocument(); Log("Renamed filename only; embedded names/references were not rewritten."); } }); };
            tsbRemoveResources.Click += delegate { Run(RemoveSelected); }; mnuResourceRemove.Click += delegate { Run(RemoveSelected); };
            mnuResourceOpen.Click += delegate { Run(() => OpenEntry(Single().Name,false)); }; mnuResourceOpenReadOnly.Click += delegate { Run(() => OpenEntry(Single().Name,true)); }; lvwArchiveResources.DoubleClick += delegate { Run(() => OpenEntry(Single().Name,false)); };
            tsbExtractResources.Click += async delegate { await ExtractFromDialog(false); }; mnuResourceExtract.Click += async delegate { await ExtractFromDialog(false); }; mnuExplorerExtract.Click += async delegate { await ExtractFromDialog(true); };
            tsbValidateArchive.Click += async delegate { await ValidateAsync(false); }; mnuResourceValidate.Click += async delegate { await ValidateAsync(true); };
            tsbRebuildArchive.Click += delegate { Run(() => { RequireWritable(); Document.Rebuild(); RefreshDocument(); Log("Archive layout rebuilt in memory. Resource bytes and supported header metadata are retained; unreferenced padding may be omitted when saved. Undo restores the previous layout."); }); };
            tsbRevertSelected.Click += delegate { Run(() => { RequireWritable(); Document.RevertChanges(lvwPendingChanges.SelectedItems.Cast<ListViewItem>().Select(row => (ArchiveChange)row.Tag)); RefreshDocument(); }); };
            tsbRevertAll.Click += delegate { Run(() => { RequireWritable(); Document.RevertAll(); RefreshDocument(); }); };
            mnuResourceRevert.Click += delegate { Run(() => { RequireWritable(); var names = new HashSet<string>(SelectedEntries().Select(r => r.Name),StringComparer.OrdinalIgnoreCase); Document.RevertChanges(Document.GetChanges().Where(c => names.Contains(c.Name))); RefreshDocument(); }); };
            lvwPendingChanges.SelectedIndexChanged += delegate { UpdateState(); };
            mnuResourceCopyName.Click += delegate { Run(() => { string text = String.Join(Environment.NewLine,SelectedEntries().Select(r => r.Name)); if (text.Length > 0) Clipboard.SetText(text); }); };
            mnuResourceProperties.Click += delegate { ShowProperties(); prgResourceProperties.Focus(); }; mnuExplorerProperties.Click += delegate { ShowArchiveProperties(); prgResourceProperties.Focus(); };
            tsbClearOutput.Click += delegate { rtbOutput.Clear(); }; tsbSaveOutput.Click += delegate { Run(() => { string path = RequestOutputPath(); if (path != null) SaveOutput(path); }); };
            btnCancelOperation.Click += delegate { cancellation?.Cancel(); Log("Stopping operation; partial extraction output will be rolled back."); };
            FormClosing += delegate(object sender,FormClosingEventArgs e) { try { if (!MayLeave()) { e.Cancel = true; return; } closing = true; cancellation?.Cancel(); } catch (Exception error) { Log(error.Message); e.Cancel = true; } };
            Disposed += delegate { if (session != null) session.Changed -= SessionChanged; };
            ttpArchive.SetToolTip(chkValidateBeforeSave,"Checks archive layout and supported resource headers/structures. Missing checks are reported; this does not test game behaviour.");
            RefreshDocument();
        }
        public void BindSession(DesktopSession value) { if (session != null) session.Changed -= SessionChanged; session = value ?? throw new ArgumentNullException(nameof(value)); session.Changed += SessionChanged; if (Document == null && indexed == null) cboTargetGame.SelectedIndex = session.GameIndex+1; }
        private void SessionChanged(object sender,EventArgs args) { contextVersion++; cancellation?.Cancel(); lvwValidation.Items.Clear(); Log("SDK configuration changed. Existing archive bytes are retained; resource lookups use the selected game context."); }
        private async Task BrowseArchive() { string path = RequestOpenPath(); if (path != null) await LoadFileAsync(path,cboArchiveAccess.SelectedIndex == 0,GameIndex); }
        public bool NewArchive(string format = "MOD") { if (!MayLeave()) return false; var document = ArchiveDocument.Create("untitled." + format.ToLowerInvariant(),format); SetDocument(document); return true; }
        public bool LoadFile(string path,bool readOnly = true,int gameIndex = -1)
        {
            if (!MayLeave()) return false;
            if (new[] { ".key",".bif" }.Contains(Path.GetExtension(path).ToLowerInvariant())) { if (session == null) throw new InvalidOperationException("Bind an SDK session before opening an index."); var report = ResourceExtractionCatalog.Read(path,gameIndex < 0 ? null : session.App.GetGame(gameIndex),CancellationToken.None); SetIndex(path,report,gameIndex); }
            else SetDocument(ArchiveDocument.LoadFile(path,readOnly),gameIndex); return true;
        }
        public bool LoadResource(byte[] bytes,string name,int gameIndex,bool readOnly) { if (!MayLeave()) return false; SetDocument(ArchiveDocument.Load(bytes,name,readOnly),gameIndex); return true; }
        public Task LoadFileAsync(string path,bool readOnly = true,int gameIndex = -1) => Start(async (token,version) => {
            if (!MayLeave()) return; bool index = new[] { ".key",".bif" }.Contains(Path.GetExtension(path).ToLowerInvariant());
            if (index) { if (session == null) throw new InvalidOperationException("Bind an SDK session before opening an index."); var game = gameIndex < 0 ? null : session.App.GetGame(gameIndex); var report = await Task.Run(() => ResourceExtractionCatalog.Read(path,game,token)); if (Current(version)) SetIndex(path,report,gameIndex); }
            else { var document = await Task.Run(() => ArchiveDocument.LoadFile(path,readOnly)); token.ThrowIfCancellationRequested(); if (Current(version)) SetDocument(document,gameIndex); }
        });
        private void SetDocument(ArchiveDocument document,int gameIndex = -2) { Document = document; indexed = null; indexPath = null; if (gameIndex >= -1) { updating = true; cboTargetGame.SelectedIndex = gameIndex+1; updating = false; } treeType = null; lvwValidation.Items.Clear(); RefreshDocument(); }
        private void SetIndex(string path,ResourceDiscoveryReport report,int gameIndex) { Document = null; indexed = report.Resources; indexPath = Path.GetFullPath(path); updating = true; cboTargetGame.SelectedIndex = gameIndex+1; updating = false; treeType = null; RefreshDocument(); foreach (string message in report.Problems) Log(message); if (report.Truncated || report.Cancelled) Log("Index is partial. Refresh or choose a specific source before exporting a complete copy."); }
        private bool MayLeave() { if (Document == null || !Document.HasChanges) return true; var answer = ConfirmUnsavedChanges(); return answer == DialogResult.No || answer == DialogResult.Yes && Save(false); }
        private void CloseArchive() { if (MayLeave()) { Document = null; indexed = null; indexPath = null; treeType = null; RefreshDocument(); } }
        private void RequireWritable() { if (!Writable) throw new InvalidOperationException("Open an editable resource archive before changing entries. KEY/BIF sources are read-only."); }
        private string SourcePath => Document?.SourcePath ?? indexPath;
        private bool Save(bool saveAs)
        {
            if (session == null) throw new InvalidOperationException("Bind an SDK desktop session before saving.");
            if (Document == null && indexed == null) throw new InvalidOperationException("Open or create an archive.");
            if (chkValidateBeforeSave.Checked) { var validation = Inspect(entries.ToArray(),CancellationToken.None); DisplayValidation(validation); if (validation.Any(v => v.Severity == "Error")) throw new InvalidDataException("Resolve the listed validation errors or explicitly disable validation before saving."); }
            if (saveAs || Document == null || Document.IsReadOnly || String.IsNullOrEmpty(Document.SourcePath)) return RequestSaveAs(SaveRequest());
            session.EnsureWritableOutput(Document.SourcePath); Document.Save(Document.SourcePath,true,chkCreateBackup.Checked); RefreshDocument(); Log("Archive saved: " + Document.SourcePath); return true;
        }
        private SaveDocumentRequest SaveRequest()
        {
            var archive = Document ?? SnapshotIndex(); string source = SourcePath;
            return new SaveDocumentRequest { Name = archive.Name,SourcePath = source,GameIndex = GameIndex,ReadOnly = Document == null || archive.IsReadOnly,Modified = archive.HasChanges,CurrentFormat = archive.Format,
                Formats = new[] { "MOD","ERF","RIM","SAV","HAK" }.Select(f => new DocumentSaveFormat(f,f + " resource archive","." + f.ToLowerInvariant())).ToArray(),Serialize = archive.Serialize,
                Write = (path,format,open,overwrite,backup) => { session.EnsureWritableOutput(path); if (!open && String.Equals(Path.GetFullPath(path),source,StringComparison.OrdinalIgnoreCase)) throw new IOException("Export to a different path, or open the saved output to update the document baseline."); string result = open ? archive.SaveAs(path,format,overwrite,backup) : ResourceFileWriter.Write(path,archive.Serialize(format),overwrite,backup); if (open) SetDocument(archive); Log("Saved " + path); return result; } };
        }
        private ArchiveDocument SnapshotIndex()
        {
            var resources = new List<ArchiveResource>(); long bytes = 0;
            foreach (var entry in entries) { byte[] data = Read(entry); bytes += data.Length; if (bytes > 256L*1024*1024) throw new InvalidDataException("Index contents exceed the 256 MiB editable archive limit. Extract a smaller selection."); resources.Add(new ArchiveResource(entry.Indexed.Entry.ResRef,entry.Type,data)); }
            string format = resources.Any(r => r.Type > UInt16.MaxValue) ? "RIM" : "ERF"; var document = ArchiveDocument.Create(Path.GetFileNameWithoutExtension(indexPath) + "." + format.ToLowerInvariant(),format); document.Apply(edit => { foreach (var resource in resources) edit.Put(resource,false); }); return document;
        }
        public bool CanExecute(DocumentCommand command)
        {
            if (IsBusy) return false; switch (command) { case DocumentCommand.Save: return Document != null && (Document.HasChanges || String.IsNullOrEmpty(Document.SourcePath)); case DocumentCommand.SaveAs: return Document != null || indexed != null; case DocumentCommand.Undo: return Writable && Document.CanUndo; case DocumentCommand.Redo: return Writable && Document.CanRedo; case DocumentCommand.Copy: return lvwArchiveResources.SelectedItems.Count > 0; case DocumentCommand.Delete: return Writable && lvwArchiveResources.SelectedItems.Count > 0; default: return false; }
        }
        public bool Execute(DocumentCommand command) { if (!CanExecute(command)) return false; switch (command) { case DocumentCommand.Save: return Save(false); case DocumentCommand.SaveAs: return Save(true); case DocumentCommand.Undo: Document.Undo(); RefreshDocument(); break; case DocumentCommand.Redo: Document.Redo(); RefreshDocument(); break; case DocumentCommand.Copy: string text = String.Join(Environment.NewLine,SelectedEntries().Select(r => r.Name)); if (text.Length > 0) Clipboard.SetText(text); break; case DocumentCommand.Delete: RemoveSelected(); break; } return true; }
        private Task Start(Func<CancellationToken,int,Task> work) { if (IsBusy) return CurrentOperation ?? Task.FromResult(0); CurrentOperation = Work(work); return CurrentOperation; }
        private async Task Work(Func<CancellationToken,int,Task> work)
        {
            if (closing || IsDisposed) return; var operation = new CancellationTokenSource(); cancellation = operation; int version = contextVersion; erpArchive.Clear(); UpdateState(); stpArchiveProgress.Style = ProgressBarStyle.Marquee;
            try { await work(operation.Token,version); } catch (OperationCanceledException) { if (Current(version)) Log("Operation cancelled. Any partial extraction outputs were restored."); } catch (Exception error) { if (!closing && !IsDisposed) { erpArchive.SetError(txtArchiveFile,error.Message); Log(error.Message); } }
            finally { if (cancellation == operation) cancellation = null; operation.Dispose(); if (!closing && !IsDisposed) { stpArchiveProgress.Style = ProgressBarStyle.Blocks; UpdateState(); } }
        }
        private bool Current(int version) => !closing && !IsDisposed && version == contextVersion;
        private void Run(Action action) { try { action(); } catch (Exception error) { erpArchive.SetError(txtArchiveFile,error.Message); Log(error.Message); } }
        private void Log(string text) { if (IsDisposed || closing) return; rtbOutput.AppendText(text + Environment.NewLine); if (rtbOutput.TextLength > 200000) rtbOutput.Text = rtbOutput.Text.Substring(rtbOutput.TextLength-150000); stlStatus.Text = text.Split('\r','\n')[0]; stlStatus.ToolTipText = text; }
        public void SaveOutput(string path) { if (session == null) throw new InvalidOperationException("Bind an SDK session first."); session.EnsureWritableOutput(path); ResourceFileWriter.Write(path,new UTF8Encoding(false).GetBytes(rtbOutput.Text),true,true); }
    }
}
