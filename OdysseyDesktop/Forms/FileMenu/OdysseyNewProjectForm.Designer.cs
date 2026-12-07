
namespace OdysseyDesktop.Forms.FileMenu
{
    partial class OdysseyNewProjectForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.TreeNode treeNode1 = new System.Windows.Forms.TreeNode("General");
            System.Windows.Forms.TreeNode treeNode2 = new System.Windows.Forms.TreeNode("Game Modification");
            System.Windows.Forms.TreeNode treeNode3 = new System.Windows.Forms.TreeNode("Module Development");
            System.Windows.Forms.TreeNode treeNode4 = new System.Windows.Forms.TreeNode("Content Development");
            System.Windows.Forms.TreeNode treeNode5 = new System.Windows.Forms.TreeNode("Resource Development");
            System.Windows.Forms.TreeNode treeNode6 = new System.Windows.Forms.TreeNode("SDK Development");
            System.Windows.Forms.TreeNode treeNode7 = new System.Windows.Forms.TreeNode("All Templates", new System.Windows.Forms.TreeNode[] {
            treeNode1,
            treeNode2,
            treeNode3,
            treeNode4,
            treeNode5,
            treeNode6});
            System.Windows.Forms.ListViewItem listViewItem1 = new System.Windows.Forms.ListViewItem("Empty Odyssey Project");
            System.Windows.Forms.ListViewItem listViewItem2 = new System.Windows.Forms.ListViewItem("Standard Mod Project");
            System.Windows.Forms.ListViewItem listViewItem3 = new System.Windows.Forms.ListViewItem("Module / Area Project");
            System.Windows.Forms.ListViewItem listViewItem4 = new System.Windows.Forms.ListViewItem("Dialogue and Quest Project");
            System.Windows.Forms.ListViewItem listViewItem5 = new System.Windows.Forms.ListViewItem("Model and Texture Project");
            System.Windows.Forms.ListViewItem listViewItem6 = new System.Windows.Forms.ListViewItem("Script Development Project");
            System.Windows.Forms.ListViewItem listViewItem7 = new System.Windows.Forms.ListViewItem("Resource Collection Project");
            System.Windows.Forms.ListViewItem listViewItem8 = new System.Windows.Forms.ListViewItem("SDK Extension Project");
            this.components = new System.ComponentModel.Container();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.lblFormDescription = new System.Windows.Forms.Label();
            this.lblProjectCategories = new System.Windows.Forms.Label();
            this.lblProjectTemplates = new System.Windows.Forms.Label();
            this.lblTemplateDescription = new System.Windows.Forms.Label();
            this.spcCategories = new System.Windows.Forms.SplitContainer();
            this.tvwProjectCategories = new System.Windows.Forms.TreeView();
            this.spcTemplates = new System.Windows.Forms.SplitContainer();
            this.lvwProjectTemplates = new System.Windows.Forms.ListView();
            this.colTemplateName = new System.Windows.Forms.ColumnHeader();
            this.pnlTemplateDescription = new System.Windows.Forms.Panel();
            this.lblSelectedTemplate = new System.Windows.Forms.Label();
            this.txtTemplateDescription = new System.Windows.Forms.TextBox();
            this.lblSupportedGames = new System.Windows.Forms.Label();
            this.lblSupportedGamesValue = new System.Windows.Forms.Label();
            this.lblSeparator = new System.Windows.Forms.Label();
            this.lblTargetGame = new System.Windows.Forms.Label();
            this.cboTargetGame = new System.Windows.Forms.ComboBox();
            this.lblProjectName = new System.Windows.Forms.Label();
            this.txtProjectName = new System.Windows.Forms.TextBox();
            this.lblProjectLocation = new System.Windows.Forms.Label();
            this.txtProjectLocation = new System.Windows.Forms.TextBox();
            this.btnBrowseLocation = new System.Windows.Forms.Button();
            this.lblProjectAuthor = new System.Windows.Forms.Label();
            this.txtProjectAuthor = new System.Windows.Forms.TextBox();
            this.chkCreateProjectDirectory = new System.Windows.Forms.CheckBox();
            this.chkCreateResourceDirectories = new System.Windows.Forms.CheckBox();
            this.btnCreateProject = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.fbdProjectLocation = new System.Windows.Forms.FolderBrowserDialog();
            this.erpProjectValidation = new System.Windows.Forms.ErrorProvider(this.components);
            this.ttpProject = new System.Windows.Forms.ToolTip(this.components);
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcCategories)).BeginInit();
            this.spcCategories.Panel1.SuspendLayout();
            this.spcCategories.Panel2.SuspendLayout();
            this.spcCategories.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcTemplates)).BeginInit();
            this.spcTemplates.Panel1.SuspendLayout();
            this.spcTemplates.Panel2.SuspendLayout();
            this.spcTemplates.SuspendLayout();
            this.pnlTemplateDescription.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.erpProjectValidation)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlHeader.BackColor = System.Drawing.SystemColors.Window;
            this.pnlHeader.Controls.Add(this.lblFormTitle);
            this.pnlHeader.Controls.Add(this.lblFormDescription);
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(900, 72);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblFormTitle
            // 
            this.lblFormTitle.AutoSize = true;
            this.lblFormTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblFormTitle.ForeColor = System.Drawing.Color.FromArgb(35, 52, 75);
            this.lblFormTitle.Location = new System.Drawing.Point(12, 8);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.Size = new System.Drawing.Size(233, 30);
            this.lblFormTitle.TabIndex = 0;
            this.lblFormTitle.Text = "Create a New Project";
            // 
            // lblFormDescription
            // 
            this.lblFormDescription.AutoSize = true;
            this.lblFormDescription.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblFormDescription.Location = new System.Drawing.Point(15, 45);
            this.lblFormDescription.Name = "lblFormDescription";
            this.lblFormDescription.Size = new System.Drawing.Size(333, 13);
            this.lblFormDescription.TabIndex = 1;
            this.lblFormDescription.Text = "Select a project template, target game and project configuration.";
            // 
            // spcCategories
            // 
            this.spcCategories.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.spcCategories.FixedPanel = System.Windows.Forms.FixedPanel.None;
            this.spcCategories.IsSplitterFixed = false;
            this.spcCategories.Location = new System.Drawing.Point(12, 84);
            this.spcCategories.Name = "spcCategories";
            // 
            // spcCategories.Panel1
            // 
            this.spcCategories.Panel1.Controls.Add(this.tvwProjectCategories);
            this.spcCategories.Panel1.Controls.Add(this.lblProjectCategories);
            // 
            // spcCategories.Panel2
            // 
            this.spcCategories.Panel2.Controls.Add(this.spcTemplates);
            this.spcCategories.Size = new System.Drawing.Size(876, 250);
            this.spcCategories.SplitterDistance = 190;
            this.spcCategories.SplitterWidth = 6;
            this.spcCategories.Panel1MinSize = 25;
            this.spcCategories.Panel2MinSize = 54;
            this.spcCategories.TabIndex = 1;
            // 
            // lblProjectCategories
            // 
            this.lblProjectCategories.AutoSize = true;
            this.lblProjectCategories.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblProjectCategories.Location = new System.Drawing.Point(0, 0);
            this.lblProjectCategories.Name = "lblProjectCategories";
            this.lblProjectCategories.Size = new System.Drawing.Size(111, 13);
            this.lblProjectCategories.TabIndex = 0;
            this.lblProjectCategories.Text = "Project Categories";
            // 
            // tvwProjectCategories
            // 
            this.tvwProjectCategories.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.tvwProjectCategories.FullRowSelect = true;
            this.tvwProjectCategories.HideSelection = false;
            this.tvwProjectCategories.Location = new System.Drawing.Point(0, 20);
            this.tvwProjectCategories.Name = "tvwProjectCategories";
            treeNode1.Name = "nodGeneral";
            treeNode1.Text = "General";
            treeNode2.Name = "nodGameModification";
            treeNode2.Text = "Game Modification";
            treeNode3.Name = "nodModuleDevelopment";
            treeNode3.Text = "Module Development";
            treeNode4.Name = "nodContentDevelopment";
            treeNode4.Text = "Content Development";
            treeNode5.Name = "nodResourceDevelopment";
            treeNode5.Text = "Resource Development";
            treeNode6.Name = "nodSDKDevelopment";
            treeNode6.Text = "SDK Development";
            treeNode7.Name = "nodAllTemplates";
            treeNode7.Text = "All Templates";
            this.tvwProjectCategories.Nodes.AddRange(new System.Windows.Forms.TreeNode[] {
            treeNode7});
            this.tvwProjectCategories.Size = new System.Drawing.Size(190, 230);
            this.tvwProjectCategories.TabIndex = 1;
            this.ttpProject.SetToolTip(this.tvwProjectCategories, "Select a project category.");
            // 
            // spcTemplates
            // 
            this.spcTemplates.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spcTemplates.FixedPanel = System.Windows.Forms.FixedPanel.None;
            this.spcTemplates.IsSplitterFixed = false;
            this.spcTemplates.Location = new System.Drawing.Point(0, 0);
            this.spcTemplates.Name = "spcTemplates";
            // 
            // spcTemplates.Panel1
            // 
            this.spcTemplates.Panel1.Controls.Add(this.lvwProjectTemplates);
            this.spcTemplates.Panel1.Controls.Add(this.lblProjectTemplates);
            // 
            // spcTemplates.Panel2
            // 
            this.spcTemplates.Panel2.Controls.Add(this.pnlTemplateDescription);
            this.spcTemplates.Panel2.Controls.Add(this.lblTemplateDescription);
            this.spcTemplates.Size = new System.Drawing.Size(680, 250);
            this.spcTemplates.SplitterDistance = 420;
            this.spcTemplates.SplitterWidth = 6;
            this.spcTemplates.Panel1MinSize = 25;
            this.spcTemplates.Panel2MinSize = 25;
            this.spcTemplates.TabIndex = 0;
            // 
            // lblProjectTemplates
            // 
            this.lblProjectTemplates.AutoSize = true;
            this.lblProjectTemplates.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblProjectTemplates.Location = new System.Drawing.Point(0, 0);
            this.lblProjectTemplates.Name = "lblProjectTemplates";
            this.lblProjectTemplates.Size = new System.Drawing.Size(109, 13);
            this.lblProjectTemplates.TabIndex = 0;
            this.lblProjectTemplates.Text = "Project Templates";
            // 
            // lvwProjectTemplates
            // 
            this.lvwProjectTemplates.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lvwProjectTemplates.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colTemplateName});
            this.lvwProjectTemplates.FullRowSelect = true;
            this.lvwProjectTemplates.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.None;
            this.lvwProjectTemplates.HideSelection = false;
            listViewItem1.Name = "tplEmptyProject";
            listViewItem2.Name = "tplStandardMod";
            listViewItem3.Name = "tplModuleArea";
            listViewItem4.Name = "tplDialogueQuest";
            listViewItem5.Name = "tplModelTexture";
            listViewItem6.Name = "tplScriptDevelopment";
            listViewItem7.Name = "tplResourceCollection";
            listViewItem8.Name = "tplSDKExtension";
            this.lvwProjectTemplates.Items.AddRange(new System.Windows.Forms.ListViewItem[] {
            listViewItem1,
            listViewItem2,
            listViewItem3,
            listViewItem4,
            listViewItem5,
            listViewItem6,
            listViewItem7,
            listViewItem8});
            this.lvwProjectTemplates.Location = new System.Drawing.Point(0, 20);
            this.lvwProjectTemplates.MultiSelect = false;
            this.lvwProjectTemplates.Name = "lvwProjectTemplates";
            this.lvwProjectTemplates.Size = new System.Drawing.Size(420, 230);
            this.lvwProjectTemplates.TabIndex = 1;
            this.lvwProjectTemplates.UseCompatibleStateImageBehavior = false;
            this.lvwProjectTemplates.View = System.Windows.Forms.View.Details;
            this.ttpProject.SetToolTip(this.lvwProjectTemplates, "Select the template for your new Odyssey project.");
            // 
            // colTemplateName
            // 
            this.colTemplateName.Text = "Template";
            this.colTemplateName.Width = 390;
            // 
            // lblTemplateDescription
            // 
            this.lblTemplateDescription.AutoSize = true;
            this.lblTemplateDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblTemplateDescription.Location = new System.Drawing.Point(0, 0);
            this.lblTemplateDescription.Name = "lblTemplateDescription";
            this.lblTemplateDescription.Size = new System.Drawing.Size(125, 13);
            this.lblTemplateDescription.TabIndex = 0;
            this.lblTemplateDescription.Text = "Template Description";
            // 
            // pnlTemplateDescription
            // 
            this.pnlTemplateDescription.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlTemplateDescription.BackColor = System.Drawing.SystemColors.Window;
            this.pnlTemplateDescription.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTemplateDescription.Controls.Add(this.lblSelectedTemplate);
            this.pnlTemplateDescription.Controls.Add(this.txtTemplateDescription);
            this.pnlTemplateDescription.Controls.Add(this.lblSupportedGames);
            this.pnlTemplateDescription.Controls.Add(this.lblSupportedGamesValue);
            this.pnlTemplateDescription.Location = new System.Drawing.Point(0, 20);
            this.pnlTemplateDescription.Name = "pnlTemplateDescription";
            this.pnlTemplateDescription.Size = new System.Drawing.Size(254, 230);
            this.pnlTemplateDescription.TabIndex = 1;
            // 
            // lblSelectedTemplate
            // 
            this.lblSelectedTemplate.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSelectedTemplate.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSelectedTemplate.ForeColor = System.Drawing.Color.FromArgb(35, 52, 75);
            this.lblSelectedTemplate.Location = new System.Drawing.Point(8, 8);
            this.lblSelectedTemplate.Name = "lblSelectedTemplate";
            this.lblSelectedTemplate.Size = new System.Drawing.Size(236, 24);
            this.lblSelectedTemplate.TabIndex = 0;
            this.lblSelectedTemplate.Text = "No template selected";
            // 
            // txtTemplateDescription
            // 
            this.txtTemplateDescription.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTemplateDescription.BackColor = System.Drawing.SystemColors.Window;
            this.txtTemplateDescription.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTemplateDescription.Location = new System.Drawing.Point(10, 38);
            this.txtTemplateDescription.Multiline = true;
            this.txtTemplateDescription.Name = "txtTemplateDescription";
            this.txtTemplateDescription.ReadOnly = true;
            this.txtTemplateDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtTemplateDescription.Size = new System.Drawing.Size(232, 124);
            this.txtTemplateDescription.TabIndex = 1;
            this.txtTemplateDescription.Text = "Select a project template to view its description and supported game information.";
            // 
            // lblSupportedGames
            // 
            this.lblSupportedGames.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblSupportedGames.AutoSize = true;
            this.lblSupportedGames.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblSupportedGames.Location = new System.Drawing.Point(8, 178);
            this.lblSupportedGames.Name = "lblSupportedGames";
            this.lblSupportedGames.Size = new System.Drawing.Size(106, 13);
            this.lblSupportedGames.TabIndex = 2;
            this.lblSupportedGames.Text = "Supported Games";
            // 
            // lblSupportedGamesValue
            // 
            this.lblSupportedGamesValue.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblSupportedGamesValue.AutoSize = true;
            this.lblSupportedGamesValue.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblSupportedGamesValue.Location = new System.Drawing.Point(8, 199);
            this.lblSupportedGamesValue.Name = "lblSupportedGamesValue";
            this.lblSupportedGamesValue.Size = new System.Drawing.Size(84, 13);
            this.lblSupportedGamesValue.TabIndex = 3;
            this.lblSupportedGamesValue.Text = "Not determined";
            // 
            // lblSeparator
            // 
            this.lblSeparator.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSeparator.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblSeparator.Location = new System.Drawing.Point(12, 346);
            this.lblSeparator.Name = "lblSeparator";
            this.lblSeparator.Size = new System.Drawing.Size(876, 2);
            this.lblSeparator.TabIndex = 2;
            // 
            // lblTargetGame
            // 
            this.lblTargetGame.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTargetGame.AutoSize = true;
            this.lblTargetGame.Location = new System.Drawing.Point(12, 362);
            this.lblTargetGame.Name = "lblTargetGame";
            this.lblTargetGame.Size = new System.Drawing.Size(72, 13);
            this.lblTargetGame.TabIndex = 3;
            this.lblTargetGame.Text = "Target Game:";
            // 
            // cboTargetGame
            // 
            this.cboTargetGame.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.cboTargetGame.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTargetGame.FormattingEnabled = true;
            this.cboTargetGame.Items.AddRange(new object[] {
            "Select a target game...",
            "Star Wars: Knights of the Old Republic",
            "Star Wars: Knights of the Old Republic II - The Sith Lords"});
            this.cboTargetGame.Location = new System.Drawing.Point(120, 359);
            this.cboTargetGame.Name = "cboTargetGame";
            this.cboTargetGame.Size = new System.Drawing.Size(768, 21);
            this.cboTargetGame.TabIndex = 4;
            this.ttpProject.SetToolTip(this.cboTargetGame, "Select the game for which this project will be developed.");
            // 
            // lblProjectName
            // 
            this.lblProjectName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblProjectName.AutoSize = true;
            this.lblProjectName.Location = new System.Drawing.Point(12, 390);
            this.lblProjectName.Name = "lblProjectName";
            this.lblProjectName.Size = new System.Drawing.Size(74, 13);
            this.lblProjectName.TabIndex = 5;
            this.lblProjectName.Text = "Project Name:";
            // 
            // txtProjectName
            // 
            this.txtProjectName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.txtProjectName.Location = new System.Drawing.Point(120, 387);
            this.txtProjectName.Name = "txtProjectName";
            this.txtProjectName.Size = new System.Drawing.Size(768, 20);
            this.txtProjectName.TabIndex = 6;
            this.txtProjectName.Text = "OdysseyProject1";
            this.ttpProject.SetToolTip(this.txtProjectName, "Enter the name of the new project.");
            // 
            // lblProjectLocation
            // 
            this.lblProjectLocation.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblProjectLocation.AutoSize = true;
            this.lblProjectLocation.Location = new System.Drawing.Point(12, 418);
            this.lblProjectLocation.Name = "lblProjectLocation";
            this.lblProjectLocation.Size = new System.Drawing.Size(87, 13);
            this.lblProjectLocation.TabIndex = 7;
            this.lblProjectLocation.Text = "Project Location:";
            // 
            // txtProjectLocation
            // 
            this.txtProjectLocation.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.txtProjectLocation.Location = new System.Drawing.Point(120, 415);
            this.txtProjectLocation.Name = "txtProjectLocation";
            this.txtProjectLocation.Size = new System.Drawing.Size(678, 20);
            this.txtProjectLocation.TabIndex = 8;
            this.ttpProject.SetToolTip(this.txtProjectLocation, "Specify the directory in which the project will be created.");
            // 
            // btnBrowseLocation
            // 
            this.btnBrowseLocation.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBrowseLocation.Location = new System.Drawing.Point(804, 413);
            this.btnBrowseLocation.Name = "btnBrowseLocation";
            this.btnBrowseLocation.Size = new System.Drawing.Size(84, 24);
            this.btnBrowseLocation.TabIndex = 9;
            this.btnBrowseLocation.Text = "Browse...";
            this.btnBrowseLocation.UseVisualStyleBackColor = true;
            // 
            // lblProjectAuthor
            // 
            this.lblProjectAuthor.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblProjectAuthor.AutoSize = true;
            this.lblProjectAuthor.Location = new System.Drawing.Point(12, 446);
            this.lblProjectAuthor.Name = "lblProjectAuthor";
            this.lblProjectAuthor.Size = new System.Drawing.Size(77, 13);
            this.lblProjectAuthor.TabIndex = 10;
            this.lblProjectAuthor.Text = "Project Author:";
            // 
            // txtProjectAuthor
            // 
            this.txtProjectAuthor.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.txtProjectAuthor.Location = new System.Drawing.Point(120, 443);
            this.txtProjectAuthor.Name = "txtProjectAuthor";
            this.txtProjectAuthor.Size = new System.Drawing.Size(768, 20);
            this.txtProjectAuthor.TabIndex = 11;
            this.ttpProject.SetToolTip(this.txtProjectAuthor, "Enter the author or development team responsible for this project.");
            // 
            // chkCreateProjectDirectory
            // 
            this.chkCreateProjectDirectory.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.chkCreateProjectDirectory.AutoSize = true;
            this.chkCreateProjectDirectory.Checked = true;
            this.chkCreateProjectDirectory.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkCreateProjectDirectory.Location = new System.Drawing.Point(120, 477);
            this.chkCreateProjectDirectory.Name = "chkCreateProjectDirectory";
            this.chkCreateProjectDirectory.Size = new System.Drawing.Size(153, 17);
            this.chkCreateProjectDirectory.TabIndex = 12;
            this.chkCreateProjectDirectory.Text = "Create directory for project";
            this.chkCreateProjectDirectory.UseVisualStyleBackColor = true;
            this.ttpProject.SetToolTip(this.chkCreateProjectDirectory, "Create a dedicated subdirectory using the project name.");
            // 
            // chkCreateResourceDirectories
            // 
            this.chkCreateResourceDirectories.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.chkCreateResourceDirectories.AutoSize = true;
            this.chkCreateResourceDirectories.Checked = true;
            this.chkCreateResourceDirectories.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkCreateResourceDirectories.Location = new System.Drawing.Point(310, 477);
            this.chkCreateResourceDirectories.Name = "chkCreateResourceDirectories";
            this.chkCreateResourceDirectories.Size = new System.Drawing.Size(178, 17);
            this.chkCreateResourceDirectories.TabIndex = 13;
            this.chkCreateResourceDirectories.Text = "Create standard resource folders";
            this.chkCreateResourceDirectories.UseVisualStyleBackColor = true;
            this.ttpProject.SetToolTip(this.chkCreateResourceDirectories, "Create the standard resource directories associated with the selected template.");
            // 
            // btnCreateProject
            // 
            this.btnCreateProject.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCreateProject.Location = new System.Drawing.Point(676, 503);
            this.btnCreateProject.Name = "btnCreateProject";
            this.btnCreateProject.Size = new System.Drawing.Size(103, 26);
            this.btnCreateProject.TabIndex = 14;
            this.btnCreateProject.Text = "Create Project";
            this.btnCreateProject.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(785, 503);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(103, 26);
            this.btnCancel.TabIndex = 15;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // fbdProjectLocation
            // 
            this.fbdProjectLocation.Description = "Select the location for your new Odyssey project.";
            this.fbdProjectLocation.ShowNewFolderButton = true;
            // 
            // erpProjectValidation
            // 
            this.erpProjectValidation.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.erpProjectValidation.ContainerControl = this;
            // 
            // ttpProject
            // 
            this.ttpProject.AutoPopDelay = 5000;
            this.ttpProject.InitialDelay = 500;
            this.ttpProject.ReshowDelay = 100;
            this.ttpProject.ShowAlways = true;
            // 
            // OdysseyNewProjectForm
            // 
            this.AcceptButton = this.btnCreateProject;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(900, 540);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnCreateProject);
            this.Controls.Add(this.chkCreateResourceDirectories);
            this.Controls.Add(this.chkCreateProjectDirectory);
            this.Controls.Add(this.txtProjectAuthor);
            this.Controls.Add(this.lblProjectAuthor);
            this.Controls.Add(this.btnBrowseLocation);
            this.Controls.Add(this.txtProjectLocation);
            this.Controls.Add(this.lblProjectLocation);
            this.Controls.Add(this.txtProjectName);
            this.Controls.Add(this.lblProjectName);
            this.Controls.Add(this.cboTargetGame);
            this.Controls.Add(this.lblTargetGame);
            this.Controls.Add(this.lblSeparator);
            this.Controls.Add(this.spcCategories);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(760, 500);
            this.Name = "OdysseyNewProjectForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Odyssey Desktop - New Project";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.spcCategories.Panel1.ResumeLayout(false);
            this.spcCategories.Panel1.PerformLayout();
            this.spcCategories.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcCategories)).EndInit();
            this.spcCategories.ResumeLayout(false);
            this.spcTemplates.Panel1.ResumeLayout(false);
            this.spcTemplates.Panel1.PerformLayout();
            this.spcTemplates.Panel2.ResumeLayout(false);
            this.spcTemplates.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcTemplates)).EndInit();
            this.spcTemplates.ResumeLayout(false);
            this.pnlTemplateDescription.ResumeLayout(false);
            this.pnlTemplateDescription.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.erpProjectValidation)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblFormTitle;
        private System.Windows.Forms.Label lblFormDescription;
        private System.Windows.Forms.Label lblProjectCategories;
        private System.Windows.Forms.Label lblProjectTemplates;
        private System.Windows.Forms.Label lblTemplateDescription;
        private System.Windows.Forms.SplitContainer spcCategories;
        private System.Windows.Forms.TreeView tvwProjectCategories;
        private System.Windows.Forms.SplitContainer spcTemplates;
        private System.Windows.Forms.ListView lvwProjectTemplates;
        private System.Windows.Forms.ColumnHeader colTemplateName;
        private System.Windows.Forms.Panel pnlTemplateDescription;
        private System.Windows.Forms.Label lblSelectedTemplate;
        private System.Windows.Forms.TextBox txtTemplateDescription;
        private System.Windows.Forms.Label lblSupportedGames;
        private System.Windows.Forms.Label lblSupportedGamesValue;
        private System.Windows.Forms.Label lblSeparator;
        private System.Windows.Forms.Label lblTargetGame;
        private System.Windows.Forms.ComboBox cboTargetGame;
        private System.Windows.Forms.Label lblProjectName;
        private System.Windows.Forms.TextBox txtProjectName;
        private System.Windows.Forms.Label lblProjectLocation;
        private System.Windows.Forms.TextBox txtProjectLocation;
        private System.Windows.Forms.Button btnBrowseLocation;
        private System.Windows.Forms.Label lblProjectAuthor;
        private System.Windows.Forms.TextBox txtProjectAuthor;
        private System.Windows.Forms.CheckBox chkCreateProjectDirectory;
        private System.Windows.Forms.CheckBox chkCreateResourceDirectories;
        private System.Windows.Forms.Button btnCreateProject;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.FolderBrowserDialog fbdProjectLocation;
        private System.Windows.Forms.ErrorProvider erpProjectValidation;
        private System.Windows.Forms.ToolTip ttpProject;
    }
}
