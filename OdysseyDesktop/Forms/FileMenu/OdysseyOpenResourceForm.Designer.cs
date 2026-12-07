
namespace OdysseyDesktop.Forms.FileMenu
{
    partial class OdysseyOpenResourceForm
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
            System.Windows.Forms.TreeNode treeNode1 = new System.Windows.Forms.TreeNode("Active Project");
            System.Windows.Forms.TreeNode treeNode2 = new System.Windows.Forms.TreeNode("Override");
            System.Windows.Forms.TreeNode treeNode3 = new System.Windows.Forms.TreeNode("BIF Archives");
            System.Windows.Forms.TreeNode treeNode4 = new System.Windows.Forms.TreeNode("ERF Archives");
            System.Windows.Forms.TreeNode treeNode5 = new System.Windows.Forms.TreeNode("RIM Archives");
            System.Windows.Forms.TreeNode treeNode6 = new System.Windows.Forms.TreeNode("Modules");
            System.Windows.Forms.TreeNode treeNode7 = new System.Windows.Forms.TreeNode("Texture Packs");
            System.Windows.Forms.TreeNode treeNode8 = new System.Windows.Forms.TreeNode("Streamed Audio");
            System.Windows.Forms.TreeNode treeNode9 = new System.Windows.Forms.TreeNode("Talk Tables");
            System.Windows.Forms.TreeNode treeNode10 = new System.Windows.Forms.TreeNode("Save Games");
            System.Windows.Forms.TreeNode treeNode11 = new System.Windows.Forms.TreeNode("Game Installation", new System.Windows.Forms.TreeNode[] {
            treeNode2,
            treeNode3,
            treeNode4,
            treeNode5,
            treeNode6,
            treeNode7,
            treeNode8,
            treeNode9,
            treeNode10});
            System.Windows.Forms.TreeNode treeNode12 = new System.Windows.Forms.TreeNode("External Resources");
            System.Windows.Forms.TreeNode treeNode13 = new System.Windows.Forms.TreeNode("Odyssey Resources", new System.Windows.Forms.TreeNode[] {
            treeNode1,
            treeNode11,
            treeNode12});
            this.components = new System.ComponentModel.Container();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.lblFormDescription = new System.Windows.Forms.Label();
            this.lblTargetGame = new System.Windows.Forms.Label();
            this.cboTargetGame = new System.Windows.Forms.ComboBox();
            this.lblResourceType = new System.Windows.Forms.Label();
            this.cboResourceType = new System.Windows.Forms.ComboBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.spcSources = new System.Windows.Forms.SplitContainer();
            this.lblResourceSources = new System.Windows.Forms.Label();
            this.tvwResourceSources = new System.Windows.Forms.TreeView();
            this.spcResources = new System.Windows.Forms.SplitContainer();
            this.lblAvailableResources = new System.Windows.Forms.Label();
            this.lblSearchResources = new System.Windows.Forms.Label();
            this.txtSearchResources = new System.Windows.Forms.TextBox();
            this.lvwResources = new System.Windows.Forms.ListView();
            this.colResourceName = new System.Windows.Forms.ColumnHeader();
            this.colResourceType = new System.Windows.Forms.ColumnHeader();
            this.colResourceSize = new System.Windows.Forms.ColumnHeader();
            this.colResourceSource = new System.Windows.Forms.ColumnHeader();
            this.pnlResourceStatus = new System.Windows.Forms.Panel();
            this.lblResourceCount = new System.Windows.Forms.Label();
            this.lblSelectedCount = new System.Windows.Forms.Label();
            this.lblResourceInformation = new System.Windows.Forms.Label();
            this.pnlResourceInformation = new System.Windows.Forms.Panel();
            this.lblSelectedResource = new System.Windows.Forms.Label();
            this.lblInformationSeparator = new System.Windows.Forms.Label();
            this.lblResourceReference = new System.Windows.Forms.Label();
            this.lblResourceReferenceValue = new System.Windows.Forms.Label();
            this.lblInformationType = new System.Windows.Forms.Label();
            this.lblInformationTypeValue = new System.Windows.Forms.Label();
            this.lblFileExtension = new System.Windows.Forms.Label();
            this.lblFileExtensionValue = new System.Windows.Forms.Label();
            this.lblResourceSize = new System.Windows.Forms.Label();
            this.lblResourceSizeValue = new System.Windows.Forms.Label();
            this.lblSourceArchive = new System.Windows.Forms.Label();
            this.txtSourceArchive = new System.Windows.Forms.TextBox();
            this.lblResourceGame = new System.Windows.Forms.Label();
            this.lblResourceGameValue = new System.Windows.Forms.Label();
            this.btnPreviewResource = new System.Windows.Forms.Button();
            this.lblSeparator = new System.Windows.Forms.Label();
            this.lblResourceFile = new System.Windows.Forms.Label();
            this.txtResourceFile = new System.Windows.Forms.TextBox();
            this.btnBrowseResource = new System.Windows.Forms.Button();
            this.chkOpenReadOnly = new System.Windows.Forms.CheckBox();
            this.chkCopyToProject = new System.Windows.Forms.CheckBox();
            this.btnOpenResource = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.ofdResourceFile = new System.Windows.Forms.OpenFileDialog();
            this.sfdExtractResource = new System.Windows.Forms.SaveFileDialog();
            this.fbdResourceDirectory = new System.Windows.Forms.FolderBrowserDialog();
            this.erpResourceValidation = new System.Windows.Forms.ErrorProvider(this.components);
            this.ttpResource = new System.Windows.Forms.ToolTip(this.components);
            this.cmsResources = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuResourceOpen = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuResourceOpenReadOnly = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuResourcePreview = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuResourceSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuResourceExtract = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuResourceCopyToProject = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuResourceSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuResourceCopyReference = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuResourceCopySource = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuResourceProperties = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcSources)).BeginInit();
            this.spcSources.Panel1.SuspendLayout();
            this.spcSources.Panel2.SuspendLayout();
            this.spcSources.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcResources)).BeginInit();
            this.spcResources.Panel1.SuspendLayout();
            this.spcResources.Panel2.SuspendLayout();
            this.spcResources.SuspendLayout();
            this.pnlResourceStatus.SuspendLayout();
            this.pnlResourceInformation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.erpResourceValidation)).BeginInit();
            this.cmsResources.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlHeader
            //
            this.pnlHeader.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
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
            this.lblFormTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblFormTitle.ForeColor = System.Drawing.Color.FromArgb(35, 52, 75);
            this.lblFormTitle.Location = new System.Drawing.Point(12, 8);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.Size = new System.Drawing.Size(265, 30);
            this.lblFormTitle.TabIndex = 0;
            this.lblFormTitle.Text = "Open a Game Resource";
            //
            // lblFormDescription
            //
            this.lblFormDescription.AutoSize = true;
            this.lblFormDescription.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblFormDescription.Location = new System.Drawing.Point(15, 45);
            this.lblFormDescription.Name = "lblFormDescription";
            this.lblFormDescription.Size = new System.Drawing.Size(359, 13);
            this.lblFormDescription.TabIndex = 1;
            this.lblFormDescription.Text = "Browse game archives, project resources or individual resource files.";
            //
            // lblTargetGame
            //
            this.lblTargetGame.AutoSize = true;
            this.lblTargetGame.Location = new System.Drawing.Point(12, 88);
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
            "Select a target game...",
            "Star Wars: Knights of the Old Republic",
            "Star Wars: Knights of the Old Republic II - The Sith Lords"});
            this.cboTargetGame.Location = new System.Drawing.Point(100, 85);
            this.cboTargetGame.Name = "cboTargetGame";
            this.cboTargetGame.Size = new System.Drawing.Size(365, 21);
            this.cboTargetGame.TabIndex = 2;
            this.ttpResource.SetToolTip(this.cboTargetGame, "Select the game installation from which resources will be loaded.");
            //
            // lblResourceType
            //
            this.lblResourceType.AutoSize = true;
            this.lblResourceType.Location = new System.Drawing.Point(480, 88);
            this.lblResourceType.Name = "lblResourceType";
            this.lblResourceType.Size = new System.Drawing.Size(83, 13);
            this.lblResourceType.TabIndex = 3;
            this.lblResourceType.Text = "Resource Type:";
            //
            // cboResourceType
            //
            this.cboResourceType.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.cboResourceType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboResourceType.FormattingEnabled = true;
            this.cboResourceType.Items.AddRange(new object[] {
            "All Supported Resources",
            "All Resources",
            "2DA Tables (*.2da)",
            "Generic File Format (*.gff)",
            "Dialogues (*.dlg)",
            "Talk Tables (*.tlk)",
            "Journal Resources (*.jrl)",
            "Area Definitions (*.are)",
            "Area Instances (*.git)",
            "Module Information (*.ifo)",
            "Module Archives (*.mod)",
            "Creature Templates (*.utc)",
            "Item Templates (*.uti)",
            "Placeable Templates (*.utp)",
            "Door Templates (*.utd)",
            "Merchant Templates (*.utm)",
            "Trigger Templates (*.utt)",
            "Waypoint Templates (*.utw)",
            "Encounter Templates (*.ute)",
            "Sound Templates (*.uts)",
            "Models (*.mdl, *.mdx)",
            "Textures (*.tpc, *.tga, *.dds)",
            "Texture Information (*.txi)",
            "Walkmeshes (*.wok, *.pwk, *.dwk)",
            "Area Layouts (*.lyt)",
            "Visibility Resources (*.vis)",
            "Script Source (*.nss)",
            "Compiled Scripts (*.ncs)",
            "Audio Resources (*.wav, *.mp3)",
            "GUI Resources (*.gui)",
            "Font Resources (*.fnt)",
            "BIF Archives (*.bif)",
            "KEY Index Files (*.key)",
            "ERF Archives (*.erf)",
            "RIM Archives (*.rim)",
            "Texture Packs (*.tpa, *.erf)",
            "Save Archives (*.sav)"});
            this.cboResourceType.Location = new System.Drawing.Point(575, 85);
            this.cboResourceType.Name = "cboResourceType";
            this.cboResourceType.Size = new System.Drawing.Size(316, 21);
            this.cboResourceType.TabIndex = 4;
            this.ttpResource.SetToolTip(this.cboResourceType, "Filter the available resources by resource type.");
            //
            // btnRefresh
            //
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.Location = new System.Drawing.Point(897, 83);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(91, 25);
            this.btnRefresh.TabIndex = 5;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.ttpResource.SetToolTip(this.btnRefresh, "Refresh the currently selected resource source.");
            //
            // spcSources
            //
            this.spcSources.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.spcSources.FixedPanel = System.Windows.Forms.FixedPanel.None;
            this.spcSources.IsSplitterFixed = false;
            this.spcSources.Location = new System.Drawing.Point(12, 120);
            this.spcSources.Name = "spcSources";
            //
            // spcSources.Panel1
            //
            this.spcSources.Panel1.Controls.Add(this.tvwResourceSources);
            this.spcSources.Panel1.Controls.Add(this.lblResourceSources);
            //
            // spcSources.Panel2
            //
            this.spcSources.Panel2.Controls.Add(this.spcResources);
            this.spcSources.Size = new System.Drawing.Size(976, 358);
            this.spcSources.SplitterDistance = 204;
            this.spcSources.SplitterWidth = 6;
            this.spcSources.Panel1MinSize = 150;
            this.spcSources.Panel2MinSize = 430;
            this.spcSources.TabIndex = 6;
            //
            // lblResourceSources
            //
            this.lblResourceSources.AutoSize = true;
            this.lblResourceSources.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblResourceSources.Location = new System.Drawing.Point(0, 0);
            this.lblResourceSources.Name = "lblResourceSources";
            this.lblResourceSources.Size = new System.Drawing.Size(109, 13);
            this.lblResourceSources.TabIndex = 0;
            this.lblResourceSources.Text = "Resource Sources";
            //
            // tvwResourceSources
            //
            this.tvwResourceSources.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.tvwResourceSources.FullRowSelect = true;
            this.tvwResourceSources.HideSelection = false;
            this.tvwResourceSources.Location = new System.Drawing.Point(0, 20);
            this.tvwResourceSources.Name = "tvwResourceSources";
            treeNode1.Name = "nodActiveProject";
            treeNode1.Text = "Active Project";
            treeNode2.Name = "nodOverride";
            treeNode2.Text = "Override";
            treeNode3.Name = "nodBIFArchives";
            treeNode3.Text = "BIF Archives";
            treeNode4.Name = "nodERFArchives";
            treeNode4.Text = "ERF Archives";
            treeNode5.Name = "nodRIMArchives";
            treeNode5.Text = "RIM Archives";
            treeNode6.Name = "nodModules";
            treeNode6.Text = "Modules";
            treeNode7.Name = "nodTexturePacks";
            treeNode7.Text = "Texture Packs";
            treeNode8.Name = "nodStreamedAudio";
            treeNode8.Text = "Streamed Audio";
            treeNode9.Name = "nodTalkTables";
            treeNode9.Text = "Talk Tables";
            treeNode10.Name = "nodSaveGames";
            treeNode10.Text = "Save Games";
            treeNode11.Name = "nodGameInstallation";
            treeNode11.Text = "Game Installation";
            treeNode12.Name = "nodExternalResources";
            treeNode12.Text = "External Resources";
            treeNode13.Name = "nodOdysseyResources";
            treeNode13.Text = "Odyssey Resources";
            this.tvwResourceSources.Nodes.AddRange(new System.Windows.Forms.TreeNode[] {
            treeNode13});
            this.tvwResourceSources.Size = new System.Drawing.Size(204, 338);
            this.tvwResourceSources.TabIndex = 1;
            this.ttpResource.SetToolTip(this.tvwResourceSources, "Select a project, archive or game resource directory.");
            //
            // spcResources
            //
            this.spcResources.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spcResources.FixedPanel = System.Windows.Forms.FixedPanel.None;
            this.spcResources.IsSplitterFixed = false;
            this.spcResources.Location = new System.Drawing.Point(0, 0);
            this.spcResources.Name = "spcResources";
            //
            // spcResources.Panel1
            //
            this.spcResources.Panel1.Controls.Add(this.lblAvailableResources);
            this.spcResources.Panel1.Controls.Add(this.lblSearchResources);
            this.spcResources.Panel1.Controls.Add(this.txtSearchResources);
            this.spcResources.Panel1.Controls.Add(this.lvwResources);
            this.spcResources.Panel1.Controls.Add(this.pnlResourceStatus);
            //
            // spcResources.Panel2
            //
            this.spcResources.Panel2.Controls.Add(this.lblResourceInformation);
            this.spcResources.Panel2.Controls.Add(this.pnlResourceInformation);
            this.spcResources.Size = new System.Drawing.Size(766, 358);
            this.spcResources.SplitterDistance = 510;
            this.spcResources.SplitterWidth = 6;
            this.spcResources.Panel1MinSize = 250;
            this.spcResources.Panel2MinSize = 174;
            this.spcResources.TabIndex = 0;
            //
            // lblAvailableResources
            //
            this.lblAvailableResources.AutoSize = true;
            this.lblAvailableResources.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblAvailableResources.Location = new System.Drawing.Point(0, 0);
            this.lblAvailableResources.Name = "lblAvailableResources";
            this.lblAvailableResources.Size = new System.Drawing.Size(123, 13);
            this.lblAvailableResources.TabIndex = 0;
            this.lblAvailableResources.Text = "Available Resources";
            //
            // lblSearchResources
            //
            this.lblSearchResources.AutoSize = true;
            this.lblSearchResources.Location = new System.Drawing.Point(0, 25);
            this.lblSearchResources.Name = "lblSearchResources";
            this.lblSearchResources.Size = new System.Drawing.Size(44, 13);
            this.lblSearchResources.TabIndex = 1;
            this.lblSearchResources.Text = "Search:";
            //
            // txtSearchResources
            //
            this.txtSearchResources.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearchResources.Location = new System.Drawing.Point(50, 22);
            this.txtSearchResources.Name = "txtSearchResources";
            this.txtSearchResources.Size = new System.Drawing.Size(460, 20);
            this.txtSearchResources.TabIndex = 2;
            this.ttpResource.SetToolTip(this.txtSearchResources, "Search resources by ResRef, extension or source archive.");
            //
            // lvwResources
            //
            this.lvwResources.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lvwResources.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colResourceName,
            this.colResourceType,
            this.colResourceSize,
            this.colResourceSource});
            this.lvwResources.ContextMenuStrip = this.cmsResources;
            this.lvwResources.FullRowSelect = true;
            this.lvwResources.GridLines = false;
            this.lvwResources.HideSelection = false;
            this.lvwResources.Location = new System.Drawing.Point(0, 50);
            this.lvwResources.MultiSelect = false;
            this.lvwResources.Name = "lvwResources";
            this.lvwResources.ShowItemToolTips = true;
            this.lvwResources.Size = new System.Drawing.Size(510, 280);
            this.lvwResources.TabIndex = 3;
            this.lvwResources.UseCompatibleStateImageBehavior = false;
            this.lvwResources.View = System.Windows.Forms.View.Details;
            this.ttpResource.SetToolTip(this.lvwResources, "Select the resource to open, preview or extract.");
            //
            // colResourceName
            //
            this.colResourceName.Text = "Resource Name";
            this.colResourceName.Width = 180;
            //
            // colResourceType
            //
            this.colResourceType.Text = "Type";
            this.colResourceType.Width = 65;
            //
            // colResourceSize
            //
            this.colResourceSize.Text = "Size";
            this.colResourceSize.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.colResourceSize.Width = 75;
            //
            // colResourceSource
            //
            this.colResourceSource.Text = "Source";
            this.colResourceSource.Width = 165;
            //
            // pnlResourceStatus
            //
            this.pnlResourceStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlResourceStatus.BackColor = System.Drawing.SystemColors.ControlLight;
            this.pnlResourceStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlResourceStatus.Controls.Add(this.lblResourceCount);
            this.pnlResourceStatus.Controls.Add(this.lblSelectedCount);
            this.pnlResourceStatus.Location = new System.Drawing.Point(0, 336);
            this.pnlResourceStatus.Name = "pnlResourceStatus";
            this.pnlResourceStatus.Size = new System.Drawing.Size(510, 22);
            this.pnlResourceStatus.TabIndex = 4;
            //
            // lblResourceCount
            //
            this.lblResourceCount.AutoSize = true;
            this.lblResourceCount.Location = new System.Drawing.Point(5, 4);
            this.lblResourceCount.Name = "lblResourceCount";
            this.lblResourceCount.Size = new System.Drawing.Size(70, 13);
            this.lblResourceCount.TabIndex = 0;
            this.lblResourceCount.Text = "Resources: 0";
            //
            // lblSelectedCount
            //
            this.lblSelectedCount.AutoSize = true;
            this.lblSelectedCount.Location = new System.Drawing.Point(135, 4);
            this.lblSelectedCount.Name = "lblSelectedCount";
            this.lblSelectedCount.Size = new System.Drawing.Size(61, 13);
            this.lblSelectedCount.TabIndex = 1;
            this.lblSelectedCount.Text = "Selected: 0";
            //
            // lblResourceInformation
            //
            this.lblResourceInformation.AutoSize = true;
            this.lblResourceInformation.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblResourceInformation.Location = new System.Drawing.Point(0, 0);
            this.lblResourceInformation.Name = "lblResourceInformation";
            this.lblResourceInformation.Size = new System.Drawing.Size(128, 13);
            this.lblResourceInformation.TabIndex = 0;
            this.lblResourceInformation.Text = "Resource Information";
            //
            // pnlResourceInformation
            //
            this.pnlResourceInformation.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlResourceInformation.AutoScroll = true;
            this.pnlResourceInformation.BackColor = System.Drawing.SystemColors.Window;
            this.pnlResourceInformation.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlResourceInformation.Controls.Add(this.lblSelectedResource);
            this.pnlResourceInformation.Controls.Add(this.lblInformationSeparator);
            this.pnlResourceInformation.Controls.Add(this.lblResourceReference);
            this.pnlResourceInformation.Controls.Add(this.lblResourceReferenceValue);
            this.pnlResourceInformation.Controls.Add(this.lblInformationType);
            this.pnlResourceInformation.Controls.Add(this.lblInformationTypeValue);
            this.pnlResourceInformation.Controls.Add(this.lblFileExtension);
            this.pnlResourceInformation.Controls.Add(this.lblFileExtensionValue);
            this.pnlResourceInformation.Controls.Add(this.lblResourceSize);
            this.pnlResourceInformation.Controls.Add(this.lblResourceSizeValue);
            this.pnlResourceInformation.Controls.Add(this.lblSourceArchive);
            this.pnlResourceInformation.Controls.Add(this.txtSourceArchive);
            this.pnlResourceInformation.Controls.Add(this.lblResourceGame);
            this.pnlResourceInformation.Controls.Add(this.lblResourceGameValue);
            this.pnlResourceInformation.Controls.Add(this.btnPreviewResource);
            this.pnlResourceInformation.Location = new System.Drawing.Point(0, 20);
            this.pnlResourceInformation.Name = "pnlResourceInformation";
            this.pnlResourceInformation.Size = new System.Drawing.Size(250, 338);
            this.pnlResourceInformation.TabIndex = 1;
            //
            // lblSelectedResource
            //
            this.lblSelectedResource.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSelectedResource.AutoEllipsis = true;
            this.lblSelectedResource.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSelectedResource.ForeColor = System.Drawing.Color.FromArgb(35, 52, 75);
            this.lblSelectedResource.Location = new System.Drawing.Point(10, 8);
            this.lblSelectedResource.Name = "lblSelectedResource";
            this.lblSelectedResource.Size = new System.Drawing.Size(228, 24);
            this.lblSelectedResource.TabIndex = 0;
            this.lblSelectedResource.Text = "No resource selected";
            //
            // lblInformationSeparator
            //
            this.lblInformationSeparator.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lblInformationSeparator.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblInformationSeparator.Location = new System.Drawing.Point(10, 36);
            this.lblInformationSeparator.Name = "lblInformationSeparator";
            this.lblInformationSeparator.Size = new System.Drawing.Size(228, 2);
            this.lblInformationSeparator.TabIndex = 1;
            //
            // lblResourceReference
            //
            this.lblResourceReference.AutoSize = true;
            this.lblResourceReference.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblResourceReference.Location = new System.Drawing.Point(10, 48);
            this.lblResourceReference.Name = "lblResourceReference";
            this.lblResourceReference.Size = new System.Drawing.Size(122, 13);
            this.lblResourceReference.TabIndex = 2;
            this.lblResourceReference.Text = "Resource Reference";
            //
            // lblResourceReferenceValue
            //
            this.lblResourceReferenceValue.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lblResourceReferenceValue.AutoEllipsis = true;
            this.lblResourceReferenceValue.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblResourceReferenceValue.Location = new System.Drawing.Point(10, 64);
            this.lblResourceReferenceValue.Name = "lblResourceReferenceValue";
            this.lblResourceReferenceValue.Size = new System.Drawing.Size(228, 18);
            this.lblResourceReferenceValue.TabIndex = 3;
            this.lblResourceReferenceValue.Text = "Not available";
            //
            // lblInformationType
            //
            this.lblInformationType.AutoSize = true;
            this.lblInformationType.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblInformationType.Location = new System.Drawing.Point(10, 86);
            this.lblInformationType.Name = "lblInformationType";
            this.lblInformationType.Size = new System.Drawing.Size(91, 13);
            this.lblInformationType.TabIndex = 4;
            this.lblInformationType.Text = "Resource Type";
            //
            // lblInformationTypeValue
            //
            this.lblInformationTypeValue.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lblInformationTypeValue.AutoEllipsis = true;
            this.lblInformationTypeValue.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblInformationTypeValue.Location = new System.Drawing.Point(10, 102);
            this.lblInformationTypeValue.Name = "lblInformationTypeValue";
            this.lblInformationTypeValue.Size = new System.Drawing.Size(228, 18);
            this.lblInformationTypeValue.TabIndex = 5;
            this.lblInformationTypeValue.Text = "Not available";
            //
            // lblFileExtension
            //
            this.lblFileExtension.AutoSize = true;
            this.lblFileExtension.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblFileExtension.Location = new System.Drawing.Point(10, 124);
            this.lblFileExtension.Name = "lblFileExtension";
            this.lblFileExtension.Size = new System.Drawing.Size(85, 13);
            this.lblFileExtension.TabIndex = 6;
            this.lblFileExtension.Text = "File Extension";
            //
            // lblFileExtensionValue
            //
            this.lblFileExtensionValue.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lblFileExtensionValue.AutoEllipsis = true;
            this.lblFileExtensionValue.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblFileExtensionValue.Location = new System.Drawing.Point(10, 140);
            this.lblFileExtensionValue.Name = "lblFileExtensionValue";
            this.lblFileExtensionValue.Size = new System.Drawing.Size(228, 18);
            this.lblFileExtensionValue.TabIndex = 7;
            this.lblFileExtensionValue.Text = "Not available";
            //
            // lblResourceSize
            //
            this.lblResourceSize.AutoSize = true;
            this.lblResourceSize.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblResourceSize.Location = new System.Drawing.Point(10, 162);
            this.lblResourceSize.Name = "lblResourceSize";
            this.lblResourceSize.Size = new System.Drawing.Size(89, 13);
            this.lblResourceSize.TabIndex = 8;
            this.lblResourceSize.Text = "Resource Size";
            //
            // lblResourceSizeValue
            //
            this.lblResourceSizeValue.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lblResourceSizeValue.AutoEllipsis = true;
            this.lblResourceSizeValue.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblResourceSizeValue.Location = new System.Drawing.Point(10, 178);
            this.lblResourceSizeValue.Name = "lblResourceSizeValue";
            this.lblResourceSizeValue.Size = new System.Drawing.Size(228, 18);
            this.lblResourceSizeValue.TabIndex = 9;
            this.lblResourceSizeValue.Text = "Not available";
            //
            // lblSourceArchive
            //
            this.lblSourceArchive.AutoSize = true;
            this.lblSourceArchive.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblSourceArchive.Location = new System.Drawing.Point(10, 200);
            this.lblSourceArchive.Name = "lblSourceArchive";
            this.lblSourceArchive.Size = new System.Drawing.Size(94, 13);
            this.lblSourceArchive.TabIndex = 10;
            this.lblSourceArchive.Text = "Source Archive";
            //
            // txtSourceArchive
            //
            this.txtSourceArchive.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSourceArchive.BackColor = System.Drawing.SystemColors.Window;
            this.txtSourceArchive.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSourceArchive.ForeColor = System.Drawing.SystemColors.GrayText;
            this.txtSourceArchive.Location = new System.Drawing.Point(13, 216);
            this.txtSourceArchive.Multiline = true;
            this.txtSourceArchive.Name = "txtSourceArchive";
            this.txtSourceArchive.ReadOnly = true;
            this.txtSourceArchive.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtSourceArchive.Size = new System.Drawing.Size(225, 32);
            this.txtSourceArchive.TabIndex = 11;
            this.txtSourceArchive.Text = "Not available";
            //
            // lblResourceGame
            //
            this.lblResourceGame.AutoSize = true;
            this.lblResourceGame.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblResourceGame.Location = new System.Drawing.Point(10, 254);
            this.lblResourceGame.Name = "lblResourceGame";
            this.lblResourceGame.Size = new System.Drawing.Size(79, 13);
            this.lblResourceGame.TabIndex = 12;
            this.lblResourceGame.Text = "Target Game";
            //
            // lblResourceGameValue
            //
            this.lblResourceGameValue.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lblResourceGameValue.AutoEllipsis = true;
            this.lblResourceGameValue.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblResourceGameValue.Location = new System.Drawing.Point(10, 270);
            this.lblResourceGameValue.Name = "lblResourceGameValue";
            this.lblResourceGameValue.Size = new System.Drawing.Size(228, 18);
            this.lblResourceGameValue.TabIndex = 13;
            this.lblResourceGameValue.Text = "Not available";
            //
            // btnPreviewResource
            //
            this.btnPreviewResource.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPreviewResource.Location = new System.Drawing.Point(10, 300);
            this.btnPreviewResource.Name = "btnPreviewResource";
            this.btnPreviewResource.Size = new System.Drawing.Size(228, 26);
            this.btnPreviewResource.TabIndex = 14;
            this.btnPreviewResource.Text = "Preview Resource...";
            this.btnPreviewResource.UseVisualStyleBackColor = true;
            this.ttpResource.SetToolTip(this.btnPreviewResource, "Preview the selected resource without opening its editor.");
            //
            // lblSeparator
            //
            this.lblSeparator.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSeparator.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblSeparator.Location = new System.Drawing.Point(12, 490);
            this.lblSeparator.Name = "lblSeparator";
            this.lblSeparator.Size = new System.Drawing.Size(976, 2);
            this.lblSeparator.TabIndex = 7;
            //
            // lblResourceFile
            //
            this.lblResourceFile.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblResourceFile.AutoSize = true;
            this.lblResourceFile.Location = new System.Drawing.Point(12, 510);
            this.lblResourceFile.Name = "lblResourceFile";
            this.lblResourceFile.Size = new System.Drawing.Size(75, 13);
            this.lblResourceFile.TabIndex = 8;
            this.lblResourceFile.Text = "Resource File:";
            //
            // txtResourceFile
            //
            this.txtResourceFile.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.txtResourceFile.Location = new System.Drawing.Point(105, 507);
            this.txtResourceFile.Name = "txtResourceFile";
            this.txtResourceFile.Size = new System.Drawing.Size(786, 20);
            this.txtResourceFile.TabIndex = 9;
            this.ttpResource.SetToolTip(this.txtResourceFile, "Enter the full path to an external resource file.");
            //
            // btnBrowseResource
            //
            this.btnBrowseResource.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBrowseResource.Location = new System.Drawing.Point(897, 505);
            this.btnBrowseResource.Name = "btnBrowseResource";
            this.btnBrowseResource.Size = new System.Drawing.Size(91, 24);
            this.btnBrowseResource.TabIndex = 10;
            this.btnBrowseResource.Text = "Browse...";
            this.btnBrowseResource.UseVisualStyleBackColor = true;
            //
            // chkOpenReadOnly
            //
            this.chkOpenReadOnly.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.chkOpenReadOnly.AutoSize = true;
            this.chkOpenReadOnly.Location = new System.Drawing.Point(105, 540);
            this.chkOpenReadOnly.Name = "chkOpenReadOnly";
            this.chkOpenReadOnly.Size = new System.Drawing.Size(136, 17);
            this.chkOpenReadOnly.TabIndex = 11;
            this.chkOpenReadOnly.Text = "Open in read-only mode";
            this.chkOpenReadOnly.UseVisualStyleBackColor = true;
            this.ttpResource.SetToolTip(this.chkOpenReadOnly, "Open the resource without permitting modifications.");
            //
            // chkCopyToProject
            //
            this.chkCopyToProject.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.chkCopyToProject.AutoSize = true;
            this.chkCopyToProject.Location = new System.Drawing.Point(305, 540);
            this.chkCopyToProject.Name = "chkCopyToProject";
            this.chkCopyToProject.Size = new System.Drawing.Size(172, 17);
            this.chkCopyToProject.TabIndex = 12;
            this.chkCopyToProject.Text = "Copy resource into active project";
            this.chkCopyToProject.UseVisualStyleBackColor = true;
            this.ttpResource.SetToolTip(this.chkCopyToProject, "Create a working copy of the selected resource inside the active project.");
            //
            // btnOpenResource
            //
            this.btnOpenResource.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOpenResource.Location = new System.Drawing.Point(770, 563);
            this.btnOpenResource.Name = "btnOpenResource";
            this.btnOpenResource.Size = new System.Drawing.Size(106, 26);
            this.btnOpenResource.TabIndex = 13;
            this.btnOpenResource.Text = "Open Resource";
            this.btnOpenResource.UseVisualStyleBackColor = true;
            //
            // btnCancel
            //
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(882, 563);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(106, 26);
            this.btnCancel.TabIndex = 14;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            //
            // ofdResourceFile
            //
            this.ofdResourceFile.AddExtension = false;
            this.ofdResourceFile.CheckFileExists = true;
            this.ofdResourceFile.CheckPathExists = true;
            this.ofdResourceFile.Filter = "Odyssey Resource Files|*.2da;*.gff;*.dlg;*.tlk;*.jrl;*.are;*.git;*.ifo;*.utc;*.uti;*.utp;*.utd;*.utm;*.utt;*.utw;*.ute;*.uts;*.mdl;*.mdx;*.tpc;*.tga;*.dds;*.txi;*.wok;*.pwk;*.dwk;*.lyt;*.vis;*.nss;*.ncs;*.wav;*.mp3;*.gui;*.fnt;*.bif;*.key;*.erf;*.rim;*.mod;*.sav|2DA Tables (*.2da)|*.2da|GFF Resources|*.gff;*.dlg;*.jrl;*.are;*.git;*.ifo;*.utc;*.uti;*.utp;*.utd;*.utm;*.utt;*.utw;*.ute;*.uts;*.gui|Talk Tables (*.tlk)|*.tlk|Models|*.mdl;*.mdx|Textures|*.tpc;*.tga;*.dds;*.txi|Walkmeshes|*.wok;*.pwk;*.dwk|Scripts|*.nss;*.ncs|Game Archives|*.bif;*.key;*.erf;*.rim;*.mod;*.sav|Audio Resources|*.wav;*.mp3|All Files (*.*)|*.*";
            this.ofdResourceFile.Multiselect = false;
            this.ofdResourceFile.RestoreDirectory = true;
            this.ofdResourceFile.Title = "Open Odyssey Resource";
            this.ofdResourceFile.ValidateNames = true;
            //
            // sfdExtractResource
            //
            this.sfdExtractResource.AddExtension = true;
            this.sfdExtractResource.CheckPathExists = true;
            this.sfdExtractResource.Filter = "All Files (*.*)|*.*";
            this.sfdExtractResource.OverwritePrompt = true;
            this.sfdExtractResource.RestoreDirectory = true;
            this.sfdExtractResource.Title = "Extract Odyssey Resource";
            this.sfdExtractResource.ValidateNames = true;
            //
            // fbdResourceDirectory
            //
            this.fbdResourceDirectory.Description = "Select an external resource directory.";
            this.fbdResourceDirectory.ShowNewFolderButton = false;
            //
            // erpResourceValidation
            //
            this.erpResourceValidation.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.erpResourceValidation.ContainerControl = this;
            //
            // ttpResource
            //
            this.ttpResource.AutoPopDelay = 5000;
            this.ttpResource.InitialDelay = 500;
            this.ttpResource.ReshowDelay = 100;
            this.ttpResource.ShowAlways = true;
            //
            // cmsResources
            //
            this.cmsResources.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuResourceOpen,
            this.mnuResourceOpenReadOnly,
            this.mnuResourcePreview,
            this.mnuResourceSeparator1,
            this.mnuResourceExtract,
            this.mnuResourceCopyToProject,
            this.mnuResourceSeparator2,
            this.mnuResourceCopyReference,
            this.mnuResourceCopySource,
            this.mnuResourceProperties});
            this.cmsResources.Name = "cmsResources";
            this.cmsResources.Size = new System.Drawing.Size(236, 192);
            //
            // mnuResourceOpen
            //
            this.mnuResourceOpen.Name = "mnuResourceOpen";
            this.mnuResourceOpen.Size = new System.Drawing.Size(235, 22);
            this.mnuResourceOpen.Text = "Open Resource";
            //
            // mnuResourceOpenReadOnly
            //
            this.mnuResourceOpenReadOnly.Name = "mnuResourceOpenReadOnly";
            this.mnuResourceOpenReadOnly.Size = new System.Drawing.Size(235, 22);
            this.mnuResourceOpenReadOnly.Text = "Open in Read-Only Mode";
            //
            // mnuResourcePreview
            //
            this.mnuResourcePreview.Name = "mnuResourcePreview";
            this.mnuResourcePreview.Size = new System.Drawing.Size(235, 22);
            this.mnuResourcePreview.Text = "Preview Resource...";
            //
            // mnuResourceSeparator1
            //
            this.mnuResourceSeparator1.Name = "mnuResourceSeparator1";
            this.mnuResourceSeparator1.Size = new System.Drawing.Size(232, 6);
            //
            // mnuResourceExtract
            //
            this.mnuResourceExtract.Name = "mnuResourceExtract";
            this.mnuResourceExtract.Size = new System.Drawing.Size(235, 22);
            this.mnuResourceExtract.Text = "Extract Resource...";
            //
            // mnuResourceCopyToProject
            //
            this.mnuResourceCopyToProject.Name = "mnuResourceCopyToProject";
            this.mnuResourceCopyToProject.Size = new System.Drawing.Size(235, 22);
            this.mnuResourceCopyToProject.Text = "Copy Resource to Project";
            //
            // mnuResourceSeparator2
            //
            this.mnuResourceSeparator2.Name = "mnuResourceSeparator2";
            this.mnuResourceSeparator2.Size = new System.Drawing.Size(232, 6);
            //
            // mnuResourceCopyReference
            //
            this.mnuResourceCopyReference.Name = "mnuResourceCopyReference";
            this.mnuResourceCopyReference.Size = new System.Drawing.Size(235, 22);
            this.mnuResourceCopyReference.Text = "Copy Resource Reference";
            //
            // mnuResourceCopySource
            //
            this.mnuResourceCopySource.Name = "mnuResourceCopySource";
            this.mnuResourceCopySource.Size = new System.Drawing.Size(235, 22);
            this.mnuResourceCopySource.Text = "Copy Source Path";
            //
            // mnuResourceProperties
            //
            this.mnuResourceProperties.Name = "mnuResourceProperties";
            this.mnuResourceProperties.Size = new System.Drawing.Size(235, 22);
            this.mnuResourceProperties.Text = "Resource Properties";
            //
            // OdysseyOpenResourceForm
            //
            this.AcceptButton = this.btnOpenResource;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOpenResource);
            this.Controls.Add(this.chkCopyToProject);
            this.Controls.Add(this.chkOpenReadOnly);
            this.Controls.Add(this.btnBrowseResource);
            this.Controls.Add(this.txtResourceFile);
            this.Controls.Add(this.lblResourceFile);
            this.Controls.Add(this.lblSeparator);
            this.Controls.Add(this.spcSources);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.cboResourceType);
            this.Controls.Add(this.lblResourceType);
            this.Controls.Add(this.cboTargetGame);
            this.Controls.Add(this.lblTargetGame);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(880, 540);
            this.Name = "OdysseyOpenResourceForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Odyssey Desktop - Open Resource";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.spcSources.Panel1.ResumeLayout(false);
            this.spcSources.Panel1.PerformLayout();
            this.spcSources.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcSources)).EndInit();
            this.spcSources.ResumeLayout(false);
            this.spcResources.Panel1.ResumeLayout(false);
            this.spcResources.Panel1.PerformLayout();
            this.spcResources.Panel2.ResumeLayout(false);
            this.spcResources.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcResources)).EndInit();
            this.spcResources.ResumeLayout(false);
            this.pnlResourceStatus.ResumeLayout(false);
            this.pnlResourceStatus.PerformLayout();
            this.pnlResourceInformation.ResumeLayout(false);
            this.pnlResourceInformation.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.erpResourceValidation)).EndInit();
            this.cmsResources.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblFormTitle;
        private System.Windows.Forms.Label lblFormDescription;
        private System.Windows.Forms.Label lblTargetGame;
        private System.Windows.Forms.ComboBox cboTargetGame;
        private System.Windows.Forms.Label lblResourceType;
        private System.Windows.Forms.ComboBox cboResourceType;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.SplitContainer spcSources;
        private System.Windows.Forms.Label lblResourceSources;
        private System.Windows.Forms.TreeView tvwResourceSources;
        private System.Windows.Forms.SplitContainer spcResources;
        private System.Windows.Forms.Label lblAvailableResources;
        private System.Windows.Forms.Label lblSearchResources;
        private System.Windows.Forms.TextBox txtSearchResources;
        private System.Windows.Forms.ListView lvwResources;
        private System.Windows.Forms.ColumnHeader colResourceName;
        private System.Windows.Forms.ColumnHeader colResourceType;
        private System.Windows.Forms.ColumnHeader colResourceSize;
        private System.Windows.Forms.ColumnHeader colResourceSource;
        private System.Windows.Forms.Panel pnlResourceStatus;
        private System.Windows.Forms.Label lblResourceCount;
        private System.Windows.Forms.Label lblSelectedCount;
        private System.Windows.Forms.Label lblResourceInformation;
        private System.Windows.Forms.Panel pnlResourceInformation;
        private System.Windows.Forms.Label lblSelectedResource;
        private System.Windows.Forms.Label lblInformationSeparator;
        private System.Windows.Forms.Label lblResourceReference;
        private System.Windows.Forms.Label lblResourceReferenceValue;
        private System.Windows.Forms.Label lblInformationType;
        private System.Windows.Forms.Label lblInformationTypeValue;
        private System.Windows.Forms.Label lblFileExtension;
        private System.Windows.Forms.Label lblFileExtensionValue;
        private System.Windows.Forms.Label lblResourceSize;
        private System.Windows.Forms.Label lblResourceSizeValue;
        private System.Windows.Forms.Label lblSourceArchive;
        private System.Windows.Forms.TextBox txtSourceArchive;
        private System.Windows.Forms.Label lblResourceGame;
        private System.Windows.Forms.Label lblResourceGameValue;
        private System.Windows.Forms.Button btnPreviewResource;
        private System.Windows.Forms.Label lblSeparator;
        private System.Windows.Forms.Label lblResourceFile;
        private System.Windows.Forms.TextBox txtResourceFile;
        private System.Windows.Forms.Button btnBrowseResource;
        private System.Windows.Forms.CheckBox chkOpenReadOnly;
        private System.Windows.Forms.CheckBox chkCopyToProject;
        private System.Windows.Forms.Button btnOpenResource;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.OpenFileDialog ofdResourceFile;
        private System.Windows.Forms.SaveFileDialog sfdExtractResource;
        private System.Windows.Forms.FolderBrowserDialog fbdResourceDirectory;
        private System.Windows.Forms.ErrorProvider erpResourceValidation;
        private System.Windows.Forms.ToolTip ttpResource;
        private System.Windows.Forms.ContextMenuStrip cmsResources;
        private System.Windows.Forms.ToolStripMenuItem mnuResourceOpen;
        private System.Windows.Forms.ToolStripMenuItem mnuResourceOpenReadOnly;
        private System.Windows.Forms.ToolStripMenuItem mnuResourcePreview;
        private System.Windows.Forms.ToolStripSeparator mnuResourceSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuResourceExtract;
        private System.Windows.Forms.ToolStripMenuItem mnuResourceCopyToProject;
        private System.Windows.Forms.ToolStripSeparator mnuResourceSeparator2;
        private System.Windows.Forms.ToolStripMenuItem mnuResourceCopyReference;
        private System.Windows.Forms.ToolStripMenuItem mnuResourceCopySource;
        private System.Windows.Forms.ToolStripMenuItem mnuResourceProperties;
    }
}
