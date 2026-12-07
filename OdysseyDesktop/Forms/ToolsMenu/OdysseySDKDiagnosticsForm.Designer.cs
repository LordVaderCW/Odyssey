
namespace OdysseyDesktop.Forms.ToolsMenu
{
    partial class OdysseySDKDiagnosticsForm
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

            this.tlsDiagnostics = new System.Windows.Forms.ToolStrip();
            this.tsbRefresh = new System.Windows.Forms.ToolStripButton();
            this.tsbRunDiagnostics = new System.Windows.Forms.ToolStripButton();
            this.tsbCancelDiagnostics = new System.Windows.Forms.ToolStripButton();
            this.tlsSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbCopyReport = new System.Windows.Forms.ToolStripButton();
            this.tsbExportReport = new System.Windows.Forms.ToolStripButton();
            this.tlsSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbClearOutput = new System.Windows.Forms.ToolStripButton();

            this.pnlOverview = new System.Windows.Forms.Panel();
            this.tblOverview = new System.Windows.Forms.TableLayoutPanel();

            this.lblSDKStatus = new System.Windows.Forms.Label();
            this.lblSDKStatusValue = new System.Windows.Forms.Label();
            this.lblSDKVersion = new System.Windows.Forms.Label();
            this.lblSDKVersionValue = new System.Windows.Forms.Label();
            this.lblRuntime = new System.Windows.Forms.Label();
            this.lblRuntimeValue = new System.Windows.Forms.Label();
            this.lblSubsystemCount = new System.Windows.Forms.Label();
            this.lblSubsystemCountValue = new System.Windows.Forms.Label();

            this.spcMain = new System.Windows.Forms.SplitContainer();
            this.spcWorkspace = new System.Windows.Forms.SplitContainer();

            this.lblDiagnosticCategories = new System.Windows.Forms.Label();
            this.tvwDiagnosticCategories = new System.Windows.Forms.TreeView();

            this.tabInspection = new System.Windows.Forms.TabControl();
            this.tpgSystemOverview = new System.Windows.Forms.TabPage();
            this.tpgSubsystems = new System.Windows.Forms.TabPage();
            this.tpgAssemblies = new System.Windows.Forms.TabPage();
            this.tpgCapabilities = new System.Windows.Forms.TabPage();
            this.tpgPerformance = new System.Windows.Forms.TabPage();
            this.tpgProperties = new System.Windows.Forms.TabPage();

            this.lvwSystemOverview = new System.Windows.Forms.ListView();
            this.colOverviewProperty = new System.Windows.Forms.ColumnHeader();
            this.colOverviewValue = new System.Windows.Forms.ColumnHeader();

            this.lvwSubsystems = new System.Windows.Forms.ListView();
            this.colSubsystemName = new System.Windows.Forms.ColumnHeader();
            this.colSubsystemCategory = new System.Windows.Forms.ColumnHeader();
            this.colSubsystemVersion = new System.Windows.Forms.ColumnHeader();
            this.colSubsystemStatus = new System.Windows.Forms.ColumnHeader();
            this.colSubsystemDescription = new System.Windows.Forms.ColumnHeader();

            this.lvwAssemblies = new System.Windows.Forms.ListView();
            this.colAssemblyName = new System.Windows.Forms.ColumnHeader();
            this.colAssemblyVersion = new System.Windows.Forms.ColumnHeader();
            this.colAssemblyRuntime = new System.Windows.Forms.ColumnHeader();
            this.colAssemblyArchitecture = new System.Windows.Forms.ColumnHeader();
            this.colAssemblyStatus = new System.Windows.Forms.ColumnHeader();
            this.colAssemblyLocation = new System.Windows.Forms.ColumnHeader();

            this.lvwCapabilities = new System.Windows.Forms.ListView();
            this.colCapabilityName = new System.Windows.Forms.ColumnHeader();
            this.colCapabilityCategory = new System.Windows.Forms.ColumnHeader();
            this.colCapabilityStatus = new System.Windows.Forms.ColumnHeader();
            this.colCapabilityProvider = new System.Windows.Forms.ColumnHeader();
            this.colCapabilityDescription = new System.Windows.Forms.ColumnHeader();

            this.pnlPerformanceOptions = new System.Windows.Forms.Panel();
            this.chkAutoRefreshPerformance = new System.Windows.Forms.CheckBox();
            this.lblRefreshInterval = new System.Windows.Forms.Label();
            this.nudRefreshInterval = new System.Windows.Forms.NumericUpDown();
            this.lblRefreshIntervalUnit = new System.Windows.Forms.Label();
            this.btnRefreshPerformance = new System.Windows.Forms.Button();

            this.lvwPerformance = new System.Windows.Forms.ListView();
            this.colPerformanceMetric = new System.Windows.Forms.ColumnHeader();
            this.colPerformanceCurrent = new System.Windows.Forms.ColumnHeader();
            this.colPerformancePeak = new System.Windows.Forms.ColumnHeader();
            this.colPerformanceUnit = new System.Windows.Forms.ColumnHeader();
            this.colPerformanceDescription = new System.Windows.Forms.ColumnHeader();

            this.prgDiagnosticProperties = new System.Windows.Forms.PropertyGrid();

            this.tabDiagnostics = new System.Windows.Forms.TabControl();
            this.tpgDiagnosticResults = new System.Windows.Forms.TabPage();
            this.tpgOutputLog = new System.Windows.Forms.TabPage();
            this.tpgExceptions = new System.Windows.Forms.TabPage();
            this.tpgDiagnosticReport = new System.Windows.Forms.TabPage();

            this.tlsResults = new System.Windows.Forms.ToolStrip();
            this.tsbShowPassed = new System.Windows.Forms.ToolStripButton();
            this.tsbShowErrors = new System.Windows.Forms.ToolStripButton();
            this.tsbShowWarnings = new System.Windows.Forms.ToolStripButton();
            this.tsbShowInformation = new System.Windows.Forms.ToolStripButton();
            this.tlsResultsSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbClearResults = new System.Windows.Forms.ToolStripButton();

            this.lvwDiagnosticResults = new System.Windows.Forms.ListView();
            this.colResultSeverity = new System.Windows.Forms.ColumnHeader();
            this.colResultCode = new System.Windows.Forms.ColumnHeader();
            this.colResultSubsystem = new System.Windows.Forms.ColumnHeader();
            this.colResultMessage = new System.Windows.Forms.ColumnHeader();
            this.colResultDuration = new System.Windows.Forms.ColumnHeader();

            this.tlsOutput = new System.Windows.Forms.ToolStrip();
            this.tsbCopyOutput = new System.Windows.Forms.ToolStripButton();
            this.tsbSaveOutput = new System.Windows.Forms.ToolStripButton();
            this.tsbClearOutputLog = new System.Windows.Forms.ToolStripButton();
            this.rtbOutputLog = new System.Windows.Forms.RichTextBox();

            this.spcExceptions = new System.Windows.Forms.SplitContainer();
            this.lvwExceptions = new System.Windows.Forms.ListView();
            this.colExceptionTime = new System.Windows.Forms.ColumnHeader();
            this.colExceptionType = new System.Windows.Forms.ColumnHeader();
            this.colExceptionSource = new System.Windows.Forms.ColumnHeader();
            this.colExceptionMessage = new System.Windows.Forms.ColumnHeader();
            this.rtbExceptionDetails = new System.Windows.Forms.RichTextBox();

            this.rtbDiagnosticReport = new System.Windows.Forms.RichTextBox();

            this.pnlFooter = new System.Windows.Forms.Panel();
            this.prbDiagnostics = new System.Windows.Forms.ProgressBar();
            this.lblDiagnosticProgress = new System.Windows.Forms.Label();
            this.btnRunDiagnostics = new System.Windows.Forms.Button();
            this.btnCancelDiagnostics = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();

            this.stsDiagnostics = new System.Windows.Forms.StatusStrip();
            this.stlStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlCheckCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlPassedCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlWarningCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlFailedCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlElapsedTime = new System.Windows.Forms.ToolStripStatusLabel();

            this.cmsDiagnosticCategories =
                new System.Windows.Forms.ContextMenuStrip(this.components);

            this.mnuCategoryRunDiagnostics =
                new System.Windows.Forms.ToolStripMenuItem();

            this.mnuCategoryRefresh =
                new System.Windows.Forms.ToolStripMenuItem();

            this.mnuCategorySeparator1 =
                new System.Windows.Forms.ToolStripSeparator();

            this.mnuCategoryExpandAll =
                new System.Windows.Forms.ToolStripMenuItem();

            this.mnuCategoryCollapseAll =
                new System.Windows.Forms.ToolStripMenuItem();

            this.mnuCategoryProperties =
                new System.Windows.Forms.ToolStripMenuItem();

            this.cmsDiagnosticResults =
                new System.Windows.Forms.ContextMenuStrip(this.components);

            this.mnuResultViewDetails =
                new System.Windows.Forms.ToolStripMenuItem();

            this.mnuResultCopy =
                new System.Windows.Forms.ToolStripMenuItem();

            this.mnuResultCopyAll =
                new System.Windows.Forms.ToolStripMenuItem();

            this.mnuResultSeparator1 =
                new System.Windows.Forms.ToolStripSeparator();

            this.mnuResultRunAgain =
                new System.Windows.Forms.ToolStripMenuItem();

            this.sfdDiagnosticReport = new System.Windows.Forms.SaveFileDialog();
            this.sfdOutputLog = new System.Windows.Forms.SaveFileDialog();

            this.ttpDiagnostics = new System.Windows.Forms.ToolTip(this.components);
            this.tmrPerformance = new System.Windows.Forms.Timer(this.components);
            this.bgwDiagnostics = new System.ComponentModel.BackgroundWorker();

            this.components.Add(this.sfdDiagnosticReport);
            this.components.Add(this.sfdOutputLog);
            this.components.Add(this.bgwDiagnostics);

            this.pnlHeader.SuspendLayout();
            this.tlsDiagnostics.SuspendLayout();
            this.pnlOverview.SuspendLayout();
            this.tblOverview.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.spcMain)).BeginInit();
            this.spcMain.Panel1.SuspendLayout();
            this.spcMain.Panel2.SuspendLayout();
            this.spcMain.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.spcWorkspace)).BeginInit();
            this.spcWorkspace.Panel1.SuspendLayout();
            this.spcWorkspace.Panel2.SuspendLayout();
            this.spcWorkspace.SuspendLayout();

            this.tabInspection.SuspendLayout();
            this.tpgSystemOverview.SuspendLayout();
            this.tpgSubsystems.SuspendLayout();
            this.tpgAssemblies.SuspendLayout();
            this.tpgCapabilities.SuspendLayout();
            this.tpgPerformance.SuspendLayout();
            this.tpgProperties.SuspendLayout();
            this.pnlPerformanceOptions.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.nudRefreshInterval)).BeginInit();

            this.tabDiagnostics.SuspendLayout();
            this.tpgDiagnosticResults.SuspendLayout();
            this.tpgOutputLog.SuspendLayout();
            this.tpgExceptions.SuspendLayout();
            this.tpgDiagnosticReport.SuspendLayout();
            this.tlsResults.SuspendLayout();
            this.tlsOutput.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.spcExceptions)).BeginInit();
            this.spcExceptions.Panel1.SuspendLayout();
            this.spcExceptions.Panel2.SuspendLayout();
            this.spcExceptions.SuspendLayout();

            this.pnlFooter.SuspendLayout();
            this.stsDiagnostics.SuspendLayout();
            this.cmsDiagnosticCategories.SuspendLayout();
            this.cmsDiagnosticResults.SuspendLayout();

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
            this.lblFormTitle.ForeColor =
                System.Drawing.Color.FromArgb(35, 52, 75);
            this.lblFormTitle.Location = new System.Drawing.Point(12, 8);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.TabIndex = 0;
            this.lblFormTitle.Text = "Odyssey SDK Diagnostics";

            //
            // lblFormDescription
            //
            this.lblFormDescription.AutoSize = true;
            this.lblFormDescription.ForeColor =
                System.Drawing.SystemColors.GrayText;
            this.lblFormDescription.Location =
                new System.Drawing.Point(15, 45);
            this.lblFormDescription.Name = "lblFormDescription";
            this.lblFormDescription.TabIndex = 1;
            this.lblFormDescription.Text =
                "Inspect SDK health, registered subsystems, runtime services and diagnostic information.";

            //
            // tlsDiagnostics
            //
            this.tlsDiagnostics.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.tlsDiagnostics.AutoSize = false;
            this.tlsDiagnostics.Dock = System.Windows.Forms.DockStyle.None;
            this.tlsDiagnostics.GripStyle =
                System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsDiagnostics.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[] {
                    this.tsbRefresh,
                    this.tsbRunDiagnostics,
                    this.tsbCancelDiagnostics,
                    this.tlsSeparator1,
                    this.tsbCopyReport,
                    this.tsbExportReport,
                    this.tlsSeparator2,
                    this.tsbClearOutput});
            this.tlsDiagnostics.Location = new System.Drawing.Point(0, 72);
            this.tlsDiagnostics.Name = "tlsDiagnostics";
            this.tlsDiagnostics.Size = new System.Drawing.Size(1050, 28);
            this.tlsDiagnostics.TabIndex = 1;

            //
            // tsbRefresh
            //
            this.tsbRefresh.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRefresh.Name = "tsbRefresh";
            this.tsbRefresh.Text = "Refresh Information";
            this.tsbRefresh.ToolTipText =
                "Refresh SDK and runtime information.";

            //
            // tsbRunDiagnostics
            //
            this.tsbRunDiagnostics.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRunDiagnostics.Name = "tsbRunDiagnostics";
            this.tsbRunDiagnostics.Text = "Run Diagnostics";

            //
            // tsbCancelDiagnostics
            //
            this.tsbCancelDiagnostics.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbCancelDiagnostics.Name = "tsbCancelDiagnostics";
            this.tsbCancelDiagnostics.Text = "Cancel Diagnostics";

            //
            // tlsSeparator1
            //
            this.tlsSeparator1.Name = "tlsSeparator1";

            //
            // tsbCopyReport
            //
            this.tsbCopyReport.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbCopyReport.Name = "tsbCopyReport";
            this.tsbCopyReport.Text = "Copy Report";

            //
            // tsbExportReport
            //
            this.tsbExportReport.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbExportReport.Name = "tsbExportReport";
            this.tsbExportReport.Text = "Export Report...";

            //
            // tlsSeparator2
            //
            this.tlsSeparator2.Name = "tlsSeparator2";

            //
            // tsbClearOutput
            //
            this.tsbClearOutput.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbClearOutput.Name = "tsbClearOutput";
            this.tsbClearOutput.Text = "Clear Output";

            //
            // pnlOverview
            //
            this.pnlOverview.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.pnlOverview.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOverview.BorderStyle =
                System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlOverview.Controls.Add(this.tblOverview);
            this.pnlOverview.Location = new System.Drawing.Point(12, 110);
            this.pnlOverview.Name = "pnlOverview";
            this.pnlOverview.Size = new System.Drawing.Size(1026, 70);
            this.pnlOverview.TabIndex = 2;

            //
            // tblOverview
            //
            this.tblOverview.ColumnCount = 4;
            this.tblOverview.ColumnStyles.Add(
                new System.Windows.Forms.ColumnStyle(
                    System.Windows.Forms.SizeType.Percent, 25F));
            this.tblOverview.ColumnStyles.Add(
                new System.Windows.Forms.ColumnStyle(
                    System.Windows.Forms.SizeType.Percent, 25F));
            this.tblOverview.ColumnStyles.Add(
                new System.Windows.Forms.ColumnStyle(
                    System.Windows.Forms.SizeType.Percent, 25F));
            this.tblOverview.ColumnStyles.Add(
                new System.Windows.Forms.ColumnStyle(
                    System.Windows.Forms.SizeType.Percent, 25F));

            this.tblOverview.Controls.Add(this.lblSDKStatus, 0, 0);
            this.tblOverview.Controls.Add(this.lblSDKStatusValue, 0, 1);
            this.tblOverview.Controls.Add(this.lblSDKVersion, 1, 0);
            this.tblOverview.Controls.Add(this.lblSDKVersionValue, 1, 1);
            this.tblOverview.Controls.Add(this.lblRuntime, 2, 0);
            this.tblOverview.Controls.Add(this.lblRuntimeValue, 2, 1);
            this.tblOverview.Controls.Add(this.lblSubsystemCount, 3, 0);
            this.tblOverview.Controls.Add(this.lblSubsystemCountValue, 3, 1);

            this.tblOverview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblOverview.Location = new System.Drawing.Point(0, 0);
            this.tblOverview.Name = "tblOverview";
            this.tblOverview.Padding = new System.Windows.Forms.Padding(8);
            this.tblOverview.RowCount = 2;
            this.tblOverview.RowStyles.Add(
                new System.Windows.Forms.RowStyle(
                    System.Windows.Forms.SizeType.Absolute, 20F));
            this.tblOverview.RowStyles.Add(
                new System.Windows.Forms.RowStyle(
                    System.Windows.Forms.SizeType.Percent, 100F));
            this.tblOverview.Size = new System.Drawing.Size(1024, 68);
            this.tblOverview.TabIndex = 0;

            //
            // lblSDKStatus
            //
            this.lblSDKStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSDKStatus.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblSDKStatus.Name = "lblSDKStatus";
            this.lblSDKStatus.Text = "SDK Status";
            this.lblSDKStatus.TextAlign =
                System.Drawing.ContentAlignment.MiddleLeft;

            //
            // lblSDKStatusValue
            //
            this.lblSDKStatusValue.AutoEllipsis = true;
            this.lblSDKStatusValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSDKStatusValue.Font = new System.Drawing.Font(
                "Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblSDKStatusValue.ForeColor =
                System.Drawing.Color.FromArgb(35, 52, 75);
            this.lblSDKStatusValue.Name = "lblSDKStatusValue";
            this.lblSDKStatusValue.Text = "Not inspected";
            this.lblSDKStatusValue.TextAlign =
                System.Drawing.ContentAlignment.MiddleLeft;

            //
            // lblSDKVersion
            //
            this.lblSDKVersion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSDKVersion.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblSDKVersion.Name = "lblSDKVersion";
            this.lblSDKVersion.Text = "SDK Version";
            this.lblSDKVersion.TextAlign =
                System.Drawing.ContentAlignment.MiddleLeft;

            //
            // lblSDKVersionValue
            //
            this.lblSDKVersionValue.AutoEllipsis = true;
            this.lblSDKVersionValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSDKVersionValue.Font = new System.Drawing.Font(
                "Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblSDKVersionValue.ForeColor =
                System.Drawing.Color.FromArgb(35, 52, 75);
            this.lblSDKVersionValue.Name = "lblSDKVersionValue";
            this.lblSDKVersionValue.Text = "Unknown";
            this.lblSDKVersionValue.TextAlign =
                System.Drawing.ContentAlignment.MiddleLeft;

            //
            // lblRuntime
            //
            this.lblRuntime.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRuntime.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblRuntime.Name = "lblRuntime";
            this.lblRuntime.Text = "Runtime";
            this.lblRuntime.TextAlign =
                System.Drawing.ContentAlignment.MiddleLeft;

            //
            // lblRuntimeValue
            //
            this.lblRuntimeValue.AutoEllipsis = true;
            this.lblRuntimeValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRuntimeValue.Font = new System.Drawing.Font(
                "Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblRuntimeValue.ForeColor =
                System.Drawing.Color.FromArgb(35, 52, 75);
            this.lblRuntimeValue.Name = "lblRuntimeValue";
            this.lblRuntimeValue.Text = "Not inspected";
            this.lblRuntimeValue.TextAlign =
                System.Drawing.ContentAlignment.MiddleLeft;

            //
            // lblSubsystemCount
            //
            this.lblSubsystemCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSubsystemCount.ForeColor =
                System.Drawing.SystemColors.GrayText;
            this.lblSubsystemCount.Name = "lblSubsystemCount";
            this.lblSubsystemCount.Text = "Registered Systems";
            this.lblSubsystemCount.TextAlign =
                System.Drawing.ContentAlignment.MiddleLeft;

            //
            // lblSubsystemCountValue
            //
            this.lblSubsystemCountValue.AutoEllipsis = true;
            this.lblSubsystemCountValue.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.lblSubsystemCountValue.Font = new System.Drawing.Font(
                "Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblSubsystemCountValue.ForeColor =
                System.Drawing.Color.FromArgb(35, 52, 75);
            this.lblSubsystemCountValue.Name = "lblSubsystemCountValue";
            this.lblSubsystemCountValue.Text = "0 discovered";
            this.lblSubsystemCountValue.TextAlign =
                System.Drawing.ContentAlignment.MiddleLeft;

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
            this.spcMain.Location = new System.Drawing.Point(12, 192);
            this.spcMain.Name = "spcMain";
            this.spcMain.Orientation =
                System.Windows.Forms.Orientation.Horizontal;
            this.spcMain.Panel1.Controls.Add(this.spcWorkspace);
            this.spcMain.Panel2.Controls.Add(this.tabDiagnostics);
            this.spcMain.Size = new System.Drawing.Size(1026, 430);
            this.spcMain.SplitterWidth = 6;
            this.spcMain.SplitterDistance = 278;
            this.spcMain.Panel1MinSize = 120;
            this.spcMain.Panel2MinSize = 100;
            this.spcMain.TabIndex = 3;

            //
            // spcWorkspace
            //
            this.spcWorkspace.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spcWorkspace.FixedPanel =
                System.Windows.Forms.FixedPanel.None;
            this.spcWorkspace.IsSplitterFixed = false;
            this.spcWorkspace.Location = new System.Drawing.Point(0, 0);
            this.spcWorkspace.Name = "spcWorkspace";
            this.spcWorkspace.Panel1.Controls.Add(this.tvwDiagnosticCategories);
            this.spcWorkspace.Panel1.Controls.Add(this.lblDiagnosticCategories);
            this.spcWorkspace.Panel2.Controls.Add(this.tabInspection);
            this.spcWorkspace.Size = new System.Drawing.Size(1026, 278);
            this.spcWorkspace.SplitterWidth = 6;
            this.spcWorkspace.SplitterDistance = 245;
            this.spcWorkspace.Panel1MinSize = 180;
            this.spcWorkspace.Panel2MinSize = 400;
            this.spcWorkspace.TabIndex = 0;

            //
            // lblDiagnosticCategories
            //
            this.lblDiagnosticCategories.BackColor =
                System.Drawing.SystemColors.ControlLight;
            this.lblDiagnosticCategories.Dock =
                System.Windows.Forms.DockStyle.Top;
            this.lblDiagnosticCategories.Font = new System.Drawing.Font(
                "Microsoft Sans Serif", 8.25F,
                System.Drawing.FontStyle.Bold);
            this.lblDiagnosticCategories.Location =
                new System.Drawing.Point(0, 0);
            this.lblDiagnosticCategories.Name = "lblDiagnosticCategories";
            this.lblDiagnosticCategories.Padding =
                new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.lblDiagnosticCategories.Size =
                new System.Drawing.Size(245, 24);
            this.lblDiagnosticCategories.TabIndex = 0;
            this.lblDiagnosticCategories.Text = "Diagnostic Categories";
            this.lblDiagnosticCategories.TextAlign =
                System.Drawing.ContentAlignment.MiddleLeft;

            //
            // tvwDiagnosticCategories
            //
            this.tvwDiagnosticCategories.ContextMenuStrip =
                this.cmsDiagnosticCategories;
            this.tvwDiagnosticCategories.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.tvwDiagnosticCategories.HideSelection = false;
            this.tvwDiagnosticCategories.Location =
                new System.Drawing.Point(0, 24);
            this.tvwDiagnosticCategories.Name = "tvwDiagnosticCategories";
            this.tvwDiagnosticCategories.ShowNodeToolTips = true;
            this.tvwDiagnosticCategories.Size =
                new System.Drawing.Size(245, 254);
            this.tvwDiagnosticCategories.TabIndex = 1;

            this.tvwDiagnosticCategories.Nodes.AddRange(
                new System.Windows.Forms.TreeNode[] {
                    new System.Windows.Forms.TreeNode(
                        "Odyssey SDK",
                        new System.Windows.Forms.TreeNode[] {
                            new System.Windows.Forms.TreeNode("Assembly Information"),
                            new System.Windows.Forms.TreeNode("Runtime Environment"),
                            new System.Windows.Forms.TreeNode("Resource Systems"),
                            new System.Windows.Forms.TreeNode("Archive Systems"),
                            new System.Windows.Forms.TreeNode("Editor Systems"),
                            new System.Windows.Forms.TreeNode("Scripting Systems"),
                            new System.Windows.Forms.TreeNode("Mathematics and Geometry"),
                            new System.Windows.Forms.TreeNode("Game Installations"),
                            new System.Windows.Forms.TreeNode("Developer Terminal"),
                            new System.Windows.Forms.TreeNode("MCP Interface"),
                            new System.Windows.Forms.TreeNode("Dependencies"),
                            new System.Windows.Forms.TreeNode("Performance")
                        })
                });

            //
            // tabInspection
            //
            this.tabInspection.Controls.Add(this.tpgSystemOverview);
            this.tabInspection.Controls.Add(this.tpgSubsystems);
            this.tabInspection.Controls.Add(this.tpgAssemblies);
            this.tabInspection.Controls.Add(this.tpgCapabilities);
            this.tabInspection.Controls.Add(this.tpgPerformance);
            this.tabInspection.Controls.Add(this.tpgProperties);
            this.tabInspection.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabInspection.Location = new System.Drawing.Point(0, 0);
            this.tabInspection.Name = "tabInspection";
            this.tabInspection.SelectedIndex = 0;
            this.tabInspection.Size = new System.Drawing.Size(775, 278);
            this.tabInspection.TabIndex = 0;

            //
            // tpgSystemOverview
            //
            this.tpgSystemOverview.Controls.Add(this.lvwSystemOverview);
            this.tpgSystemOverview.Location = new System.Drawing.Point(4, 22);
            this.tpgSystemOverview.Name = "tpgSystemOverview";
            this.tpgSystemOverview.Padding =
                new System.Windows.Forms.Padding(3);
            this.tpgSystemOverview.Size = new System.Drawing.Size(767, 252);
            this.tpgSystemOverview.TabIndex = 0;
            this.tpgSystemOverview.Text = "System Overview";
            this.tpgSystemOverview.UseVisualStyleBackColor = true;

            //
            // lvwSystemOverview
            //
            this.lvwSystemOverview.Columns.AddRange(
                new System.Windows.Forms.ColumnHeader[] {
                    this.colOverviewProperty,
                    this.colOverviewValue});
            this.lvwSystemOverview.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.lvwSystemOverview.FullRowSelect = true;
            this.lvwSystemOverview.GridLines = true;
            this.lvwSystemOverview.HideSelection = false;
            this.lvwSystemOverview.Location = new System.Drawing.Point(3, 3);
            this.lvwSystemOverview.Name = "lvwSystemOverview";
            this.lvwSystemOverview.ShowItemToolTips = true;
            this.lvwSystemOverview.Size = new System.Drawing.Size(761, 246);
            this.lvwSystemOverview.TabIndex = 0;
            this.lvwSystemOverview.UseCompatibleStateImageBehavior = false;
            this.lvwSystemOverview.View = System.Windows.Forms.View.Details;

            //
            // colOverviewProperty
            //
            this.colOverviewProperty.Text = "Property";
            this.colOverviewProperty.Width = 270;

            //
            // colOverviewValue
            //
            this.colOverviewValue.Text = "Value";
            this.colOverviewValue.Width = 465;

            //
            // tpgSubsystems
            //
            this.tpgSubsystems.Controls.Add(this.lvwSubsystems);
            this.tpgSubsystems.Location = new System.Drawing.Point(4, 22);
            this.tpgSubsystems.Name = "tpgSubsystems";
            this.tpgSubsystems.Padding = new System.Windows.Forms.Padding(3);
            this.tpgSubsystems.Size = new System.Drawing.Size(767, 252);
            this.tpgSubsystems.TabIndex = 1;
            this.tpgSubsystems.Text = "Subsystems";
            this.tpgSubsystems.UseVisualStyleBackColor = true;

            //
            // lvwSubsystems
            //
            this.lvwSubsystems.AllowColumnReorder = true;
            this.lvwSubsystems.Columns.AddRange(
                new System.Windows.Forms.ColumnHeader[] {
                    this.colSubsystemName,
                    this.colSubsystemCategory,
                    this.colSubsystemVersion,
                    this.colSubsystemStatus,
                    this.colSubsystemDescription});
            this.lvwSubsystems.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwSubsystems.FullRowSelect = true;
            this.lvwSubsystems.HideSelection = false;
            this.lvwSubsystems.Location = new System.Drawing.Point(3, 3);
            this.lvwSubsystems.Name = "lvwSubsystems";
            this.lvwSubsystems.ShowItemToolTips = true;
            this.lvwSubsystems.Size = new System.Drawing.Size(761, 246);
            this.lvwSubsystems.TabIndex = 0;
            this.lvwSubsystems.UseCompatibleStateImageBehavior = false;
            this.lvwSubsystems.View = System.Windows.Forms.View.Details;

            //
            // Subsystem columns
            //
            this.colSubsystemName.Text = "Subsystem";
            this.colSubsystemName.Width = 180;
            this.colSubsystemCategory.Text = "Category";
            this.colSubsystemCategory.Width = 125;
            this.colSubsystemVersion.Text = "Version";
            this.colSubsystemVersion.Width = 85;
            this.colSubsystemStatus.Text = "Status";
            this.colSubsystemStatus.Width = 110;
            this.colSubsystemDescription.Text = "Description";
            this.colSubsystemDescription.Width = 300;

            //
            // tpgAssemblies
            //
            this.tpgAssemblies.Controls.Add(this.lvwAssemblies);
            this.tpgAssemblies.Location = new System.Drawing.Point(4, 22);
            this.tpgAssemblies.Name = "tpgAssemblies";
            this.tpgAssemblies.Padding = new System.Windows.Forms.Padding(3);
            this.tpgAssemblies.Size = new System.Drawing.Size(767, 252);
            this.tpgAssemblies.TabIndex = 2;
            this.tpgAssemblies.Text = "Assemblies";
            this.tpgAssemblies.UseVisualStyleBackColor = true;

            //
            // lvwAssemblies
            //
            this.lvwAssemblies.AllowColumnReorder = true;
            this.lvwAssemblies.Columns.AddRange(
                new System.Windows.Forms.ColumnHeader[] {
                    this.colAssemblyName,
                    this.colAssemblyVersion,
                    this.colAssemblyRuntime,
                    this.colAssemblyArchitecture,
                    this.colAssemblyStatus,
                    this.colAssemblyLocation});
            this.lvwAssemblies.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwAssemblies.FullRowSelect = true;
            this.lvwAssemblies.HideSelection = false;
            this.lvwAssemblies.Location = new System.Drawing.Point(3, 3);
            this.lvwAssemblies.Name = "lvwAssemblies";
            this.lvwAssemblies.ShowItemToolTips = true;
            this.lvwAssemblies.Size = new System.Drawing.Size(761, 246);
            this.lvwAssemblies.TabIndex = 0;
            this.lvwAssemblies.UseCompatibleStateImageBehavior = false;
            this.lvwAssemblies.View = System.Windows.Forms.View.Details;

            //
            // Assembly columns
            //
            this.colAssemblyName.Text = "Assembly";
            this.colAssemblyName.Width = 180;
            this.colAssemblyVersion.Text = "Version";
            this.colAssemblyVersion.Width = 90;
            this.colAssemblyRuntime.Text = "Runtime";
            this.colAssemblyRuntime.Width = 100;
            this.colAssemblyArchitecture.Text = "Architecture";
            this.colAssemblyArchitecture.Width = 100;
            this.colAssemblyStatus.Text = "Status";
            this.colAssemblyStatus.Width = 100;
            this.colAssemblyLocation.Text = "Location";
            this.colAssemblyLocation.Width = 350;

            //
            // tpgCapabilities
            //
            this.tpgCapabilities.Controls.Add(this.lvwCapabilities);
            this.tpgCapabilities.Location = new System.Drawing.Point(4, 22);
            this.tpgCapabilities.Name = "tpgCapabilities";
            this.tpgCapabilities.Padding =
                new System.Windows.Forms.Padding(3);
            this.tpgCapabilities.Size = new System.Drawing.Size(767, 252);
            this.tpgCapabilities.TabIndex = 3;
            this.tpgCapabilities.Text = "Capabilities";
            this.tpgCapabilities.UseVisualStyleBackColor = true;

            //
            // lvwCapabilities
            //
            this.lvwCapabilities.AllowColumnReorder = true;
            this.lvwCapabilities.Columns.AddRange(
                new System.Windows.Forms.ColumnHeader[] {
                    this.colCapabilityName,
                    this.colCapabilityCategory,
                    this.colCapabilityStatus,
                    this.colCapabilityProvider,
                    this.colCapabilityDescription});
            this.lvwCapabilities.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.lvwCapabilities.FullRowSelect = true;
            this.lvwCapabilities.HideSelection = false;
            this.lvwCapabilities.Location = new System.Drawing.Point(3, 3);
            this.lvwCapabilities.Name = "lvwCapabilities";
            this.lvwCapabilities.ShowItemToolTips = true;
            this.lvwCapabilities.Size = new System.Drawing.Size(761, 246);
            this.lvwCapabilities.TabIndex = 0;
            this.lvwCapabilities.UseCompatibleStateImageBehavior = false;
            this.lvwCapabilities.View = System.Windows.Forms.View.Details;

            //
            // Capability columns
            //
            this.colCapabilityName.Text = "Capability";
            this.colCapabilityName.Width = 180;
            this.colCapabilityCategory.Text = "Category";
            this.colCapabilityCategory.Width = 120;
            this.colCapabilityStatus.Text = "Availability";
            this.colCapabilityStatus.Width = 110;
            this.colCapabilityProvider.Text = "Provider";
            this.colCapabilityProvider.Width = 160;
            this.colCapabilityDescription.Text = "Description";
            this.colCapabilityDescription.Width = 300;

            //
            // tpgPerformance
            //
            this.tpgPerformance.Controls.Add(this.lvwPerformance);
            this.tpgPerformance.Controls.Add(this.pnlPerformanceOptions);
            this.tpgPerformance.Location = new System.Drawing.Point(4, 22);
            this.tpgPerformance.Name = "tpgPerformance";
            this.tpgPerformance.Padding =
                new System.Windows.Forms.Padding(3);
            this.tpgPerformance.Size = new System.Drawing.Size(767, 252);
            this.tpgPerformance.TabIndex = 4;
            this.tpgPerformance.Text = "Performance";
            this.tpgPerformance.UseVisualStyleBackColor = true;

            //
            // pnlPerformanceOptions
            //
            this.pnlPerformanceOptions.Controls.Add(
                this.chkAutoRefreshPerformance);
            this.pnlPerformanceOptions.Controls.Add(this.lblRefreshInterval);
            this.pnlPerformanceOptions.Controls.Add(this.nudRefreshInterval);
            this.pnlPerformanceOptions.Controls.Add(this.lblRefreshIntervalUnit);
            this.pnlPerformanceOptions.Controls.Add(this.btnRefreshPerformance);
            this.pnlPerformanceOptions.Dock =
                System.Windows.Forms.DockStyle.Top;
            this.pnlPerformanceOptions.Location =
                new System.Drawing.Point(3, 3);
            this.pnlPerformanceOptions.Name = "pnlPerformanceOptions";
            this.pnlPerformanceOptions.Size =
                new System.Drawing.Size(761, 34);
            this.pnlPerformanceOptions.TabIndex = 0;

            //
            // chkAutoRefreshPerformance
            //
            this.chkAutoRefreshPerformance.AutoSize = true;
            this.chkAutoRefreshPerformance.Location =
                new System.Drawing.Point(8, 9);
            this.chkAutoRefreshPerformance.Name =
                "chkAutoRefreshPerformance";
            this.chkAutoRefreshPerformance.TabIndex = 0;
            this.chkAutoRefreshPerformance.Text = "Automatic refresh";
            this.chkAutoRefreshPerformance.UseVisualStyleBackColor = true;

            //
            // lblRefreshInterval
            //
            this.lblRefreshInterval.AutoSize = true;
            this.lblRefreshInterval.Location =
                new System.Drawing.Point(140, 10);
            this.lblRefreshInterval.Name = "lblRefreshInterval";
            this.lblRefreshInterval.TabIndex = 1;
            this.lblRefreshInterval.Text = "Interval:";

            //
            // nudRefreshInterval
            //
            this.nudRefreshInterval.Location =
                new System.Drawing.Point(190, 7);
            this.nudRefreshInterval.Maximum =
                new decimal(new int[] { 60, 0, 0, 0 });
            this.nudRefreshInterval.Minimum =
                new decimal(new int[] { 1, 0, 0, 0 });
            this.nudRefreshInterval.Name = "nudRefreshInterval";
            this.nudRefreshInterval.Size = new System.Drawing.Size(55, 20);
            this.nudRefreshInterval.TabIndex = 2;
            this.nudRefreshInterval.Value =
                new decimal(new int[] { 5, 0, 0, 0 });

            //
            // lblRefreshIntervalUnit
            //
            this.lblRefreshIntervalUnit.AutoSize = true;
            this.lblRefreshIntervalUnit.Location =
                new System.Drawing.Point(251, 10);
            this.lblRefreshIntervalUnit.Name = "lblRefreshIntervalUnit";
            this.lblRefreshIntervalUnit.TabIndex = 3;
            this.lblRefreshIntervalUnit.Text = "seconds";

            //
            // btnRefreshPerformance
            //
            this.btnRefreshPerformance.Location =
                new System.Drawing.Point(310, 5);
            this.btnRefreshPerformance.Name = "btnRefreshPerformance";
            this.btnRefreshPerformance.Size =
                new System.Drawing.Size(90, 24);
            this.btnRefreshPerformance.TabIndex = 4;
            this.btnRefreshPerformance.Text = "Refresh";
            this.btnRefreshPerformance.UseVisualStyleBackColor = true;

            //
            // lvwPerformance
            //
            this.lvwPerformance.AllowColumnReorder = true;
            this.lvwPerformance.Columns.AddRange(
                new System.Windows.Forms.ColumnHeader[] {
                    this.colPerformanceMetric,
                    this.colPerformanceCurrent,
                    this.colPerformancePeak,
                    this.colPerformanceUnit,
                    this.colPerformanceDescription});
            this.lvwPerformance.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwPerformance.FullRowSelect = true;
            this.lvwPerformance.GridLines = true;
            this.lvwPerformance.HideSelection = false;
            this.lvwPerformance.Location = new System.Drawing.Point(3, 37);
            this.lvwPerformance.Name = "lvwPerformance";
            this.lvwPerformance.ShowItemToolTips = true;
            this.lvwPerformance.Size = new System.Drawing.Size(761, 212);
            this.lvwPerformance.TabIndex = 1;
            this.lvwPerformance.UseCompatibleStateImageBehavior = false;
            this.lvwPerformance.View = System.Windows.Forms.View.Details;

            //
            // Performance columns
            //
            this.colPerformanceMetric.Text = "Metric";
            this.colPerformanceMetric.Width = 190;
            this.colPerformanceCurrent.Text = "Current";
            this.colPerformanceCurrent.TextAlign =
                System.Windows.Forms.HorizontalAlignment.Right;
            this.colPerformanceCurrent.Width = 100;
            this.colPerformancePeak.Text = "Peak";
            this.colPerformancePeak.TextAlign =
                System.Windows.Forms.HorizontalAlignment.Right;
            this.colPerformancePeak.Width = 100;
            this.colPerformanceUnit.Text = "Unit";
            this.colPerformanceUnit.Width = 65;
            this.colPerformanceDescription.Text = "Description";
            this.colPerformanceDescription.Width = 300;

            //
            // tpgProperties
            //
            this.tpgProperties.Controls.Add(this.prgDiagnosticProperties);
            this.tpgProperties.Location = new System.Drawing.Point(4, 22);
            this.tpgProperties.Name = "tpgProperties";
            this.tpgProperties.Padding = new System.Windows.Forms.Padding(3);
            this.tpgProperties.Size = new System.Drawing.Size(767, 252);
            this.tpgProperties.TabIndex = 5;
            this.tpgProperties.Text = "Properties";
            this.tpgProperties.UseVisualStyleBackColor = true;

            //
            // prgDiagnosticProperties
            //
            this.prgDiagnosticProperties.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.prgDiagnosticProperties.HelpVisible = true;
            this.prgDiagnosticProperties.Location =
                new System.Drawing.Point(3, 3);
            this.prgDiagnosticProperties.Name = "prgDiagnosticProperties";
            this.prgDiagnosticProperties.PropertySort =
                System.Windows.Forms.PropertySort.Categorized;
            this.prgDiagnosticProperties.Size =
                new System.Drawing.Size(761, 246);
            this.prgDiagnosticProperties.TabIndex = 0;
            this.prgDiagnosticProperties.ToolbarVisible = true;

            //
            // tabDiagnostics
            //
            this.tabDiagnostics.Controls.Add(this.tpgDiagnosticResults);
            this.tabDiagnostics.Controls.Add(this.tpgOutputLog);
            this.tabDiagnostics.Controls.Add(this.tpgExceptions);
            this.tabDiagnostics.Controls.Add(this.tpgDiagnosticReport);
            this.tabDiagnostics.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabDiagnostics.Location = new System.Drawing.Point(0, 0);
            this.tabDiagnostics.Name = "tabDiagnostics";
            this.tabDiagnostics.SelectedIndex = 0;
            this.tabDiagnostics.Size = new System.Drawing.Size(1026, 146);
            this.tabDiagnostics.TabIndex = 0;

            //
            // tpgDiagnosticResults
            //
            this.tpgDiagnosticResults.Controls.Add(this.lvwDiagnosticResults);
            this.tpgDiagnosticResults.Controls.Add(this.tlsResults);
            this.tpgDiagnosticResults.Location =
                new System.Drawing.Point(4, 22);
            this.tpgDiagnosticResults.Name = "tpgDiagnosticResults";
            this.tpgDiagnosticResults.Padding =
                new System.Windows.Forms.Padding(3);
            this.tpgDiagnosticResults.Size =
                new System.Drawing.Size(1018, 120);
            this.tpgDiagnosticResults.TabIndex = 0;
            this.tpgDiagnosticResults.Text = "Diagnostic Results";
            this.tpgDiagnosticResults.UseVisualStyleBackColor = true;

            //
            // tlsResults
            //
            this.tlsResults.GripStyle =
                System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsResults.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[] {
                    this.tsbShowPassed,
                    this.tsbShowErrors,
                    this.tsbShowWarnings,
                    this.tsbShowInformation,
                    this.tlsResultsSeparator1,
                    this.tsbClearResults});
            this.tlsResults.Location = new System.Drawing.Point(3, 3);
            this.tlsResults.Name = "tlsResults";
            this.tlsResults.Size = new System.Drawing.Size(1012, 25);
            this.tlsResults.TabIndex = 0;

            //
            // tsbShowPassed
            //
            this.tsbShowPassed.Checked = true;
            this.tsbShowPassed.CheckOnClick = true;
            this.tsbShowPassed.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbShowPassed.Name = "tsbShowPassed";
            this.tsbShowPassed.Text = "Passed (0)";

            //
            // tsbShowErrors
            //
            this.tsbShowErrors.Checked = true;
            this.tsbShowErrors.CheckOnClick = true;
            this.tsbShowErrors.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbShowErrors.Name = "tsbShowErrors";
            this.tsbShowErrors.Text = "Errors (0)";

            //
            // tsbShowWarnings
            //
            this.tsbShowWarnings.Checked = true;
            this.tsbShowWarnings.CheckOnClick = true;
            this.tsbShowWarnings.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbShowWarnings.Name = "tsbShowWarnings";
            this.tsbShowWarnings.Text = "Warnings (0)";

            //
            // tsbShowInformation
            //
            this.tsbShowInformation.Checked = true;
            this.tsbShowInformation.CheckOnClick = true;
            this.tsbShowInformation.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbShowInformation.Name = "tsbShowInformation";
            this.tsbShowInformation.Text = "Information (0)";

            //
            // tlsResultsSeparator1
            //
            this.tlsResultsSeparator1.Name = "tlsResultsSeparator1";

            //
            // tsbClearResults
            //
            this.tsbClearResults.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbClearResults.Name = "tsbClearResults";
            this.tsbClearResults.Text = "Clear Results";

            //
            // lvwDiagnosticResults
            //
            this.lvwDiagnosticResults.AllowColumnReorder = true;
            this.lvwDiagnosticResults.Columns.AddRange(
                new System.Windows.Forms.ColumnHeader[] {
                    this.colResultSeverity,
                    this.colResultCode,
                    this.colResultSubsystem,
                    this.colResultMessage,
                    this.colResultDuration});
            this.lvwDiagnosticResults.ContextMenuStrip =
                this.cmsDiagnosticResults;
            this.lvwDiagnosticResults.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.lvwDiagnosticResults.FullRowSelect = true;
            this.lvwDiagnosticResults.GridLines = true;
            this.lvwDiagnosticResults.HideSelection = false;
            this.lvwDiagnosticResults.Location =
                new System.Drawing.Point(3, 28);
            this.lvwDiagnosticResults.Name = "lvwDiagnosticResults";
            this.lvwDiagnosticResults.ShowItemToolTips = true;
            this.lvwDiagnosticResults.Size =
                new System.Drawing.Size(1012, 89);
            this.lvwDiagnosticResults.TabIndex = 1;
            this.lvwDiagnosticResults.UseCompatibleStateImageBehavior = false;
            this.lvwDiagnosticResults.View = System.Windows.Forms.View.Details;

            //
            // Diagnostic result columns
            //
            this.colResultSeverity.Text = "Severity";
            this.colResultSeverity.Width = 85;
            this.colResultCode.Text = "Code";
            this.colResultCode.Width = 100;
            this.colResultSubsystem.Text = "Subsystem";
            this.colResultSubsystem.Width = 180;
            this.colResultMessage.Text = "Diagnostic Message";
            this.colResultMessage.Width = 520;
            this.colResultDuration.Text = "Duration";
            this.colResultDuration.TextAlign =
                System.Windows.Forms.HorizontalAlignment.Right;
            this.colResultDuration.Width = 100;

            //
            // tpgOutputLog
            //
            this.tpgOutputLog.Controls.Add(this.rtbOutputLog);
            this.tpgOutputLog.Controls.Add(this.tlsOutput);
            this.tpgOutputLog.Location = new System.Drawing.Point(4, 22);
            this.tpgOutputLog.Name = "tpgOutputLog";
            this.tpgOutputLog.Padding = new System.Windows.Forms.Padding(3);
            this.tpgOutputLog.Size = new System.Drawing.Size(1018, 120);
            this.tpgOutputLog.TabIndex = 1;
            this.tpgOutputLog.Text = "Output Log";
            this.tpgOutputLog.UseVisualStyleBackColor = true;

            //
            // tlsOutput
            //
            this.tlsOutput.GripStyle =
                System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsOutput.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[] {
                    this.tsbCopyOutput,
                    this.tsbSaveOutput,
                    this.tsbClearOutputLog});
            this.tlsOutput.Location = new System.Drawing.Point(3, 3);
            this.tlsOutput.Name = "tlsOutput";
            this.tlsOutput.Size = new System.Drawing.Size(1012, 25);
            this.tlsOutput.TabIndex = 0;

            //
            // tsbCopyOutput
            //
            this.tsbCopyOutput.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbCopyOutput.Name = "tsbCopyOutput";
            this.tsbCopyOutput.Text = "Copy Output";

            //
            // tsbSaveOutput
            //
            this.tsbSaveOutput.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbSaveOutput.Name = "tsbSaveOutput";
            this.tsbSaveOutput.Text = "Save Output...";

            //
            // tsbClearOutputLog
            //
            this.tsbClearOutputLog.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbClearOutputLog.Name = "tsbClearOutputLog";
            this.tsbClearOutputLog.Text = "Clear Output";

            //
            // rtbOutputLog
            //
            this.rtbOutputLog.BackColor = System.Drawing.SystemColors.Window;
            this.rtbOutputLog.BorderStyle =
                System.Windows.Forms.BorderStyle.FixedSingle;
            this.rtbOutputLog.DetectUrls = false;
            this.rtbOutputLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbOutputLog.Font = new System.Drawing.Font("Consolas", 9F);
            this.rtbOutputLog.Location = new System.Drawing.Point(3, 28);
            this.rtbOutputLog.Name = "rtbOutputLog";
            this.rtbOutputLog.ReadOnly = true;
            this.rtbOutputLog.ScrollBars =
                System.Windows.Forms.RichTextBoxScrollBars.Both;
            this.rtbOutputLog.Size = new System.Drawing.Size(1012, 89);
            this.rtbOutputLog.TabIndex = 1;
            this.rtbOutputLog.Text =
                "Odyssey SDK Diagnostics - Ready.\r\n" +
                "No diagnostic operation has been started.";
            this.rtbOutputLog.WordWrap = false;

            //
            // tpgExceptions
            //
            this.tpgExceptions.Controls.Add(this.spcExceptions);
            this.tpgExceptions.Location = new System.Drawing.Point(4, 22);
            this.tpgExceptions.Name = "tpgExceptions";
            this.tpgExceptions.Padding = new System.Windows.Forms.Padding(3);
            this.tpgExceptions.Size = new System.Drawing.Size(1018, 120);
            this.tpgExceptions.TabIndex = 2;
            this.tpgExceptions.Text = "Exceptions";
            this.tpgExceptions.UseVisualStyleBackColor = true;

            //
            // spcExceptions
            //
            this.spcExceptions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spcExceptions.FixedPanel =
                System.Windows.Forms.FixedPanel.None;
            this.spcExceptions.IsSplitterFixed = false;
            this.spcExceptions.Location = new System.Drawing.Point(3, 3);
            this.spcExceptions.Name = "spcExceptions";
            this.spcExceptions.Panel1.Controls.Add(this.lvwExceptions);
            this.spcExceptions.Panel2.Controls.Add(this.rtbExceptionDetails);
            this.spcExceptions.Size = new System.Drawing.Size(1012, 114);
            this.spcExceptions.SplitterWidth = 6;
            this.spcExceptions.SplitterDistance = 500;
            this.spcExceptions.Panel1MinSize = 200;
            this.spcExceptions.Panel2MinSize = 200;
            this.spcExceptions.TabIndex = 0;

            //
            // lvwExceptions
            //
            this.lvwExceptions.AllowColumnReorder = true;
            this.lvwExceptions.Columns.AddRange(
                new System.Windows.Forms.ColumnHeader[] {
                    this.colExceptionTime,
                    this.colExceptionType,
                    this.colExceptionSource,
                    this.colExceptionMessage});
            this.lvwExceptions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwExceptions.FullRowSelect = true;
            this.lvwExceptions.HideSelection = false;
            this.lvwExceptions.Location = new System.Drawing.Point(0, 0);
            this.lvwExceptions.MultiSelect = false;
            this.lvwExceptions.Name = "lvwExceptions";
            this.lvwExceptions.ShowItemToolTips = true;
            this.lvwExceptions.Size = new System.Drawing.Size(500, 114);
            this.lvwExceptions.TabIndex = 0;
            this.lvwExceptions.UseCompatibleStateImageBehavior = false;
            this.lvwExceptions.View = System.Windows.Forms.View.Details;

            //
            // Exception columns
            //
            this.colExceptionTime.Text = "Time";
            this.colExceptionTime.Width = 100;
            this.colExceptionType.Text = "Exception Type";
            this.colExceptionType.Width = 170;
            this.colExceptionSource.Text = "Source";
            this.colExceptionSource.Width = 150;
            this.colExceptionMessage.Text = "Message";
            this.colExceptionMessage.Width = 350;

            //
            // rtbExceptionDetails
            //
            this.rtbExceptionDetails.BackColor =
                System.Drawing.SystemColors.Window;
            this.rtbExceptionDetails.BorderStyle =
                System.Windows.Forms.BorderStyle.FixedSingle;
            this.rtbExceptionDetails.DetectUrls = false;
            this.rtbExceptionDetails.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.rtbExceptionDetails.Font =
                new System.Drawing.Font("Consolas", 9F);
            this.rtbExceptionDetails.Location =
                new System.Drawing.Point(0, 0);
            this.rtbExceptionDetails.Name = "rtbExceptionDetails";
            this.rtbExceptionDetails.ReadOnly = true;
            this.rtbExceptionDetails.ScrollBars =
                System.Windows.Forms.RichTextBoxScrollBars.Both;
            this.rtbExceptionDetails.Size =
                new System.Drawing.Size(506, 114);
            this.rtbExceptionDetails.TabIndex = 0;
            this.rtbExceptionDetails.Text =
                "Select an exception to inspect its details.";
            this.rtbExceptionDetails.WordWrap = false;

            //
            // tpgDiagnosticReport
            //
            this.tpgDiagnosticReport.Controls.Add(this.rtbDiagnosticReport);
            this.tpgDiagnosticReport.Location =
                new System.Drawing.Point(4, 22);
            this.tpgDiagnosticReport.Name = "tpgDiagnosticReport";
            this.tpgDiagnosticReport.Padding =
                new System.Windows.Forms.Padding(3);
            this.tpgDiagnosticReport.Size =
                new System.Drawing.Size(1018, 120);
            this.tpgDiagnosticReport.TabIndex = 3;
            this.tpgDiagnosticReport.Text = "Diagnostic Report";
            this.tpgDiagnosticReport.UseVisualStyleBackColor = true;

            //
            // rtbDiagnosticReport
            //
            this.rtbDiagnosticReport.BackColor =
                System.Drawing.SystemColors.Window;
            this.rtbDiagnosticReport.BorderStyle =
                System.Windows.Forms.BorderStyle.FixedSingle;
            this.rtbDiagnosticReport.DetectUrls = false;
            this.rtbDiagnosticReport.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.rtbDiagnosticReport.Font =
                new System.Drawing.Font("Consolas", 9F);
            this.rtbDiagnosticReport.Location =
                new System.Drawing.Point(3, 3);
            this.rtbDiagnosticReport.Name = "rtbDiagnosticReport";
            this.rtbDiagnosticReport.ReadOnly = true;
            this.rtbDiagnosticReport.ScrollBars =
                System.Windows.Forms.RichTextBoxScrollBars.Both;
            this.rtbDiagnosticReport.Size =
                new System.Drawing.Size(1012, 114);
            this.rtbDiagnosticReport.TabIndex = 0;
            this.rtbDiagnosticReport.Text =
                "Run SDK diagnostics to generate a diagnostic report.";
            this.rtbDiagnosticReport.WordWrap = false;

            //
            // pnlFooter
            //
            this.pnlFooter.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.pnlFooter.Controls.Add(this.prbDiagnostics);
            this.pnlFooter.Controls.Add(this.lblDiagnosticProgress);
            this.pnlFooter.Controls.Add(this.btnRunDiagnostics);
            this.pnlFooter.Controls.Add(this.btnCancelDiagnostics);
            this.pnlFooter.Controls.Add(this.btnClose);
            this.pnlFooter.Location = new System.Drawing.Point(12, 628);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(1026, 32);
            this.pnlFooter.TabIndex = 4;

            //
            // prbDiagnostics
            //
            this.prbDiagnostics.Location = new System.Drawing.Point(0, 8);
            this.prbDiagnostics.Name = "prbDiagnostics";
            this.prbDiagnostics.Size = new System.Drawing.Size(230, 16);
            this.prbDiagnostics.Style =
                System.Windows.Forms.ProgressBarStyle.Continuous;
            this.prbDiagnostics.TabIndex = 0;

            //
            // lblDiagnosticProgress
            //
            this.lblDiagnosticProgress.Anchor =
                ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Left |
                    System.Windows.Forms.AnchorStyles.Right));
            this.lblDiagnosticProgress.AutoEllipsis = true;
            this.lblDiagnosticProgress.Location =
                new System.Drawing.Point(240, 8);
            this.lblDiagnosticProgress.Name = "lblDiagnosticProgress";
            this.lblDiagnosticProgress.Size =
                new System.Drawing.Size(350, 16);
            this.lblDiagnosticProgress.TabIndex = 1;
            this.lblDiagnosticProgress.Text = "Ready to run diagnostics.";

            //
            // btnRunDiagnostics
            //
            this.btnRunDiagnostics.Anchor =
                ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Right));
            this.btnRunDiagnostics.Location =
                new System.Drawing.Point(603, 2);
            this.btnRunDiagnostics.Name = "btnRunDiagnostics";
            this.btnRunDiagnostics.Size =
                new System.Drawing.Size(140, 28);
            this.btnRunDiagnostics.TabIndex = 2;
            this.btnRunDiagnostics.Text = "Run Diagnostics";
            this.btnRunDiagnostics.UseVisualStyleBackColor = true;

            //
            // btnCancelDiagnostics
            //
            this.btnCancelDiagnostics.Anchor =
                ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Right));
            this.btnCancelDiagnostics.Location =
                new System.Drawing.Point(749, 2);
            this.btnCancelDiagnostics.Name = "btnCancelDiagnostics";
            this.btnCancelDiagnostics.Size =
                new System.Drawing.Size(140, 28);
            this.btnCancelDiagnostics.TabIndex = 3;
            this.btnCancelDiagnostics.Text = "Cancel Diagnostics";
            this.btnCancelDiagnostics.UseVisualStyleBackColor = true;

            //
            // btnClose
            //
            this.btnClose.Anchor =
                ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Right));
            this.btnClose.DialogResult =
                System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.Location = new System.Drawing.Point(895, 2);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(131, 28);
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;

            //
            // stsDiagnostics
            //
            this.stsDiagnostics.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[] {
                    this.stlStatus,
                    this.stlCheckCount,
                    this.stlPassedCount,
                    this.stlWarningCount,
                    this.stlFailedCount,
                    this.stlElapsedTime});
            this.stsDiagnostics.Location =
                new System.Drawing.Point(0, 662);
            this.stsDiagnostics.Name = "stsDiagnostics";
            this.stsDiagnostics.Size = new System.Drawing.Size(1050, 22);
            this.stsDiagnostics.TabIndex = 5;

            //
            // stlStatus
            //
            this.stlStatus.Name = "stlStatus";
            this.stlStatus.Spring = true;
            this.stlStatus.Text = "Ready";
            this.stlStatus.TextAlign =
                System.Drawing.ContentAlignment.MiddleLeft;

            //
            // stlCheckCount
            //
            this.stlCheckCount.Name = "stlCheckCount";
            this.stlCheckCount.Text = "Checks: 0";

            //
            // stlPassedCount
            //
            this.stlPassedCount.Name = "stlPassedCount";
            this.stlPassedCount.Text = "Passed: 0";

            //
            // stlWarningCount
            //
            this.stlWarningCount.Name = "stlWarningCount";
            this.stlWarningCount.Text = "Warnings: 0";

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
            // cmsDiagnosticCategories
            //
            this.cmsDiagnosticCategories.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[] {
                    this.mnuCategoryRunDiagnostics,
                    this.mnuCategoryRefresh,
                    this.mnuCategorySeparator1,
                    this.mnuCategoryExpandAll,
                    this.mnuCategoryCollapseAll,
                    this.mnuCategoryProperties});
            this.cmsDiagnosticCategories.Name =
                "cmsDiagnosticCategories";

            //
            // Category context menu items
            //
            this.mnuCategoryRunDiagnostics.Name =
                "mnuCategoryRunDiagnostics";
            this.mnuCategoryRunDiagnostics.Text =
                "Run Category Diagnostics";

            this.mnuCategoryRefresh.Name = "mnuCategoryRefresh";
            this.mnuCategoryRefresh.Text = "Refresh Category";

            this.mnuCategorySeparator1.Name = "mnuCategorySeparator1";

            this.mnuCategoryExpandAll.Name = "mnuCategoryExpandAll";
            this.mnuCategoryExpandAll.Text = "Expand All";

            this.mnuCategoryCollapseAll.Name = "mnuCategoryCollapseAll";
            this.mnuCategoryCollapseAll.Text = "Collapse All";

            this.mnuCategoryProperties.Name = "mnuCategoryProperties";
            this.mnuCategoryProperties.Text = "Properties";

            //
            // cmsDiagnosticResults
            //
            this.cmsDiagnosticResults.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[] {
                    this.mnuResultViewDetails,
                    this.mnuResultCopy,
                    this.mnuResultCopyAll,
                    this.mnuResultSeparator1,
                    this.mnuResultRunAgain});
            this.cmsDiagnosticResults.Name = "cmsDiagnosticResults";

            //
            // Result context menu items
            //
            this.mnuResultViewDetails.Name = "mnuResultViewDetails";
            this.mnuResultViewDetails.Text = "View Diagnostic Details";

            this.mnuResultCopy.Name = "mnuResultCopy";
            this.mnuResultCopy.Text = "Copy Diagnostic";

            this.mnuResultCopyAll.Name = "mnuResultCopyAll";
            this.mnuResultCopyAll.Text = "Copy All Diagnostics";

            this.mnuResultSeparator1.Name = "mnuResultSeparator1";

            this.mnuResultRunAgain.Name = "mnuResultRunAgain";
            this.mnuResultRunAgain.Text = "Run Check Again";

            //
            // sfdDiagnosticReport
            //
            this.sfdDiagnosticReport.AddExtension = true;
            this.sfdDiagnosticReport.CheckPathExists = true;
            this.sfdDiagnosticReport.DefaultExt = "txt";
            this.sfdDiagnosticReport.FileName =
                "OdysseySDKDiagnosticReport";
            this.sfdDiagnosticReport.Filter =
                "Text Reports (*.txt)|*.txt|" +
                "XML Reports (*.xml)|*.xml|" +
                "JSON Reports (*.json)|*.json|" +
                "HTML Reports (*.html)|*.html|" +
                "CSV Reports (*.csv)|*.csv";
            this.sfdDiagnosticReport.OverwritePrompt = true;
            this.sfdDiagnosticReport.RestoreDirectory = true;
            this.sfdDiagnosticReport.Title =
                "Export SDK Diagnostic Report";
            this.sfdDiagnosticReport.ValidateNames = true;

            //
            // sfdOutputLog
            //
            this.sfdOutputLog.AddExtension = true;
            this.sfdOutputLog.CheckPathExists = true;
            this.sfdOutputLog.DefaultExt = "log";
            this.sfdOutputLog.FileName = "OdysseySDKDiagnostics";
            this.sfdOutputLog.Filter =
                "Log Files (*.log)|*.log|" +
                "Text Files (*.txt)|*.txt";
            this.sfdOutputLog.OverwritePrompt = true;
            this.sfdOutputLog.RestoreDirectory = true;
            this.sfdOutputLog.Title = "Save SDK Diagnostic Output";
            this.sfdOutputLog.ValidateNames = true;

            //
            // ttpDiagnostics
            //
            this.ttpDiagnostics.AutoPopDelay = 5000;
            this.ttpDiagnostics.InitialDelay = 500;
            this.ttpDiagnostics.ReshowDelay = 100;
            this.ttpDiagnostics.ShowAlways = true;

            this.ttpDiagnostics.SetToolTip(
                this.lblSDKStatusValue,
                "Displays the most recently determined SDK health status.");

            this.ttpDiagnostics.SetToolTip(
                this.lblSDKVersionValue,
                "Displays the detected Odyssey SDK assembly version.");

            this.ttpDiagnostics.SetToolTip(
                this.lblRuntimeValue,
                "Displays the detected managed runtime version.");

            this.ttpDiagnostics.SetToolTip(
                this.lblSubsystemCountValue,
                "Displays the number of discovered SDK subsystems.");

            this.ttpDiagnostics.SetToolTip(
                this.tvwDiagnosticCategories,
                "Select a diagnostic category to inspect its information.");

            this.ttpDiagnostics.SetToolTip(
                this.chkAutoRefreshPerformance,
                "Automatically refresh process performance measurements.");

            this.ttpDiagnostics.SetToolTip(
                this.nudRefreshInterval,
                "Specifies the performance refresh interval in seconds.");

            this.ttpDiagnostics.SetToolTip(
                this.btnRunDiagnostics,
                "Execute the registered SDK diagnostic checks.");

            this.ttpDiagnostics.SetToolTip(
                this.btnCancelDiagnostics,
                "Request cancellation of the active diagnostic operation.");

            //
            // tmrPerformance
            //
            this.tmrPerformance.Enabled = false;
            this.tmrPerformance.Interval = 5000;

            //
            // bgwDiagnostics
            //
            this.bgwDiagnostics.WorkerReportsProgress = true;
            this.bgwDiagnostics.WorkerSupportsCancellation = true;

            //
            // OdysseySDKDiagnosticsForm
            //
            this.AutoScaleDimensions =
                new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode =
                System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(1050, 684);

            this.Controls.Add(this.spcMain);
            this.Controls.Add(this.pnlOverview);
            this.Controls.Add(this.tlsDiagnostics);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.stsDiagnostics);

            this.FormBorderStyle =
                System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(1000, 610);
            this.Name = "OdysseySDKDiagnosticsForm";
            this.ShowInTaskbar = false;
            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Odyssey Desktop - SDK Diagnostics";

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();

            this.tlsDiagnostics.ResumeLayout(false);
            this.tlsDiagnostics.PerformLayout();

            this.pnlOverview.ResumeLayout(false);
            this.tblOverview.ResumeLayout(false);

            this.spcMain.Panel1.ResumeLayout(false);
            this.spcMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcMain)).EndInit();
            this.spcMain.ResumeLayout(false);

            this.spcWorkspace.Panel1.ResumeLayout(false);
            this.spcWorkspace.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcWorkspace)).EndInit();
            this.spcWorkspace.ResumeLayout(false);

            this.tabInspection.ResumeLayout(false);
            this.tpgSystemOverview.ResumeLayout(false);
            this.tpgSubsystems.ResumeLayout(false);
            this.tpgAssemblies.ResumeLayout(false);
            this.tpgCapabilities.ResumeLayout(false);
            this.tpgPerformance.ResumeLayout(false);
            this.tpgProperties.ResumeLayout(false);

            ((System.ComponentModel.ISupportInitialize)(
                this.nudRefreshInterval)).EndInit();

            this.pnlPerformanceOptions.ResumeLayout(false);
            this.pnlPerformanceOptions.PerformLayout();

            this.tabDiagnostics.ResumeLayout(false);
            this.tpgDiagnosticResults.ResumeLayout(false);
            this.tpgDiagnosticResults.PerformLayout();
            this.tpgOutputLog.ResumeLayout(false);
            this.tpgOutputLog.PerformLayout();
            this.tpgExceptions.ResumeLayout(false);
            this.tpgDiagnosticReport.ResumeLayout(false);

            this.tlsResults.ResumeLayout(false);
            this.tlsResults.PerformLayout();
            this.tlsOutput.ResumeLayout(false);
            this.tlsOutput.PerformLayout();

            this.spcExceptions.Panel1.ResumeLayout(false);
            this.spcExceptions.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(
                this.spcExceptions)).EndInit();
            this.spcExceptions.ResumeLayout(false);

            this.pnlFooter.ResumeLayout(false);
            this.stsDiagnostics.ResumeLayout(false);
            this.stsDiagnostics.PerformLayout();

            this.cmsDiagnosticCategories.ResumeLayout(false);
            this.cmsDiagnosticResults.ResumeLayout(false);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblFormTitle;
        private System.Windows.Forms.Label lblFormDescription;

        private System.Windows.Forms.ToolStrip tlsDiagnostics;
        private System.Windows.Forms.ToolStripButton tsbRefresh;
        private System.Windows.Forms.ToolStripButton tsbRunDiagnostics;
        private System.Windows.Forms.ToolStripButton tsbCancelDiagnostics;
        private System.Windows.Forms.ToolStripSeparator tlsSeparator1;
        private System.Windows.Forms.ToolStripButton tsbCopyReport;
        private System.Windows.Forms.ToolStripButton tsbExportReport;
        private System.Windows.Forms.ToolStripSeparator tlsSeparator2;
        private System.Windows.Forms.ToolStripButton tsbClearOutput;

        private System.Windows.Forms.Panel pnlOverview;
        private System.Windows.Forms.TableLayoutPanel tblOverview;

        private System.Windows.Forms.Label lblSDKStatus;
        private System.Windows.Forms.Label lblSDKStatusValue;
        private System.Windows.Forms.Label lblSDKVersion;
        private System.Windows.Forms.Label lblSDKVersionValue;
        private System.Windows.Forms.Label lblRuntime;
        private System.Windows.Forms.Label lblRuntimeValue;
        private System.Windows.Forms.Label lblSubsystemCount;
        private System.Windows.Forms.Label lblSubsystemCountValue;

        private System.Windows.Forms.SplitContainer spcMain;
        private System.Windows.Forms.SplitContainer spcWorkspace;

        private System.Windows.Forms.Label lblDiagnosticCategories;
        private System.Windows.Forms.TreeView tvwDiagnosticCategories;

        private System.Windows.Forms.TabControl tabInspection;
        private System.Windows.Forms.TabPage tpgSystemOverview;
        private System.Windows.Forms.TabPage tpgSubsystems;
        private System.Windows.Forms.TabPage tpgAssemblies;
        private System.Windows.Forms.TabPage tpgCapabilities;
        private System.Windows.Forms.TabPage tpgPerformance;
        private System.Windows.Forms.TabPage tpgProperties;

        private System.Windows.Forms.ListView lvwSystemOverview;
        private System.Windows.Forms.ColumnHeader colOverviewProperty;
        private System.Windows.Forms.ColumnHeader colOverviewValue;

        private System.Windows.Forms.ListView lvwSubsystems;
        private System.Windows.Forms.ColumnHeader colSubsystemName;
        private System.Windows.Forms.ColumnHeader colSubsystemCategory;
        private System.Windows.Forms.ColumnHeader colSubsystemVersion;
        private System.Windows.Forms.ColumnHeader colSubsystemStatus;
        private System.Windows.Forms.ColumnHeader colSubsystemDescription;

        private System.Windows.Forms.ListView lvwAssemblies;
        private System.Windows.Forms.ColumnHeader colAssemblyName;
        private System.Windows.Forms.ColumnHeader colAssemblyVersion;
        private System.Windows.Forms.ColumnHeader colAssemblyRuntime;
        private System.Windows.Forms.ColumnHeader colAssemblyArchitecture;
        private System.Windows.Forms.ColumnHeader colAssemblyStatus;
        private System.Windows.Forms.ColumnHeader colAssemblyLocation;

        private System.Windows.Forms.ListView lvwCapabilities;
        private System.Windows.Forms.ColumnHeader colCapabilityName;
        private System.Windows.Forms.ColumnHeader colCapabilityCategory;
        private System.Windows.Forms.ColumnHeader colCapabilityStatus;
        private System.Windows.Forms.ColumnHeader colCapabilityProvider;
        private System.Windows.Forms.ColumnHeader colCapabilityDescription;

        private System.Windows.Forms.Panel pnlPerformanceOptions;
        private System.Windows.Forms.CheckBox chkAutoRefreshPerformance;
        private System.Windows.Forms.Label lblRefreshInterval;
        private System.Windows.Forms.NumericUpDown nudRefreshInterval;
        private System.Windows.Forms.Label lblRefreshIntervalUnit;
        private System.Windows.Forms.Button btnRefreshPerformance;

        private System.Windows.Forms.ListView lvwPerformance;
        private System.Windows.Forms.ColumnHeader colPerformanceMetric;
        private System.Windows.Forms.ColumnHeader colPerformanceCurrent;
        private System.Windows.Forms.ColumnHeader colPerformancePeak;
        private System.Windows.Forms.ColumnHeader colPerformanceUnit;
        private System.Windows.Forms.ColumnHeader colPerformanceDescription;

        private System.Windows.Forms.PropertyGrid prgDiagnosticProperties;

        private System.Windows.Forms.TabControl tabDiagnostics;
        private System.Windows.Forms.TabPage tpgDiagnosticResults;
        private System.Windows.Forms.TabPage tpgOutputLog;
        private System.Windows.Forms.TabPage tpgExceptions;
        private System.Windows.Forms.TabPage tpgDiagnosticReport;

        private System.Windows.Forms.ToolStrip tlsResults;
        private System.Windows.Forms.ToolStripButton tsbShowPassed;
        private System.Windows.Forms.ToolStripButton tsbShowErrors;
        private System.Windows.Forms.ToolStripButton tsbShowWarnings;
        private System.Windows.Forms.ToolStripButton tsbShowInformation;
        private System.Windows.Forms.ToolStripSeparator tlsResultsSeparator1;
        private System.Windows.Forms.ToolStripButton tsbClearResults;

        private System.Windows.Forms.ListView lvwDiagnosticResults;
        private System.Windows.Forms.ColumnHeader colResultSeverity;
        private System.Windows.Forms.ColumnHeader colResultCode;
        private System.Windows.Forms.ColumnHeader colResultSubsystem;
        private System.Windows.Forms.ColumnHeader colResultMessage;
        private System.Windows.Forms.ColumnHeader colResultDuration;

        private System.Windows.Forms.ToolStrip tlsOutput;
        private System.Windows.Forms.ToolStripButton tsbCopyOutput;
        private System.Windows.Forms.ToolStripButton tsbSaveOutput;
        private System.Windows.Forms.ToolStripButton tsbClearOutputLog;
        private System.Windows.Forms.RichTextBox rtbOutputLog;

        private System.Windows.Forms.SplitContainer spcExceptions;
        private System.Windows.Forms.ListView lvwExceptions;
        private System.Windows.Forms.ColumnHeader colExceptionTime;
        private System.Windows.Forms.ColumnHeader colExceptionType;
        private System.Windows.Forms.ColumnHeader colExceptionSource;
        private System.Windows.Forms.ColumnHeader colExceptionMessage;
        private System.Windows.Forms.RichTextBox rtbExceptionDetails;

        private System.Windows.Forms.RichTextBox rtbDiagnosticReport;

        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.ProgressBar prbDiagnostics;
        private System.Windows.Forms.Label lblDiagnosticProgress;
        private System.Windows.Forms.Button btnRunDiagnostics;
        private System.Windows.Forms.Button btnCancelDiagnostics;
        private System.Windows.Forms.Button btnClose;

        private System.Windows.Forms.StatusStrip stsDiagnostics;
        private System.Windows.Forms.ToolStripStatusLabel stlStatus;
        private System.Windows.Forms.ToolStripStatusLabel stlCheckCount;
        private System.Windows.Forms.ToolStripStatusLabel stlPassedCount;
        private System.Windows.Forms.ToolStripStatusLabel stlWarningCount;
        private System.Windows.Forms.ToolStripStatusLabel stlFailedCount;
        private System.Windows.Forms.ToolStripStatusLabel stlElapsedTime;

        private System.Windows.Forms.ContextMenuStrip cmsDiagnosticCategories;
        private System.Windows.Forms.ToolStripMenuItem mnuCategoryRunDiagnostics;
        private System.Windows.Forms.ToolStripMenuItem mnuCategoryRefresh;
        private System.Windows.Forms.ToolStripSeparator mnuCategorySeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuCategoryExpandAll;
        private System.Windows.Forms.ToolStripMenuItem mnuCategoryCollapseAll;
        private System.Windows.Forms.ToolStripMenuItem mnuCategoryProperties;

        private System.Windows.Forms.ContextMenuStrip cmsDiagnosticResults;
        private System.Windows.Forms.ToolStripMenuItem mnuResultViewDetails;
        private System.Windows.Forms.ToolStripMenuItem mnuResultCopy;
        private System.Windows.Forms.ToolStripMenuItem mnuResultCopyAll;
        private System.Windows.Forms.ToolStripSeparator mnuResultSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuResultRunAgain;

        private System.Windows.Forms.SaveFileDialog sfdDiagnosticReport;
        private System.Windows.Forms.SaveFileDialog sfdOutputLog;

        private System.Windows.Forms.ToolTip ttpDiagnostics;
        private System.Windows.Forms.Timer tmrPerformance;
        private System.ComponentModel.BackgroundWorker bgwDiagnostics;
    }
}
