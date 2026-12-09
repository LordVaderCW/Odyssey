namespace OdysseyDesktop.Forms.EditorMenu
{
    partial class OdysseyDoorEditorForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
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
            this.tsbUndo = new System.Windows.Forms.ToolStripButton();
            this.tsbRedo = new System.Windows.Forms.ToolStripButton();
            this.tsbValidate = new System.Windows.Forms.ToolStripButton();
            this.tsbExport = new System.Windows.Forms.ToolStripButton();

            this.pnlResource = new System.Windows.Forms.Panel();
            this.lblResource = new System.Windows.Forms.Label();
            this.lblGame = new System.Windows.Forms.Label();
            this.cboGame = new System.Windows.Forms.ComboBox();

            this.spcMain = new System.Windows.Forms.SplitContainer();
            this.spcWorkspace = new System.Windows.Forms.SplitContainer();

            this.pnlPreview = new System.Windows.Forms.Panel();
            this.lblPreview = new System.Windows.Forms.Label();
            this.tlsPreview = new System.Windows.Forms.ToolStrip();
            this.tsbRefreshPreview = new System.Windows.Forms.ToolStripButton();
            this.tsbResetCamera = new System.Windows.Forms.ToolStripButton();

            this.tabEditor = new System.Windows.Forms.TabControl();
            this.tpgGeneral = new System.Windows.Forms.TabPage();
            this.tpgAppearance = new System.Windows.Forms.TabPage();
            this.tpgLocks = new System.Windows.Forms.TabPage();
            this.tpgTraps = new System.Windows.Forms.TabPage();
            this.tpgCombat = new System.Windows.Forms.TabPage();
            this.tpgScripts = new System.Windows.Forms.TabPage();
            this.tpgTransitions = new System.Windows.Forms.TabPage();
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
            this.lblFaction = new System.Windows.Forms.Label();
            this.cboFaction = new System.Windows.Forms.ComboBox();
            this.lblConversation = new System.Windows.Forms.Label();
            this.txtConversation = new System.Windows.Forms.TextBox();
            this.btnBrowseConversation = new System.Windows.Forms.Button();
            this.lblPalette = new System.Windows.Forms.Label();
            this.nudPalette = new System.Windows.Forms.NumericUpDown();

            this.grpFlags = new System.Windows.Forms.GroupBox();
            this.chkPlot = new System.Windows.Forms.CheckBox();
            this.chkStatic = new System.Windows.Forms.CheckBox();
            this.chkInterruptable = new System.Windows.Forms.CheckBox();

            this.grpAppearance = new System.Windows.Forms.GroupBox();
            this.lblGenericType = new System.Windows.Forms.Label();
            this.cboGenericType = new System.Windows.Forms.ComboBox();
            this.lblAppearance = new System.Windows.Forms.Label();
            this.cboAppearance = new System.Windows.Forms.ComboBox();
            this.lblAnimation = new System.Windows.Forms.Label();
            this.cboAnimation = new System.Windows.Forms.ComboBox();
            this.lblModel = new System.Windows.Forms.Label();
            this.txtModel = new System.Windows.Forms.TextBox();
            this.btnOpenModel = new System.Windows.Forms.Button();
            this.lblWalkmesh = new System.Windows.Forms.Label();
            this.txtWalkmesh = new System.Windows.Forms.TextBox();
            this.btnOpenWalkmesh = new System.Windows.Forms.Button();
            this.prgAppearance = new System.Windows.Forms.PropertyGrid();

            this.grpLocks = new System.Windows.Forms.GroupBox();
            this.chkLockable = new System.Windows.Forms.CheckBox();
            this.chkLocked = new System.Windows.Forms.CheckBox();
            this.chkKeyRequired = new System.Windows.Forms.CheckBox();
            this.chkAutoRemoveKey = new System.Windows.Forms.CheckBox();
            this.lblKeyName = new System.Windows.Forms.Label();
            this.txtKeyName = new System.Windows.Forms.TextBox();
            this.lblOpenLockDC = new System.Windows.Forms.Label();
            this.nudOpenLockDC = new System.Windows.Forms.NumericUpDown();
            this.lblCloseLockDC = new System.Windows.Forms.Label();
            this.nudCloseLockDC = new System.Windows.Forms.NumericUpDown();

            this.grpTraps = new System.Windows.Forms.GroupBox();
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

            this.grpCombat = new System.Windows.Forms.GroupBox();
            this.lblHitPoints = new System.Windows.Forms.Label();
            this.nudHitPoints = new System.Windows.Forms.NumericUpDown();
            this.lblCurrentHP = new System.Windows.Forms.Label();
            this.nudCurrentHP = new System.Windows.Forms.NumericUpDown();
            this.lblHardness = new System.Windows.Forms.Label();
            this.nudHardness = new System.Windows.Forms.NumericUpDown();
            this.lblFortitude = new System.Windows.Forms.Label();
            this.nudFortitude = new System.Windows.Forms.NumericUpDown();
            this.lblReflex = new System.Windows.Forms.Label();
            this.nudReflex = new System.Windows.Forms.NumericUpDown();
            this.lblWill = new System.Windows.Forms.Label();
            this.nudWill = new System.Windows.Forms.NumericUpDown();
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

            this.rtbTransitionInformation = new System.Windows.Forms.RichTextBox();
            this.lvwInstances = new System.Windows.Forms.ListView();
            this.colInstanceModule = new System.Windows.Forms.ColumnHeader();
            this.colInstanceArea = new System.Windows.Forms.ColumnHeader();
            this.colInstanceTag = new System.Windows.Forms.ColumnHeader();
            this.colInstanceDestination = new System.Windows.Forms.ColumnHeader();
            this.btnOpenArea = new System.Windows.Forms.Button();
            this.pnlTransitionActions = new System.Windows.Forms.Panel();

            this.pnlDescription = new System.Windows.Forms.Panel();
            this.lblDescriptionStrRef = new System.Windows.Forms.Label();
            this.txtDescriptionStrRef = new System.Windows.Forms.TextBox();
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
            this.colSeverity = new System.Windows.Forms.ColumnHeader();
            this.colCode = new System.Windows.Forms.ColumnHeader();
            this.colField = new System.Windows.Forms.ColumnHeader();
            this.colMessage = new System.Windows.Forms.ColumnHeader();

            this.lvwDependencies = new System.Windows.Forms.ListView();
            this.colDependency = new System.Windows.Forms.ColumnHeader();
            this.colDependencyType = new System.Windows.Forms.ColumnHeader();
            this.colDependencySource = new System.Windows.Forms.ColumnHeader();
            this.colDependencyStatus = new System.Windows.Forms.ColumnHeader();

            this.lvwHistory = new System.Windows.Forms.ListView();
            this.colHistoryTime = new System.Windows.Forms.ColumnHeader();
            this.colHistoryField = new System.Windows.Forms.ColumnHeader();
            this.colHistoryOld = new System.Windows.Forms.ColumnHeader();
            this.colHistoryNew = new System.Windows.Forms.ColumnHeader();

            this.rtbOutput = new System.Windows.Forms.RichTextBox();

            this.stsEditor = new System.Windows.Forms.StatusStrip();
            this.stlStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlScripts = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlErrors = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlModified = new System.Windows.Forms.ToolStripStatusLabel();
            this.stpProgress = new System.Windows.Forms.ToolStripProgressBar();

            this.ofdDoor = new System.Windows.Forms.OpenFileDialog();
            this.sfdDoor = new System.Windows.Forms.SaveFileDialog();
            this.ofdConversation = new System.Windows.Forms.OpenFileDialog();
            this.ofdScript = new System.Windows.Forms.OpenFileDialog();
            this.sfdExport = new System.Windows.Forms.SaveFileDialog();

            this.ttpEditor = new System.Windows.Forms.ToolTip(this.components);
            this.erpEditor = new System.Windows.Forms.ErrorProvider(this.components);

            this.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlResource.SuspendLayout();
            this.tlsEditor.SuspendLayout();
            this.tlsPreview.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.spcMain)).BeginInit();
            this.spcMain.Panel1.SuspendLayout();
            this.spcMain.Panel2.SuspendLayout();
            this.spcMain.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.spcWorkspace)).BeginInit();
            this.spcWorkspace.Panel1.SuspendLayout();
            this.spcWorkspace.Panel2.SuspendLayout();
            this.spcWorkspace.SuspendLayout();

            this.pnlPreview.SuspendLayout();
            this.tabEditor.SuspendLayout();
            this.grpIdentity.SuspendLayout();
            this.grpFlags.SuspendLayout();
            this.grpAppearance.SuspendLayout();
            this.grpLocks.SuspendLayout();
            this.grpTraps.SuspendLayout();
            this.grpCombat.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.nudPalette)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudOpenLockDC)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCloseLockDC)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTrapDetectDC)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTrapDisarmDC)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudHitPoints)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCurrentHP)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudHardness)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFortitude)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudReflex)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudWill)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvScripts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.erpEditor)).BeginInit();

            this.tlsScripts.SuspendLayout();
            this.tabDiagnostics.SuspendLayout();
            this.stsEditor.SuspendLayout();

            //
            // pnlHeader
            //
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1280, 65);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSubtitle);

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font(
                "Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(35, 52, 75);
            this.lblTitle.Location = new System.Drawing.Point(12, 6);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Door Editor";

            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblSubtitle.Location = new System.Drawing.Point(15, 40);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Text =
                "Configure door templates, appearance, locks, traps and event scripts.";

            //
            // tlsEditor
            //
            this.tlsEditor.GripStyle =
                System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsEditor.Name = "tlsEditor";
            this.tlsEditor.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[]
                {
                    this.tsbNew,
                    this.tsbOpen,
                    this.tsbSave,
                    this.tsbSaveAs,
                    this.tsbUndo,
                    this.tsbRedo,
                    this.tsbValidate,
                    this.tsbExport
                });

            this.tsbNew.Name = "tsbNew";
            this.tsbNew.Text = "New";
            this.tsbOpen.Name = "tsbOpen";
            this.tsbOpen.Text = "Open";
            this.tsbSave.Name = "tsbSave";
            this.tsbSave.Text = "Save";
            this.tsbSaveAs.Name = "tsbSaveAs";
            this.tsbSaveAs.Text = "Save As";
            this.tsbUndo.Name = "tsbUndo";
            this.tsbUndo.Text = "Undo";
            this.tsbRedo.Name = "tsbRedo";
            this.tsbRedo.Text = "Redo";
            this.tsbValidate.Name = "tsbValidate";
            this.tsbValidate.Text = "Validate";
            this.tsbExport.Name = "tsbExport";
            this.tsbExport.Text = "Export";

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
            this.pnlResource.Location = new System.Drawing.Point(8, 100);
            this.pnlResource.Name = "pnlResource";
            this.pnlResource.Size = new System.Drawing.Size(1264, 40);

            this.pnlResource.Controls.Add(this.lblResource);
            this.pnlResource.Controls.Add(this.lblGame);
            this.pnlResource.Controls.Add(this.cboGame);

            this.lblResource.Location = new System.Drawing.Point(10, 11);
            this.lblResource.Size = new System.Drawing.Size(420, 18);
            this.lblResource.AutoEllipsis = true;
            this.lblResource.Name = "lblResource";
            this.lblResource.Text = "Resource: No door loaded";

            this.lblGame.AutoSize = true;
            this.lblGame.Location = new System.Drawing.Point(450, 12);
            this.lblGame.Name = "lblGame";
            this.lblGame.Text = "Target Game:";

            this.cboGame.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboGame.Items.AddRange(new object[]
            {
                "Automatic / Unspecified",
                "Knights of the Old Republic",
                "Knights of the Old Republic II"
            });
            this.cboGame.Location = new System.Drawing.Point(535, 8);
            this.cboGame.Name = "cboGame";
            this.cboGame.Size = new System.Drawing.Size(260, 21);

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
            this.spcMain.Panel1MinSize = 200;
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
            this.spcWorkspace.SplitterDistance = 260;
            this.spcWorkspace.Panel1MinSize = 160;
            this.spcWorkspace.Panel2MinSize = 500;
            this.spcWorkspace.IsSplitterFixed = false;
            this.spcWorkspace.Panel1.Controls.Add(this.pnlPreview);
            this.spcWorkspace.Panel2.Controls.Add(this.tabEditor);

            //
            // pnlPreview
            //
            this.pnlPreview.BackColor =
                System.Drawing.Color.FromArgb(30, 32, 35);
            this.pnlPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPreview.Name = "pnlPreview";
            this.pnlPreview.Controls.Add(this.lblPreview);
            this.pnlPreview.Controls.Add(this.tlsPreview);

            this.lblPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPreview.ForeColor = System.Drawing.Color.Silver;
            this.lblPreview.Name = "lblPreview";
            this.lblPreview.Text = "3D Door Preview\r\n\r\nNo model loaded";
            this.lblPreview.TextAlign =
                System.Drawing.ContentAlignment.MiddleCenter;

            this.tlsPreview.Name = "tlsPreview";
            this.tlsPreview.GripStyle =
                System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsPreview.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[]
                {
                    this.tsbRefreshPreview,
                    this.tsbResetCamera
                });

            this.tsbRefreshPreview.Name = "tsbRefreshPreview";
            this.tsbRefreshPreview.Text = "Refresh";
            this.tsbResetCamera.Name = "tsbResetCamera";
            this.tsbResetCamera.Text = "Reset Camera";

            //
            // tabEditor
            //
            this.tabEditor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabEditor.Multiline = true;
            this.tabEditor.Name = "tabEditor";
            this.tabEditor.Controls.AddRange(
                new System.Windows.Forms.Control[]
                {
                    this.tpgGeneral,
                    this.tpgAppearance,
                    this.tpgLocks,
                    this.tpgTraps,
                    this.tpgCombat,
                    this.tpgScripts,
                    this.tpgTransitions,
                    this.tpgDescription,
                    this.tpgAdvanced,
                    this.tpgComments
                });
            this.tabEditor.SelectedIndex = 0;

            //
            // tpgGeneral
            //
            this.tpgGeneral.Name = "tpgGeneral";
            this.tpgGeneral.Text = "General";
            this.tpgGeneral.AutoScroll = true;
            this.tpgGeneral.UseVisualStyleBackColor = true;
            this.tpgGeneral.Controls.Add(this.grpIdentity);
            this.tpgGeneral.Controls.Add(this.grpFlags);

            //
            // grpIdentity
            //
            this.grpIdentity.Name = "grpIdentity";
            this.grpIdentity.Text = "Door Identity";
            this.grpIdentity.Location = new System.Drawing.Point(8, 8);
            this.grpIdentity.Size = new System.Drawing.Size(480, 230);
            this.grpIdentity.Controls.AddRange(
                new System.Windows.Forms.Control[]
                {
                    this.lblName,
                    this.txtName,
                    this.btnLocalisedName,
                    this.lblTag,
                    this.txtTag,
                    this.lblResRef,
                    this.txtResRef,
                    this.lblFaction,
                    this.cboFaction,
                    this.lblConversation,
                    this.txtConversation,
                    this.btnBrowseConversation,
                    this.lblPalette,
                    this.nudPalette
                });

            this.lblName.Name = "lblName";
            this.lblName.Text = "Name:";
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(12, 27);

            this.txtName.Name = "txtName";
            this.txtName.Location = new System.Drawing.Point(145, 24);
            this.txtName.Size = new System.Drawing.Size(280, 20);

            this.btnLocalisedName.Name = "btnLocalisedName";
            this.btnLocalisedName.Text = "...";
            this.btnLocalisedName.Location = new System.Drawing.Point(431, 22);
            this.btnLocalisedName.Size = new System.Drawing.Size(36, 24);

            this.lblTag.Name = "lblTag";
            this.lblTag.Text = "Tag:";
            this.lblTag.AutoSize = true;
            this.lblTag.Location = new System.Drawing.Point(12, 57);

            this.txtTag.Name = "txtTag";
            this.txtTag.Location = new System.Drawing.Point(145, 54);
            this.txtTag.Size = new System.Drawing.Size(322, 20);

            this.lblResRef.Name = "lblResRef";
            this.lblResRef.Text = "Template ResRef:";
            this.lblResRef.AutoSize = true;
            this.lblResRef.Location = new System.Drawing.Point(12, 87);

            this.txtResRef.Name = "txtResRef";
            this.txtResRef.Location = new System.Drawing.Point(145, 84);
            this.txtResRef.Size = new System.Drawing.Size(322, 20);
            this.txtResRef.MaxLength = 16;

            this.lblFaction.Name = "lblFaction";
            this.lblFaction.Text = "Faction:";
            this.lblFaction.AutoSize = true;
            this.lblFaction.Location = new System.Drawing.Point(12, 117);

            this.cboFaction.Name = "cboFaction";
            this.cboFaction.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFaction.Location = new System.Drawing.Point(145, 114);
            this.cboFaction.Size = new System.Drawing.Size(322, 21);

            this.lblConversation.Name = "lblConversation";
            this.lblConversation.Text = "Conversation:";
            this.lblConversation.AutoSize = true;
            this.lblConversation.Location = new System.Drawing.Point(12, 147);

            this.txtConversation.Name = "txtConversation";
            this.txtConversation.Location = new System.Drawing.Point(145, 144);
            this.txtConversation.Size = new System.Drawing.Size(280, 20);
            this.txtConversation.MaxLength = 16;

            this.btnBrowseConversation.Name = "btnBrowseConversation";
            this.btnBrowseConversation.Text = "...";
            this.btnBrowseConversation.Location =
                new System.Drawing.Point(431, 142);
            this.btnBrowseConversation.Size = new System.Drawing.Size(36, 24);

            this.lblPalette.Name = "lblPalette";
            this.lblPalette.Text = "Palette ID:";
            this.lblPalette.AutoSize = true;
            this.lblPalette.Location = new System.Drawing.Point(12, 177);

            this.nudPalette.Name = "nudPalette";
            this.nudPalette.Location = new System.Drawing.Point(145, 174);
            this.nudPalette.Size = new System.Drawing.Size(150, 20);
            this.nudPalette.Maximum = 255M;

            //
            // grpFlags
            //
            this.grpFlags.Name = "grpFlags";
            this.grpFlags.Text = "Door Flags";
            this.grpFlags.Location = new System.Drawing.Point(496, 8);
            this.grpFlags.Size = new System.Drawing.Size(280, 230);
            this.grpFlags.Controls.Add(this.chkPlot);
            this.grpFlags.Controls.Add(this.chkStatic);
            this.grpFlags.Controls.Add(this.chkInterruptable);

            this.chkPlot.Name = "chkPlot";
            this.chkPlot.Text = "Plot Object";
            this.chkPlot.AutoSize = true;
            this.chkPlot.Location = new System.Drawing.Point(12, 27);

            this.chkStatic.Name = "chkStatic";
            this.chkStatic.Text = "Static Object";
            this.chkStatic.AutoSize = true;
            this.chkStatic.Location = new System.Drawing.Point(12, 57);

            this.chkInterruptable.Name = "chkInterruptable";
            this.chkInterruptable.Text = "Interruptable";
            this.chkInterruptable.AutoSize = true;
            this.chkInterruptable.Location = new System.Drawing.Point(12, 87);

            //
            // tpgAppearance
            //
            this.tpgAppearance.Name = "tpgAppearance";
            this.tpgAppearance.Text = "Appearance";
            this.tpgAppearance.AutoScroll = true;
            this.tpgAppearance.UseVisualStyleBackColor = true;
            this.tpgAppearance.Controls.Add(this.grpAppearance);
            this.tpgAppearance.Controls.Add(this.prgAppearance);

            this.grpAppearance.Name = "grpAppearance";
            this.grpAppearance.Text = "Appearance Configuration";
            this.grpAppearance.Location = new System.Drawing.Point(8, 8);
            this.grpAppearance.Size = new System.Drawing.Size(480, 230);
            this.grpAppearance.Controls.AddRange(
                new System.Windows.Forms.Control[]
                {
                    this.lblGenericType,
                    this.cboGenericType,
                    this.lblAppearance,
                    this.cboAppearance,
                    this.lblAnimation,
                    this.cboAnimation,
                    this.lblModel,
                    this.txtModel,
                    this.btnOpenModel,
                    this.lblWalkmesh,
                    this.txtWalkmesh,
                    this.btnOpenWalkmesh
                });

            this.lblGenericType.Name = "lblGenericType";
            this.lblGenericType.Text = "Generic Type:";
            this.lblGenericType.AutoSize = true;
            this.lblGenericType.Location = new System.Drawing.Point(12, 27);

            this.cboGenericType.Name = "cboGenericType";
            this.cboGenericType.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboGenericType.Location = new System.Drawing.Point(145, 24);
            this.cboGenericType.Size = new System.Drawing.Size(322, 21);

            this.lblAppearance.Name = "lblAppearance";
            this.lblAppearance.Text = "Appearance:";
            this.lblAppearance.AutoSize = true;
            this.lblAppearance.Location = new System.Drawing.Point(12, 57);

            this.cboAppearance.Name = "cboAppearance";
            this.cboAppearance.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAppearance.Location = new System.Drawing.Point(145, 54);
            this.cboAppearance.Size = new System.Drawing.Size(322, 21);

            this.lblAnimation.Name = "lblAnimation";
            this.lblAnimation.Text = "Animation State:";
            this.lblAnimation.AutoSize = true;
            this.lblAnimation.Location = new System.Drawing.Point(12, 87);

            this.cboAnimation.Name = "cboAnimation";
            this.cboAnimation.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAnimation.Location = new System.Drawing.Point(145, 84);
            this.cboAnimation.Size = new System.Drawing.Size(322, 21);

            this.lblModel.Name = "lblModel";
            this.lblModel.Text = "Resolved Model:";
            this.lblModel.AutoSize = true;
            this.lblModel.Location = new System.Drawing.Point(12, 117);

            this.txtModel.Name = "txtModel";
            this.txtModel.ReadOnly = true;
            this.txtModel.Location = new System.Drawing.Point(145, 114);
            this.txtModel.Size = new System.Drawing.Size(230, 20);

            this.btnOpenModel.Name = "btnOpenModel";
            this.btnOpenModel.Text = "Open";
            this.btnOpenModel.Location = new System.Drawing.Point(381, 112);
            this.btnOpenModel.Size = new System.Drawing.Size(86, 24);

            this.lblWalkmesh.Name = "lblWalkmesh";
            this.lblWalkmesh.Text = "Door Walkmesh:";
            this.lblWalkmesh.AutoSize = true;
            this.lblWalkmesh.Location = new System.Drawing.Point(12, 147);

            this.txtWalkmesh.Name = "txtWalkmesh";
            this.txtWalkmesh.ReadOnly = true;
            this.txtWalkmesh.Location = new System.Drawing.Point(145, 144);
            this.txtWalkmesh.Size = new System.Drawing.Size(230, 20);

            this.btnOpenWalkmesh.Name = "btnOpenWalkmesh";
            this.btnOpenWalkmesh.Text = "Open";
            this.btnOpenWalkmesh.Location = new System.Drawing.Point(381, 142);
            this.btnOpenWalkmesh.Size = new System.Drawing.Size(86, 24);

            this.prgAppearance.Name = "prgAppearance";
            this.prgAppearance.Location = new System.Drawing.Point(496, 8);
            this.prgAppearance.Size = new System.Drawing.Size(280, 300);
            this.prgAppearance.PropertySort =
                System.Windows.Forms.PropertySort.Categorized;

            //
            // tpgLocks
            //
            this.tpgLocks.Name = "tpgLocks";
            this.tpgLocks.Text = "Locks";
            this.tpgLocks.AutoScroll = true;
            this.tpgLocks.UseVisualStyleBackColor = true;
            this.tpgLocks.Controls.Add(this.grpLocks);

            this.grpLocks.Name = "grpLocks";
            this.grpLocks.Text = "Lock Configuration";
            this.grpLocks.Location = new System.Drawing.Point(8, 8);
            this.grpLocks.Size = new System.Drawing.Size(480, 300);
            this.grpLocks.Controls.AddRange(
                new System.Windows.Forms.Control[]
                {
                    this.chkLockable,
                    this.chkLocked,
                    this.chkKeyRequired,
                    this.chkAutoRemoveKey,
                    this.lblKeyName,
                    this.txtKeyName,
                    this.lblOpenLockDC,
                    this.nudOpenLockDC,
                    this.lblCloseLockDC,
                    this.nudCloseLockDC
                });

            this.chkLockable.Name = "chkLockable";
            this.chkLockable.Text = "Lockable";
            this.chkLockable.AutoSize = true;
            this.chkLockable.Location = new System.Drawing.Point(12, 27);

            this.chkLocked.Name = "chkLocked";
            this.chkLocked.Text = "Initially Locked";
            this.chkLocked.AutoSize = true;
            this.chkLocked.Location = new System.Drawing.Point(12, 57);

            this.chkKeyRequired.Name = "chkKeyRequired";
            this.chkKeyRequired.Text = "Key Required";
            this.chkKeyRequired.AutoSize = true;
            this.chkKeyRequired.Location = new System.Drawing.Point(12, 87);

            this.chkAutoRemoveKey.Name = "chkAutoRemoveKey";
            this.chkAutoRemoveKey.Text = "Automatically Remove Key";
            this.chkAutoRemoveKey.AutoSize = true;
            this.chkAutoRemoveKey.Location = new System.Drawing.Point(12, 117);

            this.lblKeyName.Name = "lblKeyName";
            this.lblKeyName.Text = "Key Name / Tag:";
            this.lblKeyName.AutoSize = true;
            this.lblKeyName.Location = new System.Drawing.Point(12, 157);

            this.txtKeyName.Name = "txtKeyName";
            this.txtKeyName.Location = new System.Drawing.Point(145, 154);
            this.txtKeyName.Size = new System.Drawing.Size(322, 20);

            this.lblOpenLockDC.Name = "lblOpenLockDC";
            this.lblOpenLockDC.Text = "Open Lock DC:";
            this.lblOpenLockDC.AutoSize = true;
            this.lblOpenLockDC.Location = new System.Drawing.Point(12, 197);

            this.nudOpenLockDC.Name = "nudOpenLockDC";
            this.nudOpenLockDC.Location = new System.Drawing.Point(145, 194);
            this.nudOpenLockDC.Size = new System.Drawing.Size(150, 20);
            this.nudOpenLockDC.Maximum = 255M;

            this.lblCloseLockDC.Name = "lblCloseLockDC";
            this.lblCloseLockDC.Text = "Close Lock DC:";
            this.lblCloseLockDC.AutoSize = true;
            this.lblCloseLockDC.Location = new System.Drawing.Point(12, 237);

            this.nudCloseLockDC.Name = "nudCloseLockDC";
            this.nudCloseLockDC.Location = new System.Drawing.Point(145, 234);
            this.nudCloseLockDC.Size = new System.Drawing.Size(150, 20);
            this.nudCloseLockDC.Maximum = 255M;

            //
            // tpgTraps
            //
            this.tpgTraps.Name = "tpgTraps";
            this.tpgTraps.Text = "Traps";
            this.tpgTraps.AutoScroll = true;
            this.tpgTraps.UseVisualStyleBackColor = true;
            this.tpgTraps.Controls.Add(this.grpTraps);

            this.grpTraps.Name = "grpTraps";
            this.grpTraps.Text = "Trap Configuration";
            this.grpTraps.Location = new System.Drawing.Point(8, 8);
            this.grpTraps.Size = new System.Drawing.Size(480, 300);
            this.grpTraps.Controls.AddRange(
                new System.Windows.Forms.Control[]
                {
                    this.chkTrapFlag,
                    this.chkTrapDetectable,
                    this.chkTrapDisarmable,
                    this.chkTrapOneShot,
                    this.lblTrapType,
                    this.cboTrapType,
                    this.lblTrapDetectDC,
                    this.nudTrapDetectDC,
                    this.lblTrapDisarmDC,
                    this.nudTrapDisarmDC
                });

            this.chkTrapFlag.Name = "chkTrapFlag";
            this.chkTrapFlag.Text = "Trap Enabled";
            this.chkTrapFlag.AutoSize = true;
            this.chkTrapFlag.Location = new System.Drawing.Point(12, 27);

            this.chkTrapDetectable.Name = "chkTrapDetectable";
            this.chkTrapDetectable.Text = "Detectable";
            this.chkTrapDetectable.AutoSize = true;
            this.chkTrapDetectable.Location = new System.Drawing.Point(12, 57);

            this.chkTrapDisarmable.Name = "chkTrapDisarmable";
            this.chkTrapDisarmable.Text = "Disarmable";
            this.chkTrapDisarmable.AutoSize = true;
            this.chkTrapDisarmable.Location = new System.Drawing.Point(12, 87);

            this.chkTrapOneShot.Name = "chkTrapOneShot";
            this.chkTrapOneShot.Text = "Single Use Trap";
            this.chkTrapOneShot.AutoSize = true;
            this.chkTrapOneShot.Location = new System.Drawing.Point(12, 117);

            this.lblTrapType.Name = "lblTrapType";
            this.lblTrapType.Text = "Trap Type:";
            this.lblTrapType.AutoSize = true;
            this.lblTrapType.Location = new System.Drawing.Point(12, 157);

            this.cboTrapType.Name = "cboTrapType";
            this.cboTrapType.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTrapType.Location = new System.Drawing.Point(145, 154);
            this.cboTrapType.Size = new System.Drawing.Size(322, 21);

            this.lblTrapDetectDC.Name = "lblTrapDetectDC";
            this.lblTrapDetectDC.Text = "Detection DC:";
            this.lblTrapDetectDC.AutoSize = true;
            this.lblTrapDetectDC.Location = new System.Drawing.Point(12, 197);

            this.nudTrapDetectDC.Name = "nudTrapDetectDC";
            this.nudTrapDetectDC.Location = new System.Drawing.Point(145, 194);
            this.nudTrapDetectDC.Size = new System.Drawing.Size(150, 20);
            this.nudTrapDetectDC.Maximum = 255M;

            this.lblTrapDisarmDC.Name = "lblTrapDisarmDC";
            this.lblTrapDisarmDC.Text = "Disarm DC:";
            this.lblTrapDisarmDC.AutoSize = true;
            this.lblTrapDisarmDC.Location = new System.Drawing.Point(12, 237);

            this.nudTrapDisarmDC.Name = "nudTrapDisarmDC";
            this.nudTrapDisarmDC.Location = new System.Drawing.Point(145, 234);
            this.nudTrapDisarmDC.Size = new System.Drawing.Size(150, 20);
            this.nudTrapDisarmDC.Maximum = 255M;

            //
            // tpgCombat
            //
            this.tpgCombat.Name = "tpgCombat";
            this.tpgCombat.Text = "Combat";
            this.tpgCombat.AutoScroll = true;
            this.tpgCombat.UseVisualStyleBackColor = true;
            this.tpgCombat.Controls.Add(this.grpCombat);
            this.tpgCombat.Controls.Add(this.prgCombat);

            this.grpCombat.Name = "grpCombat";
            this.grpCombat.Text = "Durability and Saving Throws";
            this.grpCombat.Location = new System.Drawing.Point(8, 8);
            this.grpCombat.Size = new System.Drawing.Size(480, 300);
            this.grpCombat.Controls.AddRange(
                new System.Windows.Forms.Control[]
                {
                    this.lblHitPoints,
                    this.nudHitPoints,
                    this.lblCurrentHP,
                    this.nudCurrentHP,
                    this.lblHardness,
                    this.nudHardness,
                    this.lblFortitude,
                    this.nudFortitude,
                    this.lblReflex,
                    this.nudReflex,
                    this.lblWill,
                    this.nudWill
                });

            this.lblHitPoints.Name = "lblHitPoints";
            this.lblHitPoints.Text = "Hit Points:";
            this.lblHitPoints.AutoSize = true;
            this.lblHitPoints.Location = new System.Drawing.Point(12, 27);

            this.nudHitPoints.Name = "nudHitPoints";
            this.nudHitPoints.Location = new System.Drawing.Point(180, 24);
            this.nudHitPoints.Size = new System.Drawing.Size(150, 20);
            this.nudHitPoints.Maximum = 32767M;

            this.lblCurrentHP.Name = "lblCurrentHP";
            this.lblCurrentHP.Text = "Current Hit Points:";
            this.lblCurrentHP.AutoSize = true;
            this.lblCurrentHP.Location = new System.Drawing.Point(12, 67);

            this.nudCurrentHP.Name = "nudCurrentHP";
            this.nudCurrentHP.Location = new System.Drawing.Point(180, 64);
            this.nudCurrentHP.Size = new System.Drawing.Size(150, 20);
            this.nudCurrentHP.Maximum = 32767M;

            this.lblHardness.Name = "lblHardness";
            this.lblHardness.Text = "Hardness:";
            this.lblHardness.AutoSize = true;
            this.lblHardness.Location = new System.Drawing.Point(12, 107);

            this.nudHardness.Name = "nudHardness";
            this.nudHardness.Location = new System.Drawing.Point(180, 104);
            this.nudHardness.Size = new System.Drawing.Size(150, 20);
            this.nudHardness.Maximum = 255M;

            this.lblFortitude.Name = "lblFortitude";
            this.lblFortitude.Text = "Fortitude Save:";
            this.lblFortitude.AutoSize = true;
            this.lblFortitude.Location = new System.Drawing.Point(12, 147);

            this.nudFortitude.Name = "nudFortitude";
            this.nudFortitude.Location = new System.Drawing.Point(180, 144);
            this.nudFortitude.Size = new System.Drawing.Size(150, 20);
            this.nudFortitude.Minimum = -128M;
            this.nudFortitude.Maximum = 255M;

            this.lblReflex.Name = "lblReflex";
            this.lblReflex.Text = "Reflex Save:";
            this.lblReflex.AutoSize = true;
            this.lblReflex.Location = new System.Drawing.Point(12, 187);

            this.nudReflex.Name = "nudReflex";
            this.nudReflex.Location = new System.Drawing.Point(180, 184);
            this.nudReflex.Size = new System.Drawing.Size(150, 20);
            this.nudReflex.Minimum = -128M;
            this.nudReflex.Maximum = 255M;

            this.lblWill.Name = "lblWill";
            this.lblWill.Text = "Will Save:";
            this.lblWill.AutoSize = true;
            this.lblWill.Location = new System.Drawing.Point(12, 227);

            this.nudWill.Name = "nudWill";
            this.nudWill.Location = new System.Drawing.Point(180, 224);
            this.nudWill.Size = new System.Drawing.Size(150, 20);
            this.nudWill.Minimum = -128M;
            this.nudWill.Maximum = 255M;

            this.prgCombat.Name = "prgCombat";
            this.prgCombat.Location = new System.Drawing.Point(496, 8);
            this.prgCombat.Size = new System.Drawing.Size(280, 300);

            //
            // tpgScripts
            //
            this.tpgScripts.Name = "tpgScripts";
            this.tpgScripts.Text = "Scripts";
            this.tpgScripts.UseVisualStyleBackColor = true;
            this.tpgScripts.Controls.Add(this.dgvScripts);
            this.tpgScripts.Controls.Add(this.tlsScripts);

            this.tlsScripts.Name = "tlsScripts";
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

            this.tsbAssignScript.Name = "tsbAssignScript";
            this.tsbAssignScript.Text = "Assign Script";
            this.tsbCreateScript.Name = "tsbCreateScript";
            this.tsbCreateScript.Text = "Create Script";
            this.tsbEditScript.Name = "tsbEditScript";
            this.tsbEditScript.Text = "Edit Script";
            this.tsbClearScript.Name = "tsbClearScript";
            this.tsbClearScript.Text = "Clear Assignment";
            this.tsbValidateScripts.Name = "tsbValidateScripts";
            this.tsbValidateScripts.Text = "Validate Scripts";

            this.dgvScripts.Name = "dgvScripts";
            this.dgvScripts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvScripts.BackgroundColor = System.Drawing.Color.White;
            this.dgvScripts.AllowUserToAddRows = false;
            this.dgvScripts.AllowUserToDeleteRows = false;
            this.dgvScripts.AutoGenerateColumns = false;
            this.dgvScripts.RowHeadersVisible = false;
            this.dgvScripts.MultiSelect = false;
            this.dgvScripts.SelectionMode =
                System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvScripts.Columns.AddRange(
                new System.Windows.Forms.DataGridViewColumn[]
                {
                    this.colScriptEvent,
                    this.colScriptField,
                    this.colScriptResRef,
                    this.colScriptStatus
                });

            this.colScriptEvent.Name = "colScriptEvent";
            this.colScriptEvent.HeaderText = "Event";
            this.colScriptEvent.ReadOnly = true;
            this.colScriptEvent.Width = 180;

            this.colScriptField.Name = "colScriptField";
            this.colScriptField.HeaderText = "GFF Field";
            this.colScriptField.ReadOnly = true;
            this.colScriptField.Width = 180;

            this.colScriptResRef.Name = "colScriptResRef";
            this.colScriptResRef.HeaderText = "Script ResRef";
            this.colScriptResRef.MaxInputLength = 16;
            this.colScriptResRef.AutoSizeMode =
                System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;

            this.colScriptStatus.Name = "colScriptStatus";
            this.colScriptStatus.HeaderText = "Status";
            this.colScriptStatus.ReadOnly = true;
            this.colScriptStatus.Width = 140;

            //
            // tpgTransitions
            //
            this.tpgTransitions.Name = "tpgTransitions";
            this.tpgTransitions.Text = "Transitions";
            this.tpgTransitions.UseVisualStyleBackColor = true;
            this.tpgTransitions.Controls.Add(this.lvwInstances);
            this.tpgTransitions.Controls.Add(this.pnlTransitionActions);
            this.tpgTransitions.Controls.Add(this.rtbTransitionInformation);

            this.rtbTransitionInformation.Name = "rtbTransitionInformation";
            this.rtbTransitionInformation.Dock =
                System.Windows.Forms.DockStyle.Top;
            this.rtbTransitionInformation.Height = 70;
            this.rtbTransitionInformation.ReadOnly = true;
            this.rtbTransitionInformation.BackColor = System.Drawing.Color.White;
            this.rtbTransitionInformation.Text =
                "Door transition destinations belong to placed door instances. " +
                "Select an instance below to configure its destination " +
                "through the Area Editor.";

            this.lvwInstances.Name = "lvwInstances";
            this.lvwInstances.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwInstances.View = System.Windows.Forms.View.Details;
            this.lvwInstances.FullRowSelect = true;
            this.lvwInstances.GridLines = true;
            this.lvwInstances.HideSelection = false;
            this.lvwInstances.Columns.AddRange(
                new System.Windows.Forms.ColumnHeader[]
                {
                    this.colInstanceModule,
                    this.colInstanceArea,
                    this.colInstanceTag,
                    this.colInstanceDestination
                });

            this.colInstanceModule.Name = "colInstanceModule";
            this.colInstanceModule.Text = "Module";
            this.colInstanceModule.Width = 150;

            this.colInstanceArea.Name = "colInstanceArea";
            this.colInstanceArea.Text = "Area";
            this.colInstanceArea.Width = 150;

            this.colInstanceTag.Name = "colInstanceTag";
            this.colInstanceTag.Text = "Door Tag";
            this.colInstanceTag.Width = 180;

            this.colInstanceDestination.Name = "colInstanceDestination";
            this.colInstanceDestination.Text = "Destination";
            this.colInstanceDestination.Width = 300;

            this.pnlTransitionActions.Name = "pnlTransitionActions";
            this.pnlTransitionActions.Dock =
                System.Windows.Forms.DockStyle.Bottom;
            this.pnlTransitionActions.Height = 40;
            this.pnlTransitionActions.Controls.Add(this.btnOpenArea);

            this.btnOpenArea.Name = "btnOpenArea";
            this.btnOpenArea.Text = "Open Area Editor";
            this.btnOpenArea.Location = new System.Drawing.Point(8, 6);
            this.btnOpenArea.Size = new System.Drawing.Size(160, 28);

            //
            // tpgDescription
            //
            this.tpgDescription.Name = "tpgDescription";
            this.tpgDescription.Text = "Description";
            this.tpgDescription.UseVisualStyleBackColor = true;
            this.tpgDescription.Controls.Add(this.rtbDescription);
            this.tpgDescription.Controls.Add(this.pnlDescription);

            this.pnlDescription.Name = "pnlDescription";
            this.pnlDescription.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlDescription.Height = 42;
            this.pnlDescription.Controls.AddRange(
                new System.Windows.Forms.Control[]
                {
                    this.lblDescriptionStrRef,
                    this.txtDescriptionStrRef,
                    this.btnResolveDescription,
                    this.btnLocalisedDescription
                });

            this.lblDescriptionStrRef.Name = "lblDescriptionStrRef";
            this.lblDescriptionStrRef.Text = "String Reference:";
            this.lblDescriptionStrRef.AutoSize = true;
            this.lblDescriptionStrRef.Location = new System.Drawing.Point(8, 13);

            this.txtDescriptionStrRef.Name = "txtDescriptionStrRef";
            this.txtDescriptionStrRef.Location = new System.Drawing.Point(120, 10);
            this.txtDescriptionStrRef.Size = new System.Drawing.Size(140, 20);

            this.btnResolveDescription.Name = "btnResolveDescription";
            this.btnResolveDescription.Text = "Resolve TLK";
            this.btnResolveDescription.Location = new System.Drawing.Point(266, 8);
            this.btnResolveDescription.Size = new System.Drawing.Size(120, 24);

            this.btnLocalisedDescription.Name = "btnLocalisedDescription";
            this.btnLocalisedDescription.Text = "Localised Strings...";
            this.btnLocalisedDescription.Location =
                new System.Drawing.Point(392, 8);
            this.btnLocalisedDescription.Size = new System.Drawing.Size(160, 24);

            this.rtbDescription.Name = "rtbDescription";
            this.rtbDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbDescription.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rtbDescription.DetectUrls = false;

            //
            // tpgAdvanced
            //
            this.tpgAdvanced.Name = "tpgAdvanced";
            this.tpgAdvanced.Text = "Advanced";
            this.tpgAdvanced.Controls.Add(this.prgAdvanced);

            this.prgAdvanced.Name = "prgAdvanced";
            this.prgAdvanced.Dock = System.Windows.Forms.DockStyle.Fill;
            this.prgAdvanced.HelpVisible = true;
            this.prgAdvanced.ToolbarVisible = true;

            //
            // tpgComments
            //
            this.tpgComments.Name = "tpgComments";
            this.tpgComments.Text = "Comments";
            this.tpgComments.Controls.Add(this.rtbComments);

            this.rtbComments.Name = "rtbComments";
            this.rtbComments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbComments.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rtbComments.DetectUrls = false;

            //
            // tabDiagnostics
            //
            this.tabDiagnostics.Name = "tabDiagnostics";
            this.tabDiagnostics.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabDiagnostics.Controls.AddRange(
                new System.Windows.Forms.Control[]
                {
                    this.tpgValidation,
                    this.tpgDependencies,
                    this.tpgHistory,
                    this.tpgOutput
                });
            this.tabDiagnostics.SelectedIndex = 0;

            this.tpgValidation.Name = "tpgValidation";
            this.tpgValidation.Text = "Validation";
            this.tpgValidation.Controls.Add(this.lvwValidation);

            this.lvwValidation.Name = "lvwValidation";
            this.lvwValidation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwValidation.View = System.Windows.Forms.View.Details;
            this.lvwValidation.FullRowSelect = true;
            this.lvwValidation.GridLines = true;
            this.lvwValidation.HideSelection = false;
            this.lvwValidation.Columns.AddRange(
                new System.Windows.Forms.ColumnHeader[]
                {
                    this.colSeverity,
                    this.colCode,
                    this.colField,
                    this.colMessage
                });

            this.colSeverity.Name = "colSeverity";
            this.colSeverity.Text = "Severity";
            this.colSeverity.Width = 90;
            this.colCode.Name = "colCode";
            this.colCode.Text = "Code";
            this.colCode.Width = 110;
            this.colField.Name = "colField";
            this.colField.Text = "Field / Resource";
            this.colField.Width = 220;
            this.colMessage.Name = "colMessage";
            this.colMessage.Text = "Description";
            this.colMessage.Width = 760;

            this.tpgDependencies.Name = "tpgDependencies";
            this.tpgDependencies.Text = "Dependencies";
            this.tpgDependencies.Controls.Add(this.lvwDependencies);

            this.lvwDependencies.Name = "lvwDependencies";
            this.lvwDependencies.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwDependencies.View = System.Windows.Forms.View.Details;
            this.lvwDependencies.FullRowSelect = true;
            this.lvwDependencies.GridLines = true;
            this.lvwDependencies.HideSelection = false;
            this.lvwDependencies.Columns.AddRange(
                new System.Windows.Forms.ColumnHeader[]
                {
                    this.colDependency,
                    this.colDependencyType,
                    this.colDependencySource,
                    this.colDependencyStatus
                });

            this.colDependency.Name = "colDependency";
            this.colDependency.Text = "Resource";
            this.colDependency.Width = 220;
            this.colDependencyType.Name = "colDependencyType";
            this.colDependencyType.Text = "Type";
            this.colDependencyType.Width = 120;
            this.colDependencySource.Name = "colDependencySource";
            this.colDependencySource.Text = "Source";
            this.colDependencySource.Width = 520;
            this.colDependencyStatus.Name = "colDependencyStatus";
            this.colDependencyStatus.Text = "Status";
            this.colDependencyStatus.Width = 200;

            this.tpgHistory.Name = "tpgHistory";
            this.tpgHistory.Text = "Change History";
            this.tpgHistory.Controls.Add(this.lvwHistory);

            this.lvwHistory.Name = "lvwHistory";
            this.lvwHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwHistory.View = System.Windows.Forms.View.Details;
            this.lvwHistory.FullRowSelect = true;
            this.lvwHistory.GridLines = true;
            this.lvwHistory.HideSelection = false;
            this.lvwHistory.Columns.AddRange(
                new System.Windows.Forms.ColumnHeader[]
                {
                    this.colHistoryTime,
                    this.colHistoryField,
                    this.colHistoryOld,
                    this.colHistoryNew
                });

            this.colHistoryTime.Name = "colHistoryTime";
            this.colHistoryTime.Text = "Time";
            this.colHistoryTime.Width = 140;
            this.colHistoryField.Name = "colHistoryField";
            this.colHistoryField.Text = "Field";
            this.colHistoryField.Width = 240;
            this.colHistoryOld.Name = "colHistoryOld";
            this.colHistoryOld.Text = "Original Value";
            this.colHistoryOld.Width = 360;
            this.colHistoryNew.Name = "colHistoryNew";
            this.colHistoryNew.Text = "Current Value";
            this.colHistoryNew.Width = 360;

            this.tpgOutput.Name = "tpgOutput";
            this.tpgOutput.Text = "Output";
            this.tpgOutput.Controls.Add(this.rtbOutput);

            this.rtbOutput.Name = "rtbOutput";
            this.rtbOutput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbOutput.BackColor = System.Drawing.Color.White;
            this.rtbOutput.Font = new System.Drawing.Font("Consolas", 9F);
            this.rtbOutput.ReadOnly = true;
            this.rtbOutput.WordWrap = false;
            this.rtbOutput.DetectUrls = false;
            this.rtbOutput.ScrollBars =
                System.Windows.Forms.RichTextBoxScrollBars.Both;
            this.rtbOutput.Text =
                "Odyssey Door Editor - Ready.\r\nNo door loaded.";

            //
            // stsEditor
            //
            this.stsEditor.Name = "stsEditor";
            this.stsEditor.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[]
                {
                    this.stlStatus,
                    this.stlScripts,
                    this.stlErrors,
                    this.stlModified,
                    this.stpProgress
                });

            this.stlStatus.Name = "stlStatus";
            this.stlStatus.Text = "Ready";
            this.stlStatus.Spring = true;
            this.stlStatus.TextAlign =
                System.Drawing.ContentAlignment.MiddleLeft;

            this.stlScripts.Name = "stlScripts";
            this.stlScripts.Text = "Scripts: 0";

            this.stlErrors.Name = "stlErrors";
            this.stlErrors.Text = "Errors: 0";

            this.stlModified.Name = "stlModified";
            this.stlModified.Text = "Unmodified";

            this.stpProgress.Name = "stpProgress";
            this.stpProgress.Size = new System.Drawing.Size(140, 16);

            //
            // Dialogs
            //
            this.ofdDoor.Filter =
                "Door Templates (*.utd)|*.utd|All Files (*.*)|*.*";
            this.ofdDoor.Title = "Open Door Template";
            this.ofdDoor.RestoreDirectory = true;
            this.ofdDoor.CheckFileExists = true;

            this.sfdDoor.Filter = "Door Templates (*.utd)|*.utd";
            this.sfdDoor.Title = "Save Door Template";
            this.sfdDoor.DefaultExt = "utd";
            this.sfdDoor.AddExtension = true;
            this.sfdDoor.OverwritePrompt = true;
            this.sfdDoor.RestoreDirectory = true;

            this.ofdConversation.Filter =
                "Dialogue Resources (*.dlg)|*.dlg";
            this.ofdConversation.Title = "Select Conversation";
            this.ofdConversation.RestoreDirectory = true;

            this.ofdScript.Filter =
                "Script Resources (*.nss;*.ncs)|*.nss;*.ncs";
            this.ofdScript.Title = "Select Event Script";
            this.ofdScript.RestoreDirectory = true;

            this.sfdExport.Filter =
                "Door Templates (*.utd)|*.utd|" +
                "XML Documents (*.xml)|*.xml|" +
                "Text Documents (*.txt)|*.txt";
            this.sfdExport.Title = "Export Door Resource";
            this.sfdExport.RestoreDirectory = true;

            this.components.Add(this.ofdDoor, "ofdDoor");
            this.components.Add(this.sfdDoor, "sfdDoor");
            this.components.Add(this.ofdConversation, "ofdConversation");
            this.components.Add(this.ofdScript, "ofdScript");
            this.components.Add(this.sfdExport, "sfdExport");

            //
            // ToolTip and ErrorProvider
            //
            this.ttpEditor.SetToolTip(
                this.txtResRef,
                "Door template resource reference. Maximum 16 characters.");

            this.ttpEditor.SetToolTip(
                this.txtKeyName,
                "Identifier of the key required to unlock this door.");

            this.ttpEditor.SetToolTip(
                this.btnOpenArea,
                "Open the selected door instance in the Area Editor.");

            this.erpEditor.ContainerControl = this;
            this.erpEditor.BlinkStyle =
                System.Windows.Forms.ErrorBlinkStyle.NeverBlink;

            //
            // OdysseyDoorEditorForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.MinimumSize = new System.Drawing.Size(1000, 620);
            this.FormBorderStyle =
                System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = true;
            this.ShowInTaskbar = false;
            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "OdysseyDoorEditorForm";
            this.Text = "Odyssey Desktop - Door Editor";

            this.Controls.Add(this.spcMain);
            this.Controls.Add(this.pnlResource);
            this.Controls.Add(this.tlsEditor);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.stsEditor);

            ((System.ComponentModel.ISupportInitialize)(this.nudPalette)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudOpenLockDC)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCloseLockDC)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTrapDetectDC)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTrapDisarmDC)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudHitPoints)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCurrentHP)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudHardness)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFortitude)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudReflex)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudWill)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvScripts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.erpEditor)).EndInit();

            this.grpIdentity.ResumeLayout(false);
            this.grpIdentity.PerformLayout();
            this.grpFlags.ResumeLayout(false);
            this.grpFlags.PerformLayout();
            this.grpAppearance.ResumeLayout(false);
            this.grpAppearance.PerformLayout();
            this.grpLocks.ResumeLayout(false);
            this.grpLocks.PerformLayout();
            this.grpTraps.ResumeLayout(false);
            this.grpTraps.PerformLayout();
            this.grpCombat.ResumeLayout(false);
            this.grpCombat.PerformLayout();

            this.tlsScripts.ResumeLayout(false);
            this.tlsScripts.PerformLayout();
            this.tabEditor.ResumeLayout(false);
            this.tabDiagnostics.ResumeLayout(false);

            this.pnlPreview.ResumeLayout(false);
            this.pnlPreview.PerformLayout();

            this.spcWorkspace.Panel1.ResumeLayout(false);
            this.spcWorkspace.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcWorkspace)).EndInit();
            this.spcWorkspace.ResumeLayout(false);

            this.spcMain.Panel1.ResumeLayout(false);
            this.spcMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcMain)).EndInit();
            this.spcMain.ResumeLayout(false);

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlResource.ResumeLayout(false);
            this.pnlResource.PerformLayout();
            this.tlsEditor.ResumeLayout(false);
            this.tlsEditor.PerformLayout();
            this.tlsPreview.ResumeLayout(false);
            this.tlsPreview.PerformLayout();
            this.stsEditor.ResumeLayout(false);
            this.stsEditor.PerformLayout();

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
        private System.Windows.Forms.ToolStripButton tsbUndo;
        private System.Windows.Forms.ToolStripButton tsbRedo;
        private System.Windows.Forms.ToolStripButton tsbValidate;
        private System.Windows.Forms.ToolStripButton tsbExport;

        private System.Windows.Forms.Panel pnlResource;
        private System.Windows.Forms.Label lblResource;
        private System.Windows.Forms.Label lblGame;
        private System.Windows.Forms.ComboBox cboGame;

        private System.Windows.Forms.SplitContainer spcMain;
        private System.Windows.Forms.SplitContainer spcWorkspace;

        private System.Windows.Forms.Panel pnlPreview;
        private System.Windows.Forms.Label lblPreview;
        private System.Windows.Forms.ToolStrip tlsPreview;
        private System.Windows.Forms.ToolStripButton tsbRefreshPreview;
        private System.Windows.Forms.ToolStripButton tsbResetCamera;

        private System.Windows.Forms.TabControl tabEditor;
        private System.Windows.Forms.TabPage tpgGeneral;
        private System.Windows.Forms.TabPage tpgAppearance;
        private System.Windows.Forms.TabPage tpgLocks;
        private System.Windows.Forms.TabPage tpgTraps;
        private System.Windows.Forms.TabPage tpgCombat;
        private System.Windows.Forms.TabPage tpgScripts;
        private System.Windows.Forms.TabPage tpgTransitions;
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
        private System.Windows.Forms.Label lblFaction;
        private System.Windows.Forms.ComboBox cboFaction;
        private System.Windows.Forms.Label lblConversation;
        private System.Windows.Forms.TextBox txtConversation;
        private System.Windows.Forms.Button btnBrowseConversation;
        private System.Windows.Forms.Label lblPalette;
        private System.Windows.Forms.NumericUpDown nudPalette;

        private System.Windows.Forms.GroupBox grpFlags;
        private System.Windows.Forms.CheckBox chkPlot;
        private System.Windows.Forms.CheckBox chkStatic;
        private System.Windows.Forms.CheckBox chkInterruptable;

        private System.Windows.Forms.GroupBox grpAppearance;
        private System.Windows.Forms.Label lblGenericType;
        private System.Windows.Forms.ComboBox cboGenericType;
        private System.Windows.Forms.Label lblAppearance;
        private System.Windows.Forms.ComboBox cboAppearance;
        private System.Windows.Forms.Label lblAnimation;
        private System.Windows.Forms.ComboBox cboAnimation;
        private System.Windows.Forms.Label lblModel;
        private System.Windows.Forms.TextBox txtModel;
        private System.Windows.Forms.Button btnOpenModel;
        private System.Windows.Forms.Label lblWalkmesh;
        private System.Windows.Forms.TextBox txtWalkmesh;
        private System.Windows.Forms.Button btnOpenWalkmesh;
        private System.Windows.Forms.PropertyGrid prgAppearance;

        private System.Windows.Forms.GroupBox grpLocks;
        private System.Windows.Forms.CheckBox chkLockable;
        private System.Windows.Forms.CheckBox chkLocked;
        private System.Windows.Forms.CheckBox chkKeyRequired;
        private System.Windows.Forms.CheckBox chkAutoRemoveKey;
        private System.Windows.Forms.Label lblKeyName;
        private System.Windows.Forms.TextBox txtKeyName;
        private System.Windows.Forms.Label lblOpenLockDC;
        private System.Windows.Forms.NumericUpDown nudOpenLockDC;
        private System.Windows.Forms.Label lblCloseLockDC;
        private System.Windows.Forms.NumericUpDown nudCloseLockDC;

        private System.Windows.Forms.GroupBox grpTraps;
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

        private System.Windows.Forms.GroupBox grpCombat;
        private System.Windows.Forms.Label lblHitPoints;
        private System.Windows.Forms.NumericUpDown nudHitPoints;
        private System.Windows.Forms.Label lblCurrentHP;
        private System.Windows.Forms.NumericUpDown nudCurrentHP;
        private System.Windows.Forms.Label lblHardness;
        private System.Windows.Forms.NumericUpDown nudHardness;
        private System.Windows.Forms.Label lblFortitude;
        private System.Windows.Forms.NumericUpDown nudFortitude;
        private System.Windows.Forms.Label lblReflex;
        private System.Windows.Forms.NumericUpDown nudReflex;
        private System.Windows.Forms.Label lblWill;
        private System.Windows.Forms.NumericUpDown nudWill;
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

        private System.Windows.Forms.RichTextBox rtbTransitionInformation;
        private System.Windows.Forms.ListView lvwInstances;
        private System.Windows.Forms.ColumnHeader colInstanceModule;
        private System.Windows.Forms.ColumnHeader colInstanceArea;
        private System.Windows.Forms.ColumnHeader colInstanceTag;
        private System.Windows.Forms.ColumnHeader colInstanceDestination;
        private System.Windows.Forms.Panel pnlTransitionActions;
        private System.Windows.Forms.Button btnOpenArea;

        private System.Windows.Forms.Panel pnlDescription;
        private System.Windows.Forms.Label lblDescriptionStrRef;
        private System.Windows.Forms.TextBox txtDescriptionStrRef;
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
        private System.Windows.Forms.ColumnHeader colSeverity;
        private System.Windows.Forms.ColumnHeader colCode;
        private System.Windows.Forms.ColumnHeader colField;
        private System.Windows.Forms.ColumnHeader colMessage;

        private System.Windows.Forms.ListView lvwDependencies;
        private System.Windows.Forms.ColumnHeader colDependency;
        private System.Windows.Forms.ColumnHeader colDependencyType;
        private System.Windows.Forms.ColumnHeader colDependencySource;
        private System.Windows.Forms.ColumnHeader colDependencyStatus;

        private System.Windows.Forms.ListView lvwHistory;
        private System.Windows.Forms.ColumnHeader colHistoryTime;
        private System.Windows.Forms.ColumnHeader colHistoryField;
        private System.Windows.Forms.ColumnHeader colHistoryOld;
        private System.Windows.Forms.ColumnHeader colHistoryNew;

        private System.Windows.Forms.RichTextBox rtbOutput;

        private System.Windows.Forms.StatusStrip stsEditor;
        private System.Windows.Forms.ToolStripStatusLabel stlStatus;
        private System.Windows.Forms.ToolStripStatusLabel stlScripts;
        private System.Windows.Forms.ToolStripStatusLabel stlErrors;
        private System.Windows.Forms.ToolStripStatusLabel stlModified;
        private System.Windows.Forms.ToolStripProgressBar stpProgress;

        private System.Windows.Forms.OpenFileDialog ofdDoor;
        private System.Windows.Forms.SaveFileDialog sfdDoor;
        private System.Windows.Forms.OpenFileDialog ofdConversation;
        private System.Windows.Forms.OpenFileDialog ofdScript;
        private System.Windows.Forms.SaveFileDialog sfdExport;

        private System.Windows.Forms.ToolTip ttpEditor;
        private System.Windows.Forms.ErrorProvider erpEditor;
    }
}