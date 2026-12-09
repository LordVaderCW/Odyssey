
namespace OdysseyDesktop.Forms.ToolsMenu
{
    partial class OdysseyScriptCompilerForm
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

            this.tlsCompiler = new System.Windows.Forms.ToolStrip();
            this.tsbAddScripts = new System.Windows.Forms.ToolStripButton();
            this.tsbAddFolder = new System.Windows.Forms.ToolStripButton();
            this.tsbRemoveSelected = new System.Windows.Forms.ToolStripButton();
            this.tsbClearQueue = new System.Windows.Forms.ToolStripButton();
            this.tlsSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbCompileSelected = new System.Windows.Forms.ToolStripButton();
            this.tsbCompileAll = new System.Windows.Forms.ToolStripButton();
            this.tsbCancelBuild = new System.Windows.Forms.ToolStripButton();
            this.tlsSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbSaveBuildReport = new System.Windows.Forms.ToolStripButton();

            this.grpCompilerConfiguration = new System.Windows.Forms.GroupBox();
            this.lblTargetGame = new System.Windows.Forms.Label();
            this.cboTargetGame = new System.Windows.Forms.ComboBox();
            this.lblCompilerBackend = new System.Windows.Forms.Label();
            this.cboCompilerBackend = new System.Windows.Forms.ComboBox();
            this.lblCompilerPath = new System.Windows.Forms.Label();
            this.txtCompilerPath = new System.Windows.Forms.TextBox();
            this.btnBrowseCompiler = new System.Windows.Forms.Button();
            this.lblBuildConfiguration = new System.Windows.Forms.Label();
            this.cboBuildConfiguration = new System.Windows.Forms.ComboBox();
            this.lblOutputDirectory = new System.Windows.Forms.Label();
            this.txtOutputDirectory = new System.Windows.Forms.TextBox();
            this.btnBrowseOutput = new System.Windows.Forms.Button();
            this.lblCompilerArguments = new System.Windows.Forms.Label();
            this.txtCompilerArguments = new System.Windows.Forms.TextBox();

            this.spcMain = new System.Windows.Forms.SplitContainer();
            this.spcCompiler = new System.Windows.Forms.SplitContainer();

            this.lblCompilationQueue = new System.Windows.Forms.Label();
            this.lvwCompilationQueue = new System.Windows.Forms.ListView();
            this.colScriptName = new System.Windows.Forms.ColumnHeader();
            this.colOutputFile = new System.Windows.Forms.ColumnHeader();
            this.colCompilationStatus = new System.Windows.Forms.ColumnHeader();
            this.colScriptErrors = new System.Windows.Forms.ColumnHeader();
            this.colScriptWarnings = new System.Windows.Forms.ColumnHeader();

            this.tabCompilerSettings = new System.Windows.Forms.TabControl();
            this.tpgCompilerSettings = new System.Windows.Forms.TabPage();
            this.tpgIncludeDirectories = new System.Windows.Forms.TabPage();
            this.tpgBuildOptions = new System.Windows.Forms.TabPage();

            this.prgCompilerSettings = new System.Windows.Forms.PropertyGrid();

            this.tlsIncludeDirectories = new System.Windows.Forms.ToolStrip();
            this.tsbAddIncludeDirectory = new System.Windows.Forms.ToolStripButton();
            this.tsbRemoveIncludeDirectory = new System.Windows.Forms.ToolStripButton();
            this.tsbMoveIncludeUp = new System.Windows.Forms.ToolStripButton();
            this.tsbMoveIncludeDown = new System.Windows.Forms.ToolStripButton();
            this.lvwIncludeDirectories = new System.Windows.Forms.ListView();
            this.colIncludeDirectory = new System.Windows.Forms.ColumnHeader();
            this.colIncludeStatus = new System.Windows.Forms.ColumnHeader();
            this.chkIncludeGameResources = new System.Windows.Forms.CheckBox();
            this.chkIncludeProjectResources = new System.Windows.Forms.CheckBox();

            this.chkOptimiseBytecode = new System.Windows.Forms.CheckBox();
            this.chkGenerateDebugInformation = new System.Windows.Forms.CheckBox();
            this.chkWarningsAsErrors = new System.Windows.Forms.CheckBox();
            this.chkContinueOnError = new System.Windows.Forms.CheckBox();
            this.chkValidateBytecode = new System.Windows.Forms.CheckBox();
            this.chkGenerateBuildReport = new System.Windows.Forms.CheckBox();
            this.chkIncludeSubdirectories = new System.Windows.Forms.CheckBox();
            this.chkPreserveDirectoryStructure = new System.Windows.Forms.CheckBox();
            this.chkOverwriteExistingFiles = new System.Windows.Forms.CheckBox();
            this.chkOpenOutputDirectory = new System.Windows.Forms.CheckBox();

            this.tabDiagnostics = new System.Windows.Forms.TabControl();
            this.tpgBuildOutput = new System.Windows.Forms.TabPage();
            this.tpgErrorList = new System.Windows.Forms.TabPage();
            this.tpgBuildResults = new System.Windows.Forms.TabPage();

            this.tlsBuildOutput = new System.Windows.Forms.ToolStrip();
            this.tsbClearOutput = new System.Windows.Forms.ToolStripButton();
            this.tsbSaveOutput = new System.Windows.Forms.ToolStripButton();
            this.tsbCopyOutput = new System.Windows.Forms.ToolStripButton();
            this.rtbBuildOutput = new System.Windows.Forms.RichTextBox();

            this.tlsErrorList = new System.Windows.Forms.ToolStrip();
            this.tsbShowErrors = new System.Windows.Forms.ToolStripButton();
            this.tsbShowWarnings = new System.Windows.Forms.ToolStripButton();
            this.tsbShowMessages = new System.Windows.Forms.ToolStripButton();
            this.lvwErrorList = new System.Windows.Forms.ListView();
            this.colErrorSeverity = new System.Windows.Forms.ColumnHeader();
            this.colErrorCode = new System.Windows.Forms.ColumnHeader();
            this.colErrorDescription = new System.Windows.Forms.ColumnHeader();
            this.colErrorScript = new System.Windows.Forms.ColumnHeader();
            this.colErrorLine = new System.Windows.Forms.ColumnHeader();
            this.colErrorColumn = new System.Windows.Forms.ColumnHeader();
            this.colErrorSource = new System.Windows.Forms.ColumnHeader();

            this.lvwBuildResults = new System.Windows.Forms.ListView();
            this.colResultScript = new System.Windows.Forms.ColumnHeader();
            this.colResultOutput = new System.Windows.Forms.ColumnHeader();
            this.colResultSize = new System.Windows.Forms.ColumnHeader();
            this.colResultDuration = new System.Windows.Forms.ColumnHeader();
            this.colResultStatus = new System.Windows.Forms.ColumnHeader();

            this.pnlFooter = new System.Windows.Forms.Panel();
            this.prbBuildProgress = new System.Windows.Forms.ProgressBar();
            this.lblBuildProgress = new System.Windows.Forms.Label();
            this.btnCompileSelected = new System.Windows.Forms.Button();
            this.btnCompileAll = new System.Windows.Forms.Button();
            this.btnCancelBuild = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();

            this.stsCompiler = new System.Windows.Forms.StatusStrip();
            this.stlStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlQueuedCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlSucceededCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlFailedCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlErrorCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlWarningCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlElapsedTime = new System.Windows.Forms.ToolStripStatusLabel();

            this.cmsCompilationQueue = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuQueueCompileSelected = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQueueSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuQueueOpenScript = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQueueOpenSourceLocation = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQueueOpenOutputLocation = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQueueSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuQueueRemoveSelected = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQueueClear = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQueueSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuQueueMoveUp = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQueueMoveDown = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQueueProperties = new System.Windows.Forms.ToolStripMenuItem();

            this.cmsErrorList = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuErrorGoToSource = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuErrorCopy = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuErrorCopyAll = new System.Windows.Forms.ToolStripMenuItem();

            this.ofdSourceScripts = new System.Windows.Forms.OpenFileDialog();
            this.ofdCompilerExecutable = new System.Windows.Forms.OpenFileDialog();
            this.fbdSourceDirectory = new System.Windows.Forms.FolderBrowserDialog();
            this.fbdOutputDirectory = new System.Windows.Forms.FolderBrowserDialog();
            this.fbdIncludeDirectory = new System.Windows.Forms.FolderBrowserDialog();
            this.sfdBuildReport = new System.Windows.Forms.SaveFileDialog();

            this.erpCompiler = new System.Windows.Forms.ErrorProvider(this.components);
            this.ttpCompiler = new System.Windows.Forms.ToolTip(this.components);
            this.bgwCompilation = new System.ComponentModel.BackgroundWorker();

            this.components.Add(this.ofdSourceScripts);
            this.components.Add(this.ofdCompilerExecutable);
            this.components.Add(this.fbdSourceDirectory);
            this.components.Add(this.fbdOutputDirectory);
            this.components.Add(this.fbdIncludeDirectory);
            this.components.Add(this.sfdBuildReport);
            this.components.Add(this.bgwCompilation);

            this.pnlHeader.SuspendLayout();
            this.tlsCompiler.SuspendLayout();
            this.grpCompilerConfiguration.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.spcMain)).BeginInit();
            this.spcMain.Panel1.SuspendLayout();
            this.spcMain.Panel2.SuspendLayout();
            this.spcMain.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.spcCompiler)).BeginInit();
            this.spcCompiler.Panel1.SuspendLayout();
            this.spcCompiler.Panel2.SuspendLayout();
            this.spcCompiler.SuspendLayout();

            this.tabCompilerSettings.SuspendLayout();
            this.tpgCompilerSettings.SuspendLayout();
            this.tpgIncludeDirectories.SuspendLayout();
            this.tpgBuildOptions.SuspendLayout();
            this.tlsIncludeDirectories.SuspendLayout();

            this.tabDiagnostics.SuspendLayout();
            this.tpgBuildOutput.SuspendLayout();
            this.tpgErrorList.SuspendLayout();
            this.tpgBuildResults.SuspendLayout();
            this.tlsBuildOutput.SuspendLayout();
            this.tlsErrorList.SuspendLayout();

            this.pnlFooter.SuspendLayout();
            this.stsCompiler.SuspendLayout();
            this.cmsCompilationQueue.SuspendLayout();
            this.cmsErrorList.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.erpCompiler)).BeginInit();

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
            this.lblFormTitle.Text = "Script Compiler";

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
                "Compile, validate and build NWScript resources for Odyssey Engine games.";

            //
            // tlsCompiler
            //
            this.tlsCompiler.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.tlsCompiler.AutoSize = false;
            this.tlsCompiler.Dock = System.Windows.Forms.DockStyle.None;
            this.tlsCompiler.GripStyle =
                System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsCompiler.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[] {
                    this.tsbAddScripts,
                    this.tsbAddFolder,
                    this.tsbRemoveSelected,
                    this.tsbClearQueue,
                    this.tlsSeparator1,
                    this.tsbCompileSelected,
                    this.tsbCompileAll,
                    this.tsbCancelBuild,
                    this.tlsSeparator2,
                    this.tsbSaveBuildReport});
            this.tlsCompiler.Location = new System.Drawing.Point(0, 72);
            this.tlsCompiler.Name = "tlsCompiler";
            this.tlsCompiler.Size = new System.Drawing.Size(1050, 28);
            this.tlsCompiler.TabIndex = 1;

            //
            // tsbAddScripts
            //
            this.tsbAddScripts.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbAddScripts.Name = "tsbAddScripts";
            this.tsbAddScripts.Text = "Add Scripts...";

            //
            // tsbAddFolder
            //
            this.tsbAddFolder.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbAddFolder.Name = "tsbAddFolder";
            this.tsbAddFolder.Text = "Add Folder...";

            //
            // tsbRemoveSelected
            //
            this.tsbRemoveSelected.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRemoveSelected.Enabled = false;
            this.tsbRemoveSelected.Name = "tsbRemoveSelected";
            this.tsbRemoveSelected.Text = "Remove Selected";

            //
            // tsbClearQueue
            //
            this.tsbClearQueue.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbClearQueue.Enabled = false;
            this.tsbClearQueue.Name = "tsbClearQueue";
            this.tsbClearQueue.Text = "Clear Queue";

            //
            // tlsSeparator1
            //
            this.tlsSeparator1.Name = "tlsSeparator1";

            //
            // tsbCompileSelected
            //
            this.tsbCompileSelected.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbCompileSelected.Enabled = false;
            this.tsbCompileSelected.Name = "tsbCompileSelected";
            this.tsbCompileSelected.Text = "Compile Selected";

            //
            // tsbCompileAll
            //
            this.tsbCompileAll.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbCompileAll.Enabled = false;
            this.tsbCompileAll.Name = "tsbCompileAll";
            this.tsbCompileAll.Text = "Compile All";

            //
            // tsbCancelBuild
            //
            this.tsbCancelBuild.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbCancelBuild.Enabled = false;
            this.tsbCancelBuild.Name = "tsbCancelBuild";
            this.tsbCancelBuild.Text = "Cancel Build";

            //
            // tlsSeparator2
            //
            this.tlsSeparator2.Name = "tlsSeparator2";

            //
            // tsbSaveBuildReport
            //
            this.tsbSaveBuildReport.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbSaveBuildReport.Name = "tsbSaveBuildReport";
            this.tsbSaveBuildReport.Text = "Save Build Report...";

            //
            // grpCompilerConfiguration
            //
            this.grpCompilerConfiguration.Anchor =
                ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Left |
                    System.Windows.Forms.AnchorStyles.Right));
            this.grpCompilerConfiguration.Controls.Add(this.lblTargetGame);
            this.grpCompilerConfiguration.Controls.Add(this.cboTargetGame);
            this.grpCompilerConfiguration.Controls.Add(this.lblCompilerBackend);
            this.grpCompilerConfiguration.Controls.Add(this.cboCompilerBackend);
            this.grpCompilerConfiguration.Controls.Add(this.lblCompilerPath);
            this.grpCompilerConfiguration.Controls.Add(this.txtCompilerPath);
            this.grpCompilerConfiguration.Controls.Add(this.btnBrowseCompiler);
            this.grpCompilerConfiguration.Controls.Add(this.lblBuildConfiguration);
            this.grpCompilerConfiguration.Controls.Add(this.cboBuildConfiguration);
            this.grpCompilerConfiguration.Controls.Add(this.lblOutputDirectory);
            this.grpCompilerConfiguration.Controls.Add(this.txtOutputDirectory);
            this.grpCompilerConfiguration.Controls.Add(this.btnBrowseOutput);
            this.grpCompilerConfiguration.Controls.Add(this.lblCompilerArguments);
            this.grpCompilerConfiguration.Controls.Add(this.txtCompilerArguments);
            this.grpCompilerConfiguration.Location =
                new System.Drawing.Point(12, 110);
            this.grpCompilerConfiguration.Name = "grpCompilerConfiguration";
            this.grpCompilerConfiguration.Size =
                new System.Drawing.Size(1026, 112);
            this.grpCompilerConfiguration.TabIndex = 2;
            this.grpCompilerConfiguration.TabStop = false;
            this.grpCompilerConfiguration.Text = "Compiler Configuration";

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
            this.cboTargetGame.Location = new System.Drawing.Point(120, 20);
            this.cboTargetGame.Name = "cboTargetGame";
            this.cboTargetGame.Size = new System.Drawing.Size(365, 21);
            this.cboTargetGame.TabIndex = 1;

            //
            // lblCompilerBackend
            //
            this.lblCompilerBackend.AutoSize = true;
            this.lblCompilerBackend.Location = new System.Drawing.Point(12, 51);
            this.lblCompilerBackend.Name = "lblCompilerBackend";
            this.lblCompilerBackend.TabIndex = 2;
            this.lblCompilerBackend.Text = "Compiler:";

            //
            // cboCompilerBackend
            //
            this.cboCompilerBackend.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCompilerBackend.FormattingEnabled = true;
            this.cboCompilerBackend.Items.AddRange(new object[] {
                "Select a compiler...",
                "Odyssey SDK Compiler",
                "External NWScript Compiler"});
            this.cboCompilerBackend.Location = new System.Drawing.Point(120, 48);
            this.cboCompilerBackend.Name = "cboCompilerBackend";
            this.cboCompilerBackend.Size = new System.Drawing.Size(365, 21);
            this.cboCompilerBackend.TabIndex = 3;

            //
            // lblCompilerPath
            //
            this.lblCompilerPath.AutoSize = true;
            this.lblCompilerPath.Location = new System.Drawing.Point(12, 79);
            this.lblCompilerPath.Name = "lblCompilerPath";
            this.lblCompilerPath.TabIndex = 4;
            this.lblCompilerPath.Text = "Compiler Path:";

            //
            // txtCompilerPath
            //
            this.txtCompilerPath.Location = new System.Drawing.Point(120, 76);
            this.txtCompilerPath.Name = "txtCompilerPath";
            this.txtCompilerPath.Size = new System.Drawing.Size(285, 20);
            this.txtCompilerPath.TabIndex = 5;

            //
            // btnBrowseCompiler
            //
            this.btnBrowseCompiler.Location = new System.Drawing.Point(411, 74);
            this.btnBrowseCompiler.Name = "btnBrowseCompiler";
            this.btnBrowseCompiler.Size = new System.Drawing.Size(74, 24);
            this.btnBrowseCompiler.TabIndex = 6;
            this.btnBrowseCompiler.Text = "Browse...";
            this.btnBrowseCompiler.UseVisualStyleBackColor = true;

            //
            // lblBuildConfiguration
            //
            this.lblBuildConfiguration.AutoSize = true;
            this.lblBuildConfiguration.Location =
                new System.Drawing.Point(505, 23);
            this.lblBuildConfiguration.Name = "lblBuildConfiguration";
            this.lblBuildConfiguration.TabIndex = 7;
            this.lblBuildConfiguration.Text = "Build Configuration:";

            //
            // cboBuildConfiguration
            //
            this.cboBuildConfiguration.Anchor =
                ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Left |
                    System.Windows.Forms.AnchorStyles.Right));
            this.cboBuildConfiguration.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBuildConfiguration.FormattingEnabled = true;
            this.cboBuildConfiguration.Items.AddRange(new object[] {
                "Debug",
                "Release",
                "Custom"});
            this.cboBuildConfiguration.Location =
                new System.Drawing.Point(630, 20);
            this.cboBuildConfiguration.Name = "cboBuildConfiguration";
            this.cboBuildConfiguration.Size = new System.Drawing.Size(382, 21);
            this.cboBuildConfiguration.TabIndex = 8;

            //
            // lblOutputDirectory
            //
            this.lblOutputDirectory.AutoSize = true;
            this.lblOutputDirectory.Location = new System.Drawing.Point(505, 51);
            this.lblOutputDirectory.Name = "lblOutputDirectory";
            this.lblOutputDirectory.TabIndex = 9;
            this.lblOutputDirectory.Text = "Output Directory:";

            //
            // txtOutputDirectory
            //
            this.txtOutputDirectory.Anchor =
                ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Left |
                    System.Windows.Forms.AnchorStyles.Right));
            this.txtOutputDirectory.Location = new System.Drawing.Point(630, 48);
            this.txtOutputDirectory.Name = "txtOutputDirectory";
            this.txtOutputDirectory.Size = new System.Drawing.Size(302, 20);
            this.txtOutputDirectory.TabIndex = 10;

            //
            // btnBrowseOutput
            //
            this.btnBrowseOutput.Anchor =
                ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Right));
            this.btnBrowseOutput.Location = new System.Drawing.Point(938, 46);
            this.btnBrowseOutput.Name = "btnBrowseOutput";
            this.btnBrowseOutput.Size = new System.Drawing.Size(74, 24);
            this.btnBrowseOutput.TabIndex = 11;
            this.btnBrowseOutput.Text = "Browse...";
            this.btnBrowseOutput.UseVisualStyleBackColor = true;

            //
            // lblCompilerArguments
            //
            this.lblCompilerArguments.AutoSize = true;
            this.lblCompilerArguments.Location =
                new System.Drawing.Point(505, 79);
            this.lblCompilerArguments.Name = "lblCompilerArguments";
            this.lblCompilerArguments.TabIndex = 12;
            this.lblCompilerArguments.Text = "Arguments:";

            //
            // txtCompilerArguments
            //
            this.txtCompilerArguments.Anchor =
                ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Left |
                    System.Windows.Forms.AnchorStyles.Right));
            this.txtCompilerArguments.Location =
                new System.Drawing.Point(630, 76);
            this.txtCompilerArguments.Name = "txtCompilerArguments";
            this.txtCompilerArguments.Size = new System.Drawing.Size(382, 20);
            this.txtCompilerArguments.TabIndex = 13;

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
            this.spcMain.Location = new System.Drawing.Point(12, 234);
            this.spcMain.Name = "spcMain";
            this.spcMain.Orientation = System.Windows.Forms.Orientation.Horizontal;

            //
            // spcMain.Panel1
            //
            this.spcMain.Panel1.Controls.Add(this.spcCompiler);

            //
            // spcMain.Panel2
            //
            this.spcMain.Panel2.Controls.Add(this.tabDiagnostics);

            this.spcMain.Size = new System.Drawing.Size(1026, 556);
            this.spcMain.SplitterWidth = 6;
            this.spcMain.SplitterDistance = 370;
            this.spcMain.Panel1MinSize = 120;
            this.spcMain.Panel2MinSize = 80;
            this.spcMain.TabIndex = 3;

            //
            // spcCompiler
            //
            this.spcCompiler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spcCompiler.FixedPanel = System.Windows.Forms.FixedPanel.None;
            this.spcCompiler.IsSplitterFixed = false;
            this.spcCompiler.Location = new System.Drawing.Point(0, 0);
            this.spcCompiler.Name = "spcCompiler";

            //
            // spcCompiler.Panel1
            //
            this.spcCompiler.Panel1.Controls.Add(this.lvwCompilationQueue);
            this.spcCompiler.Panel1.Controls.Add(this.lblCompilationQueue);

            //
            // spcCompiler.Panel2
            //
            this.spcCompiler.Panel2.Controls.Add(this.tabCompilerSettings);

            this.spcCompiler.Size = new System.Drawing.Size(1026, 234);
            this.spcCompiler.SplitterWidth = 6;
            this.spcCompiler.SplitterDistance = 650;
            this.spcCompiler.Panel1MinSize = 240;
            this.spcCompiler.Panel2MinSize = 240;
            this.spcCompiler.TabIndex = 0;

            //
            // lblCompilationQueue
            //
            this.lblCompilationQueue.BackColor =
                System.Drawing.SystemColors.ControlLight;
            this.lblCompilationQueue.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCompilationQueue.Font = new System.Drawing.Font(
                "Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblCompilationQueue.Location = new System.Drawing.Point(0, 0);
            this.lblCompilationQueue.Name = "lblCompilationQueue";
            this.lblCompilationQueue.Padding =
                new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.lblCompilationQueue.Size = new System.Drawing.Size(650, 24);
            this.lblCompilationQueue.TabIndex = 0;
            this.lblCompilationQueue.Text = "Compilation Queue";
            this.lblCompilationQueue.TextAlign =
                System.Drawing.ContentAlignment.MiddleLeft;

            //
            // lvwCompilationQueue
            //
            this.lvwCompilationQueue.AllowColumnReorder = true;
            this.lvwCompilationQueue.AllowDrop = true;
            this.lvwCompilationQueue.Columns.AddRange(
                new System.Windows.Forms.ColumnHeader[] {
                    this.colScriptName,
                    this.colOutputFile,
                    this.colCompilationStatus,
                    this.colScriptErrors,
                    this.colScriptWarnings});
            this.lvwCompilationQueue.ContextMenuStrip = this.cmsCompilationQueue;
            this.lvwCompilationQueue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwCompilationQueue.FullRowSelect = true;
            this.lvwCompilationQueue.HideSelection = false;
            this.lvwCompilationQueue.Location = new System.Drawing.Point(0, 24);
            this.lvwCompilationQueue.MultiSelect = true;
            this.lvwCompilationQueue.Name = "lvwCompilationQueue";
            this.lvwCompilationQueue.ShowItemToolTips = true;
            this.lvwCompilationQueue.Size = new System.Drawing.Size(650, 210);
            this.lvwCompilationQueue.TabIndex = 1;
            this.lvwCompilationQueue.UseCompatibleStateImageBehavior = false;
            this.lvwCompilationQueue.View = System.Windows.Forms.View.Details;

            //
            // colScriptName
            //
            this.colScriptName.Text = "Script Name";
            this.colScriptName.Width = 180;

            //
            // colOutputFile
            //
            this.colOutputFile.Text = "Output File";
            this.colOutputFile.Width = 170;

            //
            // colCompilationStatus
            //
            this.colCompilationStatus.Text = "Status";
            this.colCompilationStatus.Width = 120;

            //
            // colScriptErrors
            //
            this.colScriptErrors.Text = "Errors";
            this.colScriptErrors.TextAlign =
                System.Windows.Forms.HorizontalAlignment.Right;
            this.colScriptErrors.Width = 70;

            //
            // colScriptWarnings
            //
            this.colScriptWarnings.Text = "Warnings";
            this.colScriptWarnings.TextAlign =
                System.Windows.Forms.HorizontalAlignment.Right;
            this.colScriptWarnings.Width = 85;

            //
            // tabCompilerSettings
            //
            this.tabCompilerSettings.Controls.Add(this.tpgCompilerSettings);
            this.tabCompilerSettings.Controls.Add(this.tpgIncludeDirectories);
            this.tabCompilerSettings.Controls.Add(this.tpgBuildOptions);
            this.tabCompilerSettings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabCompilerSettings.Location = new System.Drawing.Point(0, 0);
            this.tabCompilerSettings.Name = "tabCompilerSettings";
            this.tabCompilerSettings.SelectedIndex = 0;
            this.tabCompilerSettings.Size = new System.Drawing.Size(370, 234);
            this.tabCompilerSettings.TabIndex = 0;

            //
            // tpgCompilerSettings
            //
            this.tpgCompilerSettings.Controls.Add(this.prgCompilerSettings);
            this.tpgCompilerSettings.Location = new System.Drawing.Point(4, 22);
            this.tpgCompilerSettings.Name = "tpgCompilerSettings";
            this.tpgCompilerSettings.Padding = new System.Windows.Forms.Padding(3);
            this.tpgCompilerSettings.Size = new System.Drawing.Size(362, 208);
            this.tpgCompilerSettings.TabIndex = 0;
            this.tpgCompilerSettings.Text = "Compiler Settings";
            this.tpgCompilerSettings.UseVisualStyleBackColor = true;

            //
            // prgCompilerSettings
            //
            this.prgCompilerSettings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.prgCompilerSettings.HelpVisible = true;
            this.prgCompilerSettings.Location = new System.Drawing.Point(3, 3);
            this.prgCompilerSettings.Name = "prgCompilerSettings";
            this.prgCompilerSettings.PropertySort =
                System.Windows.Forms.PropertySort.Categorized;
            this.prgCompilerSettings.Size = new System.Drawing.Size(356, 202);
            this.prgCompilerSettings.TabIndex = 0;
            this.prgCompilerSettings.ToolbarVisible = true;

            //
            // tpgIncludeDirectories
            //
            this.tpgIncludeDirectories.Controls.Add(this.lvwIncludeDirectories);
            this.tpgIncludeDirectories.Controls.Add(this.tlsIncludeDirectories);
            this.tpgIncludeDirectories.Controls.Add(this.chkIncludeGameResources);
            this.tpgIncludeDirectories.Controls.Add(this.chkIncludeProjectResources);
            this.tpgIncludeDirectories.Location = new System.Drawing.Point(4, 22);
            this.tpgIncludeDirectories.Name = "tpgIncludeDirectories";
            this.tpgIncludeDirectories.Padding = new System.Windows.Forms.Padding(3);
            this.tpgIncludeDirectories.Size = new System.Drawing.Size(362, 208);
            this.tpgIncludeDirectories.TabIndex = 1;
            this.tpgIncludeDirectories.Text = "Include Directories";
            this.tpgIncludeDirectories.UseVisualStyleBackColor = true;

            //
            // tlsIncludeDirectories
            //
            this.tlsIncludeDirectories.GripStyle =
                System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsIncludeDirectories.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[] {
                    this.tsbAddIncludeDirectory,
                    this.tsbRemoveIncludeDirectory,
                    this.tsbMoveIncludeUp,
                    this.tsbMoveIncludeDown});
            this.tlsIncludeDirectories.Location = new System.Drawing.Point(3, 3);
            this.tlsIncludeDirectories.Name = "tlsIncludeDirectories";
            this.tlsIncludeDirectories.Size = new System.Drawing.Size(356, 25);
            this.tlsIncludeDirectories.TabIndex = 0;

            //
            // tsbAddIncludeDirectory
            //
            this.tsbAddIncludeDirectory.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbAddIncludeDirectory.Name = "tsbAddIncludeDirectory";
            this.tsbAddIncludeDirectory.Text = "Add...";

            //
            // tsbRemoveIncludeDirectory
            //
            this.tsbRemoveIncludeDirectory.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRemoveIncludeDirectory.Name = "tsbRemoveIncludeDirectory";
            this.tsbRemoveIncludeDirectory.Text = "Remove";

            //
            // tsbMoveIncludeUp
            //
            this.tsbMoveIncludeUp.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbMoveIncludeUp.Name = "tsbMoveIncludeUp";
            this.tsbMoveIncludeUp.Text = "Move Up";

            //
            // tsbMoveIncludeDown
            //
            this.tsbMoveIncludeDown.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbMoveIncludeDown.Name = "tsbMoveIncludeDown";
            this.tsbMoveIncludeDown.Text = "Move Down";

            //
            // lvwIncludeDirectories
            //
            this.lvwIncludeDirectories.Anchor =
                ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Bottom |
                    System.Windows.Forms.AnchorStyles.Left |
                    System.Windows.Forms.AnchorStyles.Right));
            this.lvwIncludeDirectories.Columns.AddRange(
                new System.Windows.Forms.ColumnHeader[] {
                    this.colIncludeDirectory,
                    this.colIncludeStatus});
            this.lvwIncludeDirectories.FullRowSelect = true;
            this.lvwIncludeDirectories.HideSelection = false;
            this.lvwIncludeDirectories.Location = new System.Drawing.Point(3, 31);
            this.lvwIncludeDirectories.MultiSelect = false;
            this.lvwIncludeDirectories.Name = "lvwIncludeDirectories";
            this.lvwIncludeDirectories.ShowItemToolTips = true;
            this.lvwIncludeDirectories.Size = new System.Drawing.Size(356, 125);
            this.lvwIncludeDirectories.TabIndex = 1;
            this.lvwIncludeDirectories.UseCompatibleStateImageBehavior = false;
            this.lvwIncludeDirectories.View = System.Windows.Forms.View.Details;

            //
            // colIncludeDirectory
            //
            this.colIncludeDirectory.Text = "Include Directory";
            this.colIncludeDirectory.Width = 245;

            //
            // colIncludeStatus
            //
            this.colIncludeStatus.Text = "Status";
            this.colIncludeStatus.Width = 85;

            //
            // chkIncludeGameResources
            //
            this.chkIncludeGameResources.Anchor =
                ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Bottom |
                    System.Windows.Forms.AnchorStyles.Left));
            this.chkIncludeGameResources.AutoSize = true;
            this.chkIncludeGameResources.Checked = true;
            this.chkIncludeGameResources.CheckState =
                System.Windows.Forms.CheckState.Checked;
            this.chkIncludeGameResources.Location =
                new System.Drawing.Point(6, 162);
            this.chkIncludeGameResources.Name = "chkIncludeGameResources";
            this.chkIncludeGameResources.TabIndex = 2;
            this.chkIncludeGameResources.Text = "Resolve includes from game resources";
            this.chkIncludeGameResources.UseVisualStyleBackColor = true;

            //
            // chkIncludeProjectResources
            //
            this.chkIncludeProjectResources.Anchor =
                ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Bottom |
                    System.Windows.Forms.AnchorStyles.Left));
            this.chkIncludeProjectResources.AutoSize = true;
            this.chkIncludeProjectResources.Checked = true;
            this.chkIncludeProjectResources.CheckState =
                System.Windows.Forms.CheckState.Checked;
            this.chkIncludeProjectResources.Location =
                new System.Drawing.Point(6, 184);
            this.chkIncludeProjectResources.Name = "chkIncludeProjectResources";
            this.chkIncludeProjectResources.TabIndex = 3;
            this.chkIncludeProjectResources.Text =
                "Resolve includes from active project";
            this.chkIncludeProjectResources.UseVisualStyleBackColor = true;

            //
            // tpgBuildOptions
            //
            this.tpgBuildOptions.AutoScroll = true;
            this.tpgBuildOptions.Controls.Add(this.chkOptimiseBytecode);
            this.tpgBuildOptions.Controls.Add(this.chkGenerateDebugInformation);
            this.tpgBuildOptions.Controls.Add(this.chkWarningsAsErrors);
            this.tpgBuildOptions.Controls.Add(this.chkContinueOnError);
            this.tpgBuildOptions.Controls.Add(this.chkValidateBytecode);
            this.tpgBuildOptions.Controls.Add(this.chkGenerateBuildReport);
            this.tpgBuildOptions.Controls.Add(this.chkIncludeSubdirectories);
            this.tpgBuildOptions.Controls.Add(this.chkPreserveDirectoryStructure);
            this.tpgBuildOptions.Controls.Add(this.chkOverwriteExistingFiles);
            this.tpgBuildOptions.Controls.Add(this.chkOpenOutputDirectory);
            this.tpgBuildOptions.Location = new System.Drawing.Point(4, 22);
            this.tpgBuildOptions.Name = "tpgBuildOptions";
            this.tpgBuildOptions.Padding = new System.Windows.Forms.Padding(3);
            this.tpgBuildOptions.Size = new System.Drawing.Size(362, 208);
            this.tpgBuildOptions.TabIndex = 2;
            this.tpgBuildOptions.Text = "Build Options";
            this.tpgBuildOptions.UseVisualStyleBackColor = true;

            //
            // chkOptimiseBytecode
            //
            this.chkOptimiseBytecode.AutoSize = true;
            this.chkOptimiseBytecode.Checked = true;
            this.chkOptimiseBytecode.CheckState =
                System.Windows.Forms.CheckState.Checked;
            this.chkOptimiseBytecode.Location = new System.Drawing.Point(10, 10);
            this.chkOptimiseBytecode.Name = "chkOptimiseBytecode";
            this.chkOptimiseBytecode.TabIndex = 0;
            this.chkOptimiseBytecode.Text = "Optimise compiled bytecode";
            this.chkOptimiseBytecode.UseVisualStyleBackColor = true;

            //
            // chkGenerateDebugInformation
            //
            this.chkGenerateDebugInformation.AutoSize = true;
            this.chkGenerateDebugInformation.Location =
                new System.Drawing.Point(10, 32);
            this.chkGenerateDebugInformation.Name = "chkGenerateDebugInformation";
            this.chkGenerateDebugInformation.TabIndex = 1;
            this.chkGenerateDebugInformation.Text = "Generate debug information";
            this.chkGenerateDebugInformation.UseVisualStyleBackColor = true;

            //
            // chkWarningsAsErrors
            //
            this.chkWarningsAsErrors.AutoSize = true;
            this.chkWarningsAsErrors.Location = new System.Drawing.Point(10, 54);
            this.chkWarningsAsErrors.Name = "chkWarningsAsErrors";
            this.chkWarningsAsErrors.TabIndex = 2;
            this.chkWarningsAsErrors.Text = "Treat warnings as errors";
            this.chkWarningsAsErrors.UseVisualStyleBackColor = true;

            //
            // chkContinueOnError
            //
            this.chkContinueOnError.AutoSize = true;
            this.chkContinueOnError.Checked = true;
            this.chkContinueOnError.CheckState =
                System.Windows.Forms.CheckState.Checked;
            this.chkContinueOnError.Location = new System.Drawing.Point(10, 76);
            this.chkContinueOnError.Name = "chkContinueOnError";
            this.chkContinueOnError.TabIndex = 3;
            this.chkContinueOnError.Text = "Continue compilation on error";
            this.chkContinueOnError.UseVisualStyleBackColor = true;

            //
            // chkValidateBytecode
            //
            this.chkValidateBytecode.AutoSize = true;
            this.chkValidateBytecode.Checked = true;
            this.chkValidateBytecode.CheckState =
                System.Windows.Forms.CheckState.Checked;
            this.chkValidateBytecode.Location = new System.Drawing.Point(10, 98);
            this.chkValidateBytecode.Name = "chkValidateBytecode";
            this.chkValidateBytecode.TabIndex = 4;
            this.chkValidateBytecode.Text = "Validate generated bytecode";
            this.chkValidateBytecode.UseVisualStyleBackColor = true;

            //
            // chkGenerateBuildReport
            //
            this.chkGenerateBuildReport.AutoSize = true;
            this.chkGenerateBuildReport.Checked = true;
            this.chkGenerateBuildReport.CheckState =
                System.Windows.Forms.CheckState.Checked;
            this.chkGenerateBuildReport.Location =
                new System.Drawing.Point(10, 120);
            this.chkGenerateBuildReport.Name = "chkGenerateBuildReport";
            this.chkGenerateBuildReport.TabIndex = 5;
            this.chkGenerateBuildReport.Text = "Generate build report";
            this.chkGenerateBuildReport.UseVisualStyleBackColor = true;

            //
            // chkIncludeSubdirectories
            //
            this.chkIncludeSubdirectories.AutoSize = true;
            this.chkIncludeSubdirectories.Checked = true;
            this.chkIncludeSubdirectories.CheckState =
                System.Windows.Forms.CheckState.Checked;
            this.chkIncludeSubdirectories.Location =
                new System.Drawing.Point(10, 142);
            this.chkIncludeSubdirectories.Name = "chkIncludeSubdirectories";
            this.chkIncludeSubdirectories.TabIndex = 6;
            this.chkIncludeSubdirectories.Text = "Include source subdirectories";
            this.chkIncludeSubdirectories.UseVisualStyleBackColor = true;

            //
            // chkPreserveDirectoryStructure
            //
            this.chkPreserveDirectoryStructure.AutoSize = true;
            this.chkPreserveDirectoryStructure.Checked = true;
            this.chkPreserveDirectoryStructure.CheckState =
                System.Windows.Forms.CheckState.Checked;
            this.chkPreserveDirectoryStructure.Location =
                new System.Drawing.Point(10, 164);
            this.chkPreserveDirectoryStructure.Name =
                "chkPreserveDirectoryStructure";
            this.chkPreserveDirectoryStructure.TabIndex = 7;
            this.chkPreserveDirectoryStructure.Text = "Preserve directory structure";
            this.chkPreserveDirectoryStructure.UseVisualStyleBackColor = true;

            //
            // chkOverwriteExistingFiles
            //
            this.chkOverwriteExistingFiles.AutoSize = true;
            this.chkOverwriteExistingFiles.Location =
                new System.Drawing.Point(10, 186);
            this.chkOverwriteExistingFiles.Name = "chkOverwriteExistingFiles";
            this.chkOverwriteExistingFiles.TabIndex = 8;
            this.chkOverwriteExistingFiles.Text = "Overwrite existing compiled files";
            this.chkOverwriteExistingFiles.UseVisualStyleBackColor = true;

            //
            // chkOpenOutputDirectory
            //
            this.chkOpenOutputDirectory.AutoSize = true;
            this.chkOpenOutputDirectory.Location =
                new System.Drawing.Point(10, 208);
            this.chkOpenOutputDirectory.Name = "chkOpenOutputDirectory";
            this.chkOpenOutputDirectory.TabIndex = 9;
            this.chkOpenOutputDirectory.Text = "Open output directory after compilation";
            this.chkOpenOutputDirectory.UseVisualStyleBackColor = true;

            //
            // tabDiagnostics
            //
            this.tabDiagnostics.Controls.Add(this.tpgBuildOutput);
            this.tabDiagnostics.Controls.Add(this.tpgErrorList);
            this.tabDiagnostics.Controls.Add(this.tpgBuildResults);
            this.tabDiagnostics.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabDiagnostics.Location = new System.Drawing.Point(0, 0);
            this.tabDiagnostics.Name = "tabDiagnostics";
            this.tabDiagnostics.SelectedIndex = 0;
            this.tabDiagnostics.Size = new System.Drawing.Size(1026, 140);
            this.tabDiagnostics.TabIndex = 0;

            //
            // tpgBuildOutput
            //
            this.tpgBuildOutput.Controls.Add(this.rtbBuildOutput);
            this.tpgBuildOutput.Controls.Add(this.tlsBuildOutput);
            this.tpgBuildOutput.Location = new System.Drawing.Point(4, 22);
            this.tpgBuildOutput.Name = "tpgBuildOutput";
            this.tpgBuildOutput.Padding = new System.Windows.Forms.Padding(3);
            this.tpgBuildOutput.Size = new System.Drawing.Size(1018, 114);
            this.tpgBuildOutput.TabIndex = 0;
            this.tpgBuildOutput.Text = "Build Output";
            this.tpgBuildOutput.UseVisualStyleBackColor = true;

            //
            // tlsBuildOutput
            //
            this.tlsBuildOutput.GripStyle =
                System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsBuildOutput.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[] {
                    this.tsbClearOutput,
                    this.tsbSaveOutput,
                    this.tsbCopyOutput});
            this.tlsBuildOutput.Location = new System.Drawing.Point(3, 3);
            this.tlsBuildOutput.Name = "tlsBuildOutput";
            this.tlsBuildOutput.Size = new System.Drawing.Size(1012, 25);
            this.tlsBuildOutput.TabIndex = 0;

            //
            // tsbClearOutput
            //
            this.tsbClearOutput.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbClearOutput.Name = "tsbClearOutput";
            this.tsbClearOutput.Text = "Clear Output";

            //
            // tsbSaveOutput
            //
            this.tsbSaveOutput.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbSaveOutput.Name = "tsbSaveOutput";
            this.tsbSaveOutput.Text = "Save Output...";

            //
            // tsbCopyOutput
            //
            this.tsbCopyOutput.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbCopyOutput.Name = "tsbCopyOutput";
            this.tsbCopyOutput.Text = "Copy Output";

            //
            // rtbBuildOutput
            //
            this.rtbBuildOutput.BackColor = System.Drawing.SystemColors.Window;
            this.rtbBuildOutput.BorderStyle =
                System.Windows.Forms.BorderStyle.FixedSingle;
            this.rtbBuildOutput.DetectUrls = false;
            this.rtbBuildOutput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbBuildOutput.Font = new System.Drawing.Font("Consolas", 9F);
            this.rtbBuildOutput.Location = new System.Drawing.Point(3, 28);
            this.rtbBuildOutput.Name = "rtbBuildOutput";
            this.rtbBuildOutput.ReadOnly = true;
            this.rtbBuildOutput.ScrollBars =
                System.Windows.Forms.RichTextBoxScrollBars.Both;
            this.rtbBuildOutput.Size = new System.Drawing.Size(1012, 83);
            this.rtbBuildOutput.TabIndex = 1;
            this.rtbBuildOutput.Text =
                "Odyssey Script Compiler - Ready.\r\n" +
                "No compilation operation has been started.";
            this.rtbBuildOutput.WordWrap = false;

            //
            // tpgErrorList
            //
            this.tpgErrorList.Controls.Add(this.lvwErrorList);
            this.tpgErrorList.Controls.Add(this.tlsErrorList);
            this.tpgErrorList.Location = new System.Drawing.Point(4, 22);
            this.tpgErrorList.Name = "tpgErrorList";
            this.tpgErrorList.Padding = new System.Windows.Forms.Padding(3);
            this.tpgErrorList.Size = new System.Drawing.Size(1018, 114);
            this.tpgErrorList.TabIndex = 1;
            this.tpgErrorList.Text = "Error List";
            this.tpgErrorList.UseVisualStyleBackColor = true;

            //
            // tlsErrorList
            //
            this.tlsErrorList.GripStyle =
                System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsErrorList.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[] {
                    this.tsbShowErrors,
                    this.tsbShowWarnings,
                    this.tsbShowMessages});
            this.tlsErrorList.Location = new System.Drawing.Point(3, 3);
            this.tlsErrorList.Name = "tlsErrorList";
            this.tlsErrorList.Size = new System.Drawing.Size(1012, 25);
            this.tlsErrorList.TabIndex = 0;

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
            // lvwErrorList
            //
            this.lvwErrorList.AllowColumnReorder = true;
            this.lvwErrorList.Columns.AddRange(
                new System.Windows.Forms.ColumnHeader[] {
                    this.colErrorSeverity,
                    this.colErrorCode,
                    this.colErrorDescription,
                    this.colErrorScript,
                    this.colErrorLine,
                    this.colErrorColumn,
                    this.colErrorSource});
            this.lvwErrorList.ContextMenuStrip = this.cmsErrorList;
            this.lvwErrorList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwErrorList.FullRowSelect = true;
            this.lvwErrorList.GridLines = true;
            this.lvwErrorList.HideSelection = false;
            this.lvwErrorList.Location = new System.Drawing.Point(3, 28);
            this.lvwErrorList.Name = "lvwErrorList";
            this.lvwErrorList.ShowItemToolTips = true;
            this.lvwErrorList.Size = new System.Drawing.Size(1012, 83);
            this.lvwErrorList.TabIndex = 1;
            this.lvwErrorList.UseCompatibleStateImageBehavior = false;
            this.lvwErrorList.View = System.Windows.Forms.View.Details;

            //
            // colErrorSeverity
            //
            this.colErrorSeverity.Text = "Severity";
            this.colErrorSeverity.Width = 80;

            //
            // colErrorCode
            //
            this.colErrorCode.Text = "Code";
            this.colErrorCode.Width = 85;

            //
            // colErrorDescription
            //
            this.colErrorDescription.Text = "Description";
            this.colErrorDescription.Width = 340;

            //
            // colErrorScript
            //
            this.colErrorScript.Text = "Script";
            this.colErrorScript.Width = 180;

            //
            // colErrorLine
            //
            this.colErrorLine.Text = "Line";
            this.colErrorLine.TextAlign =
                System.Windows.Forms.HorizontalAlignment.Right;
            this.colErrorLine.Width = 60;

            //
            // colErrorColumn
            //
            this.colErrorColumn.Text = "Column";
            this.colErrorColumn.TextAlign =
                System.Windows.Forms.HorizontalAlignment.Right;
            this.colErrorColumn.Width = 65;

            //
            // colErrorSource
            //
            this.colErrorSource.Text = "Source";
            this.colErrorSource.Width = 175;

            //
            // tpgBuildResults
            //
            this.tpgBuildResults.Controls.Add(this.lvwBuildResults);
            this.tpgBuildResults.Location = new System.Drawing.Point(4, 22);
            this.tpgBuildResults.Name = "tpgBuildResults";
            this.tpgBuildResults.Padding = new System.Windows.Forms.Padding(3);
            this.tpgBuildResults.Size = new System.Drawing.Size(1018, 114);
            this.tpgBuildResults.TabIndex = 2;
            this.tpgBuildResults.Text = "Build Results";
            this.tpgBuildResults.UseVisualStyleBackColor = true;

            //
            // lvwBuildResults
            //
            this.lvwBuildResults.AllowColumnReorder = true;
            this.lvwBuildResults.Columns.AddRange(
                new System.Windows.Forms.ColumnHeader[] {
                    this.colResultScript,
                    this.colResultOutput,
                    this.colResultSize,
                    this.colResultDuration,
                    this.colResultStatus});
            this.lvwBuildResults.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwBuildResults.FullRowSelect = true;
            this.lvwBuildResults.GridLines = true;
            this.lvwBuildResults.HideSelection = false;
            this.lvwBuildResults.Location = new System.Drawing.Point(3, 3);
            this.lvwBuildResults.Name = "lvwBuildResults";
            this.lvwBuildResults.ShowItemToolTips = true;
            this.lvwBuildResults.Size = new System.Drawing.Size(1012, 108);
            this.lvwBuildResults.TabIndex = 0;
            this.lvwBuildResults.UseCompatibleStateImageBehavior = false;
            this.lvwBuildResults.View = System.Windows.Forms.View.Details;

            //
            // colResultScript
            //
            this.colResultScript.Text = "Source Script";
            this.colResultScript.Width = 260;

            //
            // colResultOutput
            //
            this.colResultOutput.Text = "Compiled Output";
            this.colResultOutput.Width = 340;

            //
            // colResultSize
            //
            this.colResultSize.Text = "Size";
            this.colResultSize.TextAlign =
                System.Windows.Forms.HorizontalAlignment.Right;
            this.colResultSize.Width = 90;

            //
            // colResultDuration
            //
            this.colResultDuration.Text = "Duration";
            this.colResultDuration.Width = 100;

            //
            // colResultStatus
            //
            this.colResultStatus.Text = "Status";
            this.colResultStatus.Width = 190;

            //
            // pnlFooter
            //
            this.pnlFooter.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.pnlFooter.Controls.Add(this.prbBuildProgress);
            this.pnlFooter.Controls.Add(this.lblBuildProgress);
            this.pnlFooter.Controls.Add(this.btnCompileSelected);
            this.pnlFooter.Controls.Add(this.btnCompileAll);
            this.pnlFooter.Controls.Add(this.btnCancelBuild);
            this.pnlFooter.Controls.Add(this.btnClose);
            this.pnlFooter.Location = new System.Drawing.Point(12, 800);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(1026, 32);
            this.pnlFooter.TabIndex = 4;

            //
            // prbBuildProgress
            //
            this.prbBuildProgress.Location = new System.Drawing.Point(0, 8);
            this.prbBuildProgress.Name = "prbBuildProgress";
            this.prbBuildProgress.Size = new System.Drawing.Size(230, 16);
            this.prbBuildProgress.Style =
                System.Windows.Forms.ProgressBarStyle.Continuous;
            this.prbBuildProgress.TabIndex = 0;

            //
            // lblBuildProgress
            //
            this.lblBuildProgress.AutoSize = true;
            this.lblBuildProgress.Location = new System.Drawing.Point(236, 9);
            this.lblBuildProgress.Name = "lblBuildProgress";
            this.lblBuildProgress.TabIndex = 1;
            this.lblBuildProgress.Text = "0 of 0 processed";

            //
            // btnCompileSelected
            //
            this.btnCompileSelected.Anchor =
                ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Right));
            this.btnCompileSelected.Enabled = false;
            this.btnCompileSelected.Location = new System.Drawing.Point(530, 2);
            this.btnCompileSelected.Name = "btnCompileSelected";
            this.btnCompileSelected.Size = new System.Drawing.Size(130, 28);
            this.btnCompileSelected.TabIndex = 2;
            this.btnCompileSelected.Text = "Compile Selected";
            this.btnCompileSelected.UseVisualStyleBackColor = true;

            //
            // btnCompileAll
            //
            this.btnCompileAll.Anchor =
                ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Right));
            this.btnCompileAll.Enabled = false;
            this.btnCompileAll.Location = new System.Drawing.Point(666, 2);
            this.btnCompileAll.Name = "btnCompileAll";
            this.btnCompileAll.Size = new System.Drawing.Size(110, 28);
            this.btnCompileAll.TabIndex = 3;
            this.btnCompileAll.Text = "Compile All";
            this.btnCompileAll.UseVisualStyleBackColor = true;

            //
            // btnCancelBuild
            //
            this.btnCancelBuild.Anchor =
                ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Right));
            this.btnCancelBuild.Enabled = false;
            this.btnCancelBuild.Location = new System.Drawing.Point(782, 2);
            this.btnCancelBuild.Name = "btnCancelBuild";
            this.btnCancelBuild.Size = new System.Drawing.Size(132, 28);
            this.btnCancelBuild.TabIndex = 4;
            this.btnCancelBuild.Text = "Cancel Build";
            this.btnCancelBuild.UseVisualStyleBackColor = true;

            //
            // btnClose
            //
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right));
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.Location = new System.Drawing.Point(920, 2);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(106, 28);
            this.btnClose.TabIndex = 5;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;

            //
            // stsCompiler
            //
            this.stsCompiler.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[] {
                    this.stlStatus,
                    this.stlQueuedCount,
                    this.stlSucceededCount,
                    this.stlFailedCount,
                    this.stlErrorCount,
                    this.stlWarningCount,
                    this.stlElapsedTime});
            this.stsCompiler.Location = new System.Drawing.Point(0, 662);
            this.stsCompiler.Name = "stsCompiler";
            this.stsCompiler.Size = new System.Drawing.Size(1050, 22);
            this.stsCompiler.TabIndex = 5;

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
            // stlSucceededCount
            //
            this.stlSucceededCount.Name = "stlSucceededCount";
            this.stlSucceededCount.Text = "Succeeded: 0";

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
            // cmsCompilationQueue
            //
            this.cmsCompilationQueue.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[] {
                    this.mnuQueueCompileSelected,
                    this.mnuQueueSeparator1,
                    this.mnuQueueOpenScript,
                    this.mnuQueueOpenSourceLocation,
                    this.mnuQueueOpenOutputLocation,
                    this.mnuQueueSeparator2,
                    this.mnuQueueRemoveSelected,
                    this.mnuQueueClear,
                    this.mnuQueueSeparator3,
                    this.mnuQueueMoveUp,
                    this.mnuQueueMoveDown,
                    this.mnuQueueProperties});
            this.cmsCompilationQueue.Name = "cmsCompilationQueue";

            //
            // mnuQueueCompileSelected
            //
            this.mnuQueueCompileSelected.Name = "mnuQueueCompileSelected";
            this.mnuQueueCompileSelected.Text = "Compile Selected";

            //
            // mnuQueueSeparator1
            //
            this.mnuQueueSeparator1.Name = "mnuQueueSeparator1";

            //
            // mnuQueueOpenScript
            //
            this.mnuQueueOpenScript.Name = "mnuQueueOpenScript";
            this.mnuQueueOpenScript.Text = "Open in Script Editor";

            //
            // mnuQueueOpenSourceLocation
            //
            this.mnuQueueOpenSourceLocation.Name = "mnuQueueOpenSourceLocation";
            this.mnuQueueOpenSourceLocation.Text = "Open Source Location";

            //
            // mnuQueueOpenOutputLocation
            //
            this.mnuQueueOpenOutputLocation.Name = "mnuQueueOpenOutputLocation";
            this.mnuQueueOpenOutputLocation.Text = "Open Output Location";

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
            this.mnuQueueClear.Text = "Clear Compilation Queue";

            //
            // mnuQueueSeparator3
            //
            this.mnuQueueSeparator3.Name = "mnuQueueSeparator3";

            //
            // mnuQueueMoveUp
            //
            this.mnuQueueMoveUp.Name = "mnuQueueMoveUp";
            this.mnuQueueMoveUp.Text = "Move Up";

            //
            // mnuQueueMoveDown
            //
            this.mnuQueueMoveDown.Name = "mnuQueueMoveDown";
            this.mnuQueueMoveDown.Text = "Move Down";

            //
            // mnuQueueProperties
            //
            this.mnuQueueProperties.Name = "mnuQueueProperties";
            this.mnuQueueProperties.Text = "Script Properties";

            //
            // cmsErrorList
            //
            this.cmsErrorList.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[] {
                    this.mnuErrorGoToSource,
                    this.mnuErrorCopy,
                    this.mnuErrorCopyAll});
            this.cmsErrorList.Name = "cmsErrorList";

            //
            // mnuErrorGoToSource
            //
            this.mnuErrorGoToSource.Name = "mnuErrorGoToSource";
            this.mnuErrorGoToSource.Text = "Go to Source";

            //
            // mnuErrorCopy
            //
            this.mnuErrorCopy.Name = "mnuErrorCopy";
            this.mnuErrorCopy.Text = "Copy Diagnostic";

            //
            // mnuErrorCopyAll
            //
            this.mnuErrorCopyAll.Name = "mnuErrorCopyAll";
            this.mnuErrorCopyAll.Text = "Copy All Diagnostics";

            //
            // ofdSourceScripts
            //
            this.ofdSourceScripts.AddExtension = true;
            this.ofdSourceScripts.CheckFileExists = true;
            this.ofdSourceScripts.CheckPathExists = true;
            this.ofdSourceScripts.DefaultExt = "nss";
            this.ofdSourceScripts.Filter =
                "NWScript Source Files (*.nss)|*.nss|" +
                "All Files (*.*)|*.*";
            this.ofdSourceScripts.Multiselect = true;
            this.ofdSourceScripts.RestoreDirectory = true;
            this.ofdSourceScripts.Title = "Select NWScript Source Files";
            this.ofdSourceScripts.ValidateNames = true;

            //
            // ofdCompilerExecutable
            //
            this.ofdCompilerExecutable.CheckFileExists = true;
            this.ofdCompilerExecutable.CheckPathExists = true;
            this.ofdCompilerExecutable.DefaultExt = "exe";
            this.ofdCompilerExecutable.Filter =
                "Compiler Executables (*.exe)|*.exe|" +
                "All Files (*.*)|*.*";
            this.ofdCompilerExecutable.Multiselect = false;
            this.ofdCompilerExecutable.RestoreDirectory = true;
            this.ofdCompilerExecutable.Title = "Select NWScript Compiler";
            this.ofdCompilerExecutable.ValidateNames = true;

            //
            // fbdSourceDirectory
            //
            this.fbdSourceDirectory.Description =
                "Select a directory containing NWScript source files.";
            this.fbdSourceDirectory.ShowNewFolderButton = false;

            //
            // fbdOutputDirectory
            //
            this.fbdOutputDirectory.Description =
                "Select the destination directory for compiled NCS resources.";
            this.fbdOutputDirectory.ShowNewFolderButton = true;

            //
            // fbdIncludeDirectory
            //
            this.fbdIncludeDirectory.Description =
                "Select a directory containing NWScript include files.";
            this.fbdIncludeDirectory.ShowNewFolderButton = false;

            //
            // sfdBuildReport
            //
            this.sfdBuildReport.AddExtension = true;
            this.sfdBuildReport.CheckPathExists = true;
            this.sfdBuildReport.DefaultExt = "log";
            this.sfdBuildReport.FileName = "OdysseyScriptBuildReport";
            this.sfdBuildReport.Filter =
                "Log Files (*.log)|*.log|" +
                "Text Files (*.txt)|*.txt|" +
                "CSV Files (*.csv)|*.csv|" +
                "XML Files (*.xml)|*.xml|" +
                "JSON Files (*.json)|*.json";
            this.sfdBuildReport.OverwritePrompt = true;
            this.sfdBuildReport.RestoreDirectory = true;
            this.sfdBuildReport.Title = "Save Script Build Report";
            this.sfdBuildReport.ValidateNames = true;

            //
            // erpCompiler
            //
            this.erpCompiler.BlinkStyle =
                System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.erpCompiler.ContainerControl = this;

            //
            // ttpCompiler
            //
            this.ttpCompiler.AutoPopDelay = 5000;
            this.ttpCompiler.InitialDelay = 500;
            this.ttpCompiler.ReshowDelay = 100;
            this.ttpCompiler.ShowAlways = true;

            this.ttpCompiler.SetToolTip(
                this.cboTargetGame,
                "Select the game for which the scripts will be compiled.");

            this.ttpCompiler.SetToolTip(
                this.cboCompilerBackend,
                "Select an available NWScript compiler backend.");

            this.ttpCompiler.SetToolTip(
                this.txtCompilerPath,
                "Specify the executable path for an external compiler.");

            this.ttpCompiler.SetToolTip(
                this.cboBuildConfiguration,
                "Select a predefined or custom build configuration.");

            this.ttpCompiler.SetToolTip(
                this.txtOutputDirectory,
                "Specify the destination directory for compiled NCS files.");

            this.ttpCompiler.SetToolTip(
                this.txtCompilerArguments,
                "Specify additional arguments supported by the selected compiler.");

            this.ttpCompiler.SetToolTip(
                this.lvwCompilationQueue,
                "Displays NWScript source files queued for compilation.");

            this.ttpCompiler.SetToolTip(
                this.prgCompilerSettings,
                "Configure properties specific to the selected compiler backend.");

            this.ttpCompiler.SetToolTip(
                this.lvwIncludeDirectories,
                "Configure the ordered search paths for NWScript include files.");

            this.ttpCompiler.SetToolTip(
                this.chkIncludeGameResources,
                "Allow include resolution from the configured game installation.");

            this.ttpCompiler.SetToolTip(
                this.chkIncludeProjectResources,
                "Allow include resolution from the active Odyssey project.");

            this.ttpCompiler.SetToolTip(
                this.chkOptimiseBytecode,
                "Request bytecode optimisation when supported by the compiler.");

            this.ttpCompiler.SetToolTip(
                this.chkGenerateDebugInformation,
                "Request debugging information when supported by the compiler.");

            this.ttpCompiler.SetToolTip(
                this.chkWarningsAsErrors,
                "Treat supported compiler warnings as build failures.");

            this.ttpCompiler.SetToolTip(
                this.chkContinueOnError,
                "Continue compiling remaining scripts after an individual failure.");

            this.ttpCompiler.SetToolTip(
                this.chkValidateBytecode,
                "Validate generated NCS bytecode before reporting success.");

            this.ttpCompiler.SetToolTip(
                this.chkGenerateBuildReport,
                "Generate a report containing build results and diagnostics.");

            this.ttpCompiler.SetToolTip(
                this.chkIncludeSubdirectories,
                "Search nested directories when adding source folders.");

            this.ttpCompiler.SetToolTip(
                this.chkPreserveDirectoryStructure,
                "Preserve relative source paths within the output directory.");

            this.ttpCompiler.SetToolTip(
                this.chkOverwriteExistingFiles,
                "Allow existing compiled NCS files to be replaced.");

            this.ttpCompiler.SetToolTip(
                this.btnCompileSelected,
                "Compile only the selected source scripts.");

            this.ttpCompiler.SetToolTip(
                this.btnCompileAll,
                "Compile all eligible scripts in the compilation queue.");

            this.ttpCompiler.SetToolTip(
                this.btnCancelBuild,
                "Request cancellation of the current build operation.");

            //
            // bgwCompilation
            //
            this.bgwCompilation.WorkerReportsProgress = true;
            this.bgwCompilation.WorkerSupportsCancellation = true;

            //
            // OdysseyScriptCompilerForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(1050, 860);

            this.Controls.Add(this.spcMain);
            this.Controls.Add(this.grpCompilerConfiguration);
            this.Controls.Add(this.tlsCompiler);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.stsCompiler);

            this.FormBorderStyle =
                System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(1000, 760);
            this.Name = "OdysseyScriptCompilerForm";
            this.ShowInTaskbar = false;
            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Odyssey Desktop - Script Compiler";

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();

            this.tlsCompiler.ResumeLayout(false);
            this.tlsCompiler.PerformLayout();

            this.grpCompilerConfiguration.ResumeLayout(false);
            this.grpCompilerConfiguration.PerformLayout();

            this.spcMain.Panel1.ResumeLayout(false);
            this.spcMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcMain)).EndInit();
            this.spcMain.ResumeLayout(false);

            this.spcCompiler.Panel1.ResumeLayout(false);
            this.spcCompiler.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcCompiler)).EndInit();
            this.spcCompiler.ResumeLayout(false);

            this.tabCompilerSettings.ResumeLayout(false);
            this.tpgCompilerSettings.ResumeLayout(false);

            this.tpgIncludeDirectories.ResumeLayout(false);
            this.tpgIncludeDirectories.PerformLayout();

            this.tpgBuildOptions.ResumeLayout(false);
            this.tpgBuildOptions.PerformLayout();

            this.tlsIncludeDirectories.ResumeLayout(false);
            this.tlsIncludeDirectories.PerformLayout();

            this.tabDiagnostics.ResumeLayout(false);

            this.tpgBuildOutput.ResumeLayout(false);
            this.tpgBuildOutput.PerformLayout();

            this.tpgErrorList.ResumeLayout(false);
            this.tpgErrorList.PerformLayout();

            this.tpgBuildResults.ResumeLayout(false);

            this.tlsBuildOutput.ResumeLayout(false);
            this.tlsBuildOutput.PerformLayout();

            this.tlsErrorList.ResumeLayout(false);
            this.tlsErrorList.PerformLayout();

            this.pnlFooter.ResumeLayout(false);
            this.pnlFooter.PerformLayout();

            this.stsCompiler.ResumeLayout(false);
            this.stsCompiler.PerformLayout();

            this.cmsCompilationQueue.ResumeLayout(false);
            this.cmsErrorList.ResumeLayout(false);

            ((System.ComponentModel.ISupportInitialize)(this.erpCompiler)).EndInit();

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblFormTitle;
        private System.Windows.Forms.Label lblFormDescription;

        private System.Windows.Forms.ToolStrip tlsCompiler;
        private System.Windows.Forms.ToolStripButton tsbAddScripts;
        private System.Windows.Forms.ToolStripButton tsbAddFolder;
        private System.Windows.Forms.ToolStripButton tsbRemoveSelected;
        private System.Windows.Forms.ToolStripButton tsbClearQueue;
        private System.Windows.Forms.ToolStripSeparator tlsSeparator1;
        private System.Windows.Forms.ToolStripButton tsbCompileSelected;
        private System.Windows.Forms.ToolStripButton tsbCompileAll;
        private System.Windows.Forms.ToolStripButton tsbCancelBuild;
        private System.Windows.Forms.ToolStripSeparator tlsSeparator2;
        private System.Windows.Forms.ToolStripButton tsbSaveBuildReport;

        private System.Windows.Forms.GroupBox grpCompilerConfiguration;
        private System.Windows.Forms.Label lblTargetGame;
        private System.Windows.Forms.ComboBox cboTargetGame;
        private System.Windows.Forms.Label lblCompilerBackend;
        private System.Windows.Forms.ComboBox cboCompilerBackend;
        private System.Windows.Forms.Label lblCompilerPath;
        private System.Windows.Forms.TextBox txtCompilerPath;
        private System.Windows.Forms.Button btnBrowseCompiler;
        private System.Windows.Forms.Label lblBuildConfiguration;
        private System.Windows.Forms.ComboBox cboBuildConfiguration;
        private System.Windows.Forms.Label lblOutputDirectory;
        private System.Windows.Forms.TextBox txtOutputDirectory;
        private System.Windows.Forms.Button btnBrowseOutput;
        private System.Windows.Forms.Label lblCompilerArguments;
        private System.Windows.Forms.TextBox txtCompilerArguments;

        private System.Windows.Forms.SplitContainer spcMain;
        private System.Windows.Forms.SplitContainer spcCompiler;

        private System.Windows.Forms.Label lblCompilationQueue;
        private System.Windows.Forms.ListView lvwCompilationQueue;
        private System.Windows.Forms.ColumnHeader colScriptName;
        private System.Windows.Forms.ColumnHeader colOutputFile;
        private System.Windows.Forms.ColumnHeader colCompilationStatus;
        private System.Windows.Forms.ColumnHeader colScriptErrors;
        private System.Windows.Forms.ColumnHeader colScriptWarnings;

        private System.Windows.Forms.TabControl tabCompilerSettings;
        private System.Windows.Forms.TabPage tpgCompilerSettings;
        private System.Windows.Forms.TabPage tpgIncludeDirectories;
        private System.Windows.Forms.TabPage tpgBuildOptions;

        private System.Windows.Forms.PropertyGrid prgCompilerSettings;

        private System.Windows.Forms.ToolStrip tlsIncludeDirectories;
        private System.Windows.Forms.ToolStripButton tsbAddIncludeDirectory;
        private System.Windows.Forms.ToolStripButton tsbRemoveIncludeDirectory;
        private System.Windows.Forms.ToolStripButton tsbMoveIncludeUp;
        private System.Windows.Forms.ToolStripButton tsbMoveIncludeDown;
        private System.Windows.Forms.ListView lvwIncludeDirectories;
        private System.Windows.Forms.ColumnHeader colIncludeDirectory;
        private System.Windows.Forms.ColumnHeader colIncludeStatus;
        private System.Windows.Forms.CheckBox chkIncludeGameResources;
        private System.Windows.Forms.CheckBox chkIncludeProjectResources;

        private System.Windows.Forms.CheckBox chkOptimiseBytecode;
        private System.Windows.Forms.CheckBox chkGenerateDebugInformation;
        private System.Windows.Forms.CheckBox chkWarningsAsErrors;
        private System.Windows.Forms.CheckBox chkContinueOnError;
        private System.Windows.Forms.CheckBox chkValidateBytecode;
        private System.Windows.Forms.CheckBox chkGenerateBuildReport;
        private System.Windows.Forms.CheckBox chkIncludeSubdirectories;
        private System.Windows.Forms.CheckBox chkPreserveDirectoryStructure;
        private System.Windows.Forms.CheckBox chkOverwriteExistingFiles;
        private System.Windows.Forms.CheckBox chkOpenOutputDirectory;

        private System.Windows.Forms.TabControl tabDiagnostics;
        private System.Windows.Forms.TabPage tpgBuildOutput;
        private System.Windows.Forms.TabPage tpgErrorList;
        private System.Windows.Forms.TabPage tpgBuildResults;

        private System.Windows.Forms.ToolStrip tlsBuildOutput;
        private System.Windows.Forms.ToolStripButton tsbClearOutput;
        private System.Windows.Forms.ToolStripButton tsbSaveOutput;
        private System.Windows.Forms.ToolStripButton tsbCopyOutput;
        private System.Windows.Forms.RichTextBox rtbBuildOutput;

        private System.Windows.Forms.ToolStrip tlsErrorList;
        private System.Windows.Forms.ToolStripButton tsbShowErrors;
        private System.Windows.Forms.ToolStripButton tsbShowWarnings;
        private System.Windows.Forms.ToolStripButton tsbShowMessages;
        private System.Windows.Forms.ListView lvwErrorList;
        private System.Windows.Forms.ColumnHeader colErrorSeverity;
        private System.Windows.Forms.ColumnHeader colErrorCode;
        private System.Windows.Forms.ColumnHeader colErrorDescription;
        private System.Windows.Forms.ColumnHeader colErrorScript;
        private System.Windows.Forms.ColumnHeader colErrorLine;
        private System.Windows.Forms.ColumnHeader colErrorColumn;
        private System.Windows.Forms.ColumnHeader colErrorSource;

        private System.Windows.Forms.ListView lvwBuildResults;
        private System.Windows.Forms.ColumnHeader colResultScript;
        private System.Windows.Forms.ColumnHeader colResultOutput;
        private System.Windows.Forms.ColumnHeader colResultSize;
        private System.Windows.Forms.ColumnHeader colResultDuration;
        private System.Windows.Forms.ColumnHeader colResultStatus;

        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.ProgressBar prbBuildProgress;
        private System.Windows.Forms.Label lblBuildProgress;
        private System.Windows.Forms.Button btnCompileSelected;
        private System.Windows.Forms.Button btnCompileAll;
        private System.Windows.Forms.Button btnCancelBuild;
        private System.Windows.Forms.Button btnClose;

        private System.Windows.Forms.StatusStrip stsCompiler;
        private System.Windows.Forms.ToolStripStatusLabel stlStatus;
        private System.Windows.Forms.ToolStripStatusLabel stlQueuedCount;
        private System.Windows.Forms.ToolStripStatusLabel stlSucceededCount;
        private System.Windows.Forms.ToolStripStatusLabel stlFailedCount;
        private System.Windows.Forms.ToolStripStatusLabel stlErrorCount;
        private System.Windows.Forms.ToolStripStatusLabel stlWarningCount;
        private System.Windows.Forms.ToolStripStatusLabel stlElapsedTime;

        private System.Windows.Forms.ContextMenuStrip cmsCompilationQueue;
        private System.Windows.Forms.ToolStripMenuItem mnuQueueCompileSelected;
        private System.Windows.Forms.ToolStripSeparator mnuQueueSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuQueueOpenScript;
        private System.Windows.Forms.ToolStripMenuItem mnuQueueOpenSourceLocation;
        private System.Windows.Forms.ToolStripMenuItem mnuQueueOpenOutputLocation;
        private System.Windows.Forms.ToolStripSeparator mnuQueueSeparator2;
        private System.Windows.Forms.ToolStripMenuItem mnuQueueRemoveSelected;
        private System.Windows.Forms.ToolStripMenuItem mnuQueueClear;
        private System.Windows.Forms.ToolStripSeparator mnuQueueSeparator3;
        private System.Windows.Forms.ToolStripMenuItem mnuQueueMoveUp;
        private System.Windows.Forms.ToolStripMenuItem mnuQueueMoveDown;
        private System.Windows.Forms.ToolStripMenuItem mnuQueueProperties;

        private System.Windows.Forms.ContextMenuStrip cmsErrorList;
        private System.Windows.Forms.ToolStripMenuItem mnuErrorGoToSource;
        private System.Windows.Forms.ToolStripMenuItem mnuErrorCopy;
        private System.Windows.Forms.ToolStripMenuItem mnuErrorCopyAll;

        private System.Windows.Forms.OpenFileDialog ofdSourceScripts;
        private System.Windows.Forms.OpenFileDialog ofdCompilerExecutable;
        private System.Windows.Forms.FolderBrowserDialog fbdSourceDirectory;
        private System.Windows.Forms.FolderBrowserDialog fbdOutputDirectory;
        private System.Windows.Forms.FolderBrowserDialog fbdIncludeDirectory;
        private System.Windows.Forms.SaveFileDialog sfdBuildReport;

        private System.Windows.Forms.ErrorProvider erpCompiler;
        private System.Windows.Forms.ToolTip ttpCompiler;
        private System.ComponentModel.BackgroundWorker bgwCompilation;
    }
}
