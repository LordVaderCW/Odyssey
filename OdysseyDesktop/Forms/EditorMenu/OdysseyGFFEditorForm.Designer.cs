namespace OdysseyDesktop.Forms.EditorMenu
{
    partial class OdysseyGFFEditorForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">
        /// true if managed resources should be disposed; otherwise, false.
        /// </param>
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OdysseyGFFEditorForm));
            this.ofdResource = new System.Windows.Forms.OpenFileDialog();
            this.sfdResource = new System.Windows.Forms.SaveFileDialog();
            this.ofdImport = new System.Windows.Forms.OpenFileDialog();
            this.sfdExport = new System.Windows.Forms.SaveFileDialog();
            this.ofdCompare = new System.Windows.Forms.OpenFileDialog();
            this.ofdBinary = new System.Windows.Forms.OpenFileDialog();
            this.sfdBinary = new System.Windows.Forms.SaveFileDialog();
            this.sfdOutput = new System.Windows.Forms.SaveFileDialog();
            this.bgwEditor = new System.ComponentModel.BackgroundWorker();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.mnuEditor = new System.Windows.Forms.MenuStrip();
            this.mnuFile = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFileNew = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFileOpen = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFileSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuFileSave = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFileSaveAs = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFileReload = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFileSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuFileClose = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEdit = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEditUndo = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEditRedo = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEditSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuEditCut = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEditCopy = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEditPaste = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEditDelete = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuStructure = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuStructureAdd = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuStructureAddList = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuStructureAddListEntry = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuStructureDuplicate = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuStructureDelete = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuStructureSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuStructureMoveUp = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuStructureMoveDown = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuStructureSetID = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuStructureProperties = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFields = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFieldsAdd = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFieldsRename = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFieldsChangeType = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFieldsDuplicate = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFieldsDelete = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFieldsSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuFieldsMoveUp = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFieldsMoveDown = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFieldsSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuFieldsEditValue = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFieldsResetValue = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFieldsProperties = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSearch = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSearchFind = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSearchFindNext = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSearchFindPrevious = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSearchReplace = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSearchSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuSearchGoToField = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSearchGoToStructure = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTools = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuToolsValidate = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuToolsCompare = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuToolsSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuToolsImport = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuToolsExport = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuToolsSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuToolsStatistics = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuView = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuViewHierarchy = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuViewInspector = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuViewDiagnostics = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuViewSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuViewFieldTypes = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuViewFieldIndices = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuViewHighlightChanges = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuViewSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuViewResetLayout = new System.Windows.Forms.ToolStripMenuItem();
            this.tlsEditor = new System.Windows.Forms.ToolStrip();
            this.tsbNew = new System.Windows.Forms.ToolStripButton();
            this.tsbOpen = new System.Windows.Forms.ToolStripButton();
            this.tsbSave = new System.Windows.Forms.ToolStripButton();
            this.tsbSaveAs = new System.Windows.Forms.ToolStripButton();
            this.tlsSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbUndo = new System.Windows.Forms.ToolStripButton();
            this.tsbRedo = new System.Windows.Forms.ToolStripButton();
            this.tlsSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbAddField = new System.Windows.Forms.ToolStripButton();
            this.tsbAddStructure = new System.Windows.Forms.ToolStripButton();
            this.tsbAddList = new System.Windows.Forms.ToolStripButton();
            this.tsbAddListEntry = new System.Windows.Forms.ToolStripButton();
            this.tsbDelete = new System.Windows.Forms.ToolStripButton();
            this.tlsSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbFind = new System.Windows.Forms.ToolStripButton();
            this.tsbValidate = new System.Windows.Forms.ToolStripButton();
            this.tsbImport = new System.Windows.Forms.ToolStripButton();
            this.tsbExport = new System.Windows.Forms.ToolStripButton();
            this.grpResourceInformation = new System.Windows.Forms.GroupBox();
            this.lblResourceName = new System.Windows.Forms.Label();
            this.txtResourceName = new System.Windows.Forms.TextBox();
            this.lblFileType = new System.Windows.Forms.Label();
            this.cboFileType = new System.Windows.Forms.ComboBox();
            this.lblFileVersion = new System.Windows.Forms.Label();
            this.cboFileVersion = new System.Windows.Forms.ComboBox();
            this.lblTargetGame = new System.Windows.Forms.Label();
            this.cboTargetGame = new System.Windows.Forms.ComboBox();
            this.spcMain = new System.Windows.Forms.SplitContainer();
            this.spcHierarchy = new System.Windows.Forms.SplitContainer();
            this.tvwHierarchy = new System.Windows.Forms.TreeView();
            this.cmsHierarchy = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuNodeAddField = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNodeAddStructure = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNodeAddList = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNodeAddListEntry = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNodeSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuNodeDuplicate = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNodeDelete = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNodeSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuNodeCut = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNodeCopy = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNodePaste = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNodeSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuNodeExpand = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNodeCollapse = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNodeCopyPath = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNodeProperties = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlHierarchyFilter = new System.Windows.Forms.Panel();
            this.lblHierarchyFilter = new System.Windows.Forms.Label();
            this.txtHierarchyFilter = new System.Windows.Forms.TextBox();
            this.btnClearHierarchyFilter = new System.Windows.Forms.Button();
            this.tlsHierarchy = new System.Windows.Forms.ToolStrip();
            this.tsbExpandAll = new System.Windows.Forms.ToolStripButton();
            this.tsbCollapseAll = new System.Windows.Forms.ToolStripButton();
            this.tsbRefreshHierarchy = new System.Windows.Forms.ToolStripButton();
            this.lblHierarchy = new System.Windows.Forms.Label();
            this.spcWorkspace = new System.Windows.Forms.SplitContainer();
            this.lvwStructureFields = new System.Windows.Forms.ListView();
            this.colFieldLabel = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colFieldType = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colFieldValue = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colFieldIndex = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colFieldStatus = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cmsFields = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuFieldAdd = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFieldEdit = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFieldRename = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFieldChangeType = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFieldSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuFieldDuplicate = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFieldDelete = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFieldSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuFieldCopyValue = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFieldPasteValue = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFieldRevert = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFieldProperties = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlStructureInformation = new System.Windows.Forms.Panel();
            this.lblStructurePath = new System.Windows.Forms.Label();
            this.txtStructurePath = new System.Windows.Forms.TextBox();
            this.lblStructureID = new System.Windows.Forms.Label();
            this.txtStructureID = new System.Windows.Forms.TextBox();
            this.lblStructureFields = new System.Windows.Forms.Label();
            this.spcInspector = new System.Windows.Forms.SplitContainer();
            this.tabInspector = new System.Windows.Forms.TabControl();
            this.tpgFieldProperties = new System.Windows.Forms.TabPage();
            this.prgFieldProperties = new System.Windows.Forms.PropertyGrid();
            this.tpgStructureProperties = new System.Windows.Forms.TabPage();
            this.prgStructureProperties = new System.Windows.Forms.PropertyGrid();
            this.tpgResourceProperties = new System.Windows.Forms.TabPage();
            this.prgResourceProperties = new System.Windows.Forms.PropertyGrid();
            this.grpFieldValue = new System.Windows.Forms.GroupBox();
            this.lblFieldLabel = new System.Windows.Forms.Label();
            this.txtFieldLabel = new System.Windows.Forms.TextBox();
            this.lblFieldType = new System.Windows.Forms.Label();
            this.cboFieldType = new System.Windows.Forms.ComboBox();
            this.tabValueEditor = new System.Windows.Forms.TabControl();
            this.tpgScalarValue = new System.Windows.Forms.TabPage();
            this.txtFieldValue = new System.Windows.Forms.TextBox();
            this.tpgLocalisedString = new System.Windows.Forms.TabPage();
            this.lvwLocalisedStrings = new System.Windows.Forms.ListView();
            this.colStringID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colStringLanguage = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colStringGender = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colStringText = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tlsLocalisedStrings = new System.Windows.Forms.ToolStrip();
            this.tsbAddString = new System.Windows.Forms.ToolStripButton();
            this.tsbEditString = new System.Windows.Forms.ToolStripButton();
            this.tsbRemoveString = new System.Windows.Forms.ToolStripButton();
            this.pnlLocalisedString = new System.Windows.Forms.Panel();
            this.lblStringReference = new System.Windows.Forms.Label();
            this.txtStringReference = new System.Windows.Forms.TextBox();
            this.tpgBinaryValue = new System.Windows.Forms.TabPage();
            this.rtbBinaryValue = new System.Windows.Forms.RichTextBox();
            this.tlsBinaryValue = new System.Windows.Forms.ToolStrip();
            this.tsbImportBinary = new System.Windows.Forms.ToolStripButton();
            this.tsbExportBinary = new System.Windows.Forms.ToolStripButton();
            this.tsbClearBinary = new System.Windows.Forms.ToolStripButton();
            this.pnlValueActions = new System.Windows.Forms.Panel();
            this.btnApplyValue = new System.Windows.Forms.Button();
            this.btnRevertValue = new System.Windows.Forms.Button();
            this.lblInspector = new System.Windows.Forms.Label();
            this.tabDiagnostics = new System.Windows.Forms.TabControl();
            this.tpgOutput = new System.Windows.Forms.TabPage();
            this.rtbOutput = new System.Windows.Forms.RichTextBox();
            this.tlsOutput = new System.Windows.Forms.ToolStrip();
            this.tsbClearOutput = new System.Windows.Forms.ToolStripButton();
            this.tsbCopyOutput = new System.Windows.Forms.ToolStripButton();
            this.tsbSaveOutput = new System.Windows.Forms.ToolStripButton();
            this.tpgValidation = new System.Windows.Forms.TabPage();
            this.lvwValidation = new System.Windows.Forms.ListView();
            this.colValidationSeverity = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colValidationCode = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colValidationPath = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colValidationField = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colValidationDescription = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tpgFindResults = new System.Windows.Forms.TabPage();
            this.lvwFindResults = new System.Windows.Forms.ListView();
            this.colFindPath = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colFindLabel = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colFindType = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colFindValue = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tpgChangeHistory = new System.Windows.Forms.TabPage();
            this.lvwChangeHistory = new System.Windows.Forms.ListView();
            this.colChangeTime = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colChangeAction = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colChangePath = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colChangeOriginal = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colChangeCurrent = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tpgRawData = new System.Windows.Forms.TabPage();
            this.rtbRawData = new System.Windows.Forms.RichTextBox();
            this.stsEditor = new System.Windows.Forms.StatusStrip();
            this.stlStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlStructureCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlFieldCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlListCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlModified = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlAccessMode = new System.Windows.Forms.ToolStripStatusLabel();
            this.stpEditorProgress = new System.Windows.Forms.ToolStripProgressBar();
            this.ttpEditor = new System.Windows.Forms.ToolTip(this.components);
            this.erpEditor = new System.Windows.Forms.ErrorProvider(this.components);
            this.pnlHeader.SuspendLayout();
            this.mnuEditor.SuspendLayout();
            this.tlsEditor.SuspendLayout();
            this.grpResourceInformation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcMain)).BeginInit();
            this.spcMain.Panel1.SuspendLayout();
            this.spcMain.Panel2.SuspendLayout();
            this.spcMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcHierarchy)).BeginInit();
            this.spcHierarchy.Panel1.SuspendLayout();
            this.spcHierarchy.Panel2.SuspendLayout();
            this.spcHierarchy.SuspendLayout();
            this.cmsHierarchy.SuspendLayout();
            this.pnlHierarchyFilter.SuspendLayout();
            this.tlsHierarchy.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcWorkspace)).BeginInit();
            this.spcWorkspace.Panel1.SuspendLayout();
            this.spcWorkspace.Panel2.SuspendLayout();
            this.spcWorkspace.SuspendLayout();
            this.cmsFields.SuspendLayout();
            this.pnlStructureInformation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcInspector)).BeginInit();
            this.spcInspector.Panel1.SuspendLayout();
            this.spcInspector.Panel2.SuspendLayout();
            this.spcInspector.SuspendLayout();
            this.tabInspector.SuspendLayout();
            this.tpgFieldProperties.SuspendLayout();
            this.tpgStructureProperties.SuspendLayout();
            this.tpgResourceProperties.SuspendLayout();
            this.grpFieldValue.SuspendLayout();
            this.tabValueEditor.SuspendLayout();
            this.tpgScalarValue.SuspendLayout();
            this.tpgLocalisedString.SuspendLayout();
            this.tlsLocalisedStrings.SuspendLayout();
            this.pnlLocalisedString.SuspendLayout();
            this.tpgBinaryValue.SuspendLayout();
            this.tlsBinaryValue.SuspendLayout();
            this.pnlValueActions.SuspendLayout();
            this.tabDiagnostics.SuspendLayout();
            this.tpgOutput.SuspendLayout();
            this.tlsOutput.SuspendLayout();
            this.tpgValidation.SuspendLayout();
            this.tpgFindResults.SuspendLayout();
            this.tpgChangeHistory.SuspendLayout();
            this.tpgRawData.SuspendLayout();
            this.stsEditor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.erpEditor)).BeginInit();
            this.SuspendLayout();
            // 
            // ofdResource
            // 
            this.ofdResource.Filter = resources.GetString("ofdResource.Filter");
            this.ofdResource.RestoreDirectory = true;
            this.ofdResource.Title = "Open GFF Resource";
            // 
            // sfdResource
            // 
            this.sfdResource.DefaultExt = "gff";
            this.sfdResource.Filter = resources.GetString("sfdResource.Filter");
            this.sfdResource.RestoreDirectory = true;
            this.sfdResource.Title = "Save GFF Resource";
            // 
            // ofdImport
            // 
            this.ofdImport.Filter = "Interchange Resources (*.xml;*.json)|*.xml;*.json|XML Documents (*.xml)|*.xml|JSO" +
    "N Documents (*.json)|*.json|All Files (*.*)|*.*";
            this.ofdImport.RestoreDirectory = true;
            this.ofdImport.Title = "Import GFF Resource";
            // 
            // sfdExport
            // 
            this.sfdExport.DefaultExt = "xml";
            this.sfdExport.Filter = "XML Documents (*.xml)|*.xml|JSON Documents (*.json)|*.json|Text Documents (*.txt)" +
    "|*.txt";
            this.sfdExport.RestoreDirectory = true;
            this.sfdExport.Title = "Export GFF Resource";
            // 
            // ofdCompare
            // 
            this.ofdCompare.Filter = "GFF Resources|*.gff;*.are;*.dlg;*.fac;*.git;*.gui;*.ifo;*.jrl;*.pth;*.utc;*.utd;*" +
    ".ute;*.uti;*.utm;*.utp;*.uts;*.utt;*.utw|All Files (*.*)|*.*";
            this.ofdCompare.RestoreDirectory = true;
            this.ofdCompare.Title = "Select Resource for Comparison";
            // 
            // ofdBinary
            // 
            this.ofdBinary.Filter = "Binary Files (*.bin)|*.bin|All Files (*.*)|*.*";
            this.ofdBinary.RestoreDirectory = true;
            this.ofdBinary.Title = "Import Binary Field Data";
            // 
            // sfdBinary
            // 
            this.sfdBinary.DefaultExt = "bin";
            this.sfdBinary.Filter = "Binary Files (*.bin)|*.bin|All Files (*.*)|*.*";
            this.sfdBinary.RestoreDirectory = true;
            this.sfdBinary.Title = "Export Binary Field Data";
            // 
            // sfdOutput
            // 
            this.sfdOutput.DefaultExt = "log";
            this.sfdOutput.FileName = "OdysseyGFFEditor";
            this.sfdOutput.Filter = "Log Files (*.log)|*.log|Text Documents (*.txt)|*.txt";
            this.sfdOutput.RestoreDirectory = true;
            this.sfdOutput.Title = "Save Editor Output";
            // 
            // bgwEditor
            // 
            this.bgwEditor.WorkerReportsProgress = true;
            this.bgwEditor.WorkerSupportsCancellation = true;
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
            this.pnlHeader.Size = new System.Drawing.Size(1084, 65);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(52)))), ((int)(((byte)(75)))));
            this.lblTitle.Location = new System.Drawing.Point(12, 6);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(219, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "GFF Resource Editor";
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblDescription.Location = new System.Drawing.Point(15, 40);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(335, 13);
            this.lblDescription.TabIndex = 1;
            this.lblDescription.Text = "Create, inspect and modify hierarchical Generic File Format resources.";
            // 
            // mnuEditor
            // 
            this.mnuEditor.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.mnuEditor.AutoSize = false;
            this.mnuEditor.Dock = System.Windows.Forms.DockStyle.None;
            this.mnuEditor.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuFile,
            this.mnuEdit,
            this.mnuStructure,
            this.mnuFields,
            this.mnuSearch,
            this.mnuTools,
            this.mnuView});
            this.mnuEditor.Location = new System.Drawing.Point(0, 65);
            this.mnuEditor.Name = "mnuEditor";
            this.mnuEditor.Size = new System.Drawing.Size(1084, 24);
            this.mnuEditor.TabIndex = 1;
            // 
            // mnuFile
            // 
            this.mnuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuFileNew,
            this.mnuFileOpen,
            this.mnuFileSeparator1,
            this.mnuFileSave,
            this.mnuFileSaveAs,
            this.mnuFileReload,
            this.mnuFileSeparator2,
            this.mnuFileClose});
            this.mnuFile.Name = "mnuFile";
            this.mnuFile.Size = new System.Drawing.Size(37, 20);
            this.mnuFile.Text = "&File";
            // 
            // mnuFileNew
            // 
            this.mnuFileNew.Name = "mnuFileNew";
            this.mnuFileNew.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N)));
            this.mnuFileNew.Size = new System.Drawing.Size(206, 22);
            this.mnuFileNew.Text = "&New Resource...";
            // 
            // mnuFileOpen
            // 
            this.mnuFileOpen.Name = "mnuFileOpen";
            this.mnuFileOpen.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O)));
            this.mnuFileOpen.Size = new System.Drawing.Size(206, 22);
            this.mnuFileOpen.Text = "&Open Resource...";
            // 
            // mnuFileSeparator1
            // 
            this.mnuFileSeparator1.Name = "mnuFileSeparator1";
            this.mnuFileSeparator1.Size = new System.Drawing.Size(203, 6);
            // 
            // mnuFileSave
            // 
            this.mnuFileSave.Name = "mnuFileSave";
            this.mnuFileSave.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
            this.mnuFileSave.Size = new System.Drawing.Size(206, 22);
            this.mnuFileSave.Text = "&Save";
            // 
            // mnuFileSaveAs
            // 
            this.mnuFileSaveAs.Name = "mnuFileSaveAs";
            this.mnuFileSaveAs.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
            | System.Windows.Forms.Keys.S)));
            this.mnuFileSaveAs.Size = new System.Drawing.Size(206, 22);
            this.mnuFileSaveAs.Text = "Save &As...";
            // 
            // mnuFileReload
            // 
            this.mnuFileReload.Name = "mnuFileReload";
            this.mnuFileReload.Size = new System.Drawing.Size(206, 22);
            this.mnuFileReload.Text = "Reload Resource";
            // 
            // mnuFileSeparator2
            // 
            this.mnuFileSeparator2.Name = "mnuFileSeparator2";
            this.mnuFileSeparator2.Size = new System.Drawing.Size(203, 6);
            // 
            // mnuFileClose
            // 
            this.mnuFileClose.Name = "mnuFileClose";
            this.mnuFileClose.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.W)));
            this.mnuFileClose.Size = new System.Drawing.Size(206, 22);
            this.mnuFileClose.Text = "&Close Editor";
            // 
            // mnuEdit
            // 
            this.mnuEdit.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuEditUndo,
            this.mnuEditRedo,
            this.mnuEditSeparator1,
            this.mnuEditCut,
            this.mnuEditCopy,
            this.mnuEditPaste,
            this.mnuEditDelete});
            this.mnuEdit.Name = "mnuEdit";
            this.mnuEdit.Size = new System.Drawing.Size(39, 20);
            this.mnuEdit.Text = "&Edit";
            // 
            // mnuEditUndo
            // 
            this.mnuEditUndo.Name = "mnuEditUndo";
            this.mnuEditUndo.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Z)));
            this.mnuEditUndo.Size = new System.Drawing.Size(158, 22);
            this.mnuEditUndo.Text = "&Undo";
            // 
            // mnuEditRedo
            // 
            this.mnuEditRedo.Name = "mnuEditRedo";
            this.mnuEditRedo.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Y)));
            this.mnuEditRedo.Size = new System.Drawing.Size(158, 22);
            this.mnuEditRedo.Text = "&Redo";
            // 
            // mnuEditSeparator1
            // 
            this.mnuEditSeparator1.Name = "mnuEditSeparator1";
            this.mnuEditSeparator1.Size = new System.Drawing.Size(155, 6);
            // 
            // mnuEditCut
            // 
            this.mnuEditCut.Name = "mnuEditCut";
            this.mnuEditCut.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.X)));
            this.mnuEditCut.Size = new System.Drawing.Size(158, 22);
            this.mnuEditCut.Text = "Cu&t";
            // 
            // mnuEditCopy
            // 
            this.mnuEditCopy.Name = "mnuEditCopy";
            this.mnuEditCopy.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.C)));
            this.mnuEditCopy.Size = new System.Drawing.Size(158, 22);
            this.mnuEditCopy.Text = "&Copy";
            // 
            // mnuEditPaste
            // 
            this.mnuEditPaste.Name = "mnuEditPaste";
            this.mnuEditPaste.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.V)));
            this.mnuEditPaste.Size = new System.Drawing.Size(158, 22);
            this.mnuEditPaste.Text = "&Paste";
            // 
            // mnuEditDelete
            // 
            this.mnuEditDelete.Name = "mnuEditDelete";
            this.mnuEditDelete.Size = new System.Drawing.Size(158, 22);
            this.mnuEditDelete.Text = "Delete Selection";
            // 
            // mnuStructure
            // 
            this.mnuStructure.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuStructureAdd,
            this.mnuStructureAddList,
            this.mnuStructureAddListEntry,
            this.mnuStructureDuplicate,
            this.mnuStructureDelete,
            this.mnuStructureSeparator1,
            this.mnuStructureMoveUp,
            this.mnuStructureMoveDown,
            this.mnuStructureSetID,
            this.mnuStructureProperties});
            this.mnuStructure.Name = "mnuStructure";
            this.mnuStructure.Size = new System.Drawing.Size(67, 20);
            this.mnuStructure.Text = "&Structure";
            // 
            // mnuStructureAdd
            // 
            this.mnuStructureAdd.Name = "mnuStructureAdd";
            this.mnuStructureAdd.Size = new System.Drawing.Size(178, 22);
            this.mnuStructureAdd.Text = "Add Structure...";
            // 
            // mnuStructureAddList
            // 
            this.mnuStructureAddList.Name = "mnuStructureAddList";
            this.mnuStructureAddList.Size = new System.Drawing.Size(178, 22);
            this.mnuStructureAddList.Text = "Add List...";
            // 
            // mnuStructureAddListEntry
            // 
            this.mnuStructureAddListEntry.Name = "mnuStructureAddListEntry";
            this.mnuStructureAddListEntry.Size = new System.Drawing.Size(178, 22);
            this.mnuStructureAddListEntry.Text = "Add List Entry...";
            // 
            // mnuStructureDuplicate
            // 
            this.mnuStructureDuplicate.Name = "mnuStructureDuplicate";
            this.mnuStructureDuplicate.Size = new System.Drawing.Size(178, 22);
            this.mnuStructureDuplicate.Text = "Duplicate Structure";
            // 
            // mnuStructureDelete
            // 
            this.mnuStructureDelete.Name = "mnuStructureDelete";
            this.mnuStructureDelete.Size = new System.Drawing.Size(178, 22);
            this.mnuStructureDelete.Text = "Delete Structure";
            // 
            // mnuStructureSeparator1
            // 
            this.mnuStructureSeparator1.Name = "mnuStructureSeparator1";
            this.mnuStructureSeparator1.Size = new System.Drawing.Size(175, 6);
            // 
            // mnuStructureMoveUp
            // 
            this.mnuStructureMoveUp.Name = "mnuStructureMoveUp";
            this.mnuStructureMoveUp.Size = new System.Drawing.Size(178, 22);
            this.mnuStructureMoveUp.Text = "Move Up";
            // 
            // mnuStructureMoveDown
            // 
            this.mnuStructureMoveDown.Name = "mnuStructureMoveDown";
            this.mnuStructureMoveDown.Size = new System.Drawing.Size(178, 22);
            this.mnuStructureMoveDown.Text = "Move Down";
            // 
            // mnuStructureSetID
            // 
            this.mnuStructureSetID.Name = "mnuStructureSetID";
            this.mnuStructureSetID.Size = new System.Drawing.Size(178, 22);
            this.mnuStructureSetID.Text = "Set Structure ID...";
            // 
            // mnuStructureProperties
            // 
            this.mnuStructureProperties.Name = "mnuStructureProperties";
            this.mnuStructureProperties.Size = new System.Drawing.Size(178, 22);
            this.mnuStructureProperties.Text = "Structure Properties";
            // 
            // mnuFields
            // 
            this.mnuFields.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuFieldsAdd,
            this.mnuFieldsRename,
            this.mnuFieldsChangeType,
            this.mnuFieldsDuplicate,
            this.mnuFieldsDelete,
            this.mnuFieldsSeparator1,
            this.mnuFieldsMoveUp,
            this.mnuFieldsMoveDown,
            this.mnuFieldsSeparator2,
            this.mnuFieldsEditValue,
            this.mnuFieldsResetValue,
            this.mnuFieldsProperties});
            this.mnuFields.Name = "mnuFields";
            this.mnuFields.Size = new System.Drawing.Size(49, 20);
            this.mnuFields.Text = "F&ields";
            // 
            // mnuFieldsAdd
            // 
            this.mnuFieldsAdd.Name = "mnuFieldsAdd";
            this.mnuFieldsAdd.Size = new System.Drawing.Size(179, 22);
            this.mnuFieldsAdd.Text = "Add Field...";
            // 
            // mnuFieldsRename
            // 
            this.mnuFieldsRename.Name = "mnuFieldsRename";
            this.mnuFieldsRename.Size = new System.Drawing.Size(179, 22);
            this.mnuFieldsRename.Text = "Rename Field...";
            // 
            // mnuFieldsChangeType
            // 
            this.mnuFieldsChangeType.Name = "mnuFieldsChangeType";
            this.mnuFieldsChangeType.Size = new System.Drawing.Size(179, 22);
            this.mnuFieldsChangeType.Text = "Change Field Type...";
            // 
            // mnuFieldsDuplicate
            // 
            this.mnuFieldsDuplicate.Name = "mnuFieldsDuplicate";
            this.mnuFieldsDuplicate.Size = new System.Drawing.Size(179, 22);
            this.mnuFieldsDuplicate.Text = "Duplicate Field";
            // 
            // mnuFieldsDelete
            // 
            this.mnuFieldsDelete.Name = "mnuFieldsDelete";
            this.mnuFieldsDelete.Size = new System.Drawing.Size(179, 22);
            this.mnuFieldsDelete.Text = "Delete Field";
            // 
            // mnuFieldsSeparator1
            // 
            this.mnuFieldsSeparator1.Name = "mnuFieldsSeparator1";
            this.mnuFieldsSeparator1.Size = new System.Drawing.Size(176, 6);
            // 
            // mnuFieldsMoveUp
            // 
            this.mnuFieldsMoveUp.Name = "mnuFieldsMoveUp";
            this.mnuFieldsMoveUp.Size = new System.Drawing.Size(179, 22);
            this.mnuFieldsMoveUp.Text = "Move Field Up";
            // 
            // mnuFieldsMoveDown
            // 
            this.mnuFieldsMoveDown.Name = "mnuFieldsMoveDown";
            this.mnuFieldsMoveDown.Size = new System.Drawing.Size(179, 22);
            this.mnuFieldsMoveDown.Text = "Move Field Down";
            // 
            // mnuFieldsSeparator2
            // 
            this.mnuFieldsSeparator2.Name = "mnuFieldsSeparator2";
            this.mnuFieldsSeparator2.Size = new System.Drawing.Size(176, 6);
            // 
            // mnuFieldsEditValue
            // 
            this.mnuFieldsEditValue.Name = "mnuFieldsEditValue";
            this.mnuFieldsEditValue.Size = new System.Drawing.Size(179, 22);
            this.mnuFieldsEditValue.Text = "Edit Field Value...";
            // 
            // mnuFieldsResetValue
            // 
            this.mnuFieldsResetValue.Name = "mnuFieldsResetValue";
            this.mnuFieldsResetValue.Size = new System.Drawing.Size(179, 22);
            this.mnuFieldsResetValue.Text = "Reset Field Value";
            // 
            // mnuFieldsProperties
            // 
            this.mnuFieldsProperties.Name = "mnuFieldsProperties";
            this.mnuFieldsProperties.Size = new System.Drawing.Size(179, 22);
            this.mnuFieldsProperties.Text = "Field Properties";
            // 
            // mnuSearch
            // 
            this.mnuSearch.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuSearchFind,
            this.mnuSearchFindNext,
            this.mnuSearchFindPrevious,
            this.mnuSearchReplace,
            this.mnuSearchSeparator1,
            this.mnuSearchGoToField,
            this.mnuSearchGoToStructure});
            this.mnuSearch.Name = "mnuSearch";
            this.mnuSearch.Size = new System.Drawing.Size(54, 20);
            this.mnuSearch.Text = "Sea&rch";
            // 
            // mnuSearchFind
            // 
            this.mnuSearchFind.Name = "mnuSearchFind";
            this.mnuSearchFind.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.F)));
            this.mnuSearchFind.Size = new System.Drawing.Size(196, 22);
            this.mnuSearchFind.Text = "&Find...";
            // 
            // mnuSearchFindNext
            // 
            this.mnuSearchFindNext.Name = "mnuSearchFindNext";
            this.mnuSearchFindNext.ShortcutKeys = System.Windows.Forms.Keys.F3;
            this.mnuSearchFindNext.Size = new System.Drawing.Size(196, 22);
            this.mnuSearchFindNext.Text = "Find Next";
            // 
            // mnuSearchFindPrevious
            // 
            this.mnuSearchFindPrevious.Name = "mnuSearchFindPrevious";
            this.mnuSearchFindPrevious.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.F3)));
            this.mnuSearchFindPrevious.Size = new System.Drawing.Size(196, 22);
            this.mnuSearchFindPrevious.Text = "Find Previous";
            // 
            // mnuSearchReplace
            // 
            this.mnuSearchReplace.Name = "mnuSearchReplace";
            this.mnuSearchReplace.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.H)));
            this.mnuSearchReplace.Size = new System.Drawing.Size(196, 22);
            this.mnuSearchReplace.Text = "&Replace...";
            // 
            // mnuSearchSeparator1
            // 
            this.mnuSearchSeparator1.Name = "mnuSearchSeparator1";
            this.mnuSearchSeparator1.Size = new System.Drawing.Size(193, 6);
            // 
            // mnuSearchGoToField
            // 
            this.mnuSearchGoToField.Name = "mnuSearchGoToField";
            this.mnuSearchGoToField.Size = new System.Drawing.Size(196, 22);
            this.mnuSearchGoToField.Text = "Go to Field...";
            // 
            // mnuSearchGoToStructure
            // 
            this.mnuSearchGoToStructure.Name = "mnuSearchGoToStructure";
            this.mnuSearchGoToStructure.Size = new System.Drawing.Size(196, 22);
            this.mnuSearchGoToStructure.Text = "Go to Structure...";
            // 
            // mnuTools
            // 
            this.mnuTools.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuToolsValidate,
            this.mnuToolsCompare,
            this.mnuToolsSeparator1,
            this.mnuToolsImport,
            this.mnuToolsExport,
            this.mnuToolsSeparator2,
            this.mnuToolsStatistics});
            this.mnuTools.Name = "mnuTools";
            this.mnuTools.Size = new System.Drawing.Size(46, 20);
            this.mnuTools.Text = "&Tools";
            // 
            // mnuToolsValidate
            // 
            this.mnuToolsValidate.Name = "mnuToolsValidate";
            this.mnuToolsValidate.Size = new System.Drawing.Size(188, 22);
            this.mnuToolsValidate.Text = "Validate Resource";
            // 
            // mnuToolsCompare
            // 
            this.mnuToolsCompare.Name = "mnuToolsCompare";
            this.mnuToolsCompare.Size = new System.Drawing.Size(188, 22);
            this.mnuToolsCompare.Text = "Compare Resources...";
            // 
            // mnuToolsSeparator1
            // 
            this.mnuToolsSeparator1.Name = "mnuToolsSeparator1";
            this.mnuToolsSeparator1.Size = new System.Drawing.Size(185, 6);
            // 
            // mnuToolsImport
            // 
            this.mnuToolsImport.Name = "mnuToolsImport";
            this.mnuToolsImport.Size = new System.Drawing.Size(188, 22);
            this.mnuToolsImport.Text = "Import Resource...";
            // 
            // mnuToolsExport
            // 
            this.mnuToolsExport.Name = "mnuToolsExport";
            this.mnuToolsExport.Size = new System.Drawing.Size(188, 22);
            this.mnuToolsExport.Text = "Export Resource...";
            // 
            // mnuToolsSeparator2
            // 
            this.mnuToolsSeparator2.Name = "mnuToolsSeparator2";
            this.mnuToolsSeparator2.Size = new System.Drawing.Size(185, 6);
            // 
            // mnuToolsStatistics
            // 
            this.mnuToolsStatistics.Name = "mnuToolsStatistics";
            this.mnuToolsStatistics.Size = new System.Drawing.Size(188, 22);
            this.mnuToolsStatistics.Text = "Resource Statistics";
            // 
            // mnuView
            // 
            this.mnuView.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuViewHierarchy,
            this.mnuViewInspector,
            this.mnuViewDiagnostics,
            this.mnuViewSeparator1,
            this.mnuViewFieldTypes,
            this.mnuViewFieldIndices,
            this.mnuViewHighlightChanges,
            this.mnuViewSeparator2,
            this.mnuViewResetLayout});
            this.mnuView.Name = "mnuView";
            this.mnuView.Size = new System.Drawing.Size(44, 20);
            this.mnuView.Text = "&View";
            // 
            // mnuViewHierarchy
            // 
            this.mnuViewHierarchy.Checked = true;
            this.mnuViewHierarchy.CheckOnClick = true;
            this.mnuViewHierarchy.CheckState = System.Windows.Forms.CheckState.Checked;
            this.mnuViewHierarchy.Name = "mnuViewHierarchy";
            this.mnuViewHierarchy.Size = new System.Drawing.Size(208, 22);
            this.mnuViewHierarchy.Text = "Resource Hierarchy";
            // 
            // mnuViewInspector
            // 
            this.mnuViewInspector.Checked = true;
            this.mnuViewInspector.CheckOnClick = true;
            this.mnuViewInspector.CheckState = System.Windows.Forms.CheckState.Checked;
            this.mnuViewInspector.Name = "mnuViewInspector";
            this.mnuViewInspector.Size = new System.Drawing.Size(208, 22);
            this.mnuViewInspector.Text = "Field Inspector";
            // 
            // mnuViewDiagnostics
            // 
            this.mnuViewDiagnostics.Checked = true;
            this.mnuViewDiagnostics.CheckOnClick = true;
            this.mnuViewDiagnostics.CheckState = System.Windows.Forms.CheckState.Checked;
            this.mnuViewDiagnostics.Name = "mnuViewDiagnostics";
            this.mnuViewDiagnostics.Size = new System.Drawing.Size(208, 22);
            this.mnuViewDiagnostics.Text = "Diagnostics";
            // 
            // mnuViewSeparator1
            // 
            this.mnuViewSeparator1.Name = "mnuViewSeparator1";
            this.mnuViewSeparator1.Size = new System.Drawing.Size(205, 6);
            // 
            // mnuViewFieldTypes
            // 
            this.mnuViewFieldTypes.Checked = true;
            this.mnuViewFieldTypes.CheckOnClick = true;
            this.mnuViewFieldTypes.CheckState = System.Windows.Forms.CheckState.Checked;
            this.mnuViewFieldTypes.Name = "mnuViewFieldTypes";
            this.mnuViewFieldTypes.Size = new System.Drawing.Size(208, 22);
            this.mnuViewFieldTypes.Text = "Show Field Types";
            // 
            // mnuViewFieldIndices
            // 
            this.mnuViewFieldIndices.Checked = true;
            this.mnuViewFieldIndices.CheckOnClick = true;
            this.mnuViewFieldIndices.CheckState = System.Windows.Forms.CheckState.Checked;
            this.mnuViewFieldIndices.Name = "mnuViewFieldIndices";
            this.mnuViewFieldIndices.Size = new System.Drawing.Size(208, 22);
            this.mnuViewFieldIndices.Text = "Show Field Indices";
            // 
            // mnuViewHighlightChanges
            // 
            this.mnuViewHighlightChanges.Checked = true;
            this.mnuViewHighlightChanges.CheckOnClick = true;
            this.mnuViewHighlightChanges.CheckState = System.Windows.Forms.CheckState.Checked;
            this.mnuViewHighlightChanges.Name = "mnuViewHighlightChanges";
            this.mnuViewHighlightChanges.Size = new System.Drawing.Size(208, 22);
            this.mnuViewHighlightChanges.Text = "Highlight Modified Fields";
            // 
            // mnuViewSeparator2
            // 
            this.mnuViewSeparator2.Name = "mnuViewSeparator2";
            this.mnuViewSeparator2.Size = new System.Drawing.Size(205, 6);
            // 
            // mnuViewResetLayout
            // 
            this.mnuViewResetLayout.Name = "mnuViewResetLayout";
            this.mnuViewResetLayout.Size = new System.Drawing.Size(208, 22);
            this.mnuViewResetLayout.Text = "Reset Layout";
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
            this.tlsSeparator1,
            this.tsbUndo,
            this.tsbRedo,
            this.tlsSeparator2,
            this.tsbAddField,
            this.tsbAddStructure,
            this.tsbAddList,
            this.tsbAddListEntry,
            this.tsbDelete,
            this.tlsSeparator3,
            this.tsbFind,
            this.tsbValidate,
            this.tsbImport,
            this.tsbExport});
            this.tlsEditor.Location = new System.Drawing.Point(0, 89);
            this.tlsEditor.Name = "tlsEditor";
            this.tlsEditor.Size = new System.Drawing.Size(1084, 28);
            this.tlsEditor.TabIndex = 2;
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
            // tsbAddField
            // 
            this.tsbAddField.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbAddField.Name = "tsbAddField";
            this.tsbAddField.Size = new System.Drawing.Size(61, 25);
            this.tsbAddField.Text = "Add Field";
            // 
            // tsbAddStructure
            // 
            this.tsbAddStructure.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbAddStructure.Name = "tsbAddStructure";
            this.tsbAddStructure.Size = new System.Drawing.Size(67, 25);
            this.tsbAddStructure.Text = "Add Struct";
            // 
            // tsbAddList
            // 
            this.tsbAddList.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbAddList.Name = "tsbAddList";
            this.tsbAddList.Size = new System.Drawing.Size(54, 25);
            this.tsbAddList.Text = "Add List";
            // 
            // tsbAddListEntry
            // 
            this.tsbAddListEntry.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbAddListEntry.Name = "tsbAddListEntry";
            this.tsbAddListEntry.Size = new System.Drawing.Size(84, 25);
            this.tsbAddListEntry.Text = "Add List Entry";
            // 
            // tsbDelete
            // 
            this.tsbDelete.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbDelete.Name = "tsbDelete";
            this.tsbDelete.Size = new System.Drawing.Size(44, 25);
            this.tsbDelete.Text = "Delete";
            // 
            // tlsSeparator3
            // 
            this.tlsSeparator3.Name = "tlsSeparator3";
            this.tlsSeparator3.Size = new System.Drawing.Size(6, 28);
            // 
            // tsbFind
            // 
            this.tsbFind.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbFind.Name = "tsbFind";
            this.tsbFind.Size = new System.Drawing.Size(34, 25);
            this.tsbFind.Text = "Find";
            // 
            // tsbValidate
            // 
            this.tsbValidate.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbValidate.Name = "tsbValidate";
            this.tsbValidate.Size = new System.Drawing.Size(52, 25);
            this.tsbValidate.Text = "Validate";
            // 
            // tsbImport
            // 
            this.tsbImport.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbImport.Name = "tsbImport";
            this.tsbImport.Size = new System.Drawing.Size(47, 25);
            this.tsbImport.Text = "Import";
            // 
            // tsbExport
            // 
            this.tsbExport.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbExport.Name = "tsbExport";
            this.tsbExport.Size = new System.Drawing.Size(45, 25);
            this.tsbExport.Text = "Export";
            // 
            // grpResourceInformation
            // 
            this.grpResourceInformation.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpResourceInformation.Controls.Add(this.lblResourceName);
            this.grpResourceInformation.Controls.Add(this.txtResourceName);
            this.grpResourceInformation.Controls.Add(this.lblFileType);
            this.grpResourceInformation.Controls.Add(this.cboFileType);
            this.grpResourceInformation.Controls.Add(this.lblFileVersion);
            this.grpResourceInformation.Controls.Add(this.cboFileVersion);
            this.grpResourceInformation.Controls.Add(this.lblTargetGame);
            this.grpResourceInformation.Controls.Add(this.cboTargetGame);
            this.grpResourceInformation.Location = new System.Drawing.Point(12, 125);
            this.grpResourceInformation.Name = "grpResourceInformation";
            this.grpResourceInformation.Size = new System.Drawing.Size(1060, 62);
            this.grpResourceInformation.TabIndex = 3;
            this.grpResourceInformation.TabStop = false;
            this.grpResourceInformation.Text = "Resource Information";
            // 
            // lblResourceName
            // 
            this.lblResourceName.AutoSize = true;
            this.lblResourceName.Location = new System.Drawing.Point(12, 28);
            this.lblResourceName.Name = "lblResourceName";
            this.lblResourceName.Size = new System.Drawing.Size(56, 13);
            this.lblResourceName.TabIndex = 0;
            this.lblResourceName.Text = "Resource:";
            // 
            // txtResourceName
            // 
            this.txtResourceName.BackColor = System.Drawing.Color.White;
            this.txtResourceName.Location = new System.Drawing.Point(78, 25);
            this.txtResourceName.Name = "txtResourceName";
            this.txtResourceName.ReadOnly = true;
            this.txtResourceName.Size = new System.Drawing.Size(230, 20);
            this.txtResourceName.TabIndex = 0;
            this.ttpEditor.SetToolTip(this.txtResourceName, "The currently loaded GFF resource.");
            // 
            // lblFileType
            // 
            this.lblFileType.AutoSize = true;
            this.lblFileType.Location = new System.Drawing.Point(324, 28);
            this.lblFileType.Name = "lblFileType";
            this.lblFileType.Size = new System.Drawing.Size(53, 13);
            this.lblFileType.TabIndex = 1;
            this.lblFileType.Text = "File Type:";
            // 
            // cboFileType
            // 
            this.cboFileType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFileType.FormattingEnabled = true;
            this.cboFileType.Items.AddRange(new object[] {
            "Automatic Detection",
            "GFF",
            "ARE",
            "DLG",
            "FAC",
            "GIT",
            "GUI",
            "IFO",
            "JRL",
            "PTH",
            "UTC",
            "UTD",
            "UTE",
            "UTI",
            "UTM",
            "UTP",
            "UTS",
            "UTT",
            "UTW"});
            this.cboFileType.Location = new System.Drawing.Point(390, 24);
            this.cboFileType.Name = "cboFileType";
            this.cboFileType.Size = new System.Drawing.Size(160, 21);
            this.cboFileType.TabIndex = 1;
            this.ttpEditor.SetToolTip(this.cboFileType, "The resource file type identifier.");
            // 
            // lblFileVersion
            // 
            this.lblFileVersion.AutoSize = true;
            this.lblFileVersion.Location = new System.Drawing.Point(566, 28);
            this.lblFileVersion.Name = "lblFileVersion";
            this.lblFileVersion.Size = new System.Drawing.Size(45, 13);
            this.lblFileVersion.TabIndex = 2;
            this.lblFileVersion.Text = "Version:";
            // 
            // cboFileVersion
            // 
            this.cboFileVersion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFileVersion.FormattingEnabled = true;
            this.cboFileVersion.Items.AddRange(new object[] {
            "Automatic Detection",
            "V3.2"});
            this.cboFileVersion.Location = new System.Drawing.Point(620, 24);
            this.cboFileVersion.Name = "cboFileVersion";
            this.cboFileVersion.Size = new System.Drawing.Size(160, 21);
            this.cboFileVersion.TabIndex = 2;
            this.ttpEditor.SetToolTip(this.cboFileVersion, "The GFF resource format version.");
            // 
            // lblTargetGame
            // 
            this.lblTargetGame.AutoSize = true;
            this.lblTargetGame.Location = new System.Drawing.Point(796, 28);
            this.lblTargetGame.Name = "lblTargetGame";
            this.lblTargetGame.Size = new System.Drawing.Size(38, 13);
            this.lblTargetGame.TabIndex = 3;
            this.lblTargetGame.Text = "Game:";
            // 
            // cboTargetGame
            // 
            this.cboTargetGame.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboTargetGame.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTargetGame.FormattingEnabled = true;
            this.cboTargetGame.Items.AddRange(new object[] {
            "Automatic / Unspecified",
            "Knights of the Old Republic",
            "Knights of the Old Republic II"});
            this.cboTargetGame.Location = new System.Drawing.Point(844, 24);
            this.cboTargetGame.Name = "cboTargetGame";
            this.cboTargetGame.Size = new System.Drawing.Size(202, 21);
            this.cboTargetGame.TabIndex = 3;
            this.ttpEditor.SetToolTip(this.cboTargetGame, "The target game used for compatibility validation.");
            // 
            // spcMain
            // 
            this.spcMain.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.spcMain.Location = new System.Drawing.Point(12, 197);
            this.spcMain.Name = "spcMain";
            this.spcMain.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // spcMain.Panel1
            // 
            this.spcMain.Panel1.Controls.Add(this.spcHierarchy);
            this.spcMain.Panel1MinSize = 300;
            // 
            // spcMain.Panel2
            // 
            this.spcMain.Panel2.Controls.Add(this.tabDiagnostics);
            this.spcMain.Panel2MinSize = 70;
            this.spcMain.Size = new System.Drawing.Size(1060, 491);
            this.spcMain.SplitterDistance = 365;
            this.spcMain.SplitterWidth = 6;
            this.spcMain.TabIndex = 4;
            // 
            // spcHierarchy
            // 
            this.spcHierarchy.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spcHierarchy.Location = new System.Drawing.Point(0, 0);
            this.spcHierarchy.Name = "spcHierarchy";
            // 
            // spcHierarchy.Panel1
            // 
            this.spcHierarchy.Panel1.Controls.Add(this.tvwHierarchy);
            this.spcHierarchy.Panel1.Controls.Add(this.pnlHierarchyFilter);
            this.spcHierarchy.Panel1.Controls.Add(this.tlsHierarchy);
            this.spcHierarchy.Panel1.Controls.Add(this.lblHierarchy);
            this.spcHierarchy.Panel1MinSize = 180;
            // 
            // spcHierarchy.Panel2
            // 
            this.spcHierarchy.Panel2.Controls.Add(this.spcWorkspace);
            this.spcHierarchy.Panel2MinSize = 650;
            this.spcHierarchy.Size = new System.Drawing.Size(1060, 365);
            this.spcHierarchy.SplitterDistance = 244;
            this.spcHierarchy.SplitterWidth = 6;
            this.spcHierarchy.TabIndex = 0;
            // 
            // tvwHierarchy
            // 
            this.tvwHierarchy.AllowDrop = true;
            this.tvwHierarchy.ContextMenuStrip = this.cmsHierarchy;
            this.tvwHierarchy.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tvwHierarchy.HideSelection = false;
            this.tvwHierarchy.Location = new System.Drawing.Point(0, 79);
            this.tvwHierarchy.Name = "tvwHierarchy";
            this.tvwHierarchy.ShowNodeToolTips = true;
            this.tvwHierarchy.Size = new System.Drawing.Size(244, 286);
            this.tvwHierarchy.TabIndex = 2;
            // 
            // cmsHierarchy
            // 
            this.cmsHierarchy.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuNodeAddField,
            this.mnuNodeAddStructure,
            this.mnuNodeAddList,
            this.mnuNodeAddListEntry,
            this.mnuNodeSeparator1,
            this.mnuNodeDuplicate,
            this.mnuNodeDelete,
            this.mnuNodeSeparator2,
            this.mnuNodeCut,
            this.mnuNodeCopy,
            this.mnuNodePaste,
            this.mnuNodeSeparator3,
            this.mnuNodeExpand,
            this.mnuNodeCollapse,
            this.mnuNodeCopyPath,
            this.mnuNodeProperties});
            this.cmsHierarchy.Name = "cmsHierarchy";
            this.cmsHierarchy.Size = new System.Drawing.Size(162, 308);
            // 
            // mnuNodeAddField
            // 
            this.mnuNodeAddField.Name = "mnuNodeAddField";
            this.mnuNodeAddField.Size = new System.Drawing.Size(161, 22);
            this.mnuNodeAddField.Text = "Add Field...";
            // 
            // mnuNodeAddStructure
            // 
            this.mnuNodeAddStructure.Name = "mnuNodeAddStructure";
            this.mnuNodeAddStructure.Size = new System.Drawing.Size(161, 22);
            this.mnuNodeAddStructure.Text = "Add Structure...";
            // 
            // mnuNodeAddList
            // 
            this.mnuNodeAddList.Name = "mnuNodeAddList";
            this.mnuNodeAddList.Size = new System.Drawing.Size(161, 22);
            this.mnuNodeAddList.Text = "Add List...";
            // 
            // mnuNodeAddListEntry
            // 
            this.mnuNodeAddListEntry.Name = "mnuNodeAddListEntry";
            this.mnuNodeAddListEntry.Size = new System.Drawing.Size(161, 22);
            this.mnuNodeAddListEntry.Text = "Add List Entry...";
            // 
            // mnuNodeSeparator1
            // 
            this.mnuNodeSeparator1.Name = "mnuNodeSeparator1";
            this.mnuNodeSeparator1.Size = new System.Drawing.Size(158, 6);
            // 
            // mnuNodeDuplicate
            // 
            this.mnuNodeDuplicate.Name = "mnuNodeDuplicate";
            this.mnuNodeDuplicate.Size = new System.Drawing.Size(161, 22);
            this.mnuNodeDuplicate.Text = "Duplicate";
            // 
            // mnuNodeDelete
            // 
            this.mnuNodeDelete.Name = "mnuNodeDelete";
            this.mnuNodeDelete.Size = new System.Drawing.Size(161, 22);
            this.mnuNodeDelete.Text = "Delete";
            // 
            // mnuNodeSeparator2
            // 
            this.mnuNodeSeparator2.Name = "mnuNodeSeparator2";
            this.mnuNodeSeparator2.Size = new System.Drawing.Size(158, 6);
            // 
            // mnuNodeCut
            // 
            this.mnuNodeCut.Name = "mnuNodeCut";
            this.mnuNodeCut.Size = new System.Drawing.Size(161, 22);
            this.mnuNodeCut.Text = "Cut";
            // 
            // mnuNodeCopy
            // 
            this.mnuNodeCopy.Name = "mnuNodeCopy";
            this.mnuNodeCopy.Size = new System.Drawing.Size(161, 22);
            this.mnuNodeCopy.Text = "Copy";
            // 
            // mnuNodePaste
            // 
            this.mnuNodePaste.Name = "mnuNodePaste";
            this.mnuNodePaste.Size = new System.Drawing.Size(161, 22);
            this.mnuNodePaste.Text = "Paste";
            // 
            // mnuNodeSeparator3
            // 
            this.mnuNodeSeparator3.Name = "mnuNodeSeparator3";
            this.mnuNodeSeparator3.Size = new System.Drawing.Size(158, 6);
            // 
            // mnuNodeExpand
            // 
            this.mnuNodeExpand.Name = "mnuNodeExpand";
            this.mnuNodeExpand.Size = new System.Drawing.Size(161, 22);
            this.mnuNodeExpand.Text = "Expand Node";
            // 
            // mnuNodeCollapse
            // 
            this.mnuNodeCollapse.Name = "mnuNodeCollapse";
            this.mnuNodeCollapse.Size = new System.Drawing.Size(161, 22);
            this.mnuNodeCollapse.Text = "Collapse Node";
            // 
            // mnuNodeCopyPath
            // 
            this.mnuNodeCopyPath.Name = "mnuNodeCopyPath";
            this.mnuNodeCopyPath.Size = new System.Drawing.Size(161, 22);
            this.mnuNodeCopyPath.Text = "Copy Node Path";
            // 
            // mnuNodeProperties
            // 
            this.mnuNodeProperties.Name = "mnuNodeProperties";
            this.mnuNodeProperties.Size = new System.Drawing.Size(161, 22);
            this.mnuNodeProperties.Text = "Properties";
            // 
            // pnlHierarchyFilter
            // 
            this.pnlHierarchyFilter.Controls.Add(this.lblHierarchyFilter);
            this.pnlHierarchyFilter.Controls.Add(this.txtHierarchyFilter);
            this.pnlHierarchyFilter.Controls.Add(this.btnClearHierarchyFilter);
            this.pnlHierarchyFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHierarchyFilter.Location = new System.Drawing.Point(0, 49);
            this.pnlHierarchyFilter.Name = "pnlHierarchyFilter";
            this.pnlHierarchyFilter.Size = new System.Drawing.Size(244, 30);
            this.pnlHierarchyFilter.TabIndex = 1;
            // 
            // lblHierarchyFilter
            // 
            this.lblHierarchyFilter.AutoSize = true;
            this.lblHierarchyFilter.Location = new System.Drawing.Point(4, 9);
            this.lblHierarchyFilter.Name = "lblHierarchyFilter";
            this.lblHierarchyFilter.Size = new System.Drawing.Size(32, 13);
            this.lblHierarchyFilter.TabIndex = 0;
            this.lblHierarchyFilter.Text = "Filter:";
            // 
            // txtHierarchyFilter
            // 
            this.txtHierarchyFilter.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtHierarchyFilter.Location = new System.Drawing.Point(40, 5);
            this.txtHierarchyFilter.Name = "txtHierarchyFilter";
            this.txtHierarchyFilter.Size = new System.Drawing.Size(140, 20);
            this.txtHierarchyFilter.TabIndex = 0;
            this.ttpEditor.SetToolTip(this.txtHierarchyFilter, "Filter the resource hierarchy.");
            // 
            // btnClearHierarchyFilter
            // 
            this.btnClearHierarchyFilter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClearHierarchyFilter.Location = new System.Drawing.Point(184, 3);
            this.btnClearHierarchyFilter.Name = "btnClearHierarchyFilter";
            this.btnClearHierarchyFilter.Size = new System.Drawing.Size(56, 24);
            this.btnClearHierarchyFilter.TabIndex = 1;
            this.btnClearHierarchyFilter.Text = "Clear";
            this.btnClearHierarchyFilter.UseVisualStyleBackColor = true;
            // 
            // tlsHierarchy
            // 
            this.tlsHierarchy.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsHierarchy.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbExpandAll,
            this.tsbCollapseAll,
            this.tsbRefreshHierarchy});
            this.tlsHierarchy.Location = new System.Drawing.Point(0, 24);
            this.tlsHierarchy.Name = "tlsHierarchy";
            this.tlsHierarchy.Size = new System.Drawing.Size(244, 25);
            this.tlsHierarchy.TabIndex = 0;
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
            // tsbRefreshHierarchy
            // 
            this.tsbRefreshHierarchy.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRefreshHierarchy.Name = "tsbRefreshHierarchy";
            this.tsbRefreshHierarchy.Size = new System.Drawing.Size(50, 22);
            this.tsbRefreshHierarchy.Text = "Refresh";
            // 
            // lblHierarchy
            // 
            this.lblHierarchy.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblHierarchy.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHierarchy.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblHierarchy.Location = new System.Drawing.Point(0, 0);
            this.lblHierarchy.Name = "lblHierarchy";
            this.lblHierarchy.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lblHierarchy.Size = new System.Drawing.Size(244, 24);
            this.lblHierarchy.TabIndex = 3;
            this.lblHierarchy.Text = "Resource Hierarchy";
            this.lblHierarchy.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // spcWorkspace
            // 
            this.spcWorkspace.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spcWorkspace.Location = new System.Drawing.Point(0, 0);
            this.spcWorkspace.Name = "spcWorkspace";
            // 
            // spcWorkspace.Panel1
            // 
            this.spcWorkspace.Panel1.Controls.Add(this.lvwStructureFields);
            this.spcWorkspace.Panel1.Controls.Add(this.pnlStructureInformation);
            this.spcWorkspace.Panel1.Controls.Add(this.lblStructureFields);
            this.spcWorkspace.Panel1MinSize = 300;
            // 
            // spcWorkspace.Panel2
            // 
            this.spcWorkspace.Panel2.Controls.Add(this.spcInspector);
            this.spcWorkspace.Panel2.Controls.Add(this.lblInspector);
            this.spcWorkspace.Panel2MinSize = 280;
            this.spcWorkspace.Size = new System.Drawing.Size(810, 365);
            this.spcWorkspace.SplitterDistance = 506;
            this.spcWorkspace.SplitterWidth = 6;
            this.spcWorkspace.TabIndex = 0;
            // 
            // lvwStructureFields
            // 
            this.lvwStructureFields.AllowColumnReorder = true;
            this.lvwStructureFields.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colFieldLabel,
            this.colFieldType,
            this.colFieldValue,
            this.colFieldIndex,
            this.colFieldStatus});
            this.lvwStructureFields.ContextMenuStrip = this.cmsFields;
            this.lvwStructureFields.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwStructureFields.FullRowSelect = true;
            this.lvwStructureFields.GridLines = true;
            this.lvwStructureFields.HideSelection = false;
            this.lvwStructureFields.Location = new System.Drawing.Point(0, 56);
            this.lvwStructureFields.Name = "lvwStructureFields";
            this.lvwStructureFields.ShowItemToolTips = true;
            this.lvwStructureFields.Size = new System.Drawing.Size(506, 309);
            this.lvwStructureFields.TabIndex = 1;
            this.lvwStructureFields.UseCompatibleStateImageBehavior = false;
            this.lvwStructureFields.View = System.Windows.Forms.View.Details;
            // 
            // colFieldLabel
            // 
            this.colFieldLabel.Text = "Field Label";
            this.colFieldLabel.Width = 160;
            // 
            // colFieldType
            // 
            this.colFieldType.Text = "Data Type";
            this.colFieldType.Width = 115;
            // 
            // colFieldValue
            // 
            this.colFieldValue.Text = "Value";
            this.colFieldValue.Width = 240;
            // 
            // colFieldIndex
            // 
            this.colFieldIndex.Text = "Index";
            this.colFieldIndex.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // colFieldStatus
            // 
            this.colFieldStatus.Text = "Status";
            this.colFieldStatus.Width = 100;
            // 
            // cmsFields
            // 
            this.cmsFields.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuFieldAdd,
            this.mnuFieldEdit,
            this.mnuFieldRename,
            this.mnuFieldChangeType,
            this.mnuFieldSeparator1,
            this.mnuFieldDuplicate,
            this.mnuFieldDelete,
            this.mnuFieldSeparator2,
            this.mnuFieldCopyValue,
            this.mnuFieldPasteValue,
            this.mnuFieldRevert,
            this.mnuFieldProperties});
            this.cmsFields.Name = "cmsFields";
            this.cmsFields.Size = new System.Drawing.Size(179, 236);
            // 
            // mnuFieldAdd
            // 
            this.mnuFieldAdd.Name = "mnuFieldAdd";
            this.mnuFieldAdd.Size = new System.Drawing.Size(178, 22);
            this.mnuFieldAdd.Text = "Add Field...";
            // 
            // mnuFieldEdit
            // 
            this.mnuFieldEdit.Name = "mnuFieldEdit";
            this.mnuFieldEdit.Size = new System.Drawing.Size(178, 22);
            this.mnuFieldEdit.Text = "Edit Value...";
            // 
            // mnuFieldRename
            // 
            this.mnuFieldRename.Name = "mnuFieldRename";
            this.mnuFieldRename.Size = new System.Drawing.Size(178, 22);
            this.mnuFieldRename.Text = "Rename Field...";
            // 
            // mnuFieldChangeType
            // 
            this.mnuFieldChangeType.Name = "mnuFieldChangeType";
            this.mnuFieldChangeType.Size = new System.Drawing.Size(178, 22);
            this.mnuFieldChangeType.Text = "Change Data Type...";
            // 
            // mnuFieldSeparator1
            // 
            this.mnuFieldSeparator1.Name = "mnuFieldSeparator1";
            this.mnuFieldSeparator1.Size = new System.Drawing.Size(175, 6);
            // 
            // mnuFieldDuplicate
            // 
            this.mnuFieldDuplicate.Name = "mnuFieldDuplicate";
            this.mnuFieldDuplicate.Size = new System.Drawing.Size(178, 22);
            this.mnuFieldDuplicate.Text = "Duplicate Field";
            // 
            // mnuFieldDelete
            // 
            this.mnuFieldDelete.Name = "mnuFieldDelete";
            this.mnuFieldDelete.Size = new System.Drawing.Size(178, 22);
            this.mnuFieldDelete.Text = "Delete Field";
            // 
            // mnuFieldSeparator2
            // 
            this.mnuFieldSeparator2.Name = "mnuFieldSeparator2";
            this.mnuFieldSeparator2.Size = new System.Drawing.Size(175, 6);
            // 
            // mnuFieldCopyValue
            // 
            this.mnuFieldCopyValue.Name = "mnuFieldCopyValue";
            this.mnuFieldCopyValue.Size = new System.Drawing.Size(178, 22);
            this.mnuFieldCopyValue.Text = "Copy Value";
            // 
            // mnuFieldPasteValue
            // 
            this.mnuFieldPasteValue.Name = "mnuFieldPasteValue";
            this.mnuFieldPasteValue.Size = new System.Drawing.Size(178, 22);
            this.mnuFieldPasteValue.Text = "Paste Value";
            // 
            // mnuFieldRevert
            // 
            this.mnuFieldRevert.Name = "mnuFieldRevert";
            this.mnuFieldRevert.Size = new System.Drawing.Size(178, 22);
            this.mnuFieldRevert.Text = "Revert Changes";
            // 
            // mnuFieldProperties
            // 
            this.mnuFieldProperties.Name = "mnuFieldProperties";
            this.mnuFieldProperties.Size = new System.Drawing.Size(178, 22);
            this.mnuFieldProperties.Text = "Properties";
            // 
            // pnlStructureInformation
            // 
            this.pnlStructureInformation.Controls.Add(this.lblStructurePath);
            this.pnlStructureInformation.Controls.Add(this.txtStructurePath);
            this.pnlStructureInformation.Controls.Add(this.lblStructureID);
            this.pnlStructureInformation.Controls.Add(this.txtStructureID);
            this.pnlStructureInformation.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlStructureInformation.Location = new System.Drawing.Point(0, 24);
            this.pnlStructureInformation.Name = "pnlStructureInformation";
            this.pnlStructureInformation.Size = new System.Drawing.Size(506, 32);
            this.pnlStructureInformation.TabIndex = 0;
            // 
            // lblStructurePath
            // 
            this.lblStructurePath.AutoSize = true;
            this.lblStructurePath.Location = new System.Drawing.Point(4, 10);
            this.lblStructurePath.Name = "lblStructurePath";
            this.lblStructurePath.Size = new System.Drawing.Size(32, 13);
            this.lblStructurePath.TabIndex = 0;
            this.lblStructurePath.Text = "Path:";
            // 
            // txtStructurePath
            // 
            this.txtStructurePath.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtStructurePath.BackColor = System.Drawing.Color.White;
            this.txtStructurePath.Location = new System.Drawing.Point(40, 6);
            this.txtStructurePath.Name = "txtStructurePath";
            this.txtStructurePath.ReadOnly = true;
            this.txtStructurePath.Size = new System.Drawing.Size(322, 20);
            this.txtStructurePath.TabIndex = 0;
            this.ttpEditor.SetToolTip(this.txtStructurePath, "The hierarchical path of the selected structure.");
            // 
            // lblStructureID
            // 
            this.lblStructureID.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStructureID.AutoSize = true;
            this.lblStructureID.Location = new System.Drawing.Point(368, 10);
            this.lblStructureID.Name = "lblStructureID";
            this.lblStructureID.Size = new System.Drawing.Size(52, 13);
            this.lblStructureID.TabIndex = 1;
            this.lblStructureID.Text = "Struct ID:";
            // 
            // txtStructureID
            // 
            this.txtStructureID.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtStructureID.BackColor = System.Drawing.Color.White;
            this.txtStructureID.Location = new System.Drawing.Point(424, 6);
            this.txtStructureID.Name = "txtStructureID";
            this.txtStructureID.ReadOnly = true;
            this.txtStructureID.Size = new System.Drawing.Size(78, 20);
            this.txtStructureID.TabIndex = 1;
            this.ttpEditor.SetToolTip(this.txtStructureID, "The identifier of the selected structure.");
            // 
            // lblStructureFields
            // 
            this.lblStructureFields.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblStructureFields.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblStructureFields.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblStructureFields.Location = new System.Drawing.Point(0, 0);
            this.lblStructureFields.Name = "lblStructureFields";
            this.lblStructureFields.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lblStructureFields.Size = new System.Drawing.Size(506, 24);
            this.lblStructureFields.TabIndex = 2;
            this.lblStructureFields.Text = "Structure Fields";
            this.lblStructureFields.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // spcInspector
            // 
            this.spcInspector.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spcInspector.Location = new System.Drawing.Point(0, 24);
            this.spcInspector.Name = "spcInspector";
            this.spcInspector.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // spcInspector.Panel1
            // 
            this.spcInspector.Panel1.Controls.Add(this.tabInspector);
            this.spcInspector.Panel1MinSize = 60;
            // 
            // spcInspector.Panel2
            // 
            this.spcInspector.Panel2.Controls.Add(this.grpFieldValue);
            this.spcInspector.Panel2MinSize = 210;
            this.spcInspector.Size = new System.Drawing.Size(298, 341);
            this.spcInspector.SplitterDistance = 124;
            this.spcInspector.SplitterWidth = 6;
            this.spcInspector.TabIndex = 0;
            // 
            // tabInspector
            // 
            this.tabInspector.Controls.Add(this.tpgFieldProperties);
            this.tabInspector.Controls.Add(this.tpgStructureProperties);
            this.tabInspector.Controls.Add(this.tpgResourceProperties);
            this.tabInspector.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabInspector.Location = new System.Drawing.Point(0, 0);
            this.tabInspector.Name = "tabInspector";
            this.tabInspector.SelectedIndex = 0;
            this.tabInspector.Size = new System.Drawing.Size(298, 124);
            this.tabInspector.TabIndex = 0;
            // 
            // tpgFieldProperties
            // 
            this.tpgFieldProperties.Controls.Add(this.prgFieldProperties);
            this.tpgFieldProperties.Location = new System.Drawing.Point(4, 22);
            this.tpgFieldProperties.Name = "tpgFieldProperties";
            this.tpgFieldProperties.Padding = new System.Windows.Forms.Padding(3);
            this.tpgFieldProperties.Size = new System.Drawing.Size(290, 98);
            this.tpgFieldProperties.TabIndex = 0;
            this.tpgFieldProperties.Text = "Field";
            this.tpgFieldProperties.UseVisualStyleBackColor = true;
            // 
            // prgFieldProperties
            // 
            this.prgFieldProperties.Dock = System.Windows.Forms.DockStyle.Fill;
            this.prgFieldProperties.HelpVisible = false;
            this.prgFieldProperties.Location = new System.Drawing.Point(3, 3);
            this.prgFieldProperties.Name = "prgFieldProperties";
            this.prgFieldProperties.PropertySort = System.Windows.Forms.PropertySort.Categorized;
            this.prgFieldProperties.Size = new System.Drawing.Size(284, 92);
            this.prgFieldProperties.TabIndex = 0;
            // 
            // tpgStructureProperties
            // 
            this.tpgStructureProperties.Controls.Add(this.prgStructureProperties);
            this.tpgStructureProperties.Location = new System.Drawing.Point(4, 22);
            this.tpgStructureProperties.Name = "tpgStructureProperties";
            this.tpgStructureProperties.Padding = new System.Windows.Forms.Padding(3);
            this.tpgStructureProperties.Size = new System.Drawing.Size(346, 98);
            this.tpgStructureProperties.TabIndex = 1;
            this.tpgStructureProperties.Text = "Structure";
            this.tpgStructureProperties.UseVisualStyleBackColor = true;
            // 
            // prgStructureProperties
            // 
            this.prgStructureProperties.Dock = System.Windows.Forms.DockStyle.Fill;
            this.prgStructureProperties.HelpVisible = false;
            this.prgStructureProperties.Location = new System.Drawing.Point(3, 3);
            this.prgStructureProperties.Name = "prgStructureProperties";
            this.prgStructureProperties.PropertySort = System.Windows.Forms.PropertySort.Categorized;
            this.prgStructureProperties.Size = new System.Drawing.Size(340, 92);
            this.prgStructureProperties.TabIndex = 0;
            // 
            // tpgResourceProperties
            // 
            this.tpgResourceProperties.Controls.Add(this.prgResourceProperties);
            this.tpgResourceProperties.Location = new System.Drawing.Point(4, 22);
            this.tpgResourceProperties.Name = "tpgResourceProperties";
            this.tpgResourceProperties.Padding = new System.Windows.Forms.Padding(3);
            this.tpgResourceProperties.Size = new System.Drawing.Size(346, 98);
            this.tpgResourceProperties.TabIndex = 2;
            this.tpgResourceProperties.Text = "Resource";
            this.tpgResourceProperties.UseVisualStyleBackColor = true;
            // 
            // prgResourceProperties
            // 
            this.prgResourceProperties.Dock = System.Windows.Forms.DockStyle.Fill;
            this.prgResourceProperties.HelpVisible = false;
            this.prgResourceProperties.Location = new System.Drawing.Point(3, 3);
            this.prgResourceProperties.Name = "prgResourceProperties";
            this.prgResourceProperties.PropertySort = System.Windows.Forms.PropertySort.Categorized;
            this.prgResourceProperties.Size = new System.Drawing.Size(340, 92);
            this.prgResourceProperties.TabIndex = 0;
            // 
            // grpFieldValue
            // 
            this.grpFieldValue.Controls.Add(this.lblFieldLabel);
            this.grpFieldValue.Controls.Add(this.txtFieldLabel);
            this.grpFieldValue.Controls.Add(this.lblFieldType);
            this.grpFieldValue.Controls.Add(this.cboFieldType);
            this.grpFieldValue.Controls.Add(this.tabValueEditor);
            this.grpFieldValue.Controls.Add(this.pnlValueActions);
            this.grpFieldValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpFieldValue.Location = new System.Drawing.Point(0, 0);
            this.grpFieldValue.Name = "grpFieldValue";
            this.grpFieldValue.Size = new System.Drawing.Size(298, 211);
            this.grpFieldValue.TabIndex = 0;
            this.grpFieldValue.TabStop = false;
            this.grpFieldValue.Text = "Field Value Editor";
            // 
            // lblFieldLabel
            // 
            this.lblFieldLabel.AutoSize = true;
            this.lblFieldLabel.Location = new System.Drawing.Point(8, 22);
            this.lblFieldLabel.Name = "lblFieldLabel";
            this.lblFieldLabel.Size = new System.Drawing.Size(36, 13);
            this.lblFieldLabel.TabIndex = 0;
            this.lblFieldLabel.Text = "Label:";
            // 
            // txtFieldLabel
            // 
            this.txtFieldLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtFieldLabel.Location = new System.Drawing.Point(60, 19);
            this.txtFieldLabel.Name = "txtFieldLabel";
            this.txtFieldLabel.Size = new System.Drawing.Size(228, 20);
            this.txtFieldLabel.TabIndex = 0;
            this.ttpEditor.SetToolTip(this.txtFieldLabel, "The label of the selected GFF field.");
            // 
            // lblFieldType
            // 
            this.lblFieldType.AutoSize = true;
            this.lblFieldType.Location = new System.Drawing.Point(8, 49);
            this.lblFieldType.Name = "lblFieldType";
            this.lblFieldType.Size = new System.Drawing.Size(34, 13);
            this.lblFieldType.TabIndex = 1;
            this.lblFieldType.Text = "Type:";
            // 
            // cboFieldType
            // 
            this.cboFieldType.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboFieldType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFieldType.FormattingEnabled = true;
            this.cboFieldType.Items.AddRange(new object[] {
            "BYTE",
            "CHAR",
            "WORD",
            "SHORT",
            "DWORD",
            "INT",
            "DWORD64",
            "INT64",
            "FLOAT",
            "DOUBLE",
            "CExoString",
            "ResRef",
            "CExoLocString",
            "VOID",
            "STRUCT",
            "LIST",
            "Orientation",
            "Vector"});
            this.cboFieldType.Location = new System.Drawing.Point(60, 46);
            this.cboFieldType.Name = "cboFieldType";
            this.cboFieldType.Size = new System.Drawing.Size(228, 21);
            this.cboFieldType.TabIndex = 1;
            this.ttpEditor.SetToolTip(this.cboFieldType, "The data type of the selected GFF field.");
            // 
            // tabValueEditor
            // 
            this.tabValueEditor.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabValueEditor.Controls.Add(this.tpgScalarValue);
            this.tabValueEditor.Controls.Add(this.tpgLocalisedString);
            this.tabValueEditor.Controls.Add(this.tpgBinaryValue);
            this.tabValueEditor.Location = new System.Drawing.Point(8, 74);
            this.tabValueEditor.Name = "tabValueEditor";
            this.tabValueEditor.SelectedIndex = 0;
            this.tabValueEditor.Size = new System.Drawing.Size(280, 99);
            this.tabValueEditor.TabIndex = 2;
            // 
            // tpgScalarValue
            // 
            this.tpgScalarValue.Controls.Add(this.txtFieldValue);
            this.tpgScalarValue.Location = new System.Drawing.Point(4, 22);
            this.tpgScalarValue.Name = "tpgScalarValue";
            this.tpgScalarValue.Padding = new System.Windows.Forms.Padding(3);
            this.tpgScalarValue.Size = new System.Drawing.Size(272, 73);
            this.tpgScalarValue.TabIndex = 0;
            this.tpgScalarValue.Text = "Value";
            this.tpgScalarValue.UseVisualStyleBackColor = true;
            // 
            // txtFieldValue
            // 
            this.txtFieldValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtFieldValue.Location = new System.Drawing.Point(3, 3);
            this.txtFieldValue.Multiline = true;
            this.txtFieldValue.Name = "txtFieldValue";
            this.txtFieldValue.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtFieldValue.Size = new System.Drawing.Size(266, 67);
            this.txtFieldValue.TabIndex = 0;
            this.txtFieldValue.WordWrap = false;
            // 
            // tpgLocalisedString
            // 
            this.tpgLocalisedString.Controls.Add(this.lvwLocalisedStrings);
            this.tpgLocalisedString.Controls.Add(this.tlsLocalisedStrings);
            this.tpgLocalisedString.Controls.Add(this.pnlLocalisedString);
            this.tpgLocalisedString.Location = new System.Drawing.Point(4, 22);
            this.tpgLocalisedString.Name = "tpgLocalisedString";
            this.tpgLocalisedString.Padding = new System.Windows.Forms.Padding(3);
            this.tpgLocalisedString.Size = new System.Drawing.Size(328, 73);
            this.tpgLocalisedString.TabIndex = 1;
            this.tpgLocalisedString.Text = "Localised String";
            this.tpgLocalisedString.UseVisualStyleBackColor = true;
            // 
            // lvwLocalisedStrings
            // 
            this.lvwLocalisedStrings.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colStringID,
            this.colStringLanguage,
            this.colStringGender,
            this.colStringText});
            this.lvwLocalisedStrings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwLocalisedStrings.FullRowSelect = true;
            this.lvwLocalisedStrings.GridLines = true;
            this.lvwLocalisedStrings.HideSelection = false;
            this.lvwLocalisedStrings.Location = new System.Drawing.Point(3, 56);
            this.lvwLocalisedStrings.MultiSelect = false;
            this.lvwLocalisedStrings.Name = "lvwLocalisedStrings";
            this.lvwLocalisedStrings.ShowItemToolTips = true;
            this.lvwLocalisedStrings.Size = new System.Drawing.Size(322, 14);
            this.lvwLocalisedStrings.TabIndex = 2;
            this.lvwLocalisedStrings.UseCompatibleStateImageBehavior = false;
            this.lvwLocalisedStrings.View = System.Windows.Forms.View.Details;
            // 
            // colStringID
            // 
            this.colStringID.Text = "ID";
            this.colStringID.Width = 45;
            // 
            // colStringLanguage
            // 
            this.colStringLanguage.Text = "Language";
            this.colStringLanguage.Width = 85;
            // 
            // colStringGender
            // 
            this.colStringGender.Text = "Gender";
            this.colStringGender.Width = 65;
            // 
            // colStringText
            // 
            this.colStringText.Text = "Text";
            this.colStringText.Width = 250;
            // 
            // tlsLocalisedStrings
            // 
            this.tlsLocalisedStrings.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsLocalisedStrings.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbAddString,
            this.tsbEditString,
            this.tsbRemoveString});
            this.tlsLocalisedStrings.Location = new System.Drawing.Point(3, 31);
            this.tlsLocalisedStrings.Name = "tlsLocalisedStrings";
            this.tlsLocalisedStrings.Size = new System.Drawing.Size(322, 25);
            this.tlsLocalisedStrings.TabIndex = 1;
            // 
            // tsbAddString
            // 
            this.tsbAddString.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbAddString.Name = "tsbAddString";
            this.tsbAddString.Size = new System.Drawing.Size(33, 22);
            this.tsbAddString.Text = "Add";
            // 
            // tsbEditString
            // 
            this.tsbEditString.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbEditString.Name = "tsbEditString";
            this.tsbEditString.Size = new System.Drawing.Size(31, 22);
            this.tsbEditString.Text = "Edit";
            // 
            // tsbRemoveString
            // 
            this.tsbRemoveString.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRemoveString.Name = "tsbRemoveString";
            this.tsbRemoveString.Size = new System.Drawing.Size(54, 22);
            this.tsbRemoveString.Text = "Remove";
            // 
            // pnlLocalisedString
            // 
            this.pnlLocalisedString.Controls.Add(this.lblStringReference);
            this.pnlLocalisedString.Controls.Add(this.txtStringReference);
            this.pnlLocalisedString.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLocalisedString.Location = new System.Drawing.Point(3, 3);
            this.pnlLocalisedString.Name = "pnlLocalisedString";
            this.pnlLocalisedString.Size = new System.Drawing.Size(322, 28);
            this.pnlLocalisedString.TabIndex = 0;
            // 
            // lblStringReference
            // 
            this.lblStringReference.AutoSize = true;
            this.lblStringReference.Location = new System.Drawing.Point(3, 8);
            this.lblStringReference.Name = "lblStringReference";
            this.lblStringReference.Size = new System.Drawing.Size(57, 13);
            this.lblStringReference.TabIndex = 0;
            this.lblStringReference.Text = "String Ref:";
            // 
            // txtStringReference
            // 
            this.txtStringReference.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtStringReference.Location = new System.Drawing.Point(66, 4);
            this.txtStringReference.Name = "txtStringReference";
            this.txtStringReference.Size = new System.Drawing.Size(252, 20);
            this.txtStringReference.TabIndex = 0;
            this.ttpEditor.SetToolTip(this.txtStringReference, "The talk table reference associated with the localised string.");
            // 
            // tpgBinaryValue
            // 
            this.tpgBinaryValue.Controls.Add(this.rtbBinaryValue);
            this.tpgBinaryValue.Controls.Add(this.tlsBinaryValue);
            this.tpgBinaryValue.Location = new System.Drawing.Point(4, 22);
            this.tpgBinaryValue.Name = "tpgBinaryValue";
            this.tpgBinaryValue.Padding = new System.Windows.Forms.Padding(3);
            this.tpgBinaryValue.Size = new System.Drawing.Size(328, 73);
            this.tpgBinaryValue.TabIndex = 2;
            this.tpgBinaryValue.Text = "Binary";
            this.tpgBinaryValue.UseVisualStyleBackColor = true;
            // 
            // rtbBinaryValue
            // 
            this.rtbBinaryValue.BackColor = System.Drawing.Color.White;
            this.rtbBinaryValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.rtbBinaryValue.DetectUrls = false;
            this.rtbBinaryValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbBinaryValue.Font = new System.Drawing.Font("Consolas", 9F);
            this.rtbBinaryValue.Location = new System.Drawing.Point(3, 28);
            this.rtbBinaryValue.Name = "rtbBinaryValue";
            this.rtbBinaryValue.ReadOnly = true;
            this.rtbBinaryValue.Size = new System.Drawing.Size(322, 42);
            this.rtbBinaryValue.TabIndex = 1;
            this.rtbBinaryValue.Text = "";
            this.rtbBinaryValue.WordWrap = false;
            // 
            // tlsBinaryValue
            // 
            this.tlsBinaryValue.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsBinaryValue.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbImportBinary,
            this.tsbExportBinary,
            this.tsbClearBinary});
            this.tlsBinaryValue.Location = new System.Drawing.Point(3, 3);
            this.tlsBinaryValue.Name = "tlsBinaryValue";
            this.tlsBinaryValue.Size = new System.Drawing.Size(322, 25);
            this.tlsBinaryValue.TabIndex = 0;
            // 
            // tsbImportBinary
            // 
            this.tsbImportBinary.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbImportBinary.Name = "tsbImportBinary";
            this.tsbImportBinary.Size = new System.Drawing.Size(47, 22);
            this.tsbImportBinary.Text = "Import";
            // 
            // tsbExportBinary
            // 
            this.tsbExportBinary.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbExportBinary.Name = "tsbExportBinary";
            this.tsbExportBinary.Size = new System.Drawing.Size(45, 22);
            this.tsbExportBinary.Text = "Export";
            // 
            // tsbClearBinary
            // 
            this.tsbClearBinary.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbClearBinary.Name = "tsbClearBinary";
            this.tsbClearBinary.Size = new System.Drawing.Size(38, 22);
            this.tsbClearBinary.Text = "Clear";
            // 
            // pnlValueActions
            // 
            this.pnlValueActions.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlValueActions.Controls.Add(this.btnApplyValue);
            this.pnlValueActions.Controls.Add(this.btnRevertValue);
            this.pnlValueActions.Location = new System.Drawing.Point(8, 177);
            this.pnlValueActions.Name = "pnlValueActions";
            this.pnlValueActions.Size = new System.Drawing.Size(280, 30);
            this.pnlValueActions.TabIndex = 3;
            // 
            // btnApplyValue
            // 
            this.btnApplyValue.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnApplyValue.Location = new System.Drawing.Point(60, 2);
            this.btnApplyValue.Name = "btnApplyValue";
            this.btnApplyValue.Size = new System.Drawing.Size(108, 26);
            this.btnApplyValue.TabIndex = 0;
            this.btnApplyValue.Text = "Apply Value";
            this.ttpEditor.SetToolTip(this.btnApplyValue, "Apply changes to the selected field.");
            this.btnApplyValue.UseVisualStyleBackColor = true;
            // 
            // btnRevertValue
            // 
            this.btnRevertValue.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRevertValue.Location = new System.Drawing.Point(172, 2);
            this.btnRevertValue.Name = "btnRevertValue";
            this.btnRevertValue.Size = new System.Drawing.Size(108, 26);
            this.btnRevertValue.TabIndex = 1;
            this.btnRevertValue.Text = "Revert";
            this.ttpEditor.SetToolTip(this.btnRevertValue, "Revert changes to the selected field.");
            this.btnRevertValue.UseVisualStyleBackColor = true;
            // 
            // lblInspector
            // 
            this.lblInspector.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblInspector.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblInspector.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblInspector.Location = new System.Drawing.Point(0, 0);
            this.lblInspector.Name = "lblInspector";
            this.lblInspector.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lblInspector.Size = new System.Drawing.Size(298, 24);
            this.lblInspector.TabIndex = 1;
            this.lblInspector.Text = "Field Inspector";
            this.lblInspector.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tabDiagnostics
            // 
            this.tabDiagnostics.Controls.Add(this.tpgOutput);
            this.tabDiagnostics.Controls.Add(this.tpgValidation);
            this.tabDiagnostics.Controls.Add(this.tpgFindResults);
            this.tabDiagnostics.Controls.Add(this.tpgChangeHistory);
            this.tabDiagnostics.Controls.Add(this.tpgRawData);
            this.tabDiagnostics.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabDiagnostics.Location = new System.Drawing.Point(0, 0);
            this.tabDiagnostics.Name = "tabDiagnostics";
            this.tabDiagnostics.SelectedIndex = 0;
            this.tabDiagnostics.Size = new System.Drawing.Size(1060, 120);
            this.tabDiagnostics.TabIndex = 0;
            // 
            // tpgOutput
            // 
            this.tpgOutput.Controls.Add(this.rtbOutput);
            this.tpgOutput.Controls.Add(this.tlsOutput);
            this.tpgOutput.Location = new System.Drawing.Point(4, 22);
            this.tpgOutput.Name = "tpgOutput";
            this.tpgOutput.Padding = new System.Windows.Forms.Padding(3);
            this.tpgOutput.Size = new System.Drawing.Size(1052, 94);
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
            this.rtbOutput.Size = new System.Drawing.Size(1046, 63);
            this.rtbOutput.TabIndex = 1;
            this.rtbOutput.Text = "Odyssey GFF Editor - Ready.\nNo resource has been loaded.";
            this.rtbOutput.WordWrap = false;
            // 
            // tlsOutput
            // 
            this.tlsOutput.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsOutput.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbClearOutput,
            this.tsbCopyOutput,
            this.tsbSaveOutput});
            this.tlsOutput.Location = new System.Drawing.Point(3, 3);
            this.tlsOutput.Name = "tlsOutput";
            this.tlsOutput.Size = new System.Drawing.Size(1046, 25);
            this.tlsOutput.TabIndex = 0;
            // 
            // tsbClearOutput
            // 
            this.tsbClearOutput.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbClearOutput.Name = "tsbClearOutput";
            this.tsbClearOutput.Size = new System.Drawing.Size(38, 22);
            this.tsbClearOutput.Text = "Clear";
            // 
            // tsbCopyOutput
            // 
            this.tsbCopyOutput.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbCopyOutput.Name = "tsbCopyOutput";
            this.tsbCopyOutput.Size = new System.Drawing.Size(39, 22);
            this.tsbCopyOutput.Text = "Copy";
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
            this.tpgValidation.Location = new System.Drawing.Point(4, 22);
            this.tpgValidation.Name = "tpgValidation";
            this.tpgValidation.Padding = new System.Windows.Forms.Padding(3);
            this.tpgValidation.Size = new System.Drawing.Size(1248, 94);
            this.tpgValidation.TabIndex = 1;
            this.tpgValidation.Text = "Validation Results";
            this.tpgValidation.UseVisualStyleBackColor = true;
            // 
            // lvwValidation
            // 
            this.lvwValidation.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colValidationSeverity,
            this.colValidationCode,
            this.colValidationPath,
            this.colValidationField,
            this.colValidationDescription});
            this.lvwValidation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwValidation.FullRowSelect = true;
            this.lvwValidation.GridLines = true;
            this.lvwValidation.HideSelection = false;
            this.lvwValidation.Location = new System.Drawing.Point(3, 3);
            this.lvwValidation.Name = "lvwValidation";
            this.lvwValidation.ShowItemToolTips = true;
            this.lvwValidation.Size = new System.Drawing.Size(1242, 88);
            this.lvwValidation.TabIndex = 0;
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
            // colValidationPath
            // 
            this.colValidationPath.Text = "Structure Path";
            this.colValidationPath.Width = 280;
            // 
            // colValidationField
            // 
            this.colValidationField.Text = "Field";
            this.colValidationField.Width = 180;
            // 
            // colValidationDescription
            // 
            this.colValidationDescription.Text = "Description";
            this.colValidationDescription.Width = 580;
            // 
            // tpgFindResults
            // 
            this.tpgFindResults.Controls.Add(this.lvwFindResults);
            this.tpgFindResults.Location = new System.Drawing.Point(4, 22);
            this.tpgFindResults.Name = "tpgFindResults";
            this.tpgFindResults.Padding = new System.Windows.Forms.Padding(3);
            this.tpgFindResults.Size = new System.Drawing.Size(1248, 94);
            this.tpgFindResults.TabIndex = 2;
            this.tpgFindResults.Text = "Find Results";
            this.tpgFindResults.UseVisualStyleBackColor = true;
            // 
            // lvwFindResults
            // 
            this.lvwFindResults.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colFindPath,
            this.colFindLabel,
            this.colFindType,
            this.colFindValue});
            this.lvwFindResults.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwFindResults.FullRowSelect = true;
            this.lvwFindResults.GridLines = true;
            this.lvwFindResults.HideSelection = false;
            this.lvwFindResults.Location = new System.Drawing.Point(3, 3);
            this.lvwFindResults.Name = "lvwFindResults";
            this.lvwFindResults.ShowItemToolTips = true;
            this.lvwFindResults.Size = new System.Drawing.Size(1242, 88);
            this.lvwFindResults.TabIndex = 0;
            this.lvwFindResults.UseCompatibleStateImageBehavior = false;
            this.lvwFindResults.View = System.Windows.Forms.View.Details;
            // 
            // colFindPath
            // 
            this.colFindPath.Text = "Structure Path";
            this.colFindPath.Width = 300;
            // 
            // colFindLabel
            // 
            this.colFindLabel.Text = "Field Label";
            this.colFindLabel.Width = 180;
            // 
            // colFindType
            // 
            this.colFindType.Text = "Data Type";
            this.colFindType.Width = 130;
            // 
            // colFindValue
            // 
            this.colFindValue.Text = "Value";
            this.colFindValue.Width = 600;
            // 
            // tpgChangeHistory
            // 
            this.tpgChangeHistory.Controls.Add(this.lvwChangeHistory);
            this.tpgChangeHistory.Location = new System.Drawing.Point(4, 22);
            this.tpgChangeHistory.Name = "tpgChangeHistory";
            this.tpgChangeHistory.Padding = new System.Windows.Forms.Padding(3);
            this.tpgChangeHistory.Size = new System.Drawing.Size(1248, 94);
            this.tpgChangeHistory.TabIndex = 3;
            this.tpgChangeHistory.Text = "Change History";
            this.tpgChangeHistory.UseVisualStyleBackColor = true;
            // 
            // lvwChangeHistory
            // 
            this.lvwChangeHistory.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colChangeTime,
            this.colChangeAction,
            this.colChangePath,
            this.colChangeOriginal,
            this.colChangeCurrent});
            this.lvwChangeHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwChangeHistory.FullRowSelect = true;
            this.lvwChangeHistory.GridLines = true;
            this.lvwChangeHistory.HideSelection = false;
            this.lvwChangeHistory.Location = new System.Drawing.Point(3, 3);
            this.lvwChangeHistory.Name = "lvwChangeHistory";
            this.lvwChangeHistory.ShowItemToolTips = true;
            this.lvwChangeHistory.Size = new System.Drawing.Size(1242, 88);
            this.lvwChangeHistory.TabIndex = 0;
            this.lvwChangeHistory.UseCompatibleStateImageBehavior = false;
            this.lvwChangeHistory.View = System.Windows.Forms.View.Details;
            // 
            // colChangeTime
            // 
            this.colChangeTime.Text = "Time";
            this.colChangeTime.Width = 100;
            // 
            // colChangeAction
            // 
            this.colChangeAction.Text = "Action";
            this.colChangeAction.Width = 150;
            // 
            // colChangePath
            // 
            this.colChangePath.Text = "Field Path";
            this.colChangePath.Width = 300;
            // 
            // colChangeOriginal
            // 
            this.colChangeOriginal.Text = "Original Value";
            this.colChangeOriginal.Width = 330;
            // 
            // colChangeCurrent
            // 
            this.colChangeCurrent.Text = "Current Value";
            this.colChangeCurrent.Width = 330;
            // 
            // tpgRawData
            // 
            this.tpgRawData.Controls.Add(this.rtbRawData);
            this.tpgRawData.Location = new System.Drawing.Point(4, 22);
            this.tpgRawData.Name = "tpgRawData";
            this.tpgRawData.Padding = new System.Windows.Forms.Padding(3);
            this.tpgRawData.Size = new System.Drawing.Size(1248, 94);
            this.tpgRawData.TabIndex = 4;
            this.tpgRawData.Text = "Raw Data";
            this.tpgRawData.UseVisualStyleBackColor = true;
            // 
            // rtbRawData
            // 
            this.rtbRawData.BackColor = System.Drawing.Color.White;
            this.rtbRawData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.rtbRawData.DetectUrls = false;
            this.rtbRawData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbRawData.Font = new System.Drawing.Font("Consolas", 9F);
            this.rtbRawData.Location = new System.Drawing.Point(3, 3);
            this.rtbRawData.Name = "rtbRawData";
            this.rtbRawData.ReadOnly = true;
            this.rtbRawData.Size = new System.Drawing.Size(1242, 88);
            this.rtbRawData.TabIndex = 0;
            this.rtbRawData.Text = "No resource data available.";
            this.rtbRawData.WordWrap = false;
            // 
            // stsEditor
            // 
            this.stsEditor.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.stlStatus,
            this.stlStructureCount,
            this.stlFieldCount,
            this.stlListCount,
            this.stlModified,
            this.stlAccessMode,
            this.stpEditorProgress});
            this.stsEditor.Location = new System.Drawing.Point(0, 698);
            this.stsEditor.Name = "stsEditor";
            this.stsEditor.Size = new System.Drawing.Size(1084, 22);
            this.stsEditor.TabIndex = 5;
            // 
            // stlStatus
            // 
            this.stlStatus.Name = "stlStatus";
            this.stlStatus.Size = new System.Drawing.Size(610, 17);
            this.stlStatus.Spring = true;
            this.stlStatus.Text = "Ready";
            this.stlStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // stlStructureCount
            // 
            this.stlStructureCount.Name = "stlStructureCount";
            this.stlStructureCount.Size = new System.Drawing.Size(72, 17);
            this.stlStructureCount.Text = "Structures: 0";
            // 
            // stlFieldCount
            // 
            this.stlFieldCount.Name = "stlFieldCount";
            this.stlFieldCount.Size = new System.Drawing.Size(49, 17);
            this.stlFieldCount.Text = "Fields: 0";
            // 
            // stlListCount
            // 
            this.stlListCount.Name = "stlListCount";
            this.stlListCount.Size = new System.Drawing.Size(42, 17);
            this.stlListCount.Text = "Lists: 0";
            // 
            // stlModified
            // 
            this.stlModified.Name = "stlModified";
            this.stlModified.Size = new System.Drawing.Size(70, 17);
            this.stlModified.Text = "Unmodified";
            // 
            // stlAccessMode
            // 
            this.stlAccessMode.Name = "stlAccessMode";
            this.stlAccessMode.Size = new System.Drawing.Size(74, 17);
            this.stlAccessMode.Text = "No Resource";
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
            // OdysseyGFFEditor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1084, 720);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.mnuEditor);
            this.Controls.Add(this.tlsEditor);
            this.Controls.Add(this.grpResourceInformation);
            this.Controls.Add(this.spcMain);
            this.Controls.Add(this.stsEditor);
            this.MainMenuStrip = this.mnuEditor;
            this.MinimumSize = new System.Drawing.Size(1100, 700);
            this.Name = "OdysseyGFFEditor";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Odyssey Desktop - GFF Editor";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.mnuEditor.ResumeLayout(false);
            this.mnuEditor.PerformLayout();
            this.tlsEditor.ResumeLayout(false);
            this.tlsEditor.PerformLayout();
            this.grpResourceInformation.ResumeLayout(false);
            this.grpResourceInformation.PerformLayout();
            this.spcMain.Panel1.ResumeLayout(false);
            this.spcMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcMain)).EndInit();
            this.spcMain.ResumeLayout(false);
            this.spcHierarchy.Panel1.ResumeLayout(false);
            this.spcHierarchy.Panel1.PerformLayout();
            this.spcHierarchy.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcHierarchy)).EndInit();
            this.spcHierarchy.ResumeLayout(false);
            this.cmsHierarchy.ResumeLayout(false);
            this.pnlHierarchyFilter.ResumeLayout(false);
            this.pnlHierarchyFilter.PerformLayout();
            this.tlsHierarchy.ResumeLayout(false);
            this.tlsHierarchy.PerformLayout();
            this.spcWorkspace.Panel1.ResumeLayout(false);
            this.spcWorkspace.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcWorkspace)).EndInit();
            this.spcWorkspace.ResumeLayout(false);
            this.cmsFields.ResumeLayout(false);
            this.pnlStructureInformation.ResumeLayout(false);
            this.pnlStructureInformation.PerformLayout();
            this.spcInspector.Panel1.ResumeLayout(false);
            this.spcInspector.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcInspector)).EndInit();
            this.spcInspector.ResumeLayout(false);
            this.tabInspector.ResumeLayout(false);
            this.tpgFieldProperties.ResumeLayout(false);
            this.tpgStructureProperties.ResumeLayout(false);
            this.tpgResourceProperties.ResumeLayout(false);
            this.grpFieldValue.ResumeLayout(false);
            this.grpFieldValue.PerformLayout();
            this.tabValueEditor.ResumeLayout(false);
            this.tpgScalarValue.ResumeLayout(false);
            this.tpgScalarValue.PerformLayout();
            this.tpgLocalisedString.ResumeLayout(false);
            this.tpgLocalisedString.PerformLayout();
            this.tlsLocalisedStrings.ResumeLayout(false);
            this.tlsLocalisedStrings.PerformLayout();
            this.pnlLocalisedString.ResumeLayout(false);
            this.pnlLocalisedString.PerformLayout();
            this.tpgBinaryValue.ResumeLayout(false);
            this.tpgBinaryValue.PerformLayout();
            this.tlsBinaryValue.ResumeLayout(false);
            this.tlsBinaryValue.PerformLayout();
            this.pnlValueActions.ResumeLayout(false);
            this.tabDiagnostics.ResumeLayout(false);
            this.tpgOutput.ResumeLayout(false);
            this.tpgOutput.PerformLayout();
            this.tlsOutput.ResumeLayout(false);
            this.tlsOutput.PerformLayout();
            this.tpgValidation.ResumeLayout(false);
            this.tpgFindResults.ResumeLayout(false);
            this.tpgChangeHistory.ResumeLayout(false);
            this.tpgRawData.ResumeLayout(false);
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

        private System.Windows.Forms.MenuStrip mnuEditor;

        private System.Windows.Forms.ToolStripMenuItem mnuFile;
        private System.Windows.Forms.ToolStripMenuItem mnuFileNew;
        private System.Windows.Forms.ToolStripMenuItem mnuFileOpen;
        private System.Windows.Forms.ToolStripSeparator mnuFileSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuFileSave;
        private System.Windows.Forms.ToolStripMenuItem mnuFileSaveAs;
        private System.Windows.Forms.ToolStripMenuItem mnuFileReload;
        private System.Windows.Forms.ToolStripSeparator mnuFileSeparator2;
        private System.Windows.Forms.ToolStripMenuItem mnuFileClose;

        private System.Windows.Forms.ToolStripMenuItem mnuEdit;
        private System.Windows.Forms.ToolStripMenuItem mnuEditUndo;
        private System.Windows.Forms.ToolStripMenuItem mnuEditRedo;
        private System.Windows.Forms.ToolStripSeparator mnuEditSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuEditCut;
        private System.Windows.Forms.ToolStripMenuItem mnuEditCopy;
        private System.Windows.Forms.ToolStripMenuItem mnuEditPaste;
        private System.Windows.Forms.ToolStripMenuItem mnuEditDelete;

        private System.Windows.Forms.ToolStripMenuItem mnuStructure;
        private System.Windows.Forms.ToolStripMenuItem mnuStructureAdd;
        private System.Windows.Forms.ToolStripMenuItem mnuStructureAddList;
        private System.Windows.Forms.ToolStripMenuItem mnuStructureAddListEntry;
        private System.Windows.Forms.ToolStripMenuItem mnuStructureDuplicate;
        private System.Windows.Forms.ToolStripMenuItem mnuStructureDelete;
        private System.Windows.Forms.ToolStripSeparator mnuStructureSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuStructureMoveUp;
        private System.Windows.Forms.ToolStripMenuItem mnuStructureMoveDown;
        private System.Windows.Forms.ToolStripMenuItem mnuStructureSetID;
        private System.Windows.Forms.ToolStripMenuItem mnuStructureProperties;

        private System.Windows.Forms.ToolStripMenuItem mnuFields;
        private System.Windows.Forms.ToolStripMenuItem mnuFieldsAdd;
        private System.Windows.Forms.ToolStripMenuItem mnuFieldsRename;
        private System.Windows.Forms.ToolStripMenuItem mnuFieldsChangeType;
        private System.Windows.Forms.ToolStripMenuItem mnuFieldsDuplicate;
        private System.Windows.Forms.ToolStripMenuItem mnuFieldsDelete;
        private System.Windows.Forms.ToolStripSeparator mnuFieldsSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuFieldsMoveUp;
        private System.Windows.Forms.ToolStripMenuItem mnuFieldsMoveDown;
        private System.Windows.Forms.ToolStripSeparator mnuFieldsSeparator2;
        private System.Windows.Forms.ToolStripMenuItem mnuFieldsEditValue;
        private System.Windows.Forms.ToolStripMenuItem mnuFieldsResetValue;
        private System.Windows.Forms.ToolStripMenuItem mnuFieldsProperties;

        private System.Windows.Forms.ToolStripMenuItem mnuSearch;
        private System.Windows.Forms.ToolStripMenuItem mnuSearchFind;
        private System.Windows.Forms.ToolStripMenuItem mnuSearchFindNext;
        private System.Windows.Forms.ToolStripMenuItem mnuSearchFindPrevious;
        private System.Windows.Forms.ToolStripMenuItem mnuSearchReplace;
        private System.Windows.Forms.ToolStripSeparator mnuSearchSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuSearchGoToField;
        private System.Windows.Forms.ToolStripMenuItem mnuSearchGoToStructure;

        private System.Windows.Forms.ToolStripMenuItem mnuTools;
        private System.Windows.Forms.ToolStripMenuItem mnuToolsValidate;
        private System.Windows.Forms.ToolStripMenuItem mnuToolsCompare;
        private System.Windows.Forms.ToolStripSeparator mnuToolsSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuToolsImport;
        private System.Windows.Forms.ToolStripMenuItem mnuToolsExport;
        private System.Windows.Forms.ToolStripSeparator mnuToolsSeparator2;
        private System.Windows.Forms.ToolStripMenuItem mnuToolsStatistics;

        private System.Windows.Forms.ToolStripMenuItem mnuView;
        private System.Windows.Forms.ToolStripMenuItem mnuViewHierarchy;
        private System.Windows.Forms.ToolStripMenuItem mnuViewInspector;
        private System.Windows.Forms.ToolStripMenuItem mnuViewDiagnostics;
        private System.Windows.Forms.ToolStripSeparator mnuViewSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuViewFieldTypes;
        private System.Windows.Forms.ToolStripMenuItem mnuViewFieldIndices;
        private System.Windows.Forms.ToolStripMenuItem mnuViewHighlightChanges;
        private System.Windows.Forms.ToolStripSeparator mnuViewSeparator2;
        private System.Windows.Forms.ToolStripMenuItem mnuViewResetLayout;

        private System.Windows.Forms.ToolStrip tlsEditor;
        private System.Windows.Forms.ToolStripButton tsbNew;
        private System.Windows.Forms.ToolStripButton tsbOpen;
        private System.Windows.Forms.ToolStripButton tsbSave;
        private System.Windows.Forms.ToolStripButton tsbSaveAs;
        private System.Windows.Forms.ToolStripSeparator tlsSeparator1;
        private System.Windows.Forms.ToolStripButton tsbUndo;
        private System.Windows.Forms.ToolStripButton tsbRedo;
        private System.Windows.Forms.ToolStripSeparator tlsSeparator2;
        private System.Windows.Forms.ToolStripButton tsbAddField;
        private System.Windows.Forms.ToolStripButton tsbAddStructure;
        private System.Windows.Forms.ToolStripButton tsbAddList;
        private System.Windows.Forms.ToolStripButton tsbAddListEntry;
        private System.Windows.Forms.ToolStripButton tsbDelete;
        private System.Windows.Forms.ToolStripSeparator tlsSeparator3;
        private System.Windows.Forms.ToolStripButton tsbFind;
        private System.Windows.Forms.ToolStripButton tsbValidate;
        private System.Windows.Forms.ToolStripButton tsbImport;
        private System.Windows.Forms.ToolStripButton tsbExport;

        private System.Windows.Forms.GroupBox grpResourceInformation;
        private System.Windows.Forms.Label lblResourceName;
        private System.Windows.Forms.TextBox txtResourceName;
        private System.Windows.Forms.Label lblFileType;
        private System.Windows.Forms.ComboBox cboFileType;
        private System.Windows.Forms.Label lblFileVersion;
        private System.Windows.Forms.ComboBox cboFileVersion;
        private System.Windows.Forms.Label lblTargetGame;
        private System.Windows.Forms.ComboBox cboTargetGame;

        private System.Windows.Forms.SplitContainer spcMain;
        private System.Windows.Forms.SplitContainer spcHierarchy;
        private System.Windows.Forms.SplitContainer spcWorkspace;
        private System.Windows.Forms.SplitContainer spcInspector;

        private System.Windows.Forms.Label lblHierarchy;
        private System.Windows.Forms.ToolStrip tlsHierarchy;
        private System.Windows.Forms.ToolStripButton tsbExpandAll;
        private System.Windows.Forms.ToolStripButton tsbCollapseAll;
        private System.Windows.Forms.ToolStripButton tsbRefreshHierarchy;
        private System.Windows.Forms.Panel pnlHierarchyFilter;
        private System.Windows.Forms.Label lblHierarchyFilter;
        private System.Windows.Forms.TextBox txtHierarchyFilter;
        private System.Windows.Forms.Button btnClearHierarchyFilter;
        private System.Windows.Forms.TreeView tvwHierarchy;

        private System.Windows.Forms.Label lblStructureFields;
        private System.Windows.Forms.Panel pnlStructureInformation;
        private System.Windows.Forms.Label lblStructurePath;
        private System.Windows.Forms.TextBox txtStructurePath;
        private System.Windows.Forms.Label lblStructureID;
        private System.Windows.Forms.TextBox txtStructureID;

        private System.Windows.Forms.ListView lvwStructureFields;
        private System.Windows.Forms.ColumnHeader colFieldLabel;
        private System.Windows.Forms.ColumnHeader colFieldType;
        private System.Windows.Forms.ColumnHeader colFieldValue;
        private System.Windows.Forms.ColumnHeader colFieldIndex;
        private System.Windows.Forms.ColumnHeader colFieldStatus;

        private System.Windows.Forms.Label lblInspector;
        private System.Windows.Forms.TabControl tabInspector;
        private System.Windows.Forms.TabPage tpgFieldProperties;
        private System.Windows.Forms.TabPage tpgStructureProperties;
        private System.Windows.Forms.TabPage tpgResourceProperties;
        private System.Windows.Forms.PropertyGrid prgFieldProperties;
        private System.Windows.Forms.PropertyGrid prgStructureProperties;
        private System.Windows.Forms.PropertyGrid prgResourceProperties;

        private System.Windows.Forms.GroupBox grpFieldValue;
        private System.Windows.Forms.Label lblFieldLabel;
        private System.Windows.Forms.TextBox txtFieldLabel;
        private System.Windows.Forms.Label lblFieldType;
        private System.Windows.Forms.ComboBox cboFieldType;

        private System.Windows.Forms.TabControl tabValueEditor;
        private System.Windows.Forms.TabPage tpgScalarValue;
        private System.Windows.Forms.TextBox txtFieldValue;

        private System.Windows.Forms.TabPage tpgLocalisedString;
        private System.Windows.Forms.Panel pnlLocalisedString;
        private System.Windows.Forms.Label lblStringReference;
        private System.Windows.Forms.TextBox txtStringReference;
        private System.Windows.Forms.ListView lvwLocalisedStrings;
        private System.Windows.Forms.ColumnHeader colStringID;
        private System.Windows.Forms.ColumnHeader colStringLanguage;
        private System.Windows.Forms.ColumnHeader colStringGender;
        private System.Windows.Forms.ColumnHeader colStringText;
        private System.Windows.Forms.ToolStrip tlsLocalisedStrings;
        private System.Windows.Forms.ToolStripButton tsbAddString;
        private System.Windows.Forms.ToolStripButton tsbEditString;
        private System.Windows.Forms.ToolStripButton tsbRemoveString;

        private System.Windows.Forms.TabPage tpgBinaryValue;
        private System.Windows.Forms.RichTextBox rtbBinaryValue;
        private System.Windows.Forms.ToolStrip tlsBinaryValue;
        private System.Windows.Forms.ToolStripButton tsbImportBinary;
        private System.Windows.Forms.ToolStripButton tsbExportBinary;
        private System.Windows.Forms.ToolStripButton tsbClearBinary;

        private System.Windows.Forms.Panel pnlValueActions;
        private System.Windows.Forms.Button btnApplyValue;
        private System.Windows.Forms.Button btnRevertValue;

        private System.Windows.Forms.TabControl tabDiagnostics;
        private System.Windows.Forms.TabPage tpgOutput;
        private System.Windows.Forms.TabPage tpgValidation;
        private System.Windows.Forms.TabPage tpgFindResults;
        private System.Windows.Forms.TabPage tpgChangeHistory;
        private System.Windows.Forms.TabPage tpgRawData;

        private System.Windows.Forms.ToolStrip tlsOutput;
        private System.Windows.Forms.ToolStripButton tsbClearOutput;
        private System.Windows.Forms.ToolStripButton tsbCopyOutput;
        private System.Windows.Forms.ToolStripButton tsbSaveOutput;
        private System.Windows.Forms.RichTextBox rtbOutput;

        private System.Windows.Forms.ListView lvwValidation;
        private System.Windows.Forms.ColumnHeader colValidationSeverity;
        private System.Windows.Forms.ColumnHeader colValidationCode;
        private System.Windows.Forms.ColumnHeader colValidationPath;
        private System.Windows.Forms.ColumnHeader colValidationField;
        private System.Windows.Forms.ColumnHeader colValidationDescription;

        private System.Windows.Forms.ListView lvwFindResults;
        private System.Windows.Forms.ColumnHeader colFindPath;
        private System.Windows.Forms.ColumnHeader colFindLabel;
        private System.Windows.Forms.ColumnHeader colFindType;
        private System.Windows.Forms.ColumnHeader colFindValue;

        private System.Windows.Forms.ListView lvwChangeHistory;
        private System.Windows.Forms.ColumnHeader colChangeTime;
        private System.Windows.Forms.ColumnHeader colChangeAction;
        private System.Windows.Forms.ColumnHeader colChangePath;
        private System.Windows.Forms.ColumnHeader colChangeOriginal;
        private System.Windows.Forms.ColumnHeader colChangeCurrent;

        private System.Windows.Forms.RichTextBox rtbRawData;

        private System.Windows.Forms.ContextMenuStrip cmsHierarchy;
        private System.Windows.Forms.ToolStripMenuItem mnuNodeAddField;
        private System.Windows.Forms.ToolStripMenuItem mnuNodeAddStructure;
        private System.Windows.Forms.ToolStripMenuItem mnuNodeAddList;
        private System.Windows.Forms.ToolStripMenuItem mnuNodeAddListEntry;
        private System.Windows.Forms.ToolStripSeparator mnuNodeSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuNodeDuplicate;
        private System.Windows.Forms.ToolStripMenuItem mnuNodeDelete;
        private System.Windows.Forms.ToolStripSeparator mnuNodeSeparator2;
        private System.Windows.Forms.ToolStripMenuItem mnuNodeCut;
        private System.Windows.Forms.ToolStripMenuItem mnuNodeCopy;
        private System.Windows.Forms.ToolStripMenuItem mnuNodePaste;
        private System.Windows.Forms.ToolStripSeparator mnuNodeSeparator3;
        private System.Windows.Forms.ToolStripMenuItem mnuNodeExpand;
        private System.Windows.Forms.ToolStripMenuItem mnuNodeCollapse;
        private System.Windows.Forms.ToolStripMenuItem mnuNodeCopyPath;
        private System.Windows.Forms.ToolStripMenuItem mnuNodeProperties;

        private System.Windows.Forms.ContextMenuStrip cmsFields;
        private System.Windows.Forms.ToolStripMenuItem mnuFieldAdd;
        private System.Windows.Forms.ToolStripMenuItem mnuFieldEdit;
        private System.Windows.Forms.ToolStripMenuItem mnuFieldRename;
        private System.Windows.Forms.ToolStripMenuItem mnuFieldChangeType;
        private System.Windows.Forms.ToolStripSeparator mnuFieldSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuFieldDuplicate;
        private System.Windows.Forms.ToolStripMenuItem mnuFieldDelete;
        private System.Windows.Forms.ToolStripSeparator mnuFieldSeparator2;
        private System.Windows.Forms.ToolStripMenuItem mnuFieldCopyValue;
        private System.Windows.Forms.ToolStripMenuItem mnuFieldPasteValue;
        private System.Windows.Forms.ToolStripMenuItem mnuFieldRevert;
        private System.Windows.Forms.ToolStripMenuItem mnuFieldProperties;

        private System.Windows.Forms.StatusStrip stsEditor;
        private System.Windows.Forms.ToolStripStatusLabel stlStatus;
        private System.Windows.Forms.ToolStripStatusLabel stlStructureCount;
        private System.Windows.Forms.ToolStripStatusLabel stlFieldCount;
        private System.Windows.Forms.ToolStripStatusLabel stlListCount;
        private System.Windows.Forms.ToolStripStatusLabel stlModified;
        private System.Windows.Forms.ToolStripStatusLabel stlAccessMode;
        private System.Windows.Forms.ToolStripProgressBar stpEditorProgress;

        private System.Windows.Forms.OpenFileDialog ofdResource;
        private System.Windows.Forms.SaveFileDialog sfdResource;
        private System.Windows.Forms.OpenFileDialog ofdImport;
        private System.Windows.Forms.SaveFileDialog sfdExport;
        private System.Windows.Forms.OpenFileDialog ofdCompare;
        private System.Windows.Forms.OpenFileDialog ofdBinary;
        private System.Windows.Forms.SaveFileDialog sfdBinary;
        private System.Windows.Forms.SaveFileDialog sfdOutput;

        private System.Windows.Forms.ToolTip ttpEditor;
        private System.Windows.Forms.ErrorProvider erpEditor;
        private System.ComponentModel.BackgroundWorker bgwEditor;
    }
}