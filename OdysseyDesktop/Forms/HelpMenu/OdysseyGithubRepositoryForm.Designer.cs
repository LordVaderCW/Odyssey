namespace OdysseyDesktop.Forms.HelpMenu
{
    partial class OdysseyGithubRepositoryForm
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

            this.grpRepositoryInformation = new System.Windows.Forms.GroupBox();
            this.lblRepositoryUrl = new System.Windows.Forms.Label();
            this.txtRepositoryUrl = new System.Windows.Forms.TextBox();
            this.btnOpenRepository = new System.Windows.Forms.Button();
            this.lblRepositoryOwner = new System.Windows.Forms.Label();
            this.lblDefaultBranch = new System.Windows.Forms.Label();
            this.lblRepositoryLicense = new System.Windows.Forms.Label();
            this.lblRepositoryStars = new System.Windows.Forms.Label();
            this.lblRepositoryForks = new System.Windows.Forms.Label();
            this.lblOpenIssues = new System.Windows.Forms.Label();
            this.lblLatestRelease = new System.Windows.Forms.Label();
            this.lblLastUpdated = new System.Windows.Forms.Label();

            this.tlsRepository = new System.Windows.Forms.ToolStrip();
            this.tsbRefresh = new System.Windows.Forms.ToolStripButton();
            this.tlsSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbOpenSourceCode = new System.Windows.Forms.ToolStripButton();
            this.tsbDownload = new System.Windows.Forms.ToolStripDropDownButton();
            this.mnuDownloadSource = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDownloadLatestRelease = new System.Windows.Forms.ToolStripMenuItem();
            this.tlsSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbReportIssue = new System.Windows.Forms.ToolStripButton();
            this.tsbDiscussions = new System.Windows.Forms.ToolStripButton();
            this.tsbContribute = new System.Windows.Forms.ToolStripButton();

            this.tabRepository = new System.Windows.Forms.TabControl();

            this.tpgOverview = new System.Windows.Forms.TabPage();
            this.tpgReleases = new System.Windows.Forms.TabPage();
            this.tpgIssues = new System.Windows.Forms.TabPage();
            this.tpgCommits = new System.Windows.Forms.TabPage();
            this.tpgBranches = new System.Windows.Forms.TabPage();
            this.tpgContributors = new System.Windows.Forms.TabPage();

            this.lblOverview = new System.Windows.Forms.Label();
            this.rtbRepositoryDescription = new System.Windows.Forms.RichTextBox();
            this.lnkReadme = new System.Windows.Forms.LinkLabel();
            this.lnkDocumentation = new System.Windows.Forms.LinkLabel();
            this.lnkLicense = new System.Windows.Forms.LinkLabel();
            this.lnkWiki = new System.Windows.Forms.LinkLabel();

            this.spcReleases = new System.Windows.Forms.SplitContainer();
            this.lvwReleases = new System.Windows.Forms.ListView();
            this.colReleaseName = new System.Windows.Forms.ColumnHeader();
            this.colReleaseTag = new System.Windows.Forms.ColumnHeader();
            this.colReleaseDate = new System.Windows.Forms.ColumnHeader();
            this.colReleaseAuthor = new System.Windows.Forms.ColumnHeader();
            this.colReleaseType = new System.Windows.Forms.ColumnHeader();
            this.colReleaseAssets = new System.Windows.Forms.ColumnHeader();

            this.pnlReleaseDetails = new System.Windows.Forms.Panel();
            this.lblReleaseNotes = new System.Windows.Forms.Label();
            this.rtbReleaseNotes = new System.Windows.Forms.RichTextBox();
            this.pnlReleaseActions = new System.Windows.Forms.Panel();
            this.cboReleaseAssets = new System.Windows.Forms.ComboBox();
            this.btnDownloadAsset = new System.Windows.Forms.Button();
            this.btnOpenRelease = new System.Windows.Forms.Button();

            this.pnlIssueFilter = new System.Windows.Forms.Panel();
            this.lblIssueState = new System.Windows.Forms.Label();
            this.cboIssueState = new System.Windows.Forms.ComboBox();
            this.lblIssueSearch = new System.Windows.Forms.Label();
            this.txtIssueSearch = new System.Windows.Forms.TextBox();
            this.btnSearchIssues = new System.Windows.Forms.Button();
            this.btnNewIssue = new System.Windows.Forms.Button();

            this.lvwIssues = new System.Windows.Forms.ListView();
            this.colIssueNumber = new System.Windows.Forms.ColumnHeader();
            this.colIssueTitle = new System.Windows.Forms.ColumnHeader();
            this.colIssueState = new System.Windows.Forms.ColumnHeader();
            this.colIssueAuthor = new System.Windows.Forms.ColumnHeader();
            this.colIssueLabels = new System.Windows.Forms.ColumnHeader();
            this.colIssueUpdated = new System.Windows.Forms.ColumnHeader();

            this.pnlCommitFilter = new System.Windows.Forms.Panel();
            this.lblCommitBranch = new System.Windows.Forms.Label();
            this.cboCommitBranch = new System.Windows.Forms.ComboBox();
            this.lblCommitCount = new System.Windows.Forms.Label();
            this.cboCommitCount = new System.Windows.Forms.ComboBox();
            this.btnRefreshCommits = new System.Windows.Forms.Button();

            this.lvwCommits = new System.Windows.Forms.ListView();
            this.colCommitSHA = new System.Windows.Forms.ColumnHeader();
            this.colCommitMessage = new System.Windows.Forms.ColumnHeader();
            this.colCommitAuthor = new System.Windows.Forms.ColumnHeader();
            this.colCommitDate = new System.Windows.Forms.ColumnHeader();

            this.lvwBranches = new System.Windows.Forms.ListView();
            this.colBranchName = new System.Windows.Forms.ColumnHeader();
            this.colBranchSHA = new System.Windows.Forms.ColumnHeader();
            this.colBranchProtected = new System.Windows.Forms.ColumnHeader();
            this.colBranchDefault = new System.Windows.Forms.ColumnHeader();

            this.lvwContributors = new System.Windows.Forms.ListView();
            this.colContributorName = new System.Windows.Forms.ColumnHeader();
            this.colContributorType = new System.Windows.Forms.ColumnHeader();
            this.colContributorCommits = new System.Windows.Forms.ColumnHeader();
            this.colContributorProfile = new System.Windows.Forms.ColumnHeader();

            this.cmsReleases = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuReleaseOpen = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuReleaseCopyTag = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuReleaseCopyUrl = new System.Windows.Forms.ToolStripMenuItem();

            this.cmsIssues = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuIssueOpen = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuIssueCopyNumber = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuIssueCopyUrl = new System.Windows.Forms.ToolStripMenuItem();

            this.cmsCommits = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuCommitOpen = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCommitCopySHA = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCommitCopyUrl = new System.Windows.Forms.ToolStripMenuItem();

            this.cmsBranches = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuBranchOpen = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBranchCopyName = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBranchCopySHA = new System.Windows.Forms.ToolStripMenuItem();

            this.cmsContributors = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuContributorOpen = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuContributorCopyName = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuContributorCopyUrl = new System.Windows.Forms.ToolStripMenuItem();

            this.lblSeparator = new System.Windows.Forms.Label();
            this.btnCopyRepositoryUrl = new System.Windows.Forms.Button();
            this.btnCheckForUpdates = new System.Windows.Forms.Button();
            this.btnCancelOperation = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();

            this.stsRepository = new System.Windows.Forms.StatusStrip();
            this.stlStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlConnectionStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlRateLimit = new System.Windows.Forms.ToolStripStatusLabel();
            this.stpRepositoryProgress = new System.Windows.Forms.ToolStripProgressBar();

            this.sfdDownloadAsset = new System.Windows.Forms.SaveFileDialog();
            this.ttpRepository = new System.Windows.Forms.ToolTip(this.components);
            this.bgwRepository = new System.ComponentModel.BackgroundWorker();

            this.components.Add(this.sfdDownloadAsset);
            this.components.Add(this.bgwRepository);

            this.pnlHeader.SuspendLayout();
            this.grpRepositoryInformation.SuspendLayout();
            this.tlsRepository.SuspendLayout();
            this.tabRepository.SuspendLayout();

            this.tpgOverview.SuspendLayout();
            this.tpgReleases.SuspendLayout();
            this.tpgIssues.SuspendLayout();
            this.tpgCommits.SuspendLayout();
            this.tpgBranches.SuspendLayout();
            this.tpgContributors.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)
                (this.spcReleases)).BeginInit();

            this.spcReleases.Panel1.SuspendLayout();
            this.spcReleases.Panel2.SuspendLayout();
            this.spcReleases.SuspendLayout();

            this.pnlReleaseDetails.SuspendLayout();
            this.pnlReleaseActions.SuspendLayout();
            this.pnlIssueFilter.SuspendLayout();
            this.pnlCommitFilter.SuspendLayout();

            this.cmsReleases.SuspendLayout();
            this.cmsIssues.SuspendLayout();
            this.cmsCommits.SuspendLayout();
            this.cmsBranches.SuspendLayout();
            this.cmsContributors.SuspendLayout();

            this.stsRepository.SuspendLayout();
            this.SuspendLayout();

            //
            // pnlHeader
            //
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblDescription);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1000, 72);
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
            this.lblTitle.Text = "Odyssey GitHub Repository";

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
                "Access source code, releases, development activity " +
                "and community resources.";

            //
            // grpRepositoryInformation
            //
            this.grpRepositoryInformation.Anchor =
                ((System.Windows.Forms.AnchorStyles)
                (((System.Windows.Forms.AnchorStyles.Top |
                   System.Windows.Forms.AnchorStyles.Left) |
                   System.Windows.Forms.AnchorStyles.Right)));
            this.grpRepositoryInformation.Controls.Add(this.lblRepositoryUrl);
            this.grpRepositoryInformation.Controls.Add(this.txtRepositoryUrl);
            this.grpRepositoryInformation.Controls.Add(this.btnOpenRepository);
            this.grpRepositoryInformation.Controls.Add(this.lblRepositoryOwner);
            this.grpRepositoryInformation.Controls.Add(this.lblDefaultBranch);
            this.grpRepositoryInformation.Controls.Add(this.lblRepositoryLicense);
            this.grpRepositoryInformation.Controls.Add(this.lblRepositoryStars);
            this.grpRepositoryInformation.Controls.Add(this.lblRepositoryForks);
            this.grpRepositoryInformation.Controls.Add(this.lblOpenIssues);
            this.grpRepositoryInformation.Controls.Add(this.lblLatestRelease);
            this.grpRepositoryInformation.Controls.Add(this.lblLastUpdated);
            this.grpRepositoryInformation.Location =
                new System.Drawing.Point(12, 84);
            this.grpRepositoryInformation.Name = "grpRepositoryInformation";
            this.grpRepositoryInformation.Size =
                new System.Drawing.Size(976, 112);
            this.grpRepositoryInformation.TabIndex = 1;
            this.grpRepositoryInformation.TabStop = false;
            this.grpRepositoryInformation.Text = "Repository Information";

            //
            // lblRepositoryUrl
            //
            this.lblRepositoryUrl.AutoSize = true;
            this.lblRepositoryUrl.Location =
                new System.Drawing.Point(12, 23);
            this.lblRepositoryUrl.Name = "lblRepositoryUrl";
            this.lblRepositoryUrl.TabIndex = 0;
            this.lblRepositoryUrl.Text = "Repository:";

            //
            // txtRepositoryUrl
            //
            this.txtRepositoryUrl.Anchor =
                ((System.Windows.Forms.AnchorStyles)
                (((System.Windows.Forms.AnchorStyles.Top |
                   System.Windows.Forms.AnchorStyles.Left) |
                   System.Windows.Forms.AnchorStyles.Right)));
            this.txtRepositoryUrl.BackColor = System.Drawing.Color.White;
            this.txtRepositoryUrl.Location =
                new System.Drawing.Point(108, 20);
            this.txtRepositoryUrl.Name = "txtRepositoryUrl";
            this.txtRepositoryUrl.ReadOnly = true;
            this.txtRepositoryUrl.Size =
                new System.Drawing.Size(720, 20);
            this.txtRepositoryUrl.TabIndex = 1;
            this.txtRepositoryUrl.Text =
                "https://github.com/LordVaderCW/Odyssey";

            //
            // btnOpenRepository
            //
            this.btnOpenRepository.Anchor =
                ((System.Windows.Forms.AnchorStyles)
                ((System.Windows.Forms.AnchorStyles.Top |
                  System.Windows.Forms.AnchorStyles.Right)));
            this.btnOpenRepository.Location =
                new System.Drawing.Point(836, 18);
            this.btnOpenRepository.Name = "btnOpenRepository";
            this.btnOpenRepository.Size =
                new System.Drawing.Size(128, 24);
            this.btnOpenRepository.TabIndex = 2;
            this.btnOpenRepository.Text = "Open Repository";
            this.btnOpenRepository.UseVisualStyleBackColor = true;

            //
            // lblRepositoryOwner
            //
            this.lblRepositoryOwner.AutoSize = true;
            this.lblRepositoryOwner.Location =
                new System.Drawing.Point(12, 54);
            this.lblRepositoryOwner.Name = "lblRepositoryOwner";
            this.lblRepositoryOwner.TabIndex = 3;
            this.lblRepositoryOwner.Text = "Owner: LordVaderCW";

            //
            // lblDefaultBranch
            //
            this.lblDefaultBranch.AutoEllipsis = true;
            this.lblDefaultBranch.Location =
                new System.Drawing.Point(310, 54);
            this.lblDefaultBranch.Name = "lblDefaultBranch";
            this.lblDefaultBranch.Size =
                new System.Drawing.Size(290, 16);
            this.lblDefaultBranch.TabIndex = 4;
            this.lblDefaultBranch.Text = "Default branch: Not loaded";

            //
            // lblRepositoryLicense
            //
            this.lblRepositoryLicense.Anchor =
                ((System.Windows.Forms.AnchorStyles)
                (((System.Windows.Forms.AnchorStyles.Top |
                   System.Windows.Forms.AnchorStyles.Left) |
                   System.Windows.Forms.AnchorStyles.Right)));
            this.lblRepositoryLicense.AutoEllipsis = true;
            this.lblRepositoryLicense.Location =
                new System.Drawing.Point(620, 54);
            this.lblRepositoryLicense.Name = "lblRepositoryLicense";
            this.lblRepositoryLicense.Size =
                new System.Drawing.Size(344, 16);
            this.lblRepositoryLicense.TabIndex = 5;
            this.lblRepositoryLicense.Text = "Licence: Not loaded";

            //
            // lblRepositoryStars
            //
            this.lblRepositoryStars.AutoSize = true;
            this.lblRepositoryStars.Location =
                new System.Drawing.Point(12, 84);
            this.lblRepositoryStars.Name = "lblRepositoryStars";
            this.lblRepositoryStars.TabIndex = 6;
            this.lblRepositoryStars.Text = "Stars: --";

            //
            // lblRepositoryForks
            //
            this.lblRepositoryForks.AutoSize = true;
            this.lblRepositoryForks.Location =
                new System.Drawing.Point(160, 84);
            this.lblRepositoryForks.Name = "lblRepositoryForks";
            this.lblRepositoryForks.TabIndex = 7;
            this.lblRepositoryForks.Text = "Forks: --";

            //
            // lblOpenIssues
            //
            this.lblOpenIssues.AutoSize = true;
            this.lblOpenIssues.Location =
                new System.Drawing.Point(310, 84);
            this.lblOpenIssues.Name = "lblOpenIssues";
            this.lblOpenIssues.TabIndex = 8;
            this.lblOpenIssues.Text = "Open Issues: --";

            //
            // lblLatestRelease
            //
            this.lblLatestRelease.AutoEllipsis = true;
            this.lblLatestRelease.Location =
                new System.Drawing.Point(470, 84);
            this.lblLatestRelease.Name = "lblLatestRelease";
            this.lblLatestRelease.Size =
                new System.Drawing.Size(240, 16);
            this.lblLatestRelease.TabIndex = 9;
            this.lblLatestRelease.Text = "Latest Release: --";

            //
            // lblLastUpdated
            //
            this.lblLastUpdated.Anchor =
                ((System.Windows.Forms.AnchorStyles)
                (((System.Windows.Forms.AnchorStyles.Top |
                   System.Windows.Forms.AnchorStyles.Left) |
                   System.Windows.Forms.AnchorStyles.Right)));
            this.lblLastUpdated.AutoEllipsis = true;
            this.lblLastUpdated.Location =
                new System.Drawing.Point(720, 84);
            this.lblLastUpdated.Name = "lblLastUpdated";
            this.lblLastUpdated.Size =
                new System.Drawing.Size(244, 16);
            this.lblLastUpdated.TabIndex = 10;
            this.lblLastUpdated.Text = "Last Updated: --";

            //
            // tlsRepository
            //
            this.tlsRepository.Anchor =
                ((System.Windows.Forms.AnchorStyles)
                (((System.Windows.Forms.AnchorStyles.Top |
                   System.Windows.Forms.AnchorStyles.Left) |
                   System.Windows.Forms.AnchorStyles.Right)));
            this.tlsRepository.AutoSize = false;
            this.tlsRepository.Dock = System.Windows.Forms.DockStyle.None;
            this.tlsRepository.GripStyle =
                System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsRepository.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[]
                {
                    this.tsbRefresh,
                    this.tlsSeparator1,
                    this.tsbOpenSourceCode,
                    this.tsbDownload,
                    this.tlsSeparator2,
                    this.tsbReportIssue,
                    this.tsbDiscussions,
                    this.tsbContribute
                });
            this.tlsRepository.Location =
                new System.Drawing.Point(12, 208);
            this.tlsRepository.Name = "tlsRepository";
            this.tlsRepository.Size =
                new System.Drawing.Size(976, 28);
            this.tlsRepository.TabIndex = 2;

            //
            // tsbRefresh
            //
            this.tsbRefresh.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRefresh.Name = "tsbRefresh";
            this.tsbRefresh.Text = "Refresh";
            this.tsbRefresh.ToolTipText =
                "Refresh repository information from GitHub.";

            //
            // tlsSeparator1
            //
            this.tlsSeparator1.Name = "tlsSeparator1";

            //
            // tsbOpenSourceCode
            //
            this.tsbOpenSourceCode.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbOpenSourceCode.Name = "tsbOpenSourceCode";
            this.tsbOpenSourceCode.Text = "Open Source Code";

            //
            // tsbDownload
            //
            this.tsbDownload.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbDownload.DropDownItems.AddRange(
                new System.Windows.Forms.ToolStripItem[]
                {
                    this.mnuDownloadSource,
                    this.mnuDownloadLatestRelease
                });
            this.tsbDownload.Name = "tsbDownload";
            this.tsbDownload.Text = "Download";

            //
            // mnuDownloadSource
            //
            this.mnuDownloadSource.Name = "mnuDownloadSource";
            this.mnuDownloadSource.Text = "Download Source Code";

            //
            // mnuDownloadLatestRelease
            //
            this.mnuDownloadLatestRelease.Enabled = false;
            this.mnuDownloadLatestRelease.Name =
                "mnuDownloadLatestRelease";
            this.mnuDownloadLatestRelease.Text =
                "Download Latest Release";

            //
            // tlsSeparator2
            //
            this.tlsSeparator2.Name = "tlsSeparator2";

            //
            // tsbReportIssue
            //
            this.tsbReportIssue.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbReportIssue.Name = "tsbReportIssue";
            this.tsbReportIssue.Text = "Report Issue";

            //
            // tsbDiscussions
            //
            this.tsbDiscussions.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbDiscussions.Name = "tsbDiscussions";
            this.tsbDiscussions.Text = "Discussions";

            //
            // tsbContribute
            //
            this.tsbContribute.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbContribute.Name = "tsbContribute";
            this.tsbContribute.Text = "Contribute";

            //
            // tabRepository
            //
            this.tabRepository.Anchor =
                ((System.Windows.Forms.AnchorStyles)
                ((((System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Bottom) |
                    System.Windows.Forms.AnchorStyles.Left) |
                    System.Windows.Forms.AnchorStyles.Right)));
            this.tabRepository.Controls.Add(this.tpgOverview);
            this.tabRepository.Controls.Add(this.tpgReleases);
            this.tabRepository.Controls.Add(this.tpgIssues);
            this.tabRepository.Controls.Add(this.tpgCommits);
            this.tabRepository.Controls.Add(this.tpgBranches);
            this.tabRepository.Controls.Add(this.tpgContributors);
            this.tabRepository.Location =
                new System.Drawing.Point(12, 246);
            this.tabRepository.Name = "tabRepository";
            this.tabRepository.SelectedIndex = 0;
            this.tabRepository.Size =
                new System.Drawing.Size(976, 308);
            this.tabRepository.TabIndex = 3;

            //
            // tpgOverview
            //
            this.tpgOverview.Controls.Add(this.lblOverview);
            this.tpgOverview.Controls.Add(this.rtbRepositoryDescription);
            this.tpgOverview.Controls.Add(this.lnkReadme);
            this.tpgOverview.Controls.Add(this.lnkDocumentation);
            this.tpgOverview.Controls.Add(this.lnkLicense);
            this.tpgOverview.Controls.Add(this.lnkWiki);
            this.tpgOverview.Location =
                new System.Drawing.Point(4, 22);
            this.tpgOverview.Name = "tpgOverview";
            this.tpgOverview.Padding = new System.Windows.Forms.Padding(3);
            this.tpgOverview.Size =
                new System.Drawing.Size(968, 282);
            this.tpgOverview.TabIndex = 0;
            this.tpgOverview.Text = "Overview";
            this.tpgOverview.UseVisualStyleBackColor = true;

            //
            // lblOverview
            //
            this.lblOverview.AutoSize = true;
            this.lblOverview.Font = new System.Drawing.Font(
                "Microsoft Sans Serif",
                8.25F,
                System.Drawing.FontStyle.Bold);
            this.lblOverview.Location =
                new System.Drawing.Point(12, 12);
            this.lblOverview.Name = "lblOverview";
            this.lblOverview.TabIndex = 0;
            this.lblOverview.Text = "Repository Overview";

            //
            // rtbRepositoryDescription
            //
            this.rtbRepositoryDescription.Anchor =
                ((System.Windows.Forms.AnchorStyles)
                ((((System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Bottom) |
                    System.Windows.Forms.AnchorStyles.Left) |
                    System.Windows.Forms.AnchorStyles.Right)));
            this.rtbRepositoryDescription.BackColor =
                System.Drawing.Color.White;
            this.rtbRepositoryDescription.BorderStyle =
                System.Windows.Forms.BorderStyle.FixedSingle;
            this.rtbRepositoryDescription.DetectUrls = false;
            this.rtbRepositoryDescription.Location =
                new System.Drawing.Point(12, 32);
            this.rtbRepositoryDescription.Name =
                "rtbRepositoryDescription";
            this.rtbRepositoryDescription.ReadOnly = true;
            this.rtbRepositoryDescription.Size =
                new System.Drawing.Size(944, 204);
            this.rtbRepositoryDescription.TabIndex = 1;
            this.rtbRepositoryDescription.Text =
                "Repository information has not been loaded.\r\n\r\n" +
                "Select Refresh to retrieve information from GitHub.";

            //
            // lnkReadme
            //
            this.lnkReadme.Anchor =
                ((System.Windows.Forms.AnchorStyles)
                ((System.Windows.Forms.AnchorStyles.Bottom |
                  System.Windows.Forms.AnchorStyles.Left)));
            this.lnkReadme.AutoSize = true;
            this.lnkReadme.Location =
                new System.Drawing.Point(12, 252);
            this.lnkReadme.Name = "lnkReadme";
            this.lnkReadme.TabIndex = 2;
            this.lnkReadme.TabStop = true;
            this.lnkReadme.Text = "View README";

            //
            // lnkDocumentation
            //
            this.lnkDocumentation.Anchor =
                ((System.Windows.Forms.AnchorStyles)
                ((System.Windows.Forms.AnchorStyles.Bottom |
                  System.Windows.Forms.AnchorStyles.Left)));
            this.lnkDocumentation.AutoSize = true;
            this.lnkDocumentation.Location =
                new System.Drawing.Point(180, 252);
            this.lnkDocumentation.Name = "lnkDocumentation";
            this.lnkDocumentation.TabIndex = 3;
            this.lnkDocumentation.TabStop = true;
            this.lnkDocumentation.Text = "View Documentation";

            //
            // lnkLicense
            //
            this.lnkLicense.Anchor =
                ((System.Windows.Forms.AnchorStyles)
                ((System.Windows.Forms.AnchorStyles.Bottom |
                  System.Windows.Forms.AnchorStyles.Left)));
            this.lnkLicense.AutoSize = true;
            this.lnkLicense.Location =
                new System.Drawing.Point(370, 252);
            this.lnkLicense.Name = "lnkLicense";
            this.lnkLicense.TabIndex = 4;
            this.lnkLicense.TabStop = true;
            this.lnkLicense.Text = "View Licence";

            //
            // lnkWiki
            //
            this.lnkWiki.Anchor =
                ((System.Windows.Forms.AnchorStyles)
                ((System.Windows.Forms.AnchorStyles.Bottom |
                  System.Windows.Forms.AnchorStyles.Left)));
            this.lnkWiki.AutoSize = true;
            this.lnkWiki.Location =
                new System.Drawing.Point(530, 252);
            this.lnkWiki.Name = "lnkWiki";
            this.lnkWiki.TabIndex = 5;
            this.lnkWiki.TabStop = true;
            this.lnkWiki.Text = "View Project Wiki";

            //
            // tpgReleases
            //
            this.tpgReleases.Controls.Add(this.spcReleases);
            this.tpgReleases.Location =
                new System.Drawing.Point(4, 22);
            this.tpgReleases.Name = "tpgReleases";
            this.tpgReleases.Padding = new System.Windows.Forms.Padding(3);
            this.tpgReleases.Size =
                new System.Drawing.Size(968, 282);
            this.tpgReleases.TabIndex = 1;
            this.tpgReleases.Text = "Releases";
            this.tpgReleases.UseVisualStyleBackColor = true;

            //
            // spcReleases
            //
            this.spcReleases.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spcReleases.FixedPanel =
                System.Windows.Forms.FixedPanel.None;
            this.spcReleases.IsSplitterFixed = false;
            this.spcReleases.Location =
                new System.Drawing.Point(3, 3);
            this.spcReleases.Name = "spcReleases";
            this.spcReleases.Orientation =
                System.Windows.Forms.Orientation.Horizontal;

            //
            // spcReleases.Panel1
            //
            this.spcReleases.Panel1.Controls.Add(this.lvwReleases);

            //
            // spcReleases.Panel2
            //
            this.spcReleases.Panel2.Controls.Add(this.pnlReleaseDetails);

            this.spcReleases.Size =
                new System.Drawing.Size(962, 276);
            this.spcReleases.SplitterDistance = 124;
            this.spcReleases.SplitterWidth = 6;
            this.spcReleases.Panel1MinSize = 60;
            this.spcReleases.Panel2MinSize = 100;
            this.spcReleases.TabIndex = 0;

            //
            // lvwReleases
            //
            this.lvwReleases.Columns.AddRange(
                new System.Windows.Forms.ColumnHeader[]
                {
                    this.colReleaseName,
                    this.colReleaseTag,
                    this.colReleaseDate,
                    this.colReleaseAuthor,
                    this.colReleaseType,
                    this.colReleaseAssets
                });
            this.lvwReleases.ContextMenuStrip = this.cmsReleases;
            this.lvwReleases.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwReleases.FullRowSelect = true;
            this.lvwReleases.GridLines = true;
            this.lvwReleases.HideSelection = false;
            this.lvwReleases.MultiSelect = false;
            this.lvwReleases.Name = "lvwReleases";
            this.lvwReleases.TabIndex = 0;
            this.lvwReleases.UseCompatibleStateImageBehavior = false;
            this.lvwReleases.View = System.Windows.Forms.View.Details;

            //
            // colReleaseName
            //
            this.colReleaseName.Text = "Release";
            this.colReleaseName.Width = 260;

            //
            // colReleaseTag
            //
            this.colReleaseTag.Text = "Tag";
            this.colReleaseTag.Width = 110;

            //
            // colReleaseDate
            //
            this.colReleaseDate.Text = "Published";
            this.colReleaseDate.Width = 150;

            //
            // colReleaseAuthor
            //
            this.colReleaseAuthor.Text = "Author";
            this.colReleaseAuthor.Width = 150;

            //
            // colReleaseType
            //
            this.colReleaseType.Text = "Type";
            this.colReleaseType.Width = 110;

            //
            // colReleaseAssets
            //
            this.colReleaseAssets.Text = "Assets";
            this.colReleaseAssets.Width = 80;
            this.colReleaseAssets.TextAlign =
                System.Windows.Forms.HorizontalAlignment.Right;

            //
            // pnlReleaseDetails
            //
            this.pnlReleaseDetails.Controls.Add(this.rtbReleaseNotes);
            this.pnlReleaseDetails.Controls.Add(this.pnlReleaseActions);
            this.pnlReleaseDetails.Controls.Add(this.lblReleaseNotes);
            this.pnlReleaseDetails.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.pnlReleaseDetails.Name = "pnlReleaseDetails";
            this.pnlReleaseDetails.TabIndex = 0;

            //
            // lblReleaseNotes
            //
            this.lblReleaseNotes.BackColor =
                System.Drawing.SystemColors.ControlLight;
            this.lblReleaseNotes.Dock =
                System.Windows.Forms.DockStyle.Top;
            this.lblReleaseNotes.Font = new System.Drawing.Font(
                "Microsoft Sans Serif",
                8.25F,
                System.Drawing.FontStyle.Bold);
            this.lblReleaseNotes.Name = "lblReleaseNotes";
            this.lblReleaseNotes.Size =
                new System.Drawing.Size(962, 24);
            this.lblReleaseNotes.TabIndex = 0;
            this.lblReleaseNotes.Text = "Release Notes";
            this.lblReleaseNotes.TextAlign =
                System.Drawing.ContentAlignment.MiddleLeft;

            //
            // rtbReleaseNotes
            //
            this.rtbReleaseNotes.BackColor = System.Drawing.Color.White;
            this.rtbReleaseNotes.BorderStyle =
                System.Windows.Forms.BorderStyle.FixedSingle;
            this.rtbReleaseNotes.DetectUrls = false;
            this.rtbReleaseNotes.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.rtbReleaseNotes.Name = "rtbReleaseNotes";
            this.rtbReleaseNotes.ReadOnly = true;
            this.rtbReleaseNotes.TabIndex = 1;
            this.rtbReleaseNotes.Text =
                "Select a release to view its release notes.";

            //
            // pnlReleaseActions
            //
            this.pnlReleaseActions.Controls.Add(this.cboReleaseAssets);
            this.pnlReleaseActions.Controls.Add(this.btnDownloadAsset);
            this.pnlReleaseActions.Controls.Add(this.btnOpenRelease);
            this.pnlReleaseActions.Dock =
                System.Windows.Forms.DockStyle.Bottom;
            this.pnlReleaseActions.Name = "pnlReleaseActions";
            this.pnlReleaseActions.Size =
                new System.Drawing.Size(962, 34);
            this.pnlReleaseActions.TabIndex = 2;

            //
            // cboReleaseAssets
            //
            this.cboReleaseAssets.Anchor =
                ((System.Windows.Forms.AnchorStyles)
                (((System.Windows.Forms.AnchorStyles.Top |
                   System.Windows.Forms.AnchorStyles.Left) |
                   System.Windows.Forms.AnchorStyles.Right)));
            this.cboReleaseAssets.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboReleaseAssets.Enabled = false;
            this.cboReleaseAssets.FormattingEnabled = true;
            this.cboReleaseAssets.Items.AddRange(
                new object[]
                {
                    "No release assets available"
                });
            this.cboReleaseAssets.Location =
                new System.Drawing.Point(4, 7);
            this.cboReleaseAssets.Name = "cboReleaseAssets";
            this.cboReleaseAssets.Size =
                new System.Drawing.Size(686, 21);
            this.cboReleaseAssets.TabIndex = 0;

            //
            // btnDownloadAsset
            //
            this.btnDownloadAsset.Anchor =
                ((System.Windows.Forms.AnchorStyles)
                ((System.Windows.Forms.AnchorStyles.Top |
                  System.Windows.Forms.AnchorStyles.Right)));
            this.btnDownloadAsset.Enabled = false;
            this.btnDownloadAsset.Location =
                new System.Drawing.Point(698, 5);
            this.btnDownloadAsset.Name = "btnDownloadAsset";
            this.btnDownloadAsset.Size =
                new System.Drawing.Size(128, 25);
            this.btnDownloadAsset.TabIndex = 1;
            this.btnDownloadAsset.Text = "Download Asset";
            this.btnDownloadAsset.UseVisualStyleBackColor = true;

            //
            // btnOpenRelease
            //
            this.btnOpenRelease.Anchor =
                ((System.Windows.Forms.AnchorStyles)
                ((System.Windows.Forms.AnchorStyles.Top |
                  System.Windows.Forms.AnchorStyles.Right)));
            this.btnOpenRelease.Enabled = false;
            this.btnOpenRelease.Location =
                new System.Drawing.Point(834, 5);
            this.btnOpenRelease.Name = "btnOpenRelease";
            this.btnOpenRelease.Size =
                new System.Drawing.Size(124, 25);
            this.btnOpenRelease.TabIndex = 2;
            this.btnOpenRelease.Text = "Open Release";
            this.btnOpenRelease.UseVisualStyleBackColor = true;

            //
            // tpgIssues
            //
            this.tpgIssues.Controls.Add(this.lvwIssues);
            this.tpgIssues.Controls.Add(this.pnlIssueFilter);
            this.tpgIssues.Location =
                new System.Drawing.Point(4, 22);
            this.tpgIssues.Name = "tpgIssues";
            this.tpgIssues.Padding = new System.Windows.Forms.Padding(3);
            this.tpgIssues.Size =
                new System.Drawing.Size(968, 282);
            this.tpgIssues.TabIndex = 2;
            this.tpgIssues.Text = "Issues";
            this.tpgIssues.UseVisualStyleBackColor = true;

            //
            // pnlIssueFilter
            //
            this.pnlIssueFilter.Controls.Add(this.lblIssueState);
            this.pnlIssueFilter.Controls.Add(this.cboIssueState);
            this.pnlIssueFilter.Controls.Add(this.lblIssueSearch);
            this.pnlIssueFilter.Controls.Add(this.txtIssueSearch);
            this.pnlIssueFilter.Controls.Add(this.btnSearchIssues);
            this.pnlIssueFilter.Controls.Add(this.btnNewIssue);
            this.pnlIssueFilter.Dock =
                System.Windows.Forms.DockStyle.Top;
            this.pnlIssueFilter.Name = "pnlIssueFilter";
            this.pnlIssueFilter.Size =
                new System.Drawing.Size(962, 34);
            this.pnlIssueFilter.TabIndex = 0;

            //
            // lblIssueState
            //
            this.lblIssueState.AutoSize = true;
            this.lblIssueState.Location =
                new System.Drawing.Point(4, 10);
            this.lblIssueState.Name = "lblIssueState";
            this.lblIssueState.TabIndex = 0;
            this.lblIssueState.Text = "State:";

            //
            // cboIssueState
            //
            this.cboIssueState.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboIssueState.FormattingEnabled = true;
            this.cboIssueState.Items.AddRange(
                new object[]
                {
                    "Open Issues",
                    "Closed Issues",
                    "All Issues"
                });
            this.cboIssueState.Location =
                new System.Drawing.Point(48, 6);
            this.cboIssueState.Name = "cboIssueState";
            this.cboIssueState.Size =
                new System.Drawing.Size(150, 21);
            this.cboIssueState.TabIndex = 1;

            //
            // lblIssueSearch
            //
            this.lblIssueSearch.AutoSize = true;
            this.lblIssueSearch.Location =
                new System.Drawing.Point(210, 10);
            this.lblIssueSearch.Name = "lblIssueSearch";
            this.lblIssueSearch.TabIndex = 2;
            this.lblIssueSearch.Text = "Search:";

            //
            // txtIssueSearch
            //
            this.txtIssueSearch.Anchor =
                ((System.Windows.Forms.AnchorStyles)
                (((System.Windows.Forms.AnchorStyles.Top |
                   System.Windows.Forms.AnchorStyles.Left) |
                   System.Windows.Forms.AnchorStyles.Right)));
            this.txtIssueSearch.Location =
                new System.Drawing.Point(260, 7);
            this.txtIssueSearch.Name = "txtIssueSearch";
            this.txtIssueSearch.Size =
                new System.Drawing.Size(478, 20);
            this.txtIssueSearch.TabIndex = 3;

            //
            // btnSearchIssues
            //
            this.btnSearchIssues.Anchor =
                ((System.Windows.Forms.AnchorStyles)
                ((System.Windows.Forms.AnchorStyles.Top |
                  System.Windows.Forms.AnchorStyles.Right)));
            this.btnSearchIssues.Location =
                new System.Drawing.Point(746, 5);
            this.btnSearchIssues.Name = "btnSearchIssues";
            this.btnSearchIssues.Size =
                new System.Drawing.Size(100, 25);
            this.btnSearchIssues.TabIndex = 4;
            this.btnSearchIssues.Text = "Search";
            this.btnSearchIssues.UseVisualStyleBackColor = true;

            //
            // btnNewIssue
            //
            this.btnNewIssue.Anchor =
                ((System.Windows.Forms.AnchorStyles)
                ((System.Windows.Forms.AnchorStyles.Top |
                  System.Windows.Forms.AnchorStyles.Right)));
            this.btnNewIssue.Location =
                new System.Drawing.Point(854, 5);
            this.btnNewIssue.Name = "btnNewIssue";
            this.btnNewIssue.Size =
                new System.Drawing.Size(104, 25);
            this.btnNewIssue.TabIndex = 5;
            this.btnNewIssue.Text = "New Issue";
            this.btnNewIssue.UseVisualStyleBackColor = true;

            //
            // lvwIssues
            //
            this.lvwIssues.Columns.AddRange(
                new System.Windows.Forms.ColumnHeader[]
                {
                    this.colIssueNumber,
                    this.colIssueTitle,
                    this.colIssueState,
                    this.colIssueAuthor,
                    this.colIssueLabels,
                    this.colIssueUpdated
                });
            this.lvwIssues.ContextMenuStrip = this.cmsIssues;
            this.lvwIssues.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwIssues.FullRowSelect = true;
            this.lvwIssues.GridLines = true;
            this.lvwIssues.HideSelection = false;
            this.lvwIssues.MultiSelect = false;
            this.lvwIssues.Name = "lvwIssues";
            this.lvwIssues.ShowItemToolTips = true;
            this.lvwIssues.TabIndex = 1;
            this.lvwIssues.UseCompatibleStateImageBehavior = false;
            this.lvwIssues.View = System.Windows.Forms.View.Details;

            //
            // colIssueNumber
            //
            this.colIssueNumber.Text = "Number";
            this.colIssueNumber.Width = 75;

            //
            // colIssueTitle
            //
            this.colIssueTitle.Text = "Title";
            this.colIssueTitle.Width = 350;

            //
            // colIssueState
            //
            this.colIssueState.Text = "State";
            this.colIssueState.Width = 85;

            //
            // colIssueAuthor
            //
            this.colIssueAuthor.Text = "Author";
            this.colIssueAuthor.Width = 125;

            //
            // colIssueLabels
            //
            this.colIssueLabels.Text = "Labels";
            this.colIssueLabels.Width = 150;

            //
            // colIssueUpdated
            //
            this.colIssueUpdated.Text = "Last Updated";
            this.colIssueUpdated.Width = 150;

            //
            // tpgCommits
            //
            this.tpgCommits.Controls.Add(this.lvwCommits);
            this.tpgCommits.Controls.Add(this.pnlCommitFilter);
            this.tpgCommits.Location =
                new System.Drawing.Point(4, 22);
            this.tpgCommits.Name = "tpgCommits";
            this.tpgCommits.Padding = new System.Windows.Forms.Padding(3);
            this.tpgCommits.Size =
                new System.Drawing.Size(968, 282);
            this.tpgCommits.TabIndex = 3;
            this.tpgCommits.Text = "Commits";
            this.tpgCommits.UseVisualStyleBackColor = true;

            //
            // pnlCommitFilter
            //
            this.pnlCommitFilter.Controls.Add(this.lblCommitBranch);
            this.pnlCommitFilter.Controls.Add(this.cboCommitBranch);
            this.pnlCommitFilter.Controls.Add(this.lblCommitCount);
            this.pnlCommitFilter.Controls.Add(this.cboCommitCount);
            this.pnlCommitFilter.Controls.Add(this.btnRefreshCommits);
            this.pnlCommitFilter.Dock =
                System.Windows.Forms.DockStyle.Top;
            this.pnlCommitFilter.Name = "pnlCommitFilter";
            this.pnlCommitFilter.Size =
                new System.Drawing.Size(962, 34);
            this.pnlCommitFilter.TabIndex = 0;

            //
            // lblCommitBranch
            //
            this.lblCommitBranch.AutoSize = true;
            this.lblCommitBranch.Location =
                new System.Drawing.Point(4, 10);
            this.lblCommitBranch.Name = "lblCommitBranch";
            this.lblCommitBranch.TabIndex = 0;
            this.lblCommitBranch.Text = "Branch:";

            //
            // cboCommitBranch
            //
            this.cboCommitBranch.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCommitBranch.FormattingEnabled = true;
            this.cboCommitBranch.Items.AddRange(
                new object[]
                {
                    "Default Branch"
                });
            this.cboCommitBranch.Location =
                new System.Drawing.Point(60, 6);
            this.cboCommitBranch.Name = "cboCommitBranch";
            this.cboCommitBranch.Size =
                new System.Drawing.Size(300, 21);
            this.cboCommitBranch.TabIndex = 1;

            //
            // lblCommitCount
            //
            this.lblCommitCount.AutoSize = true;
            this.lblCommitCount.Location =
                new System.Drawing.Point(376, 10);
            this.lblCommitCount.Name = "lblCommitCount";
            this.lblCommitCount.TabIndex = 2;
            this.lblCommitCount.Text = "Commit limit:";

            //
            // cboCommitCount
            //
            this.cboCommitCount.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCommitCount.FormattingEnabled = true;
            this.cboCommitCount.Items.AddRange(
                new object[]
                {
                    "25",
                    "50",
                    "100"
                });
            this.cboCommitCount.Location =
                new System.Drawing.Point(460, 6);
            this.cboCommitCount.Name = "cboCommitCount";
            this.cboCommitCount.Size =
                new System.Drawing.Size(100, 21);
            this.cboCommitCount.TabIndex = 3;

            //
            // btnRefreshCommits
            //
            this.btnRefreshCommits.Anchor =
                ((System.Windows.Forms.AnchorStyles)
                ((System.Windows.Forms.AnchorStyles.Top |
                  System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefreshCommits.Location =
                new System.Drawing.Point(826, 5);
            this.btnRefreshCommits.Name = "btnRefreshCommits";
            this.btnRefreshCommits.Size =
                new System.Drawing.Size(132, 25);
            this.btnRefreshCommits.TabIndex = 4;
            this.btnRefreshCommits.Text = "Refresh Commits";
            this.btnRefreshCommits.UseVisualStyleBackColor = true;

            //
            // lvwCommits
            //
            this.lvwCommits.Columns.AddRange(
                new System.Windows.Forms.ColumnHeader[]
                {
                    this.colCommitSHA,
                    this.colCommitMessage,
                    this.colCommitAuthor,
                    this.colCommitDate
                });
            this.lvwCommits.ContextMenuStrip = this.cmsCommits;
            this.lvwCommits.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwCommits.FullRowSelect = true;
            this.lvwCommits.GridLines = true;
            this.lvwCommits.HideSelection = false;
            this.lvwCommits.MultiSelect = false;
            this.lvwCommits.Name = "lvwCommits";
            this.lvwCommits.ShowItemToolTips = true;
            this.lvwCommits.TabIndex = 1;
            this.lvwCommits.UseCompatibleStateImageBehavior = false;
            this.lvwCommits.View = System.Windows.Forms.View.Details;

            //
            // colCommitSHA
            //
            this.colCommitSHA.Text = "Commit SHA";
            this.colCommitSHA.Width = 110;

            //
            // colCommitMessage
            //
            this.colCommitMessage.Text = "Commit Message";
            this.colCommitMessage.Width = 490;

            //
            // colCommitAuthor
            //
            this.colCommitAuthor.Text = "Author";
            this.colCommitAuthor.Width = 170;

            //
            // colCommitDate
            //
            this.colCommitDate.Text = "Date";
            this.colCommitDate.Width = 160;

            //
            // tpgBranches
            //
            this.tpgBranches.Controls.Add(this.lvwBranches);
            this.tpgBranches.Location =
                new System.Drawing.Point(4, 22);
            this.tpgBranches.Name = "tpgBranches";
            this.tpgBranches.Padding = new System.Windows.Forms.Padding(3);
            this.tpgBranches.Size =
                new System.Drawing.Size(968, 282);
            this.tpgBranches.TabIndex = 4;
            this.tpgBranches.Text = "Branches";
            this.tpgBranches.UseVisualStyleBackColor = true;

            //
            // lvwBranches
            //
            this.lvwBranches.Columns.AddRange(
                new System.Windows.Forms.ColumnHeader[]
                {
                    this.colBranchName,
                    this.colBranchSHA,
                    this.colBranchProtected,
                    this.colBranchDefault
                });
            this.lvwBranches.ContextMenuStrip = this.cmsBranches;
            this.lvwBranches.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwBranches.FullRowSelect = true;
            this.lvwBranches.GridLines = true;
            this.lvwBranches.HideSelection = false;
            this.lvwBranches.MultiSelect = false;
            this.lvwBranches.Name = "lvwBranches";
            this.lvwBranches.TabIndex = 0;
            this.lvwBranches.UseCompatibleStateImageBehavior = false;
            this.lvwBranches.View = System.Windows.Forms.View.Details;

            //
            // colBranchName
            //
            this.colBranchName.Text = "Branch";
            this.colBranchName.Width = 280;

            //
            // colBranchSHA
            //
            this.colBranchSHA.Text = "Latest Commit";
            this.colBranchSHA.Width = 350;

            //
            // colBranchProtected
            //
            this.colBranchProtected.Text = "Protected";
            this.colBranchProtected.Width = 140;

            //
            // colBranchDefault
            //
            this.colBranchDefault.Text = "Default Branch";
            this.colBranchDefault.Width = 140;

            //
            // tpgContributors
            //
            this.tpgContributors.Controls.Add(this.lvwContributors);
            this.tpgContributors.Location =
                new System.Drawing.Point(4, 22);
            this.tpgContributors.Name = "tpgContributors";
            this.tpgContributors.Padding =
                new System.Windows.Forms.Padding(3);
            this.tpgContributors.Size =
                new System.Drawing.Size(968, 282);
            this.tpgContributors.TabIndex = 5;
            this.tpgContributors.Text = "Contributors";
            this.tpgContributors.UseVisualStyleBackColor = true;

            //
            // lvwContributors
            //
            this.lvwContributors.Columns.AddRange(
                new System.Windows.Forms.ColumnHeader[]
                {
                    this.colContributorName,
                    this.colContributorType,
                    this.colContributorCommits,
                    this.colContributorProfile
                });
            this.lvwContributors.ContextMenuStrip = this.cmsContributors;
            this.lvwContributors.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.lvwContributors.FullRowSelect = true;
            this.lvwContributors.GridLines = true;
            this.lvwContributors.HideSelection = false;
            this.lvwContributors.MultiSelect = false;
            this.lvwContributors.Name = "lvwContributors";
            this.lvwContributors.TabIndex = 0;
            this.lvwContributors.UseCompatibleStateImageBehavior = false;
            this.lvwContributors.View =
                System.Windows.Forms.View.Details;

            //
            // colContributorName
            //
            this.colContributorName.Text = "Contributor";
            this.colContributorName.Width = 220;

            //
            // colContributorType
            //
            this.colContributorType.Text = "Account Type";
            this.colContributorType.Width = 130;

            //
            // colContributorCommits
            //
            this.colContributorCommits.Text = "Contributions";
            this.colContributorCommits.Width = 130;
            this.colContributorCommits.TextAlign =
                System.Windows.Forms.HorizontalAlignment.Right;

            //
            // colContributorProfile
            //
            this.colContributorProfile.Text = "GitHub Profile";
            this.colContributorProfile.Width = 440;

            //
            // cmsReleases
            //
            this.cmsReleases.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[]
                {
                    this.mnuReleaseOpen,
                    this.mnuReleaseCopyTag,
                    this.mnuReleaseCopyUrl
                });
            this.cmsReleases.Name = "cmsReleases";

            //
            // mnuReleaseOpen
            //
            this.mnuReleaseOpen.Enabled = false;
            this.mnuReleaseOpen.Name = "mnuReleaseOpen";
            this.mnuReleaseOpen.Text = "Open Release on GitHub";

            //
            // mnuReleaseCopyTag
            //
            this.mnuReleaseCopyTag.Enabled = false;
            this.mnuReleaseCopyTag.Name = "mnuReleaseCopyTag";
            this.mnuReleaseCopyTag.Text = "Copy Release Tag";

            //
            // mnuReleaseCopyUrl
            //
            this.mnuReleaseCopyUrl.Enabled = false;
            this.mnuReleaseCopyUrl.Name = "mnuReleaseCopyUrl";
            this.mnuReleaseCopyUrl.Text = "Copy Release URL";

            //
            // cmsIssues
            //
            this.cmsIssues.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[]
                {
                    this.mnuIssueOpen,
                    this.mnuIssueCopyNumber,
                    this.mnuIssueCopyUrl
                });
            this.cmsIssues.Name = "cmsIssues";

            //
            // mnuIssueOpen
            //
            this.mnuIssueOpen.Enabled = false;
            this.mnuIssueOpen.Name = "mnuIssueOpen";
            this.mnuIssueOpen.Text = "Open Issue on GitHub";

            //
            // mnuIssueCopyNumber
            //
            this.mnuIssueCopyNumber.Enabled = false;
            this.mnuIssueCopyNumber.Name = "mnuIssueCopyNumber";
            this.mnuIssueCopyNumber.Text = "Copy Issue Number";

            //
            // mnuIssueCopyUrl
            //
            this.mnuIssueCopyUrl.Enabled = false;
            this.mnuIssueCopyUrl.Name = "mnuIssueCopyUrl";
            this.mnuIssueCopyUrl.Text = "Copy Issue URL";

            //
            // cmsCommits
            //
            this.cmsCommits.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[]
                {
                    this.mnuCommitOpen,
                    this.mnuCommitCopySHA,
                    this.mnuCommitCopyUrl
                });
            this.cmsCommits.Name = "cmsCommits";

            //
            // mnuCommitOpen
            //
            this.mnuCommitOpen.Enabled = false;
            this.mnuCommitOpen.Name = "mnuCommitOpen";
            this.mnuCommitOpen.Text = "View Commit on GitHub";

            //
            // mnuCommitCopySHA
            //
            this.mnuCommitCopySHA.Enabled = false;
            this.mnuCommitCopySHA.Name = "mnuCommitCopySHA";
            this.mnuCommitCopySHA.Text = "Copy Commit SHA";

            //
            // mnuCommitCopyUrl
            //
            this.mnuCommitCopyUrl.Enabled = false;
            this.mnuCommitCopyUrl.Name = "mnuCommitCopyUrl";
            this.mnuCommitCopyUrl.Text = "Copy Commit URL";

            //
            // cmsBranches
            //
            this.cmsBranches.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[]
                {
                    this.mnuBranchOpen,
                    this.mnuBranchCopyName,
                    this.mnuBranchCopySHA
                });
            this.cmsBranches.Name = "cmsBranches";

            //
            // mnuBranchOpen
            //
            this.mnuBranchOpen.Enabled = false;
            this.mnuBranchOpen.Name = "mnuBranchOpen";
            this.mnuBranchOpen.Text = "Open Branch on GitHub";

            //
            // mnuBranchCopyName
            //
            this.mnuBranchCopyName.Enabled = false;
            this.mnuBranchCopyName.Name = "mnuBranchCopyName";
            this.mnuBranchCopyName.Text = "Copy Branch Name";

            //
            // mnuBranchCopySHA
            //
            this.mnuBranchCopySHA.Enabled = false;
            this.mnuBranchCopySHA.Name = "mnuBranchCopySHA";
            this.mnuBranchCopySHA.Text = "Copy Latest Commit SHA";

            //
            // cmsContributors
            //
            this.cmsContributors.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[]
                {
                    this.mnuContributorOpen,
                    this.mnuContributorCopyName,
                    this.mnuContributorCopyUrl
                });
            this.cmsContributors.Name = "cmsContributors";

            //
            // mnuContributorOpen
            //
            this.mnuContributorOpen.Enabled = false;
            this.mnuContributorOpen.Name = "mnuContributorOpen";
            this.mnuContributorOpen.Text = "Open GitHub Profile";

            //
            // mnuContributorCopyName
            //
            this.mnuContributorCopyName.Enabled = false;
            this.mnuContributorCopyName.Name =
                "mnuContributorCopyName";
            this.mnuContributorCopyName.Text = "Copy Username";

            //
            // mnuContributorCopyUrl
            //
            this.mnuContributorCopyUrl.Enabled = false;
            this.mnuContributorCopyUrl.Name =
                "mnuContributorCopyUrl";
            this.mnuContributorCopyUrl.Text = "Copy Profile URL";

            //
            // lblSeparator
            //
            this.lblSeparator.Anchor =
                ((System.Windows.Forms.AnchorStyles)
                (((System.Windows.Forms.AnchorStyles.Bottom |
                   System.Windows.Forms.AnchorStyles.Left) |
                   System.Windows.Forms.AnchorStyles.Right)));
            this.lblSeparator.BorderStyle =
                System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblSeparator.Location =
                new System.Drawing.Point(12, 564);
            this.lblSeparator.Name = "lblSeparator";
            this.lblSeparator.Size =
                new System.Drawing.Size(976, 2);
            this.lblSeparator.TabIndex = 4;

            //
            // btnCopyRepositoryUrl
            //
            this.btnCopyRepositoryUrl.Anchor =
                ((System.Windows.Forms.AnchorStyles)
                ((System.Windows.Forms.AnchorStyles.Bottom |
                  System.Windows.Forms.AnchorStyles.Left)));
            this.btnCopyRepositoryUrl.Location =
                new System.Drawing.Point(12, 576);
            this.btnCopyRepositoryUrl.Name = "btnCopyRepositoryUrl";
            this.btnCopyRepositoryUrl.Size =
                new System.Drawing.Size(150, 28);
            this.btnCopyRepositoryUrl.TabIndex = 5;
            this.btnCopyRepositoryUrl.Text = "Copy Repository URL";
            this.btnCopyRepositoryUrl.UseVisualStyleBackColor = true;

            //
            // btnCheckForUpdates
            //
            this.btnCheckForUpdates.Anchor =
                ((System.Windows.Forms.AnchorStyles)
                ((System.Windows.Forms.AnchorStyles.Bottom |
                  System.Windows.Forms.AnchorStyles.Left)));
            this.btnCheckForUpdates.Location =
                new System.Drawing.Point(170, 576);
            this.btnCheckForUpdates.Name = "btnCheckForUpdates";
            this.btnCheckForUpdates.Size =
                new System.Drawing.Size(140, 28);
            this.btnCheckForUpdates.TabIndex = 6;
            this.btnCheckForUpdates.Text = "Check for Updates";
            this.btnCheckForUpdates.UseVisualStyleBackColor = true;

            //
            // btnCancelOperation
            //
            this.btnCancelOperation.Anchor =
                ((System.Windows.Forms.AnchorStyles)
                ((System.Windows.Forms.AnchorStyles.Bottom |
                  System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancelOperation.Enabled = false;
            this.btnCancelOperation.Location =
                new System.Drawing.Point(740, 576);
            this.btnCancelOperation.Name = "btnCancelOperation";
            this.btnCancelOperation.Size =
                new System.Drawing.Size(132, 28);
            this.btnCancelOperation.TabIndex = 7;
            this.btnCancelOperation.Text = "Cancel Operation";
            this.btnCancelOperation.UseVisualStyleBackColor = true;

            //
            // btnClose
            //
            this.btnClose.Anchor =
                ((System.Windows.Forms.AnchorStyles)
                ((System.Windows.Forms.AnchorStyles.Bottom |
                  System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.DialogResult =
                System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.Location =
                new System.Drawing.Point(880, 576);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size =
                new System.Drawing.Size(108, 28);
            this.btnClose.TabIndex = 8;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;

            //
            // stsRepository
            //
            this.stsRepository.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[]
                {
                    this.stlStatus,
                    this.stlConnectionStatus,
                    this.stlRateLimit,
                    this.stpRepositoryProgress
                });
            this.stsRepository.Location =
                new System.Drawing.Point(0, 618);
            this.stsRepository.Name = "stsRepository";
            this.stsRepository.Size =
                new System.Drawing.Size(1000, 22);
            this.stsRepository.TabIndex = 9;

            //
            // stlStatus
            //
            this.stlStatus.Name = "stlStatus";
            this.stlStatus.Spring = true;
            this.stlStatus.Text = "Ready";
            this.stlStatus.TextAlign =
                System.Drawing.ContentAlignment.MiddleLeft;

            //
            // stlConnectionStatus
            //
            this.stlConnectionStatus.Name = "stlConnectionStatus";
            this.stlConnectionStatus.Text =
                "GitHub API: Not connected";

            //
            // stlRateLimit
            //
            this.stlRateLimit.Name = "stlRateLimit";
            this.stlRateLimit.Text = "Rate Limit: --";

            //
            // stpRepositoryProgress
            //
            this.stpRepositoryProgress.Name = "stpRepositoryProgress";
            this.stpRepositoryProgress.Size =
                new System.Drawing.Size(150, 16);

            //
            // sfdDownloadAsset
            //
            this.sfdDownloadAsset.AddExtension = false;
            this.sfdDownloadAsset.Filter = "All Files (*.*)|*.*";
            this.sfdDownloadAsset.OverwritePrompt = true;
            this.sfdDownloadAsset.RestoreDirectory = true;
            this.sfdDownloadAsset.Title = "Download GitHub Release Asset";

            //
            // ttpRepository
            //
            this.ttpRepository.AutoPopDelay = 5000;
            this.ttpRepository.InitialDelay = 500;
            this.ttpRepository.ReshowDelay = 100;
            this.ttpRepository.ShowAlways = true;

            this.ttpRepository.SetToolTip(
                this.btnOpenRepository,
                "Open the Odyssey repository in the default web browser.");

            this.ttpRepository.SetToolTip(
                this.btnCopyRepositoryUrl,
                "Copy the repository URL to the clipboard.");

            this.ttpRepository.SetToolTip(
                this.btnCheckForUpdates,
                "Check for a newer compatible Odyssey Desktop release.");

            this.ttpRepository.SetToolTip(
                this.btnDownloadAsset,
                "Download the selected published release asset.");

            this.ttpRepository.SetToolTip(
                this.cboCommitCount,
                "Maximum number of recent commits to retrieve.");

            this.ttpRepository.SetToolTip(
                this.btnCancelOperation,
                "Request cancellation of the current repository operation.");

            //
            // bgwRepository
            //
            this.bgwRepository.WorkerReportsProgress = true;
            this.bgwRepository.WorkerSupportsCancellation = true;

            //
            // OdysseyGithubRepositoryForm
            //
            this.AutoScaleDimensions =
                new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode =
                System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnClose;
            this.ClientSize =
                new System.Drawing.Size(1000, 640);

            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.grpRepositoryInformation);
            this.Controls.Add(this.tlsRepository);
            this.Controls.Add(this.tabRepository);
            this.Controls.Add(this.lblSeparator);
            this.Controls.Add(this.btnCopyRepositoryUrl);
            this.Controls.Add(this.btnCheckForUpdates);
            this.Controls.Add(this.btnCancelOperation);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.stsRepository);

            this.FormBorderStyle =
                System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = false;
            this.MinimumSize =
                new System.Drawing.Size(920, 620);
            this.Name = "OdysseyGithubRepositoryForm";
            this.ShowInTaskbar = false;
            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Odyssey Desktop - GitHub Repository";

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();

            this.grpRepositoryInformation.ResumeLayout(false);
            this.grpRepositoryInformation.PerformLayout();

            this.tlsRepository.ResumeLayout(false);
            this.tlsRepository.PerformLayout();

            this.tabRepository.ResumeLayout(false);

            this.tpgOverview.ResumeLayout(false);
            this.tpgOverview.PerformLayout();

            this.tpgReleases.ResumeLayout(false);
            this.tpgIssues.ResumeLayout(false);
            this.tpgCommits.ResumeLayout(false);
            this.tpgBranches.ResumeLayout(false);
            this.tpgContributors.ResumeLayout(false);

            this.spcReleases.Panel1.ResumeLayout(false);
            this.spcReleases.Panel2.ResumeLayout(false);

            ((System.ComponentModel.ISupportInitialize)
                (this.spcReleases)).EndInit();

            this.spcReleases.ResumeLayout(false);

            this.pnlReleaseDetails.ResumeLayout(false);
            this.pnlReleaseActions.ResumeLayout(false);

            this.pnlIssueFilter.ResumeLayout(false);
            this.pnlIssueFilter.PerformLayout();

            this.pnlCommitFilter.ResumeLayout(false);
            this.pnlCommitFilter.PerformLayout();

            this.cmsReleases.ResumeLayout(false);
            this.cmsIssues.ResumeLayout(false);
            this.cmsCommits.ResumeLayout(false);
            this.cmsBranches.ResumeLayout(false);
            this.cmsContributors.ResumeLayout(false);

            this.stsRepository.ResumeLayout(false);
            this.stsRepository.PerformLayout();

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;

        private System.Windows.Forms.GroupBox grpRepositoryInformation;
        private System.Windows.Forms.Label lblRepositoryUrl;
        private System.Windows.Forms.TextBox txtRepositoryUrl;
        private System.Windows.Forms.Button btnOpenRepository;
        private System.Windows.Forms.Label lblRepositoryOwner;
        private System.Windows.Forms.Label lblDefaultBranch;
        private System.Windows.Forms.Label lblRepositoryLicense;
        private System.Windows.Forms.Label lblRepositoryStars;
        private System.Windows.Forms.Label lblRepositoryForks;
        private System.Windows.Forms.Label lblOpenIssues;
        private System.Windows.Forms.Label lblLatestRelease;
        private System.Windows.Forms.Label lblLastUpdated;

        private System.Windows.Forms.ToolStrip tlsRepository;
        private System.Windows.Forms.ToolStripButton tsbRefresh;
        private System.Windows.Forms.ToolStripSeparator tlsSeparator1;
        private System.Windows.Forms.ToolStripButton tsbOpenSourceCode;
        private System.Windows.Forms.ToolStripDropDownButton tsbDownload;
        private System.Windows.Forms.ToolStripMenuItem mnuDownloadSource;
        private System.Windows.Forms.ToolStripMenuItem mnuDownloadLatestRelease;
        private System.Windows.Forms.ToolStripSeparator tlsSeparator2;
        private System.Windows.Forms.ToolStripButton tsbReportIssue;
        private System.Windows.Forms.ToolStripButton tsbDiscussions;
        private System.Windows.Forms.ToolStripButton tsbContribute;

        private System.Windows.Forms.TabControl tabRepository;

        private System.Windows.Forms.TabPage tpgOverview;
        private System.Windows.Forms.TabPage tpgReleases;
        private System.Windows.Forms.TabPage tpgIssues;
        private System.Windows.Forms.TabPage tpgCommits;
        private System.Windows.Forms.TabPage tpgBranches;
        private System.Windows.Forms.TabPage tpgContributors;

        private System.Windows.Forms.Label lblOverview;
        private System.Windows.Forms.RichTextBox rtbRepositoryDescription;
        private System.Windows.Forms.LinkLabel lnkReadme;
        private System.Windows.Forms.LinkLabel lnkDocumentation;
        private System.Windows.Forms.LinkLabel lnkLicense;
        private System.Windows.Forms.LinkLabel lnkWiki;

        private System.Windows.Forms.SplitContainer spcReleases;
        private System.Windows.Forms.ListView lvwReleases;
        private System.Windows.Forms.ColumnHeader colReleaseName;
        private System.Windows.Forms.ColumnHeader colReleaseTag;
        private System.Windows.Forms.ColumnHeader colReleaseDate;
        private System.Windows.Forms.ColumnHeader colReleaseAuthor;
        private System.Windows.Forms.ColumnHeader colReleaseType;
        private System.Windows.Forms.ColumnHeader colReleaseAssets;

        private System.Windows.Forms.Panel pnlReleaseDetails;
        private System.Windows.Forms.Label lblReleaseNotes;
        private System.Windows.Forms.RichTextBox rtbReleaseNotes;
        private System.Windows.Forms.Panel pnlReleaseActions;
        private System.Windows.Forms.ComboBox cboReleaseAssets;
        private System.Windows.Forms.Button btnDownloadAsset;
        private System.Windows.Forms.Button btnOpenRelease;

        private System.Windows.Forms.Panel pnlIssueFilter;
        private System.Windows.Forms.Label lblIssueState;
        private System.Windows.Forms.ComboBox cboIssueState;
        private System.Windows.Forms.Label lblIssueSearch;
        private System.Windows.Forms.TextBox txtIssueSearch;
        private System.Windows.Forms.Button btnSearchIssues;
        private System.Windows.Forms.Button btnNewIssue;

        private System.Windows.Forms.ListView lvwIssues;
        private System.Windows.Forms.ColumnHeader colIssueNumber;
        private System.Windows.Forms.ColumnHeader colIssueTitle;
        private System.Windows.Forms.ColumnHeader colIssueState;
        private System.Windows.Forms.ColumnHeader colIssueAuthor;
        private System.Windows.Forms.ColumnHeader colIssueLabels;
        private System.Windows.Forms.ColumnHeader colIssueUpdated;

        private System.Windows.Forms.Panel pnlCommitFilter;
        private System.Windows.Forms.Label lblCommitBranch;
        private System.Windows.Forms.ComboBox cboCommitBranch;
        private System.Windows.Forms.Label lblCommitCount;
        private System.Windows.Forms.ComboBox cboCommitCount;
        private System.Windows.Forms.Button btnRefreshCommits;

        private System.Windows.Forms.ListView lvwCommits;
        private System.Windows.Forms.ColumnHeader colCommitSHA;
        private System.Windows.Forms.ColumnHeader colCommitMessage;
        private System.Windows.Forms.ColumnHeader colCommitAuthor;
        private System.Windows.Forms.ColumnHeader colCommitDate;

        private System.Windows.Forms.ListView lvwBranches;
        private System.Windows.Forms.ColumnHeader colBranchName;
        private System.Windows.Forms.ColumnHeader colBranchSHA;
        private System.Windows.Forms.ColumnHeader colBranchProtected;
        private System.Windows.Forms.ColumnHeader colBranchDefault;

        private System.Windows.Forms.ListView lvwContributors;
        private System.Windows.Forms.ColumnHeader colContributorName;
        private System.Windows.Forms.ColumnHeader colContributorType;
        private System.Windows.Forms.ColumnHeader colContributorCommits;
        private System.Windows.Forms.ColumnHeader colContributorProfile;

        private System.Windows.Forms.ContextMenuStrip cmsReleases;
        private System.Windows.Forms.ToolStripMenuItem mnuReleaseOpen;
        private System.Windows.Forms.ToolStripMenuItem mnuReleaseCopyTag;
        private System.Windows.Forms.ToolStripMenuItem mnuReleaseCopyUrl;

        private System.Windows.Forms.ContextMenuStrip cmsIssues;
        private System.Windows.Forms.ToolStripMenuItem mnuIssueOpen;
        private System.Windows.Forms.ToolStripMenuItem mnuIssueCopyNumber;
        private System.Windows.Forms.ToolStripMenuItem mnuIssueCopyUrl;

        private System.Windows.Forms.ContextMenuStrip cmsCommits;
        private System.Windows.Forms.ToolStripMenuItem mnuCommitOpen;
        private System.Windows.Forms.ToolStripMenuItem mnuCommitCopySHA;
        private System.Windows.Forms.ToolStripMenuItem mnuCommitCopyUrl;

        private System.Windows.Forms.ContextMenuStrip cmsBranches;
        private System.Windows.Forms.ToolStripMenuItem mnuBranchOpen;
        private System.Windows.Forms.ToolStripMenuItem mnuBranchCopyName;
        private System.Windows.Forms.ToolStripMenuItem mnuBranchCopySHA;

        private System.Windows.Forms.ContextMenuStrip cmsContributors;
        private System.Windows.Forms.ToolStripMenuItem mnuContributorOpen;
        private System.Windows.Forms.ToolStripMenuItem mnuContributorCopyName;
        private System.Windows.Forms.ToolStripMenuItem mnuContributorCopyUrl;

        private System.Windows.Forms.Label lblSeparator;
        private System.Windows.Forms.Button btnCopyRepositoryUrl;
        private System.Windows.Forms.Button btnCheckForUpdates;
        private System.Windows.Forms.Button btnCancelOperation;
        private System.Windows.Forms.Button btnClose;

        private System.Windows.Forms.StatusStrip stsRepository;
        private System.Windows.Forms.ToolStripStatusLabel stlStatus;
        private System.Windows.Forms.ToolStripStatusLabel stlConnectionStatus;
        private System.Windows.Forms.ToolStripStatusLabel stlRateLimit;
        private System.Windows.Forms.ToolStripProgressBar stpRepositoryProgress;

        private System.Windows.Forms.SaveFileDialog sfdDownloadAsset;
        private System.Windows.Forms.ToolTip ttpRepository;
        private System.ComponentModel.BackgroundWorker bgwRepository;
    }
}