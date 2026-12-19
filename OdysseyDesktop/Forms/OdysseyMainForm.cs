using Odyssey;
using OdysseyDesktop.Forms.EditMenu;
using OdysseyDesktop.Forms.EditorMenu;
using OdysseyDesktop.Forms.FileMenu;
using OdysseyDesktop.Forms.GameMenu;
using OdysseyDesktop.Forms.HelpMenu;
using OdysseyDesktop.Forms.ResourceMenu;
using OdysseyDesktop.Forms.ToolsMenu;

using System;
using System.Collections.Generic;
using System.Windows.Forms;
using OdysseyDesktop.Services;

namespace OdysseyDesktop
{
    public partial class OdysseyMainForm : Form
    {
        #region Private Fields

        private readonly Dictionary<Type, Form> _toolWindows =
            new Dictionary<Type, Form>();

        private readonly Dictionary<Type, Form> _editorWindows =
            new Dictionary<Type, Form>();

        private readonly List<Form> _editorActivationHistory =
            new List<Form>();

        private Form _activeEditor;

        private bool _closingApplication;

        #endregion

        #region Constructor

        public OdysseyMainForm() : this(null) { }

        public OdysseyMainForm(DesktopSession session)
        {
            InitializeComponent();
            var brandIcon = Odyssey.Classes.Global.Application.SdkBranding.CreateIcon();
            Icon = brandIcon;
            var brandLogo = Odyssey.Classes.Global.Application.SdkBranding.CreateImage(Odyssey.Classes.Global.Application.OdysseyBrandAsset.SdkLogo);
            var brandView = new PictureBox { Name = "OdysseySdkLogo", Image = brandLogo, SizeMode = PictureBoxSizeMode.Zoom,
                Location = lblApplicationTitle.Location, Size = new System.Drawing.Size(240,44), AccessibleName = "Odyssey SDK" };
            lblApplicationTitle.Visible = false; pnlStartPage.Controls.Add(brandView); brandView.BringToFront();
            Disposed += delegate { brandView.Image = null; brandLogo.Dispose(); brandIcon.Dispose(); };

            InitializeMenuEvents();
            InitializeToolbarEvents();
            InitializeStartPageEvents();
            InitializeApplicationEvents();
            InitializeApplication();
            InitializeSdk(session);
        }

        #endregion

        #region Application Initialization

        private void InitializeApplication()
        {
            this.tscGame.SelectedIndex = 0;
            this.tscOutputSource.SelectedIndex = 0;
            this.cboSelectedObject.SelectedIndex = 0;

            this.stlStatus.Text = "Ready";
            this.stlGame.Text = "Game: Not configured";
            this.stlSDK.Text = "SDK: Not initialised";
            this.stlResourceCount.Text = "Resources: 0";

            this.stpProgress.Value = 0;

            this.tvwResources.ExpandAll();

            this.tabWorkspace.SelectedTab =
                this.tpgStartPage;

            this.tabDiagnostics.SelectedTab =
                this.tpgOutput;

            this.mnuViewResourceExplorer.Checked =
                !this.spcExplorer.Panel1Collapsed;

            this.mnuViewProperties.Checked =
                !this.spcWorkspace.Panel2Collapsed;

            this.rtbOutput.Clear();

            WriteOutput("Odyssey Desktop initialised.");
            WriteOutput("Application interface ready.");
            WriteOutput("Editor window manager initialised.");
            WriteOutput("Tool window manager initialised.");

            UpdateCommandStates();
        }

        #endregion

        #region Menu Event Registration

        private void InitializeMenuEvents()
        {
            // File Menu

            this.mnuFileNewProject.Click +=
                MnuFileNewProject_Click;

            this.mnuFileOpenProject.Click +=
                MnuFileOpenProject_Click;

            this.mnuFileOpenResource.Click +=
                MnuFileOpenResource_Click;

            this.mnuFileSave.Click +=
                MnuFileSave_Click;

            this.mnuFileSaveAs.Click +=
                MnuFileSaveAs_Click;

            this.mnuFileSaveAll.Click +=
                MnuFileSaveAll_Click;

            this.mnuFileCloseProject.Click +=
                MnuFileCloseProject_Click;

            this.mnuFileExit.Click +=
                MnuFileExit_Click;

            // Edit Menu

            this.mnuEditUndo.Click +=
                MnuEditUndo_Click;

            this.mnuEditRedo.Click +=
                MnuEditRedo_Click;

            this.mnuEditCut.Click +=
                MnuEditCut_Click;

            this.mnuEditCopy.Click +=
                MnuEditCopy_Click;

            this.mnuEditPaste.Click +=
                MnuEditPaste_Click;

            this.mnuEditDelete.Click +=
                MnuEditDelete_Click;

            this.mnuEditFind.Click +=
                MnuEditFind_Click;

            // View Menu

            this.mnuViewStartPage.Click +=
                MnuViewStartPage_Click;

            this.mnuViewResourceExplorer.Click +=
                MnuViewResourceExplorer_Click;

            this.mnuViewProperties.Click +=
                MnuViewProperties_Click;

            this.mnuViewOutput.Click +=
                MnuViewOutput_Click;

            this.mnuViewErrorList.Click +=
                MnuViewErrorList_Click;

            this.mnuViewTerminal.Click +=
                MnuViewTerminal_Click;

            this.mnuViewResetLayout.Click +=
                MnuViewResetLayout_Click;

            // Game Menu

            this.mnuGameKotor.Click +=
                MnuGameKotor_Click;

            this.mnuGameKotor2.Click +=
                MnuGameKotor2_Click;

            this.mnuGameConfigure.Click +=
                MnuGameConfigure_Click;

            this.mnuGameLaunch.Click +=
                MnuGameLaunch_Click;

            // Resources Menu

            this.mnuResourcesRefresh.Click +=
                MnuResourcesRefresh_Click;

            this.mnuResourcesSearch.Click +=
                MnuResourcesSearch_Click;

            this.mnuResourcesImport.Click +=
                MnuResourcesImport_Click;

            this.mnuResourcesExport.Click +=
                MnuResourcesExport_Click;

            this.mnuResourcesExtract.Click +=
                MnuResourcesExtract_Click;

            // Editors Menu

            this.mnuEditorsTwoDA.Click +=
                MnuEditorsTwoDA_Click;

            this.mnuEditorsGFF.Click +=
                MnuEditorsGFF_Click;

            this.mnuEditorsDialogue.Click +=
                MnuEditorsDialogue_Click;

            this.mnuEditorsTalkTable.Click +=
                MnuEditorsTalkTable_Click;

            this.mnuEditorsScript.Click +=
                MnuEditorsScript_Click;

            this.mnuEditorsModule.Click +=
                MnuEditorsModule_Click;

            this.mnuEditorsArea.Click +=
                MnuEditorsArea_Click;

            this.mnuEditorsWalkmesh.Click +=
                MnuEditorsWalkmesh_Click;

            this.mnuEditorsModel.Click +=
                MnuEditorsModel_Click;

            this.mnuEditorsTexture.Click +=
                MnuEditorsTexture_Click;

            this.mnuEditorsCreature.Click +=
                MnuEditorsCreature_Click;

            this.mnuEditorsItem.Click +=
                MnuEditorsItem_Click;

            this.mnuEditorsPlaceable.Click +=
                MnuEditorsPlaceable_Click;

            this.mnuEditorsDoor.Click +=
                MnuEditorsDoor_Click;

            this.mnuEditorsMerchant.Click +=
                MnuEditorsMerchant_Click;

            this.mnuEditorsJournal.Click +=
                MnuEditorsJournal_Click;

            // Tools Menu

            this.mnuToolsArchiveManager.Click +=
                MnuToolsArchiveManager_Click;

            this.mnuToolsResourceConverter.Click +=
                MnuToolsResourceConverter_Click;

            this.mnuToolsScriptCompiler.Click +=
                MnuToolsScriptCompiler_Click;

            this.mnuToolsResourceValidator.Click +=
                MnuToolsResourceValidator_Click;

            this.mnuToolsTerminal.Click +=
                MnuToolsTerminal_Click;

            this.mnuToolsSDKDiagnostics.Click +=
                MnuToolsSDKDiagnostics_Click;

            this.mnuToolsOptions.Click +=
                MnuToolsOptions_Click;

            // Window Menu

            this.mnuWindowCloseDocument.Click +=
                MnuWindowCloseDocument_Click;

            this.mnuWindowCloseAllDocuments.Click +=
                MnuWindowCloseAllDocuments_Click;

            // Help Menu

            this.mnuHelpDocumentation.Click +=
                MnuHelpDocumentation_Click;

            this.mnuHelpSDKReference.Click +=
                MnuHelpSDKReference_Click;

            this.mnuHelpRepository.Click +=
                MnuHelpRepository_Click;

            this.mnuHelpAbout.Click +=
                MnuHelpAbout_Click;
        }

        #endregion

        #region Toolbar Event Registration

        private void InitializeToolbarEvents()
        {
            this.tsbNewProject.Click +=
                MnuFileNewProject_Click;

            this.tsbOpenProject.Click +=
                MnuFileOpenProject_Click;

            this.tsbSave.Click +=
                MnuFileSave_Click;

            this.tsbSaveAll.Click +=
                MnuFileSaveAll_Click;

            this.tsbRefresh.Click +=
                MnuResourcesRefresh_Click;

            this.tsbConfigureGame.Click +=
                MnuGameConfigure_Click;

            this.tsbLaunchGame.Click +=
                MnuGameLaunch_Click;

            this.tscGame.SelectedIndexChanged +=
                TscGame_SelectedIndexChanged;

            this.tsbClearOutput.Click +=
                TsbClearOutput_Click;
        }

        #endregion

        #region Start Page Event Registration

        private void InitializeStartPageEvents()
        {
            this.lnkConfigureGame.LinkClicked +=
                LnkConfigureGame_LinkClicked;

            this.lnkNewProject.LinkClicked +=
                LnkNewProject_LinkClicked;

            this.lnkOpenProject.LinkClicked +=
                LnkOpenProject_LinkClicked;

            this.lnkBrowseResources.LinkClicked +=
                LnkBrowseResources_LinkClicked;
        }

        #endregion

        #region Application Event Registration

        private void InitializeApplicationEvents()
        {
            this.FormClosing +=
                OdysseyMainForm_FormClosing;
        }

        #endregion

        #region Modal Dialogue Management

        /// <summary>
        /// Opens a modal application dialogue.
        /// </summary>
        private DialogResult OpenDialogue<T>()
            where T : Form, new()
        {
            using (T dialogue = new T())
            {
                BindChild(dialogue);
                dialogue.StartPosition =
                    FormStartPosition.CenterParent;

                dialogue.ShowInTaskbar = false;

                WriteOutput(
                    "Opening dialogue: " + dialogue.Text);

                return dialogue.ShowDialog(this);
            }
        }

        #endregion

        #region Common Window Management

        /// <summary>
        /// Restores and activates an existing window.
        /// </summary>
        private static void ActivateWindow(Form window)
        {
            if (window == null ||
                window.IsDisposed ||
                window.Disposing)
            {
                return;
            }

            if (window.WindowState ==
                FormWindowState.Minimized)
            {
                window.WindowState =
                    FormWindowState.Normal;
            }

            if (!window.Visible)
            {
                window.Show();
            }

            window.BringToFront();
            window.Activate();
        }

        /// <summary>
        /// Attempts to close a registered window.
        /// Returns false if closing was cancelled.
        /// </summary>
        private static bool CloseRegisteredWindow(
            Form window)
        {
            if (window == null ||
                window.IsDisposed)
            {
                return true;
            }

            window.Close();

            return window.IsDisposed;
        }

        #endregion

        #region Tool Window Management

        /// <summary>
        /// Opens a non-modal tool window owned by
        /// the main application form.
        /// </summary>
        private void OpenToolWindow<T>()
            where T : Form, new()
        {
            if (_closingApplication)
            {
                return;
            }

            Type windowType = typeof(T);

            Form existingWindow;

            if (_toolWindows.TryGetValue(
                windowType, out existingWindow))
            {
                if (!existingWindow.IsDisposed &&
                    !existingWindow.Disposing)
                {
                    ActivateWindow(existingWindow);

                    return;
                }

                _toolWindows.Remove(windowType);
            }

            T window = new T();

            try
            {
                BindChild(window);
                window.StartPosition =
                    FormStartPosition.CenterParent;

                window.ShowInTaskbar = false;

                window.FormClosed +=
                    ToolWindow_FormClosed;

                window.Disposed +=
                    ToolWindow_Disposed;

                _toolWindows.Add(
                    windowType, window);

                window.Show(this);

                WriteOutput(
                    "Opened tool window: " + window.Text);
            }
            catch
            {
                RemoveToolWindow(window);

                window.Dispose();

                throw;
            }
        }

        private void ToolWindow_FormClosed(
            object sender, FormClosedEventArgs e)
        {
            RemoveToolWindow(sender as Form);
        }

        private void ToolWindow_Disposed(
            object sender, EventArgs e)
        {
            RemoveToolWindow(sender as Form);
        }

        private void RemoveToolWindow(Form window)
        {
            if (window == null)
            {
                return;
            }

            Type windowType = window.GetType();

            Form registeredWindow;

            if (_toolWindows.TryGetValue(
                windowType, out registeredWindow))
            {
                if (Object.ReferenceEquals(
                    registeredWindow, window))
                {
                    _toolWindows.Remove(windowType);

                    window.FormClosed -=
                        ToolWindow_FormClosed;

                    window.Disposed -=
                        ToolWindow_Disposed;

                    if (!_closingApplication)
                    {
                        WriteOutput(
                            "Closed tool window: " +
                            windowType.Name);
                    }
                }
            }
        }

        /// <summary>
        /// Closes all registered tool windows.
        /// </summary>
        private bool CloseAllToolWindows()
        {
            List<Form> windows =
                new List<Form>(_toolWindows.Values);

            foreach (Form window in windows)
            {
                if (!CloseRegisteredWindow(window))
                {
                    return false;
                }
            }

            return true;
        }

        #endregion

        #region Independent Editor Window Management

        /// <summary>
        /// Opens an editor as an independent,
        /// non-modal, top-level Windows Form.
        ///
        /// The editor is not embedded in the main
        /// workspace and is not owned by the main form.
        ///
        /// Its original designer configuration is
        /// preserved.
        /// </summary>
        private void OpenEditor<T>()
            where T : Form, new()
        { OpenEditorDocument<T>(null); }

        private bool OpenEditorDocument<T>(Func<T, bool> load)
            where T : Form, new()
        {
            if (_closingApplication)
            {
                return false;
            }

            Type editorType = typeof(T);

            Form existingEditor;

            if (_editorWindows.TryGetValue(
                editorType, out existingEditor))
            {
                if (!existingEditor.IsDisposed &&
                    !existingEditor.Disposing)
                {
                    if (load != null && !load((T)existingEditor)) return false;
                    ActivateWindow(existingEditor);

                    SetActiveEditor(existingEditor);

                    return true;
                }

                RemoveEditorWindow(existingEditor);
            }

            T editor = new T();

            try
            {
                BindChild(editor);
                if (load != null && !load(editor)) { RemoveEditorWindow(editor); editor.Dispose(); return false; }
                // Editors remain independent top-level
                // Windows Forms.

                editor.TopLevel = true;

                editor.ShowInTaskbar = true;

                // Do not override FormBorderStyle,
                // Size, MinimumSize, MaximumSize,
                // WindowState, Dock or StartPosition.
                //
                // These remain controlled by the
                // individual editor designer.

                editor.Activated +=
                    EditorWindow_Activated;

                editor.FormClosed +=
                    EditorWindow_FormClosed;

                editor.Disposed +=
                    EditorWindow_Disposed;

                _editorWindows.Add(
                    editorType, editor);

                // Show without an owner.
                // This preserves independent window
                // activation and minimisation.

                editor.Show();

                if (!editor.IsDisposed &&
                    !editor.Disposing)
                {
                    SetActiveEditor(editor);

                    WriteOutput(
                        "Opened editor: " + editor.Text);
                }

                UpdateCommandStates();
            }
            catch
            {
                RemoveEditorWindow(editor);

                editor.Dispose();

                UpdateCommandStates();

                throw;
            }
            return true;
        }

        /// <summary>
        /// Registers the most recently activated editor.
        /// </summary>
        private void SetActiveEditor(Form editor)
        {
            if (editor == null ||
                editor.IsDisposed ||
                editor.Disposing)
            {
                return;
            }

            Form registeredEditor;

            if (!_editorWindows.TryGetValue(
                editor.GetType(),
                out registeredEditor))
            {
                return;
            }

            if (!Object.ReferenceEquals(
                registeredEditor, editor))
            {
                return;
            }

            _editorActivationHistory.Remove(editor);

            _editorActivationHistory.Add(editor);

            _activeEditor = editor;

            if (!_closingApplication)
            {
                UpdateCommandStates();
            }
        }

        private void EditorWindow_Activated(
            object sender, EventArgs e)
        {
            SetActiveEditor(sender as Form);
        }

        private void EditorWindow_FormClosed(
            object sender, FormClosedEventArgs e)
        {
            RemoveEditorWindow(sender as Form);
        }

        private void EditorWindow_Disposed(
            object sender, EventArgs e)
        {
            RemoveEditorWindow(sender as Form);
        }

        /// <summary>
        /// Removes an editor from the application
        /// window registry.
        /// </summary>
        private void RemoveEditorWindow(Form editor)
        {
            if (editor == null)
            {
                return;
            }

            Type editorType = editor.GetType();
            var document = editor as IDesktopDocument;
            if (document != null) document.CommandsChanged -= DocumentCommandsChanged;

            Form registeredEditor;

            bool wasRegistered = false;

            if (_editorWindows.TryGetValue(
                editorType, out registeredEditor))
            {
                if (Object.ReferenceEquals(
                    registeredEditor, editor))
                {
                    _editorWindows.Remove(editorType);

                    wasRegistered = true;
                }
            }

            _editorActivationHistory.Remove(editor);

            editor.Activated -=
                EditorWindow_Activated;

            editor.FormClosed -=
                EditorWindow_FormClosed;

            editor.Disposed -=
                EditorWindow_Disposed;

            if (Object.ReferenceEquals(
                _activeEditor, editor))
            {
                _activeEditor = null;

                RestoreActiveEditorReference();
            }

            if (!_closingApplication)
            {
                if (wasRegistered)
                {
                    WriteOutput(
                        "Closed editor: " +
                        editorType.Name);
                }

                UpdateCommandStates();
            }
        }

        /// <summary>
        /// Restores the reference to the most recently
        /// activated remaining editor.
        /// </summary>
        private void RestoreActiveEditorReference()
        {
            _activeEditor = null;

            for (int index =
                _editorActivationHistory.Count - 1;
                index >= 0;
                index--)
            {
                Form editor =
                    _editorActivationHistory[index];

                if (editor == null ||
                    editor.IsDisposed ||
                    editor.Disposing)
                {
                    _editorActivationHistory.RemoveAt(
                        index);

                    continue;
                }

                Form registeredEditor;

                if (!_editorWindows.TryGetValue(
                    editor.GetType(),
                    out registeredEditor))
                {
                    _editorActivationHistory.RemoveAt(
                        index);

                    continue;
                }

                if (!Object.ReferenceEquals(
                    registeredEditor, editor))
                {
                    _editorActivationHistory.RemoveAt(
                        index);

                    continue;
                }

                _activeEditor = editor;

                break;
            }
        }

        /// <summary>
        /// Returns the most recently activated
        /// registered editor.
        /// </summary>
        private Form GetActiveEditor()
        {
            if (_activeEditor == null ||
                _activeEditor.IsDisposed ||
                _activeEditor.Disposing)
            {
                RestoreActiveEditorReference();
            }

            return _activeEditor;
        }

        /// <summary>
        /// Returns the number of registered editors.
        /// </summary>
        private int GetOpenEditorCount()
        {
            return _editorWindows.Count;
        }

        /// <summary>
        /// Closes the most recently activated editor.
        /// </summary>
        private bool CloseActiveEditor()
        {
            Form editor = GetActiveEditor();

            if (editor == null)
            {
                return true;
            }

            return CloseRegisteredWindow(editor);
        }

        /// <summary>
        /// Closes all registered editor windows.
        ///
        /// Closing stops if an editor cancels its
        /// FormClosing event.
        /// </summary>
        private bool CloseAllEditorWindows()
        {
            List<Form> editors =
                new List<Form>(_editorWindows.Values);

            foreach (Form editor in editors)
            {
                if (!CloseRegisteredWindow(editor))
                {
                    return false;
                }
            }

            return true;
        }

        #endregion

        #region File Menu

        private void MnuFileNewProject_Click(
            object sender, EventArgs e)
        {
            OpenDialogue<OdysseyNewProjectForm>();
        }

        private void MnuFileOpenProject_Click(
            object sender, EventArgs e)
        {
            OpenDialogue<OdysseyOpenProjectForm>();
        }

        private void MnuFileOpenResource_Click(
            object sender, EventArgs e)
        {
            OpenDialogue<OdysseyOpenResourceForm>();
        }

        private void MnuFileSave_Click(
            object sender, EventArgs e)
        {
            ExecuteDocument(DocumentCommand.Save);
        }

        private void MnuFileSaveAs_Click(
            object sender, EventArgs e)
        {
            ExecuteDocument(DocumentCommand.SaveAs);
        }

        private void MnuFileSaveAll_Click(
            object sender, EventArgs e)
        {
            SaveAllDocuments();
        }

        private void MnuFileCloseProject_Click(
            object sender, EventArgs e)
        {
            if (_session != null && CloseAllEditorWindows()) _session.SetProject(null);
        }

        private void MnuFileExit_Click(
            object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion

        #region Edit Menu

        private void MnuEditUndo_Click(
            object sender, EventArgs e)
        {
            ExecuteDocument(DocumentCommand.Undo);
        }

        private void MnuEditRedo_Click(
            object sender, EventArgs e)
        {
            ExecuteDocument(DocumentCommand.Redo);
        }

        private void MnuEditCut_Click(
            object sender, EventArgs e)
        {
            ExecuteDocument(DocumentCommand.Cut);
        }

        private void MnuEditCopy_Click(
            object sender, EventArgs e)
        {
            ExecuteDocument(DocumentCommand.Copy);
        }

        private void MnuEditPaste_Click(
            object sender, EventArgs e)
        {
            ExecuteDocument(DocumentCommand.Paste);
        }

        private void MnuEditDelete_Click(
            object sender, EventArgs e)
        {
            ExecuteDocument(DocumentCommand.Delete);
        }

        private void MnuEditFind_Click(
            object sender, EventArgs e)
        {
            OpenToolWindow<OdysseyFindForm>();
        }

        #endregion

        #region View Menu

        private void MnuViewStartPage_Click(
            object sender, EventArgs e)
        {
            this.tabWorkspace.SelectedTab =
                this.tpgStartPage;
        }

        private void MnuViewResourceExplorer_Click(
            object sender, EventArgs e)
        {
            this.spcExplorer.Panel1Collapsed =
                !this.spcExplorer.Panel1Collapsed;

            this.mnuViewResourceExplorer.Checked =
                !this.spcExplorer.Panel1Collapsed;
        }

        private void MnuViewProperties_Click(
            object sender, EventArgs e)
        {
            this.spcWorkspace.Panel2Collapsed =
                !this.spcWorkspace.Panel2Collapsed;

            this.mnuViewProperties.Checked =
                !this.spcWorkspace.Panel2Collapsed;
        }

        private void MnuViewOutput_Click(
            object sender, EventArgs e)
        {
            ShowDiagnosticsPage(this.tpgOutput);
        }

        private void MnuViewErrorList_Click(
            object sender, EventArgs e)
        {
            ShowDiagnosticsPage(this.tpgErrorList);
        }

        private void MnuViewTerminal_Click(
            object sender, EventArgs e)
        {
            ShowDiagnosticsPage(this.tpgTerminal);
        }

        private void MnuViewResetLayout_Click(
            object sender, EventArgs e)
        {
            ResetWindowLayout();
        }

        #endregion

        #region Game Menu

        private void MnuGameKotor_Click(
            object sender, EventArgs e)
        {
            this.tscGame.SelectedIndex = 1;
        }

        private void MnuGameKotor2_Click(
            object sender, EventArgs e)
        {
            this.tscGame.SelectedIndex = 2;
        }

        private void MnuGameConfigure_Click(
            object sender, EventArgs e)
        {
            OpenDialogue<
                OdysseyConfigureGameInstallationForm>();
        }

        private void MnuGameLaunch_Click(
            object sender, EventArgs e)
        {
            LaunchSelectedGame();
        }

        private void TscGame_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            if (_session != null && !_syncingGame) _session.SelectGame(tscGame.SelectedIndex - 1);
        }

        #endregion

        #region Resources Menu

        private void MnuResourcesRefresh_Click(
            object sender, EventArgs e)
        {
            _ = RefreshResourcesAsync();
        }

        private void MnuResourcesSearch_Click(
            object sender, EventArgs e)
        {
            OpenToolWindow<
                OdysseySearchResourcesForm>();
        }

        private void MnuResourcesImport_Click(
            object sender, EventArgs e)
        {
            OpenDialogue<
                OdysseyImportResourceForm>();
        }

        private void MnuResourcesExport_Click(
            object sender, EventArgs e)
        {
            ExportSelectedResource();
        }

        private void MnuResourcesExtract_Click(
            object sender, EventArgs e)
        {
            OpenDialogue<
                OdysseyExtractResourceForm>();
        }

        #endregion

        #region Editors Menu

        private void MnuEditorsTwoDA_Click(
            object sender, EventArgs e)
        {
            OpenEditor<Odyssey2DAEditorForm>();
        }

        private void MnuEditorsGFF_Click(
            object sender, EventArgs e)
        {
            OpenEditor<OdysseyGFFEditorForm>();
        }

        private void MnuEditorsDialogue_Click(
            object sender, EventArgs e)
        {
            OpenEditor<OdysseyDialogueEditorForm>();
        }

        private void MnuEditorsTalkTable_Click(
            object sender, EventArgs e)
        {
            OpenEditor<OdysseyTalkTableEditorForm>();
        }

        private void MnuEditorsScript_Click(
            object sender, EventArgs e)
        {
            OpenEditor<OdysseyScriptEditorForm>();
        }

        private void MnuEditorsModule_Click(
            object sender, EventArgs e)
        {
            OpenEditor<OdysseyModuleEditorForm>();
        }

        private void MnuEditorsArea_Click(
            object sender, EventArgs e)
        {
            OpenEditor<OdysseyAreaEditorForm>();
        }

        private void MnuEditorsWalkmesh_Click(
            object sender, EventArgs e)
        {
            OpenEditor<OdysseyWalkmeshEditorForm>();
        }

        private void MnuEditorsModel_Click(
            object sender, EventArgs e)
        {
            OpenEditor<OdysseyModelEditorForm>();
        }

        private void MnuEditorsTexture_Click(
            object sender, EventArgs e)
        {
            OpenEditor<OdysseyTextureEditorForm>();
        }

        private void MnuEditorsCreature_Click(
            object sender, EventArgs e)
        {
            OpenEditor<OdysseyCreatureEditorForm>();
        }

        private void MnuEditorsItem_Click(
            object sender, EventArgs e)
        {
            OpenEditor<OdysseyItemEditorForm>();
        }

        private void MnuEditorsPlaceable_Click(
            object sender, EventArgs e)
        {
            OpenEditor<OdysseyPlaceableEditorForm>();
        }

        private void MnuEditorsDoor_Click(
            object sender, EventArgs e)
        {
            OpenEditor<OdysseyDoorEditorForm>();
        }

        private void MnuEditorsMerchant_Click(
            object sender, EventArgs e)
        {
            OpenEditor<OdysseyMerchantEditorForm>();
        }

        private void MnuEditorsJournal_Click(
            object sender, EventArgs e)
        {
            OpenEditor<OdysseyJournalEditorForm>();
        }

        #endregion

        #region Tools Menu

        private void MnuToolsArchiveManager_Click(
            object sender, EventArgs e)
        {
            OpenEditor<
                OdysseyArchiveManagerForm>();
        }

        private void MnuToolsResourceConverter_Click(
            object sender, EventArgs e)
        {
            OpenToolWindow<
                OdysseyResourceConverterForm>();
        }

        private void MnuToolsScriptCompiler_Click(
            object sender, EventArgs e)
        {
            OpenToolWindow<
                OdysseyScriptCompilerForm>();
        }

        private void MnuToolsResourceValidator_Click(
            object sender, EventArgs e)
        {
            OpenToolWindow<
                OdysseyResourceValidatorForm>();
        }

        private void MnuToolsTerminal_Click(
            object sender, EventArgs e)
        {
            OpenToolWindow<
                OdysseyDeveloperTerminalForm>();
        }

        private void MnuToolsSDKDiagnostics_Click(
            object sender, EventArgs e)
        {
            OpenToolWindow<
                OdysseySDKDiagnosticsForm>();
        }

        private void MnuToolsOptions_Click(
            object sender, EventArgs e)
        {
            OpenDialogue<
                OdysseyToolsOptionsForm>();
        }

        #endregion

        #region Window Menu

        private void MnuWindowCloseDocument_Click(
            object sender, EventArgs e)
        {
            if (!CloseActiveEditor())
            {
                this.stlStatus.Text =
                    "Editor closing cancelled.";

                return;
            }

            UpdateCommandStates();
        }

        private void MnuWindowCloseAllDocuments_Click(
            object sender, EventArgs e)
        {
            if (!CloseAllEditorWindows())
            {
                this.stlStatus.Text =
                    "Close all editors cancelled.";

                return;
            }

            this.stlStatus.Text =
                "All editor windows closed.";

            UpdateCommandStates();
        }

        #endregion

        #region Help Menu

        private void MnuHelpDocumentation_Click(
            object sender, EventArgs e)
        {
            OpenToolWindow<
                OdysseyDocumentationForm>();
        }

        private void MnuHelpSDKReference_Click(
            object sender, EventArgs e)
        {
            OpenToolWindow<
                OdysseySDKReferenceForm>();
        }

        private void MnuHelpRepository_Click(
            object sender, EventArgs e)
        {
            OpenToolWindow<
                OdysseyGithubRepositoryForm>();
        }

        private void MnuHelpAbout_Click(
            object sender, EventArgs e)
        {
            OpenDialogue<
                OdysseyAboutOdysseyDesktopForm>();
        }

        #endregion

        #region Start Page Events

        private void LnkConfigureGame_LinkClicked(
            object sender,
            LinkLabelLinkClickedEventArgs e)
        {
            MnuGameConfigure_Click(sender, e);
        }

        private void LnkNewProject_LinkClicked(
            object sender,
            LinkLabelLinkClickedEventArgs e)
        {
            MnuFileNewProject_Click(sender, e);
        }

        private void LnkOpenProject_LinkClicked(
            object sender,
            LinkLabelLinkClickedEventArgs e)
        {
            MnuFileOpenProject_Click(sender, e);
        }

        private void LnkBrowseResources_LinkClicked(
            object sender,
            LinkLabelLinkClickedEventArgs e)
        {
            this.spcExplorer.Panel1Collapsed = false;

            this.mnuViewResourceExplorer.Checked = true;

            this.tvwResources.Focus();
        }

        #endregion

        #region Diagnostic Panel Management

        private void ShowDiagnosticsPage(TabPage page)
        {
            if (page == null)
            {
                return;
            }

            this.spcMain.Panel2Collapsed = false;

            this.tabDiagnostics.SelectedTab = page;
        }

        private void TsbClearOutput_Click(
            object sender, EventArgs e)
        {
            _output.Clear();
            this.rtbOutput.Clear();
        }

        #endregion

        #region Window Layout Management

        private void ResetWindowLayout()
        {
            this.spcMain.Panel2Collapsed = false;

            this.spcExplorer.Panel1Collapsed = false;

            this.spcWorkspace.Panel2Collapsed = false;

            SetSplitterDistance(
                this.spcMain, 468);

            SetSplitterDistance(
                this.spcExplorer, 230);

            SetSplitterDistance(
                this.spcWorkspace, 786);

            this.mnuViewResourceExplorer.Checked = true;

            this.mnuViewProperties.Checked = true;

            this.tabDiagnostics.SelectedTab =
                this.tpgOutput;

            WriteOutput("Window layout restored.");
        }

        private static void SetSplitterDistance(
            SplitContainer container,
            int distance)
        {
            int availableSize;

            if (container.Orientation ==
                Orientation.Vertical)
            {
                availableSize =
                    container.ClientSize.Width;
            }
            else
            {
                availableSize =
                    container.ClientSize.Height;
            }

            int minimum =
                container.Panel1MinSize;

            int maximum =
                availableSize -
                container.SplitterWidth -
                container.Panel2MinSize;

            if (maximum < minimum)
            {
                return;
            }

            container.SplitterDistance =
                Math.Max(
                    minimum,
                    Math.Min(distance, maximum));
        }

        #endregion

        #region Application Command States

        private void UpdateCommandStates()
        {
            if (IsDisposed || Disposing || _closingApplication) return;
            bool hasEditor = GetActiveEditor() != null;
            mnuWindowCloseDocument.Enabled = hasEditor;
            mnuWindowCloseAllDocuments.Enabled = GetOpenEditorCount() > 0;
            mnuFileSave.Enabled = tsbSave.Enabled = CanExecuteDocument(DocumentCommand.Save);
            mnuFileSaveAs.Enabled = CanExecuteDocument(DocumentCommand.SaveAs);
            bool hasProject = _session != null && _session.Project != null;
            mnuFileCloseProject.Enabled = hasProject;
            mnuFileSaveAll.Enabled = tsbSaveAll.Enabled = (hasProject && !_session.Project.IsReadOnly) || System.Linq.Enumerable.Any(
                System.Linq.Enumerable.OfType<IDesktopDocument>(_editorWindows.Values), d => d.CanExecute(DocumentCommand.Save));
            mnuEditUndo.Enabled = CanExecuteDocument(DocumentCommand.Undo);
            mnuEditRedo.Enabled = CanExecuteDocument(DocumentCommand.Redo);
            mnuEditCut.Enabled = CanExecuteDocument(DocumentCommand.Cut);
            mnuEditCopy.Enabled = CanExecuteDocument(DocumentCommand.Copy);
            mnuEditPaste.Enabled = CanExecuteDocument(DocumentCommand.Paste);
            mnuEditDelete.Enabled = CanExecuteDocument(DocumentCommand.Delete);
            var game = SelectedGame;
            mnuGameLaunch.Enabled = tsbLaunchGame.Enabled = game != null && game.IsAvailable &&
                System.IO.File.Exists(Odyssey.Classes.Global.Application.GameLaunchService.GetExecutablePath(game));
            mnuResourcesRefresh.Enabled = tsbRefresh.Enabled = game != null;
            mnuResourcesExport.Enabled = !_exportBusy && tvwResources.SelectedNode != null && tvwResources.SelectedNode.Tag is BrowserResource;
            btnTerminalExecute.Enabled = _session != null && !_terminalBusy && _session.CurrentPreferences.EnableDeveloperTerminal;
        }

        #endregion

        #region Application Output

        private void WriteOutput(string message)
        {
            WriteOutput(message, "Application");
        }

        #endregion

        #region Application Shutdown

        private void OdysseyMainForm_FormClosing(
            object sender, FormClosingEventArgs e)
        {
            if (e.Cancel)
            {
                return;
            }

            if (_closingApplication)
            {
                e.Cancel = true;

                return;
            }

            if (_terminalBusy || _exportBusy)
            {
                e.Cancel = true;
                stlStatus.Text = "Wait for the active terminal command or export to finish before closing.";
                return;
            }

            if (_session != null && _session.CurrentPreferences.ConfirmExit && MessageBox.Show(this,"Close Odyssey Desktop? Unsaved documents will still request a save.","Exit",MessageBoxButtons.YesNo,MessageBoxIcon.Question) != DialogResult.Yes) { e.Cancel = true; return; }
            _closingApplication = true;

            try
            {
                // Independent editors must be closed
                // explicitly because they are not
                // owned by the main application form.

                if (!CloseAllEditorWindows())
                {
                    e.Cancel = true;

                    return;
                }

                // Close remaining application tools.

                if (!CloseAllToolWindows())
                {
                    e.Cancel = true;

                    return;
                }

                _editorWindows.Clear();

                _toolWindows.Clear();

                _editorActivationHistory.Clear();

                _activeEditor = null;
            }
            catch (Exception exception)
            {
                e.Cancel = true;

                WriteOutput(
                    "Application shutdown failed: " +
                    exception.Message);
            }
            finally
            {
                if (e.Cancel)
                {
                    _closingApplication = false;

                    this.stlStatus.Text =
                        "Application shutdown cancelled.";

                    UpdateCommandStates();
                }
            }
        }

        #endregion
    }
}
