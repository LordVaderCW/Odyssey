namespace OdysseyDesktop.Forms.EditorMenu
{
    partial class OdysseyJournalEditorForm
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
            this.ofdJournal = new System.Windows.Forms.OpenFileDialog();
            this.sfdJournal = new System.Windows.Forms.SaveFileDialog();
            this.ofdImport = new System.Windows.Forms.OpenFileDialog();
            this.sfdExport = new System.Windows.Forms.SaveFileDialog();
            this.sfdReport = new System.Windows.Forms.SaveFileDialog();
            this.sfdOutput = new System.Windows.Forms.SaveFileDialog();
            this.bgwValidation = new System.ComponentModel.BackgroundWorker();
            this.bgwReferences = new System.ComponentModel.BackgroundWorker();
            this.mnuMain = new System.Windows.Forms.MenuStrip();
            this.mnuFile = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFileNew = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFileOpen = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFileSave = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFileSaveAs = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFileImport = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFileExport = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFileClose = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEdit = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEditUndo = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEditRedo = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEditCut = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEditCopy = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEditPaste = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEditDuplicate = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEditDelete = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEditFind = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQuest = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQuestAdd = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQuestDuplicate = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQuestRemove = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQuestMoveUp = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQuestMoveDown = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQuestProperties = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEntry = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEntryAdd = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEntryDuplicate = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEntryRemove = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEntryMoveUp = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEntryMoveDown = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEntrySort = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuView = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuViewExpandAll = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuViewCollapseAll = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuViewProgression = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuViewProperties = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuViewOutput = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTools = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuToolsValidate = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuToolsFindReferences = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuToolsFindDuplicateTags = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuToolsFindDuplicateEntries = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuToolsResolveStrings = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuToolsExportReport = new System.Windows.Forms.ToolStripMenuItem();
            this.tlsMain = new System.Windows.Forms.ToolStrip();
            this.tsbNew = new System.Windows.Forms.ToolStripButton();
            this.tsbOpen = new System.Windows.Forms.ToolStripButton();
            this.tsbSave = new System.Windows.Forms.ToolStripButton();
            this.tsbSaveAs = new System.Windows.Forms.ToolStripButton();
            this.tssFile = new System.Windows.Forms.ToolStripSeparator();
            this.tsbUndo = new System.Windows.Forms.ToolStripButton();
            this.tsbRedo = new System.Windows.Forms.ToolStripButton();
            this.tssEdit = new System.Windows.Forms.ToolStripSeparator();
            this.tsbAddQuest = new System.Windows.Forms.ToolStripButton();
            this.tsbAddEntry = new System.Windows.Forms.ToolStripButton();
            this.tsbDuplicate = new System.Windows.Forms.ToolStripButton();
            this.tsbDelete = new System.Windows.Forms.ToolStripButton();
            this.tssQuest = new System.Windows.Forms.ToolStripSeparator();
            this.tsbFind = new System.Windows.Forms.ToolStripButton();
            this.tsbValidate = new System.Windows.Forms.ToolStripButton();
            this.tsbPreview = new System.Windows.Forms.ToolStripButton();
            this.tsbExport = new System.Windows.Forms.ToolStripButton();
            this.pnlResourceInformation = new System.Windows.Forms.Panel();
            this.lblResourceName = new System.Windows.Forms.Label();
            this.txtResourceName = new System.Windows.Forms.TextBox();
            this.lblTargetGame = new System.Windows.Forms.Label();
            this.cmbTargetGame = new System.Windows.Forms.ComboBox();
            this.lblResourceSource = new System.Windows.Forms.Label();
            this.txtResourceSource = new System.Windows.Forms.TextBox();
            this.spcMain = new System.Windows.Forms.SplitContainer();
            this.spcExplorer = new System.Windows.Forms.SplitContainer();
            this.tvwQuests = new System.Windows.Forms.TreeView();
            this.cmsQuests = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.cmsQuestAdd = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsQuestAddEntry = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsQuestDuplicate = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsQuestRename = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsQuestRemove = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsQuestMoveUp = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsQuestMoveDown = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsQuestFindReferences = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsQuestValidate = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsQuestProperties = new System.Windows.Forms.ToolStripMenuItem();
            this.tlsQuestExplorer = new System.Windows.Forms.ToolStrip();
            this.tsbExpandAll = new System.Windows.Forms.ToolStripButton();
            this.tsbCollapseAll = new System.Windows.Forms.ToolStripButton();
            this.tsbRefreshQuests = new System.Windows.Forms.ToolStripButton();
            this.pnlQuestFilter = new System.Windows.Forms.Panel();
            this.txtQuestFilter = new System.Windows.Forms.TextBox();
            this.btnClearQuestFilter = new System.Windows.Forms.Button();
            this.lblQuestExplorer = new System.Windows.Forms.Label();
            this.spcWorkspace = new System.Windows.Forms.SplitContainer();
            this.tabJournal = new System.Windows.Forms.TabControl();
            this.tpgQuest = new System.Windows.Forms.TabPage();
            this.grpQuestIdentity = new System.Windows.Forms.GroupBox();
            this.lblQuestTag = new System.Windows.Forms.Label();
            this.txtQuestTag = new System.Windows.Forms.TextBox();
            this.lblQuestName = new System.Windows.Forms.Label();
            this.txtQuestName = new System.Windows.Forms.TextBox();
            this.lblQuestNameStringRef = new System.Windows.Forms.Label();
            this.numQuestNameStringRef = new System.Windows.Forms.NumericUpDown();
            this.btnResolveQuestName = new System.Windows.Forms.Button();
            this.btnEditQuestName = new System.Windows.Forms.Button();
            this.grpQuestProperties = new System.Windows.Forms.GroupBox();
            this.lblQuestPriority = new System.Windows.Forms.Label();
            this.numQuestPriority = new System.Windows.Forms.NumericUpDown();
            this.lblQuestPlanet = new System.Windows.Forms.Label();
            this.cmbQuestPlanet = new System.Windows.Forms.ComboBox();
            this.lblQuestPlotIndex = new System.Windows.Forms.Label();
            this.numQuestPlotIndex = new System.Windows.Forms.NumericUpDown();
            this.lblQuestEntryCount = new System.Windows.Forms.Label();
            this.txtQuestEntryCount = new System.Windows.Forms.TextBox();
            this.grpQuestSummary = new System.Windows.Forms.GroupBox();
            this.rtbQuestSummary = new System.Windows.Forms.RichTextBox();
            this.tpgEntries = new System.Windows.Forms.TabPage();
            this.lvwEntries = new System.Windows.Forms.ListView();
            this.clmEntryIndex = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.clmEntryID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.clmEntryText = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.clmEntryStringRef = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.clmEntryExperience = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.clmEntryEnd = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cmsEntries = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.cmsEntryAdd = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsEntryEdit = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsEntryDuplicate = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsEntryRemove = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsEntryMoveUp = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsEntryMoveDown = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsEntryFindReferences = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsEntryPreview = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsEntryProperties = new System.Windows.Forms.ToolStripMenuItem();
            this.tlsEntries = new System.Windows.Forms.ToolStrip();
            this.tsbEntryAdd = new System.Windows.Forms.ToolStripButton();
            this.tsbEntryEdit = new System.Windows.Forms.ToolStripButton();
            this.tsbEntryDuplicate = new System.Windows.Forms.ToolStripButton();
            this.tsbEntryRemove = new System.Windows.Forms.ToolStripButton();
            this.tssEntries = new System.Windows.Forms.ToolStripSeparator();
            this.tsbEntryMoveUp = new System.Windows.Forms.ToolStripButton();
            this.tsbEntryMoveDown = new System.Windows.Forms.ToolStripButton();
            this.tsbEntrySort = new System.Windows.Forms.ToolStripButton();
            this.tpgEntry = new System.Windows.Forms.TabPage();
            this.grpEntryText = new System.Windows.Forms.GroupBox();
            this.rtbEntryText = new System.Windows.Forms.RichTextBox();
            this.pnlEntryActions = new System.Windows.Forms.Panel();
            this.lblEntryCharacterCount = new System.Windows.Forms.Label();
            this.btnApplyEntry = new System.Windows.Forms.Button();
            this.btnRevertEntry = new System.Windows.Forms.Button();
            this.pnlEntryLanguage = new System.Windows.Forms.Panel();
            this.lblEntryLanguage = new System.Windows.Forms.Label();
            this.cmbEntryLanguage = new System.Windows.Forms.ComboBox();
            this.lblEntryGender = new System.Windows.Forms.Label();
            this.cmbEntryGender = new System.Windows.Forms.ComboBox();
            this.grpEntryProperties = new System.Windows.Forms.GroupBox();
            this.lblEntryID = new System.Windows.Forms.Label();
            this.numEntryID = new System.Windows.Forms.NumericUpDown();
            this.lblEntryExperience = new System.Windows.Forms.Label();
            this.numEntryExperience = new System.Windows.Forms.NumericUpDown();
            this.chkEntryEnd = new System.Windows.Forms.CheckBox();
            this.lblEntryStringRef = new System.Windows.Forms.Label();
            this.numEntryStringRef = new System.Windows.Forms.NumericUpDown();
            this.btnResolveEntryString = new System.Windows.Forms.Button();
            this.tpgLocalisedStrings = new System.Windows.Forms.TabPage();
            this.spcLocalisedStrings = new System.Windows.Forms.SplitContainer();
            this.lvwLocalisedStrings = new System.Windows.Forms.ListView();
            this.clmLocalisedLanguage = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.clmLocalisedGender = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.clmLocalisedStringID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.clmLocalisedText = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.rtbLocalisedString = new System.Windows.Forms.RichTextBox();
            this.pnlLocalisedStringActions = new System.Windows.Forms.Panel();
            this.btnApplyLocalisedString = new System.Windows.Forms.Button();
            this.btnRevertLocalisedString = new System.Windows.Forms.Button();
            this.tlsLocalisedStrings = new System.Windows.Forms.ToolStrip();
            this.tsbAddLocalisedString = new System.Windows.Forms.ToolStripButton();
            this.tsbEditLocalisedString = new System.Windows.Forms.ToolStripButton();
            this.tsbRemoveLocalisedString = new System.Windows.Forms.ToolStripButton();
            this.tsbResolveLocalisedString = new System.Windows.Forms.ToolStripButton();
            this.pnlLocalisedStringInformation = new System.Windows.Forms.Panel();
            this.lblLocalisedStringTarget = new System.Windows.Forms.Label();
            this.cmbLocalisedStringTarget = new System.Windows.Forms.ComboBox();
            this.lblLocalisedStringReference = new System.Windows.Forms.Label();
            this.numLocalisedStringReference = new System.Windows.Forms.NumericUpDown();
            this.tpgProgression = new System.Windows.Forms.TabPage();
            this.lvwProgression = new System.Windows.Forms.ListView();
            this.clmProgressionOrder = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.clmProgressionEntryID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.clmProgressionState = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.clmProgressionExperience = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.clmProgressionReferences = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.clmProgressionDescription = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tlsProgression = new System.Windows.Forms.ToolStrip();
            this.tsbRefreshProgression = new System.Windows.Forms.ToolStripButton();
            this.tsbFocusProgression = new System.Windows.Forms.ToolStripButton();
            this.tsbInspectReferences = new System.Windows.Forms.ToolStripButton();
            this.tsbExportProgression = new System.Windows.Forms.ToolStripButton();
            this.tpgPreview = new System.Windows.Forms.TabPage();
            this.pnlJournalPreview = new System.Windows.Forms.Panel();
            this.rtbJournalPreview = new System.Windows.Forms.RichTextBox();
            this.lblPreviewQuestState = new System.Windows.Forms.Label();
            this.lblPreviewQuestName = new System.Windows.Forms.Label();
            this.pnlPreviewOptions = new System.Windows.Forms.Panel();
            this.lblPreviewEntry = new System.Windows.Forms.Label();
            this.cmbPreviewEntry = new System.Windows.Forms.ComboBox();
            this.lblPreviewLanguage = new System.Windows.Forms.Label();
            this.cmbPreviewLanguage = new System.Windows.Forms.ComboBox();
            this.btnRefreshPreview = new System.Windows.Forms.Button();
            this.tabInspector = new System.Windows.Forms.TabControl();
            this.tpgInspectorQuest = new System.Windows.Forms.TabPage();
            this.prgQuest = new System.Windows.Forms.PropertyGrid();
            this.tpgInspectorEntry = new System.Windows.Forms.TabPage();
            this.prgEntry = new System.Windows.Forms.PropertyGrid();
            this.tpgInspectorGFF = new System.Windows.Forms.TabPage();
            this.prgGFF = new System.Windows.Forms.PropertyGrid();
            this.tpgInspectorResource = new System.Windows.Forms.TabPage();
            this.prgResource = new System.Windows.Forms.PropertyGrid();
            this.lblInspector = new System.Windows.Forms.Label();
            this.tabDiagnostics = new System.Windows.Forms.TabControl();
            this.tpgValidation = new System.Windows.Forms.TabPage();
            this.lvwValidation = new System.Windows.Forms.ListView();
            this.clmValidationSeverity = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.clmValidationCode = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.clmValidationQuest = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.clmValidationEntry = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.clmValidationDescription = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tlsValidation = new System.Windows.Forms.ToolStrip();
            this.tsbRunValidation = new System.Windows.Forms.ToolStripButton();
            this.tsbClearValidation = new System.Windows.Forms.ToolStripButton();
            this.tsbExportValidation = new System.Windows.Forms.ToolStripButton();
            this.tssValidation = new System.Windows.Forms.ToolStripSeparator();
            this.tsbShowErrors = new System.Windows.Forms.ToolStripButton();
            this.tsbShowWarnings = new System.Windows.Forms.ToolStripButton();
            this.tsbShowMessages = new System.Windows.Forms.ToolStripButton();
            this.tpgReferences = new System.Windows.Forms.TabPage();
            this.lvwReferences = new System.Windows.Forms.ListView();
            this.clmReferenceResource = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.clmReferenceType = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.clmReferenceQuest = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.clmReferenceEntry = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.clmReferenceOperation = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.clmReferenceLocation = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tpgFindResults = new System.Windows.Forms.TabPage();
            this.lvwFindResults = new System.Windows.Forms.ListView();
            this.clmFindQuest = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.clmFindEntry = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.clmFindField = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.clmFindValue = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tpgChangeHistory = new System.Windows.Forms.TabPage();
            this.lvwChangeHistory = new System.Windows.Forms.ListView();
            this.clmHistoryTime = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.clmHistoryQuest = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.clmHistoryEntry = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.clmHistoryOperation = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.clmHistoryOriginal = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.clmHistoryCurrent = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tpgOutput = new System.Windows.Forms.TabPage();
            this.rtbOutput = new System.Windows.Forms.RichTextBox();
            this.tlsOutput = new System.Windows.Forms.ToolStrip();
            this.tsbClearOutput = new System.Windows.Forms.ToolStripButton();
            this.tsbSaveOutput = new System.Windows.Forms.ToolStripButton();
            this.stsMain = new System.Windows.Forms.StatusStrip();
            this.sslStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.sslQuestCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.sslEntryCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.sslErrorCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.sslWarningCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.sslModified = new System.Windows.Forms.ToolStripStatusLabel();
            this.tspProgress = new System.Windows.Forms.ToolStripProgressBar();
            this.ttpMain = new System.Windows.Forms.ToolTip(this.components);
            this.erpMain = new System.Windows.Forms.ErrorProvider(this.components);
            this.mnuMain.SuspendLayout();
            this.tlsMain.SuspendLayout();
            this.pnlResourceInformation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcMain)).BeginInit();
            this.spcMain.Panel1.SuspendLayout();
            this.spcMain.Panel2.SuspendLayout();
            this.spcMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcExplorer)).BeginInit();
            this.spcExplorer.Panel1.SuspendLayout();
            this.spcExplorer.Panel2.SuspendLayout();
            this.spcExplorer.SuspendLayout();
            this.cmsQuests.SuspendLayout();
            this.tlsQuestExplorer.SuspendLayout();
            this.pnlQuestFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcWorkspace)).BeginInit();
            this.spcWorkspace.Panel1.SuspendLayout();
            this.spcWorkspace.Panel2.SuspendLayout();
            this.spcWorkspace.SuspendLayout();
            this.tabJournal.SuspendLayout();
            this.tpgQuest.SuspendLayout();
            this.grpQuestIdentity.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuestNameStringRef)).BeginInit();
            this.grpQuestProperties.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuestPriority)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numQuestPlotIndex)).BeginInit();
            this.grpQuestSummary.SuspendLayout();
            this.tpgEntries.SuspendLayout();
            this.cmsEntries.SuspendLayout();
            this.tlsEntries.SuspendLayout();
            this.tpgEntry.SuspendLayout();
            this.grpEntryText.SuspendLayout();
            this.pnlEntryActions.SuspendLayout();
            this.pnlEntryLanguage.SuspendLayout();
            this.grpEntryProperties.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numEntryID)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numEntryExperience)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numEntryStringRef)).BeginInit();
            this.tpgLocalisedStrings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcLocalisedStrings)).BeginInit();
            this.spcLocalisedStrings.Panel1.SuspendLayout();
            this.spcLocalisedStrings.Panel2.SuspendLayout();
            this.spcLocalisedStrings.SuspendLayout();
            this.pnlLocalisedStringActions.SuspendLayout();
            this.tlsLocalisedStrings.SuspendLayout();
            this.pnlLocalisedStringInformation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numLocalisedStringReference)).BeginInit();
            this.tpgProgression.SuspendLayout();
            this.tlsProgression.SuspendLayout();
            this.tpgPreview.SuspendLayout();
            this.pnlJournalPreview.SuspendLayout();
            this.pnlPreviewOptions.SuspendLayout();
            this.tabInspector.SuspendLayout();
            this.tpgInspectorQuest.SuspendLayout();
            this.tpgInspectorEntry.SuspendLayout();
            this.tpgInspectorGFF.SuspendLayout();
            this.tpgInspectorResource.SuspendLayout();
            this.tabDiagnostics.SuspendLayout();
            this.tpgValidation.SuspendLayout();
            this.tlsValidation.SuspendLayout();
            this.tpgReferences.SuspendLayout();
            this.tpgFindResults.SuspendLayout();
            this.tpgChangeHistory.SuspendLayout();
            this.tpgOutput.SuspendLayout();
            this.tlsOutput.SuspendLayout();
            this.stsMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.erpMain)).BeginInit();
            this.SuspendLayout();
            // 
            // ofdJournal
            // 
            this.ofdJournal.DefaultExt = "jrl";
            this.ofdJournal.Filter = "Odyssey Journal Resources (*.jrl)|*.jrl|All Files (*.*)|*.*";
            this.ofdJournal.Title = "Open Journal Resource";
            // 
            // sfdJournal
            // 
            this.sfdJournal.DefaultExt = "jrl";
            this.sfdJournal.Filter = "Odyssey Journal Resources (*.jrl)|*.jrl";
            this.sfdJournal.Title = "Save Journal Resource";
            // 
            // ofdImport
            // 
            this.ofdImport.Filter = "Journal Resources (*.jrl)|*.jrl|XML Documents (*.xml)|*.xml|All Files (*.*)|*.*";
            this.ofdImport.Title = "Import Journal Data";
            // 
            // sfdExport
            // 
            this.sfdExport.DefaultExt = "xml";
            this.sfdExport.Filter = "XML Documents (*.xml)|*.xml|CSV Documents (*.csv)|*.csv|Text Documents (*.txt)|*." +
    "txt";
            this.sfdExport.Title = "Export Journal Data";
            // 
            // sfdReport
            // 
            this.sfdReport.DefaultExt = "txt";
            this.sfdReport.Filter = "Text Reports (*.txt)|*.txt|CSV Reports (*.csv)|*.csv|XML Reports (*.xml)|*.xml";
            this.sfdReport.Title = "Export Journal Report";
            // 
            // sfdOutput
            // 
            this.sfdOutput.DefaultExt = "log";
            this.sfdOutput.Filter = "Log Files (*.log)|*.log|Text Files (*.txt)|*.txt";
            this.sfdOutput.Title = "Save Journal Editor Output";
            // 
            // bgwValidation
            // 
            this.bgwValidation.WorkerReportsProgress = true;
            this.bgwValidation.WorkerSupportsCancellation = true;
            // 
            // bgwReferences
            // 
            this.bgwReferences.WorkerReportsProgress = true;
            this.bgwReferences.WorkerSupportsCancellation = true;
            // 
            // mnuMain
            // 
            this.mnuMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuFile,
            this.mnuEdit,
            this.mnuQuest,
            this.mnuEntry,
            this.mnuView,
            this.mnuTools});
            this.mnuMain.Location = new System.Drawing.Point(0, 0);
            this.mnuMain.Name = "mnuMain";
            this.mnuMain.Size = new System.Drawing.Size(1440, 24);
            this.mnuMain.TabIndex = 0;
            // 
            // mnuFile
            // 
            this.mnuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuFileNew,
            this.mnuFileOpen,
            this.mnuFileSave,
            this.mnuFileSaveAs,
            this.mnuFileImport,
            this.mnuFileExport,
            this.mnuFileClose});
            this.mnuFile.Name = "mnuFile";
            this.mnuFile.Size = new System.Drawing.Size(37, 20);
            this.mnuFile.Text = "&File";
            // 
            // mnuFileNew
            // 
            this.mnuFileNew.Name = "mnuFileNew";
            this.mnuFileNew.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N)));
            this.mnuFileNew.Size = new System.Drawing.Size(196, 22);
            this.mnuFileNew.Text = "&New Journal";
            // 
            // mnuFileOpen
            // 
            this.mnuFileOpen.Name = "mnuFileOpen";
            this.mnuFileOpen.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O)));
            this.mnuFileOpen.Size = new System.Drawing.Size(196, 22);
            this.mnuFileOpen.Text = "&Open Journal...";
            // 
            // mnuFileSave
            // 
            this.mnuFileSave.Name = "mnuFileSave";
            this.mnuFileSave.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
            this.mnuFileSave.Size = new System.Drawing.Size(196, 22);
            this.mnuFileSave.Text = "&Save";
            // 
            // mnuFileSaveAs
            // 
            this.mnuFileSaveAs.Name = "mnuFileSaveAs";
            this.mnuFileSaveAs.Size = new System.Drawing.Size(196, 22);
            this.mnuFileSaveAs.Text = "Save &As...";
            // 
            // mnuFileImport
            // 
            this.mnuFileImport.Name = "mnuFileImport";
            this.mnuFileImport.Size = new System.Drawing.Size(196, 22);
            this.mnuFileImport.Text = "Import Journal Data...";
            // 
            // mnuFileExport
            // 
            this.mnuFileExport.Name = "mnuFileExport";
            this.mnuFileExport.Size = new System.Drawing.Size(196, 22);
            this.mnuFileExport.Text = "Export Journal Data...";
            // 
            // mnuFileClose
            // 
            this.mnuFileClose.Name = "mnuFileClose";
            this.mnuFileClose.Size = new System.Drawing.Size(196, 22);
            this.mnuFileClose.Text = "&Close";
            // 
            // mnuEdit
            // 
            this.mnuEdit.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuEditUndo,
            this.mnuEditRedo,
            this.mnuEditCut,
            this.mnuEditCopy,
            this.mnuEditPaste,
            this.mnuEditDuplicate,
            this.mnuEditDelete,
            this.mnuEditFind});
            this.mnuEdit.Name = "mnuEdit";
            this.mnuEdit.Size = new System.Drawing.Size(39, 20);
            this.mnuEdit.Text = "&Edit";
            // 
            // mnuEditUndo
            // 
            this.mnuEditUndo.Name = "mnuEditUndo";
            this.mnuEditUndo.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Z)));
            this.mnuEditUndo.Size = new System.Drawing.Size(146, 22);
            this.mnuEditUndo.Text = "&Undo";
            // 
            // mnuEditRedo
            // 
            this.mnuEditRedo.Name = "mnuEditRedo";
            this.mnuEditRedo.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Y)));
            this.mnuEditRedo.Size = new System.Drawing.Size(146, 22);
            this.mnuEditRedo.Text = "&Redo";
            // 
            // mnuEditCut
            // 
            this.mnuEditCut.Name = "mnuEditCut";
            this.mnuEditCut.Size = new System.Drawing.Size(146, 22);
            this.mnuEditCut.Text = "Cu&t";
            // 
            // mnuEditCopy
            // 
            this.mnuEditCopy.Name = "mnuEditCopy";
            this.mnuEditCopy.Size = new System.Drawing.Size(146, 22);
            this.mnuEditCopy.Text = "&Copy";
            // 
            // mnuEditPaste
            // 
            this.mnuEditPaste.Name = "mnuEditPaste";
            this.mnuEditPaste.Size = new System.Drawing.Size(146, 22);
            this.mnuEditPaste.Text = "&Paste";
            // 
            // mnuEditDuplicate
            // 
            this.mnuEditDuplicate.Name = "mnuEditDuplicate";
            this.mnuEditDuplicate.Size = new System.Drawing.Size(146, 22);
            this.mnuEditDuplicate.Text = "Duplicate";
            // 
            // mnuEditDelete
            // 
            this.mnuEditDelete.Name = "mnuEditDelete";
            this.mnuEditDelete.Size = new System.Drawing.Size(146, 22);
            this.mnuEditDelete.Text = "&Delete";
            // 
            // mnuEditFind
            // 
            this.mnuEditFind.Name = "mnuEditFind";
            this.mnuEditFind.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.F)));
            this.mnuEditFind.Size = new System.Drawing.Size(146, 22);
            this.mnuEditFind.Text = "&Find...";
            // 
            // mnuQuest
            // 
            this.mnuQuest.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuQuestAdd,
            this.mnuQuestDuplicate,
            this.mnuQuestRemove,
            this.mnuQuestMoveUp,
            this.mnuQuestMoveDown,
            this.mnuQuestProperties});
            this.mnuQuest.Name = "mnuQuest";
            this.mnuQuest.Size = new System.Drawing.Size(50, 20);
            this.mnuQuest.Text = "&Quest";
            // 
            // mnuQuestAdd
            // 
            this.mnuQuestAdd.Name = "mnuQuestAdd";
            this.mnuQuestAdd.Size = new System.Drawing.Size(161, 22);
            this.mnuQuestAdd.Text = "Add Quest";
            // 
            // mnuQuestDuplicate
            // 
            this.mnuQuestDuplicate.Name = "mnuQuestDuplicate";
            this.mnuQuestDuplicate.Size = new System.Drawing.Size(161, 22);
            this.mnuQuestDuplicate.Text = "Duplicate Quest";
            // 
            // mnuQuestRemove
            // 
            this.mnuQuestRemove.Name = "mnuQuestRemove";
            this.mnuQuestRemove.Size = new System.Drawing.Size(161, 22);
            this.mnuQuestRemove.Text = "Remove Quest";
            // 
            // mnuQuestMoveUp
            // 
            this.mnuQuestMoveUp.Name = "mnuQuestMoveUp";
            this.mnuQuestMoveUp.Size = new System.Drawing.Size(161, 22);
            this.mnuQuestMoveUp.Text = "Move Up";
            // 
            // mnuQuestMoveDown
            // 
            this.mnuQuestMoveDown.Name = "mnuQuestMoveDown";
            this.mnuQuestMoveDown.Size = new System.Drawing.Size(161, 22);
            this.mnuQuestMoveDown.Text = "Move Down";
            // 
            // mnuQuestProperties
            // 
            this.mnuQuestProperties.Name = "mnuQuestProperties";
            this.mnuQuestProperties.Size = new System.Drawing.Size(161, 22);
            this.mnuQuestProperties.Text = "Quest Properties";
            // 
            // mnuEntry
            // 
            this.mnuEntry.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuEntryAdd,
            this.mnuEntryDuplicate,
            this.mnuEntryRemove,
            this.mnuEntryMoveUp,
            this.mnuEntryMoveDown,
            this.mnuEntrySort});
            this.mnuEntry.Name = "mnuEntry";
            this.mnuEntry.Size = new System.Drawing.Size(46, 20);
            this.mnuEntry.Text = "E&ntry";
            // 
            // mnuEntryAdd
            // 
            this.mnuEntryAdd.Name = "mnuEntryAdd";
            this.mnuEntryAdd.Size = new System.Drawing.Size(167, 22);
            this.mnuEntryAdd.Text = "Add Journal Entry";
            // 
            // mnuEntryDuplicate
            // 
            this.mnuEntryDuplicate.Name = "mnuEntryDuplicate";
            this.mnuEntryDuplicate.Size = new System.Drawing.Size(167, 22);
            this.mnuEntryDuplicate.Text = "Duplicate Entry";
            // 
            // mnuEntryRemove
            // 
            this.mnuEntryRemove.Name = "mnuEntryRemove";
            this.mnuEntryRemove.Size = new System.Drawing.Size(167, 22);
            this.mnuEntryRemove.Text = "Remove Entry";
            // 
            // mnuEntryMoveUp
            // 
            this.mnuEntryMoveUp.Name = "mnuEntryMoveUp";
            this.mnuEntryMoveUp.Size = new System.Drawing.Size(167, 22);
            this.mnuEntryMoveUp.Text = "Move Up";
            // 
            // mnuEntryMoveDown
            // 
            this.mnuEntryMoveDown.Name = "mnuEntryMoveDown";
            this.mnuEntryMoveDown.Size = new System.Drawing.Size(167, 22);
            this.mnuEntryMoveDown.Text = "Move Down";
            // 
            // mnuEntrySort
            // 
            this.mnuEntrySort.Name = "mnuEntrySort";
            this.mnuEntrySort.Size = new System.Drawing.Size(167, 22);
            this.mnuEntrySort.Text = "Sort Entries by ID";
            // 
            // mnuView
            // 
            this.mnuView.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuViewExpandAll,
            this.mnuViewCollapseAll,
            this.mnuViewProgression,
            this.mnuViewProperties,
            this.mnuViewOutput});
            this.mnuView.Name = "mnuView";
            this.mnuView.Size = new System.Drawing.Size(44, 20);
            this.mnuView.Text = "&View";
            // 
            // mnuViewExpandAll
            // 
            this.mnuViewExpandAll.Name = "mnuViewExpandAll";
            this.mnuViewExpandAll.Size = new System.Drawing.Size(170, 22);
            this.mnuViewExpandAll.Text = "Expand All";
            // 
            // mnuViewCollapseAll
            // 
            this.mnuViewCollapseAll.Name = "mnuViewCollapseAll";
            this.mnuViewCollapseAll.Size = new System.Drawing.Size(170, 22);
            this.mnuViewCollapseAll.Text = "Collapse All";
            // 
            // mnuViewProgression
            // 
            this.mnuViewProgression.Name = "mnuViewProgression";
            this.mnuViewProgression.Size = new System.Drawing.Size(170, 22);
            this.mnuViewProgression.Text = "Quest Progression";
            // 
            // mnuViewProperties
            // 
            this.mnuViewProperties.Checked = true;
            this.mnuViewProperties.CheckOnClick = true;
            this.mnuViewProperties.CheckState = System.Windows.Forms.CheckState.Checked;
            this.mnuViewProperties.Name = "mnuViewProperties";
            this.mnuViewProperties.Size = new System.Drawing.Size(170, 22);
            this.mnuViewProperties.Text = "Properties";
            // 
            // mnuViewOutput
            // 
            this.mnuViewOutput.Checked = true;
            this.mnuViewOutput.CheckOnClick = true;
            this.mnuViewOutput.CheckState = System.Windows.Forms.CheckState.Checked;
            this.mnuViewOutput.Name = "mnuViewOutput";
            this.mnuViewOutput.Size = new System.Drawing.Size(170, 22);
            this.mnuViewOutput.Text = "Output";
            // 
            // mnuTools
            // 
            this.mnuTools.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuToolsValidate,
            this.mnuToolsFindReferences,
            this.mnuToolsFindDuplicateTags,
            this.mnuToolsFindDuplicateEntries,
            this.mnuToolsResolveStrings,
            this.mnuToolsExportReport});
            this.mnuTools.Name = "mnuTools";
            this.mnuTools.Size = new System.Drawing.Size(46, 20);
            this.mnuTools.Text = "&Tools";
            // 
            // mnuToolsValidate
            // 
            this.mnuToolsValidate.Name = "mnuToolsValidate";
            this.mnuToolsValidate.Size = new System.Drawing.Size(210, 22);
            this.mnuToolsValidate.Text = "Validate Journal";
            // 
            // mnuToolsFindReferences
            // 
            this.mnuToolsFindReferences.Name = "mnuToolsFindReferences";
            this.mnuToolsFindReferences.Size = new System.Drawing.Size(210, 22);
            this.mnuToolsFindReferences.Text = "Find Quest References";
            // 
            // mnuToolsFindDuplicateTags
            // 
            this.mnuToolsFindDuplicateTags.Name = "mnuToolsFindDuplicateTags";
            this.mnuToolsFindDuplicateTags.Size = new System.Drawing.Size(210, 22);
            this.mnuToolsFindDuplicateTags.Text = "Find Duplicate Quest Tags";
            // 
            // mnuToolsFindDuplicateEntries
            // 
            this.mnuToolsFindDuplicateEntries.Name = "mnuToolsFindDuplicateEntries";
            this.mnuToolsFindDuplicateEntries.Size = new System.Drawing.Size(210, 22);
            this.mnuToolsFindDuplicateEntries.Text = "Find Duplicate Entry IDs";
            // 
            // mnuToolsResolveStrings
            // 
            this.mnuToolsResolveStrings.Name = "mnuToolsResolveStrings";
            this.mnuToolsResolveStrings.Size = new System.Drawing.Size(210, 22);
            this.mnuToolsResolveStrings.Text = "Resolve TLK References";
            // 
            // mnuToolsExportReport
            // 
            this.mnuToolsExportReport.Name = "mnuToolsExportReport";
            this.mnuToolsExportReport.Size = new System.Drawing.Size(210, 22);
            this.mnuToolsExportReport.Text = "Export Journal Report...";
            // 
            // tlsMain
            // 
            this.tlsMain.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbNew,
            this.tsbOpen,
            this.tsbSave,
            this.tsbSaveAs,
            this.tssFile,
            this.tsbUndo,
            this.tsbRedo,
            this.tssEdit,
            this.tsbAddQuest,
            this.tsbAddEntry,
            this.tsbDuplicate,
            this.tsbDelete,
            this.tssQuest,
            this.tsbFind,
            this.tsbValidate,
            this.tsbPreview,
            this.tsbExport});
            this.tlsMain.Location = new System.Drawing.Point(0, 24);
            this.tlsMain.Name = "tlsMain";
            this.tlsMain.Size = new System.Drawing.Size(1440, 25);
            this.tlsMain.TabIndex = 1;
            // 
            // tsbNew
            // 
            this.tsbNew.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbNew.Name = "tsbNew";
            this.tsbNew.Size = new System.Drawing.Size(35, 22);
            this.tsbNew.Text = "New";
            // 
            // tsbOpen
            // 
            this.tsbOpen.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbOpen.Name = "tsbOpen";
            this.tsbOpen.Size = new System.Drawing.Size(40, 22);
            this.tsbOpen.Text = "Open";
            // 
            // tsbSave
            // 
            this.tsbSave.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbSave.Name = "tsbSave";
            this.tsbSave.Size = new System.Drawing.Size(35, 22);
            this.tsbSave.Text = "Save";
            // 
            // tsbSaveAs
            // 
            this.tsbSaveAs.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbSaveAs.Name = "tsbSaveAs";
            this.tsbSaveAs.Size = new System.Drawing.Size(51, 22);
            this.tsbSaveAs.Text = "Save As";
            // 
            // tssFile
            // 
            this.tssFile.Name = "tssFile";
            this.tssFile.Size = new System.Drawing.Size(6, 25);
            // 
            // tsbUndo
            // 
            this.tsbUndo.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbUndo.Name = "tsbUndo";
            this.tsbUndo.Size = new System.Drawing.Size(40, 22);
            this.tsbUndo.Text = "Undo";
            // 
            // tsbRedo
            // 
            this.tsbRedo.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRedo.Name = "tsbRedo";
            this.tsbRedo.Size = new System.Drawing.Size(38, 22);
            this.tsbRedo.Text = "Redo";
            // 
            // tssEdit
            // 
            this.tssEdit.Name = "tssEdit";
            this.tssEdit.Size = new System.Drawing.Size(6, 25);
            // 
            // tsbAddQuest
            // 
            this.tsbAddQuest.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbAddQuest.Name = "tsbAddQuest";
            this.tsbAddQuest.Size = new System.Drawing.Size(67, 22);
            this.tsbAddQuest.Text = "Add Quest";
            // 
            // tsbAddEntry
            // 
            this.tsbAddEntry.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbAddEntry.Name = "tsbAddEntry";
            this.tsbAddEntry.Size = new System.Drawing.Size(63, 22);
            this.tsbAddEntry.Text = "Add Entry";
            // 
            // tsbDuplicate
            // 
            this.tsbDuplicate.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbDuplicate.Name = "tsbDuplicate";
            this.tsbDuplicate.Size = new System.Drawing.Size(61, 22);
            this.tsbDuplicate.Text = "Duplicate";
            // 
            // tsbDelete
            // 
            this.tsbDelete.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbDelete.Name = "tsbDelete";
            this.tsbDelete.Size = new System.Drawing.Size(44, 22);
            this.tsbDelete.Text = "Delete";
            // 
            // tssQuest
            // 
            this.tssQuest.Name = "tssQuest";
            this.tssQuest.Size = new System.Drawing.Size(6, 25);
            // 
            // tsbFind
            // 
            this.tsbFind.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbFind.Name = "tsbFind";
            this.tsbFind.Size = new System.Drawing.Size(34, 22);
            this.tsbFind.Text = "Find";
            // 
            // tsbValidate
            // 
            this.tsbValidate.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbValidate.Name = "tsbValidate";
            this.tsbValidate.Size = new System.Drawing.Size(52, 22);
            this.tsbValidate.Text = "Validate";
            // 
            // tsbPreview
            // 
            this.tsbPreview.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbPreview.Name = "tsbPreview";
            this.tsbPreview.Size = new System.Drawing.Size(52, 22);
            this.tsbPreview.Text = "Preview";
            // 
            // tsbExport
            // 
            this.tsbExport.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbExport.Name = "tsbExport";
            this.tsbExport.Size = new System.Drawing.Size(45, 22);
            this.tsbExport.Text = "Export";
            // 
            // pnlResourceInformation
            // 
            this.pnlResourceInformation.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlResourceInformation.BackColor = System.Drawing.SystemColors.Window;
            this.pnlResourceInformation.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlResourceInformation.Controls.Add(this.lblResourceName);
            this.pnlResourceInformation.Controls.Add(this.txtResourceName);
            this.pnlResourceInformation.Controls.Add(this.lblTargetGame);
            this.pnlResourceInformation.Controls.Add(this.cmbTargetGame);
            this.pnlResourceInformation.Controls.Add(this.lblResourceSource);
            this.pnlResourceInformation.Controls.Add(this.txtResourceSource);
            this.pnlResourceInformation.Location = new System.Drawing.Point(8, 58);
            this.pnlResourceInformation.Name = "pnlResourceInformation";
            this.pnlResourceInformation.Size = new System.Drawing.Size(1424, 38);
            this.pnlResourceInformation.TabIndex = 2;
            // 
            // lblResourceName
            // 
            this.lblResourceName.AutoSize = true;
            this.lblResourceName.Location = new System.Drawing.Point(8, 11);
            this.lblResourceName.Name = "lblResourceName";
            this.lblResourceName.Size = new System.Drawing.Size(44, 13);
            this.lblResourceName.TabIndex = 0;
            this.lblResourceName.Text = "Journal:";
            // 
            // txtResourceName
            // 
            this.txtResourceName.Location = new System.Drawing.Point(62, 8);
            this.txtResourceName.Name = "txtResourceName";
            this.txtResourceName.ReadOnly = true;
            this.txtResourceName.Size = new System.Drawing.Size(210, 20);
            this.txtResourceName.TabIndex = 1;
            this.txtResourceName.Text = "No journal loaded";
            // 
            // lblTargetGame
            // 
            this.lblTargetGame.AutoSize = true;
            this.lblTargetGame.Location = new System.Drawing.Point(288, 11);
            this.lblTargetGame.Name = "lblTargetGame";
            this.lblTargetGame.Size = new System.Drawing.Size(72, 13);
            this.lblTargetGame.TabIndex = 2;
            this.lblTargetGame.Text = "Target Game:";
            // 
            // cmbTargetGame
            // 
            this.cmbTargetGame.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTargetGame.FormattingEnabled = true;
            this.cmbTargetGame.Items.AddRange(new object[] {
            "Automatic / Unspecified",
            "Knights of the Old Republic",
            "Knights of the Old Republic II"});
            this.cmbTargetGame.Location = new System.Drawing.Point(366, 8);
            this.cmbTargetGame.Name = "cmbTargetGame";
            this.cmbTargetGame.Size = new System.Drawing.Size(230, 21);
            this.cmbTargetGame.TabIndex = 3;
            // 
            // lblResourceSource
            // 
            this.lblResourceSource.AutoSize = true;
            this.lblResourceSource.Location = new System.Drawing.Point(612, 11);
            this.lblResourceSource.Name = "lblResourceSource";
            this.lblResourceSource.Size = new System.Drawing.Size(44, 13);
            this.lblResourceSource.TabIndex = 4;
            this.lblResourceSource.Text = "Source:";
            // 
            // txtResourceSource
            // 
            this.txtResourceSource.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtResourceSource.Location = new System.Drawing.Point(662, 8);
            this.txtResourceSource.Name = "txtResourceSource";
            this.txtResourceSource.ReadOnly = true;
            this.txtResourceSource.Size = new System.Drawing.Size(750, 20);
            this.txtResourceSource.TabIndex = 5;
            // 
            // spcMain
            // 
            this.spcMain.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.spcMain.Location = new System.Drawing.Point(8, 104);
            this.spcMain.Name = "spcMain";
            this.spcMain.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // spcMain.Panel1
            // 
            this.spcMain.Panel1.Controls.Add(this.spcExplorer);
            this.spcMain.Panel1MinSize = 340;
            // 
            // spcMain.Panel2
            // 
            this.spcMain.Panel2.Controls.Add(this.tabDiagnostics);
            this.spcMain.Panel2MinSize = 110;
            this.spcMain.Size = new System.Drawing.Size(1424, 706);
            this.spcMain.SplitterDistance = 520;
            this.spcMain.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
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
            this.spcExplorer.Panel1.Controls.Add(this.tvwQuests);
            this.spcExplorer.Panel1.Controls.Add(this.tlsQuestExplorer);
            this.spcExplorer.Panel1.Controls.Add(this.pnlQuestFilter);
            this.spcExplorer.Panel1.Controls.Add(this.lblQuestExplorer);
            this.spcExplorer.Panel1MinSize = 200;
            // 
            // spcExplorer.Panel2
            // 
            this.spcExplorer.Panel2.Controls.Add(this.spcWorkspace);
            this.spcExplorer.Panel2MinSize = 890;
            this.spcExplorer.Size = new System.Drawing.Size(1424, 520);
            this.spcExplorer.SplitterDistance = 240;
            this.spcExplorer.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.spcExplorer.SplitterWidth = 6;
            this.spcExplorer.TabIndex = 0;
            // 
            // tvwQuests
            // 
            this.tvwQuests.AllowDrop = true;
            this.tvwQuests.ContextMenuStrip = this.cmsQuests;
            this.tvwQuests.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tvwQuests.FullRowSelect = true;
            this.tvwQuests.HideSelection = false;
            this.tvwQuests.Location = new System.Drawing.Point(0, 56);
            this.tvwQuests.Name = "tvwQuests";
            this.tvwQuests.ShowNodeToolTips = true;
            this.tvwQuests.Size = new System.Drawing.Size(240, 439);
            this.tvwQuests.TabIndex = 2;
            // 
            // cmsQuests
            // 
            this.cmsQuests.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cmsQuestAdd,
            this.cmsQuestAddEntry,
            this.cmsQuestDuplicate,
            this.cmsQuestRename,
            this.cmsQuestRemove,
            this.cmsQuestMoveUp,
            this.cmsQuestMoveDown,
            this.cmsQuestFindReferences,
            this.cmsQuestValidate,
            this.cmsQuestProperties});
            this.cmsQuests.Name = "cmsQuests";
            this.cmsQuests.Size = new System.Drawing.Size(168, 236);
            // 
            // cmsQuestAdd
            // 
            this.cmsQuestAdd.Name = "cmsQuestAdd";
            this.cmsQuestAdd.Size = new System.Drawing.Size(167, 22);
            this.cmsQuestAdd.Text = "Add Quest";
            // 
            // cmsQuestAddEntry
            // 
            this.cmsQuestAddEntry.Name = "cmsQuestAddEntry";
            this.cmsQuestAddEntry.Size = new System.Drawing.Size(167, 22);
            this.cmsQuestAddEntry.Text = "Add Journal Entry";
            // 
            // cmsQuestDuplicate
            // 
            this.cmsQuestDuplicate.Name = "cmsQuestDuplicate";
            this.cmsQuestDuplicate.Size = new System.Drawing.Size(167, 22);
            this.cmsQuestDuplicate.Text = "Duplicate Quest";
            // 
            // cmsQuestRename
            // 
            this.cmsQuestRename.Name = "cmsQuestRename";
            this.cmsQuestRename.Size = new System.Drawing.Size(167, 22);
            this.cmsQuestRename.Text = "Rename Quest";
            // 
            // cmsQuestRemove
            // 
            this.cmsQuestRemove.Name = "cmsQuestRemove";
            this.cmsQuestRemove.Size = new System.Drawing.Size(167, 22);
            this.cmsQuestRemove.Text = "Remove Quest";
            // 
            // cmsQuestMoveUp
            // 
            this.cmsQuestMoveUp.Name = "cmsQuestMoveUp";
            this.cmsQuestMoveUp.Size = new System.Drawing.Size(167, 22);
            this.cmsQuestMoveUp.Text = "Move Up";
            // 
            // cmsQuestMoveDown
            // 
            this.cmsQuestMoveDown.Name = "cmsQuestMoveDown";
            this.cmsQuestMoveDown.Size = new System.Drawing.Size(167, 22);
            this.cmsQuestMoveDown.Text = "Move Down";
            // 
            // cmsQuestFindReferences
            // 
            this.cmsQuestFindReferences.Name = "cmsQuestFindReferences";
            this.cmsQuestFindReferences.Size = new System.Drawing.Size(167, 22);
            this.cmsQuestFindReferences.Text = "Find References";
            // 
            // cmsQuestValidate
            // 
            this.cmsQuestValidate.Name = "cmsQuestValidate";
            this.cmsQuestValidate.Size = new System.Drawing.Size(167, 22);
            this.cmsQuestValidate.Text = "Validate Quest";
            // 
            // cmsQuestProperties
            // 
            this.cmsQuestProperties.Name = "cmsQuestProperties";
            this.cmsQuestProperties.Size = new System.Drawing.Size(167, 22);
            this.cmsQuestProperties.Text = "Properties";
            // 
            // tlsQuestExplorer
            // 
            this.tlsQuestExplorer.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tlsQuestExplorer.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsQuestExplorer.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbExpandAll,
            this.tsbCollapseAll,
            this.tsbRefreshQuests});
            this.tlsQuestExplorer.Location = new System.Drawing.Point(0, 495);
            this.tlsQuestExplorer.Name = "tlsQuestExplorer";
            this.tlsQuestExplorer.Size = new System.Drawing.Size(240, 25);
            this.tlsQuestExplorer.TabIndex = 3;
            // 
            // tsbExpandAll
            // 
            this.tsbExpandAll.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbExpandAll.Name = "tsbExpandAll";
            this.tsbExpandAll.Size = new System.Drawing.Size(50, 22);
            this.tsbExpandAll.Text = "Expand";
            // 
            // tsbCollapseAll
            // 
            this.tsbCollapseAll.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbCollapseAll.Name = "tsbCollapseAll";
            this.tsbCollapseAll.Size = new System.Drawing.Size(56, 22);
            this.tsbCollapseAll.Text = "Collapse";
            // 
            // tsbRefreshQuests
            // 
            this.tsbRefreshQuests.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRefreshQuests.Name = "tsbRefreshQuests";
            this.tsbRefreshQuests.Size = new System.Drawing.Size(50, 22);
            this.tsbRefreshQuests.Text = "Refresh";
            // 
            // pnlQuestFilter
            // 
            this.pnlQuestFilter.Controls.Add(this.txtQuestFilter);
            this.pnlQuestFilter.Controls.Add(this.btnClearQuestFilter);
            this.pnlQuestFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlQuestFilter.Location = new System.Drawing.Point(0, 24);
            this.pnlQuestFilter.Name = "pnlQuestFilter";
            this.pnlQuestFilter.Size = new System.Drawing.Size(240, 32);
            this.pnlQuestFilter.TabIndex = 4;
            // 
            // txtQuestFilter
            // 
            this.txtQuestFilter.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtQuestFilter.Location = new System.Drawing.Point(4, 6);
            this.txtQuestFilter.Name = "txtQuestFilter";
            this.txtQuestFilter.Size = new System.Drawing.Size(202, 20);
            this.txtQuestFilter.TabIndex = 0;
            // 
            // btnClearQuestFilter
            // 
            this.btnClearQuestFilter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClearQuestFilter.Location = new System.Drawing.Point(210, 4);
            this.btnClearQuestFilter.Name = "btnClearQuestFilter";
            this.btnClearQuestFilter.Size = new System.Drawing.Size(26, 24);
            this.btnClearQuestFilter.TabIndex = 1;
            this.btnClearQuestFilter.Text = "X";
            this.btnClearQuestFilter.UseVisualStyleBackColor = true;
            // 
            // lblQuestExplorer
            // 
            this.lblQuestExplorer.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblQuestExplorer.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblQuestExplorer.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblQuestExplorer.Location = new System.Drawing.Point(0, 0);
            this.lblQuestExplorer.Name = "lblQuestExplorer";
            this.lblQuestExplorer.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.lblQuestExplorer.Size = new System.Drawing.Size(240, 24);
            this.lblQuestExplorer.TabIndex = 5;
            this.lblQuestExplorer.Text = "Quest Explorer";
            this.lblQuestExplorer.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // spcWorkspace
            // 
            this.spcWorkspace.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spcWorkspace.Location = new System.Drawing.Point(0, 0);
            this.spcWorkspace.Name = "spcWorkspace";
            // 
            // spcWorkspace.Panel1
            // 
            this.spcWorkspace.Panel1.Controls.Add(this.tabJournal);
            this.spcWorkspace.Panel1MinSize = 640;
            // 
            // spcWorkspace.Panel2
            // 
            this.spcWorkspace.Panel2.Controls.Add(this.tabInspector);
            this.spcWorkspace.Panel2.Controls.Add(this.lblInspector);
            this.spcWorkspace.Panel2MinSize = 240;
            this.spcWorkspace.Size = new System.Drawing.Size(1178, 520);
            this.spcWorkspace.SplitterDistance = 892;
            this.spcWorkspace.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.spcWorkspace.SplitterWidth = 6;
            this.spcWorkspace.TabIndex = 0;
            // 
            // tabJournal
            // 
            this.tabJournal.Controls.Add(this.tpgQuest);
            this.tabJournal.Controls.Add(this.tpgEntries);
            this.tabJournal.Controls.Add(this.tpgEntry);
            this.tabJournal.Controls.Add(this.tpgLocalisedStrings);
            this.tabJournal.Controls.Add(this.tpgProgression);
            this.tabJournal.Controls.Add(this.tpgPreview);
            this.tabJournal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabJournal.Location = new System.Drawing.Point(0, 0);
            this.tabJournal.Name = "tabJournal";
            this.tabJournal.SelectedIndex = 0;
            this.tabJournal.Size = new System.Drawing.Size(892, 520);
            this.tabJournal.TabIndex = 0;
            // 
            // tpgQuest
            // 
            this.tpgQuest.AutoScroll = true;
            this.tpgQuest.Controls.Add(this.grpQuestIdentity);
            this.tpgQuest.Controls.Add(this.grpQuestProperties);
            this.tpgQuest.Controls.Add(this.grpQuestSummary);
            this.tpgQuest.Location = new System.Drawing.Point(4, 22);
            this.tpgQuest.Name = "tpgQuest";
            this.tpgQuest.Padding = new System.Windows.Forms.Padding(6);
            this.tpgQuest.Size = new System.Drawing.Size(884, 494);
            this.tpgQuest.TabIndex = 0;
            this.tpgQuest.Text = "Quest";
            this.tpgQuest.UseVisualStyleBackColor = true;
            // 
            // grpQuestIdentity
            // 
            this.grpQuestIdentity.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpQuestIdentity.Controls.Add(this.lblQuestTag);
            this.grpQuestIdentity.Controls.Add(this.txtQuestTag);
            this.grpQuestIdentity.Controls.Add(this.lblQuestName);
            this.grpQuestIdentity.Controls.Add(this.txtQuestName);
            this.grpQuestIdentity.Controls.Add(this.lblQuestNameStringRef);
            this.grpQuestIdentity.Controls.Add(this.numQuestNameStringRef);
            this.grpQuestIdentity.Controls.Add(this.btnResolveQuestName);
            this.grpQuestIdentity.Controls.Add(this.btnEditQuestName);
            this.grpQuestIdentity.Location = new System.Drawing.Point(8, 8);
            this.grpQuestIdentity.Name = "grpQuestIdentity";
            this.grpQuestIdentity.Size = new System.Drawing.Size(868, 112);
            this.grpQuestIdentity.TabIndex = 0;
            this.grpQuestIdentity.TabStop = false;
            this.grpQuestIdentity.Text = "Quest Identity";
            // 
            // lblQuestTag
            // 
            this.lblQuestTag.AutoSize = true;
            this.lblQuestTag.Location = new System.Drawing.Point(12, 24);
            this.lblQuestTag.Name = "lblQuestTag";
            this.lblQuestTag.Size = new System.Drawing.Size(60, 13);
            this.lblQuestTag.TabIndex = 0;
            this.lblQuestTag.Text = "Quest Tag:";
            // 
            // txtQuestTag
            // 
            this.txtQuestTag.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtQuestTag.Location = new System.Drawing.Point(112, 21);
            this.txtQuestTag.Name = "txtQuestTag";
            this.txtQuestTag.Size = new System.Drawing.Size(742, 20);
            this.txtQuestTag.TabIndex = 1;
            this.ttpMain.SetToolTip(this.txtQuestTag, "The quest category tag referenced by game scripts and dialogues.");
            // 
            // lblQuestName
            // 
            this.lblQuestName.AutoSize = true;
            this.lblQuestName.Location = new System.Drawing.Point(12, 51);
            this.lblQuestName.Name = "lblQuestName";
            this.lblQuestName.Size = new System.Drawing.Size(69, 13);
            this.lblQuestName.TabIndex = 2;
            this.lblQuestName.Text = "Quest Name:";
            // 
            // txtQuestName
            // 
            this.txtQuestName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtQuestName.Location = new System.Drawing.Point(112, 48);
            this.txtQuestName.Name = "txtQuestName";
            this.txtQuestName.Size = new System.Drawing.Size(742, 20);
            this.txtQuestName.TabIndex = 3;
            // 
            // lblQuestNameStringRef
            // 
            this.lblQuestNameStringRef.AutoSize = true;
            this.lblQuestNameStringRef.Location = new System.Drawing.Point(12, 79);
            this.lblQuestNameStringRef.Name = "lblQuestNameStringRef";
            this.lblQuestNameStringRef.Size = new System.Drawing.Size(85, 13);
            this.lblQuestNameStringRef.TabIndex = 4;
            this.lblQuestNameStringRef.Text = "Name StringRef:";
            // 
            // numQuestNameStringRef
            // 
            this.numQuestNameStringRef.Location = new System.Drawing.Point(112, 76);
            this.numQuestNameStringRef.Maximum = new decimal(new int[] {
            -2,
            0,
            0,
            0});
            this.numQuestNameStringRef.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            -2147483648});
            this.numQuestNameStringRef.Name = "numQuestNameStringRef";
            this.numQuestNameStringRef.Size = new System.Drawing.Size(126, 20);
            this.numQuestNameStringRef.TabIndex = 5;
            this.ttpMain.SetToolTip(this.numQuestNameStringRef, "The TLK reference associated with the localised quest name.");
            this.numQuestNameStringRef.Value = new decimal(new int[] {
            1,
            0,
            0,
            -2147483648});
            // 
            // btnResolveQuestName
            // 
            this.btnResolveQuestName.Location = new System.Drawing.Point(246, 74);
            this.btnResolveQuestName.Name = "btnResolveQuestName";
            this.btnResolveQuestName.Size = new System.Drawing.Size(100, 24);
            this.btnResolveQuestName.TabIndex = 6;
            this.btnResolveQuestName.Text = "Resolve TLK";
            this.btnResolveQuestName.UseVisualStyleBackColor = true;
            // 
            // btnEditQuestName
            // 
            this.btnEditQuestName.Location = new System.Drawing.Point(352, 74);
            this.btnEditQuestName.Name = "btnEditQuestName";
            this.btnEditQuestName.Size = new System.Drawing.Size(136, 24);
            this.btnEditQuestName.TabIndex = 7;
            this.btnEditQuestName.Text = "Localised Strings...";
            this.btnEditQuestName.UseVisualStyleBackColor = true;
            // 
            // grpQuestProperties
            // 
            this.grpQuestProperties.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpQuestProperties.Controls.Add(this.lblQuestPriority);
            this.grpQuestProperties.Controls.Add(this.numQuestPriority);
            this.grpQuestProperties.Controls.Add(this.lblQuestPlanet);
            this.grpQuestProperties.Controls.Add(this.cmbQuestPlanet);
            this.grpQuestProperties.Controls.Add(this.lblQuestPlotIndex);
            this.grpQuestProperties.Controls.Add(this.numQuestPlotIndex);
            this.grpQuestProperties.Controls.Add(this.lblQuestEntryCount);
            this.grpQuestProperties.Controls.Add(this.txtQuestEntryCount);
            this.grpQuestProperties.Location = new System.Drawing.Point(8, 126);
            this.grpQuestProperties.Name = "grpQuestProperties";
            this.grpQuestProperties.Size = new System.Drawing.Size(868, 88);
            this.grpQuestProperties.TabIndex = 1;
            this.grpQuestProperties.TabStop = false;
            this.grpQuestProperties.Text = "Quest Properties";
            // 
            // lblQuestPriority
            // 
            this.lblQuestPriority.AutoSize = true;
            this.lblQuestPriority.Location = new System.Drawing.Point(12, 24);
            this.lblQuestPriority.Name = "lblQuestPriority";
            this.lblQuestPriority.Size = new System.Drawing.Size(41, 13);
            this.lblQuestPriority.TabIndex = 0;
            this.lblQuestPriority.Text = "Priority:";
            // 
            // numQuestPriority
            // 
            this.numQuestPriority.Location = new System.Drawing.Point(112, 21);
            this.numQuestPriority.Maximum = new decimal(new int[] {
            -1,
            0,
            0,
            0});
            this.numQuestPriority.Name = "numQuestPriority";
            this.numQuestPriority.Size = new System.Drawing.Size(126, 20);
            this.numQuestPriority.TabIndex = 1;
            // 
            // lblQuestPlanet
            // 
            this.lblQuestPlanet.AutoSize = true;
            this.lblQuestPlanet.Location = new System.Drawing.Point(254, 24);
            this.lblQuestPlanet.Name = "lblQuestPlanet";
            this.lblQuestPlanet.Size = new System.Drawing.Size(40, 13);
            this.lblQuestPlanet.TabIndex = 2;
            this.lblQuestPlanet.Text = "Planet:";
            // 
            // cmbQuestPlanet
            // 
            this.cmbQuestPlanet.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbQuestPlanet.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbQuestPlanet.FormattingEnabled = true;
            this.cmbQuestPlanet.Location = new System.Drawing.Point(326, 21);
            this.cmbQuestPlanet.Name = "cmbQuestPlanet";
            this.cmbQuestPlanet.Size = new System.Drawing.Size(528, 21);
            this.cmbQuestPlanet.TabIndex = 3;
            this.ttpMain.SetToolTip(this.cmbQuestPlanet, "Planet association resolved from the active game\'s resource data.");
            // 
            // lblQuestPlotIndex
            // 
            this.lblQuestPlotIndex.AutoSize = true;
            this.lblQuestPlotIndex.Location = new System.Drawing.Point(12, 53);
            this.lblQuestPlotIndex.Name = "lblQuestPlotIndex";
            this.lblQuestPlotIndex.Size = new System.Drawing.Size(57, 13);
            this.lblQuestPlotIndex.TabIndex = 4;
            this.lblQuestPlotIndex.Text = "Plot Index:";
            // 
            // numQuestPlotIndex
            // 
            this.numQuestPlotIndex.Location = new System.Drawing.Point(112, 50);
            this.numQuestPlotIndex.Maximum = new decimal(new int[] {
            2147483647,
            0,
            0,
            0});
            this.numQuestPlotIndex.Minimum = new decimal(new int[] {
            -2147483648,
            0,
            0,
            -2147483648});
            this.numQuestPlotIndex.Name = "numQuestPlotIndex";
            this.numQuestPlotIndex.Size = new System.Drawing.Size(126, 20);
            this.numQuestPlotIndex.TabIndex = 5;
            this.ttpMain.SetToolTip(this.numQuestPlotIndex, "The plot index associated with the quest category.");
            this.numQuestPlotIndex.Value = new decimal(new int[] {
            1,
            0,
            0,
            -2147483648});
            // 
            // lblQuestEntryCount
            // 
            this.lblQuestEntryCount.AutoSize = true;
            this.lblQuestEntryCount.Location = new System.Drawing.Point(254, 53);
            this.lblQuestEntryCount.Name = "lblQuestEntryCount";
            this.lblQuestEntryCount.Size = new System.Drawing.Size(42, 13);
            this.lblQuestEntryCount.TabIndex = 6;
            this.lblQuestEntryCount.Text = "Entries:";
            // 
            // txtQuestEntryCount
            // 
            this.txtQuestEntryCount.Location = new System.Drawing.Point(326, 50);
            this.txtQuestEntryCount.Name = "txtQuestEntryCount";
            this.txtQuestEntryCount.ReadOnly = true;
            this.txtQuestEntryCount.Size = new System.Drawing.Size(100, 20);
            this.txtQuestEntryCount.TabIndex = 7;
            this.txtQuestEntryCount.Text = "0";
            // 
            // grpQuestSummary
            // 
            this.grpQuestSummary.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpQuestSummary.Controls.Add(this.rtbQuestSummary);
            this.grpQuestSummary.Location = new System.Drawing.Point(8, 220);
            this.grpQuestSummary.Name = "grpQuestSummary";
            this.grpQuestSummary.Padding = new System.Windows.Forms.Padding(6);
            this.grpQuestSummary.Size = new System.Drawing.Size(868, 266);
            this.grpQuestSummary.TabIndex = 2;
            this.grpQuestSummary.TabStop = false;
            this.grpQuestSummary.Text = "Quest Summary";
            // 
            // rtbQuestSummary
            // 
            this.rtbQuestSummary.BackColor = System.Drawing.SystemColors.Window;
            this.rtbQuestSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbQuestSummary.Location = new System.Drawing.Point(6, 19);
            this.rtbQuestSummary.Name = "rtbQuestSummary";
            this.rtbQuestSummary.ReadOnly = true;
            this.rtbQuestSummary.Size = new System.Drawing.Size(856, 241);
            this.rtbQuestSummary.TabIndex = 0;
            this.rtbQuestSummary.Text = "No quest selected.";
            // 
            // tpgEntries
            // 
            this.tpgEntries.Controls.Add(this.lvwEntries);
            this.tpgEntries.Controls.Add(this.tlsEntries);
            this.tpgEntries.Location = new System.Drawing.Point(4, 22);
            this.tpgEntries.Name = "tpgEntries";
            this.tpgEntries.Size = new System.Drawing.Size(884, 494);
            this.tpgEntries.TabIndex = 1;
            this.tpgEntries.Text = "Journal Entries";
            this.tpgEntries.UseVisualStyleBackColor = true;
            // 
            // lvwEntries
            // 
            this.lvwEntries.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.clmEntryIndex,
            this.clmEntryID,
            this.clmEntryText,
            this.clmEntryStringRef,
            this.clmEntryExperience,
            this.clmEntryEnd});
            this.lvwEntries.ContextMenuStrip = this.cmsEntries;
            this.lvwEntries.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwEntries.FullRowSelect = true;
            this.lvwEntries.GridLines = true;
            this.lvwEntries.HideSelection = false;
            this.lvwEntries.Location = new System.Drawing.Point(0, 25);
            this.lvwEntries.MultiSelect = false;
            this.lvwEntries.Name = "lvwEntries";
            this.lvwEntries.Size = new System.Drawing.Size(884, 469);
            this.lvwEntries.TabIndex = 0;
            this.lvwEntries.UseCompatibleStateImageBehavior = false;
            this.lvwEntries.View = System.Windows.Forms.View.Details;
            // 
            // clmEntryIndex
            // 
            this.clmEntryIndex.Text = "Index";
            this.clmEntryIndex.Width = 48;
            // 
            // clmEntryID
            // 
            this.clmEntryID.Text = "Entry ID";
            this.clmEntryID.Width = 75;
            // 
            // clmEntryText
            // 
            this.clmEntryText.Text = "Journal Text";
            this.clmEntryText.Width = 450;
            // 
            // clmEntryStringRef
            // 
            this.clmEntryStringRef.Text = "StringRef";
            this.clmEntryStringRef.Width = 100;
            // 
            // clmEntryExperience
            // 
            this.clmEntryExperience.Text = "XP Percentage";
            this.clmEntryExperience.Width = 110;
            // 
            // clmEntryEnd
            // 
            this.clmEntryEnd.Text = "End";
            this.clmEntryEnd.Width = 65;
            // 
            // cmsEntries
            // 
            this.cmsEntries.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cmsEntryAdd,
            this.cmsEntryEdit,
            this.cmsEntryDuplicate,
            this.cmsEntryRemove,
            this.cmsEntryMoveUp,
            this.cmsEntryMoveDown,
            this.cmsEntryFindReferences,
            this.cmsEntryPreview,
            this.cmsEntryProperties});
            this.cmsEntries.Name = "cmsEntries";
            this.cmsEntries.Size = new System.Drawing.Size(158, 214);
            // 
            // cmsEntryAdd
            // 
            this.cmsEntryAdd.Name = "cmsEntryAdd";
            this.cmsEntryAdd.Size = new System.Drawing.Size(157, 22);
            this.cmsEntryAdd.Text = "Add Entry";
            // 
            // cmsEntryEdit
            // 
            this.cmsEntryEdit.Name = "cmsEntryEdit";
            this.cmsEntryEdit.Size = new System.Drawing.Size(157, 22);
            this.cmsEntryEdit.Text = "Edit Entry";
            // 
            // cmsEntryDuplicate
            // 
            this.cmsEntryDuplicate.Name = "cmsEntryDuplicate";
            this.cmsEntryDuplicate.Size = new System.Drawing.Size(157, 22);
            this.cmsEntryDuplicate.Text = "Duplicate Entry";
            // 
            // cmsEntryRemove
            // 
            this.cmsEntryRemove.Name = "cmsEntryRemove";
            this.cmsEntryRemove.Size = new System.Drawing.Size(157, 22);
            this.cmsEntryRemove.Text = "Remove Entry";
            // 
            // cmsEntryMoveUp
            // 
            this.cmsEntryMoveUp.Name = "cmsEntryMoveUp";
            this.cmsEntryMoveUp.Size = new System.Drawing.Size(157, 22);
            this.cmsEntryMoveUp.Text = "Move Up";
            // 
            // cmsEntryMoveDown
            // 
            this.cmsEntryMoveDown.Name = "cmsEntryMoveDown";
            this.cmsEntryMoveDown.Size = new System.Drawing.Size(157, 22);
            this.cmsEntryMoveDown.Text = "Move Down";
            // 
            // cmsEntryFindReferences
            // 
            this.cmsEntryFindReferences.Name = "cmsEntryFindReferences";
            this.cmsEntryFindReferences.Size = new System.Drawing.Size(157, 22);
            this.cmsEntryFindReferences.Text = "Find References";
            // 
            // cmsEntryPreview
            // 
            this.cmsEntryPreview.Name = "cmsEntryPreview";
            this.cmsEntryPreview.Size = new System.Drawing.Size(157, 22);
            this.cmsEntryPreview.Text = "Preview Entry";
            // 
            // cmsEntryProperties
            // 
            this.cmsEntryProperties.Name = "cmsEntryProperties";
            this.cmsEntryProperties.Size = new System.Drawing.Size(157, 22);
            this.cmsEntryProperties.Text = "Properties";
            // 
            // tlsEntries
            // 
            this.tlsEntries.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsEntries.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbEntryAdd,
            this.tsbEntryEdit,
            this.tsbEntryDuplicate,
            this.tsbEntryRemove,
            this.tssEntries,
            this.tsbEntryMoveUp,
            this.tsbEntryMoveDown,
            this.tsbEntrySort});
            this.tlsEntries.Location = new System.Drawing.Point(0, 0);
            this.tlsEntries.Name = "tlsEntries";
            this.tlsEntries.Size = new System.Drawing.Size(884, 25);
            this.tlsEntries.TabIndex = 1;
            // 
            // tsbEntryAdd
            // 
            this.tsbEntryAdd.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbEntryAdd.Name = "tsbEntryAdd";
            this.tsbEntryAdd.Size = new System.Drawing.Size(33, 22);
            this.tsbEntryAdd.Text = "Add";
            // 
            // tsbEntryEdit
            // 
            this.tsbEntryEdit.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbEntryEdit.Name = "tsbEntryEdit";
            this.tsbEntryEdit.Size = new System.Drawing.Size(31, 22);
            this.tsbEntryEdit.Text = "Edit";
            // 
            // tsbEntryDuplicate
            // 
            this.tsbEntryDuplicate.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbEntryDuplicate.Name = "tsbEntryDuplicate";
            this.tsbEntryDuplicate.Size = new System.Drawing.Size(61, 22);
            this.tsbEntryDuplicate.Text = "Duplicate";
            // 
            // tsbEntryRemove
            // 
            this.tsbEntryRemove.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbEntryRemove.Name = "tsbEntryRemove";
            this.tsbEntryRemove.Size = new System.Drawing.Size(54, 22);
            this.tsbEntryRemove.Text = "Remove";
            // 
            // tssEntries
            // 
            this.tssEntries.Name = "tssEntries";
            this.tssEntries.Size = new System.Drawing.Size(6, 25);
            // 
            // tsbEntryMoveUp
            // 
            this.tsbEntryMoveUp.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbEntryMoveUp.Name = "tsbEntryMoveUp";
            this.tsbEntryMoveUp.Size = new System.Drawing.Size(59, 22);
            this.tsbEntryMoveUp.Text = "Move Up";
            // 
            // tsbEntryMoveDown
            // 
            this.tsbEntryMoveDown.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbEntryMoveDown.Name = "tsbEntryMoveDown";
            this.tsbEntryMoveDown.Size = new System.Drawing.Size(75, 22);
            this.tsbEntryMoveDown.Text = "Move Down";
            // 
            // tsbEntrySort
            // 
            this.tsbEntrySort.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbEntrySort.Name = "tsbEntrySort";
            this.tsbEntrySort.Size = new System.Drawing.Size(62, 22);
            this.tsbEntrySort.Text = "Sort by ID";
            // 
            // tpgEntry
            // 
            this.tpgEntry.Controls.Add(this.grpEntryText);
            this.tpgEntry.Controls.Add(this.grpEntryProperties);
            this.tpgEntry.Location = new System.Drawing.Point(4, 22);
            this.tpgEntry.Name = "tpgEntry";
            this.tpgEntry.Padding = new System.Windows.Forms.Padding(6);
            this.tpgEntry.Size = new System.Drawing.Size(884, 494);
            this.tpgEntry.TabIndex = 2;
            this.tpgEntry.Text = "Entry Editor";
            this.tpgEntry.UseVisualStyleBackColor = true;
            // 
            // grpEntryText
            // 
            this.grpEntryText.Controls.Add(this.rtbEntryText);
            this.grpEntryText.Controls.Add(this.pnlEntryActions);
            this.grpEntryText.Controls.Add(this.pnlEntryLanguage);
            this.grpEntryText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpEntryText.Location = new System.Drawing.Point(6, 94);
            this.grpEntryText.Name = "grpEntryText";
            this.grpEntryText.Padding = new System.Windows.Forms.Padding(6);
            this.grpEntryText.Size = new System.Drawing.Size(872, 394);
            this.grpEntryText.TabIndex = 0;
            this.grpEntryText.TabStop = false;
            this.grpEntryText.Text = "Journal Entry Text";
            // 
            // rtbEntryText
            // 
            this.rtbEntryText.AcceptsTab = true;
            this.rtbEntryText.DetectUrls = false;
            this.rtbEntryText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbEntryText.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rtbEntryText.Location = new System.Drawing.Point(6, 53);
            this.rtbEntryText.Name = "rtbEntryText";
            this.rtbEntryText.Size = new System.Drawing.Size(860, 297);
            this.rtbEntryText.TabIndex = 0;
            this.rtbEntryText.Text = "";
            // 
            // pnlEntryActions
            // 
            this.pnlEntryActions.Controls.Add(this.lblEntryCharacterCount);
            this.pnlEntryActions.Controls.Add(this.btnApplyEntry);
            this.pnlEntryActions.Controls.Add(this.btnRevertEntry);
            this.pnlEntryActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlEntryActions.Location = new System.Drawing.Point(6, 350);
            this.pnlEntryActions.Name = "pnlEntryActions";
            this.pnlEntryActions.Size = new System.Drawing.Size(860, 38);
            this.pnlEntryActions.TabIndex = 1;
            // 
            // lblEntryCharacterCount
            // 
            this.lblEntryCharacterCount.AutoSize = true;
            this.lblEntryCharacterCount.Location = new System.Drawing.Point(4, 12);
            this.lblEntryCharacterCount.Name = "lblEntryCharacterCount";
            this.lblEntryCharacterCount.Size = new System.Drawing.Size(70, 13);
            this.lblEntryCharacterCount.TabIndex = 0;
            this.lblEntryCharacterCount.Text = "Characters: 0";
            // 
            // btnApplyEntry
            // 
            this.btnApplyEntry.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnApplyEntry.Location = new System.Drawing.Point(628, 6);
            this.btnApplyEntry.Name = "btnApplyEntry";
            this.btnApplyEntry.Size = new System.Drawing.Size(112, 26);
            this.btnApplyEntry.TabIndex = 1;
            this.btnApplyEntry.Text = "Apply Changes";
            this.btnApplyEntry.UseVisualStyleBackColor = true;
            // 
            // btnRevertEntry
            // 
            this.btnRevertEntry.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRevertEntry.Location = new System.Drawing.Point(746, 6);
            this.btnRevertEntry.Name = "btnRevertEntry";
            this.btnRevertEntry.Size = new System.Drawing.Size(110, 26);
            this.btnRevertEntry.TabIndex = 2;
            this.btnRevertEntry.Text = "Revert";
            this.btnRevertEntry.UseVisualStyleBackColor = true;
            // 
            // pnlEntryLanguage
            // 
            this.pnlEntryLanguage.Controls.Add(this.lblEntryLanguage);
            this.pnlEntryLanguage.Controls.Add(this.cmbEntryLanguage);
            this.pnlEntryLanguage.Controls.Add(this.lblEntryGender);
            this.pnlEntryLanguage.Controls.Add(this.cmbEntryGender);
            this.pnlEntryLanguage.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlEntryLanguage.Location = new System.Drawing.Point(6, 19);
            this.pnlEntryLanguage.Name = "pnlEntryLanguage";
            this.pnlEntryLanguage.Size = new System.Drawing.Size(860, 34);
            this.pnlEntryLanguage.TabIndex = 2;
            // 
            // lblEntryLanguage
            // 
            this.lblEntryLanguage.AutoSize = true;
            this.lblEntryLanguage.Location = new System.Drawing.Point(4, 10);
            this.lblEntryLanguage.Name = "lblEntryLanguage";
            this.lblEntryLanguage.Size = new System.Drawing.Size(58, 13);
            this.lblEntryLanguage.TabIndex = 0;
            this.lblEntryLanguage.Text = "Language:";
            // 
            // cmbEntryLanguage
            // 
            this.cmbEntryLanguage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEntryLanguage.Items.AddRange(new object[] {
            "English",
            "French",
            "German",
            "Italian",
            "Spanish",
            "Polish",
            "Korean",
            "Chinese (Traditional)",
            "Chinese (Simplified)",
            "Japanese"});
            this.cmbEntryLanguage.Location = new System.Drawing.Point(72, 6);
            this.cmbEntryLanguage.Name = "cmbEntryLanguage";
            this.cmbEntryLanguage.Size = new System.Drawing.Size(190, 21);
            this.cmbEntryLanguage.TabIndex = 1;
            // 
            // lblEntryGender
            // 
            this.lblEntryGender.AutoSize = true;
            this.lblEntryGender.Location = new System.Drawing.Point(278, 10);
            this.lblEntryGender.Name = "lblEntryGender";
            this.lblEntryGender.Size = new System.Drawing.Size(45, 13);
            this.lblEntryGender.TabIndex = 2;
            this.lblEntryGender.Text = "Gender:";
            // 
            // cmbEntryGender
            // 
            this.cmbEntryGender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEntryGender.Items.AddRange(new object[] {
            "Male",
            "Female"});
            this.cmbEntryGender.Location = new System.Drawing.Point(334, 6);
            this.cmbEntryGender.Name = "cmbEntryGender";
            this.cmbEntryGender.Size = new System.Drawing.Size(130, 21);
            this.cmbEntryGender.TabIndex = 3;
            // 
            // grpEntryProperties
            // 
            this.grpEntryProperties.Controls.Add(this.lblEntryID);
            this.grpEntryProperties.Controls.Add(this.numEntryID);
            this.grpEntryProperties.Controls.Add(this.lblEntryExperience);
            this.grpEntryProperties.Controls.Add(this.numEntryExperience);
            this.grpEntryProperties.Controls.Add(this.chkEntryEnd);
            this.grpEntryProperties.Controls.Add(this.lblEntryStringRef);
            this.grpEntryProperties.Controls.Add(this.numEntryStringRef);
            this.grpEntryProperties.Controls.Add(this.btnResolveEntryString);
            this.grpEntryProperties.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpEntryProperties.Location = new System.Drawing.Point(6, 6);
            this.grpEntryProperties.Name = "grpEntryProperties";
            this.grpEntryProperties.Size = new System.Drawing.Size(872, 88);
            this.grpEntryProperties.TabIndex = 1;
            this.grpEntryProperties.TabStop = false;
            this.grpEntryProperties.Text = "Journal Entry Properties";
            // 
            // lblEntryID
            // 
            this.lblEntryID.AutoSize = true;
            this.lblEntryID.Location = new System.Drawing.Point(12, 24);
            this.lblEntryID.Name = "lblEntryID";
            this.lblEntryID.Size = new System.Drawing.Size(48, 13);
            this.lblEntryID.TabIndex = 0;
            this.lblEntryID.Text = "Entry ID:";
            // 
            // numEntryID
            // 
            this.numEntryID.Location = new System.Drawing.Point(112, 21);
            this.numEntryID.Maximum = new decimal(new int[] {
            -1,
            0,
            0,
            0});
            this.numEntryID.Name = "numEntryID";
            this.numEntryID.Size = new System.Drawing.Size(100, 20);
            this.numEntryID.TabIndex = 1;
            this.ttpMain.SetToolTip(this.numEntryID, "The identifier of this journal entry within its quest category.");
            // 
            // lblEntryExperience
            // 
            this.lblEntryExperience.AutoSize = true;
            this.lblEntryExperience.Location = new System.Drawing.Point(228, 24);
            this.lblEntryExperience.Name = "lblEntryExperience";
            this.lblEntryExperience.Size = new System.Drawing.Size(82, 13);
            this.lblEntryExperience.TabIndex = 2;
            this.lblEntryExperience.Text = "XP Percentage:";
            // 
            // numEntryExperience
            // 
            this.numEntryExperience.DecimalPlaces = 4;
            this.numEntryExperience.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.numEntryExperience.Location = new System.Drawing.Point(324, 21);
            this.numEntryExperience.Name = "numEntryExperience";
            this.numEntryExperience.Size = new System.Drawing.Size(100, 20);
            this.numEntryExperience.TabIndex = 3;
            this.ttpMain.SetToolTip(this.numEntryExperience, "The experience reward percentage associated with this entry.");
            // 
            // chkEntryEnd
            // 
            this.chkEntryEnd.AutoSize = true;
            this.chkEntryEnd.Location = new System.Drawing.Point(440, 23);
            this.chkEntryEnd.Name = "chkEntryEnd";
            this.chkEntryEnd.Size = new System.Drawing.Size(136, 17);
            this.chkEntryEnd.TabIndex = 4;
            this.chkEntryEnd.Text = "Quest Completion Entry";
            this.ttpMain.SetToolTip(this.chkEntryEnd, "Indicates whether this journal entry completes the quest.");
            this.chkEntryEnd.UseVisualStyleBackColor = true;
            // 
            // lblEntryStringRef
            // 
            this.lblEntryStringRef.AutoSize = true;
            this.lblEntryStringRef.Location = new System.Drawing.Point(12, 54);
            this.lblEntryStringRef.Name = "lblEntryStringRef";
            this.lblEntryStringRef.Size = new System.Drawing.Size(78, 13);
            this.lblEntryStringRef.TabIndex = 5;
            this.lblEntryStringRef.Text = "Text StringRef:";
            // 
            // numEntryStringRef
            // 
            this.numEntryStringRef.Location = new System.Drawing.Point(112, 51);
            this.numEntryStringRef.Maximum = new decimal(new int[] {
            -2,
            0,
            0,
            0});
            this.numEntryStringRef.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            -2147483648});
            this.numEntryStringRef.Name = "numEntryStringRef";
            this.numEntryStringRef.Size = new System.Drawing.Size(126, 20);
            this.numEntryStringRef.TabIndex = 6;
            this.ttpMain.SetToolTip(this.numEntryStringRef, "The TLK reference associated with the localised journal text.");
            this.numEntryStringRef.Value = new decimal(new int[] {
            1,
            0,
            0,
            -2147483648});
            // 
            // btnResolveEntryString
            // 
            this.btnResolveEntryString.Location = new System.Drawing.Point(246, 49);
            this.btnResolveEntryString.Name = "btnResolveEntryString";
            this.btnResolveEntryString.Size = new System.Drawing.Size(100, 24);
            this.btnResolveEntryString.TabIndex = 7;
            this.btnResolveEntryString.Text = "Resolve TLK";
            this.btnResolveEntryString.UseVisualStyleBackColor = true;
            // 
            // tpgLocalisedStrings
            // 
            this.tpgLocalisedStrings.Controls.Add(this.spcLocalisedStrings);
            this.tpgLocalisedStrings.Controls.Add(this.tlsLocalisedStrings);
            this.tpgLocalisedStrings.Controls.Add(this.pnlLocalisedStringInformation);
            this.tpgLocalisedStrings.Location = new System.Drawing.Point(4, 22);
            this.tpgLocalisedStrings.Name = "tpgLocalisedStrings";
            this.tpgLocalisedStrings.Size = new System.Drawing.Size(884, 494);
            this.tpgLocalisedStrings.TabIndex = 3;
            this.tpgLocalisedStrings.Text = "Localised Strings";
            this.tpgLocalisedStrings.UseVisualStyleBackColor = true;
            // 
            // spcLocalisedStrings
            // 
            this.spcLocalisedStrings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spcLocalisedStrings.Location = new System.Drawing.Point(0, 63);
            this.spcLocalisedStrings.Name = "spcLocalisedStrings";
            this.spcLocalisedStrings.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // spcLocalisedStrings.Panel1
            // 
            this.spcLocalisedStrings.Panel1.Controls.Add(this.lvwLocalisedStrings);
            this.spcLocalisedStrings.Panel1MinSize = 60;
            // 
            // spcLocalisedStrings.Panel2
            // 
            this.spcLocalisedStrings.Panel2.Controls.Add(this.rtbLocalisedString);
            this.spcLocalisedStrings.Panel2.Controls.Add(this.pnlLocalisedStringActions);
            this.spcLocalisedStrings.Panel2MinSize = 60;
            this.spcLocalisedStrings.Size = new System.Drawing.Size(884, 431);
            this.spcLocalisedStrings.SplitterDistance = 185;
            this.spcLocalisedStrings.SplitterWidth = 6;
            this.spcLocalisedStrings.TabIndex = 0;
            // 
            // lvwLocalisedStrings
            // 
            this.lvwLocalisedStrings.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.clmLocalisedLanguage,
            this.clmLocalisedGender,
            this.clmLocalisedStringID,
            this.clmLocalisedText});
            this.lvwLocalisedStrings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwLocalisedStrings.FullRowSelect = true;
            this.lvwLocalisedStrings.GridLines = true;
            this.lvwLocalisedStrings.HideSelection = false;
            this.lvwLocalisedStrings.Location = new System.Drawing.Point(0, 0);
            this.lvwLocalisedStrings.MultiSelect = false;
            this.lvwLocalisedStrings.Name = "lvwLocalisedStrings";
            this.lvwLocalisedStrings.Size = new System.Drawing.Size(884, 185);
            this.lvwLocalisedStrings.TabIndex = 0;
            this.lvwLocalisedStrings.UseCompatibleStateImageBehavior = false;
            this.lvwLocalisedStrings.View = System.Windows.Forms.View.Details;
            // 
            // clmLocalisedLanguage
            // 
            this.clmLocalisedLanguage.Text = "Language";
            this.clmLocalisedLanguage.Width = 140;
            // 
            // clmLocalisedGender
            // 
            this.clmLocalisedGender.Text = "Gender";
            this.clmLocalisedGender.Width = 80;
            // 
            // clmLocalisedStringID
            // 
            this.clmLocalisedStringID.Text = "String ID";
            this.clmLocalisedStringID.Width = 90;
            // 
            // clmLocalisedText
            // 
            this.clmLocalisedText.Text = "Text";
            this.clmLocalisedText.Width = 540;
            // 
            // rtbLocalisedString
            // 
            this.rtbLocalisedString.DetectUrls = false;
            this.rtbLocalisedString.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbLocalisedString.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rtbLocalisedString.Location = new System.Drawing.Point(0, 0);
            this.rtbLocalisedString.Name = "rtbLocalisedString";
            this.rtbLocalisedString.Size = new System.Drawing.Size(884, 204);
            this.rtbLocalisedString.TabIndex = 0;
            this.rtbLocalisedString.Text = "";
            // 
            // pnlLocalisedStringActions
            // 
            this.pnlLocalisedStringActions.Controls.Add(this.btnApplyLocalisedString);
            this.pnlLocalisedStringActions.Controls.Add(this.btnRevertLocalisedString);
            this.pnlLocalisedStringActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlLocalisedStringActions.Location = new System.Drawing.Point(0, 204);
            this.pnlLocalisedStringActions.Name = "pnlLocalisedStringActions";
            this.pnlLocalisedStringActions.Size = new System.Drawing.Size(884, 36);
            this.pnlLocalisedStringActions.TabIndex = 1;
            // 
            // btnApplyLocalisedString
            // 
            this.btnApplyLocalisedString.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnApplyLocalisedString.Location = new System.Drawing.Point(642, 5);
            this.btnApplyLocalisedString.Name = "btnApplyLocalisedString";
            this.btnApplyLocalisedString.Size = new System.Drawing.Size(116, 26);
            this.btnApplyLocalisedString.TabIndex = 0;
            this.btnApplyLocalisedString.Text = "Apply Changes";
            this.btnApplyLocalisedString.UseVisualStyleBackColor = true;
            // 
            // btnRevertLocalisedString
            // 
            this.btnRevertLocalisedString.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRevertLocalisedString.Location = new System.Drawing.Point(764, 5);
            this.btnRevertLocalisedString.Name = "btnRevertLocalisedString";
            this.btnRevertLocalisedString.Size = new System.Drawing.Size(114, 26);
            this.btnRevertLocalisedString.TabIndex = 1;
            this.btnRevertLocalisedString.Text = "Revert";
            this.btnRevertLocalisedString.UseVisualStyleBackColor = true;
            // 
            // tlsLocalisedStrings
            // 
            this.tlsLocalisedStrings.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsLocalisedStrings.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbAddLocalisedString,
            this.tsbEditLocalisedString,
            this.tsbRemoveLocalisedString,
            this.tsbResolveLocalisedString});
            this.tlsLocalisedStrings.Location = new System.Drawing.Point(0, 38);
            this.tlsLocalisedStrings.Name = "tlsLocalisedStrings";
            this.tlsLocalisedStrings.Size = new System.Drawing.Size(884, 25);
            this.tlsLocalisedStrings.TabIndex = 1;
            // 
            // tsbAddLocalisedString
            // 
            this.tsbAddLocalisedString.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbAddLocalisedString.Name = "tsbAddLocalisedString";
            this.tsbAddLocalisedString.Size = new System.Drawing.Size(67, 22);
            this.tsbAddLocalisedString.Text = "Add String";
            // 
            // tsbEditLocalisedString
            // 
            this.tsbEditLocalisedString.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbEditLocalisedString.Name = "tsbEditLocalisedString";
            this.tsbEditLocalisedString.Size = new System.Drawing.Size(65, 22);
            this.tsbEditLocalisedString.Text = "Edit String";
            // 
            // tsbRemoveLocalisedString
            // 
            this.tsbRemoveLocalisedString.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRemoveLocalisedString.Name = "tsbRemoveLocalisedString";
            this.tsbRemoveLocalisedString.Size = new System.Drawing.Size(88, 22);
            this.tsbRemoveLocalisedString.Text = "Remove String";
            // 
            // tsbResolveLocalisedString
            // 
            this.tsbResolveLocalisedString.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbResolveLocalisedString.Name = "tsbResolveLocalisedString";
            this.tsbResolveLocalisedString.Size = new System.Drawing.Size(73, 22);
            this.tsbResolveLocalisedString.Text = "Resolve TLK";
            // 
            // pnlLocalisedStringInformation
            // 
            this.pnlLocalisedStringInformation.Controls.Add(this.lblLocalisedStringTarget);
            this.pnlLocalisedStringInformation.Controls.Add(this.cmbLocalisedStringTarget);
            this.pnlLocalisedStringInformation.Controls.Add(this.lblLocalisedStringReference);
            this.pnlLocalisedStringInformation.Controls.Add(this.numLocalisedStringReference);
            this.pnlLocalisedStringInformation.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLocalisedStringInformation.Location = new System.Drawing.Point(0, 0);
            this.pnlLocalisedStringInformation.Name = "pnlLocalisedStringInformation";
            this.pnlLocalisedStringInformation.Size = new System.Drawing.Size(884, 38);
            this.pnlLocalisedStringInformation.TabIndex = 2;
            // 
            // lblLocalisedStringTarget
            // 
            this.lblLocalisedStringTarget.AutoSize = true;
            this.lblLocalisedStringTarget.Location = new System.Drawing.Point(8, 12);
            this.lblLocalisedStringTarget.Name = "lblLocalisedStringTarget";
            this.lblLocalisedStringTarget.Size = new System.Drawing.Size(71, 13);
            this.lblLocalisedStringTarget.TabIndex = 0;
            this.lblLocalisedStringTarget.Text = "String Target:";
            // 
            // cmbLocalisedStringTarget
            // 
            this.cmbLocalisedStringTarget.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLocalisedStringTarget.Items.AddRange(new object[] {
            "Quest Name",
            "Journal Entry Text"});
            this.cmbLocalisedStringTarget.Location = new System.Drawing.Point(92, 8);
            this.cmbLocalisedStringTarget.Name = "cmbLocalisedStringTarget";
            this.cmbLocalisedStringTarget.Size = new System.Drawing.Size(210, 21);
            this.cmbLocalisedStringTarget.TabIndex = 1;
            // 
            // lblLocalisedStringReference
            // 
            this.lblLocalisedStringReference.AutoSize = true;
            this.lblLocalisedStringReference.Location = new System.Drawing.Point(318, 12);
            this.lblLocalisedStringReference.Name = "lblLocalisedStringReference";
            this.lblLocalisedStringReference.Size = new System.Drawing.Size(54, 13);
            this.lblLocalisedStringReference.TabIndex = 2;
            this.lblLocalisedStringReference.Text = "StringRef:";
            // 
            // numLocalisedStringReference
            // 
            this.numLocalisedStringReference.Location = new System.Drawing.Point(386, 9);
            this.numLocalisedStringReference.Maximum = new decimal(new int[] {
            -2,
            0,
            0,
            0});
            this.numLocalisedStringReference.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            -2147483648});
            this.numLocalisedStringReference.Name = "numLocalisedStringReference";
            this.numLocalisedStringReference.Size = new System.Drawing.Size(126, 20);
            this.numLocalisedStringReference.TabIndex = 3;
            this.numLocalisedStringReference.Value = new decimal(new int[] {
            1,
            0,
            0,
            -2147483648});
            // 
            // tpgProgression
            // 
            this.tpgProgression.Controls.Add(this.lvwProgression);
            this.tpgProgression.Controls.Add(this.tlsProgression);
            this.tpgProgression.Location = new System.Drawing.Point(4, 22);
            this.tpgProgression.Name = "tpgProgression";
            this.tpgProgression.Size = new System.Drawing.Size(884, 494);
            this.tpgProgression.TabIndex = 4;
            this.tpgProgression.Text = "Progression";
            this.tpgProgression.UseVisualStyleBackColor = true;
            // 
            // lvwProgression
            // 
            this.lvwProgression.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.clmProgressionOrder,
            this.clmProgressionEntryID,
            this.clmProgressionState,
            this.clmProgressionExperience,
            this.clmProgressionReferences,
            this.clmProgressionDescription});
            this.lvwProgression.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwProgression.FullRowSelect = true;
            this.lvwProgression.GridLines = true;
            this.lvwProgression.HideSelection = false;
            this.lvwProgression.Location = new System.Drawing.Point(0, 25);
            this.lvwProgression.Name = "lvwProgression";
            this.lvwProgression.Size = new System.Drawing.Size(884, 469);
            this.lvwProgression.TabIndex = 0;
            this.lvwProgression.UseCompatibleStateImageBehavior = false;
            this.lvwProgression.View = System.Windows.Forms.View.Details;
            // 
            // clmProgressionOrder
            // 
            this.clmProgressionOrder.Text = "Order";
            this.clmProgressionOrder.Width = 55;
            // 
            // clmProgressionEntryID
            // 
            this.clmProgressionEntryID.Text = "Entry ID";
            this.clmProgressionEntryID.Width = 75;
            // 
            // clmProgressionState
            // 
            this.clmProgressionState.Text = "State";
            this.clmProgressionState.Width = 100;
            // 
            // clmProgressionExperience
            // 
            this.clmProgressionExperience.Text = "XP %";
            this.clmProgressionExperience.Width = 80;
            // 
            // clmProgressionReferences
            // 
            this.clmProgressionReferences.Text = "References";
            this.clmProgressionReferences.Width = 90;
            // 
            // clmProgressionDescription
            // 
            this.clmProgressionDescription.Text = "Journal Text";
            this.clmProgressionDescription.Width = 450;
            // 
            // tlsProgression
            // 
            this.tlsProgression.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsProgression.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbRefreshProgression,
            this.tsbFocusProgression,
            this.tsbInspectReferences,
            this.tsbExportProgression});
            this.tlsProgression.Location = new System.Drawing.Point(0, 0);
            this.tlsProgression.Name = "tlsProgression";
            this.tlsProgression.Size = new System.Drawing.Size(884, 25);
            this.tlsProgression.TabIndex = 1;
            // 
            // tsbRefreshProgression
            // 
            this.tsbRefreshProgression.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRefreshProgression.Name = "tsbRefreshProgression";
            this.tsbRefreshProgression.Size = new System.Drawing.Size(50, 22);
            this.tsbRefreshProgression.Text = "Refresh";
            // 
            // tsbFocusProgression
            // 
            this.tsbFocusProgression.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbFocusProgression.Name = "tsbFocusProgression";
            this.tsbFocusProgression.Size = new System.Drawing.Size(71, 22);
            this.tsbFocusProgression.Text = "Go To Entry";
            // 
            // tsbInspectReferences
            // 
            this.tsbInspectReferences.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbInspectReferences.Name = "tsbInspectReferences";
            this.tsbInspectReferences.Size = new System.Drawing.Size(109, 22);
            this.tsbInspectReferences.Text = "Inspect References";
            // 
            // tsbExportProgression
            // 
            this.tsbExportProgression.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbExportProgression.Name = "tsbExportProgression";
            this.tsbExportProgression.Size = new System.Drawing.Size(45, 22);
            this.tsbExportProgression.Text = "Export";
            // 
            // tpgPreview
            // 
            this.tpgPreview.Controls.Add(this.pnlJournalPreview);
            this.tpgPreview.Controls.Add(this.pnlPreviewOptions);
            this.tpgPreview.Location = new System.Drawing.Point(4, 22);
            this.tpgPreview.Name = "tpgPreview";
            this.tpgPreview.Size = new System.Drawing.Size(884, 494);
            this.tpgPreview.TabIndex = 5;
            this.tpgPreview.Text = "Preview";
            this.tpgPreview.UseVisualStyleBackColor = true;
            // 
            // pnlJournalPreview
            // 
            this.pnlJournalPreview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(29)))), ((int)(((byte)(38)))));
            this.pnlJournalPreview.Controls.Add(this.rtbJournalPreview);
            this.pnlJournalPreview.Controls.Add(this.lblPreviewQuestState);
            this.pnlJournalPreview.Controls.Add(this.lblPreviewQuestName);
            this.pnlJournalPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlJournalPreview.Location = new System.Drawing.Point(0, 40);
            this.pnlJournalPreview.Name = "pnlJournalPreview";
            this.pnlJournalPreview.Padding = new System.Windows.Forms.Padding(16);
            this.pnlJournalPreview.Size = new System.Drawing.Size(884, 454);
            this.pnlJournalPreview.TabIndex = 0;
            // 
            // rtbJournalPreview
            // 
            this.rtbJournalPreview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(29)))), ((int)(((byte)(38)))));
            this.rtbJournalPreview.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbJournalPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbJournalPreview.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.rtbJournalPreview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(230)))), ((int)(((byte)(235)))));
            this.rtbJournalPreview.Location = new System.Drawing.Point(16, 80);
            this.rtbJournalPreview.Name = "rtbJournalPreview";
            this.rtbJournalPreview.ReadOnly = true;
            this.rtbJournalPreview.Size = new System.Drawing.Size(852, 358);
            this.rtbJournalPreview.TabIndex = 0;
            this.rtbJournalPreview.Text = "Select a journal entry to preview its contents.";
            // 
            // lblPreviewQuestState
            // 
            this.lblPreviewQuestState.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblPreviewQuestState.ForeColor = System.Drawing.Color.Silver;
            this.lblPreviewQuestState.Location = new System.Drawing.Point(16, 54);
            this.lblPreviewQuestState.Name = "lblPreviewQuestState";
            this.lblPreviewQuestState.Size = new System.Drawing.Size(852, 26);
            this.lblPreviewQuestState.TabIndex = 1;
            this.lblPreviewQuestState.Text = "Quest State: Unavailable";
            // 
            // lblPreviewQuestName
            // 
            this.lblPreviewQuestName.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblPreviewQuestName.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblPreviewQuestName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.lblPreviewQuestName.Location = new System.Drawing.Point(16, 16);
            this.lblPreviewQuestName.Name = "lblPreviewQuestName";
            this.lblPreviewQuestName.Size = new System.Drawing.Size(852, 38);
            this.lblPreviewQuestName.TabIndex = 2;
            this.lblPreviewQuestName.Text = "No Quest Selected";
            // 
            // pnlPreviewOptions
            // 
            this.pnlPreviewOptions.Controls.Add(this.lblPreviewEntry);
            this.pnlPreviewOptions.Controls.Add(this.cmbPreviewEntry);
            this.pnlPreviewOptions.Controls.Add(this.lblPreviewLanguage);
            this.pnlPreviewOptions.Controls.Add(this.cmbPreviewLanguage);
            this.pnlPreviewOptions.Controls.Add(this.btnRefreshPreview);
            this.pnlPreviewOptions.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlPreviewOptions.Location = new System.Drawing.Point(0, 0);
            this.pnlPreviewOptions.Name = "pnlPreviewOptions";
            this.pnlPreviewOptions.Size = new System.Drawing.Size(884, 40);
            this.pnlPreviewOptions.TabIndex = 1;
            // 
            // lblPreviewEntry
            // 
            this.lblPreviewEntry.AutoSize = true;
            this.lblPreviewEntry.Location = new System.Drawing.Point(8, 13);
            this.lblPreviewEntry.Name = "lblPreviewEntry";
            this.lblPreviewEntry.Size = new System.Drawing.Size(34, 13);
            this.lblPreviewEntry.TabIndex = 0;
            this.lblPreviewEntry.Text = "Entry:";
            // 
            // cmbPreviewEntry
            // 
            this.cmbPreviewEntry.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPreviewEntry.Location = new System.Drawing.Point(48, 9);
            this.cmbPreviewEntry.Name = "cmbPreviewEntry";
            this.cmbPreviewEntry.Size = new System.Drawing.Size(170, 21);
            this.cmbPreviewEntry.TabIndex = 1;
            // 
            // lblPreviewLanguage
            // 
            this.lblPreviewLanguage.AutoSize = true;
            this.lblPreviewLanguage.Location = new System.Drawing.Point(230, 13);
            this.lblPreviewLanguage.Name = "lblPreviewLanguage";
            this.lblPreviewLanguage.Size = new System.Drawing.Size(58, 13);
            this.lblPreviewLanguage.TabIndex = 2;
            this.lblPreviewLanguage.Text = "Language:";
            // 
            // cmbPreviewLanguage
            // 
            this.cmbPreviewLanguage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPreviewLanguage.Items.AddRange(new object[] {
            "English",
            "French",
            "German",
            "Italian",
            "Spanish",
            "Polish",
            "Korean",
            "Chinese (Traditional)",
            "Chinese (Simplified)",
            "Japanese"});
            this.cmbPreviewLanguage.Location = new System.Drawing.Point(298, 9);
            this.cmbPreviewLanguage.Name = "cmbPreviewLanguage";
            this.cmbPreviewLanguage.Size = new System.Drawing.Size(170, 21);
            this.cmbPreviewLanguage.TabIndex = 3;
            // 
            // btnRefreshPreview
            // 
            this.btnRefreshPreview.Location = new System.Drawing.Point(478, 7);
            this.btnRefreshPreview.Name = "btnRefreshPreview";
            this.btnRefreshPreview.Size = new System.Drawing.Size(112, 26);
            this.btnRefreshPreview.TabIndex = 4;
            this.btnRefreshPreview.Text = "Refresh Preview";
            this.btnRefreshPreview.UseVisualStyleBackColor = true;
            // 
            // tabInspector
            // 
            this.tabInspector.Controls.Add(this.tpgInspectorQuest);
            this.tabInspector.Controls.Add(this.tpgInspectorEntry);
            this.tabInspector.Controls.Add(this.tpgInspectorGFF);
            this.tabInspector.Controls.Add(this.tpgInspectorResource);
            this.tabInspector.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabInspector.Location = new System.Drawing.Point(0, 24);
            this.tabInspector.Multiline = true;
            this.tabInspector.Name = "tabInspector";
            this.tabInspector.SelectedIndex = 0;
            this.tabInspector.Size = new System.Drawing.Size(280, 496);
            this.tabInspector.TabIndex = 0;
            // 
            // tpgInspectorQuest
            // 
            this.tpgInspectorQuest.Controls.Add(this.prgQuest);
            this.tpgInspectorQuest.Location = new System.Drawing.Point(4, 22);
            this.tpgInspectorQuest.Name = "tpgInspectorQuest";
            this.tpgInspectorQuest.Size = new System.Drawing.Size(272, 470);
            this.tpgInspectorQuest.TabIndex = 0;
            this.tpgInspectorQuest.Text = "Quest";
            this.tpgInspectorQuest.UseVisualStyleBackColor = true;
            // 
            // prgQuest
            // 
            this.prgQuest.Dock = System.Windows.Forms.DockStyle.Fill;
            this.prgQuest.Location = new System.Drawing.Point(0, 0);
            this.prgQuest.Name = "prgQuest";
            this.prgQuest.PropertySort = System.Windows.Forms.PropertySort.Categorized;
            this.prgQuest.Size = new System.Drawing.Size(272, 470);
            this.prgQuest.TabIndex = 0;
            // 
            // tpgInspectorEntry
            // 
            this.tpgInspectorEntry.Controls.Add(this.prgEntry);
            this.tpgInspectorEntry.Location = new System.Drawing.Point(4, 22);
            this.tpgInspectorEntry.Name = "tpgInspectorEntry";
            this.tpgInspectorEntry.Size = new System.Drawing.Size(272, 470);
            this.tpgInspectorEntry.TabIndex = 1;
            this.tpgInspectorEntry.Text = "Entry";
            this.tpgInspectorEntry.UseVisualStyleBackColor = true;
            // 
            // prgEntry
            // 
            this.prgEntry.Dock = System.Windows.Forms.DockStyle.Fill;
            this.prgEntry.Location = new System.Drawing.Point(0, 0);
            this.prgEntry.Name = "prgEntry";
            this.prgEntry.PropertySort = System.Windows.Forms.PropertySort.Categorized;
            this.prgEntry.Size = new System.Drawing.Size(272, 470);
            this.prgEntry.TabIndex = 0;
            // 
            // tpgInspectorGFF
            // 
            this.tpgInspectorGFF.Controls.Add(this.prgGFF);
            this.tpgInspectorGFF.Location = new System.Drawing.Point(4, 22);
            this.tpgInspectorGFF.Name = "tpgInspectorGFF";
            this.tpgInspectorGFF.Size = new System.Drawing.Size(272, 470);
            this.tpgInspectorGFF.TabIndex = 2;
            this.tpgInspectorGFF.Text = "Raw GFF";
            this.tpgInspectorGFF.UseVisualStyleBackColor = true;
            // 
            // prgGFF
            // 
            this.prgGFF.Dock = System.Windows.Forms.DockStyle.Fill;
            this.prgGFF.Location = new System.Drawing.Point(0, 0);
            this.prgGFF.Name = "prgGFF";
            this.prgGFF.PropertySort = System.Windows.Forms.PropertySort.Categorized;
            this.prgGFF.Size = new System.Drawing.Size(272, 470);
            this.prgGFF.TabIndex = 0;
            // 
            // tpgInspectorResource
            // 
            this.tpgInspectorResource.Controls.Add(this.prgResource);
            this.tpgInspectorResource.Location = new System.Drawing.Point(4, 22);
            this.tpgInspectorResource.Name = "tpgInspectorResource";
            this.tpgInspectorResource.Size = new System.Drawing.Size(272, 470);
            this.tpgInspectorResource.TabIndex = 3;
            this.tpgInspectorResource.Text = "Resource";
            this.tpgInspectorResource.UseVisualStyleBackColor = true;
            // 
            // prgResource
            // 
            this.prgResource.Dock = System.Windows.Forms.DockStyle.Fill;
            this.prgResource.Location = new System.Drawing.Point(0, 0);
            this.prgResource.Name = "prgResource";
            this.prgResource.PropertySort = System.Windows.Forms.PropertySort.Categorized;
            this.prgResource.Size = new System.Drawing.Size(272, 470);
            this.prgResource.TabIndex = 0;
            // 
            // lblInspector
            // 
            this.lblInspector.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblInspector.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblInspector.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblInspector.Location = new System.Drawing.Point(0, 0);
            this.lblInspector.Name = "lblInspector";
            this.lblInspector.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.lblInspector.Size = new System.Drawing.Size(280, 24);
            this.lblInspector.TabIndex = 1;
            this.lblInspector.Text = "Property Inspector";
            this.lblInspector.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tabDiagnostics
            // 
            this.tabDiagnostics.Controls.Add(this.tpgValidation);
            this.tabDiagnostics.Controls.Add(this.tpgReferences);
            this.tabDiagnostics.Controls.Add(this.tpgFindResults);
            this.tabDiagnostics.Controls.Add(this.tpgChangeHistory);
            this.tabDiagnostics.Controls.Add(this.tpgOutput);
            this.tabDiagnostics.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabDiagnostics.Location = new System.Drawing.Point(0, 0);
            this.tabDiagnostics.Name = "tabDiagnostics";
            this.tabDiagnostics.SelectedIndex = 0;
            this.tabDiagnostics.Size = new System.Drawing.Size(1424, 180);
            this.tabDiagnostics.TabIndex = 0;
            // 
            // tpgValidation
            // 
            this.tpgValidation.Controls.Add(this.lvwValidation);
            this.tpgValidation.Controls.Add(this.tlsValidation);
            this.tpgValidation.Location = new System.Drawing.Point(4, 22);
            this.tpgValidation.Name = "tpgValidation";
            this.tpgValidation.Size = new System.Drawing.Size(1416, 154);
            this.tpgValidation.TabIndex = 0;
            this.tpgValidation.Text = "Validation";
            this.tpgValidation.UseVisualStyleBackColor = true;
            // 
            // lvwValidation
            // 
            this.lvwValidation.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.clmValidationSeverity,
            this.clmValidationCode,
            this.clmValidationQuest,
            this.clmValidationEntry,
            this.clmValidationDescription});
            this.lvwValidation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwValidation.FullRowSelect = true;
            this.lvwValidation.GridLines = true;
            this.lvwValidation.HideSelection = false;
            this.lvwValidation.Location = new System.Drawing.Point(0, 25);
            this.lvwValidation.Name = "lvwValidation";
            this.lvwValidation.Size = new System.Drawing.Size(1416, 129);
            this.lvwValidation.TabIndex = 0;
            this.lvwValidation.UseCompatibleStateImageBehavior = false;
            this.lvwValidation.View = System.Windows.Forms.View.Details;
            // 
            // clmValidationSeverity
            // 
            this.clmValidationSeverity.Text = "Severity";
            this.clmValidationSeverity.Width = 90;
            // 
            // clmValidationCode
            // 
            this.clmValidationCode.Text = "Code";
            this.clmValidationCode.Width = 100;
            // 
            // clmValidationQuest
            // 
            this.clmValidationQuest.Text = "Quest Tag";
            this.clmValidationQuest.Width = 200;
            // 
            // clmValidationEntry
            // 
            this.clmValidationEntry.Text = "Entry ID";
            this.clmValidationEntry.Width = 90;
            // 
            // clmValidationDescription
            // 
            this.clmValidationDescription.Text = "Description";
            this.clmValidationDescription.Width = 900;
            // 
            // tlsValidation
            // 
            this.tlsValidation.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsValidation.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbRunValidation,
            this.tsbClearValidation,
            this.tsbExportValidation,
            this.tssValidation,
            this.tsbShowErrors,
            this.tsbShowWarnings,
            this.tsbShowMessages});
            this.tlsValidation.Location = new System.Drawing.Point(0, 0);
            this.tlsValidation.Name = "tlsValidation";
            this.tlsValidation.Size = new System.Drawing.Size(1416, 25);
            this.tlsValidation.TabIndex = 1;
            // 
            // tsbRunValidation
            // 
            this.tsbRunValidation.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRunValidation.Name = "tsbRunValidation";
            this.tsbRunValidation.Size = new System.Drawing.Size(87, 22);
            this.tsbRunValidation.Text = "Run Validation";
            // 
            // tsbClearValidation
            // 
            this.tsbClearValidation.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbClearValidation.Name = "tsbClearValidation";
            this.tsbClearValidation.Size = new System.Drawing.Size(38, 22);
            this.tsbClearValidation.Text = "Clear";
            // 
            // tsbExportValidation
            // 
            this.tsbExportValidation.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbExportValidation.Name = "tsbExportValidation";
            this.tsbExportValidation.Size = new System.Drawing.Size(83, 22);
            this.tsbExportValidation.Text = "Export Report";
            // 
            // tssValidation
            // 
            this.tssValidation.Name = "tssValidation";
            this.tssValidation.Size = new System.Drawing.Size(6, 25);
            // 
            // tsbShowErrors
            // 
            this.tsbShowErrors.Checked = true;
            this.tsbShowErrors.CheckOnClick = true;
            this.tsbShowErrors.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsbShowErrors.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbShowErrors.Name = "tsbShowErrors";
            this.tsbShowErrors.Size = new System.Drawing.Size(41, 22);
            this.tsbShowErrors.Text = "Errors";
            // 
            // tsbShowWarnings
            // 
            this.tsbShowWarnings.Checked = true;
            this.tsbShowWarnings.CheckOnClick = true;
            this.tsbShowWarnings.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsbShowWarnings.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbShowWarnings.Name = "tsbShowWarnings";
            this.tsbShowWarnings.Size = new System.Drawing.Size(61, 22);
            this.tsbShowWarnings.Text = "Warnings";
            // 
            // tsbShowMessages
            // 
            this.tsbShowMessages.Checked = true;
            this.tsbShowMessages.CheckOnClick = true;
            this.tsbShowMessages.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsbShowMessages.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbShowMessages.Name = "tsbShowMessages";
            this.tsbShowMessages.Size = new System.Drawing.Size(62, 22);
            this.tsbShowMessages.Text = "Messages";
            // 
            // tpgReferences
            // 
            this.tpgReferences.Controls.Add(this.lvwReferences);
            this.tpgReferences.Location = new System.Drawing.Point(4, 22);
            this.tpgReferences.Name = "tpgReferences";
            this.tpgReferences.Size = new System.Drawing.Size(1416, 154);
            this.tpgReferences.TabIndex = 1;
            this.tpgReferences.Text = "References";
            this.tpgReferences.UseVisualStyleBackColor = true;
            // 
            // lvwReferences
            // 
            this.lvwReferences.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.clmReferenceResource,
            this.clmReferenceType,
            this.clmReferenceQuest,
            this.clmReferenceEntry,
            this.clmReferenceOperation,
            this.clmReferenceLocation});
            this.lvwReferences.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwReferences.FullRowSelect = true;
            this.lvwReferences.GridLines = true;
            this.lvwReferences.HideSelection = false;
            this.lvwReferences.Location = new System.Drawing.Point(0, 0);
            this.lvwReferences.Name = "lvwReferences";
            this.lvwReferences.Size = new System.Drawing.Size(1416, 154);
            this.lvwReferences.TabIndex = 0;
            this.lvwReferences.UseCompatibleStateImageBehavior = false;
            this.lvwReferences.View = System.Windows.Forms.View.Details;
            // 
            // clmReferenceResource
            // 
            this.clmReferenceResource.Text = "Resource";
            this.clmReferenceResource.Width = 180;
            // 
            // clmReferenceType
            // 
            this.clmReferenceType.Text = "Type";
            this.clmReferenceType.Width = 80;
            // 
            // clmReferenceQuest
            // 
            this.clmReferenceQuest.Text = "Quest Tag";
            this.clmReferenceQuest.Width = 180;
            // 
            // clmReferenceEntry
            // 
            this.clmReferenceEntry.Text = "Entry ID";
            this.clmReferenceEntry.Width = 80;
            // 
            // clmReferenceOperation
            // 
            this.clmReferenceOperation.Text = "Operation";
            this.clmReferenceOperation.Width = 220;
            // 
            // clmReferenceLocation
            // 
            this.clmReferenceLocation.Text = "Location";
            this.clmReferenceLocation.Width = 620;
            // 
            // tpgFindResults
            // 
            this.tpgFindResults.Controls.Add(this.lvwFindResults);
            this.tpgFindResults.Location = new System.Drawing.Point(4, 22);
            this.tpgFindResults.Name = "tpgFindResults";
            this.tpgFindResults.Size = new System.Drawing.Size(1416, 154);
            this.tpgFindResults.TabIndex = 2;
            this.tpgFindResults.Text = "Find Results";
            this.tpgFindResults.UseVisualStyleBackColor = true;
            // 
            // lvwFindResults
            // 
            this.lvwFindResults.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.clmFindQuest,
            this.clmFindEntry,
            this.clmFindField,
            this.clmFindValue});
            this.lvwFindResults.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwFindResults.FullRowSelect = true;
            this.lvwFindResults.GridLines = true;
            this.lvwFindResults.HideSelection = false;
            this.lvwFindResults.Location = new System.Drawing.Point(0, 0);
            this.lvwFindResults.Name = "lvwFindResults";
            this.lvwFindResults.Size = new System.Drawing.Size(1416, 154);
            this.lvwFindResults.TabIndex = 0;
            this.lvwFindResults.UseCompatibleStateImageBehavior = false;
            this.lvwFindResults.View = System.Windows.Forms.View.Details;
            // 
            // clmFindQuest
            // 
            this.clmFindQuest.Text = "Quest Tag";
            this.clmFindQuest.Width = 220;
            // 
            // clmFindEntry
            // 
            this.clmFindEntry.Text = "Entry ID";
            this.clmFindEntry.Width = 90;
            // 
            // clmFindField
            // 
            this.clmFindField.Text = "Field";
            this.clmFindField.Width = 180;
            // 
            // clmFindValue
            // 
            this.clmFindValue.Text = "Matching Value";
            this.clmFindValue.Width = 880;
            // 
            // tpgChangeHistory
            // 
            this.tpgChangeHistory.Controls.Add(this.lvwChangeHistory);
            this.tpgChangeHistory.Location = new System.Drawing.Point(4, 22);
            this.tpgChangeHistory.Name = "tpgChangeHistory";
            this.tpgChangeHistory.Size = new System.Drawing.Size(1416, 154);
            this.tpgChangeHistory.TabIndex = 3;
            this.tpgChangeHistory.Text = "Change History";
            this.tpgChangeHistory.UseVisualStyleBackColor = true;
            // 
            // lvwChangeHistory
            // 
            this.lvwChangeHistory.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.clmHistoryTime,
            this.clmHistoryQuest,
            this.clmHistoryEntry,
            this.clmHistoryOperation,
            this.clmHistoryOriginal,
            this.clmHistoryCurrent});
            this.lvwChangeHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwChangeHistory.FullRowSelect = true;
            this.lvwChangeHistory.GridLines = true;
            this.lvwChangeHistory.HideSelection = false;
            this.lvwChangeHistory.Location = new System.Drawing.Point(0, 0);
            this.lvwChangeHistory.Name = "lvwChangeHistory";
            this.lvwChangeHistory.Size = new System.Drawing.Size(1416, 154);
            this.lvwChangeHistory.TabIndex = 0;
            this.lvwChangeHistory.UseCompatibleStateImageBehavior = false;
            this.lvwChangeHistory.View = System.Windows.Forms.View.Details;
            // 
            // clmHistoryTime
            // 
            this.clmHistoryTime.Text = "Time";
            this.clmHistoryTime.Width = 130;
            // 
            // clmHistoryQuest
            // 
            this.clmHistoryQuest.Text = "Quest Tag";
            this.clmHistoryQuest.Width = 180;
            // 
            // clmHistoryEntry
            // 
            this.clmHistoryEntry.Text = "Entry ID";
            this.clmHistoryEntry.Width = 80;
            // 
            // clmHistoryOperation
            // 
            this.clmHistoryOperation.Text = "Operation";
            this.clmHistoryOperation.Width = 180;
            // 
            // clmHistoryOriginal
            // 
            this.clmHistoryOriginal.Text = "Original Value";
            this.clmHistoryOriginal.Width = 400;
            // 
            // clmHistoryCurrent
            // 
            this.clmHistoryCurrent.Text = "Current Value";
            this.clmHistoryCurrent.Width = 400;
            // 
            // tpgOutput
            // 
            this.tpgOutput.Controls.Add(this.rtbOutput);
            this.tpgOutput.Controls.Add(this.tlsOutput);
            this.tpgOutput.Location = new System.Drawing.Point(4, 22);
            this.tpgOutput.Name = "tpgOutput";
            this.tpgOutput.Size = new System.Drawing.Size(1416, 154);
            this.tpgOutput.TabIndex = 4;
            this.tpgOutput.Text = "Output";
            this.tpgOutput.UseVisualStyleBackColor = true;
            // 
            // rtbOutput
            // 
            this.rtbOutput.BackColor = System.Drawing.SystemColors.Window;
            this.rtbOutput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbOutput.Font = new System.Drawing.Font("Consolas", 9F);
            this.rtbOutput.Location = new System.Drawing.Point(0, 25);
            this.rtbOutput.Name = "rtbOutput";
            this.rtbOutput.ReadOnly = true;
            this.rtbOutput.Size = new System.Drawing.Size(1416, 129);
            this.rtbOutput.TabIndex = 0;
            this.rtbOutput.Text = "Odyssey Journal Editor ready.\nNo journal resource loaded.";
            this.rtbOutput.WordWrap = false;
            // 
            // tlsOutput
            // 
            this.tlsOutput.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsOutput.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbClearOutput,
            this.tsbSaveOutput});
            this.tlsOutput.Location = new System.Drawing.Point(0, 0);
            this.tlsOutput.Name = "tlsOutput";
            this.tlsOutput.Size = new System.Drawing.Size(1416, 25);
            this.tlsOutput.TabIndex = 1;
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
            // stsMain
            // 
            this.stsMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.sslStatus,
            this.sslQuestCount,
            this.sslEntryCount,
            this.sslErrorCount,
            this.sslWarningCount,
            this.sslModified,
            this.tspProgress});
            this.stsMain.Location = new System.Drawing.Point(0, 816);
            this.stsMain.Name = "stsMain";
            this.stsMain.Size = new System.Drawing.Size(1440, 24);
            this.stsMain.TabIndex = 4;
            // 
            // sslStatus
            // 
            this.sslStatus.Name = "sslStatus";
            this.sslStatus.Size = new System.Drawing.Size(814, 19);
            this.sslStatus.Spring = true;
            this.sslStatus.Text = "Ready";
            this.sslStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // sslQuestCount
            // 
            this.sslQuestCount.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
            this.sslQuestCount.Name = "sslQuestCount";
            this.sslQuestCount.Size = new System.Drawing.Size(59, 19);
            this.sslQuestCount.Text = "Quests: 0";
            // 
            // sslEntryCount
            // 
            this.sslEntryCount.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
            this.sslEntryCount.Name = "sslEntryCount";
            this.sslEntryCount.Size = new System.Drawing.Size(58, 19);
            this.sslEntryCount.Text = "Entries: 0";
            // 
            // sslErrorCount
            // 
            this.sslErrorCount.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
            this.sslErrorCount.Name = "sslErrorCount";
            this.sslErrorCount.Size = new System.Drawing.Size(53, 19);
            this.sslErrorCount.Text = "Errors: 0";
            // 
            // sslWarningCount
            // 
            this.sslWarningCount.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
            this.sslWarningCount.Name = "sslWarningCount";
            this.sslWarningCount.Size = new System.Drawing.Size(73, 19);
            this.sslWarningCount.Text = "Warnings: 0";
            // 
            // sslModified
            // 
            this.sslModified.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
            this.sslModified.Name = "sslModified";
            this.sslModified.Size = new System.Drawing.Size(74, 19);
            this.sslModified.Text = "Unmodified";
            // 
            // tspProgress
            // 
            this.tspProgress.Name = "tspProgress";
            this.tspProgress.Size = new System.Drawing.Size(140, 18);
            // 
            // ttpMain
            // 
            this.ttpMain.AutoPopDelay = 10000;
            this.ttpMain.InitialDelay = 500;
            this.ttpMain.ReshowDelay = 100;
            this.ttpMain.ShowAlways = true;
            // 
            // erpMain
            // 
            this.erpMain.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.erpMain.ContainerControl = this;
            // 
            // OdysseyJournalEditorForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1440, 840);
            this.Controls.Add(this.spcMain);
            this.Controls.Add(this.pnlResourceInformation);
            this.Controls.Add(this.stsMain);
            this.Controls.Add(this.tlsMain);
            this.Controls.Add(this.mnuMain);
            this.MainMenuStrip = this.mnuMain;
            this.MinimumSize = new System.Drawing.Size(1280, 720);
            this.Name = "OdysseyJournalEditorForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Odyssey Desktop - Journal Editor";
            this.mnuMain.ResumeLayout(false);
            this.mnuMain.PerformLayout();
            this.tlsMain.ResumeLayout(false);
            this.tlsMain.PerformLayout();
            this.pnlResourceInformation.ResumeLayout(false);
            this.pnlResourceInformation.PerformLayout();
            this.spcMain.Panel1.ResumeLayout(false);
            this.spcMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcMain)).EndInit();
            this.spcMain.ResumeLayout(false);
            this.spcExplorer.Panel1.ResumeLayout(false);
            this.spcExplorer.Panel1.PerformLayout();
            this.spcExplorer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcExplorer)).EndInit();
            this.spcExplorer.ResumeLayout(false);
            this.cmsQuests.ResumeLayout(false);
            this.tlsQuestExplorer.ResumeLayout(false);
            this.tlsQuestExplorer.PerformLayout();
            this.pnlQuestFilter.ResumeLayout(false);
            this.pnlQuestFilter.PerformLayout();
            this.spcWorkspace.Panel1.ResumeLayout(false);
            this.spcWorkspace.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcWorkspace)).EndInit();
            this.spcWorkspace.ResumeLayout(false);
            this.tabJournal.ResumeLayout(false);
            this.tpgQuest.ResumeLayout(false);
            this.grpQuestIdentity.ResumeLayout(false);
            this.grpQuestIdentity.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuestNameStringRef)).EndInit();
            this.grpQuestProperties.ResumeLayout(false);
            this.grpQuestProperties.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuestPriority)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numQuestPlotIndex)).EndInit();
            this.grpQuestSummary.ResumeLayout(false);
            this.tpgEntries.ResumeLayout(false);
            this.tpgEntries.PerformLayout();
            this.cmsEntries.ResumeLayout(false);
            this.tlsEntries.ResumeLayout(false);
            this.tlsEntries.PerformLayout();
            this.tpgEntry.ResumeLayout(false);
            this.grpEntryText.ResumeLayout(false);
            this.pnlEntryActions.ResumeLayout(false);
            this.pnlEntryActions.PerformLayout();
            this.pnlEntryLanguage.ResumeLayout(false);
            this.pnlEntryLanguage.PerformLayout();
            this.grpEntryProperties.ResumeLayout(false);
            this.grpEntryProperties.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numEntryID)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numEntryExperience)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numEntryStringRef)).EndInit();
            this.tpgLocalisedStrings.ResumeLayout(false);
            this.tpgLocalisedStrings.PerformLayout();
            this.spcLocalisedStrings.Panel1.ResumeLayout(false);
            this.spcLocalisedStrings.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcLocalisedStrings)).EndInit();
            this.spcLocalisedStrings.ResumeLayout(false);
            this.pnlLocalisedStringActions.ResumeLayout(false);
            this.tlsLocalisedStrings.ResumeLayout(false);
            this.tlsLocalisedStrings.PerformLayout();
            this.pnlLocalisedStringInformation.ResumeLayout(false);
            this.pnlLocalisedStringInformation.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numLocalisedStringReference)).EndInit();
            this.tpgProgression.ResumeLayout(false);
            this.tpgProgression.PerformLayout();
            this.tlsProgression.ResumeLayout(false);
            this.tlsProgression.PerformLayout();
            this.tpgPreview.ResumeLayout(false);
            this.pnlJournalPreview.ResumeLayout(false);
            this.pnlPreviewOptions.ResumeLayout(false);
            this.pnlPreviewOptions.PerformLayout();
            this.tabInspector.ResumeLayout(false);
            this.tpgInspectorQuest.ResumeLayout(false);
            this.tpgInspectorEntry.ResumeLayout(false);
            this.tpgInspectorGFF.ResumeLayout(false);
            this.tpgInspectorResource.ResumeLayout(false);
            this.tabDiagnostics.ResumeLayout(false);
            this.tpgValidation.ResumeLayout(false);
            this.tpgValidation.PerformLayout();
            this.tlsValidation.ResumeLayout(false);
            this.tlsValidation.PerformLayout();
            this.tpgReferences.ResumeLayout(false);
            this.tpgFindResults.ResumeLayout(false);
            this.tpgChangeHistory.ResumeLayout(false);
            this.tpgOutput.ResumeLayout(false);
            this.tpgOutput.PerformLayout();
            this.tlsOutput.ResumeLayout(false);
            this.tlsOutput.PerformLayout();
            this.stsMain.ResumeLayout(false);
            this.stsMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.erpMain)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip mnuMain;

        private System.Windows.Forms.ToolStripMenuItem mnuFile;
        private System.Windows.Forms.ToolStripMenuItem mnuFileNew;
        private System.Windows.Forms.ToolStripMenuItem mnuFileOpen;
        private System.Windows.Forms.ToolStripMenuItem mnuFileSave;
        private System.Windows.Forms.ToolStripMenuItem mnuFileSaveAs;
        private System.Windows.Forms.ToolStripMenuItem mnuFileImport;
        private System.Windows.Forms.ToolStripMenuItem mnuFileExport;
        private System.Windows.Forms.ToolStripMenuItem mnuFileClose;

        private System.Windows.Forms.ToolStripMenuItem mnuEdit;
        private System.Windows.Forms.ToolStripMenuItem mnuEditUndo;
        private System.Windows.Forms.ToolStripMenuItem mnuEditRedo;
        private System.Windows.Forms.ToolStripMenuItem mnuEditCut;
        private System.Windows.Forms.ToolStripMenuItem mnuEditCopy;
        private System.Windows.Forms.ToolStripMenuItem mnuEditPaste;
        private System.Windows.Forms.ToolStripMenuItem mnuEditDuplicate;
        private System.Windows.Forms.ToolStripMenuItem mnuEditDelete;
        private System.Windows.Forms.ToolStripMenuItem mnuEditFind;

        private System.Windows.Forms.ToolStripMenuItem mnuQuest;
        private System.Windows.Forms.ToolStripMenuItem mnuQuestAdd;
        private System.Windows.Forms.ToolStripMenuItem mnuQuestDuplicate;
        private System.Windows.Forms.ToolStripMenuItem mnuQuestRemove;
        private System.Windows.Forms.ToolStripMenuItem mnuQuestMoveUp;
        private System.Windows.Forms.ToolStripMenuItem mnuQuestMoveDown;
        private System.Windows.Forms.ToolStripMenuItem mnuQuestProperties;

        private System.Windows.Forms.ToolStripMenuItem mnuEntry;
        private System.Windows.Forms.ToolStripMenuItem mnuEntryAdd;
        private System.Windows.Forms.ToolStripMenuItem mnuEntryDuplicate;
        private System.Windows.Forms.ToolStripMenuItem mnuEntryRemove;
        private System.Windows.Forms.ToolStripMenuItem mnuEntryMoveUp;
        private System.Windows.Forms.ToolStripMenuItem mnuEntryMoveDown;
        private System.Windows.Forms.ToolStripMenuItem mnuEntrySort;

        private System.Windows.Forms.ToolStripMenuItem mnuView;
        private System.Windows.Forms.ToolStripMenuItem mnuViewExpandAll;
        private System.Windows.Forms.ToolStripMenuItem mnuViewCollapseAll;
        private System.Windows.Forms.ToolStripMenuItem mnuViewProgression;
        private System.Windows.Forms.ToolStripMenuItem mnuViewProperties;
        private System.Windows.Forms.ToolStripMenuItem mnuViewOutput;

        private System.Windows.Forms.ToolStripMenuItem mnuTools;
        private System.Windows.Forms.ToolStripMenuItem mnuToolsValidate;
        private System.Windows.Forms.ToolStripMenuItem mnuToolsFindReferences;
        private System.Windows.Forms.ToolStripMenuItem mnuToolsFindDuplicateTags;
        private System.Windows.Forms.ToolStripMenuItem mnuToolsFindDuplicateEntries;
        private System.Windows.Forms.ToolStripMenuItem mnuToolsResolveStrings;
        private System.Windows.Forms.ToolStripMenuItem mnuToolsExportReport;

        private System.Windows.Forms.ToolStrip tlsMain;
        private System.Windows.Forms.ToolStripButton tsbNew;
        private System.Windows.Forms.ToolStripButton tsbOpen;
        private System.Windows.Forms.ToolStripButton tsbSave;
        private System.Windows.Forms.ToolStripButton tsbSaveAs;
        private System.Windows.Forms.ToolStripSeparator tssFile;
        private System.Windows.Forms.ToolStripButton tsbUndo;
        private System.Windows.Forms.ToolStripButton tsbRedo;
        private System.Windows.Forms.ToolStripSeparator tssEdit;
        private System.Windows.Forms.ToolStripButton tsbAddQuest;
        private System.Windows.Forms.ToolStripButton tsbAddEntry;
        private System.Windows.Forms.ToolStripButton tsbDuplicate;
        private System.Windows.Forms.ToolStripButton tsbDelete;
        private System.Windows.Forms.ToolStripSeparator tssQuest;
        private System.Windows.Forms.ToolStripButton tsbFind;
        private System.Windows.Forms.ToolStripButton tsbValidate;
        private System.Windows.Forms.ToolStripButton tsbPreview;
        private System.Windows.Forms.ToolStripButton tsbExport;

        private System.Windows.Forms.Panel pnlResourceInformation;
        private System.Windows.Forms.Label lblResourceName;
        private System.Windows.Forms.TextBox txtResourceName;
        private System.Windows.Forms.Label lblTargetGame;
        private System.Windows.Forms.ComboBox cmbTargetGame;
        private System.Windows.Forms.Label lblResourceSource;
        private System.Windows.Forms.TextBox txtResourceSource;

        private System.Windows.Forms.SplitContainer spcMain;
        private System.Windows.Forms.SplitContainer spcExplorer;
        private System.Windows.Forms.SplitContainer spcWorkspace;

        private System.Windows.Forms.Label lblQuestExplorer;
        private System.Windows.Forms.Panel pnlQuestFilter;
        private System.Windows.Forms.TextBox txtQuestFilter;
        private System.Windows.Forms.Button btnClearQuestFilter;
        private System.Windows.Forms.TreeView tvwQuests;
        private System.Windows.Forms.ToolStrip tlsQuestExplorer;
        private System.Windows.Forms.ToolStripButton tsbExpandAll;
        private System.Windows.Forms.ToolStripButton tsbCollapseAll;
        private System.Windows.Forms.ToolStripButton tsbRefreshQuests;

        private System.Windows.Forms.TabControl tabJournal;
        private System.Windows.Forms.TabPage tpgQuest;
        private System.Windows.Forms.TabPage tpgEntries;
        private System.Windows.Forms.TabPage tpgEntry;
        private System.Windows.Forms.TabPage tpgLocalisedStrings;
        private System.Windows.Forms.TabPage tpgProgression;
        private System.Windows.Forms.TabPage tpgPreview;

        private System.Windows.Forms.GroupBox grpQuestIdentity;
        private System.Windows.Forms.Label lblQuestTag;
        private System.Windows.Forms.TextBox txtQuestTag;
        private System.Windows.Forms.Label lblQuestName;
        private System.Windows.Forms.TextBox txtQuestName;
        private System.Windows.Forms.Label lblQuestNameStringRef;
        private System.Windows.Forms.NumericUpDown numQuestNameStringRef;
        private System.Windows.Forms.Button btnResolveQuestName;
        private System.Windows.Forms.Button btnEditQuestName;

        private System.Windows.Forms.GroupBox grpQuestProperties;
        private System.Windows.Forms.Label lblQuestPriority;
        private System.Windows.Forms.NumericUpDown numQuestPriority;
        private System.Windows.Forms.Label lblQuestPlanet;
        private System.Windows.Forms.ComboBox cmbQuestPlanet;
        private System.Windows.Forms.Label lblQuestPlotIndex;
        private System.Windows.Forms.NumericUpDown numQuestPlotIndex;
        private System.Windows.Forms.Label lblQuestEntryCount;
        private System.Windows.Forms.TextBox txtQuestEntryCount;

        private System.Windows.Forms.GroupBox grpQuestSummary;
        private System.Windows.Forms.RichTextBox rtbQuestSummary;

        private System.Windows.Forms.ToolStrip tlsEntries;
        private System.Windows.Forms.ToolStripButton tsbEntryAdd;
        private System.Windows.Forms.ToolStripButton tsbEntryEdit;
        private System.Windows.Forms.ToolStripButton tsbEntryDuplicate;
        private System.Windows.Forms.ToolStripButton tsbEntryRemove;
        private System.Windows.Forms.ToolStripSeparator tssEntries;
        private System.Windows.Forms.ToolStripButton tsbEntryMoveUp;
        private System.Windows.Forms.ToolStripButton tsbEntryMoveDown;
        private System.Windows.Forms.ToolStripButton tsbEntrySort;

        private System.Windows.Forms.ListView lvwEntries;
        private System.Windows.Forms.ColumnHeader clmEntryIndex;
        private System.Windows.Forms.ColumnHeader clmEntryID;
        private System.Windows.Forms.ColumnHeader clmEntryText;
        private System.Windows.Forms.ColumnHeader clmEntryStringRef;
        private System.Windows.Forms.ColumnHeader clmEntryExperience;
        private System.Windows.Forms.ColumnHeader clmEntryEnd;

        private System.Windows.Forms.GroupBox grpEntryProperties;
        private System.Windows.Forms.Label lblEntryID;
        private System.Windows.Forms.NumericUpDown numEntryID;
        private System.Windows.Forms.Label lblEntryExperience;
        private System.Windows.Forms.NumericUpDown numEntryExperience;
        private System.Windows.Forms.CheckBox chkEntryEnd;
        private System.Windows.Forms.Label lblEntryStringRef;
        private System.Windows.Forms.NumericUpDown numEntryStringRef;
        private System.Windows.Forms.Button btnResolveEntryString;

        private System.Windows.Forms.GroupBox grpEntryText;
        private System.Windows.Forms.Panel pnlEntryLanguage;
        private System.Windows.Forms.Label lblEntryLanguage;
        private System.Windows.Forms.ComboBox cmbEntryLanguage;
        private System.Windows.Forms.Label lblEntryGender;
        private System.Windows.Forms.ComboBox cmbEntryGender;
        private System.Windows.Forms.RichTextBox rtbEntryText;
        private System.Windows.Forms.Panel pnlEntryActions;
        private System.Windows.Forms.Label lblEntryCharacterCount;
        private System.Windows.Forms.Button btnApplyEntry;
        private System.Windows.Forms.Button btnRevertEntry;

        private System.Windows.Forms.Panel pnlLocalisedStringInformation;
        private System.Windows.Forms.Label lblLocalisedStringTarget;
        private System.Windows.Forms.ComboBox cmbLocalisedStringTarget;
        private System.Windows.Forms.Label lblLocalisedStringReference;
        private System.Windows.Forms.NumericUpDown numLocalisedStringReference;

        private System.Windows.Forms.ToolStrip tlsLocalisedStrings;
        private System.Windows.Forms.ToolStripButton tsbAddLocalisedString;
        private System.Windows.Forms.ToolStripButton tsbEditLocalisedString;
        private System.Windows.Forms.ToolStripButton tsbRemoveLocalisedString;
        private System.Windows.Forms.ToolStripButton tsbResolveLocalisedString;

        private System.Windows.Forms.SplitContainer spcLocalisedStrings;
        private System.Windows.Forms.ListView lvwLocalisedStrings;
        private System.Windows.Forms.ColumnHeader clmLocalisedLanguage;
        private System.Windows.Forms.ColumnHeader clmLocalisedGender;
        private System.Windows.Forms.ColumnHeader clmLocalisedStringID;
        private System.Windows.Forms.ColumnHeader clmLocalisedText;
        private System.Windows.Forms.RichTextBox rtbLocalisedString;
        private System.Windows.Forms.Panel pnlLocalisedStringActions;
        private System.Windows.Forms.Button btnApplyLocalisedString;
        private System.Windows.Forms.Button btnRevertLocalisedString;

        private System.Windows.Forms.ToolStrip tlsProgression;
        private System.Windows.Forms.ToolStripButton tsbRefreshProgression;
        private System.Windows.Forms.ToolStripButton tsbFocusProgression;
        private System.Windows.Forms.ToolStripButton tsbInspectReferences;
        private System.Windows.Forms.ToolStripButton tsbExportProgression;

        private System.Windows.Forms.ListView lvwProgression;
        private System.Windows.Forms.ColumnHeader clmProgressionOrder;
        private System.Windows.Forms.ColumnHeader clmProgressionEntryID;
        private System.Windows.Forms.ColumnHeader clmProgressionState;
        private System.Windows.Forms.ColumnHeader clmProgressionExperience;
        private System.Windows.Forms.ColumnHeader clmProgressionReferences;
        private System.Windows.Forms.ColumnHeader clmProgressionDescription;

        private System.Windows.Forms.Panel pnlPreviewOptions;
        private System.Windows.Forms.Label lblPreviewEntry;
        private System.Windows.Forms.ComboBox cmbPreviewEntry;
        private System.Windows.Forms.Label lblPreviewLanguage;
        private System.Windows.Forms.ComboBox cmbPreviewLanguage;
        private System.Windows.Forms.Button btnRefreshPreview;

        private System.Windows.Forms.Panel pnlJournalPreview;
        private System.Windows.Forms.Label lblPreviewQuestName;
        private System.Windows.Forms.Label lblPreviewQuestState;
        private System.Windows.Forms.RichTextBox rtbJournalPreview;

        private System.Windows.Forms.Label lblInspector;
        private System.Windows.Forms.TabControl tabInspector;
        private System.Windows.Forms.TabPage tpgInspectorQuest;
        private System.Windows.Forms.TabPage tpgInspectorEntry;
        private System.Windows.Forms.TabPage tpgInspectorGFF;
        private System.Windows.Forms.TabPage tpgInspectorResource;

        private System.Windows.Forms.PropertyGrid prgQuest;
        private System.Windows.Forms.PropertyGrid prgEntry;
        private System.Windows.Forms.PropertyGrid prgGFF;
        private System.Windows.Forms.PropertyGrid prgResource;

        private System.Windows.Forms.TabControl tabDiagnostics;
        private System.Windows.Forms.TabPage tpgValidation;
        private System.Windows.Forms.TabPage tpgReferences;
        private System.Windows.Forms.TabPage tpgFindResults;
        private System.Windows.Forms.TabPage tpgChangeHistory;
        private System.Windows.Forms.TabPage tpgOutput;

        private System.Windows.Forms.ToolStrip tlsValidation;
        private System.Windows.Forms.ToolStripButton tsbRunValidation;
        private System.Windows.Forms.ToolStripButton tsbClearValidation;
        private System.Windows.Forms.ToolStripButton tsbExportValidation;
        private System.Windows.Forms.ToolStripSeparator tssValidation;
        private System.Windows.Forms.ToolStripButton tsbShowErrors;
        private System.Windows.Forms.ToolStripButton tsbShowWarnings;
        private System.Windows.Forms.ToolStripButton tsbShowMessages;

        private System.Windows.Forms.ListView lvwValidation;
        private System.Windows.Forms.ColumnHeader clmValidationSeverity;
        private System.Windows.Forms.ColumnHeader clmValidationCode;
        private System.Windows.Forms.ColumnHeader clmValidationQuest;
        private System.Windows.Forms.ColumnHeader clmValidationEntry;
        private System.Windows.Forms.ColumnHeader clmValidationDescription;

        private System.Windows.Forms.ListView lvwReferences;
        private System.Windows.Forms.ColumnHeader clmReferenceResource;
        private System.Windows.Forms.ColumnHeader clmReferenceType;
        private System.Windows.Forms.ColumnHeader clmReferenceQuest;
        private System.Windows.Forms.ColumnHeader clmReferenceEntry;
        private System.Windows.Forms.ColumnHeader clmReferenceOperation;
        private System.Windows.Forms.ColumnHeader clmReferenceLocation;

        private System.Windows.Forms.ListView lvwFindResults;
        private System.Windows.Forms.ColumnHeader clmFindQuest;
        private System.Windows.Forms.ColumnHeader clmFindEntry;
        private System.Windows.Forms.ColumnHeader clmFindField;
        private System.Windows.Forms.ColumnHeader clmFindValue;

        private System.Windows.Forms.ListView lvwChangeHistory;
        private System.Windows.Forms.ColumnHeader clmHistoryTime;
        private System.Windows.Forms.ColumnHeader clmHistoryQuest;
        private System.Windows.Forms.ColumnHeader clmHistoryEntry;
        private System.Windows.Forms.ColumnHeader clmHistoryOperation;
        private System.Windows.Forms.ColumnHeader clmHistoryOriginal;
        private System.Windows.Forms.ColumnHeader clmHistoryCurrent;

        private System.Windows.Forms.ToolStrip tlsOutput;
        private System.Windows.Forms.ToolStripButton tsbClearOutput;
        private System.Windows.Forms.ToolStripButton tsbSaveOutput;
        private System.Windows.Forms.RichTextBox rtbOutput;

        private System.Windows.Forms.ContextMenuStrip cmsQuests;
        private System.Windows.Forms.ToolStripMenuItem cmsQuestAdd;
        private System.Windows.Forms.ToolStripMenuItem cmsQuestAddEntry;
        private System.Windows.Forms.ToolStripMenuItem cmsQuestDuplicate;
        private System.Windows.Forms.ToolStripMenuItem cmsQuestRename;
        private System.Windows.Forms.ToolStripMenuItem cmsQuestRemove;
        private System.Windows.Forms.ToolStripMenuItem cmsQuestMoveUp;
        private System.Windows.Forms.ToolStripMenuItem cmsQuestMoveDown;
        private System.Windows.Forms.ToolStripMenuItem cmsQuestFindReferences;
        private System.Windows.Forms.ToolStripMenuItem cmsQuestValidate;
        private System.Windows.Forms.ToolStripMenuItem cmsQuestProperties;

        private System.Windows.Forms.ContextMenuStrip cmsEntries;
        private System.Windows.Forms.ToolStripMenuItem cmsEntryAdd;
        private System.Windows.Forms.ToolStripMenuItem cmsEntryEdit;
        private System.Windows.Forms.ToolStripMenuItem cmsEntryDuplicate;
        private System.Windows.Forms.ToolStripMenuItem cmsEntryRemove;
        private System.Windows.Forms.ToolStripMenuItem cmsEntryMoveUp;
        private System.Windows.Forms.ToolStripMenuItem cmsEntryMoveDown;
        private System.Windows.Forms.ToolStripMenuItem cmsEntryFindReferences;
        private System.Windows.Forms.ToolStripMenuItem cmsEntryPreview;
        private System.Windows.Forms.ToolStripMenuItem cmsEntryProperties;

        private System.Windows.Forms.StatusStrip stsMain;
        private System.Windows.Forms.ToolStripStatusLabel sslStatus;
        private System.Windows.Forms.ToolStripStatusLabel sslQuestCount;
        private System.Windows.Forms.ToolStripStatusLabel sslEntryCount;
        private System.Windows.Forms.ToolStripStatusLabel sslErrorCount;
        private System.Windows.Forms.ToolStripStatusLabel sslWarningCount;
        private System.Windows.Forms.ToolStripStatusLabel sslModified;
        private System.Windows.Forms.ToolStripProgressBar tspProgress;

        private System.Windows.Forms.OpenFileDialog ofdJournal;
        private System.Windows.Forms.SaveFileDialog sfdJournal;
        private System.Windows.Forms.OpenFileDialog ofdImport;
        private System.Windows.Forms.SaveFileDialog sfdExport;
        private System.Windows.Forms.SaveFileDialog sfdReport;
        private System.Windows.Forms.SaveFileDialog sfdOutput;

        private System.Windows.Forms.ToolTip ttpMain;
        private System.Windows.Forms.ErrorProvider erpMain;
        private System.ComponentModel.BackgroundWorker bgwValidation;
        private System.ComponentModel.BackgroundWorker bgwReferences;
    }
}