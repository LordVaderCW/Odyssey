namespace OdysseyDesktop.Forms.HelpMenu
{
    partial class OdysseySDKReferenceForm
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

            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();

            this.tlsReference = new System.Windows.Forms.ToolStrip();
            this.tsbLoadAssembly = new System.Windows.Forms.ToolStripButton();
            this.tsbRefresh = new System.Windows.Forms.ToolStripButton();
            this.tlsSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbBack = new System.Windows.Forms.ToolStripButton();
            this.tsbForward = new System.Windows.Forms.ToolStripButton();
            this.tsbHome = new System.Windows.Forms.ToolStripButton();
            this.tlsSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbCopySignature = new System.Windows.Forms.ToolStripButton();
            this.tsbCopyExample = new System.Windows.Forms.ToolStripButton();
            this.tlsSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbExportReference = new System.Windows.Forms.ToolStripButton();
            this.tsbOpenSource = new System.Windows.Forms.ToolStripButton();

            this.pnlSearch = new System.Windows.Forms.Panel();
            this.lblAssembly = new System.Windows.Forms.Label();
            this.cboAssembly = new System.Windows.Forms.ComboBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.cboSearchType = new System.Windows.Forms.ComboBox();
            this.btnSearch = new System.Windows.Forms.Button();

            this.spcMain = new System.Windows.Forms.SplitContainer();

            this.lblObjectBrowser = new System.Windows.Forms.Label();
            this.tlsObjectBrowser = new System.Windows.Forms.ToolStrip();
            this.tsbExpandAll = new System.Windows.Forms.ToolStripButton();
            this.tsbCollapseAll = new System.Windows.Forms.ToolStripButton();
            this.tsbSynchronise = new System.Windows.Forms.ToolStripButton();
            this.tvwObjectBrowser = new System.Windows.Forms.TreeView();

            this.pnlBrowserOptions = new System.Windows.Forms.Panel();
            this.chkShowNonPublicTypes = new System.Windows.Forms.CheckBox();
            this.chkShowInheritedMembers = new System.Windows.Forms.CheckBox();
            this.chkShowObsoleteMembers = new System.Windows.Forms.CheckBox();

            this.spcReference = new System.Windows.Forms.SplitContainer();

            this.lblMemberExplorer = new System.Windows.Forms.Label();
            this.tlsMemberFilter = new System.Windows.Forms.ToolStrip();
            this.tsbAllMembers = new System.Windows.Forms.ToolStripButton();
            this.tsbConstructors = new System.Windows.Forms.ToolStripButton();
            this.tsbMethods = new System.Windows.Forms.ToolStripButton();
            this.tsbProperties = new System.Windows.Forms.ToolStripButton();
            this.tsbFields = new System.Windows.Forms.ToolStripButton();
            this.tsbEvents = new System.Windows.Forms.ToolStripButton();
            this.tsbNestedTypes = new System.Windows.Forms.ToolStripButton();

            this.lvwMembers = new System.Windows.Forms.ListView();
            this.colMemberName = new System.Windows.Forms.ColumnHeader();
            this.colMemberType = new System.Windows.Forms.ColumnHeader();
            this.colReturnType = new System.Windows.Forms.ColumnHeader();
            this.colAccess = new System.Windows.Forms.ColumnHeader();
            this.colDeclaredIn = new System.Windows.Forms.ColumnHeader();

            this.tabReference = new System.Windows.Forms.TabControl();

            this.tpgOverview = new System.Windows.Forms.TabPage();
            this.tpgSignature = new System.Windows.Forms.TabPage();
            this.tpgParameters = new System.Windows.Forms.TabPage();
            this.tpgReturns = new System.Windows.Forms.TabPage();
            this.tpgExceptions = new System.Windows.Forms.TabPage();
            this.tpgExamples = new System.Windows.Forms.TabPage();
            this.tpgInheritance = new System.Windows.Forms.TabPage();
            this.tpgMetadata = new System.Windows.Forms.TabPage();

            this.rtbOverview = new System.Windows.Forms.RichTextBox();

            this.rtbSignature = new System.Windows.Forms.RichTextBox();

            this.lvwParameters = new System.Windows.Forms.ListView();
            this.colParameterName = new System.Windows.Forms.ColumnHeader();
            this.colParameterType = new System.Windows.Forms.ColumnHeader();
            this.colParameterModifier = new System.Windows.Forms.ColumnHeader();
            this.colParameterDefault = new System.Windows.Forms.ColumnHeader();
            this.colParameterDescription = new System.Windows.Forms.ColumnHeader();

            this.rtbReturns = new System.Windows.Forms.RichTextBox();

            this.lvwExceptions = new System.Windows.Forms.ListView();
            this.colExceptionType = new System.Windows.Forms.ColumnHeader();
            this.colExceptionDescription = new System.Windows.Forms.ColumnHeader();

            this.pnlExampleOptions = new System.Windows.Forms.Panel();
            this.lblExample = new System.Windows.Forms.Label();
            this.cboExample = new System.Windows.Forms.ComboBox();
            this.lblLanguage = new System.Windows.Forms.Label();
            this.cboLanguage = new System.Windows.Forms.ComboBox();
            this.btnCopyExample = new System.Windows.Forms.Button();
            this.btnSaveExample = new System.Windows.Forms.Button();
            this.rtbExamples = new System.Windows.Forms.RichTextBox();

            this.spcInheritance = new System.Windows.Forms.SplitContainer();
            this.lblInheritanceHierarchy = new System.Windows.Forms.Label();
            this.tvwInheritance = new System.Windows.Forms.TreeView();
            this.lblImplementedInterfaces = new System.Windows.Forms.Label();
            this.lvwInterfaces = new System.Windows.Forms.ListView();
            this.colInterfaceName = new System.Windows.Forms.ColumnHeader();
            this.colInterfaceNamespace = new System.Windows.Forms.ColumnHeader();

            this.prgMetadata = new System.Windows.Forms.PropertyGrid();

            this.cmsObjectBrowser =
                new System.Windows.Forms.ContextMenuStrip(this.components);

            this.mnuBrowserOpen = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBrowserSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuBrowserExpand = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBrowserCollapse = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBrowserSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuBrowserCopyName = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBrowserCopyFullName = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBrowserOpenSource = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBrowserProperties = new System.Windows.Forms.ToolStripMenuItem();

            this.cmsMembers =
                new System.Windows.Forms.ContextMenuStrip(this.components);

            this.mnuMemberViewReference = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMemberViewExamples = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMemberSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuMemberCopyName = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMemberCopySignature = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMemberCopyReference = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMemberSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuMemberOpenSource = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMemberProperties = new System.Windows.Forms.ToolStripMenuItem();

            this.cmsCode =
                new System.Windows.Forms.ContextMenuStrip(this.components);

            this.mnuCodeCopy = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCodeSelectAll = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCodeSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuCodeSaveAs = new System.Windows.Forms.ToolStripMenuItem();

            this.lblSeparator = new System.Windows.Forms.Label();
            this.btnSDKDocumentation = new System.Windows.Forms.Button();
            this.btnGenerateReference = new System.Windows.Forms.Button();
            this.btnExportReference = new System.Windows.Forms.Button();
            this.btnCancelOperation = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();

            this.stsReference = new System.Windows.Forms.StatusStrip();
            this.stlStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlAssemblyCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlNamespaceCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlTypeCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlMemberCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.stpReferenceProgress = new System.Windows.Forms.ToolStripProgressBar();

            this.ofdAssembly = new System.Windows.Forms.OpenFileDialog();
            this.ofdXMLDocumentation = new System.Windows.Forms.OpenFileDialog();
            this.sfdReference = new System.Windows.Forms.SaveFileDialog();
            this.sfdExample = new System.Windows.Forms.SaveFileDialog();
            this.fbdReferenceDirectory = new System.Windows.Forms.FolderBrowserDialog();
            this.ttpReference = new System.Windows.Forms.ToolTip(this.components);
            this.bgwReference = new System.ComponentModel.BackgroundWorker();

            this.components.Add(this.ofdAssembly);
            this.components.Add(this.ofdXMLDocumentation);
            this.components.Add(this.sfdReference);
            this.components.Add(this.sfdExample);
            this.components.Add(this.fbdReferenceDirectory);
            this.components.Add(this.bgwReference);

            this.pnlHeader.SuspendLayout();
            this.tlsReference.SuspendLayout();
            this.pnlSearch.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)
                (this.spcMain)).BeginInit();

            this.spcMain.Panel1.SuspendLayout();
            this.spcMain.Panel2.SuspendLayout();
            this.spcMain.SuspendLayout();

            this.tlsObjectBrowser.SuspendLayout();
            this.pnlBrowserOptions.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)
                (this.spcReference)).BeginInit();

            this.spcReference.Panel1.SuspendLayout();
            this.spcReference.Panel2.SuspendLayout();
            this.spcReference.SuspendLayout();

            this.tlsMemberFilter.SuspendLayout();
            this.tabReference.SuspendLayout();

            this.tpgOverview.SuspendLayout();
            this.tpgSignature.SuspendLayout();
            this.tpgParameters.SuspendLayout();
            this.tpgReturns.SuspendLayout();
            this.tpgExceptions.SuspendLayout();
            this.tpgExamples.SuspendLayout();
            this.tpgInheritance.SuspendLayout();
            this.tpgMetadata.SuspendLayout();

            this.pnlExampleOptions.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)
                (this.spcInheritance)).BeginInit();

            this.spcInheritance.Panel1.SuspendLayout();
            this.spcInheritance.Panel2.SuspendLayout();
            this.spcInheritance.SuspendLayout();

            this.cmsObjectBrowser.SuspendLayout();
            this.cmsMembers.SuspendLayout();
            this.cmsCode.SuspendLayout();

            this.stsReference.SuspendLayout();
            this.SuspendLayout();

            //
            // pnlHeader
            //
            this.pnlHeader.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblDescription);
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1200, 72);
            this.pnlHeader.TabIndex = 0;

            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font(
                "Segoe UI",
                16F,
                System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor =
                System.Drawing.Color.FromArgb(35, 52, 75);
            this.lblTitle.Location = new System.Drawing.Point(12, 8);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Odyssey SDK Reference";

            //
            // lblDescription
            //
            this.lblDescription.AutoSize = true;
            this.lblDescription.ForeColor =
                System.Drawing.SystemColors.GrayText;
            this.lblDescription.Location =
                new System.Drawing.Point(15, 45);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.TabIndex = 1;
            this.lblDescription.Text =
                "Explore SDK assemblies, namespaces, types, " +
                "members and development examples.";

            //
            // tlsReference
            //
            this.tlsReference.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;
            this.tlsReference.AutoSize = false;
            this.tlsReference.Dock =
                System.Windows.Forms.DockStyle.None;
            this.tlsReference.GripStyle =
                System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsReference.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[]
                {
                    this.tsbLoadAssembly,
                    this.tsbRefresh,
                    this.tlsSeparator1,
                    this.tsbBack,
                    this.tsbForward,
                    this.tsbHome,
                    this.tlsSeparator2,
                    this.tsbCopySignature,
                    this.tsbCopyExample,
                    this.tlsSeparator3,
                    this.tsbExportReference,
                    this.tsbOpenSource
                });
            this.tlsReference.Location =
                new System.Drawing.Point(0, 72);
            this.tlsReference.Name = "tlsReference";
            this.tlsReference.Size =
                new System.Drawing.Size(1200, 28);
            this.tlsReference.TabIndex = 1;

            //
            // tsbLoadAssembly
            //
            this.tsbLoadAssembly.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbLoadAssembly.Name = "tsbLoadAssembly";
            this.tsbLoadAssembly.Text = "Load Assembly";
            this.tsbLoadAssembly.ToolTipText =
                "Load an SDK assembly for reference inspection.";

            //
            // tsbRefresh
            //
            this.tsbRefresh.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRefresh.Name = "tsbRefresh";
            this.tsbRefresh.Text = "Refresh";

            //
            // tlsSeparator1
            //
            this.tlsSeparator1.Name = "tlsSeparator1";

            //
            // tsbBack
            //
            this.tsbBack.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbBack.Name = "tsbBack";
            this.tsbBack.Text = "Back";

            //
            // tsbForward
            //
            this.tsbForward.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbForward.Name = "tsbForward";
            this.tsbForward.Text = "Forward";

            //
            // tsbHome
            //
            this.tsbHome.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbHome.Name = "tsbHome";
            this.tsbHome.Text = "Home";

            //
            // tlsSeparator2
            //
            this.tlsSeparator2.Name = "tlsSeparator2";

            //
            // tsbCopySignature
            //
            this.tsbCopySignature.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbCopySignature.Name = "tsbCopySignature";
            this.tsbCopySignature.Text = "Copy Signature";

            //
            // tsbCopyExample
            //
            this.tsbCopyExample.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbCopyExample.Name = "tsbCopyExample";
            this.tsbCopyExample.Text = "Copy Example";

            //
            // tlsSeparator3
            //
            this.tlsSeparator3.Name = "tlsSeparator3";

            //
            // tsbExportReference
            //
            this.tsbExportReference.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbExportReference.Name = "tsbExportReference";
            this.tsbExportReference.Text = "Export Reference";

            //
            // tsbOpenSource
            //
            this.tsbOpenSource.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbOpenSource.Name = "tsbOpenSource";
            this.tsbOpenSource.Text = "Open Source";

            //
            // pnlSearch
            //
            this.pnlSearch.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;
            this.pnlSearch.Controls.Add(this.lblAssembly);
            this.pnlSearch.Controls.Add(this.cboAssembly);
            this.pnlSearch.Controls.Add(this.lblSearch);
            this.pnlSearch.Controls.Add(this.txtSearch);
            this.pnlSearch.Controls.Add(this.cboSearchType);
            this.pnlSearch.Controls.Add(this.btnSearch);
            this.pnlSearch.Location =
                new System.Drawing.Point(12, 108);
            this.pnlSearch.Name = "pnlSearch";
            this.pnlSearch.Size =
                new System.Drawing.Size(1176, 34);
            this.pnlSearch.TabIndex = 2;

            //
            // lblAssembly
            //
            this.lblAssembly.AutoSize = true;
            this.lblAssembly.Location =
                new System.Drawing.Point(0, 10);
            this.lblAssembly.Name = "lblAssembly";
            this.lblAssembly.TabIndex = 0;
            this.lblAssembly.Text = "Assembly:";

            //
            // cboAssembly
            //
            this.cboAssembly.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAssembly.FormattingEnabled = true;
            this.cboAssembly.Items.AddRange(
                new object[]
                {
                    "No assembly loaded"
                });
            this.cboAssembly.Location =
                new System.Drawing.Point(68, 6);
            this.cboAssembly.Name = "cboAssembly";
            this.cboAssembly.Size =
                new System.Drawing.Size(245, 21);
            this.cboAssembly.TabIndex = 1;

            //
            // lblSearch
            //
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location =
                new System.Drawing.Point(328, 10);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.TabIndex = 2;
            this.lblSearch.Text = "Search:";

            //
            // txtSearch
            //
            this.txtSearch.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;
            this.txtSearch.Location =
                new System.Drawing.Point(378, 6);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size =
                new System.Drawing.Size(478, 20);
            this.txtSearch.TabIndex = 3;

            //
            // cboSearchType
            //
            this.cboSearchType.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right;
            this.cboSearchType.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSearchType.FormattingEnabled = true;
            this.cboSearchType.Items.AddRange(
                new object[]
                {
                    "All Member Types",
                    "Namespaces",
                    "Classes",
                    "Structures",
                    "Interfaces",
                    "Enumerations",
                    "Delegates",
                    "Constructors",
                    "Methods",
                    "Properties",
                    "Fields",
                    "Events",
                    "Documentation",
                    "Code Examples"
                });
            this.cboSearchType.Location =
                new System.Drawing.Point(864, 6);
            this.cboSearchType.Name = "cboSearchType";
            this.cboSearchType.Size =
                new System.Drawing.Size(196, 21);
            this.cboSearchType.TabIndex = 4;

            //
            // btnSearch
            //
            this.btnSearch.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right;
            this.btnSearch.Location =
                new System.Drawing.Point(1068, 4);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size =
                new System.Drawing.Size(108, 25);
            this.btnSearch.TabIndex = 5;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;

            //
            // spcMain
            //
            this.spcMain.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;
            this.spcMain.FixedPanel =
                System.Windows.Forms.FixedPanel.None;
            this.spcMain.IsSplitterFixed = false;
            this.spcMain.Location =
                new System.Drawing.Point(12, 150);
            this.spcMain.Name = "spcMain";

            //
            // spcMain.Panel1
            //
            this.spcMain.Panel1.Controls.Add(this.tvwObjectBrowser);
            this.spcMain.Panel1.Controls.Add(this.pnlBrowserOptions);
            this.spcMain.Panel1.Controls.Add(this.tlsObjectBrowser);
            this.spcMain.Panel1.Controls.Add(this.lblObjectBrowser);

            //
            // spcMain.Panel2
            //
            this.spcMain.Panel2.Controls.Add(this.spcReference);

            this.spcMain.Size =
                new System.Drawing.Size(1176, 516);
            this.spcMain.SplitterDistance = 290;
            this.spcMain.SplitterWidth = 6;
            this.spcMain.Panel1MinSize = 190;
            this.spcMain.Panel2MinSize = 560;
            this.spcMain.TabIndex = 3;

            //
            // lblObjectBrowser
            //
            this.lblObjectBrowser.BackColor =
                System.Drawing.SystemColors.ControlLight;
            this.lblObjectBrowser.Dock =
                System.Windows.Forms.DockStyle.Top;
            this.lblObjectBrowser.Font =
                new System.Drawing.Font(
                    "Microsoft Sans Serif",
                    8.25F,
                    System.Drawing.FontStyle.Bold);
            this.lblObjectBrowser.Name = "lblObjectBrowser";
            this.lblObjectBrowser.Padding =
                new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lblObjectBrowser.Size =
                new System.Drawing.Size(290, 24);
            this.lblObjectBrowser.TabIndex = 0;
            this.lblObjectBrowser.Text = "SDK Object Browser";
            this.lblObjectBrowser.TextAlign =
                System.Drawing.ContentAlignment.MiddleLeft;

            //
            // tlsObjectBrowser
            //
            this.tlsObjectBrowser.GripStyle =
                System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsObjectBrowser.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[]
                {
                    this.tsbExpandAll,
                    this.tsbCollapseAll,
                    this.tsbSynchronise
                });
            this.tlsObjectBrowser.Name = "tlsObjectBrowser";
            this.tlsObjectBrowser.TabIndex = 1;

            //
            // tsbExpandAll
            //
            this.tsbExpandAll.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbExpandAll.Name = "tsbExpandAll";
            this.tsbExpandAll.Text = "Expand All";

            //
            // tsbCollapseAll
            //
            this.tsbCollapseAll.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbCollapseAll.Name = "tsbCollapseAll";
            this.tsbCollapseAll.Text = "Collapse All";

            //
            // tsbSynchronise
            //
            this.tsbSynchronise.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbSynchronise.Name = "tsbSynchronise";
            this.tsbSynchronise.Text = "Sync";

            //
            // tvwObjectBrowser
            //
            this.tvwObjectBrowser.ContextMenuStrip =
                this.cmsObjectBrowser;
            this.tvwObjectBrowser.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.tvwObjectBrowser.HideSelection = false;
            this.tvwObjectBrowser.Name = "tvwObjectBrowser";
            this.tvwObjectBrowser.ShowNodeToolTips = true;
            this.tvwObjectBrowser.TabIndex = 2;

            //
            // pnlBrowserOptions
            //
            this.pnlBrowserOptions.BackColor =
                System.Drawing.SystemColors.Control;
            this.pnlBrowserOptions.Controls.Add(
                this.chkShowNonPublicTypes);
            this.pnlBrowserOptions.Controls.Add(
                this.chkShowInheritedMembers);
            this.pnlBrowserOptions.Controls.Add(
                this.chkShowObsoleteMembers);
            this.pnlBrowserOptions.Dock =
                System.Windows.Forms.DockStyle.Bottom;
            this.pnlBrowserOptions.Name = "pnlBrowserOptions";
            this.pnlBrowserOptions.Size =
                new System.Drawing.Size(290, 76);
            this.pnlBrowserOptions.TabIndex = 3;

            //
            // chkShowNonPublicTypes
            //
            this.chkShowNonPublicTypes.AutoSize = true;
            this.chkShowNonPublicTypes.Location =
                new System.Drawing.Point(6, 6);
            this.chkShowNonPublicTypes.Name =
                "chkShowNonPublicTypes";
            this.chkShowNonPublicTypes.TabIndex = 0;
            this.chkShowNonPublicTypes.Text =
                "Show non-public types and members";
            this.chkShowNonPublicTypes.UseVisualStyleBackColor = true;

            //
            // chkShowInheritedMembers
            //
            this.chkShowInheritedMembers.AutoSize = true;
            this.chkShowInheritedMembers.Checked = true;
            this.chkShowInheritedMembers.CheckState =
                System.Windows.Forms.CheckState.Checked;
            this.chkShowInheritedMembers.Location =
                new System.Drawing.Point(6, 28);
            this.chkShowInheritedMembers.Name =
                "chkShowInheritedMembers";
            this.chkShowInheritedMembers.TabIndex = 1;
            this.chkShowInheritedMembers.Text =
                "Show inherited members";
            this.chkShowInheritedMembers.UseVisualStyleBackColor = true;

            //
            // chkShowObsoleteMembers
            //
            this.chkShowObsoleteMembers.AutoSize = true;
            this.chkShowObsoleteMembers.Checked = true;
            this.chkShowObsoleteMembers.CheckState =
                System.Windows.Forms.CheckState.Checked;
            this.chkShowObsoleteMembers.Location =
                new System.Drawing.Point(6, 50);
            this.chkShowObsoleteMembers.Name =
                "chkShowObsoleteMembers";
            this.chkShowObsoleteMembers.TabIndex = 2;
            this.chkShowObsoleteMembers.Text =
                "Show obsolete members";
            this.chkShowObsoleteMembers.UseVisualStyleBackColor = true;

            //
            // spcReference
            //
            this.spcReference.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.spcReference.FixedPanel =
                System.Windows.Forms.FixedPanel.None;
            this.spcReference.IsSplitterFixed = false;
            this.spcReference.Name = "spcReference";
            this.spcReference.Orientation =
                System.Windows.Forms.Orientation.Horizontal;

            //
            // spcReference.Panel1
            //
            this.spcReference.Panel1.Controls.Add(this.lvwMembers);
            this.spcReference.Panel1.Controls.Add(this.tlsMemberFilter);
            this.spcReference.Panel1.Controls.Add(this.lblMemberExplorer);

            //
            // spcReference.Panel2
            //
            this.spcReference.Panel2.Controls.Add(this.tabReference);

            this.spcReference.Size =
                new System.Drawing.Size(880, 516);
            this.spcReference.SplitterDistance = 200;
            this.spcReference.SplitterWidth = 6;
            this.spcReference.Panel1MinSize = 100;
            this.spcReference.Panel2MinSize = 130;
            this.spcReference.TabIndex = 0;

            //
            // lblMemberExplorer
            //
            this.lblMemberExplorer.BackColor =
                System.Drawing.SystemColors.ControlLight;
            this.lblMemberExplorer.Dock =
                System.Windows.Forms.DockStyle.Top;
            this.lblMemberExplorer.Font =
                new System.Drawing.Font(
                    "Microsoft Sans Serif",
                    8.25F,
                    System.Drawing.FontStyle.Bold);
            this.lblMemberExplorer.Name = "lblMemberExplorer";
            this.lblMemberExplorer.Padding =
                new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lblMemberExplorer.Size =
                new System.Drawing.Size(880, 24);
            this.lblMemberExplorer.TabIndex = 0;
            this.lblMemberExplorer.Text =
                "Type and Member Explorer";
            this.lblMemberExplorer.TextAlign =
                System.Drawing.ContentAlignment.MiddleLeft;

            //
            // tlsMemberFilter
            //
            this.tlsMemberFilter.GripStyle =
                System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsMemberFilter.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[]
                {
                    this.tsbAllMembers,
                    this.tsbConstructors,
                    this.tsbMethods,
                    this.tsbProperties,
                    this.tsbFields,
                    this.tsbEvents,
                    this.tsbNestedTypes
                });
            this.tlsMemberFilter.Name = "tlsMemberFilter";
            this.tlsMemberFilter.TabIndex = 1;

            //
            // tsbAllMembers
            //
            this.tsbAllMembers.Checked = true;
            this.tsbAllMembers.CheckState =
                System.Windows.Forms.CheckState.Checked;
            this.tsbAllMembers.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbAllMembers.Name = "tsbAllMembers";
            this.tsbAllMembers.Text = "All Members";

            //
            // tsbConstructors
            //
            this.tsbConstructors.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbConstructors.Name = "tsbConstructors";
            this.tsbConstructors.Text = "Constructors";

            //
            // tsbMethods
            //
            this.tsbMethods.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbMethods.Name = "tsbMethods";
            this.tsbMethods.Text = "Methods";

            //
            // tsbProperties
            //
            this.tsbProperties.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbProperties.Name = "tsbProperties";
            this.tsbProperties.Text = "Properties";

            //
            // tsbFields
            //
            this.tsbFields.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbFields.Name = "tsbFields";
            this.tsbFields.Text = "Fields";

            //
            // tsbEvents
            //
            this.tsbEvents.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbEvents.Name = "tsbEvents";
            this.tsbEvents.Text = "Events";

            //
            // tsbNestedTypes
            //
            this.tsbNestedTypes.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbNestedTypes.Name = "tsbNestedTypes";
            this.tsbNestedTypes.Text = "Nested Types";

            //
            // lvwMembers
            //
            this.lvwMembers.AllowColumnReorder = true;
            this.lvwMembers.Columns.AddRange(
                new System.Windows.Forms.ColumnHeader[]
                {
                    this.colMemberName,
                    this.colMemberType,
                    this.colReturnType,
                    this.colAccess,
                    this.colDeclaredIn
                });
            this.lvwMembers.ContextMenuStrip = this.cmsMembers;
            this.lvwMembers.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.lvwMembers.FullRowSelect = true;
            this.lvwMembers.HideSelection = false;
            this.lvwMembers.MultiSelect = false;
            this.lvwMembers.Name = "lvwMembers";
            this.lvwMembers.ShowItemToolTips = true;
            this.lvwMembers.TabIndex = 2;
            this.lvwMembers.UseCompatibleStateImageBehavior = false;
            this.lvwMembers.View =
                System.Windows.Forms.View.Details;

            //
            // colMemberName
            //
            this.colMemberName.Text = "Member Name";
            this.colMemberName.Width = 250;

            //
            // colMemberType
            //
            this.colMemberType.Text = "Member Type";
            this.colMemberType.Width = 115;

            //
            // colReturnType
            //
            this.colReturnType.Text = "Return Type";
            this.colReturnType.Width = 160;

            //
            // colAccess
            //
            this.colAccess.Text = "Access";
            this.colAccess.Width = 100;

            //
            // colDeclaredIn
            //
            this.colDeclaredIn.Text = "Declared In";
            this.colDeclaredIn.Width = 240;

            //
            // tabReference
            //
            this.tabReference.Controls.Add(this.tpgOverview);
            this.tabReference.Controls.Add(this.tpgSignature);
            this.tabReference.Controls.Add(this.tpgParameters);
            this.tabReference.Controls.Add(this.tpgReturns);
            this.tabReference.Controls.Add(this.tpgExceptions);
            this.tabReference.Controls.Add(this.tpgExamples);
            this.tabReference.Controls.Add(this.tpgInheritance);
            this.tabReference.Controls.Add(this.tpgMetadata);
            this.tabReference.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.tabReference.Name = "tabReference";
            this.tabReference.SelectedIndex = 0;
            this.tabReference.TabIndex = 0;

            //
            // tpgOverview
            //
            this.tpgOverview.Controls.Add(this.rtbOverview);
            this.tpgOverview.Name = "tpgOverview";
            this.tpgOverview.Padding =
                new System.Windows.Forms.Padding(3);
            this.tpgOverview.TabIndex = 0;
            this.tpgOverview.Text = "Overview";
            this.tpgOverview.UseVisualStyleBackColor = true;

            //
            // rtbOverview
            //
            this.rtbOverview.BackColor =
                System.Drawing.Color.White;
            this.rtbOverview.BorderStyle =
                System.Windows.Forms.BorderStyle.None;
            this.rtbOverview.DetectUrls = true;
            this.rtbOverview.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.rtbOverview.Font =
                new System.Drawing.Font("Segoe UI", 10F);
            this.rtbOverview.Name = "rtbOverview";
            this.rtbOverview.ReadOnly = true;
            this.rtbOverview.TabIndex = 0;
            this.rtbOverview.WordWrap = true;

            this.rtbOverview.Rtf =
                @"{\rtf1\ansi\deff0" +
                @"{\fonttbl{\f0 Segoe UI;}}" +
                @"{\colortbl;\red35\green52\blue75;" +
                @"\red100\green100\blue100;}" +
                @"\viewkind4\uc1\pard\li180\ri180\sa160" +
                @"\f0\fs36\b\cf1 Odyssey SDK Reference\par" +
                @"\fs20\b0\cf0 Select a namespace, type or " +
                @"member to view its technical reference.\par" +
                @"\par" +
                @"\fs24\b\cf1 Available Reference Information\par" +
                @"\fs20\b0\cf0 Assembly and namespace information\par" +
                @"Class declarations and member signatures\par" +
                @"Parameters, return values and exceptions\par" +
                @"SDK usage examples and inheritance information\par" +
                @"\par" +
                @"\cf2 No SDK assembly has been loaded.\par" +
                @"}";

            //
            // tpgSignature
            //
            this.tpgSignature.Controls.Add(this.rtbSignature);
            this.tpgSignature.Name = "tpgSignature";
            this.tpgSignature.Padding =
                new System.Windows.Forms.Padding(3);
            this.tpgSignature.TabIndex = 1;
            this.tpgSignature.Text = "Signature";
            this.tpgSignature.UseVisualStyleBackColor = true;

            //
            // rtbSignature
            //
            this.rtbSignature.BackColor =
                System.Drawing.Color.White;
            this.rtbSignature.BorderStyle =
                System.Windows.Forms.BorderStyle.FixedSingle;
            this.rtbSignature.ContextMenuStrip = this.cmsCode;
            this.rtbSignature.DetectUrls = false;
            this.rtbSignature.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.rtbSignature.Font =
                new System.Drawing.Font("Consolas", 10F);
            this.rtbSignature.Name = "rtbSignature";
            this.rtbSignature.ReadOnly = true;
            this.rtbSignature.ScrollBars =
                System.Windows.Forms.RichTextBoxScrollBars.Both;
            this.rtbSignature.TabIndex = 0;
            this.rtbSignature.Text =
                "// Select a type or member to view its signature.";
            this.rtbSignature.WordWrap = false;

            //
            // tpgParameters
            //
            this.tpgParameters.Controls.Add(this.lvwParameters);
            this.tpgParameters.Name = "tpgParameters";
            this.tpgParameters.Padding =
                new System.Windows.Forms.Padding(3);
            this.tpgParameters.TabIndex = 2;
            this.tpgParameters.Text = "Parameters";
            this.tpgParameters.UseVisualStyleBackColor = true;

            //
            // lvwParameters
            //
            this.lvwParameters.Columns.AddRange(
                new System.Windows.Forms.ColumnHeader[]
                {
                    this.colParameterName,
                    this.colParameterType,
                    this.colParameterModifier,
                    this.colParameterDefault,
                    this.colParameterDescription
                });
            this.lvwParameters.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.lvwParameters.FullRowSelect = true;
            this.lvwParameters.GridLines = true;
            this.lvwParameters.HideSelection = false;
            this.lvwParameters.MultiSelect = false;
            this.lvwParameters.Name = "lvwParameters";
            this.lvwParameters.ShowItemToolTips = true;
            this.lvwParameters.TabIndex = 0;
            this.lvwParameters.UseCompatibleStateImageBehavior = false;
            this.lvwParameters.View =
                System.Windows.Forms.View.Details;

            //
            // colParameterName
            //
            this.colParameterName.Text = "Parameter";
            this.colParameterName.Width = 150;

            //
            // colParameterType
            //
            this.colParameterType.Text = "Data Type";
            this.colParameterType.Width = 150;

            //
            // colParameterModifier
            //
            this.colParameterModifier.Text = "Modifier";
            this.colParameterModifier.Width = 90;

            //
            // colParameterDefault
            //
            this.colParameterDefault.Text = "Default Value";
            this.colParameterDefault.Width = 110;

            //
            // colParameterDescription
            //
            this.colParameterDescription.Text = "Description";
            this.colParameterDescription.Width = 360;

            //
            // tpgReturns
            //
            this.tpgReturns.Controls.Add(this.rtbReturns);
            this.tpgReturns.Name = "tpgReturns";
            this.tpgReturns.Padding =
                new System.Windows.Forms.Padding(3);
            this.tpgReturns.TabIndex = 3;
            this.tpgReturns.Text = "Returns";
            this.tpgReturns.UseVisualStyleBackColor = true;

            //
            // rtbReturns
            //
            this.rtbReturns.BackColor =
                System.Drawing.Color.White;
            this.rtbReturns.BorderStyle =
                System.Windows.Forms.BorderStyle.None;
            this.rtbReturns.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.rtbReturns.Font =
                new System.Drawing.Font("Segoe UI", 10F);
            this.rtbReturns.Name = "rtbReturns";
            this.rtbReturns.ReadOnly = true;
            this.rtbReturns.TabIndex = 0;
            this.rtbReturns.Text =
                "No return value information is available.";

            //
            // tpgExceptions
            //
            this.tpgExceptions.Controls.Add(this.lvwExceptions);
            this.tpgExceptions.Name = "tpgExceptions";
            this.tpgExceptions.Padding =
                new System.Windows.Forms.Padding(3);
            this.tpgExceptions.TabIndex = 4;
            this.tpgExceptions.Text = "Exceptions";
            this.tpgExceptions.UseVisualStyleBackColor = true;

            //
            // lvwExceptions
            //
            this.lvwExceptions.Columns.AddRange(
                new System.Windows.Forms.ColumnHeader[]
                {
                    this.colExceptionType,
                    this.colExceptionDescription
                });
            this.lvwExceptions.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.lvwExceptions.FullRowSelect = true;
            this.lvwExceptions.GridLines = true;
            this.lvwExceptions.HideSelection = false;
            this.lvwExceptions.MultiSelect = false;
            this.lvwExceptions.Name = "lvwExceptions";
            this.lvwExceptions.ShowItemToolTips = true;
            this.lvwExceptions.TabIndex = 0;
            this.lvwExceptions.UseCompatibleStateImageBehavior = false;
            this.lvwExceptions.View =
                System.Windows.Forms.View.Details;

            //
            // colExceptionType
            //
            this.colExceptionType.Text = "Exception Type";
            this.colExceptionType.Width = 250;

            //
            // colExceptionDescription
            //
            this.colExceptionDescription.Text = "Condition";
            this.colExceptionDescription.Width = 610;

            //
            // tpgExamples
            //
            this.tpgExamples.Controls.Add(this.rtbExamples);
            this.tpgExamples.Controls.Add(this.pnlExampleOptions);
            this.tpgExamples.Name = "tpgExamples";
            this.tpgExamples.Padding =
                new System.Windows.Forms.Padding(3);
            this.tpgExamples.TabIndex = 5;
            this.tpgExamples.Text = "Examples";
            this.tpgExamples.UseVisualStyleBackColor = true;

            //
            // pnlExampleOptions
            //
            this.pnlExampleOptions.Controls.Add(this.lblExample);
            this.pnlExampleOptions.Controls.Add(this.cboExample);
            this.pnlExampleOptions.Controls.Add(this.lblLanguage);
            this.pnlExampleOptions.Controls.Add(this.cboLanguage);
            this.pnlExampleOptions.Controls.Add(this.btnCopyExample);
            this.pnlExampleOptions.Controls.Add(this.btnSaveExample);
            this.pnlExampleOptions.Dock =
                System.Windows.Forms.DockStyle.Top;
            this.pnlExampleOptions.Name = "pnlExampleOptions";
            this.pnlExampleOptions.Size =
                new System.Drawing.Size(866, 36);
            this.pnlExampleOptions.TabIndex = 0;

            //
            // lblExample
            //
            this.lblExample.AutoSize = true;
            this.lblExample.Location =
                new System.Drawing.Point(4, 11);
            this.lblExample.Name = "lblExample";
            this.lblExample.TabIndex = 0;
            this.lblExample.Text = "Example:";

            //
            // cboExample
            //
            this.cboExample.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;
            this.cboExample.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboExample.FormattingEnabled = true;
            this.cboExample.Items.AddRange(
                new object[]
                {
                    "No examples available"
                });
            this.cboExample.Location =
                new System.Drawing.Point(62, 7);
            this.cboExample.Name = "cboExample";
            this.cboExample.Size =
                new System.Drawing.Size(430, 21);
            this.cboExample.TabIndex = 1;

            //
            // lblLanguage
            //
            this.lblLanguage.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right;
            this.lblLanguage.AutoSize = true;
            this.lblLanguage.Location =
                new System.Drawing.Point(500, 11);
            this.lblLanguage.Name = "lblLanguage";
            this.lblLanguage.TabIndex = 2;
            this.lblLanguage.Text = "Language:";

            //
            // cboLanguage
            //
            this.cboLanguage.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right;
            this.cboLanguage.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLanguage.FormattingEnabled = true;
            this.cboLanguage.Items.AddRange(
                new object[]
                {
                    "C#"
                });
            this.cboLanguage.Location =
                new System.Drawing.Point(564, 7);
            this.cboLanguage.Name = "cboLanguage";
            this.cboLanguage.Size =
                new System.Drawing.Size(90, 21);
            this.cboLanguage.TabIndex = 3;

            //
            // btnCopyExample
            //
            this.btnCopyExample.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right;
            this.btnCopyExample.Location =
                new System.Drawing.Point(662, 5);
            this.btnCopyExample.Name = "btnCopyExample";
            this.btnCopyExample.Size =
                new System.Drawing.Size(96, 25);
            this.btnCopyExample.TabIndex = 4;
            this.btnCopyExample.Text = "Copy Example";
            this.btnCopyExample.UseVisualStyleBackColor = true;

            //
            // btnSaveExample
            //
            this.btnSaveExample.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right;
            this.btnSaveExample.Location =
                new System.Drawing.Point(764, 5);
            this.btnSaveExample.Name = "btnSaveExample";
            this.btnSaveExample.Size =
                new System.Drawing.Size(98, 25);
            this.btnSaveExample.TabIndex = 5;
            this.btnSaveExample.Text = "Save Example";
            this.btnSaveExample.UseVisualStyleBackColor = true;

            //
            // rtbExamples
            //
            this.rtbExamples.BackColor =
                System.Drawing.Color.FromArgb(30, 30, 30);
            this.rtbExamples.BorderStyle =
                System.Windows.Forms.BorderStyle.FixedSingle;
            this.rtbExamples.ContextMenuStrip = this.cmsCode;
            this.rtbExamples.DetectUrls = false;
            this.rtbExamples.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.rtbExamples.Font =
                new System.Drawing.Font("Consolas", 10F);
            this.rtbExamples.ForeColor =
                System.Drawing.Color.FromArgb(220, 220, 220);
            this.rtbExamples.Name = "rtbExamples";
            this.rtbExamples.ReadOnly = true;
            this.rtbExamples.ScrollBars =
                System.Windows.Forms.RichTextBoxScrollBars.Both;
            this.rtbExamples.TabIndex = 1;
            this.rtbExamples.Text =
                "// Odyssey SDK Function Examples\r\n" +
                "//\r\n" +
                "// Select an SDK member to view available examples.";
            this.rtbExamples.WordWrap = false;

            //
            // tpgInheritance
            //
            this.tpgInheritance.Controls.Add(this.spcInheritance);
            this.tpgInheritance.Name = "tpgInheritance";
            this.tpgInheritance.Padding =
                new System.Windows.Forms.Padding(3);
            this.tpgInheritance.TabIndex = 6;
            this.tpgInheritance.Text = "Inheritance";
            this.tpgInheritance.UseVisualStyleBackColor = true;

            //
            // spcInheritance
            //
            this.spcInheritance.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.spcInheritance.FixedPanel =
                System.Windows.Forms.FixedPanel.None;
            this.spcInheritance.IsSplitterFixed = false;
            this.spcInheritance.Name = "spcInheritance";

            //
            // spcInheritance.Panel1
            //
            this.spcInheritance.Panel1.Controls.Add(
                this.tvwInheritance);
            this.spcInheritance.Panel1.Controls.Add(
                this.lblInheritanceHierarchy);

            //
            // spcInheritance.Panel2
            //
            this.spcInheritance.Panel2.Controls.Add(
                this.lvwInterfaces);
            this.spcInheritance.Panel2.Controls.Add(
                this.lblImplementedInterfaces);

            this.spcInheritance.Size =
                new System.Drawing.Size(866, 278);
            this.spcInheritance.SplitterDistance = 340;
            this.spcInheritance.SplitterWidth = 6;
            this.spcInheritance.Panel1MinSize = 120;
            this.spcInheritance.Panel2MinSize = 150;
            this.spcInheritance.TabIndex = 0;

            //
            // lblInheritanceHierarchy
            //
            this.lblInheritanceHierarchy.BackColor =
                System.Drawing.SystemColors.ControlLight;
            this.lblInheritanceHierarchy.Dock =
                System.Windows.Forms.DockStyle.Top;
            this.lblInheritanceHierarchy.Font =
                new System.Drawing.Font(
                    "Microsoft Sans Serif",
                    8.25F,
                    System.Drawing.FontStyle.Bold);
            this.lblInheritanceHierarchy.Name =
                "lblInheritanceHierarchy";
            this.lblInheritanceHierarchy.Size =
                new System.Drawing.Size(340, 24);
            this.lblInheritanceHierarchy.TabIndex = 0;
            this.lblInheritanceHierarchy.Text =
                "Inheritance Hierarchy";
            this.lblInheritanceHierarchy.TextAlign =
                System.Drawing.ContentAlignment.MiddleLeft;

            //
            // tvwInheritance
            //
            this.tvwInheritance.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.tvwInheritance.HideSelection = false;
            this.tvwInheritance.Name = "tvwInheritance";
            this.tvwInheritance.ShowNodeToolTips = true;
            this.tvwInheritance.TabIndex = 1;

            //
            // lblImplementedInterfaces
            //
            this.lblImplementedInterfaces.BackColor =
                System.Drawing.SystemColors.ControlLight;
            this.lblImplementedInterfaces.Dock =
                System.Windows.Forms.DockStyle.Top;
            this.lblImplementedInterfaces.Font =
                new System.Drawing.Font(
                    "Microsoft Sans Serif",
                    8.25F,
                    System.Drawing.FontStyle.Bold);
            this.lblImplementedInterfaces.Name =
                "lblImplementedInterfaces";
            this.lblImplementedInterfaces.Size =
                new System.Drawing.Size(520, 24);
            this.lblImplementedInterfaces.TabIndex = 0;
            this.lblImplementedInterfaces.Text =
                "Implemented Interfaces";
            this.lblImplementedInterfaces.TextAlign =
                System.Drawing.ContentAlignment.MiddleLeft;

            //
            // lvwInterfaces
            //
            this.lvwInterfaces.Columns.AddRange(
                new System.Windows.Forms.ColumnHeader[]
                {
                    this.colInterfaceName,
                    this.colInterfaceNamespace
                });
            this.lvwInterfaces.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.lvwInterfaces.FullRowSelect = true;
            this.lvwInterfaces.HideSelection = false;
            this.lvwInterfaces.MultiSelect = false;
            this.lvwInterfaces.Name = "lvwInterfaces";
            this.lvwInterfaces.TabIndex = 1;
            this.lvwInterfaces.UseCompatibleStateImageBehavior = false;
            this.lvwInterfaces.View =
                System.Windows.Forms.View.Details;

            //
            // colInterfaceName
            //
            this.colInterfaceName.Text = "Interface";
            this.colInterfaceName.Width = 200;

            //
            // colInterfaceNamespace
            //
            this.colInterfaceNamespace.Text = "Namespace";
            this.colInterfaceNamespace.Width = 300;

            //
            // tpgMetadata
            //
            this.tpgMetadata.Controls.Add(this.prgMetadata);
            this.tpgMetadata.Name = "tpgMetadata";
            this.tpgMetadata.Padding =
                new System.Windows.Forms.Padding(3);
            this.tpgMetadata.TabIndex = 7;
            this.tpgMetadata.Text = "Metadata";
            this.tpgMetadata.UseVisualStyleBackColor = true;

            //
            // prgMetadata
            //
            this.prgMetadata.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.prgMetadata.HelpVisible = true;
            this.prgMetadata.Name = "prgMetadata";
            this.prgMetadata.PropertySort =
                System.Windows.Forms.PropertySort.Categorized;
            this.prgMetadata.TabIndex = 0;
            this.prgMetadata.ToolbarVisible = true;

            //
            // cmsObjectBrowser
            //
            this.cmsObjectBrowser.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[]
                {
                    this.mnuBrowserOpen,
                    this.mnuBrowserSeparator1,
                    this.mnuBrowserExpand,
                    this.mnuBrowserCollapse,
                    this.mnuBrowserSeparator2,
                    this.mnuBrowserCopyName,
                    this.mnuBrowserCopyFullName,
                    this.mnuBrowserOpenSource,
                    this.mnuBrowserProperties
                });
            this.cmsObjectBrowser.Name = "cmsObjectBrowser";

            //
            // mnuBrowserOpen
            //
            this.mnuBrowserOpen.Name = "mnuBrowserOpen";
            this.mnuBrowserOpen.Text = "View Reference";

            //
            // mnuBrowserSeparator1
            //
            this.mnuBrowserSeparator1.Name = "mnuBrowserSeparator1";

            //
            // mnuBrowserExpand
            //
            this.mnuBrowserExpand.Name = "mnuBrowserExpand";
            this.mnuBrowserExpand.Text = "Expand";

            //
            // mnuBrowserCollapse
            //
            this.mnuBrowserCollapse.Name = "mnuBrowserCollapse";
            this.mnuBrowserCollapse.Text = "Collapse";

            //
            // mnuBrowserSeparator2
            //
            this.mnuBrowserSeparator2.Name = "mnuBrowserSeparator2";

            //
            // mnuBrowserCopyName
            //
            this.mnuBrowserCopyName.Name = "mnuBrowserCopyName";
            this.mnuBrowserCopyName.Text = "Copy Name";

            //
            // mnuBrowserCopyFullName
            //
            this.mnuBrowserCopyFullName.Name =
                "mnuBrowserCopyFullName";
            this.mnuBrowserCopyFullName.Text =
                "Copy Fully Qualified Name";

            //
            // mnuBrowserOpenSource
            //
            this.mnuBrowserOpenSource.Name =
                "mnuBrowserOpenSource";
            this.mnuBrowserOpenSource.Text = "Open Source";

            //
            // mnuBrowserProperties
            //
            this.mnuBrowserProperties.Name =
                "mnuBrowserProperties";
            this.mnuBrowserProperties.Text = "Properties";

            //
            // cmsMembers
            //
            this.cmsMembers.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[]
                {
                    this.mnuMemberViewReference,
                    this.mnuMemberViewExamples,
                    this.mnuMemberSeparator1,
                    this.mnuMemberCopyName,
                    this.mnuMemberCopySignature,
                    this.mnuMemberCopyReference,
                    this.mnuMemberSeparator2,
                    this.mnuMemberOpenSource,
                    this.mnuMemberProperties
                });
            this.cmsMembers.Name = "cmsMembers";

            //
            // mnuMemberViewReference
            //
            this.mnuMemberViewReference.Name =
                "mnuMemberViewReference";
            this.mnuMemberViewReference.Text = "View Reference";

            //
            // mnuMemberViewExamples
            //
            this.mnuMemberViewExamples.Name =
                "mnuMemberViewExamples";
            this.mnuMemberViewExamples.Text = "View Examples";

            //
            // mnuMemberSeparator1
            //
            this.mnuMemberSeparator1.Name = "mnuMemberSeparator1";

            //
            // mnuMemberCopyName
            //
            this.mnuMemberCopyName.Name = "mnuMemberCopyName";
            this.mnuMemberCopyName.Text = "Copy Member Name";

            //
            // mnuMemberCopySignature
            //
            this.mnuMemberCopySignature.Name =
                "mnuMemberCopySignature";
            this.mnuMemberCopySignature.Text = "Copy Signature";

            //
            // mnuMemberCopyReference
            //
            this.mnuMemberCopyReference.Name =
                "mnuMemberCopyReference";
            this.mnuMemberCopyReference.Text =
                "Copy Full Reference";

            //
            // mnuMemberSeparator2
            //
            this.mnuMemberSeparator2.Name = "mnuMemberSeparator2";

            //
            // mnuMemberOpenSource
            //
            this.mnuMemberOpenSource.Name =
                "mnuMemberOpenSource";
            this.mnuMemberOpenSource.Text = "Open Source";

            //
            // mnuMemberProperties
            //
            this.mnuMemberProperties.Name =
                "mnuMemberProperties";
            this.mnuMemberProperties.Text = "Properties";

            //
            // cmsCode
            //
            this.cmsCode.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[]
                {
                    this.mnuCodeCopy,
                    this.mnuCodeSelectAll,
                    this.mnuCodeSeparator1,
                    this.mnuCodeSaveAs
                });
            this.cmsCode.Name = "cmsCode";

            //
            // mnuCodeCopy
            //
            this.mnuCodeCopy.Name = "mnuCodeCopy";
            this.mnuCodeCopy.Text = "Copy";

            //
            // mnuCodeSelectAll
            //
            this.mnuCodeSelectAll.Name = "mnuCodeSelectAll";
            this.mnuCodeSelectAll.Text = "Select All";

            //
            // mnuCodeSeparator1
            //
            this.mnuCodeSeparator1.Name = "mnuCodeSeparator1";

            //
            // mnuCodeSaveAs
            //
            this.mnuCodeSaveAs.Name = "mnuCodeSaveAs";
            this.mnuCodeSaveAs.Text = "Save As...";

            //
            // lblSeparator
            //
            this.lblSeparator.Anchor =
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;
            this.lblSeparator.BorderStyle =
                System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblSeparator.Location =
                new System.Drawing.Point(12, 674);
            this.lblSeparator.Name = "lblSeparator";
            this.lblSeparator.Size =
                new System.Drawing.Size(1176, 2);
            this.lblSeparator.TabIndex = 4;

            //
            // btnSDKDocumentation
            //
            this.btnSDKDocumentation.Anchor =
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left;
            this.btnSDKDocumentation.Location =
                new System.Drawing.Point(12, 684);
            this.btnSDKDocumentation.Name =
                "btnSDKDocumentation";
            this.btnSDKDocumentation.Size =
                new System.Drawing.Size(145, 28);
            this.btnSDKDocumentation.TabIndex = 5;
            this.btnSDKDocumentation.Text = "SDK Documentation";
            this.btnSDKDocumentation.UseVisualStyleBackColor = true;

            //
            // btnGenerateReference
            //
            this.btnGenerateReference.Anchor =
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left;
            this.btnGenerateReference.Location =
                new System.Drawing.Point(165, 684);
            this.btnGenerateReference.Name =
                "btnGenerateReference";
            this.btnGenerateReference.Size =
                new System.Drawing.Size(145, 28);
            this.btnGenerateReference.TabIndex = 6;
            this.btnGenerateReference.Text = "Generate Reference";
            this.btnGenerateReference.UseVisualStyleBackColor = true;

            //
            // btnExportReference
            //
            this.btnExportReference.Anchor =
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left;
            this.btnExportReference.Location =
                new System.Drawing.Point(318, 684);
            this.btnExportReference.Name = "btnExportReference";
            this.btnExportReference.Size =
                new System.Drawing.Size(145, 28);
            this.btnExportReference.TabIndex = 7;
            this.btnExportReference.Text = "Export Reference";
            this.btnExportReference.UseVisualStyleBackColor = true;

            //
            // btnCancelOperation
            //
            this.btnCancelOperation.Anchor =
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Right;
            this.btnCancelOperation.Location =
                new System.Drawing.Point(940, 684);
            this.btnCancelOperation.Name = "btnCancelOperation";
            this.btnCancelOperation.Size =
                new System.Drawing.Size(132, 28);
            this.btnCancelOperation.TabIndex = 8;
            this.btnCancelOperation.Text = "Cancel Operation";
            this.btnCancelOperation.UseVisualStyleBackColor = true;

            //
            // btnClose
            //
            this.btnClose.Anchor =
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Right;
            this.btnClose.DialogResult =
                System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.Location =
                new System.Drawing.Point(1080, 684);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size =
                new System.Drawing.Size(108, 28);
            this.btnClose.TabIndex = 9;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;

            //
            // stsReference
            //
            this.stsReference.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[]
                {
                    this.stlStatus,
                    this.stlAssemblyCount,
                    this.stlNamespaceCount,
                    this.stlTypeCount,
                    this.stlMemberCount,
                    this.stpReferenceProgress
                });
            this.stsReference.Location =
                new System.Drawing.Point(0, 718);
            this.stsReference.Name = "stsReference";
            this.stsReference.Size =
                new System.Drawing.Size(1200, 22);
            this.stsReference.TabIndex = 10;

            //
            // stlStatus
            //
            this.stlStatus.Name = "stlStatus";
            this.stlStatus.Spring = true;
            this.stlStatus.Text = "Ready";
            this.stlStatus.TextAlign =
                System.Drawing.ContentAlignment.MiddleLeft;

            //
            // stlAssemblyCount
            //
            this.stlAssemblyCount.Name = "stlAssemblyCount";
            this.stlAssemblyCount.Text = "Assemblies: 0";

            //
            // stlNamespaceCount
            //
            this.stlNamespaceCount.Name = "stlNamespaceCount";
            this.stlNamespaceCount.Text = "Namespaces: 0";

            //
            // stlTypeCount
            //
            this.stlTypeCount.Name = "stlTypeCount";
            this.stlTypeCount.Text = "Types: 0";

            //
            // stlMemberCount
            //
            this.stlMemberCount.Name = "stlMemberCount";
            this.stlMemberCount.Text = "Members: 0";

            //
            // stpReferenceProgress
            //
            this.stpReferenceProgress.Name =
                "stpReferenceProgress";
            this.stpReferenceProgress.Size =
                new System.Drawing.Size(140, 16);

            //
            // ofdAssembly
            //
            this.ofdAssembly.AddExtension = false;
            this.ofdAssembly.CheckFileExists = true;
            this.ofdAssembly.CheckPathExists = true;
            this.ofdAssembly.Filter =
                ".NET Assemblies (*.dll;*.exe)|*.dll;*.exe|" +
                "Dynamic Link Libraries (*.dll)|*.dll|" +
                "Executable Assemblies (*.exe)|*.exe|" +
                "All Files (*.*)|*.*";
            this.ofdAssembly.Multiselect = true;
            this.ofdAssembly.RestoreDirectory = true;
            this.ofdAssembly.Title = "Load SDK Assembly";
            this.ofdAssembly.ValidateNames = true;

            //
            // ofdXMLDocumentation
            //
            this.ofdXMLDocumentation.CheckFileExists = true;
            this.ofdXMLDocumentation.CheckPathExists = true;
            this.ofdXMLDocumentation.Filter =
                "XML Documentation (*.xml)|*.xml|" +
                "All Files (*.*)|*.*";
            this.ofdXMLDocumentation.RestoreDirectory = true;
            this.ofdXMLDocumentation.Title =
                "Load SDK XML Documentation";

            //
            // sfdReference
            //
            this.sfdReference.AddExtension = true;
            this.sfdReference.DefaultExt = "md";
            this.sfdReference.FileName = "OdysseySDKReference";
            this.sfdReference.Filter =
                "Markdown Documents (*.md)|*.md|" +
                "HTML Documents (*.html)|*.html|" +
                "XML Documents (*.xml)|*.xml|" +
                "JSON Documents (*.json)|*.json|" +
                "Text Documents (*.txt)|*.txt";
            this.sfdReference.OverwritePrompt = true;
            this.sfdReference.RestoreDirectory = true;
            this.sfdReference.Title = "Export SDK Reference";

            //
            // sfdExample
            //
            this.sfdExample.AddExtension = true;
            this.sfdExample.DefaultExt = "cs";
            this.sfdExample.FileName = "OdysseySDKExample";
            this.sfdExample.Filter =
                "C# Source Files (*.cs)|*.cs|" +
                "Text Documents (*.txt)|*.txt";
            this.sfdExample.OverwritePrompt = true;
            this.sfdExample.RestoreDirectory = true;
            this.sfdExample.Title = "Save SDK Code Example";

            //
            // fbdReferenceDirectory
            //
            this.fbdReferenceDirectory.Description =
                "Select the SDK reference output directory.";
            this.fbdReferenceDirectory.ShowNewFolderButton = true;

            //
            // ttpReference
            //
            this.ttpReference.AutoPopDelay = 5000;
            this.ttpReference.InitialDelay = 500;
            this.ttpReference.ReshowDelay = 100;
            this.ttpReference.ShowAlways = true;

            this.ttpReference.SetToolTip(
                this.cboAssembly,
                "Select an assembly to inspect.");

            this.ttpReference.SetToolTip(
                this.txtSearch,
                "Search namespaces, types, members or documentation.");

            this.ttpReference.SetToolTip(
                this.cboSearchType,
                "Restrict the search to a particular reference category.");

            this.ttpReference.SetToolTip(
                this.chkShowNonPublicTypes,
                "Include non-public types and members.");

            this.ttpReference.SetToolTip(
                this.chkShowInheritedMembers,
                "Include members inherited from base types.");

            this.ttpReference.SetToolTip(
                this.chkShowObsoleteMembers,
                "Include members marked with ObsoleteAttribute.");

            this.ttpReference.SetToolTip(
                this.btnGenerateReference,
                "Generate reference information from SDK metadata.");

            this.ttpReference.SetToolTip(
                this.btnExportReference,
                "Export the generated SDK reference.");

            this.ttpReference.SetToolTip(
                this.btnSDKDocumentation,
                "Open the Odyssey Documentation Centre.");

            //
            // bgwReference
            //
            this.bgwReference.WorkerReportsProgress = true;
            this.bgwReference.WorkerSupportsCancellation = true;

            //
            // OdysseySDKReferenceForm
            //
            this.AutoScaleDimensions =
                new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode =
                System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnClose;
            this.ClientSize =
                new System.Drawing.Size(1200, 740);

            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.tlsReference);
            this.Controls.Add(this.pnlSearch);
            this.Controls.Add(this.spcMain);
            this.Controls.Add(this.lblSeparator);
            this.Controls.Add(this.btnSDKDocumentation);
            this.Controls.Add(this.btnGenerateReference);
            this.Controls.Add(this.btnExportReference);
            this.Controls.Add(this.btnCancelOperation);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.stsReference);

            this.FormBorderStyle =
                System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = false;
            this.MinimumSize =
                new System.Drawing.Size(1000, 620);
            this.Name = "OdysseySDKReferenceForm";
            this.ShowInTaskbar = false;
            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Odyssey Desktop - SDK Reference";

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();

            this.tlsReference.ResumeLayout(false);
            this.tlsReference.PerformLayout();

            this.pnlSearch.ResumeLayout(false);
            this.pnlSearch.PerformLayout();

            this.spcMain.Panel1.ResumeLayout(false);
            this.spcMain.Panel1.PerformLayout();
            this.spcMain.Panel2.ResumeLayout(false);

            ((System.ComponentModel.ISupportInitialize)
                (this.spcMain)).EndInit();

            this.spcMain.ResumeLayout(false);

            this.tlsObjectBrowser.ResumeLayout(false);
            this.tlsObjectBrowser.PerformLayout();

            this.pnlBrowserOptions.ResumeLayout(false);
            this.pnlBrowserOptions.PerformLayout();

            this.spcReference.Panel1.ResumeLayout(false);
            this.spcReference.Panel1.PerformLayout();
            this.spcReference.Panel2.ResumeLayout(false);

            ((System.ComponentModel.ISupportInitialize)
                (this.spcReference)).EndInit();

            this.spcReference.ResumeLayout(false);

            this.tlsMemberFilter.ResumeLayout(false);
            this.tlsMemberFilter.PerformLayout();

            this.tabReference.ResumeLayout(false);

            this.tpgOverview.ResumeLayout(false);
            this.tpgSignature.ResumeLayout(false);
            this.tpgParameters.ResumeLayout(false);
            this.tpgReturns.ResumeLayout(false);
            this.tpgExceptions.ResumeLayout(false);
            this.tpgExamples.ResumeLayout(false);
            this.tpgInheritance.ResumeLayout(false);
            this.tpgMetadata.ResumeLayout(false);

            this.pnlExampleOptions.ResumeLayout(false);
            this.pnlExampleOptions.PerformLayout();

            this.spcInheritance.Panel1.ResumeLayout(false);
            this.spcInheritance.Panel2.ResumeLayout(false);

            ((System.ComponentModel.ISupportInitialize)
                (this.spcInheritance)).EndInit();

            this.spcInheritance.ResumeLayout(false);

            this.cmsObjectBrowser.ResumeLayout(false);
            this.cmsMembers.ResumeLayout(false);
            this.cmsCode.ResumeLayout(false);

            this.stsReference.ResumeLayout(false);
            this.stsReference.PerformLayout();

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;

        private System.Windows.Forms.ToolStrip tlsReference;
        private System.Windows.Forms.ToolStripButton tsbLoadAssembly;
        private System.Windows.Forms.ToolStripButton tsbRefresh;
        private System.Windows.Forms.ToolStripSeparator tlsSeparator1;
        private System.Windows.Forms.ToolStripButton tsbBack;
        private System.Windows.Forms.ToolStripButton tsbForward;
        private System.Windows.Forms.ToolStripButton tsbHome;
        private System.Windows.Forms.ToolStripSeparator tlsSeparator2;
        private System.Windows.Forms.ToolStripButton tsbCopySignature;
        private System.Windows.Forms.ToolStripButton tsbCopyExample;
        private System.Windows.Forms.ToolStripSeparator tlsSeparator3;
        private System.Windows.Forms.ToolStripButton tsbExportReference;
        private System.Windows.Forms.ToolStripButton tsbOpenSource;

        private System.Windows.Forms.Panel pnlSearch;
        private System.Windows.Forms.Label lblAssembly;
        private System.Windows.Forms.ComboBox cboAssembly;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.ComboBox cboSearchType;
        private System.Windows.Forms.Button btnSearch;

        private System.Windows.Forms.SplitContainer spcMain;

        private System.Windows.Forms.Label lblObjectBrowser;
        private System.Windows.Forms.ToolStrip tlsObjectBrowser;
        private System.Windows.Forms.ToolStripButton tsbExpandAll;
        private System.Windows.Forms.ToolStripButton tsbCollapseAll;
        private System.Windows.Forms.ToolStripButton tsbSynchronise;
        private System.Windows.Forms.TreeView tvwObjectBrowser;

        private System.Windows.Forms.Panel pnlBrowserOptions;
        private System.Windows.Forms.CheckBox chkShowNonPublicTypes;
        private System.Windows.Forms.CheckBox chkShowInheritedMembers;
        private System.Windows.Forms.CheckBox chkShowObsoleteMembers;

        private System.Windows.Forms.SplitContainer spcReference;

        private System.Windows.Forms.Label lblMemberExplorer;
        private System.Windows.Forms.ToolStrip tlsMemberFilter;
        private System.Windows.Forms.ToolStripButton tsbAllMembers;
        private System.Windows.Forms.ToolStripButton tsbConstructors;
        private System.Windows.Forms.ToolStripButton tsbMethods;
        private System.Windows.Forms.ToolStripButton tsbProperties;
        private System.Windows.Forms.ToolStripButton tsbFields;
        private System.Windows.Forms.ToolStripButton tsbEvents;
        private System.Windows.Forms.ToolStripButton tsbNestedTypes;

        private System.Windows.Forms.ListView lvwMembers;
        private System.Windows.Forms.ColumnHeader colMemberName;
        private System.Windows.Forms.ColumnHeader colMemberType;
        private System.Windows.Forms.ColumnHeader colReturnType;
        private System.Windows.Forms.ColumnHeader colAccess;
        private System.Windows.Forms.ColumnHeader colDeclaredIn;

        private System.Windows.Forms.TabControl tabReference;

        private System.Windows.Forms.TabPage tpgOverview;
        private System.Windows.Forms.TabPage tpgSignature;
        private System.Windows.Forms.TabPage tpgParameters;
        private System.Windows.Forms.TabPage tpgReturns;
        private System.Windows.Forms.TabPage tpgExceptions;
        private System.Windows.Forms.TabPage tpgExamples;
        private System.Windows.Forms.TabPage tpgInheritance;
        private System.Windows.Forms.TabPage tpgMetadata;

        private System.Windows.Forms.RichTextBox rtbOverview;
        private System.Windows.Forms.RichTextBox rtbSignature;

        private System.Windows.Forms.ListView lvwParameters;
        private System.Windows.Forms.ColumnHeader colParameterName;
        private System.Windows.Forms.ColumnHeader colParameterType;
        private System.Windows.Forms.ColumnHeader colParameterModifier;
        private System.Windows.Forms.ColumnHeader colParameterDefault;
        private System.Windows.Forms.ColumnHeader colParameterDescription;

        private System.Windows.Forms.RichTextBox rtbReturns;

        private System.Windows.Forms.ListView lvwExceptions;
        private System.Windows.Forms.ColumnHeader colExceptionType;
        private System.Windows.Forms.ColumnHeader colExceptionDescription;

        private System.Windows.Forms.Panel pnlExampleOptions;
        private System.Windows.Forms.Label lblExample;
        private System.Windows.Forms.ComboBox cboExample;
        private System.Windows.Forms.Label lblLanguage;
        private System.Windows.Forms.ComboBox cboLanguage;
        private System.Windows.Forms.Button btnCopyExample;
        private System.Windows.Forms.Button btnSaveExample;
        private System.Windows.Forms.RichTextBox rtbExamples;

        private System.Windows.Forms.SplitContainer spcInheritance;
        private System.Windows.Forms.Label lblInheritanceHierarchy;
        private System.Windows.Forms.TreeView tvwInheritance;
        private System.Windows.Forms.Label lblImplementedInterfaces;
        private System.Windows.Forms.ListView lvwInterfaces;
        private System.Windows.Forms.ColumnHeader colInterfaceName;
        private System.Windows.Forms.ColumnHeader colInterfaceNamespace;

        private System.Windows.Forms.PropertyGrid prgMetadata;

        private System.Windows.Forms.ContextMenuStrip cmsObjectBrowser;
        private System.Windows.Forms.ToolStripMenuItem mnuBrowserOpen;
        private System.Windows.Forms.ToolStripSeparator mnuBrowserSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuBrowserExpand;
        private System.Windows.Forms.ToolStripMenuItem mnuBrowserCollapse;
        private System.Windows.Forms.ToolStripSeparator mnuBrowserSeparator2;
        private System.Windows.Forms.ToolStripMenuItem mnuBrowserCopyName;
        private System.Windows.Forms.ToolStripMenuItem mnuBrowserCopyFullName;
        private System.Windows.Forms.ToolStripMenuItem mnuBrowserOpenSource;
        private System.Windows.Forms.ToolStripMenuItem mnuBrowserProperties;

        private System.Windows.Forms.ContextMenuStrip cmsMembers;
        private System.Windows.Forms.ToolStripMenuItem mnuMemberViewReference;
        private System.Windows.Forms.ToolStripMenuItem mnuMemberViewExamples;
        private System.Windows.Forms.ToolStripSeparator mnuMemberSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuMemberCopyName;
        private System.Windows.Forms.ToolStripMenuItem mnuMemberCopySignature;
        private System.Windows.Forms.ToolStripMenuItem mnuMemberCopyReference;
        private System.Windows.Forms.ToolStripSeparator mnuMemberSeparator2;
        private System.Windows.Forms.ToolStripMenuItem mnuMemberOpenSource;
        private System.Windows.Forms.ToolStripMenuItem mnuMemberProperties;

        private System.Windows.Forms.ContextMenuStrip cmsCode;
        private System.Windows.Forms.ToolStripMenuItem mnuCodeCopy;
        private System.Windows.Forms.ToolStripMenuItem mnuCodeSelectAll;
        private System.Windows.Forms.ToolStripSeparator mnuCodeSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuCodeSaveAs;

        private System.Windows.Forms.Label lblSeparator;
        private System.Windows.Forms.Button btnSDKDocumentation;
        private System.Windows.Forms.Button btnGenerateReference;
        private System.Windows.Forms.Button btnExportReference;
        private System.Windows.Forms.Button btnCancelOperation;
        private System.Windows.Forms.Button btnClose;

        private System.Windows.Forms.StatusStrip stsReference;
        private System.Windows.Forms.ToolStripStatusLabel stlStatus;
        private System.Windows.Forms.ToolStripStatusLabel stlAssemblyCount;
        private System.Windows.Forms.ToolStripStatusLabel stlNamespaceCount;
        private System.Windows.Forms.ToolStripStatusLabel stlTypeCount;
        private System.Windows.Forms.ToolStripStatusLabel stlMemberCount;
        private System.Windows.Forms.ToolStripProgressBar stpReferenceProgress;

        private System.Windows.Forms.OpenFileDialog ofdAssembly;
        private System.Windows.Forms.OpenFileDialog ofdXMLDocumentation;
        private System.Windows.Forms.SaveFileDialog sfdReference;
        private System.Windows.Forms.SaveFileDialog sfdExample;
        private System.Windows.Forms.FolderBrowserDialog fbdReferenceDirectory;
        private System.Windows.Forms.ToolTip ttpReference;
        private System.ComponentModel.BackgroundWorker bgwReference;
    }
}