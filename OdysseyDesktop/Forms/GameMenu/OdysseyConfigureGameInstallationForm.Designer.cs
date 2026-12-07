
namespace OdysseyDesktop.Forms.GameMenu
{
    partial class OdysseyConfigureGameInstallationForm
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
            this.spcInstallations = new System.Windows.Forms.SplitContainer();
            this.lblRegisteredInstallations = new System.Windows.Forms.Label();
            this.lvwInstallations = new System.Windows.Forms.ListView();
            this.colInstallationName = new System.Windows.Forms.ColumnHeader();
            this.colInstallationStatus = new System.Windows.Forms.ColumnHeader();
            this.btnAddInstallation = new System.Windows.Forms.Button();
            this.btnRemoveInstallation = new System.Windows.Forms.Button();
            this.btnSetDefault = new System.Windows.Forms.Button();
            this.btnAutoDetect = new System.Windows.Forms.Button();
            this.lblInstallationConfiguration = new System.Windows.Forms.Label();
            this.tabInstallationConfiguration = new System.Windows.Forms.TabControl();
            this.tpgGeneral = new System.Windows.Forms.TabPage();
            this.tpgResourcePaths = new System.Windows.Forms.TabPage();
            this.tpgLaunchOptions = new System.Windows.Forms.TabPage();
            this.tpgValidation = new System.Windows.Forms.TabPage();
            this.lblGeneralTitle = new System.Windows.Forms.Label();
            this.lblDisplayName = new System.Windows.Forms.Label();
            this.txtDisplayName = new System.Windows.Forms.TextBox();
            this.lblTargetGame = new System.Windows.Forms.Label();
            this.cboTargetGame = new System.Windows.Forms.ComboBox();
            this.lblDistribution = new System.Windows.Forms.Label();
            this.cboDistribution = new System.Windows.Forms.ComboBox();
            this.lblInstallationPath = new System.Windows.Forms.Label();
            this.txtInstallationPath = new System.Windows.Forms.TextBox();
            this.btnBrowseInstallation = new System.Windows.Forms.Button();
            this.lblGameExecutable = new System.Windows.Forms.Label();
            this.txtGameExecutable = new System.Windows.Forms.TextBox();
            this.btnBrowseExecutable = new System.Windows.Forms.Button();
            this.lblGameVersion = new System.Windows.Forms.Label();
            this.txtGameVersion = new System.Windows.Forms.TextBox();
            this.lblInstallationStatus = new System.Windows.Forms.Label();
            this.txtInstallationStatus = new System.Windows.Forms.TextBox();
            this.chkProtectGameResources = new System.Windows.Forms.CheckBox();
            this.chkValidateOnStartup = new System.Windows.Forms.CheckBox();
            this.lblResourcePathsTitle = new System.Windows.Forms.Label();
            this.lblResourcePathsDescription = new System.Windows.Forms.Label();
            this.lblKeyFile = new System.Windows.Forms.Label();
            this.txtKeyFile = new System.Windows.Forms.TextBox();
            this.btnBrowseKeyFile = new System.Windows.Forms.Button();
            this.lblDataDirectory = new System.Windows.Forms.Label();
            this.txtDataDirectory = new System.Windows.Forms.TextBox();
            this.btnBrowseDataDirectory = new System.Windows.Forms.Button();
            this.lblTalkTable = new System.Windows.Forms.Label();
            this.txtTalkTable = new System.Windows.Forms.TextBox();
            this.btnBrowseTalkTable = new System.Windows.Forms.Button();
            this.lblModulesDirectory = new System.Windows.Forms.Label();
            this.txtModulesDirectory = new System.Windows.Forms.TextBox();
            this.btnBrowseModulesDirectory = new System.Windows.Forms.Button();
            this.lblOverrideDirectory = new System.Windows.Forms.Label();
            this.txtOverrideDirectory = new System.Windows.Forms.TextBox();
            this.btnBrowseOverrideDirectory = new System.Windows.Forms.Button();
            this.lblTextureDirectory = new System.Windows.Forms.Label();
            this.txtTextureDirectory = new System.Windows.Forms.TextBox();
            this.btnBrowseTextureDirectory = new System.Windows.Forms.Button();
            this.lblLipsDirectory = new System.Windows.Forms.Label();
            this.txtLipsDirectory = new System.Windows.Forms.TextBox();
            this.btnBrowseLipsDirectory = new System.Windows.Forms.Button();
            this.lblMusicDirectory = new System.Windows.Forms.Label();
            this.txtMusicDirectory = new System.Windows.Forms.TextBox();
            this.btnBrowseMusicDirectory = new System.Windows.Forms.Button();
            this.lblVoiceDirectory = new System.Windows.Forms.Label();
            this.txtVoiceDirectory = new System.Windows.Forms.TextBox();
            this.btnBrowseVoiceDirectory = new System.Windows.Forms.Button();
            this.lblSoundsDirectory = new System.Windows.Forms.Label();
            this.txtSoundsDirectory = new System.Windows.Forms.TextBox();
            this.btnBrowseSoundsDirectory = new System.Windows.Forms.Button();
            this.lblMoviesDirectory = new System.Windows.Forms.Label();
            this.txtMoviesDirectory = new System.Windows.Forms.TextBox();
            this.btnBrowseMoviesDirectory = new System.Windows.Forms.Button();
            this.lblSaveGamesDirectory = new System.Windows.Forms.Label();
            this.txtSaveGamesDirectory = new System.Windows.Forms.TextBox();
            this.btnBrowseSaveGamesDirectory = new System.Windows.Forms.Button();
            this.btnRestoreResourcePaths = new System.Windows.Forms.Button();
            this.btnValidateResourcePaths = new System.Windows.Forms.Button();
            this.lblLaunchOptionsTitle = new System.Windows.Forms.Label();
            this.lblLaunchOptionsDescription = new System.Windows.Forms.Label();
            this.lblWorkingDirectory = new System.Windows.Forms.Label();
            this.txtWorkingDirectory = new System.Windows.Forms.TextBox();
            this.btnBrowseWorkingDirectory = new System.Windows.Forms.Button();
            this.lblLaunchArguments = new System.Windows.Forms.Label();
            this.txtLaunchArguments = new System.Windows.Forms.TextBox();
            this.grpLaunchBehaviour = new System.Windows.Forms.GroupBox();
            this.chkValidateBeforeLaunch = new System.Windows.Forms.CheckBox();
            this.chkMinimiseOnLaunch = new System.Windows.Forms.CheckBox();
            this.chkRestoreOnExit = new System.Windows.Forms.CheckBox();
            this.chkMonitorGameProcess = new System.Windows.Forms.CheckBox();
            this.grpGameConfiguration = new System.Windows.Forms.GroupBox();
            this.lblGameConfigurationFile = new System.Windows.Forms.Label();
            this.txtGameConfigurationFile = new System.Windows.Forms.TextBox();
            this.btnBrowseGameConfiguration = new System.Windows.Forms.Button();
            this.chkBackupGameConfiguration = new System.Windows.Forms.CheckBox();
            this.btnOpenGameConfiguration = new System.Windows.Forms.Button();
            this.btnTestLaunch = new System.Windows.Forms.Button();
            this.lblValidationTitle = new System.Windows.Forms.Label();
            this.lblValidationDescription = new System.Windows.Forms.Label();
            this.spcValidation = new System.Windows.Forms.SplitContainer();
            this.lvwValidationResults = new System.Windows.Forms.ListView();
            this.colValidationCheck = new System.Windows.Forms.ColumnHeader();
            this.colValidationStatus = new System.Windows.Forms.ColumnHeader();
            this.colValidationDescription = new System.Windows.Forms.ColumnHeader();
            this.pnlValidationDetails = new System.Windows.Forms.Panel();
            this.lblValidationDetails = new System.Windows.Forms.Label();
            this.rtbValidationDetails = new System.Windows.Forms.RichTextBox();
            this.btnValidateInstallation = new System.Windows.Forms.Button();
            this.btnClearValidation = new System.Windows.Forms.Button();
            this.btnExportValidation = new System.Windows.Forms.Button();
            this.lblValidationSummary = new System.Windows.Forms.Label();
            this.lblSeparator = new System.Windows.Forms.Label();
            this.lblInstallationCount = new System.Windows.Forms.Label();
            this.lblOperationStatus = new System.Windows.Forms.Label();
            this.prgOperation = new System.Windows.Forms.ProgressBar();
            this.btnValidateAll = new System.Windows.Forms.Button();
            this.btnApply = new System.Windows.Forms.Button();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.fbdGameDirectory = new System.Windows.Forms.FolderBrowserDialog();
            this.ofdGameExecutable = new System.Windows.Forms.OpenFileDialog();
            this.ofdResourceFile = new System.Windows.Forms.OpenFileDialog();
            this.sfdValidationReport = new System.Windows.Forms.SaveFileDialog();
            this.erpInstallation = new System.Windows.Forms.ErrorProvider(this.components);
            this.ttpInstallation = new System.Windows.Forms.ToolTip(this.components);
            this.cmsInstallations = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuInstallationAdd = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuInstallationRemove = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuInstallationSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuInstallationSetDefault = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuInstallationValidate = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuInstallationLaunch = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuInstallationSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuInstallationOpenDirectory = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuInstallationCopyPath = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuInstallationRefresh = new System.Windows.Forms.ToolStripMenuItem();
            this.components.Add(this.fbdGameDirectory);
            this.components.Add(this.ofdGameExecutable);
            this.components.Add(this.ofdResourceFile);
            this.components.Add(this.sfdValidationReport);
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcInstallations)).BeginInit();
            this.spcInstallations.Panel1.SuspendLayout();
            this.spcInstallations.Panel2.SuspendLayout();
            this.spcInstallations.SuspendLayout();
            this.tabInstallationConfiguration.SuspendLayout();
            this.tpgGeneral.SuspendLayout();
            this.tpgResourcePaths.SuspendLayout();
            this.tpgLaunchOptions.SuspendLayout();
            this.tpgValidation.SuspendLayout();
            this.grpLaunchBehaviour.SuspendLayout();
            this.grpGameConfiguration.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcValidation)).BeginInit();
            this.spcValidation.Panel1.SuspendLayout();
            this.spcValidation.Panel2.SuspendLayout();
            this.spcValidation.SuspendLayout();
            this.pnlValidationDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.erpInstallation)).BeginInit();
            this.cmsInstallations.SuspendLayout();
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
            this.pnlHeader.Size = new System.Drawing.Size(1000, 72);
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
            this.lblFormTitle.Text = "Configure Game Installations";
            //
            // lblFormDescription
            //
            this.lblFormDescription.AutoSize = true;
            this.lblFormDescription.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblFormDescription.Location = new System.Drawing.Point(15, 45);
            this.lblFormDescription.Name = "lblFormDescription";
            this.lblFormDescription.TabIndex = 1;
            this.lblFormDescription.Text = "Register, configure and validate game installations for use with Odyssey Desktop.";
            //
            // spcInstallations
            //
            this.spcInstallations.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.spcInstallations.FixedPanel = System.Windows.Forms.FixedPanel.None;
            this.spcInstallations.IsSplitterFixed = false;
            this.spcInstallations.Location = new System.Drawing.Point(12, 84);
            this.spcInstallations.Name = "spcInstallations";
            //
            // spcInstallations.Panel1
            //
            this.spcInstallations.Panel1.Controls.Add(this.lblRegisteredInstallations);
            this.spcInstallations.Panel1.Controls.Add(this.lvwInstallations);
            this.spcInstallations.Panel1.Controls.Add(this.btnAddInstallation);
            this.spcInstallations.Panel1.Controls.Add(this.btnRemoveInstallation);
            this.spcInstallations.Panel1.Controls.Add(this.btnSetDefault);
            this.spcInstallations.Panel1.Controls.Add(this.btnAutoDetect);
            //
            // spcInstallations.Panel2
            //
            this.spcInstallations.Panel2.Controls.Add(this.lblInstallationConfiguration);
            this.spcInstallations.Panel2.Controls.Add(this.tabInstallationConfiguration);
            this.spcInstallations.Size = new System.Drawing.Size(976, 430);
            this.spcInstallations.SplitterWidth = 6;
            this.spcInstallations.SplitterDistance = 274;
            this.spcInstallations.Panel1MinSize = 274;
            this.spcInstallations.Panel2MinSize = 560;
            this.spcInstallations.TabIndex = 1;
            //
            // lblRegisteredInstallations
            //
            this.lblRegisteredInstallations.AutoSize = true;
            this.lblRegisteredInstallations.Font = new System.Drawing.Font(
                "Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblRegisteredInstallations.Location = new System.Drawing.Point(0, 0);
            this.lblRegisteredInstallations.Name = "lblRegisteredInstallations";
            this.lblRegisteredInstallations.TabIndex = 0;
            this.lblRegisteredInstallations.Text = "Registered Installations";
            //
            // lvwInstallations
            //
            this.lvwInstallations.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.lvwInstallations.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
                this.colInstallationName,
                this.colInstallationStatus});
            this.lvwInstallations.ContextMenuStrip = this.cmsInstallations;
            this.lvwInstallations.FullRowSelect = true;
            this.lvwInstallations.HideSelection = false;
            this.lvwInstallations.Location = new System.Drawing.Point(0, 20);
            this.lvwInstallations.MultiSelect = false;
            this.lvwInstallations.Name = "lvwInstallations";
            this.lvwInstallations.ShowItemToolTips = true;
            this.lvwInstallations.Size = new System.Drawing.Size(274, 348);
            this.lvwInstallations.TabIndex = 1;
            this.lvwInstallations.UseCompatibleStateImageBehavior = false;
            this.lvwInstallations.View = System.Windows.Forms.View.Details;
            //
            // colInstallationName
            //
            this.colInstallationName.Text = "Installation";
            this.colInstallationName.Width = 180;
            //
            // colInstallationStatus
            //
            this.colInstallationStatus.Text = "Status";
            this.colInstallationStatus.Width = 88;
            //
            // btnAddInstallation
            //
            this.btnAddInstallation.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left));
            this.btnAddInstallation.Location = new System.Drawing.Point(0, 374);
            this.btnAddInstallation.Name = "btnAddInstallation";
            this.btnAddInstallation.Size = new System.Drawing.Size(88, 25);
            this.btnAddInstallation.TabIndex = 2;
            this.btnAddInstallation.Text = "Add";
            this.btnAddInstallation.UseVisualStyleBackColor = true;
            //
            // btnRemoveInstallation
            //
            this.btnRemoveInstallation.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left));
            this.btnRemoveInstallation.Location = new System.Drawing.Point(93, 374);
            this.btnRemoveInstallation.Name = "btnRemoveInstallation";
            this.btnRemoveInstallation.Size = new System.Drawing.Size(88, 25);
            this.btnRemoveInstallation.TabIndex = 3;
            this.btnRemoveInstallation.Text = "Remove";
            this.btnRemoveInstallation.UseVisualStyleBackColor = true;
            //
            // btnSetDefault
            //
            this.btnSetDefault.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left));
            this.btnSetDefault.Location = new System.Drawing.Point(186, 374);
            this.btnSetDefault.Name = "btnSetDefault";
            this.btnSetDefault.Size = new System.Drawing.Size(88, 25);
            this.btnSetDefault.TabIndex = 4;
            this.btnSetDefault.Text = "Set Default";
            this.btnSetDefault.UseVisualStyleBackColor = true;
            //
            // btnAutoDetect
            //
            this.btnAutoDetect.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.btnAutoDetect.Location = new System.Drawing.Point(0, 405);
            this.btnAutoDetect.Name = "btnAutoDetect";
            this.btnAutoDetect.Size = new System.Drawing.Size(274, 25);
            this.btnAutoDetect.TabIndex = 5;
            this.btnAutoDetect.Text = "Auto-Detect Installations";
            this.btnAutoDetect.UseVisualStyleBackColor = true;
            //
            // lblInstallationConfiguration
            //
            this.lblInstallationConfiguration.AutoSize = true;
            this.lblInstallationConfiguration.Font = new System.Drawing.Font(
                "Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblInstallationConfiguration.Location = new System.Drawing.Point(0, 0);
            this.lblInstallationConfiguration.Name = "lblInstallationConfiguration";
            this.lblInstallationConfiguration.TabIndex = 0;
            this.lblInstallationConfiguration.Text = "Installation Configuration";
            //
            // tabInstallationConfiguration
            //
            this.tabInstallationConfiguration.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.tabInstallationConfiguration.Controls.Add(this.tpgGeneral);
            this.tabInstallationConfiguration.Controls.Add(this.tpgResourcePaths);
            this.tabInstallationConfiguration.Controls.Add(this.tpgLaunchOptions);
            this.tabInstallationConfiguration.Controls.Add(this.tpgValidation);
            this.tabInstallationConfiguration.Location = new System.Drawing.Point(0, 20);
            this.tabInstallationConfiguration.Name = "tabInstallationConfiguration";
            this.tabInstallationConfiguration.SelectedIndex = 0;
            this.tabInstallationConfiguration.Size = new System.Drawing.Size(696, 410);
            this.tabInstallationConfiguration.TabIndex = 1;
            //
            // tpgGeneral
            //
            this.tpgGeneral.AutoScroll = true;
            this.tpgGeneral.Controls.Add(this.lblGeneralTitle);
            this.tpgGeneral.Controls.Add(this.lblDisplayName);
            this.tpgGeneral.Controls.Add(this.txtDisplayName);
            this.tpgGeneral.Controls.Add(this.lblTargetGame);
            this.tpgGeneral.Controls.Add(this.cboTargetGame);
            this.tpgGeneral.Controls.Add(this.lblDistribution);
            this.tpgGeneral.Controls.Add(this.cboDistribution);
            this.tpgGeneral.Controls.Add(this.lblInstallationPath);
            this.tpgGeneral.Controls.Add(this.txtInstallationPath);
            this.tpgGeneral.Controls.Add(this.btnBrowseInstallation);
            this.tpgGeneral.Controls.Add(this.lblGameExecutable);
            this.tpgGeneral.Controls.Add(this.txtGameExecutable);
            this.tpgGeneral.Controls.Add(this.btnBrowseExecutable);
            this.tpgGeneral.Controls.Add(this.lblGameVersion);
            this.tpgGeneral.Controls.Add(this.txtGameVersion);
            this.tpgGeneral.Controls.Add(this.lblInstallationStatus);
            this.tpgGeneral.Controls.Add(this.txtInstallationStatus);
            this.tpgGeneral.Controls.Add(this.chkProtectGameResources);
            this.tpgGeneral.Controls.Add(this.chkValidateOnStartup);
            this.tpgGeneral.Location = new System.Drawing.Point(4, 22);
            this.tpgGeneral.Name = "tpgGeneral";
            this.tpgGeneral.Padding = new System.Windows.Forms.Padding(3);
            this.tpgGeneral.Size = new System.Drawing.Size(688, 384);
            this.tpgGeneral.TabIndex = 0;
            this.tpgGeneral.Text = "General";
            this.tpgGeneral.UseVisualStyleBackColor = true;
            //
            // lblGeneralTitle
            //
            this.lblGeneralTitle.AutoSize = true;
            this.lblGeneralTitle.Font = new System.Drawing.Font(
                "Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblGeneralTitle.ForeColor = System.Drawing.Color.FromArgb(35, 52, 75);
            this.lblGeneralTitle.Location = new System.Drawing.Point(12, 12);
            this.lblGeneralTitle.Name = "lblGeneralTitle";
            this.lblGeneralTitle.TabIndex = 0;
            this.lblGeneralTitle.Text = "General Installation Settings";
            //
            // lblDisplayName
            //
            this.lblDisplayName.AutoSize = true;
            this.lblDisplayName.Location = new System.Drawing.Point(12, 49);
            this.lblDisplayName.Name = "lblDisplayName";
            this.lblDisplayName.TabIndex = 1;
            this.lblDisplayName.Text = "Display Name:";
            //
            // txtDisplayName
            //
            this.txtDisplayName.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.txtDisplayName.Location = new System.Drawing.Point(142, 46);
            this.txtDisplayName.Name = "txtDisplayName";
            this.txtDisplayName.Size = new System.Drawing.Size(532, 20);
            this.txtDisplayName.TabIndex = 2;
            //
            // lblTargetGame
            //
            this.lblTargetGame.AutoSize = true;
            this.lblTargetGame.Location = new System.Drawing.Point(12, 81);
            this.lblTargetGame.Name = "lblTargetGame";
            this.lblTargetGame.TabIndex = 3;
            this.lblTargetGame.Text = "Target Game:";
            //
            // cboTargetGame
            //
            this.cboTargetGame.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.cboTargetGame.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTargetGame.FormattingEnabled = true;
            this.cboTargetGame.Items.AddRange(new object[] {
                "Star Wars: Knights of the Old Republic",
                "Star Wars: Knights of the Old Republic II - The Sith Lords"});
            this.cboTargetGame.Location = new System.Drawing.Point(142, 78);
            this.cboTargetGame.Name = "cboTargetGame";
            this.cboTargetGame.Size = new System.Drawing.Size(532, 21);
            this.cboTargetGame.TabIndex = 4;
            //
            // lblDistribution
            //
            this.lblDistribution.AutoSize = true;
            this.lblDistribution.Location = new System.Drawing.Point(12, 113);
            this.lblDistribution.Name = "lblDistribution";
            this.lblDistribution.TabIndex = 5;
            this.lblDistribution.Text = "Distribution:";
            //
            // cboDistribution
            //
            this.cboDistribution.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.cboDistribution.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDistribution.FormattingEnabled = true;
            this.cboDistribution.Items.AddRange(new object[] {
                "Steam",
                "GOG",
                "Retail / Disc",
                "EA App / Origin",
                "Custom Installation",
                "Unknown"});
            this.cboDistribution.Location = new System.Drawing.Point(142, 110);
            this.cboDistribution.Name = "cboDistribution";
            this.cboDistribution.Size = new System.Drawing.Size(532, 21);
            this.cboDistribution.TabIndex = 6;
            //
            // lblInstallationPath
            //
            this.lblInstallationPath.AutoSize = true;
            this.lblInstallationPath.Location = new System.Drawing.Point(12, 145);
            this.lblInstallationPath.Name = "lblInstallationPath";
            this.lblInstallationPath.TabIndex = 7;
            this.lblInstallationPath.Text = "Installation Path:";
            //
            // txtInstallationPath
            //
            this.txtInstallationPath.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.txtInstallationPath.Location = new System.Drawing.Point(142, 142);
            this.txtInstallationPath.Name = "txtInstallationPath";
            this.txtInstallationPath.Size = new System.Drawing.Size(442, 20);
            this.txtInstallationPath.TabIndex = 8;
            //
            // btnBrowseInstallation
            //
            this.btnBrowseInstallation.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right));
            this.btnBrowseInstallation.Location = new System.Drawing.Point(590, 140);
            this.btnBrowseInstallation.Name = "btnBrowseInstallation";
            this.btnBrowseInstallation.Size = new System.Drawing.Size(84, 24);
            this.btnBrowseInstallation.TabIndex = 9;
            this.btnBrowseInstallation.Text = "Browse...";
            this.btnBrowseInstallation.UseVisualStyleBackColor = true;
            //
            // lblGameExecutable
            //
            this.lblGameExecutable.AutoSize = true;
            this.lblGameExecutable.Location = new System.Drawing.Point(12, 177);
            this.lblGameExecutable.Name = "lblGameExecutable";
            this.lblGameExecutable.TabIndex = 10;
            this.lblGameExecutable.Text = "Game Executable:";
            //
            // txtGameExecutable
            //
            this.txtGameExecutable.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.txtGameExecutable.Location = new System.Drawing.Point(142, 174);
            this.txtGameExecutable.Name = "txtGameExecutable";
            this.txtGameExecutable.Size = new System.Drawing.Size(442, 20);
            this.txtGameExecutable.TabIndex = 11;
            //
            // btnBrowseExecutable
            //
            this.btnBrowseExecutable.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right));
            this.btnBrowseExecutable.Location = new System.Drawing.Point(590, 172);
            this.btnBrowseExecutable.Name = "btnBrowseExecutable";
            this.btnBrowseExecutable.Size = new System.Drawing.Size(84, 24);
            this.btnBrowseExecutable.TabIndex = 12;
            this.btnBrowseExecutable.Text = "Browse...";
            this.btnBrowseExecutable.UseVisualStyleBackColor = true;
            //
            // lblGameVersion
            //
            this.lblGameVersion.AutoSize = true;
            this.lblGameVersion.Location = new System.Drawing.Point(12, 209);
            this.lblGameVersion.Name = "lblGameVersion";
            this.lblGameVersion.TabIndex = 13;
            this.lblGameVersion.Text = "Game Version:";
            //
            // txtGameVersion
            //
            this.txtGameVersion.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.txtGameVersion.Location = new System.Drawing.Point(142, 206);
            this.txtGameVersion.Name = "txtGameVersion";
            this.txtGameVersion.ReadOnly = true;
            this.txtGameVersion.Size = new System.Drawing.Size(532, 20);
            this.txtGameVersion.TabIndex = 14;
            this.txtGameVersion.Text = "Not detected";
            //
            // lblInstallationStatus
            //
            this.lblInstallationStatus.AutoSize = true;
            this.lblInstallationStatus.Location = new System.Drawing.Point(12, 241);
            this.lblInstallationStatus.Name = "lblInstallationStatus";
            this.lblInstallationStatus.TabIndex = 15;
            this.lblInstallationStatus.Text = "Installation Status:";
            //
            // txtInstallationStatus
            //
            this.txtInstallationStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.txtInstallationStatus.Location = new System.Drawing.Point(142, 238);
            this.txtInstallationStatus.Name = "txtInstallationStatus";
            this.txtInstallationStatus.ReadOnly = true;
            this.txtInstallationStatus.Size = new System.Drawing.Size(532, 20);
            this.txtInstallationStatus.TabIndex = 16;
            this.txtInstallationStatus.Text = "Not validated";
            //
            // chkProtectGameResources
            //
            this.chkProtectGameResources.AutoSize = true;
            this.chkProtectGameResources.Checked = true;
            this.chkProtectGameResources.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkProtectGameResources.Location = new System.Drawing.Point(15, 280);
            this.chkProtectGameResources.Name = "chkProtectGameResources";
            this.chkProtectGameResources.TabIndex = 17;
            this.chkProtectGameResources.Text = "Protect original game resources from modification";
            this.chkProtectGameResources.UseVisualStyleBackColor = true;
            //
            // chkValidateOnStartup
            //
            this.chkValidateOnStartup.AutoSize = true;
            this.chkValidateOnStartup.Checked = true;
            this.chkValidateOnStartup.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkValidateOnStartup.Location = new System.Drawing.Point(15, 306);
            this.chkValidateOnStartup.Name = "chkValidateOnStartup";
            this.chkValidateOnStartup.TabIndex = 18;
            this.chkValidateOnStartup.Text = "Validate installation when Odyssey Desktop starts";
            this.chkValidateOnStartup.UseVisualStyleBackColor = true;
            //
            // tpgResourcePaths
            //
            this.tpgResourcePaths.AutoScroll = true;
            this.tpgResourcePaths.Controls.Add(this.lblResourcePathsTitle);
            this.tpgResourcePaths.Controls.Add(this.lblResourcePathsDescription);
            this.tpgResourcePaths.Controls.Add(this.lblKeyFile);
            this.tpgResourcePaths.Controls.Add(this.txtKeyFile);
            this.tpgResourcePaths.Controls.Add(this.btnBrowseKeyFile);
            this.tpgResourcePaths.Controls.Add(this.lblDataDirectory);
            this.tpgResourcePaths.Controls.Add(this.txtDataDirectory);
            this.tpgResourcePaths.Controls.Add(this.btnBrowseDataDirectory);
            this.tpgResourcePaths.Controls.Add(this.lblTalkTable);
            this.tpgResourcePaths.Controls.Add(this.txtTalkTable);
            this.tpgResourcePaths.Controls.Add(this.btnBrowseTalkTable);
            this.tpgResourcePaths.Controls.Add(this.lblModulesDirectory);
            this.tpgResourcePaths.Controls.Add(this.txtModulesDirectory);
            this.tpgResourcePaths.Controls.Add(this.btnBrowseModulesDirectory);
            this.tpgResourcePaths.Controls.Add(this.lblOverrideDirectory);
            this.tpgResourcePaths.Controls.Add(this.txtOverrideDirectory);
            this.tpgResourcePaths.Controls.Add(this.btnBrowseOverrideDirectory);
            this.tpgResourcePaths.Controls.Add(this.lblTextureDirectory);
            this.tpgResourcePaths.Controls.Add(this.txtTextureDirectory);
            this.tpgResourcePaths.Controls.Add(this.btnBrowseTextureDirectory);
            this.tpgResourcePaths.Controls.Add(this.lblLipsDirectory);
            this.tpgResourcePaths.Controls.Add(this.txtLipsDirectory);
            this.tpgResourcePaths.Controls.Add(this.btnBrowseLipsDirectory);
            this.tpgResourcePaths.Controls.Add(this.lblMusicDirectory);
            this.tpgResourcePaths.Controls.Add(this.txtMusicDirectory);
            this.tpgResourcePaths.Controls.Add(this.btnBrowseMusicDirectory);
            this.tpgResourcePaths.Controls.Add(this.lblVoiceDirectory);
            this.tpgResourcePaths.Controls.Add(this.txtVoiceDirectory);
            this.tpgResourcePaths.Controls.Add(this.btnBrowseVoiceDirectory);
            this.tpgResourcePaths.Controls.Add(this.lblSoundsDirectory);
            this.tpgResourcePaths.Controls.Add(this.txtSoundsDirectory);
            this.tpgResourcePaths.Controls.Add(this.btnBrowseSoundsDirectory);
            this.tpgResourcePaths.Controls.Add(this.lblMoviesDirectory);
            this.tpgResourcePaths.Controls.Add(this.txtMoviesDirectory);
            this.tpgResourcePaths.Controls.Add(this.btnBrowseMoviesDirectory);
            this.tpgResourcePaths.Controls.Add(this.lblSaveGamesDirectory);
            this.tpgResourcePaths.Controls.Add(this.txtSaveGamesDirectory);
            this.tpgResourcePaths.Controls.Add(this.btnBrowseSaveGamesDirectory);
            this.tpgResourcePaths.Controls.Add(this.btnRestoreResourcePaths);
            this.tpgResourcePaths.Controls.Add(this.btnValidateResourcePaths);
            this.tpgResourcePaths.Location = new System.Drawing.Point(4, 22);
            this.tpgResourcePaths.Name = "tpgResourcePaths";
            this.tpgResourcePaths.Padding = new System.Windows.Forms.Padding(3);
            this.tpgResourcePaths.Size = new System.Drawing.Size(688, 384);
            this.tpgResourcePaths.TabIndex = 1;
            this.tpgResourcePaths.Text = "Resource Paths";
            this.tpgResourcePaths.UseVisualStyleBackColor = true;
            //
            // lblResourcePathsTitle
            //
            this.lblResourcePathsTitle.AutoSize = true;
            this.lblResourcePathsTitle.Font = new System.Drawing.Font(
                "Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblResourcePathsTitle.ForeColor = System.Drawing.Color.FromArgb(35, 52, 75);
            this.lblResourcePathsTitle.Location = new System.Drawing.Point(12, 12);
            this.lblResourcePathsTitle.Name = "lblResourcePathsTitle";
            this.lblResourcePathsTitle.TabIndex = 0;
            this.lblResourcePathsTitle.Text = "Game Resource Locations";
            //
            // lblResourcePathsDescription
            //
            this.lblResourcePathsDescription.AutoSize = true;
            this.lblResourcePathsDescription.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblResourcePathsDescription.Location = new System.Drawing.Point(14, 40);
            this.lblResourcePathsDescription.Name = "lblResourcePathsDescription";
            this.lblResourcePathsDescription.TabIndex = 1;
            this.lblResourcePathsDescription.Text = "Configure the files and directories used by the Odyssey resource system.";
            //
            // lblKeyFile
            //
            this.lblKeyFile.AutoSize = true;
            this.lblKeyFile.Location = new System.Drawing.Point(12, 71);
            this.lblKeyFile.Name = "lblKeyFile";
            this.lblKeyFile.TabIndex = 2;
            this.lblKeyFile.Text = "KEY File:";
            //
            // txtKeyFile
            //
            this.txtKeyFile.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.txtKeyFile.Location = new System.Drawing.Point(142, 68);
            this.txtKeyFile.Name = "txtKeyFile";
            this.txtKeyFile.Size = new System.Drawing.Size(422, 20);
            this.txtKeyFile.TabIndex = 3;
            //
            // btnBrowseKeyFile
            //
            this.btnBrowseKeyFile.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right));
            this.btnBrowseKeyFile.Location = new System.Drawing.Point(570, 66);
            this.btnBrowseKeyFile.Name = "btnBrowseKeyFile";
            this.btnBrowseKeyFile.Size = new System.Drawing.Size(84, 24);
            this.btnBrowseKeyFile.TabIndex = 4;
            this.btnBrowseKeyFile.Text = "Browse...";
            this.btnBrowseKeyFile.UseVisualStyleBackColor = true;
            //
            // lblDataDirectory
            //
            this.lblDataDirectory.AutoSize = true;
            this.lblDataDirectory.Location = new System.Drawing.Point(12, 101);
            this.lblDataDirectory.Name = "lblDataDirectory";
            this.lblDataDirectory.TabIndex = 5;
            this.lblDataDirectory.Text = "BIF / Data Directory:";
            //
            // txtDataDirectory
            //
            this.txtDataDirectory.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.txtDataDirectory.Location = new System.Drawing.Point(142, 98);
            this.txtDataDirectory.Name = "txtDataDirectory";
            this.txtDataDirectory.Size = new System.Drawing.Size(422, 20);
            this.txtDataDirectory.TabIndex = 6;
            //
            // btnBrowseDataDirectory
            //
            this.btnBrowseDataDirectory.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right));
            this.btnBrowseDataDirectory.Location = new System.Drawing.Point(570, 96);
            this.btnBrowseDataDirectory.Name = "btnBrowseDataDirectory";
            this.btnBrowseDataDirectory.Size = new System.Drawing.Size(84, 24);
            this.btnBrowseDataDirectory.TabIndex = 7;
            this.btnBrowseDataDirectory.Text = "Browse...";
            this.btnBrowseDataDirectory.UseVisualStyleBackColor = true;
            //
            // lblTalkTable
            //
            this.lblTalkTable.AutoSize = true;
            this.lblTalkTable.Location = new System.Drawing.Point(12, 131);
            this.lblTalkTable.Name = "lblTalkTable";
            this.lblTalkTable.TabIndex = 8;
            this.lblTalkTable.Text = "Talk Table:";
            //
            // txtTalkTable
            //
            this.txtTalkTable.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.txtTalkTable.Location = new System.Drawing.Point(142, 128);
            this.txtTalkTable.Name = "txtTalkTable";
            this.txtTalkTable.Size = new System.Drawing.Size(422, 20);
            this.txtTalkTable.TabIndex = 9;
            //
            // btnBrowseTalkTable
            //
            this.btnBrowseTalkTable.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right));
            this.btnBrowseTalkTable.Location = new System.Drawing.Point(570, 126);
            this.btnBrowseTalkTable.Name = "btnBrowseTalkTable";
            this.btnBrowseTalkTable.Size = new System.Drawing.Size(84, 24);
            this.btnBrowseTalkTable.TabIndex = 10;
            this.btnBrowseTalkTable.Text = "Browse...";
            this.btnBrowseTalkTable.UseVisualStyleBackColor = true;
            //
            // lblModulesDirectory
            //
            this.lblModulesDirectory.AutoSize = true;
            this.lblModulesDirectory.Location = new System.Drawing.Point(12, 161);
            this.lblModulesDirectory.Name = "lblModulesDirectory";
            this.lblModulesDirectory.TabIndex = 11;
            this.lblModulesDirectory.Text = "Modules Directory:";
            //
            // txtModulesDirectory
            //
            this.txtModulesDirectory.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.txtModulesDirectory.Location = new System.Drawing.Point(142, 158);
            this.txtModulesDirectory.Name = "txtModulesDirectory";
            this.txtModulesDirectory.Size = new System.Drawing.Size(422, 20);
            this.txtModulesDirectory.TabIndex = 12;
            //
            // btnBrowseModulesDirectory
            //
            this.btnBrowseModulesDirectory.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right));
            this.btnBrowseModulesDirectory.Location = new System.Drawing.Point(570, 156);
            this.btnBrowseModulesDirectory.Name = "btnBrowseModulesDirectory";
            this.btnBrowseModulesDirectory.Size = new System.Drawing.Size(84, 24);
            this.btnBrowseModulesDirectory.TabIndex = 13;
            this.btnBrowseModulesDirectory.Text = "Browse...";
            this.btnBrowseModulesDirectory.UseVisualStyleBackColor = true;
            //
            // lblOverrideDirectory
            //
            this.lblOverrideDirectory.AutoSize = true;
            this.lblOverrideDirectory.Location = new System.Drawing.Point(12, 191);
            this.lblOverrideDirectory.Name = "lblOverrideDirectory";
            this.lblOverrideDirectory.TabIndex = 14;
            this.lblOverrideDirectory.Text = "Override Directory:";
            //
            // txtOverrideDirectory
            //
            this.txtOverrideDirectory.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.txtOverrideDirectory.Location = new System.Drawing.Point(142, 188);
            this.txtOverrideDirectory.Name = "txtOverrideDirectory";
            this.txtOverrideDirectory.Size = new System.Drawing.Size(422, 20);
            this.txtOverrideDirectory.TabIndex = 15;
            //
            // btnBrowseOverrideDirectory
            //
            this.btnBrowseOverrideDirectory.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right));
            this.btnBrowseOverrideDirectory.Location = new System.Drawing.Point(570, 186);
            this.btnBrowseOverrideDirectory.Name = "btnBrowseOverrideDirectory";
            this.btnBrowseOverrideDirectory.Size = new System.Drawing.Size(84, 24);
            this.btnBrowseOverrideDirectory.TabIndex = 16;
            this.btnBrowseOverrideDirectory.Text = "Browse...";
            this.btnBrowseOverrideDirectory.UseVisualStyleBackColor = true;
            //
            // lblTextureDirectory
            //
            this.lblTextureDirectory.AutoSize = true;
            this.lblTextureDirectory.Location = new System.Drawing.Point(12, 221);
            this.lblTextureDirectory.Name = "lblTextureDirectory";
            this.lblTextureDirectory.TabIndex = 17;
            this.lblTextureDirectory.Text = "Texture Packs:";
            //
            // txtTextureDirectory
            //
            this.txtTextureDirectory.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.txtTextureDirectory.Location = new System.Drawing.Point(142, 218);
            this.txtTextureDirectory.Name = "txtTextureDirectory";
            this.txtTextureDirectory.Size = new System.Drawing.Size(422, 20);
            this.txtTextureDirectory.TabIndex = 18;
            //
            // btnBrowseTextureDirectory
            //
            this.btnBrowseTextureDirectory.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right));
            this.btnBrowseTextureDirectory.Location = new System.Drawing.Point(570, 216);
            this.btnBrowseTextureDirectory.Name = "btnBrowseTextureDirectory";
            this.btnBrowseTextureDirectory.Size = new System.Drawing.Size(84, 24);
            this.btnBrowseTextureDirectory.TabIndex = 19;
            this.btnBrowseTextureDirectory.Text = "Browse...";
            this.btnBrowseTextureDirectory.UseVisualStyleBackColor = true;
            //
            // lblLipsDirectory
            //
            this.lblLipsDirectory.AutoSize = true;
            this.lblLipsDirectory.Location = new System.Drawing.Point(12, 251);
            this.lblLipsDirectory.Name = "lblLipsDirectory";
            this.lblLipsDirectory.TabIndex = 20;
            this.lblLipsDirectory.Text = "Lip Sync Directory:";
            //
            // txtLipsDirectory
            //
            this.txtLipsDirectory.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.txtLipsDirectory.Location = new System.Drawing.Point(142, 248);
            this.txtLipsDirectory.Name = "txtLipsDirectory";
            this.txtLipsDirectory.Size = new System.Drawing.Size(422, 20);
            this.txtLipsDirectory.TabIndex = 21;
            //
            // btnBrowseLipsDirectory
            //
            this.btnBrowseLipsDirectory.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right));
            this.btnBrowseLipsDirectory.Location = new System.Drawing.Point(570, 246);
            this.btnBrowseLipsDirectory.Name = "btnBrowseLipsDirectory";
            this.btnBrowseLipsDirectory.Size = new System.Drawing.Size(84, 24);
            this.btnBrowseLipsDirectory.TabIndex = 22;
            this.btnBrowseLipsDirectory.Text = "Browse...";
            this.btnBrowseLipsDirectory.UseVisualStyleBackColor = true;
            //
            // lblMusicDirectory
            //
            this.lblMusicDirectory.AutoSize = true;
            this.lblMusicDirectory.Location = new System.Drawing.Point(12, 281);
            this.lblMusicDirectory.Name = "lblMusicDirectory";
            this.lblMusicDirectory.TabIndex = 23;
            this.lblMusicDirectory.Text = "Music Directory:";
            //
            // txtMusicDirectory
            //
            this.txtMusicDirectory.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.txtMusicDirectory.Location = new System.Drawing.Point(142, 278);
            this.txtMusicDirectory.Name = "txtMusicDirectory";
            this.txtMusicDirectory.Size = new System.Drawing.Size(422, 20);
            this.txtMusicDirectory.TabIndex = 24;
            //
            // btnBrowseMusicDirectory
            //
            this.btnBrowseMusicDirectory.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right));
            this.btnBrowseMusicDirectory.Location = new System.Drawing.Point(570, 276);
            this.btnBrowseMusicDirectory.Name = "btnBrowseMusicDirectory";
            this.btnBrowseMusicDirectory.Size = new System.Drawing.Size(84, 24);
            this.btnBrowseMusicDirectory.TabIndex = 25;
            this.btnBrowseMusicDirectory.Text = "Browse...";
            this.btnBrowseMusicDirectory.UseVisualStyleBackColor = true;
            //
            // lblVoiceDirectory
            //
            this.lblVoiceDirectory.AutoSize = true;
            this.lblVoiceDirectory.Location = new System.Drawing.Point(12, 311);
            this.lblVoiceDirectory.Name = "lblVoiceDirectory";
            this.lblVoiceDirectory.TabIndex = 26;
            this.lblVoiceDirectory.Text = "Voice Directory:";
            //
            // txtVoiceDirectory
            //
            this.txtVoiceDirectory.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.txtVoiceDirectory.Location = new System.Drawing.Point(142, 308);
            this.txtVoiceDirectory.Name = "txtVoiceDirectory";
            this.txtVoiceDirectory.Size = new System.Drawing.Size(422, 20);
            this.txtVoiceDirectory.TabIndex = 27;
            //
            // btnBrowseVoiceDirectory
            //
            this.btnBrowseVoiceDirectory.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right));
            this.btnBrowseVoiceDirectory.Location = new System.Drawing.Point(570, 306);
            this.btnBrowseVoiceDirectory.Name = "btnBrowseVoiceDirectory";
            this.btnBrowseVoiceDirectory.Size = new System.Drawing.Size(84, 24);
            this.btnBrowseVoiceDirectory.TabIndex = 28;
            this.btnBrowseVoiceDirectory.Text = "Browse...";
            this.btnBrowseVoiceDirectory.UseVisualStyleBackColor = true;
            //
            // lblSoundsDirectory
            //
            this.lblSoundsDirectory.AutoSize = true;
            this.lblSoundsDirectory.Location = new System.Drawing.Point(12, 341);
            this.lblSoundsDirectory.Name = "lblSoundsDirectory";
            this.lblSoundsDirectory.TabIndex = 29;
            this.lblSoundsDirectory.Text = "Sounds Directory:";
            //
            // txtSoundsDirectory
            //
            this.txtSoundsDirectory.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.txtSoundsDirectory.Location = new System.Drawing.Point(142, 338);
            this.txtSoundsDirectory.Name = "txtSoundsDirectory";
            this.txtSoundsDirectory.Size = new System.Drawing.Size(422, 20);
            this.txtSoundsDirectory.TabIndex = 30;
            //
            // btnBrowseSoundsDirectory
            //
            this.btnBrowseSoundsDirectory.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right));
            this.btnBrowseSoundsDirectory.Location = new System.Drawing.Point(570, 336);
            this.btnBrowseSoundsDirectory.Name = "btnBrowseSoundsDirectory";
            this.btnBrowseSoundsDirectory.Size = new System.Drawing.Size(84, 24);
            this.btnBrowseSoundsDirectory.TabIndex = 31;
            this.btnBrowseSoundsDirectory.Text = "Browse...";
            this.btnBrowseSoundsDirectory.UseVisualStyleBackColor = true;
            //
            // lblMoviesDirectory
            //
            this.lblMoviesDirectory.AutoSize = true;
            this.lblMoviesDirectory.Location = new System.Drawing.Point(12, 371);
            this.lblMoviesDirectory.Name = "lblMoviesDirectory";
            this.lblMoviesDirectory.TabIndex = 32;
            this.lblMoviesDirectory.Text = "Movies Directory:";
            //
            // txtMoviesDirectory
            //
            this.txtMoviesDirectory.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.txtMoviesDirectory.Location = new System.Drawing.Point(142, 368);
            this.txtMoviesDirectory.Name = "txtMoviesDirectory";
            this.txtMoviesDirectory.Size = new System.Drawing.Size(422, 20);
            this.txtMoviesDirectory.TabIndex = 33;
            //
            // btnBrowseMoviesDirectory
            //
            this.btnBrowseMoviesDirectory.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right));
            this.btnBrowseMoviesDirectory.Location = new System.Drawing.Point(570, 366);
            this.btnBrowseMoviesDirectory.Name = "btnBrowseMoviesDirectory";
            this.btnBrowseMoviesDirectory.Size = new System.Drawing.Size(84, 24);
            this.btnBrowseMoviesDirectory.TabIndex = 34;
            this.btnBrowseMoviesDirectory.Text = "Browse...";
            this.btnBrowseMoviesDirectory.UseVisualStyleBackColor = true;
            //
            // lblSaveGamesDirectory
            //
            this.lblSaveGamesDirectory.AutoSize = true;
            this.lblSaveGamesDirectory.Location = new System.Drawing.Point(12, 401);
            this.lblSaveGamesDirectory.Name = "lblSaveGamesDirectory";
            this.lblSaveGamesDirectory.TabIndex = 35;
            this.lblSaveGamesDirectory.Text = "Save Games:";
            //
            // txtSaveGamesDirectory
            //
            this.txtSaveGamesDirectory.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.txtSaveGamesDirectory.Location = new System.Drawing.Point(142, 398);
            this.txtSaveGamesDirectory.Name = "txtSaveGamesDirectory";
            this.txtSaveGamesDirectory.Size = new System.Drawing.Size(422, 20);
            this.txtSaveGamesDirectory.TabIndex = 36;
            //
            // btnBrowseSaveGamesDirectory
            //
            this.btnBrowseSaveGamesDirectory.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right));
            this.btnBrowseSaveGamesDirectory.Location = new System.Drawing.Point(570, 396);
            this.btnBrowseSaveGamesDirectory.Name = "btnBrowseSaveGamesDirectory";
            this.btnBrowseSaveGamesDirectory.Size = new System.Drawing.Size(84, 24);
            this.btnBrowseSaveGamesDirectory.TabIndex = 37;
            this.btnBrowseSaveGamesDirectory.Text = "Browse...";
            this.btnBrowseSaveGamesDirectory.UseVisualStyleBackColor = true;
            //
            // btnRestoreResourcePaths
            //
            this.btnRestoreResourcePaths.Location = new System.Drawing.Point(142, 436);
            this.btnRestoreResourcePaths.Name = "btnRestoreResourcePaths";
            this.btnRestoreResourcePaths.Size = new System.Drawing.Size(150, 26);
            this.btnRestoreResourcePaths.TabIndex = 38;
            this.btnRestoreResourcePaths.Text = "Restore Default Paths";
            this.btnRestoreResourcePaths.UseVisualStyleBackColor = true;
            //
            // btnValidateResourcePaths
            //
            this.btnValidateResourcePaths.Location = new System.Drawing.Point(298, 436);
            this.btnValidateResourcePaths.Name = "btnValidateResourcePaths";
            this.btnValidateResourcePaths.Size = new System.Drawing.Size(150, 26);
            this.btnValidateResourcePaths.TabIndex = 39;
            this.btnValidateResourcePaths.Text = "Validate Resource Paths";
            this.btnValidateResourcePaths.UseVisualStyleBackColor = true;
            //
            // tpgLaunchOptions
            //
            this.tpgLaunchOptions.AutoScroll = true;
            this.tpgLaunchOptions.Controls.Add(this.lblLaunchOptionsTitle);
            this.tpgLaunchOptions.Controls.Add(this.lblLaunchOptionsDescription);
            this.tpgLaunchOptions.Controls.Add(this.lblWorkingDirectory);
            this.tpgLaunchOptions.Controls.Add(this.txtWorkingDirectory);
            this.tpgLaunchOptions.Controls.Add(this.btnBrowseWorkingDirectory);
            this.tpgLaunchOptions.Controls.Add(this.lblLaunchArguments);
            this.tpgLaunchOptions.Controls.Add(this.txtLaunchArguments);
            this.tpgLaunchOptions.Controls.Add(this.grpLaunchBehaviour);
            this.tpgLaunchOptions.Controls.Add(this.grpGameConfiguration);
            this.tpgLaunchOptions.Controls.Add(this.btnTestLaunch);
            this.tpgLaunchOptions.Location = new System.Drawing.Point(4, 22);
            this.tpgLaunchOptions.Name = "tpgLaunchOptions";
            this.tpgLaunchOptions.Padding = new System.Windows.Forms.Padding(3);
            this.tpgLaunchOptions.Size = new System.Drawing.Size(688, 384);
            this.tpgLaunchOptions.TabIndex = 2;
            this.tpgLaunchOptions.Text = "Launch Options";
            this.tpgLaunchOptions.UseVisualStyleBackColor = true;
            //
            // lblLaunchOptionsTitle
            //
            this.lblLaunchOptionsTitle.AutoSize = true;
            this.lblLaunchOptionsTitle.Font = new System.Drawing.Font(
                "Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblLaunchOptionsTitle.ForeColor = System.Drawing.Color.FromArgb(35, 52, 75);
            this.lblLaunchOptionsTitle.Location = new System.Drawing.Point(12, 12);
            this.lblLaunchOptionsTitle.Name = "lblLaunchOptionsTitle";
            this.lblLaunchOptionsTitle.TabIndex = 0;
            this.lblLaunchOptionsTitle.Text = "Game Launch Configuration";
            //
            // lblLaunchOptionsDescription
            //
            this.lblLaunchOptionsDescription.AutoSize = true;
            this.lblLaunchOptionsDescription.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblLaunchOptionsDescription.Location = new System.Drawing.Point(14, 40);
            this.lblLaunchOptionsDescription.Name = "lblLaunchOptionsDescription";
            this.lblLaunchOptionsDescription.TabIndex = 1;
            this.lblLaunchOptionsDescription.Text = "Configure how Odyssey Desktop launches and monitors the selected game.";
            //
            // lblWorkingDirectory
            //
            this.lblWorkingDirectory.AutoSize = true;
            this.lblWorkingDirectory.Location = new System.Drawing.Point(12, 71);
            this.lblWorkingDirectory.Name = "lblWorkingDirectory";
            this.lblWorkingDirectory.TabIndex = 2;
            this.lblWorkingDirectory.Text = "Working Directory:";
            //
            // txtWorkingDirectory
            //
            this.txtWorkingDirectory.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.txtWorkingDirectory.Location = new System.Drawing.Point(142, 68);
            this.txtWorkingDirectory.Name = "txtWorkingDirectory";
            this.txtWorkingDirectory.Size = new System.Drawing.Size(442, 20);
            this.txtWorkingDirectory.TabIndex = 3;
            //
            // btnBrowseWorkingDirectory
            //
            this.btnBrowseWorkingDirectory.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right));
            this.btnBrowseWorkingDirectory.Location = new System.Drawing.Point(590, 66);
            this.btnBrowseWorkingDirectory.Name = "btnBrowseWorkingDirectory";
            this.btnBrowseWorkingDirectory.Size = new System.Drawing.Size(84, 24);
            this.btnBrowseWorkingDirectory.TabIndex = 4;
            this.btnBrowseWorkingDirectory.Text = "Browse...";
            this.btnBrowseWorkingDirectory.UseVisualStyleBackColor = true;
            //
            // lblLaunchArguments
            //
            this.lblLaunchArguments.AutoSize = true;
            this.lblLaunchArguments.Location = new System.Drawing.Point(12, 103);
            this.lblLaunchArguments.Name = "lblLaunchArguments";
            this.lblLaunchArguments.TabIndex = 5;
            this.lblLaunchArguments.Text = "Launch Arguments:";
            //
            // txtLaunchArguments
            //
            this.txtLaunchArguments.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.txtLaunchArguments.Location = new System.Drawing.Point(142, 100);
            this.txtLaunchArguments.Name = "txtLaunchArguments";
            this.txtLaunchArguments.Size = new System.Drawing.Size(532, 20);
            this.txtLaunchArguments.TabIndex = 6;
            //
            // grpLaunchBehaviour
            //
            this.grpLaunchBehaviour.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.grpLaunchBehaviour.Controls.Add(this.chkValidateBeforeLaunch);
            this.grpLaunchBehaviour.Controls.Add(this.chkMinimiseOnLaunch);
            this.grpLaunchBehaviour.Controls.Add(this.chkRestoreOnExit);
            this.grpLaunchBehaviour.Controls.Add(this.chkMonitorGameProcess);
            this.grpLaunchBehaviour.Location = new System.Drawing.Point(12, 134);
            this.grpLaunchBehaviour.Name = "grpLaunchBehaviour";
            this.grpLaunchBehaviour.Size = new System.Drawing.Size(662, 84);
            this.grpLaunchBehaviour.TabIndex = 7;
            this.grpLaunchBehaviour.TabStop = false;
            this.grpLaunchBehaviour.Text = "Launch Behaviour";
            //
            // chkValidateBeforeLaunch
            //
            this.chkValidateBeforeLaunch.AutoSize = true;
            this.chkValidateBeforeLaunch.Checked = true;
            this.chkValidateBeforeLaunch.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkValidateBeforeLaunch.Location = new System.Drawing.Point(12, 22);
            this.chkValidateBeforeLaunch.Name = "chkValidateBeforeLaunch";
            this.chkValidateBeforeLaunch.TabIndex = 0;
            this.chkValidateBeforeLaunch.Text = "Validate installation before launching";
            this.chkValidateBeforeLaunch.UseVisualStyleBackColor = true;
            //
            // chkMinimiseOnLaunch
            //
            this.chkMinimiseOnLaunch.AutoSize = true;
            this.chkMinimiseOnLaunch.Location = new System.Drawing.Point(12, 49);
            this.chkMinimiseOnLaunch.Name = "chkMinimiseOnLaunch";
            this.chkMinimiseOnLaunch.TabIndex = 1;
            this.chkMinimiseOnLaunch.Text = "Minimise Odyssey Desktop on launch";
            this.chkMinimiseOnLaunch.UseVisualStyleBackColor = true;
            //
            // chkRestoreOnExit
            //
            this.chkRestoreOnExit.AutoSize = true;
            this.chkRestoreOnExit.Checked = true;
            this.chkRestoreOnExit.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkRestoreOnExit.Location = new System.Drawing.Point(280, 22);
            this.chkRestoreOnExit.Name = "chkRestoreOnExit";
            this.chkRestoreOnExit.TabIndex = 2;
            this.chkRestoreOnExit.Text = "Restore Odyssey Desktop on game exit";
            this.chkRestoreOnExit.UseVisualStyleBackColor = true;
            //
            // chkMonitorGameProcess
            //
            this.chkMonitorGameProcess.AutoSize = true;
            this.chkMonitorGameProcess.Checked = true;
            this.chkMonitorGameProcess.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkMonitorGameProcess.Location = new System.Drawing.Point(280, 49);
            this.chkMonitorGameProcess.Name = "chkMonitorGameProcess";
            this.chkMonitorGameProcess.TabIndex = 3;
            this.chkMonitorGameProcess.Text = "Monitor game process";
            this.chkMonitorGameProcess.UseVisualStyleBackColor = true;
            //
            // grpGameConfiguration
            //
            this.grpGameConfiguration.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.grpGameConfiguration.Controls.Add(this.lblGameConfigurationFile);
            this.grpGameConfiguration.Controls.Add(this.txtGameConfigurationFile);
            this.grpGameConfiguration.Controls.Add(this.btnBrowseGameConfiguration);
            this.grpGameConfiguration.Controls.Add(this.chkBackupGameConfiguration);
            this.grpGameConfiguration.Controls.Add(this.btnOpenGameConfiguration);
            this.grpGameConfiguration.Location = new System.Drawing.Point(12, 230);
            this.grpGameConfiguration.Name = "grpGameConfiguration";
            this.grpGameConfiguration.Size = new System.Drawing.Size(662, 112);
            this.grpGameConfiguration.TabIndex = 8;
            this.grpGameConfiguration.TabStop = false;
            this.grpGameConfiguration.Text = "Game Configuration File";
            //
            // lblGameConfigurationFile
            //
            this.lblGameConfigurationFile.AutoSize = true;
            this.lblGameConfigurationFile.Location = new System.Drawing.Point(12, 26);
            this.lblGameConfigurationFile.Name = "lblGameConfigurationFile";
            this.lblGameConfigurationFile.TabIndex = 0;
            this.lblGameConfigurationFile.Text = "Configuration File:";
            //
            // txtGameConfigurationFile
            //
            this.txtGameConfigurationFile.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.txtGameConfigurationFile.Location = new System.Drawing.Point(130, 23);
            this.txtGameConfigurationFile.Name = "txtGameConfigurationFile";
            this.txtGameConfigurationFile.Size = new System.Drawing.Size(430, 20);
            this.txtGameConfigurationFile.TabIndex = 1;
            //
            // btnBrowseGameConfiguration
            //
            this.btnBrowseGameConfiguration.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right));
            this.btnBrowseGameConfiguration.Location = new System.Drawing.Point(566, 21);
            this.btnBrowseGameConfiguration.Name = "btnBrowseGameConfiguration";
            this.btnBrowseGameConfiguration.Size = new System.Drawing.Size(84, 24);
            this.btnBrowseGameConfiguration.TabIndex = 2;
            this.btnBrowseGameConfiguration.Text = "Browse...";
            this.btnBrowseGameConfiguration.UseVisualStyleBackColor = true;
            //
            // chkBackupGameConfiguration
            //
            this.chkBackupGameConfiguration.AutoSize = true;
            this.chkBackupGameConfiguration.Checked = true;
            this.chkBackupGameConfiguration.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkBackupGameConfiguration.Location = new System.Drawing.Point(12, 55);
            this.chkBackupGameConfiguration.Name = "chkBackupGameConfiguration";
            this.chkBackupGameConfiguration.TabIndex = 3;
            this.chkBackupGameConfiguration.Text = "Create backup before modifying game configuration";
            this.chkBackupGameConfiguration.UseVisualStyleBackColor = true;
            //
            // btnOpenGameConfiguration
            //
            this.btnOpenGameConfiguration.Location = new System.Drawing.Point(12, 79);
            this.btnOpenGameConfiguration.Name = "btnOpenGameConfiguration";
            this.btnOpenGameConfiguration.Size = new System.Drawing.Size(168, 24);
            this.btnOpenGameConfiguration.TabIndex = 4;
            this.btnOpenGameConfiguration.Text = "Open Configuration File";
            this.btnOpenGameConfiguration.UseVisualStyleBackColor = true;
            //
            // btnTestLaunch
            //
            this.btnTestLaunch.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right));
            this.btnTestLaunch.Location = new System.Drawing.Point(534, 350);
            this.btnTestLaunch.Name = "btnTestLaunch";
            this.btnTestLaunch.Size = new System.Drawing.Size(140, 26);
            this.btnTestLaunch.TabIndex = 9;
            this.btnTestLaunch.Text = "Test Game Launch";
            this.btnTestLaunch.UseVisualStyleBackColor = true;
            //
            // tpgValidation
            //
            this.tpgValidation.Controls.Add(this.lblValidationTitle);
            this.tpgValidation.Controls.Add(this.lblValidationDescription);
            this.tpgValidation.Controls.Add(this.spcValidation);
            this.tpgValidation.Controls.Add(this.btnValidateInstallation);
            this.tpgValidation.Controls.Add(this.btnClearValidation);
            this.tpgValidation.Controls.Add(this.btnExportValidation);
            this.tpgValidation.Controls.Add(this.lblValidationSummary);
            this.tpgValidation.Location = new System.Drawing.Point(4, 22);
            this.tpgValidation.Name = "tpgValidation";
            this.tpgValidation.Padding = new System.Windows.Forms.Padding(3);
            this.tpgValidation.Size = new System.Drawing.Size(688, 384);
            this.tpgValidation.TabIndex = 3;
            this.tpgValidation.Text = "Validation";
            this.tpgValidation.UseVisualStyleBackColor = true;
            //
            // lblValidationTitle
            //
            this.lblValidationTitle.AutoSize = true;
            this.lblValidationTitle.Font = new System.Drawing.Font(
                "Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblValidationTitle.ForeColor = System.Drawing.Color.FromArgb(35, 52, 75);
            this.lblValidationTitle.Location = new System.Drawing.Point(12, 12);
            this.lblValidationTitle.Name = "lblValidationTitle";
            this.lblValidationTitle.TabIndex = 0;
            this.lblValidationTitle.Text = "Installation Validation and Diagnostics";
            //
            // lblValidationDescription
            //
            this.lblValidationDescription.AutoSize = true;
            this.lblValidationDescription.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblValidationDescription.Location = new System.Drawing.Point(14, 40);
            this.lblValidationDescription.Name = "lblValidationDescription";
            this.lblValidationDescription.TabIndex = 1;
            this.lblValidationDescription.Text = "Inspect the selected installation for missing or invalid game resources.";
            //
            // spcValidation
            //
            this.spcValidation.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.spcValidation.FixedPanel = System.Windows.Forms.FixedPanel.None;
            this.spcValidation.IsSplitterFixed = false;
            this.spcValidation.Location = new System.Drawing.Point(12, 64);
            this.spcValidation.Name = "spcValidation";
            this.spcValidation.Orientation = System.Windows.Forms.Orientation.Horizontal;
            //
            // spcValidation.Panel1
            //
            this.spcValidation.Panel1.Controls.Add(this.lvwValidationResults);
            //
            // spcValidation.Panel2
            //
            this.spcValidation.Panel2.Controls.Add(this.pnlValidationDetails);
            this.spcValidation.Size = new System.Drawing.Size(662, 246);
            this.spcValidation.SplitterWidth = 6;
            this.spcValidation.SplitterDistance = 158;
            this.spcValidation.Panel1MinSize = 25;
            this.spcValidation.Panel2MinSize = 25;
            this.spcValidation.TabIndex = 2;
            //
            // lvwValidationResults
            //
            this.lvwValidationResults.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
                this.colValidationCheck,
                this.colValidationStatus,
                this.colValidationDescription});
            this.lvwValidationResults.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwValidationResults.FullRowSelect = true;
            this.lvwValidationResults.HideSelection = false;
            this.lvwValidationResults.Location = new System.Drawing.Point(0, 0);
            this.lvwValidationResults.MultiSelect = false;
            this.lvwValidationResults.Name = "lvwValidationResults";
            this.lvwValidationResults.ShowItemToolTips = true;
            this.lvwValidationResults.Size = new System.Drawing.Size(662, 158);
            this.lvwValidationResults.TabIndex = 0;
            this.lvwValidationResults.UseCompatibleStateImageBehavior = false;
            this.lvwValidationResults.View = System.Windows.Forms.View.Details;
            //
            // colValidationCheck
            //
            this.colValidationCheck.Text = "Validation Check";
            this.colValidationCheck.Width = 185;
            //
            // colValidationStatus
            //
            this.colValidationStatus.Text = "Status";
            this.colValidationStatus.Width = 85;
            //
            // colValidationDescription
            //
            this.colValidationDescription.Text = "Description";
            this.colValidationDescription.Width = 365;
            //
            // pnlValidationDetails
            //
            this.pnlValidationDetails.BackColor = System.Drawing.SystemColors.Window;
            this.pnlValidationDetails.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlValidationDetails.Controls.Add(this.rtbValidationDetails);
            this.pnlValidationDetails.Controls.Add(this.lblValidationDetails);
            this.pnlValidationDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlValidationDetails.Location = new System.Drawing.Point(0, 0);
            this.pnlValidationDetails.Name = "pnlValidationDetails";
            this.pnlValidationDetails.Size = new System.Drawing.Size(662, 82);
            this.pnlValidationDetails.TabIndex = 0;
            //
            // lblValidationDetails
            //
            this.lblValidationDetails.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblValidationDetails.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblValidationDetails.Font = new System.Drawing.Font(
                "Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblValidationDetails.Location = new System.Drawing.Point(0, 0);
            this.lblValidationDetails.Name = "lblValidationDetails";
            this.lblValidationDetails.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lblValidationDetails.Size = new System.Drawing.Size(660, 20);
            this.lblValidationDetails.TabIndex = 0;
            this.lblValidationDetails.Text = "Validation Details";
            this.lblValidationDetails.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // rtbValidationDetails
            //
            this.rtbValidationDetails.BackColor = System.Drawing.SystemColors.Window;
            this.rtbValidationDetails.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbValidationDetails.DetectUrls = false;
            this.rtbValidationDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbValidationDetails.Font = new System.Drawing.Font("Consolas", 9F);
            this.rtbValidationDetails.Location = new System.Drawing.Point(0, 20);
            this.rtbValidationDetails.Name = "rtbValidationDetails";
            this.rtbValidationDetails.ReadOnly = true;
            this.rtbValidationDetails.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Both;
            this.rtbValidationDetails.Size = new System.Drawing.Size(660, 60);
            this.rtbValidationDetails.TabIndex = 1;
            this.rtbValidationDetails.Text = "No validation checks have been performed.";
            this.rtbValidationDetails.WordWrap = false;
            //
            // btnValidateInstallation
            //
            this.btnValidateInstallation.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left));
            this.btnValidateInstallation.Location = new System.Drawing.Point(12, 320);
            this.btnValidateInstallation.Name = "btnValidateInstallation";
            this.btnValidateInstallation.Size = new System.Drawing.Size(140, 26);
            this.btnValidateInstallation.TabIndex = 3;
            this.btnValidateInstallation.Text = "Validate Installation";
            this.btnValidateInstallation.UseVisualStyleBackColor = true;
            //
            // btnClearValidation
            //
            this.btnClearValidation.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left));
            this.btnClearValidation.Location = new System.Drawing.Point(158, 320);
            this.btnClearValidation.Name = "btnClearValidation";
            this.btnClearValidation.Size = new System.Drawing.Size(110, 26);
            this.btnClearValidation.TabIndex = 4;
            this.btnClearValidation.Text = "Clear Results";
            this.btnClearValidation.UseVisualStyleBackColor = true;
            //
            // btnExportValidation
            //
            this.btnExportValidation.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left));
            this.btnExportValidation.Location = new System.Drawing.Point(274, 320);
            this.btnExportValidation.Name = "btnExportValidation";
            this.btnExportValidation.Size = new System.Drawing.Size(130, 26);
            this.btnExportValidation.TabIndex = 5;
            this.btnExportValidation.Text = "Export Report...";
            this.btnExportValidation.UseVisualStyleBackColor = true;
            //
            // lblValidationSummary
            //
            this.lblValidationSummary.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left));
            this.lblValidationSummary.AutoSize = true;
            this.lblValidationSummary.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblValidationSummary.Location = new System.Drawing.Point(12, 358);
            this.lblValidationSummary.Name = "lblValidationSummary";
            this.lblValidationSummary.TabIndex = 6;
            this.lblValidationSummary.Text = "Checks: 0 | Passed: 0 | Warnings: 0 | Errors: 0";
            //
            // lblSeparator
            //
            this.lblSeparator.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.lblSeparator.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblSeparator.Location = new System.Drawing.Point(12, 526);
            this.lblSeparator.Name = "lblSeparator";
            this.lblSeparator.Size = new System.Drawing.Size(976, 2);
            this.lblSeparator.TabIndex = 2;
            //
            // lblInstallationCount
            //
            this.lblInstallationCount.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left));
            this.lblInstallationCount.AutoSize = true;
            this.lblInstallationCount.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblInstallationCount.Location = new System.Drawing.Point(12, 540);
            this.lblInstallationCount.Name = "lblInstallationCount";
            this.lblInstallationCount.TabIndex = 3;
            this.lblInstallationCount.Text = "Registered installations: 0";
            //
            // lblOperationStatus
            //
            this.lblOperationStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.lblOperationStatus.AutoEllipsis = true;
            this.lblOperationStatus.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblOperationStatus.Location = new System.Drawing.Point(12, 558);
            this.lblOperationStatus.Name = "lblOperationStatus";
            this.lblOperationStatus.Size = new System.Drawing.Size(420, 15);
            this.lblOperationStatus.TabIndex = 4;
            this.lblOperationStatus.Text = "Ready";
            //
            // prgOperation
            //
            this.prgOperation.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left));
            this.prgOperation.Location = new System.Drawing.Point(12, 577);
            this.prgOperation.Name = "prgOperation";
            this.prgOperation.Size = new System.Drawing.Size(300, 13);
            this.prgOperation.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.prgOperation.TabIndex = 5;
            //
            // btnValidateAll
            //
            this.btnValidateAll.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Right));
            this.btnValidateAll.Location = new System.Drawing.Point(556, 563);
            this.btnValidateAll.Name = "btnValidateAll";
            this.btnValidateAll.Size = new System.Drawing.Size(102, 26);
            this.btnValidateAll.TabIndex = 6;
            this.btnValidateAll.Text = "Validate All";
            this.btnValidateAll.UseVisualStyleBackColor = true;
            //
            // btnApply
            //
            this.btnApply.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Right));
            this.btnApply.Location = new System.Drawing.Point(666, 563);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(102, 26);
            this.btnApply.TabIndex = 7;
            this.btnApply.Text = "Apply";
            this.btnApply.UseVisualStyleBackColor = true;
            //
            // btnOK
            //
            this.btnOK.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Right));
            this.btnOK.Location = new System.Drawing.Point(776, 563);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(102, 26);
            this.btnOK.TabIndex = 8;
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = true;
            //
            // btnCancel
            //
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Right));
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(886, 563);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(102, 26);
            this.btnCancel.TabIndex = 9;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            //
            // fbdGameDirectory
            //
            this.fbdGameDirectory.Description = "Select a game installation or resource directory.";
            this.fbdGameDirectory.ShowNewFolderButton = false;
            //
            // ofdGameExecutable
            //
            this.ofdGameExecutable.CheckFileExists = true;
            this.ofdGameExecutable.CheckPathExists = true;
            this.ofdGameExecutable.DefaultExt = "exe";
            this.ofdGameExecutable.Filter = "Executable Files (*.exe)|*.exe|All Files (*.*)|*.*";
            this.ofdGameExecutable.Multiselect = false;
            this.ofdGameExecutable.RestoreDirectory = true;
            this.ofdGameExecutable.Title = "Select Game Executable";
            this.ofdGameExecutable.ValidateNames = true;
            //
            // ofdResourceFile
            //
            this.ofdResourceFile.CheckFileExists = true;
            this.ofdResourceFile.CheckPathExists = true;
            this.ofdResourceFile.Filter = "Odyssey Resource Files (*.key;*.tlk;*.ini)|*.key;*.tlk;*.ini|All Files (*.*)|*.*";
            this.ofdResourceFile.Multiselect = false;
            this.ofdResourceFile.RestoreDirectory = true;
            this.ofdResourceFile.Title = "Select Game Resource File";
            this.ofdResourceFile.ValidateNames = true;
            //
            // sfdValidationReport
            //
            this.sfdValidationReport.AddExtension = true;
            this.sfdValidationReport.CheckPathExists = true;
            this.sfdValidationReport.DefaultExt = "txt";
            this.sfdValidationReport.FileName = "OdysseyInstallationValidation";
            this.sfdValidationReport.Filter = "Text Files (*.txt)|*.txt|CSV Files (*.csv)|*.csv|XML Files (*.xml)|*.xml";
            this.sfdValidationReport.OverwritePrompt = true;
            this.sfdValidationReport.RestoreDirectory = true;
            this.sfdValidationReport.Title = "Export Installation Validation Report";
            this.sfdValidationReport.ValidateNames = true;
            //
            // erpInstallation
            //
            this.erpInstallation.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.erpInstallation.ContainerControl = this;
            //
            // ttpInstallation
            //
            this.ttpInstallation.AutoPopDelay = 5000;
            this.ttpInstallation.InitialDelay = 500;
            this.ttpInstallation.ReshowDelay = 100;
            this.ttpInstallation.ShowAlways = true;
            this.ttpInstallation.SetToolTip(
                this.lvwInstallations,
                "Select a registered game installation to configure.");
            this.ttpInstallation.SetToolTip(
                this.btnAddInstallation,
                "Register a new game installation.");
            this.ttpInstallation.SetToolTip(
                this.btnRemoveInstallation,
                "Remove the installation registration without deleting game files.");
            this.ttpInstallation.SetToolTip(
                this.btnSetDefault,
                "Set the selected installation as the default for its game.");
            this.ttpInstallation.SetToolTip(
                this.btnAutoDetect,
                "Search supported installation locations for KOTOR and KOTOR II.");
            this.ttpInstallation.SetToolTip(
                this.txtDisplayName,
                "Specify a unique descriptive name for this installation.");
            this.ttpInstallation.SetToolTip(
                this.cboTargetGame,
                "Select the game associated with this installation.");
            this.ttpInstallation.SetToolTip(
                this.txtInstallationPath,
                "Specify the root directory of the game installation.");
            this.ttpInstallation.SetToolTip(
                this.txtGameExecutable,
                "Specify the executable used to launch the selected game.");
            this.ttpInstallation.SetToolTip(
                this.chkProtectGameResources,
                "Request read-only protection for original game resources.");
            this.ttpInstallation.SetToolTip(
                this.chkValidateOnStartup,
                "Validate this installation when Odyssey Desktop starts.");
            this.ttpInstallation.SetToolTip(
                this.txtKeyFile,
                "Specify the primary KEY resource index.");
            this.ttpInstallation.SetToolTip(
                this.txtTalkTable,
                "Specify the primary game talk table.");
            this.ttpInstallation.SetToolTip(
                this.btnRestoreResourcePaths,
                "Restore resource paths using the selected game's standard directory layout.");
            this.ttpInstallation.SetToolTip(
                this.txtLaunchArguments,
                "Specify optional command-line arguments supported by the game executable.");
            this.ttpInstallation.SetToolTip(
                this.btnTestLaunch,
                "Launch the selected game using its current configuration.");
            this.ttpInstallation.SetToolTip(
                this.btnValidateAll,
                "Perform validation checks against all registered installations.");
            this.ttpInstallation.SetToolTip(
                this.btnApply,
                "Save configuration changes without closing the dialogue.");
            //
            // cmsInstallations
            //
            this.cmsInstallations.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.mnuInstallationAdd,
                this.mnuInstallationRemove,
                this.mnuInstallationSeparator1,
                this.mnuInstallationSetDefault,
                this.mnuInstallationValidate,
                this.mnuInstallationLaunch,
                this.mnuInstallationSeparator2,
                this.mnuInstallationOpenDirectory,
                this.mnuInstallationCopyPath,
                this.mnuInstallationRefresh});
            this.cmsInstallations.Name = "cmsInstallations";
            this.cmsInstallations.Size = new System.Drawing.Size(221, 192);
            //
            // mnuInstallationAdd
            //
            this.mnuInstallationAdd.Name = "mnuInstallationAdd";
            this.mnuInstallationAdd.Size = new System.Drawing.Size(220, 22);
            this.mnuInstallationAdd.Text = "Add Installation...";
            //
            // mnuInstallationRemove
            //
            this.mnuInstallationRemove.Name = "mnuInstallationRemove";
            this.mnuInstallationRemove.Size = new System.Drawing.Size(220, 22);
            this.mnuInstallationRemove.Text = "Remove Installation";
            //
            // mnuInstallationSeparator1
            //
            this.mnuInstallationSeparator1.Name = "mnuInstallationSeparator1";
            this.mnuInstallationSeparator1.Size = new System.Drawing.Size(217, 6);
            //
            // mnuInstallationSetDefault
            //
            this.mnuInstallationSetDefault.Name = "mnuInstallationSetDefault";
            this.mnuInstallationSetDefault.Size = new System.Drawing.Size(220, 22);
            this.mnuInstallationSetDefault.Text = "Set as Default Installation";
            //
            // mnuInstallationValidate
            //
            this.mnuInstallationValidate.Name = "mnuInstallationValidate";
            this.mnuInstallationValidate.Size = new System.Drawing.Size(220, 22);
            this.mnuInstallationValidate.Text = "Validate Installation";
            //
            // mnuInstallationLaunch
            //
            this.mnuInstallationLaunch.Name = "mnuInstallationLaunch";
            this.mnuInstallationLaunch.Size = new System.Drawing.Size(220, 22);
            this.mnuInstallationLaunch.Text = "Launch Game";
            //
            // mnuInstallationSeparator2
            //
            this.mnuInstallationSeparator2.Name = "mnuInstallationSeparator2";
            this.mnuInstallationSeparator2.Size = new System.Drawing.Size(217, 6);
            //
            // mnuInstallationOpenDirectory
            //
            this.mnuInstallationOpenDirectory.Name = "mnuInstallationOpenDirectory";
            this.mnuInstallationOpenDirectory.Size = new System.Drawing.Size(220, 22);
            this.mnuInstallationOpenDirectory.Text = "Open Installation Directory";
            //
            // mnuInstallationCopyPath
            //
            this.mnuInstallationCopyPath.Name = "mnuInstallationCopyPath";
            this.mnuInstallationCopyPath.Size = new System.Drawing.Size(220, 22);
            this.mnuInstallationCopyPath.Text = "Copy Installation Path";
            //
            // mnuInstallationRefresh
            //
            this.mnuInstallationRefresh.Name = "mnuInstallationRefresh";
            this.mnuInstallationRefresh.Size = new System.Drawing.Size(220, 22);
            this.mnuInstallationRefresh.Text = "Refresh Installations";
            //
            // OdysseyConfigureGameInstallationForm
            //
            this.AcceptButton = this.btnOK;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.btnApply);
            this.Controls.Add(this.btnValidateAll);
            this.Controls.Add(this.prgOperation);
            this.Controls.Add(this.lblOperationStatus);
            this.Controls.Add(this.lblInstallationCount);
            this.Controls.Add(this.lblSeparator);
            this.Controls.Add(this.spcInstallations);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(940, 580);
            this.Name = "OdysseyConfigureGameInstallationForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Odyssey Desktop - Configure Game Installations";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.spcInstallations.Panel1.ResumeLayout(false);
            this.spcInstallations.Panel1.PerformLayout();
            this.spcInstallations.Panel2.ResumeLayout(false);
            this.spcInstallations.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcInstallations)).EndInit();
            this.spcInstallations.ResumeLayout(false);
            this.tabInstallationConfiguration.ResumeLayout(false);
            this.tpgGeneral.ResumeLayout(false);
            this.tpgGeneral.PerformLayout();
            this.tpgResourcePaths.ResumeLayout(false);
            this.tpgResourcePaths.PerformLayout();
            this.tpgLaunchOptions.ResumeLayout(false);
            this.tpgLaunchOptions.PerformLayout();
            this.grpLaunchBehaviour.ResumeLayout(false);
            this.grpLaunchBehaviour.PerformLayout();
            this.grpGameConfiguration.ResumeLayout(false);
            this.grpGameConfiguration.PerformLayout();
            this.tpgValidation.ResumeLayout(false);
            this.tpgValidation.PerformLayout();
            this.spcValidation.Panel1.ResumeLayout(false);
            this.spcValidation.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcValidation)).EndInit();
            this.spcValidation.ResumeLayout(false);
            this.pnlValidationDetails.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.erpInstallation)).EndInit();
            this.cmsInstallations.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblFormTitle;
        private System.Windows.Forms.Label lblFormDescription;
        private System.Windows.Forms.SplitContainer spcInstallations;
        private System.Windows.Forms.Label lblRegisteredInstallations;
        private System.Windows.Forms.ListView lvwInstallations;
        private System.Windows.Forms.ColumnHeader colInstallationName;
        private System.Windows.Forms.ColumnHeader colInstallationStatus;
        private System.Windows.Forms.Button btnAddInstallation;
        private System.Windows.Forms.Button btnRemoveInstallation;
        private System.Windows.Forms.Button btnSetDefault;
        private System.Windows.Forms.Button btnAutoDetect;
        private System.Windows.Forms.Label lblInstallationConfiguration;
        private System.Windows.Forms.TabControl tabInstallationConfiguration;
        private System.Windows.Forms.TabPage tpgGeneral;
        private System.Windows.Forms.TabPage tpgResourcePaths;
        private System.Windows.Forms.TabPage tpgLaunchOptions;
        private System.Windows.Forms.TabPage tpgValidation;
        private System.Windows.Forms.Label lblGeneralTitle;
        private System.Windows.Forms.Label lblDisplayName;
        private System.Windows.Forms.TextBox txtDisplayName;
        private System.Windows.Forms.Label lblTargetGame;
        private System.Windows.Forms.ComboBox cboTargetGame;
        private System.Windows.Forms.Label lblDistribution;
        private System.Windows.Forms.ComboBox cboDistribution;
        private System.Windows.Forms.Label lblInstallationPath;
        private System.Windows.Forms.TextBox txtInstallationPath;
        private System.Windows.Forms.Button btnBrowseInstallation;
        private System.Windows.Forms.Label lblGameExecutable;
        private System.Windows.Forms.TextBox txtGameExecutable;
        private System.Windows.Forms.Button btnBrowseExecutable;
        private System.Windows.Forms.Label lblGameVersion;
        private System.Windows.Forms.TextBox txtGameVersion;
        private System.Windows.Forms.Label lblInstallationStatus;
        private System.Windows.Forms.TextBox txtInstallationStatus;
        private System.Windows.Forms.CheckBox chkProtectGameResources;
        private System.Windows.Forms.CheckBox chkValidateOnStartup;
        private System.Windows.Forms.Label lblResourcePathsTitle;
        private System.Windows.Forms.Label lblResourcePathsDescription;
        private System.Windows.Forms.Label lblKeyFile;
        private System.Windows.Forms.TextBox txtKeyFile;
        private System.Windows.Forms.Button btnBrowseKeyFile;
        private System.Windows.Forms.Label lblDataDirectory;
        private System.Windows.Forms.TextBox txtDataDirectory;
        private System.Windows.Forms.Button btnBrowseDataDirectory;
        private System.Windows.Forms.Label lblTalkTable;
        private System.Windows.Forms.TextBox txtTalkTable;
        private System.Windows.Forms.Button btnBrowseTalkTable;
        private System.Windows.Forms.Label lblModulesDirectory;
        private System.Windows.Forms.TextBox txtModulesDirectory;
        private System.Windows.Forms.Button btnBrowseModulesDirectory;
        private System.Windows.Forms.Label lblOverrideDirectory;
        private System.Windows.Forms.TextBox txtOverrideDirectory;
        private System.Windows.Forms.Button btnBrowseOverrideDirectory;
        private System.Windows.Forms.Label lblTextureDirectory;
        private System.Windows.Forms.TextBox txtTextureDirectory;
        private System.Windows.Forms.Button btnBrowseTextureDirectory;
        private System.Windows.Forms.Label lblLipsDirectory;
        private System.Windows.Forms.TextBox txtLipsDirectory;
        private System.Windows.Forms.Button btnBrowseLipsDirectory;
        private System.Windows.Forms.Label lblMusicDirectory;
        private System.Windows.Forms.TextBox txtMusicDirectory;
        private System.Windows.Forms.Button btnBrowseMusicDirectory;
        private System.Windows.Forms.Label lblVoiceDirectory;
        private System.Windows.Forms.TextBox txtVoiceDirectory;
        private System.Windows.Forms.Button btnBrowseVoiceDirectory;
        private System.Windows.Forms.Label lblSoundsDirectory;
        private System.Windows.Forms.TextBox txtSoundsDirectory;
        private System.Windows.Forms.Button btnBrowseSoundsDirectory;
        private System.Windows.Forms.Label lblMoviesDirectory;
        private System.Windows.Forms.TextBox txtMoviesDirectory;
        private System.Windows.Forms.Button btnBrowseMoviesDirectory;
        private System.Windows.Forms.Label lblSaveGamesDirectory;
        private System.Windows.Forms.TextBox txtSaveGamesDirectory;
        private System.Windows.Forms.Button btnBrowseSaveGamesDirectory;
        private System.Windows.Forms.Button btnRestoreResourcePaths;
        private System.Windows.Forms.Button btnValidateResourcePaths;
        private System.Windows.Forms.Label lblLaunchOptionsTitle;
        private System.Windows.Forms.Label lblLaunchOptionsDescription;
        private System.Windows.Forms.Label lblWorkingDirectory;
        private System.Windows.Forms.TextBox txtWorkingDirectory;
        private System.Windows.Forms.Button btnBrowseWorkingDirectory;
        private System.Windows.Forms.Label lblLaunchArguments;
        private System.Windows.Forms.TextBox txtLaunchArguments;
        private System.Windows.Forms.GroupBox grpLaunchBehaviour;
        private System.Windows.Forms.CheckBox chkValidateBeforeLaunch;
        private System.Windows.Forms.CheckBox chkMinimiseOnLaunch;
        private System.Windows.Forms.CheckBox chkRestoreOnExit;
        private System.Windows.Forms.CheckBox chkMonitorGameProcess;
        private System.Windows.Forms.GroupBox grpGameConfiguration;
        private System.Windows.Forms.Label lblGameConfigurationFile;
        private System.Windows.Forms.TextBox txtGameConfigurationFile;
        private System.Windows.Forms.Button btnBrowseGameConfiguration;
        private System.Windows.Forms.CheckBox chkBackupGameConfiguration;
        private System.Windows.Forms.Button btnOpenGameConfiguration;
        private System.Windows.Forms.Button btnTestLaunch;
        private System.Windows.Forms.Label lblValidationTitle;
        private System.Windows.Forms.Label lblValidationDescription;
        private System.Windows.Forms.SplitContainer spcValidation;
        private System.Windows.Forms.ListView lvwValidationResults;
        private System.Windows.Forms.ColumnHeader colValidationCheck;
        private System.Windows.Forms.ColumnHeader colValidationStatus;
        private System.Windows.Forms.ColumnHeader colValidationDescription;
        private System.Windows.Forms.Panel pnlValidationDetails;
        private System.Windows.Forms.Label lblValidationDetails;
        private System.Windows.Forms.RichTextBox rtbValidationDetails;
        private System.Windows.Forms.Button btnValidateInstallation;
        private System.Windows.Forms.Button btnClearValidation;
        private System.Windows.Forms.Button btnExportValidation;
        private System.Windows.Forms.Label lblValidationSummary;
        private System.Windows.Forms.Label lblSeparator;
        private System.Windows.Forms.Label lblInstallationCount;
        private System.Windows.Forms.Label lblOperationStatus;
        private System.Windows.Forms.ProgressBar prgOperation;
        private System.Windows.Forms.Button btnValidateAll;
        private System.Windows.Forms.Button btnApply;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.FolderBrowserDialog fbdGameDirectory;
        private System.Windows.Forms.OpenFileDialog ofdGameExecutable;
        private System.Windows.Forms.OpenFileDialog ofdResourceFile;
        private System.Windows.Forms.SaveFileDialog sfdValidationReport;
        private System.Windows.Forms.ErrorProvider erpInstallation;
        private System.Windows.Forms.ToolTip ttpInstallation;
        private System.Windows.Forms.ContextMenuStrip cmsInstallations;
        private System.Windows.Forms.ToolStripMenuItem mnuInstallationAdd;
        private System.Windows.Forms.ToolStripMenuItem mnuInstallationRemove;
        private System.Windows.Forms.ToolStripSeparator mnuInstallationSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuInstallationSetDefault;
        private System.Windows.Forms.ToolStripMenuItem mnuInstallationValidate;
        private System.Windows.Forms.ToolStripMenuItem mnuInstallationLaunch;
        private System.Windows.Forms.ToolStripSeparator mnuInstallationSeparator2;
        private System.Windows.Forms.ToolStripMenuItem mnuInstallationOpenDirectory;
        private System.Windows.Forms.ToolStripMenuItem mnuInstallationCopyPath;
        private System.Windows.Forms.ToolStripMenuItem mnuInstallationRefresh;
    }
}
