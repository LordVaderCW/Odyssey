// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Odyssey.Classes.Global.Application;
using Odyssey.Classes.Systems.Documentation;
using Odyssey.Classes.Systems.Resources;
using OdysseyDesktop.Services;
namespace OdysseyDesktop.Forms.HelpMenu
{
    public partial class OdysseyDocumentationForm : IDesktopSessionForm
    {
        private DesktopSession session;
        private CancellationTokenSource cancellation;
        private List<DocumentationBookmark> bookmarks = new List<DocumentationBookmark>();
        private byte[] bookmarkOriginal;
        private readonly List<string> history = new List<string>();
        private int position = -1,printOffset;
        private string printText;
        private bool rendering,bookmarksAvailable;
        public DocumentationCatalog Catalog { get; private set; }
        public DocumentationTopic CurrentTopic { get; private set; }
        public string DocumentationRoot { get; set; }
        public bool IsBusy => cancellation != null;
        public Task CurrentOperation { get; private set; }
        public Action<string> Launch { get; set; } = path => Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
        public Func<string,string,string> RequestText { get; set; }
        public Func<string> RequestSavePath { get; set; }
        private string BookmarkPath => Path.Combine(Path.GetDirectoryName(session.SettingsPath),"documentation-bookmarks.xml");
        private void InitializeSdkForm()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            RequestText = (title,initial) => EditorDialogs.Prompt(this,title,initial); RequestSavePath = () => sfdDocumentationTopic.ShowDialog(this) == DialogResult.OK ? sfdDocumentationTopic.FileName : null;
            var openReference = new ToolStripMenuItem("Open local topic reference…"); openReference.Click += delegate { Run(() => { string reference = RequestText("Relative topic path (for example guides/getting-started.md)",rtbDocumentation.SelectedText); if (reference != null) NavigateReference(reference); }); }; cmsDocumentation.Items.Add(openReference);
            rtbDocumentation.Clear(); rtbDocumentation.ReadOnly = true; rtbDocumentation.DetectUrls = true; rtbDocumentation.LinkClicked += (sender,e) => Run(() => OpenWeb(e.LinkText));
            lblDescription.Text = "Browse actual local Markdown/text guides. Source markup is preserved; no guide content is executed.";
            cboDocumentationSource.Items.Clear(); cboDocumentationSource.Items.AddRange(new object[] { "Bundled guides","Source checkout guides","Custom guide folder" }); cboDocumentationSource.SelectedIndex = 0;
            cboDocumentationSource.SelectedIndexChanged += async delegate { if (rendering) return; string root = cboDocumentationSource.SelectedIndex == 0 ? Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Documentation") : cboDocumentationSource.SelectedIndex == 1 ? FindCheckoutDocumentation() : ChooseRoot(); if (root != null) { DocumentationRoot = root; await RefreshAsync(); } };
            Wire(() => NavigateHistory(-1),tsbBack); Wire(() => NavigateHistory(1),tsbForward); Wire(Home,tsbHome); tsbRefresh.Click += async delegate { await RefreshAsync(); };
            Wire(CopyTopic,tsbCopy,mnuDocumentationCopy); Wire(SaveTopicDialog,tsbSaveTopic,mnuDocumentationSave); Wire(() => AddBookmark(CurrentTopic),tsbBookmark,tsbAddBookmark,mnuDocumentationBookmark);
            Wire(OpenCurrentOnline,tsbOpenOnline,mnuDocumentationOpenOnline); Wire(FindInTopic,tsbFindInTopic,mnuDocumentationFind); Wire(() => rtbDocumentation.SelectAll(),mnuDocumentationSelectAll);
            Wire(PreviewPrint,tsbPrint,mnuDocumentationPrint); pdcDocumentation.BeginPrint += delegate { printOffset = 0; printText = CurrentTopic?.Text ?? ""; }; pdcDocumentation.PrintPage += PrintPage;
            btnSearch.Click += async delegate { await SearchAsync(); }; cboSearch.KeyDown += async (sender,e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; await SearchAsync(); } };
            txtIndexFilter.TextChanged += delegate { RenderIndex(); }; tvwContents.NodeMouseDoubleClick += (sender,e) => Run(() => Navigate((e.Node.Tag as DocumentationTopic)?.Id));
            Wire(() => Navigate((tvwContents.SelectedNode?.Tag as DocumentationTopic)?.Id),mnuContentsOpen); Wire(() => AddBookmark(tvwContents.SelectedNode?.Tag as DocumentationTopic),mnuContentsBookmark);
            Wire(() => tvwContents.SelectedNode?.Expand(),mnuContentsExpand); Wire(() => tvwContents.SelectedNode?.Collapse(),mnuContentsCollapse); Wire(() => Copy((tvwContents.SelectedNode?.Tag as DocumentationTopic)?.Id),mnuContentsCopyTopic);
            Wire(() => { var topic = tvwContents.SelectedNode?.Tag as DocumentationTopic; if (topic != null) { lblTopicInformation.Text = topic.Id+" | SHA256 "+topic.Sha256; Status(topic.Path+" | "+topic.Text.Length+" characters"); } },mnuContentsProperties);
            Wire(() => tvwContents.ExpandAll(),tsbExpandAll); Wire(() => tvwContents.CollapseAll(),tsbCollapseAll); Wire(SynchronizeContents,tsbSynchroniseContents);
            lvwIndex.DoubleClick += delegate { Run(() => Navigate((lvwIndex.SelectedItems.Cast<ListViewItem>().FirstOrDefault()?.Tag as DocumentationTopic)?.Id)); };
            lvwSearchResults.DoubleClick += delegate { Run(() => { var match = lvwSearchResults.SelectedItems.Cast<ListViewItem>().FirstOrDefault()?.Tag as DocumentationMatch; if (match != null) { Navigate(match.Topic.Id); if (match.Offset >= 0) { rtbDocumentation.Select(match.Offset,Math.Min(cboSearch.Text.Length,rtbDocumentation.TextLength-match.Offset)); rtbDocumentation.ScrollToCaret(); } } }); };
            lvwBookmarks.SelectedIndexChanged += delegate { UpdateState(); };
            Wire(OpenBookmark,mnuBookmarkOpen); lvwBookmarks.DoubleClick += delegate { Run(OpenBookmark); }; Wire(RemoveBookmark,tsbRemoveBookmark,mnuBookmarkRemove); Wire(RenameBookmark,mnuBookmarkRename); Wire(() => Copy(SelectedBookmark()?.TopicId),mnuBookmarkCopyTopic); Wire(() => { if (Catalog == null) return; SaveBookmarks(bookmarks.Where(b => !SameRoot(b.Root,Catalog.Root)).ToList()); },tsbClearBookmarks);
            cboZoom.SelectedIndex = 2; cboZoom.SelectedIndexChanged += delegate { rtbDocumentation.ZoomFactor = Int32.Parse(Convert.ToString(cboZoom.SelectedItem).TrimEnd('%'))/100f; };
            btnPreviousTopic.Click += delegate { Run(() => Adjacent(-1)); }; btnNextTopic.Click += delegate { Run(() => Adjacent(1)); }; btnCancelOperation.Click += delegate { cancellation?.Cancel(); }; btnClose.Click += delegate { Close(); };
            btnDocumentationFolder.Click += async delegate { string root = ChooseRoot(); if (root != null) { DocumentationRoot = root; rendering = true; cboDocumentationSource.SelectedIndex = 2; rendering = false; await RefreshAsync(); } };
            btnDocumentationFolder.Text = "Choose Guide Folder"; btnCheckForUpdates.Text = "View Releases"; btnCheckForUpdates.Click += delegate { Run(() => OpenWeb(SdkProjectInfo.ReleasesUrl)); }; btnReportIssue.Click += delegate { Run(() => OpenWeb(SdkProjectInfo.IssuesUrl)); };
            ttpDocumentation.SetToolTip(btnCheckForUpdates,"Opens published releases in your browser. No version check or download runs automatically.");
            Shown += async delegate { if (Catalog == null && !IsBusy) await RefreshAsync(); }; FormClosing += delegate { cancellation?.Cancel(); }; Disposed += delegate { cancellation?.Cancel(); };
            UpdateState();
        }
        public void BindSession(DesktopSession value) { session = value ?? throw new ArgumentNullException(nameof(value)); Run(LoadBookmarks); if (String.IsNullOrWhiteSpace(DocumentationRoot)) DocumentationRoot = Directory.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Documentation")) ? Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Documentation") : FindCheckoutDocumentation(); UpdateState(); }
        private static string FindCheckoutDocumentation() { for (string root = AppDomain.CurrentDomain.BaseDirectory; !String.IsNullOrEmpty(root); root = Path.GetDirectoryName(root.TrimEnd('\\','/'))) if (File.Exists(Path.Combine(root,"Odyssey.sln")) && Directory.Exists(Path.Combine(root,"Documentation"))) return Path.Combine(root,"Documentation"); return Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Documentation"); }
        private string ChooseRoot() { if (Directory.Exists(DocumentationRoot)) fbdDocumentationFolder.SelectedPath = DocumentationRoot; return fbdDocumentationFolder.ShowDialog(this) == DialogResult.OK ? fbdDocumentationFolder.SelectedPath : null; }
        private void Wire(Action action,params ToolStripItem[] items) { foreach (var item in items) item.Click += delegate { Run(action); }; }
        public Task RefreshAsync() { if (IsBusy) return CurrentOperation ?? Task.FromResult(0); CurrentOperation = RefreshCore(); return CurrentOperation; }
        private async Task RefreshCore()
        {
            var operation = new CancellationTokenSource(); cancellation = operation; UpdateState();
            try { string root = DocumentationRoot; if (String.IsNullOrWhiteSpace(root)) throw new DirectoryNotFoundException("Choose a local documentation folder."); var loaded = await Task.Run(() => DocumentationCatalog.Load(root,operation.Token)); operation.Token.ThrowIfCancellationRequested(); if (IsDisposed) return; string id = CurrentTopic?.Id; Catalog = loaded; DocumentationRoot = loaded.Root; history.Clear(); position = -1; CurrentTopic = null; rtbDocumentation.Clear(); lblTopicPath.Text = "No topic"; lblTopicInformation.Text = "No topic loaded"; lvwSearchResults.Items.Clear(); lblSearchResults.Text = "Matching topics: 0"; rendering = true; cboDocumentationSource.SelectedIndex = SameRoot(loaded.Root,Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Documentation")) ? 0 : SameRoot(loaded.Root,FindCheckoutDocumentation()) ? 1 : 2; rendering = false; RenderContents(); RenderIndex(); Run(LoadBookmarks); RenderBookmarks(); Navigate(loaded.Find(id)?.Id ?? loaded.Find("index.md")?.Id ?? loaded.Topics.FirstOrDefault()?.Id); stlTopicCount.Text = "Topics: "+loaded.Topics.Count; stlDocumentationVersion.Text = "Snapshot: "+loaded.CapturedUtc.ToLocalTime().ToString("g"); Status(!bookmarksAvailable ? "Guides loaded; bookmark XML could not be read. Repair it and Refresh before changing bookmarks." : loaded.Problems.Count == 0 ? "Loaded local guides. Refresh reads current files." : String.Join(" | ",loaded.Problems.Take(5))+(loaded.Problems.Count > 5 ? " | More skipped paths: "+(loaded.Problems.Count-5) : "")); }
            catch (OperationCanceledException) { Status("Cancelled; previous documentation snapshot retained."); } catch (Exception e) { Status(e.Message); }
            finally { if (cancellation == operation) cancellation = null; operation.Dispose(); if (!IsDisposed) UpdateState(); }
        }
        public Task SearchAsync() { if (IsBusy) return CurrentOperation ?? Task.FromResult(0); CurrentOperation = SearchCore(); return CurrentOperation; }
        private async Task SearchCore()
        {
            if (Catalog == null) { Status("Load local guides first."); return; } var operation = new CancellationTokenSource(); cancellation = operation; UpdateState();
            try { string query = cboSearch.Text; bool matchCase = chkMatchCase.Checked,whole = chkWholeWords.Checked,titles = chkSearchTitlesOnly.Checked; var snapshot = Catalog; var results = await Task.Run(() => snapshot.Search(query,matchCase,whole,titles,operation.Token)); operation.Token.ThrowIfCancellationRequested(); if (IsDisposed) return; lvwSearchResults.Items.Clear(); foreach (var result in results) lvwSearchResults.Items.Add(new ListViewItem(new[] { result.Topic.Title,result.Topic.Category,result.Matches+" match(es)" }) { Tag = result }); lblSearchResults.Text = "Matching topics: "+results.Count+(results.Count == 200 ? " (limit reached)" : ""); tabNavigation.SelectedTab = tpgSearch; if (!cboSearch.Items.Contains(query)) { cboSearch.Items.Insert(0,query); if (cboSearch.Items.Count > 20) cboSearch.Items.RemoveAt(20); } Status("Search uses the captured local guide snapshot."); }
            catch (OperationCanceledException) { Status("Search cancelled; previous results retained."); } catch (Exception e) { Status(e.Message); }
            finally { if (cancellation == operation) cancellation = null; operation.Dispose(); if (!IsDisposed) UpdateState(); }
        }
        public void Navigate(string id)
        {
            var topic = Catalog?.Find(id); if (topic == null) return; if (position >= 0 && history[position] == id) { ShowTopic(topic); return; } if (position+1 < history.Count) history.RemoveRange(position+1,history.Count-position-1); history.Add(id); if (history.Count > 100) history.RemoveAt(0); position = history.Count-1; ShowTopic(topic);
        }
        public void NavigateReference(string reference) { var topic = Catalog?.Resolve(CurrentTopic,reference); if (topic == null) throw new FileNotFoundException("This local reference is not in the loaded guide collection."); Navigate(topic.Id); }
        private void ShowTopic(DocumentationTopic topic) { CurrentTopic = topic; rtbDocumentation.Text = topic.Text; rtbDocumentation.SelectionStart = 0; lblTopicPath.Text = topic.Id; lblTopicInformation.Text = topic.Title+" | "+topic.Text.Length+" characters | UTF-8 source"; SynchronizeContents(); UpdateState(); }
        private void Home() { Navigate(Catalog?.Find("index.md")?.Id ?? Catalog?.Topics.FirstOrDefault()?.Id); }
        private void NavigateHistory(int offset) { int next = position+offset; if (next < 0 || next >= history.Count) return; position = next; ShowTopic(Catalog.Find(history[position])); }
        private void Adjacent(int offset) { if (Catalog == null || CurrentTopic == null) return; int index = Catalog.Topics.IndexOf(CurrentTopic)+offset; if (index >= 0 && index < Catalog.Topics.Count) Navigate(Catalog.Topics[index].Id); }
        private void RenderContents() { tvwContents.Nodes.Clear(); if (Catalog == null) return; foreach (var group in Catalog.Topics.GroupBy(t => t.Category)) { var parent = tvwContents.Nodes.Add(group.Key.Length == 0 ? "Documentation" : group.Key); foreach (var topic in group) parent.Nodes.Add(new TreeNode(topic.Title) { Tag = topic,ToolTipText = topic.Id }); } tvwContents.ExpandAll(); }
        private void RenderIndex() { lvwIndex.Items.Clear(); if (Catalog == null) return; foreach (var topic in Catalog.Topics.Where(t => t.Title.IndexOf(txtIndexFilter.Text,StringComparison.OrdinalIgnoreCase) >= 0 || t.Id.IndexOf(txtIndexFilter.Text,StringComparison.OrdinalIgnoreCase) >= 0)) lvwIndex.Items.Add(new ListViewItem(new[] { topic.Title,topic.Id }) { Tag = topic }); }
        private void SynchronizeContents() { if (CurrentTopic == null) return; foreach (TreeNode root in tvwContents.Nodes) foreach (TreeNode node in root.Nodes) if (ReferenceEquals(node.Tag,CurrentTopic)) { tvwContents.SelectedNode = node; node.EnsureVisible(); return; } }
        private void FindInTopic() { if (CurrentTopic == null) return; string query = RequestText("Find literal text in this topic",cboSearch.Text); if (String.IsNullOrEmpty(query)) return; int start = rtbDocumentation.SelectionStart+rtbDocumentation.SelectionLength; int found = rtbDocumentation.Text.IndexOf(query,start,StringComparison.OrdinalIgnoreCase); if (found < 0) found = rtbDocumentation.Text.IndexOf(query,StringComparison.OrdinalIgnoreCase); if (found < 0) { Status("Text not found in this topic."); return; } rtbDocumentation.Select(found,query.Length); rtbDocumentation.ScrollToCaret(); rtbDocumentation.Focus(); }
        private static void Copy(string text) { if (!String.IsNullOrEmpty(text)) Clipboard.SetText(text); }
        private void CopyTopic() { Copy(rtbDocumentation.SelectionLength > 0 ? rtbDocumentation.SelectedText : CurrentTopic?.Text); }
        private void SaveTopicDialog() { if (CurrentTopic == null) return; string path = RequestSavePath(); if (path != null) SaveTopic(path); }
        public void SaveTopic(string path)
        {
            if (CurrentTopic == null || session == null) throw new InvalidOperationException("Load a topic in an SDK session first."); string full = Path.GetFullPath(path); if (Catalog.Topics.Any(t => full.Equals(t.Path,StringComparison.OrdinalIgnoreCase)) || full.Equals(BookmarkPath,StringComparison.OrdinalIgnoreCase) || full.Equals(session.SettingsPath,StringComparison.OrdinalIgnoreCase)) throw new IOException("Choose an export outside the loaded topics and host settings."); string extension = Path.GetExtension(full).ToLowerInvariant(); if (!new[] { ".txt",".md",".rtf" }.Contains(extension)) throw new ArgumentException("Export as .txt, .md or .rtf."); session.EnsureWritableOutput(full); ResourceFileWriter.Write(full,new UTF8Encoding(false).GetBytes(extension == ".rtf" ? rtbDocumentation.Rtf : CurrentTopic.Text),true,true); Status("Saved topic copy: "+full);
        }
        private void LoadBookmarks() { bookmarksAvailable = false; if (session == null) return; if (File.Exists(BookmarkPath) && new FileInfo(BookmarkPath).Length > 1048576) throw new InvalidDataException("Bookmark file exceeds 1 MiB."); bookmarkOriginal = File.Exists(BookmarkPath) ? File.ReadAllBytes(BookmarkPath) : null; bookmarks = DocumentationBookmarks.Load(BookmarkPath); bookmarksAvailable = true; }
        private static bool SameRoot(string a,string b) => String.Equals(a?.TrimEnd('\\','/'),b?.TrimEnd('\\','/'),StringComparison.OrdinalIgnoreCase);
        private void SaveBookmarks(List<DocumentationBookmark> changed) { if (session == null) return; if (!bookmarksAvailable) throw new InvalidDataException("Repair the bookmark XML and Refresh before changing bookmarks."); DocumentationBookmarks.Save(BookmarkPath,changed,bookmarkOriginal,session.EnsureWritableOutput); LoadBookmarks(); RenderBookmarks(); }
        public void AddBookmark(DocumentationTopic topic) { if (Catalog == null || topic == null) return; if (!Catalog.Topics.Contains(topic)) throw new ArgumentException("Select a topic from the current catalogue."); if (bookmarks.Any(b => SameRoot(b.Root,Catalog.Root) && b.TopicId.Equals(topic.Id,StringComparison.OrdinalIgnoreCase))) { Status("This topic is already bookmarked."); return; } var changed = bookmarks.ToList(); changed.Add(new DocumentationBookmark { Root = Catalog.Root,TopicId = topic.Id,Name = topic.Title }); SaveBookmarks(changed); }
        private DocumentationBookmark SelectedBookmark() => lvwBookmarks.SelectedItems.Cast<ListViewItem>().FirstOrDefault()?.Tag as DocumentationBookmark;
        private void OpenBookmark() { var item = SelectedBookmark(); if (item == null) return; if (Catalog?.Find(item.TopicId) == null) { Status("The bookmarked topic is missing from this snapshot."); return; } Navigate(item.TopicId); }
        private void RemoveBookmark() { var item = SelectedBookmark(); if (item != null) SaveBookmarks(bookmarks.Where(b => !ReferenceEquals(b,item)).ToList()); }
        private void RenameBookmark() { var item = SelectedBookmark(); if (item == null) return; string name = RequestText("Bookmark name",item.Name); if (name == null) return; var changed = bookmarks.Select(b => new DocumentationBookmark { Root = b.Root,TopicId = b.TopicId,Name = ReferenceEquals(b,item) ? name : b.Name }).ToList(); SaveBookmarks(changed); }
        private void RenderBookmarks() { lvwBookmarks.Items.Clear(); if (Catalog == null) return; foreach (var item in bookmarks.Where(b => SameRoot(b.Root,Catalog.Root))) lvwBookmarks.Items.Add(new ListViewItem(new[] { item.Name,Catalog.Find(item.TopicId)?.Category ?? "Missing topic" }) { Tag = item }); UpdateState(); }
        private void OpenCurrentOnline() { if (CurrentTopic == null) return; OpenWeb(SdkProjectInfo.DocumentationUrl(CurrentTopic.Id)); Status("Opened the corresponding repository path; custom local guides may not exist online."); }
        private void OpenWeb(string text) { Uri uri; if (!Uri.TryCreate(text,UriKind.Absolute,out uri) || (uri.Scheme != "https" && uri.Scheme != "http")) throw new ArgumentException("Only HTTP(S) links can be opened from documentation."); Launch(uri.AbsoluteUri); }
        private void PreviewPrint() { if (CurrentTopic == null) return; pvdDocumentation.ShowDialog(this); }
        private void PrintPage(object sender,PrintPageEventArgs e)
        {
            string remaining = (printText ?? CurrentTopic?.Text ?? "").Substring(printOffset); using (var font = new Font("Consolas",9)) using (var format = new StringFormat(StringFormat.GenericTypographic)) { int fitted,lines; e.Graphics.MeasureString(remaining,font,e.MarginBounds.Size,format,out fitted,out lines); if (fitted <= 0 && remaining.Length > 0) throw new InvalidOperationException("Printer margins leave no room for text."); e.Graphics.DrawString(remaining.Substring(0,fitted),font,Brushes.Black,e.MarginBounds,format); printOffset += fitted; e.HasMorePages = fitted < remaining.Length; }
        }
        private void UpdateState() { if (IsDisposed) return; bool idle = !IsBusy,topic = CurrentTopic != null; tsbRefresh.Enabled = btnSearch.Enabled = cboDocumentationSource.Enabled = btnDocumentationFolder.Enabled = idle; btnCancelOperation.Enabled = IsBusy; stpDocumentationProgress.Visible = IsBusy; stpDocumentationProgress.Style = ProgressBarStyle.Marquee; tsbRemoveBookmark.Enabled = mnuBookmarkRemove.Enabled = mnuBookmarkRename.Enabled = mnuBookmarkOpen.Enabled = mnuBookmarkCopyTopic.Enabled = idle && SelectedBookmark() != null; tsbClearBookmarks.Enabled = idle && bookmarksAvailable && lvwBookmarks.Items.Count > 0; tsbBack.Enabled = idle && position > 0; tsbForward.Enabled = idle && position+1 < history.Count; foreach (var item in new ToolStripItem[] { tsbCopy,tsbSaveTopic,tsbBookmark,tsbOpenOnline,tsbFindInTopic,tsbPrint,tsbAddBookmark }) item.Enabled = idle && topic; btnPreviousTopic.Enabled = idle && topic && Catalog.Topics.IndexOf(CurrentTopic) > 0; btnNextTopic.Enabled = idle && topic && Catalog.Topics.IndexOf(CurrentTopic)+1 < Catalog.Topics.Count; }
        private void Status(string text) { if (!IsDisposed) { stlStatus.Text = text; stlStatus.ToolTipText = text; } }
        private void Run(Action action) { try { action(); } catch (Exception e) { Status(e.Message); } }
    }
}
