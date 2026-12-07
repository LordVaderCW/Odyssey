
namespace OdysseyDesktop.Forms.ToolsMenu
{
    partial class OdysseyArchiveManagerForm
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
            this.tlsArchive = new System.Windows.Forms.ToolStrip();
            this.tsbNewArchive = new System.Windows.Forms.ToolStripButton();
            this.tsbOpenArchive = new System.Windows.Forms.ToolStripButton();
            this.tsbSaveArchive = new System.Windows.Forms.ToolStripButton();
            this.tsbSaveArchiveAs = new System.Windows.Forms.ToolStripButton();
            this.tsbCloseArchive = new System.Windows.Forms.ToolStripButton();
            this.tlsArchiveSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbAddResources = new System.Windows.Forms.ToolStripButton();
            this.tsbReplaceResource = new System.Windows.Forms.ToolStripButton();
            this.tsbRemoveResources = new System.Windows.Forms.ToolStripButton();
            this.tsbExtractResources = new System.Windows.Forms.ToolStripButton();
            this.tlsArchiveSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbValidateArchive = new System.Windows.Forms.ToolStripButton();
            this.tsbRebuildArchive = new System.Windows.Forms.ToolStripButton();
            this.tsbRefreshArchive = new System.Windows.Forms.ToolStripButton();
            this.grpArchiveInformation = new System.Windows.Forms.GroupBox();
            this.lblArchiveFile = new System.Windows.Forms.Label();
            this.txtArchiveFile = new System.Windows.Forms.TextBox();
            this.btnBrowseArchive = new System.Windows.Forms.Button();
            this.lblArchiveFormat = new System.Windows.Forms.Label();
            this.lblArchiveFormatValue = new System.Windows.Forms.Label();
            this.lblArchiveVersion = new System.Windows.Forms.Label();
            this.lblArchiveVersionValue = new System.Windows.Forms.Label();
            this.lblTargetGame = new System.Windows.Forms.Label();
            this.cboTargetGame = new System.Windows.Forms.ComboBox();
            this.lblArchiveAccess = new System.Windows.Forms.Label();
            this.cboArchiveAccess = new System.Windows.Forms.ComboBox();
            this.spcMain = new System.Windows.Forms.SplitContainer();
            this.spcExplorer = new System.Windows.Forms.SplitContainer();
            this.lblArchiveExplorer = new System.Windows.Forms.Label();
            this.tvwArchiveExplorer = new System.Windows.Forms.TreeView();
            this.spcContents = new System.Windows.Forms.SplitContainer();
            this.lblArchiveContents = new System.Windows.Forms.Label();
            this.pnlResourceFilter = new System.Windows.Forms.Panel();
            this.lblResourceFilter = new System.Windows.Forms.Label();
            this.txtResourceFilter = new System.Windows.Forms.TextBox();
            this.cboResourceType = new System.Windows.Forms.ComboBox();
            this.btnClearFilter = new System.Windows.Forms.Button();
            this.lvwArchiveResources = new System.Windows.Forms.ListView();
            this.colResourceName = new System.Windows.Forms.ColumnHeader();
            this.colResourceType = new System.Windows.Forms.ColumnHeader();
            this.colResourceID = new System.Windows.Forms.ColumnHeader();
            this.colResourceSize = new System.Windows.Forms.ColumnHeader();
            this.colResourceOffset = new System.Windows.Forms.ColumnHeader();
            this.colResourceStatus = new System.Windows.Forms.ColumnHeader();
            this.lblResourceProperties = new System.Windows.Forms.Label();
            this.cboSelectedResource = new System.Windows.Forms.ComboBox();
            this.prgResourceProperties = new System.Windows.Forms.PropertyGrid();
            this.tabDiagnostics = new System.Windows.Forms.TabControl();
            this.tpgOutput = new System.Windows.Forms.TabPage();
            this.tpgValidation = new System.Windows.Forms.TabPage();
            this.tpgPendingChanges = new System.Windows.Forms.TabPage();
            this.tlsOutput = new System.Windows.Forms.ToolStrip();
            this.tsbClearOutput = new System.Windows.Forms.ToolStripButton();
            this.tsbSaveOutput = new System.Windows.Forms.ToolStripButton();
            this.rtbOutput = new System.Windows.Forms.RichTextBox();
            this.lvwValidation = new System.Windows.Forms.ListView();
            this.colValidationSeverity = new System.Windows.Forms.ColumnHeader();
            this.colValidationCode = new System.Windows.Forms.ColumnHeader();
            this.colValidationDescription = new System.Windows.Forms.ColumnHeader();
            this.colValidationResource = new System.Windows.Forms.ColumnHeader();
            this.colValidationOffset = new System.Windows.Forms.ColumnHeader();
            this.tlsPendingChanges = new System.Windows.Forms.ToolStrip();
            this.tsbRevertSelected = new System.Windows.Forms.ToolStripButton();
            this.tsbRevertAll = new System.Windows.Forms.ToolStripButton();
            this.lvwPendingChanges = new System.Windows.Forms.ListView();
            this.colChangeAction = new System.Windows.Forms.ColumnHeader();
            this.colChangeResource = new System.Windows.Forms.ColumnHeader();
            this.colChangeOriginalSize = new System.Windows.Forms.ColumnHeader();
            this.colChangeNewSize = new System.Windows.Forms.ColumnHeader();
            this.colChangeSource = new System.Windows.Forms.ColumnHeader();
            this.colChangeStatus = new System.Windows.Forms.ColumnHeader();
            this.stsArchive = new System.Windows.Forms.StatusStrip();
            this.stlStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlResourceCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlModifiedCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlArchiveSize = new System.Windows.Forms.ToolStripStatusLabel();
            this.stpArchiveProgress = new System.Windows.Forms.ToolStripProgressBar();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.chkCreateBackup = new System.Windows.Forms.CheckBox();
            this.chkValidateBeforeSave = new System.Windows.Forms.CheckBox();
            this.btnCancelOperation = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.cmsArchiveExplorer = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuExplorerRefresh = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuExplorerExpandAll = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuExplorerCollapseAll = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuExplorerSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuExplorerExtract = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuExplorerProperties = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsArchiveResources = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuResourceOpen = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuResourceOpenReadOnly = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuResourceSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuResourceAdd = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuResourceReplace = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuResourceRename = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuResourceRemove = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuResourceSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuResourceExtract = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuResourceValidate = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuResourceRevert = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuResourceSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuResourceCopyName = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuResourceProperties = new System.Windows.Forms.ToolStripMenuItem();
            this.ofdArchive = new System.Windows.Forms.OpenFileDialog();
            this.ofdAddResources = new System.Windows.Forms.OpenFileDialog();
            this.ofdReplaceResource = new System.Windows.Forms.OpenFileDialog();
            this.sfdArchive = new System.Windows.Forms.SaveFileDialog();
            this.sfdOutput = new System.Windows.Forms.SaveFileDialog();
            this.fbdExtractResources = new System.Windows.Forms.FolderBrowserDialog();
            this.erpArchive = new System.Windows.Forms.ErrorProvider(this.components);
            this.ttpArchive = new System.Windows.Forms.ToolTip(this.components);
            this.bgwArchiveOperation = new System.ComponentModel.BackgroundWorker();
            this.components.Add(this.ofdArchive);
            this.components.Add(this.ofdAddResources);
            this.components.Add(this.ofdReplaceResource);
            this.components.Add(this.sfdArchive);
            this.components.Add(this.sfdOutput);
            this.components.Add(this.fbdExtractResources);
            this.components.Add(this.bgwArchiveOperation);
            this.pnlHeader.SuspendLayout();
            this.tlsArchive.SuspendLayout();
            this.grpArchiveInformation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcMain)).BeginInit();
            this.spcMain.Panel1.SuspendLayout();
            this.spcMain.Panel2.SuspendLayout();
            this.spcMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcExplorer)).BeginInit();
            this.spcExplorer.Panel1.SuspendLayout();
            this.spcExplorer.Panel2.SuspendLayout();
            this.spcExplorer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcContents)).BeginInit();
            this.spcContents.Panel1.SuspendLayout();
            this.spcContents.Panel2.SuspendLayout();
            this.spcContents.SuspendLayout();
            this.pnlResourceFilter.SuspendLayout();
            this.tabDiagnostics.SuspendLayout();
            this.tpgOutput.SuspendLayout();
            this.tpgValidation.SuspendLayout();
            this.tpgPendingChanges.SuspendLayout();
            this.tlsOutput.SuspendLayout();
            this.tlsPendingChanges.SuspendLayout();
            this.stsArchive.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.cmsArchiveExplorer.SuspendLayout();
            this.cmsArchiveResources.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.erpArchive)).BeginInit();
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
            this.pnlHeader.Size = new System.Drawing.Size(1100, 72);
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
            this.lblFormTitle.Text = "Archive Manager";
            //
            // lblFormDescription
            //
            this.lblFormDescription.AutoSize = true;
            this.lblFormDescription.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblFormDescription.Location = new System.Drawing.Point(15, 45);
            this.lblFormDescription.Name = "lblFormDescription";
            this.lblFormDescription.TabIndex = 1;
            this.lblFormDescription.Text =
                "Create, inspect, modify, validate and rebuild Odyssey Engine resource archives.";
            //
            // tlsArchive
            //
            this.tlsArchive.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.tlsArchive.AutoSize = false;
            this.tlsArchive.Dock = System.Windows.Forms.DockStyle.None;
            this.tlsArchive.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsArchive.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.tsbNewArchive,
                this.tsbOpenArchive,
                this.tsbSaveArchive,
                this.tsbSaveArchiveAs,
                this.tsbCloseArchive,
                this.tlsArchiveSeparator1,
                this.tsbAddResources,
                this.tsbReplaceResource,
                this.tsbRemoveResources,
                this.tsbExtractResources,
                this.tlsArchiveSeparator2,
                this.tsbValidateArchive,
                this.tsbRebuildArchive,
                this.tsbRefreshArchive});
            this.tlsArchive.Location = new System.Drawing.Point(0, 72);
            this.tlsArchive.Name = "tlsArchive";
            this.tlsArchive.Size = new System.Drawing.Size(1100, 28);
            this.tlsArchive.TabIndex = 1;
            //
            // tsbNewArchive
            //
            this.tsbNewArchive.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbNewArchive.Name = "tsbNewArchive";
            this.tsbNewArchive.Text = "New Archive";
            //
            // tsbOpenArchive
            //
            this.tsbOpenArchive.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbOpenArchive.Name = "tsbOpenArchive";
            this.tsbOpenArchive.Text = "Open Archive";
            //
            // tsbSaveArchive
            //
            this.tsbSaveArchive.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbSaveArchive.Enabled = false;
            this.tsbSaveArchive.Name = "tsbSaveArchive";
            this.tsbSaveArchive.Text = "Save";
            //
            // tsbSaveArchiveAs
            //
            this.tsbSaveArchiveAs.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbSaveArchiveAs.Enabled = false;
            this.tsbSaveArchiveAs.Name = "tsbSaveArchiveAs";
            this.tsbSaveArchiveAs.Text = "Save As";
            //
            // tsbCloseArchive
            //
            this.tsbCloseArchive.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbCloseArchive.Enabled = false;
            this.tsbCloseArchive.Name = "tsbCloseArchive";
            this.tsbCloseArchive.Text = "Close Archive";
            //
            // tlsArchiveSeparator1
            //
            this.tlsArchiveSeparator1.Name = "tlsArchiveSeparator1";
            this.tlsArchiveSeparator1.Size = new System.Drawing.Size(6, 28);
            //
            // tsbAddResources
            //
            this.tsbAddResources.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbAddResources.Enabled = false;
            this.tsbAddResources.Name = "tsbAddResources";
            this.tsbAddResources.Text = "Add Resources";
            //
            // tsbReplaceResource
            //
            this.tsbReplaceResource.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbReplaceResource.Enabled = false;
            this.tsbReplaceResource.Name = "tsbReplaceResource";
            this.tsbReplaceResource.Text = "Replace";
            //
            // tsbRemoveResources
            //
            this.tsbRemoveResources.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRemoveResources.Enabled = false;
            this.tsbRemoveResources.Name = "tsbRemoveResources";
            this.tsbRemoveResources.Text = "Remove";
            //
            // tsbExtractResources
            //
            this.tsbExtractResources.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbExtractResources.Enabled = false;
            this.tsbExtractResources.Name = "tsbExtractResources";
            this.tsbExtractResources.Text = "Extract";
            //
            // tlsArchiveSeparator2
            //
            this.tlsArchiveSeparator2.Name = "tlsArchiveSeparator2";
            this.tlsArchiveSeparator2.Size = new System.Drawing.Size(6, 28);
            //
            // tsbValidateArchive
            //
            this.tsbValidateArchive.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbValidateArchive.Enabled = false;
            this.tsbValidateArchive.Name = "tsbValidateArchive";
            this.tsbValidateArchive.Text = "Validate";
            //
            // tsbRebuildArchive
            //
            this.tsbRebuildArchive.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRebuildArchive.Enabled = false;
            this.tsbRebuildArchive.Name = "tsbRebuildArchive";
            this.tsbRebuildArchive.Text = "Rebuild";
            //
            // tsbRefreshArchive
            //
            this.tsbRefreshArchive.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRefreshArchive.Enabled = false;
            this.tsbRefreshArchive.Name = "tsbRefreshArchive";
            this.tsbRefreshArchive.Text = "Refresh";
            //
            // grpArchiveInformation
            //
            this.grpArchiveInformation.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.grpArchiveInformation.Controls.Add(this.lblArchiveFile);
            this.grpArchiveInformation.Controls.Add(this.txtArchiveFile);
            this.grpArchiveInformation.Controls.Add(this.btnBrowseArchive);
            this.grpArchiveInformation.Controls.Add(this.lblArchiveFormat);
            this.grpArchiveInformation.Controls.Add(this.lblArchiveFormatValue);
            this.grpArchiveInformation.Controls.Add(this.lblArchiveVersion);
            this.grpArchiveInformation.Controls.Add(this.lblArchiveVersionValue);
            this.grpArchiveInformation.Controls.Add(this.lblTargetGame);
            this.grpArchiveInformation.Controls.Add(this.cboTargetGame);
            this.grpArchiveInformation.Controls.Add(this.lblArchiveAccess);
            this.grpArchiveInformation.Controls.Add(this.cboArchiveAccess);
            this.grpArchiveInformation.Location = new System.Drawing.Point(12, 110);
            this.grpArchiveInformation.Name = "grpArchiveInformation";
            this.grpArchiveInformation.Size = new System.Drawing.Size(1076, 80);
            this.grpArchiveInformation.TabIndex = 2;
            this.grpArchiveInformation.TabStop = false;
            this.grpArchiveInformation.Text = "Archive Information";
            //
            // lblArchiveFile
            //
            this.lblArchiveFile.AutoSize = true;
            this.lblArchiveFile.Location = new System.Drawing.Point(12, 23);
            this.lblArchiveFile.Name = "lblArchiveFile";
            this.lblArchiveFile.TabIndex = 0;
            this.lblArchiveFile.Text = "Archive File:";
            //
            // txtArchiveFile
            //
            this.txtArchiveFile.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.txtArchiveFile.BackColor = System.Drawing.SystemColors.Window;
            this.txtArchiveFile.Location = new System.Drawing.Point(98, 20);
            this.txtArchiveFile.Name = "txtArchiveFile";
            this.txtArchiveFile.ReadOnly = true;
            this.txtArchiveFile.Size = new System.Drawing.Size(868, 20);
            this.txtArchiveFile.TabIndex = 1;
            //
            // btnBrowseArchive
            //
            this.btnBrowseArchive.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right));
            this.btnBrowseArchive.Location = new System.Drawing.Point(972, 18);
            this.btnBrowseArchive.Name = "btnBrowseArchive";
            this.btnBrowseArchive.Size = new System.Drawing.Size(90, 24);
            this.btnBrowseArchive.TabIndex = 2;
            this.btnBrowseArchive.Text = "Browse...";
            this.btnBrowseArchive.UseVisualStyleBackColor = true;
            //
            // lblArchiveFormat
            //
            this.lblArchiveFormat.AutoSize = true;
            this.lblArchiveFormat.Location = new System.Drawing.Point(12, 55);
            this.lblArchiveFormat.Name = "lblArchiveFormat";
            this.lblArchiveFormat.TabIndex = 3;
            this.lblArchiveFormat.Text = "Format:";
            //
            // lblArchiveFormatValue
            //
            this.lblArchiveFormatValue.AutoEllipsis = true;
            this.lblArchiveFormatValue.ForeColor =
                System.Drawing.SystemColors.GrayText;
            this.lblArchiveFormatValue.Location = new System.Drawing.Point(98, 55);
            this.lblArchiveFormatValue.Name = "lblArchiveFormatValue";
            this.lblArchiveFormatValue.Size = new System.Drawing.Size(110, 15);
            this.lblArchiveFormatValue.TabIndex = 4;
            this.lblArchiveFormatValue.Text = "Not available";
            //
            // lblArchiveVersion
            //
            this.lblArchiveVersion.AutoSize = true;
            this.lblArchiveVersion.Location = new System.Drawing.Point(220, 55);
            this.lblArchiveVersion.Name = "lblArchiveVersion";
            this.lblArchiveVersion.TabIndex = 5;
            this.lblArchiveVersion.Text = "Version:";
            //
            // lblArchiveVersionValue
            //
            this.lblArchiveVersionValue.AutoEllipsis = true;
            this.lblArchiveVersionValue.ForeColor =
                System.Drawing.SystemColors.GrayText;
            this.lblArchiveVersionValue.Location = new System.Drawing.Point(276, 55);
            this.lblArchiveVersionValue.Name = "lblArchiveVersionValue";
            this.lblArchiveVersionValue.Size = new System.Drawing.Size(90, 15);
            this.lblArchiveVersionValue.TabIndex = 6;
            this.lblArchiveVersionValue.Text = "Not available";
            //
            // lblTargetGame
            //
            this.lblTargetGame.AutoSize = true;
            this.lblTargetGame.Location = new System.Drawing.Point(378, 55);
            this.lblTargetGame.Name = "lblTargetGame";
            this.lblTargetGame.TabIndex = 7;
            this.lblTargetGame.Text = "Target Game:";
            //
            // cboTargetGame
            //
            this.cboTargetGame.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTargetGame.FormattingEnabled = true;
            this.cboTargetGame.Items.AddRange(new object[] {
                "Automatic / Unspecified",
                "Knights of the Old Republic",
                "Knights of the Old Republic II"});
            this.cboTargetGame.Location = new System.Drawing.Point(462, 51);
            this.cboTargetGame.Name = "cboTargetGame";
            this.cboTargetGame.Size = new System.Drawing.Size(220, 21);
            this.cboTargetGame.TabIndex = 8;
            //
            // lblArchiveAccess
            //
            this.lblArchiveAccess.AutoSize = true;
            this.lblArchiveAccess.Location = new System.Drawing.Point(698, 55);
            this.lblArchiveAccess.Name = "lblArchiveAccess";
            this.lblArchiveAccess.TabIndex = 9;
            this.lblArchiveAccess.Text = "Access:";
            //
            // cboArchiveAccess
            //
            this.cboArchiveAccess.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.cboArchiveAccess.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboArchiveAccess.FormattingEnabled = true;
            this.cboArchiveAccess.Items.AddRange(new object[] {
                "Read-Only",
                "Read / Write"});
            this.cboArchiveAccess.Location = new System.Drawing.Point(750, 51);
            this.cboArchiveAccess.Name = "cboArchiveAccess";
            this.cboArchiveAccess.Size = new System.Drawing.Size(312, 21);
            this.cboArchiveAccess.TabIndex = 10;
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
            this.spcMain.Location = new System.Drawing.Point(12, 202);
            this.spcMain.Name = "spcMain";
            this.spcMain.Orientation =
                System.Windows.Forms.Orientation.Horizontal;
            //
            // spcMain.Panel1
            //
            this.spcMain.Panel1.Controls.Add(this.spcExplorer);
            //
            // spcMain.Panel2
            //
            this.spcMain.Panel2.Controls.Add(this.tabDiagnostics);
            this.spcMain.Size = new System.Drawing.Size(1076, 386);
            this.spcMain.SplitterWidth = 6;
            this.spcMain.SplitterDistance = 260;
            this.spcMain.Panel1MinSize = 100;
            this.spcMain.Panel2MinSize = 60;
            this.spcMain.TabIndex = 3;
            //
            // spcExplorer
            //
            this.spcExplorer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spcExplorer.FixedPanel = System.Windows.Forms.FixedPanel.None;
            this.spcExplorer.IsSplitterFixed = false;
            this.spcExplorer.Location = new System.Drawing.Point(0, 0);
            this.spcExplorer.Name = "spcExplorer";
            //
            // spcExplorer.Panel1
            //
            this.spcExplorer.Panel1.Controls.Add(this.tvwArchiveExplorer);
            this.spcExplorer.Panel1.Controls.Add(this.lblArchiveExplorer);
            //
            // spcExplorer.Panel2
            //
            this.spcExplorer.Panel2.Controls.Add(this.spcContents);
            this.spcExplorer.Size = new System.Drawing.Size(1076, 260);
            this.spcExplorer.SplitterWidth = 6;
            this.spcExplorer.SplitterDistance = 205;
            this.spcExplorer.Panel1MinSize = 100;
            this.spcExplorer.Panel2MinSize = 400;
            this.spcExplorer.TabIndex = 0;
            //
            // lblArchiveExplorer
            //
            this.lblArchiveExplorer.BackColor =
                System.Drawing.SystemColors.ControlLight;
            this.lblArchiveExplorer.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblArchiveExplorer.Font = new System.Drawing.Font(
                "Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblArchiveExplorer.Location = new System.Drawing.Point(0, 0);
            this.lblArchiveExplorer.Name = "lblArchiveExplorer";
            this.lblArchiveExplorer.Padding =
                new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.lblArchiveExplorer.Size = new System.Drawing.Size(205, 24);
            this.lblArchiveExplorer.TabIndex = 0;
            this.lblArchiveExplorer.Text = "Archive Explorer";
            this.lblArchiveExplorer.TextAlign =
                System.Drawing.ContentAlignment.MiddleLeft;
            //
            // tvwArchiveExplorer
            //
            this.tvwArchiveExplorer.ContextMenuStrip = this.cmsArchiveExplorer;
            this.tvwArchiveExplorer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tvwArchiveExplorer.HideSelection = false;
            this.tvwArchiveExplorer.Location = new System.Drawing.Point(0, 24);
            this.tvwArchiveExplorer.Name = "tvwArchiveExplorer";
            this.tvwArchiveExplorer.ShowNodeToolTips = true;
            this.tvwArchiveExplorer.Size = new System.Drawing.Size(205, 236);
            this.tvwArchiveExplorer.TabIndex = 1;
            //
            // spcContents
            //
            this.spcContents.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spcContents.FixedPanel = System.Windows.Forms.FixedPanel.None;
            this.spcContents.IsSplitterFixed = false;
            this.spcContents.Location = new System.Drawing.Point(0, 0);
            this.spcContents.Name = "spcContents";
            //
            // spcContents.Panel1
            //
            this.spcContents.Panel1.Controls.Add(this.lvwArchiveResources);
            this.spcContents.Panel1.Controls.Add(this.pnlResourceFilter);
            this.spcContents.Panel1.Controls.Add(this.lblArchiveContents);
            //
            // spcContents.Panel2
            //
            this.spcContents.Panel2.Controls.Add(this.prgResourceProperties);
            this.spcContents.Panel2.Controls.Add(this.cboSelectedResource);
            this.spcContents.Panel2.Controls.Add(this.lblResourceProperties);
            this.spcContents.Size = new System.Drawing.Size(865, 260);
            this.spcContents.SplitterWidth = 6;
            this.spcContents.SplitterDistance = 610;
            this.spcContents.Panel1MinSize = 240;
            this.spcContents.Panel2MinSize = 140;
            this.spcContents.TabIndex = 0;
            //
            // lblArchiveContents
            //
            this.lblArchiveContents.BackColor =
                System.Drawing.SystemColors.ControlLight;
            this.lblArchiveContents.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblArchiveContents.Font = new System.Drawing.Font(
                "Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblArchiveContents.Location = new System.Drawing.Point(0, 0);
            this.lblArchiveContents.Name = "lblArchiveContents";
            this.lblArchiveContents.Padding =
                new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.lblArchiveContents.Size = new System.Drawing.Size(610, 24);
            this.lblArchiveContents.TabIndex = 0;
            this.lblArchiveContents.Text = "Archive Contents";
            this.lblArchiveContents.TextAlign =
                System.Drawing.ContentAlignment.MiddleLeft;
            //
            // pnlResourceFilter
            //
            this.pnlResourceFilter.Controls.Add(this.lblResourceFilter);
            this.pnlResourceFilter.Controls.Add(this.txtResourceFilter);
            this.pnlResourceFilter.Controls.Add(this.cboResourceType);
            this.pnlResourceFilter.Controls.Add(this.btnClearFilter);
            this.pnlResourceFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlResourceFilter.Location = new System.Drawing.Point(0, 24);
            this.pnlResourceFilter.Name = "pnlResourceFilter";
            this.pnlResourceFilter.Size = new System.Drawing.Size(610, 30);
            this.pnlResourceFilter.TabIndex = 1;
            //
            // lblResourceFilter
            //
            this.lblResourceFilter.AutoSize = true;
            this.lblResourceFilter.Location = new System.Drawing.Point(4, 9);
            this.lblResourceFilter.Name = "lblResourceFilter";
            this.lblResourceFilter.TabIndex = 0;
            this.lblResourceFilter.Text = "Filter:";
            //
            // txtResourceFilter
            //
            this.txtResourceFilter.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.txtResourceFilter.Location = new System.Drawing.Point(42, 5);
            this.txtResourceFilter.Name = "txtResourceFilter";
            this.txtResourceFilter.Size = new System.Drawing.Size(332, 20);
            this.txtResourceFilter.TabIndex = 1;
            //
            // cboResourceType
            //
            this.cboResourceType.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right));
            this.cboResourceType.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboResourceType.FormattingEnabled = true;
            this.cboResourceType.Items.AddRange(new object[] {
                "All Resource Types"});
            this.cboResourceType.Location = new System.Drawing.Point(380, 5);
            this.cboResourceType.Name = "cboResourceType";
            this.cboResourceType.Size = new System.Drawing.Size(158, 21);
            this.cboResourceType.TabIndex = 2;
            //
            // btnClearFilter
            //
            this.btnClearFilter.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right));
            this.btnClearFilter.Location = new System.Drawing.Point(544, 3);
            this.btnClearFilter.Name = "btnClearFilter";
            this.btnClearFilter.Size = new System.Drawing.Size(62, 24);
            this.btnClearFilter.TabIndex = 3;
            this.btnClearFilter.Text = "Clear";
            this.btnClearFilter.UseVisualStyleBackColor = true;
            //
            // lvwArchiveResources
            //
            this.lvwArchiveResources.AllowColumnReorder = true;
            this.lvwArchiveResources.Columns.AddRange(
                new System.Windows.Forms.ColumnHeader[] {
                    this.colResourceName,
                    this.colResourceType,
                    this.colResourceID,
                    this.colResourceSize,
                    this.colResourceOffset,
                    this.colResourceStatus});
            this.lvwArchiveResources.ContextMenuStrip =
                this.cmsArchiveResources;
            this.lvwArchiveResources.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.lvwArchiveResources.FullRowSelect = true;
            this.lvwArchiveResources.HideSelection = false;
            this.lvwArchiveResources.Location = new System.Drawing.Point(0, 54);
            this.lvwArchiveResources.MultiSelect = true;
            this.lvwArchiveResources.Name = "lvwArchiveResources";
            this.lvwArchiveResources.ShowItemToolTips = true;
            this.lvwArchiveResources.Size = new System.Drawing.Size(610, 206);
            this.lvwArchiveResources.TabIndex = 2;
            this.lvwArchiveResources.UseCompatibleStateImageBehavior = false;
            this.lvwArchiveResources.View = System.Windows.Forms.View.Details;
            //
            // colResourceName
            //
            this.colResourceName.Text = "Resource Name";
            this.colResourceName.Width = 165;
            //
            // colResourceType
            //
            this.colResourceType.Text = "Type";
            this.colResourceType.Width = 55;
            //
            // colResourceID
            //
            this.colResourceID.Text = "ID";
            this.colResourceID.Width = 50;
            //
            // colResourceSize
            //
            this.colResourceSize.Text = "Size";
            this.colResourceSize.TextAlign =
                System.Windows.Forms.HorizontalAlignment.Right;
            this.colResourceSize.Width = 80;
            //
            // colResourceOffset
            //
            this.colResourceOffset.Text = "Offset";
            this.colResourceOffset.Width = 115;
            //
            // colResourceStatus
            //
            this.colResourceStatus.Text = "Status";
            this.colResourceStatus.Width = 120;
            //
            // lblResourceProperties
            //
            this.lblResourceProperties.BackColor =
                System.Drawing.SystemColors.ControlLight;
            this.lblResourceProperties.Dock =
                System.Windows.Forms.DockStyle.Top;
            this.lblResourceProperties.Font = new System.Drawing.Font(
                "Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblResourceProperties.Location = new System.Drawing.Point(0, 0);
            this.lblResourceProperties.Name = "lblResourceProperties";
            this.lblResourceProperties.Padding =
                new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.lblResourceProperties.Size = new System.Drawing.Size(249, 24);
            this.lblResourceProperties.TabIndex = 0;
            this.lblResourceProperties.Text = "Resource Properties";
            this.lblResourceProperties.TextAlign =
                System.Drawing.ContentAlignment.MiddleLeft;
            //
            // cboSelectedResource
            //
            this.cboSelectedResource.Dock = System.Windows.Forms.DockStyle.Top;
            this.cboSelectedResource.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSelectedResource.FormattingEnabled = true;
            this.cboSelectedResource.Items.AddRange(new object[] {
                "No resource selected"});
            this.cboSelectedResource.Location = new System.Drawing.Point(0, 24);
            this.cboSelectedResource.Name = "cboSelectedResource";
            this.cboSelectedResource.Size = new System.Drawing.Size(249, 21);
            this.cboSelectedResource.TabIndex = 1;
            //
            // prgResourceProperties
            //
            this.prgResourceProperties.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.prgResourceProperties.HelpVisible = true;
            this.prgResourceProperties.Location = new System.Drawing.Point(0, 45);
            this.prgResourceProperties.Name = "prgResourceProperties";
            this.prgResourceProperties.PropertySort =
                System.Windows.Forms.PropertySort.Categorized;
            this.prgResourceProperties.Size = new System.Drawing.Size(249, 215);
            this.prgResourceProperties.TabIndex = 2;
            this.prgResourceProperties.ToolbarVisible = true;
            //
            // tabDiagnostics
            //
            this.tabDiagnostics.Controls.Add(this.tpgOutput);
            this.tabDiagnostics.Controls.Add(this.tpgValidation);
            this.tabDiagnostics.Controls.Add(this.tpgPendingChanges);
            this.tabDiagnostics.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabDiagnostics.Location = new System.Drawing.Point(0, 0);
            this.tabDiagnostics.Name = "tabDiagnostics";
            this.tabDiagnostics.SelectedIndex = 0;
            this.tabDiagnostics.Size = new System.Drawing.Size(1076, 120);
            this.tabDiagnostics.TabIndex = 0;
            //
            // tpgOutput
            //
            this.tpgOutput.Controls.Add(this.rtbOutput);
            this.tpgOutput.Controls.Add(this.tlsOutput);
            this.tpgOutput.Location = new System.Drawing.Point(4, 22);
            this.tpgOutput.Name = "tpgOutput";
            this.tpgOutput.Padding = new System.Windows.Forms.Padding(3);
            this.tpgOutput.Size = new System.Drawing.Size(1068, 94);
            this.tpgOutput.TabIndex = 0;
            this.tpgOutput.Text = "Output";
            this.tpgOutput.UseVisualStyleBackColor = true;
            //
            // tlsOutput
            //
            this.tlsOutput.GripStyle =
                System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsOutput.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.tsbClearOutput,
                this.tsbSaveOutput});
            this.tlsOutput.Location = new System.Drawing.Point(3, 3);
            this.tlsOutput.Name = "tlsOutput";
            this.tlsOutput.Size = new System.Drawing.Size(1062, 25);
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
            this.rtbOutput.Size = new System.Drawing.Size(1062, 63);
            this.rtbOutput.TabIndex = 1;
            this.rtbOutput.Text = "Odyssey Archive Manager - Ready.";
            this.rtbOutput.WordWrap = false;
            //
            // tpgValidation
            //
            this.tpgValidation.Controls.Add(this.lvwValidation);
            this.tpgValidation.Location = new System.Drawing.Point(4, 22);
            this.tpgValidation.Name = "tpgValidation";
            this.tpgValidation.Padding = new System.Windows.Forms.Padding(3);
            this.tpgValidation.Size = new System.Drawing.Size(1068, 94);
            this.tpgValidation.TabIndex = 1;
            this.tpgValidation.Text = "Validation Results";
            this.tpgValidation.UseVisualStyleBackColor = true;
            //
            // lvwValidation
            //
            this.lvwValidation.AllowColumnReorder = true;
            this.lvwValidation.Columns.AddRange(
                new System.Windows.Forms.ColumnHeader[] {
                    this.colValidationSeverity,
                    this.colValidationCode,
                    this.colValidationDescription,
                    this.colValidationResource,
                    this.colValidationOffset});
            this.lvwValidation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwValidation.FullRowSelect = true;
            this.lvwValidation.GridLines = true;
            this.lvwValidation.HideSelection = false;
            this.lvwValidation.Location = new System.Drawing.Point(3, 3);
            this.lvwValidation.Name = "lvwValidation";
            this.lvwValidation.ShowItemToolTips = true;
            this.lvwValidation.Size = new System.Drawing.Size(1062, 88);
            this.lvwValidation.TabIndex = 0;
            this.lvwValidation.UseCompatibleStateImageBehavior = false;
            this.lvwValidation.View = System.Windows.Forms.View.Details;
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
            // colValidationDescription
            //
            this.colValidationDescription.Text = "Description";
            this.colValidationDescription.Width = 480;
            //
            // colValidationResource
            //
            this.colValidationResource.Text = "Resource";
            this.colValidationResource.Width = 220;
            //
            // colValidationOffset
            //
            this.colValidationOffset.Text = "Offset";
            this.colValidationOffset.Width = 140;
            //
            // tpgPendingChanges
            //
            this.tpgPendingChanges.Controls.Add(this.lvwPendingChanges);
            this.tpgPendingChanges.Controls.Add(this.tlsPendingChanges);
            this.tpgPendingChanges.Location = new System.Drawing.Point(4, 22);
            this.tpgPendingChanges.Name = "tpgPendingChanges";
            this.tpgPendingChanges.Padding = new System.Windows.Forms.Padding(3);
            this.tpgPendingChanges.Size = new System.Drawing.Size(1068, 94);
            this.tpgPendingChanges.TabIndex = 2;
            this.tpgPendingChanges.Text = "Pending Changes";
            this.tpgPendingChanges.UseVisualStyleBackColor = true;
            //
            // tlsPendingChanges
            //
            this.tlsPendingChanges.GripStyle =
                System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsPendingChanges.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[] {
                    this.tsbRevertSelected,
                    this.tsbRevertAll});
            this.tlsPendingChanges.Location = new System.Drawing.Point(3, 3);
            this.tlsPendingChanges.Name = "tlsPendingChanges";
            this.tlsPendingChanges.Size = new System.Drawing.Size(1062, 25);
            this.tlsPendingChanges.TabIndex = 0;
            //
            // tsbRevertSelected
            //
            this.tsbRevertSelected.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRevertSelected.Enabled = false;
            this.tsbRevertSelected.Name = "tsbRevertSelected";
            this.tsbRevertSelected.Text = "Revert Selected";
            //
            // tsbRevertAll
            //
            this.tsbRevertAll.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRevertAll.Enabled = false;
            this.tsbRevertAll.Name = "tsbRevertAll";
            this.tsbRevertAll.Text = "Revert All Changes";
            //
            // lvwPendingChanges
            //
            this.lvwPendingChanges.AllowColumnReorder = true;
            this.lvwPendingChanges.Columns.AddRange(
                new System.Windows.Forms.ColumnHeader[] {
                    this.colChangeAction,
                    this.colChangeResource,
                    this.colChangeOriginalSize,
                    this.colChangeNewSize,
                    this.colChangeSource,
                    this.colChangeStatus});
            this.lvwPendingChanges.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwPendingChanges.FullRowSelect = true;
            this.lvwPendingChanges.HideSelection = false;
            this.lvwPendingChanges.Location = new System.Drawing.Point(3, 28);
            this.lvwPendingChanges.MultiSelect = true;
            this.lvwPendingChanges.Name = "lvwPendingChanges";
            this.lvwPendingChanges.ShowItemToolTips = true;
            this.lvwPendingChanges.Size = new System.Drawing.Size(1062, 63);
            this.lvwPendingChanges.TabIndex = 1;
            this.lvwPendingChanges.UseCompatibleStateImageBehavior = false;
            this.lvwPendingChanges.View = System.Windows.Forms.View.Details;
            //
            // colChangeAction
            //
            this.colChangeAction.Text = "Action";
            this.colChangeAction.Width = 100;
            //
            // colChangeResource
            //
            this.colChangeResource.Text = "Resource";
            this.colChangeResource.Width = 190;
            //
            // colChangeOriginalSize
            //
            this.colChangeOriginalSize.Text = "Original Size";
            this.colChangeOriginalSize.Width = 110;
            //
            // colChangeNewSize
            //
            this.colChangeNewSize.Text = "New Size";
            this.colChangeNewSize.Width = 110;
            //
            // colChangeSource
            //
            this.colChangeSource.Text = "Source";
            this.colChangeSource.Width = 350;
            //
            // colChangeStatus
            //
            this.colChangeStatus.Text = "Status";
            this.colChangeStatus.Width = 150;
            //
            // pnlFooter
            //
            this.pnlFooter.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.pnlFooter.Controls.Add(this.chkCreateBackup);
            this.pnlFooter.Controls.Add(this.chkValidateBeforeSave);
            this.pnlFooter.Controls.Add(this.btnCancelOperation);
            this.pnlFooter.Controls.Add(this.btnClose);
            this.pnlFooter.Location = new System.Drawing.Point(12, 596);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(1076, 36);
            this.pnlFooter.TabIndex = 4;
            //
            // chkCreateBackup
            //
            this.chkCreateBackup.AutoSize = true;
            this.chkCreateBackup.Checked = true;
            this.chkCreateBackup.CheckState =
                System.Windows.Forms.CheckState.Checked;
            this.chkCreateBackup.Location = new System.Drawing.Point(4, 10);
            this.chkCreateBackup.Name = "chkCreateBackup";
            this.chkCreateBackup.TabIndex = 0;
            this.chkCreateBackup.Text = "Create backup before saving";
            this.chkCreateBackup.UseVisualStyleBackColor = true;
            //
            // chkValidateBeforeSave
            //
            this.chkValidateBeforeSave.AutoSize = true;
            this.chkValidateBeforeSave.Checked = true;
            this.chkValidateBeforeSave.CheckState =
                System.Windows.Forms.CheckState.Checked;
            this.chkValidateBeforeSave.Location = new System.Drawing.Point(230, 10);
            this.chkValidateBeforeSave.Name = "chkValidateBeforeSave";
            this.chkValidateBeforeSave.TabIndex = 1;
            this.chkValidateBeforeSave.Text = "Validate archive before saving";
            this.chkValidateBeforeSave.UseVisualStyleBackColor = true;
            //
            // btnCancelOperation
            //
            this.btnCancelOperation.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right));
            this.btnCancelOperation.Enabled = false;
            this.btnCancelOperation.Location = new System.Drawing.Point(838, 4);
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
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.Location = new System.Drawing.Point(976, 4);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 28);
            this.btnClose.TabIndex = 3;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            //
            // stsArchive
            //
            this.stsArchive.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[] {
                    this.stlStatus,
                    this.stlResourceCount,
                    this.stlModifiedCount,
                    this.stlArchiveSize,
                    this.stpArchiveProgress});
            this.stsArchive.Location = new System.Drawing.Point(0, 638);
            this.stsArchive.Name = "stsArchive";
            this.stsArchive.Size = new System.Drawing.Size(1100, 22);
            this.stsArchive.TabIndex = 5;
            //
            // stlStatus
            //
            this.stlStatus.Name = "stlStatus";
            this.stlStatus.Spring = true;
            this.stlStatus.Text = "Ready";
            this.stlStatus.TextAlign =
                System.Drawing.ContentAlignment.MiddleLeft;
            //
            // stlResourceCount
            //
            this.stlResourceCount.Name = "stlResourceCount";
            this.stlResourceCount.Text = "Resources: 0";
            //
            // stlModifiedCount
            //
            this.stlModifiedCount.Name = "stlModifiedCount";
            this.stlModifiedCount.Text = "Modified: 0";
            //
            // stlArchiveSize
            //
            this.stlArchiveSize.Name = "stlArchiveSize";
            this.stlArchiveSize.Text = "Archive Size: 0 bytes";
            //
            // stpArchiveProgress
            //
            this.stpArchiveProgress.Name = "stpArchiveProgress";
            this.stpArchiveProgress.Size = new System.Drawing.Size(120, 16);
            //
            // cmsArchiveExplorer
            //
            this.cmsArchiveExplorer.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[] {
                    this.mnuExplorerRefresh,
                    this.mnuExplorerExpandAll,
                    this.mnuExplorerCollapseAll,
                    this.mnuExplorerSeparator1,
                    this.mnuExplorerExtract,
                    this.mnuExplorerProperties});
            this.cmsArchiveExplorer.Name = "cmsArchiveExplorer";
            this.cmsArchiveExplorer.Size = new System.Drawing.Size(201, 120);
            //
            // mnuExplorerRefresh
            //
            this.mnuExplorerRefresh.Name = "mnuExplorerRefresh";
            this.mnuExplorerRefresh.Text = "Refresh";
            //
            // mnuExplorerExpandAll
            //
            this.mnuExplorerExpandAll.Name = "mnuExplorerExpandAll";
            this.mnuExplorerExpandAll.Text = "Expand All";
            //
            // mnuExplorerCollapseAll
            //
            this.mnuExplorerCollapseAll.Name = "mnuExplorerCollapseAll";
            this.mnuExplorerCollapseAll.Text = "Collapse All";
            //
            // mnuExplorerSeparator1
            //
            this.mnuExplorerSeparator1.Name = "mnuExplorerSeparator1";
            //
            // mnuExplorerExtract
            //
            this.mnuExplorerExtract.Enabled = false;
            this.mnuExplorerExtract.Name = "mnuExplorerExtract";
            this.mnuExplorerExtract.Text = "Extract Resources...";
            //
            // mnuExplorerProperties
            //
            this.mnuExplorerProperties.Enabled = false;
            this.mnuExplorerProperties.Name = "mnuExplorerProperties";
            this.mnuExplorerProperties.Text = "Archive Properties";
            //
            // cmsArchiveResources
            //
            this.cmsArchiveResources.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[] {
                    this.mnuResourceOpen,
                    this.mnuResourceOpenReadOnly,
                    this.mnuResourceSeparator1,
                    this.mnuResourceAdd,
                    this.mnuResourceReplace,
                    this.mnuResourceRename,
                    this.mnuResourceRemove,
                    this.mnuResourceSeparator2,
                    this.mnuResourceExtract,
                    this.mnuResourceValidate,
                    this.mnuResourceRevert,
                    this.mnuResourceSeparator3,
                    this.mnuResourceCopyName,
                    this.mnuResourceProperties});
            this.cmsArchiveResources.Name = "cmsArchiveResources";
            this.cmsArchiveResources.Size = new System.Drawing.Size(231, 260);
            //
            // mnuResourceOpen
            //
            this.mnuResourceOpen.Enabled = false;
            this.mnuResourceOpen.Name = "mnuResourceOpen";
            this.mnuResourceOpen.Text = "Open Resource";
            //
            // mnuResourceOpenReadOnly
            //
            this.mnuResourceOpenReadOnly.Enabled = false;
            this.mnuResourceOpenReadOnly.Name = "mnuResourceOpenReadOnly";
            this.mnuResourceOpenReadOnly.Text = "Open Resource Read-Only";
            //
            // mnuResourceSeparator1
            //
            this.mnuResourceSeparator1.Name = "mnuResourceSeparator1";
            //
            // mnuResourceAdd
            //
            this.mnuResourceAdd.Enabled = false;
            this.mnuResourceAdd.Name = "mnuResourceAdd";
            this.mnuResourceAdd.Text = "Add Resources...";
            //
            // mnuResourceReplace
            //
            this.mnuResourceReplace.Enabled = false;
            this.mnuResourceReplace.Name = "mnuResourceReplace";
            this.mnuResourceReplace.Text = "Replace Resource...";
            //
            // mnuResourceRename
            //
            this.mnuResourceRename.Enabled = false;
            this.mnuResourceRename.Name = "mnuResourceRename";
            this.mnuResourceRename.Text = "Rename Resource...";
            //
            // mnuResourceRemove
            //
            this.mnuResourceRemove.Enabled = false;
            this.mnuResourceRemove.Name = "mnuResourceRemove";
            this.mnuResourceRemove.Text = "Remove Selected Resources";
            //
            // mnuResourceSeparator2
            //
            this.mnuResourceSeparator2.Name = "mnuResourceSeparator2";
            //
            // mnuResourceExtract
            //
            this.mnuResourceExtract.Enabled = false;
            this.mnuResourceExtract.Name = "mnuResourceExtract";
            this.mnuResourceExtract.Text = "Extract Selected Resources...";
            //
            // mnuResourceValidate
            //
            this.mnuResourceValidate.Enabled = false;
            this.mnuResourceValidate.Name = "mnuResourceValidate";
            this.mnuResourceValidate.Text = "Validate Resource";
            //
            // mnuResourceRevert
            //
            this.mnuResourceRevert.Enabled = false;
            this.mnuResourceRevert.Name = "mnuResourceRevert";
            this.mnuResourceRevert.Text = "Revert Resource Changes";
            //
            // mnuResourceSeparator3
            //
            this.mnuResourceSeparator3.Name = "mnuResourceSeparator3";
            //
            // mnuResourceCopyName
            //
            this.mnuResourceCopyName.Enabled = false;
            this.mnuResourceCopyName.Name = "mnuResourceCopyName";
            this.mnuResourceCopyName.Text = "Copy Resource Name";
            //
            // mnuResourceProperties
            //
            this.mnuResourceProperties.Enabled = false;
            this.mnuResourceProperties.Name = "mnuResourceProperties";
            this.mnuResourceProperties.Text = "Resource Properties";
            //
            // ofdArchive
            //
            this.ofdArchive.AddExtension = false;
            this.ofdArchive.CheckFileExists = true;
            this.ofdArchive.CheckPathExists = true;
            this.ofdArchive.Filter =
                "Supported Archives|*.key;*.bif;*.erf;*.rim;*.mod;*.sav;*.hak|" +
                "KEY Resource Index (*.key)|*.key|" +
                "BIF Resource Archive (*.bif)|*.bif|" +
                "ERF Resource Archive (*.erf)|*.erf|" +
                "RIM Resource Archive (*.rim)|*.rim|" +
                "MOD Module Archive (*.mod)|*.mod|" +
                "SAV Saved Game Archive (*.sav)|*.sav|" +
                "HAK Resource Archive (*.hak)|*.hak|" +
                "All Files (*.*)|*.*";
            this.ofdArchive.Multiselect = false;
            this.ofdArchive.RestoreDirectory = true;
            this.ofdArchive.Title = "Open Resource Archive";
            this.ofdArchive.ValidateNames = true;
            //
            // ofdAddResources
            //
            this.ofdAddResources.AddExtension = false;
            this.ofdAddResources.CheckFileExists = true;
            this.ofdAddResources.CheckPathExists = true;
            this.ofdAddResources.Filter = "All Resource Files (*.*)|*.*";
            this.ofdAddResources.Multiselect = true;
            this.ofdAddResources.RestoreDirectory = true;
            this.ofdAddResources.Title = "Add Resources to Archive";
            this.ofdAddResources.ValidateNames = true;
            //
            // ofdReplaceResource
            //
            this.ofdReplaceResource.AddExtension = false;
            this.ofdReplaceResource.CheckFileExists = true;
            this.ofdReplaceResource.CheckPathExists = true;
            this.ofdReplaceResource.Filter = "All Resource Files (*.*)|*.*";
            this.ofdReplaceResource.Multiselect = false;
            this.ofdReplaceResource.RestoreDirectory = true;
            this.ofdReplaceResource.Title = "Select Replacement Resource";
            this.ofdReplaceResource.ValidateNames = true;
            //
            // sfdArchive
            //
            this.sfdArchive.AddExtension = true;
            this.sfdArchive.CheckPathExists = true;
            this.sfdArchive.DefaultExt = "erf";
            this.sfdArchive.Filter =
                "ERF Resource Archive (*.erf)|*.erf|" +
                "MOD Module Archive (*.mod)|*.mod|" +
                "RIM Resource Archive (*.rim)|*.rim";
            this.sfdArchive.OverwritePrompt = true;
            this.sfdArchive.RestoreDirectory = true;
            this.sfdArchive.Title = "Save Resource Archive";
            this.sfdArchive.ValidateNames = true;
            //
            // sfdOutput
            //
            this.sfdOutput.AddExtension = true;
            this.sfdOutput.CheckPathExists = true;
            this.sfdOutput.DefaultExt = "log";
            this.sfdOutput.FileName = "OdysseyArchiveManager";
            this.sfdOutput.Filter =
                "Log Files (*.log)|*.log|Text Files (*.txt)|*.txt";
            this.sfdOutput.OverwritePrompt = true;
            this.sfdOutput.RestoreDirectory = true;
            this.sfdOutput.Title = "Save Archive Manager Output";
            this.sfdOutput.ValidateNames = true;
            //
            // fbdExtractResources
            //
            this.fbdExtractResources.Description =
                "Select the destination directory for extracted archive resources.";
            this.fbdExtractResources.ShowNewFolderButton = true;
            //
            // erpArchive
            //
            this.erpArchive.BlinkStyle =
                System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.erpArchive.ContainerControl = this;
            //
            // ttpArchive
            //
            this.ttpArchive.AutoPopDelay = 5000;
            this.ttpArchive.InitialDelay = 500;
            this.ttpArchive.ReshowDelay = 100;
            this.ttpArchive.ShowAlways = true;
            this.ttpArchive.SetToolTip(
                this.txtArchiveFile,
                "Displays the path of the currently opened archive.");
            this.ttpArchive.SetToolTip(
                this.btnBrowseArchive,
                "Browse for an existing resource archive.");
            this.ttpArchive.SetToolTip(
                this.cboTargetGame,
                "Specify the intended target game for resource validation.");
            this.ttpArchive.SetToolTip(
                this.cboArchiveAccess,
                "Request an archive access mode, subject to format capabilities.");
            this.ttpArchive.SetToolTip(
                this.tvwArchiveExplorer,
                "Browse archive resource categories.");
            this.ttpArchive.SetToolTip(
                this.txtResourceFilter,
                "Filter resources by filename or resource reference.");
            this.ttpArchive.SetToolTip(
                this.cboResourceType,
                "Filter the archive contents by resource type.");
            this.ttpArchive.SetToolTip(
                this.lvwArchiveResources,
                "Inspect and manage resources contained within the archive.");
            this.ttpArchive.SetToolTip(
                this.prgResourceProperties,
                "Displays metadata for the currently selected resource.");
            this.ttpArchive.SetToolTip(
                this.chkCreateBackup,
                "Create a backup of the original archive before saving changes.");
            this.ttpArchive.SetToolTip(
                this.chkValidateBeforeSave,
                "Validate the archive before committing changes.");
            this.ttpArchive.SetToolTip(
                this.btnCancelOperation,
                "Request cancellation of the current archive operation.");
            //
            // bgwArchiveOperation
            //
            this.bgwArchiveOperation.WorkerReportsProgress = true;
            this.bgwArchiveOperation.WorkerSupportsCancellation = true;
            //
            // OdysseyArchiveManagerForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(1100, 660);
            this.Controls.Add(this.spcMain);
            this.Controls.Add(this.grpArchiveInformation);
            this.Controls.Add(this.tlsArchive);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.stsArchive);
            this.FormBorderStyle =
                System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(940, 590);
            this.Name = "OdysseyArchiveManagerForm";
            this.ShowInTaskbar = false;
            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Odyssey Desktop - Archive Manager";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.tlsArchive.ResumeLayout(false);
            this.tlsArchive.PerformLayout();
            this.grpArchiveInformation.ResumeLayout(false);
            this.grpArchiveInformation.PerformLayout();
            this.spcMain.Panel1.ResumeLayout(false);
            this.spcMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcMain)).EndInit();
            this.spcMain.ResumeLayout(false);
            this.spcExplorer.Panel1.ResumeLayout(false);
            this.spcExplorer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcExplorer)).EndInit();
            this.spcExplorer.ResumeLayout(false);
            this.spcContents.Panel1.ResumeLayout(false);
            this.spcContents.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcContents)).EndInit();
            this.spcContents.ResumeLayout(false);
            this.pnlResourceFilter.ResumeLayout(false);
            this.pnlResourceFilter.PerformLayout();
            this.tabDiagnostics.ResumeLayout(false);
            this.tpgOutput.ResumeLayout(false);
            this.tpgOutput.PerformLayout();
            this.tpgValidation.ResumeLayout(false);
            this.tpgPendingChanges.ResumeLayout(false);
            this.tpgPendingChanges.PerformLayout();
            this.tlsOutput.ResumeLayout(false);
            this.tlsOutput.PerformLayout();
            this.tlsPendingChanges.ResumeLayout(false);
            this.tlsPendingChanges.PerformLayout();
            this.stsArchive.ResumeLayout(false);
            this.stsArchive.PerformLayout();
            this.pnlFooter.ResumeLayout(false);
            this.pnlFooter.PerformLayout();
            this.cmsArchiveExplorer.ResumeLayout(false);
            this.cmsArchiveResources.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.erpArchive)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblFormTitle;
        private System.Windows.Forms.Label lblFormDescription;
        private System.Windows.Forms.ToolStrip tlsArchive;
        private System.Windows.Forms.ToolStripButton tsbNewArchive;
        private System.Windows.Forms.ToolStripButton tsbOpenArchive;
        private System.Windows.Forms.ToolStripButton tsbSaveArchive;
        private System.Windows.Forms.ToolStripButton tsbSaveArchiveAs;
        private System.Windows.Forms.ToolStripButton tsbCloseArchive;
        private System.Windows.Forms.ToolStripSeparator tlsArchiveSeparator1;
        private System.Windows.Forms.ToolStripButton tsbAddResources;
        private System.Windows.Forms.ToolStripButton tsbReplaceResource;
        private System.Windows.Forms.ToolStripButton tsbRemoveResources;
        private System.Windows.Forms.ToolStripButton tsbExtractResources;
        private System.Windows.Forms.ToolStripSeparator tlsArchiveSeparator2;
        private System.Windows.Forms.ToolStripButton tsbValidateArchive;
        private System.Windows.Forms.ToolStripButton tsbRebuildArchive;
        private System.Windows.Forms.ToolStripButton tsbRefreshArchive;
        private System.Windows.Forms.GroupBox grpArchiveInformation;
        private System.Windows.Forms.Label lblArchiveFile;
        private System.Windows.Forms.TextBox txtArchiveFile;
        private System.Windows.Forms.Button btnBrowseArchive;
        private System.Windows.Forms.Label lblArchiveFormat;
        private System.Windows.Forms.Label lblArchiveFormatValue;
        private System.Windows.Forms.Label lblArchiveVersion;
        private System.Windows.Forms.Label lblArchiveVersionValue;
        private System.Windows.Forms.Label lblTargetGame;
        private System.Windows.Forms.ComboBox cboTargetGame;
        private System.Windows.Forms.Label lblArchiveAccess;
        private System.Windows.Forms.ComboBox cboArchiveAccess;
        private System.Windows.Forms.SplitContainer spcMain;
        private System.Windows.Forms.SplitContainer spcExplorer;
        private System.Windows.Forms.Label lblArchiveExplorer;
        private System.Windows.Forms.TreeView tvwArchiveExplorer;
        private System.Windows.Forms.SplitContainer spcContents;
        private System.Windows.Forms.Label lblArchiveContents;
        private System.Windows.Forms.Panel pnlResourceFilter;
        private System.Windows.Forms.Label lblResourceFilter;
        private System.Windows.Forms.TextBox txtResourceFilter;
        private System.Windows.Forms.ComboBox cboResourceType;
        private System.Windows.Forms.Button btnClearFilter;
        private System.Windows.Forms.ListView lvwArchiveResources;
        private System.Windows.Forms.ColumnHeader colResourceName;
        private System.Windows.Forms.ColumnHeader colResourceType;
        private System.Windows.Forms.ColumnHeader colResourceID;
        private System.Windows.Forms.ColumnHeader colResourceSize;
        private System.Windows.Forms.ColumnHeader colResourceOffset;
        private System.Windows.Forms.ColumnHeader colResourceStatus;
        private System.Windows.Forms.Label lblResourceProperties;
        private System.Windows.Forms.ComboBox cboSelectedResource;
        private System.Windows.Forms.PropertyGrid prgResourceProperties;
        private System.Windows.Forms.TabControl tabDiagnostics;
        private System.Windows.Forms.TabPage tpgOutput;
        private System.Windows.Forms.TabPage tpgValidation;
        private System.Windows.Forms.TabPage tpgPendingChanges;
        private System.Windows.Forms.ToolStrip tlsOutput;
        private System.Windows.Forms.ToolStripButton tsbClearOutput;
        private System.Windows.Forms.ToolStripButton tsbSaveOutput;
        private System.Windows.Forms.RichTextBox rtbOutput;
        private System.Windows.Forms.ListView lvwValidation;
        private System.Windows.Forms.ColumnHeader colValidationSeverity;
        private System.Windows.Forms.ColumnHeader colValidationCode;
        private System.Windows.Forms.ColumnHeader colValidationDescription;
        private System.Windows.Forms.ColumnHeader colValidationResource;
        private System.Windows.Forms.ColumnHeader colValidationOffset;
        private System.Windows.Forms.ToolStrip tlsPendingChanges;
        private System.Windows.Forms.ToolStripButton tsbRevertSelected;
        private System.Windows.Forms.ToolStripButton tsbRevertAll;
        private System.Windows.Forms.ListView lvwPendingChanges;
        private System.Windows.Forms.ColumnHeader colChangeAction;
        private System.Windows.Forms.ColumnHeader colChangeResource;
        private System.Windows.Forms.ColumnHeader colChangeOriginalSize;
        private System.Windows.Forms.ColumnHeader colChangeNewSize;
        private System.Windows.Forms.ColumnHeader colChangeSource;
        private System.Windows.Forms.ColumnHeader colChangeStatus;
        private System.Windows.Forms.StatusStrip stsArchive;
        private System.Windows.Forms.ToolStripStatusLabel stlStatus;
        private System.Windows.Forms.ToolStripStatusLabel stlResourceCount;
        private System.Windows.Forms.ToolStripStatusLabel stlModifiedCount;
        private System.Windows.Forms.ToolStripStatusLabel stlArchiveSize;
        private System.Windows.Forms.ToolStripProgressBar stpArchiveProgress;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.CheckBox chkCreateBackup;
        private System.Windows.Forms.CheckBox chkValidateBeforeSave;
        private System.Windows.Forms.Button btnCancelOperation;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.ContextMenuStrip cmsArchiveExplorer;
        private System.Windows.Forms.ToolStripMenuItem mnuExplorerRefresh;
        private System.Windows.Forms.ToolStripMenuItem mnuExplorerExpandAll;
        private System.Windows.Forms.ToolStripMenuItem mnuExplorerCollapseAll;
        private System.Windows.Forms.ToolStripSeparator mnuExplorerSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuExplorerExtract;
        private System.Windows.Forms.ToolStripMenuItem mnuExplorerProperties;
        private System.Windows.Forms.ContextMenuStrip cmsArchiveResources;
        private System.Windows.Forms.ToolStripMenuItem mnuResourceOpen;
        private System.Windows.Forms.ToolStripMenuItem mnuResourceOpenReadOnly;
        private System.Windows.Forms.ToolStripSeparator mnuResourceSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuResourceAdd;
        private System.Windows.Forms.ToolStripMenuItem mnuResourceReplace;
        private System.Windows.Forms.ToolStripMenuItem mnuResourceRename;
        private System.Windows.Forms.ToolStripMenuItem mnuResourceRemove;
        private System.Windows.Forms.ToolStripSeparator mnuResourceSeparator2;
        private System.Windows.Forms.ToolStripMenuItem mnuResourceExtract;
        private System.Windows.Forms.ToolStripMenuItem mnuResourceValidate;
        private System.Windows.Forms.ToolStripMenuItem mnuResourceRevert;
        private System.Windows.Forms.ToolStripSeparator mnuResourceSeparator3;
        private System.Windows.Forms.ToolStripMenuItem mnuResourceCopyName;
        private System.Windows.Forms.ToolStripMenuItem mnuResourceProperties;
        private System.Windows.Forms.OpenFileDialog ofdArchive;
        private System.Windows.Forms.OpenFileDialog ofdAddResources;
        private System.Windows.Forms.OpenFileDialog ofdReplaceResource;
        private System.Windows.Forms.SaveFileDialog sfdArchive;
        private System.Windows.Forms.SaveFileDialog sfdOutput;
        private System.Windows.Forms.FolderBrowserDialog fbdExtractResources;
        private System.Windows.Forms.ErrorProvider erpArchive;
        private System.Windows.Forms.ToolTip ttpArchive;
        private System.ComponentModel.BackgroundWorker bgwArchiveOperation;
    }
}
