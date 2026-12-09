// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Odyssey.Classes.Systems.ModuleSystem;
using OdysseyDesktop.Services;

namespace OdysseyDesktop.Forms.FileMenu
{
    public partial class OdysseyNewProjectForm : IDesktopSessionForm
    {
        private DesktopSession session;
        private bool populating;
        private ProjectTemplate SelectedTemplate { get { return lvwProjectTemplates.SelectedItems.Count == 1 ? lvwProjectTemplates.SelectedItems[0].Tag as ProjectTemplate : null; } }

        private void InitializeSdkForm()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            lblProjectLocation.Text = "Game workspace:";
            ttpProject.SetToolTip(txtProjectLocation, "The Game root. Projects use K1 or K2 / type / author / name beneath this directory.");
            ttpProject.SetToolTip(chkCreateProjectDirectory, "When unchecked, the final mod directory must already exist. Existing assets and manifests are preserved.");
            cboTargetGame.SelectedIndex = 0;
            tvwProjectCategories.AfterSelect += delegate { PopulateTemplates(); };
            lvwProjectTemplates.SelectedIndexChanged += delegate { Preview(); };
            txtProjectName.TextChanged += delegate { Preview(); };
            txtProjectAuthor.TextChanged += delegate { Preview(); };
            txtProjectLocation.TextChanged += delegate { Preview(); };
            cboTargetGame.SelectedIndexChanged += delegate { Preview(); };
            chkCreateProjectDirectory.CheckedChanged += delegate { Preview(); };
            chkCreateResourceDirectories.CheckedChanged += delegate { Preview(); };
            btnCreateProject.Click += delegate { CreateProject(); };
            btnBrowseLocation.Click += delegate {
                fbdProjectLocation.Description = "Select the Game workspace root (K1 and K2 will be beneath it).";
                if (Directory.Exists(txtProjectLocation.Text)) fbdProjectLocation.SelectedPath = txtProjectLocation.Text;
                if (fbdProjectLocation.ShowDialog(this) == DialogResult.OK) txtProjectLocation.Text = fbdProjectLocation.SelectedPath;
            };
            PopulateTemplates();
        }

        public void BindSession(DesktopSession value)
        {
            session = value ?? throw new ArgumentNullException("value");
            var preferences = session.CurrentPreferences;
            txtProjectLocation.Text = String.IsNullOrWhiteSpace(preferences.ProjectDirectory) ? session.App.Context.Mods.RootDirectory : preferences.ProjectDirectory;
            chkCreateProjectDirectory.Checked = preferences.CreateProjectDirectories; chkCreateResourceDirectories.Checked = preferences.CreateStandardFolders;
            cboTargetGame.SelectedIndex = session.GameIndex + 1;
            Preview();
        }

        private void PopulateTemplates()
        {
            string selected = SelectedTemplate == null ? "empty" : SelectedTemplate.Id;
            populating = true;
            try
            {
                string category = tvwProjectCategories.SelectedNode == null ? "All Templates" : tvwProjectCategories.SelectedNode.Text;
                lvwProjectTemplates.Items.Clear();
                foreach (var template in ProjectTemplateService.GetTemplates().Where(t => category == "All Templates" || t.Category == category))
                    lvwProjectTemplates.Items.Add(new ListViewItem(template.Name) { Tag = template });
                var item = lvwProjectTemplates.Items.Cast<ListViewItem>().FirstOrDefault(i => ((ProjectTemplate)i.Tag).Id == selected)
                    ?? lvwProjectTemplates.Items.Cast<ListViewItem>().FirstOrDefault();
                if (item != null) item.Selected = true;
            }
            finally { populating = false; }
            Preview();
        }

        private ProjectCreationPlan Plan()
        {
            if (session == null) throw new InvalidOperationException("Open this form from the Odyssey desktop to select its SDK session.");
            if (SelectedTemplate == null) throw new ArgumentException("Select a project template.");
            if (!Path.IsPathRooted(txtProjectLocation.Text)) throw new ArgumentException("Choose an absolute path for the Game workspace.");
            var plan = ProjectTemplateService.Plan(new ModWorkspace(txtProjectLocation.Text), SelectedTemplate.Id,
                cboTargetGame.SelectedIndex - 1, txtProjectAuthor.Text.Trim(), txtProjectName.Text.Trim(),
                chkCreateProjectDirectory.Checked, chkCreateResourceDirectories.Checked);
            session.EnsureWritableOutput(plan.DirectoryPath);
            foreach (string file in plan.Files) session.EnsureWritableOutput(file);
            return plan;
        }

        private void Preview()
        {
            if (populating) return;
            var template = SelectedTemplate;
            lblSelectedTemplate.Text = template == null ? "No template selected" : template.Name;
            lblSupportedGamesValue.Text = template == null ? "Select a template" : "Knights of the Old Republic I / II";
            string description = template == null ? "Select a template to begin." : template.Description;
            try
            {
                var plan = Plan();
                txtTemplateDescription.Text = description + "\r\n\r\nDestination:\r\n" + plan.DirectoryPath + "\r\n\r\nNew files:\r\n" + String.Join("\r\n", plan.Files.Select(p => p.Substring(plan.DirectoryPath.Length + 1)));
                erpProjectValidation.SetError(btnCreateProject, ""); btnCreateProject.Enabled = true;
            }
            catch (Exception error)
            {
                txtTemplateDescription.Text = description + "\r\n\r\n" + error.Message;
                erpProjectValidation.SetError(btnCreateProject, error.Message); btnCreateProject.Enabled = false;
            }
        }

        private bool CreateProject()
        {
            try
            {
                var plan = Plan();
                if (!session.PrepareProjectChange()) return false;
                var manager = ProjectTemplateService.Create(plan);
                session.SetProject(manager);
                DialogResult = DialogResult.OK; Close(); return true;
            }
            catch (Exception error)
            {
                erpProjectValidation.SetError(btnCreateProject, error.Message);
                txtTemplateDescription.Text = "Project creation failed.\r\n\r\n" + error.Message;
                return false;
            }
        }
    }
}
