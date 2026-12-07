namespace OdysseyDesktop.Forms.EditorMenu
{
    partial class OdysseyModuleEditorForm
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
            System.Windows.Forms.TreeNode treeNode1 = new System.Windows.Forms.TreeNode("Module Information (IFO)");
            System.Windows.Forms.TreeNode treeNode2 = new System.Windows.Forms.TreeNode("Areas");
            System.Windows.Forms.TreeNode treeNode3 = new System.Windows.Forms.TreeNode("Creatures");
            System.Windows.Forms.TreeNode treeNode4 = new System.Windows.Forms.TreeNode("Items");
            System.Windows.Forms.TreeNode treeNode5 = new System.Windows.Forms.TreeNode("Placeables");
            System.Windows.Forms.TreeNode treeNode6 = new System.Windows.Forms.TreeNode("Doors");
            System.Windows.Forms.TreeNode treeNode7 = new System.Windows.Forms.TreeNode("Dialogues");
            System.Windows.Forms.TreeNode treeNode8 = new System.Windows.Forms.TreeNode("Scripts");
            System.Windows.Forms.TreeNode treeNode9 = new System.Windows.Forms.TreeNode("Merchants");
            System.Windows.Forms.TreeNode treeNode10 = new System.Windows.Forms.TreeNode("Triggers");
            System.Windows.Forms.TreeNode treeNode11 = new System.Windows.Forms.TreeNode("Waypoints");
            System.Windows.Forms.TreeNode treeNode12 = new System.Windows.Forms.TreeNode("Encounters");
            System.Windows.Forms.TreeNode treeNode13 = new System.Windows.Forms.TreeNode("Sounds");
            System.Windows.Forms.TreeNode treeNode14 = new System.Windows.Forms.TreeNode("Other Resources");
            System.Windows.Forms.TreeNode treeNode15 = new System.Windows.Forms.TreeNode("Module", new System.Windows.Forms.TreeNode[] {
            treeNode1,
            treeNode2,
            treeNode3,
            treeNode4,
            treeNode5,
            treeNode6,
            treeNode7,
            treeNode8,
            treeNode9,
            treeNode10,
            treeNode11,
            treeNode12,
            treeNode13,
            treeNode14});
            this.ofdModule = new System.Windows.Forms.OpenFileDialog();
            this.ofdResources = new System.Windows.Forms.OpenFileDialog();
            this.ofdArea = new System.Windows.Forms.OpenFileDialog();
            this.sfdModule = new System.Windows.Forms.SaveFileDialog();
            this.sfdBuildReport = new System.Windows.Forms.SaveFileDialog();
            this.fbdOutputDirectory = new System.Windows.Forms.FolderBrowserDialog();
            this.fbdExtractionDirectory = new System.Windows.Forms.FolderBrowserDialog();
            this.bgwModuleBuild = new System.ComponentModel.BackgroundWorker();
            this.bgwModuleValidation = new System.ComponentModel.BackgroundWorker();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.tlsModule = new System.Windows.Forms.ToolStrip();
            this.tsbNew = new System.Windows.Forms.ToolStripButton();
            this.tsbOpen = new System.Windows.Forms.ToolStripButton();
            this.tsbSave = new System.Windows.Forms.ToolStripButton();
            this.tsbSaveAs = new System.Windows.Forms.ToolStripButton();
            this.tlsSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbAddArea = new System.Windows.Forms.ToolStripButton();
            this.tsbAddResource = new System.Windows.Forms.ToolStripButton();
            this.tsbRemoveResource = new System.Windows.Forms.ToolStripButton();
            this.tsbRefresh = new System.Windows.Forms.ToolStripButton();
            this.tlsSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbValidate = new System.Windows.Forms.ToolStripButton();
            this.tsbBuild = new System.Windows.Forms.ToolStripButton();
            this.tsbExport = new System.Windows.Forms.ToolStripButton();
            this.tsbTestModule = new System.Windows.Forms.ToolStripButton();
            this.tsbCancelOperation = new System.Windows.Forms.ToolStripButton();
            this.grpModuleInformation = new System.Windows.Forms.GroupBox();
            this.lblModule = new System.Windows.Forms.Label();
            this.txtModule = new System.Windows.Forms.TextBox();
            this.lblTargetGame = new System.Windows.Forms.Label();
            this.cboTargetGame = new System.Windows.Forms.ComboBox();
            this.lblModuleFormat = new System.Windows.Forms.Label();
            this.cboModuleFormat = new System.Windows.Forms.ComboBox();
            this.spcMain = new System.Windows.Forms.SplitContainer();
            this.spcExplorer = new System.Windows.Forms.SplitContainer();
            this.tvwModule = new System.Windows.Forms.TreeView();
            this.cmsExplorer = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuExplorerOpen = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuExplorerOpenReadOnly = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuExplorerSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuExplorerAddArea = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuExplorerAddResource = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuExplorerRename = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuExplorerRemove = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuExplorerSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuExplorerExtract = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuExplorerValidate = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuExplorerRefresh = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuExplorerProperties = new System.Windows.Forms.ToolStripMenuItem();
            this.tlsExplorer = new System.Windows.Forms.ToolStrip();
            this.tsbExpandAll = new System.Windows.Forms.ToolStripButton();
            this.tsbCollapseAll = new System.Windows.Forms.ToolStripButton();
            this.tsbRefreshExplorer = new System.Windows.Forms.ToolStripButton();
            this.pnlExplorerFilter = new System.Windows.Forms.Panel();
            this.txtExplorerFilter = new System.Windows.Forms.TextBox();
            this.btnClearExplorerFilter = new System.Windows.Forms.Button();
            this.lblModuleExplorer = new System.Windows.Forms.Label();
            this.spcWorkspace = new System.Windows.Forms.SplitContainer();
            this.tabModule = new System.Windows.Forms.TabControl();
            this.tpgGeneral = new System.Windows.Forms.TabPage();
            this.grpIdentity = new System.Windows.Forms.GroupBox();
            this.lblModuleName = new System.Windows.Forms.Label();
            this.txtModuleName = new System.Windows.Forms.TextBox();
            this.lblModuleTag = new System.Windows.Forms.Label();
            this.txtModuleTag = new System.Windows.Forms.TextBox();
            this.lblModuleResRef = new System.Windows.Forms.Label();
            this.txtModuleResRef = new System.Windows.Forms.TextBox();
            this.lblModuleVersion = new System.Windows.Forms.Label();
            this.txtModuleVersion = new System.Windows.Forms.TextBox();
            this.lblModuleNameStrRef = new System.Windows.Forms.Label();
            this.nudModuleNameStrRef = new System.Windows.Forms.NumericUpDown();
            this.btnResolveModuleName = new System.Windows.Forms.Button();
            this.grpTimeConfiguration = new System.Windows.Forms.GroupBox();
            this.lblDawnHour = new System.Windows.Forms.Label();
            this.nudDawnHour = new System.Windows.Forms.NumericUpDown();
            this.lblDuskHour = new System.Windows.Forms.Label();
            this.nudDuskHour = new System.Windows.Forms.NumericUpDown();
            this.lblMinutesPerHour = new System.Windows.Forms.Label();
            this.nudMinutesPerHour = new System.Windows.Forms.NumericUpDown();
            this.lblStartHour = new System.Windows.Forms.Label();
            this.nudStartHour = new System.Windows.Forms.NumericUpDown();
            this.grpDescription = new System.Windows.Forms.GroupBox();
            this.rtbModuleDescription = new System.Windows.Forms.RichTextBox();
            this.tpgAreas = new System.Windows.Forms.TabPage();
            this.lvwAreas = new System.Windows.Forms.ListView();
            this.colAreaName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colAreaResRef = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colAreaARE = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colAreaGIT = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colAreaEntry = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colAreaStatus = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cmsAreas = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuAreaOpen = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAreaSetEntry = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAreaValidate = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAreaSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuAreaRemove = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAreaProperties = new System.Windows.Forms.ToolStripMenuItem();
            this.tlsAreas = new System.Windows.Forms.ToolStrip();
            this.tsbCreateArea = new System.Windows.Forms.ToolStripButton();
            this.tsbImportArea = new System.Windows.Forms.ToolStripButton();
            this.tsbEditArea = new System.Windows.Forms.ToolStripButton();
            this.tsbRemoveArea = new System.Windows.Forms.ToolStripButton();
            this.tsbSetEntryArea = new System.Windows.Forms.ToolStripButton();
            this.tsbValidateAreas = new System.Windows.Forms.ToolStripButton();
            this.tpgEntryPoint = new System.Windows.Forms.TabPage();
            this.grpEntryArea = new System.Windows.Forms.GroupBox();
            this.lblEntryArea = new System.Windows.Forms.Label();
            this.cboEntryArea = new System.Windows.Forms.ComboBox();
            this.lblEntryWaypoint = new System.Windows.Forms.Label();
            this.cboEntryWaypoint = new System.Windows.Forms.ComboBox();
            this.btnOpenEntryArea = new System.Windows.Forms.Button();
            this.grpEntryPosition = new System.Windows.Forms.GroupBox();
            this.lblPositionX = new System.Windows.Forms.Label();
            this.nudPositionX = new System.Windows.Forms.NumericUpDown();
            this.lblPositionY = new System.Windows.Forms.Label();
            this.nudPositionY = new System.Windows.Forms.NumericUpDown();
            this.lblPositionZ = new System.Windows.Forms.Label();
            this.nudPositionZ = new System.Windows.Forms.NumericUpDown();
            this.grpEntryOrientation = new System.Windows.Forms.GroupBox();
            this.lblDirectionX = new System.Windows.Forms.Label();
            this.nudDirectionX = new System.Windows.Forms.NumericUpDown();
            this.lblDirectionY = new System.Windows.Forms.Label();
            this.nudDirectionY = new System.Windows.Forms.NumericUpDown();
            this.lblBearing = new System.Windows.Forms.Label();
            this.nudBearing = new System.Windows.Forms.NumericUpDown();
            this.grpEntryPreview = new System.Windows.Forms.GroupBox();
            this.pnlEntryPreview = new System.Windows.Forms.Panel();
            this.lblEntryPreview = new System.Windows.Forms.Label();
            this.btnSelectEntryPosition = new System.Windows.Forms.Button();
            this.btnResetEntryPosition = new System.Windows.Forms.Button();
            this.tpgEvents = new System.Windows.Forms.TabPage();
            this.dgvEvents = new System.Windows.Forms.DataGridView();
            this.colEventName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEventField = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEventScript = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEventStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.rtbEventDescription = new System.Windows.Forms.RichTextBox();
            this.tlsEvents = new System.Windows.Forms.ToolStrip();
            this.tsbAssignEventScript = new System.Windows.Forms.ToolStripButton();
            this.tsbCreateEventScript = new System.Windows.Forms.ToolStripButton();
            this.tsbEditEventScript = new System.Windows.Forms.ToolStripButton();
            this.tsbClearEventScript = new System.Windows.Forms.ToolStripButton();
            this.tsbValidateEvents = new System.Windows.Forms.ToolStripButton();
            this.tpgResources = new System.Windows.Forms.TabPage();
            this.lvwResources = new System.Windows.Forms.ListView();
            this.colResourceName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colResourceType = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colResourceSize = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colResourceSource = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colResourceStatus = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cmsResources = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuResourceOpen = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuResourceOpenReadOnly = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuResourceSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuResourceReplace = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuResourceExtract = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuResourceRemove = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuResourceSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuResourceCopyName = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuResourceProperties = new System.Windows.Forms.ToolStripMenuItem();
            this.tlsResources = new System.Windows.Forms.ToolStrip();
            this.tsbImportResource = new System.Windows.Forms.ToolStripButton();
            this.tsbOpenResource = new System.Windows.Forms.ToolStripButton();
            this.tsbReplaceResource = new System.Windows.Forms.ToolStripButton();
            this.tsbExtractResource = new System.Windows.Forms.ToolStripButton();
            this.tsbDeleteResource = new System.Windows.Forms.ToolStripButton();
            this.pnlResourceFilter = new System.Windows.Forms.Panel();
            this.lblResourceFilter = new System.Windows.Forms.Label();
            this.txtResourceFilter = new System.Windows.Forms.TextBox();
            this.cboResourceType = new System.Windows.Forms.ComboBox();
            this.btnClearResourceFilter = new System.Windows.Forms.Button();
            this.tpgBuild = new System.Windows.Forms.TabPage();
            this.grpBuildConfiguration = new System.Windows.Forms.GroupBox();
            this.lblBuildConfiguration = new System.Windows.Forms.Label();
            this.cboBuildConfiguration = new System.Windows.Forms.ComboBox();
            this.lblOutputFormat = new System.Windows.Forms.Label();
            this.cboOutputFormat = new System.Windows.Forms.ComboBox();
            this.lblOutputDirectory = new System.Windows.Forms.Label();
            this.txtOutputDirectory = new System.Windows.Forms.TextBox();
            this.btnBrowseOutputDirectory = new System.Windows.Forms.Button();
            this.lblOutputName = new System.Windows.Forms.Label();
            this.txtOutputName = new System.Windows.Forms.TextBox();
            this.grpBuildOptions = new System.Windows.Forms.GroupBox();
            this.chkValidateBeforeBuild = new System.Windows.Forms.CheckBox();
            this.chkCompileScripts = new System.Windows.Forms.CheckBox();
            this.chkIncludeDependencies = new System.Windows.Forms.CheckBox();
            this.chkBackupExistingModule = new System.Windows.Forms.CheckBox();
            this.chkGenerateManifest = new System.Windows.Forms.CheckBox();
            this.chkGenerateBuildReport = new System.Windows.Forms.CheckBox();
            this.chkIncludeSourceScripts = new System.Windows.Forms.CheckBox();
            this.chkOverwriteOutput = new System.Windows.Forms.CheckBox();
            this.btnBuildModule = new System.Windows.Forms.Button();
            this.btnCleanBuild = new System.Windows.Forms.Button();
            this.btnOpenBuildDirectory = new System.Windows.Forms.Button();
            this.tabProperties = new System.Windows.Forms.TabControl();
            this.tpgSelectedProperties = new System.Windows.Forms.TabPage();
            this.prgSelectedResource = new System.Windows.Forms.PropertyGrid();
            this.tpgModuleSummary = new System.Windows.Forms.TabPage();
            this.lvwModuleSummary = new System.Windows.Forms.ListView();
            this.colSummaryProperty = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colSummaryValue = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lblProperties = new System.Windows.Forms.Label();
            this.tabDiagnostics = new System.Windows.Forms.TabControl();
            this.tpgOutput = new System.Windows.Forms.TabPage();
            this.rtbOutput = new System.Windows.Forms.RichTextBox();
            this.tlsOutput = new System.Windows.Forms.ToolStrip();
            this.tsbClearOutput = new System.Windows.Forms.ToolStripButton();
            this.tsbSaveOutput = new System.Windows.Forms.ToolStripButton();
            this.tpgValidation = new System.Windows.Forms.TabPage();
            this.lvwValidation = new System.Windows.Forms.ListView();
            this.colValidationSeverity = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colValidationCode = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colValidationResource = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colValidationDescription = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tlsValidation = new System.Windows.Forms.ToolStrip();
            this.tsbShowErrors = new System.Windows.Forms.ToolStripButton();
            this.tsbShowWarnings = new System.Windows.Forms.ToolStripButton();
            this.tsbShowMessages = new System.Windows.Forms.ToolStripButton();
            this.tsbClearValidation = new System.Windows.Forms.ToolStripButton();
            this.tpgDependencies = new System.Windows.Forms.TabPage();
            this.spcDependencies = new System.Windows.Forms.SplitContainer();
            this.tvwDependencies = new System.Windows.Forms.TreeView();
            this.lvwDependencies = new System.Windows.Forms.ListView();
            this.colDependencyName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colDependencyType = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colDependencySource = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colDependencyStatus = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tpgBuildResults = new System.Windows.Forms.TabPage();
            this.lvwBuildResults = new System.Windows.Forms.ListView();
            this.colBuildTime = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colBuildConfiguration = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colBuildStatus = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colBuildResourceCount = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colBuildDuration = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colBuildOutput = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.stsModule = new System.Windows.Forms.StatusStrip();
            this.stlStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlAreaCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlResourceCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlErrors = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlWarnings = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlModified = new System.Windows.Forms.ToolStripStatusLabel();
            this.stpModuleProgress = new System.Windows.Forms.ToolStripProgressBar();
            this.ttpModule = new System.Windows.Forms.ToolTip(this.components);
            this.erpModule = new System.Windows.Forms.ErrorProvider(this.components);
            this.pnlHeader.SuspendLayout();
            this.tlsModule.SuspendLayout();
            this.grpModuleInformation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcMain)).BeginInit();
            this.spcMain.Panel1.SuspendLayout();
            this.spcMain.Panel2.SuspendLayout();
            this.spcMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcExplorer)).BeginInit();
            this.spcExplorer.Panel1.SuspendLayout();
            this.spcExplorer.Panel2.SuspendLayout();
            this.spcExplorer.SuspendLayout();
            this.cmsExplorer.SuspendLayout();
            this.tlsExplorer.SuspendLayout();
            this.pnlExplorerFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcWorkspace)).BeginInit();
            this.spcWorkspace.Panel1.SuspendLayout();
            this.spcWorkspace.Panel2.SuspendLayout();
            this.spcWorkspace.SuspendLayout();
            this.tabModule.SuspendLayout();
            this.tpgGeneral.SuspendLayout();
            this.grpIdentity.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudModuleNameStrRef)).BeginInit();
            this.grpTimeConfiguration.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDawnHour)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDuskHour)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMinutesPerHour)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStartHour)).BeginInit();
            this.grpDescription.SuspendLayout();
            this.tpgAreas.SuspendLayout();
            this.cmsAreas.SuspendLayout();
            this.tlsAreas.SuspendLayout();
            this.tpgEntryPoint.SuspendLayout();
            this.grpEntryArea.SuspendLayout();
            this.grpEntryPosition.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPositionX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPositionY)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPositionZ)).BeginInit();
            this.grpEntryOrientation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDirectionX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDirectionY)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudBearing)).BeginInit();
            this.grpEntryPreview.SuspendLayout();
            this.pnlEntryPreview.SuspendLayout();
            this.tpgEvents.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEvents)).BeginInit();
            this.tlsEvents.SuspendLayout();
            this.tpgResources.SuspendLayout();
            this.cmsResources.SuspendLayout();
            this.tlsResources.SuspendLayout();
            this.pnlResourceFilter.SuspendLayout();
            this.tpgBuild.SuspendLayout();
            this.grpBuildConfiguration.SuspendLayout();
            this.grpBuildOptions.SuspendLayout();
            this.tabProperties.SuspendLayout();
            this.tpgSelectedProperties.SuspendLayout();
            this.tpgModuleSummary.SuspendLayout();
            this.tabDiagnostics.SuspendLayout();
            this.tpgOutput.SuspendLayout();
            this.tlsOutput.SuspendLayout();
            this.tpgValidation.SuspendLayout();
            this.tlsValidation.SuspendLayout();
            this.tpgDependencies.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcDependencies)).BeginInit();
            this.spcDependencies.Panel1.SuspendLayout();
            this.spcDependencies.Panel2.SuspendLayout();
            this.spcDependencies.SuspendLayout();
            this.tpgBuildResults.SuspendLayout();
            this.stsModule.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.erpModule)).BeginInit();
            this.SuspendLayout();
            // 
            // ofdModule
            // 
            this.ofdModule.Filter = "Module Resources (*.mod;*.rim;*.ifo)|*.mod;*.rim;*.ifo|MOD Module Archives (*.mod" +
    ")|*.mod|RIM Resource Archives (*.rim)|*.rim|Module Information (*.ifo)|*.ifo|All" +
    " Files (*.*)|*.*";
            this.ofdModule.RestoreDirectory = true;
            this.ofdModule.Title = "Open Game Module";
            // 
            // ofdResources
            // 
            this.ofdResources.Filter = "Game Resources|*.are;*.git;*.ifo;*.dlg;*.nss;*.ncs;*.utc;*.uti;*.utp;*.utd;*.utm;" +
    "*.utt;*.utw;*.ute;*.uts;*.pth;*.lyt;*.vis;*.wok;*.mdl;*.mdx;*.tpc;*.tga|All File" +
    "s (*.*)|*.*";
            this.ofdResources.Multiselect = true;
            this.ofdResources.RestoreDirectory = true;
            this.ofdResources.Title = "Import Module Resources";
            // 
            // ofdArea
            // 
            this.ofdArea.Filter = "Area Resources (*.are;*.git;*.pth)|*.are;*.git;*.pth|Area Definitions (*.are)|*.a" +
    "re|All Files (*.*)|*.*";
            this.ofdArea.Multiselect = true;
            this.ofdArea.RestoreDirectory = true;
            this.ofdArea.Title = "Import Area Resources";
            // 
            // sfdModule
            // 
            this.sfdModule.DefaultExt = "mod";
            this.sfdModule.Filter = "MOD Module Archive (*.mod)|*.mod|RIM Resource Archive (*.rim)|*.rim|All Files (*." +
    "*)|*.*";
            this.sfdModule.RestoreDirectory = true;
            this.sfdModule.Title = "Save Game Module";
            // 
            // sfdBuildReport
            // 
            this.sfdBuildReport.DefaultExt = "log";
            this.sfdBuildReport.FileName = "OdysseyModuleBuild";
            this.sfdBuildReport.Filter = "Log Files (*.log)|*.log|Text Documents (*.txt)|*.txt|XML Documents (*.xml)|*.xml|" +
    "All Files (*.*)|*.*";
            this.sfdBuildReport.RestoreDirectory = true;
            this.sfdBuildReport.Title = "Save Module Build Report";
            // 
            // fbdOutputDirectory
            // 
            this.fbdOutputDirectory.Description = "Select the module build output directory.";
            // 
            // fbdExtractionDirectory
            // 
            this.fbdExtractionDirectory.Description = "Select the module resource extraction directory.";
            // 
            // bgwModuleBuild
            // 
            this.bgwModuleBuild.WorkerReportsProgress = true;
            this.bgwModuleBuild.WorkerSupportsCancellation = true;
            // 
            // bgwModuleValidation
            // 
            this.bgwModuleValidation.WorkerReportsProgress = true;
            this.bgwModuleValidation.WorkerSupportsCancellation = true;
            // 
            // pnlHeader
            // 
            this.pnlHeader.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblDescription);
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1116, 65);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(52)))), ((int)(((byte)(75)))));
            this.lblTitle.Location = new System.Drawing.Point(12, 6);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(161, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Module Editor";
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblDescription.Location = new System.Drawing.Point(15, 40);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(331, 13);
            this.lblDescription.TabIndex = 1;
            this.lblDescription.Text = "Create, configure, manage and build Odyssey Engine game modules.";
            // 
            // tlsModule
            // 
            this.tlsModule.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tlsModule.AutoSize = false;
            this.tlsModule.Dock = System.Windows.Forms.DockStyle.None;
            this.tlsModule.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsModule.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbNew,
            this.tsbOpen,
            this.tsbSave,
            this.tsbSaveAs,
            this.tlsSeparator1,
            this.tsbAddArea,
            this.tsbAddResource,
            this.tsbRemoveResource,
            this.tsbRefresh,
            this.tlsSeparator2,
            this.tsbValidate,
            this.tsbBuild,
            this.tsbExport,
            this.tsbTestModule,
            this.tsbCancelOperation});
            this.tlsModule.Location = new System.Drawing.Point(0, 65);
            this.tlsModule.Name = "tlsModule";
            this.tlsModule.Size = new System.Drawing.Size(1116, 28);
            this.tlsModule.TabIndex = 1;
            // 
            // tsbNew
            // 
            this.tsbNew.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbNew.Name = "tsbNew";
            this.tsbNew.Size = new System.Drawing.Size(35, 25);
            this.tsbNew.Text = "New";
            // 
            // tsbOpen
            // 
            this.tsbOpen.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbOpen.Name = "tsbOpen";
            this.tsbOpen.Size = new System.Drawing.Size(40, 25);
            this.tsbOpen.Text = "Open";
            // 
            // tsbSave
            // 
            this.tsbSave.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbSave.Name = "tsbSave";
            this.tsbSave.Size = new System.Drawing.Size(35, 25);
            this.tsbSave.Text = "Save";
            // 
            // tsbSaveAs
            // 
            this.tsbSaveAs.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbSaveAs.Name = "tsbSaveAs";
            this.tsbSaveAs.Size = new System.Drawing.Size(51, 25);
            this.tsbSaveAs.Text = "Save As";
            // 
            // tlsSeparator1
            // 
            this.tlsSeparator1.Name = "tlsSeparator1";
            this.tlsSeparator1.Size = new System.Drawing.Size(6, 28);
            // 
            // tsbAddArea
            // 
            this.tsbAddArea.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbAddArea.Name = "tsbAddArea";
            this.tsbAddArea.Size = new System.Drawing.Size(60, 25);
            this.tsbAddArea.Text = "Add Area";
            // 
            // tsbAddResource
            // 
            this.tsbAddResource.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbAddResource.Name = "tsbAddResource";
            this.tsbAddResource.Size = new System.Drawing.Size(84, 25);
            this.tsbAddResource.Text = "Add Resource";
            // 
            // tsbRemoveResource
            // 
            this.tsbRemoveResource.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRemoveResource.Name = "tsbRemoveResource";
            this.tsbRemoveResource.Size = new System.Drawing.Size(54, 25);
            this.tsbRemoveResource.Text = "Remove";
            // 
            // tsbRefresh
            // 
            this.tsbRefresh.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRefresh.Name = "tsbRefresh";
            this.tsbRefresh.Size = new System.Drawing.Size(50, 25);
            this.tsbRefresh.Text = "Refresh";
            // 
            // tlsSeparator2
            // 
            this.tlsSeparator2.Name = "tlsSeparator2";
            this.tlsSeparator2.Size = new System.Drawing.Size(6, 28);
            // 
            // tsbValidate
            // 
            this.tsbValidate.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbValidate.Name = "tsbValidate";
            this.tsbValidate.Size = new System.Drawing.Size(52, 25);
            this.tsbValidate.Text = "Validate";
            // 
            // tsbBuild
            // 
            this.tsbBuild.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbBuild.Name = "tsbBuild";
            this.tsbBuild.Size = new System.Drawing.Size(38, 25);
            this.tsbBuild.Text = "Build";
            // 
            // tsbExport
            // 
            this.tsbExport.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbExport.Name = "tsbExport";
            this.tsbExport.Size = new System.Drawing.Size(45, 25);
            this.tsbExport.Text = "Export";
            // 
            // tsbTestModule
            // 
            this.tsbTestModule.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbTestModule.Name = "tsbTestModule";
            this.tsbTestModule.Size = new System.Drawing.Size(75, 25);
            this.tsbTestModule.Text = "Test Module";
            // 
            // tsbCancelOperation
            // 
            this.tsbCancelOperation.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbCancelOperation.Enabled = false;
            this.tsbCancelOperation.Name = "tsbCancelOperation";
            this.tsbCancelOperation.Size = new System.Drawing.Size(103, 25);
            this.tsbCancelOperation.Text = "Cancel Operation";
            // 
            // grpModuleInformation
            // 
            this.grpModuleInformation.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpModuleInformation.Controls.Add(this.lblModule);
            this.grpModuleInformation.Controls.Add(this.txtModule);
            this.grpModuleInformation.Controls.Add(this.lblTargetGame);
            this.grpModuleInformation.Controls.Add(this.cboTargetGame);
            this.grpModuleInformation.Controls.Add(this.lblModuleFormat);
            this.grpModuleInformation.Controls.Add(this.cboModuleFormat);
            this.grpModuleInformation.Location = new System.Drawing.Point(12, 103);
            this.grpModuleInformation.Name = "grpModuleInformation";
            this.grpModuleInformation.Size = new System.Drawing.Size(1092, 60);
            this.grpModuleInformation.TabIndex = 2;
            this.grpModuleInformation.TabStop = false;
            this.grpModuleInformation.Text = "Module Information";
            // 
            // lblModule
            // 
            this.lblModule.AutoSize = true;
            this.lblModule.Location = new System.Drawing.Point(12, 27);
            this.lblModule.Name = "lblModule";
            this.lblModule.Size = new System.Drawing.Size(45, 13);
            this.lblModule.TabIndex = 0;
            this.lblModule.Text = "Module:";
            // 
            // txtModule
            // 
            this.txtModule.Location = new System.Drawing.Point(72, 23);
            this.txtModule.Name = "txtModule";
            this.txtModule.ReadOnly = true;
            this.txtModule.Size = new System.Drawing.Size(280, 20);
            this.txtModule.TabIndex = 0;
            this.txtModule.Text = "No module loaded";
            // 
            // lblTargetGame
            // 
            this.lblTargetGame.AutoSize = true;
            this.lblTargetGame.Location = new System.Drawing.Point(368, 27);
            this.lblTargetGame.Name = "lblTargetGame";
            this.lblTargetGame.Size = new System.Drawing.Size(72, 13);
            this.lblTargetGame.TabIndex = 1;
            this.lblTargetGame.Text = "Target Game:";
            // 
            // cboTargetGame
            // 
            this.cboTargetGame.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTargetGame.FormattingEnabled = true;
            this.cboTargetGame.Items.AddRange(new object[] {
            "Active Game Installation",
            "Knights of the Old Republic",
            "Knights of the Old Republic II"});
            this.cboTargetGame.Location = new System.Drawing.Point(450, 23);
            this.cboTargetGame.Name = "cboTargetGame";
            this.cboTargetGame.Size = new System.Drawing.Size(290, 21);
            this.cboTargetGame.TabIndex = 1;
            this.ttpModule.SetToolTip(this.cboTargetGame, "Select the target game for module development.");
            // 
            // lblModuleFormat
            // 
            this.lblModuleFormat.AutoSize = true;
            this.lblModuleFormat.Location = new System.Drawing.Point(756, 27);
            this.lblModuleFormat.Name = "lblModuleFormat";
            this.lblModuleFormat.Size = new System.Drawing.Size(42, 13);
            this.lblModuleFormat.TabIndex = 2;
            this.lblModuleFormat.Text = "Format:";
            // 
            // cboModuleFormat
            // 
            this.cboModuleFormat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboModuleFormat.FormattingEnabled = true;
            this.cboModuleFormat.Items.AddRange(new object[] {
            "MOD Module Archive",
            "RIM Module Resources",
            "Extracted Module Directory"});
            this.cboModuleFormat.Location = new System.Drawing.Point(810, 23);
            this.cboModuleFormat.Name = "cboModuleFormat";
            this.cboModuleFormat.Size = new System.Drawing.Size(210, 21);
            this.cboModuleFormat.TabIndex = 2;
            // 
            // spcMain
            // 
            this.spcMain.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.spcMain.Location = new System.Drawing.Point(12, 173);
            this.spcMain.Name = "spcMain";
            this.spcMain.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // spcMain.Panel1
            // 
            this.spcMain.Panel1.Controls.Add(this.spcExplorer);
            this.spcMain.Panel1MinSize = 250;
            // 
            // spcMain.Panel2
            // 
            this.spcMain.Panel2.Controls.Add(this.tabDiagnostics);
            this.spcMain.Panel2MinSize = 90;
            this.spcMain.Size = new System.Drawing.Size(1092, 515);
            this.spcMain.SplitterDistance = 379;
            this.spcMain.SplitterWidth = 6;
            this.spcMain.TabIndex = 3;
            // 
            // spcExplorer
            // 
            this.spcExplorer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spcExplorer.Location = new System.Drawing.Point(0, 0);
            this.spcExplorer.Name = "spcExplorer";
            // 
            // spcExplorer.Panel1
            // 
            this.spcExplorer.Panel1.Controls.Add(this.tvwModule);
            this.spcExplorer.Panel1.Controls.Add(this.tlsExplorer);
            this.spcExplorer.Panel1.Controls.Add(this.pnlExplorerFilter);
            this.spcExplorer.Panel1.Controls.Add(this.lblModuleExplorer);
            this.spcExplorer.Panel1MinSize = 170;
            // 
            // spcExplorer.Panel2
            // 
            this.spcExplorer.Panel2.Controls.Add(this.spcWorkspace);
            this.spcExplorer.Panel2MinSize = 650;
            this.spcExplorer.Size = new System.Drawing.Size(1092, 379);
            this.spcExplorer.SplitterDistance = 208;
            this.spcExplorer.SplitterWidth = 6;
            this.spcExplorer.TabIndex = 0;
            // 
            // tvwModule
            // 
            this.tvwModule.ContextMenuStrip = this.cmsExplorer;
            this.tvwModule.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tvwModule.HideSelection = false;
            this.tvwModule.Location = new System.Drawing.Point(0, 81);
            this.tvwModule.Name = "tvwModule";
            treeNode1.Name = "trnModuleInformation";
            treeNode1.Text = "Module Information (IFO)";
            treeNode2.Name = "trnAreas";
            treeNode2.Text = "Areas";
            treeNode3.Name = "trnCreatures";
            treeNode3.Text = "Creatures";
            treeNode4.Name = "trnItems";
            treeNode4.Text = "Items";
            treeNode5.Name = "trnPlaceables";
            treeNode5.Text = "Placeables";
            treeNode6.Name = "trnDoors";
            treeNode6.Text = "Doors";
            treeNode7.Name = "trnDialogues";
            treeNode7.Text = "Dialogues";
            treeNode8.Name = "trnScripts";
            treeNode8.Text = "Scripts";
            treeNode9.Name = "trnMerchants";
            treeNode9.Text = "Merchants";
            treeNode10.Name = "trnTriggers";
            treeNode10.Text = "Triggers";
            treeNode11.Name = "trnWaypoints";
            treeNode11.Text = "Waypoints";
            treeNode12.Name = "trnEncounters";
            treeNode12.Text = "Encounters";
            treeNode13.Name = "trnSounds";
            treeNode13.Text = "Sounds";
            treeNode14.Name = "trnOtherResources";
            treeNode14.Text = "Other Resources";
            treeNode15.Name = "trnModule";
            treeNode15.Text = "Module";
            this.tvwModule.Nodes.AddRange(new System.Windows.Forms.TreeNode[] {
            treeNode15});
            this.tvwModule.ShowNodeToolTips = true;
            this.tvwModule.Size = new System.Drawing.Size(208, 298);
            this.tvwModule.TabIndex = 2;
            // 
            // cmsExplorer
            // 
            this.cmsExplorer.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuExplorerOpen,
            this.mnuExplorerOpenReadOnly,
            this.mnuExplorerSeparator1,
            this.mnuExplorerAddArea,
            this.mnuExplorerAddResource,
            this.mnuExplorerRename,
            this.mnuExplorerRemove,
            this.mnuExplorerSeparator2,
            this.mnuExplorerExtract,
            this.mnuExplorerValidate,
            this.mnuExplorerRefresh,
            this.mnuExplorerProperties});
            this.cmsExplorer.Name = "cmsExplorer";
            this.cmsExplorer.Size = new System.Drawing.Size(193, 236);
            // 
            // mnuExplorerOpen
            // 
            this.mnuExplorerOpen.Name = "mnuExplorerOpen";
            this.mnuExplorerOpen.Size = new System.Drawing.Size(192, 22);
            this.mnuExplorerOpen.Text = "Open";
            // 
            // mnuExplorerOpenReadOnly
            // 
            this.mnuExplorerOpenReadOnly.Name = "mnuExplorerOpenReadOnly";
            this.mnuExplorerOpenReadOnly.Size = new System.Drawing.Size(192, 22);
            this.mnuExplorerOpenReadOnly.Text = "Open Read-Only";
            // 
            // mnuExplorerSeparator1
            // 
            this.mnuExplorerSeparator1.Name = "mnuExplorerSeparator1";
            this.mnuExplorerSeparator1.Size = new System.Drawing.Size(189, 6);
            // 
            // mnuExplorerAddArea
            // 
            this.mnuExplorerAddArea.Name = "mnuExplorerAddArea";
            this.mnuExplorerAddArea.Size = new System.Drawing.Size(192, 22);
            this.mnuExplorerAddArea.Text = "Add Area";
            // 
            // mnuExplorerAddResource
            // 
            this.mnuExplorerAddResource.Name = "mnuExplorerAddResource";
            this.mnuExplorerAddResource.Size = new System.Drawing.Size(192, 22);
            this.mnuExplorerAddResource.Text = "Add Resource";
            // 
            // mnuExplorerRename
            // 
            this.mnuExplorerRename.Name = "mnuExplorerRename";
            this.mnuExplorerRename.Size = new System.Drawing.Size(192, 22);
            this.mnuExplorerRename.Text = "Rename";
            // 
            // mnuExplorerRemove
            // 
            this.mnuExplorerRemove.Name = "mnuExplorerRemove";
            this.mnuExplorerRemove.Size = new System.Drawing.Size(192, 22);
            this.mnuExplorerRemove.Text = "Remove From Module";
            // 
            // mnuExplorerSeparator2
            // 
            this.mnuExplorerSeparator2.Name = "mnuExplorerSeparator2";
            this.mnuExplorerSeparator2.Size = new System.Drawing.Size(189, 6);
            // 
            // mnuExplorerExtract
            // 
            this.mnuExplorerExtract.Name = "mnuExplorerExtract";
            this.mnuExplorerExtract.Size = new System.Drawing.Size(192, 22);
            this.mnuExplorerExtract.Text = "Extract Resource";
            // 
            // mnuExplorerValidate
            // 
            this.mnuExplorerValidate.Name = "mnuExplorerValidate";
            this.mnuExplorerValidate.Size = new System.Drawing.Size(192, 22);
            this.mnuExplorerValidate.Text = "Validate";
            // 
            // mnuExplorerRefresh
            // 
            this.mnuExplorerRefresh.Name = "mnuExplorerRefresh";
            this.mnuExplorerRefresh.Size = new System.Drawing.Size(192, 22);
            this.mnuExplorerRefresh.Text = "Refresh";
            // 
            // mnuExplorerProperties
            // 
            this.mnuExplorerProperties.Name = "mnuExplorerProperties";
            this.mnuExplorerProperties.Size = new System.Drawing.Size(192, 22);
            this.mnuExplorerProperties.Text = "Properties";
            // 
            // tlsExplorer
            // 
            this.tlsExplorer.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsExplorer.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbExpandAll,
            this.tsbCollapseAll,
            this.tsbRefreshExplorer});
            this.tlsExplorer.Location = new System.Drawing.Point(0, 56);
            this.tlsExplorer.Name = "tlsExplorer";
            this.tlsExplorer.Size = new System.Drawing.Size(208, 25);
            this.tlsExplorer.TabIndex = 1;
            // 
            // tsbExpandAll
            // 
            this.tsbExpandAll.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbExpandAll.Name = "tsbExpandAll";
            this.tsbExpandAll.Size = new System.Drawing.Size(67, 22);
            this.tsbExpandAll.Text = "Expand All";
            // 
            // tsbCollapseAll
            // 
            this.tsbCollapseAll.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbCollapseAll.Name = "tsbCollapseAll";
            this.tsbCollapseAll.Size = new System.Drawing.Size(73, 22);
            this.tsbCollapseAll.Text = "Collapse All";
            // 
            // tsbRefreshExplorer
            // 
            this.tsbRefreshExplorer.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRefreshExplorer.Name = "tsbRefreshExplorer";
            this.tsbRefreshExplorer.Size = new System.Drawing.Size(50, 22);
            this.tsbRefreshExplorer.Text = "Refresh";
            // 
            // pnlExplorerFilter
            // 
            this.pnlExplorerFilter.Controls.Add(this.txtExplorerFilter);
            this.pnlExplorerFilter.Controls.Add(this.btnClearExplorerFilter);
            this.pnlExplorerFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlExplorerFilter.Location = new System.Drawing.Point(0, 24);
            this.pnlExplorerFilter.Name = "pnlExplorerFilter";
            this.pnlExplorerFilter.Size = new System.Drawing.Size(208, 32);
            this.pnlExplorerFilter.TabIndex = 0;
            // 
            // txtExplorerFilter
            // 
            this.txtExplorerFilter.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtExplorerFilter.Location = new System.Drawing.Point(5, 6);
            this.txtExplorerFilter.Name = "txtExplorerFilter";
            this.txtExplorerFilter.Size = new System.Drawing.Size(168, 20);
            this.txtExplorerFilter.TabIndex = 0;
            this.ttpModule.SetToolTip(this.txtExplorerFilter, "Filter resources displayed in the module explorer.");
            // 
            // btnClearExplorerFilter
            // 
            this.btnClearExplorerFilter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClearExplorerFilter.Location = new System.Drawing.Point(178, 4);
            this.btnClearExplorerFilter.Name = "btnClearExplorerFilter";
            this.btnClearExplorerFilter.Size = new System.Drawing.Size(25, 24);
            this.btnClearExplorerFilter.TabIndex = 1;
            this.btnClearExplorerFilter.Text = "X";
            this.btnClearExplorerFilter.UseVisualStyleBackColor = true;
            // 
            // lblModuleExplorer
            // 
            this.lblModuleExplorer.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblModuleExplorer.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblModuleExplorer.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblModuleExplorer.Location = new System.Drawing.Point(0, 0);
            this.lblModuleExplorer.Name = "lblModuleExplorer";
            this.lblModuleExplorer.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lblModuleExplorer.Size = new System.Drawing.Size(208, 24);
            this.lblModuleExplorer.TabIndex = 3;
            this.lblModuleExplorer.Text = "Module Explorer";
            this.lblModuleExplorer.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // spcWorkspace
            // 
            this.spcWorkspace.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spcWorkspace.Location = new System.Drawing.Point(0, 0);
            this.spcWorkspace.Name = "spcWorkspace";
            // 
            // spcWorkspace.Panel1
            // 
            this.spcWorkspace.Panel1.Controls.Add(this.tabModule);
            this.spcWorkspace.Panel1MinSize = 420;
            // 
            // spcWorkspace.Panel2
            // 
            this.spcWorkspace.Panel2.Controls.Add(this.tabProperties);
            this.spcWorkspace.Panel2.Controls.Add(this.lblProperties);
            this.spcWorkspace.Panel2MinSize = 220;
            this.spcWorkspace.Size = new System.Drawing.Size(878, 379);
            this.spcWorkspace.SplitterDistance = 617;
            this.spcWorkspace.SplitterWidth = 6;
            this.spcWorkspace.TabIndex = 0;
            // 
            // tabModule
            // 
            this.tabModule.Controls.Add(this.tpgGeneral);
            this.tabModule.Controls.Add(this.tpgAreas);
            this.tabModule.Controls.Add(this.tpgEntryPoint);
            this.tabModule.Controls.Add(this.tpgEvents);
            this.tabModule.Controls.Add(this.tpgResources);
            this.tabModule.Controls.Add(this.tpgBuild);
            this.tabModule.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabModule.Location = new System.Drawing.Point(0, 0);
            this.tabModule.Name = "tabModule";
            this.tabModule.SelectedIndex = 0;
            this.tabModule.Size = new System.Drawing.Size(617, 379);
            this.tabModule.TabIndex = 0;
            // 
            // tpgGeneral
            // 
            this.tpgGeneral.AutoScroll = true;
            this.tpgGeneral.Controls.Add(this.grpIdentity);
            this.tpgGeneral.Controls.Add(this.grpTimeConfiguration);
            this.tpgGeneral.Controls.Add(this.grpDescription);
            this.tpgGeneral.Location = new System.Drawing.Point(4, 22);
            this.tpgGeneral.Name = "tpgGeneral";
            this.tpgGeneral.Padding = new System.Windows.Forms.Padding(3);
            this.tpgGeneral.Size = new System.Drawing.Size(609, 353);
            this.tpgGeneral.TabIndex = 0;
            this.tpgGeneral.Text = "General";
            this.tpgGeneral.UseVisualStyleBackColor = true;
            // 
            // grpIdentity
            // 
            this.grpIdentity.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpIdentity.Controls.Add(this.lblModuleName);
            this.grpIdentity.Controls.Add(this.txtModuleName);
            this.grpIdentity.Controls.Add(this.lblModuleTag);
            this.grpIdentity.Controls.Add(this.txtModuleTag);
            this.grpIdentity.Controls.Add(this.lblModuleResRef);
            this.grpIdentity.Controls.Add(this.txtModuleResRef);
            this.grpIdentity.Controls.Add(this.lblModuleVersion);
            this.grpIdentity.Controls.Add(this.txtModuleVersion);
            this.grpIdentity.Controls.Add(this.lblModuleNameStrRef);
            this.grpIdentity.Controls.Add(this.nudModuleNameStrRef);
            this.grpIdentity.Controls.Add(this.btnResolveModuleName);
            this.grpIdentity.Location = new System.Drawing.Point(8, 8);
            this.grpIdentity.Name = "grpIdentity";
            this.grpIdentity.Size = new System.Drawing.Size(576, 174);
            this.grpIdentity.TabIndex = 0;
            this.grpIdentity.TabStop = false;
            this.grpIdentity.Text = "Module Identity";
            // 
            // lblModuleName
            // 
            this.lblModuleName.AutoSize = true;
            this.lblModuleName.Location = new System.Drawing.Point(12, 25);
            this.lblModuleName.Name = "lblModuleName";
            this.lblModuleName.Size = new System.Drawing.Size(76, 13);
            this.lblModuleName.TabIndex = 0;
            this.lblModuleName.Text = "Module Name:";
            // 
            // txtModuleName
            // 
            this.txtModuleName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtModuleName.Location = new System.Drawing.Point(132, 21);
            this.txtModuleName.Name = "txtModuleName";
            this.txtModuleName.Size = new System.Drawing.Size(432, 20);
            this.txtModuleName.TabIndex = 0;
            // 
            // lblModuleTag
            // 
            this.lblModuleTag.AutoSize = true;
            this.lblModuleTag.Location = new System.Drawing.Point(12, 53);
            this.lblModuleTag.Name = "lblModuleTag";
            this.lblModuleTag.Size = new System.Drawing.Size(67, 13);
            this.lblModuleTag.TabIndex = 1;
            this.lblModuleTag.Text = "Module Tag:";
            // 
            // txtModuleTag
            // 
            this.txtModuleTag.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtModuleTag.Location = new System.Drawing.Point(132, 49);
            this.txtModuleTag.Name = "txtModuleTag";
            this.txtModuleTag.Size = new System.Drawing.Size(432, 20);
            this.txtModuleTag.TabIndex = 1;
            // 
            // lblModuleResRef
            // 
            this.lblModuleResRef.AutoSize = true;
            this.lblModuleResRef.Location = new System.Drawing.Point(12, 81);
            this.lblModuleResRef.Name = "lblModuleResRef";
            this.lblModuleResRef.Size = new System.Drawing.Size(84, 13);
            this.lblModuleResRef.TabIndex = 2;
            this.lblModuleResRef.Text = "Module ResRef:";
            // 
            // txtModuleResRef
            // 
            this.txtModuleResRef.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtModuleResRef.Location = new System.Drawing.Point(132, 77);
            this.txtModuleResRef.MaxLength = 16;
            this.txtModuleResRef.Name = "txtModuleResRef";
            this.txtModuleResRef.Size = new System.Drawing.Size(432, 20);
            this.txtModuleResRef.TabIndex = 2;
            this.ttpModule.SetToolTip(this.txtModuleResRef, "Module resource reference, limited to 16 characters.");
            // 
            // lblModuleVersion
            // 
            this.lblModuleVersion.AutoSize = true;
            this.lblModuleVersion.Location = new System.Drawing.Point(12, 109);
            this.lblModuleVersion.Name = "lblModuleVersion";
            this.lblModuleVersion.Size = new System.Drawing.Size(83, 13);
            this.lblModuleVersion.TabIndex = 3;
            this.lblModuleVersion.Text = "Module Version:";
            // 
            // txtModuleVersion
            // 
            this.txtModuleVersion.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtModuleVersion.Location = new System.Drawing.Point(132, 105);
            this.txtModuleVersion.Name = "txtModuleVersion";
            this.txtModuleVersion.Size = new System.Drawing.Size(432, 20);
            this.txtModuleVersion.TabIndex = 3;
            // 
            // lblModuleNameStrRef
            // 
            this.lblModuleNameStrRef.AutoSize = true;
            this.lblModuleNameStrRef.Location = new System.Drawing.Point(12, 137);
            this.lblModuleNameStrRef.Name = "lblModuleNameStrRef";
            this.lblModuleNameStrRef.Size = new System.Drawing.Size(88, 13);
            this.lblModuleNameStrRef.TabIndex = 4;
            this.lblModuleNameStrRef.Text = "Name String Ref:";
            // 
            // nudModuleNameStrRef
            // 
            this.nudModuleNameStrRef.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.nudModuleNameStrRef.Location = new System.Drawing.Point(132, 133);
            this.nudModuleNameStrRef.Maximum = new decimal(new int[] {
            -2,
            0,
            0,
            0});
            this.nudModuleNameStrRef.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            -2147483648});
            this.nudModuleNameStrRef.Name = "nudModuleNameStrRef";
            this.nudModuleNameStrRef.Size = new System.Drawing.Size(320, 20);
            this.nudModuleNameStrRef.TabIndex = 4;
            this.ttpModule.SetToolTip(this.nudModuleNameStrRef, "Talk table string reference. Use -1 for a localised string.");
            this.nudModuleNameStrRef.Value = new decimal(new int[] {
            1,
            0,
            0,
            -2147483648});
            // 
            // btnResolveModuleName
            // 
            this.btnResolveModuleName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnResolveModuleName.Location = new System.Drawing.Point(460, 131);
            this.btnResolveModuleName.Name = "btnResolveModuleName";
            this.btnResolveModuleName.Size = new System.Drawing.Size(104, 24);
            this.btnResolveModuleName.TabIndex = 5;
            this.btnResolveModuleName.Text = "Resolve";
            this.btnResolveModuleName.UseVisualStyleBackColor = true;
            // 
            // grpTimeConfiguration
            // 
            this.grpTimeConfiguration.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpTimeConfiguration.Controls.Add(this.lblDawnHour);
            this.grpTimeConfiguration.Controls.Add(this.nudDawnHour);
            this.grpTimeConfiguration.Controls.Add(this.lblDuskHour);
            this.grpTimeConfiguration.Controls.Add(this.nudDuskHour);
            this.grpTimeConfiguration.Controls.Add(this.lblMinutesPerHour);
            this.grpTimeConfiguration.Controls.Add(this.nudMinutesPerHour);
            this.grpTimeConfiguration.Controls.Add(this.lblStartHour);
            this.grpTimeConfiguration.Controls.Add(this.nudStartHour);
            this.grpTimeConfiguration.Location = new System.Drawing.Point(8, 190);
            this.grpTimeConfiguration.Name = "grpTimeConfiguration";
            this.grpTimeConfiguration.Size = new System.Drawing.Size(576, 86);
            this.grpTimeConfiguration.TabIndex = 1;
            this.grpTimeConfiguration.TabStop = false;
            this.grpTimeConfiguration.Text = "Time Configuration";
            // 
            // lblDawnHour
            // 
            this.lblDawnHour.AutoSize = true;
            this.lblDawnHour.Location = new System.Drawing.Point(12, 25);
            this.lblDawnHour.Name = "lblDawnHour";
            this.lblDawnHour.Size = new System.Drawing.Size(64, 13);
            this.lblDawnHour.TabIndex = 0;
            this.lblDawnHour.Text = "Dawn Hour:";
            // 
            // nudDawnHour
            // 
            this.nudDawnHour.Location = new System.Drawing.Point(132, 21);
            this.nudDawnHour.Maximum = new decimal(new int[] {
            23,
            0,
            0,
            0});
            this.nudDawnHour.Name = "nudDawnHour";
            this.nudDawnHour.Size = new System.Drawing.Size(72, 20);
            this.nudDawnHour.TabIndex = 0;
            this.nudDawnHour.Value = new decimal(new int[] {
            6,
            0,
            0,
            0});
            // 
            // lblDuskHour
            // 
            this.lblDuskHour.AutoSize = true;
            this.lblDuskHour.Location = new System.Drawing.Point(220, 25);
            this.lblDuskHour.Name = "lblDuskHour";
            this.lblDuskHour.Size = new System.Drawing.Size(61, 13);
            this.lblDuskHour.TabIndex = 1;
            this.lblDuskHour.Text = "Dusk Hour:";
            // 
            // nudDuskHour
            // 
            this.nudDuskHour.Location = new System.Drawing.Point(310, 21);
            this.nudDuskHour.Maximum = new decimal(new int[] {
            23,
            0,
            0,
            0});
            this.nudDuskHour.Name = "nudDuskHour";
            this.nudDuskHour.Size = new System.Drawing.Size(72, 20);
            this.nudDuskHour.TabIndex = 1;
            this.nudDuskHour.Value = new decimal(new int[] {
            18,
            0,
            0,
            0});
            // 
            // lblMinutesPerHour
            // 
            this.lblMinutesPerHour.AutoSize = true;
            this.lblMinutesPerHour.Location = new System.Drawing.Point(12, 55);
            this.lblMinutesPerHour.Name = "lblMinutesPerHour";
            this.lblMinutesPerHour.Size = new System.Drawing.Size(92, 13);
            this.lblMinutesPerHour.TabIndex = 2;
            this.lblMinutesPerHour.Text = "Minutes Per Hour:";
            // 
            // nudMinutesPerHour
            // 
            this.nudMinutesPerHour.Location = new System.Drawing.Point(132, 51);
            this.nudMinutesPerHour.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.nudMinutesPerHour.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudMinutesPerHour.Name = "nudMinutesPerHour";
            this.nudMinutesPerHour.Size = new System.Drawing.Size(72, 20);
            this.nudMinutesPerHour.TabIndex = 2;
            this.nudMinutesPerHour.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            // 
            // lblStartHour
            // 
            this.lblStartHour.AutoSize = true;
            this.lblStartHour.Location = new System.Drawing.Point(220, 55);
            this.lblStartHour.Name = "lblStartHour";
            this.lblStartHour.Size = new System.Drawing.Size(58, 13);
            this.lblStartHour.TabIndex = 3;
            this.lblStartHour.Text = "Start Hour:";
            // 
            // nudStartHour
            // 
            this.nudStartHour.Location = new System.Drawing.Point(310, 51);
            this.nudStartHour.Maximum = new decimal(new int[] {
            23,
            0,
            0,
            0});
            this.nudStartHour.Name = "nudStartHour";
            this.nudStartHour.Size = new System.Drawing.Size(72, 20);
            this.nudStartHour.TabIndex = 3;
            this.nudStartHour.Value = new decimal(new int[] {
            12,
            0,
            0,
            0});
            // 
            // grpDescription
            // 
            this.grpDescription.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpDescription.Controls.Add(this.rtbModuleDescription);
            this.grpDescription.Location = new System.Drawing.Point(8, 284);
            this.grpDescription.Name = "grpDescription";
            this.grpDescription.Padding = new System.Windows.Forms.Padding(8);
            this.grpDescription.Size = new System.Drawing.Size(576, 110);
            this.grpDescription.TabIndex = 2;
            this.grpDescription.TabStop = false;
            this.grpDescription.Text = "Module Description";
            // 
            // rtbModuleDescription
            // 
            this.rtbModuleDescription.DetectUrls = false;
            this.rtbModuleDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbModuleDescription.Location = new System.Drawing.Point(8, 21);
            this.rtbModuleDescription.Name = "rtbModuleDescription";
            this.rtbModuleDescription.Size = new System.Drawing.Size(560, 81);
            this.rtbModuleDescription.TabIndex = 0;
            this.rtbModuleDescription.Text = "";
            // 
            // tpgAreas
            // 
            this.tpgAreas.Controls.Add(this.lvwAreas);
            this.tpgAreas.Controls.Add(this.tlsAreas);
            this.tpgAreas.Location = new System.Drawing.Point(4, 22);
            this.tpgAreas.Name = "tpgAreas";
            this.tpgAreas.Padding = new System.Windows.Forms.Padding(3);
            this.tpgAreas.Size = new System.Drawing.Size(702, 353);
            this.tpgAreas.TabIndex = 1;
            this.tpgAreas.Text = "Areas";
            this.tpgAreas.UseVisualStyleBackColor = true;
            // 
            // lvwAreas
            // 
            this.lvwAreas.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colAreaName,
            this.colAreaResRef,
            this.colAreaARE,
            this.colAreaGIT,
            this.colAreaEntry,
            this.colAreaStatus});
            this.lvwAreas.ContextMenuStrip = this.cmsAreas;
            this.lvwAreas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwAreas.FullRowSelect = true;
            this.lvwAreas.GridLines = true;
            this.lvwAreas.HideSelection = false;
            this.lvwAreas.Location = new System.Drawing.Point(3, 28);
            this.lvwAreas.MultiSelect = false;
            this.lvwAreas.Name = "lvwAreas";
            this.lvwAreas.ShowItemToolTips = true;
            this.lvwAreas.Size = new System.Drawing.Size(696, 322);
            this.lvwAreas.TabIndex = 1;
            this.lvwAreas.UseCompatibleStateImageBehavior = false;
            this.lvwAreas.View = System.Windows.Forms.View.Details;
            // 
            // colAreaName
            // 
            this.colAreaName.Text = "Area Name";
            this.colAreaName.Width = 190;
            // 
            // colAreaResRef
            // 
            this.colAreaResRef.Text = "ResRef";
            this.colAreaResRef.Width = 140;
            // 
            // colAreaARE
            // 
            this.colAreaARE.Text = "ARE";
            this.colAreaARE.Width = 65;
            // 
            // colAreaGIT
            // 
            this.colAreaGIT.Text = "GIT";
            this.colAreaGIT.Width = 65;
            // 
            // colAreaEntry
            // 
            this.colAreaEntry.Text = "Entry Area";
            this.colAreaEntry.Width = 85;
            // 
            // colAreaStatus
            // 
            this.colAreaStatus.Text = "Status";
            this.colAreaStatus.Width = 130;
            // 
            // cmsAreas
            // 
            this.cmsAreas.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuAreaOpen,
            this.mnuAreaSetEntry,
            this.mnuAreaValidate,
            this.mnuAreaSeparator1,
            this.mnuAreaRemove,
            this.mnuAreaProperties});
            this.cmsAreas.Name = "cmsAreas";
            this.cmsAreas.Size = new System.Drawing.Size(165, 120);
            // 
            // mnuAreaOpen
            // 
            this.mnuAreaOpen.Name = "mnuAreaOpen";
            this.mnuAreaOpen.Size = new System.Drawing.Size(164, 22);
            this.mnuAreaOpen.Text = "Open Area Editor";
            // 
            // mnuAreaSetEntry
            // 
            this.mnuAreaSetEntry.Name = "mnuAreaSetEntry";
            this.mnuAreaSetEntry.Size = new System.Drawing.Size(164, 22);
            this.mnuAreaSetEntry.Text = "Set as Entry Area";
            // 
            // mnuAreaValidate
            // 
            this.mnuAreaValidate.Name = "mnuAreaValidate";
            this.mnuAreaValidate.Size = new System.Drawing.Size(164, 22);
            this.mnuAreaValidate.Text = "Validate Area";
            // 
            // mnuAreaSeparator1
            // 
            this.mnuAreaSeparator1.Name = "mnuAreaSeparator1";
            this.mnuAreaSeparator1.Size = new System.Drawing.Size(161, 6);
            // 
            // mnuAreaRemove
            // 
            this.mnuAreaRemove.Name = "mnuAreaRemove";
            this.mnuAreaRemove.Size = new System.Drawing.Size(164, 22);
            this.mnuAreaRemove.Text = "Remove Area";
            // 
            // mnuAreaProperties
            // 
            this.mnuAreaProperties.Name = "mnuAreaProperties";
            this.mnuAreaProperties.Size = new System.Drawing.Size(164, 22);
            this.mnuAreaProperties.Text = "Properties";
            // 
            // tlsAreas
            // 
            this.tlsAreas.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsAreas.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbCreateArea,
            this.tsbImportArea,
            this.tsbEditArea,
            this.tsbRemoveArea,
            this.tsbSetEntryArea,
            this.tsbValidateAreas});
            this.tlsAreas.Location = new System.Drawing.Point(3, 3);
            this.tlsAreas.Name = "tlsAreas";
            this.tlsAreas.Size = new System.Drawing.Size(696, 25);
            this.tlsAreas.TabIndex = 0;
            // 
            // tsbCreateArea
            // 
            this.tsbCreateArea.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbCreateArea.Name = "tsbCreateArea";
            this.tsbCreateArea.Size = new System.Drawing.Size(72, 22);
            this.tsbCreateArea.Text = "Create Area";
            // 
            // tsbImportArea
            // 
            this.tsbImportArea.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbImportArea.Name = "tsbImportArea";
            this.tsbImportArea.Size = new System.Drawing.Size(74, 22);
            this.tsbImportArea.Text = "Import Area";
            // 
            // tsbEditArea
            // 
            this.tsbEditArea.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbEditArea.Name = "tsbEditArea";
            this.tsbEditArea.Size = new System.Drawing.Size(58, 22);
            this.tsbEditArea.Text = "Edit Area";
            // 
            // tsbRemoveArea
            // 
            this.tsbRemoveArea.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRemoveArea.Name = "tsbRemoveArea";
            this.tsbRemoveArea.Size = new System.Drawing.Size(54, 22);
            this.tsbRemoveArea.Text = "Remove";
            // 
            // tsbSetEntryArea
            // 
            this.tsbSetEntryArea.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbSetEntryArea.Name = "tsbSetEntryArea";
            this.tsbSetEntryArea.Size = new System.Drawing.Size(84, 22);
            this.tsbSetEntryArea.Text = "Set Entry Area";
            // 
            // tsbValidateAreas
            // 
            this.tsbValidateAreas.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbValidateAreas.Name = "tsbValidateAreas";
            this.tsbValidateAreas.Size = new System.Drawing.Size(52, 22);
            this.tsbValidateAreas.Text = "Validate";
            // 
            // tpgEntryPoint
            // 
            this.tpgEntryPoint.AutoScroll = true;
            this.tpgEntryPoint.Controls.Add(this.grpEntryArea);
            this.tpgEntryPoint.Controls.Add(this.grpEntryPosition);
            this.tpgEntryPoint.Controls.Add(this.grpEntryOrientation);
            this.tpgEntryPoint.Controls.Add(this.grpEntryPreview);
            this.tpgEntryPoint.Location = new System.Drawing.Point(4, 22);
            this.tpgEntryPoint.Name = "tpgEntryPoint";
            this.tpgEntryPoint.Padding = new System.Windows.Forms.Padding(3);
            this.tpgEntryPoint.Size = new System.Drawing.Size(702, 353);
            this.tpgEntryPoint.TabIndex = 2;
            this.tpgEntryPoint.Text = "Entry Point";
            this.tpgEntryPoint.UseVisualStyleBackColor = true;
            // 
            // grpEntryArea
            // 
            this.grpEntryArea.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpEntryArea.Controls.Add(this.lblEntryArea);
            this.grpEntryArea.Controls.Add(this.cboEntryArea);
            this.grpEntryArea.Controls.Add(this.lblEntryWaypoint);
            this.grpEntryArea.Controls.Add(this.cboEntryWaypoint);
            this.grpEntryArea.Controls.Add(this.btnOpenEntryArea);
            this.grpEntryArea.Location = new System.Drawing.Point(8, 8);
            this.grpEntryArea.Name = "grpEntryArea";
            this.grpEntryArea.Size = new System.Drawing.Size(159, 88);
            this.grpEntryArea.TabIndex = 0;
            this.grpEntryArea.TabStop = false;
            this.grpEntryArea.Text = "Entry Area";
            // 
            // lblEntryArea
            // 
            this.lblEntryArea.AutoSize = true;
            this.lblEntryArea.Location = new System.Drawing.Point(12, 25);
            this.lblEntryArea.Name = "lblEntryArea";
            this.lblEntryArea.Size = new System.Drawing.Size(59, 13);
            this.lblEntryArea.TabIndex = 0;
            this.lblEntryArea.Text = "Entry Area:";
            // 
            // cboEntryArea
            // 
            this.cboEntryArea.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboEntryArea.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboEntryArea.FormattingEnabled = true;
            this.cboEntryArea.Location = new System.Drawing.Point(132, 21);
            this.cboEntryArea.Name = "cboEntryArea";
            this.cboEntryArea.Size = new System.Drawing.Size(0, 21);
            this.cboEntryArea.TabIndex = 0;
            // 
            // lblEntryWaypoint
            // 
            this.lblEntryWaypoint.AutoSize = true;
            this.lblEntryWaypoint.Location = new System.Drawing.Point(12, 55);
            this.lblEntryWaypoint.Name = "lblEntryWaypoint";
            this.lblEntryWaypoint.Size = new System.Drawing.Size(88, 13);
            this.lblEntryWaypoint.TabIndex = 1;
            this.lblEntryWaypoint.Text = "Select Waypoint:";
            // 
            // cboEntryWaypoint
            // 
            this.cboEntryWaypoint.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboEntryWaypoint.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboEntryWaypoint.FormattingEnabled = true;
            this.cboEntryWaypoint.Location = new System.Drawing.Point(132, 51);
            this.cboEntryWaypoint.Name = "cboEntryWaypoint";
            this.cboEntryWaypoint.Size = new System.Drawing.Size(15, 21);
            this.cboEntryWaypoint.TabIndex = 1;
            this.ttpModule.SetToolTip(this.cboEntryWaypoint, "Select a waypoint as a source for entry position coordinates.");
            // 
            // btnOpenEntryArea
            // 
            this.btnOpenEntryArea.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOpenEntryArea.Location = new System.Drawing.Point(43, 19);
            this.btnOpenEntryArea.Name = "btnOpenEntryArea";
            this.btnOpenEntryArea.Size = new System.Drawing.Size(104, 25);
            this.btnOpenEntryArea.TabIndex = 2;
            this.btnOpenEntryArea.Text = "Open Area";
            this.btnOpenEntryArea.UseVisualStyleBackColor = true;
            // 
            // grpEntryPosition
            // 
            this.grpEntryPosition.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpEntryPosition.Controls.Add(this.lblPositionX);
            this.grpEntryPosition.Controls.Add(this.nudPositionX);
            this.grpEntryPosition.Controls.Add(this.lblPositionY);
            this.grpEntryPosition.Controls.Add(this.nudPositionY);
            this.grpEntryPosition.Controls.Add(this.lblPositionZ);
            this.grpEntryPosition.Controls.Add(this.nudPositionZ);
            this.grpEntryPosition.Location = new System.Drawing.Point(8, 104);
            this.grpEntryPosition.Name = "grpEntryPosition";
            this.grpEntryPosition.Size = new System.Drawing.Size(159, 58);
            this.grpEntryPosition.TabIndex = 1;
            this.grpEntryPosition.TabStop = false;
            this.grpEntryPosition.Text = "Entry Position";
            // 
            // lblPositionX
            // 
            this.lblPositionX.AutoSize = true;
            this.lblPositionX.Location = new System.Drawing.Point(12, 26);
            this.lblPositionX.Name = "lblPositionX";
            this.lblPositionX.Size = new System.Drawing.Size(17, 13);
            this.lblPositionX.TabIndex = 0;
            this.lblPositionX.Text = "X:";
            // 
            // nudPositionX
            // 
            this.nudPositionX.DecimalPlaces = 4;
            this.nudPositionX.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.nudPositionX.Location = new System.Drawing.Point(32, 22);
            this.nudPositionX.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nudPositionX.Minimum = new decimal(new int[] {
            1000000,
            0,
            0,
            -2147483648});
            this.nudPositionX.Name = "nudPositionX";
            this.nudPositionX.Size = new System.Drawing.Size(100, 20);
            this.nudPositionX.TabIndex = 0;
            // 
            // lblPositionY
            // 
            this.lblPositionY.AutoSize = true;
            this.lblPositionY.Location = new System.Drawing.Point(146, 26);
            this.lblPositionY.Name = "lblPositionY";
            this.lblPositionY.Size = new System.Drawing.Size(17, 13);
            this.lblPositionY.TabIndex = 1;
            this.lblPositionY.Text = "Y:";
            // 
            // nudPositionY
            // 
            this.nudPositionY.DecimalPlaces = 4;
            this.nudPositionY.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.nudPositionY.Location = new System.Drawing.Point(166, 22);
            this.nudPositionY.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nudPositionY.Minimum = new decimal(new int[] {
            1000000,
            0,
            0,
            -2147483648});
            this.nudPositionY.Name = "nudPositionY";
            this.nudPositionY.Size = new System.Drawing.Size(100, 20);
            this.nudPositionY.TabIndex = 1;
            // 
            // lblPositionZ
            // 
            this.lblPositionZ.AutoSize = true;
            this.lblPositionZ.Location = new System.Drawing.Point(280, 26);
            this.lblPositionZ.Name = "lblPositionZ";
            this.lblPositionZ.Size = new System.Drawing.Size(17, 13);
            this.lblPositionZ.TabIndex = 2;
            this.lblPositionZ.Text = "Z:";
            // 
            // nudPositionZ
            // 
            this.nudPositionZ.DecimalPlaces = 4;
            this.nudPositionZ.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.nudPositionZ.Location = new System.Drawing.Point(300, 22);
            this.nudPositionZ.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nudPositionZ.Minimum = new decimal(new int[] {
            1000000,
            0,
            0,
            -2147483648});
            this.nudPositionZ.Name = "nudPositionZ";
            this.nudPositionZ.Size = new System.Drawing.Size(100, 20);
            this.nudPositionZ.TabIndex = 2;
            // 
            // grpEntryOrientation
            // 
            this.grpEntryOrientation.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpEntryOrientation.Controls.Add(this.lblDirectionX);
            this.grpEntryOrientation.Controls.Add(this.nudDirectionX);
            this.grpEntryOrientation.Controls.Add(this.lblDirectionY);
            this.grpEntryOrientation.Controls.Add(this.nudDirectionY);
            this.grpEntryOrientation.Controls.Add(this.lblBearing);
            this.grpEntryOrientation.Controls.Add(this.nudBearing);
            this.grpEntryOrientation.Location = new System.Drawing.Point(8, 170);
            this.grpEntryOrientation.Name = "grpEntryOrientation";
            this.grpEntryOrientation.Size = new System.Drawing.Size(159, 86);
            this.grpEntryOrientation.TabIndex = 2;
            this.grpEntryOrientation.TabStop = false;
            this.grpEntryOrientation.Text = "Entry Orientation";
            // 
            // lblDirectionX
            // 
            this.lblDirectionX.AutoSize = true;
            this.lblDirectionX.Location = new System.Drawing.Point(12, 25);
            this.lblDirectionX.Name = "lblDirectionX";
            this.lblDirectionX.Size = new System.Drawing.Size(62, 13);
            this.lblDirectionX.TabIndex = 0;
            this.lblDirectionX.Text = "Direction X:";
            // 
            // nudDirectionX
            // 
            this.nudDirectionX.DecimalPlaces = 6;
            this.nudDirectionX.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.nudDirectionX.Location = new System.Drawing.Point(92, 21);
            this.nudDirectionX.Maximum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudDirectionX.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            -2147483648});
            this.nudDirectionX.Name = "nudDirectionX";
            this.nudDirectionX.Size = new System.Drawing.Size(100, 20);
            this.nudDirectionX.TabIndex = 0;
            this.nudDirectionX.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblDirectionY
            // 
            this.lblDirectionY.AutoSize = true;
            this.lblDirectionY.Location = new System.Drawing.Point(210, 25);
            this.lblDirectionY.Name = "lblDirectionY";
            this.lblDirectionY.Size = new System.Drawing.Size(62, 13);
            this.lblDirectionY.TabIndex = 1;
            this.lblDirectionY.Text = "Direction Y:";
            // 
            // nudDirectionY
            // 
            this.nudDirectionY.DecimalPlaces = 6;
            this.nudDirectionY.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.nudDirectionY.Location = new System.Drawing.Point(290, 21);
            this.nudDirectionY.Maximum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudDirectionY.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            -2147483648});
            this.nudDirectionY.Name = "nudDirectionY";
            this.nudDirectionY.Size = new System.Drawing.Size(100, 20);
            this.nudDirectionY.TabIndex = 1;
            // 
            // lblBearing
            // 
            this.lblBearing.AutoSize = true;
            this.lblBearing.Location = new System.Drawing.Point(12, 55);
            this.lblBearing.Name = "lblBearing";
            this.lblBearing.Size = new System.Drawing.Size(73, 13);
            this.lblBearing.TabIndex = 2;
            this.lblBearing.Text = "Bearing (deg):";
            // 
            // nudBearing
            // 
            this.nudBearing.DecimalPlaces = 2;
            this.nudBearing.Location = new System.Drawing.Point(92, 51);
            this.nudBearing.Maximum = new decimal(new int[] {
            360,
            0,
            0,
            0});
            this.nudBearing.Name = "nudBearing";
            this.nudBearing.Size = new System.Drawing.Size(100, 20);
            this.nudBearing.TabIndex = 2;
            this.ttpModule.SetToolTip(this.nudBearing, "Editor representation of the entry orientation in degrees.");
            // 
            // grpEntryPreview
            // 
            this.grpEntryPreview.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpEntryPreview.Controls.Add(this.pnlEntryPreview);
            this.grpEntryPreview.Controls.Add(this.btnSelectEntryPosition);
            this.grpEntryPreview.Controls.Add(this.btnResetEntryPosition);
            this.grpEntryPreview.Location = new System.Drawing.Point(8, 264);
            this.grpEntryPreview.Name = "grpEntryPreview";
            this.grpEntryPreview.Size = new System.Drawing.Size(159, 190);
            this.grpEntryPreview.TabIndex = 3;
            this.grpEntryPreview.TabStop = false;
            this.grpEntryPreview.Text = "Entry Point Preview";
            // 
            // pnlEntryPreview
            // 
            this.pnlEntryPreview.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlEntryPreview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.pnlEntryPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlEntryPreview.Controls.Add(this.lblEntryPreview);
            this.pnlEntryPreview.Location = new System.Drawing.Point(12, 20);
            this.pnlEntryPreview.Name = "pnlEntryPreview";
            this.pnlEntryPreview.Size = new System.Drawing.Size(135, 126);
            this.pnlEntryPreview.TabIndex = 0;
            // 
            // lblEntryPreview
            // 
            this.lblEntryPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEntryPreview.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblEntryPreview.Location = new System.Drawing.Point(0, 0);
            this.lblEntryPreview.Name = "lblEntryPreview";
            this.lblEntryPreview.Size = new System.Drawing.Size(133, 124);
            this.lblEntryPreview.TabIndex = 0;
            this.lblEntryPreview.Text = "No area preview available.";
            this.lblEntryPreview.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnSelectEntryPosition
            // 
            this.btnSelectEntryPosition.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSelectEntryPosition.Location = new System.Drawing.Point(12, 154);
            this.btnSelectEntryPosition.Name = "btnSelectEntryPosition";
            this.btnSelectEntryPosition.Size = new System.Drawing.Size(160, 26);
            this.btnSelectEntryPosition.TabIndex = 1;
            this.btnSelectEntryPosition.Text = "Select Entry Position";
            this.btnSelectEntryPosition.UseVisualStyleBackColor = true;
            // 
            // btnResetEntryPosition
            // 
            this.btnResetEntryPosition.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnResetEntryPosition.Location = new System.Drawing.Point(180, 154);
            this.btnResetEntryPosition.Name = "btnResetEntryPosition";
            this.btnResetEntryPosition.Size = new System.Drawing.Size(130, 26);
            this.btnResetEntryPosition.TabIndex = 2;
            this.btnResetEntryPosition.Text = "Reset Position";
            this.btnResetEntryPosition.UseVisualStyleBackColor = true;
            // 
            // tpgEvents
            // 
            this.tpgEvents.Controls.Add(this.dgvEvents);
            this.tpgEvents.Controls.Add(this.rtbEventDescription);
            this.tpgEvents.Controls.Add(this.tlsEvents);
            this.tpgEvents.Location = new System.Drawing.Point(4, 22);
            this.tpgEvents.Name = "tpgEvents";
            this.tpgEvents.Padding = new System.Windows.Forms.Padding(3);
            this.tpgEvents.Size = new System.Drawing.Size(702, 353);
            this.tpgEvents.TabIndex = 3;
            this.tpgEvents.Text = "Events";
            this.tpgEvents.UseVisualStyleBackColor = true;
            // 
            // dgvEvents
            // 
            this.dgvEvents.AllowUserToAddRows = false;
            this.dgvEvents.AllowUserToDeleteRows = false;
            this.dgvEvents.AllowUserToOrderColumns = true;
            this.dgvEvents.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEvents.BackgroundColor = System.Drawing.Color.White;
            this.dgvEvents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEvents.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colEventName,
            this.colEventField,
            this.colEventScript,
            this.colEventStatus});
            this.dgvEvents.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvEvents.Location = new System.Drawing.Point(3, 28);
            this.dgvEvents.MultiSelect = false;
            this.dgvEvents.Name = "dgvEvents";
            this.dgvEvents.RowHeadersVisible = false;
            this.dgvEvents.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEvents.Size = new System.Drawing.Size(696, 256);
            this.dgvEvents.TabIndex = 1;
            // 
            // colEventName
            // 
            this.colEventName.FillWeight = 30F;
            this.colEventName.HeaderText = "Module Event";
            this.colEventName.Name = "colEventName";
            this.colEventName.ReadOnly = true;
            this.colEventName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colEventField
            // 
            this.colEventField.FillWeight = 25F;
            this.colEventField.HeaderText = "GFF Field";
            this.colEventField.Name = "colEventField";
            this.colEventField.ReadOnly = true;
            this.colEventField.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colEventScript
            // 
            this.colEventScript.FillWeight = 30F;
            this.colEventScript.HeaderText = "Script ResRef";
            this.colEventScript.MaxInputLength = 16;
            this.colEventScript.Name = "colEventScript";
            this.colEventScript.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colEventStatus
            // 
            this.colEventStatus.FillWeight = 15F;
            this.colEventStatus.HeaderText = "Status";
            this.colEventStatus.Name = "colEventStatus";
            this.colEventStatus.ReadOnly = true;
            this.colEventStatus.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // rtbEventDescription
            // 
            this.rtbEventDescription.BackColor = System.Drawing.Color.White;
            this.rtbEventDescription.DetectUrls = false;
            this.rtbEventDescription.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.rtbEventDescription.Location = new System.Drawing.Point(3, 284);
            this.rtbEventDescription.Name = "rtbEventDescription";
            this.rtbEventDescription.ReadOnly = true;
            this.rtbEventDescription.Size = new System.Drawing.Size(696, 66);
            this.rtbEventDescription.TabIndex = 2;
            this.rtbEventDescription.Text = "Select a module event to view its description.";
            // 
            // tlsEvents
            // 
            this.tlsEvents.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsEvents.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbAssignEventScript,
            this.tsbCreateEventScript,
            this.tsbEditEventScript,
            this.tsbClearEventScript,
            this.tsbValidateEvents});
            this.tlsEvents.Location = new System.Drawing.Point(3, 3);
            this.tlsEvents.Name = "tlsEvents";
            this.tlsEvents.Size = new System.Drawing.Size(696, 25);
            this.tlsEvents.TabIndex = 0;
            // 
            // tsbAssignEventScript
            // 
            this.tsbAssignEventScript.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbAssignEventScript.Name = "tsbAssignEventScript";
            this.tsbAssignEventScript.Size = new System.Drawing.Size(79, 22);
            this.tsbAssignEventScript.Text = "Assign Script";
            // 
            // tsbCreateEventScript
            // 
            this.tsbCreateEventScript.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbCreateEventScript.Name = "tsbCreateEventScript";
            this.tsbCreateEventScript.Size = new System.Drawing.Size(78, 22);
            this.tsbCreateEventScript.Text = "Create Script";
            // 
            // tsbEditEventScript
            // 
            this.tsbEditEventScript.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbEditEventScript.Name = "tsbEditEventScript";
            this.tsbEditEventScript.Size = new System.Drawing.Size(64, 22);
            this.tsbEditEventScript.Text = "Edit Script";
            // 
            // tsbClearEventScript
            // 
            this.tsbClearEventScript.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbClearEventScript.Name = "tsbClearEventScript";
            this.tsbClearEventScript.Size = new System.Drawing.Size(71, 22);
            this.tsbClearEventScript.Text = "Clear Script";
            // 
            // tsbValidateEvents
            // 
            this.tsbValidateEvents.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbValidateEvents.Name = "tsbValidateEvents";
            this.tsbValidateEvents.Size = new System.Drawing.Size(52, 22);
            this.tsbValidateEvents.Text = "Validate";
            // 
            // tpgResources
            // 
            this.tpgResources.Controls.Add(this.lvwResources);
            this.tpgResources.Controls.Add(this.tlsResources);
            this.tpgResources.Controls.Add(this.pnlResourceFilter);
            this.tpgResources.Location = new System.Drawing.Point(4, 22);
            this.tpgResources.Name = "tpgResources";
            this.tpgResources.Padding = new System.Windows.Forms.Padding(3);
            this.tpgResources.Size = new System.Drawing.Size(702, 353);
            this.tpgResources.TabIndex = 4;
            this.tpgResources.Text = "Resources";
            this.tpgResources.UseVisualStyleBackColor = true;
            // 
            // lvwResources
            // 
            this.lvwResources.AllowColumnReorder = true;
            this.lvwResources.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colResourceName,
            this.colResourceType,
            this.colResourceSize,
            this.colResourceSource,
            this.colResourceStatus});
            this.lvwResources.ContextMenuStrip = this.cmsResources;
            this.lvwResources.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwResources.FullRowSelect = true;
            this.lvwResources.GridLines = true;
            this.lvwResources.HideSelection = false;
            this.lvwResources.Location = new System.Drawing.Point(3, 60);
            this.lvwResources.Name = "lvwResources";
            this.lvwResources.ShowItemToolTips = true;
            this.lvwResources.Size = new System.Drawing.Size(696, 290);
            this.lvwResources.TabIndex = 2;
            this.lvwResources.UseCompatibleStateImageBehavior = false;
            this.lvwResources.View = System.Windows.Forms.View.Details;
            // 
            // colResourceName
            // 
            this.colResourceName.Text = "Resource Name";
            this.colResourceName.Width = 200;
            // 
            // colResourceType
            // 
            this.colResourceType.Text = "Type";
            this.colResourceType.Width = 65;
            // 
            // colResourceSize
            // 
            this.colResourceSize.Text = "Size";
            this.colResourceSize.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.colResourceSize.Width = 85;
            // 
            // colResourceSource
            // 
            this.colResourceSource.Text = "Source";
            this.colResourceSource.Width = 200;
            // 
            // colResourceStatus
            // 
            this.colResourceStatus.Text = "Status";
            this.colResourceStatus.Width = 120;
            // 
            // cmsResources
            // 
            this.cmsResources.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuResourceOpen,
            this.mnuResourceOpenReadOnly,
            this.mnuResourceSeparator1,
            this.mnuResourceReplace,
            this.mnuResourceExtract,
            this.mnuResourceRemove,
            this.mnuResourceSeparator2,
            this.mnuResourceCopyName,
            this.mnuResourceProperties});
            this.cmsResources.Name = "cmsResources";
            this.cmsResources.Size = new System.Drawing.Size(193, 170);
            // 
            // mnuResourceOpen
            // 
            this.mnuResourceOpen.Name = "mnuResourceOpen";
            this.mnuResourceOpen.Size = new System.Drawing.Size(192, 22);
            this.mnuResourceOpen.Text = "Open Resource";
            // 
            // mnuResourceOpenReadOnly
            // 
            this.mnuResourceOpenReadOnly.Name = "mnuResourceOpenReadOnly";
            this.mnuResourceOpenReadOnly.Size = new System.Drawing.Size(192, 22);
            this.mnuResourceOpenReadOnly.Text = "Open Read-Only";
            // 
            // mnuResourceSeparator1
            // 
            this.mnuResourceSeparator1.Name = "mnuResourceSeparator1";
            this.mnuResourceSeparator1.Size = new System.Drawing.Size(189, 6);
            // 
            // mnuResourceReplace
            // 
            this.mnuResourceReplace.Name = "mnuResourceReplace";
            this.mnuResourceReplace.Size = new System.Drawing.Size(192, 22);
            this.mnuResourceReplace.Text = "Replace Resource";
            // 
            // mnuResourceExtract
            // 
            this.mnuResourceExtract.Name = "mnuResourceExtract";
            this.mnuResourceExtract.Size = new System.Drawing.Size(192, 22);
            this.mnuResourceExtract.Text = "Extract Resource";
            // 
            // mnuResourceRemove
            // 
            this.mnuResourceRemove.Name = "mnuResourceRemove";
            this.mnuResourceRemove.Size = new System.Drawing.Size(192, 22);
            this.mnuResourceRemove.Text = "Remove From Module";
            // 
            // mnuResourceSeparator2
            // 
            this.mnuResourceSeparator2.Name = "mnuResourceSeparator2";
            this.mnuResourceSeparator2.Size = new System.Drawing.Size(189, 6);
            // 
            // mnuResourceCopyName
            // 
            this.mnuResourceCopyName.Name = "mnuResourceCopyName";
            this.mnuResourceCopyName.Size = new System.Drawing.Size(192, 22);
            this.mnuResourceCopyName.Text = "Copy Resource Name";
            // 
            // mnuResourceProperties
            // 
            this.mnuResourceProperties.Name = "mnuResourceProperties";
            this.mnuResourceProperties.Size = new System.Drawing.Size(192, 22);
            this.mnuResourceProperties.Text = "Properties";
            // 
            // tlsResources
            // 
            this.tlsResources.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsResources.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbImportResource,
            this.tsbOpenResource,
            this.tsbReplaceResource,
            this.tsbExtractResource,
            this.tsbDeleteResource});
            this.tlsResources.Location = new System.Drawing.Point(3, 35);
            this.tlsResources.Name = "tlsResources";
            this.tlsResources.Size = new System.Drawing.Size(696, 25);
            this.tlsResources.TabIndex = 1;
            // 
            // tsbImportResource
            // 
            this.tsbImportResource.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbImportResource.Name = "tsbImportResource";
            this.tsbImportResource.Size = new System.Drawing.Size(47, 22);
            this.tsbImportResource.Text = "Import";
            // 
            // tsbOpenResource
            // 
            this.tsbOpenResource.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbOpenResource.Name = "tsbOpenResource";
            this.tsbOpenResource.Size = new System.Drawing.Size(40, 22);
            this.tsbOpenResource.Text = "Open";
            // 
            // tsbReplaceResource
            // 
            this.tsbReplaceResource.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbReplaceResource.Name = "tsbReplaceResource";
            this.tsbReplaceResource.Size = new System.Drawing.Size(52, 22);
            this.tsbReplaceResource.Text = "Replace";
            // 
            // tsbExtractResource
            // 
            this.tsbExtractResource.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbExtractResource.Name = "tsbExtractResource";
            this.tsbExtractResource.Size = new System.Drawing.Size(47, 22);
            this.tsbExtractResource.Text = "Extract";
            // 
            // tsbDeleteResource
            // 
            this.tsbDeleteResource.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbDeleteResource.Name = "tsbDeleteResource";
            this.tsbDeleteResource.Size = new System.Drawing.Size(54, 22);
            this.tsbDeleteResource.Text = "Remove";
            // 
            // pnlResourceFilter
            // 
            this.pnlResourceFilter.Controls.Add(this.lblResourceFilter);
            this.pnlResourceFilter.Controls.Add(this.txtResourceFilter);
            this.pnlResourceFilter.Controls.Add(this.cboResourceType);
            this.pnlResourceFilter.Controls.Add(this.btnClearResourceFilter);
            this.pnlResourceFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlResourceFilter.Location = new System.Drawing.Point(3, 3);
            this.pnlResourceFilter.Name = "pnlResourceFilter";
            this.pnlResourceFilter.Size = new System.Drawing.Size(696, 32);
            this.pnlResourceFilter.TabIndex = 0;
            // 
            // lblResourceFilter
            // 
            this.lblResourceFilter.AutoSize = true;
            this.lblResourceFilter.Location = new System.Drawing.Point(5, 10);
            this.lblResourceFilter.Name = "lblResourceFilter";
            this.lblResourceFilter.Size = new System.Drawing.Size(32, 13);
            this.lblResourceFilter.TabIndex = 0;
            this.lblResourceFilter.Text = "Filter:";
            // 
            // txtResourceFilter
            // 
            this.txtResourceFilter.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtResourceFilter.Location = new System.Drawing.Point(44, 6);
            this.txtResourceFilter.Name = "txtResourceFilter";
            this.txtResourceFilter.Size = new System.Drawing.Size(510, 20);
            this.txtResourceFilter.TabIndex = 0;
            // 
            // cboResourceType
            // 
            this.cboResourceType.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cboResourceType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboResourceType.FormattingEnabled = true;
            this.cboResourceType.Items.AddRange(new object[] {
            "All Resource Types",
            "ARE",
            "GIT",
            "IFO",
            "DLG",
            "NSS",
            "NCS",
            "UTC",
            "UTI",
            "UTP",
            "UTD",
            "UTM",
            "UTT",
            "UTW",
            "UTE",
            "UTS",
            "PTH",
            "LYT",
            "VIS",
            "WOK",
            "MDL",
            "MDX",
            "TPC",
            "TGA",
            "Other Resources"});
            this.cboResourceType.Location = new System.Drawing.Point(426, 5);
            this.cboResourceType.Name = "cboResourceType";
            this.cboResourceType.Size = new System.Drawing.Size(184, 21);
            this.cboResourceType.TabIndex = 1;
            // 
            // btnClearResourceFilter
            // 
            this.btnClearResourceFilter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClearResourceFilter.Location = new System.Drawing.Point(616, 4);
            this.btnClearResourceFilter.Name = "btnClearResourceFilter";
            this.btnClearResourceFilter.Size = new System.Drawing.Size(76, 24);
            this.btnClearResourceFilter.TabIndex = 2;
            this.btnClearResourceFilter.Text = "Clear";
            this.btnClearResourceFilter.UseVisualStyleBackColor = true;
            // 
            // tpgBuild
            // 
            this.tpgBuild.AutoScroll = true;
            this.tpgBuild.Controls.Add(this.grpBuildConfiguration);
            this.tpgBuild.Controls.Add(this.grpBuildOptions);
            this.tpgBuild.Controls.Add(this.btnBuildModule);
            this.tpgBuild.Controls.Add(this.btnCleanBuild);
            this.tpgBuild.Controls.Add(this.btnOpenBuildDirectory);
            this.tpgBuild.Location = new System.Drawing.Point(4, 22);
            this.tpgBuild.Name = "tpgBuild";
            this.tpgBuild.Padding = new System.Windows.Forms.Padding(3);
            this.tpgBuild.Size = new System.Drawing.Size(702, 353);
            this.tpgBuild.TabIndex = 5;
            this.tpgBuild.Text = "Build";
            this.tpgBuild.UseVisualStyleBackColor = true;
            // 
            // grpBuildConfiguration
            // 
            this.grpBuildConfiguration.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpBuildConfiguration.Controls.Add(this.lblBuildConfiguration);
            this.grpBuildConfiguration.Controls.Add(this.cboBuildConfiguration);
            this.grpBuildConfiguration.Controls.Add(this.lblOutputFormat);
            this.grpBuildConfiguration.Controls.Add(this.cboOutputFormat);
            this.grpBuildConfiguration.Controls.Add(this.lblOutputDirectory);
            this.grpBuildConfiguration.Controls.Add(this.txtOutputDirectory);
            this.grpBuildConfiguration.Controls.Add(this.btnBrowseOutputDirectory);
            this.grpBuildConfiguration.Controls.Add(this.lblOutputName);
            this.grpBuildConfiguration.Controls.Add(this.txtOutputName);
            this.grpBuildConfiguration.Location = new System.Drawing.Point(8, 8);
            this.grpBuildConfiguration.Name = "grpBuildConfiguration";
            this.grpBuildConfiguration.Size = new System.Drawing.Size(669, 142);
            this.grpBuildConfiguration.TabIndex = 0;
            this.grpBuildConfiguration.TabStop = false;
            this.grpBuildConfiguration.Text = "Build Configuration";
            // 
            // lblBuildConfiguration
            // 
            this.lblBuildConfiguration.AutoSize = true;
            this.lblBuildConfiguration.Location = new System.Drawing.Point(12, 25);
            this.lblBuildConfiguration.Name = "lblBuildConfiguration";
            this.lblBuildConfiguration.Size = new System.Drawing.Size(72, 13);
            this.lblBuildConfiguration.TabIndex = 0;
            this.lblBuildConfiguration.Text = "Configuration:";
            // 
            // cboBuildConfiguration
            // 
            this.cboBuildConfiguration.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboBuildConfiguration.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBuildConfiguration.FormattingEnabled = true;
            this.cboBuildConfiguration.Items.AddRange(new object[] {
            "Development",
            "Release",
            "Custom"});
            this.cboBuildConfiguration.Location = new System.Drawing.Point(132, 21);
            this.cboBuildConfiguration.Name = "cboBuildConfiguration";
            this.cboBuildConfiguration.Size = new System.Drawing.Size(525, 21);
            this.cboBuildConfiguration.TabIndex = 0;
            // 
            // lblOutputFormat
            // 
            this.lblOutputFormat.AutoSize = true;
            this.lblOutputFormat.Location = new System.Drawing.Point(12, 53);
            this.lblOutputFormat.Name = "lblOutputFormat";
            this.lblOutputFormat.Size = new System.Drawing.Size(77, 13);
            this.lblOutputFormat.TabIndex = 1;
            this.lblOutputFormat.Text = "Output Format:";
            // 
            // cboOutputFormat
            // 
            this.cboOutputFormat.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboOutputFormat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboOutputFormat.FormattingEnabled = true;
            this.cboOutputFormat.Items.AddRange(new object[] {
            "MOD Module Archive (*.mod)",
            "RIM Resource Archive (*.rim)",
            "Extracted Resource Directory"});
            this.cboOutputFormat.Location = new System.Drawing.Point(132, 49);
            this.cboOutputFormat.Name = "cboOutputFormat";
            this.cboOutputFormat.Size = new System.Drawing.Size(525, 21);
            this.cboOutputFormat.TabIndex = 1;
            // 
            // lblOutputDirectory
            // 
            this.lblOutputDirectory.AutoSize = true;
            this.lblOutputDirectory.Location = new System.Drawing.Point(12, 81);
            this.lblOutputDirectory.Name = "lblOutputDirectory";
            this.lblOutputDirectory.Size = new System.Drawing.Size(87, 13);
            this.lblOutputDirectory.TabIndex = 2;
            this.lblOutputDirectory.Text = "Output Directory:";
            // 
            // txtOutputDirectory
            // 
            this.txtOutputDirectory.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtOutputDirectory.Location = new System.Drawing.Point(132, 77);
            this.txtOutputDirectory.Name = "txtOutputDirectory";
            this.txtOutputDirectory.Size = new System.Drawing.Size(413, 20);
            this.txtOutputDirectory.TabIndex = 2;
            // 
            // btnBrowseOutputDirectory
            // 
            this.btnBrowseOutputDirectory.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBrowseOutputDirectory.Location = new System.Drawing.Point(553, 75);
            this.btnBrowseOutputDirectory.Name = "btnBrowseOutputDirectory";
            this.btnBrowseOutputDirectory.Size = new System.Drawing.Size(104, 24);
            this.btnBrowseOutputDirectory.TabIndex = 3;
            this.btnBrowseOutputDirectory.Text = "Browse...";
            this.btnBrowseOutputDirectory.UseVisualStyleBackColor = true;
            // 
            // lblOutputName
            // 
            this.lblOutputName.AutoSize = true;
            this.lblOutputName.Location = new System.Drawing.Point(12, 109);
            this.lblOutputName.Name = "lblOutputName";
            this.lblOutputName.Size = new System.Drawing.Size(73, 13);
            this.lblOutputName.TabIndex = 4;
            this.lblOutputName.Text = "Output Name:";
            // 
            // txtOutputName
            // 
            this.txtOutputName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtOutputName.Location = new System.Drawing.Point(132, 105);
            this.txtOutputName.Name = "txtOutputName";
            this.txtOutputName.Size = new System.Drawing.Size(525, 20);
            this.txtOutputName.TabIndex = 4;
            // 
            // grpBuildOptions
            // 
            this.grpBuildOptions.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpBuildOptions.Controls.Add(this.chkValidateBeforeBuild);
            this.grpBuildOptions.Controls.Add(this.chkCompileScripts);
            this.grpBuildOptions.Controls.Add(this.chkIncludeDependencies);
            this.grpBuildOptions.Controls.Add(this.chkBackupExistingModule);
            this.grpBuildOptions.Controls.Add(this.chkGenerateManifest);
            this.grpBuildOptions.Controls.Add(this.chkGenerateBuildReport);
            this.grpBuildOptions.Controls.Add(this.chkIncludeSourceScripts);
            this.grpBuildOptions.Controls.Add(this.chkOverwriteOutput);
            this.grpBuildOptions.Location = new System.Drawing.Point(8, 158);
            this.grpBuildOptions.Name = "grpBuildOptions";
            this.grpBuildOptions.Size = new System.Drawing.Size(669, 212);
            this.grpBuildOptions.TabIndex = 1;
            this.grpBuildOptions.TabStop = false;
            this.grpBuildOptions.Text = "Build Options";
            // 
            // chkValidateBeforeBuild
            // 
            this.chkValidateBeforeBuild.AutoSize = true;
            this.chkValidateBeforeBuild.Checked = true;
            this.chkValidateBeforeBuild.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkValidateBeforeBuild.Location = new System.Drawing.Point(15, 22);
            this.chkValidateBeforeBuild.Name = "chkValidateBeforeBuild";
            this.chkValidateBeforeBuild.Size = new System.Drawing.Size(173, 17);
            this.chkValidateBeforeBuild.TabIndex = 0;
            this.chkValidateBeforeBuild.Text = "Validate module before building";
            this.chkValidateBeforeBuild.UseVisualStyleBackColor = true;
            // 
            // chkCompileScripts
            // 
            this.chkCompileScripts.AutoSize = true;
            this.chkCompileScripts.Checked = true;
            this.chkCompileScripts.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkCompileScripts.Location = new System.Drawing.Point(15, 45);
            this.chkCompileScripts.Name = "chkCompileScripts";
            this.chkCompileScripts.Size = new System.Drawing.Size(131, 17);
            this.chkCompileScripts.TabIndex = 1;
            this.chkCompileScripts.Text = "Compile source scripts";
            this.chkCompileScripts.UseVisualStyleBackColor = true;
            // 
            // chkIncludeDependencies
            // 
            this.chkIncludeDependencies.AutoSize = true;
            this.chkIncludeDependencies.Checked = true;
            this.chkIncludeDependencies.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkIncludeDependencies.Location = new System.Drawing.Point(15, 68);
            this.chkIncludeDependencies.Name = "chkIncludeDependencies";
            this.chkIncludeDependencies.Size = new System.Drawing.Size(207, 17);
            this.chkIncludeDependencies.TabIndex = 2;
            this.chkIncludeDependencies.Text = "Include required project dependencies";
            this.ttpModule.SetToolTip(this.chkIncludeDependencies, "Include required project-owned resources in the build.");
            this.chkIncludeDependencies.UseVisualStyleBackColor = true;
            // 
            // chkBackupExistingModule
            // 
            this.chkBackupExistingModule.AutoSize = true;
            this.chkBackupExistingModule.Checked = true;
            this.chkBackupExistingModule.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkBackupExistingModule.Location = new System.Drawing.Point(15, 91);
            this.chkBackupExistingModule.Name = "chkBackupExistingModule";
            this.chkBackupExistingModule.Size = new System.Drawing.Size(174, 17);
            this.chkBackupExistingModule.TabIndex = 3;
            this.chkBackupExistingModule.Text = "Back up existing output module";
            this.ttpModule.SetToolTip(this.chkBackupExistingModule, "Preserve a backup before replacing an existing output module.");
            this.chkBackupExistingModule.UseVisualStyleBackColor = true;
            // 
            // chkGenerateManifest
            // 
            this.chkGenerateManifest.AutoSize = true;
            this.chkGenerateManifest.Checked = true;
            this.chkGenerateManifest.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkGenerateManifest.Location = new System.Drawing.Point(15, 114);
            this.chkGenerateManifest.Name = "chkGenerateManifest";
            this.chkGenerateManifest.Size = new System.Drawing.Size(156, 17);
            this.chkGenerateManifest.TabIndex = 4;
            this.chkGenerateManifest.Text = "Generate resource manifest";
            this.chkGenerateManifest.UseVisualStyleBackColor = true;
            // 
            // chkGenerateBuildReport
            // 
            this.chkGenerateBuildReport.AutoSize = true;
            this.chkGenerateBuildReport.Checked = true;
            this.chkGenerateBuildReport.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkGenerateBuildReport.Location = new System.Drawing.Point(15, 137);
            this.chkGenerateBuildReport.Name = "chkGenerateBuildReport";
            this.chkGenerateBuildReport.Size = new System.Drawing.Size(125, 17);
            this.chkGenerateBuildReport.TabIndex = 5;
            this.chkGenerateBuildReport.Text = "Generate build report";
            this.chkGenerateBuildReport.UseVisualStyleBackColor = true;
            // 
            // chkIncludeSourceScripts
            // 
            this.chkIncludeSourceScripts.AutoSize = true;
            this.chkIncludeSourceScripts.Location = new System.Drawing.Point(15, 160);
            this.chkIncludeSourceScripts.Name = "chkIncludeSourceScripts";
            this.chkIncludeSourceScripts.Size = new System.Drawing.Size(198, 17);
            this.chkIncludeSourceScripts.TabIndex = 6;
            this.chkIncludeSourceScripts.Text = "Include NSS source scripts in output";
            this.ttpModule.SetToolTip(this.chkIncludeSourceScripts, "Include uncompiled NWScript source resources in the output.");
            this.chkIncludeSourceScripts.UseVisualStyleBackColor = true;
            // 
            // chkOverwriteOutput
            // 
            this.chkOverwriteOutput.AutoSize = true;
            this.chkOverwriteOutput.Location = new System.Drawing.Point(15, 183);
            this.chkOverwriteOutput.Name = "chkOverwriteOutput";
            this.chkOverwriteOutput.Size = new System.Drawing.Size(195, 17);
            this.chkOverwriteOutput.TabIndex = 7;
            this.chkOverwriteOutput.Text = "Allow replacement of existing output";
            this.chkOverwriteOutput.UseVisualStyleBackColor = true;
            // 
            // btnBuildModule
            // 
            this.btnBuildModule.Location = new System.Drawing.Point(8, 380);
            this.btnBuildModule.Name = "btnBuildModule";
            this.btnBuildModule.Size = new System.Drawing.Size(120, 28);
            this.btnBuildModule.TabIndex = 2;
            this.btnBuildModule.Text = "Build Module";
            this.btnBuildModule.UseVisualStyleBackColor = true;
            // 
            // btnCleanBuild
            // 
            this.btnCleanBuild.Location = new System.Drawing.Point(136, 380);
            this.btnCleanBuild.Name = "btnCleanBuild";
            this.btnCleanBuild.Size = new System.Drawing.Size(100, 28);
            this.btnCleanBuild.TabIndex = 3;
            this.btnCleanBuild.Text = "Clean Build";
            this.ttpModule.SetToolTip(this.btnCleanBuild, "Remove generated files belonging to the module build.");
            this.btnCleanBuild.UseVisualStyleBackColor = true;
            // 
            // btnOpenBuildDirectory
            // 
            this.btnOpenBuildDirectory.Location = new System.Drawing.Point(244, 380);
            this.btnOpenBuildDirectory.Name = "btnOpenBuildDirectory";
            this.btnOpenBuildDirectory.Size = new System.Drawing.Size(160, 28);
            this.btnOpenBuildDirectory.TabIndex = 4;
            this.btnOpenBuildDirectory.Text = "Open Build Directory";
            this.btnOpenBuildDirectory.UseVisualStyleBackColor = true;
            // 
            // tabProperties
            // 
            this.tabProperties.Controls.Add(this.tpgSelectedProperties);
            this.tabProperties.Controls.Add(this.tpgModuleSummary);
            this.tabProperties.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabProperties.Location = new System.Drawing.Point(0, 24);
            this.tabProperties.Name = "tabProperties";
            this.tabProperties.SelectedIndex = 0;
            this.tabProperties.Size = new System.Drawing.Size(255, 355);
            this.tabProperties.TabIndex = 0;
            // 
            // tpgSelectedProperties
            // 
            this.tpgSelectedProperties.Controls.Add(this.prgSelectedResource);
            this.tpgSelectedProperties.Location = new System.Drawing.Point(4, 22);
            this.tpgSelectedProperties.Name = "tpgSelectedProperties";
            this.tpgSelectedProperties.Size = new System.Drawing.Size(247, 329);
            this.tpgSelectedProperties.TabIndex = 0;
            this.tpgSelectedProperties.Text = "Selection";
            this.tpgSelectedProperties.UseVisualStyleBackColor = true;
            // 
            // prgSelectedResource
            // 
            this.prgSelectedResource.Dock = System.Windows.Forms.DockStyle.Fill;
            this.prgSelectedResource.Location = new System.Drawing.Point(0, 0);
            this.prgSelectedResource.Name = "prgSelectedResource";
            this.prgSelectedResource.PropertySort = System.Windows.Forms.PropertySort.Categorized;
            this.prgSelectedResource.Size = new System.Drawing.Size(247, 329);
            this.prgSelectedResource.TabIndex = 0;
            // 
            // tpgModuleSummary
            // 
            this.tpgModuleSummary.Controls.Add(this.lvwModuleSummary);
            this.tpgModuleSummary.Location = new System.Drawing.Point(4, 22);
            this.tpgModuleSummary.Name = "tpgModuleSummary";
            this.tpgModuleSummary.Size = new System.Drawing.Size(286, 329);
            this.tpgModuleSummary.TabIndex = 1;
            this.tpgModuleSummary.Text = "Module Summary";
            this.tpgModuleSummary.UseVisualStyleBackColor = true;
            // 
            // lvwModuleSummary
            // 
            this.lvwModuleSummary.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colSummaryProperty,
            this.colSummaryValue});
            this.lvwModuleSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwModuleSummary.FullRowSelect = true;
            this.lvwModuleSummary.GridLines = true;
            this.lvwModuleSummary.HideSelection = false;
            this.lvwModuleSummary.Location = new System.Drawing.Point(0, 0);
            this.lvwModuleSummary.MultiSelect = false;
            this.lvwModuleSummary.Name = "lvwModuleSummary";
            this.lvwModuleSummary.Size = new System.Drawing.Size(286, 329);
            this.lvwModuleSummary.TabIndex = 0;
            this.lvwModuleSummary.UseCompatibleStateImageBehavior = false;
            this.lvwModuleSummary.View = System.Windows.Forms.View.Details;
            // 
            // colSummaryProperty
            // 
            this.colSummaryProperty.Text = "Property";
            this.colSummaryProperty.Width = 150;
            // 
            // colSummaryValue
            // 
            this.colSummaryValue.Text = "Value";
            this.colSummaryValue.Width = 130;
            // 
            // lblProperties
            // 
            this.lblProperties.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblProperties.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblProperties.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblProperties.Location = new System.Drawing.Point(0, 0);
            this.lblProperties.Name = "lblProperties";
            this.lblProperties.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lblProperties.Size = new System.Drawing.Size(255, 24);
            this.lblProperties.TabIndex = 1;
            this.lblProperties.Text = "Properties";
            this.lblProperties.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tabDiagnostics
            // 
            this.tabDiagnostics.Controls.Add(this.tpgOutput);
            this.tabDiagnostics.Controls.Add(this.tpgValidation);
            this.tabDiagnostics.Controls.Add(this.tpgDependencies);
            this.tabDiagnostics.Controls.Add(this.tpgBuildResults);
            this.tabDiagnostics.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabDiagnostics.Location = new System.Drawing.Point(0, 0);
            this.tabDiagnostics.Name = "tabDiagnostics";
            this.tabDiagnostics.SelectedIndex = 0;
            this.tabDiagnostics.Size = new System.Drawing.Size(1092, 130);
            this.tabDiagnostics.TabIndex = 0;
            // 
            // tpgOutput
            // 
            this.tpgOutput.Controls.Add(this.rtbOutput);
            this.tpgOutput.Controls.Add(this.tlsOutput);
            this.tpgOutput.Location = new System.Drawing.Point(4, 22);
            this.tpgOutput.Name = "tpgOutput";
            this.tpgOutput.Padding = new System.Windows.Forms.Padding(3);
            this.tpgOutput.Size = new System.Drawing.Size(1084, 104);
            this.tpgOutput.TabIndex = 0;
            this.tpgOutput.Text = "Output";
            this.tpgOutput.UseVisualStyleBackColor = true;
            // 
            // rtbOutput
            // 
            this.rtbOutput.BackColor = System.Drawing.Color.White;
            this.rtbOutput.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.rtbOutput.DetectUrls = false;
            this.rtbOutput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbOutput.Font = new System.Drawing.Font("Consolas", 9F);
            this.rtbOutput.Location = new System.Drawing.Point(3, 28);
            this.rtbOutput.Name = "rtbOutput";
            this.rtbOutput.ReadOnly = true;
            this.rtbOutput.Size = new System.Drawing.Size(1078, 73);
            this.rtbOutput.TabIndex = 1;
            this.rtbOutput.Text = "Odyssey Module Editor - Ready.\nNo module loaded.";
            this.rtbOutput.WordWrap = false;
            // 
            // tlsOutput
            // 
            this.tlsOutput.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsOutput.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbClearOutput,
            this.tsbSaveOutput});
            this.tlsOutput.Location = new System.Drawing.Point(3, 3);
            this.tlsOutput.Name = "tlsOutput";
            this.tlsOutput.Size = new System.Drawing.Size(1078, 25);
            this.tlsOutput.TabIndex = 0;
            // 
            // tsbClearOutput
            // 
            this.tsbClearOutput.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbClearOutput.Name = "tsbClearOutput";
            this.tsbClearOutput.Size = new System.Drawing.Size(79, 22);
            this.tsbClearOutput.Text = "Clear Output";
            // 
            // tsbSaveOutput
            // 
            this.tsbSaveOutput.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbSaveOutput.Name = "tsbSaveOutput";
            this.tsbSaveOutput.Size = new System.Drawing.Size(76, 22);
            this.tsbSaveOutput.Text = "Save Output";
            // 
            // tpgValidation
            // 
            this.tpgValidation.Controls.Add(this.lvwValidation);
            this.tpgValidation.Controls.Add(this.tlsValidation);
            this.tpgValidation.Location = new System.Drawing.Point(4, 22);
            this.tpgValidation.Name = "tpgValidation";
            this.tpgValidation.Padding = new System.Windows.Forms.Padding(3);
            this.tpgValidation.Size = new System.Drawing.Size(1248, 104);
            this.tpgValidation.TabIndex = 1;
            this.tpgValidation.Text = "Validation Results";
            this.tpgValidation.UseVisualStyleBackColor = true;
            // 
            // lvwValidation
            // 
            this.lvwValidation.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colValidationSeverity,
            this.colValidationCode,
            this.colValidationResource,
            this.colValidationDescription});
            this.lvwValidation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwValidation.FullRowSelect = true;
            this.lvwValidation.GridLines = true;
            this.lvwValidation.HideSelection = false;
            this.lvwValidation.Location = new System.Drawing.Point(3, 28);
            this.lvwValidation.Name = "lvwValidation";
            this.lvwValidation.ShowItemToolTips = true;
            this.lvwValidation.Size = new System.Drawing.Size(1242, 73);
            this.lvwValidation.TabIndex = 1;
            this.lvwValidation.UseCompatibleStateImageBehavior = false;
            this.lvwValidation.View = System.Windows.Forms.View.Details;
            // 
            // colValidationSeverity
            // 
            this.colValidationSeverity.Text = "Severity";
            this.colValidationSeverity.Width = 90;
            // 
            // colValidationCode
            // 
            this.colValidationCode.Text = "Code";
            this.colValidationCode.Width = 100;
            // 
            // colValidationResource
            // 
            this.colValidationResource.Text = "Resource";
            this.colValidationResource.Width = 200;
            // 
            // colValidationDescription
            // 
            this.colValidationDescription.Text = "Description";
            this.colValidationDescription.Width = 800;
            // 
            // tlsValidation
            // 
            this.tlsValidation.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsValidation.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbShowErrors,
            this.tsbShowWarnings,
            this.tsbShowMessages,
            this.tsbClearValidation});
            this.tlsValidation.Location = new System.Drawing.Point(3, 3);
            this.tlsValidation.Name = "tlsValidation";
            this.tlsValidation.Size = new System.Drawing.Size(1242, 25);
            this.tlsValidation.TabIndex = 0;
            // 
            // tsbShowErrors
            // 
            this.tsbShowErrors.Checked = true;
            this.tsbShowErrors.CheckOnClick = true;
            this.tsbShowErrors.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsbShowErrors.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbShowErrors.Name = "tsbShowErrors";
            this.tsbShowErrors.Size = new System.Drawing.Size(58, 22);
            this.tsbShowErrors.Text = "Errors (0)";
            // 
            // tsbShowWarnings
            // 
            this.tsbShowWarnings.Checked = true;
            this.tsbShowWarnings.CheckOnClick = true;
            this.tsbShowWarnings.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsbShowWarnings.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbShowWarnings.Name = "tsbShowWarnings";
            this.tsbShowWarnings.Size = new System.Drawing.Size(78, 22);
            this.tsbShowWarnings.Text = "Warnings (0)";
            // 
            // tsbShowMessages
            // 
            this.tsbShowMessages.Checked = true;
            this.tsbShowMessages.CheckOnClick = true;
            this.tsbShowMessages.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsbShowMessages.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbShowMessages.Name = "tsbShowMessages";
            this.tsbShowMessages.Size = new System.Drawing.Size(79, 22);
            this.tsbShowMessages.Text = "Messages (0)";
            // 
            // tsbClearValidation
            // 
            this.tsbClearValidation.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbClearValidation.Name = "tsbClearValidation";
            this.tsbClearValidation.Size = new System.Drawing.Size(38, 22);
            this.tsbClearValidation.Text = "Clear";
            // 
            // tpgDependencies
            // 
            this.tpgDependencies.Controls.Add(this.spcDependencies);
            this.tpgDependencies.Location = new System.Drawing.Point(4, 22);
            this.tpgDependencies.Name = "tpgDependencies";
            this.tpgDependencies.Padding = new System.Windows.Forms.Padding(3);
            this.tpgDependencies.Size = new System.Drawing.Size(1248, 104);
            this.tpgDependencies.TabIndex = 2;
            this.tpgDependencies.Text = "Dependencies";
            this.tpgDependencies.UseVisualStyleBackColor = true;
            // 
            // spcDependencies
            // 
            this.spcDependencies.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spcDependencies.Location = new System.Drawing.Point(3, 3);
            this.spcDependencies.Name = "spcDependencies";
            // 
            // spcDependencies.Panel1
            // 
            this.spcDependencies.Panel1.Controls.Add(this.tvwDependencies);
            this.spcDependencies.Panel1MinSize = 150;
            // 
            // spcDependencies.Panel2
            // 
            this.spcDependencies.Panel2.Controls.Add(this.lvwDependencies);
            this.spcDependencies.Panel2MinSize = 250;
            this.spcDependencies.Size = new System.Drawing.Size(1242, 98);
            this.spcDependencies.SplitterDistance = 320;
            this.spcDependencies.SplitterWidth = 6;
            this.spcDependencies.TabIndex = 0;
            // 
            // tvwDependencies
            // 
            this.tvwDependencies.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tvwDependencies.HideSelection = false;
            this.tvwDependencies.Location = new System.Drawing.Point(0, 0);
            this.tvwDependencies.Name = "tvwDependencies";
            this.tvwDependencies.ShowNodeToolTips = true;
            this.tvwDependencies.Size = new System.Drawing.Size(320, 98);
            this.tvwDependencies.TabIndex = 0;
            // 
            // lvwDependencies
            // 
            this.lvwDependencies.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colDependencyName,
            this.colDependencyType,
            this.colDependencySource,
            this.colDependencyStatus});
            this.lvwDependencies.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwDependencies.FullRowSelect = true;
            this.lvwDependencies.GridLines = true;
            this.lvwDependencies.HideSelection = false;
            this.lvwDependencies.Location = new System.Drawing.Point(0, 0);
            this.lvwDependencies.Name = "lvwDependencies";
            this.lvwDependencies.Size = new System.Drawing.Size(916, 98);
            this.lvwDependencies.TabIndex = 0;
            this.lvwDependencies.UseCompatibleStateImageBehavior = false;
            this.lvwDependencies.View = System.Windows.Forms.View.Details;
            // 
            // colDependencyName
            // 
            this.colDependencyName.Text = "Dependency";
            this.colDependencyName.Width = 200;
            // 
            // colDependencyType
            // 
            this.colDependencyType.Text = "Type";
            this.colDependencyType.Width = 80;
            // 
            // colDependencySource
            // 
            this.colDependencySource.Text = "Resolved Source";
            this.colDependencySource.Width = 400;
            // 
            // colDependencyStatus
            // 
            this.colDependencyStatus.Text = "Status";
            this.colDependencyStatus.Width = 150;
            // 
            // tpgBuildResults
            // 
            this.tpgBuildResults.Controls.Add(this.lvwBuildResults);
            this.tpgBuildResults.Location = new System.Drawing.Point(4, 22);
            this.tpgBuildResults.Name = "tpgBuildResults";
            this.tpgBuildResults.Padding = new System.Windows.Forms.Padding(3);
            this.tpgBuildResults.Size = new System.Drawing.Size(1248, 104);
            this.tpgBuildResults.TabIndex = 3;
            this.tpgBuildResults.Text = "Build Results";
            this.tpgBuildResults.UseVisualStyleBackColor = true;
            // 
            // lvwBuildResults
            // 
            this.lvwBuildResults.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colBuildTime,
            this.colBuildConfiguration,
            this.colBuildStatus,
            this.colBuildResourceCount,
            this.colBuildDuration,
            this.colBuildOutput});
            this.lvwBuildResults.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwBuildResults.FullRowSelect = true;
            this.lvwBuildResults.GridLines = true;
            this.lvwBuildResults.HideSelection = false;
            this.lvwBuildResults.Location = new System.Drawing.Point(3, 3);
            this.lvwBuildResults.Name = "lvwBuildResults";
            this.lvwBuildResults.ShowItemToolTips = true;
            this.lvwBuildResults.Size = new System.Drawing.Size(1242, 98);
            this.lvwBuildResults.TabIndex = 0;
            this.lvwBuildResults.UseCompatibleStateImageBehavior = false;
            this.lvwBuildResults.View = System.Windows.Forms.View.Details;
            // 
            // colBuildTime
            // 
            this.colBuildTime.Text = "Build Time";
            this.colBuildTime.Width = 160;
            // 
            // colBuildConfiguration
            // 
            this.colBuildConfiguration.Text = "Configuration";
            this.colBuildConfiguration.Width = 140;
            // 
            // colBuildStatus
            // 
            this.colBuildStatus.Text = "Status";
            this.colBuildStatus.Width = 100;
            // 
            // colBuildResourceCount
            // 
            this.colBuildResourceCount.Text = "Resources";
            this.colBuildResourceCount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.colBuildResourceCount.Width = 90;
            // 
            // colBuildDuration
            // 
            this.colBuildDuration.Text = "Duration";
            this.colBuildDuration.Width = 100;
            // 
            // colBuildOutput
            // 
            this.colBuildOutput.Text = "Output";
            this.colBuildOutput.Width = 600;
            // 
            // stsModule
            // 
            this.stsModule.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.stlStatus,
            this.stlAreaCount,
            this.stlResourceCount,
            this.stlErrors,
            this.stlWarnings,
            this.stlModified,
            this.stpModuleProgress});
            this.stsModule.Location = new System.Drawing.Point(0, 698);
            this.stsModule.Name = "stsModule";
            this.stsModule.Size = new System.Drawing.Size(1116, 22);
            this.stsModule.TabIndex = 4;
            // 
            // stlStatus
            // 
            this.stlStatus.Name = "stlStatus";
            this.stlStatus.Size = new System.Drawing.Size(641, 17);
            this.stlStatus.Spring = true;
            this.stlStatus.Text = "Ready";
            this.stlStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // stlAreaCount
            // 
            this.stlAreaCount.Name = "stlAreaCount";
            this.stlAreaCount.Size = new System.Drawing.Size(48, 17);
            this.stlAreaCount.Text = "Areas: 0";
            // 
            // stlResourceCount
            // 
            this.stlResourceCount.Name = "stlResourceCount";
            this.stlResourceCount.Size = new System.Drawing.Size(72, 17);
            this.stlResourceCount.Text = "Resources: 0";
            // 
            // stlErrors
            // 
            this.stlErrors.Name = "stlErrors";
            this.stlErrors.Size = new System.Drawing.Size(49, 17);
            this.stlErrors.Text = "Errors: 0";
            // 
            // stlWarnings
            // 
            this.stlWarnings.Name = "stlWarnings";
            this.stlWarnings.Size = new System.Drawing.Size(69, 17);
            this.stlWarnings.Text = "Warnings: 0";
            // 
            // stlModified
            // 
            this.stlModified.Name = "stlModified";
            this.stlModified.Size = new System.Drawing.Size(70, 17);
            this.stlModified.Text = "Unmodified";
            // 
            // stpModuleProgress
            // 
            this.stpModuleProgress.Name = "stpModuleProgress";
            this.stpModuleProgress.Size = new System.Drawing.Size(150, 16);
            // 
            // ttpModule
            // 
            this.ttpModule.AutoPopDelay = 5000;
            this.ttpModule.InitialDelay = 500;
            this.ttpModule.ReshowDelay = 100;
            this.ttpModule.ShowAlways = true;
            // 
            // erpModule
            // 
            this.erpModule.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.erpModule.ContainerControl = this;
            // 
            // OdysseyModuleEditorForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1116, 720);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.tlsModule);
            this.Controls.Add(this.grpModuleInformation);
            this.Controls.Add(this.spcMain);
            this.Controls.Add(this.stsModule);
            this.MinimumSize = new System.Drawing.Size(1100, 660);
            this.Name = "OdysseyModuleEditorForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Odyssey Desktop - Module Editor";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.tlsModule.ResumeLayout(false);
            this.tlsModule.PerformLayout();
            this.grpModuleInformation.ResumeLayout(false);
            this.grpModuleInformation.PerformLayout();
            this.spcMain.Panel1.ResumeLayout(false);
            this.spcMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcMain)).EndInit();
            this.spcMain.ResumeLayout(false);
            this.spcExplorer.Panel1.ResumeLayout(false);
            this.spcExplorer.Panel1.PerformLayout();
            this.spcExplorer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcExplorer)).EndInit();
            this.spcExplorer.ResumeLayout(false);
            this.cmsExplorer.ResumeLayout(false);
            this.tlsExplorer.ResumeLayout(false);
            this.tlsExplorer.PerformLayout();
            this.pnlExplorerFilter.ResumeLayout(false);
            this.pnlExplorerFilter.PerformLayout();
            this.spcWorkspace.Panel1.ResumeLayout(false);
            this.spcWorkspace.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcWorkspace)).EndInit();
            this.spcWorkspace.ResumeLayout(false);
            this.tabModule.ResumeLayout(false);
            this.tpgGeneral.ResumeLayout(false);
            this.grpIdentity.ResumeLayout(false);
            this.grpIdentity.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudModuleNameStrRef)).EndInit();
            this.grpTimeConfiguration.ResumeLayout(false);
            this.grpTimeConfiguration.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDawnHour)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDuskHour)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMinutesPerHour)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStartHour)).EndInit();
            this.grpDescription.ResumeLayout(false);
            this.tpgAreas.ResumeLayout(false);
            this.tpgAreas.PerformLayout();
            this.cmsAreas.ResumeLayout(false);
            this.tlsAreas.ResumeLayout(false);
            this.tlsAreas.PerformLayout();
            this.tpgEntryPoint.ResumeLayout(false);
            this.grpEntryArea.ResumeLayout(false);
            this.grpEntryArea.PerformLayout();
            this.grpEntryPosition.ResumeLayout(false);
            this.grpEntryPosition.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPositionX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPositionY)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPositionZ)).EndInit();
            this.grpEntryOrientation.ResumeLayout(false);
            this.grpEntryOrientation.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDirectionX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDirectionY)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudBearing)).EndInit();
            this.grpEntryPreview.ResumeLayout(false);
            this.pnlEntryPreview.ResumeLayout(false);
            this.tpgEvents.ResumeLayout(false);
            this.tpgEvents.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEvents)).EndInit();
            this.tlsEvents.ResumeLayout(false);
            this.tlsEvents.PerformLayout();
            this.tpgResources.ResumeLayout(false);
            this.tpgResources.PerformLayout();
            this.cmsResources.ResumeLayout(false);
            this.tlsResources.ResumeLayout(false);
            this.tlsResources.PerformLayout();
            this.pnlResourceFilter.ResumeLayout(false);
            this.pnlResourceFilter.PerformLayout();
            this.tpgBuild.ResumeLayout(false);
            this.grpBuildConfiguration.ResumeLayout(false);
            this.grpBuildConfiguration.PerformLayout();
            this.grpBuildOptions.ResumeLayout(false);
            this.grpBuildOptions.PerformLayout();
            this.tabProperties.ResumeLayout(false);
            this.tpgSelectedProperties.ResumeLayout(false);
            this.tpgModuleSummary.ResumeLayout(false);
            this.tabDiagnostics.ResumeLayout(false);
            this.tpgOutput.ResumeLayout(false);
            this.tpgOutput.PerformLayout();
            this.tlsOutput.ResumeLayout(false);
            this.tlsOutput.PerformLayout();
            this.tpgValidation.ResumeLayout(false);
            this.tpgValidation.PerformLayout();
            this.tlsValidation.ResumeLayout(false);
            this.tlsValidation.PerformLayout();
            this.tpgDependencies.ResumeLayout(false);
            this.spcDependencies.Panel1.ResumeLayout(false);
            this.spcDependencies.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcDependencies)).EndInit();
            this.spcDependencies.ResumeLayout(false);
            this.tpgBuildResults.ResumeLayout(false);
            this.stsModule.ResumeLayout(false);
            this.stsModule.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.erpModule)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;

        private System.Windows.Forms.ToolStrip tlsModule;
        private System.Windows.Forms.ToolStripButton tsbNew;
        private System.Windows.Forms.ToolStripButton tsbOpen;
        private System.Windows.Forms.ToolStripButton tsbSave;
        private System.Windows.Forms.ToolStripButton tsbSaveAs;
        private System.Windows.Forms.ToolStripSeparator tlsSeparator1;
        private System.Windows.Forms.ToolStripButton tsbAddArea;
        private System.Windows.Forms.ToolStripButton tsbAddResource;
        private System.Windows.Forms.ToolStripButton tsbRemoveResource;
        private System.Windows.Forms.ToolStripButton tsbRefresh;
        private System.Windows.Forms.ToolStripSeparator tlsSeparator2;
        private System.Windows.Forms.ToolStripButton tsbValidate;
        private System.Windows.Forms.ToolStripButton tsbBuild;
        private System.Windows.Forms.ToolStripButton tsbExport;
        private System.Windows.Forms.ToolStripButton tsbTestModule;
        private System.Windows.Forms.ToolStripButton tsbCancelOperation;

        private System.Windows.Forms.GroupBox grpModuleInformation;
        private System.Windows.Forms.Label lblModule;
        private System.Windows.Forms.TextBox txtModule;
        private System.Windows.Forms.Label lblTargetGame;
        private System.Windows.Forms.ComboBox cboTargetGame;
        private System.Windows.Forms.Label lblModuleFormat;
        private System.Windows.Forms.ComboBox cboModuleFormat;

        private System.Windows.Forms.SplitContainer spcMain;
        private System.Windows.Forms.SplitContainer spcExplorer;
        private System.Windows.Forms.SplitContainer spcWorkspace;

        private System.Windows.Forms.Label lblModuleExplorer;
        private System.Windows.Forms.Panel pnlExplorerFilter;
        private System.Windows.Forms.TextBox txtExplorerFilter;
        private System.Windows.Forms.Button btnClearExplorerFilter;

        private System.Windows.Forms.ToolStrip tlsExplorer;
        private System.Windows.Forms.ToolStripButton tsbExpandAll;
        private System.Windows.Forms.ToolStripButton tsbCollapseAll;
        private System.Windows.Forms.ToolStripButton tsbRefreshExplorer;

        private System.Windows.Forms.TreeView tvwModule;
        private System.Windows.Forms.TreeNode trnModule;
        private System.Windows.Forms.TreeNode trnModuleInformation;
        private System.Windows.Forms.TreeNode trnAreas;
        private System.Windows.Forms.TreeNode trnCreatures;
        private System.Windows.Forms.TreeNode trnItems;
        private System.Windows.Forms.TreeNode trnPlaceables;
        private System.Windows.Forms.TreeNode trnDoors;
        private System.Windows.Forms.TreeNode trnDialogues;
        private System.Windows.Forms.TreeNode trnScripts;
        private System.Windows.Forms.TreeNode trnMerchants;
        private System.Windows.Forms.TreeNode trnTriggers;
        private System.Windows.Forms.TreeNode trnWaypoints;
        private System.Windows.Forms.TreeNode trnEncounters;
        private System.Windows.Forms.TreeNode trnSounds;
        private System.Windows.Forms.TreeNode trnOtherResources;

        private System.Windows.Forms.TabControl tabModule;
        private System.Windows.Forms.TabPage tpgGeneral;
        private System.Windows.Forms.TabPage tpgAreas;
        private System.Windows.Forms.TabPage tpgEntryPoint;
        private System.Windows.Forms.TabPage tpgEvents;
        private System.Windows.Forms.TabPage tpgResources;
        private System.Windows.Forms.TabPage tpgBuild;

        private System.Windows.Forms.GroupBox grpIdentity;
        private System.Windows.Forms.Label lblModuleName;
        private System.Windows.Forms.TextBox txtModuleName;
        private System.Windows.Forms.Label lblModuleTag;
        private System.Windows.Forms.TextBox txtModuleTag;
        private System.Windows.Forms.Label lblModuleResRef;
        private System.Windows.Forms.TextBox txtModuleResRef;
        private System.Windows.Forms.Label lblModuleVersion;
        private System.Windows.Forms.TextBox txtModuleVersion;
        private System.Windows.Forms.Label lblModuleNameStrRef;
        private System.Windows.Forms.NumericUpDown nudModuleNameStrRef;
        private System.Windows.Forms.Button btnResolveModuleName;

        private System.Windows.Forms.GroupBox grpTimeConfiguration;
        private System.Windows.Forms.Label lblDawnHour;
        private System.Windows.Forms.NumericUpDown nudDawnHour;
        private System.Windows.Forms.Label lblDuskHour;
        private System.Windows.Forms.NumericUpDown nudDuskHour;
        private System.Windows.Forms.Label lblMinutesPerHour;
        private System.Windows.Forms.NumericUpDown nudMinutesPerHour;
        private System.Windows.Forms.Label lblStartHour;
        private System.Windows.Forms.NumericUpDown nudStartHour;

        private System.Windows.Forms.GroupBox grpDescription;
        private System.Windows.Forms.RichTextBox rtbModuleDescription;

        private System.Windows.Forms.ToolStrip tlsAreas;
        private System.Windows.Forms.ToolStripButton tsbCreateArea;
        private System.Windows.Forms.ToolStripButton tsbImportArea;
        private System.Windows.Forms.ToolStripButton tsbEditArea;
        private System.Windows.Forms.ToolStripButton tsbRemoveArea;
        private System.Windows.Forms.ToolStripButton tsbSetEntryArea;
        private System.Windows.Forms.ToolStripButton tsbValidateAreas;

        private System.Windows.Forms.ListView lvwAreas;
        private System.Windows.Forms.ColumnHeader colAreaName;
        private System.Windows.Forms.ColumnHeader colAreaResRef;
        private System.Windows.Forms.ColumnHeader colAreaARE;
        private System.Windows.Forms.ColumnHeader colAreaGIT;
        private System.Windows.Forms.ColumnHeader colAreaEntry;
        private System.Windows.Forms.ColumnHeader colAreaStatus;

        private System.Windows.Forms.GroupBox grpEntryArea;
        private System.Windows.Forms.Label lblEntryArea;
        private System.Windows.Forms.ComboBox cboEntryArea;
        private System.Windows.Forms.Label lblEntryWaypoint;
        private System.Windows.Forms.ComboBox cboEntryWaypoint;
        private System.Windows.Forms.Button btnOpenEntryArea;

        private System.Windows.Forms.GroupBox grpEntryPosition;
        private System.Windows.Forms.Label lblPositionX;
        private System.Windows.Forms.NumericUpDown nudPositionX;
        private System.Windows.Forms.Label lblPositionY;
        private System.Windows.Forms.NumericUpDown nudPositionY;
        private System.Windows.Forms.Label lblPositionZ;
        private System.Windows.Forms.NumericUpDown nudPositionZ;

        private System.Windows.Forms.GroupBox grpEntryOrientation;
        private System.Windows.Forms.Label lblDirectionX;
        private System.Windows.Forms.NumericUpDown nudDirectionX;
        private System.Windows.Forms.Label lblDirectionY;
        private System.Windows.Forms.NumericUpDown nudDirectionY;
        private System.Windows.Forms.Label lblBearing;
        private System.Windows.Forms.NumericUpDown nudBearing;

        private System.Windows.Forms.GroupBox grpEntryPreview;
        private System.Windows.Forms.Panel pnlEntryPreview;
        private System.Windows.Forms.Label lblEntryPreview;
        private System.Windows.Forms.Button btnSelectEntryPosition;
        private System.Windows.Forms.Button btnResetEntryPosition;

        private System.Windows.Forms.ToolStrip tlsEvents;
        private System.Windows.Forms.ToolStripButton tsbAssignEventScript;
        private System.Windows.Forms.ToolStripButton tsbCreateEventScript;
        private System.Windows.Forms.ToolStripButton tsbEditEventScript;
        private System.Windows.Forms.ToolStripButton tsbClearEventScript;
        private System.Windows.Forms.ToolStripButton tsbValidateEvents;

        private System.Windows.Forms.DataGridView dgvEvents;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEventName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEventField;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEventScript;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEventStatus;

        private System.Windows.Forms.RichTextBox rtbEventDescription;

        private System.Windows.Forms.Panel pnlResourceFilter;
        private System.Windows.Forms.Label lblResourceFilter;
        private System.Windows.Forms.TextBox txtResourceFilter;
        private System.Windows.Forms.ComboBox cboResourceType;
        private System.Windows.Forms.Button btnClearResourceFilter;

        private System.Windows.Forms.ToolStrip tlsResources;
        private System.Windows.Forms.ToolStripButton tsbImportResource;
        private System.Windows.Forms.ToolStripButton tsbOpenResource;
        private System.Windows.Forms.ToolStripButton tsbReplaceResource;
        private System.Windows.Forms.ToolStripButton tsbExtractResource;
        private System.Windows.Forms.ToolStripButton tsbDeleteResource;

        private System.Windows.Forms.ListView lvwResources;
        private System.Windows.Forms.ColumnHeader colResourceName;
        private System.Windows.Forms.ColumnHeader colResourceType;
        private System.Windows.Forms.ColumnHeader colResourceSize;
        private System.Windows.Forms.ColumnHeader colResourceSource;
        private System.Windows.Forms.ColumnHeader colResourceStatus;

        private System.Windows.Forms.GroupBox grpBuildConfiguration;
        private System.Windows.Forms.Label lblBuildConfiguration;
        private System.Windows.Forms.ComboBox cboBuildConfiguration;
        private System.Windows.Forms.Label lblOutputFormat;
        private System.Windows.Forms.ComboBox cboOutputFormat;
        private System.Windows.Forms.Label lblOutputDirectory;
        private System.Windows.Forms.TextBox txtOutputDirectory;
        private System.Windows.Forms.Button btnBrowseOutputDirectory;
        private System.Windows.Forms.Label lblOutputName;
        private System.Windows.Forms.TextBox txtOutputName;

        private System.Windows.Forms.GroupBox grpBuildOptions;
        private System.Windows.Forms.CheckBox chkValidateBeforeBuild;
        private System.Windows.Forms.CheckBox chkCompileScripts;
        private System.Windows.Forms.CheckBox chkIncludeDependencies;
        private System.Windows.Forms.CheckBox chkBackupExistingModule;
        private System.Windows.Forms.CheckBox chkGenerateManifest;
        private System.Windows.Forms.CheckBox chkGenerateBuildReport;
        private System.Windows.Forms.CheckBox chkIncludeSourceScripts;
        private System.Windows.Forms.CheckBox chkOverwriteOutput;

        private System.Windows.Forms.Button btnBuildModule;
        private System.Windows.Forms.Button btnCleanBuild;
        private System.Windows.Forms.Button btnOpenBuildDirectory;

        private System.Windows.Forms.Label lblProperties;
        private System.Windows.Forms.TabControl tabProperties;
        private System.Windows.Forms.TabPage tpgSelectedProperties;
        private System.Windows.Forms.TabPage tpgModuleSummary;
        private System.Windows.Forms.PropertyGrid prgSelectedResource;
        private System.Windows.Forms.ListView lvwModuleSummary;
        private System.Windows.Forms.ColumnHeader colSummaryProperty;
        private System.Windows.Forms.ColumnHeader colSummaryValue;

        private System.Windows.Forms.TabControl tabDiagnostics;
        private System.Windows.Forms.TabPage tpgOutput;
        private System.Windows.Forms.TabPage tpgValidation;
        private System.Windows.Forms.TabPage tpgDependencies;
        private System.Windows.Forms.TabPage tpgBuildResults;

        private System.Windows.Forms.ToolStrip tlsOutput;
        private System.Windows.Forms.ToolStripButton tsbClearOutput;
        private System.Windows.Forms.ToolStripButton tsbSaveOutput;
        private System.Windows.Forms.RichTextBox rtbOutput;

        private System.Windows.Forms.ToolStrip tlsValidation;
        private System.Windows.Forms.ToolStripButton tsbShowErrors;
        private System.Windows.Forms.ToolStripButton tsbShowWarnings;
        private System.Windows.Forms.ToolStripButton tsbShowMessages;
        private System.Windows.Forms.ToolStripButton tsbClearValidation;

        private System.Windows.Forms.ListView lvwValidation;
        private System.Windows.Forms.ColumnHeader colValidationSeverity;
        private System.Windows.Forms.ColumnHeader colValidationCode;
        private System.Windows.Forms.ColumnHeader colValidationResource;
        private System.Windows.Forms.ColumnHeader colValidationDescription;

        private System.Windows.Forms.SplitContainer spcDependencies;
        private System.Windows.Forms.TreeView tvwDependencies;
        private System.Windows.Forms.ListView lvwDependencies;
        private System.Windows.Forms.ColumnHeader colDependencyName;
        private System.Windows.Forms.ColumnHeader colDependencyType;
        private System.Windows.Forms.ColumnHeader colDependencySource;
        private System.Windows.Forms.ColumnHeader colDependencyStatus;

        private System.Windows.Forms.ListView lvwBuildResults;
        private System.Windows.Forms.ColumnHeader colBuildTime;
        private System.Windows.Forms.ColumnHeader colBuildConfiguration;
        private System.Windows.Forms.ColumnHeader colBuildStatus;
        private System.Windows.Forms.ColumnHeader colBuildResourceCount;
        private System.Windows.Forms.ColumnHeader colBuildDuration;
        private System.Windows.Forms.ColumnHeader colBuildOutput;

        private System.Windows.Forms.ContextMenuStrip cmsExplorer;
        private System.Windows.Forms.ToolStripMenuItem mnuExplorerOpen;
        private System.Windows.Forms.ToolStripMenuItem mnuExplorerOpenReadOnly;
        private System.Windows.Forms.ToolStripSeparator mnuExplorerSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuExplorerAddArea;
        private System.Windows.Forms.ToolStripMenuItem mnuExplorerAddResource;
        private System.Windows.Forms.ToolStripMenuItem mnuExplorerRename;
        private System.Windows.Forms.ToolStripMenuItem mnuExplorerRemove;
        private System.Windows.Forms.ToolStripSeparator mnuExplorerSeparator2;
        private System.Windows.Forms.ToolStripMenuItem mnuExplorerExtract;
        private System.Windows.Forms.ToolStripMenuItem mnuExplorerValidate;
        private System.Windows.Forms.ToolStripMenuItem mnuExplorerRefresh;
        private System.Windows.Forms.ToolStripMenuItem mnuExplorerProperties;

        private System.Windows.Forms.ContextMenuStrip cmsAreas;
        private System.Windows.Forms.ToolStripMenuItem mnuAreaOpen;
        private System.Windows.Forms.ToolStripMenuItem mnuAreaSetEntry;
        private System.Windows.Forms.ToolStripMenuItem mnuAreaValidate;
        private System.Windows.Forms.ToolStripSeparator mnuAreaSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuAreaRemove;
        private System.Windows.Forms.ToolStripMenuItem mnuAreaProperties;

        private System.Windows.Forms.ContextMenuStrip cmsResources;
        private System.Windows.Forms.ToolStripMenuItem mnuResourceOpen;
        private System.Windows.Forms.ToolStripMenuItem mnuResourceOpenReadOnly;
        private System.Windows.Forms.ToolStripSeparator mnuResourceSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuResourceReplace;
        private System.Windows.Forms.ToolStripMenuItem mnuResourceExtract;
        private System.Windows.Forms.ToolStripMenuItem mnuResourceRemove;
        private System.Windows.Forms.ToolStripSeparator mnuResourceSeparator2;
        private System.Windows.Forms.ToolStripMenuItem mnuResourceCopyName;
        private System.Windows.Forms.ToolStripMenuItem mnuResourceProperties;

        private System.Windows.Forms.StatusStrip stsModule;
        private System.Windows.Forms.ToolStripStatusLabel stlStatus;
        private System.Windows.Forms.ToolStripStatusLabel stlAreaCount;
        private System.Windows.Forms.ToolStripStatusLabel stlResourceCount;
        private System.Windows.Forms.ToolStripStatusLabel stlErrors;
        private System.Windows.Forms.ToolStripStatusLabel stlWarnings;
        private System.Windows.Forms.ToolStripStatusLabel stlModified;
        private System.Windows.Forms.ToolStripProgressBar stpModuleProgress;

        private System.Windows.Forms.OpenFileDialog ofdModule;
        private System.Windows.Forms.OpenFileDialog ofdResources;
        private System.Windows.Forms.OpenFileDialog ofdArea;
        private System.Windows.Forms.SaveFileDialog sfdModule;
        private System.Windows.Forms.SaveFileDialog sfdBuildReport;
        private System.Windows.Forms.FolderBrowserDialog fbdOutputDirectory;
        private System.Windows.Forms.FolderBrowserDialog fbdExtractionDirectory;

        private System.Windows.Forms.ToolTip ttpModule;
        private System.Windows.Forms.ErrorProvider erpModule;
        private System.ComponentModel.BackgroundWorker bgwModuleBuild;
        private System.ComponentModel.BackgroundWorker bgwModuleValidation;
    }
}