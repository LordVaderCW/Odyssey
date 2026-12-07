namespace OdysseyDesktop.Forms.EditorMenu
{
    partial class OdysseyAreaEditorForm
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
            System.Windows.Forms.TreeNode treeNode1 = new System.Windows.Forms.TreeNode("Area Configuration (ARE)");
            System.Windows.Forms.TreeNode treeNode2 = new System.Windows.Forms.TreeNode("Rooms");
            System.Windows.Forms.TreeNode treeNode3 = new System.Windows.Forms.TreeNode("Creatures");
            System.Windows.Forms.TreeNode treeNode4 = new System.Windows.Forms.TreeNode("Doors");
            System.Windows.Forms.TreeNode treeNode5 = new System.Windows.Forms.TreeNode("Placeables");
            System.Windows.Forms.TreeNode treeNode6 = new System.Windows.Forms.TreeNode("Triggers");
            System.Windows.Forms.TreeNode treeNode7 = new System.Windows.Forms.TreeNode("Encounters");
            System.Windows.Forms.TreeNode treeNode8 = new System.Windows.Forms.TreeNode("Waypoints");
            System.Windows.Forms.TreeNode treeNode9 = new System.Windows.Forms.TreeNode("Sounds");
            System.Windows.Forms.TreeNode treeNode10 = new System.Windows.Forms.TreeNode("Stores");
            System.Windows.Forms.TreeNode treeNode11 = new System.Windows.Forms.TreeNode("Cameras");
            System.Windows.Forms.TreeNode treeNode12 = new System.Windows.Forms.TreeNode("Pathfinding (PTH)");
            System.Windows.Forms.TreeNode treeNode13 = new System.Windows.Forms.TreeNode("Walkmeshes");
            System.Windows.Forms.TreeNode treeNode14 = new System.Windows.Forms.TreeNode("Area", new System.Windows.Forms.TreeNode[] {
            treeNode1,
            treeNode2,
            treeNode3,
            treeNode4,
            treeNode5,
            treeNode6,
            treeNode7,
            treeNode8,
            treeNode9,
            treeNode10,
            treeNode11,
            treeNode12,
            treeNode13});
            this.ofdArea = new System.Windows.Forms.OpenFileDialog();
            this.ofdResources = new System.Windows.Forms.OpenFileDialog();
            this.ofdLayout = new System.Windows.Forms.OpenFileDialog();
            this.ofdVisibility = new System.Windows.Forms.OpenFileDialog();
            this.ofdWalkmesh = new System.Windows.Forms.OpenFileDialog();
            this.sfdArea = new System.Windows.Forms.SaveFileDialog();
            this.sfdOutput = new System.Windows.Forms.SaveFileDialog();
            this.fbdAreaDirectory = new System.Windows.Forms.FolderBrowserDialog();
            this.cldEnvironment = new System.Windows.Forms.ColorDialog();
            this.bgwAreaLoad = new System.ComponentModel.BackgroundWorker();
            this.bgwAreaValidation = new System.ComponentModel.BackgroundWorker();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.tlsArea = new System.Windows.Forms.ToolStrip();
            this.tsbNew = new System.Windows.Forms.ToolStripButton();
            this.tsbOpen = new System.Windows.Forms.ToolStripButton();
            this.tsbSave = new System.Windows.Forms.ToolStripButton();
            this.tsbSaveAs = new System.Windows.Forms.ToolStripButton();
            this.tlsSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbAddObject = new System.Windows.Forms.ToolStripButton();
            this.tsbRemoveObject = new System.Windows.Forms.ToolStripButton();
            this.tsbDuplicateObject = new System.Windows.Forms.ToolStripButton();
            this.tlsSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbUndo = new System.Windows.Forms.ToolStripButton();
            this.tsbRedo = new System.Windows.Forms.ToolStripButton();
            this.tlsSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbValidate = new System.Windows.Forms.ToolStripButton();
            this.tsbRefresh = new System.Windows.Forms.ToolStripButton();
            this.grpAreaInformation = new System.Windows.Forms.GroupBox();
            this.lblArea = new System.Windows.Forms.Label();
            this.txtArea = new System.Windows.Forms.TextBox();
            this.lblTargetGame = new System.Windows.Forms.Label();
            this.cboTargetGame = new System.Windows.Forms.ComboBox();
            this.lblModule = new System.Windows.Forms.Label();
            this.txtModule = new System.Windows.Forms.TextBox();
            this.spcMain = new System.Windows.Forms.SplitContainer();
            this.spcExplorer = new System.Windows.Forms.SplitContainer();
            this.tvwArea = new System.Windows.Forms.TreeView();
            this.cmsExplorer = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuExplorerOpen = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuExplorerAdd = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuExplorerRemove = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuExplorerSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuExplorerLocate = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuExplorerRefresh = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuExplorerProperties = new System.Windows.Forms.ToolStripMenuItem();
            this.tlsExplorer = new System.Windows.Forms.ToolStrip();
            this.tsbExpandAll = new System.Windows.Forms.ToolStripButton();
            this.tsbCollapseAll = new System.Windows.Forms.ToolStripButton();
            this.tsbRefreshExplorer = new System.Windows.Forms.ToolStripButton();
            this.pnlExplorerFilter = new System.Windows.Forms.Panel();
            this.txtExplorerFilter = new System.Windows.Forms.TextBox();
            this.btnClearExplorerFilter = new System.Windows.Forms.Button();
            this.lblAreaExplorer = new System.Windows.Forms.Label();
            this.spcWorkspace = new System.Windows.Forms.SplitContainer();
            this.tabArea = new System.Windows.Forms.TabControl();
            this.tpgViewport = new System.Windows.Forms.TabPage();
            this.pnlViewport = new System.Windows.Forms.Panel();
            this.cmsViewport = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuViewportSelect = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuViewportMove = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuViewportRotate = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuViewportSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuViewportFrameSelected = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuViewportFrameAll = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuViewportResetCamera = new System.Windows.Forms.ToolStripMenuItem();
            this.lblViewportPlaceholder = new System.Windows.Forms.Label();
            this.stsViewport = new System.Windows.Forms.StatusStrip();
            this.stlViewportMode = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlViewportCoordinates = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlViewportSelection = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlViewportRenderer = new System.Windows.Forms.ToolStripStatusLabel();
            this.tlsViewport = new System.Windows.Forms.ToolStrip();
            this.cboViewportMode = new System.Windows.Forms.ToolStripComboBox();
            this.tlsViewportSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbSelect = new System.Windows.Forms.ToolStripButton();
            this.tsbMove = new System.Windows.Forms.ToolStripButton();
            this.tsbRotate = new System.Windows.Forms.ToolStripButton();
            this.tlsViewportSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbShowGrid = new System.Windows.Forms.ToolStripButton();
            this.tsbShowWalkmesh = new System.Windows.Forms.ToolStripButton();
            this.tsbShowObjects = new System.Windows.Forms.ToolStripButton();
            this.tsbShowRooms = new System.Windows.Forms.ToolStripButton();
            this.tsbShowPathfinding = new System.Windows.Forms.ToolStripButton();
            this.tlsViewportSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbFrameSelected = new System.Windows.Forms.ToolStripButton();
            this.tsbFrameAll = new System.Windows.Forms.ToolStripButton();
            this.tsbResetCamera = new System.Windows.Forms.ToolStripButton();
            this.tpgGeneral = new System.Windows.Forms.TabPage();
            this.grpIdentity = new System.Windows.Forms.GroupBox();
            this.lblAreaName = new System.Windows.Forms.Label();
            this.txtAreaName = new System.Windows.Forms.TextBox();
            this.lblAreaTag = new System.Windows.Forms.Label();
            this.txtAreaTag = new System.Windows.Forms.TextBox();
            this.lblAreaResRef = new System.Windows.Forms.Label();
            this.txtAreaResRef = new System.Windows.Forms.TextBox();
            this.lblNameStrRef = new System.Windows.Forms.Label();
            this.nudNameStrRef = new System.Windows.Forms.NumericUpDown();
            this.btnResolveName = new System.Windows.Forms.Button();
            this.grpAreaSettings = new System.Windows.Forms.GroupBox();
            this.chkUnescapable = new System.Windows.Forms.CheckBox();
            this.chkDisableTransit = new System.Windows.Forms.CheckBox();
            this.chkDisableMap = new System.Windows.Forms.CheckBox();
            this.lblCameraStyle = new System.Windows.Forms.Label();
            this.nudCameraStyle = new System.Windows.Forms.NumericUpDown();
            this.lblStealthXP = new System.Windows.Forms.Label();
            this.nudStealthXP = new System.Windows.Forms.NumericUpDown();
            this.grpAreaResources = new System.Windows.Forms.GroupBox();
            this.lblAreaARE = new System.Windows.Forms.Label();
            this.txtAreaARE = new System.Windows.Forms.TextBox();
            this.lblAreaGIT = new System.Windows.Forms.Label();
            this.txtAreaGIT = new System.Windows.Forms.TextBox();
            this.lblAreaLYT = new System.Windows.Forms.Label();
            this.txtAreaLYT = new System.Windows.Forms.TextBox();
            this.lblAreaVIS = new System.Windows.Forms.Label();
            this.txtAreaVIS = new System.Windows.Forms.TextBox();
            this.lblAreaPTH = new System.Windows.Forms.Label();
            this.txtAreaPTH = new System.Windows.Forms.TextBox();
            this.tpgEnvironment = new System.Windows.Forms.TabPage();
            this.grpEnvironment = new System.Windows.Forms.GroupBox();
            this.prgEnvironment = new System.Windows.Forms.PropertyGrid();
            this.grpLighting = new System.Windows.Forms.GroupBox();
            this.lblAmbientColour = new System.Windows.Forms.Label();
            this.pnlAmbientColour = new System.Windows.Forms.Panel();
            this.btnAmbientColour = new System.Windows.Forms.Button();
            this.lblDiffuseColour = new System.Windows.Forms.Label();
            this.pnlDiffuseColour = new System.Windows.Forms.Panel();
            this.btnDiffuseColour = new System.Windows.Forms.Button();
            this.lblFogColour = new System.Windows.Forms.Label();
            this.pnlFogColour = new System.Windows.Forms.Panel();
            this.btnFogColour = new System.Windows.Forms.Button();
            this.chkEnableFog = new System.Windows.Forms.CheckBox();
            this.chkEnableShadows = new System.Windows.Forms.CheckBox();
            this.grpAudio = new System.Windows.Forms.GroupBox();
            this.lblAmbientSound = new System.Windows.Forms.Label();
            this.cboAmbientSound = new System.Windows.Forms.ComboBox();
            this.lblMusicDay = new System.Windows.Forms.Label();
            this.cboMusicDay = new System.Windows.Forms.ComboBox();
            this.lblMusicNight = new System.Windows.Forms.Label();
            this.cboMusicNight = new System.Windows.Forms.ComboBox();
            this.lblMusicBattle = new System.Windows.Forms.Label();
            this.cboMusicBattle = new System.Windows.Forms.ComboBox();
            this.btnPreviewAudio = new System.Windows.Forms.Button();
            this.btnStopAudio = new System.Windows.Forms.Button();
            this.tpgObjects = new System.Windows.Forms.TabPage();
            this.lvwObjects = new System.Windows.Forms.ListView();
            this.colObjectName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colObjectType = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colObjectTag = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colObjectResRef = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colObjectX = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colObjectY = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colObjectZ = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colObjectStatus = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cmsObjects = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuObjectEdit = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuObjectDuplicate = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuObjectRemove = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuObjectSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuObjectLocate = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuObjectOpenTemplate = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuObjectCopyResRef = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuObjectProperties = new System.Windows.Forms.ToolStripMenuItem();
            this.tlsObjects = new System.Windows.Forms.ToolStrip();
            this.tsbCreateInstance = new System.Windows.Forms.ToolStripButton();
            this.tsbImportInstance = new System.Windows.Forms.ToolStripButton();
            this.tsbEditInstance = new System.Windows.Forms.ToolStripButton();
            this.tsbDeleteInstance = new System.Windows.Forms.ToolStripButton();
            this.tsbDuplicateInstance = new System.Windows.Forms.ToolStripButton();
            this.tsbLocateInstance = new System.Windows.Forms.ToolStripButton();
            this.pnlObjectFilter = new System.Windows.Forms.Panel();
            this.lblObjectFilter = new System.Windows.Forms.Label();
            this.txtObjectFilter = new System.Windows.Forms.TextBox();
            this.cboObjectType = new System.Windows.Forms.ComboBox();
            this.btnClearObjectFilter = new System.Windows.Forms.Button();
            this.tpgRooms = new System.Windows.Forms.TabPage();
            this.spcRooms = new System.Windows.Forms.SplitContainer();
            this.lvwRooms = new System.Windows.Forms.ListView();
            this.colRoomName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colRoomX = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colRoomY = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colRoomZ = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colRoomModel = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colRoomWalkmesh = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colRoomStatus = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.clbVisibleRooms = new System.Windows.Forms.CheckedListBox();
            this.pnlVisibilityActions = new System.Windows.Forms.Panel();
            this.btnCheckVisibleRooms = new System.Windows.Forms.Button();
            this.btnClearVisibleRooms = new System.Windows.Forms.Button();
            this.lblRoomVisibility = new System.Windows.Forms.Label();
            this.tlsRooms = new System.Windows.Forms.ToolStrip();
            this.tsbAddRoom = new System.Windows.Forms.ToolStripButton();
            this.tsbRemoveRoom = new System.Windows.Forms.ToolStripButton();
            this.tsbEditRoom = new System.Windows.Forms.ToolStripButton();
            this.tsbLocateRoom = new System.Windows.Forms.ToolStripButton();
            this.tsbImportLayout = new System.Windows.Forms.ToolStripButton();
            this.tsbImportVisibility = new System.Windows.Forms.ToolStripButton();
            this.tsbValidateRooms = new System.Windows.Forms.ToolStripButton();
            this.tpgEvents = new System.Windows.Forms.TabPage();
            this.dgvEvents = new System.Windows.Forms.DataGridView();
            this.colEventName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEventField = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEventScript = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEventStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.rtbEventDescription = new System.Windows.Forms.RichTextBox();
            this.tlsEvents = new System.Windows.Forms.ToolStrip();
            this.tsbAssignScript = new System.Windows.Forms.ToolStripButton();
            this.tsbCreateScript = new System.Windows.Forms.ToolStripButton();
            this.tsbEditScript = new System.Windows.Forms.ToolStripButton();
            this.tsbClearScript = new System.Windows.Forms.ToolStripButton();
            this.tsbValidateScripts = new System.Windows.Forms.ToolStripButton();
            this.tpgNavigation = new System.Windows.Forms.TabPage();
            this.tabNavigation = new System.Windows.Forms.TabControl();
            this.tpgPathfinding = new System.Windows.Forms.TabPage();
            this.lvwPathPoints = new System.Windows.Forms.ListView();
            this.colPathPointID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colPathPointX = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colPathPointY = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colPathConnections = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colPathStatus = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tlsPathfinding = new System.Windows.Forms.ToolStrip();
            this.tsbAddPathPoint = new System.Windows.Forms.ToolStripButton();
            this.tsbRemovePathPoint = new System.Windows.Forms.ToolStripButton();
            this.tsbConnectPathPoints = new System.Windows.Forms.ToolStripButton();
            this.tsbDisconnectPathPoints = new System.Windows.Forms.ToolStripButton();
            this.tsbValidatePaths = new System.Windows.Forms.ToolStripButton();
            this.tpgWalkmeshes = new System.Windows.Forms.TabPage();
            this.lvwWalkmeshes = new System.Windows.Forms.ListView();
            this.colWalkmeshName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colWalkmeshType = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colWalkmeshVertices = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colWalkmeshFaces = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colWalkmeshStatus = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tlsWalkmeshes = new System.Windows.Forms.ToolStrip();
            this.tsbOpenWalkmesh = new System.Windows.Forms.ToolStripButton();
            this.tsbImportWalkmesh = new System.Windows.Forms.ToolStripButton();
            this.tsbLocateWalkmesh = new System.Windows.Forms.ToolStripButton();
            this.tsbValidateWalkmeshes = new System.Windows.Forms.ToolStripButton();
            this.tabProperties = new System.Windows.Forms.TabControl();
            this.tpgSelection = new System.Windows.Forms.TabPage();
            this.prgSelection = new System.Windows.Forms.PropertyGrid();
            this.tpgTransform = new System.Windows.Forms.TabPage();
            this.grpPosition = new System.Windows.Forms.GroupBox();
            this.lblPositionX = new System.Windows.Forms.Label();
            this.nudPositionX = new System.Windows.Forms.NumericUpDown();
            this.lblPositionY = new System.Windows.Forms.Label();
            this.nudPositionY = new System.Windows.Forms.NumericUpDown();
            this.lblPositionZ = new System.Windows.Forms.Label();
            this.nudPositionZ = new System.Windows.Forms.NumericUpDown();
            this.grpOrientation = new System.Windows.Forms.GroupBox();
            this.lblBearing = new System.Windows.Forms.Label();
            this.nudBearing = new System.Windows.Forms.NumericUpDown();
            this.grpSnapping = new System.Windows.Forms.GroupBox();
            this.chkSnapToGrid = new System.Windows.Forms.CheckBox();
            this.chkSnapToWalkmesh = new System.Windows.Forms.CheckBox();
            this.chkSnapRotation = new System.Windows.Forms.CheckBox();
            this.lblGridSize = new System.Windows.Forms.Label();
            this.nudGridSize = new System.Windows.Forms.NumericUpDown();
            this.lblRotationStep = new System.Windows.Forms.Label();
            this.nudRotationStep = new System.Windows.Forms.NumericUpDown();
            this.btnApplyTransform = new System.Windows.Forms.Button();
            this.btnResetTransform = new System.Windows.Forms.Button();
            this.tpgResource = new System.Windows.Forms.TabPage();
            this.prgResource = new System.Windows.Forms.PropertyGrid();
            this.lblProperties = new System.Windows.Forms.Label();
            this.tabDiagnostics = new System.Windows.Forms.TabControl();
            this.tpgOutput = new System.Windows.Forms.TabPage();
            this.rtbOutput = new System.Windows.Forms.RichTextBox();
            this.tlsOutput = new System.Windows.Forms.ToolStrip();
            this.tsbClearOutput = new System.Windows.Forms.ToolStripButton();
            this.tsbSaveOutput = new System.Windows.Forms.ToolStripButton();
            this.tpgValidation = new System.Windows.Forms.TabPage();
            this.lvwValidation = new System.Windows.Forms.ListView();
            this.colValidationSeverity = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colValidationCode = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colValidationResource = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colValidationDescription = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tlsValidation = new System.Windows.Forms.ToolStrip();
            this.tsbShowErrors = new System.Windows.Forms.ToolStripButton();
            this.tsbShowWarnings = new System.Windows.Forms.ToolStripButton();
            this.tsbShowMessages = new System.Windows.Forms.ToolStripButton();
            this.tsbClearValidation = new System.Windows.Forms.ToolStripButton();
            this.tpgDependencies = new System.Windows.Forms.TabPage();
            this.lvwDependencies = new System.Windows.Forms.ListView();
            this.colDependencyName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colDependencyType = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colDependencySource = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colDependencyStatus = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.stsArea = new System.Windows.Forms.StatusStrip();
            this.stlStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlRoomCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlObjectCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlSelectedCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlErrors = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlWarnings = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlModified = new System.Windows.Forms.ToolStripStatusLabel();
            this.stpAreaProgress = new System.Windows.Forms.ToolStripProgressBar();
            this.ttpArea = new System.Windows.Forms.ToolTip(this.components);
            this.erpArea = new System.Windows.Forms.ErrorProvider(this.components);
            this.pnlHeader.SuspendLayout();
            this.tlsArea.SuspendLayout();
            this.grpAreaInformation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcMain)).BeginInit();
            this.spcMain.Panel1.SuspendLayout();
            this.spcMain.Panel2.SuspendLayout();
            this.spcMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcExplorer)).BeginInit();
            this.spcExplorer.Panel1.SuspendLayout();
            this.spcExplorer.Panel2.SuspendLayout();
            this.spcExplorer.SuspendLayout();
            this.cmsExplorer.SuspendLayout();
            this.tlsExplorer.SuspendLayout();
            this.pnlExplorerFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcWorkspace)).BeginInit();
            this.spcWorkspace.Panel1.SuspendLayout();
            this.spcWorkspace.Panel2.SuspendLayout();
            this.spcWorkspace.SuspendLayout();
            this.tabArea.SuspendLayout();
            this.tpgViewport.SuspendLayout();
            this.pnlViewport.SuspendLayout();
            this.cmsViewport.SuspendLayout();
            this.stsViewport.SuspendLayout();
            this.tlsViewport.SuspendLayout();
            this.tpgGeneral.SuspendLayout();
            this.grpIdentity.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudNameStrRef)).BeginInit();
            this.grpAreaSettings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCameraStyle)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStealthXP)).BeginInit();
            this.grpAreaResources.SuspendLayout();
            this.tpgEnvironment.SuspendLayout();
            this.grpEnvironment.SuspendLayout();
            this.grpLighting.SuspendLayout();
            this.grpAudio.SuspendLayout();
            this.tpgObjects.SuspendLayout();
            this.cmsObjects.SuspendLayout();
            this.tlsObjects.SuspendLayout();
            this.pnlObjectFilter.SuspendLayout();
            this.tpgRooms.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcRooms)).BeginInit();
            this.spcRooms.Panel1.SuspendLayout();
            this.spcRooms.Panel2.SuspendLayout();
            this.spcRooms.SuspendLayout();
            this.pnlVisibilityActions.SuspendLayout();
            this.tlsRooms.SuspendLayout();
            this.tpgEvents.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEvents)).BeginInit();
            this.tlsEvents.SuspendLayout();
            this.tpgNavigation.SuspendLayout();
            this.tabNavigation.SuspendLayout();
            this.tpgPathfinding.SuspendLayout();
            this.tlsPathfinding.SuspendLayout();
            this.tpgWalkmeshes.SuspendLayout();
            this.tlsWalkmeshes.SuspendLayout();
            this.tabProperties.SuspendLayout();
            this.tpgSelection.SuspendLayout();
            this.tpgTransform.SuspendLayout();
            this.grpPosition.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPositionX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPositionY)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPositionZ)).BeginInit();
            this.grpOrientation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudBearing)).BeginInit();
            this.grpSnapping.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudGridSize)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRotationStep)).BeginInit();
            this.tpgResource.SuspendLayout();
            this.tabDiagnostics.SuspendLayout();
            this.tpgOutput.SuspendLayout();
            this.tlsOutput.SuspendLayout();
            this.tpgValidation.SuspendLayout();
            this.tlsValidation.SuspendLayout();
            this.tpgDependencies.SuspendLayout();
            this.stsArea.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.erpArea)).BeginInit();
            this.SuspendLayout();
            // 
            // ofdArea
            // 
            this.ofdArea.Filter = "Area Resources (*.are;*.git)|*.are;*.git|Area Definitions (*.are)|*.are|Area Inst" +
    "ances (*.git)|*.git|All Files (*.*)|*.*";
            this.ofdArea.RestoreDirectory = true;
            this.ofdArea.Title = "Open Game Area";
            // 
            // ofdResources
            // 
            this.ofdResources.Filter = "Object Templates|*.utc;*.utd;*.utp;*.utt;*.ute;*.utw;*.uts;*.utm|Game Resources|*" +
    ".are;*.git;*.lyt;*.vis;*.pth;*.wok;*.mdl;*.mdx|All Files (*.*)|*.*";
            this.ofdResources.Multiselect = true;
            this.ofdResources.RestoreDirectory = true;
            this.ofdResources.Title = "Import Area Resources";
            // 
            // ofdLayout
            // 
            this.ofdLayout.Filter = "Area Layout Files (*.lyt)|*.lyt|All Files (*.*)|*.*";
            this.ofdLayout.RestoreDirectory = true;
            this.ofdLayout.Title = "Import Area Layout";
            // 
            // ofdVisibility
            // 
            this.ofdVisibility.Filter = "Visibility Files (*.vis)|*.vis|All Files (*.*)|*.*";
            this.ofdVisibility.RestoreDirectory = true;
            this.ofdVisibility.Title = "Import Room Visibility";
            // 
            // ofdWalkmesh
            // 
            this.ofdWalkmesh.Filter = "Walkmesh Resources (*.wok;*.dwk;*.pwk)|*.wok;*.dwk;*.pwk|Area Walkmeshes (*.wok)|" +
    "*.wok|Door Walkmeshes (*.dwk)|*.dwk|Placeable Walkmeshes (*.pwk)|*.pwk|All Files" +
    " (*.*)|*.*";
            this.ofdWalkmesh.Multiselect = true;
            this.ofdWalkmesh.RestoreDirectory = true;
            this.ofdWalkmesh.Title = "Import Walkmesh Resources";
            // 
            // sfdArea
            // 
            this.sfdArea.DefaultExt = "are";
            this.sfdArea.Filter = "Area Definition (*.are)|*.are|All Files (*.*)|*.*";
            this.sfdArea.RestoreDirectory = true;
            this.sfdArea.Title = "Save Area Definition";
            // 
            // sfdOutput
            // 
            this.sfdOutput.DefaultExt = "log";
            this.sfdOutput.FileName = "OdysseyAreaEditor";
            this.sfdOutput.Filter = "Log Files (*.log)|*.log|Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            this.sfdOutput.RestoreDirectory = true;
            this.sfdOutput.Title = "Save Area Editor Output";
            // 
            // fbdAreaDirectory
            // 
            this.fbdAreaDirectory.Description = "Select the area resource directory.";
            // 
            // cldEnvironment
            // 
            this.cldEnvironment.AnyColor = true;
            this.cldEnvironment.FullOpen = true;
            this.cldEnvironment.SolidColorOnly = true;
            // 
            // bgwAreaLoad
            // 
            this.bgwAreaLoad.WorkerReportsProgress = true;
            this.bgwAreaLoad.WorkerSupportsCancellation = true;
            // 
            // bgwAreaValidation
            // 
            this.bgwAreaValidation.WorkerReportsProgress = true;
            this.bgwAreaValidation.WorkerSupportsCancellation = true;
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
            this.pnlHeader.Size = new System.Drawing.Size(1233, 65);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(52)))), ((int)(((byte)(75)))));
            this.lblTitle.Location = new System.Drawing.Point(12, 6);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(130, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Area Editor";
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblDescription.Location = new System.Drawing.Point(15, 40);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(344, 13);
            this.lblDescription.TabIndex = 1;
            this.lblDescription.Text = "Construct, configure and populate Odyssey Engine game environments.";
            // 
            // tlsArea
            // 
            this.tlsArea.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tlsArea.AutoSize = false;
            this.tlsArea.Dock = System.Windows.Forms.DockStyle.None;
            this.tlsArea.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsArea.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbNew,
            this.tsbOpen,
            this.tsbSave,
            this.tsbSaveAs,
            this.tlsSeparator1,
            this.tsbAddObject,
            this.tsbRemoveObject,
            this.tsbDuplicateObject,
            this.tlsSeparator2,
            this.tsbUndo,
            this.tsbRedo,
            this.tlsSeparator3,
            this.tsbValidate,
            this.tsbRefresh});
            this.tlsArea.Location = new System.Drawing.Point(0, 65);
            this.tlsArea.Name = "tlsArea";
            this.tlsArea.Size = new System.Drawing.Size(1233, 28);
            this.tlsArea.TabIndex = 1;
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
            this.tsbSave.Enabled = false;
            this.tsbSave.Name = "tsbSave";
            this.tsbSave.Size = new System.Drawing.Size(35, 25);
            this.tsbSave.Text = "Save";
            // 
            // tsbSaveAs
            // 
            this.tsbSaveAs.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbSaveAs.Enabled = false;
            this.tsbSaveAs.Name = "tsbSaveAs";
            this.tsbSaveAs.Size = new System.Drawing.Size(51, 25);
            this.tsbSaveAs.Text = "Save As";
            // 
            // tlsSeparator1
            // 
            this.tlsSeparator1.Name = "tlsSeparator1";
            this.tlsSeparator1.Size = new System.Drawing.Size(6, 28);
            // 
            // tsbAddObject
            // 
            this.tsbAddObject.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbAddObject.Name = "tsbAddObject";
            this.tsbAddObject.Size = new System.Drawing.Size(71, 25);
            this.tsbAddObject.Text = "Add Object";
            // 
            // tsbRemoveObject
            // 
            this.tsbRemoveObject.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRemoveObject.Name = "tsbRemoveObject";
            this.tsbRemoveObject.Size = new System.Drawing.Size(54, 25);
            this.tsbRemoveObject.Text = "Remove";
            // 
            // tsbDuplicateObject
            // 
            this.tsbDuplicateObject.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbDuplicateObject.Name = "tsbDuplicateObject";
            this.tsbDuplicateObject.Size = new System.Drawing.Size(61, 25);
            this.tsbDuplicateObject.Text = "Duplicate";
            // 
            // tlsSeparator2
            // 
            this.tlsSeparator2.Name = "tlsSeparator2";
            this.tlsSeparator2.Size = new System.Drawing.Size(6, 28);
            // 
            // tsbUndo
            // 
            this.tsbUndo.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbUndo.Enabled = false;
            this.tsbUndo.Name = "tsbUndo";
            this.tsbUndo.Size = new System.Drawing.Size(40, 25);
            this.tsbUndo.Text = "Undo";
            // 
            // tsbRedo
            // 
            this.tsbRedo.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRedo.Enabled = false;
            this.tsbRedo.Name = "tsbRedo";
            this.tsbRedo.Size = new System.Drawing.Size(38, 25);
            this.tsbRedo.Text = "Redo";
            // 
            // tlsSeparator3
            // 
            this.tlsSeparator3.Name = "tlsSeparator3";
            this.tlsSeparator3.Size = new System.Drawing.Size(6, 28);
            // 
            // tsbValidate
            // 
            this.tsbValidate.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbValidate.Name = "tsbValidate";
            this.tsbValidate.Size = new System.Drawing.Size(52, 25);
            this.tsbValidate.Text = "Validate";
            // 
            // tsbRefresh
            // 
            this.tsbRefresh.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRefresh.Name = "tsbRefresh";
            this.tsbRefresh.Size = new System.Drawing.Size(50, 25);
            this.tsbRefresh.Text = "Refresh";
            // 
            // grpAreaInformation
            // 
            this.grpAreaInformation.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpAreaInformation.Controls.Add(this.lblArea);
            this.grpAreaInformation.Controls.Add(this.txtArea);
            this.grpAreaInformation.Controls.Add(this.lblTargetGame);
            this.grpAreaInformation.Controls.Add(this.cboTargetGame);
            this.grpAreaInformation.Controls.Add(this.lblModule);
            this.grpAreaInformation.Controls.Add(this.txtModule);
            this.grpAreaInformation.Location = new System.Drawing.Point(12, 103);
            this.grpAreaInformation.Name = "grpAreaInformation";
            this.grpAreaInformation.Size = new System.Drawing.Size(1209, 60);
            this.grpAreaInformation.TabIndex = 2;
            this.grpAreaInformation.TabStop = false;
            this.grpAreaInformation.Text = "Area Information";
            // 
            // lblArea
            // 
            this.lblArea.AutoSize = true;
            this.lblArea.Location = new System.Drawing.Point(12, 27);
            this.lblArea.Name = "lblArea";
            this.lblArea.Size = new System.Drawing.Size(32, 13);
            this.lblArea.TabIndex = 0;
            this.lblArea.Text = "Area:";
            // 
            // txtArea
            // 
            this.txtArea.Location = new System.Drawing.Point(58, 23);
            this.txtArea.Name = "txtArea";
            this.txtArea.ReadOnly = true;
            this.txtArea.Size = new System.Drawing.Size(270, 20);
            this.txtArea.TabIndex = 0;
            this.txtArea.Text = "No area loaded";
            // 
            // lblTargetGame
            // 
            this.lblTargetGame.AutoSize = true;
            this.lblTargetGame.Location = new System.Drawing.Point(344, 27);
            this.lblTargetGame.Name = "lblTargetGame";
            this.lblTargetGame.Size = new System.Drawing.Size(72, 13);
            this.lblTargetGame.TabIndex = 1;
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
            this.cboTargetGame.Location = new System.Drawing.Point(426, 23);
            this.cboTargetGame.Name = "cboTargetGame";
            this.cboTargetGame.Size = new System.Drawing.Size(260, 21);
            this.cboTargetGame.TabIndex = 1;
            // 
            // lblModule
            // 
            this.lblModule.AutoSize = true;
            this.lblModule.Location = new System.Drawing.Point(702, 27);
            this.lblModule.Name = "lblModule";
            this.lblModule.Size = new System.Drawing.Size(45, 13);
            this.lblModule.TabIndex = 2;
            this.lblModule.Text = "Module:";
            // 
            // txtModule
            // 
            this.txtModule.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtModule.Location = new System.Drawing.Point(758, 23);
            this.txtModule.Name = "txtModule";
            this.txtModule.ReadOnly = true;
            this.txtModule.Size = new System.Drawing.Size(439, 20);
            this.txtModule.TabIndex = 2;
            this.txtModule.Text = "No associated module";
            // 
            // spcMain
            // 
            this.spcMain.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.spcMain.Location = new System.Drawing.Point(12, 173);
            this.spcMain.Name = "spcMain";
            this.spcMain.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // spcMain.Panel1
            // 
            this.spcMain.Panel1.Controls.Add(this.spcExplorer);
            this.spcMain.Panel1MinSize = 240;
            // 
            // spcMain.Panel2
            // 
            this.spcMain.Panel2.Controls.Add(this.tabDiagnostics);
            this.spcMain.Panel2MinSize = 90;
            this.spcMain.Size = new System.Drawing.Size(1209, 515);
            this.spcMain.SplitterDistance = 390;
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
            this.spcExplorer.Panel1.Controls.Add(this.tvwArea);
            this.spcExplorer.Panel1.Controls.Add(this.tlsExplorer);
            this.spcExplorer.Panel1.Controls.Add(this.pnlExplorerFilter);
            this.spcExplorer.Panel1.Controls.Add(this.lblAreaExplorer);
            this.spcExplorer.Panel1MinSize = 170;
            // 
            // spcExplorer.Panel2
            // 
            this.spcExplorer.Panel2.Controls.Add(this.spcWorkspace);
            this.spcExplorer.Panel2MinSize = 700;
            this.spcExplorer.Size = new System.Drawing.Size(1209, 390);
            this.spcExplorer.SplitterDistance = 221;
            this.spcExplorer.SplitterWidth = 6;
            this.spcExplorer.TabIndex = 0;
            // 
            // tvwArea
            // 
            this.tvwArea.ContextMenuStrip = this.cmsExplorer;
            this.tvwArea.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tvwArea.HideSelection = false;
            this.tvwArea.Location = new System.Drawing.Point(0, 81);
            this.tvwArea.Name = "tvwArea";
            treeNode1.Name = "trnConfiguration";
            treeNode1.Text = "Area Configuration (ARE)";
            treeNode2.Name = "trnRooms";
            treeNode2.Text = "Rooms";
            treeNode3.Name = "trnCreatures";
            treeNode3.Text = "Creatures";
            treeNode4.Name = "trnDoors";
            treeNode4.Text = "Doors";
            treeNode5.Name = "trnPlaceables";
            treeNode5.Text = "Placeables";
            treeNode6.Name = "trnTriggers";
            treeNode6.Text = "Triggers";
            treeNode7.Name = "trnEncounters";
            treeNode7.Text = "Encounters";
            treeNode8.Name = "trnWaypoints";
            treeNode8.Text = "Waypoints";
            treeNode9.Name = "trnSounds";
            treeNode9.Text = "Sounds";
            treeNode10.Name = "trnStores";
            treeNode10.Text = "Stores";
            treeNode11.Name = "trnCameras";
            treeNode11.Text = "Cameras";
            treeNode12.Name = "trnPathfinding";
            treeNode12.Text = "Pathfinding (PTH)";
            treeNode13.Name = "trnWalkmeshes";
            treeNode13.Text = "Walkmeshes";
            treeNode14.Name = "trnArea";
            treeNode14.Text = "Area";
            this.tvwArea.Nodes.AddRange(new System.Windows.Forms.TreeNode[] {
            treeNode14});
            this.tvwArea.ShowNodeToolTips = true;
            this.tvwArea.Size = new System.Drawing.Size(221, 309);
            this.tvwArea.TabIndex = 2;
            // 
            // cmsExplorer
            // 
            this.cmsExplorer.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuExplorerOpen,
            this.mnuExplorerAdd,
            this.mnuExplorerRemove,
            this.mnuExplorerSeparator1,
            this.mnuExplorerLocate,
            this.mnuExplorerRefresh,
            this.mnuExplorerProperties});
            this.cmsExplorer.Name = "cmsExplorer";
            this.cmsExplorer.Size = new System.Drawing.Size(173, 142);
            // 
            // mnuExplorerOpen
            // 
            this.mnuExplorerOpen.Name = "mnuExplorerOpen";
            this.mnuExplorerOpen.Size = new System.Drawing.Size(172, 22);
            this.mnuExplorerOpen.Text = "Open";
            // 
            // mnuExplorerAdd
            // 
            this.mnuExplorerAdd.Name = "mnuExplorerAdd";
            this.mnuExplorerAdd.Size = new System.Drawing.Size(172, 22);
            this.mnuExplorerAdd.Text = "Add Object";
            // 
            // mnuExplorerRemove
            // 
            this.mnuExplorerRemove.Name = "mnuExplorerRemove";
            this.mnuExplorerRemove.Size = new System.Drawing.Size(172, 22);
            this.mnuExplorerRemove.Text = "Remove";
            // 
            // mnuExplorerSeparator1
            // 
            this.mnuExplorerSeparator1.Name = "mnuExplorerSeparator1";
            this.mnuExplorerSeparator1.Size = new System.Drawing.Size(169, 6);
            // 
            // mnuExplorerLocate
            // 
            this.mnuExplorerLocate.Name = "mnuExplorerLocate";
            this.mnuExplorerLocate.Size = new System.Drawing.Size(172, 22);
            this.mnuExplorerLocate.Text = "Locate in Viewport";
            // 
            // mnuExplorerRefresh
            // 
            this.mnuExplorerRefresh.Name = "mnuExplorerRefresh";
            this.mnuExplorerRefresh.Size = new System.Drawing.Size(172, 22);
            this.mnuExplorerRefresh.Text = "Refresh";
            // 
            // mnuExplorerProperties
            // 
            this.mnuExplorerProperties.Name = "mnuExplorerProperties";
            this.mnuExplorerProperties.Size = new System.Drawing.Size(172, 22);
            this.mnuExplorerProperties.Text = "Properties";
            // 
            // tlsExplorer
            // 
            this.tlsExplorer.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsExplorer.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbExpandAll,
            this.tsbCollapseAll,
            this.tsbRefreshExplorer});
            this.tlsExplorer.Location = new System.Drawing.Point(0, 56);
            this.tlsExplorer.Name = "tlsExplorer";
            this.tlsExplorer.Size = new System.Drawing.Size(221, 25);
            this.tlsExplorer.TabIndex = 1;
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
            // tsbRefreshExplorer
            // 
            this.tsbRefreshExplorer.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRefreshExplorer.Name = "tsbRefreshExplorer";
            this.tsbRefreshExplorer.Size = new System.Drawing.Size(50, 22);
            this.tsbRefreshExplorer.Text = "Refresh";
            // 
            // pnlExplorerFilter
            // 
            this.pnlExplorerFilter.Controls.Add(this.txtExplorerFilter);
            this.pnlExplorerFilter.Controls.Add(this.btnClearExplorerFilter);
            this.pnlExplorerFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlExplorerFilter.Location = new System.Drawing.Point(0, 24);
            this.pnlExplorerFilter.Name = "pnlExplorerFilter";
            this.pnlExplorerFilter.Size = new System.Drawing.Size(221, 32);
            this.pnlExplorerFilter.TabIndex = 0;
            // 
            // txtExplorerFilter
            // 
            this.txtExplorerFilter.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtExplorerFilter.Location = new System.Drawing.Point(5, 6);
            this.txtExplorerFilter.Name = "txtExplorerFilter";
            this.txtExplorerFilter.Size = new System.Drawing.Size(181, 20);
            this.txtExplorerFilter.TabIndex = 0;
            this.ttpArea.SetToolTip(this.txtExplorerFilter, "Filter the area resource hierarchy.");
            // 
            // btnClearExplorerFilter
            // 
            this.btnClearExplorerFilter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClearExplorerFilter.Location = new System.Drawing.Point(191, 4);
            this.btnClearExplorerFilter.Name = "btnClearExplorerFilter";
            this.btnClearExplorerFilter.Size = new System.Drawing.Size(25, 24);
            this.btnClearExplorerFilter.TabIndex = 1;
            this.btnClearExplorerFilter.Text = "X";
            this.btnClearExplorerFilter.UseVisualStyleBackColor = true;
            // 
            // lblAreaExplorer
            // 
            this.lblAreaExplorer.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblAreaExplorer.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblAreaExplorer.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblAreaExplorer.Location = new System.Drawing.Point(0, 0);
            this.lblAreaExplorer.Name = "lblAreaExplorer";
            this.lblAreaExplorer.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lblAreaExplorer.Size = new System.Drawing.Size(221, 24);
            this.lblAreaExplorer.TabIndex = 3;
            this.lblAreaExplorer.Text = "Area Explorer";
            this.lblAreaExplorer.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // spcWorkspace
            // 
            this.spcWorkspace.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spcWorkspace.Location = new System.Drawing.Point(0, 0);
            this.spcWorkspace.Name = "spcWorkspace";
            // 
            // spcWorkspace.Panel1
            // 
            this.spcWorkspace.Panel1.Controls.Add(this.tabArea);
            this.spcWorkspace.Panel1MinSize = 450;
            // 
            // spcWorkspace.Panel2
            // 
            this.spcWorkspace.Panel2.Controls.Add(this.tabProperties);
            this.spcWorkspace.Panel2.Controls.Add(this.lblProperties);
            this.spcWorkspace.Panel2MinSize = 244;
            this.spcWorkspace.Size = new System.Drawing.Size(982, 390);
            this.spcWorkspace.SplitterDistance = 693;
            this.spcWorkspace.SplitterWidth = 6;
            this.spcWorkspace.TabIndex = 0;
            // 
            // tabArea
            // 
            this.tabArea.Controls.Add(this.tpgViewport);
            this.tabArea.Controls.Add(this.tpgGeneral);
            this.tabArea.Controls.Add(this.tpgEnvironment);
            this.tabArea.Controls.Add(this.tpgObjects);
            this.tabArea.Controls.Add(this.tpgRooms);
            this.tabArea.Controls.Add(this.tpgEvents);
            this.tabArea.Controls.Add(this.tpgNavigation);
            this.tabArea.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabArea.Location = new System.Drawing.Point(0, 0);
            this.tabArea.Name = "tabArea";
            this.tabArea.SelectedIndex = 0;
            this.tabArea.Size = new System.Drawing.Size(693, 390);
            this.tabArea.TabIndex = 0;
            // 
            // tpgViewport
            // 
            this.tpgViewport.Controls.Add(this.pnlViewport);
            this.tpgViewport.Controls.Add(this.stsViewport);
            this.tpgViewport.Controls.Add(this.tlsViewport);
            this.tpgViewport.Location = new System.Drawing.Point(4, 22);
            this.tpgViewport.Name = "tpgViewport";
            this.tpgViewport.Padding = new System.Windows.Forms.Padding(3);
            this.tpgViewport.Size = new System.Drawing.Size(685, 364);
            this.tpgViewport.TabIndex = 0;
            this.tpgViewport.Text = "Viewport";
            this.tpgViewport.UseVisualStyleBackColor = true;
            // 
            // pnlViewport
            // 
            this.pnlViewport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.pnlViewport.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlViewport.ContextMenuStrip = this.cmsViewport;
            this.pnlViewport.Controls.Add(this.lblViewportPlaceholder);
            this.pnlViewport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlViewport.Location = new System.Drawing.Point(3, 28);
            this.pnlViewport.Name = "pnlViewport";
            this.pnlViewport.Size = new System.Drawing.Size(679, 311);
            this.pnlViewport.TabIndex = 1;
            this.ttpArea.SetToolTip(this.pnlViewport, "Reserved surface for the Odyssey area renderer.");
            // 
            // cmsViewport
            // 
            this.cmsViewport.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuViewportSelect,
            this.mnuViewportMove,
            this.mnuViewportRotate,
            this.mnuViewportSeparator1,
            this.mnuViewportFrameSelected,
            this.mnuViewportFrameAll,
            this.mnuViewportResetCamera});
            this.cmsViewport.Name = "cmsViewport";
            this.cmsViewport.Size = new System.Drawing.Size(155, 142);
            // 
            // mnuViewportSelect
            // 
            this.mnuViewportSelect.Name = "mnuViewportSelect";
            this.mnuViewportSelect.Size = new System.Drawing.Size(154, 22);
            this.mnuViewportSelect.Text = "Select";
            // 
            // mnuViewportMove
            // 
            this.mnuViewportMove.Name = "mnuViewportMove";
            this.mnuViewportMove.Size = new System.Drawing.Size(154, 22);
            this.mnuViewportMove.Text = "Move";
            // 
            // mnuViewportRotate
            // 
            this.mnuViewportRotate.Name = "mnuViewportRotate";
            this.mnuViewportRotate.Size = new System.Drawing.Size(154, 22);
            this.mnuViewportRotate.Text = "Rotate";
            // 
            // mnuViewportSeparator1
            // 
            this.mnuViewportSeparator1.Name = "mnuViewportSeparator1";
            this.mnuViewportSeparator1.Size = new System.Drawing.Size(151, 6);
            // 
            // mnuViewportFrameSelected
            // 
            this.mnuViewportFrameSelected.Name = "mnuViewportFrameSelected";
            this.mnuViewportFrameSelected.Size = new System.Drawing.Size(154, 22);
            this.mnuViewportFrameSelected.Text = "Frame Selected";
            // 
            // mnuViewportFrameAll
            // 
            this.mnuViewportFrameAll.Name = "mnuViewportFrameAll";
            this.mnuViewportFrameAll.Size = new System.Drawing.Size(154, 22);
            this.mnuViewportFrameAll.Text = "Frame All";
            // 
            // mnuViewportResetCamera
            // 
            this.mnuViewportResetCamera.Name = "mnuViewportResetCamera";
            this.mnuViewportResetCamera.Size = new System.Drawing.Size(154, 22);
            this.mnuViewportResetCamera.Text = "Reset Camera";
            // 
            // lblViewportPlaceholder
            // 
            this.lblViewportPlaceholder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblViewportPlaceholder.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblViewportPlaceholder.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblViewportPlaceholder.Location = new System.Drawing.Point(0, 0);
            this.lblViewportPlaceholder.Name = "lblViewportPlaceholder";
            this.lblViewportPlaceholder.Size = new System.Drawing.Size(677, 309);
            this.lblViewportPlaceholder.TabIndex = 0;
            this.lblViewportPlaceholder.Text = "No area loaded.\r\n\r\nOdyssey Area Viewport";
            this.lblViewportPlaceholder.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // stsViewport
            // 
            this.stsViewport.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.stlViewportMode,
            this.stlViewportCoordinates,
            this.stlViewportSelection,
            this.stlViewportRenderer});
            this.stsViewport.Location = new System.Drawing.Point(3, 339);
            this.stsViewport.Name = "stsViewport";
            this.stsViewport.Size = new System.Drawing.Size(679, 22);
            this.stsViewport.SizingGrip = false;
            this.stsViewport.TabIndex = 2;
            // 
            // stlViewportMode
            // 
            this.stlViewportMode.Name = "stlViewportMode";
            this.stlViewportMode.Size = new System.Drawing.Size(67, 17);
            this.stlViewportMode.Text = "Perspective";
            // 
            // stlViewportCoordinates
            // 
            this.stlViewportCoordinates.Name = "stlViewportCoordinates";
            this.stlViewportCoordinates.Size = new System.Drawing.Size(438, 17);
            this.stlViewportCoordinates.Spring = true;
            this.stlViewportCoordinates.Text = "X: 0.000  Y: 0.000  Z: 0.000";
            this.stlViewportCoordinates.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // stlViewportSelection
            // 
            this.stlViewportSelection.Name = "stlViewportSelection";
            this.stlViewportSelection.Size = new System.Drawing.Size(63, 17);
            this.stlViewportSelection.Text = "Selected: 0";
            // 
            // stlViewportRenderer
            // 
            this.stlViewportRenderer.Name = "stlViewportRenderer";
            this.stlViewportRenderer.Size = new System.Drawing.Size(96, 17);
            this.stlViewportRenderer.Text = "Renderer: Offline";
            // 
            // tlsViewport
            // 
            this.tlsViewport.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsViewport.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cboViewportMode,
            this.tlsViewportSeparator1,
            this.tsbSelect,
            this.tsbMove,
            this.tsbRotate,
            this.tlsViewportSeparator2,
            this.tsbShowGrid,
            this.tsbShowWalkmesh,
            this.tsbShowObjects,
            this.tsbShowRooms,
            this.tsbShowPathfinding,
            this.tlsViewportSeparator3,
            this.tsbFrameSelected,
            this.tsbFrameAll,
            this.tsbResetCamera});
            this.tlsViewport.Location = new System.Drawing.Point(3, 3);
            this.tlsViewport.Name = "tlsViewport";
            this.tlsViewport.Size = new System.Drawing.Size(679, 25);
            this.tlsViewport.TabIndex = 0;
            // 
            // cboViewportMode
            // 
            this.cboViewportMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboViewportMode.Items.AddRange(new object[] {
            "Perspective",
            "Top",
            "Bottom",
            "Front",
            "Back",
            "Left",
            "Right"});
            this.cboViewportMode.Name = "cboViewportMode";
            this.cboViewportMode.Size = new System.Drawing.Size(110, 25);
            // 
            // tlsViewportSeparator1
            // 
            this.tlsViewportSeparator1.Name = "tlsViewportSeparator1";
            this.tlsViewportSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // tsbSelect
            // 
            this.tsbSelect.Checked = true;
            this.tsbSelect.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsbSelect.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbSelect.Name = "tsbSelect";
            this.tsbSelect.Size = new System.Drawing.Size(42, 22);
            this.tsbSelect.Text = "Select";
            // 
            // tsbMove
            // 
            this.tsbMove.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbMove.Name = "tsbMove";
            this.tsbMove.Size = new System.Drawing.Size(41, 22);
            this.tsbMove.Text = "Move";
            // 
            // tsbRotate
            // 
            this.tsbRotate.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRotate.Name = "tsbRotate";
            this.tsbRotate.Size = new System.Drawing.Size(45, 22);
            this.tsbRotate.Text = "Rotate";
            // 
            // tlsViewportSeparator2
            // 
            this.tlsViewportSeparator2.Name = "tlsViewportSeparator2";
            this.tlsViewportSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // tsbShowGrid
            // 
            this.tsbShowGrid.Checked = true;
            this.tsbShowGrid.CheckOnClick = true;
            this.tsbShowGrid.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsbShowGrid.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbShowGrid.Name = "tsbShowGrid";
            this.tsbShowGrid.Size = new System.Drawing.Size(33, 22);
            this.tsbShowGrid.Text = "Grid";
            // 
            // tsbShowWalkmesh
            // 
            this.tsbShowWalkmesh.CheckOnClick = true;
            this.tsbShowWalkmesh.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbShowWalkmesh.Name = "tsbShowWalkmesh";
            this.tsbShowWalkmesh.Size = new System.Drawing.Size(66, 22);
            this.tsbShowWalkmesh.Text = "Walkmesh";
            // 
            // tsbShowObjects
            // 
            this.tsbShowObjects.Checked = true;
            this.tsbShowObjects.CheckOnClick = true;
            this.tsbShowObjects.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsbShowObjects.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbShowObjects.Name = "tsbShowObjects";
            this.tsbShowObjects.Size = new System.Drawing.Size(51, 22);
            this.tsbShowObjects.Text = "Objects";
            // 
            // tsbShowRooms
            // 
            this.tsbShowRooms.Checked = true;
            this.tsbShowRooms.CheckOnClick = true;
            this.tsbShowRooms.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsbShowRooms.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbShowRooms.Name = "tsbShowRooms";
            this.tsbShowRooms.Size = new System.Drawing.Size(48, 22);
            this.tsbShowRooms.Text = "Rooms";
            // 
            // tsbShowPathfinding
            // 
            this.tsbShowPathfinding.CheckOnClick = true;
            this.tsbShowPathfinding.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbShowPathfinding.Name = "tsbShowPathfinding";
            this.tsbShowPathfinding.Size = new System.Drawing.Size(40, 22);
            this.tsbShowPathfinding.Text = "Paths";
            // 
            // tlsViewportSeparator3
            // 
            this.tlsViewportSeparator3.Name = "tlsViewportSeparator3";
            this.tlsViewportSeparator3.Size = new System.Drawing.Size(6, 25);
            // 
            // tsbFrameSelected
            // 
            this.tsbFrameSelected.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbFrameSelected.Name = "tsbFrameSelected";
            this.tsbFrameSelected.Size = new System.Drawing.Size(91, 22);
            this.tsbFrameSelected.Text = "Frame Selected";
            // 
            // tsbFrameAll
            // 
            this.tsbFrameAll.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbFrameAll.Name = "tsbFrameAll";
            this.tsbFrameAll.Size = new System.Drawing.Size(61, 22);
            this.tsbFrameAll.Text = "Frame All";
            // 
            // tsbResetCamera
            // 
            this.tsbResetCamera.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbResetCamera.Name = "tsbResetCamera";
            this.tsbResetCamera.Size = new System.Drawing.Size(83, 19);
            this.tsbResetCamera.Text = "Reset Camera";
            // 
            // tpgGeneral
            // 
            this.tpgGeneral.AutoScroll = true;
            this.tpgGeneral.Controls.Add(this.grpIdentity);
            this.tpgGeneral.Controls.Add(this.grpAreaSettings);
            this.tpgGeneral.Controls.Add(this.grpAreaResources);
            this.tpgGeneral.Location = new System.Drawing.Point(4, 22);
            this.tpgGeneral.Name = "tpgGeneral";
            this.tpgGeneral.Padding = new System.Windows.Forms.Padding(3);
            this.tpgGeneral.Size = new System.Drawing.Size(712, 364);
            this.tpgGeneral.TabIndex = 1;
            this.tpgGeneral.Text = "General";
            this.tpgGeneral.UseVisualStyleBackColor = true;
            // 
            // grpIdentity
            // 
            this.grpIdentity.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpIdentity.Controls.Add(this.lblAreaName);
            this.grpIdentity.Controls.Add(this.txtAreaName);
            this.grpIdentity.Controls.Add(this.lblAreaTag);
            this.grpIdentity.Controls.Add(this.txtAreaTag);
            this.grpIdentity.Controls.Add(this.lblAreaResRef);
            this.grpIdentity.Controls.Add(this.txtAreaResRef);
            this.grpIdentity.Controls.Add(this.lblNameStrRef);
            this.grpIdentity.Controls.Add(this.nudNameStrRef);
            this.grpIdentity.Controls.Add(this.btnResolveName);
            this.grpIdentity.Location = new System.Drawing.Point(8, 8);
            this.grpIdentity.Name = "grpIdentity";
            this.grpIdentity.Size = new System.Drawing.Size(159, 142);
            this.grpIdentity.TabIndex = 0;
            this.grpIdentity.TabStop = false;
            this.grpIdentity.Text = "Area Identity";
            // 
            // lblAreaName
            // 
            this.lblAreaName.AutoSize = true;
            this.lblAreaName.Location = new System.Drawing.Point(12, 25);
            this.lblAreaName.Name = "lblAreaName";
            this.lblAreaName.Size = new System.Drawing.Size(63, 13);
            this.lblAreaName.TabIndex = 0;
            this.lblAreaName.Text = "Area Name:";
            // 
            // txtAreaName
            // 
            this.txtAreaName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtAreaName.Location = new System.Drawing.Point(132, 21);
            this.txtAreaName.Name = "txtAreaName";
            this.txtAreaName.Size = new System.Drawing.Size(15, 20);
            this.txtAreaName.TabIndex = 0;
            // 
            // lblAreaTag
            // 
            this.lblAreaTag.AutoSize = true;
            this.lblAreaTag.Location = new System.Drawing.Point(12, 53);
            this.lblAreaTag.Name = "lblAreaTag";
            this.lblAreaTag.Size = new System.Drawing.Size(54, 13);
            this.lblAreaTag.TabIndex = 1;
            this.lblAreaTag.Text = "Area Tag:";
            // 
            // txtAreaTag
            // 
            this.txtAreaTag.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtAreaTag.Location = new System.Drawing.Point(132, 49);
            this.txtAreaTag.Name = "txtAreaTag";
            this.txtAreaTag.Size = new System.Drawing.Size(15, 20);
            this.txtAreaTag.TabIndex = 1;
            // 
            // lblAreaResRef
            // 
            this.lblAreaResRef.AutoSize = true;
            this.lblAreaResRef.Location = new System.Drawing.Point(12, 81);
            this.lblAreaResRef.Name = "lblAreaResRef";
            this.lblAreaResRef.Size = new System.Drawing.Size(71, 13);
            this.lblAreaResRef.TabIndex = 2;
            this.lblAreaResRef.Text = "Area ResRef:";
            // 
            // txtAreaResRef
            // 
            this.txtAreaResRef.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtAreaResRef.Location = new System.Drawing.Point(132, 77);
            this.txtAreaResRef.MaxLength = 16;
            this.txtAreaResRef.Name = "txtAreaResRef";
            this.txtAreaResRef.Size = new System.Drawing.Size(15, 20);
            this.txtAreaResRef.TabIndex = 2;
            this.ttpArea.SetToolTip(this.txtAreaResRef, "Area resource reference, limited to 16 characters.");
            // 
            // lblNameStrRef
            // 
            this.lblNameStrRef.AutoSize = true;
            this.lblNameStrRef.Location = new System.Drawing.Point(12, 109);
            this.lblNameStrRef.Name = "lblNameStrRef";
            this.lblNameStrRef.Size = new System.Drawing.Size(88, 13);
            this.lblNameStrRef.TabIndex = 3;
            this.lblNameStrRef.Text = "Name String Ref:";
            // 
            // nudNameStrRef
            // 
            this.nudNameStrRef.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.nudNameStrRef.Location = new System.Drawing.Point(132, 105);
            this.nudNameStrRef.Maximum = new decimal(new int[] {
            -2,
            0,
            0,
            0});
            this.nudNameStrRef.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            -2147483648});
            this.nudNameStrRef.Name = "nudNameStrRef";
            this.nudNameStrRef.Size = new System.Drawing.Size(0, 20);
            this.nudNameStrRef.TabIndex = 3;
            this.ttpArea.SetToolTip(this.nudNameStrRef, "Talk table reference. Use -1 for a localised string.");
            this.nudNameStrRef.Value = new decimal(new int[] {
            1,
            0,
            0,
            -2147483648});
            // 
            // btnResolveName
            // 
            this.btnResolveName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnResolveName.Location = new System.Drawing.Point(43, 103);
            this.btnResolveName.Name = "btnResolveName";
            this.btnResolveName.Size = new System.Drawing.Size(104, 24);
            this.btnResolveName.TabIndex = 4;
            this.btnResolveName.Text = "Resolve";
            this.btnResolveName.UseVisualStyleBackColor = true;
            // 
            // grpAreaSettings
            // 
            this.grpAreaSettings.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpAreaSettings.Controls.Add(this.chkUnescapable);
            this.grpAreaSettings.Controls.Add(this.chkDisableTransit);
            this.grpAreaSettings.Controls.Add(this.chkDisableMap);
            this.grpAreaSettings.Controls.Add(this.lblCameraStyle);
            this.grpAreaSettings.Controls.Add(this.nudCameraStyle);
            this.grpAreaSettings.Controls.Add(this.lblStealthXP);
            this.grpAreaSettings.Controls.Add(this.nudStealthXP);
            this.grpAreaSettings.Location = new System.Drawing.Point(8, 158);
            this.grpAreaSettings.Name = "grpAreaSettings";
            this.grpAreaSettings.Size = new System.Drawing.Size(159, 150);
            this.grpAreaSettings.TabIndex = 1;
            this.grpAreaSettings.TabStop = false;
            this.grpAreaSettings.Text = "Area Settings";
            // 
            // chkUnescapable
            // 
            this.chkUnescapable.AutoSize = true;
            this.chkUnescapable.Location = new System.Drawing.Point(15, 22);
            this.chkUnescapable.Name = "chkUnescapable";
            this.chkUnescapable.Size = new System.Drawing.Size(113, 17);
            this.chkUnescapable.TabIndex = 0;
            this.chkUnescapable.Text = "Unescapable area";
            this.chkUnescapable.UseVisualStyleBackColor = true;
            // 
            // chkDisableTransit
            // 
            this.chkDisableTransit.AutoSize = true;
            this.chkDisableTransit.Location = new System.Drawing.Point(15, 45);
            this.chkDisableTransit.Name = "chkDisableTransit";
            this.chkDisableTransit.Size = new System.Drawing.Size(92, 17);
            this.chkDisableTransit.TabIndex = 1;
            this.chkDisableTransit.Text = "Disable transit";
            this.chkDisableTransit.UseVisualStyleBackColor = true;
            // 
            // chkDisableMap
            // 
            this.chkDisableMap.AutoSize = true;
            this.chkDisableMap.Location = new System.Drawing.Point(15, 68);
            this.chkDisableMap.Name = "chkDisableMap";
            this.chkDisableMap.Size = new System.Drawing.Size(108, 17);
            this.chkDisableMap.TabIndex = 2;
            this.chkDisableMap.Text = "Disable area map";
            this.chkDisableMap.UseVisualStyleBackColor = true;
            // 
            // lblCameraStyle
            // 
            this.lblCameraStyle.AutoSize = true;
            this.lblCameraStyle.Location = new System.Drawing.Point(12, 98);
            this.lblCameraStyle.Name = "lblCameraStyle";
            this.lblCameraStyle.Size = new System.Drawing.Size(72, 13);
            this.lblCameraStyle.TabIndex = 3;
            this.lblCameraStyle.Text = "Camera Style:";
            // 
            // nudCameraStyle
            // 
            this.nudCameraStyle.Location = new System.Drawing.Point(132, 94);
            this.nudCameraStyle.Maximum = new decimal(new int[] {
            2147483647,
            0,
            0,
            0});
            this.nudCameraStyle.Name = "nudCameraStyle";
            this.nudCameraStyle.Size = new System.Drawing.Size(120, 20);
            this.nudCameraStyle.TabIndex = 3;
            // 
            // lblStealthXP
            // 
            this.lblStealthXP.AutoSize = true;
            this.lblStealthXP.Location = new System.Drawing.Point(12, 125);
            this.lblStealthXP.Name = "lblStealthXP";
            this.lblStealthXP.Size = new System.Drawing.Size(60, 13);
            this.lblStealthXP.TabIndex = 4;
            this.lblStealthXP.Text = "Stealth XP:";
            // 
            // nudStealthXP
            // 
            this.nudStealthXP.Location = new System.Drawing.Point(132, 121);
            this.nudStealthXP.Maximum = new decimal(new int[] {
            2147483647,
            0,
            0,
            0});
            this.nudStealthXP.Name = "nudStealthXP";
            this.nudStealthXP.Size = new System.Drawing.Size(120, 20);
            this.nudStealthXP.TabIndex = 4;
            // 
            // grpAreaResources
            // 
            this.grpAreaResources.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpAreaResources.Controls.Add(this.lblAreaARE);
            this.grpAreaResources.Controls.Add(this.txtAreaARE);
            this.grpAreaResources.Controls.Add(this.lblAreaGIT);
            this.grpAreaResources.Controls.Add(this.txtAreaGIT);
            this.grpAreaResources.Controls.Add(this.lblAreaLYT);
            this.grpAreaResources.Controls.Add(this.txtAreaLYT);
            this.grpAreaResources.Controls.Add(this.lblAreaVIS);
            this.grpAreaResources.Controls.Add(this.txtAreaVIS);
            this.grpAreaResources.Controls.Add(this.lblAreaPTH);
            this.grpAreaResources.Controls.Add(this.txtAreaPTH);
            this.grpAreaResources.Location = new System.Drawing.Point(8, 316);
            this.grpAreaResources.Name = "grpAreaResources";
            this.grpAreaResources.Size = new System.Drawing.Size(159, 170);
            this.grpAreaResources.TabIndex = 2;
            this.grpAreaResources.TabStop = false;
            this.grpAreaResources.Text = "Associated Area Resources";
            // 
            // lblAreaARE
            // 
            this.lblAreaARE.AutoSize = true;
            this.lblAreaARE.Location = new System.Drawing.Point(12, 25);
            this.lblAreaARE.Name = "lblAreaARE";
            this.lblAreaARE.Size = new System.Drawing.Size(79, 13);
            this.lblAreaARE.TabIndex = 0;
            this.lblAreaARE.Text = "Area Definition:";
            // 
            // txtAreaARE
            // 
            this.txtAreaARE.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtAreaARE.Location = new System.Drawing.Point(132, 21);
            this.txtAreaARE.Name = "txtAreaARE";
            this.txtAreaARE.ReadOnly = true;
            this.txtAreaARE.Size = new System.Drawing.Size(15, 20);
            this.txtAreaARE.TabIndex = 0;
            // 
            // lblAreaGIT
            // 
            this.lblAreaGIT.AutoSize = true;
            this.lblAreaGIT.Location = new System.Drawing.Point(12, 53);
            this.lblAreaGIT.Name = "lblAreaGIT";
            this.lblAreaGIT.Size = new System.Drawing.Size(81, 13);
            this.lblAreaGIT.TabIndex = 1;
            this.lblAreaGIT.Text = "Area Instances:";
            // 
            // txtAreaGIT
            // 
            this.txtAreaGIT.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtAreaGIT.Location = new System.Drawing.Point(132, 49);
            this.txtAreaGIT.Name = "txtAreaGIT";
            this.txtAreaGIT.ReadOnly = true;
            this.txtAreaGIT.Size = new System.Drawing.Size(15, 20);
            this.txtAreaGIT.TabIndex = 1;
            // 
            // lblAreaLYT
            // 
            this.lblAreaLYT.AutoSize = true;
            this.lblAreaLYT.Location = new System.Drawing.Point(12, 81);
            this.lblAreaLYT.Name = "lblAreaLYT";
            this.lblAreaLYT.Size = new System.Drawing.Size(67, 13);
            this.lblAreaLYT.TabIndex = 2;
            this.lblAreaLYT.Text = "Area Layout:";
            // 
            // txtAreaLYT
            // 
            this.txtAreaLYT.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtAreaLYT.Location = new System.Drawing.Point(132, 77);
            this.txtAreaLYT.Name = "txtAreaLYT";
            this.txtAreaLYT.ReadOnly = true;
            this.txtAreaLYT.Size = new System.Drawing.Size(15, 20);
            this.txtAreaLYT.TabIndex = 2;
            // 
            // lblAreaVIS
            // 
            this.lblAreaVIS.AutoSize = true;
            this.lblAreaVIS.Location = new System.Drawing.Point(12, 109);
            this.lblAreaVIS.Name = "lblAreaVIS";
            this.lblAreaVIS.Size = new System.Drawing.Size(77, 13);
            this.lblAreaVIS.TabIndex = 3;
            this.lblAreaVIS.Text = "Room Visibility:";
            // 
            // txtAreaVIS
            // 
            this.txtAreaVIS.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtAreaVIS.Location = new System.Drawing.Point(132, 105);
            this.txtAreaVIS.Name = "txtAreaVIS";
            this.txtAreaVIS.ReadOnly = true;
            this.txtAreaVIS.Size = new System.Drawing.Size(15, 20);
            this.txtAreaVIS.TabIndex = 3;
            // 
            // lblAreaPTH
            // 
            this.lblAreaPTH.AutoSize = true;
            this.lblAreaPTH.Location = new System.Drawing.Point(12, 137);
            this.lblAreaPTH.Name = "lblAreaPTH";
            this.lblAreaPTH.Size = new System.Drawing.Size(63, 13);
            this.lblAreaPTH.TabIndex = 4;
            this.lblAreaPTH.Text = "Pathfinding:";
            // 
            // txtAreaPTH
            // 
            this.txtAreaPTH.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtAreaPTH.Location = new System.Drawing.Point(132, 133);
            this.txtAreaPTH.Name = "txtAreaPTH";
            this.txtAreaPTH.ReadOnly = true;
            this.txtAreaPTH.Size = new System.Drawing.Size(15, 20);
            this.txtAreaPTH.TabIndex = 4;
            // 
            // tpgEnvironment
            // 
            this.tpgEnvironment.AutoScroll = true;
            this.tpgEnvironment.Controls.Add(this.grpEnvironment);
            this.tpgEnvironment.Controls.Add(this.grpLighting);
            this.tpgEnvironment.Controls.Add(this.grpAudio);
            this.tpgEnvironment.Location = new System.Drawing.Point(4, 22);
            this.tpgEnvironment.Name = "tpgEnvironment";
            this.tpgEnvironment.Padding = new System.Windows.Forms.Padding(3);
            this.tpgEnvironment.Size = new System.Drawing.Size(712, 364);
            this.tpgEnvironment.TabIndex = 2;
            this.tpgEnvironment.Text = "Environment";
            this.tpgEnvironment.UseVisualStyleBackColor = true;
            // 
            // grpEnvironment
            // 
            this.grpEnvironment.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpEnvironment.Controls.Add(this.prgEnvironment);
            this.grpEnvironment.Location = new System.Drawing.Point(8, 8);
            this.grpEnvironment.Name = "grpEnvironment";
            this.grpEnvironment.Padding = new System.Windows.Forms.Padding(8);
            this.grpEnvironment.Size = new System.Drawing.Size(159, 190);
            this.grpEnvironment.TabIndex = 0;
            this.grpEnvironment.TabStop = false;
            this.grpEnvironment.Text = "Environment Properties";
            // 
            // prgEnvironment
            // 
            this.prgEnvironment.Dock = System.Windows.Forms.DockStyle.Fill;
            this.prgEnvironment.Location = new System.Drawing.Point(8, 21);
            this.prgEnvironment.Name = "prgEnvironment";
            this.prgEnvironment.PropertySort = System.Windows.Forms.PropertySort.Categorized;
            this.prgEnvironment.Size = new System.Drawing.Size(143, 161);
            this.prgEnvironment.TabIndex = 0;
            // 
            // grpLighting
            // 
            this.grpLighting.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpLighting.Controls.Add(this.lblAmbientColour);
            this.grpLighting.Controls.Add(this.pnlAmbientColour);
            this.grpLighting.Controls.Add(this.btnAmbientColour);
            this.grpLighting.Controls.Add(this.lblDiffuseColour);
            this.grpLighting.Controls.Add(this.pnlDiffuseColour);
            this.grpLighting.Controls.Add(this.btnDiffuseColour);
            this.grpLighting.Controls.Add(this.lblFogColour);
            this.grpLighting.Controls.Add(this.pnlFogColour);
            this.grpLighting.Controls.Add(this.btnFogColour);
            this.grpLighting.Controls.Add(this.chkEnableFog);
            this.grpLighting.Controls.Add(this.chkEnableShadows);
            this.grpLighting.Location = new System.Drawing.Point(8, 206);
            this.grpLighting.Name = "grpLighting";
            this.grpLighting.Size = new System.Drawing.Size(159, 160);
            this.grpLighting.TabIndex = 1;
            this.grpLighting.TabStop = false;
            this.grpLighting.Text = "Lighting and Atmosphere";
            // 
            // lblAmbientColour
            // 
            this.lblAmbientColour.AutoSize = true;
            this.lblAmbientColour.Location = new System.Drawing.Point(12, 25);
            this.lblAmbientColour.Name = "lblAmbientColour";
            this.lblAmbientColour.Size = new System.Drawing.Size(81, 13);
            this.lblAmbientColour.TabIndex = 0;
            this.lblAmbientColour.Text = "Ambient Colour:";
            // 
            // pnlAmbientColour
            // 
            this.pnlAmbientColour.BackColor = System.Drawing.Color.Gray;
            this.pnlAmbientColour.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlAmbientColour.Location = new System.Drawing.Point(132, 21);
            this.pnlAmbientColour.Name = "pnlAmbientColour";
            this.pnlAmbientColour.Size = new System.Drawing.Size(100, 22);
            this.pnlAmbientColour.TabIndex = 1;
            // 
            // btnAmbientColour
            // 
            this.btnAmbientColour.Location = new System.Drawing.Point(240, 20);
            this.btnAmbientColour.Name = "btnAmbientColour";
            this.btnAmbientColour.Size = new System.Drawing.Size(110, 24);
            this.btnAmbientColour.TabIndex = 0;
            this.btnAmbientColour.Text = "Select Colour";
            this.btnAmbientColour.UseVisualStyleBackColor = true;
            // 
            // lblDiffuseColour
            // 
            this.lblDiffuseColour.AutoSize = true;
            this.lblDiffuseColour.Location = new System.Drawing.Point(12, 55);
            this.lblDiffuseColour.Name = "lblDiffuseColour";
            this.lblDiffuseColour.Size = new System.Drawing.Size(76, 13);
            this.lblDiffuseColour.TabIndex = 2;
            this.lblDiffuseColour.Text = "Diffuse Colour:";
            // 
            // pnlDiffuseColour
            // 
            this.pnlDiffuseColour.BackColor = System.Drawing.Color.White;
            this.pnlDiffuseColour.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDiffuseColour.Location = new System.Drawing.Point(132, 51);
            this.pnlDiffuseColour.Name = "pnlDiffuseColour";
            this.pnlDiffuseColour.Size = new System.Drawing.Size(100, 22);
            this.pnlDiffuseColour.TabIndex = 3;
            // 
            // btnDiffuseColour
            // 
            this.btnDiffuseColour.Location = new System.Drawing.Point(240, 50);
            this.btnDiffuseColour.Name = "btnDiffuseColour";
            this.btnDiffuseColour.Size = new System.Drawing.Size(110, 24);
            this.btnDiffuseColour.TabIndex = 1;
            this.btnDiffuseColour.Text = "Select Colour";
            this.btnDiffuseColour.UseVisualStyleBackColor = true;
            // 
            // lblFogColour
            // 
            this.lblFogColour.AutoSize = true;
            this.lblFogColour.Location = new System.Drawing.Point(12, 85);
            this.lblFogColour.Name = "lblFogColour";
            this.lblFogColour.Size = new System.Drawing.Size(61, 13);
            this.lblFogColour.TabIndex = 4;
            this.lblFogColour.Text = "Fog Colour:";
            // 
            // pnlFogColour
            // 
            this.pnlFogColour.BackColor = System.Drawing.Color.Silver;
            this.pnlFogColour.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlFogColour.Location = new System.Drawing.Point(132, 81);
            this.pnlFogColour.Name = "pnlFogColour";
            this.pnlFogColour.Size = new System.Drawing.Size(100, 22);
            this.pnlFogColour.TabIndex = 5;
            // 
            // btnFogColour
            // 
            this.btnFogColour.Location = new System.Drawing.Point(240, 80);
            this.btnFogColour.Name = "btnFogColour";
            this.btnFogColour.Size = new System.Drawing.Size(110, 24);
            this.btnFogColour.TabIndex = 2;
            this.btnFogColour.Text = "Select Colour";
            this.btnFogColour.UseVisualStyleBackColor = true;
            // 
            // chkEnableFog
            // 
            this.chkEnableFog.AutoSize = true;
            this.chkEnableFog.Location = new System.Drawing.Point(15, 120);
            this.chkEnableFog.Name = "chkEnableFog";
            this.chkEnableFog.Size = new System.Drawing.Size(77, 17);
            this.chkEnableFog.TabIndex = 3;
            this.chkEnableFog.Text = "Enable fog";
            this.chkEnableFog.UseVisualStyleBackColor = true;
            // 
            // chkEnableShadows
            // 
            this.chkEnableShadows.AutoSize = true;
            this.chkEnableShadows.Location = new System.Drawing.Point(160, 120);
            this.chkEnableShadows.Name = "chkEnableShadows";
            this.chkEnableShadows.Size = new System.Drawing.Size(104, 17);
            this.chkEnableShadows.TabIndex = 4;
            this.chkEnableShadows.Text = "Enable shadows";
            this.chkEnableShadows.UseVisualStyleBackColor = true;
            // 
            // grpAudio
            // 
            this.grpAudio.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpAudio.Controls.Add(this.lblAmbientSound);
            this.grpAudio.Controls.Add(this.cboAmbientSound);
            this.grpAudio.Controls.Add(this.lblMusicDay);
            this.grpAudio.Controls.Add(this.cboMusicDay);
            this.grpAudio.Controls.Add(this.lblMusicNight);
            this.grpAudio.Controls.Add(this.cboMusicNight);
            this.grpAudio.Controls.Add(this.lblMusicBattle);
            this.grpAudio.Controls.Add(this.cboMusicBattle);
            this.grpAudio.Controls.Add(this.btnPreviewAudio);
            this.grpAudio.Controls.Add(this.btnStopAudio);
            this.grpAudio.Location = new System.Drawing.Point(8, 374);
            this.grpAudio.Name = "grpAudio";
            this.grpAudio.Size = new System.Drawing.Size(159, 174);
            this.grpAudio.TabIndex = 2;
            this.grpAudio.TabStop = false;
            this.grpAudio.Text = "Music and Ambient Audio";
            // 
            // lblAmbientSound
            // 
            this.lblAmbientSound.AutoSize = true;
            this.lblAmbientSound.Location = new System.Drawing.Point(12, 25);
            this.lblAmbientSound.Name = "lblAmbientSound";
            this.lblAmbientSound.Size = new System.Drawing.Size(82, 13);
            this.lblAmbientSound.TabIndex = 0;
            this.lblAmbientSound.Text = "Ambient Sound:";
            // 
            // cboAmbientSound
            // 
            this.cboAmbientSound.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboAmbientSound.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAmbientSound.FormattingEnabled = true;
            this.cboAmbientSound.Location = new System.Drawing.Point(132, 21);
            this.cboAmbientSound.Name = "cboAmbientSound";
            this.cboAmbientSound.Size = new System.Drawing.Size(15, 21);
            this.cboAmbientSound.TabIndex = 0;
            // 
            // lblMusicDay
            // 
            this.lblMusicDay.AutoSize = true;
            this.lblMusicDay.Location = new System.Drawing.Point(12, 53);
            this.lblMusicDay.Name = "lblMusicDay";
            this.lblMusicDay.Size = new System.Drawing.Size(60, 13);
            this.lblMusicDay.TabIndex = 1;
            this.lblMusicDay.Text = "Day Music:";
            // 
            // cboMusicDay
            // 
            this.cboMusicDay.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboMusicDay.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMusicDay.FormattingEnabled = true;
            this.cboMusicDay.Location = new System.Drawing.Point(132, 49);
            this.cboMusicDay.Name = "cboMusicDay";
            this.cboMusicDay.Size = new System.Drawing.Size(15, 21);
            this.cboMusicDay.TabIndex = 1;
            // 
            // lblMusicNight
            // 
            this.lblMusicNight.AutoSize = true;
            this.lblMusicNight.Location = new System.Drawing.Point(12, 81);
            this.lblMusicNight.Name = "lblMusicNight";
            this.lblMusicNight.Size = new System.Drawing.Size(66, 13);
            this.lblMusicNight.TabIndex = 2;
            this.lblMusicNight.Text = "Night Music:";
            // 
            // cboMusicNight
            // 
            this.cboMusicNight.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboMusicNight.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMusicNight.FormattingEnabled = true;
            this.cboMusicNight.Location = new System.Drawing.Point(132, 77);
            this.cboMusicNight.Name = "cboMusicNight";
            this.cboMusicNight.Size = new System.Drawing.Size(15, 21);
            this.cboMusicNight.TabIndex = 2;
            // 
            // lblMusicBattle
            // 
            this.lblMusicBattle.AutoSize = true;
            this.lblMusicBattle.Location = new System.Drawing.Point(12, 109);
            this.lblMusicBattle.Name = "lblMusicBattle";
            this.lblMusicBattle.Size = new System.Drawing.Size(68, 13);
            this.lblMusicBattle.TabIndex = 3;
            this.lblMusicBattle.Text = "Battle Music:";
            // 
            // cboMusicBattle
            // 
            this.cboMusicBattle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboMusicBattle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMusicBattle.FormattingEnabled = true;
            this.cboMusicBattle.Location = new System.Drawing.Point(132, 105);
            this.cboMusicBattle.Name = "cboMusicBattle";
            this.cboMusicBattle.Size = new System.Drawing.Size(15, 21);
            this.cboMusicBattle.TabIndex = 3;
            // 
            // btnPreviewAudio
            // 
            this.btnPreviewAudio.Location = new System.Drawing.Point(132, 136);
            this.btnPreviewAudio.Name = "btnPreviewAudio";
            this.btnPreviewAudio.Size = new System.Drawing.Size(120, 26);
            this.btnPreviewAudio.TabIndex = 4;
            this.btnPreviewAudio.Text = "Preview Audio";
            this.btnPreviewAudio.UseVisualStyleBackColor = true;
            // 
            // btnStopAudio
            // 
            this.btnStopAudio.Enabled = false;
            this.btnStopAudio.Location = new System.Drawing.Point(260, 136);
            this.btnStopAudio.Name = "btnStopAudio";
            this.btnStopAudio.Size = new System.Drawing.Size(100, 26);
            this.btnStopAudio.TabIndex = 5;
            this.btnStopAudio.Text = "Stop Audio";
            this.btnStopAudio.UseVisualStyleBackColor = true;
            // 
            // tpgObjects
            // 
            this.tpgObjects.Controls.Add(this.lvwObjects);
            this.tpgObjects.Controls.Add(this.tlsObjects);
            this.tpgObjects.Controls.Add(this.pnlObjectFilter);
            this.tpgObjects.Location = new System.Drawing.Point(4, 22);
            this.tpgObjects.Name = "tpgObjects";
            this.tpgObjects.Padding = new System.Windows.Forms.Padding(3);
            this.tpgObjects.Size = new System.Drawing.Size(712, 364);
            this.tpgObjects.TabIndex = 3;
            this.tpgObjects.Text = "Objects";
            this.tpgObjects.UseVisualStyleBackColor = true;
            // 
            // lvwObjects
            // 
            this.lvwObjects.AllowColumnReorder = true;
            this.lvwObjects.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colObjectName,
            this.colObjectType,
            this.colObjectTag,
            this.colObjectResRef,
            this.colObjectX,
            this.colObjectY,
            this.colObjectZ,
            this.colObjectStatus});
            this.lvwObjects.ContextMenuStrip = this.cmsObjects;
            this.lvwObjects.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwObjects.FullRowSelect = true;
            this.lvwObjects.GridLines = true;
            this.lvwObjects.HideSelection = false;
            this.lvwObjects.Location = new System.Drawing.Point(3, 60);
            this.lvwObjects.Name = "lvwObjects";
            this.lvwObjects.ShowItemToolTips = true;
            this.lvwObjects.Size = new System.Drawing.Size(706, 301);
            this.lvwObjects.TabIndex = 2;
            this.lvwObjects.UseCompatibleStateImageBehavior = false;
            this.lvwObjects.View = System.Windows.Forms.View.Details;
            // 
            // colObjectName
            // 
            this.colObjectName.Text = "Object Name";
            this.colObjectName.Width = 160;
            // 
            // colObjectType
            // 
            this.colObjectType.Text = "Type";
            this.colObjectType.Width = 90;
            // 
            // colObjectTag
            // 
            this.colObjectTag.Text = "Tag";
            this.colObjectTag.Width = 140;
            // 
            // colObjectResRef
            // 
            this.colObjectResRef.Text = "Template ResRef";
            this.colObjectResRef.Width = 150;
            // 
            // colObjectX
            // 
            this.colObjectX.Text = "X";
            this.colObjectX.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.colObjectX.Width = 75;
            // 
            // colObjectY
            // 
            this.colObjectY.Text = "Y";
            this.colObjectY.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.colObjectY.Width = 75;
            // 
            // colObjectZ
            // 
            this.colObjectZ.Text = "Z";
            this.colObjectZ.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.colObjectZ.Width = 75;
            // 
            // colObjectStatus
            // 
            this.colObjectStatus.Text = "Status";
            this.colObjectStatus.Width = 120;
            // 
            // cmsObjects
            // 
            this.cmsObjects.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuObjectEdit,
            this.mnuObjectDuplicate,
            this.mnuObjectRemove,
            this.mnuObjectSeparator1,
            this.mnuObjectLocate,
            this.mnuObjectOpenTemplate,
            this.mnuObjectCopyResRef,
            this.mnuObjectProperties});
            this.cmsObjects.Name = "cmsObjects";
            this.cmsObjects.Size = new System.Drawing.Size(206, 164);
            // 
            // mnuObjectEdit
            // 
            this.mnuObjectEdit.Name = "mnuObjectEdit";
            this.mnuObjectEdit.Size = new System.Drawing.Size(205, 22);
            this.mnuObjectEdit.Text = "Edit Instance";
            // 
            // mnuObjectDuplicate
            // 
            this.mnuObjectDuplicate.Name = "mnuObjectDuplicate";
            this.mnuObjectDuplicate.Size = new System.Drawing.Size(205, 22);
            this.mnuObjectDuplicate.Text = "Duplicate Instance";
            // 
            // mnuObjectRemove
            // 
            this.mnuObjectRemove.Name = "mnuObjectRemove";
            this.mnuObjectRemove.Size = new System.Drawing.Size(205, 22);
            this.mnuObjectRemove.Text = "Remove Instance";
            // 
            // mnuObjectSeparator1
            // 
            this.mnuObjectSeparator1.Name = "mnuObjectSeparator1";
            this.mnuObjectSeparator1.Size = new System.Drawing.Size(202, 6);
            // 
            // mnuObjectLocate
            // 
            this.mnuObjectLocate.Name = "mnuObjectLocate";
            this.mnuObjectLocate.Size = new System.Drawing.Size(205, 22);
            this.mnuObjectLocate.Text = "Locate in Viewport";
            // 
            // mnuObjectOpenTemplate
            // 
            this.mnuObjectOpenTemplate.Name = "mnuObjectOpenTemplate";
            this.mnuObjectOpenTemplate.Size = new System.Drawing.Size(205, 22);
            this.mnuObjectOpenTemplate.Text = "Open Resource Template";
            // 
            // mnuObjectCopyResRef
            // 
            this.mnuObjectCopyResRef.Name = "mnuObjectCopyResRef";
            this.mnuObjectCopyResRef.Size = new System.Drawing.Size(205, 22);
            this.mnuObjectCopyResRef.Text = "Copy Template ResRef";
            // 
            // mnuObjectProperties
            // 
            this.mnuObjectProperties.Name = "mnuObjectProperties";
            this.mnuObjectProperties.Size = new System.Drawing.Size(205, 22);
            this.mnuObjectProperties.Text = "Properties";
            // 
            // tlsObjects
            // 
            this.tlsObjects.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsObjects.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbCreateInstance,
            this.tsbImportInstance,
            this.tsbEditInstance,
            this.tsbDeleteInstance,
            this.tsbDuplicateInstance,
            this.tsbLocateInstance});
            this.tlsObjects.Location = new System.Drawing.Point(3, 35);
            this.tlsObjects.Name = "tlsObjects";
            this.tlsObjects.Size = new System.Drawing.Size(706, 25);
            this.tlsObjects.TabIndex = 1;
            // 
            // tsbCreateInstance
            // 
            this.tsbCreateInstance.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbCreateInstance.Name = "tsbCreateInstance";
            this.tsbCreateInstance.Size = new System.Drawing.Size(92, 22);
            this.tsbCreateInstance.Text = "Create Instance";
            // 
            // tsbImportInstance
            // 
            this.tsbImportInstance.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbImportInstance.Name = "tsbImportInstance";
            this.tsbImportInstance.Size = new System.Drawing.Size(47, 22);
            this.tsbImportInstance.Text = "Import";
            // 
            // tsbEditInstance
            // 
            this.tsbEditInstance.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbEditInstance.Name = "tsbEditInstance";
            this.tsbEditInstance.Size = new System.Drawing.Size(31, 22);
            this.tsbEditInstance.Text = "Edit";
            // 
            // tsbDeleteInstance
            // 
            this.tsbDeleteInstance.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbDeleteInstance.Name = "tsbDeleteInstance";
            this.tsbDeleteInstance.Size = new System.Drawing.Size(54, 22);
            this.tsbDeleteInstance.Text = "Remove";
            // 
            // tsbDuplicateInstance
            // 
            this.tsbDuplicateInstance.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbDuplicateInstance.Name = "tsbDuplicateInstance";
            this.tsbDuplicateInstance.Size = new System.Drawing.Size(61, 22);
            this.tsbDuplicateInstance.Text = "Duplicate";
            // 
            // tsbLocateInstance
            // 
            this.tsbLocateInstance.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbLocateInstance.Name = "tsbLocateInstance";
            this.tsbLocateInstance.Size = new System.Drawing.Size(109, 22);
            this.tsbLocateInstance.Text = "Locate in Viewport";
            // 
            // pnlObjectFilter
            // 
            this.pnlObjectFilter.Controls.Add(this.lblObjectFilter);
            this.pnlObjectFilter.Controls.Add(this.txtObjectFilter);
            this.pnlObjectFilter.Controls.Add(this.cboObjectType);
            this.pnlObjectFilter.Controls.Add(this.btnClearObjectFilter);
            this.pnlObjectFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlObjectFilter.Location = new System.Drawing.Point(3, 3);
            this.pnlObjectFilter.Name = "pnlObjectFilter";
            this.pnlObjectFilter.Size = new System.Drawing.Size(706, 32);
            this.pnlObjectFilter.TabIndex = 0;
            // 
            // lblObjectFilter
            // 
            this.lblObjectFilter.AutoSize = true;
            this.lblObjectFilter.Location = new System.Drawing.Point(5, 10);
            this.lblObjectFilter.Name = "lblObjectFilter";
            this.lblObjectFilter.Size = new System.Drawing.Size(32, 13);
            this.lblObjectFilter.TabIndex = 0;
            this.lblObjectFilter.Text = "Filter:";
            // 
            // txtObjectFilter
            // 
            this.txtObjectFilter.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtObjectFilter.Location = new System.Drawing.Point(44, 6);
            this.txtObjectFilter.Name = "txtObjectFilter";
            this.txtObjectFilter.Size = new System.Drawing.Size(520, 20);
            this.txtObjectFilter.TabIndex = 0;
            // 
            // cboObjectType
            // 
            this.cboObjectType.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cboObjectType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboObjectType.FormattingEnabled = true;
            this.cboObjectType.Items.AddRange(new object[] {
            "All Object Types",
            "Creatures",
            "Doors",
            "Placeables",
            "Triggers",
            "Encounters",
            "Waypoints",
            "Sounds",
            "Stores",
            "Cameras"});
            this.cboObjectType.Location = new System.Drawing.Point(436, 5);
            this.cboObjectType.Name = "cboObjectType";
            this.cboObjectType.Size = new System.Drawing.Size(184, 21);
            this.cboObjectType.TabIndex = 1;
            // 
            // btnClearObjectFilter
            // 
            this.btnClearObjectFilter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClearObjectFilter.Location = new System.Drawing.Point(626, 4);
            this.btnClearObjectFilter.Name = "btnClearObjectFilter";
            this.btnClearObjectFilter.Size = new System.Drawing.Size(76, 24);
            this.btnClearObjectFilter.TabIndex = 2;
            this.btnClearObjectFilter.Text = "Clear";
            this.btnClearObjectFilter.UseVisualStyleBackColor = true;
            // 
            // tpgRooms
            // 
            this.tpgRooms.Controls.Add(this.spcRooms);
            this.tpgRooms.Controls.Add(this.tlsRooms);
            this.tpgRooms.Location = new System.Drawing.Point(4, 22);
            this.tpgRooms.Name = "tpgRooms";
            this.tpgRooms.Padding = new System.Windows.Forms.Padding(3);
            this.tpgRooms.Size = new System.Drawing.Size(712, 364);
            this.tpgRooms.TabIndex = 4;
            this.tpgRooms.Text = "Rooms";
            this.tpgRooms.UseVisualStyleBackColor = true;
            // 
            // spcRooms
            // 
            this.spcRooms.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spcRooms.Location = new System.Drawing.Point(3, 28);
            this.spcRooms.Name = "spcRooms";
            // 
            // spcRooms.Panel1
            // 
            this.spcRooms.Panel1.Controls.Add(this.lvwRooms);
            this.spcRooms.Panel1MinSize = 220;
            // 
            // spcRooms.Panel2
            // 
            this.spcRooms.Panel2.Controls.Add(this.clbVisibleRooms);
            this.spcRooms.Panel2.Controls.Add(this.pnlVisibilityActions);
            this.spcRooms.Panel2.Controls.Add(this.lblRoomVisibility);
            this.spcRooms.Panel2MinSize = 180;
            this.spcRooms.Size = new System.Drawing.Size(706, 333);
            this.spcRooms.SplitterDistance = 470;
            this.spcRooms.SplitterWidth = 6;
            this.spcRooms.TabIndex = 1;
            // 
            // lvwRooms
            // 
            this.lvwRooms.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colRoomName,
            this.colRoomX,
            this.colRoomY,
            this.colRoomZ,
            this.colRoomModel,
            this.colRoomWalkmesh,
            this.colRoomStatus});
            this.lvwRooms.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwRooms.FullRowSelect = true;
            this.lvwRooms.GridLines = true;
            this.lvwRooms.HideSelection = false;
            this.lvwRooms.Location = new System.Drawing.Point(0, 0);
            this.lvwRooms.MultiSelect = false;
            this.lvwRooms.Name = "lvwRooms";
            this.lvwRooms.Size = new System.Drawing.Size(470, 333);
            this.lvwRooms.TabIndex = 0;
            this.lvwRooms.UseCompatibleStateImageBehavior = false;
            this.lvwRooms.View = System.Windows.Forms.View.Details;
            // 
            // colRoomName
            // 
            this.colRoomName.Text = "Room Name";
            this.colRoomName.Width = 150;
            // 
            // colRoomX
            // 
            this.colRoomX.Text = "X";
            this.colRoomX.Width = 75;
            // 
            // colRoomY
            // 
            this.colRoomY.Text = "Y";
            this.colRoomY.Width = 75;
            // 
            // colRoomZ
            // 
            this.colRoomZ.Text = "Z";
            this.colRoomZ.Width = 75;
            // 
            // colRoomModel
            // 
            this.colRoomModel.Text = "Model";
            this.colRoomModel.Width = 150;
            // 
            // colRoomWalkmesh
            // 
            this.colRoomWalkmesh.Text = "Walkmesh";
            this.colRoomWalkmesh.Width = 150;
            // 
            // colRoomStatus
            // 
            this.colRoomStatus.Text = "Status";
            this.colRoomStatus.Width = 100;
            // 
            // clbVisibleRooms
            // 
            this.clbVisibleRooms.CheckOnClick = true;
            this.clbVisibleRooms.Dock = System.Windows.Forms.DockStyle.Fill;
            this.clbVisibleRooms.FormattingEnabled = true;
            this.clbVisibleRooms.IntegralHeight = false;
            this.clbVisibleRooms.Location = new System.Drawing.Point(0, 24);
            this.clbVisibleRooms.Name = "clbVisibleRooms";
            this.clbVisibleRooms.Size = new System.Drawing.Size(230, 275);
            this.clbVisibleRooms.TabIndex = 0;
            this.ttpArea.SetToolTip(this.clbVisibleRooms, "Rooms visible from the currently selected room.");
            // 
            // pnlVisibilityActions
            // 
            this.pnlVisibilityActions.Controls.Add(this.btnCheckVisibleRooms);
            this.pnlVisibilityActions.Controls.Add(this.btnClearVisibleRooms);
            this.pnlVisibilityActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlVisibilityActions.Location = new System.Drawing.Point(0, 299);
            this.pnlVisibilityActions.Name = "pnlVisibilityActions";
            this.pnlVisibilityActions.Size = new System.Drawing.Size(230, 34);
            this.pnlVisibilityActions.TabIndex = 1;
            // 
            // btnCheckVisibleRooms
            // 
            this.btnCheckVisibleRooms.Location = new System.Drawing.Point(4, 4);
            this.btnCheckVisibleRooms.Name = "btnCheckVisibleRooms";
            this.btnCheckVisibleRooms.Size = new System.Drawing.Size(82, 26);
            this.btnCheckVisibleRooms.TabIndex = 0;
            this.btnCheckVisibleRooms.Text = "Check All";
            this.btnCheckVisibleRooms.UseVisualStyleBackColor = true;
            // 
            // btnClearVisibleRooms
            // 
            this.btnClearVisibleRooms.Location = new System.Drawing.Point(92, 4);
            this.btnClearVisibleRooms.Name = "btnClearVisibleRooms";
            this.btnClearVisibleRooms.Size = new System.Drawing.Size(82, 26);
            this.btnClearVisibleRooms.TabIndex = 1;
            this.btnClearVisibleRooms.Text = "Clear All";
            this.btnClearVisibleRooms.UseVisualStyleBackColor = true;
            // 
            // lblRoomVisibility
            // 
            this.lblRoomVisibility.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblRoomVisibility.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblRoomVisibility.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblRoomVisibility.Location = new System.Drawing.Point(0, 0);
            this.lblRoomVisibility.Name = "lblRoomVisibility";
            this.lblRoomVisibility.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lblRoomVisibility.Size = new System.Drawing.Size(230, 24);
            this.lblRoomVisibility.TabIndex = 2;
            this.lblRoomVisibility.Text = "Visible Rooms";
            this.lblRoomVisibility.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tlsRooms
            // 
            this.tlsRooms.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsRooms.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbAddRoom,
            this.tsbRemoveRoom,
            this.tsbEditRoom,
            this.tsbLocateRoom,
            this.tsbImportLayout,
            this.tsbImportVisibility,
            this.tsbValidateRooms});
            this.tlsRooms.Location = new System.Drawing.Point(3, 3);
            this.tlsRooms.Name = "tlsRooms";
            this.tlsRooms.Size = new System.Drawing.Size(706, 25);
            this.tlsRooms.TabIndex = 0;
            // 
            // tsbAddRoom
            // 
            this.tsbAddRoom.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbAddRoom.Name = "tsbAddRoom";
            this.tsbAddRoom.Size = new System.Drawing.Size(68, 22);
            this.tsbAddRoom.Text = "Add Room";
            // 
            // tsbRemoveRoom
            // 
            this.tsbRemoveRoom.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRemoveRoom.Name = "tsbRemoveRoom";
            this.tsbRemoveRoom.Size = new System.Drawing.Size(54, 22);
            this.tsbRemoveRoom.Text = "Remove";
            // 
            // tsbEditRoom
            // 
            this.tsbEditRoom.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbEditRoom.Name = "tsbEditRoom";
            this.tsbEditRoom.Size = new System.Drawing.Size(31, 22);
            this.tsbEditRoom.Text = "Edit";
            // 
            // tsbLocateRoom
            // 
            this.tsbLocateRoom.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbLocateRoom.Name = "tsbLocateRoom";
            this.tsbLocateRoom.Size = new System.Drawing.Size(46, 22);
            this.tsbLocateRoom.Text = "Locate";
            // 
            // tsbImportLayout
            // 
            this.tsbImportLayout.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbImportLayout.Name = "tsbImportLayout";
            this.tsbImportLayout.Size = new System.Drawing.Size(68, 22);
            this.tsbImportLayout.Text = "Import LYT";
            // 
            // tsbImportVisibility
            // 
            this.tsbImportVisibility.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbImportVisibility.Name = "tsbImportVisibility";
            this.tsbImportVisibility.Size = new System.Drawing.Size(66, 22);
            this.tsbImportVisibility.Text = "Import VIS";
            // 
            // tsbValidateRooms
            // 
            this.tsbValidateRooms.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbValidateRooms.Name = "tsbValidateRooms";
            this.tsbValidateRooms.Size = new System.Drawing.Size(52, 22);
            this.tsbValidateRooms.Text = "Validate";
            // 
            // tpgEvents
            // 
            this.tpgEvents.Controls.Add(this.dgvEvents);
            this.tpgEvents.Controls.Add(this.rtbEventDescription);
            this.tpgEvents.Controls.Add(this.tlsEvents);
            this.tpgEvents.Location = new System.Drawing.Point(4, 22);
            this.tpgEvents.Name = "tpgEvents";
            this.tpgEvents.Padding = new System.Windows.Forms.Padding(3);
            this.tpgEvents.Size = new System.Drawing.Size(712, 364);
            this.tpgEvents.TabIndex = 5;
            this.tpgEvents.Text = "Events";
            this.tpgEvents.UseVisualStyleBackColor = true;
            // 
            // dgvEvents
            // 
            this.dgvEvents.AllowUserToAddRows = false;
            this.dgvEvents.AllowUserToDeleteRows = false;
            this.dgvEvents.AllowUserToOrderColumns = true;
            this.dgvEvents.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEvents.BackgroundColor = System.Drawing.Color.White;
            this.dgvEvents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEvents.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colEventName,
            this.colEventField,
            this.colEventScript,
            this.colEventStatus});
            this.dgvEvents.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvEvents.Location = new System.Drawing.Point(3, 28);
            this.dgvEvents.MultiSelect = false;
            this.dgvEvents.Name = "dgvEvents";
            this.dgvEvents.RowHeadersVisible = false;
            this.dgvEvents.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEvents.Size = new System.Drawing.Size(706, 267);
            this.dgvEvents.TabIndex = 1;
            // 
            // colEventName
            // 
            this.colEventName.FillWeight = 30F;
            this.colEventName.HeaderText = "Area Event";
            this.colEventName.Name = "colEventName";
            this.colEventName.ReadOnly = true;
            // 
            // colEventField
            // 
            this.colEventField.FillWeight = 25F;
            this.colEventField.HeaderText = "GFF Field";
            this.colEventField.Name = "colEventField";
            this.colEventField.ReadOnly = true;
            // 
            // colEventScript
            // 
            this.colEventScript.FillWeight = 30F;
            this.colEventScript.HeaderText = "Script ResRef";
            this.colEventScript.MaxInputLength = 16;
            this.colEventScript.Name = "colEventScript";
            // 
            // colEventStatus
            // 
            this.colEventStatus.FillWeight = 15F;
            this.colEventStatus.HeaderText = "Status";
            this.colEventStatus.Name = "colEventStatus";
            this.colEventStatus.ReadOnly = true;
            // 
            // rtbEventDescription
            // 
            this.rtbEventDescription.BackColor = System.Drawing.Color.White;
            this.rtbEventDescription.DetectUrls = false;
            this.rtbEventDescription.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.rtbEventDescription.Location = new System.Drawing.Point(3, 295);
            this.rtbEventDescription.Name = "rtbEventDescription";
            this.rtbEventDescription.ReadOnly = true;
            this.rtbEventDescription.Size = new System.Drawing.Size(706, 66);
            this.rtbEventDescription.TabIndex = 2;
            this.rtbEventDescription.Text = "Select an area event to view its description.";
            // 
            // tlsEvents
            // 
            this.tlsEvents.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsEvents.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbAssignScript,
            this.tsbCreateScript,
            this.tsbEditScript,
            this.tsbClearScript,
            this.tsbValidateScripts});
            this.tlsEvents.Location = new System.Drawing.Point(3, 3);
            this.tlsEvents.Name = "tlsEvents";
            this.tlsEvents.Size = new System.Drawing.Size(706, 25);
            this.tlsEvents.TabIndex = 0;
            // 
            // tsbAssignScript
            // 
            this.tsbAssignScript.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbAssignScript.Name = "tsbAssignScript";
            this.tsbAssignScript.Size = new System.Drawing.Size(79, 22);
            this.tsbAssignScript.Text = "Assign Script";
            // 
            // tsbCreateScript
            // 
            this.tsbCreateScript.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbCreateScript.Name = "tsbCreateScript";
            this.tsbCreateScript.Size = new System.Drawing.Size(78, 22);
            this.tsbCreateScript.Text = "Create Script";
            // 
            // tsbEditScript
            // 
            this.tsbEditScript.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbEditScript.Name = "tsbEditScript";
            this.tsbEditScript.Size = new System.Drawing.Size(64, 22);
            this.tsbEditScript.Text = "Edit Script";
            // 
            // tsbClearScript
            // 
            this.tsbClearScript.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbClearScript.Name = "tsbClearScript";
            this.tsbClearScript.Size = new System.Drawing.Size(71, 22);
            this.tsbClearScript.Text = "Clear Script";
            // 
            // tsbValidateScripts
            // 
            this.tsbValidateScripts.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbValidateScripts.Name = "tsbValidateScripts";
            this.tsbValidateScripts.Size = new System.Drawing.Size(52, 22);
            this.tsbValidateScripts.Text = "Validate";
            // 
            // tpgNavigation
            // 
            this.tpgNavigation.Controls.Add(this.tabNavigation);
            this.tpgNavigation.Location = new System.Drawing.Point(4, 22);
            this.tpgNavigation.Name = "tpgNavigation";
            this.tpgNavigation.Padding = new System.Windows.Forms.Padding(3);
            this.tpgNavigation.Size = new System.Drawing.Size(712, 364);
            this.tpgNavigation.TabIndex = 6;
            this.tpgNavigation.Text = "Navigation";
            this.tpgNavigation.UseVisualStyleBackColor = true;
            // 
            // tabNavigation
            // 
            this.tabNavigation.Controls.Add(this.tpgPathfinding);
            this.tabNavigation.Controls.Add(this.tpgWalkmeshes);
            this.tabNavigation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabNavigation.Location = new System.Drawing.Point(3, 3);
            this.tabNavigation.Name = "tabNavigation";
            this.tabNavigation.SelectedIndex = 0;
            this.tabNavigation.Size = new System.Drawing.Size(706, 358);
            this.tabNavigation.TabIndex = 0;
            // 
            // tpgPathfinding
            // 
            this.tpgPathfinding.Controls.Add(this.lvwPathPoints);
            this.tpgPathfinding.Controls.Add(this.tlsPathfinding);
            this.tpgPathfinding.Location = new System.Drawing.Point(4, 22);
            this.tpgPathfinding.Name = "tpgPathfinding";
            this.tpgPathfinding.Padding = new System.Windows.Forms.Padding(3);
            this.tpgPathfinding.Size = new System.Drawing.Size(698, 332);
            this.tpgPathfinding.TabIndex = 0;
            this.tpgPathfinding.Text = "Pathfinding (PTH)";
            this.tpgPathfinding.UseVisualStyleBackColor = true;
            // 
            // lvwPathPoints
            // 
            this.lvwPathPoints.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colPathPointID,
            this.colPathPointX,
            this.colPathPointY,
            this.colPathConnections,
            this.colPathStatus});
            this.lvwPathPoints.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwPathPoints.FullRowSelect = true;
            this.lvwPathPoints.GridLines = true;
            this.lvwPathPoints.HideSelection = false;
            this.lvwPathPoints.Location = new System.Drawing.Point(3, 28);
            this.lvwPathPoints.Name = "lvwPathPoints";
            this.lvwPathPoints.Size = new System.Drawing.Size(692, 301);
            this.lvwPathPoints.TabIndex = 1;
            this.lvwPathPoints.UseCompatibleStateImageBehavior = false;
            this.lvwPathPoints.View = System.Windows.Forms.View.Details;
            // 
            // colPathPointID
            // 
            this.colPathPointID.Text = "Point ID";
            this.colPathPointID.Width = 85;
            // 
            // colPathPointX
            // 
            this.colPathPointX.Text = "X";
            this.colPathPointX.Width = 110;
            // 
            // colPathPointY
            // 
            this.colPathPointY.Text = "Y";
            this.colPathPointY.Width = 110;
            // 
            // colPathConnections
            // 
            this.colPathConnections.Text = "Connections";
            this.colPathConnections.Width = 180;
            // 
            // colPathStatus
            // 
            this.colPathStatus.Text = "Status";
            this.colPathStatus.Width = 150;
            // 
            // tlsPathfinding
            // 
            this.tlsPathfinding.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsPathfinding.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbAddPathPoint,
            this.tsbRemovePathPoint,
            this.tsbConnectPathPoints,
            this.tsbDisconnectPathPoints,
            this.tsbValidatePaths});
            this.tlsPathfinding.Location = new System.Drawing.Point(3, 3);
            this.tlsPathfinding.Name = "tlsPathfinding";
            this.tlsPathfinding.Size = new System.Drawing.Size(692, 25);
            this.tlsPathfinding.TabIndex = 0;
            // 
            // tsbAddPathPoint
            // 
            this.tsbAddPathPoint.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbAddPathPoint.Name = "tsbAddPathPoint";
            this.tsbAddPathPoint.Size = new System.Drawing.Size(64, 22);
            this.tsbAddPathPoint.Text = "Add Point";
            // 
            // tsbRemovePathPoint
            // 
            this.tsbRemovePathPoint.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRemovePathPoint.Name = "tsbRemovePathPoint";
            this.tsbRemovePathPoint.Size = new System.Drawing.Size(85, 22);
            this.tsbRemovePathPoint.Text = "Remove Point";
            // 
            // tsbConnectPathPoints
            // 
            this.tsbConnectPathPoints.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbConnectPathPoints.Name = "tsbConnectPathPoints";
            this.tsbConnectPathPoints.Size = new System.Drawing.Size(56, 22);
            this.tsbConnectPathPoints.Text = "Connect";
            // 
            // tsbDisconnectPathPoints
            // 
            this.tsbDisconnectPathPoints.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbDisconnectPathPoints.Name = "tsbDisconnectPathPoints";
            this.tsbDisconnectPathPoints.Size = new System.Drawing.Size(70, 22);
            this.tsbDisconnectPathPoints.Text = "Disconnect";
            // 
            // tsbValidatePaths
            // 
            this.tsbValidatePaths.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbValidatePaths.Name = "tsbValidatePaths";
            this.tsbValidatePaths.Size = new System.Drawing.Size(52, 22);
            this.tsbValidatePaths.Text = "Validate";
            // 
            // tpgWalkmeshes
            // 
            this.tpgWalkmeshes.Controls.Add(this.lvwWalkmeshes);
            this.tpgWalkmeshes.Controls.Add(this.tlsWalkmeshes);
            this.tpgWalkmeshes.Location = new System.Drawing.Point(4, 22);
            this.tpgWalkmeshes.Name = "tpgWalkmeshes";
            this.tpgWalkmeshes.Padding = new System.Windows.Forms.Padding(3);
            this.tpgWalkmeshes.Size = new System.Drawing.Size(178, 42);
            this.tpgWalkmeshes.TabIndex = 1;
            this.tpgWalkmeshes.Text = "Walkmeshes";
            this.tpgWalkmeshes.UseVisualStyleBackColor = true;
            // 
            // lvwWalkmeshes
            // 
            this.lvwWalkmeshes.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colWalkmeshName,
            this.colWalkmeshType,
            this.colWalkmeshVertices,
            this.colWalkmeshFaces,
            this.colWalkmeshStatus});
            this.lvwWalkmeshes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwWalkmeshes.FullRowSelect = true;
            this.lvwWalkmeshes.GridLines = true;
            this.lvwWalkmeshes.HideSelection = false;
            this.lvwWalkmeshes.Location = new System.Drawing.Point(3, 28);
            this.lvwWalkmeshes.MultiSelect = false;
            this.lvwWalkmeshes.Name = "lvwWalkmeshes";
            this.lvwWalkmeshes.Size = new System.Drawing.Size(172, 11);
            this.lvwWalkmeshes.TabIndex = 1;
            this.lvwWalkmeshes.UseCompatibleStateImageBehavior = false;
            this.lvwWalkmeshes.View = System.Windows.Forms.View.Details;
            // 
            // colWalkmeshName
            // 
            this.colWalkmeshName.Text = "Walkmesh";
            this.colWalkmeshName.Width = 200;
            // 
            // colWalkmeshType
            // 
            this.colWalkmeshType.Text = "Type";
            this.colWalkmeshType.Width = 80;
            // 
            // colWalkmeshVertices
            // 
            this.colWalkmeshVertices.Text = "Vertices";
            this.colWalkmeshVertices.Width = 90;
            // 
            // colWalkmeshFaces
            // 
            this.colWalkmeshFaces.Text = "Faces";
            this.colWalkmeshFaces.Width = 90;
            // 
            // colWalkmeshStatus
            // 
            this.colWalkmeshStatus.Text = "Status";
            this.colWalkmeshStatus.Width = 150;
            // 
            // tlsWalkmeshes
            // 
            this.tlsWalkmeshes.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsWalkmeshes.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbOpenWalkmesh,
            this.tsbImportWalkmesh,
            this.tsbLocateWalkmesh,
            this.tsbValidateWalkmeshes});
            this.tlsWalkmeshes.Location = new System.Drawing.Point(3, 3);
            this.tlsWalkmeshes.Name = "tlsWalkmeshes";
            this.tlsWalkmeshes.Size = new System.Drawing.Size(172, 25);
            this.tlsWalkmeshes.TabIndex = 0;
            // 
            // tsbOpenWalkmesh
            // 
            this.tsbOpenWalkmesh.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbOpenWalkmesh.Name = "tsbOpenWalkmesh";
            this.tsbOpenWalkmesh.Size = new System.Drawing.Size(132, 22);
            this.tsbOpenWalkmesh.Text = "Open Walkmesh Editor";
            // 
            // tsbImportWalkmesh
            // 
            this.tsbImportWalkmesh.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbImportWalkmesh.Name = "tsbImportWalkmesh";
            this.tsbImportWalkmesh.Size = new System.Drawing.Size(47, 19);
            this.tsbImportWalkmesh.Text = "Import";
            // 
            // tsbLocateWalkmesh
            // 
            this.tsbLocateWalkmesh.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbLocateWalkmesh.Name = "tsbLocateWalkmesh";
            this.tsbLocateWalkmesh.Size = new System.Drawing.Size(46, 19);
            this.tsbLocateWalkmesh.Text = "Locate";
            // 
            // tsbValidateWalkmeshes
            // 
            this.tsbValidateWalkmeshes.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbValidateWalkmeshes.Name = "tsbValidateWalkmeshes";
            this.tsbValidateWalkmeshes.Size = new System.Drawing.Size(52, 19);
            this.tsbValidateWalkmeshes.Text = "Validate";
            // 
            // tabProperties
            // 
            this.tabProperties.Controls.Add(this.tpgSelection);
            this.tabProperties.Controls.Add(this.tpgTransform);
            this.tabProperties.Controls.Add(this.tpgResource);
            this.tabProperties.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabProperties.Location = new System.Drawing.Point(0, 24);
            this.tabProperties.Name = "tabProperties";
            this.tabProperties.SelectedIndex = 0;
            this.tabProperties.Size = new System.Drawing.Size(283, 366);
            this.tabProperties.TabIndex = 0;
            // 
            // tpgSelection
            // 
            this.tpgSelection.Controls.Add(this.prgSelection);
            this.tpgSelection.Location = new System.Drawing.Point(4, 22);
            this.tpgSelection.Name = "tpgSelection";
            this.tpgSelection.Size = new System.Drawing.Size(275, 340);
            this.tpgSelection.TabIndex = 0;
            this.tpgSelection.Text = "Selection";
            this.tpgSelection.UseVisualStyleBackColor = true;
            // 
            // prgSelection
            // 
            this.prgSelection.Dock = System.Windows.Forms.DockStyle.Fill;
            this.prgSelection.Location = new System.Drawing.Point(0, 0);
            this.prgSelection.Name = "prgSelection";
            this.prgSelection.PropertySort = System.Windows.Forms.PropertySort.Categorized;
            this.prgSelection.Size = new System.Drawing.Size(275, 340);
            this.prgSelection.TabIndex = 0;
            // 
            // tpgTransform
            // 
            this.tpgTransform.AutoScroll = true;
            this.tpgTransform.Controls.Add(this.grpPosition);
            this.tpgTransform.Controls.Add(this.grpOrientation);
            this.tpgTransform.Controls.Add(this.grpSnapping);
            this.tpgTransform.Controls.Add(this.btnApplyTransform);
            this.tpgTransform.Controls.Add(this.btnResetTransform);
            this.tpgTransform.Location = new System.Drawing.Point(4, 22);
            this.tpgTransform.Name = "tpgTransform";
            this.tpgTransform.Padding = new System.Windows.Forms.Padding(3);
            this.tpgTransform.Size = new System.Drawing.Size(286, 340);
            this.tpgTransform.TabIndex = 1;
            this.tpgTransform.Text = "Transform";
            this.tpgTransform.UseVisualStyleBackColor = true;
            // 
            // grpPosition
            // 
            this.grpPosition.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpPosition.Controls.Add(this.lblPositionX);
            this.grpPosition.Controls.Add(this.nudPositionX);
            this.grpPosition.Controls.Add(this.lblPositionY);
            this.grpPosition.Controls.Add(this.nudPositionY);
            this.grpPosition.Controls.Add(this.lblPositionZ);
            this.grpPosition.Controls.Add(this.nudPositionZ);
            this.grpPosition.Location = new System.Drawing.Point(6, 6);
            this.grpPosition.Name = "grpPosition";
            this.grpPosition.Size = new System.Drawing.Size(257, 112);
            this.grpPosition.TabIndex = 0;
            this.grpPosition.TabStop = false;
            this.grpPosition.Text = "Position";
            // 
            // lblPositionX
            // 
            this.lblPositionX.AutoSize = true;
            this.lblPositionX.Location = new System.Drawing.Point(12, 25);
            this.lblPositionX.Name = "lblPositionX";
            this.lblPositionX.Size = new System.Drawing.Size(17, 13);
            this.lblPositionX.TabIndex = 0;
            this.lblPositionX.Text = "X:";
            // 
            // nudPositionX
            // 
            this.nudPositionX.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.nudPositionX.DecimalPlaces = 4;
            this.nudPositionX.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.nudPositionX.Location = new System.Drawing.Point(65, 21);
            this.nudPositionX.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nudPositionX.Minimum = new decimal(new int[] {
            1000000,
            0,
            0,
            -2147483648});
            this.nudPositionX.Name = "nudPositionX";
            this.nudPositionX.Size = new System.Drawing.Size(180, 20);
            this.nudPositionX.TabIndex = 0;
            // 
            // lblPositionY
            // 
            this.lblPositionY.AutoSize = true;
            this.lblPositionY.Location = new System.Drawing.Point(12, 53);
            this.lblPositionY.Name = "lblPositionY";
            this.lblPositionY.Size = new System.Drawing.Size(17, 13);
            this.lblPositionY.TabIndex = 1;
            this.lblPositionY.Text = "Y:";
            // 
            // nudPositionY
            // 
            this.nudPositionY.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.nudPositionY.DecimalPlaces = 4;
            this.nudPositionY.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.nudPositionY.Location = new System.Drawing.Point(65, 49);
            this.nudPositionY.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nudPositionY.Minimum = new decimal(new int[] {
            1000000,
            0,
            0,
            -2147483648});
            this.nudPositionY.Name = "nudPositionY";
            this.nudPositionY.Size = new System.Drawing.Size(180, 20);
            this.nudPositionY.TabIndex = 1;
            // 
            // lblPositionZ
            // 
            this.lblPositionZ.AutoSize = true;
            this.lblPositionZ.Location = new System.Drawing.Point(12, 81);
            this.lblPositionZ.Name = "lblPositionZ";
            this.lblPositionZ.Size = new System.Drawing.Size(17, 13);
            this.lblPositionZ.TabIndex = 2;
            this.lblPositionZ.Text = "Z:";
            // 
            // nudPositionZ
            // 
            this.nudPositionZ.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.nudPositionZ.DecimalPlaces = 4;
            this.nudPositionZ.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.nudPositionZ.Location = new System.Drawing.Point(65, 77);
            this.nudPositionZ.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nudPositionZ.Minimum = new decimal(new int[] {
            1000000,
            0,
            0,
            -2147483648});
            this.nudPositionZ.Name = "nudPositionZ";
            this.nudPositionZ.Size = new System.Drawing.Size(180, 20);
            this.nudPositionZ.TabIndex = 2;
            // 
            // grpOrientation
            // 
            this.grpOrientation.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpOrientation.Controls.Add(this.lblBearing);
            this.grpOrientation.Controls.Add(this.nudBearing);
            this.grpOrientation.Location = new System.Drawing.Point(6, 126);
            this.grpOrientation.Name = "grpOrientation";
            this.grpOrientation.Size = new System.Drawing.Size(257, 60);
            this.grpOrientation.TabIndex = 1;
            this.grpOrientation.TabStop = false;
            this.grpOrientation.Text = "Orientation";
            // 
            // lblBearing
            // 
            this.lblBearing.AutoSize = true;
            this.lblBearing.Location = new System.Drawing.Point(12, 26);
            this.lblBearing.Name = "lblBearing";
            this.lblBearing.Size = new System.Drawing.Size(73, 13);
            this.lblBearing.TabIndex = 0;
            this.lblBearing.Text = "Bearing (deg):";
            // 
            // nudBearing
            // 
            this.nudBearing.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.nudBearing.DecimalPlaces = 3;
            this.nudBearing.Location = new System.Drawing.Point(100, 22);
            this.nudBearing.Maximum = new decimal(new int[] {
            360,
            0,
            0,
            0});
            this.nudBearing.Name = "nudBearing";
            this.nudBearing.Size = new System.Drawing.Size(145, 20);
            this.nudBearing.TabIndex = 0;
            this.ttpArea.SetToolTip(this.nudBearing, "Editor representation of object orientation in degrees.");
            // 
            // grpSnapping
            // 
            this.grpSnapping.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpSnapping.Controls.Add(this.chkSnapToGrid);
            this.grpSnapping.Controls.Add(this.chkSnapToWalkmesh);
            this.grpSnapping.Controls.Add(this.chkSnapRotation);
            this.grpSnapping.Controls.Add(this.lblGridSize);
            this.grpSnapping.Controls.Add(this.nudGridSize);
            this.grpSnapping.Controls.Add(this.lblRotationStep);
            this.grpSnapping.Controls.Add(this.nudRotationStep);
            this.grpSnapping.Location = new System.Drawing.Point(6, 194);
            this.grpSnapping.Name = "grpSnapping";
            this.grpSnapping.Size = new System.Drawing.Size(257, 150);
            this.grpSnapping.TabIndex = 2;
            this.grpSnapping.TabStop = false;
            this.grpSnapping.Text = "Transform Snapping";
            // 
            // chkSnapToGrid
            // 
            this.chkSnapToGrid.AutoSize = true;
            this.chkSnapToGrid.Location = new System.Drawing.Point(12, 22);
            this.chkSnapToGrid.Name = "chkSnapToGrid";
            this.chkSnapToGrid.Size = new System.Drawing.Size(83, 17);
            this.chkSnapToGrid.TabIndex = 0;
            this.chkSnapToGrid.Text = "Snap to grid";
            this.chkSnapToGrid.UseVisualStyleBackColor = true;
            // 
            // chkSnapToWalkmesh
            // 
            this.chkSnapToWalkmesh.AutoSize = true;
            this.chkSnapToWalkmesh.Location = new System.Drawing.Point(12, 45);
            this.chkSnapToWalkmesh.Name = "chkSnapToWalkmesh";
            this.chkSnapToWalkmesh.Size = new System.Drawing.Size(113, 17);
            this.chkSnapToWalkmesh.TabIndex = 1;
            this.chkSnapToWalkmesh.Text = "Snap to walkmesh";
            this.ttpArea.SetToolTip(this.chkSnapToWalkmesh, "Constrain supported object placement to walkmesh geometry.");
            this.chkSnapToWalkmesh.UseVisualStyleBackColor = true;
            // 
            // chkSnapRotation
            // 
            this.chkSnapRotation.AutoSize = true;
            this.chkSnapRotation.Location = new System.Drawing.Point(12, 68);
            this.chkSnapRotation.Name = "chkSnapRotation";
            this.chkSnapRotation.Size = new System.Drawing.Size(89, 17);
            this.chkSnapRotation.TabIndex = 2;
            this.chkSnapRotation.Text = "Snap rotation";
            this.chkSnapRotation.UseVisualStyleBackColor = true;
            // 
            // lblGridSize
            // 
            this.lblGridSize.AutoSize = true;
            this.lblGridSize.Location = new System.Drawing.Point(12, 98);
            this.lblGridSize.Name = "lblGridSize";
            this.lblGridSize.Size = new System.Drawing.Size(52, 13);
            this.lblGridSize.TabIndex = 3;
            this.lblGridSize.Text = "Grid Size:";
            // 
            // nudGridSize
            // 
            this.nudGridSize.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.nudGridSize.DecimalPlaces = 3;
            this.nudGridSize.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.nudGridSize.Location = new System.Drawing.Point(110, 94);
            this.nudGridSize.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudGridSize.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            196608});
            this.nudGridSize.Name = "nudGridSize";
            this.nudGridSize.Size = new System.Drawing.Size(135, 20);
            this.nudGridSize.TabIndex = 3;
            this.ttpArea.SetToolTip(this.nudGridSize, "Editor translation snapping interval in game units.");
            this.nudGridSize.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblRotationStep
            // 
            this.lblRotationStep.AutoSize = true;
            this.lblRotationStep.Location = new System.Drawing.Point(12, 125);
            this.lblRotationStep.Name = "lblRotationStep";
            this.lblRotationStep.Size = new System.Drawing.Size(75, 13);
            this.lblRotationStep.TabIndex = 4;
            this.lblRotationStep.Text = "Rotation Step:";
            // 
            // nudRotationStep
            // 
            this.nudRotationStep.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.nudRotationStep.DecimalPlaces = 2;
            this.nudRotationStep.Location = new System.Drawing.Point(110, 121);
            this.nudRotationStep.Maximum = new decimal(new int[] {
            360,
            0,
            0,
            0});
            this.nudRotationStep.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.nudRotationStep.Name = "nudRotationStep";
            this.nudRotationStep.Size = new System.Drawing.Size(135, 20);
            this.nudRotationStep.TabIndex = 4;
            this.ttpArea.SetToolTip(this.nudRotationStep, "Editor rotation snapping interval in degrees.");
            this.nudRotationStep.Value = new decimal(new int[] {
            15,
            0,
            0,
            0});
            // 
            // btnApplyTransform
            // 
            this.btnApplyTransform.Location = new System.Drawing.Point(6, 352);
            this.btnApplyTransform.Name = "btnApplyTransform";
            this.btnApplyTransform.Size = new System.Drawing.Size(100, 28);
            this.btnApplyTransform.TabIndex = 3;
            this.btnApplyTransform.Text = "Apply";
            this.btnApplyTransform.UseVisualStyleBackColor = true;
            // 
            // btnResetTransform
            // 
            this.btnResetTransform.Location = new System.Drawing.Point(114, 352);
            this.btnResetTransform.Name = "btnResetTransform";
            this.btnResetTransform.Size = new System.Drawing.Size(100, 28);
            this.btnResetTransform.TabIndex = 4;
            this.btnResetTransform.Text = "Reset";
            this.btnResetTransform.UseVisualStyleBackColor = true;
            // 
            // tpgResource
            // 
            this.tpgResource.Controls.Add(this.prgResource);
            this.tpgResource.Location = new System.Drawing.Point(4, 22);
            this.tpgResource.Name = "tpgResource";
            this.tpgResource.Size = new System.Drawing.Size(286, 340);
            this.tpgResource.TabIndex = 2;
            this.tpgResource.Text = "Resource";
            this.tpgResource.UseVisualStyleBackColor = true;
            // 
            // prgResource
            // 
            this.prgResource.Dock = System.Windows.Forms.DockStyle.Fill;
            this.prgResource.Location = new System.Drawing.Point(0, 0);
            this.prgResource.Name = "prgResource";
            this.prgResource.PropertySort = System.Windows.Forms.PropertySort.Categorized;
            this.prgResource.Size = new System.Drawing.Size(286, 340);
            this.prgResource.TabIndex = 0;
            // 
            // lblProperties
            // 
            this.lblProperties.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblProperties.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblProperties.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblProperties.Location = new System.Drawing.Point(0, 0);
            this.lblProperties.Name = "lblProperties";
            this.lblProperties.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lblProperties.Size = new System.Drawing.Size(283, 24);
            this.lblProperties.TabIndex = 1;
            this.lblProperties.Text = "Properties";
            this.lblProperties.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tabDiagnostics
            // 
            this.tabDiagnostics.Controls.Add(this.tpgOutput);
            this.tabDiagnostics.Controls.Add(this.tpgValidation);
            this.tabDiagnostics.Controls.Add(this.tpgDependencies);
            this.tabDiagnostics.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabDiagnostics.Location = new System.Drawing.Point(0, 0);
            this.tabDiagnostics.Name = "tabDiagnostics";
            this.tabDiagnostics.SelectedIndex = 0;
            this.tabDiagnostics.Size = new System.Drawing.Size(1209, 119);
            this.tabDiagnostics.TabIndex = 0;
            // 
            // tpgOutput
            // 
            this.tpgOutput.Controls.Add(this.rtbOutput);
            this.tpgOutput.Controls.Add(this.tlsOutput);
            this.tpgOutput.Location = new System.Drawing.Point(4, 22);
            this.tpgOutput.Name = "tpgOutput";
            this.tpgOutput.Padding = new System.Windows.Forms.Padding(3);
            this.tpgOutput.Size = new System.Drawing.Size(1201, 93);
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
            this.rtbOutput.Size = new System.Drawing.Size(1195, 62);
            this.rtbOutput.TabIndex = 1;
            this.rtbOutput.Text = "Odyssey Area Editor - Ready.\nNo area loaded.";
            this.rtbOutput.WordWrap = false;
            // 
            // tlsOutput
            // 
            this.tlsOutput.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsOutput.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbClearOutput,
            this.tsbSaveOutput});
            this.tlsOutput.Location = new System.Drawing.Point(3, 3);
            this.tlsOutput.Name = "tlsOutput";
            this.tlsOutput.Size = new System.Drawing.Size(1195, 25);
            this.tlsOutput.TabIndex = 0;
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
            // tpgValidation
            // 
            this.tpgValidation.Controls.Add(this.lvwValidation);
            this.tpgValidation.Controls.Add(this.tlsValidation);
            this.tpgValidation.Location = new System.Drawing.Point(4, 22);
            this.tpgValidation.Name = "tpgValidation";
            this.tpgValidation.Padding = new System.Windows.Forms.Padding(3);
            this.tpgValidation.Size = new System.Drawing.Size(1248, 93);
            this.tpgValidation.TabIndex = 1;
            this.tpgValidation.Text = "Validation Results";
            this.tpgValidation.UseVisualStyleBackColor = true;
            // 
            // lvwValidation
            // 
            this.lvwValidation.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colValidationSeverity,
            this.colValidationCode,
            this.colValidationResource,
            this.colValidationDescription});
            this.lvwValidation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwValidation.FullRowSelect = true;
            this.lvwValidation.GridLines = true;
            this.lvwValidation.HideSelection = false;
            this.lvwValidation.Location = new System.Drawing.Point(3, 28);
            this.lvwValidation.Name = "lvwValidation";
            this.lvwValidation.ShowItemToolTips = true;
            this.lvwValidation.Size = new System.Drawing.Size(1242, 62);
            this.lvwValidation.TabIndex = 1;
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
            // colValidationResource
            // 
            this.colValidationResource.Text = "Resource";
            this.colValidationResource.Width = 200;
            // 
            // colValidationDescription
            // 
            this.colValidationDescription.Text = "Description";
            this.colValidationDescription.Width = 800;
            // 
            // tlsValidation
            // 
            this.tlsValidation.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsValidation.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbShowErrors,
            this.tsbShowWarnings,
            this.tsbShowMessages,
            this.tsbClearValidation});
            this.tlsValidation.Location = new System.Drawing.Point(3, 3);
            this.tlsValidation.Name = "tlsValidation";
            this.tlsValidation.Size = new System.Drawing.Size(1242, 25);
            this.tlsValidation.TabIndex = 0;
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
            // tsbClearValidation
            // 
            this.tsbClearValidation.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbClearValidation.Name = "tsbClearValidation";
            this.tsbClearValidation.Size = new System.Drawing.Size(38, 22);
            this.tsbClearValidation.Text = "Clear";
            // 
            // tpgDependencies
            // 
            this.tpgDependencies.Controls.Add(this.lvwDependencies);
            this.tpgDependencies.Location = new System.Drawing.Point(4, 22);
            this.tpgDependencies.Name = "tpgDependencies";
            this.tpgDependencies.Padding = new System.Windows.Forms.Padding(3);
            this.tpgDependencies.Size = new System.Drawing.Size(1248, 93);
            this.tpgDependencies.TabIndex = 2;
            this.tpgDependencies.Text = "Dependencies";
            this.tpgDependencies.UseVisualStyleBackColor = true;
            // 
            // lvwDependencies
            // 
            this.lvwDependencies.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colDependencyName,
            this.colDependencyType,
            this.colDependencySource,
            this.colDependencyStatus});
            this.lvwDependencies.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwDependencies.FullRowSelect = true;
            this.lvwDependencies.GridLines = true;
            this.lvwDependencies.HideSelection = false;
            this.lvwDependencies.Location = new System.Drawing.Point(3, 3);
            this.lvwDependencies.Name = "lvwDependencies";
            this.lvwDependencies.Size = new System.Drawing.Size(1242, 87);
            this.lvwDependencies.TabIndex = 0;
            this.lvwDependencies.UseCompatibleStateImageBehavior = false;
            this.lvwDependencies.View = System.Windows.Forms.View.Details;
            // 
            // colDependencyName
            // 
            this.colDependencyName.Text = "Dependency";
            this.colDependencyName.Width = 200;
            // 
            // colDependencyType
            // 
            this.colDependencyType.Text = "Type";
            this.colDependencyType.Width = 100;
            // 
            // colDependencySource
            // 
            this.colDependencySource.Text = "Resolved Source";
            this.colDependencySource.Width = 650;
            // 
            // colDependencyStatus
            // 
            this.colDependencyStatus.Text = "Status";
            this.colDependencyStatus.Width = 180;
            // 
            // stsArea
            // 
            this.stsArea.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.stlStatus,
            this.stlRoomCount,
            this.stlObjectCount,
            this.stlSelectedCount,
            this.stlErrors,
            this.stlWarnings,
            this.stlModified,
            this.stpAreaProgress});
            this.stsArea.Location = new System.Drawing.Point(0, 698);
            this.stsArea.Name = "stsArea";
            this.stsArea.Size = new System.Drawing.Size(1233, 22);
            this.stsArea.TabIndex = 4;
            // 
            // stlStatus
            // 
            this.stlStatus.Name = "stlStatus";
            this.stlStatus.Size = new System.Drawing.Size(700, 17);
            this.stlStatus.Spring = true;
            this.stlStatus.Text = "Ready";
            this.stlStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // stlRoomCount
            // 
            this.stlRoomCount.Name = "stlRoomCount";
            this.stlRoomCount.Size = new System.Drawing.Size(56, 17);
            this.stlRoomCount.Text = "Rooms: 0";
            // 
            // stlObjectCount
            // 
            this.stlObjectCount.Name = "stlObjectCount";
            this.stlObjectCount.Size = new System.Drawing.Size(59, 17);
            this.stlObjectCount.Text = "Objects: 0";
            // 
            // stlSelectedCount
            // 
            this.stlSelectedCount.Name = "stlSelectedCount";
            this.stlSelectedCount.Size = new System.Drawing.Size(63, 17);
            this.stlSelectedCount.Text = "Selected: 0";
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
            // stpAreaProgress
            // 
            this.stpAreaProgress.Name = "stpAreaProgress";
            this.stpAreaProgress.Size = new System.Drawing.Size(150, 16);
            // 
            // ttpArea
            // 
            this.ttpArea.AutoPopDelay = 5000;
            this.ttpArea.InitialDelay = 500;
            this.ttpArea.ReshowDelay = 100;
            this.ttpArea.ShowAlways = true;
            // 
            // erpArea
            // 
            this.erpArea.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.erpArea.ContainerControl = this;
            // 
            // OdysseyAreaEditorForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1233, 720);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.tlsArea);
            this.Controls.Add(this.grpAreaInformation);
            this.Controls.Add(this.spcMain);
            this.Controls.Add(this.stsArea);
            this.MinimumSize = new System.Drawing.Size(1100, 660);
            this.Name = "OdysseyAreaEditorForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Odyssey Desktop - Area Editor";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.tlsArea.ResumeLayout(false);
            this.tlsArea.PerformLayout();
            this.grpAreaInformation.ResumeLayout(false);
            this.grpAreaInformation.PerformLayout();
            this.spcMain.Panel1.ResumeLayout(false);
            this.spcMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcMain)).EndInit();
            this.spcMain.ResumeLayout(false);
            this.spcExplorer.Panel1.ResumeLayout(false);
            this.spcExplorer.Panel1.PerformLayout();
            this.spcExplorer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcExplorer)).EndInit();
            this.spcExplorer.ResumeLayout(false);
            this.cmsExplorer.ResumeLayout(false);
            this.tlsExplorer.ResumeLayout(false);
            this.tlsExplorer.PerformLayout();
            this.pnlExplorerFilter.ResumeLayout(false);
            this.pnlExplorerFilter.PerformLayout();
            this.spcWorkspace.Panel1.ResumeLayout(false);
            this.spcWorkspace.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcWorkspace)).EndInit();
            this.spcWorkspace.ResumeLayout(false);
            this.tabArea.ResumeLayout(false);
            this.tpgViewport.ResumeLayout(false);
            this.tpgViewport.PerformLayout();
            this.pnlViewport.ResumeLayout(false);
            this.cmsViewport.ResumeLayout(false);
            this.stsViewport.ResumeLayout(false);
            this.stsViewport.PerformLayout();
            this.tlsViewport.ResumeLayout(false);
            this.tlsViewport.PerformLayout();
            this.tpgGeneral.ResumeLayout(false);
            this.grpIdentity.ResumeLayout(false);
            this.grpIdentity.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudNameStrRef)).EndInit();
            this.grpAreaSettings.ResumeLayout(false);
            this.grpAreaSettings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCameraStyle)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStealthXP)).EndInit();
            this.grpAreaResources.ResumeLayout(false);
            this.grpAreaResources.PerformLayout();
            this.tpgEnvironment.ResumeLayout(false);
            this.grpEnvironment.ResumeLayout(false);
            this.grpLighting.ResumeLayout(false);
            this.grpLighting.PerformLayout();
            this.grpAudio.ResumeLayout(false);
            this.grpAudio.PerformLayout();
            this.tpgObjects.ResumeLayout(false);
            this.tpgObjects.PerformLayout();
            this.cmsObjects.ResumeLayout(false);
            this.tlsObjects.ResumeLayout(false);
            this.tlsObjects.PerformLayout();
            this.pnlObjectFilter.ResumeLayout(false);
            this.pnlObjectFilter.PerformLayout();
            this.tpgRooms.ResumeLayout(false);
            this.tpgRooms.PerformLayout();
            this.spcRooms.Panel1.ResumeLayout(false);
            this.spcRooms.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcRooms)).EndInit();
            this.spcRooms.ResumeLayout(false);
            this.pnlVisibilityActions.ResumeLayout(false);
            this.tlsRooms.ResumeLayout(false);
            this.tlsRooms.PerformLayout();
            this.tpgEvents.ResumeLayout(false);
            this.tpgEvents.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEvents)).EndInit();
            this.tlsEvents.ResumeLayout(false);
            this.tlsEvents.PerformLayout();
            this.tpgNavigation.ResumeLayout(false);
            this.tabNavigation.ResumeLayout(false);
            this.tpgPathfinding.ResumeLayout(false);
            this.tpgPathfinding.PerformLayout();
            this.tlsPathfinding.ResumeLayout(false);
            this.tlsPathfinding.PerformLayout();
            this.tpgWalkmeshes.ResumeLayout(false);
            this.tpgWalkmeshes.PerformLayout();
            this.tlsWalkmeshes.ResumeLayout(false);
            this.tlsWalkmeshes.PerformLayout();
            this.tabProperties.ResumeLayout(false);
            this.tpgSelection.ResumeLayout(false);
            this.tpgTransform.ResumeLayout(false);
            this.grpPosition.ResumeLayout(false);
            this.grpPosition.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPositionX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPositionY)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPositionZ)).EndInit();
            this.grpOrientation.ResumeLayout(false);
            this.grpOrientation.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudBearing)).EndInit();
            this.grpSnapping.ResumeLayout(false);
            this.grpSnapping.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudGridSize)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRotationStep)).EndInit();
            this.tpgResource.ResumeLayout(false);
            this.tabDiagnostics.ResumeLayout(false);
            this.tpgOutput.ResumeLayout(false);
            this.tpgOutput.PerformLayout();
            this.tlsOutput.ResumeLayout(false);
            this.tlsOutput.PerformLayout();
            this.tpgValidation.ResumeLayout(false);
            this.tpgValidation.PerformLayout();
            this.tlsValidation.ResumeLayout(false);
            this.tlsValidation.PerformLayout();
            this.tpgDependencies.ResumeLayout(false);
            this.stsArea.ResumeLayout(false);
            this.stsArea.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.erpArea)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;

        private System.Windows.Forms.ToolStrip tlsArea;
        private System.Windows.Forms.ToolStripButton tsbNew;
        private System.Windows.Forms.ToolStripButton tsbOpen;
        private System.Windows.Forms.ToolStripButton tsbSave;
        private System.Windows.Forms.ToolStripButton tsbSaveAs;
        private System.Windows.Forms.ToolStripSeparator tlsSeparator1;
        private System.Windows.Forms.ToolStripButton tsbAddObject;
        private System.Windows.Forms.ToolStripButton tsbRemoveObject;
        private System.Windows.Forms.ToolStripButton tsbDuplicateObject;
        private System.Windows.Forms.ToolStripSeparator tlsSeparator2;
        private System.Windows.Forms.ToolStripButton tsbUndo;
        private System.Windows.Forms.ToolStripButton tsbRedo;
        private System.Windows.Forms.ToolStripSeparator tlsSeparator3;
        private System.Windows.Forms.ToolStripButton tsbValidate;
        private System.Windows.Forms.ToolStripButton tsbRefresh;

        private System.Windows.Forms.GroupBox grpAreaInformation;
        private System.Windows.Forms.Label lblArea;
        private System.Windows.Forms.TextBox txtArea;
        private System.Windows.Forms.Label lblTargetGame;
        private System.Windows.Forms.ComboBox cboTargetGame;
        private System.Windows.Forms.Label lblModule;
        private System.Windows.Forms.TextBox txtModule;

        private System.Windows.Forms.SplitContainer spcMain;
        private System.Windows.Forms.SplitContainer spcExplorer;
        private System.Windows.Forms.SplitContainer spcWorkspace;

        private System.Windows.Forms.Label lblAreaExplorer;
        private System.Windows.Forms.Panel pnlExplorerFilter;
        private System.Windows.Forms.TextBox txtExplorerFilter;
        private System.Windows.Forms.Button btnClearExplorerFilter;

        private System.Windows.Forms.ToolStrip tlsExplorer;
        private System.Windows.Forms.ToolStripButton tsbExpandAll;
        private System.Windows.Forms.ToolStripButton tsbCollapseAll;
        private System.Windows.Forms.ToolStripButton tsbRefreshExplorer;

        private System.Windows.Forms.TreeView tvwArea;
        private System.Windows.Forms.TreeNode trnArea;
        private System.Windows.Forms.TreeNode trnConfiguration;
        private System.Windows.Forms.TreeNode trnRooms;
        private System.Windows.Forms.TreeNode trnCreatures;
        private System.Windows.Forms.TreeNode trnDoors;
        private System.Windows.Forms.TreeNode trnPlaceables;
        private System.Windows.Forms.TreeNode trnTriggers;
        private System.Windows.Forms.TreeNode trnEncounters;
        private System.Windows.Forms.TreeNode trnWaypoints;
        private System.Windows.Forms.TreeNode trnSounds;
        private System.Windows.Forms.TreeNode trnStores;
        private System.Windows.Forms.TreeNode trnCameras;
        private System.Windows.Forms.TreeNode trnPathfinding;
        private System.Windows.Forms.TreeNode trnWalkmeshes;

        private System.Windows.Forms.TabControl tabArea;
        private System.Windows.Forms.TabPage tpgViewport;
        private System.Windows.Forms.TabPage tpgGeneral;
        private System.Windows.Forms.TabPage tpgEnvironment;
        private System.Windows.Forms.TabPage tpgObjects;
        private System.Windows.Forms.TabPage tpgRooms;
        private System.Windows.Forms.TabPage tpgEvents;
        private System.Windows.Forms.TabPage tpgNavigation;

        private System.Windows.Forms.ToolStrip tlsViewport;
        private System.Windows.Forms.ToolStripComboBox cboViewportMode;
        private System.Windows.Forms.ToolStripSeparator tlsViewportSeparator1;
        private System.Windows.Forms.ToolStripButton tsbSelect;
        private System.Windows.Forms.ToolStripButton tsbMove;
        private System.Windows.Forms.ToolStripButton tsbRotate;
        private System.Windows.Forms.ToolStripSeparator tlsViewportSeparator2;
        private System.Windows.Forms.ToolStripButton tsbShowGrid;
        private System.Windows.Forms.ToolStripButton tsbShowWalkmesh;
        private System.Windows.Forms.ToolStripButton tsbShowObjects;
        private System.Windows.Forms.ToolStripButton tsbShowRooms;
        private System.Windows.Forms.ToolStripButton tsbShowPathfinding;
        private System.Windows.Forms.ToolStripSeparator tlsViewportSeparator3;
        private System.Windows.Forms.ToolStripButton tsbFrameSelected;
        private System.Windows.Forms.ToolStripButton tsbFrameAll;
        private System.Windows.Forms.ToolStripButton tsbResetCamera;

        private System.Windows.Forms.Panel pnlViewport;
        private System.Windows.Forms.Label lblViewportPlaceholder;

        private System.Windows.Forms.StatusStrip stsViewport;
        private System.Windows.Forms.ToolStripStatusLabel stlViewportMode;
        private System.Windows.Forms.ToolStripStatusLabel stlViewportCoordinates;
        private System.Windows.Forms.ToolStripStatusLabel stlViewportSelection;
        private System.Windows.Forms.ToolStripStatusLabel stlViewportRenderer;

        private System.Windows.Forms.GroupBox grpIdentity;
        private System.Windows.Forms.Label lblAreaName;
        private System.Windows.Forms.TextBox txtAreaName;
        private System.Windows.Forms.Label lblAreaTag;
        private System.Windows.Forms.TextBox txtAreaTag;
        private System.Windows.Forms.Label lblAreaResRef;
        private System.Windows.Forms.TextBox txtAreaResRef;
        private System.Windows.Forms.Label lblNameStrRef;
        private System.Windows.Forms.NumericUpDown nudNameStrRef;
        private System.Windows.Forms.Button btnResolveName;

        private System.Windows.Forms.GroupBox grpAreaSettings;
        private System.Windows.Forms.CheckBox chkUnescapable;
        private System.Windows.Forms.CheckBox chkDisableTransit;
        private System.Windows.Forms.CheckBox chkDisableMap;
        private System.Windows.Forms.Label lblCameraStyle;
        private System.Windows.Forms.NumericUpDown nudCameraStyle;
        private System.Windows.Forms.Label lblStealthXP;
        private System.Windows.Forms.NumericUpDown nudStealthXP;

        private System.Windows.Forms.GroupBox grpAreaResources;
        private System.Windows.Forms.Label lblAreaARE;
        private System.Windows.Forms.TextBox txtAreaARE;
        private System.Windows.Forms.Label lblAreaGIT;
        private System.Windows.Forms.TextBox txtAreaGIT;
        private System.Windows.Forms.Label lblAreaLYT;
        private System.Windows.Forms.TextBox txtAreaLYT;
        private System.Windows.Forms.Label lblAreaVIS;
        private System.Windows.Forms.TextBox txtAreaVIS;
        private System.Windows.Forms.Label lblAreaPTH;
        private System.Windows.Forms.TextBox txtAreaPTH;

        private System.Windows.Forms.GroupBox grpEnvironment;
        private System.Windows.Forms.PropertyGrid prgEnvironment;

        private System.Windows.Forms.GroupBox grpLighting;
        private System.Windows.Forms.Label lblAmbientColour;
        private System.Windows.Forms.Panel pnlAmbientColour;
        private System.Windows.Forms.Button btnAmbientColour;
        private System.Windows.Forms.Label lblDiffuseColour;
        private System.Windows.Forms.Panel pnlDiffuseColour;
        private System.Windows.Forms.Button btnDiffuseColour;
        private System.Windows.Forms.Label lblFogColour;
        private System.Windows.Forms.Panel pnlFogColour;
        private System.Windows.Forms.Button btnFogColour;
        private System.Windows.Forms.CheckBox chkEnableFog;
        private System.Windows.Forms.CheckBox chkEnableShadows;

        private System.Windows.Forms.GroupBox grpAudio;
        private System.Windows.Forms.Label lblAmbientSound;
        private System.Windows.Forms.ComboBox cboAmbientSound;
        private System.Windows.Forms.Label lblMusicDay;
        private System.Windows.Forms.ComboBox cboMusicDay;
        private System.Windows.Forms.Label lblMusicNight;
        private System.Windows.Forms.ComboBox cboMusicNight;
        private System.Windows.Forms.Label lblMusicBattle;
        private System.Windows.Forms.ComboBox cboMusicBattle;
        private System.Windows.Forms.Button btnPreviewAudio;
        private System.Windows.Forms.Button btnStopAudio;

        private System.Windows.Forms.Panel pnlObjectFilter;
        private System.Windows.Forms.Label lblObjectFilter;
        private System.Windows.Forms.TextBox txtObjectFilter;
        private System.Windows.Forms.ComboBox cboObjectType;
        private System.Windows.Forms.Button btnClearObjectFilter;

        private System.Windows.Forms.ToolStrip tlsObjects;
        private System.Windows.Forms.ToolStripButton tsbCreateInstance;
        private System.Windows.Forms.ToolStripButton tsbImportInstance;
        private System.Windows.Forms.ToolStripButton tsbEditInstance;
        private System.Windows.Forms.ToolStripButton tsbDeleteInstance;
        private System.Windows.Forms.ToolStripButton tsbDuplicateInstance;
        private System.Windows.Forms.ToolStripButton tsbLocateInstance;

        private System.Windows.Forms.ListView lvwObjects;
        private System.Windows.Forms.ColumnHeader colObjectName;
        private System.Windows.Forms.ColumnHeader colObjectType;
        private System.Windows.Forms.ColumnHeader colObjectTag;
        private System.Windows.Forms.ColumnHeader colObjectResRef;
        private System.Windows.Forms.ColumnHeader colObjectX;
        private System.Windows.Forms.ColumnHeader colObjectY;
        private System.Windows.Forms.ColumnHeader colObjectZ;
        private System.Windows.Forms.ColumnHeader colObjectStatus;

        private System.Windows.Forms.ToolStrip tlsRooms;
        private System.Windows.Forms.ToolStripButton tsbAddRoom;
        private System.Windows.Forms.ToolStripButton tsbRemoveRoom;
        private System.Windows.Forms.ToolStripButton tsbEditRoom;
        private System.Windows.Forms.ToolStripButton tsbLocateRoom;
        private System.Windows.Forms.ToolStripButton tsbImportLayout;
        private System.Windows.Forms.ToolStripButton tsbImportVisibility;
        private System.Windows.Forms.ToolStripButton tsbValidateRooms;

        private System.Windows.Forms.SplitContainer spcRooms;
        private System.Windows.Forms.ListView lvwRooms;
        private System.Windows.Forms.ColumnHeader colRoomName;
        private System.Windows.Forms.ColumnHeader colRoomX;
        private System.Windows.Forms.ColumnHeader colRoomY;
        private System.Windows.Forms.ColumnHeader colRoomZ;
        private System.Windows.Forms.ColumnHeader colRoomModel;
        private System.Windows.Forms.ColumnHeader colRoomWalkmesh;
        private System.Windows.Forms.ColumnHeader colRoomStatus;

        private System.Windows.Forms.Label lblRoomVisibility;
        private System.Windows.Forms.CheckedListBox clbVisibleRooms;
        private System.Windows.Forms.Panel pnlVisibilityActions;
        private System.Windows.Forms.Button btnCheckVisibleRooms;
        private System.Windows.Forms.Button btnClearVisibleRooms;

        private System.Windows.Forms.ToolStrip tlsEvents;
        private System.Windows.Forms.ToolStripButton tsbAssignScript;
        private System.Windows.Forms.ToolStripButton tsbCreateScript;
        private System.Windows.Forms.ToolStripButton tsbEditScript;
        private System.Windows.Forms.ToolStripButton tsbClearScript;
        private System.Windows.Forms.ToolStripButton tsbValidateScripts;

        private System.Windows.Forms.DataGridView dgvEvents;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEventName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEventField;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEventScript;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEventStatus;
        private System.Windows.Forms.RichTextBox rtbEventDescription;

        private System.Windows.Forms.TabControl tabNavigation;
        private System.Windows.Forms.TabPage tpgPathfinding;
        private System.Windows.Forms.TabPage tpgWalkmeshes;

        private System.Windows.Forms.ToolStrip tlsPathfinding;
        private System.Windows.Forms.ToolStripButton tsbAddPathPoint;
        private System.Windows.Forms.ToolStripButton tsbRemovePathPoint;
        private System.Windows.Forms.ToolStripButton tsbConnectPathPoints;
        private System.Windows.Forms.ToolStripButton tsbDisconnectPathPoints;
        private System.Windows.Forms.ToolStripButton tsbValidatePaths;

        private System.Windows.Forms.ListView lvwPathPoints;
        private System.Windows.Forms.ColumnHeader colPathPointID;
        private System.Windows.Forms.ColumnHeader colPathPointX;
        private System.Windows.Forms.ColumnHeader colPathPointY;
        private System.Windows.Forms.ColumnHeader colPathConnections;
        private System.Windows.Forms.ColumnHeader colPathStatus;

        private System.Windows.Forms.ToolStrip tlsWalkmeshes;
        private System.Windows.Forms.ToolStripButton tsbOpenWalkmesh;
        private System.Windows.Forms.ToolStripButton tsbImportWalkmesh;
        private System.Windows.Forms.ToolStripButton tsbLocateWalkmesh;
        private System.Windows.Forms.ToolStripButton tsbValidateWalkmeshes;

        private System.Windows.Forms.ListView lvwWalkmeshes;
        private System.Windows.Forms.ColumnHeader colWalkmeshName;
        private System.Windows.Forms.ColumnHeader colWalkmeshType;
        private System.Windows.Forms.ColumnHeader colWalkmeshVertices;
        private System.Windows.Forms.ColumnHeader colWalkmeshFaces;
        private System.Windows.Forms.ColumnHeader colWalkmeshStatus;

        private System.Windows.Forms.Label lblProperties;
        private System.Windows.Forms.TabControl tabProperties;
        private System.Windows.Forms.TabPage tpgSelection;
        private System.Windows.Forms.TabPage tpgTransform;
        private System.Windows.Forms.TabPage tpgResource;

        private System.Windows.Forms.PropertyGrid prgSelection;
        private System.Windows.Forms.PropertyGrid prgResource;

        private System.Windows.Forms.GroupBox grpPosition;
        private System.Windows.Forms.Label lblPositionX;
        private System.Windows.Forms.NumericUpDown nudPositionX;
        private System.Windows.Forms.Label lblPositionY;
        private System.Windows.Forms.NumericUpDown nudPositionY;
        private System.Windows.Forms.Label lblPositionZ;
        private System.Windows.Forms.NumericUpDown nudPositionZ;

        private System.Windows.Forms.GroupBox grpOrientation;
        private System.Windows.Forms.Label lblBearing;
        private System.Windows.Forms.NumericUpDown nudBearing;

        private System.Windows.Forms.GroupBox grpSnapping;
        private System.Windows.Forms.CheckBox chkSnapToGrid;
        private System.Windows.Forms.CheckBox chkSnapToWalkmesh;
        private System.Windows.Forms.CheckBox chkSnapRotation;
        private System.Windows.Forms.Label lblGridSize;
        private System.Windows.Forms.NumericUpDown nudGridSize;
        private System.Windows.Forms.Label lblRotationStep;
        private System.Windows.Forms.NumericUpDown nudRotationStep;

        private System.Windows.Forms.Button btnApplyTransform;
        private System.Windows.Forms.Button btnResetTransform;

        private System.Windows.Forms.TabControl tabDiagnostics;
        private System.Windows.Forms.TabPage tpgOutput;
        private System.Windows.Forms.TabPage tpgValidation;
        private System.Windows.Forms.TabPage tpgDependencies;

        private System.Windows.Forms.ToolStrip tlsOutput;
        private System.Windows.Forms.ToolStripButton tsbClearOutput;
        private System.Windows.Forms.ToolStripButton tsbSaveOutput;
        private System.Windows.Forms.RichTextBox rtbOutput;

        private System.Windows.Forms.ToolStrip tlsValidation;
        private System.Windows.Forms.ToolStripButton tsbShowErrors;
        private System.Windows.Forms.ToolStripButton tsbShowWarnings;
        private System.Windows.Forms.ToolStripButton tsbShowMessages;
        private System.Windows.Forms.ToolStripButton tsbClearValidation;

        private System.Windows.Forms.ListView lvwValidation;
        private System.Windows.Forms.ColumnHeader colValidationSeverity;
        private System.Windows.Forms.ColumnHeader colValidationCode;
        private System.Windows.Forms.ColumnHeader colValidationResource;
        private System.Windows.Forms.ColumnHeader colValidationDescription;

        private System.Windows.Forms.ListView lvwDependencies;
        private System.Windows.Forms.ColumnHeader colDependencyName;
        private System.Windows.Forms.ColumnHeader colDependencyType;
        private System.Windows.Forms.ColumnHeader colDependencySource;
        private System.Windows.Forms.ColumnHeader colDependencyStatus;

        private System.Windows.Forms.ContextMenuStrip cmsExplorer;
        private System.Windows.Forms.ToolStripMenuItem mnuExplorerOpen;
        private System.Windows.Forms.ToolStripMenuItem mnuExplorerAdd;
        private System.Windows.Forms.ToolStripMenuItem mnuExplorerRemove;
        private System.Windows.Forms.ToolStripSeparator mnuExplorerSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuExplorerLocate;
        private System.Windows.Forms.ToolStripMenuItem mnuExplorerRefresh;
        private System.Windows.Forms.ToolStripMenuItem mnuExplorerProperties;

        private System.Windows.Forms.ContextMenuStrip cmsObjects;
        private System.Windows.Forms.ToolStripMenuItem mnuObjectEdit;
        private System.Windows.Forms.ToolStripMenuItem mnuObjectDuplicate;
        private System.Windows.Forms.ToolStripMenuItem mnuObjectRemove;
        private System.Windows.Forms.ToolStripSeparator mnuObjectSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuObjectLocate;
        private System.Windows.Forms.ToolStripMenuItem mnuObjectOpenTemplate;
        private System.Windows.Forms.ToolStripMenuItem mnuObjectCopyResRef;
        private System.Windows.Forms.ToolStripMenuItem mnuObjectProperties;

        private System.Windows.Forms.ContextMenuStrip cmsViewport;
        private System.Windows.Forms.ToolStripMenuItem mnuViewportSelect;
        private System.Windows.Forms.ToolStripMenuItem mnuViewportMove;
        private System.Windows.Forms.ToolStripMenuItem mnuViewportRotate;
        private System.Windows.Forms.ToolStripSeparator mnuViewportSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuViewportFrameSelected;
        private System.Windows.Forms.ToolStripMenuItem mnuViewportFrameAll;
        private System.Windows.Forms.ToolStripMenuItem mnuViewportResetCamera;

        private System.Windows.Forms.StatusStrip stsArea;
        private System.Windows.Forms.ToolStripStatusLabel stlStatus;
        private System.Windows.Forms.ToolStripStatusLabel stlRoomCount;
        private System.Windows.Forms.ToolStripStatusLabel stlObjectCount;
        private System.Windows.Forms.ToolStripStatusLabel stlSelectedCount;
        private System.Windows.Forms.ToolStripStatusLabel stlErrors;
        private System.Windows.Forms.ToolStripStatusLabel stlWarnings;
        private System.Windows.Forms.ToolStripStatusLabel stlModified;
        private System.Windows.Forms.ToolStripProgressBar stpAreaProgress;

        private System.Windows.Forms.OpenFileDialog ofdArea;
        private System.Windows.Forms.OpenFileDialog ofdResources;
        private System.Windows.Forms.OpenFileDialog ofdLayout;
        private System.Windows.Forms.OpenFileDialog ofdVisibility;
        private System.Windows.Forms.OpenFileDialog ofdWalkmesh;
        private System.Windows.Forms.SaveFileDialog sfdArea;
        private System.Windows.Forms.SaveFileDialog sfdOutput;
        private System.Windows.Forms.FolderBrowserDialog fbdAreaDirectory;
        private System.Windows.Forms.ColorDialog cldEnvironment;

        private System.Windows.Forms.ToolTip ttpArea;
        private System.Windows.Forms.ErrorProvider erpArea;
        private System.ComponentModel.BackgroundWorker bgwAreaLoad;
        private System.ComponentModel.BackgroundWorker bgwAreaValidation;
    }
}