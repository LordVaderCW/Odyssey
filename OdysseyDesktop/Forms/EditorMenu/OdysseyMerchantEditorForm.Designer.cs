namespace OdysseyDesktop.Forms.EditorMenu
{
    partial class OdysseyMerchantEditorForm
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

            this.lblSummary = new System.Windows.Forms.Label();
            this.prgSummary = new System.Windows.Forms.PropertyGrid();
            this.tlsSummary = new System.Windows.Forms.ToolStrip();
            this.tsbRefresh = new System.Windows.Forms.ToolStripButton();
            this.tsbResolveItems = new System.Windows.Forms.ToolStripButton();

            this.tabEditor = new System.Windows.Forms.TabControl();
            this.tpgGeneral = new System.Windows.Forms.TabPage();
            this.tpgPricing = new System.Windows.Forms.TabPage();
            this.tpgInventory = new System.Windows.Forms.TabPage();
            this.tpgItemProperties = new System.Windows.Forms.TabPage();
            this.tpgScripts = new System.Windows.Forms.TabPage();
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

            this.grpStore = new System.Windows.Forms.GroupBox();
            this.lblStoreMode = new System.Windows.Forms.Label();
            this.cboStoreMode = new System.Windows.Forms.ComboBox();
            this.prgStore = new System.Windows.Forms.PropertyGrid();

            this.grpPricing = new System.Windows.Forms.GroupBox();
            this.lblMarkup = new System.Windows.Forms.Label();
            this.nudMarkup = new System.Windows.Forms.NumericUpDown();
            this.lblMarkdown = new System.Windows.Forms.Label();
            this.nudMarkdown = new System.Windows.Forms.NumericUpDown();

            this.grpPricePreview = new System.Windows.Forms.GroupBox();
            this.lblBaseValue = new System.Windows.Forms.Label();
            this.nudBaseValue = new System.Windows.Forms.NumericUpDown();
            this.lblPurchasePrice = new System.Windows.Forms.Label();
            this.txtPurchasePrice = new System.Windows.Forms.TextBox();
            this.lblSalePrice = new System.Windows.Forms.Label();
            this.txtSalePrice = new System.Windows.Forms.TextBox();
            this.btnCalculatePrice = new System.Windows.Forms.Button();

            this.tlsInventory = new System.Windows.Forms.ToolStrip();
            this.tsbAddItem = new System.Windows.Forms.ToolStripButton();
            this.tsbRemoveItem = new System.Windows.Forms.ToolStripButton();
            this.tsbDuplicateItem = new System.Windows.Forms.ToolStripButton();
            this.tsbOpenItem = new System.Windows.Forms.ToolStripButton();
            this.tsbMoveUp = new System.Windows.Forms.ToolStripButton();
            this.tsbMoveDown = new System.Windows.Forms.ToolStripButton();
            this.tsbClearInventory = new System.Windows.Forms.ToolStripButton();
            this.tsbValidateInventory = new System.Windows.Forms.ToolStripButton();

            this.lvwInventory = new System.Windows.Forms.ListView();
            this.colInventoryIndex = new System.Windows.Forms.ColumnHeader();
            this.colInventoryResRef = new System.Windows.Forms.ColumnHeader();
            this.colInventoryName = new System.Windows.Forms.ColumnHeader();
            this.colInventoryInfinite = new System.Windows.Forms.ColumnHeader();
            this.colInventoryValue = new System.Windows.Forms.ColumnHeader();
            this.colInventoryStatus = new System.Windows.Forms.ColumnHeader();

            this.grpItem = new System.Windows.Forms.GroupBox();
            this.lblItemResRef = new System.Windows.Forms.Label();
            this.txtItemResRef = new System.Windows.Forms.TextBox();
            this.btnBrowseItem = new System.Windows.Forms.Button();
            this.lblItemName = new System.Windows.Forms.Label();
            this.txtItemName = new System.Windows.Forms.TextBox();
            this.chkInfiniteStock = new System.Windows.Forms.CheckBox();
            this.btnApplyItem = new System.Windows.Forms.Button();
            this.btnRevertItem = new System.Windows.Forms.Button();
            this.btnEditItem = new System.Windows.Forms.Button();
            this.prgItem = new System.Windows.Forms.PropertyGrid();
            this.picItem = new System.Windows.Forms.PictureBox();

            this.tlsScripts = new System.Windows.Forms.ToolStrip();
            this.tsbAssignScript = new System.Windows.Forms.ToolStripButton();
            this.tsbEditScript = new System.Windows.Forms.ToolStripButton();
            this.tsbClearScript = new System.Windows.Forms.ToolStripButton();

            this.dgvScripts = new System.Windows.Forms.DataGridView();
            this.colScriptEvent = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colScriptField = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colScriptResRef = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colScriptStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();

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

            this.cmsInventory = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuAddItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEditItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuOpenItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDuplicateItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuRemoveItem = new System.Windows.Forms.ToolStripMenuItem();

            this.stsEditor = new System.Windows.Forms.StatusStrip();
            this.stlStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlItems = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlInfinite = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlErrors = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlModified = new System.Windows.Forms.ToolStripStatusLabel();
            this.stpProgress = new System.Windows.Forms.ToolStripProgressBar();

            this.ofdMerchant = new System.Windows.Forms.OpenFileDialog();
            this.sfdMerchant = new System.Windows.Forms.SaveFileDialog();
            this.ofdItem = new System.Windows.Forms.OpenFileDialog();
            this.ofdScript = new System.Windows.Forms.OpenFileDialog();
            this.sfdExport = new System.Windows.Forms.SaveFileDialog();

            this.ttpEditor = new System.Windows.Forms.ToolTip(this.components);
            this.erpEditor = new System.Windows.Forms.ErrorProvider(this.components);

            this.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlResource.SuspendLayout();
            this.tlsEditor.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.spcMain)).BeginInit();
            this.spcMain.Panel1.SuspendLayout();
            this.spcMain.Panel2.SuspendLayout();
            this.spcMain.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.spcWorkspace)).BeginInit();
            this.spcWorkspace.Panel1.SuspendLayout();
            this.spcWorkspace.Panel2.SuspendLayout();
            this.spcWorkspace.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.nudMarkup)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMarkdown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudBaseValue)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picItem)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvScripts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.erpEditor)).BeginInit();

            this.tabEditor.SuspendLayout();
            this.grpIdentity.SuspendLayout();
            this.grpStore.SuspendLayout();
            this.grpPricing.SuspendLayout();
            this.grpPricePreview.SuspendLayout();
            this.grpItem.SuspendLayout();
            this.tabDiagnostics.SuspendLayout();

            //
            // pnlHeader
            //
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Size = new System.Drawing.Size(1280, 65);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSubtitle);

            this.lblTitle.Name = "lblTitle";
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font(
                "Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(35, 52, 75);
            this.lblTitle.Location = new System.Drawing.Point(12, 6);
            this.lblTitle.Text = "Merchant Editor";

            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblSubtitle.Location = new System.Drawing.Point(15, 40);
            this.lblSubtitle.Text =
                "Configure merchant templates, merchandise, prices and purchasing behaviour.";

            //
            // tlsEditor
            //
            this.tlsEditor.Name = "tlsEditor";
            this.tlsEditor.GripStyle =
                System.Windows.Forms.ToolStripGripStyle.Hidden;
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
            this.pnlResource.Name = "pnlResource";
            this.pnlResource.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;
            this.pnlResource.BackColor = System.Drawing.Color.White;
            this.pnlResource.BorderStyle =
                System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlResource.Location = new System.Drawing.Point(8, 100);
            this.pnlResource.Size = new System.Drawing.Size(1264, 40);
            this.pnlResource.Controls.Add(this.lblResource);
            this.pnlResource.Controls.Add(this.lblGame);
            this.pnlResource.Controls.Add(this.cboGame);

            this.lblResource.Name = "lblResource";
            this.lblResource.AutoEllipsis = true;
            this.lblResource.Location = new System.Drawing.Point(10, 11);
            this.lblResource.Size = new System.Drawing.Size(420, 18);
            this.lblResource.Text = "Resource: No merchant loaded";

            this.lblGame.Name = "lblGame";
            this.lblGame.AutoSize = true;
            this.lblGame.Location = new System.Drawing.Point(450, 12);
            this.lblGame.Text = "Target Game:";

            this.cboGame.Name = "cboGame";
            this.cboGame.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboGame.Items.AddRange(new object[]
            {
                "Automatic / Unspecified",
                "Knights of the Old Republic",
                "Knights of the Old Republic II"
            });
            this.cboGame.Location = new System.Drawing.Point(535, 8);
            this.cboGame.Size = new System.Drawing.Size(260, 21);

            //
            // spcMain
            //
            this.spcMain.Name = "spcMain";
            this.spcMain.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;
            this.spcMain.Orientation =
                System.Windows.Forms.Orientation.Horizontal;
            this.spcMain.Location = new System.Drawing.Point(8, 148);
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
            this.spcWorkspace.Name = "spcWorkspace";
            this.spcWorkspace.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spcWorkspace.Size = new System.Drawing.Size(1264, 390);
            this.spcWorkspace.SplitterWidth = 6;
            this.spcWorkspace.SplitterDistance = 250;
            this.spcWorkspace.Panel1MinSize = 160;
            this.spcWorkspace.Panel2MinSize = 500;
            this.spcWorkspace.IsSplitterFixed = false;
            this.spcWorkspace.Panel1.Controls.Add(this.prgSummary);
            this.spcWorkspace.Panel1.Controls.Add(this.lblSummary);
            this.spcWorkspace.Panel1.Controls.Add(this.tlsSummary);
            this.spcWorkspace.Panel2.Controls.Add(this.tabEditor);

            //
            // Merchant Summary
            //
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Text = "Merchant Summary";
            this.lblSummary.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSummary.Height = 24;
            this.lblSummary.BackColor =
                System.Drawing.SystemColors.ControlLight;
            this.lblSummary.Font = new System.Drawing.Font(
                "Microsoft Sans Serif", 8.25F,
                System.Drawing.FontStyle.Bold);
            this.lblSummary.TextAlign =
                System.Drawing.ContentAlignment.MiddleLeft;

            this.prgSummary.Name = "prgSummary";
            this.prgSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.prgSummary.HelpVisible = false;
            this.prgSummary.ToolbarVisible = false;

            this.tlsSummary.Name = "tlsSummary";
            this.tlsSummary.GripStyle =
                System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsSummary.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[]
                {
                    this.tsbRefresh,
                    this.tsbResolveItems
                });

            this.tsbRefresh.Name = "tsbRefresh";
            this.tsbRefresh.Text = "Refresh";
            this.tsbResolveItems.Name = "tsbResolveItems";
            this.tsbResolveItems.Text = "Resolve Items";

            //
            // tabEditor
            //
            this.tabEditor.Name = "tabEditor";
            this.tabEditor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabEditor.Multiline = true;
            this.tabEditor.Controls.AddRange(
                new System.Windows.Forms.Control[]
                {
                    this.tpgGeneral,
                    this.tpgPricing,
                    this.tpgInventory,
                    this.tpgItemProperties,
                    this.tpgScripts,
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
            this.tpgGeneral.Controls.Add(this.grpStore);

            this.grpIdentity.Name = "grpIdentity";
            this.grpIdentity.Text = "Merchant Identity";
            this.grpIdentity.Location = new System.Drawing.Point(8, 8);
            this.grpIdentity.Size = new System.Drawing.Size(480, 160);
            this.grpIdentity.Controls.AddRange(
                new System.Windows.Forms.Control[]
                {
                    this.lblName,
                    this.txtName,
                    this.btnLocalisedName,
                    this.lblTag,
                    this.txtTag,
                    this.lblResRef,
                    this.txtResRef
                });

            this.lblName.Name = "lblName";
            this.lblName.Text = "Localised Name:";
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
            this.lblTag.Location = new System.Drawing.Point(12, 67);

            this.txtTag.Name = "txtTag";
            this.txtTag.Location = new System.Drawing.Point(145, 64);
            this.txtTag.Size = new System.Drawing.Size(322, 20);

            this.lblResRef.Name = "lblResRef";
            this.lblResRef.Text = "Template ResRef:";
            this.lblResRef.AutoSize = true;
            this.lblResRef.Location = new System.Drawing.Point(12, 107);

            this.txtResRef.Name = "txtResRef";
            this.txtResRef.Location = new System.Drawing.Point(145, 104);
            this.txtResRef.Size = new System.Drawing.Size(322, 20);
            this.txtResRef.MaxLength = 16;

            //
            // grpStore
            //
            this.grpStore.Name = "grpStore";
            this.grpStore.Text = "Store Configuration";
            this.grpStore.Location = new System.Drawing.Point(496, 8);
            this.grpStore.Size = new System.Drawing.Size(300, 310);
            this.grpStore.Controls.Add(this.lblStoreMode);
            this.grpStore.Controls.Add(this.cboStoreMode);
            this.grpStore.Controls.Add(this.prgStore);

            this.lblStoreMode.Name = "lblStoreMode";
            this.lblStoreMode.Text = "Store Mode:";
            this.lblStoreMode.AutoSize = true;
            this.lblStoreMode.Location = new System.Drawing.Point(12, 27);

            this.cboStoreMode.Name = "cboStoreMode";
            this.cboStoreMode.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStoreMode.Items.AddRange(new object[]
            {
                "Buy and Sell",
                "Sell Only",
                "Buy Only"
            });
            this.cboStoreMode.Location = new System.Drawing.Point(12, 48);
            this.cboStoreMode.Size = new System.Drawing.Size(276, 21);

            this.prgStore.Name = "prgStore";
            this.prgStore.Location = new System.Drawing.Point(12, 80);
            this.prgStore.Size = new System.Drawing.Size(276, 218);

            //
            // tpgPricing
            //
            this.tpgPricing.Name = "tpgPricing";
            this.tpgPricing.Text = "Pricing";
            this.tpgPricing.AutoScroll = true;
            this.tpgPricing.UseVisualStyleBackColor = true;
            this.tpgPricing.Controls.Add(this.grpPricing);
            this.tpgPricing.Controls.Add(this.grpPricePreview);

            this.grpPricing.Name = "grpPricing";
            this.grpPricing.Text = "Price Configuration";
            this.grpPricing.Location = new System.Drawing.Point(8, 8);
            this.grpPricing.Size = new System.Drawing.Size(380, 180);
            this.grpPricing.Controls.AddRange(
                new System.Windows.Forms.Control[]
                {
                    this.lblMarkup,
                    this.nudMarkup,
                    this.lblMarkdown,
                    this.nudMarkdown
                });

            this.lblMarkup.Name = "lblMarkup";
            this.lblMarkup.Text = "Markup (%):";
            this.lblMarkup.AutoSize = true;
            this.lblMarkup.Location = new System.Drawing.Point(12, 37);

            this.nudMarkup.Name = "nudMarkup";
            this.nudMarkup.Location = new System.Drawing.Point(180, 34);
            this.nudMarkup.Size = new System.Drawing.Size(160, 20);
            this.nudMarkup.Maximum = 2147483647M;

            this.lblMarkdown.Name = "lblMarkdown";
            this.lblMarkdown.Text = "Markdown (%):";
            this.lblMarkdown.AutoSize = true;
            this.lblMarkdown.Location = new System.Drawing.Point(12, 77);

            this.nudMarkdown.Name = "nudMarkdown";
            this.nudMarkdown.Location = new System.Drawing.Point(180, 74);
            this.nudMarkdown.Size = new System.Drawing.Size(160, 20);
            this.nudMarkdown.Maximum = 2147483647M;

            //
            // grpPricePreview
            //
            this.grpPricePreview.Name = "grpPricePreview";
            this.grpPricePreview.Text = "Price Calculator";
            this.grpPricePreview.Location = new System.Drawing.Point(396, 8);
            this.grpPricePreview.Size = new System.Drawing.Size(400, 230);
            this.grpPricePreview.Controls.AddRange(
                new System.Windows.Forms.Control[]
                {
                    this.lblBaseValue,
                    this.nudBaseValue,
                    this.lblPurchasePrice,
                    this.txtPurchasePrice,
                    this.lblSalePrice,
                    this.txtSalePrice,
                    this.btnCalculatePrice
                });

            this.lblBaseValue.Name = "lblBaseValue";
            this.lblBaseValue.Text = "Base Item Value:";
            this.lblBaseValue.AutoSize = true;
            this.lblBaseValue.Location = new System.Drawing.Point(12, 37);

            this.nudBaseValue.Name = "nudBaseValue";
            this.nudBaseValue.Location = new System.Drawing.Point(180, 34);
            this.nudBaseValue.Size = new System.Drawing.Size(200, 20);
            this.nudBaseValue.Maximum = 4294967295M;

            this.lblPurchasePrice.Name = "lblPurchasePrice";
            this.lblPurchasePrice.Text = "Player Purchase Price:";
            this.lblPurchasePrice.AutoSize = true;
            this.lblPurchasePrice.Location = new System.Drawing.Point(12, 77);

            this.txtPurchasePrice.Name = "txtPurchasePrice";
            this.txtPurchasePrice.Location = new System.Drawing.Point(180, 74);
            this.txtPurchasePrice.Size = new System.Drawing.Size(200, 20);
            this.txtPurchasePrice.ReadOnly = true;

            this.lblSalePrice.Name = "lblSalePrice";
            this.lblSalePrice.Text = "Player Sale Price:";
            this.lblSalePrice.AutoSize = true;
            this.lblSalePrice.Location = new System.Drawing.Point(12, 117);

            this.txtSalePrice.Name = "txtSalePrice";
            this.txtSalePrice.Location = new System.Drawing.Point(180, 114);
            this.txtSalePrice.Size = new System.Drawing.Size(200, 20);
            this.txtSalePrice.ReadOnly = true;

            this.btnCalculatePrice.Name = "btnCalculatePrice";
            this.btnCalculatePrice.Text = "Calculate Prices";
            this.btnCalculatePrice.Location = new System.Drawing.Point(12, 160);
            this.btnCalculatePrice.Size = new System.Drawing.Size(368, 30);

            //
            // tpgInventory
            //
            this.tpgInventory.Name = "tpgInventory";
            this.tpgInventory.Text = "Inventory";
            this.tpgInventory.UseVisualStyleBackColor = true;
            this.tpgInventory.Controls.Add(this.lvwInventory);
            this.tpgInventory.Controls.Add(this.tlsInventory);

            this.tlsInventory.Name = "tlsInventory";
            this.tlsInventory.GripStyle =
                System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsInventory.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[]
                {
                    this.tsbAddItem,
                    this.tsbRemoveItem,
                    this.tsbDuplicateItem,
                    this.tsbOpenItem,
                    this.tsbMoveUp,
                    this.tsbMoveDown,
                    this.tsbClearInventory,
                    this.tsbValidateInventory
                });

            this.tsbAddItem.Name = "tsbAddItem";
            this.tsbAddItem.Text = "Add Item";
            this.tsbRemoveItem.Name = "tsbRemoveItem";
            this.tsbRemoveItem.Text = "Remove";
            this.tsbDuplicateItem.Name = "tsbDuplicateItem";
            this.tsbDuplicateItem.Text = "Duplicate";
            this.tsbOpenItem.Name = "tsbOpenItem";
            this.tsbOpenItem.Text = "Open Item";
            this.tsbMoveUp.Name = "tsbMoveUp";
            this.tsbMoveUp.Text = "Move Up";
            this.tsbMoveDown.Name = "tsbMoveDown";
            this.tsbMoveDown.Text = "Move Down";
            this.tsbClearInventory.Name = "tsbClearInventory";
            this.tsbClearInventory.Text = "Clear All";
            this.tsbValidateInventory.Name = "tsbValidateInventory";
            this.tsbValidateInventory.Text = "Validate Inventory";

            this.lvwInventory.Name = "lvwInventory";
            this.lvwInventory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwInventory.View = System.Windows.Forms.View.Details;
            this.lvwInventory.FullRowSelect = true;
            this.lvwInventory.GridLines = true;
            this.lvwInventory.HideSelection = false;
            this.lvwInventory.MultiSelect = false;
            this.lvwInventory.ContextMenuStrip = this.cmsInventory;
            this.lvwInventory.Columns.AddRange(
                new System.Windows.Forms.ColumnHeader[]
                {
                    this.colInventoryIndex,
                    this.colInventoryResRef,
                    this.colInventoryName,
                    this.colInventoryInfinite,
                    this.colInventoryValue,
                    this.colInventoryStatus
                });

            this.colInventoryIndex.Name = "colInventoryIndex";
            this.colInventoryIndex.Text = "Index";
            this.colInventoryIndex.Width = 60;

            this.colInventoryResRef.Name = "colInventoryResRef";
            this.colInventoryResRef.Text = "Item ResRef";
            this.colInventoryResRef.Width = 160;

            this.colInventoryName.Name = "colInventoryName";
            this.colInventoryName.Text = "Resolved Name";
            this.colInventoryName.Width = 260;

            this.colInventoryInfinite.Name = "colInventoryInfinite";
            this.colInventoryInfinite.Text = "Infinite Stock";
            this.colInventoryInfinite.Width = 100;

            this.colInventoryValue.Name = "colInventoryValue";
            this.colInventoryValue.Text = "Base Value";
            this.colInventoryValue.Width = 100;

            this.colInventoryStatus.Name = "colInventoryStatus";
            this.colInventoryStatus.Text = "Status";
            this.colInventoryStatus.Width = 160;

            //
            // tpgItemProperties
            //
            this.tpgItemProperties.Name = "tpgItemProperties";
            this.tpgItemProperties.Text = "Item Properties";
            this.tpgItemProperties.AutoScroll = true;
            this.tpgItemProperties.UseVisualStyleBackColor = true;
            this.tpgItemProperties.Controls.Add(this.grpItem);
            this.tpgItemProperties.Controls.Add(this.prgItem);

            this.grpItem.Name = "grpItem";
            this.grpItem.Text = "Selected Merchandise Entry";
            this.grpItem.Location = new System.Drawing.Point(8, 8);
            this.grpItem.Size = new System.Drawing.Size(480, 310);
            this.grpItem.Controls.AddRange(
                new System.Windows.Forms.Control[]
                {
                    this.lblItemResRef,
                    this.txtItemResRef,
                    this.btnBrowseItem,
                    this.lblItemName,
                    this.txtItemName,
                    this.chkInfiniteStock,
                    this.btnApplyItem,
                    this.btnRevertItem,
                    this.btnEditItem,
                    this.picItem
                });

            this.lblItemResRef.Name = "lblItemResRef";
            this.lblItemResRef.Text = "Item ResRef:";
            this.lblItemResRef.AutoSize = true;
            this.lblItemResRef.Location = new System.Drawing.Point(12, 27);

            this.txtItemResRef.Name = "txtItemResRef";
            this.txtItemResRef.Location = new System.Drawing.Point(145, 24);
            this.txtItemResRef.Size = new System.Drawing.Size(280, 20);
            this.txtItemResRef.MaxLength = 16;

            this.btnBrowseItem.Name = "btnBrowseItem";
            this.btnBrowseItem.Text = "...";
            this.btnBrowseItem.Location = new System.Drawing.Point(431, 22);
            this.btnBrowseItem.Size = new System.Drawing.Size(36, 24);

            this.lblItemName.Name = "lblItemName";
            this.lblItemName.Text = "Resolved Name:";
            this.lblItemName.AutoSize = true;
            this.lblItemName.Location = new System.Drawing.Point(12, 67);

            this.txtItemName.Name = "txtItemName";
            this.txtItemName.Location = new System.Drawing.Point(145, 64);
            this.txtItemName.Size = new System.Drawing.Size(322, 20);
            this.txtItemName.ReadOnly = true;

            this.chkInfiniteStock.Name = "chkInfiniteStock";
            this.chkInfiniteStock.Text = "Infinite Stock";
            this.chkInfiniteStock.AutoSize = true;
            this.chkInfiniteStock.Location = new System.Drawing.Point(145, 104);

            this.picItem.Name = "picItem";
            this.picItem.BackColor = System.Drawing.Color.FromArgb(30, 32, 35);
            this.picItem.BorderStyle =
                System.Windows.Forms.BorderStyle.FixedSingle;
            this.picItem.Location = new System.Drawing.Point(12, 140);
            this.picItem.Size = new System.Drawing.Size(120, 120);
            this.picItem.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picItem.TabStop = false;

            this.btnApplyItem.Name = "btnApplyItem";
            this.btnApplyItem.Text = "Apply Entry";
            this.btnApplyItem.Location = new System.Drawing.Point(145, 140);
            this.btnApplyItem.Size = new System.Drawing.Size(322, 28);

            this.btnRevertItem.Name = "btnRevertItem";
            this.btnRevertItem.Text = "Revert Changes";
            this.btnRevertItem.Location = new System.Drawing.Point(145, 176);
            this.btnRevertItem.Size = new System.Drawing.Size(322, 28);

            this.btnEditItem.Name = "btnEditItem";
            this.btnEditItem.Text = "Open Item Editor";
            this.btnEditItem.Location = new System.Drawing.Point(145, 212);
            this.btnEditItem.Size = new System.Drawing.Size(322, 28);

            this.prgItem.Name = "prgItem";
            this.prgItem.Location = new System.Drawing.Point(496, 8);
            this.prgItem.Size = new System.Drawing.Size(300, 310);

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
                    this.tsbEditScript,
                    this.tsbClearScript
                });

            this.tsbAssignScript.Name = "tsbAssignScript";
            this.tsbAssignScript.Text = "Assign Script";
            this.tsbEditScript.Name = "tsbEditScript";
            this.tsbEditScript.Text = "Edit Script";
            this.tsbClearScript.Name = "tsbClearScript";
            this.tsbClearScript.Text = "Clear Assignment";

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
            this.colScriptEvent.Width = 180;
            this.colScriptEvent.ReadOnly = true;

            this.colScriptField.Name = "colScriptField";
            this.colScriptField.HeaderText = "GFF Field";
            this.colScriptField.Width = 180;
            this.colScriptField.ReadOnly = true;

            this.colScriptResRef.Name = "colScriptResRef";
            this.colScriptResRef.HeaderText = "Script ResRef";
            this.colScriptResRef.MaxInputLength = 16;
            this.colScriptResRef.AutoSizeMode =
                System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;

            this.colScriptStatus.Name = "colScriptStatus";
            this.colScriptStatus.HeaderText = "Status";
            this.colScriptStatus.Width = 140;
            this.colScriptStatus.ReadOnly = true;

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
                "Odyssey Merchant Editor - Ready.\r\nNo merchant loaded.";

            //
            // cmsInventory
            //
            this.cmsInventory.Name = "cmsInventory";
            this.cmsInventory.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[]
                {
                    this.mnuAddItem,
                    this.mnuEditItem,
                    this.mnuOpenItem,
                    this.mnuDuplicateItem,
                    this.mnuRemoveItem
                });

            this.mnuAddItem.Name = "mnuAddItem";
            this.mnuAddItem.Text = "Add Item...";
            this.mnuEditItem.Name = "mnuEditItem";
            this.mnuEditItem.Text = "Edit Inventory Entry";
            this.mnuOpenItem.Name = "mnuOpenItem";
            this.mnuOpenItem.Text = "Open Item Editor";
            this.mnuDuplicateItem.Name = "mnuDuplicateItem";
            this.mnuDuplicateItem.Text = "Duplicate Entry";
            this.mnuRemoveItem.Name = "mnuRemoveItem";
            this.mnuRemoveItem.Text = "Remove Entry";

            //
            // stsEditor
            //
            this.stsEditor.Name = "stsEditor";
            this.stsEditor.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[]
                {
                    this.stlStatus,
                    this.stlItems,
                    this.stlInfinite,
                    this.stlErrors,
                    this.stlModified,
                    this.stpProgress
                });

            this.stlStatus.Name = "stlStatus";
            this.stlStatus.Text = "Ready";
            this.stlStatus.Spring = true;
            this.stlStatus.TextAlign =
                System.Drawing.ContentAlignment.MiddleLeft;

            this.stlItems.Name = "stlItems";
            this.stlItems.Text = "Items: 0";

            this.stlInfinite.Name = "stlInfinite";
            this.stlInfinite.Text = "Infinite Stock: 0";

            this.stlErrors.Name = "stlErrors";
            this.stlErrors.Text = "Errors: 0";

            this.stlModified.Name = "stlModified";
            this.stlModified.Text = "Unmodified";

            this.stpProgress.Name = "stpProgress";
            this.stpProgress.Size = new System.Drawing.Size(140, 16);

            //
            // Dialogs
            //
            this.ofdMerchant.Filter =
                "Merchant Templates (*.utm)|*.utm|All Files (*.*)|*.*";
            this.ofdMerchant.Title = "Open Merchant Template";
            this.ofdMerchant.RestoreDirectory = true;
            this.ofdMerchant.CheckFileExists = true;

            this.sfdMerchant.Filter = "Merchant Templates (*.utm)|*.utm";
            this.sfdMerchant.Title = "Save Merchant Template";
            this.sfdMerchant.DefaultExt = "utm";
            this.sfdMerchant.AddExtension = true;
            this.sfdMerchant.OverwritePrompt = true;
            this.sfdMerchant.RestoreDirectory = true;

            this.ofdItem.Filter = "Item Templates (*.uti)|*.uti";
            this.ofdItem.Title = "Select Merchandise";
            this.ofdItem.RestoreDirectory = true;
            this.ofdItem.Multiselect = true;

            this.ofdScript.Filter =
                "Script Resources (*.nss;*.ncs)|*.nss;*.ncs";
            this.ofdScript.Title = "Select Script";
            this.ofdScript.RestoreDirectory = true;

            this.sfdExport.Filter =
                "Merchant Templates (*.utm)|*.utm|" +
                "XML Documents (*.xml)|*.xml|" +
                "CSV Documents (*.csv)|*.csv";
            this.sfdExport.Title = "Export Merchant Resource";
            this.sfdExport.RestoreDirectory = true;

            this.components.Add(this.ofdMerchant, "ofdMerchant");
            this.components.Add(this.sfdMerchant, "sfdMerchant");
            this.components.Add(this.ofdItem, "ofdItem");
            this.components.Add(this.ofdScript, "ofdScript");
            this.components.Add(this.sfdExport, "sfdExport");

            //
            // ToolTip and ErrorProvider
            //
            this.ttpEditor.SetToolTip(
                this.txtResRef,
                "Merchant template resource reference. Maximum 16 characters.");

            this.ttpEditor.SetToolTip(
                this.chkInfiniteStock,
                "Configure whether this merchandise entry has unlimited stock.");

            this.ttpEditor.SetToolTip(
                this.btnCalculatePrice,
                "Preview prices using the selected game's pricing rules.");

            this.erpEditor.ContainerControl = this;
            this.erpEditor.BlinkStyle =
                System.Windows.Forms.ErrorBlinkStyle.NeverBlink;

            //
            // OdysseyMerchantEditorForm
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
            this.Name = "OdysseyMerchantEditorForm";
            this.Text = "Odyssey Desktop - Merchant Editor";

            this.Controls.Add(this.spcMain);
            this.Controls.Add(this.pnlResource);
            this.Controls.Add(this.tlsEditor);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.stsEditor);

            ((System.ComponentModel.ISupportInitialize)(this.nudMarkup)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMarkdown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudBaseValue)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picItem)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvScripts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.erpEditor)).EndInit();

            this.grpIdentity.ResumeLayout(false);
            this.grpIdentity.PerformLayout();
            this.grpStore.ResumeLayout(false);
            this.grpStore.PerformLayout();
            this.grpPricing.ResumeLayout(false);
            this.grpPricing.PerformLayout();
            this.grpPricePreview.ResumeLayout(false);
            this.grpPricePreview.PerformLayout();
            this.grpItem.ResumeLayout(false);
            this.grpItem.PerformLayout();

            this.tabEditor.ResumeLayout(false);
            this.tabDiagnostics.ResumeLayout(false);

            this.spcWorkspace.Panel1.ResumeLayout(false);
            this.spcWorkspace.Panel1.PerformLayout();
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

        private System.Windows.Forms.Label lblSummary;
        private System.Windows.Forms.PropertyGrid prgSummary;
        private System.Windows.Forms.ToolStrip tlsSummary;
        private System.Windows.Forms.ToolStripButton tsbRefresh;
        private System.Windows.Forms.ToolStripButton tsbResolveItems;

        private System.Windows.Forms.TabControl tabEditor;
        private System.Windows.Forms.TabPage tpgGeneral;
        private System.Windows.Forms.TabPage tpgPricing;
        private System.Windows.Forms.TabPage tpgInventory;
        private System.Windows.Forms.TabPage tpgItemProperties;
        private System.Windows.Forms.TabPage tpgScripts;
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

        private System.Windows.Forms.GroupBox grpStore;
        private System.Windows.Forms.Label lblStoreMode;
        private System.Windows.Forms.ComboBox cboStoreMode;
        private System.Windows.Forms.PropertyGrid prgStore;

        private System.Windows.Forms.GroupBox grpPricing;
        private System.Windows.Forms.Label lblMarkup;
        private System.Windows.Forms.NumericUpDown nudMarkup;
        private System.Windows.Forms.Label lblMarkdown;
        private System.Windows.Forms.NumericUpDown nudMarkdown;

        private System.Windows.Forms.GroupBox grpPricePreview;
        private System.Windows.Forms.Label lblBaseValue;
        private System.Windows.Forms.NumericUpDown nudBaseValue;
        private System.Windows.Forms.Label lblPurchasePrice;
        private System.Windows.Forms.TextBox txtPurchasePrice;
        private System.Windows.Forms.Label lblSalePrice;
        private System.Windows.Forms.TextBox txtSalePrice;
        private System.Windows.Forms.Button btnCalculatePrice;

        private System.Windows.Forms.ToolStrip tlsInventory;
        private System.Windows.Forms.ToolStripButton tsbAddItem;
        private System.Windows.Forms.ToolStripButton tsbRemoveItem;
        private System.Windows.Forms.ToolStripButton tsbDuplicateItem;
        private System.Windows.Forms.ToolStripButton tsbOpenItem;
        private System.Windows.Forms.ToolStripButton tsbMoveUp;
        private System.Windows.Forms.ToolStripButton tsbMoveDown;
        private System.Windows.Forms.ToolStripButton tsbClearInventory;
        private System.Windows.Forms.ToolStripButton tsbValidateInventory;

        private System.Windows.Forms.ListView lvwInventory;
        private System.Windows.Forms.ColumnHeader colInventoryIndex;
        private System.Windows.Forms.ColumnHeader colInventoryResRef;
        private System.Windows.Forms.ColumnHeader colInventoryName;
        private System.Windows.Forms.ColumnHeader colInventoryInfinite;
        private System.Windows.Forms.ColumnHeader colInventoryValue;
        private System.Windows.Forms.ColumnHeader colInventoryStatus;

        private System.Windows.Forms.GroupBox grpItem;
        private System.Windows.Forms.Label lblItemResRef;
        private System.Windows.Forms.TextBox txtItemResRef;
        private System.Windows.Forms.Button btnBrowseItem;
        private System.Windows.Forms.Label lblItemName;
        private System.Windows.Forms.TextBox txtItemName;
        private System.Windows.Forms.CheckBox chkInfiniteStock;
        private System.Windows.Forms.Button btnApplyItem;
        private System.Windows.Forms.Button btnRevertItem;
        private System.Windows.Forms.Button btnEditItem;
        private System.Windows.Forms.PropertyGrid prgItem;
        private System.Windows.Forms.PictureBox picItem;

        private System.Windows.Forms.ToolStrip tlsScripts;
        private System.Windows.Forms.ToolStripButton tsbAssignScript;
        private System.Windows.Forms.ToolStripButton tsbEditScript;
        private System.Windows.Forms.ToolStripButton tsbClearScript;

        private System.Windows.Forms.DataGridView dgvScripts;
        private System.Windows.Forms.DataGridViewTextBoxColumn colScriptEvent;
        private System.Windows.Forms.DataGridViewTextBoxColumn colScriptField;
        private System.Windows.Forms.DataGridViewTextBoxColumn colScriptResRef;
        private System.Windows.Forms.DataGridViewTextBoxColumn colScriptStatus;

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

        private System.Windows.Forms.ContextMenuStrip cmsInventory;
        private System.Windows.Forms.ToolStripMenuItem mnuAddItem;
        private System.Windows.Forms.ToolStripMenuItem mnuEditItem;
        private System.Windows.Forms.ToolStripMenuItem mnuOpenItem;
        private System.Windows.Forms.ToolStripMenuItem mnuDuplicateItem;
        private System.Windows.Forms.ToolStripMenuItem mnuRemoveItem;

        private System.Windows.Forms.StatusStrip stsEditor;
        private System.Windows.Forms.ToolStripStatusLabel stlStatus;
        private System.Windows.Forms.ToolStripStatusLabel stlItems;
        private System.Windows.Forms.ToolStripStatusLabel stlInfinite;
        private System.Windows.Forms.ToolStripStatusLabel stlErrors;
        private System.Windows.Forms.ToolStripStatusLabel stlModified;
        private System.Windows.Forms.ToolStripProgressBar stpProgress;

        private System.Windows.Forms.OpenFileDialog ofdMerchant;
        private System.Windows.Forms.SaveFileDialog sfdMerchant;
        private System.Windows.Forms.OpenFileDialog ofdItem;
        private System.Windows.Forms.OpenFileDialog ofdScript;
        private System.Windows.Forms.SaveFileDialog sfdExport;

        private System.Windows.Forms.ToolTip ttpEditor;
        private System.Windows.Forms.ErrorProvider erpEditor;
    }
}