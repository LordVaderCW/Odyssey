
namespace OdysseyDesktop.Forms.FileMenu
{
    partial class OdysseyOpenProjectForm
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
            this.components = new System.ComponentModel.Container();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.lblFormDescription = new System.Windows.Forms.Label();
            this.spcProjects = new System.Windows.Forms.SplitContainer();
            this.lblRecentProjects = new System.Windows.Forms.Label();
            this.lblSearchProjects = new System.Windows.Forms.Label();
            this.txtSearchProjects = new System.Windows.Forms.TextBox();
            this.lvwRecentProjects = new System.Windows.Forms.ListView();
            this.colProjectName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colTargetGame = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colLastOpened = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colProjectStatus = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cmsRecentProjects = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuRecentOpen = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuRecentOpenReadOnly = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuRecentSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuRecentOpenLocation = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuRecentCopyPath = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuRecentSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuRecentRemove = new System.Windows.Forms.ToolStripMenuItem();
            this.btnRemoveRecent = new System.Windows.Forms.Button();
            this.btnClearRecent = new System.Windows.Forms.Button();
            this.lblProjectInformation = new System.Windows.Forms.Label();
            this.pnlProjectInformation = new System.Windows.Forms.Panel();
            this.lblSelectedProject = new System.Windows.Forms.Label();
            this.lblInformationSeparator = new System.Windows.Forms.Label();
            this.lblTargetGame = new System.Windows.Forms.Label();
            this.lblTargetGameValue = new System.Windows.Forms.Label();
            this.lblProjectType = new System.Windows.Forms.Label();
            this.lblProjectTypeValue = new System.Windows.Forms.Label();
            this.lblProjectAuthor = new System.Windows.Forms.Label();
            this.lblProjectAuthorValue = new System.Windows.Forms.Label();
            this.lblProjectVersion = new System.Windows.Forms.Label();
            this.lblProjectVersionValue = new System.Windows.Forms.Label();
            this.lblLastModified = new System.Windows.Forms.Label();
            this.lblLastModifiedValue = new System.Windows.Forms.Label();
            this.lblProjectLocation = new System.Windows.Forms.Label();
            this.txtProjectLocation = new System.Windows.Forms.TextBox();
            this.lblSeparator = new System.Windows.Forms.Label();
            this.lblProjectFile = new System.Windows.Forms.Label();
            this.txtProjectFile = new System.Windows.Forms.TextBox();
            this.btnBrowseProject = new System.Windows.Forms.Button();
            this.chkAddToRecentProjects = new System.Windows.Forms.CheckBox();
            this.chkOpenReadOnly = new System.Windows.Forms.CheckBox();
            this.btnOpenProject = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.ofdProjectFile = new System.Windows.Forms.OpenFileDialog();
            this.erpProjectValidation = new System.Windows.Forms.ErrorProvider(this.components);
            this.ttpProject = new System.Windows.Forms.ToolTip(this.components);
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcProjects)).BeginInit();
            this.spcProjects.Panel1.SuspendLayout();
            this.spcProjects.Panel2.SuspendLayout();
            this.spcProjects.SuspendLayout();
            this.cmsRecentProjects.SuspendLayout();
            this.pnlProjectInformation.SuspendLayout();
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
            this.lblFormTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(52)))), ((int)(((byte)(75)))));
            this.lblFormTitle.Location = new System.Drawing.Point(12, 8);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.Size = new System.Drawing.Size(268, 30);
            this.lblFormTitle.TabIndex = 0;
            this.lblFormTitle.Text = "Open an Existing Project";
            // 
            // lblFormDescription
            // 
            this.lblFormDescription.AutoSize = true;
            this.lblFormDescription.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblFormDescription.Location = new System.Drawing.Point(15, 45);
            this.lblFormDescription.Name = "lblFormDescription";
            this.lblFormDescription.Size = new System.Drawing.Size(328, 13);
            this.lblFormDescription.TabIndex = 1;
            this.lblFormDescription.Text = "Select a recent Odyssey project or browse for an existing project file.";
            // 
            // spcProjects
            // 
            this.spcProjects.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.spcProjects.Location = new System.Drawing.Point(12, 84);
            this.spcProjects.Name = "spcProjects";
            // 
            // spcProjects.Panel1
            // 
            this.spcProjects.Panel1.Controls.Add(this.lblRecentProjects);
            this.spcProjects.Panel1.Controls.Add(this.lblSearchProjects);
            this.spcProjects.Panel1.Controls.Add(this.txtSearchProjects);
            this.spcProjects.Panel1.Controls.Add(this.lvwRecentProjects);
            this.spcProjects.Panel1.Controls.Add(this.btnRemoveRecent);
            this.spcProjects.Panel1.Controls.Add(this.btnClearRecent);
            this.spcProjects.Panel1MinSize = 250;
            // 
            // spcProjects.Panel2
            // 
            this.spcProjects.Panel2.Controls.Add(this.lblProjectInformation);
            this.spcProjects.Panel2.Controls.Add(this.pnlProjectInformation);
            this.spcProjects.Panel2MinSize = 180;
            this.spcProjects.Size = new System.Drawing.Size(876, 326);
            this.spcProjects.SplitterDistance = 590;
            this.spcProjects.SplitterWidth = 6;
            this.spcProjects.TabIndex = 1;
            // 
            // lblRecentProjects
            // 
            this.lblRecentProjects.AutoSize = true;
            this.lblRecentProjects.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblRecentProjects.Location = new System.Drawing.Point(0, 0);
            this.lblRecentProjects.Name = "lblRecentProjects";
            this.lblRecentProjects.Size = new System.Drawing.Size(98, 13);
            this.lblRecentProjects.TabIndex = 0;
            this.lblRecentProjects.Text = "Recent Projects";
            // 
            // lblSearchProjects
            // 
            this.lblSearchProjects.AutoSize = true;
            this.lblSearchProjects.Location = new System.Drawing.Point(4, 25);
            this.lblSearchProjects.Name = "lblSearchProjects";
            this.lblSearchProjects.Size = new System.Drawing.Size(44, 13);
            this.lblSearchProjects.TabIndex = 1;
            this.lblSearchProjects.Text = "Search:";
            // 
            // txtSearchProjects
            // 
            this.txtSearchProjects.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearchProjects.Location = new System.Drawing.Point(52, 22);
            this.txtSearchProjects.Name = "txtSearchProjects";
            this.txtSearchProjects.Size = new System.Drawing.Size(538, 20);
            this.txtSearchProjects.TabIndex = 2;
            this.ttpProject.SetToolTip(this.txtSearchProjects, "Search recent projects by name, location or target game.");
            // 
            // lvwRecentProjects
            // 
            this.lvwRecentProjects.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lvwRecentProjects.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colProjectName,
            this.colTargetGame,
            this.colLastOpened,
            this.colProjectStatus});
            this.lvwRecentProjects.ContextMenuStrip = this.cmsRecentProjects;
            this.lvwRecentProjects.FullRowSelect = true;
            this.lvwRecentProjects.HideSelection = false;
            this.lvwRecentProjects.Location = new System.Drawing.Point(0, 50);
            this.lvwRecentProjects.MultiSelect = false;
            this.lvwRecentProjects.Name = "lvwRecentProjects";
            this.lvwRecentProjects.ShowItemToolTips = true;
            this.lvwRecentProjects.Size = new System.Drawing.Size(590, 244);
            this.lvwRecentProjects.TabIndex = 3;
            this.ttpProject.SetToolTip(this.lvwRecentProjects, "Select an existing project from the recent project history.");
            this.lvwRecentProjects.UseCompatibleStateImageBehavior = false;
            this.lvwRecentProjects.View = System.Windows.Forms.View.Details;
            // 
            // colProjectName
            // 
            this.colProjectName.Text = "Project Name";
            this.colProjectName.Width = 200;
            // 
            // colTargetGame
            // 
            this.colTargetGame.Text = "Target Game";
            this.colTargetGame.Width = 120;
            // 
            // colLastOpened
            // 
            this.colLastOpened.Text = "Last Opened";
            this.colLastOpened.Width = 140;
            // 
            // colProjectStatus
            // 
            this.colProjectStatus.Text = "Status";
            this.colProjectStatus.Width = 105;
            // 
            // cmsRecentProjects
            // 
            this.cmsRecentProjects.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuRecentOpen,
            this.mnuRecentOpenReadOnly,
            this.mnuRecentSeparator1,
            this.mnuRecentOpenLocation,
            this.mnuRecentCopyPath,
            this.mnuRecentSeparator2,
            this.mnuRecentRemove});
            this.cmsRecentProjects.Name = "cmsRecentProjects";
            this.cmsRecentProjects.Size = new System.Drawing.Size(210, 126);
            // 
            // mnuRecentOpen
            // 
            this.mnuRecentOpen.Name = "mnuRecentOpen";
            this.mnuRecentOpen.Size = new System.Drawing.Size(209, 22);
            this.mnuRecentOpen.Text = "Open Project";
            // 
            // mnuRecentOpenReadOnly
            // 
            this.mnuRecentOpenReadOnly.Name = "mnuRecentOpenReadOnly";
            this.mnuRecentOpenReadOnly.Size = new System.Drawing.Size(209, 22);
            this.mnuRecentOpenReadOnly.Text = "Open in Read-Only Mode";
            // 
            // mnuRecentSeparator1
            // 
            this.mnuRecentSeparator1.Name = "mnuRecentSeparator1";
            this.mnuRecentSeparator1.Size = new System.Drawing.Size(206, 6);
            // 
            // mnuRecentOpenLocation
            // 
            this.mnuRecentOpenLocation.Name = "mnuRecentOpenLocation";
            this.mnuRecentOpenLocation.Size = new System.Drawing.Size(209, 22);
            this.mnuRecentOpenLocation.Text = "Open Project Location";
            // 
            // mnuRecentCopyPath
            // 
            this.mnuRecentCopyPath.Name = "mnuRecentCopyPath";
            this.mnuRecentCopyPath.Size = new System.Drawing.Size(209, 22);
            this.mnuRecentCopyPath.Text = "Copy Project Path";
            // 
            // mnuRecentSeparator2
            // 
            this.mnuRecentSeparator2.Name = "mnuRecentSeparator2";
            this.mnuRecentSeparator2.Size = new System.Drawing.Size(206, 6);
            // 
            // mnuRecentRemove
            // 
            this.mnuRecentRemove.Name = "mnuRecentRemove";
            this.mnuRecentRemove.Size = new System.Drawing.Size(209, 22);
            this.mnuRecentRemove.Text = "Remove from Recent";
            // 
            // btnRemoveRecent
            // 
            this.btnRemoveRecent.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnRemoveRecent.Location = new System.Drawing.Point(0, 301);
            this.btnRemoveRecent.Name = "btnRemoveRecent";
            this.btnRemoveRecent.Size = new System.Drawing.Size(116, 25);
            this.btnRemoveRecent.TabIndex = 4;
            this.btnRemoveRecent.Text = "Remove Selected";
            this.ttpProject.SetToolTip(this.btnRemoveRecent, "Remove the selected entry from the recent project history without deleting the pr" +
        "oject.");
            this.btnRemoveRecent.UseVisualStyleBackColor = true;
            // 
            // btnClearRecent
            // 
            this.btnClearRecent.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnClearRecent.Location = new System.Drawing.Point(122, 301);
            this.btnClearRecent.Name = "btnClearRecent";
            this.btnClearRecent.Size = new System.Drawing.Size(100, 25);
            this.btnClearRecent.TabIndex = 5;
            this.btnClearRecent.Text = "Clear Recent";
            this.ttpProject.SetToolTip(this.btnClearRecent, "Clear the recent project history without deleting any project files.");
            this.btnClearRecent.UseVisualStyleBackColor = true;
            // 
            // lblProjectInformation
            // 
            this.lblProjectInformation.AutoSize = true;
            this.lblProjectInformation.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblProjectInformation.Location = new System.Drawing.Point(0, 0);
            this.lblProjectInformation.Name = "lblProjectInformation";
            this.lblProjectInformation.Size = new System.Drawing.Size(114, 13);
            this.lblProjectInformation.TabIndex = 0;
            this.lblProjectInformation.Text = "Project Information";
            // 
            // pnlProjectInformation
            // 
            this.pnlProjectInformation.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlProjectInformation.AutoScroll = true;
            this.pnlProjectInformation.BackColor = System.Drawing.SystemColors.Window;
            this.pnlProjectInformation.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlProjectInformation.Controls.Add(this.lblSelectedProject);
            this.pnlProjectInformation.Controls.Add(this.lblInformationSeparator);
            this.pnlProjectInformation.Controls.Add(this.lblTargetGame);
            this.pnlProjectInformation.Controls.Add(this.lblTargetGameValue);
            this.pnlProjectInformation.Controls.Add(this.lblProjectType);
            this.pnlProjectInformation.Controls.Add(this.lblProjectTypeValue);
            this.pnlProjectInformation.Controls.Add(this.lblProjectAuthor);
            this.pnlProjectInformation.Controls.Add(this.lblProjectAuthorValue);
            this.pnlProjectInformation.Controls.Add(this.lblProjectVersion);
            this.pnlProjectInformation.Controls.Add(this.lblProjectVersionValue);
            this.pnlProjectInformation.Controls.Add(this.lblLastModified);
            this.pnlProjectInformation.Controls.Add(this.lblLastModifiedValue);
            this.pnlProjectInformation.Controls.Add(this.lblProjectLocation);
            this.pnlProjectInformation.Controls.Add(this.txtProjectLocation);
            this.pnlProjectInformation.Location = new System.Drawing.Point(0, 22);
            this.pnlProjectInformation.Name = "pnlProjectInformation";
            this.pnlProjectInformation.Size = new System.Drawing.Size(278, 304);
            this.pnlProjectInformation.TabIndex = 1;
            // 
            // lblSelectedProject
            // 
            this.lblSelectedProject.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSelectedProject.AutoEllipsis = true;
            this.lblSelectedProject.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSelectedProject.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(52)))), ((int)(((byte)(75)))));
            this.lblSelectedProject.Location = new System.Drawing.Point(10, 8);
            this.lblSelectedProject.Name = "lblSelectedProject";
            this.lblSelectedProject.Size = new System.Drawing.Size(256, 24);
            this.lblSelectedProject.TabIndex = 0;
            this.lblSelectedProject.Text = "No project selected";
            // 
            // lblInformationSeparator
            // 
            this.lblInformationSeparator.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblInformationSeparator.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblInformationSeparator.Location = new System.Drawing.Point(10, 36);
            this.lblInformationSeparator.Name = "lblInformationSeparator";
            this.lblInformationSeparator.Size = new System.Drawing.Size(256, 2);
            this.lblInformationSeparator.TabIndex = 1;
            // 
            // lblTargetGame
            // 
            this.lblTargetGame.AutoSize = true;
            this.lblTargetGame.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblTargetGame.Location = new System.Drawing.Point(10, 48);
            this.lblTargetGame.Name = "lblTargetGame";
            this.lblTargetGame.Size = new System.Drawing.Size(80, 13);
            this.lblTargetGame.TabIndex = 2;
            this.lblTargetGame.Text = "Target Game";
            // 
            // lblTargetGameValue
            // 
            this.lblTargetGameValue.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTargetGameValue.AutoEllipsis = true;
            this.lblTargetGameValue.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblTargetGameValue.Location = new System.Drawing.Point(10, 64);
            this.lblTargetGameValue.Name = "lblTargetGameValue";
            this.lblTargetGameValue.Size = new System.Drawing.Size(256, 18);
            this.lblTargetGameValue.TabIndex = 3;
            this.lblTargetGameValue.Text = "Not available";
            // 
            // lblProjectType
            // 
            this.lblProjectType.AutoSize = true;
            this.lblProjectType.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblProjectType.Location = new System.Drawing.Point(10, 88);
            this.lblProjectType.Name = "lblProjectType";
            this.lblProjectType.Size = new System.Drawing.Size(79, 13);
            this.lblProjectType.TabIndex = 4;
            this.lblProjectType.Text = "Project Type";
            // 
            // lblProjectTypeValue
            // 
            this.lblProjectTypeValue.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblProjectTypeValue.AutoEllipsis = true;
            this.lblProjectTypeValue.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblProjectTypeValue.Location = new System.Drawing.Point(10, 104);
            this.lblProjectTypeValue.Name = "lblProjectTypeValue";
            this.lblProjectTypeValue.Size = new System.Drawing.Size(256, 18);
            this.lblProjectTypeValue.TabIndex = 5;
            this.lblProjectTypeValue.Text = "Not available";
            // 
            // lblProjectAuthor
            // 
            this.lblProjectAuthor.AutoSize = true;
            this.lblProjectAuthor.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblProjectAuthor.Location = new System.Drawing.Point(10, 128);
            this.lblProjectAuthor.Name = "lblProjectAuthor";
            this.lblProjectAuthor.Size = new System.Drawing.Size(44, 13);
            this.lblProjectAuthor.TabIndex = 6;
            this.lblProjectAuthor.Text = "Author";
            // 
            // lblProjectAuthorValue
            // 
            this.lblProjectAuthorValue.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblProjectAuthorValue.AutoEllipsis = true;
            this.lblProjectAuthorValue.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblProjectAuthorValue.Location = new System.Drawing.Point(10, 144);
            this.lblProjectAuthorValue.Name = "lblProjectAuthorValue";
            this.lblProjectAuthorValue.Size = new System.Drawing.Size(256, 18);
            this.lblProjectAuthorValue.TabIndex = 7;
            this.lblProjectAuthorValue.Text = "Not available";
            // 
            // lblProjectVersion
            // 
            this.lblProjectVersion.AutoSize = true;
            this.lblProjectVersion.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblProjectVersion.Location = new System.Drawing.Point(10, 168);
            this.lblProjectVersion.Name = "lblProjectVersion";
            this.lblProjectVersion.Size = new System.Drawing.Size(93, 13);
            this.lblProjectVersion.TabIndex = 8;
            this.lblProjectVersion.Text = "Project Version";
            // 
            // lblProjectVersionValue
            // 
            this.lblProjectVersionValue.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblProjectVersionValue.AutoEllipsis = true;
            this.lblProjectVersionValue.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblProjectVersionValue.Location = new System.Drawing.Point(10, 184);
            this.lblProjectVersionValue.Name = "lblProjectVersionValue";
            this.lblProjectVersionValue.Size = new System.Drawing.Size(256, 18);
            this.lblProjectVersionValue.TabIndex = 9;
            this.lblProjectVersionValue.Text = "Not available";
            // 
            // lblLastModified
            // 
            this.lblLastModified.AutoSize = true;
            this.lblLastModified.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblLastModified.Location = new System.Drawing.Point(10, 208);
            this.lblLastModified.Name = "lblLastModified";
            this.lblLastModified.Size = new System.Drawing.Size(83, 13);
            this.lblLastModified.TabIndex = 10;
            this.lblLastModified.Text = "Last Modified";
            // 
            // lblLastModifiedValue
            // 
            this.lblLastModifiedValue.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblLastModifiedValue.AutoEllipsis = true;
            this.lblLastModifiedValue.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblLastModifiedValue.Location = new System.Drawing.Point(10, 224);
            this.lblLastModifiedValue.Name = "lblLastModifiedValue";
            this.lblLastModifiedValue.Size = new System.Drawing.Size(256, 18);
            this.lblLastModifiedValue.TabIndex = 11;
            this.lblLastModifiedValue.Text = "Not available";
            // 
            // lblProjectLocation
            // 
            this.lblProjectLocation.AutoSize = true;
            this.lblProjectLocation.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblProjectLocation.Location = new System.Drawing.Point(10, 248);
            this.lblProjectLocation.Name = "lblProjectLocation";
            this.lblProjectLocation.Size = new System.Drawing.Size(100, 13);
            this.lblProjectLocation.TabIndex = 12;
            this.lblProjectLocation.Text = "Project Location";
            // 
            // txtProjectLocation
            // 
            this.txtProjectLocation.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtProjectLocation.BackColor = System.Drawing.SystemColors.Window;
            this.txtProjectLocation.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtProjectLocation.ForeColor = System.Drawing.SystemColors.GrayText;
            this.txtProjectLocation.Location = new System.Drawing.Point(13, 266);
            this.txtProjectLocation.Multiline = true;
            this.txtProjectLocation.Name = "txtProjectLocation";
            this.txtProjectLocation.ReadOnly = true;
            this.txtProjectLocation.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtProjectLocation.Size = new System.Drawing.Size(253, 28);
            this.txtProjectLocation.TabIndex = 13;
            this.txtProjectLocation.Text = "Not available";
            // 
            // lblSeparator
            // 
            this.lblSeparator.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSeparator.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblSeparator.Location = new System.Drawing.Point(12, 422);
            this.lblSeparator.Name = "lblSeparator";
            this.lblSeparator.Size = new System.Drawing.Size(876, 2);
            this.lblSeparator.TabIndex = 2;
            // 
            // lblProjectFile
            // 
            this.lblProjectFile.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblProjectFile.AutoSize = true;
            this.lblProjectFile.Location = new System.Drawing.Point(12, 440);
            this.lblProjectFile.Name = "lblProjectFile";
            this.lblProjectFile.Size = new System.Drawing.Size(62, 13);
            this.lblProjectFile.TabIndex = 3;
            this.lblProjectFile.Text = "Project File:";
            // 
            // txtProjectFile
            // 
            this.txtProjectFile.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtProjectFile.Location = new System.Drawing.Point(108, 437);
            this.txtProjectFile.Name = "txtProjectFile";
            this.txtProjectFile.Size = new System.Drawing.Size(684, 20);
            this.txtProjectFile.TabIndex = 4;
            this.ttpProject.SetToolTip(this.txtProjectFile, "Enter the full path to an existing Odyssey project file.");
            // 
            // btnBrowseProject
            // 
            this.btnBrowseProject.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBrowseProject.Location = new System.Drawing.Point(798, 435);
            this.btnBrowseProject.Name = "btnBrowseProject";
            this.btnBrowseProject.Size = new System.Drawing.Size(90, 24);
            this.btnBrowseProject.TabIndex = 5;
            this.btnBrowseProject.Text = "Browse...";
            this.btnBrowseProject.UseVisualStyleBackColor = true;
            // 
            // chkAddToRecentProjects
            // 
            this.chkAddToRecentProjects.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.chkAddToRecentProjects.AutoSize = true;
            this.chkAddToRecentProjects.Checked = true;
            this.chkAddToRecentProjects.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAddToRecentProjects.Location = new System.Drawing.Point(108, 473);
            this.chkAddToRecentProjects.Name = "chkAddToRecentProjects";
            this.chkAddToRecentProjects.Size = new System.Drawing.Size(165, 17);
            this.chkAddToRecentProjects.TabIndex = 6;
            this.chkAddToRecentProjects.Text = "Add project to recent projects";
            this.ttpProject.SetToolTip(this.chkAddToRecentProjects, "Add the successfully opened project to the recent project history.");
            this.chkAddToRecentProjects.UseVisualStyleBackColor = true;
            // 
            // chkOpenReadOnly
            // 
            this.chkOpenReadOnly.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.chkOpenReadOnly.AutoSize = true;
            this.chkOpenReadOnly.Location = new System.Drawing.Point(310, 473);
            this.chkOpenReadOnly.Name = "chkOpenReadOnly";
            this.chkOpenReadOnly.Size = new System.Drawing.Size(138, 17);
            this.chkOpenReadOnly.TabIndex = 7;
            this.chkOpenReadOnly.Text = "Open in read-only mode";
            this.ttpProject.SetToolTip(this.chkOpenReadOnly, "Open the project for inspection without permitting project modifications.");
            this.chkOpenReadOnly.UseVisualStyleBackColor = true;
            // 
            // btnOpenProject
            // 
            this.btnOpenProject.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOpenProject.Location = new System.Drawing.Point(676, 503);
            this.btnOpenProject.Name = "btnOpenProject";
            this.btnOpenProject.Size = new System.Drawing.Size(103, 26);
            this.btnOpenProject.TabIndex = 8;
            this.btnOpenProject.Text = "Open Project";
            this.btnOpenProject.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(785, 503);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(103, 26);
            this.btnCancel.TabIndex = 9;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // ofdProjectFile
            // 
            this.ofdProjectFile.DefaultExt = "odproj";
            this.ofdProjectFile.Filter = "Odyssey Project Files (*.odproj)|*.odproj|All Files (*.*)|*.*";
            this.ofdProjectFile.RestoreDirectory = true;
            this.ofdProjectFile.Title = "Open Odyssey Project";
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
            // OdysseyOpenProjectForm
            // 
            this.AcceptButton = this.btnOpenProject;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(900, 540);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOpenProject);
            this.Controls.Add(this.chkOpenReadOnly);
            this.Controls.Add(this.chkAddToRecentProjects);
            this.Controls.Add(this.btnBrowseProject);
            this.Controls.Add(this.txtProjectFile);
            this.Controls.Add(this.lblProjectFile);
            this.Controls.Add(this.lblSeparator);
            this.Controls.Add(this.spcProjects);
            this.Controls.Add(this.pnlHeader);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(760, 500);
            this.Name = "OdysseyOpenProjectForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Odyssey Desktop - Open Project";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.spcProjects.Panel1.ResumeLayout(false);
            this.spcProjects.Panel1.PerformLayout();
            this.spcProjects.Panel2.ResumeLayout(false);
            this.spcProjects.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcProjects)).EndInit();
            this.spcProjects.ResumeLayout(false);
            this.cmsRecentProjects.ResumeLayout(false);
            this.pnlProjectInformation.ResumeLayout(false);
            this.pnlProjectInformation.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.erpProjectValidation)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblFormTitle;
        private System.Windows.Forms.Label lblFormDescription;
        private System.Windows.Forms.SplitContainer spcProjects;
        private System.Windows.Forms.Label lblRecentProjects;
        private System.Windows.Forms.Label lblSearchProjects;
        private System.Windows.Forms.TextBox txtSearchProjects;
        private System.Windows.Forms.ListView lvwRecentProjects;
        private System.Windows.Forms.ColumnHeader colProjectName;
        private System.Windows.Forms.ColumnHeader colTargetGame;
        private System.Windows.Forms.ColumnHeader colLastOpened;
        private System.Windows.Forms.ColumnHeader colProjectStatus;
        private System.Windows.Forms.Button btnRemoveRecent;
        private System.Windows.Forms.Button btnClearRecent;
        private System.Windows.Forms.Label lblProjectInformation;
        private System.Windows.Forms.Panel pnlProjectInformation;
        private System.Windows.Forms.Label lblSelectedProject;
        private System.Windows.Forms.Label lblInformationSeparator;
        private System.Windows.Forms.Label lblTargetGame;
        private System.Windows.Forms.Label lblTargetGameValue;
        private System.Windows.Forms.Label lblProjectType;
        private System.Windows.Forms.Label lblProjectTypeValue;
        private System.Windows.Forms.Label lblProjectAuthor;
        private System.Windows.Forms.Label lblProjectAuthorValue;
        private System.Windows.Forms.Label lblProjectVersion;
        private System.Windows.Forms.Label lblProjectVersionValue;
        private System.Windows.Forms.Label lblLastModified;
        private System.Windows.Forms.Label lblLastModifiedValue;
        private System.Windows.Forms.Label lblProjectLocation;
        private System.Windows.Forms.TextBox txtProjectLocation;
        private System.Windows.Forms.Label lblSeparator;
        private System.Windows.Forms.Label lblProjectFile;
        private System.Windows.Forms.TextBox txtProjectFile;
        private System.Windows.Forms.Button btnBrowseProject;
        private System.Windows.Forms.CheckBox chkAddToRecentProjects;
        private System.Windows.Forms.CheckBox chkOpenReadOnly;
        private System.Windows.Forms.Button btnOpenProject;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.OpenFileDialog ofdProjectFile;
        private System.Windows.Forms.ErrorProvider erpProjectValidation;
        private System.Windows.Forms.ToolTip ttpProject;
        private System.Windows.Forms.ContextMenuStrip cmsRecentProjects;
        private System.Windows.Forms.ToolStripMenuItem mnuRecentOpen;
        private System.Windows.Forms.ToolStripMenuItem mnuRecentOpenReadOnly;
        private System.Windows.Forms.ToolStripSeparator mnuRecentSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuRecentOpenLocation;
        private System.Windows.Forms.ToolStripMenuItem mnuRecentCopyPath;
        private System.Windows.Forms.ToolStripSeparator mnuRecentSeparator2;
        private System.Windows.Forms.ToolStripMenuItem mnuRecentRemove;
    }
}
