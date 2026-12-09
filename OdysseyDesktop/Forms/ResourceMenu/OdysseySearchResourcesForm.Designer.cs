
namespace OdysseyDesktop.Forms.ResourceMenu
{
    partial class OdysseySearchResourcesForm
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
            this.grpSearchCriteria = new System.Windows.Forms.GroupBox();
            this.lblResourceName = new System.Windows.Forms.Label();
            this.cboResourceName = new System.Windows.Forms.ComboBox();
            this.lblGameInstallation = new System.Windows.Forms.Label();
            this.cboGameInstallation = new System.Windows.Forms.ComboBox();
            this.lblResourceType = new System.Windows.Forms.Label();
            this.cboResourceType = new System.Windows.Forms.ComboBox();
            this.chkMatchCase = new System.Windows.Forms.CheckBox();
            this.chkExactName = new System.Windows.Forms.CheckBox();
            this.chkUseWildcards = new System.Windows.Forms.CheckBox();
            this.chkRegularExpression = new System.Windows.Forms.CheckBox();
            this.chkIncludeDuplicates = new System.Windows.Forms.CheckBox();
            this.chkSearchSubdirectories = new System.Windows.Forms.CheckBox();
            this.lblSearchDescription = new System.Windows.Forms.Label();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnStopSearch = new System.Windows.Forms.Button();
            this.spcSearchWorkspace = new System.Windows.Forms.SplitContainer();
            this.lblResourceSources = new System.Windows.Forms.Label();
            this.clbResourceSources = new System.Windows.Forms.CheckedListBox();
            this.btnSelectAllSources = new System.Windows.Forms.Button();
            this.btnClearSources = new System.Windows.Forms.Button();
            this.lblSearchResults = new System.Windows.Forms.Label();
            this.spcSearchResults = new System.Windows.Forms.SplitContainer();
            this.lvwSearchResults = new System.Windows.Forms.ListView();
            this.colResourceName = new System.Windows.Forms.ColumnHeader();
            this.colResourceType = new System.Windows.Forms.ColumnHeader();
            this.colResourceSource = new System.Windows.Forms.ColumnHeader();
            this.colResourceContainer = new System.Windows.Forms.ColumnHeader();
            this.colResourceSize = new System.Windows.Forms.ColumnHeader();
            this.colResourceLocation = new System.Windows.Forms.ColumnHeader();
            this.pnlResourceDetails = new System.Windows.Forms.Panel();
            this.lblResourceDetails = new System.Windows.Forms.Label();
            this.rtbResourceDetails = new System.Windows.Forms.RichTextBox();
            this.lblSeparator = new System.Windows.Forms.Label();
            this.lblSearchStatus = new System.Windows.Forms.Label();
            this.lblResourceCount = new System.Windows.Forms.Label();
            this.prgSearch = new System.Windows.Forms.ProgressBar();
            this.btnOpenResource = new System.Windows.Forms.Button();
            this.btnExtractSelected = new System.Windows.Forms.Button();
            this.btnExportResults = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.cmsSearchResults = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuResultOpen = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuResultOpenReadOnly = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuResultSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuResultExtract = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuResultAddToProject = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuResultSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuResultOpenLocation = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuResultCopyName = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuResultCopyPath = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuResultCopyDetails = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuResultSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuResultSelectAll = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuResultProperties = new System.Windows.Forms.ToolStripMenuItem();
            this.fbdExtractionDirectory = new System.Windows.Forms.FolderBrowserDialog();
            this.sfdSearchResults = new System.Windows.Forms.SaveFileDialog();
            this.erpSearch = new System.Windows.Forms.ErrorProvider(this.components);
            this.ttpSearch = new System.Windows.Forms.ToolTip(this.components);
            this.bgwResourceSearch = new System.ComponentModel.BackgroundWorker();
            this.components.Add(this.fbdExtractionDirectory);
            this.components.Add(this.sfdSearchResults);
            this.components.Add(this.bgwResourceSearch);
            this.pnlHeader.SuspendLayout();
            this.grpSearchCriteria.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcSearchWorkspace)).BeginInit();
            this.spcSearchWorkspace.Panel1.SuspendLayout();
            this.spcSearchWorkspace.Panel2.SuspendLayout();
            this.spcSearchWorkspace.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcSearchResults)).BeginInit();
            this.spcSearchResults.Panel1.SuspendLayout();
            this.spcSearchResults.Panel2.SuspendLayout();
            this.spcSearchResults.SuspendLayout();
            this.pnlResourceDetails.SuspendLayout();
            this.cmsSearchResults.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.erpSearch)).BeginInit();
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
            this.lblFormTitle.Text = "Search Game Resources";
            //
            // lblFormDescription
            //
            this.lblFormDescription.AutoSize = true;
            this.lblFormDescription.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblFormDescription.Location = new System.Drawing.Point(15, 45);
            this.lblFormDescription.Name = "lblFormDescription";
            this.lblFormDescription.TabIndex = 1;
            this.lblFormDescription.Text =
                "Locate resources across game installations, archives and project directories.";
            //
            // grpSearchCriteria
            //
            this.grpSearchCriteria.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.grpSearchCriteria.Controls.Add(this.lblResourceName);
            this.grpSearchCriteria.Controls.Add(this.cboResourceName);
            this.grpSearchCriteria.Controls.Add(this.lblGameInstallation);
            this.grpSearchCriteria.Controls.Add(this.cboGameInstallation);
            this.grpSearchCriteria.Controls.Add(this.lblResourceType);
            this.grpSearchCriteria.Controls.Add(this.cboResourceType);
            this.grpSearchCriteria.Controls.Add(this.chkMatchCase);
            this.grpSearchCriteria.Controls.Add(this.chkExactName);
            this.grpSearchCriteria.Controls.Add(this.chkUseWildcards);
            this.grpSearchCriteria.Controls.Add(this.chkRegularExpression);
            this.grpSearchCriteria.Controls.Add(this.chkIncludeDuplicates);
            this.grpSearchCriteria.Controls.Add(this.chkSearchSubdirectories);
            this.grpSearchCriteria.Controls.Add(this.lblSearchDescription);
            this.grpSearchCriteria.Controls.Add(this.btnSearch);
            this.grpSearchCriteria.Controls.Add(this.btnStopSearch);
            this.grpSearchCriteria.Location = new System.Drawing.Point(12, 84);
            this.grpSearchCriteria.Name = "grpSearchCriteria";
            this.grpSearchCriteria.Size = new System.Drawing.Size(976, 150);
            this.grpSearchCriteria.TabIndex = 1;
            this.grpSearchCriteria.TabStop = false;
            this.grpSearchCriteria.Text = "Search Criteria";
            //
            // lblResourceName
            //
            this.lblResourceName.AutoSize = true;
            this.lblResourceName.Location = new System.Drawing.Point(12, 25);
            this.lblResourceName.Name = "lblResourceName";
            this.lblResourceName.TabIndex = 0;
            this.lblResourceName.Text = "Resource Name:";
            //
            // cboResourceName
            //
            this.cboResourceName.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.cboResourceName.AutoCompleteMode =
                System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cboResourceName.AutoCompleteSource =
                System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cboResourceName.FormattingEnabled = true;
            this.cboResourceName.Location = new System.Drawing.Point(128, 22);
            this.cboResourceName.Name = "cboResourceName";
            this.cboResourceName.Size = new System.Drawing.Size(470, 21);
            this.cboResourceName.TabIndex = 1;
            //
            // lblGameInstallation
            //
            this.lblGameInstallation.AutoSize = true;
            this.lblGameInstallation.Location = new System.Drawing.Point(12, 57);
            this.lblGameInstallation.Name = "lblGameInstallation";
            this.lblGameInstallation.TabIndex = 2;
            this.lblGameInstallation.Text = "Game Installation:";
            //
            // cboGameInstallation
            //
            this.cboGameInstallation.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.cboGameInstallation.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboGameInstallation.FormattingEnabled = true;
            this.cboGameInstallation.Items.AddRange(new object[] {
                "All Registered Installations",
                "Active Game Installation",
                "Current Project"});
            this.cboGameInstallation.Location = new System.Drawing.Point(128, 54);
            this.cboGameInstallation.Name = "cboGameInstallation";
            this.cboGameInstallation.Size = new System.Drawing.Size(470, 21);
            this.cboGameInstallation.TabIndex = 3;
            //
            // lblResourceType
            //
            this.lblResourceType.AutoSize = true;
            this.lblResourceType.Location = new System.Drawing.Point(12, 89);
            this.lblResourceType.Name = "lblResourceType";
            this.lblResourceType.TabIndex = 4;
            this.lblResourceType.Text = "Resource Type:";
            //
            // cboResourceType
            //
            this.cboResourceType.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.cboResourceType.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboResourceType.FormattingEnabled = true;
            this.cboResourceType.Items.AddRange(new object[] {
                "All Resource Types",
                "2DA - Two-Dimensional Array",
                "ARE - Area Resource",
                "BIF - Binary Resource Archive",
                "BWM - Binary Walkmesh",
                "DLG - Dialogue",
                "ERF - Encapsulated Resource File",
                "GFF - Generic File Format",
                "GIT - Game Instance Template",
                "GUI - Graphical User Interface",
                "IFO - Module Information",
                "JRL - Journal",
                "KEY - Resource Index",
                "LIP - Lip Synchronisation",
                "LYT - Area Layout",
                "MDL - Model",
                "MDX - Model Data",
                "MOD - Module Archive",
                "NCS - Compiled Script",
                "NSS - Script Source",
                "PTH - Pathfinding Resource",
                "RIM - Resource Image",
                "SAV - Saved Game Archive",
                "SSF - Sound Set",
                "TGA - Targa Texture",
                "TLK - Talk Table",
                "TPC - Texture",
                "TXI - Texture Information",
                "UTC - Creature Template",
                "UTD - Door Template",
                "UTE - Encounter Template",
                "UTI - Item Template",
                "UTM - Merchant Template",
                "UTP - Placeable Template",
                "UTS - Sound Template",
                "UTT - Trigger Template",
                "UTW - Waypoint Template",
                "VIS - Visibility Resource",
                "WAV - Audio Resource",
                "WOK - Area Walkmesh"});
            this.cboResourceType.Location = new System.Drawing.Point(128, 86);
            this.cboResourceType.Name = "cboResourceType";
            this.cboResourceType.Size = new System.Drawing.Size(470, 21);
            this.cboResourceType.TabIndex = 5;
            //
            // chkMatchCase
            //
            this.chkMatchCase.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right));
            this.chkMatchCase.AutoSize = true;
            this.chkMatchCase.Location = new System.Drawing.Point(618, 24);
            this.chkMatchCase.Name = "chkMatchCase";
            this.chkMatchCase.TabIndex = 6;
            this.chkMatchCase.Text = "Match case";
            this.chkMatchCase.UseVisualStyleBackColor = true;
            //
            // chkExactName
            //
            this.chkExactName.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right));
            this.chkExactName.AutoSize = true;
            this.chkExactName.Location = new System.Drawing.Point(788, 24);
            this.chkExactName.Name = "chkExactName";
            this.chkExactName.TabIndex = 7;
            this.chkExactName.Text = "Exact name";
            this.chkExactName.UseVisualStyleBackColor = true;
            //
            // chkUseWildcards
            //
            this.chkUseWildcards.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right));
            this.chkUseWildcards.AutoSize = true;
            this.chkUseWildcards.Checked = true;
            this.chkUseWildcards.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkUseWildcards.Location = new System.Drawing.Point(618, 56);
            this.chkUseWildcards.Name = "chkUseWildcards";
            this.chkUseWildcards.TabIndex = 8;
            this.chkUseWildcards.Text = "Use wildcards";
            this.chkUseWildcards.UseVisualStyleBackColor = true;
            //
            // chkRegularExpression
            //
            this.chkRegularExpression.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right));
            this.chkRegularExpression.AutoSize = true;
            this.chkRegularExpression.Location = new System.Drawing.Point(788, 56);
            this.chkRegularExpression.Name = "chkRegularExpression";
            this.chkRegularExpression.TabIndex = 9;
            this.chkRegularExpression.Text = "Regular expression";
            this.chkRegularExpression.UseVisualStyleBackColor = true;
            //
            // chkIncludeDuplicates
            //
            this.chkIncludeDuplicates.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right));
            this.chkIncludeDuplicates.AutoSize = true;
            this.chkIncludeDuplicates.Checked = true;
            this.chkIncludeDuplicates.CheckState =
                System.Windows.Forms.CheckState.Checked;
            this.chkIncludeDuplicates.Location = new System.Drawing.Point(618, 88);
            this.chkIncludeDuplicates.Name = "chkIncludeDuplicates";
            this.chkIncludeDuplicates.TabIndex = 10;
            this.chkIncludeDuplicates.Text = "Include duplicates";
            this.chkIncludeDuplicates.UseVisualStyleBackColor = true;
            //
            // chkSearchSubdirectories
            //
            this.chkSearchSubdirectories.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right));
            this.chkSearchSubdirectories.AutoSize = true;
            this.chkSearchSubdirectories.Checked = true;
            this.chkSearchSubdirectories.CheckState =
                System.Windows.Forms.CheckState.Checked;
            this.chkSearchSubdirectories.Location = new System.Drawing.Point(788, 88);
            this.chkSearchSubdirectories.Name = "chkSearchSubdirectories";
            this.chkSearchSubdirectories.TabIndex = 11;
            this.chkSearchSubdirectories.Text = "Search subdirectories";
            this.chkSearchSubdirectories.UseVisualStyleBackColor = true;
            //
            // lblSearchDescription
            //
            this.lblSearchDescription.AutoSize = true;
            this.lblSearchDescription.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblSearchDescription.Location = new System.Drawing.Point(12, 122);
            this.lblSearchDescription.Name = "lblSearchDescription";
            this.lblSearchDescription.TabIndex = 12;
            this.lblSearchDescription.Text =
                "Search by resource reference (ResRef) or filename.";
            //
            // btnSearch
            //
            this.btnSearch.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Right));
            this.btnSearch.Location = new System.Drawing.Point(750, 116);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(102, 26);
            this.btnSearch.TabIndex = 13;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            //
            // btnStopSearch
            //
            this.btnStopSearch.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Right));
            this.btnStopSearch.Enabled = false;
            this.btnStopSearch.Location = new System.Drawing.Point(860, 116);
            this.btnStopSearch.Name = "btnStopSearch";
            this.btnStopSearch.Size = new System.Drawing.Size(102, 26);
            this.btnStopSearch.TabIndex = 14;
            this.btnStopSearch.Text = "Stop";
            this.btnStopSearch.UseVisualStyleBackColor = true;
            //
            // spcSearchWorkspace
            //
            this.spcSearchWorkspace.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.spcSearchWorkspace.FixedPanel = System.Windows.Forms.FixedPanel.None;
            this.spcSearchWorkspace.IsSplitterFixed = false;
            this.spcSearchWorkspace.Location = new System.Drawing.Point(12, 246);
            this.spcSearchWorkspace.Name = "spcSearchWorkspace";
            //
            // spcSearchWorkspace.Panel1
            //
            this.spcSearchWorkspace.Panel1.Controls.Add(this.lblResourceSources);
            this.spcSearchWorkspace.Panel1.Controls.Add(this.clbResourceSources);
            this.spcSearchWorkspace.Panel1.Controls.Add(this.btnSelectAllSources);
            this.spcSearchWorkspace.Panel1.Controls.Add(this.btnClearSources);
            //
            // spcSearchWorkspace.Panel2
            //
            this.spcSearchWorkspace.Panel2.Controls.Add(this.lblSearchResults);
            this.spcSearchWorkspace.Panel2.Controls.Add(this.spcSearchResults);
            this.spcSearchWorkspace.Size = new System.Drawing.Size(976, 456);
            this.spcSearchWorkspace.SplitterWidth = 6;
            this.spcSearchWorkspace.SplitterDistance = 212;
            this.spcSearchWorkspace.Panel1MinSize = 190;
            this.spcSearchWorkspace.Panel2MinSize = 400;
            this.spcSearchWorkspace.TabIndex = 2;
            //
            // lblResourceSources
            //
            this.lblResourceSources.AutoSize = true;
            this.lblResourceSources.Font = new System.Drawing.Font(
                "Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblResourceSources.Location = new System.Drawing.Point(0, 0);
            this.lblResourceSources.Name = "lblResourceSources";
            this.lblResourceSources.TabIndex = 0;
            this.lblResourceSources.Text = "Resource Sources";
            //
            // clbResourceSources
            //
            this.clbResourceSources.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.clbResourceSources.CheckOnClick = true;
            this.clbResourceSources.FormattingEnabled = true;
            this.clbResourceSources.IntegralHeight = false;
            this.clbResourceSources.Items.AddRange(new object[] {
                "KEY / BIF Archives",
                "ERF Archives",
                "RIM Archives",
                "Module Archives",
                "Override Directory",
                "Texture Packs",
                "Project Resources",
                "Loose Files",
                "Save Game Archives",
                "Steam Workshop Resources",
                "Audio Resources",
                "Lip Sync Resources"});
            this.clbResourceSources.Location = new System.Drawing.Point(0, 20);
            this.clbResourceSources.Name = "clbResourceSources";
            this.clbResourceSources.Size = new System.Drawing.Size(212, 405);
            this.clbResourceSources.TabIndex = 1;
            //
            // btnSelectAllSources
            //
            this.btnSelectAllSources.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left));
            this.btnSelectAllSources.Location = new System.Drawing.Point(0, 431);
            this.btnSelectAllSources.Name = "btnSelectAllSources";
            this.btnSelectAllSources.Size = new System.Drawing.Size(90, 25);
            this.btnSelectAllSources.TabIndex = 2;
            this.btnSelectAllSources.Text = "Select All";
            this.btnSelectAllSources.UseVisualStyleBackColor = true;
            //
            // btnClearSources
            //
            this.btnClearSources.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left));
            this.btnClearSources.Location = new System.Drawing.Point(96, 431);
            this.btnClearSources.Name = "btnClearSources";
            this.btnClearSources.Size = new System.Drawing.Size(90, 25);
            this.btnClearSources.TabIndex = 3;
            this.btnClearSources.Text = "Clear All";
            this.btnClearSources.UseVisualStyleBackColor = true;
            //
            // lblSearchResults
            //
            this.lblSearchResults.AutoSize = true;
            this.lblSearchResults.Font = new System.Drawing.Font(
                "Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblSearchResults.Location = new System.Drawing.Point(0, 0);
            this.lblSearchResults.Name = "lblSearchResults";
            this.lblSearchResults.TabIndex = 0;
            this.lblSearchResults.Text = "Search Results";
            //
            // spcSearchResults
            //
            this.spcSearchResults.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.spcSearchResults.FixedPanel = System.Windows.Forms.FixedPanel.None;
            this.spcSearchResults.IsSplitterFixed = false;
            this.spcSearchResults.Location = new System.Drawing.Point(0, 20);
            this.spcSearchResults.Name = "spcSearchResults";
            this.spcSearchResults.Orientation =
                System.Windows.Forms.Orientation.Horizontal;
            //
            // spcSearchResults.Panel1
            //
            this.spcSearchResults.Panel1.Controls.Add(this.lvwSearchResults);
            //
            // spcSearchResults.Panel2
            //
            this.spcSearchResults.Panel2.Controls.Add(this.pnlResourceDetails);
            this.spcSearchResults.Size = new System.Drawing.Size(758, 436);
            this.spcSearchResults.SplitterWidth = 6;
            this.spcSearchResults.SplitterDistance = 238;
            this.spcSearchResults.Panel1MinSize = 50;
            this.spcSearchResults.Panel2MinSize = 120;
            this.spcSearchResults.TabIndex = 1;
            //
            // lvwSearchResults
            //
            this.lvwSearchResults.AllowColumnReorder = true;
            this.lvwSearchResults.Columns.AddRange(
                new System.Windows.Forms.ColumnHeader[] {
                    this.colResourceName,
                    this.colResourceType,
                    this.colResourceSource,
                    this.colResourceContainer,
                    this.colResourceSize,
                    this.colResourceLocation});
            this.lvwSearchResults.ContextMenuStrip = this.cmsSearchResults;
            this.lvwSearchResults.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwSearchResults.FullRowSelect = true;
            this.lvwSearchResults.GridLines = false;
            this.lvwSearchResults.HideSelection = false;
            this.lvwSearchResults.Location = new System.Drawing.Point(0, 0);
            this.lvwSearchResults.MultiSelect = true;
            this.lvwSearchResults.Name = "lvwSearchResults";
            this.lvwSearchResults.ShowItemToolTips = true;
            this.lvwSearchResults.Size = new System.Drawing.Size(758, 188);
            this.lvwSearchResults.TabIndex = 0;
            this.lvwSearchResults.UseCompatibleStateImageBehavior = false;
            this.lvwSearchResults.View = System.Windows.Forms.View.Details;
            //
            // colResourceName
            //
            this.colResourceName.Text = "Resource Name";
            this.colResourceName.Width = 175;
            //
            // colResourceType
            //
            this.colResourceType.Text = "Type";
            this.colResourceType.Width = 65;
            //
            // colResourceSource
            //
            this.colResourceSource.Text = "Source";
            this.colResourceSource.Width = 140;
            //
            // colResourceContainer
            //
            this.colResourceContainer.Text = "Container";
            this.colResourceContainer.Width = 170;
            //
            // colResourceSize
            //
            this.colResourceSize.Text = "Size";
            this.colResourceSize.TextAlign =
                System.Windows.Forms.HorizontalAlignment.Right;
            this.colResourceSize.Width = 80;
            //
            // colResourceLocation
            //
            this.colResourceLocation.Text = "Location";
            this.colResourceLocation.Width = 280;
            //
            // pnlResourceDetails
            //
            this.pnlResourceDetails.BackColor = System.Drawing.SystemColors.Window;
            this.pnlResourceDetails.BorderStyle =
                System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlResourceDetails.Controls.Add(this.rtbResourceDetails);
            this.pnlResourceDetails.Controls.Add(this.lblResourceDetails);
            this.pnlResourceDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlResourceDetails.Location = new System.Drawing.Point(0, 0);
            this.pnlResourceDetails.Name = "pnlResourceDetails";
            this.pnlResourceDetails.Size = new System.Drawing.Size(758, 192);
            this.pnlResourceDetails.TabIndex = 0;
            //
            // lblResourceDetails
            //
            this.lblResourceDetails.BackColor =
                System.Drawing.SystemColors.ControlLight;
            this.lblResourceDetails.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblResourceDetails.Font = new System.Drawing.Font(
                "Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblResourceDetails.Location = new System.Drawing.Point(0, 0);
            this.lblResourceDetails.Name = "lblResourceDetails";
            this.lblResourceDetails.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lblResourceDetails.Size = new System.Drawing.Size(756, 22);
            this.lblResourceDetails.TabIndex = 0;
            this.lblResourceDetails.Text = "Resource Details";
            this.lblResourceDetails.TextAlign =
                System.Drawing.ContentAlignment.MiddleLeft;
            //
            // rtbResourceDetails
            //
            this.rtbResourceDetails.BackColor =
                System.Drawing.SystemColors.Window;
            this.rtbResourceDetails.BorderStyle =
                System.Windows.Forms.BorderStyle.None;
            this.rtbResourceDetails.DetectUrls = false;
            this.rtbResourceDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbResourceDetails.Font = new System.Drawing.Font("Consolas", 9F);
            this.rtbResourceDetails.Location = new System.Drawing.Point(0, 22);
            this.rtbResourceDetails.Name = "rtbResourceDetails";
            this.rtbResourceDetails.ReadOnly = true;
            this.rtbResourceDetails.ScrollBars =
                System.Windows.Forms.RichTextBoxScrollBars.Both;
            this.rtbResourceDetails.Size = new System.Drawing.Size(756, 168);
            this.rtbResourceDetails.TabIndex = 1;
            this.rtbResourceDetails.Text =
                "Select a resource to view its details.";
            this.rtbResourceDetails.WordWrap = false;
            //
            // lblSeparator
            //
            this.lblSeparator.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.lblSeparator.BorderStyle =
                System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblSeparator.Location = new System.Drawing.Point(12, 714);
            this.lblSeparator.Name = "lblSeparator";
            this.lblSeparator.Size = new System.Drawing.Size(976, 2);
            this.lblSeparator.TabIndex = 3;
            //
            // lblSearchStatus
            //
            this.lblSearchStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left));
            this.lblSearchStatus.AutoEllipsis = true;
            this.lblSearchStatus.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblSearchStatus.Location = new System.Drawing.Point(12, 725);
            this.lblSearchStatus.Name = "lblSearchStatus";
            this.lblSearchStatus.Size = new System.Drawing.Size(290, 15);
            this.lblSearchStatus.TabIndex = 4;
            this.lblSearchStatus.Text = "Ready to search.";
            //
            // lblResourceCount
            //
            this.lblResourceCount.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Right));
            this.lblResourceCount.AutoSize = true;
            this.lblResourceCount.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblResourceCount.Location = new System.Drawing.Point(820, 725);
            this.lblResourceCount.Name = "lblResourceCount";
            this.lblResourceCount.TabIndex = 5;
            this.lblResourceCount.Text =
                "Resources found: 0 | Selected: 0";
            //
            // prgSearch
            //
            this.prgSearch.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left));
            this.prgSearch.Location = new System.Drawing.Point(12, 748);
            this.prgSearch.Name = "prgSearch";
            this.prgSearch.Size = new System.Drawing.Size(290, 13);
            this.prgSearch.Style =
                System.Windows.Forms.ProgressBarStyle.Continuous;
            this.prgSearch.TabIndex = 6;
            //
            // btnOpenResource
            //
            this.btnOpenResource.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Right));
            this.btnOpenResource.Location = new System.Drawing.Point(432, 742);
            this.btnOpenResource.Name = "btnOpenResource";
            this.btnOpenResource.Size = new System.Drawing.Size(136, 28);
            this.btnOpenResource.TabIndex = 7;
            this.btnOpenResource.Text = "Open Resource";
            this.btnOpenResource.UseVisualStyleBackColor = true;
            //
            // btnExtractSelected
            //
            this.btnExtractSelected.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Right));
            this.btnExtractSelected.Location = new System.Drawing.Point(572, 742);
            this.btnExtractSelected.Name = "btnExtractSelected";
            this.btnExtractSelected.Size = new System.Drawing.Size(136, 28);
            this.btnExtractSelected.TabIndex = 8;
            this.btnExtractSelected.Text = "Extract Selected";
            this.btnExtractSelected.UseVisualStyleBackColor = true;
            //
            // btnExportResults
            //
            this.btnExportResults.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Right));
            this.btnExportResults.Location = new System.Drawing.Point(712, 742);
            this.btnExportResults.Name = "btnExportResults";
            this.btnExportResults.Size = new System.Drawing.Size(136, 28);
            this.btnExportResults.TabIndex = 9;
            this.btnExportResults.Text = "Export Results";
            this.btnExportResults.UseVisualStyleBackColor = true;
            //
            // btnClose
            //
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Right));
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.Location = new System.Drawing.Point(852, 742);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(136, 28);
            this.btnClose.TabIndex = 10;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            //
            // cmsSearchResults
            //
            this.cmsSearchResults.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[] {
                    this.mnuResultOpen,
                    this.mnuResultOpenReadOnly,
                    this.mnuResultSeparator1,
                    this.mnuResultExtract,
                    this.mnuResultAddToProject,
                    this.mnuResultSeparator2,
                    this.mnuResultOpenLocation,
                    this.mnuResultCopyName,
                    this.mnuResultCopyPath,
                    this.mnuResultCopyDetails,
                    this.mnuResultSeparator3,
                    this.mnuResultSelectAll,
                    this.mnuResultProperties});
            this.cmsSearchResults.Name = "cmsSearchResults";
            this.cmsSearchResults.Size = new System.Drawing.Size(221, 236);
            //
            // mnuResultOpen
            //
            this.mnuResultOpen.Name = "mnuResultOpen";
            this.mnuResultOpen.Size = new System.Drawing.Size(220, 22);
            this.mnuResultOpen.Text = "Open Resource";
            //
            // mnuResultOpenReadOnly
            //
            this.mnuResultOpenReadOnly.Name = "mnuResultOpenReadOnly";
            this.mnuResultOpenReadOnly.Size = new System.Drawing.Size(220, 22);
            this.mnuResultOpenReadOnly.Text = "Open in Read-Only Mode";
            //
            // mnuResultSeparator1
            //
            this.mnuResultSeparator1.Name = "mnuResultSeparator1";
            this.mnuResultSeparator1.Size = new System.Drawing.Size(217, 6);
            //
            // mnuResultExtract
            //
            this.mnuResultExtract.Name = "mnuResultExtract";
            this.mnuResultExtract.Size = new System.Drawing.Size(220, 22);
            this.mnuResultExtract.Text = "Extract Selected...";
            //
            // mnuResultAddToProject
            //
            this.mnuResultAddToProject.Name = "mnuResultAddToProject";
            this.mnuResultAddToProject.Size = new System.Drawing.Size(220, 22);
            this.mnuResultAddToProject.Text = "Add to Current Project";
            //
            // mnuResultSeparator2
            //
            this.mnuResultSeparator2.Name = "mnuResultSeparator2";
            this.mnuResultSeparator2.Size = new System.Drawing.Size(217, 6);
            //
            // mnuResultOpenLocation
            //
            this.mnuResultOpenLocation.Name = "mnuResultOpenLocation";
            this.mnuResultOpenLocation.Size = new System.Drawing.Size(220, 22);
            this.mnuResultOpenLocation.Text = "Open Resource Location";
            //
            // mnuResultCopyName
            //
            this.mnuResultCopyName.Name = "mnuResultCopyName";
            this.mnuResultCopyName.Size = new System.Drawing.Size(220, 22);
            this.mnuResultCopyName.Text = "Copy Resource Name";
            //
            // mnuResultCopyPath
            //
            this.mnuResultCopyPath.Name = "mnuResultCopyPath";
            this.mnuResultCopyPath.Size = new System.Drawing.Size(220, 22);
            this.mnuResultCopyPath.Text = "Copy Resource Path";
            //
            // mnuResultCopyDetails
            //
            this.mnuResultCopyDetails.Name = "mnuResultCopyDetails";
            this.mnuResultCopyDetails.Size = new System.Drawing.Size(220, 22);
            this.mnuResultCopyDetails.Text = "Copy Resource Details";
            //
            // mnuResultSeparator3
            //
            this.mnuResultSeparator3.Name = "mnuResultSeparator3";
            this.mnuResultSeparator3.Size = new System.Drawing.Size(217, 6);
            //
            // mnuResultSelectAll
            //
            this.mnuResultSelectAll.Name = "mnuResultSelectAll";
            this.mnuResultSelectAll.Size = new System.Drawing.Size(220, 22);
            this.mnuResultSelectAll.Text = "Select All";
            //
            // mnuResultProperties
            //
            this.mnuResultProperties.Name = "mnuResultProperties";
            this.mnuResultProperties.Size = new System.Drawing.Size(220, 22);
            this.mnuResultProperties.Text = "Properties";
            //
            // fbdExtractionDirectory
            //
            this.fbdExtractionDirectory.Description =
                "Select a destination directory for the extracted resources.";
            this.fbdExtractionDirectory.ShowNewFolderButton = true;
            //
            // sfdSearchResults
            //
            this.sfdSearchResults.AddExtension = true;
            this.sfdSearchResults.CheckPathExists = true;
            this.sfdSearchResults.DefaultExt = "csv";
            this.sfdSearchResults.FileName = "OdysseyResourceSearchResults";
            this.sfdSearchResults.Filter =
                "CSV Files (*.csv)|*.csv|" +
                "XML Files (*.xml)|*.xml|" +
                "Text Files (*.txt)|*.txt";
            this.sfdSearchResults.OverwritePrompt = true;
            this.sfdSearchResults.RestoreDirectory = true;
            this.sfdSearchResults.Title = "Export Resource Search Results";
            this.sfdSearchResults.ValidateNames = true;
            //
            // erpSearch
            //
            this.erpSearch.BlinkStyle =
                System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.erpSearch.ContainerControl = this;
            //
            // ttpSearch
            //
            this.ttpSearch.AutoPopDelay = 5000;
            this.ttpSearch.InitialDelay = 500;
            this.ttpSearch.ReshowDelay = 100;
            this.ttpSearch.ShowAlways = true;
            this.ttpSearch.SetToolTip(
                this.cboResourceName,
                "Enter a resource reference, filename or search pattern.");
            this.ttpSearch.SetToolTip(
                this.cboGameInstallation,
                "Select the registered game installation or project to search.");
            this.ttpSearch.SetToolTip(
                this.cboResourceType,
                "Restrict the search to a particular resource type.");
            this.ttpSearch.SetToolTip(
                this.chkMatchCase,
                "Perform case-sensitive resource name matching.");
            this.ttpSearch.SetToolTip(
                this.chkExactName,
                "Match the complete resource name.");
            this.ttpSearch.SetToolTip(
                this.chkUseWildcards,
                "Enable wildcard matching using * and ? characters.");
            this.ttpSearch.SetToolTip(
                this.chkRegularExpression,
                "Interpret the search pattern as a regular expression.");
            this.ttpSearch.SetToolTip(
                this.chkIncludeDuplicates,
                "Include resources with matching names from different sources.");
            this.ttpSearch.SetToolTip(
                this.chkSearchSubdirectories,
                "Search recursively within supported filesystem directories.");
            this.ttpSearch.SetToolTip(
                this.clbResourceSources,
                "Select the resource containers and directories to search.");
            this.ttpSearch.SetToolTip(
                this.btnSelectAllSources,
                "Enable all available resource sources.");
            this.ttpSearch.SetToolTip(
                this.btnClearSources,
                "Clear all selected resource sources.");
            this.ttpSearch.SetToolTip(
                this.btnSearch,
                "Begin searching the selected resource sources.");
            this.ttpSearch.SetToolTip(
                this.btnStopSearch,
                "Request cancellation of the current search operation.");
            this.ttpSearch.SetToolTip(
                this.lvwSearchResults,
                "Select resources to inspect, open or extract.");
            this.ttpSearch.SetToolTip(
                this.btnOpenResource,
                "Open the selected resource in its associated editor.");
            this.ttpSearch.SetToolTip(
                this.btnExtractSelected,
                "Extract selected resources to a destination directory.");
            this.ttpSearch.SetToolTip(
                this.btnExportResults,
                "Export the search results to a supported report format.");
            //
            // bgwResourceSearch
            //
            this.bgwResourceSearch.WorkerReportsProgress = true;
            this.bgwResourceSearch.WorkerSupportsCancellation = true;
            //
            // OdysseySearchResourcesForm
            //
            this.AcceptButton = this.btnSearch;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(1000, 780);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnExportResults);
            this.Controls.Add(this.btnExtractSelected);
            this.Controls.Add(this.btnOpenResource);
            this.Controls.Add(this.prgSearch);
            this.Controls.Add(this.lblResourceCount);
            this.Controls.Add(this.lblSearchStatus);
            this.Controls.Add(this.lblSeparator);
            this.Controls.Add(this.spcSearchWorkspace);
            this.Controls.Add(this.grpSearchCriteria);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle =
                System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(900, 700);
            this.Name = "OdysseySearchResourcesForm";
            this.ShowInTaskbar = false;
            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Odyssey Desktop - Search Resources";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpSearchCriteria.ResumeLayout(false);
            this.grpSearchCriteria.PerformLayout();
            this.spcSearchWorkspace.Panel1.ResumeLayout(false);
            this.spcSearchWorkspace.Panel1.PerformLayout();
            this.spcSearchWorkspace.Panel2.ResumeLayout(false);
            this.spcSearchWorkspace.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcSearchWorkspace)).EndInit();
            this.spcSearchWorkspace.ResumeLayout(false);
            this.spcSearchResults.Panel1.ResumeLayout(false);
            this.spcSearchResults.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcSearchResults)).EndInit();
            this.spcSearchResults.ResumeLayout(false);
            this.pnlResourceDetails.ResumeLayout(false);
            this.cmsSearchResults.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.erpSearch)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblFormTitle;
        private System.Windows.Forms.Label lblFormDescription;
        private System.Windows.Forms.GroupBox grpSearchCriteria;
        private System.Windows.Forms.Label lblResourceName;
        private System.Windows.Forms.ComboBox cboResourceName;
        private System.Windows.Forms.Label lblGameInstallation;
        private System.Windows.Forms.ComboBox cboGameInstallation;
        private System.Windows.Forms.Label lblResourceType;
        private System.Windows.Forms.ComboBox cboResourceType;
        private System.Windows.Forms.CheckBox chkMatchCase;
        private System.Windows.Forms.CheckBox chkExactName;
        private System.Windows.Forms.CheckBox chkUseWildcards;
        private System.Windows.Forms.CheckBox chkRegularExpression;
        private System.Windows.Forms.CheckBox chkIncludeDuplicates;
        private System.Windows.Forms.CheckBox chkSearchSubdirectories;
        private System.Windows.Forms.Label lblSearchDescription;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnStopSearch;
        private System.Windows.Forms.SplitContainer spcSearchWorkspace;
        private System.Windows.Forms.Label lblResourceSources;
        private System.Windows.Forms.CheckedListBox clbResourceSources;
        private System.Windows.Forms.Button btnSelectAllSources;
        private System.Windows.Forms.Button btnClearSources;
        private System.Windows.Forms.Label lblSearchResults;
        private System.Windows.Forms.SplitContainer spcSearchResults;
        private System.Windows.Forms.ListView lvwSearchResults;
        private System.Windows.Forms.ColumnHeader colResourceName;
        private System.Windows.Forms.ColumnHeader colResourceType;
        private System.Windows.Forms.ColumnHeader colResourceSource;
        private System.Windows.Forms.ColumnHeader colResourceContainer;
        private System.Windows.Forms.ColumnHeader colResourceSize;
        private System.Windows.Forms.ColumnHeader colResourceLocation;
        private System.Windows.Forms.Panel pnlResourceDetails;
        private System.Windows.Forms.Label lblResourceDetails;
        private System.Windows.Forms.RichTextBox rtbResourceDetails;
        private System.Windows.Forms.Label lblSeparator;
        private System.Windows.Forms.Label lblSearchStatus;
        private System.Windows.Forms.Label lblResourceCount;
        private System.Windows.Forms.ProgressBar prgSearch;
        private System.Windows.Forms.Button btnOpenResource;
        private System.Windows.Forms.Button btnExtractSelected;
        private System.Windows.Forms.Button btnExportResults;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.ContextMenuStrip cmsSearchResults;
        private System.Windows.Forms.ToolStripMenuItem mnuResultOpen;
        private System.Windows.Forms.ToolStripMenuItem mnuResultOpenReadOnly;
        private System.Windows.Forms.ToolStripSeparator mnuResultSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuResultExtract;
        private System.Windows.Forms.ToolStripMenuItem mnuResultAddToProject;
        private System.Windows.Forms.ToolStripSeparator mnuResultSeparator2;
        private System.Windows.Forms.ToolStripMenuItem mnuResultOpenLocation;
        private System.Windows.Forms.ToolStripMenuItem mnuResultCopyName;
        private System.Windows.Forms.ToolStripMenuItem mnuResultCopyPath;
        private System.Windows.Forms.ToolStripMenuItem mnuResultCopyDetails;
        private System.Windows.Forms.ToolStripSeparator mnuResultSeparator3;
        private System.Windows.Forms.ToolStripMenuItem mnuResultSelectAll;
        private System.Windows.Forms.ToolStripMenuItem mnuResultProperties;
        private System.Windows.Forms.FolderBrowserDialog fbdExtractionDirectory;
        private System.Windows.Forms.SaveFileDialog sfdSearchResults;
        private System.Windows.Forms.ErrorProvider erpSearch;
        private System.Windows.Forms.ToolTip ttpSearch;
        private System.ComponentModel.BackgroundWorker bgwResourceSearch;
    }
}
