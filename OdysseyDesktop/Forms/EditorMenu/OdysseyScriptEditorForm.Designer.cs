namespace OdysseyDesktop.Forms.EditorMenu
{
    partial class OdysseyScriptEditorForm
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
            System.Windows.Forms.TreeNode treeNode12 = new System.Windows.Forms.TreeNode("Source Scripts");
            System.Windows.Forms.TreeNode treeNode13 = new System.Windows.Forms.TreeNode("Compiled Scripts");
            System.Windows.Forms.TreeNode treeNode14 = new System.Windows.Forms.TreeNode("Include Scripts");
            System.Windows.Forms.TreeNode treeNode15 = new System.Windows.Forms.TreeNode("Project Scripts", new System.Windows.Forms.TreeNode[] {
            treeNode12,
            treeNode13,
            treeNode14});
            System.Windows.Forms.TreeNode treeNode16 = new System.Windows.Forms.TreeNode("Game Scripts");
            System.Windows.Forms.TreeNode treeNode17 = new System.Windows.Forms.TreeNode("External Scripts");
            System.Windows.Forms.TreeNode treeNode1 = new System.Windows.Forms.TreeNode("Functions");
            System.Windows.Forms.TreeNode treeNode2 = new System.Windows.Forms.TreeNode("Variables");
            System.Windows.Forms.TreeNode treeNode3 = new System.Windows.Forms.TreeNode("Structures");
            System.Windows.Forms.TreeNode treeNode4 = new System.Windows.Forms.TreeNode("Constants");
            System.Windows.Forms.TreeNode treeNode5 = new System.Windows.Forms.TreeNode("Includes");
            this.ofdScript = new System.Windows.Forms.OpenFileDialog();
            this.sfdScript = new System.Windows.Forms.SaveFileDialog();
            this.sfdBytecode = new System.Windows.Forms.SaveFileDialog();
            this.sfdOutput = new System.Windows.Forms.SaveFileDialog();
            this.fbdIncludeDirectory = new System.Windows.Forms.FolderBrowserDialog();
            this.fntEditor = new System.Windows.Forms.FontDialog();
            this.bgwCompiler = new System.ComponentModel.BackgroundWorker();
            this.bgwScriptAnalysis = new System.ComponentModel.BackgroundWorker();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.tlsEditor = new System.Windows.Forms.ToolStrip();
            this.tsbNew = new System.Windows.Forms.ToolStripButton();
            this.tsbOpen = new System.Windows.Forms.ToolStripButton();
            this.tsbSave = new System.Windows.Forms.ToolStripButton();
            this.tsbSaveAs = new System.Windows.Forms.ToolStripButton();
            this.tsbSaveAll = new System.Windows.Forms.ToolStripButton();
            this.tlsSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbUndo = new System.Windows.Forms.ToolStripButton();
            this.tsbRedo = new System.Windows.Forms.ToolStripButton();
            this.tlsSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbFind = new System.Windows.Forms.ToolStripButton();
            this.tsbReplace = new System.Windows.Forms.ToolStripButton();
            this.tsbGoToLine = new System.Windows.Forms.ToolStripButton();
            this.tsbFormat = new System.Windows.Forms.ToolStripButton();
            this.tlsSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbCompile = new System.Windows.Forms.ToolStripButton();
            this.tsbCompileAll = new System.Windows.Forms.ToolStripButton();
            this.tsbCancelCompilation = new System.Windows.Forms.ToolStripButton();
            this.tsbValidate = new System.Windows.Forms.ToolStripButton();
            this.tlsSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbDisassemble = new System.Windows.Forms.ToolStripButton();
            this.tsbSettings = new System.Windows.Forms.ToolStripButton();
            this.grpConfiguration = new System.Windows.Forms.GroupBox();
            this.lblTargetGame = new System.Windows.Forms.Label();
            this.cboTargetGame = new System.Windows.Forms.ComboBox();
            this.lblConfiguration = new System.Windows.Forms.Label();
            this.cboConfiguration = new System.Windows.Forms.ComboBox();
            this.chkOptimise = new System.Windows.Forms.CheckBox();
            this.chkWarningsAsErrors = new System.Windows.Forms.CheckBox();
            this.chkDebugInformation = new System.Windows.Forms.CheckBox();
            this.spcMain = new System.Windows.Forms.SplitContainer();
            this.spcExplorer = new System.Windows.Forms.SplitContainer();
            this.tvwScripts = new System.Windows.Forms.TreeView();
            this.cmsScripts = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuScriptNew = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuScriptOpen = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuScriptOpenReadOnly = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuScriptSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuScriptCompile = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuScriptDisassemble = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuScriptValidate = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuScriptSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuScriptRename = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuScriptRemove = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuScriptSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuScriptOpenLocation = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuScriptCopyPath = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuScriptProperties = new System.Windows.Forms.ToolStripMenuItem();
            this.tlsScriptExplorer = new System.Windows.Forms.ToolStrip();
            this.tsbRefreshScripts = new System.Windows.Forms.ToolStripButton();
            this.tsbExpandScripts = new System.Windows.Forms.ToolStripButton();
            this.tsbCollapseScripts = new System.Windows.Forms.ToolStripButton();
            this.pnlScriptFilter = new System.Windows.Forms.Panel();
            this.txtScriptFilter = new System.Windows.Forms.TextBox();
            this.btnClearScriptFilter = new System.Windows.Forms.Button();
            this.lblScriptExplorer = new System.Windows.Forms.Label();
            this.spcWorkspace = new System.Windows.Forms.SplitContainer();
            this.tabDocuments = new System.Windows.Forms.TabControl();
            this.cmsDocuments = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuDocumentSave = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDocumentSaveAs = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDocumentSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuDocumentClose = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDocumentCloseOthers = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDocumentCloseAll = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDocumentSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuDocumentCopyPath = new System.Windows.Forms.ToolStripMenuItem();
            this.tpgScriptDocument = new System.Windows.Forms.TabPage();
            this.tabScriptViews = new System.Windows.Forms.TabControl();
            this.tpgSourceCode = new System.Windows.Forms.TabPage();
            this.pnlSourceEditor = new System.Windows.Forms.Panel();
            this.rtbSourceCode = new System.Windows.Forms.RichTextBox();
            this.cmsSourceEditor = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuSourceUndo = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSourceRedo = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSourceSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuSourceCut = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSourceCopy = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSourcePaste = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSourceSelectAll = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSourceSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuSourceComment = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSourceUncomment = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSourceFormat = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSourceSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuSourceGoToDefinition = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSourceFindReferences = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSourceFunctionHelp = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSourceSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuSourceCompile = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlLineNumbers = new System.Windows.Forms.Panel();
            this.pnlSourceNavigation = new System.Windows.Forms.Panel();
            this.lblScriptSymbol = new System.Windows.Forms.Label();
            this.cboScriptSymbol = new System.Windows.Forms.ComboBox();
            this.chkWordWrap = new System.Windows.Forms.CheckBox();
            this.chkLineNumbers = new System.Windows.Forms.CheckBox();
            this.tpgBytecode = new System.Windows.Forms.TabPage();
            this.rtbBytecode = new System.Windows.Forms.RichTextBox();
            this.tlsBytecode = new System.Windows.Forms.ToolStrip();
            this.tsbRefreshBytecode = new System.Windows.Forms.ToolStripButton();
            this.tsbCopyBytecode = new System.Windows.Forms.ToolStripButton();
            this.tsbExportBytecode = new System.Windows.Forms.ToolStripButton();
            this.tpgScriptProperties = new System.Windows.Forms.TabPage();
            this.prgScriptProperties = new System.Windows.Forms.PropertyGrid();
            this.tabReference = new System.Windows.Forms.TabControl();
            this.tpgFunctions = new System.Windows.Forms.TabPage();
            this.spcFunctions = new System.Windows.Forms.SplitContainer();
            this.lvwFunctions = new System.Windows.Forms.ListView();
            this.colFunctionName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colFunctionReturnType = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.pnlFunctionSearch = new System.Windows.Forms.Panel();
            this.txtFunctionSearch = new System.Windows.Forms.TextBox();
            this.cboFunctionCategory = new System.Windows.Forms.ComboBox();
            this.rtbFunctionInformation = new System.Windows.Forms.RichTextBox();
            this.pnlFunctionActions = new System.Windows.Forms.Panel();
            this.btnInsertFunction = new System.Windows.Forms.Button();
            this.btnCopySignature = new System.Windows.Forms.Button();
            this.tpgConstants = new System.Windows.Forms.TabPage();
            this.lvwConstants = new System.Windows.Forms.ListView();
            this.colConstantName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colConstantType = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colConstantValue = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.pnlConstantActions = new System.Windows.Forms.Panel();
            this.btnInsertConstant = new System.Windows.Forms.Button();
            this.btnCopyConstant = new System.Windows.Forms.Button();
            this.pnlConstantSearch = new System.Windows.Forms.Panel();
            this.txtConstantSearch = new System.Windows.Forms.TextBox();
            this.tpgSymbols = new System.Windows.Forms.TabPage();
            this.tvwSymbols = new System.Windows.Forms.TreeView();
            this.tlsSymbols = new System.Windows.Forms.ToolStrip();
            this.tsbRefreshSymbols = new System.Windows.Forms.ToolStripButton();
            this.tsbGoToSymbol = new System.Windows.Forms.ToolStripButton();
            this.tpgIncludes = new System.Windows.Forms.TabPage();
            this.lvwIncludes = new System.Windows.Forms.ListView();
            this.colIncludeName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colIncludeStatus = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colIncludePath = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tlsIncludes = new System.Windows.Forms.ToolStrip();
            this.tsbAddInclude = new System.Windows.Forms.ToolStripButton();
            this.tsbOpenInclude = new System.Windows.Forms.ToolStripButton();
            this.tsbResolveIncludes = new System.Windows.Forms.ToolStripButton();
            this.lblReference = new System.Windows.Forms.Label();
            this.tabDiagnostics = new System.Windows.Forms.TabControl();
            this.tpgOutput = new System.Windows.Forms.TabPage();
            this.rtbOutput = new System.Windows.Forms.RichTextBox();
            this.pnlOutputOptions = new System.Windows.Forms.Panel();
            this.lblOutputSource = new System.Windows.Forms.Label();
            this.cboOutputSource = new System.Windows.Forms.ComboBox();
            this.btnClearOutput = new System.Windows.Forms.Button();
            this.btnSaveOutput = new System.Windows.Forms.Button();
            this.tpgErrorList = new System.Windows.Forms.TabPage();
            this.lvwErrors = new System.Windows.Forms.ListView();
            this.colErrorSeverity = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colErrorCode = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colErrorDescription = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colErrorScript = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colErrorLine = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colErrorColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cmsErrors = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuErrorGoToSource = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuErrorCopy = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuErrorCopyAll = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuErrorSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuErrorClear = new System.Windows.Forms.ToolStripMenuItem();
            this.tlsErrors = new System.Windows.Forms.ToolStrip();
            this.tsbShowErrors = new System.Windows.Forms.ToolStripButton();
            this.tsbShowWarnings = new System.Windows.Forms.ToolStripButton();
            this.tsbShowMessages = new System.Windows.Forms.ToolStripButton();
            this.tsbClearErrors = new System.Windows.Forms.ToolStripButton();
            this.tpgSearchResults = new System.Windows.Forms.TabPage();
            this.lvwSearchResults = new System.Windows.Forms.ListView();
            this.colSearchScript = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colSearchLine = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colSearchColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colSearchText = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tpgBuildHistory = new System.Windows.Forms.TabPage();
            this.lvwBuildHistory = new System.Windows.Forms.ListView();
            this.colBuildTime = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colBuildScript = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colBuildGame = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colBuildConfiguration = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colBuildResult = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colBuildDuration = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colBuildOutput = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tpgDependencies = new System.Windows.Forms.TabPage();
            this.spcDependencies = new System.Windows.Forms.SplitContainer();
            this.tvwDependencies = new System.Windows.Forms.TreeView();
            this.prgDependencyProperties = new System.Windows.Forms.PropertyGrid();
            this.stsEditor = new System.Windows.Forms.StatusStrip();
            this.stlStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlLine = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlColumn = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlInsertMode = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlEncoding = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlErrors = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlWarnings = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlModified = new System.Windows.Forms.ToolStripStatusLabel();
            this.stpEditorProgress = new System.Windows.Forms.ToolStripProgressBar();
            this.ttpEditor = new System.Windows.Forms.ToolTip(this.components);
            this.erpEditor = new System.Windows.Forms.ErrorProvider(this.components);
            this.pnlHeader.SuspendLayout();
            this.tlsEditor.SuspendLayout();
            this.grpConfiguration.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcMain)).BeginInit();
            this.spcMain.Panel1.SuspendLayout();
            this.spcMain.Panel2.SuspendLayout();
            this.spcMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcExplorer)).BeginInit();
            this.spcExplorer.Panel1.SuspendLayout();
            this.spcExplorer.Panel2.SuspendLayout();
            this.spcExplorer.SuspendLayout();
            this.cmsScripts.SuspendLayout();
            this.tlsScriptExplorer.SuspendLayout();
            this.pnlScriptFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcWorkspace)).BeginInit();
            this.spcWorkspace.Panel1.SuspendLayout();
            this.spcWorkspace.Panel2.SuspendLayout();
            this.spcWorkspace.SuspendLayout();
            this.tabDocuments.SuspendLayout();
            this.cmsDocuments.SuspendLayout();
            this.tpgScriptDocument.SuspendLayout();
            this.tabScriptViews.SuspendLayout();
            this.tpgSourceCode.SuspendLayout();
            this.pnlSourceEditor.SuspendLayout();
            this.cmsSourceEditor.SuspendLayout();
            this.pnlSourceNavigation.SuspendLayout();
            this.tpgBytecode.SuspendLayout();
            this.tlsBytecode.SuspendLayout();
            this.tpgScriptProperties.SuspendLayout();
            this.tabReference.SuspendLayout();
            this.tpgFunctions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcFunctions)).BeginInit();
            this.spcFunctions.Panel1.SuspendLayout();
            this.spcFunctions.Panel2.SuspendLayout();
            this.spcFunctions.SuspendLayout();
            this.pnlFunctionSearch.SuspendLayout();
            this.pnlFunctionActions.SuspendLayout();
            this.tpgConstants.SuspendLayout();
            this.pnlConstantActions.SuspendLayout();
            this.pnlConstantSearch.SuspendLayout();
            this.tpgSymbols.SuspendLayout();
            this.tlsSymbols.SuspendLayout();
            this.tpgIncludes.SuspendLayout();
            this.tlsIncludes.SuspendLayout();
            this.tabDiagnostics.SuspendLayout();
            this.tpgOutput.SuspendLayout();
            this.pnlOutputOptions.SuspendLayout();
            this.tpgErrorList.SuspendLayout();
            this.cmsErrors.SuspendLayout();
            this.tlsErrors.SuspendLayout();
            this.tpgSearchResults.SuspendLayout();
            this.tpgBuildHistory.SuspendLayout();
            this.tpgDependencies.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcDependencies)).BeginInit();
            this.spcDependencies.Panel1.SuspendLayout();
            this.spcDependencies.Panel2.SuspendLayout();
            this.spcDependencies.SuspendLayout();
            this.stsEditor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.erpEditor)).BeginInit();
            this.SuspendLayout();
            // 
            // ofdScript
            // 
            this.ofdScript.Filter = "NWScript Resources (*.nss;*.ncs)|*.nss;*.ncs|NWScript Source (*.nss)|*.nss|Compil" +
    "ed NWScript (*.ncs)|*.ncs|All Files (*.*)|*.*";
            this.ofdScript.Multiselect = true;
            this.ofdScript.RestoreDirectory = true;
            this.ofdScript.Title = "Open NWScript Resources";
            // 
            // sfdScript
            // 
            this.sfdScript.DefaultExt = "nss";
            this.sfdScript.Filter = "NWScript Source (*.nss)|*.nss|All Files (*.*)|*.*";
            this.sfdScript.RestoreDirectory = true;
            this.sfdScript.Title = "Save NWScript Source";
            // 
            // sfdBytecode
            // 
            this.sfdBytecode.DefaultExt = "txt";
            this.sfdBytecode.Filter = "Disassembly Text (*.txt)|*.txt|Assembly Listing (*.asm)|*.asm|All Files (*.*)|*.*" +
    "";
            this.sfdBytecode.RestoreDirectory = true;
            this.sfdBytecode.Title = "Export NWScript Disassembly";
            // 
            // sfdOutput
            // 
            this.sfdOutput.DefaultExt = "log";
            this.sfdOutput.FileName = "OdysseyScriptEditor";
            this.sfdOutput.Filter = "Log Files (*.log)|*.log|Text Documents (*.txt)|*.txt|All Files (*.*)|*.*";
            this.sfdOutput.RestoreDirectory = true;
            this.sfdOutput.Title = "Save Script Editor Output";
            // 
            // fbdIncludeDirectory
            // 
            this.fbdIncludeDirectory.Description = "Select an NWScript include directory.";
            this.fbdIncludeDirectory.ShowNewFolderButton = false;
            // 
            // fntEditor
            // 
            this.fntEditor.FixedPitchOnly = true;
            this.fntEditor.Font = new System.Drawing.Font("Consolas", 10F);
            this.fntEditor.FontMustExist = true;
            this.fntEditor.ShowEffects = false;
            // 
            // bgwCompiler
            // 
            this.bgwCompiler.WorkerReportsProgress = true;
            this.bgwCompiler.WorkerSupportsCancellation = true;
            // 
            // bgwScriptAnalysis
            // 
            this.bgwScriptAnalysis.WorkerReportsProgress = true;
            this.bgwScriptAnalysis.WorkerSupportsCancellation = true;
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
            this.pnlHeader.Size = new System.Drawing.Size(1064, 65);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(52)))), ((int)(((byte)(75)))));
            this.lblTitle.Location = new System.Drawing.Point(12, 6);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(182, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "NWScript Editor";
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblDescription.Location = new System.Drawing.Point(15, 40);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(403, 13);
            this.lblDescription.TabIndex = 1;
            this.lblDescription.Text = "Develop, inspect, compile and validate NWScript resources for the Odyssey Engine." +
    "";
            // 
            // tlsEditor
            // 
            this.tlsEditor.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tlsEditor.AutoSize = false;
            this.tlsEditor.Dock = System.Windows.Forms.DockStyle.None;
            this.tlsEditor.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsEditor.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbNew,
            this.tsbOpen,
            this.tsbSave,
            this.tsbSaveAs,
            this.tsbSaveAll,
            this.tlsSeparator1,
            this.tsbUndo,
            this.tsbRedo,
            this.tlsSeparator2,
            this.tsbFind,
            this.tsbReplace,
            this.tsbGoToLine,
            this.tsbFormat,
            this.tlsSeparator3,
            this.tsbCompile,
            this.tsbCompileAll,
            this.tsbCancelCompilation,
            this.tsbValidate,
            this.tlsSeparator4,
            this.tsbDisassemble,
            this.tsbSettings});
            this.tlsEditor.Location = new System.Drawing.Point(0, 65);
            this.tlsEditor.Name = "tlsEditor";
            this.tlsEditor.Size = new System.Drawing.Size(1064, 28);
            this.tlsEditor.TabIndex = 1;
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
            // tsbSaveAll
            // 
            this.tsbSaveAll.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbSaveAll.Name = "tsbSaveAll";
            this.tsbSaveAll.Size = new System.Drawing.Size(52, 25);
            this.tsbSaveAll.Text = "Save All";
            // 
            // tlsSeparator1
            // 
            this.tlsSeparator1.Name = "tlsSeparator1";
            this.tlsSeparator1.Size = new System.Drawing.Size(6, 28);
            // 
            // tsbUndo
            // 
            this.tsbUndo.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbUndo.Name = "tsbUndo";
            this.tsbUndo.Size = new System.Drawing.Size(40, 25);
            this.tsbUndo.Text = "Undo";
            // 
            // tsbRedo
            // 
            this.tsbRedo.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRedo.Name = "tsbRedo";
            this.tsbRedo.Size = new System.Drawing.Size(38, 25);
            this.tsbRedo.Text = "Redo";
            // 
            // tlsSeparator2
            // 
            this.tlsSeparator2.Name = "tlsSeparator2";
            this.tlsSeparator2.Size = new System.Drawing.Size(6, 28);
            // 
            // tsbFind
            // 
            this.tsbFind.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbFind.Name = "tsbFind";
            this.tsbFind.Size = new System.Drawing.Size(34, 25);
            this.tsbFind.Text = "Find";
            // 
            // tsbReplace
            // 
            this.tsbReplace.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbReplace.Name = "tsbReplace";
            this.tsbReplace.Size = new System.Drawing.Size(52, 25);
            this.tsbReplace.Text = "Replace";
            // 
            // tsbGoToLine
            // 
            this.tsbGoToLine.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbGoToLine.Name = "tsbGoToLine";
            this.tsbGoToLine.Size = new System.Drawing.Size(66, 25);
            this.tsbGoToLine.Text = "Go To Line";
            // 
            // tsbFormat
            // 
            this.tsbFormat.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbFormat.Name = "tsbFormat";
            this.tsbFormat.Size = new System.Drawing.Size(49, 25);
            this.tsbFormat.Text = "Format";
            // 
            // tlsSeparator3
            // 
            this.tlsSeparator3.Name = "tlsSeparator3";
            this.tlsSeparator3.Size = new System.Drawing.Size(6, 28);
            // 
            // tsbCompile
            // 
            this.tsbCompile.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbCompile.Name = "tsbCompile";
            this.tsbCompile.Size = new System.Drawing.Size(56, 25);
            this.tsbCompile.Text = "Compile";
            this.tsbCompile.ToolTipText = "Compile the active source script.";
            // 
            // tsbCompileAll
            // 
            this.tsbCompileAll.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbCompileAll.Name = "tsbCompileAll";
            this.tsbCompileAll.Size = new System.Drawing.Size(73, 25);
            this.tsbCompileAll.Text = "Compile All";
            // 
            // tsbCancelCompilation
            // 
            this.tsbCancelCompilation.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbCancelCompilation.Enabled = false;
            this.tsbCancelCompilation.Name = "tsbCancelCompilation";
            this.tsbCancelCompilation.Size = new System.Drawing.Size(47, 25);
            this.tsbCancelCompilation.Text = "Cancel";
            // 
            // tsbValidate
            // 
            this.tsbValidate.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbValidate.Name = "tsbValidate";
            this.tsbValidate.Size = new System.Drawing.Size(52, 25);
            this.tsbValidate.Text = "Validate";
            // 
            // tlsSeparator4
            // 
            this.tlsSeparator4.Name = "tlsSeparator4";
            this.tlsSeparator4.Size = new System.Drawing.Size(6, 28);
            // 
            // tsbDisassemble
            // 
            this.tsbDisassemble.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbDisassemble.Name = "tsbDisassemble";
            this.tsbDisassemble.Size = new System.Drawing.Size(76, 25);
            this.tsbDisassemble.Text = "Disassemble";
            // 
            // tsbSettings
            // 
            this.tsbSettings.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbSettings.Name = "tsbSettings";
            this.tsbSettings.Size = new System.Drawing.Size(53, 25);
            this.tsbSettings.Text = "Settings";
            // 
            // grpConfiguration
            // 
            this.grpConfiguration.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpConfiguration.Controls.Add(this.lblTargetGame);
            this.grpConfiguration.Controls.Add(this.cboTargetGame);
            this.grpConfiguration.Controls.Add(this.lblConfiguration);
            this.grpConfiguration.Controls.Add(this.cboConfiguration);
            this.grpConfiguration.Controls.Add(this.chkOptimise);
            this.grpConfiguration.Controls.Add(this.chkWarningsAsErrors);
            this.grpConfiguration.Controls.Add(this.chkDebugInformation);
            this.grpConfiguration.Location = new System.Drawing.Point(12, 103);
            this.grpConfiguration.Name = "grpConfiguration";
            this.grpConfiguration.Size = new System.Drawing.Size(1040, 55);
            this.grpConfiguration.TabIndex = 2;
            this.grpConfiguration.TabStop = false;
            this.grpConfiguration.Text = "Script Configuration";
            // 
            // lblTargetGame
            // 
            this.lblTargetGame.AutoSize = true;
            this.lblTargetGame.Location = new System.Drawing.Point(12, 25);
            this.lblTargetGame.Name = "lblTargetGame";
            this.lblTargetGame.Size = new System.Drawing.Size(72, 13);
            this.lblTargetGame.TabIndex = 0;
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
            this.cboTargetGame.Location = new System.Drawing.Point(90, 21);
            this.cboTargetGame.Name = "cboTargetGame";
            this.cboTargetGame.Size = new System.Drawing.Size(280, 21);
            this.cboTargetGame.TabIndex = 0;
            this.ttpEditor.SetToolTip(this.cboTargetGame, "Select the game-specific NWScript environment.");
            // 
            // lblConfiguration
            // 
            this.lblConfiguration.AutoSize = true;
            this.lblConfiguration.Location = new System.Drawing.Point(386, 25);
            this.lblConfiguration.Name = "lblConfiguration";
            this.lblConfiguration.Size = new System.Drawing.Size(72, 13);
            this.lblConfiguration.TabIndex = 1;
            this.lblConfiguration.Text = "Configuration:";
            // 
            // cboConfiguration
            // 
            this.cboConfiguration.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboConfiguration.FormattingEnabled = true;
            this.cboConfiguration.Items.AddRange(new object[] {
            "Debug",
            "Release",
            "Custom"});
            this.cboConfiguration.Location = new System.Drawing.Point(470, 21);
            this.cboConfiguration.Name = "cboConfiguration";
            this.cboConfiguration.Size = new System.Drawing.Size(130, 21);
            this.cboConfiguration.TabIndex = 1;
            this.ttpEditor.SetToolTip(this.cboConfiguration, "Select the script compilation configuration.");
            // 
            // chkOptimise
            // 
            this.chkOptimise.AutoSize = true;
            this.chkOptimise.Location = new System.Drawing.Point(616, 23);
            this.chkOptimise.Name = "chkOptimise";
            this.chkOptimise.Size = new System.Drawing.Size(66, 17);
            this.chkOptimise.TabIndex = 2;
            this.chkOptimise.Text = "Optimise";
            this.ttpEditor.SetToolTip(this.chkOptimise, "Request compiler optimisation where supported.");
            this.chkOptimise.UseVisualStyleBackColor = true;
            // 
            // chkWarningsAsErrors
            // 
            this.chkWarningsAsErrors.AutoSize = true;
            this.chkWarningsAsErrors.Location = new System.Drawing.Point(700, 23);
            this.chkWarningsAsErrors.Name = "chkWarningsAsErrors";
            this.chkWarningsAsErrors.Size = new System.Drawing.Size(114, 17);
            this.chkWarningsAsErrors.TabIndex = 3;
            this.chkWarningsAsErrors.Text = "Warnings as errors";
            this.chkWarningsAsErrors.UseVisualStyleBackColor = true;
            // 
            // chkDebugInformation
            // 
            this.chkDebugInformation.AutoSize = true;
            this.chkDebugInformation.Checked = true;
            this.chkDebugInformation.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkDebugInformation.Location = new System.Drawing.Point(835, 23);
            this.chkDebugInformation.Name = "chkDebugInformation";
            this.chkDebugInformation.Size = new System.Drawing.Size(157, 17);
            this.chkDebugInformation.TabIndex = 4;
            this.chkDebugInformation.Text = "Generate debug information";
            this.ttpEditor.SetToolTip(this.chkDebugInformation, "Request debugging information where supported.");
            this.chkDebugInformation.UseVisualStyleBackColor = true;
            // 
            // spcMain
            // 
            this.spcMain.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.spcMain.Location = new System.Drawing.Point(12, 168);
            this.spcMain.Name = "spcMain";
            this.spcMain.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // spcMain.Panel1
            // 
            this.spcMain.Panel1.Controls.Add(this.spcExplorer);
            this.spcMain.Panel1MinSize = 260;
            // 
            // spcMain.Panel2
            // 
            this.spcMain.Panel2.Controls.Add(this.tabDiagnostics);
            this.spcMain.Panel2MinSize = 90;
            this.spcMain.Size = new System.Drawing.Size(1040, 520);
            this.spcMain.SplitterDistance = 380;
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
            this.spcExplorer.Panel1.Controls.Add(this.tvwScripts);
            this.spcExplorer.Panel1.Controls.Add(this.tlsScriptExplorer);
            this.spcExplorer.Panel1.Controls.Add(this.pnlScriptFilter);
            this.spcExplorer.Panel1.Controls.Add(this.lblScriptExplorer);
            this.spcExplorer.Panel1MinSize = 160;
            // 
            // spcExplorer.Panel2
            // 
            this.spcExplorer.Panel2.Controls.Add(this.spcWorkspace);
            this.spcExplorer.Panel2MinSize = 620;
            this.spcExplorer.Size = new System.Drawing.Size(1040, 380);
            this.spcExplorer.SplitterDistance = 182;
            this.spcExplorer.SplitterWidth = 6;
            this.spcExplorer.TabIndex = 0;
            // 
            // tvwScripts
            // 
            this.tvwScripts.ContextMenuStrip = this.cmsScripts;
            this.tvwScripts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tvwScripts.HideSelection = false;
            this.tvwScripts.Location = new System.Drawing.Point(0, 81);
            this.tvwScripts.Name = "tvwScripts";
            treeNode12.Name = "trnSourceScripts";
            treeNode12.Text = "Source Scripts";
            treeNode13.Name = "trnCompiledScripts";
            treeNode13.Text = "Compiled Scripts";
            treeNode14.Name = "trnIncludeScripts";
            treeNode14.Text = "Include Scripts";
            treeNode15.Name = "trnProjectScripts";
            treeNode15.Text = "Project Scripts";
            treeNode16.Name = "trnGameScripts";
            treeNode16.Text = "Game Scripts";
            treeNode17.Name = "trnExternalScripts";
            treeNode17.Text = "External Scripts";
            this.tvwScripts.Nodes.AddRange(new System.Windows.Forms.TreeNode[] {
            treeNode15,
            treeNode16,
            treeNode17});
            this.tvwScripts.ShowNodeToolTips = true;
            this.tvwScripts.Size = new System.Drawing.Size(182, 299);
            this.tvwScripts.TabIndex = 2;
            // 
            // cmsScripts
            // 
            this.cmsScripts.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuScriptNew,
            this.mnuScriptOpen,
            this.mnuScriptOpenReadOnly,
            this.mnuScriptSeparator1,
            this.mnuScriptCompile,
            this.mnuScriptDisassemble,
            this.mnuScriptValidate,
            this.mnuScriptSeparator2,
            this.mnuScriptRename,
            this.mnuScriptRemove,
            this.mnuScriptSeparator3,
            this.mnuScriptOpenLocation,
            this.mnuScriptCopyPath,
            this.mnuScriptProperties});
            this.cmsScripts.Name = "cmsScripts";
            this.cmsScripts.Size = new System.Drawing.Size(189, 264);
            // 
            // mnuScriptNew
            // 
            this.mnuScriptNew.Name = "mnuScriptNew";
            this.mnuScriptNew.Size = new System.Drawing.Size(188, 22);
            this.mnuScriptNew.Text = "New Script";
            // 
            // mnuScriptOpen
            // 
            this.mnuScriptOpen.Name = "mnuScriptOpen";
            this.mnuScriptOpen.Size = new System.Drawing.Size(188, 22);
            this.mnuScriptOpen.Text = "Open Script";
            // 
            // mnuScriptOpenReadOnly
            // 
            this.mnuScriptOpenReadOnly.Name = "mnuScriptOpenReadOnly";
            this.mnuScriptOpenReadOnly.Size = new System.Drawing.Size(188, 22);
            this.mnuScriptOpenReadOnly.Text = "Open Read-Only";
            // 
            // mnuScriptSeparator1
            // 
            this.mnuScriptSeparator1.Name = "mnuScriptSeparator1";
            this.mnuScriptSeparator1.Size = new System.Drawing.Size(185, 6);
            // 
            // mnuScriptCompile
            // 
            this.mnuScriptCompile.Name = "mnuScriptCompile";
            this.mnuScriptCompile.Size = new System.Drawing.Size(188, 22);
            this.mnuScriptCompile.Text = "Compile";
            // 
            // mnuScriptDisassemble
            // 
            this.mnuScriptDisassemble.Name = "mnuScriptDisassemble";
            this.mnuScriptDisassemble.Size = new System.Drawing.Size(188, 22);
            this.mnuScriptDisassemble.Text = "Disassemble";
            // 
            // mnuScriptValidate
            // 
            this.mnuScriptValidate.Name = "mnuScriptValidate";
            this.mnuScriptValidate.Size = new System.Drawing.Size(188, 22);
            this.mnuScriptValidate.Text = "Validate";
            // 
            // mnuScriptSeparator2
            // 
            this.mnuScriptSeparator2.Name = "mnuScriptSeparator2";
            this.mnuScriptSeparator2.Size = new System.Drawing.Size(185, 6);
            // 
            // mnuScriptRename
            // 
            this.mnuScriptRename.Name = "mnuScriptRename";
            this.mnuScriptRename.Size = new System.Drawing.Size(188, 22);
            this.mnuScriptRename.Text = "Rename Script";
            // 
            // mnuScriptRemove
            // 
            this.mnuScriptRemove.Name = "mnuScriptRemove";
            this.mnuScriptRemove.Size = new System.Drawing.Size(188, 22);
            this.mnuScriptRemove.Text = "Remove From Project";
            // 
            // mnuScriptSeparator3
            // 
            this.mnuScriptSeparator3.Name = "mnuScriptSeparator3";
            this.mnuScriptSeparator3.Size = new System.Drawing.Size(185, 6);
            // 
            // mnuScriptOpenLocation
            // 
            this.mnuScriptOpenLocation.Name = "mnuScriptOpenLocation";
            this.mnuScriptOpenLocation.Size = new System.Drawing.Size(188, 22);
            this.mnuScriptOpenLocation.Text = "Open File Location";
            // 
            // mnuScriptCopyPath
            // 
            this.mnuScriptCopyPath.Name = "mnuScriptCopyPath";
            this.mnuScriptCopyPath.Size = new System.Drawing.Size(188, 22);
            this.mnuScriptCopyPath.Text = "Copy Path";
            // 
            // mnuScriptProperties
            // 
            this.mnuScriptProperties.Name = "mnuScriptProperties";
            this.mnuScriptProperties.Size = new System.Drawing.Size(188, 22);
            this.mnuScriptProperties.Text = "Properties";
            // 
            // tlsScriptExplorer
            // 
            this.tlsScriptExplorer.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsScriptExplorer.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbRefreshScripts,
            this.tsbExpandScripts,
            this.tsbCollapseScripts});
            this.tlsScriptExplorer.Location = new System.Drawing.Point(0, 56);
            this.tlsScriptExplorer.Name = "tlsScriptExplorer";
            this.tlsScriptExplorer.Size = new System.Drawing.Size(182, 25);
            this.tlsScriptExplorer.TabIndex = 1;
            // 
            // tsbRefreshScripts
            // 
            this.tsbRefreshScripts.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRefreshScripts.Name = "tsbRefreshScripts";
            this.tsbRefreshScripts.Size = new System.Drawing.Size(50, 22);
            this.tsbRefreshScripts.Text = "Refresh";
            // 
            // tsbExpandScripts
            // 
            this.tsbExpandScripts.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbExpandScripts.Name = "tsbExpandScripts";
            this.tsbExpandScripts.Size = new System.Drawing.Size(50, 22);
            this.tsbExpandScripts.Text = "Expand";
            // 
            // tsbCollapseScripts
            // 
            this.tsbCollapseScripts.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbCollapseScripts.Name = "tsbCollapseScripts";
            this.tsbCollapseScripts.Size = new System.Drawing.Size(56, 22);
            this.tsbCollapseScripts.Text = "Collapse";
            // 
            // pnlScriptFilter
            // 
            this.pnlScriptFilter.Controls.Add(this.txtScriptFilter);
            this.pnlScriptFilter.Controls.Add(this.btnClearScriptFilter);
            this.pnlScriptFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlScriptFilter.Location = new System.Drawing.Point(0, 24);
            this.pnlScriptFilter.Name = "pnlScriptFilter";
            this.pnlScriptFilter.Size = new System.Drawing.Size(182, 32);
            this.pnlScriptFilter.TabIndex = 0;
            // 
            // txtScriptFilter
            // 
            this.txtScriptFilter.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtScriptFilter.Location = new System.Drawing.Point(5, 6);
            this.txtScriptFilter.Name = "txtScriptFilter";
            this.txtScriptFilter.Size = new System.Drawing.Size(142, 20);
            this.txtScriptFilter.TabIndex = 0;
            this.ttpEditor.SetToolTip(this.txtScriptFilter, "Filter scripts displayed in the script explorer.");
            // 
            // btnClearScriptFilter
            // 
            this.btnClearScriptFilter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClearScriptFilter.Location = new System.Drawing.Point(152, 4);
            this.btnClearScriptFilter.Name = "btnClearScriptFilter";
            this.btnClearScriptFilter.Size = new System.Drawing.Size(25, 24);
            this.btnClearScriptFilter.TabIndex = 1;
            this.btnClearScriptFilter.Text = "X";
            this.btnClearScriptFilter.UseVisualStyleBackColor = true;
            // 
            // lblScriptExplorer
            // 
            this.lblScriptExplorer.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblScriptExplorer.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblScriptExplorer.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblScriptExplorer.Location = new System.Drawing.Point(0, 0);
            this.lblScriptExplorer.Name = "lblScriptExplorer";
            this.lblScriptExplorer.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lblScriptExplorer.Size = new System.Drawing.Size(182, 24);
            this.lblScriptExplorer.TabIndex = 3;
            this.lblScriptExplorer.Text = "Script Explorer";
            this.lblScriptExplorer.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // spcWorkspace
            // 
            this.spcWorkspace.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spcWorkspace.Location = new System.Drawing.Point(0, 0);
            this.spcWorkspace.Name = "spcWorkspace";
            // 
            // spcWorkspace.Panel1
            // 
            this.spcWorkspace.Panel1.Controls.Add(this.tabDocuments);
            this.spcWorkspace.Panel1MinSize = 380;
            // 
            // spcWorkspace.Panel2
            // 
            this.spcWorkspace.Panel2.Controls.Add(this.tabReference);
            this.spcWorkspace.Panel2.Controls.Add(this.lblReference);
            this.spcWorkspace.Panel2MinSize = 230;
            this.spcWorkspace.Size = new System.Drawing.Size(852, 380);
            this.spcWorkspace.SplitterDistance = 615;
            this.spcWorkspace.SplitterWidth = 6;
            this.spcWorkspace.TabIndex = 0;
            // 
            // tabDocuments
            // 
            this.tabDocuments.ContextMenuStrip = this.cmsDocuments;
            this.tabDocuments.Controls.Add(this.tpgScriptDocument);
            this.tabDocuments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabDocuments.Location = new System.Drawing.Point(0, 0);
            this.tabDocuments.Name = "tabDocuments";
            this.tabDocuments.SelectedIndex = 0;
            this.tabDocuments.Size = new System.Drawing.Size(615, 380);
            this.tabDocuments.TabIndex = 0;
            // 
            // cmsDocuments
            // 
            this.cmsDocuments.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuDocumentSave,
            this.mnuDocumentSaveAs,
            this.mnuDocumentSeparator1,
            this.mnuDocumentClose,
            this.mnuDocumentCloseOthers,
            this.mnuDocumentCloseAll,
            this.mnuDocumentSeparator2,
            this.mnuDocumentCopyPath});
            this.cmsDocuments.Name = "cmsDocuments";
            this.cmsDocuments.Size = new System.Drawing.Size(201, 148);
            // 
            // mnuDocumentSave
            // 
            this.mnuDocumentSave.Name = "mnuDocumentSave";
            this.mnuDocumentSave.Size = new System.Drawing.Size(200, 22);
            this.mnuDocumentSave.Text = "Save";
            // 
            // mnuDocumentSaveAs
            // 
            this.mnuDocumentSaveAs.Name = "mnuDocumentSaveAs";
            this.mnuDocumentSaveAs.Size = new System.Drawing.Size(200, 22);
            this.mnuDocumentSaveAs.Text = "Save As...";
            // 
            // mnuDocumentSeparator1
            // 
            this.mnuDocumentSeparator1.Name = "mnuDocumentSeparator1";
            this.mnuDocumentSeparator1.Size = new System.Drawing.Size(197, 6);
            // 
            // mnuDocumentClose
            // 
            this.mnuDocumentClose.Name = "mnuDocumentClose";
            this.mnuDocumentClose.Size = new System.Drawing.Size(200, 22);
            this.mnuDocumentClose.Text = "Close";
            // 
            // mnuDocumentCloseOthers
            // 
            this.mnuDocumentCloseOthers.Name = "mnuDocumentCloseOthers";
            this.mnuDocumentCloseOthers.Size = new System.Drawing.Size(200, 22);
            this.mnuDocumentCloseOthers.Text = "Close Other Documents";
            // 
            // mnuDocumentCloseAll
            // 
            this.mnuDocumentCloseAll.Name = "mnuDocumentCloseAll";
            this.mnuDocumentCloseAll.Size = new System.Drawing.Size(200, 22);
            this.mnuDocumentCloseAll.Text = "Close All Documents";
            // 
            // mnuDocumentSeparator2
            // 
            this.mnuDocumentSeparator2.Name = "mnuDocumentSeparator2";
            this.mnuDocumentSeparator2.Size = new System.Drawing.Size(197, 6);
            // 
            // mnuDocumentCopyPath
            // 
            this.mnuDocumentCopyPath.Name = "mnuDocumentCopyPath";
            this.mnuDocumentCopyPath.Size = new System.Drawing.Size(200, 22);
            this.mnuDocumentCopyPath.Text = "Copy File Path";
            // 
            // tpgScriptDocument
            // 
            this.tpgScriptDocument.Controls.Add(this.tabScriptViews);
            this.tpgScriptDocument.Location = new System.Drawing.Point(4, 22);
            this.tpgScriptDocument.Name = "tpgScriptDocument";
            this.tpgScriptDocument.Padding = new System.Windows.Forms.Padding(3);
            this.tpgScriptDocument.Size = new System.Drawing.Size(607, 354);
            this.tpgScriptDocument.TabIndex = 0;
            this.tpgScriptDocument.Text = "Untitled.nss";
            this.tpgScriptDocument.UseVisualStyleBackColor = true;
            // 
            // tabScriptViews
            // 
            this.tabScriptViews.Controls.Add(this.tpgSourceCode);
            this.tabScriptViews.Controls.Add(this.tpgBytecode);
            this.tabScriptViews.Controls.Add(this.tpgScriptProperties);
            this.tabScriptViews.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabScriptViews.Location = new System.Drawing.Point(3, 3);
            this.tabScriptViews.Name = "tabScriptViews";
            this.tabScriptViews.SelectedIndex = 0;
            this.tabScriptViews.Size = new System.Drawing.Size(601, 348);
            this.tabScriptViews.TabIndex = 0;
            // 
            // tpgSourceCode
            // 
            this.tpgSourceCode.Controls.Add(this.pnlSourceEditor);
            this.tpgSourceCode.Controls.Add(this.pnlSourceNavigation);
            this.tpgSourceCode.Location = new System.Drawing.Point(4, 22);
            this.tpgSourceCode.Name = "tpgSourceCode";
            this.tpgSourceCode.Size = new System.Drawing.Size(593, 322);
            this.tpgSourceCode.TabIndex = 0;
            this.tpgSourceCode.Text = "Source Code";
            this.tpgSourceCode.UseVisualStyleBackColor = true;
            // 
            // pnlSourceEditor
            // 
            this.pnlSourceEditor.BackColor = System.Drawing.Color.White;
            this.pnlSourceEditor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSourceEditor.Controls.Add(this.rtbSourceCode);
            this.pnlSourceEditor.Controls.Add(this.pnlLineNumbers);
            this.pnlSourceEditor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSourceEditor.Location = new System.Drawing.Point(0, 32);
            this.pnlSourceEditor.Name = "pnlSourceEditor";
            this.pnlSourceEditor.Size = new System.Drawing.Size(593, 290);
            this.pnlSourceEditor.TabIndex = 1;
            // 
            // rtbSourceCode
            // 
            this.rtbSourceCode.AcceptsTab = true;
            this.rtbSourceCode.BackColor = System.Drawing.Color.White;
            this.rtbSourceCode.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbSourceCode.ContextMenuStrip = this.cmsSourceEditor;
            this.rtbSourceCode.DetectUrls = false;
            this.rtbSourceCode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbSourceCode.Font = new System.Drawing.Font("Consolas", 10F);
            this.rtbSourceCode.ForeColor = System.Drawing.Color.Black;
            this.rtbSourceCode.HideSelection = false;
            this.rtbSourceCode.Location = new System.Drawing.Point(48, 0);
            this.rtbSourceCode.Name = "rtbSourceCode";
            this.rtbSourceCode.Size = new System.Drawing.Size(543, 288);
            this.rtbSourceCode.TabIndex = 1;
            this.rtbSourceCode.Text = "";
            this.rtbSourceCode.WordWrap = false;
            // 
            // cmsSourceEditor
            // 
            this.cmsSourceEditor.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuSourceUndo,
            this.mnuSourceRedo,
            this.mnuSourceSeparator1,
            this.mnuSourceCut,
            this.mnuSourceCopy,
            this.mnuSourcePaste,
            this.mnuSourceSelectAll,
            this.mnuSourceSeparator2,
            this.mnuSourceComment,
            this.mnuSourceUncomment,
            this.mnuSourceFormat,
            this.mnuSourceSeparator3,
            this.mnuSourceGoToDefinition,
            this.mnuSourceFindReferences,
            this.mnuSourceFunctionHelp,
            this.mnuSourceSeparator4,
            this.mnuSourceCompile});
            this.cmsSourceEditor.Name = "cmsSourceEditor";
            this.cmsSourceEditor.Size = new System.Drawing.Size(227, 314);
            // 
            // mnuSourceUndo
            // 
            this.mnuSourceUndo.Name = "mnuSourceUndo";
            this.mnuSourceUndo.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Z)));
            this.mnuSourceUndo.Size = new System.Drawing.Size(226, 22);
            this.mnuSourceUndo.Text = "Undo";
            // 
            // mnuSourceRedo
            // 
            this.mnuSourceRedo.Name = "mnuSourceRedo";
            this.mnuSourceRedo.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Y)));
            this.mnuSourceRedo.Size = new System.Drawing.Size(226, 22);
            this.mnuSourceRedo.Text = "Redo";
            // 
            // mnuSourceSeparator1
            // 
            this.mnuSourceSeparator1.Name = "mnuSourceSeparator1";
            this.mnuSourceSeparator1.Size = new System.Drawing.Size(223, 6);
            // 
            // mnuSourceCut
            // 
            this.mnuSourceCut.Name = "mnuSourceCut";
            this.mnuSourceCut.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.X)));
            this.mnuSourceCut.Size = new System.Drawing.Size(226, 22);
            this.mnuSourceCut.Text = "Cut";
            // 
            // mnuSourceCopy
            // 
            this.mnuSourceCopy.Name = "mnuSourceCopy";
            this.mnuSourceCopy.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.C)));
            this.mnuSourceCopy.Size = new System.Drawing.Size(226, 22);
            this.mnuSourceCopy.Text = "Copy";
            // 
            // mnuSourcePaste
            // 
            this.mnuSourcePaste.Name = "mnuSourcePaste";
            this.mnuSourcePaste.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.V)));
            this.mnuSourcePaste.Size = new System.Drawing.Size(226, 22);
            this.mnuSourcePaste.Text = "Paste";
            // 
            // mnuSourceSelectAll
            // 
            this.mnuSourceSelectAll.Name = "mnuSourceSelectAll";
            this.mnuSourceSelectAll.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.A)));
            this.mnuSourceSelectAll.Size = new System.Drawing.Size(226, 22);
            this.mnuSourceSelectAll.Text = "Select All";
            // 
            // mnuSourceSeparator2
            // 
            this.mnuSourceSeparator2.Name = "mnuSourceSeparator2";
            this.mnuSourceSeparator2.Size = new System.Drawing.Size(223, 6);
            // 
            // mnuSourceComment
            // 
            this.mnuSourceComment.Name = "mnuSourceComment";
            this.mnuSourceComment.Size = new System.Drawing.Size(226, 22);
            this.mnuSourceComment.Text = "Comment Selection";
            // 
            // mnuSourceUncomment
            // 
            this.mnuSourceUncomment.Name = "mnuSourceUncomment";
            this.mnuSourceUncomment.Size = new System.Drawing.Size(226, 22);
            this.mnuSourceUncomment.Text = "Uncomment Selection";
            // 
            // mnuSourceFormat
            // 
            this.mnuSourceFormat.Name = "mnuSourceFormat";
            this.mnuSourceFormat.Size = new System.Drawing.Size(226, 22);
            this.mnuSourceFormat.Text = "Format Document";
            // 
            // mnuSourceSeparator3
            // 
            this.mnuSourceSeparator3.Name = "mnuSourceSeparator3";
            this.mnuSourceSeparator3.Size = new System.Drawing.Size(223, 6);
            // 
            // mnuSourceGoToDefinition
            // 
            this.mnuSourceGoToDefinition.Name = "mnuSourceGoToDefinition";
            this.mnuSourceGoToDefinition.ShortcutKeys = System.Windows.Forms.Keys.F12;
            this.mnuSourceGoToDefinition.Size = new System.Drawing.Size(226, 22);
            this.mnuSourceGoToDefinition.Text = "Go To Definition";
            // 
            // mnuSourceFindReferences
            // 
            this.mnuSourceFindReferences.Name = "mnuSourceFindReferences";
            this.mnuSourceFindReferences.Size = new System.Drawing.Size(226, 22);
            this.mnuSourceFindReferences.Text = "Find All References";
            // 
            // mnuSourceFunctionHelp
            // 
            this.mnuSourceFunctionHelp.Name = "mnuSourceFunctionHelp";
            this.mnuSourceFunctionHelp.ShortcutKeys = System.Windows.Forms.Keys.F1;
            this.mnuSourceFunctionHelp.Size = new System.Drawing.Size(226, 22);
            this.mnuSourceFunctionHelp.Text = "Function Documentation";
            // 
            // mnuSourceSeparator4
            // 
            this.mnuSourceSeparator4.Name = "mnuSourceSeparator4";
            this.mnuSourceSeparator4.Size = new System.Drawing.Size(223, 6);
            // 
            // mnuSourceCompile
            // 
            this.mnuSourceCompile.Name = "mnuSourceCompile";
            this.mnuSourceCompile.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.B)));
            this.mnuSourceCompile.Size = new System.Drawing.Size(226, 22);
            this.mnuSourceCompile.Text = "Compile Script";
            // 
            // pnlLineNumbers
            // 
            this.pnlLineNumbers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.pnlLineNumbers.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLineNumbers.Location = new System.Drawing.Point(0, 0);
            this.pnlLineNumbers.Name = "pnlLineNumbers";
            this.pnlLineNumbers.Size = new System.Drawing.Size(48, 288);
            this.pnlLineNumbers.TabIndex = 0;
            // 
            // pnlSourceNavigation
            // 
            this.pnlSourceNavigation.Controls.Add(this.lblScriptSymbol);
            this.pnlSourceNavigation.Controls.Add(this.cboScriptSymbol);
            this.pnlSourceNavigation.Controls.Add(this.chkWordWrap);
            this.pnlSourceNavigation.Controls.Add(this.chkLineNumbers);
            this.pnlSourceNavigation.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSourceNavigation.Location = new System.Drawing.Point(0, 0);
            this.pnlSourceNavigation.Name = "pnlSourceNavigation";
            this.pnlSourceNavigation.Size = new System.Drawing.Size(593, 32);
            this.pnlSourceNavigation.TabIndex = 0;
            // 
            // lblScriptSymbol
            // 
            this.lblScriptSymbol.AutoSize = true;
            this.lblScriptSymbol.Location = new System.Drawing.Point(6, 10);
            this.lblScriptSymbol.Name = "lblScriptSymbol";
            this.lblScriptSymbol.Size = new System.Drawing.Size(44, 13);
            this.lblScriptSymbol.TabIndex = 0;
            this.lblScriptSymbol.Text = "Symbol:";
            // 
            // cboScriptSymbol
            // 
            this.cboScriptSymbol.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboScriptSymbol.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboScriptSymbol.FormattingEnabled = true;
            this.cboScriptSymbol.Location = new System.Drawing.Point(58, 5);
            this.cboScriptSymbol.Name = "cboScriptSymbol";
            this.cboScriptSymbol.Size = new System.Drawing.Size(323, 21);
            this.cboScriptSymbol.TabIndex = 0;
            this.ttpEditor.SetToolTip(this.cboScriptSymbol, "Navigate to a symbol in the current source script.");
            // 
            // chkWordWrap
            // 
            this.chkWordWrap.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chkWordWrap.AutoSize = true;
            this.chkWordWrap.Location = new System.Drawing.Point(414, 8);
            this.chkWordWrap.Name = "chkWordWrap";
            this.chkWordWrap.Size = new System.Drawing.Size(81, 17);
            this.chkWordWrap.TabIndex = 1;
            this.chkWordWrap.Text = "Word Wrap";
            this.ttpEditor.SetToolTip(this.chkWordWrap, "Enable or disable visual source code wrapping.");
            this.chkWordWrap.UseVisualStyleBackColor = true;
            // 
            // chkLineNumbers
            // 
            this.chkLineNumbers.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chkLineNumbers.AutoSize = true;
            this.chkLineNumbers.Checked = true;
            this.chkLineNumbers.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkLineNumbers.Location = new System.Drawing.Point(498, 8);
            this.chkLineNumbers.Name = "chkLineNumbers";
            this.chkLineNumbers.Size = new System.Drawing.Size(91, 17);
            this.chkLineNumbers.TabIndex = 2;
            this.chkLineNumbers.Text = "Line Numbers";
            this.ttpEditor.SetToolTip(this.chkLineNumbers, "Show or hide the source editor line number margin.");
            this.chkLineNumbers.UseVisualStyleBackColor = true;
            // 
            // tpgBytecode
            // 
            this.tpgBytecode.Controls.Add(this.rtbBytecode);
            this.tpgBytecode.Controls.Add(this.tlsBytecode);
            this.tpgBytecode.Location = new System.Drawing.Point(4, 22);
            this.tpgBytecode.Name = "tpgBytecode";
            this.tpgBytecode.Size = new System.Drawing.Size(593, 322);
            this.tpgBytecode.TabIndex = 1;
            this.tpgBytecode.Text = "Compiled Bytecode";
            this.tpgBytecode.UseVisualStyleBackColor = true;
            // 
            // rtbBytecode
            // 
            this.rtbBytecode.BackColor = System.Drawing.Color.White;
            this.rtbBytecode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.rtbBytecode.DetectUrls = false;
            this.rtbBytecode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbBytecode.Font = new System.Drawing.Font("Consolas", 9F);
            this.rtbBytecode.Location = new System.Drawing.Point(0, 25);
            this.rtbBytecode.Name = "rtbBytecode";
            this.rtbBytecode.ReadOnly = true;
            this.rtbBytecode.Size = new System.Drawing.Size(593, 297);
            this.rtbBytecode.TabIndex = 1;
            this.rtbBytecode.Text = "No compiled bytecode available.";
            this.rtbBytecode.WordWrap = false;
            // 
            // tlsBytecode
            // 
            this.tlsBytecode.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsBytecode.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbRefreshBytecode,
            this.tsbCopyBytecode,
            this.tsbExportBytecode});
            this.tlsBytecode.Location = new System.Drawing.Point(0, 0);
            this.tlsBytecode.Name = "tlsBytecode";
            this.tlsBytecode.Size = new System.Drawing.Size(593, 25);
            this.tlsBytecode.TabIndex = 0;
            // 
            // tsbRefreshBytecode
            // 
            this.tsbRefreshBytecode.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRefreshBytecode.Name = "tsbRefreshBytecode";
            this.tsbRefreshBytecode.Size = new System.Drawing.Size(50, 22);
            this.tsbRefreshBytecode.Text = "Refresh";
            // 
            // tsbCopyBytecode
            // 
            this.tsbCopyBytecode.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbCopyBytecode.Name = "tsbCopyBytecode";
            this.tsbCopyBytecode.Size = new System.Drawing.Size(39, 22);
            this.tsbCopyBytecode.Text = "Copy";
            // 
            // tsbExportBytecode
            // 
            this.tsbExportBytecode.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbExportBytecode.Name = "tsbExportBytecode";
            this.tsbExportBytecode.Size = new System.Drawing.Size(113, 22);
            this.tsbExportBytecode.Text = "Export Disassembly";
            // 
            // tpgScriptProperties
            // 
            this.tpgScriptProperties.Controls.Add(this.prgScriptProperties);
            this.tpgScriptProperties.Location = new System.Drawing.Point(4, 22);
            this.tpgScriptProperties.Name = "tpgScriptProperties";
            this.tpgScriptProperties.Padding = new System.Windows.Forms.Padding(3);
            this.tpgScriptProperties.Size = new System.Drawing.Size(593, 322);
            this.tpgScriptProperties.TabIndex = 2;
            this.tpgScriptProperties.Text = "Properties";
            this.tpgScriptProperties.UseVisualStyleBackColor = true;
            // 
            // prgScriptProperties
            // 
            this.prgScriptProperties.Dock = System.Windows.Forms.DockStyle.Fill;
            this.prgScriptProperties.Location = new System.Drawing.Point(3, 3);
            this.prgScriptProperties.Name = "prgScriptProperties";
            this.prgScriptProperties.PropertySort = System.Windows.Forms.PropertySort.Categorized;
            this.prgScriptProperties.Size = new System.Drawing.Size(587, 316);
            this.prgScriptProperties.TabIndex = 0;
            // 
            // tabReference
            // 
            this.tabReference.Controls.Add(this.tpgFunctions);
            this.tabReference.Controls.Add(this.tpgConstants);
            this.tabReference.Controls.Add(this.tpgSymbols);
            this.tabReference.Controls.Add(this.tpgIncludes);
            this.tabReference.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabReference.Location = new System.Drawing.Point(0, 24);
            this.tabReference.Multiline = true;
            this.tabReference.Name = "tabReference";
            this.tabReference.SelectedIndex = 0;
            this.tabReference.Size = new System.Drawing.Size(231, 356);
            this.tabReference.TabIndex = 0;
            // 
            // tpgFunctions
            // 
            this.tpgFunctions.Controls.Add(this.spcFunctions);
            this.tpgFunctions.Location = new System.Drawing.Point(4, 22);
            this.tpgFunctions.Name = "tpgFunctions";
            this.tpgFunctions.Padding = new System.Windows.Forms.Padding(3);
            this.tpgFunctions.Size = new System.Drawing.Size(223, 330);
            this.tpgFunctions.TabIndex = 0;
            this.tpgFunctions.Text = "Functions";
            this.tpgFunctions.UseVisualStyleBackColor = true;
            // 
            // spcFunctions
            // 
            this.spcFunctions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spcFunctions.Location = new System.Drawing.Point(3, 3);
            this.spcFunctions.Name = "spcFunctions";
            this.spcFunctions.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // spcFunctions.Panel1
            // 
            this.spcFunctions.Panel1.Controls.Add(this.lvwFunctions);
            this.spcFunctions.Panel1.Controls.Add(this.pnlFunctionSearch);
            this.spcFunctions.Panel1MinSize = 80;
            // 
            // spcFunctions.Panel2
            // 
            this.spcFunctions.Panel2.Controls.Add(this.rtbFunctionInformation);
            this.spcFunctions.Panel2.Controls.Add(this.pnlFunctionActions);
            this.spcFunctions.Panel2MinSize = 75;
            this.spcFunctions.Size = new System.Drawing.Size(217, 324);
            this.spcFunctions.SplitterDistance = 189;
            this.spcFunctions.SplitterWidth = 5;
            this.spcFunctions.TabIndex = 0;
            // 
            // lvwFunctions
            // 
            this.lvwFunctions.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colFunctionName,
            this.colFunctionReturnType});
            this.lvwFunctions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwFunctions.FullRowSelect = true;
            this.lvwFunctions.HideSelection = false;
            this.lvwFunctions.Location = new System.Drawing.Point(0, 56);
            this.lvwFunctions.MultiSelect = false;
            this.lvwFunctions.Name = "lvwFunctions";
            this.lvwFunctions.ShowItemToolTips = true;
            this.lvwFunctions.Size = new System.Drawing.Size(217, 133);
            this.lvwFunctions.Sorting = System.Windows.Forms.SortOrder.Ascending;
            this.lvwFunctions.TabIndex = 1;
            this.lvwFunctions.UseCompatibleStateImageBehavior = false;
            this.lvwFunctions.View = System.Windows.Forms.View.Details;
            // 
            // colFunctionName
            // 
            this.colFunctionName.Text = "Function";
            this.colFunctionName.Width = 180;
            // 
            // colFunctionReturnType
            // 
            this.colFunctionReturnType.Text = "Returns";
            this.colFunctionReturnType.Width = 80;
            // 
            // pnlFunctionSearch
            // 
            this.pnlFunctionSearch.Controls.Add(this.txtFunctionSearch);
            this.pnlFunctionSearch.Controls.Add(this.cboFunctionCategory);
            this.pnlFunctionSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFunctionSearch.Location = new System.Drawing.Point(0, 0);
            this.pnlFunctionSearch.Name = "pnlFunctionSearch";
            this.pnlFunctionSearch.Size = new System.Drawing.Size(217, 56);
            this.pnlFunctionSearch.TabIndex = 0;
            // 
            // txtFunctionSearch
            // 
            this.txtFunctionSearch.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtFunctionSearch.Location = new System.Drawing.Point(4, 4);
            this.txtFunctionSearch.Name = "txtFunctionSearch";
            this.txtFunctionSearch.Size = new System.Drawing.Size(209, 20);
            this.txtFunctionSearch.TabIndex = 0;
            this.ttpEditor.SetToolTip(this.txtFunctionSearch, "Search the selected game\'s NWScript function reference.");
            // 
            // cboFunctionCategory
            // 
            this.cboFunctionCategory.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboFunctionCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFunctionCategory.FormattingEnabled = true;
            this.cboFunctionCategory.Items.AddRange(new object[] {
            "All Functions",
            "Actions",
            "Objects",
            "Creatures",
            "Combat",
            "Dialogue",
            "Effects",
            "Items",
            "Areas",
            "Modules",
            "Inventory",
            "Variables",
            "Mathematics",
            "Strings",
            "Journal",
            "Sound",
            "Utility"});
            this.cboFunctionCategory.Location = new System.Drawing.Point(4, 29);
            this.cboFunctionCategory.Name = "cboFunctionCategory";
            this.cboFunctionCategory.Size = new System.Drawing.Size(209, 21);
            this.cboFunctionCategory.TabIndex = 1;
            // 
            // rtbFunctionInformation
            // 
            this.rtbFunctionInformation.BackColor = System.Drawing.Color.White;
            this.rtbFunctionInformation.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.rtbFunctionInformation.DetectUrls = false;
            this.rtbFunctionInformation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbFunctionInformation.Font = new System.Drawing.Font("Consolas", 9F);
            this.rtbFunctionInformation.Location = new System.Drawing.Point(0, 0);
            this.rtbFunctionInformation.Name = "rtbFunctionInformation";
            this.rtbFunctionInformation.ReadOnly = true;
            this.rtbFunctionInformation.Size = new System.Drawing.Size(217, 96);
            this.rtbFunctionInformation.TabIndex = 0;
            this.rtbFunctionInformation.Text = "Select a function to view its signature and documentation.";
            // 
            // pnlFunctionActions
            // 
            this.pnlFunctionActions.Controls.Add(this.btnInsertFunction);
            this.pnlFunctionActions.Controls.Add(this.btnCopySignature);
            this.pnlFunctionActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFunctionActions.Location = new System.Drawing.Point(0, 96);
            this.pnlFunctionActions.Name = "pnlFunctionActions";
            this.pnlFunctionActions.Size = new System.Drawing.Size(217, 34);
            this.pnlFunctionActions.TabIndex = 1;
            // 
            // btnInsertFunction
            // 
            this.btnInsertFunction.Location = new System.Drawing.Point(4, 4);
            this.btnInsertFunction.Name = "btnInsertFunction";
            this.btnInsertFunction.Size = new System.Drawing.Size(100, 26);
            this.btnInsertFunction.TabIndex = 0;
            this.btnInsertFunction.Text = "Insert Function";
            this.ttpEditor.SetToolTip(this.btnInsertFunction, "Insert the selected function into the source editor.");
            this.btnInsertFunction.UseVisualStyleBackColor = true;
            // 
            // btnCopySignature
            // 
            this.btnCopySignature.Location = new System.Drawing.Point(110, 4);
            this.btnCopySignature.Name = "btnCopySignature";
            this.btnCopySignature.Size = new System.Drawing.Size(100, 26);
            this.btnCopySignature.TabIndex = 1;
            this.btnCopySignature.Text = "Copy Signature";
            this.btnCopySignature.UseVisualStyleBackColor = true;
            // 
            // tpgConstants
            // 
            this.tpgConstants.Controls.Add(this.lvwConstants);
            this.tpgConstants.Controls.Add(this.pnlConstantActions);
            this.tpgConstants.Controls.Add(this.pnlConstantSearch);
            this.tpgConstants.Location = new System.Drawing.Point(4, 22);
            this.tpgConstants.Name = "tpgConstants";
            this.tpgConstants.Padding = new System.Windows.Forms.Padding(3);
            this.tpgConstants.Size = new System.Drawing.Size(272, 330);
            this.tpgConstants.TabIndex = 1;
            this.tpgConstants.Text = "Constants";
            this.tpgConstants.UseVisualStyleBackColor = true;
            // 
            // lvwConstants
            // 
            this.lvwConstants.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colConstantName,
            this.colConstantType,
            this.colConstantValue});
            this.lvwConstants.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwConstants.FullRowSelect = true;
            this.lvwConstants.HideSelection = false;
            this.lvwConstants.Location = new System.Drawing.Point(3, 33);
            this.lvwConstants.MultiSelect = false;
            this.lvwConstants.Name = "lvwConstants";
            this.lvwConstants.ShowItemToolTips = true;
            this.lvwConstants.Size = new System.Drawing.Size(266, 260);
            this.lvwConstants.Sorting = System.Windows.Forms.SortOrder.Ascending;
            this.lvwConstants.TabIndex = 1;
            this.lvwConstants.UseCompatibleStateImageBehavior = false;
            this.lvwConstants.View = System.Windows.Forms.View.Details;
            // 
            // colConstantName
            // 
            this.colConstantName.Text = "Constant";
            this.colConstantName.Width = 180;
            // 
            // colConstantType
            // 
            this.colConstantType.Text = "Type";
            this.colConstantType.Width = 65;
            // 
            // colConstantValue
            // 
            this.colConstantValue.Text = "Value";
            this.colConstantValue.Width = 100;
            // 
            // pnlConstantActions
            // 
            this.pnlConstantActions.Controls.Add(this.btnInsertConstant);
            this.pnlConstantActions.Controls.Add(this.btnCopyConstant);
            this.pnlConstantActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlConstantActions.Location = new System.Drawing.Point(3, 293);
            this.pnlConstantActions.Name = "pnlConstantActions";
            this.pnlConstantActions.Size = new System.Drawing.Size(266, 34);
            this.pnlConstantActions.TabIndex = 2;
            // 
            // btnInsertConstant
            // 
            this.btnInsertConstant.Location = new System.Drawing.Point(4, 4);
            this.btnInsertConstant.Name = "btnInsertConstant";
            this.btnInsertConstant.Size = new System.Drawing.Size(105, 26);
            this.btnInsertConstant.TabIndex = 0;
            this.btnInsertConstant.Text = "Insert Constant";
            this.ttpEditor.SetToolTip(this.btnInsertConstant, "Insert the selected constant into the source editor.");
            this.btnInsertConstant.UseVisualStyleBackColor = true;
            // 
            // btnCopyConstant
            // 
            this.btnCopyConstant.Location = new System.Drawing.Point(115, 4);
            this.btnCopyConstant.Name = "btnCopyConstant";
            this.btnCopyConstant.Size = new System.Drawing.Size(95, 26);
            this.btnCopyConstant.TabIndex = 1;
            this.btnCopyConstant.Text = "Copy Constant";
            this.btnCopyConstant.UseVisualStyleBackColor = true;
            // 
            // pnlConstantSearch
            // 
            this.pnlConstantSearch.Controls.Add(this.txtConstantSearch);
            this.pnlConstantSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlConstantSearch.Location = new System.Drawing.Point(3, 3);
            this.pnlConstantSearch.Name = "pnlConstantSearch";
            this.pnlConstantSearch.Size = new System.Drawing.Size(266, 30);
            this.pnlConstantSearch.TabIndex = 0;
            // 
            // txtConstantSearch
            // 
            this.txtConstantSearch.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtConstantSearch.Location = new System.Drawing.Point(4, 5);
            this.txtConstantSearch.Name = "txtConstantSearch";
            this.txtConstantSearch.Size = new System.Drawing.Size(258, 20);
            this.txtConstantSearch.TabIndex = 0;
            this.ttpEditor.SetToolTip(this.txtConstantSearch, "Search the selected game\'s NWScript constants.");
            // 
            // tpgSymbols
            // 
            this.tpgSymbols.Controls.Add(this.tvwSymbols);
            this.tpgSymbols.Controls.Add(this.tlsSymbols);
            this.tpgSymbols.Location = new System.Drawing.Point(4, 22);
            this.tpgSymbols.Name = "tpgSymbols";
            this.tpgSymbols.Padding = new System.Windows.Forms.Padding(3);
            this.tpgSymbols.Size = new System.Drawing.Size(272, 330);
            this.tpgSymbols.TabIndex = 2;
            this.tpgSymbols.Text = "Symbols";
            this.tpgSymbols.UseVisualStyleBackColor = true;
            // 
            // tvwSymbols
            // 
            this.tvwSymbols.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tvwSymbols.HideSelection = false;
            this.tvwSymbols.Location = new System.Drawing.Point(3, 28);
            this.tvwSymbols.Name = "tvwSymbols";
            treeNode1.Name = "trnFunctions";
            treeNode1.Text = "Functions";
            treeNode2.Name = "trnVariables";
            treeNode2.Text = "Variables";
            treeNode3.Name = "trnStructures";
            treeNode3.Text = "Structures";
            treeNode4.Name = "trnConstants";
            treeNode4.Text = "Constants";
            treeNode5.Name = "trnIncludes";
            treeNode5.Text = "Includes";
            this.tvwSymbols.Nodes.AddRange(new System.Windows.Forms.TreeNode[] {
            treeNode1,
            treeNode2,
            treeNode3,
            treeNode4,
            treeNode5});
            this.tvwSymbols.ShowNodeToolTips = true;
            this.tvwSymbols.Size = new System.Drawing.Size(266, 299);
            this.tvwSymbols.TabIndex = 1;
            // 
            // tlsSymbols
            // 
            this.tlsSymbols.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsSymbols.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbRefreshSymbols,
            this.tsbGoToSymbol});
            this.tlsSymbols.Location = new System.Drawing.Point(3, 3);
            this.tlsSymbols.Name = "tlsSymbols";
            this.tlsSymbols.Size = new System.Drawing.Size(266, 25);
            this.tlsSymbols.TabIndex = 0;
            // 
            // tsbRefreshSymbols
            // 
            this.tsbRefreshSymbols.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRefreshSymbols.Name = "tsbRefreshSymbols";
            this.tsbRefreshSymbols.Size = new System.Drawing.Size(50, 22);
            this.tsbRefreshSymbols.Text = "Refresh";
            // 
            // tsbGoToSymbol
            // 
            this.tsbGoToSymbol.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbGoToSymbol.Name = "tsbGoToSymbol";
            this.tsbGoToSymbol.Size = new System.Drawing.Size(96, 22);
            this.tsbGoToSymbol.Text = "Go To Definition";
            // 
            // tpgIncludes
            // 
            this.tpgIncludes.Controls.Add(this.lvwIncludes);
            this.tpgIncludes.Controls.Add(this.tlsIncludes);
            this.tpgIncludes.Location = new System.Drawing.Point(4, 22);
            this.tpgIncludes.Name = "tpgIncludes";
            this.tpgIncludes.Padding = new System.Windows.Forms.Padding(3);
            this.tpgIncludes.Size = new System.Drawing.Size(272, 330);
            this.tpgIncludes.TabIndex = 3;
            this.tpgIncludes.Text = "Includes";
            this.tpgIncludes.UseVisualStyleBackColor = true;
            // 
            // lvwIncludes
            // 
            this.lvwIncludes.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colIncludeName,
            this.colIncludeStatus,
            this.colIncludePath});
            this.lvwIncludes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwIncludes.FullRowSelect = true;
            this.lvwIncludes.HideSelection = false;
            this.lvwIncludes.Location = new System.Drawing.Point(3, 28);
            this.lvwIncludes.Name = "lvwIncludes";
            this.lvwIncludes.ShowItemToolTips = true;
            this.lvwIncludes.Size = new System.Drawing.Size(266, 299);
            this.lvwIncludes.TabIndex = 1;
            this.lvwIncludes.UseCompatibleStateImageBehavior = false;
            this.lvwIncludes.View = System.Windows.Forms.View.Details;
            // 
            // colIncludeName
            // 
            this.colIncludeName.Text = "Include";
            this.colIncludeName.Width = 150;
            // 
            // colIncludeStatus
            // 
            this.colIncludeStatus.Text = "Status";
            this.colIncludeStatus.Width = 100;
            // 
            // colIncludePath
            // 
            this.colIncludePath.Text = "Resolved Path";
            this.colIncludePath.Width = 250;
            // 
            // tlsIncludes
            // 
            this.tlsIncludes.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsIncludes.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbAddInclude,
            this.tsbOpenInclude,
            this.tsbResolveIncludes});
            this.tlsIncludes.Location = new System.Drawing.Point(3, 3);
            this.tlsIncludes.Name = "tlsIncludes";
            this.tlsIncludes.Size = new System.Drawing.Size(266, 25);
            this.tlsIncludes.TabIndex = 0;
            // 
            // tsbAddInclude
            // 
            this.tsbAddInclude.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbAddInclude.Name = "tsbAddInclude";
            this.tsbAddInclude.Size = new System.Drawing.Size(33, 22);
            this.tsbAddInclude.Text = "Add";
            // 
            // tsbOpenInclude
            // 
            this.tsbOpenInclude.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbOpenInclude.Name = "tsbOpenInclude";
            this.tsbOpenInclude.Size = new System.Drawing.Size(40, 22);
            this.tsbOpenInclude.Text = "Open";
            // 
            // tsbResolveIncludes
            // 
            this.tsbResolveIncludes.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbResolveIncludes.Name = "tsbResolveIncludes";
            this.tsbResolveIncludes.Size = new System.Drawing.Size(51, 22);
            this.tsbResolveIncludes.Text = "Resolve";
            // 
            // lblReference
            // 
            this.lblReference.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblReference.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblReference.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblReference.Location = new System.Drawing.Point(0, 0);
            this.lblReference.Name = "lblReference";
            this.lblReference.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lblReference.Size = new System.Drawing.Size(231, 24);
            this.lblReference.TabIndex = 1;
            this.lblReference.Text = "NWScript Reference";
            this.lblReference.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tabDiagnostics
            // 
            this.tabDiagnostics.Controls.Add(this.tpgOutput);
            this.tabDiagnostics.Controls.Add(this.tpgErrorList);
            this.tabDiagnostics.Controls.Add(this.tpgSearchResults);
            this.tabDiagnostics.Controls.Add(this.tpgBuildHistory);
            this.tabDiagnostics.Controls.Add(this.tpgDependencies);
            this.tabDiagnostics.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabDiagnostics.Location = new System.Drawing.Point(0, 0);
            this.tabDiagnostics.Name = "tabDiagnostics";
            this.tabDiagnostics.SelectedIndex = 0;
            this.tabDiagnostics.Size = new System.Drawing.Size(1040, 134);
            this.tabDiagnostics.TabIndex = 0;
            // 
            // tpgOutput
            // 
            this.tpgOutput.Controls.Add(this.rtbOutput);
            this.tpgOutput.Controls.Add(this.pnlOutputOptions);
            this.tpgOutput.Location = new System.Drawing.Point(4, 22);
            this.tpgOutput.Name = "tpgOutput";
            this.tpgOutput.Padding = new System.Windows.Forms.Padding(3);
            this.tpgOutput.Size = new System.Drawing.Size(1032, 108);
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
            this.rtbOutput.Location = new System.Drawing.Point(3, 33);
            this.rtbOutput.Name = "rtbOutput";
            this.rtbOutput.ReadOnly = true;
            this.rtbOutput.Size = new System.Drawing.Size(1026, 72);
            this.rtbOutput.TabIndex = 1;
            this.rtbOutput.Text = "Odyssey NWScript Editor - Ready.\nCompiler status: Not initialised.";
            this.rtbOutput.WordWrap = false;
            // 
            // pnlOutputOptions
            // 
            this.pnlOutputOptions.Controls.Add(this.lblOutputSource);
            this.pnlOutputOptions.Controls.Add(this.cboOutputSource);
            this.pnlOutputOptions.Controls.Add(this.btnClearOutput);
            this.pnlOutputOptions.Controls.Add(this.btnSaveOutput);
            this.pnlOutputOptions.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlOutputOptions.Location = new System.Drawing.Point(3, 3);
            this.pnlOutputOptions.Name = "pnlOutputOptions";
            this.pnlOutputOptions.Size = new System.Drawing.Size(1026, 30);
            this.pnlOutputOptions.TabIndex = 0;
            // 
            // lblOutputSource
            // 
            this.lblOutputSource.AutoSize = true;
            this.lblOutputSource.Location = new System.Drawing.Point(5, 9);
            this.lblOutputSource.Name = "lblOutputSource";
            this.lblOutputSource.Size = new System.Drawing.Size(93, 13);
            this.lblOutputSource.TabIndex = 0;
            this.lblOutputSource.Text = "Show output from:";
            // 
            // cboOutputSource
            // 
            this.cboOutputSource.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboOutputSource.FormattingEnabled = true;
            this.cboOutputSource.Items.AddRange(new object[] {
            "All Sources",
            "Script Editor",
            "Script Compiler",
            "Script Validator",
            "Script Analysis",
            "Bytecode Disassembler",
            "Odyssey SDK"});
            this.cboOutputSource.Location = new System.Drawing.Point(112, 4);
            this.cboOutputSource.Name = "cboOutputSource";
            this.cboOutputSource.Size = new System.Drawing.Size(250, 21);
            this.cboOutputSource.TabIndex = 0;
            // 
            // btnClearOutput
            // 
            this.btnClearOutput.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClearOutput.Location = new System.Drawing.Point(840, 3);
            this.btnClearOutput.Name = "btnClearOutput";
            this.btnClearOutput.Size = new System.Drawing.Size(88, 24);
            this.btnClearOutput.TabIndex = 1;
            this.btnClearOutput.Text = "Clear";
            this.btnClearOutput.UseVisualStyleBackColor = true;
            // 
            // btnSaveOutput
            // 
            this.btnSaveOutput.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSaveOutput.Location = new System.Drawing.Point(934, 3);
            this.btnSaveOutput.Name = "btnSaveOutput";
            this.btnSaveOutput.Size = new System.Drawing.Size(88, 24);
            this.btnSaveOutput.TabIndex = 2;
            this.btnSaveOutput.Text = "Save Output";
            this.btnSaveOutput.UseVisualStyleBackColor = true;
            // 
            // tpgErrorList
            // 
            this.tpgErrorList.Controls.Add(this.lvwErrors);
            this.tpgErrorList.Controls.Add(this.tlsErrors);
            this.tpgErrorList.Location = new System.Drawing.Point(4, 22);
            this.tpgErrorList.Name = "tpgErrorList";
            this.tpgErrorList.Padding = new System.Windows.Forms.Padding(3);
            this.tpgErrorList.Size = new System.Drawing.Size(1248, 108);
            this.tpgErrorList.TabIndex = 1;
            this.tpgErrorList.Text = "Error List";
            this.tpgErrorList.UseVisualStyleBackColor = true;
            // 
            // lvwErrors
            // 
            this.lvwErrors.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colErrorSeverity,
            this.colErrorCode,
            this.colErrorDescription,
            this.colErrorScript,
            this.colErrorLine,
            this.colErrorColumn});
            this.lvwErrors.ContextMenuStrip = this.cmsErrors;
            this.lvwErrors.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwErrors.FullRowSelect = true;
            this.lvwErrors.GridLines = true;
            this.lvwErrors.HideSelection = false;
            this.lvwErrors.Location = new System.Drawing.Point(3, 28);
            this.lvwErrors.Name = "lvwErrors";
            this.lvwErrors.ShowItemToolTips = true;
            this.lvwErrors.Size = new System.Drawing.Size(1242, 77);
            this.lvwErrors.TabIndex = 1;
            this.lvwErrors.UseCompatibleStateImageBehavior = false;
            this.lvwErrors.View = System.Windows.Forms.View.Details;
            // 
            // colErrorSeverity
            // 
            this.colErrorSeverity.Text = "Severity";
            this.colErrorSeverity.Width = 90;
            // 
            // colErrorCode
            // 
            this.colErrorCode.Text = "Code";
            this.colErrorCode.Width = 100;
            // 
            // colErrorDescription
            // 
            this.colErrorDescription.Text = "Description";
            this.colErrorDescription.Width = 650;
            // 
            // colErrorScript
            // 
            this.colErrorScript.Text = "Script";
            this.colErrorScript.Width = 220;
            // 
            // colErrorLine
            // 
            this.colErrorLine.Text = "Line";
            this.colErrorLine.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.colErrorLine.Width = 70;
            // 
            // colErrorColumn
            // 
            this.colErrorColumn.Text = "Column";
            this.colErrorColumn.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.colErrorColumn.Width = 70;
            // 
            // cmsErrors
            // 
            this.cmsErrors.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuErrorGoToSource,
            this.mnuErrorCopy,
            this.mnuErrorCopyAll,
            this.mnuErrorSeparator1,
            this.mnuErrorClear});
            this.cmsErrors.Name = "cmsErrors";
            this.cmsErrors.Size = new System.Drawing.Size(151, 98);
            // 
            // mnuErrorGoToSource
            // 
            this.mnuErrorGoToSource.Name = "mnuErrorGoToSource";
            this.mnuErrorGoToSource.Size = new System.Drawing.Size(150, 22);
            this.mnuErrorGoToSource.Text = "Go To Source";
            // 
            // mnuErrorCopy
            // 
            this.mnuErrorCopy.Name = "mnuErrorCopy";
            this.mnuErrorCopy.Size = new System.Drawing.Size(150, 22);
            this.mnuErrorCopy.Text = "Copy Selected";
            // 
            // mnuErrorCopyAll
            // 
            this.mnuErrorCopyAll.Name = "mnuErrorCopyAll";
            this.mnuErrorCopyAll.Size = new System.Drawing.Size(150, 22);
            this.mnuErrorCopyAll.Text = "Copy All";
            // 
            // mnuErrorSeparator1
            // 
            this.mnuErrorSeparator1.Name = "mnuErrorSeparator1";
            this.mnuErrorSeparator1.Size = new System.Drawing.Size(147, 6);
            // 
            // mnuErrorClear
            // 
            this.mnuErrorClear.Name = "mnuErrorClear";
            this.mnuErrorClear.Size = new System.Drawing.Size(150, 22);
            this.mnuErrorClear.Text = "Clear Error List";
            // 
            // tlsErrors
            // 
            this.tlsErrors.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsErrors.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbShowErrors,
            this.tsbShowWarnings,
            this.tsbShowMessages,
            this.tsbClearErrors});
            this.tlsErrors.Location = new System.Drawing.Point(3, 3);
            this.tlsErrors.Name = "tlsErrors";
            this.tlsErrors.Size = new System.Drawing.Size(1242, 25);
            this.tlsErrors.TabIndex = 0;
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
            // tsbClearErrors
            // 
            this.tsbClearErrors.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbClearErrors.Name = "tsbClearErrors";
            this.tsbClearErrors.Size = new System.Drawing.Size(38, 22);
            this.tsbClearErrors.Text = "Clear";
            // 
            // tpgSearchResults
            // 
            this.tpgSearchResults.Controls.Add(this.lvwSearchResults);
            this.tpgSearchResults.Location = new System.Drawing.Point(4, 22);
            this.tpgSearchResults.Name = "tpgSearchResults";
            this.tpgSearchResults.Padding = new System.Windows.Forms.Padding(3);
            this.tpgSearchResults.Size = new System.Drawing.Size(1248, 108);
            this.tpgSearchResults.TabIndex = 2;
            this.tpgSearchResults.Text = "Search Results";
            this.tpgSearchResults.UseVisualStyleBackColor = true;
            // 
            // lvwSearchResults
            // 
            this.lvwSearchResults.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colSearchScript,
            this.colSearchLine,
            this.colSearchColumn,
            this.colSearchText});
            this.lvwSearchResults.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwSearchResults.FullRowSelect = true;
            this.lvwSearchResults.GridLines = true;
            this.lvwSearchResults.HideSelection = false;
            this.lvwSearchResults.Location = new System.Drawing.Point(3, 3);
            this.lvwSearchResults.Name = "lvwSearchResults";
            this.lvwSearchResults.ShowItemToolTips = true;
            this.lvwSearchResults.Size = new System.Drawing.Size(1242, 102);
            this.lvwSearchResults.TabIndex = 0;
            this.lvwSearchResults.UseCompatibleStateImageBehavior = false;
            this.lvwSearchResults.View = System.Windows.Forms.View.Details;
            // 
            // colSearchScript
            // 
            this.colSearchScript.Text = "Script";
            this.colSearchScript.Width = 240;
            // 
            // colSearchLine
            // 
            this.colSearchLine.Text = "Line";
            this.colSearchLine.Width = 70;
            // 
            // colSearchColumn
            // 
            this.colSearchColumn.Text = "Column";
            this.colSearchColumn.Width = 70;
            // 
            // colSearchText
            // 
            this.colSearchText.Text = "Matching Source";
            this.colSearchText.Width = 820;
            // 
            // tpgBuildHistory
            // 
            this.tpgBuildHistory.Controls.Add(this.lvwBuildHistory);
            this.tpgBuildHistory.Location = new System.Drawing.Point(4, 22);
            this.tpgBuildHistory.Name = "tpgBuildHistory";
            this.tpgBuildHistory.Padding = new System.Windows.Forms.Padding(3);
            this.tpgBuildHistory.Size = new System.Drawing.Size(1248, 108);
            this.tpgBuildHistory.TabIndex = 3;
            this.tpgBuildHistory.Text = "Build History";
            this.tpgBuildHistory.UseVisualStyleBackColor = true;
            // 
            // lvwBuildHistory
            // 
            this.lvwBuildHistory.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colBuildTime,
            this.colBuildScript,
            this.colBuildGame,
            this.colBuildConfiguration,
            this.colBuildResult,
            this.colBuildDuration,
            this.colBuildOutput});
            this.lvwBuildHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwBuildHistory.FullRowSelect = true;
            this.lvwBuildHistory.GridLines = true;
            this.lvwBuildHistory.HideSelection = false;
            this.lvwBuildHistory.Location = new System.Drawing.Point(3, 3);
            this.lvwBuildHistory.Name = "lvwBuildHistory";
            this.lvwBuildHistory.ShowItemToolTips = true;
            this.lvwBuildHistory.Size = new System.Drawing.Size(1242, 102);
            this.lvwBuildHistory.TabIndex = 0;
            this.lvwBuildHistory.UseCompatibleStateImageBehavior = false;
            this.lvwBuildHistory.View = System.Windows.Forms.View.Details;
            // 
            // colBuildTime
            // 
            this.colBuildTime.Text = "Time";
            this.colBuildTime.Width = 150;
            // 
            // colBuildScript
            // 
            this.colBuildScript.Text = "Script";
            this.colBuildScript.Width = 200;
            // 
            // colBuildGame
            // 
            this.colBuildGame.Text = "Target Game";
            this.colBuildGame.Width = 150;
            // 
            // colBuildConfiguration
            // 
            this.colBuildConfiguration.Text = "Configuration";
            this.colBuildConfiguration.Width = 110;
            // 
            // colBuildResult
            // 
            this.colBuildResult.Text = "Result";
            this.colBuildResult.Width = 100;
            // 
            // colBuildDuration
            // 
            this.colBuildDuration.Text = "Duration";
            this.colBuildDuration.Width = 100;
            // 
            // colBuildOutput
            // 
            this.colBuildOutput.Text = "Output File";
            this.colBuildOutput.Width = 400;
            // 
            // tpgDependencies
            // 
            this.tpgDependencies.Controls.Add(this.spcDependencies);
            this.tpgDependencies.Location = new System.Drawing.Point(4, 22);
            this.tpgDependencies.Name = "tpgDependencies";
            this.tpgDependencies.Padding = new System.Windows.Forms.Padding(3);
            this.tpgDependencies.Size = new System.Drawing.Size(1248, 108);
            this.tpgDependencies.TabIndex = 4;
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
            this.spcDependencies.Panel1MinSize = 180;
            // 
            // spcDependencies.Panel2
            // 
            this.spcDependencies.Panel2.Controls.Add(this.prgDependencyProperties);
            this.spcDependencies.Panel2MinSize = 200;
            this.spcDependencies.Size = new System.Drawing.Size(1242, 102);
            this.spcDependencies.SplitterDistance = 500;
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
            this.tvwDependencies.Size = new System.Drawing.Size(500, 102);
            this.tvwDependencies.TabIndex = 0;
            // 
            // prgDependencyProperties
            // 
            this.prgDependencyProperties.Dock = System.Windows.Forms.DockStyle.Fill;
            this.prgDependencyProperties.HelpVisible = false;
            this.prgDependencyProperties.Location = new System.Drawing.Point(0, 0);
            this.prgDependencyProperties.Name = "prgDependencyProperties";
            this.prgDependencyProperties.PropertySort = System.Windows.Forms.PropertySort.Categorized;
            this.prgDependencyProperties.Size = new System.Drawing.Size(736, 102);
            this.prgDependencyProperties.TabIndex = 0;
            this.prgDependencyProperties.ToolbarVisible = false;
            // 
            // stsEditor
            // 
            this.stsEditor.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.stlStatus,
            this.stlLine,
            this.stlColumn,
            this.stlInsertMode,
            this.stlEncoding,
            this.stlErrors,
            this.stlWarnings,
            this.stlModified,
            this.stpEditorProgress});
            this.stsEditor.Location = new System.Drawing.Point(0, 698);
            this.stsEditor.Name = "stsEditor";
            this.stsEditor.Size = new System.Drawing.Size(1064, 22);
            this.stsEditor.TabIndex = 4;
            // 
            // stlStatus
            // 
            this.stlStatus.Name = "stlStatus";
            this.stlStatus.Size = new System.Drawing.Size(490, 17);
            this.stlStatus.Spring = true;
            this.stlStatus.Text = "Ready";
            this.stlStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // stlLine
            // 
            this.stlLine.Name = "stlLine";
            this.stlLine.Size = new System.Drawing.Size(32, 17);
            this.stlLine.Text = "Ln: 1";
            // 
            // stlColumn
            // 
            this.stlColumn.Name = "stlColumn";
            this.stlColumn.Size = new System.Drawing.Size(37, 17);
            this.stlColumn.Text = "Col: 1";
            // 
            // stlInsertMode
            // 
            this.stlInsertMode.Name = "stlInsertMode";
            this.stlInsertMode.Size = new System.Drawing.Size(25, 17);
            this.stlInsertMode.Text = "INS";
            // 
            // stlEncoding
            // 
            this.stlEncoding.Name = "stlEncoding";
            this.stlEncoding.Size = new System.Drawing.Size(125, 17);
            this.stlEncoding.Text = "Encoding: Unspecified";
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
            // stpEditorProgress
            // 
            this.stpEditorProgress.Name = "stpEditorProgress";
            this.stpEditorProgress.Size = new System.Drawing.Size(150, 16);
            // 
            // ttpEditor
            // 
            this.ttpEditor.AutoPopDelay = 5000;
            this.ttpEditor.InitialDelay = 500;
            this.ttpEditor.ReshowDelay = 100;
            this.ttpEditor.ShowAlways = true;
            // 
            // erpEditor
            // 
            this.erpEditor.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.erpEditor.ContainerControl = this;
            // 
            // OdysseyScriptEditorForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1064, 720);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.tlsEditor);
            this.Controls.Add(this.grpConfiguration);
            this.Controls.Add(this.spcMain);
            this.Controls.Add(this.stsEditor);
            this.MinimumSize = new System.Drawing.Size(1080, 660);
            this.Name = "OdysseyScriptEditorForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Odyssey Desktop - Script Editor";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.tlsEditor.ResumeLayout(false);
            this.tlsEditor.PerformLayout();
            this.grpConfiguration.ResumeLayout(false);
            this.grpConfiguration.PerformLayout();
            this.spcMain.Panel1.ResumeLayout(false);
            this.spcMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcMain)).EndInit();
            this.spcMain.ResumeLayout(false);
            this.spcExplorer.Panel1.ResumeLayout(false);
            this.spcExplorer.Panel1.PerformLayout();
            this.spcExplorer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcExplorer)).EndInit();
            this.spcExplorer.ResumeLayout(false);
            this.cmsScripts.ResumeLayout(false);
            this.tlsScriptExplorer.ResumeLayout(false);
            this.tlsScriptExplorer.PerformLayout();
            this.pnlScriptFilter.ResumeLayout(false);
            this.pnlScriptFilter.PerformLayout();
            this.spcWorkspace.Panel1.ResumeLayout(false);
            this.spcWorkspace.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcWorkspace)).EndInit();
            this.spcWorkspace.ResumeLayout(false);
            this.tabDocuments.ResumeLayout(false);
            this.cmsDocuments.ResumeLayout(false);
            this.tpgScriptDocument.ResumeLayout(false);
            this.tabScriptViews.ResumeLayout(false);
            this.tpgSourceCode.ResumeLayout(false);
            this.pnlSourceEditor.ResumeLayout(false);
            this.cmsSourceEditor.ResumeLayout(false);
            this.pnlSourceNavigation.ResumeLayout(false);
            this.pnlSourceNavigation.PerformLayout();
            this.tpgBytecode.ResumeLayout(false);
            this.tpgBytecode.PerformLayout();
            this.tlsBytecode.ResumeLayout(false);
            this.tlsBytecode.PerformLayout();
            this.tpgScriptProperties.ResumeLayout(false);
            this.tabReference.ResumeLayout(false);
            this.tpgFunctions.ResumeLayout(false);
            this.spcFunctions.Panel1.ResumeLayout(false);
            this.spcFunctions.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcFunctions)).EndInit();
            this.spcFunctions.ResumeLayout(false);
            this.pnlFunctionSearch.ResumeLayout(false);
            this.pnlFunctionSearch.PerformLayout();
            this.pnlFunctionActions.ResumeLayout(false);
            this.tpgConstants.ResumeLayout(false);
            this.pnlConstantActions.ResumeLayout(false);
            this.pnlConstantSearch.ResumeLayout(false);
            this.pnlConstantSearch.PerformLayout();
            this.tpgSymbols.ResumeLayout(false);
            this.tpgSymbols.PerformLayout();
            this.tlsSymbols.ResumeLayout(false);
            this.tlsSymbols.PerformLayout();
            this.tpgIncludes.ResumeLayout(false);
            this.tpgIncludes.PerformLayout();
            this.tlsIncludes.ResumeLayout(false);
            this.tlsIncludes.PerformLayout();
            this.tabDiagnostics.ResumeLayout(false);
            this.tpgOutput.ResumeLayout(false);
            this.pnlOutputOptions.ResumeLayout(false);
            this.pnlOutputOptions.PerformLayout();
            this.tpgErrorList.ResumeLayout(false);
            this.tpgErrorList.PerformLayout();
            this.cmsErrors.ResumeLayout(false);
            this.tlsErrors.ResumeLayout(false);
            this.tlsErrors.PerformLayout();
            this.tpgSearchResults.ResumeLayout(false);
            this.tpgBuildHistory.ResumeLayout(false);
            this.tpgDependencies.ResumeLayout(false);
            this.spcDependencies.Panel1.ResumeLayout(false);
            this.spcDependencies.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcDependencies)).EndInit();
            this.spcDependencies.ResumeLayout(false);
            this.stsEditor.ResumeLayout(false);
            this.stsEditor.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.erpEditor)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;

        private System.Windows.Forms.ToolStrip tlsEditor;
        private System.Windows.Forms.ToolStripButton tsbNew;
        private System.Windows.Forms.ToolStripButton tsbOpen;
        private System.Windows.Forms.ToolStripButton tsbSave;
        private System.Windows.Forms.ToolStripButton tsbSaveAs;
        private System.Windows.Forms.ToolStripButton tsbSaveAll;
        private System.Windows.Forms.ToolStripSeparator tlsSeparator1;
        private System.Windows.Forms.ToolStripButton tsbUndo;
        private System.Windows.Forms.ToolStripButton tsbRedo;
        private System.Windows.Forms.ToolStripSeparator tlsSeparator2;
        private System.Windows.Forms.ToolStripButton tsbFind;
        private System.Windows.Forms.ToolStripButton tsbReplace;
        private System.Windows.Forms.ToolStripButton tsbGoToLine;
        private System.Windows.Forms.ToolStripButton tsbFormat;
        private System.Windows.Forms.ToolStripSeparator tlsSeparator3;
        private System.Windows.Forms.ToolStripButton tsbCompile;
        private System.Windows.Forms.ToolStripButton tsbCompileAll;
        private System.Windows.Forms.ToolStripButton tsbCancelCompilation;
        private System.Windows.Forms.ToolStripButton tsbValidate;
        private System.Windows.Forms.ToolStripSeparator tlsSeparator4;
        private System.Windows.Forms.ToolStripButton tsbDisassemble;
        private System.Windows.Forms.ToolStripButton tsbSettings;

        private System.Windows.Forms.GroupBox grpConfiguration;
        private System.Windows.Forms.Label lblTargetGame;
        private System.Windows.Forms.ComboBox cboTargetGame;
        private System.Windows.Forms.Label lblConfiguration;
        private System.Windows.Forms.ComboBox cboConfiguration;
        private System.Windows.Forms.CheckBox chkOptimise;
        private System.Windows.Forms.CheckBox chkWarningsAsErrors;
        private System.Windows.Forms.CheckBox chkDebugInformation;

        private System.Windows.Forms.SplitContainer spcMain;
        private System.Windows.Forms.SplitContainer spcExplorer;
        private System.Windows.Forms.SplitContainer spcWorkspace;

        private System.Windows.Forms.Label lblScriptExplorer;
        private System.Windows.Forms.Panel pnlScriptFilter;
        private System.Windows.Forms.TextBox txtScriptFilter;
        private System.Windows.Forms.Button btnClearScriptFilter;

        private System.Windows.Forms.ToolStrip tlsScriptExplorer;
        private System.Windows.Forms.ToolStripButton tsbRefreshScripts;
        private System.Windows.Forms.ToolStripButton tsbExpandScripts;
        private System.Windows.Forms.ToolStripButton tsbCollapseScripts;

        private System.Windows.Forms.TreeView tvwScripts;
        private System.Windows.Forms.TreeNode trnProjectScripts;
        private System.Windows.Forms.TreeNode trnSourceScripts;
        private System.Windows.Forms.TreeNode trnCompiledScripts;
        private System.Windows.Forms.TreeNode trnIncludeScripts;
        private System.Windows.Forms.TreeNode trnGameScripts;
        private System.Windows.Forms.TreeNode trnExternalScripts;

        private System.Windows.Forms.TabControl tabDocuments;
        private System.Windows.Forms.TabPage tpgScriptDocument;

        private System.Windows.Forms.TabControl tabScriptViews;
        private System.Windows.Forms.TabPage tpgSourceCode;
        private System.Windows.Forms.TabPage tpgBytecode;
        private System.Windows.Forms.TabPage tpgScriptProperties;

        private System.Windows.Forms.Panel pnlSourceNavigation;
        private System.Windows.Forms.Label lblScriptSymbol;
        private System.Windows.Forms.ComboBox cboScriptSymbol;
        private System.Windows.Forms.CheckBox chkWordWrap;
        private System.Windows.Forms.CheckBox chkLineNumbers;

        private System.Windows.Forms.Panel pnlSourceEditor;
        private System.Windows.Forms.Panel pnlLineNumbers;
        private System.Windows.Forms.RichTextBox rtbSourceCode;

        private System.Windows.Forms.RichTextBox rtbBytecode;
        private System.Windows.Forms.ToolStrip tlsBytecode;
        private System.Windows.Forms.ToolStripButton tsbRefreshBytecode;
        private System.Windows.Forms.ToolStripButton tsbCopyBytecode;
        private System.Windows.Forms.ToolStripButton tsbExportBytecode;

        private System.Windows.Forms.PropertyGrid prgScriptProperties;

        private System.Windows.Forms.Label lblReference;
        private System.Windows.Forms.TabControl tabReference;
        private System.Windows.Forms.TabPage tpgFunctions;
        private System.Windows.Forms.TabPage tpgConstants;
        private System.Windows.Forms.TabPage tpgSymbols;
        private System.Windows.Forms.TabPage tpgIncludes;

        private System.Windows.Forms.SplitContainer spcFunctions;
        private System.Windows.Forms.Panel pnlFunctionSearch;
        private System.Windows.Forms.TextBox txtFunctionSearch;
        private System.Windows.Forms.ComboBox cboFunctionCategory;
        private System.Windows.Forms.ListView lvwFunctions;
        private System.Windows.Forms.ColumnHeader colFunctionName;
        private System.Windows.Forms.ColumnHeader colFunctionReturnType;

        private System.Windows.Forms.RichTextBox rtbFunctionInformation;
        private System.Windows.Forms.Panel pnlFunctionActions;
        private System.Windows.Forms.Button btnInsertFunction;
        private System.Windows.Forms.Button btnCopySignature;

        private System.Windows.Forms.Panel pnlConstantSearch;
        private System.Windows.Forms.TextBox txtConstantSearch;
        private System.Windows.Forms.ListView lvwConstants;
        private System.Windows.Forms.ColumnHeader colConstantName;
        private System.Windows.Forms.ColumnHeader colConstantType;
        private System.Windows.Forms.ColumnHeader colConstantValue;

        private System.Windows.Forms.Panel pnlConstantActions;
        private System.Windows.Forms.Button btnInsertConstant;
        private System.Windows.Forms.Button btnCopyConstant;

        private System.Windows.Forms.TreeView tvwSymbols;
        private System.Windows.Forms.TreeNode trnFunctions;
        private System.Windows.Forms.TreeNode trnVariables;
        private System.Windows.Forms.TreeNode trnStructures;
        private System.Windows.Forms.TreeNode trnConstants;
        private System.Windows.Forms.TreeNode trnIncludes;

        private System.Windows.Forms.ToolStrip tlsSymbols;
        private System.Windows.Forms.ToolStripButton tsbRefreshSymbols;
        private System.Windows.Forms.ToolStripButton tsbGoToSymbol;

        private System.Windows.Forms.ListView lvwIncludes;
        private System.Windows.Forms.ColumnHeader colIncludeName;
        private System.Windows.Forms.ColumnHeader colIncludeStatus;
        private System.Windows.Forms.ColumnHeader colIncludePath;

        private System.Windows.Forms.ToolStrip tlsIncludes;
        private System.Windows.Forms.ToolStripButton tsbAddInclude;
        private System.Windows.Forms.ToolStripButton tsbOpenInclude;
        private System.Windows.Forms.ToolStripButton tsbResolveIncludes;

        private System.Windows.Forms.TabControl tabDiagnostics;
        private System.Windows.Forms.TabPage tpgOutput;
        private System.Windows.Forms.TabPage tpgErrorList;
        private System.Windows.Forms.TabPage tpgSearchResults;
        private System.Windows.Forms.TabPage tpgBuildHistory;
        private System.Windows.Forms.TabPage tpgDependencies;

        private System.Windows.Forms.Panel pnlOutputOptions;
        private System.Windows.Forms.Label lblOutputSource;
        private System.Windows.Forms.ComboBox cboOutputSource;
        private System.Windows.Forms.Button btnClearOutput;
        private System.Windows.Forms.Button btnSaveOutput;
        private System.Windows.Forms.RichTextBox rtbOutput;

        private System.Windows.Forms.ToolStrip tlsErrors;
        private System.Windows.Forms.ToolStripButton tsbShowErrors;
        private System.Windows.Forms.ToolStripButton tsbShowWarnings;
        private System.Windows.Forms.ToolStripButton tsbShowMessages;
        private System.Windows.Forms.ToolStripButton tsbClearErrors;

        private System.Windows.Forms.ListView lvwErrors;
        private System.Windows.Forms.ColumnHeader colErrorSeverity;
        private System.Windows.Forms.ColumnHeader colErrorCode;
        private System.Windows.Forms.ColumnHeader colErrorDescription;
        private System.Windows.Forms.ColumnHeader colErrorScript;
        private System.Windows.Forms.ColumnHeader colErrorLine;
        private System.Windows.Forms.ColumnHeader colErrorColumn;

        private System.Windows.Forms.ListView lvwSearchResults;
        private System.Windows.Forms.ColumnHeader colSearchScript;
        private System.Windows.Forms.ColumnHeader colSearchLine;
        private System.Windows.Forms.ColumnHeader colSearchColumn;
        private System.Windows.Forms.ColumnHeader colSearchText;

        private System.Windows.Forms.ListView lvwBuildHistory;
        private System.Windows.Forms.ColumnHeader colBuildTime;
        private System.Windows.Forms.ColumnHeader colBuildScript;
        private System.Windows.Forms.ColumnHeader colBuildGame;
        private System.Windows.Forms.ColumnHeader colBuildConfiguration;
        private System.Windows.Forms.ColumnHeader colBuildResult;
        private System.Windows.Forms.ColumnHeader colBuildDuration;
        private System.Windows.Forms.ColumnHeader colBuildOutput;

        private System.Windows.Forms.SplitContainer spcDependencies;
        private System.Windows.Forms.TreeView tvwDependencies;
        private System.Windows.Forms.PropertyGrid prgDependencyProperties;

        private System.Windows.Forms.ContextMenuStrip cmsSourceEditor;
        private System.Windows.Forms.ToolStripMenuItem mnuSourceUndo;
        private System.Windows.Forms.ToolStripMenuItem mnuSourceRedo;
        private System.Windows.Forms.ToolStripSeparator mnuSourceSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuSourceCut;
        private System.Windows.Forms.ToolStripMenuItem mnuSourceCopy;
        private System.Windows.Forms.ToolStripMenuItem mnuSourcePaste;
        private System.Windows.Forms.ToolStripMenuItem mnuSourceSelectAll;
        private System.Windows.Forms.ToolStripSeparator mnuSourceSeparator2;
        private System.Windows.Forms.ToolStripMenuItem mnuSourceComment;
        private System.Windows.Forms.ToolStripMenuItem mnuSourceUncomment;
        private System.Windows.Forms.ToolStripMenuItem mnuSourceFormat;
        private System.Windows.Forms.ToolStripSeparator mnuSourceSeparator3;
        private System.Windows.Forms.ToolStripMenuItem mnuSourceGoToDefinition;
        private System.Windows.Forms.ToolStripMenuItem mnuSourceFindReferences;
        private System.Windows.Forms.ToolStripMenuItem mnuSourceFunctionHelp;
        private System.Windows.Forms.ToolStripSeparator mnuSourceSeparator4;
        private System.Windows.Forms.ToolStripMenuItem mnuSourceCompile;

        private System.Windows.Forms.ContextMenuStrip cmsScripts;
        private System.Windows.Forms.ToolStripMenuItem mnuScriptNew;
        private System.Windows.Forms.ToolStripMenuItem mnuScriptOpen;
        private System.Windows.Forms.ToolStripMenuItem mnuScriptOpenReadOnly;
        private System.Windows.Forms.ToolStripSeparator mnuScriptSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuScriptCompile;
        private System.Windows.Forms.ToolStripMenuItem mnuScriptDisassemble;
        private System.Windows.Forms.ToolStripMenuItem mnuScriptValidate;
        private System.Windows.Forms.ToolStripSeparator mnuScriptSeparator2;
        private System.Windows.Forms.ToolStripMenuItem mnuScriptRename;
        private System.Windows.Forms.ToolStripMenuItem mnuScriptRemove;
        private System.Windows.Forms.ToolStripSeparator mnuScriptSeparator3;
        private System.Windows.Forms.ToolStripMenuItem mnuScriptOpenLocation;
        private System.Windows.Forms.ToolStripMenuItem mnuScriptCopyPath;
        private System.Windows.Forms.ToolStripMenuItem mnuScriptProperties;

        private System.Windows.Forms.ContextMenuStrip cmsDocuments;
        private System.Windows.Forms.ToolStripMenuItem mnuDocumentSave;
        private System.Windows.Forms.ToolStripMenuItem mnuDocumentSaveAs;
        private System.Windows.Forms.ToolStripSeparator mnuDocumentSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuDocumentClose;
        private System.Windows.Forms.ToolStripMenuItem mnuDocumentCloseOthers;
        private System.Windows.Forms.ToolStripMenuItem mnuDocumentCloseAll;
        private System.Windows.Forms.ToolStripSeparator mnuDocumentSeparator2;
        private System.Windows.Forms.ToolStripMenuItem mnuDocumentCopyPath;

        private System.Windows.Forms.ContextMenuStrip cmsErrors;
        private System.Windows.Forms.ToolStripMenuItem mnuErrorGoToSource;
        private System.Windows.Forms.ToolStripMenuItem mnuErrorCopy;
        private System.Windows.Forms.ToolStripMenuItem mnuErrorCopyAll;
        private System.Windows.Forms.ToolStripSeparator mnuErrorSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuErrorClear;

        private System.Windows.Forms.StatusStrip stsEditor;
        private System.Windows.Forms.ToolStripStatusLabel stlStatus;
        private System.Windows.Forms.ToolStripStatusLabel stlLine;
        private System.Windows.Forms.ToolStripStatusLabel stlColumn;
        private System.Windows.Forms.ToolStripStatusLabel stlInsertMode;
        private System.Windows.Forms.ToolStripStatusLabel stlEncoding;
        private System.Windows.Forms.ToolStripStatusLabel stlErrors;
        private System.Windows.Forms.ToolStripStatusLabel stlWarnings;
        private System.Windows.Forms.ToolStripStatusLabel stlModified;
        private System.Windows.Forms.ToolStripProgressBar stpEditorProgress;

        private System.Windows.Forms.OpenFileDialog ofdScript;
        private System.Windows.Forms.SaveFileDialog sfdScript;
        private System.Windows.Forms.SaveFileDialog sfdBytecode;
        private System.Windows.Forms.SaveFileDialog sfdOutput;
        private System.Windows.Forms.FolderBrowserDialog fbdIncludeDirectory;
        private System.Windows.Forms.FontDialog fntEditor;

        private System.Windows.Forms.ToolTip ttpEditor;
        private System.Windows.Forms.ErrorProvider erpEditor;
        private System.ComponentModel.BackgroundWorker bgwCompiler;
        private System.ComponentModel.BackgroundWorker bgwScriptAnalysis;
    }
}