
namespace OdysseyDesktop.Forms.FileMenu
{
    partial class OdysseySaveAsDialogue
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
            System.Windows.Forms.TreeNode treeNode1 = new System.Windows.Forms.TreeNode("Source Resources");
            System.Windows.Forms.TreeNode treeNode2 = new System.Windows.Forms.TreeNode("Build Directory");
            System.Windows.Forms.TreeNode treeNode3 = new System.Windows.Forms.TreeNode("Active Project", new System.Windows.Forms.TreeNode[] {
            treeNode1,
            treeNode2});
            System.Windows.Forms.TreeNode treeNode4 = new System.Windows.Forms.TreeNode("Override Directory");
            System.Windows.Forms.TreeNode treeNode5 = new System.Windows.Forms.TreeNode("Modules Directory");
            System.Windows.Forms.TreeNode treeNode6 = new System.Windows.Forms.TreeNode("Game Installation", new System.Windows.Forms.TreeNode[] {
            treeNode4,
            treeNode5});
            System.Windows.Forms.TreeNode treeNode7 = new System.Windows.Forms.TreeNode("External Directory");
            System.Windows.Forms.TreeNode treeNode8 = new System.Windows.Forms.TreeNode("Recent Locations");
            System.Windows.Forms.TreeNode treeNode9 = new System.Windows.Forms.TreeNode("Save Locations", new System.Windows.Forms.TreeNode[] {
            treeNode3,
            treeNode6,
            treeNode7,
            treeNode8});
            this.components = new System.ComponentModel.Container();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.lblFormDescription = new System.Windows.Forms.Label();
            this.spcDestinations = new System.Windows.Forms.SplitContainer();
            this.lblSaveDestination = new System.Windows.Forms.Label();
            this.tvwSaveDestinations = new System.Windows.Forms.TreeView();
            this.spcContents = new System.Windows.Forms.SplitContainer();
            this.lblDestinationContents = new System.Windows.Forms.Label();
            this.tlsDestination = new System.Windows.Forms.ToolStrip();
            this.tsbNavigateUp = new System.Windows.Forms.ToolStripButton();
            this.tlsDestinationSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbNewFolder = new System.Windows.Forms.ToolStripButton();
            this.tlsDestinationSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbRefresh = new System.Windows.Forms.ToolStripButton();
            this.lvwDestinationContents = new System.Windows.Forms.ListView();
            this.colFileName = new System.Windows.Forms.ColumnHeader();
            this.colFileType = new System.Windows.Forms.ColumnHeader();
            this.colFileSize = new System.Windows.Forms.ColumnHeader();
            this.colDateModified = new System.Windows.Forms.ColumnHeader();
            this.lblDocumentInformation = new System.Windows.Forms.Label();
            this.pnlDocumentInformation = new System.Windows.Forms.Panel();
            this.lblCurrentDocument = new System.Windows.Forms.Label();
            this.lblInformationSeparator = new System.Windows.Forms.Label();
            this.lblDocumentName = new System.Windows.Forms.Label();
            this.lblDocumentNameValue = new System.Windows.Forms.Label();
            this.lblResourceType = new System.Windows.Forms.Label();
            this.lblResourceTypeValue = new System.Windows.Forms.Label();
            this.lblTargetGame = new System.Windows.Forms.Label();
            this.lblTargetGameValue = new System.Windows.Forms.Label();
            this.lblOriginalSource = new System.Windows.Forms.Label();
            this.txtOriginalSource = new System.Windows.Forms.TextBox();
            this.lblDocumentStatus = new System.Windows.Forms.Label();
            this.lblDocumentStatusValue = new System.Windows.Forms.Label();
            this.lblSeparator = new System.Windows.Forms.Label();
            this.lblSaveLocation = new System.Windows.Forms.Label();
            this.txtSaveLocation = new System.Windows.Forms.TextBox();
            this.btnBrowseLocation = new System.Windows.Forms.Button();
            this.lblFileName = new System.Windows.Forms.Label();
            this.txtFileName = new System.Windows.Forms.TextBox();
            this.lblSaveAsType = new System.Windows.Forms.Label();
            this.cboSaveAsType = new System.Windows.Forms.ComboBox();
            this.chkCreateBackup = new System.Windows.Forms.CheckBox();
            this.chkAddToProject = new System.Windows.Forms.CheckBox();
            this.chkOpenSavedCopy = new System.Windows.Forms.CheckBox();
            this.btnSaveAs = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.fbdSaveLocation = new System.Windows.Forms.FolderBrowserDialog();
            this.sfdSaveDocument = new System.Windows.Forms.SaveFileDialog();
            this.erpSaveValidation = new System.Windows.Forms.ErrorProvider(this.components);
            this.ttpSave = new System.Windows.Forms.ToolTip(this.components);
            this.cmsDestinationContents = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuDestinationSelect = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDestinationSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuDestinationNewFolder = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDestinationRefresh = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDestinationSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuDestinationOpenLocation = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDestinationCopyPath = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDestinationProperties = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcDestinations)).BeginInit();
            this.spcDestinations.Panel1.SuspendLayout();
            this.spcDestinations.Panel2.SuspendLayout();
            this.spcDestinations.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcContents)).BeginInit();
            this.spcContents.Panel1.SuspendLayout();
            this.spcContents.Panel2.SuspendLayout();
            this.spcContents.SuspendLayout();
            this.tlsDestination.SuspendLayout();
            this.pnlDocumentInformation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.erpSaveValidation)).BeginInit();
            this.cmsDestinationContents.SuspendLayout();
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
            this.lblFormTitle.Size = new System.Drawing.Size(91, 30);
            this.lblFormTitle.TabIndex = 0;
            this.lblFormTitle.Text = "Save As";
            //
            // lblFormDescription
            //
            this.lblFormDescription.AutoSize = true;
            this.lblFormDescription.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblFormDescription.Location = new System.Drawing.Point(15, 45);
            this.lblFormDescription.Name = "lblFormDescription";
            this.lblFormDescription.Size = new System.Drawing.Size(414, 13);
            this.lblFormDescription.TabIndex = 1;
            this.lblFormDescription.Text = "Specify the destination, file name and saving options for the current document.";
            //
            // spcDestinations
            //
            this.spcDestinations.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.spcDestinations.FixedPanel = System.Windows.Forms.FixedPanel.None;
            this.spcDestinations.IsSplitterFixed = false;
            this.spcDestinations.Location = new System.Drawing.Point(12, 84);
            this.spcDestinations.Name = "spcDestinations";
            //
            // spcDestinations.Panel1
            //
            this.spcDestinations.Panel1.Controls.Add(this.tvwSaveDestinations);
            this.spcDestinations.Panel1.Controls.Add(this.lblSaveDestination);
            //
            // spcDestinations.Panel2
            //
            this.spcDestinations.Panel2.Controls.Add(this.spcContents);
            this.spcDestinations.Size = new System.Drawing.Size(876, 274);
            this.spcDestinations.SplitterDistance = 210;
            this.spcDestinations.SplitterWidth = 6;
            this.spcDestinations.Panel1MinSize = 140;
            this.spcDestinations.Panel2MinSize = 360;
            this.spcDestinations.TabIndex = 1;
            //
            // lblSaveDestination
            //
            this.lblSaveDestination.AutoSize = true;
            this.lblSaveDestination.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblSaveDestination.Location = new System.Drawing.Point(0, 0);
            this.lblSaveDestination.Name = "lblSaveDestination";
            this.lblSaveDestination.Size = new System.Drawing.Size(104, 13);
            this.lblSaveDestination.TabIndex = 0;
            this.lblSaveDestination.Text = "Save Destination";
            //
            // tvwSaveDestinations
            //
            this.tvwSaveDestinations.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.tvwSaveDestinations.FullRowSelect = true;
            this.tvwSaveDestinations.HideSelection = false;
            this.tvwSaveDestinations.Location = new System.Drawing.Point(0, 20);
            this.tvwSaveDestinations.Name = "tvwSaveDestinations";
            treeNode1.Name = "nodSourceResources";
            treeNode1.Text = "Source Resources";
            treeNode2.Name = "nodBuildDirectory";
            treeNode2.Text = "Build Directory";
            treeNode3.Name = "nodActiveProject";
            treeNode3.Text = "Active Project";
            treeNode4.Name = "nodOverrideDirectory";
            treeNode4.Text = "Override Directory";
            treeNode5.Name = "nodModulesDirectory";
            treeNode5.Text = "Modules Directory";
            treeNode6.Name = "nodGameInstallation";
            treeNode6.Text = "Game Installation";
            treeNode7.Name = "nodExternalDirectory";
            treeNode7.Text = "External Directory";
            treeNode8.Name = "nodRecentLocations";
            treeNode8.Text = "Recent Locations";
            treeNode9.Name = "nodSaveLocations";
            treeNode9.Text = "Save Locations";
            this.tvwSaveDestinations.Nodes.AddRange(new System.Windows.Forms.TreeNode[] {
            treeNode9});
            this.tvwSaveDestinations.Size = new System.Drawing.Size(210, 254);
            this.tvwSaveDestinations.TabIndex = 1;
            this.ttpSave.SetToolTip(this.tvwSaveDestinations, "Select the destination in which the document will be saved.");
            //
            // spcContents
            //
            this.spcContents.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spcContents.FixedPanel = System.Windows.Forms.FixedPanel.None;
            this.spcContents.IsSplitterFixed = false;
            this.spcContents.Location = new System.Drawing.Point(0, 0);
            this.spcContents.Name = "spcContents";
            //
            // spcContents.Panel1
            //
            this.spcContents.Panel1.Controls.Add(this.lblDestinationContents);
            this.spcContents.Panel1.Controls.Add(this.tlsDestination);
            this.spcContents.Panel1.Controls.Add(this.lvwDestinationContents);
            //
            // spcContents.Panel2
            //
            this.spcContents.Panel2.Controls.Add(this.lblDocumentInformation);
            this.spcContents.Panel2.Controls.Add(this.pnlDocumentInformation);
            this.spcContents.Size = new System.Drawing.Size(660, 274);
            this.spcContents.SplitterDistance = 420;
            this.spcContents.SplitterWidth = 6;
            this.spcContents.Panel1MinSize = 180;
            this.spcContents.Panel2MinSize = 174;
            this.spcContents.TabIndex = 0;
            //
            // lblDestinationContents
            //
            this.lblDestinationContents.AutoSize = true;
            this.lblDestinationContents.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblDestinationContents.Location = new System.Drawing.Point(0, 0);
            this.lblDestinationContents.Name = "lblDestinationContents";
            this.lblDestinationContents.Size = new System.Drawing.Size(127, 13);
            this.lblDestinationContents.TabIndex = 0;
            this.lblDestinationContents.Text = "Destination Contents";
            //
            // tlsDestination
            //
            this.tlsDestination.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.tlsDestination.AutoSize = false;
            this.tlsDestination.Dock = System.Windows.Forms.DockStyle.None;
            this.tlsDestination.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsDestination.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbNavigateUp,
            this.tlsDestinationSeparator1,
            this.tsbNewFolder,
            this.tlsDestinationSeparator2,
            this.tsbRefresh});
            this.tlsDestination.Location = new System.Drawing.Point(0, 20);
            this.tlsDestination.Name = "tlsDestination";
            this.tlsDestination.Size = new System.Drawing.Size(420, 25);
            this.tlsDestination.TabIndex = 1;
            this.tlsDestination.Text = "Destination Toolbar";
            //
            // tsbNavigateUp
            //
            this.tsbNavigateUp.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbNavigateUp.Name = "tsbNavigateUp";
            this.tsbNavigateUp.Size = new System.Drawing.Size(26, 22);
            this.tsbNavigateUp.Text = "Up";
            this.tsbNavigateUp.ToolTipText = "Navigate to the parent directory.";
            //
            // tlsDestinationSeparator1
            //
            this.tlsDestinationSeparator1.Name = "tlsDestinationSeparator1";
            this.tlsDestinationSeparator1.Size = new System.Drawing.Size(6, 25);
            //
            // tsbNewFolder
            //
            this.tsbNewFolder.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbNewFolder.Name = "tsbNewFolder";
            this.tsbNewFolder.Size = new System.Drawing.Size(70, 22);
            this.tsbNewFolder.Text = "New Folder";
            this.tsbNewFolder.ToolTipText = "Create a new directory in the selected destination.";
            //
            // tlsDestinationSeparator2
            //
            this.tlsDestinationSeparator2.Name = "tlsDestinationSeparator2";
            this.tlsDestinationSeparator2.Size = new System.Drawing.Size(6, 25);
            //
            // tsbRefresh
            //
            this.tsbRefresh.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRefresh.Name = "tsbRefresh";
            this.tsbRefresh.Size = new System.Drawing.Size(50, 22);
            this.tsbRefresh.Text = "Refresh";
            this.tsbRefresh.ToolTipText = "Refresh the destination contents.";
            //
            // lvwDestinationContents
            //
            this.lvwDestinationContents.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lvwDestinationContents.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colFileName,
            this.colFileType,
            this.colFileSize,
            this.colDateModified});
            this.lvwDestinationContents.ContextMenuStrip = this.cmsDestinationContents;
            this.lvwDestinationContents.FullRowSelect = true;
            this.lvwDestinationContents.HideSelection = false;
            this.lvwDestinationContents.Location = new System.Drawing.Point(0, 50);
            this.lvwDestinationContents.MultiSelect = false;
            this.lvwDestinationContents.Name = "lvwDestinationContents";
            this.lvwDestinationContents.ShowItemToolTips = true;
            this.lvwDestinationContents.Size = new System.Drawing.Size(420, 224);
            this.lvwDestinationContents.TabIndex = 2;
            this.lvwDestinationContents.UseCompatibleStateImageBehavior = false;
            this.lvwDestinationContents.View = System.Windows.Forms.View.Details;
            this.ttpSave.SetToolTip(this.lvwDestinationContents, "Browse the files and directories within the selected destination.");
            //
            // colFileName
            //
            this.colFileName.Text = "Name";
            this.colFileName.Width = 160;
            //
            // colFileType
            //
            this.colFileType.Text = "Type";
            this.colFileType.Width = 65;
            //
            // colFileSize
            //
            this.colFileSize.Text = "Size";
            this.colFileSize.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.colFileSize.Width = 65;
            //
            // colDateModified
            //
            this.colDateModified.Text = "Modified";
            this.colDateModified.Width = 105;
            //
            // lblDocumentInformation
            //
            this.lblDocumentInformation.AutoSize = true;
            this.lblDocumentInformation.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblDocumentInformation.Location = new System.Drawing.Point(0, 0);
            this.lblDocumentInformation.Name = "lblDocumentInformation";
            this.lblDocumentInformation.Size = new System.Drawing.Size(132, 13);
            this.lblDocumentInformation.TabIndex = 0;
            this.lblDocumentInformation.Text = "Document Information";
            //
            // pnlDocumentInformation
            //
            this.pnlDocumentInformation.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlDocumentInformation.AutoScroll = true;
            this.pnlDocumentInformation.BackColor = System.Drawing.SystemColors.Window;
            this.pnlDocumentInformation.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDocumentInformation.Controls.Add(this.lblCurrentDocument);
            this.pnlDocumentInformation.Controls.Add(this.lblInformationSeparator);
            this.pnlDocumentInformation.Controls.Add(this.lblDocumentName);
            this.pnlDocumentInformation.Controls.Add(this.lblDocumentNameValue);
            this.pnlDocumentInformation.Controls.Add(this.lblResourceType);
            this.pnlDocumentInformation.Controls.Add(this.lblResourceTypeValue);
            this.pnlDocumentInformation.Controls.Add(this.lblTargetGame);
            this.pnlDocumentInformation.Controls.Add(this.lblTargetGameValue);
            this.pnlDocumentInformation.Controls.Add(this.lblOriginalSource);
            this.pnlDocumentInformation.Controls.Add(this.txtOriginalSource);
            this.pnlDocumentInformation.Controls.Add(this.lblDocumentStatus);
            this.pnlDocumentInformation.Controls.Add(this.lblDocumentStatusValue);
            this.pnlDocumentInformation.Location = new System.Drawing.Point(0, 20);
            this.pnlDocumentInformation.Name = "pnlDocumentInformation";
            this.pnlDocumentInformation.Size = new System.Drawing.Size(234, 254);
            this.pnlDocumentInformation.TabIndex = 1;
            //
            // lblCurrentDocument
            //
            this.lblCurrentDocument.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCurrentDocument.AutoEllipsis = true;
            this.lblCurrentDocument.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCurrentDocument.ForeColor = System.Drawing.Color.FromArgb(35, 52, 75);
            this.lblCurrentDocument.Location = new System.Drawing.Point(10, 8);
            this.lblCurrentDocument.Name = "lblCurrentDocument";
            this.lblCurrentDocument.Size = new System.Drawing.Size(212, 24);
            this.lblCurrentDocument.TabIndex = 0;
            this.lblCurrentDocument.Text = "Current Document";
            //
            // lblInformationSeparator
            //
            this.lblInformationSeparator.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lblInformationSeparator.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblInformationSeparator.Location = new System.Drawing.Point(10, 36);
            this.lblInformationSeparator.Name = "lblInformationSeparator";
            this.lblInformationSeparator.Size = new System.Drawing.Size(212, 2);
            this.lblInformationSeparator.TabIndex = 1;
            //
            // lblDocumentName
            //
            this.lblDocumentName.AutoSize = true;
            this.lblDocumentName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblDocumentName.Location = new System.Drawing.Point(10, 46);
            this.lblDocumentName.Name = "lblDocumentName";
            this.lblDocumentName.Size = new System.Drawing.Size(99, 13);
            this.lblDocumentName.TabIndex = 2;
            this.lblDocumentName.Text = "Document Name";
            //
            // lblDocumentNameValue
            //
            this.lblDocumentNameValue.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDocumentNameValue.AutoEllipsis = true;
            this.lblDocumentNameValue.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblDocumentNameValue.Location = new System.Drawing.Point(10, 62);
            this.lblDocumentNameValue.Name = "lblDocumentNameValue";
            this.lblDocumentNameValue.Size = new System.Drawing.Size(212, 18);
            this.lblDocumentNameValue.TabIndex = 3;
            this.lblDocumentNameValue.Text = "Not available";
            //
            // lblResourceType
            //
            this.lblResourceType.AutoSize = true;
            this.lblResourceType.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblResourceType.Location = new System.Drawing.Point(10, 84);
            this.lblResourceType.Name = "lblResourceType";
            this.lblResourceType.Size = new System.Drawing.Size(91, 13);
            this.lblResourceType.TabIndex = 4;
            this.lblResourceType.Text = "Resource Type";
            //
            // lblResourceTypeValue
            //
            this.lblResourceTypeValue.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lblResourceTypeValue.AutoEllipsis = true;
            this.lblResourceTypeValue.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblResourceTypeValue.Location = new System.Drawing.Point(10, 100);
            this.lblResourceTypeValue.Name = "lblResourceTypeValue";
            this.lblResourceTypeValue.Size = new System.Drawing.Size(212, 18);
            this.lblResourceTypeValue.TabIndex = 5;
            this.lblResourceTypeValue.Text = "Not available";
            //
            // lblTargetGame
            //
            this.lblTargetGame.AutoSize = true;
            this.lblTargetGame.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblTargetGame.Location = new System.Drawing.Point(10, 122);
            this.lblTargetGame.Name = "lblTargetGame";
            this.lblTargetGame.Size = new System.Drawing.Size(79, 13);
            this.lblTargetGame.TabIndex = 6;
            this.lblTargetGame.Text = "Target Game";
            //
            // lblTargetGameValue
            //
            this.lblTargetGameValue.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTargetGameValue.AutoEllipsis = true;
            this.lblTargetGameValue.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblTargetGameValue.Location = new System.Drawing.Point(10, 138);
            this.lblTargetGameValue.Name = "lblTargetGameValue";
            this.lblTargetGameValue.Size = new System.Drawing.Size(212, 18);
            this.lblTargetGameValue.TabIndex = 7;
            this.lblTargetGameValue.Text = "Not available";
            //
            // lblOriginalSource
            //
            this.lblOriginalSource.AutoSize = true;
            this.lblOriginalSource.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblOriginalSource.Location = new System.Drawing.Point(10, 160);
            this.lblOriginalSource.Name = "lblOriginalSource";
            this.lblOriginalSource.Size = new System.Drawing.Size(94, 13);
            this.lblOriginalSource.TabIndex = 8;
            this.lblOriginalSource.Text = "Original Source";
            //
            // txtOriginalSource
            //
            this.txtOriginalSource.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.txtOriginalSource.BackColor = System.Drawing.SystemColors.Window;
            this.txtOriginalSource.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtOriginalSource.ForeColor = System.Drawing.SystemColors.GrayText;
            this.txtOriginalSource.Location = new System.Drawing.Point(13, 176);
            this.txtOriginalSource.Multiline = true;
            this.txtOriginalSource.Name = "txtOriginalSource";
            this.txtOriginalSource.ReadOnly = true;
            this.txtOriginalSource.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtOriginalSource.Size = new System.Drawing.Size(209, 30);
            this.txtOriginalSource.TabIndex = 9;
            this.txtOriginalSource.Text = "Not available";
            //
            // lblDocumentStatus
            //
            this.lblDocumentStatus.AutoSize = true;
            this.lblDocumentStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblDocumentStatus.Location = new System.Drawing.Point(10, 212);
            this.lblDocumentStatus.Name = "lblDocumentStatus";
            this.lblDocumentStatus.Size = new System.Drawing.Size(104, 13);
            this.lblDocumentStatus.TabIndex = 10;
            this.lblDocumentStatus.Text = "Document Status";
            //
            // lblDocumentStatusValue
            //
            this.lblDocumentStatusValue.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDocumentStatusValue.AutoEllipsis = true;
            this.lblDocumentStatusValue.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblDocumentStatusValue.Location = new System.Drawing.Point(10, 228);
            this.lblDocumentStatusValue.Name = "lblDocumentStatusValue";
            this.lblDocumentStatusValue.Size = new System.Drawing.Size(212, 18);
            this.lblDocumentStatusValue.TabIndex = 11;
            this.lblDocumentStatusValue.Text = "Not available";
            //
            // lblSeparator
            //
            this.lblSeparator.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSeparator.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblSeparator.Location = new System.Drawing.Point(12, 370);
            this.lblSeparator.Name = "lblSeparator";
            this.lblSeparator.Size = new System.Drawing.Size(876, 2);
            this.lblSeparator.TabIndex = 2;
            //
            // lblSaveLocation
            //
            this.lblSaveLocation.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblSaveLocation.AutoSize = true;
            this.lblSaveLocation.Location = new System.Drawing.Point(12, 389);
            this.lblSaveLocation.Name = "lblSaveLocation";
            this.lblSaveLocation.Size = new System.Drawing.Size(79, 13);
            this.lblSaveLocation.TabIndex = 3;
            this.lblSaveLocation.Text = "Save Location:";
            //
            // txtSaveLocation
            //
            this.txtSaveLocation.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSaveLocation.Location = new System.Drawing.Point(115, 386);
            this.txtSaveLocation.Name = "txtSaveLocation";
            this.txtSaveLocation.Size = new System.Drawing.Size(677, 20);
            this.txtSaveLocation.TabIndex = 4;
            this.ttpSave.SetToolTip(this.txtSaveLocation, "Specify the directory in which the document will be saved.");
            //
            // btnBrowseLocation
            //
            this.btnBrowseLocation.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBrowseLocation.Location = new System.Drawing.Point(798, 384);
            this.btnBrowseLocation.Name = "btnBrowseLocation";
            this.btnBrowseLocation.Size = new System.Drawing.Size(90, 24);
            this.btnBrowseLocation.TabIndex = 5;
            this.btnBrowseLocation.Text = "Browse...";
            this.btnBrowseLocation.UseVisualStyleBackColor = true;
            //
            // lblFileName
            //
            this.lblFileName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblFileName.AutoSize = true;
            this.lblFileName.Location = new System.Drawing.Point(12, 417);
            this.lblFileName.Name = "lblFileName";
            this.lblFileName.Size = new System.Drawing.Size(57, 13);
            this.lblFileName.TabIndex = 6;
            this.lblFileName.Text = "File Name:";
            //
            // txtFileName
            //
            this.txtFileName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.txtFileName.Location = new System.Drawing.Point(115, 414);
            this.txtFileName.Name = "txtFileName";
            this.txtFileName.Size = new System.Drawing.Size(773, 20);
            this.txtFileName.TabIndex = 7;
            this.ttpSave.SetToolTip(this.txtFileName, "Specify the name of the saved document.");
            //
            // lblSaveAsType
            //
            this.lblSaveAsType.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblSaveAsType.AutoSize = true;
            this.lblSaveAsType.Location = new System.Drawing.Point(12, 445);
            this.lblSaveAsType.Name = "lblSaveAsType";
            this.lblSaveAsType.Size = new System.Drawing.Size(73, 13);
            this.lblSaveAsType.TabIndex = 8;
            this.lblSaveAsType.Text = "Save as Type:";
            //
            // cboSaveAsType
            //
            this.cboSaveAsType.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.cboSaveAsType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSaveAsType.FormattingEnabled = true;
            this.cboSaveAsType.Items.AddRange(new object[] {
            "Original Document Format"});
            this.cboSaveAsType.Location = new System.Drawing.Point(115, 442);
            this.cboSaveAsType.Name = "cboSaveAsType";
            this.cboSaveAsType.Size = new System.Drawing.Size(773, 21);
            this.cboSaveAsType.TabIndex = 9;
            this.ttpSave.SetToolTip(this.cboSaveAsType, "Select a supported output format for the current document.");
            //
            // chkCreateBackup
            //
            this.chkCreateBackup.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.chkCreateBackup.AutoSize = true;
            this.chkCreateBackup.Checked = true;
            this.chkCreateBackup.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkCreateBackup.Location = new System.Drawing.Point(115, 477);
            this.chkCreateBackup.Name = "chkCreateBackup";
            this.chkCreateBackup.Size = new System.Drawing.Size(152, 17);
            this.chkCreateBackup.TabIndex = 10;
            this.chkCreateBackup.Text = "Create backup if file exists";
            this.chkCreateBackup.UseVisualStyleBackColor = true;
            this.ttpSave.SetToolTip(this.chkCreateBackup, "Create a backup of an existing destination file before overwriting it.");
            //
            // chkAddToProject
            //
            this.chkAddToProject.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.chkAddToProject.AutoSize = true;
            this.chkAddToProject.Location = new System.Drawing.Point(340, 477);
            this.chkAddToProject.Name = "chkAddToProject";
            this.chkAddToProject.Size = new System.Drawing.Size(121, 17);
            this.chkAddToProject.TabIndex = 11;
            this.chkAddToProject.Text = "Add to active project";
            this.chkAddToProject.UseVisualStyleBackColor = true;
            this.ttpSave.SetToolTip(this.chkAddToProject, "Register the successfully saved resource with the active Odyssey project.");
            //
            // chkOpenSavedCopy
            //
            this.chkOpenSavedCopy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.chkOpenSavedCopy.AutoSize = true;
            this.chkOpenSavedCopy.Checked = true;
            this.chkOpenSavedCopy.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkOpenSavedCopy.Location = new System.Drawing.Point(540, 477);
            this.chkOpenSavedCopy.Name = "chkOpenSavedCopy";
            this.chkOpenSavedCopy.Size = new System.Drawing.Size(110, 17);
            this.chkOpenSavedCopy.TabIndex = 12;
            this.chkOpenSavedCopy.Text = "Open saved copy";
            this.chkOpenSavedCopy.UseVisualStyleBackColor = true;
            this.ttpSave.SetToolTip(this.chkOpenSavedCopy, "Continue working with the newly saved document after saving.");
            //
            // btnSaveAs
            //
            this.btnSaveAs.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSaveAs.Location = new System.Drawing.Point(676, 503);
            this.btnSaveAs.Name = "btnSaveAs";
            this.btnSaveAs.Size = new System.Drawing.Size(103, 26);
            this.btnSaveAs.TabIndex = 13;
            this.btnSaveAs.Text = "Save As";
            this.btnSaveAs.UseVisualStyleBackColor = true;
            //
            // btnCancel
            //
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(785, 503);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(103, 26);
            this.btnCancel.TabIndex = 14;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            //
            // fbdSaveLocation
            //
            this.fbdSaveLocation.Description = "Select the destination directory for the saved document.";
            this.fbdSaveLocation.ShowNewFolderButton = true;
            //
            // sfdSaveDocument
            //
            this.sfdSaveDocument.AddExtension = true;
            this.sfdSaveDocument.CheckPathExists = true;
            this.sfdSaveDocument.CreatePrompt = false;
            this.sfdSaveDocument.Filter = "All Files (*.*)|*.*";
            this.sfdSaveDocument.OverwritePrompt = true;
            this.sfdSaveDocument.RestoreDirectory = true;
            this.sfdSaveDocument.Title = "Save Odyssey Document As";
            this.sfdSaveDocument.ValidateNames = true;
            //
            // erpSaveValidation
            //
            this.erpSaveValidation.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.erpSaveValidation.ContainerControl = this;
            //
            // ttpSave
            //
            this.ttpSave.AutoPopDelay = 5000;
            this.ttpSave.InitialDelay = 500;
            this.ttpSave.ReshowDelay = 100;
            this.ttpSave.ShowAlways = true;
            //
            // cmsDestinationContents
            //
            this.cmsDestinationContents.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuDestinationSelect,
            this.mnuDestinationSeparator1,
            this.mnuDestinationNewFolder,
            this.mnuDestinationRefresh,
            this.mnuDestinationSeparator2,
            this.mnuDestinationOpenLocation,
            this.mnuDestinationCopyPath,
            this.mnuDestinationProperties});
            this.cmsDestinationContents.Name = "cmsDestinationContents";
            this.cmsDestinationContents.Size = new System.Drawing.Size(211, 148);
            //
            // mnuDestinationSelect
            //
            this.mnuDestinationSelect.Name = "mnuDestinationSelect";
            this.mnuDestinationSelect.Size = new System.Drawing.Size(210, 22);
            this.mnuDestinationSelect.Text = "Select";
            //
            // mnuDestinationSeparator1
            //
            this.mnuDestinationSeparator1.Name = "mnuDestinationSeparator1";
            this.mnuDestinationSeparator1.Size = new System.Drawing.Size(207, 6);
            //
            // mnuDestinationNewFolder
            //
            this.mnuDestinationNewFolder.Name = "mnuDestinationNewFolder";
            this.mnuDestinationNewFolder.Size = new System.Drawing.Size(210, 22);
            this.mnuDestinationNewFolder.Text = "New Folder...";
            //
            // mnuDestinationRefresh
            //
            this.mnuDestinationRefresh.Name = "mnuDestinationRefresh";
            this.mnuDestinationRefresh.Size = new System.Drawing.Size(210, 22);
            this.mnuDestinationRefresh.Text = "Refresh";
            //
            // mnuDestinationSeparator2
            //
            this.mnuDestinationSeparator2.Name = "mnuDestinationSeparator2";
            this.mnuDestinationSeparator2.Size = new System.Drawing.Size(207, 6);
            //
            // mnuDestinationOpenLocation
            //
            this.mnuDestinationOpenLocation.Name = "mnuDestinationOpenLocation";
            this.mnuDestinationOpenLocation.Size = new System.Drawing.Size(210, 22);
            this.mnuDestinationOpenLocation.Text = "Open File Location";
            //
            // mnuDestinationCopyPath
            //
            this.mnuDestinationCopyPath.Name = "mnuDestinationCopyPath";
            this.mnuDestinationCopyPath.Size = new System.Drawing.Size(210, 22);
            this.mnuDestinationCopyPath.Text = "Copy Path";
            //
            // mnuDestinationProperties
            //
            this.mnuDestinationProperties.Name = "mnuDestinationProperties";
            this.mnuDestinationProperties.Size = new System.Drawing.Size(210, 22);
            this.mnuDestinationProperties.Text = "Properties";
            //
            // OdysseySaveAsDialogue
            //
            this.AcceptButton = this.btnSaveAs;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(900, 540);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSaveAs);
            this.Controls.Add(this.chkOpenSavedCopy);
            this.Controls.Add(this.chkAddToProject);
            this.Controls.Add(this.chkCreateBackup);
            this.Controls.Add(this.cboSaveAsType);
            this.Controls.Add(this.lblSaveAsType);
            this.Controls.Add(this.txtFileName);
            this.Controls.Add(this.lblFileName);
            this.Controls.Add(this.btnBrowseLocation);
            this.Controls.Add(this.txtSaveLocation);
            this.Controls.Add(this.lblSaveLocation);
            this.Controls.Add(this.lblSeparator);
            this.Controls.Add(this.spcDestinations);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(760, 500);
            this.Name = "OdysseySaveAsDialogue";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Odyssey Desktop - Save As";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.spcDestinations.Panel1.ResumeLayout(false);
            this.spcDestinations.Panel1.PerformLayout();
            this.spcDestinations.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcDestinations)).EndInit();
            this.spcDestinations.ResumeLayout(false);
            this.spcContents.Panel1.ResumeLayout(false);
            this.spcContents.Panel1.PerformLayout();
            this.spcContents.Panel2.ResumeLayout(false);
            this.spcContents.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcContents)).EndInit();
            this.spcContents.ResumeLayout(false);
            this.tlsDestination.ResumeLayout(false);
            this.tlsDestination.PerformLayout();
            this.pnlDocumentInformation.ResumeLayout(false);
            this.pnlDocumentInformation.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.erpSaveValidation)).EndInit();
            this.cmsDestinationContents.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblFormTitle;
        private System.Windows.Forms.Label lblFormDescription;
        private System.Windows.Forms.SplitContainer spcDestinations;
        private System.Windows.Forms.Label lblSaveDestination;
        private System.Windows.Forms.TreeView tvwSaveDestinations;
        private System.Windows.Forms.SplitContainer spcContents;
        private System.Windows.Forms.Label lblDestinationContents;
        private System.Windows.Forms.ToolStrip tlsDestination;
        private System.Windows.Forms.ToolStripButton tsbNavigateUp;
        private System.Windows.Forms.ToolStripSeparator tlsDestinationSeparator1;
        private System.Windows.Forms.ToolStripButton tsbNewFolder;
        private System.Windows.Forms.ToolStripSeparator tlsDestinationSeparator2;
        private System.Windows.Forms.ToolStripButton tsbRefresh;
        private System.Windows.Forms.ListView lvwDestinationContents;
        private System.Windows.Forms.ColumnHeader colFileName;
        private System.Windows.Forms.ColumnHeader colFileType;
        private System.Windows.Forms.ColumnHeader colFileSize;
        private System.Windows.Forms.ColumnHeader colDateModified;
        private System.Windows.Forms.Label lblDocumentInformation;
        private System.Windows.Forms.Panel pnlDocumentInformation;
        private System.Windows.Forms.Label lblCurrentDocument;
        private System.Windows.Forms.Label lblInformationSeparator;
        private System.Windows.Forms.Label lblDocumentName;
        private System.Windows.Forms.Label lblDocumentNameValue;
        private System.Windows.Forms.Label lblResourceType;
        private System.Windows.Forms.Label lblResourceTypeValue;
        private System.Windows.Forms.Label lblTargetGame;
        private System.Windows.Forms.Label lblTargetGameValue;
        private System.Windows.Forms.Label lblOriginalSource;
        private System.Windows.Forms.TextBox txtOriginalSource;
        private System.Windows.Forms.Label lblDocumentStatus;
        private System.Windows.Forms.Label lblDocumentStatusValue;
        private System.Windows.Forms.Label lblSeparator;
        private System.Windows.Forms.Label lblSaveLocation;
        private System.Windows.Forms.TextBox txtSaveLocation;
        private System.Windows.Forms.Button btnBrowseLocation;
        private System.Windows.Forms.Label lblFileName;
        private System.Windows.Forms.TextBox txtFileName;
        private System.Windows.Forms.Label lblSaveAsType;
        private System.Windows.Forms.ComboBox cboSaveAsType;
        private System.Windows.Forms.CheckBox chkCreateBackup;
        private System.Windows.Forms.CheckBox chkAddToProject;
        private System.Windows.Forms.CheckBox chkOpenSavedCopy;
        private System.Windows.Forms.Button btnSaveAs;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.FolderBrowserDialog fbdSaveLocation;
        private System.Windows.Forms.SaveFileDialog sfdSaveDocument;
        private System.Windows.Forms.ErrorProvider erpSaveValidation;
        private System.Windows.Forms.ToolTip ttpSave;
        private System.Windows.Forms.ContextMenuStrip cmsDestinationContents;
        private System.Windows.Forms.ToolStripMenuItem mnuDestinationSelect;
        private System.Windows.Forms.ToolStripSeparator mnuDestinationSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuDestinationNewFolder;
        private System.Windows.Forms.ToolStripMenuItem mnuDestinationRefresh;
        private System.Windows.Forms.ToolStripSeparator mnuDestinationSeparator2;
        private System.Windows.Forms.ToolStripMenuItem mnuDestinationOpenLocation;
        private System.Windows.Forms.ToolStripMenuItem mnuDestinationCopyPath;
        private System.Windows.Forms.ToolStripMenuItem mnuDestinationProperties;
    }
}
