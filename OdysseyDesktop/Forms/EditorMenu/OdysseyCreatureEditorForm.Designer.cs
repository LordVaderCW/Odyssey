namespace OdysseyDesktop.Forms.EditorMenu
{
    partial class OdysseyCreatureEditorForm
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
            this.ofdCreature = new System.Windows.Forms.OpenFileDialog();
            this.sfdCreature = new System.Windows.Forms.SaveFileDialog();
            this.ofdItem = new System.Windows.Forms.OpenFileDialog();
            this.ofdDialogue = new System.Windows.Forms.OpenFileDialog();
            this.ofdScript = new System.Windows.Forms.OpenFileDialog();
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
            this.picPortrait = new System.Windows.Forms.PictureBox();
            this.lblCreatureName = new System.Windows.Forms.Label();
            this.lblCreatureTag = new System.Windows.Forms.Label();
            this.lblCreatureAppearance = new System.Windows.Forms.Label();
            this.lblCreatureFaction = new System.Windows.Forms.Label();
            this.lblCreatureLevel = new System.Windows.Forms.Label();
            this.lblCreatureCR = new System.Windows.Forms.Label();
            this.btnRefreshPreview = new System.Windows.Forms.Button();
            this.lblOverview = new System.Windows.Forms.Label();
            this.tabCreature = new System.Windows.Forms.TabControl();
            this.tpgGeneral = new System.Windows.Forms.TabPage();
            this.grpIdentity = new System.Windows.Forms.GroupBox();
            this.lblFirstName = new System.Windows.Forms.Label();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.btnFirstName = new System.Windows.Forms.Button();
            this.lblLastName = new System.Windows.Forms.Label();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.btnLastName = new System.Windows.Forms.Button();
            this.lblTag = new System.Windows.Forms.Label();
            this.txtTag = new System.Windows.Forms.TextBox();
            this.lblResRef = new System.Windows.Forms.Label();
            this.txtResRef = new System.Windows.Forms.TextBox();
            this.lblConversation = new System.Windows.Forms.Label();
            this.txtConversation = new System.Windows.Forms.TextBox();
            this.btnConversation = new System.Windows.Forms.Button();
            this.lblFaction = new System.Windows.Forms.Label();
            this.cboFaction = new System.Windows.Forms.ComboBox();
            this.lblChallengeRating = new System.Windows.Forms.Label();
            this.nudChallengeRating = new System.Windows.Forms.NumericUpDown();
            this.lblAlignment = new System.Windows.Forms.Label();
            this.nudAlignment = new System.Windows.Forms.NumericUpDown();
            this.grpCreatureFlags = new System.Windows.Forms.GroupBox();
            this.chkPlot = new System.Windows.Forms.CheckBox();
            this.chkImmortal = new System.Windows.Forms.CheckBox();
            this.chkDisarmable = new System.Windows.Forms.CheckBox();
            this.chkNoPermanentDeath = new System.Windows.Forms.CheckBox();
            this.chkInterruptable = new System.Windows.Forms.CheckBox();
            this.chkIsPC = new System.Windows.Forms.CheckBox();
            this.chkNotReorienting = new System.Windows.Forms.CheckBox();
            this.grpDescription = new System.Windows.Forms.GroupBox();
            this.rtbDescription = new System.Windows.Forms.RichTextBox();
            this.tpgAttributes = new System.Windows.Forms.TabPage();
            this.grpAttributes = new System.Windows.Forms.GroupBox();
            this.lblStrength = new System.Windows.Forms.Label();
            this.lblDexterity = new System.Windows.Forms.Label();
            this.lblConstitution = new System.Windows.Forms.Label();
            this.lblIntelligence = new System.Windows.Forms.Label();
            this.lblWisdom = new System.Windows.Forms.Label();
            this.lblCharisma = new System.Windows.Forms.Label();
            this.nudStrength = new System.Windows.Forms.NumericUpDown();
            this.nudDexterity = new System.Windows.Forms.NumericUpDown();
            this.nudConstitution = new System.Windows.Forms.NumericUpDown();
            this.nudIntelligence = new System.Windows.Forms.NumericUpDown();
            this.nudWisdom = new System.Windows.Forms.NumericUpDown();
            this.nudCharisma = new System.Windows.Forms.NumericUpDown();
            this.lblStrengthModifier = new System.Windows.Forms.Label();
            this.lblDexterityModifier = new System.Windows.Forms.Label();
            this.lblConstitutionModifier = new System.Windows.Forms.Label();
            this.lblIntelligenceModifier = new System.Windows.Forms.Label();
            this.lblWisdomModifier = new System.Windows.Forms.Label();
            this.lblCharismaModifier = new System.Windows.Forms.Label();
            this.btnResetAttributes = new System.Windows.Forms.Button();
            this.grpAttributeSummary = new System.Windows.Forms.GroupBox();
            this.prgAttributeSummary = new System.Windows.Forms.PropertyGrid();
            this.tpgCombat = new System.Windows.Forms.TabPage();
            this.grpVitalStatistics = new System.Windows.Forms.GroupBox();
            this.lblBaseHitPoints = new System.Windows.Forms.Label();
            this.lblCurrentHitPoints = new System.Windows.Forms.Label();
            this.lblMaximumHitPoints = new System.Windows.Forms.Label();
            this.lblCurrentForcePoints = new System.Windows.Forms.Label();
            this.lblMaximumForcePoints = new System.Windows.Forms.Label();
            this.nudBaseHitPoints = new System.Windows.Forms.NumericUpDown();
            this.nudCurrentHitPoints = new System.Windows.Forms.NumericUpDown();
            this.nudMaximumHitPoints = new System.Windows.Forms.NumericUpDown();
            this.nudCurrentForcePoints = new System.Windows.Forms.NumericUpDown();
            this.nudMaximumForcePoints = new System.Windows.Forms.NumericUpDown();
            this.grpSavingThrows = new System.Windows.Forms.GroupBox();
            this.lblFortitude = new System.Windows.Forms.Label();
            this.lblReflex = new System.Windows.Forms.Label();
            this.lblWill = new System.Windows.Forms.Label();
            this.nudFortitude = new System.Windows.Forms.NumericUpDown();
            this.nudReflex = new System.Windows.Forms.NumericUpDown();
            this.nudWill = new System.Windows.Forms.NumericUpDown();
            this.grpCombatProperties = new System.Windows.Forms.GroupBox();
            this.prgCombatProperties = new System.Windows.Forms.PropertyGrid();
            this.tpgClasses = new System.Windows.Forms.TabPage();
            this.spcClasses = new System.Windows.Forms.SplitContainer();
            this.lvwClasses = new System.Windows.Forms.ListView();
            this.colClassID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colClassName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colClassLevel = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.prgClassProperties = new System.Windows.Forms.PropertyGrid();
            this.tlsClasses = new System.Windows.Forms.ToolStrip();
            this.tsbAddClass = new System.Windows.Forms.ToolStripButton();
            this.tsbRemoveClass = new System.Windows.Forms.ToolStripButton();
            this.tsbMoveClassUp = new System.Windows.Forms.ToolStripButton();
            this.tsbMoveClassDown = new System.Windows.Forms.ToolStripButton();
            this.tpgSkills = new System.Windows.Forms.TabPage();
            this.dgvSkills = new System.Windows.Forms.DataGridView();
            this.colSkillID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSkillName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSkillRank = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSkillAbility = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSkillModifier = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSkillTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tlsSkills = new System.Windows.Forms.ToolStrip();
            this.tsbResetSkills = new System.Windows.Forms.ToolStripButton();
            this.tsbRefreshSkills = new System.Windows.Forms.ToolStripButton();
            this.tpgFeats = new System.Windows.Forms.TabPage();
            this.spcFeats = new System.Windows.Forms.SplitContainer();
            this.lvwAvailableFeats = new System.Windows.Forms.ListView();
            this.colAvailableFeatID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colAvailableFeatName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.txtFeatSearch = new System.Windows.Forms.TextBox();
            this.lblAvailableFeats = new System.Windows.Forms.Label();
            this.lvwAssignedFeats = new System.Windows.Forms.ListView();
            this.colAssignedFeatID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colAssignedFeatName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lblAssignedFeats = new System.Windows.Forms.Label();
            this.pnlFeatActions = new System.Windows.Forms.Panel();
            this.btnAddFeat = new System.Windows.Forms.Button();
            this.btnRemoveFeat = new System.Windows.Forms.Button();
            this.rtbFeatDescription = new System.Windows.Forms.RichTextBox();
            this.tpgPowers = new System.Windows.Forms.TabPage();
            this.spcPowers = new System.Windows.Forms.SplitContainer();
            this.lvwAvailablePowers = new System.Windows.Forms.ListView();
            this.colAvailablePowerID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colAvailablePowerName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.txtPowerSearch = new System.Windows.Forms.TextBox();
            this.lblAvailablePowers = new System.Windows.Forms.Label();
            this.lvwAssignedPowers = new System.Windows.Forms.ListView();
            this.colAssignedPowerID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colAssignedPowerName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colAssignedPowerClass = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lblAssignedPowers = new System.Windows.Forms.Label();
            this.pnlPowerActions = new System.Windows.Forms.Panel();
            this.lblPowerClass = new System.Windows.Forms.Label();
            this.cboPowerClass = new System.Windows.Forms.ComboBox();
            this.btnAddPower = new System.Windows.Forms.Button();
            this.btnRemovePower = new System.Windows.Forms.Button();
            this.rtbPowerDescription = new System.Windows.Forms.RichTextBox();
            this.tpgAppearance = new System.Windows.Forms.TabPage();
            this.grpAppearance = new System.Windows.Forms.GroupBox();
            this.lblAppearance = new System.Windows.Forms.Label();
            this.cboAppearance = new System.Windows.Forms.ComboBox();
            this.lblPortrait = new System.Windows.Forms.Label();
            this.cboPortrait = new System.Windows.Forms.ComboBox();
            this.lblGender = new System.Windows.Forms.Label();
            this.cboGender = new System.Windows.Forms.ComboBox();
            this.lblRace = new System.Windows.Forms.Label();
            this.cboRace = new System.Windows.Forms.ComboBox();
            this.lblSoundset = new System.Windows.Forms.Label();
            this.cboSoundset = new System.Windows.Forms.ComboBox();
            this.lblBodyBag = new System.Windows.Forms.Label();
            this.cboBodyBag = new System.Windows.Forms.ComboBox();
            this.lblWalkRate = new System.Windows.Forms.Label();
            this.cboWalkRate = new System.Windows.Forms.ComboBox();
            this.lblPhenotype = new System.Windows.Forms.Label();
            this.cboPhenotype = new System.Windows.Forms.ComboBox();
            this.grpAppearanceProperties = new System.Windows.Forms.GroupBox();
            this.prgAppearanceProperties = new System.Windows.Forms.PropertyGrid();
            this.tpgInventory = new System.Windows.Forms.TabPage();
            this.spcInventory = new System.Windows.Forms.SplitContainer();
            this.lvwInventory = new System.Windows.Forms.ListView();
            this.colInventoryResRef = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colInventoryName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colInventoryQuantity = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colInventoryDroppable = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colInventoryStatus = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cmsInventory = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuInventoryAdd = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuInventoryRemove = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuInventoryDuplicate = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuInventoryOpenResource = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuInventoryProperties = new System.Windows.Forms.ToolStripMenuItem();
            this.prgInventoryItem = new System.Windows.Forms.PropertyGrid();
            this.tlsInventory = new System.Windows.Forms.ToolStrip();
            this.tsbAddInventoryItem = new System.Windows.Forms.ToolStripButton();
            this.tsbRemoveInventoryItem = new System.Windows.Forms.ToolStripButton();
            this.tsbDuplicateInventoryItem = new System.Windows.Forms.ToolStripButton();
            this.tsbClearInventory = new System.Windows.Forms.ToolStripButton();
            this.tsbValidateInventory = new System.Windows.Forms.ToolStripButton();
            this.tpgEquipment = new System.Windows.Forms.TabPage();
            this.spcEquipment = new System.Windows.Forms.SplitContainer();
            this.lvwEquipment = new System.Windows.Forms.ListView();
            this.colEquipmentSlot = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colEquipmentResRef = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colEquipmentName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colEquipmentStatus = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cmsEquipment = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuEquipmentAssign = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEquipmentRemove = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEquipmentOpenResource = new System.Windows.Forms.ToolStripMenuItem();
            this.prgEquipmentItem = new System.Windows.Forms.PropertyGrid();
            this.tlsEquipment = new System.Windows.Forms.ToolStrip();
            this.tsbEquipItem = new System.Windows.Forms.ToolStripButton();
            this.tsbUnequipItem = new System.Windows.Forms.ToolStripButton();
            this.tsbClearEquipment = new System.Windows.Forms.ToolStripButton();
            this.tsbValidateEquipment = new System.Windows.Forms.ToolStripButton();
            this.tpgScripts = new System.Windows.Forms.TabPage();
            this.dgvScripts = new System.Windows.Forms.DataGridView();
            this.colScriptEvent = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colScriptField = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colScriptResRef = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colScriptBrowse = new System.Windows.Forms.DataGridViewButtonColumn();
            this.tlsScripts = new System.Windows.Forms.ToolStrip();
            this.tsbBrowseScript = new System.Windows.Forms.ToolStripButton();
            this.tsbOpenScript = new System.Windows.Forms.ToolStripButton();
            this.tsbClearScript = new System.Windows.Forms.ToolStripButton();
            this.tsbValidateScripts = new System.Windows.Forms.ToolStripButton();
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
            this.stlLevel = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlClasses = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlFeats = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlPowers = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlInventory = new System.Windows.Forms.ToolStripStatusLabel();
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
            ((System.ComponentModel.ISupportInitialize)(this.picPortrait)).BeginInit();
            this.tabCreature.SuspendLayout();
            this.tpgGeneral.SuspendLayout();
            this.grpIdentity.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudChallengeRating)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAlignment)).BeginInit();
            this.grpCreatureFlags.SuspendLayout();
            this.grpDescription.SuspendLayout();
            this.tpgAttributes.SuspendLayout();
            this.grpAttributes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudStrength)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDexterity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudConstitution)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudIntelligence)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudWisdom)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCharisma)).BeginInit();
            this.grpAttributeSummary.SuspendLayout();
            this.tpgCombat.SuspendLayout();
            this.grpVitalStatistics.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudBaseHitPoints)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCurrentHitPoints)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMaximumHitPoints)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCurrentForcePoints)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMaximumForcePoints)).BeginInit();
            this.grpSavingThrows.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudFortitude)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudReflex)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudWill)).BeginInit();
            this.grpCombatProperties.SuspendLayout();
            this.tpgClasses.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcClasses)).BeginInit();
            this.spcClasses.Panel1.SuspendLayout();
            this.spcClasses.Panel2.SuspendLayout();
            this.spcClasses.SuspendLayout();
            this.tlsClasses.SuspendLayout();
            this.tpgSkills.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSkills)).BeginInit();
            this.tlsSkills.SuspendLayout();
            this.tpgFeats.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcFeats)).BeginInit();
            this.spcFeats.Panel1.SuspendLayout();
            this.spcFeats.Panel2.SuspendLayout();
            this.spcFeats.SuspendLayout();
            this.pnlFeatActions.SuspendLayout();
            this.tpgPowers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcPowers)).BeginInit();
            this.spcPowers.Panel1.SuspendLayout();
            this.spcPowers.Panel2.SuspendLayout();
            this.spcPowers.SuspendLayout();
            this.pnlPowerActions.SuspendLayout();
            this.tpgAppearance.SuspendLayout();
            this.grpAppearance.SuspendLayout();
            this.grpAppearanceProperties.SuspendLayout();
            this.tpgInventory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcInventory)).BeginInit();
            this.spcInventory.Panel1.SuspendLayout();
            this.spcInventory.Panel2.SuspendLayout();
            this.spcInventory.SuspendLayout();
            this.cmsInventory.SuspendLayout();
            this.tlsInventory.SuspendLayout();
            this.tpgEquipment.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcEquipment)).BeginInit();
            this.spcEquipment.Panel1.SuspendLayout();
            this.spcEquipment.Panel2.SuspendLayout();
            this.spcEquipment.SuspendLayout();
            this.cmsEquipment.SuspendLayout();
            this.tlsEquipment.SuspendLayout();
            this.tpgScripts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvScripts)).BeginInit();
            this.tlsScripts.SuspendLayout();
            this.tpgAdvanced.SuspendLayout();
            this.tpgComments.SuspendLayout();
            this.tabDiagnostics.SuspendLayout();
            this.tpgValidation.SuspendLayout();
            this.tpgDependencies.SuspendLayout();
            this.tpgHistory.SuspendLayout();
            this.tpgOutput.SuspendLayout();
            this.stsEditor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.erpEditor)).BeginInit();
            this.SuspendLayout();
            // 
            // ofdCreature
            // 
            this.ofdCreature.Filter = "Creature Templates (*.utc)|*.utc|All Files (*.*)|*.*";
            this.ofdCreature.RestoreDirectory = true;
            this.ofdCreature.Title = "Open Creature Template";
            // 
            // sfdCreature
            // 
            this.sfdCreature.DefaultExt = "utc";
            this.sfdCreature.Filter = "Creature Templates (*.utc)|*.utc";
            this.sfdCreature.RestoreDirectory = true;
            this.sfdCreature.Title = "Save Creature Template";
            // 
            // ofdItem
            // 
            this.ofdItem.Filter = "Item Templates (*.uti)|*.uti|All Files (*.*)|*.*";
            this.ofdItem.RestoreDirectory = true;
            this.ofdItem.Title = "Select Item Template";
            // 
            // ofdDialogue
            // 
            this.ofdDialogue.Filter = "Dialogue Resources (*.dlg)|*.dlg|All Files (*.*)|*.*";
            this.ofdDialogue.RestoreDirectory = true;
            this.ofdDialogue.Title = "Select Creature Dialogue";
            // 
            // ofdScript
            // 
            this.ofdScript.Filter = "Compiled Scripts (*.ncs)|*.ncs|Script Source (*.nss)|*.nss|All Files (*.*)|*.*";
            this.ofdScript.RestoreDirectory = true;
            this.ofdScript.Title = "Select Creature Script";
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
            this.tlsEditor.Size = new System.Drawing.Size(1221, 25);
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
            this.pnlResource.Size = new System.Drawing.Size(1205, 40);
            this.pnlResource.TabIndex = 3;
            // 
            // lblResource
            // 
            this.lblResource.AutoEllipsis = true;
            this.lblResource.Location = new System.Drawing.Point(10, 11);
            this.lblResource.Name = "lblResource";
            this.lblResource.Size = new System.Drawing.Size(420, 18);
            this.lblResource.TabIndex = 0;
            this.lblResource.Text = "Resource: No creature loaded";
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
            this.spcMain.Size = new System.Drawing.Size(1205, 608);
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
            this.spcWorkspace.Panel2.Controls.Add(this.tabCreature);
            this.spcWorkspace.Panel2MinSize = 540;
            this.spcWorkspace.Size = new System.Drawing.Size(1205, 440);
            this.spcWorkspace.SplitterDistance = 228;
            this.spcWorkspace.SplitterWidth = 6;
            this.spcWorkspace.TabIndex = 0;
            // 
            // pnlOverview
            // 
            this.pnlOverview.AutoScroll = true;
            this.pnlOverview.AutoScrollMinSize = new System.Drawing.Size(220, 410);
            this.pnlOverview.Controls.Add(this.pnlModelPreview);
            this.pnlOverview.Controls.Add(this.picPortrait);
            this.pnlOverview.Controls.Add(this.lblCreatureName);
            this.pnlOverview.Controls.Add(this.lblCreatureTag);
            this.pnlOverview.Controls.Add(this.lblCreatureAppearance);
            this.pnlOverview.Controls.Add(this.lblCreatureFaction);
            this.pnlOverview.Controls.Add(this.lblCreatureLevel);
            this.pnlOverview.Controls.Add(this.lblCreatureCR);
            this.pnlOverview.Controls.Add(this.btnRefreshPreview);
            this.pnlOverview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlOverview.Location = new System.Drawing.Point(0, 24);
            this.pnlOverview.Name = "pnlOverview";
            this.pnlOverview.Size = new System.Drawing.Size(228, 416);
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
            this.lblPreviewPlaceholder.Text = "Creature Model Preview\r\n\r\nNo model loaded";
            this.lblPreviewPlaceholder.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // picPortrait
            // 
            this.picPortrait.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.picPortrait.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picPortrait.Location = new System.Drawing.Point(8, 206);
            this.picPortrait.Name = "picPortrait";
            this.picPortrait.Size = new System.Drawing.Size(64, 64);
            this.picPortrait.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picPortrait.TabIndex = 1;
            this.picPortrait.TabStop = false;
            // 
            // lblCreatureName
            // 
            this.lblCreatureName.AutoEllipsis = true;
            this.lblCreatureName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblCreatureName.Location = new System.Drawing.Point(80, 208);
            this.lblCreatureName.Name = "lblCreatureName";
            this.lblCreatureName.Size = new System.Drawing.Size(136, 32);
            this.lblCreatureName.TabIndex = 2;
            this.lblCreatureName.Text = "No creature loaded";
            // 
            // lblCreatureTag
            // 
            this.lblCreatureTag.AutoEllipsis = true;
            this.lblCreatureTag.Location = new System.Drawing.Point(80, 244);
            this.lblCreatureTag.Name = "lblCreatureTag";
            this.lblCreatureTag.Size = new System.Drawing.Size(136, 24);
            this.lblCreatureTag.TabIndex = 3;
            this.lblCreatureTag.Text = "Tag: --";
            // 
            // lblCreatureAppearance
            // 
            this.lblCreatureAppearance.AutoEllipsis = true;
            this.lblCreatureAppearance.Location = new System.Drawing.Point(8, 280);
            this.lblCreatureAppearance.Name = "lblCreatureAppearance";
            this.lblCreatureAppearance.Size = new System.Drawing.Size(208, 20);
            this.lblCreatureAppearance.TabIndex = 4;
            this.lblCreatureAppearance.Text = "Appearance: --";
            // 
            // lblCreatureFaction
            // 
            this.lblCreatureFaction.AutoEllipsis = true;
            this.lblCreatureFaction.Location = new System.Drawing.Point(8, 302);
            this.lblCreatureFaction.Name = "lblCreatureFaction";
            this.lblCreatureFaction.Size = new System.Drawing.Size(208, 20);
            this.lblCreatureFaction.TabIndex = 5;
            this.lblCreatureFaction.Text = "Faction: --";
            // 
            // lblCreatureLevel
            // 
            this.lblCreatureLevel.Location = new System.Drawing.Point(8, 324);
            this.lblCreatureLevel.Name = "lblCreatureLevel";
            this.lblCreatureLevel.Size = new System.Drawing.Size(208, 20);
            this.lblCreatureLevel.TabIndex = 6;
            this.lblCreatureLevel.Text = "Total Level: --";
            // 
            // lblCreatureCR
            // 
            this.lblCreatureCR.Location = new System.Drawing.Point(8, 346);
            this.lblCreatureCR.Name = "lblCreatureCR";
            this.lblCreatureCR.Size = new System.Drawing.Size(208, 20);
            this.lblCreatureCR.TabIndex = 7;
            this.lblCreatureCR.Text = "Challenge Rating: --";
            // 
            // btnRefreshPreview
            // 
            this.btnRefreshPreview.Location = new System.Drawing.Point(8, 374);
            this.btnRefreshPreview.Name = "btnRefreshPreview";
            this.btnRefreshPreview.Size = new System.Drawing.Size(208, 28);
            this.btnRefreshPreview.TabIndex = 8;
            this.btnRefreshPreview.Text = "Refresh Creature Preview";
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
            this.lblOverview.Size = new System.Drawing.Size(228, 24);
            this.lblOverview.TabIndex = 1;
            this.lblOverview.Text = "Creature Overview";
            this.lblOverview.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tabCreature
            // 
            this.tabCreature.Controls.Add(this.tpgGeneral);
            this.tabCreature.Controls.Add(this.tpgAttributes);
            this.tabCreature.Controls.Add(this.tpgCombat);
            this.tabCreature.Controls.Add(this.tpgClasses);
            this.tabCreature.Controls.Add(this.tpgSkills);
            this.tabCreature.Controls.Add(this.tpgFeats);
            this.tabCreature.Controls.Add(this.tpgPowers);
            this.tabCreature.Controls.Add(this.tpgAppearance);
            this.tabCreature.Controls.Add(this.tpgInventory);
            this.tabCreature.Controls.Add(this.tpgEquipment);
            this.tabCreature.Controls.Add(this.tpgScripts);
            this.tabCreature.Controls.Add(this.tpgAdvanced);
            this.tabCreature.Controls.Add(this.tpgComments);
            this.tabCreature.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabCreature.Location = new System.Drawing.Point(0, 0);
            this.tabCreature.Multiline = true;
            this.tabCreature.Name = "tabCreature";
            this.tabCreature.SelectedIndex = 0;
            this.tabCreature.Size = new System.Drawing.Size(971, 440);
            this.tabCreature.TabIndex = 0;
            // 
            // tpgGeneral
            // 
            this.tpgGeneral.AutoScroll = true;
            this.tpgGeneral.AutoScrollMinSize = new System.Drawing.Size(760, 390);
            this.tpgGeneral.Controls.Add(this.grpIdentity);
            this.tpgGeneral.Controls.Add(this.grpCreatureFlags);
            this.tpgGeneral.Controls.Add(this.grpDescription);
            this.tpgGeneral.Location = new System.Drawing.Point(4, 22);
            this.tpgGeneral.Name = "tpgGeneral";
            this.tpgGeneral.Size = new System.Drawing.Size(963, 414);
            this.tpgGeneral.TabIndex = 0;
            this.tpgGeneral.Text = "General";
            this.tpgGeneral.UseVisualStyleBackColor = true;
            // 
            // grpIdentity
            // 
            this.grpIdentity.Controls.Add(this.lblFirstName);
            this.grpIdentity.Controls.Add(this.txtFirstName);
            this.grpIdentity.Controls.Add(this.btnFirstName);
            this.grpIdentity.Controls.Add(this.lblLastName);
            this.grpIdentity.Controls.Add(this.txtLastName);
            this.grpIdentity.Controls.Add(this.btnLastName);
            this.grpIdentity.Controls.Add(this.lblTag);
            this.grpIdentity.Controls.Add(this.txtTag);
            this.grpIdentity.Controls.Add(this.lblResRef);
            this.grpIdentity.Controls.Add(this.txtResRef);
            this.grpIdentity.Controls.Add(this.lblConversation);
            this.grpIdentity.Controls.Add(this.txtConversation);
            this.grpIdentity.Controls.Add(this.btnConversation);
            this.grpIdentity.Controls.Add(this.lblFaction);
            this.grpIdentity.Controls.Add(this.cboFaction);
            this.grpIdentity.Controls.Add(this.lblChallengeRating);
            this.grpIdentity.Controls.Add(this.nudChallengeRating);
            this.grpIdentity.Controls.Add(this.lblAlignment);
            this.grpIdentity.Controls.Add(this.nudAlignment);
            this.grpIdentity.Location = new System.Drawing.Point(8, 8);
            this.grpIdentity.Name = "grpIdentity";
            this.grpIdentity.Size = new System.Drawing.Size(450, 266);
            this.grpIdentity.TabIndex = 0;
            this.grpIdentity.TabStop = false;
            this.grpIdentity.Text = "Creature Identity";
            // 
            // lblFirstName
            // 
            this.lblFirstName.AutoSize = true;
            this.lblFirstName.Location = new System.Drawing.Point(12, 25);
            this.lblFirstName.Name = "lblFirstName";
            this.lblFirstName.Size = new System.Drawing.Size(60, 13);
            this.lblFirstName.TabIndex = 0;
            this.lblFirstName.Text = "First Name:";
            // 
            // txtFirstName
            // 
            this.txtFirstName.Location = new System.Drawing.Point(140, 22);
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Size = new System.Drawing.Size(254, 20);
            this.txtFirstName.TabIndex = 1;
            // 
            // btnFirstName
            // 
            this.btnFirstName.Location = new System.Drawing.Point(400, 20);
            this.btnFirstName.Name = "btnFirstName";
            this.btnFirstName.Size = new System.Drawing.Size(36, 24);
            this.btnFirstName.TabIndex = 2;
            this.btnFirstName.Text = "...";
            this.ttpEditor.SetToolTip(this.btnFirstName, "Edit the first name localised string.");
            this.btnFirstName.UseVisualStyleBackColor = true;
            // 
            // lblLastName
            // 
            this.lblLastName.AutoSize = true;
            this.lblLastName.Location = new System.Drawing.Point(12, 55);
            this.lblLastName.Name = "lblLastName";
            this.lblLastName.Size = new System.Drawing.Size(61, 13);
            this.lblLastName.TabIndex = 3;
            this.lblLastName.Text = "Last Name:";
            // 
            // txtLastName
            // 
            this.txtLastName.Location = new System.Drawing.Point(140, 52);
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.Size = new System.Drawing.Size(254, 20);
            this.txtLastName.TabIndex = 4;
            // 
            // btnLastName
            // 
            this.btnLastName.Location = new System.Drawing.Point(400, 50);
            this.btnLastName.Name = "btnLastName";
            this.btnLastName.Size = new System.Drawing.Size(36, 24);
            this.btnLastName.TabIndex = 5;
            this.btnLastName.Text = "...";
            this.ttpEditor.SetToolTip(this.btnLastName, "Edit the last name localised string.");
            this.btnLastName.UseVisualStyleBackColor = true;
            // 
            // lblTag
            // 
            this.lblTag.AutoSize = true;
            this.lblTag.Location = new System.Drawing.Point(12, 85);
            this.lblTag.Name = "lblTag";
            this.lblTag.Size = new System.Drawing.Size(29, 13);
            this.lblTag.TabIndex = 6;
            this.lblTag.Text = "Tag:";
            // 
            // txtTag
            // 
            this.txtTag.Location = new System.Drawing.Point(140, 82);
            this.txtTag.Name = "txtTag";
            this.txtTag.Size = new System.Drawing.Size(296, 20);
            this.txtTag.TabIndex = 7;
            this.ttpEditor.SetToolTip(this.txtTag, "Tag used to identify this creature within game scripts.");
            // 
            // lblResRef
            // 
            this.lblResRef.AutoSize = true;
            this.lblResRef.Location = new System.Drawing.Point(12, 115);
            this.lblResRef.Name = "lblResRef";
            this.lblResRef.Size = new System.Drawing.Size(93, 13);
            this.lblResRef.TabIndex = 8;
            this.lblResRef.Text = "Template ResRef:";
            // 
            // txtResRef
            // 
            this.txtResRef.Location = new System.Drawing.Point(140, 112);
            this.txtResRef.MaxLength = 16;
            this.txtResRef.Name = "txtResRef";
            this.txtResRef.Size = new System.Drawing.Size(296, 20);
            this.txtResRef.TabIndex = 9;
            this.ttpEditor.SetToolTip(this.txtResRef, "Creature template resource reference. Maximum 16 characters.");
            // 
            // lblConversation
            // 
            this.lblConversation.AutoSize = true;
            this.lblConversation.Location = new System.Drawing.Point(12, 145);
            this.lblConversation.Name = "lblConversation";
            this.lblConversation.Size = new System.Drawing.Size(72, 13);
            this.lblConversation.TabIndex = 10;
            this.lblConversation.Text = "Conversation:";
            // 
            // txtConversation
            // 
            this.txtConversation.Location = new System.Drawing.Point(140, 142);
            this.txtConversation.MaxLength = 16;
            this.txtConversation.Name = "txtConversation";
            this.txtConversation.Size = new System.Drawing.Size(254, 20);
            this.txtConversation.TabIndex = 11;
            // 
            // btnConversation
            // 
            this.btnConversation.Location = new System.Drawing.Point(400, 140);
            this.btnConversation.Name = "btnConversation";
            this.btnConversation.Size = new System.Drawing.Size(36, 24);
            this.btnConversation.TabIndex = 12;
            this.btnConversation.Text = "...";
            this.btnConversation.UseVisualStyleBackColor = true;
            // 
            // lblFaction
            // 
            this.lblFaction.AutoSize = true;
            this.lblFaction.Location = new System.Drawing.Point(12, 175);
            this.lblFaction.Name = "lblFaction";
            this.lblFaction.Size = new System.Drawing.Size(45, 13);
            this.lblFaction.TabIndex = 13;
            this.lblFaction.Text = "Faction:";
            // 
            // cboFaction
            // 
            this.cboFaction.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFaction.Location = new System.Drawing.Point(140, 172);
            this.cboFaction.Name = "cboFaction";
            this.cboFaction.Size = new System.Drawing.Size(296, 21);
            this.cboFaction.TabIndex = 14;
            this.ttpEditor.SetToolTip(this.cboFaction, "Faction associated with the selected game or module.");
            // 
            // lblChallengeRating
            // 
            this.lblChallengeRating.AutoSize = true;
            this.lblChallengeRating.Location = new System.Drawing.Point(12, 205);
            this.lblChallengeRating.Name = "lblChallengeRating";
            this.lblChallengeRating.Size = new System.Drawing.Size(91, 13);
            this.lblChallengeRating.TabIndex = 15;
            this.lblChallengeRating.Text = "Challenge Rating:";
            // 
            // nudChallengeRating
            // 
            this.nudChallengeRating.DecimalPlaces = 2;
            this.nudChallengeRating.Increment = new decimal(new int[] {
            25,
            0,
            0,
            131072});
            this.nudChallengeRating.Location = new System.Drawing.Point(140, 202);
            this.nudChallengeRating.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudChallengeRating.Name = "nudChallengeRating";
            this.nudChallengeRating.Size = new System.Drawing.Size(110, 20);
            this.nudChallengeRating.TabIndex = 16;
            // 
            // lblAlignment
            // 
            this.lblAlignment.AutoSize = true;
            this.lblAlignment.Location = new System.Drawing.Point(12, 235);
            this.lblAlignment.Name = "lblAlignment";
            this.lblAlignment.Size = new System.Drawing.Size(56, 13);
            this.lblAlignment.TabIndex = 17;
            this.lblAlignment.Text = "Alignment:";
            // 
            // nudAlignment
            // 
            this.nudAlignment.Location = new System.Drawing.Point(140, 232);
            this.nudAlignment.Name = "nudAlignment";
            this.nudAlignment.Size = new System.Drawing.Size(110, 20);
            this.nudAlignment.TabIndex = 18;
            this.ttpEditor.SetToolTip(this.nudAlignment, "Alignment value from 0 (Dark Side) to 100 (Light Side).");
            this.nudAlignment.Value = new decimal(new int[] {
            50,
            0,
            0,
            0});
            // 
            // grpCreatureFlags
            // 
            this.grpCreatureFlags.Controls.Add(this.chkPlot);
            this.grpCreatureFlags.Controls.Add(this.chkImmortal);
            this.grpCreatureFlags.Controls.Add(this.chkDisarmable);
            this.grpCreatureFlags.Controls.Add(this.chkNoPermanentDeath);
            this.grpCreatureFlags.Controls.Add(this.chkInterruptable);
            this.grpCreatureFlags.Controls.Add(this.chkIsPC);
            this.grpCreatureFlags.Controls.Add(this.chkNotReorienting);
            this.grpCreatureFlags.Location = new System.Drawing.Point(466, 8);
            this.grpCreatureFlags.Name = "grpCreatureFlags";
            this.grpCreatureFlags.Size = new System.Drawing.Size(286, 266);
            this.grpCreatureFlags.TabIndex = 1;
            this.grpCreatureFlags.TabStop = false;
            this.grpCreatureFlags.Text = "Creature Flags";
            // 
            // chkPlot
            // 
            this.chkPlot.AutoSize = true;
            this.chkPlot.Location = new System.Drawing.Point(12, 24);
            this.chkPlot.Name = "chkPlot";
            this.chkPlot.Size = new System.Drawing.Size(87, 17);
            this.chkPlot.TabIndex = 0;
            this.chkPlot.Text = "Plot Creature";
            // 
            // chkImmortal
            // 
            this.chkImmortal.AutoSize = true;
            this.chkImmortal.Location = new System.Drawing.Point(12, 54);
            this.chkImmortal.Name = "chkImmortal";
            this.chkImmortal.Size = new System.Drawing.Size(65, 17);
            this.chkImmortal.TabIndex = 1;
            this.chkImmortal.Text = "Immortal";
            // 
            // chkDisarmable
            // 
            this.chkDisarmable.AutoSize = true;
            this.chkDisarmable.Location = new System.Drawing.Point(12, 84);
            this.chkDisarmable.Name = "chkDisarmable";
            this.chkDisarmable.Size = new System.Drawing.Size(78, 17);
            this.chkDisarmable.TabIndex = 2;
            this.chkDisarmable.Text = "Disarmable";
            // 
            // chkNoPermanentDeath
            // 
            this.chkNoPermanentDeath.AutoSize = true;
            this.chkNoPermanentDeath.Location = new System.Drawing.Point(12, 114);
            this.chkNoPermanentDeath.Name = "chkNoPermanentDeath";
            this.chkNoPermanentDeath.Size = new System.Drawing.Size(126, 17);
            this.chkNoPermanentDeath.TabIndex = 3;
            this.chkNoPermanentDeath.Text = "No Permanent Death";
            // 
            // chkInterruptable
            // 
            this.chkInterruptable.AutoSize = true;
            this.chkInterruptable.Location = new System.Drawing.Point(12, 144);
            this.chkInterruptable.Name = "chkInterruptable";
            this.chkInterruptable.Size = new System.Drawing.Size(85, 17);
            this.chkInterruptable.TabIndex = 4;
            this.chkInterruptable.Text = "Interruptable";
            // 
            // chkIsPC
            // 
            this.chkIsPC.AutoSize = true;
            this.chkIsPC.Location = new System.Drawing.Point(12, 174);
            this.chkIsPC.Name = "chkIsPC";
            this.chkIsPC.Size = new System.Drawing.Size(104, 17);
            this.chkIsPC.TabIndex = 5;
            this.chkIsPC.Text = "Player Character";
            // 
            // chkNotReorienting
            // 
            this.chkNotReorienting.AutoSize = true;
            this.chkNotReorienting.Location = new System.Drawing.Point(12, 204);
            this.chkNotReorienting.Name = "chkNotReorienting";
            this.chkNotReorienting.Size = new System.Drawing.Size(103, 17);
            this.chkNotReorienting.TabIndex = 6;
            this.chkNotReorienting.Text = "Do Not Reorient";
            // 
            // grpDescription
            // 
            this.grpDescription.Controls.Add(this.rtbDescription);
            this.grpDescription.Location = new System.Drawing.Point(8, 282);
            this.grpDescription.Name = "grpDescription";
            this.grpDescription.Size = new System.Drawing.Size(744, 100);
            this.grpDescription.TabIndex = 2;
            this.grpDescription.TabStop = false;
            this.grpDescription.Text = "Creature Description";
            // 
            // rtbDescription
            // 
            this.rtbDescription.DetectUrls = false;
            this.rtbDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbDescription.Location = new System.Drawing.Point(3, 16);
            this.rtbDescription.Name = "rtbDescription";
            this.rtbDescription.Size = new System.Drawing.Size(738, 81);
            this.rtbDescription.TabIndex = 0;
            this.rtbDescription.Text = "";
            // 
            // tpgAttributes
            // 
            this.tpgAttributes.AutoScroll = true;
            this.tpgAttributes.Controls.Add(this.grpAttributes);
            this.tpgAttributes.Controls.Add(this.grpAttributeSummary);
            this.tpgAttributes.Location = new System.Drawing.Point(4, 22);
            this.tpgAttributes.Name = "tpgAttributes";
            this.tpgAttributes.Size = new System.Drawing.Size(1010, 414);
            this.tpgAttributes.TabIndex = 1;
            this.tpgAttributes.Text = "Attributes";
            this.tpgAttributes.UseVisualStyleBackColor = true;
            // 
            // grpAttributes
            // 
            this.grpAttributes.Controls.Add(this.lblStrength);
            this.grpAttributes.Controls.Add(this.lblDexterity);
            this.grpAttributes.Controls.Add(this.lblConstitution);
            this.grpAttributes.Controls.Add(this.lblIntelligence);
            this.grpAttributes.Controls.Add(this.lblWisdom);
            this.grpAttributes.Controls.Add(this.lblCharisma);
            this.grpAttributes.Controls.Add(this.nudStrength);
            this.grpAttributes.Controls.Add(this.nudDexterity);
            this.grpAttributes.Controls.Add(this.nudConstitution);
            this.grpAttributes.Controls.Add(this.nudIntelligence);
            this.grpAttributes.Controls.Add(this.nudWisdom);
            this.grpAttributes.Controls.Add(this.nudCharisma);
            this.grpAttributes.Controls.Add(this.lblStrengthModifier);
            this.grpAttributes.Controls.Add(this.lblDexterityModifier);
            this.grpAttributes.Controls.Add(this.lblConstitutionModifier);
            this.grpAttributes.Controls.Add(this.lblIntelligenceModifier);
            this.grpAttributes.Controls.Add(this.lblWisdomModifier);
            this.grpAttributes.Controls.Add(this.lblCharismaModifier);
            this.grpAttributes.Controls.Add(this.btnResetAttributes);
            this.grpAttributes.Location = new System.Drawing.Point(8, 8);
            this.grpAttributes.Name = "grpAttributes";
            this.grpAttributes.Size = new System.Drawing.Size(370, 300);
            this.grpAttributes.TabIndex = 0;
            this.grpAttributes.TabStop = false;
            this.grpAttributes.Text = "Core Attributes";
            // 
            // lblStrength
            // 
            this.lblStrength.AutoSize = true;
            this.lblStrength.Location = new System.Drawing.Point(14, 28);
            this.lblStrength.Name = "lblStrength";
            this.lblStrength.Size = new System.Drawing.Size(81, 13);
            this.lblStrength.TabIndex = 0;
            this.lblStrength.Text = "Strength (STR):";
            // 
            // lblDexterity
            // 
            this.lblDexterity.AutoSize = true;
            this.lblDexterity.Location = new System.Drawing.Point(14, 66);
            this.lblDexterity.Name = "lblDexterity";
            this.lblDexterity.Size = new System.Drawing.Size(82, 13);
            this.lblDexterity.TabIndex = 1;
            this.lblDexterity.Text = "Dexterity (DEX):";
            // 
            // lblConstitution
            // 
            this.lblConstitution.AutoSize = true;
            this.lblConstitution.Location = new System.Drawing.Point(14, 104);
            this.lblConstitution.Name = "lblConstitution";
            this.lblConstitution.Size = new System.Drawing.Size(97, 13);
            this.lblConstitution.TabIndex = 2;
            this.lblConstitution.Text = "Constitution (CON):";
            // 
            // lblIntelligence
            // 
            this.lblIntelligence.AutoSize = true;
            this.lblIntelligence.Location = new System.Drawing.Point(14, 142);
            this.lblIntelligence.Name = "lblIntelligence";
            this.lblIntelligence.Size = new System.Drawing.Size(91, 13);
            this.lblIntelligence.TabIndex = 3;
            this.lblIntelligence.Text = "Intelligence (INT):";
            // 
            // lblWisdom
            // 
            this.lblWisdom.AutoSize = true;
            this.lblWisdom.Location = new System.Drawing.Point(14, 180);
            this.lblWisdom.Name = "lblWisdom";
            this.lblWisdom.Size = new System.Drawing.Size(78, 13);
            this.lblWisdom.TabIndex = 4;
            this.lblWisdom.Text = "Wisdom (WIS):";
            // 
            // lblCharisma
            // 
            this.lblCharisma.AutoSize = true;
            this.lblCharisma.Location = new System.Drawing.Point(14, 218);
            this.lblCharisma.Name = "lblCharisma";
            this.lblCharisma.Size = new System.Drawing.Size(84, 13);
            this.lblCharisma.TabIndex = 5;
            this.lblCharisma.Text = "Charisma (CHA):";
            // 
            // nudStrength
            // 
            this.nudStrength.Location = new System.Drawing.Point(150, 25);
            this.nudStrength.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.nudStrength.Name = "nudStrength";
            this.nudStrength.Size = new System.Drawing.Size(90, 20);
            this.nudStrength.TabIndex = 6;
            this.nudStrength.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // nudDexterity
            // 
            this.nudDexterity.Location = new System.Drawing.Point(150, 63);
            this.nudDexterity.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.nudDexterity.Name = "nudDexterity";
            this.nudDexterity.Size = new System.Drawing.Size(90, 20);
            this.nudDexterity.TabIndex = 7;
            this.nudDexterity.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // nudConstitution
            // 
            this.nudConstitution.Location = new System.Drawing.Point(150, 101);
            this.nudConstitution.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.nudConstitution.Name = "nudConstitution";
            this.nudConstitution.Size = new System.Drawing.Size(90, 20);
            this.nudConstitution.TabIndex = 8;
            this.nudConstitution.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // nudIntelligence
            // 
            this.nudIntelligence.Location = new System.Drawing.Point(150, 139);
            this.nudIntelligence.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.nudIntelligence.Name = "nudIntelligence";
            this.nudIntelligence.Size = new System.Drawing.Size(90, 20);
            this.nudIntelligence.TabIndex = 9;
            this.nudIntelligence.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // nudWisdom
            // 
            this.nudWisdom.Location = new System.Drawing.Point(150, 177);
            this.nudWisdom.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.nudWisdom.Name = "nudWisdom";
            this.nudWisdom.Size = new System.Drawing.Size(90, 20);
            this.nudWisdom.TabIndex = 10;
            this.nudWisdom.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // nudCharisma
            // 
            this.nudCharisma.Location = new System.Drawing.Point(150, 215);
            this.nudCharisma.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.nudCharisma.Name = "nudCharisma";
            this.nudCharisma.Size = new System.Drawing.Size(90, 20);
            this.nudCharisma.TabIndex = 11;
            this.nudCharisma.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // lblStrengthModifier
            // 
            this.lblStrengthModifier.AutoSize = true;
            this.lblStrengthModifier.Location = new System.Drawing.Point(256, 28);
            this.lblStrengthModifier.Name = "lblStrengthModifier";
            this.lblStrengthModifier.Size = new System.Drawing.Size(62, 13);
            this.lblStrengthModifier.TabIndex = 12;
            this.lblStrengthModifier.Text = "Modifier: +0";
            // 
            // lblDexterityModifier
            // 
            this.lblDexterityModifier.AutoSize = true;
            this.lblDexterityModifier.Location = new System.Drawing.Point(256, 66);
            this.lblDexterityModifier.Name = "lblDexterityModifier";
            this.lblDexterityModifier.Size = new System.Drawing.Size(62, 13);
            this.lblDexterityModifier.TabIndex = 13;
            this.lblDexterityModifier.Text = "Modifier: +0";
            // 
            // lblConstitutionModifier
            // 
            this.lblConstitutionModifier.AutoSize = true;
            this.lblConstitutionModifier.Location = new System.Drawing.Point(256, 104);
            this.lblConstitutionModifier.Name = "lblConstitutionModifier";
            this.lblConstitutionModifier.Size = new System.Drawing.Size(62, 13);
            this.lblConstitutionModifier.TabIndex = 14;
            this.lblConstitutionModifier.Text = "Modifier: +0";
            // 
            // lblIntelligenceModifier
            // 
            this.lblIntelligenceModifier.AutoSize = true;
            this.lblIntelligenceModifier.Location = new System.Drawing.Point(256, 142);
            this.lblIntelligenceModifier.Name = "lblIntelligenceModifier";
            this.lblIntelligenceModifier.Size = new System.Drawing.Size(62, 13);
            this.lblIntelligenceModifier.TabIndex = 15;
            this.lblIntelligenceModifier.Text = "Modifier: +0";
            // 
            // lblWisdomModifier
            // 
            this.lblWisdomModifier.AutoSize = true;
            this.lblWisdomModifier.Location = new System.Drawing.Point(256, 180);
            this.lblWisdomModifier.Name = "lblWisdomModifier";
            this.lblWisdomModifier.Size = new System.Drawing.Size(62, 13);
            this.lblWisdomModifier.TabIndex = 16;
            this.lblWisdomModifier.Text = "Modifier: +0";
            // 
            // lblCharismaModifier
            // 
            this.lblCharismaModifier.AutoSize = true;
            this.lblCharismaModifier.Location = new System.Drawing.Point(256, 218);
            this.lblCharismaModifier.Name = "lblCharismaModifier";
            this.lblCharismaModifier.Size = new System.Drawing.Size(62, 13);
            this.lblCharismaModifier.TabIndex = 17;
            this.lblCharismaModifier.Text = "Modifier: +0";
            // 
            // btnResetAttributes
            // 
            this.btnResetAttributes.Location = new System.Drawing.Point(14, 258);
            this.btnResetAttributes.Name = "btnResetAttributes";
            this.btnResetAttributes.Size = new System.Drawing.Size(340, 28);
            this.btnResetAttributes.TabIndex = 18;
            this.btnResetAttributes.Text = "Reset Attributes";
            this.btnResetAttributes.UseVisualStyleBackColor = true;
            // 
            // grpAttributeSummary
            // 
            this.grpAttributeSummary.Controls.Add(this.prgAttributeSummary);
            this.grpAttributeSummary.Location = new System.Drawing.Point(386, 8);
            this.grpAttributeSummary.Name = "grpAttributeSummary";
            this.grpAttributeSummary.Size = new System.Drawing.Size(366, 300);
            this.grpAttributeSummary.TabIndex = 1;
            this.grpAttributeSummary.TabStop = false;
            this.grpAttributeSummary.Text = "Derived Attribute Summary";
            // 
            // prgAttributeSummary
            // 
            this.prgAttributeSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.prgAttributeSummary.Location = new System.Drawing.Point(3, 16);
            this.prgAttributeSummary.Name = "prgAttributeSummary";
            this.prgAttributeSummary.Size = new System.Drawing.Size(360, 281);
            this.prgAttributeSummary.TabIndex = 0;
            this.prgAttributeSummary.ToolbarVisible = false;
            // 
            // tpgCombat
            // 
            this.tpgCombat.AutoScroll = true;
            this.tpgCombat.Controls.Add(this.grpVitalStatistics);
            this.tpgCombat.Controls.Add(this.grpSavingThrows);
            this.tpgCombat.Controls.Add(this.grpCombatProperties);
            this.tpgCombat.Location = new System.Drawing.Point(4, 22);
            this.tpgCombat.Name = "tpgCombat";
            this.tpgCombat.Size = new System.Drawing.Size(1010, 414);
            this.tpgCombat.TabIndex = 2;
            this.tpgCombat.Text = "Combat";
            this.tpgCombat.UseVisualStyleBackColor = true;
            // 
            // grpVitalStatistics
            // 
            this.grpVitalStatistics.Controls.Add(this.lblBaseHitPoints);
            this.grpVitalStatistics.Controls.Add(this.lblCurrentHitPoints);
            this.grpVitalStatistics.Controls.Add(this.lblMaximumHitPoints);
            this.grpVitalStatistics.Controls.Add(this.lblCurrentForcePoints);
            this.grpVitalStatistics.Controls.Add(this.lblMaximumForcePoints);
            this.grpVitalStatistics.Controls.Add(this.nudBaseHitPoints);
            this.grpVitalStatistics.Controls.Add(this.nudCurrentHitPoints);
            this.grpVitalStatistics.Controls.Add(this.nudMaximumHitPoints);
            this.grpVitalStatistics.Controls.Add(this.nudCurrentForcePoints);
            this.grpVitalStatistics.Controls.Add(this.nudMaximumForcePoints);
            this.grpVitalStatistics.Location = new System.Drawing.Point(8, 8);
            this.grpVitalStatistics.Name = "grpVitalStatistics";
            this.grpVitalStatistics.Size = new System.Drawing.Size(360, 194);
            this.grpVitalStatistics.TabIndex = 0;
            this.grpVitalStatistics.TabStop = false;
            this.grpVitalStatistics.Text = "Vital Statistics";
            // 
            // lblBaseHitPoints
            // 
            this.lblBaseHitPoints.AutoSize = true;
            this.lblBaseHitPoints.Location = new System.Drawing.Point(12, 27);
            this.lblBaseHitPoints.Name = "lblBaseHitPoints";
            this.lblBaseHitPoints.Size = new System.Drawing.Size(82, 13);
            this.lblBaseHitPoints.TabIndex = 0;
            this.lblBaseHitPoints.Text = "Base Hit Points:";
            // 
            // lblCurrentHitPoints
            // 
            this.lblCurrentHitPoints.AutoSize = true;
            this.lblCurrentHitPoints.Location = new System.Drawing.Point(12, 59);
            this.lblCurrentHitPoints.Name = "lblCurrentHitPoints";
            this.lblCurrentHitPoints.Size = new System.Drawing.Size(92, 13);
            this.lblCurrentHitPoints.TabIndex = 1;
            this.lblCurrentHitPoints.Text = "Current Hit Points:";
            // 
            // lblMaximumHitPoints
            // 
            this.lblMaximumHitPoints.AutoSize = true;
            this.lblMaximumHitPoints.Location = new System.Drawing.Point(12, 91);
            this.lblMaximumHitPoints.Name = "lblMaximumHitPoints";
            this.lblMaximumHitPoints.Size = new System.Drawing.Size(102, 13);
            this.lblMaximumHitPoints.TabIndex = 2;
            this.lblMaximumHitPoints.Text = "Maximum Hit Points:";
            // 
            // lblCurrentForcePoints
            // 
            this.lblCurrentForcePoints.AutoSize = true;
            this.lblCurrentForcePoints.Location = new System.Drawing.Point(12, 123);
            this.lblCurrentForcePoints.Name = "lblCurrentForcePoints";
            this.lblCurrentForcePoints.Size = new System.Drawing.Size(106, 13);
            this.lblCurrentForcePoints.TabIndex = 3;
            this.lblCurrentForcePoints.Text = "Current Force Points:";
            // 
            // lblMaximumForcePoints
            // 
            this.lblMaximumForcePoints.AutoSize = true;
            this.lblMaximumForcePoints.Location = new System.Drawing.Point(12, 155);
            this.lblMaximumForcePoints.Name = "lblMaximumForcePoints";
            this.lblMaximumForcePoints.Size = new System.Drawing.Size(116, 13);
            this.lblMaximumForcePoints.TabIndex = 4;
            this.lblMaximumForcePoints.Text = "Maximum Force Points:";
            // 
            // nudBaseHitPoints
            // 
            this.nudBaseHitPoints.Location = new System.Drawing.Point(190, 24);
            this.nudBaseHitPoints.Maximum = new decimal(new int[] {
            32767,
            0,
            0,
            0});
            this.nudBaseHitPoints.Name = "nudBaseHitPoints";
            this.nudBaseHitPoints.Size = new System.Drawing.Size(150, 20);
            this.nudBaseHitPoints.TabIndex = 5;
            this.nudBaseHitPoints.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // nudCurrentHitPoints
            // 
            this.nudCurrentHitPoints.Location = new System.Drawing.Point(190, 56);
            this.nudCurrentHitPoints.Maximum = new decimal(new int[] {
            32767,
            0,
            0,
            0});
            this.nudCurrentHitPoints.Minimum = new decimal(new int[] {
            32768,
            0,
            0,
            -2147483648});
            this.nudCurrentHitPoints.Name = "nudCurrentHitPoints";
            this.nudCurrentHitPoints.Size = new System.Drawing.Size(150, 20);
            this.nudCurrentHitPoints.TabIndex = 6;
            this.nudCurrentHitPoints.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // nudMaximumHitPoints
            // 
            this.nudMaximumHitPoints.Location = new System.Drawing.Point(190, 88);
            this.nudMaximumHitPoints.Maximum = new decimal(new int[] {
            32767,
            0,
            0,
            0});
            this.nudMaximumHitPoints.Name = "nudMaximumHitPoints";
            this.nudMaximumHitPoints.Size = new System.Drawing.Size(150, 20);
            this.nudMaximumHitPoints.TabIndex = 7;
            this.nudMaximumHitPoints.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // nudCurrentForcePoints
            // 
            this.nudCurrentForcePoints.Location = new System.Drawing.Point(190, 120);
            this.nudCurrentForcePoints.Maximum = new decimal(new int[] {
            32767,
            0,
            0,
            0});
            this.nudCurrentForcePoints.Name = "nudCurrentForcePoints";
            this.nudCurrentForcePoints.Size = new System.Drawing.Size(150, 20);
            this.nudCurrentForcePoints.TabIndex = 8;
            // 
            // nudMaximumForcePoints
            // 
            this.nudMaximumForcePoints.Location = new System.Drawing.Point(190, 152);
            this.nudMaximumForcePoints.Maximum = new decimal(new int[] {
            32767,
            0,
            0,
            0});
            this.nudMaximumForcePoints.Name = "nudMaximumForcePoints";
            this.nudMaximumForcePoints.Size = new System.Drawing.Size(150, 20);
            this.nudMaximumForcePoints.TabIndex = 9;
            // 
            // grpSavingThrows
            // 
            this.grpSavingThrows.Controls.Add(this.lblFortitude);
            this.grpSavingThrows.Controls.Add(this.lblReflex);
            this.grpSavingThrows.Controls.Add(this.lblWill);
            this.grpSavingThrows.Controls.Add(this.nudFortitude);
            this.grpSavingThrows.Controls.Add(this.nudReflex);
            this.grpSavingThrows.Controls.Add(this.nudWill);
            this.grpSavingThrows.Location = new System.Drawing.Point(8, 210);
            this.grpSavingThrows.Name = "grpSavingThrows";
            this.grpSavingThrows.Size = new System.Drawing.Size(360, 126);
            this.grpSavingThrows.TabIndex = 1;
            this.grpSavingThrows.TabStop = false;
            this.grpSavingThrows.Text = "Saving Throw Bonuses";
            // 
            // lblFortitude
            // 
            this.lblFortitude.AutoSize = true;
            this.lblFortitude.Location = new System.Drawing.Point(12, 27);
            this.lblFortitude.Name = "lblFortitude";
            this.lblFortitude.Size = new System.Drawing.Size(51, 13);
            this.lblFortitude.TabIndex = 0;
            this.lblFortitude.Text = "Fortitude:";
            // 
            // lblReflex
            // 
            this.lblReflex.AutoSize = true;
            this.lblReflex.Location = new System.Drawing.Point(12, 59);
            this.lblReflex.Name = "lblReflex";
            this.lblReflex.Size = new System.Drawing.Size(40, 13);
            this.lblReflex.TabIndex = 1;
            this.lblReflex.Text = "Reflex:";
            // 
            // lblWill
            // 
            this.lblWill.AutoSize = true;
            this.lblWill.Location = new System.Drawing.Point(12, 91);
            this.lblWill.Name = "lblWill";
            this.lblWill.Size = new System.Drawing.Size(27, 13);
            this.lblWill.TabIndex = 2;
            this.lblWill.Text = "Will:";
            // 
            // nudFortitude
            // 
            this.nudFortitude.Location = new System.Drawing.Point(190, 24);
            this.nudFortitude.Maximum = new decimal(new int[] {
            32767,
            0,
            0,
            0});
            this.nudFortitude.Minimum = new decimal(new int[] {
            32768,
            0,
            0,
            -2147483648});
            this.nudFortitude.Name = "nudFortitude";
            this.nudFortitude.Size = new System.Drawing.Size(150, 20);
            this.nudFortitude.TabIndex = 3;
            // 
            // nudReflex
            // 
            this.nudReflex.Location = new System.Drawing.Point(190, 56);
            this.nudReflex.Maximum = new decimal(new int[] {
            32767,
            0,
            0,
            0});
            this.nudReflex.Minimum = new decimal(new int[] {
            32768,
            0,
            0,
            -2147483648});
            this.nudReflex.Name = "nudReflex";
            this.nudReflex.Size = new System.Drawing.Size(150, 20);
            this.nudReflex.TabIndex = 4;
            // 
            // nudWill
            // 
            this.nudWill.Location = new System.Drawing.Point(190, 88);
            this.nudWill.Maximum = new decimal(new int[] {
            32767,
            0,
            0,
            0});
            this.nudWill.Minimum = new decimal(new int[] {
            32768,
            0,
            0,
            -2147483648});
            this.nudWill.Name = "nudWill";
            this.nudWill.Size = new System.Drawing.Size(150, 20);
            this.nudWill.TabIndex = 5;
            // 
            // grpCombatProperties
            // 
            this.grpCombatProperties.Controls.Add(this.prgCombatProperties);
            this.grpCombatProperties.Location = new System.Drawing.Point(376, 8);
            this.grpCombatProperties.Name = "grpCombatProperties";
            this.grpCombatProperties.Size = new System.Drawing.Size(376, 328);
            this.grpCombatProperties.TabIndex = 2;
            this.grpCombatProperties.TabStop = false;
            this.grpCombatProperties.Text = "Additional Combat Properties";
            // 
            // prgCombatProperties
            // 
            this.prgCombatProperties.Dock = System.Windows.Forms.DockStyle.Fill;
            this.prgCombatProperties.Location = new System.Drawing.Point(3, 16);
            this.prgCombatProperties.Name = "prgCombatProperties";
            this.prgCombatProperties.PropertySort = System.Windows.Forms.PropertySort.Categorized;
            this.prgCombatProperties.Size = new System.Drawing.Size(370, 309);
            this.prgCombatProperties.TabIndex = 0;
            // 
            // tpgClasses
            // 
            this.tpgClasses.Controls.Add(this.spcClasses);
            this.tpgClasses.Controls.Add(this.tlsClasses);
            this.tpgClasses.Location = new System.Drawing.Point(4, 22);
            this.tpgClasses.Name = "tpgClasses";
            this.tpgClasses.Size = new System.Drawing.Size(1010, 414);
            this.tpgClasses.TabIndex = 3;
            this.tpgClasses.Text = "Classes";
            this.tpgClasses.UseVisualStyleBackColor = true;
            // 
            // spcClasses
            // 
            this.spcClasses.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spcClasses.Location = new System.Drawing.Point(0, 25);
            this.spcClasses.Name = "spcClasses";
            // 
            // spcClasses.Panel1
            // 
            this.spcClasses.Panel1.Controls.Add(this.lvwClasses);
            this.spcClasses.Panel1MinSize = 180;
            // 
            // spcClasses.Panel2
            // 
            this.spcClasses.Panel2.Controls.Add(this.prgClassProperties);
            this.spcClasses.Panel2MinSize = 180;
            this.spcClasses.Size = new System.Drawing.Size(1010, 389);
            this.spcClasses.SplitterDistance = 550;
            this.spcClasses.SplitterWidth = 6;
            this.spcClasses.TabIndex = 0;
            // 
            // lvwClasses
            // 
            this.lvwClasses.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colClassID,
            this.colClassName,
            this.colClassLevel});
            this.lvwClasses.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwClasses.FullRowSelect = true;
            this.lvwClasses.GridLines = true;
            this.lvwClasses.HideSelection = false;
            this.lvwClasses.Location = new System.Drawing.Point(0, 0);
            this.lvwClasses.MultiSelect = false;
            this.lvwClasses.Name = "lvwClasses";
            this.lvwClasses.Size = new System.Drawing.Size(550, 389);
            this.lvwClasses.TabIndex = 0;
            this.lvwClasses.UseCompatibleStateImageBehavior = false;
            this.lvwClasses.View = System.Windows.Forms.View.Details;
            // 
            // colClassID
            // 
            this.colClassID.Text = "Class ID";
            this.colClassID.Width = 80;
            // 
            // colClassName
            // 
            this.colClassName.Text = "Class Name";
            this.colClassName.Width = 300;
            // 
            // colClassLevel
            // 
            this.colClassLevel.Text = "Level";
            this.colClassLevel.Width = 100;
            // 
            // prgClassProperties
            // 
            this.prgClassProperties.Dock = System.Windows.Forms.DockStyle.Fill;
            this.prgClassProperties.Location = new System.Drawing.Point(0, 0);
            this.prgClassProperties.Name = "prgClassProperties";
            this.prgClassProperties.Size = new System.Drawing.Size(454, 389);
            this.prgClassProperties.TabIndex = 0;
            // 
            // tlsClasses
            // 
            this.tlsClasses.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsClasses.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbAddClass,
            this.tsbRemoveClass,
            this.tsbMoveClassUp,
            this.tsbMoveClassDown});
            this.tlsClasses.Location = new System.Drawing.Point(0, 0);
            this.tlsClasses.Name = "tlsClasses";
            this.tlsClasses.Size = new System.Drawing.Size(1010, 25);
            this.tlsClasses.TabIndex = 1;
            // 
            // tsbAddClass
            // 
            this.tsbAddClass.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbAddClass.Name = "tsbAddClass";
            this.tsbAddClass.Size = new System.Drawing.Size(63, 22);
            this.tsbAddClass.Text = "Add Class";
            // 
            // tsbRemoveClass
            // 
            this.tsbRemoveClass.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRemoveClass.Name = "tsbRemoveClass";
            this.tsbRemoveClass.Size = new System.Drawing.Size(84, 22);
            this.tsbRemoveClass.Text = "Remove Class";
            // 
            // tsbMoveClassUp
            // 
            this.tsbMoveClassUp.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbMoveClassUp.Name = "tsbMoveClassUp";
            this.tsbMoveClassUp.Size = new System.Drawing.Size(59, 22);
            this.tsbMoveClassUp.Text = "Move Up";
            // 
            // tsbMoveClassDown
            // 
            this.tsbMoveClassDown.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbMoveClassDown.Name = "tsbMoveClassDown";
            this.tsbMoveClassDown.Size = new System.Drawing.Size(75, 22);
            this.tsbMoveClassDown.Text = "Move Down";
            // 
            // tpgSkills
            // 
            this.tpgSkills.Controls.Add(this.dgvSkills);
            this.tpgSkills.Controls.Add(this.tlsSkills);
            this.tpgSkills.Location = new System.Drawing.Point(4, 22);
            this.tpgSkills.Name = "tpgSkills";
            this.tpgSkills.Size = new System.Drawing.Size(1010, 414);
            this.tpgSkills.TabIndex = 4;
            this.tpgSkills.Text = "Skills";
            this.tpgSkills.UseVisualStyleBackColor = true;
            // 
            // dgvSkills
            // 
            this.dgvSkills.AllowUserToAddRows = false;
            this.dgvSkills.AllowUserToDeleteRows = false;
            this.dgvSkills.AllowUserToOrderColumns = true;
            this.dgvSkills.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSkills.BackgroundColor = System.Drawing.Color.White;
            this.dgvSkills.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSkillID,
            this.colSkillName,
            this.colSkillRank,
            this.colSkillAbility,
            this.colSkillModifier,
            this.colSkillTotal});
            this.dgvSkills.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSkills.Location = new System.Drawing.Point(0, 25);
            this.dgvSkills.MultiSelect = false;
            this.dgvSkills.Name = "dgvSkills";
            this.dgvSkills.RowHeadersVisible = false;
            this.dgvSkills.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSkills.Size = new System.Drawing.Size(1010, 389);
            this.dgvSkills.TabIndex = 0;
            // 
            // colSkillID
            // 
            this.colSkillID.FillWeight = 35F;
            this.colSkillID.HeaderText = "ID";
            this.colSkillID.Name = "colSkillID";
            this.colSkillID.ReadOnly = true;
            // 
            // colSkillName
            // 
            this.colSkillName.FillWeight = 180F;
            this.colSkillName.HeaderText = "Skill";
            this.colSkillName.Name = "colSkillName";
            this.colSkillName.ReadOnly = true;
            // 
            // colSkillRank
            // 
            this.colSkillRank.FillWeight = 65F;
            this.colSkillRank.HeaderText = "Rank";
            this.colSkillRank.Name = "colSkillRank";
            // 
            // colSkillAbility
            // 
            this.colSkillAbility.HeaderText = "Key Ability";
            this.colSkillAbility.Name = "colSkillAbility";
            this.colSkillAbility.ReadOnly = true;
            // 
            // colSkillModifier
            // 
            this.colSkillModifier.HeaderText = "Ability Modifier";
            this.colSkillModifier.Name = "colSkillModifier";
            this.colSkillModifier.ReadOnly = true;
            // 
            // colSkillTotal
            // 
            this.colSkillTotal.HeaderText = "Effective Total";
            this.colSkillTotal.Name = "colSkillTotal";
            this.colSkillTotal.ReadOnly = true;
            // 
            // tlsSkills
            // 
            this.tlsSkills.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsSkills.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbResetSkills,
            this.tsbRefreshSkills});
            this.tlsSkills.Location = new System.Drawing.Point(0, 0);
            this.tlsSkills.Name = "tlsSkills";
            this.tlsSkills.Size = new System.Drawing.Size(1010, 25);
            this.tlsSkills.TabIndex = 1;
            // 
            // tsbResetSkills
            // 
            this.tsbResetSkills.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbResetSkills.Name = "tsbResetSkills";
            this.tsbResetSkills.Size = new System.Drawing.Size(68, 22);
            this.tsbResetSkills.Text = "Reset Skills";
            // 
            // tsbRefreshSkills
            // 
            this.tsbRefreshSkills.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRefreshSkills.Name = "tsbRefreshSkills";
            this.tsbRefreshSkills.Size = new System.Drawing.Size(99, 22);
            this.tsbRefreshSkills.Text = "Refresh Statistics";
            // 
            // tpgFeats
            // 
            this.tpgFeats.Controls.Add(this.spcFeats);
            this.tpgFeats.Controls.Add(this.pnlFeatActions);
            this.tpgFeats.Controls.Add(this.rtbFeatDescription);
            this.tpgFeats.Location = new System.Drawing.Point(4, 22);
            this.tpgFeats.Name = "tpgFeats";
            this.tpgFeats.Size = new System.Drawing.Size(1010, 414);
            this.tpgFeats.TabIndex = 5;
            this.tpgFeats.Text = "Feats";
            this.tpgFeats.UseVisualStyleBackColor = true;
            // 
            // spcFeats
            // 
            this.spcFeats.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spcFeats.Location = new System.Drawing.Point(0, 0);
            this.spcFeats.Name = "spcFeats";
            // 
            // spcFeats.Panel1
            // 
            this.spcFeats.Panel1.Controls.Add(this.lvwAvailableFeats);
            this.spcFeats.Panel1.Controls.Add(this.txtFeatSearch);
            this.spcFeats.Panel1.Controls.Add(this.lblAvailableFeats);
            this.spcFeats.Panel1MinSize = 180;
            // 
            // spcFeats.Panel2
            // 
            this.spcFeats.Panel2.Controls.Add(this.lvwAssignedFeats);
            this.spcFeats.Panel2.Controls.Add(this.lblAssignedFeats);
            this.spcFeats.Panel2MinSize = 180;
            this.spcFeats.Size = new System.Drawing.Size(1010, 298);
            this.spcFeats.SplitterDistance = 500;
            this.spcFeats.SplitterWidth = 6;
            this.spcFeats.TabIndex = 0;
            // 
            // lvwAvailableFeats
            // 
            this.lvwAvailableFeats.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colAvailableFeatID,
            this.colAvailableFeatName});
            this.lvwAvailableFeats.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwAvailableFeats.FullRowSelect = true;
            this.lvwAvailableFeats.GridLines = true;
            this.lvwAvailableFeats.HideSelection = false;
            this.lvwAvailableFeats.Location = new System.Drawing.Point(0, 44);
            this.lvwAvailableFeats.Name = "lvwAvailableFeats";
            this.lvwAvailableFeats.Size = new System.Drawing.Size(500, 254);
            this.lvwAvailableFeats.TabIndex = 0;
            this.lvwAvailableFeats.UseCompatibleStateImageBehavior = false;
            this.lvwAvailableFeats.View = System.Windows.Forms.View.Details;
            // 
            // colAvailableFeatID
            // 
            this.colAvailableFeatID.Text = "ID";
            this.colAvailableFeatID.Width = 65;
            // 
            // colAvailableFeatName
            // 
            this.colAvailableFeatName.Text = "Feat Name";
            this.colAvailableFeatName.Width = 340;
            // 
            // txtFeatSearch
            // 
            this.txtFeatSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtFeatSearch.Location = new System.Drawing.Point(0, 24);
            this.txtFeatSearch.Name = "txtFeatSearch";
            this.txtFeatSearch.Size = new System.Drawing.Size(500, 20);
            this.txtFeatSearch.TabIndex = 1;
            this.ttpEditor.SetToolTip(this.txtFeatSearch, "Filter available feats.");
            // 
            // lblAvailableFeats
            // 
            this.lblAvailableFeats.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblAvailableFeats.Location = new System.Drawing.Point(0, 0);
            this.lblAvailableFeats.Name = "lblAvailableFeats";
            this.lblAvailableFeats.Size = new System.Drawing.Size(500, 24);
            this.lblAvailableFeats.TabIndex = 2;
            this.lblAvailableFeats.Text = "Available Feats";
            this.lblAvailableFeats.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lvwAssignedFeats
            // 
            this.lvwAssignedFeats.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colAssignedFeatID,
            this.colAssignedFeatName});
            this.lvwAssignedFeats.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwAssignedFeats.FullRowSelect = true;
            this.lvwAssignedFeats.GridLines = true;
            this.lvwAssignedFeats.HideSelection = false;
            this.lvwAssignedFeats.Location = new System.Drawing.Point(0, 24);
            this.lvwAssignedFeats.Name = "lvwAssignedFeats";
            this.lvwAssignedFeats.Size = new System.Drawing.Size(504, 274);
            this.lvwAssignedFeats.TabIndex = 0;
            this.lvwAssignedFeats.UseCompatibleStateImageBehavior = false;
            this.lvwAssignedFeats.View = System.Windows.Forms.View.Details;
            // 
            // colAssignedFeatID
            // 
            this.colAssignedFeatID.Text = "ID";
            this.colAssignedFeatID.Width = 65;
            // 
            // colAssignedFeatName
            // 
            this.colAssignedFeatName.Text = "Feat Name";
            this.colAssignedFeatName.Width = 340;
            // 
            // lblAssignedFeats
            // 
            this.lblAssignedFeats.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblAssignedFeats.Location = new System.Drawing.Point(0, 0);
            this.lblAssignedFeats.Name = "lblAssignedFeats";
            this.lblAssignedFeats.Size = new System.Drawing.Size(504, 24);
            this.lblAssignedFeats.TabIndex = 1;
            this.lblAssignedFeats.Text = "Assigned Feats";
            this.lblAssignedFeats.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlFeatActions
            // 
            this.pnlFeatActions.Controls.Add(this.btnAddFeat);
            this.pnlFeatActions.Controls.Add(this.btnRemoveFeat);
            this.pnlFeatActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFeatActions.Location = new System.Drawing.Point(0, 298);
            this.pnlFeatActions.Name = "pnlFeatActions";
            this.pnlFeatActions.Size = new System.Drawing.Size(1010, 36);
            this.pnlFeatActions.TabIndex = 1;
            // 
            // btnAddFeat
            // 
            this.btnAddFeat.Location = new System.Drawing.Point(6, 4);
            this.btnAddFeat.Name = "btnAddFeat";
            this.btnAddFeat.Size = new System.Drawing.Size(150, 28);
            this.btnAddFeat.TabIndex = 0;
            this.btnAddFeat.Text = "Add Selected Feat";
            this.btnAddFeat.UseVisualStyleBackColor = true;
            // 
            // btnRemoveFeat
            // 
            this.btnRemoveFeat.Location = new System.Drawing.Point(162, 4);
            this.btnRemoveFeat.Name = "btnRemoveFeat";
            this.btnRemoveFeat.Size = new System.Drawing.Size(150, 28);
            this.btnRemoveFeat.TabIndex = 1;
            this.btnRemoveFeat.Text = "Remove Selected Feat";
            this.btnRemoveFeat.UseVisualStyleBackColor = true;
            // 
            // rtbFeatDescription
            // 
            this.rtbFeatDescription.BackColor = System.Drawing.Color.White;
            this.rtbFeatDescription.DetectUrls = false;
            this.rtbFeatDescription.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.rtbFeatDescription.Location = new System.Drawing.Point(0, 334);
            this.rtbFeatDescription.Name = "rtbFeatDescription";
            this.rtbFeatDescription.ReadOnly = true;
            this.rtbFeatDescription.Size = new System.Drawing.Size(1010, 80);
            this.rtbFeatDescription.TabIndex = 2;
            this.rtbFeatDescription.Text = "Select a feat to view its description.";
            // 
            // tpgPowers
            // 
            this.tpgPowers.Controls.Add(this.spcPowers);
            this.tpgPowers.Controls.Add(this.pnlPowerActions);
            this.tpgPowers.Controls.Add(this.rtbPowerDescription);
            this.tpgPowers.Location = new System.Drawing.Point(4, 22);
            this.tpgPowers.Name = "tpgPowers";
            this.tpgPowers.Size = new System.Drawing.Size(1010, 414);
            this.tpgPowers.TabIndex = 6;
            this.tpgPowers.Text = "Force Powers";
            this.tpgPowers.UseVisualStyleBackColor = true;
            // 
            // spcPowers
            // 
            this.spcPowers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spcPowers.Location = new System.Drawing.Point(0, 0);
            this.spcPowers.Name = "spcPowers";
            // 
            // spcPowers.Panel1
            // 
            this.spcPowers.Panel1.Controls.Add(this.lvwAvailablePowers);
            this.spcPowers.Panel1.Controls.Add(this.txtPowerSearch);
            this.spcPowers.Panel1.Controls.Add(this.lblAvailablePowers);
            this.spcPowers.Panel1MinSize = 180;
            // 
            // spcPowers.Panel2
            // 
            this.spcPowers.Panel2.Controls.Add(this.lvwAssignedPowers);
            this.spcPowers.Panel2.Controls.Add(this.lblAssignedPowers);
            this.spcPowers.Panel2MinSize = 180;
            this.spcPowers.Size = new System.Drawing.Size(1010, 296);
            this.spcPowers.SplitterDistance = 500;
            this.spcPowers.SplitterWidth = 6;
            this.spcPowers.TabIndex = 0;
            // 
            // lvwAvailablePowers
            // 
            this.lvwAvailablePowers.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colAvailablePowerID,
            this.colAvailablePowerName});
            this.lvwAvailablePowers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwAvailablePowers.FullRowSelect = true;
            this.lvwAvailablePowers.GridLines = true;
            this.lvwAvailablePowers.HideSelection = false;
            this.lvwAvailablePowers.Location = new System.Drawing.Point(0, 44);
            this.lvwAvailablePowers.Name = "lvwAvailablePowers";
            this.lvwAvailablePowers.Size = new System.Drawing.Size(500, 252);
            this.lvwAvailablePowers.TabIndex = 0;
            this.lvwAvailablePowers.UseCompatibleStateImageBehavior = false;
            this.lvwAvailablePowers.View = System.Windows.Forms.View.Details;
            // 
            // colAvailablePowerID
            // 
            this.colAvailablePowerID.Text = "ID";
            this.colAvailablePowerID.Width = 65;
            // 
            // colAvailablePowerName
            // 
            this.colAvailablePowerName.Text = "Power Name";
            this.colAvailablePowerName.Width = 340;
            // 
            // txtPowerSearch
            // 
            this.txtPowerSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtPowerSearch.Location = new System.Drawing.Point(0, 24);
            this.txtPowerSearch.Name = "txtPowerSearch";
            this.txtPowerSearch.Size = new System.Drawing.Size(500, 20);
            this.txtPowerSearch.TabIndex = 1;
            this.ttpEditor.SetToolTip(this.txtPowerSearch, "Filter available Force powers.");
            // 
            // lblAvailablePowers
            // 
            this.lblAvailablePowers.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblAvailablePowers.Location = new System.Drawing.Point(0, 0);
            this.lblAvailablePowers.Name = "lblAvailablePowers";
            this.lblAvailablePowers.Size = new System.Drawing.Size(500, 24);
            this.lblAvailablePowers.TabIndex = 2;
            this.lblAvailablePowers.Text = "Available Force Powers";
            this.lblAvailablePowers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lvwAssignedPowers
            // 
            this.lvwAssignedPowers.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colAssignedPowerID,
            this.colAssignedPowerName,
            this.colAssignedPowerClass});
            this.lvwAssignedPowers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwAssignedPowers.FullRowSelect = true;
            this.lvwAssignedPowers.GridLines = true;
            this.lvwAssignedPowers.HideSelection = false;
            this.lvwAssignedPowers.Location = new System.Drawing.Point(0, 24);
            this.lvwAssignedPowers.Name = "lvwAssignedPowers";
            this.lvwAssignedPowers.Size = new System.Drawing.Size(504, 272);
            this.lvwAssignedPowers.TabIndex = 0;
            this.lvwAssignedPowers.UseCompatibleStateImageBehavior = false;
            this.lvwAssignedPowers.View = System.Windows.Forms.View.Details;
            // 
            // colAssignedPowerID
            // 
            this.colAssignedPowerID.Text = "ID";
            // 
            // colAssignedPowerName
            // 
            this.colAssignedPowerName.Text = "Power Name";
            this.colAssignedPowerName.Width = 230;
            // 
            // colAssignedPowerClass
            // 
            this.colAssignedPowerClass.Text = "Class";
            this.colAssignedPowerClass.Width = 160;
            // 
            // lblAssignedPowers
            // 
            this.lblAssignedPowers.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblAssignedPowers.Location = new System.Drawing.Point(0, 0);
            this.lblAssignedPowers.Name = "lblAssignedPowers";
            this.lblAssignedPowers.Size = new System.Drawing.Size(504, 24);
            this.lblAssignedPowers.TabIndex = 1;
            this.lblAssignedPowers.Text = "Assigned Force Powers";
            this.lblAssignedPowers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlPowerActions
            // 
            this.pnlPowerActions.Controls.Add(this.lblPowerClass);
            this.pnlPowerActions.Controls.Add(this.cboPowerClass);
            this.pnlPowerActions.Controls.Add(this.btnAddPower);
            this.pnlPowerActions.Controls.Add(this.btnRemovePower);
            this.pnlPowerActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlPowerActions.Location = new System.Drawing.Point(0, 296);
            this.pnlPowerActions.Name = "pnlPowerActions";
            this.pnlPowerActions.Size = new System.Drawing.Size(1010, 38);
            this.pnlPowerActions.TabIndex = 1;
            // 
            // lblPowerClass
            // 
            this.lblPowerClass.AutoSize = true;
            this.lblPowerClass.Location = new System.Drawing.Point(6, 12);
            this.lblPowerClass.Name = "lblPowerClass";
            this.lblPowerClass.Size = new System.Drawing.Size(35, 13);
            this.lblPowerClass.TabIndex = 0;
            this.lblPowerClass.Text = "Class:";
            // 
            // cboPowerClass
            // 
            this.cboPowerClass.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPowerClass.Location = new System.Drawing.Point(48, 8);
            this.cboPowerClass.Name = "cboPowerClass";
            this.cboPowerClass.Size = new System.Drawing.Size(150, 21);
            this.cboPowerClass.TabIndex = 1;
            this.ttpEditor.SetToolTip(this.cboPowerClass, "Select the creature class receiving the Force power.");
            // 
            // btnAddPower
            // 
            this.btnAddPower.Location = new System.Drawing.Point(206, 5);
            this.btnAddPower.Name = "btnAddPower";
            this.btnAddPower.Size = new System.Drawing.Size(140, 28);
            this.btnAddPower.TabIndex = 2;
            this.btnAddPower.Text = "Add Power";
            this.btnAddPower.UseVisualStyleBackColor = true;
            // 
            // btnRemovePower
            // 
            this.btnRemovePower.Location = new System.Drawing.Point(352, 5);
            this.btnRemovePower.Name = "btnRemovePower";
            this.btnRemovePower.Size = new System.Drawing.Size(140, 28);
            this.btnRemovePower.TabIndex = 3;
            this.btnRemovePower.Text = "Remove Power";
            this.btnRemovePower.UseVisualStyleBackColor = true;
            // 
            // rtbPowerDescription
            // 
            this.rtbPowerDescription.BackColor = System.Drawing.Color.White;
            this.rtbPowerDescription.DetectUrls = false;
            this.rtbPowerDescription.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.rtbPowerDescription.Location = new System.Drawing.Point(0, 334);
            this.rtbPowerDescription.Name = "rtbPowerDescription";
            this.rtbPowerDescription.ReadOnly = true;
            this.rtbPowerDescription.Size = new System.Drawing.Size(1010, 80);
            this.rtbPowerDescription.TabIndex = 2;
            this.rtbPowerDescription.Text = "Select a Force power to view its description.";
            // 
            // tpgAppearance
            // 
            this.tpgAppearance.AutoScroll = true;
            this.tpgAppearance.Controls.Add(this.grpAppearance);
            this.tpgAppearance.Controls.Add(this.grpAppearanceProperties);
            this.tpgAppearance.Location = new System.Drawing.Point(4, 22);
            this.tpgAppearance.Name = "tpgAppearance";
            this.tpgAppearance.Size = new System.Drawing.Size(1010, 414);
            this.tpgAppearance.TabIndex = 7;
            this.tpgAppearance.Text = "Appearance";
            this.tpgAppearance.UseVisualStyleBackColor = true;
            // 
            // grpAppearance
            // 
            this.grpAppearance.Controls.Add(this.lblAppearance);
            this.grpAppearance.Controls.Add(this.cboAppearance);
            this.grpAppearance.Controls.Add(this.lblPortrait);
            this.grpAppearance.Controls.Add(this.cboPortrait);
            this.grpAppearance.Controls.Add(this.lblGender);
            this.grpAppearance.Controls.Add(this.cboGender);
            this.grpAppearance.Controls.Add(this.lblRace);
            this.grpAppearance.Controls.Add(this.cboRace);
            this.grpAppearance.Controls.Add(this.lblSoundset);
            this.grpAppearance.Controls.Add(this.cboSoundset);
            this.grpAppearance.Controls.Add(this.lblBodyBag);
            this.grpAppearance.Controls.Add(this.cboBodyBag);
            this.grpAppearance.Controls.Add(this.lblWalkRate);
            this.grpAppearance.Controls.Add(this.cboWalkRate);
            this.grpAppearance.Controls.Add(this.lblPhenotype);
            this.grpAppearance.Controls.Add(this.cboPhenotype);
            this.grpAppearance.Location = new System.Drawing.Point(8, 8);
            this.grpAppearance.Name = "grpAppearance";
            this.grpAppearance.Size = new System.Drawing.Size(450, 304);
            this.grpAppearance.TabIndex = 0;
            this.grpAppearance.TabStop = false;
            this.grpAppearance.Text = "Creature Appearance";
            // 
            // lblAppearance
            // 
            this.lblAppearance.AutoSize = true;
            this.lblAppearance.Location = new System.Drawing.Point(12, 28);
            this.lblAppearance.Name = "lblAppearance";
            this.lblAppearance.Size = new System.Drawing.Size(68, 13);
            this.lblAppearance.TabIndex = 0;
            this.lblAppearance.Text = "Appearance:";
            // 
            // cboAppearance
            // 
            this.cboAppearance.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAppearance.Location = new System.Drawing.Point(140, 24);
            this.cboAppearance.Name = "cboAppearance";
            this.cboAppearance.Size = new System.Drawing.Size(296, 21);
            this.cboAppearance.TabIndex = 1;
            // 
            // lblPortrait
            // 
            this.lblPortrait.AutoSize = true;
            this.lblPortrait.Location = new System.Drawing.Point(12, 62);
            this.lblPortrait.Name = "lblPortrait";
            this.lblPortrait.Size = new System.Drawing.Size(43, 13);
            this.lblPortrait.TabIndex = 2;
            this.lblPortrait.Text = "Portrait:";
            // 
            // cboPortrait
            // 
            this.cboPortrait.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPortrait.Location = new System.Drawing.Point(140, 58);
            this.cboPortrait.Name = "cboPortrait";
            this.cboPortrait.Size = new System.Drawing.Size(296, 21);
            this.cboPortrait.TabIndex = 3;
            // 
            // lblGender
            // 
            this.lblGender.AutoSize = true;
            this.lblGender.Location = new System.Drawing.Point(12, 96);
            this.lblGender.Name = "lblGender";
            this.lblGender.Size = new System.Drawing.Size(45, 13);
            this.lblGender.TabIndex = 4;
            this.lblGender.Text = "Gender:";
            // 
            // cboGender
            // 
            this.cboGender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboGender.Location = new System.Drawing.Point(140, 92);
            this.cboGender.Name = "cboGender";
            this.cboGender.Size = new System.Drawing.Size(296, 21);
            this.cboGender.TabIndex = 5;
            // 
            // lblRace
            // 
            this.lblRace.AutoSize = true;
            this.lblRace.Location = new System.Drawing.Point(12, 130);
            this.lblRace.Name = "lblRace";
            this.lblRace.Size = new System.Drawing.Size(36, 13);
            this.lblRace.TabIndex = 6;
            this.lblRace.Text = "Race:";
            // 
            // cboRace
            // 
            this.cboRace.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRace.Location = new System.Drawing.Point(140, 126);
            this.cboRace.Name = "cboRace";
            this.cboRace.Size = new System.Drawing.Size(296, 21);
            this.cboRace.TabIndex = 7;
            // 
            // lblSoundset
            // 
            this.lblSoundset.AutoSize = true;
            this.lblSoundset.Location = new System.Drawing.Point(12, 164);
            this.lblSoundset.Name = "lblSoundset";
            this.lblSoundset.Size = new System.Drawing.Size(55, 13);
            this.lblSoundset.TabIndex = 8;
            this.lblSoundset.Text = "Soundset:";
            // 
            // cboSoundset
            // 
            this.cboSoundset.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSoundset.Location = new System.Drawing.Point(140, 160);
            this.cboSoundset.Name = "cboSoundset";
            this.cboSoundset.Size = new System.Drawing.Size(296, 21);
            this.cboSoundset.TabIndex = 9;
            // 
            // lblBodyBag
            // 
            this.lblBodyBag.AutoSize = true;
            this.lblBodyBag.Location = new System.Drawing.Point(12, 198);
            this.lblBodyBag.Name = "lblBodyBag";
            this.lblBodyBag.Size = new System.Drawing.Size(56, 13);
            this.lblBodyBag.TabIndex = 10;
            this.lblBodyBag.Text = "Body Bag:";
            // 
            // cboBodyBag
            // 
            this.cboBodyBag.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBodyBag.Location = new System.Drawing.Point(140, 194);
            this.cboBodyBag.Name = "cboBodyBag";
            this.cboBodyBag.Size = new System.Drawing.Size(296, 21);
            this.cboBodyBag.TabIndex = 11;
            // 
            // lblWalkRate
            // 
            this.lblWalkRate.AutoSize = true;
            this.lblWalkRate.Location = new System.Drawing.Point(12, 232);
            this.lblWalkRate.Name = "lblWalkRate";
            this.lblWalkRate.Size = new System.Drawing.Size(61, 13);
            this.lblWalkRate.TabIndex = 12;
            this.lblWalkRate.Text = "Walk Rate:";
            // 
            // cboWalkRate
            // 
            this.cboWalkRate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboWalkRate.Location = new System.Drawing.Point(140, 228);
            this.cboWalkRate.Name = "cboWalkRate";
            this.cboWalkRate.Size = new System.Drawing.Size(296, 21);
            this.cboWalkRate.TabIndex = 13;
            // 
            // lblPhenotype
            // 
            this.lblPhenotype.AutoSize = true;
            this.lblPhenotype.Location = new System.Drawing.Point(12, 266);
            this.lblPhenotype.Name = "lblPhenotype";
            this.lblPhenotype.Size = new System.Drawing.Size(61, 13);
            this.lblPhenotype.TabIndex = 14;
            this.lblPhenotype.Text = "Phenotype:";
            // 
            // cboPhenotype
            // 
            this.cboPhenotype.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPhenotype.Location = new System.Drawing.Point(140, 262);
            this.cboPhenotype.Name = "cboPhenotype";
            this.cboPhenotype.Size = new System.Drawing.Size(296, 21);
            this.cboPhenotype.TabIndex = 15;
            // 
            // grpAppearanceProperties
            // 
            this.grpAppearanceProperties.Controls.Add(this.prgAppearanceProperties);
            this.grpAppearanceProperties.Location = new System.Drawing.Point(466, 8);
            this.grpAppearanceProperties.Name = "grpAppearanceProperties";
            this.grpAppearanceProperties.Size = new System.Drawing.Size(286, 304);
            this.grpAppearanceProperties.TabIndex = 1;
            this.grpAppearanceProperties.TabStop = false;
            this.grpAppearanceProperties.Text = "Appearance Properties";
            // 
            // prgAppearanceProperties
            // 
            this.prgAppearanceProperties.Dock = System.Windows.Forms.DockStyle.Fill;
            this.prgAppearanceProperties.Location = new System.Drawing.Point(3, 16);
            this.prgAppearanceProperties.Name = "prgAppearanceProperties";
            this.prgAppearanceProperties.Size = new System.Drawing.Size(280, 285);
            this.prgAppearanceProperties.TabIndex = 0;
            // 
            // tpgInventory
            // 
            this.tpgInventory.Controls.Add(this.spcInventory);
            this.tpgInventory.Controls.Add(this.tlsInventory);
            this.tpgInventory.Location = new System.Drawing.Point(4, 22);
            this.tpgInventory.Name = "tpgInventory";
            this.tpgInventory.Size = new System.Drawing.Size(1010, 414);
            this.tpgInventory.TabIndex = 8;
            this.tpgInventory.Text = "Inventory";
            this.tpgInventory.UseVisualStyleBackColor = true;
            // 
            // spcInventory
            // 
            this.spcInventory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spcInventory.Location = new System.Drawing.Point(0, 25);
            this.spcInventory.Name = "spcInventory";
            // 
            // spcInventory.Panel1
            // 
            this.spcInventory.Panel1.Controls.Add(this.lvwInventory);
            this.spcInventory.Panel1MinSize = 220;
            // 
            // spcInventory.Panel2
            // 
            this.spcInventory.Panel2.Controls.Add(this.prgInventoryItem);
            this.spcInventory.Panel2MinSize = 180;
            this.spcInventory.Size = new System.Drawing.Size(1010, 389);
            this.spcInventory.SplitterDistance = 650;
            this.spcInventory.SplitterWidth = 6;
            this.spcInventory.TabIndex = 0;
            // 
            // lvwInventory
            // 
            this.lvwInventory.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colInventoryResRef,
            this.colInventoryName,
            this.colInventoryQuantity,
            this.colInventoryDroppable,
            this.colInventoryStatus});
            this.lvwInventory.ContextMenuStrip = this.cmsInventory;
            this.lvwInventory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwInventory.FullRowSelect = true;
            this.lvwInventory.GridLines = true;
            this.lvwInventory.HideSelection = false;
            this.lvwInventory.Location = new System.Drawing.Point(0, 0);
            this.lvwInventory.Name = "lvwInventory";
            this.lvwInventory.Size = new System.Drawing.Size(650, 389);
            this.lvwInventory.TabIndex = 0;
            this.lvwInventory.UseCompatibleStateImageBehavior = false;
            this.lvwInventory.View = System.Windows.Forms.View.Details;
            // 
            // colInventoryResRef
            // 
            this.colInventoryResRef.Text = "Item ResRef";
            this.colInventoryResRef.Width = 130;
            // 
            // colInventoryName
            // 
            this.colInventoryName.Text = "Item Name";
            this.colInventoryName.Width = 210;
            // 
            // colInventoryQuantity
            // 
            this.colInventoryQuantity.Text = "Quantity";
            this.colInventoryQuantity.Width = 70;
            // 
            // colInventoryDroppable
            // 
            this.colInventoryDroppable.Text = "Droppable";
            this.colInventoryDroppable.Width = 90;
            // 
            // colInventoryStatus
            // 
            this.colInventoryStatus.Text = "Status";
            this.colInventoryStatus.Width = 120;
            // 
            // cmsInventory
            // 
            this.cmsInventory.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuInventoryAdd,
            this.mnuInventoryRemove,
            this.mnuInventoryDuplicate,
            this.mnuInventoryOpenResource,
            this.mnuInventoryProperties});
            this.cmsInventory.Name = "cmsInventory";
            this.cmsInventory.Size = new System.Drawing.Size(178, 114);
            // 
            // mnuInventoryAdd
            // 
            this.mnuInventoryAdd.Name = "mnuInventoryAdd";
            this.mnuInventoryAdd.Size = new System.Drawing.Size(177, 22);
            this.mnuInventoryAdd.Text = "Add Item...";
            // 
            // mnuInventoryRemove
            // 
            this.mnuInventoryRemove.Name = "mnuInventoryRemove";
            this.mnuInventoryRemove.Size = new System.Drawing.Size(177, 22);
            this.mnuInventoryRemove.Text = "Remove Item";
            // 
            // mnuInventoryDuplicate
            // 
            this.mnuInventoryDuplicate.Name = "mnuInventoryDuplicate";
            this.mnuInventoryDuplicate.Size = new System.Drawing.Size(177, 22);
            this.mnuInventoryDuplicate.Text = "Duplicate Item";
            // 
            // mnuInventoryOpenResource
            // 
            this.mnuInventoryOpenResource.Name = "mnuInventoryOpenResource";
            this.mnuInventoryOpenResource.Size = new System.Drawing.Size(177, 22);
            this.mnuInventoryOpenResource.Text = "Open in Item Editor";
            // 
            // mnuInventoryProperties
            // 
            this.mnuInventoryProperties.Name = "mnuInventoryProperties";
            this.mnuInventoryProperties.Size = new System.Drawing.Size(177, 22);
            this.mnuInventoryProperties.Text = "Properties";
            // 
            // prgInventoryItem
            // 
            this.prgInventoryItem.Dock = System.Windows.Forms.DockStyle.Fill;
            this.prgInventoryItem.Location = new System.Drawing.Point(0, 0);
            this.prgInventoryItem.Name = "prgInventoryItem";
            this.prgInventoryItem.Size = new System.Drawing.Size(354, 389);
            this.prgInventoryItem.TabIndex = 0;
            // 
            // tlsInventory
            // 
            this.tlsInventory.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsInventory.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbAddInventoryItem,
            this.tsbRemoveInventoryItem,
            this.tsbDuplicateInventoryItem,
            this.tsbClearInventory,
            this.tsbValidateInventory});
            this.tlsInventory.Location = new System.Drawing.Point(0, 0);
            this.tlsInventory.Name = "tlsInventory";
            this.tlsInventory.Size = new System.Drawing.Size(1010, 25);
            this.tlsInventory.TabIndex = 1;
            // 
            // tsbAddInventoryItem
            // 
            this.tsbAddInventoryItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbAddInventoryItem.Name = "tsbAddInventoryItem";
            this.tsbAddInventoryItem.Size = new System.Drawing.Size(60, 22);
            this.tsbAddInventoryItem.Text = "Add Item";
            // 
            // tsbRemoveInventoryItem
            // 
            this.tsbRemoveInventoryItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRemoveInventoryItem.Name = "tsbRemoveInventoryItem";
            this.tsbRemoveInventoryItem.Size = new System.Drawing.Size(81, 22);
            this.tsbRemoveInventoryItem.Text = "Remove Item";
            // 
            // tsbDuplicateInventoryItem
            // 
            this.tsbDuplicateInventoryItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbDuplicateInventoryItem.Name = "tsbDuplicateInventoryItem";
            this.tsbDuplicateInventoryItem.Size = new System.Drawing.Size(61, 22);
            this.tsbDuplicateInventoryItem.Text = "Duplicate";
            // 
            // tsbClearInventory
            // 
            this.tsbClearInventory.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbClearInventory.Name = "tsbClearInventory";
            this.tsbClearInventory.Size = new System.Drawing.Size(91, 22);
            this.tsbClearInventory.Text = "Clear Inventory";
            // 
            // tsbValidateInventory
            // 
            this.tsbValidateInventory.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbValidateInventory.Name = "tsbValidateInventory";
            this.tsbValidateInventory.Size = new System.Drawing.Size(84, 22);
            this.tsbValidateInventory.Text = "Validate Items";
            // 
            // tpgEquipment
            // 
            this.tpgEquipment.Controls.Add(this.spcEquipment);
            this.tpgEquipment.Controls.Add(this.tlsEquipment);
            this.tpgEquipment.Location = new System.Drawing.Point(4, 22);
            this.tpgEquipment.Name = "tpgEquipment";
            this.tpgEquipment.Size = new System.Drawing.Size(1010, 414);
            this.tpgEquipment.TabIndex = 9;
            this.tpgEquipment.Text = "Equipment";
            this.tpgEquipment.UseVisualStyleBackColor = true;
            // 
            // spcEquipment
            // 
            this.spcEquipment.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spcEquipment.Location = new System.Drawing.Point(0, 25);
            this.spcEquipment.Name = "spcEquipment";
            // 
            // spcEquipment.Panel1
            // 
            this.spcEquipment.Panel1.Controls.Add(this.lvwEquipment);
            this.spcEquipment.Panel1MinSize = 220;
            // 
            // spcEquipment.Panel2
            // 
            this.spcEquipment.Panel2.Controls.Add(this.prgEquipmentItem);
            this.spcEquipment.Panel2MinSize = 180;
            this.spcEquipment.Size = new System.Drawing.Size(1010, 389);
            this.spcEquipment.SplitterDistance = 650;
            this.spcEquipment.SplitterWidth = 6;
            this.spcEquipment.TabIndex = 0;
            // 
            // lvwEquipment
            // 
            this.lvwEquipment.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colEquipmentSlot,
            this.colEquipmentResRef,
            this.colEquipmentName,
            this.colEquipmentStatus});
            this.lvwEquipment.ContextMenuStrip = this.cmsEquipment;
            this.lvwEquipment.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwEquipment.FullRowSelect = true;
            this.lvwEquipment.GridLines = true;
            this.lvwEquipment.HideSelection = false;
            this.lvwEquipment.Location = new System.Drawing.Point(0, 0);
            this.lvwEquipment.MultiSelect = false;
            this.lvwEquipment.Name = "lvwEquipment";
            this.lvwEquipment.Size = new System.Drawing.Size(650, 389);
            this.lvwEquipment.TabIndex = 0;
            this.lvwEquipment.UseCompatibleStateImageBehavior = false;
            this.lvwEquipment.View = System.Windows.Forms.View.Details;
            // 
            // colEquipmentSlot
            // 
            this.colEquipmentSlot.Text = "Equipment Slot";
            this.colEquipmentSlot.Width = 160;
            // 
            // colEquipmentResRef
            // 
            this.colEquipmentResRef.Text = "Item ResRef";
            this.colEquipmentResRef.Width = 140;
            // 
            // colEquipmentName
            // 
            this.colEquipmentName.Text = "Item Name";
            this.colEquipmentName.Width = 210;
            // 
            // colEquipmentStatus
            // 
            this.colEquipmentStatus.Text = "Status";
            this.colEquipmentStatus.Width = 120;
            // 
            // cmsEquipment
            // 
            this.cmsEquipment.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuEquipmentAssign,
            this.mnuEquipmentRemove,
            this.mnuEquipmentOpenResource});
            this.cmsEquipment.Name = "cmsEquipment";
            this.cmsEquipment.Size = new System.Drawing.Size(180, 70);
            // 
            // mnuEquipmentAssign
            // 
            this.mnuEquipmentAssign.Name = "mnuEquipmentAssign";
            this.mnuEquipmentAssign.Size = new System.Drawing.Size(179, 22);
            this.mnuEquipmentAssign.Text = "Assign Equipment...";
            // 
            // mnuEquipmentRemove
            // 
            this.mnuEquipmentRemove.Name = "mnuEquipmentRemove";
            this.mnuEquipmentRemove.Size = new System.Drawing.Size(179, 22);
            this.mnuEquipmentRemove.Text = "Unequip Item";
            // 
            // mnuEquipmentOpenResource
            // 
            this.mnuEquipmentOpenResource.Name = "mnuEquipmentOpenResource";
            this.mnuEquipmentOpenResource.Size = new System.Drawing.Size(179, 22);
            this.mnuEquipmentOpenResource.Text = "Open in Item Editor";
            // 
            // prgEquipmentItem
            // 
            this.prgEquipmentItem.Dock = System.Windows.Forms.DockStyle.Fill;
            this.prgEquipmentItem.Location = new System.Drawing.Point(0, 0);
            this.prgEquipmentItem.Name = "prgEquipmentItem";
            this.prgEquipmentItem.Size = new System.Drawing.Size(354, 389);
            this.prgEquipmentItem.TabIndex = 0;
            // 
            // tlsEquipment
            // 
            this.tlsEquipment.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsEquipment.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbEquipItem,
            this.tsbUnequipItem,
            this.tsbClearEquipment,
            this.tsbValidateEquipment});
            this.tlsEquipment.Location = new System.Drawing.Point(0, 0);
            this.tlsEquipment.Name = "tlsEquipment";
            this.tlsEquipment.Size = new System.Drawing.Size(1010, 25);
            this.tlsEquipment.TabIndex = 1;
            // 
            // tsbEquipItem
            // 
            this.tsbEquipItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbEquipItem.Name = "tsbEquipItem";
            this.tsbEquipItem.Size = new System.Drawing.Size(107, 22);
            this.tsbEquipItem.Text = "Assign Equipment";
            // 
            // tsbUnequipItem
            // 
            this.tsbUnequipItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbUnequipItem.Name = "tsbUnequipItem";
            this.tsbUnequipItem.Size = new System.Drawing.Size(83, 22);
            this.tsbUnequipItem.Text = "Unequip Item";
            // 
            // tsbClearEquipment
            // 
            this.tsbClearEquipment.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbClearEquipment.Name = "tsbClearEquipment";
            this.tsbClearEquipment.Size = new System.Drawing.Size(99, 22);
            this.tsbClearEquipment.Text = "Clear Equipment";
            // 
            // tsbValidateEquipment
            // 
            this.tsbValidateEquipment.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbValidateEquipment.Name = "tsbValidateEquipment";
            this.tsbValidateEquipment.Size = new System.Drawing.Size(113, 22);
            this.tsbValidateEquipment.Text = "Validate Equipment";
            // 
            // tpgScripts
            // 
            this.tpgScripts.Controls.Add(this.dgvScripts);
            this.tpgScripts.Controls.Add(this.tlsScripts);
            this.tpgScripts.Location = new System.Drawing.Point(4, 22);
            this.tpgScripts.Name = "tpgScripts";
            this.tpgScripts.Size = new System.Drawing.Size(1010, 414);
            this.tpgScripts.TabIndex = 10;
            this.tpgScripts.Text = "Scripts";
            this.tpgScripts.UseVisualStyleBackColor = true;
            // 
            // dgvScripts
            // 
            this.dgvScripts.AllowUserToAddRows = false;
            this.dgvScripts.AllowUserToDeleteRows = false;
            this.dgvScripts.AllowUserToOrderColumns = true;
            this.dgvScripts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvScripts.BackgroundColor = System.Drawing.Color.White;
            this.dgvScripts.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colScriptEvent,
            this.colScriptField,
            this.colScriptResRef,
            this.colScriptBrowse});
            this.dgvScripts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvScripts.Location = new System.Drawing.Point(0, 25);
            this.dgvScripts.MultiSelect = false;
            this.dgvScripts.Name = "dgvScripts";
            this.dgvScripts.RowHeadersVisible = false;
            this.dgvScripts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvScripts.Size = new System.Drawing.Size(1010, 389);
            this.dgvScripts.TabIndex = 0;
            // 
            // colScriptEvent
            // 
            this.colScriptEvent.FillWeight = 140F;
            this.colScriptEvent.HeaderText = "Creature Event";
            this.colScriptEvent.Name = "colScriptEvent";
            this.colScriptEvent.ReadOnly = true;
            // 
            // colScriptField
            // 
            this.colScriptField.HeaderText = "GFF Field";
            this.colScriptField.Name = "colScriptField";
            this.colScriptField.ReadOnly = true;
            // 
            // colScriptResRef
            // 
            this.colScriptResRef.FillWeight = 160F;
            this.colScriptResRef.HeaderText = "Script ResRef";
            this.colScriptResRef.MaxInputLength = 16;
            this.colScriptResRef.Name = "colScriptResRef";
            // 
            // colScriptBrowse
            // 
            this.colScriptBrowse.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colScriptBrowse.HeaderText = "Browse";
            this.colScriptBrowse.Name = "colScriptBrowse";
            this.colScriptBrowse.Text = "...";
            this.colScriptBrowse.UseColumnTextForButtonValue = true;
            this.colScriptBrowse.Width = 65;
            // 
            // tlsScripts
            // 
            this.tlsScripts.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsScripts.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbBrowseScript,
            this.tsbOpenScript,
            this.tsbClearScript,
            this.tsbValidateScripts});
            this.tlsScripts.Location = new System.Drawing.Point(0, 0);
            this.tlsScripts.Name = "tlsScripts";
            this.tlsScripts.Size = new System.Drawing.Size(1010, 25);
            this.tlsScripts.TabIndex = 1;
            // 
            // tsbBrowseScript
            // 
            this.tsbBrowseScript.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbBrowseScript.Name = "tsbBrowseScript";
            this.tsbBrowseScript.Size = new System.Drawing.Size(82, 22);
            this.tsbBrowseScript.Text = "Browse Script";
            // 
            // tsbOpenScript
            // 
            this.tsbOpenScript.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbOpenScript.Name = "tsbOpenScript";
            this.tsbOpenScript.Size = new System.Drawing.Size(120, 22);
            this.tsbOpenScript.Text = "Open in Script Editor";
            // 
            // tsbClearScript
            // 
            this.tsbClearScript.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbClearScript.Name = "tsbClearScript";
            this.tsbClearScript.Size = new System.Drawing.Size(104, 22);
            this.tsbClearScript.Text = "Clear Assignment";
            // 
            // tsbValidateScripts
            // 
            this.tsbValidateScripts.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbValidateScripts.Name = "tsbValidateScripts";
            this.tsbValidateScripts.Size = new System.Drawing.Size(90, 22);
            this.tsbValidateScripts.Text = "Validate Scripts";
            // 
            // tpgAdvanced
            // 
            this.tpgAdvanced.Controls.Add(this.prgAdvanced);
            this.tpgAdvanced.Location = new System.Drawing.Point(4, 22);
            this.tpgAdvanced.Name = "tpgAdvanced";
            this.tpgAdvanced.Size = new System.Drawing.Size(1010, 414);
            this.tpgAdvanced.TabIndex = 11;
            this.tpgAdvanced.Text = "Advanced";
            this.tpgAdvanced.UseVisualStyleBackColor = true;
            // 
            // prgAdvanced
            // 
            this.prgAdvanced.Dock = System.Windows.Forms.DockStyle.Fill;
            this.prgAdvanced.Location = new System.Drawing.Point(0, 0);
            this.prgAdvanced.Name = "prgAdvanced";
            this.prgAdvanced.PropertySort = System.Windows.Forms.PropertySort.Categorized;
            this.prgAdvanced.Size = new System.Drawing.Size(1010, 414);
            this.prgAdvanced.TabIndex = 0;
            // 
            // tpgComments
            // 
            this.tpgComments.Controls.Add(this.rtbComments);
            this.tpgComments.Location = new System.Drawing.Point(4, 22);
            this.tpgComments.Name = "tpgComments";
            this.tpgComments.Size = new System.Drawing.Size(1010, 414);
            this.tpgComments.TabIndex = 12;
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
            this.rtbComments.Size = new System.Drawing.Size(1010, 414);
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
            this.tabDiagnostics.Size = new System.Drawing.Size(1205, 162);
            this.tabDiagnostics.TabIndex = 0;
            // 
            // tpgValidation
            // 
            this.tpgValidation.Controls.Add(this.lvwValidation);
            this.tpgValidation.Location = new System.Drawing.Point(4, 22);
            this.tpgValidation.Name = "tpgValidation";
            this.tpgValidation.Size = new System.Drawing.Size(1197, 136);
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
            this.lvwValidation.Size = new System.Drawing.Size(1197, 136);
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
            this.tpgDependencies.Size = new System.Drawing.Size(1256, 136);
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
            this.lvwDependencies.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwDependencies.FullRowSelect = true;
            this.lvwDependencies.GridLines = true;
            this.lvwDependencies.HideSelection = false;
            this.lvwDependencies.Location = new System.Drawing.Point(0, 0);
            this.lvwDependencies.Name = "lvwDependencies";
            this.lvwDependencies.Size = new System.Drawing.Size(1256, 136);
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
            // tpgHistory
            // 
            this.tpgHistory.Controls.Add(this.lvwHistory);
            this.tpgHistory.Location = new System.Drawing.Point(4, 22);
            this.tpgHistory.Name = "tpgHistory";
            this.tpgHistory.Size = new System.Drawing.Size(1256, 136);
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
            this.lvwHistory.Size = new System.Drawing.Size(1256, 136);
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
            this.tpgOutput.Size = new System.Drawing.Size(1256, 136);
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
            this.rtbOutput.Size = new System.Drawing.Size(1256, 136);
            this.rtbOutput.TabIndex = 0;
            this.rtbOutput.Text = "Odyssey Creature Editor - Ready.\nNo creature loaded.";
            this.rtbOutput.WordWrap = false;
            // 
            // stsEditor
            // 
            this.stsEditor.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.stlStatus,
            this.stlLevel,
            this.stlClasses,
            this.stlFeats,
            this.stlPowers,
            this.stlInventory,
            this.stlModified,
            this.stpProgress});
            this.stsEditor.Location = new System.Drawing.Point(0, 698);
            this.stsEditor.Name = "stsEditor";
            this.stsEditor.Size = new System.Drawing.Size(1221, 22);
            this.stsEditor.TabIndex = 5;
            // 
            // stlStatus
            // 
            this.stlStatus.Name = "stlStatus";
            this.stlStatus.Size = new System.Drawing.Size(736, 17);
            this.stlStatus.Spring = true;
            this.stlStatus.Text = "Ready";
            this.stlStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // stlLevel
            // 
            this.stlLevel.Name = "stlLevel";
            this.stlLevel.Size = new System.Drawing.Size(50, 17);
            this.stlLevel.Text = "Level: --";
            // 
            // stlClasses
            // 
            this.stlClasses.Name = "stlClasses";
            this.stlClasses.Size = new System.Drawing.Size(57, 17);
            this.stlClasses.Text = "Classes: 0";
            // 
            // stlFeats
            // 
            this.stlFeats.Name = "stlFeats";
            this.stlFeats.Size = new System.Drawing.Size(46, 17);
            this.stlFeats.Text = "Feats: 0";
            // 
            // stlPowers
            // 
            this.stlPowers.Name = "stlPowers";
            this.stlPowers.Size = new System.Drawing.Size(57, 17);
            this.stlPowers.Text = "Powers: 0";
            // 
            // stlInventory
            // 
            this.stlInventory.Name = "stlInventory";
            this.stlInventory.Size = new System.Drawing.Size(48, 17);
            this.stlInventory.Text = "Items: 0";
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
            // OdysseyCreatureEditorForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1221, 720);
            this.Controls.Add(this.spcMain);
            this.Controls.Add(this.pnlResource);
            this.Controls.Add(this.tlsEditor);
            this.Controls.Add(this.stsEditor);
            this.MinimumSize = new System.Drawing.Size(1000, 620);
            this.Name = "OdysseyCreatureEditorForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Odyssey Desktop - Creature Editor";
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
            ((System.ComponentModel.ISupportInitialize)(this.picPortrait)).EndInit();
            this.tabCreature.ResumeLayout(false);
            this.tpgGeneral.ResumeLayout(false);
            this.grpIdentity.ResumeLayout(false);
            this.grpIdentity.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudChallengeRating)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAlignment)).EndInit();
            this.grpCreatureFlags.ResumeLayout(false);
            this.grpCreatureFlags.PerformLayout();
            this.grpDescription.ResumeLayout(false);
            this.tpgAttributes.ResumeLayout(false);
            this.grpAttributes.ResumeLayout(false);
            this.grpAttributes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudStrength)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDexterity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudConstitution)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudIntelligence)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudWisdom)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCharisma)).EndInit();
            this.grpAttributeSummary.ResumeLayout(false);
            this.tpgCombat.ResumeLayout(false);
            this.grpVitalStatistics.ResumeLayout(false);
            this.grpVitalStatistics.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudBaseHitPoints)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCurrentHitPoints)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMaximumHitPoints)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCurrentForcePoints)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMaximumForcePoints)).EndInit();
            this.grpSavingThrows.ResumeLayout(false);
            this.grpSavingThrows.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudFortitude)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudReflex)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudWill)).EndInit();
            this.grpCombatProperties.ResumeLayout(false);
            this.tpgClasses.ResumeLayout(false);
            this.tpgClasses.PerformLayout();
            this.spcClasses.Panel1.ResumeLayout(false);
            this.spcClasses.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcClasses)).EndInit();
            this.spcClasses.ResumeLayout(false);
            this.tlsClasses.ResumeLayout(false);
            this.tlsClasses.PerformLayout();
            this.tpgSkills.ResumeLayout(false);
            this.tpgSkills.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSkills)).EndInit();
            this.tlsSkills.ResumeLayout(false);
            this.tlsSkills.PerformLayout();
            this.tpgFeats.ResumeLayout(false);
            this.spcFeats.Panel1.ResumeLayout(false);
            this.spcFeats.Panel1.PerformLayout();
            this.spcFeats.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcFeats)).EndInit();
            this.spcFeats.ResumeLayout(false);
            this.pnlFeatActions.ResumeLayout(false);
            this.tpgPowers.ResumeLayout(false);
            this.spcPowers.Panel1.ResumeLayout(false);
            this.spcPowers.Panel1.PerformLayout();
            this.spcPowers.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcPowers)).EndInit();
            this.spcPowers.ResumeLayout(false);
            this.pnlPowerActions.ResumeLayout(false);
            this.pnlPowerActions.PerformLayout();
            this.tpgAppearance.ResumeLayout(false);
            this.grpAppearance.ResumeLayout(false);
            this.grpAppearance.PerformLayout();
            this.grpAppearanceProperties.ResumeLayout(false);
            this.tpgInventory.ResumeLayout(false);
            this.tpgInventory.PerformLayout();
            this.spcInventory.Panel1.ResumeLayout(false);
            this.spcInventory.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcInventory)).EndInit();
            this.spcInventory.ResumeLayout(false);
            this.cmsInventory.ResumeLayout(false);
            this.tlsInventory.ResumeLayout(false);
            this.tlsInventory.PerformLayout();
            this.tpgEquipment.ResumeLayout(false);
            this.tpgEquipment.PerformLayout();
            this.spcEquipment.Panel1.ResumeLayout(false);
            this.spcEquipment.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcEquipment)).EndInit();
            this.spcEquipment.ResumeLayout(false);
            this.cmsEquipment.ResumeLayout(false);
            this.tlsEquipment.ResumeLayout(false);
            this.tlsEquipment.PerformLayout();
            this.tpgScripts.ResumeLayout(false);
            this.tpgScripts.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvScripts)).EndInit();
            this.tlsScripts.ResumeLayout(false);
            this.tlsScripts.PerformLayout();
            this.tpgAdvanced.ResumeLayout(false);
            this.tpgComments.ResumeLayout(false);
            this.tabDiagnostics.ResumeLayout(false);
            this.tpgValidation.ResumeLayout(false);
            this.tpgDependencies.ResumeLayout(false);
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
        private System.Windows.Forms.PictureBox picPortrait;
        private System.Windows.Forms.Label lblCreatureName;
        private System.Windows.Forms.Label lblCreatureTag;
        private System.Windows.Forms.Label lblCreatureAppearance;
        private System.Windows.Forms.Label lblCreatureFaction;
        private System.Windows.Forms.Label lblCreatureLevel;
        private System.Windows.Forms.Label lblCreatureCR;
        private System.Windows.Forms.Button btnRefreshPreview;

        private System.Windows.Forms.TabControl tabCreature;
        private System.Windows.Forms.TabPage tpgGeneral;
        private System.Windows.Forms.TabPage tpgAttributes;
        private System.Windows.Forms.TabPage tpgCombat;
        private System.Windows.Forms.TabPage tpgClasses;
        private System.Windows.Forms.TabPage tpgSkills;
        private System.Windows.Forms.TabPage tpgFeats;
        private System.Windows.Forms.TabPage tpgPowers;
        private System.Windows.Forms.TabPage tpgAppearance;
        private System.Windows.Forms.TabPage tpgInventory;
        private System.Windows.Forms.TabPage tpgEquipment;
        private System.Windows.Forms.TabPage tpgScripts;
        private System.Windows.Forms.TabPage tpgAdvanced;
        private System.Windows.Forms.TabPage tpgComments;

        private System.Windows.Forms.GroupBox grpIdentity;
        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.Button btnFirstName;
        private System.Windows.Forms.Label lblLastName;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.Button btnLastName;
        private System.Windows.Forms.Label lblTag;
        private System.Windows.Forms.TextBox txtTag;
        private System.Windows.Forms.Label lblResRef;
        private System.Windows.Forms.TextBox txtResRef;
        private System.Windows.Forms.Label lblConversation;
        private System.Windows.Forms.TextBox txtConversation;
        private System.Windows.Forms.Button btnConversation;
        private System.Windows.Forms.Label lblFaction;
        private System.Windows.Forms.ComboBox cboFaction;
        private System.Windows.Forms.Label lblChallengeRating;
        private System.Windows.Forms.NumericUpDown nudChallengeRating;
        private System.Windows.Forms.Label lblAlignment;
        private System.Windows.Forms.NumericUpDown nudAlignment;

        private System.Windows.Forms.GroupBox grpCreatureFlags;
        private System.Windows.Forms.CheckBox chkPlot;
        private System.Windows.Forms.CheckBox chkImmortal;
        private System.Windows.Forms.CheckBox chkDisarmable;
        private System.Windows.Forms.CheckBox chkNoPermanentDeath;
        private System.Windows.Forms.CheckBox chkInterruptable;
        private System.Windows.Forms.CheckBox chkIsPC;
        private System.Windows.Forms.CheckBox chkNotReorienting;

        private System.Windows.Forms.GroupBox grpDescription;
        private System.Windows.Forms.RichTextBox rtbDescription;

        private System.Windows.Forms.GroupBox grpAttributes;
        private System.Windows.Forms.Label lblStrength;
        private System.Windows.Forms.Label lblDexterity;
        private System.Windows.Forms.Label lblConstitution;
        private System.Windows.Forms.Label lblIntelligence;
        private System.Windows.Forms.Label lblWisdom;
        private System.Windows.Forms.Label lblCharisma;

        private System.Windows.Forms.NumericUpDown nudStrength;
        private System.Windows.Forms.NumericUpDown nudDexterity;
        private System.Windows.Forms.NumericUpDown nudConstitution;
        private System.Windows.Forms.NumericUpDown nudIntelligence;
        private System.Windows.Forms.NumericUpDown nudWisdom;
        private System.Windows.Forms.NumericUpDown nudCharisma;

        private System.Windows.Forms.Label lblStrengthModifier;
        private System.Windows.Forms.Label lblDexterityModifier;
        private System.Windows.Forms.Label lblConstitutionModifier;
        private System.Windows.Forms.Label lblIntelligenceModifier;
        private System.Windows.Forms.Label lblWisdomModifier;
        private System.Windows.Forms.Label lblCharismaModifier;

        private System.Windows.Forms.Button btnResetAttributes;
        private System.Windows.Forms.GroupBox grpAttributeSummary;
        private System.Windows.Forms.PropertyGrid prgAttributeSummary;

        private System.Windows.Forms.GroupBox grpVitalStatistics;
        private System.Windows.Forms.Label lblBaseHitPoints;
        private System.Windows.Forms.Label lblCurrentHitPoints;
        private System.Windows.Forms.Label lblMaximumHitPoints;
        private System.Windows.Forms.Label lblCurrentForcePoints;
        private System.Windows.Forms.Label lblMaximumForcePoints;

        private System.Windows.Forms.NumericUpDown nudBaseHitPoints;
        private System.Windows.Forms.NumericUpDown nudCurrentHitPoints;
        private System.Windows.Forms.NumericUpDown nudMaximumHitPoints;
        private System.Windows.Forms.NumericUpDown nudCurrentForcePoints;
        private System.Windows.Forms.NumericUpDown nudMaximumForcePoints;

        private System.Windows.Forms.GroupBox grpSavingThrows;
        private System.Windows.Forms.Label lblFortitude;
        private System.Windows.Forms.Label lblReflex;
        private System.Windows.Forms.Label lblWill;
        private System.Windows.Forms.NumericUpDown nudFortitude;
        private System.Windows.Forms.NumericUpDown nudReflex;
        private System.Windows.Forms.NumericUpDown nudWill;

        private System.Windows.Forms.GroupBox grpCombatProperties;
        private System.Windows.Forms.PropertyGrid prgCombatProperties;

        private System.Windows.Forms.ToolStrip tlsClasses;
        private System.Windows.Forms.ToolStripButton tsbAddClass;
        private System.Windows.Forms.ToolStripButton tsbRemoveClass;
        private System.Windows.Forms.ToolStripButton tsbMoveClassUp;
        private System.Windows.Forms.ToolStripButton tsbMoveClassDown;

        private System.Windows.Forms.SplitContainer spcClasses;
        private System.Windows.Forms.ListView lvwClasses;
        private System.Windows.Forms.ColumnHeader colClassID;
        private System.Windows.Forms.ColumnHeader colClassName;
        private System.Windows.Forms.ColumnHeader colClassLevel;
        private System.Windows.Forms.PropertyGrid prgClassProperties;

        private System.Windows.Forms.DataGridView dgvSkills;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSkillID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSkillName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSkillRank;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSkillAbility;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSkillModifier;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSkillTotal;

        private System.Windows.Forms.ToolStrip tlsSkills;
        private System.Windows.Forms.ToolStripButton tsbResetSkills;
        private System.Windows.Forms.ToolStripButton tsbRefreshSkills;

        private System.Windows.Forms.SplitContainer spcFeats;
        private System.Windows.Forms.Label lblAvailableFeats;
        private System.Windows.Forms.Label lblAssignedFeats;
        private System.Windows.Forms.TextBox txtFeatSearch;
        private System.Windows.Forms.ListView lvwAvailableFeats;
        private System.Windows.Forms.ColumnHeader colAvailableFeatID;
        private System.Windows.Forms.ColumnHeader colAvailableFeatName;
        private System.Windows.Forms.ListView lvwAssignedFeats;
        private System.Windows.Forms.ColumnHeader colAssignedFeatID;
        private System.Windows.Forms.ColumnHeader colAssignedFeatName;
        private System.Windows.Forms.Panel pnlFeatActions;
        private System.Windows.Forms.Button btnAddFeat;
        private System.Windows.Forms.Button btnRemoveFeat;
        private System.Windows.Forms.RichTextBox rtbFeatDescription;

        private System.Windows.Forms.SplitContainer spcPowers;
        private System.Windows.Forms.Label lblAvailablePowers;
        private System.Windows.Forms.Label lblAssignedPowers;
        private System.Windows.Forms.TextBox txtPowerSearch;
        private System.Windows.Forms.ListView lvwAvailablePowers;
        private System.Windows.Forms.ColumnHeader colAvailablePowerID;
        private System.Windows.Forms.ColumnHeader colAvailablePowerName;
        private System.Windows.Forms.ListView lvwAssignedPowers;
        private System.Windows.Forms.ColumnHeader colAssignedPowerID;
        private System.Windows.Forms.ColumnHeader colAssignedPowerName;
        private System.Windows.Forms.ColumnHeader colAssignedPowerClass;
        private System.Windows.Forms.Panel pnlPowerActions;
        private System.Windows.Forms.Label lblPowerClass;
        private System.Windows.Forms.ComboBox cboPowerClass;
        private System.Windows.Forms.Button btnAddPower;
        private System.Windows.Forms.Button btnRemovePower;
        private System.Windows.Forms.RichTextBox rtbPowerDescription;

        private System.Windows.Forms.GroupBox grpAppearance;
        private System.Windows.Forms.Label lblAppearance;
        private System.Windows.Forms.ComboBox cboAppearance;
        private System.Windows.Forms.Label lblPortrait;
        private System.Windows.Forms.ComboBox cboPortrait;
        private System.Windows.Forms.Label lblGender;
        private System.Windows.Forms.ComboBox cboGender;
        private System.Windows.Forms.Label lblRace;
        private System.Windows.Forms.ComboBox cboRace;
        private System.Windows.Forms.Label lblSoundset;
        private System.Windows.Forms.ComboBox cboSoundset;
        private System.Windows.Forms.Label lblBodyBag;
        private System.Windows.Forms.ComboBox cboBodyBag;
        private System.Windows.Forms.Label lblWalkRate;
        private System.Windows.Forms.ComboBox cboWalkRate;
        private System.Windows.Forms.Label lblPhenotype;
        private System.Windows.Forms.ComboBox cboPhenotype;

        private System.Windows.Forms.GroupBox grpAppearanceProperties;
        private System.Windows.Forms.PropertyGrid prgAppearanceProperties;

        private System.Windows.Forms.ToolStrip tlsInventory;
        private System.Windows.Forms.ToolStripButton tsbAddInventoryItem;
        private System.Windows.Forms.ToolStripButton tsbRemoveInventoryItem;
        private System.Windows.Forms.ToolStripButton tsbDuplicateInventoryItem;
        private System.Windows.Forms.ToolStripButton tsbClearInventory;
        private System.Windows.Forms.ToolStripButton tsbValidateInventory;

        private System.Windows.Forms.SplitContainer spcInventory;
        private System.Windows.Forms.ListView lvwInventory;
        private System.Windows.Forms.ColumnHeader colInventoryResRef;
        private System.Windows.Forms.ColumnHeader colInventoryName;
        private System.Windows.Forms.ColumnHeader colInventoryQuantity;
        private System.Windows.Forms.ColumnHeader colInventoryDroppable;
        private System.Windows.Forms.ColumnHeader colInventoryStatus;
        private System.Windows.Forms.PropertyGrid prgInventoryItem;

        private System.Windows.Forms.ToolStrip tlsEquipment;
        private System.Windows.Forms.ToolStripButton tsbEquipItem;
        private System.Windows.Forms.ToolStripButton tsbUnequipItem;
        private System.Windows.Forms.ToolStripButton tsbClearEquipment;
        private System.Windows.Forms.ToolStripButton tsbValidateEquipment;

        private System.Windows.Forms.SplitContainer spcEquipment;
        private System.Windows.Forms.ListView lvwEquipment;
        private System.Windows.Forms.ColumnHeader colEquipmentSlot;
        private System.Windows.Forms.ColumnHeader colEquipmentResRef;
        private System.Windows.Forms.ColumnHeader colEquipmentName;
        private System.Windows.Forms.ColumnHeader colEquipmentStatus;
        private System.Windows.Forms.PropertyGrid prgEquipmentItem;

        private System.Windows.Forms.ToolStrip tlsScripts;
        private System.Windows.Forms.ToolStripButton tsbBrowseScript;
        private System.Windows.Forms.ToolStripButton tsbOpenScript;
        private System.Windows.Forms.ToolStripButton tsbClearScript;
        private System.Windows.Forms.ToolStripButton tsbValidateScripts;

        private System.Windows.Forms.DataGridView dgvScripts;
        private System.Windows.Forms.DataGridViewTextBoxColumn colScriptEvent;
        private System.Windows.Forms.DataGridViewTextBoxColumn colScriptField;
        private System.Windows.Forms.DataGridViewTextBoxColumn colScriptResRef;
        private System.Windows.Forms.DataGridViewButtonColumn colScriptBrowse;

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
        private System.Windows.Forms.ToolStripMenuItem mnuInventoryRemove;
        private System.Windows.Forms.ToolStripMenuItem mnuInventoryDuplicate;
        private System.Windows.Forms.ToolStripMenuItem mnuInventoryOpenResource;
        private System.Windows.Forms.ToolStripMenuItem mnuInventoryProperties;

        private System.Windows.Forms.ContextMenuStrip cmsEquipment;
        private System.Windows.Forms.ToolStripMenuItem mnuEquipmentAssign;
        private System.Windows.Forms.ToolStripMenuItem mnuEquipmentRemove;
        private System.Windows.Forms.ToolStripMenuItem mnuEquipmentOpenResource;

        private System.Windows.Forms.StatusStrip stsEditor;
        private System.Windows.Forms.ToolStripStatusLabel stlStatus;
        private System.Windows.Forms.ToolStripStatusLabel stlLevel;
        private System.Windows.Forms.ToolStripStatusLabel stlClasses;
        private System.Windows.Forms.ToolStripStatusLabel stlFeats;
        private System.Windows.Forms.ToolStripStatusLabel stlPowers;
        private System.Windows.Forms.ToolStripStatusLabel stlInventory;
        private System.Windows.Forms.ToolStripStatusLabel stlModified;
        private System.Windows.Forms.ToolStripProgressBar stpProgress;

        private System.Windows.Forms.OpenFileDialog ofdCreature;
        private System.Windows.Forms.SaveFileDialog sfdCreature;
        private System.Windows.Forms.OpenFileDialog ofdItem;
        private System.Windows.Forms.OpenFileDialog ofdDialogue;
        private System.Windows.Forms.OpenFileDialog ofdScript;

        private System.Windows.Forms.ToolTip ttpEditor;
        private System.Windows.Forms.ErrorProvider erpEditor;
    }
}