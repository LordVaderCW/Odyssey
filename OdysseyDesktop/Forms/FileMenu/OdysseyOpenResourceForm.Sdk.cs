// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using OdysseyDesktop.Services;

namespace OdysseyDesktop.Forms.FileMenu
{
    public partial class OdysseyOpenResourceForm : IDesktopSessionForm
    {
        private DesktopSession session;
        private bool rendering, busy;
        private CancellationTokenSource cancellation;
        private List<BrowserResource> resources = new List<BrowserResource>();
        private BrowserResource[] visible = new BrowserResource[0];
        private string sourceFilter = "";
        public Func<ResourceOpenRequest, bool> OpenResource { get; set; }
        public Action<string, string> ShowPreview { get; set; }
        public string LastError { get; private set; }
        public int VisibleResourceCount { get { return visible.Length; } }
        public int GameIndex { get { return cboTargetGame.SelectedIndex - 1; } }
        private void InitializeSdkForm()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            tvwResourceSources.Nodes.Clear(); lvwResources.Items.Clear(); lvwResources.VirtualMode = true;
            tvwResourceSources.ShowNodeToolTips = true; lblSourceArchive.Text = "Source file / archive";
            lblResourceCount.AutoSize = false; lblResourceCount.Dock = DockStyle.Fill;
            lblSelectedCount.AutoSize = false; lblSelectedCount.Dock = DockStyle.Right; lblSelectedCount.Width = 85; lblSelectedCount.TextAlign = ContentAlignment.MiddleRight;
            lvwResources.RetrieveVirtualItem += delegate(object sender, RetrieveVirtualItemEventArgs e) {
                if (e.ItemIndex < 0 || e.ItemIndex >= visible.Length) { e.Item = new ListViewItem(""); return; }
                var item = visible[e.ItemIndex]; e.Item = new ListViewItem(new[] { item.Name, Path.GetExtension(item.Name), item.Size, item.Source }) { Tag = item };
            };
            lvwResources.SelectedIndexChanged += delegate { if (!rendering) { if (lvwResources.SelectedIndices.Count == 1) { rendering = true; txtResourceFile.Clear(); rendering = false; } ShowInformation(); } };
            lvwResources.DoubleClick += delegate { Try(() => OpenSelected(false, false)); };
            lvwResources.KeyDown += delegate(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; Try(() => OpenSelected(false, false)); } };
            lvwResources.MouseDown += delegate(object sender, MouseEventArgs e) { if (e.Button == MouseButtons.Right) { var hit = lvwResources.HitTest(e.Location); if (hit.Item != null) { lvwResources.SelectedIndices.Clear(); hit.Item.Selected = true; } } };
            cboTargetGame.SelectedIndexChanged += async delegate { if (!rendering) await RefreshResourcesAsync(); };
            cboResourceType.SelectedIndex = 0; cboResourceType.SelectedIndexChanged += delegate { if (!rendering) FilterResources(); };
            txtSearchResources.TextChanged += delegate { if (!rendering) FilterResources(); };
            tvwResourceSources.AfterSelect += delegate(object sender, TreeViewEventArgs e) { if (!rendering) { sourceFilter = e.Node.Tag as string ?? ""; FilterResources(); } };
            txtResourceFile.TextChanged += delegate { if (!rendering) { rendering = true; lvwResources.SelectedIndices.Clear(); rendering = false; ShowInformation(); } };
            txtResourceFile.KeyDown += delegate(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; Try(() => OpenSelected(false, false)); } };
            btnRefresh.Click += async delegate { await RefreshResourcesAsync(); };
            btnBrowseResource.Click += delegate { if (ofdResourceFile.ShowDialog(this) == DialogResult.OK) txtResourceFile.Text = ofdResourceFile.FileName; };
            btnOpenResource.Click += delegate { Try(() => OpenSelected(false, false)); };
            btnPreviewResource.Click += delegate { Try(PreviewSelected); };
            mnuResourceOpen.Click += delegate { Try(() => OpenSelected(false, false)); };
            mnuResourceOpenReadOnly.Click += delegate { Try(() => OpenSelected(true, false)); };
            mnuResourcePreview.Click += delegate { Try(PreviewSelected); };
            mnuResourceExtract.Click += delegate { Try(ExtractSelected); };
            mnuResourceCopyToProject.Click += delegate { Try(() => OpenSelected(false, true)); };
            mnuResourceCopyReference.Click += delegate { Try(() => Clipboard.SetText(Path.GetFileNameWithoutExtension(SelectedResource().Name))); };
            mnuResourceCopySource.Click += delegate { Try(() => Clipboard.SetText(SelectedResource().Location)); };
            mnuResourceProperties.Click += delegate { Try(() => { var item = SelectedResource(); ShowPreview("Resource properties", item.Name + "\r\n" + item.Size + "\r\n" + item.Source + "\r\n" + item.Location); }); };
            cmsResources.Opening += delegate { UpdateState(); };
            Shown += async delegate { await RefreshResourcesAsync(); };
            FormClosing += delegate { if (cancellation != null) cancellation.Cancel(); };
            Disposed += delegate { if (cancellation != null) cancellation.Cancel(); };
            ShowPreview = DisplayPreview;
            LastError = ""; UpdateState();
        }
        public void BindSession(DesktopSession value)
        { session = value ?? throw new ArgumentNullException("value"); rendering = true; cboTargetGame.SelectedIndex = session.GameIndex + 1; rendering = false; UpdateState(); }
        private void Try(Action action)
        { try { LastError = ""; erpResourceValidation.SetError(btnOpenResource, ""); action(); } catch (Exception error) { Report(error); } finally { if (!IsDisposed) UpdateState(); } }
        private void Report(Exception error)
        { LastError = error.Message; lblResourceCount.Text = error.Message; ttpResource.SetToolTip(lblResourceCount, error.Message); erpResourceValidation.SetError(btnOpenResource, error.Message); }
        public async Task RefreshResourcesAsync()
        {
            if (session == null || IsDisposed) return;
            if (cancellation != null) cancellation.Cancel();
            var current = new CancellationTokenSource(); cancellation = current; busy = true;
            resources.Clear(); visible = new BrowserResource[0]; lvwResources.VirtualListSize = 0; tvwResourceSources.Nodes.Clear(); sourceFilter = ""; UpdateState();
            int gameIndex = GameIndex;
            try
            {
                if (gameIndex < 0) { lblResourceCount.Text = "Select a game, or browse an external file."; return; }
                var game = session.App.GetGame(gameIndex); string workspace = session.App.Context.Mods.RootDirectory;
                lblResourceCount.Text = "Reading " + game.GameName + " resources...";
                var index = await Task.Run(() => ResourceBrowser.Load(game, workspace, current.Token));
                if (IsDisposed || current.IsCancellationRequested) return;
                resources = index.Resources; rendering = true;
                try { tvwResourceSources.Nodes.Add(new TreeNode("All sources (" + resources.Count + ")") { Tag = "" }); foreach (var group in resources.GroupBy(r => r.Source).OrderBy(g => g.Key)) tvwResourceSources.Nodes.Add(new TreeNode(group.Key + " (" + group.Count() + ")") { Tag = group.Key, ToolTipText = group.Key }); tvwResourceSources.SelectedNode = tvwResourceSources.Nodes[0]; }
                finally { rendering = false; }
                FilterResources();
                if (index.Problems.Count > 0) { LastError = String.Join(Environment.NewLine, index.Problems); erpResourceValidation.SetError(btnRefresh, LastError); }
                else { LastError = ""; erpResourceValidation.SetError(btnRefresh, ""); }
            }
            catch (OperationCanceledException) { }
            catch (Exception error) { if (!IsDisposed && !current.IsCancellationRequested) Report(error); }
            finally { if (ReferenceEquals(cancellation, current)) { cancellation = null; busy = false; if (!IsDisposed) UpdateState(); } current.Dispose(); }
        }
        private void FilterResources()
        {
            string search = txtSearchResources.Text.Trim(); int type = cboResourceType.SelectedIndex;
            string[] extensions = Regex.Matches(cboResourceType.Text, @"\*\.([a-zA-Z0-9]+)").Cast<Match>().Select(m => "." + m.Groups[1].Value.ToLowerInvariant()).ToArray();
            var matches = resources.Where(r => (sourceFilter.Length == 0 || r.Source == sourceFilter) &&
                (search.Length == 0 || r.Name.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 || r.Location.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0) &&
                (type == 0 ? ResourceDocuments.KindFor(r.Name) != ResourceDocumentKind.Unsupported : type == 1 || extensions.Contains(Path.GetExtension(r.Name).ToLowerInvariant()))).ToArray();
            rendering = true; try { lvwResources.SelectedIndices.Clear(); lvwResources.VirtualListSize = 0; visible = matches; lvwResources.VirtualListSize = matches.Length; lvwResources.Invalidate(); } finally { rendering = false; }
            lblResourceCount.Text = visible.Length + " resources shown / " + resources.Count + " indexed"; ShowInformation();
        }
        public BrowserResource SelectedResource()
        {
            if (txtResourceFile.Text.Trim().Length > 0) return BrowserResource.FromFile(txtResourceFile.Text.Trim());
            if (lvwResources.SelectedIndices.Count != 1) throw new InvalidOperationException("Select a resource or browse to a file first.");
            return visible[lvwResources.SelectedIndices[0]];
        }
        private void ShowInformation()
        {
            BrowserResource item = null; try { item = SelectedResource(); } catch (Exception error) { if (txtResourceFile.Text.Trim().Length > 0) erpResourceValidation.SetError(txtResourceFile, error.Message); }
            if (item != null) erpResourceValidation.SetError(txtResourceFile, "");
            lblSelectedResource.Text = item == null ? "No resource selected" : item.Name;
            lblResourceReferenceValue.Text = item == null ? "" : Path.GetFileNameWithoutExtension(item.Name);
            lblInformationTypeValue.Text = item == null ? "" : (item.Entry == null ? "External / loose file" : "Archive resource type " + item.Entry.ResourceType);
            lblFileExtensionValue.Text = item == null ? "" : Path.GetExtension(item.Name); lblResourceSizeValue.Text = item == null ? "" : item.Size;
            txtSourceArchive.Text = item == null ? "" : item.Location; lblResourceGameValue.Text = GameIndex < 0 ? "Unspecified" : GameIndex == 0 ? "K1" : "K2";
            lblSelectedCount.Text = item == null ? "0 selected" : "1 selected"; UpdateState();
        }
        private void UpdateState()
        {
            bool selected = txtResourceFile.Text.Trim().Length > 0 || lvwResources.SelectedIndices.Count == 1;
            bool project = session != null && session.Project != null && !session.Project.IsReadOnly;
            btnOpenResource.Enabled = mnuResourceOpen.Enabled = mnuResourceOpenReadOnly.Enabled = !busy && selected && OpenResource != null;
            btnPreviewResource.Enabled = mnuResourcePreview.Enabled = mnuResourceExtract.Enabled = mnuResourceProperties.Enabled = mnuResourceCopyReference.Enabled = mnuResourceCopySource.Enabled = !busy && selected;
            chkCopyToProject.Enabled = project; if (!project) chkCopyToProject.Checked = false;
            mnuResourceCopyToProject.Enabled = !busy && project && selected;
            btnRefresh.Enabled = !busy && session != null; UseWaitCursor = busy;
        }
        public bool OpenSelected(bool forceReadOnly, bool copyOnly)
        {
            if (session == null) throw new InvalidOperationException("Open this dialog from the desktop SDK session.");
            var resource = SelectedResource();
            if (!copyOnly && ResourceDocuments.KindFor(resource.Name) == ResourceDocumentKind.Unsupported)
                throw new NotSupportedException("An editor is not connected for " + Path.GetExtension(resource.Name) + " yet. Preview or extract the resource, or choose a supported resource type.");
            if (copyOnly || chkCopyToProject.Checked)
            {
                string copy = ResourceDocuments.CopyToProject(resource, session, GameIndex); resource = BrowserResource.FromFile(copy);
                lblResourceCount.Text = "Working copy: " + copy; txtResourceFile.Text = copy;
                if (copyOnly) return true;
            }
            if (OpenResource == null) throw new InvalidOperationException("No editor host is connected.");
            if (!OpenResource(new ResourceOpenRequest(resource, GameIndex, forceReadOnly || chkOpenReadOnly.Checked))) return false;
            DialogResult = DialogResult.OK; Close(); return true;
        }
        private void PreviewSelected() { var resource = SelectedResource(); ShowPreview("Preview - " + resource.Name, ResourceDocuments.Preview(resource, session, GameIndex)); }
        private void ExtractSelected()
        { var resource = SelectedResource(); sfdExtractResource.FileName = resource.Name; if (sfdExtractResource.ShowDialog(this) != DialogResult.OK) return; session.EnsureWritableOutput(sfdExtractResource.FileName); ResourceBrowser.Export(resource, session.App.Resources, sfdExtractResource.FileName, true); lblResourceCount.Text = "Extracted " + sfdExtractResource.FileName; }
        private void DisplayPreview(string title, string text)
        {
            using (var dialog = new Form { Text = title, StartPosition = FormStartPosition.CenterParent, Size = new Size(800, 560), MinimizeBox = false, MaximizeBox = true })
            using (var content = new TextBox { Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Both, WordWrap = false, Dock = DockStyle.Fill, Font = new Font(FontFamily.GenericMonospace, 9), Text = text })
            using (var close = new Button { Text = "Close", Dock = DockStyle.Bottom, Height = 30, DialogResult = DialogResult.Cancel })
            { dialog.Controls.Add(content); dialog.Controls.Add(close); dialog.CancelButton = close; dialog.ShowDialog(this); }
        }
    }
}
