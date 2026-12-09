// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using OdysseyDesktop.Services;

namespace OdysseyDesktop.Forms.FileMenu
{
    public partial class OdysseySaveAsDialogue : IDesktopSessionForm
    {
        private DesktopSession session;
        private SaveDocumentRequest document;
        private bool rendering;
        public Func<string, bool> ConfirmOverwrite { get; set; }
        public Func<string, string, string> RequestText { get; set; }
        public string SavedPath { get; private set; }
        public string BackupPath { get; private set; }
        public string LastError { get; private set; }
        private void InitializeSdkForm()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            ConfirmOverwrite = path => MessageBox.Show(this, "Replace the existing file?\r\n" + path, "Save As", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
            RequestText = (title, value) => EditorDialogs.Prompt(this, title, value);
            tvwSaveDestinations.Nodes.Clear(); cboSaveAsType.Items.Clear();
            tvwSaveDestinations.ShowNodeToolTips = true;
            btnSaveAs.Click += delegate { Run(() => SaveSelected()); };
            btnBrowseLocation.Click += delegate { fbdSaveLocation.SelectedPath = txtSaveLocation.Text; if (fbdSaveLocation.ShowDialog(this) == DialogResult.OK) Run(() => Navigate(fbdSaveLocation.SelectedPath)); };
            txtSaveLocation.KeyDown += delegate(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; Run(() => Navigate(txtSaveLocation.Text)); } };
            txtSaveLocation.Leave += delegate { if (!rendering && txtSaveLocation.Text.Length > 0) Run(() => Navigate(txtSaveLocation.Text)); };
            tvwSaveDestinations.AfterSelect += delegate(object sender, TreeViewEventArgs e) { if (!rendering && e.Node.Tag is string) Run(() => Navigate((string)e.Node.Tag)); };
            tvwSaveDestinations.BeforeExpand += delegate(object sender, TreeViewCancelEventArgs e) { Run(() => ExpandDirectory(e.Node)); };
            tsbNavigateUp.Click += delegate { Run(() => { var parent = Directory.GetParent(Path.GetFullPath(txtSaveLocation.Text)); if (parent != null) Navigate(parent.FullName); }); };
            tsbRefresh.Click += delegate { Run(() => Navigate(txtSaveLocation.Text)); };
            mnuDestinationRefresh.Click += delegate { Run(() => Navigate(txtSaveLocation.Text)); };
            tsbNewFolder.Click += delegate { Run(NewFolder); }; mnuDestinationNewFolder.Click += delegate { Run(NewFolder); };
            mnuDestinationSelect.Click += delegate { Run(SelectDestination); };
            lvwDestinationContents.DoubleClick += delegate { Run(SelectDestination); };
            lvwDestinationContents.SelectedIndexChanged += delegate { if (!rendering && lvwDestinationContents.SelectedItems.Count == 1) { string path = (string)lvwDestinationContents.SelectedItems[0].Tag; if (File.Exists(path)) txtFileName.Text = Path.GetFileName(path); } };
            lvwDestinationContents.KeyDown += delegate(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; Run(SelectDestination); } };
            lvwDestinationContents.MouseDown += delegate(object sender, MouseEventArgs e) { if (e.Button == MouseButtons.Right) { var hit = lvwDestinationContents.HitTest(e.Location); if (hit.Item != null) { lvwDestinationContents.SelectedItems.Clear(); hit.Item.Selected = true; } } };
            mnuDestinationCopyPath.Click += delegate { Run(() => Clipboard.SetText(SelectedPath())); };
            mnuDestinationOpenLocation.Click += delegate { Run(() => { string path = SelectedPath(); Process.Start(new ProcessStartInfo(Directory.Exists(path) ? path : Path.GetDirectoryName(path)) { UseShellExecute = true }); }); };
            mnuDestinationProperties.Click += delegate { Run(() => { string path = SelectedPath(); var info = File.Exists(path) ? (FileSystemInfo)new FileInfo(path) : new DirectoryInfo(path); MessageBox.Show(this, info.FullName + "\r\nModified: " + info.LastWriteTime + "\r\nAttributes: " + info.Attributes + (info is FileInfo ? "\r\nSize: " + ((FileInfo)info).Length + " bytes" : ""), "Destination properties"); }); };
            cboSaveAsType.SelectedIndexChanged += delegate { if (!rendering && cboSaveAsType.SelectedItem is DocumentSaveFormat) txtFileName.Text = Path.ChangeExtension(txtFileName.Text, ((DocumentSaveFormat)cboSaveAsType.SelectedItem).Extension); };
            LastError = ""; UpdateState();
        }
        public void BindSession(DesktopSession value) { session = value ?? throw new ArgumentNullException("value"); LoadLocations(); UpdateState(); }
        public void Configure(SaveDocumentRequest request)
        {
            if (request == null || request.Serialize == null || request.Write == null || request.Formats == null || request.Formats.Count == 0) throw new ArgumentException("A document with supported save formats is required.", "request");
            document = request; rendering = true;
            try
            {
                cboSaveAsType.Items.Clear(); foreach (var format in request.Formats) cboSaveAsType.Items.Add(format);
                cboSaveAsType.SelectedItem = request.Formats.FirstOrDefault(f => f.Id == request.CurrentFormat) ?? request.Formats[0];
                txtFileName.Text = Path.ChangeExtension(Path.GetFileName(request.Name), ((DocumentSaveFormat)cboSaveAsType.SelectedItem).Extension);
                lblCurrentDocument.Text = lblDocumentNameValue.Text = request.Name; lblResourceTypeValue.Text = ((DocumentSaveFormat)cboSaveAsType.SelectedItem).Name;
                lblTargetGameValue.Text = request.GameIndex < 0 ? "Unspecified" : request.GameIndex == 0 ? "K1" : "K2"; txtOriginalSource.Text = request.SourcePath ?? "";
                lblDocumentStatusValue.Text = request.ReadOnly ? "Read-only source" : request.Modified ? "Unsaved changes" : "Unmodified";
            }
            finally { rendering = false; }
            string directory = !String.IsNullOrEmpty(request.SourcePath) ? Path.GetDirectoryName(request.SourcePath) : session == null ? Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) : session.App.Context.Mods.RootDirectory;
            if (session != null && session.Project != null) directory = ProjectDirectory();
            Navigate(directory); LoadLocations(); UpdateState();
        }
        private string ProjectDirectory()
        {
            var project = session.Project;
            return String.IsNullOrWhiteSpace(project.Project.ModManifestPath) ? project.ProjectDirectory : Path.GetDirectoryName(Path.GetFullPath(Path.Combine(project.ProjectDirectory, project.Project.ModManifestPath)));
        }
        private void LoadLocations()
        {
            rendering = true; try
            {
                tvwSaveDestinations.Nodes.Clear();
                if (session != null) { AddLocation("Game workspace", session.App.Context.Mods.RootDirectory); if (session.Project != null) AddLocation("Active mod project", ProjectDirectory()); }
                if (document != null && !String.IsNullOrEmpty(document.SourcePath)) AddLocation("Original directory", Path.GetDirectoryName(document.SourcePath));
                AddLocation("Documents", Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments));
                foreach (var drive in DriveInfo.GetDrives()) AddLocation(drive.Name, drive.Name);
                var selected = tvwSaveDestinations.Nodes.Cast<TreeNode>().FirstOrDefault(n => String.Equals(n.Tag as string, txtSaveLocation.Text, StringComparison.OrdinalIgnoreCase));
                if (selected == null && txtSaveLocation.Text.Length > 0) { AddLocation("Current location", txtSaveLocation.Text); selected = tvwSaveDestinations.Nodes[tvwSaveDestinations.Nodes.Count - 1]; }
                tvwSaveDestinations.SelectedNode = selected;
            }
            finally { rendering = false; }
        }
        private void AddLocation(string name, string path)
        { if (String.IsNullOrWhiteSpace(path)) return; var node = new TreeNode(name) { Tag = path, ToolTipText = path }; node.Nodes.Add("Expand to browse"); tvwSaveDestinations.Nodes.Add(node); }
        private void ExpandDirectory(TreeNode node)
        {
            if (!(node.Tag is string) || node.Nodes.Count != 1 || node.Nodes[0].Tag != null) return;
            string[] children = Directory.GetDirectories((string)node.Tag); node.Nodes.Clear();
            foreach (string path in children.OrderBy(p => p, StringComparer.OrdinalIgnoreCase))
            { if ((File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0) continue; var child = new TreeNode(Path.GetFileName(path)) { Tag = path, ToolTipText = path }; child.Nodes.Add("Expand to browse"); node.Nodes.Add(child); }
        }
        public void Navigate(string path)
        {
            string full = Path.GetFullPath(path); var items = Directory.Exists(full) ? Directory.GetFileSystemEntries(full) : new string[0];
            rendering = true; lvwDestinationContents.BeginUpdate();
            try
            {
                txtSaveLocation.Text = full; lvwDestinationContents.Items.Clear();
                if (tvwSaveDestinations.SelectedNode == null || !String.Equals(tvwSaveDestinations.SelectedNode.Tag as string, full, StringComparison.OrdinalIgnoreCase))
                {
                    var selected = tvwSaveDestinations.Nodes.Cast<TreeNode>().FirstOrDefault(n => String.Equals(n.Tag as string, full, StringComparison.OrdinalIgnoreCase));
                    if (selected == null) { selected = tvwSaveDestinations.Nodes.Cast<TreeNode>().FirstOrDefault(n => n.Name == "CurrentDestination"); if (selected == null) { selected = new TreeNode("Current location") { Name = "CurrentDestination" }; tvwSaveDestinations.Nodes.Add(selected); } selected.Tag = full; selected.ToolTipText = full; selected.Nodes.Clear(); selected.Nodes.Add("Expand to browse"); }
                    tvwSaveDestinations.SelectedNode = selected;
                }
                foreach (string item in items.OrderBy(p => Directory.Exists(p) ? 0 : 1).ThenBy(p => p, StringComparer.OrdinalIgnoreCase))
                { bool folder = Directory.Exists(item); var info = folder ? (FileSystemInfo)new DirectoryInfo(item) : new FileInfo(item); lvwDestinationContents.Items.Add(new ListViewItem(new[] { info.Name, folder ? "Folder" : Path.GetExtension(item), folder ? "" : ((FileInfo)info).Length + " bytes", info.LastWriteTime.ToString("g") }) { Tag = item }); }
                lblDestinationContents.Text = Directory.Exists(full) ? "Destination Contents" : "Folder will be created when saving";
            }
            finally { lvwDestinationContents.EndUpdate(); rendering = false; }
        }
        private string SelectedPath() { return lvwDestinationContents.SelectedItems.Count == 1 ? (string)lvwDestinationContents.SelectedItems[0].Tag : Path.GetFullPath(txtSaveLocation.Text); }
        private void SelectDestination() { string path = SelectedPath(); if (Directory.Exists(path)) Navigate(path); else txtFileName.Text = Path.GetFileName(path); }
        private static string SimpleName(string name)
        { if (String.IsNullOrWhiteSpace(name) || name != name.Trim() || name.EndsWith(".") || Path.GetFileName(name) != name || name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || name == "." || name == "..") throw new ArgumentException("Enter a filename or folder name without a path or invalid characters."); return name; }
        private void NewFolder()
        { string name = RequestText("New folder name", "New Folder"); if (name == null) return; string path = Path.Combine(Path.GetFullPath(txtSaveLocation.Text), SimpleName(name)); session.EnsureWritableOutput(path); if (Directory.Exists(path) || File.Exists(path)) throw new IOException("That name already exists."); Directory.CreateDirectory(path); Navigate(path); }
        public bool SaveSelected()
        {
            if (session == null || document == null) throw new InvalidOperationException("Connect a document and SDK session before saving.");
            var format = cboSaveAsType.SelectedItem as DocumentSaveFormat; if (format == null) throw new InvalidOperationException("Select an output format.");
            string name = SimpleName(txtFileName.Text); if (Path.GetExtension(name).Length == 0) name += format.Extension;
            if (!Path.GetExtension(name).Equals(format.Extension, StringComparison.OrdinalIgnoreCase)) throw new ArgumentException("The selected format uses " + format.Extension + ". Change the filename or choose a matching format.");
            string path = Path.GetFullPath(Path.Combine(Path.GetFullPath(txtSaveLocation.Text), name)); session.EnsureWritableOutput(path);
            for (var parent = new DirectoryInfo(Path.GetDirectoryName(path)); parent != null; parent = parent.Parent)
                if (parent.Exists && (parent.Attributes & FileAttributes.ReparsePoint) != 0) throw new IOException("Choose a save location without directory links.");
            bool sameSource = !String.IsNullOrEmpty(document.SourcePath) && path.Equals(Path.GetFullPath(document.SourcePath), StringComparison.OrdinalIgnoreCase);
            if (sameSource && document.ReadOnly) throw new IOException("Choose a different destination for the read-only source.");
            if (sameSource && !chkOpenSavedCopy.Checked) throw new IOException("Choose a separate destination when keeping the current document open.");
            var registration = chkAddToProject.Checked ? ProjectAssetRegistration.Prepare(session, path, document.GameIndex) : null;
            document.Serialize(format.Id); // Validate conversion before overwrite prompts, backups or any file changes.
            var additional = document.AdditionalFiles == null ? new System.Collections.Generic.Dictionary<string, byte[]>() : document.AdditionalFiles(name, format.Id);
            var siblingPaths = additional.Keys.Select(sibling => { if (Path.GetFileName(sibling) != sibling) throw new IOException("Companion resources must use flat filenames."); string target = Path.Combine(Path.GetDirectoryName(path), sibling); session.EnsureWritableOutput(target); if (chkAddToProject.Checked) ProjectAssetRegistration.Prepare(session, target, document.GameIndex); return target; }).ToArray();
            bool exists = false; foreach (string target in new[] { path }.Concat(siblingPaths)) if (File.Exists(target)) { exists = true; if (!ConfirmOverwrite(target)) return false; }
            BackupPath = document.Write(path, format.Id, chkOpenSavedCopy.Checked, exists, chkCreateBackup.Checked); SavedPath = path;
            try { if (registration != null) { registration.Commit(); foreach (string target in siblingPaths) ProjectAssetRegistration.Prepare(session, target, document.GameIndex).Commit(); } }
            catch (Exception error) { throw new IOException("The resource was saved to " + path + ", but its project inventory could not be updated: " + error.Message, error); }
            DialogResult = DialogResult.OK; Close(); return true;
        }
        private void Run(Action action)
        { try { LastError = ""; erpSaveValidation.SetError(btnSaveAs, ""); action(); } catch (Exception error) { LastError = error.Message; erpSaveValidation.SetError(btnSaveAs, error.Message); lblDocumentStatusValue.Text = error.Message; ttpSave.SetToolTip(lblDocumentStatusValue, error.Message); } }
        private void UpdateState()
        {
            btnSaveAs.Enabled = session != null && document != null;
            chkAddToProject.Enabled = session != null && session.Project != null && !session.Project.IsReadOnly && !String.IsNullOrWhiteSpace(session.Project.Project.ModManifestPath);
            if (!chkAddToProject.Enabled) chkAddToProject.Checked = false;
            ttpSave.SetToolTip(chkAddToProject, chkAddToProject.Enabled ? "Register the saved asset in the active mod's XML inventory. Save inside that mod directory." : "Open a writable project linked to a mod.xml manifest to register assets.");
        }
    }
}
