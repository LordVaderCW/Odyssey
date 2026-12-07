
namespace OdysseyDesktop.Forms.ToolsMenu
{
    partial class OdysseyResourceConverterForm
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
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.lblFormDescription = new System.Windows.Forms.Label();
            this.tlsConverter = new System.Windows.Forms.ToolStrip();
            this.tsbAddFiles = new System.Windows.Forms.ToolStripButton();
            this.tsbAddFolder = new System.Windows.Forms.ToolStripButton();
            this.tsbRemoveSelected = new System.Windows.Forms.ToolStripButton();
            this.tsbClearQueue = new System.Windows.Forms.ToolStripButton();
            this.tlsSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbLoadPreset = new System.Windows.Forms.ToolStripButton();
            this.tsbSavePreset = new System.Windows.Forms.ToolStripButton();
            this.tsbResetSettings = new System.Windows.Forms.ToolStripButton();
            this.grpConversionConfiguration = new System.Windows.Forms.GroupBox();
            this.lblResourceCategory = new System.Windows.Forms.Label();
            this.cboResourceCategory = new System.Windows.Forms.ComboBox();
            this.lblSourceFormat = new System.Windows.Forms.Label();
            this.cboSourceFormat = new System.Windows.Forms.ComboBox();
            this.lblSourceGame = new System.Windows.Forms.Label();
            this.cboSourceGame = new System.Windows.Forms.ComboBox();
            this.lblTargetGame = new System.Windows.Forms.Label();
            this.cboTargetGame = new System.Windows.Forms.ComboBox();
            this.lblTargetFormat = new System.Windows.Forms.Label();
            this.cboTargetFormat = new System.Windows.Forms.ComboBox();
            this.lblConversionPreset = new System.Windows.Forms.Label();
            this.cboConversionPreset = new System.Windows.Forms.ComboBox();
            this.spcMain = new System.Windows.Forms.SplitContainer();
            this.spcConversion = new System.Windows.Forms.SplitContainer();
            this.lblConversionQueue = new System.Windows.Forms.Label();
            this.lvwConversionQueue = new System.Windows.Forms.ListView();
            this.colResourceName = new System.Windows.Forms.ColumnHeader();
            this.colSourceFormat = new System.Windows.Forms.ColumnHeader();
            this.colTargetFormat = new System.Windows.Forms.ColumnHeader();
            this.colResourceSize = new System.Windows.Forms.ColumnHeader();
            this.colConversionStatus = new System.Windows.Forms.ColumnHeader();
            this.colConversionProgress = new System.Windows.Forms.ColumnHeader();
            this.lblConversionSettings = new System.Windows.Forms.Label();
            this.cboSelectedResource = new System.Windows.Forms.ComboBox();
            this.prgConversionSettings = new System.Windows.Forms.PropertyGrid();
            this.tabDiagnostics = new System.Windows.Forms.TabControl();
            this.tpgOutput = new System.Windows.Forms.TabPage();
            this.tpgConversionResults = new System.Windows.Forms.TabPage();
            this.tpgValidationResults = new System.Windows.Forms.TabPage();
            this.tlsOutput = new System.Windows.Forms.ToolStrip();
            this.tsbClearOutput = new System.Windows.Forms.ToolStripButton();
            this.tsbSaveOutput = new System.Windows.Forms.ToolStripButton();
            this.rtbOutput = new System.Windows.Forms.RichTextBox();
            this.lvwConversionResults = new System.Windows.Forms.ListView();
            this.colResultResource = new System.Windows.Forms.ColumnHeader();
            this.colResultSource = new System.Windows.Forms.ColumnHeader();
            this.colResultDestination = new System.Windows.Forms.ColumnHeader();
            this.colResultDuration = new System.Windows.Forms.ColumnHeader();
            this.colResultStatus = new System.Windows.Forms.ColumnHeader();
            this.lvwValidationResults = new System.Windows.Forms.ListView();
            this.colValidationSeverity = new System.Windows.Forms.ColumnHeader();
            this.colValidationCode = new System.Windows.Forms.ColumnHeader();
            this.colValidationResource = new System.Windows.Forms.ColumnHeader();
            this.colValidationDescription = new System.Windows.Forms.ColumnHeader();
            this.grpOutputConfiguration = new System.Windows.Forms.GroupBox();
            this.lblOutputDirectory = new System.Windows.Forms.Label();
            this.txtOutputDirectory = new System.Windows.Forms.TextBox();
            this.btnBrowseOutput = new System.Windows.Forms.Button();
            this.chkPreserveDirectoryStructure = new System.Windows.Forms.CheckBox();
            this.chkOverwriteExistingFiles = new System.Windows.Forms.CheckBox();
            this.chkValidateOutput = new System.Windows.Forms.CheckBox();
            this.chkContinueOnError = new System.Windows.Forms.CheckBox();
            this.chkIncludeSubdirectories = new System.Windows.Forms.CheckBox();
            this.chkPreserveSourceFiles = new System.Windows.Forms.CheckBox();
            this.chkCreateConversionReport = new System.Windows.Forms.CheckBox();
            this.chkOpenOutputDirectory = new System.Windows.Forms.CheckBox();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.btnConvertSelected = new System.Windows.Forms.Button();
            this.btnConvertAll = new System.Windows.Forms.Button();
            this.btnCancelOperation = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.stsConverter = new System.Windows.Forms.StatusStrip();
            this.stlStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlQueuedCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlCompletedCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlFailedCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlElapsedTime = new System.Windows.Forms.ToolStripStatusLabel();
            this.stpConversionProgress = new System.Windows.Forms.ToolStripProgressBar();
            this.cmsConversionQueue = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuQueueConvertSelected = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQueueSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuQueueRemoveSelected = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQueueClear = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQueueSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuQueueMoveUp = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQueueMoveDown = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQueueSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuQueueOpenSource = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQueueOpenSourceLocation = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQueueOpenOutputLocation = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQueueCopyPath = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQueueProperties = new System.Windows.Forms.ToolStripMenuItem();
            this.ofdSourceResources = new System.Windows.Forms.OpenFileDialog();
            this.ofdConversionPreset = new System.Windows.Forms.OpenFileDialog();
            this.sfdConversionPreset = new System.Windows.Forms.SaveFileDialog();
            this.sfdConversionReport = new System.Windows.Forms.SaveFileDialog();
            this.fbdSourceDirectory = new System.Windows.Forms.FolderBrowserDialog();
            this.fbdOutputDirectory = new System.Windows.Forms.FolderBrowserDialog();
            this.erpConverter = new System.Windows.Forms.ErrorProvider(this.components);
            this.ttpConverter = new System.Windows.Forms.ToolTip(this.components);
            this.bgwConversion = new System.ComponentModel.BackgroundWorker();

            this.components.Add(this.ofdSourceResources);
            this.components.Add(this.ofdConversionPreset);
            this.components.Add(this.sfdConversionPreset);
            this.components.Add(this.sfdConversionReport);
            this.components.Add(this.fbdSourceDirectory);
            this.components.Add(this.fbdOutputDirectory);
            this.components.Add(this.bgwConversion);

            this.pnlHeader.SuspendLayout();
            this.tlsConverter.SuspendLayout();
            this.grpConversionConfiguration.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcMain)).BeginInit();
            this.spcMain.Panel1.SuspendLayout();
            this.spcMain.Panel2.SuspendLayout();
            this.spcMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcConversion)).BeginInit();
            this.spcConversion.Panel1.SuspendLayout();
            this.spcConversion.Panel2.SuspendLayout();
            this.spcConversion.SuspendLayout();
            this.tabDiagnostics.SuspendLayout();
            this.tpgOutput.SuspendLayout();
            this.tpgConversionResults.SuspendLayout();
            this.tpgValidationResults.SuspendLayout();
            this.tlsOutput.SuspendLayout();
            this.grpOutputConfiguration.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.stsConverter.SuspendLayout();
            this.cmsConversionQueue.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.erpConverter)).BeginInit();
            this.SuspendLayout();
            //
            // pnlHeader
            //
            this.pnlHeader.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.pnlHeader.BackColor = System.Drawing.SystemColors.Window;
            this.pnlHeader.Controls.Add(this.lblFormTitle);
            this.pnlHeader.Controls.Add(this.lblFormDescription);
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1050, 72);
            this.pnlHeader.TabIndex = 0;
            //
            // lblFormTitle
            //
            this.lblFormTitle.AutoSize = true;
            this.lblFormTitle.Font = new System.Drawing.Font(
                "Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblFormTitle.ForeColor = System.Drawing.Color.FromArgb(35, 52, 75);
            this.lblFormTitle.Location = new System.Drawing.Point(12, 8);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.TabIndex = 0;
            this.lblFormTitle.Text = "Resource Converter";
            //
            // lblFormDescription
            //
            this.lblFormDescription.AutoSize = true;
            this.lblFormDescription.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblFormDescription.Location = new System.Drawing.Point(15, 45);
            this.lblFormDescription.Name = "lblFormDescription";
            this.lblFormDescription.TabIndex = 1;
            this.lblFormDescription.Text =
                "Convert Odyssey Engine resources between supported game and development file formats.";
            //
            // tlsConverter
            //
            this.tlsConverter.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.tlsConverter.AutoSize = false;
            this.tlsConverter.Dock = System.Windows.Forms.DockStyle.None;
            this.tlsConverter.GripStyle =
                System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsConverter.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[] {
                    this.tsbAddFiles,
                    this.tsbAddFolder,
                    this.tsbRemoveSelected,
                    this.tsbClearQueue,
                    this.tlsSeparator1,
                    this.tsbLoadPreset,
                    this.tsbSavePreset,
                    this.tsbResetSettings});
            this.tlsConverter.Location = new System.Drawing.Point(0, 72);
            this.tlsConverter.Name = "tlsConverter";
            this.tlsConverter.Size = new System.Drawing.Size(1050, 28);
            this.tlsConverter.TabIndex = 1;
            //
            // tsbAddFiles
            //
            this.tsbAddFiles.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbAddFiles.Name = "tsbAddFiles";
            this.tsbAddFiles.Text = "Add Files...";
            //
            // tsbAddFolder
            //
            this.tsbAddFolder.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbAddFolder.Name = "tsbAddFolder";
            this.tsbAddFolder.Text = "Add Folder...";
            //
            // tsbRemoveSelected
            //
            this.tsbRemoveSelected.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRemoveSelected.Enabled = false;
            this.tsbRemoveSelected.Name = "tsbRemoveSelected";
            this.tsbRemoveSelected.Text = "Remove Selected";
            //
            // tsbClearQueue
            //
            this.tsbClearQueue.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbClearQueue.Enabled = false;
            this.tsbClearQueue.Name = "tsbClearQueue";
            this.tsbClearQueue.Text = "Clear Queue";
            //
            // tlsSeparator1
            //
            this.tlsSeparator1.Name = "tlsSeparator1";
            this.tlsSeparator1.Size = new System.Drawing.Size(6, 28);
            //
            // tsbLoadPreset
            //
            this.tsbLoadPreset.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbLoadPreset.Name = "tsbLoadPreset";
            this.tsbLoadPreset.Text = "Load Preset...";
            //
            // tsbSavePreset
            //
            this.tsbSavePreset.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbSavePreset.Name = "tsbSavePreset";
            this.tsbSavePreset.Text = "Save Preset...";
            //
            // tsbResetSettings
            //
            this.tsbResetSettings.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbResetSettings.Name = "tsbResetSettings";
            this.tsbResetSettings.Text = "Reset Settings";
            //
            // grpConversionConfiguration
            //
            this.grpConversionConfiguration.Anchor =
                ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Left |
                    System.Windows.Forms.AnchorStyles.Right));
            this.grpConversionConfiguration.Controls.Add(this.lblResourceCategory);
            this.grpConversionConfiguration.Controls.Add(this.cboResourceCategory);
            this.grpConversionConfiguration.Controls.Add(this.lblSourceFormat);
            this.grpConversionConfiguration.Controls.Add(this.cboSourceFormat);
            this.grpConversionConfiguration.Controls.Add(this.lblSourceGame);
            this.grpConversionConfiguration.Controls.Add(this.cboSourceGame);
            this.grpConversionConfiguration.Controls.Add(this.lblTargetGame);
            this.grpConversionConfiguration.Controls.Add(this.cboTargetGame);
            this.grpConversionConfiguration.Controls.Add(this.lblTargetFormat);
            this.grpConversionConfiguration.Controls.Add(this.cboTargetFormat);
            this.grpConversionConfiguration.Controls.Add(this.lblConversionPreset);
            this.grpConversionConfiguration.Controls.Add(this.cboConversionPreset);
            this.grpConversionConfiguration.Location =
                new System.Drawing.Point(12, 110);
            this.grpConversionConfiguration.Name = "grpConversionConfiguration";
            this.grpConversionConfiguration.Size =
                new System.Drawing.Size(1026, 108);
            this.grpConversionConfiguration.TabIndex = 2;
            this.grpConversionConfiguration.TabStop = false;
            this.grpConversionConfiguration.Text = "Conversion Configuration";
            //
            // lblResourceCategory
            //
            this.lblResourceCategory.AutoSize = true;
            this.lblResourceCategory.Location = new System.Drawing.Point(12, 23);
            this.lblResourceCategory.Name = "lblResourceCategory";
            this.lblResourceCategory.TabIndex = 0;
            this.lblResourceCategory.Text = "Category:";
            //
            // cboResourceCategory
            //
            this.cboResourceCategory.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboResourceCategory.FormattingEnabled = true;
            this.cboResourceCategory.Items.AddRange(new object[] {
                "All Resource Categories",
                "Textures and Images",
                "Models and Geometry",
                "Walkmeshes",
                "Structured Resources",
                "Data Tables",
                "Dialogue Resources",
                "Talk Tables",
                "Audio Resources",
                "Area Layouts",
                "Archive Resources",
                "Game Compatibility"});
            this.cboResourceCategory.Location = new System.Drawing.Point(120, 20);
            this.cboResourceCategory.Name = "cboResourceCategory";
            this.cboResourceCategory.Size = new System.Drawing.Size(365, 21);
            this.cboResourceCategory.TabIndex = 1;
            //
            // lblSourceFormat
            //
            this.lblSourceFormat.AutoSize = true;
            this.lblSourceFormat.Location = new System.Drawing.Point(12, 50);
            this.lblSourceFormat.Name = "lblSourceFormat";
            this.lblSourceFormat.TabIndex = 2;
            this.lblSourceFormat.Text = "Source Format:";
            //
            // cboSourceFormat
            //
            this.cboSourceFormat.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSourceFormat.FormattingEnabled = true;
            this.cboSourceFormat.Items.AddRange(new object[] {
                "Automatic Detection"});
            this.cboSourceFormat.Location = new System.Drawing.Point(120, 47);
            this.cboSourceFormat.Name = "cboSourceFormat";
            this.cboSourceFormat.Size = new System.Drawing.Size(365, 21);
            this.cboSourceFormat.TabIndex = 3;
            //
            // lblSourceGame
            //
            this.lblSourceGame.AutoSize = true;
            this.lblSourceGame.Location = new System.Drawing.Point(12, 77);
            this.lblSourceGame.Name = "lblSourceGame";
            this.lblSourceGame.TabIndex = 4;
            this.lblSourceGame.Text = "Source Game:";
            //
            // cboSourceGame
            //
            this.cboSourceGame.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSourceGame.FormattingEnabled = true;
            this.cboSourceGame.Items.AddRange(new object[] {
                "Automatic / Unspecified",
                "Knights of the Old Republic",
                "Knights of the Old Republic II",
                "External Resource"});
            this.cboSourceGame.Location = new System.Drawing.Point(120, 74);
            this.cboSourceGame.Name = "cboSourceGame";
            this.cboSourceGame.Size = new System.Drawing.Size(365, 21);
            this.cboSourceGame.TabIndex = 5;
            //
            // lblTargetGame
            //
            this.lblTargetGame.AutoSize = true;
            this.lblTargetGame.Location = new System.Drawing.Point(505, 23);
            this.lblTargetGame.Name = "lblTargetGame";
            this.lblTargetGame.TabIndex = 6;
            this.lblTargetGame.Text = "Target Game:";
            //
            // cboTargetGame
            //
            this.cboTargetGame.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.cboTargetGame.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTargetGame.FormattingEnabled = true;
            this.cboTargetGame.Items.AddRange(new object[] {
                "Automatic / Unspecified",
                "Knights of the Old Republic",
                "Knights of the Old Republic II",
                "External Application"});
            this.cboTargetGame.Location = new System.Drawing.Point(620, 20);
            this.cboTargetGame.Name = "cboTargetGame";
            this.cboTargetGame.Size = new System.Drawing.Size(392, 21);
            this.cboTargetGame.TabIndex = 7;
            //
            // lblTargetFormat
            //
            this.lblTargetFormat.AutoSize = true;
            this.lblTargetFormat.Location = new System.Drawing.Point(505, 50);
            this.lblTargetFormat.Name = "lblTargetFormat";
            this.lblTargetFormat.TabIndex = 8;
            this.lblTargetFormat.Text = "Target Format:";
            //
            // cboTargetFormat
            //
            this.cboTargetFormat.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.cboTargetFormat.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTargetFormat.FormattingEnabled = true;
            this.cboTargetFormat.Items.AddRange(new object[] {
                "Select a target format..."});
            this.cboTargetFormat.Location = new System.Drawing.Point(620, 47);
            this.cboTargetFormat.Name = "cboTargetFormat";
            this.cboTargetFormat.Size = new System.Drawing.Size(392, 21);
            this.cboTargetFormat.TabIndex = 9;
            //
            // lblConversionPreset
            //
            this.lblConversionPreset.AutoSize = true;
            this.lblConversionPreset.Location = new System.Drawing.Point(505, 77);
            this.lblConversionPreset.Name = "lblConversionPreset";
            this.lblConversionPreset.TabIndex = 10;
            this.lblConversionPreset.Text = "Conversion Preset:";
            //
            // cboConversionPreset
            //
            this.cboConversionPreset.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.cboConversionPreset.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboConversionPreset.FormattingEnabled = true;
            this.cboConversionPreset.Items.AddRange(new object[] {
                "Default Settings",
                "Custom Settings"});
            this.cboConversionPreset.Location = new System.Drawing.Point(620, 74);
            this.cboConversionPreset.Name = "cboConversionPreset";
            this.cboConversionPreset.Size = new System.Drawing.Size(392, 21);
            this.cboConversionPreset.TabIndex = 11;
            //
            // spcMain
            //
            this.spcMain.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.spcMain.FixedPanel = System.Windows.Forms.FixedPanel.None;
            this.spcMain.IsSplitterFixed = false;
            this.spcMain.Location = new System.Drawing.Point(12, 230);
            this.spcMain.Name = "spcMain";
            this.spcMain.Orientation =
                System.Windows.Forms.Orientation.Horizontal;
            //
            // spcMain.Panel1
            //
            this.spcMain.Panel1.Controls.Add(this.spcConversion);
            //
            // spcMain.Panel2
            //
            this.spcMain.Panel2.Controls.Add(this.tabDiagnostics);
            this.spcMain.Size = new System.Drawing.Size(1026, 286);
            this.spcMain.SplitterWidth = 6;
            this.spcMain.SplitterDistance = 190;
            this.spcMain.Panel1MinSize = 80;
            this.spcMain.Panel2MinSize = 50;
            this.spcMain.TabIndex = 3;
            //
            // spcConversion
            //
            this.spcConversion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spcConversion.FixedPanel = System.Windows.Forms.FixedPanel.None;
            this.spcConversion.IsSplitterFixed = false;
            this.spcConversion.Location = new System.Drawing.Point(0, 0);
            this.spcConversion.Name = "spcConversion";
            //
            // spcConversion.Panel1
            //
            this.spcConversion.Panel1.Controls.Add(this.lvwConversionQueue);
            this.spcConversion.Panel1.Controls.Add(this.lblConversionQueue);
            //
            // spcConversion.Panel2
            //
            this.spcConversion.Panel2.Controls.Add(this.prgConversionSettings);
            this.spcConversion.Panel2.Controls.Add(this.cboSelectedResource);
            this.spcConversion.Panel2.Controls.Add(this.lblConversionSettings);
            this.spcConversion.Size = new System.Drawing.Size(1026, 190);
            this.spcConversion.SplitterWidth = 6;
            this.spcConversion.SplitterDistance = 700;
            this.spcConversion.Panel1MinSize = 240;
            this.spcConversion.Panel2MinSize = 160;
            this.spcConversion.TabIndex = 0;
            //
            // lblConversionQueue
            //
            this.lblConversionQueue.BackColor =
                System.Drawing.SystemColors.ControlLight;
            this.lblConversionQueue.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblConversionQueue.Font = new System.Drawing.Font(
                "Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblConversionQueue.Location = new System.Drawing.Point(0, 0);
            this.lblConversionQueue.Name = "lblConversionQueue";
            this.lblConversionQueue.Padding =
                new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.lblConversionQueue.Size = new System.Drawing.Size(700, 24);
            this.lblConversionQueue.TabIndex = 0;
            this.lblConversionQueue.Text = "Conversion Queue";
            this.lblConversionQueue.TextAlign =
                System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lvwConversionQueue
            //
            this.lvwConversionQueue.AllowColumnReorder = true;
            this.lvwConversionQueue.AllowDrop = true;
            this.lvwConversionQueue.Columns.AddRange(
                new System.Windows.Forms.ColumnHeader[] {
                    this.colResourceName,
                    this.colSourceFormat,
                    this.colTargetFormat,
                    this.colResourceSize,
                    this.colConversionStatus,
                    this.colConversionProgress});
            this.lvwConversionQueue.ContextMenuStrip = this.cmsConversionQueue;
            this.lvwConversionQueue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwConversionQueue.FullRowSelect = true;
            this.lvwConversionQueue.HideSelection = false;
            this.lvwConversionQueue.Location = new System.Drawing.Point(0, 24);
            this.lvwConversionQueue.MultiSelect = true;
            this.lvwConversionQueue.Name = "lvwConversionQueue";
            this.lvwConversionQueue.ShowItemToolTips = true;
            this.lvwConversionQueue.Size = new System.Drawing.Size(700, 166);
            this.lvwConversionQueue.TabIndex = 1;
            this.lvwConversionQueue.UseCompatibleStateImageBehavior = false;
            this.lvwConversionQueue.View = System.Windows.Forms.View.Details;
            //
            // colResourceName
            //
            this.colResourceName.Text = "Resource Name";
            this.colResourceName.Width = 195;
            //
            // colSourceFormat
            //
            this.colSourceFormat.Text = "Source";
            this.colSourceFormat.Width = 80;
            //
            // colTargetFormat
            //
            this.colTargetFormat.Text = "Target";
            this.colTargetFormat.Width = 80;
            //
            // colResourceSize
            //
            this.colResourceSize.Text = "Size";
            this.colResourceSize.TextAlign =
                System.Windows.Forms.HorizontalAlignment.Right;
            this.colResourceSize.Width = 85;
            //
            // colConversionStatus
            //
            this.colConversionStatus.Text = "Status";
            this.colConversionStatus.Width = 145;
            //
            // colConversionProgress
            //
            this.colConversionProgress.Text = "Progress";
            this.colConversionProgress.Width = 90;
            //
            // lblConversionSettings
            //
            this.lblConversionSettings.BackColor =
                System.Drawing.SystemColors.ControlLight;
            this.lblConversionSettings.Dock =
                System.Windows.Forms.DockStyle.Top;
            this.lblConversionSettings.Font = new System.Drawing.Font(
                "Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblConversionSettings.Location =
                new System.Drawing.Point(0, 0);
            this.lblConversionSettings.Name = "lblConversionSettings";
            this.lblConversionSettings.Padding =
                new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.lblConversionSettings.Size = new System.Drawing.Size(320, 24);
            this.lblConversionSettings.TabIndex = 0;
            this.lblConversionSettings.Text = "Conversion Settings";
            this.lblConversionSettings.TextAlign =
                System.Drawing.ContentAlignment.MiddleLeft;
            //
            // cboSelectedResource
            //
            this.cboSelectedResource.Dock = System.Windows.Forms.DockStyle.Top;
            this.cboSelectedResource.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSelectedResource.FormattingEnabled = true;
            this.cboSelectedResource.Items.AddRange(new object[] {
                "Global Conversion Settings"});
            this.cboSelectedResource.Location = new System.Drawing.Point(0, 24);
            this.cboSelectedResource.Name = "cboSelectedResource";
            this.cboSelectedResource.Size = new System.Drawing.Size(320, 21);
            this.cboSelectedResource.TabIndex = 1;
            //
            // prgConversionSettings
            //
            this.prgConversionSettings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.prgConversionSettings.HelpVisible = true;
            this.prgConversionSettings.Location =
                new System.Drawing.Point(0, 45);
            this.prgConversionSettings.Name = "prgConversionSettings";
            this.prgConversionSettings.PropertySort =
                System.Windows.Forms.PropertySort.Categorized;
            this.prgConversionSettings.Size = new System.Drawing.Size(320, 145);
            this.prgConversionSettings.TabIndex = 2;
            this.prgConversionSettings.ToolbarVisible = true;
            //
            // tabDiagnostics
            //
            this.tabDiagnostics.Controls.Add(this.tpgOutput);
            this.tabDiagnostics.Controls.Add(this.tpgConversionResults);
            this.tabDiagnostics.Controls.Add(this.tpgValidationResults);
            this.tabDiagnostics.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabDiagnostics.Location = new System.Drawing.Point(0, 0);
            this.tabDiagnostics.Name = "tabDiagnostics";
            this.tabDiagnostics.SelectedIndex = 0;
            this.tabDiagnostics.Size = new System.Drawing.Size(1026, 90);
            this.tabDiagnostics.TabIndex = 0;
            //
            // tpgOutput
            //
            this.tpgOutput.Controls.Add(this.rtbOutput);
            this.tpgOutput.Controls.Add(this.tlsOutput);
            this.tpgOutput.Location = new System.Drawing.Point(4, 22);
            this.tpgOutput.Name = "tpgOutput";
            this.tpgOutput.Padding = new System.Windows.Forms.Padding(3);
            this.tpgOutput.Size = new System.Drawing.Size(1018, 64);
            this.tpgOutput.TabIndex = 0;
            this.tpgOutput.Text = "Output";
            this.tpgOutput.UseVisualStyleBackColor = true;
            //
            // tlsOutput
            //
            this.tlsOutput.GripStyle =
                System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsOutput.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[] {
                    this.tsbClearOutput,
                    this.tsbSaveOutput});
            this.tlsOutput.Location = new System.Drawing.Point(3, 3);
            this.tlsOutput.Name = "tlsOutput";
            this.tlsOutput.Size = new System.Drawing.Size(1012, 25);
            this.tlsOutput.TabIndex = 0;
            //
            // tsbClearOutput
            //
            this.tsbClearOutput.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbClearOutput.Name = "tsbClearOutput";
            this.tsbClearOutput.Text = "Clear Output";
            //
            // tsbSaveOutput
            //
            this.tsbSaveOutput.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbSaveOutput.Name = "tsbSaveOutput";
            this.tsbSaveOutput.Text = "Save Output...";
            //
            // rtbOutput
            //
            this.rtbOutput.BackColor = System.Drawing.SystemColors.Window;
            this.rtbOutput.BorderStyle =
                System.Windows.Forms.BorderStyle.FixedSingle;
            this.rtbOutput.DetectUrls = false;
            this.rtbOutput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbOutput.Font = new System.Drawing.Font("Consolas", 9F);
            this.rtbOutput.Location = new System.Drawing.Point(3, 28);
            this.rtbOutput.Name = "rtbOutput";
            this.rtbOutput.ReadOnly = true;
            this.rtbOutput.ScrollBars =
                System.Windows.Forms.RichTextBoxScrollBars.Both;
            this.rtbOutput.Size = new System.Drawing.Size(1012, 33);
            this.rtbOutput.TabIndex = 1;
            this.rtbOutput.Text = "Odyssey Resource Converter - Ready.";
            this.rtbOutput.WordWrap = false;
            //
            // tpgConversionResults
            //
            this.tpgConversionResults.Controls.Add(this.lvwConversionResults);
            this.tpgConversionResults.Location =
                new System.Drawing.Point(4, 22);
            this.tpgConversionResults.Name = "tpgConversionResults";
            this.tpgConversionResults.Padding =
                new System.Windows.Forms.Padding(3);
            this.tpgConversionResults.Size =
                new System.Drawing.Size(1018, 64);
            this.tpgConversionResults.TabIndex = 1;
            this.tpgConversionResults.Text = "Conversion Results";
            this.tpgConversionResults.UseVisualStyleBackColor = true;
            //
            // lvwConversionResults
            //
            this.lvwConversionResults.AllowColumnReorder = true;
            this.lvwConversionResults.Columns.AddRange(
                new System.Windows.Forms.ColumnHeader[] {
                    this.colResultResource,
                    this.colResultSource,
                    this.colResultDestination,
                    this.colResultDuration,
                    this.colResultStatus});
            this.lvwConversionResults.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.lvwConversionResults.FullRowSelect = true;
            this.lvwConversionResults.GridLines = true;
            this.lvwConversionResults.HideSelection = false;
            this.lvwConversionResults.Location =
                new System.Drawing.Point(3, 3);
            this.lvwConversionResults.Name = "lvwConversionResults";
            this.lvwConversionResults.ShowItemToolTips = true;
            this.lvwConversionResults.Size =
                new System.Drawing.Size(1012, 58);
            this.lvwConversionResults.TabIndex = 0;
            this.lvwConversionResults.UseCompatibleStateImageBehavior = false;
            this.lvwConversionResults.View =
                System.Windows.Forms.View.Details;
            //
            // colResultResource
            //
            this.colResultResource.Text = "Resource";
            this.colResultResource.Width = 180;
            //
            // colResultSource
            //
            this.colResultSource.Text = "Source File";
            this.colResultSource.Width = 250;
            //
            // colResultDestination
            //
            this.colResultDestination.Text = "Destination File";
            this.colResultDestination.Width = 300;
            //
            // colResultDuration
            //
            this.colResultDuration.Text = "Duration";
            this.colResultDuration.Width = 100;
            //
            // colResultStatus
            //
            this.colResultStatus.Text = "Status";
            this.colResultStatus.Width = 150;
            //
            // tpgValidationResults
            //
            this.tpgValidationResults.Controls.Add(this.lvwValidationResults);
            this.tpgValidationResults.Location =
                new System.Drawing.Point(4, 22);
            this.tpgValidationResults.Name = "tpgValidationResults";
            this.tpgValidationResults.Padding =
                new System.Windows.Forms.Padding(3);
            this.tpgValidationResults.Size =
                new System.Drawing.Size(1018, 64);
            this.tpgValidationResults.TabIndex = 2;
            this.tpgValidationResults.Text = "Validation Results";
            this.tpgValidationResults.UseVisualStyleBackColor = true;
            //
            // lvwValidationResults
            //
            this.lvwValidationResults.AllowColumnReorder = true;
            this.lvwValidationResults.Columns.AddRange(
                new System.Windows.Forms.ColumnHeader[] {
                    this.colValidationSeverity,
                    this.colValidationCode,
                    this.colValidationResource,
                    this.colValidationDescription});
            this.lvwValidationResults.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.lvwValidationResults.FullRowSelect = true;
            this.lvwValidationResults.GridLines = true;
            this.lvwValidationResults.HideSelection = false;
            this.lvwValidationResults.Location =
                new System.Drawing.Point(3, 3);
            this.lvwValidationResults.Name = "lvwValidationResults";
            this.lvwValidationResults.ShowItemToolTips = true;
            this.lvwValidationResults.Size =
                new System.Drawing.Size(1012, 58);
            this.lvwValidationResults.TabIndex = 0;
            this.lvwValidationResults.UseCompatibleStateImageBehavior = false;
            this.lvwValidationResults.View =
                System.Windows.Forms.View.Details;
            //
            // colValidationSeverity
            //
            this.colValidationSeverity.Text = "Severity";
            this.colValidationSeverity.Width = 85;
            //
            // colValidationCode
            //
            this.colValidationCode.Text = "Code";
            this.colValidationCode.Width = 100;
            //
            // colValidationResource
            //
            this.colValidationResource.Text = "Resource";
            this.colValidationResource.Width = 220;
            //
            // colValidationDescription
            //
            this.colValidationDescription.Text = "Description";
            this.colValidationDescription.Width = 580;
            //
            // grpOutputConfiguration
            //
            this.grpOutputConfiguration.Anchor =
                ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Bottom |
                    System.Windows.Forms.AnchorStyles.Left |
                    System.Windows.Forms.AnchorStyles.Right));
            this.grpOutputConfiguration.Controls.Add(this.lblOutputDirectory);
            this.grpOutputConfiguration.Controls.Add(this.txtOutputDirectory);
            this.grpOutputConfiguration.Controls.Add(this.btnBrowseOutput);
            this.grpOutputConfiguration.Controls.Add(
                this.chkPreserveDirectoryStructure);
            this.grpOutputConfiguration.Controls.Add(
                this.chkOverwriteExistingFiles);
            this.grpOutputConfiguration.Controls.Add(this.chkValidateOutput);
            this.grpOutputConfiguration.Controls.Add(this.chkContinueOnError);
            this.grpOutputConfiguration.Controls.Add(
                this.chkIncludeSubdirectories);
            this.grpOutputConfiguration.Controls.Add(this.chkPreserveSourceFiles);
            this.grpOutputConfiguration.Controls.Add(
                this.chkCreateConversionReport);
            this.grpOutputConfiguration.Controls.Add(
                this.chkOpenOutputDirectory);
            this.grpOutputConfiguration.Location =
                new System.Drawing.Point(12, 526);
            this.grpOutputConfiguration.Name = "grpOutputConfiguration";
            this.grpOutputConfiguration.Size =
                new System.Drawing.Size(1026, 92);
            this.grpOutputConfiguration.TabIndex = 4;
            this.grpOutputConfiguration.TabStop = false;
            this.grpOutputConfiguration.Text = "Output Configuration";
            //
            // lblOutputDirectory
            //
            this.lblOutputDirectory.AutoSize = true;
            this.lblOutputDirectory.Location = new System.Drawing.Point(12, 23);
            this.lblOutputDirectory.Name = "lblOutputDirectory";
            this.lblOutputDirectory.TabIndex = 0;
            this.lblOutputDirectory.Text = "Destination:";
            //
            // txtOutputDirectory
            //
            this.txtOutputDirectory.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.txtOutputDirectory.Location =
                new System.Drawing.Point(120, 20);
            this.txtOutputDirectory.Name = "txtOutputDirectory";
            this.txtOutputDirectory.Size = new System.Drawing.Size(796, 20);
            this.txtOutputDirectory.TabIndex = 1;
            //
            // btnBrowseOutput
            //
            this.btnBrowseOutput.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right));
            this.btnBrowseOutput.Location = new System.Drawing.Point(922, 18);
            this.btnBrowseOutput.Name = "btnBrowseOutput";
            this.btnBrowseOutput.Size = new System.Drawing.Size(90, 24);
            this.btnBrowseOutput.TabIndex = 2;
            this.btnBrowseOutput.Text = "Browse...";
            this.btnBrowseOutput.UseVisualStyleBackColor = true;
            //
            // chkPreserveDirectoryStructure
            //
            this.chkPreserveDirectoryStructure.AutoSize = true;
            this.chkPreserveDirectoryStructure.Checked = true;
            this.chkPreserveDirectoryStructure.CheckState =
                System.Windows.Forms.CheckState.Checked;
            this.chkPreserveDirectoryStructure.Location =
                new System.Drawing.Point(12, 48);
            this.chkPreserveDirectoryStructure.Name =
                "chkPreserveDirectoryStructure";
            this.chkPreserveDirectoryStructure.TabIndex = 3;
            this.chkPreserveDirectoryStructure.Text =
                "Preserve directory structure";
            this.chkPreserveDirectoryStructure.UseVisualStyleBackColor = true;
            //
            // chkOverwriteExistingFiles
            //
            this.chkOverwriteExistingFiles.AutoSize = true;
            this.chkOverwriteExistingFiles.Location =
                new System.Drawing.Point(245, 48);
            this.chkOverwriteExistingFiles.Name = "chkOverwriteExistingFiles";
            this.chkOverwriteExistingFiles.TabIndex = 4;
            this.chkOverwriteExistingFiles.Text = "Overwrite existing files";
            this.chkOverwriteExistingFiles.UseVisualStyleBackColor = true;
            //
            // chkValidateOutput
            //
            this.chkValidateOutput.AutoSize = true;
            this.chkValidateOutput.Checked = true;
            this.chkValidateOutput.CheckState =
                System.Windows.Forms.CheckState.Checked;
            this.chkValidateOutput.Location =
                new System.Drawing.Point(470, 48);
            this.chkValidateOutput.Name = "chkValidateOutput";
            this.chkValidateOutput.TabIndex = 5;
            this.chkValidateOutput.Text = "Validate converted resources";
            this.chkValidateOutput.UseVisualStyleBackColor = true;
            //
            // chkContinueOnError
            //
            this.chkContinueOnError.AutoSize = true;
            this.chkContinueOnError.Checked = true;
            this.chkContinueOnError.CheckState =
                System.Windows.Forms.CheckState.Checked;
            this.chkContinueOnError.Location =
                new System.Drawing.Point(715, 48);
            this.chkContinueOnError.Name = "chkContinueOnError";
            this.chkContinueOnError.TabIndex = 6;
            this.chkContinueOnError.Text = "Continue on error";
            this.chkContinueOnError.UseVisualStyleBackColor = true;
            //
            // chkIncludeSubdirectories
            //
            this.chkIncludeSubdirectories.AutoSize = true;
            this.chkIncludeSubdirectories.Checked = true;
            this.chkIncludeSubdirectories.CheckState =
                System.Windows.Forms.CheckState.Checked;
            this.chkIncludeSubdirectories.Location =
                new System.Drawing.Point(12, 69);
            this.chkIncludeSubdirectories.Name = "chkIncludeSubdirectories";
            this.chkIncludeSubdirectories.TabIndex = 7;
            this.chkIncludeSubdirectories.Text = "Include subdirectories";
            this.chkIncludeSubdirectories.UseVisualStyleBackColor = true;
            //
            // chkPreserveSourceFiles
            //
            this.chkPreserveSourceFiles.AutoSize = true;
            this.chkPreserveSourceFiles.Checked = true;
            this.chkPreserveSourceFiles.CheckState =
                System.Windows.Forms.CheckState.Checked;
            this.chkPreserveSourceFiles.Location =
                new System.Drawing.Point(245, 69);
            this.chkPreserveSourceFiles.Name = "chkPreserveSourceFiles";
            this.chkPreserveSourceFiles.TabIndex = 8;
            this.chkPreserveSourceFiles.Text = "Preserve source files";
            this.chkPreserveSourceFiles.UseVisualStyleBackColor = true;
            //
            // chkCreateConversionReport
            //
            this.chkCreateConversionReport.AutoSize = true;
            this.chkCreateConversionReport.Checked = true;
            this.chkCreateConversionReport.CheckState =
                System.Windows.Forms.CheckState.Checked;
            this.chkCreateConversionReport.Location =
                new System.Drawing.Point(470, 69);
            this.chkCreateConversionReport.Name = "chkCreateConversionReport";
            this.chkCreateConversionReport.TabIndex = 9;
            this.chkCreateConversionReport.Text = "Create conversion report";
            this.chkCreateConversionReport.UseVisualStyleBackColor = true;
            //
            // chkOpenOutputDirectory
            //
            this.chkOpenOutputDirectory.AutoSize = true;
            this.chkOpenOutputDirectory.Location =
                new System.Drawing.Point(715, 69);
            this.chkOpenOutputDirectory.Name = "chkOpenOutputDirectory";
            this.chkOpenOutputDirectory.TabIndex = 10;
            this.chkOpenOutputDirectory.Text = "Open destination when complete";
            this.chkOpenOutputDirectory.UseVisualStyleBackColor = true;
            //
            // pnlFooter
            //
            this.pnlFooter.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.pnlFooter.Controls.Add(this.btnConvertSelected);
            this.pnlFooter.Controls.Add(this.btnConvertAll);
            this.pnlFooter.Controls.Add(this.btnCancelOperation);
            this.pnlFooter.Controls.Add(this.btnClose);
            this.pnlFooter.Location = new System.Drawing.Point(12, 624);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(1026, 32);
            this.pnlFooter.TabIndex = 5;
            //
            // btnConvertSelected
            //
            this.btnConvertSelected.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right));
            this.btnConvertSelected.Enabled = false;
            this.btnConvertSelected.Location =
                new System.Drawing.Point(530, 2);
            this.btnConvertSelected.Name = "btnConvertSelected";
            this.btnConvertSelected.Size = new System.Drawing.Size(130, 28);
            this.btnConvertSelected.TabIndex = 0;
            this.btnConvertSelected.Text = "Convert Selected";
            this.btnConvertSelected.UseVisualStyleBackColor = true;
            //
            // btnConvertAll
            //
            this.btnConvertAll.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right));
            this.btnConvertAll.Enabled = false;
            this.btnConvertAll.Location = new System.Drawing.Point(666, 2);
            this.btnConvertAll.Name = "btnConvertAll";
            this.btnConvertAll.Size = new System.Drawing.Size(110, 28);
            this.btnConvertAll.TabIndex = 1;
            this.btnConvertAll.Text = "Convert All";
            this.btnConvertAll.UseVisualStyleBackColor = true;
            //
            // btnCancelOperation
            //
            this.btnCancelOperation.Anchor =
                ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Right));
            this.btnCancelOperation.Enabled = false;
            this.btnCancelOperation.Location =
                new System.Drawing.Point(782, 2);
            this.btnCancelOperation.Name = "btnCancelOperation";
            this.btnCancelOperation.Size = new System.Drawing.Size(132, 28);
            this.btnCancelOperation.TabIndex = 2;
            this.btnCancelOperation.Text = "Cancel Operation";
            this.btnCancelOperation.UseVisualStyleBackColor = true;
            //
            // btnClose
            //
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right));
            this.btnClose.DialogResult =
                System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.Location = new System.Drawing.Point(920, 2);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(106, 28);
            this.btnClose.TabIndex = 3;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            //
            // stsConverter
            //
            this.stsConverter.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[] {
                    this.stlStatus,
                    this.stlQueuedCount,
                    this.stlCompletedCount,
                    this.stlFailedCount,
                    this.stlElapsedTime,
                    this.stpConversionProgress});
            this.stsConverter.Location = new System.Drawing.Point(0, 662);
            this.stsConverter.Name = "stsConverter";
            this.stsConverter.Size = new System.Drawing.Size(1050, 22);
            this.stsConverter.TabIndex = 6;
            //
            // stlStatus
            //
            this.stlStatus.Name = "stlStatus";
            this.stlStatus.Spring = true;
            this.stlStatus.Text = "Ready";
            this.stlStatus.TextAlign =
                System.Drawing.ContentAlignment.MiddleLeft;
            //
            // stlQueuedCount
            //
            this.stlQueuedCount.Name = "stlQueuedCount";
            this.stlQueuedCount.Text = "Queued: 0";
            //
            // stlCompletedCount
            //
            this.stlCompletedCount.Name = "stlCompletedCount";
            this.stlCompletedCount.Text = "Completed: 0";
            //
            // stlFailedCount
            //
            this.stlFailedCount.Name = "stlFailedCount";
            this.stlFailedCount.Text = "Failed: 0";
            //
            // stlElapsedTime
            //
            this.stlElapsedTime.Name = "stlElapsedTime";
            this.stlElapsedTime.Text = "Elapsed: 00:00:00";
            //
            // stpConversionProgress
            //
            this.stpConversionProgress.Name = "stpConversionProgress";
            this.stpConversionProgress.Size =
                new System.Drawing.Size(150, 16);
            //
            // cmsConversionQueue
            //
            this.cmsConversionQueue.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[] {
                    this.mnuQueueConvertSelected,
                    this.mnuQueueSeparator1,
                    this.mnuQueueRemoveSelected,
                    this.mnuQueueClear,
                    this.mnuQueueSeparator2,
                    this.mnuQueueMoveUp,
                    this.mnuQueueMoveDown,
                    this.mnuQueueSeparator3,
                    this.mnuQueueOpenSource,
                    this.mnuQueueOpenSourceLocation,
                    this.mnuQueueOpenOutputLocation,
                    this.mnuQueueCopyPath,
                    this.mnuQueueProperties});
            this.cmsConversionQueue.Name = "cmsConversionQueue";
            this.cmsConversionQueue.Size =
                new System.Drawing.Size(221, 242);
            //
            // mnuQueueConvertSelected
            //
            this.mnuQueueConvertSelected.Enabled = false;
            this.mnuQueueConvertSelected.Name = "mnuQueueConvertSelected";
            this.mnuQueueConvertSelected.Text = "Convert Selected";
            //
            // mnuQueueSeparator1
            //
            this.mnuQueueSeparator1.Name = "mnuQueueSeparator1";
            //
            // mnuQueueRemoveSelected
            //
            this.mnuQueueRemoveSelected.Enabled = false;
            this.mnuQueueRemoveSelected.Name = "mnuQueueRemoveSelected";
            this.mnuQueueRemoveSelected.Text = "Remove Selected";
            //
            // mnuQueueClear
            //
            this.mnuQueueClear.Enabled = false;
            this.mnuQueueClear.Name = "mnuQueueClear";
            this.mnuQueueClear.Text = "Clear Conversion Queue";
            //
            // mnuQueueSeparator2
            //
            this.mnuQueueSeparator2.Name = "mnuQueueSeparator2";
            //
            // mnuQueueMoveUp
            //
            this.mnuQueueMoveUp.Enabled = false;
            this.mnuQueueMoveUp.Name = "mnuQueueMoveUp";
            this.mnuQueueMoveUp.Text = "Move Up";
            //
            // mnuQueueMoveDown
            //
            this.mnuQueueMoveDown.Enabled = false;
            this.mnuQueueMoveDown.Name = "mnuQueueMoveDown";
            this.mnuQueueMoveDown.Text = "Move Down";
            //
            // mnuQueueSeparator3
            //
            this.mnuQueueSeparator3.Name = "mnuQueueSeparator3";
            //
            // mnuQueueOpenSource
            //
            this.mnuQueueOpenSource.Enabled = false;
            this.mnuQueueOpenSource.Name = "mnuQueueOpenSource";
            this.mnuQueueOpenSource.Text = "Open Source Resource";
            //
            // mnuQueueOpenSourceLocation
            //
            this.mnuQueueOpenSourceLocation.Enabled = false;
            this.mnuQueueOpenSourceLocation.Name =
                "mnuQueueOpenSourceLocation";
            this.mnuQueueOpenSourceLocation.Text = "Open Source Location";
            //
            // mnuQueueOpenOutputLocation
            //
            this.mnuQueueOpenOutputLocation.Enabled = false;
            this.mnuQueueOpenOutputLocation.Name =
                "mnuQueueOpenOutputLocation";
            this.mnuQueueOpenOutputLocation.Text = "Open Output Location";
            //
            // mnuQueueCopyPath
            //
            this.mnuQueueCopyPath.Enabled = false;
            this.mnuQueueCopyPath.Name = "mnuQueueCopyPath";
            this.mnuQueueCopyPath.Text = "Copy Resource Path";
            //
            // mnuQueueProperties
            //
            this.mnuQueueProperties.Enabled = false;
            this.mnuQueueProperties.Name = "mnuQueueProperties";
            this.mnuQueueProperties.Text = "Conversion Properties";
            //
            // ofdSourceResources
            //
            this.ofdSourceResources.AddExtension = false;
            this.ofdSourceResources.CheckFileExists = true;
            this.ofdSourceResources.CheckPathExists = true;
            this.ofdSourceResources.Filter =
                "All Resource Files (*.*)|*.*|" +
                "Texture Resources|*.tpc;*.tga;*.txi;*.png;*.dds;*.bmp|" +
                "Model Resources|*.mdl;*.mdx;*.obj;*.fbx|" +
                "Walkmesh Resources|*.wok;*.pwk;*.dwk|" +
                "Structured Resources|*.gff;*.utc;*.uti;*.utp;*.are;*.git;" +
                "*.ifo;*.utd;*.utm;*.uts;*.ute;*.utt;*.utw;*.jrl|" +
                "Data Tables|*.2da;*.csv;*.tsv|" +
                "Dialogue Resources|*.dlg|" +
                "Talk Tables|*.tlk|" +
                "Audio Resources|*.wav;*.mp3;*.ogg|" +
                "Area Layouts|*.lyt;*.vis|" +
                "Archive Resources|*.erf;*.rim;*.mod|" +
                "Interchange Resources|*.xml;*.json";
            this.ofdSourceResources.Multiselect = true;
            this.ofdSourceResources.RestoreDirectory = true;
            this.ofdSourceResources.Title = "Select Resources for Conversion";
            this.ofdSourceResources.ValidateNames = true;
            //
            // ofdConversionPreset
            //
            this.ofdConversionPreset.CheckFileExists = true;
            this.ofdConversionPreset.CheckPathExists = true;
            this.ofdConversionPreset.DefaultExt = "odconv";
            this.ofdConversionPreset.Filter =
                "Odyssey Conversion Presets (*.odconv)|*.odconv|" +
                "All Files (*.*)|*.*";
            this.ofdConversionPreset.Multiselect = false;
            this.ofdConversionPreset.RestoreDirectory = true;
            this.ofdConversionPreset.Title = "Load Conversion Preset";
            //
            // sfdConversionPreset
            //
            this.sfdConversionPreset.AddExtension = true;
            this.sfdConversionPreset.CheckPathExists = true;
            this.sfdConversionPreset.DefaultExt = "odconv";
            this.sfdConversionPreset.Filter =
                "Odyssey Conversion Presets (*.odconv)|*.odconv";
            this.sfdConversionPreset.OverwritePrompt = true;
            this.sfdConversionPreset.RestoreDirectory = true;
            this.sfdConversionPreset.Title = "Save Conversion Preset";
            this.sfdConversionPreset.ValidateNames = true;
            //
            // sfdConversionReport
            //
            this.sfdConversionReport.AddExtension = true;
            this.sfdConversionReport.CheckPathExists = true;
            this.sfdConversionReport.DefaultExt = "log";
            this.sfdConversionReport.FileName = "OdysseyConversionReport";
            this.sfdConversionReport.Filter =
                "Log Files (*.log)|*.log|" +
                "Text Files (*.txt)|*.txt|" +
                "CSV Files (*.csv)|*.csv|" +
                "XML Files (*.xml)|*.xml|" +
                "JSON Files (*.json)|*.json";
            this.sfdConversionReport.OverwritePrompt = true;
            this.sfdConversionReport.RestoreDirectory = true;
            this.sfdConversionReport.Title = "Save Conversion Report";
            this.sfdConversionReport.ValidateNames = true;
            //
            // fbdSourceDirectory
            //
            this.fbdSourceDirectory.Description =
                "Select a directory containing resources to convert.";
            this.fbdSourceDirectory.ShowNewFolderButton = false;
            //
            // fbdOutputDirectory
            //
            this.fbdOutputDirectory.Description =
                "Select the destination directory for converted resources.";
            this.fbdOutputDirectory.ShowNewFolderButton = true;
            //
            // erpConverter
            //
            this.erpConverter.BlinkStyle =
                System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.erpConverter.ContainerControl = this;
            //
            // ttpConverter
            //
            this.ttpConverter.AutoPopDelay = 5000;
            this.ttpConverter.InitialDelay = 500;
            this.ttpConverter.ReshowDelay = 100;
            this.ttpConverter.ShowAlways = true;
            this.ttpConverter.SetToolTip(
                this.cboResourceCategory,
                "Select the category of resources to convert.");
            this.ttpConverter.SetToolTip(
                this.cboSourceFormat,
                "Specify the source resource format or enable automatic detection.");
            this.ttpConverter.SetToolTip(
                this.cboTargetFormat,
                "Select a compatible destination resource format.");
            this.ttpConverter.SetToolTip(
                this.cboSourceGame,
                "Specify the game or application associated with the source resource.");
            this.ttpConverter.SetToolTip(
                this.cboTargetGame,
                "Specify the intended destination game or external application.");
            this.ttpConverter.SetToolTip(
                this.cboConversionPreset,
                "Apply a saved configuration of conversion settings.");
            this.ttpConverter.SetToolTip(
                this.lvwConversionQueue,
                "Displays resources queued for conversion.");
            this.ttpConverter.SetToolTip(
                this.cboSelectedResource,
                "Select global settings or settings for an individual resource.");
            this.ttpConverter.SetToolTip(
                this.prgConversionSettings,
                "Configure format-specific conversion properties.");
            this.ttpConverter.SetToolTip(
                this.txtOutputDirectory,
                "Specify the destination directory for converted resources.");
            this.ttpConverter.SetToolTip(
                this.chkPreserveDirectoryStructure,
                "Retain relative source directory paths in the destination.");
            this.ttpConverter.SetToolTip(
                this.chkOverwriteExistingFiles,
                "Allow existing destination files to be replaced.");
            this.ttpConverter.SetToolTip(
                this.chkValidateOutput,
                "Validate converted resources before reporting successful completion.");
            this.ttpConverter.SetToolTip(
                this.chkContinueOnError,
                "Continue processing remaining resources if an individual conversion fails.");
            this.ttpConverter.SetToolTip(
                this.chkIncludeSubdirectories,
                "Include nested directories when adding a source folder.");
            this.ttpConverter.SetToolTip(
                this.chkPreserveSourceFiles,
                "Retain original source resources after conversion.");
            this.ttpConverter.SetToolTip(
                this.chkCreateConversionReport,
                "Generate a report containing conversion results and diagnostics.");
            this.ttpConverter.SetToolTip(
                this.chkOpenOutputDirectory,
                "Open the destination directory when conversion completes.");
            this.ttpConverter.SetToolTip(
                this.btnConvertSelected,
                "Convert only the selected resources.");
            this.ttpConverter.SetToolTip(
                this.btnConvertAll,
                "Convert all eligible resources in the conversion queue.");
            this.ttpConverter.SetToolTip(
                this.btnCancelOperation,
                "Request cancellation of the current conversion operation.");
            //
            // bgwConversion
            //
            this.bgwConversion.WorkerReportsProgress = true;
            this.bgwConversion.WorkerSupportsCancellation = true;
            //
            // OdysseyResourceConverterForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(1050, 684);
            this.Controls.Add(this.spcMain);
            this.Controls.Add(this.grpConversionConfiguration);
            this.Controls.Add(this.grpOutputConfiguration);
            this.Controls.Add(this.tlsConverter);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.stsConverter);
            this.FormBorderStyle =
                System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(1000, 610);
            this.Name = "OdysseyResourceConverterForm";
            this.ShowInTaskbar = false;
            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Odyssey Desktop - Resource Converter";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.tlsConverter.ResumeLayout(false);
            this.tlsConverter.PerformLayout();
            this.grpConversionConfiguration.ResumeLayout(false);
            this.grpConversionConfiguration.PerformLayout();
            this.spcMain.Panel1.ResumeLayout(false);
            this.spcMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcMain)).EndInit();
            this.spcMain.ResumeLayout(false);
            this.spcConversion.Panel1.ResumeLayout(false);
            this.spcConversion.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcConversion)).EndInit();
            this.spcConversion.ResumeLayout(false);
            this.tabDiagnostics.ResumeLayout(false);
            this.tpgOutput.ResumeLayout(false);
            this.tpgOutput.PerformLayout();
            this.tpgConversionResults.ResumeLayout(false);
            this.tpgValidationResults.ResumeLayout(false);
            this.tlsOutput.ResumeLayout(false);
            this.tlsOutput.PerformLayout();
            this.grpOutputConfiguration.ResumeLayout(false);
            this.grpOutputConfiguration.PerformLayout();
            this.pnlFooter.ResumeLayout(false);
            this.stsConverter.ResumeLayout(false);
            this.stsConverter.PerformLayout();
            this.cmsConversionQueue.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.erpConverter)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblFormTitle;
        private System.Windows.Forms.Label lblFormDescription;

        private System.Windows.Forms.ToolStrip tlsConverter;
        private System.Windows.Forms.ToolStripButton tsbAddFiles;
        private System.Windows.Forms.ToolStripButton tsbAddFolder;
        private System.Windows.Forms.ToolStripButton tsbRemoveSelected;
        private System.Windows.Forms.ToolStripButton tsbClearQueue;
        private System.Windows.Forms.ToolStripSeparator tlsSeparator1;
        private System.Windows.Forms.ToolStripButton tsbLoadPreset;
        private System.Windows.Forms.ToolStripButton tsbSavePreset;
        private System.Windows.Forms.ToolStripButton tsbResetSettings;

        private System.Windows.Forms.GroupBox grpConversionConfiguration;
        private System.Windows.Forms.Label lblResourceCategory;
        private System.Windows.Forms.ComboBox cboResourceCategory;
        private System.Windows.Forms.Label lblSourceFormat;
        private System.Windows.Forms.ComboBox cboSourceFormat;
        private System.Windows.Forms.Label lblSourceGame;
        private System.Windows.Forms.ComboBox cboSourceGame;
        private System.Windows.Forms.Label lblTargetGame;
        private System.Windows.Forms.ComboBox cboTargetGame;
        private System.Windows.Forms.Label lblTargetFormat;
        private System.Windows.Forms.ComboBox cboTargetFormat;
        private System.Windows.Forms.Label lblConversionPreset;
        private System.Windows.Forms.ComboBox cboConversionPreset;

        private System.Windows.Forms.SplitContainer spcMain;
        private System.Windows.Forms.SplitContainer spcConversion;

        private System.Windows.Forms.Label lblConversionQueue;
        private System.Windows.Forms.ListView lvwConversionQueue;
        private System.Windows.Forms.ColumnHeader colResourceName;
        private System.Windows.Forms.ColumnHeader colSourceFormat;
        private System.Windows.Forms.ColumnHeader colTargetFormat;
        private System.Windows.Forms.ColumnHeader colResourceSize;
        private System.Windows.Forms.ColumnHeader colConversionStatus;
        private System.Windows.Forms.ColumnHeader colConversionProgress;

        private System.Windows.Forms.Label lblConversionSettings;
        private System.Windows.Forms.ComboBox cboSelectedResource;
        private System.Windows.Forms.PropertyGrid prgConversionSettings;

        private System.Windows.Forms.TabControl tabDiagnostics;
        private System.Windows.Forms.TabPage tpgOutput;
        private System.Windows.Forms.TabPage tpgConversionResults;
        private System.Windows.Forms.TabPage tpgValidationResults;

        private System.Windows.Forms.ToolStrip tlsOutput;
        private System.Windows.Forms.ToolStripButton tsbClearOutput;
        private System.Windows.Forms.ToolStripButton tsbSaveOutput;
        private System.Windows.Forms.RichTextBox rtbOutput;

        private System.Windows.Forms.ListView lvwConversionResults;
        private System.Windows.Forms.ColumnHeader colResultResource;
        private System.Windows.Forms.ColumnHeader colResultSource;
        private System.Windows.Forms.ColumnHeader colResultDestination;
        private System.Windows.Forms.ColumnHeader colResultDuration;
        private System.Windows.Forms.ColumnHeader colResultStatus;

        private System.Windows.Forms.ListView lvwValidationResults;
        private System.Windows.Forms.ColumnHeader colValidationSeverity;
        private System.Windows.Forms.ColumnHeader colValidationCode;
        private System.Windows.Forms.ColumnHeader colValidationResource;
        private System.Windows.Forms.ColumnHeader colValidationDescription;

        private System.Windows.Forms.GroupBox grpOutputConfiguration;
        private System.Windows.Forms.Label lblOutputDirectory;
        private System.Windows.Forms.TextBox txtOutputDirectory;
        private System.Windows.Forms.Button btnBrowseOutput;
        private System.Windows.Forms.CheckBox chkPreserveDirectoryStructure;
        private System.Windows.Forms.CheckBox chkOverwriteExistingFiles;
        private System.Windows.Forms.CheckBox chkValidateOutput;
        private System.Windows.Forms.CheckBox chkContinueOnError;
        private System.Windows.Forms.CheckBox chkIncludeSubdirectories;
        private System.Windows.Forms.CheckBox chkPreserveSourceFiles;
        private System.Windows.Forms.CheckBox chkCreateConversionReport;
        private System.Windows.Forms.CheckBox chkOpenOutputDirectory;

        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Button btnConvertSelected;
        private System.Windows.Forms.Button btnConvertAll;
        private System.Windows.Forms.Button btnCancelOperation;
        private System.Windows.Forms.Button btnClose;

        private System.Windows.Forms.StatusStrip stsConverter;
        private System.Windows.Forms.ToolStripStatusLabel stlStatus;
        private System.Windows.Forms.ToolStripStatusLabel stlQueuedCount;
        private System.Windows.Forms.ToolStripStatusLabel stlCompletedCount;
        private System.Windows.Forms.ToolStripStatusLabel stlFailedCount;
        private System.Windows.Forms.ToolStripStatusLabel stlElapsedTime;
        private System.Windows.Forms.ToolStripProgressBar stpConversionProgress;

        private System.Windows.Forms.ContextMenuStrip cmsConversionQueue;
        private System.Windows.Forms.ToolStripMenuItem mnuQueueConvertSelected;
        private System.Windows.Forms.ToolStripSeparator mnuQueueSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuQueueRemoveSelected;
        private System.Windows.Forms.ToolStripMenuItem mnuQueueClear;
        private System.Windows.Forms.ToolStripSeparator mnuQueueSeparator2;
        private System.Windows.Forms.ToolStripMenuItem mnuQueueMoveUp;
        private System.Windows.Forms.ToolStripMenuItem mnuQueueMoveDown;
        private System.Windows.Forms.ToolStripSeparator mnuQueueSeparator3;
        private System.Windows.Forms.ToolStripMenuItem mnuQueueOpenSource;
        private System.Windows.Forms.ToolStripMenuItem mnuQueueOpenSourceLocation;
        private System.Windows.Forms.ToolStripMenuItem mnuQueueOpenOutputLocation;
        private System.Windows.Forms.ToolStripMenuItem mnuQueueCopyPath;
        private System.Windows.Forms.ToolStripMenuItem mnuQueueProperties;

        private System.Windows.Forms.OpenFileDialog ofdSourceResources;
        private System.Windows.Forms.OpenFileDialog ofdConversionPreset;
        private System.Windows.Forms.SaveFileDialog sfdConversionPreset;
        private System.Windows.Forms.SaveFileDialog sfdConversionReport;
        private System.Windows.Forms.FolderBrowserDialog fbdSourceDirectory;
        private System.Windows.Forms.FolderBrowserDialog fbdOutputDirectory;
        private System.Windows.Forms.ErrorProvider erpConverter;
        private System.Windows.Forms.ToolTip ttpConverter;
        private System.ComponentModel.BackgroundWorker bgwConversion;
    }
}
