namespace OdysseyDesktop.Forms.EditorMenu
{
    partial class OdysseyTextureEditorForm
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
            this.ofdTexture = new System.Windows.Forms.OpenFileDialog();
            this.sfdTexture = new System.Windows.Forms.SaveFileDialog();
            this.ofdImportTexture = new System.Windows.Forms.OpenFileDialog();
            this.sfdExportTexture = new System.Windows.Forms.SaveFileDialog();
            this.ofdTXI = new System.Windows.Forms.OpenFileDialog();
            this.sfdTXI = new System.Windows.Forms.SaveFileDialog();
            this.ofdAlpha = new System.Windows.Forms.OpenFileDialog();
            this.sfdAlpha = new System.Windows.Forms.SaveFileDialog();
            this.sfdReport = new System.Windows.Forms.SaveFileDialog();
            this.sfdOutput = new System.Windows.Forms.SaveFileDialog();
            this.dlgBackgroundColour = new System.Windows.Forms.ColorDialog();
            this.bgwTexture = new System.ComponentModel.BackgroundWorker();
            this.mnuMain = new System.Windows.Forms.MenuStrip();
            this.mnuFile = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFileNew = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFileOpen = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFileSave = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFileSaveAs = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFileSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuFileImport = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFileExport = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFileSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuFileClose = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEdit = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEditUndo = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEditRedo = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEditSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuEditCopy = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEditPaste = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEditReplace = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTexture = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTextureResize = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTextureCrop = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTextureRotateLeft = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTextureRotateRight = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTextureFlipHorizontal = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTextureFlipVertical = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTextureSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuTextureConvert = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTextureProperties = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuChannels = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuChannelsRGBA = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuChannelsRGB = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuChannelsRed = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuChannelsGreen = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuChannelsBlue = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuChannelsAlpha = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuChannelsSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuChannelsImportAlpha = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuChannelsExportAlpha = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuChannelsInvertAlpha = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuChannelsRemoveAlpha = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMipmaps = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMipmapsGenerate = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMipmapsRegenerate = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMipmapsRemove = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMipmapsReplace = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMipmapsExport = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuView = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuViewZoomIn = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuViewZoomOut = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuViewActualSize = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuViewFit = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuViewSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuViewCheckerboard = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuViewPixelGrid = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuViewHistogram = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTools = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuToolsValidate = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuToolsEditTXI = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuToolsBatchConvert = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuToolsExportReport = new System.Windows.Forms.ToolStripMenuItem();
            this.tlsMain = new System.Windows.Forms.ToolStrip();
            this.tsbNew = new System.Windows.Forms.ToolStripButton();
            this.tsbOpen = new System.Windows.Forms.ToolStripButton();
            this.tsbSave = new System.Windows.Forms.ToolStripButton();
            this.tsbSaveAs = new System.Windows.Forms.ToolStripButton();
            this.tlsSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbImport = new System.Windows.Forms.ToolStripButton();
            this.tsbExport = new System.Windows.Forms.ToolStripButton();
            this.tlsSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbUndo = new System.Windows.Forms.ToolStripButton();
            this.tsbRedo = new System.Windows.Forms.ToolStripButton();
            this.tlsSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbResize = new System.Windows.Forms.ToolStripButton();
            this.tsbConvert = new System.Windows.Forms.ToolStripButton();
            this.tsbValidate = new System.Windows.Forms.ToolStripButton();
            this.pnlTextureInformation = new System.Windows.Forms.Panel();
            this.lblResourceName = new System.Windows.Forms.Label();
            this.lblTargetGame = new System.Windows.Forms.Label();
            this.cboTargetGame = new System.Windows.Forms.ComboBox();
            this.lblTextureFormat = new System.Windows.Forms.Label();
            this.txtTextureFormat = new System.Windows.Forms.TextBox();
            this.spcMain = new System.Windows.Forms.SplitContainer();
            this.spcExplorer = new System.Windows.Forms.SplitContainer();
            this.tvwTextures = new System.Windows.Forms.TreeView();
            this.cmsTexture = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuContextCopy = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuContextReplace = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuContextExport = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuContextSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuContextFit = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuContextActualSize = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuContextSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuContextProperties = new System.Windows.Forms.ToolStripMenuItem();
            this.tlsExplorer = new System.Windows.Forms.ToolStrip();
            this.tsbExpandAll = new System.Windows.Forms.ToolStripButton();
            this.tsbCollapseAll = new System.Windows.Forms.ToolStripButton();
            this.tsbRefreshExplorer = new System.Windows.Forms.ToolStripButton();
            this.pnlExplorerFilter = new System.Windows.Forms.Panel();
            this.txtExplorerFilter = new System.Windows.Forms.TextBox();
            this.btnClearFilter = new System.Windows.Forms.Button();
            this.lblExplorer = new System.Windows.Forms.Label();
            this.spcPreview = new System.Windows.Forms.SplitContainer();
            this.pnlPreview = new System.Windows.Forms.Panel();
            this.lblPreviewPlaceholder = new System.Windows.Forms.Label();
            this.picTexture = new System.Windows.Forms.PictureBox();
            this.pnlPreviewInformation = new System.Windows.Forms.Panel();
            this.lblPixelPosition = new System.Windows.Forms.Label();
            this.lblPixelColour = new System.Windows.Forms.Label();
            this.pnlPixelColour = new System.Windows.Forms.Panel();
            this.tlsPreview = new System.Windows.Forms.ToolStrip();
            this.tslChannel = new System.Windows.Forms.ToolStripLabel();
            this.tscChannel = new System.Windows.Forms.ToolStripComboBox();
            this.tslMipmap = new System.Windows.Forms.ToolStripLabel();
            this.tscMipmap = new System.Windows.Forms.ToolStripComboBox();
            this.tslZoom = new System.Windows.Forms.ToolStripLabel();
            this.tscZoom = new System.Windows.Forms.ToolStripComboBox();
            this.tsbFit = new System.Windows.Forms.ToolStripButton();
            this.tsbActualSize = new System.Windows.Forms.ToolStripButton();
            this.tsbCheckerboard = new System.Windows.Forms.ToolStripButton();
            this.tsbPixelGrid = new System.Windows.Forms.ToolStripButton();
            this.tabInspector = new System.Windows.Forms.TabControl();
            this.tpgProperties = new System.Windows.Forms.TabPage();
            this.prgTextureProperties = new System.Windows.Forms.PropertyGrid();
            this.tpgChannels = new System.Windows.Forms.TabPage();
            this.grpChannels = new System.Windows.Forms.GroupBox();
            this.chkRed = new System.Windows.Forms.CheckBox();
            this.chkGreen = new System.Windows.Forms.CheckBox();
            this.chkBlue = new System.Windows.Forms.CheckBox();
            this.chkAlpha = new System.Windows.Forms.CheckBox();
            this.chkChannelGrayscale = new System.Windows.Forms.CheckBox();
            this.grpAlpha = new System.Windows.Forms.GroupBox();
            this.btnImportAlpha = new System.Windows.Forms.Button();
            this.btnExportAlpha = new System.Windows.Forms.Button();
            this.btnInvertAlpha = new System.Windows.Forms.Button();
            this.btnRemoveAlpha = new System.Windows.Forms.Button();
            this.lblAlphaThreshold = new System.Windows.Forms.Label();
            this.nudAlphaThreshold = new System.Windows.Forms.NumericUpDown();
            this.btnApplyAlphaThreshold = new System.Windows.Forms.Button();
            this.grpChannelPreview = new System.Windows.Forms.GroupBox();
            this.picChannelPreview = new System.Windows.Forms.PictureBox();
            this.tpgTXI = new System.Windows.Forms.TabPage();
            this.prgTXIProperties = new System.Windows.Forms.PropertyGrid();
            this.pnlTXIActions = new System.Windows.Forms.Panel();
            this.btnLoadTXI = new System.Windows.Forms.Button();
            this.btnSaveTXI = new System.Windows.Forms.Button();
            this.btnApplyTXI = new System.Windows.Forms.Button();
            this.btnResetTXI = new System.Windows.Forms.Button();
            this.tpgConversion = new System.Windows.Forms.TabPage();
            this.grpOutputFormat = new System.Windows.Forms.GroupBox();
            this.lblOutputFormat = new System.Windows.Forms.Label();
            this.cboOutputFormat = new System.Windows.Forms.ComboBox();
            this.lblEncoding = new System.Windows.Forms.Label();
            this.cboEncoding = new System.Windows.Forms.ComboBox();
            this.grpDimensions = new System.Windows.Forms.GroupBox();
            this.lblWidth = new System.Windows.Forms.Label();
            this.nudWidth = new System.Windows.Forms.NumericUpDown();
            this.lblHeight = new System.Windows.Forms.Label();
            this.nudHeight = new System.Windows.Forms.NumericUpDown();
            this.chkMaintainAspectRatio = new System.Windows.Forms.CheckBox();
            this.lblResampling = new System.Windows.Forms.Label();
            this.cboResampling = new System.Windows.Forms.ComboBox();
            this.grpConversionOptions = new System.Windows.Forms.GroupBox();
            this.chkPreserveAlpha = new System.Windows.Forms.CheckBox();
            this.chkPreserveTXI = new System.Windows.Forms.CheckBox();
            this.chkGenerateMipmaps = new System.Windows.Forms.CheckBox();
            this.chkPreserveOriginal = new System.Windows.Forms.CheckBox();
            this.chkValidateOutput = new System.Windows.Forms.CheckBox();
            this.btnApplyConversion = new System.Windows.Forms.Button();
            this.btnResetConversion = new System.Windows.Forms.Button();
            this.tpgDisplay = new System.Windows.Forms.TabPage();
            this.grpBackground = new System.Windows.Forms.GroupBox();
            this.rdoBackgroundCheckerboard = new System.Windows.Forms.RadioButton();
            this.rdoBackgroundBlack = new System.Windows.Forms.RadioButton();
            this.rdoBackgroundWhite = new System.Windows.Forms.RadioButton();
            this.rdoBackgroundCustom = new System.Windows.Forms.RadioButton();
            this.btnBackgroundColour = new System.Windows.Forms.Button();
            this.grpDisplayOptions = new System.Windows.Forms.GroupBox();
            this.chkShowPixelGrid = new System.Windows.Forms.CheckBox();
            this.chkShowTextureBounds = new System.Windows.Forms.CheckBox();
            this.chkShowTransparency = new System.Windows.Forms.CheckBox();
            this.chkSmoothPreview = new System.Windows.Forms.CheckBox();
            this.chkShowPixelInformation = new System.Windows.Forms.CheckBox();
            this.tabDiagnostics = new System.Windows.Forms.TabControl();
            this.tpgMipmaps = new System.Windows.Forms.TabPage();
            this.spcMipmaps = new System.Windows.Forms.SplitContainer();
            this.lvwMipmaps = new System.Windows.Forms.ListView();
            this.colMipmapLevel = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colMipmapWidth = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colMipmapHeight = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colMipmapSize = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colMipmapOffset = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colMipmapStatus = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.flpMipmapPreviews = new System.Windows.Forms.FlowLayoutPanel();
            this.tlsMipmaps = new System.Windows.Forms.ToolStrip();
            this.tsbGenerateMipmaps = new System.Windows.Forms.ToolStripButton();
            this.tsbRegenerateMipmaps = new System.Windows.Forms.ToolStripButton();
            this.tsbReplaceMipmap = new System.Windows.Forms.ToolStripButton();
            this.tsbRemoveMipmaps = new System.Windows.Forms.ToolStripButton();
            this.tsbExportMipmap = new System.Windows.Forms.ToolStripButton();
            this.tpgHistogram = new System.Windows.Forms.TabPage();
            this.spcHistogram = new System.Windows.Forms.SplitContainer();
            this.pnlHistogram = new System.Windows.Forms.Panel();
            this.lblHistogramPlaceholder = new System.Windows.Forms.Label();
            this.prgHistogramStatistics = new System.Windows.Forms.PropertyGrid();
            this.tlsHistogram = new System.Windows.Forms.ToolStrip();
            this.tscHistogramChannel = new System.Windows.Forms.ToolStripComboBox();
            this.tsbRefreshHistogram = new System.Windows.Forms.ToolStripButton();
            this.tsbExportHistogram = new System.Windows.Forms.ToolStripButton();
            this.tpgCubeMaps = new System.Windows.Forms.TabPage();
            this.lvwCubeFaces = new System.Windows.Forms.ListView();
            this.colCubeFace = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colCubeWidth = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colCubeHeight = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colCubeMipmaps = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colCubeStatus = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tlsCubeMaps = new System.Windows.Forms.ToolStrip();
            this.tsbImportCubeFace = new System.Windows.Forms.ToolStripButton();
            this.tsbExportCubeFace = new System.Windows.Forms.ToolStripButton();
            this.tsbValidateCubeMap = new System.Windows.Forms.ToolStripButton();
            this.tpgTXISource = new System.Windows.Forms.TabPage();
            this.rtbTXISource = new System.Windows.Forms.RichTextBox();
            this.tlsTXISource = new System.Windows.Forms.ToolStrip();
            this.tsbLoadTXISource = new System.Windows.Forms.ToolStripButton();
            this.tsbSaveTXISource = new System.Windows.Forms.ToolStripButton();
            this.tsbValidateTXI = new System.Windows.Forms.ToolStripButton();
            this.tsbApplyTXISource = new System.Windows.Forms.ToolStripButton();
            this.tpgValidation = new System.Windows.Forms.TabPage();
            this.lvwValidation = new System.Windows.Forms.ListView();
            this.colValidationSeverity = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colValidationCode = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colValidationResource = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colValidationDescription = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tlsValidation = new System.Windows.Forms.ToolStrip();
            this.tsbRunValidation = new System.Windows.Forms.ToolStripButton();
            this.tsbClearValidation = new System.Windows.Forms.ToolStripButton();
            this.tsbExportValidation = new System.Windows.Forms.ToolStripButton();
            this.tpgOutput = new System.Windows.Forms.TabPage();
            this.rtbOutput = new System.Windows.Forms.RichTextBox();
            this.tlsOutput = new System.Windows.Forms.ToolStrip();
            this.tsbClearOutput = new System.Windows.Forms.ToolStripButton();
            this.tsbSaveOutput = new System.Windows.Forms.ToolStripButton();
            this.imgMipmaps = new System.Windows.Forms.ImageList(this.components);
            this.stsMain = new System.Windows.Forms.StatusStrip();
            this.stlStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlDimensions = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlEncoding = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlMipmaps = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlAlpha = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlZoom = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlModified = new System.Windows.Forms.ToolStripStatusLabel();
            this.stpProgress = new System.Windows.Forms.ToolStripProgressBar();
            this.ttpEditor = new System.Windows.Forms.ToolTip(this.components);
            this.erpEditor = new System.Windows.Forms.ErrorProvider(this.components);
            this.mnuMain.SuspendLayout();
            this.tlsMain.SuspendLayout();
            this.pnlTextureInformation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcMain)).BeginInit();
            this.spcMain.Panel1.SuspendLayout();
            this.spcMain.Panel2.SuspendLayout();
            this.spcMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcExplorer)).BeginInit();
            this.spcExplorer.Panel1.SuspendLayout();
            this.spcExplorer.Panel2.SuspendLayout();
            this.spcExplorer.SuspendLayout();
            this.cmsTexture.SuspendLayout();
            this.tlsExplorer.SuspendLayout();
            this.pnlExplorerFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcPreview)).BeginInit();
            this.spcPreview.Panel1.SuspendLayout();
            this.spcPreview.Panel2.SuspendLayout();
            this.spcPreview.SuspendLayout();
            this.pnlPreview.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picTexture)).BeginInit();
            this.pnlPreviewInformation.SuspendLayout();
            this.tlsPreview.SuspendLayout();
            this.tabInspector.SuspendLayout();
            this.tpgProperties.SuspendLayout();
            this.tpgChannels.SuspendLayout();
            this.grpChannels.SuspendLayout();
            this.grpAlpha.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAlphaThreshold)).BeginInit();
            this.grpChannelPreview.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picChannelPreview)).BeginInit();
            this.tpgTXI.SuspendLayout();
            this.pnlTXIActions.SuspendLayout();
            this.tpgConversion.SuspendLayout();
            this.grpOutputFormat.SuspendLayout();
            this.grpDimensions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudWidth)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudHeight)).BeginInit();
            this.grpConversionOptions.SuspendLayout();
            this.tpgDisplay.SuspendLayout();
            this.grpBackground.SuspendLayout();
            this.grpDisplayOptions.SuspendLayout();
            this.tabDiagnostics.SuspendLayout();
            this.tpgMipmaps.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcMipmaps)).BeginInit();
            this.spcMipmaps.Panel1.SuspendLayout();
            this.spcMipmaps.Panel2.SuspendLayout();
            this.spcMipmaps.SuspendLayout();
            this.tlsMipmaps.SuspendLayout();
            this.tpgHistogram.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcHistogram)).BeginInit();
            this.spcHistogram.Panel1.SuspendLayout();
            this.spcHistogram.Panel2.SuspendLayout();
            this.spcHistogram.SuspendLayout();
            this.pnlHistogram.SuspendLayout();
            this.tlsHistogram.SuspendLayout();
            this.tpgCubeMaps.SuspendLayout();
            this.tlsCubeMaps.SuspendLayout();
            this.tpgTXISource.SuspendLayout();
            this.tlsTXISource.SuspendLayout();
            this.tpgValidation.SuspendLayout();
            this.tlsValidation.SuspendLayout();
            this.tpgOutput.SuspendLayout();
            this.tlsOutput.SuspendLayout();
            this.stsMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.erpEditor)).BeginInit();
            this.SuspendLayout();
            // 
            // ofdTexture
            // 
            this.ofdTexture.Filter = "Odyssey Textures (*.tpc;*.tga)|*.tpc;*.tga|TPC Textures (*.tpc)|*.tpc|TGA Texture" +
    "s (*.tga)|*.tga|All Files (*.*)|*.*";
            this.ofdTexture.RestoreDirectory = true;
            this.ofdTexture.Title = "Open Odyssey Texture";
            // 
            // sfdTexture
            // 
            this.sfdTexture.DefaultExt = "tpc";
            this.sfdTexture.Filter = "TPC Texture (*.tpc)|*.tpc|TGA Texture (*.tga)|*.tga";
            this.sfdTexture.RestoreDirectory = true;
            this.sfdTexture.Title = "Save Odyssey Texture";
            // 
            // ofdImportTexture
            // 
            this.ofdImportTexture.Filter = "Texture Files (*.tpc;*.tga;*.dds;*.png;*.bmp;*.jpg;*.jpeg)|*.tpc;*.tga;*.dds;*.pn" +
    "g;*.bmp;*.jpg;*.jpeg|All Files (*.*)|*.*";
            this.ofdImportTexture.RestoreDirectory = true;
            this.ofdImportTexture.Title = "Import Texture";
            // 
            // sfdExportTexture
            // 
            this.sfdExportTexture.DefaultExt = "png";
            this.sfdExportTexture.Filter = "PNG Image (*.png)|*.png|TGA Image (*.tga)|*.tga|DDS Texture (*.dds)|*.dds|Bitmap " +
    "Image (*.bmp)|*.bmp|JPEG Image (*.jpg)|*.jpg|TPC Texture (*.tpc)|*.tpc";
            this.sfdExportTexture.RestoreDirectory = true;
            this.sfdExportTexture.Title = "Export Texture";
            // 
            // ofdTXI
            // 
            this.ofdTXI.Filter = "Texture Information (*.txi)|*.txi|Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            this.ofdTXI.RestoreDirectory = true;
            this.ofdTXI.Title = "Open TXI Metadata";
            // 
            // sfdTXI
            // 
            this.sfdTXI.DefaultExt = "txi";
            this.sfdTXI.Filter = "Texture Information (*.txi)|*.txi|Text Files (*.txt)|*.txt";
            this.sfdTXI.RestoreDirectory = true;
            this.sfdTXI.Title = "Save TXI Metadata";
            // 
            // ofdAlpha
            // 
            this.ofdAlpha.Filter = "Image Files (*.png;*.tga;*.bmp)|*.png;*.tga;*.bmp|All Files (*.*)|*.*";
            this.ofdAlpha.RestoreDirectory = true;
            this.ofdAlpha.Title = "Import Alpha Channel";
            // 
            // sfdAlpha
            // 
            this.sfdAlpha.DefaultExt = "png";
            this.sfdAlpha.Filter = "PNG Image (*.png)|*.png|TGA Image (*.tga)|*.tga|Bitmap Image (*.bmp)|*.bmp";
            this.sfdAlpha.RestoreDirectory = true;
            this.sfdAlpha.Title = "Export Alpha Channel";
            // 
            // sfdReport
            // 
            this.sfdReport.DefaultExt = "txt";
            this.sfdReport.FileName = "TextureValidationReport";
            this.sfdReport.Filter = "Text Report (*.txt)|*.txt|CSV Report (*.csv)|*.csv|XML Report (*.xml)|*.xml";
            this.sfdReport.RestoreDirectory = true;
            // 
            // sfdOutput
            // 
            this.sfdOutput.DefaultExt = "log";
            this.sfdOutput.FileName = "OdysseyTextureEditor";
            this.sfdOutput.Filter = "Log File (*.log)|*.log|Text File (*.txt)|*.txt";
            this.sfdOutput.RestoreDirectory = true;
            // 
            // dlgBackgroundColour
            // 
            this.dlgBackgroundColour.Color = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(32)))), ((int)(((byte)(35)))));
            this.dlgBackgroundColour.FullOpen = true;
            // 
            // bgwTexture
            // 
            this.bgwTexture.WorkerReportsProgress = true;
            this.bgwTexture.WorkerSupportsCancellation = true;
            // 
            // mnuMain
            // 
            this.mnuMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuFile,
            this.mnuEdit,
            this.mnuTexture,
            this.mnuChannels,
            this.mnuMipmaps,
            this.mnuView,
            this.mnuTools});
            this.mnuMain.Location = new System.Drawing.Point(0, 0);
            this.mnuMain.Name = "mnuMain";
            this.mnuMain.Size = new System.Drawing.Size(1206, 24);
            this.mnuMain.TabIndex = 4;
            // 
            // mnuFile
            // 
            this.mnuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuFileNew,
            this.mnuFileOpen,
            this.mnuFileSave,
            this.mnuFileSaveAs,
            this.mnuFileSeparator1,
            this.mnuFileImport,
            this.mnuFileExport,
            this.mnuFileSeparator2,
            this.mnuFileClose});
            this.mnuFile.Name = "mnuFile";
            this.mnuFile.Size = new System.Drawing.Size(37, 20);
            this.mnuFile.Text = "&File";
            // 
            // mnuFileNew
            // 
            this.mnuFileNew.Name = "mnuFileNew";
            this.mnuFileNew.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N)));
            this.mnuFileNew.Size = new System.Drawing.Size(196, 22);
            this.mnuFileNew.Text = "&New Texture";
            // 
            // mnuFileOpen
            // 
            this.mnuFileOpen.Name = "mnuFileOpen";
            this.mnuFileOpen.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O)));
            this.mnuFileOpen.Size = new System.Drawing.Size(196, 22);
            this.mnuFileOpen.Text = "&Open Texture...";
            // 
            // mnuFileSave
            // 
            this.mnuFileSave.Name = "mnuFileSave";
            this.mnuFileSave.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
            this.mnuFileSave.Size = new System.Drawing.Size(196, 22);
            this.mnuFileSave.Text = "&Save";
            // 
            // mnuFileSaveAs
            // 
            this.mnuFileSaveAs.Name = "mnuFileSaveAs";
            this.mnuFileSaveAs.Size = new System.Drawing.Size(196, 22);
            this.mnuFileSaveAs.Text = "Save &As...";
            // 
            // mnuFileSeparator1
            // 
            this.mnuFileSeparator1.Name = "mnuFileSeparator1";
            this.mnuFileSeparator1.Size = new System.Drawing.Size(193, 6);
            // 
            // mnuFileImport
            // 
            this.mnuFileImport.Name = "mnuFileImport";
            this.mnuFileImport.Size = new System.Drawing.Size(196, 22);
            this.mnuFileImport.Text = "Import Texture...";
            // 
            // mnuFileExport
            // 
            this.mnuFileExport.Name = "mnuFileExport";
            this.mnuFileExport.Size = new System.Drawing.Size(196, 22);
            this.mnuFileExport.Text = "Export Texture...";
            // 
            // mnuFileSeparator2
            // 
            this.mnuFileSeparator2.Name = "mnuFileSeparator2";
            this.mnuFileSeparator2.Size = new System.Drawing.Size(193, 6);
            // 
            // mnuFileClose
            // 
            this.mnuFileClose.Name = "mnuFileClose";
            this.mnuFileClose.Size = new System.Drawing.Size(196, 22);
            this.mnuFileClose.Text = "&Close";
            // 
            // mnuEdit
            // 
            this.mnuEdit.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuEditUndo,
            this.mnuEditRedo,
            this.mnuEditSeparator1,
            this.mnuEditCopy,
            this.mnuEditPaste,
            this.mnuEditReplace});
            this.mnuEdit.Name = "mnuEdit";
            this.mnuEdit.Size = new System.Drawing.Size(39, 20);
            this.mnuEdit.Text = "&Edit";
            // 
            // mnuEditUndo
            // 
            this.mnuEditUndo.Name = "mnuEditUndo";
            this.mnuEditUndo.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Z)));
            this.mnuEditUndo.Size = new System.Drawing.Size(160, 22);
            this.mnuEditUndo.Text = "Undo";
            // 
            // mnuEditRedo
            // 
            this.mnuEditRedo.Name = "mnuEditRedo";
            this.mnuEditRedo.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Y)));
            this.mnuEditRedo.Size = new System.Drawing.Size(160, 22);
            this.mnuEditRedo.Text = "Redo";
            // 
            // mnuEditSeparator1
            // 
            this.mnuEditSeparator1.Name = "mnuEditSeparator1";
            this.mnuEditSeparator1.Size = new System.Drawing.Size(157, 6);
            // 
            // mnuEditCopy
            // 
            this.mnuEditCopy.Name = "mnuEditCopy";
            this.mnuEditCopy.Size = new System.Drawing.Size(160, 22);
            this.mnuEditCopy.Text = "Copy Image";
            // 
            // mnuEditPaste
            // 
            this.mnuEditPaste.Name = "mnuEditPaste";
            this.mnuEditPaste.Size = new System.Drawing.Size(160, 22);
            this.mnuEditPaste.Text = "Paste Image";
            // 
            // mnuEditReplace
            // 
            this.mnuEditReplace.Name = "mnuEditReplace";
            this.mnuEditReplace.Size = new System.Drawing.Size(160, 22);
            this.mnuEditReplace.Text = "Replace Image...";
            // 
            // mnuTexture
            // 
            this.mnuTexture.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuTextureResize,
            this.mnuTextureCrop,
            this.mnuTextureRotateLeft,
            this.mnuTextureRotateRight,
            this.mnuTextureFlipHorizontal,
            this.mnuTextureFlipVertical,
            this.mnuTextureSeparator1,
            this.mnuTextureConvert,
            this.mnuTextureProperties});
            this.mnuTexture.Name = "mnuTexture";
            this.mnuTexture.Size = new System.Drawing.Size(57, 20);
            this.mnuTexture.Text = "&Texture";
            // 
            // mnuTextureResize
            // 
            this.mnuTextureResize.Name = "mnuTextureResize";
            this.mnuTextureResize.Size = new System.Drawing.Size(168, 22);
            this.mnuTextureResize.Text = "Resize Texture...";
            // 
            // mnuTextureCrop
            // 
            this.mnuTextureCrop.Name = "mnuTextureCrop";
            this.mnuTextureCrop.Size = new System.Drawing.Size(168, 22);
            this.mnuTextureCrop.Text = "Crop Texture...";
            // 
            // mnuTextureRotateLeft
            // 
            this.mnuTextureRotateLeft.Name = "mnuTextureRotateLeft";
            this.mnuTextureRotateLeft.Size = new System.Drawing.Size(168, 22);
            this.mnuTextureRotateLeft.Text = "Rotate Left";
            // 
            // mnuTextureRotateRight
            // 
            this.mnuTextureRotateRight.Name = "mnuTextureRotateRight";
            this.mnuTextureRotateRight.Size = new System.Drawing.Size(168, 22);
            this.mnuTextureRotateRight.Text = "Rotate Right";
            // 
            // mnuTextureFlipHorizontal
            // 
            this.mnuTextureFlipHorizontal.Name = "mnuTextureFlipHorizontal";
            this.mnuTextureFlipHorizontal.Size = new System.Drawing.Size(168, 22);
            this.mnuTextureFlipHorizontal.Text = "Flip Horizontal";
            // 
            // mnuTextureFlipVertical
            // 
            this.mnuTextureFlipVertical.Name = "mnuTextureFlipVertical";
            this.mnuTextureFlipVertical.Size = new System.Drawing.Size(168, 22);
            this.mnuTextureFlipVertical.Text = "Flip Vertical";
            // 
            // mnuTextureSeparator1
            // 
            this.mnuTextureSeparator1.Name = "mnuTextureSeparator1";
            this.mnuTextureSeparator1.Size = new System.Drawing.Size(165, 6);
            // 
            // mnuTextureConvert
            // 
            this.mnuTextureConvert.Name = "mnuTextureConvert";
            this.mnuTextureConvert.Size = new System.Drawing.Size(168, 22);
            this.mnuTextureConvert.Text = "Convert Texture...";
            // 
            // mnuTextureProperties
            // 
            this.mnuTextureProperties.Name = "mnuTextureProperties";
            this.mnuTextureProperties.Size = new System.Drawing.Size(168, 22);
            this.mnuTextureProperties.Text = "Texture Properties";
            // 
            // mnuChannels
            // 
            this.mnuChannels.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuChannelsRGBA,
            this.mnuChannelsRGB,
            this.mnuChannelsRed,
            this.mnuChannelsGreen,
            this.mnuChannelsBlue,
            this.mnuChannelsAlpha,
            this.mnuChannelsSeparator1,
            this.mnuChannelsImportAlpha,
            this.mnuChannelsExportAlpha,
            this.mnuChannelsInvertAlpha,
            this.mnuChannelsRemoveAlpha});
            this.mnuChannels.Name = "mnuChannels";
            this.mnuChannels.Size = new System.Drawing.Size(68, 20);
            this.mnuChannels.Text = "&Channels";
            // 
            // mnuChannelsRGBA
            // 
            this.mnuChannelsRGBA.Checked = true;
            this.mnuChannelsRGBA.CheckState = System.Windows.Forms.CheckState.Checked;
            this.mnuChannelsRGBA.Name = "mnuChannelsRGBA";
            this.mnuChannelsRGBA.Size = new System.Drawing.Size(200, 22);
            this.mnuChannelsRGBA.Text = "RGBA";
            // 
            // mnuChannelsRGB
            // 
            this.mnuChannelsRGB.Name = "mnuChannelsRGB";
            this.mnuChannelsRGB.Size = new System.Drawing.Size(200, 22);
            this.mnuChannelsRGB.Text = "RGB";
            // 
            // mnuChannelsRed
            // 
            this.mnuChannelsRed.Name = "mnuChannelsRed";
            this.mnuChannelsRed.Size = new System.Drawing.Size(200, 22);
            this.mnuChannelsRed.Text = "Red Channel";
            // 
            // mnuChannelsGreen
            // 
            this.mnuChannelsGreen.Name = "mnuChannelsGreen";
            this.mnuChannelsGreen.Size = new System.Drawing.Size(200, 22);
            this.mnuChannelsGreen.Text = "Green Channel";
            // 
            // mnuChannelsBlue
            // 
            this.mnuChannelsBlue.Name = "mnuChannelsBlue";
            this.mnuChannelsBlue.Size = new System.Drawing.Size(200, 22);
            this.mnuChannelsBlue.Text = "Blue Channel";
            // 
            // mnuChannelsAlpha
            // 
            this.mnuChannelsAlpha.Name = "mnuChannelsAlpha";
            this.mnuChannelsAlpha.Size = new System.Drawing.Size(200, 22);
            this.mnuChannelsAlpha.Text = "Alpha Channel";
            // 
            // mnuChannelsSeparator1
            // 
            this.mnuChannelsSeparator1.Name = "mnuChannelsSeparator1";
            this.mnuChannelsSeparator1.Size = new System.Drawing.Size(197, 6);
            // 
            // mnuChannelsImportAlpha
            // 
            this.mnuChannelsImportAlpha.Name = "mnuChannelsImportAlpha";
            this.mnuChannelsImportAlpha.Size = new System.Drawing.Size(200, 22);
            this.mnuChannelsImportAlpha.Text = "Import Alpha Channel...";
            // 
            // mnuChannelsExportAlpha
            // 
            this.mnuChannelsExportAlpha.Name = "mnuChannelsExportAlpha";
            this.mnuChannelsExportAlpha.Size = new System.Drawing.Size(200, 22);
            this.mnuChannelsExportAlpha.Text = "Export Alpha Channel...";
            // 
            // mnuChannelsInvertAlpha
            // 
            this.mnuChannelsInvertAlpha.Name = "mnuChannelsInvertAlpha";
            this.mnuChannelsInvertAlpha.Size = new System.Drawing.Size(200, 22);
            this.mnuChannelsInvertAlpha.Text = "Invert Alpha Channel";
            // 
            // mnuChannelsRemoveAlpha
            // 
            this.mnuChannelsRemoveAlpha.Name = "mnuChannelsRemoveAlpha";
            this.mnuChannelsRemoveAlpha.Size = new System.Drawing.Size(200, 22);
            this.mnuChannelsRemoveAlpha.Text = "Remove Alpha Channel";
            // 
            // mnuMipmaps
            // 
            this.mnuMipmaps.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuMipmapsGenerate,
            this.mnuMipmapsRegenerate,
            this.mnuMipmapsRemove,
            this.mnuMipmapsReplace,
            this.mnuMipmapsExport});
            this.mnuMipmaps.Name = "mnuMipmaps";
            this.mnuMipmaps.Size = new System.Drawing.Size(69, 20);
            this.mnuMipmaps.Text = "&Mipmaps";
            // 
            // mnuMipmapsGenerate
            // 
            this.mnuMipmapsGenerate.Name = "mnuMipmapsGenerate";
            this.mnuMipmapsGenerate.Size = new System.Drawing.Size(227, 22);
            this.mnuMipmapsGenerate.Text = "Generate Mipmaps...";
            // 
            // mnuMipmapsRegenerate
            // 
            this.mnuMipmapsRegenerate.Name = "mnuMipmapsRegenerate";
            this.mnuMipmapsRegenerate.Size = new System.Drawing.Size(227, 22);
            this.mnuMipmapsRegenerate.Text = "Regenerate Mipmaps";
            // 
            // mnuMipmapsRemove
            // 
            this.mnuMipmapsRemove.Name = "mnuMipmapsRemove";
            this.mnuMipmapsRemove.Size = new System.Drawing.Size(227, 22);
            this.mnuMipmapsRemove.Text = "Remove Generated Mipmaps";
            // 
            // mnuMipmapsReplace
            // 
            this.mnuMipmapsReplace.Name = "mnuMipmapsReplace";
            this.mnuMipmapsReplace.Size = new System.Drawing.Size(227, 22);
            this.mnuMipmapsReplace.Text = "Replace Selected Mipmap...";
            // 
            // mnuMipmapsExport
            // 
            this.mnuMipmapsExport.Name = "mnuMipmapsExport";
            this.mnuMipmapsExport.Size = new System.Drawing.Size(227, 22);
            this.mnuMipmapsExport.Text = "Export Selected Mipmap...";
            // 
            // mnuView
            // 
            this.mnuView.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuViewZoomIn,
            this.mnuViewZoomOut,
            this.mnuViewActualSize,
            this.mnuViewFit,
            this.mnuViewSeparator1,
            this.mnuViewCheckerboard,
            this.mnuViewPixelGrid,
            this.mnuViewHistogram});
            this.mnuView.Name = "mnuView";
            this.mnuView.Size = new System.Drawing.Size(44, 20);
            this.mnuView.Text = "&View";
            // 
            // mnuViewZoomIn
            // 
            this.mnuViewZoomIn.Name = "mnuViewZoomIn";
            this.mnuViewZoomIn.Size = new System.Drawing.Size(215, 22);
            this.mnuViewZoomIn.Text = "Zoom In";
            // 
            // mnuViewZoomOut
            // 
            this.mnuViewZoomOut.Name = "mnuViewZoomOut";
            this.mnuViewZoomOut.Size = new System.Drawing.Size(215, 22);
            this.mnuViewZoomOut.Text = "Zoom Out";
            // 
            // mnuViewActualSize
            // 
            this.mnuViewActualSize.Name = "mnuViewActualSize";
            this.mnuViewActualSize.Size = new System.Drawing.Size(215, 22);
            this.mnuViewActualSize.Text = "Actual Size";
            // 
            // mnuViewFit
            // 
            this.mnuViewFit.Name = "mnuViewFit";
            this.mnuViewFit.Size = new System.Drawing.Size(215, 22);
            this.mnuViewFit.Text = "Fit to Viewport";
            // 
            // mnuViewSeparator1
            // 
            this.mnuViewSeparator1.Name = "mnuViewSeparator1";
            this.mnuViewSeparator1.Size = new System.Drawing.Size(212, 6);
            // 
            // mnuViewCheckerboard
            // 
            this.mnuViewCheckerboard.Checked = true;
            this.mnuViewCheckerboard.CheckOnClick = true;
            this.mnuViewCheckerboard.CheckState = System.Windows.Forms.CheckState.Checked;
            this.mnuViewCheckerboard.Name = "mnuViewCheckerboard";
            this.mnuViewCheckerboard.Size = new System.Drawing.Size(215, 22);
            this.mnuViewCheckerboard.Text = "Checkerboard Background";
            // 
            // mnuViewPixelGrid
            // 
            this.mnuViewPixelGrid.CheckOnClick = true;
            this.mnuViewPixelGrid.Name = "mnuViewPixelGrid";
            this.mnuViewPixelGrid.Size = new System.Drawing.Size(215, 22);
            this.mnuViewPixelGrid.Text = "Pixel Grid";
            // 
            // mnuViewHistogram
            // 
            this.mnuViewHistogram.Name = "mnuViewHistogram";
            this.mnuViewHistogram.Size = new System.Drawing.Size(215, 22);
            this.mnuViewHistogram.Text = "Histogram";
            // 
            // mnuTools
            // 
            this.mnuTools.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuToolsValidate,
            this.mnuToolsEditTXI,
            this.mnuToolsBatchConvert,
            this.mnuToolsExportReport});
            this.mnuTools.Name = "mnuTools";
            this.mnuTools.Size = new System.Drawing.Size(46, 20);
            this.mnuTools.Text = "&Tools";
            // 
            // mnuToolsValidate
            // 
            this.mnuToolsValidate.Name = "mnuToolsValidate";
            this.mnuToolsValidate.Size = new System.Drawing.Size(217, 22);
            this.mnuToolsValidate.Text = "Validate Texture";
            // 
            // mnuToolsEditTXI
            // 
            this.mnuToolsEditTXI.Name = "mnuToolsEditTXI";
            this.mnuToolsEditTXI.Size = new System.Drawing.Size(217, 22);
            this.mnuToolsEditTXI.Text = "Edit TXI Metadata";
            // 
            // mnuToolsBatchConvert
            // 
            this.mnuToolsBatchConvert.Name = "mnuToolsBatchConvert";
            this.mnuToolsBatchConvert.Size = new System.Drawing.Size(217, 22);
            this.mnuToolsBatchConvert.Text = "Batch Texture Conversion...";
            // 
            // mnuToolsExportReport
            // 
            this.mnuToolsExportReport.Name = "mnuToolsExportReport";
            this.mnuToolsExportReport.Size = new System.Drawing.Size(217, 22);
            this.mnuToolsExportReport.Text = "Export Texture Report...";
            // 
            // tlsMain
            // 
            this.tlsMain.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbNew,
            this.tsbOpen,
            this.tsbSave,
            this.tsbSaveAs,
            this.tlsSeparator1,
            this.tsbImport,
            this.tsbExport,
            this.tlsSeparator2,
            this.tsbUndo,
            this.tsbRedo,
            this.tlsSeparator3,
            this.tsbResize,
            this.tsbConvert,
            this.tsbValidate});
            this.tlsMain.Location = new System.Drawing.Point(0, 24);
            this.tlsMain.Name = "tlsMain";
            this.tlsMain.Size = new System.Drawing.Size(1206, 25);
            this.tlsMain.TabIndex = 3;
            // 
            // tsbNew
            // 
            this.tsbNew.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbNew.Name = "tsbNew";
            this.tsbNew.Size = new System.Drawing.Size(35, 22);
            this.tsbNew.Text = "New";
            // 
            // tsbOpen
            // 
            this.tsbOpen.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbOpen.Name = "tsbOpen";
            this.tsbOpen.Size = new System.Drawing.Size(40, 22);
            this.tsbOpen.Text = "Open";
            // 
            // tsbSave
            // 
            this.tsbSave.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbSave.Name = "tsbSave";
            this.tsbSave.Size = new System.Drawing.Size(35, 22);
            this.tsbSave.Text = "Save";
            // 
            // tsbSaveAs
            // 
            this.tsbSaveAs.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbSaveAs.Name = "tsbSaveAs";
            this.tsbSaveAs.Size = new System.Drawing.Size(51, 22);
            this.tsbSaveAs.Text = "Save As";
            // 
            // tlsSeparator1
            // 
            this.tlsSeparator1.Name = "tlsSeparator1";
            this.tlsSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // tsbImport
            // 
            this.tsbImport.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbImport.Name = "tsbImport";
            this.tsbImport.Size = new System.Drawing.Size(47, 22);
            this.tsbImport.Text = "Import";
            // 
            // tsbExport
            // 
            this.tsbExport.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbExport.Name = "tsbExport";
            this.tsbExport.Size = new System.Drawing.Size(45, 22);
            this.tsbExport.Text = "Export";
            // 
            // tlsSeparator2
            // 
            this.tlsSeparator2.Name = "tlsSeparator2";
            this.tlsSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // tsbUndo
            // 
            this.tsbUndo.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbUndo.Name = "tsbUndo";
            this.tsbUndo.Size = new System.Drawing.Size(40, 22);
            this.tsbUndo.Text = "Undo";
            // 
            // tsbRedo
            // 
            this.tsbRedo.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRedo.Name = "tsbRedo";
            this.tsbRedo.Size = new System.Drawing.Size(38, 22);
            this.tsbRedo.Text = "Redo";
            // 
            // tlsSeparator3
            // 
            this.tlsSeparator3.Name = "tlsSeparator3";
            this.tlsSeparator3.Size = new System.Drawing.Size(6, 25);
            // 
            // tsbResize
            // 
            this.tsbResize.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbResize.Name = "tsbResize";
            this.tsbResize.Size = new System.Drawing.Size(43, 22);
            this.tsbResize.Text = "Resize";
            // 
            // tsbConvert
            // 
            this.tsbConvert.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbConvert.Name = "tsbConvert";
            this.tsbConvert.Size = new System.Drawing.Size(53, 22);
            this.tsbConvert.Text = "Convert";
            // 
            // tsbValidate
            // 
            this.tsbValidate.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbValidate.Name = "tsbValidate";
            this.tsbValidate.Size = new System.Drawing.Size(52, 22);
            this.tsbValidate.Text = "Validate";
            // 
            // pnlTextureInformation
            // 
            this.pnlTextureInformation.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlTextureInformation.BackColor = System.Drawing.Color.White;
            this.pnlTextureInformation.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTextureInformation.Controls.Add(this.lblResourceName);
            this.pnlTextureInformation.Controls.Add(this.lblTargetGame);
            this.pnlTextureInformation.Controls.Add(this.cboTargetGame);
            this.pnlTextureInformation.Controls.Add(this.lblTextureFormat);
            this.pnlTextureInformation.Controls.Add(this.txtTextureFormat);
            this.pnlTextureInformation.Location = new System.Drawing.Point(8, 58);
            this.pnlTextureInformation.Name = "pnlTextureInformation";
            this.pnlTextureInformation.Size = new System.Drawing.Size(1190, 38);
            this.pnlTextureInformation.TabIndex = 2;
            // 
            // lblResourceName
            // 
            this.lblResourceName.AutoEllipsis = true;
            this.lblResourceName.Location = new System.Drawing.Point(10, 10);
            this.lblResourceName.Name = "lblResourceName";
            this.lblResourceName.Size = new System.Drawing.Size(300, 18);
            this.lblResourceName.TabIndex = 0;
            this.lblResourceName.Text = "Texture: No texture loaded";
            // 
            // lblTargetGame
            // 
            this.lblTargetGame.AutoSize = true;
            this.lblTargetGame.Location = new System.Drawing.Point(320, 11);
            this.lblTargetGame.Name = "lblTargetGame";
            this.lblTargetGame.Size = new System.Drawing.Size(72, 13);
            this.lblTargetGame.TabIndex = 1;
            this.lblTargetGame.Text = "Target Game:";
            // 
            // cboTargetGame
            // 
            this.cboTargetGame.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTargetGame.Items.AddRange(new object[] {
            "Automatic / Unspecified",
            "Knights of the Old Republic",
            "Knights of the Old Republic II"});
            this.cboTargetGame.Location = new System.Drawing.Point(400, 7);
            this.cboTargetGame.Name = "cboTargetGame";
            this.cboTargetGame.Size = new System.Drawing.Size(230, 21);
            this.cboTargetGame.TabIndex = 2;
            // 
            // lblTextureFormat
            // 
            this.lblTextureFormat.AutoSize = true;
            this.lblTextureFormat.Location = new System.Drawing.Point(646, 11);
            this.lblTextureFormat.Name = "lblTextureFormat";
            this.lblTextureFormat.Size = new System.Drawing.Size(42, 13);
            this.lblTextureFormat.TabIndex = 3;
            this.lblTextureFormat.Text = "Format:";
            // 
            // txtTextureFormat
            // 
            this.txtTextureFormat.Location = new System.Drawing.Point(700, 7);
            this.txtTextureFormat.Name = "txtTextureFormat";
            this.txtTextureFormat.ReadOnly = true;
            this.txtTextureFormat.Size = new System.Drawing.Size(180, 20);
            this.txtTextureFormat.TabIndex = 4;
            this.txtTextureFormat.Text = "Not loaded";
            // 
            // spcMain
            // 
            this.spcMain.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.spcMain.Location = new System.Drawing.Point(8, 104);
            this.spcMain.Name = "spcMain";
            this.spcMain.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // spcMain.Panel1
            // 
            this.spcMain.Panel1.Controls.Add(this.spcExplorer);
            this.spcMain.Panel1MinSize = 200;
            // 
            // spcMain.Panel2
            // 
            this.spcMain.Panel2.Controls.Add(this.tabDiagnostics);
            this.spcMain.Panel2MinSize = 110;
            this.spcMain.Size = new System.Drawing.Size(1190, 586);
            this.spcMain.SplitterDistance = 400;
            this.spcMain.SplitterWidth = 6;
            this.spcMain.TabIndex = 1;
            // 
            // spcExplorer
            // 
            this.spcExplorer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spcExplorer.Location = new System.Drawing.Point(0, 0);
            this.spcExplorer.Name = "spcExplorer";
            // 
            // spcExplorer.Panel1
            // 
            this.spcExplorer.Panel1.Controls.Add(this.tvwTextures);
            this.spcExplorer.Panel1.Controls.Add(this.tlsExplorer);
            this.spcExplorer.Panel1.Controls.Add(this.pnlExplorerFilter);
            this.spcExplorer.Panel1.Controls.Add(this.lblExplorer);
            this.spcExplorer.Panel1MinSize = 150;
            // 
            // spcExplorer.Panel2
            // 
            this.spcExplorer.Panel2.Controls.Add(this.spcPreview);
            this.spcExplorer.Panel2MinSize = 560;
            this.spcExplorer.Size = new System.Drawing.Size(1190, 400);
            this.spcExplorer.SplitterDistance = 207;
            this.spcExplorer.SplitterWidth = 6;
            this.spcExplorer.TabIndex = 0;
            // 
            // tvwTextures
            // 
            this.tvwTextures.ContextMenuStrip = this.cmsTexture;
            this.tvwTextures.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tvwTextures.HideSelection = false;
            this.tvwTextures.Location = new System.Drawing.Point(0, 56);
            this.tvwTextures.Name = "tvwTextures";
            this.tvwTextures.ShowNodeToolTips = true;
            this.tvwTextures.Size = new System.Drawing.Size(207, 319);
            this.tvwTextures.TabIndex = 0;
            // 
            // cmsTexture
            // 
            this.cmsTexture.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuContextCopy,
            this.mnuContextReplace,
            this.mnuContextExport,
            this.mnuContextSeparator1,
            this.mnuContextFit,
            this.mnuContextActualSize,
            this.mnuContextSeparator2,
            this.mnuContextProperties});
            this.cmsTexture.Name = "cmsTexture";
            this.cmsTexture.Size = new System.Drawing.Size(169, 148);
            // 
            // mnuContextCopy
            // 
            this.mnuContextCopy.Name = "mnuContextCopy";
            this.mnuContextCopy.Size = new System.Drawing.Size(168, 22);
            this.mnuContextCopy.Text = "Copy Image";
            // 
            // mnuContextReplace
            // 
            this.mnuContextReplace.Name = "mnuContextReplace";
            this.mnuContextReplace.Size = new System.Drawing.Size(168, 22);
            this.mnuContextReplace.Text = "Replace Image...";
            // 
            // mnuContextExport
            // 
            this.mnuContextExport.Name = "mnuContextExport";
            this.mnuContextExport.Size = new System.Drawing.Size(168, 22);
            this.mnuContextExport.Text = "Export Image...";
            // 
            // mnuContextSeparator1
            // 
            this.mnuContextSeparator1.Name = "mnuContextSeparator1";
            this.mnuContextSeparator1.Size = new System.Drawing.Size(165, 6);
            // 
            // mnuContextFit
            // 
            this.mnuContextFit.Name = "mnuContextFit";
            this.mnuContextFit.Size = new System.Drawing.Size(168, 22);
            this.mnuContextFit.Text = "Fit to Viewport";
            // 
            // mnuContextActualSize
            // 
            this.mnuContextActualSize.Name = "mnuContextActualSize";
            this.mnuContextActualSize.Size = new System.Drawing.Size(168, 22);
            this.mnuContextActualSize.Text = "Actual Size";
            // 
            // mnuContextSeparator2
            // 
            this.mnuContextSeparator2.Name = "mnuContextSeparator2";
            this.mnuContextSeparator2.Size = new System.Drawing.Size(165, 6);
            // 
            // mnuContextProperties
            // 
            this.mnuContextProperties.Name = "mnuContextProperties";
            this.mnuContextProperties.Size = new System.Drawing.Size(168, 22);
            this.mnuContextProperties.Text = "Texture Properties";
            // 
            // tlsExplorer
            // 
            this.tlsExplorer.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tlsExplorer.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsExplorer.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbExpandAll,
            this.tsbCollapseAll,
            this.tsbRefreshExplorer});
            this.tlsExplorer.Location = new System.Drawing.Point(0, 375);
            this.tlsExplorer.Name = "tlsExplorer";
            this.tlsExplorer.Size = new System.Drawing.Size(207, 25);
            this.tlsExplorer.TabIndex = 1;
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
            // tsbRefreshExplorer
            // 
            this.tsbRefreshExplorer.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRefreshExplorer.Name = "tsbRefreshExplorer";
            this.tsbRefreshExplorer.Size = new System.Drawing.Size(50, 22);
            this.tsbRefreshExplorer.Text = "Refresh";
            // 
            // pnlExplorerFilter
            // 
            this.pnlExplorerFilter.Controls.Add(this.txtExplorerFilter);
            this.pnlExplorerFilter.Controls.Add(this.btnClearFilter);
            this.pnlExplorerFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlExplorerFilter.Location = new System.Drawing.Point(0, 24);
            this.pnlExplorerFilter.Name = "pnlExplorerFilter";
            this.pnlExplorerFilter.Size = new System.Drawing.Size(207, 32);
            this.pnlExplorerFilter.TabIndex = 2;
            // 
            // txtExplorerFilter
            // 
            this.txtExplorerFilter.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtExplorerFilter.Location = new System.Drawing.Point(4, 6);
            this.txtExplorerFilter.Name = "txtExplorerFilter";
            this.txtExplorerFilter.Size = new System.Drawing.Size(167, 20);
            this.txtExplorerFilter.TabIndex = 0;
            this.ttpEditor.SetToolTip(this.txtExplorerFilter, "Filter texture resources and image components.");
            // 
            // btnClearFilter
            // 
            this.btnClearFilter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClearFilter.Location = new System.Drawing.Point(175, 4);
            this.btnClearFilter.Name = "btnClearFilter";
            this.btnClearFilter.Size = new System.Drawing.Size(28, 24);
            this.btnClearFilter.TabIndex = 1;
            this.btnClearFilter.Text = "X";
            this.btnClearFilter.UseVisualStyleBackColor = true;
            // 
            // lblExplorer
            // 
            this.lblExplorer.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblExplorer.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblExplorer.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblExplorer.Location = new System.Drawing.Point(0, 0);
            this.lblExplorer.Name = "lblExplorer";
            this.lblExplorer.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.lblExplorer.Size = new System.Drawing.Size(207, 24);
            this.lblExplorer.TabIndex = 3;
            this.lblExplorer.Text = "Texture Explorer";
            this.lblExplorer.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // spcPreview
            // 
            this.spcPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spcPreview.Location = new System.Drawing.Point(0, 0);
            this.spcPreview.Name = "spcPreview";
            // 
            // spcPreview.Panel1
            // 
            this.spcPreview.Panel1.Controls.Add(this.pnlPreview);
            this.spcPreview.Panel1.Controls.Add(this.pnlPreviewInformation);
            this.spcPreview.Panel1.Controls.Add(this.tlsPreview);
            this.spcPreview.Panel1MinSize = 280;
            // 
            // spcPreview.Panel2
            // 
            this.spcPreview.Panel2.Controls.Add(this.tabInspector);
            this.spcPreview.Panel2MinSize = 260;
            this.spcPreview.Size = new System.Drawing.Size(977, 400);
            this.spcPreview.SplitterDistance = 658;
            this.spcPreview.SplitterWidth = 6;
            this.spcPreview.TabIndex = 0;
            // 
            // pnlPreview
            // 
            this.pnlPreview.AutoScroll = true;
            this.pnlPreview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(32)))), ((int)(((byte)(35)))));
            this.pnlPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlPreview.ContextMenuStrip = this.cmsTexture;
            this.pnlPreview.Controls.Add(this.lblPreviewPlaceholder);
            this.pnlPreview.Controls.Add(this.picTexture);
            this.pnlPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPreview.Location = new System.Drawing.Point(0, 25);
            this.pnlPreview.Name = "pnlPreview";
            this.pnlPreview.Size = new System.Drawing.Size(658, 349);
            this.pnlPreview.TabIndex = 0;
            // 
            // lblPreviewPlaceholder
            // 
            this.lblPreviewPlaceholder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPreviewPlaceholder.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblPreviewPlaceholder.ForeColor = System.Drawing.Color.Silver;
            this.lblPreviewPlaceholder.Location = new System.Drawing.Point(0, 0);
            this.lblPreviewPlaceholder.Name = "lblPreviewPlaceholder";
            this.lblPreviewPlaceholder.Size = new System.Drawing.Size(656, 347);
            this.lblPreviewPlaceholder.TabIndex = 0;
            this.lblPreviewPlaceholder.Text = "Odyssey Texture Viewport\r\n\r\nNo texture loaded";
            this.lblPreviewPlaceholder.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // picTexture
            // 
            this.picTexture.BackColor = System.Drawing.Color.Transparent;
            this.picTexture.ContextMenuStrip = this.cmsTexture;
            this.picTexture.Location = new System.Drawing.Point(20, 20);
            this.picTexture.Name = "picTexture";
            this.picTexture.Size = new System.Drawing.Size(256, 256);
            this.picTexture.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picTexture.TabIndex = 1;
            this.picTexture.TabStop = false;
            this.ttpEditor.SetToolTip(this.picTexture, "Preview the selected texture, channel or mipmap level.");
            this.picTexture.Visible = false;
            // 
            // pnlPreviewInformation
            // 
            this.pnlPreviewInformation.Controls.Add(this.lblPixelPosition);
            this.pnlPreviewInformation.Controls.Add(this.lblPixelColour);
            this.pnlPreviewInformation.Controls.Add(this.pnlPixelColour);
            this.pnlPreviewInformation.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlPreviewInformation.Location = new System.Drawing.Point(0, 374);
            this.pnlPreviewInformation.Name = "pnlPreviewInformation";
            this.pnlPreviewInformation.Size = new System.Drawing.Size(658, 26);
            this.pnlPreviewInformation.TabIndex = 1;
            // 
            // lblPixelPosition
            // 
            this.lblPixelPosition.AutoSize = true;
            this.lblPixelPosition.Location = new System.Drawing.Point(6, 7);
            this.lblPixelPosition.Name = "lblPixelPosition";
            this.lblPixelPosition.Size = new System.Drawing.Size(57, 13);
            this.lblPixelPosition.TabIndex = 0;
            this.lblPixelPosition.Text = "X: --    Y: --";
            // 
            // lblPixelColour
            // 
            this.lblPixelColour.AutoSize = true;
            this.lblPixelColour.Location = new System.Drawing.Point(100, 7);
            this.lblPixelColour.Name = "lblPixelColour";
            this.lblPixelColour.Size = new System.Drawing.Size(121, 13);
            this.lblPixelColour.TabIndex = 1;
            this.lblPixelColour.Text = "R: --    G: --    B: --    A: --";
            // 
            // pnlPixelColour
            // 
            this.pnlPixelColour.BackColor = System.Drawing.Color.Black;
            this.pnlPixelColour.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlPixelColour.Location = new System.Drawing.Point(260, 4);
            this.pnlPixelColour.Name = "pnlPixelColour";
            this.pnlPixelColour.Size = new System.Drawing.Size(32, 18);
            this.pnlPixelColour.TabIndex = 2;
            // 
            // tlsPreview
            // 
            this.tlsPreview.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsPreview.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tslChannel,
            this.tscChannel,
            this.tslMipmap,
            this.tscMipmap,
            this.tslZoom,
            this.tscZoom,
            this.tsbFit,
            this.tsbActualSize,
            this.tsbCheckerboard,
            this.tsbPixelGrid});
            this.tlsPreview.Location = new System.Drawing.Point(0, 0);
            this.tlsPreview.Name = "tlsPreview";
            this.tlsPreview.Size = new System.Drawing.Size(658, 25);
            this.tlsPreview.TabIndex = 2;
            // 
            // tslChannel
            // 
            this.tslChannel.Name = "tslChannel";
            this.tslChannel.Size = new System.Drawing.Size(54, 22);
            this.tslChannel.Text = "Channel:";
            // 
            // tscChannel
            // 
            this.tscChannel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.tscChannel.Items.AddRange(new object[] {
            "RGBA",
            "RGB",
            "Red",
            "Green",
            "Blue",
            "Alpha"});
            this.tscChannel.Name = "tscChannel";
            this.tscChannel.Size = new System.Drawing.Size(75, 25);
            this.tscChannel.Text = "RGBA";
            // 
            // tslMipmap
            // 
            this.tslMipmap.Name = "tslMipmap";
            this.tslMipmap.Size = new System.Drawing.Size(31, 22);
            this.tslMipmap.Text = "Mip:";
            // 
            // tscMipmap
            // 
            this.tscMipmap.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.tscMipmap.Items.AddRange(new object[] {
            "Level 0"});
            this.tscMipmap.Name = "tscMipmap";
            this.tscMipmap.Size = new System.Drawing.Size(75, 25);
            this.tscMipmap.Text = "Level 0";
            // 
            // tslZoom
            // 
            this.tslZoom.Name = "tslZoom";
            this.tslZoom.Size = new System.Drawing.Size(42, 22);
            this.tslZoom.Text = "Zoom:";
            // 
            // tscZoom
            // 
            this.tscZoom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.tscZoom.Items.AddRange(new object[] {
            "Fit",
            "12.5%",
            "25%",
            "50%",
            "75%",
            "100%",
            "150%",
            "200%",
            "400%",
            "800%",
            "1600%"});
            this.tscZoom.Name = "tscZoom";
            this.tscZoom.Size = new System.Drawing.Size(75, 25);
            this.tscZoom.Text = "Fit";
            // 
            // tsbFit
            // 
            this.tsbFit.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbFit.Name = "tsbFit";
            this.tsbFit.Size = new System.Drawing.Size(24, 22);
            this.tsbFit.Text = "Fit";
            // 
            // tsbActualSize
            // 
            this.tsbActualSize.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbActualSize.Name = "tsbActualSize";
            this.tsbActualSize.Size = new System.Drawing.Size(68, 22);
            this.tsbActualSize.Text = "Actual Size";
            // 
            // tsbCheckerboard
            // 
            this.tsbCheckerboard.Checked = true;
            this.tsbCheckerboard.CheckOnClick = true;
            this.tsbCheckerboard.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsbCheckerboard.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbCheckerboard.Name = "tsbCheckerboard";
            this.tsbCheckerboard.Size = new System.Drawing.Size(85, 22);
            this.tsbCheckerboard.Text = "Checkerboard";
            // 
            // tsbPixelGrid
            // 
            this.tsbPixelGrid.CheckOnClick = true;
            this.tsbPixelGrid.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbPixelGrid.Name = "tsbPixelGrid";
            this.tsbPixelGrid.Size = new System.Drawing.Size(61, 22);
            this.tsbPixelGrid.Text = "Pixel Grid";
            // 
            // tabInspector
            // 
            this.tabInspector.Controls.Add(this.tpgProperties);
            this.tabInspector.Controls.Add(this.tpgChannels);
            this.tabInspector.Controls.Add(this.tpgTXI);
            this.tabInspector.Controls.Add(this.tpgConversion);
            this.tabInspector.Controls.Add(this.tpgDisplay);
            this.tabInspector.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabInspector.Location = new System.Drawing.Point(0, 0);
            this.tabInspector.Multiline = true;
            this.tabInspector.Name = "tabInspector";
            this.tabInspector.SelectedIndex = 0;
            this.tabInspector.Size = new System.Drawing.Size(313, 400);
            this.tabInspector.TabIndex = 0;
            // 
            // tpgProperties
            // 
            this.tpgProperties.Controls.Add(this.prgTextureProperties);
            this.tpgProperties.Location = new System.Drawing.Point(4, 22);
            this.tpgProperties.Name = "tpgProperties";
            this.tpgProperties.Padding = new System.Windows.Forms.Padding(3);
            this.tpgProperties.Size = new System.Drawing.Size(305, 374);
            this.tpgProperties.TabIndex = 0;
            this.tpgProperties.Text = "Properties";
            this.tpgProperties.UseVisualStyleBackColor = true;
            // 
            // prgTextureProperties
            // 
            this.prgTextureProperties.Dock = System.Windows.Forms.DockStyle.Fill;
            this.prgTextureProperties.Location = new System.Drawing.Point(3, 3);
            this.prgTextureProperties.Name = "prgTextureProperties";
            this.prgTextureProperties.PropertySort = System.Windows.Forms.PropertySort.Categorized;
            this.prgTextureProperties.Size = new System.Drawing.Size(299, 368);
            this.prgTextureProperties.TabIndex = 0;
            // 
            // tpgChannels
            // 
            this.tpgChannels.AutoScroll = true;
            this.tpgChannels.AutoScrollMinSize = new System.Drawing.Size(240, 560);
            this.tpgChannels.Controls.Add(this.grpChannels);
            this.tpgChannels.Controls.Add(this.grpAlpha);
            this.tpgChannels.Controls.Add(this.grpChannelPreview);
            this.tpgChannels.Location = new System.Drawing.Point(4, 22);
            this.tpgChannels.Name = "tpgChannels";
            this.tpgChannels.Size = new System.Drawing.Size(324, 374);
            this.tpgChannels.TabIndex = 1;
            this.tpgChannels.Text = "Channels";
            this.tpgChannels.UseVisualStyleBackColor = true;
            // 
            // grpChannels
            // 
            this.grpChannels.Controls.Add(this.chkRed);
            this.grpChannels.Controls.Add(this.chkGreen);
            this.grpChannels.Controls.Add(this.chkBlue);
            this.grpChannels.Controls.Add(this.chkAlpha);
            this.grpChannels.Controls.Add(this.chkChannelGrayscale);
            this.grpChannels.Location = new System.Drawing.Point(8, 8);
            this.grpChannels.Name = "grpChannels";
            this.grpChannels.Size = new System.Drawing.Size(224, 142);
            this.grpChannels.TabIndex = 0;
            this.grpChannels.TabStop = false;
            this.grpChannels.Text = "Visible Colour Channels";
            // 
            // chkRed
            // 
            this.chkRed.AutoSize = true;
            this.chkRed.Checked = true;
            this.chkRed.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkRed.ForeColor = System.Drawing.Color.Firebrick;
            this.chkRed.Location = new System.Drawing.Point(12, 22);
            this.chkRed.Name = "chkRed";
            this.chkRed.Size = new System.Drawing.Size(88, 17);
            this.chkRed.TabIndex = 0;
            this.chkRed.Text = "Red Channel";
            // 
            // chkGreen
            // 
            this.chkGreen.AutoSize = true;
            this.chkGreen.Checked = true;
            this.chkGreen.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkGreen.ForeColor = System.Drawing.Color.ForestGreen;
            this.chkGreen.Location = new System.Drawing.Point(12, 45);
            this.chkGreen.Name = "chkGreen";
            this.chkGreen.Size = new System.Drawing.Size(97, 17);
            this.chkGreen.TabIndex = 1;
            this.chkGreen.Text = "Green Channel";
            // 
            // chkBlue
            // 
            this.chkBlue.AutoSize = true;
            this.chkBlue.Checked = true;
            this.chkBlue.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkBlue.ForeColor = System.Drawing.Color.RoyalBlue;
            this.chkBlue.Location = new System.Drawing.Point(12, 68);
            this.chkBlue.Name = "chkBlue";
            this.chkBlue.Size = new System.Drawing.Size(89, 17);
            this.chkBlue.TabIndex = 2;
            this.chkBlue.Text = "Blue Channel";
            // 
            // chkAlpha
            // 
            this.chkAlpha.AutoSize = true;
            this.chkAlpha.Checked = true;
            this.chkAlpha.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAlpha.Location = new System.Drawing.Point(12, 91);
            this.chkAlpha.Name = "chkAlpha";
            this.chkAlpha.Size = new System.Drawing.Size(95, 17);
            this.chkAlpha.TabIndex = 3;
            this.chkAlpha.Text = "Alpha Channel";
            // 
            // chkChannelGrayscale
            // 
            this.chkChannelGrayscale.AutoSize = true;
            this.chkChannelGrayscale.Location = new System.Drawing.Point(12, 114);
            this.chkChannelGrayscale.Name = "chkChannelGrayscale";
            this.chkChannelGrayscale.Size = new System.Drawing.Size(124, 17);
            this.chkChannelGrayscale.TabIndex = 4;
            this.chkChannelGrayscale.Text = "Display as Grayscale";
            // 
            // grpAlpha
            // 
            this.grpAlpha.Controls.Add(this.btnImportAlpha);
            this.grpAlpha.Controls.Add(this.btnExportAlpha);
            this.grpAlpha.Controls.Add(this.btnInvertAlpha);
            this.grpAlpha.Controls.Add(this.btnRemoveAlpha);
            this.grpAlpha.Controls.Add(this.lblAlphaThreshold);
            this.grpAlpha.Controls.Add(this.nudAlphaThreshold);
            this.grpAlpha.Controls.Add(this.btnApplyAlphaThreshold);
            this.grpAlpha.Location = new System.Drawing.Point(8, 158);
            this.grpAlpha.Name = "grpAlpha";
            this.grpAlpha.Size = new System.Drawing.Size(224, 174);
            this.grpAlpha.TabIndex = 1;
            this.grpAlpha.TabStop = false;
            this.grpAlpha.Text = "Alpha Channel Operations";
            // 
            // btnImportAlpha
            // 
            this.btnImportAlpha.Location = new System.Drawing.Point(10, 20);
            this.btnImportAlpha.Name = "btnImportAlpha";
            this.btnImportAlpha.Size = new System.Drawing.Size(100, 27);
            this.btnImportAlpha.TabIndex = 0;
            this.btnImportAlpha.Text = "Import Alpha";
            this.btnImportAlpha.UseVisualStyleBackColor = true;
            // 
            // btnExportAlpha
            // 
            this.btnExportAlpha.Location = new System.Drawing.Point(114, 20);
            this.btnExportAlpha.Name = "btnExportAlpha";
            this.btnExportAlpha.Size = new System.Drawing.Size(100, 27);
            this.btnExportAlpha.TabIndex = 1;
            this.btnExportAlpha.Text = "Export Alpha";
            this.btnExportAlpha.UseVisualStyleBackColor = true;
            // 
            // btnInvertAlpha
            // 
            this.btnInvertAlpha.Location = new System.Drawing.Point(10, 53);
            this.btnInvertAlpha.Name = "btnInvertAlpha";
            this.btnInvertAlpha.Size = new System.Drawing.Size(100, 27);
            this.btnInvertAlpha.TabIndex = 2;
            this.btnInvertAlpha.Text = "Invert Alpha";
            this.btnInvertAlpha.UseVisualStyleBackColor = true;
            // 
            // btnRemoveAlpha
            // 
            this.btnRemoveAlpha.Location = new System.Drawing.Point(114, 53);
            this.btnRemoveAlpha.Name = "btnRemoveAlpha";
            this.btnRemoveAlpha.Size = new System.Drawing.Size(100, 27);
            this.btnRemoveAlpha.TabIndex = 3;
            this.btnRemoveAlpha.Text = "Remove Alpha";
            this.btnRemoveAlpha.UseVisualStyleBackColor = true;
            // 
            // lblAlphaThreshold
            // 
            this.lblAlphaThreshold.AutoSize = true;
            this.lblAlphaThreshold.Location = new System.Drawing.Point(10, 99);
            this.lblAlphaThreshold.Name = "lblAlphaThreshold";
            this.lblAlphaThreshold.Size = new System.Drawing.Size(87, 13);
            this.lblAlphaThreshold.TabIndex = 4;
            this.lblAlphaThreshold.Text = "Alpha Threshold:";
            // 
            // nudAlphaThreshold
            // 
            this.nudAlphaThreshold.Location = new System.Drawing.Point(126, 96);
            this.nudAlphaThreshold.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.nudAlphaThreshold.Name = "nudAlphaThreshold";
            this.nudAlphaThreshold.Size = new System.Drawing.Size(88, 20);
            this.nudAlphaThreshold.TabIndex = 5;
            this.ttpEditor.SetToolTip(this.nudAlphaThreshold, "Specify the alpha threshold between 0 and 255.");
            this.nudAlphaThreshold.Value = new decimal(new int[] {
            128,
            0,
            0,
            0});
            // 
            // btnApplyAlphaThreshold
            // 
            this.btnApplyAlphaThreshold.Location = new System.Drawing.Point(10, 130);
            this.btnApplyAlphaThreshold.Name = "btnApplyAlphaThreshold";
            this.btnApplyAlphaThreshold.Size = new System.Drawing.Size(204, 28);
            this.btnApplyAlphaThreshold.TabIndex = 6;
            this.btnApplyAlphaThreshold.Text = "Apply Alpha Threshold";
            this.btnApplyAlphaThreshold.UseVisualStyleBackColor = true;
            // 
            // grpChannelPreview
            // 
            this.grpChannelPreview.Controls.Add(this.picChannelPreview);
            this.grpChannelPreview.Location = new System.Drawing.Point(8, 340);
            this.grpChannelPreview.Name = "grpChannelPreview";
            this.grpChannelPreview.Size = new System.Drawing.Size(224, 210);
            this.grpChannelPreview.TabIndex = 2;
            this.grpChannelPreview.TabStop = false;
            this.grpChannelPreview.Text = "Channel Preview";
            // 
            // picChannelPreview
            // 
            this.picChannelPreview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.picChannelPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picChannelPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picChannelPreview.Location = new System.Drawing.Point(3, 16);
            this.picChannelPreview.Name = "picChannelPreview";
            this.picChannelPreview.Size = new System.Drawing.Size(218, 191);
            this.picChannelPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picChannelPreview.TabIndex = 0;
            this.picChannelPreview.TabStop = false;
            // 
            // tpgTXI
            // 
            this.tpgTXI.Controls.Add(this.prgTXIProperties);
            this.tpgTXI.Controls.Add(this.pnlTXIActions);
            this.tpgTXI.Location = new System.Drawing.Point(4, 22);
            this.tpgTXI.Name = "tpgTXI";
            this.tpgTXI.Padding = new System.Windows.Forms.Padding(3);
            this.tpgTXI.Size = new System.Drawing.Size(324, 374);
            this.tpgTXI.TabIndex = 2;
            this.tpgTXI.Text = "TXI Metadata";
            this.tpgTXI.UseVisualStyleBackColor = true;
            // 
            // prgTXIProperties
            // 
            this.prgTXIProperties.Dock = System.Windows.Forms.DockStyle.Fill;
            this.prgTXIProperties.Location = new System.Drawing.Point(3, 3);
            this.prgTXIProperties.Name = "prgTXIProperties";
            this.prgTXIProperties.PropertySort = System.Windows.Forms.PropertySort.Categorized;
            this.prgTXIProperties.Size = new System.Drawing.Size(318, 296);
            this.prgTXIProperties.TabIndex = 0;
            // 
            // pnlTXIActions
            // 
            this.pnlTXIActions.Controls.Add(this.btnLoadTXI);
            this.pnlTXIActions.Controls.Add(this.btnSaveTXI);
            this.pnlTXIActions.Controls.Add(this.btnApplyTXI);
            this.pnlTXIActions.Controls.Add(this.btnResetTXI);
            this.pnlTXIActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlTXIActions.Location = new System.Drawing.Point(3, 299);
            this.pnlTXIActions.Name = "pnlTXIActions";
            this.pnlTXIActions.Size = new System.Drawing.Size(318, 72);
            this.pnlTXIActions.TabIndex = 1;
            // 
            // btnLoadTXI
            // 
            this.btnLoadTXI.Location = new System.Drawing.Point(4, 4);
            this.btnLoadTXI.Name = "btnLoadTXI";
            this.btnLoadTXI.Size = new System.Drawing.Size(112, 27);
            this.btnLoadTXI.TabIndex = 0;
            this.btnLoadTXI.Text = "Load TXI...";
            this.btnLoadTXI.UseVisualStyleBackColor = true;
            // 
            // btnSaveTXI
            // 
            this.btnSaveTXI.Location = new System.Drawing.Point(120, 4);
            this.btnSaveTXI.Name = "btnSaveTXI";
            this.btnSaveTXI.Size = new System.Drawing.Size(112, 27);
            this.btnSaveTXI.TabIndex = 1;
            this.btnSaveTXI.Text = "Save TXI...";
            this.btnSaveTXI.UseVisualStyleBackColor = true;
            // 
            // btnApplyTXI
            // 
            this.btnApplyTXI.Location = new System.Drawing.Point(4, 36);
            this.btnApplyTXI.Name = "btnApplyTXI";
            this.btnApplyTXI.Size = new System.Drawing.Size(112, 27);
            this.btnApplyTXI.TabIndex = 2;
            this.btnApplyTXI.Text = "Apply Changes";
            this.btnApplyTXI.UseVisualStyleBackColor = true;
            // 
            // btnResetTXI
            // 
            this.btnResetTXI.Location = new System.Drawing.Point(120, 36);
            this.btnResetTXI.Name = "btnResetTXI";
            this.btnResetTXI.Size = new System.Drawing.Size(112, 27);
            this.btnResetTXI.TabIndex = 3;
            this.btnResetTXI.Text = "Reset";
            this.btnResetTXI.UseVisualStyleBackColor = true;
            // 
            // tpgConversion
            // 
            this.tpgConversion.AutoScroll = true;
            this.tpgConversion.AutoScrollMinSize = new System.Drawing.Size(240, 540);
            this.tpgConversion.Controls.Add(this.grpOutputFormat);
            this.tpgConversion.Controls.Add(this.grpDimensions);
            this.tpgConversion.Controls.Add(this.grpConversionOptions);
            this.tpgConversion.Controls.Add(this.btnApplyConversion);
            this.tpgConversion.Controls.Add(this.btnResetConversion);
            this.tpgConversion.Location = new System.Drawing.Point(4, 22);
            this.tpgConversion.Name = "tpgConversion";
            this.tpgConversion.Size = new System.Drawing.Size(324, 374);
            this.tpgConversion.TabIndex = 3;
            this.tpgConversion.Text = "Conversion";
            this.tpgConversion.UseVisualStyleBackColor = true;
            // 
            // grpOutputFormat
            // 
            this.grpOutputFormat.Controls.Add(this.lblOutputFormat);
            this.grpOutputFormat.Controls.Add(this.cboOutputFormat);
            this.grpOutputFormat.Controls.Add(this.lblEncoding);
            this.grpOutputFormat.Controls.Add(this.cboEncoding);
            this.grpOutputFormat.Location = new System.Drawing.Point(8, 8);
            this.grpOutputFormat.Name = "grpOutputFormat";
            this.grpOutputFormat.Size = new System.Drawing.Size(224, 126);
            this.grpOutputFormat.TabIndex = 0;
            this.grpOutputFormat.TabStop = false;
            this.grpOutputFormat.Text = "Output Format";
            // 
            // lblOutputFormat
            // 
            this.lblOutputFormat.AutoSize = true;
            this.lblOutputFormat.Location = new System.Drawing.Point(10, 20);
            this.lblOutputFormat.Name = "lblOutputFormat";
            this.lblOutputFormat.Size = new System.Drawing.Size(81, 13);
            this.lblOutputFormat.TabIndex = 0;
            this.lblOutputFormat.Text = "Texture Format:";
            // 
            // cboOutputFormat
            // 
            this.cboOutputFormat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboOutputFormat.Items.AddRange(new object[] {
            "TPC - Odyssey Texture",
            "TGA - Targa Image",
            "DDS - DirectDraw Surface",
            "PNG - Portable Network Graphics",
            "BMP - Windows Bitmap",
            "JPEG - Compressed Image"});
            this.cboOutputFormat.Location = new System.Drawing.Point(10, 39);
            this.cboOutputFormat.Name = "cboOutputFormat";
            this.cboOutputFormat.Size = new System.Drawing.Size(204, 21);
            this.cboOutputFormat.TabIndex = 1;
            // 
            // lblEncoding
            // 
            this.lblEncoding.AutoSize = true;
            this.lblEncoding.Location = new System.Drawing.Point(10, 72);
            this.lblEncoding.Name = "lblEncoding";
            this.lblEncoding.Size = new System.Drawing.Size(94, 13);
            this.lblEncoding.TabIndex = 2;
            this.lblEncoding.Text = "Texture Encoding:";
            // 
            // cboEncoding
            // 
            this.cboEncoding.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboEncoding.Items.AddRange(new object[] {
            "Automatic",
            "RGB - 24 Bit",
            "RGBA - 32 Bit",
            "Grayscale - 8 Bit",
            "DXT1 / BC1",
            "DXT5 / BC3"});
            this.cboEncoding.Location = new System.Drawing.Point(10, 91);
            this.cboEncoding.Name = "cboEncoding";
            this.cboEncoding.Size = new System.Drawing.Size(204, 21);
            this.cboEncoding.TabIndex = 3;
            // 
            // grpDimensions
            // 
            this.grpDimensions.Controls.Add(this.lblWidth);
            this.grpDimensions.Controls.Add(this.nudWidth);
            this.grpDimensions.Controls.Add(this.lblHeight);
            this.grpDimensions.Controls.Add(this.nudHeight);
            this.grpDimensions.Controls.Add(this.chkMaintainAspectRatio);
            this.grpDimensions.Controls.Add(this.lblResampling);
            this.grpDimensions.Controls.Add(this.cboResampling);
            this.grpDimensions.Location = new System.Drawing.Point(8, 142);
            this.grpDimensions.Name = "grpDimensions";
            this.grpDimensions.Size = new System.Drawing.Size(224, 166);
            this.grpDimensions.TabIndex = 1;
            this.grpDimensions.TabStop = false;
            this.grpDimensions.Text = "Texture Dimensions";
            // 
            // lblWidth
            // 
            this.lblWidth.AutoSize = true;
            this.lblWidth.Location = new System.Drawing.Point(10, 24);
            this.lblWidth.Name = "lblWidth";
            this.lblWidth.Size = new System.Drawing.Size(38, 13);
            this.lblWidth.TabIndex = 0;
            this.lblWidth.Text = "Width:";
            // 
            // nudWidth
            // 
            this.nudWidth.Location = new System.Drawing.Point(92, 21);
            this.nudWidth.Maximum = new decimal(new int[] {
            16384,
            0,
            0,
            0});
            this.nudWidth.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudWidth.Name = "nudWidth";
            this.nudWidth.Size = new System.Drawing.Size(122, 20);
            this.nudWidth.TabIndex = 1;
            this.nudWidth.Value = new decimal(new int[] {
            1024,
            0,
            0,
            0});
            // 
            // lblHeight
            // 
            this.lblHeight.AutoSize = true;
            this.lblHeight.Location = new System.Drawing.Point(10, 51);
            this.lblHeight.Name = "lblHeight";
            this.lblHeight.Size = new System.Drawing.Size(41, 13);
            this.lblHeight.TabIndex = 2;
            this.lblHeight.Text = "Height:";
            // 
            // nudHeight
            // 
            this.nudHeight.Location = new System.Drawing.Point(92, 48);
            this.nudHeight.Maximum = new decimal(new int[] {
            16384,
            0,
            0,
            0});
            this.nudHeight.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudHeight.Name = "nudHeight";
            this.nudHeight.Size = new System.Drawing.Size(122, 20);
            this.nudHeight.TabIndex = 3;
            this.nudHeight.Value = new decimal(new int[] {
            1024,
            0,
            0,
            0});
            // 
            // chkMaintainAspectRatio
            // 
            this.chkMaintainAspectRatio.AutoSize = true;
            this.chkMaintainAspectRatio.Checked = true;
            this.chkMaintainAspectRatio.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkMaintainAspectRatio.Location = new System.Drawing.Point(10, 78);
            this.chkMaintainAspectRatio.Name = "chkMaintainAspectRatio";
            this.chkMaintainAspectRatio.Size = new System.Drawing.Size(130, 17);
            this.chkMaintainAspectRatio.TabIndex = 4;
            this.chkMaintainAspectRatio.Text = "Maintain Aspect Ratio";
            this.ttpEditor.SetToolTip(this.chkMaintainAspectRatio, "Maintain the original texture aspect ratio when resizing.");
            // 
            // lblResampling
            // 
            this.lblResampling.AutoSize = true;
            this.lblResampling.Location = new System.Drawing.Point(10, 106);
            this.lblResampling.Name = "lblResampling";
            this.lblResampling.Size = new System.Drawing.Size(104, 13);
            this.lblResampling.TabIndex = 5;
            this.lblResampling.Text = "Resampling Method:";
            // 
            // cboResampling
            // 
            this.cboResampling.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboResampling.Items.AddRange(new object[] {
            "Nearest Neighbour",
            "Bilinear",
            "Bicubic",
            "High Quality Bicubic",
            "Lanczos"});
            this.cboResampling.Location = new System.Drawing.Point(10, 126);
            this.cboResampling.Name = "cboResampling";
            this.cboResampling.Size = new System.Drawing.Size(204, 21);
            this.cboResampling.TabIndex = 6;
            // 
            // grpConversionOptions
            // 
            this.grpConversionOptions.Controls.Add(this.chkPreserveAlpha);
            this.grpConversionOptions.Controls.Add(this.chkPreserveTXI);
            this.grpConversionOptions.Controls.Add(this.chkGenerateMipmaps);
            this.grpConversionOptions.Controls.Add(this.chkPreserveOriginal);
            this.grpConversionOptions.Controls.Add(this.chkValidateOutput);
            this.grpConversionOptions.Location = new System.Drawing.Point(8, 316);
            this.grpConversionOptions.Name = "grpConversionOptions";
            this.grpConversionOptions.Size = new System.Drawing.Size(224, 148);
            this.grpConversionOptions.TabIndex = 2;
            this.grpConversionOptions.TabStop = false;
            this.grpConversionOptions.Text = "Conversion Options";
            // 
            // chkPreserveAlpha
            // 
            this.chkPreserveAlpha.AutoSize = true;
            this.chkPreserveAlpha.Checked = true;
            this.chkPreserveAlpha.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkPreserveAlpha.Location = new System.Drawing.Point(10, 22);
            this.chkPreserveAlpha.Name = "chkPreserveAlpha";
            this.chkPreserveAlpha.Size = new System.Drawing.Size(140, 17);
            this.chkPreserveAlpha.TabIndex = 0;
            this.chkPreserveAlpha.Text = "Preserve Alpha Channel";
            this.ttpEditor.SetToolTip(this.chkPreserveAlpha, "Preserve alpha data when supported by the output format.");
            // 
            // chkPreserveTXI
            // 
            this.chkPreserveTXI.AutoSize = true;
            this.chkPreserveTXI.Checked = true;
            this.chkPreserveTXI.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkPreserveTXI.Location = new System.Drawing.Point(10, 46);
            this.chkPreserveTXI.Name = "chkPreserveTXI";
            this.chkPreserveTXI.Size = new System.Drawing.Size(136, 17);
            this.chkPreserveTXI.TabIndex = 1;
            this.chkPreserveTXI.Text = "Preserve TXI Metadata";
            this.ttpEditor.SetToolTip(this.chkPreserveTXI, "Preserve associated or embedded TXI metadata.");
            // 
            // chkGenerateMipmaps
            // 
            this.chkGenerateMipmaps.AutoSize = true;
            this.chkGenerateMipmaps.Checked = true;
            this.chkGenerateMipmaps.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkGenerateMipmaps.Location = new System.Drawing.Point(10, 70);
            this.chkGenerateMipmaps.Name = "chkGenerateMipmaps";
            this.chkGenerateMipmaps.Size = new System.Drawing.Size(115, 17);
            this.chkGenerateMipmaps.TabIndex = 2;
            this.chkGenerateMipmaps.Text = "Generate Mipmaps";
            this.ttpEditor.SetToolTip(this.chkGenerateMipmaps, "Generate a mipmap chain for compatible texture formats.");
            // 
            // chkPreserveOriginal
            // 
            this.chkPreserveOriginal.AutoSize = true;
            this.chkPreserveOriginal.Checked = true;
            this.chkPreserveOriginal.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkPreserveOriginal.Location = new System.Drawing.Point(10, 94);
            this.chkPreserveOriginal.Name = "chkPreserveOriginal";
            this.chkPreserveOriginal.Size = new System.Drawing.Size(145, 17);
            this.chkPreserveOriginal.TabIndex = 3;
            this.chkPreserveOriginal.Text = "Preserve Original Texture";
            this.ttpEditor.SetToolTip(this.chkPreserveOriginal, "Retain the original texture during conversion.");
            // 
            // chkValidateOutput
            // 
            this.chkValidateOutput.AutoSize = true;
            this.chkValidateOutput.Checked = true;
            this.chkValidateOutput.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkValidateOutput.Location = new System.Drawing.Point(10, 118);
            this.chkValidateOutput.Name = "chkValidateOutput";
            this.chkValidateOutput.Size = new System.Drawing.Size(155, 17);
            this.chkValidateOutput.TabIndex = 4;
            this.chkValidateOutput.Text = "Validate Converted Texture";
            // 
            // btnApplyConversion
            // 
            this.btnApplyConversion.Location = new System.Drawing.Point(8, 474);
            this.btnApplyConversion.Name = "btnApplyConversion";
            this.btnApplyConversion.Size = new System.Drawing.Size(224, 28);
            this.btnApplyConversion.TabIndex = 3;
            this.btnApplyConversion.Text = "Apply Conversion";
            this.btnApplyConversion.UseVisualStyleBackColor = true;
            // 
            // btnResetConversion
            // 
            this.btnResetConversion.Location = new System.Drawing.Point(8, 508);
            this.btnResetConversion.Name = "btnResetConversion";
            this.btnResetConversion.Size = new System.Drawing.Size(224, 26);
            this.btnResetConversion.TabIndex = 4;
            this.btnResetConversion.Text = "Reset Conversion Settings";
            this.btnResetConversion.UseVisualStyleBackColor = true;
            // 
            // tpgDisplay
            // 
            this.tpgDisplay.AutoScroll = true;
            this.tpgDisplay.Controls.Add(this.grpBackground);
            this.tpgDisplay.Controls.Add(this.grpDisplayOptions);
            this.tpgDisplay.Location = new System.Drawing.Point(4, 22);
            this.tpgDisplay.Name = "tpgDisplay";
            this.tpgDisplay.Size = new System.Drawing.Size(324, 374);
            this.tpgDisplay.TabIndex = 4;
            this.tpgDisplay.Text = "Display";
            this.tpgDisplay.UseVisualStyleBackColor = true;
            // 
            // grpBackground
            // 
            this.grpBackground.Controls.Add(this.rdoBackgroundCheckerboard);
            this.grpBackground.Controls.Add(this.rdoBackgroundBlack);
            this.grpBackground.Controls.Add(this.rdoBackgroundWhite);
            this.grpBackground.Controls.Add(this.rdoBackgroundCustom);
            this.grpBackground.Controls.Add(this.btnBackgroundColour);
            this.grpBackground.Location = new System.Drawing.Point(8, 8);
            this.grpBackground.Name = "grpBackground";
            this.grpBackground.Size = new System.Drawing.Size(224, 156);
            this.grpBackground.TabIndex = 0;
            this.grpBackground.TabStop = false;
            this.grpBackground.Text = "Preview Background";
            // 
            // rdoBackgroundCheckerboard
            // 
            this.rdoBackgroundCheckerboard.AutoSize = true;
            this.rdoBackgroundCheckerboard.Checked = true;
            this.rdoBackgroundCheckerboard.Location = new System.Drawing.Point(10, 22);
            this.rdoBackgroundCheckerboard.Name = "rdoBackgroundCheckerboard";
            this.rdoBackgroundCheckerboard.Size = new System.Drawing.Size(92, 17);
            this.rdoBackgroundCheckerboard.TabIndex = 0;
            this.rdoBackgroundCheckerboard.TabStop = true;
            this.rdoBackgroundCheckerboard.Text = "Checkerboard";
            // 
            // rdoBackgroundBlack
            // 
            this.rdoBackgroundBlack.AutoSize = true;
            this.rdoBackgroundBlack.Location = new System.Drawing.Point(10, 46);
            this.rdoBackgroundBlack.Name = "rdoBackgroundBlack";
            this.rdoBackgroundBlack.Size = new System.Drawing.Size(52, 17);
            this.rdoBackgroundBlack.TabIndex = 1;
            this.rdoBackgroundBlack.Text = "Black";
            // 
            // rdoBackgroundWhite
            // 
            this.rdoBackgroundWhite.AutoSize = true;
            this.rdoBackgroundWhite.Location = new System.Drawing.Point(10, 70);
            this.rdoBackgroundWhite.Name = "rdoBackgroundWhite";
            this.rdoBackgroundWhite.Size = new System.Drawing.Size(53, 17);
            this.rdoBackgroundWhite.TabIndex = 2;
            this.rdoBackgroundWhite.Text = "White";
            // 
            // rdoBackgroundCustom
            // 
            this.rdoBackgroundCustom.AutoSize = true;
            this.rdoBackgroundCustom.Location = new System.Drawing.Point(10, 94);
            this.rdoBackgroundCustom.Name = "rdoBackgroundCustom";
            this.rdoBackgroundCustom.Size = new System.Drawing.Size(93, 17);
            this.rdoBackgroundCustom.TabIndex = 3;
            this.rdoBackgroundCustom.Text = "Custom Colour";
            // 
            // btnBackgroundColour
            // 
            this.btnBackgroundColour.Location = new System.Drawing.Point(10, 118);
            this.btnBackgroundColour.Name = "btnBackgroundColour";
            this.btnBackgroundColour.Size = new System.Drawing.Size(204, 27);
            this.btnBackgroundColour.TabIndex = 4;
            this.btnBackgroundColour.Text = "Select Background Colour...";
            this.btnBackgroundColour.UseVisualStyleBackColor = true;
            // 
            // grpDisplayOptions
            // 
            this.grpDisplayOptions.Controls.Add(this.chkShowPixelGrid);
            this.grpDisplayOptions.Controls.Add(this.chkShowTextureBounds);
            this.grpDisplayOptions.Controls.Add(this.chkShowTransparency);
            this.grpDisplayOptions.Controls.Add(this.chkSmoothPreview);
            this.grpDisplayOptions.Controls.Add(this.chkShowPixelInformation);
            this.grpDisplayOptions.Location = new System.Drawing.Point(8, 172);
            this.grpDisplayOptions.Name = "grpDisplayOptions";
            this.grpDisplayOptions.Size = new System.Drawing.Size(224, 148);
            this.grpDisplayOptions.TabIndex = 1;
            this.grpDisplayOptions.TabStop = false;
            this.grpDisplayOptions.Text = "Display Options";
            // 
            // chkShowPixelGrid
            // 
            this.chkShowPixelGrid.AutoSize = true;
            this.chkShowPixelGrid.Location = new System.Drawing.Point(10, 22);
            this.chkShowPixelGrid.Name = "chkShowPixelGrid";
            this.chkShowPixelGrid.Size = new System.Drawing.Size(100, 17);
            this.chkShowPixelGrid.TabIndex = 0;
            this.chkShowPixelGrid.Text = "Show Pixel Grid";
            // 
            // chkShowTextureBounds
            // 
            this.chkShowTextureBounds.AutoSize = true;
            this.chkShowTextureBounds.Checked = true;
            this.chkShowTextureBounds.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkShowTextureBounds.Location = new System.Drawing.Point(10, 46);
            this.chkShowTextureBounds.Name = "chkShowTextureBounds";
            this.chkShowTextureBounds.Size = new System.Drawing.Size(131, 17);
            this.chkShowTextureBounds.TabIndex = 1;
            this.chkShowTextureBounds.Text = "Show Texture Bounds";
            // 
            // chkShowTransparency
            // 
            this.chkShowTransparency.AutoSize = true;
            this.chkShowTransparency.Checked = true;
            this.chkShowTransparency.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkShowTransparency.Location = new System.Drawing.Point(10, 70);
            this.chkShowTransparency.Name = "chkShowTransparency";
            this.chkShowTransparency.Size = new System.Drawing.Size(121, 17);
            this.chkShowTransparency.TabIndex = 2;
            this.chkShowTransparency.Text = "Show Transparency";
            // 
            // chkSmoothPreview
            // 
            this.chkSmoothPreview.AutoSize = true;
            this.chkSmoothPreview.Checked = true;
            this.chkSmoothPreview.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkSmoothPreview.Location = new System.Drawing.Point(10, 94);
            this.chkSmoothPreview.Name = "chkSmoothPreview";
            this.chkSmoothPreview.Size = new System.Drawing.Size(142, 17);
            this.chkSmoothPreview.TabIndex = 3;
            this.chkSmoothPreview.Text = "Smooth Texture Preview";
            // 
            // chkShowPixelInformation
            // 
            this.chkShowPixelInformation.AutoSize = true;
            this.chkShowPixelInformation.Checked = true;
            this.chkShowPixelInformation.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkShowPixelInformation.Location = new System.Drawing.Point(10, 118);
            this.chkShowPixelInformation.Name = "chkShowPixelInformation";
            this.chkShowPixelInformation.Size = new System.Drawing.Size(133, 17);
            this.chkShowPixelInformation.TabIndex = 4;
            this.chkShowPixelInformation.Text = "Show Pixel Information";
            // 
            // tabDiagnostics
            // 
            this.tabDiagnostics.Controls.Add(this.tpgMipmaps);
            this.tabDiagnostics.Controls.Add(this.tpgHistogram);
            this.tabDiagnostics.Controls.Add(this.tpgCubeMaps);
            this.tabDiagnostics.Controls.Add(this.tpgTXISource);
            this.tabDiagnostics.Controls.Add(this.tpgValidation);
            this.tabDiagnostics.Controls.Add(this.tpgOutput);
            this.tabDiagnostics.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabDiagnostics.Location = new System.Drawing.Point(0, 0);
            this.tabDiagnostics.Name = "tabDiagnostics";
            this.tabDiagnostics.SelectedIndex = 0;
            this.tabDiagnostics.Size = new System.Drawing.Size(1190, 180);
            this.tabDiagnostics.TabIndex = 0;
            // 
            // tpgMipmaps
            // 
            this.tpgMipmaps.Controls.Add(this.spcMipmaps);
            this.tpgMipmaps.Controls.Add(this.tlsMipmaps);
            this.tpgMipmaps.Location = new System.Drawing.Point(4, 22);
            this.tpgMipmaps.Name = "tpgMipmaps";
            this.tpgMipmaps.Size = new System.Drawing.Size(1182, 154);
            this.tpgMipmaps.TabIndex = 0;
            this.tpgMipmaps.Text = "Mipmaps";
            this.tpgMipmaps.UseVisualStyleBackColor = true;
            // 
            // spcMipmaps
            // 
            this.spcMipmaps.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spcMipmaps.Location = new System.Drawing.Point(0, 25);
            this.spcMipmaps.Name = "spcMipmaps";
            // 
            // spcMipmaps.Panel1
            // 
            this.spcMipmaps.Panel1.Controls.Add(this.lvwMipmaps);
            this.spcMipmaps.Panel1MinSize = 200;
            // 
            // spcMipmaps.Panel2
            // 
            this.spcMipmaps.Panel2.Controls.Add(this.flpMipmapPreviews);
            this.spcMipmaps.Panel2MinSize = 200;
            this.spcMipmaps.Size = new System.Drawing.Size(1182, 129);
            this.spcMipmaps.SplitterDistance = 470;
            this.spcMipmaps.SplitterWidth = 6;
            this.spcMipmaps.TabIndex = 0;
            // 
            // lvwMipmaps
            // 
            this.lvwMipmaps.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colMipmapLevel,
            this.colMipmapWidth,
            this.colMipmapHeight,
            this.colMipmapSize,
            this.colMipmapOffset,
            this.colMipmapStatus});
            this.lvwMipmaps.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwMipmaps.FullRowSelect = true;
            this.lvwMipmaps.GridLines = true;
            this.lvwMipmaps.HideSelection = false;
            this.lvwMipmaps.Location = new System.Drawing.Point(0, 0);
            this.lvwMipmaps.MultiSelect = false;
            this.lvwMipmaps.Name = "lvwMipmaps";
            this.lvwMipmaps.Size = new System.Drawing.Size(470, 129);
            this.lvwMipmaps.TabIndex = 0;
            this.lvwMipmaps.UseCompatibleStateImageBehavior = false;
            this.lvwMipmaps.View = System.Windows.Forms.View.Details;
            // 
            // colMipmapLevel
            // 
            this.colMipmapLevel.Text = "Level";
            // 
            // colMipmapWidth
            // 
            this.colMipmapWidth.Text = "Width";
            this.colMipmapWidth.Width = 70;
            // 
            // colMipmapHeight
            // 
            this.colMipmapHeight.Text = "Height";
            this.colMipmapHeight.Width = 70;
            // 
            // colMipmapSize
            // 
            this.colMipmapSize.Text = "Data Size";
            this.colMipmapSize.Width = 100;
            // 
            // colMipmapOffset
            // 
            this.colMipmapOffset.Text = "Offset";
            this.colMipmapOffset.Width = 90;
            // 
            // colMipmapStatus
            // 
            this.colMipmapStatus.Text = "Status";
            this.colMipmapStatus.Width = 100;
            // 
            // flpMipmapPreviews
            // 
            this.flpMipmapPreviews.AutoScroll = true;
            this.flpMipmapPreviews.BackColor = System.Drawing.SystemColors.ControlLight;
            this.flpMipmapPreviews.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpMipmapPreviews.Location = new System.Drawing.Point(0, 0);
            this.flpMipmapPreviews.Name = "flpMipmapPreviews";
            this.flpMipmapPreviews.Padding = new System.Windows.Forms.Padding(4);
            this.flpMipmapPreviews.Size = new System.Drawing.Size(706, 129);
            this.flpMipmapPreviews.TabIndex = 0;
            this.flpMipmapPreviews.WrapContents = false;
            // 
            // tlsMipmaps
            // 
            this.tlsMipmaps.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsMipmaps.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbGenerateMipmaps,
            this.tsbRegenerateMipmaps,
            this.tsbReplaceMipmap,
            this.tsbRemoveMipmaps,
            this.tsbExportMipmap});
            this.tlsMipmaps.Location = new System.Drawing.Point(0, 0);
            this.tlsMipmaps.Name = "tlsMipmaps";
            this.tlsMipmaps.Size = new System.Drawing.Size(1182, 25);
            this.tlsMipmaps.TabIndex = 1;
            // 
            // tsbGenerateMipmaps
            // 
            this.tsbGenerateMipmaps.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbGenerateMipmaps.Name = "tsbGenerateMipmaps";
            this.tsbGenerateMipmaps.Size = new System.Drawing.Size(58, 22);
            this.tsbGenerateMipmaps.Text = "Generate";
            // 
            // tsbRegenerateMipmaps
            // 
            this.tsbRegenerateMipmaps.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRegenerateMipmaps.Name = "tsbRegenerateMipmaps";
            this.tsbRegenerateMipmaps.Size = new System.Drawing.Size(70, 22);
            this.tsbRegenerateMipmaps.Text = "Regenerate";
            // 
            // tsbReplaceMipmap
            // 
            this.tsbReplaceMipmap.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbReplaceMipmap.Name = "tsbReplaceMipmap";
            this.tsbReplaceMipmap.Size = new System.Drawing.Size(82, 22);
            this.tsbReplaceMipmap.Text = "Replace Level";
            // 
            // tsbRemoveMipmaps
            // 
            this.tsbRemoveMipmaps.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRemoveMipmaps.Name = "tsbRemoveMipmaps";
            this.tsbRemoveMipmaps.Size = new System.Drawing.Size(146, 22);
            this.tsbRemoveMipmaps.Text = "Remove Generated Levels";
            // 
            // tsbExportMipmap
            // 
            this.tsbExportMipmap.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbExportMipmap.Name = "tsbExportMipmap";
            this.tsbExportMipmap.Size = new System.Drawing.Size(75, 22);
            this.tsbExportMipmap.Text = "Export Level";
            // 
            // tpgHistogram
            // 
            this.tpgHistogram.Controls.Add(this.spcHistogram);
            this.tpgHistogram.Controls.Add(this.tlsHistogram);
            this.tpgHistogram.Location = new System.Drawing.Point(4, 22);
            this.tpgHistogram.Name = "tpgHistogram";
            this.tpgHistogram.Size = new System.Drawing.Size(1256, 154);
            this.tpgHistogram.TabIndex = 1;
            this.tpgHistogram.Text = "Histogram";
            this.tpgHistogram.UseVisualStyleBackColor = true;
            // 
            // spcHistogram
            // 
            this.spcHistogram.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spcHistogram.Location = new System.Drawing.Point(0, 25);
            this.spcHistogram.Name = "spcHistogram";
            // 
            // spcHistogram.Panel1
            // 
            this.spcHistogram.Panel1.Controls.Add(this.pnlHistogram);
            this.spcHistogram.Panel1MinSize = 200;
            // 
            // spcHistogram.Panel2
            // 
            this.spcHistogram.Panel2.Controls.Add(this.prgHistogramStatistics);
            this.spcHistogram.Panel2MinSize = 200;
            this.spcHistogram.Size = new System.Drawing.Size(1256, 129);
            this.spcHistogram.SplitterDistance = 899;
            this.spcHistogram.SplitterWidth = 6;
            this.spcHistogram.TabIndex = 0;
            // 
            // pnlHistogram
            // 
            this.pnlHistogram.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(32)))), ((int)(((byte)(35)))));
            this.pnlHistogram.Controls.Add(this.lblHistogramPlaceholder);
            this.pnlHistogram.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHistogram.Location = new System.Drawing.Point(0, 0);
            this.pnlHistogram.Name = "pnlHistogram";
            this.pnlHistogram.Size = new System.Drawing.Size(899, 129);
            this.pnlHistogram.TabIndex = 0;
            // 
            // lblHistogramPlaceholder
            // 
            this.lblHistogramPlaceholder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHistogramPlaceholder.ForeColor = System.Drawing.Color.Silver;
            this.lblHistogramPlaceholder.Location = new System.Drawing.Point(0, 0);
            this.lblHistogramPlaceholder.Name = "lblHistogramPlaceholder";
            this.lblHistogramPlaceholder.Size = new System.Drawing.Size(899, 129);
            this.lblHistogramPlaceholder.TabIndex = 0;
            this.lblHistogramPlaceholder.Text = "No histogram data available";
            this.lblHistogramPlaceholder.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // prgHistogramStatistics
            // 
            this.prgHistogramStatistics.Dock = System.Windows.Forms.DockStyle.Fill;
            this.prgHistogramStatistics.HelpVisible = false;
            this.prgHistogramStatistics.Location = new System.Drawing.Point(0, 0);
            this.prgHistogramStatistics.Name = "prgHistogramStatistics";
            this.prgHistogramStatistics.Size = new System.Drawing.Size(351, 129);
            this.prgHistogramStatistics.TabIndex = 0;
            this.prgHistogramStatistics.ToolbarVisible = false;
            // 
            // tlsHistogram
            // 
            this.tlsHistogram.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsHistogram.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tscHistogramChannel,
            this.tsbRefreshHistogram,
            this.tsbExportHistogram});
            this.tlsHistogram.Location = new System.Drawing.Point(0, 0);
            this.tlsHistogram.Name = "tlsHistogram";
            this.tlsHistogram.Size = new System.Drawing.Size(1256, 25);
            this.tlsHistogram.TabIndex = 1;
            // 
            // tscHistogramChannel
            // 
            this.tscHistogramChannel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.tscHistogramChannel.Items.AddRange(new object[] {
            "RGB Composite",
            "Luminance",
            "Red",
            "Green",
            "Blue",
            "Alpha"});
            this.tscHistogramChannel.Name = "tscHistogramChannel";
            this.tscHistogramChannel.Size = new System.Drawing.Size(130, 25);
            this.tscHistogramChannel.Text = "RGB Composite";
            // 
            // tsbRefreshHistogram
            // 
            this.tsbRefreshHistogram.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRefreshHistogram.Name = "tsbRefreshHistogram";
            this.tsbRefreshHistogram.Size = new System.Drawing.Size(109, 22);
            this.tsbRefreshHistogram.Text = "Refresh Histogram";
            // 
            // tsbExportHistogram
            // 
            this.tsbExportHistogram.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbExportHistogram.Name = "tsbExportHistogram";
            this.tsbExportHistogram.Size = new System.Drawing.Size(94, 22);
            this.tsbExportHistogram.Text = "Export Statistics";
            // 
            // tpgCubeMaps
            // 
            this.tpgCubeMaps.Controls.Add(this.lvwCubeFaces);
            this.tpgCubeMaps.Controls.Add(this.tlsCubeMaps);
            this.tpgCubeMaps.Location = new System.Drawing.Point(4, 22);
            this.tpgCubeMaps.Name = "tpgCubeMaps";
            this.tpgCubeMaps.Size = new System.Drawing.Size(1256, 154);
            this.tpgCubeMaps.TabIndex = 2;
            this.tpgCubeMaps.Text = "Cube Maps";
            this.tpgCubeMaps.UseVisualStyleBackColor = true;
            // 
            // lvwCubeFaces
            // 
            this.lvwCubeFaces.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colCubeFace,
            this.colCubeWidth,
            this.colCubeHeight,
            this.colCubeMipmaps,
            this.colCubeStatus});
            this.lvwCubeFaces.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwCubeFaces.FullRowSelect = true;
            this.lvwCubeFaces.GridLines = true;
            this.lvwCubeFaces.HideSelection = false;
            this.lvwCubeFaces.Location = new System.Drawing.Point(0, 25);
            this.lvwCubeFaces.MultiSelect = false;
            this.lvwCubeFaces.Name = "lvwCubeFaces";
            this.lvwCubeFaces.Size = new System.Drawing.Size(1256, 129);
            this.lvwCubeFaces.TabIndex = 0;
            this.lvwCubeFaces.UseCompatibleStateImageBehavior = false;
            this.lvwCubeFaces.View = System.Windows.Forms.View.Details;
            // 
            // colCubeFace
            // 
            this.colCubeFace.Text = "Cube Face";
            this.colCubeFace.Width = 220;
            // 
            // colCubeWidth
            // 
            this.colCubeWidth.Text = "Width";
            this.colCubeWidth.Width = 100;
            // 
            // colCubeHeight
            // 
            this.colCubeHeight.Text = "Height";
            this.colCubeHeight.Width = 100;
            // 
            // colCubeMipmaps
            // 
            this.colCubeMipmaps.Text = "Mipmaps";
            this.colCubeMipmaps.Width = 100;
            // 
            // colCubeStatus
            // 
            this.colCubeStatus.Text = "Status";
            this.colCubeStatus.Width = 300;
            // 
            // tlsCubeMaps
            // 
            this.tlsCubeMaps.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsCubeMaps.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbImportCubeFace,
            this.tsbExportCubeFace,
            this.tsbValidateCubeMap});
            this.tlsCubeMaps.Location = new System.Drawing.Point(0, 0);
            this.tlsCubeMaps.Name = "tlsCubeMaps";
            this.tlsCubeMaps.Size = new System.Drawing.Size(1256, 25);
            this.tlsCubeMaps.TabIndex = 1;
            // 
            // tsbImportCubeFace
            // 
            this.tsbImportCubeFace.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbImportCubeFace.Name = "tsbImportCubeFace";
            this.tsbImportCubeFace.Size = new System.Drawing.Size(74, 22);
            this.tsbImportCubeFace.Text = "Import Face";
            // 
            // tsbExportCubeFace
            // 
            this.tsbExportCubeFace.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbExportCubeFace.Name = "tsbExportCubeFace";
            this.tsbExportCubeFace.Size = new System.Drawing.Size(72, 22);
            this.tsbExportCubeFace.Text = "Export Face";
            // 
            // tsbValidateCubeMap
            // 
            this.tsbValidateCubeMap.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbValidateCubeMap.Name = "tsbValidateCubeMap";
            this.tsbValidateCubeMap.Size = new System.Drawing.Size(110, 22);
            this.tsbValidateCubeMap.Text = "Validate Cube Map";
            // 
            // tpgTXISource
            // 
            this.tpgTXISource.Controls.Add(this.rtbTXISource);
            this.tpgTXISource.Controls.Add(this.tlsTXISource);
            this.tpgTXISource.Location = new System.Drawing.Point(4, 22);
            this.tpgTXISource.Name = "tpgTXISource";
            this.tpgTXISource.Size = new System.Drawing.Size(1256, 154);
            this.tpgTXISource.TabIndex = 3;
            this.tpgTXISource.Text = "TXI Source";
            this.tpgTXISource.UseVisualStyleBackColor = true;
            // 
            // rtbTXISource
            // 
            this.rtbTXISource.AcceptsTab = true;
            this.rtbTXISource.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.rtbTXISource.DetectUrls = false;
            this.rtbTXISource.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbTXISource.Font = new System.Drawing.Font("Consolas", 10F);
            this.rtbTXISource.ForeColor = System.Drawing.Color.Gainsboro;
            this.rtbTXISource.Location = new System.Drawing.Point(0, 25);
            this.rtbTXISource.Name = "rtbTXISource";
            this.rtbTXISource.Size = new System.Drawing.Size(1256, 129);
            this.rtbTXISource.TabIndex = 0;
            this.rtbTXISource.Text = "";
            this.ttpEditor.SetToolTip(this.rtbTXISource, "Edit raw Odyssey Engine texture metadata.");
            this.rtbTXISource.WordWrap = false;
            // 
            // tlsTXISource
            // 
            this.tlsTXISource.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsTXISource.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbLoadTXISource,
            this.tsbSaveTXISource,
            this.tsbValidateTXI,
            this.tsbApplyTXISource});
            this.tlsTXISource.Location = new System.Drawing.Point(0, 0);
            this.tlsTXISource.Name = "tlsTXISource";
            this.tlsTXISource.Size = new System.Drawing.Size(1256, 25);
            this.tlsTXISource.TabIndex = 1;
            // 
            // tsbLoadTXISource
            // 
            this.tsbLoadTXISource.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbLoadTXISource.Name = "tsbLoadTXISource";
            this.tsbLoadTXISource.Size = new System.Drawing.Size(56, 22);
            this.tsbLoadTXISource.Text = "Load TXI";
            // 
            // tsbSaveTXISource
            // 
            this.tsbSaveTXISource.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbSaveTXISource.Name = "tsbSaveTXISource";
            this.tsbSaveTXISource.Size = new System.Drawing.Size(54, 22);
            this.tsbSaveTXISource.Text = "Save TXI";
            // 
            // tsbValidateTXI
            // 
            this.tsbValidateTXI.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbValidateTXI.Name = "tsbValidateTXI";
            this.tsbValidateTXI.Size = new System.Drawing.Size(71, 22);
            this.tsbValidateTXI.Text = "Validate TXI";
            // 
            // tsbApplyTXISource
            // 
            this.tsbApplyTXISource.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbApplyTXISource.Name = "tsbApplyTXISource";
            this.tsbApplyTXISource.Size = new System.Drawing.Size(91, 22);
            this.tsbApplyTXISource.Text = "Apply Changes";
            // 
            // tpgValidation
            // 
            this.tpgValidation.Controls.Add(this.lvwValidation);
            this.tpgValidation.Controls.Add(this.tlsValidation);
            this.tpgValidation.Location = new System.Drawing.Point(4, 22);
            this.tpgValidation.Name = "tpgValidation";
            this.tpgValidation.Size = new System.Drawing.Size(1256, 154);
            this.tpgValidation.TabIndex = 4;
            this.tpgValidation.Text = "Validation";
            this.tpgValidation.UseVisualStyleBackColor = true;
            // 
            // lvwValidation
            // 
            this.lvwValidation.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colValidationSeverity,
            this.colValidationCode,
            this.colValidationResource,
            this.colValidationDescription});
            this.lvwValidation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwValidation.FullRowSelect = true;
            this.lvwValidation.GridLines = true;
            this.lvwValidation.HideSelection = false;
            this.lvwValidation.Location = new System.Drawing.Point(0, 25);
            this.lvwValidation.Name = "lvwValidation";
            this.lvwValidation.Size = new System.Drawing.Size(1256, 129);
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
            // colValidationResource
            // 
            this.colValidationResource.Text = "Resource / Level";
            this.colValidationResource.Width = 220;
            // 
            // colValidationDescription
            // 
            this.colValidationDescription.Text = "Description";
            this.colValidationDescription.Width = 760;
            // 
            // tlsValidation
            // 
            this.tlsValidation.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsValidation.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbRunValidation,
            this.tsbClearValidation,
            this.tsbExportValidation});
            this.tlsValidation.Location = new System.Drawing.Point(0, 0);
            this.tlsValidation.Name = "tlsValidation";
            this.tlsValidation.Size = new System.Drawing.Size(1256, 25);
            this.tlsValidation.TabIndex = 1;
            // 
            // tsbRunValidation
            // 
            this.tsbRunValidation.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRunValidation.Name = "tsbRunValidation";
            this.tsbRunValidation.Size = new System.Drawing.Size(87, 22);
            this.tsbRunValidation.Text = "Run Validation";
            // 
            // tsbClearValidation
            // 
            this.tsbClearValidation.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbClearValidation.Name = "tsbClearValidation";
            this.tsbClearValidation.Size = new System.Drawing.Size(38, 22);
            this.tsbClearValidation.Text = "Clear";
            // 
            // tsbExportValidation
            // 
            this.tsbExportValidation.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbExportValidation.Name = "tsbExportValidation";
            this.tsbExportValidation.Size = new System.Drawing.Size(83, 22);
            this.tsbExportValidation.Text = "Export Report";
            // 
            // tpgOutput
            // 
            this.tpgOutput.Controls.Add(this.rtbOutput);
            this.tpgOutput.Controls.Add(this.tlsOutput);
            this.tpgOutput.Location = new System.Drawing.Point(4, 22);
            this.tpgOutput.Name = "tpgOutput";
            this.tpgOutput.Size = new System.Drawing.Size(1256, 154);
            this.tpgOutput.TabIndex = 5;
            this.tpgOutput.Text = "Output";
            this.tpgOutput.UseVisualStyleBackColor = true;
            // 
            // rtbOutput
            // 
            this.rtbOutput.BackColor = System.Drawing.Color.White;
            this.rtbOutput.DetectUrls = false;
            this.rtbOutput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbOutput.Font = new System.Drawing.Font("Consolas", 9F);
            this.rtbOutput.Location = new System.Drawing.Point(0, 25);
            this.rtbOutput.Name = "rtbOutput";
            this.rtbOutput.ReadOnly = true;
            this.rtbOutput.Size = new System.Drawing.Size(1256, 129);
            this.rtbOutput.TabIndex = 0;
            this.rtbOutput.Text = "Odyssey Texture Editor - Ready.";
            this.rtbOutput.WordWrap = false;
            // 
            // tlsOutput
            // 
            this.tlsOutput.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tlsOutput.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbClearOutput,
            this.tsbSaveOutput});
            this.tlsOutput.Location = new System.Drawing.Point(0, 0);
            this.tlsOutput.Name = "tlsOutput";
            this.tlsOutput.Size = new System.Drawing.Size(1256, 25);
            this.tlsOutput.TabIndex = 1;
            // 
            // tsbClearOutput
            // 
            this.tsbClearOutput.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbClearOutput.Name = "tsbClearOutput";
            this.tsbClearOutput.Size = new System.Drawing.Size(79, 22);
            this.tsbClearOutput.Text = "Clear Output";
            // 
            // tsbSaveOutput
            // 
            this.tsbSaveOutput.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbSaveOutput.Name = "tsbSaveOutput";
            this.tsbSaveOutput.Size = new System.Drawing.Size(76, 22);
            this.tsbSaveOutput.Text = "Save Output";
            // 
            // imgMipmaps
            // 
            this.imgMipmaps.ColorDepth = System.Windows.Forms.ColorDepth.Depth32Bit;
            this.imgMipmaps.ImageSize = new System.Drawing.Size(96, 96);
            this.imgMipmaps.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // stsMain
            // 
            this.stsMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.stlStatus,
            this.stlDimensions,
            this.stlEncoding,
            this.stlMipmaps,
            this.stlAlpha,
            this.stlZoom,
            this.stlModified,
            this.stpProgress});
            this.stsMain.Location = new System.Drawing.Point(0, 698);
            this.stsMain.Name = "stsMain";
            this.stsMain.Size = new System.Drawing.Size(1206, 22);
            this.stsMain.TabIndex = 5;
            // 
            // stlStatus
            // 
            this.stlStatus.Name = "stlStatus";
            this.stlStatus.Size = new System.Drawing.Size(640, 17);
            this.stlStatus.Spring = true;
            this.stlStatus.Text = "Ready";
            this.stlStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // stlDimensions
            // 
            this.stlDimensions.Name = "stlDimensions";
            this.stlDimensions.Size = new System.Drawing.Size(85, 17);
            this.stlDimensions.Text = "Dimensions: --";
            // 
            // stlEncoding
            // 
            this.stlEncoding.Name = "stlEncoding";
            this.stlEncoding.Size = new System.Drawing.Size(73, 17);
            this.stlEncoding.Text = "Encoding: --";
            // 
            // stlMipmaps
            // 
            this.stlMipmaps.Name = "stlMipmaps";
            this.stlMipmaps.Size = new System.Drawing.Size(69, 17);
            this.stlMipmaps.Text = "Mipmaps: 0";
            // 
            // stlAlpha
            // 
            this.stlAlpha.Name = "stlAlpha";
            this.stlAlpha.Size = new System.Drawing.Size(54, 17);
            this.stlAlpha.Text = "Alpha: --";
            // 
            // stlZoom
            // 
            this.stlZoom.Name = "stlZoom";
            this.stlZoom.Size = new System.Drawing.Size(58, 17);
            this.stlZoom.Text = "Zoom: Fit";
            // 
            // stlModified
            // 
            this.stlModified.Name = "stlModified";
            this.stlModified.Size = new System.Drawing.Size(70, 17);
            this.stlModified.Text = "Unmodified";
            // 
            // stpProgress
            // 
            this.stpProgress.Name = "stpProgress";
            this.stpProgress.Size = new System.Drawing.Size(140, 16);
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
            // OdysseyTextureEditorForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1206, 720);
            this.Controls.Add(this.spcMain);
            this.Controls.Add(this.pnlTextureInformation);
            this.Controls.Add(this.tlsMain);
            this.Controls.Add(this.mnuMain);
            this.Controls.Add(this.stsMain);
            this.MainMenuStrip = this.mnuMain;
            this.MinimumSize = new System.Drawing.Size(1000, 620);
            this.Name = "OdysseyTextureEditorForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Odyssey Desktop - Texture Editor";
            this.mnuMain.ResumeLayout(false);
            this.mnuMain.PerformLayout();
            this.tlsMain.ResumeLayout(false);
            this.tlsMain.PerformLayout();
            this.pnlTextureInformation.ResumeLayout(false);
            this.pnlTextureInformation.PerformLayout();
            this.spcMain.Panel1.ResumeLayout(false);
            this.spcMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcMain)).EndInit();
            this.spcMain.ResumeLayout(false);
            this.spcExplorer.Panel1.ResumeLayout(false);
            this.spcExplorer.Panel1.PerformLayout();
            this.spcExplorer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcExplorer)).EndInit();
            this.spcExplorer.ResumeLayout(false);
            this.cmsTexture.ResumeLayout(false);
            this.tlsExplorer.ResumeLayout(false);
            this.tlsExplorer.PerformLayout();
            this.pnlExplorerFilter.ResumeLayout(false);
            this.pnlExplorerFilter.PerformLayout();
            this.spcPreview.Panel1.ResumeLayout(false);
            this.spcPreview.Panel1.PerformLayout();
            this.spcPreview.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcPreview)).EndInit();
            this.spcPreview.ResumeLayout(false);
            this.pnlPreview.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picTexture)).EndInit();
            this.pnlPreviewInformation.ResumeLayout(false);
            this.pnlPreviewInformation.PerformLayout();
            this.tlsPreview.ResumeLayout(false);
            this.tlsPreview.PerformLayout();
            this.tabInspector.ResumeLayout(false);
            this.tpgProperties.ResumeLayout(false);
            this.tpgChannels.ResumeLayout(false);
            this.grpChannels.ResumeLayout(false);
            this.grpChannels.PerformLayout();
            this.grpAlpha.ResumeLayout(false);
            this.grpAlpha.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAlphaThreshold)).EndInit();
            this.grpChannelPreview.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picChannelPreview)).EndInit();
            this.tpgTXI.ResumeLayout(false);
            this.pnlTXIActions.ResumeLayout(false);
            this.tpgConversion.ResumeLayout(false);
            this.grpOutputFormat.ResumeLayout(false);
            this.grpOutputFormat.PerformLayout();
            this.grpDimensions.ResumeLayout(false);
            this.grpDimensions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudWidth)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudHeight)).EndInit();
            this.grpConversionOptions.ResumeLayout(false);
            this.grpConversionOptions.PerformLayout();
            this.tpgDisplay.ResumeLayout(false);
            this.grpBackground.ResumeLayout(false);
            this.grpBackground.PerformLayout();
            this.grpDisplayOptions.ResumeLayout(false);
            this.grpDisplayOptions.PerformLayout();
            this.tabDiagnostics.ResumeLayout(false);
            this.tpgMipmaps.ResumeLayout(false);
            this.tpgMipmaps.PerformLayout();
            this.spcMipmaps.Panel1.ResumeLayout(false);
            this.spcMipmaps.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcMipmaps)).EndInit();
            this.spcMipmaps.ResumeLayout(false);
            this.tlsMipmaps.ResumeLayout(false);
            this.tlsMipmaps.PerformLayout();
            this.tpgHistogram.ResumeLayout(false);
            this.tpgHistogram.PerformLayout();
            this.spcHistogram.Panel1.ResumeLayout(false);
            this.spcHistogram.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcHistogram)).EndInit();
            this.spcHistogram.ResumeLayout(false);
            this.pnlHistogram.ResumeLayout(false);
            this.tlsHistogram.ResumeLayout(false);
            this.tlsHistogram.PerformLayout();
            this.tpgCubeMaps.ResumeLayout(false);
            this.tpgCubeMaps.PerformLayout();
            this.tlsCubeMaps.ResumeLayout(false);
            this.tlsCubeMaps.PerformLayout();
            this.tpgTXISource.ResumeLayout(false);
            this.tpgTXISource.PerformLayout();
            this.tlsTXISource.ResumeLayout(false);
            this.tlsTXISource.PerformLayout();
            this.tpgValidation.ResumeLayout(false);
            this.tpgValidation.PerformLayout();
            this.tlsValidation.ResumeLayout(false);
            this.tlsValidation.PerformLayout();
            this.tpgOutput.ResumeLayout(false);
            this.tpgOutput.PerformLayout();
            this.tlsOutput.ResumeLayout(false);
            this.tlsOutput.PerformLayout();
            this.stsMain.ResumeLayout(false);
            this.stsMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.erpEditor)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip mnuMain;

        private System.Windows.Forms.ToolStripMenuItem mnuFile;
        private System.Windows.Forms.ToolStripMenuItem mnuFileNew;
        private System.Windows.Forms.ToolStripMenuItem mnuFileOpen;
        private System.Windows.Forms.ToolStripMenuItem mnuFileSave;
        private System.Windows.Forms.ToolStripMenuItem mnuFileSaveAs;
        private System.Windows.Forms.ToolStripSeparator mnuFileSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuFileImport;
        private System.Windows.Forms.ToolStripMenuItem mnuFileExport;
        private System.Windows.Forms.ToolStripSeparator mnuFileSeparator2;
        private System.Windows.Forms.ToolStripMenuItem mnuFileClose;

        private System.Windows.Forms.ToolStripMenuItem mnuEdit;
        private System.Windows.Forms.ToolStripMenuItem mnuEditUndo;
        private System.Windows.Forms.ToolStripMenuItem mnuEditRedo;
        private System.Windows.Forms.ToolStripSeparator mnuEditSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuEditCopy;
        private System.Windows.Forms.ToolStripMenuItem mnuEditPaste;
        private System.Windows.Forms.ToolStripMenuItem mnuEditReplace;

        private System.Windows.Forms.ToolStripMenuItem mnuTexture;
        private System.Windows.Forms.ToolStripMenuItem mnuTextureResize;
        private System.Windows.Forms.ToolStripMenuItem mnuTextureCrop;
        private System.Windows.Forms.ToolStripMenuItem mnuTextureRotateLeft;
        private System.Windows.Forms.ToolStripMenuItem mnuTextureRotateRight;
        private System.Windows.Forms.ToolStripMenuItem mnuTextureFlipHorizontal;
        private System.Windows.Forms.ToolStripMenuItem mnuTextureFlipVertical;
        private System.Windows.Forms.ToolStripSeparator mnuTextureSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuTextureConvert;
        private System.Windows.Forms.ToolStripMenuItem mnuTextureProperties;

        private System.Windows.Forms.ToolStripMenuItem mnuChannels;
        private System.Windows.Forms.ToolStripMenuItem mnuChannelsRGBA;
        private System.Windows.Forms.ToolStripMenuItem mnuChannelsRGB;
        private System.Windows.Forms.ToolStripMenuItem mnuChannelsRed;
        private System.Windows.Forms.ToolStripMenuItem mnuChannelsGreen;
        private System.Windows.Forms.ToolStripMenuItem mnuChannelsBlue;
        private System.Windows.Forms.ToolStripMenuItem mnuChannelsAlpha;
        private System.Windows.Forms.ToolStripSeparator mnuChannelsSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuChannelsImportAlpha;
        private System.Windows.Forms.ToolStripMenuItem mnuChannelsExportAlpha;
        private System.Windows.Forms.ToolStripMenuItem mnuChannelsInvertAlpha;
        private System.Windows.Forms.ToolStripMenuItem mnuChannelsRemoveAlpha;

        private System.Windows.Forms.ToolStripMenuItem mnuMipmaps;
        private System.Windows.Forms.ToolStripMenuItem mnuMipmapsGenerate;
        private System.Windows.Forms.ToolStripMenuItem mnuMipmapsRegenerate;
        private System.Windows.Forms.ToolStripMenuItem mnuMipmapsRemove;
        private System.Windows.Forms.ToolStripMenuItem mnuMipmapsReplace;
        private System.Windows.Forms.ToolStripMenuItem mnuMipmapsExport;

        private System.Windows.Forms.ToolStripMenuItem mnuView;
        private System.Windows.Forms.ToolStripMenuItem mnuViewZoomIn;
        private System.Windows.Forms.ToolStripMenuItem mnuViewZoomOut;
        private System.Windows.Forms.ToolStripMenuItem mnuViewActualSize;
        private System.Windows.Forms.ToolStripMenuItem mnuViewFit;
        private System.Windows.Forms.ToolStripSeparator mnuViewSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuViewCheckerboard;
        private System.Windows.Forms.ToolStripMenuItem mnuViewPixelGrid;
        private System.Windows.Forms.ToolStripMenuItem mnuViewHistogram;

        private System.Windows.Forms.ToolStripMenuItem mnuTools;
        private System.Windows.Forms.ToolStripMenuItem mnuToolsValidate;
        private System.Windows.Forms.ToolStripMenuItem mnuToolsEditTXI;
        private System.Windows.Forms.ToolStripMenuItem mnuToolsBatchConvert;
        private System.Windows.Forms.ToolStripMenuItem mnuToolsExportReport;

        private System.Windows.Forms.ToolStrip tlsMain;
        private System.Windows.Forms.ToolStripButton tsbNew;
        private System.Windows.Forms.ToolStripButton tsbOpen;
        private System.Windows.Forms.ToolStripButton tsbSave;
        private System.Windows.Forms.ToolStripButton tsbSaveAs;
        private System.Windows.Forms.ToolStripSeparator tlsSeparator1;
        private System.Windows.Forms.ToolStripButton tsbImport;
        private System.Windows.Forms.ToolStripButton tsbExport;
        private System.Windows.Forms.ToolStripSeparator tlsSeparator2;
        private System.Windows.Forms.ToolStripButton tsbUndo;
        private System.Windows.Forms.ToolStripButton tsbRedo;
        private System.Windows.Forms.ToolStripSeparator tlsSeparator3;
        private System.Windows.Forms.ToolStripButton tsbResize;
        private System.Windows.Forms.ToolStripButton tsbConvert;
        private System.Windows.Forms.ToolStripButton tsbValidate;

        private System.Windows.Forms.Panel pnlTextureInformation;
        private System.Windows.Forms.Label lblResourceName;
        private System.Windows.Forms.Label lblTargetGame;
        private System.Windows.Forms.ComboBox cboTargetGame;
        private System.Windows.Forms.Label lblTextureFormat;
        private System.Windows.Forms.TextBox txtTextureFormat;

        private System.Windows.Forms.SplitContainer spcMain;
        private System.Windows.Forms.SplitContainer spcExplorer;
        private System.Windows.Forms.SplitContainer spcPreview;

        private System.Windows.Forms.Label lblExplorer;
        private System.Windows.Forms.Panel pnlExplorerFilter;
        private System.Windows.Forms.TextBox txtExplorerFilter;
        private System.Windows.Forms.Button btnClearFilter;
        private System.Windows.Forms.TreeView tvwTextures;

        private System.Windows.Forms.ToolStrip tlsExplorer;
        private System.Windows.Forms.ToolStripButton tsbExpandAll;
        private System.Windows.Forms.ToolStripButton tsbCollapseAll;
        private System.Windows.Forms.ToolStripButton tsbRefreshExplorer;

        private System.Windows.Forms.Panel pnlPreview;
        private System.Windows.Forms.PictureBox picTexture;
        private System.Windows.Forms.Label lblPreviewPlaceholder;

        private System.Windows.Forms.ToolStrip tlsPreview;
        private System.Windows.Forms.ToolStripLabel tslChannel;
        private System.Windows.Forms.ToolStripComboBox tscChannel;
        private System.Windows.Forms.ToolStripLabel tslMipmap;
        private System.Windows.Forms.ToolStripComboBox tscMipmap;
        private System.Windows.Forms.ToolStripLabel tslZoom;
        private System.Windows.Forms.ToolStripComboBox tscZoom;
        private System.Windows.Forms.ToolStripButton tsbFit;
        private System.Windows.Forms.ToolStripButton tsbActualSize;
        private System.Windows.Forms.ToolStripButton tsbCheckerboard;
        private System.Windows.Forms.ToolStripButton tsbPixelGrid;

        private System.Windows.Forms.Panel pnlPreviewInformation;
        private System.Windows.Forms.Label lblPixelPosition;
        private System.Windows.Forms.Label lblPixelColour;
        private System.Windows.Forms.Panel pnlPixelColour;

        private System.Windows.Forms.TabControl tabInspector;
        private System.Windows.Forms.TabPage tpgProperties;
        private System.Windows.Forms.TabPage tpgChannels;
        private System.Windows.Forms.TabPage tpgTXI;
        private System.Windows.Forms.TabPage tpgConversion;
        private System.Windows.Forms.TabPage tpgDisplay;

        private System.Windows.Forms.PropertyGrid prgTextureProperties;

        private System.Windows.Forms.GroupBox grpChannels;
        private System.Windows.Forms.CheckBox chkRed;
        private System.Windows.Forms.CheckBox chkGreen;
        private System.Windows.Forms.CheckBox chkBlue;
        private System.Windows.Forms.CheckBox chkAlpha;
        private System.Windows.Forms.CheckBox chkChannelGrayscale;

        private System.Windows.Forms.GroupBox grpAlpha;
        private System.Windows.Forms.Button btnImportAlpha;
        private System.Windows.Forms.Button btnExportAlpha;
        private System.Windows.Forms.Button btnInvertAlpha;
        private System.Windows.Forms.Button btnRemoveAlpha;
        private System.Windows.Forms.Label lblAlphaThreshold;
        private System.Windows.Forms.NumericUpDown nudAlphaThreshold;
        private System.Windows.Forms.Button btnApplyAlphaThreshold;

        private System.Windows.Forms.GroupBox grpChannelPreview;
        private System.Windows.Forms.PictureBox picChannelPreview;

        private System.Windows.Forms.PropertyGrid prgTXIProperties;
        private System.Windows.Forms.Panel pnlTXIActions;
        private System.Windows.Forms.Button btnLoadTXI;
        private System.Windows.Forms.Button btnSaveTXI;
        private System.Windows.Forms.Button btnApplyTXI;
        private System.Windows.Forms.Button btnResetTXI;

        private System.Windows.Forms.GroupBox grpOutputFormat;
        private System.Windows.Forms.Label lblOutputFormat;
        private System.Windows.Forms.ComboBox cboOutputFormat;
        private System.Windows.Forms.Label lblEncoding;
        private System.Windows.Forms.ComboBox cboEncoding;

        private System.Windows.Forms.GroupBox grpDimensions;
        private System.Windows.Forms.Label lblWidth;
        private System.Windows.Forms.NumericUpDown nudWidth;
        private System.Windows.Forms.Label lblHeight;
        private System.Windows.Forms.NumericUpDown nudHeight;
        private System.Windows.Forms.CheckBox chkMaintainAspectRatio;
        private System.Windows.Forms.Label lblResampling;
        private System.Windows.Forms.ComboBox cboResampling;

        private System.Windows.Forms.GroupBox grpConversionOptions;
        private System.Windows.Forms.CheckBox chkPreserveAlpha;
        private System.Windows.Forms.CheckBox chkPreserveTXI;
        private System.Windows.Forms.CheckBox chkGenerateMipmaps;
        private System.Windows.Forms.CheckBox chkPreserveOriginal;
        private System.Windows.Forms.CheckBox chkValidateOutput;

        private System.Windows.Forms.Button btnApplyConversion;
        private System.Windows.Forms.Button btnResetConversion;

        private System.Windows.Forms.GroupBox grpBackground;
        private System.Windows.Forms.RadioButton rdoBackgroundCheckerboard;
        private System.Windows.Forms.RadioButton rdoBackgroundBlack;
        private System.Windows.Forms.RadioButton rdoBackgroundWhite;
        private System.Windows.Forms.RadioButton rdoBackgroundCustom;
        private System.Windows.Forms.Button btnBackgroundColour;

        private System.Windows.Forms.GroupBox grpDisplayOptions;
        private System.Windows.Forms.CheckBox chkShowPixelGrid;
        private System.Windows.Forms.CheckBox chkShowTextureBounds;
        private System.Windows.Forms.CheckBox chkShowTransparency;
        private System.Windows.Forms.CheckBox chkSmoothPreview;
        private System.Windows.Forms.CheckBox chkShowPixelInformation;

        private System.Windows.Forms.TabControl tabDiagnostics;
        private System.Windows.Forms.TabPage tpgMipmaps;
        private System.Windows.Forms.TabPage tpgHistogram;
        private System.Windows.Forms.TabPage tpgCubeMaps;
        private System.Windows.Forms.TabPage tpgTXISource;
        private System.Windows.Forms.TabPage tpgValidation;
        private System.Windows.Forms.TabPage tpgOutput;

        private System.Windows.Forms.ToolStrip tlsMipmaps;
        private System.Windows.Forms.ToolStripButton tsbGenerateMipmaps;
        private System.Windows.Forms.ToolStripButton tsbRegenerateMipmaps;
        private System.Windows.Forms.ToolStripButton tsbReplaceMipmap;
        private System.Windows.Forms.ToolStripButton tsbRemoveMipmaps;
        private System.Windows.Forms.ToolStripButton tsbExportMipmap;

        private System.Windows.Forms.SplitContainer spcMipmaps;
        private System.Windows.Forms.ListView lvwMipmaps;
        private System.Windows.Forms.ColumnHeader colMipmapLevel;
        private System.Windows.Forms.ColumnHeader colMipmapWidth;
        private System.Windows.Forms.ColumnHeader colMipmapHeight;
        private System.Windows.Forms.ColumnHeader colMipmapSize;
        private System.Windows.Forms.ColumnHeader colMipmapOffset;
        private System.Windows.Forms.ColumnHeader colMipmapStatus;

        private System.Windows.Forms.FlowLayoutPanel flpMipmapPreviews;
        private System.Windows.Forms.ImageList imgMipmaps;

        private System.Windows.Forms.ToolStrip tlsHistogram;
        private System.Windows.Forms.ToolStripComboBox tscHistogramChannel;
        private System.Windows.Forms.ToolStripButton tsbRefreshHistogram;
        private System.Windows.Forms.ToolStripButton tsbExportHistogram;
        private System.Windows.Forms.SplitContainer spcHistogram;
        private System.Windows.Forms.Panel pnlHistogram;
        private System.Windows.Forms.Label lblHistogramPlaceholder;
        private System.Windows.Forms.PropertyGrid prgHistogramStatistics;

        private System.Windows.Forms.ToolStrip tlsCubeMaps;
        private System.Windows.Forms.ToolStripButton tsbImportCubeFace;
        private System.Windows.Forms.ToolStripButton tsbExportCubeFace;
        private System.Windows.Forms.ToolStripButton tsbValidateCubeMap;

        private System.Windows.Forms.ListView lvwCubeFaces;
        private System.Windows.Forms.ColumnHeader colCubeFace;
        private System.Windows.Forms.ColumnHeader colCubeWidth;
        private System.Windows.Forms.ColumnHeader colCubeHeight;
        private System.Windows.Forms.ColumnHeader colCubeMipmaps;
        private System.Windows.Forms.ColumnHeader colCubeStatus;

        private System.Windows.Forms.ToolStrip tlsTXISource;
        private System.Windows.Forms.ToolStripButton tsbLoadTXISource;
        private System.Windows.Forms.ToolStripButton tsbSaveTXISource;
        private System.Windows.Forms.ToolStripButton tsbValidateTXI;
        private System.Windows.Forms.ToolStripButton tsbApplyTXISource;
        private System.Windows.Forms.RichTextBox rtbTXISource;

        private System.Windows.Forms.ToolStrip tlsValidation;
        private System.Windows.Forms.ToolStripButton tsbRunValidation;
        private System.Windows.Forms.ToolStripButton tsbClearValidation;
        private System.Windows.Forms.ToolStripButton tsbExportValidation;

        private System.Windows.Forms.ListView lvwValidation;
        private System.Windows.Forms.ColumnHeader colValidationSeverity;
        private System.Windows.Forms.ColumnHeader colValidationCode;
        private System.Windows.Forms.ColumnHeader colValidationResource;
        private System.Windows.Forms.ColumnHeader colValidationDescription;

        private System.Windows.Forms.ToolStrip tlsOutput;
        private System.Windows.Forms.ToolStripButton tsbClearOutput;
        private System.Windows.Forms.ToolStripButton tsbSaveOutput;
        private System.Windows.Forms.RichTextBox rtbOutput;

        private System.Windows.Forms.ContextMenuStrip cmsTexture;
        private System.Windows.Forms.ToolStripMenuItem mnuContextCopy;
        private System.Windows.Forms.ToolStripMenuItem mnuContextReplace;
        private System.Windows.Forms.ToolStripMenuItem mnuContextExport;
        private System.Windows.Forms.ToolStripSeparator mnuContextSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuContextFit;
        private System.Windows.Forms.ToolStripMenuItem mnuContextActualSize;
        private System.Windows.Forms.ToolStripSeparator mnuContextSeparator2;
        private System.Windows.Forms.ToolStripMenuItem mnuContextProperties;

        private System.Windows.Forms.StatusStrip stsMain;
        private System.Windows.Forms.ToolStripStatusLabel stlStatus;
        private System.Windows.Forms.ToolStripStatusLabel stlDimensions;
        private System.Windows.Forms.ToolStripStatusLabel stlEncoding;
        private System.Windows.Forms.ToolStripStatusLabel stlMipmaps;
        private System.Windows.Forms.ToolStripStatusLabel stlAlpha;
        private System.Windows.Forms.ToolStripStatusLabel stlZoom;
        private System.Windows.Forms.ToolStripStatusLabel stlModified;
        private System.Windows.Forms.ToolStripProgressBar stpProgress;

        private System.Windows.Forms.OpenFileDialog ofdTexture;
        private System.Windows.Forms.SaveFileDialog sfdTexture;
        private System.Windows.Forms.OpenFileDialog ofdImportTexture;
        private System.Windows.Forms.SaveFileDialog sfdExportTexture;
        private System.Windows.Forms.OpenFileDialog ofdTXI;
        private System.Windows.Forms.SaveFileDialog sfdTXI;
        private System.Windows.Forms.OpenFileDialog ofdAlpha;
        private System.Windows.Forms.SaveFileDialog sfdAlpha;
        private System.Windows.Forms.SaveFileDialog sfdReport;
        private System.Windows.Forms.SaveFileDialog sfdOutput;
        private System.Windows.Forms.ColorDialog dlgBackgroundColour;

        private System.Windows.Forms.ToolTip ttpEditor;
        private System.Windows.Forms.ErrorProvider erpEditor;
        private System.ComponentModel.BackgroundWorker bgwTexture;
    }
}