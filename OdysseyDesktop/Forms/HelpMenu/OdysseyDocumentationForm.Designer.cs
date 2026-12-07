namespace OdysseyDesktop.Forms.HelpMenu
{
    partial class OdysseyDocumentationForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">
        /// true if managed resources should be disposed; otherwise, false.
        /// </param>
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
            System.Windows.Forms.TreeNode treeNode1 = new System.Windows.Forms.TreeNode("Getting Started");
            System.Windows.Forms.TreeNode treeNode2 = new System.Windows.Forms.TreeNode("Odyssey Desktop");
            System.Windows.Forms.TreeNode treeNode3 = new System.Windows.Forms.TreeNode("Game Configuration");
            System.Windows.Forms.TreeNode treeNode4 = new System.Windows.Forms.TreeNode("Project Management");
            System.Windows.Forms.TreeNode treeNode5 = new System.Windows.Forms.TreeNode("Resource Management");
            System.Windows.Forms.TreeNode treeNode6 = new System.Windows.Forms.TreeNode("Resource Editors");
            System.Windows.Forms.TreeNode treeNode7 = new System.Windows.Forms.TreeNode("Resource File Formats");
            System.Windows.Forms.TreeNode treeNode8 = new System.Windows.Forms.TreeNode("Archive Management");
            System.Windows.Forms.TreeNode treeNode9 = new System.Windows.Forms.TreeNode("NWScript Development");
            System.Windows.Forms.TreeNode treeNode10 = new System.Windows.Forms.TreeNode("Models and Geometry");
            System.Windows.Forms.TreeNode treeNode11 = new System.Windows.Forms.TreeNode("Textures and Materials");
            System.Windows.Forms.TreeNode treeNode12 = new System.Windows.Forms.TreeNode("Walkmesh Development");
            System.Windows.Forms.TreeNode treeNode13 = new System.Windows.Forms.TreeNode("Developer Terminal");
            System.Windows.Forms.TreeNode treeNode14 = new System.Windows.Forms.TreeNode("Unreal Engine Integration");
            System.Windows.Forms.TreeNode treeNode15 = new System.Windows.Forms.TreeNode("MCP Integration");
            System.Windows.Forms.TreeNode treeNode16 = new System.Windows.Forms.TreeNode("Tutorials and Examples");
            System.Windows.Forms.TreeNode treeNode17 = new System.Windows.Forms.TreeNode("Troubleshooting");
            System.Windows.Forms.TreeNode treeNode18 = new System.Windows.Forms.TreeNode("Frequently Asked Questions");
            System.Windows.Forms.TreeNode treeNode19 = new System.Windows.Forms.TreeNode("Odyssey Documentation", new System.Windows.Forms.TreeNode[] {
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
            treeNode13,
            treeNode14,
            treeNode15,
            treeNode16,
            treeNode17,
            treeNode18});
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OdysseyDocumentationForm));
            this.fbdDocumentationFolder = new System.Windows.Forms.FolderBrowserDialog();
            this.sfdDocumentationTopic = new System.Windows.Forms.SaveFileDialog();
            this.prdDocumentation = new System.Windows.Forms.PrintDialog();
            this.pdcDocumentation = new System.Drawing.Printing.PrintDocument();
            this.bgwDocumentation = new System.ComponentModel.BackgroundWorker();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.tlsDocumentation = new System.Windows.Forms.ToolStrip();
            this.tsbBack = new System.Windows.Forms.ToolStripButton();
            this.tsbForward = new System.Windows.Forms.ToolStripButton();
            this.tsbHome = new System.Windows.Forms.ToolStripButton();
            this.tsbRefresh = new System.Windows.Forms.ToolStripButton();
            this.tlsSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbPrint = new System.Windows.Forms.ToolStripButton();
            this.tsbCopy = new System.Windows.Forms.ToolStripButton();
            this.tsbSaveTopic = new System.Windows.Forms.ToolStripButton();
            this.tlsSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbBookmark = new System.Windows.Forms.ToolStripButton();
            this.tsbOpenOnline = new System.Windows.Forms.ToolStripButton();
            this.tlsSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbFindInTopic = new System.Windows.Forms.ToolStripButton();
            this.pnlSearch = new System.Windows.Forms.Panel();
            this.lblDocumentationSource = new System.Windows.Forms.Label();
            this.cboDocumentationSource = new System.Windows.Forms.ComboBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.cboSearch = new System.Windows.Forms.ComboBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.spcDocumentation = new System.Windows.Forms.SplitContainer();
            this.tabNavigation = new System.Windows.Forms.TabControl();
            this.tpgContents = new System.Windows.Forms.TabPage();
            this.tvwContents = new System.Windows.Forms.TreeView();
            this.cmsContents = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuContentsOpen = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuContentsBookmark = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuContentsSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuContentsExpand = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuContentsCollapse = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuContentsSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuContentsCopyTopic = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuContentsProperties = new System.Windows.Forms.ToolStripMenuItem();
            this.tlsContents = new System.Windows.Forms.ToolStrip();
            this.tsbExpandAll = new System.Windows.Forms.ToolStripButton();
            this.tsbCollapseAll = new System.Windows.Forms.ToolStripButton();
            this.tsbSynchroniseContents = new System.Windows.Forms.ToolStripButton();
            this.tpgIndex = new System.Windows.Forms.TabPage();
            this.lvwIndex = new System.Windows.Forms.ListView();
            this.colIndexKeyword = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colIndexTopic = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.pnlIndexFilter = new System.Windows.Forms.Panel();
            this.lblIndexFilter = new System.Windows.Forms.Label();
            this.txtIndexFilter = new System.Windows.Forms.TextBox();
            this.tpgSearch = new System.Windows.Forms.TabPage();
            this.lvwSearchResults = new System.Windows.Forms.ListView();
            this.colSearchTopic = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colSearchCategory = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colSearchRelevance = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lblSearchResults = new System.Windows.Forms.Label();
            this.pnlSearchOptions = new System.Windows.Forms.Panel();
            this.chkMatchCase = new System.Windows.Forms.CheckBox();
            this.chkWholeWords = new System.Windows.Forms.CheckBox();
            this.chkSearchTitlesOnly = new System.Windows.Forms.CheckBox();
            this.tpgBookmarks = new System.Windows.Forms.TabPage();
            this.lvwBookmarks = new System.Windows.Forms.ListView();
            this.colBookmarkName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colBookmarkCategory = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cmsBookmarks = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuBookmarkOpen = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBookmarkRename = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBookmarkRemove = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBookmarkSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuBookmarkCopyTopic = new System.Windows.Forms.ToolStripMenuItem();
            this.tlsBookmarks = new System.Windows.Forms.ToolStrip();
            this.tsbAddBookmark = new System.Windows.Forms.ToolStripButton();
            this.tsbRemoveBookmark = new System.Windows.Forms.ToolStripButton();
            this.tsbClearBookmarks = new System.Windows.Forms.ToolStripButton();
            this.pnlViewer = new System.Windows.Forms.Panel();
            this.rtbDocumentation = new System.Windows.Forms.RichTextBox();
            this.cmsDocumentation = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuDocumentationCopy = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDocumentationSelectAll = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDocumentationSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuDocumentationFind = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDocumentationBookmark = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDocumentationSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuDocumentationPrint = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDocumentationSave = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDocumentationOpenOnline = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlTopicFooter = new System.Windows.Forms.Panel();
            this.lblTopicInformation = new System.Windows.Forms.Label();
            this.lblZoom = new System.Windows.Forms.Label();
            this.cboZoom = new System.Windows.Forms.ComboBox();
            this.btnPreviousTopic = new System.Windows.Forms.Button();
            this.btnNextTopic = new System.Windows.Forms.Button();
            this.pnlTopicHeader = new System.Windows.Forms.Panel();
            this.lblTopicPath = new System.Windows.Forms.Label();
            this.lblSeparator = new System.Windows.Forms.Label();
            this.btnDocumentationFolder = new System.Windows.Forms.Button();
            this.btnCheckForUpdates = new System.Windows.Forms.Button();
            this.btnReportIssue = new System.Windows.Forms.Button();
            this.btnCancelOperation = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.stsDocumentation = new System.Windows.Forms.StatusStrip();
            this.stlStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlTopicCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlDocumentationVersion = new System.Windows.Forms.ToolStripStatusLabel();
            this.stpDocumentationProgress = new System.Windows.Forms.ToolStripProgressBar();
            this.pvdDocumentation = new System.Windows.Forms.PrintPreviewDialog();
            this.ttpDocumentation = new System.Windows.Forms.ToolTip(this.components);
            this.pnlHeader.SuspendLayout();
            this.tlsDocumentation.SuspendLayout();
            this.pnlSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcDocumentation)).BeginInit();
            this.spcDocumentation.Panel1.SuspendLayout();
            this.spcDocumentation.Panel2.SuspendLayout();
            this.spcDocumentation.SuspendLayout();
            this.tabNavigation.SuspendLayout();
            this.tpgContents.SuspendLayout();
            this.cmsContents.SuspendLayout();
            this.tlsContents.SuspendLayout();
            this.tpgIndex.SuspendLayout();
            this.pnlIndexFilter.SuspendLayout();
            this.tpgSearch.SuspendLayout();
            this.pnlSearchOptions.SuspendLayout();
            this.tpgBookmarks.SuspendLayout();
            this.cmsBookmarks.SuspendLayout();
            this.tlsBookmarks.SuspendLayout();
            this.pnlViewer.SuspendLayout();
            this.cmsDocumentation.SuspendLayout();
            this.pnlTopicFooter.SuspendLayout();
            this.pnlTopicHeader.SuspendLayout();
            this.stsDocumentation.SuspendLayout();
            this.SuspendLayout();
            // 
            // fbdDocumentationFolder
            // 
            this.fbdDocumentationFolder.Description = "Select the Odyssey documentation directory.";
            // 
            // sfdDocumentationTopic
            // 
            this.sfdDocumentationTopic.DefaultExt = "rtf";
            this.sfdDocumentationTopic.Filter = "Rich Text Documents (*.rtf)|*.rtf|Text Documents (*.txt)|*.txt|Markdown Documents" +
    " (*.md)|*.md|All Files (*.*)|*.*";
            this.sfdDocumentationTopic.RestoreDirectory = true;
            this.sfdDocumentationTopic.Title = "Save Documentation Topic";
            // 
            // prdDocumentation
            // 
            this.prdDocumentation.AllowSomePages = true;
            this.prdDocumentation.Document = this.pdcDocumentation;
            this.prdDocumentation.UseEXDialog = true;
            // 
            // pdcDocumentation
            // 
            this.pdcDocumentation.DocumentName = "Odyssey Documentation";
            // 
            // bgwDocumentation
            // 
            this.bgwDocumentation.WorkerReportsProgress = true;
            this.bgwDocumentation.WorkerSupportsCancellation = true;
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblDescription);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1100, 72);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(52)))), ((int)(((byte)(75)))));
            this.lblTitle.Location = new System.Drawing.Point(12, 8);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(341, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Odyssey Documentation Centre";
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblDescription.Location = new System.Drawing.Point(15, 45);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(426, 13);
            this.lblDescription.TabIndex = 1;
            this.lblDescription.Text = "User guides, technical documentation, resource specifications and development tut" +
    "orials.";
            // 
            // tlsDocumentation
            // 
            this.tlsDocumentation.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tlsDocumentation.AutoSize = false;
            this.tlsDocumentation.Dock = System.Windows.Forms.DockStyle.None;
            this.tlsDocumentation.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsDocumentation.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbBack,
            this.tsbForward,
            this.tsbHome,
            this.tsbRefresh,
            this.tlsSeparator1,
            this.tsbPrint,
            this.tsbCopy,
            this.tsbSaveTopic,
            this.tlsSeparator2,
            this.tsbBookmark,
            this.tsbOpenOnline,
            this.tlsSeparator3,
            this.tsbFindInTopic});
            this.tlsDocumentation.Location = new System.Drawing.Point(0, 72);
            this.tlsDocumentation.Name = "tlsDocumentation";
            this.tlsDocumentation.Size = new System.Drawing.Size(1100, 28);
            this.tlsDocumentation.TabIndex = 1;
            // 
            // tsbBack
            // 
            this.tsbBack.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbBack.Enabled = false;
            this.tsbBack.Name = "tsbBack";
            this.tsbBack.Size = new System.Drawing.Size(36, 25);
            this.tsbBack.Text = "Back";
            this.tsbBack.ToolTipText = "Return to the previously viewed topic.";
            // 
            // tsbForward
            // 
            this.tsbForward.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbForward.Enabled = false;
            this.tsbForward.Name = "tsbForward";
            this.tsbForward.Size = new System.Drawing.Size(54, 25);
            this.tsbForward.Text = "Forward";
            this.tsbForward.ToolTipText = "Navigate forward through documentation history.";
            // 
            // tsbHome
            // 
            this.tsbHome.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbHome.Name = "tsbHome";
            this.tsbHome.Size = new System.Drawing.Size(44, 25);
            this.tsbHome.Text = "Home";
            // 
            // tsbRefresh
            // 
            this.tsbRefresh.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRefresh.Name = "tsbRefresh";
            this.tsbRefresh.Size = new System.Drawing.Size(50, 25);
            this.tsbRefresh.Text = "Refresh";
            // 
            // tlsSeparator1
            // 
            this.tlsSeparator1.Name = "tlsSeparator1";
            this.tlsSeparator1.Size = new System.Drawing.Size(6, 28);
            // 
            // tsbPrint
            // 
            this.tsbPrint.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbPrint.Name = "tsbPrint";
            this.tsbPrint.Size = new System.Drawing.Size(36, 25);
            this.tsbPrint.Text = "Print";
            // 
            // tsbCopy
            // 
            this.tsbCopy.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbCopy.Name = "tsbCopy";
            this.tsbCopy.Size = new System.Drawing.Size(39, 25);
            this.tsbCopy.Text = "Copy";
            // 
            // tsbSaveTopic
            // 
            this.tsbSaveTopic.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbSaveTopic.Name = "tsbSaveTopic";
            this.tsbSaveTopic.Size = new System.Drawing.Size(66, 25);
            this.tsbSaveTopic.Text = "Save Topic";
            // 
            // tlsSeparator2
            // 
            this.tlsSeparator2.Name = "tlsSeparator2";
            this.tlsSeparator2.Size = new System.Drawing.Size(6, 28);
            // 
            // tsbBookmark
            // 
            this.tsbBookmark.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbBookmark.Name = "tsbBookmark";
            this.tsbBookmark.Size = new System.Drawing.Size(65, 25);
            this.tsbBookmark.Text = "Bookmark";
            // 
            // tsbOpenOnline
            // 
            this.tsbOpenOnline.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbOpenOnline.Name = "tsbOpenOnline";
            this.tsbOpenOnline.Size = new System.Drawing.Size(78, 25);
            this.tsbOpenOnline.Text = "Open Online";
            // 
            // tlsSeparator3
            // 
            this.tlsSeparator3.Name = "tlsSeparator3";
            this.tlsSeparator3.Size = new System.Drawing.Size(6, 28);
            // 
            // tsbFindInTopic
            // 
            this.tsbFindInTopic.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbFindInTopic.Name = "tsbFindInTopic";
            this.tsbFindInTopic.Size = new System.Drawing.Size(78, 25);
            this.tsbFindInTopic.Text = "Find in Topic";
            // 
            // pnlSearch
            // 
            this.pnlSearch.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlSearch.Controls.Add(this.lblDocumentationSource);
            this.pnlSearch.Controls.Add(this.cboDocumentationSource);
            this.pnlSearch.Controls.Add(this.lblSearch);
            this.pnlSearch.Controls.Add(this.cboSearch);
            this.pnlSearch.Controls.Add(this.btnSearch);
            this.pnlSearch.Location = new System.Drawing.Point(12, 108);
            this.pnlSearch.Name = "pnlSearch";
            this.pnlSearch.Size = new System.Drawing.Size(1076, 34);
            this.pnlSearch.TabIndex = 2;
            // 
            // lblDocumentationSource
            // 
            this.lblDocumentationSource.AutoSize = true;
            this.lblDocumentationSource.Location = new System.Drawing.Point(0, 10);
            this.lblDocumentationSource.Name = "lblDocumentationSource";
            this.lblDocumentationSource.Size = new System.Drawing.Size(44, 13);
            this.lblDocumentationSource.TabIndex = 0;
            this.lblDocumentationSource.Text = "Source:";
            // 
            // cboDocumentationSource
            // 
            this.cboDocumentationSource.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDocumentationSource.FormattingEnabled = true;
            this.cboDocumentationSource.Items.AddRange(new object[] {
            "Local Documentation",
            "Online Documentation",
            "All Documentation Sources"});
            this.cboDocumentationSource.Location = new System.Drawing.Point(50, 6);
            this.cboDocumentationSource.Name = "cboDocumentationSource";
            this.cboDocumentationSource.Size = new System.Drawing.Size(220, 21);
            this.cboDocumentationSource.TabIndex = 1;
            this.ttpDocumentation.SetToolTip(this.cboDocumentationSource, "Select the documentation source to browse.");
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(284, 10);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(44, 13);
            this.lblSearch.TabIndex = 2;
            this.lblSearch.Text = "Search:";
            // 
            // cboSearch
            // 
            this.cboSearch.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboSearch.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cboSearch.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cboSearch.FormattingEnabled = true;
            this.cboSearch.Location = new System.Drawing.Point(334, 6);
            this.cboSearch.Name = "cboSearch";
            this.cboSearch.Size = new System.Drawing.Size(630, 21);
            this.cboSearch.TabIndex = 3;
            this.ttpDocumentation.SetToolTip(this.cboSearch, "Enter a keyword, subject or documentation topic.");
            // 
            // btnSearch
            // 
            this.btnSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSearch.Location = new System.Drawing.Point(972, 4);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(104, 25);
            this.btnSearch.TabIndex = 4;
            this.btnSearch.Text = "Search";
            this.ttpDocumentation.SetToolTip(this.btnSearch, "Search the selected documentation sources.");
            this.btnSearch.UseVisualStyleBackColor = true;
            // 
            // spcDocumentation
            // 
            this.spcDocumentation.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.spcDocumentation.Location = new System.Drawing.Point(12, 150);
            this.spcDocumentation.Name = "spcDocumentation";
            // 
            // spcDocumentation.Panel1
            // 
            this.spcDocumentation.Panel1.Controls.Add(this.tabNavigation);
            this.spcDocumentation.Panel1MinSize = 200;
            // 
            // spcDocumentation.Panel2
            // 
            this.spcDocumentation.Panel2.Controls.Add(this.pnlViewer);
            this.spcDocumentation.Panel2MinSize = 350;
            this.spcDocumentation.Size = new System.Drawing.Size(1076, 516);
            this.spcDocumentation.SplitterDistance = 290;
            this.spcDocumentation.SplitterWidth = 6;
            this.spcDocumentation.TabIndex = 3;
            // 
            // tabNavigation
            // 
            this.tabNavigation.Controls.Add(this.tpgContents);
            this.tabNavigation.Controls.Add(this.tpgIndex);
            this.tabNavigation.Controls.Add(this.tpgSearch);
            this.tabNavigation.Controls.Add(this.tpgBookmarks);
            this.tabNavigation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabNavigation.Location = new System.Drawing.Point(0, 0);
            this.tabNavigation.Name = "tabNavigation";
            this.tabNavigation.SelectedIndex = 0;
            this.tabNavigation.Size = new System.Drawing.Size(290, 516);
            this.tabNavigation.TabIndex = 0;
            // 
            // tpgContents
            // 
            this.tpgContents.Controls.Add(this.tvwContents);
            this.tpgContents.Controls.Add(this.tlsContents);
            this.tpgContents.Location = new System.Drawing.Point(4, 22);
            this.tpgContents.Name = "tpgContents";
            this.tpgContents.Padding = new System.Windows.Forms.Padding(3);
            this.tpgContents.Size = new System.Drawing.Size(282, 490);
            this.tpgContents.TabIndex = 0;
            this.tpgContents.Text = "Contents";
            this.tpgContents.UseVisualStyleBackColor = true;
            // 
            // tvwContents
            // 
            this.tvwContents.ContextMenuStrip = this.cmsContents;
            this.tvwContents.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tvwContents.HideSelection = false;
            this.tvwContents.Location = new System.Drawing.Point(3, 28);
            this.tvwContents.Name = "tvwContents";
            treeNode1.Name = "";
            treeNode1.Text = "Getting Started";
            treeNode2.Name = "";
            treeNode2.Text = "Odyssey Desktop";
            treeNode3.Name = "";
            treeNode3.Text = "Game Configuration";
            treeNode4.Name = "";
            treeNode4.Text = "Project Management";
            treeNode5.Name = "";
            treeNode5.Text = "Resource Management";
            treeNode6.Name = "";
            treeNode6.Text = "Resource Editors";
            treeNode7.Name = "";
            treeNode7.Text = "Resource File Formats";
            treeNode8.Name = "";
            treeNode8.Text = "Archive Management";
            treeNode9.Name = "";
            treeNode9.Text = "NWScript Development";
            treeNode10.Name = "";
            treeNode10.Text = "Models and Geometry";
            treeNode11.Name = "";
            treeNode11.Text = "Textures and Materials";
            treeNode12.Name = "";
            treeNode12.Text = "Walkmesh Development";
            treeNode13.Name = "";
            treeNode13.Text = "Developer Terminal";
            treeNode14.Name = "";
            treeNode14.Text = "Unreal Engine Integration";
            treeNode15.Name = "";
            treeNode15.Text = "MCP Integration";
            treeNode16.Name = "";
            treeNode16.Text = "Tutorials and Examples";
            treeNode17.Name = "";
            treeNode17.Text = "Troubleshooting";
            treeNode18.Name = "";
            treeNode18.Text = "Frequently Asked Questions";
            treeNode19.Name = "";
            treeNode19.Text = "Odyssey Documentation";
            this.tvwContents.Nodes.AddRange(new System.Windows.Forms.TreeNode[] {
            treeNode19});
            this.tvwContents.ShowNodeToolTips = true;
            this.tvwContents.Size = new System.Drawing.Size(276, 459);
            this.tvwContents.TabIndex = 1;
            // 
            // cmsContents
            // 
            this.cmsContents.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuContentsOpen,
            this.mnuContentsBookmark,
            this.mnuContentsSeparator1,
            this.mnuContentsExpand,
            this.mnuContentsCollapse,
            this.mnuContentsSeparator2,
            this.mnuContentsCopyTopic,
            this.mnuContentsProperties});
            this.cmsContents.Name = "cmsContents";
            this.cmsContents.Size = new System.Drawing.Size(189, 148);
            // 
            // mnuContentsOpen
            // 
            this.mnuContentsOpen.Name = "mnuContentsOpen";
            this.mnuContentsOpen.Size = new System.Drawing.Size(188, 22);
            this.mnuContentsOpen.Text = "Open Topic";
            // 
            // mnuContentsBookmark
            // 
            this.mnuContentsBookmark.Name = "mnuContentsBookmark";
            this.mnuContentsBookmark.Size = new System.Drawing.Size(188, 22);
            this.mnuContentsBookmark.Text = "Add to Bookmarks";
            // 
            // mnuContentsSeparator1
            // 
            this.mnuContentsSeparator1.Name = "mnuContentsSeparator1";
            this.mnuContentsSeparator1.Size = new System.Drawing.Size(185, 6);
            // 
            // mnuContentsExpand
            // 
            this.mnuContentsExpand.Name = "mnuContentsExpand";
            this.mnuContentsExpand.Size = new System.Drawing.Size(188, 22);
            this.mnuContentsExpand.Text = "Expand";
            // 
            // mnuContentsCollapse
            // 
            this.mnuContentsCollapse.Name = "mnuContentsCollapse";
            this.mnuContentsCollapse.Size = new System.Drawing.Size(188, 22);
            this.mnuContentsCollapse.Text = "Collapse";
            // 
            // mnuContentsSeparator2
            // 
            this.mnuContentsSeparator2.Name = "mnuContentsSeparator2";
            this.mnuContentsSeparator2.Size = new System.Drawing.Size(185, 6);
            // 
            // mnuContentsCopyTopic
            // 
            this.mnuContentsCopyTopic.Name = "mnuContentsCopyTopic";
            this.mnuContentsCopyTopic.Size = new System.Drawing.Size(188, 22);
            this.mnuContentsCopyTopic.Text = "Copy Topic Reference";
            // 
            // mnuContentsProperties
            // 
            this.mnuContentsProperties.Name = "mnuContentsProperties";
            this.mnuContentsProperties.Size = new System.Drawing.Size(188, 22);
            this.mnuContentsProperties.Text = "Properties";
            // 
            // tlsContents
            // 
            this.tlsContents.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsContents.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbExpandAll,
            this.tsbCollapseAll,
            this.tsbSynchroniseContents});
            this.tlsContents.Location = new System.Drawing.Point(3, 3);
            this.tlsContents.Name = "tlsContents";
            this.tlsContents.Size = new System.Drawing.Size(276, 25);
            this.tlsContents.TabIndex = 0;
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
            // tsbSynchroniseContents
            // 
            this.tsbSynchroniseContents.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbSynchroniseContents.Name = "tsbSynchroniseContents";
            this.tsbSynchroniseContents.Size = new System.Drawing.Size(36, 22);
            this.tsbSynchroniseContents.Text = "Sync";
            this.tsbSynchroniseContents.ToolTipText = "Locate the current topic within the contents tree.";
            // 
            // tpgIndex
            // 
            this.tpgIndex.Controls.Add(this.lvwIndex);
            this.tpgIndex.Controls.Add(this.pnlIndexFilter);
            this.tpgIndex.Location = new System.Drawing.Point(4, 22);
            this.tpgIndex.Name = "tpgIndex";
            this.tpgIndex.Padding = new System.Windows.Forms.Padding(3);
            this.tpgIndex.Size = new System.Drawing.Size(282, 444);
            this.tpgIndex.TabIndex = 1;
            this.tpgIndex.Text = "Index";
            this.tpgIndex.UseVisualStyleBackColor = true;
            // 
            // lvwIndex
            // 
            this.lvwIndex.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colIndexKeyword,
            this.colIndexTopic});
            this.lvwIndex.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwIndex.FullRowSelect = true;
            this.lvwIndex.HideSelection = false;
            this.lvwIndex.Location = new System.Drawing.Point(3, 57);
            this.lvwIndex.MultiSelect = false;
            this.lvwIndex.Name = "lvwIndex";
            this.lvwIndex.Size = new System.Drawing.Size(276, 384);
            this.lvwIndex.Sorting = System.Windows.Forms.SortOrder.Ascending;
            this.lvwIndex.TabIndex = 1;
            this.lvwIndex.UseCompatibleStateImageBehavior = false;
            this.lvwIndex.View = System.Windows.Forms.View.Details;
            // 
            // colIndexKeyword
            // 
            this.colIndexKeyword.Text = "Keyword";
            this.colIndexKeyword.Width = 125;
            // 
            // colIndexTopic
            // 
            this.colIndexTopic.Text = "Topic";
            this.colIndexTopic.Width = 145;
            // 
            // pnlIndexFilter
            // 
            this.pnlIndexFilter.Controls.Add(this.lblIndexFilter);
            this.pnlIndexFilter.Controls.Add(this.txtIndexFilter);
            this.pnlIndexFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlIndexFilter.Location = new System.Drawing.Point(3, 3);
            this.pnlIndexFilter.Name = "pnlIndexFilter";
            this.pnlIndexFilter.Size = new System.Drawing.Size(276, 54);
            this.pnlIndexFilter.TabIndex = 0;
            // 
            // lblIndexFilter
            // 
            this.lblIndexFilter.AutoSize = true;
            this.lblIndexFilter.Location = new System.Drawing.Point(4, 5);
            this.lblIndexFilter.Name = "lblIndexFilter";
            this.lblIndexFilter.Size = new System.Drawing.Size(87, 13);
            this.lblIndexFilter.TabIndex = 0;
            this.lblIndexFilter.Text = "Enter a keyword:";
            // 
            // txtIndexFilter
            // 
            this.txtIndexFilter.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtIndexFilter.Location = new System.Drawing.Point(4, 24);
            this.txtIndexFilter.Name = "txtIndexFilter";
            this.txtIndexFilter.Size = new System.Drawing.Size(268, 20);
            this.txtIndexFilter.TabIndex = 1;
            // 
            // tpgSearch
            // 
            this.tpgSearch.Controls.Add(this.lvwSearchResults);
            this.tpgSearch.Controls.Add(this.lblSearchResults);
            this.tpgSearch.Controls.Add(this.pnlSearchOptions);
            this.tpgSearch.Location = new System.Drawing.Point(4, 22);
            this.tpgSearch.Name = "tpgSearch";
            this.tpgSearch.Padding = new System.Windows.Forms.Padding(3);
            this.tpgSearch.Size = new System.Drawing.Size(282, 444);
            this.tpgSearch.TabIndex = 2;
            this.tpgSearch.Text = "Search";
            this.tpgSearch.UseVisualStyleBackColor = true;
            // 
            // lvwSearchResults
            // 
            this.lvwSearchResults.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colSearchTopic,
            this.colSearchCategory,
            this.colSearchRelevance});
            this.lvwSearchResults.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwSearchResults.FullRowSelect = true;
            this.lvwSearchResults.HideSelection = false;
            this.lvwSearchResults.Location = new System.Drawing.Point(3, 103);
            this.lvwSearchResults.MultiSelect = false;
            this.lvwSearchResults.Name = "lvwSearchResults";
            this.lvwSearchResults.ShowItemToolTips = true;
            this.lvwSearchResults.Size = new System.Drawing.Size(276, 338);
            this.lvwSearchResults.TabIndex = 2;
            this.lvwSearchResults.UseCompatibleStateImageBehavior = false;
            this.lvwSearchResults.View = System.Windows.Forms.View.Details;
            // 
            // colSearchTopic
            // 
            this.colSearchTopic.Text = "Topic";
            this.colSearchTopic.Width = 180;
            // 
            // colSearchCategory
            // 
            this.colSearchCategory.Text = "Category";
            this.colSearchCategory.Width = 140;
            // 
            // colSearchRelevance
            // 
            this.colSearchRelevance.Text = "Relevance";
            this.colSearchRelevance.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.colSearchRelevance.Width = 80;
            // 
            // lblSearchResults
            // 
            this.lblSearchResults.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblSearchResults.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSearchResults.Location = new System.Drawing.Point(3, 79);
            this.lblSearchResults.Name = "lblSearchResults";
            this.lblSearchResults.Size = new System.Drawing.Size(276, 24);
            this.lblSearchResults.TabIndex = 1;
            this.lblSearchResults.Text = "Search results: 0";
            this.lblSearchResults.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlSearchOptions
            // 
            this.pnlSearchOptions.Controls.Add(this.chkMatchCase);
            this.pnlSearchOptions.Controls.Add(this.chkWholeWords);
            this.pnlSearchOptions.Controls.Add(this.chkSearchTitlesOnly);
            this.pnlSearchOptions.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSearchOptions.Location = new System.Drawing.Point(3, 3);
            this.pnlSearchOptions.Name = "pnlSearchOptions";
            this.pnlSearchOptions.Size = new System.Drawing.Size(276, 76);
            this.pnlSearchOptions.TabIndex = 0;
            // 
            // chkMatchCase
            // 
            this.chkMatchCase.AutoSize = true;
            this.chkMatchCase.Location = new System.Drawing.Point(5, 6);
            this.chkMatchCase.Name = "chkMatchCase";
            this.chkMatchCase.Size = new System.Drawing.Size(82, 17);
            this.chkMatchCase.TabIndex = 0;
            this.chkMatchCase.Text = "Match case";
            this.chkMatchCase.UseVisualStyleBackColor = true;
            // 
            // chkWholeWords
            // 
            this.chkWholeWords.AutoSize = true;
            this.chkWholeWords.Location = new System.Drawing.Point(5, 28);
            this.chkWholeWords.Name = "chkWholeWords";
            this.chkWholeWords.Size = new System.Drawing.Size(118, 17);
            this.chkWholeWords.TabIndex = 1;
            this.chkWholeWords.Text = "Match whole words";
            this.chkWholeWords.UseVisualStyleBackColor = true;
            // 
            // chkSearchTitlesOnly
            // 
            this.chkSearchTitlesOnly.AutoSize = true;
            this.chkSearchTitlesOnly.Location = new System.Drawing.Point(5, 50);
            this.chkSearchTitlesOnly.Name = "chkSearchTitlesOnly";
            this.chkSearchTitlesOnly.Size = new System.Drawing.Size(132, 17);
            this.chkSearchTitlesOnly.TabIndex = 2;
            this.chkSearchTitlesOnly.Text = "Search topic titles only";
            this.chkSearchTitlesOnly.UseVisualStyleBackColor = true;
            // 
            // tpgBookmarks
            // 
            this.tpgBookmarks.Controls.Add(this.lvwBookmarks);
            this.tpgBookmarks.Controls.Add(this.tlsBookmarks);
            this.tpgBookmarks.Location = new System.Drawing.Point(4, 22);
            this.tpgBookmarks.Name = "tpgBookmarks";
            this.tpgBookmarks.Padding = new System.Windows.Forms.Padding(3);
            this.tpgBookmarks.Size = new System.Drawing.Size(282, 444);
            this.tpgBookmarks.TabIndex = 3;
            this.tpgBookmarks.Text = "Bookmarks";
            this.tpgBookmarks.UseVisualStyleBackColor = true;
            // 
            // lvwBookmarks
            // 
            this.lvwBookmarks.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colBookmarkName,
            this.colBookmarkCategory});
            this.lvwBookmarks.ContextMenuStrip = this.cmsBookmarks;
            this.lvwBookmarks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwBookmarks.FullRowSelect = true;
            this.lvwBookmarks.HideSelection = false;
            this.lvwBookmarks.Location = new System.Drawing.Point(3, 28);
            this.lvwBookmarks.MultiSelect = false;
            this.lvwBookmarks.Name = "lvwBookmarks";
            this.lvwBookmarks.Size = new System.Drawing.Size(276, 413);
            this.lvwBookmarks.TabIndex = 1;
            this.lvwBookmarks.UseCompatibleStateImageBehavior = false;
            this.lvwBookmarks.View = System.Windows.Forms.View.Details;
            // 
            // colBookmarkName
            // 
            this.colBookmarkName.Text = "Bookmark";
            this.colBookmarkName.Width = 170;
            // 
            // colBookmarkCategory
            // 
            this.colBookmarkCategory.Text = "Category";
            this.colBookmarkCategory.Width = 120;
            // 
            // cmsBookmarks
            // 
            this.cmsBookmarks.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuBookmarkOpen,
            this.mnuBookmarkRename,
            this.mnuBookmarkRemove,
            this.mnuBookmarkSeparator1,
            this.mnuBookmarkCopyTopic});
            this.cmsBookmarks.Name = "cmsBookmarks";
            this.cmsBookmarks.Size = new System.Drawing.Size(189, 98);
            // 
            // mnuBookmarkOpen
            // 
            this.mnuBookmarkOpen.Name = "mnuBookmarkOpen";
            this.mnuBookmarkOpen.Size = new System.Drawing.Size(188, 22);
            this.mnuBookmarkOpen.Text = "Open Topic";
            // 
            // mnuBookmarkRename
            // 
            this.mnuBookmarkRename.Name = "mnuBookmarkRename";
            this.mnuBookmarkRename.Size = new System.Drawing.Size(188, 22);
            this.mnuBookmarkRename.Text = "Rename Bookmark";
            // 
            // mnuBookmarkRemove
            // 
            this.mnuBookmarkRemove.Name = "mnuBookmarkRemove";
            this.mnuBookmarkRemove.Size = new System.Drawing.Size(188, 22);
            this.mnuBookmarkRemove.Text = "Remove Bookmark";
            // 
            // mnuBookmarkSeparator1
            // 
            this.mnuBookmarkSeparator1.Name = "mnuBookmarkSeparator1";
            this.mnuBookmarkSeparator1.Size = new System.Drawing.Size(185, 6);
            // 
            // mnuBookmarkCopyTopic
            // 
            this.mnuBookmarkCopyTopic.Name = "mnuBookmarkCopyTopic";
            this.mnuBookmarkCopyTopic.Size = new System.Drawing.Size(188, 22);
            this.mnuBookmarkCopyTopic.Text = "Copy Topic Reference";
            // 
            // tlsBookmarks
            // 
            this.tlsBookmarks.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsBookmarks.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbAddBookmark,
            this.tsbRemoveBookmark,
            this.tsbClearBookmarks});
            this.tlsBookmarks.Location = new System.Drawing.Point(3, 3);
            this.tlsBookmarks.Name = "tlsBookmarks";
            this.tlsBookmarks.Size = new System.Drawing.Size(276, 25);
            this.tlsBookmarks.TabIndex = 0;
            // 
            // tsbAddBookmark
            // 
            this.tsbAddBookmark.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbAddBookmark.Name = "tsbAddBookmark";
            this.tsbAddBookmark.Size = new System.Drawing.Size(33, 22);
            this.tsbAddBookmark.Text = "Add";
            // 
            // tsbRemoveBookmark
            // 
            this.tsbRemoveBookmark.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRemoveBookmark.Enabled = false;
            this.tsbRemoveBookmark.Name = "tsbRemoveBookmark";
            this.tsbRemoveBookmark.Size = new System.Drawing.Size(54, 22);
            this.tsbRemoveBookmark.Text = "Remove";
            // 
            // tsbClearBookmarks
            // 
            this.tsbClearBookmarks.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbClearBookmarks.Enabled = false;
            this.tsbClearBookmarks.Name = "tsbClearBookmarks";
            this.tsbClearBookmarks.Size = new System.Drawing.Size(55, 22);
            this.tsbClearBookmarks.Text = "Clear All";
            // 
            // pnlViewer
            // 
            this.pnlViewer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlViewer.Controls.Add(this.rtbDocumentation);
            this.pnlViewer.Controls.Add(this.pnlTopicFooter);
            this.pnlViewer.Controls.Add(this.pnlTopicHeader);
            this.pnlViewer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlViewer.Location = new System.Drawing.Point(0, 0);
            this.pnlViewer.Name = "pnlViewer";
            this.pnlViewer.Size = new System.Drawing.Size(780, 516);
            this.pnlViewer.TabIndex = 0;
            // 
            // rtbDocumentation
            // 
            this.rtbDocumentation.BackColor = System.Drawing.Color.White;
            this.rtbDocumentation.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbDocumentation.ContextMenuStrip = this.cmsDocumentation;
            this.rtbDocumentation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbDocumentation.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rtbDocumentation.HideSelection = false;
            this.rtbDocumentation.Location = new System.Drawing.Point(0, 28);
            this.rtbDocumentation.Name = "rtbDocumentation";
            this.rtbDocumentation.ReadOnly = true;
            this.rtbDocumentation.Size = new System.Drawing.Size(778, 452);
            this.rtbDocumentation.TabIndex = 1;
            this.rtbDocumentation.Text = resources.GetString("rtbDocumentation.Text");
            // 
            // cmsDocumentation
            // 
            this.cmsDocumentation.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuDocumentationCopy,
            this.mnuDocumentationSelectAll,
            this.mnuDocumentationSeparator1,
            this.mnuDocumentationFind,
            this.mnuDocumentationBookmark,
            this.mnuDocumentationSeparator2,
            this.mnuDocumentationPrint,
            this.mnuDocumentationSave,
            this.mnuDocumentationOpenOnline});
            this.cmsDocumentation.Name = "cmsDocumentation";
            this.cmsDocumentation.Size = new System.Drawing.Size(173, 170);
            // 
            // mnuDocumentationCopy
            // 
            this.mnuDocumentationCopy.Name = "mnuDocumentationCopy";
            this.mnuDocumentationCopy.Size = new System.Drawing.Size(172, 22);
            this.mnuDocumentationCopy.Text = "Copy";
            // 
            // mnuDocumentationSelectAll
            // 
            this.mnuDocumentationSelectAll.Name = "mnuDocumentationSelectAll";
            this.mnuDocumentationSelectAll.Size = new System.Drawing.Size(172, 22);
            this.mnuDocumentationSelectAll.Text = "Select All";
            // 
            // mnuDocumentationSeparator1
            // 
            this.mnuDocumentationSeparator1.Name = "mnuDocumentationSeparator1";
            this.mnuDocumentationSeparator1.Size = new System.Drawing.Size(169, 6);
            // 
            // mnuDocumentationFind
            // 
            this.mnuDocumentationFind.Name = "mnuDocumentationFind";
            this.mnuDocumentationFind.Size = new System.Drawing.Size(172, 22);
            this.mnuDocumentationFind.Text = "Find in Topic";
            // 
            // mnuDocumentationBookmark
            // 
            this.mnuDocumentationBookmark.Name = "mnuDocumentationBookmark";
            this.mnuDocumentationBookmark.Size = new System.Drawing.Size(172, 22);
            this.mnuDocumentationBookmark.Text = "Add to Bookmarks";
            // 
            // mnuDocumentationSeparator2
            // 
            this.mnuDocumentationSeparator2.Name = "mnuDocumentationSeparator2";
            this.mnuDocumentationSeparator2.Size = new System.Drawing.Size(169, 6);
            // 
            // mnuDocumentationPrint
            // 
            this.mnuDocumentationPrint.Name = "mnuDocumentationPrint";
            this.mnuDocumentationPrint.Size = new System.Drawing.Size(172, 22);
            this.mnuDocumentationPrint.Text = "Print Topic";
            // 
            // mnuDocumentationSave
            // 
            this.mnuDocumentationSave.Name = "mnuDocumentationSave";
            this.mnuDocumentationSave.Size = new System.Drawing.Size(172, 22);
            this.mnuDocumentationSave.Text = "Save Topic As...";
            // 
            // mnuDocumentationOpenOnline
            // 
            this.mnuDocumentationOpenOnline.Name = "mnuDocumentationOpenOnline";
            this.mnuDocumentationOpenOnline.Size = new System.Drawing.Size(172, 22);
            this.mnuDocumentationOpenOnline.Text = "Open Topic Online";
            // 
            // pnlTopicFooter
            // 
            this.pnlTopicFooter.BackColor = System.Drawing.SystemColors.Control;
            this.pnlTopicFooter.Controls.Add(this.lblTopicInformation);
            this.pnlTopicFooter.Controls.Add(this.lblZoom);
            this.pnlTopicFooter.Controls.Add(this.cboZoom);
            this.pnlTopicFooter.Controls.Add(this.btnPreviousTopic);
            this.pnlTopicFooter.Controls.Add(this.btnNextTopic);
            this.pnlTopicFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlTopicFooter.Location = new System.Drawing.Point(0, 480);
            this.pnlTopicFooter.Name = "pnlTopicFooter";
            this.pnlTopicFooter.Size = new System.Drawing.Size(778, 34);
            this.pnlTopicFooter.TabIndex = 2;
            // 
            // lblTopicInformation
            // 
            this.lblTopicInformation.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTopicInformation.AutoEllipsis = true;
            this.lblTopicInformation.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblTopicInformation.Location = new System.Drawing.Point(8, 10);
            this.lblTopicInformation.Name = "lblTopicInformation";
            this.lblTopicInformation.Size = new System.Drawing.Size(420, 16);
            this.lblTopicInformation.TabIndex = 0;
            this.lblTopicInformation.Text = "Topic: Home";
            // 
            // lblZoom
            // 
            this.lblZoom.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblZoom.AutoSize = true;
            this.lblZoom.Location = new System.Drawing.Point(438, 10);
            this.lblZoom.Name = "lblZoom";
            this.lblZoom.Size = new System.Drawing.Size(37, 13);
            this.lblZoom.TabIndex = 1;
            this.lblZoom.Text = "Zoom:";
            // 
            // cboZoom
            // 
            this.cboZoom.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cboZoom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboZoom.FormattingEnabled = true;
            this.cboZoom.Items.AddRange(new object[] {
            "50%",
            "75%",
            "100%",
            "125%",
            "150%",
            "175%",
            "200%"});
            this.cboZoom.Location = new System.Drawing.Point(482, 6);
            this.cboZoom.Name = "cboZoom";
            this.cboZoom.Size = new System.Drawing.Size(78, 21);
            this.cboZoom.TabIndex = 2;
            this.ttpDocumentation.SetToolTip(this.cboZoom, "Change the documentation viewer magnification.");
            // 
            // btnPreviousTopic
            // 
            this.btnPreviousTopic.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPreviousTopic.Enabled = false;
            this.btnPreviousTopic.Location = new System.Drawing.Point(568, 4);
            this.btnPreviousTopic.Name = "btnPreviousTopic";
            this.btnPreviousTopic.Size = new System.Drawing.Size(100, 25);
            this.btnPreviousTopic.TabIndex = 3;
            this.btnPreviousTopic.Text = "Previous Topic";
            this.btnPreviousTopic.UseVisualStyleBackColor = true;
            // 
            // btnNextTopic
            // 
            this.btnNextTopic.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNextTopic.Enabled = false;
            this.btnNextTopic.Location = new System.Drawing.Point(674, 4);
            this.btnNextTopic.Name = "btnNextTopic";
            this.btnNextTopic.Size = new System.Drawing.Size(100, 25);
            this.btnNextTopic.TabIndex = 4;
            this.btnNextTopic.Text = "Next Topic";
            this.btnNextTopic.UseVisualStyleBackColor = true;
            // 
            // pnlTopicHeader
            // 
            this.pnlTopicHeader.BackColor = System.Drawing.SystemColors.ControlLight;
            this.pnlTopicHeader.Controls.Add(this.lblTopicPath);
            this.pnlTopicHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopicHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlTopicHeader.Name = "pnlTopicHeader";
            this.pnlTopicHeader.Size = new System.Drawing.Size(778, 28);
            this.pnlTopicHeader.TabIndex = 0;
            // 
            // lblTopicPath
            // 
            this.lblTopicPath.AutoEllipsis = true;
            this.lblTopicPath.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTopicPath.Location = new System.Drawing.Point(0, 0);
            this.lblTopicPath.Name = "lblTopicPath";
            this.lblTopicPath.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblTopicPath.Size = new System.Drawing.Size(778, 28);
            this.lblTopicPath.TabIndex = 0;
            this.lblTopicPath.Text = "Documentation / Home";
            this.lblTopicPath.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSeparator
            // 
            this.lblSeparator.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSeparator.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblSeparator.Location = new System.Drawing.Point(12, 676);
            this.lblSeparator.Name = "lblSeparator";
            this.lblSeparator.Size = new System.Drawing.Size(1076, 2);
            this.lblSeparator.TabIndex = 4;
            // 
            // btnDocumentationFolder
            // 
            this.btnDocumentationFolder.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnDocumentationFolder.Location = new System.Drawing.Point(12, 686);
            this.btnDocumentationFolder.Name = "btnDocumentationFolder";
            this.btnDocumentationFolder.Size = new System.Drawing.Size(155, 28);
            this.btnDocumentationFolder.TabIndex = 5;
            this.btnDocumentationFolder.Text = "Documentation Folder";
            this.ttpDocumentation.SetToolTip(this.btnDocumentationFolder, "Configure the local documentation directory.");
            this.btnDocumentationFolder.UseVisualStyleBackColor = true;
            // 
            // btnCheckForUpdates
            // 
            this.btnCheckForUpdates.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnCheckForUpdates.Location = new System.Drawing.Point(175, 686);
            this.btnCheckForUpdates.Name = "btnCheckForUpdates";
            this.btnCheckForUpdates.Size = new System.Drawing.Size(145, 28);
            this.btnCheckForUpdates.TabIndex = 6;
            this.btnCheckForUpdates.Text = "Check for Updates";
            this.ttpDocumentation.SetToolTip(this.btnCheckForUpdates, "Check for newer documentation packages.");
            this.btnCheckForUpdates.UseVisualStyleBackColor = true;
            // 
            // btnReportIssue
            // 
            this.btnReportIssue.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnReportIssue.Location = new System.Drawing.Point(328, 686);
            this.btnReportIssue.Name = "btnReportIssue";
            this.btnReportIssue.Size = new System.Drawing.Size(185, 28);
            this.btnReportIssue.TabIndex = 7;
            this.btnReportIssue.Text = "Report Documentation Issue";
            this.ttpDocumentation.SetToolTip(this.btnReportIssue, "Report missing or incorrect documentation.");
            this.btnReportIssue.UseVisualStyleBackColor = true;
            // 
            // btnCancelOperation
            // 
            this.btnCancelOperation.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancelOperation.Enabled = false;
            this.btnCancelOperation.Location = new System.Drawing.Point(840, 686);
            this.btnCancelOperation.Name = "btnCancelOperation";
            this.btnCancelOperation.Size = new System.Drawing.Size(132, 28);
            this.btnCancelOperation.TabIndex = 8;
            this.btnCancelOperation.Text = "Cancel Operation";
            this.ttpDocumentation.SetToolTip(this.btnCancelOperation, "Request cancellation of the current operation.");
            this.btnCancelOperation.UseVisualStyleBackColor = true;
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.Location = new System.Drawing.Point(980, 686);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(108, 28);
            this.btnClose.TabIndex = 9;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            // 
            // stsDocumentation
            // 
            this.stsDocumentation.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.stlStatus,
            this.stlTopicCount,
            this.stlDocumentationVersion,
            this.stpDocumentationProgress});
            this.stsDocumentation.Location = new System.Drawing.Point(0, 724);
            this.stsDocumentation.Name = "stsDocumentation";
            this.stsDocumentation.Size = new System.Drawing.Size(1100, 22);
            this.stsDocumentation.TabIndex = 10;
            // 
            // stlStatus
            // 
            this.stlStatus.Name = "stlStatus";
            this.stlStatus.Size = new System.Drawing.Size(746, 17);
            this.stlStatus.Spring = true;
            this.stlStatus.Text = "Ready";
            this.stlStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // stlTopicCount
            // 
            this.stlTopicCount.Name = "stlTopicCount";
            this.stlTopicCount.Size = new System.Drawing.Size(52, 17);
            this.stlTopicCount.Text = "Topics: 0";
            // 
            // stlDocumentationVersion
            // 
            this.stlDocumentationVersion.Name = "stlDocumentationVersion";
            this.stlDocumentationVersion.Size = new System.Drawing.Size(155, 17);
            this.stlDocumentationVersion.Text = "Documentation: Not loaded";
            // 
            // stpDocumentationProgress
            // 
            this.stpDocumentationProgress.Name = "stpDocumentationProgress";
            this.stpDocumentationProgress.Size = new System.Drawing.Size(130, 16);
            // 
            // pvdDocumentation
            // 
            this.pvdDocumentation.AutoScrollMargin = new System.Drawing.Size(0, 0);
            this.pvdDocumentation.AutoScrollMinSize = new System.Drawing.Size(0, 0);
            this.pvdDocumentation.ClientSize = new System.Drawing.Size(800, 600);
            this.pvdDocumentation.Document = this.pdcDocumentation;
            this.pvdDocumentation.Enabled = true;
            this.pvdDocumentation.Icon = ((System.Drawing.Icon)(resources.GetObject("pvdDocumentation.Icon")));
            this.pvdDocumentation.Name = "pvdDocumentation";
            this.pvdDocumentation.UseAntiAlias = true;
            this.pvdDocumentation.Visible = false;
            // 
            // ttpDocumentation
            // 
            this.ttpDocumentation.AutoPopDelay = 5000;
            this.ttpDocumentation.InitialDelay = 500;
            this.ttpDocumentation.ReshowDelay = 100;
            this.ttpDocumentation.ShowAlways = true;
            // 
            // OdysseyDocumentationForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(1100, 746);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.tlsDocumentation);
            this.Controls.Add(this.pnlSearch);
            this.Controls.Add(this.spcDocumentation);
            this.Controls.Add(this.lblSeparator);
            this.Controls.Add(this.btnDocumentationFolder);
            this.Controls.Add(this.btnCheckForUpdates);
            this.Controls.Add(this.btnReportIssue);
            this.Controls.Add(this.btnCancelOperation);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.stsDocumentation);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(950, 620);
            this.Name = "OdysseyDocumentationForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Odyssey Desktop - Documentation Centre";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.tlsDocumentation.ResumeLayout(false);
            this.tlsDocumentation.PerformLayout();
            this.pnlSearch.ResumeLayout(false);
            this.pnlSearch.PerformLayout();
            this.spcDocumentation.Panel1.ResumeLayout(false);
            this.spcDocumentation.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcDocumentation)).EndInit();
            this.spcDocumentation.ResumeLayout(false);
            this.tabNavigation.ResumeLayout(false);
            this.tpgContents.ResumeLayout(false);
            this.tpgContents.PerformLayout();
            this.cmsContents.ResumeLayout(false);
            this.tlsContents.ResumeLayout(false);
            this.tlsContents.PerformLayout();
            this.tpgIndex.ResumeLayout(false);
            this.pnlIndexFilter.ResumeLayout(false);
            this.pnlIndexFilter.PerformLayout();
            this.tpgSearch.ResumeLayout(false);
            this.pnlSearchOptions.ResumeLayout(false);
            this.pnlSearchOptions.PerformLayout();
            this.tpgBookmarks.ResumeLayout(false);
            this.tpgBookmarks.PerformLayout();
            this.cmsBookmarks.ResumeLayout(false);
            this.tlsBookmarks.ResumeLayout(false);
            this.tlsBookmarks.PerformLayout();
            this.pnlViewer.ResumeLayout(false);
            this.cmsDocumentation.ResumeLayout(false);
            this.pnlTopicFooter.ResumeLayout(false);
            this.pnlTopicFooter.PerformLayout();
            this.pnlTopicHeader.ResumeLayout(false);
            this.stsDocumentation.ResumeLayout(false);
            this.stsDocumentation.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;

        private System.Windows.Forms.ToolStrip tlsDocumentation;
        private System.Windows.Forms.ToolStripButton tsbBack;
        private System.Windows.Forms.ToolStripButton tsbForward;
        private System.Windows.Forms.ToolStripButton tsbHome;
        private System.Windows.Forms.ToolStripButton tsbRefresh;
        private System.Windows.Forms.ToolStripSeparator tlsSeparator1;
        private System.Windows.Forms.ToolStripButton tsbPrint;
        private System.Windows.Forms.ToolStripButton tsbCopy;
        private System.Windows.Forms.ToolStripButton tsbSaveTopic;
        private System.Windows.Forms.ToolStripSeparator tlsSeparator2;
        private System.Windows.Forms.ToolStripButton tsbBookmark;
        private System.Windows.Forms.ToolStripButton tsbOpenOnline;
        private System.Windows.Forms.ToolStripSeparator tlsSeparator3;
        private System.Windows.Forms.ToolStripButton tsbFindInTopic;

        private System.Windows.Forms.Panel pnlSearch;
        private System.Windows.Forms.Label lblDocumentationSource;
        private System.Windows.Forms.ComboBox cboDocumentationSource;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.ComboBox cboSearch;
        private System.Windows.Forms.Button btnSearch;

        private System.Windows.Forms.SplitContainer spcDocumentation;

        private System.Windows.Forms.TabControl tabNavigation;
        private System.Windows.Forms.TabPage tpgContents;
        private System.Windows.Forms.TabPage tpgIndex;
        private System.Windows.Forms.TabPage tpgSearch;
        private System.Windows.Forms.TabPage tpgBookmarks;

        private System.Windows.Forms.TreeView tvwContents;
        private System.Windows.Forms.ToolStrip tlsContents;
        private System.Windows.Forms.ToolStripButton tsbExpandAll;
        private System.Windows.Forms.ToolStripButton tsbCollapseAll;
        private System.Windows.Forms.ToolStripButton tsbSynchroniseContents;

        private System.Windows.Forms.Panel pnlIndexFilter;
        private System.Windows.Forms.Label lblIndexFilter;
        private System.Windows.Forms.TextBox txtIndexFilter;
        private System.Windows.Forms.ListView lvwIndex;
        private System.Windows.Forms.ColumnHeader colIndexKeyword;
        private System.Windows.Forms.ColumnHeader colIndexTopic;

        private System.Windows.Forms.Panel pnlSearchOptions;
        private System.Windows.Forms.CheckBox chkMatchCase;
        private System.Windows.Forms.CheckBox chkWholeWords;
        private System.Windows.Forms.CheckBox chkSearchTitlesOnly;
        private System.Windows.Forms.Label lblSearchResults;
        private System.Windows.Forms.ListView lvwSearchResults;
        private System.Windows.Forms.ColumnHeader colSearchTopic;
        private System.Windows.Forms.ColumnHeader colSearchCategory;
        private System.Windows.Forms.ColumnHeader colSearchRelevance;

        private System.Windows.Forms.ToolStrip tlsBookmarks;
        private System.Windows.Forms.ToolStripButton tsbAddBookmark;
        private System.Windows.Forms.ToolStripButton tsbRemoveBookmark;
        private System.Windows.Forms.ToolStripButton tsbClearBookmarks;
        private System.Windows.Forms.ListView lvwBookmarks;
        private System.Windows.Forms.ColumnHeader colBookmarkName;
        private System.Windows.Forms.ColumnHeader colBookmarkCategory;

        private System.Windows.Forms.Panel pnlViewer;
        private System.Windows.Forms.Panel pnlTopicHeader;
        private System.Windows.Forms.Label lblTopicPath;
        private System.Windows.Forms.RichTextBox rtbDocumentation;

        private System.Windows.Forms.Panel pnlTopicFooter;
        private System.Windows.Forms.Label lblTopicInformation;
        private System.Windows.Forms.Label lblZoom;
        private System.Windows.Forms.ComboBox cboZoom;
        private System.Windows.Forms.Button btnPreviousTopic;
        private System.Windows.Forms.Button btnNextTopic;

        private System.Windows.Forms.ContextMenuStrip cmsContents;
        private System.Windows.Forms.ToolStripMenuItem mnuContentsOpen;
        private System.Windows.Forms.ToolStripMenuItem mnuContentsBookmark;
        private System.Windows.Forms.ToolStripSeparator mnuContentsSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuContentsExpand;
        private System.Windows.Forms.ToolStripMenuItem mnuContentsCollapse;
        private System.Windows.Forms.ToolStripSeparator mnuContentsSeparator2;
        private System.Windows.Forms.ToolStripMenuItem mnuContentsCopyTopic;
        private System.Windows.Forms.ToolStripMenuItem mnuContentsProperties;

        private System.Windows.Forms.ContextMenuStrip cmsDocumentation;
        private System.Windows.Forms.ToolStripMenuItem mnuDocumentationCopy;
        private System.Windows.Forms.ToolStripMenuItem mnuDocumentationSelectAll;
        private System.Windows.Forms.ToolStripSeparator mnuDocumentationSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuDocumentationFind;
        private System.Windows.Forms.ToolStripMenuItem mnuDocumentationBookmark;
        private System.Windows.Forms.ToolStripSeparator mnuDocumentationSeparator2;
        private System.Windows.Forms.ToolStripMenuItem mnuDocumentationPrint;
        private System.Windows.Forms.ToolStripMenuItem mnuDocumentationSave;
        private System.Windows.Forms.ToolStripMenuItem mnuDocumentationOpenOnline;

        private System.Windows.Forms.ContextMenuStrip cmsBookmarks;
        private System.Windows.Forms.ToolStripMenuItem mnuBookmarkOpen;
        private System.Windows.Forms.ToolStripMenuItem mnuBookmarkRename;
        private System.Windows.Forms.ToolStripMenuItem mnuBookmarkRemove;
        private System.Windows.Forms.ToolStripSeparator mnuBookmarkSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuBookmarkCopyTopic;

        private System.Windows.Forms.Label lblSeparator;
        private System.Windows.Forms.Button btnDocumentationFolder;
        private System.Windows.Forms.Button btnCheckForUpdates;
        private System.Windows.Forms.Button btnReportIssue;
        private System.Windows.Forms.Button btnCancelOperation;
        private System.Windows.Forms.Button btnClose;

        private System.Windows.Forms.StatusStrip stsDocumentation;
        private System.Windows.Forms.ToolStripStatusLabel stlStatus;
        private System.Windows.Forms.ToolStripStatusLabel stlTopicCount;
        private System.Windows.Forms.ToolStripStatusLabel stlDocumentationVersion;
        private System.Windows.Forms.ToolStripProgressBar stpDocumentationProgress;

        private System.Windows.Forms.FolderBrowserDialog fbdDocumentationFolder;
        private System.Windows.Forms.SaveFileDialog sfdDocumentationTopic;
        private System.Windows.Forms.PrintDialog prdDocumentation;
        private System.Windows.Forms.PrintPreviewDialog pvdDocumentation;
        private System.Drawing.Printing.PrintDocument pdcDocumentation;
        private System.Windows.Forms.ToolTip ttpDocumentation;
        private System.ComponentModel.BackgroundWorker bgwDocumentation;
    }
}