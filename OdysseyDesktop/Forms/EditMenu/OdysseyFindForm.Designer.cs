
namespace OdysseyDesktop.Forms.EditMenu
{
    partial class OdysseyFindForm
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
            this.lblFindWhat = new System.Windows.Forms.Label();
            this.cboFindWhat = new System.Windows.Forms.ComboBox();
            this.lblLookIn = new System.Windows.Forms.Label();
            this.cboLookIn = new System.Windows.Forms.ComboBox();
            this.lblResourceType = new System.Windows.Forms.Label();
            this.cboResourceType = new System.Windows.Forms.ComboBox();
            this.lblSearchWithin = new System.Windows.Forms.Label();
            this.cboSearchWithin = new System.Windows.Forms.ComboBox();
            this.btnFindNext = new System.Windows.Forms.Button();
            this.btnFindPrevious = new System.Windows.Forms.Button();
            this.btnFindAll = new System.Windows.Forms.Button();
            this.btnStopSearch = new System.Windows.Forms.Button();
            this.grpFindOptions = new System.Windows.Forms.GroupBox();
            this.chkMatchCase = new System.Windows.Forms.CheckBox();
            this.chkMatchWholeWord = new System.Windows.Forms.CheckBox();
            this.chkUseRegularExpressions = new System.Windows.Forms.CheckBox();
            this.chkWrapAround = new System.Windows.Forms.CheckBox();
            this.chkIncludeSubdirectories = new System.Windows.Forms.CheckBox();
            this.chkIncludeGameArchives = new System.Windows.Forms.CheckBox();
            this.chkIncludeOverride = new System.Windows.Forms.CheckBox();
            this.chkSearchBackwards = new System.Windows.Forms.CheckBox();
            this.lblSearchResults = new System.Windows.Forms.Label();
            this.spcSearchResults = new System.Windows.Forms.SplitContainer();
            this.lvwSearchResults = new System.Windows.Forms.ListView();
            this.colResourceName = new System.Windows.Forms.ColumnHeader();
            this.colResourceType = new System.Windows.Forms.ColumnHeader();
            this.colResourceLocation = new System.Windows.Forms.ColumnHeader();
            this.colMatchingContent = new System.Windows.Forms.ColumnHeader();
            this.colResourceSource = new System.Windows.Forms.ColumnHeader();
            this.pnlMatchPreview = new System.Windows.Forms.Panel();
            this.lblMatchPreview = new System.Windows.Forms.Label();
            this.rtbMatchPreview = new System.Windows.Forms.RichTextBox();
            this.btnClearResults = new System.Windows.Forms.Button();
            this.btnExportResults = new System.Windows.Forms.Button();
            this.lblMatchCount = new System.Windows.Forms.Label();
            this.prgSearchProgress = new System.Windows.Forms.ProgressBar();
            this.btnOpenResult = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.cmsSearchResults = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuResultOpen = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuResultOpenReadOnly = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuResultSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuResultCopyMatch = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuResultCopyReference = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuResultCopySource = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuResultSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuResultSelectAll = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuResultRemove = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuResultClear = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuResultExport = new System.Windows.Forms.ToolStripMenuItem();
            this.sfdExportResults = new System.Windows.Forms.SaveFileDialog();
            this.erpFindValidation = new System.Windows.Forms.ErrorProvider(this.components);
            this.ttpFind = new System.Windows.Forms.ToolTip(this.components);
            this.pnlHeader.SuspendLayout();
            this.grpFindOptions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcSearchResults)).BeginInit();
            this.spcSearchResults.Panel1.SuspendLayout();
            this.spcSearchResults.Panel2.SuspendLayout();
            this.spcSearchResults.SuspendLayout();
            this.pnlMatchPreview.SuspendLayout();
            this.cmsSearchResults.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.erpFindValidation)).BeginInit();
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
            this.pnlHeader.Size = new System.Drawing.Size(900, 72);
            this.pnlHeader.TabIndex = 0;
            //
            // lblFormTitle
            //
            this.lblFormTitle.AutoSize = true;
            this.lblFormTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblFormTitle.ForeColor = System.Drawing.Color.FromArgb(35, 52, 75);
            this.lblFormTitle.Location = new System.Drawing.Point(12, 8);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.Size = new System.Drawing.Size(306, 30);
            this.lblFormTitle.TabIndex = 0;
            this.lblFormTitle.Text = "Find Resources and Content";
            //
            // lblFormDescription
            //
            this.lblFormDescription.AutoSize = true;
            this.lblFormDescription.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblFormDescription.Location = new System.Drawing.Point(15, 45);
            this.lblFormDescription.Name = "lblFormDescription";
            this.lblFormDescription.Size = new System.Drawing.Size(419, 13);
            this.lblFormDescription.TabIndex = 1;
            this.lblFormDescription.Text = "Search documents, project resources and game content within Odyssey Desktop.";
            //
            // lblFindWhat
            //
            this.lblFindWhat.AutoSize = true;
            this.lblFindWhat.Location = new System.Drawing.Point(12, 86);
            this.lblFindWhat.Name = "lblFindWhat";
            this.lblFindWhat.Size = new System.Drawing.Size(59, 13);
            this.lblFindWhat.TabIndex = 1;
            this.lblFindWhat.Text = "Find What:";
            //
            // cboFindWhat
            //
            this.cboFindWhat.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.cboFindWhat.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cboFindWhat.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cboFindWhat.FormattingEnabled = true;
            this.cboFindWhat.Location = new System.Drawing.Point(115, 83);
            this.cboFindWhat.Name = "cboFindWhat";
            this.cboFindWhat.Size = new System.Drawing.Size(653, 21);
            this.cboFindWhat.TabIndex = 2;
            this.ttpFind.SetToolTip(this.cboFindWhat, "Enter the text, resource reference or value to search for.");
            //
            // lblLookIn
            //
            this.lblLookIn.AutoSize = true;
            this.lblLookIn.Location = new System.Drawing.Point(12, 115);
            this.lblLookIn.Name = "lblLookIn";
            this.lblLookIn.Size = new System.Drawing.Size(46, 13);
            this.lblLookIn.TabIndex = 3;
            this.lblLookIn.Text = "Look In:";
            //
            // cboLookIn
            //
            this.cboLookIn.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.cboLookIn.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLookIn.FormattingEnabled = true;
            this.cboLookIn.Items.AddRange(new object[] {
            "Current Document",
            "All Open Documents",
            "Current Selection",
            "Active Project",
            "Active Project and Game Resources",
            "Selected Game Installation",
            "Selected Resource Source",
            "All Available Resources"});
            this.cboLookIn.Location = new System.Drawing.Point(115, 112);
            this.cboLookIn.Name = "cboLookIn";
            this.cboLookIn.Size = new System.Drawing.Size(653, 21);
            this.cboLookIn.TabIndex = 4;
            this.ttpFind.SetToolTip(this.cboLookIn, "Select the scope of the search operation.");
            //
            // lblResourceType
            //
            this.lblResourceType.AutoSize = true;
            this.lblResourceType.Location = new System.Drawing.Point(12, 144);
            this.lblResourceType.Name = "lblResourceType";
            this.lblResourceType.Size = new System.Drawing.Size(83, 13);
            this.lblResourceType.TabIndex = 5;
            this.lblResourceType.Text = "Resource Type:";
            //
            // cboResourceType
            //
            this.cboResourceType.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.cboResourceType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboResourceType.FormattingEnabled = true;
            this.cboResourceType.Items.AddRange(new object[] {
            "All Resource Types",
            "2DA Tables (*.2da)",
            "Generic File Format (*.gff)",
            "Dialogues (*.dlg)",
            "Talk Tables (*.tlk)",
            "Journal Resources (*.jrl)",
            "Area Definitions (*.are)",
            "Area Instances (*.git)",
            "Module Information (*.ifo)",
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
            "GUI Resources (*.gui)",
            "Audio Resources (*.wav, *.mp3)",
            "Odyssey Project Files (*.odproj)"});
            this.cboResourceType.Location = new System.Drawing.Point(115, 141);
            this.cboResourceType.Name = "cboResourceType";
            this.cboResourceType.Size = new System.Drawing.Size(653, 21);
            this.cboResourceType.TabIndex = 6;
            this.ttpFind.SetToolTip(this.cboResourceType, "Restrict the search to a particular resource format.");
            //
            // lblSearchWithin
            //
            this.lblSearchWithin.AutoSize = true;
            this.lblSearchWithin.Location = new System.Drawing.Point(12, 173);
            this.lblSearchWithin.Name = "lblSearchWithin";
            this.lblSearchWithin.Size = new System.Drawing.Size(78, 13);
            this.lblSearchWithin.TabIndex = 7;
            this.lblSearchWithin.Text = "Search Within:";
            //
            // cboSearchWithin
            //
            this.cboSearchWithin.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.cboSearchWithin.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSearchWithin.FormattingEnabled = true;
            this.cboSearchWithin.Items.AddRange(new object[] {
            "Resource Names and Content",
            "Resource Names Only",
            "Resource Content Only",
            "Resource References (ResRef)",
            "Field Names",
            "Field Values",
            "String References (StrRef)",
            "Resolved Localised Strings",
            "Dialogue Text",
            "Script Source Text",
            "2DA Column Names",
            "2DA Row Labels",
            "2DA Cell Values",
            "Resource Metadata"});
            this.cboSearchWithin.Location = new System.Drawing.Point(115, 170);
            this.cboSearchWithin.Name = "cboSearchWithin";
            this.cboSearchWithin.Size = new System.Drawing.Size(653, 21);
            this.cboSearchWithin.TabIndex = 8;
            this.ttpFind.SetToolTip(this.cboSearchWithin, "Specify which resource properties or content should be searched.");
            //
            // btnFindNext
            //
            this.btnFindNext.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFindNext.Location = new System.Drawing.Point(780, 81);
            this.btnFindNext.Name = "btnFindNext";
            this.btnFindNext.Size = new System.Drawing.Size(108, 25);
            this.btnFindNext.TabIndex = 9;
            this.btnFindNext.Text = "Find Next";
            this.btnFindNext.UseVisualStyleBackColor = true;
            this.ttpFind.SetToolTip(this.btnFindNext, "Navigate to the next matching occurrence.");
            //
            // btnFindPrevious
            //
            this.btnFindPrevious.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFindPrevious.Location = new System.Drawing.Point(780, 110);
            this.btnFindPrevious.Name = "btnFindPrevious";
            this.btnFindPrevious.Size = new System.Drawing.Size(108, 25);
            this.btnFindPrevious.TabIndex = 10;
            this.btnFindPrevious.Text = "Find Previous";
            this.btnFindPrevious.UseVisualStyleBackColor = true;
            this.ttpFind.SetToolTip(this.btnFindPrevious, "Navigate to the previous matching occurrence.");
            //
            // btnFindAll
            //
            this.btnFindAll.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFindAll.Location = new System.Drawing.Point(780, 139);
            this.btnFindAll.Name = "btnFindAll";
            this.btnFindAll.Size = new System.Drawing.Size(108, 25);
            this.btnFindAll.TabIndex = 11;
            this.btnFindAll.Text = "Find All";
            this.btnFindAll.UseVisualStyleBackColor = true;
            this.ttpFind.SetToolTip(this.btnFindAll, "Search the selected scope and display all matching results.");
            //
            // btnStopSearch
            //
            this.btnStopSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnStopSearch.Enabled = false;
            this.btnStopSearch.Location = new System.Drawing.Point(780, 168);
            this.btnStopSearch.Name = "btnStopSearch";
            this.btnStopSearch.Size = new System.Drawing.Size(108, 25);
            this.btnStopSearch.TabIndex = 12;
            this.btnStopSearch.Text = "Stop Search";
            this.btnStopSearch.UseVisualStyleBackColor = true;
            this.ttpFind.SetToolTip(this.btnStopSearch, "Cancel the currently running search operation.");
            //
            // grpFindOptions
            //
            this.grpFindOptions.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.grpFindOptions.Controls.Add(this.chkMatchCase);
            this.grpFindOptions.Controls.Add(this.chkMatchWholeWord);
            this.grpFindOptions.Controls.Add(this.chkUseRegularExpressions);
            this.grpFindOptions.Controls.Add(this.chkWrapAround);
            this.grpFindOptions.Controls.Add(this.chkIncludeSubdirectories);
            this.grpFindOptions.Controls.Add(this.chkIncludeGameArchives);
            this.grpFindOptions.Controls.Add(this.chkIncludeOverride);
            this.grpFindOptions.Controls.Add(this.chkSearchBackwards);
            this.grpFindOptions.Location = new System.Drawing.Point(12, 201);
            this.grpFindOptions.Name = "grpFindOptions";
            this.grpFindOptions.Size = new System.Drawing.Size(876, 72);
            this.grpFindOptions.TabIndex = 13;
            this.grpFindOptions.TabStop = false;
            this.grpFindOptions.Text = "Find Options";
            //
            // chkMatchCase
            //
            this.chkMatchCase.AutoSize = true;
            this.chkMatchCase.Location = new System.Drawing.Point(12, 20);
            this.chkMatchCase.Name = "chkMatchCase";
            this.chkMatchCase.Size = new System.Drawing.Size(82, 17);
            this.chkMatchCase.TabIndex = 0;
            this.chkMatchCase.Text = "Match case";
            this.chkMatchCase.UseVisualStyleBackColor = true;
            this.ttpFind.SetToolTip(this.chkMatchCase, "Perform a case-sensitive text search.");
            //
            // chkMatchWholeWord
            //
            this.chkMatchWholeWord.AutoSize = true;
            this.chkMatchWholeWord.Location = new System.Drawing.Point(212, 20);
            this.chkMatchWholeWord.Name = "chkMatchWholeWord";
            this.chkMatchWholeWord.Size = new System.Drawing.Size(113, 17);
            this.chkMatchWholeWord.TabIndex = 1;
            this.chkMatchWholeWord.Text = "Match whole word";
            this.chkMatchWholeWord.UseVisualStyleBackColor = true;
            this.ttpFind.SetToolTip(this.chkMatchWholeWord, "Match complete words rather than partial text.");
            //
            // chkUseRegularExpressions
            //
            this.chkUseRegularExpressions.AutoSize = true;
            this.chkUseRegularExpressions.Location = new System.Drawing.Point(412, 20);
            this.chkUseRegularExpressions.Name = "chkUseRegularExpressions";
            this.chkUseRegularExpressions.Size = new System.Drawing.Size(140, 17);
            this.chkUseRegularExpressions.TabIndex = 2;
            this.chkUseRegularExpressions.Text = "Use regular expressions";
            this.chkUseRegularExpressions.UseVisualStyleBackColor = true;
            this.ttpFind.SetToolTip(this.chkUseRegularExpressions, "Interpret the search expression as a .NET regular expression.");
            //
            // chkWrapAround
            //
            this.chkWrapAround.AutoSize = true;
            this.chkWrapAround.Checked = true;
            this.chkWrapAround.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkWrapAround.Location = new System.Drawing.Point(637, 20);
            this.chkWrapAround.Name = "chkWrapAround";
            this.chkWrapAround.Size = new System.Drawing.Size(88, 17);
            this.chkWrapAround.TabIndex = 3;
            this.chkWrapAround.Text = "Wrap around";
            this.chkWrapAround.UseVisualStyleBackColor = true;
            this.ttpFind.SetToolTip(this.chkWrapAround, "Continue searching from the opposite end of the current document.");
            //
            // chkIncludeSubdirectories
            //
            this.chkIncludeSubdirectories.AutoSize = true;
            this.chkIncludeSubdirectories.Checked = true;
            this.chkIncludeSubdirectories.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkIncludeSubdirectories.Location = new System.Drawing.Point(12, 45);
            this.chkIncludeSubdirectories.Name = "chkIncludeSubdirectories";
            this.chkIncludeSubdirectories.Size = new System.Drawing.Size(127, 17);
            this.chkIncludeSubdirectories.TabIndex = 4;
            this.chkIncludeSubdirectories.Text = "Include subdirectories";
            this.chkIncludeSubdirectories.UseVisualStyleBackColor = true;
            this.ttpFind.SetToolTip(this.chkIncludeSubdirectories, "Recursively search directories within the selected search scope.");
            //
            // chkIncludeGameArchives
            //
            this.chkIncludeGameArchives.AutoSize = true;
            this.chkIncludeGameArchives.Location = new System.Drawing.Point(212, 45);
            this.chkIncludeGameArchives.Name = "chkIncludeGameArchives";
            this.chkIncludeGameArchives.Size = new System.Drawing.Size(130, 17);
            this.chkIncludeGameArchives.TabIndex = 5;
            this.chkIncludeGameArchives.Text = "Include game archives";
            this.chkIncludeGameArchives.UseVisualStyleBackColor = true;
            this.ttpFind.SetToolTip(this.chkIncludeGameArchives, "Include resources stored inside supported game archives.");
            //
            // chkIncludeOverride
            //
            this.chkIncludeOverride.AutoSize = true;
            this.chkIncludeOverride.Location = new System.Drawing.Point(412, 45);
            this.chkIncludeOverride.Name = "chkIncludeOverride";
            this.chkIncludeOverride.Size = new System.Drawing.Size(148, 17);
            this.chkIncludeOverride.TabIndex = 6;
            this.chkIncludeOverride.Text = "Include override resources";
            this.chkIncludeOverride.UseVisualStyleBackColor = true;
            this.ttpFind.SetToolTip(this.chkIncludeOverride, "Include loose resources from the selected game's Override directory.");
            //
            // chkSearchBackwards
            //
            this.chkSearchBackwards.AutoSize = true;
            this.chkSearchBackwards.Location = new System.Drawing.Point(637, 45);
            this.chkSearchBackwards.Name = "chkSearchBackwards";
            this.chkSearchBackwards.Size = new System.Drawing.Size(116, 17);
            this.chkSearchBackwards.TabIndex = 7;
            this.chkSearchBackwards.Text = "Search backwards";
            this.chkSearchBackwards.UseVisualStyleBackColor = true;
            this.ttpFind.SetToolTip(this.chkSearchBackwards, "Reverse the default direction of document searches.");
            //
            // lblSearchResults
            //
            this.lblSearchResults.AutoSize = true;
            this.lblSearchResults.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblSearchResults.Location = new System.Drawing.Point(12, 285);
            this.lblSearchResults.Name = "lblSearchResults";
            this.lblSearchResults.Size = new System.Drawing.Size(92, 13);
            this.lblSearchResults.TabIndex = 14;
            this.lblSearchResults.Text = "Search Results";
            //
            // spcSearchResults
            //
            this.spcSearchResults.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.spcSearchResults.FixedPanel = System.Windows.Forms.FixedPanel.None;
            this.spcSearchResults.IsSplitterFixed = false;
            this.spcSearchResults.Location = new System.Drawing.Point(12, 303);
            this.spcSearchResults.Name = "spcSearchResults";
            this.spcSearchResults.Orientation = System.Windows.Forms.Orientation.Horizontal;
            //
            // spcSearchResults.Panel1
            //
            this.spcSearchResults.Panel1.Controls.Add(this.lvwSearchResults);
            //
            // spcSearchResults.Panel2
            //
            this.spcSearchResults.Panel2.Controls.Add(this.pnlMatchPreview);
            this.spcSearchResults.Size = new System.Drawing.Size(876, 364);
            this.spcSearchResults.SplitterDistance = 184;
            this.spcSearchResults.SplitterWidth = 6;
            this.spcSearchResults.Panel1MinSize = 25;
            this.spcSearchResults.Panel2MinSize = 120;
            this.spcSearchResults.TabIndex = 15;
            //
            // lvwSearchResults
            //
            this.lvwSearchResults.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colResourceName,
            this.colResourceType,
            this.colResourceLocation,
            this.colMatchingContent,
            this.colResourceSource});
            this.lvwSearchResults.ContextMenuStrip = this.cmsSearchResults;
            this.lvwSearchResults.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwSearchResults.FullRowSelect = true;
            this.lvwSearchResults.GridLines = false;
            this.lvwSearchResults.HideSelection = false;
            this.lvwSearchResults.Location = new System.Drawing.Point(0, 0);
            this.lvwSearchResults.MultiSelect = true;
            this.lvwSearchResults.Name = "lvwSearchResults";
            this.lvwSearchResults.ShowItemToolTips = true;
            this.lvwSearchResults.Size = new System.Drawing.Size(876, 118);
            this.lvwSearchResults.TabIndex = 0;
            this.lvwSearchResults.UseCompatibleStateImageBehavior = false;
            this.lvwSearchResults.View = System.Windows.Forms.View.Details;
            this.ttpFind.SetToolTip(this.lvwSearchResults, "Select a search result to inspect its matching content.");
            //
            // colResourceName
            //
            this.colResourceName.Text = "Resource";
            this.colResourceName.Width = 160;
            //
            // colResourceType
            //
            this.colResourceType.Text = "Type";
            this.colResourceType.Width = 64;
            //
            // colResourceLocation
            //
            this.colResourceLocation.Text = "Location / Field";
            this.colResourceLocation.Width = 160;
            //
            // colMatchingContent
            //
            this.colMatchingContent.Text = "Matching Content";
            this.colMatchingContent.Width = 270;
            //
            // colResourceSource
            //
            this.colResourceSource.Text = "Source";
            this.colResourceSource.Width = 195;
            //
            // pnlMatchPreview
            //
            this.pnlMatchPreview.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMatchPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlMatchPreview.Controls.Add(this.rtbMatchPreview);
            this.pnlMatchPreview.Controls.Add(this.lblMatchPreview);
            this.pnlMatchPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMatchPreview.Location = new System.Drawing.Point(0, 0);
            this.pnlMatchPreview.Name = "pnlMatchPreview";
            this.pnlMatchPreview.Size = new System.Drawing.Size(876, 60);
            this.pnlMatchPreview.TabIndex = 0;
            //
            // lblMatchPreview
            //
            this.lblMatchPreview.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblMatchPreview.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblMatchPreview.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblMatchPreview.Location = new System.Drawing.Point(0, 0);
            this.lblMatchPreview.Name = "lblMatchPreview";
            this.lblMatchPreview.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lblMatchPreview.Size = new System.Drawing.Size(874, 20);
            this.lblMatchPreview.TabIndex = 0;
            this.lblMatchPreview.Text = "Match Preview";
            this.lblMatchPreview.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // rtbMatchPreview
            //
            this.rtbMatchPreview.BackColor = System.Drawing.SystemColors.Window;
            this.rtbMatchPreview.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbMatchPreview.DetectUrls = false;
            this.rtbMatchPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbMatchPreview.Font = new System.Drawing.Font("Consolas", 9F);
            this.rtbMatchPreview.ForeColor = System.Drawing.SystemColors.GrayText;
            this.rtbMatchPreview.Location = new System.Drawing.Point(0, 20);
            this.rtbMatchPreview.Name = "rtbMatchPreview";
            this.rtbMatchPreview.ReadOnly = true;
            this.rtbMatchPreview.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Both;
            this.rtbMatchPreview.Size = new System.Drawing.Size(874, 38);
            this.rtbMatchPreview.TabIndex = 1;
            this.rtbMatchPreview.Text = "Select a search result to preview its matching content.";
            this.rtbMatchPreview.WordWrap = false;
            //
            // btnClearResults
            //
            this.btnClearResults.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnClearResults.Location = new System.Drawing.Point(12, 683);
            this.btnClearResults.Name = "btnClearResults";
            this.btnClearResults.Size = new System.Drawing.Size(112, 26);
            this.btnClearResults.TabIndex = 16;
            this.btnClearResults.Text = "Clear Results";
            this.btnClearResults.UseVisualStyleBackColor = true;
            this.ttpFind.SetToolTip(this.btnClearResults, "Clear the displayed search results without modifying any resources.");
            //
            // btnExportResults
            //
            this.btnExportResults.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnExportResults.Location = new System.Drawing.Point(130, 683);
            this.btnExportResults.Name = "btnExportResults";
            this.btnExportResults.Size = new System.Drawing.Size(112, 26);
            this.btnExportResults.TabIndex = 17;
            this.btnExportResults.Text = "Export Results...";
            this.btnExportResults.UseVisualStyleBackColor = true;
            this.ttpFind.SetToolTip(this.btnExportResults, "Export the search results to an external report.");
            //
            // lblMatchCount
            //
            this.lblMatchCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblMatchCount.AutoSize = true;
            this.lblMatchCount.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblMatchCount.Location = new System.Drawing.Point(258, 690);
            this.lblMatchCount.Name = "lblMatchCount";
            this.lblMatchCount.Size = new System.Drawing.Size(60, 13);
            this.lblMatchCount.TabIndex = 18;
            this.lblMatchCount.Text = "Matches: 0";
            //
            // prgSearchProgress
            //
            this.prgSearchProgress.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.prgSearchProgress.Location = new System.Drawing.Point(395, 690);
            this.prgSearchProgress.Name = "prgSearchProgress";
            this.prgSearchProgress.Size = new System.Drawing.Size(265, 13);
            this.prgSearchProgress.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.prgSearchProgress.TabIndex = 19;
            //
            // btnOpenResult
            //
            this.btnOpenResult.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOpenResult.Location = new System.Drawing.Point(676, 683);
            this.btnOpenResult.Name = "btnOpenResult";
            this.btnOpenResult.Size = new System.Drawing.Size(103, 26);
            this.btnOpenResult.TabIndex = 20;
            this.btnOpenResult.Text = "Open Result";
            this.btnOpenResult.UseVisualStyleBackColor = true;
            this.ttpFind.SetToolTip(this.btnOpenResult, "Open the resource; its matching field, row or line address is shown in the preview.");
            //
            // btnClose
            //
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.Location = new System.Drawing.Point(785, 683);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(103, 26);
            this.btnClose.TabIndex = 21;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            //
            // cmsSearchResults
            //
            this.cmsSearchResults.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuResultOpen,
            this.mnuResultOpenReadOnly,
            this.mnuResultSeparator1,
            this.mnuResultCopyMatch,
            this.mnuResultCopyReference,
            this.mnuResultCopySource,
            this.mnuResultSeparator2,
            this.mnuResultSelectAll,
            this.mnuResultRemove,
            this.mnuResultClear,
            this.mnuResultExport});
            this.cmsSearchResults.Name = "cmsSearchResults";
            this.cmsSearchResults.Size = new System.Drawing.Size(236, 214);
            //
            // mnuResultOpen
            //
            this.mnuResultOpen.Name = "mnuResultOpen";
            this.mnuResultOpen.Size = new System.Drawing.Size(235, 22);
            this.mnuResultOpen.Text = "Open Result";
            //
            // mnuResultOpenReadOnly
            //
            this.mnuResultOpenReadOnly.Name = "mnuResultOpenReadOnly";
            this.mnuResultOpenReadOnly.Size = new System.Drawing.Size(235, 22);
            this.mnuResultOpenReadOnly.Text = "Open in Read-Only Mode";
            //
            // mnuResultSeparator1
            //
            this.mnuResultSeparator1.Name = "mnuResultSeparator1";
            this.mnuResultSeparator1.Size = new System.Drawing.Size(232, 6);
            //
            // mnuResultCopyMatch
            //
            this.mnuResultCopyMatch.Name = "mnuResultCopyMatch";
            this.mnuResultCopyMatch.Size = new System.Drawing.Size(235, 22);
            this.mnuResultCopyMatch.Text = "Copy Matching Content";
            //
            // mnuResultCopyReference
            //
            this.mnuResultCopyReference.Name = "mnuResultCopyReference";
            this.mnuResultCopyReference.Size = new System.Drawing.Size(235, 22);
            this.mnuResultCopyReference.Text = "Copy Resource Reference";
            //
            // mnuResultCopySource
            //
            this.mnuResultCopySource.Name = "mnuResultCopySource";
            this.mnuResultCopySource.Size = new System.Drawing.Size(235, 22);
            this.mnuResultCopySource.Text = "Copy Source Path";
            //
            // mnuResultSeparator2
            //
            this.mnuResultSeparator2.Name = "mnuResultSeparator2";
            this.mnuResultSeparator2.Size = new System.Drawing.Size(232, 6);
            //
            // mnuResultSelectAll
            //
            this.mnuResultSelectAll.Name = "mnuResultSelectAll";
            this.mnuResultSelectAll.Size = new System.Drawing.Size(235, 22);
            this.mnuResultSelectAll.Text = "Select All Results";
            //
            // mnuResultRemove
            //
            this.mnuResultRemove.Name = "mnuResultRemove";
            this.mnuResultRemove.Size = new System.Drawing.Size(235, 22);
            this.mnuResultRemove.Text = "Remove Selected Results";
            //
            // mnuResultClear
            //
            this.mnuResultClear.Name = "mnuResultClear";
            this.mnuResultClear.Size = new System.Drawing.Size(235, 22);
            this.mnuResultClear.Text = "Clear All Results";
            //
            // mnuResultExport
            //
            this.mnuResultExport.Name = "mnuResultExport";
            this.mnuResultExport.Size = new System.Drawing.Size(235, 22);
            this.mnuResultExport.Text = "Export Results...";
            //
            // sfdExportResults
            //
            this.sfdExportResults.AddExtension = true;
            this.sfdExportResults.CheckPathExists = true;
            this.sfdExportResults.DefaultExt = "csv";
            this.sfdExportResults.FileName = "OdysseySearchResults";
            this.sfdExportResults.Filter = "CSV Files (*.csv)|*.csv|Text Files (*.txt)|*.txt|XML Files (*.xml)|*.xml";
            this.sfdExportResults.OverwritePrompt = true;
            this.sfdExportResults.RestoreDirectory = true;
            this.sfdExportResults.Title = "Export Odyssey Search Results";
            this.sfdExportResults.ValidateNames = true;
            //
            // erpFindValidation
            //
            this.erpFindValidation.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.erpFindValidation.ContainerControl = this;
            //
            // ttpFind
            //
            this.ttpFind.AutoPopDelay = 5000;
            this.ttpFind.InitialDelay = 500;
            this.ttpFind.ReshowDelay = 100;
            this.ttpFind.ShowAlways = true;
            //
            // OdysseyFindForm
            //
            this.AcceptButton = this.btnFindNext;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(900, 720);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnOpenResult);
            this.Controls.Add(this.prgSearchProgress);
            this.Controls.Add(this.lblMatchCount);
            this.Controls.Add(this.btnExportResults);
            this.Controls.Add(this.btnClearResults);
            this.Controls.Add(this.spcSearchResults);
            this.Controls.Add(this.lblSearchResults);
            this.Controls.Add(this.grpFindOptions);
            this.Controls.Add(this.btnStopSearch);
            this.Controls.Add(this.btnFindAll);
            this.Controls.Add(this.btnFindPrevious);
            this.Controls.Add(this.btnFindNext);
            this.Controls.Add(this.cboSearchWithin);
            this.Controls.Add(this.lblSearchWithin);
            this.Controls.Add(this.cboResourceType);
            this.Controls.Add(this.lblResourceType);
            this.Controls.Add(this.cboLookIn);
            this.Controls.Add(this.lblLookIn);
            this.Controls.Add(this.cboFindWhat);
            this.Controls.Add(this.lblFindWhat);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(860, 680);
            this.Name = "OdysseyFindForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Odyssey Desktop - Find";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpFindOptions.ResumeLayout(false);
            this.grpFindOptions.PerformLayout();
            this.spcSearchResults.Panel1.ResumeLayout(false);
            this.spcSearchResults.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcSearchResults)).EndInit();
            this.spcSearchResults.ResumeLayout(false);
            this.pnlMatchPreview.ResumeLayout(false);
            this.cmsSearchResults.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.erpFindValidation)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblFormTitle;
        private System.Windows.Forms.Label lblFormDescription;
        private System.Windows.Forms.Label lblFindWhat;
        private System.Windows.Forms.ComboBox cboFindWhat;
        private System.Windows.Forms.Label lblLookIn;
        private System.Windows.Forms.ComboBox cboLookIn;
        private System.Windows.Forms.Label lblResourceType;
        private System.Windows.Forms.ComboBox cboResourceType;
        private System.Windows.Forms.Label lblSearchWithin;
        private System.Windows.Forms.ComboBox cboSearchWithin;
        private System.Windows.Forms.Button btnFindNext;
        private System.Windows.Forms.Button btnFindPrevious;
        private System.Windows.Forms.Button btnFindAll;
        private System.Windows.Forms.Button btnStopSearch;
        private System.Windows.Forms.GroupBox grpFindOptions;
        private System.Windows.Forms.CheckBox chkMatchCase;
        private System.Windows.Forms.CheckBox chkMatchWholeWord;
        private System.Windows.Forms.CheckBox chkUseRegularExpressions;
        private System.Windows.Forms.CheckBox chkWrapAround;
        private System.Windows.Forms.CheckBox chkIncludeSubdirectories;
        private System.Windows.Forms.CheckBox chkIncludeGameArchives;
        private System.Windows.Forms.CheckBox chkIncludeOverride;
        private System.Windows.Forms.CheckBox chkSearchBackwards;
        private System.Windows.Forms.Label lblSearchResults;
        private System.Windows.Forms.SplitContainer spcSearchResults;
        private System.Windows.Forms.ListView lvwSearchResults;
        private System.Windows.Forms.ColumnHeader colResourceName;
        private System.Windows.Forms.ColumnHeader colResourceType;
        private System.Windows.Forms.ColumnHeader colResourceLocation;
        private System.Windows.Forms.ColumnHeader colMatchingContent;
        private System.Windows.Forms.ColumnHeader colResourceSource;
        private System.Windows.Forms.Panel pnlMatchPreview;
        private System.Windows.Forms.Label lblMatchPreview;
        private System.Windows.Forms.RichTextBox rtbMatchPreview;
        private System.Windows.Forms.Button btnClearResults;
        private System.Windows.Forms.Button btnExportResults;
        private System.Windows.Forms.Label lblMatchCount;
        private System.Windows.Forms.ProgressBar prgSearchProgress;
        private System.Windows.Forms.Button btnOpenResult;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.ContextMenuStrip cmsSearchResults;
        private System.Windows.Forms.ToolStripMenuItem mnuResultOpen;
        private System.Windows.Forms.ToolStripMenuItem mnuResultOpenReadOnly;
        private System.Windows.Forms.ToolStripSeparator mnuResultSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuResultCopyMatch;
        private System.Windows.Forms.ToolStripMenuItem mnuResultCopyReference;
        private System.Windows.Forms.ToolStripMenuItem mnuResultCopySource;
        private System.Windows.Forms.ToolStripSeparator mnuResultSeparator2;
        private System.Windows.Forms.ToolStripMenuItem mnuResultSelectAll;
        private System.Windows.Forms.ToolStripMenuItem mnuResultRemove;
        private System.Windows.Forms.ToolStripMenuItem mnuResultClear;
        private System.Windows.Forms.ToolStripMenuItem mnuResultExport;
        private System.Windows.Forms.SaveFileDialog sfdExportResults;
        private System.Windows.Forms.ErrorProvider erpFindValidation;
        private System.Windows.Forms.ToolTip ttpFind;
    }
}
