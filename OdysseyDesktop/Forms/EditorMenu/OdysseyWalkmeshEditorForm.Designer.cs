namespace OdysseyDesktop.Forms.EditorMenu
{
    partial class OdysseyWalkmeshEditorForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">
        /// true if managed resources should be disposed;
        /// otherwise, false.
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
            this.mnuEditCut = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEditCopy = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEditPaste = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEditDelete = new System.Windows.Forms.ToolStripMenuItem();

            this.mnuSelection = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSelectionObject = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSelectionVertex = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSelectionEdge = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSelectionFace = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSelectionSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuSelectionAll = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSelectionNone = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSelectionInvert = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSelectionConnected = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSelectionByMaterial = new System.Windows.Forms.ToolStripMenuItem();

            this.mnuGeometry = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuGeometryAddVertex = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuGeometryCreateFace = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuGeometryDeleteSelected = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuGeometrySeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuGeometryWeldVertices = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuGeometrySplitEdge = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuGeometryFlipEdge = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuGeometryFlipFace = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuGeometrySeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuGeometryRecalculateNormals = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuGeometryRebuildAdjacency = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuGeometryRebuildAABB = new System.Windows.Forms.ToolStripMenuItem();

            this.mnuSurface = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSurfaceAssignMaterial = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSurfaceSelectWalkable = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSurfaceSelectNonWalkable = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSurfaceMaterialReference = new System.Windows.Forms.ToolStripMenuItem();

            this.mnuView = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuViewPerspective = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuViewTop = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuViewFront = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuViewSide = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuViewSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuViewWireframe = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuViewSolid = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuViewSurfaceMaterials = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuViewSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuViewFitAll = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuViewFitSelection = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuViewReset = new System.Windows.Forms.ToolStripMenuItem();

            this.mnuTools = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuToolsValidate = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuToolsFindDegenerateFaces = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuToolsFindDuplicateVertices = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuToolsFindOpenEdges = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuToolsFindInvalidAdjacency = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuToolsSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuToolsRebuildWalkmesh = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuToolsExportReport = new System.Windows.Forms.ToolStripMenuItem();

            this.tlsMain = new System.Windows.Forms.ToolStrip();
            this.tsbNew = new System.Windows.Forms.ToolStripButton();
            this.tsbOpen = new System.Windows.Forms.ToolStripButton();
            this.tsbSave = new System.Windows.Forms.ToolStripButton();
            this.tlsSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbUndo = new System.Windows.Forms.ToolStripButton();
            this.tsbRedo = new System.Windows.Forms.ToolStripButton();
            this.tlsSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbSelect = new System.Windows.Forms.ToolStripButton();
            this.tsbMove = new System.Windows.Forms.ToolStripButton();
            this.tsbRotate = new System.Windows.Forms.ToolStripButton();
            this.tsbScale = new System.Windows.Forms.ToolStripButton();
            this.tlsSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbValidate = new System.Windows.Forms.ToolStripButton();
            this.tsbRebuild = new System.Windows.Forms.ToolStripButton();

            this.pnlResourceInformation = new System.Windows.Forms.Panel();
            this.lblResourceName = new System.Windows.Forms.Label();
            this.lblResourceFormat = new System.Windows.Forms.Label();
            this.lblGeometryInformation = new System.Windows.Forms.Label();

            this.spcMain = new System.Windows.Forms.SplitContainer();
            this.spcExplorer = new System.Windows.Forms.SplitContainer();
            this.spcViewport = new System.Windows.Forms.SplitContainer();

            this.lblExplorer = new System.Windows.Forms.Label();
            this.tvwWalkmesh = new System.Windows.Forms.TreeView();

            this.grpSelectionMode = new System.Windows.Forms.GroupBox();
            this.radObject = new System.Windows.Forms.RadioButton();
            this.radVertex = new System.Windows.Forms.RadioButton();
            this.radEdge = new System.Windows.Forms.RadioButton();
            this.radFace = new System.Windows.Forms.RadioButton();

            this.pnlViewport = new System.Windows.Forms.Panel();
            this.lblViewportPlaceholder = new System.Windows.Forms.Label();
            this.tlsViewport = new System.Windows.Forms.ToolStrip();
            this.tscProjection = new System.Windows.Forms.ToolStripComboBox();
            this.tscRenderMode = new System.Windows.Forms.ToolStripComboBox();
            this.tsbFitAll = new System.Windows.Forms.ToolStripButton();
            this.tsbFitSelection = new System.Windows.Forms.ToolStripButton();
            this.tsbResetView = new System.Windows.Forms.ToolStripButton();
            this.tlsViewportSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbShowGrid = new System.Windows.Forms.ToolStripButton();
            this.tsbShowVertices = new System.Windows.Forms.ToolStripButton();
            this.tsbShowNormals = new System.Windows.Forms.ToolStripButton();
            this.tsbShowBoundaries = new System.Windows.Forms.ToolStripButton();

            this.tabProperties = new System.Windows.Forms.TabControl();
            this.tpgProperties = new System.Windows.Forms.TabPage();
            this.tpgSurface = new System.Windows.Forms.TabPage();
            this.tpgTransform = new System.Windows.Forms.TabPage();
            this.tpgDisplay = new System.Windows.Forms.TabPage();

            this.prgProperties = new System.Windows.Forms.PropertyGrid();

            this.lblSurfaceMaterial = new System.Windows.Forms.Label();
            this.cboSurfaceMaterial = new System.Windows.Forms.ComboBox();
            this.lblMaterialID = new System.Windows.Forms.Label();
            this.txtMaterialID = new System.Windows.Forms.TextBox();
            this.lblWalkability = new System.Windows.Forms.Label();
            this.txtWalkability = new System.Windows.Forms.TextBox();
            this.pnlSurfaceColour = new System.Windows.Forms.Panel();
            this.btnAssignMaterial = new System.Windows.Forms.Button();
            this.btnSelectByMaterial = new System.Windows.Forms.Button();
            this.btnMaterialReference = new System.Windows.Forms.Button();
            this.lblSurfaceDescription = new System.Windows.Forms.Label();

            this.grpPosition = new System.Windows.Forms.GroupBox();
            this.lblPositionX = new System.Windows.Forms.Label();
            this.lblPositionY = new System.Windows.Forms.Label();
            this.lblPositionZ = new System.Windows.Forms.Label();
            this.nudPositionX = new System.Windows.Forms.NumericUpDown();
            this.nudPositionY = new System.Windows.Forms.NumericUpDown();
            this.nudPositionZ = new System.Windows.Forms.NumericUpDown();

            this.grpRotation = new System.Windows.Forms.GroupBox();
            this.lblRotationX = new System.Windows.Forms.Label();
            this.lblRotationY = new System.Windows.Forms.Label();
            this.lblRotationZ = new System.Windows.Forms.Label();
            this.nudRotationX = new System.Windows.Forms.NumericUpDown();
            this.nudRotationY = new System.Windows.Forms.NumericUpDown();
            this.nudRotationZ = new System.Windows.Forms.NumericUpDown();

            this.grpScale = new System.Windows.Forms.GroupBox();
            this.lblScaleX = new System.Windows.Forms.Label();
            this.lblScaleY = new System.Windows.Forms.Label();
            this.lblScaleZ = new System.Windows.Forms.Label();
            this.nudScaleX = new System.Windows.Forms.NumericUpDown();
            this.nudScaleY = new System.Windows.Forms.NumericUpDown();
            this.nudScaleZ = new System.Windows.Forms.NumericUpDown();
            this.chkUniformScale = new System.Windows.Forms.CheckBox();

            this.lblTransformSpace = new System.Windows.Forms.Label();
            this.cboTransformSpace = new System.Windows.Forms.ComboBox();
            this.btnApplyTransform = new System.Windows.Forms.Button();
            this.btnResetTransform = new System.Windows.Forms.Button();

            this.chkDisplayGrid = new System.Windows.Forms.CheckBox();
            this.chkDisplayAxes = new System.Windows.Forms.CheckBox();
            this.chkDisplayVertices = new System.Windows.Forms.CheckBox();
            this.chkDisplayEdges = new System.Windows.Forms.CheckBox();
            this.chkDisplayFaces = new System.Windows.Forms.CheckBox();
            this.chkDisplayNormals = new System.Windows.Forms.CheckBox();
            this.chkDisplayFaceIndices = new System.Windows.Forms.CheckBox();
            this.chkDisplayVertexIndices = new System.Windows.Forms.CheckBox();
            this.chkDisplaySurfaceColours = new System.Windows.Forms.CheckBox();
            this.chkDisplayBoundaries = new System.Windows.Forms.CheckBox();
            this.chkDisplayTransitions = new System.Windows.Forms.CheckBox();
            this.chkDisplayAABB = new System.Windows.Forms.CheckBox();
            this.chkBackfaceCulling = new System.Windows.Forms.CheckBox();
            this.chkSnapToGrid = new System.Windows.Forms.CheckBox();
            this.lblGridSpacing = new System.Windows.Forms.Label();
            this.nudGridSpacing = new System.Windows.Forms.NumericUpDown();

            this.tabDiagnostics = new System.Windows.Forms.TabControl();
            this.tpgVertices = new System.Windows.Forms.TabPage();
            this.tpgFaces = new System.Windows.Forms.TabPage();
            this.tpgEdges = new System.Windows.Forms.TabPage();
            this.tpgAdjacency = new System.Windows.Forms.TabPage();
            this.tpgValidation = new System.Windows.Forms.TabPage();
            this.tpgOutput = new System.Windows.Forms.TabPage();

            this.lvwVertices = new System.Windows.Forms.ListView();
            this.colVertexIndex = new System.Windows.Forms.ColumnHeader();
            this.colVertexX = new System.Windows.Forms.ColumnHeader();
            this.colVertexY = new System.Windows.Forms.ColumnHeader();
            this.colVertexZ = new System.Windows.Forms.ColumnHeader();
            this.colVertexConnectedFaces = new System.Windows.Forms.ColumnHeader();
            this.colVertexStatus = new System.Windows.Forms.ColumnHeader();

            this.lvwFaces = new System.Windows.Forms.ListView();
            this.colFaceIndex = new System.Windows.Forms.ColumnHeader();
            this.colFaceVertexA = new System.Windows.Forms.ColumnHeader();
            this.colFaceVertexB = new System.Windows.Forms.ColumnHeader();
            this.colFaceVertexC = new System.Windows.Forms.ColumnHeader();
            this.colFaceMaterial = new System.Windows.Forms.ColumnHeader();
            this.colFaceWalkable = new System.Windows.Forms.ColumnHeader();
            this.colFaceNormal = new System.Windows.Forms.ColumnHeader();
            this.colFaceArea = new System.Windows.Forms.ColumnHeader();

            this.lvwEdges = new System.Windows.Forms.ListView();
            this.colEdgeIndex = new System.Windows.Forms.ColumnHeader();
            this.colEdgeVertexA = new System.Windows.Forms.ColumnHeader();
            this.colEdgeVertexB = new System.Windows.Forms.ColumnHeader();
            this.colEdgeFaceA = new System.Windows.Forms.ColumnHeader();
            this.colEdgeFaceB = new System.Windows.Forms.ColumnHeader();
            this.colEdgeLength = new System.Windows.Forms.ColumnHeader();
            this.colEdgeBoundary = new System.Windows.Forms.ColumnHeader();
            this.colEdgeTransition = new System.Windows.Forms.ColumnHeader();

            this.lvwAdjacency = new System.Windows.Forms.ListView();
            this.colAdjacencyFace = new System.Windows.Forms.ColumnHeader();
            this.colAdjacencyEdgeA = new System.Windows.Forms.ColumnHeader();
            this.colAdjacencyEdgeB = new System.Windows.Forms.ColumnHeader();
            this.colAdjacencyEdgeC = new System.Windows.Forms.ColumnHeader();
            this.colAdjacencyStatus = new System.Windows.Forms.ColumnHeader();

            this.tlsValidation = new System.Windows.Forms.ToolStrip();
            this.tsbRunValidation = new System.Windows.Forms.ToolStripButton();
            this.tsbClearValidation = new System.Windows.Forms.ToolStripButton();
            this.tsbExportValidation = new System.Windows.Forms.ToolStripButton();

            this.lvwValidation = new System.Windows.Forms.ListView();
            this.colValidationSeverity = new System.Windows.Forms.ColumnHeader();
            this.colValidationCode = new System.Windows.Forms.ColumnHeader();
            this.colValidationElement = new System.Windows.Forms.ColumnHeader();
            this.colValidationIndex = new System.Windows.Forms.ColumnHeader();
            this.colValidationDescription = new System.Windows.Forms.ColumnHeader();

            this.tlsOutput = new System.Windows.Forms.ToolStrip();
            this.tsbClearOutput = new System.Windows.Forms.ToolStripButton();
            this.tsbSaveOutput = new System.Windows.Forms.ToolStripButton();
            this.rtbOutput = new System.Windows.Forms.RichTextBox();

            this.cmsGeometry = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuContextSelect = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuContextFocus = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuContextSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuContextCopy = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuContextDelete = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuContextSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuContextProperties = new System.Windows.Forms.ToolStripMenuItem();

            this.stsMain = new System.Windows.Forms.StatusStrip();
            this.stlStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlSelectionCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlVertexCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlFaceCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlEdgeCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlErrorCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.stpProgress = new System.Windows.Forms.ToolStripProgressBar();

            this.ofdWalkmesh = new System.Windows.Forms.OpenFileDialog();
            this.sfdWalkmesh = new System.Windows.Forms.SaveFileDialog();
            this.ofdImportGeometry = new System.Windows.Forms.OpenFileDialog();
            this.sfdExportGeometry = new System.Windows.Forms.SaveFileDialog();
            this.sfdValidationReport = new System.Windows.Forms.SaveFileDialog();
            this.sfdOutput = new System.Windows.Forms.SaveFileDialog();

            this.ttpEditor = new System.Windows.Forms.ToolTip(this.components);
            this.bgwWalkmesh = new System.ComponentModel.BackgroundWorker();

            this.mnuMain.SuspendLayout();
            this.tlsMain.SuspendLayout();
            this.pnlResourceInformation.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.spcMain)).BeginInit();
            this.spcMain.Panel1.SuspendLayout();
            this.spcMain.Panel2.SuspendLayout();
            this.spcMain.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.spcExplorer)).BeginInit();
            this.spcExplorer.Panel1.SuspendLayout();
            this.spcExplorer.Panel2.SuspendLayout();
            this.spcExplorer.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.spcViewport)).BeginInit();
            this.spcViewport.Panel1.SuspendLayout();
            this.spcViewport.Panel2.SuspendLayout();
            this.spcViewport.SuspendLayout();

            this.grpSelectionMode.SuspendLayout();
            this.pnlViewport.SuspendLayout();
            this.tlsViewport.SuspendLayout();

            this.tabProperties.SuspendLayout();
            this.tpgProperties.SuspendLayout();
            this.tpgSurface.SuspendLayout();
            this.tpgTransform.SuspendLayout();
            this.tpgDisplay.SuspendLayout();

            this.grpPosition.SuspendLayout();
            this.grpRotation.SuspendLayout();
            this.grpScale.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.nudPositionX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPositionY)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPositionZ)).BeginInit();

            ((System.ComponentModel.ISupportInitialize)(this.nudRotationX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRotationY)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRotationZ)).BeginInit();

            ((System.ComponentModel.ISupportInitialize)(this.nudScaleX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudScaleY)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudScaleZ)).BeginInit();

            ((System.ComponentModel.ISupportInitialize)(this.nudGridSpacing)).BeginInit();

            this.tabDiagnostics.SuspendLayout();
            this.tpgVertices.SuspendLayout();
            this.tpgFaces.SuspendLayout();
            this.tpgEdges.SuspendLayout();
            this.tpgAdjacency.SuspendLayout();
            this.tpgValidation.SuspendLayout();
            this.tpgOutput.SuspendLayout();

            this.tlsValidation.SuspendLayout();
            this.tlsOutput.SuspendLayout();
            this.cmsGeometry.SuspendLayout();
            this.stsMain.SuspendLayout();

            this.SuspendLayout();

            //
            // mnuMain
            //
            this.mnuMain.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[]
                {
                    this.mnuFile,
                    this.mnuEdit,
                    this.mnuSelection,
                    this.mnuGeometry,
                    this.mnuSurface,
                    this.mnuView,
                    this.mnuTools
                });

            this.mnuMain.Location = new System.Drawing.Point(0, 0);
            this.mnuMain.Name = "mnuMain";
            this.mnuMain.Size = new System.Drawing.Size(1280, 24);

            //
            // mnuFile
            //
            this.mnuFile.Text = "&File";
            this.mnuFile.DropDownItems.AddRange(
                new System.Windows.Forms.ToolStripItem[]
                {
                    this.mnuFileNew,
                    this.mnuFileOpen,
                    this.mnuFileSave,
                    this.mnuFileSaveAs,
                    this.mnuFileSeparator1,
                    this.mnuFileImport,
                    this.mnuFileExport,
                    this.mnuFileSeparator2,
                    this.mnuFileClose
                });

            this.mnuFileNew.Text = "&New Walkmesh";
            this.mnuFileNew.ShortcutKeys =
                System.Windows.Forms.Keys.Control |
                System.Windows.Forms.Keys.N;

            this.mnuFileOpen.Text = "&Open Walkmesh...";
            this.mnuFileOpen.ShortcutKeys =
                System.Windows.Forms.Keys.Control |
                System.Windows.Forms.Keys.O;

            this.mnuFileSave.Text = "&Save";
            this.mnuFileSave.ShortcutKeys =
                System.Windows.Forms.Keys.Control |
                System.Windows.Forms.Keys.S;

            this.mnuFileSaveAs.Text = "Save &As...";
            this.mnuFileImport.Text = "Import Geometry...";
            this.mnuFileExport.Text = "Export Geometry...";
            this.mnuFileClose.Text = "&Close";

            //
            // mnuEdit
            //
            this.mnuEdit.Text = "&Edit";
            this.mnuEdit.DropDownItems.AddRange(
                new System.Windows.Forms.ToolStripItem[]
                {
                    this.mnuEditUndo,
                    this.mnuEditRedo,
                    this.mnuEditSeparator1,
                    this.mnuEditCut,
                    this.mnuEditCopy,
                    this.mnuEditPaste,
                    this.mnuEditDelete
                });

            this.mnuEditUndo.Text = "&Undo";
            this.mnuEditUndo.ShortcutKeys =
                System.Windows.Forms.Keys.Control |
                System.Windows.Forms.Keys.Z;

            this.mnuEditRedo.Text = "&Redo";
            this.mnuEditRedo.ShortcutKeys =
                System.Windows.Forms.Keys.Control |
                System.Windows.Forms.Keys.Y;

            this.mnuEditCut.Text = "Cut";
            this.mnuEditCopy.Text = "Copy";
            this.mnuEditPaste.Text = "Paste";
            this.mnuEditDelete.Text = "Delete Selected";

            //
            // mnuSelection
            //
            this.mnuSelection.Text = "&Selection";
            this.mnuSelection.DropDownItems.AddRange(
                new System.Windows.Forms.ToolStripItem[]
                {
                    this.mnuSelectionObject,
                    this.mnuSelectionVertex,
                    this.mnuSelectionEdge,
                    this.mnuSelectionFace,
                    this.mnuSelectionSeparator1,
                    this.mnuSelectionAll,
                    this.mnuSelectionNone,
                    this.mnuSelectionInvert,
                    this.mnuSelectionConnected,
                    this.mnuSelectionByMaterial
                });

            this.mnuSelectionObject.Text = "Object Selection";
            this.mnuSelectionVertex.Text = "Vertex Selection";
            this.mnuSelectionEdge.Text = "Edge Selection";
            this.mnuSelectionFace.Text = "Face Selection";
            this.mnuSelectionAll.Text = "Select All";
            this.mnuSelectionNone.Text = "Select None";
            this.mnuSelectionInvert.Text = "Invert Selection";
            this.mnuSelectionConnected.Text = "Select Connected";
            this.mnuSelectionByMaterial.Text = "Select by Surface Material";

            //
            // mnuGeometry
            //
            this.mnuGeometry.Text = "&Geometry";
            this.mnuGeometry.DropDownItems.AddRange(
                new System.Windows.Forms.ToolStripItem[]
                {
                    this.mnuGeometryAddVertex,
                    this.mnuGeometryCreateFace,
                    this.mnuGeometryDeleteSelected,
                    this.mnuGeometrySeparator1,
                    this.mnuGeometryWeldVertices,
                    this.mnuGeometrySplitEdge,
                    this.mnuGeometryFlipEdge,
                    this.mnuGeometryFlipFace,
                    this.mnuGeometrySeparator2,
                    this.mnuGeometryRecalculateNormals,
                    this.mnuGeometryRebuildAdjacency,
                    this.mnuGeometryRebuildAABB
                });

            this.mnuGeometryAddVertex.Text = "Add Vertex";
            this.mnuGeometryCreateFace.Text = "Create Face";
            this.mnuGeometryDeleteSelected.Text = "Delete Selected Geometry";
            this.mnuGeometryWeldVertices.Text = "Weld Vertices...";
            this.mnuGeometrySplitEdge.Text = "Split Edge";
            this.mnuGeometryFlipEdge.Text = "Flip Edge";
            this.mnuGeometryFlipFace.Text = "Reverse Face Winding";
            this.mnuGeometryRecalculateNormals.Text = "Recalculate Face Normals";
            this.mnuGeometryRebuildAdjacency.Text = "Rebuild Adjacency";
            this.mnuGeometryRebuildAABB.Text = "Rebuild AABB Tree";

            //
            // mnuSurface
            //
            this.mnuSurface.Text = "S&urface";
            this.mnuSurface.DropDownItems.AddRange(
                new System.Windows.Forms.ToolStripItem[]
                {
                    this.mnuSurfaceAssignMaterial,
                    this.mnuSurfaceSelectWalkable,
                    this.mnuSurfaceSelectNonWalkable,
                    this.mnuSurfaceMaterialReference
                });

            this.mnuSurfaceAssignMaterial.Text = "Assign Surface Material...";
            this.mnuSurfaceSelectWalkable.Text = "Select Walkable Faces";
            this.mnuSurfaceSelectNonWalkable.Text = "Select Non-Walkable Faces";
            this.mnuSurfaceMaterialReference.Text = "Surface Material Reference";

            //
            // mnuView
            //
            this.mnuView.Text = "&View";
            this.mnuView.DropDownItems.AddRange(
                new System.Windows.Forms.ToolStripItem[]
                {
                    this.mnuViewPerspective,
                    this.mnuViewTop,
                    this.mnuViewFront,
                    this.mnuViewSide,
                    this.mnuViewSeparator1,
                    this.mnuViewWireframe,
                    this.mnuViewSolid,
                    this.mnuViewSurfaceMaterials,
                    this.mnuViewSeparator2,
                    this.mnuViewFitAll,
                    this.mnuViewFitSelection,
                    this.mnuViewReset
                });

            this.mnuViewPerspective.Text = "Perspective";
            this.mnuViewTop.Text = "Top";
            this.mnuViewFront.Text = "Front";
            this.mnuViewSide.Text = "Side";
            this.mnuViewWireframe.Text = "Wireframe";
            this.mnuViewSolid.Text = "Solid";
            this.mnuViewSurfaceMaterials.Text = "Surface Materials";
            this.mnuViewFitAll.Text = "Fit All";
            this.mnuViewFitSelection.Text = "Fit Selection";
            this.mnuViewReset.Text = "Reset View";

            //
            // mnuTools
            //
            this.mnuTools.Text = "&Tools";
            this.mnuTools.DropDownItems.AddRange(
                new System.Windows.Forms.ToolStripItem[]
                {
                    this.mnuToolsValidate,
                    this.mnuToolsFindDegenerateFaces,
                    this.mnuToolsFindDuplicateVertices,
                    this.mnuToolsFindOpenEdges,
                    this.mnuToolsFindInvalidAdjacency,
                    this.mnuToolsSeparator1,
                    this.mnuToolsRebuildWalkmesh,
                    this.mnuToolsExportReport
                });

            this.mnuToolsValidate.Text = "Validate Walkmesh";
            this.mnuToolsFindDegenerateFaces.Text = "Find Degenerate Faces";
            this.mnuToolsFindDuplicateVertices.Text = "Find Duplicate Vertices";
            this.mnuToolsFindOpenEdges.Text = "Find Open Edges";
            this.mnuToolsFindInvalidAdjacency.Text = "Find Invalid Adjacency";
            this.mnuToolsRebuildWalkmesh.Text = "Rebuild Walkmesh";
            this.mnuToolsExportReport.Text = "Export Validation Report...";

            //
            // tlsMain
            //
            this.tlsMain.GripStyle =
                System.Windows.Forms.ToolStripGripStyle.Hidden;

            this.tlsMain.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[]
                {
                    this.tsbNew,
                    this.tsbOpen,
                    this.tsbSave,
                    this.tlsSeparator1,
                    this.tsbUndo,
                    this.tsbRedo,
                    this.tlsSeparator2,
                    this.tsbSelect,
                    this.tsbMove,
                    this.tsbRotate,
                    this.tsbScale,
                    this.tlsSeparator3,
                    this.tsbValidate,
                    this.tsbRebuild
                });

            this.tlsMain.Location = new System.Drawing.Point(0, 24);
            this.tlsMain.Name = "tlsMain";
            this.tlsMain.Size = new System.Drawing.Size(1280, 27);

            this.tsbNew.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbNew.Text = "New";

            this.tsbOpen.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbOpen.Text = "Open";

            this.tsbSave.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbSave.Text = "Save";

            this.tsbUndo.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbUndo.Text = "Undo";

            this.tsbRedo.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRedo.Text = "Redo";

            this.tsbSelect.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbSelect.Text = "Select";
            this.tsbSelect.Checked = true;

            this.tsbMove.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbMove.Text = "Move";

            this.tsbRotate.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRotate.Text = "Rotate";

            this.tsbScale.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbScale.Text = "Scale";

            this.tsbValidate.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbValidate.Text = "Validate";

            this.tsbRebuild.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRebuild.Text = "Rebuild";

            //
            // pnlResourceInformation
            //
            this.pnlResourceInformation.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;

            this.pnlResourceInformation.BackColor = System.Drawing.Color.White;
            this.pnlResourceInformation.BorderStyle =
                System.Windows.Forms.BorderStyle.FixedSingle;

            this.pnlResourceInformation.Controls.Add(this.lblResourceName);
            this.pnlResourceInformation.Controls.Add(this.lblResourceFormat);
            this.pnlResourceInformation.Controls.Add(this.lblGeometryInformation);

            this.pnlResourceInformation.Location = new System.Drawing.Point(8, 58);
            this.pnlResourceInformation.Name = "pnlResourceInformation";
            this.pnlResourceInformation.Size = new System.Drawing.Size(1264, 34);

            //
            // lblResourceName
            //
            this.lblResourceName.AutoEllipsis = true;
            this.lblResourceName.Location = new System.Drawing.Point(8, 8);
            this.lblResourceName.Name = "lblResourceName";
            this.lblResourceName.Size = new System.Drawing.Size(400, 18);
            this.lblResourceName.Text = "Resource: No walkmesh loaded";

            //
            // lblResourceFormat
            //
            this.lblResourceFormat.Location = new System.Drawing.Point(420, 8);
            this.lblResourceFormat.Name = "lblResourceFormat";
            this.lblResourceFormat.Size = new System.Drawing.Size(160, 18);
            this.lblResourceFormat.Text = "Format: Not loaded";

            //
            // lblGeometryInformation
            //
            this.lblGeometryInformation.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right;

            this.lblGeometryInformation.Location = new System.Drawing.Point(820, 8);
            this.lblGeometryInformation.Name = "lblGeometryInformation";
            this.lblGeometryInformation.Size = new System.Drawing.Size(432, 18);
            this.lblGeometryInformation.Text = "Vertices: 0 | Faces: 0 | Edges: 0";
            this.lblGeometryInformation.TextAlign =
                System.Drawing.ContentAlignment.MiddleRight;

            //
            // spcMain
            //
            this.spcMain.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;

            this.spcMain.Location = new System.Drawing.Point(8, 100);
            this.spcMain.Name = "spcMain";
            this.spcMain.Orientation =
                System.Windows.Forms.Orientation.Horizontal;

            this.spcMain.Panel1.Controls.Add(this.spcExplorer);
            this.spcMain.Panel2.Controls.Add(this.tabDiagnostics);

            this.spcMain.Size = new System.Drawing.Size(1264, 590);
            this.spcMain.SplitterDistance = 410;
            this.spcMain.SplitterWidth = 6;
            this.spcMain.Panel1MinSize = 180;
            this.spcMain.Panel2MinSize = 90;
            this.spcMain.IsSplitterFixed = false;

            //
            // spcExplorer
            //
            this.spcExplorer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spcExplorer.Name = "spcExplorer";

            this.spcExplorer.Panel1.Controls.Add(this.tvwWalkmesh);
            this.spcExplorer.Panel1.Controls.Add(this.grpSelectionMode);
            this.spcExplorer.Panel1.Controls.Add(this.lblExplorer);

            this.spcExplorer.Panel2.Controls.Add(this.spcViewport);

            this.spcExplorer.Size = new System.Drawing.Size(1264, 410);
            this.spcExplorer.SplitterDistance = 220;
            this.spcExplorer.SplitterWidth = 6;
            this.spcExplorer.Panel1MinSize = 140;
            this.spcExplorer.Panel2MinSize = 560;
            this.spcExplorer.IsSplitterFixed = false;

            //
            // lblExplorer
            //
            this.lblExplorer.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblExplorer.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblExplorer.Font = new System.Drawing.Font(
                "Microsoft Sans Serif", 8.25F,
                System.Drawing.FontStyle.Bold);

            this.lblExplorer.Name = "lblExplorer";
            this.lblExplorer.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.lblExplorer.Size = new System.Drawing.Size(220, 24);
            this.lblExplorer.Text = "Walkmesh Explorer";
            this.lblExplorer.TextAlign =
                System.Drawing.ContentAlignment.MiddleLeft;

            //
            // tvwWalkmesh
            //
            this.tvwWalkmesh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tvwWalkmesh.HideSelection = false;
            this.tvwWalkmesh.Name = "tvwWalkmesh";
            this.tvwWalkmesh.ShowNodeToolTips = true;

            //
            // grpSelectionMode
            //
            this.grpSelectionMode.Controls.Add(this.radObject);
            this.grpSelectionMode.Controls.Add(this.radVertex);
            this.grpSelectionMode.Controls.Add(this.radEdge);
            this.grpSelectionMode.Controls.Add(this.radFace);
            this.grpSelectionMode.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.grpSelectionMode.Name = "grpSelectionMode";
            this.grpSelectionMode.Size = new System.Drawing.Size(220, 112);
            this.grpSelectionMode.Text = "Selection Mode";

            this.radObject.AutoSize = true;
            this.radObject.Checked = true;
            this.radObject.Location = new System.Drawing.Point(12, 20);
            this.radObject.Name = "radObject";
            this.radObject.Text = "Object";

            this.radVertex.AutoSize = true;
            this.radVertex.Location = new System.Drawing.Point(12, 42);
            this.radVertex.Name = "radVertex";
            this.radVertex.Text = "Vertex";

            this.radEdge.AutoSize = true;
            this.radEdge.Location = new System.Drawing.Point(12, 64);
            this.radEdge.Name = "radEdge";
            this.radEdge.Text = "Edge";

            this.radFace.AutoSize = true;
            this.radFace.Location = new System.Drawing.Point(12, 86);
            this.radFace.Name = "radFace";
            this.radFace.Text = "Face";

            //
            // spcViewport
            //
            this.spcViewport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spcViewport.Name = "spcViewport";

            this.spcViewport.Panel1.Controls.Add(this.pnlViewport);
            this.spcViewport.Panel1.Controls.Add(this.tlsViewport);
            this.spcViewport.Panel2.Controls.Add(this.tabProperties);

            this.spcViewport.Size = new System.Drawing.Size(1038, 410);
            this.spcViewport.SplitterDistance = 738;
            this.spcViewport.SplitterWidth = 6;
            this.spcViewport.Panel1MinSize = 280;
            this.spcViewport.Panel2MinSize = 240;
            this.spcViewport.IsSplitterFixed = false;

            //
            // pnlViewport
            //
            this.pnlViewport.BackColor = System.Drawing.Color.FromArgb(30, 32, 35);
            this.pnlViewport.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlViewport.ContextMenuStrip = this.cmsGeometry;
            this.pnlViewport.Controls.Add(this.lblViewportPlaceholder);
            this.pnlViewport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlViewport.Name = "pnlViewport";
            this.pnlViewport.TabStop = true;

            //
            // lblViewportPlaceholder
            //
            this.lblViewportPlaceholder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblViewportPlaceholder.Font = new System.Drawing.Font(
                "Segoe UI", 12F, System.Drawing.FontStyle.Regular);

            this.lblViewportPlaceholder.ForeColor = System.Drawing.Color.Silver;
            this.lblViewportPlaceholder.Name = "lblViewportPlaceholder";
            this.lblViewportPlaceholder.Text =
                "Odyssey Walkmesh Viewport\r\n\r\nNo walkmesh loaded";

            this.lblViewportPlaceholder.TextAlign =
                System.Drawing.ContentAlignment.MiddleCenter;

            //
            // tlsViewport
            //
            this.tlsViewport.GripStyle =
                System.Windows.Forms.ToolStripGripStyle.Hidden;

            this.tlsViewport.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[]
                {
                    this.tscProjection,
                    this.tscRenderMode,
                    this.tsbFitAll,
                    this.tsbFitSelection,
                    this.tsbResetView,
                    this.tlsViewportSeparator1,
                    this.tsbShowGrid,
                    this.tsbShowVertices,
                    this.tsbShowNormals,
                    this.tsbShowBoundaries
                });

            this.tlsViewport.Name = "tlsViewport";
            this.tlsViewport.Size = new System.Drawing.Size(738, 27);

            //
            // tscProjection
            //
            this.tscProjection.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.tscProjection.Items.AddRange(
                new object[]
                {
                    "Perspective",
                    "Top",
                    "Bottom",
                    "Front",
                    "Back",
                    "Left",
                    "Right"
                });

            this.tscProjection.Name = "tscProjection";
            this.tscProjection.Size = new System.Drawing.Size(100, 25);

            //
            // tscRenderMode
            //
            this.tscRenderMode.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.tscRenderMode.Items.AddRange(
                new object[]
                {
                    "Wireframe",
                    "Solid",
                    "Solid and Wireframe",
                    "Surface Materials",
                    "Walkability",
                    "Face Normals",
                    "Adjacency"
                });

            this.tscRenderMode.Name = "tscRenderMode";
            this.tscRenderMode.Size = new System.Drawing.Size(130, 25);

            this.tsbFitAll.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbFitAll.Text = "Fit All";

            this.tsbFitSelection.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbFitSelection.Text = "Fit Selection";

            this.tsbResetView.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbResetView.Text = "Reset";

            this.tsbShowGrid.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbShowGrid.Text = "Grid";
            this.tsbShowGrid.CheckOnClick = true;
            this.tsbShowGrid.Checked = true;

            this.tsbShowVertices.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbShowVertices.Text = "Vertices";
            this.tsbShowVertices.CheckOnClick = true;

            this.tsbShowNormals.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbShowNormals.Text = "Normals";
            this.tsbShowNormals.CheckOnClick = true;

            this.tsbShowBoundaries.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbShowBoundaries.Text = "Boundaries";
            this.tsbShowBoundaries.CheckOnClick = true;

            //
            // tabProperties
            //
            this.tabProperties.Controls.Add(this.tpgProperties);
            this.tabProperties.Controls.Add(this.tpgSurface);
            this.tabProperties.Controls.Add(this.tpgTransform);
            this.tabProperties.Controls.Add(this.tpgDisplay);
            this.tabProperties.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabProperties.Multiline = true;
            this.tabProperties.Name = "tabProperties";
            this.tabProperties.SelectedIndex = 0;

            //
            // tpgProperties
            //
            this.tpgProperties.Controls.Add(this.prgProperties);
            this.tpgProperties.Name = "tpgProperties";
            this.tpgProperties.Padding = new System.Windows.Forms.Padding(3);
            this.tpgProperties.Text = "Properties";
            this.tpgProperties.UseVisualStyleBackColor = true;

            //
            // prgProperties
            //
            this.prgProperties.Dock = System.Windows.Forms.DockStyle.Fill;
            this.prgProperties.HelpVisible = true;
            this.prgProperties.Name = "prgProperties";
            this.prgProperties.PropertySort =
                System.Windows.Forms.PropertySort.Categorized;

            this.prgProperties.ToolbarVisible = true;

            //
            // tpgSurface
            //
            this.tpgSurface.AutoScroll = true;
            this.tpgSurface.Controls.Add(this.lblSurfaceMaterial);
            this.tpgSurface.Controls.Add(this.cboSurfaceMaterial);
            this.tpgSurface.Controls.Add(this.lblMaterialID);
            this.tpgSurface.Controls.Add(this.txtMaterialID);
            this.tpgSurface.Controls.Add(this.lblWalkability);
            this.tpgSurface.Controls.Add(this.txtWalkability);
            this.tpgSurface.Controls.Add(this.pnlSurfaceColour);
            this.tpgSurface.Controls.Add(this.btnAssignMaterial);
            this.tpgSurface.Controls.Add(this.btnSelectByMaterial);
            this.tpgSurface.Controls.Add(this.btnMaterialReference);
            this.tpgSurface.Controls.Add(this.lblSurfaceDescription);
            this.tpgSurface.Name = "tpgSurface";
            this.tpgSurface.Text = "Surface";
            this.tpgSurface.UseVisualStyleBackColor = true;

            //
            // lblSurfaceMaterial
            //
            this.lblSurfaceMaterial.AutoSize = true;
            this.lblSurfaceMaterial.Location = new System.Drawing.Point(12, 12);
            this.lblSurfaceMaterial.Name = "lblSurfaceMaterial";
            this.lblSurfaceMaterial.Text = "Surface Material:";

            //
            // cboSurfaceMaterial
            //
            this.cboSurfaceMaterial.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;

            this.cboSurfaceMaterial.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.cboSurfaceMaterial.Items.Add("No material loaded");
            this.cboSurfaceMaterial.Location = new System.Drawing.Point(12, 32);
            this.cboSurfaceMaterial.Name = "cboSurfaceMaterial";
            this.cboSurfaceMaterial.Size = new System.Drawing.Size(260, 21);

            //
            // lblMaterialID
            //
            this.lblMaterialID.AutoSize = true;
            this.lblMaterialID.Location = new System.Drawing.Point(12, 68);
            this.lblMaterialID.Name = "lblMaterialID";
            this.lblMaterialID.Text = "Material ID:";

            //
            // txtMaterialID
            //
            this.txtMaterialID.Location = new System.Drawing.Point(112, 65);
            this.txtMaterialID.Name = "txtMaterialID";
            this.txtMaterialID.ReadOnly = true;
            this.txtMaterialID.Size = new System.Drawing.Size(90, 20);

            //
            // lblWalkability
            //
            this.lblWalkability.AutoSize = true;
            this.lblWalkability.Location = new System.Drawing.Point(12, 96);
            this.lblWalkability.Name = "lblWalkability";
            this.lblWalkability.Text = "Walkability:";

            //
            // txtWalkability
            //
            this.txtWalkability.Location = new System.Drawing.Point(112, 93);
            this.txtWalkability.Name = "txtWalkability";
            this.txtWalkability.ReadOnly = true;
            this.txtWalkability.Size = new System.Drawing.Size(90, 20);

            //
            // pnlSurfaceColour
            //
            this.pnlSurfaceColour.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;

            this.pnlSurfaceColour.BackColor = System.Drawing.Color.Gray;
            this.pnlSurfaceColour.BorderStyle =
                System.Windows.Forms.BorderStyle.FixedSingle;

            this.pnlSurfaceColour.Location = new System.Drawing.Point(12, 126);
            this.pnlSurfaceColour.Name = "pnlSurfaceColour";
            this.pnlSurfaceColour.Size = new System.Drawing.Size(260, 34);

            //
            // btnAssignMaterial
            //
            this.btnAssignMaterial.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;

            this.btnAssignMaterial.Location = new System.Drawing.Point(12, 174);
            this.btnAssignMaterial.Name = "btnAssignMaterial";
            this.btnAssignMaterial.Size = new System.Drawing.Size(260, 28);
            this.btnAssignMaterial.Text = "Assign to Selected Faces";
            this.btnAssignMaterial.UseVisualStyleBackColor = true;

            //
            // btnSelectByMaterial
            //
            this.btnSelectByMaterial.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;

            this.btnSelectByMaterial.Location = new System.Drawing.Point(12, 208);
            this.btnSelectByMaterial.Name = "btnSelectByMaterial";
            this.btnSelectByMaterial.Size = new System.Drawing.Size(260, 28);
            this.btnSelectByMaterial.Text = "Select Faces Using Material";
            this.btnSelectByMaterial.UseVisualStyleBackColor = true;

            //
            // btnMaterialReference
            //
            this.btnMaterialReference.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;

            this.btnMaterialReference.Location = new System.Drawing.Point(12, 242);
            this.btnMaterialReference.Name = "btnMaterialReference";
            this.btnMaterialReference.Size = new System.Drawing.Size(260, 28);
            this.btnMaterialReference.Text = "Surface Material Reference";
            this.btnMaterialReference.UseVisualStyleBackColor = true;

            //
            // lblSurfaceDescription
            //
            this.lblSurfaceDescription.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;

            this.lblSurfaceDescription.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblSurfaceDescription.Location = new System.Drawing.Point(12, 284);
            this.lblSurfaceDescription.Name = "lblSurfaceDescription";
            this.lblSurfaceDescription.Size = new System.Drawing.Size(260, 60);
            this.lblSurfaceDescription.Text =
                "Surface properties will be resolved from the active game installation.";

            //
            // tpgTransform
            //
            this.tpgTransform.AutoScroll = true;
            this.tpgTransform.AutoScrollMinSize = new System.Drawing.Size(220, 476);
            this.tpgTransform.Controls.Add(this.grpPosition);
            this.tpgTransform.Controls.Add(this.grpRotation);
            this.tpgTransform.Controls.Add(this.grpScale);
            this.tpgTransform.Controls.Add(this.lblTransformSpace);
            this.tpgTransform.Controls.Add(this.cboTransformSpace);
            this.tpgTransform.Controls.Add(this.btnApplyTransform);
            this.tpgTransform.Controls.Add(this.btnResetTransform);
            this.tpgTransform.Name = "tpgTransform";
            this.tpgTransform.Text = "Transform";
            this.tpgTransform.UseVisualStyleBackColor = true;

            //
            // grpPosition
            //
            this.grpPosition.Controls.Add(this.lblPositionX);
            this.grpPosition.Controls.Add(this.lblPositionY);
            this.grpPosition.Controls.Add(this.lblPositionZ);
            this.grpPosition.Controls.Add(this.nudPositionX);
            this.grpPosition.Controls.Add(this.nudPositionY);
            this.grpPosition.Controls.Add(this.nudPositionZ);
            this.grpPosition.Location = new System.Drawing.Point(10, 10);
            this.grpPosition.Name = "grpPosition";
            this.grpPosition.Size = new System.Drawing.Size(208, 100);
            this.grpPosition.Text = "Translation";

            this.lblPositionX.AutoSize = true;
            this.lblPositionX.Location = new System.Drawing.Point(12, 23);
            this.lblPositionX.Text = "X:";

            this.lblPositionY.AutoSize = true;
            this.lblPositionY.Location = new System.Drawing.Point(12, 47);
            this.lblPositionY.Text = "Y:";

            this.lblPositionZ.AutoSize = true;
            this.lblPositionZ.Location = new System.Drawing.Point(12, 71);
            this.lblPositionZ.Text = "Z:";

            this.nudPositionX.DecimalPlaces = 4;
            this.nudPositionX.Increment = 0.01M;
            this.nudPositionX.Minimum = -1000000M;
            this.nudPositionX.Maximum = 1000000M;
            this.nudPositionX.Location = new System.Drawing.Point(36, 20);
            this.nudPositionX.Name = "nudPositionX";
            this.nudPositionX.Size = new System.Drawing.Size(156, 20);

            this.nudPositionY.DecimalPlaces = 4;
            this.nudPositionY.Increment = 0.01M;
            this.nudPositionY.Minimum = -1000000M;
            this.nudPositionY.Maximum = 1000000M;
            this.nudPositionY.Location = new System.Drawing.Point(36, 44);
            this.nudPositionY.Name = "nudPositionY";
            this.nudPositionY.Size = new System.Drawing.Size(156, 20);

            this.nudPositionZ.DecimalPlaces = 4;
            this.nudPositionZ.Increment = 0.01M;
            this.nudPositionZ.Minimum = -1000000M;
            this.nudPositionZ.Maximum = 1000000M;
            this.nudPositionZ.Location = new System.Drawing.Point(36, 68);
            this.nudPositionZ.Name = "nudPositionZ";
            this.nudPositionZ.Size = new System.Drawing.Size(156, 20);

            //
            // grpRotation
            //
            this.grpRotation.Controls.Add(this.lblRotationX);
            this.grpRotation.Controls.Add(this.lblRotationY);
            this.grpRotation.Controls.Add(this.lblRotationZ);
            this.grpRotation.Controls.Add(this.nudRotationX);
            this.grpRotation.Controls.Add(this.nudRotationY);
            this.grpRotation.Controls.Add(this.nudRotationZ);
            this.grpRotation.Location = new System.Drawing.Point(10, 118);
            this.grpRotation.Name = "grpRotation";
            this.grpRotation.Size = new System.Drawing.Size(208, 100);
            this.grpRotation.Text = "Rotation (Degrees)";

            this.lblRotationX.AutoSize = true;
            this.lblRotationX.Location = new System.Drawing.Point(12, 23);
            this.lblRotationX.Text = "X:";

            this.lblRotationY.AutoSize = true;
            this.lblRotationY.Location = new System.Drawing.Point(12, 47);
            this.lblRotationY.Text = "Y:";

            this.lblRotationZ.AutoSize = true;
            this.lblRotationZ.Location = new System.Drawing.Point(12, 71);
            this.lblRotationZ.Text = "Z:";

            this.nudRotationX.DecimalPlaces = 3;
            this.nudRotationX.Minimum = -360M;
            this.nudRotationX.Maximum = 360M;
            this.nudRotationX.Location = new System.Drawing.Point(36, 20);
            this.nudRotationX.Name = "nudRotationX";
            this.nudRotationX.Size = new System.Drawing.Size(156, 20);

            this.nudRotationY.DecimalPlaces = 3;
            this.nudRotationY.Minimum = -360M;
            this.nudRotationY.Maximum = 360M;
            this.nudRotationY.Location = new System.Drawing.Point(36, 44);
            this.nudRotationY.Name = "nudRotationY";
            this.nudRotationY.Size = new System.Drawing.Size(156, 20);

            this.nudRotationZ.DecimalPlaces = 3;
            this.nudRotationZ.Minimum = -360M;
            this.nudRotationZ.Maximum = 360M;
            this.nudRotationZ.Location = new System.Drawing.Point(36, 68);
            this.nudRotationZ.Name = "nudRotationZ";
            this.nudRotationZ.Size = new System.Drawing.Size(156, 20);

            //
            // grpScale
            //
            this.grpScale.Controls.Add(this.lblScaleX);
            this.grpScale.Controls.Add(this.lblScaleY);
            this.grpScale.Controls.Add(this.lblScaleZ);
            this.grpScale.Controls.Add(this.nudScaleX);
            this.grpScale.Controls.Add(this.nudScaleY);
            this.grpScale.Controls.Add(this.nudScaleZ);
            this.grpScale.Controls.Add(this.chkUniformScale);
            this.grpScale.Location = new System.Drawing.Point(10, 226);
            this.grpScale.Name = "grpScale";
            this.grpScale.Size = new System.Drawing.Size(208, 126);
            this.grpScale.Text = "Scale";

            this.lblScaleX.AutoSize = true;
            this.lblScaleX.Location = new System.Drawing.Point(12, 23);
            this.lblScaleX.Text = "X:";

            this.lblScaleY.AutoSize = true;
            this.lblScaleY.Location = new System.Drawing.Point(12, 47);
            this.lblScaleY.Text = "Y:";

            this.lblScaleZ.AutoSize = true;
            this.lblScaleZ.Location = new System.Drawing.Point(12, 71);
            this.lblScaleZ.Text = "Z:";

            this.nudScaleX.DecimalPlaces = 4;
            this.nudScaleX.Increment = 0.01M;
            this.nudScaleX.Minimum = 0.0001M;
            this.nudScaleX.Maximum = 10000M;
            this.nudScaleX.Value = 1M;
            this.nudScaleX.Location = new System.Drawing.Point(36, 20);
            this.nudScaleX.Name = "nudScaleX";
            this.nudScaleX.Size = new System.Drawing.Size(156, 20);

            this.nudScaleY.DecimalPlaces = 4;
            this.nudScaleY.Increment = 0.01M;
            this.nudScaleY.Minimum = 0.0001M;
            this.nudScaleY.Maximum = 10000M;
            this.nudScaleY.Value = 1M;
            this.nudScaleY.Location = new System.Drawing.Point(36, 44);
            this.nudScaleY.Name = "nudScaleY";
            this.nudScaleY.Size = new System.Drawing.Size(156, 20);

            this.nudScaleZ.DecimalPlaces = 4;
            this.nudScaleZ.Increment = 0.01M;
            this.nudScaleZ.Minimum = 0.0001M;
            this.nudScaleZ.Maximum = 10000M;
            this.nudScaleZ.Value = 1M;
            this.nudScaleZ.Location = new System.Drawing.Point(36, 68);
            this.nudScaleZ.Name = "nudScaleZ";
            this.nudScaleZ.Size = new System.Drawing.Size(156, 20);

            this.chkUniformScale.AutoSize = true;
            this.chkUniformScale.Checked = true;
            this.chkUniformScale.Location = new System.Drawing.Point(12, 100);
            this.chkUniformScale.Name = "chkUniformScale";
            this.chkUniformScale.Text = "Uniform Scale";

            //
            // Transform Space
            //
            this.lblTransformSpace.AutoSize = true;
            this.lblTransformSpace.Location = new System.Drawing.Point(12, 364);
            this.lblTransformSpace.Name = "lblTransformSpace";
            this.lblTransformSpace.Text = "Transform Space:";

            this.cboTransformSpace.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.cboTransformSpace.Items.AddRange(
                new object[]
                {
                    "World",
                    "Local",
                    "Selection Centre"
                });

            this.cboTransformSpace.Location = new System.Drawing.Point(12, 384);
            this.cboTransformSpace.Name = "cboTransformSpace";
            this.cboTransformSpace.Size = new System.Drawing.Size(204, 21);

            this.btnApplyTransform.Location = new System.Drawing.Point(12, 416);
            this.btnApplyTransform.Name = "btnApplyTransform";
            this.btnApplyTransform.Size = new System.Drawing.Size(100, 28);
            this.btnApplyTransform.Text = "Apply";
            this.btnApplyTransform.UseVisualStyleBackColor = true;

            this.btnResetTransform.Location = new System.Drawing.Point(116, 416);
            this.btnResetTransform.Name = "btnResetTransform";
            this.btnResetTransform.Size = new System.Drawing.Size(100, 28);
            this.btnResetTransform.Text = "Reset";
            this.btnResetTransform.UseVisualStyleBackColor = true;

            //
            // tpgDisplay
            //
            this.tpgDisplay.AutoScroll = true;
            this.tpgDisplay.Controls.Add(this.chkDisplayGrid);
            this.tpgDisplay.Controls.Add(this.chkDisplayAxes);
            this.tpgDisplay.Controls.Add(this.chkDisplayVertices);
            this.tpgDisplay.Controls.Add(this.chkDisplayEdges);
            this.tpgDisplay.Controls.Add(this.chkDisplayFaces);
            this.tpgDisplay.Controls.Add(this.chkDisplayNormals);
            this.tpgDisplay.Controls.Add(this.chkDisplayFaceIndices);
            this.tpgDisplay.Controls.Add(this.chkDisplayVertexIndices);
            this.tpgDisplay.Controls.Add(this.chkDisplaySurfaceColours);
            this.tpgDisplay.Controls.Add(this.chkDisplayBoundaries);
            this.tpgDisplay.Controls.Add(this.chkDisplayTransitions);
            this.tpgDisplay.Controls.Add(this.chkDisplayAABB);
            this.tpgDisplay.Controls.Add(this.chkBackfaceCulling);
            this.tpgDisplay.Controls.Add(this.chkSnapToGrid);
            this.tpgDisplay.Controls.Add(this.lblGridSpacing);
            this.tpgDisplay.Controls.Add(this.nudGridSpacing);
            this.tpgDisplay.Name = "tpgDisplay";
            this.tpgDisplay.Text = "Display";
            this.tpgDisplay.UseVisualStyleBackColor = true;

            this.chkDisplayGrid.AutoSize = true;
            this.chkDisplayGrid.Checked = true;
            this.chkDisplayGrid.Location = new System.Drawing.Point(12, 12);
            this.chkDisplayGrid.Name = "chkDisplayGrid";
            this.chkDisplayGrid.Text = "Show Grid";

            this.chkDisplayAxes.AutoSize = true;
            this.chkDisplayAxes.Checked = true;
            this.chkDisplayAxes.Location = new System.Drawing.Point(12, 36);
            this.chkDisplayAxes.Name = "chkDisplayAxes";
            this.chkDisplayAxes.Text = "Show Coordinate Axes";

            this.chkDisplayVertices.AutoSize = true;
            this.chkDisplayVertices.Location = new System.Drawing.Point(12, 60);
            this.chkDisplayVertices.Name = "chkDisplayVertices";
            this.chkDisplayVertices.Text = "Show Vertices";

            this.chkDisplayEdges.AutoSize = true;
            this.chkDisplayEdges.Checked = true;
            this.chkDisplayEdges.Location = new System.Drawing.Point(12, 84);
            this.chkDisplayEdges.Name = "chkDisplayEdges";
            this.chkDisplayEdges.Text = "Show Edges";

            this.chkDisplayFaces.AutoSize = true;
            this.chkDisplayFaces.Checked = true;
            this.chkDisplayFaces.Location = new System.Drawing.Point(12, 108);
            this.chkDisplayFaces.Name = "chkDisplayFaces";
            this.chkDisplayFaces.Text = "Show Faces";

            this.chkDisplayNormals.AutoSize = true;
            this.chkDisplayNormals.Location = new System.Drawing.Point(12, 132);
            this.chkDisplayNormals.Name = "chkDisplayNormals";
            this.chkDisplayNormals.Text = "Show Face Normals";

            this.chkDisplayFaceIndices.AutoSize = true;
            this.chkDisplayFaceIndices.Location = new System.Drawing.Point(12, 156);
            this.chkDisplayFaceIndices.Name = "chkDisplayFaceIndices";
            this.chkDisplayFaceIndices.Text = "Show Face Indices";

            this.chkDisplayVertexIndices.AutoSize = true;
            this.chkDisplayVertexIndices.Location = new System.Drawing.Point(12, 180);
            this.chkDisplayVertexIndices.Name = "chkDisplayVertexIndices";
            this.chkDisplayVertexIndices.Text = "Show Vertex Indices";

            this.chkDisplaySurfaceColours.AutoSize = true;
            this.chkDisplaySurfaceColours.Checked = true;
            this.chkDisplaySurfaceColours.Location = new System.Drawing.Point(12, 204);
            this.chkDisplaySurfaceColours.Name = "chkDisplaySurfaceColours";
            this.chkDisplaySurfaceColours.Text = "Show Surface Colours";

            this.chkDisplayBoundaries.AutoSize = true;
            this.chkDisplayBoundaries.Location = new System.Drawing.Point(12, 228);
            this.chkDisplayBoundaries.Name = "chkDisplayBoundaries";
            this.chkDisplayBoundaries.Text = "Show Boundary Edges";

            this.chkDisplayTransitions.AutoSize = true;
            this.chkDisplayTransitions.Location = new System.Drawing.Point(12, 252);
            this.chkDisplayTransitions.Name = "chkDisplayTransitions";
            this.chkDisplayTransitions.Text = "Show Room Transitions";

            this.chkDisplayAABB.AutoSize = true;
            this.chkDisplayAABB.Location = new System.Drawing.Point(12, 276);
            this.chkDisplayAABB.Name = "chkDisplayAABB";
            this.chkDisplayAABB.Text = "Show AABB Tree";

            this.chkBackfaceCulling.AutoSize = true;
            this.chkBackfaceCulling.Location = new System.Drawing.Point(12, 300);
            this.chkBackfaceCulling.Name = "chkBackfaceCulling";
            this.chkBackfaceCulling.Text = "Backface Culling";

            this.chkSnapToGrid.AutoSize = true;
            this.chkSnapToGrid.Location = new System.Drawing.Point(12, 324);
            this.chkSnapToGrid.Name = "chkSnapToGrid";
            this.chkSnapToGrid.Text = "Snap to Grid";

            this.lblGridSpacing.AutoSize = true;
            this.lblGridSpacing.Location = new System.Drawing.Point(12, 352);
            this.lblGridSpacing.Name = "lblGridSpacing";
            this.lblGridSpacing.Text = "Grid Spacing:";

            this.nudGridSpacing.DecimalPlaces = 3;
            this.nudGridSpacing.Increment = 0.1M;
            this.nudGridSpacing.Minimum = 0.001M;
            this.nudGridSpacing.Maximum = 10000M;
            this.nudGridSpacing.Value = 1M;
            this.nudGridSpacing.Location = new System.Drawing.Point(112, 349);
            this.nudGridSpacing.Name = "nudGridSpacing";
            this.nudGridSpacing.Size = new System.Drawing.Size(90, 20);

            //
            // tabDiagnostics
            //
            this.tabDiagnostics.Controls.Add(this.tpgVertices);
            this.tabDiagnostics.Controls.Add(this.tpgFaces);
            this.tabDiagnostics.Controls.Add(this.tpgEdges);
            this.tabDiagnostics.Controls.Add(this.tpgAdjacency);
            this.tabDiagnostics.Controls.Add(this.tpgValidation);
            this.tabDiagnostics.Controls.Add(this.tpgOutput);
            this.tabDiagnostics.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabDiagnostics.Name = "tabDiagnostics";
            this.tabDiagnostics.SelectedIndex = 0;

            //
            // tpgVertices
            //
            this.tpgVertices.Controls.Add(this.lvwVertices);
            this.tpgVertices.Name = "tpgVertices";
            this.tpgVertices.Padding = new System.Windows.Forms.Padding(3);
            this.tpgVertices.Text = "Vertices";
            this.tpgVertices.UseVisualStyleBackColor = true;

            //
            // lvwVertices
            //
            this.lvwVertices.Columns.AddRange(
                new System.Windows.Forms.ColumnHeader[]
                {
                    this.colVertexIndex,
                    this.colVertexX,
                    this.colVertexY,
                    this.colVertexZ,
                    this.colVertexConnectedFaces,
                    this.colVertexStatus
                });

            this.lvwVertices.ContextMenuStrip = this.cmsGeometry;
            this.lvwVertices.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwVertices.FullRowSelect = true;
            this.lvwVertices.GridLines = true;
            this.lvwVertices.HideSelection = false;
            this.lvwVertices.Name = "lvwVertices";
            this.lvwVertices.View = System.Windows.Forms.View.Details;

            this.colVertexIndex.Text = "Index";
            this.colVertexIndex.Width = 80;

            this.colVertexX.Text = "Position X";
            this.colVertexX.Width = 150;

            this.colVertexY.Text = "Position Y";
            this.colVertexY.Width = 150;

            this.colVertexZ.Text = "Position Z";
            this.colVertexZ.Width = 150;

            this.colVertexConnectedFaces.Text = "Connected Faces";
            this.colVertexConnectedFaces.Width = 200;

            this.colVertexStatus.Text = "Status";
            this.colVertexStatus.Width = 200;

            //
            // tpgFaces
            //
            this.tpgFaces.Controls.Add(this.lvwFaces);
            this.tpgFaces.Name = "tpgFaces";
            this.tpgFaces.Padding = new System.Windows.Forms.Padding(3);
            this.tpgFaces.Text = "Faces";
            this.tpgFaces.UseVisualStyleBackColor = true;

            //
            // lvwFaces
            //
            this.lvwFaces.Columns.AddRange(
                new System.Windows.Forms.ColumnHeader[]
                {
                    this.colFaceIndex,
                    this.colFaceVertexA,
                    this.colFaceVertexB,
                    this.colFaceVertexC,
                    this.colFaceMaterial,
                    this.colFaceWalkable,
                    this.colFaceNormal,
                    this.colFaceArea
                });

            this.lvwFaces.ContextMenuStrip = this.cmsGeometry;
            this.lvwFaces.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwFaces.FullRowSelect = true;
            this.lvwFaces.GridLines = true;
            this.lvwFaces.HideSelection = false;
            this.lvwFaces.Name = "lvwFaces";
            this.lvwFaces.View = System.Windows.Forms.View.Details;

            this.colFaceIndex.Text = "Index";
            this.colFaceIndex.Width = 70;

            this.colFaceVertexA.Text = "Vertex A";
            this.colFaceVertexA.Width = 90;

            this.colFaceVertexB.Text = "Vertex B";
            this.colFaceVertexB.Width = 90;

            this.colFaceVertexC.Text = "Vertex C";
            this.colFaceVertexC.Width = 90;

            this.colFaceMaterial.Text = "Surface Material";
            this.colFaceMaterial.Width = 180;

            this.colFaceWalkable.Text = "Walkable";
            this.colFaceWalkable.Width = 90;

            this.colFaceNormal.Text = "Normal";
            this.colFaceNormal.Width = 240;

            this.colFaceArea.Text = "Area";
            this.colFaceArea.Width = 100;

            //
            // tpgEdges
            //
            this.tpgEdges.Controls.Add(this.lvwEdges);
            this.tpgEdges.Name = "tpgEdges";
            this.tpgEdges.Padding = new System.Windows.Forms.Padding(3);
            this.tpgEdges.Text = "Edges";
            this.tpgEdges.UseVisualStyleBackColor = true;

            //
            // lvwEdges
            //
            this.lvwEdges.Columns.AddRange(
                new System.Windows.Forms.ColumnHeader[]
                {
                    this.colEdgeIndex,
                    this.colEdgeVertexA,
                    this.colEdgeVertexB,
                    this.colEdgeFaceA,
                    this.colEdgeFaceB,
                    this.colEdgeLength,
                    this.colEdgeBoundary,
                    this.colEdgeTransition
                });

            this.lvwEdges.ContextMenuStrip = this.cmsGeometry;
            this.lvwEdges.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwEdges.FullRowSelect = true;
            this.lvwEdges.GridLines = true;
            this.lvwEdges.HideSelection = false;
            this.lvwEdges.Name = "lvwEdges";
            this.lvwEdges.View = System.Windows.Forms.View.Details;

            this.colEdgeIndex.Text = "Index";
            this.colEdgeIndex.Width = 70;

            this.colEdgeVertexA.Text = "Vertex A";
            this.colEdgeVertexA.Width = 100;

            this.colEdgeVertexB.Text = "Vertex B";
            this.colEdgeVertexB.Width = 100;

            this.colEdgeFaceA.Text = "Face A";
            this.colEdgeFaceA.Width = 100;

            this.colEdgeFaceB.Text = "Face B";
            this.colEdgeFaceB.Width = 100;

            this.colEdgeLength.Text = "Length";
            this.colEdgeLength.Width = 110;

            this.colEdgeBoundary.Text = "Boundary";
            this.colEdgeBoundary.Width = 100;

            this.colEdgeTransition.Text = "Transition";
            this.colEdgeTransition.Width = 180;

            //
            // tpgAdjacency
            //
            this.tpgAdjacency.Controls.Add(this.lvwAdjacency);
            this.tpgAdjacency.Name = "tpgAdjacency";
            this.tpgAdjacency.Padding = new System.Windows.Forms.Padding(3);
            this.tpgAdjacency.Text = "Adjacency";
            this.tpgAdjacency.UseVisualStyleBackColor = true;

            //
            // lvwAdjacency
            //
            this.lvwAdjacency.Columns.AddRange(
                new System.Windows.Forms.ColumnHeader[]
                {
                    this.colAdjacencyFace,
                    this.colAdjacencyEdgeA,
                    this.colAdjacencyEdgeB,
                    this.colAdjacencyEdgeC,
                    this.colAdjacencyStatus
                });

            this.lvwAdjacency.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwAdjacency.FullRowSelect = true;
            this.lvwAdjacency.GridLines = true;
            this.lvwAdjacency.HideSelection = false;
            this.lvwAdjacency.Name = "lvwAdjacency";
            this.lvwAdjacency.View = System.Windows.Forms.View.Details;

            this.colAdjacencyFace.Text = "Face Index";
            this.colAdjacencyFace.Width = 120;

            this.colAdjacencyEdgeA.Text = "Edge A Neighbour";
            this.colAdjacencyEdgeA.Width = 180;

            this.colAdjacencyEdgeB.Text = "Edge B Neighbour";
            this.colAdjacencyEdgeB.Width = 180;

            this.colAdjacencyEdgeC.Text = "Edge C Neighbour";
            this.colAdjacencyEdgeC.Width = 180;

            this.colAdjacencyStatus.Text = "Status";
            this.colAdjacencyStatus.Width = 240;

            //
            // tpgValidation
            //
            this.tpgValidation.Controls.Add(this.lvwValidation);
            this.tpgValidation.Controls.Add(this.tlsValidation);
            this.tpgValidation.Name = "tpgValidation";
            this.tpgValidation.Text = "Validation";
            this.tpgValidation.UseVisualStyleBackColor = true;

            //
            // tlsValidation
            //
            this.tlsValidation.GripStyle =
                System.Windows.Forms.ToolStripGripStyle.Hidden;

            this.tlsValidation.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[]
                {
                    this.tsbRunValidation,
                    this.tsbClearValidation,
                    this.tsbExportValidation
                });

            this.tlsValidation.Name = "tlsValidation";

            this.tsbRunValidation.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;

            this.tsbRunValidation.Text = "Run Validation";

            this.tsbClearValidation.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;

            this.tsbClearValidation.Text = "Clear";

            this.tsbExportValidation.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;

            this.tsbExportValidation.Text = "Export Report";

            //
            // lvwValidation
            //
            this.lvwValidation.Columns.AddRange(
                new System.Windows.Forms.ColumnHeader[]
                {
                    this.colValidationSeverity,
                    this.colValidationCode,
                    this.colValidationElement,
                    this.colValidationIndex,
                    this.colValidationDescription
                });

            this.lvwValidation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwValidation.FullRowSelect = true;
            this.lvwValidation.GridLines = true;
            this.lvwValidation.HideSelection = false;
            this.lvwValidation.Name = "lvwValidation";
            this.lvwValidation.View = System.Windows.Forms.View.Details;

            this.colValidationSeverity.Text = "Severity";
            this.colValidationSeverity.Width = 90;

            this.colValidationCode.Text = "Code";
            this.colValidationCode.Width = 110;

            this.colValidationElement.Text = "Element";
            this.colValidationElement.Width = 110;

            this.colValidationIndex.Text = "Index";
            this.colValidationIndex.Width = 80;

            this.colValidationDescription.Text = "Description";
            this.colValidationDescription.Width = 800;

            //
            // tpgOutput
            //
            this.tpgOutput.Controls.Add(this.rtbOutput);
            this.tpgOutput.Controls.Add(this.tlsOutput);
            this.tpgOutput.Name = "tpgOutput";
            this.tpgOutput.Text = "Output";
            this.tpgOutput.UseVisualStyleBackColor = true;

            //
            // tlsOutput
            //
            this.tlsOutput.GripStyle =
                System.Windows.Forms.ToolStripGripStyle.Hidden;

            this.tlsOutput.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[]
                {
                    this.tsbClearOutput,
                    this.tsbSaveOutput
                });

            this.tlsOutput.Name = "tlsOutput";

            this.tsbClearOutput.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;

            this.tsbClearOutput.Text = "Clear Output";

            this.tsbSaveOutput.DisplayStyle =
                System.Windows.Forms.ToolStripItemDisplayStyle.Text;

            this.tsbSaveOutput.Text = "Save Output";

            //
            // rtbOutput
            //
            this.rtbOutput.BackColor = System.Drawing.Color.White;
            this.rtbOutput.DetectUrls = false;
            this.rtbOutput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbOutput.Font = new System.Drawing.Font("Consolas", 9F);
            this.rtbOutput.Name = "rtbOutput";
            this.rtbOutput.ReadOnly = true;
            this.rtbOutput.ScrollBars =
                System.Windows.Forms.RichTextBoxScrollBars.Both;

            this.rtbOutput.WordWrap = false;
            this.rtbOutput.Text = "Odyssey Walkmesh Editor - Ready.";

            //
            // cmsGeometry
            //
            this.cmsGeometry.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[]
                {
                    this.mnuContextSelect,
                    this.mnuContextFocus,
                    this.mnuContextSeparator1,
                    this.mnuContextCopy,
                    this.mnuContextDelete,
                    this.mnuContextSeparator2,
                    this.mnuContextProperties
                });

            this.cmsGeometry.Name = "cmsGeometry";

            this.mnuContextSelect.Text = "Select Element";
            this.mnuContextFocus.Text = "Focus in Viewport";
            this.mnuContextCopy.Text = "Copy Element Data";
            this.mnuContextDelete.Text = "Delete Element";
            this.mnuContextProperties.Text = "Properties";

            //
            // stsMain
            //
            this.stsMain.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[]
                {
                    this.stlStatus,
                    this.stlSelectionCount,
                    this.stlVertexCount,
                    this.stlFaceCount,
                    this.stlEdgeCount,
                    this.stlErrorCount,
                    this.stpProgress
                });

            this.stsMain.Location = new System.Drawing.Point(0, 698);
            this.stsMain.Name = "stsMain";
            this.stsMain.Size = new System.Drawing.Size(1280, 22);

            this.stlStatus.Name = "stlStatus";
            this.stlStatus.Spring = true;
            this.stlStatus.Text = "Ready";
            this.stlStatus.TextAlign =
                System.Drawing.ContentAlignment.MiddleLeft;

            this.stlSelectionCount.Name = "stlSelectionCount";
            this.stlSelectionCount.Text = "Selected: 0";

            this.stlVertexCount.Name = "stlVertexCount";
            this.stlVertexCount.Text = "Vertices: 0";

            this.stlFaceCount.Name = "stlFaceCount";
            this.stlFaceCount.Text = "Faces: 0";

            this.stlEdgeCount.Name = "stlEdgeCount";
            this.stlEdgeCount.Text = "Edges: 0";

            this.stlErrorCount.Name = "stlErrorCount";
            this.stlErrorCount.Text = "Errors: 0";

            this.stpProgress.Name = "stpProgress";
            this.stpProgress.Size = new System.Drawing.Size(140, 16);

            //
            // ofdWalkmesh
            //
            this.ofdWalkmesh.Filter =
                "Odyssey Walkmeshes (*.wok;*.pwk;*.dwk)|*.wok;*.pwk;*.dwk|" +
                "Area Walkmeshes (*.wok)|*.wok|" +
                "Placeable Walkmeshes (*.pwk)|*.pwk|" +
                "Door Walkmeshes (*.dwk)|*.dwk|" +
                "All Files (*.*)|*.*";

            this.ofdWalkmesh.CheckFileExists = true;
            this.ofdWalkmesh.CheckPathExists = true;
            this.ofdWalkmesh.RestoreDirectory = true;
            this.ofdWalkmesh.Title = "Open Odyssey Walkmesh";

            //
            // sfdWalkmesh
            //
            this.sfdWalkmesh.Filter =
                "Area Walkmesh (*.wok)|*.wok|" +
                "Placeable Walkmesh (*.pwk)|*.pwk|" +
                "Door Walkmesh (*.dwk)|*.dwk";

            this.sfdWalkmesh.AddExtension = true;
            this.sfdWalkmesh.DefaultExt = "wok";
            this.sfdWalkmesh.OverwritePrompt = true;
            this.sfdWalkmesh.RestoreDirectory = true;
            this.sfdWalkmesh.Title = "Save Odyssey Walkmesh";

            //
            // ofdImportGeometry
            //
            this.ofdImportGeometry.Filter =
                "Wavefront Geometry (*.obj)|*.obj|" +
                "All Files (*.*)|*.*";

            this.ofdImportGeometry.CheckFileExists = true;
            this.ofdImportGeometry.RestoreDirectory = true;
            this.ofdImportGeometry.Title = "Import Walkmesh Geometry";

            //
            // sfdExportGeometry
            //
            this.sfdExportGeometry.Filter =
                "Wavefront Geometry (*.obj)|*.obj";

            this.sfdExportGeometry.AddExtension = true;
            this.sfdExportGeometry.DefaultExt = "obj";
            this.sfdExportGeometry.OverwritePrompt = true;
            this.sfdExportGeometry.RestoreDirectory = true;
            this.sfdExportGeometry.Title = "Export Walkmesh Geometry";

            //
            // sfdValidationReport
            //
            this.sfdValidationReport.Filter =
                "Text Report (*.txt)|*.txt|" +
                "CSV Report (*.csv)|*.csv|" +
                "XML Report (*.xml)|*.xml";

            this.sfdValidationReport.DefaultExt = "txt";
            this.sfdValidationReport.FileName = "WalkmeshValidationReport";
            this.sfdValidationReport.OverwritePrompt = true;
            this.sfdValidationReport.RestoreDirectory = true;

            //
            // sfdOutput
            //
            this.sfdOutput.Filter =
                "Log File (*.log)|*.log|" +
                "Text File (*.txt)|*.txt";

            this.sfdOutput.DefaultExt = "log";
            this.sfdOutput.FileName = "OdysseyWalkmeshEditor";
            this.sfdOutput.OverwritePrompt = true;
            this.sfdOutput.RestoreDirectory = true;

            //
            // ttpEditor
            //
            this.ttpEditor.AutoPopDelay = 5000;
            this.ttpEditor.InitialDelay = 500;
            this.ttpEditor.ReshowDelay = 100;
            this.ttpEditor.ShowAlways = true;

            this.ttpEditor.SetToolTip(
                this.btnAssignMaterial,
                "Assign the selected surface material to the selected faces.");

            this.ttpEditor.SetToolTip(
                this.chkDisplayAABB,
                "Display spatial bounding volumes where supported.");

            this.ttpEditor.SetToolTip(
                this.chkDisplayTransitions,
                "Display walkmesh room transition information.");

            this.ttpEditor.SetToolTip(
                this.btnApplyTransform,
                "Apply the specified transformation to the selected geometry.");

            //
            // bgwWalkmesh
            //
            this.bgwWalkmesh.WorkerReportsProgress = true;
            this.bgwWalkmesh.WorkerSupportsCancellation = true;

            //
            // Non-visual components
            //
            this.components.Add(this.ofdWalkmesh);
            this.components.Add(this.sfdWalkmesh);
            this.components.Add(this.ofdImportGeometry);
            this.components.Add(this.sfdExportGeometry);
            this.components.Add(this.sfdValidationReport);
            this.components.Add(this.sfdOutput);
            this.components.Add(this.bgwWalkmesh);

            //
            // OdysseyWalkmeshEditorForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 720);

            this.Controls.Add(this.spcMain);
            this.Controls.Add(this.pnlResourceInformation);
            this.Controls.Add(this.tlsMain);
            this.Controls.Add(this.mnuMain);
            this.Controls.Add(this.stsMain);

            this.MainMenuStrip = this.mnuMain;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = true;
            this.MinimumSize = new System.Drawing.Size(1000, 600);
            this.Name = "OdysseyWalkmeshEditorForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Odyssey Desktop - Walkmesh Editor";

            this.mnuMain.ResumeLayout(false);
            this.mnuMain.PerformLayout();

            this.tlsMain.ResumeLayout(false);
            this.tlsMain.PerformLayout();

            this.pnlResourceInformation.ResumeLayout(false);

            this.spcMain.Panel1.ResumeLayout(false);
            this.spcMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcMain)).EndInit();
            this.spcMain.ResumeLayout(false);

            this.spcExplorer.Panel1.ResumeLayout(false);
            this.spcExplorer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcExplorer)).EndInit();
            this.spcExplorer.ResumeLayout(false);

            this.spcViewport.Panel1.ResumeLayout(false);
            this.spcViewport.Panel1.PerformLayout();
            this.spcViewport.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcViewport)).EndInit();
            this.spcViewport.ResumeLayout(false);

            this.grpSelectionMode.ResumeLayout(false);
            this.grpSelectionMode.PerformLayout();

            this.pnlViewport.ResumeLayout(false);

            this.tlsViewport.ResumeLayout(false);
            this.tlsViewport.PerformLayout();

            this.tabProperties.ResumeLayout(false);
            this.tpgProperties.ResumeLayout(false);
            this.tpgSurface.ResumeLayout(false);
            this.tpgSurface.PerformLayout();

            this.tpgTransform.ResumeLayout(false);
            this.tpgTransform.PerformLayout();

            this.tpgDisplay.ResumeLayout(false);
            this.tpgDisplay.PerformLayout();

            this.grpPosition.ResumeLayout(false);
            this.grpPosition.PerformLayout();

            this.grpRotation.ResumeLayout(false);
            this.grpRotation.PerformLayout();

            this.grpScale.ResumeLayout(false);
            this.grpScale.PerformLayout();

            ((System.ComponentModel.ISupportInitialize)(this.nudPositionX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPositionY)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPositionZ)).EndInit();

            ((System.ComponentModel.ISupportInitialize)(this.nudRotationX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRotationY)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRotationZ)).EndInit();

            ((System.ComponentModel.ISupportInitialize)(this.nudScaleX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudScaleY)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudScaleZ)).EndInit();

            ((System.ComponentModel.ISupportInitialize)(this.nudGridSpacing)).EndInit();

            this.tabDiagnostics.ResumeLayout(false);
            this.tpgVertices.ResumeLayout(false);
            this.tpgFaces.ResumeLayout(false);
            this.tpgEdges.ResumeLayout(false);
            this.tpgAdjacency.ResumeLayout(false);

            this.tpgValidation.ResumeLayout(false);
            this.tpgValidation.PerformLayout();

            this.tpgOutput.ResumeLayout(false);
            this.tpgOutput.PerformLayout();

            this.tlsValidation.ResumeLayout(false);
            this.tlsValidation.PerformLayout();

            this.tlsOutput.ResumeLayout(false);
            this.tlsOutput.PerformLayout();

            this.cmsGeometry.ResumeLayout(false);

            this.stsMain.ResumeLayout(false);
            this.stsMain.PerformLayout();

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
        private System.Windows.Forms.ToolStripMenuItem mnuEditCut;
        private System.Windows.Forms.ToolStripMenuItem mnuEditCopy;
        private System.Windows.Forms.ToolStripMenuItem mnuEditPaste;
        private System.Windows.Forms.ToolStripMenuItem mnuEditDelete;

        private System.Windows.Forms.ToolStripMenuItem mnuSelection;
        private System.Windows.Forms.ToolStripMenuItem mnuSelectionObject;
        private System.Windows.Forms.ToolStripMenuItem mnuSelectionVertex;
        private System.Windows.Forms.ToolStripMenuItem mnuSelectionEdge;
        private System.Windows.Forms.ToolStripMenuItem mnuSelectionFace;
        private System.Windows.Forms.ToolStripSeparator mnuSelectionSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuSelectionAll;
        private System.Windows.Forms.ToolStripMenuItem mnuSelectionNone;
        private System.Windows.Forms.ToolStripMenuItem mnuSelectionInvert;
        private System.Windows.Forms.ToolStripMenuItem mnuSelectionConnected;
        private System.Windows.Forms.ToolStripMenuItem mnuSelectionByMaterial;

        private System.Windows.Forms.ToolStripMenuItem mnuGeometry;
        private System.Windows.Forms.ToolStripMenuItem mnuGeometryAddVertex;
        private System.Windows.Forms.ToolStripMenuItem mnuGeometryCreateFace;
        private System.Windows.Forms.ToolStripMenuItem mnuGeometryDeleteSelected;
        private System.Windows.Forms.ToolStripSeparator mnuGeometrySeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuGeometryWeldVertices;
        private System.Windows.Forms.ToolStripMenuItem mnuGeometrySplitEdge;
        private System.Windows.Forms.ToolStripMenuItem mnuGeometryFlipEdge;
        private System.Windows.Forms.ToolStripMenuItem mnuGeometryFlipFace;
        private System.Windows.Forms.ToolStripSeparator mnuGeometrySeparator2;
        private System.Windows.Forms.ToolStripMenuItem mnuGeometryRecalculateNormals;
        private System.Windows.Forms.ToolStripMenuItem mnuGeometryRebuildAdjacency;
        private System.Windows.Forms.ToolStripMenuItem mnuGeometryRebuildAABB;

        private System.Windows.Forms.ToolStripMenuItem mnuSurface;
        private System.Windows.Forms.ToolStripMenuItem mnuSurfaceAssignMaterial;
        private System.Windows.Forms.ToolStripMenuItem mnuSurfaceSelectWalkable;
        private System.Windows.Forms.ToolStripMenuItem mnuSurfaceSelectNonWalkable;
        private System.Windows.Forms.ToolStripMenuItem mnuSurfaceMaterialReference;

        private System.Windows.Forms.ToolStripMenuItem mnuView;
        private System.Windows.Forms.ToolStripMenuItem mnuViewPerspective;
        private System.Windows.Forms.ToolStripMenuItem mnuViewTop;
        private System.Windows.Forms.ToolStripMenuItem mnuViewFront;
        private System.Windows.Forms.ToolStripMenuItem mnuViewSide;
        private System.Windows.Forms.ToolStripSeparator mnuViewSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuViewWireframe;
        private System.Windows.Forms.ToolStripMenuItem mnuViewSolid;
        private System.Windows.Forms.ToolStripMenuItem mnuViewSurfaceMaterials;
        private System.Windows.Forms.ToolStripSeparator mnuViewSeparator2;
        private System.Windows.Forms.ToolStripMenuItem mnuViewFitAll;
        private System.Windows.Forms.ToolStripMenuItem mnuViewFitSelection;
        private System.Windows.Forms.ToolStripMenuItem mnuViewReset;

        private System.Windows.Forms.ToolStripMenuItem mnuTools;
        private System.Windows.Forms.ToolStripMenuItem mnuToolsValidate;
        private System.Windows.Forms.ToolStripMenuItem mnuToolsFindDegenerateFaces;
        private System.Windows.Forms.ToolStripMenuItem mnuToolsFindDuplicateVertices;
        private System.Windows.Forms.ToolStripMenuItem mnuToolsFindOpenEdges;
        private System.Windows.Forms.ToolStripMenuItem mnuToolsFindInvalidAdjacency;
        private System.Windows.Forms.ToolStripSeparator mnuToolsSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuToolsRebuildWalkmesh;
        private System.Windows.Forms.ToolStripMenuItem mnuToolsExportReport;

        private System.Windows.Forms.ToolStrip tlsMain;
        private System.Windows.Forms.ToolStripButton tsbNew;
        private System.Windows.Forms.ToolStripButton tsbOpen;
        private System.Windows.Forms.ToolStripButton tsbSave;
        private System.Windows.Forms.ToolStripSeparator tlsSeparator1;
        private System.Windows.Forms.ToolStripButton tsbUndo;
        private System.Windows.Forms.ToolStripButton tsbRedo;
        private System.Windows.Forms.ToolStripSeparator tlsSeparator2;
        private System.Windows.Forms.ToolStripButton tsbSelect;
        private System.Windows.Forms.ToolStripButton tsbMove;
        private System.Windows.Forms.ToolStripButton tsbRotate;
        private System.Windows.Forms.ToolStripButton tsbScale;
        private System.Windows.Forms.ToolStripSeparator tlsSeparator3;
        private System.Windows.Forms.ToolStripButton tsbValidate;
        private System.Windows.Forms.ToolStripButton tsbRebuild;

        private System.Windows.Forms.Panel pnlResourceInformation;
        private System.Windows.Forms.Label lblResourceName;
        private System.Windows.Forms.Label lblResourceFormat;
        private System.Windows.Forms.Label lblGeometryInformation;

        private System.Windows.Forms.SplitContainer spcMain;
        private System.Windows.Forms.SplitContainer spcExplorer;
        private System.Windows.Forms.SplitContainer spcViewport;

        private System.Windows.Forms.Label lblExplorer;
        private System.Windows.Forms.TreeView tvwWalkmesh;

        private System.Windows.Forms.GroupBox grpSelectionMode;
        private System.Windows.Forms.RadioButton radObject;
        private System.Windows.Forms.RadioButton radVertex;
        private System.Windows.Forms.RadioButton radEdge;
        private System.Windows.Forms.RadioButton radFace;

        private System.Windows.Forms.Panel pnlViewport;
        private System.Windows.Forms.Label lblViewportPlaceholder;
        private System.Windows.Forms.ToolStrip tlsViewport;
        private System.Windows.Forms.ToolStripComboBox tscProjection;
        private System.Windows.Forms.ToolStripComboBox tscRenderMode;
        private System.Windows.Forms.ToolStripButton tsbFitAll;
        private System.Windows.Forms.ToolStripButton tsbFitSelection;
        private System.Windows.Forms.ToolStripButton tsbResetView;
        private System.Windows.Forms.ToolStripSeparator tlsViewportSeparator1;
        private System.Windows.Forms.ToolStripButton tsbShowGrid;
        private System.Windows.Forms.ToolStripButton tsbShowVertices;
        private System.Windows.Forms.ToolStripButton tsbShowNormals;
        private System.Windows.Forms.ToolStripButton tsbShowBoundaries;

        private System.Windows.Forms.TabControl tabProperties;
        private System.Windows.Forms.TabPage tpgProperties;
        private System.Windows.Forms.TabPage tpgSurface;
        private System.Windows.Forms.TabPage tpgTransform;
        private System.Windows.Forms.TabPage tpgDisplay;

        private System.Windows.Forms.PropertyGrid prgProperties;

        private System.Windows.Forms.Label lblSurfaceMaterial;
        private System.Windows.Forms.ComboBox cboSurfaceMaterial;
        private System.Windows.Forms.Label lblMaterialID;
        private System.Windows.Forms.TextBox txtMaterialID;
        private System.Windows.Forms.Label lblWalkability;
        private System.Windows.Forms.TextBox txtWalkability;
        private System.Windows.Forms.Panel pnlSurfaceColour;
        private System.Windows.Forms.Button btnAssignMaterial;
        private System.Windows.Forms.Button btnSelectByMaterial;
        private System.Windows.Forms.Button btnMaterialReference;
        private System.Windows.Forms.Label lblSurfaceDescription;

        private System.Windows.Forms.GroupBox grpPosition;
        private System.Windows.Forms.Label lblPositionX;
        private System.Windows.Forms.Label lblPositionY;
        private System.Windows.Forms.Label lblPositionZ;
        private System.Windows.Forms.NumericUpDown nudPositionX;
        private System.Windows.Forms.NumericUpDown nudPositionY;
        private System.Windows.Forms.NumericUpDown nudPositionZ;

        private System.Windows.Forms.GroupBox grpRotation;
        private System.Windows.Forms.Label lblRotationX;
        private System.Windows.Forms.Label lblRotationY;
        private System.Windows.Forms.Label lblRotationZ;
        private System.Windows.Forms.NumericUpDown nudRotationX;
        private System.Windows.Forms.NumericUpDown nudRotationY;
        private System.Windows.Forms.NumericUpDown nudRotationZ;

        private System.Windows.Forms.GroupBox grpScale;
        private System.Windows.Forms.Label lblScaleX;
        private System.Windows.Forms.Label lblScaleY;
        private System.Windows.Forms.Label lblScaleZ;
        private System.Windows.Forms.NumericUpDown nudScaleX;
        private System.Windows.Forms.NumericUpDown nudScaleY;
        private System.Windows.Forms.NumericUpDown nudScaleZ;
        private System.Windows.Forms.CheckBox chkUniformScale;

        private System.Windows.Forms.Label lblTransformSpace;
        private System.Windows.Forms.ComboBox cboTransformSpace;
        private System.Windows.Forms.Button btnApplyTransform;
        private System.Windows.Forms.Button btnResetTransform;

        private System.Windows.Forms.CheckBox chkDisplayGrid;
        private System.Windows.Forms.CheckBox chkDisplayAxes;
        private System.Windows.Forms.CheckBox chkDisplayVertices;
        private System.Windows.Forms.CheckBox chkDisplayEdges;
        private System.Windows.Forms.CheckBox chkDisplayFaces;
        private System.Windows.Forms.CheckBox chkDisplayNormals;
        private System.Windows.Forms.CheckBox chkDisplayFaceIndices;
        private System.Windows.Forms.CheckBox chkDisplayVertexIndices;
        private System.Windows.Forms.CheckBox chkDisplaySurfaceColours;
        private System.Windows.Forms.CheckBox chkDisplayBoundaries;
        private System.Windows.Forms.CheckBox chkDisplayTransitions;
        private System.Windows.Forms.CheckBox chkDisplayAABB;
        private System.Windows.Forms.CheckBox chkBackfaceCulling;
        private System.Windows.Forms.CheckBox chkSnapToGrid;
        private System.Windows.Forms.Label lblGridSpacing;
        private System.Windows.Forms.NumericUpDown nudGridSpacing;

        private System.Windows.Forms.TabControl tabDiagnostics;
        private System.Windows.Forms.TabPage tpgVertices;
        private System.Windows.Forms.TabPage tpgFaces;
        private System.Windows.Forms.TabPage tpgEdges;
        private System.Windows.Forms.TabPage tpgAdjacency;
        private System.Windows.Forms.TabPage tpgValidation;
        private System.Windows.Forms.TabPage tpgOutput;

        private System.Windows.Forms.ListView lvwVertices;
        private System.Windows.Forms.ColumnHeader colVertexIndex;
        private System.Windows.Forms.ColumnHeader colVertexX;
        private System.Windows.Forms.ColumnHeader colVertexY;
        private System.Windows.Forms.ColumnHeader colVertexZ;
        private System.Windows.Forms.ColumnHeader colVertexConnectedFaces;
        private System.Windows.Forms.ColumnHeader colVertexStatus;

        private System.Windows.Forms.ListView lvwFaces;
        private System.Windows.Forms.ColumnHeader colFaceIndex;
        private System.Windows.Forms.ColumnHeader colFaceVertexA;
        private System.Windows.Forms.ColumnHeader colFaceVertexB;
        private System.Windows.Forms.ColumnHeader colFaceVertexC;
        private System.Windows.Forms.ColumnHeader colFaceMaterial;
        private System.Windows.Forms.ColumnHeader colFaceWalkable;
        private System.Windows.Forms.ColumnHeader colFaceNormal;
        private System.Windows.Forms.ColumnHeader colFaceArea;

        private System.Windows.Forms.ListView lvwEdges;
        private System.Windows.Forms.ColumnHeader colEdgeIndex;
        private System.Windows.Forms.ColumnHeader colEdgeVertexA;
        private System.Windows.Forms.ColumnHeader colEdgeVertexB;
        private System.Windows.Forms.ColumnHeader colEdgeFaceA;
        private System.Windows.Forms.ColumnHeader colEdgeFaceB;
        private System.Windows.Forms.ColumnHeader colEdgeLength;
        private System.Windows.Forms.ColumnHeader colEdgeBoundary;
        private System.Windows.Forms.ColumnHeader colEdgeTransition;

        private System.Windows.Forms.ListView lvwAdjacency;
        private System.Windows.Forms.ColumnHeader colAdjacencyFace;
        private System.Windows.Forms.ColumnHeader colAdjacencyEdgeA;
        private System.Windows.Forms.ColumnHeader colAdjacencyEdgeB;
        private System.Windows.Forms.ColumnHeader colAdjacencyEdgeC;
        private System.Windows.Forms.ColumnHeader colAdjacencyStatus;

        private System.Windows.Forms.ToolStrip tlsValidation;
        private System.Windows.Forms.ToolStripButton tsbRunValidation;
        private System.Windows.Forms.ToolStripButton tsbClearValidation;
        private System.Windows.Forms.ToolStripButton tsbExportValidation;

        private System.Windows.Forms.ListView lvwValidation;
        private System.Windows.Forms.ColumnHeader colValidationSeverity;
        private System.Windows.Forms.ColumnHeader colValidationCode;
        private System.Windows.Forms.ColumnHeader colValidationElement;
        private System.Windows.Forms.ColumnHeader colValidationIndex;
        private System.Windows.Forms.ColumnHeader colValidationDescription;

        private System.Windows.Forms.ToolStrip tlsOutput;
        private System.Windows.Forms.ToolStripButton tsbClearOutput;
        private System.Windows.Forms.ToolStripButton tsbSaveOutput;
        private System.Windows.Forms.RichTextBox rtbOutput;

        private System.Windows.Forms.ContextMenuStrip cmsGeometry;
        private System.Windows.Forms.ToolStripMenuItem mnuContextSelect;
        private System.Windows.Forms.ToolStripMenuItem mnuContextFocus;
        private System.Windows.Forms.ToolStripSeparator mnuContextSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuContextCopy;
        private System.Windows.Forms.ToolStripMenuItem mnuContextDelete;
        private System.Windows.Forms.ToolStripSeparator mnuContextSeparator2;
        private System.Windows.Forms.ToolStripMenuItem mnuContextProperties;

        private System.Windows.Forms.StatusStrip stsMain;
        private System.Windows.Forms.ToolStripStatusLabel stlStatus;
        private System.Windows.Forms.ToolStripStatusLabel stlSelectionCount;
        private System.Windows.Forms.ToolStripStatusLabel stlVertexCount;
        private System.Windows.Forms.ToolStripStatusLabel stlFaceCount;
        private System.Windows.Forms.ToolStripStatusLabel stlEdgeCount;
        private System.Windows.Forms.ToolStripStatusLabel stlErrorCount;
        private System.Windows.Forms.ToolStripProgressBar stpProgress;

        private System.Windows.Forms.OpenFileDialog ofdWalkmesh;
        private System.Windows.Forms.SaveFileDialog sfdWalkmesh;
        private System.Windows.Forms.OpenFileDialog ofdImportGeometry;
        private System.Windows.Forms.SaveFileDialog sfdExportGeometry;
        private System.Windows.Forms.SaveFileDialog sfdValidationReport;
        private System.Windows.Forms.SaveFileDialog sfdOutput;

        private System.Windows.Forms.ToolTip ttpEditor;
        private System.ComponentModel.BackgroundWorker bgwWalkmesh;
    }
}