namespace OdysseyDesktop.Forms.EditorMenu
{
    partial class Odyssey2DAEditorForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Odyssey2DAEditorForm));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.ofdResource = new System.Windows.Forms.OpenFileDialog();
            this.sfdResource = new System.Windows.Forms.SaveFileDialog();
            this.ofdImport = new System.Windows.Forms.OpenFileDialog();
            this.sfdExport = new System.Windows.Forms.SaveFileDialog();
            this.ofdCompare = new System.Windows.Forms.OpenFileDialog();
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
            this.mnuEditClear = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEditSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuEditSelectAll = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTable = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTableProperties = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTableDefaultValue = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTableSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuTableSortAscending = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTableSortDescending = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTableSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuTableClear = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuRows = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuRowsAdd = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuRowsInsert = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuRowsDuplicate = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuRowsDelete = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuRowsSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuRowsMoveUp = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuRowsMoveDown = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuRowsSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuRowsEditLabel = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuRowsRenumber = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuColumns = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuColumnsAdd = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuColumnsInsert = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuColumnsRename = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuColumnsDuplicate = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuColumnsDelete = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuColumnsSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuColumnsMoveLeft = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuColumnsMoveRight = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuColumnsSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuColumnsAutoSize = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSearch = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSearchFind = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSearchFindNext = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSearchFindPrevious = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSearchReplace = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSearchSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuSearchGoToRow = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSearchGoToColumn = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTools = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuToolsValidate = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuToolsCompare = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuToolsSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuToolsImport = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuToolsExport = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuToolsSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuToolsStatistics = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuView = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuViewInspector = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuViewDiagnostics = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuViewCellEditor = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuViewSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuViewRowHeaders = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuViewGridLines = new System.Windows.Forms.ToolStripMenuItem();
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
            this.tsbAddRow = new System.Windows.Forms.ToolStripButton();
            this.tsbDeleteRow = new System.Windows.Forms.ToolStripButton();
            this.tsbAddColumn = new System.Windows.Forms.ToolStripButton();
            this.tsbDeleteColumn = new System.Windows.Forms.ToolStripButton();
            this.tlsSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbFind = new System.Windows.Forms.ToolStripButton();
            this.tsbReplace = new System.Windows.Forms.ToolStripButton();
            this.tlsSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbValidate = new System.Windows.Forms.ToolStripButton();
            this.tsbImport = new System.Windows.Forms.ToolStripButton();
            this.tsbExport = new System.Windows.Forms.ToolStripButton();
            this.grpResourceInformation = new System.Windows.Forms.GroupBox();
            this.lblResourceName = new System.Windows.Forms.Label();
            this.txtResourceName = new System.Windows.Forms.TextBox();
            this.lblTargetGame = new System.Windows.Forms.Label();
            this.cboTargetGame = new System.Windows.Forms.ComboBox();
            this.lblResourceFormat = new System.Windows.Forms.Label();
            this.cboResourceFormat = new System.Windows.Forms.ComboBox();
            this.lblDefaultValue = new System.Windows.Forms.Label();
            this.txtDefaultValue = new System.Windows.Forms.TextBox();
            this.spcMain = new System.Windows.Forms.SplitContainer();
            this.spcEditor = new System.Windows.Forms.SplitContainer();
            this.dgvTable = new System.Windows.Forms.DataGridView();
            this.colRowLabel = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cmsCells = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuCellCut = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCellCopy = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCellPaste = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCellSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuCellClear = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCellSetMissing = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCellSetDefault = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCellSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuCellFillSelection = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCellRevert = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCellProperties = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlCellEditor = new System.Windows.Forms.Panel();
            this.lblCellAddress = new System.Windows.Forms.Label();
            this.txtCellAddress = new System.Windows.Forms.TextBox();
            this.txtCellValue = new System.Windows.Forms.TextBox();
            this.btnApplyCell = new System.Windows.Forms.Button();
            this.tabInspector = new System.Windows.Forms.TabControl();
            this.tpgTableProperties = new System.Windows.Forms.TabPage();
            this.prgTableProperties = new System.Windows.Forms.PropertyGrid();
            this.tpgColumnProperties = new System.Windows.Forms.TabPage();
            this.prgColumnProperties = new System.Windows.Forms.PropertyGrid();
            this.tpgCellProperties = new System.Windows.Forms.TabPage();
            this.prgCellProperties = new System.Windows.Forms.PropertyGrid();
            this.tpgStatistics = new System.Windows.Forms.TabPage();
            this.lvwStatistics = new System.Windows.Forms.ListView();
            this.colStatisticName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colStatisticValue = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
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
            this.colValidationRow = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colValidationColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colValidationDescription = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tpgFindResults = new System.Windows.Forms.TabPage();
            this.lvwFindResults = new System.Windows.Forms.ListView();
            this.colFindRow = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colFindColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colFindValue = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colFindMatch = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tpgChangeHistory = new System.Windows.Forms.TabPage();
            this.lvwChangeHistory = new System.Windows.Forms.ListView();
            this.colChangeTime = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colChangeAction = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colChangeRow = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colChangeColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colChangeOriginal = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colChangeCurrent = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cmsRows = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuRowAdd = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuRowInsert = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuRowDuplicate = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuRowDelete = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuRowSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuRowMoveUp = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuRowMoveDown = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuRowEditLabel = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuRowCopy = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsColumns = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuColumnAdd = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuColumnInsert = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuColumnRename = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuColumnDuplicate = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuColumnDelete = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuColumnSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuColumnMoveLeft = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuColumnMoveRight = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuColumnAutoSize = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuColumnProperties = new System.Windows.Forms.ToolStripMenuItem();
            this.stsEditor = new System.Windows.Forms.StatusStrip();
            this.stlStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlRowCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlColumnCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlSelectionCount = new System.Windows.Forms.ToolStripStatusLabel();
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
            ((System.ComponentModel.ISupportInitialize)(this.spcEditor)).BeginInit();
            this.spcEditor.Panel1.SuspendLayout();
            this.spcEditor.Panel2.SuspendLayout();
            this.spcEditor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTable)).BeginInit();
            this.cmsCells.SuspendLayout();
            this.pnlCellEditor.SuspendLayout();
            this.tabInspector.SuspendLayout();
            this.tpgTableProperties.SuspendLayout();
            this.tpgColumnProperties.SuspendLayout();
            this.tpgCellProperties.SuspendLayout();
            this.tpgStatistics.SuspendLayout();
            this.tabDiagnostics.SuspendLayout();
            this.tpgOutput.SuspendLayout();
            this.tlsOutput.SuspendLayout();
            this.tpgValidation.SuspendLayout();
            this.tpgFindResults.SuspendLayout();
            this.tpgChangeHistory.SuspendLayout();
            this.cmsRows.SuspendLayout();
            this.cmsColumns.SuspendLayout();
            this.stsEditor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.erpEditor)).BeginInit();
            this.SuspendLayout();
            // 
            // ofdResource
            // 
            this.ofdResource.DefaultExt = "2da";
            this.ofdResource.Filter = "Two-Dimensional Array Resources (*.2da)|*.2da|All Files (*.*)|*.*";
            this.ofdResource.RestoreDirectory = true;
            this.ofdResource.Title = "Open 2DA Resource";
            // 
            // sfdResource
            // 
            this.sfdResource.DefaultExt = "2da";
            this.sfdResource.Filter = "Two-Dimensional Array Resources (*.2da)|*.2da";
            this.sfdResource.RestoreDirectory = true;
            this.sfdResource.Title = "Save 2DA Resource";
            // 
            // ofdImport
            // 
            this.ofdImport.Filter = resources.GetString("ofdImport.Filter");
            this.ofdImport.RestoreDirectory = true;
            this.ofdImport.Title = "Import Table Data";
            // 
            // sfdExport
            // 
            this.sfdExport.DefaultExt = "csv";
            this.sfdExport.Filter = "Comma-Separated Values (*.csv)|*.csv|Tab-Separated Values (*.tsv)|*.tsv|XML Docum" +
    "ents (*.xml)|*.xml|JSON Documents (*.json)|*.json|Text Documents (*.txt)|*.txt";
            this.sfdExport.RestoreDirectory = true;
            this.sfdExport.Title = "Export 2DA Table";
            // 
            // ofdCompare
            // 
            this.ofdCompare.Filter = "Two-Dimensional Array Resources (*.2da)|*.2da|All Files (*.*)|*.*";
            this.ofdCompare.RestoreDirectory = true;
            this.ofdCompare.Title = "Select 2DA Resource for Comparison";
            // 
            // sfdOutput
            // 
            this.sfdOutput.DefaultExt = "log";
            this.sfdOutput.FileName = "Odyssey2DAEditor";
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
            this.pnlHeader.Size = new System.Drawing.Size(1044, 65);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(52)))), ((int)(((byte)(75)))));
            this.lblTitle.Location = new System.Drawing.Point(12, 6);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(225, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "2DA Resource Editor";
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblDescription.Location = new System.Drawing.Point(15, 40);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(367, 13);
            this.lblDescription.TabIndex = 1;
            this.lblDescription.Text = "Create, inspect and modify Odyssey Engine two-dimensional array resources.";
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
            this.mnuTable,
            this.mnuRows,
            this.mnuColumns,
            this.mnuSearch,
            this.mnuTools,
            this.mnuView});
            this.mnuEditor.Location = new System.Drawing.Point(0, 65);
            this.mnuEditor.Name = "mnuEditor";
            this.mnuEditor.Size = new System.Drawing.Size(1044, 24);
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
            this.mnuFileNew.Size = new System.Drawing.Size(195, 22);
            this.mnuFileNew.Text = "&New Table";
            // 
            // mnuFileOpen
            // 
            this.mnuFileOpen.Name = "mnuFileOpen";
            this.mnuFileOpen.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O)));
            this.mnuFileOpen.Size = new System.Drawing.Size(195, 22);
            this.mnuFileOpen.Text = "&Open Table...";
            // 
            // mnuFileSeparator1
            // 
            this.mnuFileSeparator1.Name = "mnuFileSeparator1";
            this.mnuFileSeparator1.Size = new System.Drawing.Size(192, 6);
            // 
            // mnuFileSave
            // 
            this.mnuFileSave.Name = "mnuFileSave";
            this.mnuFileSave.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
            this.mnuFileSave.Size = new System.Drawing.Size(195, 22);
            this.mnuFileSave.Text = "&Save";
            // 
            // mnuFileSaveAs
            // 
            this.mnuFileSaveAs.Name = "mnuFileSaveAs";
            this.mnuFileSaveAs.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
            | System.Windows.Forms.Keys.S)));
            this.mnuFileSaveAs.Size = new System.Drawing.Size(195, 22);
            this.mnuFileSaveAs.Text = "Save &As...";
            // 
            // mnuFileReload
            // 
            this.mnuFileReload.Name = "mnuFileReload";
            this.mnuFileReload.Size = new System.Drawing.Size(195, 22);
            this.mnuFileReload.Text = "Reload Resource";
            // 
            // mnuFileSeparator2
            // 
            this.mnuFileSeparator2.Name = "mnuFileSeparator2";
            this.mnuFileSeparator2.Size = new System.Drawing.Size(192, 6);
            // 
            // mnuFileClose
            // 
            this.mnuFileClose.Name = "mnuFileClose";
            this.mnuFileClose.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.W)));
            this.mnuFileClose.Size = new System.Drawing.Size(195, 22);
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
            this.mnuEditClear,
            this.mnuEditSeparator2,
            this.mnuEditSelectAll});
            this.mnuEdit.Name = "mnuEdit";
            this.mnuEdit.Size = new System.Drawing.Size(39, 20);
            this.mnuEdit.Text = "&Edit";
            // 
            // mnuEditUndo
            // 
            this.mnuEditUndo.Name = "mnuEditUndo";
            this.mnuEditUndo.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Z)));
            this.mnuEditUndo.Size = new System.Drawing.Size(176, 22);
            this.mnuEditUndo.Text = "&Undo";
            // 
            // mnuEditRedo
            // 
            this.mnuEditRedo.Name = "mnuEditRedo";
            this.mnuEditRedo.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Y)));
            this.mnuEditRedo.Size = new System.Drawing.Size(176, 22);
            this.mnuEditRedo.Text = "&Redo";
            // 
            // mnuEditSeparator1
            // 
            this.mnuEditSeparator1.Name = "mnuEditSeparator1";
            this.mnuEditSeparator1.Size = new System.Drawing.Size(173, 6);
            // 
            // mnuEditCut
            // 
            this.mnuEditCut.Name = "mnuEditCut";
            this.mnuEditCut.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.X)));
            this.mnuEditCut.Size = new System.Drawing.Size(176, 22);
            this.mnuEditCut.Text = "Cu&t";
            // 
            // mnuEditCopy
            // 
            this.mnuEditCopy.Name = "mnuEditCopy";
            this.mnuEditCopy.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.C)));
            this.mnuEditCopy.Size = new System.Drawing.Size(176, 22);
            this.mnuEditCopy.Text = "&Copy";
            // 
            // mnuEditPaste
            // 
            this.mnuEditPaste.Name = "mnuEditPaste";
            this.mnuEditPaste.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.V)));
            this.mnuEditPaste.Size = new System.Drawing.Size(176, 22);
            this.mnuEditPaste.Text = "&Paste";
            // 
            // mnuEditClear
            // 
            this.mnuEditClear.Name = "mnuEditClear";
            this.mnuEditClear.Size = new System.Drawing.Size(176, 22);
            this.mnuEditClear.Text = "Clear Selected Cells";
            // 
            // mnuEditSeparator2
            // 
            this.mnuEditSeparator2.Name = "mnuEditSeparator2";
            this.mnuEditSeparator2.Size = new System.Drawing.Size(173, 6);
            // 
            // mnuEditSelectAll
            // 
            this.mnuEditSelectAll.Name = "mnuEditSelectAll";
            this.mnuEditSelectAll.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.A)));
            this.mnuEditSelectAll.Size = new System.Drawing.Size(176, 22);
            this.mnuEditSelectAll.Text = "Select &All";
            // 
            // mnuTable
            // 
            this.mnuTable.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuTableProperties,
            this.mnuTableDefaultValue,
            this.mnuTableSeparator1,
            this.mnuTableSortAscending,
            this.mnuTableSortDescending,
            this.mnuTableSeparator2,
            this.mnuTableClear});
            this.mnuTable.Name = "mnuTable";
            this.mnuTable.Size = new System.Drawing.Size(46, 20);
            this.mnuTable.Text = "&Table";
            // 
            // mnuTableProperties
            // 
            this.mnuTableProperties.Name = "mnuTableProperties";
            this.mnuTableProperties.Size = new System.Drawing.Size(171, 22);
            this.mnuTableProperties.Text = "Table Properties";
            // 
            // mnuTableDefaultValue
            // 
            this.mnuTableDefaultValue.Name = "mnuTableDefaultValue";
            this.mnuTableDefaultValue.Size = new System.Drawing.Size(171, 22);
            this.mnuTableDefaultValue.Text = "Set Default Value...";
            // 
            // mnuTableSeparator1
            // 
            this.mnuTableSeparator1.Name = "mnuTableSeparator1";
            this.mnuTableSeparator1.Size = new System.Drawing.Size(168, 6);
            // 
            // mnuTableSortAscending
            // 
            this.mnuTableSortAscending.Name = "mnuTableSortAscending";
            this.mnuTableSortAscending.Size = new System.Drawing.Size(171, 22);
            this.mnuTableSortAscending.Text = "Sort Ascending";
            // 
            // mnuTableSortDescending
            // 
            this.mnuTableSortDescending.Name = "mnuTableSortDescending";
            this.mnuTableSortDescending.Size = new System.Drawing.Size(171, 22);
            this.mnuTableSortDescending.Text = "Sort Descending";
            // 
            // mnuTableSeparator2
            // 
            this.mnuTableSeparator2.Name = "mnuTableSeparator2";
            this.mnuTableSeparator2.Size = new System.Drawing.Size(168, 6);
            // 
            // mnuTableClear
            // 
            this.mnuTableClear.Name = "mnuTableClear";
            this.mnuTableClear.Size = new System.Drawing.Size(171, 22);
            this.mnuTableClear.Text = "Clear Table...";
            // 
            // mnuRows
            // 
            this.mnuRows.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuRowsAdd,
            this.mnuRowsInsert,
            this.mnuRowsDuplicate,
            this.mnuRowsDelete,
            this.mnuRowsSeparator1,
            this.mnuRowsMoveUp,
            this.mnuRowsMoveDown,
            this.mnuRowsSeparator2,
            this.mnuRowsEditLabel,
            this.mnuRowsRenumber});
            this.mnuRows.Name = "mnuRows";
            this.mnuRows.Size = new System.Drawing.Size(47, 20);
            this.mnuRows.Text = "&Rows";
            // 
            // mnuRowsAdd
            // 
            this.mnuRowsAdd.Name = "mnuRowsAdd";
            this.mnuRowsAdd.Size = new System.Drawing.Size(200, 22);
            this.mnuRowsAdd.Text = "Add Row";
            // 
            // mnuRowsInsert
            // 
            this.mnuRowsInsert.Name = "mnuRowsInsert";
            this.mnuRowsInsert.Size = new System.Drawing.Size(200, 22);
            this.mnuRowsInsert.Text = "Insert Row";
            // 
            // mnuRowsDuplicate
            // 
            this.mnuRowsDuplicate.Name = "mnuRowsDuplicate";
            this.mnuRowsDuplicate.Size = new System.Drawing.Size(200, 22);
            this.mnuRowsDuplicate.Text = "Duplicate Row";
            // 
            // mnuRowsDelete
            // 
            this.mnuRowsDelete.Name = "mnuRowsDelete";
            this.mnuRowsDelete.Size = new System.Drawing.Size(200, 22);
            this.mnuRowsDelete.Text = "Delete Selected Rows";
            // 
            // mnuRowsSeparator1
            // 
            this.mnuRowsSeparator1.Name = "mnuRowsSeparator1";
            this.mnuRowsSeparator1.Size = new System.Drawing.Size(197, 6);
            // 
            // mnuRowsMoveUp
            // 
            this.mnuRowsMoveUp.Name = "mnuRowsMoveUp";
            this.mnuRowsMoveUp.Size = new System.Drawing.Size(200, 22);
            this.mnuRowsMoveUp.Text = "Move Row Up";
            // 
            // mnuRowsMoveDown
            // 
            this.mnuRowsMoveDown.Name = "mnuRowsMoveDown";
            this.mnuRowsMoveDown.Size = new System.Drawing.Size(200, 22);
            this.mnuRowsMoveDown.Text = "Move Row Down";
            // 
            // mnuRowsSeparator2
            // 
            this.mnuRowsSeparator2.Name = "mnuRowsSeparator2";
            this.mnuRowsSeparator2.Size = new System.Drawing.Size(197, 6);
            // 
            // mnuRowsEditLabel
            // 
            this.mnuRowsEditLabel.Name = "mnuRowsEditLabel";
            this.mnuRowsEditLabel.Size = new System.Drawing.Size(200, 22);
            this.mnuRowsEditLabel.Text = "Edit Row Label...";
            // 
            // mnuRowsRenumber
            // 
            this.mnuRowsRenumber.Name = "mnuRowsRenumber";
            this.mnuRowsRenumber.Size = new System.Drawing.Size(200, 22);
            this.mnuRowsRenumber.Text = "Renumber Row Labels...";
            // 
            // mnuColumns
            // 
            this.mnuColumns.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuColumnsAdd,
            this.mnuColumnsInsert,
            this.mnuColumnsRename,
            this.mnuColumnsDuplicate,
            this.mnuColumnsDelete,
            this.mnuColumnsSeparator1,
            this.mnuColumnsMoveLeft,
            this.mnuColumnsMoveRight,
            this.mnuColumnsSeparator2,
            this.mnuColumnsAutoSize});
            this.mnuColumns.Name = "mnuColumns";
            this.mnuColumns.Size = new System.Drawing.Size(67, 20);
            this.mnuColumns.Text = "&Columns";
            // 
            // mnuColumnsAdd
            // 
            this.mnuColumnsAdd.Name = "mnuColumnsAdd";
            this.mnuColumnsAdd.Size = new System.Drawing.Size(205, 22);
            this.mnuColumnsAdd.Text = "Add Column...";
            // 
            // mnuColumnsInsert
            // 
            this.mnuColumnsInsert.Name = "mnuColumnsInsert";
            this.mnuColumnsInsert.Size = new System.Drawing.Size(205, 22);
            this.mnuColumnsInsert.Text = "Insert Column...";
            // 
            // mnuColumnsRename
            // 
            this.mnuColumnsRename.Name = "mnuColumnsRename";
            this.mnuColumnsRename.Size = new System.Drawing.Size(205, 22);
            this.mnuColumnsRename.Text = "Rename Column...";
            // 
            // mnuColumnsDuplicate
            // 
            this.mnuColumnsDuplicate.Name = "mnuColumnsDuplicate";
            this.mnuColumnsDuplicate.Size = new System.Drawing.Size(205, 22);
            this.mnuColumnsDuplicate.Text = "Duplicate Column...";
            // 
            // mnuColumnsDelete
            // 
            this.mnuColumnsDelete.Name = "mnuColumnsDelete";
            this.mnuColumnsDelete.Size = new System.Drawing.Size(205, 22);
            this.mnuColumnsDelete.Text = "Delete Selected Columns";
            // 
            // mnuColumnsSeparator1
            // 
            this.mnuColumnsSeparator1.Name = "mnuColumnsSeparator1";
            this.mnuColumnsSeparator1.Size = new System.Drawing.Size(202, 6);
            // 
            // mnuColumnsMoveLeft
            // 
            this.mnuColumnsMoveLeft.Name = "mnuColumnsMoveLeft";
            this.mnuColumnsMoveLeft.Size = new System.Drawing.Size(205, 22);
            this.mnuColumnsMoveLeft.Text = "Move Column Left";
            // 
            // mnuColumnsMoveRight
            // 
            this.mnuColumnsMoveRight.Name = "mnuColumnsMoveRight";
            this.mnuColumnsMoveRight.Size = new System.Drawing.Size(205, 22);
            this.mnuColumnsMoveRight.Text = "Move Column Right";
            // 
            // mnuColumnsSeparator2
            // 
            this.mnuColumnsSeparator2.Name = "mnuColumnsSeparator2";
            this.mnuColumnsSeparator2.Size = new System.Drawing.Size(202, 6);
            // 
            // mnuColumnsAutoSize
            // 
            this.mnuColumnsAutoSize.Name = "mnuColumnsAutoSize";
            this.mnuColumnsAutoSize.Size = new System.Drawing.Size(205, 22);
            this.mnuColumnsAutoSize.Text = "Auto Size Columns";
            // 
            // mnuSearch
            // 
            this.mnuSearch.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuSearchFind,
            this.mnuSearchFindNext,
            this.mnuSearchFindPrevious,
            this.mnuSearchReplace,
            this.mnuSearchSeparator1,
            this.mnuSearchGoToRow,
            this.mnuSearchGoToColumn});
            this.mnuSearch.Name = "mnuSearch";
            this.mnuSearch.Size = new System.Drawing.Size(54, 20);
            this.mnuSearch.Text = "&Search";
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
            // mnuSearchGoToRow
            // 
            this.mnuSearchGoToRow.Name = "mnuSearchGoToRow";
            this.mnuSearchGoToRow.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.G)));
            this.mnuSearchGoToRow.Size = new System.Drawing.Size(196, 22);
            this.mnuSearchGoToRow.Text = "Go to Row...";
            // 
            // mnuSearchGoToColumn
            // 
            this.mnuSearchGoToColumn.Name = "mnuSearchGoToColumn";
            this.mnuSearchGoToColumn.Size = new System.Drawing.Size(196, 22);
            this.mnuSearchGoToColumn.Text = "Go to Column...";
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
            this.mnuTools.Text = "T&ools";
            // 
            // mnuToolsValidate
            // 
            this.mnuToolsValidate.Name = "mnuToolsValidate";
            this.mnuToolsValidate.Size = new System.Drawing.Size(167, 22);
            this.mnuToolsValidate.Text = "Validate Table";
            // 
            // mnuToolsCompare
            // 
            this.mnuToolsCompare.Name = "mnuToolsCompare";
            this.mnuToolsCompare.Size = new System.Drawing.Size(167, 22);
            this.mnuToolsCompare.Text = "Compare Tables...";
            // 
            // mnuToolsSeparator1
            // 
            this.mnuToolsSeparator1.Name = "mnuToolsSeparator1";
            this.mnuToolsSeparator1.Size = new System.Drawing.Size(164, 6);
            // 
            // mnuToolsImport
            // 
            this.mnuToolsImport.Name = "mnuToolsImport";
            this.mnuToolsImport.Size = new System.Drawing.Size(167, 22);
            this.mnuToolsImport.Text = "Import Table...";
            // 
            // mnuToolsExport
            // 
            this.mnuToolsExport.Name = "mnuToolsExport";
            this.mnuToolsExport.Size = new System.Drawing.Size(167, 22);
            this.mnuToolsExport.Text = "Export Table...";
            // 
            // mnuToolsSeparator2
            // 
            this.mnuToolsSeparator2.Name = "mnuToolsSeparator2";
            this.mnuToolsSeparator2.Size = new System.Drawing.Size(164, 6);
            // 
            // mnuToolsStatistics
            // 
            this.mnuToolsStatistics.Name = "mnuToolsStatistics";
            this.mnuToolsStatistics.Size = new System.Drawing.Size(167, 22);
            this.mnuToolsStatistics.Text = "Table Statistics";
            // 
            // mnuView
            // 
            this.mnuView.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuViewInspector,
            this.mnuViewDiagnostics,
            this.mnuViewCellEditor,
            this.mnuViewSeparator1,
            this.mnuViewRowHeaders,
            this.mnuViewGridLines,
            this.mnuViewHighlightChanges,
            this.mnuViewSeparator2,
            this.mnuViewResetLayout});
            this.mnuView.Name = "mnuView";
            this.mnuView.Size = new System.Drawing.Size(44, 20);
            this.mnuView.Text = "&View";
            // 
            // mnuViewInspector
            // 
            this.mnuViewInspector.Checked = true;
            this.mnuViewInspector.CheckOnClick = true;
            this.mnuViewInspector.CheckState = System.Windows.Forms.CheckState.Checked;
            this.mnuViewInspector.Name = "mnuViewInspector";
            this.mnuViewInspector.Size = new System.Drawing.Size(203, 22);
            this.mnuViewInspector.Text = "Resource Inspector";
            // 
            // mnuViewDiagnostics
            // 
            this.mnuViewDiagnostics.Checked = true;
            this.mnuViewDiagnostics.CheckOnClick = true;
            this.mnuViewDiagnostics.CheckState = System.Windows.Forms.CheckState.Checked;
            this.mnuViewDiagnostics.Name = "mnuViewDiagnostics";
            this.mnuViewDiagnostics.Size = new System.Drawing.Size(203, 22);
            this.mnuViewDiagnostics.Text = "Diagnostics";
            // 
            // mnuViewCellEditor
            // 
            this.mnuViewCellEditor.Checked = true;
            this.mnuViewCellEditor.CheckOnClick = true;
            this.mnuViewCellEditor.CheckState = System.Windows.Forms.CheckState.Checked;
            this.mnuViewCellEditor.Name = "mnuViewCellEditor";
            this.mnuViewCellEditor.Size = new System.Drawing.Size(203, 22);
            this.mnuViewCellEditor.Text = "Cell Editor";
            // 
            // mnuViewSeparator1
            // 
            this.mnuViewSeparator1.Name = "mnuViewSeparator1";
            this.mnuViewSeparator1.Size = new System.Drawing.Size(200, 6);
            // 
            // mnuViewRowHeaders
            // 
            this.mnuViewRowHeaders.Checked = true;
            this.mnuViewRowHeaders.CheckOnClick = true;
            this.mnuViewRowHeaders.CheckState = System.Windows.Forms.CheckState.Checked;
            this.mnuViewRowHeaders.Name = "mnuViewRowHeaders";
            this.mnuViewRowHeaders.Size = new System.Drawing.Size(203, 22);
            this.mnuViewRowHeaders.Text = "Row Headers";
            // 
            // mnuViewGridLines
            // 
            this.mnuViewGridLines.Checked = true;
            this.mnuViewGridLines.CheckOnClick = true;
            this.mnuViewGridLines.CheckState = System.Windows.Forms.CheckState.Checked;
            this.mnuViewGridLines.Name = "mnuViewGridLines";
            this.mnuViewGridLines.Size = new System.Drawing.Size(203, 22);
            this.mnuViewGridLines.Text = "Grid Lines";
            // 
            // mnuViewHighlightChanges
            // 
            this.mnuViewHighlightChanges.Checked = true;
            this.mnuViewHighlightChanges.CheckOnClick = true;
            this.mnuViewHighlightChanges.CheckState = System.Windows.Forms.CheckState.Checked;
            this.mnuViewHighlightChanges.Name = "mnuViewHighlightChanges";
            this.mnuViewHighlightChanges.Size = new System.Drawing.Size(203, 22);
            this.mnuViewHighlightChanges.Text = "Highlight Modified Cells";
            // 
            // mnuViewSeparator2
            // 
            this.mnuViewSeparator2.Name = "mnuViewSeparator2";
            this.mnuViewSeparator2.Size = new System.Drawing.Size(200, 6);
            // 
            // mnuViewResetLayout
            // 
            this.mnuViewResetLayout.Name = "mnuViewResetLayout";
            this.mnuViewResetLayout.Size = new System.Drawing.Size(203, 22);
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
            this.tsbAddRow,
            this.tsbDeleteRow,
            this.tsbAddColumn,
            this.tsbDeleteColumn,
            this.tlsSeparator3,
            this.tsbFind,
            this.tsbReplace,
            this.tlsSeparator4,
            this.tsbValidate,
            this.tsbImport,
            this.tsbExport});
            this.tlsEditor.Location = new System.Drawing.Point(0, 89);
            this.tlsEditor.Name = "tlsEditor";
            this.tlsEditor.Size = new System.Drawing.Size(1044, 28);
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
            // tsbAddRow
            // 
            this.tsbAddRow.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbAddRow.Name = "tsbAddRow";
            this.tsbAddRow.Size = new System.Drawing.Size(59, 25);
            this.tsbAddRow.Text = "Add Row";
            // 
            // tsbDeleteRow
            // 
            this.tsbDeleteRow.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbDeleteRow.Name = "tsbDeleteRow";
            this.tsbDeleteRow.Size = new System.Drawing.Size(70, 25);
            this.tsbDeleteRow.Text = "Delete Row";
            // 
            // tsbAddColumn
            // 
            this.tsbAddColumn.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbAddColumn.Name = "tsbAddColumn";
            this.tsbAddColumn.Size = new System.Drawing.Size(79, 25);
            this.tsbAddColumn.Text = "Add Column";
            // 
            // tsbDeleteColumn
            // 
            this.tsbDeleteColumn.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbDeleteColumn.Name = "tsbDeleteColumn";
            this.tsbDeleteColumn.Size = new System.Drawing.Size(90, 25);
            this.tsbDeleteColumn.Text = "Delete Column";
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
            // tsbReplace
            // 
            this.tsbReplace.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbReplace.Name = "tsbReplace";
            this.tsbReplace.Size = new System.Drawing.Size(52, 25);
            this.tsbReplace.Text = "Replace";
            // 
            // tlsSeparator4
            // 
            this.tlsSeparator4.Name = "tlsSeparator4";
            this.tlsSeparator4.Size = new System.Drawing.Size(6, 28);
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
            this.grpResourceInformation.Controls.Add(this.lblTargetGame);
            this.grpResourceInformation.Controls.Add(this.cboTargetGame);
            this.grpResourceInformation.Controls.Add(this.lblResourceFormat);
            this.grpResourceInformation.Controls.Add(this.cboResourceFormat);
            this.grpResourceInformation.Controls.Add(this.lblDefaultValue);
            this.grpResourceInformation.Controls.Add(this.txtDefaultValue);
            this.grpResourceInformation.Location = new System.Drawing.Point(12, 125);
            this.grpResourceInformation.Name = "grpResourceInformation";
            this.grpResourceInformation.Size = new System.Drawing.Size(1020, 62);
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
            this.ttpEditor.SetToolTip(this.txtResourceName, "The name of the currently loaded 2DA resource.");
            // 
            // lblTargetGame
            // 
            this.lblTargetGame.AutoSize = true;
            this.lblTargetGame.Location = new System.Drawing.Point(324, 28);
            this.lblTargetGame.Name = "lblTargetGame";
            this.lblTargetGame.Size = new System.Drawing.Size(38, 13);
            this.lblTargetGame.TabIndex = 1;
            this.lblTargetGame.Text = "Game:";
            // 
            // cboTargetGame
            // 
            this.cboTargetGame.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTargetGame.FormattingEnabled = true;
            this.cboTargetGame.Items.AddRange(new object[] {
            "Automatic / Unspecified",
            "Knights of the Old Republic",
            "Knights of the Old Republic II"});
            this.cboTargetGame.Location = new System.Drawing.Point(370, 24);
            this.cboTargetGame.Name = "cboTargetGame";
            this.cboTargetGame.Size = new System.Drawing.Size(250, 21);
            this.cboTargetGame.TabIndex = 1;
            this.ttpEditor.SetToolTip(this.cboTargetGame, "Select the target game for compatibility validation.");
            // 
            // lblResourceFormat
            // 
            this.lblResourceFormat.AutoSize = true;
            this.lblResourceFormat.Location = new System.Drawing.Point(636, 28);
            this.lblResourceFormat.Name = "lblResourceFormat";
            this.lblResourceFormat.Size = new System.Drawing.Size(42, 13);
            this.lblResourceFormat.TabIndex = 2;
            this.lblResourceFormat.Text = "Format:";
            // 
            // cboResourceFormat
            // 
            this.cboResourceFormat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboResourceFormat.FormattingEnabled = true;
            this.cboResourceFormat.Items.AddRange(new object[] {
            "Automatic Detection",
            "2DA V2.0 (Text)",
            "2DA V2.b (Binary)"});
            this.cboResourceFormat.Location = new System.Drawing.Point(688, 24);
            this.cboResourceFormat.Name = "cboResourceFormat";
            this.cboResourceFormat.Size = new System.Drawing.Size(170, 21);
            this.cboResourceFormat.TabIndex = 2;
            this.ttpEditor.SetToolTip(this.cboResourceFormat, "Select the resource format used when saving.");
            // 
            // lblDefaultValue
            // 
            this.lblDefaultValue.AutoSize = true;
            this.lblDefaultValue.Location = new System.Drawing.Point(874, 28);
            this.lblDefaultValue.Name = "lblDefaultValue";
            this.lblDefaultValue.Size = new System.Drawing.Size(44, 13);
            this.lblDefaultValue.TabIndex = 3;
            this.lblDefaultValue.Text = "Default:";
            // 
            // txtDefaultValue
            // 
            this.txtDefaultValue.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDefaultValue.Location = new System.Drawing.Point(930, 25);
            this.txtDefaultValue.Name = "txtDefaultValue";
            this.txtDefaultValue.Size = new System.Drawing.Size(76, 20);
            this.txtDefaultValue.TabIndex = 3;
            this.ttpEditor.SetToolTip(this.txtDefaultValue, "The table default value, where supported by its format.");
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
            this.spcMain.Panel1.Controls.Add(this.spcEditor);
            this.spcMain.Panel1MinSize = 140;
            // 
            // spcMain.Panel2
            // 
            this.spcMain.Panel2.Controls.Add(this.tabDiagnostics);
            this.spcMain.Panel2MinSize = 70;
            this.spcMain.Size = new System.Drawing.Size(1020, 491);
            this.spcMain.SplitterDistance = 365;
            this.spcMain.SplitterWidth = 6;
            this.spcMain.TabIndex = 4;
            // 
            // spcEditor
            // 
            this.spcEditor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spcEditor.Location = new System.Drawing.Point(0, 0);
            this.spcEditor.Name = "spcEditor";
            // 
            // spcEditor.Panel1
            // 
            this.spcEditor.Panel1.Controls.Add(this.dgvTable);
            this.spcEditor.Panel1.Controls.Add(this.pnlCellEditor);
            this.spcEditor.Panel1MinSize = 400;
            // 
            // spcEditor.Panel2
            // 
            this.spcEditor.Panel2.Controls.Add(this.tabInspector);
            this.spcEditor.Panel2.Controls.Add(this.lblInspector);
            this.spcEditor.Panel2MinSize = 180;
            this.spcEditor.Size = new System.Drawing.Size(1020, 365);
            this.spcEditor.SplitterDistance = 787;
            this.spcEditor.SplitterWidth = 6;
            this.spcEditor.TabIndex = 0;
            // 
            // dgvTable
            // 
            this.dgvTable.AllowUserToAddRows = false;
            this.dgvTable.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(249)))), ((int)(((byte)(252)))));
            this.dgvTable.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvTable.BackgroundColor = System.Drawing.Color.White;
            this.dgvTable.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.EnableWithoutHeaderText;
            this.dgvTable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTable.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colRowLabel});
            this.dgvTable.ContextMenuStrip = this.cmsCells;
            this.dgvTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTable.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.dgvTable.Location = new System.Drawing.Point(0, 34);
            this.dgvTable.Name = "dgvTable";
            this.dgvTable.RowHeadersWidth = 55;
            this.dgvTable.RowTemplate.Height = 23;
            this.dgvTable.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgvTable.Size = new System.Drawing.Size(787, 331);
            this.dgvTable.TabIndex = 1;
            // 
            // colRowLabel
            // 
            this.colRowLabel.Frozen = true;
            this.colRowLabel.HeaderText = "Row Label";
            this.colRowLabel.MinimumWidth = 60;
            this.colRowLabel.Name = "colRowLabel";
            this.colRowLabel.ReadOnly = true;
            this.colRowLabel.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colRowLabel.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colRowLabel.Width = 85;
            // 
            // cmsCells
            // 
            this.cmsCells.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuCellCut,
            this.mnuCellCopy,
            this.mnuCellPaste,
            this.mnuCellSeparator1,
            this.mnuCellClear,
            this.mnuCellSetMissing,
            this.mnuCellSetDefault,
            this.mnuCellSeparator2,
            this.mnuCellFillSelection,
            this.mnuCellRevert,
            this.mnuCellProperties});
            this.cmsCells.Name = "cmsCells";
            this.cmsCells.Size = new System.Drawing.Size(197, 214);
            // 
            // mnuCellCut
            // 
            this.mnuCellCut.Name = "mnuCellCut";
            this.mnuCellCut.Size = new System.Drawing.Size(196, 22);
            this.mnuCellCut.Text = "Cut";
            // 
            // mnuCellCopy
            // 
            this.mnuCellCopy.Name = "mnuCellCopy";
            this.mnuCellCopy.Size = new System.Drawing.Size(196, 22);
            this.mnuCellCopy.Text = "Copy";
            // 
            // mnuCellPaste
            // 
            this.mnuCellPaste.Name = "mnuCellPaste";
            this.mnuCellPaste.Size = new System.Drawing.Size(196, 22);
            this.mnuCellPaste.Text = "Paste";
            // 
            // mnuCellSeparator1
            // 
            this.mnuCellSeparator1.Name = "mnuCellSeparator1";
            this.mnuCellSeparator1.Size = new System.Drawing.Size(193, 6);
            // 
            // mnuCellClear
            // 
            this.mnuCellClear.Name = "mnuCellClear";
            this.mnuCellClear.Size = new System.Drawing.Size(196, 22);
            this.mnuCellClear.Text = "Clear Cell";
            // 
            // mnuCellSetMissing
            // 
            this.mnuCellSetMissing.Name = "mnuCellSetMissing";
            this.mnuCellSetMissing.Size = new System.Drawing.Size(196, 22);
            this.mnuCellSetMissing.Text = "Set Missing Value (****)";
            // 
            // mnuCellSetDefault
            // 
            this.mnuCellSetDefault.Name = "mnuCellSetDefault";
            this.mnuCellSetDefault.Size = new System.Drawing.Size(196, 22);
            this.mnuCellSetDefault.Text = "Set Default Value";
            // 
            // mnuCellSeparator2
            // 
            this.mnuCellSeparator2.Name = "mnuCellSeparator2";
            this.mnuCellSeparator2.Size = new System.Drawing.Size(193, 6);
            // 
            // mnuCellFillSelection
            // 
            this.mnuCellFillSelection.Name = "mnuCellFillSelection";
            this.mnuCellFillSelection.Size = new System.Drawing.Size(196, 22);
            this.mnuCellFillSelection.Text = "Fill Selected Cells...";
            // 
            // mnuCellRevert
            // 
            this.mnuCellRevert.Name = "mnuCellRevert";
            this.mnuCellRevert.Size = new System.Drawing.Size(196, 22);
            this.mnuCellRevert.Text = "Revert Cell Changes";
            // 
            // mnuCellProperties
            // 
            this.mnuCellProperties.Name = "mnuCellProperties";
            this.mnuCellProperties.Size = new System.Drawing.Size(196, 22);
            this.mnuCellProperties.Text = "Cell Properties";
            // 
            // pnlCellEditor
            // 
            this.pnlCellEditor.BackColor = System.Drawing.SystemColors.Control;
            this.pnlCellEditor.Controls.Add(this.lblCellAddress);
            this.pnlCellEditor.Controls.Add(this.txtCellAddress);
            this.pnlCellEditor.Controls.Add(this.txtCellValue);
            this.pnlCellEditor.Controls.Add(this.btnApplyCell);
            this.pnlCellEditor.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCellEditor.Location = new System.Drawing.Point(0, 0);
            this.pnlCellEditor.Name = "pnlCellEditor";
            this.pnlCellEditor.Size = new System.Drawing.Size(787, 34);
            this.pnlCellEditor.TabIndex = 0;
            // 
            // lblCellAddress
            // 
            this.lblCellAddress.AutoSize = true;
            this.lblCellAddress.Location = new System.Drawing.Point(4, 11);
            this.lblCellAddress.Name = "lblCellAddress";
            this.lblCellAddress.Size = new System.Drawing.Size(27, 13);
            this.lblCellAddress.TabIndex = 0;
            this.lblCellAddress.Text = "Cell:";
            // 
            // txtCellAddress
            // 
            this.txtCellAddress.BackColor = System.Drawing.Color.White;
            this.txtCellAddress.Location = new System.Drawing.Point(36, 7);
            this.txtCellAddress.Name = "txtCellAddress";
            this.txtCellAddress.ReadOnly = true;
            this.txtCellAddress.Size = new System.Drawing.Size(150, 20);
            this.txtCellAddress.TabIndex = 0;
            this.ttpEditor.SetToolTip(this.txtCellAddress, "The row and column of the currently selected cell.");
            // 
            // txtCellValue
            // 
            this.txtCellValue.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCellValue.Location = new System.Drawing.Point(192, 7);
            this.txtCellValue.Name = "txtCellValue";
            this.txtCellValue.Size = new System.Drawing.Size(507, 20);
            this.txtCellValue.TabIndex = 1;
            this.ttpEditor.SetToolTip(this.txtCellValue, "Edit the complete value of the currently selected cell.");
            // 
            // btnApplyCell
            // 
            this.btnApplyCell.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnApplyCell.Location = new System.Drawing.Point(705, 5);
            this.btnApplyCell.Name = "btnApplyCell";
            this.btnApplyCell.Size = new System.Drawing.Size(78, 24);
            this.btnApplyCell.TabIndex = 2;
            this.btnApplyCell.Text = "Apply";
            this.ttpEditor.SetToolTip(this.btnApplyCell, "Apply the edited value to the selected cell.");
            this.btnApplyCell.UseVisualStyleBackColor = true;
            // 
            // tabInspector
            // 
            this.tabInspector.Controls.Add(this.tpgTableProperties);
            this.tabInspector.Controls.Add(this.tpgColumnProperties);
            this.tabInspector.Controls.Add(this.tpgCellProperties);
            this.tabInspector.Controls.Add(this.tpgStatistics);
            this.tabInspector.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabInspector.Location = new System.Drawing.Point(0, 24);
            this.tabInspector.Name = "tabInspector";
            this.tabInspector.SelectedIndex = 0;
            this.tabInspector.Size = new System.Drawing.Size(227, 341);
            this.tabInspector.TabIndex = 0;
            // 
            // tpgTableProperties
            // 
            this.tpgTableProperties.Controls.Add(this.prgTableProperties);
            this.tpgTableProperties.Location = new System.Drawing.Point(4, 22);
            this.tpgTableProperties.Name = "tpgTableProperties";
            this.tpgTableProperties.Padding = new System.Windows.Forms.Padding(3);
            this.tpgTableProperties.Size = new System.Drawing.Size(219, 315);
            this.tpgTableProperties.TabIndex = 0;
            this.tpgTableProperties.Text = "Table";
            this.tpgTableProperties.UseVisualStyleBackColor = true;
            // 
            // prgTableProperties
            // 
            this.prgTableProperties.Dock = System.Windows.Forms.DockStyle.Fill;
            this.prgTableProperties.Location = new System.Drawing.Point(3, 3);
            this.prgTableProperties.Name = "prgTableProperties";
            this.prgTableProperties.PropertySort = System.Windows.Forms.PropertySort.Categorized;
            this.prgTableProperties.Size = new System.Drawing.Size(213, 309);
            this.prgTableProperties.TabIndex = 0;
            // 
            // tpgColumnProperties
            // 
            this.tpgColumnProperties.Controls.Add(this.prgColumnProperties);
            this.tpgColumnProperties.Location = new System.Drawing.Point(4, 22);
            this.tpgColumnProperties.Name = "tpgColumnProperties";
            this.tpgColumnProperties.Padding = new System.Windows.Forms.Padding(3);
            this.tpgColumnProperties.Size = new System.Drawing.Size(272, 315);
            this.tpgColumnProperties.TabIndex = 1;
            this.tpgColumnProperties.Text = "Column";
            this.tpgColumnProperties.UseVisualStyleBackColor = true;
            // 
            // prgColumnProperties
            // 
            this.prgColumnProperties.Dock = System.Windows.Forms.DockStyle.Fill;
            this.prgColumnProperties.Location = new System.Drawing.Point(3, 3);
            this.prgColumnProperties.Name = "prgColumnProperties";
            this.prgColumnProperties.PropertySort = System.Windows.Forms.PropertySort.Categorized;
            this.prgColumnProperties.Size = new System.Drawing.Size(266, 309);
            this.prgColumnProperties.TabIndex = 0;
            // 
            // tpgCellProperties
            // 
            this.tpgCellProperties.Controls.Add(this.prgCellProperties);
            this.tpgCellProperties.Location = new System.Drawing.Point(4, 22);
            this.tpgCellProperties.Name = "tpgCellProperties";
            this.tpgCellProperties.Padding = new System.Windows.Forms.Padding(3);
            this.tpgCellProperties.Size = new System.Drawing.Size(272, 315);
            this.tpgCellProperties.TabIndex = 2;
            this.tpgCellProperties.Text = "Cell";
            this.tpgCellProperties.UseVisualStyleBackColor = true;
            // 
            // prgCellProperties
            // 
            this.prgCellProperties.Dock = System.Windows.Forms.DockStyle.Fill;
            this.prgCellProperties.Location = new System.Drawing.Point(3, 3);
            this.prgCellProperties.Name = "prgCellProperties";
            this.prgCellProperties.PropertySort = System.Windows.Forms.PropertySort.Categorized;
            this.prgCellProperties.Size = new System.Drawing.Size(266, 309);
            this.prgCellProperties.TabIndex = 0;
            // 
            // tpgStatistics
            // 
            this.tpgStatistics.Controls.Add(this.lvwStatistics);
            this.tpgStatistics.Location = new System.Drawing.Point(4, 22);
            this.tpgStatistics.Name = "tpgStatistics";
            this.tpgStatistics.Padding = new System.Windows.Forms.Padding(3);
            this.tpgStatistics.Size = new System.Drawing.Size(272, 315);
            this.tpgStatistics.TabIndex = 3;
            this.tpgStatistics.Text = "Statistics";
            this.tpgStatistics.UseVisualStyleBackColor = true;
            // 
            // lvwStatistics
            // 
            this.lvwStatistics.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colStatisticName,
            this.colStatisticValue});
            this.lvwStatistics.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwStatistics.FullRowSelect = true;
            this.lvwStatistics.GridLines = true;
            this.lvwStatistics.HideSelection = false;
            this.lvwStatistics.Location = new System.Drawing.Point(3, 3);
            this.lvwStatistics.Name = "lvwStatistics";
            this.lvwStatistics.Size = new System.Drawing.Size(266, 309);
            this.lvwStatistics.TabIndex = 0;
            this.lvwStatistics.UseCompatibleStateImageBehavior = false;
            this.lvwStatistics.View = System.Windows.Forms.View.Details;
            // 
            // colStatisticName
            // 
            this.colStatisticName.Text = "Statistic";
            this.colStatisticName.Width = 145;
            // 
            // colStatisticValue
            // 
            this.colStatisticValue.Text = "Value";
            this.colStatisticValue.Width = 115;
            // 
            // lblInspector
            // 
            this.lblInspector.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblInspector.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblInspector.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblInspector.Location = new System.Drawing.Point(0, 0);
            this.lblInspector.Name = "lblInspector";
            this.lblInspector.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lblInspector.Size = new System.Drawing.Size(227, 24);
            this.lblInspector.TabIndex = 1;
            this.lblInspector.Text = "Resource Inspector";
            this.lblInspector.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tabDiagnostics
            // 
            this.tabDiagnostics.Controls.Add(this.tpgOutput);
            this.tabDiagnostics.Controls.Add(this.tpgValidation);
            this.tabDiagnostics.Controls.Add(this.tpgFindResults);
            this.tabDiagnostics.Controls.Add(this.tpgChangeHistory);
            this.tabDiagnostics.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabDiagnostics.Location = new System.Drawing.Point(0, 0);
            this.tabDiagnostics.Name = "tabDiagnostics";
            this.tabDiagnostics.SelectedIndex = 0;
            this.tabDiagnostics.Size = new System.Drawing.Size(1020, 120);
            this.tabDiagnostics.TabIndex = 0;
            // 
            // tpgOutput
            // 
            this.tpgOutput.Controls.Add(this.rtbOutput);
            this.tpgOutput.Controls.Add(this.tlsOutput);
            this.tpgOutput.Location = new System.Drawing.Point(4, 22);
            this.tpgOutput.Name = "tpgOutput";
            this.tpgOutput.Padding = new System.Windows.Forms.Padding(3);
            this.tpgOutput.Size = new System.Drawing.Size(1012, 94);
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
            this.rtbOutput.Size = new System.Drawing.Size(1006, 63);
            this.rtbOutput.TabIndex = 1;
            this.rtbOutput.Text = "Odyssey 2DA Editor - Ready.\nNo resource has been loaded.";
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
            this.tlsOutput.Size = new System.Drawing.Size(1006, 25);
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
            this.colValidationRow,
            this.colValidationColumn,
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
            // colValidationRow
            // 
            this.colValidationRow.Text = "Row";
            this.colValidationRow.Width = 90;
            // 
            // colValidationColumn
            // 
            this.colValidationColumn.Text = "Column";
            this.colValidationColumn.Width = 180;
            // 
            // colValidationDescription
            // 
            this.colValidationDescription.Text = "Description";
            this.colValidationDescription.Width = 700;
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
            this.colFindRow,
            this.colFindColumn,
            this.colFindValue,
            this.colFindMatch});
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
            // colFindRow
            // 
            this.colFindRow.Text = "Row";
            this.colFindRow.Width = 100;
            // 
            // colFindColumn
            // 
            this.colFindColumn.Text = "Column";
            this.colFindColumn.Width = 200;
            // 
            // colFindValue
            // 
            this.colFindValue.Text = "Cell Value";
            this.colFindValue.Width = 450;
            // 
            // colFindMatch
            // 
            this.colFindMatch.Text = "Match";
            this.colFindMatch.Width = 400;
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
            this.colChangeRow,
            this.colChangeColumn,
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
            // colChangeRow
            // 
            this.colChangeRow.Text = "Row";
            this.colChangeRow.Width = 80;
            // 
            // colChangeColumn
            // 
            this.colChangeColumn.Text = "Column";
            this.colChangeColumn.Width = 180;
            // 
            // colChangeOriginal
            // 
            this.colChangeOriginal.Text = "Original Value";
            this.colChangeOriginal.Width = 300;
            // 
            // colChangeCurrent
            // 
            this.colChangeCurrent.Text = "Current Value";
            this.colChangeCurrent.Width = 300;
            // 
            // cmsRows
            // 
            this.cmsRows.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuRowAdd,
            this.mnuRowInsert,
            this.mnuRowDuplicate,
            this.mnuRowDelete,
            this.mnuRowSeparator1,
            this.mnuRowMoveUp,
            this.mnuRowMoveDown,
            this.mnuRowEditLabel,
            this.mnuRowCopy});
            this.cmsRows.Name = "cmsRows";
            this.cmsRows.Size = new System.Drawing.Size(161, 186);
            // 
            // mnuRowAdd
            // 
            this.mnuRowAdd.Name = "mnuRowAdd";
            this.mnuRowAdd.Size = new System.Drawing.Size(160, 22);
            this.mnuRowAdd.Text = "Add Row";
            // 
            // mnuRowInsert
            // 
            this.mnuRowInsert.Name = "mnuRowInsert";
            this.mnuRowInsert.Size = new System.Drawing.Size(160, 22);
            this.mnuRowInsert.Text = "Insert Row";
            // 
            // mnuRowDuplicate
            // 
            this.mnuRowDuplicate.Name = "mnuRowDuplicate";
            this.mnuRowDuplicate.Size = new System.Drawing.Size(160, 22);
            this.mnuRowDuplicate.Text = "Duplicate Row";
            // 
            // mnuRowDelete
            // 
            this.mnuRowDelete.Name = "mnuRowDelete";
            this.mnuRowDelete.Size = new System.Drawing.Size(160, 22);
            this.mnuRowDelete.Text = "Delete Row";
            // 
            // mnuRowSeparator1
            // 
            this.mnuRowSeparator1.Name = "mnuRowSeparator1";
            this.mnuRowSeparator1.Size = new System.Drawing.Size(157, 6);
            // 
            // mnuRowMoveUp
            // 
            this.mnuRowMoveUp.Name = "mnuRowMoveUp";
            this.mnuRowMoveUp.Size = new System.Drawing.Size(160, 22);
            this.mnuRowMoveUp.Text = "Move Up";
            // 
            // mnuRowMoveDown
            // 
            this.mnuRowMoveDown.Name = "mnuRowMoveDown";
            this.mnuRowMoveDown.Size = new System.Drawing.Size(160, 22);
            this.mnuRowMoveDown.Text = "Move Down";
            // 
            // mnuRowEditLabel
            // 
            this.mnuRowEditLabel.Name = "mnuRowEditLabel";
            this.mnuRowEditLabel.Size = new System.Drawing.Size(160, 22);
            this.mnuRowEditLabel.Text = "Edit Row Label...";
            // 
            // mnuRowCopy
            // 
            this.mnuRowCopy.Name = "mnuRowCopy";
            this.mnuRowCopy.Size = new System.Drawing.Size(160, 22);
            this.mnuRowCopy.Text = "Copy Row";
            // 
            // cmsColumns
            // 
            this.cmsColumns.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuColumnAdd,
            this.mnuColumnInsert,
            this.mnuColumnRename,
            this.mnuColumnDuplicate,
            this.mnuColumnDelete,
            this.mnuColumnSeparator1,
            this.mnuColumnMoveLeft,
            this.mnuColumnMoveRight,
            this.mnuColumnAutoSize,
            this.mnuColumnProperties});
            this.cmsColumns.Name = "cmsColumns";
            this.cmsColumns.Size = new System.Drawing.Size(180, 208);
            // 
            // mnuColumnAdd
            // 
            this.mnuColumnAdd.Name = "mnuColumnAdd";
            this.mnuColumnAdd.Size = new System.Drawing.Size(179, 22);
            this.mnuColumnAdd.Text = "Add Column...";
            // 
            // mnuColumnInsert
            // 
            this.mnuColumnInsert.Name = "mnuColumnInsert";
            this.mnuColumnInsert.Size = new System.Drawing.Size(179, 22);
            this.mnuColumnInsert.Text = "Insert Column...";
            // 
            // mnuColumnRename
            // 
            this.mnuColumnRename.Name = "mnuColumnRename";
            this.mnuColumnRename.Size = new System.Drawing.Size(179, 22);
            this.mnuColumnRename.Text = "Rename Column...";
            // 
            // mnuColumnDuplicate
            // 
            this.mnuColumnDuplicate.Name = "mnuColumnDuplicate";
            this.mnuColumnDuplicate.Size = new System.Drawing.Size(179, 22);
            this.mnuColumnDuplicate.Text = "Duplicate Column...";
            // 
            // mnuColumnDelete
            // 
            this.mnuColumnDelete.Name = "mnuColumnDelete";
            this.mnuColumnDelete.Size = new System.Drawing.Size(179, 22);
            this.mnuColumnDelete.Text = "Delete Column";
            // 
            // mnuColumnSeparator1
            // 
            this.mnuColumnSeparator1.Name = "mnuColumnSeparator1";
            this.mnuColumnSeparator1.Size = new System.Drawing.Size(176, 6);
            // 
            // mnuColumnMoveLeft
            // 
            this.mnuColumnMoveLeft.Name = "mnuColumnMoveLeft";
            this.mnuColumnMoveLeft.Size = new System.Drawing.Size(179, 22);
            this.mnuColumnMoveLeft.Text = "Move Left";
            // 
            // mnuColumnMoveRight
            // 
            this.mnuColumnMoveRight.Name = "mnuColumnMoveRight";
            this.mnuColumnMoveRight.Size = new System.Drawing.Size(179, 22);
            this.mnuColumnMoveRight.Text = "Move Right";
            // 
            // mnuColumnAutoSize
            // 
            this.mnuColumnAutoSize.Name = "mnuColumnAutoSize";
            this.mnuColumnAutoSize.Size = new System.Drawing.Size(179, 22);
            this.mnuColumnAutoSize.Text = "Auto Size Column";
            // 
            // mnuColumnProperties
            // 
            this.mnuColumnProperties.Name = "mnuColumnProperties";
            this.mnuColumnProperties.Size = new System.Drawing.Size(179, 22);
            this.mnuColumnProperties.Text = "Column Properties";
            // 
            // stsEditor
            // 
            this.stsEditor.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.stlStatus,
            this.stlRowCount,
            this.stlColumnCount,
            this.stlSelectionCount,
            this.stlModified,
            this.stlAccessMode,
            this.stpEditorProgress});
            this.stsEditor.Location = new System.Drawing.Point(0, 698);
            this.stsEditor.Name = "stsEditor";
            this.stsEditor.Size = new System.Drawing.Size(1044, 22);
            this.stsEditor.TabIndex = 5;
            // 
            // stlStatus
            // 
            this.stlStatus.Name = "stlStatus";
            this.stlStatus.Size = new System.Drawing.Size(556, 17);
            this.stlStatus.Spring = true;
            this.stlStatus.Text = "Ready";
            this.stlStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // stlRowCount
            // 
            this.stlRowCount.Name = "stlRowCount";
            this.stlRowCount.Size = new System.Drawing.Size(47, 17);
            this.stlRowCount.Text = "Rows: 0";
            // 
            // stlColumnCount
            // 
            this.stlColumnCount.Name = "stlColumnCount";
            this.stlColumnCount.Size = new System.Drawing.Size(67, 17);
            this.stlColumnCount.Text = "Columns: 0";
            // 
            // stlSelectionCount
            // 
            this.stlSelectionCount.Name = "stlSelectionCount";
            this.stlSelectionCount.Size = new System.Drawing.Size(63, 17);
            this.stlSelectionCount.Text = "Selected: 0";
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
            // Odyssey2DAEditorForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1044, 720);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.mnuEditor);
            this.Controls.Add(this.tlsEditor);
            this.Controls.Add(this.grpResourceInformation);
            this.Controls.Add(this.spcMain);
            this.Controls.Add(this.stsEditor);
            this.MainMenuStrip = this.mnuEditor;
            this.MinimumSize = new System.Drawing.Size(1060, 540);
            this.Name = "Odyssey2DAEditorForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Odyssey Desktop - 2DA Editor";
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
            this.spcEditor.Panel1.ResumeLayout(false);
            this.spcEditor.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcEditor)).EndInit();
            this.spcEditor.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTable)).EndInit();
            this.cmsCells.ResumeLayout(false);
            this.pnlCellEditor.ResumeLayout(false);
            this.pnlCellEditor.PerformLayout();
            this.tabInspector.ResumeLayout(false);
            this.tpgTableProperties.ResumeLayout(false);
            this.tpgColumnProperties.ResumeLayout(false);
            this.tpgCellProperties.ResumeLayout(false);
            this.tpgStatistics.ResumeLayout(false);
            this.tabDiagnostics.ResumeLayout(false);
            this.tpgOutput.ResumeLayout(false);
            this.tpgOutput.PerformLayout();
            this.tlsOutput.ResumeLayout(false);
            this.tlsOutput.PerformLayout();
            this.tpgValidation.ResumeLayout(false);
            this.tpgFindResults.ResumeLayout(false);
            this.tpgChangeHistory.ResumeLayout(false);
            this.cmsRows.ResumeLayout(false);
            this.cmsColumns.ResumeLayout(false);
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
        private System.Windows.Forms.ToolStripMenuItem mnuEditClear;
        private System.Windows.Forms.ToolStripSeparator mnuEditSeparator2;
        private System.Windows.Forms.ToolStripMenuItem mnuEditSelectAll;

        private System.Windows.Forms.ToolStripMenuItem mnuTable;
        private System.Windows.Forms.ToolStripMenuItem mnuTableProperties;
        private System.Windows.Forms.ToolStripMenuItem mnuTableDefaultValue;
        private System.Windows.Forms.ToolStripSeparator mnuTableSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuTableSortAscending;
        private System.Windows.Forms.ToolStripMenuItem mnuTableSortDescending;
        private System.Windows.Forms.ToolStripSeparator mnuTableSeparator2;
        private System.Windows.Forms.ToolStripMenuItem mnuTableClear;

        private System.Windows.Forms.ToolStripMenuItem mnuRows;
        private System.Windows.Forms.ToolStripMenuItem mnuRowsAdd;
        private System.Windows.Forms.ToolStripMenuItem mnuRowsInsert;
        private System.Windows.Forms.ToolStripMenuItem mnuRowsDuplicate;
        private System.Windows.Forms.ToolStripMenuItem mnuRowsDelete;
        private System.Windows.Forms.ToolStripSeparator mnuRowsSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuRowsMoveUp;
        private System.Windows.Forms.ToolStripMenuItem mnuRowsMoveDown;
        private System.Windows.Forms.ToolStripSeparator mnuRowsSeparator2;
        private System.Windows.Forms.ToolStripMenuItem mnuRowsEditLabel;
        private System.Windows.Forms.ToolStripMenuItem mnuRowsRenumber;

        private System.Windows.Forms.ToolStripMenuItem mnuColumns;
        private System.Windows.Forms.ToolStripMenuItem mnuColumnsAdd;
        private System.Windows.Forms.ToolStripMenuItem mnuColumnsInsert;
        private System.Windows.Forms.ToolStripMenuItem mnuColumnsRename;
        private System.Windows.Forms.ToolStripMenuItem mnuColumnsDuplicate;
        private System.Windows.Forms.ToolStripMenuItem mnuColumnsDelete;
        private System.Windows.Forms.ToolStripSeparator mnuColumnsSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuColumnsMoveLeft;
        private System.Windows.Forms.ToolStripMenuItem mnuColumnsMoveRight;
        private System.Windows.Forms.ToolStripSeparator mnuColumnsSeparator2;
        private System.Windows.Forms.ToolStripMenuItem mnuColumnsAutoSize;

        private System.Windows.Forms.ToolStripMenuItem mnuSearch;
        private System.Windows.Forms.ToolStripMenuItem mnuSearchFind;
        private System.Windows.Forms.ToolStripMenuItem mnuSearchFindNext;
        private System.Windows.Forms.ToolStripMenuItem mnuSearchFindPrevious;
        private System.Windows.Forms.ToolStripMenuItem mnuSearchReplace;
        private System.Windows.Forms.ToolStripSeparator mnuSearchSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuSearchGoToRow;
        private System.Windows.Forms.ToolStripMenuItem mnuSearchGoToColumn;

        private System.Windows.Forms.ToolStripMenuItem mnuTools;
        private System.Windows.Forms.ToolStripMenuItem mnuToolsValidate;
        private System.Windows.Forms.ToolStripMenuItem mnuToolsCompare;
        private System.Windows.Forms.ToolStripSeparator mnuToolsSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuToolsImport;
        private System.Windows.Forms.ToolStripMenuItem mnuToolsExport;
        private System.Windows.Forms.ToolStripSeparator mnuToolsSeparator2;
        private System.Windows.Forms.ToolStripMenuItem mnuToolsStatistics;

        private System.Windows.Forms.ToolStripMenuItem mnuView;
        private System.Windows.Forms.ToolStripMenuItem mnuViewInspector;
        private System.Windows.Forms.ToolStripMenuItem mnuViewDiagnostics;
        private System.Windows.Forms.ToolStripMenuItem mnuViewCellEditor;
        private System.Windows.Forms.ToolStripSeparator mnuViewSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuViewRowHeaders;
        private System.Windows.Forms.ToolStripMenuItem mnuViewGridLines;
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
        private System.Windows.Forms.ToolStripButton tsbAddRow;
        private System.Windows.Forms.ToolStripButton tsbDeleteRow;
        private System.Windows.Forms.ToolStripButton tsbAddColumn;
        private System.Windows.Forms.ToolStripButton tsbDeleteColumn;
        private System.Windows.Forms.ToolStripSeparator tlsSeparator3;
        private System.Windows.Forms.ToolStripButton tsbFind;
        private System.Windows.Forms.ToolStripButton tsbReplace;
        private System.Windows.Forms.ToolStripSeparator tlsSeparator4;
        private System.Windows.Forms.ToolStripButton tsbValidate;
        private System.Windows.Forms.ToolStripButton tsbImport;
        private System.Windows.Forms.ToolStripButton tsbExport;

        private System.Windows.Forms.GroupBox grpResourceInformation;
        private System.Windows.Forms.Label lblResourceName;
        private System.Windows.Forms.TextBox txtResourceName;
        private System.Windows.Forms.Label lblTargetGame;
        private System.Windows.Forms.ComboBox cboTargetGame;
        private System.Windows.Forms.Label lblResourceFormat;
        private System.Windows.Forms.ComboBox cboResourceFormat;
        private System.Windows.Forms.Label lblDefaultValue;
        private System.Windows.Forms.TextBox txtDefaultValue;

        private System.Windows.Forms.SplitContainer spcMain;
        private System.Windows.Forms.SplitContainer spcEditor;

        private System.Windows.Forms.Panel pnlCellEditor;
        private System.Windows.Forms.Label lblCellAddress;
        private System.Windows.Forms.TextBox txtCellAddress;
        private System.Windows.Forms.TextBox txtCellValue;
        private System.Windows.Forms.Button btnApplyCell;

        private System.Windows.Forms.DataGridView dgvTable;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRowLabel;

        private System.Windows.Forms.Label lblInspector;
        private System.Windows.Forms.TabControl tabInspector;
        private System.Windows.Forms.TabPage tpgTableProperties;
        private System.Windows.Forms.TabPage tpgColumnProperties;
        private System.Windows.Forms.TabPage tpgCellProperties;
        private System.Windows.Forms.TabPage tpgStatistics;

        private System.Windows.Forms.PropertyGrid prgTableProperties;
        private System.Windows.Forms.PropertyGrid prgColumnProperties;
        private System.Windows.Forms.PropertyGrid prgCellProperties;

        private System.Windows.Forms.ListView lvwStatistics;
        private System.Windows.Forms.ColumnHeader colStatisticName;
        private System.Windows.Forms.ColumnHeader colStatisticValue;

        private System.Windows.Forms.TabControl tabDiagnostics;
        private System.Windows.Forms.TabPage tpgOutput;
        private System.Windows.Forms.TabPage tpgValidation;
        private System.Windows.Forms.TabPage tpgFindResults;
        private System.Windows.Forms.TabPage tpgChangeHistory;

        private System.Windows.Forms.ToolStrip tlsOutput;
        private System.Windows.Forms.ToolStripButton tsbClearOutput;
        private System.Windows.Forms.ToolStripButton tsbCopyOutput;
        private System.Windows.Forms.ToolStripButton tsbSaveOutput;
        private System.Windows.Forms.RichTextBox rtbOutput;

        private System.Windows.Forms.ListView lvwValidation;
        private System.Windows.Forms.ColumnHeader colValidationSeverity;
        private System.Windows.Forms.ColumnHeader colValidationCode;
        private System.Windows.Forms.ColumnHeader colValidationRow;
        private System.Windows.Forms.ColumnHeader colValidationColumn;
        private System.Windows.Forms.ColumnHeader colValidationDescription;

        private System.Windows.Forms.ListView lvwFindResults;
        private System.Windows.Forms.ColumnHeader colFindRow;
        private System.Windows.Forms.ColumnHeader colFindColumn;
        private System.Windows.Forms.ColumnHeader colFindValue;
        private System.Windows.Forms.ColumnHeader colFindMatch;

        private System.Windows.Forms.ListView lvwChangeHistory;
        private System.Windows.Forms.ColumnHeader colChangeTime;
        private System.Windows.Forms.ColumnHeader colChangeAction;
        private System.Windows.Forms.ColumnHeader colChangeRow;
        private System.Windows.Forms.ColumnHeader colChangeColumn;
        private System.Windows.Forms.ColumnHeader colChangeOriginal;
        private System.Windows.Forms.ColumnHeader colChangeCurrent;

        private System.Windows.Forms.ContextMenuStrip cmsCells;
        private System.Windows.Forms.ToolStripMenuItem mnuCellCut;
        private System.Windows.Forms.ToolStripMenuItem mnuCellCopy;
        private System.Windows.Forms.ToolStripMenuItem mnuCellPaste;
        private System.Windows.Forms.ToolStripSeparator mnuCellSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuCellClear;
        private System.Windows.Forms.ToolStripMenuItem mnuCellSetMissing;
        private System.Windows.Forms.ToolStripMenuItem mnuCellSetDefault;
        private System.Windows.Forms.ToolStripSeparator mnuCellSeparator2;
        private System.Windows.Forms.ToolStripMenuItem mnuCellFillSelection;
        private System.Windows.Forms.ToolStripMenuItem mnuCellRevert;
        private System.Windows.Forms.ToolStripMenuItem mnuCellProperties;

        private System.Windows.Forms.ContextMenuStrip cmsRows;
        private System.Windows.Forms.ToolStripMenuItem mnuRowAdd;
        private System.Windows.Forms.ToolStripMenuItem mnuRowInsert;
        private System.Windows.Forms.ToolStripMenuItem mnuRowDuplicate;
        private System.Windows.Forms.ToolStripMenuItem mnuRowDelete;
        private System.Windows.Forms.ToolStripSeparator mnuRowSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuRowMoveUp;
        private System.Windows.Forms.ToolStripMenuItem mnuRowMoveDown;
        private System.Windows.Forms.ToolStripMenuItem mnuRowEditLabel;
        private System.Windows.Forms.ToolStripMenuItem mnuRowCopy;

        private System.Windows.Forms.ContextMenuStrip cmsColumns;
        private System.Windows.Forms.ToolStripMenuItem mnuColumnAdd;
        private System.Windows.Forms.ToolStripMenuItem mnuColumnInsert;
        private System.Windows.Forms.ToolStripMenuItem mnuColumnRename;
        private System.Windows.Forms.ToolStripMenuItem mnuColumnDuplicate;
        private System.Windows.Forms.ToolStripMenuItem mnuColumnDelete;
        private System.Windows.Forms.ToolStripSeparator mnuColumnSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuColumnMoveLeft;
        private System.Windows.Forms.ToolStripMenuItem mnuColumnMoveRight;
        private System.Windows.Forms.ToolStripMenuItem mnuColumnAutoSize;
        private System.Windows.Forms.ToolStripMenuItem mnuColumnProperties;

        private System.Windows.Forms.StatusStrip stsEditor;
        private System.Windows.Forms.ToolStripStatusLabel stlStatus;
        private System.Windows.Forms.ToolStripStatusLabel stlRowCount;
        private System.Windows.Forms.ToolStripStatusLabel stlColumnCount;
        private System.Windows.Forms.ToolStripStatusLabel stlSelectionCount;
        private System.Windows.Forms.ToolStripStatusLabel stlModified;
        private System.Windows.Forms.ToolStripStatusLabel stlAccessMode;
        private System.Windows.Forms.ToolStripProgressBar stpEditorProgress;

        private System.Windows.Forms.OpenFileDialog ofdResource;
        private System.Windows.Forms.SaveFileDialog sfdResource;
        private System.Windows.Forms.OpenFileDialog ofdImport;
        private System.Windows.Forms.SaveFileDialog sfdExport;
        private System.Windows.Forms.OpenFileDialog ofdCompare;
        private System.Windows.Forms.SaveFileDialog sfdOutput;

        private System.Windows.Forms.ToolTip ttpEditor;
        private System.Windows.Forms.ErrorProvider erpEditor;
        private System.ComponentModel.BackgroundWorker bgwEditor;
    }
}