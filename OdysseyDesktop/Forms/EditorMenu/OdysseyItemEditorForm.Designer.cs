namespace OdysseyDesktop.Forms.EditorMenu
{
    partial class OdysseyItemEditorForm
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
            this.ofdItem = new System.Windows.Forms.OpenFileDialog();
            this.sfdItem = new System.Windows.Forms.SaveFileDialog();
            this.ofdImport = new System.Windows.Forms.OpenFileDialog();
            this.sfdExport = new System.Windows.Forms.SaveFileDialog();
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
            this.pnlOverview = new System.Windows.Forms.Panel();
            this.pnlModelPreview = new System.Windows.Forms.Panel();
            this.lblPreviewPlaceholder = new System.Windows.Forms.Label();
            this.picItemIcon = new System.Windows.Forms.PictureBox();
            this.lblItemName = new System.Windows.Forms.Label();
            this.lblItemTag = new System.Windows.Forms.Label();
            this.lblItemBaseType = new System.Windows.Forms.Label();
            this.lblItemCategory = new System.Windows.Forms.Label();
            this.lblItemCost = new System.Windows.Forms.Label();
            this.lblItemPropertyCount = new System.Windows.Forms.Label();
            this.btnRefreshPreview = new System.Windows.Forms.Button();
            this.lblOverview = new System.Windows.Forms.Label();
            this.tabItem = new System.Windows.Forms.TabControl();
            this.tpgGeneral = new System.Windows.Forms.TabPage();
            this.grpIdentity = new System.Windows.Forms.GroupBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.btnEditName = new System.Windows.Forms.Button();
            this.lblTag = new System.Windows.Forms.Label();
            this.txtTag = new System.Windows.Forms.TextBox();
            this.lblResRef = new System.Windows.Forms.Label();
            this.txtResRef = new System.Windows.Forms.TextBox();
            this.lblBaseItem = new System.Windows.Forms.Label();
            this.cboBaseItem = new System.Windows.Forms.ComboBox();
            this.btnBrowseBaseItem = new System.Windows.Forms.Button();
            this.lblStackSize = new System.Windows.Forms.Label();
            this.nudStackSize = new System.Windows.Forms.NumericUpDown();
            this.lblCharges = new System.Windows.Forms.Label();
            this.nudCharges = new System.Windows.Forms.NumericUpDown();
            this.lblCost = new System.Windows.Forms.Label();
            this.nudCost = new System.Windows.Forms.NumericUpDown();
            this.lblAdditionalCost = new System.Windows.Forms.Label();
            this.nudAdditionalCost = new System.Windows.Forms.NumericUpDown();
            this.grpFlags = new System.Windows.Forms.GroupBox();
            this.chkPlot = new System.Windows.Forms.CheckBox();
            this.chkIdentified = new System.Windows.Forms.CheckBox();
            this.chkStolen = new System.Windows.Forms.CheckBox();
            this.grpBaseItemInformation = new System.Windows.Forms.GroupBox();
            this.rtbBaseItemInformation = new System.Windows.Forms.RichTextBox();
            this.tpgStatistics = new System.Windows.Forms.TabPage();
            this.spcStatistics = new System.Windows.Forms.SplitContainer();
            this.prgBaseStatistics = new System.Windows.Forms.PropertyGrid();
            this.lblBaseStatistics = new System.Windows.Forms.Label();
            this.prgEffectiveStatistics = new System.Windows.Forms.PropertyGrid();
            this.lblEffectiveStatistics = new System.Windows.Forms.Label();
            this.tlsStatistics = new System.Windows.Forms.ToolStrip();
            this.tsbRefreshStatistics = new System.Windows.Forms.ToolStripButton();
            this.tsbOpenBaseItems = new System.Windows.Forms.ToolStripButton();
            this.tsbCopyStatistics = new System.Windows.Forms.ToolStripButton();
            this.tpgProperties = new System.Windows.Forms.TabPage();
            this.spcProperties = new System.Windows.Forms.SplitContainer();
            this.lvwProperties = new System.Windows.Forms.ListView();
            this.colPropertyIndex = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colPropertyType = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colPropertySubtype = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colPropertyValue = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colPropertyUpgrade = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cmsProperties = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuPropertyAdd = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPropertyEdit = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPropertyDuplicate = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPropertyRemove = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPropertySeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuPropertyMoveUp = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPropertyMoveDown = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPropertySeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuPropertyCopy = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPropertyPaste = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlPropertyEditor = new System.Windows.Forms.Panel();
            this.lblPropertyType = new System.Windows.Forms.Label();
            this.cboPropertyType = new System.Windows.Forms.ComboBox();
            this.lblPropertySubtype = new System.Windows.Forms.Label();
            this.cboPropertySubtype = new System.Windows.Forms.ComboBox();
            this.lblCostTable = new System.Windows.Forms.Label();
            this.cboCostTable = new System.Windows.Forms.ComboBox();
            this.lblCostValue = new System.Windows.Forms.Label();
            this.cboCostValue = new System.Windows.Forms.ComboBox();
            this.lblParameterTable = new System.Windows.Forms.Label();
            this.cboParameterTable = new System.Windows.Forms.ComboBox();
            this.lblParameterValue = new System.Windows.Forms.Label();
            this.cboParameterValue = new System.Windows.Forms.ComboBox();
            this.lblPropertyUpgrade = new System.Windows.Forms.Label();
            this.cboPropertyUpgrade = new System.Windows.Forms.ComboBox();
            this.lblPropertyChance = new System.Windows.Forms.Label();
            this.nudPropertyChance = new System.Windows.Forms.NumericUpDown();
            this.btnApplyProperty = new System.Windows.Forms.Button();
            this.btnRevertProperty = new System.Windows.Forms.Button();
            this.rtbPropertyDescription = new System.Windows.Forms.RichTextBox();
            this.lblPropertyEditor = new System.Windows.Forms.Label();
            this.tlsProperties = new System.Windows.Forms.ToolStrip();
            this.tsbAddProperty = new System.Windows.Forms.ToolStripButton();
            this.tsbRemoveProperty = new System.Windows.Forms.ToolStripButton();
            this.tsbDuplicateProperty = new System.Windows.Forms.ToolStripButton();
            this.tsbMovePropertyUp = new System.Windows.Forms.ToolStripButton();
            this.tsbMovePropertyDown = new System.Windows.Forms.ToolStripButton();
            this.tsbClearProperties = new System.Windows.Forms.ToolStripButton();
            this.tsbValidateProperties = new System.Windows.Forms.ToolStripButton();
            this.tpgAppearance = new System.Windows.Forms.TabPage();
            this.grpAppearance = new System.Windows.Forms.GroupBox();
            this.lblModelVariation = new System.Windows.Forms.Label();
            this.nudModelVariation = new System.Windows.Forms.NumericUpDown();
            this.lblTextureVariation = new System.Windows.Forms.Label();
            this.nudTextureVariation = new System.Windows.Forms.NumericUpDown();
            this.lblBodyVariation = new System.Windows.Forms.Label();
            this.nudBodyVariation = new System.Windows.Forms.NumericUpDown();
            this.lblPaletteID = new System.Windows.Forms.Label();
            this.nudPaletteID = new System.Windows.Forms.NumericUpDown();
            this.grpResolvedAppearance = new System.Windows.Forms.GroupBox();
            this.lblModelResource = new System.Windows.Forms.Label();
            this.txtModelResource = new System.Windows.Forms.TextBox();
            this.lblTextureResource = new System.Windows.Forms.Label();
            this.txtTextureResource = new System.Windows.Forms.TextBox();
            this.lblIconResource = new System.Windows.Forms.Label();
            this.txtIconResource = new System.Windows.Forms.TextBox();
            this.btnOpenModel = new System.Windows.Forms.Button();
            this.btnOpenTexture = new System.Windows.Forms.Button();
            this.btnOpenIcon = new System.Windows.Forms.Button();
            this.btnResolveAppearance = new System.Windows.Forms.Button();
            this.grpIconPreview = new System.Windows.Forms.GroupBox();
            this.picAppearanceIcon = new System.Windows.Forms.PictureBox();
            this.lblIconPreview = new System.Windows.Forms.Label();
            this.tpgUpgrades = new System.Windows.Forms.TabPage();
            this.grpUpgradeConfiguration = new System.Windows.Forms.GroupBox();
            this.lblUpgradeLevel = new System.Windows.Forms.Label();
            this.nudUpgradeLevel = new System.Windows.Forms.NumericUpDown();
            this.lblUpgradeType = new System.Windows.Forms.Label();
            this.cboUpgradeType = new System.Windows.Forms.ComboBox();
            this.lblUpgradeCompatibility = new System.Windows.Forms.Label();
            this.txtUpgradeCompatibility = new System.Windows.Forms.TextBox();
            this.grpUpgradeProperties = new System.Windows.Forms.GroupBox();
            this.lvwUpgradeProperties = new System.Windows.Forms.ListView();
            this.colUpgradeID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colUpgradeName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colUpgradeProperty = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colUpgradeStatus = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tlsUpgrades = new System.Windows.Forms.ToolStrip();
            this.tsbRefreshUpgrades = new System.Windows.Forms.ToolStripButton();
            this.tsbEditUpgradeProperty = new System.Windows.Forms.ToolStripButton();
            this.tsbValidateUpgrades = new System.Windows.Forms.ToolStripButton();
            this.grpUpgradeInformation = new System.Windows.Forms.GroupBox();
            this.rtbUpgradeInformation = new System.Windows.Forms.RichTextBox();
            this.tpgDescription = new System.Windows.Forms.TabPage();
            this.spcDescriptions = new System.Windows.Forms.SplitContainer();
            this.grpIdentifiedDescription = new System.Windows.Forms.GroupBox();
            this.rtbIdentifiedDescription = new System.Windows.Forms.RichTextBox();
            this.pnlIdentifiedString = new System.Windows.Forms.Panel();
            this.lblIdentifiedStringRef = new System.Windows.Forms.Label();
            this.txtIdentifiedStringRef = new System.Windows.Forms.TextBox();
            this.btnResolveIdentifiedString = new System.Windows.Forms.Button();
            this.btnEditIdentifiedStrings = new System.Windows.Forms.Button();
            this.grpUnidentifiedDescription = new System.Windows.Forms.GroupBox();
            this.rtbUnidentifiedDescription = new System.Windows.Forms.RichTextBox();
            this.pnlUnidentifiedString = new System.Windows.Forms.Panel();
            this.lblUnidentifiedStringRef = new System.Windows.Forms.Label();
            this.txtUnidentifiedStringRef = new System.Windows.Forms.TextBox();
            this.btnResolveUnidentifiedString = new System.Windows.Forms.Button();
            this.btnEditUnidentifiedStrings = new System.Windows.Forms.Button();
            this.tpgAdvanced = new System.Windows.Forms.TabPage();
            this.prgAdvanced = new System.Windows.Forms.PropertyGrid();
            this.tpgComments = new System.Windows.Forms.TabPage();
            this.rtbComments = new System.Windows.Forms.RichTextBox();
            this.tabDiagnostics = new System.Windows.Forms.TabControl();
            this.tpgValidation = new System.Windows.Forms.TabPage();
            this.lvwValidation = new System.Windows.Forms.ListView();
            this.colValidationSeverity = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colValidationCode = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colValidationField = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colValidationDescription = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tpgDependencies = new System.Windows.Forms.TabPage();
            this.lvwDependencies = new System.Windows.Forms.ListView();
            this.colDependencyResource = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colDependencyType = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colDependencySource = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colDependencyStatus = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cmsDependencies = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuDependencyOpen = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDependencyCopy = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDependencyRefresh = new System.Windows.Forms.ToolStripMenuItem();
            this.tpgHistory = new System.Windows.Forms.TabPage();
            this.lvwHistory = new System.Windows.Forms.ListView();
            this.colHistoryTime = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colHistoryField = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colHistoryOriginal = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colHistoryCurrent = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tpgOutput = new System.Windows.Forms.TabPage();
            this.rtbOutput = new System.Windows.Forms.RichTextBox();
            this.stsEditor = new System.Windows.Forms.StatusStrip();
            this.stlStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlBaseItem = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlProperties = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlCost = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlModified = new System.Windows.Forms.ToolStripStatusLabel();
            this.stpProgress = new System.Windows.Forms.ToolStripProgressBar();
            this.ttpEditor = new System.Windows.Forms.ToolTip(this.components);
            this.erpEditor = new System.Windows.Forms.ErrorProvider(this.components);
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
            ((System.ComponentModel.ISupportInitialize)(this.picItemIcon)).BeginInit();
            this.tabItem.SuspendLayout();
            this.tpgGeneral.SuspendLayout();
            this.grpIdentity.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudStackSize)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCharges)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCost)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAdditionalCost)).BeginInit();
            this.grpFlags.SuspendLayout();
            this.grpBaseItemInformation.SuspendLayout();
            this.tpgStatistics.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcStatistics)).BeginInit();
            this.spcStatistics.Panel1.SuspendLayout();
            this.spcStatistics.Panel2.SuspendLayout();
            this.spcStatistics.SuspendLayout();
            this.tlsStatistics.SuspendLayout();
            this.tpgProperties.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcProperties)).BeginInit();
            this.spcProperties.Panel1.SuspendLayout();
            this.spcProperties.Panel2.SuspendLayout();
            this.spcProperties.SuspendLayout();
            this.cmsProperties.SuspendLayout();
            this.pnlPropertyEditor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPropertyChance)).BeginInit();
            this.tlsProperties.SuspendLayout();
            this.tpgAppearance.SuspendLayout();
            this.grpAppearance.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudModelVariation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTextureVariation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudBodyVariation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPaletteID)).BeginInit();
            this.grpResolvedAppearance.SuspendLayout();
            this.grpIconPreview.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAppearanceIcon)).BeginInit();
            this.tpgUpgrades.SuspendLayout();
            this.grpUpgradeConfiguration.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudUpgradeLevel)).BeginInit();
            this.grpUpgradeProperties.SuspendLayout();
            this.tlsUpgrades.SuspendLayout();
            this.grpUpgradeInformation.SuspendLayout();
            this.tpgDescription.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcDescriptions)).BeginInit();
            this.spcDescriptions.Panel1.SuspendLayout();
            this.spcDescriptions.Panel2.SuspendLayout();
            this.spcDescriptions.SuspendLayout();
            this.grpIdentifiedDescription.SuspendLayout();
            this.pnlIdentifiedString.SuspendLayout();
            this.grpUnidentifiedDescription.SuspendLayout();
            this.pnlUnidentifiedString.SuspendLayout();
            this.tpgAdvanced.SuspendLayout();
            this.tpgComments.SuspendLayout();
            this.tabDiagnostics.SuspendLayout();
            this.tpgValidation.SuspendLayout();
            this.tpgDependencies.SuspendLayout();
            this.cmsDependencies.SuspendLayout();
            this.tpgHistory.SuspendLayout();
            this.tpgOutput.SuspendLayout();
            this.stsEditor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.erpEditor)).BeginInit();
            this.SuspendLayout();
            // 
            // ofdItem
            // 
            this.ofdItem.Filter = "Item Templates (*.uti)|*.uti|All Files (*.*)|*.*";
            this.ofdItem.RestoreDirectory = true;
            this.ofdItem.Title = "Open Item Template";
            // 
            // sfdItem
            // 
            this.sfdItem.DefaultExt = "uti";
            this.sfdItem.Filter = "Item Templates (*.uti)|*.uti";
            this.sfdItem.RestoreDirectory = true;
            this.sfdItem.Title = "Save Item Template";
            // 
            // ofdImport
            // 
            this.ofdImport.Filter = "Item Templates (*.uti)|*.uti|All Files (*.*)|*.*";
            this.ofdImport.RestoreDirectory = true;
            this.ofdImport.Title = "Import Item Resource";
            // 
            // sfdExport
            // 
            this.sfdExport.DefaultExt = "uti";
            this.sfdExport.Filter = "Item Templates (*.uti)|*.uti|XML Documents (*.xml)|*.xml|Text Documents (*.txt)|*" +
    ".txt";
            this.sfdExport.RestoreDirectory = true;
            this.sfdExport.Title = "Export Item Resource";
            // 
            // tlsEditor
            // 
            this.tlsEditor.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsEditor.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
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
            this.tsbPreview});
            this.tlsEditor.Location = new System.Drawing.Point(0, 0);
            this.tlsEditor.Name = "tlsEditor";
            this.tlsEditor.Size = new System.Drawing.Size(1196, 25);
            this.tlsEditor.TabIndex = 4;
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
            // tlsSeparator1
            // 
            this.tlsSeparator1.Name = "tlsSeparator1";
            this.tlsSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // tsbImport
            // 
            this.tsbImport.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbImport.Name = "tsbImport";
            this.tsbImport.Size = new System.Drawing.Size(47, 22);
            this.tsbImport.Text = "Import";
            // 
            // tsbExport
            // 
            this.tsbExport.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbExport.Name = "tsbExport";
            this.tsbExport.Size = new System.Drawing.Size(45, 22);
            this.tsbExport.Text = "Export";
            // 
            // tlsSeparator2
            // 
            this.tlsSeparator2.Name = "tlsSeparator2";
            this.tlsSeparator2.Size = new System.Drawing.Size(6, 25);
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
            // tlsSeparator3
            // 
            this.tlsSeparator3.Name = "tlsSeparator3";
            this.tlsSeparator3.Size = new System.Drawing.Size(6, 25);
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
            // pnlResource
            // 
            this.pnlResource.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlResource.BackColor = System.Drawing.Color.White;
            this.pnlResource.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlResource.Controls.Add(this.lblResource);
            this.pnlResource.Controls.Add(this.lblTargetGame);
            this.pnlResource.Controls.Add(this.cboTargetGame);
            this.pnlResource.Location = new System.Drawing.Point(8, 34);
            this.pnlResource.Name = "pnlResource";
            this.pnlResource.Size = new System.Drawing.Size(1180, 40);
            this.pnlResource.TabIndex = 3;
            // 
            // lblResource
            // 
            this.lblResource.AutoEllipsis = true;
            this.lblResource.Location = new System.Drawing.Point(10, 11);
            this.lblResource.Name = "lblResource";
            this.lblResource.Size = new System.Drawing.Size(420, 18);
            this.lblResource.TabIndex = 0;
            this.lblResource.Text = "Resource: No item loaded";
            // 
            // lblTargetGame
            // 
            this.lblTargetGame.AutoSize = true;
            this.lblTargetGame.Location = new System.Drawing.Point(450, 12);
            this.lblTargetGame.Name = "lblTargetGame";
            this.lblTargetGame.Size = new System.Drawing.Size(72, 13);
            this.lblTargetGame.TabIndex = 1;
            this.lblTargetGame.Text = "Target Game:";
            // 
            // cboTargetGame
            // 
            this.cboTargetGame.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTargetGame.Items.AddRange(new object[] {
            "Automatic / Unspecified",
            "Knights of the Old Republic",
            "Knights of the Old Republic II"});
            this.cboTargetGame.Location = new System.Drawing.Point(535, 8);
            this.cboTargetGame.Name = "cboTargetGame";
            this.cboTargetGame.Size = new System.Drawing.Size(260, 21);
            this.cboTargetGame.TabIndex = 2;
            // 
            // spcMain
            // 
            this.spcMain.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.spcMain.Location = new System.Drawing.Point(8, 82);
            this.spcMain.Name = "spcMain";
            this.spcMain.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // spcMain.Panel1
            // 
            this.spcMain.Panel1.Controls.Add(this.spcWorkspace);
            this.spcMain.Panel1MinSize = 240;
            // 
            // spcMain.Panel2
            // 
            this.spcMain.Panel2.Controls.Add(this.tabDiagnostics);
            this.spcMain.Panel2MinSize = 90;
            this.spcMain.Size = new System.Drawing.Size(1180, 608);
            this.spcMain.SplitterDistance = 440;
            this.spcMain.SplitterWidth = 6;
            this.spcMain.TabIndex = 2;
            // 
            // spcWorkspace
            // 
            this.spcWorkspace.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spcWorkspace.Location = new System.Drawing.Point(0, 0);
            this.spcWorkspace.Name = "spcWorkspace";
            // 
            // spcWorkspace.Panel1
            // 
            this.spcWorkspace.Panel1.Controls.Add(this.pnlOverview);
            this.spcWorkspace.Panel1.Controls.Add(this.lblOverview);
            this.spcWorkspace.Panel1MinSize = 180;
            // 
            // spcWorkspace.Panel2
            // 
            this.spcWorkspace.Panel2.Controls.Add(this.tabItem);
            this.spcWorkspace.Panel2MinSize = 540;
            this.spcWorkspace.Size = new System.Drawing.Size(1180, 440);
            this.spcWorkspace.SplitterDistance = 223;
            this.spcWorkspace.SplitterWidth = 6;
            this.spcWorkspace.TabIndex = 0;
            // 
            // pnlOverview
            // 
            this.pnlOverview.AutoScroll = true;
            this.pnlOverview.AutoScrollMinSize = new System.Drawing.Size(220, 410);
            this.pnlOverview.Controls.Add(this.pnlModelPreview);
            this.pnlOverview.Controls.Add(this.picItemIcon);
            this.pnlOverview.Controls.Add(this.lblItemName);
            this.pnlOverview.Controls.Add(this.lblItemTag);
            this.pnlOverview.Controls.Add(this.lblItemBaseType);
            this.pnlOverview.Controls.Add(this.lblItemCategory);
            this.pnlOverview.Controls.Add(this.lblItemCost);
            this.pnlOverview.Controls.Add(this.lblItemPropertyCount);
            this.pnlOverview.Controls.Add(this.btnRefreshPreview);
            this.pnlOverview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlOverview.Location = new System.Drawing.Point(0, 24);
            this.pnlOverview.Name = "pnlOverview";
            this.pnlOverview.Size = new System.Drawing.Size(223, 416);
            this.pnlOverview.TabIndex = 0;
            // 
            // pnlModelPreview
            // 
            this.pnlModelPreview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(32)))), ((int)(((byte)(35)))));
            this.pnlModelPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlModelPreview.Controls.Add(this.lblPreviewPlaceholder);
            this.pnlModelPreview.Location = new System.Drawing.Point(8, 8);
            this.pnlModelPreview.Name = "pnlModelPreview";
            this.pnlModelPreview.Size = new System.Drawing.Size(208, 190);
            this.pnlModelPreview.TabIndex = 0;
            // 
            // lblPreviewPlaceholder
            // 
            this.lblPreviewPlaceholder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPreviewPlaceholder.ForeColor = System.Drawing.Color.Silver;
            this.lblPreviewPlaceholder.Location = new System.Drawing.Point(0, 0);
            this.lblPreviewPlaceholder.Name = "lblPreviewPlaceholder";
            this.lblPreviewPlaceholder.Size = new System.Drawing.Size(206, 188);
            this.lblPreviewPlaceholder.TabIndex = 0;
            this.lblPreviewPlaceholder.Text = "Item Model Preview\r\n\r\nNo model loaded";
            this.lblPreviewPlaceholder.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // picItemIcon
            // 
            this.picItemIcon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.picItemIcon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picItemIcon.Location = new System.Drawing.Point(8, 206);
            this.picItemIcon.Name = "picItemIcon";
            this.picItemIcon.Size = new System.Drawing.Size(64, 64);
            this.picItemIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picItemIcon.TabIndex = 1;
            this.picItemIcon.TabStop = false;
            // 
            // lblItemName
            // 
            this.lblItemName.AutoEllipsis = true;
            this.lblItemName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblItemName.Location = new System.Drawing.Point(80, 208);
            this.lblItemName.Name = "lblItemName";
            this.lblItemName.Size = new System.Drawing.Size(136, 32);
            this.lblItemName.TabIndex = 2;
            this.lblItemName.Text = "No item loaded";
            // 
            // lblItemTag
            // 
            this.lblItemTag.AutoEllipsis = true;
            this.lblItemTag.Location = new System.Drawing.Point(80, 244);
            this.lblItemTag.Name = "lblItemTag";
            this.lblItemTag.Size = new System.Drawing.Size(136, 24);
            this.lblItemTag.TabIndex = 3;
            this.lblItemTag.Text = "Tag: --";
            // 
            // lblItemBaseType
            // 
            this.lblItemBaseType.AutoEllipsis = true;
            this.lblItemBaseType.Location = new System.Drawing.Point(8, 280);
            this.lblItemBaseType.Name = "lblItemBaseType";
            this.lblItemBaseType.Size = new System.Drawing.Size(208, 20);
            this.lblItemBaseType.TabIndex = 4;
            this.lblItemBaseType.Text = "Base Item: --";
            // 
            // lblItemCategory
            // 
            this.lblItemCategory.AutoEllipsis = true;
            this.lblItemCategory.Location = new System.Drawing.Point(8, 302);
            this.lblItemCategory.Name = "lblItemCategory";
            this.lblItemCategory.Size = new System.Drawing.Size(208, 20);
            this.lblItemCategory.TabIndex = 5;
            this.lblItemCategory.Text = "Category: --";
            // 
            // lblItemCost
            // 
            this.lblItemCost.Location = new System.Drawing.Point(8, 324);
            this.lblItemCost.Name = "lblItemCost";
            this.lblItemCost.Size = new System.Drawing.Size(208, 20);
            this.lblItemCost.TabIndex = 6;
            this.lblItemCost.Text = "Cost: --";
            // 
            // lblItemPropertyCount
            // 
            this.lblItemPropertyCount.Location = new System.Drawing.Point(8, 346);
            this.lblItemPropertyCount.Name = "lblItemPropertyCount";
            this.lblItemPropertyCount.Size = new System.Drawing.Size(208, 20);
            this.lblItemPropertyCount.TabIndex = 7;
            this.lblItemPropertyCount.Text = "Properties: 0";
            // 
            // btnRefreshPreview
            // 
            this.btnRefreshPreview.Location = new System.Drawing.Point(8, 374);
            this.btnRefreshPreview.Name = "btnRefreshPreview";
            this.btnRefreshPreview.Size = new System.Drawing.Size(208, 28);
            this.btnRefreshPreview.TabIndex = 8;
            this.btnRefreshPreview.Text = "Refresh Item Preview";
            this.btnRefreshPreview.UseVisualStyleBackColor = true;
            // 
            // lblOverview
            // 
            this.lblOverview.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblOverview.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblOverview.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblOverview.Location = new System.Drawing.Point(0, 0);
            this.lblOverview.Name = "lblOverview";
            this.lblOverview.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.lblOverview.Size = new System.Drawing.Size(223, 24);
            this.lblOverview.TabIndex = 1;
            this.lblOverview.Text = "Item Overview";
            this.lblOverview.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tabItem
            // 
            this.tabItem.Controls.Add(this.tpgGeneral);
            this.tabItem.Controls.Add(this.tpgStatistics);
            this.tabItem.Controls.Add(this.tpgProperties);
            this.tabItem.Controls.Add(this.tpgAppearance);
            this.tabItem.Controls.Add(this.tpgUpgrades);
            this.tabItem.Controls.Add(this.tpgDescription);
            this.tabItem.Controls.Add(this.tpgAdvanced);
            this.tabItem.Controls.Add(this.tpgComments);
            this.tabItem.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabItem.Location = new System.Drawing.Point(0, 0);
            this.tabItem.Multiline = true;
            this.tabItem.Name = "tabItem";
            this.tabItem.SelectedIndex = 0;
            this.tabItem.Size = new System.Drawing.Size(951, 440);
            this.tabItem.TabIndex = 0;
            // 
            // tpgGeneral
            // 
            this.tpgGeneral.AutoScroll = true;
            this.tpgGeneral.AutoScrollMinSize = new System.Drawing.Size(760, 390);
            this.tpgGeneral.Controls.Add(this.grpIdentity);
            this.tpgGeneral.Controls.Add(this.grpFlags);
            this.tpgGeneral.Controls.Add(this.grpBaseItemInformation);
            this.tpgGeneral.Location = new System.Drawing.Point(4, 22);
            this.tpgGeneral.Name = "tpgGeneral";
            this.tpgGeneral.Size = new System.Drawing.Size(943, 414);
            this.tpgGeneral.TabIndex = 0;
            this.tpgGeneral.Text = "General";
            this.tpgGeneral.UseVisualStyleBackColor = true;
            // 
            // grpIdentity
            // 
            this.grpIdentity.Controls.Add(this.lblName);
            this.grpIdentity.Controls.Add(this.txtName);
            this.grpIdentity.Controls.Add(this.btnEditName);
            this.grpIdentity.Controls.Add(this.lblTag);
            this.grpIdentity.Controls.Add(this.txtTag);
            this.grpIdentity.Controls.Add(this.lblResRef);
            this.grpIdentity.Controls.Add(this.txtResRef);
            this.grpIdentity.Controls.Add(this.lblBaseItem);
            this.grpIdentity.Controls.Add(this.cboBaseItem);
            this.grpIdentity.Controls.Add(this.btnBrowseBaseItem);
            this.grpIdentity.Controls.Add(this.lblStackSize);
            this.grpIdentity.Controls.Add(this.nudStackSize);
            this.grpIdentity.Controls.Add(this.lblCharges);
            this.grpIdentity.Controls.Add(this.nudCharges);
            this.grpIdentity.Controls.Add(this.lblCost);
            this.grpIdentity.Controls.Add(this.nudCost);
            this.grpIdentity.Controls.Add(this.lblAdditionalCost);
            this.grpIdentity.Controls.Add(this.nudAdditionalCost);
            this.grpIdentity.Location = new System.Drawing.Point(8, 8);
            this.grpIdentity.Name = "grpIdentity";
            this.grpIdentity.Size = new System.Drawing.Size(450, 266);
            this.grpIdentity.TabIndex = 0;
            this.grpIdentity.TabStop = false;
            this.grpIdentity.Text = "Item Identity";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(12, 25);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(61, 13);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "Item Name:";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(140, 22);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(254, 20);
            this.txtName.TabIndex = 1;
            // 
            // btnEditName
            // 
            this.btnEditName.Location = new System.Drawing.Point(400, 20);
            this.btnEditName.Name = "btnEditName";
            this.btnEditName.Size = new System.Drawing.Size(36, 24);
            this.btnEditName.TabIndex = 2;
            this.btnEditName.Text = "...";
            this.ttpEditor.SetToolTip(this.btnEditName, "Edit the item\'s localised name.");
            this.btnEditName.UseVisualStyleBackColor = true;
            // 
            // lblTag
            // 
            this.lblTag.AutoSize = true;
            this.lblTag.Location = new System.Drawing.Point(12, 55);
            this.lblTag.Name = "lblTag";
            this.lblTag.Size = new System.Drawing.Size(29, 13);
            this.lblTag.TabIndex = 3;
            this.lblTag.Text = "Tag:";
            // 
            // txtTag
            // 
            this.txtTag.Location = new System.Drawing.Point(140, 52);
            this.txtTag.Name = "txtTag";
            this.txtTag.Size = new System.Drawing.Size(296, 20);
            this.txtTag.TabIndex = 4;
            this.ttpEditor.SetToolTip(this.txtTag, "Tag used to identify the item within game scripts.");
            // 
            // lblResRef
            // 
            this.lblResRef.AutoSize = true;
            this.lblResRef.Location = new System.Drawing.Point(12, 85);
            this.lblResRef.Name = "lblResRef";
            this.lblResRef.Size = new System.Drawing.Size(93, 13);
            this.lblResRef.TabIndex = 5;
            this.lblResRef.Text = "Template ResRef:";
            // 
            // txtResRef
            // 
            this.txtResRef.Location = new System.Drawing.Point(140, 82);
            this.txtResRef.MaxLength = 16;
            this.txtResRef.Name = "txtResRef";
            this.txtResRef.Size = new System.Drawing.Size(296, 20);
            this.txtResRef.TabIndex = 6;
            this.ttpEditor.SetToolTip(this.txtResRef, "Item template resource reference. Maximum 16 characters.");
            // 
            // lblBaseItem
            // 
            this.lblBaseItem.AutoSize = true;
            this.lblBaseItem.Location = new System.Drawing.Point(12, 115);
            this.lblBaseItem.Name = "lblBaseItem";
            this.lblBaseItem.Size = new System.Drawing.Size(57, 13);
            this.lblBaseItem.TabIndex = 7;
            this.lblBaseItem.Text = "Base Item:";
            // 
            // cboBaseItem
            // 
            this.cboBaseItem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBaseItem.Location = new System.Drawing.Point(140, 112);
            this.cboBaseItem.Name = "cboBaseItem";
            this.cboBaseItem.Size = new System.Drawing.Size(254, 21);
            this.cboBaseItem.TabIndex = 8;
            this.ttpEditor.SetToolTip(this.cboBaseItem, "Select the base item definition from baseitems.2da.");
            // 
            // btnBrowseBaseItem
            // 
            this.btnBrowseBaseItem.Location = new System.Drawing.Point(400, 110);
            this.btnBrowseBaseItem.Name = "btnBrowseBaseItem";
            this.btnBrowseBaseItem.Size = new System.Drawing.Size(36, 24);
            this.btnBrowseBaseItem.TabIndex = 9;
            this.btnBrowseBaseItem.Text = "...";
            this.ttpEditor.SetToolTip(this.btnBrowseBaseItem, "Browse the available base item definitions.");
            this.btnBrowseBaseItem.UseVisualStyleBackColor = true;
            // 
            // lblStackSize
            // 
            this.lblStackSize.AutoSize = true;
            this.lblStackSize.Location = new System.Drawing.Point(12, 145);
            this.lblStackSize.Name = "lblStackSize";
            this.lblStackSize.Size = new System.Drawing.Size(61, 13);
            this.lblStackSize.TabIndex = 10;
            this.lblStackSize.Text = "Stack Size:";
            // 
            // nudStackSize
            // 
            this.nudStackSize.Location = new System.Drawing.Point(140, 142);
            this.nudStackSize.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.nudStackSize.Name = "nudStackSize";
            this.nudStackSize.Size = new System.Drawing.Size(150, 20);
            this.nudStackSize.TabIndex = 11;
            this.ttpEditor.SetToolTip(this.nudStackSize, "Number of items contained within the template stack.");
            this.nudStackSize.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblCharges
            // 
            this.lblCharges.AutoSize = true;
            this.lblCharges.Location = new System.Drawing.Point(12, 175);
            this.lblCharges.Name = "lblCharges";
            this.lblCharges.Size = new System.Drawing.Size(49, 13);
            this.lblCharges.TabIndex = 12;
            this.lblCharges.Text = "Charges:";
            // 
            // nudCharges
            // 
            this.nudCharges.Location = new System.Drawing.Point(140, 172);
            this.nudCharges.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.nudCharges.Name = "nudCharges";
            this.nudCharges.Size = new System.Drawing.Size(150, 20);
            this.nudCharges.TabIndex = 13;
            this.ttpEditor.SetToolTip(this.nudCharges, "Number of charges associated with the item.");
            // 
            // lblCost
            // 
            this.lblCost.AutoSize = true;
            this.lblCost.Location = new System.Drawing.Point(12, 205);
            this.lblCost.Name = "lblCost";
            this.lblCost.Size = new System.Drawing.Size(31, 13);
            this.lblCost.TabIndex = 14;
            this.lblCost.Text = "Cost:";
            // 
            // nudCost
            // 
            this.nudCost.Location = new System.Drawing.Point(140, 202);
            this.nudCost.Maximum = new decimal(new int[] {
            -1,
            0,
            0,
            0});
            this.nudCost.Name = "nudCost";
            this.nudCost.Size = new System.Drawing.Size(150, 20);
            this.nudCost.TabIndex = 15;
            this.nudCost.ThousandsSeparator = true;
            this.ttpEditor.SetToolTip(this.nudCost, "Stored item cost.");
            // 
            // lblAdditionalCost
            // 
            this.lblAdditionalCost.AutoSize = true;
            this.lblAdditionalCost.Location = new System.Drawing.Point(12, 235);
            this.lblAdditionalCost.Name = "lblAdditionalCost";
            this.lblAdditionalCost.Size = new System.Drawing.Size(80, 13);
            this.lblAdditionalCost.TabIndex = 16;
            this.lblAdditionalCost.Text = "Additional Cost:";
            // 
            // nudAdditionalCost
            // 
            this.nudAdditionalCost.Location = new System.Drawing.Point(140, 232);
            this.nudAdditionalCost.Maximum = new decimal(new int[] {
            -1,
            0,
            0,
            0});
            this.nudAdditionalCost.Name = "nudAdditionalCost";
            this.nudAdditionalCost.Size = new System.Drawing.Size(150, 20);
            this.nudAdditionalCost.TabIndex = 17;
            this.nudAdditionalCost.ThousandsSeparator = true;
            this.ttpEditor.SetToolTip(this.nudAdditionalCost, "Additional cost associated with the item.");
            // 
            // grpFlags
            // 
            this.grpFlags.Controls.Add(this.chkPlot);
            this.grpFlags.Controls.Add(this.chkIdentified);
            this.grpFlags.Controls.Add(this.chkStolen);
            this.grpFlags.Location = new System.Drawing.Point(466, 8);
            this.grpFlags.Name = "grpFlags";
            this.grpFlags.Size = new System.Drawing.Size(286, 266);
            this.grpFlags.TabIndex = 1;
            this.grpFlags.TabStop = false;
            this.grpFlags.Text = "Item Flags";
            // 
            // chkPlot
            // 
            this.chkPlot.AutoSize = true;
            this.chkPlot.Location = new System.Drawing.Point(12, 24);
            this.chkPlot.Name = "chkPlot";
            this.chkPlot.Size = new System.Drawing.Size(67, 17);
            this.chkPlot.TabIndex = 0;
            this.chkPlot.Text = "Plot Item";
            this.chkPlot.UseVisualStyleBackColor = true;
            // 
            // chkIdentified
            // 
            this.chkIdentified.AutoSize = true;
            this.chkIdentified.Location = new System.Drawing.Point(12, 54);
            this.chkIdentified.Name = "chkIdentified";
            this.chkIdentified.Size = new System.Drawing.Size(69, 17);
            this.chkIdentified.TabIndex = 1;
            this.chkIdentified.Text = "Identified";
            this.chkIdentified.UseVisualStyleBackColor = true;
            // 
            // chkStolen
            // 
            this.chkStolen.AutoSize = true;
            this.chkStolen.Location = new System.Drawing.Point(12, 84);
            this.chkStolen.Name = "chkStolen";
            this.chkStolen.Size = new System.Drawing.Size(56, 17);
            this.chkStolen.TabIndex = 2;
            this.chkStolen.Text = "Stolen";
            this.chkStolen.UseVisualStyleBackColor = true;
            // 
            // grpBaseItemInformation
            // 
            this.grpBaseItemInformation.Controls.Add(this.rtbBaseItemInformation);
            this.grpBaseItemInformation.Location = new System.Drawing.Point(8, 282);
            this.grpBaseItemInformation.Name = "grpBaseItemInformation";
            this.grpBaseItemInformation.Size = new System.Drawing.Size(744, 100);
            this.grpBaseItemInformation.TabIndex = 2;
            this.grpBaseItemInformation.TabStop = false;
            this.grpBaseItemInformation.Text = "Base Item Information";
            // 
            // rtbBaseItemInformation
            // 
            this.rtbBaseItemInformation.BackColor = System.Drawing.Color.White;
            this.rtbBaseItemInformation.DetectUrls = false;
            this.rtbBaseItemInformation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbBaseItemInformation.Location = new System.Drawing.Point(3, 16);
            this.rtbBaseItemInformation.Name = "rtbBaseItemInformation";
            this.rtbBaseItemInformation.ReadOnly = true;
            this.rtbBaseItemInformation.Size = new System.Drawing.Size(738, 81);
            this.rtbBaseItemInformation.TabIndex = 0;
            this.rtbBaseItemInformation.Text = "Select a base item to display inherited statistics, equipment restrictions and re" +
    "source information.";
            // 
            // tpgStatistics
            // 
            this.tpgStatistics.Controls.Add(this.spcStatistics);
            this.tpgStatistics.Controls.Add(this.tlsStatistics);
            this.tpgStatistics.Location = new System.Drawing.Point(4, 22);
            this.tpgStatistics.Name = "tpgStatistics";
            this.tpgStatistics.Size = new System.Drawing.Size(910, 414);
            this.tpgStatistics.TabIndex = 1;
            this.tpgStatistics.Text = "Statistics";
            this.tpgStatistics.UseVisualStyleBackColor = true;
            // 
            // spcStatistics
            // 
            this.spcStatistics.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spcStatistics.Location = new System.Drawing.Point(0, 25);
            this.spcStatistics.Name = "spcStatistics";
            // 
            // spcStatistics.Panel1
            // 
            this.spcStatistics.Panel1.Controls.Add(this.prgBaseStatistics);
            this.spcStatistics.Panel1.Controls.Add(this.lblBaseStatistics);
            this.spcStatistics.Panel1MinSize = 180;
            // 
            // spcStatistics.Panel2
            // 
            this.spcStatistics.Panel2.Controls.Add(this.prgEffectiveStatistics);
            this.spcStatistics.Panel2.Controls.Add(this.lblEffectiveStatistics);
            this.spcStatistics.Panel2MinSize = 180;
            this.spcStatistics.Size = new System.Drawing.Size(910, 389);
            this.spcStatistics.SplitterDistance = 450;
            this.spcStatistics.SplitterWidth = 6;
            this.spcStatistics.TabIndex = 0;
            // 
            // prgBaseStatistics
            // 
            this.prgBaseStatistics.Dock = System.Windows.Forms.DockStyle.Fill;
            this.prgBaseStatistics.Location = new System.Drawing.Point(0, 24);
            this.prgBaseStatistics.Name = "prgBaseStatistics";
            this.prgBaseStatistics.PropertySort = System.Windows.Forms.PropertySort.Categorized;
            this.prgBaseStatistics.Size = new System.Drawing.Size(450, 365);
            this.prgBaseStatistics.TabIndex = 0;
            // 
            // lblBaseStatistics
            // 
            this.lblBaseStatistics.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblBaseStatistics.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBaseStatistics.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblBaseStatistics.Location = new System.Drawing.Point(0, 0);
            this.lblBaseStatistics.Name = "lblBaseStatistics";
            this.lblBaseStatistics.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.lblBaseStatistics.Size = new System.Drawing.Size(450, 24);
            this.lblBaseStatistics.TabIndex = 1;
            this.lblBaseStatistics.Text = "Inherited Base Item Statistics";
            this.lblBaseStatistics.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // prgEffectiveStatistics
            // 
            this.prgEffectiveStatistics.Dock = System.Windows.Forms.DockStyle.Fill;
            this.prgEffectiveStatistics.Location = new System.Drawing.Point(0, 24);
            this.prgEffectiveStatistics.Name = "prgEffectiveStatistics";
            this.prgEffectiveStatistics.PropertySort = System.Windows.Forms.PropertySort.Categorized;
            this.prgEffectiveStatistics.Size = new System.Drawing.Size(454, 365);
            this.prgEffectiveStatistics.TabIndex = 0;
            // 
            // lblEffectiveStatistics
            // 
            this.lblEffectiveStatistics.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblEffectiveStatistics.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblEffectiveStatistics.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblEffectiveStatistics.Location = new System.Drawing.Point(0, 0);
            this.lblEffectiveStatistics.Name = "lblEffectiveStatistics";
            this.lblEffectiveStatistics.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.lblEffectiveStatistics.Size = new System.Drawing.Size(454, 24);
            this.lblEffectiveStatistics.TabIndex = 1;
            this.lblEffectiveStatistics.Text = "Derived Item Statistics";
            this.lblEffectiveStatistics.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tlsStatistics
            // 
            this.tlsStatistics.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsStatistics.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbRefreshStatistics,
            this.tsbOpenBaseItems,
            this.tsbCopyStatistics});
            this.tlsStatistics.Location = new System.Drawing.Point(0, 0);
            this.tlsStatistics.Name = "tlsStatistics";
            this.tlsStatistics.Size = new System.Drawing.Size(910, 25);
            this.tlsStatistics.TabIndex = 1;
            // 
            // tsbRefreshStatistics
            // 
            this.tsbRefreshStatistics.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRefreshStatistics.Name = "tsbRefreshStatistics";
            this.tsbRefreshStatistics.Size = new System.Drawing.Size(99, 22);
            this.tsbRefreshStatistics.Text = "Refresh Statistics";
            // 
            // tsbOpenBaseItems
            // 
            this.tsbOpenBaseItems.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbOpenBaseItems.Name = "tsbOpenBaseItems";
            this.tsbOpenBaseItems.Size = new System.Drawing.Size(118, 22);
            this.tsbOpenBaseItems.Text = "Open baseitems.2da";
            // 
            // tsbCopyStatistics
            // 
            this.tsbCopyStatistics.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbCopyStatistics.Name = "tsbCopyStatistics";
            this.tsbCopyStatistics.Size = new System.Drawing.Size(88, 22);
            this.tsbCopyStatistics.Text = "Copy Statistics";
            // 
            // tpgProperties
            // 
            this.tpgProperties.Controls.Add(this.spcProperties);
            this.tpgProperties.Controls.Add(this.tlsProperties);
            this.tpgProperties.Location = new System.Drawing.Point(4, 22);
            this.tpgProperties.Name = "tpgProperties";
            this.tpgProperties.Size = new System.Drawing.Size(910, 414);
            this.tpgProperties.TabIndex = 2;
            this.tpgProperties.Text = "Properties";
            this.tpgProperties.UseVisualStyleBackColor = true;
            // 
            // spcProperties
            // 
            this.spcProperties.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spcProperties.Location = new System.Drawing.Point(0, 25);
            this.spcProperties.Name = "spcProperties";
            // 
            // spcProperties.Panel1
            // 
            this.spcProperties.Panel1.Controls.Add(this.lvwProperties);
            this.spcProperties.Panel1MinSize = 220;
            // 
            // spcProperties.Panel2
            // 
            this.spcProperties.Panel2.Controls.Add(this.pnlPropertyEditor);
            this.spcProperties.Panel2.Controls.Add(this.lblPropertyEditor);
            this.spcProperties.Panel2MinSize = 260;
            this.spcProperties.Size = new System.Drawing.Size(910, 389);
            this.spcProperties.SplitterDistance = 495;
            this.spcProperties.SplitterWidth = 6;
            this.spcProperties.TabIndex = 0;
            // 
            // lvwProperties
            // 
            this.lvwProperties.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colPropertyIndex,
            this.colPropertyType,
            this.colPropertySubtype,
            this.colPropertyValue,
            this.colPropertyUpgrade});
            this.lvwProperties.ContextMenuStrip = this.cmsProperties;
            this.lvwProperties.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwProperties.FullRowSelect = true;
            this.lvwProperties.GridLines = true;
            this.lvwProperties.HideSelection = false;
            this.lvwProperties.Location = new System.Drawing.Point(0, 0);
            this.lvwProperties.MultiSelect = false;
            this.lvwProperties.Name = "lvwProperties";
            this.lvwProperties.Size = new System.Drawing.Size(495, 389);
            this.lvwProperties.TabIndex = 0;
            this.lvwProperties.UseCompatibleStateImageBehavior = false;
            this.lvwProperties.View = System.Windows.Forms.View.Details;
            // 
            // colPropertyIndex
            // 
            this.colPropertyIndex.Text = "Index";
            this.colPropertyIndex.Width = 55;
            // 
            // colPropertyType
            // 
            this.colPropertyType.Text = "Property";
            this.colPropertyType.Width = 160;
            // 
            // colPropertySubtype
            // 
            this.colPropertySubtype.Text = "Subtype";
            this.colPropertySubtype.Width = 120;
            // 
            // colPropertyValue
            // 
            this.colPropertyValue.Text = "Value";
            this.colPropertyValue.Width = 100;
            // 
            // colPropertyUpgrade
            // 
            this.colPropertyUpgrade.Text = "Upgrade";
            this.colPropertyUpgrade.Width = 100;
            // 
            // cmsProperties
            // 
            this.cmsProperties.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuPropertyAdd,
            this.mnuPropertyEdit,
            this.mnuPropertyDuplicate,
            this.mnuPropertyRemove,
            this.mnuPropertySeparator1,
            this.mnuPropertyMoveUp,
            this.mnuPropertyMoveDown,
            this.mnuPropertySeparator2,
            this.mnuPropertyCopy,
            this.mnuPropertyPaste});
            this.cmsProperties.Name = "cmsProperties";
            this.cmsProperties.Size = new System.Drawing.Size(173, 192);
            // 
            // mnuPropertyAdd
            // 
            this.mnuPropertyAdd.Name = "mnuPropertyAdd";
            this.mnuPropertyAdd.Size = new System.Drawing.Size(172, 22);
            this.mnuPropertyAdd.Text = "Add Property...";
            // 
            // mnuPropertyEdit
            // 
            this.mnuPropertyEdit.Name = "mnuPropertyEdit";
            this.mnuPropertyEdit.Size = new System.Drawing.Size(172, 22);
            this.mnuPropertyEdit.Text = "Edit Property";
            // 
            // mnuPropertyDuplicate
            // 
            this.mnuPropertyDuplicate.Name = "mnuPropertyDuplicate";
            this.mnuPropertyDuplicate.Size = new System.Drawing.Size(172, 22);
            this.mnuPropertyDuplicate.Text = "Duplicate Property";
            // 
            // mnuPropertyRemove
            // 
            this.mnuPropertyRemove.Name = "mnuPropertyRemove";
            this.mnuPropertyRemove.Size = new System.Drawing.Size(172, 22);
            this.mnuPropertyRemove.Text = "Remove Property";
            // 
            // mnuPropertySeparator1
            // 
            this.mnuPropertySeparator1.Name = "mnuPropertySeparator1";
            this.mnuPropertySeparator1.Size = new System.Drawing.Size(169, 6);
            // 
            // mnuPropertyMoveUp
            // 
            this.mnuPropertyMoveUp.Name = "mnuPropertyMoveUp";
            this.mnuPropertyMoveUp.Size = new System.Drawing.Size(172, 22);
            this.mnuPropertyMoveUp.Text = "Move Up";
            // 
            // mnuPropertyMoveDown
            // 
            this.mnuPropertyMoveDown.Name = "mnuPropertyMoveDown";
            this.mnuPropertyMoveDown.Size = new System.Drawing.Size(172, 22);
            this.mnuPropertyMoveDown.Text = "Move Down";
            // 
            // mnuPropertySeparator2
            // 
            this.mnuPropertySeparator2.Name = "mnuPropertySeparator2";
            this.mnuPropertySeparator2.Size = new System.Drawing.Size(169, 6);
            // 
            // mnuPropertyCopy
            // 
            this.mnuPropertyCopy.Name = "mnuPropertyCopy";
            this.mnuPropertyCopy.Size = new System.Drawing.Size(172, 22);
            this.mnuPropertyCopy.Text = "Copy Property";
            // 
            // mnuPropertyPaste
            // 
            this.mnuPropertyPaste.Name = "mnuPropertyPaste";
            this.mnuPropertyPaste.Size = new System.Drawing.Size(172, 22);
            this.mnuPropertyPaste.Text = "Paste Property";
            // 
            // pnlPropertyEditor
            // 
            this.pnlPropertyEditor.AutoScroll = true;
            this.pnlPropertyEditor.AutoScrollMinSize = new System.Drawing.Size(390, 400);
            this.pnlPropertyEditor.Controls.Add(this.lblPropertyType);
            this.pnlPropertyEditor.Controls.Add(this.cboPropertyType);
            this.pnlPropertyEditor.Controls.Add(this.lblPropertySubtype);
            this.pnlPropertyEditor.Controls.Add(this.cboPropertySubtype);
            this.pnlPropertyEditor.Controls.Add(this.lblCostTable);
            this.pnlPropertyEditor.Controls.Add(this.cboCostTable);
            this.pnlPropertyEditor.Controls.Add(this.lblCostValue);
            this.pnlPropertyEditor.Controls.Add(this.cboCostValue);
            this.pnlPropertyEditor.Controls.Add(this.lblParameterTable);
            this.pnlPropertyEditor.Controls.Add(this.cboParameterTable);
            this.pnlPropertyEditor.Controls.Add(this.lblParameterValue);
            this.pnlPropertyEditor.Controls.Add(this.cboParameterValue);
            this.pnlPropertyEditor.Controls.Add(this.lblPropertyUpgrade);
            this.pnlPropertyEditor.Controls.Add(this.cboPropertyUpgrade);
            this.pnlPropertyEditor.Controls.Add(this.lblPropertyChance);
            this.pnlPropertyEditor.Controls.Add(this.nudPropertyChance);
            this.pnlPropertyEditor.Controls.Add(this.btnApplyProperty);
            this.pnlPropertyEditor.Controls.Add(this.btnRevertProperty);
            this.pnlPropertyEditor.Controls.Add(this.rtbPropertyDescription);
            this.pnlPropertyEditor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPropertyEditor.Location = new System.Drawing.Point(0, 24);
            this.pnlPropertyEditor.Name = "pnlPropertyEditor";
            this.pnlPropertyEditor.Size = new System.Drawing.Size(409, 365);
            this.pnlPropertyEditor.TabIndex = 0;
            // 
            // lblPropertyType
            // 
            this.lblPropertyType.AutoSize = true;
            this.lblPropertyType.Location = new System.Drawing.Point(10, 15);
            this.lblPropertyType.Name = "lblPropertyType";
            this.lblPropertyType.Size = new System.Drawing.Size(76, 13);
            this.lblPropertyType.TabIndex = 0;
            this.lblPropertyType.Text = "Property Type:";
            // 
            // cboPropertyType
            // 
            this.cboPropertyType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPropertyType.Location = new System.Drawing.Point(130, 12);
            this.cboPropertyType.Name = "cboPropertyType";
            this.cboPropertyType.Size = new System.Drawing.Size(245, 21);
            this.cboPropertyType.TabIndex = 1;
            this.ttpEditor.SetToolTip(this.cboPropertyType, "Select an item property definition.");
            // 
            // lblPropertySubtype
            // 
            this.lblPropertySubtype.AutoSize = true;
            this.lblPropertySubtype.Location = new System.Drawing.Point(10, 45);
            this.lblPropertySubtype.Name = "lblPropertySubtype";
            this.lblPropertySubtype.Size = new System.Drawing.Size(49, 13);
            this.lblPropertySubtype.TabIndex = 2;
            this.lblPropertySubtype.Text = "Subtype:";
            // 
            // cboPropertySubtype
            // 
            this.cboPropertySubtype.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPropertySubtype.Location = new System.Drawing.Point(130, 42);
            this.cboPropertySubtype.Name = "cboPropertySubtype";
            this.cboPropertySubtype.Size = new System.Drawing.Size(245, 21);
            this.cboPropertySubtype.TabIndex = 3;
            this.ttpEditor.SetToolTip(this.cboPropertySubtype, "Select a subtype supported by the item property.");
            // 
            // lblCostTable
            // 
            this.lblCostTable.AutoSize = true;
            this.lblCostTable.Location = new System.Drawing.Point(10, 75);
            this.lblCostTable.Name = "lblCostTable";
            this.lblCostTable.Size = new System.Drawing.Size(61, 13);
            this.lblCostTable.TabIndex = 4;
            this.lblCostTable.Text = "Cost Table:";
            // 
            // cboCostTable
            // 
            this.cboCostTable.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCostTable.Location = new System.Drawing.Point(130, 72);
            this.cboCostTable.Name = "cboCostTable";
            this.cboCostTable.Size = new System.Drawing.Size(245, 21);
            this.cboCostTable.TabIndex = 5;
            this.ttpEditor.SetToolTip(this.cboCostTable, "Cost table associated with the selected property.");
            // 
            // lblCostValue
            // 
            this.lblCostValue.AutoSize = true;
            this.lblCostValue.Location = new System.Drawing.Point(10, 105);
            this.lblCostValue.Name = "lblCostValue";
            this.lblCostValue.Size = new System.Drawing.Size(61, 13);
            this.lblCostValue.TabIndex = 6;
            this.lblCostValue.Text = "Cost Value:";
            // 
            // cboCostValue
            // 
            this.cboCostValue.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCostValue.Location = new System.Drawing.Point(130, 102);
            this.cboCostValue.Name = "cboCostValue";
            this.cboCostValue.Size = new System.Drawing.Size(245, 21);
            this.cboCostValue.TabIndex = 7;
            this.ttpEditor.SetToolTip(this.cboCostValue, "Select a value from the associated cost table.");
            // 
            // lblParameterTable
            // 
            this.lblParameterTable.AutoSize = true;
            this.lblParameterTable.Location = new System.Drawing.Point(10, 135);
            this.lblParameterTable.Name = "lblParameterTable";
            this.lblParameterTable.Size = new System.Drawing.Size(88, 13);
            this.lblParameterTable.TabIndex = 8;
            this.lblParameterTable.Text = "Parameter Table:";
            // 
            // cboParameterTable
            // 
            this.cboParameterTable.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboParameterTable.Location = new System.Drawing.Point(130, 132);
            this.cboParameterTable.Name = "cboParameterTable";
            this.cboParameterTable.Size = new System.Drawing.Size(245, 21);
            this.cboParameterTable.TabIndex = 9;
            this.ttpEditor.SetToolTip(this.cboParameterTable, "Parameter table associated with the selected property.");
            // 
            // lblParameterValue
            // 
            this.lblParameterValue.AutoSize = true;
            this.lblParameterValue.Location = new System.Drawing.Point(10, 165);
            this.lblParameterValue.Name = "lblParameterValue";
            this.lblParameterValue.Size = new System.Drawing.Size(88, 13);
            this.lblParameterValue.TabIndex = 10;
            this.lblParameterValue.Text = "Parameter Value:";
            // 
            // cboParameterValue
            // 
            this.cboParameterValue.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboParameterValue.Location = new System.Drawing.Point(130, 162);
            this.cboParameterValue.Name = "cboParameterValue";
            this.cboParameterValue.Size = new System.Drawing.Size(245, 21);
            this.cboParameterValue.TabIndex = 11;
            this.ttpEditor.SetToolTip(this.cboParameterValue, "Select a value from the associated parameter table.");
            // 
            // lblPropertyUpgrade
            // 
            this.lblPropertyUpgrade.AutoSize = true;
            this.lblPropertyUpgrade.Location = new System.Drawing.Point(10, 195);
            this.lblPropertyUpgrade.Name = "lblPropertyUpgrade";
            this.lblPropertyUpgrade.Size = new System.Drawing.Size(78, 13);
            this.lblPropertyUpgrade.TabIndex = 12;
            this.lblPropertyUpgrade.Text = "Upgrade Type:";
            // 
            // cboPropertyUpgrade
            // 
            this.cboPropertyUpgrade.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPropertyUpgrade.Location = new System.Drawing.Point(130, 192);
            this.cboPropertyUpgrade.Name = "cboPropertyUpgrade";
            this.cboPropertyUpgrade.Size = new System.Drawing.Size(245, 21);
            this.cboPropertyUpgrade.TabIndex = 13;
            this.ttpEditor.SetToolTip(this.cboPropertyUpgrade, "Upgrade association for the selected property, where supported.");
            // 
            // lblPropertyChance
            // 
            this.lblPropertyChance.AutoSize = true;
            this.lblPropertyChance.Location = new System.Drawing.Point(10, 225);
            this.lblPropertyChance.Name = "lblPropertyChance";
            this.lblPropertyChance.Size = new System.Drawing.Size(64, 13);
            this.lblPropertyChance.TabIndex = 14;
            this.lblPropertyChance.Text = "Chance (%):";
            // 
            // nudPropertyChance
            // 
            this.nudPropertyChance.Location = new System.Drawing.Point(130, 222);
            this.nudPropertyChance.Name = "nudPropertyChance";
            this.nudPropertyChance.Size = new System.Drawing.Size(120, 20);
            this.nudPropertyChance.TabIndex = 15;
            this.ttpEditor.SetToolTip(this.nudPropertyChance, "Property chance value, where supported by the target game.");
            this.nudPropertyChance.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // btnApplyProperty
            // 
            this.btnApplyProperty.Location = new System.Drawing.Point(10, 254);
            this.btnApplyProperty.Name = "btnApplyProperty";
            this.btnApplyProperty.Size = new System.Drawing.Size(180, 28);
            this.btnApplyProperty.TabIndex = 16;
            this.btnApplyProperty.Text = "Apply Property";
            this.btnApplyProperty.UseVisualStyleBackColor = true;
            // 
            // btnRevertProperty
            // 
            this.btnRevertProperty.Location = new System.Drawing.Point(195, 254);
            this.btnRevertProperty.Name = "btnRevertProperty";
            this.btnRevertProperty.Size = new System.Drawing.Size(180, 28);
            this.btnRevertProperty.TabIndex = 17;
            this.btnRevertProperty.Text = "Revert Changes";
            this.btnRevertProperty.UseVisualStyleBackColor = true;
            // 
            // rtbPropertyDescription
            // 
            this.rtbPropertyDescription.BackColor = System.Drawing.Color.White;
            this.rtbPropertyDescription.DetectUrls = false;
            this.rtbPropertyDescription.Location = new System.Drawing.Point(10, 292);
            this.rtbPropertyDescription.Name = "rtbPropertyDescription";
            this.rtbPropertyDescription.ReadOnly = true;
            this.rtbPropertyDescription.Size = new System.Drawing.Size(365, 96);
            this.rtbPropertyDescription.TabIndex = 18;
            this.rtbPropertyDescription.Text = "Select an item property to view its definition.";
            // 
            // lblPropertyEditor
            // 
            this.lblPropertyEditor.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblPropertyEditor.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblPropertyEditor.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblPropertyEditor.Location = new System.Drawing.Point(0, 0);
            this.lblPropertyEditor.Name = "lblPropertyEditor";
            this.lblPropertyEditor.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.lblPropertyEditor.Size = new System.Drawing.Size(409, 24);
            this.lblPropertyEditor.TabIndex = 1;
            this.lblPropertyEditor.Text = "Selected Item Property";
            this.lblPropertyEditor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tlsProperties
            // 
            this.tlsProperties.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsProperties.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbAddProperty,
            this.tsbRemoveProperty,
            this.tsbDuplicateProperty,
            this.tsbMovePropertyUp,
            this.tsbMovePropertyDown,
            this.tsbClearProperties,
            this.tsbValidateProperties});
            this.tlsProperties.Location = new System.Drawing.Point(0, 0);
            this.tlsProperties.Name = "tlsProperties";
            this.tlsProperties.Size = new System.Drawing.Size(910, 25);
            this.tlsProperties.TabIndex = 1;
            // 
            // tsbAddProperty
            // 
            this.tsbAddProperty.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbAddProperty.Name = "tsbAddProperty";
            this.tsbAddProperty.Size = new System.Drawing.Size(81, 22);
            this.tsbAddProperty.Text = "Add Property";
            // 
            // tsbRemoveProperty
            // 
            this.tsbRemoveProperty.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRemoveProperty.Name = "tsbRemoveProperty";
            this.tsbRemoveProperty.Size = new System.Drawing.Size(54, 22);
            this.tsbRemoveProperty.Text = "Remove";
            // 
            // tsbDuplicateProperty
            // 
            this.tsbDuplicateProperty.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbDuplicateProperty.Name = "tsbDuplicateProperty";
            this.tsbDuplicateProperty.Size = new System.Drawing.Size(61, 22);
            this.tsbDuplicateProperty.Text = "Duplicate";
            // 
            // tsbMovePropertyUp
            // 
            this.tsbMovePropertyUp.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbMovePropertyUp.Name = "tsbMovePropertyUp";
            this.tsbMovePropertyUp.Size = new System.Drawing.Size(59, 22);
            this.tsbMovePropertyUp.Text = "Move Up";
            // 
            // tsbMovePropertyDown
            // 
            this.tsbMovePropertyDown.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbMovePropertyDown.Name = "tsbMovePropertyDown";
            this.tsbMovePropertyDown.Size = new System.Drawing.Size(75, 22);
            this.tsbMovePropertyDown.Text = "Move Down";
            // 
            // tsbClearProperties
            // 
            this.tsbClearProperties.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbClearProperties.Name = "tsbClearProperties";
            this.tsbClearProperties.Size = new System.Drawing.Size(55, 22);
            this.tsbClearProperties.Text = "Clear All";
            // 
            // tsbValidateProperties
            // 
            this.tsbValidateProperties.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbValidateProperties.Name = "tsbValidateProperties";
            this.tsbValidateProperties.Size = new System.Drawing.Size(108, 22);
            this.tsbValidateProperties.Text = "Validate Properties";
            // 
            // tpgAppearance
            // 
            this.tpgAppearance.AutoScroll = true;
            this.tpgAppearance.AutoScrollMinSize = new System.Drawing.Size(760, 350);
            this.tpgAppearance.Controls.Add(this.grpAppearance);
            this.tpgAppearance.Controls.Add(this.grpResolvedAppearance);
            this.tpgAppearance.Controls.Add(this.grpIconPreview);
            this.tpgAppearance.Location = new System.Drawing.Point(4, 22);
            this.tpgAppearance.Name = "tpgAppearance";
            this.tpgAppearance.Size = new System.Drawing.Size(910, 414);
            this.tpgAppearance.TabIndex = 3;
            this.tpgAppearance.Text = "Appearance";
            this.tpgAppearance.UseVisualStyleBackColor = true;
            // 
            // grpAppearance
            // 
            this.grpAppearance.Controls.Add(this.lblModelVariation);
            this.grpAppearance.Controls.Add(this.nudModelVariation);
            this.grpAppearance.Controls.Add(this.lblTextureVariation);
            this.grpAppearance.Controls.Add(this.nudTextureVariation);
            this.grpAppearance.Controls.Add(this.lblBodyVariation);
            this.grpAppearance.Controls.Add(this.nudBodyVariation);
            this.grpAppearance.Controls.Add(this.lblPaletteID);
            this.grpAppearance.Controls.Add(this.nudPaletteID);
            this.grpAppearance.Location = new System.Drawing.Point(8, 8);
            this.grpAppearance.Name = "grpAppearance";
            this.grpAppearance.Size = new System.Drawing.Size(450, 160);
            this.grpAppearance.TabIndex = 0;
            this.grpAppearance.TabStop = false;
            this.grpAppearance.Text = "Appearance Configuration";
            // 
            // lblModelVariation
            // 
            this.lblModelVariation.AutoSize = true;
            this.lblModelVariation.Location = new System.Drawing.Point(12, 28);
            this.lblModelVariation.Name = "lblModelVariation";
            this.lblModelVariation.Size = new System.Drawing.Size(83, 13);
            this.lblModelVariation.TabIndex = 0;
            this.lblModelVariation.Text = "Model Variation:";
            // 
            // nudModelVariation
            // 
            this.nudModelVariation.Location = new System.Drawing.Point(180, 25);
            this.nudModelVariation.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.nudModelVariation.Name = "nudModelVariation";
            this.nudModelVariation.Size = new System.Drawing.Size(150, 20);
            this.nudModelVariation.TabIndex = 1;
            this.ttpEditor.SetToolTip(this.nudModelVariation, "Model variation associated with the selected base item.");
            // 
            // lblTextureVariation
            // 
            this.lblTextureVariation.AutoSize = true;
            this.lblTextureVariation.Location = new System.Drawing.Point(12, 60);
            this.lblTextureVariation.Name = "lblTextureVariation";
            this.lblTextureVariation.Size = new System.Drawing.Size(90, 13);
            this.lblTextureVariation.TabIndex = 2;
            this.lblTextureVariation.Text = "Texture Variation:";
            // 
            // nudTextureVariation
            // 
            this.nudTextureVariation.Location = new System.Drawing.Point(180, 57);
            this.nudTextureVariation.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.nudTextureVariation.Name = "nudTextureVariation";
            this.nudTextureVariation.Size = new System.Drawing.Size(150, 20);
            this.nudTextureVariation.TabIndex = 3;
            this.ttpEditor.SetToolTip(this.nudTextureVariation, "Texture variation associated with the item.");
            // 
            // lblBodyVariation
            // 
            this.lblBodyVariation.AutoSize = true;
            this.lblBodyVariation.Location = new System.Drawing.Point(12, 92);
            this.lblBodyVariation.Name = "lblBodyVariation";
            this.lblBodyVariation.Size = new System.Drawing.Size(78, 13);
            this.lblBodyVariation.TabIndex = 4;
            this.lblBodyVariation.Text = "Body Variation:";
            // 
            // nudBodyVariation
            // 
            this.nudBodyVariation.Location = new System.Drawing.Point(180, 89);
            this.nudBodyVariation.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.nudBodyVariation.Name = "nudBodyVariation";
            this.nudBodyVariation.Size = new System.Drawing.Size(150, 20);
            this.nudBodyVariation.TabIndex = 5;
            this.ttpEditor.SetToolTip(this.nudBodyVariation, "Body variation associated with the item, where applicable.");
            // 
            // lblPaletteID
            // 
            this.lblPaletteID.AutoSize = true;
            this.lblPaletteID.Location = new System.Drawing.Point(12, 124);
            this.lblPaletteID.Name = "lblPaletteID";
            this.lblPaletteID.Size = new System.Drawing.Size(57, 13);
            this.lblPaletteID.TabIndex = 6;
            this.lblPaletteID.Text = "Palette ID:";
            // 
            // nudPaletteID
            // 
            this.nudPaletteID.Location = new System.Drawing.Point(180, 121);
            this.nudPaletteID.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.nudPaletteID.Name = "nudPaletteID";
            this.nudPaletteID.Size = new System.Drawing.Size(150, 20);
            this.nudPaletteID.TabIndex = 7;
            // 
            // grpResolvedAppearance
            // 
            this.grpResolvedAppearance.Controls.Add(this.lblModelResource);
            this.grpResolvedAppearance.Controls.Add(this.txtModelResource);
            this.grpResolvedAppearance.Controls.Add(this.lblTextureResource);
            this.grpResolvedAppearance.Controls.Add(this.txtTextureResource);
            this.grpResolvedAppearance.Controls.Add(this.lblIconResource);
            this.grpResolvedAppearance.Controls.Add(this.txtIconResource);
            this.grpResolvedAppearance.Controls.Add(this.btnOpenModel);
            this.grpResolvedAppearance.Controls.Add(this.btnOpenTexture);
            this.grpResolvedAppearance.Controls.Add(this.btnOpenIcon);
            this.grpResolvedAppearance.Controls.Add(this.btnResolveAppearance);
            this.grpResolvedAppearance.Location = new System.Drawing.Point(8, 176);
            this.grpResolvedAppearance.Name = "grpResolvedAppearance";
            this.grpResolvedAppearance.Size = new System.Drawing.Size(450, 166);
            this.grpResolvedAppearance.TabIndex = 1;
            this.grpResolvedAppearance.TabStop = false;
            this.grpResolvedAppearance.Text = "Resolved Appearance Resources";
            // 
            // lblModelResource
            // 
            this.lblModelResource.AutoSize = true;
            this.lblModelResource.Location = new System.Drawing.Point(12, 27);
            this.lblModelResource.Name = "lblModelResource";
            this.lblModelResource.Size = new System.Drawing.Size(39, 13);
            this.lblModelResource.TabIndex = 0;
            this.lblModelResource.Text = "Model:";
            // 
            // txtModelResource
            // 
            this.txtModelResource.Location = new System.Drawing.Point(100, 24);
            this.txtModelResource.Name = "txtModelResource";
            this.txtModelResource.ReadOnly = true;
            this.txtModelResource.Size = new System.Drawing.Size(240, 20);
            this.txtModelResource.TabIndex = 1;
            // 
            // lblTextureResource
            // 
            this.lblTextureResource.AutoSize = true;
            this.lblTextureResource.Location = new System.Drawing.Point(12, 59);
            this.lblTextureResource.Name = "lblTextureResource";
            this.lblTextureResource.Size = new System.Drawing.Size(46, 13);
            this.lblTextureResource.TabIndex = 2;
            this.lblTextureResource.Text = "Texture:";
            // 
            // txtTextureResource
            // 
            this.txtTextureResource.Location = new System.Drawing.Point(100, 56);
            this.txtTextureResource.Name = "txtTextureResource";
            this.txtTextureResource.ReadOnly = true;
            this.txtTextureResource.Size = new System.Drawing.Size(240, 20);
            this.txtTextureResource.TabIndex = 3;
            // 
            // lblIconResource
            // 
            this.lblIconResource.AutoSize = true;
            this.lblIconResource.Location = new System.Drawing.Point(12, 91);
            this.lblIconResource.Name = "lblIconResource";
            this.lblIconResource.Size = new System.Drawing.Size(31, 13);
            this.lblIconResource.TabIndex = 4;
            this.lblIconResource.Text = "Icon:";
            // 
            // txtIconResource
            // 
            this.txtIconResource.Location = new System.Drawing.Point(100, 88);
            this.txtIconResource.Name = "txtIconResource";
            this.txtIconResource.ReadOnly = true;
            this.txtIconResource.Size = new System.Drawing.Size(240, 20);
            this.txtIconResource.TabIndex = 5;
            // 
            // btnOpenModel
            // 
            this.btnOpenModel.Location = new System.Drawing.Point(346, 22);
            this.btnOpenModel.Name = "btnOpenModel";
            this.btnOpenModel.Size = new System.Drawing.Size(90, 24);
            this.btnOpenModel.TabIndex = 6;
            this.btnOpenModel.Text = "Open";
            this.btnOpenModel.UseVisualStyleBackColor = true;
            // 
            // btnOpenTexture
            // 
            this.btnOpenTexture.Location = new System.Drawing.Point(346, 54);
            this.btnOpenTexture.Name = "btnOpenTexture";
            this.btnOpenTexture.Size = new System.Drawing.Size(90, 24);
            this.btnOpenTexture.TabIndex = 7;
            this.btnOpenTexture.Text = "Open";
            this.btnOpenTexture.UseVisualStyleBackColor = true;
            // 
            // btnOpenIcon
            // 
            this.btnOpenIcon.Location = new System.Drawing.Point(346, 86);
            this.btnOpenIcon.Name = "btnOpenIcon";
            this.btnOpenIcon.Size = new System.Drawing.Size(90, 24);
            this.btnOpenIcon.TabIndex = 8;
            this.btnOpenIcon.Text = "Open";
            this.btnOpenIcon.UseVisualStyleBackColor = true;
            // 
            // btnResolveAppearance
            // 
            this.btnResolveAppearance.Location = new System.Drawing.Point(12, 124);
            this.btnResolveAppearance.Name = "btnResolveAppearance";
            this.btnResolveAppearance.Size = new System.Drawing.Size(424, 28);
            this.btnResolveAppearance.TabIndex = 9;
            this.btnResolveAppearance.Text = "Resolve Appearance Resources";
            this.btnResolveAppearance.UseVisualStyleBackColor = true;
            // 
            // grpIconPreview
            // 
            this.grpIconPreview.Controls.Add(this.picAppearanceIcon);
            this.grpIconPreview.Controls.Add(this.lblIconPreview);
            this.grpIconPreview.Location = new System.Drawing.Point(466, 8);
            this.grpIconPreview.Name = "grpIconPreview";
            this.grpIconPreview.Size = new System.Drawing.Size(286, 334);
            this.grpIconPreview.TabIndex = 2;
            this.grpIconPreview.TabStop = false;
            this.grpIconPreview.Text = "Inventory Icon Preview";
            // 
            // picAppearanceIcon
            // 
            this.picAppearanceIcon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(32)))), ((int)(((byte)(35)))));
            this.picAppearanceIcon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picAppearanceIcon.Location = new System.Drawing.Point(15, 24);
            this.picAppearanceIcon.Name = "picAppearanceIcon";
            this.picAppearanceIcon.Size = new System.Drawing.Size(256, 256);
            this.picAppearanceIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picAppearanceIcon.TabIndex = 0;
            this.picAppearanceIcon.TabStop = false;
            // 
            // lblIconPreview
            // 
            this.lblIconPreview.Location = new System.Drawing.Point(15, 288);
            this.lblIconPreview.Name = "lblIconPreview";
            this.lblIconPreview.Size = new System.Drawing.Size(256, 30);
            this.lblIconPreview.TabIndex = 1;
            this.lblIconPreview.Text = "No icon resource loaded";
            this.lblIconPreview.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tpgUpgrades
            // 
            this.tpgUpgrades.AutoScroll = true;
            this.tpgUpgrades.AutoScrollMinSize = new System.Drawing.Size(760, 390);
            this.tpgUpgrades.Controls.Add(this.grpUpgradeConfiguration);
            this.tpgUpgrades.Controls.Add(this.grpUpgradeProperties);
            this.tpgUpgrades.Controls.Add(this.grpUpgradeInformation);
            this.tpgUpgrades.Location = new System.Drawing.Point(4, 22);
            this.tpgUpgrades.Name = "tpgUpgrades";
            this.tpgUpgrades.Size = new System.Drawing.Size(910, 414);
            this.tpgUpgrades.TabIndex = 4;
            this.tpgUpgrades.Text = "Upgrades";
            this.tpgUpgrades.UseVisualStyleBackColor = true;
            // 
            // grpUpgradeConfiguration
            // 
            this.grpUpgradeConfiguration.Controls.Add(this.lblUpgradeLevel);
            this.grpUpgradeConfiguration.Controls.Add(this.nudUpgradeLevel);
            this.grpUpgradeConfiguration.Controls.Add(this.lblUpgradeType);
            this.grpUpgradeConfiguration.Controls.Add(this.cboUpgradeType);
            this.grpUpgradeConfiguration.Controls.Add(this.lblUpgradeCompatibility);
            this.grpUpgradeConfiguration.Controls.Add(this.txtUpgradeCompatibility);
            this.grpUpgradeConfiguration.Location = new System.Drawing.Point(8, 8);
            this.grpUpgradeConfiguration.Name = "grpUpgradeConfiguration";
            this.grpUpgradeConfiguration.Size = new System.Drawing.Size(744, 92);
            this.grpUpgradeConfiguration.TabIndex = 0;
            this.grpUpgradeConfiguration.TabStop = false;
            this.grpUpgradeConfiguration.Text = "Upgrade Configuration";
            // 
            // lblUpgradeLevel
            // 
            this.lblUpgradeLevel.AutoSize = true;
            this.lblUpgradeLevel.Location = new System.Drawing.Point(12, 27);
            this.lblUpgradeLevel.Name = "lblUpgradeLevel";
            this.lblUpgradeLevel.Size = new System.Drawing.Size(80, 13);
            this.lblUpgradeLevel.TabIndex = 0;
            this.lblUpgradeLevel.Text = "Upgrade Level:";
            // 
            // nudUpgradeLevel
            // 
            this.nudUpgradeLevel.Location = new System.Drawing.Point(130, 24);
            this.nudUpgradeLevel.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.nudUpgradeLevel.Name = "nudUpgradeLevel";
            this.nudUpgradeLevel.Size = new System.Drawing.Size(100, 20);
            this.nudUpgradeLevel.TabIndex = 1;
            this.ttpEditor.SetToolTip(this.nudUpgradeLevel, "Stored upgrade level, where supported by the target game.");
            // 
            // lblUpgradeType
            // 
            this.lblUpgradeType.AutoSize = true;
            this.lblUpgradeType.Location = new System.Drawing.Point(250, 27);
            this.lblUpgradeType.Name = "lblUpgradeType";
            this.lblUpgradeType.Size = new System.Drawing.Size(78, 13);
            this.lblUpgradeType.TabIndex = 2;
            this.lblUpgradeType.Text = "Upgrade Type:";
            // 
            // cboUpgradeType
            // 
            this.cboUpgradeType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboUpgradeType.Location = new System.Drawing.Point(350, 24);
            this.cboUpgradeType.Name = "cboUpgradeType";
            this.cboUpgradeType.Size = new System.Drawing.Size(380, 21);
            this.cboUpgradeType.TabIndex = 3;
            // 
            // lblUpgradeCompatibility
            // 
            this.lblUpgradeCompatibility.AutoSize = true;
            this.lblUpgradeCompatibility.Location = new System.Drawing.Point(12, 60);
            this.lblUpgradeCompatibility.Name = "lblUpgradeCompatibility";
            this.lblUpgradeCompatibility.Size = new System.Drawing.Size(68, 13);
            this.lblUpgradeCompatibility.TabIndex = 4;
            this.lblUpgradeCompatibility.Text = "Compatibility:";
            // 
            // txtUpgradeCompatibility
            // 
            this.txtUpgradeCompatibility.Location = new System.Drawing.Point(130, 57);
            this.txtUpgradeCompatibility.Name = "txtUpgradeCompatibility";
            this.txtUpgradeCompatibility.ReadOnly = true;
            this.txtUpgradeCompatibility.Size = new System.Drawing.Size(600, 20);
            this.txtUpgradeCompatibility.TabIndex = 5;
            // 
            // grpUpgradeProperties
            // 
            this.grpUpgradeProperties.Controls.Add(this.lvwUpgradeProperties);
            this.grpUpgradeProperties.Controls.Add(this.tlsUpgrades);
            this.grpUpgradeProperties.Location = new System.Drawing.Point(8, 108);
            this.grpUpgradeProperties.Name = "grpUpgradeProperties";
            this.grpUpgradeProperties.Size = new System.Drawing.Size(744, 190);
            this.grpUpgradeProperties.TabIndex = 1;
            this.grpUpgradeProperties.TabStop = false;
            this.grpUpgradeProperties.Text = "Upgrade-Dependent Properties";
            // 
            // lvwUpgradeProperties
            // 
            this.lvwUpgradeProperties.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colUpgradeID,
            this.colUpgradeName,
            this.colUpgradeProperty,
            this.colUpgradeStatus});
            this.lvwUpgradeProperties.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwUpgradeProperties.FullRowSelect = true;
            this.lvwUpgradeProperties.GridLines = true;
            this.lvwUpgradeProperties.HideSelection = false;
            this.lvwUpgradeProperties.Location = new System.Drawing.Point(3, 41);
            this.lvwUpgradeProperties.MultiSelect = false;
            this.lvwUpgradeProperties.Name = "lvwUpgradeProperties";
            this.lvwUpgradeProperties.Size = new System.Drawing.Size(738, 146);
            this.lvwUpgradeProperties.TabIndex = 0;
            this.lvwUpgradeProperties.UseCompatibleStateImageBehavior = false;
            this.lvwUpgradeProperties.View = System.Windows.Forms.View.Details;
            // 
            // colUpgradeID
            // 
            this.colUpgradeID.Text = "Upgrade ID";
            this.colUpgradeID.Width = 85;
            // 
            // colUpgradeName
            // 
            this.colUpgradeName.Text = "Upgrade Type";
            this.colUpgradeName.Width = 180;
            // 
            // colUpgradeProperty
            // 
            this.colUpgradeProperty.Text = "Item Property";
            this.colUpgradeProperty.Width = 270;
            // 
            // colUpgradeStatus
            // 
            this.colUpgradeStatus.Text = "Status";
            this.colUpgradeStatus.Width = 160;
            // 
            // tlsUpgrades
            // 
            this.tlsUpgrades.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsUpgrades.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbRefreshUpgrades,
            this.tsbEditUpgradeProperty,
            this.tsbValidateUpgrades});
            this.tlsUpgrades.Location = new System.Drawing.Point(3, 16);
            this.tlsUpgrades.Name = "tlsUpgrades";
            this.tlsUpgrades.Size = new System.Drawing.Size(738, 25);
            this.tlsUpgrades.TabIndex = 1;
            // 
            // tsbRefreshUpgrades
            // 
            this.tsbRefreshUpgrades.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRefreshUpgrades.Name = "tsbRefreshUpgrades";
            this.tsbRefreshUpgrades.Size = new System.Drawing.Size(50, 22);
            this.tsbRefreshUpgrades.Text = "Refresh";
            // 
            // tsbEditUpgradeProperty
            // 
            this.tsbEditUpgradeProperty.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbEditUpgradeProperty.Name = "tsbEditUpgradeProperty";
            this.tsbEditUpgradeProperty.Size = new System.Drawing.Size(79, 22);
            this.tsbEditUpgradeProperty.Text = "Edit Property";
            // 
            // tsbValidateUpgrades
            // 
            this.tsbValidateUpgrades.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbValidateUpgrades.Name = "tsbValidateUpgrades";
            this.tsbValidateUpgrades.Size = new System.Drawing.Size(105, 22);
            this.tsbValidateUpgrades.Text = "Validate Upgrades";
            // 
            // grpUpgradeInformation
            // 
            this.grpUpgradeInformation.Controls.Add(this.rtbUpgradeInformation);
            this.grpUpgradeInformation.Location = new System.Drawing.Point(8, 306);
            this.grpUpgradeInformation.Name = "grpUpgradeInformation";
            this.grpUpgradeInformation.Size = new System.Drawing.Size(744, 76);
            this.grpUpgradeInformation.TabIndex = 2;
            this.grpUpgradeInformation.TabStop = false;
            this.grpUpgradeInformation.Text = "Upgrade Information";
            // 
            // rtbUpgradeInformation
            // 
            this.rtbUpgradeInformation.BackColor = System.Drawing.Color.White;
            this.rtbUpgradeInformation.DetectUrls = false;
            this.rtbUpgradeInformation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbUpgradeInformation.Location = new System.Drawing.Point(3, 16);
            this.rtbUpgradeInformation.Name = "rtbUpgradeInformation";
            this.rtbUpgradeInformation.ReadOnly = true;
            this.rtbUpgradeInformation.Size = new System.Drawing.Size(738, 57);
            this.rtbUpgradeInformation.TabIndex = 0;
            this.rtbUpgradeInformation.Text = "Upgrade compatibility depends on the selected game, base item and associated upgr" +
    "ade definitions.";
            // 
            // tpgDescription
            // 
            this.tpgDescription.Controls.Add(this.spcDescriptions);
            this.tpgDescription.Location = new System.Drawing.Point(4, 22);
            this.tpgDescription.Name = "tpgDescription";
            this.tpgDescription.Size = new System.Drawing.Size(910, 414);
            this.tpgDescription.TabIndex = 5;
            this.tpgDescription.Text = "Description";
            this.tpgDescription.UseVisualStyleBackColor = true;
            // 
            // spcDescriptions
            // 
            this.spcDescriptions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spcDescriptions.Location = new System.Drawing.Point(0, 0);
            this.spcDescriptions.Name = "spcDescriptions";
            this.spcDescriptions.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // spcDescriptions.Panel1
            // 
            this.spcDescriptions.Panel1.Controls.Add(this.grpIdentifiedDescription);
            this.spcDescriptions.Panel1MinSize = 100;
            // 
            // spcDescriptions.Panel2
            // 
            this.spcDescriptions.Panel2.Controls.Add(this.grpUnidentifiedDescription);
            this.spcDescriptions.Panel2MinSize = 100;
            this.spcDescriptions.Size = new System.Drawing.Size(910, 414);
            this.spcDescriptions.SplitterDistance = 200;
            this.spcDescriptions.SplitterWidth = 6;
            this.spcDescriptions.TabIndex = 0;
            // 
            // grpIdentifiedDescription
            // 
            this.grpIdentifiedDescription.Controls.Add(this.rtbIdentifiedDescription);
            this.grpIdentifiedDescription.Controls.Add(this.pnlIdentifiedString);
            this.grpIdentifiedDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpIdentifiedDescription.Location = new System.Drawing.Point(0, 0);
            this.grpIdentifiedDescription.Name = "grpIdentifiedDescription";
            this.grpIdentifiedDescription.Size = new System.Drawing.Size(910, 200);
            this.grpIdentifiedDescription.TabIndex = 0;
            this.grpIdentifiedDescription.TabStop = false;
            this.grpIdentifiedDescription.Text = "Identified Description";
            // 
            // rtbIdentifiedDescription
            // 
            this.rtbIdentifiedDescription.DetectUrls = false;
            this.rtbIdentifiedDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbIdentifiedDescription.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rtbIdentifiedDescription.Location = new System.Drawing.Point(3, 54);
            this.rtbIdentifiedDescription.Name = "rtbIdentifiedDescription";
            this.rtbIdentifiedDescription.Size = new System.Drawing.Size(904, 143);
            this.rtbIdentifiedDescription.TabIndex = 0;
            this.rtbIdentifiedDescription.Text = "";
            // 
            // pnlIdentifiedString
            // 
            this.pnlIdentifiedString.AutoScroll = true;
            this.pnlIdentifiedString.Controls.Add(this.lblIdentifiedStringRef);
            this.pnlIdentifiedString.Controls.Add(this.txtIdentifiedStringRef);
            this.pnlIdentifiedString.Controls.Add(this.btnResolveIdentifiedString);
            this.pnlIdentifiedString.Controls.Add(this.btnEditIdentifiedStrings);
            this.pnlIdentifiedString.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlIdentifiedString.Location = new System.Drawing.Point(3, 16);
            this.pnlIdentifiedString.Name = "pnlIdentifiedString";
            this.pnlIdentifiedString.Size = new System.Drawing.Size(904, 38);
            this.pnlIdentifiedString.TabIndex = 1;
            // 
            // lblIdentifiedStringRef
            // 
            this.lblIdentifiedStringRef.AutoSize = true;
            this.lblIdentifiedStringRef.Location = new System.Drawing.Point(6, 12);
            this.lblIdentifiedStringRef.Name = "lblIdentifiedStringRef";
            this.lblIdentifiedStringRef.Size = new System.Drawing.Size(90, 13);
            this.lblIdentifiedStringRef.TabIndex = 0;
            this.lblIdentifiedStringRef.Text = "String Reference:";
            // 
            // txtIdentifiedStringRef
            // 
            this.txtIdentifiedStringRef.Location = new System.Drawing.Point(110, 8);
            this.txtIdentifiedStringRef.Name = "txtIdentifiedStringRef";
            this.txtIdentifiedStringRef.Size = new System.Drawing.Size(130, 20);
            this.txtIdentifiedStringRef.TabIndex = 1;
            // 
            // btnResolveIdentifiedString
            // 
            this.btnResolveIdentifiedString.Location = new System.Drawing.Point(246, 6);
            this.btnResolveIdentifiedString.Name = "btnResolveIdentifiedString";
            this.btnResolveIdentifiedString.Size = new System.Drawing.Size(110, 24);
            this.btnResolveIdentifiedString.TabIndex = 2;
            this.btnResolveIdentifiedString.Text = "Resolve TLK";
            this.btnResolveIdentifiedString.UseVisualStyleBackColor = true;
            // 
            // btnEditIdentifiedStrings
            // 
            this.btnEditIdentifiedStrings.Location = new System.Drawing.Point(362, 6);
            this.btnEditIdentifiedStrings.Name = "btnEditIdentifiedStrings";
            this.btnEditIdentifiedStrings.Size = new System.Drawing.Size(150, 24);
            this.btnEditIdentifiedStrings.TabIndex = 3;
            this.btnEditIdentifiedStrings.Text = "Localised Strings...";
            this.btnEditIdentifiedStrings.UseVisualStyleBackColor = true;
            // 
            // grpUnidentifiedDescription
            // 
            this.grpUnidentifiedDescription.Controls.Add(this.rtbUnidentifiedDescription);
            this.grpUnidentifiedDescription.Controls.Add(this.pnlUnidentifiedString);
            this.grpUnidentifiedDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpUnidentifiedDescription.Location = new System.Drawing.Point(0, 0);
            this.grpUnidentifiedDescription.Name = "grpUnidentifiedDescription";
            this.grpUnidentifiedDescription.Size = new System.Drawing.Size(910, 208);
            this.grpUnidentifiedDescription.TabIndex = 0;
            this.grpUnidentifiedDescription.TabStop = false;
            this.grpUnidentifiedDescription.Text = "Unidentified Description";
            // 
            // rtbUnidentifiedDescription
            // 
            this.rtbUnidentifiedDescription.DetectUrls = false;
            this.rtbUnidentifiedDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbUnidentifiedDescription.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rtbUnidentifiedDescription.Location = new System.Drawing.Point(3, 54);
            this.rtbUnidentifiedDescription.Name = "rtbUnidentifiedDescription";
            this.rtbUnidentifiedDescription.Size = new System.Drawing.Size(904, 151);
            this.rtbUnidentifiedDescription.TabIndex = 0;
            this.rtbUnidentifiedDescription.Text = "";
            // 
            // pnlUnidentifiedString
            // 
            this.pnlUnidentifiedString.AutoScroll = true;
            this.pnlUnidentifiedString.Controls.Add(this.lblUnidentifiedStringRef);
            this.pnlUnidentifiedString.Controls.Add(this.txtUnidentifiedStringRef);
            this.pnlUnidentifiedString.Controls.Add(this.btnResolveUnidentifiedString);
            this.pnlUnidentifiedString.Controls.Add(this.btnEditUnidentifiedStrings);
            this.pnlUnidentifiedString.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUnidentifiedString.Location = new System.Drawing.Point(3, 16);
            this.pnlUnidentifiedString.Name = "pnlUnidentifiedString";
            this.pnlUnidentifiedString.Size = new System.Drawing.Size(904, 38);
            this.pnlUnidentifiedString.TabIndex = 1;
            // 
            // lblUnidentifiedStringRef
            // 
            this.lblUnidentifiedStringRef.AutoSize = true;
            this.lblUnidentifiedStringRef.Location = new System.Drawing.Point(6, 12);
            this.lblUnidentifiedStringRef.Name = "lblUnidentifiedStringRef";
            this.lblUnidentifiedStringRef.Size = new System.Drawing.Size(90, 13);
            this.lblUnidentifiedStringRef.TabIndex = 0;
            this.lblUnidentifiedStringRef.Text = "String Reference:";
            // 
            // txtUnidentifiedStringRef
            // 
            this.txtUnidentifiedStringRef.Location = new System.Drawing.Point(110, 8);
            this.txtUnidentifiedStringRef.Name = "txtUnidentifiedStringRef";
            this.txtUnidentifiedStringRef.Size = new System.Drawing.Size(130, 20);
            this.txtUnidentifiedStringRef.TabIndex = 1;
            // 
            // btnResolveUnidentifiedString
            // 
            this.btnResolveUnidentifiedString.Location = new System.Drawing.Point(246, 6);
            this.btnResolveUnidentifiedString.Name = "btnResolveUnidentifiedString";
            this.btnResolveUnidentifiedString.Size = new System.Drawing.Size(110, 24);
            this.btnResolveUnidentifiedString.TabIndex = 2;
            this.btnResolveUnidentifiedString.Text = "Resolve TLK";
            this.btnResolveUnidentifiedString.UseVisualStyleBackColor = true;
            // 
            // btnEditUnidentifiedStrings
            // 
            this.btnEditUnidentifiedStrings.Location = new System.Drawing.Point(362, 6);
            this.btnEditUnidentifiedStrings.Name = "btnEditUnidentifiedStrings";
            this.btnEditUnidentifiedStrings.Size = new System.Drawing.Size(150, 24);
            this.btnEditUnidentifiedStrings.TabIndex = 3;
            this.btnEditUnidentifiedStrings.Text = "Localised Strings...";
            this.btnEditUnidentifiedStrings.UseVisualStyleBackColor = true;
            // 
            // tpgAdvanced
            // 
            this.tpgAdvanced.Controls.Add(this.prgAdvanced);
            this.tpgAdvanced.Location = new System.Drawing.Point(4, 22);
            this.tpgAdvanced.Name = "tpgAdvanced";
            this.tpgAdvanced.Size = new System.Drawing.Size(910, 414);
            this.tpgAdvanced.TabIndex = 6;
            this.tpgAdvanced.Text = "Advanced";
            this.tpgAdvanced.UseVisualStyleBackColor = true;
            // 
            // prgAdvanced
            // 
            this.prgAdvanced.Dock = System.Windows.Forms.DockStyle.Fill;
            this.prgAdvanced.Location = new System.Drawing.Point(0, 0);
            this.prgAdvanced.Name = "prgAdvanced";
            this.prgAdvanced.PropertySort = System.Windows.Forms.PropertySort.Categorized;
            this.prgAdvanced.Size = new System.Drawing.Size(910, 414);
            this.prgAdvanced.TabIndex = 0;
            // 
            // tpgComments
            // 
            this.tpgComments.Controls.Add(this.rtbComments);
            this.tpgComments.Location = new System.Drawing.Point(4, 22);
            this.tpgComments.Name = "tpgComments";
            this.tpgComments.Size = new System.Drawing.Size(910, 414);
            this.tpgComments.TabIndex = 7;
            this.tpgComments.Text = "Comments";
            this.tpgComments.UseVisualStyleBackColor = true;
            // 
            // rtbComments
            // 
            this.rtbComments.DetectUrls = false;
            this.rtbComments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbComments.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rtbComments.Location = new System.Drawing.Point(0, 0);
            this.rtbComments.Name = "rtbComments";
            this.rtbComments.Size = new System.Drawing.Size(910, 414);
            this.rtbComments.TabIndex = 0;
            this.rtbComments.Text = "";
            // 
            // tabDiagnostics
            // 
            this.tabDiagnostics.Controls.Add(this.tpgValidation);
            this.tabDiagnostics.Controls.Add(this.tpgDependencies);
            this.tabDiagnostics.Controls.Add(this.tpgHistory);
            this.tabDiagnostics.Controls.Add(this.tpgOutput);
            this.tabDiagnostics.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabDiagnostics.Location = new System.Drawing.Point(0, 0);
            this.tabDiagnostics.Name = "tabDiagnostics";
            this.tabDiagnostics.SelectedIndex = 0;
            this.tabDiagnostics.Size = new System.Drawing.Size(1180, 162);
            this.tabDiagnostics.TabIndex = 0;
            // 
            // tpgValidation
            // 
            this.tpgValidation.Controls.Add(this.lvwValidation);
            this.tpgValidation.Location = new System.Drawing.Point(4, 22);
            this.tpgValidation.Name = "tpgValidation";
            this.tpgValidation.Size = new System.Drawing.Size(1172, 136);
            this.tpgValidation.TabIndex = 0;
            this.tpgValidation.Text = "Validation";
            this.tpgValidation.UseVisualStyleBackColor = true;
            // 
            // lvwValidation
            // 
            this.lvwValidation.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colValidationSeverity,
            this.colValidationCode,
            this.colValidationField,
            this.colValidationDescription});
            this.lvwValidation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwValidation.FullRowSelect = true;
            this.lvwValidation.GridLines = true;
            this.lvwValidation.HideSelection = false;
            this.lvwValidation.Location = new System.Drawing.Point(0, 0);
            this.lvwValidation.Name = "lvwValidation";
            this.lvwValidation.Size = new System.Drawing.Size(1172, 136);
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
            this.colValidationCode.Width = 110;
            // 
            // colValidationField
            // 
            this.colValidationField.Text = "Field / Resource";
            this.colValidationField.Width = 220;
            // 
            // colValidationDescription
            // 
            this.colValidationDescription.Text = "Description";
            this.colValidationDescription.Width = 760;
            // 
            // tpgDependencies
            // 
            this.tpgDependencies.Controls.Add(this.lvwDependencies);
            this.tpgDependencies.Location = new System.Drawing.Point(4, 22);
            this.tpgDependencies.Name = "tpgDependencies";
            this.tpgDependencies.Size = new System.Drawing.Size(1132, 136);
            this.tpgDependencies.TabIndex = 1;
            this.tpgDependencies.Text = "Dependencies";
            this.tpgDependencies.UseVisualStyleBackColor = true;
            // 
            // lvwDependencies
            // 
            this.lvwDependencies.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colDependencyResource,
            this.colDependencyType,
            this.colDependencySource,
            this.colDependencyStatus});
            this.lvwDependencies.ContextMenuStrip = this.cmsDependencies;
            this.lvwDependencies.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwDependencies.FullRowSelect = true;
            this.lvwDependencies.GridLines = true;
            this.lvwDependencies.HideSelection = false;
            this.lvwDependencies.Location = new System.Drawing.Point(0, 0);
            this.lvwDependencies.Name = "lvwDependencies";
            this.lvwDependencies.Size = new System.Drawing.Size(1132, 136);
            this.lvwDependencies.TabIndex = 0;
            this.lvwDependencies.UseCompatibleStateImageBehavior = false;
            this.lvwDependencies.View = System.Windows.Forms.View.Details;
            // 
            // colDependencyResource
            // 
            this.colDependencyResource.Text = "Resource";
            this.colDependencyResource.Width = 220;
            // 
            // colDependencyType
            // 
            this.colDependencyType.Text = "Type";
            this.colDependencyType.Width = 120;
            // 
            // colDependencySource
            // 
            this.colDependencySource.Text = "Source";
            this.colDependencySource.Width = 520;
            // 
            // colDependencyStatus
            // 
            this.colDependencyStatus.Text = "Status";
            this.colDependencyStatus.Width = 200;
            // 
            // cmsDependencies
            // 
            this.cmsDependencies.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuDependencyOpen,
            this.mnuDependencyCopy,
            this.mnuDependencyRefresh});
            this.cmsDependencies.Name = "cmsDependencies";
            this.cmsDependencies.Size = new System.Drawing.Size(209, 70);
            // 
            // mnuDependencyOpen
            // 
            this.mnuDependencyOpen.Name = "mnuDependencyOpen";
            this.mnuDependencyOpen.Size = new System.Drawing.Size(208, 22);
            this.mnuDependencyOpen.Text = "Open Resource";
            // 
            // mnuDependencyCopy
            // 
            this.mnuDependencyCopy.Name = "mnuDependencyCopy";
            this.mnuDependencyCopy.Size = new System.Drawing.Size(208, 22);
            this.mnuDependencyCopy.Text = "Copy Resource Reference";
            // 
            // mnuDependencyRefresh
            // 
            this.mnuDependencyRefresh.Name = "mnuDependencyRefresh";
            this.mnuDependencyRefresh.Size = new System.Drawing.Size(208, 22);
            this.mnuDependencyRefresh.Text = "Refresh Dependencies";
            // 
            // tpgHistory
            // 
            this.tpgHistory.Controls.Add(this.lvwHistory);
            this.tpgHistory.Location = new System.Drawing.Point(4, 22);
            this.tpgHistory.Name = "tpgHistory";
            this.tpgHistory.Size = new System.Drawing.Size(1132, 136);
            this.tpgHistory.TabIndex = 2;
            this.tpgHistory.Text = "Change History";
            this.tpgHistory.UseVisualStyleBackColor = true;
            // 
            // lvwHistory
            // 
            this.lvwHistory.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colHistoryTime,
            this.colHistoryField,
            this.colHistoryOriginal,
            this.colHistoryCurrent});
            this.lvwHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwHistory.FullRowSelect = true;
            this.lvwHistory.GridLines = true;
            this.lvwHistory.HideSelection = false;
            this.lvwHistory.Location = new System.Drawing.Point(0, 0);
            this.lvwHistory.Name = "lvwHistory";
            this.lvwHistory.Size = new System.Drawing.Size(1132, 136);
            this.lvwHistory.TabIndex = 0;
            this.lvwHistory.UseCompatibleStateImageBehavior = false;
            this.lvwHistory.View = System.Windows.Forms.View.Details;
            // 
            // colHistoryTime
            // 
            this.colHistoryTime.Text = "Time";
            this.colHistoryTime.Width = 140;
            // 
            // colHistoryField
            // 
            this.colHistoryField.Text = "Field";
            this.colHistoryField.Width = 240;
            // 
            // colHistoryOriginal
            // 
            this.colHistoryOriginal.Text = "Original Value";
            this.colHistoryOriginal.Width = 360;
            // 
            // colHistoryCurrent
            // 
            this.colHistoryCurrent.Text = "Current Value";
            this.colHistoryCurrent.Width = 360;
            // 
            // tpgOutput
            // 
            this.tpgOutput.Controls.Add(this.rtbOutput);
            this.tpgOutput.Location = new System.Drawing.Point(4, 22);
            this.tpgOutput.Name = "tpgOutput";
            this.tpgOutput.Size = new System.Drawing.Size(1132, 136);
            this.tpgOutput.TabIndex = 3;
            this.tpgOutput.Text = "Output";
            this.tpgOutput.UseVisualStyleBackColor = true;
            // 
            // rtbOutput
            // 
            this.rtbOutput.BackColor = System.Drawing.Color.White;
            this.rtbOutput.DetectUrls = false;
            this.rtbOutput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbOutput.Font = new System.Drawing.Font("Consolas", 9F);
            this.rtbOutput.Location = new System.Drawing.Point(0, 0);
            this.rtbOutput.Name = "rtbOutput";
            this.rtbOutput.ReadOnly = true;
            this.rtbOutput.Size = new System.Drawing.Size(1132, 136);
            this.rtbOutput.TabIndex = 0;
            this.rtbOutput.Text = "Odyssey Item Editor - Ready.\nNo item loaded.";
            this.rtbOutput.WordWrap = false;
            // 
            // stsEditor
            // 
            this.stsEditor.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.stlStatus,
            this.stlBaseItem,
            this.stlProperties,
            this.stlCost,
            this.stlModified,
            this.stpProgress});
            this.stsEditor.Location = new System.Drawing.Point(0, 698);
            this.stsEditor.Name = "stsEditor";
            this.stsEditor.Size = new System.Drawing.Size(1196, 22);
            this.stsEditor.TabIndex = 5;
            // 
            // stlStatus
            // 
            this.stlStatus.Name = "stlStatus";
            this.stlStatus.Size = new System.Drawing.Size(776, 17);
            this.stlStatus.Spring = true;
            this.stlStatus.Text = "Ready";
            this.stlStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // stlBaseItem
            // 
            this.stlBaseItem.Name = "stlBaseItem";
            this.stlBaseItem.Size = new System.Drawing.Size(74, 17);
            this.stlBaseItem.Text = "Base Item: --";
            // 
            // stlProperties
            // 
            this.stlProperties.Name = "stlProperties";
            this.stlProperties.Size = new System.Drawing.Size(72, 17);
            this.stlProperties.Text = "Properties: 0";
            // 
            // stlCost
            // 
            this.stlCost.Name = "stlCost";
            this.stlCost.Size = new System.Drawing.Size(47, 17);
            this.stlCost.Text = "Cost: --";
            // 
            // stlModified
            // 
            this.stlModified.Name = "stlModified";
            this.stlModified.Size = new System.Drawing.Size(70, 17);
            this.stlModified.Text = "Unmodified";
            // 
            // stpProgress
            // 
            this.stpProgress.Name = "stpProgress";
            this.stpProgress.Size = new System.Drawing.Size(140, 16);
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
            // OdysseyItemEditorForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1196, 720);
            this.Controls.Add(this.spcMain);
            this.Controls.Add(this.pnlResource);
            this.Controls.Add(this.tlsEditor);
            this.Controls.Add(this.stsEditor);
            this.MinimumSize = new System.Drawing.Size(1000, 620);
            this.Name = "OdysseyItemEditorForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Odyssey Desktop - Item Editor";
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
            ((System.ComponentModel.ISupportInitialize)(this.picItemIcon)).EndInit();
            this.tabItem.ResumeLayout(false);
            this.tpgGeneral.ResumeLayout(false);
            this.grpIdentity.ResumeLayout(false);
            this.grpIdentity.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudStackSize)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCharges)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCost)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAdditionalCost)).EndInit();
            this.grpFlags.ResumeLayout(false);
            this.grpFlags.PerformLayout();
            this.grpBaseItemInformation.ResumeLayout(false);
            this.tpgStatistics.ResumeLayout(false);
            this.tpgStatistics.PerformLayout();
            this.spcStatistics.Panel1.ResumeLayout(false);
            this.spcStatistics.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcStatistics)).EndInit();
            this.spcStatistics.ResumeLayout(false);
            this.tlsStatistics.ResumeLayout(false);
            this.tlsStatistics.PerformLayout();
            this.tpgProperties.ResumeLayout(false);
            this.tpgProperties.PerformLayout();
            this.spcProperties.Panel1.ResumeLayout(false);
            this.spcProperties.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcProperties)).EndInit();
            this.spcProperties.ResumeLayout(false);
            this.cmsProperties.ResumeLayout(false);
            this.pnlPropertyEditor.ResumeLayout(false);
            this.pnlPropertyEditor.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPropertyChance)).EndInit();
            this.tlsProperties.ResumeLayout(false);
            this.tlsProperties.PerformLayout();
            this.tpgAppearance.ResumeLayout(false);
            this.grpAppearance.ResumeLayout(false);
            this.grpAppearance.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudModelVariation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTextureVariation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudBodyVariation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPaletteID)).EndInit();
            this.grpResolvedAppearance.ResumeLayout(false);
            this.grpResolvedAppearance.PerformLayout();
            this.grpIconPreview.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picAppearanceIcon)).EndInit();
            this.tpgUpgrades.ResumeLayout(false);
            this.grpUpgradeConfiguration.ResumeLayout(false);
            this.grpUpgradeConfiguration.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudUpgradeLevel)).EndInit();
            this.grpUpgradeProperties.ResumeLayout(false);
            this.grpUpgradeProperties.PerformLayout();
            this.tlsUpgrades.ResumeLayout(false);
            this.tlsUpgrades.PerformLayout();
            this.grpUpgradeInformation.ResumeLayout(false);
            this.tpgDescription.ResumeLayout(false);
            this.spcDescriptions.Panel1.ResumeLayout(false);
            this.spcDescriptions.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcDescriptions)).EndInit();
            this.spcDescriptions.ResumeLayout(false);
            this.grpIdentifiedDescription.ResumeLayout(false);
            this.pnlIdentifiedString.ResumeLayout(false);
            this.pnlIdentifiedString.PerformLayout();
            this.grpUnidentifiedDescription.ResumeLayout(false);
            this.pnlUnidentifiedString.ResumeLayout(false);
            this.pnlUnidentifiedString.PerformLayout();
            this.tpgAdvanced.ResumeLayout(false);
            this.tpgComments.ResumeLayout(false);
            this.tabDiagnostics.ResumeLayout(false);
            this.tpgValidation.ResumeLayout(false);
            this.tpgDependencies.ResumeLayout(false);
            this.cmsDependencies.ResumeLayout(false);
            this.tpgHistory.ResumeLayout(false);
            this.tpgOutput.ResumeLayout(false);
            this.stsEditor.ResumeLayout(false);
            this.stsEditor.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.erpEditor)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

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
        private System.Windows.Forms.Label lblPreviewPlaceholder;
        private System.Windows.Forms.PictureBox picItemIcon;
        private System.Windows.Forms.Label lblItemName;
        private System.Windows.Forms.Label lblItemTag;
        private System.Windows.Forms.Label lblItemBaseType;
        private System.Windows.Forms.Label lblItemCategory;
        private System.Windows.Forms.Label lblItemCost;
        private System.Windows.Forms.Label lblItemPropertyCount;
        private System.Windows.Forms.Button btnRefreshPreview;

        private System.Windows.Forms.TabControl tabItem;
        private System.Windows.Forms.TabPage tpgGeneral;
        private System.Windows.Forms.TabPage tpgStatistics;
        private System.Windows.Forms.TabPage tpgProperties;
        private System.Windows.Forms.TabPage tpgAppearance;
        private System.Windows.Forms.TabPage tpgUpgrades;
        private System.Windows.Forms.TabPage tpgDescription;
        private System.Windows.Forms.TabPage tpgAdvanced;
        private System.Windows.Forms.TabPage tpgComments;

        private System.Windows.Forms.GroupBox grpIdentity;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Button btnEditName;
        private System.Windows.Forms.Label lblTag;
        private System.Windows.Forms.TextBox txtTag;
        private System.Windows.Forms.Label lblResRef;
        private System.Windows.Forms.TextBox txtResRef;
        private System.Windows.Forms.Label lblBaseItem;
        private System.Windows.Forms.ComboBox cboBaseItem;
        private System.Windows.Forms.Button btnBrowseBaseItem;
        private System.Windows.Forms.Label lblStackSize;
        private System.Windows.Forms.NumericUpDown nudStackSize;
        private System.Windows.Forms.Label lblCharges;
        private System.Windows.Forms.NumericUpDown nudCharges;
        private System.Windows.Forms.Label lblCost;
        private System.Windows.Forms.NumericUpDown nudCost;
        private System.Windows.Forms.Label lblAdditionalCost;
        private System.Windows.Forms.NumericUpDown nudAdditionalCost;

        private System.Windows.Forms.GroupBox grpFlags;
        private System.Windows.Forms.CheckBox chkPlot;
        private System.Windows.Forms.CheckBox chkIdentified;
        private System.Windows.Forms.CheckBox chkStolen;

        private System.Windows.Forms.GroupBox grpBaseItemInformation;
        private System.Windows.Forms.RichTextBox rtbBaseItemInformation;

        private System.Windows.Forms.SplitContainer spcStatistics;
        private System.Windows.Forms.Label lblBaseStatistics;
        private System.Windows.Forms.Label lblEffectiveStatistics;
        private System.Windows.Forms.PropertyGrid prgBaseStatistics;
        private System.Windows.Forms.PropertyGrid prgEffectiveStatistics;

        private System.Windows.Forms.ToolStrip tlsStatistics;
        private System.Windows.Forms.ToolStripButton tsbRefreshStatistics;
        private System.Windows.Forms.ToolStripButton tsbOpenBaseItems;
        private System.Windows.Forms.ToolStripButton tsbCopyStatistics;

        private System.Windows.Forms.ToolStrip tlsProperties;
        private System.Windows.Forms.ToolStripButton tsbAddProperty;
        private System.Windows.Forms.ToolStripButton tsbRemoveProperty;
        private System.Windows.Forms.ToolStripButton tsbDuplicateProperty;
        private System.Windows.Forms.ToolStripButton tsbMovePropertyUp;
        private System.Windows.Forms.ToolStripButton tsbMovePropertyDown;
        private System.Windows.Forms.ToolStripButton tsbClearProperties;
        private System.Windows.Forms.ToolStripButton tsbValidateProperties;

        private System.Windows.Forms.SplitContainer spcProperties;
        private System.Windows.Forms.ListView lvwProperties;
        private System.Windows.Forms.ColumnHeader colPropertyIndex;
        private System.Windows.Forms.ColumnHeader colPropertyType;
        private System.Windows.Forms.ColumnHeader colPropertySubtype;
        private System.Windows.Forms.ColumnHeader colPropertyValue;
        private System.Windows.Forms.ColumnHeader colPropertyUpgrade;

        private System.Windows.Forms.Panel pnlPropertyEditor;
        private System.Windows.Forms.Label lblPropertyEditor;
        private System.Windows.Forms.Label lblPropertyType;
        private System.Windows.Forms.ComboBox cboPropertyType;
        private System.Windows.Forms.Label lblPropertySubtype;
        private System.Windows.Forms.ComboBox cboPropertySubtype;
        private System.Windows.Forms.Label lblCostTable;
        private System.Windows.Forms.ComboBox cboCostTable;
        private System.Windows.Forms.Label lblCostValue;
        private System.Windows.Forms.ComboBox cboCostValue;
        private System.Windows.Forms.Label lblParameterTable;
        private System.Windows.Forms.ComboBox cboParameterTable;
        private System.Windows.Forms.Label lblParameterValue;
        private System.Windows.Forms.ComboBox cboParameterValue;
        private System.Windows.Forms.Label lblPropertyUpgrade;
        private System.Windows.Forms.ComboBox cboPropertyUpgrade;
        private System.Windows.Forms.Label lblPropertyChance;
        private System.Windows.Forms.NumericUpDown nudPropertyChance;
        private System.Windows.Forms.Button btnApplyProperty;
        private System.Windows.Forms.Button btnRevertProperty;
        private System.Windows.Forms.RichTextBox rtbPropertyDescription;

        private System.Windows.Forms.GroupBox grpAppearance;
        private System.Windows.Forms.Label lblModelVariation;
        private System.Windows.Forms.NumericUpDown nudModelVariation;
        private System.Windows.Forms.Label lblTextureVariation;
        private System.Windows.Forms.NumericUpDown nudTextureVariation;
        private System.Windows.Forms.Label lblBodyVariation;
        private System.Windows.Forms.NumericUpDown nudBodyVariation;
        private System.Windows.Forms.Label lblPaletteID;
        private System.Windows.Forms.NumericUpDown nudPaletteID;

        private System.Windows.Forms.GroupBox grpResolvedAppearance;
        private System.Windows.Forms.Label lblModelResource;
        private System.Windows.Forms.TextBox txtModelResource;
        private System.Windows.Forms.Label lblTextureResource;
        private System.Windows.Forms.TextBox txtTextureResource;
        private System.Windows.Forms.Label lblIconResource;
        private System.Windows.Forms.TextBox txtIconResource;
        private System.Windows.Forms.Button btnOpenModel;
        private System.Windows.Forms.Button btnOpenTexture;
        private System.Windows.Forms.Button btnOpenIcon;
        private System.Windows.Forms.Button btnResolveAppearance;

        private System.Windows.Forms.GroupBox grpIconPreview;
        private System.Windows.Forms.PictureBox picAppearanceIcon;
        private System.Windows.Forms.Label lblIconPreview;

        private System.Windows.Forms.GroupBox grpUpgradeConfiguration;
        private System.Windows.Forms.Label lblUpgradeLevel;
        private System.Windows.Forms.NumericUpDown nudUpgradeLevel;
        private System.Windows.Forms.Label lblUpgradeType;
        private System.Windows.Forms.ComboBox cboUpgradeType;
        private System.Windows.Forms.Label lblUpgradeCompatibility;
        private System.Windows.Forms.TextBox txtUpgradeCompatibility;

        private System.Windows.Forms.GroupBox grpUpgradeProperties;
        private System.Windows.Forms.ToolStrip tlsUpgrades;
        private System.Windows.Forms.ToolStripButton tsbRefreshUpgrades;
        private System.Windows.Forms.ToolStripButton tsbEditUpgradeProperty;
        private System.Windows.Forms.ToolStripButton tsbValidateUpgrades;
        private System.Windows.Forms.ListView lvwUpgradeProperties;
        private System.Windows.Forms.ColumnHeader colUpgradeID;
        private System.Windows.Forms.ColumnHeader colUpgradeName;
        private System.Windows.Forms.ColumnHeader colUpgradeProperty;
        private System.Windows.Forms.ColumnHeader colUpgradeStatus;

        private System.Windows.Forms.GroupBox grpUpgradeInformation;
        private System.Windows.Forms.RichTextBox rtbUpgradeInformation;

        private System.Windows.Forms.SplitContainer spcDescriptions;
        private System.Windows.Forms.GroupBox grpIdentifiedDescription;
        private System.Windows.Forms.GroupBox grpUnidentifiedDescription;
        private System.Windows.Forms.RichTextBox rtbIdentifiedDescription;
        private System.Windows.Forms.RichTextBox rtbUnidentifiedDescription;

        private System.Windows.Forms.Panel pnlIdentifiedString;
        private System.Windows.Forms.Label lblIdentifiedStringRef;
        private System.Windows.Forms.TextBox txtIdentifiedStringRef;
        private System.Windows.Forms.Button btnResolveIdentifiedString;
        private System.Windows.Forms.Button btnEditIdentifiedStrings;

        private System.Windows.Forms.Panel pnlUnidentifiedString;
        private System.Windows.Forms.Label lblUnidentifiedStringRef;
        private System.Windows.Forms.TextBox txtUnidentifiedStringRef;
        private System.Windows.Forms.Button btnResolveUnidentifiedString;
        private System.Windows.Forms.Button btnEditUnidentifiedStrings;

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

        private System.Windows.Forms.ContextMenuStrip cmsProperties;
        private System.Windows.Forms.ToolStripMenuItem mnuPropertyAdd;
        private System.Windows.Forms.ToolStripMenuItem mnuPropertyEdit;
        private System.Windows.Forms.ToolStripMenuItem mnuPropertyDuplicate;
        private System.Windows.Forms.ToolStripMenuItem mnuPropertyRemove;
        private System.Windows.Forms.ToolStripSeparator mnuPropertySeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuPropertyMoveUp;
        private System.Windows.Forms.ToolStripMenuItem mnuPropertyMoveDown;
        private System.Windows.Forms.ToolStripSeparator mnuPropertySeparator2;
        private System.Windows.Forms.ToolStripMenuItem mnuPropertyCopy;
        private System.Windows.Forms.ToolStripMenuItem mnuPropertyPaste;

        private System.Windows.Forms.ContextMenuStrip cmsDependencies;
        private System.Windows.Forms.ToolStripMenuItem mnuDependencyOpen;
        private System.Windows.Forms.ToolStripMenuItem mnuDependencyCopy;
        private System.Windows.Forms.ToolStripMenuItem mnuDependencyRefresh;

        private System.Windows.Forms.StatusStrip stsEditor;
        private System.Windows.Forms.ToolStripStatusLabel stlStatus;
        private System.Windows.Forms.ToolStripStatusLabel stlBaseItem;
        private System.Windows.Forms.ToolStripStatusLabel stlProperties;
        private System.Windows.Forms.ToolStripStatusLabel stlCost;
        private System.Windows.Forms.ToolStripStatusLabel stlModified;
        private System.Windows.Forms.ToolStripProgressBar stpProgress;

        private System.Windows.Forms.OpenFileDialog ofdItem;
        private System.Windows.Forms.SaveFileDialog sfdItem;
        private System.Windows.Forms.OpenFileDialog ofdImport;
        private System.Windows.Forms.SaveFileDialog sfdExport;

        private System.Windows.Forms.ToolTip ttpEditor;
        private System.Windows.Forms.ErrorProvider erpEditor;
    }
}