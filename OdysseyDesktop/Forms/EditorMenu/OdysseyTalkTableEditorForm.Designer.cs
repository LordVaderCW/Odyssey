namespace OdysseyDesktop.Forms.EditorMenu
{
    partial class OdysseyTalkTableEditorForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OdysseyTalkTableEditorForm));
            this.ofdTalkTable = new System.Windows.Forms.OpenFileDialog();
            this.sfdTalkTable = new System.Windows.Forms.SaveFileDialog();
            this.ofdImport = new System.Windows.Forms.OpenFileDialog();
            this.sfdExport = new System.Windows.Forms.SaveFileDialog();
            this.ofdAudio = new System.Windows.Forms.OpenFileDialog();
            this.bgwTalkTable = new System.ComponentModel.BackgroundWorker();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.tlsEditor = new System.Windows.Forms.ToolStrip();
            this.tsbNew = new System.Windows.Forms.ToolStripButton();
            this.tsbOpen = new System.Windows.Forms.ToolStripButton();
            this.tsbSave = new System.Windows.Forms.ToolStripButton();
            this.tsbSaveAs = new System.Windows.Forms.ToolStripButton();
            this.tlsSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbUndo = new System.Windows.Forms.ToolStripButton();
            this.tsbRedo = new System.Windows.Forms.ToolStripButton();
            this.tlsSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbAddEntry = new System.Windows.Forms.ToolStripButton();
            this.tsbClearEntry = new System.Windows.Forms.ToolStripButton();
            this.tsbDuplicateEntry = new System.Windows.Forms.ToolStripButton();
            this.tlsSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbFind = new System.Windows.Forms.ToolStripButton();
            this.tsbReplace = new System.Windows.Forms.ToolStripButton();
            this.tsbGoToStringRef = new System.Windows.Forms.ToolStripButton();
            this.tlsSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbImport = new System.Windows.Forms.ToolStripButton();
            this.tsbExport = new System.Windows.Forms.ToolStripButton();
            this.tsbValidate = new System.Windows.Forms.ToolStripButton();
            this.grpResource = new System.Windows.Forms.GroupBox();
            this.lblResourceName = new System.Windows.Forms.Label();
            this.txtResourceName = new System.Windows.Forms.TextBox();
            this.lblTargetGame = new System.Windows.Forms.Label();
            this.cboTargetGame = new System.Windows.Forms.ComboBox();
            this.lblLanguage = new System.Windows.Forms.Label();
            this.cboLanguage = new System.Windows.Forms.ComboBox();
            this.spcMain = new System.Windows.Forms.SplitContainer();
            this.spcWorkspace = new System.Windows.Forms.SplitContainer();
            this.lvwEntries = new System.Windows.Forms.ListView();
            this.colStringRef = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colEntryText = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colSoundResRef = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colEntryFlags = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colSoundLength = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colEntryStatus = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cmsEntries = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuEntryAdd = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEntryDuplicate = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEntryClear = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEntrySeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuEntryCopyStringRef = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEntryCopyText = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEntryCopySoundResRef = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEntryCopyDetails = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEntrySeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuEntryPasteText = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEntryRevert = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEntrySeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuEntryFindReferences = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEntryPlayAudio = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEntryExport = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEntryProperties = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlNavigation = new System.Windows.Forms.Panel();
            this.lblGoToStringRef = new System.Windows.Forms.Label();
            this.txtGoToStringRef = new System.Windows.Forms.TextBox();
            this.btnGoToStringRef = new System.Windows.Forms.Button();
            this.btnFirstEntry = new System.Windows.Forms.Button();
            this.btnLastEntry = new System.Windows.Forms.Button();
            this.pnlFilter = new System.Windows.Forms.Panel();
            this.lblFilter = new System.Windows.Forms.Label();
            this.txtFilter = new System.Windows.Forms.TextBox();
            this.cboEntryFilter = new System.Windows.Forms.ComboBox();
            this.btnClearFilter = new System.Windows.Forms.Button();
            this.lblEntries = new System.Windows.Forms.Label();
            this.tabInspector = new System.Windows.Forms.TabControl();
            this.tpgText = new System.Windows.Forms.TabPage();
            this.grpEntryText = new System.Windows.Forms.GroupBox();
            this.rtbEntryText = new System.Windows.Forms.RichTextBox();
            this.pnlTextActions = new System.Windows.Forms.Panel();
            this.lblCharacterCount = new System.Windows.Forms.Label();
            this.lblLineCount = new System.Windows.Forms.Label();
            this.lblByteCount = new System.Windows.Forms.Label();
            this.btnPreviousEntry = new System.Windows.Forms.Button();
            this.btnNextEntry = new System.Windows.Forms.Button();
            this.btnApplyText = new System.Windows.Forms.Button();
            this.btnRevertText = new System.Windows.Forms.Button();
            this.lblEntryStatus = new System.Windows.Forms.Label();
            this.pnlStringInformation = new System.Windows.Forms.Panel();
            this.lblStringRef = new System.Windows.Forms.Label();
            this.txtStringRef = new System.Windows.Forms.TextBox();
            this.tpgAudio = new System.Windows.Forms.TabPage();
            this.grpAudioResource = new System.Windows.Forms.GroupBox();
            this.lblSoundResRef = new System.Windows.Forms.Label();
            this.txtSoundResRef = new System.Windows.Forms.TextBox();
            this.btnBrowseSound = new System.Windows.Forms.Button();
            this.lblSoundLength = new System.Windows.Forms.Label();
            this.txtSoundLength = new System.Windows.Forms.TextBox();
            this.lblSoundLengthUnits = new System.Windows.Forms.Label();
            this.lblVolumeVariance = new System.Windows.Forms.Label();
            this.txtVolumeVariance = new System.Windows.Forms.TextBox();
            this.lblPitchVariance = new System.Windows.Forms.Label();
            this.txtPitchVariance = new System.Windows.Forms.TextBox();
            this.grpAudioPreview = new System.Windows.Forms.GroupBox();
            this.lblAudioStatus = new System.Windows.Forms.Label();
            this.trkAudioPosition = new System.Windows.Forms.TrackBar();
            this.lblAudioPosition = new System.Windows.Forms.Label();
            this.btnPlayAudio = new System.Windows.Forms.Button();
            this.btnPauseAudio = new System.Windows.Forms.Button();
            this.btnStopAudio = new System.Windows.Forms.Button();
            this.btnResolveAudio = new System.Windows.Forms.Button();
            this.btnCalculateDuration = new System.Windows.Forms.Button();
            this.tpgFlags = new System.Windows.Forms.TabPage();
            this.grpEntryFlags = new System.Windows.Forms.GroupBox();
            this.chkTextPresent = new System.Windows.Forms.CheckBox();
            this.chkSoundPresent = new System.Windows.Forms.CheckBox();
            this.chkSoundLengthPresent = new System.Windows.Forms.CheckBox();
            this.lblRawFlags = new System.Windows.Forms.Label();
            this.txtRawFlags = new System.Windows.Forms.TextBox();
            this.lblFlagDescription = new System.Windows.Forms.Label();
            this.grpEntryStorage = new System.Windows.Forms.GroupBox();
            this.lblTextOffset = new System.Windows.Forms.Label();
            this.txtTextOffset = new System.Windows.Forms.TextBox();
            this.lblTextSize = new System.Windows.Forms.Label();
            this.txtTextSize = new System.Windows.Forms.TextBox();
            this.lblAbsoluteOffset = new System.Windows.Forms.Label();
            this.txtAbsoluteOffset = new System.Windows.Forms.TextBox();
            this.tpgProperties = new System.Windows.Forms.TabPage();
            this.prgEntryProperties = new System.Windows.Forms.PropertyGrid();
            this.lblInspector = new System.Windows.Forms.Label();
            this.tabDiagnostics = new System.Windows.Forms.TabControl();
            this.tpgOutput = new System.Windows.Forms.TabPage();
            this.rtbOutput = new System.Windows.Forms.RichTextBox();
            this.tpgValidation = new System.Windows.Forms.TabPage();
            this.lvwValidation = new System.Windows.Forms.ListView();
            this.colValidationSeverity = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colValidationCode = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colValidationStringRef = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colValidationDescription = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tpgSearchResults = new System.Windows.Forms.TabPage();
            this.lvwSearchResults = new System.Windows.Forms.ListView();
            this.colSearchStringRef = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colSearchField = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colSearchValue = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tpgChangeHistory = new System.Windows.Forms.TabPage();
            this.lvwChangeHistory = new System.Windows.Forms.ListView();
            this.colChangeTime = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colChangeStringRef = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colChangeField = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colChangeOriginal = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colChangeCurrent = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tpgTableProperties = new System.Windows.Forms.TabPage();
            this.prgTableProperties = new System.Windows.Forms.PropertyGrid();
            this.stsEditor = new System.Windows.Forms.StatusStrip();
            this.stlStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlEntryCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlFilteredCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlModifiedCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlLanguage = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlModified = new System.Windows.Forms.ToolStripStatusLabel();
            this.stpEditorProgress = new System.Windows.Forms.ToolStripProgressBar();
            this.ttpEditor = new System.Windows.Forms.ToolTip(this.components);
            this.erpEditor = new System.Windows.Forms.ErrorProvider(this.components);
            this.pnlHeader.SuspendLayout();
            this.tlsEditor.SuspendLayout();
            this.grpResource.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcMain)).BeginInit();
            this.spcMain.Panel1.SuspendLayout();
            this.spcMain.Panel2.SuspendLayout();
            this.spcMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcWorkspace)).BeginInit();
            this.spcWorkspace.Panel1.SuspendLayout();
            this.spcWorkspace.Panel2.SuspendLayout();
            this.spcWorkspace.SuspendLayout();
            this.cmsEntries.SuspendLayout();
            this.pnlNavigation.SuspendLayout();
            this.pnlFilter.SuspendLayout();
            this.tabInspector.SuspendLayout();
            this.tpgText.SuspendLayout();
            this.grpEntryText.SuspendLayout();
            this.pnlTextActions.SuspendLayout();
            this.pnlStringInformation.SuspendLayout();
            this.tpgAudio.SuspendLayout();
            this.grpAudioResource.SuspendLayout();
            this.grpAudioPreview.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trkAudioPosition)).BeginInit();
            this.tpgFlags.SuspendLayout();
            this.grpEntryFlags.SuspendLayout();
            this.grpEntryStorage.SuspendLayout();
            this.tpgProperties.SuspendLayout();
            this.tabDiagnostics.SuspendLayout();
            this.tpgOutput.SuspendLayout();
            this.tpgValidation.SuspendLayout();
            this.tpgSearchResults.SuspendLayout();
            this.tpgChangeHistory.SuspendLayout();
            this.tpgTableProperties.SuspendLayout();
            this.stsEditor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.erpEditor)).BeginInit();
            this.SuspendLayout();
            // 
            // ofdTalkTable
            // 
            this.ofdTalkTable.Filter = "Talk Table Resources (*.tlk)|*.tlk|All Files (*.*)|*.*";
            this.ofdTalkTable.RestoreDirectory = true;
            this.ofdTalkTable.Title = "Open Talk Table Resource";
            // 
            // sfdTalkTable
            // 
            this.sfdTalkTable.DefaultExt = "tlk";
            this.sfdTalkTable.Filter = "Talk Table Resources (*.tlk)|*.tlk|All Files (*.*)|*.*";
            this.sfdTalkTable.RestoreDirectory = true;
            this.sfdTalkTable.Title = "Save Talk Table Resource";
            // 
            // ofdImport
            // 
            this.ofdImport.Filter = resources.GetString("ofdImport.Filter");
            this.ofdImport.RestoreDirectory = true;
            this.ofdImport.Title = "Import Talk Table Entries";
            // 
            // sfdExport
            // 
            this.sfdExport.DefaultExt = "csv";
            this.sfdExport.FileName = "OdysseyTalkTableExport";
            this.sfdExport.Filter = "CSV Documents (*.csv)|*.csv|XML Documents (*.xml)|*.xml|Text Documents (*.txt)|*." +
    "txt|All Files (*.*)|*.*";
            this.sfdExport.RestoreDirectory = true;
            this.sfdExport.Title = "Export Talk Table Entries";
            // 
            // ofdAudio
            // 
            this.ofdAudio.Filter = "Audio Resources (*.wav;*.mp3)|*.wav;*.mp3|Wave Audio (*.wav)|*.wav|MP3 Audio (*.m" +
    "p3)|*.mp3|All Files (*.*)|*.*";
            this.ofdAudio.RestoreDirectory = true;
            this.ofdAudio.Title = "Select Sound Resource";
            // 
            // bgwTalkTable
            // 
            this.bgwTalkTable.WorkerReportsProgress = true;
            this.bgwTalkTable.WorkerSupportsCancellation = true;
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
            this.pnlHeader.Size = new System.Drawing.Size(1034, 65);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(52)))), ((int)(((byte)(75)))));
            this.lblTitle.Location = new System.Drawing.Point(12, 6);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(184, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Talk Table Editor";
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblDescription.Location = new System.Drawing.Point(15, 40);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(423, 13);
            this.lblDescription.TabIndex = 1;
            this.lblDescription.Text = "Create, edit, search and manage localised game strings and associated audio resou" +
    "rces.";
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
            this.tsbAddEntry,
            this.tsbClearEntry,
            this.tsbDuplicateEntry,
            this.tlsSeparator3,
            this.tsbFind,
            this.tsbReplace,
            this.tsbGoToStringRef,
            this.tlsSeparator4,
            this.tsbImport,
            this.tsbExport,
            this.tsbValidate});
            this.tlsEditor.Location = new System.Drawing.Point(0, 65);
            this.tlsEditor.Name = "tlsEditor";
            this.tlsEditor.Size = new System.Drawing.Size(1034, 28);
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
            // tsbAddEntry
            // 
            this.tsbAddEntry.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbAddEntry.Name = "tsbAddEntry";
            this.tsbAddEntry.Size = new System.Drawing.Size(63, 25);
            this.tsbAddEntry.Text = "Add Entry";
            this.tsbAddEntry.ToolTipText = "Append a new string entry to the talk table.";
            // 
            // tsbClearEntry
            // 
            this.tsbClearEntry.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbClearEntry.Name = "tsbClearEntry";
            this.tsbClearEntry.Size = new System.Drawing.Size(68, 25);
            this.tsbClearEntry.Text = "Clear Entry";
            this.tsbClearEntry.ToolTipText = "Clear an entry without changing its string reference.";
            // 
            // tsbDuplicateEntry
            // 
            this.tsbDuplicateEntry.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbDuplicateEntry.Name = "tsbDuplicateEntry";
            this.tsbDuplicateEntry.Size = new System.Drawing.Size(61, 25);
            this.tsbDuplicateEntry.Text = "Duplicate";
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
            // tsbGoToStringRef
            // 
            this.tsbGoToStringRef.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbGoToStringRef.Name = "tsbGoToStringRef";
            this.tsbGoToStringRef.Size = new System.Drawing.Size(41, 25);
            this.tsbGoToStringRef.Text = "Go To";
            // 
            // tlsSeparator4
            // 
            this.tlsSeparator4.Name = "tlsSeparator4";
            this.tlsSeparator4.Size = new System.Drawing.Size(6, 28);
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
            // tsbValidate
            // 
            this.tsbValidate.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbValidate.Name = "tsbValidate";
            this.tsbValidate.Size = new System.Drawing.Size(52, 25);
            this.tsbValidate.Text = "Validate";
            // 
            // grpResource
            // 
            this.grpResource.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpResource.Controls.Add(this.lblResourceName);
            this.grpResource.Controls.Add(this.txtResourceName);
            this.grpResource.Controls.Add(this.lblTargetGame);
            this.grpResource.Controls.Add(this.cboTargetGame);
            this.grpResource.Controls.Add(this.lblLanguage);
            this.grpResource.Controls.Add(this.cboLanguage);
            this.grpResource.Location = new System.Drawing.Point(12, 103);
            this.grpResource.Name = "grpResource";
            this.grpResource.Size = new System.Drawing.Size(1010, 55);
            this.grpResource.TabIndex = 2;
            this.grpResource.TabStop = false;
            this.grpResource.Text = "Talk Table Resource";
            // 
            // lblResourceName
            // 
            this.lblResourceName.AutoSize = true;
            this.lblResourceName.Location = new System.Drawing.Point(12, 25);
            this.lblResourceName.Name = "lblResourceName";
            this.lblResourceName.Size = new System.Drawing.Size(56, 13);
            this.lblResourceName.TabIndex = 0;
            this.lblResourceName.Text = "Resource:";
            // 
            // txtResourceName
            // 
            this.txtResourceName.BackColor = System.Drawing.Color.White;
            this.txtResourceName.Location = new System.Drawing.Point(78, 22);
            this.txtResourceName.Name = "txtResourceName";
            this.txtResourceName.ReadOnly = true;
            this.txtResourceName.Size = new System.Drawing.Size(250, 20);
            this.txtResourceName.TabIndex = 0;
            // 
            // lblTargetGame
            // 
            this.lblTargetGame.AutoSize = true;
            this.lblTargetGame.Location = new System.Drawing.Point(344, 25);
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
            this.cboTargetGame.Location = new System.Drawing.Point(390, 21);
            this.cboTargetGame.Name = "cboTargetGame";
            this.cboTargetGame.Size = new System.Drawing.Size(310, 21);
            this.cboTargetGame.TabIndex = 1;
            // 
            // lblLanguage
            // 
            this.lblLanguage.AutoSize = true;
            this.lblLanguage.Location = new System.Drawing.Point(716, 25);
            this.lblLanguage.Name = "lblLanguage";
            this.lblLanguage.Size = new System.Drawing.Size(58, 13);
            this.lblLanguage.TabIndex = 2;
            this.lblLanguage.Text = "Language:";
            // 
            // cboLanguage
            // 
            this.cboLanguage.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboLanguage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLanguage.FormattingEnabled = true;
            this.cboLanguage.Items.AddRange(new object[] {
            "Automatic / Unspecified",
            "English",
            "French",
            "German",
            "Italian",
            "Spanish",
            "Polish",
            "Korean",
            "Chinese (Traditional)",
            "Chinese (Simplified)",
            "Japanese",
            "Other / Unknown"});
            this.cboLanguage.Location = new System.Drawing.Point(786, 21);
            this.cboLanguage.Name = "cboLanguage";
            this.cboLanguage.Size = new System.Drawing.Size(210, 21);
            this.cboLanguage.TabIndex = 2;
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
            this.spcMain.Panel1.Controls.Add(this.spcWorkspace);
            this.spcMain.Panel1MinSize = 280;
            // 
            // spcMain.Panel2
            // 
            this.spcMain.Panel2.Controls.Add(this.tabDiagnostics);
            this.spcMain.Panel2MinSize = 70;
            this.spcMain.Size = new System.Drawing.Size(1010, 520);
            this.spcMain.SplitterDistance = 410;
            this.spcMain.SplitterWidth = 6;
            this.spcMain.TabIndex = 3;
            // 
            // spcWorkspace
            // 
            this.spcWorkspace.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spcWorkspace.Location = new System.Drawing.Point(0, 0);
            this.spcWorkspace.Name = "spcWorkspace";
            // 
            // spcWorkspace.Panel1
            // 
            this.spcWorkspace.Panel1.Controls.Add(this.lvwEntries);
            this.spcWorkspace.Panel1.Controls.Add(this.pnlNavigation);
            this.spcWorkspace.Panel1.Controls.Add(this.pnlFilter);
            this.spcWorkspace.Panel1.Controls.Add(this.lblEntries);
            this.spcWorkspace.Panel1MinSize = 400;
            // 
            // spcWorkspace.Panel2
            // 
            this.spcWorkspace.Panel2.Controls.Add(this.tabInspector);
            this.spcWorkspace.Panel2.Controls.Add(this.lblInspector);
            this.spcWorkspace.Panel2MinSize = 380;
            this.spcWorkspace.Size = new System.Drawing.Size(1010, 410);
            this.spcWorkspace.SplitterDistance = 603;
            this.spcWorkspace.SplitterWidth = 6;
            this.spcWorkspace.TabIndex = 0;
            // 
            // lvwEntries
            // 
            this.lvwEntries.AllowColumnReorder = true;
            this.lvwEntries.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colStringRef,
            this.colEntryText,
            this.colSoundResRef,
            this.colEntryFlags,
            this.colSoundLength,
            this.colEntryStatus});
            this.lvwEntries.ContextMenuStrip = this.cmsEntries;
            this.lvwEntries.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwEntries.FullRowSelect = true;
            this.lvwEntries.GridLines = true;
            this.lvwEntries.HideSelection = false;
            this.lvwEntries.Location = new System.Drawing.Point(0, 56);
            this.lvwEntries.Name = "lvwEntries";
            this.lvwEntries.ShowItemToolTips = true;
            this.lvwEntries.Size = new System.Drawing.Size(603, 320);
            this.lvwEntries.TabIndex = 1;
            this.lvwEntries.UseCompatibleStateImageBehavior = false;
            this.lvwEntries.View = System.Windows.Forms.View.Details;
            this.lvwEntries.VirtualMode = true;
            // 
            // colStringRef
            // 
            this.colStringRef.Text = "String Ref";
            this.colStringRef.Width = 85;
            // 
            // colEntryText
            // 
            this.colEntryText.Text = "Text";
            this.colEntryText.Width = 330;
            // 
            // colSoundResRef
            // 
            this.colSoundResRef.Text = "Sound ResRef";
            this.colSoundResRef.Width = 140;
            // 
            // colEntryFlags
            // 
            this.colEntryFlags.Text = "Flags";
            this.colEntryFlags.Width = 70;
            // 
            // colSoundLength
            // 
            this.colSoundLength.Text = "Length (s)";
            this.colSoundLength.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.colSoundLength.Width = 80;
            // 
            // colEntryStatus
            // 
            this.colEntryStatus.Text = "Status";
            this.colEntryStatus.Width = 100;
            // 
            // cmsEntries
            // 
            this.cmsEntries.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuEntryAdd,
            this.mnuEntryDuplicate,
            this.mnuEntryClear,
            this.mnuEntrySeparator1,
            this.mnuEntryCopyStringRef,
            this.mnuEntryCopyText,
            this.mnuEntryCopySoundResRef,
            this.mnuEntryCopyDetails,
            this.mnuEntrySeparator2,
            this.mnuEntryPasteText,
            this.mnuEntryRevert,
            this.mnuEntrySeparator3,
            this.mnuEntryFindReferences,
            this.mnuEntryPlayAudio,
            this.mnuEntryExport,
            this.mnuEntryProperties});
            this.cmsEntries.Name = "cmsEntries";
            this.cmsEntries.Size = new System.Drawing.Size(218, 308);
            // 
            // mnuEntryAdd
            // 
            this.mnuEntryAdd.Name = "mnuEntryAdd";
            this.mnuEntryAdd.Size = new System.Drawing.Size(217, 22);
            this.mnuEntryAdd.Text = "Append New Entry";
            // 
            // mnuEntryDuplicate
            // 
            this.mnuEntryDuplicate.Name = "mnuEntryDuplicate";
            this.mnuEntryDuplicate.Size = new System.Drawing.Size(217, 22);
            this.mnuEntryDuplicate.Text = "Duplicate Entry";
            // 
            // mnuEntryClear
            // 
            this.mnuEntryClear.Name = "mnuEntryClear";
            this.mnuEntryClear.Size = new System.Drawing.Size(217, 22);
            this.mnuEntryClear.Text = "Clear Entry";
            // 
            // mnuEntrySeparator1
            // 
            this.mnuEntrySeparator1.Name = "mnuEntrySeparator1";
            this.mnuEntrySeparator1.Size = new System.Drawing.Size(214, 6);
            // 
            // mnuEntryCopyStringRef
            // 
            this.mnuEntryCopyStringRef.Name = "mnuEntryCopyStringRef";
            this.mnuEntryCopyStringRef.Size = new System.Drawing.Size(217, 22);
            this.mnuEntryCopyStringRef.Text = "Copy String Reference";
            // 
            // mnuEntryCopyText
            // 
            this.mnuEntryCopyText.Name = "mnuEntryCopyText";
            this.mnuEntryCopyText.Size = new System.Drawing.Size(217, 22);
            this.mnuEntryCopyText.Text = "Copy Text";
            // 
            // mnuEntryCopySoundResRef
            // 
            this.mnuEntryCopySoundResRef.Name = "mnuEntryCopySoundResRef";
            this.mnuEntryCopySoundResRef.Size = new System.Drawing.Size(217, 22);
            this.mnuEntryCopySoundResRef.Text = "Copy Sound ResRef";
            // 
            // mnuEntryCopyDetails
            // 
            this.mnuEntryCopyDetails.Name = "mnuEntryCopyDetails";
            this.mnuEntryCopyDetails.Size = new System.Drawing.Size(217, 22);
            this.mnuEntryCopyDetails.Text = "Copy Entry Details";
            // 
            // mnuEntrySeparator2
            // 
            this.mnuEntrySeparator2.Name = "mnuEntrySeparator2";
            this.mnuEntrySeparator2.Size = new System.Drawing.Size(214, 6);
            // 
            // mnuEntryPasteText
            // 
            this.mnuEntryPasteText.Name = "mnuEntryPasteText";
            this.mnuEntryPasteText.Size = new System.Drawing.Size(217, 22);
            this.mnuEntryPasteText.Text = "Paste Text";
            // 
            // mnuEntryRevert
            // 
            this.mnuEntryRevert.Name = "mnuEntryRevert";
            this.mnuEntryRevert.Size = new System.Drawing.Size(217, 22);
            this.mnuEntryRevert.Text = "Revert Entry";
            // 
            // mnuEntrySeparator3
            // 
            this.mnuEntrySeparator3.Name = "mnuEntrySeparator3";
            this.mnuEntrySeparator3.Size = new System.Drawing.Size(214, 6);
            // 
            // mnuEntryFindReferences
            // 
            this.mnuEntryFindReferences.Name = "mnuEntryFindReferences";
            this.mnuEntryFindReferences.Size = new System.Drawing.Size(217, 22);
            this.mnuEntryFindReferences.Text = "Find Resource References...";
            // 
            // mnuEntryPlayAudio
            // 
            this.mnuEntryPlayAudio.Name = "mnuEntryPlayAudio";
            this.mnuEntryPlayAudio.Size = new System.Drawing.Size(217, 22);
            this.mnuEntryPlayAudio.Text = "Play Associated Audio";
            // 
            // mnuEntryExport
            // 
            this.mnuEntryExport.Name = "mnuEntryExport";
            this.mnuEntryExport.Size = new System.Drawing.Size(217, 22);
            this.mnuEntryExport.Text = "Export Selected Entries...";
            // 
            // mnuEntryProperties
            // 
            this.mnuEntryProperties.Name = "mnuEntryProperties";
            this.mnuEntryProperties.Size = new System.Drawing.Size(217, 22);
            this.mnuEntryProperties.Text = "Properties";
            // 
            // pnlNavigation
            // 
            this.pnlNavigation.Controls.Add(this.lblGoToStringRef);
            this.pnlNavigation.Controls.Add(this.txtGoToStringRef);
            this.pnlNavigation.Controls.Add(this.btnGoToStringRef);
            this.pnlNavigation.Controls.Add(this.btnFirstEntry);
            this.pnlNavigation.Controls.Add(this.btnLastEntry);
            this.pnlNavigation.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlNavigation.Location = new System.Drawing.Point(0, 376);
            this.pnlNavigation.Name = "pnlNavigation";
            this.pnlNavigation.Size = new System.Drawing.Size(603, 34);
            this.pnlNavigation.TabIndex = 2;
            // 
            // lblGoToStringRef
            // 
            this.lblGoToStringRef.AutoSize = true;
            this.lblGoToStringRef.Location = new System.Drawing.Point(5, 11);
            this.lblGoToStringRef.Name = "lblGoToStringRef";
            this.lblGoToStringRef.Size = new System.Drawing.Size(57, 13);
            this.lblGoToStringRef.TabIndex = 0;
            this.lblGoToStringRef.Text = "String Ref:";
            // 
            // txtGoToStringRef
            // 
            this.txtGoToStringRef.Location = new System.Drawing.Point(70, 7);
            this.txtGoToStringRef.Name = "txtGoToStringRef";
            this.txtGoToStringRef.Size = new System.Drawing.Size(100, 20);
            this.txtGoToStringRef.TabIndex = 0;
            this.ttpEditor.SetToolTip(this.txtGoToStringRef, "Enter the string reference to navigate directly to its entry.");
            // 
            // btnGoToStringRef
            // 
            this.btnGoToStringRef.Location = new System.Drawing.Point(176, 5);
            this.btnGoToStringRef.Name = "btnGoToStringRef";
            this.btnGoToStringRef.Size = new System.Drawing.Size(64, 24);
            this.btnGoToStringRef.TabIndex = 1;
            this.btnGoToStringRef.Text = "Go To";
            this.btnGoToStringRef.UseVisualStyleBackColor = true;
            // 
            // btnFirstEntry
            // 
            this.btnFirstEntry.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFirstEntry.Location = new System.Drawing.Point(431, 5);
            this.btnFirstEntry.Name = "btnFirstEntry";
            this.btnFirstEntry.Size = new System.Drawing.Size(80, 24);
            this.btnFirstEntry.TabIndex = 2;
            this.btnFirstEntry.Text = "First Entry";
            this.btnFirstEntry.UseVisualStyleBackColor = true;
            // 
            // btnLastEntry
            // 
            this.btnLastEntry.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLastEntry.Location = new System.Drawing.Point(517, 5);
            this.btnLastEntry.Name = "btnLastEntry";
            this.btnLastEntry.Size = new System.Drawing.Size(80, 24);
            this.btnLastEntry.TabIndex = 3;
            this.btnLastEntry.Text = "Last Entry";
            this.btnLastEntry.UseVisualStyleBackColor = true;
            // 
            // pnlFilter
            // 
            this.pnlFilter.Controls.Add(this.lblFilter);
            this.pnlFilter.Controls.Add(this.txtFilter);
            this.pnlFilter.Controls.Add(this.cboEntryFilter);
            this.pnlFilter.Controls.Add(this.btnClearFilter);
            this.pnlFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilter.Location = new System.Drawing.Point(0, 24);
            this.pnlFilter.Name = "pnlFilter";
            this.pnlFilter.Size = new System.Drawing.Size(603, 32);
            this.pnlFilter.TabIndex = 0;
            // 
            // lblFilter
            // 
            this.lblFilter.AutoSize = true;
            this.lblFilter.Location = new System.Drawing.Point(5, 10);
            this.lblFilter.Name = "lblFilter";
            this.lblFilter.Size = new System.Drawing.Size(32, 13);
            this.lblFilter.TabIndex = 0;
            this.lblFilter.Text = "Filter:";
            // 
            // txtFilter
            // 
            this.txtFilter.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtFilter.Location = new System.Drawing.Point(44, 6);
            this.txtFilter.Name = "txtFilter";
            this.txtFilter.Size = new System.Drawing.Size(291, 20);
            this.txtFilter.TabIndex = 0;
            this.ttpEditor.SetToolTip(this.txtFilter, "Filter talk table entries by text or resource information.");
            // 
            // cboEntryFilter
            // 
            this.cboEntryFilter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cboEntryFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboEntryFilter.FormattingEnabled = true;
            this.cboEntryFilter.Items.AddRange(new object[] {
            "All Entries",
            "Text Entries",
            "Sound Entries",
            "Empty Entries",
            "Modified Entries",
            "New Entries",
            "Invalid Entries",
            "Missing Audio"});
            this.cboEntryFilter.Location = new System.Drawing.Point(341, 5);
            this.cboEntryFilter.Name = "cboEntryFilter";
            this.cboEntryFilter.Size = new System.Drawing.Size(180, 21);
            this.cboEntryFilter.TabIndex = 1;
            // 
            // btnClearFilter
            // 
            this.btnClearFilter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClearFilter.Location = new System.Drawing.Point(527, 4);
            this.btnClearFilter.Name = "btnClearFilter";
            this.btnClearFilter.Size = new System.Drawing.Size(70, 24);
            this.btnClearFilter.TabIndex = 2;
            this.btnClearFilter.Text = "Clear";
            this.btnClearFilter.UseVisualStyleBackColor = true;
            // 
            // lblEntries
            // 
            this.lblEntries.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblEntries.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblEntries.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblEntries.Location = new System.Drawing.Point(0, 0);
            this.lblEntries.Name = "lblEntries";
            this.lblEntries.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lblEntries.Size = new System.Drawing.Size(603, 24);
            this.lblEntries.TabIndex = 3;
            this.lblEntries.Text = "Talk Table Entries";
            this.lblEntries.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tabInspector
            // 
            this.tabInspector.Controls.Add(this.tpgText);
            this.tabInspector.Controls.Add(this.tpgAudio);
            this.tabInspector.Controls.Add(this.tpgFlags);
            this.tabInspector.Controls.Add(this.tpgProperties);
            this.tabInspector.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabInspector.Location = new System.Drawing.Point(0, 24);
            this.tabInspector.Name = "tabInspector";
            this.tabInspector.SelectedIndex = 0;
            this.tabInspector.Size = new System.Drawing.Size(401, 386);
            this.tabInspector.TabIndex = 0;
            // 
            // tpgText
            // 
            this.tpgText.Controls.Add(this.grpEntryText);
            this.tpgText.Controls.Add(this.pnlTextActions);
            this.tpgText.Controls.Add(this.pnlStringInformation);
            this.tpgText.Location = new System.Drawing.Point(4, 22);
            this.tpgText.Name = "tpgText";
            this.tpgText.Padding = new System.Windows.Forms.Padding(6);
            this.tpgText.Size = new System.Drawing.Size(393, 360);
            this.tpgText.TabIndex = 0;
            this.tpgText.Text = "Text";
            this.tpgText.UseVisualStyleBackColor = true;
            // 
            // grpEntryText
            // 
            this.grpEntryText.Controls.Add(this.rtbEntryText);
            this.grpEntryText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpEntryText.Location = new System.Drawing.Point(6, 42);
            this.grpEntryText.Name = "grpEntryText";
            this.grpEntryText.Padding = new System.Windows.Forms.Padding(6);
            this.grpEntryText.Size = new System.Drawing.Size(381, 226);
            this.grpEntryText.TabIndex = 1;
            this.grpEntryText.TabStop = false;
            this.grpEntryText.Text = "Localised String";
            // 
            // rtbEntryText
            // 
            this.rtbEntryText.AcceptsTab = true;
            this.rtbEntryText.BackColor = System.Drawing.Color.White;
            this.rtbEntryText.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.rtbEntryText.DetectUrls = false;
            this.rtbEntryText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbEntryText.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rtbEntryText.Location = new System.Drawing.Point(6, 19);
            this.rtbEntryText.Name = "rtbEntryText";
            this.rtbEntryText.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.rtbEntryText.Size = new System.Drawing.Size(369, 201);
            this.rtbEntryText.TabIndex = 0;
            this.rtbEntryText.Text = "";
            // 
            // pnlTextActions
            // 
            this.pnlTextActions.AutoScroll = true;
            this.pnlTextActions.Controls.Add(this.lblCharacterCount);
            this.pnlTextActions.Controls.Add(this.lblLineCount);
            this.pnlTextActions.Controls.Add(this.lblByteCount);
            this.pnlTextActions.Controls.Add(this.btnPreviousEntry);
            this.pnlTextActions.Controls.Add(this.btnNextEntry);
            this.pnlTextActions.Controls.Add(this.btnApplyText);
            this.pnlTextActions.Controls.Add(this.btnRevertText);
            this.pnlTextActions.Controls.Add(this.lblEntryStatus);
            this.pnlTextActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlTextActions.Location = new System.Drawing.Point(6, 268);
            this.pnlTextActions.Name = "pnlTextActions";
            this.pnlTextActions.Size = new System.Drawing.Size(381, 86);
            this.pnlTextActions.TabIndex = 2;
            // 
            // lblCharacterCount
            // 
            this.lblCharacterCount.AutoSize = true;
            this.lblCharacterCount.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblCharacterCount.Location = new System.Drawing.Point(4, 6);
            this.lblCharacterCount.Name = "lblCharacterCount";
            this.lblCharacterCount.Size = new System.Drawing.Size(70, 13);
            this.lblCharacterCount.TabIndex = 0;
            this.lblCharacterCount.Text = "Characters: 0";
            // 
            // lblLineCount
            // 
            this.lblLineCount.AutoSize = true;
            this.lblLineCount.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblLineCount.Location = new System.Drawing.Point(130, 6);
            this.lblLineCount.Name = "lblLineCount";
            this.lblLineCount.Size = new System.Drawing.Size(44, 13);
            this.lblLineCount.TabIndex = 1;
            this.lblLineCount.Text = "Lines: 0";
            // 
            // lblByteCount
            // 
            this.lblByteCount.AutoSize = true;
            this.lblByteCount.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblByteCount.Location = new System.Drawing.Point(220, 6);
            this.lblByteCount.Name = "lblByteCount";
            this.lblByteCount.Size = new System.Drawing.Size(90, 13);
            this.lblByteCount.TabIndex = 2;
            this.lblByteCount.Text = "Encoded bytes: 0";
            // 
            // btnPreviousEntry
            // 
            this.btnPreviousEntry.Location = new System.Drawing.Point(4, 25);
            this.btnPreviousEntry.Name = "btnPreviousEntry";
            this.btnPreviousEntry.Size = new System.Drawing.Size(78, 27);
            this.btnPreviousEntry.TabIndex = 0;
            this.btnPreviousEntry.Text = "Previous";
            this.btnPreviousEntry.UseVisualStyleBackColor = true;
            // 
            // btnNextEntry
            // 
            this.btnNextEntry.Location = new System.Drawing.Point(88, 25);
            this.btnNextEntry.Name = "btnNextEntry";
            this.btnNextEntry.Size = new System.Drawing.Size(65, 27);
            this.btnNextEntry.TabIndex = 1;
            this.btnNextEntry.Text = "Next";
            this.btnNextEntry.UseVisualStyleBackColor = true;
            // 
            // btnApplyText
            // 
            this.btnApplyText.Location = new System.Drawing.Point(159, 25);
            this.btnApplyText.Name = "btnApplyText";
            this.btnApplyText.Size = new System.Drawing.Size(110, 27);
            this.btnApplyText.TabIndex = 2;
            this.btnApplyText.Text = "Apply Changes";
            this.ttpEditor.SetToolTip(this.btnApplyText, "Apply the edited text to the current talk table entry.");
            this.btnApplyText.UseVisualStyleBackColor = true;
            // 
            // btnRevertText
            // 
            this.btnRevertText.Location = new System.Drawing.Point(275, 25);
            this.btnRevertText.Name = "btnRevertText";
            this.btnRevertText.Size = new System.Drawing.Size(70, 27);
            this.btnRevertText.TabIndex = 3;
            this.btnRevertText.Text = "Revert";
            this.ttpEditor.SetToolTip(this.btnRevertText, "Revert pending text changes.");
            this.btnRevertText.UseVisualStyleBackColor = true;
            // 
            // lblEntryStatus
            // 
            this.lblEntryStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblEntryStatus.AutoEllipsis = true;
            this.lblEntryStatus.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblEntryStatus.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblEntryStatus.Location = new System.Drawing.Point(4, 59);
            this.lblEntryStatus.Name = "lblEntryStatus";
            this.lblEntryStatus.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lblEntryStatus.Size = new System.Drawing.Size(371, 22);
            this.lblEntryStatus.TabIndex = 4;
            this.lblEntryStatus.Text = "Entry status: No entry selected";
            this.lblEntryStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlStringInformation
            // 
            this.pnlStringInformation.Controls.Add(this.lblStringRef);
            this.pnlStringInformation.Controls.Add(this.txtStringRef);
            this.pnlStringInformation.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlStringInformation.Location = new System.Drawing.Point(6, 6);
            this.pnlStringInformation.Name = "pnlStringInformation";
            this.pnlStringInformation.Size = new System.Drawing.Size(381, 36);
            this.pnlStringInformation.TabIndex = 0;
            // 
            // lblStringRef
            // 
            this.lblStringRef.AutoSize = true;
            this.lblStringRef.Location = new System.Drawing.Point(4, 11);
            this.lblStringRef.Name = "lblStringRef";
            this.lblStringRef.Size = new System.Drawing.Size(90, 13);
            this.lblStringRef.TabIndex = 0;
            this.lblStringRef.Text = "String Reference:";
            // 
            // txtStringRef
            // 
            this.txtStringRef.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtStringRef.BackColor = System.Drawing.Color.White;
            this.txtStringRef.Location = new System.Drawing.Point(110, 8);
            this.txtStringRef.Name = "txtStringRef";
            this.txtStringRef.ReadOnly = true;
            this.txtStringRef.Size = new System.Drawing.Size(265, 20);
            this.txtStringRef.TabIndex = 0;
            this.ttpEditor.SetToolTip(this.txtStringRef, "The permanent index of the selected talk table entry.");
            // 
            // tpgAudio
            // 
            this.tpgAudio.AutoScroll = true;
            this.tpgAudio.Controls.Add(this.grpAudioResource);
            this.tpgAudio.Controls.Add(this.grpAudioPreview);
            this.tpgAudio.Location = new System.Drawing.Point(4, 22);
            this.tpgAudio.Name = "tpgAudio";
            this.tpgAudio.Size = new System.Drawing.Size(492, 360);
            this.tpgAudio.TabIndex = 1;
            this.tpgAudio.Text = "Audio";
            this.tpgAudio.UseVisualStyleBackColor = true;
            // 
            // grpAudioResource
            // 
            this.grpAudioResource.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpAudioResource.Controls.Add(this.lblSoundResRef);
            this.grpAudioResource.Controls.Add(this.txtSoundResRef);
            this.grpAudioResource.Controls.Add(this.btnBrowseSound);
            this.grpAudioResource.Controls.Add(this.lblSoundLength);
            this.grpAudioResource.Controls.Add(this.txtSoundLength);
            this.grpAudioResource.Controls.Add(this.lblSoundLengthUnits);
            this.grpAudioResource.Controls.Add(this.lblVolumeVariance);
            this.grpAudioResource.Controls.Add(this.txtVolumeVariance);
            this.grpAudioResource.Controls.Add(this.lblPitchVariance);
            this.grpAudioResource.Controls.Add(this.txtPitchVariance);
            this.grpAudioResource.Location = new System.Drawing.Point(8, 8);
            this.grpAudioResource.Name = "grpAudioResource";
            this.grpAudioResource.Size = new System.Drawing.Size(768, 144);
            this.grpAudioResource.TabIndex = 0;
            this.grpAudioResource.TabStop = false;
            this.grpAudioResource.Text = "Sound Resource";
            // 
            // lblSoundResRef
            // 
            this.lblSoundResRef.AutoSize = true;
            this.lblSoundResRef.Location = new System.Drawing.Point(10, 24);
            this.lblSoundResRef.Name = "lblSoundResRef";
            this.lblSoundResRef.Size = new System.Drawing.Size(80, 13);
            this.lblSoundResRef.TabIndex = 0;
            this.lblSoundResRef.Text = "Sound ResRef:";
            // 
            // txtSoundResRef
            // 
            this.txtSoundResRef.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSoundResRef.Location = new System.Drawing.Point(120, 21);
            this.txtSoundResRef.MaxLength = 16;
            this.txtSoundResRef.Name = "txtSoundResRef";
            this.txtSoundResRef.Size = new System.Drawing.Size(544, 20);
            this.txtSoundResRef.TabIndex = 0;
            this.ttpEditor.SetToolTip(this.txtSoundResRef, "The associated sound resource reference, without a file extension.");
            // 
            // btnBrowseSound
            // 
            this.btnBrowseSound.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBrowseSound.Location = new System.Drawing.Point(670, 19);
            this.btnBrowseSound.Name = "btnBrowseSound";
            this.btnBrowseSound.Size = new System.Drawing.Size(88, 24);
            this.btnBrowseSound.TabIndex = 1;
            this.btnBrowseSound.Text = "Browse...";
            this.btnBrowseSound.UseVisualStyleBackColor = true;
            // 
            // lblSoundLength
            // 
            this.lblSoundLength.AutoSize = true;
            this.lblSoundLength.Location = new System.Drawing.Point(10, 52);
            this.lblSoundLength.Name = "lblSoundLength";
            this.lblSoundLength.Size = new System.Drawing.Size(77, 13);
            this.lblSoundLength.TabIndex = 2;
            this.lblSoundLength.Text = "Sound Length:";
            // 
            // txtSoundLength
            // 
            this.txtSoundLength.Location = new System.Drawing.Point(120, 49);
            this.txtSoundLength.Name = "txtSoundLength";
            this.txtSoundLength.Size = new System.Drawing.Size(100, 20);
            this.txtSoundLength.TabIndex = 2;
            this.ttpEditor.SetToolTip(this.txtSoundLength, "The stored duration of the associated sound in seconds.");
            // 
            // lblSoundLengthUnits
            // 
            this.lblSoundLengthUnits.AutoSize = true;
            this.lblSoundLengthUnits.Location = new System.Drawing.Point(226, 52);
            this.lblSoundLengthUnits.Name = "lblSoundLengthUnits";
            this.lblSoundLengthUnits.Size = new System.Drawing.Size(49, 13);
            this.lblSoundLengthUnits.TabIndex = 3;
            this.lblSoundLengthUnits.Text = "Seconds";
            // 
            // lblVolumeVariance
            // 
            this.lblVolumeVariance.AutoSize = true;
            this.lblVolumeVariance.Location = new System.Drawing.Point(10, 80);
            this.lblVolumeVariance.Name = "lblVolumeVariance";
            this.lblVolumeVariance.Size = new System.Drawing.Size(90, 13);
            this.lblVolumeVariance.TabIndex = 4;
            this.lblVolumeVariance.Text = "Volume Variance:";
            // 
            // txtVolumeVariance
            // 
            this.txtVolumeVariance.Location = new System.Drawing.Point(120, 77);
            this.txtVolumeVariance.Name = "txtVolumeVariance";
            this.txtVolumeVariance.Size = new System.Drawing.Size(100, 20);
            this.txtVolumeVariance.TabIndex = 3;
            this.ttpEditor.SetToolTip(this.txtVolumeVariance, "The raw volume variance value stored in the entry.");
            // 
            // lblPitchVariance
            // 
            this.lblPitchVariance.AutoSize = true;
            this.lblPitchVariance.Location = new System.Drawing.Point(10, 108);
            this.lblPitchVariance.Name = "lblPitchVariance";
            this.lblPitchVariance.Size = new System.Drawing.Size(79, 13);
            this.lblPitchVariance.TabIndex = 5;
            this.lblPitchVariance.Text = "Pitch Variance:";
            // 
            // txtPitchVariance
            // 
            this.txtPitchVariance.Location = new System.Drawing.Point(120, 105);
            this.txtPitchVariance.Name = "txtPitchVariance";
            this.txtPitchVariance.Size = new System.Drawing.Size(100, 20);
            this.txtPitchVariance.TabIndex = 4;
            this.ttpEditor.SetToolTip(this.txtPitchVariance, "The raw pitch variance value stored in the entry.");
            // 
            // grpAudioPreview
            // 
            this.grpAudioPreview.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpAudioPreview.Controls.Add(this.lblAudioStatus);
            this.grpAudioPreview.Controls.Add(this.trkAudioPosition);
            this.grpAudioPreview.Controls.Add(this.lblAudioPosition);
            this.grpAudioPreview.Controls.Add(this.btnPlayAudio);
            this.grpAudioPreview.Controls.Add(this.btnPauseAudio);
            this.grpAudioPreview.Controls.Add(this.btnStopAudio);
            this.grpAudioPreview.Controls.Add(this.btnResolveAudio);
            this.grpAudioPreview.Controls.Add(this.btnCalculateDuration);
            this.grpAudioPreview.Location = new System.Drawing.Point(8, 160);
            this.grpAudioPreview.Name = "grpAudioPreview";
            this.grpAudioPreview.Size = new System.Drawing.Size(768, 180);
            this.grpAudioPreview.TabIndex = 1;
            this.grpAudioPreview.TabStop = false;
            this.grpAudioPreview.Text = "Audio Preview";
            // 
            // lblAudioStatus
            // 
            this.lblAudioStatus.AutoSize = true;
            this.lblAudioStatus.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblAudioStatus.Location = new System.Drawing.Point(10, 23);
            this.lblAudioStatus.Name = "lblAudioStatus";
            this.lblAudioStatus.Size = new System.Drawing.Size(132, 13);
            this.lblAudioStatus.TabIndex = 0;
            this.lblAudioStatus.Text = "No audio resource loaded.";
            // 
            // trkAudioPosition
            // 
            this.trkAudioPosition.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.trkAudioPosition.AutoSize = false;
            this.trkAudioPosition.Location = new System.Drawing.Point(10, 42);
            this.trkAudioPosition.Maximum = 1000;
            this.trkAudioPosition.Name = "trkAudioPosition";
            this.trkAudioPosition.Size = new System.Drawing.Size(748, 32);
            this.trkAudioPosition.TabIndex = 0;
            this.trkAudioPosition.TickStyle = System.Windows.Forms.TickStyle.None;
            // 
            // lblAudioPosition
            // 
            this.lblAudioPosition.AutoSize = true;
            this.lblAudioPosition.Location = new System.Drawing.Point(10, 77);
            this.lblAudioPosition.Name = "lblAudioPosition";
            this.lblAudioPosition.Size = new System.Drawing.Size(114, 13);
            this.lblAudioPosition.TabIndex = 1;
            this.lblAudioPosition.Text = "00:00.000 / 00:00.000";
            // 
            // btnPlayAudio
            // 
            this.btnPlayAudio.Location = new System.Drawing.Point(10, 102);
            this.btnPlayAudio.Name = "btnPlayAudio";
            this.btnPlayAudio.Size = new System.Drawing.Size(80, 27);
            this.btnPlayAudio.TabIndex = 1;
            this.btnPlayAudio.Text = "Play";
            this.btnPlayAudio.UseVisualStyleBackColor = true;
            // 
            // btnPauseAudio
            // 
            this.btnPauseAudio.Location = new System.Drawing.Point(96, 102);
            this.btnPauseAudio.Name = "btnPauseAudio";
            this.btnPauseAudio.Size = new System.Drawing.Size(80, 27);
            this.btnPauseAudio.TabIndex = 2;
            this.btnPauseAudio.Text = "Pause";
            this.btnPauseAudio.UseVisualStyleBackColor = true;
            // 
            // btnStopAudio
            // 
            this.btnStopAudio.Location = new System.Drawing.Point(182, 102);
            this.btnStopAudio.Name = "btnStopAudio";
            this.btnStopAudio.Size = new System.Drawing.Size(80, 27);
            this.btnStopAudio.TabIndex = 3;
            this.btnStopAudio.Text = "Stop";
            this.btnStopAudio.UseVisualStyleBackColor = true;
            // 
            // btnResolveAudio
            // 
            this.btnResolveAudio.Location = new System.Drawing.Point(10, 138);
            this.btnResolveAudio.Name = "btnResolveAudio";
            this.btnResolveAudio.Size = new System.Drawing.Size(130, 27);
            this.btnResolveAudio.TabIndex = 4;
            this.btnResolveAudio.Text = "Resolve Resource";
            this.btnResolveAudio.UseVisualStyleBackColor = true;
            // 
            // btnCalculateDuration
            // 
            this.btnCalculateDuration.Location = new System.Drawing.Point(146, 138);
            this.btnCalculateDuration.Name = "btnCalculateDuration";
            this.btnCalculateDuration.Size = new System.Drawing.Size(140, 27);
            this.btnCalculateDuration.TabIndex = 5;
            this.btnCalculateDuration.Text = "Calculate Duration";
            this.ttpEditor.SetToolTip(this.btnCalculateDuration, "Determine the duration of the resolved audio resource.");
            this.btnCalculateDuration.UseVisualStyleBackColor = true;
            // 
            // tpgFlags
            // 
            this.tpgFlags.AutoScroll = true;
            this.tpgFlags.Controls.Add(this.grpEntryFlags);
            this.tpgFlags.Controls.Add(this.grpEntryStorage);
            this.tpgFlags.Location = new System.Drawing.Point(4, 22);
            this.tpgFlags.Name = "tpgFlags";
            this.tpgFlags.Size = new System.Drawing.Size(492, 360);
            this.tpgFlags.TabIndex = 2;
            this.tpgFlags.Text = "Flags";
            this.tpgFlags.UseVisualStyleBackColor = true;
            // 
            // grpEntryFlags
            // 
            this.grpEntryFlags.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpEntryFlags.Controls.Add(this.chkTextPresent);
            this.grpEntryFlags.Controls.Add(this.chkSoundPresent);
            this.grpEntryFlags.Controls.Add(this.chkSoundLengthPresent);
            this.grpEntryFlags.Controls.Add(this.lblRawFlags);
            this.grpEntryFlags.Controls.Add(this.txtRawFlags);
            this.grpEntryFlags.Controls.Add(this.lblFlagDescription);
            this.grpEntryFlags.Location = new System.Drawing.Point(8, 8);
            this.grpEntryFlags.Name = "grpEntryFlags";
            this.grpEntryFlags.Size = new System.Drawing.Size(768, 184);
            this.grpEntryFlags.TabIndex = 0;
            this.grpEntryFlags.TabStop = false;
            this.grpEntryFlags.Text = "Talk Table Entry Flags";
            // 
            // chkTextPresent
            // 
            this.chkTextPresent.AutoSize = true;
            this.chkTextPresent.Location = new System.Drawing.Point(12, 23);
            this.chkTextPresent.Name = "chkTextPresent";
            this.chkTextPresent.Size = new System.Drawing.Size(154, 17);
            this.chkTextPresent.TabIndex = 0;
            this.chkTextPresent.Text = "Text Present (0x00000001)";
            this.chkTextPresent.UseVisualStyleBackColor = true;
            // 
            // chkSoundPresent
            // 
            this.chkSoundPresent.AutoSize = true;
            this.chkSoundPresent.Location = new System.Drawing.Point(12, 49);
            this.chkSoundPresent.Name = "chkSoundPresent";
            this.chkSoundPresent.Size = new System.Drawing.Size(164, 17);
            this.chkSoundPresent.TabIndex = 1;
            this.chkSoundPresent.Text = "Sound Present (0x00000002)";
            this.chkSoundPresent.UseVisualStyleBackColor = true;
            // 
            // chkSoundLengthPresent
            // 
            this.chkSoundLengthPresent.AutoSize = true;
            this.chkSoundLengthPresent.Location = new System.Drawing.Point(12, 75);
            this.chkSoundLengthPresent.Name = "chkSoundLengthPresent";
            this.chkSoundLengthPresent.Size = new System.Drawing.Size(200, 17);
            this.chkSoundLengthPresent.TabIndex = 2;
            this.chkSoundLengthPresent.Text = "Sound Length Present (0x00000004)";
            this.chkSoundLengthPresent.UseVisualStyleBackColor = true;
            // 
            // lblRawFlags
            // 
            this.lblRawFlags.AutoSize = true;
            this.lblRawFlags.Location = new System.Drawing.Point(12, 108);
            this.lblRawFlags.Name = "lblRawFlags";
            this.lblRawFlags.Size = new System.Drawing.Size(60, 13);
            this.lblRawFlags.TabIndex = 3;
            this.lblRawFlags.Text = "Raw Flags:";
            // 
            // txtRawFlags
            // 
            this.txtRawFlags.Location = new System.Drawing.Point(120, 105);
            this.txtRawFlags.Name = "txtRawFlags";
            this.txtRawFlags.Size = new System.Drawing.Size(180, 20);
            this.txtRawFlags.TabIndex = 3;
            this.txtRawFlags.Text = "0x00000000";
            this.ttpEditor.SetToolTip(this.txtRawFlags, "The complete 32-bit entry flag value.");
            // 
            // lblFlagDescription
            // 
            this.lblFlagDescription.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblFlagDescription.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblFlagDescription.Location = new System.Drawing.Point(12, 136);
            this.lblFlagDescription.Name = "lblFlagDescription";
            this.lblFlagDescription.Size = new System.Drawing.Size(744, 36);
            this.lblFlagDescription.TabIndex = 4;
            this.lblFlagDescription.Text = "Entry flags describe the available text and sound data. Unrecognised flag bits sh" +
    "ould be preserved.";
            // 
            // grpEntryStorage
            // 
            this.grpEntryStorage.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpEntryStorage.Controls.Add(this.lblTextOffset);
            this.grpEntryStorage.Controls.Add(this.txtTextOffset);
            this.grpEntryStorage.Controls.Add(this.lblTextSize);
            this.grpEntryStorage.Controls.Add(this.txtTextSize);
            this.grpEntryStorage.Controls.Add(this.lblAbsoluteOffset);
            this.grpEntryStorage.Controls.Add(this.txtAbsoluteOffset);
            this.grpEntryStorage.Location = new System.Drawing.Point(8, 200);
            this.grpEntryStorage.Name = "grpEntryStorage";
            this.grpEntryStorage.Size = new System.Drawing.Size(768, 116);
            this.grpEntryStorage.TabIndex = 1;
            this.grpEntryStorage.TabStop = false;
            this.grpEntryStorage.Text = "Binary Storage Information";
            // 
            // lblTextOffset
            // 
            this.lblTextOffset.AutoSize = true;
            this.lblTextOffset.Location = new System.Drawing.Point(12, 24);
            this.lblTextOffset.Name = "lblTextOffset";
            this.lblTextOffset.Size = new System.Drawing.Size(104, 13);
            this.lblTextOffset.TabIndex = 0;
            this.lblTextOffset.Text = "Relative Text Offset:";
            // 
            // txtTextOffset
            // 
            this.txtTextOffset.BackColor = System.Drawing.Color.White;
            this.txtTextOffset.Location = new System.Drawing.Point(150, 21);
            this.txtTextOffset.Name = "txtTextOffset";
            this.txtTextOffset.ReadOnly = true;
            this.txtTextOffset.Size = new System.Drawing.Size(180, 20);
            this.txtTextOffset.TabIndex = 0;
            this.ttpEditor.SetToolTip(this.txtTextOffset, "The relative offset of the string within the talk table text data.");
            // 
            // lblTextSize
            // 
            this.lblTextSize.AutoSize = true;
            this.lblTextSize.Location = new System.Drawing.Point(12, 52);
            this.lblTextSize.Name = "lblTextSize";
            this.lblTextSize.Size = new System.Drawing.Size(89, 13);
            this.lblTextSize.TabIndex = 1;
            this.lblTextSize.Text = "Text Size (Bytes):";
            // 
            // txtTextSize
            // 
            this.txtTextSize.BackColor = System.Drawing.Color.White;
            this.txtTextSize.Location = new System.Drawing.Point(150, 49);
            this.txtTextSize.Name = "txtTextSize";
            this.txtTextSize.ReadOnly = true;
            this.txtTextSize.Size = new System.Drawing.Size(180, 20);
            this.txtTextSize.TabIndex = 1;
            this.ttpEditor.SetToolTip(this.txtTextSize, "The encoded byte length of the string in the source file.");
            // 
            // lblAbsoluteOffset
            // 
            this.lblAbsoluteOffset.AutoSize = true;
            this.lblAbsoluteOffset.Location = new System.Drawing.Point(12, 80);
            this.lblAbsoluteOffset.Name = "lblAbsoluteOffset";
            this.lblAbsoluteOffset.Size = new System.Drawing.Size(101, 13);
            this.lblAbsoluteOffset.TabIndex = 2;
            this.lblAbsoluteOffset.Text = "Absolute File Offset:";
            // 
            // txtAbsoluteOffset
            // 
            this.txtAbsoluteOffset.BackColor = System.Drawing.Color.White;
            this.txtAbsoluteOffset.Location = new System.Drawing.Point(150, 77);
            this.txtAbsoluteOffset.Name = "txtAbsoluteOffset";
            this.txtAbsoluteOffset.ReadOnly = true;
            this.txtAbsoluteOffset.Size = new System.Drawing.Size(180, 20);
            this.txtAbsoluteOffset.TabIndex = 2;
            this.ttpEditor.SetToolTip(this.txtAbsoluteOffset, "The absolute position of the string within the source file.");
            // 
            // tpgProperties
            // 
            this.tpgProperties.Controls.Add(this.prgEntryProperties);
            this.tpgProperties.Location = new System.Drawing.Point(4, 22);
            this.tpgProperties.Name = "tpgProperties";
            this.tpgProperties.Padding = new System.Windows.Forms.Padding(3);
            this.tpgProperties.Size = new System.Drawing.Size(492, 360);
            this.tpgProperties.TabIndex = 3;
            this.tpgProperties.Text = "Properties";
            this.tpgProperties.UseVisualStyleBackColor = true;
            // 
            // prgEntryProperties
            // 
            this.prgEntryProperties.Dock = System.Windows.Forms.DockStyle.Fill;
            this.prgEntryProperties.Location = new System.Drawing.Point(3, 3);
            this.prgEntryProperties.Name = "prgEntryProperties";
            this.prgEntryProperties.PropertySort = System.Windows.Forms.PropertySort.Categorized;
            this.prgEntryProperties.Size = new System.Drawing.Size(486, 354);
            this.prgEntryProperties.TabIndex = 0;
            // 
            // lblInspector
            // 
            this.lblInspector.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblInspector.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblInspector.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblInspector.Location = new System.Drawing.Point(0, 0);
            this.lblInspector.Name = "lblInspector";
            this.lblInspector.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lblInspector.Size = new System.Drawing.Size(401, 24);
            this.lblInspector.TabIndex = 1;
            this.lblInspector.Text = "String Entry Inspector";
            this.lblInspector.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tabDiagnostics
            // 
            this.tabDiagnostics.Controls.Add(this.tpgOutput);
            this.tabDiagnostics.Controls.Add(this.tpgValidation);
            this.tabDiagnostics.Controls.Add(this.tpgSearchResults);
            this.tabDiagnostics.Controls.Add(this.tpgChangeHistory);
            this.tabDiagnostics.Controls.Add(this.tpgTableProperties);
            this.tabDiagnostics.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabDiagnostics.Location = new System.Drawing.Point(0, 0);
            this.tabDiagnostics.Name = "tabDiagnostics";
            this.tabDiagnostics.SelectedIndex = 0;
            this.tabDiagnostics.Size = new System.Drawing.Size(1010, 104);
            this.tabDiagnostics.TabIndex = 0;
            // 
            // tpgOutput
            // 
            this.tpgOutput.Controls.Add(this.rtbOutput);
            this.tpgOutput.Location = new System.Drawing.Point(4, 22);
            this.tpgOutput.Name = "tpgOutput";
            this.tpgOutput.Padding = new System.Windows.Forms.Padding(3);
            this.tpgOutput.Size = new System.Drawing.Size(1002, 78);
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
            this.rtbOutput.Location = new System.Drawing.Point(3, 3);
            this.rtbOutput.Name = "rtbOutput";
            this.rtbOutput.ReadOnly = true;
            this.rtbOutput.Size = new System.Drawing.Size(996, 72);
            this.rtbOutput.TabIndex = 0;
            this.rtbOutput.Text = "Odyssey Talk Table Editor - Ready.\nNo talk table resource has been loaded.";
            this.rtbOutput.WordWrap = false;
            // 
            // tpgValidation
            // 
            this.tpgValidation.Controls.Add(this.lvwValidation);
            this.tpgValidation.Location = new System.Drawing.Point(4, 22);
            this.tpgValidation.Name = "tpgValidation";
            this.tpgValidation.Padding = new System.Windows.Forms.Padding(3);
            this.tpgValidation.Size = new System.Drawing.Size(1248, 78);
            this.tpgValidation.TabIndex = 1;
            this.tpgValidation.Text = "Validation Results";
            this.tpgValidation.UseVisualStyleBackColor = true;
            // 
            // lvwValidation
            // 
            this.lvwValidation.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colValidationSeverity,
            this.colValidationCode,
            this.colValidationStringRef,
            this.colValidationDescription});
            this.lvwValidation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwValidation.FullRowSelect = true;
            this.lvwValidation.GridLines = true;
            this.lvwValidation.HideSelection = false;
            this.lvwValidation.Location = new System.Drawing.Point(3, 3);
            this.lvwValidation.Name = "lvwValidation";
            this.lvwValidation.ShowItemToolTips = true;
            this.lvwValidation.Size = new System.Drawing.Size(1242, 72);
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
            this.colValidationCode.Width = 120;
            // 
            // colValidationStringRef
            // 
            this.colValidationStringRef.Text = "String Ref";
            this.colValidationStringRef.Width = 100;
            // 
            // colValidationDescription
            // 
            this.colValidationDescription.Text = "Description";
            this.colValidationDescription.Width = 900;
            // 
            // tpgSearchResults
            // 
            this.tpgSearchResults.Controls.Add(this.lvwSearchResults);
            this.tpgSearchResults.Location = new System.Drawing.Point(4, 22);
            this.tpgSearchResults.Name = "tpgSearchResults";
            this.tpgSearchResults.Padding = new System.Windows.Forms.Padding(3);
            this.tpgSearchResults.Size = new System.Drawing.Size(1248, 78);
            this.tpgSearchResults.TabIndex = 2;
            this.tpgSearchResults.Text = "Search Results";
            this.tpgSearchResults.UseVisualStyleBackColor = true;
            // 
            // lvwSearchResults
            // 
            this.lvwSearchResults.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colSearchStringRef,
            this.colSearchField,
            this.colSearchValue});
            this.lvwSearchResults.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwSearchResults.FullRowSelect = true;
            this.lvwSearchResults.GridLines = true;
            this.lvwSearchResults.HideSelection = false;
            this.lvwSearchResults.Location = new System.Drawing.Point(3, 3);
            this.lvwSearchResults.Name = "lvwSearchResults";
            this.lvwSearchResults.ShowItemToolTips = true;
            this.lvwSearchResults.Size = new System.Drawing.Size(1242, 72);
            this.lvwSearchResults.TabIndex = 0;
            this.lvwSearchResults.UseCompatibleStateImageBehavior = false;
            this.lvwSearchResults.View = System.Windows.Forms.View.Details;
            // 
            // colSearchStringRef
            // 
            this.colSearchStringRef.Text = "String Ref";
            this.colSearchStringRef.Width = 100;
            // 
            // colSearchField
            // 
            this.colSearchField.Text = "Field";
            this.colSearchField.Width = 180;
            // 
            // colSearchValue
            // 
            this.colSearchValue.Text = "Matching Value";
            this.colSearchValue.Width = 930;
            // 
            // tpgChangeHistory
            // 
            this.tpgChangeHistory.Controls.Add(this.lvwChangeHistory);
            this.tpgChangeHistory.Location = new System.Drawing.Point(4, 22);
            this.tpgChangeHistory.Name = "tpgChangeHistory";
            this.tpgChangeHistory.Padding = new System.Windows.Forms.Padding(3);
            this.tpgChangeHistory.Size = new System.Drawing.Size(1248, 78);
            this.tpgChangeHistory.TabIndex = 3;
            this.tpgChangeHistory.Text = "Change History";
            this.tpgChangeHistory.UseVisualStyleBackColor = true;
            // 
            // lvwChangeHistory
            // 
            this.lvwChangeHistory.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colChangeTime,
            this.colChangeStringRef,
            this.colChangeField,
            this.colChangeOriginal,
            this.colChangeCurrent});
            this.lvwChangeHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwChangeHistory.FullRowSelect = true;
            this.lvwChangeHistory.GridLines = true;
            this.lvwChangeHistory.HideSelection = false;
            this.lvwChangeHistory.Location = new System.Drawing.Point(3, 3);
            this.lvwChangeHistory.Name = "lvwChangeHistory";
            this.lvwChangeHistory.Size = new System.Drawing.Size(1242, 72);
            this.lvwChangeHistory.TabIndex = 0;
            this.lvwChangeHistory.UseCompatibleStateImageBehavior = false;
            this.lvwChangeHistory.View = System.Windows.Forms.View.Details;
            // 
            // colChangeTime
            // 
            this.colChangeTime.Text = "Time";
            this.colChangeTime.Width = 100;
            // 
            // colChangeStringRef
            // 
            this.colChangeStringRef.Text = "String Ref";
            this.colChangeStringRef.Width = 100;
            // 
            // colChangeField
            // 
            this.colChangeField.Text = "Field";
            this.colChangeField.Width = 140;
            // 
            // colChangeOriginal
            // 
            this.colChangeOriginal.Text = "Original Value";
            this.colChangeOriginal.Width = 435;
            // 
            // colChangeCurrent
            // 
            this.colChangeCurrent.Text = "Current Value";
            this.colChangeCurrent.Width = 435;
            // 
            // tpgTableProperties
            // 
            this.tpgTableProperties.Controls.Add(this.prgTableProperties);
            this.tpgTableProperties.Location = new System.Drawing.Point(4, 22);
            this.tpgTableProperties.Name = "tpgTableProperties";
            this.tpgTableProperties.Padding = new System.Windows.Forms.Padding(3);
            this.tpgTableProperties.Size = new System.Drawing.Size(1248, 78);
            this.tpgTableProperties.TabIndex = 4;
            this.tpgTableProperties.Text = "Table Properties";
            this.tpgTableProperties.UseVisualStyleBackColor = true;
            // 
            // prgTableProperties
            // 
            this.prgTableProperties.Dock = System.Windows.Forms.DockStyle.Fill;
            this.prgTableProperties.Location = new System.Drawing.Point(3, 3);
            this.prgTableProperties.Name = "prgTableProperties";
            this.prgTableProperties.PropertySort = System.Windows.Forms.PropertySort.Categorized;
            this.prgTableProperties.Size = new System.Drawing.Size(1242, 72);
            this.prgTableProperties.TabIndex = 0;
            // 
            // stsEditor
            // 
            this.stsEditor.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.stlStatus,
            this.stlEntryCount,
            this.stlFilteredCount,
            this.stlModifiedCount,
            this.stlLanguage,
            this.stlModified,
            this.stpEditorProgress});
            this.stsEditor.Location = new System.Drawing.Point(0, 698);
            this.stsEditor.Name = "stsEditor";
            this.stsEditor.Size = new System.Drawing.Size(1034, 22);
            this.stsEditor.TabIndex = 4;
            // 
            // stlStatus
            // 
            this.stlStatus.Name = "stlStatus";
            this.stlStatus.Size = new System.Drawing.Size(496, 17);
            this.stlStatus.Spring = true;
            this.stlStatus.Text = "Ready";
            this.stlStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // stlEntryCount
            // 
            this.stlEntryCount.Name = "stlEntryCount";
            this.stlEntryCount.Size = new System.Drawing.Size(54, 17);
            this.stlEntryCount.Text = "Entries: 0";
            // 
            // stlFilteredCount
            // 
            this.stlFilteredCount.Name = "stlFilteredCount";
            this.stlFilteredCount.Size = new System.Drawing.Size(53, 17);
            this.stlFilteredCount.Text = "Visible: 0";
            // 
            // stlModifiedCount
            // 
            this.stlModifiedCount.Name = "stlModifiedCount";
            this.stlModifiedCount.Size = new System.Drawing.Size(67, 17);
            this.stlModifiedCount.Text = "Modified: 0";
            // 
            // stlLanguage
            // 
            this.stlLanguage.Name = "stlLanguage";
            this.stlLanguage.Size = new System.Drawing.Size(127, 17);
            this.stlLanguage.Text = "Language: Unspecified";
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
            // OdysseyTalkTableEditorForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1034, 720);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.tlsEditor);
            this.Controls.Add(this.grpResource);
            this.Controls.Add(this.spcMain);
            this.Controls.Add(this.stsEditor);
            this.MinimumSize = new System.Drawing.Size(1050, 650);
            this.Name = "OdysseyTalkTableEditorForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Odyssey Desktop - Talk Table Editor";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.tlsEditor.ResumeLayout(false);
            this.tlsEditor.PerformLayout();
            this.grpResource.ResumeLayout(false);
            this.grpResource.PerformLayout();
            this.spcMain.Panel1.ResumeLayout(false);
            this.spcMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcMain)).EndInit();
            this.spcMain.ResumeLayout(false);
            this.spcWorkspace.Panel1.ResumeLayout(false);
            this.spcWorkspace.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcWorkspace)).EndInit();
            this.spcWorkspace.ResumeLayout(false);
            this.cmsEntries.ResumeLayout(false);
            this.pnlNavigation.ResumeLayout(false);
            this.pnlNavigation.PerformLayout();
            this.pnlFilter.ResumeLayout(false);
            this.pnlFilter.PerformLayout();
            this.tabInspector.ResumeLayout(false);
            this.tpgText.ResumeLayout(false);
            this.grpEntryText.ResumeLayout(false);
            this.pnlTextActions.ResumeLayout(false);
            this.pnlTextActions.PerformLayout();
            this.pnlStringInformation.ResumeLayout(false);
            this.pnlStringInformation.PerformLayout();
            this.tpgAudio.ResumeLayout(false);
            this.grpAudioResource.ResumeLayout(false);
            this.grpAudioResource.PerformLayout();
            this.grpAudioPreview.ResumeLayout(false);
            this.grpAudioPreview.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trkAudioPosition)).EndInit();
            this.tpgFlags.ResumeLayout(false);
            this.grpEntryFlags.ResumeLayout(false);
            this.grpEntryFlags.PerformLayout();
            this.grpEntryStorage.ResumeLayout(false);
            this.grpEntryStorage.PerformLayout();
            this.tpgProperties.ResumeLayout(false);
            this.tabDiagnostics.ResumeLayout(false);
            this.tpgOutput.ResumeLayout(false);
            this.tpgValidation.ResumeLayout(false);
            this.tpgSearchResults.ResumeLayout(false);
            this.tpgChangeHistory.ResumeLayout(false);
            this.tpgTableProperties.ResumeLayout(false);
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
        private System.Windows.Forms.ToolStripSeparator tlsSeparator1;
        private System.Windows.Forms.ToolStripButton tsbUndo;
        private System.Windows.Forms.ToolStripButton tsbRedo;
        private System.Windows.Forms.ToolStripSeparator tlsSeparator2;
        private System.Windows.Forms.ToolStripButton tsbAddEntry;
        private System.Windows.Forms.ToolStripButton tsbClearEntry;
        private System.Windows.Forms.ToolStripButton tsbDuplicateEntry;
        private System.Windows.Forms.ToolStripSeparator tlsSeparator3;
        private System.Windows.Forms.ToolStripButton tsbFind;
        private System.Windows.Forms.ToolStripButton tsbReplace;
        private System.Windows.Forms.ToolStripButton tsbGoToStringRef;
        private System.Windows.Forms.ToolStripSeparator tlsSeparator4;
        private System.Windows.Forms.ToolStripButton tsbImport;
        private System.Windows.Forms.ToolStripButton tsbExport;
        private System.Windows.Forms.ToolStripButton tsbValidate;

        private System.Windows.Forms.GroupBox grpResource;
        private System.Windows.Forms.Label lblResourceName;
        private System.Windows.Forms.TextBox txtResourceName;
        private System.Windows.Forms.Label lblTargetGame;
        private System.Windows.Forms.ComboBox cboTargetGame;
        private System.Windows.Forms.Label lblLanguage;
        private System.Windows.Forms.ComboBox cboLanguage;

        private System.Windows.Forms.SplitContainer spcMain;
        private System.Windows.Forms.SplitContainer spcWorkspace;

        private System.Windows.Forms.Label lblEntries;
        private System.Windows.Forms.Panel pnlFilter;
        private System.Windows.Forms.Label lblFilter;
        private System.Windows.Forms.TextBox txtFilter;
        private System.Windows.Forms.ComboBox cboEntryFilter;
        private System.Windows.Forms.Button btnClearFilter;

        private System.Windows.Forms.Panel pnlNavigation;
        private System.Windows.Forms.Label lblGoToStringRef;
        private System.Windows.Forms.TextBox txtGoToStringRef;
        private System.Windows.Forms.Button btnGoToStringRef;
        private System.Windows.Forms.Button btnFirstEntry;
        private System.Windows.Forms.Button btnLastEntry;

        private System.Windows.Forms.ListView lvwEntries;
        private System.Windows.Forms.ColumnHeader colStringRef;
        private System.Windows.Forms.ColumnHeader colEntryText;
        private System.Windows.Forms.ColumnHeader colSoundResRef;
        private System.Windows.Forms.ColumnHeader colEntryFlags;
        private System.Windows.Forms.ColumnHeader colSoundLength;
        private System.Windows.Forms.ColumnHeader colEntryStatus;

        private System.Windows.Forms.Label lblInspector;
        private System.Windows.Forms.TabControl tabInspector;
        private System.Windows.Forms.TabPage tpgText;
        private System.Windows.Forms.TabPage tpgAudio;
        private System.Windows.Forms.TabPage tpgFlags;
        private System.Windows.Forms.TabPage tpgProperties;

        private System.Windows.Forms.Panel pnlStringInformation;
        private System.Windows.Forms.Label lblStringRef;
        private System.Windows.Forms.TextBox txtStringRef;

        private System.Windows.Forms.GroupBox grpEntryText;
        private System.Windows.Forms.RichTextBox rtbEntryText;

        private System.Windows.Forms.Panel pnlTextActions;
        private System.Windows.Forms.Label lblCharacterCount;
        private System.Windows.Forms.Label lblLineCount;
        private System.Windows.Forms.Label lblByteCount;
        private System.Windows.Forms.Button btnPreviousEntry;
        private System.Windows.Forms.Button btnNextEntry;
        private System.Windows.Forms.Button btnApplyText;
        private System.Windows.Forms.Button btnRevertText;
        private System.Windows.Forms.Label lblEntryStatus;

        private System.Windows.Forms.GroupBox grpAudioResource;
        private System.Windows.Forms.Label lblSoundResRef;
        private System.Windows.Forms.TextBox txtSoundResRef;
        private System.Windows.Forms.Button btnBrowseSound;
        private System.Windows.Forms.Label lblSoundLength;
        private System.Windows.Forms.TextBox txtSoundLength;
        private System.Windows.Forms.Label lblSoundLengthUnits;
        private System.Windows.Forms.Label lblVolumeVariance;
        private System.Windows.Forms.TextBox txtVolumeVariance;
        private System.Windows.Forms.Label lblPitchVariance;
        private System.Windows.Forms.TextBox txtPitchVariance;

        private System.Windows.Forms.GroupBox grpAudioPreview;
        private System.Windows.Forms.Label lblAudioStatus;
        private System.Windows.Forms.TrackBar trkAudioPosition;
        private System.Windows.Forms.Label lblAudioPosition;
        private System.Windows.Forms.Button btnPlayAudio;
        private System.Windows.Forms.Button btnPauseAudio;
        private System.Windows.Forms.Button btnStopAudio;
        private System.Windows.Forms.Button btnResolveAudio;
        private System.Windows.Forms.Button btnCalculateDuration;

        private System.Windows.Forms.GroupBox grpEntryFlags;
        private System.Windows.Forms.CheckBox chkTextPresent;
        private System.Windows.Forms.CheckBox chkSoundPresent;
        private System.Windows.Forms.CheckBox chkSoundLengthPresent;
        private System.Windows.Forms.Label lblRawFlags;
        private System.Windows.Forms.TextBox txtRawFlags;
        private System.Windows.Forms.Label lblFlagDescription;

        private System.Windows.Forms.GroupBox grpEntryStorage;
        private System.Windows.Forms.Label lblTextOffset;
        private System.Windows.Forms.TextBox txtTextOffset;
        private System.Windows.Forms.Label lblTextSize;
        private System.Windows.Forms.TextBox txtTextSize;
        private System.Windows.Forms.Label lblAbsoluteOffset;
        private System.Windows.Forms.TextBox txtAbsoluteOffset;

        private System.Windows.Forms.PropertyGrid prgEntryProperties;

        private System.Windows.Forms.TabControl tabDiagnostics;
        private System.Windows.Forms.TabPage tpgOutput;
        private System.Windows.Forms.TabPage tpgValidation;
        private System.Windows.Forms.TabPage tpgSearchResults;
        private System.Windows.Forms.TabPage tpgChangeHistory;
        private System.Windows.Forms.TabPage tpgTableProperties;

        private System.Windows.Forms.RichTextBox rtbOutput;

        private System.Windows.Forms.ListView lvwValidation;
        private System.Windows.Forms.ColumnHeader colValidationSeverity;
        private System.Windows.Forms.ColumnHeader colValidationCode;
        private System.Windows.Forms.ColumnHeader colValidationStringRef;
        private System.Windows.Forms.ColumnHeader colValidationDescription;

        private System.Windows.Forms.ListView lvwSearchResults;
        private System.Windows.Forms.ColumnHeader colSearchStringRef;
        private System.Windows.Forms.ColumnHeader colSearchField;
        private System.Windows.Forms.ColumnHeader colSearchValue;

        private System.Windows.Forms.ListView lvwChangeHistory;
        private System.Windows.Forms.ColumnHeader colChangeTime;
        private System.Windows.Forms.ColumnHeader colChangeStringRef;
        private System.Windows.Forms.ColumnHeader colChangeField;
        private System.Windows.Forms.ColumnHeader colChangeOriginal;
        private System.Windows.Forms.ColumnHeader colChangeCurrent;

        private System.Windows.Forms.PropertyGrid prgTableProperties;

        private System.Windows.Forms.ContextMenuStrip cmsEntries;
        private System.Windows.Forms.ToolStripMenuItem mnuEntryAdd;
        private System.Windows.Forms.ToolStripMenuItem mnuEntryDuplicate;
        private System.Windows.Forms.ToolStripMenuItem mnuEntryClear;
        private System.Windows.Forms.ToolStripSeparator mnuEntrySeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuEntryCopyStringRef;
        private System.Windows.Forms.ToolStripMenuItem mnuEntryCopyText;
        private System.Windows.Forms.ToolStripMenuItem mnuEntryCopySoundResRef;
        private System.Windows.Forms.ToolStripMenuItem mnuEntryCopyDetails;
        private System.Windows.Forms.ToolStripSeparator mnuEntrySeparator2;
        private System.Windows.Forms.ToolStripMenuItem mnuEntryPasteText;
        private System.Windows.Forms.ToolStripMenuItem mnuEntryRevert;
        private System.Windows.Forms.ToolStripSeparator mnuEntrySeparator3;
        private System.Windows.Forms.ToolStripMenuItem mnuEntryFindReferences;
        private System.Windows.Forms.ToolStripMenuItem mnuEntryPlayAudio;
        private System.Windows.Forms.ToolStripMenuItem mnuEntryExport;
        private System.Windows.Forms.ToolStripMenuItem mnuEntryProperties;

        private System.Windows.Forms.StatusStrip stsEditor;
        private System.Windows.Forms.ToolStripStatusLabel stlStatus;
        private System.Windows.Forms.ToolStripStatusLabel stlEntryCount;
        private System.Windows.Forms.ToolStripStatusLabel stlFilteredCount;
        private System.Windows.Forms.ToolStripStatusLabel stlModifiedCount;
        private System.Windows.Forms.ToolStripStatusLabel stlLanguage;
        private System.Windows.Forms.ToolStripStatusLabel stlModified;
        private System.Windows.Forms.ToolStripProgressBar stpEditorProgress;

        private System.Windows.Forms.OpenFileDialog ofdTalkTable;
        private System.Windows.Forms.SaveFileDialog sfdTalkTable;
        private System.Windows.Forms.OpenFileDialog ofdImport;
        private System.Windows.Forms.SaveFileDialog sfdExport;
        private System.Windows.Forms.OpenFileDialog ofdAudio;

        private System.Windows.Forms.ToolTip ttpEditor;
        private System.Windows.Forms.ErrorProvider erpEditor;
        private System.ComponentModel.BackgroundWorker bgwTalkTable;
    }
}