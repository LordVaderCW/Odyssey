
namespace OdysseyDesktop.Forms.ToolsMenu
{
    partial class OdysseyResourceValidatorForm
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

            this.tlsValidator = new System.Windows.Forms.ToolStrip();
            this.tsbAddResources = new System.Windows.Forms.ToolStripButton();
            this.tsbAddFolder = new System.Windows.Forms.ToolStripButton();
            this.tsbAddProject = new System.Windows.Forms.ToolStripButton();
            this.tsbRemoveSelected = new System.Windows.Forms.ToolStripButton();
            this.tsbClearQueue = new System.Windows.Forms.ToolStripButton();
            this.tlsSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbValidateSelected = new System.Windows.Forms.ToolStripButton();
            this.tsbValidateAll = new System.Windows.Forms.ToolStripButton();
            this.tsbCancelValidation = new System.Windows.Forms.ToolStripButton();
            this.tlsSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbExportReport = new System.Windows.Forms.ToolStripButton();

            this.grpValidationConfiguration = new System.Windows.Forms.GroupBox();
            this.lblTargetGame = new System.Windows.Forms.Label();
            this.cboTargetGame = new System.Windows.Forms.ComboBox();
            this.lblValidationProfile = new System.Windows.Forms.Label();
            this.cboValidationProfile = new System.Windows.Forms.ComboBox();
            this.lblResourceScope = new System.Windows.Forms.Label();
            this.cboResourceScope = new System.Windows.Forms.ComboBox();
            this.lblDependencySource = new System.Windows.Forms.Label();
            this.cboDependencySource = new System.Windows.Forms.ComboBox();

            this.spcMain = new System.Windows.Forms.SplitContainer();
            this.spcResources = new System.Windows.Forms.SplitContainer();

            this.lblResourceQueue = new System.Windows.Forms.Label();
            this.lvwResourceQueue = new System.Windows.Forms.ListView();
            this.colResourceName = new System.Windows.Forms.ColumnHeader();
            this.colResourceType = new System.Windows.Forms.ColumnHeader();
            this.colResourceStatus = new System.Windows.Forms.ColumnHeader();
            this.colResourceErrors = new System.Windows.Forms.ColumnHeader();
            this.colResourceWarnings = new System.Windows.Forms.ColumnHeader();
            this.colResourceSize = new System.Windows.Forms.ColumnHeader();

            this.tabValidationSettings = new System.Windows.Forms.TabControl();
            this.tpgValidationRules = new System.Windows.Forms.TabPage();
            this.tpgResourceProperties = new System.Windows.Forms.TabPage();
            this.tpgValidationOptions = new System.Windows.Forms.TabPage();

            this.clbValidationRules = new System.Windows.Forms.CheckedListBox();
            this.pnlRuleActions = new System.Windows.Forms.Panel();
            this.btnSelectAllRules = new System.Windows.Forms.Button();
            this.btnClearAllRules = new System.Windows.Forms.Button();
            this.prgResourceProperties = new System.Windows.Forms.PropertyGrid();

            this.chkIncludeSubdirectories = new System.Windows.Forms.CheckBox();
            this.chkValidateArchiveContents = new System.Windows.Forms.CheckBox();
            this.chkResolveDependencies = new System.Windows.Forms.CheckBox();
            this.chkDetectDuplicateResources = new System.Windows.Forms.CheckBox();
            this.chkContinueOnError = new System.Windows.Forms.CheckBox();
            this.chkWarningsAsErrors = new System.Windows.Forms.CheckBox();
            this.chkGenerateReport = new System.Windows.Forms.CheckBox();
            this.chkIncludePassedResources = new System.Windows.Forms.CheckBox();
            this.chkVerboseLogging = new System.Windows.Forms.CheckBox();

            this.tabDiagnostics = new System.Windows.Forms.TabControl();
            this.tpgValidationResults = new System.Windows.Forms.TabPage();
            this.tpgOutputLog = new System.Windows.Forms.TabPage();
            this.tpgDependencies = new System.Windows.Forms.TabPage();
            this.tpgSummary = new System.Windows.Forms.TabPage();

            this.tlsValidationResults = new System.Windows.Forms.ToolStrip();
            this.tsbShowErrors = new System.Windows.Forms.ToolStripButton();
            this.tsbShowWarnings = new System.Windows.Forms.ToolStripButton();
            this.tsbShowMessages = new System.Windows.Forms.ToolStripButton();
            this.tsbShowPassed = new System.Windows.Forms.ToolStripButton();
            this.tlsResultsSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbClearResults = new System.Windows.Forms.ToolStripButton();

            this.lvwValidationResults = new System.Windows.Forms.ListView();
            this.colResultSeverity = new System.Windows.Forms.ColumnHeader();
            this.colResultCode = new System.Windows.Forms.ColumnHeader();
            this.colResultResource = new System.Windows.Forms.ColumnHeader();
            this.colResultDescription = new System.Windows.Forms.ColumnHeader();
            this.colResultRule = new System.Windows.Forms.ColumnHeader();
            this.colResultLocation = new System.Windows.Forms.ColumnHeader();

            this.tlsOutputLog = new System.Windows.Forms.ToolStrip();
            this.tsbClearOutput = new System.Windows.Forms.ToolStripButton();
            this.tsbCopyOutput = new System.Windows.Forms.ToolStripButton();
            this.tsbSaveOutput = new System.Windows.Forms.ToolStripButton();
            this.rtbOutputLog = new System.Windows.Forms.RichTextBox();

            this.spcDependencies = new System.Windows.Forms.SplitContainer();
            this.tvwDependencies = new System.Windows.Forms.TreeView();
            this.lvwDependencyDetails = new System.Windows.Forms.ListView();
            this.colDependencyName = new System.Windows.Forms.ColumnHeader();
            this.colDependencyType = new System.Windows.Forms.ColumnHeader();
            this.colDependencyStatus = new System.Windows.Forms.ColumnHeader();
            this.colDependencySource = new System.Windows.Forms.ColumnHeader();

            this.prgValidationSummary = new System.Windows.Forms.PropertyGrid();

            this.pnlFooter = new System.Windows.Forms.Panel();
            this.prbValidationProgress = new System.Windows.Forms.ProgressBar();
            this.lblValidationProgress = new System.Windows.Forms.Label();
            this.btnValidateSelected = new System.Windows.Forms.Button();
            this.btnValidateAll = new System.Windows.Forms.Button();
            this.btnCancelValidation = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();

            this.stsValidator = new System.Windows.Forms.StatusStrip();
            this.stlStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlQueuedCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlPassedCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlFailedCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlErrorCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlWarningCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlElapsedTime = new System.Windows.Forms.ToolStripStatusLabel();

            this.cmsResourceQueue = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuQueueValidateSelected = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQueueSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuQueueOpenResource = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQueueOpenLocation = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQueueViewDependencies = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQueueSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuQueueRemoveSelected = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQueueClear = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQueueProperties = new System.Windows.Forms.ToolStripMenuItem();

            this.cmsValidationResults = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuResultOpenResource = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuResultViewDetails = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuResultCopy = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuResultCopyAll = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuResultRevalidate = new System.Windows.Forms.ToolStripMenuItem();

            this.ofdResources = new System.Windows.Forms.OpenFileDialog();
            this.fbdResourceDirectory = new System.Windows.Forms.FolderBrowserDialog();
            this.sfdValidationReport = new System.Windows.Forms.SaveFileDialog();
            this.sfdOutputLog = new System.Windows.Forms.SaveFileDialog();

            this.erpValidator = new System.Windows.Forms.ErrorProvider(this.components);
            this.ttpValidator = new System.Windows.Forms.ToolTip(this.components);
            this.bgwValidation = new System.ComponentModel.BackgroundWorker();

            this.components.Add(this.ofdResources);
            this.components.Add(this.fbdResourceDirectory);
            this.components.Add(this.sfdValidationReport);
            this.components.Add(this.sfdOutputLog);
            this.components.Add(this.bgwValidation);

            this.pnlHeader.SuspendLayout();
            this.tlsValidator.SuspendLayout();
            this.grpValidationConfiguration.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.spcMain)).BeginInit();
            this.spcMain.Panel1.SuspendLayout();
            this.spcMain.Panel2.SuspendLayout();
            this.spcMain.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.spcResources)).BeginInit();
            this.spcResources.Panel1.SuspendLayout();
            this.spcResources.Panel2.SuspendLayout();
            this.spcResources.SuspendLayout();

            this.tabValidationSettings.SuspendLayout();
            this.tpgValidationRules.SuspendLayout();
            this.tpgResourceProperties.SuspendLayout();
            this.tpgValidationOptions.SuspendLayout();
            this.pnlRuleActions.SuspendLayout();

            this.tabDiagnostics.SuspendLayout();
            this.tpgValidationResults.SuspendLayout();
            this.tpgOutputLog.SuspendLayout();
            this.tpgDependencies.SuspendLayout();
            this.tpgSummary.SuspendLayout();

            this.tlsValidationResults.SuspendLayout();
            this.tlsOutputLog.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.spcDependencies)).BeginInit();
            this.spcDependencies.Panel1.SuspendLayout();
            this.spcDependencies.Panel2.SuspendLayout();
            this.spcDependencies.SuspendLayout();

            this.pnlFooter.SuspendLayout();
            this.stsValidator.SuspendLayout();
            this.cmsResourceQueue.SuspendLayout();
            this.cmsValidationResults.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.erpValidator)).BeginInit();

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
            this.pnlHeader.Size = new System.Drawing.Size(1050, 72);
            this.pnlHeader.TabIndex = 0;

            //
            // lblFormTitle
            //
            this.lblFormTitle.AutoSize = true;
            this.lblFormTitle.Font = new System.Drawing.Font(
                "Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblFormTitle.ForeColor =
                System.Drawing.Color.FromArgb(35, 52, 75);
            this.lblFormTitle.Location = new System.Drawing.Point(12, 8);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.TabIndex = 0;
            this.lblFormTitle.Text = "Resource Validator";

            //
            // lblFormDescription
            //
            this.lblFormDescription.AutoSize = true;
            this.lblFormDescription.ForeColor =
                System.Drawing.SystemColors.GrayText;
            this.lblFormDescription.Location = new System.Drawing.Point(15, 45);
            this.lblFormDescription.Name = "lblFormDescription";
            this.lblFormDescription.TabIndex = 1;
            this.lblFormDescription.Text =
                "Inspect resource integrity, dependencies and target game compatibility.";

            //
            // tlsValidator
            //
            this.tlsValidator.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.tlsValidator.AutoSize = false;
            this.tlsValidator.Dock = System.Windows.Forms.DockStyle.None;
            this.tlsValidator.GripStyle =
                System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsValidator.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[] {
                    this.tsbAddResources,
                    this.tsbAddFolder,
                    this.tsbAddProject,
                    this.tsbRemoveSelected,
                    this.tsbClearQueue,
                    this.tlsSeparator1,
                    this.tsbValidateSelected,
                    this.tsbValidateAll,
                    this.tsbCancelValidation,
                    this.tlsSeparator2,
                    this.tsbExportReport});
            this.tlsValidator.Location = new System.Drawing.Point(0, 72);
            this.tlsValidator.Name = "tlsValidator";
            this.tlsValidator.Size = new System.Drawing.Size(1050, 28);
            this.tlsValidator.TabIndex = 1;

            //
            // tsbAddResources
            //
            this.tsbAddResources.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbAddResources.Name = "tsbAddResources";
            this.tsbAddResources.Text = "Add Resources...";

            //
            // tsbAddFolder
            //
            this.tsbAddFolder.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbAddFolder.Name = "tsbAddFolder";
            this.tsbAddFolder.Text = "Add Folder...";

            //
            // tsbAddProject
            //
            this.tsbAddProject.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbAddProject.Name = "tsbAddProject";
            this.tsbAddProject.Text = "Add Project";

            //
            // tsbRemoveSelected
            //
            this.tsbRemoveSelected.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRemoveSelected.Name = "tsbRemoveSelected";
            this.tsbRemoveSelected.Text = "Remove Selected";

            //
            // tsbClearQueue
            //
            this.tsbClearQueue.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbClearQueue.Name = "tsbClearQueue";
            this.tsbClearQueue.Text = "Clear Queue";

            //
            // tlsSeparator1
            //
            this.tlsSeparator1.Name = "tlsSeparator1";

            //
            // tsbValidateSelected
            //
            this.tsbValidateSelected.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbValidateSelected.Name = "tsbValidateSelected";
            this.tsbValidateSelected.Text = "Validate Selected";

            //
            // tsbValidateAll
            //
            this.tsbValidateAll.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbValidateAll.Name = "tsbValidateAll";
            this.tsbValidateAll.Text = "Validate All";

            //
            // tsbCancelValidation
            //
            this.tsbCancelValidation.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbCancelValidation.Name = "tsbCancelValidation";
            this.tsbCancelValidation.Text = "Cancel Validation";

            //
            // tlsSeparator2
            //
            this.tlsSeparator2.Name = "tlsSeparator2";

            //
            // tsbExportReport
            //
            this.tsbExportReport.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbExportReport.Name = "tsbExportReport";
            this.tsbExportReport.Text = "Export Report...";

            //
            // grpValidationConfiguration
            //
            this.grpValidationConfiguration.Anchor =
                ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Left |
                    System.Windows.Forms.AnchorStyles.Right));
            this.grpValidationConfiguration.Controls.Add(this.lblTargetGame);
            this.grpValidationConfiguration.Controls.Add(this.cboTargetGame);
            this.grpValidationConfiguration.Controls.Add(this.lblValidationProfile);
            this.grpValidationConfiguration.Controls.Add(this.cboValidationProfile);
            this.grpValidationConfiguration.Controls.Add(this.lblResourceScope);
            this.grpValidationConfiguration.Controls.Add(this.cboResourceScope);
            this.grpValidationConfiguration.Controls.Add(this.lblDependencySource);
            this.grpValidationConfiguration.Controls.Add(this.cboDependencySource);
            this.grpValidationConfiguration.Location =
                new System.Drawing.Point(12, 110);
            this.grpValidationConfiguration.Name = "grpValidationConfiguration";
            this.grpValidationConfiguration.Size =
                new System.Drawing.Size(1026, 86);
            this.grpValidationConfiguration.TabIndex = 2;
            this.grpValidationConfiguration.TabStop = false;
            this.grpValidationConfiguration.Text = "Validation Configuration";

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
            this.cboTargetGame.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTargetGame.FormattingEnabled = true;
            this.cboTargetGame.Items.AddRange(new object[] {
                "Select a target game...",
                "Knights of the Old Republic",
                "Knights of the Old Republic II"});
            this.cboTargetGame.Location = new System.Drawing.Point(133, 20);
            this.cboTargetGame.Name = "cboTargetGame";
            this.cboTargetGame.Size = new System.Drawing.Size(352, 21);
            this.cboTargetGame.TabIndex = 1;

            //
            // lblValidationProfile
            //
            this.lblValidationProfile.AutoSize = true;
            this.lblValidationProfile.Location =
                new System.Drawing.Point(12, 53);
            this.lblValidationProfile.Name = "lblValidationProfile";
            this.lblValidationProfile.TabIndex = 2;
            this.lblValidationProfile.Text = "Validation Profile:";

            //
            // cboValidationProfile
            //
            this.cboValidationProfile.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboValidationProfile.FormattingEnabled = true;
            this.cboValidationProfile.Items.AddRange(new object[] {
                "Quick Validation",
                "Standard Validation",
                "Comprehensive Validation",
                "Dependency Validation",
                "Game Compatibility Validation",
                "Custom Validation"});
            this.cboValidationProfile.Location =
                new System.Drawing.Point(133, 50);
            this.cboValidationProfile.Name = "cboValidationProfile";
            this.cboValidationProfile.Size = new System.Drawing.Size(352, 21);
            this.cboValidationProfile.TabIndex = 3;

            //
            // lblResourceScope
            //
            this.lblResourceScope.AutoSize = true;
            this.lblResourceScope.Location =
                new System.Drawing.Point(505, 23);
            this.lblResourceScope.Name = "lblResourceScope";
            this.lblResourceScope.TabIndex = 4;
            this.lblResourceScope.Text = "Resource Scope:";

            //
            // cboResourceScope
            //
            this.cboResourceScope.Anchor =
                ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Left |
                    System.Windows.Forms.AnchorStyles.Right));
            this.cboResourceScope.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboResourceScope.FormattingEnabled = true;
            this.cboResourceScope.Items.AddRange(new object[] {
                "Queued Resources",
                "Selected Resources",
                "Active Project",
                "Game Override Directory",
                "Game Modules",
                "Entire Game Installation"});
            this.cboResourceScope.Location =
                new System.Drawing.Point(635, 20);
            this.cboResourceScope.Name = "cboResourceScope";
            this.cboResourceScope.Size = new System.Drawing.Size(377, 21);
            this.cboResourceScope.TabIndex = 5;

            //
            // lblDependencySource
            //
            this.lblDependencySource.AutoSize = true;
            this.lblDependencySource.Location =
                new System.Drawing.Point(505, 53);
            this.lblDependencySource.Name = "lblDependencySource";
            this.lblDependencySource.TabIndex = 6;
            this.lblDependencySource.Text = "Dependency Source:";

            //
            // cboDependencySource
            //
            this.cboDependencySource.Anchor =
                ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Left |
                    System.Windows.Forms.AnchorStyles.Right));
            this.cboDependencySource.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDependencySource.FormattingEnabled = true;
            this.cboDependencySource.Items.AddRange(new object[] {
                "Queued Resources Only",
                "Active Project",
                "Game Installation",
                "Project and Game Installation"});
            this.cboDependencySource.Location =
                new System.Drawing.Point(635, 50);
            this.cboDependencySource.Name = "cboDependencySource";
            this.cboDependencySource.Size = new System.Drawing.Size(377, 21);
            this.cboDependencySource.TabIndex = 7;

            //
            // spcMain
            //
            this.spcMain.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.spcMain.FixedPanel = System.Windows.Forms.FixedPanel.None;
            this.spcMain.IsSplitterFixed = false;
            this.spcMain.Location = new System.Drawing.Point(12, 208);
            this.spcMain.Name = "spcMain";
            this.spcMain.Orientation =
                System.Windows.Forms.Orientation.Horizontal;
            this.spcMain.Panel1.Controls.Add(this.spcResources);
            this.spcMain.Panel2.Controls.Add(this.tabDiagnostics);
            this.spcMain.Size = new System.Drawing.Size(1026, 584);
            this.spcMain.SplitterWidth = 6;
            this.spcMain.SplitterDistance = 364;
            this.spcMain.Panel1MinSize = 120;
            this.spcMain.Panel2MinSize = 100;
            this.spcMain.TabIndex = 3;

            //
            // spcResources
            //
            this.spcResources.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spcResources.FixedPanel = System.Windows.Forms.FixedPanel.None;
            this.spcResources.IsSplitterFixed = false;
            this.spcResources.Location = new System.Drawing.Point(0, 0);
            this.spcResources.Name = "spcResources";
            this.spcResources.Panel1.Controls.Add(this.lvwResourceQueue);
            this.spcResources.Panel1.Controls.Add(this.lblResourceQueue);
            this.spcResources.Panel2.Controls.Add(this.tabValidationSettings);
            this.spcResources.Size = new System.Drawing.Size(1026, 232);
            this.spcResources.SplitterWidth = 6;
            this.spcResources.SplitterDistance = 650;
            this.spcResources.Panel1MinSize = 240;
            this.spcResources.Panel2MinSize = 240;
            this.spcResources.TabIndex = 0;

            //
            // lblResourceQueue
            //
            this.lblResourceQueue.BackColor =
                System.Drawing.SystemColors.ControlLight;
            this.lblResourceQueue.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblResourceQueue.Font = new System.Drawing.Font(
                "Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblResourceQueue.Location = new System.Drawing.Point(0, 0);
            this.lblResourceQueue.Name = "lblResourceQueue";
            this.lblResourceQueue.Padding =
                new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.lblResourceQueue.Size = new System.Drawing.Size(650, 24);
            this.lblResourceQueue.TabIndex = 0;
            this.lblResourceQueue.Text = "Resource Validation Queue";
            this.lblResourceQueue.TextAlign =
                System.Drawing.ContentAlignment.MiddleLeft;

            //
            // lvwResourceQueue
            //
            this.lvwResourceQueue.AllowColumnReorder = true;
            this.lvwResourceQueue.AllowDrop = true;
            this.lvwResourceQueue.Columns.AddRange(
                new System.Windows.Forms.ColumnHeader[] {
                    this.colResourceName,
                    this.colResourceType,
                    this.colResourceStatus,
                    this.colResourceErrors,
                    this.colResourceWarnings,
                    this.colResourceSize});
            this.lvwResourceQueue.ContextMenuStrip = this.cmsResourceQueue;
            this.lvwResourceQueue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwResourceQueue.FullRowSelect = true;
            this.lvwResourceQueue.HideSelection = false;
            this.lvwResourceQueue.Location = new System.Drawing.Point(0, 24);
            this.lvwResourceQueue.MultiSelect = true;
            this.lvwResourceQueue.Name = "lvwResourceQueue";
            this.lvwResourceQueue.ShowItemToolTips = true;
            this.lvwResourceQueue.Size = new System.Drawing.Size(650, 208);
            this.lvwResourceQueue.TabIndex = 1;
            this.lvwResourceQueue.UseCompatibleStateImageBehavior = false;
            this.lvwResourceQueue.View = System.Windows.Forms.View.Details;

            //
            // colResourceName
            //
            this.colResourceName.Text = "Resource Name";
            this.colResourceName.Width = 180;

            //
            // colResourceType
            //
            this.colResourceType.Text = "Type";
            this.colResourceType.Width = 65;

            //
            // colResourceStatus
            //
            this.colResourceStatus.Text = "Status";
            this.colResourceStatus.Width = 125;

            //
            // colResourceErrors
            //
            this.colResourceErrors.Text = "Errors";
            this.colResourceErrors.TextAlign =
                System.Windows.Forms.HorizontalAlignment.Right;
            this.colResourceErrors.Width = 65;

            //
            // colResourceWarnings
            //
            this.colResourceWarnings.Text = "Warnings";
            this.colResourceWarnings.TextAlign =
                System.Windows.Forms.HorizontalAlignment.Right;
            this.colResourceWarnings.Width = 80;

            //
            // colResourceSize
            //
            this.colResourceSize.Text = "Size";
            this.colResourceSize.TextAlign =
                System.Windows.Forms.HorizontalAlignment.Right;
            this.colResourceSize.Width = 100;

            //
            // tabValidationSettings
            //
            this.tabValidationSettings.Controls.Add(this.tpgValidationRules);
            this.tabValidationSettings.Controls.Add(this.tpgResourceProperties);
            this.tabValidationSettings.Controls.Add(this.tpgValidationOptions);
            this.tabValidationSettings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabValidationSettings.Location = new System.Drawing.Point(0, 0);
            this.tabValidationSettings.Name = "tabValidationSettings";
            this.tabValidationSettings.SelectedIndex = 0;
            this.tabValidationSettings.Size = new System.Drawing.Size(370, 232);
            this.tabValidationSettings.TabIndex = 0;

            //
            // tpgValidationRules
            //
            this.tpgValidationRules.Controls.Add(this.clbValidationRules);
            this.tpgValidationRules.Controls.Add(this.pnlRuleActions);
            this.tpgValidationRules.Location = new System.Drawing.Point(4, 22);
            this.tpgValidationRules.Name = "tpgValidationRules";
            this.tpgValidationRules.Padding =
                new System.Windows.Forms.Padding(3);
            this.tpgValidationRules.Size = new System.Drawing.Size(362, 206);
            this.tpgValidationRules.TabIndex = 0;
            this.tpgValidationRules.Text = "Validation Rules";
            this.tpgValidationRules.UseVisualStyleBackColor = true;

            //
            // clbValidationRules
            //
            this.clbValidationRules.CheckOnClick = true;
            this.clbValidationRules.Dock = System.Windows.Forms.DockStyle.Fill;
            this.clbValidationRules.FormattingEnabled = true;
            this.clbValidationRules.HorizontalScrollbar = true;
            this.clbValidationRules.IntegralHeight = false;
            this.clbValidationRules.Items.AddRange(new object[] {
                "File format and header integrity",
                "Binary structure and offsets",
                "Resource references and dependencies",
                "Target game compatibility",
                "GFF fields and data types",
                "2DA column and row integrity",
                "TLK string references",
                "Dialogue node and link integrity",
                "Script bytecode validation",
                "Archive entry integrity",
                "Model geometry and references",
                "Walkmesh topology and indices",
                "Texture and image integrity",
                "Module and area relationships",
                "Resource naming conventions",
                "Duplicate resource detection"});
            this.clbValidationRules.Location =
                new System.Drawing.Point(3, 3);
            this.clbValidationRules.Name = "clbValidationRules";
            this.clbValidationRules.Size =
                new System.Drawing.Size(356, 170);
            this.clbValidationRules.TabIndex = 0;

            //
            // pnlRuleActions
            //
            this.pnlRuleActions.Controls.Add(this.btnSelectAllRules);
            this.pnlRuleActions.Controls.Add(this.btnClearAllRules);
            this.pnlRuleActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlRuleActions.Location = new System.Drawing.Point(3, 173);
            this.pnlRuleActions.Name = "pnlRuleActions";
            this.pnlRuleActions.Size = new System.Drawing.Size(356, 30);
            this.pnlRuleActions.TabIndex = 1;

            //
            // btnSelectAllRules
            //
            this.btnSelectAllRules.Location = new System.Drawing.Point(0, 4);
            this.btnSelectAllRules.Name = "btnSelectAllRules";
            this.btnSelectAllRules.Size = new System.Drawing.Size(100, 24);
            this.btnSelectAllRules.TabIndex = 0;
            this.btnSelectAllRules.Text = "Select All";
            this.btnSelectAllRules.UseVisualStyleBackColor = true;

            //
            // btnClearAllRules
            //
            this.btnClearAllRules.Location = new System.Drawing.Point(106, 4);
            this.btnClearAllRules.Name = "btnClearAllRules";
            this.btnClearAllRules.Size = new System.Drawing.Size(100, 24);
            this.btnClearAllRules.TabIndex = 1;
            this.btnClearAllRules.Text = "Clear All";
            this.btnClearAllRules.UseVisualStyleBackColor = true;

            //
            // tpgResourceProperties
            //
            this.tpgResourceProperties.Controls.Add(this.prgResourceProperties);
            this.tpgResourceProperties.Location =
                new System.Drawing.Point(4, 22);
            this.tpgResourceProperties.Name = "tpgResourceProperties";
            this.tpgResourceProperties.Padding =
                new System.Windows.Forms.Padding(3);
            this.tpgResourceProperties.Size =
                new System.Drawing.Size(362, 206);
            this.tpgResourceProperties.TabIndex = 1;
            this.tpgResourceProperties.Text = "Resource Properties";
            this.tpgResourceProperties.UseVisualStyleBackColor = true;

            //
            // prgResourceProperties
            //
            this.prgResourceProperties.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.prgResourceProperties.HelpVisible = true;
            this.prgResourceProperties.Location =
                new System.Drawing.Point(3, 3);
            this.prgResourceProperties.Name = "prgResourceProperties";
            this.prgResourceProperties.PropertySort =
                System.Windows.Forms.PropertySort.Categorized;
            this.prgResourceProperties.Size =
                new System.Drawing.Size(356, 200);
            this.prgResourceProperties.TabIndex = 0;
            this.prgResourceProperties.ToolbarVisible = true;

            //
            // tpgValidationOptions
            //
            this.tpgValidationOptions.AutoScroll = true;
            this.tpgValidationOptions.Controls.Add(this.chkIncludeSubdirectories);
            this.tpgValidationOptions.Controls.Add(this.chkValidateArchiveContents);
            this.tpgValidationOptions.Controls.Add(this.chkResolveDependencies);
            this.tpgValidationOptions.Controls.Add(this.chkDetectDuplicateResources);
            this.tpgValidationOptions.Controls.Add(this.chkContinueOnError);
            this.tpgValidationOptions.Controls.Add(this.chkWarningsAsErrors);
            this.tpgValidationOptions.Controls.Add(this.chkGenerateReport);
            this.tpgValidationOptions.Controls.Add(this.chkIncludePassedResources);
            this.tpgValidationOptions.Controls.Add(this.chkVerboseLogging);
            this.tpgValidationOptions.Location =
                new System.Drawing.Point(4, 22);
            this.tpgValidationOptions.Name = "tpgValidationOptions";
            this.tpgValidationOptions.Padding =
                new System.Windows.Forms.Padding(3);
            this.tpgValidationOptions.Size =
                new System.Drawing.Size(362, 206);
            this.tpgValidationOptions.TabIndex = 2;
            this.tpgValidationOptions.Text = "Options";
            this.tpgValidationOptions.UseVisualStyleBackColor = true;

            //
            // chkIncludeSubdirectories
            //
            this.chkIncludeSubdirectories.AutoSize = true;
            this.chkIncludeSubdirectories.Checked = true;
            this.chkIncludeSubdirectories.CheckState =
                System.Windows.Forms.CheckState.Checked;
            this.chkIncludeSubdirectories.Location =
                new System.Drawing.Point(10, 10);
            this.chkIncludeSubdirectories.Name = "chkIncludeSubdirectories";
            this.chkIncludeSubdirectories.TabIndex = 0;
            this.chkIncludeSubdirectories.Text = "Include resource subdirectories";
            this.chkIncludeSubdirectories.UseVisualStyleBackColor = true;

            //
            // chkValidateArchiveContents
            //
            this.chkValidateArchiveContents.AutoSize = true;
            this.chkValidateArchiveContents.Checked = true;
            this.chkValidateArchiveContents.CheckState =
                System.Windows.Forms.CheckState.Checked;
            this.chkValidateArchiveContents.Location =
                new System.Drawing.Point(10, 32);
            this.chkValidateArchiveContents.Name = "chkValidateArchiveContents";
            this.chkValidateArchiveContents.TabIndex = 1;
            this.chkValidateArchiveContents.Text = "Validate resources inside archives";
            this.chkValidateArchiveContents.UseVisualStyleBackColor = true;

            //
            // chkResolveDependencies
            //
            this.chkResolveDependencies.AutoSize = true;
            this.chkResolveDependencies.Checked = true;
            this.chkResolveDependencies.CheckState =
                System.Windows.Forms.CheckState.Checked;
            this.chkResolveDependencies.Location =
                new System.Drawing.Point(10, 54);
            this.chkResolveDependencies.Name = "chkResolveDependencies";
            this.chkResolveDependencies.TabIndex = 2;
            this.chkResolveDependencies.Text = "Resolve resource dependencies";
            this.chkResolveDependencies.UseVisualStyleBackColor = true;

            //
            // chkDetectDuplicateResources
            //
            this.chkDetectDuplicateResources.AutoSize = true;
            this.chkDetectDuplicateResources.Checked = true;
            this.chkDetectDuplicateResources.CheckState =
                System.Windows.Forms.CheckState.Checked;
            this.chkDetectDuplicateResources.Location =
                new System.Drawing.Point(10, 76);
            this.chkDetectDuplicateResources.Name =
                "chkDetectDuplicateResources";
            this.chkDetectDuplicateResources.TabIndex = 3;
            this.chkDetectDuplicateResources.Text = "Detect duplicate resources";
            this.chkDetectDuplicateResources.UseVisualStyleBackColor = true;

            //
            // chkContinueOnError
            //
            this.chkContinueOnError.AutoSize = true;
            this.chkContinueOnError.Checked = true;
            this.chkContinueOnError.CheckState =
                System.Windows.Forms.CheckState.Checked;
            this.chkContinueOnError.Location =
                new System.Drawing.Point(10, 98);
            this.chkContinueOnError.Name = "chkContinueOnError";
            this.chkContinueOnError.TabIndex = 4;
            this.chkContinueOnError.Text = "Continue validation on error";
            this.chkContinueOnError.UseVisualStyleBackColor = true;

            //
            // chkWarningsAsErrors
            //
            this.chkWarningsAsErrors.AutoSize = true;
            this.chkWarningsAsErrors.Location =
                new System.Drawing.Point(10, 120);
            this.chkWarningsAsErrors.Name = "chkWarningsAsErrors";
            this.chkWarningsAsErrors.TabIndex = 5;
            this.chkWarningsAsErrors.Text = "Treat warnings as errors";
            this.chkWarningsAsErrors.UseVisualStyleBackColor = true;

            //
            // chkGenerateReport
            //
            this.chkGenerateReport.AutoSize = true;
            this.chkGenerateReport.Checked = true;
            this.chkGenerateReport.CheckState =
                System.Windows.Forms.CheckState.Checked;
            this.chkGenerateReport.Location =
                new System.Drawing.Point(10, 142);
            this.chkGenerateReport.Name = "chkGenerateReport";
            this.chkGenerateReport.TabIndex = 6;
            this.chkGenerateReport.Text = "Generate validation report";
            this.chkGenerateReport.UseVisualStyleBackColor = true;

            //
            // chkIncludePassedResources
            //
            this.chkIncludePassedResources.AutoSize = true;
            this.chkIncludePassedResources.Checked = true;
            this.chkIncludePassedResources.CheckState =
                System.Windows.Forms.CheckState.Checked;
            this.chkIncludePassedResources.Location =
                new System.Drawing.Point(10, 164);
            this.chkIncludePassedResources.Name = "chkIncludePassedResources";
            this.chkIncludePassedResources.TabIndex = 7;
            this.chkIncludePassedResources.Text =
                "Include passed resources in report";
            this.chkIncludePassedResources.UseVisualStyleBackColor = true;

            //
            // chkVerboseLogging
            //
            this.chkVerboseLogging.AutoSize = true;
            this.chkVerboseLogging.Location =
                new System.Drawing.Point(10, 186);
            this.chkVerboseLogging.Name = "chkVerboseLogging";
            this.chkVerboseLogging.TabIndex = 8;
            this.chkVerboseLogging.Text = "Enable verbose validation logging";
            this.chkVerboseLogging.UseVisualStyleBackColor = true;

            //
            // tabDiagnostics
            //
            this.tabDiagnostics.Controls.Add(this.tpgValidationResults);
            this.tabDiagnostics.Controls.Add(this.tpgOutputLog);
            this.tabDiagnostics.Controls.Add(this.tpgDependencies);
            this.tabDiagnostics.Controls.Add(this.tpgSummary);
            this.tabDiagnostics.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabDiagnostics.Location = new System.Drawing.Point(0, 0);
            this.tabDiagnostics.Name = "tabDiagnostics";
            this.tabDiagnostics.SelectedIndex = 0;
            this.tabDiagnostics.Size = new System.Drawing.Size(1026, 170);
            this.tabDiagnostics.TabIndex = 0;

            //
            // tpgValidationResults
            //
            this.tpgValidationResults.Controls.Add(this.lvwValidationResults);
            this.tpgValidationResults.Controls.Add(this.tlsValidationResults);
            this.tpgValidationResults.Location =
                new System.Drawing.Point(4, 22);
            this.tpgValidationResults.Name = "tpgValidationResults";
            this.tpgValidationResults.Padding =
                new System.Windows.Forms.Padding(3);
            this.tpgValidationResults.Size =
                new System.Drawing.Size(1018, 144);
            this.tpgValidationResults.TabIndex = 0;
            this.tpgValidationResults.Text = "Validation Results";
            this.tpgValidationResults.UseVisualStyleBackColor = true;

            //
            // tlsValidationResults
            //
            this.tlsValidationResults.GripStyle =
                System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsValidationResults.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[] {
                    this.tsbShowErrors,
                    this.tsbShowWarnings,
                    this.tsbShowMessages,
                    this.tsbShowPassed,
                    this.tlsResultsSeparator1,
                    this.tsbClearResults});
            this.tlsValidationResults.Location =
                new System.Drawing.Point(3, 3);
            this.tlsValidationResults.Name = "tlsValidationResults";
            this.tlsValidationResults.Size =
                new System.Drawing.Size(1012, 25);
            this.tlsValidationResults.TabIndex = 0;

            //
            // tsbShowErrors
            //
            this.tsbShowErrors.Checked = true;
            this.tsbShowErrors.CheckOnClick = true;
            this.tsbShowErrors.CheckState =
                System.Windows.Forms.CheckState.Checked;
            this.tsbShowErrors.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbShowErrors.Name = "tsbShowErrors";
            this.tsbShowErrors.Text = "Errors (0)";

            //
            // tsbShowWarnings
            //
            this.tsbShowWarnings.Checked = true;
            this.tsbShowWarnings.CheckOnClick = true;
            this.tsbShowWarnings.CheckState =
                System.Windows.Forms.CheckState.Checked;
            this.tsbShowWarnings.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbShowWarnings.Name = "tsbShowWarnings";
            this.tsbShowWarnings.Text = "Warnings (0)";

            //
            // tsbShowMessages
            //
            this.tsbShowMessages.Checked = true;
            this.tsbShowMessages.CheckOnClick = true;
            this.tsbShowMessages.CheckState =
                System.Windows.Forms.CheckState.Checked;
            this.tsbShowMessages.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbShowMessages.Name = "tsbShowMessages";
            this.tsbShowMessages.Text = "Messages (0)";

            //
            // tsbShowPassed
            //
            this.tsbShowPassed.CheckOnClick = true;
            this.tsbShowPassed.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbShowPassed.Name = "tsbShowPassed";
            this.tsbShowPassed.Text = "Passed (0)";

            //
            // tlsResultsSeparator1
            //
            this.tlsResultsSeparator1.Name = "tlsResultsSeparator1";

            //
            // tsbClearResults
            //
            this.tsbClearResults.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbClearResults.Name = "tsbClearResults";
            this.tsbClearResults.Text = "Clear Results";

            //
            // lvwValidationResults
            //
            this.lvwValidationResults.AllowColumnReorder = true;
            this.lvwValidationResults.Columns.AddRange(
                new System.Windows.Forms.ColumnHeader[] {
                    this.colResultSeverity,
                    this.colResultCode,
                    this.colResultResource,
                    this.colResultDescription,
                    this.colResultRule,
                    this.colResultLocation});
            this.lvwValidationResults.ContextMenuStrip =
                this.cmsValidationResults;
            this.lvwValidationResults.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.lvwValidationResults.FullRowSelect = true;
            this.lvwValidationResults.GridLines = true;
            this.lvwValidationResults.HideSelection = false;
            this.lvwValidationResults.Location =
                new System.Drawing.Point(3, 28);
            this.lvwValidationResults.Name = "lvwValidationResults";
            this.lvwValidationResults.ShowItemToolTips = true;
            this.lvwValidationResults.Size =
                new System.Drawing.Size(1012, 113);
            this.lvwValidationResults.TabIndex = 1;
            this.lvwValidationResults.UseCompatibleStateImageBehavior = false;
            this.lvwValidationResults.View =
                System.Windows.Forms.View.Details;

            //
            // colResultSeverity
            //
            this.colResultSeverity.Text = "Severity";
            this.colResultSeverity.Width = 80;

            //
            // colResultCode
            //
            this.colResultCode.Text = "Code";
            this.colResultCode.Width = 95;

            //
            // colResultResource
            //
            this.colResultResource.Text = "Resource";
            this.colResultResource.Width = 180;

            //
            // colResultDescription
            //
            this.colResultDescription.Text = "Description";
            this.colResultDescription.Width = 350;

            //
            // colResultRule
            //
            this.colResultRule.Text = "Validation Rule";
            this.colResultRule.Width = 150;

            //
            // colResultLocation
            //
            this.colResultLocation.Text = "Location";
            this.colResultLocation.Width = 140;

            //
            // tpgOutputLog
            //
            this.tpgOutputLog.Controls.Add(this.rtbOutputLog);
            this.tpgOutputLog.Controls.Add(this.tlsOutputLog);
            this.tpgOutputLog.Location = new System.Drawing.Point(4, 22);
            this.tpgOutputLog.Name = "tpgOutputLog";
            this.tpgOutputLog.Padding = new System.Windows.Forms.Padding(3);
            this.tpgOutputLog.Size = new System.Drawing.Size(1018, 144);
            this.tpgOutputLog.TabIndex = 1;
            this.tpgOutputLog.Text = "Output Log";
            this.tpgOutputLog.UseVisualStyleBackColor = true;

            //
            // tlsOutputLog
            //
            this.tlsOutputLog.GripStyle =
                System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsOutputLog.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[] {
                    this.tsbClearOutput,
                    this.tsbCopyOutput,
                    this.tsbSaveOutput});
            this.tlsOutputLog.Location = new System.Drawing.Point(3, 3);
            this.tlsOutputLog.Name = "tlsOutputLog";
            this.tlsOutputLog.Size = new System.Drawing.Size(1012, 25);
            this.tlsOutputLog.TabIndex = 0;

            //
            // tsbClearOutput
            //
            this.tsbClearOutput.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbClearOutput.Name = "tsbClearOutput";
            this.tsbClearOutput.Text = "Clear Output";

            //
            // tsbCopyOutput
            //
            this.tsbCopyOutput.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbCopyOutput.Name = "tsbCopyOutput";
            this.tsbCopyOutput.Text = "Copy Output";

            //
            // tsbSaveOutput
            //
            this.tsbSaveOutput.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbSaveOutput.Name = "tsbSaveOutput";
            this.tsbSaveOutput.Text = "Save Output...";

            //
            // rtbOutputLog
            //
            this.rtbOutputLog.BackColor = System.Drawing.SystemColors.Window;
            this.rtbOutputLog.BorderStyle =
                System.Windows.Forms.BorderStyle.FixedSingle;
            this.rtbOutputLog.DetectUrls = false;
            this.rtbOutputLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbOutputLog.Font = new System.Drawing.Font("Consolas", 9F);
            this.rtbOutputLog.Location = new System.Drawing.Point(3, 28);
            this.rtbOutputLog.Name = "rtbOutputLog";
            this.rtbOutputLog.ReadOnly = true;
            this.rtbOutputLog.ScrollBars =
                System.Windows.Forms.RichTextBoxScrollBars.Both;
            this.rtbOutputLog.Size = new System.Drawing.Size(1012, 113);
            this.rtbOutputLog.TabIndex = 1;
            this.rtbOutputLog.Text =
                "Odyssey Resource Validator - Ready.\r\n" +
                "No validation operation has been started.";
            this.rtbOutputLog.WordWrap = false;

            //
            // tpgDependencies
            //
            this.tpgDependencies.Controls.Add(this.spcDependencies);
            this.tpgDependencies.Location = new System.Drawing.Point(4, 22);
            this.tpgDependencies.Name = "tpgDependencies";
            this.tpgDependencies.Padding =
                new System.Windows.Forms.Padding(3);
            this.tpgDependencies.Size = new System.Drawing.Size(1018, 144);
            this.tpgDependencies.TabIndex = 2;
            this.tpgDependencies.Text = "Dependencies";
            this.tpgDependencies.UseVisualStyleBackColor = true;

            //
            // spcDependencies
            //
            this.spcDependencies.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spcDependencies.FixedPanel =
                System.Windows.Forms.FixedPanel.None;
            this.spcDependencies.IsSplitterFixed = false;
            this.spcDependencies.Location = new System.Drawing.Point(3, 3);
            this.spcDependencies.Name = "spcDependencies";
            this.spcDependencies.Panel1.Controls.Add(this.tvwDependencies);
            this.spcDependencies.Panel2.Controls.Add(this.lvwDependencyDetails);
            this.spcDependencies.Size = new System.Drawing.Size(1012, 138);
            this.spcDependencies.SplitterWidth = 6;
            this.spcDependencies.SplitterDistance = 300;
            this.spcDependencies.Panel1MinSize = 120;
            this.spcDependencies.Panel2MinSize = 200;
            this.spcDependencies.TabIndex = 0;

            //
            // tvwDependencies
            //
            this.tvwDependencies.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tvwDependencies.HideSelection = false;
            this.tvwDependencies.Location = new System.Drawing.Point(0, 0);
            this.tvwDependencies.Name = "tvwDependencies";
            this.tvwDependencies.ShowNodeToolTips = true;
            this.tvwDependencies.Size = new System.Drawing.Size(300, 138);
            this.tvwDependencies.TabIndex = 0;

            //
            // lvwDependencyDetails
            //
            this.lvwDependencyDetails.AllowColumnReorder = true;
            this.lvwDependencyDetails.Columns.AddRange(
                new System.Windows.Forms.ColumnHeader[] {
                    this.colDependencyName,
                    this.colDependencyType,
                    this.colDependencyStatus,
                    this.colDependencySource});
            this.lvwDependencyDetails.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.lvwDependencyDetails.FullRowSelect = true;
            this.lvwDependencyDetails.HideSelection = false;
            this.lvwDependencyDetails.Location =
                new System.Drawing.Point(0, 0);
            this.lvwDependencyDetails.Name = "lvwDependencyDetails";
            this.lvwDependencyDetails.ShowItemToolTips = true;
            this.lvwDependencyDetails.Size =
                new System.Drawing.Size(706, 138);
            this.lvwDependencyDetails.TabIndex = 0;
            this.lvwDependencyDetails.UseCompatibleStateImageBehavior = false;
            this.lvwDependencyDetails.View =
                System.Windows.Forms.View.Details;

            //
            // colDependencyName
            //
            this.colDependencyName.Text = "Resource Name";
            this.colDependencyName.Width = 190;

            //
            // colDependencyType
            //
            this.colDependencyType.Text = "Type";
            this.colDependencyType.Width = 80;

            //
            // colDependencyStatus
            //
            this.colDependencyStatus.Text = "Resolution Status";
            this.colDependencyStatus.Width = 140;

            //
            // colDependencySource
            //
            this.colDependencySource.Text = "Resolved Source";
            this.colDependencySource.Width = 270;

            //
            // tpgSummary
            //
            this.tpgSummary.Controls.Add(this.prgValidationSummary);
            this.tpgSummary.Location = new System.Drawing.Point(4, 22);
            this.tpgSummary.Name = "tpgSummary";
            this.tpgSummary.Padding = new System.Windows.Forms.Padding(3);
            this.tpgSummary.Size = new System.Drawing.Size(1018, 144);
            this.tpgSummary.TabIndex = 3;
            this.tpgSummary.Text = "Summary";
            this.tpgSummary.UseVisualStyleBackColor = true;

            //
            // prgValidationSummary
            //
            this.prgValidationSummary.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.prgValidationSummary.HelpVisible = false;
            this.prgValidationSummary.Location =
                new System.Drawing.Point(3, 3);
            this.prgValidationSummary.Name = "prgValidationSummary";
            this.prgValidationSummary.PropertySort =
                System.Windows.Forms.PropertySort.Categorized;
            this.prgValidationSummary.Size =
                new System.Drawing.Size(1012, 138);
            this.prgValidationSummary.TabIndex = 0;
            this.prgValidationSummary.ToolbarVisible = false;

            //
            // pnlFooter
            //
            this.pnlFooter.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.pnlFooter.Controls.Add(this.prbValidationProgress);
            this.pnlFooter.Controls.Add(this.lblValidationProgress);
            this.pnlFooter.Controls.Add(this.btnValidateSelected);
            this.pnlFooter.Controls.Add(this.btnValidateAll);
            this.pnlFooter.Controls.Add(this.btnCancelValidation);
            this.pnlFooter.Controls.Add(this.btnClose);
            this.pnlFooter.Location = new System.Drawing.Point(12, 800);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(1026, 32);
            this.pnlFooter.TabIndex = 4;

            //
            // prbValidationProgress
            //
            this.prbValidationProgress.Location =
                new System.Drawing.Point(0, 8);
            this.prbValidationProgress.Name = "prbValidationProgress";
            this.prbValidationProgress.Size =
                new System.Drawing.Size(230, 16);
            this.prbValidationProgress.Style =
                System.Windows.Forms.ProgressBarStyle.Continuous;
            this.prbValidationProgress.TabIndex = 0;

            //
            // lblValidationProgress
            //
            this.lblValidationProgress.AutoSize = true;
            this.lblValidationProgress.Location =
                new System.Drawing.Point(236, 9);
            this.lblValidationProgress.Name = "lblValidationProgress";
            this.lblValidationProgress.TabIndex = 1;
            this.lblValidationProgress.Text = "0 of 0 validated";

            //
            // btnValidateSelected
            //
            this.btnValidateSelected.Anchor =
                ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Right));
            this.btnValidateSelected.Location =
                new System.Drawing.Point(508, 2);
            this.btnValidateSelected.Name = "btnValidateSelected";
            this.btnValidateSelected.Size =
                new System.Drawing.Size(140, 28);
            this.btnValidateSelected.TabIndex = 2;
            this.btnValidateSelected.Text = "Validate Selected";
            this.btnValidateSelected.UseVisualStyleBackColor = true;

            //
            // btnValidateAll
            //
            this.btnValidateAll.Anchor =
                ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Right));
            this.btnValidateAll.Location =
                new System.Drawing.Point(654, 2);
            this.btnValidateAll.Name = "btnValidateAll";
            this.btnValidateAll.Size = new System.Drawing.Size(110, 28);
            this.btnValidateAll.TabIndex = 3;
            this.btnValidateAll.Text = "Validate All";
            this.btnValidateAll.UseVisualStyleBackColor = true;

            //
            // btnCancelValidation
            //
            this.btnCancelValidation.Anchor =
                ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Right));
            this.btnCancelValidation.Location =
                new System.Drawing.Point(770, 2);
            this.btnCancelValidation.Name = "btnCancelValidation";
            this.btnCancelValidation.Size =
                new System.Drawing.Size(144, 28);
            this.btnCancelValidation.TabIndex = 4;
            this.btnCancelValidation.Text = "Cancel Validation";
            this.btnCancelValidation.UseVisualStyleBackColor = true;

            //
            // btnClose
            //
            this.btnClose.Anchor =
                ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Right));
            this.btnClose.DialogResult =
                System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.Location = new System.Drawing.Point(920, 2);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(106, 28);
            this.btnClose.TabIndex = 5;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;

            //
            // stsValidator
            //
            this.stsValidator.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[] {
                    this.stlStatus,
                    this.stlQueuedCount,
                    this.stlPassedCount,
                    this.stlFailedCount,
                    this.stlErrorCount,
                    this.stlWarningCount,
                    this.stlElapsedTime});
            this.stsValidator.Location = new System.Drawing.Point(0, 662);
            this.stsValidator.Name = "stsValidator";
            this.stsValidator.Size = new System.Drawing.Size(1050, 22);
            this.stsValidator.TabIndex = 5;

            //
            // stlStatus
            //
            this.stlStatus.Name = "stlStatus";
            this.stlStatus.Spring = true;
            this.stlStatus.Text = "Ready";
            this.stlStatus.TextAlign =
                System.Drawing.ContentAlignment.MiddleLeft;

            //
            // stlQueuedCount
            //
            this.stlQueuedCount.Name = "stlQueuedCount";
            this.stlQueuedCount.Text = "Queued: 0";

            //
            // stlPassedCount
            //
            this.stlPassedCount.Name = "stlPassedCount";
            this.stlPassedCount.Text = "Passed: 0";

            //
            // stlFailedCount
            //
            this.stlFailedCount.Name = "stlFailedCount";
            this.stlFailedCount.Text = "Failed: 0";

            //
            // stlErrorCount
            //
            this.stlErrorCount.Name = "stlErrorCount";
            this.stlErrorCount.Text = "Errors: 0";

            //
            // stlWarningCount
            //
            this.stlWarningCount.Name = "stlWarningCount";
            this.stlWarningCount.Text = "Warnings: 0";

            //
            // stlElapsedTime
            //
            this.stlElapsedTime.Name = "stlElapsedTime";
            this.stlElapsedTime.Text = "Elapsed: 00:00:00";

            //
            // cmsResourceQueue
            //
            this.cmsResourceQueue.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[] {
                    this.mnuQueueValidateSelected,
                    this.mnuQueueSeparator1,
                    this.mnuQueueOpenResource,
                    this.mnuQueueOpenLocation,
                    this.mnuQueueViewDependencies,
                    this.mnuQueueSeparator2,
                    this.mnuQueueRemoveSelected,
                    this.mnuQueueClear,
                    this.mnuQueueProperties});
            this.cmsResourceQueue.Name = "cmsResourceQueue";

            //
            // mnuQueueValidateSelected
            //
            this.mnuQueueValidateSelected.Name = "mnuQueueValidateSelected";
            this.mnuQueueValidateSelected.Text = "Validate Selected";

            //
            // mnuQueueSeparator1
            //
            this.mnuQueueSeparator1.Name = "mnuQueueSeparator1";

            //
            // mnuQueueOpenResource
            //
            this.mnuQueueOpenResource.Name = "mnuQueueOpenResource";
            this.mnuQueueOpenResource.Text = "Open Resource in Editor";

            //
            // mnuQueueOpenLocation
            //
            this.mnuQueueOpenLocation.Name = "mnuQueueOpenLocation";
            this.mnuQueueOpenLocation.Text = "Open Resource Location";

            //
            // mnuQueueViewDependencies
            //
            this.mnuQueueViewDependencies.Name = "mnuQueueViewDependencies";
            this.mnuQueueViewDependencies.Text = "View Dependencies";

            //
            // mnuQueueSeparator2
            //
            this.mnuQueueSeparator2.Name = "mnuQueueSeparator2";

            //
            // mnuQueueRemoveSelected
            //
            this.mnuQueueRemoveSelected.Name = "mnuQueueRemoveSelected";
            this.mnuQueueRemoveSelected.Text = "Remove Selected";

            //
            // mnuQueueClear
            //
            this.mnuQueueClear.Name = "mnuQueueClear";
            this.mnuQueueClear.Text = "Clear Validation Queue";

            //
            // mnuQueueProperties
            //
            this.mnuQueueProperties.Name = "mnuQueueProperties";
            this.mnuQueueProperties.Text = "Resource Properties";

            //
            // cmsValidationResults
            //
            this.cmsValidationResults.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[] {
                    this.mnuResultOpenResource,
                    this.mnuResultViewDetails,
                    this.mnuResultCopy,
                    this.mnuResultCopyAll,
                    this.mnuResultRevalidate});
            this.cmsValidationResults.Name = "cmsValidationResults";

            //
            // mnuResultOpenResource
            //
            this.mnuResultOpenResource.Name = "mnuResultOpenResource";
            this.mnuResultOpenResource.Text = "Open Resource in Editor";

            //
            // mnuResultViewDetails
            //
            this.mnuResultViewDetails.Name = "mnuResultViewDetails";
            this.mnuResultViewDetails.Text = "View Diagnostic Details";

            //
            // mnuResultCopy
            //
            this.mnuResultCopy.Name = "mnuResultCopy";
            this.mnuResultCopy.Text = "Copy Diagnostic";

            //
            // mnuResultCopyAll
            //
            this.mnuResultCopyAll.Name = "mnuResultCopyAll";
            this.mnuResultCopyAll.Text = "Copy All Diagnostics";

            //
            // mnuResultRevalidate
            //
            this.mnuResultRevalidate.Name = "mnuResultRevalidate";
            this.mnuResultRevalidate.Text = "Revalidate Resource";

            //
            // ofdResources
            //
            this.ofdResources.CheckFileExists = true;
            this.ofdResources.CheckPathExists = true;
            this.ofdResources.Filter =
                "All Resource Files (*.*)|*.*|" +
                "Archive Files (*.key;*.bif;*.erf;*.rim;*.mod;*.sav)|" +
                "*.key;*.bif;*.erf;*.rim;*.mod;*.sav|" +
                "GFF Resources (*.gff;*.utc;*.uti;*.utp;*.utd;*.utm;*.dlg;*.jrl;*.are;*.git;*.ifo)|" +
                "*.gff;*.utc;*.uti;*.utp;*.utd;*.utm;*.dlg;*.jrl;*.are;*.git;*.ifo|" +
                "Data Tables (*.2da;*.tlk)|*.2da;*.tlk|" +
                "Script Resources (*.nss;*.ncs)|*.nss;*.ncs|" +
                "Model Resources (*.mdl;*.mdx)|*.mdl;*.mdx|" +
                "Walkmesh Resources (*.wok;*.pwk;*.dwk)|*.wok;*.pwk;*.dwk|" +
                "Texture Resources (*.tpc;*.tga;*.txi)|*.tpc;*.tga;*.txi|" +
                "Layout Resources (*.lyt;*.vis)|*.lyt;*.vis";
            this.ofdResources.Multiselect = true;
            this.ofdResources.RestoreDirectory = true;
            this.ofdResources.Title = "Select Resources for Validation";
            this.ofdResources.ValidateNames = true;

            //
            // fbdResourceDirectory
            //
            this.fbdResourceDirectory.Description =
                "Select a directory containing resources to validate.";
            this.fbdResourceDirectory.ShowNewFolderButton = false;

            //
            // sfdValidationReport
            //
            this.sfdValidationReport.AddExtension = true;
            this.sfdValidationReport.CheckPathExists = true;
            this.sfdValidationReport.DefaultExt = "txt";
            this.sfdValidationReport.FileName =
                "OdysseyResourceValidationReport";
            this.sfdValidationReport.Filter =
                "Text Reports (*.txt)|*.txt|" +
                "CSV Reports (*.csv)|*.csv|" +
                "XML Reports (*.xml)|*.xml|" +
                "JSON Reports (*.json)|*.json|" +
                "HTML Reports (*.html)|*.html";
            this.sfdValidationReport.OverwritePrompt = true;
            this.sfdValidationReport.RestoreDirectory = true;
            this.sfdValidationReport.Title = "Export Validation Report";
            this.sfdValidationReport.ValidateNames = true;

            //
            // sfdOutputLog
            //
            this.sfdOutputLog.AddExtension = true;
            this.sfdOutputLog.CheckPathExists = true;
            this.sfdOutputLog.DefaultExt = "log";
            this.sfdOutputLog.FileName = "OdysseyValidationOutput";
            this.sfdOutputLog.Filter =
                "Log Files (*.log)|*.log|" +
                "Text Files (*.txt)|*.txt";
            this.sfdOutputLog.OverwritePrompt = true;
            this.sfdOutputLog.RestoreDirectory = true;
            this.sfdOutputLog.Title = "Save Validation Output";
            this.sfdOutputLog.ValidateNames = true;

            //
            // erpValidator
            //
            this.erpValidator.BlinkStyle =
                System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.erpValidator.ContainerControl = this;

            //
            // ttpValidator
            //
            this.ttpValidator.AutoPopDelay = 5000;
            this.ttpValidator.InitialDelay = 500;
            this.ttpValidator.ReshowDelay = 100;
            this.ttpValidator.ShowAlways = true;

            this.ttpValidator.SetToolTip(
                this.cboTargetGame,
                "Select the game against which resources will be validated.");

            this.ttpValidator.SetToolTip(
                this.cboValidationProfile,
                "Select a predefined or custom validation profile.");

            this.ttpValidator.SetToolTip(
                this.cboResourceScope,
                "Determine which resources will be included in validation.");

            this.ttpValidator.SetToolTip(
                this.cboDependencySource,
                "Determine where referenced resources will be resolved.");

            this.ttpValidator.SetToolTip(
                this.lvwResourceQueue,
                "Displays resources queued for validation.");

            this.ttpValidator.SetToolTip(
                this.clbValidationRules,
                "Select the validation rules to execute.");

            this.ttpValidator.SetToolTip(
                this.prgResourceProperties,
                "Displays information about the selected resource.");

            this.ttpValidator.SetToolTip(
                this.chkIncludeSubdirectories,
                "Include nested directories when discovering resources.");

            this.ttpValidator.SetToolTip(
                this.chkValidateArchiveContents,
                "Validate supported resources contained within archives.");

            this.ttpValidator.SetToolTip(
                this.chkResolveDependencies,
                "Attempt to resolve references to other resources.");

            this.ttpValidator.SetToolTip(
                this.chkDetectDuplicateResources,
                "Inspect duplicate resource identities and potential conflicts.");

            this.ttpValidator.SetToolTip(
                this.chkContinueOnError,
                "Continue validating remaining resources after an error.");

            this.ttpValidator.SetToolTip(
                this.chkWarningsAsErrors,
                "Treat validation warnings as failures for strict validation.");

            this.ttpValidator.SetToolTip(
                this.chkGenerateReport,
                "Generate a structured report after validation.");

            this.ttpValidator.SetToolTip(
                this.chkIncludePassedResources,
                "Include successfully validated resources in the report.");

            this.ttpValidator.SetToolTip(
                this.chkVerboseLogging,
                "Record additional validation and dependency diagnostics.");

            this.ttpValidator.SetToolTip(
                this.btnValidateSelected,
                "Validate only the selected resources.");

            this.ttpValidator.SetToolTip(
                this.btnValidateAll,
                "Validate all resources within the configured scope.");

            this.ttpValidator.SetToolTip(
                this.btnCancelValidation,
                "Request cancellation of the current validation operation.");

            //
            // bgwValidation
            //
            this.bgwValidation.WorkerReportsProgress = true;
            this.bgwValidation.WorkerSupportsCancellation = true;

            //
            // OdysseyResourceValidatorForm
            //
            this.AutoScaleDimensions =
                new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode =
                System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(1050, 860);

            this.Controls.Add(this.spcMain);
            this.Controls.Add(this.grpValidationConfiguration);
            this.Controls.Add(this.tlsValidator);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.stsValidator);

            this.FormBorderStyle =
                System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(1000, 760);
            this.Name = "OdysseyResourceValidatorForm";
            this.ShowInTaskbar = false;
            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Odyssey Desktop - Resource Validator";

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();

            this.tlsValidator.ResumeLayout(false);
            this.tlsValidator.PerformLayout();

            this.grpValidationConfiguration.ResumeLayout(false);
            this.grpValidationConfiguration.PerformLayout();

            this.spcMain.Panel1.ResumeLayout(false);
            this.spcMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcMain)).EndInit();
            this.spcMain.ResumeLayout(false);

            this.spcResources.Panel1.ResumeLayout(false);
            this.spcResources.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcResources)).EndInit();
            this.spcResources.ResumeLayout(false);

            this.tabValidationSettings.ResumeLayout(false);
            this.tpgValidationRules.ResumeLayout(false);
            this.tpgResourceProperties.ResumeLayout(false);
            this.tpgValidationOptions.ResumeLayout(false);
            this.tpgValidationOptions.PerformLayout();
            this.pnlRuleActions.ResumeLayout(false);

            this.tabDiagnostics.ResumeLayout(false);
            this.tpgValidationResults.ResumeLayout(false);
            this.tpgValidationResults.PerformLayout();

            this.tpgOutputLog.ResumeLayout(false);
            this.tpgOutputLog.PerformLayout();

            this.tpgDependencies.ResumeLayout(false);
            this.tpgSummary.ResumeLayout(false);

            this.tlsValidationResults.ResumeLayout(false);
            this.tlsValidationResults.PerformLayout();

            this.tlsOutputLog.ResumeLayout(false);
            this.tlsOutputLog.PerformLayout();

            this.spcDependencies.Panel1.ResumeLayout(false);
            this.spcDependencies.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcDependencies)).EndInit();
            this.spcDependencies.ResumeLayout(false);

            this.pnlFooter.ResumeLayout(false);
            this.pnlFooter.PerformLayout();

            this.stsValidator.ResumeLayout(false);
            this.stsValidator.PerformLayout();

            this.cmsResourceQueue.ResumeLayout(false);
            this.cmsValidationResults.ResumeLayout(false);

            ((System.ComponentModel.ISupportInitialize)(this.erpValidator)).EndInit();

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblFormTitle;
        private System.Windows.Forms.Label lblFormDescription;

        private System.Windows.Forms.ToolStrip tlsValidator;
        private System.Windows.Forms.ToolStripButton tsbAddResources;
        private System.Windows.Forms.ToolStripButton tsbAddFolder;
        private System.Windows.Forms.ToolStripButton tsbAddProject;
        private System.Windows.Forms.ToolStripButton tsbRemoveSelected;
        private System.Windows.Forms.ToolStripButton tsbClearQueue;
        private System.Windows.Forms.ToolStripSeparator tlsSeparator1;
        private System.Windows.Forms.ToolStripButton tsbValidateSelected;
        private System.Windows.Forms.ToolStripButton tsbValidateAll;
        private System.Windows.Forms.ToolStripButton tsbCancelValidation;
        private System.Windows.Forms.ToolStripSeparator tlsSeparator2;
        private System.Windows.Forms.ToolStripButton tsbExportReport;

        private System.Windows.Forms.GroupBox grpValidationConfiguration;
        private System.Windows.Forms.Label lblTargetGame;
        private System.Windows.Forms.ComboBox cboTargetGame;
        private System.Windows.Forms.Label lblValidationProfile;
        private System.Windows.Forms.ComboBox cboValidationProfile;
        private System.Windows.Forms.Label lblResourceScope;
        private System.Windows.Forms.ComboBox cboResourceScope;
        private System.Windows.Forms.Label lblDependencySource;
        private System.Windows.Forms.ComboBox cboDependencySource;

        private System.Windows.Forms.SplitContainer spcMain;
        private System.Windows.Forms.SplitContainer spcResources;

        private System.Windows.Forms.Label lblResourceQueue;
        private System.Windows.Forms.ListView lvwResourceQueue;
        private System.Windows.Forms.ColumnHeader colResourceName;
        private System.Windows.Forms.ColumnHeader colResourceType;
        private System.Windows.Forms.ColumnHeader colResourceStatus;
        private System.Windows.Forms.ColumnHeader colResourceErrors;
        private System.Windows.Forms.ColumnHeader colResourceWarnings;
        private System.Windows.Forms.ColumnHeader colResourceSize;

        private System.Windows.Forms.TabControl tabValidationSettings;
        private System.Windows.Forms.TabPage tpgValidationRules;
        private System.Windows.Forms.TabPage tpgResourceProperties;
        private System.Windows.Forms.TabPage tpgValidationOptions;

        private System.Windows.Forms.CheckedListBox clbValidationRules;
        private System.Windows.Forms.Panel pnlRuleActions;
        private System.Windows.Forms.Button btnSelectAllRules;
        private System.Windows.Forms.Button btnClearAllRules;
        private System.Windows.Forms.PropertyGrid prgResourceProperties;

        private System.Windows.Forms.CheckBox chkIncludeSubdirectories;
        private System.Windows.Forms.CheckBox chkValidateArchiveContents;
        private System.Windows.Forms.CheckBox chkResolveDependencies;
        private System.Windows.Forms.CheckBox chkDetectDuplicateResources;
        private System.Windows.Forms.CheckBox chkContinueOnError;
        private System.Windows.Forms.CheckBox chkWarningsAsErrors;
        private System.Windows.Forms.CheckBox chkGenerateReport;
        private System.Windows.Forms.CheckBox chkIncludePassedResources;
        private System.Windows.Forms.CheckBox chkVerboseLogging;

        private System.Windows.Forms.TabControl tabDiagnostics;
        private System.Windows.Forms.TabPage tpgValidationResults;
        private System.Windows.Forms.TabPage tpgOutputLog;
        private System.Windows.Forms.TabPage tpgDependencies;
        private System.Windows.Forms.TabPage tpgSummary;

        private System.Windows.Forms.ToolStrip tlsValidationResults;
        private System.Windows.Forms.ToolStripButton tsbShowErrors;
        private System.Windows.Forms.ToolStripButton tsbShowWarnings;
        private System.Windows.Forms.ToolStripButton tsbShowMessages;
        private System.Windows.Forms.ToolStripButton tsbShowPassed;
        private System.Windows.Forms.ToolStripSeparator tlsResultsSeparator1;
        private System.Windows.Forms.ToolStripButton tsbClearResults;

        private System.Windows.Forms.ListView lvwValidationResults;
        private System.Windows.Forms.ColumnHeader colResultSeverity;
        private System.Windows.Forms.ColumnHeader colResultCode;
        private System.Windows.Forms.ColumnHeader colResultResource;
        private System.Windows.Forms.ColumnHeader colResultDescription;
        private System.Windows.Forms.ColumnHeader colResultRule;
        private System.Windows.Forms.ColumnHeader colResultLocation;

        private System.Windows.Forms.ToolStrip tlsOutputLog;
        private System.Windows.Forms.ToolStripButton tsbClearOutput;
        private System.Windows.Forms.ToolStripButton tsbCopyOutput;
        private System.Windows.Forms.ToolStripButton tsbSaveOutput;
        private System.Windows.Forms.RichTextBox rtbOutputLog;

        private System.Windows.Forms.SplitContainer spcDependencies;
        private System.Windows.Forms.TreeView tvwDependencies;
        private System.Windows.Forms.ListView lvwDependencyDetails;
        private System.Windows.Forms.ColumnHeader colDependencyName;
        private System.Windows.Forms.ColumnHeader colDependencyType;
        private System.Windows.Forms.ColumnHeader colDependencyStatus;
        private System.Windows.Forms.ColumnHeader colDependencySource;

        private System.Windows.Forms.PropertyGrid prgValidationSummary;

        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.ProgressBar prbValidationProgress;
        private System.Windows.Forms.Label lblValidationProgress;
        private System.Windows.Forms.Button btnValidateSelected;
        private System.Windows.Forms.Button btnValidateAll;
        private System.Windows.Forms.Button btnCancelValidation;
        private System.Windows.Forms.Button btnClose;

        private System.Windows.Forms.StatusStrip stsValidator;
        private System.Windows.Forms.ToolStripStatusLabel stlStatus;
        private System.Windows.Forms.ToolStripStatusLabel stlQueuedCount;
        private System.Windows.Forms.ToolStripStatusLabel stlPassedCount;
        private System.Windows.Forms.ToolStripStatusLabel stlFailedCount;
        private System.Windows.Forms.ToolStripStatusLabel stlErrorCount;
        private System.Windows.Forms.ToolStripStatusLabel stlWarningCount;
        private System.Windows.Forms.ToolStripStatusLabel stlElapsedTime;

        private System.Windows.Forms.ContextMenuStrip cmsResourceQueue;
        private System.Windows.Forms.ToolStripMenuItem mnuQueueValidateSelected;
        private System.Windows.Forms.ToolStripSeparator mnuQueueSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuQueueOpenResource;
        private System.Windows.Forms.ToolStripMenuItem mnuQueueOpenLocation;
        private System.Windows.Forms.ToolStripMenuItem mnuQueueViewDependencies;
        private System.Windows.Forms.ToolStripSeparator mnuQueueSeparator2;
        private System.Windows.Forms.ToolStripMenuItem mnuQueueRemoveSelected;
        private System.Windows.Forms.ToolStripMenuItem mnuQueueClear;
        private System.Windows.Forms.ToolStripMenuItem mnuQueueProperties;

        private System.Windows.Forms.ContextMenuStrip cmsValidationResults;
        private System.Windows.Forms.ToolStripMenuItem mnuResultOpenResource;
        private System.Windows.Forms.ToolStripMenuItem mnuResultViewDetails;
        private System.Windows.Forms.ToolStripMenuItem mnuResultCopy;
        private System.Windows.Forms.ToolStripMenuItem mnuResultCopyAll;
        private System.Windows.Forms.ToolStripMenuItem mnuResultRevalidate;

        private System.Windows.Forms.OpenFileDialog ofdResources;
        private System.Windows.Forms.FolderBrowserDialog fbdResourceDirectory;
        private System.Windows.Forms.SaveFileDialog sfdValidationReport;
        private System.Windows.Forms.SaveFileDialog sfdOutputLog;

        private System.Windows.Forms.ErrorProvider erpValidator;
        private System.Windows.Forms.ToolTip ttpValidator;
        private System.ComponentModel.BackgroundWorker bgwValidation;
    }
}
