namespace OdysseyDesktop.Forms.EditorMenu
{
    partial class OdysseyDialogueEditorForm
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
            this.ofdDialogue = new System.Windows.Forms.OpenFileDialog();
            this.sfdDialogue = new System.Windows.Forms.SaveFileDialog();
            this.ofdScript = new System.Windows.Forms.OpenFileDialog();
            this.ofdAudio = new System.Windows.Forms.OpenFileDialog();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.tlsEditor = new System.Windows.Forms.ToolStrip();
            this.tsbNew = new System.Windows.Forms.ToolStripButton();
            this.tsbOpen = new System.Windows.Forms.ToolStripButton();
            this.tsbSave = new System.Windows.Forms.ToolStripButton();
            this.tsbSaveAs = new System.Windows.Forms.ToolStripButton();
            this.tlsSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbUndo = new System.Windows.Forms.ToolStripButton();
            this.tsbRedo = new System.Windows.Forms.ToolStripButton();
            this.tlsSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbAddEntry = new System.Windows.Forms.ToolStripButton();
            this.tsbAddReply = new System.Windows.Forms.ToolStripButton();
            this.tsbAddLink = new System.Windows.Forms.ToolStripButton();
            this.tsbDeleteNode = new System.Windows.Forms.ToolStripButton();
            this.tlsSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbFind = new System.Windows.Forms.ToolStripButton();
            this.tsbValidate = new System.Windows.Forms.ToolStripButton();
            this.tsbPreview = new System.Windows.Forms.ToolStripButton();
            this.grpResource = new System.Windows.Forms.GroupBox();
            this.lblResourceName = new System.Windows.Forms.Label();
            this.txtResourceName = new System.Windows.Forms.TextBox();
            this.lblTargetGame = new System.Windows.Forms.Label();
            this.cboTargetGame = new System.Windows.Forms.ComboBox();
            this.lblConversationType = new System.Windows.Forms.Label();
            this.cboConversationType = new System.Windows.Forms.ComboBox();
            this.spcMain = new System.Windows.Forms.SplitContainer();
            this.spcWorkspace = new System.Windows.Forms.SplitContainer();
            this.tvwDialogue = new System.Windows.Forms.TreeView();
            this.cmsDialogue = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuNodeAddEntry = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNodeAddReply = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNodeAddLink = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNodeSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuNodeDuplicate = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNodeDelete = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNodeSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuNodeCut = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNodeCopy = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNodePaste = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNodePasteAsLink = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNodeSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuNodeMoveUp = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNodeMoveDown = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNodeGoToTarget = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNodeSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuNodeExpand = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNodeCollapse = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNodeProperties = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlHierarchyLegend = new System.Windows.Forms.Panel();
            this.lblEntryLegend = new System.Windows.Forms.Label();
            this.lblReplyLegend = new System.Windows.Forms.Label();
            this.lblLinkLegend = new System.Windows.Forms.Label();
            this.pnlHierarchyFilter = new System.Windows.Forms.Panel();
            this.lblHierarchyFilter = new System.Windows.Forms.Label();
            this.txtHierarchyFilter = new System.Windows.Forms.TextBox();
            this.btnClearFilter = new System.Windows.Forms.Button();
            this.tlsHierarchy = new System.Windows.Forms.ToolStrip();
            this.tsbExpandAll = new System.Windows.Forms.ToolStripButton();
            this.tsbCollapseAll = new System.Windows.Forms.ToolStripButton();
            this.tsbMoveUp = new System.Windows.Forms.ToolStripButton();
            this.tsbMoveDown = new System.Windows.Forms.ToolStripButton();
            this.lblHierarchy = new System.Windows.Forms.Label();
            this.tabInspector = new System.Windows.Forms.TabControl();
            this.tpgText = new System.Windows.Forms.TabPage();
            this.grpDialogueText = new System.Windows.Forms.GroupBox();
            this.rtbDialogueText = new System.Windows.Forms.RichTextBox();
            this.pnlTextActions = new System.Windows.Forms.Panel();
            this.lblCharacterCount = new System.Windows.Forms.Label();
            this.btnResolveTLK = new System.Windows.Forms.Button();
            this.btnLocalisedStrings = new System.Windows.Forms.Button();
            this.btnApplyText = new System.Windows.Forms.Button();
            this.btnRevertText = new System.Windows.Forms.Button();
            this.pnlNodeInformation = new System.Windows.Forms.Panel();
            this.lblNodeIndex = new System.Windows.Forms.Label();
            this.txtNodeIndex = new System.Windows.Forms.TextBox();
            this.lblNodeType = new System.Windows.Forms.Label();
            this.txtNodeType = new System.Windows.Forms.TextBox();
            this.lblSpeaker = new System.Windows.Forms.Label();
            this.txtSpeaker = new System.Windows.Forms.TextBox();
            this.lblListener = new System.Windows.Forms.Label();
            this.txtListener = new System.Windows.Forms.TextBox();
            this.lblStringRef = new System.Windows.Forms.Label();
            this.txtStringRef = new System.Windows.Forms.TextBox();
            this.lblLanguage = new System.Windows.Forms.Label();
            this.cboLanguage = new System.Windows.Forms.ComboBox();
            this.lblGender = new System.Windows.Forms.Label();
            this.cboGender = new System.Windows.Forms.ComboBox();
            this.tpgScripts = new System.Windows.Forms.TabPage();
            this.grpScript1 = new System.Windows.Forms.GroupBox();
            this.lblScript1 = new System.Windows.Forms.Label();
            this.txtScript1 = new System.Windows.Forms.TextBox();
            this.btnBrowseScript1 = new System.Windows.Forms.Button();
            this.prgScript1Parameters = new System.Windows.Forms.PropertyGrid();
            this.grpScript2 = new System.Windows.Forms.GroupBox();
            this.lblScript2 = new System.Windows.Forms.Label();
            this.txtScript2 = new System.Windows.Forms.TextBox();
            this.btnBrowseScript2 = new System.Windows.Forms.Button();
            this.prgScript2Parameters = new System.Windows.Forms.PropertyGrid();
            this.tpgConditions = new System.Windows.Forms.TabPage();
            this.grpLinkInformation = new System.Windows.Forms.GroupBox();
            this.lblLinkIndex = new System.Windows.Forms.Label();
            this.txtLinkIndex = new System.Windows.Forms.TextBox();
            this.lblLinkTarget = new System.Windows.Forms.Label();
            this.txtLinkTarget = new System.Windows.Forms.TextBox();
            this.chkIsChildLink = new System.Windows.Forms.CheckBox();
            this.btnGoToLinkTarget = new System.Windows.Forms.Button();
            this.grpCondition1 = new System.Windows.Forms.GroupBox();
            this.lblCondition1 = new System.Windows.Forms.Label();
            this.txtCondition1 = new System.Windows.Forms.TextBox();
            this.btnBrowseCondition1 = new System.Windows.Forms.Button();
            this.chkNegateCondition1 = new System.Windows.Forms.CheckBox();
            this.prgCondition1Parameters = new System.Windows.Forms.PropertyGrid();
            this.grpCondition2 = new System.Windows.Forms.GroupBox();
            this.lblCondition2 = new System.Windows.Forms.Label();
            this.txtCondition2 = new System.Windows.Forms.TextBox();
            this.btnBrowseCondition2 = new System.Windows.Forms.Button();
            this.chkNegateCondition2 = new System.Windows.Forms.CheckBox();
            this.prgCondition2Parameters = new System.Windows.Forms.PropertyGrid();
            this.lblConditionOperator = new System.Windows.Forms.Label();
            this.cboConditionOperator = new System.Windows.Forms.ComboBox();
            this.tpgAudio = new System.Windows.Forms.TabPage();
            this.grpAudioResources = new System.Windows.Forms.GroupBox();
            this.lblVoiceOver = new System.Windows.Forms.Label();
            this.txtVoiceOver = new System.Windows.Forms.TextBox();
            this.btnBrowseVoiceOver = new System.Windows.Forms.Button();
            this.lblSound = new System.Windows.Forms.Label();
            this.txtSound = new System.Windows.Forms.TextBox();
            this.btnBrowseSound = new System.Windows.Forms.Button();
            this.lblSoundExists = new System.Windows.Forms.Label();
            this.chkSoundExists = new System.Windows.Forms.CheckBox();
            this.lblVoiceOverID = new System.Windows.Forms.Label();
            this.txtVoiceOverID = new System.Windows.Forms.TextBox();
            this.lblNodeDelay = new System.Windows.Forms.Label();
            this.txtNodeDelay = new System.Windows.Forms.TextBox();
            this.grpAudioPreview = new System.Windows.Forms.GroupBox();
            this.lblAudioStatus = new System.Windows.Forms.Label();
            this.trkAudioPosition = new System.Windows.Forms.TrackBar();
            this.lblAudioPosition = new System.Windows.Forms.Label();
            this.btnPlayAudio = new System.Windows.Forms.Button();
            this.btnPauseAudio = new System.Windows.Forms.Button();
            this.btnStopAudio = new System.Windows.Forms.Button();
            this.btnOpenAudioLocation = new System.Windows.Forms.Button();
            this.tpgAnimations = new System.Windows.Forms.TabPage();
            this.spcAnimations = new System.Windows.Forms.SplitContainer();
            this.lvwAnimations = new System.Windows.Forms.ListView();
            this.colAnimationIndex = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colAnimationParticipant = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colAnimationID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colAnimationName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.prgAnimationProperties = new System.Windows.Forms.PropertyGrid();
            this.tlsAnimations = new System.Windows.Forms.ToolStrip();
            this.tsbAddAnimation = new System.Windows.Forms.ToolStripButton();
            this.tsbEditAnimation = new System.Windows.Forms.ToolStripButton();
            this.tsbRemoveAnimation = new System.Windows.Forms.ToolStripButton();
            this.tsbAnimationMoveUp = new System.Windows.Forms.ToolStripButton();
            this.tsbAnimationMoveDown = new System.Windows.Forms.ToolStripButton();
            this.tpgCamera = new System.Windows.Forms.TabPage();
            this.grpCameraSettings = new System.Windows.Forms.GroupBox();
            this.lblCameraID = new System.Windows.Forms.Label();
            this.txtCameraID = new System.Windows.Forms.TextBox();
            this.lblCameraAngle = new System.Windows.Forms.Label();
            this.txtCameraAngle = new System.Windows.Forms.TextBox();
            this.lblCameraAnimation = new System.Windows.Forms.Label();
            this.txtCameraAnimation = new System.Windows.Forms.TextBox();
            this.lblCameraVideoEffect = new System.Windows.Forms.Label();
            this.txtCameraVideoEffect = new System.Windows.Forms.TextBox();
            this.lblCameraEffect = new System.Windows.Forms.Label();
            this.txtCameraEffect = new System.Windows.Forms.TextBox();
            this.grpCameraPreview = new System.Windows.Forms.GroupBox();
            this.pnlCameraPreview = new System.Windows.Forms.Panel();
            this.lblCameraPreview = new System.Windows.Forms.Label();
            this.tpgProperties = new System.Windows.Forms.TabPage();
            this.prgNodeProperties = new System.Windows.Forms.PropertyGrid();
            this.tpgComments = new System.Windows.Forms.TabPage();
            this.rtbComments = new System.Windows.Forms.RichTextBox();
            this.tpgConversation = new System.Windows.Forms.TabPage();
            this.prgConversationProperties = new System.Windows.Forms.PropertyGrid();
            this.lblInspector = new System.Windows.Forms.Label();
            this.tabDiagnostics = new System.Windows.Forms.TabControl();
            this.tpgOutput = new System.Windows.Forms.TabPage();
            this.rtbOutput = new System.Windows.Forms.RichTextBox();
            this.tpgValidation = new System.Windows.Forms.TabPage();
            this.lvwValidation = new System.Windows.Forms.ListView();
            this.colValidationSeverity = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colValidationCode = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colValidationNode = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colValidationDescription = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tpgFindResults = new System.Windows.Forms.TabPage();
            this.lvwFindResults = new System.Windows.Forms.ListView();
            this.colFindNode = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colFindType = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colFindField = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colFindValue = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tpgPreview = new System.Windows.Forms.TabPage();
            this.spcPreview = new System.Windows.Forms.SplitContainer();
            this.rtbPreviewText = new System.Windows.Forms.RichTextBox();
            this.lvwPreviewReplies = new System.Windows.Forms.ListView();
            this.colPreviewReplyIndex = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colPreviewReplyText = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tlsPreview = new System.Windows.Forms.ToolStrip();
            this.tsbStartPreview = new System.Windows.Forms.ToolStripButton();
            this.tsbRestartPreview = new System.Windows.Forms.ToolStripButton();
            this.tsbSelectReply = new System.Windows.Forms.ToolStripButton();
            this.tsbStopPreview = new System.Windows.Forms.ToolStripButton();
            this.tpgChangeHistory = new System.Windows.Forms.TabPage();
            this.lvwChangeHistory = new System.Windows.Forms.ListView();
            this.colChangeTime = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colChangeNode = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colChangeAction = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colChangeOriginal = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colChangeCurrent = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.stsEditor = new System.Windows.Forms.StatusStrip();
            this.stlStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlEntryCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlReplyCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlLinkCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlStartingCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlModified = new System.Windows.Forms.ToolStripStatusLabel();
            this.stpEditorProgress = new System.Windows.Forms.ToolStripProgressBar();
            this.ttpEditor = new System.Windows.Forms.ToolTip(this.components);
            this.erpEditor = new System.Windows.Forms.ErrorProvider(this.components);
            this.pnlHeader.SuspendLayout();
            this.tlsEditor.SuspendLayout();
            this.grpResource.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcMain)).BeginInit();
            this.spcMain.Panel1.SuspendLayout();
            this.spcMain.Panel2.SuspendLayout();
            this.spcMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcWorkspace)).BeginInit();
            this.spcWorkspace.Panel1.SuspendLayout();
            this.spcWorkspace.Panel2.SuspendLayout();
            this.spcWorkspace.SuspendLayout();
            this.cmsDialogue.SuspendLayout();
            this.pnlHierarchyLegend.SuspendLayout();
            this.pnlHierarchyFilter.SuspendLayout();
            this.tlsHierarchy.SuspendLayout();
            this.tabInspector.SuspendLayout();
            this.tpgText.SuspendLayout();
            this.grpDialogueText.SuspendLayout();
            this.pnlTextActions.SuspendLayout();
            this.pnlNodeInformation.SuspendLayout();
            this.tpgScripts.SuspendLayout();
            this.grpScript1.SuspendLayout();
            this.grpScript2.SuspendLayout();
            this.tpgConditions.SuspendLayout();
            this.grpLinkInformation.SuspendLayout();
            this.grpCondition1.SuspendLayout();
            this.grpCondition2.SuspendLayout();
            this.tpgAudio.SuspendLayout();
            this.grpAudioResources.SuspendLayout();
            this.grpAudioPreview.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trkAudioPosition)).BeginInit();
            this.tpgAnimations.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcAnimations)).BeginInit();
            this.spcAnimations.Panel1.SuspendLayout();
            this.spcAnimations.Panel2.SuspendLayout();
            this.spcAnimations.SuspendLayout();
            this.tlsAnimations.SuspendLayout();
            this.tpgCamera.SuspendLayout();
            this.grpCameraSettings.SuspendLayout();
            this.grpCameraPreview.SuspendLayout();
            this.pnlCameraPreview.SuspendLayout();
            this.tpgProperties.SuspendLayout();
            this.tpgComments.SuspendLayout();
            this.tpgConversation.SuspendLayout();
            this.tabDiagnostics.SuspendLayout();
            this.tpgOutput.SuspendLayout();
            this.tpgValidation.SuspendLayout();
            this.tpgFindResults.SuspendLayout();
            this.tpgPreview.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcPreview)).BeginInit();
            this.spcPreview.Panel1.SuspendLayout();
            this.spcPreview.Panel2.SuspendLayout();
            this.spcPreview.SuspendLayout();
            this.tlsPreview.SuspendLayout();
            this.tpgChangeHistory.SuspendLayout();
            this.stsEditor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.erpEditor)).BeginInit();
            this.SuspendLayout();
            // 
            // ofdDialogue
            // 
            this.ofdDialogue.Filter = "Dialogue Resources (*.dlg)|*.dlg|All Files (*.*)|*.*";
            this.ofdDialogue.RestoreDirectory = true;
            this.ofdDialogue.Title = "Open Dialogue Resource";
            // 
            // sfdDialogue
            // 
            this.sfdDialogue.DefaultExt = "dlg";
            this.sfdDialogue.Filter = "Dialogue Resources (*.dlg)|*.dlg|All Files (*.*)|*.*";
            this.sfdDialogue.RestoreDirectory = true;
            this.sfdDialogue.Title = "Save Dialogue Resource";
            // 
            // ofdScript
            // 
            this.ofdScript.Filter = "NWScript Resources (*.nss;*.ncs)|*.nss;*.ncs|Compiled Scripts (*.ncs)|*.ncs|Scrip" +
    "t Source (*.nss)|*.nss|All Files (*.*)|*.*";
            this.ofdScript.RestoreDirectory = true;
            this.ofdScript.Title = "Select Dialogue Script";
            // 
            // ofdAudio
            // 
            this.ofdAudio.Filter = "Audio Resources (*.wav;*.mp3)|*.wav;*.mp3|Wave Audio (*.wav)|*.wav|MP3 Audio (*.m" +
    "p3)|*.mp3|All Files (*.*)|*.*";
            this.ofdAudio.RestoreDirectory = true;
            this.ofdAudio.Title = "Select Dialogue Audio";
            // 
            // pnlHeader
            // 
            this.pnlHeader.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblDescription);
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1208, 65);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(52)))), ((int)(((byte)(75)))));
            this.lblTitle.Location = new System.Drawing.Point(12, 6);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(174, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Dialogue Editor";
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblDescription.Location = new System.Drawing.Point(15, 40);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(422, 13);
            this.lblDescription.TabIndex = 1;
            this.lblDescription.Text = "Create and edit branching conversations, dialogue conditions and cinematic sequen" +
    "ces.";
            // 
            // tlsEditor
            // 
            this.tlsEditor.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tlsEditor.AutoSize = false;
            this.tlsEditor.Dock = System.Windows.Forms.DockStyle.None;
            this.tlsEditor.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsEditor.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbNew,
            this.tsbOpen,
            this.tsbSave,
            this.tsbSaveAs,
            this.tlsSeparator1,
            this.tsbUndo,
            this.tsbRedo,
            this.tlsSeparator2,
            this.tsbAddEntry,
            this.tsbAddReply,
            this.tsbAddLink,
            this.tsbDeleteNode,
            this.tlsSeparator3,
            this.tsbFind,
            this.tsbValidate,
            this.tsbPreview});
            this.tlsEditor.Location = new System.Drawing.Point(0, 65);
            this.tlsEditor.Name = "tlsEditor";
            this.tlsEditor.Size = new System.Drawing.Size(1208, 28);
            this.tlsEditor.TabIndex = 1;
            // 
            // tsbNew
            // 
            this.tsbNew.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbNew.Name = "tsbNew";
            this.tsbNew.Size = new System.Drawing.Size(35, 25);
            this.tsbNew.Text = "New";
            // 
            // tsbOpen
            // 
            this.tsbOpen.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbOpen.Name = "tsbOpen";
            this.tsbOpen.Size = new System.Drawing.Size(40, 25);
            this.tsbOpen.Text = "Open";
            // 
            // tsbSave
            // 
            this.tsbSave.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbSave.Name = "tsbSave";
            this.tsbSave.Size = new System.Drawing.Size(35, 25);
            this.tsbSave.Text = "Save";
            // 
            // tsbSaveAs
            // 
            this.tsbSaveAs.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbSaveAs.Name = "tsbSaveAs";
            this.tsbSaveAs.Size = new System.Drawing.Size(51, 25);
            this.tsbSaveAs.Text = "Save As";
            // 
            // tlsSeparator1
            // 
            this.tlsSeparator1.Name = "tlsSeparator1";
            this.tlsSeparator1.Size = new System.Drawing.Size(6, 28);
            // 
            // tsbUndo
            // 
            this.tsbUndo.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbUndo.Name = "tsbUndo";
            this.tsbUndo.Size = new System.Drawing.Size(40, 25);
            this.tsbUndo.Text = "Undo";
            // 
            // tsbRedo
            // 
            this.tsbRedo.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRedo.Name = "tsbRedo";
            this.tsbRedo.Size = new System.Drawing.Size(38, 25);
            this.tsbRedo.Text = "Redo";
            // 
            // tlsSeparator2
            // 
            this.tlsSeparator2.Name = "tlsSeparator2";
            this.tlsSeparator2.Size = new System.Drawing.Size(6, 28);
            // 
            // tsbAddEntry
            // 
            this.tsbAddEntry.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbAddEntry.Name = "tsbAddEntry";
            this.tsbAddEntry.Size = new System.Drawing.Size(63, 25);
            this.tsbAddEntry.Text = "Add Entry";
            // 
            // tsbAddReply
            // 
            this.tsbAddReply.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbAddReply.Name = "tsbAddReply";
            this.tsbAddReply.Size = new System.Drawing.Size(65, 25);
            this.tsbAddReply.Text = "Add Reply";
            // 
            // tsbAddLink
            // 
            this.tsbAddLink.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbAddLink.Name = "tsbAddLink";
            this.tsbAddLink.Size = new System.Drawing.Size(58, 25);
            this.tsbAddLink.Text = "Add Link";
            // 
            // tsbDeleteNode
            // 
            this.tsbDeleteNode.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbDeleteNode.Name = "tsbDeleteNode";
            this.tsbDeleteNode.Size = new System.Drawing.Size(44, 25);
            this.tsbDeleteNode.Text = "Delete";
            // 
            // tlsSeparator3
            // 
            this.tlsSeparator3.Name = "tlsSeparator3";
            this.tlsSeparator3.Size = new System.Drawing.Size(6, 28);
            // 
            // tsbFind
            // 
            this.tsbFind.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbFind.Name = "tsbFind";
            this.tsbFind.Size = new System.Drawing.Size(34, 25);
            this.tsbFind.Text = "Find";
            // 
            // tsbValidate
            // 
            this.tsbValidate.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbValidate.Name = "tsbValidate";
            this.tsbValidate.Size = new System.Drawing.Size(52, 25);
            this.tsbValidate.Text = "Validate";
            // 
            // tsbPreview
            // 
            this.tsbPreview.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbPreview.Name = "tsbPreview";
            this.tsbPreview.Size = new System.Drawing.Size(52, 25);
            this.tsbPreview.Text = "Preview";
            // 
            // grpResource
            // 
            this.grpResource.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpResource.Controls.Add(this.lblResourceName);
            this.grpResource.Controls.Add(this.txtResourceName);
            this.grpResource.Controls.Add(this.lblTargetGame);
            this.grpResource.Controls.Add(this.cboTargetGame);
            this.grpResource.Controls.Add(this.lblConversationType);
            this.grpResource.Controls.Add(this.cboConversationType);
            this.grpResource.Location = new System.Drawing.Point(12, 103);
            this.grpResource.Name = "grpResource";
            this.grpResource.Size = new System.Drawing.Size(1184, 55);
            this.grpResource.TabIndex = 2;
            this.grpResource.TabStop = false;
            this.grpResource.Text = "Dialogue Resource";
            // 
            // lblResourceName
            // 
            this.lblResourceName.AutoSize = true;
            this.lblResourceName.Location = new System.Drawing.Point(12, 25);
            this.lblResourceName.Name = "lblResourceName";
            this.lblResourceName.Size = new System.Drawing.Size(56, 13);
            this.lblResourceName.TabIndex = 0;
            this.lblResourceName.Text = "Resource:";
            // 
            // txtResourceName
            // 
            this.txtResourceName.BackColor = System.Drawing.Color.White;
            this.txtResourceName.Location = new System.Drawing.Point(78, 22);
            this.txtResourceName.Name = "txtResourceName";
            this.txtResourceName.ReadOnly = true;
            this.txtResourceName.Size = new System.Drawing.Size(270, 20);
            this.txtResourceName.TabIndex = 0;
            // 
            // lblTargetGame
            // 
            this.lblTargetGame.AutoSize = true;
            this.lblTargetGame.Location = new System.Drawing.Point(364, 25);
            this.lblTargetGame.Name = "lblTargetGame";
            this.lblTargetGame.Size = new System.Drawing.Size(38, 13);
            this.lblTargetGame.TabIndex = 1;
            this.lblTargetGame.Text = "Game:";
            // 
            // cboTargetGame
            // 
            this.cboTargetGame.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTargetGame.FormattingEnabled = true;
            this.cboTargetGame.Items.AddRange(new object[] {
            "Automatic / Unspecified",
            "Knights of the Old Republic",
            "Knights of the Old Republic II"});
            this.cboTargetGame.Location = new System.Drawing.Point(412, 21);
            this.cboTargetGame.Name = "cboTargetGame";
            this.cboTargetGame.Size = new System.Drawing.Size(320, 21);
            this.cboTargetGame.TabIndex = 1;
            // 
            // lblConversationType
            // 
            this.lblConversationType.AutoSize = true;
            this.lblConversationType.Location = new System.Drawing.Point(748, 25);
            this.lblConversationType.Name = "lblConversationType";
            this.lblConversationType.Size = new System.Drawing.Size(72, 13);
            this.lblConversationType.TabIndex = 2;
            this.lblConversationType.Text = "Conversation:";
            // 
            // cboConversationType
            // 
            this.cboConversationType.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboConversationType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboConversationType.FormattingEnabled = true;
            this.cboConversationType.Items.AddRange(new object[] {
            "Automatic / Unspecified",
            "Cinematic",
            "Computer"});
            this.cboConversationType.Location = new System.Drawing.Point(834, 21);
            this.cboConversationType.Name = "cboConversationType";
            this.cboConversationType.Size = new System.Drawing.Size(336, 21);
            this.cboConversationType.TabIndex = 2;
            // 
            // spcMain
            // 
            this.spcMain.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.spcMain.Location = new System.Drawing.Point(12, 168);
            this.spcMain.Name = "spcMain";
            this.spcMain.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // spcMain.Panel1
            // 
            this.spcMain.Panel1.Controls.Add(this.spcWorkspace);
            this.spcMain.Panel1MinSize = 280;
            // 
            // spcMain.Panel2
            // 
            this.spcMain.Panel2.Controls.Add(this.tabDiagnostics);
            this.spcMain.Panel2MinSize = 70;
            this.spcMain.Size = new System.Drawing.Size(1184, 698);
            this.spcMain.SplitterDistance = 536;
            this.spcMain.SplitterWidth = 6;
            this.spcMain.TabIndex = 3;
            // 
            // spcWorkspace
            // 
            this.spcWorkspace.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spcWorkspace.Location = new System.Drawing.Point(0, 0);
            this.spcWorkspace.Name = "spcWorkspace";
            // 
            // spcWorkspace.Panel1
            // 
            this.spcWorkspace.Panel1.Controls.Add(this.tvwDialogue);
            this.spcWorkspace.Panel1.Controls.Add(this.pnlHierarchyLegend);
            this.spcWorkspace.Panel1.Controls.Add(this.pnlHierarchyFilter);
            this.spcWorkspace.Panel1.Controls.Add(this.tlsHierarchy);
            this.spcWorkspace.Panel1.Controls.Add(this.lblHierarchy);
            this.spcWorkspace.Panel1MinSize = 220;
            // 
            // spcWorkspace.Panel2
            // 
            this.spcWorkspace.Panel2.Controls.Add(this.tabInspector);
            this.spcWorkspace.Panel2.Controls.Add(this.lblInspector);
            this.spcWorkspace.Panel2MinSize = 500;
            this.spcWorkspace.Size = new System.Drawing.Size(1184, 536);
            this.spcWorkspace.SplitterDistance = 414;
            this.spcWorkspace.SplitterWidth = 6;
            this.spcWorkspace.TabIndex = 0;
            // 
            // tvwDialogue
            // 
            this.tvwDialogue.AllowDrop = true;
            this.tvwDialogue.ContextMenuStrip = this.cmsDialogue;
            this.tvwDialogue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tvwDialogue.HideSelection = false;
            this.tvwDialogue.Location = new System.Drawing.Point(0, 79);
            this.tvwDialogue.Name = "tvwDialogue";
            this.tvwDialogue.ShowNodeToolTips = true;
            this.tvwDialogue.Size = new System.Drawing.Size(414, 429);
            this.tvwDialogue.TabIndex = 2;
            // 
            // cmsDialogue
            // 
            this.cmsDialogue.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuNodeAddEntry,
            this.mnuNodeAddReply,
            this.mnuNodeAddLink,
            this.mnuNodeSeparator1,
            this.mnuNodeDuplicate,
            this.mnuNodeDelete,
            this.mnuNodeSeparator2,
            this.mnuNodeCut,
            this.mnuNodeCopy,
            this.mnuNodePaste,
            this.mnuNodePasteAsLink,
            this.mnuNodeSeparator3,
            this.mnuNodeMoveUp,
            this.mnuNodeMoveDown,
            this.mnuNodeGoToTarget,
            this.mnuNodeSeparator4,
            this.mnuNodeExpand,
            this.mnuNodeCollapse,
            this.mnuNodeProperties});
            this.cmsDialogue.Name = "cmsDialogue";
            this.cmsDialogue.Size = new System.Drawing.Size(175, 358);
            // 
            // mnuNodeAddEntry
            // 
            this.mnuNodeAddEntry.Name = "mnuNodeAddEntry";
            this.mnuNodeAddEntry.Size = new System.Drawing.Size(174, 22);
            this.mnuNodeAddEntry.Text = "Add NPC Entry";
            // 
            // mnuNodeAddReply
            // 
            this.mnuNodeAddReply.Name = "mnuNodeAddReply";
            this.mnuNodeAddReply.Size = new System.Drawing.Size(174, 22);
            this.mnuNodeAddReply.Text = "Add Player Reply";
            // 
            // mnuNodeAddLink
            // 
            this.mnuNodeAddLink.Name = "mnuNodeAddLink";
            this.mnuNodeAddLink.Size = new System.Drawing.Size(174, 22);
            this.mnuNodeAddLink.Text = "Add Link...";
            // 
            // mnuNodeSeparator1
            // 
            this.mnuNodeSeparator1.Name = "mnuNodeSeparator1";
            this.mnuNodeSeparator1.Size = new System.Drawing.Size(171, 6);
            // 
            // mnuNodeDuplicate
            // 
            this.mnuNodeDuplicate.Name = "mnuNodeDuplicate";
            this.mnuNodeDuplicate.Size = new System.Drawing.Size(174, 22);
            this.mnuNodeDuplicate.Text = "Duplicate Node";
            // 
            // mnuNodeDelete
            // 
            this.mnuNodeDelete.Name = "mnuNodeDelete";
            this.mnuNodeDelete.Size = new System.Drawing.Size(174, 22);
            this.mnuNodeDelete.Text = "Delete Node / Link";
            // 
            // mnuNodeSeparator2
            // 
            this.mnuNodeSeparator2.Name = "mnuNodeSeparator2";
            this.mnuNodeSeparator2.Size = new System.Drawing.Size(171, 6);
            // 
            // mnuNodeCut
            // 
            this.mnuNodeCut.Name = "mnuNodeCut";
            this.mnuNodeCut.Size = new System.Drawing.Size(174, 22);
            this.mnuNodeCut.Text = "Cut";
            // 
            // mnuNodeCopy
            // 
            this.mnuNodeCopy.Name = "mnuNodeCopy";
            this.mnuNodeCopy.Size = new System.Drawing.Size(174, 22);
            this.mnuNodeCopy.Text = "Copy";
            // 
            // mnuNodePaste
            // 
            this.mnuNodePaste.Name = "mnuNodePaste";
            this.mnuNodePaste.Size = new System.Drawing.Size(174, 22);
            this.mnuNodePaste.Text = "Paste";
            // 
            // mnuNodePasteAsLink
            // 
            this.mnuNodePasteAsLink.Name = "mnuNodePasteAsLink";
            this.mnuNodePasteAsLink.Size = new System.Drawing.Size(174, 22);
            this.mnuNodePasteAsLink.Text = "Paste as Link";
            // 
            // mnuNodeSeparator3
            // 
            this.mnuNodeSeparator3.Name = "mnuNodeSeparator3";
            this.mnuNodeSeparator3.Size = new System.Drawing.Size(171, 6);
            // 
            // mnuNodeMoveUp
            // 
            this.mnuNodeMoveUp.Name = "mnuNodeMoveUp";
            this.mnuNodeMoveUp.Size = new System.Drawing.Size(174, 22);
            this.mnuNodeMoveUp.Text = "Move Up";
            // 
            // mnuNodeMoveDown
            // 
            this.mnuNodeMoveDown.Name = "mnuNodeMoveDown";
            this.mnuNodeMoveDown.Size = new System.Drawing.Size(174, 22);
            this.mnuNodeMoveDown.Text = "Move Down";
            // 
            // mnuNodeGoToTarget
            // 
            this.mnuNodeGoToTarget.Name = "mnuNodeGoToTarget";
            this.mnuNodeGoToTarget.Size = new System.Drawing.Size(174, 22);
            this.mnuNodeGoToTarget.Text = "Go To Linked Node";
            // 
            // mnuNodeSeparator4
            // 
            this.mnuNodeSeparator4.Name = "mnuNodeSeparator4";
            this.mnuNodeSeparator4.Size = new System.Drawing.Size(171, 6);
            // 
            // mnuNodeExpand
            // 
            this.mnuNodeExpand.Name = "mnuNodeExpand";
            this.mnuNodeExpand.Size = new System.Drawing.Size(174, 22);
            this.mnuNodeExpand.Text = "Expand Branch";
            // 
            // mnuNodeCollapse
            // 
            this.mnuNodeCollapse.Name = "mnuNodeCollapse";
            this.mnuNodeCollapse.Size = new System.Drawing.Size(174, 22);
            this.mnuNodeCollapse.Text = "Collapse Branch";
            // 
            // mnuNodeProperties
            // 
            this.mnuNodeProperties.Name = "mnuNodeProperties";
            this.mnuNodeProperties.Size = new System.Drawing.Size(174, 22);
            this.mnuNodeProperties.Text = "Properties";
            // 
            // pnlHierarchyLegend
            // 
            this.pnlHierarchyLegend.AutoScroll = true;
            this.pnlHierarchyLegend.Controls.Add(this.lblEntryLegend);
            this.pnlHierarchyLegend.Controls.Add(this.lblReplyLegend);
            this.pnlHierarchyLegend.Controls.Add(this.lblLinkLegend);
            this.pnlHierarchyLegend.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlHierarchyLegend.Location = new System.Drawing.Point(0, 508);
            this.pnlHierarchyLegend.Name = "pnlHierarchyLegend";
            this.pnlHierarchyLegend.Size = new System.Drawing.Size(414, 28);
            this.pnlHierarchyLegend.TabIndex = 3;
            // 
            // lblEntryLegend
            // 
            this.lblEntryLegend.AutoSize = true;
            this.lblEntryLegend.ForeColor = System.Drawing.Color.Firebrick;
            this.lblEntryLegend.Location = new System.Drawing.Point(8, 7);
            this.lblEntryLegend.Name = "lblEntryLegend";
            this.lblEntryLegend.Size = new System.Drawing.Size(56, 13);
            this.lblEntryLegend.TabIndex = 0;
            this.lblEntryLegend.Text = "NPC Entry";
            // 
            // lblReplyLegend
            // 
            this.lblReplyLegend.AutoSize = true;
            this.lblReplyLegend.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblReplyLegend.Location = new System.Drawing.Point(110, 7);
            this.lblReplyLegend.Name = "lblReplyLegend";
            this.lblReplyLegend.Size = new System.Drawing.Size(66, 13);
            this.lblReplyLegend.TabIndex = 1;
            this.lblReplyLegend.Text = "Player Reply";
            // 
            // lblLinkLegend
            // 
            this.lblLinkLegend.AutoSize = true;
            this.lblLinkLegend.ForeColor = System.Drawing.Color.DimGray;
            this.lblLinkLegend.Location = new System.Drawing.Point(220, 7);
            this.lblLinkLegend.Name = "lblLinkLegend";
            this.lblLinkLegend.Size = new System.Drawing.Size(68, 13);
            this.lblLinkLegend.TabIndex = 2;
            this.lblLinkLegend.Text = "Linked Node";
            // 
            // pnlHierarchyFilter
            // 
            this.pnlHierarchyFilter.Controls.Add(this.lblHierarchyFilter);
            this.pnlHierarchyFilter.Controls.Add(this.txtHierarchyFilter);
            this.pnlHierarchyFilter.Controls.Add(this.btnClearFilter);
            this.pnlHierarchyFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHierarchyFilter.Location = new System.Drawing.Point(0, 49);
            this.pnlHierarchyFilter.Name = "pnlHierarchyFilter";
            this.pnlHierarchyFilter.Size = new System.Drawing.Size(414, 30);
            this.pnlHierarchyFilter.TabIndex = 1;
            // 
            // lblHierarchyFilter
            // 
            this.lblHierarchyFilter.AutoSize = true;
            this.lblHierarchyFilter.Location = new System.Drawing.Point(4, 9);
            this.lblHierarchyFilter.Name = "lblHierarchyFilter";
            this.lblHierarchyFilter.Size = new System.Drawing.Size(32, 13);
            this.lblHierarchyFilter.TabIndex = 0;
            this.lblHierarchyFilter.Text = "Filter:";
            // 
            // txtHierarchyFilter
            // 
            this.txtHierarchyFilter.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtHierarchyFilter.Location = new System.Drawing.Point(42, 5);
            this.txtHierarchyFilter.Name = "txtHierarchyFilter";
            this.txtHierarchyFilter.Size = new System.Drawing.Size(302, 20);
            this.txtHierarchyFilter.TabIndex = 0;
            // 
            // btnClearFilter
            // 
            this.btnClearFilter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClearFilter.Location = new System.Drawing.Point(350, 3);
            this.btnClearFilter.Name = "btnClearFilter";
            this.btnClearFilter.Size = new System.Drawing.Size(60, 24);
            this.btnClearFilter.TabIndex = 1;
            this.btnClearFilter.Text = "Clear";
            this.btnClearFilter.UseVisualStyleBackColor = true;
            // 
            // tlsHierarchy
            // 
            this.tlsHierarchy.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsHierarchy.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbExpandAll,
            this.tsbCollapseAll,
            this.tsbMoveUp,
            this.tsbMoveDown});
            this.tlsHierarchy.Location = new System.Drawing.Point(0, 24);
            this.tlsHierarchy.Name = "tlsHierarchy";
            this.tlsHierarchy.Size = new System.Drawing.Size(414, 25);
            this.tlsHierarchy.TabIndex = 0;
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
            // tsbMoveUp
            // 
            this.tsbMoveUp.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbMoveUp.Name = "tsbMoveUp";
            this.tsbMoveUp.Size = new System.Drawing.Size(59, 22);
            this.tsbMoveUp.Text = "Move Up";
            // 
            // tsbMoveDown
            // 
            this.tsbMoveDown.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbMoveDown.Name = "tsbMoveDown";
            this.tsbMoveDown.Size = new System.Drawing.Size(75, 22);
            this.tsbMoveDown.Text = "Move Down";
            // 
            // lblHierarchy
            // 
            this.lblHierarchy.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblHierarchy.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHierarchy.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblHierarchy.Location = new System.Drawing.Point(0, 0);
            this.lblHierarchy.Name = "lblHierarchy";
            this.lblHierarchy.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lblHierarchy.Size = new System.Drawing.Size(414, 24);
            this.lblHierarchy.TabIndex = 4;
            this.lblHierarchy.Text = "Dialogue Hierarchy";
            this.lblHierarchy.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tabInspector
            // 
            this.tabInspector.Controls.Add(this.tpgText);
            this.tabInspector.Controls.Add(this.tpgScripts);
            this.tabInspector.Controls.Add(this.tpgConditions);
            this.tabInspector.Controls.Add(this.tpgAudio);
            this.tabInspector.Controls.Add(this.tpgAnimations);
            this.tabInspector.Controls.Add(this.tpgCamera);
            this.tabInspector.Controls.Add(this.tpgProperties);
            this.tabInspector.Controls.Add(this.tpgComments);
            this.tabInspector.Controls.Add(this.tpgConversation);
            this.tabInspector.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabInspector.Location = new System.Drawing.Point(0, 24);
            this.tabInspector.Name = "tabInspector";
            this.tabInspector.SelectedIndex = 0;
            this.tabInspector.Size = new System.Drawing.Size(764, 512);
            this.tabInspector.TabIndex = 0;
            // 
            // tpgText
            // 
            this.tpgText.Controls.Add(this.grpDialogueText);
            this.tpgText.Controls.Add(this.pnlTextActions);
            this.tpgText.Controls.Add(this.pnlNodeInformation);
            this.tpgText.Location = new System.Drawing.Point(4, 22);
            this.tpgText.Name = "tpgText";
            this.tpgText.Padding = new System.Windows.Forms.Padding(6);
            this.tpgText.Size = new System.Drawing.Size(756, 486);
            this.tpgText.TabIndex = 0;
            this.tpgText.Text = "Text";
            this.tpgText.UseVisualStyleBackColor = true;
            // 
            // grpDialogueText
            // 
            this.grpDialogueText.Controls.Add(this.rtbDialogueText);
            this.grpDialogueText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpDialogueText.Location = new System.Drawing.Point(6, 100);
            this.grpDialogueText.Name = "grpDialogueText";
            this.grpDialogueText.Padding = new System.Windows.Forms.Padding(6);
            this.grpDialogueText.Size = new System.Drawing.Size(744, 322);
            this.grpDialogueText.TabIndex = 1;
            this.grpDialogueText.TabStop = false;
            this.grpDialogueText.Text = "Dialogue Text";
            // 
            // rtbDialogueText
            // 
            this.rtbDialogueText.AcceptsTab = true;
            this.rtbDialogueText.BackColor = System.Drawing.Color.White;
            this.rtbDialogueText.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.rtbDialogueText.DetectUrls = false;
            this.rtbDialogueText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbDialogueText.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rtbDialogueText.Location = new System.Drawing.Point(6, 19);
            this.rtbDialogueText.Name = "rtbDialogueText";
            this.rtbDialogueText.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.rtbDialogueText.Size = new System.Drawing.Size(732, 297);
            this.rtbDialogueText.TabIndex = 0;
            this.rtbDialogueText.Text = "";
            // 
            // pnlTextActions
            // 
            this.pnlTextActions.AutoScroll = true;
            this.pnlTextActions.Controls.Add(this.lblCharacterCount);
            this.pnlTextActions.Controls.Add(this.btnResolveTLK);
            this.pnlTextActions.Controls.Add(this.btnLocalisedStrings);
            this.pnlTextActions.Controls.Add(this.btnApplyText);
            this.pnlTextActions.Controls.Add(this.btnRevertText);
            this.pnlTextActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlTextActions.Location = new System.Drawing.Point(6, 422);
            this.pnlTextActions.Name = "pnlTextActions";
            this.pnlTextActions.Size = new System.Drawing.Size(744, 58);
            this.pnlTextActions.TabIndex = 2;
            // 
            // lblCharacterCount
            // 
            this.lblCharacterCount.AutoSize = true;
            this.lblCharacterCount.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblCharacterCount.Location = new System.Drawing.Point(6, 5);
            this.lblCharacterCount.Name = "lblCharacterCount";
            this.lblCharacterCount.Size = new System.Drawing.Size(70, 13);
            this.lblCharacterCount.TabIndex = 0;
            this.lblCharacterCount.Text = "Characters: 0";
            // 
            // btnResolveTLK
            // 
            this.btnResolveTLK.Location = new System.Drawing.Point(6, 24);
            this.btnResolveTLK.Name = "btnResolveTLK";
            this.btnResolveTLK.Size = new System.Drawing.Size(110, 27);
            this.btnResolveTLK.TabIndex = 0;
            this.btnResolveTLK.Text = "Resolve TLK";
            this.btnResolveTLK.UseVisualStyleBackColor = true;
            // 
            // btnLocalisedStrings
            // 
            this.btnLocalisedStrings.Location = new System.Drawing.Point(122, 24);
            this.btnLocalisedStrings.Name = "btnLocalisedStrings";
            this.btnLocalisedStrings.Size = new System.Drawing.Size(130, 27);
            this.btnLocalisedStrings.TabIndex = 1;
            this.btnLocalisedStrings.Text = "Localised Strings...";
            this.btnLocalisedStrings.UseVisualStyleBackColor = true;
            // 
            // btnApplyText
            // 
            this.btnApplyText.Location = new System.Drawing.Point(258, 24);
            this.btnApplyText.Name = "btnApplyText";
            this.btnApplyText.Size = new System.Drawing.Size(120, 27);
            this.btnApplyText.TabIndex = 2;
            this.btnApplyText.Text = "Apply Changes";
            this.btnApplyText.UseVisualStyleBackColor = true;
            // 
            // btnRevertText
            // 
            this.btnRevertText.Location = new System.Drawing.Point(384, 24);
            this.btnRevertText.Name = "btnRevertText";
            this.btnRevertText.Size = new System.Drawing.Size(100, 27);
            this.btnRevertText.TabIndex = 3;
            this.btnRevertText.Text = "Revert";
            this.btnRevertText.UseVisualStyleBackColor = true;
            // 
            // pnlNodeInformation
            // 
            this.pnlNodeInformation.AutoScroll = true;
            this.pnlNodeInformation.Controls.Add(this.lblNodeIndex);
            this.pnlNodeInformation.Controls.Add(this.txtNodeIndex);
            this.pnlNodeInformation.Controls.Add(this.lblNodeType);
            this.pnlNodeInformation.Controls.Add(this.txtNodeType);
            this.pnlNodeInformation.Controls.Add(this.lblSpeaker);
            this.pnlNodeInformation.Controls.Add(this.txtSpeaker);
            this.pnlNodeInformation.Controls.Add(this.lblListener);
            this.pnlNodeInformation.Controls.Add(this.txtListener);
            this.pnlNodeInformation.Controls.Add(this.lblStringRef);
            this.pnlNodeInformation.Controls.Add(this.txtStringRef);
            this.pnlNodeInformation.Controls.Add(this.lblLanguage);
            this.pnlNodeInformation.Controls.Add(this.cboLanguage);
            this.pnlNodeInformation.Controls.Add(this.lblGender);
            this.pnlNodeInformation.Controls.Add(this.cboGender);
            this.pnlNodeInformation.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlNodeInformation.Location = new System.Drawing.Point(6, 6);
            this.pnlNodeInformation.Name = "pnlNodeInformation";
            this.pnlNodeInformation.Size = new System.Drawing.Size(744, 94);
            this.pnlNodeInformation.TabIndex = 0;
            // 
            // lblNodeIndex
            // 
            this.lblNodeIndex.AutoSize = true;
            this.lblNodeIndex.Location = new System.Drawing.Point(4, 9);
            this.lblNodeIndex.Name = "lblNodeIndex";
            this.lblNodeIndex.Size = new System.Drawing.Size(65, 13);
            this.lblNodeIndex.TabIndex = 0;
            this.lblNodeIndex.Text = "Node Index:";
            // 
            // txtNodeIndex
            // 
            this.txtNodeIndex.BackColor = System.Drawing.Color.White;
            this.txtNodeIndex.Location = new System.Drawing.Point(84, 6);
            this.txtNodeIndex.Name = "txtNodeIndex";
            this.txtNodeIndex.ReadOnly = true;
            this.txtNodeIndex.Size = new System.Drawing.Size(100, 20);
            this.txtNodeIndex.TabIndex = 0;
            // 
            // lblNodeType
            // 
            this.lblNodeType.AutoSize = true;
            this.lblNodeType.Location = new System.Drawing.Point(208, 9);
            this.lblNodeType.Name = "lblNodeType";
            this.lblNodeType.Size = new System.Drawing.Size(63, 13);
            this.lblNodeType.TabIndex = 1;
            this.lblNodeType.Text = "Node Type:";
            // 
            // txtNodeType
            // 
            this.txtNodeType.BackColor = System.Drawing.Color.White;
            this.txtNodeType.Location = new System.Drawing.Point(284, 6);
            this.txtNodeType.Name = "txtNodeType";
            this.txtNodeType.ReadOnly = true;
            this.txtNodeType.Size = new System.Drawing.Size(190, 20);
            this.txtNodeType.TabIndex = 1;
            // 
            // lblSpeaker
            // 
            this.lblSpeaker.AutoSize = true;
            this.lblSpeaker.Location = new System.Drawing.Point(4, 37);
            this.lblSpeaker.Name = "lblSpeaker";
            this.lblSpeaker.Size = new System.Drawing.Size(50, 13);
            this.lblSpeaker.TabIndex = 2;
            this.lblSpeaker.Text = "Speaker:";
            // 
            // txtSpeaker
            // 
            this.txtSpeaker.Location = new System.Drawing.Point(84, 34);
            this.txtSpeaker.Name = "txtSpeaker";
            this.txtSpeaker.Size = new System.Drawing.Size(280, 20);
            this.txtSpeaker.TabIndex = 2;
            this.ttpEditor.SetToolTip(this.txtSpeaker, "The speaker tag associated with this dialogue node.");
            // 
            // lblListener
            // 
            this.lblListener.AutoSize = true;
            this.lblListener.Location = new System.Drawing.Point(380, 37);
            this.lblListener.Name = "lblListener";
            this.lblListener.Size = new System.Drawing.Size(47, 13);
            this.lblListener.TabIndex = 3;
            this.lblListener.Text = "Listener:";
            // 
            // txtListener
            // 
            this.txtListener.Location = new System.Drawing.Point(444, 34);
            this.txtListener.Name = "txtListener";
            this.txtListener.Size = new System.Drawing.Size(280, 20);
            this.txtListener.TabIndex = 3;
            this.ttpEditor.SetToolTip(this.txtListener, "The listener tag associated with this dialogue node.");
            // 
            // lblStringRef
            // 
            this.lblStringRef.AutoSize = true;
            this.lblStringRef.Location = new System.Drawing.Point(4, 65);
            this.lblStringRef.Name = "lblStringRef";
            this.lblStringRef.Size = new System.Drawing.Size(57, 13);
            this.lblStringRef.TabIndex = 4;
            this.lblStringRef.Text = "String Ref:";
            // 
            // txtStringRef
            // 
            this.txtStringRef.Location = new System.Drawing.Point(84, 62);
            this.txtStringRef.Name = "txtStringRef";
            this.txtStringRef.Size = new System.Drawing.Size(100, 20);
            this.txtStringRef.TabIndex = 4;
            this.ttpEditor.SetToolTip(this.txtStringRef, "Talk table string reference. A value of -1 represents no external string referenc" +
        "e.");
            // 
            // lblLanguage
            // 
            this.lblLanguage.AutoSize = true;
            this.lblLanguage.Location = new System.Drawing.Point(208, 65);
            this.lblLanguage.Name = "lblLanguage";
            this.lblLanguage.Size = new System.Drawing.Size(58, 13);
            this.lblLanguage.TabIndex = 5;
            this.lblLanguage.Text = "Language:";
            // 
            // cboLanguage
            // 
            this.cboLanguage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLanguage.FormattingEnabled = true;
            this.cboLanguage.Items.AddRange(new object[] {
            "English",
            "French",
            "German",
            "Italian",
            "Spanish",
            "Polish",
            "Korean",
            "Chinese (Traditional)",
            "Chinese (Simplified)",
            "Japanese"});
            this.cboLanguage.Location = new System.Drawing.Point(284, 61);
            this.cboLanguage.Name = "cboLanguage";
            this.cboLanguage.Size = new System.Drawing.Size(190, 21);
            this.cboLanguage.TabIndex = 5;
            // 
            // lblGender
            // 
            this.lblGender.AutoSize = true;
            this.lblGender.Location = new System.Drawing.Point(490, 65);
            this.lblGender.Name = "lblGender";
            this.lblGender.Size = new System.Drawing.Size(45, 13);
            this.lblGender.TabIndex = 6;
            this.lblGender.Text = "Gender:";
            // 
            // cboGender
            // 
            this.cboGender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboGender.FormattingEnabled = true;
            this.cboGender.Items.AddRange(new object[] {
            "Male",
            "Female"});
            this.cboGender.Location = new System.Drawing.Point(550, 61);
            this.cboGender.Name = "cboGender";
            this.cboGender.Size = new System.Drawing.Size(174, 21);
            this.cboGender.TabIndex = 6;
            // 
            // tpgScripts
            // 
            this.tpgScripts.AutoScroll = true;
            this.tpgScripts.Controls.Add(this.grpScript1);
            this.tpgScripts.Controls.Add(this.grpScript2);
            this.tpgScripts.Location = new System.Drawing.Point(4, 22);
            this.tpgScripts.Name = "tpgScripts";
            this.tpgScripts.Padding = new System.Windows.Forms.Padding(6);
            this.tpgScripts.Size = new System.Drawing.Size(756, 486);
            this.tpgScripts.TabIndex = 1;
            this.tpgScripts.Text = "Scripts";
            this.tpgScripts.UseVisualStyleBackColor = true;
            // 
            // grpScript1
            // 
            this.grpScript1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpScript1.Controls.Add(this.lblScript1);
            this.grpScript1.Controls.Add(this.txtScript1);
            this.grpScript1.Controls.Add(this.btnBrowseScript1);
            this.grpScript1.Controls.Add(this.prgScript1Parameters);
            this.grpScript1.Location = new System.Drawing.Point(8, 8);
            this.grpScript1.Name = "grpScript1";
            this.grpScript1.Size = new System.Drawing.Size(1342, 154);
            this.grpScript1.TabIndex = 0;
            this.grpScript1.TabStop = false;
            this.grpScript1.Text = "Primary Action Script";
            // 
            // lblScript1
            // 
            this.lblScript1.AutoSize = true;
            this.lblScript1.Location = new System.Drawing.Point(10, 24);
            this.lblScript1.Name = "lblScript1";
            this.lblScript1.Size = new System.Drawing.Size(37, 13);
            this.lblScript1.TabIndex = 0;
            this.lblScript1.Text = "Script:";
            // 
            // txtScript1
            // 
            this.txtScript1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtScript1.Location = new System.Drawing.Point(70, 21);
            this.txtScript1.Name = "txtScript1";
            this.txtScript1.Size = new System.Drawing.Size(1162, 20);
            this.txtScript1.TabIndex = 0;
            this.ttpEditor.SetToolTip(this.txtScript1, "Primary action script resource reference.");
            // 
            // btnBrowseScript1
            // 
            this.btnBrowseScript1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBrowseScript1.Location = new System.Drawing.Point(1238, 19);
            this.btnBrowseScript1.Name = "btnBrowseScript1";
            this.btnBrowseScript1.Size = new System.Drawing.Size(94, 24);
            this.btnBrowseScript1.TabIndex = 1;
            this.btnBrowseScript1.Text = "Browse...";
            this.btnBrowseScript1.UseVisualStyleBackColor = true;
            // 
            // prgScript1Parameters
            // 
            this.prgScript1Parameters.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.prgScript1Parameters.HelpVisible = false;
            this.prgScript1Parameters.Location = new System.Drawing.Point(10, 49);
            this.prgScript1Parameters.Name = "prgScript1Parameters";
            this.prgScript1Parameters.Size = new System.Drawing.Size(1322, 95);
            this.prgScript1Parameters.TabIndex = 2;
            this.prgScript1Parameters.ToolbarVisible = false;
            // 
            // grpScript2
            // 
            this.grpScript2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpScript2.Controls.Add(this.lblScript2);
            this.grpScript2.Controls.Add(this.txtScript2);
            this.grpScript2.Controls.Add(this.btnBrowseScript2);
            this.grpScript2.Controls.Add(this.prgScript2Parameters);
            this.grpScript2.Location = new System.Drawing.Point(8, 170);
            this.grpScript2.Name = "grpScript2";
            this.grpScript2.Size = new System.Drawing.Size(1342, 154);
            this.grpScript2.TabIndex = 1;
            this.grpScript2.TabStop = false;
            this.grpScript2.Text = "Secondary Action Script (KOTOR II)";
            // 
            // lblScript2
            // 
            this.lblScript2.AutoSize = true;
            this.lblScript2.Location = new System.Drawing.Point(10, 24);
            this.lblScript2.Name = "lblScript2";
            this.lblScript2.Size = new System.Drawing.Size(37, 13);
            this.lblScript2.TabIndex = 0;
            this.lblScript2.Text = "Script:";
            // 
            // txtScript2
            // 
            this.txtScript2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtScript2.Location = new System.Drawing.Point(70, 21);
            this.txtScript2.Name = "txtScript2";
            this.txtScript2.Size = new System.Drawing.Size(1162, 20);
            this.txtScript2.TabIndex = 0;
            this.ttpEditor.SetToolTip(this.txtScript2, "Secondary action script resource reference for KOTOR II.");
            // 
            // btnBrowseScript2
            // 
            this.btnBrowseScript2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBrowseScript2.Location = new System.Drawing.Point(1238, 19);
            this.btnBrowseScript2.Name = "btnBrowseScript2";
            this.btnBrowseScript2.Size = new System.Drawing.Size(94, 24);
            this.btnBrowseScript2.TabIndex = 1;
            this.btnBrowseScript2.Text = "Browse...";
            this.btnBrowseScript2.UseVisualStyleBackColor = true;
            // 
            // prgScript2Parameters
            // 
            this.prgScript2Parameters.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.prgScript2Parameters.HelpVisible = false;
            this.prgScript2Parameters.Location = new System.Drawing.Point(10, 49);
            this.prgScript2Parameters.Name = "prgScript2Parameters";
            this.prgScript2Parameters.Size = new System.Drawing.Size(1322, 95);
            this.prgScript2Parameters.TabIndex = 2;
            this.prgScript2Parameters.ToolbarVisible = false;
            // 
            // tpgConditions
            // 
            this.tpgConditions.AutoScroll = true;
            this.tpgConditions.Controls.Add(this.grpLinkInformation);
            this.tpgConditions.Controls.Add(this.grpCondition1);
            this.tpgConditions.Controls.Add(this.grpCondition2);
            this.tpgConditions.Controls.Add(this.lblConditionOperator);
            this.tpgConditions.Controls.Add(this.cboConditionOperator);
            this.tpgConditions.Location = new System.Drawing.Point(4, 22);
            this.tpgConditions.Name = "tpgConditions";
            this.tpgConditions.Size = new System.Drawing.Size(756, 486);
            this.tpgConditions.TabIndex = 2;
            this.tpgConditions.Text = "Conditions";
            this.tpgConditions.UseVisualStyleBackColor = true;
            // 
            // grpLinkInformation
            // 
            this.grpLinkInformation.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpLinkInformation.Controls.Add(this.lblLinkIndex);
            this.grpLinkInformation.Controls.Add(this.txtLinkIndex);
            this.grpLinkInformation.Controls.Add(this.lblLinkTarget);
            this.grpLinkInformation.Controls.Add(this.txtLinkTarget);
            this.grpLinkInformation.Controls.Add(this.chkIsChildLink);
            this.grpLinkInformation.Controls.Add(this.btnGoToLinkTarget);
            this.grpLinkInformation.Location = new System.Drawing.Point(8, 8);
            this.grpLinkInformation.Name = "grpLinkInformation";
            this.grpLinkInformation.Size = new System.Drawing.Size(1325, 76);
            this.grpLinkInformation.TabIndex = 0;
            this.grpLinkInformation.TabStop = false;
            this.grpLinkInformation.Text = "Selected Dialogue Link";
            // 
            // lblLinkIndex
            // 
            this.lblLinkIndex.AutoSize = true;
            this.lblLinkIndex.Location = new System.Drawing.Point(10, 24);
            this.lblLinkIndex.Name = "lblLinkIndex";
            this.lblLinkIndex.Size = new System.Drawing.Size(59, 13);
            this.lblLinkIndex.TabIndex = 0;
            this.lblLinkIndex.Text = "Link Index:";
            // 
            // txtLinkIndex
            // 
            this.txtLinkIndex.Location = new System.Drawing.Point(80, 21);
            this.txtLinkIndex.Name = "txtLinkIndex";
            this.txtLinkIndex.ReadOnly = true;
            this.txtLinkIndex.Size = new System.Drawing.Size(80, 20);
            this.txtLinkIndex.TabIndex = 0;
            // 
            // lblLinkTarget
            // 
            this.lblLinkTarget.AutoSize = true;
            this.lblLinkTarget.Location = new System.Drawing.Point(176, 24);
            this.lblLinkTarget.Name = "lblLinkTarget";
            this.lblLinkTarget.Size = new System.Drawing.Size(70, 13);
            this.lblLinkTarget.TabIndex = 1;
            this.lblLinkTarget.Text = "Target Index:";
            // 
            // txtLinkTarget
            // 
            this.txtLinkTarget.Location = new System.Drawing.Point(254, 21);
            this.txtLinkTarget.Name = "txtLinkTarget";
            this.txtLinkTarget.Size = new System.Drawing.Size(100, 20);
            this.txtLinkTarget.TabIndex = 1;
            // 
            // chkIsChildLink
            // 
            this.chkIsChildLink.AutoSize = true;
            this.chkIsChildLink.Location = new System.Drawing.Point(10, 50);
            this.chkIsChildLink.Name = "chkIsChildLink";
            this.chkIsChildLink.Size = new System.Drawing.Size(72, 17);
            this.chkIsChildLink.TabIndex = 2;
            this.chkIsChildLink.Text = "Child Link";
            this.chkIsChildLink.UseVisualStyleBackColor = true;
            // 
            // btnGoToLinkTarget
            // 
            this.btnGoToLinkTarget.Location = new System.Drawing.Point(370, 19);
            this.btnGoToLinkTarget.Name = "btnGoToLinkTarget";
            this.btnGoToLinkTarget.Size = new System.Drawing.Size(112, 24);
            this.btnGoToLinkTarget.TabIndex = 3;
            this.btnGoToLinkTarget.Text = "Go To Target";
            this.btnGoToLinkTarget.UseVisualStyleBackColor = true;
            // 
            // grpCondition1
            // 
            this.grpCondition1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpCondition1.Controls.Add(this.lblCondition1);
            this.grpCondition1.Controls.Add(this.txtCondition1);
            this.grpCondition1.Controls.Add(this.btnBrowseCondition1);
            this.grpCondition1.Controls.Add(this.chkNegateCondition1);
            this.grpCondition1.Controls.Add(this.prgCondition1Parameters);
            this.grpCondition1.Location = new System.Drawing.Point(8, 92);
            this.grpCondition1.Name = "grpCondition1";
            this.grpCondition1.Size = new System.Drawing.Size(1325, 150);
            this.grpCondition1.TabIndex = 1;
            this.grpCondition1.TabStop = false;
            this.grpCondition1.Text = "Primary Conditional Script";
            // 
            // lblCondition1
            // 
            this.lblCondition1.AutoSize = true;
            this.lblCondition1.Location = new System.Drawing.Point(10, 24);
            this.lblCondition1.Name = "lblCondition1";
            this.lblCondition1.Size = new System.Drawing.Size(37, 13);
            this.lblCondition1.TabIndex = 0;
            this.lblCondition1.Text = "Script:";
            // 
            // txtCondition1
            // 
            this.txtCondition1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCondition1.Location = new System.Drawing.Point(70, 21);
            this.txtCondition1.Name = "txtCondition1";
            this.txtCondition1.Size = new System.Drawing.Size(1145, 20);
            this.txtCondition1.TabIndex = 0;
            this.ttpEditor.SetToolTip(this.txtCondition1, "Conditional script associated with the selected dialogue link.");
            // 
            // btnBrowseCondition1
            // 
            this.btnBrowseCondition1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBrowseCondition1.Location = new System.Drawing.Point(1221, 19);
            this.btnBrowseCondition1.Name = "btnBrowseCondition1";
            this.btnBrowseCondition1.Size = new System.Drawing.Size(94, 24);
            this.btnBrowseCondition1.TabIndex = 1;
            this.btnBrowseCondition1.Text = "Browse...";
            this.btnBrowseCondition1.UseVisualStyleBackColor = true;
            // 
            // chkNegateCondition1
            // 
            this.chkNegateCondition1.AutoSize = true;
            this.chkNegateCondition1.Location = new System.Drawing.Point(10, 48);
            this.chkNegateCondition1.Name = "chkNegateCondition1";
            this.chkNegateCondition1.Size = new System.Drawing.Size(150, 17);
            this.chkNegateCondition1.TabIndex = 2;
            this.chkNegateCondition1.Text = "Negate Result (KOTOR II)";
            this.chkNegateCondition1.UseVisualStyleBackColor = true;
            // 
            // prgCondition1Parameters
            // 
            this.prgCondition1Parameters.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.prgCondition1Parameters.HelpVisible = false;
            this.prgCondition1Parameters.Location = new System.Drawing.Point(10, 70);
            this.prgCondition1Parameters.Name = "prgCondition1Parameters";
            this.prgCondition1Parameters.Size = new System.Drawing.Size(1305, 70);
            this.prgCondition1Parameters.TabIndex = 3;
            this.prgCondition1Parameters.ToolbarVisible = false;
            // 
            // grpCondition2
            // 
            this.grpCondition2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpCondition2.Controls.Add(this.lblCondition2);
            this.grpCondition2.Controls.Add(this.txtCondition2);
            this.grpCondition2.Controls.Add(this.btnBrowseCondition2);
            this.grpCondition2.Controls.Add(this.chkNegateCondition2);
            this.grpCondition2.Controls.Add(this.prgCondition2Parameters);
            this.grpCondition2.Location = new System.Drawing.Point(8, 250);
            this.grpCondition2.Name = "grpCondition2";
            this.grpCondition2.Size = new System.Drawing.Size(1325, 150);
            this.grpCondition2.TabIndex = 2;
            this.grpCondition2.TabStop = false;
            this.grpCondition2.Text = "Secondary Conditional Script (KOTOR II)";
            // 
            // lblCondition2
            // 
            this.lblCondition2.AutoSize = true;
            this.lblCondition2.Location = new System.Drawing.Point(10, 24);
            this.lblCondition2.Name = "lblCondition2";
            this.lblCondition2.Size = new System.Drawing.Size(37, 13);
            this.lblCondition2.TabIndex = 0;
            this.lblCondition2.Text = "Script:";
            // 
            // txtCondition2
            // 
            this.txtCondition2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCondition2.Location = new System.Drawing.Point(70, 21);
            this.txtCondition2.Name = "txtCondition2";
            this.txtCondition2.Size = new System.Drawing.Size(1145, 20);
            this.txtCondition2.TabIndex = 0;
            this.ttpEditor.SetToolTip(this.txtCondition2, "Secondary conditional script for KOTOR II.");
            // 
            // btnBrowseCondition2
            // 
            this.btnBrowseCondition2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBrowseCondition2.Location = new System.Drawing.Point(1221, 19);
            this.btnBrowseCondition2.Name = "btnBrowseCondition2";
            this.btnBrowseCondition2.Size = new System.Drawing.Size(94, 24);
            this.btnBrowseCondition2.TabIndex = 1;
            this.btnBrowseCondition2.Text = "Browse...";
            this.btnBrowseCondition2.UseVisualStyleBackColor = true;
            // 
            // chkNegateCondition2
            // 
            this.chkNegateCondition2.AutoSize = true;
            this.chkNegateCondition2.Location = new System.Drawing.Point(10, 48);
            this.chkNegateCondition2.Name = "chkNegateCondition2";
            this.chkNegateCondition2.Size = new System.Drawing.Size(94, 17);
            this.chkNegateCondition2.TabIndex = 2;
            this.chkNegateCondition2.Text = "Negate Result";
            this.chkNegateCondition2.UseVisualStyleBackColor = true;
            // 
            // prgCondition2Parameters
            // 
            this.prgCondition2Parameters.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.prgCondition2Parameters.HelpVisible = false;
            this.prgCondition2Parameters.Location = new System.Drawing.Point(10, 70);
            this.prgCondition2Parameters.Name = "prgCondition2Parameters";
            this.prgCondition2Parameters.Size = new System.Drawing.Size(1305, 70);
            this.prgCondition2Parameters.TabIndex = 3;
            this.prgCondition2Parameters.ToolbarVisible = false;
            // 
            // lblConditionOperator
            // 
            this.lblConditionOperator.AutoSize = true;
            this.lblConditionOperator.Location = new System.Drawing.Point(18, 416);
            this.lblConditionOperator.Name = "lblConditionOperator";
            this.lblConditionOperator.Size = new System.Drawing.Size(98, 13);
            this.lblConditionOperator.TabIndex = 3;
            this.lblConditionOperator.Text = "Condition Operator:";
            // 
            // cboConditionOperator
            // 
            this.cboConditionOperator.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboConditionOperator.FormattingEnabled = true;
            this.cboConditionOperator.Items.AddRange(new object[] {
            "AND",
            "OR"});
            this.cboConditionOperator.Location = new System.Drawing.Point(158, 561);
            this.cboConditionOperator.Name = "cboConditionOperator";
            this.cboConditionOperator.Size = new System.Drawing.Size(180, 21);
            this.cboConditionOperator.TabIndex = 3;
            // 
            // tpgAudio
            // 
            this.tpgAudio.AutoScroll = true;
            this.tpgAudio.Controls.Add(this.grpAudioResources);
            this.tpgAudio.Controls.Add(this.grpAudioPreview);
            this.tpgAudio.Location = new System.Drawing.Point(4, 22);
            this.tpgAudio.Name = "tpgAudio";
            this.tpgAudio.Size = new System.Drawing.Size(756, 486);
            this.tpgAudio.TabIndex = 3;
            this.tpgAudio.Text = "Audio";
            this.tpgAudio.UseVisualStyleBackColor = true;
            // 
            // grpAudioResources
            // 
            this.grpAudioResources.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpAudioResources.Controls.Add(this.lblVoiceOver);
            this.grpAudioResources.Controls.Add(this.txtVoiceOver);
            this.grpAudioResources.Controls.Add(this.btnBrowseVoiceOver);
            this.grpAudioResources.Controls.Add(this.lblSound);
            this.grpAudioResources.Controls.Add(this.txtSound);
            this.grpAudioResources.Controls.Add(this.btnBrowseSound);
            this.grpAudioResources.Controls.Add(this.lblSoundExists);
            this.grpAudioResources.Controls.Add(this.chkSoundExists);
            this.grpAudioResources.Controls.Add(this.lblVoiceOverID);
            this.grpAudioResources.Controls.Add(this.txtVoiceOverID);
            this.grpAudioResources.Controls.Add(this.lblNodeDelay);
            this.grpAudioResources.Controls.Add(this.txtNodeDelay);
            this.grpAudioResources.Location = new System.Drawing.Point(8, 8);
            this.grpAudioResources.Name = "grpAudioResources";
            this.grpAudioResources.Size = new System.Drawing.Size(1342, 166);
            this.grpAudioResources.TabIndex = 0;
            this.grpAudioResources.TabStop = false;
            this.grpAudioResources.Text = "Dialogue Audio Resources";
            // 
            // lblVoiceOver
            // 
            this.lblVoiceOver.AutoSize = true;
            this.lblVoiceOver.Location = new System.Drawing.Point(10, 24);
            this.lblVoiceOver.Name = "lblVoiceOver";
            this.lblVoiceOver.Size = new System.Drawing.Size(63, 13);
            this.lblVoiceOver.TabIndex = 0;
            this.lblVoiceOver.Text = "Voice Over:";
            // 
            // txtVoiceOver
            // 
            this.txtVoiceOver.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtVoiceOver.Location = new System.Drawing.Point(120, 21);
            this.txtVoiceOver.Name = "txtVoiceOver";
            this.txtVoiceOver.Size = new System.Drawing.Size(1112, 20);
            this.txtVoiceOver.TabIndex = 0;
            this.ttpEditor.SetToolTip(this.txtVoiceOver, "Voice-over resource reference associated with the selected node.");
            // 
            // btnBrowseVoiceOver
            // 
            this.btnBrowseVoiceOver.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBrowseVoiceOver.Location = new System.Drawing.Point(1238, 19);
            this.btnBrowseVoiceOver.Name = "btnBrowseVoiceOver";
            this.btnBrowseVoiceOver.Size = new System.Drawing.Size(94, 24);
            this.btnBrowseVoiceOver.TabIndex = 1;
            this.btnBrowseVoiceOver.Text = "Browse...";
            this.btnBrowseVoiceOver.UseVisualStyleBackColor = true;
            // 
            // lblSound
            // 
            this.lblSound.AutoSize = true;
            this.lblSound.Location = new System.Drawing.Point(10, 52);
            this.lblSound.Name = "lblSound";
            this.lblSound.Size = new System.Drawing.Size(41, 13);
            this.lblSound.TabIndex = 2;
            this.lblSound.Text = "Sound:";
            // 
            // txtSound
            // 
            this.txtSound.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSound.Location = new System.Drawing.Point(120, 49);
            this.txtSound.Name = "txtSound";
            this.txtSound.Size = new System.Drawing.Size(1112, 20);
            this.txtSound.TabIndex = 2;
            // 
            // btnBrowseSound
            // 
            this.btnBrowseSound.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBrowseSound.Location = new System.Drawing.Point(1238, 47);
            this.btnBrowseSound.Name = "btnBrowseSound";
            this.btnBrowseSound.Size = new System.Drawing.Size(94, 24);
            this.btnBrowseSound.TabIndex = 3;
            this.btnBrowseSound.Text = "Browse...";
            this.btnBrowseSound.UseVisualStyleBackColor = true;
            // 
            // lblSoundExists
            // 
            this.lblSoundExists.AutoSize = true;
            this.lblSoundExists.Location = new System.Drawing.Point(10, 80);
            this.lblSoundExists.Name = "lblSoundExists";
            this.lblSoundExists.Size = new System.Drawing.Size(71, 13);
            this.lblSoundExists.TabIndex = 4;
            this.lblSoundExists.Text = "Sound Exists:";
            // 
            // chkSoundExists
            // 
            this.chkSoundExists.AutoSize = true;
            this.chkSoundExists.Location = new System.Drawing.Point(120, 79);
            this.chkSoundExists.Name = "chkSoundExists";
            this.chkSoundExists.Size = new System.Drawing.Size(65, 17);
            this.chkSoundExists.TabIndex = 4;
            this.chkSoundExists.Text = "Enabled";
            this.chkSoundExists.UseVisualStyleBackColor = true;
            // 
            // lblVoiceOverID
            // 
            this.lblVoiceOverID.AutoSize = true;
            this.lblVoiceOverID.Location = new System.Drawing.Point(10, 108);
            this.lblVoiceOverID.Name = "lblVoiceOverID";
            this.lblVoiceOverID.Size = new System.Drawing.Size(104, 13);
            this.lblVoiceOverID.TabIndex = 5;
            this.lblVoiceOverID.Text = "Conversation VO ID:";
            // 
            // txtVoiceOverID
            // 
            this.txtVoiceOverID.Location = new System.Drawing.Point(120, 105);
            this.txtVoiceOverID.Name = "txtVoiceOverID";
            this.txtVoiceOverID.Size = new System.Drawing.Size(240, 20);
            this.txtVoiceOverID.TabIndex = 5;
            this.ttpEditor.SetToolTip(this.txtVoiceOverID, "Conversation-wide voice-over identifier.");
            // 
            // lblNodeDelay
            // 
            this.lblNodeDelay.AutoSize = true;
            this.lblNodeDelay.Location = new System.Drawing.Point(10, 136);
            this.lblNodeDelay.Name = "lblNodeDelay";
            this.lblNodeDelay.Size = new System.Drawing.Size(66, 13);
            this.lblNodeDelay.TabIndex = 6;
            this.lblNodeDelay.Text = "Node Delay:";
            // 
            // txtNodeDelay
            // 
            this.txtNodeDelay.Location = new System.Drawing.Point(120, 133);
            this.txtNodeDelay.Name = "txtNodeDelay";
            this.txtNodeDelay.Size = new System.Drawing.Size(120, 20);
            this.txtNodeDelay.TabIndex = 6;
            this.ttpEditor.SetToolTip(this.txtNodeDelay, "Raw dialogue node delay value.");
            // 
            // grpAudioPreview
            // 
            this.grpAudioPreview.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpAudioPreview.Controls.Add(this.lblAudioStatus);
            this.grpAudioPreview.Controls.Add(this.trkAudioPosition);
            this.grpAudioPreview.Controls.Add(this.lblAudioPosition);
            this.grpAudioPreview.Controls.Add(this.btnPlayAudio);
            this.grpAudioPreview.Controls.Add(this.btnPauseAudio);
            this.grpAudioPreview.Controls.Add(this.btnStopAudio);
            this.grpAudioPreview.Controls.Add(this.btnOpenAudioLocation);
            this.grpAudioPreview.Location = new System.Drawing.Point(8, 182);
            this.grpAudioPreview.Name = "grpAudioPreview";
            this.grpAudioPreview.Size = new System.Drawing.Size(1342, 144);
            this.grpAudioPreview.TabIndex = 1;
            this.grpAudioPreview.TabStop = false;
            this.grpAudioPreview.Text = "Audio Preview";
            // 
            // lblAudioStatus
            // 
            this.lblAudioStatus.AutoSize = true;
            this.lblAudioStatus.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblAudioStatus.Location = new System.Drawing.Point(10, 22);
            this.lblAudioStatus.Name = "lblAudioStatus";
            this.lblAudioStatus.Size = new System.Drawing.Size(132, 13);
            this.lblAudioStatus.TabIndex = 0;
            this.lblAudioStatus.Text = "No audio resource loaded.";
            // 
            // trkAudioPosition
            // 
            this.trkAudioPosition.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.trkAudioPosition.AutoSize = false;
            this.trkAudioPosition.Location = new System.Drawing.Point(10, 42);
            this.trkAudioPosition.Maximum = 1000;
            this.trkAudioPosition.Name = "trkAudioPosition";
            this.trkAudioPosition.Size = new System.Drawing.Size(1322, 32);
            this.trkAudioPosition.TabIndex = 0;
            this.trkAudioPosition.TickStyle = System.Windows.Forms.TickStyle.None;
            // 
            // lblAudioPosition
            // 
            this.lblAudioPosition.AutoSize = true;
            this.lblAudioPosition.Location = new System.Drawing.Point(10, 77);
            this.lblAudioPosition.Name = "lblAudioPosition";
            this.lblAudioPosition.Size = new System.Drawing.Size(114, 13);
            this.lblAudioPosition.TabIndex = 1;
            this.lblAudioPosition.Text = "00:00.000 / 00:00.000";
            // 
            // btnPlayAudio
            // 
            this.btnPlayAudio.Location = new System.Drawing.Point(10, 104);
            this.btnPlayAudio.Name = "btnPlayAudio";
            this.btnPlayAudio.Size = new System.Drawing.Size(90, 27);
            this.btnPlayAudio.TabIndex = 1;
            this.btnPlayAudio.Text = "Play";
            this.btnPlayAudio.UseVisualStyleBackColor = true;
            // 
            // btnPauseAudio
            // 
            this.btnPauseAudio.Location = new System.Drawing.Point(106, 104);
            this.btnPauseAudio.Name = "btnPauseAudio";
            this.btnPauseAudio.Size = new System.Drawing.Size(90, 27);
            this.btnPauseAudio.TabIndex = 2;
            this.btnPauseAudio.Text = "Pause";
            this.btnPauseAudio.UseVisualStyleBackColor = true;
            // 
            // btnStopAudio
            // 
            this.btnStopAudio.Location = new System.Drawing.Point(202, 104);
            this.btnStopAudio.Name = "btnStopAudio";
            this.btnStopAudio.Size = new System.Drawing.Size(90, 27);
            this.btnStopAudio.TabIndex = 3;
            this.btnStopAudio.Text = "Stop";
            this.btnStopAudio.UseVisualStyleBackColor = true;
            // 
            // btnOpenAudioLocation
            // 
            this.btnOpenAudioLocation.Location = new System.Drawing.Point(298, 104);
            this.btnOpenAudioLocation.Name = "btnOpenAudioLocation";
            this.btnOpenAudioLocation.Size = new System.Drawing.Size(150, 27);
            this.btnOpenAudioLocation.TabIndex = 4;
            this.btnOpenAudioLocation.Text = "Open Audio Location";
            this.btnOpenAudioLocation.UseVisualStyleBackColor = true;
            // 
            // tpgAnimations
            // 
            this.tpgAnimations.Controls.Add(this.spcAnimations);
            this.tpgAnimations.Controls.Add(this.tlsAnimations);
            this.tpgAnimations.Location = new System.Drawing.Point(4, 22);
            this.tpgAnimations.Name = "tpgAnimations";
            this.tpgAnimations.Padding = new System.Windows.Forms.Padding(3);
            this.tpgAnimations.Size = new System.Drawing.Size(762, 486);
            this.tpgAnimations.TabIndex = 4;
            this.tpgAnimations.Text = "Animations";
            this.tpgAnimations.UseVisualStyleBackColor = true;
            // 
            // spcAnimations
            // 
            this.spcAnimations.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spcAnimations.Location = new System.Drawing.Point(3, 28);
            this.spcAnimations.Name = "spcAnimations";
            // 
            // spcAnimations.Panel1
            // 
            this.spcAnimations.Panel1.Controls.Add(this.lvwAnimations);
            this.spcAnimations.Panel1MinSize = 180;
            // 
            // spcAnimations.Panel2
            // 
            this.spcAnimations.Panel2.Controls.Add(this.prgAnimationProperties);
            this.spcAnimations.Panel2MinSize = 180;
            this.spcAnimations.Size = new System.Drawing.Size(756, 455);
            this.spcAnimations.SplitterDistance = 455;
            this.spcAnimations.SplitterWidth = 6;
            this.spcAnimations.TabIndex = 1;
            // 
            // lvwAnimations
            // 
            this.lvwAnimations.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colAnimationIndex,
            this.colAnimationParticipant,
            this.colAnimationID,
            this.colAnimationName});
            this.lvwAnimations.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwAnimations.FullRowSelect = true;
            this.lvwAnimations.GridLines = true;
            this.lvwAnimations.HideSelection = false;
            this.lvwAnimations.Location = new System.Drawing.Point(0, 0);
            this.lvwAnimations.MultiSelect = false;
            this.lvwAnimations.Name = "lvwAnimations";
            this.lvwAnimations.Size = new System.Drawing.Size(455, 455);
            this.lvwAnimations.TabIndex = 0;
            this.lvwAnimations.UseCompatibleStateImageBehavior = false;
            this.lvwAnimations.View = System.Windows.Forms.View.Details;
            // 
            // colAnimationIndex
            // 
            this.colAnimationIndex.Text = "Index";
            this.colAnimationIndex.Width = 50;
            // 
            // colAnimationParticipant
            // 
            this.colAnimationParticipant.Text = "Participant";
            this.colAnimationParticipant.Width = 140;
            // 
            // colAnimationID
            // 
            this.colAnimationID.Text = "Animation ID";
            this.colAnimationID.Width = 90;
            // 
            // colAnimationName
            // 
            this.colAnimationName.Text = "Animation Name";
            this.colAnimationName.Width = 180;
            // 
            // prgAnimationProperties
            // 
            this.prgAnimationProperties.Dock = System.Windows.Forms.DockStyle.Fill;
            this.prgAnimationProperties.Location = new System.Drawing.Point(0, 0);
            this.prgAnimationProperties.Name = "prgAnimationProperties";
            this.prgAnimationProperties.Size = new System.Drawing.Size(295, 455);
            this.prgAnimationProperties.TabIndex = 0;
            // 
            // tlsAnimations
            // 
            this.tlsAnimations.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsAnimations.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbAddAnimation,
            this.tsbEditAnimation,
            this.tsbRemoveAnimation,
            this.tsbAnimationMoveUp,
            this.tsbAnimationMoveDown});
            this.tlsAnimations.Location = new System.Drawing.Point(3, 3);
            this.tlsAnimations.Name = "tlsAnimations";
            this.tlsAnimations.Size = new System.Drawing.Size(756, 25);
            this.tlsAnimations.TabIndex = 0;
            // 
            // tsbAddAnimation
            // 
            this.tsbAddAnimation.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbAddAnimation.Name = "tsbAddAnimation";
            this.tsbAddAnimation.Size = new System.Drawing.Size(92, 22);
            this.tsbAddAnimation.Text = "Add Animation";
            // 
            // tsbEditAnimation
            // 
            this.tsbEditAnimation.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbEditAnimation.Name = "tsbEditAnimation";
            this.tsbEditAnimation.Size = new System.Drawing.Size(31, 22);
            this.tsbEditAnimation.Text = "Edit";
            // 
            // tsbRemoveAnimation
            // 
            this.tsbRemoveAnimation.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRemoveAnimation.Name = "tsbRemoveAnimation";
            this.tsbRemoveAnimation.Size = new System.Drawing.Size(54, 22);
            this.tsbRemoveAnimation.Text = "Remove";
            // 
            // tsbAnimationMoveUp
            // 
            this.tsbAnimationMoveUp.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbAnimationMoveUp.Name = "tsbAnimationMoveUp";
            this.tsbAnimationMoveUp.Size = new System.Drawing.Size(59, 22);
            this.tsbAnimationMoveUp.Text = "Move Up";
            // 
            // tsbAnimationMoveDown
            // 
            this.tsbAnimationMoveDown.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbAnimationMoveDown.Name = "tsbAnimationMoveDown";
            this.tsbAnimationMoveDown.Size = new System.Drawing.Size(75, 22);
            this.tsbAnimationMoveDown.Text = "Move Down";
            // 
            // tpgCamera
            // 
            this.tpgCamera.AutoScroll = true;
            this.tpgCamera.Controls.Add(this.grpCameraSettings);
            this.tpgCamera.Controls.Add(this.grpCameraPreview);
            this.tpgCamera.Location = new System.Drawing.Point(4, 22);
            this.tpgCamera.Name = "tpgCamera";
            this.tpgCamera.Size = new System.Drawing.Size(762, 486);
            this.tpgCamera.TabIndex = 5;
            this.tpgCamera.Text = "Camera";
            this.tpgCamera.UseVisualStyleBackColor = true;
            // 
            // grpCameraSettings
            // 
            this.grpCameraSettings.Controls.Add(this.lblCameraID);
            this.grpCameraSettings.Controls.Add(this.txtCameraID);
            this.grpCameraSettings.Controls.Add(this.lblCameraAngle);
            this.grpCameraSettings.Controls.Add(this.txtCameraAngle);
            this.grpCameraSettings.Controls.Add(this.lblCameraAnimation);
            this.grpCameraSettings.Controls.Add(this.txtCameraAnimation);
            this.grpCameraSettings.Controls.Add(this.lblCameraVideoEffect);
            this.grpCameraSettings.Controls.Add(this.txtCameraVideoEffect);
            this.grpCameraSettings.Controls.Add(this.lblCameraEffect);
            this.grpCameraSettings.Controls.Add(this.txtCameraEffect);
            this.grpCameraSettings.Location = new System.Drawing.Point(8, 8);
            this.grpCameraSettings.Name = "grpCameraSettings";
            this.grpCameraSettings.Size = new System.Drawing.Size(340, 174);
            this.grpCameraSettings.TabIndex = 0;
            this.grpCameraSettings.TabStop = false;
            this.grpCameraSettings.Text = "Camera and Cinematic Settings";
            // 
            // lblCameraID
            // 
            this.lblCameraID.AutoSize = true;
            this.lblCameraID.Location = new System.Drawing.Point(10, 24);
            this.lblCameraID.Name = "lblCameraID";
            this.lblCameraID.Size = new System.Drawing.Size(60, 13);
            this.lblCameraID.TabIndex = 0;
            this.lblCameraID.Text = "Camera ID:";
            // 
            // txtCameraID
            // 
            this.txtCameraID.Location = new System.Drawing.Point(130, 21);
            this.txtCameraID.Name = "txtCameraID";
            this.txtCameraID.Size = new System.Drawing.Size(198, 20);
            this.txtCameraID.TabIndex = 0;
            // 
            // lblCameraAngle
            // 
            this.lblCameraAngle.AutoSize = true;
            this.lblCameraAngle.Location = new System.Drawing.Point(10, 52);
            this.lblCameraAngle.Name = "lblCameraAngle";
            this.lblCameraAngle.Size = new System.Drawing.Size(76, 13);
            this.lblCameraAngle.TabIndex = 1;
            this.lblCameraAngle.Text = "Camera Angle:";
            // 
            // txtCameraAngle
            // 
            this.txtCameraAngle.Location = new System.Drawing.Point(130, 49);
            this.txtCameraAngle.Name = "txtCameraAngle";
            this.txtCameraAngle.Size = new System.Drawing.Size(198, 20);
            this.txtCameraAngle.TabIndex = 1;
            // 
            // lblCameraAnimation
            // 
            this.lblCameraAnimation.AutoSize = true;
            this.lblCameraAnimation.Location = new System.Drawing.Point(10, 80);
            this.lblCameraAnimation.Name = "lblCameraAnimation";
            this.lblCameraAnimation.Size = new System.Drawing.Size(95, 13);
            this.lblCameraAnimation.TabIndex = 2;
            this.lblCameraAnimation.Text = "Camera Animation:";
            // 
            // txtCameraAnimation
            // 
            this.txtCameraAnimation.Location = new System.Drawing.Point(130, 77);
            this.txtCameraAnimation.Name = "txtCameraAnimation";
            this.txtCameraAnimation.Size = new System.Drawing.Size(198, 20);
            this.txtCameraAnimation.TabIndex = 2;
            // 
            // lblCameraVideoEffect
            // 
            this.lblCameraVideoEffect.AutoSize = true;
            this.lblCameraVideoEffect.Location = new System.Drawing.Point(10, 108);
            this.lblCameraVideoEffect.Name = "lblCameraVideoEffect";
            this.lblCameraVideoEffect.Size = new System.Drawing.Size(68, 13);
            this.lblCameraVideoEffect.TabIndex = 3;
            this.lblCameraVideoEffect.Text = "Video Effect:";
            // 
            // txtCameraVideoEffect
            // 
            this.txtCameraVideoEffect.Location = new System.Drawing.Point(130, 105);
            this.txtCameraVideoEffect.Name = "txtCameraVideoEffect";
            this.txtCameraVideoEffect.Size = new System.Drawing.Size(198, 20);
            this.txtCameraVideoEffect.TabIndex = 3;
            // 
            // lblCameraEffect
            // 
            this.lblCameraEffect.AutoSize = true;
            this.lblCameraEffect.Location = new System.Drawing.Point(10, 136);
            this.lblCameraEffect.Name = "lblCameraEffect";
            this.lblCameraEffect.Size = new System.Drawing.Size(77, 13);
            this.lblCameraEffect.TabIndex = 4;
            this.lblCameraEffect.Text = "Camera Effect:";
            // 
            // txtCameraEffect
            // 
            this.txtCameraEffect.Location = new System.Drawing.Point(130, 133);
            this.txtCameraEffect.Name = "txtCameraEffect";
            this.txtCameraEffect.Size = new System.Drawing.Size(198, 20);
            this.txtCameraEffect.TabIndex = 4;
            // 
            // grpCameraPreview
            // 
            this.grpCameraPreview.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpCameraPreview.Controls.Add(this.pnlCameraPreview);
            this.grpCameraPreview.Location = new System.Drawing.Point(356, 8);
            this.grpCameraPreview.Name = "grpCameraPreview";
            this.grpCameraPreview.Size = new System.Drawing.Size(1000, 712);
            this.grpCameraPreview.TabIndex = 1;
            this.grpCameraPreview.TabStop = false;
            this.grpCameraPreview.Text = "Camera Preview";
            // 
            // pnlCameraPreview
            // 
            this.pnlCameraPreview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(24)))), ((int)(((byte)(24)))));
            this.pnlCameraPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCameraPreview.Controls.Add(this.lblCameraPreview);
            this.pnlCameraPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCameraPreview.Location = new System.Drawing.Point(3, 16);
            this.pnlCameraPreview.Name = "pnlCameraPreview";
            this.pnlCameraPreview.Size = new System.Drawing.Size(994, 693);
            this.pnlCameraPreview.TabIndex = 0;
            // 
            // lblCameraPreview
            // 
            this.lblCameraPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCameraPreview.ForeColor = System.Drawing.Color.Silver;
            this.lblCameraPreview.Location = new System.Drawing.Point(0, 0);
            this.lblCameraPreview.Name = "lblCameraPreview";
            this.lblCameraPreview.Size = new System.Drawing.Size(992, 691);
            this.lblCameraPreview.TabIndex = 0;
            this.lblCameraPreview.Text = "No camera preview available.";
            this.lblCameraPreview.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tpgProperties
            // 
            this.tpgProperties.Controls.Add(this.prgNodeProperties);
            this.tpgProperties.Location = new System.Drawing.Point(4, 22);
            this.tpgProperties.Name = "tpgProperties";
            this.tpgProperties.Padding = new System.Windows.Forms.Padding(3);
            this.tpgProperties.Size = new System.Drawing.Size(762, 486);
            this.tpgProperties.TabIndex = 6;
            this.tpgProperties.Text = "Properties";
            this.tpgProperties.UseVisualStyleBackColor = true;
            // 
            // prgNodeProperties
            // 
            this.prgNodeProperties.Dock = System.Windows.Forms.DockStyle.Fill;
            this.prgNodeProperties.Location = new System.Drawing.Point(3, 3);
            this.prgNodeProperties.Name = "prgNodeProperties";
            this.prgNodeProperties.PropertySort = System.Windows.Forms.PropertySort.Categorized;
            this.prgNodeProperties.Size = new System.Drawing.Size(756, 480);
            this.prgNodeProperties.TabIndex = 0;
            // 
            // tpgComments
            // 
            this.tpgComments.Controls.Add(this.rtbComments);
            this.tpgComments.Location = new System.Drawing.Point(4, 22);
            this.tpgComments.Name = "tpgComments";
            this.tpgComments.Padding = new System.Windows.Forms.Padding(6);
            this.tpgComments.Size = new System.Drawing.Size(762, 486);
            this.tpgComments.TabIndex = 7;
            this.tpgComments.Text = "Comments";
            this.tpgComments.UseVisualStyleBackColor = true;
            // 
            // rtbComments
            // 
            this.rtbComments.AcceptsTab = true;
            this.rtbComments.BackColor = System.Drawing.Color.White;
            this.rtbComments.DetectUrls = false;
            this.rtbComments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbComments.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rtbComments.Location = new System.Drawing.Point(6, 6);
            this.rtbComments.Name = "rtbComments";
            this.rtbComments.Size = new System.Drawing.Size(750, 474);
            this.rtbComments.TabIndex = 0;
            this.rtbComments.Text = "";
            // 
            // tpgConversation
            // 
            this.tpgConversation.Controls.Add(this.prgConversationProperties);
            this.tpgConversation.Location = new System.Drawing.Point(4, 22);
            this.tpgConversation.Name = "tpgConversation";
            this.tpgConversation.Padding = new System.Windows.Forms.Padding(3);
            this.tpgConversation.Size = new System.Drawing.Size(762, 486);
            this.tpgConversation.TabIndex = 8;
            this.tpgConversation.Text = "Conversation";
            this.tpgConversation.UseVisualStyleBackColor = true;
            // 
            // prgConversationProperties
            // 
            this.prgConversationProperties.Dock = System.Windows.Forms.DockStyle.Fill;
            this.prgConversationProperties.Location = new System.Drawing.Point(3, 3);
            this.prgConversationProperties.Name = "prgConversationProperties";
            this.prgConversationProperties.PropertySort = System.Windows.Forms.PropertySort.Categorized;
            this.prgConversationProperties.Size = new System.Drawing.Size(756, 480);
            this.prgConversationProperties.TabIndex = 0;
            // 
            // lblInspector
            // 
            this.lblInspector.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblInspector.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblInspector.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblInspector.Location = new System.Drawing.Point(0, 0);
            this.lblInspector.Name = "lblInspector";
            this.lblInspector.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lblInspector.Size = new System.Drawing.Size(764, 24);
            this.lblInspector.TabIndex = 1;
            this.lblInspector.Text = "Dialogue Node Inspector";
            this.lblInspector.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tabDiagnostics
            // 
            this.tabDiagnostics.Controls.Add(this.tpgOutput);
            this.tabDiagnostics.Controls.Add(this.tpgValidation);
            this.tabDiagnostics.Controls.Add(this.tpgFindResults);
            this.tabDiagnostics.Controls.Add(this.tpgPreview);
            this.tabDiagnostics.Controls.Add(this.tpgChangeHistory);
            this.tabDiagnostics.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabDiagnostics.Location = new System.Drawing.Point(0, 0);
            this.tabDiagnostics.Name = "tabDiagnostics";
            this.tabDiagnostics.SelectedIndex = 0;
            this.tabDiagnostics.Size = new System.Drawing.Size(1184, 156);
            this.tabDiagnostics.TabIndex = 0;
            // 
            // tpgOutput
            // 
            this.tpgOutput.Controls.Add(this.rtbOutput);
            this.tpgOutput.Location = new System.Drawing.Point(4, 22);
            this.tpgOutput.Name = "tpgOutput";
            this.tpgOutput.Padding = new System.Windows.Forms.Padding(3);
            this.tpgOutput.Size = new System.Drawing.Size(1176, 130);
            this.tpgOutput.TabIndex = 0;
            this.tpgOutput.Text = "Output";
            this.tpgOutput.UseVisualStyleBackColor = true;
            // 
            // rtbOutput
            // 
            this.rtbOutput.BackColor = System.Drawing.Color.White;
            this.rtbOutput.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.rtbOutput.DetectUrls = false;
            this.rtbOutput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbOutput.Font = new System.Drawing.Font("Consolas", 9F);
            this.rtbOutput.Location = new System.Drawing.Point(3, 3);
            this.rtbOutput.Name = "rtbOutput";
            this.rtbOutput.ReadOnly = true;
            this.rtbOutput.Size = new System.Drawing.Size(1170, 124);
            this.rtbOutput.TabIndex = 0;
            this.rtbOutput.Text = "Odyssey Dialogue Editor - Ready.\nNo dialogue resource has been loaded.";
            this.rtbOutput.WordWrap = false;
            // 
            // tpgValidation
            // 
            this.tpgValidation.Controls.Add(this.lvwValidation);
            this.tpgValidation.Location = new System.Drawing.Point(4, 22);
            this.tpgValidation.Name = "tpgValidation";
            this.tpgValidation.Padding = new System.Windows.Forms.Padding(3);
            this.tpgValidation.Size = new System.Drawing.Size(1248, 88);
            this.tpgValidation.TabIndex = 1;
            this.tpgValidation.Text = "Validation Results";
            this.tpgValidation.UseVisualStyleBackColor = true;
            // 
            // lvwValidation
            // 
            this.lvwValidation.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colValidationSeverity,
            this.colValidationCode,
            this.colValidationNode,
            this.colValidationDescription});
            this.lvwValidation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwValidation.FullRowSelect = true;
            this.lvwValidation.GridLines = true;
            this.lvwValidation.HideSelection = false;
            this.lvwValidation.Location = new System.Drawing.Point(3, 3);
            this.lvwValidation.Name = "lvwValidation";
            this.lvwValidation.ShowItemToolTips = true;
            this.lvwValidation.Size = new System.Drawing.Size(1242, 82);
            this.lvwValidation.TabIndex = 0;
            this.lvwValidation.UseCompatibleStateImageBehavior = false;
            this.lvwValidation.View = System.Windows.Forms.View.Details;
            // 
            // colValidationSeverity
            // 
            this.colValidationSeverity.Text = "Severity";
            this.colValidationSeverity.Width = 90;
            // 
            // colValidationCode
            // 
            this.colValidationCode.Text = "Code";
            this.colValidationCode.Width = 110;
            // 
            // colValidationNode
            // 
            this.colValidationNode.Text = "Node / Link";
            this.colValidationNode.Width = 200;
            // 
            // colValidationDescription
            // 
            this.colValidationDescription.Text = "Description";
            this.colValidationDescription.Width = 820;
            // 
            // tpgFindResults
            // 
            this.tpgFindResults.Controls.Add(this.lvwFindResults);
            this.tpgFindResults.Location = new System.Drawing.Point(4, 22);
            this.tpgFindResults.Name = "tpgFindResults";
            this.tpgFindResults.Padding = new System.Windows.Forms.Padding(3);
            this.tpgFindResults.Size = new System.Drawing.Size(1248, 88);
            this.tpgFindResults.TabIndex = 2;
            this.tpgFindResults.Text = "Find Results";
            this.tpgFindResults.UseVisualStyleBackColor = true;
            // 
            // lvwFindResults
            // 
            this.lvwFindResults.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colFindNode,
            this.colFindType,
            this.colFindField,
            this.colFindValue});
            this.lvwFindResults.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwFindResults.FullRowSelect = true;
            this.lvwFindResults.GridLines = true;
            this.lvwFindResults.HideSelection = false;
            this.lvwFindResults.Location = new System.Drawing.Point(3, 3);
            this.lvwFindResults.Name = "lvwFindResults";
            this.lvwFindResults.ShowItemToolTips = true;
            this.lvwFindResults.Size = new System.Drawing.Size(1242, 82);
            this.lvwFindResults.TabIndex = 0;
            this.lvwFindResults.UseCompatibleStateImageBehavior = false;
            this.lvwFindResults.View = System.Windows.Forms.View.Details;
            // 
            // colFindNode
            // 
            this.colFindNode.Text = "Node Index";
            this.colFindNode.Width = 100;
            // 
            // colFindType
            // 
            this.colFindType.Text = "Node Type";
            this.colFindType.Width = 120;
            // 
            // colFindField
            // 
            this.colFindField.Text = "Field";
            this.colFindField.Width = 180;
            // 
            // colFindValue
            // 
            this.colFindValue.Text = "Matching Value";
            this.colFindValue.Width = 820;
            // 
            // tpgPreview
            // 
            this.tpgPreview.Controls.Add(this.spcPreview);
            this.tpgPreview.Controls.Add(this.tlsPreview);
            this.tpgPreview.Location = new System.Drawing.Point(4, 22);
            this.tpgPreview.Name = "tpgPreview";
            this.tpgPreview.Padding = new System.Windows.Forms.Padding(3);
            this.tpgPreview.Size = new System.Drawing.Size(1248, 88);
            this.tpgPreview.TabIndex = 3;
            this.tpgPreview.Text = "Dialogue Preview";
            this.tpgPreview.UseVisualStyleBackColor = true;
            // 
            // spcPreview
            // 
            this.spcPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spcPreview.Location = new System.Drawing.Point(3, 28);
            this.spcPreview.Name = "spcPreview";
            // 
            // spcPreview.Panel1
            // 
            this.spcPreview.Panel1.Controls.Add(this.rtbPreviewText);
            this.spcPreview.Panel1MinSize = 200;
            // 
            // spcPreview.Panel2
            // 
            this.spcPreview.Panel2.Controls.Add(this.lvwPreviewReplies);
            this.spcPreview.Panel2MinSize = 200;
            this.spcPreview.Size = new System.Drawing.Size(1242, 57);
            this.spcPreview.SplitterDistance = 600;
            this.spcPreview.SplitterWidth = 6;
            this.spcPreview.TabIndex = 1;
            // 
            // rtbPreviewText
            // 
            this.rtbPreviewText.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(24)))), ((int)(((byte)(24)))));
            this.rtbPreviewText.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.rtbPreviewText.DetectUrls = false;
            this.rtbPreviewText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbPreviewText.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rtbPreviewText.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.rtbPreviewText.Location = new System.Drawing.Point(0, 0);
            this.rtbPreviewText.Name = "rtbPreviewText";
            this.rtbPreviewText.ReadOnly = true;
            this.rtbPreviewText.Size = new System.Drawing.Size(600, 57);
            this.rtbPreviewText.TabIndex = 0;
            this.rtbPreviewText.Text = "Start a conversation to preview dialogue.";
            // 
            // lvwPreviewReplies
            // 
            this.lvwPreviewReplies.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colPreviewReplyIndex,
            this.colPreviewReplyText});
            this.lvwPreviewReplies.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwPreviewReplies.FullRowSelect = true;
            this.lvwPreviewReplies.HideSelection = false;
            this.lvwPreviewReplies.Location = new System.Drawing.Point(0, 0);
            this.lvwPreviewReplies.MultiSelect = false;
            this.lvwPreviewReplies.Name = "lvwPreviewReplies";
            this.lvwPreviewReplies.Size = new System.Drawing.Size(636, 57);
            this.lvwPreviewReplies.TabIndex = 0;
            this.lvwPreviewReplies.UseCompatibleStateImageBehavior = false;
            this.lvwPreviewReplies.View = System.Windows.Forms.View.Details;
            // 
            // colPreviewReplyIndex
            // 
            this.colPreviewReplyIndex.Text = "Reply";
            // 
            // colPreviewReplyText
            // 
            this.colPreviewReplyText.Text = "Available Player Response";
            this.colPreviewReplyText.Width = 550;
            // 
            // tlsPreview
            // 
            this.tlsPreview.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsPreview.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbStartPreview,
            this.tsbRestartPreview,
            this.tsbSelectReply,
            this.tsbStopPreview});
            this.tlsPreview.Location = new System.Drawing.Point(3, 3);
            this.tlsPreview.Name = "tlsPreview";
            this.tlsPreview.Size = new System.Drawing.Size(1242, 25);
            this.tlsPreview.TabIndex = 0;
            // 
            // tsbStartPreview
            // 
            this.tsbStartPreview.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbStartPreview.Name = "tsbStartPreview";
            this.tsbStartPreview.Size = new System.Drawing.Size(108, 22);
            this.tsbStartPreview.Text = "Start Conversation";
            // 
            // tsbRestartPreview
            // 
            this.tsbRestartPreview.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRestartPreview.Name = "tsbRestartPreview";
            this.tsbRestartPreview.Size = new System.Drawing.Size(47, 22);
            this.tsbRestartPreview.Text = "Restart";
            // 
            // tsbSelectReply
            // 
            this.tsbSelectReply.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbSelectReply.Name = "tsbSelectReply";
            this.tsbSelectReply.Size = new System.Drawing.Size(74, 22);
            this.tsbSelectReply.Text = "Select Reply";
            // 
            // tsbStopPreview
            // 
            this.tsbStopPreview.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbStopPreview.Name = "tsbStopPreview";
            this.tsbStopPreview.Size = new System.Drawing.Size(35, 22);
            this.tsbStopPreview.Text = "Stop";
            // 
            // tpgChangeHistory
            // 
            this.tpgChangeHistory.Controls.Add(this.lvwChangeHistory);
            this.tpgChangeHistory.Location = new System.Drawing.Point(4, 22);
            this.tpgChangeHistory.Name = "tpgChangeHistory";
            this.tpgChangeHistory.Padding = new System.Windows.Forms.Padding(3);
            this.tpgChangeHistory.Size = new System.Drawing.Size(1248, 88);
            this.tpgChangeHistory.TabIndex = 4;
            this.tpgChangeHistory.Text = "Change History";
            this.tpgChangeHistory.UseVisualStyleBackColor = true;
            // 
            // lvwChangeHistory
            // 
            this.lvwChangeHistory.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colChangeTime,
            this.colChangeNode,
            this.colChangeAction,
            this.colChangeOriginal,
            this.colChangeCurrent});
            this.lvwChangeHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwChangeHistory.FullRowSelect = true;
            this.lvwChangeHistory.GridLines = true;
            this.lvwChangeHistory.HideSelection = false;
            this.lvwChangeHistory.Location = new System.Drawing.Point(3, 3);
            this.lvwChangeHistory.Name = "lvwChangeHistory";
            this.lvwChangeHistory.Size = new System.Drawing.Size(1242, 82);
            this.lvwChangeHistory.TabIndex = 0;
            this.lvwChangeHistory.UseCompatibleStateImageBehavior = false;
            this.lvwChangeHistory.View = System.Windows.Forms.View.Details;
            // 
            // colChangeTime
            // 
            this.colChangeTime.Text = "Time";
            this.colChangeTime.Width = 100;
            // 
            // colChangeNode
            // 
            this.colChangeNode.Text = "Node";
            this.colChangeNode.Width = 120;
            // 
            // colChangeAction
            // 
            this.colChangeAction.Text = "Action";
            this.colChangeAction.Width = 180;
            // 
            // colChangeOriginal
            // 
            this.colChangeOriginal.Text = "Original Value";
            this.colChangeOriginal.Width = 400;
            // 
            // colChangeCurrent
            // 
            this.colChangeCurrent.Text = "Current Value";
            this.colChangeCurrent.Width = 400;
            // 
            // stsEditor
            // 
            this.stsEditor.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.stlStatus,
            this.stlEntryCount,
            this.stlReplyCount,
            this.stlLinkCount,
            this.stlStartingCount,
            this.stlModified,
            this.stpEditorProgress});
            this.stsEditor.Location = new System.Drawing.Point(0, 876);
            this.stsEditor.Name = "stsEditor";
            this.stsEditor.Size = new System.Drawing.Size(1208, 22);
            this.stsEditor.TabIndex = 4;
            // 
            // stlStatus
            // 
            this.stlStatus.Name = "stlStatus";
            this.stlStatus.Size = new System.Drawing.Size(544, 17);
            this.stlStatus.Spring = true;
            this.stlStatus.Text = "Ready";
            this.stlStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // stlEntryCount
            // 
            this.stlEntryCount.Name = "stlEntryCount";
            this.stlEntryCount.Size = new System.Drawing.Size(54, 17);
            this.stlEntryCount.Text = "Entries: 0";
            // 
            // stlReplyCount
            // 
            this.stlReplyCount.Name = "stlReplyCount";
            this.stlReplyCount.Size = new System.Drawing.Size(56, 17);
            this.stlReplyCount.Text = "Replies: 0";
            // 
            // stlLinkCount
            // 
            this.stlLinkCount.Name = "stlLinkCount";
            this.stlLinkCount.Size = new System.Drawing.Size(46, 17);
            this.stlLinkCount.Text = "Links: 0";
            // 
            // stlStartingCount
            // 
            this.stlStartingCount.Name = "stlStartingCount";
            this.stlStartingCount.Size = new System.Drawing.Size(97, 17);
            this.stlStartingCount.Text = "Starting Nodes: 0";
            // 
            // stlModified
            // 
            this.stlModified.Name = "stlModified";
            this.stlModified.Size = new System.Drawing.Size(70, 17);
            this.stlModified.Text = "Unmodified";
            // 
            // stpEditorProgress
            // 
            this.stpEditorProgress.Name = "stpEditorProgress";
            this.stpEditorProgress.Size = new System.Drawing.Size(150, 16);
            // 
            // ttpEditor
            // 
            this.ttpEditor.AutoPopDelay = 5000;
            this.ttpEditor.InitialDelay = 500;
            this.ttpEditor.ReshowDelay = 100;
            this.ttpEditor.ShowAlways = true;
            // 
            // erpEditor
            // 
            this.erpEditor.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.erpEditor.ContainerControl = this;
            // 
            // OdysseyDialogueEditorForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1208, 898);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.tlsEditor);
            this.Controls.Add(this.grpResource);
            this.Controls.Add(this.spcMain);
            this.Controls.Add(this.stsEditor);
            this.MinimumSize = new System.Drawing.Size(1050, 650);
            this.Name = "OdysseyDialogueEditorForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Odyssey Desktop - Dialogue Editor";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.tlsEditor.ResumeLayout(false);
            this.tlsEditor.PerformLayout();
            this.grpResource.ResumeLayout(false);
            this.grpResource.PerformLayout();
            this.spcMain.Panel1.ResumeLayout(false);
            this.spcMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcMain)).EndInit();
            this.spcMain.ResumeLayout(false);
            this.spcWorkspace.Panel1.ResumeLayout(false);
            this.spcWorkspace.Panel1.PerformLayout();
            this.spcWorkspace.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcWorkspace)).EndInit();
            this.spcWorkspace.ResumeLayout(false);
            this.cmsDialogue.ResumeLayout(false);
            this.pnlHierarchyLegend.ResumeLayout(false);
            this.pnlHierarchyLegend.PerformLayout();
            this.pnlHierarchyFilter.ResumeLayout(false);
            this.pnlHierarchyFilter.PerformLayout();
            this.tlsHierarchy.ResumeLayout(false);
            this.tlsHierarchy.PerformLayout();
            this.tabInspector.ResumeLayout(false);
            this.tpgText.ResumeLayout(false);
            this.grpDialogueText.ResumeLayout(false);
            this.pnlTextActions.ResumeLayout(false);
            this.pnlTextActions.PerformLayout();
            this.pnlNodeInformation.ResumeLayout(false);
            this.pnlNodeInformation.PerformLayout();
            this.tpgScripts.ResumeLayout(false);
            this.grpScript1.ResumeLayout(false);
            this.grpScript1.PerformLayout();
            this.grpScript2.ResumeLayout(false);
            this.grpScript2.PerformLayout();
            this.tpgConditions.ResumeLayout(false);
            this.tpgConditions.PerformLayout();
            this.grpLinkInformation.ResumeLayout(false);
            this.grpLinkInformation.PerformLayout();
            this.grpCondition1.ResumeLayout(false);
            this.grpCondition1.PerformLayout();
            this.grpCondition2.ResumeLayout(false);
            this.grpCondition2.PerformLayout();
            this.tpgAudio.ResumeLayout(false);
            this.grpAudioResources.ResumeLayout(false);
            this.grpAudioResources.PerformLayout();
            this.grpAudioPreview.ResumeLayout(false);
            this.grpAudioPreview.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trkAudioPosition)).EndInit();
            this.tpgAnimations.ResumeLayout(false);
            this.tpgAnimations.PerformLayout();
            this.spcAnimations.Panel1.ResumeLayout(false);
            this.spcAnimations.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcAnimations)).EndInit();
            this.spcAnimations.ResumeLayout(false);
            this.tlsAnimations.ResumeLayout(false);
            this.tlsAnimations.PerformLayout();
            this.tpgCamera.ResumeLayout(false);
            this.grpCameraSettings.ResumeLayout(false);
            this.grpCameraSettings.PerformLayout();
            this.grpCameraPreview.ResumeLayout(false);
            this.pnlCameraPreview.ResumeLayout(false);
            this.tpgProperties.ResumeLayout(false);
            this.tpgComments.ResumeLayout(false);
            this.tpgConversation.ResumeLayout(false);
            this.tabDiagnostics.ResumeLayout(false);
            this.tpgOutput.ResumeLayout(false);
            this.tpgValidation.ResumeLayout(false);
            this.tpgFindResults.ResumeLayout(false);
            this.tpgPreview.ResumeLayout(false);
            this.tpgPreview.PerformLayout();
            this.spcPreview.Panel1.ResumeLayout(false);
            this.spcPreview.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcPreview)).EndInit();
            this.spcPreview.ResumeLayout(false);
            this.tlsPreview.ResumeLayout(false);
            this.tlsPreview.PerformLayout();
            this.tpgChangeHistory.ResumeLayout(false);
            this.stsEditor.ResumeLayout(false);
            this.stsEditor.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.erpEditor)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;

        private System.Windows.Forms.ToolStrip tlsEditor;
        private System.Windows.Forms.ToolStripButton tsbNew;
        private System.Windows.Forms.ToolStripButton tsbOpen;
        private System.Windows.Forms.ToolStripButton tsbSave;
        private System.Windows.Forms.ToolStripButton tsbSaveAs;
        private System.Windows.Forms.ToolStripSeparator tlsSeparator1;
        private System.Windows.Forms.ToolStripButton tsbUndo;
        private System.Windows.Forms.ToolStripButton tsbRedo;
        private System.Windows.Forms.ToolStripSeparator tlsSeparator2;
        private System.Windows.Forms.ToolStripButton tsbAddEntry;
        private System.Windows.Forms.ToolStripButton tsbAddReply;
        private System.Windows.Forms.ToolStripButton tsbAddLink;
        private System.Windows.Forms.ToolStripButton tsbDeleteNode;
        private System.Windows.Forms.ToolStripSeparator tlsSeparator3;
        private System.Windows.Forms.ToolStripButton tsbFind;
        private System.Windows.Forms.ToolStripButton tsbValidate;
        private System.Windows.Forms.ToolStripButton tsbPreview;

        private System.Windows.Forms.GroupBox grpResource;
        private System.Windows.Forms.Label lblResourceName;
        private System.Windows.Forms.TextBox txtResourceName;
        private System.Windows.Forms.Label lblTargetGame;
        private System.Windows.Forms.ComboBox cboTargetGame;
        private System.Windows.Forms.Label lblConversationType;
        private System.Windows.Forms.ComboBox cboConversationType;

        private System.Windows.Forms.SplitContainer spcMain;
        private System.Windows.Forms.SplitContainer spcWorkspace;

        private System.Windows.Forms.Label lblHierarchy;
        private System.Windows.Forms.ToolStrip tlsHierarchy;
        private System.Windows.Forms.ToolStripButton tsbExpandAll;
        private System.Windows.Forms.ToolStripButton tsbCollapseAll;
        private System.Windows.Forms.ToolStripButton tsbMoveUp;
        private System.Windows.Forms.ToolStripButton tsbMoveDown;

        private System.Windows.Forms.Panel pnlHierarchyFilter;
        private System.Windows.Forms.Label lblHierarchyFilter;
        private System.Windows.Forms.TextBox txtHierarchyFilter;
        private System.Windows.Forms.Button btnClearFilter;

        private System.Windows.Forms.TreeView tvwDialogue;
        private System.Windows.Forms.Panel pnlHierarchyLegend;
        private System.Windows.Forms.Label lblEntryLegend;
        private System.Windows.Forms.Label lblReplyLegend;
        private System.Windows.Forms.Label lblLinkLegend;

        private System.Windows.Forms.Label lblInspector;
        private System.Windows.Forms.TabControl tabInspector;

        private System.Windows.Forms.TabPage tpgText;
        private System.Windows.Forms.TabPage tpgScripts;
        private System.Windows.Forms.TabPage tpgConditions;
        private System.Windows.Forms.TabPage tpgAudio;
        private System.Windows.Forms.TabPage tpgAnimations;
        private System.Windows.Forms.TabPage tpgCamera;
        private System.Windows.Forms.TabPage tpgProperties;
        private System.Windows.Forms.TabPage tpgComments;
        private System.Windows.Forms.TabPage tpgConversation;

        private System.Windows.Forms.Panel pnlNodeInformation;
        private System.Windows.Forms.Label lblNodeIndex;
        private System.Windows.Forms.TextBox txtNodeIndex;
        private System.Windows.Forms.Label lblNodeType;
        private System.Windows.Forms.TextBox txtNodeType;
        private System.Windows.Forms.Label lblSpeaker;
        private System.Windows.Forms.TextBox txtSpeaker;
        private System.Windows.Forms.Label lblListener;
        private System.Windows.Forms.TextBox txtListener;
        private System.Windows.Forms.Label lblStringRef;
        private System.Windows.Forms.TextBox txtStringRef;
        private System.Windows.Forms.Label lblLanguage;
        private System.Windows.Forms.ComboBox cboLanguage;
        private System.Windows.Forms.Label lblGender;
        private System.Windows.Forms.ComboBox cboGender;

        private System.Windows.Forms.GroupBox grpDialogueText;
        private System.Windows.Forms.RichTextBox rtbDialogueText;
        private System.Windows.Forms.Panel pnlTextActions;
        private System.Windows.Forms.Label lblCharacterCount;
        private System.Windows.Forms.Button btnResolveTLK;
        private System.Windows.Forms.Button btnLocalisedStrings;
        private System.Windows.Forms.Button btnApplyText;
        private System.Windows.Forms.Button btnRevertText;

        private System.Windows.Forms.GroupBox grpScript1;
        private System.Windows.Forms.GroupBox grpScript2;
        private System.Windows.Forms.Label lblScript1;
        private System.Windows.Forms.TextBox txtScript1;
        private System.Windows.Forms.Button btnBrowseScript1;
        private System.Windows.Forms.Label lblScript2;
        private System.Windows.Forms.TextBox txtScript2;
        private System.Windows.Forms.Button btnBrowseScript2;
        private System.Windows.Forms.PropertyGrid prgScript1Parameters;
        private System.Windows.Forms.PropertyGrid prgScript2Parameters;

        private System.Windows.Forms.GroupBox grpLinkInformation;
        private System.Windows.Forms.Label lblLinkIndex;
        private System.Windows.Forms.TextBox txtLinkIndex;
        private System.Windows.Forms.Label lblLinkTarget;
        private System.Windows.Forms.TextBox txtLinkTarget;
        private System.Windows.Forms.CheckBox chkIsChildLink;
        private System.Windows.Forms.Button btnGoToLinkTarget;

        private System.Windows.Forms.GroupBox grpCondition1;
        private System.Windows.Forms.GroupBox grpCondition2;
        private System.Windows.Forms.Label lblCondition1;
        private System.Windows.Forms.TextBox txtCondition1;
        private System.Windows.Forms.Button btnBrowseCondition1;
        private System.Windows.Forms.CheckBox chkNegateCondition1;
        private System.Windows.Forms.Label lblCondition2;
        private System.Windows.Forms.TextBox txtCondition2;
        private System.Windows.Forms.Button btnBrowseCondition2;
        private System.Windows.Forms.CheckBox chkNegateCondition2;
        private System.Windows.Forms.PropertyGrid prgCondition1Parameters;
        private System.Windows.Forms.PropertyGrid prgCondition2Parameters;
        private System.Windows.Forms.Label lblConditionOperator;
        private System.Windows.Forms.ComboBox cboConditionOperator;

        private System.Windows.Forms.GroupBox grpAudioResources;
        private System.Windows.Forms.Label lblVoiceOver;
        private System.Windows.Forms.TextBox txtVoiceOver;
        private System.Windows.Forms.Button btnBrowseVoiceOver;
        private System.Windows.Forms.Label lblSound;
        private System.Windows.Forms.TextBox txtSound;
        private System.Windows.Forms.Button btnBrowseSound;
        private System.Windows.Forms.Label lblSoundExists;
        private System.Windows.Forms.CheckBox chkSoundExists;
        private System.Windows.Forms.Label lblVoiceOverID;
        private System.Windows.Forms.TextBox txtVoiceOverID;
        private System.Windows.Forms.Label lblNodeDelay;
        private System.Windows.Forms.TextBox txtNodeDelay;

        private System.Windows.Forms.GroupBox grpAudioPreview;
        private System.Windows.Forms.Label lblAudioStatus;
        private System.Windows.Forms.TrackBar trkAudioPosition;
        private System.Windows.Forms.Label lblAudioPosition;
        private System.Windows.Forms.Button btnPlayAudio;
        private System.Windows.Forms.Button btnPauseAudio;
        private System.Windows.Forms.Button btnStopAudio;
        private System.Windows.Forms.Button btnOpenAudioLocation;

        private System.Windows.Forms.ToolStrip tlsAnimations;
        private System.Windows.Forms.ToolStripButton tsbAddAnimation;
        private System.Windows.Forms.ToolStripButton tsbEditAnimation;
        private System.Windows.Forms.ToolStripButton tsbRemoveAnimation;
        private System.Windows.Forms.ToolStripButton tsbAnimationMoveUp;
        private System.Windows.Forms.ToolStripButton tsbAnimationMoveDown;
        private System.Windows.Forms.ListView lvwAnimations;
        private System.Windows.Forms.ColumnHeader colAnimationIndex;
        private System.Windows.Forms.ColumnHeader colAnimationParticipant;
        private System.Windows.Forms.ColumnHeader colAnimationID;
        private System.Windows.Forms.ColumnHeader colAnimationName;
        private System.Windows.Forms.PropertyGrid prgAnimationProperties;
        private System.Windows.Forms.SplitContainer spcAnimations;

        private System.Windows.Forms.GroupBox grpCameraSettings;
        private System.Windows.Forms.Label lblCameraID;
        private System.Windows.Forms.TextBox txtCameraID;
        private System.Windows.Forms.Label lblCameraAngle;
        private System.Windows.Forms.TextBox txtCameraAngle;
        private System.Windows.Forms.Label lblCameraAnimation;
        private System.Windows.Forms.TextBox txtCameraAnimation;
        private System.Windows.Forms.Label lblCameraVideoEffect;
        private System.Windows.Forms.TextBox txtCameraVideoEffect;
        private System.Windows.Forms.Label lblCameraEffect;
        private System.Windows.Forms.TextBox txtCameraEffect;
        private System.Windows.Forms.GroupBox grpCameraPreview;
        private System.Windows.Forms.Panel pnlCameraPreview;
        private System.Windows.Forms.Label lblCameraPreview;

        private System.Windows.Forms.PropertyGrid prgNodeProperties;
        private System.Windows.Forms.RichTextBox rtbComments;
        private System.Windows.Forms.PropertyGrid prgConversationProperties;

        private System.Windows.Forms.TabControl tabDiagnostics;
        private System.Windows.Forms.TabPage tpgOutput;
        private System.Windows.Forms.TabPage tpgValidation;
        private System.Windows.Forms.TabPage tpgFindResults;
        private System.Windows.Forms.TabPage tpgPreview;
        private System.Windows.Forms.TabPage tpgChangeHistory;

        private System.Windows.Forms.RichTextBox rtbOutput;

        private System.Windows.Forms.ListView lvwValidation;
        private System.Windows.Forms.ColumnHeader colValidationSeverity;
        private System.Windows.Forms.ColumnHeader colValidationCode;
        private System.Windows.Forms.ColumnHeader colValidationNode;
        private System.Windows.Forms.ColumnHeader colValidationDescription;

        private System.Windows.Forms.ListView lvwFindResults;
        private System.Windows.Forms.ColumnHeader colFindNode;
        private System.Windows.Forms.ColumnHeader colFindType;
        private System.Windows.Forms.ColumnHeader colFindField;
        private System.Windows.Forms.ColumnHeader colFindValue;

        private System.Windows.Forms.SplitContainer spcPreview;
        private System.Windows.Forms.RichTextBox rtbPreviewText;
        private System.Windows.Forms.ListView lvwPreviewReplies;
        private System.Windows.Forms.ColumnHeader colPreviewReplyIndex;
        private System.Windows.Forms.ColumnHeader colPreviewReplyText;
        private System.Windows.Forms.ToolStrip tlsPreview;
        private System.Windows.Forms.ToolStripButton tsbStartPreview;
        private System.Windows.Forms.ToolStripButton tsbRestartPreview;
        private System.Windows.Forms.ToolStripButton tsbSelectReply;
        private System.Windows.Forms.ToolStripButton tsbStopPreview;

        private System.Windows.Forms.ListView lvwChangeHistory;
        private System.Windows.Forms.ColumnHeader colChangeTime;
        private System.Windows.Forms.ColumnHeader colChangeNode;
        private System.Windows.Forms.ColumnHeader colChangeAction;
        private System.Windows.Forms.ColumnHeader colChangeOriginal;
        private System.Windows.Forms.ColumnHeader colChangeCurrent;

        private System.Windows.Forms.ContextMenuStrip cmsDialogue;
        private System.Windows.Forms.ToolStripMenuItem mnuNodeAddEntry;
        private System.Windows.Forms.ToolStripMenuItem mnuNodeAddReply;
        private System.Windows.Forms.ToolStripMenuItem mnuNodeAddLink;
        private System.Windows.Forms.ToolStripSeparator mnuNodeSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuNodeDuplicate;
        private System.Windows.Forms.ToolStripMenuItem mnuNodeDelete;
        private System.Windows.Forms.ToolStripSeparator mnuNodeSeparator2;
        private System.Windows.Forms.ToolStripMenuItem mnuNodeCut;
        private System.Windows.Forms.ToolStripMenuItem mnuNodeCopy;
        private System.Windows.Forms.ToolStripMenuItem mnuNodePaste;
        private System.Windows.Forms.ToolStripMenuItem mnuNodePasteAsLink;
        private System.Windows.Forms.ToolStripSeparator mnuNodeSeparator3;
        private System.Windows.Forms.ToolStripMenuItem mnuNodeMoveUp;
        private System.Windows.Forms.ToolStripMenuItem mnuNodeMoveDown;
        private System.Windows.Forms.ToolStripMenuItem mnuNodeGoToTarget;
        private System.Windows.Forms.ToolStripSeparator mnuNodeSeparator4;
        private System.Windows.Forms.ToolStripMenuItem mnuNodeExpand;
        private System.Windows.Forms.ToolStripMenuItem mnuNodeCollapse;
        private System.Windows.Forms.ToolStripMenuItem mnuNodeProperties;

        private System.Windows.Forms.StatusStrip stsEditor;
        private System.Windows.Forms.ToolStripStatusLabel stlStatus;
        private System.Windows.Forms.ToolStripStatusLabel stlEntryCount;
        private System.Windows.Forms.ToolStripStatusLabel stlReplyCount;
        private System.Windows.Forms.ToolStripStatusLabel stlLinkCount;
        private System.Windows.Forms.ToolStripStatusLabel stlStartingCount;
        private System.Windows.Forms.ToolStripStatusLabel stlModified;
        private System.Windows.Forms.ToolStripProgressBar stpEditorProgress;

        private System.Windows.Forms.OpenFileDialog ofdDialogue;
        private System.Windows.Forms.SaveFileDialog sfdDialogue;
        private System.Windows.Forms.OpenFileDialog ofdScript;
        private System.Windows.Forms.OpenFileDialog ofdAudio;

        private System.Windows.Forms.ToolTip ttpEditor;
        private System.Windows.Forms.ErrorProvider erpEditor;
    }
}