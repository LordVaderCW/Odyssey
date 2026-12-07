namespace OdysseyDesktop.Forms.HelpMenu
{
    partial class OdysseyAboutOdysseyDesktopForm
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
            this.picApplicationLogo = new System.Windows.Forms.PictureBox();
            this.lblApplicationName = new System.Windows.Forms.Label();
            this.lblApplicationDescription = new System.Windows.Forms.Label();
            this.lblApplicationVersion = new System.Windows.Forms.Label();
            this.lblPoweredBy = new System.Windows.Forms.Label();

            this.tabAbout = new System.Windows.Forms.TabControl();

            this.tpgOverview = new System.Windows.Forms.TabPage();
            this.tpgSDKInformation = new System.Windows.Forms.TabPage();
            this.tpgSystemInformation = new System.Windows.Forms.TabPage();
            this.tpgContributors = new System.Windows.Forms.TabPage();
            this.tpgLicensing = new System.Windows.Forms.TabPage();

            this.lblOverview = new System.Windows.Forms.Label();
            this.lvwApplicationInformation = new System.Windows.Forms.ListView();
            this.colApplicationProperty = new System.Windows.Forms.ColumnHeader();
            this.colApplicationValue = new System.Windows.Forms.ColumnHeader();

            this.lnkRepository = new System.Windows.Forms.LinkLabel();
            this.lnkDocumentation = new System.Windows.Forms.LinkLabel();

            this.lblSDKInformation = new System.Windows.Forms.Label();
            this.lvwSDKInformation = new System.Windows.Forms.ListView();
            this.colSDKProperty = new System.Windows.Forms.ColumnHeader();
            this.colSDKValue = new System.Windows.Forms.ColumnHeader();

            this.lblSDKComponents = new System.Windows.Forms.Label();
            this.lvwSDKComponents = new System.Windows.Forms.ListView();
            this.colComponentName = new System.Windows.Forms.ColumnHeader();
            this.colComponentVersion = new System.Windows.Forms.ColumnHeader();
            this.colComponentStatus = new System.Windows.Forms.ColumnHeader();
            this.colComponentDescription = new System.Windows.Forms.ColumnHeader();

            this.lblSystemInformation = new System.Windows.Forms.Label();
            this.lvwSystemInformation = new System.Windows.Forms.ListView();
            this.colSystemProperty = new System.Windows.Forms.ColumnHeader();
            this.colSystemValue = new System.Windows.Forms.ColumnHeader();
            this.btnRefreshSystemInformation = new System.Windows.Forms.Button();

            this.lblContributors = new System.Windows.Forms.Label();
            this.lvwContributors = new System.Windows.Forms.ListView();
            this.colContributorName = new System.Windows.Forms.ColumnHeader();
            this.colContributorRole = new System.Windows.Forms.ColumnHeader();
            this.colContributorDescription = new System.Windows.Forms.ColumnHeader();
            this.lnkViewContributors = new System.Windows.Forms.LinkLabel();

            this.lblLicensing = new System.Windows.Forms.Label();
            this.cboLicense = new System.Windows.Forms.ComboBox();
            this.rtbLicense = new System.Windows.Forms.RichTextBox();
            this.lnkThirdPartyNotices = new System.Windows.Forms.LinkLabel();

            this.lblSeparator = new System.Windows.Forms.Label();
            this.lblCopyright = new System.Windows.Forms.Label();

            this.btnCopyInformation = new System.Windows.Forms.Button();
            this.btnSaveInformation = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();

            this.sfdSystemInformation = new System.Windows.Forms.SaveFileDialog();
            this.ttpAbout = new System.Windows.Forms.ToolTip(this.components);

            this.components.Add(this.sfdSystemInformation);

            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)
                (this.picApplicationLogo)).BeginInit();

            this.tabAbout.SuspendLayout();
            this.tpgOverview.SuspendLayout();
            this.tpgSDKInformation.SuspendLayout();
            this.tpgSystemInformation.SuspendLayout();
            this.tpgContributors.SuspendLayout();
            this.tpgLicensing.SuspendLayout();

            this.SuspendLayout();

            //
            // pnlHeader
            //
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.picApplicationLogo);
            this.pnlHeader.Controls.Add(this.lblApplicationName);
            this.pnlHeader.Controls.Add(this.lblApplicationDescription);
            this.pnlHeader.Controls.Add(this.lblApplicationVersion);
            this.pnlHeader.Controls.Add(this.lblPoweredBy);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(800, 112);
            this.pnlHeader.TabIndex = 0;

            //
            // picApplicationLogo
            //
            this.picApplicationLogo.BackColor =
                System.Drawing.SystemColors.ControlLight;
            this.picApplicationLogo.BorderStyle =
                System.Windows.Forms.BorderStyle.FixedSingle;
            this.picApplicationLogo.Location =
                new System.Drawing.Point(16, 16);
            this.picApplicationLogo.Name = "picApplicationLogo";
            this.picApplicationLogo.Size =
                new System.Drawing.Size(80, 80);
            this.picApplicationLogo.SizeMode =
                System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picApplicationLogo.TabIndex = 0;
            this.picApplicationLogo.TabStop = false;

            //
            // lblApplicationName
            //
            this.lblApplicationName.AutoSize = true;
            this.lblApplicationName.Font = new System.Drawing.Font(
                "Segoe UI",
                22F,
                System.Drawing.FontStyle.Bold,
                System.Drawing.GraphicsUnit.Point,
                ((byte)(0)));
            this.lblApplicationName.ForeColor =
                System.Drawing.Color.FromArgb(35, 52, 75);
            this.lblApplicationName.Location =
                new System.Drawing.Point(108, 8);
            this.lblApplicationName.Name = "lblApplicationName";
            this.lblApplicationName.Size =
                new System.Drawing.Size(250, 41);
            this.lblApplicationName.TabIndex = 1;
            this.lblApplicationName.Text = "Odyssey Desktop";

            //
            // lblApplicationDescription
            //
            this.lblApplicationDescription.AutoSize = true;
            this.lblApplicationDescription.ForeColor =
                System.Drawing.SystemColors.ControlText;
            this.lblApplicationDescription.Location =
                new System.Drawing.Point(114, 52);
            this.lblApplicationDescription.Name =
                "lblApplicationDescription";
            this.lblApplicationDescription.Size =
                new System.Drawing.Size(350, 13);
            this.lblApplicationDescription.TabIndex = 2;
            this.lblApplicationDescription.Text =
                "Odyssey Engine Development and Modding Environment";

            //
            // lblApplicationVersion
            //
            this.lblApplicationVersion.AutoSize = true;
            this.lblApplicationVersion.ForeColor =
                System.Drawing.SystemColors.GrayText;
            this.lblApplicationVersion.Location =
                new System.Drawing.Point(114, 74);
            this.lblApplicationVersion.Name = "lblApplicationVersion";
            this.lblApplicationVersion.Size =
                new System.Drawing.Size(170, 13);
            this.lblApplicationVersion.TabIndex = 3;
            this.lblApplicationVersion.Text =
                "Application Version: Not initialised";

            //
            // lblPoweredBy
            //
            this.lblPoweredBy.AutoSize = true;
            this.lblPoweredBy.ForeColor =
                System.Drawing.SystemColors.GrayText;
            this.lblPoweredBy.Location =
                new System.Drawing.Point(114, 91);
            this.lblPoweredBy.Name = "lblPoweredBy";
            this.lblPoweredBy.Size =
                new System.Drawing.Size(150, 13);
            this.lblPoweredBy.TabIndex = 4;
            this.lblPoweredBy.Text = "Powered by the Odyssey SDK";

            //
            // tabAbout
            //
            this.tabAbout.Anchor =
                ((System.Windows.Forms.AnchorStyles)
                ((((System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Bottom) |
                    System.Windows.Forms.AnchorStyles.Left) |
                    System.Windows.Forms.AnchorStyles.Right)));
            this.tabAbout.Controls.Add(this.tpgOverview);
            this.tabAbout.Controls.Add(this.tpgSDKInformation);
            this.tabAbout.Controls.Add(this.tpgSystemInformation);
            this.tabAbout.Controls.Add(this.tpgContributors);
            this.tabAbout.Controls.Add(this.tpgLicensing);
            this.tabAbout.Location = new System.Drawing.Point(12, 124);
            this.tabAbout.Name = "tabAbout";
            this.tabAbout.SelectedIndex = 0;
            this.tabAbout.Size = new System.Drawing.Size(776, 302);
            this.tabAbout.TabIndex = 1;

            //
            // tpgOverview
            //
            this.tpgOverview.Controls.Add(this.lblOverview);
            this.tpgOverview.Controls.Add(this.lvwApplicationInformation);
            this.tpgOverview.Controls.Add(this.lnkRepository);
            this.tpgOverview.Controls.Add(this.lnkDocumentation);
            this.tpgOverview.Location =
                new System.Drawing.Point(4, 22);
            this.tpgOverview.Name = "tpgOverview";
            this.tpgOverview.Padding =
                new System.Windows.Forms.Padding(3);
            this.tpgOverview.Size =
                new System.Drawing.Size(768, 276);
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
            this.lblOverview.Size =
                new System.Drawing.Size(141, 13);
            this.lblOverview.TabIndex = 0;
            this.lblOverview.Text = "Application Information";

            //
            // lvwApplicationInformation
            //
            this.lvwApplicationInformation.Anchor =
                ((System.Windows.Forms.AnchorStyles)
                ((((System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Bottom) |
                    System.Windows.Forms.AnchorStyles.Left) |
                    System.Windows.Forms.AnchorStyles.Right)));
            this.lvwApplicationInformation.Columns.AddRange(
                new System.Windows.Forms.ColumnHeader[]
                {
                    this.colApplicationProperty,
                    this.colApplicationValue
                });
            this.lvwApplicationInformation.FullRowSelect = true;
            this.lvwApplicationInformation.GridLines = true;
            this.lvwApplicationInformation.HideSelection = false;
            this.lvwApplicationInformation.Location =
                new System.Drawing.Point(12, 32);
            this.lvwApplicationInformation.MultiSelect = false;
            this.lvwApplicationInformation.Name =
                "lvwApplicationInformation";
            this.lvwApplicationInformation.Size =
                new System.Drawing.Size(744, 190);
            this.lvwApplicationInformation.TabIndex = 1;
            this.lvwApplicationInformation.UseCompatibleStateImageBehavior =
                false;
            this.lvwApplicationInformation.View =
                System.Windows.Forms.View.Details;

            this.lvwApplicationInformation.Items.AddRange(
                new System.Windows.Forms.ListViewItem[]
                {
                    new System.Windows.Forms.ListViewItem(
                        new string[]
                        {
                            "Product Name",
                            "Odyssey Desktop"
                        }, -1),

                    new System.Windows.Forms.ListViewItem(
                        new string[]
                        {
                            "Application Version",
                            "Not initialised"
                        }, -1),

                    new System.Windows.Forms.ListViewItem(
                        new string[]
                        {
                            "Build Configuration",
                            "Not initialised"
                        }, -1),

                    new System.Windows.Forms.ListViewItem(
                        new string[]
                        {
                            "SDK Version",
                            "Not initialised"
                        }, -1),

                    new System.Windows.Forms.ListViewItem(
                        new string[]
                        {
                            "Target Framework",
                            ".NET Framework 4.0"
                        }, -1),

                    new System.Windows.Forms.ListViewItem(
                        new string[]
                        {
                            "Architecture",
                            "Not initialised"
                        }, -1),

                    new System.Windows.Forms.ListViewItem(
                        new string[]
                        {
                            "Project Repository",
                            "github.com/LordVaderCW/Odyssey"
                        }, -1)
                });

            //
            // colApplicationProperty
            //
            this.colApplicationProperty.Text = "Property";
            this.colApplicationProperty.Width = 220;

            //
            // colApplicationValue
            //
            this.colApplicationValue.Text = "Value";
            this.colApplicationValue.Width = 500;

            //
            // lnkRepository
            //
            this.lnkRepository.Anchor =
                ((System.Windows.Forms.AnchorStyles)
                ((System.Windows.Forms.AnchorStyles.Bottom |
                  System.Windows.Forms.AnchorStyles.Left)));
            this.lnkRepository.AutoSize = true;
            this.lnkRepository.Location =
                new System.Drawing.Point(12, 232);
            this.lnkRepository.Name = "lnkRepository";
            this.lnkRepository.Size =
                new System.Drawing.Size(200, 13);
            this.lnkRepository.TabIndex = 2;
            this.lnkRepository.TabStop = true;
            this.lnkRepository.Text =
                "Visit the Odyssey GitHub Repository";

            //
            // lnkDocumentation
            //
            this.lnkDocumentation.Anchor =
                ((System.Windows.Forms.AnchorStyles)
                ((System.Windows.Forms.AnchorStyles.Bottom |
                  System.Windows.Forms.AnchorStyles.Left)));
            this.lnkDocumentation.AutoSize = true;
            this.lnkDocumentation.Location =
                new System.Drawing.Point(12, 252);
            this.lnkDocumentation.Name = "lnkDocumentation";
            this.lnkDocumentation.Size =
                new System.Drawing.Size(105, 13);
            this.lnkDocumentation.TabIndex = 3;
            this.lnkDocumentation.TabStop = true;
            this.lnkDocumentation.Text = "View Documentation";

            //
            // tpgSDKInformation
            //
            this.tpgSDKInformation.Controls.Add(this.lblSDKInformation);
            this.tpgSDKInformation.Controls.Add(this.lvwSDKInformation);
            this.tpgSDKInformation.Controls.Add(this.lblSDKComponents);
            this.tpgSDKInformation.Controls.Add(this.lvwSDKComponents);
            this.tpgSDKInformation.Location =
                new System.Drawing.Point(4, 22);
            this.tpgSDKInformation.Name = "tpgSDKInformation";
            this.tpgSDKInformation.Padding =
                new System.Windows.Forms.Padding(3);
            this.tpgSDKInformation.Size =
                new System.Drawing.Size(768, 276);
            this.tpgSDKInformation.TabIndex = 1;
            this.tpgSDKInformation.Text = "SDK Information";
            this.tpgSDKInformation.UseVisualStyleBackColor = true;

            //
            // lblSDKInformation
            //
            this.lblSDKInformation.AutoSize = true;
            this.lblSDKInformation.Font = new System.Drawing.Font(
                "Microsoft Sans Serif",
                8.25F,
                System.Drawing.FontStyle.Bold);
            this.lblSDKInformation.Location =
                new System.Drawing.Point(12, 12);
            this.lblSDKInformation.Name = "lblSDKInformation";
            this.lblSDKInformation.Size =
                new System.Drawing.Size(155, 13);
            this.lblSDKInformation.TabIndex = 0;
            this.lblSDKInformation.Text = "Odyssey SDK Information";

            //
            // lvwSDKInformation
            //
            this.lvwSDKInformation.Anchor =
                ((System.Windows.Forms.AnchorStyles)
                (((System.Windows.Forms.AnchorStyles.Top |
                   System.Windows.Forms.AnchorStyles.Left) |
                   System.Windows.Forms.AnchorStyles.Right)));
            this.lvwSDKInformation.Columns.AddRange(
                new System.Windows.Forms.ColumnHeader[]
                {
                    this.colSDKProperty,
                    this.colSDKValue
                });
            this.lvwSDKInformation.FullRowSelect = true;
            this.lvwSDKInformation.GridLines = true;
            this.lvwSDKInformation.HideSelection = false;
            this.lvwSDKInformation.Location =
                new System.Drawing.Point(12, 32);
            this.lvwSDKInformation.MultiSelect = false;
            this.lvwSDKInformation.Name = "lvwSDKInformation";
            this.lvwSDKInformation.Size =
                new System.Drawing.Size(744, 100);
            this.lvwSDKInformation.TabIndex = 1;
            this.lvwSDKInformation.UseCompatibleStateImageBehavior =
                false;
            this.lvwSDKInformation.View =
                System.Windows.Forms.View.Details;

            //
            // colSDKProperty
            //
            this.colSDKProperty.Text = "Property";
            this.colSDKProperty.Width = 220;

            //
            // colSDKValue
            //
            this.colSDKValue.Text = "Value";
            this.colSDKValue.Width = 500;

            //
            // lblSDKComponents
            //
            this.lblSDKComponents.AutoSize = true;
            this.lblSDKComponents.Font = new System.Drawing.Font(
                "Microsoft Sans Serif",
                8.25F,
                System.Drawing.FontStyle.Bold);
            this.lblSDKComponents.Location =
                new System.Drawing.Point(12, 144);
            this.lblSDKComponents.Name = "lblSDKComponents";
            this.lblSDKComponents.Size =
                new System.Drawing.Size(112, 13);
            this.lblSDKComponents.TabIndex = 2;
            this.lblSDKComponents.Text = "SDK Components";

            //
            // lvwSDKComponents
            //
            this.lvwSDKComponents.Anchor =
                ((System.Windows.Forms.AnchorStyles)
                ((((System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Bottom) |
                    System.Windows.Forms.AnchorStyles.Left) |
                    System.Windows.Forms.AnchorStyles.Right)));
            this.lvwSDKComponents.Columns.AddRange(
                new System.Windows.Forms.ColumnHeader[]
                {
                    this.colComponentName,
                    this.colComponentVersion,
                    this.colComponentStatus,
                    this.colComponentDescription
                });
            this.lvwSDKComponents.FullRowSelect = true;
            this.lvwSDKComponents.GridLines = true;
            this.lvwSDKComponents.HideSelection = false;
            this.lvwSDKComponents.Location =
                new System.Drawing.Point(12, 164);
            this.lvwSDKComponents.MultiSelect = false;
            this.lvwSDKComponents.Name = "lvwSDKComponents";
            this.lvwSDKComponents.Size =
                new System.Drawing.Size(744, 100);
            this.lvwSDKComponents.TabIndex = 3;
            this.lvwSDKComponents.UseCompatibleStateImageBehavior =
                false;
            this.lvwSDKComponents.View =
                System.Windows.Forms.View.Details;

            //
            // colComponentName
            //
            this.colComponentName.Text = "Component";
            this.colComponentName.Width = 200;

            //
            // colComponentVersion
            //
            this.colComponentVersion.Text = "Version";
            this.colComponentVersion.Width = 90;

            //
            // colComponentStatus
            //
            this.colComponentStatus.Text = "Status";
            this.colComponentStatus.Width = 100;

            //
            // colComponentDescription
            //
            this.colComponentDescription.Text = "Description";
            this.colComponentDescription.Width = 330;

            //
            // tpgSystemInformation
            //
            this.tpgSystemInformation.Controls.Add(
                this.lblSystemInformation);
            this.tpgSystemInformation.Controls.Add(
                this.lvwSystemInformation);
            this.tpgSystemInformation.Controls.Add(
                this.btnRefreshSystemInformation);
            this.tpgSystemInformation.Location =
                new System.Drawing.Point(4, 22);
            this.tpgSystemInformation.Name = "tpgSystemInformation";
            this.tpgSystemInformation.Padding =
                new System.Windows.Forms.Padding(3);
            this.tpgSystemInformation.Size =
                new System.Drawing.Size(768, 276);
            this.tpgSystemInformation.TabIndex = 2;
            this.tpgSystemInformation.Text = "System Information";
            this.tpgSystemInformation.UseVisualStyleBackColor = true;

            //
            // lblSystemInformation
            //
            this.lblSystemInformation.AutoSize = true;
            this.lblSystemInformation.Font = new System.Drawing.Font(
                "Microsoft Sans Serif",
                8.25F,
                System.Drawing.FontStyle.Bold);
            this.lblSystemInformation.Location =
                new System.Drawing.Point(12, 12);
            this.lblSystemInformation.Name = "lblSystemInformation";
            this.lblSystemInformation.Size =
                new System.Drawing.Size(145, 13);
            this.lblSystemInformation.TabIndex = 0;
            this.lblSystemInformation.Text =
                "Runtime and Environment";

            //
            // lvwSystemInformation
            //
            this.lvwSystemInformation.Anchor =
                ((System.Windows.Forms.AnchorStyles)
                ((((System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Bottom) |
                    System.Windows.Forms.AnchorStyles.Left) |
                    System.Windows.Forms.AnchorStyles.Right)));
            this.lvwSystemInformation.Columns.AddRange(
                new System.Windows.Forms.ColumnHeader[]
                {
                    this.colSystemProperty,
                    this.colSystemValue
                });
            this.lvwSystemInformation.FullRowSelect = true;
            this.lvwSystemInformation.GridLines = true;
            this.lvwSystemInformation.HideSelection = false;
            this.lvwSystemInformation.Location =
                new System.Drawing.Point(12, 32);
            this.lvwSystemInformation.MultiSelect = false;
            this.lvwSystemInformation.Name = "lvwSystemInformation";
            this.lvwSystemInformation.Size =
                new System.Drawing.Size(744, 194);
            this.lvwSystemInformation.TabIndex = 1;
            this.lvwSystemInformation.UseCompatibleStateImageBehavior =
                false;
            this.lvwSystemInformation.View =
                System.Windows.Forms.View.Details;

            //
            // colSystemProperty
            //
            this.colSystemProperty.Text = "Property";
            this.colSystemProperty.Width = 220;

            //
            // colSystemValue
            //
            this.colSystemValue.Text = "Value";
            this.colSystemValue.Width = 500;

            //
            // btnRefreshSystemInformation
            //
            this.btnRefreshSystemInformation.Anchor =
                ((System.Windows.Forms.AnchorStyles)
                ((System.Windows.Forms.AnchorStyles.Bottom |
                  System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefreshSystemInformation.Location =
                new System.Drawing.Point(606, 236);
            this.btnRefreshSystemInformation.Name =
                "btnRefreshSystemInformation";
            this.btnRefreshSystemInformation.Size =
                new System.Drawing.Size(150, 28);
            this.btnRefreshSystemInformation.TabIndex = 2;
            this.btnRefreshSystemInformation.Text =
                "Refresh Information";
            this.btnRefreshSystemInformation.UseVisualStyleBackColor =
                true;

            //
            // tpgContributors
            //
            this.tpgContributors.Controls.Add(this.lblContributors);
            this.tpgContributors.Controls.Add(this.lvwContributors);
            this.tpgContributors.Controls.Add(this.lnkViewContributors);
            this.tpgContributors.Location =
                new System.Drawing.Point(4, 22);
            this.tpgContributors.Name = "tpgContributors";
            this.tpgContributors.Padding =
                new System.Windows.Forms.Padding(3);
            this.tpgContributors.Size =
                new System.Drawing.Size(768, 276);
            this.tpgContributors.TabIndex = 3;
            this.tpgContributors.Text = "Contributors";
            this.tpgContributors.UseVisualStyleBackColor = true;

            //
            // lblContributors
            //
            this.lblContributors.AutoSize = true;
            this.lblContributors.Font = new System.Drawing.Font(
                "Microsoft Sans Serif",
                8.25F,
                System.Drawing.FontStyle.Bold);
            this.lblContributors.Location =
                new System.Drawing.Point(12, 12);
            this.lblContributors.Name = "lblContributors";
            this.lblContributors.Size =
                new System.Drawing.Size(125, 13);
            this.lblContributors.TabIndex = 0;
            this.lblContributors.Text = "Project Contributors";

            //
            // lvwContributors
            //
            this.lvwContributors.Anchor =
                ((System.Windows.Forms.AnchorStyles)
                ((((System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Bottom) |
                    System.Windows.Forms.AnchorStyles.Left) |
                    System.Windows.Forms.AnchorStyles.Right)));
            this.lvwContributors.Columns.AddRange(
                new System.Windows.Forms.ColumnHeader[]
                {
                    this.colContributorName,
                    this.colContributorRole,
                    this.colContributorDescription
                });
            this.lvwContributors.FullRowSelect = true;
            this.lvwContributors.GridLines = true;
            this.lvwContributors.HideSelection = false;
            this.lvwContributors.Location =
                new System.Drawing.Point(12, 32);
            this.lvwContributors.MultiSelect = false;
            this.lvwContributors.Name = "lvwContributors";
            this.lvwContributors.Size =
                new System.Drawing.Size(744, 204);
            this.lvwContributors.TabIndex = 1;
            this.lvwContributors.UseCompatibleStateImageBehavior =
                false;
            this.lvwContributors.View =
                System.Windows.Forms.View.Details;

            //
            // colContributorName
            //
            this.colContributorName.Text = "Contributor";
            this.colContributorName.Width = 190;

            //
            // colContributorRole
            //
            this.colContributorRole.Text = "Role";
            this.colContributorRole.Width = 180;

            //
            // colContributorDescription
            //
            this.colContributorDescription.Text = "Contribution";
            this.colContributorDescription.Width = 350;

            //
            // lnkViewContributors
            //
            this.lnkViewContributors.Anchor =
                ((System.Windows.Forms.AnchorStyles)
                ((System.Windows.Forms.AnchorStyles.Bottom |
                  System.Windows.Forms.AnchorStyles.Left)));
            this.lnkViewContributors.AutoSize = true;
            this.lnkViewContributors.Location =
                new System.Drawing.Point(12, 250);
            this.lnkViewContributors.Name = "lnkViewContributors";
            this.lnkViewContributors.Size =
                new System.Drawing.Size(160, 13);
            this.lnkViewContributors.TabIndex = 2;
            this.lnkViewContributors.TabStop = true;
            this.lnkViewContributors.Text =
                "View Repository Contributors";

            //
            // tpgLicensing
            //
            this.tpgLicensing.Controls.Add(this.lblLicensing);
            this.tpgLicensing.Controls.Add(this.cboLicense);
            this.tpgLicensing.Controls.Add(this.rtbLicense);
            this.tpgLicensing.Controls.Add(this.lnkThirdPartyNotices);
            this.tpgLicensing.Location =
                new System.Drawing.Point(4, 22);
            this.tpgLicensing.Name = "tpgLicensing";
            this.tpgLicensing.Padding =
                new System.Windows.Forms.Padding(3);
            this.tpgLicensing.Size =
                new System.Drawing.Size(768, 276);
            this.tpgLicensing.TabIndex = 4;
            this.tpgLicensing.Text = "Licensing";
            this.tpgLicensing.UseVisualStyleBackColor = true;

            //
            // lblLicensing
            //
            this.lblLicensing.AutoSize = true;
            this.lblLicensing.Font = new System.Drawing.Font(
                "Microsoft Sans Serif",
                8.25F,
                System.Drawing.FontStyle.Bold);
            this.lblLicensing.Location =
                new System.Drawing.Point(12, 15);
            this.lblLicensing.Name = "lblLicensing";
            this.lblLicensing.Size =
                new System.Drawing.Size(96, 13);
            this.lblLicensing.TabIndex = 0;
            this.lblLicensing.Text = "Select Licence:";

            //
            // cboLicense
            //
            this.cboLicense.Anchor =
                ((System.Windows.Forms.AnchorStyles)
                (((System.Windows.Forms.AnchorStyles.Top |
                   System.Windows.Forms.AnchorStyles.Left) |
                   System.Windows.Forms.AnchorStyles.Right)));
            this.cboLicense.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLicense.FormattingEnabled = true;
            this.cboLicense.Items.AddRange(
                new object[]
                {
                    "Odyssey Desktop",
                    "Odyssey SDK",
                    "Third-Party Software",
                    "Game Intellectual Property Notices"
                });
            this.cboLicense.Location =
                new System.Drawing.Point(126, 12);
            this.cboLicense.Name = "cboLicense";
            this.cboLicense.Size =
                new System.Drawing.Size(630, 21);
            this.cboLicense.TabIndex = 1;

            //
            // rtbLicense
            //
            this.rtbLicense.Anchor =
                ((System.Windows.Forms.AnchorStyles)
                ((((System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Bottom) |
                    System.Windows.Forms.AnchorStyles.Left) |
                    System.Windows.Forms.AnchorStyles.Right)));
            this.rtbLicense.BackColor = System.Drawing.Color.White;
            this.rtbLicense.BorderStyle =
                System.Windows.Forms.BorderStyle.FixedSingle;
            this.rtbLicense.DetectUrls = false;
            this.rtbLicense.Font = new System.Drawing.Font(
                "Consolas",
                9F,
                System.Drawing.FontStyle.Regular);
            this.rtbLicense.Location =
                new System.Drawing.Point(12, 44);
            this.rtbLicense.Name = "rtbLicense";
            this.rtbLicense.ReadOnly = true;
            this.rtbLicense.ScrollBars =
                System.Windows.Forms.RichTextBoxScrollBars.Both;
            this.rtbLicense.Size =
                new System.Drawing.Size(744, 192);
            this.rtbLicense.TabIndex = 2;
            this.rtbLicense.Text =
                "Licence information has not been loaded.";
            this.rtbLicense.WordWrap = true;

            //
            // lnkThirdPartyNotices
            //
            this.lnkThirdPartyNotices.Anchor =
                ((System.Windows.Forms.AnchorStyles)
                ((System.Windows.Forms.AnchorStyles.Bottom |
                  System.Windows.Forms.AnchorStyles.Left)));
            this.lnkThirdPartyNotices.AutoSize = true;
            this.lnkThirdPartyNotices.Location =
                new System.Drawing.Point(12, 250);
            this.lnkThirdPartyNotices.Name = "lnkThirdPartyNotices";
            this.lnkThirdPartyNotices.Size =
                new System.Drawing.Size(150, 13);
            this.lnkThirdPartyNotices.TabIndex = 3;
            this.lnkThirdPartyNotices.TabStop = true;
            this.lnkThirdPartyNotices.Text =
                "View Third-Party Notices";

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
                new System.Drawing.Point(12, 438);
            this.lblSeparator.Name = "lblSeparator";
            this.lblSeparator.Size =
                new System.Drawing.Size(776, 2);
            this.lblSeparator.TabIndex = 2;

            //
            // lblCopyright
            //
            this.lblCopyright.Anchor =
                ((System.Windows.Forms.AnchorStyles)
                (((System.Windows.Forms.AnchorStyles.Bottom |
                   System.Windows.Forms.AnchorStyles.Left) |
                   System.Windows.Forms.AnchorStyles.Right)));
            this.lblCopyright.AutoEllipsis = true;
            this.lblCopyright.ForeColor =
                System.Drawing.SystemColors.GrayText;
            this.lblCopyright.Location =
                new System.Drawing.Point(12, 450);
            this.lblCopyright.Name = "lblCopyright";
            this.lblCopyright.Size =
                new System.Drawing.Size(776, 16);
            this.lblCopyright.TabIndex = 3;
            this.lblCopyright.Text =
                "Odyssey Desktop | Odyssey SDK";

            //
            // btnCopyInformation
            //
            this.btnCopyInformation.Anchor =
                ((System.Windows.Forms.AnchorStyles)
                ((System.Windows.Forms.AnchorStyles.Bottom |
                  System.Windows.Forms.AnchorStyles.Left)));
            this.btnCopyInformation.Location =
                new System.Drawing.Point(12, 478);
            this.btnCopyInformation.Name = "btnCopyInformation";
            this.btnCopyInformation.Size =
                new System.Drawing.Size(130, 28);
            this.btnCopyInformation.TabIndex = 4;
            this.btnCopyInformation.Text = "Copy Information";
            this.btnCopyInformation.UseVisualStyleBackColor = true;

            //
            // btnSaveInformation
            //
            this.btnSaveInformation.Anchor =
                ((System.Windows.Forms.AnchorStyles)
                ((System.Windows.Forms.AnchorStyles.Bottom |
                  System.Windows.Forms.AnchorStyles.Left)));
            this.btnSaveInformation.Location =
                new System.Drawing.Point(150, 478);
            this.btnSaveInformation.Name = "btnSaveInformation";
            this.btnSaveInformation.Size =
                new System.Drawing.Size(130, 28);
            this.btnSaveInformation.TabIndex = 5;
            this.btnSaveInformation.Text = "Save Information";
            this.btnSaveInformation.UseVisualStyleBackColor = true;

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
                new System.Drawing.Point(680, 478);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size =
                new System.Drawing.Size(108, 28);
            this.btnClose.TabIndex = 6;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;

            //
            // sfdSystemInformation
            //
            this.sfdSystemInformation.AddExtension = true;
            this.sfdSystemInformation.DefaultExt = "txt";
            this.sfdSystemInformation.FileName =
                "OdysseyDesktopInformation";
            this.sfdSystemInformation.Filter =
                "Text Documents (*.txt)|*.txt|" +
                "XML Documents (*.xml)|*.xml|" +
                "All Files (*.*)|*.*";
            this.sfdSystemInformation.OverwritePrompt = true;
            this.sfdSystemInformation.RestoreDirectory = true;
            this.sfdSystemInformation.Title =
                "Save Odyssey Desktop Information";

            //
            // ttpAbout
            //
            this.ttpAbout.AutoPopDelay = 5000;
            this.ttpAbout.InitialDelay = 500;
            this.ttpAbout.ReshowDelay = 100;
            this.ttpAbout.ShowAlways = true;

            this.ttpAbout.SetToolTip(
                this.btnCopyInformation,
                "Copy application, SDK and system information.");

            this.ttpAbout.SetToolTip(
                this.btnSaveInformation,
                "Save application and environment information to a file.");

            this.ttpAbout.SetToolTip(
                this.btnRefreshSystemInformation,
                "Refresh the current runtime and environment information.");

            this.ttpAbout.SetToolTip(
                this.lnkRepository,
                "Open the official Odyssey project repository.");

            this.ttpAbout.SetToolTip(
                this.cboLicense,
                "Select the software licence or legal notice to display.");

            //
            // OdysseyAboutOdysseyDesktopForm
            //
            this.AcceptButton = this.btnClose;
            this.AutoScaleDimensions =
                new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode =
                System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnClose;
            this.ClientSize =
                new System.Drawing.Size(800, 520);

            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.tabAbout);
            this.Controls.Add(this.lblSeparator);
            this.Controls.Add(this.lblCopyright);
            this.Controls.Add(this.btnCopyInformation);
            this.Controls.Add(this.btnSaveInformation);
            this.Controls.Add(this.btnClose);

            this.FormBorderStyle =
                System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = false;
            this.MinimumSize =
                new System.Drawing.Size(720, 540);
            this.Name = "OdysseyAboutOdysseyDesktopForm";
            this.ShowInTaskbar = false;
            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Odyssey Desktop - About";

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();

            ((System.ComponentModel.ISupportInitialize)
                (this.picApplicationLogo)).EndInit();

            this.tabAbout.ResumeLayout(false);

            this.tpgOverview.ResumeLayout(false);
            this.tpgOverview.PerformLayout();

            this.tpgSDKInformation.ResumeLayout(false);
            this.tpgSDKInformation.PerformLayout();

            this.tpgSystemInformation.ResumeLayout(false);
            this.tpgSystemInformation.PerformLayout();

            this.tpgContributors.ResumeLayout(false);
            this.tpgContributors.PerformLayout();

            this.tpgLicensing.ResumeLayout(false);
            this.tpgLicensing.PerformLayout();

            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.PictureBox picApplicationLogo;
        private System.Windows.Forms.Label lblApplicationName;
        private System.Windows.Forms.Label lblApplicationDescription;
        private System.Windows.Forms.Label lblApplicationVersion;
        private System.Windows.Forms.Label lblPoweredBy;

        private System.Windows.Forms.TabControl tabAbout;

        private System.Windows.Forms.TabPage tpgOverview;
        private System.Windows.Forms.TabPage tpgSDKInformation;
        private System.Windows.Forms.TabPage tpgSystemInformation;
        private System.Windows.Forms.TabPage tpgContributors;
        private System.Windows.Forms.TabPage tpgLicensing;

        private System.Windows.Forms.Label lblOverview;
        private System.Windows.Forms.ListView lvwApplicationInformation;
        private System.Windows.Forms.ColumnHeader colApplicationProperty;
        private System.Windows.Forms.ColumnHeader colApplicationValue;

        private System.Windows.Forms.LinkLabel lnkRepository;
        private System.Windows.Forms.LinkLabel lnkDocumentation;

        private System.Windows.Forms.Label lblSDKInformation;
        private System.Windows.Forms.ListView lvwSDKInformation;
        private System.Windows.Forms.ColumnHeader colSDKProperty;
        private System.Windows.Forms.ColumnHeader colSDKValue;

        private System.Windows.Forms.Label lblSDKComponents;
        private System.Windows.Forms.ListView lvwSDKComponents;
        private System.Windows.Forms.ColumnHeader colComponentName;
        private System.Windows.Forms.ColumnHeader colComponentVersion;
        private System.Windows.Forms.ColumnHeader colComponentStatus;
        private System.Windows.Forms.ColumnHeader colComponentDescription;

        private System.Windows.Forms.Label lblSystemInformation;
        private System.Windows.Forms.ListView lvwSystemInformation;
        private System.Windows.Forms.ColumnHeader colSystemProperty;
        private System.Windows.Forms.ColumnHeader colSystemValue;
        private System.Windows.Forms.Button btnRefreshSystemInformation;

        private System.Windows.Forms.Label lblContributors;
        private System.Windows.Forms.ListView lvwContributors;
        private System.Windows.Forms.ColumnHeader colContributorName;
        private System.Windows.Forms.ColumnHeader colContributorRole;
        private System.Windows.Forms.ColumnHeader colContributorDescription;
        private System.Windows.Forms.LinkLabel lnkViewContributors;

        private System.Windows.Forms.Label lblLicensing;
        private System.Windows.Forms.ComboBox cboLicense;
        private System.Windows.Forms.RichTextBox rtbLicense;
        private System.Windows.Forms.LinkLabel lnkThirdPartyNotices;

        private System.Windows.Forms.Label lblSeparator;
        private System.Windows.Forms.Label lblCopyright;

        private System.Windows.Forms.Button btnCopyInformation;
        private System.Windows.Forms.Button btnSaveInformation;
        private System.Windows.Forms.Button btnClose;

        private System.Windows.Forms.SaveFileDialog sfdSystemInformation;
        private System.Windows.Forms.ToolTip ttpAbout;
    }
}