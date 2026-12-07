namespace OdysseyDesktop.Forms.ToolsMenu
    {
        partial class OdysseyToolsOptionsForm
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

                this.spcOptions = new System.Windows.Forms.SplitContainer();

                this.lblCategories = new System.Windows.Forms.Label();
                this.txtSearchOptions = new System.Windows.Forms.TextBox();
                this.tvwOptions = new System.Windows.Forms.TreeView();

                this.tabOptions = new System.Windows.Forms.TabControl();

                this.tpgGeneral = new System.Windows.Forms.TabPage();
                this.tpgAppearance = new System.Windows.Forms.TabPage();
                this.tpgStartup = new System.Windows.Forms.TabPage();
                this.tpgProjects = new System.Windows.Forms.TabPage();
                this.tpgResources = new System.Windows.Forms.TabPage();
                this.tpgEditors = new System.Windows.Forms.TabPage();
                this.tpgCompiler = new System.Windows.Forms.TabPage();
                this.tpgSDK = new System.Windows.Forms.TabPage();
                this.tpgTerminal = new System.Windows.Forms.TabPage();
                this.tpgMCP = new System.Windows.Forms.TabPage();
                this.tpgDiagnostics = new System.Windows.Forms.TabPage();
                this.tpgAdvanced = new System.Windows.Forms.TabPage();

                // General

                this.grpApplicationBehaviour = new System.Windows.Forms.GroupBox();
                this.chkConfirmExit = new System.Windows.Forms.CheckBox();
                this.chkConfirmDestructiveOperations = new System.Windows.Forms.CheckBox();
                this.chkShowResourceToolTips = new System.Windows.Forms.CheckBox();
                this.chkRememberWindowPositions = new System.Windows.Forms.CheckBox();
                this.chkRememberWorkspaceLayout = new System.Windows.Forms.CheckBox();
                this.chkCheckForUpdates = new System.Windows.Forms.CheckBox();

                this.grpApplicationDefaults = new System.Windows.Forms.GroupBox();
                this.lblDefaultGame = new System.Windows.Forms.Label();
                this.cboDefaultGame = new System.Windows.Forms.ComboBox();
                this.lblRecentItemsLimit = new System.Windows.Forms.Label();
                this.nudRecentItemsLimit = new System.Windows.Forms.NumericUpDown();

                // Appearance

                this.grpAppearance = new System.Windows.Forms.GroupBox();
                this.lblApplicationTheme = new System.Windows.Forms.Label();
                this.cboApplicationTheme = new System.Windows.Forms.ComboBox();
                this.lblApplicationFont = new System.Windows.Forms.Label();
                this.txtApplicationFont = new System.Windows.Forms.TextBox();
                this.btnApplicationFont = new System.Windows.Forms.Button();
                this.chkShowMainToolbar = new System.Windows.Forms.CheckBox();
                this.chkShowStatusBar = new System.Windows.Forms.CheckBox();
                this.chkShowResourceIcons = new System.Windows.Forms.CheckBox();
                this.chkShowDocumentIcons = new System.Windows.Forms.CheckBox();

                // Startup and recovery

                this.grpStartup = new System.Windows.Forms.GroupBox();
                this.lblStartupAction = new System.Windows.Forms.Label();
                this.cboStartupAction = new System.Windows.Forms.ComboBox();
                this.chkRestoreOpenDocuments = new System.Windows.Forms.CheckBox();
                this.chkValidateInstallations = new System.Windows.Forms.CheckBox();
                this.chkInitialiseSDKOnStartup = new System.Windows.Forms.CheckBox();

                this.grpRecovery = new System.Windows.Forms.GroupBox();
                this.chkEnableAutoSave = new System.Windows.Forms.CheckBox();
                this.lblAutoSaveInterval = new System.Windows.Forms.Label();
                this.nudAutoSaveInterval = new System.Windows.Forms.NumericUpDown();
                this.lblAutoSaveUnit = new System.Windows.Forms.Label();
                this.chkEnableCrashRecovery = new System.Windows.Forms.CheckBox();
                this.lblRecoveryDirectory = new System.Windows.Forms.Label();
                this.txtRecoveryDirectory = new System.Windows.Forms.TextBox();
                this.btnBrowseRecoveryDirectory = new System.Windows.Forms.Button();

                // Projects

                this.grpProjectDirectories = new System.Windows.Forms.GroupBox();
                this.lblDefaultProjectDirectory = new System.Windows.Forms.Label();
                this.txtDefaultProjectDirectory = new System.Windows.Forms.TextBox();
                this.btnBrowseProjectDirectory = new System.Windows.Forms.Button();
                this.lblDefaultBuildDirectory = new System.Windows.Forms.Label();
                this.txtDefaultBuildDirectory = new System.Windows.Forms.TextBox();
                this.btnBrowseBuildDirectory = new System.Windows.Forms.Button();

                this.grpProjectBehaviour = new System.Windows.Forms.GroupBox();
                this.chkCreateProjectDirectories = new System.Windows.Forms.CheckBox();
                this.chkCreateStandardFolders = new System.Windows.Forms.CheckBox();
                this.chkBackupProjectFiles = new System.Windows.Forms.CheckBox();
                this.chkValidateBeforeBuild = new System.Windows.Forms.CheckBox();
                this.lblProjectBackupLimit = new System.Windows.Forms.Label();
                this.nudProjectBackupLimit = new System.Windows.Forms.NumericUpDown();

                // Resource management

                this.grpResourceIndexing = new System.Windows.Forms.GroupBox();
                this.chkIndexResourcesOnStartup = new System.Windows.Forms.CheckBox();
                this.chkIndexOverrideResources = new System.Windows.Forms.CheckBox();
                this.chkIndexModuleResources = new System.Windows.Forms.CheckBox();
                this.chkIncludeDuplicateResources = new System.Windows.Forms.CheckBox();
                this.chkEnableResourceCache = new System.Windows.Forms.CheckBox();
                this.lblResourceCacheSize = new System.Windows.Forms.Label();
                this.nudResourceCacheSize = new System.Windows.Forms.NumericUpDown();
                this.lblResourceCacheUnit = new System.Windows.Forms.Label();
                this.btnClearResourceCache = new System.Windows.Forms.Button();

                this.grpResourceProtection = new System.Windows.Forms.GroupBox();
                this.chkProtectOriginalResources = new System.Windows.Forms.CheckBox();
                this.chkBackupOverwrittenResources = new System.Windows.Forms.CheckBox();
                this.chkValidateImportedResources = new System.Windows.Forms.CheckBox();
                this.lblResourceConflictAction = new System.Windows.Forms.Label();
                this.cboResourceConflictAction = new System.Windows.Forms.ComboBox();

                // Editors

                this.grpEditorBehaviour = new System.Windows.Forms.GroupBox();
                this.chkValidateResourcesOnOpen = new System.Windows.Forms.CheckBox();
                this.chkValidateResourcesOnSave = new System.Windows.Forms.CheckBox();
                this.chkConfirmEditorClose = new System.Windows.Forms.CheckBox();
                this.chkOpenGameResourcesReadOnly = new System.Windows.Forms.CheckBox();
                this.chkEnableUndoHistory = new System.Windows.Forms.CheckBox();
                this.lblUndoHistoryLimit = new System.Windows.Forms.Label();
                this.nudUndoHistoryLimit = new System.Windows.Forms.NumericUpDown();

                this.grpTextEditor = new System.Windows.Forms.GroupBox();
                this.lblEditorFont = new System.Windows.Forms.Label();
                this.txtEditorFont = new System.Windows.Forms.TextBox();
                this.btnEditorFont = new System.Windows.Forms.Button();
                this.chkShowLineNumbers = new System.Windows.Forms.CheckBox();
                this.chkEnableSyntaxHighlighting = new System.Windows.Forms.CheckBox();
                this.chkEnableWordWrap = new System.Windows.Forms.CheckBox();
                this.chkConvertTabsToSpaces = new System.Windows.Forms.CheckBox();
                this.lblEditorTabSize = new System.Windows.Forms.Label();
                this.nudEditorTabSize = new System.Windows.Forms.NumericUpDown();

                // Script compiler

                this.grpCompilerConfiguration = new System.Windows.Forms.GroupBox();
                this.lblCompilerExecutable = new System.Windows.Forms.Label();
                this.txtCompilerExecutable = new System.Windows.Forms.TextBox();
                this.btnBrowseCompiler = new System.Windows.Forms.Button();
                this.lblCompilerTarget = new System.Windows.Forms.Label();
                this.cboCompilerTarget = new System.Windows.Forms.ComboBox();
                this.lblCompilerArguments = new System.Windows.Forms.Label();
                this.txtCompilerArguments = new System.Windows.Forms.TextBox();
                this.chkGenerateDebugInformation = new System.Windows.Forms.CheckBox();
                this.chkEnableCompilerOptimisation = new System.Windows.Forms.CheckBox();
                this.chkTreatWarningsAsErrors = new System.Windows.Forms.CheckBox();

                this.grpCompilerIncludes = new System.Windows.Forms.GroupBox();
                this.lstCompilerIncludes = new System.Windows.Forms.ListBox();
                this.btnAddCompilerInclude = new System.Windows.Forms.Button();
                this.btnRemoveCompilerInclude = new System.Windows.Forms.Button();
                this.btnMoveIncludeUp = new System.Windows.Forms.Button();
                this.btnMoveIncludeDown = new System.Windows.Forms.Button();

                // SDK configuration

                this.grpSDKConfiguration = new System.Windows.Forms.GroupBox();
                this.chkEnableSDK = new System.Windows.Forms.CheckBox();
                this.chkDiscoverResourceProviders = new System.Windows.Forms.CheckBox();
                this.chkDiscoverEditorProviders = new System.Windows.Forms.CheckBox();
                this.chkValidateSDKDependencies = new System.Windows.Forms.CheckBox();
                this.chkEnableStrictValidation = new System.Windows.Forms.CheckBox();
                this.chkEnableCompatibilityMode = new System.Windows.Forms.CheckBox();

                this.grpSDKInformation = new System.Windows.Forms.GroupBox();
                this.lblSDKVersion = new System.Windows.Forms.Label();
                this.txtSDKVersion = new System.Windows.Forms.TextBox();
                this.lblSDKLocation = new System.Windows.Forms.Label();
                this.txtSDKLocation = new System.Windows.Forms.TextBox();
                this.btnInspectSDK = new System.Windows.Forms.Button();

                // Developer Terminal

                this.grpTerminalBehaviour = new System.Windows.Forms.GroupBox();
                this.chkEnableDeveloperTerminal = new System.Windows.Forms.CheckBox();
                this.chkEnableCommandHistory = new System.Windows.Forms.CheckBox();
                this.chkPersistCommandHistory = new System.Windows.Forms.CheckBox();
                this.chkEnableCommandAutoComplete = new System.Windows.Forms.CheckBox();
                this.chkShowTerminalTimeStamps = new System.Windows.Forms.CheckBox();
                this.chkConfirmDestructiveCommands = new System.Windows.Forms.CheckBox();
                this.lblTerminalHistoryLimit = new System.Windows.Forms.Label();
                this.nudTerminalHistoryLimit = new System.Windows.Forms.NumericUpDown();
                this.lblTerminalOutputLimit = new System.Windows.Forms.Label();
                this.nudTerminalOutputLimit = new System.Windows.Forms.NumericUpDown();

                this.grpTerminalAppearance = new System.Windows.Forms.GroupBox();
                this.lblTerminalFont = new System.Windows.Forms.Label();
                this.txtTerminalFont = new System.Windows.Forms.TextBox();
                this.btnTerminalFont = new System.Windows.Forms.Button();
                this.lblTerminalForeground = new System.Windows.Forms.Label();
                this.btnTerminalForeground = new System.Windows.Forms.Button();
                this.lblTerminalBackground = new System.Windows.Forms.Label();
                this.btnTerminalBackground = new System.Windows.Forms.Button();

                // MCP integration

                this.grpMCPConfiguration = new System.Windows.Forms.GroupBox();
                this.chkEnableMCP = new System.Windows.Forms.CheckBox();
                this.chkStartMCPAutomatically = new System.Windows.Forms.CheckBox();
                this.lblMCPTransport = new System.Windows.Forms.Label();
                this.cboMCPTransport = new System.Windows.Forms.ComboBox();
                this.lblMCPAddress = new System.Windows.Forms.Label();
                this.txtMCPAddress = new System.Windows.Forms.TextBox();
                this.lblMCPPort = new System.Windows.Forms.Label();
                this.nudMCPPort = new System.Windows.Forms.NumericUpDown();
                this.chkRequireMCPAuthentication = new System.Windows.Forms.CheckBox();

                this.grpMCPPermissions = new System.Windows.Forms.GroupBox();
                this.chkMCPAllowResourceRead = new System.Windows.Forms.CheckBox();
                this.chkMCPAllowResourceWrite = new System.Windows.Forms.CheckBox();
                this.chkMCPAllowTerminalCommands = new System.Windows.Forms.CheckBox();
                this.chkMCPAllowDiagnostics = new System.Windows.Forms.CheckBox();
                this.chkMCPRequireWriteConfirmation = new System.Windows.Forms.CheckBox();
                this.chkMCPLogRequests = new System.Windows.Forms.CheckBox();

                // Diagnostics

                this.grpLogging = new System.Windows.Forms.GroupBox();
                this.chkEnableLogging = new System.Windows.Forms.CheckBox();
                this.lblLogLevel = new System.Windows.Forms.Label();
                this.cboLogLevel = new System.Windows.Forms.ComboBox();
                this.lblLogDirectory = new System.Windows.Forms.Label();
                this.txtLogDirectory = new System.Windows.Forms.TextBox();
                this.btnBrowseLogDirectory = new System.Windows.Forms.Button();
                this.lblLogRetention = new System.Windows.Forms.Label();
                this.nudLogRetention = new System.Windows.Forms.NumericUpDown();
                this.lblLogRetentionUnit = new System.Windows.Forms.Label();

                this.grpDiagnosticBehaviour = new System.Windows.Forms.GroupBox();
                this.chkCaptureExceptions = new System.Windows.Forms.CheckBox();
                this.chkIncludeStackTraces = new System.Windows.Forms.CheckBox();
                this.chkEnablePerformanceMonitoring = new System.Windows.Forms.CheckBox();
                this.chkRedactSensitiveInformation = new System.Windows.Forms.CheckBox();
                this.chkRunStartupDiagnostics = new System.Windows.Forms.CheckBox();

                // Advanced

                this.grpAdvancedConfiguration = new System.Windows.Forms.GroupBox();
                this.chkEnableExperimentalFeatures = new System.Windows.Forms.CheckBox();
                this.chkEnableDeveloperMode = new System.Windows.Forms.CheckBox();
                this.chkEnableParallelProcessing = new System.Windows.Forms.CheckBox();
                this.lblWorkerThreadCount = new System.Windows.Forms.Label();
                this.nudWorkerThreadCount = new System.Windows.Forms.NumericUpDown();
                this.lblTemporaryDirectory = new System.Windows.Forms.Label();
                this.txtTemporaryDirectory = new System.Windows.Forms.TextBox();
                this.btnBrowseTemporaryDirectory = new System.Windows.Forms.Button();
                this.chkClearTemporaryFilesOnExit = new System.Windows.Forms.CheckBox();

                this.grpMaintenance = new System.Windows.Forms.GroupBox();
                this.btnOpenSettingsDirectory = new System.Windows.Forms.Button();
                this.btnClearTemporaryFiles = new System.Windows.Forms.Button();
                this.btnResetWorkspace = new System.Windows.Forms.Button();

                // Footer

                this.lblSettingsDescription = new System.Windows.Forms.Label();
                this.lblSeparator = new System.Windows.Forms.Label();

                this.btnImportSettings = new System.Windows.Forms.Button();
                this.btnExportSettings = new System.Windows.Forms.Button();
                this.btnRestoreDefaults = new System.Windows.Forms.Button();
                this.btnOK = new System.Windows.Forms.Button();
                this.btnCancel = new System.Windows.Forms.Button();
                this.btnApply = new System.Windows.Forms.Button();

                // Non-visual components

                this.fbdDirectory = new System.Windows.Forms.FolderBrowserDialog();
                this.ofdCompiler = new System.Windows.Forms.OpenFileDialog();
                this.ofdImportSettings = new System.Windows.Forms.OpenFileDialog();
                this.sfdExportSettings = new System.Windows.Forms.SaveFileDialog();
                this.fndOptions = new System.Windows.Forms.FontDialog();
                this.cldOptions = new System.Windows.Forms.ColorDialog();
                this.ttpOptions = new System.Windows.Forms.ToolTip(this.components);
                this.erpOptions = new System.Windows.Forms.ErrorProvider(this.components);

                this.components.Add(this.fbdDirectory);
                this.components.Add(this.ofdCompiler);
                this.components.Add(this.ofdImportSettings);
                this.components.Add(this.sfdExportSettings);
                this.components.Add(this.fndOptions);
                this.components.Add(this.cldOptions);

                this.pnlHeader.SuspendLayout();

                ((System.ComponentModel.ISupportInitialize)(this.spcOptions)).BeginInit();
                this.spcOptions.Panel1.SuspendLayout();
                this.spcOptions.Panel2.SuspendLayout();
                this.spcOptions.SuspendLayout();

                this.tabOptions.SuspendLayout();

                this.tpgGeneral.SuspendLayout();
                this.tpgAppearance.SuspendLayout();
                this.tpgStartup.SuspendLayout();
                this.tpgProjects.SuspendLayout();
                this.tpgResources.SuspendLayout();
                this.tpgEditors.SuspendLayout();
                this.tpgCompiler.SuspendLayout();
                this.tpgSDK.SuspendLayout();
                this.tpgTerminal.SuspendLayout();
                this.tpgMCP.SuspendLayout();
                this.tpgDiagnostics.SuspendLayout();
                this.tpgAdvanced.SuspendLayout();

                this.grpApplicationBehaviour.SuspendLayout();
                this.grpApplicationDefaults.SuspendLayout();
                this.grpAppearance.SuspendLayout();
                this.grpStartup.SuspendLayout();
                this.grpRecovery.SuspendLayout();
                this.grpProjectDirectories.SuspendLayout();
                this.grpProjectBehaviour.SuspendLayout();
                this.grpResourceIndexing.SuspendLayout();
                this.grpResourceProtection.SuspendLayout();
                this.grpEditorBehaviour.SuspendLayout();
                this.grpTextEditor.SuspendLayout();
                this.grpCompilerConfiguration.SuspendLayout();
                this.grpCompilerIncludes.SuspendLayout();
                this.grpSDKConfiguration.SuspendLayout();
                this.grpSDKInformation.SuspendLayout();
                this.grpTerminalBehaviour.SuspendLayout();
                this.grpTerminalAppearance.SuspendLayout();
                this.grpMCPConfiguration.SuspendLayout();
                this.grpMCPPermissions.SuspendLayout();
                this.grpLogging.SuspendLayout();
                this.grpDiagnosticBehaviour.SuspendLayout();
                this.grpAdvancedConfiguration.SuspendLayout();
                this.grpMaintenance.SuspendLayout();

                ((System.ComponentModel.ISupportInitialize)(this.nudRecentItemsLimit)).BeginInit();
                ((System.ComponentModel.ISupportInitialize)(this.nudAutoSaveInterval)).BeginInit();
                ((System.ComponentModel.ISupportInitialize)(this.nudProjectBackupLimit)).BeginInit();
                ((System.ComponentModel.ISupportInitialize)(this.nudResourceCacheSize)).BeginInit();
                ((System.ComponentModel.ISupportInitialize)(this.nudUndoHistoryLimit)).BeginInit();
                ((System.ComponentModel.ISupportInitialize)(this.nudEditorTabSize)).BeginInit();
                ((System.ComponentModel.ISupportInitialize)(this.nudTerminalHistoryLimit)).BeginInit();
                ((System.ComponentModel.ISupportInitialize)(this.nudTerminalOutputLimit)).BeginInit();
                ((System.ComponentModel.ISupportInitialize)(this.nudMCPPort)).BeginInit();
                ((System.ComponentModel.ISupportInitialize)(this.nudLogRetention)).BeginInit();
                ((System.ComponentModel.ISupportInitialize)(this.nudWorkerThreadCount)).BeginInit();
                ((System.ComponentModel.ISupportInitialize)(this.erpOptions)).BeginInit();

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
                this.lblFormTitle.Text = "Odyssey Desktop Options";

                //
                // lblFormDescription
                //
                this.lblFormDescription.AutoSize = true;
                this.lblFormDescription.ForeColor = System.Drawing.SystemColors.GrayText;
                this.lblFormDescription.Location = new System.Drawing.Point(15, 45);
                this.lblFormDescription.Name = "lblFormDescription";
                this.lblFormDescription.Text =
                    "Configure application preferences, SDK behaviour and development tools.";

                //
                // spcOptions
                //
                this.spcOptions.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Bottom |
                    System.Windows.Forms.AnchorStyles.Left |
                    System.Windows.Forms.AnchorStyles.Right));
                this.spcOptions.FixedPanel = System.Windows.Forms.FixedPanel.None;
                this.spcOptions.IsSplitterFixed = false;
                this.spcOptions.Location = new System.Drawing.Point(12, 84);
                this.spcOptions.Name = "spcOptions";
                this.spcOptions.Panel1.Controls.Add(this.tvwOptions);
                this.spcOptions.Panel1.Controls.Add(this.txtSearchOptions);
                this.spcOptions.Panel1.Controls.Add(this.lblCategories);
                this.spcOptions.Panel2.Controls.Add(this.tabOptions);
                this.spcOptions.Size = new System.Drawing.Size(976, 460);
                this.spcOptions.SplitterWidth = 6;
                this.spcOptions.SplitterDistance = 230;
                this.spcOptions.Panel1MinSize = 180;
                this.spcOptions.Panel2MinSize = 560;
                this.spcOptions.TabIndex = 1;

                //
                // lblCategories
                //
                this.lblCategories.Dock = System.Windows.Forms.DockStyle.Top;
                this.lblCategories.Font = new System.Drawing.Font(
                    "Microsoft Sans Serif", 8.25F,
                    System.Drawing.FontStyle.Bold);
                this.lblCategories.Location = new System.Drawing.Point(0, 0);
                this.lblCategories.Name = "lblCategories";
                this.lblCategories.Size = new System.Drawing.Size(230, 24);
                this.lblCategories.Text = "Options Categories";
                this.lblCategories.TextAlign =
                    System.Drawing.ContentAlignment.MiddleLeft;

                //
                // txtSearchOptions
                //
                this.txtSearchOptions.Dock = System.Windows.Forms.DockStyle.Top;
                this.txtSearchOptions.Location = new System.Drawing.Point(0, 24);
                this.txtSearchOptions.Name = "txtSearchOptions";
                this.txtSearchOptions.Size = new System.Drawing.Size(230, 20);
                this.txtSearchOptions.TabIndex = 0;

                //
                // tvwOptions
                //
                this.tvwOptions.Dock = System.Windows.Forms.DockStyle.Fill;
                this.tvwOptions.HideSelection = false;
                this.tvwOptions.Location = new System.Drawing.Point(0, 44);
                this.tvwOptions.Name = "tvwOptions";
                this.tvwOptions.ShowNodeToolTips = true;
                this.tvwOptions.Size = new System.Drawing.Size(230, 416);
                this.tvwOptions.TabIndex = 1;

                this.tvwOptions.Nodes.AddRange(
                    new System.Windows.Forms.TreeNode[] {
                    new System.Windows.Forms.TreeNode(
                        "Environment",
                        new System.Windows.Forms.TreeNode[] {
                            new System.Windows.Forms.TreeNode("General"),
                            new System.Windows.Forms.TreeNode("Appearance"),
                            new System.Windows.Forms.TreeNode("Startup and Recovery")
                        }),
                    new System.Windows.Forms.TreeNode("Projects"),
                    new System.Windows.Forms.TreeNode("Resource Management"),
                    new System.Windows.Forms.TreeNode("Editors"),
                    new System.Windows.Forms.TreeNode("Script Compiler"),
                    new System.Windows.Forms.TreeNode("SDK Configuration"),
                    new System.Windows.Forms.TreeNode("Developer Terminal"),
                    new System.Windows.Forms.TreeNode("MCP Integration"),
                    new System.Windows.Forms.TreeNode("Diagnostics"),
                    new System.Windows.Forms.TreeNode("Advanced")
                    });

                //
                // tabOptions
                //
                this.tabOptions.Controls.Add(this.tpgGeneral);
                this.tabOptions.Controls.Add(this.tpgAppearance);
                this.tabOptions.Controls.Add(this.tpgStartup);
                this.tabOptions.Controls.Add(this.tpgProjects);
                this.tabOptions.Controls.Add(this.tpgResources);
                this.tabOptions.Controls.Add(this.tpgEditors);
                this.tabOptions.Controls.Add(this.tpgCompiler);
                this.tabOptions.Controls.Add(this.tpgSDK);
                this.tabOptions.Controls.Add(this.tpgTerminal);
                this.tabOptions.Controls.Add(this.tpgMCP);
                this.tabOptions.Controls.Add(this.tpgDiagnostics);
                this.tabOptions.Controls.Add(this.tpgAdvanced);
                this.tabOptions.Dock = System.Windows.Forms.DockStyle.Fill;
                this.tabOptions.Location = new System.Drawing.Point(0, 0);
                this.tabOptions.Multiline = true;
                this.tabOptions.Name = "tabOptions";
                this.tabOptions.SelectedIndex = 0;
                this.tabOptions.Size = new System.Drawing.Size(740, 460);
                this.tabOptions.TabIndex = 0;

                //
                // tpgGeneral
                //
                this.tpgGeneral.AutoScroll = true;
                this.tpgGeneral.Controls.Add(this.grpApplicationBehaviour);
                this.tpgGeneral.Controls.Add(this.grpApplicationDefaults);
                this.tpgGeneral.Name = "tpgGeneral";
                this.tpgGeneral.Padding = new System.Windows.Forms.Padding(8);
                this.tpgGeneral.Text = "General";
                this.tpgGeneral.UseVisualStyleBackColor = true;

                //
                // grpApplicationBehaviour
                //
                this.grpApplicationBehaviour.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Left |
                    System.Windows.Forms.AnchorStyles.Right));
                this.grpApplicationBehaviour.Controls.Add(this.chkConfirmExit);
                this.grpApplicationBehaviour.Controls.Add(this.chkConfirmDestructiveOperations);
                this.grpApplicationBehaviour.Controls.Add(this.chkShowResourceToolTips);
                this.grpApplicationBehaviour.Controls.Add(this.chkRememberWindowPositions);
                this.grpApplicationBehaviour.Controls.Add(this.chkRememberWorkspaceLayout);
                this.grpApplicationBehaviour.Controls.Add(this.chkCheckForUpdates);
                this.grpApplicationBehaviour.Location = new System.Drawing.Point(12, 12);
                this.grpApplicationBehaviour.Name = "grpApplicationBehaviour";
                this.grpApplicationBehaviour.Size = new System.Drawing.Size(700, 180);
                this.grpApplicationBehaviour.TabIndex = 0;
                this.grpApplicationBehaviour.TabStop = false;
                this.grpApplicationBehaviour.Text = "Application Behaviour";

                this.chkConfirmExit.AutoSize = true;
                this.chkConfirmExit.Checked = true;
                this.chkConfirmExit.Location = new System.Drawing.Point(12, 24);
                this.chkConfirmExit.Name = "chkConfirmExit";
                this.chkConfirmExit.TabIndex = 0;
                this.chkConfirmExit.Text = "Confirm before closing Odyssey Desktop";

                this.chkConfirmDestructiveOperations.AutoSize = true;
                this.chkConfirmDestructiveOperations.Checked = true;
                this.chkConfirmDestructiveOperations.Location = new System.Drawing.Point(12, 48);
                this.chkConfirmDestructiveOperations.Name = "chkConfirmDestructiveOperations";
                this.chkConfirmDestructiveOperations.TabIndex = 1;
                this.chkConfirmDestructiveOperations.Text = "Confirm destructive operations";

                this.chkShowResourceToolTips.AutoSize = true;
                this.chkShowResourceToolTips.Checked = true;
                this.chkShowResourceToolTips.Location = new System.Drawing.Point(12, 72);
                this.chkShowResourceToolTips.Name = "chkShowResourceToolTips";
                this.chkShowResourceToolTips.TabIndex = 2;
                this.chkShowResourceToolTips.Text = "Show resource tooltips";

                this.chkRememberWindowPositions.AutoSize = true;
                this.chkRememberWindowPositions.Checked = true;
                this.chkRememberWindowPositions.Location = new System.Drawing.Point(12, 96);
                this.chkRememberWindowPositions.Name = "chkRememberWindowPositions";
                this.chkRememberWindowPositions.TabIndex = 3;
                this.chkRememberWindowPositions.Text = "Remember window positions and sizes";

                this.chkRememberWorkspaceLayout.AutoSize = true;
                this.chkRememberWorkspaceLayout.Checked = true;
                this.chkRememberWorkspaceLayout.Location = new System.Drawing.Point(12, 120);
                this.chkRememberWorkspaceLayout.Name = "chkRememberWorkspaceLayout";
                this.chkRememberWorkspaceLayout.TabIndex = 4;
                this.chkRememberWorkspaceLayout.Text = "Remember workspace layout";

                this.chkCheckForUpdates.AutoSize = true;
                this.chkCheckForUpdates.Location = new System.Drawing.Point(12, 144);
                this.chkCheckForUpdates.Name = "chkCheckForUpdates";
                this.chkCheckForUpdates.TabIndex = 5;
                this.chkCheckForUpdates.Text = "Check for application updates on startup";

                //
                // grpApplicationDefaults
                //
                this.grpApplicationDefaults.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Left |
                    System.Windows.Forms.AnchorStyles.Right));
                this.grpApplicationDefaults.Controls.Add(this.lblDefaultGame);
                this.grpApplicationDefaults.Controls.Add(this.cboDefaultGame);
                this.grpApplicationDefaults.Controls.Add(this.lblRecentItemsLimit);
                this.grpApplicationDefaults.Controls.Add(this.nudRecentItemsLimit);
                this.grpApplicationDefaults.Location = new System.Drawing.Point(12, 204);
                this.grpApplicationDefaults.Name = "grpApplicationDefaults";
                this.grpApplicationDefaults.Size = new System.Drawing.Size(700, 100);
                this.grpApplicationDefaults.TabIndex = 1;
                this.grpApplicationDefaults.TabStop = false;
                this.grpApplicationDefaults.Text = "Application Defaults";

                this.lblDefaultGame.AutoSize = true;
                this.lblDefaultGame.Location = new System.Drawing.Point(12, 27);
                this.lblDefaultGame.Name = "lblDefaultGame";
                this.lblDefaultGame.Text = "Default game:";

                this.cboDefaultGame.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Left |
                    System.Windows.Forms.AnchorStyles.Right));
                this.cboDefaultGame.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
                this.cboDefaultGame.Items.AddRange(new object[] {
                "Use active game installation",
                "Star Wars: Knights of the Old Republic",
                "Star Wars: Knights of the Old Republic II - The Sith Lords"});
                this.cboDefaultGame.Location = new System.Drawing.Point(170, 24);
                this.cboDefaultGame.Name = "cboDefaultGame";
                this.cboDefaultGame.Size = new System.Drawing.Size(518, 21);
                this.cboDefaultGame.TabIndex = 0;

                this.lblRecentItemsLimit.AutoSize = true;
                this.lblRecentItemsLimit.Location = new System.Drawing.Point(12, 62);
                this.lblRecentItemsLimit.Name = "lblRecentItemsLimit";
                this.lblRecentItemsLimit.Text = "Recent items limit:";

                this.nudRecentItemsLimit.Location = new System.Drawing.Point(170, 59);
                this.nudRecentItemsLimit.Maximum = 100;
                this.nudRecentItemsLimit.Name = "nudRecentItemsLimit";
                this.nudRecentItemsLimit.Size = new System.Drawing.Size(90, 20);
                this.nudRecentItemsLimit.TabIndex = 1;
                this.nudRecentItemsLimit.Value = 20;

                //
                // tpgAppearance
                //
                this.tpgAppearance.AutoScroll = true;
                this.tpgAppearance.Controls.Add(this.grpAppearance);
                this.tpgAppearance.Name = "tpgAppearance";
                this.tpgAppearance.Text = "Appearance";
                this.tpgAppearance.UseVisualStyleBackColor = true;

                //
                // grpAppearance
                //
                this.grpAppearance.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Left |
                    System.Windows.Forms.AnchorStyles.Right));
                this.grpAppearance.Controls.Add(this.lblApplicationTheme);
                this.grpAppearance.Controls.Add(this.cboApplicationTheme);
                this.grpAppearance.Controls.Add(this.lblApplicationFont);
                this.grpAppearance.Controls.Add(this.txtApplicationFont);
                this.grpAppearance.Controls.Add(this.btnApplicationFont);
                this.grpAppearance.Controls.Add(this.chkShowMainToolbar);
                this.grpAppearance.Controls.Add(this.chkShowStatusBar);
                this.grpAppearance.Controls.Add(this.chkShowResourceIcons);
                this.grpAppearance.Controls.Add(this.chkShowDocumentIcons);
                this.grpAppearance.Location = new System.Drawing.Point(12, 12);
                this.grpAppearance.Name = "grpAppearance";
                this.grpAppearance.Size = new System.Drawing.Size(700, 210);
                this.grpAppearance.TabStop = false;
                this.grpAppearance.Text = "Application Appearance";

                this.lblApplicationTheme.AutoSize = true;
                this.lblApplicationTheme.Location = new System.Drawing.Point(12, 27);
                this.lblApplicationTheme.Name = "lblApplicationTheme";
                this.lblApplicationTheme.Text = "Application theme:";

                this.cboApplicationTheme.DropDownStyle =
                    System.Windows.Forms.ComboBoxStyle.DropDownList;
                this.cboApplicationTheme.Items.AddRange(new object[] {
                "Windows Default",
                "Odyssey Light",
                "Odyssey Dark",
                "High Contrast"});
                this.cboApplicationTheme.Location = new System.Drawing.Point(170, 24);
                this.cboApplicationTheme.Name = "cboApplicationTheme";
                this.cboApplicationTheme.Size = new System.Drawing.Size(300, 21);
                this.cboApplicationTheme.TabIndex = 0;

                this.lblApplicationFont.AutoSize = true;
                this.lblApplicationFont.Location = new System.Drawing.Point(12, 61);
                this.lblApplicationFont.Name = "lblApplicationFont";
                this.lblApplicationFont.Text = "Application font:";

                this.txtApplicationFont.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Left |
                    System.Windows.Forms.AnchorStyles.Right));
                this.txtApplicationFont.Location = new System.Drawing.Point(170, 58);
                this.txtApplicationFont.Name = "txtApplicationFont";
                this.txtApplicationFont.ReadOnly = true;
                this.txtApplicationFont.Size = new System.Drawing.Size(410, 20);
                this.txtApplicationFont.Text = "Microsoft Sans Serif, 8.25pt";
                this.txtApplicationFont.TabIndex = 1;

                this.btnApplicationFont.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Right));
                this.btnApplicationFont.Location = new System.Drawing.Point(588, 56);
                this.btnApplicationFont.Name = "btnApplicationFont";
                this.btnApplicationFont.Size = new System.Drawing.Size(100, 24);
                this.btnApplicationFont.Text = "Select Font...";
                this.btnApplicationFont.TabIndex = 2;

                this.chkShowMainToolbar.AutoSize = true;
                this.chkShowMainToolbar.Checked = true;
                this.chkShowMainToolbar.Location = new System.Drawing.Point(12, 94);
                this.chkShowMainToolbar.Name = "chkShowMainToolbar";
                this.chkShowMainToolbar.Text = "Show main toolbar";
                this.chkShowMainToolbar.TabIndex = 3;

                this.chkShowStatusBar.AutoSize = true;
                this.chkShowStatusBar.Checked = true;
                this.chkShowStatusBar.Location = new System.Drawing.Point(12, 118);
                this.chkShowStatusBar.Name = "chkShowStatusBar";
                this.chkShowStatusBar.Text = "Show status bar";
                this.chkShowStatusBar.TabIndex = 4;

                this.chkShowResourceIcons.AutoSize = true;
                this.chkShowResourceIcons.Checked = true;
                this.chkShowResourceIcons.Location = new System.Drawing.Point(12, 142);
                this.chkShowResourceIcons.Name = "chkShowResourceIcons";
                this.chkShowResourceIcons.Text = "Show resource type icons";
                this.chkShowResourceIcons.TabIndex = 5;

                this.chkShowDocumentIcons.AutoSize = true;
                this.chkShowDocumentIcons.Checked = true;
                this.chkShowDocumentIcons.Location = new System.Drawing.Point(12, 166);
                this.chkShowDocumentIcons.Name = "chkShowDocumentIcons";
                this.chkShowDocumentIcons.Text = "Show document tab icons";
                this.chkShowDocumentIcons.TabIndex = 6;

                //
                // tpgStartup
                //
                this.tpgStartup.AutoScroll = true;
                this.tpgStartup.Controls.Add(this.grpStartup);
                this.tpgStartup.Controls.Add(this.grpRecovery);
                this.tpgStartup.Name = "tpgStartup";
                this.tpgStartup.Text = "Startup and Recovery";
                this.tpgStartup.UseVisualStyleBackColor = true;

                //
                // grpStartup
                //
                this.grpStartup.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Left |
                    System.Windows.Forms.AnchorStyles.Right));
                this.grpStartup.Controls.Add(this.lblStartupAction);
                this.grpStartup.Controls.Add(this.cboStartupAction);
                this.grpStartup.Controls.Add(this.chkRestoreOpenDocuments);
                this.grpStartup.Controls.Add(this.chkValidateInstallations);
                this.grpStartup.Controls.Add(this.chkInitialiseSDKOnStartup);
                this.grpStartup.Location = new System.Drawing.Point(12, 12);
                this.grpStartup.Name = "grpStartup";
                this.grpStartup.Size = new System.Drawing.Size(700, 144);
                this.grpStartup.TabStop = false;
                this.grpStartup.Text = "Startup Behaviour";

                this.lblStartupAction.AutoSize = true;
                this.lblStartupAction.Location = new System.Drawing.Point(12, 27);
                this.lblStartupAction.Name = "lblStartupAction";
                this.lblStartupAction.Text = "On startup:";

                this.cboStartupAction.DropDownStyle =
                    System.Windows.Forms.ComboBoxStyle.DropDownList;
                this.cboStartupAction.Items.AddRange(new object[] {
                "Show Start Page",
                "Open Last Project",
                "Show Open Project Dialogue",
                "Show Empty Workspace"});
                this.cboStartupAction.Location = new System.Drawing.Point(170, 24);
                this.cboStartupAction.Name = "cboStartupAction";
                this.cboStartupAction.Size = new System.Drawing.Size(300, 21);
                this.cboStartupAction.TabIndex = 0;

                this.chkRestoreOpenDocuments.AutoSize = true;
                this.chkRestoreOpenDocuments.Checked = true;
                this.chkRestoreOpenDocuments.Location = new System.Drawing.Point(12, 60);
                this.chkRestoreOpenDocuments.Name = "chkRestoreOpenDocuments";
                this.chkRestoreOpenDocuments.Text = "Restore previously opened documents";
                this.chkRestoreOpenDocuments.TabIndex = 1;

                this.chkValidateInstallations.AutoSize = true;
                this.chkValidateInstallations.Checked = true;
                this.chkValidateInstallations.Location = new System.Drawing.Point(12, 84);
                this.chkValidateInstallations.Name = "chkValidateInstallations";
                this.chkValidateInstallations.Text = "Validate registered game installations";
                this.chkValidateInstallations.TabIndex = 2;

                this.chkInitialiseSDKOnStartup.AutoSize = true;
                this.chkInitialiseSDKOnStartup.Checked = true;
                this.chkInitialiseSDKOnStartup.Location = new System.Drawing.Point(12, 108);
                this.chkInitialiseSDKOnStartup.Name = "chkInitialiseSDKOnStartup";
                this.chkInitialiseSDKOnStartup.Text = "Initialise Odyssey SDK on startup";
                this.chkInitialiseSDKOnStartup.TabIndex = 3;

                //
                // grpRecovery
                //
                this.grpRecovery.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Left |
                    System.Windows.Forms.AnchorStyles.Right));
                this.grpRecovery.Controls.Add(this.chkEnableAutoSave);
                this.grpRecovery.Controls.Add(this.lblAutoSaveInterval);
                this.grpRecovery.Controls.Add(this.nudAutoSaveInterval);
                this.grpRecovery.Controls.Add(this.lblAutoSaveUnit);
                this.grpRecovery.Controls.Add(this.chkEnableCrashRecovery);
                this.grpRecovery.Controls.Add(this.lblRecoveryDirectory);
                this.grpRecovery.Controls.Add(this.txtRecoveryDirectory);
                this.grpRecovery.Controls.Add(this.btnBrowseRecoveryDirectory);
                this.grpRecovery.Location = new System.Drawing.Point(12, 168);
                this.grpRecovery.Name = "grpRecovery";
                this.grpRecovery.Size = new System.Drawing.Size(700, 160);
                this.grpRecovery.TabIndex = 1;
                this.grpRecovery.TabStop = false;
                this.grpRecovery.Text = "Automatic Save and Recovery";

                this.chkEnableAutoSave.AutoSize = true;
                this.chkEnableAutoSave.Checked = true;
                this.chkEnableAutoSave.Location = new System.Drawing.Point(12, 24);
                this.chkEnableAutoSave.Name = "chkEnableAutoSave";
                this.chkEnableAutoSave.Text = "Enable automatic recovery saves";
                this.chkEnableAutoSave.TabIndex = 0;

                this.lblAutoSaveInterval.AutoSize = true;
                this.lblAutoSaveInterval.Location = new System.Drawing.Point(12, 53);
                this.lblAutoSaveInterval.Name = "lblAutoSaveInterval";
                this.lblAutoSaveInterval.Text = "Save interval:";

                this.nudAutoSaveInterval.Location = new System.Drawing.Point(170, 50);
                this.nudAutoSaveInterval.Minimum = 1;
                this.nudAutoSaveInterval.Maximum = 120;
                this.nudAutoSaveInterval.Name = "nudAutoSaveInterval";
                this.nudAutoSaveInterval.Size = new System.Drawing.Size(80, 20);
                this.nudAutoSaveInterval.Value = 5;
                this.nudAutoSaveInterval.TabIndex = 1;

                this.lblAutoSaveUnit.AutoSize = true;
                this.lblAutoSaveUnit.Location = new System.Drawing.Point(258, 53);
                this.lblAutoSaveUnit.Name = "lblAutoSaveUnit";
                this.lblAutoSaveUnit.Text = "minutes";

                this.chkEnableCrashRecovery.AutoSize = true;
                this.chkEnableCrashRecovery.Checked = true;
                this.chkEnableCrashRecovery.Location = new System.Drawing.Point(12, 82);
                this.chkEnableCrashRecovery.Name = "chkEnableCrashRecovery";
                this.chkEnableCrashRecovery.Text = "Enable recovery after unexpected shutdown";
                this.chkEnableCrashRecovery.TabIndex = 2;

                this.lblRecoveryDirectory.AutoSize = true;
                this.lblRecoveryDirectory.Location = new System.Drawing.Point(12, 117);
                this.lblRecoveryDirectory.Name = "lblRecoveryDirectory";
                this.lblRecoveryDirectory.Text = "Recovery directory:";

                this.txtRecoveryDirectory.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Left |
                    System.Windows.Forms.AnchorStyles.Right));
                this.txtRecoveryDirectory.Location = new System.Drawing.Point(170, 114);
                this.txtRecoveryDirectory.Name = "txtRecoveryDirectory";
                this.txtRecoveryDirectory.Size = new System.Drawing.Size(410, 20);
                this.txtRecoveryDirectory.TabIndex = 3;

                this.btnBrowseRecoveryDirectory.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Right));
                this.btnBrowseRecoveryDirectory.Location = new System.Drawing.Point(588, 112);
                this.btnBrowseRecoveryDirectory.Name = "btnBrowseRecoveryDirectory";
                this.btnBrowseRecoveryDirectory.Size = new System.Drawing.Size(100, 24);
                this.btnBrowseRecoveryDirectory.Text = "Browse...";
                this.btnBrowseRecoveryDirectory.TabIndex = 4;

                //
                // tpgProjects
                //
                this.tpgProjects.AutoScroll = true;
                this.tpgProjects.Controls.Add(this.grpProjectDirectories);
                this.tpgProjects.Controls.Add(this.grpProjectBehaviour);
                this.tpgProjects.Name = "tpgProjects";
                this.tpgProjects.Text = "Projects";
                this.tpgProjects.UseVisualStyleBackColor = true;

                //
                // grpProjectDirectories
                //
                this.grpProjectDirectories.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Left |
                    System.Windows.Forms.AnchorStyles.Right));
                this.grpProjectDirectories.Controls.Add(this.lblDefaultProjectDirectory);
                this.grpProjectDirectories.Controls.Add(this.txtDefaultProjectDirectory);
                this.grpProjectDirectories.Controls.Add(this.btnBrowseProjectDirectory);
                this.grpProjectDirectories.Controls.Add(this.lblDefaultBuildDirectory);
                this.grpProjectDirectories.Controls.Add(this.txtDefaultBuildDirectory);
                this.grpProjectDirectories.Controls.Add(this.btnBrowseBuildDirectory);
                this.grpProjectDirectories.Location = new System.Drawing.Point(12, 12);
                this.grpProjectDirectories.Name = "grpProjectDirectories";
                this.grpProjectDirectories.Size = new System.Drawing.Size(700, 104);
                this.grpProjectDirectories.TabStop = false;
                this.grpProjectDirectories.Text = "Default Directories";

                this.lblDefaultProjectDirectory.AutoSize = true;
                this.lblDefaultProjectDirectory.Location = new System.Drawing.Point(12, 27);
                this.lblDefaultProjectDirectory.Name = "lblDefaultProjectDirectory";
                this.lblDefaultProjectDirectory.Text = "Project directory:";

                this.txtDefaultProjectDirectory.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Left |
                    System.Windows.Forms.AnchorStyles.Right));
                this.txtDefaultProjectDirectory.Location = new System.Drawing.Point(170, 24);
                this.txtDefaultProjectDirectory.Name = "txtDefaultProjectDirectory";
                this.txtDefaultProjectDirectory.Size = new System.Drawing.Size(410, 20);
                this.txtDefaultProjectDirectory.TabIndex = 0;

                this.btnBrowseProjectDirectory.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Right));
                this.btnBrowseProjectDirectory.Location = new System.Drawing.Point(588, 22);
                this.btnBrowseProjectDirectory.Name = "btnBrowseProjectDirectory";
                this.btnBrowseProjectDirectory.Size = new System.Drawing.Size(100, 24);
                this.btnBrowseProjectDirectory.Text = "Browse...";
                this.btnBrowseProjectDirectory.TabIndex = 1;

                this.lblDefaultBuildDirectory.AutoSize = true;
                this.lblDefaultBuildDirectory.Location = new System.Drawing.Point(12, 61);
                this.lblDefaultBuildDirectory.Name = "lblDefaultBuildDirectory";
                this.lblDefaultBuildDirectory.Text = "Build directory:";

                this.txtDefaultBuildDirectory.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Left |
                    System.Windows.Forms.AnchorStyles.Right));
                this.txtDefaultBuildDirectory.Location = new System.Drawing.Point(170, 58);
                this.txtDefaultBuildDirectory.Name = "txtDefaultBuildDirectory";
                this.txtDefaultBuildDirectory.Size = new System.Drawing.Size(410, 20);
                this.txtDefaultBuildDirectory.TabIndex = 2;

                this.btnBrowseBuildDirectory.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Right));
                this.btnBrowseBuildDirectory.Location = new System.Drawing.Point(588, 56);
                this.btnBrowseBuildDirectory.Name = "btnBrowseBuildDirectory";
                this.btnBrowseBuildDirectory.Size = new System.Drawing.Size(100, 24);
                this.btnBrowseBuildDirectory.Text = "Browse...";
                this.btnBrowseBuildDirectory.TabIndex = 3;

                //
                // grpProjectBehaviour
                //
                this.grpProjectBehaviour.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Left |
                    System.Windows.Forms.AnchorStyles.Right));
                this.grpProjectBehaviour.Controls.Add(this.chkCreateProjectDirectories);
                this.grpProjectBehaviour.Controls.Add(this.chkCreateStandardFolders);
                this.grpProjectBehaviour.Controls.Add(this.chkBackupProjectFiles);
                this.grpProjectBehaviour.Controls.Add(this.chkValidateBeforeBuild);
                this.grpProjectBehaviour.Controls.Add(this.lblProjectBackupLimit);
                this.grpProjectBehaviour.Controls.Add(this.nudProjectBackupLimit);
                this.grpProjectBehaviour.Location = new System.Drawing.Point(12, 128);
                this.grpProjectBehaviour.Name = "grpProjectBehaviour";
                this.grpProjectBehaviour.Size = new System.Drawing.Size(700, 166);
                this.grpProjectBehaviour.TabIndex = 1;
                this.grpProjectBehaviour.TabStop = false;
                this.grpProjectBehaviour.Text = "Project Behaviour";

                this.chkCreateProjectDirectories.AutoSize = true;
                this.chkCreateProjectDirectories.Checked = true;
                this.chkCreateProjectDirectories.Location = new System.Drawing.Point(12, 24);
                this.chkCreateProjectDirectories.Name = "chkCreateProjectDirectories";
                this.chkCreateProjectDirectories.Text = "Create separate project directories";
                this.chkCreateProjectDirectories.TabIndex = 0;

                this.chkCreateStandardFolders.AutoSize = true;
                this.chkCreateStandardFolders.Checked = true;
                this.chkCreateStandardFolders.Location = new System.Drawing.Point(12, 48);
                this.chkCreateStandardFolders.Name = "chkCreateStandardFolders";
                this.chkCreateStandardFolders.Text = "Create standard project resource folders";
                this.chkCreateStandardFolders.TabIndex = 1;

                this.chkBackupProjectFiles.AutoSize = true;
                this.chkBackupProjectFiles.Checked = true;
                this.chkBackupProjectFiles.Location = new System.Drawing.Point(12, 72);
                this.chkBackupProjectFiles.Name = "chkBackupProjectFiles";
                this.chkBackupProjectFiles.Text = "Create backups when saving projects";
                this.chkBackupProjectFiles.TabIndex = 2;

                this.chkValidateBeforeBuild.AutoSize = true;
                this.chkValidateBeforeBuild.Checked = true;
                this.chkValidateBeforeBuild.Location = new System.Drawing.Point(12, 96);
                this.chkValidateBeforeBuild.Name = "chkValidateBeforeBuild";
                this.chkValidateBeforeBuild.Text = "Validate project resources before building";
                this.chkValidateBeforeBuild.TabIndex = 3;

                this.lblProjectBackupLimit.AutoSize = true;
                this.lblProjectBackupLimit.Location = new System.Drawing.Point(12, 131);
                this.lblProjectBackupLimit.Name = "lblProjectBackupLimit";
                this.lblProjectBackupLimit.Text = "Maximum backups:";

                this.nudProjectBackupLimit.Location = new System.Drawing.Point(170, 128);
                this.nudProjectBackupLimit.Minimum = 1;
                this.nudProjectBackupLimit.Maximum = 100;
                this.nudProjectBackupLimit.Name = "nudProjectBackupLimit";
                this.nudProjectBackupLimit.Size = new System.Drawing.Size(90, 20);
                this.nudProjectBackupLimit.Value = 10;
                this.nudProjectBackupLimit.TabIndex = 4;

                //
                // tpgResources
                //
                this.tpgResources.AutoScroll = true;
                this.tpgResources.Controls.Add(this.grpResourceIndexing);
                this.tpgResources.Controls.Add(this.grpResourceProtection);
                this.tpgResources.Name = "tpgResources";
                this.tpgResources.Text = "Resources";
                this.tpgResources.UseVisualStyleBackColor = true;

                //
                // grpResourceIndexing
                //
                this.grpResourceIndexing.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Left |
                    System.Windows.Forms.AnchorStyles.Right));
                this.grpResourceIndexing.Controls.Add(this.chkIndexResourcesOnStartup);
                this.grpResourceIndexing.Controls.Add(this.chkIndexOverrideResources);
                this.grpResourceIndexing.Controls.Add(this.chkIndexModuleResources);
                this.grpResourceIndexing.Controls.Add(this.chkIncludeDuplicateResources);
                this.grpResourceIndexing.Controls.Add(this.chkEnableResourceCache);
                this.grpResourceIndexing.Controls.Add(this.lblResourceCacheSize);
                this.grpResourceIndexing.Controls.Add(this.nudResourceCacheSize);
                this.grpResourceIndexing.Controls.Add(this.lblResourceCacheUnit);
                this.grpResourceIndexing.Controls.Add(this.btnClearResourceCache);
                this.grpResourceIndexing.Location = new System.Drawing.Point(12, 12);
                this.grpResourceIndexing.Name = "grpResourceIndexing";
                this.grpResourceIndexing.Size = new System.Drawing.Size(700, 198);
                this.grpResourceIndexing.TabStop = false;
                this.grpResourceIndexing.Text = "Resource Indexing and Caching";

                this.chkIndexResourcesOnStartup.AutoSize = true;
                this.chkIndexResourcesOnStartup.Checked = true;
                this.chkIndexResourcesOnStartup.Location = new System.Drawing.Point(12, 24);
                this.chkIndexResourcesOnStartup.Name = "chkIndexResourcesOnStartup";
                this.chkIndexResourcesOnStartup.Text = "Index active game resources on startup";
                this.chkIndexResourcesOnStartup.TabIndex = 0;

                this.chkIndexOverrideResources.AutoSize = true;
                this.chkIndexOverrideResources.Checked = true;
                this.chkIndexOverrideResources.Location = new System.Drawing.Point(12, 48);
                this.chkIndexOverrideResources.Name = "chkIndexOverrideResources";
                this.chkIndexOverrideResources.Text = "Include override resources in the index";
                this.chkIndexOverrideResources.TabIndex = 1;

                this.chkIndexModuleResources.AutoSize = true;
                this.chkIndexModuleResources.Checked = true;
                this.chkIndexModuleResources.Location = new System.Drawing.Point(12, 72);
                this.chkIndexModuleResources.Name = "chkIndexModuleResources";
                this.chkIndexModuleResources.Text = "Include module resources in the index";
                this.chkIndexModuleResources.TabIndex = 2;

                this.chkIncludeDuplicateResources.AutoSize = true;
                this.chkIncludeDuplicateResources.Checked = true;
                this.chkIncludeDuplicateResources.Location = new System.Drawing.Point(12, 96);
                this.chkIncludeDuplicateResources.Name = "chkIncludeDuplicateResources";
                this.chkIncludeDuplicateResources.Text = "Retain duplicate resource source entries";
                this.chkIncludeDuplicateResources.TabIndex = 3;

                this.chkEnableResourceCache.AutoSize = true;
                this.chkEnableResourceCache.Checked = true;
                this.chkEnableResourceCache.Location = new System.Drawing.Point(12, 120);
                this.chkEnableResourceCache.Name = "chkEnableResourceCache";
                this.chkEnableResourceCache.Text = "Enable resource caching";
                this.chkEnableResourceCache.TabIndex = 4;

                this.lblResourceCacheSize.AutoSize = true;
                this.lblResourceCacheSize.Location = new System.Drawing.Point(12, 159);
                this.lblResourceCacheSize.Name = "lblResourceCacheSize";
                this.lblResourceCacheSize.Text = "Maximum cache size:";

                this.nudResourceCacheSize.Location = new System.Drawing.Point(170, 156);
                this.nudResourceCacheSize.Minimum = 16;
                this.nudResourceCacheSize.Maximum = 4096;
                this.nudResourceCacheSize.Increment = 16;
                this.nudResourceCacheSize.Name = "nudResourceCacheSize";
                this.nudResourceCacheSize.Size = new System.Drawing.Size(90, 20);
                this.nudResourceCacheSize.Value = 256;
                this.nudResourceCacheSize.TabIndex = 5;

                this.lblResourceCacheUnit.AutoSize = true;
                this.lblResourceCacheUnit.Location = new System.Drawing.Point(268, 159);
                this.lblResourceCacheUnit.Name = "lblResourceCacheUnit";
                this.lblResourceCacheUnit.Text = "MB";

                this.btnClearResourceCache.Location = new System.Drawing.Point(320, 153);
                this.btnClearResourceCache.Name = "btnClearResourceCache";
                this.btnClearResourceCache.Size = new System.Drawing.Size(140, 26);
                this.btnClearResourceCache.Text = "Clear Resource Cache";
                this.btnClearResourceCache.TabIndex = 6;

                //
                // grpResourceProtection
                //
                this.grpResourceProtection.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Left |
                    System.Windows.Forms.AnchorStyles.Right));
                this.grpResourceProtection.Controls.Add(this.chkProtectOriginalResources);
                this.grpResourceProtection.Controls.Add(this.chkBackupOverwrittenResources);
                this.grpResourceProtection.Controls.Add(this.chkValidateImportedResources);
                this.grpResourceProtection.Controls.Add(this.lblResourceConflictAction);
                this.grpResourceProtection.Controls.Add(this.cboResourceConflictAction);
                this.grpResourceProtection.Location = new System.Drawing.Point(12, 222);
                this.grpResourceProtection.Name = "grpResourceProtection";
                this.grpResourceProtection.Size = new System.Drawing.Size(700, 138);
                this.grpResourceProtection.TabIndex = 1;
                this.grpResourceProtection.TabStop = false;
                this.grpResourceProtection.Text = "Resource Protection";

                this.chkProtectOriginalResources.AutoSize = true;
                this.chkProtectOriginalResources.Checked = true;
                this.chkProtectOriginalResources.Location = new System.Drawing.Point(12, 24);
                this.chkProtectOriginalResources.Name = "chkProtectOriginalResources";
                this.chkProtectOriginalResources.Text = "Protect original game resources from modification";
                this.chkProtectOriginalResources.TabIndex = 0;

                this.chkBackupOverwrittenResources.AutoSize = true;
                this.chkBackupOverwrittenResources.Checked = true;
                this.chkBackupOverwrittenResources.Location = new System.Drawing.Point(12, 48);
                this.chkBackupOverwrittenResources.Name = "chkBackupOverwrittenResources";
                this.chkBackupOverwrittenResources.Text = "Back up resources before overwriting";
                this.chkBackupOverwrittenResources.TabIndex = 1;

                this.chkValidateImportedResources.AutoSize = true;
                this.chkValidateImportedResources.Checked = true;
                this.chkValidateImportedResources.Location = new System.Drawing.Point(12, 72);
                this.chkValidateImportedResources.Name = "chkValidateImportedResources";
                this.chkValidateImportedResources.Text = "Validate imported resources";
                this.chkValidateImportedResources.TabIndex = 2;

                this.lblResourceConflictAction.AutoSize = true;
                this.lblResourceConflictAction.Location = new System.Drawing.Point(12, 107);
                this.lblResourceConflictAction.Name = "lblResourceConflictAction";
                this.lblResourceConflictAction.Text = "Resource conflicts:";

                this.cboResourceConflictAction.DropDownStyle =
                    System.Windows.Forms.ComboBoxStyle.DropDownList;
                this.cboResourceConflictAction.Items.AddRange(new object[] {
                "Ask before replacing",
                "Skip existing resources",
                "Replace existing resources",
                "Abort operation"});
                this.cboResourceConflictAction.Location = new System.Drawing.Point(170, 104);
                this.cboResourceConflictAction.Name = "cboResourceConflictAction";
                this.cboResourceConflictAction.Size = new System.Drawing.Size(300, 21);
                this.cboResourceConflictAction.TabIndex = 3;

                //
                // tpgEditors
                //
                this.tpgEditors.AutoScroll = true;
                this.tpgEditors.Controls.Add(this.grpEditorBehaviour);
                this.tpgEditors.Controls.Add(this.grpTextEditor);
                this.tpgEditors.Name = "tpgEditors";
                this.tpgEditors.Text = "Editors";
                this.tpgEditors.UseVisualStyleBackColor = true;

                //
                // grpEditorBehaviour
                //
                this.grpEditorBehaviour.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Left |
                    System.Windows.Forms.AnchorStyles.Right));
                this.grpEditorBehaviour.Controls.Add(this.chkValidateResourcesOnOpen);
                this.grpEditorBehaviour.Controls.Add(this.chkValidateResourcesOnSave);
                this.grpEditorBehaviour.Controls.Add(this.chkConfirmEditorClose);
                this.grpEditorBehaviour.Controls.Add(this.chkOpenGameResourcesReadOnly);
                this.grpEditorBehaviour.Controls.Add(this.chkEnableUndoHistory);
                this.grpEditorBehaviour.Controls.Add(this.lblUndoHistoryLimit);
                this.grpEditorBehaviour.Controls.Add(this.nudUndoHistoryLimit);
                this.grpEditorBehaviour.Location = new System.Drawing.Point(12, 12);
                this.grpEditorBehaviour.Name = "grpEditorBehaviour";
                this.grpEditorBehaviour.Size = new System.Drawing.Size(700, 184);
                this.grpEditorBehaviour.TabStop = false;
                this.grpEditorBehaviour.Text = "Editor Behaviour";

                this.chkValidateResourcesOnOpen.AutoSize = true;
                this.chkValidateResourcesOnOpen.Checked = true;
                this.chkValidateResourcesOnOpen.Location = new System.Drawing.Point(12, 24);
                this.chkValidateResourcesOnOpen.Name = "chkValidateResourcesOnOpen";
                this.chkValidateResourcesOnOpen.Text = "Validate resources when opening";
                this.chkValidateResourcesOnOpen.TabIndex = 0;

                this.chkValidateResourcesOnSave.AutoSize = true;
                this.chkValidateResourcesOnSave.Checked = true;
                this.chkValidateResourcesOnSave.Location = new System.Drawing.Point(12, 48);
                this.chkValidateResourcesOnSave.Name = "chkValidateResourcesOnSave";
                this.chkValidateResourcesOnSave.Text = "Validate resources before saving";
                this.chkValidateResourcesOnSave.TabIndex = 1;

                this.chkConfirmEditorClose.AutoSize = true;
                this.chkConfirmEditorClose.Checked = true;
                this.chkConfirmEditorClose.Location = new System.Drawing.Point(12, 72);
                this.chkConfirmEditorClose.Name = "chkConfirmEditorClose";
                this.chkConfirmEditorClose.Text = "Confirm before closing unsaved documents";
                this.chkConfirmEditorClose.TabIndex = 2;

                this.chkOpenGameResourcesReadOnly.AutoSize = true;
                this.chkOpenGameResourcesReadOnly.Checked = true;
                this.chkOpenGameResourcesReadOnly.Location = new System.Drawing.Point(12, 96);
                this.chkOpenGameResourcesReadOnly.Name = "chkOpenGameResourcesReadOnly";
                this.chkOpenGameResourcesReadOnly.Text = "Open original game resources in read-only mode";
                this.chkOpenGameResourcesReadOnly.TabIndex = 3;

                this.chkEnableUndoHistory.AutoSize = true;
                this.chkEnableUndoHistory.Checked = true;
                this.chkEnableUndoHistory.Location = new System.Drawing.Point(12, 120);
                this.chkEnableUndoHistory.Name = "chkEnableUndoHistory";
                this.chkEnableUndoHistory.Text = "Enable editor undo history";
                this.chkEnableUndoHistory.TabIndex = 4;

                this.lblUndoHistoryLimit.AutoSize = true;
                this.lblUndoHistoryLimit.Location = new System.Drawing.Point(12, 155);
                this.lblUndoHistoryLimit.Name = "lblUndoHistoryLimit";
                this.lblUndoHistoryLimit.Text = "Maximum undo operations:";

                this.nudUndoHistoryLimit.Location = new System.Drawing.Point(170, 152);
                this.nudUndoHistoryLimit.Minimum = 1;
                this.nudUndoHistoryLimit.Maximum = 10000;
                this.nudUndoHistoryLimit.Name = "nudUndoHistoryLimit";
                this.nudUndoHistoryLimit.Size = new System.Drawing.Size(90, 20);
                this.nudUndoHistoryLimit.Value = 100;
                this.nudUndoHistoryLimit.TabIndex = 5;

                //
                // grpTextEditor
                //
                this.grpTextEditor.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Left |
                    System.Windows.Forms.AnchorStyles.Right));
                this.grpTextEditor.Controls.Add(this.lblEditorFont);
                this.grpTextEditor.Controls.Add(this.txtEditorFont);
                this.grpTextEditor.Controls.Add(this.btnEditorFont);
                this.grpTextEditor.Controls.Add(this.chkShowLineNumbers);
                this.grpTextEditor.Controls.Add(this.chkEnableSyntaxHighlighting);
                this.grpTextEditor.Controls.Add(this.chkEnableWordWrap);
                this.grpTextEditor.Controls.Add(this.chkConvertTabsToSpaces);
                this.grpTextEditor.Controls.Add(this.lblEditorTabSize);
                this.grpTextEditor.Controls.Add(this.nudEditorTabSize);
                this.grpTextEditor.Location = new System.Drawing.Point(12, 208);
                this.grpTextEditor.Name = "grpTextEditor";
                this.grpTextEditor.Size = new System.Drawing.Size(700, 188);
                this.grpTextEditor.TabIndex = 1;
                this.grpTextEditor.TabStop = false;
                this.grpTextEditor.Text = "Text and Script Editors";

                this.lblEditorFont.AutoSize = true;
                this.lblEditorFont.Location = new System.Drawing.Point(12, 27);
                this.lblEditorFont.Name = "lblEditorFont";
                this.lblEditorFont.Text = "Editor font:";

                this.txtEditorFont.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Left |
                    System.Windows.Forms.AnchorStyles.Right));
                this.txtEditorFont.Location = new System.Drawing.Point(170, 24);
                this.txtEditorFont.Name = "txtEditorFont";
                this.txtEditorFont.ReadOnly = true;
                this.txtEditorFont.Size = new System.Drawing.Size(410, 20);
                this.txtEditorFont.Text = "Consolas, 10pt";
                this.txtEditorFont.TabIndex = 0;

                this.btnEditorFont.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Right));
                this.btnEditorFont.Location = new System.Drawing.Point(588, 22);
                this.btnEditorFont.Name = "btnEditorFont";
                this.btnEditorFont.Size = new System.Drawing.Size(100, 24);
                this.btnEditorFont.Text = "Select Font...";
                this.btnEditorFont.TabIndex = 1;

                this.chkShowLineNumbers.AutoSize = true;
                this.chkShowLineNumbers.Checked = true;
                this.chkShowLineNumbers.Location = new System.Drawing.Point(12, 58);
                this.chkShowLineNumbers.Name = "chkShowLineNumbers";
                this.chkShowLineNumbers.Text = "Show line numbers";
                this.chkShowLineNumbers.TabIndex = 2;

                this.chkEnableSyntaxHighlighting.AutoSize = true;
                this.chkEnableSyntaxHighlighting.Checked = true;
                this.chkEnableSyntaxHighlighting.Location = new System.Drawing.Point(12, 82);
                this.chkEnableSyntaxHighlighting.Name = "chkEnableSyntaxHighlighting";
                this.chkEnableSyntaxHighlighting.Text = "Enable syntax highlighting";
                this.chkEnableSyntaxHighlighting.TabIndex = 3;

                this.chkEnableWordWrap.AutoSize = true;
                this.chkEnableWordWrap.Location = new System.Drawing.Point(12, 106);
                this.chkEnableWordWrap.Name = "chkEnableWordWrap";
                this.chkEnableWordWrap.Text = "Enable word wrapping";
                this.chkEnableWordWrap.TabIndex = 4;

                this.chkConvertTabsToSpaces.AutoSize = true;
                this.chkConvertTabsToSpaces.Checked = true;
                this.chkConvertTabsToSpaces.Location = new System.Drawing.Point(12, 130);
                this.chkConvertTabsToSpaces.Name = "chkConvertTabsToSpaces";
                this.chkConvertTabsToSpaces.Text = "Convert tabs to spaces";
                this.chkConvertTabsToSpaces.TabIndex = 5;

                this.lblEditorTabSize.AutoSize = true;
                this.lblEditorTabSize.Location = new System.Drawing.Point(12, 159);
                this.lblEditorTabSize.Name = "lblEditorTabSize";
                this.lblEditorTabSize.Text = "Tab size:";

                this.nudEditorTabSize.Location = new System.Drawing.Point(170, 156);
                this.nudEditorTabSize.Minimum = 1;
                this.nudEditorTabSize.Maximum = 16;
                this.nudEditorTabSize.Name = "nudEditorTabSize";
                this.nudEditorTabSize.Size = new System.Drawing.Size(80, 20);
                this.nudEditorTabSize.Value = 4;
                this.nudEditorTabSize.TabIndex = 6;

                //
                // tpgCompiler
                //
                this.tpgCompiler.AutoScroll = true;
                this.tpgCompiler.Controls.Add(this.grpCompilerConfiguration);
                this.tpgCompiler.Controls.Add(this.grpCompilerIncludes);
                this.tpgCompiler.Name = "tpgCompiler";
                this.tpgCompiler.Text = "Script Compiler";
                this.tpgCompiler.UseVisualStyleBackColor = true;

                //
                // grpCompilerConfiguration
                //
                this.grpCompilerConfiguration.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Left |
                    System.Windows.Forms.AnchorStyles.Right));
                this.grpCompilerConfiguration.Controls.Add(this.lblCompilerExecutable);
                this.grpCompilerConfiguration.Controls.Add(this.txtCompilerExecutable);
                this.grpCompilerConfiguration.Controls.Add(this.btnBrowseCompiler);
                this.grpCompilerConfiguration.Controls.Add(this.lblCompilerTarget);
                this.grpCompilerConfiguration.Controls.Add(this.cboCompilerTarget);
                this.grpCompilerConfiguration.Controls.Add(this.lblCompilerArguments);
                this.grpCompilerConfiguration.Controls.Add(this.txtCompilerArguments);
                this.grpCompilerConfiguration.Controls.Add(this.chkGenerateDebugInformation);
                this.grpCompilerConfiguration.Controls.Add(this.chkEnableCompilerOptimisation);
                this.grpCompilerConfiguration.Controls.Add(this.chkTreatWarningsAsErrors);
                this.grpCompilerConfiguration.Location = new System.Drawing.Point(12, 12);
                this.grpCompilerConfiguration.Name = "grpCompilerConfiguration";
                this.grpCompilerConfiguration.Size = new System.Drawing.Size(700, 196);
                this.grpCompilerConfiguration.TabStop = false;
                this.grpCompilerConfiguration.Text = "Compiler Configuration";

                this.lblCompilerExecutable.AutoSize = true;
                this.lblCompilerExecutable.Location = new System.Drawing.Point(12, 27);
                this.lblCompilerExecutable.Name = "lblCompilerExecutable";
                this.lblCompilerExecutable.Text = "Compiler executable:";

                this.txtCompilerExecutable.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Left |
                    System.Windows.Forms.AnchorStyles.Right));
                this.txtCompilerExecutable.Location = new System.Drawing.Point(170, 24);
                this.txtCompilerExecutable.Name = "txtCompilerExecutable";
                this.txtCompilerExecutable.Size = new System.Drawing.Size(410, 20);
                this.txtCompilerExecutable.TabIndex = 0;

                this.btnBrowseCompiler.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Right));
                this.btnBrowseCompiler.Location = new System.Drawing.Point(588, 22);
                this.btnBrowseCompiler.Name = "btnBrowseCompiler";
                this.btnBrowseCompiler.Size = new System.Drawing.Size(100, 24);
                this.btnBrowseCompiler.Text = "Browse...";
                this.btnBrowseCompiler.TabIndex = 1;

                this.lblCompilerTarget.AutoSize = true;
                this.lblCompilerTarget.Location = new System.Drawing.Point(12, 59);
                this.lblCompilerTarget.Name = "lblCompilerTarget";
                this.lblCompilerTarget.Text = "Default target:";

                this.cboCompilerTarget.DropDownStyle =
                    System.Windows.Forms.ComboBoxStyle.DropDownList;
                this.cboCompilerTarget.Items.AddRange(new object[] {
                "Use active game",
                "Knights of the Old Republic",
                "Knights of the Old Republic II"});
                this.cboCompilerTarget.Location = new System.Drawing.Point(170, 56);
                this.cboCompilerTarget.Name = "cboCompilerTarget";
                this.cboCompilerTarget.Size = new System.Drawing.Size(300, 21);
                this.cboCompilerTarget.TabIndex = 2;

                this.lblCompilerArguments.AutoSize = true;
                this.lblCompilerArguments.Location = new System.Drawing.Point(12, 91);
                this.lblCompilerArguments.Name = "lblCompilerArguments";
                this.lblCompilerArguments.Text = "Additional arguments:";

                this.txtCompilerArguments.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Left |
                    System.Windows.Forms.AnchorStyles.Right));
                this.txtCompilerArguments.Location = new System.Drawing.Point(170, 88);
                this.txtCompilerArguments.Name = "txtCompilerArguments";
                this.txtCompilerArguments.Size = new System.Drawing.Size(518, 20);
                this.txtCompilerArguments.TabIndex = 3;

                this.chkGenerateDebugInformation.AutoSize = true;
                this.chkGenerateDebugInformation.Location = new System.Drawing.Point(12, 120);
                this.chkGenerateDebugInformation.Name = "chkGenerateDebugInformation";
                this.chkGenerateDebugInformation.Text = "Generate debug information when supported";
                this.chkGenerateDebugInformation.TabIndex = 4;

                this.chkEnableCompilerOptimisation.AutoSize = true;
                this.chkEnableCompilerOptimisation.Location = new System.Drawing.Point(12, 144);
                this.chkEnableCompilerOptimisation.Name = "chkEnableCompilerOptimisation";
                this.chkEnableCompilerOptimisation.Text = "Enable compiler optimisation when supported";
                this.chkEnableCompilerOptimisation.TabIndex = 5;

                this.chkTreatWarningsAsErrors.AutoSize = true;
                this.chkTreatWarningsAsErrors.Location = new System.Drawing.Point(12, 168);
                this.chkTreatWarningsAsErrors.Name = "chkTreatWarningsAsErrors";
                this.chkTreatWarningsAsErrors.Text = "Treat compiler warnings as errors";
                this.chkTreatWarningsAsErrors.TabIndex = 6;

                //
                // grpCompilerIncludes
                //
                this.grpCompilerIncludes.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Left |
                    System.Windows.Forms.AnchorStyles.Right));
                this.grpCompilerIncludes.Controls.Add(this.lstCompilerIncludes);
                this.grpCompilerIncludes.Controls.Add(this.btnAddCompilerInclude);
                this.grpCompilerIncludes.Controls.Add(this.btnRemoveCompilerInclude);
                this.grpCompilerIncludes.Controls.Add(this.btnMoveIncludeUp);
                this.grpCompilerIncludes.Controls.Add(this.btnMoveIncludeDown);
                this.grpCompilerIncludes.Location = new System.Drawing.Point(12, 220);
                this.grpCompilerIncludes.Name = "grpCompilerIncludes";
                this.grpCompilerIncludes.Size = new System.Drawing.Size(700, 166);
                this.grpCompilerIncludes.TabIndex = 1;
                this.grpCompilerIncludes.TabStop = false;
                this.grpCompilerIncludes.Text = "Include Search Directories";

                this.lstCompilerIncludes.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Left |
                    System.Windows.Forms.AnchorStyles.Right));
                this.lstCompilerIncludes.HorizontalScrollbar = true;
                this.lstCompilerIncludes.IntegralHeight = false;
                this.lstCompilerIncludes.Location = new System.Drawing.Point(12, 24);
                this.lstCompilerIncludes.Name = "lstCompilerIncludes";
                this.lstCompilerIncludes.Size = new System.Drawing.Size(560, 130);
                this.lstCompilerIncludes.TabIndex = 0;

                this.btnAddCompilerInclude.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Right));
                this.btnAddCompilerInclude.Location = new System.Drawing.Point(580, 24);
                this.btnAddCompilerInclude.Name = "btnAddCompilerInclude";
                this.btnAddCompilerInclude.Size = new System.Drawing.Size(108, 26);
                this.btnAddCompilerInclude.Text = "Add...";
                this.btnAddCompilerInclude.TabIndex = 1;

                this.btnRemoveCompilerInclude.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Right));
                this.btnRemoveCompilerInclude.Location = new System.Drawing.Point(580, 56);
                this.btnRemoveCompilerInclude.Name = "btnRemoveCompilerInclude";
                this.btnRemoveCompilerInclude.Size = new System.Drawing.Size(108, 26);
                this.btnRemoveCompilerInclude.Text = "Remove";
                this.btnRemoveCompilerInclude.TabIndex = 2;

                this.btnMoveIncludeUp.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Right));
                this.btnMoveIncludeUp.Location = new System.Drawing.Point(580, 88);
                this.btnMoveIncludeUp.Name = "btnMoveIncludeUp";
                this.btnMoveIncludeUp.Size = new System.Drawing.Size(108, 26);
                this.btnMoveIncludeUp.Text = "Move Up";
                this.btnMoveIncludeUp.TabIndex = 3;

                this.btnMoveIncludeDown.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Right));
                this.btnMoveIncludeDown.Location = new System.Drawing.Point(580, 120);
                this.btnMoveIncludeDown.Name = "btnMoveIncludeDown";
                this.btnMoveIncludeDown.Size = new System.Drawing.Size(108, 26);
                this.btnMoveIncludeDown.Text = "Move Down";
                this.btnMoveIncludeDown.TabIndex = 4;

                //
                // tpgSDK
                //
                this.tpgSDK.AutoScroll = true;
                this.tpgSDK.Controls.Add(this.grpSDKConfiguration);
                this.tpgSDK.Controls.Add(this.grpSDKInformation);
                this.tpgSDK.Name = "tpgSDK";
                this.tpgSDK.Text = "SDK";
                this.tpgSDK.UseVisualStyleBackColor = true;

                //
                // grpSDKConfiguration
                //
                this.grpSDKConfiguration.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Left |
                    System.Windows.Forms.AnchorStyles.Right));
                this.grpSDKConfiguration.Controls.Add(this.chkEnableSDK);
                this.grpSDKConfiguration.Controls.Add(this.chkDiscoverResourceProviders);
                this.grpSDKConfiguration.Controls.Add(this.chkDiscoverEditorProviders);
                this.grpSDKConfiguration.Controls.Add(this.chkValidateSDKDependencies);
                this.grpSDKConfiguration.Controls.Add(this.chkEnableStrictValidation);
                this.grpSDKConfiguration.Controls.Add(this.chkEnableCompatibilityMode);
                this.grpSDKConfiguration.Location = new System.Drawing.Point(12, 12);
                this.grpSDKConfiguration.Name = "grpSDKConfiguration";
                this.grpSDKConfiguration.Size = new System.Drawing.Size(700, 180);
                this.grpSDKConfiguration.TabStop = false;
                this.grpSDKConfiguration.Text = "Odyssey SDK Configuration";

                this.chkEnableSDK.AutoSize = true;
                this.chkEnableSDK.Checked = true;
                this.chkEnableSDK.Location = new System.Drawing.Point(12, 24);
                this.chkEnableSDK.Name = "chkEnableSDK";
                this.chkEnableSDK.Text = "Enable Odyssey SDK services";
                this.chkEnableSDK.TabIndex = 0;

                this.chkDiscoverResourceProviders.AutoSize = true;
                this.chkDiscoverResourceProviders.Checked = true;
                this.chkDiscoverResourceProviders.Location = new System.Drawing.Point(12, 48);
                this.chkDiscoverResourceProviders.Name = "chkDiscoverResourceProviders";
                this.chkDiscoverResourceProviders.Text = "Discover registered resource providers";
                this.chkDiscoverResourceProviders.TabIndex = 1;

                this.chkDiscoverEditorProviders.AutoSize = true;
                this.chkDiscoverEditorProviders.Checked = true;
                this.chkDiscoverEditorProviders.Location = new System.Drawing.Point(12, 72);
                this.chkDiscoverEditorProviders.Name = "chkDiscoverEditorProviders";
                this.chkDiscoverEditorProviders.Text = "Discover registered editor providers";
                this.chkDiscoverEditorProviders.TabIndex = 2;

                this.chkValidateSDKDependencies.AutoSize = true;
                this.chkValidateSDKDependencies.Checked = true;
                this.chkValidateSDKDependencies.Location = new System.Drawing.Point(12, 96);
                this.chkValidateSDKDependencies.Name = "chkValidateSDKDependencies";
                this.chkValidateSDKDependencies.Text = "Validate SDK dependencies during initialisation";
                this.chkValidateSDKDependencies.TabIndex = 3;

                this.chkEnableStrictValidation.AutoSize = true;
                this.chkEnableStrictValidation.Checked = true;
                this.chkEnableStrictValidation.Location = new System.Drawing.Point(12, 120);
                this.chkEnableStrictValidation.Name = "chkEnableStrictValidation";
                this.chkEnableStrictValidation.Text = "Enable strict resource format validation";
                this.chkEnableStrictValidation.TabIndex = 4;

                this.chkEnableCompatibilityMode.AutoSize = true;
                this.chkEnableCompatibilityMode.Location = new System.Drawing.Point(12, 144);
                this.chkEnableCompatibilityMode.Name = "chkEnableCompatibilityMode";
                this.chkEnableCompatibilityMode.Text = "Enable legacy resource compatibility mode";
                this.chkEnableCompatibilityMode.TabIndex = 5;

                //
                // grpSDKInformation
                //
                this.grpSDKInformation.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Left |
                    System.Windows.Forms.AnchorStyles.Right));
                this.grpSDKInformation.Controls.Add(this.lblSDKVersion);
                this.grpSDKInformation.Controls.Add(this.txtSDKVersion);
                this.grpSDKInformation.Controls.Add(this.lblSDKLocation);
                this.grpSDKInformation.Controls.Add(this.txtSDKLocation);
                this.grpSDKInformation.Controls.Add(this.btnInspectSDK);
                this.grpSDKInformation.Location = new System.Drawing.Point(12, 204);
                this.grpSDKInformation.Name = "grpSDKInformation";
                this.grpSDKInformation.Size = new System.Drawing.Size(700, 132);
                this.grpSDKInformation.TabIndex = 1;
                this.grpSDKInformation.TabStop = false;
                this.grpSDKInformation.Text = "SDK Information";

                this.lblSDKVersion.AutoSize = true;
                this.lblSDKVersion.Location = new System.Drawing.Point(12, 27);
                this.lblSDKVersion.Name = "lblSDKVersion";
                this.lblSDKVersion.Text = "SDK version:";

                this.txtSDKVersion.Location = new System.Drawing.Point(170, 24);
                this.txtSDKVersion.Name = "txtSDKVersion";
                this.txtSDKVersion.ReadOnly = true;
                this.txtSDKVersion.Size = new System.Drawing.Size(300, 20);
                this.txtSDKVersion.Text = "Not inspected";
                this.txtSDKVersion.TabIndex = 0;

                this.lblSDKLocation.AutoSize = true;
                this.lblSDKLocation.Location = new System.Drawing.Point(12, 59);
                this.lblSDKLocation.Name = "lblSDKLocation";
                this.lblSDKLocation.Text = "Assembly location:";

                this.txtSDKLocation.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Left |
                    System.Windows.Forms.AnchorStyles.Right));
                this.txtSDKLocation.Location = new System.Drawing.Point(170, 56);
                this.txtSDKLocation.Name = "txtSDKLocation";
                this.txtSDKLocation.ReadOnly = true;
                this.txtSDKLocation.Size = new System.Drawing.Size(518, 20);
                this.txtSDKLocation.TabIndex = 1;

                this.btnInspectSDK.Location = new System.Drawing.Point(170, 90);
                this.btnInspectSDK.Name = "btnInspectSDK";
                this.btnInspectSDK.Size = new System.Drawing.Size(170, 28);
                this.btnInspectSDK.Text = "Open SDK Diagnostics...";
                this.btnInspectSDK.TabIndex = 2;

                //
                // tpgTerminal
                //
                this.tpgTerminal.AutoScroll = true;
                this.tpgTerminal.Controls.Add(this.grpTerminalBehaviour);
                this.tpgTerminal.Controls.Add(this.grpTerminalAppearance);
                this.tpgTerminal.Name = "tpgTerminal";
                this.tpgTerminal.Text = "Terminal";
                this.tpgTerminal.UseVisualStyleBackColor = true;

                //
                // grpTerminalBehaviour
                //
                this.grpTerminalBehaviour.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Left |
                    System.Windows.Forms.AnchorStyles.Right));
                this.grpTerminalBehaviour.Controls.Add(this.chkEnableDeveloperTerminal);
                this.grpTerminalBehaviour.Controls.Add(this.chkEnableCommandHistory);
                this.grpTerminalBehaviour.Controls.Add(this.chkPersistCommandHistory);
                this.grpTerminalBehaviour.Controls.Add(this.chkEnableCommandAutoComplete);
                this.grpTerminalBehaviour.Controls.Add(this.chkShowTerminalTimeStamps);
                this.grpTerminalBehaviour.Controls.Add(this.chkConfirmDestructiveCommands);
                this.grpTerminalBehaviour.Controls.Add(this.lblTerminalHistoryLimit);
                this.grpTerminalBehaviour.Controls.Add(this.nudTerminalHistoryLimit);
                this.grpTerminalBehaviour.Controls.Add(this.lblTerminalOutputLimit);
                this.grpTerminalBehaviour.Controls.Add(this.nudTerminalOutputLimit);
                this.grpTerminalBehaviour.Location = new System.Drawing.Point(12, 12);
                this.grpTerminalBehaviour.Name = "grpTerminalBehaviour";
                this.grpTerminalBehaviour.Size = new System.Drawing.Size(700, 232);
                this.grpTerminalBehaviour.TabStop = false;
                this.grpTerminalBehaviour.Text = "Developer Terminal Behaviour";

                this.chkEnableDeveloperTerminal.AutoSize = true;
                this.chkEnableDeveloperTerminal.Checked = true;
                this.chkEnableDeveloperTerminal.Location = new System.Drawing.Point(12, 24);
                this.chkEnableDeveloperTerminal.Name = "chkEnableDeveloperTerminal";
                this.chkEnableDeveloperTerminal.Text = "Enable Developer Terminal";
                this.chkEnableDeveloperTerminal.TabIndex = 0;

                this.chkEnableCommandHistory.AutoSize = true;
                this.chkEnableCommandHistory.Checked = true;
                this.chkEnableCommandHistory.Location = new System.Drawing.Point(12, 48);
                this.chkEnableCommandHistory.Name = "chkEnableCommandHistory";
                this.chkEnableCommandHistory.Text = "Enable command history";
                this.chkEnableCommandHistory.TabIndex = 1;

                this.chkPersistCommandHistory.AutoSize = true;
                this.chkPersistCommandHistory.Location = new System.Drawing.Point(12, 72);
                this.chkPersistCommandHistory.Name = "chkPersistCommandHistory";
                this.chkPersistCommandHistory.Text = "Save command history between sessions";
                this.chkPersistCommandHistory.TabIndex = 2;

                this.chkEnableCommandAutoComplete.AutoSize = true;
                this.chkEnableCommandAutoComplete.Checked = true;
                this.chkEnableCommandAutoComplete.Location = new System.Drawing.Point(12, 96);
                this.chkEnableCommandAutoComplete.Name = "chkEnableCommandAutoComplete";
                this.chkEnableCommandAutoComplete.Text = "Enable command auto-completion";
                this.chkEnableCommandAutoComplete.TabIndex = 3;

                this.chkShowTerminalTimeStamps.AutoSize = true;
                this.chkShowTerminalTimeStamps.Checked = true;
                this.chkShowTerminalTimeStamps.Location = new System.Drawing.Point(12, 120);
                this.chkShowTerminalTimeStamps.Name = "chkShowTerminalTimeStamps";
                this.chkShowTerminalTimeStamps.Text = "Show timestamps in terminal output";
                this.chkShowTerminalTimeStamps.TabIndex = 4;

                this.chkConfirmDestructiveCommands.AutoSize = true;
                this.chkConfirmDestructiveCommands.Checked = true;
                this.chkConfirmDestructiveCommands.Location = new System.Drawing.Point(12, 144);
                this.chkConfirmDestructiveCommands.Name = "chkConfirmDestructiveCommands";
                this.chkConfirmDestructiveCommands.Text = "Require confirmation for destructive commands";
                this.chkConfirmDestructiveCommands.TabIndex = 5;

                this.lblTerminalHistoryLimit.AutoSize = true;
                this.lblTerminalHistoryLimit.Location = new System.Drawing.Point(12, 179);
                this.lblTerminalHistoryLimit.Name = "lblTerminalHistoryLimit";
                this.lblTerminalHistoryLimit.Text = "Command history limit:";

                this.nudTerminalHistoryLimit.Location = new System.Drawing.Point(170, 176);
                this.nudTerminalHistoryLimit.Minimum = 1;
                this.nudTerminalHistoryLimit.Maximum = 10000;
                this.nudTerminalHistoryLimit.Name = "nudTerminalHistoryLimit";
                this.nudTerminalHistoryLimit.Size = new System.Drawing.Size(100, 20);
                this.nudTerminalHistoryLimit.Value = 500;
                this.nudTerminalHistoryLimit.TabIndex = 6;

                this.lblTerminalOutputLimit.AutoSize = true;
                this.lblTerminalOutputLimit.Location = new System.Drawing.Point(12, 207);
                this.lblTerminalOutputLimit.Name = "lblTerminalOutputLimit";
                this.lblTerminalOutputLimit.Text = "Output line limit:";

                this.nudTerminalOutputLimit.Location = new System.Drawing.Point(170, 204);
                this.nudTerminalOutputLimit.Minimum = 100;
                this.nudTerminalOutputLimit.Maximum = 100000;
                this.nudTerminalOutputLimit.Increment = 100;
                this.nudTerminalOutputLimit.Name = "nudTerminalOutputLimit";
                this.nudTerminalOutputLimit.Size = new System.Drawing.Size(100, 20);
                this.nudTerminalOutputLimit.Value = 10000;
                this.nudTerminalOutputLimit.TabIndex = 7;

                //
                // grpTerminalAppearance
                //
                this.grpTerminalAppearance.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Left |
                    System.Windows.Forms.AnchorStyles.Right));
                this.grpTerminalAppearance.Controls.Add(this.lblTerminalFont);
                this.grpTerminalAppearance.Controls.Add(this.txtTerminalFont);
                this.grpTerminalAppearance.Controls.Add(this.btnTerminalFont);
                this.grpTerminalAppearance.Controls.Add(this.lblTerminalForeground);
                this.grpTerminalAppearance.Controls.Add(this.btnTerminalForeground);
                this.grpTerminalAppearance.Controls.Add(this.lblTerminalBackground);
                this.grpTerminalAppearance.Controls.Add(this.btnTerminalBackground);
                this.grpTerminalAppearance.Location = new System.Drawing.Point(12, 256);
                this.grpTerminalAppearance.Name = "grpTerminalAppearance";
                this.grpTerminalAppearance.Size = new System.Drawing.Size(700, 126);
                this.grpTerminalAppearance.TabIndex = 1;
                this.grpTerminalAppearance.TabStop = false;
                this.grpTerminalAppearance.Text = "Terminal Appearance";

                this.lblTerminalFont.AutoSize = true;
                this.lblTerminalFont.Location = new System.Drawing.Point(12, 27);
                this.lblTerminalFont.Name = "lblTerminalFont";
                this.lblTerminalFont.Text = "Terminal font:";

                this.txtTerminalFont.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Left |
                    System.Windows.Forms.AnchorStyles.Right));
                this.txtTerminalFont.Location = new System.Drawing.Point(170, 24);
                this.txtTerminalFont.Name = "txtTerminalFont";
                this.txtTerminalFont.ReadOnly = true;
                this.txtTerminalFont.Size = new System.Drawing.Size(410, 20);
                this.txtTerminalFont.Text = "Consolas, 10pt";
                this.txtTerminalFont.TabIndex = 0;

                this.btnTerminalFont.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Right));
                this.btnTerminalFont.Location = new System.Drawing.Point(588, 22);
                this.btnTerminalFont.Name = "btnTerminalFont";
                this.btnTerminalFont.Size = new System.Drawing.Size(100, 24);
                this.btnTerminalFont.Text = "Select Font...";
                this.btnTerminalFont.TabIndex = 1;

                this.lblTerminalForeground.AutoSize = true;
                this.lblTerminalForeground.Location = new System.Drawing.Point(12, 61);
                this.lblTerminalForeground.Name = "lblTerminalForeground";
                this.lblTerminalForeground.Text = "Foreground colour:";

                this.btnTerminalForeground.BackColor = System.Drawing.Color.Gainsboro;
                this.btnTerminalForeground.Location = new System.Drawing.Point(170, 56);
                this.btnTerminalForeground.Name = "btnTerminalForeground";
                this.btnTerminalForeground.Size = new System.Drawing.Size(100, 26);
                this.btnTerminalForeground.Text = "Select...";
                this.btnTerminalForeground.UseVisualStyleBackColor = false;
                this.btnTerminalForeground.TabIndex = 2;

                this.lblTerminalBackground.AutoSize = true;
                this.lblTerminalBackground.Location = new System.Drawing.Point(12, 95);
                this.lblTerminalBackground.Name = "lblTerminalBackground";
                this.lblTerminalBackground.Text = "Background colour:";

                this.btnTerminalBackground.BackColor = System.Drawing.Color.FromArgb(20, 20, 20);
                this.btnTerminalBackground.ForeColor = System.Drawing.Color.White;
                this.btnTerminalBackground.Location = new System.Drawing.Point(170, 90);
                this.btnTerminalBackground.Name = "btnTerminalBackground";
                this.btnTerminalBackground.Size = new System.Drawing.Size(100, 26);
                this.btnTerminalBackground.Text = "Select...";
                this.btnTerminalBackground.UseVisualStyleBackColor = false;
                this.btnTerminalBackground.TabIndex = 3;

                //
                // tpgMCP
                //
                this.tpgMCP.AutoScroll = true;
                this.tpgMCP.Controls.Add(this.grpMCPConfiguration);
                this.tpgMCP.Controls.Add(this.grpMCPPermissions);
                this.tpgMCP.Name = "tpgMCP";
                this.tpgMCP.Text = "MCP";
                this.tpgMCP.UseVisualStyleBackColor = true;

                //
                // grpMCPConfiguration
                //
                this.grpMCPConfiguration.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Left |
                    System.Windows.Forms.AnchorStyles.Right));
                this.grpMCPConfiguration.Controls.Add(this.chkEnableMCP);
                this.grpMCPConfiguration.Controls.Add(this.chkStartMCPAutomatically);
                this.grpMCPConfiguration.Controls.Add(this.lblMCPTransport);
                this.grpMCPConfiguration.Controls.Add(this.cboMCPTransport);
                this.grpMCPConfiguration.Controls.Add(this.lblMCPAddress);
                this.grpMCPConfiguration.Controls.Add(this.txtMCPAddress);
                this.grpMCPConfiguration.Controls.Add(this.lblMCPPort);
                this.grpMCPConfiguration.Controls.Add(this.nudMCPPort);
                this.grpMCPConfiguration.Controls.Add(this.chkRequireMCPAuthentication);
                this.grpMCPConfiguration.Location = new System.Drawing.Point(12, 12);
                this.grpMCPConfiguration.Name = "grpMCPConfiguration";
                this.grpMCPConfiguration.Size = new System.Drawing.Size(700, 198);
                this.grpMCPConfiguration.TabStop = false;
                this.grpMCPConfiguration.Text = "Model Context Protocol Configuration";

                this.chkEnableMCP.AutoSize = true;
                this.chkEnableMCP.Location = new System.Drawing.Point(12, 24);
                this.chkEnableMCP.Name = "chkEnableMCP";
                this.chkEnableMCP.Text = "Enable MCP integration";
                this.chkEnableMCP.TabIndex = 0;

                this.chkStartMCPAutomatically.AutoSize = true;
                this.chkStartMCPAutomatically.Location = new System.Drawing.Point(12, 48);
                this.chkStartMCPAutomatically.Name = "chkStartMCPAutomatically";
                this.chkStartMCPAutomatically.Text = "Start MCP services automatically";
                this.chkStartMCPAutomatically.TabIndex = 1;

                this.lblMCPTransport.AutoSize = true;
                this.lblMCPTransport.Location = new System.Drawing.Point(12, 79);
                this.lblMCPTransport.Name = "lblMCPTransport";
                this.lblMCPTransport.Text = "Transport:";

                this.cboMCPTransport.DropDownStyle =
                    System.Windows.Forms.ComboBoxStyle.DropDownList;
                this.cboMCPTransport.Items.AddRange(new object[] {
                "Standard Input / Output (stdio)",
                "Streamable HTTP"});
                this.cboMCPTransport.Location = new System.Drawing.Point(170, 76);
                this.cboMCPTransport.Name = "cboMCPTransport";
                this.cboMCPTransport.Size = new System.Drawing.Size(300, 21);
                this.cboMCPTransport.TabIndex = 2;

                this.lblMCPAddress.AutoSize = true;
                this.lblMCPAddress.Location = new System.Drawing.Point(12, 111);
                this.lblMCPAddress.Name = "lblMCPAddress";
                this.lblMCPAddress.Text = "Listen address:";

                this.txtMCPAddress.Location = new System.Drawing.Point(170, 108);
                this.txtMCPAddress.Name = "txtMCPAddress";
                this.txtMCPAddress.Size = new System.Drawing.Size(300, 20);
                this.txtMCPAddress.Text = "127.0.0.1";
                this.txtMCPAddress.TabIndex = 3;

                this.lblMCPPort.AutoSize = true;
                this.lblMCPPort.Location = new System.Drawing.Point(12, 143);
                this.lblMCPPort.Name = "lblMCPPort";
                this.lblMCPPort.Text = "Listen port:";

                this.nudMCPPort.Location = new System.Drawing.Point(170, 140);
                this.nudMCPPort.Minimum = 1;
                this.nudMCPPort.Maximum = 65535;
                this.nudMCPPort.Name = "nudMCPPort";
                this.nudMCPPort.Size = new System.Drawing.Size(100, 20);
                this.nudMCPPort.Value = 8765;
                this.nudMCPPort.TabIndex = 4;

                this.chkRequireMCPAuthentication.AutoSize = true;
                this.chkRequireMCPAuthentication.Checked = true;
                this.chkRequireMCPAuthentication.Location = new System.Drawing.Point(12, 172);
                this.chkRequireMCPAuthentication.Name = "chkRequireMCPAuthentication";
                this.chkRequireMCPAuthentication.Text = "Require authentication for HTTP connections";
                this.chkRequireMCPAuthentication.TabIndex = 5;

                //
                // grpMCPPermissions
                //
                this.grpMCPPermissions.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Left |
                    System.Windows.Forms.AnchorStyles.Right));
                this.grpMCPPermissions.Controls.Add(this.chkMCPAllowResourceRead);
                this.grpMCPPermissions.Controls.Add(this.chkMCPAllowResourceWrite);
                this.grpMCPPermissions.Controls.Add(this.chkMCPAllowTerminalCommands);
                this.grpMCPPermissions.Controls.Add(this.chkMCPAllowDiagnostics);
                this.grpMCPPermissions.Controls.Add(this.chkMCPRequireWriteConfirmation);
                this.grpMCPPermissions.Controls.Add(this.chkMCPLogRequests);
                this.grpMCPPermissions.Location = new System.Drawing.Point(12, 222);
                this.grpMCPPermissions.Name = "grpMCPPermissions";
                this.grpMCPPermissions.Size = new System.Drawing.Size(700, 180);
                this.grpMCPPermissions.TabIndex = 1;
                this.grpMCPPermissions.TabStop = false;
                this.grpMCPPermissions.Text = "MCP Tool Permissions";

                this.chkMCPAllowResourceRead.AutoSize = true;
                this.chkMCPAllowResourceRead.Checked = true;
                this.chkMCPAllowResourceRead.Location = new System.Drawing.Point(12, 24);
                this.chkMCPAllowResourceRead.Name = "chkMCPAllowResourceRead";
                this.chkMCPAllowResourceRead.Text = "Allow resource inspection and reading";
                this.chkMCPAllowResourceRead.TabIndex = 0;

                this.chkMCPAllowResourceWrite.AutoSize = true;
                this.chkMCPAllowResourceWrite.Location = new System.Drawing.Point(12, 48);
                this.chkMCPAllowResourceWrite.Name = "chkMCPAllowResourceWrite";
                this.chkMCPAllowResourceWrite.Text = "Allow resource modification and writing";
                this.chkMCPAllowResourceWrite.TabIndex = 1;

                this.chkMCPAllowTerminalCommands.AutoSize = true;
                this.chkMCPAllowTerminalCommands.Location = new System.Drawing.Point(12, 72);
                this.chkMCPAllowTerminalCommands.Name = "chkMCPAllowTerminalCommands";
                this.chkMCPAllowTerminalCommands.Text = "Allow registered Developer Terminal commands";
                this.chkMCPAllowTerminalCommands.TabIndex = 2;

                this.chkMCPAllowDiagnostics.AutoSize = true;
                this.chkMCPAllowDiagnostics.Checked = true;
                this.chkMCPAllowDiagnostics.Location = new System.Drawing.Point(12, 96);
                this.chkMCPAllowDiagnostics.Name = "chkMCPAllowDiagnostics";
                this.chkMCPAllowDiagnostics.Text = "Allow SDK diagnostic inspection";
                this.chkMCPAllowDiagnostics.TabIndex = 3;

                this.chkMCPRequireWriteConfirmation.AutoSize = true;
                this.chkMCPRequireWriteConfirmation.Checked = true;
                this.chkMCPRequireWriteConfirmation.Location = new System.Drawing.Point(12, 120);
                this.chkMCPRequireWriteConfirmation.Name = "chkMCPRequireWriteConfirmation";
                this.chkMCPRequireWriteConfirmation.Text = "Require confirmation for write operations";
                this.chkMCPRequireWriteConfirmation.TabIndex = 4;

                this.chkMCPLogRequests.AutoSize = true;
                this.chkMCPLogRequests.Checked = true;
                this.chkMCPLogRequests.Location = new System.Drawing.Point(12, 144);
                this.chkMCPLogRequests.Name = "chkMCPLogRequests";
                this.chkMCPLogRequests.Text = "Record MCP request metadata in diagnostic logs";
                this.chkMCPLogRequests.TabIndex = 5;

                //
                // tpgDiagnostics
                //
                this.tpgDiagnostics.AutoScroll = true;
                this.tpgDiagnostics.Controls.Add(this.grpLogging);
                this.tpgDiagnostics.Controls.Add(this.grpDiagnosticBehaviour);
                this.tpgDiagnostics.Name = "tpgDiagnostics";
                this.tpgDiagnostics.Text = "Diagnostics";
                this.tpgDiagnostics.UseVisualStyleBackColor = true;

                //
                // grpLogging
                //
                this.grpLogging.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Left |
                    System.Windows.Forms.AnchorStyles.Right));
                this.grpLogging.Controls.Add(this.chkEnableLogging);
                this.grpLogging.Controls.Add(this.lblLogLevel);
                this.grpLogging.Controls.Add(this.cboLogLevel);
                this.grpLogging.Controls.Add(this.lblLogDirectory);
                this.grpLogging.Controls.Add(this.txtLogDirectory);
                this.grpLogging.Controls.Add(this.btnBrowseLogDirectory);
                this.grpLogging.Controls.Add(this.lblLogRetention);
                this.grpLogging.Controls.Add(this.nudLogRetention);
                this.grpLogging.Controls.Add(this.lblLogRetentionUnit);
                this.grpLogging.Location = new System.Drawing.Point(12, 12);
                this.grpLogging.Name = "grpLogging";
                this.grpLogging.Size = new System.Drawing.Size(700, 160);
                this.grpLogging.TabStop = false;
                this.grpLogging.Text = "Application Logging";

                this.chkEnableLogging.AutoSize = true;
                this.chkEnableLogging.Checked = true;
                this.chkEnableLogging.Location = new System.Drawing.Point(12, 24);
                this.chkEnableLogging.Name = "chkEnableLogging";
                this.chkEnableLogging.Text = "Enable application logging";
                this.chkEnableLogging.TabIndex = 0;

                this.lblLogLevel.AutoSize = true;
                this.lblLogLevel.Location = new System.Drawing.Point(12, 55);
                this.lblLogLevel.Name = "lblLogLevel";
                this.lblLogLevel.Text = "Minimum log level:";

                this.cboLogLevel.DropDownStyle =
                    System.Windows.Forms.ComboBoxStyle.DropDownList;
                this.cboLogLevel.Items.AddRange(new object[] {
                "Trace",
                "Debug",
                "Information",
                "Warning",
                "Error",
                "Critical"});
                this.cboLogLevel.Location = new System.Drawing.Point(170, 52);
                this.cboLogLevel.Name = "cboLogLevel";
                this.cboLogLevel.Size = new System.Drawing.Size(300, 21);
                this.cboLogLevel.TabIndex = 1;

                this.lblLogDirectory.AutoSize = true;
                this.lblLogDirectory.Location = new System.Drawing.Point(12, 87);
                this.lblLogDirectory.Name = "lblLogDirectory";
                this.lblLogDirectory.Text = "Log directory:";

                this.txtLogDirectory.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Left |
                    System.Windows.Forms.AnchorStyles.Right));
                this.txtLogDirectory.Location = new System.Drawing.Point(170, 84);
                this.txtLogDirectory.Name = "txtLogDirectory";
                this.txtLogDirectory.Size = new System.Drawing.Size(410, 20);
                this.txtLogDirectory.TabIndex = 2;

                this.btnBrowseLogDirectory.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Right));
                this.btnBrowseLogDirectory.Location = new System.Drawing.Point(588, 82);
                this.btnBrowseLogDirectory.Name = "btnBrowseLogDirectory";
                this.btnBrowseLogDirectory.Size = new System.Drawing.Size(100, 24);
                this.btnBrowseLogDirectory.Text = "Browse...";
                this.btnBrowseLogDirectory.TabIndex = 3;

                this.lblLogRetention.AutoSize = true;
                this.lblLogRetention.Location = new System.Drawing.Point(12, 119);
                this.lblLogRetention.Name = "lblLogRetention";
                this.lblLogRetention.Text = "Log retention:";

                this.nudLogRetention.Location = new System.Drawing.Point(170, 116);
                this.nudLogRetention.Minimum = 1;
                this.nudLogRetention.Maximum = 365;
                this.nudLogRetention.Name = "nudLogRetention";
                this.nudLogRetention.Size = new System.Drawing.Size(90, 20);
                this.nudLogRetention.Value = 30;
                this.nudLogRetention.TabIndex = 4;

                this.lblLogRetentionUnit.AutoSize = true;
                this.lblLogRetentionUnit.Location = new System.Drawing.Point(268, 119);
                this.lblLogRetentionUnit.Name = "lblLogRetentionUnit";
                this.lblLogRetentionUnit.Text = "days";

                //
                // grpDiagnosticBehaviour
                //
                this.grpDiagnosticBehaviour.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Left |
                    System.Windows.Forms.AnchorStyles.Right));
                this.grpDiagnosticBehaviour.Controls.Add(this.chkCaptureExceptions);
                this.grpDiagnosticBehaviour.Controls.Add(this.chkIncludeStackTraces);
                this.grpDiagnosticBehaviour.Controls.Add(this.chkEnablePerformanceMonitoring);
                this.grpDiagnosticBehaviour.Controls.Add(this.chkRedactSensitiveInformation);
                this.grpDiagnosticBehaviour.Controls.Add(this.chkRunStartupDiagnostics);
                this.grpDiagnosticBehaviour.Location = new System.Drawing.Point(12, 184);
                this.grpDiagnosticBehaviour.Name = "grpDiagnosticBehaviour";
                this.grpDiagnosticBehaviour.Size = new System.Drawing.Size(700, 156);
                this.grpDiagnosticBehaviour.TabIndex = 1;
                this.grpDiagnosticBehaviour.TabStop = false;
                this.grpDiagnosticBehaviour.Text = "Diagnostic Behaviour";

                this.chkCaptureExceptions.AutoSize = true;
                this.chkCaptureExceptions.Checked = true;
                this.chkCaptureExceptions.Location = new System.Drawing.Point(12, 24);
                this.chkCaptureExceptions.Name = "chkCaptureExceptions";
                this.chkCaptureExceptions.Text = "Capture application and SDK exceptions";
                this.chkCaptureExceptions.TabIndex = 0;

                this.chkIncludeStackTraces.AutoSize = true;
                this.chkIncludeStackTraces.Checked = true;
                this.chkIncludeStackTraces.Location = new System.Drawing.Point(12, 48);
                this.chkIncludeStackTraces.Name = "chkIncludeStackTraces";
                this.chkIncludeStackTraces.Text = "Include exception stack traces in local reports";
                this.chkIncludeStackTraces.TabIndex = 1;

                this.chkEnablePerformanceMonitoring.AutoSize = true;
                this.chkEnablePerformanceMonitoring.Location = new System.Drawing.Point(12, 72);
                this.chkEnablePerformanceMonitoring.Name = "chkEnablePerformanceMonitoring";
                this.chkEnablePerformanceMonitoring.Text = "Enable background performance monitoring";
                this.chkEnablePerformanceMonitoring.TabIndex = 2;

                this.chkRedactSensitiveInformation.AutoSize = true;
                this.chkRedactSensitiveInformation.Checked = true;
                this.chkRedactSensitiveInformation.Location = new System.Drawing.Point(12, 96);
                this.chkRedactSensitiveInformation.Name = "chkRedactSensitiveInformation";
                this.chkRedactSensitiveInformation.Text = "Redact sensitive paths and identifiers from reports";
                this.chkRedactSensitiveInformation.TabIndex = 3;

                this.chkRunStartupDiagnostics.AutoSize = true;
                this.chkRunStartupDiagnostics.Location = new System.Drawing.Point(12, 120);
                this.chkRunStartupDiagnostics.Name = "chkRunStartupDiagnostics";
                this.chkRunStartupDiagnostics.Text = "Run SDK diagnostics during startup";
                this.chkRunStartupDiagnostics.TabIndex = 4;

                //
                // tpgAdvanced
                //
                this.tpgAdvanced.AutoScroll = true;
                this.tpgAdvanced.Controls.Add(this.grpAdvancedConfiguration);
                this.tpgAdvanced.Controls.Add(this.grpMaintenance);
                this.tpgAdvanced.Name = "tpgAdvanced";
                this.tpgAdvanced.Text = "Advanced";
                this.tpgAdvanced.UseVisualStyleBackColor = true;

                //
                // grpAdvancedConfiguration
                //
                this.grpAdvancedConfiguration.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Left |
                    System.Windows.Forms.AnchorStyles.Right));
                this.grpAdvancedConfiguration.Controls.Add(this.chkEnableExperimentalFeatures);
                this.grpAdvancedConfiguration.Controls.Add(this.chkEnableDeveloperMode);
                this.grpAdvancedConfiguration.Controls.Add(this.chkEnableParallelProcessing);
                this.grpAdvancedConfiguration.Controls.Add(this.lblWorkerThreadCount);
                this.grpAdvancedConfiguration.Controls.Add(this.nudWorkerThreadCount);
                this.grpAdvancedConfiguration.Controls.Add(this.lblTemporaryDirectory);
                this.grpAdvancedConfiguration.Controls.Add(this.txtTemporaryDirectory);
                this.grpAdvancedConfiguration.Controls.Add(this.btnBrowseTemporaryDirectory);
                this.grpAdvancedConfiguration.Controls.Add(this.chkClearTemporaryFilesOnExit);
                this.grpAdvancedConfiguration.Location = new System.Drawing.Point(12, 12);
                this.grpAdvancedConfiguration.Name = "grpAdvancedConfiguration";
                this.grpAdvancedConfiguration.Size = new System.Drawing.Size(700, 196);
                this.grpAdvancedConfiguration.TabStop = false;
                this.grpAdvancedConfiguration.Text = "Advanced Configuration";

                this.chkEnableExperimentalFeatures.AutoSize = true;
                this.chkEnableExperimentalFeatures.Location = new System.Drawing.Point(12, 24);
                this.chkEnableExperimentalFeatures.Name = "chkEnableExperimentalFeatures";
                this.chkEnableExperimentalFeatures.Text = "Enable experimental SDK features";
                this.chkEnableExperimentalFeatures.TabIndex = 0;

                this.chkEnableDeveloperMode.AutoSize = true;
                this.chkEnableDeveloperMode.Location = new System.Drawing.Point(12, 48);
                this.chkEnableDeveloperMode.Name = "chkEnableDeveloperMode";
                this.chkEnableDeveloperMode.Text = "Enable advanced developer mode";
                this.chkEnableDeveloperMode.TabIndex = 1;

                this.chkEnableParallelProcessing.AutoSize = true;
                this.chkEnableParallelProcessing.Location = new System.Drawing.Point(12, 72);
                this.chkEnableParallelProcessing.Name = "chkEnableParallelProcessing";
                this.chkEnableParallelProcessing.Text = "Enable parallel resource processing";
                this.chkEnableParallelProcessing.TabIndex = 2;

                this.lblWorkerThreadCount.AutoSize = true;
                this.lblWorkerThreadCount.Location = new System.Drawing.Point(12, 107);
                this.lblWorkerThreadCount.Name = "lblWorkerThreadCount";
                this.lblWorkerThreadCount.Text = "Maximum worker threads:";

                this.nudWorkerThreadCount.Location = new System.Drawing.Point(170, 104);
                this.nudWorkerThreadCount.Minimum = 1;
                this.nudWorkerThreadCount.Maximum = 64;
                this.nudWorkerThreadCount.Name = "nudWorkerThreadCount";
                this.nudWorkerThreadCount.Size = new System.Drawing.Size(90, 20);
                this.nudWorkerThreadCount.Value = 4;
                this.nudWorkerThreadCount.TabIndex = 3;

                this.lblTemporaryDirectory.AutoSize = true;
                this.lblTemporaryDirectory.Location = new System.Drawing.Point(12, 139);
                this.lblTemporaryDirectory.Name = "lblTemporaryDirectory";
                this.lblTemporaryDirectory.Text = "Temporary directory:";

                this.txtTemporaryDirectory.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Left |
                    System.Windows.Forms.AnchorStyles.Right));
                this.txtTemporaryDirectory.Location = new System.Drawing.Point(170, 136);
                this.txtTemporaryDirectory.Name = "txtTemporaryDirectory";
                this.txtTemporaryDirectory.Size = new System.Drawing.Size(410, 20);
                this.txtTemporaryDirectory.TabIndex = 4;

                this.btnBrowseTemporaryDirectory.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Right));
                this.btnBrowseTemporaryDirectory.Location = new System.Drawing.Point(588, 134);
                this.btnBrowseTemporaryDirectory.Name = "btnBrowseTemporaryDirectory";
                this.btnBrowseTemporaryDirectory.Size = new System.Drawing.Size(100, 24);
                this.btnBrowseTemporaryDirectory.Text = "Browse...";
                this.btnBrowseTemporaryDirectory.TabIndex = 5;

                this.chkClearTemporaryFilesOnExit.AutoSize = true;
                this.chkClearTemporaryFilesOnExit.Checked = true;
                this.chkClearTemporaryFilesOnExit.Location = new System.Drawing.Point(12, 168);
                this.chkClearTemporaryFilesOnExit.Name = "chkClearTemporaryFilesOnExit";
                this.chkClearTemporaryFilesOnExit.Text = "Clear application-owned temporary files on exit";
                this.chkClearTemporaryFilesOnExit.TabIndex = 6;

                //
                // grpMaintenance
                //
                this.grpMaintenance.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Left |
                    System.Windows.Forms.AnchorStyles.Right));
                this.grpMaintenance.Controls.Add(this.btnOpenSettingsDirectory);
                this.grpMaintenance.Controls.Add(this.btnClearTemporaryFiles);
                this.grpMaintenance.Controls.Add(this.btnResetWorkspace);
                this.grpMaintenance.Location = new System.Drawing.Point(12, 220);
                this.grpMaintenance.Name = "grpMaintenance";
                this.grpMaintenance.Size = new System.Drawing.Size(700, 126);
                this.grpMaintenance.TabIndex = 1;
                this.grpMaintenance.TabStop = false;
                this.grpMaintenance.Text = "Application Maintenance";

                this.btnOpenSettingsDirectory.Location = new System.Drawing.Point(12, 24);
                this.btnOpenSettingsDirectory.Name = "btnOpenSettingsDirectory";
                this.btnOpenSettingsDirectory.Size = new System.Drawing.Size(190, 26);
                this.btnOpenSettingsDirectory.Text = "Open Settings Directory";
                this.btnOpenSettingsDirectory.TabIndex = 0;

                this.btnClearTemporaryFiles.Location = new System.Drawing.Point(12, 56);
                this.btnClearTemporaryFiles.Name = "btnClearTemporaryFiles";
                this.btnClearTemporaryFiles.Size = new System.Drawing.Size(190, 26);
                this.btnClearTemporaryFiles.Text = "Clear Temporary Files";
                this.btnClearTemporaryFiles.TabIndex = 1;

                this.btnResetWorkspace.Location = new System.Drawing.Point(12, 88);
                this.btnResetWorkspace.Name = "btnResetWorkspace";
                this.btnResetWorkspace.Size = new System.Drawing.Size(190, 26);
                this.btnResetWorkspace.Text = "Reset Workspace Layout";
                this.btnResetWorkspace.TabIndex = 2;

                //
                // lblSettingsDescription
                //
                this.lblSettingsDescription.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Bottom |
                    System.Windows.Forms.AnchorStyles.Left |
                    System.Windows.Forms.AnchorStyles.Right));
                this.lblSettingsDescription.AutoEllipsis = true;
                this.lblSettingsDescription.ForeColor = System.Drawing.SystemColors.GrayText;
                this.lblSettingsDescription.Location = new System.Drawing.Point(12, 552);
                this.lblSettingsDescription.Name = "lblSettingsDescription";
                this.lblSettingsDescription.Size = new System.Drawing.Size(976, 16);
                this.lblSettingsDescription.Text =
                    "Settings are applied when you select Apply or OK. Some changes may require a restart.";

                //
                // lblSeparator
                //
                this.lblSeparator.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Bottom |
                    System.Windows.Forms.AnchorStyles.Left |
                    System.Windows.Forms.AnchorStyles.Right));
                this.lblSeparator.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
                this.lblSeparator.Location = new System.Drawing.Point(12, 574);
                this.lblSeparator.Name = "lblSeparator";
                this.lblSeparator.Size = new System.Drawing.Size(976, 2);

                //
                // btnImportSettings
                //
                this.btnImportSettings.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Bottom |
                    System.Windows.Forms.AnchorStyles.Left));
                this.btnImportSettings.Location = new System.Drawing.Point(12, 584);
                this.btnImportSettings.Name = "btnImportSettings";
                this.btnImportSettings.Size = new System.Drawing.Size(120, 28);
                this.btnImportSettings.Text = "Import Settings...";
                this.btnImportSettings.TabIndex = 2;
                this.btnImportSettings.UseVisualStyleBackColor = true;

                //
                // btnExportSettings
                //
                this.btnExportSettings.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Bottom |
                    System.Windows.Forms.AnchorStyles.Left));
                this.btnExportSettings.Location = new System.Drawing.Point(138, 584);
                this.btnExportSettings.Name = "btnExportSettings";
                this.btnExportSettings.Size = new System.Drawing.Size(120, 28);
                this.btnExportSettings.Text = "Export Settings...";
                this.btnExportSettings.TabIndex = 3;
                this.btnExportSettings.UseVisualStyleBackColor = true;

                //
                // btnRestoreDefaults
                //
                this.btnRestoreDefaults.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Bottom |
                    System.Windows.Forms.AnchorStyles.Left));
                this.btnRestoreDefaults.Location = new System.Drawing.Point(264, 584);
                this.btnRestoreDefaults.Name = "btnRestoreDefaults";
                this.btnRestoreDefaults.Size = new System.Drawing.Size(125, 28);
                this.btnRestoreDefaults.Text = "Restore Defaults";
                this.btnRestoreDefaults.TabIndex = 4;
                this.btnRestoreDefaults.UseVisualStyleBackColor = true;

                //
                // btnOK
                //
                this.btnOK.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Bottom |
                    System.Windows.Forms.AnchorStyles.Right));
                this.btnOK.Location = new System.Drawing.Point(676, 584);
                this.btnOK.Name = "btnOK";
                this.btnOK.Size = new System.Drawing.Size(100, 28);
                this.btnOK.Text = "OK";
                this.btnOK.TabIndex = 5;
                this.btnOK.UseVisualStyleBackColor = true;

                //
                // btnCancel
                //
                this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Bottom |
                    System.Windows.Forms.AnchorStyles.Right));
                this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
                this.btnCancel.Location = new System.Drawing.Point(782, 584);
                this.btnCancel.Name = "btnCancel";
                this.btnCancel.Size = new System.Drawing.Size(100, 28);
                this.btnCancel.Text = "Cancel";
                this.btnCancel.TabIndex = 6;
                this.btnCancel.UseVisualStyleBackColor = true;

                //
                // btnApply
                //
                this.btnApply.Anchor = ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Bottom |
                    System.Windows.Forms.AnchorStyles.Right));
                this.btnApply.Location = new System.Drawing.Point(888, 584);
                this.btnApply.Name = "btnApply";
                this.btnApply.Size = new System.Drawing.Size(100, 28);
                this.btnApply.Text = "Apply";
                this.btnApply.TabIndex = 7;
                this.btnApply.UseVisualStyleBackColor = true;

                //
                // fbdDirectory
                //
                this.fbdDirectory.Description = "Select a directory.";
                this.fbdDirectory.ShowNewFolderButton = true;

                //
                // ofdCompiler
                //
                this.ofdCompiler.CheckFileExists = true;
                this.ofdCompiler.CheckPathExists = true;
                this.ofdCompiler.Filter =
                    "Executable Files (*.exe)|*.exe|All Files (*.*)|*.*";
                this.ofdCompiler.Multiselect = false;
                this.ofdCompiler.RestoreDirectory = true;
                this.ofdCompiler.Title = "Select NWScript Compiler";

                //
                // ofdImportSettings
                //
                this.ofdImportSettings.CheckFileExists = true;
                this.ofdImportSettings.CheckPathExists = true;
                this.ofdImportSettings.Filter =
                    "Odyssey Settings (*.xml)|*.xml|All Files (*.*)|*.*";
                this.ofdImportSettings.Multiselect = false;
                this.ofdImportSettings.RestoreDirectory = true;
                this.ofdImportSettings.Title = "Import Odyssey Settings";

                //
                // sfdExportSettings
                //
                this.sfdExportSettings.AddExtension = true;
                this.sfdExportSettings.CheckPathExists = true;
                this.sfdExportSettings.DefaultExt = "xml";
                this.sfdExportSettings.FileName = "OdysseySettings";
                this.sfdExportSettings.Filter = "Odyssey Settings (*.xml)|*.xml";
                this.sfdExportSettings.OverwritePrompt = true;
                this.sfdExportSettings.RestoreDirectory = true;
                this.sfdExportSettings.Title = "Export Odyssey Settings";

                //
                // fndOptions
                //
                this.fndOptions.FontMustExist = true;
                this.fndOptions.MaxSize = 36;
                this.fndOptions.MinSize = 6;
                this.fndOptions.ShowEffects = false;

                //
                // cldOptions
                //
                this.cldOptions.AllowFullOpen = true;
                this.cldOptions.FullOpen = true;

                //
                // ttpOptions
                //
                this.ttpOptions.AutoPopDelay = 5000;
                this.ttpOptions.InitialDelay = 500;
                this.ttpOptions.ReshowDelay = 100;
                this.ttpOptions.ShowAlways = true;

                this.ttpOptions.SetToolTip(
                    this.txtSearchOptions,
                    "Search available configuration categories.");

                this.ttpOptions.SetToolTip(
                    this.chkProtectOriginalResources,
                    "Prevent direct modification of original game installation resources.");

                this.ttpOptions.SetToolTip(
                    this.chkEnableAutoSave,
                    "Create recovery snapshots without overwriting original documents.");

                this.ttpOptions.SetToolTip(
                    this.chkEnableCompatibilityMode,
                    "Enable supported compatibility handling for legacy resource formats.");

                this.ttpOptions.SetToolTip(
                    this.chkPersistCommandHistory,
                    "Save command history locally between application sessions.");

                this.ttpOptions.SetToolTip(
                    this.chkMCPAllowResourceWrite,
                    "Permit authorised MCP clients to modify resources within approved locations.");

                this.ttpOptions.SetToolTip(
                    this.chkEnableExperimentalFeatures,
                    "Enable features that may be incomplete or unstable.");

                this.ttpOptions.SetToolTip(
                    this.btnRestoreDefaults,
                    "Restore configuration values to their application defaults.");

                //
                // erpOptions
                //
                this.erpOptions.BlinkStyle =
                    System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
                this.erpOptions.ContainerControl = this;

                //
                // OdysseyToolsOptionsForm
                //
                this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
                this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
                this.CancelButton = this.btnCancel;
                this.ClientSize = new System.Drawing.Size(1000, 624);

                this.Controls.Add(this.pnlHeader);
                this.Controls.Add(this.spcOptions);
                this.Controls.Add(this.lblSettingsDescription);
                this.Controls.Add(this.lblSeparator);
                this.Controls.Add(this.btnImportSettings);
                this.Controls.Add(this.btnExportSettings);
                this.Controls.Add(this.btnRestoreDefaults);
                this.Controls.Add(this.btnOK);
                this.Controls.Add(this.btnCancel);
                this.Controls.Add(this.btnApply);

                this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
                this.MaximizeBox = true;
                this.MinimizeBox = false;
                this.MinimumSize = new System.Drawing.Size(920, 600);
                this.Name = "OdysseyToolsOptionsForm";
                this.ShowInTaskbar = false;
                this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
                this.Text = "Odyssey Desktop - Options";

                this.pnlHeader.ResumeLayout(false);
                this.pnlHeader.PerformLayout();

                this.spcOptions.Panel1.ResumeLayout(false);
                this.spcOptions.Panel1.PerformLayout();
                this.spcOptions.Panel2.ResumeLayout(false);
                ((System.ComponentModel.ISupportInitialize)(this.spcOptions)).EndInit();
                this.spcOptions.ResumeLayout(false);

                this.tabOptions.ResumeLayout(false);

                this.tpgGeneral.ResumeLayout(false);
                this.tpgAppearance.ResumeLayout(false);
                this.tpgStartup.ResumeLayout(false);
                this.tpgProjects.ResumeLayout(false);
                this.tpgResources.ResumeLayout(false);
                this.tpgEditors.ResumeLayout(false);
                this.tpgCompiler.ResumeLayout(false);
                this.tpgSDK.ResumeLayout(false);
                this.tpgTerminal.ResumeLayout(false);
                this.tpgMCP.ResumeLayout(false);
                this.tpgDiagnostics.ResumeLayout(false);
                this.tpgAdvanced.ResumeLayout(false);

                this.grpApplicationBehaviour.ResumeLayout(false);
                this.grpApplicationBehaviour.PerformLayout();
                this.grpApplicationDefaults.ResumeLayout(false);
                this.grpApplicationDefaults.PerformLayout();
                this.grpAppearance.ResumeLayout(false);
                this.grpAppearance.PerformLayout();
                this.grpStartup.ResumeLayout(false);
                this.grpStartup.PerformLayout();
                this.grpRecovery.ResumeLayout(false);
                this.grpRecovery.PerformLayout();
                this.grpProjectDirectories.ResumeLayout(false);
                this.grpProjectDirectories.PerformLayout();
                this.grpProjectBehaviour.ResumeLayout(false);
                this.grpProjectBehaviour.PerformLayout();
                this.grpResourceIndexing.ResumeLayout(false);
                this.grpResourceIndexing.PerformLayout();
                this.grpResourceProtection.ResumeLayout(false);
                this.grpResourceProtection.PerformLayout();
                this.grpEditorBehaviour.ResumeLayout(false);
                this.grpEditorBehaviour.PerformLayout();
                this.grpTextEditor.ResumeLayout(false);
                this.grpTextEditor.PerformLayout();
                this.grpCompilerConfiguration.ResumeLayout(false);
                this.grpCompilerConfiguration.PerformLayout();
                this.grpCompilerIncludes.ResumeLayout(false);
                this.grpSDKConfiguration.ResumeLayout(false);
                this.grpSDKConfiguration.PerformLayout();
                this.grpSDKInformation.ResumeLayout(false);
                this.grpSDKInformation.PerformLayout();
                this.grpTerminalBehaviour.ResumeLayout(false);
                this.grpTerminalBehaviour.PerformLayout();
                this.grpTerminalAppearance.ResumeLayout(false);
                this.grpTerminalAppearance.PerformLayout();
                this.grpMCPConfiguration.ResumeLayout(false);
                this.grpMCPConfiguration.PerformLayout();
                this.grpMCPPermissions.ResumeLayout(false);
                this.grpMCPPermissions.PerformLayout();
                this.grpLogging.ResumeLayout(false);
                this.grpLogging.PerformLayout();
                this.grpDiagnosticBehaviour.ResumeLayout(false);
                this.grpDiagnosticBehaviour.PerformLayout();
                this.grpAdvancedConfiguration.ResumeLayout(false);
                this.grpAdvancedConfiguration.PerformLayout();
                this.grpMaintenance.ResumeLayout(false);

                ((System.ComponentModel.ISupportInitialize)(this.nudRecentItemsLimit)).EndInit();
                ((System.ComponentModel.ISupportInitialize)(this.nudAutoSaveInterval)).EndInit();
                ((System.ComponentModel.ISupportInitialize)(this.nudProjectBackupLimit)).EndInit();
                ((System.ComponentModel.ISupportInitialize)(this.nudResourceCacheSize)).EndInit();
                ((System.ComponentModel.ISupportInitialize)(this.nudUndoHistoryLimit)).EndInit();
                ((System.ComponentModel.ISupportInitialize)(this.nudEditorTabSize)).EndInit();
                ((System.ComponentModel.ISupportInitialize)(this.nudTerminalHistoryLimit)).EndInit();
                ((System.ComponentModel.ISupportInitialize)(this.nudTerminalOutputLimit)).EndInit();
                ((System.ComponentModel.ISupportInitialize)(this.nudMCPPort)).EndInit();
                ((System.ComponentModel.ISupportInitialize)(this.nudLogRetention)).EndInit();
                ((System.ComponentModel.ISupportInitialize)(this.nudWorkerThreadCount)).EndInit();
                ((System.ComponentModel.ISupportInitialize)(this.erpOptions)).EndInit();

                this.ResumeLayout(false);
                this.PerformLayout();
            }

            #endregion

            private System.Windows.Forms.Panel pnlHeader;
            private System.Windows.Forms.Label lblFormTitle;
            private System.Windows.Forms.Label lblFormDescription;

            private System.Windows.Forms.SplitContainer spcOptions;
            private System.Windows.Forms.Label lblCategories;
            private System.Windows.Forms.TextBox txtSearchOptions;
            private System.Windows.Forms.TreeView tvwOptions;

            private System.Windows.Forms.TabControl tabOptions;
            private System.Windows.Forms.TabPage tpgGeneral;
            private System.Windows.Forms.TabPage tpgAppearance;
            private System.Windows.Forms.TabPage tpgStartup;
            private System.Windows.Forms.TabPage tpgProjects;
            private System.Windows.Forms.TabPage tpgResources;
            private System.Windows.Forms.TabPage tpgEditors;
            private System.Windows.Forms.TabPage tpgCompiler;
            private System.Windows.Forms.TabPage tpgSDK;
            private System.Windows.Forms.TabPage tpgTerminal;
            private System.Windows.Forms.TabPage tpgMCP;
            private System.Windows.Forms.TabPage tpgDiagnostics;
            private System.Windows.Forms.TabPage tpgAdvanced;

            private System.Windows.Forms.GroupBox grpApplicationBehaviour;
            private System.Windows.Forms.CheckBox chkConfirmExit;
            private System.Windows.Forms.CheckBox chkConfirmDestructiveOperations;
            private System.Windows.Forms.CheckBox chkShowResourceToolTips;
            private System.Windows.Forms.CheckBox chkRememberWindowPositions;
            private System.Windows.Forms.CheckBox chkRememberWorkspaceLayout;
            private System.Windows.Forms.CheckBox chkCheckForUpdates;

            private System.Windows.Forms.GroupBox grpApplicationDefaults;
            private System.Windows.Forms.Label lblDefaultGame;
            private System.Windows.Forms.ComboBox cboDefaultGame;
            private System.Windows.Forms.Label lblRecentItemsLimit;
            private System.Windows.Forms.NumericUpDown nudRecentItemsLimit;

            private System.Windows.Forms.GroupBox grpAppearance;
            private System.Windows.Forms.Label lblApplicationTheme;
            private System.Windows.Forms.ComboBox cboApplicationTheme;
            private System.Windows.Forms.Label lblApplicationFont;
            private System.Windows.Forms.TextBox txtApplicationFont;
            private System.Windows.Forms.Button btnApplicationFont;
            private System.Windows.Forms.CheckBox chkShowMainToolbar;
            private System.Windows.Forms.CheckBox chkShowStatusBar;
            private System.Windows.Forms.CheckBox chkShowResourceIcons;
            private System.Windows.Forms.CheckBox chkShowDocumentIcons;

            private System.Windows.Forms.GroupBox grpStartup;
            private System.Windows.Forms.Label lblStartupAction;
            private System.Windows.Forms.ComboBox cboStartupAction;
            private System.Windows.Forms.CheckBox chkRestoreOpenDocuments;
            private System.Windows.Forms.CheckBox chkValidateInstallations;
            private System.Windows.Forms.CheckBox chkInitialiseSDKOnStartup;

            private System.Windows.Forms.GroupBox grpRecovery;
            private System.Windows.Forms.CheckBox chkEnableAutoSave;
            private System.Windows.Forms.Label lblAutoSaveInterval;
            private System.Windows.Forms.NumericUpDown nudAutoSaveInterval;
            private System.Windows.Forms.Label lblAutoSaveUnit;
            private System.Windows.Forms.CheckBox chkEnableCrashRecovery;
            private System.Windows.Forms.Label lblRecoveryDirectory;
            private System.Windows.Forms.TextBox txtRecoveryDirectory;
            private System.Windows.Forms.Button btnBrowseRecoveryDirectory;

            private System.Windows.Forms.GroupBox grpProjectDirectories;
            private System.Windows.Forms.Label lblDefaultProjectDirectory;
            private System.Windows.Forms.TextBox txtDefaultProjectDirectory;
            private System.Windows.Forms.Button btnBrowseProjectDirectory;
            private System.Windows.Forms.Label lblDefaultBuildDirectory;
            private System.Windows.Forms.TextBox txtDefaultBuildDirectory;
            private System.Windows.Forms.Button btnBrowseBuildDirectory;

            private System.Windows.Forms.GroupBox grpProjectBehaviour;
            private System.Windows.Forms.CheckBox chkCreateProjectDirectories;
            private System.Windows.Forms.CheckBox chkCreateStandardFolders;
            private System.Windows.Forms.CheckBox chkBackupProjectFiles;
            private System.Windows.Forms.CheckBox chkValidateBeforeBuild;
            private System.Windows.Forms.Label lblProjectBackupLimit;
            private System.Windows.Forms.NumericUpDown nudProjectBackupLimit;

            private System.Windows.Forms.GroupBox grpResourceIndexing;
            private System.Windows.Forms.CheckBox chkIndexResourcesOnStartup;
            private System.Windows.Forms.CheckBox chkIndexOverrideResources;
            private System.Windows.Forms.CheckBox chkIndexModuleResources;
            private System.Windows.Forms.CheckBox chkIncludeDuplicateResources;
            private System.Windows.Forms.CheckBox chkEnableResourceCache;
            private System.Windows.Forms.Label lblResourceCacheSize;
            private System.Windows.Forms.NumericUpDown nudResourceCacheSize;
            private System.Windows.Forms.Label lblResourceCacheUnit;
            private System.Windows.Forms.Button btnClearResourceCache;

            private System.Windows.Forms.GroupBox grpResourceProtection;
            private System.Windows.Forms.CheckBox chkProtectOriginalResources;
            private System.Windows.Forms.CheckBox chkBackupOverwrittenResources;
            private System.Windows.Forms.CheckBox chkValidateImportedResources;
            private System.Windows.Forms.Label lblResourceConflictAction;
            private System.Windows.Forms.ComboBox cboResourceConflictAction;

            private System.Windows.Forms.GroupBox grpEditorBehaviour;
            private System.Windows.Forms.CheckBox chkValidateResourcesOnOpen;
            private System.Windows.Forms.CheckBox chkValidateResourcesOnSave;
            private System.Windows.Forms.CheckBox chkConfirmEditorClose;
            private System.Windows.Forms.CheckBox chkOpenGameResourcesReadOnly;
            private System.Windows.Forms.CheckBox chkEnableUndoHistory;
            private System.Windows.Forms.Label lblUndoHistoryLimit;
            private System.Windows.Forms.NumericUpDown nudUndoHistoryLimit;

            private System.Windows.Forms.GroupBox grpTextEditor;
            private System.Windows.Forms.Label lblEditorFont;
            private System.Windows.Forms.TextBox txtEditorFont;
            private System.Windows.Forms.Button btnEditorFont;
            private System.Windows.Forms.CheckBox chkShowLineNumbers;
            private System.Windows.Forms.CheckBox chkEnableSyntaxHighlighting;
            private System.Windows.Forms.CheckBox chkEnableWordWrap;
            private System.Windows.Forms.CheckBox chkConvertTabsToSpaces;
            private System.Windows.Forms.Label lblEditorTabSize;
            private System.Windows.Forms.NumericUpDown nudEditorTabSize;

            private System.Windows.Forms.GroupBox grpCompilerConfiguration;
            private System.Windows.Forms.Label lblCompilerExecutable;
            private System.Windows.Forms.TextBox txtCompilerExecutable;
            private System.Windows.Forms.Button btnBrowseCompiler;
            private System.Windows.Forms.Label lblCompilerTarget;
            private System.Windows.Forms.ComboBox cboCompilerTarget;
            private System.Windows.Forms.Label lblCompilerArguments;
            private System.Windows.Forms.TextBox txtCompilerArguments;
            private System.Windows.Forms.CheckBox chkGenerateDebugInformation;
            private System.Windows.Forms.CheckBox chkEnableCompilerOptimisation;
            private System.Windows.Forms.CheckBox chkTreatWarningsAsErrors;

            private System.Windows.Forms.GroupBox grpCompilerIncludes;
            private System.Windows.Forms.ListBox lstCompilerIncludes;
            private System.Windows.Forms.Button btnAddCompilerInclude;
            private System.Windows.Forms.Button btnRemoveCompilerInclude;
            private System.Windows.Forms.Button btnMoveIncludeUp;
            private System.Windows.Forms.Button btnMoveIncludeDown;

            private System.Windows.Forms.GroupBox grpSDKConfiguration;
            private System.Windows.Forms.CheckBox chkEnableSDK;
            private System.Windows.Forms.CheckBox chkDiscoverResourceProviders;
            private System.Windows.Forms.CheckBox chkDiscoverEditorProviders;
            private System.Windows.Forms.CheckBox chkValidateSDKDependencies;
            private System.Windows.Forms.CheckBox chkEnableStrictValidation;
            private System.Windows.Forms.CheckBox chkEnableCompatibilityMode;

            private System.Windows.Forms.GroupBox grpSDKInformation;
            private System.Windows.Forms.Label lblSDKVersion;
            private System.Windows.Forms.TextBox txtSDKVersion;
            private System.Windows.Forms.Label lblSDKLocation;
            private System.Windows.Forms.TextBox txtSDKLocation;
            private System.Windows.Forms.Button btnInspectSDK;

            private System.Windows.Forms.GroupBox grpTerminalBehaviour;
            private System.Windows.Forms.CheckBox chkEnableDeveloperTerminal;
            private System.Windows.Forms.CheckBox chkEnableCommandHistory;
            private System.Windows.Forms.CheckBox chkPersistCommandHistory;
            private System.Windows.Forms.CheckBox chkEnableCommandAutoComplete;
            private System.Windows.Forms.CheckBox chkShowTerminalTimeStamps;
            private System.Windows.Forms.CheckBox chkConfirmDestructiveCommands;
            private System.Windows.Forms.Label lblTerminalHistoryLimit;
            private System.Windows.Forms.NumericUpDown nudTerminalHistoryLimit;
            private System.Windows.Forms.Label lblTerminalOutputLimit;
            private System.Windows.Forms.NumericUpDown nudTerminalOutputLimit;

            private System.Windows.Forms.GroupBox grpTerminalAppearance;
            private System.Windows.Forms.Label lblTerminalFont;
            private System.Windows.Forms.TextBox txtTerminalFont;
            private System.Windows.Forms.Button btnTerminalFont;
            private System.Windows.Forms.Label lblTerminalForeground;
            private System.Windows.Forms.Button btnTerminalForeground;
            private System.Windows.Forms.Label lblTerminalBackground;
            private System.Windows.Forms.Button btnTerminalBackground;

            private System.Windows.Forms.GroupBox grpMCPConfiguration;
            private System.Windows.Forms.CheckBox chkEnableMCP;
            private System.Windows.Forms.CheckBox chkStartMCPAutomatically;
            private System.Windows.Forms.Label lblMCPTransport;
            private System.Windows.Forms.ComboBox cboMCPTransport;
            private System.Windows.Forms.Label lblMCPAddress;
            private System.Windows.Forms.TextBox txtMCPAddress;
            private System.Windows.Forms.Label lblMCPPort;
            private System.Windows.Forms.NumericUpDown nudMCPPort;
            private System.Windows.Forms.CheckBox chkRequireMCPAuthentication;

            private System.Windows.Forms.GroupBox grpMCPPermissions;
            private System.Windows.Forms.CheckBox chkMCPAllowResourceRead;
            private System.Windows.Forms.CheckBox chkMCPAllowResourceWrite;
            private System.Windows.Forms.CheckBox chkMCPAllowTerminalCommands;
            private System.Windows.Forms.CheckBox chkMCPAllowDiagnostics;
            private System.Windows.Forms.CheckBox chkMCPRequireWriteConfirmation;
            private System.Windows.Forms.CheckBox chkMCPLogRequests;

            private System.Windows.Forms.GroupBox grpLogging;
            private System.Windows.Forms.CheckBox chkEnableLogging;
            private System.Windows.Forms.Label lblLogLevel;
            private System.Windows.Forms.ComboBox cboLogLevel;
            private System.Windows.Forms.Label lblLogDirectory;
            private System.Windows.Forms.TextBox txtLogDirectory;
            private System.Windows.Forms.Button btnBrowseLogDirectory;
            private System.Windows.Forms.Label lblLogRetention;
            private System.Windows.Forms.NumericUpDown nudLogRetention;
            private System.Windows.Forms.Label lblLogRetentionUnit;

            private System.Windows.Forms.GroupBox grpDiagnosticBehaviour;
            private System.Windows.Forms.CheckBox chkCaptureExceptions;
            private System.Windows.Forms.CheckBox chkIncludeStackTraces;
            private System.Windows.Forms.CheckBox chkEnablePerformanceMonitoring;
            private System.Windows.Forms.CheckBox chkRedactSensitiveInformation;
            private System.Windows.Forms.CheckBox chkRunStartupDiagnostics;

            private System.Windows.Forms.GroupBox grpAdvancedConfiguration;
            private System.Windows.Forms.CheckBox chkEnableExperimentalFeatures;
            private System.Windows.Forms.CheckBox chkEnableDeveloperMode;
            private System.Windows.Forms.CheckBox chkEnableParallelProcessing;
            private System.Windows.Forms.Label lblWorkerThreadCount;
            private System.Windows.Forms.NumericUpDown nudWorkerThreadCount;
            private System.Windows.Forms.Label lblTemporaryDirectory;
            private System.Windows.Forms.TextBox txtTemporaryDirectory;
            private System.Windows.Forms.Button btnBrowseTemporaryDirectory;
            private System.Windows.Forms.CheckBox chkClearTemporaryFilesOnExit;

            private System.Windows.Forms.GroupBox grpMaintenance;
            private System.Windows.Forms.Button btnOpenSettingsDirectory;
            private System.Windows.Forms.Button btnClearTemporaryFiles;
            private System.Windows.Forms.Button btnResetWorkspace;

            private System.Windows.Forms.Label lblSettingsDescription;
            private System.Windows.Forms.Label lblSeparator;
            private System.Windows.Forms.Button btnImportSettings;
            private System.Windows.Forms.Button btnExportSettings;
            private System.Windows.Forms.Button btnRestoreDefaults;
            private System.Windows.Forms.Button btnOK;
            private System.Windows.Forms.Button btnCancel;
            private System.Windows.Forms.Button btnApply;

            private System.Windows.Forms.FolderBrowserDialog fbdDirectory;
            private System.Windows.Forms.OpenFileDialog ofdCompiler;
            private System.Windows.Forms.OpenFileDialog ofdImportSettings;
            private System.Windows.Forms.SaveFileDialog sfdExportSettings;
            private System.Windows.Forms.FontDialog fndOptions;
            private System.Windows.Forms.ColorDialog cldOptions;
            private System.Windows.Forms.ToolTip ttpOptions;
            private System.Windows.Forms.ErrorProvider erpOptions;
        }
    }
