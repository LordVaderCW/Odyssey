
namespace OdysseyDesktop.Forms.ResourceMenu
{
    partial class OdysseyExtractResourceForm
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
            this.grpExtractionSource = new System.Windows.Forms.GroupBox();
            this.lblGameInstallation = new System.Windows.Forms.Label();
            this.cboGameInstallation = new System.Windows.Forms.ComboBox();
            this.lblSourceType = new System.Windows.Forms.Label();
            this.cboSourceType = new System.Windows.Forms.ComboBox();
            this.lblSourcePath = new System.Windows.Forms.Label();
            this.txtSourcePath = new System.Windows.Forms.TextBox();
            this.btnBrowseSource = new System.Windows.Forms.Button();
            this.spcExtractionWorkspace = new System.Windows.Forms.SplitContainer();
            this.lblResourceContainers = new System.Windows.Forms.Label();
            this.tvwResourceContainers = new System.Windows.Forms.TreeView();
            this.tlsResourceContainers = new System.Windows.Forms.ToolStrip();
            this.tsbRefreshContainers = new System.Windows.Forms.ToolStripButton();
            this.tsbExpandContainers = new System.Windows.Forms.ToolStripButton();
            this.tsbCollapseContainers = new System.Windows.Forms.ToolStripButton();
            this.tabExtractionWorkspace = new System.Windows.Forms.TabControl();
            this.tpgAvailableResources = new System.Windows.Forms.TabPage();
            this.tpgExtractionQueue = new System.Windows.Forms.TabPage();
            this.tpgExtractionLog = new System.Windows.Forms.TabPage();
            this.pnlResourceFilter = new System.Windows.Forms.Panel();
            this.lblResourceFilter = new System.Windows.Forms.Label();
            this.txtResourceFilter = new System.Windows.Forms.TextBox();
            this.cboResourceType = new System.Windows.Forms.ComboBox();
            this.btnClearFilter = new System.Windows.Forms.Button();
            this.tlsAvailableResources = new System.Windows.Forms.ToolStrip();
            this.tsbCheckAllResources = new System.Windows.Forms.ToolStripButton();
            this.tsbUncheckAllResources = new System.Windows.Forms.ToolStripButton();
            this.tlsAvailableSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbAddCheckedToQueue = new System.Windows.Forms.ToolStripButton();
            this.tsbAddContainerToQueue = new System.Windows.Forms.ToolStripButton();
            this.lvwAvailableResources = new System.Windows.Forms.ListView();
            this.colResourceName = new System.Windows.Forms.ColumnHeader();
            this.colResourceType = new System.Windows.Forms.ColumnHeader();
            this.colResourceSize = new System.Windows.Forms.ColumnHeader();
            this.colResourceContainer = new System.Windows.Forms.ColumnHeader();
            this.colResourceStatus = new System.Windows.Forms.ColumnHeader();
            this.colResourceLocation = new System.Windows.Forms.ColumnHeader();
            this.tlsExtractionQueue = new System.Windows.Forms.ToolStrip();
            this.tsbRemoveQueuedResources = new System.Windows.Forms.ToolStripButton();
            this.tsbClearExtractionQueue = new System.Windows.Forms.ToolStripButton();
            this.tlsQueueSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbValidateQueue = new System.Windows.Forms.ToolStripButton();
            this.lvwExtractionQueue = new System.Windows.Forms.ListView();
            this.colQueueResourceName = new System.Windows.Forms.ColumnHeader();
            this.colQueueResourceType = new System.Windows.Forms.ColumnHeader();
            this.colQueueResourceSize = new System.Windows.Forms.ColumnHeader();
            this.colQueueResourceSource = new System.Windows.Forms.ColumnHeader();
            this.colQueueDestination = new System.Windows.Forms.ColumnHeader();
            this.colQueueStatus = new System.Windows.Forms.ColumnHeader();
            this.tlsExtractionLog = new System.Windows.Forms.ToolStrip();
            this.tsbClearLog = new System.Windows.Forms.ToolStripButton();
            this.tsbSaveLog = new System.Windows.Forms.ToolStripButton();
            this.rtbExtractionLog = new System.Windows.Forms.RichTextBox();
            this.grpExtractionDestination = new System.Windows.Forms.GroupBox();
            this.lblOutputDirectory = new System.Windows.Forms.Label();
            this.txtOutputDirectory = new System.Windows.Forms.TextBox();
            this.btnBrowseOutput = new System.Windows.Forms.Button();
            this.chkOrganiseByType = new System.Windows.Forms.CheckBox();
            this.chkPreserveContainerNames = new System.Windows.Forms.CheckBox();
            this.chkIncludeDependencies = new System.Windows.Forms.CheckBox();
            this.chkGenerateManifest = new System.Windows.Forms.CheckBox();
            this.lblConflictResolution = new System.Windows.Forms.Label();
            this.cboConflictResolution = new System.Windows.Forms.ComboBox();
            this.chkOpenOutputDirectory = new System.Windows.Forms.CheckBox();
            this.lblSeparator = new System.Windows.Forms.Label();
            this.lblExtractionStatus = new System.Windows.Forms.Label();
            this.prgExtraction = new System.Windows.Forms.ProgressBar();
            this.btnViewLog = new System.Windows.Forms.Button();
            this.btnExtractResources = new System.Windows.Forms.Button();
            this.btnStopExtraction = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.cmsResourceContainers = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuContainerRefresh = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuContainerSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuContainerAddToQueue = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuContainerSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuContainerExpandAll = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuContainerCollapseAll = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuContainerProperties = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsAvailableResources = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuResourceAddSelected = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuResourceAddChecked = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuResourceSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuResourceCheckSelected = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuResourceUncheckSelected = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuResourceSelectAll = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuResourceSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuResourceOpenReadOnly = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuResourceCopyName = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuResourceCopySource = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuResourceProperties = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsExtractionQueue = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuQueueRemoveSelected = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQueueClear = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQueueSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuQueueValidate = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQueueSelectAll = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQueueSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuQueueCopyDestination = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQueueProperties = new System.Windows.Forms.ToolStripMenuItem();
            this.ofdSourceArchive = new System.Windows.Forms.OpenFileDialog();
            this.fbdSourceDirectory = new System.Windows.Forms.FolderBrowserDialog();
            this.fbdOutputDirectory = new System.Windows.Forms.FolderBrowserDialog();
            this.sfdExtractionLog = new System.Windows.Forms.SaveFileDialog();
            this.erpExtraction = new System.Windows.Forms.ErrorProvider(this.components);
            this.ttpExtraction = new System.Windows.Forms.ToolTip(this.components);
            this.bgwResourceExtraction = new System.ComponentModel.BackgroundWorker();
            this.components.Add(this.ofdSourceArchive);
            this.components.Add(this.fbdSourceDirectory);
            this.components.Add(this.fbdOutputDirectory);
            this.components.Add(this.sfdExtractionLog);
            this.components.Add(this.bgwResourceExtraction);
            this.pnlHeader.SuspendLayout();
            this.grpExtractionSource.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcExtractionWorkspace)).BeginInit();
            this.spcExtractionWorkspace.Panel1.SuspendLayout();
            this.spcExtractionWorkspace.Panel2.SuspendLayout();
            this.spcExtractionWorkspace.SuspendLayout();
            this.tlsResourceContainers.SuspendLayout();
            this.tabExtractionWorkspace.SuspendLayout();
            this.tpgAvailableResources.SuspendLayout();
            this.tpgExtractionQueue.SuspendLayout();
            this.tpgExtractionLog.SuspendLayout();
            this.pnlResourceFilter.SuspendLayout();
            this.tlsAvailableResources.SuspendLayout();
            this.tlsExtractionQueue.SuspendLayout();
            this.tlsExtractionLog.SuspendLayout();
            this.grpExtractionDestination.SuspendLayout();
            this.cmsResourceContainers.SuspendLayout();
            this.cmsAvailableResources.SuspendLayout();
            this.cmsExtractionQueue.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.erpExtraction)).BeginInit();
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
            this.lblFormTitle.Text = "Extract Game Resources";
            //
            // lblFormDescription
            //
            this.lblFormDescription.AutoSize = true;
            this.lblFormDescription.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblFormDescription.Location = new System.Drawing.Point(15, 45);
            this.lblFormDescription.Name = "lblFormDescription";
            this.lblFormDescription.TabIndex = 1;
            this.lblFormDescription.Text =
                "Extract individual resources or complete resource collections from game archives.";
            //
            // grpExtractionSource
            //
            this.grpExtractionSource.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.grpExtractionSource.Controls.Add(this.lblGameInstallation);
            this.grpExtractionSource.Controls.Add(this.cboGameInstallation);
            this.grpExtractionSource.Controls.Add(this.lblSourceType);
            this.grpExtractionSource.Controls.Add(this.cboSourceType);
            this.grpExtractionSource.Controls.Add(this.lblSourcePath);
            this.grpExtractionSource.Controls.Add(this.txtSourcePath);
            this.grpExtractionSource.Controls.Add(this.btnBrowseSource);
            this.grpExtractionSource.Location = new System.Drawing.Point(12, 84);
            this.grpExtractionSource.Name = "grpExtractionSource";
            this.grpExtractionSource.Size = new System.Drawing.Size(976, 112);
            this.grpExtractionSource.TabIndex = 1;
            this.grpExtractionSource.TabStop = false;
            this.grpExtractionSource.Text = "Extraction Source";
            //
            // lblGameInstallation
            //
            this.lblGameInstallation.AutoSize = true;
            this.lblGameInstallation.Location = new System.Drawing.Point(12, 23);
            this.lblGameInstallation.Name = "lblGameInstallation";
            this.lblGameInstallation.TabIndex = 0;
            this.lblGameInstallation.Text = "Game Installation:";
            //
            // cboGameInstallation
            //
            this.cboGameInstallation.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.cboGameInstallation.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboGameInstallation.FormattingEnabled = true;
            this.cboGameInstallation.Items.AddRange(new object[] {
                "Select a registered installation...",
                "Active Game Installation",
                "External Resource Source"});
            this.cboGameInstallation.Location = new System.Drawing.Point(132, 20);
            this.cboGameInstallation.Name = "cboGameInstallation";
            this.cboGameInstallation.Size = new System.Drawing.Size(830, 21);
            this.cboGameInstallation.TabIndex = 1;
            //
            // lblSourceType
            //
            this.lblSourceType.AutoSize = true;
            this.lblSourceType.Location = new System.Drawing.Point(12, 53);
            this.lblSourceType.Name = "lblSourceType";
            this.lblSourceType.TabIndex = 2;
            this.lblSourceType.Text = "Source Type:";
            //
            // cboSourceType
            //
            this.cboSourceType.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.cboSourceType.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSourceType.FormattingEnabled = true;
            this.cboSourceType.Items.AddRange(new object[] {
                "Registered Game Installation",
                "KEY Resource Index",
                "BIF Resource Archive",
                "ERF Resource Archive",
                "RIM Resource Archive",
                "MOD Module Archive",
                "SAV Saved Game Archive",
                "Resource Directory",
                "Current Project"});
            this.cboSourceType.Location = new System.Drawing.Point(132, 50);
            this.cboSourceType.Name = "cboSourceType";
            this.cboSourceType.Size = new System.Drawing.Size(830, 21);
            this.cboSourceType.TabIndex = 3;
            //
            // lblSourcePath
            //
            this.lblSourcePath.AutoSize = true;
            this.lblSourcePath.Location = new System.Drawing.Point(12, 83);
            this.lblSourcePath.Name = "lblSourcePath";
            this.lblSourcePath.TabIndex = 4;
            this.lblSourcePath.Text = "Source Path:";
            //
            // txtSourcePath
            //
            this.txtSourcePath.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.txtSourcePath.Location = new System.Drawing.Point(132, 80);
            this.txtSourcePath.Name = "txtSourcePath";
            this.txtSourcePath.Size = new System.Drawing.Size(722, 20);
            this.txtSourcePath.TabIndex = 5;
            //
            // btnBrowseSource
            //
            this.btnBrowseSource.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right));
            this.btnBrowseSource.Location = new System.Drawing.Point(862, 78);
            this.btnBrowseSource.Name = "btnBrowseSource";
            this.btnBrowseSource.Size = new System.Drawing.Size(100, 24);
            this.btnBrowseSource.TabIndex = 6;
            this.btnBrowseSource.Text = "Browse...";
            this.btnBrowseSource.UseVisualStyleBackColor = true;
            //
            // spcExtractionWorkspace
            //
            this.spcExtractionWorkspace.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.spcExtractionWorkspace.FixedPanel =
                System.Windows.Forms.FixedPanel.None;
            this.spcExtractionWorkspace.IsSplitterFixed = false;
            this.spcExtractionWorkspace.Location = new System.Drawing.Point(12, 208);
            this.spcExtractionWorkspace.Name = "spcExtractionWorkspace";
            //
            // spcExtractionWorkspace.Panel1
            //
            this.spcExtractionWorkspace.Panel1.Controls.Add(this.tvwResourceContainers);
            this.spcExtractionWorkspace.Panel1.Controls.Add(this.tlsResourceContainers);
            this.spcExtractionWorkspace.Panel1.Controls.Add(this.lblResourceContainers);
            //
            // spcExtractionWorkspace.Panel2
            //
            this.spcExtractionWorkspace.Panel2.Controls.Add(this.tabExtractionWorkspace);
            this.spcExtractionWorkspace.Size = new System.Drawing.Size(976, 398);
            this.spcExtractionWorkspace.SplitterWidth = 6;
            this.spcExtractionWorkspace.SplitterDistance = 230;
            this.spcExtractionWorkspace.Panel1MinSize = 180;
            this.spcExtractionWorkspace.Panel2MinSize = 400;
            this.spcExtractionWorkspace.TabIndex = 2;
            //
            // lblResourceContainers
            //
            this.lblResourceContainers.BackColor =
                System.Drawing.SystemColors.ControlLight;
            this.lblResourceContainers.Dock =
                System.Windows.Forms.DockStyle.Top;
            this.lblResourceContainers.Font = new System.Drawing.Font(
                "Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblResourceContainers.Location = new System.Drawing.Point(0, 0);
            this.lblResourceContainers.Name = "lblResourceContainers";
            this.lblResourceContainers.Padding =
                new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.lblResourceContainers.Size = new System.Drawing.Size(230, 24);
            this.lblResourceContainers.TabIndex = 0;
            this.lblResourceContainers.Text = "Resource Containers";
            this.lblResourceContainers.TextAlign =
                System.Drawing.ContentAlignment.MiddleLeft;
            //
            // tlsResourceContainers
            //
            this.tlsResourceContainers.GripStyle =
                System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsResourceContainers.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[] {
                    this.tsbRefreshContainers,
                    this.tsbExpandContainers,
                    this.tsbCollapseContainers});
            this.tlsResourceContainers.Location = new System.Drawing.Point(0, 24);
            this.tlsResourceContainers.Name = "tlsResourceContainers";
            this.tlsResourceContainers.Size = new System.Drawing.Size(230, 25);
            this.tlsResourceContainers.TabIndex = 1;
            //
            // tsbRefreshContainers
            //
            this.tsbRefreshContainers.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRefreshContainers.Name = "tsbRefreshContainers";
            this.tsbRefreshContainers.Size = new System.Drawing.Size(50, 22);
            this.tsbRefreshContainers.Text = "Refresh";
            //
            // tsbExpandContainers
            //
            this.tsbExpandContainers.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbExpandContainers.Name = "tsbExpandContainers";
            this.tsbExpandContainers.Size = new System.Drawing.Size(65, 22);
            this.tsbExpandContainers.Text = "Expand All";
            //
            // tsbCollapseContainers
            //
            this.tsbCollapseContainers.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbCollapseContainers.Name = "tsbCollapseContainers";
            this.tsbCollapseContainers.Size = new System.Drawing.Size(72, 22);
            this.tsbCollapseContainers.Text = "Collapse All";
            //
            // tvwResourceContainers
            //
            this.tvwResourceContainers.ContextMenuStrip =
                this.cmsResourceContainers;
            this.tvwResourceContainers.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.tvwResourceContainers.HideSelection = false;
            this.tvwResourceContainers.Location = new System.Drawing.Point(0, 49);
            this.tvwResourceContainers.Name = "tvwResourceContainers";
            this.tvwResourceContainers.ShowNodeToolTips = true;
            this.tvwResourceContainers.Size = new System.Drawing.Size(230, 349);
            this.tvwResourceContainers.TabIndex = 2;
            //
            // tabExtractionWorkspace
            //
            this.tabExtractionWorkspace.Controls.Add(this.tpgAvailableResources);
            this.tabExtractionWorkspace.Controls.Add(this.tpgExtractionQueue);
            this.tabExtractionWorkspace.Controls.Add(this.tpgExtractionLog);
            this.tabExtractionWorkspace.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.tabExtractionWorkspace.Location = new System.Drawing.Point(0, 0);
            this.tabExtractionWorkspace.Name = "tabExtractionWorkspace";
            this.tabExtractionWorkspace.SelectedIndex = 0;
            this.tabExtractionWorkspace.Size = new System.Drawing.Size(740, 398);
            this.tabExtractionWorkspace.TabIndex = 0;
            //
            // tpgAvailableResources
            //
            this.tpgAvailableResources.Controls.Add(this.lvwAvailableResources);
            this.tpgAvailableResources.Controls.Add(this.tlsAvailableResources);
            this.tpgAvailableResources.Controls.Add(this.pnlResourceFilter);
            this.tpgAvailableResources.Location = new System.Drawing.Point(4, 22);
            this.tpgAvailableResources.Name = "tpgAvailableResources";
            this.tpgAvailableResources.Padding =
                new System.Windows.Forms.Padding(3);
            this.tpgAvailableResources.Size = new System.Drawing.Size(732, 372);
            this.tpgAvailableResources.TabIndex = 0;
            this.tpgAvailableResources.Text = "Available Resources";
            this.tpgAvailableResources.UseVisualStyleBackColor = true;
            //
            // pnlResourceFilter
            //
            this.pnlResourceFilter.Controls.Add(this.lblResourceFilter);
            this.pnlResourceFilter.Controls.Add(this.txtResourceFilter);
            this.pnlResourceFilter.Controls.Add(this.cboResourceType);
            this.pnlResourceFilter.Controls.Add(this.btnClearFilter);
            this.pnlResourceFilter.Dock =
                System.Windows.Forms.DockStyle.Top;
            this.pnlResourceFilter.Location = new System.Drawing.Point(3, 3);
            this.pnlResourceFilter.Name = "pnlResourceFilter";
            this.pnlResourceFilter.Size = new System.Drawing.Size(726, 30);
            this.pnlResourceFilter.TabIndex = 0;
            //
            // lblResourceFilter
            //
            this.lblResourceFilter.AutoSize = true;
            this.lblResourceFilter.Location = new System.Drawing.Point(4, 9);
            this.lblResourceFilter.Name = "lblResourceFilter";
            this.lblResourceFilter.TabIndex = 0;
            this.lblResourceFilter.Text = "Filter:";
            //
            // txtResourceFilter
            //
            this.txtResourceFilter.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.txtResourceFilter.Location = new System.Drawing.Point(42, 6);
            this.txtResourceFilter.Name = "txtResourceFilter";
            this.txtResourceFilter.Size = new System.Drawing.Size(400, 20);
            this.txtResourceFilter.TabIndex = 1;
            //
            // cboResourceType
            //
            this.cboResourceType.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right));
            this.cboResourceType.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboResourceType.FormattingEnabled = true;
            this.cboResourceType.Items.AddRange(new object[] {
                "All Resource Types"});
            this.cboResourceType.Location = new System.Drawing.Point(448, 5);
            this.cboResourceType.Name = "cboResourceType";
            this.cboResourceType.Size = new System.Drawing.Size(196, 21);
            this.cboResourceType.TabIndex = 2;
            //
            // btnClearFilter
            //
            this.btnClearFilter.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right));
            this.btnClearFilter.Location = new System.Drawing.Point(650, 4);
            this.btnClearFilter.Name = "btnClearFilter";
            this.btnClearFilter.Size = new System.Drawing.Size(72, 24);
            this.btnClearFilter.TabIndex = 3;
            this.btnClearFilter.Text = "Clear";
            this.btnClearFilter.UseVisualStyleBackColor = true;
            //
            // tlsAvailableResources
            //
            this.tlsAvailableResources.GripStyle =
                System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsAvailableResources.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[] {
                    this.tsbCheckAllResources,
                    this.tsbUncheckAllResources,
                    this.tlsAvailableSeparator1,
                    this.tsbAddCheckedToQueue,
                    this.tsbAddContainerToQueue});
            this.tlsAvailableResources.Location = new System.Drawing.Point(3, 33);
            this.tlsAvailableResources.Name = "tlsAvailableResources";
            this.tlsAvailableResources.Size = new System.Drawing.Size(726, 25);
            this.tlsAvailableResources.TabIndex = 1;
            //
            // tsbCheckAllResources
            //
            this.tsbCheckAllResources.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbCheckAllResources.Name = "tsbCheckAllResources";
            this.tsbCheckAllResources.Size = new System.Drawing.Size(60, 22);
            this.tsbCheckAllResources.Text = "Check All";
            //
            // tsbUncheckAllResources
            //
            this.tsbUncheckAllResources.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbUncheckAllResources.Name = "tsbUncheckAllResources";
            this.tsbUncheckAllResources.Size = new System.Drawing.Size(78, 22);
            this.tsbUncheckAllResources.Text = "Uncheck All";
            //
            // tlsAvailableSeparator1
            //
            this.tlsAvailableSeparator1.Name = "tlsAvailableSeparator1";
            this.tlsAvailableSeparator1.Size = new System.Drawing.Size(6, 25);
            //
            // tsbAddCheckedToQueue
            //
            this.tsbAddCheckedToQueue.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbAddCheckedToQueue.Name = "tsbAddCheckedToQueue";
            this.tsbAddCheckedToQueue.Size = new System.Drawing.Size(130, 22);
            this.tsbAddCheckedToQueue.Text = "Add Checked to Queue";
            //
            // tsbAddContainerToQueue
            //
            this.tsbAddContainerToQueue.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbAddContainerToQueue.Name = "tsbAddContainerToQueue";
            this.tsbAddContainerToQueue.Size = new System.Drawing.Size(145, 22);
            this.tsbAddContainerToQueue.Text = "Add Entire Container";
            //
            // lvwAvailableResources
            //
            this.lvwAvailableResources.AllowColumnReorder = true;
            this.lvwAvailableResources.CheckBoxes = true;
            this.lvwAvailableResources.Columns.AddRange(
                new System.Windows.Forms.ColumnHeader[] {
                    this.colResourceName,
                    this.colResourceType,
                    this.colResourceSize,
                    this.colResourceContainer,
                    this.colResourceStatus,
                    this.colResourceLocation});
            this.lvwAvailableResources.ContextMenuStrip =
                this.cmsAvailableResources;
            this.lvwAvailableResources.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.lvwAvailableResources.FullRowSelect = true;
            this.lvwAvailableResources.GridLines = false;
            this.lvwAvailableResources.HideSelection = false;
            this.lvwAvailableResources.Location = new System.Drawing.Point(3, 58);
            this.lvwAvailableResources.MultiSelect = true;
            this.lvwAvailableResources.Name = "lvwAvailableResources";
            this.lvwAvailableResources.ShowItemToolTips = true;
            this.lvwAvailableResources.Size = new System.Drawing.Size(726, 311);
            this.lvwAvailableResources.TabIndex = 2;
            this.lvwAvailableResources.UseCompatibleStateImageBehavior = false;
            this.lvwAvailableResources.View =
                System.Windows.Forms.View.Details;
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
            this.colResourceSize.Width = 85;
            //
            // colResourceContainer
            //
            this.colResourceContainer.Text = "Container";
            this.colResourceContainer.Width = 175;
            //
            // colResourceStatus
            //
            this.colResourceStatus.Text = "Status";
            this.colResourceStatus.Width = 130;
            //
            // colResourceLocation
            //
            this.colResourceLocation.Text = "Source Location";
            this.colResourceLocation.Width = 280;
            //
            // tpgExtractionQueue
            //
            this.tpgExtractionQueue.Controls.Add(this.lvwExtractionQueue);
            this.tpgExtractionQueue.Controls.Add(this.tlsExtractionQueue);
            this.tpgExtractionQueue.Location = new System.Drawing.Point(4, 22);
            this.tpgExtractionQueue.Name = "tpgExtractionQueue";
            this.tpgExtractionQueue.Padding =
                new System.Windows.Forms.Padding(3);
            this.tpgExtractionQueue.Size = new System.Drawing.Size(732, 372);
            this.tpgExtractionQueue.TabIndex = 1;
            this.tpgExtractionQueue.Text = "Extraction Queue";
            this.tpgExtractionQueue.UseVisualStyleBackColor = true;
            //
            // tlsExtractionQueue
            //
            this.tlsExtractionQueue.GripStyle =
                System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsExtractionQueue.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[] {
                    this.tsbRemoveQueuedResources,
                    this.tsbClearExtractionQueue,
                    this.tlsQueueSeparator1,
                    this.tsbValidateQueue});
            this.tlsExtractionQueue.Location = new System.Drawing.Point(3, 3);
            this.tlsExtractionQueue.Name = "tlsExtractionQueue";
            this.tlsExtractionQueue.Size = new System.Drawing.Size(726, 25);
            this.tlsExtractionQueue.TabIndex = 0;
            //
            // tsbRemoveQueuedResources
            //
            this.tsbRemoveQueuedResources.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRemoveQueuedResources.Name = "tsbRemoveQueuedResources";
            this.tsbRemoveQueuedResources.Size = new System.Drawing.Size(110, 22);
            this.tsbRemoveQueuedResources.Text = "Remove Selected";
            //
            // tsbClearExtractionQueue
            //
            this.tsbClearExtractionQueue.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbClearExtractionQueue.Name = "tsbClearExtractionQueue";
            this.tsbClearExtractionQueue.Size = new System.Drawing.Size(75, 22);
            this.tsbClearExtractionQueue.Text = "Clear Queue";
            //
            // tlsQueueSeparator1
            //
            this.tlsQueueSeparator1.Name = "tlsQueueSeparator1";
            this.tlsQueueSeparator1.Size = new System.Drawing.Size(6, 25);
            //
            // tsbValidateQueue
            //
            this.tsbValidateQueue.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbValidateQueue.Name = "tsbValidateQueue";
            this.tsbValidateQueue.Size = new System.Drawing.Size(95, 22);
            this.tsbValidateQueue.Text = "Validate Queue";
            //
            // lvwExtractionQueue
            //
            this.lvwExtractionQueue.AllowColumnReorder = true;
            this.lvwExtractionQueue.Columns.AddRange(
                new System.Windows.Forms.ColumnHeader[] {
                    this.colQueueResourceName,
                    this.colQueueResourceType,
                    this.colQueueResourceSize,
                    this.colQueueResourceSource,
                    this.colQueueDestination,
                    this.colQueueStatus});
            this.lvwExtractionQueue.ContextMenuStrip =
                this.cmsExtractionQueue;
            this.lvwExtractionQueue.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.lvwExtractionQueue.FullRowSelect = true;
            this.lvwExtractionQueue.HideSelection = false;
            this.lvwExtractionQueue.Location = new System.Drawing.Point(3, 28);
            this.lvwExtractionQueue.MultiSelect = true;
            this.lvwExtractionQueue.Name = "lvwExtractionQueue";
            this.lvwExtractionQueue.ShowItemToolTips = true;
            this.lvwExtractionQueue.Size = new System.Drawing.Size(726, 341);
            this.lvwExtractionQueue.TabIndex = 1;
            this.lvwExtractionQueue.UseCompatibleStateImageBehavior = false;
            this.lvwExtractionQueue.View =
                System.Windows.Forms.View.Details;
            //
            // colQueueResourceName
            //
            this.colQueueResourceName.Text = "Resource Name";
            this.colQueueResourceName.Width = 175;
            //
            // colQueueResourceType
            //
            this.colQueueResourceType.Text = "Type";
            this.colQueueResourceType.Width = 65;
            //
            // colQueueResourceSize
            //
            this.colQueueResourceSize.Text = "Size";
            this.colQueueResourceSize.TextAlign =
                System.Windows.Forms.HorizontalAlignment.Right;
            this.colQueueResourceSize.Width = 80;
            //
            // colQueueResourceSource
            //
            this.colQueueResourceSource.Text = "Source";
            this.colQueueResourceSource.Width = 140;
            //
            // colQueueDestination
            //
            this.colQueueDestination.Text = "Destination";
            this.colQueueDestination.Width = 180;
            //
            // colQueueStatus
            //
            this.colQueueStatus.Text = "Status";
            this.colQueueStatus.Width = 100;
            //
            // tpgExtractionLog
            //
            this.tpgExtractionLog.Controls.Add(this.rtbExtractionLog);
            this.tpgExtractionLog.Controls.Add(this.tlsExtractionLog);
            this.tpgExtractionLog.Location = new System.Drawing.Point(4, 22);
            this.tpgExtractionLog.Name = "tpgExtractionLog";
            this.tpgExtractionLog.Padding =
                new System.Windows.Forms.Padding(3);
            this.tpgExtractionLog.Size = new System.Drawing.Size(732, 372);
            this.tpgExtractionLog.TabIndex = 2;
            this.tpgExtractionLog.Text = "Extraction Log";
            this.tpgExtractionLog.UseVisualStyleBackColor = true;
            //
            // tlsExtractionLog
            //
            this.tlsExtractionLog.GripStyle =
                System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsExtractionLog.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[] {
                    this.tsbClearLog,
                    this.tsbSaveLog});
            this.tlsExtractionLog.Location = new System.Drawing.Point(3, 3);
            this.tlsExtractionLog.Name = "tlsExtractionLog";
            this.tlsExtractionLog.Size = new System.Drawing.Size(726, 25);
            this.tlsExtractionLog.TabIndex = 0;
            //
            // tsbClearLog
            //
            this.tsbClearLog.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbClearLog.Name = "tsbClearLog";
            this.tsbClearLog.Size = new System.Drawing.Size(65, 22);
            this.tsbClearLog.Text = "Clear Log";
            //
            // tsbSaveLog
            //
            this.tsbSaveLog.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbSaveLog.Name = "tsbSaveLog";
            this.tsbSaveLog.Size = new System.Drawing.Size(75, 22);
            this.tsbSaveLog.Text = "Save Log...";
            //
            // rtbExtractionLog
            //
            this.rtbExtractionLog.BackColor =
                System.Drawing.SystemColors.Window;
            this.rtbExtractionLog.BorderStyle =
                System.Windows.Forms.BorderStyle.FixedSingle;
            this.rtbExtractionLog.DetectUrls = false;
            this.rtbExtractionLog.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.rtbExtractionLog.Font =
                new System.Drawing.Font("Consolas", 9F);
            this.rtbExtractionLog.Location = new System.Drawing.Point(3, 28);
            this.rtbExtractionLog.Name = "rtbExtractionLog";
            this.rtbExtractionLog.ReadOnly = true;
            this.rtbExtractionLog.ScrollBars =
                System.Windows.Forms.RichTextBoxScrollBars.Both;
            this.rtbExtractionLog.Size = new System.Drawing.Size(726, 341);
            this.rtbExtractionLog.TabIndex = 1;
            this.rtbExtractionLog.Text =
                "Odyssey Resource Extractor - Ready.";
            this.rtbExtractionLog.WordWrap = false;
            //
            // grpExtractionDestination
            //
            this.grpExtractionDestination.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.grpExtractionDestination.Controls.Add(this.lblOutputDirectory);
            this.grpExtractionDestination.Controls.Add(this.txtOutputDirectory);
            this.grpExtractionDestination.Controls.Add(this.btnBrowseOutput);
            this.grpExtractionDestination.Controls.Add(this.chkOrganiseByType);
            this.grpExtractionDestination.Controls.Add(this.chkPreserveContainerNames);
            this.grpExtractionDestination.Controls.Add(this.chkIncludeDependencies);
            this.grpExtractionDestination.Controls.Add(this.chkGenerateManifest);
            this.grpExtractionDestination.Controls.Add(this.lblConflictResolution);
            this.grpExtractionDestination.Controls.Add(this.cboConflictResolution);
            this.grpExtractionDestination.Controls.Add(this.chkOpenOutputDirectory);
            this.grpExtractionDestination.Location = new System.Drawing.Point(12, 616);
            this.grpExtractionDestination.Name = "grpExtractionDestination";
            this.grpExtractionDestination.Size = new System.Drawing.Size(976, 96);
            this.grpExtractionDestination.TabIndex = 3;
            this.grpExtractionDestination.TabStop = false;
            this.grpExtractionDestination.Text = "Extraction Destination";
            //
            // lblOutputDirectory
            //
            this.lblOutputDirectory.AutoSize = true;
            this.lblOutputDirectory.Location = new System.Drawing.Point(12, 23);
            this.lblOutputDirectory.Name = "lblOutputDirectory";
            this.lblOutputDirectory.TabIndex = 0;
            this.lblOutputDirectory.Text = "Output Directory:";
            //
            // txtOutputDirectory
            //
            this.txtOutputDirectory.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.txtOutputDirectory.Location = new System.Drawing.Point(132, 20);
            this.txtOutputDirectory.Name = "txtOutputDirectory";
            this.txtOutputDirectory.Size = new System.Drawing.Size(722, 20);
            this.txtOutputDirectory.TabIndex = 1;
            //
            // btnBrowseOutput
            //
            this.btnBrowseOutput.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right));
            this.btnBrowseOutput.Location = new System.Drawing.Point(862, 18);
            this.btnBrowseOutput.Name = "btnBrowseOutput";
            this.btnBrowseOutput.Size = new System.Drawing.Size(100, 24);
            this.btnBrowseOutput.TabIndex = 2;
            this.btnBrowseOutput.Text = "Browse...";
            this.btnBrowseOutput.UseVisualStyleBackColor = true;
            //
            // chkOrganiseByType
            //
            this.chkOrganiseByType.AutoSize = true;
            this.chkOrganiseByType.Checked = true;
            this.chkOrganiseByType.CheckState =
                System.Windows.Forms.CheckState.Checked;
            this.chkOrganiseByType.Location = new System.Drawing.Point(15, 48);
            this.chkOrganiseByType.Name = "chkOrganiseByType";
            this.chkOrganiseByType.TabIndex = 3;
            this.chkOrganiseByType.Text = "Organise by type";
            this.chkOrganiseByType.UseVisualStyleBackColor = true;
            //
            // chkPreserveContainerNames
            //
            this.chkPreserveContainerNames.AutoSize = true;
            this.chkPreserveContainerNames.Location = new System.Drawing.Point(175, 48);
            this.chkPreserveContainerNames.Name = "chkPreserveContainerNames";
            this.chkPreserveContainerNames.TabIndex = 4;
            this.chkPreserveContainerNames.Text = "Preserve container names";
            this.chkPreserveContainerNames.UseVisualStyleBackColor = true;
            //
            // chkIncludeDependencies
            //
            this.chkIncludeDependencies.AutoSize = true;
            this.chkIncludeDependencies.Checked = true;
            this.chkIncludeDependencies.CheckState =
                System.Windows.Forms.CheckState.Checked;
            this.chkIncludeDependencies.Location = new System.Drawing.Point(385, 48);
            this.chkIncludeDependencies.Name = "chkIncludeDependencies";
            this.chkIncludeDependencies.TabIndex = 5;
            this.chkIncludeDependencies.Text = "Include dependencies";
            this.chkIncludeDependencies.UseVisualStyleBackColor = true;
            //
            // chkGenerateManifest
            //
            this.chkGenerateManifest.AutoSize = true;
            this.chkGenerateManifest.Checked = true;
            this.chkGenerateManifest.CheckState =
                System.Windows.Forms.CheckState.Checked;
            this.chkGenerateManifest.Location = new System.Drawing.Point(575, 48);
            this.chkGenerateManifest.Name = "chkGenerateManifest";
            this.chkGenerateManifest.TabIndex = 6;
            this.chkGenerateManifest.Text = "Generate extraction manifest";
            this.chkGenerateManifest.UseVisualStyleBackColor = true;
            //
            // lblConflictResolution
            //
            this.lblConflictResolution.AutoSize = true;
            this.lblConflictResolution.Location = new System.Drawing.Point(12, 74);
            this.lblConflictResolution.Name = "lblConflictResolution";
            this.lblConflictResolution.TabIndex = 7;
            this.lblConflictResolution.Text = "Existing files:";
            //
            // cboConflictResolution
            //
            this.cboConflictResolution.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboConflictResolution.FormattingEnabled = true;
            this.cboConflictResolution.Items.AddRange(new object[] {
                "Ask before replacing",
                "Skip existing files",
                "Replace existing files",
                "Rename extracted files",
                "Abort extraction on conflict"});
            this.cboConflictResolution.Location = new System.Drawing.Point(132, 70);
            this.cboConflictResolution.Name = "cboConflictResolution";
            this.cboConflictResolution.Size = new System.Drawing.Size(320, 21);
            this.cboConflictResolution.TabIndex = 8;
            //
            // chkOpenOutputDirectory
            //
            this.chkOpenOutputDirectory.AutoSize = true;
            this.chkOpenOutputDirectory.Checked = true;
            this.chkOpenOutputDirectory.CheckState =
                System.Windows.Forms.CheckState.Checked;
            this.chkOpenOutputDirectory.Location = new System.Drawing.Point(575, 72);
            this.chkOpenOutputDirectory.Name = "chkOpenOutputDirectory";
            this.chkOpenOutputDirectory.TabIndex = 9;
            this.chkOpenOutputDirectory.Text = "Open output directory when complete";
            this.chkOpenOutputDirectory.UseVisualStyleBackColor = true;
            //
            // lblSeparator
            //
            this.lblSeparator.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.lblSeparator.BorderStyle =
                System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblSeparator.Location = new System.Drawing.Point(12, 720);
            this.lblSeparator.Name = "lblSeparator";
            this.lblSeparator.Size = new System.Drawing.Size(976, 2);
            this.lblSeparator.TabIndex = 4;
            //
            // lblExtractionStatus
            //
            this.lblExtractionStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.lblExtractionStatus.AutoEllipsis = true;
            this.lblExtractionStatus.ForeColor =
                System.Drawing.SystemColors.GrayText;
            this.lblExtractionStatus.Location = new System.Drawing.Point(12, 728);
            this.lblExtractionStatus.Name = "lblExtractionStatus";
            this.lblExtractionStatus.Size = new System.Drawing.Size(430, 15);
            this.lblExtractionStatus.TabIndex = 5;
            this.lblExtractionStatus.Text =
                "Available: 0 | Queued: 0 | Estimated size: 0 bytes";
            //
            // prgExtraction
            //
            this.prgExtraction.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left));
            this.prgExtraction.Location = new System.Drawing.Point(12, 745);
            this.prgExtraction.Name = "prgExtraction";
            this.prgExtraction.Size = new System.Drawing.Size(320, 10);
            this.prgExtraction.Style =
                System.Windows.Forms.ProgressBarStyle.Continuous;
            this.prgExtraction.TabIndex = 6;
            //
            // btnViewLog
            //
            this.btnViewLog.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Right));
            this.btnViewLog.Location = new System.Drawing.Point(460, 728);
            this.btnViewLog.Name = "btnViewLog";
            this.btnViewLog.Size = new System.Drawing.Size(126, 26);
            this.btnViewLog.TabIndex = 7;
            this.btnViewLog.Text = "Extraction Log";
            this.btnViewLog.UseVisualStyleBackColor = true;
            //
            // btnExtractResources
            //
            this.btnExtractResources.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Right));
            this.btnExtractResources.Enabled = false;
            this.btnExtractResources.Location = new System.Drawing.Point(594, 728);
            this.btnExtractResources.Name = "btnExtractResources";
            this.btnExtractResources.Size = new System.Drawing.Size(126, 26);
            this.btnExtractResources.TabIndex = 8;
            this.btnExtractResources.Text = "Extract Resources";
            this.btnExtractResources.UseVisualStyleBackColor = true;
            //
            // btnStopExtraction
            //
            this.btnStopExtraction.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Right));
            this.btnStopExtraction.Enabled = false;
            this.btnStopExtraction.Location = new System.Drawing.Point(728, 728);
            this.btnStopExtraction.Name = "btnStopExtraction";
            this.btnStopExtraction.Size = new System.Drawing.Size(126, 26);
            this.btnStopExtraction.TabIndex = 9;
            this.btnStopExtraction.Text = "Stop Extraction";
            this.btnStopExtraction.UseVisualStyleBackColor = true;
            //
            // btnClose
            //
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Right));
            this.btnClose.DialogResult =
                System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.Location = new System.Drawing.Point(862, 728);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(126, 26);
            this.btnClose.TabIndex = 10;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            //
            // cmsResourceContainers
            //
            this.cmsResourceContainers.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[] {
                    this.mnuContainerRefresh,
                    this.mnuContainerSeparator1,
                    this.mnuContainerAddToQueue,
                    this.mnuContainerSeparator2,
                    this.mnuContainerExpandAll,
                    this.mnuContainerCollapseAll,
                    this.mnuContainerProperties});
            this.cmsResourceContainers.Name = "cmsResourceContainers";
            this.cmsResourceContainers.Size = new System.Drawing.Size(231, 126);
            //
            // mnuContainerRefresh
            //
            this.mnuContainerRefresh.Name = "mnuContainerRefresh";
            this.mnuContainerRefresh.Size = new System.Drawing.Size(230, 22);
            this.mnuContainerRefresh.Text = "Refresh Container";
            //
            // mnuContainerSeparator1
            //
            this.mnuContainerSeparator1.Name = "mnuContainerSeparator1";
            this.mnuContainerSeparator1.Size = new System.Drawing.Size(227, 6);
            //
            // mnuContainerAddToQueue
            //
            this.mnuContainerAddToQueue.Name = "mnuContainerAddToQueue";
            this.mnuContainerAddToQueue.Size = new System.Drawing.Size(230, 22);
            this.mnuContainerAddToQueue.Text = "Add Entire Container to Queue";
            //
            // mnuContainerSeparator2
            //
            this.mnuContainerSeparator2.Name = "mnuContainerSeparator2";
            this.mnuContainerSeparator2.Size = new System.Drawing.Size(227, 6);
            //
            // mnuContainerExpandAll
            //
            this.mnuContainerExpandAll.Name = "mnuContainerExpandAll";
            this.mnuContainerExpandAll.Size = new System.Drawing.Size(230, 22);
            this.mnuContainerExpandAll.Text = "Expand All";
            //
            // mnuContainerCollapseAll
            //
            this.mnuContainerCollapseAll.Name = "mnuContainerCollapseAll";
            this.mnuContainerCollapseAll.Size = new System.Drawing.Size(230, 22);
            this.mnuContainerCollapseAll.Text = "Collapse All";
            //
            // mnuContainerProperties
            //
            this.mnuContainerProperties.Name = "mnuContainerProperties";
            this.mnuContainerProperties.Size = new System.Drawing.Size(230, 22);
            this.mnuContainerProperties.Text = "Container Properties";
            //
            // cmsAvailableResources
            //
            this.cmsAvailableResources.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[] {
                    this.mnuResourceAddSelected,
                    this.mnuResourceAddChecked,
                    this.mnuResourceSeparator1,
                    this.mnuResourceCheckSelected,
                    this.mnuResourceUncheckSelected,
                    this.mnuResourceSelectAll,
                    this.mnuResourceSeparator2,
                    this.mnuResourceOpenReadOnly,
                    this.mnuResourceCopyName,
                    this.mnuResourceCopySource,
                    this.mnuResourceProperties});
            this.cmsAvailableResources.Name = "cmsAvailableResources";
            this.cmsAvailableResources.Size = new System.Drawing.Size(241, 214);
            //
            // mnuResourceAddSelected
            //
            this.mnuResourceAddSelected.Name = "mnuResourceAddSelected";
            this.mnuResourceAddSelected.Size = new System.Drawing.Size(240, 22);
            this.mnuResourceAddSelected.Text = "Add Selected to Queue";
            //
            // mnuResourceAddChecked
            //
            this.mnuResourceAddChecked.Name = "mnuResourceAddChecked";
            this.mnuResourceAddChecked.Size = new System.Drawing.Size(240, 22);
            this.mnuResourceAddChecked.Text = "Add Checked to Queue";
            //
            // mnuResourceSeparator1
            //
            this.mnuResourceSeparator1.Name = "mnuResourceSeparator1";
            this.mnuResourceSeparator1.Size = new System.Drawing.Size(237, 6);
            //
            // mnuResourceCheckSelected
            //
            this.mnuResourceCheckSelected.Name = "mnuResourceCheckSelected";
            this.mnuResourceCheckSelected.Size = new System.Drawing.Size(240, 22);
            this.mnuResourceCheckSelected.Text = "Check Selected";
            //
            // mnuResourceUncheckSelected
            //
            this.mnuResourceUncheckSelected.Name = "mnuResourceUncheckSelected";
            this.mnuResourceUncheckSelected.Size = new System.Drawing.Size(240, 22);
            this.mnuResourceUncheckSelected.Text = "Uncheck Selected";
            //
            // mnuResourceSelectAll
            //
            this.mnuResourceSelectAll.Name = "mnuResourceSelectAll";
            this.mnuResourceSelectAll.Size = new System.Drawing.Size(240, 22);
            this.mnuResourceSelectAll.Text = "Select All";
            //
            // mnuResourceSeparator2
            //
            this.mnuResourceSeparator2.Name = "mnuResourceSeparator2";
            this.mnuResourceSeparator2.Size = new System.Drawing.Size(237, 6);
            //
            // mnuResourceOpenReadOnly
            //
            this.mnuResourceOpenReadOnly.Name = "mnuResourceOpenReadOnly";
            this.mnuResourceOpenReadOnly.Size = new System.Drawing.Size(240, 22);
            this.mnuResourceOpenReadOnly.Text = "Open Resource Read-Only";
            //
            // mnuResourceCopyName
            //
            this.mnuResourceCopyName.Name = "mnuResourceCopyName";
            this.mnuResourceCopyName.Size = new System.Drawing.Size(240, 22);
            this.mnuResourceCopyName.Text = "Copy Resource Name";
            //
            // mnuResourceCopySource
            //
            this.mnuResourceCopySource.Name = "mnuResourceCopySource";
            this.mnuResourceCopySource.Size = new System.Drawing.Size(240, 22);
            this.mnuResourceCopySource.Text = "Copy Source Location";
            //
            // mnuResourceProperties
            //
            this.mnuResourceProperties.Name = "mnuResourceProperties";
            this.mnuResourceProperties.Size = new System.Drawing.Size(240, 22);
            this.mnuResourceProperties.Text = "Resource Properties";
            //
            // cmsExtractionQueue
            //
            this.cmsExtractionQueue.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[] {
                    this.mnuQueueRemoveSelected,
                    this.mnuQueueClear,
                    this.mnuQueueSeparator1,
                    this.mnuQueueValidate,
                    this.mnuQueueSelectAll,
                    this.mnuQueueSeparator2,
                    this.mnuQueueCopyDestination,
                    this.mnuQueueProperties});
            this.cmsExtractionQueue.Name = "cmsExtractionQueue";
            this.cmsExtractionQueue.Size = new System.Drawing.Size(221, 148);
            //
            // mnuQueueRemoveSelected
            //
            this.mnuQueueRemoveSelected.Name = "mnuQueueRemoveSelected";
            this.mnuQueueRemoveSelected.Size = new System.Drawing.Size(220, 22);
            this.mnuQueueRemoveSelected.Text = "Remove Selected";
            //
            // mnuQueueClear
            //
            this.mnuQueueClear.Name = "mnuQueueClear";
            this.mnuQueueClear.Size = new System.Drawing.Size(220, 22);
            this.mnuQueueClear.Text = "Clear Extraction Queue";
            //
            // mnuQueueSeparator1
            //
            this.mnuQueueSeparator1.Name = "mnuQueueSeparator1";
            this.mnuQueueSeparator1.Size = new System.Drawing.Size(217, 6);
            //
            // mnuQueueValidate
            //
            this.mnuQueueValidate.Name = "mnuQueueValidate";
            this.mnuQueueValidate.Size = new System.Drawing.Size(220, 22);
            this.mnuQueueValidate.Text = "Validate Selected";
            //
            // mnuQueueSelectAll
            //
            this.mnuQueueSelectAll.Name = "mnuQueueSelectAll";
            this.mnuQueueSelectAll.Size = new System.Drawing.Size(220, 22);
            this.mnuQueueSelectAll.Text = "Select All";
            //
            // mnuQueueSeparator2
            //
            this.mnuQueueSeparator2.Name = "mnuQueueSeparator2";
            this.mnuQueueSeparator2.Size = new System.Drawing.Size(217, 6);
            //
            // mnuQueueCopyDestination
            //
            this.mnuQueueCopyDestination.Name = "mnuQueueCopyDestination";
            this.mnuQueueCopyDestination.Size = new System.Drawing.Size(220, 22);
            this.mnuQueueCopyDestination.Text = "Copy Destination Path";
            //
            // mnuQueueProperties
            //
            this.mnuQueueProperties.Name = "mnuQueueProperties";
            this.mnuQueueProperties.Size = new System.Drawing.Size(220, 22);
            this.mnuQueueProperties.Text = "Resource Properties";
            //
            // ofdSourceArchive
            //
            this.ofdSourceArchive.AddExtension = false;
            this.ofdSourceArchive.CheckFileExists = true;
            this.ofdSourceArchive.CheckPathExists = true;
            this.ofdSourceArchive.DereferenceLinks = true;
            this.ofdSourceArchive.Filter =
                "Supported Resource Archives|" +
                "*.key;*.bif;*.erf;*.rim;*.mod;*.sav|" +
                "KEY Resource Index (*.key)|*.key|" +
                "BIF Resource Archive (*.bif)|*.bif|" +
                "ERF Resource Archive (*.erf)|*.erf|" +
                "RIM Resource Archive (*.rim)|*.rim|" +
                "MOD Module Archive (*.mod)|*.mod|" +
                "SAV Saved Game Archive (*.sav)|*.sav|" +
                "All Files (*.*)|*.*";
            this.ofdSourceArchive.Multiselect = false;
            this.ofdSourceArchive.RestoreDirectory = true;
            this.ofdSourceArchive.Title = "Select Source Resource Archive";
            this.ofdSourceArchive.ValidateNames = true;
            //
            // fbdSourceDirectory
            //
            this.fbdSourceDirectory.Description =
                "Select a game installation or source resource directory.";
            this.fbdSourceDirectory.ShowNewFolderButton = false;
            //
            // fbdOutputDirectory
            //
            this.fbdOutputDirectory.Description =
                "Select the destination directory for extracted resources.";
            this.fbdOutputDirectory.ShowNewFolderButton = true;
            //
            // sfdExtractionLog
            //
            this.sfdExtractionLog.AddExtension = true;
            this.sfdExtractionLog.CheckPathExists = true;
            this.sfdExtractionLog.DefaultExt = "log";
            this.sfdExtractionLog.FileName = "OdysseyExtraction";
            this.sfdExtractionLog.Filter =
                "Log Files (*.log)|*.log|" +
                "Text Files (*.txt)|*.txt";
            this.sfdExtractionLog.OverwritePrompt = true;
            this.sfdExtractionLog.RestoreDirectory = true;
            this.sfdExtractionLog.Title = "Save Extraction Log";
            this.sfdExtractionLog.ValidateNames = true;
            //
            // erpExtraction
            //
            this.erpExtraction.BlinkStyle =
                System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.erpExtraction.ContainerControl = this;
            //
            // ttpExtraction
            //
            this.ttpExtraction.AutoPopDelay = 5000;
            this.ttpExtraction.InitialDelay = 500;
            this.ttpExtraction.ReshowDelay = 100;
            this.ttpExtraction.ShowAlways = true;
            this.ttpExtraction.SetToolTip(
                this.cboGameInstallation,
                "Select a registered game installation or external resource source.");
            this.ttpExtraction.SetToolTip(
                this.cboSourceType,
                "Select the type of resource container or directory to browse.");
            this.ttpExtraction.SetToolTip(
                this.txtSourcePath,
                "Specify the source archive or directory.");
            this.ttpExtraction.SetToolTip(
                this.btnBrowseSource,
                "Browse for the selected source type.");
            this.ttpExtraction.SetToolTip(
                this.tvwResourceContainers,
                "Browse the available resource containers.");
            this.ttpExtraction.SetToolTip(
                this.txtResourceFilter,
                "Filter available resources by name or resource reference.");
            this.ttpExtraction.SetToolTip(
                this.cboResourceType,
                "Restrict the available resources to a particular resource type.");
            this.ttpExtraction.SetToolTip(
                this.lvwAvailableResources,
                "Check resources and add them to the extraction queue.");
            this.ttpExtraction.SetToolTip(
                this.lvwExtractionQueue,
                "Review resources scheduled for extraction.");
            this.ttpExtraction.SetToolTip(
                this.txtOutputDirectory,
                "Specify the destination directory for extracted resources.");
            this.ttpExtraction.SetToolTip(
                this.chkOrganiseByType,
                "Organise extracted resources into directories by resource type.");
            this.ttpExtraction.SetToolTip(
                this.chkPreserveContainerNames,
                "Preserve the source container identity in the output directory structure.");
            this.ttpExtraction.SetToolTip(
                this.chkIncludeDependencies,
                "Include associated resources where dependencies can be resolved.");
            this.ttpExtraction.SetToolTip(
                this.chkGenerateManifest,
                "Generate a manifest containing resource and extraction metadata.");
            this.ttpExtraction.SetToolTip(
                this.cboConflictResolution,
                "Specify how existing destination files should be handled.");
            this.ttpExtraction.SetToolTip(
                this.chkOpenOutputDirectory,
                "Open the destination directory after successful extraction.");
            this.ttpExtraction.SetToolTip(
                this.btnViewLog,
                "Display the extraction log.");
            this.ttpExtraction.SetToolTip(
                this.btnExtractResources,
                "Extract all resources currently in the extraction queue.");
            this.ttpExtraction.SetToolTip(
                this.btnStopExtraction,
                "Request cancellation of the current extraction operation.");
            //
            // bgwResourceExtraction
            //
            this.bgwResourceExtraction.WorkerReportsProgress = true;
            this.bgwResourceExtraction.WorkerSupportsCancellation = true;
            //
            // OdysseyExtractResourceForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(1000, 760);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnStopExtraction);
            this.Controls.Add(this.btnExtractResources);
            this.Controls.Add(this.btnViewLog);
            this.Controls.Add(this.prgExtraction);
            this.Controls.Add(this.lblExtractionStatus);
            this.Controls.Add(this.lblSeparator);
            this.Controls.Add(this.grpExtractionDestination);
            this.Controls.Add(this.spcExtractionWorkspace);
            this.Controls.Add(this.grpExtractionSource);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle =
                System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(950, 700);
            this.Name = "OdysseyExtractResourceForm";
            this.ShowInTaskbar = false;
            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Odyssey Desktop - Extract Resources";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpExtractionSource.ResumeLayout(false);
            this.grpExtractionSource.PerformLayout();
            this.spcExtractionWorkspace.Panel1.ResumeLayout(false);
            this.spcExtractionWorkspace.Panel1.PerformLayout();
            this.spcExtractionWorkspace.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcExtractionWorkspace)).EndInit();
            this.spcExtractionWorkspace.ResumeLayout(false);
            this.tlsResourceContainers.ResumeLayout(false);
            this.tlsResourceContainers.PerformLayout();
            this.tabExtractionWorkspace.ResumeLayout(false);
            this.tpgAvailableResources.ResumeLayout(false);
            this.tpgAvailableResources.PerformLayout();
            this.tpgExtractionQueue.ResumeLayout(false);
            this.tpgExtractionQueue.PerformLayout();
            this.tpgExtractionLog.ResumeLayout(false);
            this.tpgExtractionLog.PerformLayout();
            this.pnlResourceFilter.ResumeLayout(false);
            this.pnlResourceFilter.PerformLayout();
            this.tlsAvailableResources.ResumeLayout(false);
            this.tlsAvailableResources.PerformLayout();
            this.tlsExtractionQueue.ResumeLayout(false);
            this.tlsExtractionQueue.PerformLayout();
            this.tlsExtractionLog.ResumeLayout(false);
            this.tlsExtractionLog.PerformLayout();
            this.grpExtractionDestination.ResumeLayout(false);
            this.grpExtractionDestination.PerformLayout();
            this.cmsResourceContainers.ResumeLayout(false);
            this.cmsAvailableResources.ResumeLayout(false);
            this.cmsExtractionQueue.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.erpExtraction)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblFormTitle;
        private System.Windows.Forms.Label lblFormDescription;
        private System.Windows.Forms.GroupBox grpExtractionSource;
        private System.Windows.Forms.Label lblGameInstallation;
        private System.Windows.Forms.ComboBox cboGameInstallation;
        private System.Windows.Forms.Label lblSourceType;
        private System.Windows.Forms.ComboBox cboSourceType;
        private System.Windows.Forms.Label lblSourcePath;
        private System.Windows.Forms.TextBox txtSourcePath;
        private System.Windows.Forms.Button btnBrowseSource;
        private System.Windows.Forms.SplitContainer spcExtractionWorkspace;
        private System.Windows.Forms.Label lblResourceContainers;
        private System.Windows.Forms.TreeView tvwResourceContainers;
        private System.Windows.Forms.ToolStrip tlsResourceContainers;
        private System.Windows.Forms.ToolStripButton tsbRefreshContainers;
        private System.Windows.Forms.ToolStripButton tsbExpandContainers;
        private System.Windows.Forms.ToolStripButton tsbCollapseContainers;
        private System.Windows.Forms.TabControl tabExtractionWorkspace;
        private System.Windows.Forms.TabPage tpgAvailableResources;
        private System.Windows.Forms.TabPage tpgExtractionQueue;
        private System.Windows.Forms.TabPage tpgExtractionLog;
        private System.Windows.Forms.Panel pnlResourceFilter;
        private System.Windows.Forms.Label lblResourceFilter;
        private System.Windows.Forms.TextBox txtResourceFilter;
        private System.Windows.Forms.ComboBox cboResourceType;
        private System.Windows.Forms.Button btnClearFilter;
        private System.Windows.Forms.ToolStrip tlsAvailableResources;
        private System.Windows.Forms.ToolStripButton tsbCheckAllResources;
        private System.Windows.Forms.ToolStripButton tsbUncheckAllResources;
        private System.Windows.Forms.ToolStripSeparator tlsAvailableSeparator1;
        private System.Windows.Forms.ToolStripButton tsbAddCheckedToQueue;
        private System.Windows.Forms.ToolStripButton tsbAddContainerToQueue;
        private System.Windows.Forms.ListView lvwAvailableResources;
        private System.Windows.Forms.ColumnHeader colResourceName;
        private System.Windows.Forms.ColumnHeader colResourceType;
        private System.Windows.Forms.ColumnHeader colResourceSize;
        private System.Windows.Forms.ColumnHeader colResourceContainer;
        private System.Windows.Forms.ColumnHeader colResourceStatus;
        private System.Windows.Forms.ColumnHeader colResourceLocation;
        private System.Windows.Forms.ToolStrip tlsExtractionQueue;
        private System.Windows.Forms.ToolStripButton tsbRemoveQueuedResources;
        private System.Windows.Forms.ToolStripButton tsbClearExtractionQueue;
        private System.Windows.Forms.ToolStripSeparator tlsQueueSeparator1;
        private System.Windows.Forms.ToolStripButton tsbValidateQueue;
        private System.Windows.Forms.ListView lvwExtractionQueue;
        private System.Windows.Forms.ColumnHeader colQueueResourceName;
        private System.Windows.Forms.ColumnHeader colQueueResourceType;
        private System.Windows.Forms.ColumnHeader colQueueResourceSize;
        private System.Windows.Forms.ColumnHeader colQueueResourceSource;
        private System.Windows.Forms.ColumnHeader colQueueDestination;
        private System.Windows.Forms.ColumnHeader colQueueStatus;
        private System.Windows.Forms.ToolStrip tlsExtractionLog;
        private System.Windows.Forms.ToolStripButton tsbClearLog;
        private System.Windows.Forms.ToolStripButton tsbSaveLog;
        private System.Windows.Forms.RichTextBox rtbExtractionLog;
        private System.Windows.Forms.GroupBox grpExtractionDestination;
        private System.Windows.Forms.Label lblOutputDirectory;
        private System.Windows.Forms.TextBox txtOutputDirectory;
        private System.Windows.Forms.Button btnBrowseOutput;
        private System.Windows.Forms.CheckBox chkOrganiseByType;
        private System.Windows.Forms.CheckBox chkPreserveContainerNames;
        private System.Windows.Forms.CheckBox chkIncludeDependencies;
        private System.Windows.Forms.CheckBox chkGenerateManifest;
        private System.Windows.Forms.Label lblConflictResolution;
        private System.Windows.Forms.ComboBox cboConflictResolution;
        private System.Windows.Forms.CheckBox chkOpenOutputDirectory;
        private System.Windows.Forms.Label lblSeparator;
        private System.Windows.Forms.Label lblExtractionStatus;
        private System.Windows.Forms.ProgressBar prgExtraction;
        private System.Windows.Forms.Button btnViewLog;
        private System.Windows.Forms.Button btnExtractResources;
        private System.Windows.Forms.Button btnStopExtraction;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.ContextMenuStrip cmsResourceContainers;
        private System.Windows.Forms.ToolStripMenuItem mnuContainerRefresh;
        private System.Windows.Forms.ToolStripSeparator mnuContainerSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuContainerAddToQueue;
        private System.Windows.Forms.ToolStripSeparator mnuContainerSeparator2;
        private System.Windows.Forms.ToolStripMenuItem mnuContainerExpandAll;
        private System.Windows.Forms.ToolStripMenuItem mnuContainerCollapseAll;
        private System.Windows.Forms.ToolStripMenuItem mnuContainerProperties;
        private System.Windows.Forms.ContextMenuStrip cmsAvailableResources;
        private System.Windows.Forms.ToolStripMenuItem mnuResourceAddSelected;
        private System.Windows.Forms.ToolStripMenuItem mnuResourceAddChecked;
        private System.Windows.Forms.ToolStripSeparator mnuResourceSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuResourceCheckSelected;
        private System.Windows.Forms.ToolStripMenuItem mnuResourceUncheckSelected;
        private System.Windows.Forms.ToolStripMenuItem mnuResourceSelectAll;
        private System.Windows.Forms.ToolStripSeparator mnuResourceSeparator2;
        private System.Windows.Forms.ToolStripMenuItem mnuResourceOpenReadOnly;
        private System.Windows.Forms.ToolStripMenuItem mnuResourceCopyName;
        private System.Windows.Forms.ToolStripMenuItem mnuResourceCopySource;
        private System.Windows.Forms.ToolStripMenuItem mnuResourceProperties;
        private System.Windows.Forms.ContextMenuStrip cmsExtractionQueue;
        private System.Windows.Forms.ToolStripMenuItem mnuQueueRemoveSelected;
        private System.Windows.Forms.ToolStripMenuItem mnuQueueClear;
        private System.Windows.Forms.ToolStripSeparator mnuQueueSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuQueueValidate;
        private System.Windows.Forms.ToolStripMenuItem mnuQueueSelectAll;
        private System.Windows.Forms.ToolStripSeparator mnuQueueSeparator2;
        private System.Windows.Forms.ToolStripMenuItem mnuQueueCopyDestination;
        private System.Windows.Forms.ToolStripMenuItem mnuQueueProperties;
        private System.Windows.Forms.OpenFileDialog ofdSourceArchive;
        private System.Windows.Forms.FolderBrowserDialog fbdSourceDirectory;
        private System.Windows.Forms.FolderBrowserDialog fbdOutputDirectory;
        private System.Windows.Forms.SaveFileDialog sfdExtractionLog;
        private System.Windows.Forms.ErrorProvider erpExtraction;
        private System.Windows.Forms.ToolTip ttpExtraction;
        private System.ComponentModel.BackgroundWorker bgwResourceExtraction;
    }
}
