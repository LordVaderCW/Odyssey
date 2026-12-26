// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Odyssey.Classes.Systems.ModuleSystem;
using OdysseyDesktop.Services;

namespace OdysseyDesktop.Forms.FileMenu
{
    public partial class OdysseyOpenProjectForm : IDesktopSessionForm
    {
        private DesktopSession session;
        private List<RecentProjectEntry> history = new List<RecentProjectEntry>();
        private void InitializeSdkForm()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            ofdProjectFile.DefaultExt = "odsk";
            ofdProjectFile.Filter = "Odyssey Desktop projects (*.odsk)|*.odsk|Earlier Odyssey projects|*.odproj;*.odyssey;*.xml|All files (*.*)|*.*";
            lblProjectVersion.Text = "Project resources";
            txtProjectFile.TextChanged += delegate { Preview(); };
            txtSearchProjects.TextChanged += delegate { RenderHistory(); };
            lvwRecentProjects.SelectedIndexChanged += delegate { if (SelectedRecent != null) txtProjectFile.Text = SelectedRecent.Path; UpdateRecentActions(); };
            lvwRecentProjects.DoubleClick += delegate { OpenProject(); };
            lvwRecentProjects.KeyDown += delegate(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; OpenProject(); } };
            btnBrowseProject.Click += delegate { if (ofdProjectFile.ShowDialog(this) == DialogResult.OK) txtProjectFile.Text = ofdProjectFile.FileName; };
            btnOpenProject.Click += delegate { OpenProject(); };
            btnRemoveRecent.Click += delegate { RemoveRecent(); }; mnuRecentRemove.Click += delegate { RemoveRecent(); };
            btnClearRecent.Click += delegate { HistoryAction(() => session.RecentProjects.Clear()); };
            mnuRecentOpen.Click += delegate { chkOpenReadOnly.Checked = false; OpenProject(); };
            mnuRecentOpenReadOnly.Click += delegate { chkOpenReadOnly.Checked = true; OpenProject(); };
            mnuRecentCopyPath.Click += delegate { HistoryAction(() => { if (SelectedRecent != null) Clipboard.SetText(SelectedRecent.Path); }); };
            mnuRecentOpenLocation.Click += delegate { HistoryAction(() => { if (SelectedRecent != null) Process.Start(new ProcessStartInfo(Path.GetDirectoryName(SelectedRecent.Path)) { UseShellExecute = true }); }); };
            cmsRecentProjects.Opening += delegate { UpdateRecentActions(); };
            Disposed += delegate { if (session != null) session.RecentProjects.Changed -= HistoryChanged; };
            Preview(); UpdateRecentActions();
        }
        public void BindSession(DesktopSession value)
        {
            if (session != null) session.RecentProjects.Changed -= HistoryChanged;
            session = value ?? throw new ArgumentNullException("value");
            session.RecentProjects.Changed += HistoryChanged;
            LoadHistory(); Preview();
        }
        private RecentProjectEntry SelectedRecent { get { return lvwRecentProjects.SelectedItems.Count == 1 ? lvwRecentProjects.SelectedItems[0].Tag as RecentProjectEntry : null; } }
        private void HistoryChanged(object sender, EventArgs e) { LoadHistory(); }
        private void LoadHistory() { HistoryAction(() => { history = session.RecentProjects.Read(); RenderHistory(); }); }
        private void HistoryAction(Action action)
        {
            try { if (session == null) throw new InvalidOperationException("Open this form from the desktop SDK session."); action(); erpProjectValidation.SetError(lvwRecentProjects, ""); }
            catch (Exception error) { erpProjectValidation.SetError(lvwRecentProjects, error.Message); }
        }
        private void RenderHistory()
        {
            lvwRecentProjects.Items.Clear();
            foreach (var entry in history.Where(e => e.Path.IndexOf(txtSearchProjects.Text.Trim(), StringComparison.OrdinalIgnoreCase) >= 0))
            {
                string name = Path.GetFileNameWithoutExtension(entry.Path), game = "Unknown", status = "Missing";
                if (File.Exists(entry.Path))
                    try { var project = new clsProjectManager(entry.Path); project.ResolveModWorkspace(); name = project.ProjectName; game = project.Project.GameName; status = "Available"; }
                    catch (Exception error) { status = "Cannot open: " + error.Message; }
                var item = new ListViewItem(new[] { name, game, entry.OpenedUtc == default(DateTime) ? "Not recorded" : entry.OpenedUtc.ToLocalTime().ToString("g"), status }) { Tag = entry, ToolTipText = entry.Path + "\r\n" + status };
                lvwRecentProjects.Items.Add(item);
            }
            UpdateRecentActions();
        }
        private void UpdateRecentActions()
        {
            bool selected = SelectedRecent != null;
            mnuRecentOpen.Enabled = mnuRecentOpenReadOnly.Enabled = mnuRecentOpenLocation.Enabled = mnuRecentCopyPath.Enabled = mnuRecentRemove.Enabled = btnRemoveRecent.Enabled = selected;
            btnClearRecent.Enabled = history.Count > 0;
        }
        private void RemoveRecent() { string path = SelectedRecent == null ? null : SelectedRecent.Path; if (path != null) HistoryAction(() => session.RecentProjects.Remove(path)); }
        private clsProjectManager ReadProject()
        {
            if (session == null) throw new InvalidOperationException("Open this form from the desktop SDK session.");
            if (String.IsNullOrWhiteSpace(txtProjectFile.Text)) throw new ArgumentException("Choose an Odyssey project file.");
            var project = new clsProjectManager(txtProjectFile.Text.Trim(), chkOpenReadOnly.Checked);
            project.ResolveModWorkspace(); return project;
        }
        private void Preview()
        {
            try
            {
                var manager = ReadProject(); var project = manager.Project;
                lblSelectedProject.Text = project.Name; lblTargetGameValue.Text = project.GameName;
                var template = ProjectTemplateService.GetTemplates().FirstOrDefault(t => t.Id == project.TemplateId);
                lblProjectTypeValue.Text = template == null ? "Legacy / unspecified" : template.Name;
                lblProjectAuthorValue.Text = String.IsNullOrEmpty(project.Author) ? "Not recorded" : project.Author;
                lblProjectVersionValue.Text = project.TotalResourceCount.ToString();
                lblLastModifiedValue.Text = File.GetLastWriteTime(manager.ProjectFilePath).ToString("g");
                txtProjectLocation.Text = manager.ProjectDirectory; btnOpenProject.Enabled = true;
                erpProjectValidation.SetError(txtProjectFile, "");
            }
            catch (Exception error)
            {
                lblSelectedProject.Text = "No valid project selected";
                lblTargetGameValue.Text = lblProjectTypeValue.Text = lblProjectAuthorValue.Text = lblProjectVersionValue.Text = lblLastModifiedValue.Text = "Not available";
                txtProjectLocation.Text = error.Message; btnOpenProject.Enabled = false; erpProjectValidation.SetError(txtProjectFile, error.Message);
            }
        }
        private bool OpenProject()
        {
            try
            {
                var project = ReadProject();
                if (!session.PrepareProjectChange()) return false;
                session.SetProject(project, chkAddToRecentProjects.Checked);
                if (chkAddToRecentProjects.Checked) HistoryAction(() => session.RecentProjects.Record(project.ProjectFilePath));
                DialogResult = DialogResult.OK; Close(); return true;
            }
            catch (Exception error) { erpProjectValidation.SetError(txtProjectFile, error.Message); txtProjectLocation.Text = error.Message; return false; }
        }
    }
}
