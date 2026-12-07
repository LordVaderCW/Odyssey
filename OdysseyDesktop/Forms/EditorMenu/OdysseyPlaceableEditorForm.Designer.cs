namespace OdysseyDesktop.Forms.EditorMenu
{
    partial class OdysseyPlaceableEditorForm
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();

            this.tlsEditor = new System.Windows.Forms.ToolStrip();
            this.tsbNew = new System.Windows.Forms.ToolStripButton();
            this.tsbOpen = new System.Windows.Forms.ToolStripButton();
            this.tsbSave = new System.Windows.Forms.ToolStripButton();
            this.tsbSaveAs = new System.Windows.Forms.ToolStripButton();
            this.tlsSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbImport = new System.Windows.Forms.ToolStripButton();
            this.tsbExport = new System.Windows.Forms.ToolStripButton();
            this.tlsSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbUndo = new System.Windows.Forms.ToolStripButton();
            this.tsbRedo = new System.Windows.Forms.ToolStripButton();
            this.tlsSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbValidate = new System.Windows.Forms.ToolStripButton();
            this.tsbPreview = new System.Windows.Forms.ToolStripButton();

            this.pnlResource = new System.Windows.Forms.Panel();
            this.lblResource = new System.Windows.Forms.Label();
            this.lblTargetGame = new System.Windows.Forms.Label();
            this.cboTargetGame = new System.Windows.Forms.ComboBox();

            this.spcMain = new System.Windows.Forms.SplitContainer();
            this.spcWorkspace = new System.Windows.Forms.SplitContainer();

            this.lblOverview = new System.Windows.Forms.Label();
            this.pnlOverview = new System.Windows.Forms.Panel();
            this.pnlModelPreview = new System.Windows.Forms.Panel();
            this.lblModelPreview = new System.Windows.Forms.Label();
            this.lblOverviewName = new System.Windows.Forms.Label();
            this.lblOverviewTag = new System.Windows.Forms.Label();
            this.lblOverviewAppearance = new System.Windows.Forms.Label();
            this.lblOverviewInventory = new System.Windows.Forms.Label();
            this.lblOverviewScripts = new System.Windows.Forms.Label();
            this.btnRefreshPreview = new System.Windows.Forms.Button();

            this.tabPlaceable = new System.Windows.Forms.TabControl();
            this.tpgGeneral = new System.Windows.Forms.TabPage();
            this.tpgAppearance = new System.Windows.Forms.TabPage();
            this.tpgInteraction = new System.Windows.Forms.TabPage();
            this.tpgInventory = new System.Windows.Forms.TabPage();
            this.tpgLocks = new System.Windows.Forms.TabPage();
            this.tpgTraps = new System.Windows.Forms.TabPage();
            this.tpgCombat = new System.Windows.Forms.TabPage();
            this.tpgScripts = new System.Windows.Forms.TabPage();
            this.tpgDescription = new System.Windows.Forms.TabPage();
            this.tpgAdvanced = new System.Windows.Forms.TabPage();
            this.tpgComments = new System.Windows.Forms.TabPage();

            this.grpIdentity = new System.Windows.Forms.GroupBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.btnLocalisedName = new System.Windows.Forms.Button();
            this.lblTag = new System.Windows.Forms.Label();
            this.txtTag = new System.Windows.Forms.TextBox();
            this.lblResRef = new System.Windows.Forms.Label();
            this.txtResRef = new System.Windows.Forms.TextBox();
            this.lblAppearance = new System.Windows.Forms.Label();
            this.cboAppearance = new System.Windows.Forms.ComboBox();
            this.btnBrowseAppearance = new System.Windows.Forms.Button();
            this.lblFaction = new System.Windows.Forms.Label();
            this.cboFaction = new System.Windows.Forms.ComboBox();
            this.lblPaletteID = new System.Windows.Forms.Label();
            this.nudPaletteID = new System.Windows.Forms.NumericUpDown();

            this.grpFlags = new System.Windows.Forms.GroupBox();
            this.chkStatic = new System.Windows.Forms.CheckBox();
            this.chkUseable = new System.Windows.Forms.CheckBox();
            this.chkPlot = new System.Windows.Forms.CheckBox();
            this.chkHasInventory = new System.Windows.Forms.CheckBox();
            this.chkPartyInteract = new System.Windows.Forms.CheckBox();
            this.chkInterruptable = new System.Windows.Forms.CheckBox();

            this.grpTemplateInformation = new System.Windows.Forms.GroupBox();
            this.rtbTemplateInformation = new System.Windows.Forms.RichTextBox();

            this.grpAppearanceConfiguration = new System.Windows.Forms.GroupBox();
            this.lblAppearanceID = new System.Windows.Forms.Label();
            this.txtAppearanceID = new System.Windows.Forms.TextBox();
            this.lblAnimationState = new System.Windows.Forms.Label();
            this.cboAnimationState = new System.Windows.Forms.ComboBox();
            this.lblModelResource = new System.Windows.Forms.Label();
            this.txtModelResource = new System.Windows.Forms.TextBox();
            this.btnOpenModel = new System.Windows.Forms.Button();
            this.lblSoundAppearance = new System.Windows.Forms.Label();
            this.cboSoundAppearance = new System.Windows.Forms.ComboBox();
            this.btnResolveAppearance = new System.Windows.Forms.Button();

            this.grpAppearanceDetails = new System.Windows.Forms.GroupBox();
            this.prgAppearance = new System.Windows.Forms.PropertyGrid();

            this.grpPreviewOptions = new System.Windows.Forms.GroupBox();
            this.chkPreviewGrid = new System.Windows.Forms.CheckBox();
            this.chkPreviewAxes = new System.Windows.Forms.CheckBox();
            this.chkPreviewWireframe = new System.Windows.Forms.CheckBox();
            this.chkPreviewTextures = new System.Windows.Forms.CheckBox();
            this.chkPreviewBounds = new System.Windows.Forms.CheckBox();
            this.btnResetCamera = new System.Windows.Forms.Button();

            this.grpConversation = new System.Windows.Forms.GroupBox();
            this.lblConversation = new System.Windows.Forms.Label();
            this.txtConversation = new System.Windows.Forms.TextBox();
            this.btnBrowseConversation = new System.Windows.Forms.Button();
            this.btnOpenConversation = new System.Windows.Forms.Button();
            this.lblConversationInformation = new System.Windows.Forms.Label();

            this.grpInteraction = new System.Windows.Forms.GroupBox();
            this.prgInteraction = new System.Windows.Forms.PropertyGrid();

            this.tlsInventory = new System.Windows.Forms.ToolStrip();
            this.tsbAddItem = new System.Windows.Forms.ToolStripButton();
            this.tsbRemoveItem = new System.Windows.Forms.ToolStripButton();
            this.tsbDuplicateItem = new System.Windows.Forms.ToolStripButton();
            this.tsbOpenItem = new System.Windows.Forms.ToolStripButton();
            this.tsbMoveItemUp = new System.Windows.Forms.ToolStripButton();
            this.tsbMoveItemDown = new System.Windows.Forms.ToolStripButton();
            this.tsbClearInventory = new System.Windows.Forms.ToolStripButton();
            this.tsbValidateInventory = new System.Windows.Forms.ToolStripButton();

            this.spcInventory = new System.Windows.Forms.SplitContainer();
            this.lvwInventory = new System.Windows.Forms.ListView();
            this.colInventoryIndex = new System.Windows.Forms.ColumnHeader();
            this.colInventoryResRef = new System.Windows.Forms.ColumnHeader();
            this.colInventoryName = new System.Windows.Forms.ColumnHeader();
            this.colInventoryDroppable = new System.Windows.Forms.ColumnHeader();
            this.colInventoryStatus = new System.Windows.Forms.ColumnHeader();

            this.pnlInventoryEditor = new System.Windows.Forms.Panel();
            this.lblInventoryEditor = new System.Windows.Forms.Label();
            this.lblItemResRef = new System.Windows.Forms.Label();
            this.txtItemResRef = new System.Windows.Forms.TextBox();
            this.btnBrowseItem = new System.Windows.Forms.Button();
            this.lblItemName = new System.Windows.Forms.Label();
            this.txtItemName = new System.Windows.Forms.TextBox();
            this.chkItemDroppable = new System.Windows.Forms.CheckBox();
            this.btnApplyInventoryItem = new System.Windows.Forms.Button();
            this.btnRevertInventoryItem = new System.Windows.Forms.Button();
            this.prgInventoryItem = new System.Windows.Forms.PropertyGrid();

            this.grpLockConfiguration = new System.Windows.Forms.GroupBox();
            this.chkLockable = new System.Windows.Forms.CheckBox();
            this.chkLocked = new System.Windows.Forms.CheckBox();
            this.chkKeyRequired = new System.Windows.Forms.CheckBox();
            this.chkAutoRemoveKey = new System.Windows.Forms.CheckBox();
            this.lblKeyName = new System.Windows.Forms.Label();
            this.txtKeyName = new System.Windows.Forms.TextBox();
            this.btnBrowseKey = new System.Windows.Forms.Button();
            this.lblOpenLockDC = new System.Windows.Forms.Label();
            this.nudOpenLockDC = new System.Windows.Forms.NumericUpDown();
            this.lblCloseLockDC = new System.Windows.Forms.Label();
            this.nudCloseLockDC = new System.Windows.Forms.NumericUpDown();

            this.grpLockInformation = new System.Windows.Forms.GroupBox();
            this.rtbLockInformation = new System.Windows.Forms.RichTextBox();

            this.grpTrapConfiguration = new System.Windows.Forms.GroupBox();
            this.chkTrapFlag = new System.Windows.Forms.CheckBox();
            this.chkTrapDetectable = new System.Windows.Forms.CheckBox();
            this.chkTrapDisarmable = new System.Windows.Forms.CheckBox();
            this.chkTrapOneShot = new System.Windows.Forms.CheckBox();
            this.lblTrapType = new System.Windows.Forms.Label();
            this.cboTrapType = new System.Windows.Forms.ComboBox();
            this.lblTrapDetectDC = new System.Windows.Forms.Label();
            this.nudTrapDetectDC = new System.Windows.Forms.NumericUpDown();
            this.lblTrapDisarmDC = new System.Windows.Forms.Label();
            this.nudTrapDisarmDC = new System.Windows.Forms.NumericUpDown();

            this.grpTrapInformation = new System.Windows.Forms.GroupBox();
            this.rtbTrapInformation = new System.Windows.Forms.RichTextBox();

            this.grpHitPoints = new System.Windows.Forms.GroupBox();
            this.lblHitPoints = new System.Windows.Forms.Label();
            this.nudHitPoints = new System.Windows.Forms.NumericUpDown();
            this.lblCurrentHitPoints = new System.Windows.Forms.Label();
            this.nudCurrentHitPoints = new System.Windows.Forms.NumericUpDown();
            this.lblHardness = new System.Windows.Forms.Label();
            this.nudHardness = new System.Windows.Forms.NumericUpDown();
            this.lblFortitude = new System.Windows.Forms.Label();
            this.nudFortitude = new System.Windows.Forms.NumericUpDown();
            this.lblReflex = new System.Windows.Forms.Label();
            this.nudReflex = new System.Windows.Forms.NumericUpDown();
            this.lblWill = new System.Windows.Forms.Label();
            this.nudWill = new System.Windows.Forms.NumericUpDown();

            this.grpCombatInformation = new System.Windows.Forms.GroupBox();
            this.prgCombat = new System.Windows.Forms.PropertyGrid();

            this.tlsScripts = new System.Windows.Forms.ToolStrip();
            this.tsbAssignScript = new System.Windows.Forms.ToolStripButton();
            this.tsbCreateScript = new System.Windows.Forms.ToolStripButton();
            this.tsbEditScript = new System.Windows.Forms.ToolStripButton();
            this.tsbClearScript = new System.Windows.Forms.ToolStripButton();
            this.tsbValidateScripts = new System.Windows.Forms.ToolStripButton();

            this.dgvScripts = new System.Windows.Forms.DataGridView();
            this.colScriptEvent = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colScriptField = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colScriptResRef = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colScriptStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();

            this.pnlScriptInformation = new System.Windows.Forms.Panel();
            this.lblScriptInformation = new System.Windows.Forms.Label();
            this.rtbScriptInformation = new System.Windows.Forms.RichTextBox();

            this.pnlDescription = new System.Windows.Forms.Panel();
            this.lblDescriptionStringRef = new System.Windows.Forms.Label();
            this.txtDescriptionStringRef = new System.Windows.Forms.TextBox();
            this.btnResolveDescription = new System.Windows.Forms.Button();
            this.btnLocalisedDescription = new System.Windows.Forms.Button();
            this.rtbDescription = new System.Windows.Forms.RichTextBox();

            this.prgAdvanced = new System.Windows.Forms.PropertyGrid();
            this.rtbComments = new System.Windows.Forms.RichTextBox();

            this.tabDiagnostics = new System.Windows.Forms.TabControl();
            this.tpgValidation = new System.Windows.Forms.TabPage();
            this.tpgDependencies = new System.Windows.Forms.TabPage();
            this.tpgHistory = new System.Windows.Forms.TabPage();
            this.tpgOutput = new System.Windows.Forms.TabPage();

            this.lvwValidation = new System.Windows.Forms.ListView();
            this.colValidationSeverity = new System.Windows.Forms.ColumnHeader();
            this.colValidationCode = new System.Windows.Forms.ColumnHeader();
            this.colValidationField = new System.Windows.Forms.ColumnHeader();
            this.colValidationDescription = new System.Windows.Forms.ColumnHeader();

            this.lvwDependencies = new System.Windows.Forms.ListView();
            this.colDependencyResource = new System.Windows.Forms.ColumnHeader();
            this.colDependencyType = new System.Windows.Forms.ColumnHeader();
            this.colDependencySource = new System.Windows.Forms.ColumnHeader();
            this.colDependencyStatus = new System.Windows.Forms.ColumnHeader();

            this.lvwHistory = new System.Windows.Forms.ListView();
            this.colHistoryTime = new System.Windows.Forms.ColumnHeader();
            this.colHistoryField = new System.Windows.Forms.ColumnHeader();
            this.colHistoryOriginal = new System.Windows.Forms.ColumnHeader();
            this.colHistoryCurrent = new System.Windows.Forms.ColumnHeader();

            this.rtbOutput = new System.Windows.Forms.RichTextBox();

            this.cmsInventory = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuInventoryAdd = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuInventoryEdit = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuInventoryOpen = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuInventoryDuplicate = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuInventoryRemove = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuInventorySeparator = new System.Windows.Forms.ToolStripSeparator();
            this.mnuInventoryMoveUp = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuInventoryMoveDown = new System.Windows.Forms.ToolStripMenuItem();

            this.cmsScripts = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuScriptAssign = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuScriptCreate = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuScriptEdit = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuScriptClear = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuScriptCopy = new System.Windows.Forms.ToolStripMenuItem();

            this.cmsDependencies = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuDependencyOpen = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDependencyCopy = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDependencyRefresh = new System.Windows.Forms.ToolStripMenuItem();

            this.stsEditor = new System.Windows.Forms.StatusStrip();
            this.stlStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlInventory = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlScripts = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlErrors = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlModified = new System.Windows.Forms.ToolStripStatusLabel();
            this.stpProgress = new System.Windows.Forms.ToolStripProgressBar();

            this.ofdPlaceable = new System.Windows.Forms.OpenFileDialog();
            this.sfdPlaceable = new System.Windows.Forms.SaveFileDialog();
            this.ofdItem = new System.Windows.Forms.OpenFileDialog();
            this.ofdConversation = new System.Windows.Forms.OpenFileDialog();
            this.ofdScript = new System.Windows.Forms.OpenFileDialog();
            this.sfdExport = new System.Windows.Forms.SaveFileDialog();

            this.ttpEditor = new System.Windows.Forms.ToolTip(this.components);
            this.erpEditor = new System.Windows.Forms.ErrorProvider(this.components);

            this.pnlHeader.SuspendLayout();
            this.tlsEditor.SuspendLayout();
            this.pnlResource.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.spcMain)).BeginInit();
            this.spcMain.Panel1.SuspendLayout();
            this.spcMain.Panel2.SuspendLayout();
            this.spcMain.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.spcWorkspace)).BeginInit();
            this.spcWorkspace.Panel1.SuspendLayout();
            this.spcWorkspace.Panel2.SuspendLayout();
            this.spcWorkspace.SuspendLayout();

            this.pnlOverview.SuspendLayout();
            this.pnlModelPreview.SuspendLayout();

            this.tabPlaceable.SuspendLayout();
            this.tpgGeneral.SuspendLayout();
            this.tpgAppearance.SuspendLayout();
            this.tpgInteraction.SuspendLayout();
            this.tpgInventory.SuspendLayout();
            this.tpgLocks.SuspendLayout();
            this.tpgTraps.SuspendLayout();
            this.tpgCombat.SuspendLayout();
            this.tpgScripts.SuspendLayout();
            this.tpgDescription.SuspendLayout();
            this.tpgAdvanced.SuspendLayout();
            this.tpgComments.SuspendLayout();

            this.grpIdentity.SuspendLayout();
            this.grpFlags.SuspendLayout();
            this.grpTemplateInformation.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.nudPaletteID)).BeginInit();

            this.grpAppearanceConfiguration.SuspendLayout();
            this.grpAppearanceDetails.SuspendLayout();
            this.grpPreviewOptions.SuspendLayout();

            this.grpConversation.SuspendLayout();
            this.grpInteraction.SuspendLayout();

            this.tlsInventory.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.spcInventory)).BeginInit();
            this.spcInventory.Panel1.SuspendLayout();
            this.spcInventory.Panel2.SuspendLayout();
            this.spcInventory.SuspendLayout();

            this.pnlInventoryEditor.SuspendLayout();

            this.grpLockConfiguration.SuspendLayout();
            this.grpLockInformation.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.nudOpenLockDC)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCloseLockDC)).BeginInit();

            this.grpTrapConfiguration.SuspendLayout();
            this.grpTrapInformation.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.nudTrapDetectDC)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTrapDisarmDC)).BeginInit();

            this.grpHitPoints.SuspendLayout();
            this.grpCombatInformation.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.nudHitPoints)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCurrentHitPoints)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudHardness)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFortitude)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudReflex)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudWill)).BeginInit();

            this.tlsScripts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvScripts)).BeginInit();
            this.pnlScriptInformation.SuspendLayout();

            this.pnlDescription.SuspendLayout();

            this.tabDiagnostics.SuspendLayout();
            this.tpgValidation.SuspendLayout();
            this.tpgDependencies.SuspendLayout();
            this.tpgHistory.SuspendLayout();
            this.tpgOutput.SuspendLayout();

            this.cmsInventory.SuspendLayout();
            this.cmsScripts.SuspendLayout();
            this.cmsDependencies.SuspendLayout();
            this.stsEditor.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.erpEditor)).BeginInit();

            this.SuspendLayout();

            //
            // pnlHeader
            //
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1280, 65);

            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font(
                "Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor =
                System.Drawing.Color.FromArgb(35, 52, 75);
            this.lblTitle.Location = new System.Drawing.Point(12, 6);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Placeable Editor";

            //
            // lblSubtitle
            //
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.ForeColor =
                System.Drawing.SystemColors.GrayText;
            this.lblSubtitle.Location = new System.Drawing.Point(15, 40);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Text =
                "Create and configure interactive objects, containers " +
                "and environmental placeables.";

            //
            // tlsEditor
            //
            this.tlsEditor.GripStyle =
                System.Windows.Forms.ToolStripGripStyle.Hidden;

            this.tlsEditor.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[]
                {
                    this.tsbNew,
                    this.tsbOpen,
                    this.tsbSave,
                    this.tsbSaveAs,
                    this.tlsSeparator1,
                    this.tsbImport,
                    this.tsbExport,
                    this.tlsSeparator2,
                    this.tsbUndo,
                    this.tsbRedo,
                    this.tlsSeparator3,
                    this.tsbValidate,
                    this.tsbPreview
                });

            this.tlsEditor.Location = new System.Drawing.Point(0, 65);
            this.tlsEditor.Name = "tlsEditor";
            this.tlsEditor.Size = new System.Drawing.Size(1280, 27);

            this.tsbNew.Name = "tsbNew";
            this.tsbNew.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbNew.Text = "New";

            this.tsbOpen.Name = "tsbOpen";
            this.tsbOpen.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbOpen.Text = "Open";

            this.tsbSave.Name = "tsbSave";
            this.tsbSave.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbSave.Text = "Save";

            this.tsbSaveAs.Name = "tsbSaveAs";
            this.tsbSaveAs.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbSaveAs.Text = "Save As";

            this.tlsSeparator1.Name = "tlsSeparator1";

            this.tsbImport.Name = "tsbImport";
            this.tsbImport.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbImport.Text = "Import";

            this.tsbExport.Name = "tsbExport";
            this.tsbExport.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbExport.Text = "Export";

            this.tlsSeparator2.Name = "tlsSeparator2";

            this.tsbUndo.Name = "tsbUndo";
            this.tsbUndo.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbUndo.Text = "Undo";

            this.tsbRedo.Name = "tsbRedo";
            this.tsbRedo.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRedo.Text = "Redo";

            this.tlsSeparator3.Name = "tlsSeparator3";

            this.tsbValidate.Name = "tsbValidate";
            this.tsbValidate.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbValidate.Text = "Validate";

            this.tsbPreview.Name = "tsbPreview";
            this.tsbPreview.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbPreview.Text = "Preview";

            //
            // pnlResource
            //
            this.pnlResource.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;

            this.pnlResource.BackColor = System.Drawing.Color.White;
            this.pnlResource.BorderStyle =
                System.Windows.Forms.BorderStyle.FixedSingle;

            this.pnlResource.Controls.Add(this.lblResource);
            this.pnlResource.Controls.Add(this.lblTargetGame);
            this.pnlResource.Controls.Add(this.cboTargetGame);

            this.pnlResource.Location = new System.Drawing.Point(8, 100);
            this.pnlResource.Name = "pnlResource";
            this.pnlResource.Size = new System.Drawing.Size(1264, 40);

            this.lblResource.AutoEllipsis = true;
            this.lblResource.Location = new System.Drawing.Point(10, 11);
            this.lblResource.Name = "lblResource";
            this.lblResource.Size = new System.Drawing.Size(420, 18);
            this.lblResource.Text = "Resource: No placeable loaded";

            this.lblTargetGame.AutoSize = true;
            this.lblTargetGame.Location = new System.Drawing.Point(450, 12);
            this.lblTargetGame.Name = "lblTargetGame";
            this.lblTargetGame.Text = "Target Game:";

            this.cboTargetGame.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.cboTargetGame.Items.AddRange(
                new object[]
                {
                    "Automatic / Unspecified",
                    "Knights of the Old Republic",
                    "Knights of the Old Republic II"
                });

            this.cboTargetGame.Location = new System.Drawing.Point(535, 8);
            this.cboTargetGame.Name = "cboTargetGame";
            this.cboTargetGame.Size = new System.Drawing.Size(260, 21);

            //
            // spcMain
            //
            this.spcMain.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;

            this.spcMain.Location = new System.Drawing.Point(8, 148);
            this.spcMain.Name = "spcMain";
            this.spcMain.Orientation =
                System.Windows.Forms.Orientation.Horizontal;
            this.spcMain.Size = new System.Drawing.Size(1264, 542);
            this.spcMain.SplitterWidth = 6;
            this.spcMain.SplitterDistance = 390;
            this.spcMain.Panel1MinSize = 220;
            this.spcMain.Panel2MinSize = 90;
            this.spcMain.IsSplitterFixed = false;

            this.spcMain.Panel1.Controls.Add(this.spcWorkspace);
            this.spcMain.Panel2.Controls.Add(this.tabDiagnostics);

            //
            // spcWorkspace
            //
            this.spcWorkspace.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spcWorkspace.Name = "spcWorkspace";
            this.spcWorkspace.Size = new System.Drawing.Size(1264, 390);
            this.spcWorkspace.SplitterWidth = 6;
            this.spcWorkspace.SplitterDistance = 240;
            this.spcWorkspace.Panel1MinSize = 170;
            this.spcWorkspace.Panel2MinSize = 540;
            this.spcWorkspace.IsSplitterFixed = false;

            this.spcWorkspace.Panel1.Controls.Add(this.pnlOverview);
            this.spcWorkspace.Panel1.Controls.Add(this.lblOverview);
            this.spcWorkspace.Panel2.Controls.Add(this.tabPlaceable);

            //
            // lblOverview
            //
            this.lblOverview.BackColor =
                System.Drawing.SystemColors.ControlLight;

            this.lblOverview.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblOverview.Font = new System.Drawing.Font(
                "Microsoft Sans Serif", 8.25F,
                System.Drawing.FontStyle.Bold);

            this.lblOverview.Name = "lblOverview";
            this.lblOverview.Height = 24;
            this.lblOverview.Padding =
                new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.lblOverview.Text = "Placeable Overview";
            this.lblOverview.TextAlign =
                System.Drawing.ContentAlignment.MiddleLeft;

            //
            // pnlOverview
            //
            this.pnlOverview.AutoScroll = true;
            this.pnlOverview.AutoScrollMinSize =
                new System.Drawing.Size(220, 350);

            this.pnlOverview.Controls.Add(this.pnlModelPreview);
            this.pnlOverview.Controls.Add(this.lblOverviewName);
            this.pnlOverview.Controls.Add(this.lblOverviewTag);
            this.pnlOverview.Controls.Add(this.lblOverviewAppearance);
            this.pnlOverview.Controls.Add(this.lblOverviewInventory);
            this.pnlOverview.Controls.Add(this.lblOverviewScripts);
            this.pnlOverview.Controls.Add(this.btnRefreshPreview);

            this.pnlOverview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlOverview.Name = "pnlOverview";

            //
            // pnlModelPreview
            //
            this.pnlModelPreview.BackColor =
                System.Drawing.Color.FromArgb(30, 32, 35);
            this.pnlModelPreview.BorderStyle =
                System.Windows.Forms.BorderStyle.FixedSingle;

            this.pnlModelPreview.Controls.Add(this.lblModelPreview);
            this.pnlModelPreview.Location = new System.Drawing.Point(8, 8);
            this.pnlModelPreview.Name = "pnlModelPreview";
            this.pnlModelPreview.Size = new System.Drawing.Size(208, 180);

            this.lblModelPreview.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.lblModelPreview.ForeColor = System.Drawing.Color.Silver;
            this.lblModelPreview.Name = "lblModelPreview";
            this.lblModelPreview.Text =
                "3D Placeable Preview\r\n\r\nNo model loaded";
            this.lblModelPreview.TextAlign =
                System.Drawing.ContentAlignment.MiddleCenter;

            //
            // Overview labels
            //
            this.lblOverviewName.AutoEllipsis = true;
            this.lblOverviewName.Location =
                new System.Drawing.Point(8, 198);
            this.lblOverviewName.Name = "lblOverviewName";
            this.lblOverviewName.Size = new System.Drawing.Size(208, 20);
            this.lblOverviewName.Text = "Name: --";

            this.lblOverviewTag.AutoEllipsis = true;
            this.lblOverviewTag.Location =
                new System.Drawing.Point(8, 220);
            this.lblOverviewTag.Name = "lblOverviewTag";
            this.lblOverviewTag.Size = new System.Drawing.Size(208, 20);
            this.lblOverviewTag.Text = "Tag: --";

            this.lblOverviewAppearance.AutoEllipsis = true;
            this.lblOverviewAppearance.Location =
                new System.Drawing.Point(8, 242);
            this.lblOverviewAppearance.Name = "lblOverviewAppearance";
            this.lblOverviewAppearance.Size =
                new System.Drawing.Size(208, 20);
            this.lblOverviewAppearance.Text = "Appearance: --";

            this.lblOverviewInventory.Location =
                new System.Drawing.Point(8, 264);
            this.lblOverviewInventory.Name = "lblOverviewInventory";
            this.lblOverviewInventory.Size =
                new System.Drawing.Size(208, 20);
            this.lblOverviewInventory.Text = "Inventory Items: 0";

            this.lblOverviewScripts.Location =
                new System.Drawing.Point(8, 286);
            this.lblOverviewScripts.Name = "lblOverviewScripts";
            this.lblOverviewScripts.Size =
                new System.Drawing.Size(208, 20);
            this.lblOverviewScripts.Text = "Scripts Assigned: 0";

            this.btnRefreshPreview.Location =
                new System.Drawing.Point(8, 314);
            this.btnRefreshPreview.Name = "btnRefreshPreview";
            this.btnRefreshPreview.Size =
                new System.Drawing.Size(208, 28);
            this.btnRefreshPreview.Text = "Refresh Placeable Preview";
            this.btnRefreshPreview.UseVisualStyleBackColor = true;

            //
            // tabPlaceable
            //
            this.tabPlaceable.Controls.Add(this.tpgGeneral);
            this.tabPlaceable.Controls.Add(this.tpgAppearance);
            this.tabPlaceable.Controls.Add(this.tpgInteraction);
            this.tabPlaceable.Controls.Add(this.tpgInventory);
            this.tabPlaceable.Controls.Add(this.tpgLocks);
            this.tabPlaceable.Controls.Add(this.tpgTraps);
            this.tabPlaceable.Controls.Add(this.tpgCombat);
            this.tabPlaceable.Controls.Add(this.tpgScripts);
            this.tabPlaceable.Controls.Add(this.tpgDescription);
            this.tabPlaceable.Controls.Add(this.tpgAdvanced);
            this.tabPlaceable.Controls.Add(this.tpgComments);

            this.tabPlaceable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabPlaceable.Multiline = true;
            this.tabPlaceable.Name = "tabPlaceable";
            this.tabPlaceable.SelectedIndex = 0;

            //
            // tpgGeneral
            //
            this.tpgGeneral.AutoScroll = true;
            this.tpgGeneral.AutoScrollMinSize =
                new System.Drawing.Size(760, 340);

            this.tpgGeneral.Controls.Add(this.grpIdentity);
            this.tpgGeneral.Controls.Add(this.grpFlags);
            this.tpgGeneral.Controls.Add(this.grpTemplateInformation);
            this.tpgGeneral.Name = "tpgGeneral";
            this.tpgGeneral.Text = "General";
            this.tpgGeneral.UseVisualStyleBackColor = true;

            //
            // grpIdentity
            //
            this.grpIdentity.Controls.Add(this.lblName);
            this.grpIdentity.Controls.Add(this.txtName);
            this.grpIdentity.Controls.Add(this.btnLocalisedName);
            this.grpIdentity.Controls.Add(this.lblTag);
            this.grpIdentity.Controls.Add(this.txtTag);
            this.grpIdentity.Controls.Add(this.lblResRef);
            this.grpIdentity.Controls.Add(this.txtResRef);
            this.grpIdentity.Controls.Add(this.lblAppearance);
            this.grpIdentity.Controls.Add(this.cboAppearance);
            this.grpIdentity.Controls.Add(this.btnBrowseAppearance);
            this.grpIdentity.Controls.Add(this.lblFaction);
            this.grpIdentity.Controls.Add(this.cboFaction);
            this.grpIdentity.Controls.Add(this.lblPaletteID);
            this.grpIdentity.Controls.Add(this.nudPaletteID);

            this.grpIdentity.Location = new System.Drawing.Point(8, 8);
            this.grpIdentity.Name = "grpIdentity";
            this.grpIdentity.Size = new System.Drawing.Size(450, 216);
            this.grpIdentity.Text = "Placeable Identity";

            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(12, 25);
            this.lblName.Name = "lblName";
            this.lblName.Text = "Name:";

            this.txtName.Location = new System.Drawing.Point(140, 22);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(254, 20);

            this.btnLocalisedName.Location =
                new System.Drawing.Point(400, 20);
            this.btnLocalisedName.Name = "btnLocalisedName";
            this.btnLocalisedName.Size = new System.Drawing.Size(36, 24);
            this.btnLocalisedName.Text = "...";
            this.btnLocalisedName.UseVisualStyleBackColor = true;

            this.lblTag.AutoSize = true;
            this.lblTag.Location = new System.Drawing.Point(12, 55);
            this.lblTag.Name = "lblTag";
            this.lblTag.Text = "Tag:";

            this.txtTag.Location = new System.Drawing.Point(140, 52);
            this.txtTag.Name = "txtTag";
            this.txtTag.Size = new System.Drawing.Size(296, 20);

            this.lblResRef.AutoSize = true;
            this.lblResRef.Location = new System.Drawing.Point(12, 85);
            this.lblResRef.Name = "lblResRef";
            this.lblResRef.Text = "Template ResRef:";

            this.txtResRef.Location = new System.Drawing.Point(140, 82);
            this.txtResRef.MaxLength = 16;
            this.txtResRef.Name = "txtResRef";
            this.txtResRef.Size = new System.Drawing.Size(296, 20);

            this.lblAppearance.AutoSize = true;
            this.lblAppearance.Location = new System.Drawing.Point(12, 115);
            this.lblAppearance.Name = "lblAppearance";
            this.lblAppearance.Text = "Appearance:";

            this.cboAppearance.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAppearance.Location =
                new System.Drawing.Point(140, 112);
            this.cboAppearance.Name = "cboAppearance";
            this.cboAppearance.Size = new System.Drawing.Size(254, 21);

            this.btnBrowseAppearance.Location =
                new System.Drawing.Point(400, 110);
            this.btnBrowseAppearance.Name = "btnBrowseAppearance";
            this.btnBrowseAppearance.Size =
                new System.Drawing.Size(36, 24);
            this.btnBrowseAppearance.Text = "...";
            this.btnBrowseAppearance.UseVisualStyleBackColor = true;

            this.lblFaction.AutoSize = true;
            this.lblFaction.Location = new System.Drawing.Point(12, 145);
            this.lblFaction.Name = "lblFaction";
            this.lblFaction.Text = "Faction:";

            this.cboFaction.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFaction.Location = new System.Drawing.Point(140, 142);
            this.cboFaction.Name = "cboFaction";
            this.cboFaction.Size = new System.Drawing.Size(296, 21);

            this.lblPaletteID.AutoSize = true;
            this.lblPaletteID.Location = new System.Drawing.Point(12, 175);
            this.lblPaletteID.Name = "lblPaletteID";
            this.lblPaletteID.Text = "Palette ID:";

            this.nudPaletteID.Location =
                new System.Drawing.Point(140, 172);
            this.nudPaletteID.Maximum = 255M;
            this.nudPaletteID.Name = "nudPaletteID";
            this.nudPaletteID.Size = new System.Drawing.Size(150, 20);

            //
            // grpFlags
            //
            this.grpFlags.Controls.Add(this.chkStatic);
            this.grpFlags.Controls.Add(this.chkUseable);
            this.grpFlags.Controls.Add(this.chkPlot);
            this.grpFlags.Controls.Add(this.chkHasInventory);
            this.grpFlags.Controls.Add(this.chkPartyInteract);
            this.grpFlags.Controls.Add(this.chkInterruptable);

            this.grpFlags.Location = new System.Drawing.Point(466, 8);
            this.grpFlags.Name = "grpFlags";
            this.grpFlags.Size = new System.Drawing.Size(286, 216);
            this.grpFlags.Text = "Placeable Flags";

            this.chkStatic.AutoSize = true;
            this.chkStatic.Location = new System.Drawing.Point(12, 24);
            this.chkStatic.Name = "chkStatic";
            this.chkStatic.Text = "Static Object";
            this.chkStatic.UseVisualStyleBackColor = true;

            this.chkUseable.AutoSize = true;
            this.chkUseable.Location = new System.Drawing.Point(12, 54);
            this.chkUseable.Name = "chkUseable";
            this.chkUseable.Text = "Useable";
            this.chkUseable.UseVisualStyleBackColor = true;

            this.chkPlot.AutoSize = true;
            this.chkPlot.Location = new System.Drawing.Point(12, 84);
            this.chkPlot.Name = "chkPlot";
            this.chkPlot.Text = "Plot Object";
            this.chkPlot.UseVisualStyleBackColor = true;

            this.chkHasInventory.AutoSize = true;
            this.chkHasInventory.Location =
                new System.Drawing.Point(12, 114);
            this.chkHasInventory.Name = "chkHasInventory";
            this.chkHasInventory.Text = "Has Inventory";
            this.chkHasInventory.UseVisualStyleBackColor = true;

            this.chkPartyInteract.AutoSize = true;
            this.chkPartyInteract.Location =
                new System.Drawing.Point(12, 144);
            this.chkPartyInteract.Name = "chkPartyInteract";
            this.chkPartyInteract.Text = "Party Interact";
            this.chkPartyInteract.UseVisualStyleBackColor = true;

            this.chkInterruptable.AutoSize = true;
            this.chkInterruptable.Location =
                new System.Drawing.Point(12, 174);
            this.chkInterruptable.Name = "chkInterruptable";
            this.chkInterruptable.Text = "Interruptable";
            this.chkInterruptable.UseVisualStyleBackColor = true;

            //
            // grpTemplateInformation
            //
            this.grpTemplateInformation.Controls.Add(
                this.rtbTemplateInformation);

            this.grpTemplateInformation.Location =
                new System.Drawing.Point(8, 232);
            this.grpTemplateInformation.Name = "grpTemplateInformation";
            this.grpTemplateInformation.Size =
                new System.Drawing.Size(744, 100);
            this.grpTemplateInformation.Text = "Template Information";

            this.rtbTemplateInformation.BackColor =
                System.Drawing.Color.White;
            this.rtbTemplateInformation.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.rtbTemplateInformation.Name = "rtbTemplateInformation";
            this.rtbTemplateInformation.ReadOnly = true;
            this.rtbTemplateInformation.DetectUrls = false;
            this.rtbTemplateInformation.Text =
                "Select a placeable appearance to display the associated " +
                "model, resource dependencies and object information.";

            //
            // tpgAppearance
            //
            this.tpgAppearance.AutoScroll = true;
            this.tpgAppearance.AutoScrollMinSize =
                new System.Drawing.Size(760, 350);

            this.tpgAppearance.Controls.Add(
                this.grpAppearanceConfiguration);
            this.tpgAppearance.Controls.Add(this.grpAppearanceDetails);
            this.tpgAppearance.Controls.Add(this.grpPreviewOptions);
            this.tpgAppearance.Name = "tpgAppearance";
            this.tpgAppearance.Text = "Appearance";
            this.tpgAppearance.UseVisualStyleBackColor = true;

            //
            // grpAppearanceConfiguration
            //
            this.grpAppearanceConfiguration.Controls.Add(
                this.lblAppearanceID);
            this.grpAppearanceConfiguration.Controls.Add(
                this.txtAppearanceID);
            this.grpAppearanceConfiguration.Controls.Add(
                this.lblAnimationState);
            this.grpAppearanceConfiguration.Controls.Add(
                this.cboAnimationState);
            this.grpAppearanceConfiguration.Controls.Add(
                this.lblModelResource);
            this.grpAppearanceConfiguration.Controls.Add(
                this.txtModelResource);
            this.grpAppearanceConfiguration.Controls.Add(
                this.btnOpenModel);
            this.grpAppearanceConfiguration.Controls.Add(
                this.lblSoundAppearance);
            this.grpAppearanceConfiguration.Controls.Add(
                this.cboSoundAppearance);
            this.grpAppearanceConfiguration.Controls.Add(
                this.btnResolveAppearance);

            this.grpAppearanceConfiguration.Location =
                new System.Drawing.Point(8, 8);
            this.grpAppearanceConfiguration.Name =
                "grpAppearanceConfiguration";
            this.grpAppearanceConfiguration.Size =
                new System.Drawing.Size(450, 190);
            this.grpAppearanceConfiguration.Text =
                "Appearance Configuration";

            this.lblAppearanceID.AutoSize = true;
            this.lblAppearanceID.Location =
                new System.Drawing.Point(12, 27);
            this.lblAppearanceID.Name = "lblAppearanceID";
            this.lblAppearanceID.Text = "Appearance ID:";

            this.txtAppearanceID.Location =
                new System.Drawing.Point(140, 24);
            this.txtAppearanceID.Name = "txtAppearanceID";
            this.txtAppearanceID.ReadOnly = true;
            this.txtAppearanceID.Size = new System.Drawing.Size(296, 20);

            this.lblAnimationState.AutoSize = true;
            this.lblAnimationState.Location =
                new System.Drawing.Point(12, 57);
            this.lblAnimationState.Name = "lblAnimationState";
            this.lblAnimationState.Text = "Animation State:";

            this.cboAnimationState.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAnimationState.Location =
                new System.Drawing.Point(140, 54);
            this.cboAnimationState.Name = "cboAnimationState";
            this.cboAnimationState.Size = new System.Drawing.Size(296, 21);

            this.lblModelResource.AutoSize = true;
            this.lblModelResource.Location =
                new System.Drawing.Point(12, 87);
            this.lblModelResource.Name = "lblModelResource";
            this.lblModelResource.Text = "Model Resource:";

            this.txtModelResource.Location =
                new System.Drawing.Point(140, 84);
            this.txtModelResource.Name = "txtModelResource";
            this.txtModelResource.ReadOnly = true;
            this.txtModelResource.Size = new System.Drawing.Size(210, 20);

            this.btnOpenModel.Location =
                new System.Drawing.Point(356, 82);
            this.btnOpenModel.Name = "btnOpenModel";
            this.btnOpenModel.Size = new System.Drawing.Size(80, 24);
            this.btnOpenModel.Text = "Open";
            this.btnOpenModel.UseVisualStyleBackColor = true;

            this.lblSoundAppearance.AutoSize = true;
            this.lblSoundAppearance.Location =
                new System.Drawing.Point(12, 117);
            this.lblSoundAppearance.Name = "lblSoundAppearance";
            this.lblSoundAppearance.Text = "Sound Appearance:";

            this.cboSoundAppearance.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSoundAppearance.Location =
                new System.Drawing.Point(140, 114);
            this.cboSoundAppearance.Name = "cboSoundAppearance";
            this.cboSoundAppearance.Size =
                new System.Drawing.Size(296, 21);

            this.btnResolveAppearance.Location =
                new System.Drawing.Point(12, 150);
            this.btnResolveAppearance.Name = "btnResolveAppearance";
            this.btnResolveAppearance.Size =
                new System.Drawing.Size(424, 28);
            this.btnResolveAppearance.Text =
                "Resolve Appearance Resources";
            this.btnResolveAppearance.UseVisualStyleBackColor = true;

            //
            // grpAppearanceDetails
            //
            this.grpAppearanceDetails.Controls.Add(this.prgAppearance);
            this.grpAppearanceDetails.Location =
                new System.Drawing.Point(466, 8);
            this.grpAppearanceDetails.Name = "grpAppearanceDetails";
            this.grpAppearanceDetails.Size =
                new System.Drawing.Size(286, 334);
            this.grpAppearanceDetails.Text = "Resolved Appearance";

            this.prgAppearance.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.prgAppearance.Name = "prgAppearance";
            this.prgAppearance.HelpVisible = true;
            this.prgAppearance.ToolbarVisible = true;
            this.prgAppearance.PropertySort =
                System.Windows.Forms.PropertySort.Categorized;

            //
            // grpPreviewOptions
            //
            this.grpPreviewOptions.Controls.Add(this.chkPreviewGrid);
            this.grpPreviewOptions.Controls.Add(this.chkPreviewAxes);
            this.grpPreviewOptions.Controls.Add(this.chkPreviewWireframe);
            this.grpPreviewOptions.Controls.Add(this.chkPreviewTextures);
            this.grpPreviewOptions.Controls.Add(this.chkPreviewBounds);
            this.grpPreviewOptions.Controls.Add(this.btnResetCamera);

            this.grpPreviewOptions.Location =
                new System.Drawing.Point(8, 206);
            this.grpPreviewOptions.Name = "grpPreviewOptions";
            this.grpPreviewOptions.Size =
                new System.Drawing.Size(450, 136);
            this.grpPreviewOptions.Text = "Preview Options";

            this.chkPreviewGrid.AutoSize = true;
            this.chkPreviewGrid.Checked = true;
            this.chkPreviewGrid.CheckState =
                System.Windows.Forms.CheckState.Checked;
            this.chkPreviewGrid.Location =
                new System.Drawing.Point(12, 24);
            this.chkPreviewGrid.Name = "chkPreviewGrid";
            this.chkPreviewGrid.Text = "Show Grid";
            this.chkPreviewGrid.UseVisualStyleBackColor = true;

            this.chkPreviewAxes.AutoSize = true;
            this.chkPreviewAxes.Checked = true;
            this.chkPreviewAxes.CheckState =
                System.Windows.Forms.CheckState.Checked;
            this.chkPreviewAxes.Location =
                new System.Drawing.Point(12, 52);
            this.chkPreviewAxes.Name = "chkPreviewAxes";
            this.chkPreviewAxes.Text = "Show Axes";
            this.chkPreviewAxes.UseVisualStyleBackColor = true;

            this.chkPreviewWireframe.AutoSize = true;
            this.chkPreviewWireframe.Location =
                new System.Drawing.Point(12, 80);
            this.chkPreviewWireframe.Name = "chkPreviewWireframe";
            this.chkPreviewWireframe.Text = "Wireframe";
            this.chkPreviewWireframe.UseVisualStyleBackColor = true;

            this.chkPreviewTextures.AutoSize = true;
            this.chkPreviewTextures.Checked = true;
            this.chkPreviewTextures.CheckState =
                System.Windows.Forms.CheckState.Checked;
            this.chkPreviewTextures.Location =
                new System.Drawing.Point(220, 24);
            this.chkPreviewTextures.Name = "chkPreviewTextures";
            this.chkPreviewTextures.Text = "Show Textures";
            this.chkPreviewTextures.UseVisualStyleBackColor = true;

            this.chkPreviewBounds.AutoSize = true;
            this.chkPreviewBounds.Location =
                new System.Drawing.Point(220, 52);
            this.chkPreviewBounds.Name = "chkPreviewBounds";
            this.chkPreviewBounds.Text = "Show Bounding Box";
            this.chkPreviewBounds.UseVisualStyleBackColor = true;

            this.btnResetCamera.Location =
                new System.Drawing.Point(220, 82);
            this.btnResetCamera.Name = "btnResetCamera";
            this.btnResetCamera.Size =
                new System.Drawing.Size(216, 28);
            this.btnResetCamera.Text = "Reset Preview Camera";
            this.btnResetCamera.UseVisualStyleBackColor = true;

            //
            // tpgInteraction
            //
            this.tpgInteraction.AutoScroll = true;
            this.tpgInteraction.AutoScrollMinSize =
                new System.Drawing.Size(760, 350);
            this.tpgInteraction.Controls.Add(this.grpConversation);
            this.tpgInteraction.Controls.Add(this.grpInteraction);
            this.tpgInteraction.Name = "tpgInteraction";
            this.tpgInteraction.Text = "Interaction";
            this.tpgInteraction.UseVisualStyleBackColor = true;

            //
            // grpConversation
            //
            this.grpConversation.Controls.Add(this.lblConversation);
            this.grpConversation.Controls.Add(this.txtConversation);
            this.grpConversation.Controls.Add(this.btnBrowseConversation);
            this.grpConversation.Controls.Add(this.btnOpenConversation);
            this.grpConversation.Controls.Add(
                this.lblConversationInformation);

            this.grpConversation.Location =
                new System.Drawing.Point(8, 8);
            this.grpConversation.Name = "grpConversation";
            this.grpConversation.Size =
                new System.Drawing.Size(744, 100);
            this.grpConversation.Text = "Conversation Assignment";

            this.lblConversation.AutoSize = true;
            this.lblConversation.Location =
                new System.Drawing.Point(12, 27);
            this.lblConversation.Name = "lblConversation";
            this.lblConversation.Text = "Conversation:";

            this.txtConversation.Location =
                new System.Drawing.Point(140, 24);
            this.txtConversation.MaxLength = 16;
            this.txtConversation.Name = "txtConversation";
            this.txtConversation.Size = new System.Drawing.Size(350, 20);

            this.btnBrowseConversation.Location =
                new System.Drawing.Point(496, 22);
            this.btnBrowseConversation.Name = "btnBrowseConversation";
            this.btnBrowseConversation.Size =
                new System.Drawing.Size(90, 24);
            this.btnBrowseConversation.Text = "Browse...";
            this.btnBrowseConversation.UseVisualStyleBackColor = true;

            this.btnOpenConversation.Location =
                new System.Drawing.Point(592, 22);
            this.btnOpenConversation.Name = "btnOpenConversation";
            this.btnOpenConversation.Size =
                new System.Drawing.Size(138, 24);
            this.btnOpenConversation.Text = "Open Dialogue Editor";
            this.btnOpenConversation.UseVisualStyleBackColor = true;

            this.lblConversationInformation.Location =
                new System.Drawing.Point(12, 58);
            this.lblConversationInformation.Name =
                "lblConversationInformation";
            this.lblConversationInformation.Size =
                new System.Drawing.Size(718, 30);
            this.lblConversationInformation.Text =
                "Assign a dialogue resource for interactive terminals, " +
                "consoles and other conversational objects.";

            //
            // grpInteraction
            //
            this.grpInteraction.Controls.Add(this.prgInteraction);
            this.grpInteraction.Location =
                new System.Drawing.Point(8, 116);
            this.grpInteraction.Name = "grpInteraction";
            this.grpInteraction.Size =
                new System.Drawing.Size(744, 226);
            this.grpInteraction.Text = "Interaction Properties";

            this.prgInteraction.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.prgInteraction.Name = "prgInteraction";
            this.prgInteraction.HelpVisible = true;
            this.prgInteraction.ToolbarVisible = true;
            this.prgInteraction.PropertySort =
                System.Windows.Forms.PropertySort.Categorized;

            //
            // tpgInventory
            //
            this.tpgInventory.Controls.Add(this.spcInventory);
            this.tpgInventory.Controls.Add(this.tlsInventory);
            this.tpgInventory.Name = "tpgInventory";
            this.tpgInventory.Text = "Inventory";
            this.tpgInventory.UseVisualStyleBackColor = true;

            //
            // tlsInventory
            //
            this.tlsInventory.GripStyle =
                System.Windows.Forms.ToolStripGripStyle.Hidden;

            this.tlsInventory.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[]
                {
                    this.tsbAddItem,
                    this.tsbRemoveItem,
                    this.tsbDuplicateItem,
                    this.tsbOpenItem,
                    this.tsbMoveItemUp,
                    this.tsbMoveItemDown,
                    this.tsbClearInventory,
                    this.tsbValidateInventory
                });

            this.tlsInventory.Name = "tlsInventory";

            this.tsbAddItem.Name = "tsbAddItem";
            this.tsbAddItem.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbAddItem.Text = "Add Item";

            this.tsbRemoveItem.Name = "tsbRemoveItem";
            this.tsbRemoveItem.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRemoveItem.Text = "Remove";

            this.tsbDuplicateItem.Name = "tsbDuplicateItem";
            this.tsbDuplicateItem.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbDuplicateItem.Text = "Duplicate";

            this.tsbOpenItem.Name = "tsbOpenItem";
            this.tsbOpenItem.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbOpenItem.Text = "Open Item";

            this.tsbMoveItemUp.Name = "tsbMoveItemUp";
            this.tsbMoveItemUp.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbMoveItemUp.Text = "Move Up";

            this.tsbMoveItemDown.Name = "tsbMoveItemDown";
            this.tsbMoveItemDown.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbMoveItemDown.Text = "Move Down";

            this.tsbClearInventory.Name = "tsbClearInventory";
            this.tsbClearInventory.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbClearInventory.Text = "Clear All";

            this.tsbValidateInventory.Name = "tsbValidateInventory";
            this.tsbValidateInventory.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbValidateInventory.Text = "Validate Inventory";

            //
            // spcInventory
            //
            this.spcInventory.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.spcInventory.Name = "spcInventory";
            this.spcInventory.Size = new System.Drawing.Size(1010, 330);
            this.spcInventory.SplitterWidth = 6;
            this.spcInventory.SplitterDistance = 550;
            this.spcInventory.Panel1MinSize = 220;
            this.spcInventory.Panel2MinSize = 260;
            this.spcInventory.IsSplitterFixed = false;

            this.spcInventory.Panel1.Controls.Add(this.lvwInventory);
            this.spcInventory.Panel2.Controls.Add(this.pnlInventoryEditor);

            //
            // lvwInventory
            //
            this.lvwInventory.Columns.AddRange(
                new System.Windows.Forms.ColumnHeader[]
                {
                    this.colInventoryIndex,
                    this.colInventoryResRef,
                    this.colInventoryName,
                    this.colInventoryDroppable,
                    this.colInventoryStatus
                });

            this.lvwInventory.ContextMenuStrip = this.cmsInventory;
            this.lvwInventory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwInventory.FullRowSelect = true;
            this.lvwInventory.GridLines = true;
            this.lvwInventory.HideSelection = false;
            this.lvwInventory.MultiSelect = false;
            this.lvwInventory.Name = "lvwInventory";
            this.lvwInventory.View = System.Windows.Forms.View.Details;

            this.colInventoryIndex.Text = "Index";
            this.colInventoryIndex.Width = 55;

            this.colInventoryResRef.Text = "Item ResRef";
            this.colInventoryResRef.Width = 130;

            this.colInventoryName.Text = "Item Name";
            this.colInventoryName.Width = 180;

            this.colInventoryDroppable.Text = "Droppable";
            this.colInventoryDroppable.Width = 85;

            this.colInventoryStatus.Text = "Status";
            this.colInventoryStatus.Width = 100;

            //
            // pnlInventoryEditor
            //
            this.pnlInventoryEditor.AutoScroll = true;
            this.pnlInventoryEditor.AutoScrollMinSize =
                new System.Drawing.Size(390, 350);

            this.pnlInventoryEditor.Controls.Add(this.lblInventoryEditor);
            this.pnlInventoryEditor.Controls.Add(this.lblItemResRef);
            this.pnlInventoryEditor.Controls.Add(this.txtItemResRef);
            this.pnlInventoryEditor.Controls.Add(this.btnBrowseItem);
            this.pnlInventoryEditor.Controls.Add(this.lblItemName);
            this.pnlInventoryEditor.Controls.Add(this.txtItemName);
            this.pnlInventoryEditor.Controls.Add(this.chkItemDroppable);
            this.pnlInventoryEditor.Controls.Add(
                this.btnApplyInventoryItem);
            this.pnlInventoryEditor.Controls.Add(
                this.btnRevertInventoryItem);
            this.pnlInventoryEditor.Controls.Add(this.prgInventoryItem);

            this.pnlInventoryEditor.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.pnlInventoryEditor.Name = "pnlInventoryEditor";

            this.lblInventoryEditor.BackColor =
                System.Drawing.SystemColors.ControlLight;
            this.lblInventoryEditor.Font = new System.Drawing.Font(
                "Microsoft Sans Serif", 8.25F,
                System.Drawing.FontStyle.Bold);
            this.lblInventoryEditor.Location =
                new System.Drawing.Point(0, 0);
            this.lblInventoryEditor.Name = "lblInventoryEditor";
            this.lblInventoryEditor.Size =
                new System.Drawing.Size(390, 24);
            this.lblInventoryEditor.Text = "Selected Inventory Entry";
            this.lblInventoryEditor.TextAlign =
                System.Drawing.ContentAlignment.MiddleLeft;

            this.lblItemResRef.AutoSize = true;
            this.lblItemResRef.Location =
                new System.Drawing.Point(10, 39);
            this.lblItemResRef.Name = "lblItemResRef";
            this.lblItemResRef.Text = "Item ResRef:";

            this.txtItemResRef.Location =
                new System.Drawing.Point(120, 36);
            this.txtItemResRef.MaxLength = 16;
            this.txtItemResRef.Name = "txtItemResRef";
            this.txtItemResRef.Size = new System.Drawing.Size(215, 20);

            this.btnBrowseItem.Location =
                new System.Drawing.Point(341, 34);
            this.btnBrowseItem.Name = "btnBrowseItem";
            this.btnBrowseItem.Size = new System.Drawing.Size(36, 24);
            this.btnBrowseItem.Text = "...";
            this.btnBrowseItem.UseVisualStyleBackColor = true;

            this.lblItemName.AutoSize = true;
            this.lblItemName.Location =
                new System.Drawing.Point(10, 69);
            this.lblItemName.Name = "lblItemName";
            this.lblItemName.Text = "Item Name:";

            this.txtItemName.Location =
                new System.Drawing.Point(120, 66);
            this.txtItemName.Name = "txtItemName";
            this.txtItemName.ReadOnly = true;
            this.txtItemName.Size = new System.Drawing.Size(257, 20);

            this.chkItemDroppable.AutoSize = true;
            this.chkItemDroppable.Location =
                new System.Drawing.Point(120, 96);
            this.chkItemDroppable.Name = "chkItemDroppable";
            this.chkItemDroppable.Text = "Droppable";
            this.chkItemDroppable.UseVisualStyleBackColor = true;

            this.btnApplyInventoryItem.Location =
                new System.Drawing.Point(10, 124);
            this.btnApplyInventoryItem.Name = "btnApplyInventoryItem";
            this.btnApplyInventoryItem.Size =
                new System.Drawing.Size(180, 28);
            this.btnApplyInventoryItem.Text = "Apply Entry";
            this.btnApplyInventoryItem.UseVisualStyleBackColor = true;

            this.btnRevertInventoryItem.Location =
                new System.Drawing.Point(196, 124);
            this.btnRevertInventoryItem.Name = "btnRevertInventoryItem";
            this.btnRevertInventoryItem.Size =
                new System.Drawing.Size(181, 28);
            this.btnRevertInventoryItem.Text = "Revert Changes";
            this.btnRevertInventoryItem.UseVisualStyleBackColor = true;

            this.prgInventoryItem.Location =
                new System.Drawing.Point(10, 160);
            this.prgInventoryItem.Name = "prgInventoryItem";
            this.prgInventoryItem.Size =
                new System.Drawing.Size(367, 180);
            this.prgInventoryItem.HelpVisible = true;
            this.prgInventoryItem.ToolbarVisible = true;

            //
            // tpgLocks
            //
            this.tpgLocks.AutoScroll = true;
            this.tpgLocks.AutoScrollMinSize =
                new System.Drawing.Size(760, 340);
            this.tpgLocks.Controls.Add(this.grpLockConfiguration);
            this.tpgLocks.Controls.Add(this.grpLockInformation);
            this.tpgLocks.Name = "tpgLocks";
            this.tpgLocks.Text = "Locks";
            this.tpgLocks.UseVisualStyleBackColor = true;

            //
            // grpLockConfiguration
            //
            this.grpLockConfiguration.Controls.Add(this.chkLockable);
            this.grpLockConfiguration.Controls.Add(this.chkLocked);
            this.grpLockConfiguration.Controls.Add(this.chkKeyRequired);
            this.grpLockConfiguration.Controls.Add(this.chkAutoRemoveKey);
            this.grpLockConfiguration.Controls.Add(this.lblKeyName);
            this.grpLockConfiguration.Controls.Add(this.txtKeyName);
            this.grpLockConfiguration.Controls.Add(this.btnBrowseKey);
            this.grpLockConfiguration.Controls.Add(this.lblOpenLockDC);
            this.grpLockConfiguration.Controls.Add(this.nudOpenLockDC);
            this.grpLockConfiguration.Controls.Add(this.lblCloseLockDC);
            this.grpLockConfiguration.Controls.Add(this.nudCloseLockDC);

            this.grpLockConfiguration.Location =
                new System.Drawing.Point(8, 8);
            this.grpLockConfiguration.Name = "grpLockConfiguration";
            this.grpLockConfiguration.Size =
                new System.Drawing.Size(450, 324);
            this.grpLockConfiguration.Text = "Lock Configuration";

            this.chkLockable.AutoSize = true;
            this.chkLockable.Location = new System.Drawing.Point(12, 24);
            this.chkLockable.Name = "chkLockable";
            this.chkLockable.Text = "Lockable";
            this.chkLockable.UseVisualStyleBackColor = true;

            this.chkLocked.AutoSize = true;
            this.chkLocked.Location = new System.Drawing.Point(12, 54);
            this.chkLocked.Name = "chkLocked";
            this.chkLocked.Text = "Initially Locked";
            this.chkLocked.UseVisualStyleBackColor = true;

            this.chkKeyRequired.AutoSize = true;
            this.chkKeyRequired.Location =
                new System.Drawing.Point(12, 84);
            this.chkKeyRequired.Name = "chkKeyRequired";
            this.chkKeyRequired.Text = "Key Required";
            this.chkKeyRequired.UseVisualStyleBackColor = true;

            this.chkAutoRemoveKey.AutoSize = true;
            this.chkAutoRemoveKey.Location =
                new System.Drawing.Point(12, 114);
            this.chkAutoRemoveKey.Name = "chkAutoRemoveKey";
            this.chkAutoRemoveKey.Text = "Automatically Remove Key";
            this.chkAutoRemoveKey.UseVisualStyleBackColor = true;

            this.lblKeyName.AutoSize = true;
            this.lblKeyName.Location =
                new System.Drawing.Point(12, 157);
            this.lblKeyName.Name = "lblKeyName";
            this.lblKeyName.Text = "Key Name / Tag:";

            this.txtKeyName.Location =
                new System.Drawing.Point(140, 154);
            this.txtKeyName.Name = "txtKeyName";
            this.txtKeyName.Size = new System.Drawing.Size(254, 20);

            this.btnBrowseKey.Location =
                new System.Drawing.Point(400, 152);
            this.btnBrowseKey.Name = "btnBrowseKey";
            this.btnBrowseKey.Size = new System.Drawing.Size(36, 24);
            this.btnBrowseKey.Text = "...";
            this.btnBrowseKey.UseVisualStyleBackColor = true;

            this.lblOpenLockDC.AutoSize = true;
            this.lblOpenLockDC.Location =
                new System.Drawing.Point(12, 197);
            this.lblOpenLockDC.Name = "lblOpenLockDC";
            this.lblOpenLockDC.Text = "Open Lock DC:";

            this.nudOpenLockDC.Location =
                new System.Drawing.Point(140, 194);
            this.nudOpenLockDC.Maximum = 255M;
            this.nudOpenLockDC.Name = "nudOpenLockDC";
            this.nudOpenLockDC.Size = new System.Drawing.Size(150, 20);

            this.lblCloseLockDC.AutoSize = true;
            this.lblCloseLockDC.Location =
                new System.Drawing.Point(12, 237);
            this.lblCloseLockDC.Name = "lblCloseLockDC";
            this.lblCloseLockDC.Text = "Close Lock DC:";

            this.nudCloseLockDC.Location =
                new System.Drawing.Point(140, 234);
            this.nudCloseLockDC.Maximum = 255M;
            this.nudCloseLockDC.Name = "nudCloseLockDC";
            this.nudCloseLockDC.Size = new System.Drawing.Size(150, 20);

            //
            // grpLockInformation
            //
            this.grpLockInformation.Controls.Add(this.rtbLockInformation);
            this.grpLockInformation.Location =
                new System.Drawing.Point(466, 8);
            this.grpLockInformation.Name = "grpLockInformation";
            this.grpLockInformation.Size =
                new System.Drawing.Size(286, 324);
            this.grpLockInformation.Text = "Lock Information";

            this.rtbLockInformation.BackColor =
                System.Drawing.Color.White;
            this.rtbLockInformation.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.rtbLockInformation.Name = "rtbLockInformation";
            this.rtbLockInformation.ReadOnly = true;
            this.rtbLockInformation.DetectUrls = false;
            this.rtbLockInformation.Text =
                "Lockable objects may require a key or a successful " +
                "security check.\r\n\r\n" +
                "The selected game's resource schema determines which " +
                "lock fields are available.";

            //
            // tpgTraps
            //
            this.tpgTraps.AutoScroll = true;
            this.tpgTraps.AutoScrollMinSize =
                new System.Drawing.Size(760, 340);
            this.tpgTraps.Controls.Add(this.grpTrapConfiguration);
            this.tpgTraps.Controls.Add(this.grpTrapInformation);
            this.tpgTraps.Name = "tpgTraps";
            this.tpgTraps.Text = "Traps";
            this.tpgTraps.UseVisualStyleBackColor = true;

            //
            // grpTrapConfiguration
            //
            this.grpTrapConfiguration.Controls.Add(this.chkTrapFlag);
            this.grpTrapConfiguration.Controls.Add(this.chkTrapDetectable);
            this.grpTrapConfiguration.Controls.Add(this.chkTrapDisarmable);
            this.grpTrapConfiguration.Controls.Add(this.chkTrapOneShot);
            this.grpTrapConfiguration.Controls.Add(this.lblTrapType);
            this.grpTrapConfiguration.Controls.Add(this.cboTrapType);
            this.grpTrapConfiguration.Controls.Add(this.lblTrapDetectDC);
            this.grpTrapConfiguration.Controls.Add(this.nudTrapDetectDC);
            this.grpTrapConfiguration.Controls.Add(this.lblTrapDisarmDC);
            this.grpTrapConfiguration.Controls.Add(this.nudTrapDisarmDC);

            this.grpTrapConfiguration.Location =
                new System.Drawing.Point(8, 8);
            this.grpTrapConfiguration.Name = "grpTrapConfiguration";
            this.grpTrapConfiguration.Size =
                new System.Drawing.Size(450, 324);
            this.grpTrapConfiguration.Text = "Trap Configuration";

            this.chkTrapFlag.AutoSize = true;
            this.chkTrapFlag.Location = new System.Drawing.Point(12, 24);
            this.chkTrapFlag.Name = "chkTrapFlag";
            this.chkTrapFlag.Text = "Trap Enabled";
            this.chkTrapFlag.UseVisualStyleBackColor = true;

            this.chkTrapDetectable.AutoSize = true;
            this.chkTrapDetectable.Location =
                new System.Drawing.Point(12, 54);
            this.chkTrapDetectable.Name = "chkTrapDetectable";
            this.chkTrapDetectable.Text = "Detectable";
            this.chkTrapDetectable.UseVisualStyleBackColor = true;

            this.chkTrapDisarmable.AutoSize = true;
            this.chkTrapDisarmable.Location =
                new System.Drawing.Point(12, 84);
            this.chkTrapDisarmable.Name = "chkTrapDisarmable";
            this.chkTrapDisarmable.Text = "Disarmable";
            this.chkTrapDisarmable.UseVisualStyleBackColor = true;

            this.chkTrapOneShot.AutoSize = true;
            this.chkTrapOneShot.Location =
                new System.Drawing.Point(12, 114);
            this.chkTrapOneShot.Name = "chkTrapOneShot";
            this.chkTrapOneShot.Text = "Single Use Trap";
            this.chkTrapOneShot.UseVisualStyleBackColor = true;

            this.lblTrapType.AutoSize = true;
            this.lblTrapType.Location =
                new System.Drawing.Point(12, 157);
            this.lblTrapType.Name = "lblTrapType";
            this.lblTrapType.Text = "Trap Type:";

            this.cboTrapType.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTrapType.Location =
                new System.Drawing.Point(140, 154);
            this.cboTrapType.Name = "cboTrapType";
            this.cboTrapType.Size = new System.Drawing.Size(296, 21);

            this.lblTrapDetectDC.AutoSize = true;
            this.lblTrapDetectDC.Location =
                new System.Drawing.Point(12, 197);
            this.lblTrapDetectDC.Name = "lblTrapDetectDC";
            this.lblTrapDetectDC.Text = "Detection DC:";

            this.nudTrapDetectDC.Location =
                new System.Drawing.Point(140, 194);
            this.nudTrapDetectDC.Maximum = 255M;
            this.nudTrapDetectDC.Name = "nudTrapDetectDC";
            this.nudTrapDetectDC.Size = new System.Drawing.Size(150, 20);

            this.lblTrapDisarmDC.AutoSize = true;
            this.lblTrapDisarmDC.Location =
                new System.Drawing.Point(12, 237);
            this.lblTrapDisarmDC.Name = "lblTrapDisarmDC";
            this.lblTrapDisarmDC.Text = "Disarm DC:";

            this.nudTrapDisarmDC.Location =
                new System.Drawing.Point(140, 234);
            this.nudTrapDisarmDC.Maximum = 255M;
            this.nudTrapDisarmDC.Name = "nudTrapDisarmDC";
            this.nudTrapDisarmDC.Size = new System.Drawing.Size(150, 20);

            //
            // grpTrapInformation
            //
            this.grpTrapInformation.Controls.Add(this.rtbTrapInformation);
            this.grpTrapInformation.Location =
                new System.Drawing.Point(466, 8);
            this.grpTrapInformation.Name = "grpTrapInformation";
            this.grpTrapInformation.Size =
                new System.Drawing.Size(286, 324);
            this.grpTrapInformation.Text = "Trap Information";

            this.rtbTrapInformation.BackColor =
                System.Drawing.Color.White;
            this.rtbTrapInformation.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.rtbTrapInformation.Name = "rtbTrapInformation";
            this.rtbTrapInformation.ReadOnly = true;
            this.rtbTrapInformation.DetectUrls = false;
            this.rtbTrapInformation.Text =
                "Select a supported trap definition to display its " +
                "configuration and associated resources.\r\n\r\n" +
                "Trap availability depends on the target game.";

            //
            // tpgCombat
            //
            this.tpgCombat.AutoScroll = true;
            this.tpgCombat.AutoScrollMinSize =
                new System.Drawing.Size(760, 340);
            this.tpgCombat.Controls.Add(this.grpHitPoints);
            this.tpgCombat.Controls.Add(this.grpCombatInformation);
            this.tpgCombat.Name = "tpgCombat";
            this.tpgCombat.Text = "Combat";
            this.tpgCombat.UseVisualStyleBackColor = true;

            //
            // grpHitPoints
            //
            this.grpHitPoints.Controls.Add(this.lblHitPoints);
            this.grpHitPoints.Controls.Add(this.nudHitPoints);
            this.grpHitPoints.Controls.Add(this.lblCurrentHitPoints);
            this.grpHitPoints.Controls.Add(this.nudCurrentHitPoints);
            this.grpHitPoints.Controls.Add(this.lblHardness);
            this.grpHitPoints.Controls.Add(this.nudHardness);
            this.grpHitPoints.Controls.Add(this.lblFortitude);
            this.grpHitPoints.Controls.Add(this.nudFortitude);
            this.grpHitPoints.Controls.Add(this.lblReflex);
            this.grpHitPoints.Controls.Add(this.nudReflex);
            this.grpHitPoints.Controls.Add(this.lblWill);
            this.grpHitPoints.Controls.Add(this.nudWill);

            this.grpHitPoints.Location = new System.Drawing.Point(8, 8);
            this.grpHitPoints.Name = "grpHitPoints";
            this.grpHitPoints.Size = new System.Drawing.Size(450, 324);
            this.grpHitPoints.Text = "Durability and Saving Throws";

            this.lblHitPoints.AutoSize = true;
            this.lblHitPoints.Location = new System.Drawing.Point(12, 27);
            this.lblHitPoints.Name = "lblHitPoints";
            this.lblHitPoints.Text = "Hit Points:";

            this.nudHitPoints.Location =
                new System.Drawing.Point(180, 24);
            this.nudHitPoints.Maximum = 32767M;
            this.nudHitPoints.Name = "nudHitPoints";
            this.nudHitPoints.Size = new System.Drawing.Size(150, 20);

            this.lblCurrentHitPoints.AutoSize = true;
            this.lblCurrentHitPoints.Location =
                new System.Drawing.Point(12, 67);
            this.lblCurrentHitPoints.Name = "lblCurrentHitPoints";
            this.lblCurrentHitPoints.Text = "Current Hit Points:";

            this.nudCurrentHitPoints.Location =
                new System.Drawing.Point(180, 64);
            this.nudCurrentHitPoints.Maximum = 32767M;
            this.nudCurrentHitPoints.Name = "nudCurrentHitPoints";
            this.nudCurrentHitPoints.Size =
                new System.Drawing.Size(150, 20);

            this.lblHardness.AutoSize = true;
            this.lblHardness.Location =
                new System.Drawing.Point(12, 107);
            this.lblHardness.Name = "lblHardness";
            this.lblHardness.Text = "Hardness:";

            this.nudHardness.Location =
                new System.Drawing.Point(180, 104);
            this.nudHardness.Maximum = 255M;
            this.nudHardness.Name = "nudHardness";
            this.nudHardness.Size = new System.Drawing.Size(150, 20);

            this.lblFortitude.AutoSize = true;
            this.lblFortitude.Location =
                new System.Drawing.Point(12, 147);
            this.lblFortitude.Name = "lblFortitude";
            this.lblFortitude.Text = "Fortitude Save:";

            this.nudFortitude.Location =
                new System.Drawing.Point(180, 144);
            this.nudFortitude.Minimum = -128M;
            this.nudFortitude.Maximum = 255M;
            this.nudFortitude.Name = "nudFortitude";
            this.nudFortitude.Size = new System.Drawing.Size(150, 20);

            this.lblReflex.AutoSize = true;
            this.lblReflex.Location =
                new System.Drawing.Point(12, 187);
            this.lblReflex.Name = "lblReflex";
            this.lblReflex.Text = "Reflex Save:";

            this.nudReflex.Location =
                new System.Drawing.Point(180, 184);
            this.nudReflex.Minimum = -128M;
            this.nudReflex.Maximum = 255M;
            this.nudReflex.Name = "nudReflex";
            this.nudReflex.Size = new System.Drawing.Size(150, 20);

            this.lblWill.AutoSize = true;
            this.lblWill.Location =
                new System.Drawing.Point(12, 227);
            this.lblWill.Name = "lblWill";
            this.lblWill.Text = "Will Save:";

            this.nudWill.Location =
                new System.Drawing.Point(180, 224);
            this.nudWill.Minimum = -128M;
            this.nudWill.Maximum = 255M;
            this.nudWill.Name = "nudWill";
            this.nudWill.Size = new System.Drawing.Size(150, 20);

            //
            // grpCombatInformation
            //
            this.grpCombatInformation.Controls.Add(this.prgCombat);
            this.grpCombatInformation.Location =
                new System.Drawing.Point(466, 8);
            this.grpCombatInformation.Name = "grpCombatInformation";
            this.grpCombatInformation.Size =
                new System.Drawing.Size(286, 324);
            this.grpCombatInformation.Text = "Additional Combat Properties";

            this.prgCombat.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.prgCombat.Name = "prgCombat";
            this.prgCombat.HelpVisible = true;
            this.prgCombat.ToolbarVisible = true;
            this.prgCombat.PropertySort =
                System.Windows.Forms.PropertySort.Categorized;

            //
            // tpgScripts
            //
            this.tpgScripts.Controls.Add(this.dgvScripts);
            this.tpgScripts.Controls.Add(this.pnlScriptInformation);
            this.tpgScripts.Controls.Add(this.tlsScripts);
            this.tpgScripts.Name = "tpgScripts";
            this.tpgScripts.Text = "Scripts";
            this.tpgScripts.UseVisualStyleBackColor = true;

            //
            // tlsScripts
            //
            this.tlsScripts.GripStyle =
                System.Windows.Forms.ToolStripGripStyle.Hidden;

            this.tlsScripts.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[]
                {
                    this.tsbAssignScript,
                    this.tsbCreateScript,
                    this.tsbEditScript,
                    this.tsbClearScript,
                    this.tsbValidateScripts
                });

            this.tlsScripts.Name = "tlsScripts";

            this.tsbAssignScript.Name = "tsbAssignScript";
            this.tsbAssignScript.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbAssignScript.Text = "Assign Script";

            this.tsbCreateScript.Name = "tsbCreateScript";
            this.tsbCreateScript.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbCreateScript.Text = "Create Script";

            this.tsbEditScript.Name = "tsbEditScript";
            this.tsbEditScript.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbEditScript.Text = "Edit Script";

            this.tsbClearScript.Name = "tsbClearScript";
            this.tsbClearScript.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbClearScript.Text = "Clear Assignment";

            this.tsbValidateScripts.Name = "tsbValidateScripts";
            this.tsbValidateScripts.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbValidateScripts.Text = "Validate Scripts";

            //
            // dgvScripts
            //
            this.dgvScripts.AllowUserToAddRows = false;
            this.dgvScripts.AllowUserToDeleteRows = false;
            this.dgvScripts.AllowUserToResizeRows = false;
            this.dgvScripts.AutoGenerateColumns = false;

            this.dgvScripts.BackgroundColor =
                System.Drawing.Color.White;
            this.dgvScripts.BorderStyle =
                System.Windows.Forms.BorderStyle.FixedSingle;

            this.dgvScripts.Columns.AddRange(
                new System.Windows.Forms.DataGridViewColumn[]
                {
                    this.colScriptEvent,
                    this.colScriptField,
                    this.colScriptResRef,
                    this.colScriptStatus
                });

            this.dgvScripts.ContextMenuStrip = this.cmsScripts;
            this.dgvScripts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvScripts.MultiSelect = false;
            this.dgvScripts.Name = "dgvScripts";
            this.dgvScripts.RowHeadersVisible = false;
            this.dgvScripts.SelectionMode =
                System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            this.colScriptEvent.HeaderText = "Event";
            this.colScriptEvent.Name = "colScriptEvent";
            this.colScriptEvent.ReadOnly = true;
            this.colScriptEvent.Width = 180;

            this.colScriptField.HeaderText = "GFF Field";
            this.colScriptField.Name = "colScriptField";
            this.colScriptField.ReadOnly = true;
            this.colScriptField.Width = 180;

            this.colScriptResRef.HeaderText = "Script ResRef";
            this.colScriptResRef.Name = "colScriptResRef";
            this.colScriptResRef.MaxInputLength = 16;
            this.colScriptResRef.AutoSizeMode =
                System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;

            this.colScriptStatus.HeaderText = "Status";
            this.colScriptStatus.Name = "colScriptStatus";
            this.colScriptStatus.ReadOnly = true;
            this.colScriptStatus.Width = 140;

            //
            // pnlScriptInformation
            //
            this.pnlScriptInformation.Controls.Add(
                this.rtbScriptInformation);
            this.pnlScriptInformation.Controls.Add(
                this.lblScriptInformation);

            this.pnlScriptInformation.Dock =
                System.Windows.Forms.DockStyle.Bottom;
            this.pnlScriptInformation.Name = "pnlScriptInformation";
            this.pnlScriptInformation.Height = 90;

            this.lblScriptInformation.BackColor =
                System.Drawing.SystemColors.ControlLight;
            this.lblScriptInformation.Dock =
                System.Windows.Forms.DockStyle.Top;
            this.lblScriptInformation.Font = new System.Drawing.Font(
                "Microsoft Sans Serif", 8.25F,
                System.Drawing.FontStyle.Bold);
            this.lblScriptInformation.Name = "lblScriptInformation";
            this.lblScriptInformation.Height = 24;
            this.lblScriptInformation.Text = "Selected Event Information";
            this.lblScriptInformation.TextAlign =
                System.Drawing.ContentAlignment.MiddleLeft;

            this.rtbScriptInformation.BackColor =
                System.Drawing.Color.White;
            this.rtbScriptInformation.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.rtbScriptInformation.Name = "rtbScriptInformation";
            this.rtbScriptInformation.ReadOnly = true;
            this.rtbScriptInformation.DetectUrls = false;
            this.rtbScriptInformation.Text =
                "Select an event to display its purpose and script assignment.";

            //
            // tpgDescription
            //
            this.tpgDescription.Controls.Add(this.rtbDescription);
            this.tpgDescription.Controls.Add(this.pnlDescription);
            this.tpgDescription.Name = "tpgDescription";
            this.tpgDescription.Text = "Description";
            this.tpgDescription.UseVisualStyleBackColor = true;

            //
            // pnlDescription
            //
            this.pnlDescription.AutoScroll = true;
            this.pnlDescription.AutoScrollMinSize =
                new System.Drawing.Size(560, 36);

            this.pnlDescription.Controls.Add(
                this.lblDescriptionStringRef);
            this.pnlDescription.Controls.Add(
                this.txtDescriptionStringRef);
            this.pnlDescription.Controls.Add(
                this.btnResolveDescription);
            this.pnlDescription.Controls.Add(
                this.btnLocalisedDescription);

            this.pnlDescription.Dock =
                System.Windows.Forms.DockStyle.Top;
            this.pnlDescription.Name = "pnlDescription";
            this.pnlDescription.Height = 42;

            this.lblDescriptionStringRef.AutoSize = true;
            this.lblDescriptionStringRef.Location =
                new System.Drawing.Point(8, 13);
            this.lblDescriptionStringRef.Name = "lblDescriptionStringRef";
            this.lblDescriptionStringRef.Text = "String Reference:";

            this.txtDescriptionStringRef.Location =
                new System.Drawing.Point(120, 10);
            this.txtDescriptionStringRef.Name = "txtDescriptionStringRef";
            this.txtDescriptionStringRef.Size =
                new System.Drawing.Size(140, 20);

            this.btnResolveDescription.Location =
                new System.Drawing.Point(266, 8);
            this.btnResolveDescription.Name = "btnResolveDescription";
            this.btnResolveDescription.Size =
                new System.Drawing.Size(120, 24);
            this.btnResolveDescription.Text = "Resolve TLK";
            this.btnResolveDescription.UseVisualStyleBackColor = true;

            this.btnLocalisedDescription.Location =
                new System.Drawing.Point(392, 8);
            this.btnLocalisedDescription.Name = "btnLocalisedDescription";
            this.btnLocalisedDescription.Size =
                new System.Drawing.Size(160, 24);
            this.btnLocalisedDescription.Text = "Localised Strings...";
            this.btnLocalisedDescription.UseVisualStyleBackColor = true;

            //
            // rtbDescription
            //
            this.rtbDescription.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.rtbDescription.Font =
                new System.Drawing.Font("Segoe UI", 10F);
            this.rtbDescription.Name = "rtbDescription";
            this.rtbDescription.DetectUrls = false;

            //
            // tpgAdvanced
            //
            this.tpgAdvanced.Controls.Add(this.prgAdvanced);
            this.tpgAdvanced.Name = "tpgAdvanced";
            this.tpgAdvanced.Text = "Advanced";
            this.tpgAdvanced.UseVisualStyleBackColor = true;

            this.prgAdvanced.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.prgAdvanced.Name = "prgAdvanced";
            this.prgAdvanced.HelpVisible = true;
            this.prgAdvanced.ToolbarVisible = true;
            this.prgAdvanced.PropertySort =
                System.Windows.Forms.PropertySort.Categorized;

            //
            // tpgComments
            //
            this.tpgComments.Controls.Add(this.rtbComments);
            this.tpgComments.Name = "tpgComments";
            this.tpgComments.Text = "Comments";
            this.tpgComments.UseVisualStyleBackColor = true;

            this.rtbComments.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.rtbComments.Font =
                new System.Drawing.Font("Segoe UI", 10F);
            this.rtbComments.Name = "rtbComments";
            this.rtbComments.DetectUrls = false;

            //
            // tabDiagnostics
            //
            this.tabDiagnostics.Controls.Add(this.tpgValidation);
            this.tabDiagnostics.Controls.Add(this.tpgDependencies);
            this.tabDiagnostics.Controls.Add(this.tpgHistory);
            this.tabDiagnostics.Controls.Add(this.tpgOutput);
            this.tabDiagnostics.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.tabDiagnostics.Name = "tabDiagnostics";
            this.tabDiagnostics.SelectedIndex = 0;

            //
            // tpgValidation
            //
            this.tpgValidation.Controls.Add(this.lvwValidation);
            this.tpgValidation.Name = "tpgValidation";
            this.tpgValidation.Text = "Validation";
            this.tpgValidation.UseVisualStyleBackColor = true;

            this.lvwValidation.Columns.AddRange(
                new System.Windows.Forms.ColumnHeader[]
                {
                    this.colValidationSeverity,
                    this.colValidationCode,
                    this.colValidationField,
                    this.colValidationDescription
                });

            this.lvwValidation.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.lvwValidation.FullRowSelect = true;
            this.lvwValidation.GridLines = true;
            this.lvwValidation.HideSelection = false;
            this.lvwValidation.Name = "lvwValidation";
            this.lvwValidation.View = System.Windows.Forms.View.Details;

            this.colValidationSeverity.Text = "Severity";
            this.colValidationSeverity.Width = 90;

            this.colValidationCode.Text = "Code";
            this.colValidationCode.Width = 110;

            this.colValidationField.Text = "Field / Resource";
            this.colValidationField.Width = 220;

            this.colValidationDescription.Text = "Description";
            this.colValidationDescription.Width = 760;

            //
            // tpgDependencies
            //
            this.tpgDependencies.Controls.Add(this.lvwDependencies);
            this.tpgDependencies.Name = "tpgDependencies";
            this.tpgDependencies.Text = "Dependencies";
            this.tpgDependencies.UseVisualStyleBackColor = true;

            this.lvwDependencies.Columns.AddRange(
                new System.Windows.Forms.ColumnHeader[]
                {
                    this.colDependencyResource,
                    this.colDependencyType,
                    this.colDependencySource,
                    this.colDependencyStatus
                });

            this.lvwDependencies.ContextMenuStrip = this.cmsDependencies;
            this.lvwDependencies.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.lvwDependencies.FullRowSelect = true;
            this.lvwDependencies.GridLines = true;
            this.lvwDependencies.HideSelection = false;
            this.lvwDependencies.Name = "lvwDependencies";
            this.lvwDependencies.View =
                System.Windows.Forms.View.Details;

            this.colDependencyResource.Text = "Resource";
            this.colDependencyResource.Width = 220;

            this.colDependencyType.Text = "Type";
            this.colDependencyType.Width = 120;

            this.colDependencySource.Text = "Source";
            this.colDependencySource.Width = 520;

            this.colDependencyStatus.Text = "Status";
            this.colDependencyStatus.Width = 200;

            //
            // tpgHistory
            //
            this.tpgHistory.Controls.Add(this.lvwHistory);
            this.tpgHistory.Name = "tpgHistory";
            this.tpgHistory.Text = "Change History";
            this.tpgHistory.UseVisualStyleBackColor = true;

            this.lvwHistory.Columns.AddRange(
                new System.Windows.Forms.ColumnHeader[]
                {
                    this.colHistoryTime,
                    this.colHistoryField,
                    this.colHistoryOriginal,
                    this.colHistoryCurrent
                });

            this.lvwHistory.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.lvwHistory.FullRowSelect = true;
            this.lvwHistory.GridLines = true;
            this.lvwHistory.HideSelection = false;
            this.lvwHistory.Name = "lvwHistory";
            this.lvwHistory.View = System.Windows.Forms.View.Details;

            this.colHistoryTime.Text = "Time";
            this.colHistoryTime.Width = 140;

            this.colHistoryField.Text = "Field";
            this.colHistoryField.Width = 240;

            this.colHistoryOriginal.Text = "Original Value";
            this.colHistoryOriginal.Width = 360;

            this.colHistoryCurrent.Text = "Current Value";
            this.colHistoryCurrent.Width = 360;

            //
            // tpgOutput
            //
            this.tpgOutput.Controls.Add(this.rtbOutput);
            this.tpgOutput.Name = "tpgOutput";
            this.tpgOutput.Text = "Output";
            this.tpgOutput.UseVisualStyleBackColor = true;

            this.rtbOutput.BackColor = System.Drawing.Color.White;
            this.rtbOutput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbOutput.Font = new System.Drawing.Font("Consolas", 9F);
            this.rtbOutput.Name = "rtbOutput";
            this.rtbOutput.ReadOnly = true;
            this.rtbOutput.DetectUrls = false;
            this.rtbOutput.WordWrap = false;
            this.rtbOutput.ScrollBars =
                System.Windows.Forms.RichTextBoxScrollBars.Both;
            this.rtbOutput.Text =
                "Odyssey Placeable Editor - Ready.\r\nNo placeable loaded.";

            //
            // cmsInventory
            //
            this.cmsInventory.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[]
                {
                    this.mnuInventoryAdd,
                    this.mnuInventoryEdit,
                    this.mnuInventoryOpen,
                    this.mnuInventoryDuplicate,
                    this.mnuInventoryRemove,
                    this.mnuInventorySeparator,
                    this.mnuInventoryMoveUp,
                    this.mnuInventoryMoveDown
                });

            this.cmsInventory.Name = "cmsInventory";

            this.mnuInventoryAdd.Name = "mnuInventoryAdd";
            this.mnuInventoryAdd.Text = "Add Item...";

            this.mnuInventoryEdit.Name = "mnuInventoryEdit";
            this.mnuInventoryEdit.Text = "Edit Inventory Entry";

            this.mnuInventoryOpen.Name = "mnuInventoryOpen";
            this.mnuInventoryOpen.Text = "Open Item Editor";

            this.mnuInventoryDuplicate.Name = "mnuInventoryDuplicate";
            this.mnuInventoryDuplicate.Text = "Duplicate Entry";

            this.mnuInventoryRemove.Name = "mnuInventoryRemove";
            this.mnuInventoryRemove.Text = "Remove Entry";

            this.mnuInventorySeparator.Name = "mnuInventorySeparator";

            this.mnuInventoryMoveUp.Name = "mnuInventoryMoveUp";
            this.mnuInventoryMoveUp.Text = "Move Up";

            this.mnuInventoryMoveDown.Name = "mnuInventoryMoveDown";
            this.mnuInventoryMoveDown.Text = "Move Down";

            //
            // cmsScripts
            //
            this.cmsScripts.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[]
                {
                    this.mnuScriptAssign,
                    this.mnuScriptCreate,
                    this.mnuScriptEdit,
                    this.mnuScriptClear,
                    this.mnuScriptCopy
                });

            this.cmsScripts.Name = "cmsScripts";

            this.mnuScriptAssign.Name = "mnuScriptAssign";
            this.mnuScriptAssign.Text = "Assign Script...";

            this.mnuScriptCreate.Name = "mnuScriptCreate";
            this.mnuScriptCreate.Text = "Create Script";

            this.mnuScriptEdit.Name = "mnuScriptEdit";
            this.mnuScriptEdit.Text = "Open Script Editor";

            this.mnuScriptClear.Name = "mnuScriptClear";
            this.mnuScriptClear.Text = "Clear Assignment";

            this.mnuScriptCopy.Name = "mnuScriptCopy";
            this.mnuScriptCopy.Text = "Copy Script ResRef";

            //
            // cmsDependencies
            //
            this.cmsDependencies.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[]
                {
                    this.mnuDependencyOpen,
                    this.mnuDependencyCopy,
                    this.mnuDependencyRefresh
                });

            this.cmsDependencies.Name = "cmsDependencies";

            this.mnuDependencyOpen.Name = "mnuDependencyOpen";
            this.mnuDependencyOpen.Text = "Open Resource";

            this.mnuDependencyCopy.Name = "mnuDependencyCopy";
            this.mnuDependencyCopy.Text = "Copy Resource Reference";

            this.mnuDependencyRefresh.Name = "mnuDependencyRefresh";
            this.mnuDependencyRefresh.Text = "Refresh Dependencies";

            //
            // stsEditor
            //
            this.stsEditor.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[]
                {
                    this.stlStatus,
                    this.stlInventory,
                    this.stlScripts,
                    this.stlErrors,
                    this.stlModified,
                    this.stpProgress
                });

            this.stsEditor.Location = new System.Drawing.Point(0, 698);
            this.stsEditor.Name = "stsEditor";
            this.stsEditor.Size = new System.Drawing.Size(1280, 22);

            this.stlStatus.Name = "stlStatus";
            this.stlStatus.Spring = true;
            this.stlStatus.Text = "Ready";
            this.stlStatus.TextAlign =
                System.Drawing.ContentAlignment.MiddleLeft;

            this.stlInventory.Name = "stlInventory";
            this.stlInventory.Text = "Inventory: 0";

            this.stlScripts.Name = "stlScripts";
            this.stlScripts.Text = "Scripts: 0";

            this.stlErrors.Name = "stlErrors";
            this.stlErrors.Text = "Errors: 0";

            this.stlModified.Name = "stlModified";
            this.stlModified.Text = "Unmodified";

            this.stpProgress.Name = "stpProgress";
            this.stpProgress.Size = new System.Drawing.Size(140, 16);

            //
            // ofdPlaceable
            //
            this.ofdPlaceable.Filter =
                "Placeable Templates (*.utp)|*.utp|" +
                "All Files (*.*)|*.*";
            this.ofdPlaceable.CheckFileExists = true;
            this.ofdPlaceable.RestoreDirectory = true;
            this.ofdPlaceable.Title = "Open Placeable Template";

            //
            // sfdPlaceable
            //
            this.sfdPlaceable.Filter =
                "Placeable Templates (*.utp)|*.utp";
            this.sfdPlaceable.DefaultExt = "utp";
            this.sfdPlaceable.AddExtension = true;
            this.sfdPlaceable.OverwritePrompt = true;
            this.sfdPlaceable.RestoreDirectory = true;
            this.sfdPlaceable.Title = "Save Placeable Template";

            //
            // ofdItem
            //
            this.ofdItem.Filter =
                "Item Templates (*.uti)|*.uti|" +
                "All Files (*.*)|*.*";
            this.ofdItem.CheckFileExists = true;
            this.ofdItem.RestoreDirectory = true;
            this.ofdItem.Title = "Select Inventory Item";

            //
            // ofdConversation
            //
            this.ofdConversation.Filter =
                "Dialogue Resources (*.dlg)|*.dlg|" +
                "All Files (*.*)|*.*";
            this.ofdConversation.CheckFileExists = true;
            this.ofdConversation.RestoreDirectory = true;
            this.ofdConversation.Title = "Select Conversation Resource";

            //
            // ofdScript
            //
            this.ofdScript.Filter =
                "Script Resources (*.nss;*.ncs)|*.nss;*.ncs|" +
                "Script Source (*.nss)|*.nss|" +
                "Compiled Scripts (*.ncs)|*.ncs|" +
                "All Files (*.*)|*.*";
            this.ofdScript.CheckFileExists = true;
            this.ofdScript.RestoreDirectory = true;
            this.ofdScript.Title = "Select Event Script";

            //
            // sfdExport
            //
            this.sfdExport.Filter =
                "Placeable Templates (*.utp)|*.utp|" +
                "XML Documents (*.xml)|*.xml|" +
                "Text Documents (*.txt)|*.txt";
            this.sfdExport.DefaultExt = "utp";
            this.sfdExport.AddExtension = true;
            this.sfdExport.OverwritePrompt = true;
            this.sfdExport.RestoreDirectory = true;
            this.sfdExport.Title = "Export Placeable Resource";

            //
            // ttpEditor
            //
            this.ttpEditor.AutoPopDelay = 5000;
            this.ttpEditor.InitialDelay = 500;
            this.ttpEditor.ReshowDelay = 100;
            this.ttpEditor.ShowAlways = true;

            this.ttpEditor.SetToolTip(
                this.txtResRef,
                "Placeable template resource reference. Maximum 16 characters.");

            this.ttpEditor.SetToolTip(
                this.txtTag,
                "Tag used to identify the placeable within game scripts.");

            this.ttpEditor.SetToolTip(
                this.cboAppearance,
                "Select an appearance definition from placeables.2da.");

            this.ttpEditor.SetToolTip(
                this.btnLocalisedName,
                "Edit the placeable's localised name.");

            this.ttpEditor.SetToolTip(
                this.chkStatic,
                "Configure the object's static flag.");

            this.ttpEditor.SetToolTip(
                this.chkUseable,
                "Configure whether the object supports player interaction.");

            this.ttpEditor.SetToolTip(
                this.chkPlot,
                "Configure the object's plot protection flag.");

            this.ttpEditor.SetToolTip(
                this.chkHasInventory,
                "Configure whether the placeable has an inventory.");

            this.ttpEditor.SetToolTip(
                this.txtConversation,
                "Resource reference of the assigned dialogue.");

            this.ttpEditor.SetToolTip(
                this.txtItemResRef,
                "Resource reference of an item template.");

            this.ttpEditor.SetToolTip(
                this.chkItemDroppable,
                "Droppable flag for the selected inventory entry, where supported.");

            this.ttpEditor.SetToolTip(
                this.txtKeyName,
                "Identifier of the key required by this lock.");

            this.ttpEditor.SetToolTip(
                this.nudOpenLockDC,
                "Difficulty class for opening the lock.");

            this.ttpEditor.SetToolTip(
                this.nudCloseLockDC,
                "Difficulty class for closing the lock, where supported.");

            this.ttpEditor.SetToolTip(
                this.nudTrapDetectDC,
                "Difficulty class for detecting the trap.");

            this.ttpEditor.SetToolTip(
                this.nudTrapDisarmDC,
                "Difficulty class for disarming the trap.");

            this.ttpEditor.SetToolTip(
                this.nudHardness,
                "Stored hardness value associated with the object.");

            //
            // erpEditor
            //
            this.erpEditor.ContainerControl = this;
            this.erpEditor.BlinkStyle =
                System.Windows.Forms.ErrorBlinkStyle.NeverBlink;

            //
            // Non-visual components
            //
            this.components.Add(this.ofdPlaceable, "ofdPlaceable");
            this.components.Add(this.sfdPlaceable, "sfdPlaceable");
            this.components.Add(this.ofdItem, "ofdItem");
            this.components.Add(this.ofdConversation, "ofdConversation");
            this.components.Add(this.ofdScript, "ofdScript");
            this.components.Add(this.sfdExport, "sfdExport");

            //
            // OdysseyPlaceableEditorForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 720);

            this.Controls.Add(this.spcMain);
            this.Controls.Add(this.pnlResource);
            this.Controls.Add(this.tlsEditor);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.stsEditor);

            this.FormBorderStyle =
                System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = true;
            this.MinimumSize = new System.Drawing.Size(1000, 620);
            this.Name = "OdysseyPlaceableEditorForm";
            this.ShowInTaskbar = false;
            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Odyssey Desktop - Placeable Editor";

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();

            this.tlsEditor.ResumeLayout(false);
            this.tlsEditor.PerformLayout();

            this.pnlResource.ResumeLayout(false);
            this.pnlResource.PerformLayout();

            this.spcMain.Panel1.ResumeLayout(false);
            this.spcMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcMain)).EndInit();
            this.spcMain.ResumeLayout(false);

            this.spcWorkspace.Panel1.ResumeLayout(false);
            this.spcWorkspace.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcWorkspace)).EndInit();
            this.spcWorkspace.ResumeLayout(false);

            this.pnlOverview.ResumeLayout(false);
            this.pnlModelPreview.ResumeLayout(false);

            this.tabPlaceable.ResumeLayout(false);

            this.tpgGeneral.ResumeLayout(false);
            this.tpgAppearance.ResumeLayout(false);
            this.tpgInteraction.ResumeLayout(false);

            this.tpgInventory.ResumeLayout(false);
            this.tpgInventory.PerformLayout();

            this.tpgLocks.ResumeLayout(false);
            this.tpgTraps.ResumeLayout(false);
            this.tpgCombat.ResumeLayout(false);

            this.tpgScripts.ResumeLayout(false);
            this.tpgScripts.PerformLayout();

            this.tpgDescription.ResumeLayout(false);
            this.tpgAdvanced.ResumeLayout(false);
            this.tpgComments.ResumeLayout(false);

            this.grpIdentity.ResumeLayout(false);
            this.grpIdentity.PerformLayout();

            this.grpFlags.ResumeLayout(false);
            this.grpFlags.PerformLayout();

            this.grpTemplateInformation.ResumeLayout(false);

            ((System.ComponentModel.ISupportInitialize)(this.nudPaletteID)).EndInit();

            this.grpAppearanceConfiguration.ResumeLayout(false);
            this.grpAppearanceConfiguration.PerformLayout();

            this.grpAppearanceDetails.ResumeLayout(false);

            this.grpPreviewOptions.ResumeLayout(false);
            this.grpPreviewOptions.PerformLayout();

            this.grpConversation.ResumeLayout(false);
            this.grpConversation.PerformLayout();

            this.grpInteraction.ResumeLayout(false);

            this.tlsInventory.ResumeLayout(false);
            this.tlsInventory.PerformLayout();

            this.spcInventory.Panel1.ResumeLayout(false);
            this.spcInventory.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcInventory)).EndInit();
            this.spcInventory.ResumeLayout(false);

            this.pnlInventoryEditor.ResumeLayout(false);
            this.pnlInventoryEditor.PerformLayout();

            this.grpLockConfiguration.ResumeLayout(false);
            this.grpLockConfiguration.PerformLayout();
            this.grpLockInformation.ResumeLayout(false);

            ((System.ComponentModel.ISupportInitialize)(this.nudOpenLockDC)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCloseLockDC)).EndInit();

            this.grpTrapConfiguration.ResumeLayout(false);
            this.grpTrapConfiguration.PerformLayout();
            this.grpTrapInformation.ResumeLayout(false);

            ((System.ComponentModel.ISupportInitialize)(this.nudTrapDetectDC)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTrapDisarmDC)).EndInit();

            this.grpHitPoints.ResumeLayout(false);
            this.grpHitPoints.PerformLayout();
            this.grpCombatInformation.ResumeLayout(false);

            ((System.ComponentModel.ISupportInitialize)(this.nudHitPoints)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCurrentHitPoints)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudHardness)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFortitude)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudReflex)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudWill)).EndInit();

            this.tlsScripts.ResumeLayout(false);
            this.tlsScripts.PerformLayout();

            ((System.ComponentModel.ISupportInitialize)(this.dgvScripts)).EndInit();

            this.pnlScriptInformation.ResumeLayout(false);

            this.pnlDescription.ResumeLayout(false);
            this.pnlDescription.PerformLayout();

            this.tabDiagnostics.ResumeLayout(false);
            this.tpgValidation.ResumeLayout(false);
            this.tpgDependencies.ResumeLayout(false);
            this.tpgHistory.ResumeLayout(false);
            this.tpgOutput.ResumeLayout(false);

            this.cmsInventory.ResumeLayout(false);
            this.cmsScripts.ResumeLayout(false);
            this.cmsDependencies.ResumeLayout(false);

            this.stsEditor.ResumeLayout(false);
            this.stsEditor.PerformLayout();

            ((System.ComponentModel.ISupportInitialize)(this.erpEditor)).EndInit();

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;

        private System.Windows.Forms.ToolStrip tlsEditor;
        private System.Windows.Forms.ToolStripButton tsbNew;
        private System.Windows.Forms.ToolStripButton tsbOpen;
        private System.Windows.Forms.ToolStripButton tsbSave;
        private System.Windows.Forms.ToolStripButton tsbSaveAs;
        private System.Windows.Forms.ToolStripSeparator tlsSeparator1;
        private System.Windows.Forms.ToolStripButton tsbImport;
        private System.Windows.Forms.ToolStripButton tsbExport;
        private System.Windows.Forms.ToolStripSeparator tlsSeparator2;
        private System.Windows.Forms.ToolStripButton tsbUndo;
        private System.Windows.Forms.ToolStripButton tsbRedo;
        private System.Windows.Forms.ToolStripSeparator tlsSeparator3;
        private System.Windows.Forms.ToolStripButton tsbValidate;
        private System.Windows.Forms.ToolStripButton tsbPreview;

        private System.Windows.Forms.Panel pnlResource;
        private System.Windows.Forms.Label lblResource;
        private System.Windows.Forms.Label lblTargetGame;
        private System.Windows.Forms.ComboBox cboTargetGame;

        private System.Windows.Forms.SplitContainer spcMain;
        private System.Windows.Forms.SplitContainer spcWorkspace;

        private System.Windows.Forms.Label lblOverview;
        private System.Windows.Forms.Panel pnlOverview;
        private System.Windows.Forms.Panel pnlModelPreview;
        private System.Windows.Forms.Label lblModelPreview;
        private System.Windows.Forms.Label lblOverviewName;
        private System.Windows.Forms.Label lblOverviewTag;
        private System.Windows.Forms.Label lblOverviewAppearance;
        private System.Windows.Forms.Label lblOverviewInventory;
        private System.Windows.Forms.Label lblOverviewScripts;
        private System.Windows.Forms.Button btnRefreshPreview;

        private System.Windows.Forms.TabControl tabPlaceable;
        private System.Windows.Forms.TabPage tpgGeneral;
        private System.Windows.Forms.TabPage tpgAppearance;
        private System.Windows.Forms.TabPage tpgInteraction;
        private System.Windows.Forms.TabPage tpgInventory;
        private System.Windows.Forms.TabPage tpgLocks;
        private System.Windows.Forms.TabPage tpgTraps;
        private System.Windows.Forms.TabPage tpgCombat;
        private System.Windows.Forms.TabPage tpgScripts;
        private System.Windows.Forms.TabPage tpgDescription;
        private System.Windows.Forms.TabPage tpgAdvanced;
        private System.Windows.Forms.TabPage tpgComments;

        private System.Windows.Forms.GroupBox grpIdentity;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Button btnLocalisedName;
        private System.Windows.Forms.Label lblTag;
        private System.Windows.Forms.TextBox txtTag;
        private System.Windows.Forms.Label lblResRef;
        private System.Windows.Forms.TextBox txtResRef;
        private System.Windows.Forms.Label lblAppearance;
        private System.Windows.Forms.ComboBox cboAppearance;
        private System.Windows.Forms.Button btnBrowseAppearance;
        private System.Windows.Forms.Label lblFaction;
        private System.Windows.Forms.ComboBox cboFaction;
        private System.Windows.Forms.Label lblPaletteID;
        private System.Windows.Forms.NumericUpDown nudPaletteID;

        private System.Windows.Forms.GroupBox grpFlags;
        private System.Windows.Forms.CheckBox chkStatic;
        private System.Windows.Forms.CheckBox chkUseable;
        private System.Windows.Forms.CheckBox chkPlot;
        private System.Windows.Forms.CheckBox chkHasInventory;
        private System.Windows.Forms.CheckBox chkPartyInteract;
        private System.Windows.Forms.CheckBox chkInterruptable;

        private System.Windows.Forms.GroupBox grpTemplateInformation;
        private System.Windows.Forms.RichTextBox rtbTemplateInformation;

        private System.Windows.Forms.GroupBox grpAppearanceConfiguration;
        private System.Windows.Forms.Label lblAppearanceID;
        private System.Windows.Forms.TextBox txtAppearanceID;
        private System.Windows.Forms.Label lblAnimationState;
        private System.Windows.Forms.ComboBox cboAnimationState;
        private System.Windows.Forms.Label lblModelResource;
        private System.Windows.Forms.TextBox txtModelResource;
        private System.Windows.Forms.Button btnOpenModel;
        private System.Windows.Forms.Label lblSoundAppearance;
        private System.Windows.Forms.ComboBox cboSoundAppearance;
        private System.Windows.Forms.Button btnResolveAppearance;

        private System.Windows.Forms.GroupBox grpAppearanceDetails;
        private System.Windows.Forms.PropertyGrid prgAppearance;

        private System.Windows.Forms.GroupBox grpPreviewOptions;
        private System.Windows.Forms.CheckBox chkPreviewGrid;
        private System.Windows.Forms.CheckBox chkPreviewAxes;
        private System.Windows.Forms.CheckBox chkPreviewWireframe;
        private System.Windows.Forms.CheckBox chkPreviewTextures;
        private System.Windows.Forms.CheckBox chkPreviewBounds;
        private System.Windows.Forms.Button btnResetCamera;

        private System.Windows.Forms.GroupBox grpConversation;
        private System.Windows.Forms.Label lblConversation;
        private System.Windows.Forms.TextBox txtConversation;
        private System.Windows.Forms.Button btnBrowseConversation;
        private System.Windows.Forms.Button btnOpenConversation;
        private System.Windows.Forms.Label lblConversationInformation;

        private System.Windows.Forms.GroupBox grpInteraction;
        private System.Windows.Forms.PropertyGrid prgInteraction;

        private System.Windows.Forms.ToolStrip tlsInventory;
        private System.Windows.Forms.ToolStripButton tsbAddItem;
        private System.Windows.Forms.ToolStripButton tsbRemoveItem;
        private System.Windows.Forms.ToolStripButton tsbDuplicateItem;
        private System.Windows.Forms.ToolStripButton tsbOpenItem;
        private System.Windows.Forms.ToolStripButton tsbMoveItemUp;
        private System.Windows.Forms.ToolStripButton tsbMoveItemDown;
        private System.Windows.Forms.ToolStripButton tsbClearInventory;
        private System.Windows.Forms.ToolStripButton tsbValidateInventory;

        private System.Windows.Forms.SplitContainer spcInventory;
        private System.Windows.Forms.ListView lvwInventory;
        private System.Windows.Forms.ColumnHeader colInventoryIndex;
        private System.Windows.Forms.ColumnHeader colInventoryResRef;
        private System.Windows.Forms.ColumnHeader colInventoryName;
        private System.Windows.Forms.ColumnHeader colInventoryDroppable;
        private System.Windows.Forms.ColumnHeader colInventoryStatus;

        private System.Windows.Forms.Panel pnlInventoryEditor;
        private System.Windows.Forms.Label lblInventoryEditor;
        private System.Windows.Forms.Label lblItemResRef;
        private System.Windows.Forms.TextBox txtItemResRef;
        private System.Windows.Forms.Button btnBrowseItem;
        private System.Windows.Forms.Label lblItemName;
        private System.Windows.Forms.TextBox txtItemName;
        private System.Windows.Forms.CheckBox chkItemDroppable;
        private System.Windows.Forms.Button btnApplyInventoryItem;
        private System.Windows.Forms.Button btnRevertInventoryItem;
        private System.Windows.Forms.PropertyGrid prgInventoryItem;

        private System.Windows.Forms.GroupBox grpLockConfiguration;
        private System.Windows.Forms.CheckBox chkLockable;
        private System.Windows.Forms.CheckBox chkLocked;
        private System.Windows.Forms.CheckBox chkKeyRequired;
        private System.Windows.Forms.CheckBox chkAutoRemoveKey;
        private System.Windows.Forms.Label lblKeyName;
        private System.Windows.Forms.TextBox txtKeyName;
        private System.Windows.Forms.Button btnBrowseKey;
        private System.Windows.Forms.Label lblOpenLockDC;
        private System.Windows.Forms.NumericUpDown nudOpenLockDC;
        private System.Windows.Forms.Label lblCloseLockDC;
        private System.Windows.Forms.NumericUpDown nudCloseLockDC;

        private System.Windows.Forms.GroupBox grpLockInformation;
        private System.Windows.Forms.RichTextBox rtbLockInformation;

        private System.Windows.Forms.GroupBox grpTrapConfiguration;
        private System.Windows.Forms.CheckBox chkTrapFlag;
        private System.Windows.Forms.CheckBox chkTrapDetectable;
        private System.Windows.Forms.CheckBox chkTrapDisarmable;
        private System.Windows.Forms.CheckBox chkTrapOneShot;
        private System.Windows.Forms.Label lblTrapType;
        private System.Windows.Forms.ComboBox cboTrapType;
        private System.Windows.Forms.Label lblTrapDetectDC;
        private System.Windows.Forms.NumericUpDown nudTrapDetectDC;
        private System.Windows.Forms.Label lblTrapDisarmDC;
        private System.Windows.Forms.NumericUpDown nudTrapDisarmDC;

        private System.Windows.Forms.GroupBox grpTrapInformation;
        private System.Windows.Forms.RichTextBox rtbTrapInformation;

        private System.Windows.Forms.GroupBox grpHitPoints;
        private System.Windows.Forms.Label lblHitPoints;
        private System.Windows.Forms.NumericUpDown nudHitPoints;
        private System.Windows.Forms.Label lblCurrentHitPoints;
        private System.Windows.Forms.NumericUpDown nudCurrentHitPoints;
        private System.Windows.Forms.Label lblHardness;
        private System.Windows.Forms.NumericUpDown nudHardness;
        private System.Windows.Forms.Label lblFortitude;
        private System.Windows.Forms.NumericUpDown nudFortitude;
        private System.Windows.Forms.Label lblReflex;
        private System.Windows.Forms.NumericUpDown nudReflex;
        private System.Windows.Forms.Label lblWill;
        private System.Windows.Forms.NumericUpDown nudWill;

        private System.Windows.Forms.GroupBox grpCombatInformation;
        private System.Windows.Forms.PropertyGrid prgCombat;

        private System.Windows.Forms.ToolStrip tlsScripts;
        private System.Windows.Forms.ToolStripButton tsbAssignScript;
        private System.Windows.Forms.ToolStripButton tsbCreateScript;
        private System.Windows.Forms.ToolStripButton tsbEditScript;
        private System.Windows.Forms.ToolStripButton tsbClearScript;
        private System.Windows.Forms.ToolStripButton tsbValidateScripts;

        private System.Windows.Forms.DataGridView dgvScripts;
        private System.Windows.Forms.DataGridViewTextBoxColumn colScriptEvent;
        private System.Windows.Forms.DataGridViewTextBoxColumn colScriptField;
        private System.Windows.Forms.DataGridViewTextBoxColumn colScriptResRef;
        private System.Windows.Forms.DataGridViewTextBoxColumn colScriptStatus;

        private System.Windows.Forms.Panel pnlScriptInformation;
        private System.Windows.Forms.Label lblScriptInformation;
        private System.Windows.Forms.RichTextBox rtbScriptInformation;

        private System.Windows.Forms.Panel pnlDescription;
        private System.Windows.Forms.Label lblDescriptionStringRef;
        private System.Windows.Forms.TextBox txtDescriptionStringRef;
        private System.Windows.Forms.Button btnResolveDescription;
        private System.Windows.Forms.Button btnLocalisedDescription;
        private System.Windows.Forms.RichTextBox rtbDescription;

        private System.Windows.Forms.PropertyGrid prgAdvanced;
        private System.Windows.Forms.RichTextBox rtbComments;

        private System.Windows.Forms.TabControl tabDiagnostics;
        private System.Windows.Forms.TabPage tpgValidation;
        private System.Windows.Forms.TabPage tpgDependencies;
        private System.Windows.Forms.TabPage tpgHistory;
        private System.Windows.Forms.TabPage tpgOutput;

        private System.Windows.Forms.ListView lvwValidation;
        private System.Windows.Forms.ColumnHeader colValidationSeverity;
        private System.Windows.Forms.ColumnHeader colValidationCode;
        private System.Windows.Forms.ColumnHeader colValidationField;
        private System.Windows.Forms.ColumnHeader colValidationDescription;

        private System.Windows.Forms.ListView lvwDependencies;
        private System.Windows.Forms.ColumnHeader colDependencyResource;
        private System.Windows.Forms.ColumnHeader colDependencyType;
        private System.Windows.Forms.ColumnHeader colDependencySource;
        private System.Windows.Forms.ColumnHeader colDependencyStatus;

        private System.Windows.Forms.ListView lvwHistory;
        private System.Windows.Forms.ColumnHeader colHistoryTime;
        private System.Windows.Forms.ColumnHeader colHistoryField;
        private System.Windows.Forms.ColumnHeader colHistoryOriginal;
        private System.Windows.Forms.ColumnHeader colHistoryCurrent;

        private System.Windows.Forms.RichTextBox rtbOutput;

        private System.Windows.Forms.ContextMenuStrip cmsInventory;
        private System.Windows.Forms.ToolStripMenuItem mnuInventoryAdd;
        private System.Windows.Forms.ToolStripMenuItem mnuInventoryEdit;
        private System.Windows.Forms.ToolStripMenuItem mnuInventoryOpen;
        private System.Windows.Forms.ToolStripMenuItem mnuInventoryDuplicate;
        private System.Windows.Forms.ToolStripMenuItem mnuInventoryRemove;
        private System.Windows.Forms.ToolStripSeparator mnuInventorySeparator;
        private System.Windows.Forms.ToolStripMenuItem mnuInventoryMoveUp;
        private System.Windows.Forms.ToolStripMenuItem mnuInventoryMoveDown;

        private System.Windows.Forms.ContextMenuStrip cmsScripts;
        private System.Windows.Forms.ToolStripMenuItem mnuScriptAssign;
        private System.Windows.Forms.ToolStripMenuItem mnuScriptCreate;
        private System.Windows.Forms.ToolStripMenuItem mnuScriptEdit;
        private System.Windows.Forms.ToolStripMenuItem mnuScriptClear;
        private System.Windows.Forms.ToolStripMenuItem mnuScriptCopy;

        private System.Windows.Forms.ContextMenuStrip cmsDependencies;
        private System.Windows.Forms.ToolStripMenuItem mnuDependencyOpen;
        private System.Windows.Forms.ToolStripMenuItem mnuDependencyCopy;
        private System.Windows.Forms.ToolStripMenuItem mnuDependencyRefresh;

        private System.Windows.Forms.StatusStrip stsEditor;
        private System.Windows.Forms.ToolStripStatusLabel stlStatus;
        private System.Windows.Forms.ToolStripStatusLabel stlInventory;
        private System.Windows.Forms.ToolStripStatusLabel stlScripts;
        private System.Windows.Forms.ToolStripStatusLabel stlErrors;
        private System.Windows.Forms.ToolStripStatusLabel stlModified;
        private System.Windows.Forms.ToolStripProgressBar stpProgress;

        private System.Windows.Forms.OpenFileDialog ofdPlaceable;
        private System.Windows.Forms.SaveFileDialog sfdPlaceable;
        private System.Windows.Forms.OpenFileDialog ofdItem;
        private System.Windows.Forms.OpenFileDialog ofdConversation;
        private System.Windows.Forms.OpenFileDialog ofdScript;
        private System.Windows.Forms.SaveFileDialog sfdExport;

        private System.Windows.Forms.ToolTip ttpEditor;
        private System.Windows.Forms.ErrorProvider erpEditor;
    }
}