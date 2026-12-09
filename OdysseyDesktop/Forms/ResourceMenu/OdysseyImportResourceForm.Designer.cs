
namespace OdysseyDesktop.Forms.ResourceMenu
{
    partial class OdysseyImportResourceForm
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
            this.grpDestination = new System.Windows.Forms.GroupBox();
            this.lblTargetGame = new System.Windows.Forms.Label();
            this.cboTargetGame = new System.Windows.Forms.ComboBox();
            this.lblDestinationType = new System.Windows.Forms.Label();
            this.cboDestinationType = new System.Windows.Forms.ComboBox();
            this.lblDestinationPath = new System.Windows.Forms.Label();
            this.txtDestinationPath = new System.Windows.Forms.TextBox();
            this.btnBrowseDestination = new System.Windows.Forms.Button();
            this.lblImportQueue = new System.Windows.Forms.Label();
            this.tlsImportQueue = new System.Windows.Forms.ToolStrip();
            this.tsbAddFiles = new System.Windows.Forms.ToolStripButton();
            this.tsbAddDirectory = new System.Windows.Forms.ToolStripButton();
            this.tlsSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbRemoveSelected = new System.Windows.Forms.ToolStripButton();
            this.tsbClearAll = new System.Windows.Forms.ToolStripButton();
            this.tlsSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbValidateResources = new System.Windows.Forms.ToolStripButton();
            this.spcImportWorkspace = new System.Windows.Forms.SplitContainer();
            this.lvwImportQueue = new System.Windows.Forms.ListView();
            this.colResourceName = new System.Windows.Forms.ColumnHeader();
            this.colResourceType = new System.Windows.Forms.ColumnHeader();
            this.colResourceSize = new System.Windows.Forms.ColumnHeader();
            this.colDestination = new System.Windows.Forms.ColumnHeader();
            this.colResourceStatus = new System.Windows.Forms.ColumnHeader();
            this.colSourcePath = new System.Windows.Forms.ColumnHeader();
            this.grpImportOptions = new System.Windows.Forms.GroupBox();
            this.chkValidateResources = new System.Windows.Forms.CheckBox();
            this.chkOrganiseByType = new System.Windows.Forms.CheckBox();
            this.chkIncludeSubdirectories = new System.Windows.Forms.CheckBox();
            this.chkPreserveDirectoryStructure = new System.Windows.Forms.CheckBox();
            this.chkBackupExisting = new System.Windows.Forms.CheckBox();
            this.chkSkipUnsupported = new System.Windows.Forms.CheckBox();
            this.lblConflictResolution = new System.Windows.Forms.Label();
            this.cboConflictResolution = new System.Windows.Forms.ComboBox();
            this.lblImportLog = new System.Windows.Forms.Label();
            this.rtbImportLog = new System.Windows.Forms.RichTextBox();
            this.lblSeparator = new System.Windows.Forms.Label();
            this.lblImportStatus = new System.Windows.Forms.Label();
            this.prgImport = new System.Windows.Forms.ProgressBar();
            this.btnImportResources = new System.Windows.Forms.Button();
            this.btnStopImport = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.cmsImportQueue = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuQueueCheckSelected = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQueueUncheckSelected = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQueueSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuQueueSelectAll = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQueueCheckAll = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQueueUncheckAll = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQueueSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuQueueValidate = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQueueRemove = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQueueSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuQueueOpenLocation = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQueueCopyPath = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQueueProperties = new System.Windows.Forms.ToolStripMenuItem();
            this.ofdImportResources = new System.Windows.Forms.OpenFileDialog();
            this.fbdSourceDirectory = new System.Windows.Forms.FolderBrowserDialog();
            this.fbdDestinationDirectory = new System.Windows.Forms.FolderBrowserDialog();
            this.erpImport = new System.Windows.Forms.ErrorProvider(this.components);
            this.ttpImport = new System.Windows.Forms.ToolTip(this.components);
            this.bgwResourceImport = new System.ComponentModel.BackgroundWorker();
            this.components.Add(this.ofdImportResources);
            this.components.Add(this.fbdSourceDirectory);
            this.components.Add(this.fbdDestinationDirectory);
            this.components.Add(this.bgwResourceImport);
            this.pnlHeader.SuspendLayout();
            this.grpDestination.SuspendLayout();
            this.tlsImportQueue.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcImportWorkspace)).BeginInit();
            this.spcImportWorkspace.Panel1.SuspendLayout();
            this.spcImportWorkspace.Panel2.SuspendLayout();
            this.spcImportWorkspace.SuspendLayout();
            this.grpImportOptions.SuspendLayout();
            this.cmsImportQueue.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.erpImport)).BeginInit();
            this.SuspendLayout();
            //
            // pnlHeader
            //
            this.pnlHeader.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.pnlHeader.BackColor = System.Drawing.SystemColors.Window;
            this.pnlHeader.Controls.Add(this.lblFormTitle);
            this.pnlHeader.Controls.Add(this.lblFormDescription);
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1000, 72);
            this.pnlHeader.TabIndex = 0;
            //
            // lblFormTitle
            //
            this.lblFormTitle.AutoSize = true;
            this.lblFormTitle.Font = new System.Drawing.Font(
                "Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblFormTitle.ForeColor = System.Drawing.Color.FromArgb(35, 52, 75);
            this.lblFormTitle.Location = new System.Drawing.Point(12, 8);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.TabIndex = 0;
            this.lblFormTitle.Text = "Import Game Resources";
            //
            // lblFormDescription
            //
            this.lblFormDescription.AutoSize = true;
            this.lblFormDescription.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblFormDescription.Location = new System.Drawing.Point(15, 45);
            this.lblFormDescription.Name = "lblFormDescription";
            this.lblFormDescription.TabIndex = 1;
            this.lblFormDescription.Text =
                "Import external resources into a project, game installation or resource directory.";
            //
            // grpDestination
            //
            this.grpDestination.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.grpDestination.Controls.Add(this.lblTargetGame);
            this.grpDestination.Controls.Add(this.cboTargetGame);
            this.grpDestination.Controls.Add(this.lblDestinationType);
            this.grpDestination.Controls.Add(this.cboDestinationType);
            this.grpDestination.Controls.Add(this.lblDestinationPath);
            this.grpDestination.Controls.Add(this.txtDestinationPath);
            this.grpDestination.Controls.Add(this.btnBrowseDestination);
            this.grpDestination.Location = new System.Drawing.Point(12, 84);
            this.grpDestination.Name = "grpDestination";
            this.grpDestination.Size = new System.Drawing.Size(976, 112);
            this.grpDestination.TabIndex = 1;
            this.grpDestination.TabStop = false;
            this.grpDestination.Text = "Import Destination";
            //
            // lblTargetGame
            //
            this.lblTargetGame.AutoSize = true;
            this.lblTargetGame.Location = new System.Drawing.Point(12, 23);
            this.lblTargetGame.Name = "lblTargetGame";
            this.lblTargetGame.TabIndex = 0;
            this.lblTargetGame.Text = "Target Game:";
            //
            // cboTargetGame
            //
            this.cboTargetGame.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.cboTargetGame.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTargetGame.FormattingEnabled = true;
            this.cboTargetGame.Items.AddRange(new object[] {
                "Select a target game...",
                "Star Wars: Knights of the Old Republic",
                "Star Wars: Knights of the Old Republic II - The Sith Lords"});
            this.cboTargetGame.Location = new System.Drawing.Point(132, 20);
            this.cboTargetGame.Name = "cboTargetGame";
            this.cboTargetGame.Size = new System.Drawing.Size(830, 21);
            this.cboTargetGame.TabIndex = 1;
            //
            // lblDestinationType
            //
            this.lblDestinationType.AutoSize = true;
            this.lblDestinationType.Location = new System.Drawing.Point(12, 53);
            this.lblDestinationType.Name = "lblDestinationType";
            this.lblDestinationType.TabIndex = 2;
            this.lblDestinationType.Text = "Destination Type:";
            //
            // cboDestinationType
            //
            this.cboDestinationType.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.cboDestinationType.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDestinationType.FormattingEnabled = true;
            this.cboDestinationType.Items.AddRange(new object[] {
                "Current Project",
                "Game Override Directory",
                "Game Modules Directory",
                "Custom Resource Directory",
                "Resource Archive"});
            this.cboDestinationType.Location = new System.Drawing.Point(132, 50);
            this.cboDestinationType.Name = "cboDestinationType";
            this.cboDestinationType.Size = new System.Drawing.Size(830, 21);
            this.cboDestinationType.TabIndex = 3;
            //
            // lblDestinationPath
            //
            this.lblDestinationPath.AutoSize = true;
            this.lblDestinationPath.Location = new System.Drawing.Point(12, 83);
            this.lblDestinationPath.Name = "lblDestinationPath";
            this.lblDestinationPath.TabIndex = 4;
            this.lblDestinationPath.Text = "Destination Path:";
            //
            // txtDestinationPath
            //
            this.txtDestinationPath.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.txtDestinationPath.Location = new System.Drawing.Point(132, 80);
            this.txtDestinationPath.Name = "txtDestinationPath";
            this.txtDestinationPath.Size = new System.Drawing.Size(722, 20);
            this.txtDestinationPath.TabIndex = 5;
            //
            // btnBrowseDestination
            //
            this.btnBrowseDestination.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right));
            this.btnBrowseDestination.Location = new System.Drawing.Point(862, 78);
            this.btnBrowseDestination.Name = "btnBrowseDestination";
            this.btnBrowseDestination.Size = new System.Drawing.Size(100, 24);
            this.btnBrowseDestination.TabIndex = 6;
            this.btnBrowseDestination.Text = "Browse...";
            this.btnBrowseDestination.UseVisualStyleBackColor = true;
            //
            // lblImportQueue
            //
            this.lblImportQueue.AutoSize = true;
            this.lblImportQueue.Font = new System.Drawing.Font(
                "Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblImportQueue.Location = new System.Drawing.Point(12, 208);
            this.lblImportQueue.Name = "lblImportQueue";
            this.lblImportQueue.TabIndex = 2;
            this.lblImportQueue.Text = "Resources to Import";
            //
            // tlsImportQueue
            //
            this.tlsImportQueue.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.tlsImportQueue.AutoSize = false;
            this.tlsImportQueue.Dock = System.Windows.Forms.DockStyle.None;
            this.tlsImportQueue.GripStyle =
                System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsImportQueue.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[] {
                    this.tsbAddFiles,
                    this.tsbAddDirectory,
                    this.tlsSeparator1,
                    this.tsbRemoveSelected,
                    this.tsbClearAll,
                    this.tlsSeparator2,
                    this.tsbValidateResources});
            this.tlsImportQueue.Location = new System.Drawing.Point(12, 228);
            this.tlsImportQueue.Name = "tlsImportQueue";
            this.tlsImportQueue.Size = new System.Drawing.Size(976, 27);
            this.tlsImportQueue.TabIndex = 3;
            this.tlsImportQueue.Text = "Import Queue Toolbar";
            //
            // tsbAddFiles
            //
            this.tsbAddFiles.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbAddFiles.Name = "tsbAddFiles";
            this.tsbAddFiles.Size = new System.Drawing.Size(70, 24);
            this.tsbAddFiles.Text = "Add Files...";
            this.tsbAddFiles.ToolTipText =
                "Add individual resource files to the import queue.";
            //
            // tsbAddDirectory
            //
            this.tsbAddDirectory.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbAddDirectory.Name = "tsbAddDirectory";
            this.tsbAddDirectory.Size = new System.Drawing.Size(95, 24);
            this.tsbAddDirectory.Text = "Add Directory...";
            this.tsbAddDirectory.ToolTipText =
                "Add resources from an existing directory.";
            //
            // tlsSeparator1
            //
            this.tlsSeparator1.Name = "tlsSeparator1";
            this.tlsSeparator1.Size = new System.Drawing.Size(6, 27);
            //
            // tsbRemoveSelected
            //
            this.tsbRemoveSelected.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRemoveSelected.Name = "tsbRemoveSelected";
            this.tsbRemoveSelected.Size = new System.Drawing.Size(110, 24);
            this.tsbRemoveSelected.Text = "Remove Selected";
            this.tsbRemoveSelected.ToolTipText =
                "Remove selected entries from the import queue.";
            //
            // tsbClearAll
            //
            this.tsbClearAll.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbClearAll.Name = "tsbClearAll";
            this.tsbClearAll.Size = new System.Drawing.Size(55, 24);
            this.tsbClearAll.Text = "Clear All";
            this.tsbClearAll.ToolTipText =
                "Remove all entries from the import queue.";
            //
            // tlsSeparator2
            //
            this.tlsSeparator2.Name = "tlsSeparator2";
            this.tlsSeparator2.Size = new System.Drawing.Size(6, 27);
            //
            // tsbValidateResources
            //
            this.tsbValidateResources.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbValidateResources.Name = "tsbValidateResources";
            this.tsbValidateResources.Size = new System.Drawing.Size(110, 24);
            this.tsbValidateResources.Text = "Validate Resources";
            this.tsbValidateResources.ToolTipText =
                "Validate queued resources before importing.";
            //
            // spcImportWorkspace
            //
            this.spcImportWorkspace.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.spcImportWorkspace.FixedPanel =
                System.Windows.Forms.FixedPanel.None;
            this.spcImportWorkspace.IsSplitterFixed = false;
            this.spcImportWorkspace.Location = new System.Drawing.Point(12, 255);
            this.spcImportWorkspace.Name = "spcImportWorkspace";
            //
            // spcImportWorkspace.Panel1
            //
            this.spcImportWorkspace.Panel1.Controls.Add(this.lvwImportQueue);
            //
            // spcImportWorkspace.Panel2
            //
            this.spcImportWorkspace.Panel2.Controls.Add(this.grpImportOptions);
            this.spcImportWorkspace.Size = new System.Drawing.Size(976, 338);
            this.spcImportWorkspace.SplitterWidth = 6;
            this.spcImportWorkspace.SplitterDistance = 696;
            this.spcImportWorkspace.Panel1MinSize = 350;
            this.spcImportWorkspace.Panel2MinSize = 240;
            this.spcImportWorkspace.TabIndex = 4;
            //
            // lvwImportQueue
            //
            this.lvwImportQueue.AllowColumnReorder = true;
            this.lvwImportQueue.CheckBoxes = true;
            this.lvwImportQueue.Columns.AddRange(
                new System.Windows.Forms.ColumnHeader[] {
                    this.colResourceName,
                    this.colResourceType,
                    this.colResourceSize,
                    this.colDestination,
                    this.colResourceStatus,
                    this.colSourcePath});
            this.lvwImportQueue.ContextMenuStrip = this.cmsImportQueue;
            this.lvwImportQueue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwImportQueue.FullRowSelect = true;
            this.lvwImportQueue.GridLines = false;
            this.lvwImportQueue.HideSelection = false;
            this.lvwImportQueue.Location = new System.Drawing.Point(0, 0);
            this.lvwImportQueue.MultiSelect = true;
            this.lvwImportQueue.Name = "lvwImportQueue";
            this.lvwImportQueue.ShowItemToolTips = true;
            this.lvwImportQueue.Size = new System.Drawing.Size(696, 338);
            this.lvwImportQueue.TabIndex = 0;
            this.lvwImportQueue.UseCompatibleStateImageBehavior = false;
            this.lvwImportQueue.View = System.Windows.Forms.View.Details;
            //
            // colResourceName
            //
            this.colResourceName.Text = "Resource Name";
            this.colResourceName.Width = 190;
            //
            // colResourceType
            //
            this.colResourceType.Text = "Type";
            this.colResourceType.Width = 65;
            //
            // colResourceSize
            //
            this.colResourceSize.Text = "Size";
            this.colResourceSize.TextAlign =
                System.Windows.Forms.HorizontalAlignment.Right;
            this.colResourceSize.Width = 80;
            //
            // colDestination
            //
            this.colDestination.Text = "Destination";
            this.colDestination.Width = 160;
            //
            // colResourceStatus
            //
            this.colResourceStatus.Text = "Status";
            this.colResourceStatus.Width = 130;
            //
            // colSourcePath
            //
            this.colSourcePath.Text = "Source Path";
            this.colSourcePath.Width = 300;
            //
            // grpImportOptions
            //
            this.grpImportOptions.Controls.Add(this.chkValidateResources);
            this.grpImportOptions.Controls.Add(this.chkOrganiseByType);
            this.grpImportOptions.Controls.Add(this.chkIncludeSubdirectories);
            this.grpImportOptions.Controls.Add(this.chkPreserveDirectoryStructure);
            this.grpImportOptions.Controls.Add(this.chkBackupExisting);
            this.grpImportOptions.Controls.Add(this.chkSkipUnsupported);
            this.grpImportOptions.Controls.Add(this.lblConflictResolution);
            this.grpImportOptions.Controls.Add(this.cboConflictResolution);
            this.grpImportOptions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpImportOptions.Location = new System.Drawing.Point(0, 0);
            this.grpImportOptions.Name = "grpImportOptions";
            this.grpImportOptions.Size = new System.Drawing.Size(274, 338);
            this.grpImportOptions.TabIndex = 0;
            this.grpImportOptions.TabStop = false;
            this.grpImportOptions.Text = "Import Options";
            //
            // chkValidateResources
            //
            this.chkValidateResources.AutoSize = true;
            this.chkValidateResources.Checked = true;
            this.chkValidateResources.CheckState =
                System.Windows.Forms.CheckState.Checked;
            this.chkValidateResources.Location = new System.Drawing.Point(12, 22);
            this.chkValidateResources.Name = "chkValidateResources";
            this.chkValidateResources.TabIndex = 0;
            this.chkValidateResources.Text = "Validate resource formats";
            this.chkValidateResources.UseVisualStyleBackColor = true;
            //
            // chkOrganiseByType
            //
            this.chkOrganiseByType.AutoSize = true;
            this.chkOrganiseByType.Checked = true;
            this.chkOrganiseByType.CheckState =
                System.Windows.Forms.CheckState.Checked;
            this.chkOrganiseByType.Location = new System.Drawing.Point(12, 46);
            this.chkOrganiseByType.Name = "chkOrganiseByType";
            this.chkOrganiseByType.TabIndex = 1;
            this.chkOrganiseByType.Text = "Organise by resource type";
            this.chkOrganiseByType.UseVisualStyleBackColor = true;
            //
            // chkIncludeSubdirectories
            //
            this.chkIncludeSubdirectories.AutoSize = true;
            this.chkIncludeSubdirectories.Checked = true;
            this.chkIncludeSubdirectories.CheckState =
                System.Windows.Forms.CheckState.Checked;
            this.chkIncludeSubdirectories.Location = new System.Drawing.Point(12, 70);
            this.chkIncludeSubdirectories.Name = "chkIncludeSubdirectories";
            this.chkIncludeSubdirectories.TabIndex = 2;
            this.chkIncludeSubdirectories.Text = "Include subdirectories";
            this.chkIncludeSubdirectories.UseVisualStyleBackColor = true;
            //
            // chkPreserveDirectoryStructure
            //
            this.chkPreserveDirectoryStructure.AutoSize = true;
            this.chkPreserveDirectoryStructure.Location =
                new System.Drawing.Point(12, 94);
            this.chkPreserveDirectoryStructure.Name =
                "chkPreserveDirectoryStructure";
            this.chkPreserveDirectoryStructure.TabIndex = 3;
            this.chkPreserveDirectoryStructure.Text =
                "Preserve directory structure";
            this.chkPreserveDirectoryStructure.UseVisualStyleBackColor = true;
            //
            // chkBackupExisting
            //
            this.chkBackupExisting.AutoSize = true;
            this.chkBackupExisting.Checked = true;
            this.chkBackupExisting.CheckState =
                System.Windows.Forms.CheckState.Checked;
            this.chkBackupExisting.Location = new System.Drawing.Point(12, 118);
            this.chkBackupExisting.Name = "chkBackupExisting";
            this.chkBackupExisting.TabIndex = 4;
            this.chkBackupExisting.Text = "Back up existing resources";
            this.chkBackupExisting.UseVisualStyleBackColor = true;
            //
            // chkSkipUnsupported
            //
            this.chkSkipUnsupported.AutoSize = true;
            this.chkSkipUnsupported.Checked = true;
            this.chkSkipUnsupported.CheckState =
                System.Windows.Forms.CheckState.Checked;
            this.chkSkipUnsupported.Location = new System.Drawing.Point(12, 142);
            this.chkSkipUnsupported.Name = "chkSkipUnsupported";
            this.chkSkipUnsupported.TabIndex = 5;
            this.chkSkipUnsupported.Text = "Skip unsupported resources";
            this.chkSkipUnsupported.UseVisualStyleBackColor = true;
            //
            // lblConflictResolution
            //
            this.lblConflictResolution.AutoSize = true;
            this.lblConflictResolution.Location = new System.Drawing.Point(12, 181);
            this.lblConflictResolution.Name = "lblConflictResolution";
            this.lblConflictResolution.TabIndex = 6;
            this.lblConflictResolution.Text = "Existing resource conflicts:";
            //
            // cboConflictResolution
            //
            this.cboConflictResolution.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.cboConflictResolution.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboConflictResolution.FormattingEnabled = true;
            this.cboConflictResolution.Items.AddRange(new object[] {
                "Ask before replacing",
                "Skip existing resources",
                "Replace existing resources",
                "Rename incoming resources",
                "Abort import on conflict"});
            this.cboConflictResolution.Location = new System.Drawing.Point(12, 200);
            this.cboConflictResolution.Name = "cboConflictResolution";
            this.cboConflictResolution.Size = new System.Drawing.Size(250, 21);
            this.cboConflictResolution.TabIndex = 7;
            //
            // lblImportLog
            //
            this.lblImportLog.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left));
            this.lblImportLog.AutoSize = true;
            this.lblImportLog.Font = new System.Drawing.Font(
                "Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblImportLog.Location = new System.Drawing.Point(12, 602);
            this.lblImportLog.Name = "lblImportLog";
            this.lblImportLog.TabIndex = 5;
            this.lblImportLog.Text = "Import Log";
            //
            // rtbImportLog
            //
            this.rtbImportLog.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.rtbImportLog.BackColor = System.Drawing.SystemColors.Window;
            this.rtbImportLog.BorderStyle =
                System.Windows.Forms.BorderStyle.FixedSingle;
            this.rtbImportLog.DetectUrls = false;
            this.rtbImportLog.Font = new System.Drawing.Font("Consolas", 9F);
            this.rtbImportLog.Location = new System.Drawing.Point(12, 620);
            this.rtbImportLog.Name = "rtbImportLog";
            this.rtbImportLog.ReadOnly = true;
            this.rtbImportLog.ScrollBars =
                System.Windows.Forms.RichTextBoxScrollBars.Both;
            this.rtbImportLog.Size = new System.Drawing.Size(976, 104);
            this.rtbImportLog.TabIndex = 6;
            this.rtbImportLog.Text = "Odyssey Resource Importer - Ready.";
            this.rtbImportLog.WordWrap = false;
            //
            // lblSeparator
            //
            this.lblSeparator.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.lblSeparator.BorderStyle =
                System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblSeparator.Location = new System.Drawing.Point(12, 734);
            this.lblSeparator.Name = "lblSeparator";
            this.lblSeparator.Size = new System.Drawing.Size(976, 2);
            this.lblSeparator.TabIndex = 7;
            //
            // lblImportStatus
            //
            this.lblImportStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.lblImportStatus.AutoEllipsis = true;
            this.lblImportStatus.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblImportStatus.Location = new System.Drawing.Point(12, 742);
            this.lblImportStatus.Name = "lblImportStatus";
            this.lblImportStatus.Size = new System.Drawing.Size(580, 15);
            this.lblImportStatus.TabIndex = 8;
            this.lblImportStatus.Text =
                "Resources: 0 | Selected: 0 | Conflicts: 0";
            //
            // prgImport
            //
            this.prgImport.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left));
            this.prgImport.Location = new System.Drawing.Point(12, 761);
            this.prgImport.Name = "prgImport";
            this.prgImport.Size = new System.Drawing.Size(320, 13);
            this.prgImport.Style =
                System.Windows.Forms.ProgressBarStyle.Continuous;
            this.prgImport.TabIndex = 9;
            //
            // btnImportResources
            //
            this.btnImportResources.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Right));
            this.btnImportResources.Location = new System.Drawing.Point(602, 742);
            this.btnImportResources.Name = "btnImportResources";
            this.btnImportResources.Size = new System.Drawing.Size(126, 28);
            this.btnImportResources.TabIndex = 10;
            this.btnImportResources.Text = "Import Resources";
            this.btnImportResources.UseVisualStyleBackColor = true;
            //
            // btnStopImport
            //
            this.btnStopImport.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Right));
            this.btnStopImport.Enabled = false;
            this.btnStopImport.Location = new System.Drawing.Point(734, 742);
            this.btnStopImport.Name = "btnStopImport";
            this.btnStopImport.Size = new System.Drawing.Size(126, 28);
            this.btnStopImport.TabIndex = 11;
            this.btnStopImport.Text = "Stop Import";
            this.btnStopImport.UseVisualStyleBackColor = true;
            //
            // btnClose
            //
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Right));
            this.btnClose.DialogResult =
                System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.Location = new System.Drawing.Point(866, 742);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(122, 28);
            this.btnClose.TabIndex = 12;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            //
            // cmsImportQueue
            //
            this.cmsImportQueue.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[] {
                    this.mnuQueueCheckSelected,
                    this.mnuQueueUncheckSelected,
                    this.mnuQueueSeparator1,
                    this.mnuQueueSelectAll,
                    this.mnuQueueCheckAll,
                    this.mnuQueueUncheckAll,
                    this.mnuQueueSeparator2,
                    this.mnuQueueValidate,
                    this.mnuQueueRemove,
                    this.mnuQueueSeparator3,
                    this.mnuQueueOpenLocation,
                    this.mnuQueueCopyPath,
                    this.mnuQueueProperties});
            this.cmsImportQueue.Name = "cmsImportQueue";
            this.cmsImportQueue.Size = new System.Drawing.Size(221, 236);
            //
            // mnuQueueCheckSelected
            //
            this.mnuQueueCheckSelected.Name = "mnuQueueCheckSelected";
            this.mnuQueueCheckSelected.Size = new System.Drawing.Size(220, 22);
            this.mnuQueueCheckSelected.Text = "Check Selected";
            //
            // mnuQueueUncheckSelected
            //
            this.mnuQueueUncheckSelected.Name = "mnuQueueUncheckSelected";
            this.mnuQueueUncheckSelected.Size = new System.Drawing.Size(220, 22);
            this.mnuQueueUncheckSelected.Text = "Uncheck Selected";
            //
            // mnuQueueSeparator1
            //
            this.mnuQueueSeparator1.Name = "mnuQueueSeparator1";
            this.mnuQueueSeparator1.Size = new System.Drawing.Size(217, 6);
            //
            // mnuQueueSelectAll
            //
            this.mnuQueueSelectAll.Name = "mnuQueueSelectAll";
            this.mnuQueueSelectAll.Size = new System.Drawing.Size(220, 22);
            this.mnuQueueSelectAll.Text = "Select All";
            //
            // mnuQueueCheckAll
            //
            this.mnuQueueCheckAll.Name = "mnuQueueCheckAll";
            this.mnuQueueCheckAll.Size = new System.Drawing.Size(220, 22);
            this.mnuQueueCheckAll.Text = "Check All";
            //
            // mnuQueueUncheckAll
            //
            this.mnuQueueUncheckAll.Name = "mnuQueueUncheckAll";
            this.mnuQueueUncheckAll.Size = new System.Drawing.Size(220, 22);
            this.mnuQueueUncheckAll.Text = "Uncheck All";
            //
            // mnuQueueSeparator2
            //
            this.mnuQueueSeparator2.Name = "mnuQueueSeparator2";
            this.mnuQueueSeparator2.Size = new System.Drawing.Size(217, 6);
            //
            // mnuQueueValidate
            //
            this.mnuQueueValidate.Name = "mnuQueueValidate";
            this.mnuQueueValidate.Size = new System.Drawing.Size(220, 22);
            this.mnuQueueValidate.Text = "Validate Selected Resources";
            //
            // mnuQueueRemove
            //
            this.mnuQueueRemove.Name = "mnuQueueRemove";
            this.mnuQueueRemove.Size = new System.Drawing.Size(220, 22);
            this.mnuQueueRemove.Text = "Remove from Queue";
            //
            // mnuQueueSeparator3
            //
            this.mnuQueueSeparator3.Name = "mnuQueueSeparator3";
            this.mnuQueueSeparator3.Size = new System.Drawing.Size(217, 6);
            //
            // mnuQueueOpenLocation
            //
            this.mnuQueueOpenLocation.Name = "mnuQueueOpenLocation";
            this.mnuQueueOpenLocation.Size = new System.Drawing.Size(220, 22);
            this.mnuQueueOpenLocation.Text = "Open Source Location";
            //
            // mnuQueueCopyPath
            //
            this.mnuQueueCopyPath.Name = "mnuQueueCopyPath";
            this.mnuQueueCopyPath.Size = new System.Drawing.Size(220, 22);
            this.mnuQueueCopyPath.Text = "Copy Source Path";
            //
            // mnuQueueProperties
            //
            this.mnuQueueProperties.Name = "mnuQueueProperties";
            this.mnuQueueProperties.Size = new System.Drawing.Size(220, 22);
            this.mnuQueueProperties.Text = "Resource Properties";
            //
            // ofdImportResources
            //
            this.ofdImportResources.AddExtension = false;
            this.ofdImportResources.CheckFileExists = true;
            this.ofdImportResources.CheckPathExists = true;
            this.ofdImportResources.DereferenceLinks = true;
            this.ofdImportResources.Filter =
                "All Files (*.*)|*.*|" +
                "Game Resources|" +
                "*.2da;*.are;*.dlg;*.gff;*.git;*.gui;*.ifo;*.jrl;" +
                "*.lip;*.lyt;*.mdl;*.mdx;*.ncs;*.nss;*.pth;" +
                "*.ssf;*.tlk;*.tpc;*.txi;*.utc;*.utd;*.ute;" +
                "*.uti;*.utm;*.utp;*.uts;*.utt;*.utw;*.vis;*.wok;*.dwk;*.pwk|" +
                "Resource Archives (*.erf;*.rim;*.mod;*.sav)|" +
                "*.erf;*.rim;*.mod;*.sav|" +
                "Models (*.mdl;*.mdx)|*.mdl;*.mdx|" +
                "Textures (*.tga;*.tpc;*.txi;*.dds)|" +
                "*.tga;*.tpc;*.txi;*.dds|" +
                "Scripts (*.nss;*.ncs)|*.nss;*.ncs|" +
                "Audio Resources (*.wav;*.mp3)|*.wav;*.mp3|" +
                "Walkmeshes (*.wok;*.dwk;*.pwk)|*.wok;*.dwk;*.pwk|" +
                "Dialogue Resources (*.dlg;*.tlk)|*.dlg;*.tlk";
            this.ofdImportResources.Multiselect = true;
            this.ofdImportResources.RestoreDirectory = true;
            this.ofdImportResources.Title = "Select Resources to Import";
            this.ofdImportResources.ValidateNames = true;
            //
            // fbdSourceDirectory
            //
            this.fbdSourceDirectory.Description =
                "Select a directory containing resources to import.";
            this.fbdSourceDirectory.ShowNewFolderButton = false;
            //
            // fbdDestinationDirectory
            //
            this.fbdDestinationDirectory.Description =
                "Select the destination directory for imported resources.";
            this.fbdDestinationDirectory.ShowNewFolderButton = true;
            //
            // erpImport
            //
            this.erpImport.BlinkStyle =
                System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.erpImport.ContainerControl = this;
            //
            // ttpImport
            //
            this.ttpImport.AutoPopDelay = 5000;
            this.ttpImport.InitialDelay = 500;
            this.ttpImport.ReshowDelay = 100;
            this.ttpImport.ShowAlways = true;
            this.ttpImport.SetToolTip(
                this.cboTargetGame,
                "Select the game for which the resources are intended.");
            this.ttpImport.SetToolTip(
                this.cboDestinationType,
                "Select the type of destination to receive imported resources.");
            this.ttpImport.SetToolTip(
                this.txtDestinationPath,
                "Specify the destination path for imported resources.");
            this.ttpImport.SetToolTip(
                this.btnBrowseDestination,
                "Browse for an import destination.");
            this.ttpImport.SetToolTip(
                this.lvwImportQueue,
                "Check the resources to include in the import operation.");
            this.ttpImport.SetToolTip(
                this.chkValidateResources,
                "Validate resource formats and compatibility before importing.");
            this.ttpImport.SetToolTip(
                this.chkOrganiseByType,
                "Organise imported resources into appropriate resource directories.");
            this.ttpImport.SetToolTip(
                this.chkIncludeSubdirectories,
                "Include resources contained in nested source directories.");
            this.ttpImport.SetToolTip(
                this.chkPreserveDirectoryStructure,
                "Preserve the relative directory structure of imported resources.");
            this.ttpImport.SetToolTip(
                this.chkBackupExisting,
                "Create backups before replacing existing destination resources.");
            this.ttpImport.SetToolTip(
                this.chkSkipUnsupported,
                "Skip resources that are unsupported by the selected import operation.");
            this.ttpImport.SetToolTip(
                this.cboConflictResolution,
                "Specify how existing destination resource conflicts are handled.");
            this.ttpImport.SetToolTip(
                this.rtbImportLog,
                "Displays import progress, warnings, errors and completed operations.");
            this.ttpImport.SetToolTip(
                this.btnImportResources,
                "Import all checked resources into the selected destination.");
            this.ttpImport.SetToolTip(
                this.btnStopImport,
                "Request cancellation of the current import operation.");
            //
            // bgwResourceImport
            //
            this.bgwResourceImport.WorkerReportsProgress = true;
            this.bgwResourceImport.WorkerSupportsCancellation = true;
            //
            // OdysseyImportResourceForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(1000, 780);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnStopImport);
            this.Controls.Add(this.btnImportResources);
            this.Controls.Add(this.prgImport);
            this.Controls.Add(this.lblImportStatus);
            this.Controls.Add(this.lblSeparator);
            this.Controls.Add(this.rtbImportLog);
            this.Controls.Add(this.lblImportLog);
            this.Controls.Add(this.spcImportWorkspace);
            this.Controls.Add(this.tlsImportQueue);
            this.Controls.Add(this.lblImportQueue);
            this.Controls.Add(this.grpDestination);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle =
                System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(950, 720);
            this.Name = "OdysseyImportResourceForm";
            this.ShowInTaskbar = false;
            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Odyssey Desktop - Import Resources";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpDestination.ResumeLayout(false);
            this.grpDestination.PerformLayout();
            this.tlsImportQueue.ResumeLayout(false);
            this.tlsImportQueue.PerformLayout();
            this.spcImportWorkspace.Panel1.ResumeLayout(false);
            this.spcImportWorkspace.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcImportWorkspace)).EndInit();
            this.spcImportWorkspace.ResumeLayout(false);
            this.grpImportOptions.ResumeLayout(false);
            this.grpImportOptions.PerformLayout();
            this.cmsImportQueue.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.erpImport)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblFormTitle;
        private System.Windows.Forms.Label lblFormDescription;
        private System.Windows.Forms.GroupBox grpDestination;
        private System.Windows.Forms.Label lblTargetGame;
        private System.Windows.Forms.ComboBox cboTargetGame;
        private System.Windows.Forms.Label lblDestinationType;
        private System.Windows.Forms.ComboBox cboDestinationType;
        private System.Windows.Forms.Label lblDestinationPath;
        private System.Windows.Forms.TextBox txtDestinationPath;
        private System.Windows.Forms.Button btnBrowseDestination;
        private System.Windows.Forms.Label lblImportQueue;
        private System.Windows.Forms.ToolStrip tlsImportQueue;
        private System.Windows.Forms.ToolStripButton tsbAddFiles;
        private System.Windows.Forms.ToolStripButton tsbAddDirectory;
        private System.Windows.Forms.ToolStripSeparator tlsSeparator1;
        private System.Windows.Forms.ToolStripButton tsbRemoveSelected;
        private System.Windows.Forms.ToolStripButton tsbClearAll;
        private System.Windows.Forms.ToolStripSeparator tlsSeparator2;
        private System.Windows.Forms.ToolStripButton tsbValidateResources;
        private System.Windows.Forms.SplitContainer spcImportWorkspace;
        private System.Windows.Forms.ListView lvwImportQueue;
        private System.Windows.Forms.ColumnHeader colResourceName;
        private System.Windows.Forms.ColumnHeader colResourceType;
        private System.Windows.Forms.ColumnHeader colResourceSize;
        private System.Windows.Forms.ColumnHeader colDestination;
        private System.Windows.Forms.ColumnHeader colResourceStatus;
        private System.Windows.Forms.ColumnHeader colSourcePath;
        private System.Windows.Forms.GroupBox grpImportOptions;
        private System.Windows.Forms.CheckBox chkValidateResources;
        private System.Windows.Forms.CheckBox chkOrganiseByType;
        private System.Windows.Forms.CheckBox chkIncludeSubdirectories;
        private System.Windows.Forms.CheckBox chkPreserveDirectoryStructure;
        private System.Windows.Forms.CheckBox chkBackupExisting;
        private System.Windows.Forms.CheckBox chkSkipUnsupported;
        private System.Windows.Forms.Label lblConflictResolution;
        private System.Windows.Forms.ComboBox cboConflictResolution;
        private System.Windows.Forms.Label lblImportLog;
        private System.Windows.Forms.RichTextBox rtbImportLog;
        private System.Windows.Forms.Label lblSeparator;
        private System.Windows.Forms.Label lblImportStatus;
        private System.Windows.Forms.ProgressBar prgImport;
        private System.Windows.Forms.Button btnImportResources;
        private System.Windows.Forms.Button btnStopImport;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.ContextMenuStrip cmsImportQueue;
        private System.Windows.Forms.ToolStripMenuItem mnuQueueCheckSelected;
        private System.Windows.Forms.ToolStripMenuItem mnuQueueUncheckSelected;
        private System.Windows.Forms.ToolStripSeparator mnuQueueSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuQueueSelectAll;
        private System.Windows.Forms.ToolStripMenuItem mnuQueueCheckAll;
        private System.Windows.Forms.ToolStripMenuItem mnuQueueUncheckAll;
        private System.Windows.Forms.ToolStripSeparator mnuQueueSeparator2;
        private System.Windows.Forms.ToolStripMenuItem mnuQueueValidate;
        private System.Windows.Forms.ToolStripMenuItem mnuQueueRemove;
        private System.Windows.Forms.ToolStripSeparator mnuQueueSeparator3;
        private System.Windows.Forms.ToolStripMenuItem mnuQueueOpenLocation;
        private System.Windows.Forms.ToolStripMenuItem mnuQueueCopyPath;
        private System.Windows.Forms.ToolStripMenuItem mnuQueueProperties;
        private System.Windows.Forms.OpenFileDialog ofdImportResources;
        private System.Windows.Forms.FolderBrowserDialog fbdSourceDirectory;
        private System.Windows.Forms.FolderBrowserDialog fbdDestinationDirectory;
        private System.Windows.Forms.ErrorProvider erpImport;
        private System.Windows.Forms.ToolTip ttpImport;
        private System.ComponentModel.BackgroundWorker bgwResourceImport;
    }
}
